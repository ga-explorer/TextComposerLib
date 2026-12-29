using TextComposerLib.Text;

namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// A JavaScript array value, emitted either as an element list literal "[e1, e2, ...]", a sized constructor "new Array(size)", or an empty literal "[]".
/// </summary>
public class JsArray :
    JsObjectType
{
    /// <summary>
    /// A <see cref="JsTypeConstructor"/> that emits a JavaScript array literal from a size or an element list.
    /// </summary>
    internal sealed class JsArrayConstructor :
        JsTypeConstructor
    {
        /// <summary>
        /// The array size when constructed as "new Array(size)"; otherwise null.
        /// </summary>
        public JsNumber? Size { get; }

        /// <summary>
        /// The array elements when constructed as an element-list literal; otherwise null.
        /// </summary>
        public JsType[]? Elements { get; }


        /// <summary>
        /// Initializes a constructor that emits an empty array literal "[]".
        /// </summary>
        internal JsArrayConstructor()
        {
            Size = null;
            Elements = null;
        }

        /// <summary>
        /// Initializes a constructor that emits "new Array(size)".
        /// </summary>
        /// <param name="argSize">The array size.</param>
        internal JsArrayConstructor(JsNumber argSize)
        {
            Size = argSize;
            Elements = null;
        }

        /// <summary>
        /// Initializes a constructor that emits an element-list literal "[e1, e2, ...]".
        /// </summary>
        /// <param name="arrayElements">The array elements.</param>
        internal JsArrayConstructor(JsType[] arrayElements)
        {
            Size = null;
            Elements = arrayElements;
        }

        /// <summary>
        /// Returns "new Array(size)", "[e1, e2, ...]", or "[]" depending on how the constructor was initialized.
        /// </summary>
        /// <returns>The emitted JavaScript array expression.</returns>
        public override string GetJsCode()
        {
            if (Size is not null)
                return $"new Array({Size.GetJsCode()})";

            if (Elements is not null)
            {
                var elementsCode =
                    Elements.Select(e => e.GetJsCode()).Concatenate(", ");

                return $"[{elementsCode}]";
            }

            return "[]";
        }
    }
        

    /// <summary>
    /// Implicitly converts an element list into a <see cref="JsArray"/> element-list literal.
    /// </summary>
    /// <param name="arrayElements">The array elements.</param>
    public static implicit operator JsArray(JsType[] arrayElements)
    {
        return new JsArray(
            new JsArrayConstructor(arrayElements)
        );
    }

    /// <summary>
    /// Implicitly converts a string of raw JavaScript code into a <see cref="JsArray"/>.
    /// </summary>
    /// <param name="jsTextCode">Raw JavaScript source text.</param>
    public static implicit operator JsArray(string jsTextCode)
    {
        return new JsArray(
            new JsTextCodeConstructor(jsTextCode)
        );
    }

    /// <summary>
    /// Implicitly converts the array into its emitted JavaScript source code.
    /// </summary>
    public static implicit operator string(JsArray value)
    {
        return value.GetJsCode();
    }


    private readonly JsArray? _jsVariableValue;

    /// <summary>
    /// The value assigned to the variable when this array is a variable reference (null when the variable carries
    /// no value); otherwise this instance itself.
    /// </summary>
    public JsArray? JsValue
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
    /// Initializes a <see cref="JsArray"/> from the given constructor, optionally carrying the value assigned to the variable.
    /// </summary>
    /// <param name="jsCodeSource">The constructor supplying the JavaScript code.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    public JsArray(JsTypeConstructor jsCodeSource, JsArray? jsVariableValue = null)
        : base(jsCodeSource)
    {
        if (!(jsCodeSource.IsVariable || jsCodeSource.IsTextCode))
            return;

        _jsVariableValue = jsVariableValue;
    }

    /// <summary>
    /// Initializes an empty array literal "[]".
    /// </summary>
    public JsArray()
        : base(new JsArrayConstructor())
    {

    }

    /// <summary>
    /// Initializes a sized array constructor emitting "new Array(size)".
    /// </summary>
    /// <param name="argSize">The array size.</param>
    public JsArray(JsNumber argSize)
        : base(new JsArrayConstructor(argSize))
    {

    }

    /// <summary>
    /// Initializes an element-list array literal "[e1, e2, ...]".
    /// </summary>
    /// <param name="argElements">The array elements.</param>
    public JsArray(params JsType[] argElements)
        : base(new JsArrayConstructor(argElements))
    {

    }
}