namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// The JavaScript undefined value. Use the singleton <see cref="Value"/> instance.
/// </summary>
public sealed class JsUndefined :
    JsType
{
    /// <summary>
    /// The singleton undefined value instance.
    /// </summary>
    public static JsUndefined Value { get; }
        = new JsUndefined();


    /// <summary>
    /// Always false; undefined is never a variable.
    /// </summary>
    public override bool IsVariableWithValue
        => false;

    /// <summary>
    /// Always false; undefined is never a variable.
    /// </summary>
    public override bool IsVariableWithNoValue
        => false;


    /// <summary>
    /// Private constructor; use <see cref="Value"/>.
    /// </summary>
    private JsUndefined()
        : base(new JsTextCodeConstructor("undefined"))
    {
    }
}