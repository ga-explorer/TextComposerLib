namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// A JavaScript Float32Array value, emitted as "new Float32Array()" or "new Float32Array(size)".
/// </summary>
public class JsFloat32Array :
    JsObjectType
{
    /// <summary>
    /// A <see cref="JsTypeConstructor"/> that emits a "new Float32Array(...)" constructor expression.
    /// </summary>
    internal sealed class JsFloat32ArrayConstructor :
        JsTypeConstructor
    {
        /// <summary>
        /// The array size; null emits "new Float32Array()".
        /// </summary>
        public JsNumber? Size { get; }


        /// <summary>
        /// Initializes a constructor that emits "new Float32Array()".
        /// </summary>
        internal JsFloat32ArrayConstructor()
        {
            Size = null;
        }

        /// <summary>
        /// Initializes a constructor that emits "new Float32Array(size)".
        /// </summary>
        /// <param name="argSize">The array size.</param>
        internal JsFloat32ArrayConstructor(JsNumber? argSize)
        {
            Size = argSize;
        }

        /// <summary>
        /// Returns "new Float32Array()" or "new Float32Array(size)" depending on whether a size was given.
        /// </summary>
        /// <returns>The emitted JavaScript constructor expression.</returns>
        public override string GetJsCode()
        {
            if (Size is null)
                return "new Float32Array()";

            return $"new Float32Array({Size.GetJsCode()})";
        }
    }
        

    /// <summary>
    /// Implicitly converts a string of raw JavaScript code into a <see cref="JsFloat32Array"/>.
    /// </summary>
    /// <param name="jsTextCode">Raw JavaScript source text.</param>
    public static implicit operator JsFloat32Array(string jsTextCode)
    {
        return new JsFloat32Array(
            new JsTextCodeConstructor(jsTextCode)
        );
    }

    /// <summary>
    /// Implicitly converts the array into its emitted JavaScript source code.
    /// </summary>
    public static implicit operator string(JsFloat32Array value)
    {
        return value.GetJsCode();
    }


    private readonly JsFloat32Array? _jsVariableValue;

    /// <summary>
    /// The value assigned to the variable when this array is a variable reference (null when the variable carries
    /// no value); otherwise this instance itself.
    /// </summary>
    public JsFloat32Array? JsValue
        => TypeConstructor.IsVariable ? _jsVariableValue : this;

    /// <summary>
    /// True when this array is a variable reference carrying an assigned value.
    /// </summary>
    public override bool IsVariableWithValue
        => TypeConstructor.IsVariable && _jsVariableValue is not null;

    /// <summary>
    /// True when this array is a variable reference with no assigned value.
    /// </summary>
    public override bool IsVariableWithNoValue
        => TypeConstructor.IsVariable && _jsVariableValue is null;


    /// <summary>
    /// Initializes a <see cref="JsFloat32Array"/> from the given constructor, optionally carrying the value assigned to the variable.
    /// </summary>
    /// <param name="jsCodeSource">The constructor supplying the JavaScript code.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    public JsFloat32Array(JsTypeConstructor jsCodeSource, JsFloat32Array? jsVariableValue = null)
        : base(jsCodeSource)
    {
        if (!(jsCodeSource.IsVariable || jsCodeSource.IsTextCode))
            return;

        _jsVariableValue = jsVariableValue;
    }

    /// <summary>
    /// Initializes a Float32Array constructor expression, optionally with a size.
    /// </summary>
    /// <param name="argSize">The array size, or null for an empty constructor.</param>
    public JsFloat32Array(JsNumber? argSize = null)
        : base(new JsFloat32ArrayConstructor(argSize))
    {

    }
}