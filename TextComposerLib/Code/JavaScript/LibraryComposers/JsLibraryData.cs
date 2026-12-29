using System.Diagnostics.CodeAnalysis;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// The parsed data model of a JavaScript library: its named constants and classes, plus the built-in
/// class hierarchy (Type, PrimitiveType, ObjectType, Boolean, Number, String, Object, Array, Float32Array)
/// created automatically for every library.
/// </summary>
public class JsLibraryData
{
    private readonly Dictionary<string, JsConstantDefinitionData> _constantsDictionary
        = new Dictionary<string, JsConstantDefinitionData>();

    private readonly Dictionary<string, JsClassDefinitionData> _classesDictionary
        = new Dictionary<string, JsClassDefinitionData>();


    /// <summary>The library's named constants.</summary>
    public IEnumerable<JsConstantDefinitionData> Constants
        => _constantsDictionary.Values;

    /// <summary>The library's class definitions.</summary>
    public IEnumerable<JsClassDefinitionData> Classes
        => _classesDictionary.Values;

    /// <summary>The library's named constants, keyed by constant name.</summary>
    public IReadOnlyDictionary<string, JsConstantDefinitionData> ConstantsDictionary
        => _constantsDictionary;

    /// <summary>The library's JavaScript name.</summary>
    public string LibraryJsName { get; }

    /// <summary>The root "Type" class definition of the built-in class hierarchy.</summary>
    public JsClassDefinitionData TypeClassData { get; }

    /// <summary>The built-in "PrimitiveType" class definition.</summary>
    public JsClassDefinitionData PrimitiveTypeClassData { get; }

    /// <summary>The built-in "ObjectType" class definition.</summary>
    public JsClassDefinitionData ObjectTypeClassData { get; }

    /// <summary>The built-in "Boolean" class definition.</summary>
    public JsClassDefinitionData BooleanClassData { get; }

    /// <summary>The built-in "Number" class definition.</summary>
    public JsClassDefinitionData NumberClassData { get; }

    /// <summary>The built-in "String" class definition.</summary>
    public JsClassDefinitionData StringClassData { get; }

    /// <summary>The built-in "Object" class definition.</summary>
    public JsClassDefinitionData ObjectClassData { get; }

    /// <summary>The built-in "Array" class definition.</summary>
    public JsClassDefinitionData ArrayClassData { get; }

    /// <summary>The built-in "Float32Array" class definition.</summary>
    public JsClassDefinitionData Float32ArrayClassData { get; }

    /// <summary>The class name data of the root "Type" class.</summary>
    public JsClassNameData TypeClassNameData
        => TypeClassData.ClassNameData;

    /// <summary>The class name data of the built-in "PrimitiveType" class.</summary>
    public JsClassNameData PrimitiveTypeClassNameData
        => PrimitiveTypeClassData.ClassNameData;

    /// <summary>The class name data of the built-in "ObjectType" class.</summary>
    public JsClassNameData ObjectTypeClassNameData
        => ObjectTypeClassData.ClassNameData;

    /// <summary>The class name data of the built-in "Boolean" class.</summary>
    public JsClassNameData BooleanClassNameData
        => BooleanClassData.ClassNameData;

    /// <summary>The class name data of the built-in "Number" class.</summary>
    public JsClassNameData NumberClassNameData
        => NumberClassData.ClassNameData;
        
    /// <summary>The class name data of the built-in "String" class.</summary>
    public JsClassNameData StringClassNameData
        => StringClassData.ClassNameData;
        
    /// <summary>The class name data of the built-in "Object" class.</summary>
    public JsClassNameData ObjectClassNameData
        => ObjectClassData.ClassNameData;
        
    /// <summary>The class name data of the built-in "Array" class.</summary>
    public JsClassNameData ArrayClassNameData
        => ArrayClassData.ClassNameData;
        
    /// <summary>The class name data of the built-in "Float32Array" class.</summary>
    public JsClassNameData Float32ArrayClassNameData
        => Float32ArrayClassData.ClassNameData;


    /// <summary>
    /// Initializes the library with the given JavaScript name and registers the built-in class hierarchy.
    /// </summary>
    /// <param name="libraryJsName">The library's JavaScript name.</param>
    public JsLibraryData([NotNull] string libraryJsName)
    {
        LibraryJsName = libraryJsName;

        TypeClassData = new JsClassDefinitionData(this) { GenerateCode = false };
        AddClass(TypeClassData);

        PrimitiveTypeClassData = TypeClassData.CreateBuiltInSubClass("PrimitiveType", false);
        AddClass(PrimitiveTypeClassData);

        ObjectTypeClassData = TypeClassData.CreateBuiltInSubClass("ObjectType", false);
        AddClass(ObjectTypeClassData);

        BooleanClassData = PrimitiveTypeClassData.CreateBuiltInSubClass("Boolean", false);
        AddClass(BooleanClassData);

        NumberClassData = PrimitiveTypeClassData.CreateBuiltInSubClass("Number", false);
        AddClass(NumberClassData);

        StringClassData = PrimitiveTypeClassData.CreateBuiltInSubClass("String", false);
        AddClass(StringClassData);

        ObjectClassData = ObjectTypeClassData.CreateBuiltInSubClass("Object", false);
        AddClass(ObjectClassData);

        ArrayClassData = ObjectClassData.CreateBuiltInSubClass("Array", false);
        AddClass(ArrayClassData);

        Float32ArrayClassData = ObjectClassData.CreateBuiltInSubClass("Float32Array", false);
        AddClass(Float32ArrayClassData);

        AddClass(
            ObjectClassData.CreateLibrarySubClass("CubicPoly", true)
        );
            
        AddClass(
            ObjectClassData.CreateLibrarySubClass("WebGLRenderer", true)
        );
    }


    /// <summary>
    /// Returns true when the library contains a class with the given name.
    /// </summary>
    /// <param name="className">The class name to look for.</param>
    /// <returns>True when the class exists.</returns>
    public bool ContainsClass(string className)
    {
        return _classesDictionary.ContainsKey(className);
    }

    /// <summary>
    /// Adds the given constant definition to the library.
    /// </summary>
    /// <param name="variableData">The constant to add.</param>
    /// <returns>This library, for chaining.</returns>
    public JsLibraryData AddConstant(JsConstantDefinitionData variableData)
    {
        _constantsDictionary.Add(variableData.JsConstantName, variableData);

        return this;
    }
        
    /// <summary>
    /// Adds the given class definition to the library.
    /// </summary>
    /// <param name="classData">The class to add.</param>
    /// <returns>This library, for chaining.</returns>
    public JsLibraryData AddClass(JsClassDefinitionData classData)
    {
        _classesDictionary.Add(classData.ClassNameData.ClassJsName, classData);

        return this;
    }

    /// <summary>
    /// Attempts to get the constant definition with the given name.
    /// </summary>
    /// <param name="variableName">The constant name to look for.</param>
    /// <param name="variableData">The found constant, or null when absent.</param>
    /// <returns>True when the constant was found.</returns>
    public bool TryGetConstantData([NotNull] string variableName, [MaybeNullWhen(false)] out JsConstantDefinitionData variableData)
    {
        return _constantsDictionary.TryGetValue(variableName, out variableData);
    }
        
    /// <summary>
    /// Attempts to get the class definition with the given JavaScript class name.
    /// </summary>
    /// <param name="className">The class name to look for.</param>
    /// <param name="classData">The found class, or null when absent.</param>
    /// <returns>True when the class was found.</returns>
    public bool TryGetClassData([NotNull] string className, [MaybeNullWhen(false)] out JsClassDefinitionData classData)
    {
        return _classesDictionary.TryGetValue(className, out classData);
    }
        
    /// <summary>
    /// Attempts to get the class definition matching the given class name data.
    /// </summary>
    /// <param name="classNameData">The class name data to look up.</param>
    /// <param name="classData">The found class, or null when absent.</param>
    /// <returns>True when the class was found.</returns>
    public bool TryGetClassData([NotNull] JsClassNameData classNameData, [MaybeNullWhen(false)] out JsClassDefinitionData classData)
    {
        return _classesDictionary.TryGetValue(classNameData.ClassJsName, out classData);
    }

    /// <summary>
    /// Returns the class definition with the given JavaScript class name.
    /// </summary>
    /// <param name="className">The class name to look up.</param>
    /// <returns>The class definition.</returns>
    public JsClassDefinitionData GetClassData([NotNull] string className)
    {
        return _classesDictionary[className];
    }

    /// <summary>
    /// Returns the class definition matching the given class name data.
    /// </summary>
    /// <param name="classNameData">The class name data to look up.</param>
    /// <returns>The class definition.</returns>
    public JsClassDefinitionData GetClassData([NotNull] JsClassNameData classNameData)
    {
        return _classesDictionary[classNameData.ClassJsName];
    }
}