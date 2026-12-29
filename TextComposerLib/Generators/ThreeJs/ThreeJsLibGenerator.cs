using TextComposerLib.Text.Linear;

namespace TextComposerLib.Generators.ThreeJs;

/// <summary>
/// Generates three.js component wrapper code from a list of <see cref="ThreeJsComponentData"/> descriptions,
/// mapping three.js member types (Number, Boolean, String, ...) to C# wrapper type names.
/// </summary>
public sealed class ThreeJsLibGenerator
{



    private readonly Dictionary<string, string> _typeMappingDictionary;

    /// <summary>The namespace declaration text emitted into the generated code.</summary>
    public string NameSpace { get; }
        = "namespace GraphicsComposerLib.WebGl.ThreeJs.CodeComposer";

    /// <summary>The text composer accumulating the generated code.</summary>
    public LinearTextComposer TextComposer { get; }
        = new LinearTextComposer();

    /// <summary>The component descriptions to generate code for.</summary>
    public List<ThreeJsComponentData> ComponentsList { get; }
        = new List<ThreeJsComponentData>();


    /// <summary>
    /// Initializes the generator with the default three.js-to-C# type mapping.
    /// </summary>
    public ThreeJsLibGenerator()
    {
        _typeMappingDictionary = new Dictionary<string, string>()
        {
            {"Number", "TjNumber"},
            {"Float", "TjNumber"},
            {"Integer", "TjNumber"},
            {"Boolean", "TjBoolean"},
            {"String", "TjString"},
        };


    }

    private void InitializeComponentsData()
    {
        var nameSpace = "Math";

        AddComponent(nameSpace, "TjComponent", "TjVector3")
            .AddConstructorArgument("x", "TjNumber")
            .AddConstructorArgument("y", "TjNumber")
            .AddConstructorArgument("z", "TjNumber");

        nameSpace = "Cameras";

        //AddComponent(nameSpace, "TjCamera", "PerspectiveCamera")
        //    .AddConstructorArgument("fov", "VerticalFieldOfView", "TjNumber");
    }


    /// <summary>
    /// Creates and registers a new component description with a "Tj"-prefixed C# class name.
    /// </summary>
    /// <param name="nameSpace">The component's C# namespace.</param>
    /// <param name="baseClassName">The component's C# base class name.</param>
    /// <param name="className">The component's JavaScript class name.</param>
    /// <returns>The created component description, for chaining.</returns>
    public ThreeJsComponentData AddComponent(string nameSpace, string baseClassName, string className)
    {
        var component = new ThreeJsComponentData()
        {
            CSharpNameSpace = nameSpace,
            CSharpBaseClassName = baseClassName,
            CSharpClassName = "Tj" + className,
            JavaScriptClassName = className
        };

        ComponentsList.Add(component);

        return component;
    }


}