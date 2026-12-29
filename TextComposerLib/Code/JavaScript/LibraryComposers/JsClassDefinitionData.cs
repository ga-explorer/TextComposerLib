using System.Diagnostics.CodeAnalysis;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Describes a single class of a parsed JavaScript library: its constructor, static/instance properties and methods,
/// and its position in the class hierarchy.
/// </summary>
public class JsClassDefinitionData
{
    private readonly Dictionary<string, JsClassPropertyDefinitionData> _staticPropertyDataList 
        = new Dictionary<string, JsClassPropertyDefinitionData>();
        
    private readonly Dictionary<string, JsClassMethodDefinitionData> _staticMethodDataList
        = new Dictionary<string, JsClassMethodDefinitionData>();
        
    private readonly Dictionary<string, JsClassPropertyDefinitionData> _propertyDataList 
        = new Dictionary<string, JsClassPropertyDefinitionData>();
        
    private readonly Dictionary<string, JsClassMethodDefinitionData> _methodDataList
        = new Dictionary<string, JsClassMethodDefinitionData>();


    /// <summary>True when wrapper code should be generated for this class.</summary>
    public bool GenerateCode { get; internal set; } = true;

    /// <summary>The library containing this class.</summary>
    public JsLibraryData LibraryData { get; }

    /// <summary>The class's name data.</summary>
    public JsClassNameData ClassNameData { get; }

    /// <summary>The class's superclass name data.</summary>
    public JsClassNameData SuperClassNameData { get; }

    /// <summary>The class's superclass definition, or null when the library has no such class.</summary>
    public JsClassDefinitionData? SuperClassData
        => LibraryData.TryGetClassData(SuperClassNameData, out var classData)
            ? classData
            : null;

    /// <summary>True when the class defines a constructor; when true, <see cref="ConstructorData"/> is not null.</summary>
    [MemberNotNullWhen(true, nameof(ConstructorData))]
    public bool HasConstructor
        => ConstructorData is not null;

    /// <summary>The class's constructor data, or null when it defines none.</summary>
    public JsClassConstructorData? ConstructorData { get; private set; }

    /// <summary>The class's static properties.</summary>
    public IEnumerable<JsClassPropertyDefinitionData> StaticPropertiesData
        => _staticPropertyDataList.Values;

    /// <summary>The class's static methods.</summary>
    public IEnumerable<JsClassMethodDefinitionData> StaticMethodsData
        => _staticMethodDataList.Values;

    /// <summary>The class's instance properties.</summary>
    public IEnumerable<JsClassPropertyDefinitionData> PropertiesData
        => _propertyDataList.Values;

    /// <summary>The class's instance methods.</summary>
    public IEnumerable<JsClassMethodDefinitionData> MethodsData
        => _methodDataList.Values;

    /// <summary>True when the superclass properties have already been merged into this class.</summary>
    internal bool AddedSuperClassProperties { get; set; } = false;

    /// <summary>True when the superclass methods have already been merged into this class.</summary>
    internal bool AddedSuperClassMethods { get; set; } = false;


    /// <summary>
    /// This constructor is only used to define the root class called JsType
    /// </summary>
    /// <param name="libraryData"></param>
    internal JsClassDefinitionData([NotNull] JsLibraryData libraryData)
    {
        if (libraryData.ContainsClass("Type"))
            throw new InvalidOperationException();

        LibraryData = libraryData;
        ClassNameData = new JsClassNameData(libraryData, "Type");
        SuperClassNameData = ClassNameData;
    }

    /// <summary>
    /// This constructor is used to define built-in classes not related to this library
    /// </summary>
    /// <param name="libraryData"></param>
    /// <param name="className"></param>
    /// <param name="superClassName"></param>
    internal JsClassDefinitionData([NotNull] JsLibraryData libraryData, [NotNull] string className, string? superClassName = null)
    {
        LibraryData = libraryData;
        ClassNameData = new JsClassNameData(libraryData, className);
        SuperClassNameData =
            string.IsNullOrEmpty(superClassName)
                ? libraryData.ObjectClassNameData
                : new JsClassNameData(libraryData, superClassName);
    }
        
    /// <summary>
    /// This constructor is used to define classes in this library
    /// </summary>
    /// <param name="libraryData"></param>
    /// <param name="classParentName"></param>
    /// <param name="className"></param>
    /// <param name="superClassName"></param>
    internal JsClassDefinitionData([NotNull] JsLibraryData libraryData, [NotNull] string classParentName, [NotNull] string className, string? superClassName = null)
    {
        LibraryData = libraryData;
        ClassNameData = new JsClassNameData(libraryData, classParentName, className);
        SuperClassNameData =
            string.IsNullOrEmpty(superClassName)
                ? libraryData.ObjectClassNameData
                : new JsClassNameData(libraryData, superClassName);
    }


    private void UpdatePropertyData(JsClassPropertyDefinitionData propertyDataOld, JsClassPropertyDefinitionData propertyDataNew)
    {
        propertyDataOld.HasGetMethod |= propertyDataNew.HasGetMethod;
        propertyDataOld.HasSetMethod |= propertyDataNew.HasSetMethod;
        propertyDataOld.DefaultValue ??= propertyDataNew.DefaultValue;

        if ((propertyDataOld.PropertyType is null || propertyDataOld.PropertyType.ClassJsName == "Object") && propertyDataNew.PropertyType is not null)
            propertyDataOld.PropertyType = propertyDataNew.PropertyType;
    }

    private void AddSuperClassProperty(JsClassPropertyDefinitionData propertyData)
    {
        var dataDictionary = propertyData.IsStatic
            ? _staticPropertyDataList
            : _propertyDataList;

        if (dataDictionary.TryGetValue(propertyData.MemberJsName, out var propertyDataOld))
            UpdatePropertyData(propertyDataOld, propertyData);
        else
            dataDictionary.Add(propertyData.MemberJsName, propertyData);
    }

    private void AddSuperClassMethod(JsClassMethodDefinitionData methodData)
    {
        var dataDictionary = methodData.IsStatic
            ? _staticMethodDataList
            : _methodDataList;

        if (!dataDictionary.ContainsKey(methodData.MemberJsName))
            dataDictionary.Add(methodData.MemberJsName, methodData);
    }

    /// <summary>
    /// Recursively merges all superclass instance properties into this class, updating duplicates in place.
    /// </summary>
    internal void AddSuperClassProperties()
    {
        if (AddedSuperClassProperties)
            return;

        if (SuperClassData is null || SuperClassData.ClassNameData == ClassNameData)
        {
            AddedSuperClassProperties = true;

            return;
        }

        if (!SuperClassData.AddedSuperClassProperties)
            SuperClassData.AddSuperClassProperties();

        foreach (var propertyData in SuperClassData.PropertiesData)
            AddSuperClassProperty(propertyData);

        AddedSuperClassProperties = true;
    }

    /// <summary>
    /// Recursively merges all superclass instance methods into this class, skipping duplicates.
    /// </summary>
    internal void AddSuperClassMethods()
    {
        if (AddedSuperClassMethods)
            return;

        if (SuperClassData is null || SuperClassData.ClassNameData == ClassNameData)
        {
            AddedSuperClassMethods = true;

            return;
        }

        if (!SuperClassData.AddedSuperClassMethods)
            SuperClassData.AddSuperClassMethods();

        foreach (var methodData in SuperClassData.MethodsData)
            AddSuperClassMethod(methodData);

        AddedSuperClassMethods = true;
    }

    /// <summary>
    /// Adds a property with both getter and setter, or marks the existing one as get/set when the name already exists.
    /// </summary>
    /// <param name="propertyData">The property to add.</param>
    /// <returns>This class, for chaining.</returns>
    public JsClassDefinitionData AddPropertyGetSet(JsClassPropertyDefinitionData propertyData)
    {
        var dataDictionary = propertyData.IsStatic
            ? _staticPropertyDataList
            : _propertyDataList;

        if (dataDictionary.TryGetValue(propertyData.MemberJsName, out var propertyDataOld))
        {
            propertyDataOld.HasGetMethod = true;
            propertyDataOld.HasSetMethod = true;

            UpdatePropertyData(propertyDataOld, propertyData);

            return this;
        }

        propertyData.HasGetMethod = true;
        propertyData.HasSetMethod = true;
        dataDictionary.Add(propertyData.MemberJsName, propertyData);

        return this;
    }

    /// <summary>
    /// Adds a property with a getter, or marks the existing one as readable when the name already exists.
    /// </summary>
    /// <param name="propertyData">The property to add.</param>
    /// <returns>This class, for chaining.</returns>
    public JsClassDefinitionData AddPropertyGet(JsClassPropertyDefinitionData propertyData)
    {
        var dataDictionary = propertyData.IsStatic
            ? _staticPropertyDataList
            : _propertyDataList;

        if (dataDictionary.TryGetValue(propertyData.MemberJsName, out var propertyDataOld))
        {
            propertyDataOld.HasGetMethod = true;

            UpdatePropertyData(propertyDataOld, propertyData);

            return this;
        }

        propertyData.HasGetMethod = true;
        dataDictionary.Add(propertyData.MemberJsName, propertyData);

        return this;
    }
        
    /// <summary>
    /// Adds a property with a setter, or marks the existing one as writable when the name already exists.
    /// </summary>
    /// <param name="propertyData">The property to add.</param>
    /// <returns>This class, for chaining.</returns>
    public JsClassDefinitionData AddPropertySet(JsClassPropertyDefinitionData propertyData)
    {
        var dataDictionary = propertyData.IsStatic
            ? _staticPropertyDataList
            : _propertyDataList;

        if (dataDictionary.TryGetValue(propertyData.MemberJsName, out var propertyDataOld))
        {
            propertyDataOld.HasSetMethod = true;

            UpdatePropertyData(propertyDataOld, propertyData);

            return this;
        }

        propertyData.HasSetMethod = true;
        dataDictionary.Add(propertyData.MemberJsName, propertyData);

        return this;
    }

    /// <summary>
    /// Sets the class's constructor data; throws <see cref="InvalidOperationException"/> when a constructor is already set.
    /// </summary>
    /// <param name="constructorData">The constructor data to set.</param>
    /// <returns>This class, for chaining.</returns>
    public JsClassDefinitionData SetConstructor(JsClassConstructorData constructorData)
    {
        if (ConstructorData is not null)
            throw new InvalidOperationException();

        ConstructorData = constructorData;

        return this;
    }

    /// <summary>
    /// Adds a method to the class's static or instance method collection depending on its declaration.
    /// </summary>
    /// <param name="methodData">The method to add.</param>
    /// <returns>This class, for chaining.</returns>
    public JsClassDefinitionData AddMethod(JsClassMethodDefinitionData methodData)
    {
        if (methodData.IsStatic)
            _staticMethodDataList.Add(methodData.MemberJsName, methodData);
        else
            _methodDataList.Add(methodData.MemberJsName, methodData);

        return this;
    }

    /// <summary>
    /// Returns true when the class contains a property with the given name, searching static or instance members.
    /// </summary>
    /// <param name="isStatic">True to search static properties.</param>
    /// <param name="propertyName">The property name to look for.</param>
    /// <returns>True when the property exists.</returns>
    public bool ContainsProperty(bool isStatic, string propertyName)
    {
        return isStatic
            ? _staticPropertyDataList.ContainsKey(propertyName)
            : _propertyDataList.ContainsKey(propertyName);
    }

    /// <summary>
    /// Returns true when the class contains a method with the given name, searching static or instance members.
    /// </summary>
    /// <param name="isStatic">True to search static methods.</param>
    /// <param name="methodName">The method name to look for.</param>
    /// <returns>True when the method exists.</returns>
    public bool ContainsMethod(bool isStatic, string methodName)
    {
        return isStatic
            ? _staticMethodDataList.ContainsKey(methodName)
            : _methodDataList.ContainsKey(methodName);
    }
        
    /// <summary>
    /// Creates a built-in subclass of this class (not tied to the library's own namespace).
    /// </summary>
    /// <param name="className">The subclass's JavaScript name.</param>
    /// <param name="generateCode">True to generate wrapper code for the subclass.</param>
    /// <returns>The created subclass definition.</returns>
    public JsClassDefinitionData CreateBuiltInSubClass(string className, bool generateCode)
    {
        return new JsClassDefinitionData(
            LibraryData,
            className,
            ClassNameData.ClassJsName
        ) { GenerateCode = generateCode };
    }

    /// <summary>
    /// Creates a subclass of this class; when code generation is requested, the subclass is parented
    /// under the library's own JavaScript namespace, otherwise it is created as a built-in class.
    /// </summary>
    /// <param name="className">The subclass's JavaScript name.</param>
    /// <param name="generateCode">True to generate wrapper code for the subclass.</param>
    /// <returns>The created subclass definition.</returns>
    public JsClassDefinitionData CreateLibrarySubClass(string className, bool generateCode)
    {
        if (generateCode)
        {
            return new JsClassDefinitionData(
                LibraryData,
                LibraryData.LibraryJsName,
                className,
                ClassNameData.ClassJsName
            ) { GenerateCode = true };
        }

        return new JsClassDefinitionData(
            LibraryData,
            className,
            ClassNameData.ClassJsName
        ) { GenerateCode = false };
    }

    /// <summary>Returns the class's JavaScript name.</summary>
    public override string ToString()
    {
        return ClassNameData.ToString();
    }
}