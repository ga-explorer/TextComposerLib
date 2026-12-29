namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// Base class for JavaScript non-primitive (object-like) types such as <see cref="JsObject"/>, <see cref="JsArray"/>, and <see cref="JsFloat32Array"/>.
/// </summary>
public abstract class JsObjectType :
    JsType
{
    /// <summary>
    /// Initializes the object type with the given constructor.
    /// </summary>
    /// <param name="jsCodeSource">The constructor supplying the JavaScript code.</param>
    protected JsObjectType(JsTypeConstructor jsCodeSource)
        : base(jsCodeSource)
    {
    }
}