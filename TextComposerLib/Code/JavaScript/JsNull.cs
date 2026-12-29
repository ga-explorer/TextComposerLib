namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// The JavaScript null value. Use the singleton <see cref="Value"/> instance.
/// </summary>
public sealed class JsNull :
    JsType
{
    /// <summary>
    /// The singleton null value instance.
    /// </summary>
    public static JsNull Value { get; }
        = new JsNull();


    /// <summary>
    /// Always false; null is never a variable.
    /// </summary>
    public override bool IsVariableWithValue
        => false;

    /// <summary>
    /// Always false; null is never a variable.
    /// </summary>
    public override bool IsVariableWithNoValue
        => false;


    /// <summary>
    /// Private constructor; use <see cref="Value"/>.
    /// </summary>
    private JsNull()
        : base(new JsTextCodeConstructor("null"))
    {
    }
}