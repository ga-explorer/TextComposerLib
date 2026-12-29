namespace TextComposerLib.Generators.ThreeJs;

/// <summary>
/// Describes a single three.js component wrapper class: its JavaScript and C# class names, namespace,
/// base class, and its members (constructor arguments and plain members).
/// </summary>
public sealed class ThreeJsComponentData
{
    /// <summary>The number of constructor arguments added so far.</summary>
    public int ConstructorArgumentsCount { get; private set; }

    /// <summary>The component's member descriptions.</summary>
    public List<ThreeJsComponentMemberData> MembersList { get; }
        = new List<ThreeJsComponentMemberData>();

    /// <summary>The component's JavaScript class name.</summary>
    public string JavaScriptClassName { get; init; } = string.Empty;

    /// <summary>The component's C# wrapper class name.</summary>
    public string CSharpClassName { get; init; } = string.Empty;

    /// <summary>The component's C# base class name.</summary>
    public string CSharpBaseClassName { get; init; } = string.Empty;

    /// <summary>The component's C# namespace.</summary>
    public string CSharpNameSpace { get; init; } = string.Empty;


    /// <summary>
    /// Adds a constructor argument member with both getter and setter.
    /// </summary>
    /// <param name="memberName">The member's C# name.</param>
    /// <param name="typeName">The member's C# type name.</param>
    /// <returns>This component, for chaining.</returns>
    public ThreeJsComponentData AddConstructorArgument(string memberName, string typeName)
    {
        var memberData = new ThreeJsComponentMemberData()
        {
            CSharpName = memberName,
            CSharpTypeName = typeName,
            GenerateGet = true,
            GenerateSet = true,
            ConstructorArgumentIndex = ConstructorArgumentsCount++
        };

        MembersList.Add(memberData);

        return this;
    }
        
    /// <summary>
    /// Adds a constructor argument member with a getter only.
    /// </summary>
    /// <param name="memberName">The member's C# name.</param>
    /// <param name="typeName">The member's C# type name.</param>
    /// <returns>This component, for chaining.</returns>
    public ThreeJsComponentData AddConstructorArgumentGetOnly(string memberName, string typeName)
    {
        var memberData = new ThreeJsComponentMemberData()
        {
            CSharpName = memberName,
            CSharpTypeName = typeName,
            GenerateGet = true,
            GenerateSet = false,
            ConstructorArgumentIndex = ConstructorArgumentsCount++
        };

        MembersList.Add(memberData);

        return this;
    }

    /// <summary>
    /// Adds a plain (non-constructor) member with both getter and setter.
    /// </summary>
    /// <param name="memberName">The member's C# name.</param>
    /// <param name="typeName">The member's C# type name.</param>
    /// <returns>This component, for chaining.</returns>
    public ThreeJsComponentData AddMember(string memberName, string typeName)
    {
        var memberData = new ThreeJsComponentMemberData()
        {
            CSharpName = memberName,
            CSharpTypeName = typeName,
            GenerateGet = true,
            GenerateSet = true,
            ConstructorArgumentIndex = -1
        };

        MembersList.Add(memberData);

        return this;
    }

    /// <summary>
    /// Adds a plain (non-constructor) member with a getter only.
    /// </summary>
    /// <param name="memberName">The member's C# name.</param>
    /// <param name="typeName">The member's C# type name.</param>
    /// <returns>This component, for chaining.</returns>
    public ThreeJsComponentData AddMemberGetOnly(string memberName, string typeName)
    {
        var memberData = new ThreeJsComponentMemberData()
        {
            CSharpName = memberName,
            CSharpTypeName = typeName,
            GenerateGet = true,
            GenerateSet = false,
            ConstructorArgumentIndex = -1
        };

        MembersList.Add(memberData);

        return this;
    }
}