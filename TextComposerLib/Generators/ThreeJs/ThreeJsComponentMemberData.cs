namespace TextComposerLib.Generators.ThreeJs;

/// <summary>
/// Describes a single member of a three.js component wrapper: its JavaScript and C# names, its C# type,
/// whether a getter/setter is generated, and its constructor-argument position when applicable.
/// </summary>
public sealed class ThreeJsComponentMemberData
{
    /// <summary>The member's JavaScript name.</summary>
    public string JavaScriptName { get; init; } = string.Empty;

    /// <summary>The member's C# name.</summary>
    public string CSharpName { get; init; } = string.Empty;

    /// <summary>The member's C# type name.</summary>
    public string CSharpTypeName { get; init; } = string.Empty;

    /// <summary>True when a getter is generated for the member.</summary>
    public bool GenerateGet { get; init; }

    /// <summary>True when a setter is generated for the member.</summary>
    public bool GenerateSet { get; init; }

    /// <summary>The member's index among the constructor arguments, or -1 when it is not one.</summary>
    public int ConstructorArgumentIndex { get; init; }

    /// <summary>True when the member is a constructor argument.</summary>
    public bool IsConstructorArgument
        => ConstructorArgumentIndex >= 0;

}