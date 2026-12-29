using Newtonsoft.Json.Linq;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// These two pages are useful for constructing and testing JSON query strings:
/// https://support.smartbear.com/readyapi/docs/testing/jsonpath-reference.html
/// https://jsonpath.com/
/// </summary>
public static class JsLibraryParsingUtils
{
    /// <summary>
    /// Parses a JSON AST value token (literal, identifier, new-expression, array/object expression, etc.) into a
    /// <see cref="JsValueData"/> description, resolving known library constants and class names along the way.
    /// Unrecognized tokens produce a <see cref="JsValueGeneralData"/>.
    /// </summary>
    /// <param name="libraryData">The library whose constants and classes are referenced.</param>
    /// <param name="jsonToken">The JSON AST value token to parse.</param>
    /// <returns>The parsed value description.</returns>
    public static JsValueData ParseValue(this JsLibraryData libraryData, JToken jsonToken)
    {
        var initType = jsonToken["type"]?.ToString() ?? string.Empty;

        if (initType == "Literal")
        {
            var jsonValueToken = jsonToken["value"];

            if (jsonValueToken is null)
                return new JsValueGeneralData(libraryData.TypeClassNameData, jsonToken);

            if (jsonValueToken.Type == JTokenType.Object)
                return new JsValueObjectConstructorData(libraryData.ObjectClassNameData);

            JsPrimitiveType? primitiveExpression = jsonValueToken.Type switch
            {
                JTokenType.Boolean => (JsBoolean) jsonValueToken.ToString(),
                JTokenType.Float => (JsNumber) jsonValueToken.ToString(),
                JTokenType.Integer => (JsNumber) jsonValueToken.ToString(),
                JTokenType.String => (JsString) jsonValueToken.ToString(),
                JTokenType.Null => null,
                _ => throw new InvalidOperationException()
            };
                
            var primitiveJsClassName = jsonValueToken.Type switch
            {
                JTokenType.Boolean => "Boolean",
                JTokenType.Float => "Number",
                JTokenType.Integer => "Number",
                JTokenType.String => "String",
                _ => "Object"
            };

            return new JsValuePrimitiveData(
                primitiveExpression, 
                new JsClassNameData(libraryData, primitiveJsClassName)
            );
        }

        if (initType == "UnaryExpression")
        {
            var operatorName = jsonToken["operator"]?.ToString() ?? string.Empty;

            if (operatorName is "+" or "-")
            {
                var argumentToken = jsonToken["argument"];

                if (argumentToken is null)
                    return new JsValueGeneralData(libraryData.TypeClassNameData, jsonToken);

                var value = libraryData.ParseValue(argumentToken);

                if (value is JsValuePrimitiveData {PrimitiveExpression: JsNumber {CsValue: { }} numberValue})
                {
                    var number = numberValue.CsValue.Value;

                    var primitiveExpression =
                        (operatorName == "-" ? -number : number).AsJsNumber();

                    return new JsValuePrimitiveData(
                        primitiveExpression,
                        libraryData.NumberClassNameData
                    );
                }
            }
        }

        if (initType == "Identifier")
        {
            var name = jsonToken["name"]?.ToString() ?? string.Empty;

            if (name == "Infinity")
                return new JsValuePrimitiveData(
                    double.PositiveInfinity.AsJsNumber(),
                    libraryData.NumberClassNameData
                );

            if (libraryData.TryGetConstantData(name, out var constantData))
            {
                constantData.IsReferenced = true;

                return new JsValueConstantData(
                    constantData.JsConstantName,
                    constantData.ValueData
                );
            }
        }

        if (initType == "NewExpression")
        {
            var className = 
                jsonToken.SelectToken("callee.name")?.ToString() ?? "Type";

            var classConstructor = 
                libraryData.TryGetClassData(className, out var classData)
                    ? new JsValueClassConstructorData(classData.ClassNameData)
                    : new JsValueClassConstructorData(new JsClassNameData(libraryData, className));

            var parameterValues =
                jsonToken.SelectToken("arguments")?.Children() ?? JEnumerable<JToken>.Empty;

            foreach (var value in parameterValues)
                classConstructor.ParametersList.Add(libraryData.ParseValue(value));

            return classConstructor;
        }

        if (initType == "ArrayExpression")
        {
            var arrayConstructor = new JsValueClassConstructorData(
                libraryData.ArrayClassNameData
            );

            var elementsValues =
                jsonToken.SelectToken("elements")?.Children() ?? JEnumerable<JToken>.Empty;

            foreach (var value in elementsValues)
                arrayConstructor.ParametersList.Add(libraryData.ParseValue(value));

            return arrayConstructor;
        }

        if (initType == "ObjectExpression")
        {
            var objectConstructor = new JsValueObjectConstructorData(
                libraryData.ObjectClassNameData
            );

            var jsonProperties = 
                jsonToken["properties"]?.Children() ?? JEnumerable<JToken>.Empty;

            foreach (var jsonProperty in jsonProperties)
            {
                var propertyKeyType =
                    jsonProperty.SelectToken("key.type")?.ToString() ?? string.Empty;

                var propertyName = propertyKeyType switch
                {
                    "Identifier" => jsonProperty.SelectToken("key.name")?.ToString() ?? string.Empty,
                    "Literal" => jsonProperty.SelectToken("key.value")?.ToString() ?? string.Empty,
                    _ => throw new InvalidOperationException()
                };

                var jsonPropertyValueToken = jsonProperty.SelectToken("value");

                if (jsonPropertyValueToken is null)
                    throw new InvalidOperationException();

                var propertyDefaultValue = ParseValue(
                    libraryData,
                    jsonPropertyValueToken
                );

                objectConstructor.Add(
                    propertyName, 
                    propertyDefaultValue
                );
            }

            return objectConstructor;
        }

        return new JsValueGeneralData(
            libraryData.TypeClassNameData,
            jsonToken
        );
    }

    /// <summary>
    /// Parses all "const" variable declarations (skipping names starting with "_") in the given JSON AST into constant definitions.
    /// </summary>
    /// <param name="libraryData">The library owning the constants.</param>
    /// <param name="jsonTree">The JSON AST containing the declarations, or null to produce no constants.</param>
    /// <returns>The parsed constant definitions.</returns>
    public static IEnumerable<JsConstantDefinitionData> ParseConstantDefinitions(this JsLibraryData libraryData, JToken? jsonTree)
    {
        if (jsonTree is null)
            yield break;

        var jsonVariablesDeclarations =
            jsonTree.SelectTokens("$.[?(@.type == 'VariableDeclaration')]");

        foreach (var jsonVariablesDeclaration in jsonVariablesDeclarations)
        {
            var kind = jsonVariablesDeclaration["kind"]?.ToString() switch
            {
                "const" => JsVariableDeclarationKind.Const,
                "let" => JsVariableDeclarationKind.Let,
                "var" => JsVariableDeclarationKind.Var,
                _ => throw new InvalidOperationException()
            };

            if (kind != JsVariableDeclarationKind.Const)
                continue;

            var jsonDeclarationTrees =
                jsonVariablesDeclaration["declarations"]?.Children() ?? JEnumerable<JToken>.Empty;

            foreach (var variableDeclaration in jsonDeclarationTrees)
            {
                var idType = variableDeclaration.SelectToken("id.type")?.ToString() ?? string.Empty;

                if (idType != "Identifier")
                    continue;

                var idName =
                    variableDeclaration.SelectToken("id.name")?.ToString() ?? string.Empty;

                if (idName.Length == 0 || idName[0] == '_')
                    continue;

                yield return 
                    ParseConstantDefinition(
                        libraryData,
                        variableDeclaration
                    );
            }
        }
    }

    /// <summary>
    /// Parses a single variable declarator JSON AST node into a constant definition; a missing initializer becomes an empty object value.
    /// </summary>
    /// <param name="libraryData">The library owning the constant.</param>
    /// <param name="jsonTree">The variable declarator JSON AST node.</param>
    /// <returns>The parsed constant definition.</returns>
    public static JsConstantDefinitionData ParseConstantDefinition(this JsLibraryData libraryData, JToken jsonTree)
    {
        var constantName = jsonTree.SelectToken("id.name")?.ToString() ?? string.Empty;
        var jsonInitToken = jsonTree.SelectToken("init");

        if (jsonInitToken is null)
        {
            //var constantType = new JsClassNameData(libraryData);
            var literalValue = new JsValueObjectConstructorData(libraryData.ObjectClassNameData);

            return new JsConstantDefinitionData(constantName, literalValue);
        }
        else
        {
            var literalValue =
                libraryData.ParseValue(jsonInitToken);

            return new JsConstantDefinitionData(constantName, literalValue);
        }
    }

    /// <summary>
    /// Parses a function-parameter JSON AST node ("Identifier" or "AssignmentPattern") into an argument description,
    /// using the assignment's right side as the argument's default value.
    /// </summary>
    /// <param name="libraryData">The library owning the function.</param>
    /// <param name="jsonTree">The parameter JSON AST node.</param>
    /// <returns>The parsed argument description.</returns>
    public static JsFunctionArgumentData ParseFunctionArgument(this JsLibraryData libraryData, JToken jsonTree)
    {
        var typeText = jsonTree["type"]?.ToString() ?? string.Empty;

        if (typeText == "Identifier")
        {
            var argumentName =
                jsonTree["name"]?.ToString() ?? string.Empty;

            return new JsFunctionArgumentData(
                argumentName,
                libraryData.TypeClassNameData,
                new JsValueObjectConstructorData(libraryData.TypeClassNameData)
            );
        }

        if (typeText == "AssignmentPattern")
        {
            var argumentName =
                jsonTree.SelectToken("left.name")?.ToString() ?? string.Empty;

            //TODO: There are more kinds of assignment pattern right tokens, try using them here

            var rightToken = jsonTree.SelectToken("right");

            var defaultValue = rightToken is null
                ? new JsValueObjectConstructorData(libraryData.TypeClassNameData)
                : libraryData.ParseValue(rightToken);

            return new JsFunctionArgumentData(
                argumentName,
                defaultValue.ValueType,
                defaultValue
            );
        }

        throw new InvalidOperationException();
    }

    /// <summary>
    /// Parses a class-member JSON AST node (getter or setter) into a property description.
    /// The property type is not deduced from the body and falls back to the library's generic type class.
    /// </summary>
    /// <param name="classData">The class owning the property.</param>
    /// <param name="jsonTree">The member JSON AST node.</param>
    /// <returns>The parsed property description.</returns>
    public static JsClassPropertyDefinitionData ParseClassPropertyDefinition(this JsClassDefinitionData classData, JToken jsonTree)
    {
        var isComputed = jsonTree["computed"]?.ToObject<bool>() ?? false;
        var isStatic = jsonTree["static"]?.ToObject<bool>() ?? false;
        var name = jsonTree.SelectToken("key.name")?.ToString() ?? string.Empty;
            
        //TODO: Try parsing property body to deduce type of property
        var memberData = new JsClassPropertyDefinitionData(classData, name, null)
        {
            IsComputed = isComputed,
            IsStatic = isStatic
        };

        return memberData;
    }
        
    /// <summary>
    /// Scans a method-body JSON AST for instance properties assigned in the body — via Object.defineProperties(this, ...)
    /// or "this.name = value" — and registers each (with its default value) as a get/set property of the class.
    /// Private names starting with "_" are ignored.
    /// </summary>
    /// <param name="libraryData">The library owning the class.</param>
    /// <param name="classData">The class owning the method.</param>
    /// <param name="argumentDataList">The method's argument descriptions, used to resolve assigned values.</param>
    /// <param name="jsonTree">The method-member JSON AST node.</param>
    public static void ParseClassMethodBody(this JsLibraryData libraryData, JsClassDefinitionData classData, List<JsFunctionArgumentData> argumentDataList, JToken jsonTree)
    {
        // Make a list of local constant declarations
        var methodBodyTree = jsonTree.SelectToken("value.body.body");

        var localConstantsDictionary =
            methodBodyTree is null
                ? new Dictionary<string, JsConstantDefinitionData>()
                : libraryData
                    .ParseConstantDefinitions(methodBodyTree)
                    .ToDictionary(c => c.JsConstantName, c => c);

        // Parse properties defined using Object.defineProperties()
        // https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Object/defineProperties
        const string jsonQuery1 =
            @"$..[?(@.callee.type == 'MemberExpression' && @.callee.object.name == 'Object' && @.callee.property.name == 'defineProperties' && @.arguments[0].type == 'ThisExpression')]";

        const string jsonQuery2 =
            @"$..[?(@.key.name == 'value' && @.value.type == 'Identifier')]";

        foreach (var t in jsonTree.SelectTokens(jsonQuery1))
        {
            var propertyTokens =
                t.SelectToken("arguments[1].properties")?.Children() ?? JEnumerable<JToken>.Empty;

            foreach (var propertyToken in propertyTokens)
            {
                var propertyName = propertyToken.SelectToken("key.name")?.ToString() ?? string.Empty;
                var argumentNameTokens = 
                    propertyToken
                        .SelectToken("value.properties")?
                        .SelectTokens(jsonQuery2)
                        .ToArray() ?? Array.Empty<JToken>();

                if (!argumentNameTokens.Any())
                    continue;

                var argumentNameToken = argumentNameTokens[0].SelectToken("value.name");
                var argumentName = argumentNameToken?.ToString() ?? string.Empty;
                var argumentData = argumentDataList.Find(d => d.ArgumentJsName == argumentName);

                if (argumentData is null)
                {
                    // This is not an argument, may be it's a local or global constant
                    if (localConstantsDictionary.TryGetValue(argumentName, out var constantData))
                    {
                        var propertyData =
                            new JsClassPropertyDefinitionData(classData, propertyName, constantData.ValueData.ValueType)
                            {
                                DefaultValue = constantData.ValueData
                            };

                        classData.AddPropertyGetSet(propertyData);
                    }
                    else if (libraryData.TryGetConstantData(argumentName, out constantData))
                    {
                        var propertyData =
                            new JsClassPropertyDefinitionData(classData, propertyName, constantData.ValueData.ValueType)
                            {
                                DefaultValue = constantData.ValueData
                            };

                        classData.AddPropertyGetSet(propertyData);
                    }
                }
                else
                {
                    // This is an argument
                    var propertyData =
                        argumentData.DefaultValue is null
                            ? new JsClassPropertyDefinitionData(classData, propertyName, null)
                            {
                                DefaultValue = null
                            }
                            : new JsClassPropertyDefinitionData(classData, propertyName, argumentData.DefaultValue.ValueType)
                            {
                                DefaultValue = argumentData.DefaultValue
                            };

                    classData.AddPropertyGetSet(propertyData);
                }
            }
        }


        // Parse properties defined using this.property = value
        const string jsonQuery3 = 
            @"$..[?(@.type == 'AssignmentExpression' && @.operator == '=' && @.left.object.type == 'ThisExpression' && @.left.property.type == 'Identifier')]";

        foreach (var t in jsonTree.SelectTokens(jsonQuery3))
        {
            var propertyName =
                t.SelectToken("left.property.name")?.ToString() ?? string.Empty;

            if (propertyName.IsNullOrEmpty())
                throw new InvalidOperationException();

            // Ignore private properties
            if (propertyName[0] == '_')
                continue;

            var jsonValueTree = t.SelectToken("right");

            if (jsonValueTree is null)
                throw new InvalidOperationException();

            var rightValueType = 
                jsonValueTree["type"]?.ToString() ?? string.Empty;

            if (rightValueType == "Identifier")
            {
                var argumentName = jsonValueTree["name"]?.ToString() ?? string.Empty;
                var argumentData = argumentDataList.Find(d => d.ArgumentJsName == argumentName);

                if (argumentData is null)
                {
                    // This is not an argument, may be it's a local or global constant
                    if (localConstantsDictionary.TryGetValue(argumentName, out var constantData))
                    {
                        var propertyData =
                            new JsClassPropertyDefinitionData(classData, propertyName, constantData.ValueData.ValueType)
                            {
                                DefaultValue = constantData.ValueData
                            };

                        classData.AddPropertyGetSet(propertyData);
                    }
                    else if (libraryData.TryGetConstantData(argumentName, out constantData))
                    {
                        var propertyData =
                            new JsClassPropertyDefinitionData(classData, propertyName, constantData.ValueData.ValueType)
                            {
                                DefaultValue = constantData.ValueData
                            };

                        classData.AddPropertyGetSet(propertyData);
                    }
                }
                else
                {
                    // This is an argument
                    var propertyData =
                        argumentData.DefaultValue is null
                            ? new JsClassPropertyDefinitionData(classData, propertyName, null)
                            {
                                DefaultValue = null
                            }
                            : new JsClassPropertyDefinitionData(classData, propertyName, argumentData.DefaultValue.ValueType)
                            {
                                DefaultValue = argumentData.DefaultValue
                            };

                    classData.AddPropertyGetSet(propertyData);
                }
            }
            else if (rightValueType == "Literal")
            {
                var defaultValue = 
                    libraryData.ParseValue(jsonValueTree);

                var propertyData =
                    new JsClassPropertyDefinitionData(classData, propertyName, defaultValue.ValueType)
                    {
                        DefaultValue = defaultValue
                    };

                classData.AddPropertyGetSet(propertyData);
            }
            else
            {
                var propertyData =
                    new JsClassPropertyDefinitionData(classData, propertyName, null)
                    {
                        DefaultValue = null
                    };

                classData.AddPropertyGetSet(propertyData);
            }
        }
    }

    /// <summary>
    /// Infers a method's return class type from its body: "return this;" yields the parent class, "return identifier;"
    /// yields the identifier's resolved type, and anything else falls back to the library's generic "Type" class.
    /// </summary>
    /// <param name="classMethodBodyData">The method body data to analyze.</param>
    /// <returns>The inferred return class type.</returns>
    public static JsClassNameData ParseClassMethodReturnType(this JsClassMethodBodyData classMethodBodyData)
    {
        var libraryData = classMethodBodyData.LibraryData;
        var classData = classMethodBodyData.ClassData;
        var jsonBodyTree = classMethodBodyData.JsonTree;

        // If no method body exists, use the default return type
        if (jsonBodyTree is null)
            return new JsClassNameData(libraryData, "Type");

        var returnArgumentTreeList = 
            classMethodBodyData.GetReturnArgumentTrees().ToArray();

        // If the method contains "return this;" the returned type is the parent class
        if (returnArgumentTreeList.Any(t => t["type"]?.ToString() == "ThisExpression"))
            return new JsClassNameData(libraryData, classData.ClassNameData.ClassJsName);

        // If the method contain "return variable;", the return type might be
        // found from the declaration of variable (a local constant, an argument,
        // or a global constant)
        foreach (var returnArgumentTree in returnArgumentTreeList)
        {
            var argumentTypeName = 
                returnArgumentTree["type"]?.ToString() ?? string.Empty;

            if (argumentTypeName == "Identifier")
            {
                var identifierName = 
                    returnArgumentTree["name"]?.ToString() ?? string.Empty;

                var returnedTypeData = 
                    classMethodBodyData.GetIdentifierType(identifierName);

                if (returnedTypeData.ClassJsName != "Type")
                    return returnedTypeData;
            }

            //TODO: Test for other types here
        }

        // Use the default return type
        return new JsClassNameData(libraryData, "Type");
    }

    /// <summary>
    /// Creates a <see cref="JsClassMethodBodyData"/> from the method's arguments and its body JSON AST, including the
    /// local constants declared inside the body.
    /// </summary>
    /// <param name="classData">The class owning the method.</param>
    /// <param name="argumentsList">The method's argument descriptions.</param>
    /// <param name="jsonTree">The method body JSON AST, or null when the method has no body.</param>
    /// <returns>The parsed method body data.</returns>
    public static JsClassMethodBodyData ParseClassMethodBodyData(this JsClassDefinitionData classData, IEnumerable<JsFunctionArgumentData> argumentsList, JToken? jsonTree)
    {
        var arguments = 
            argumentsList.ToDictionary(
                a => a.ArgumentJsName, 
                a => a
            );

        var localConstants =
            jsonTree is null
                ? new Dictionary<string, JsConstantDefinitionData>()
                : classData.LibraryData
                    .ParseConstantDefinitions(jsonTree)
                    .ToDictionary(c => c.JsConstantName, c => c);

        return new JsClassMethodBodyData(classData)
        {
            JsonTree = jsonTree,
            Arguments = arguments,
            LocalConstants = localConstants
        };
    }

    /// <summary>
    /// Parses a class-method JSON AST node into a method description, including its arguments, its inferred return type,
    /// and any instance properties assigned inside its body.
    /// </summary>
    /// <param name="classData">The class owning the method.</param>
    /// <param name="jsonTree">The method-member JSON AST node.</param>
    /// <returns>The parsed method description.</returns>
    public static JsClassMethodDefinitionData ParseClassMethodDefinition(this JsClassDefinitionData classData, JToken jsonTree)
    {
        var libraryData = classData.LibraryData;

        var isComputed = jsonTree["computed"]?.ToObject<bool>() ?? false;
        var isStatic = jsonTree["static"]?.ToObject<bool>() ?? false;
        var name = jsonTree.SelectToken("key.name")?.ToString() ?? string.Empty;
            
        var argumentDataList = 
            (jsonTree.SelectToken("value.params")?.Children() ?? JEnumerable<JToken>.Empty)
            .Select(a => ParseFunctionArgument(libraryData, a))
            .ToArray();

        var jsonBodyTree = 
            jsonTree.SelectToken("value.body.body");

        var bodyData = 
            classData.ParseClassMethodBodyData(argumentDataList, jsonBodyTree);

        var returnedType = 
            bodyData.ParseClassMethodReturnType();

        var memberData = new JsClassMethodDefinitionData(classData, name, returnedType)
        {
            IsComputed = isComputed,
            IsStatic = isStatic
        };

        memberData.ArgumentDataList.AddRange(argumentDataList);

        ParseClassMethodBody(libraryData, classData, memberData.ArgumentDataList, jsonTree);

        return memberData;
    }

    /// <summary>
    /// Parses a class-constructor JSON AST node into a constructor description, including its arguments
    /// and any instance properties assigned inside its body.
    /// </summary>
    /// <param name="libraryData">The library owning the class.</param>
    /// <param name="classData">The class owning the constructor.</param>
    /// <param name="jsonTree">The constructor-member JSON AST node.</param>
    /// <returns>The parsed constructor description.</returns>
    public static JsClassConstructorData ParseClassConstructorDefinition(this JsLibraryData libraryData, JsClassDefinitionData classData, JToken jsonTree)
    {
        var isComputed = jsonTree["computed"]?.ToObject<bool>() ?? false;
        var isStatic = jsonTree["static"]?.ToObject<bool>() ?? false;

        var memberData = new JsClassConstructorData(classData)
        {
            IsComputed = isComputed,
            IsStatic = isStatic
        };

        var argumentDataList = 
            jsonTree.SelectToken("value.params")?.Children() 
            ?? JEnumerable<JToken>.Empty;

        memberData.ArgumentDataList.AddRange(
            argumentDataList.Select(a => 
                ParseFunctionArgument(libraryData, a)
            )
        );

        ParseClassMethodBody(libraryData, classData, memberData.ArgumentDataList, jsonTree);

        return memberData;
    }

    /// <summary>
    /// Parses a class-declaration JSON AST node into a full class definition, dispatching each member to the matching
    /// constructor, method, getter, or setter parser.
    /// </summary>
    /// <param name="libraryData">The library owning the class.</param>
    /// <param name="jsonTree">The class-declaration JSON AST node.</param>
    /// <returns>The parsed class definition.</returns>
    public static JsClassDefinitionData ParseClassDefinition(this JsLibraryData libraryData, JToken jsonTree)
    {
        var jsClassName = 
            jsonTree.SelectToken("id.name")?.ToString() ?? string.Empty;
            
        var superClassName = 
            jsonTree.SelectToken("superClass.name")?.ToString();

        superClassName = 
            string.IsNullOrEmpty(superClassName) ? "ObjectType" : superClassName;

        //libraryData.TryGetClassData(superClassName, out var superClassData);

        var classData = new JsClassDefinitionData(libraryData, jsClassName, superClassName);

        var jsonClassMemberTreesList = 
            jsonTree.SelectToken("body.body")?.Children() ?? JEnumerable<JToken>.Empty;

        foreach (var jsonMemberTree in jsonClassMemberTreesList)
        {
            var memberKindText = jsonMemberTree["kind"]?.ToString() ?? string.Empty;

            switch (memberKindText)
            {
                case "constructor":
                    classData.SetConstructor(
                        libraryData.ParseClassConstructorDefinition(classData, jsonMemberTree)
                    );

                    continue;

                case "method":
                {
                    // By-pass User-defined iterables methods
                    // https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Iterators_and_Generators
                    var name = jsonMemberTree.SelectToken("key.name");

                    if (name is not null)
                        classData.AddMethod(
                            classData.ParseClassMethodDefinition(jsonMemberTree)
                        );

                    continue;
                }
                case "get":
                    classData.AddPropertyGet(
                        ParseClassPropertyDefinition(classData, jsonMemberTree)
                    );

                    continue;
                case "set":
                    classData.AddPropertySet(
                        ParseClassPropertyDefinition(classData, jsonMemberTree)
                    );

                    continue;
            }

            throw new InvalidOperationException();
        }
            
        return classData;
    }
}