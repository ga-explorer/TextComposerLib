namespace TextComposerLib.Text.Parametric;

/// <summary>
/// Any class implementing this interface can be used to fill the values of parameters of a parametric
/// text composer object
/// </summary>
public interface IParametricTextComposerValueSource
{
    /// <summary>
    /// Returns true if a parameter with the given name is available from this source
    /// </summary>
    /// <param name="paramName">The parameter name</param>
    bool ContainsParameter(string paramName);

    /// <summary>
    /// Try to get the value of the parameter with the given name from this source
    /// </summary>
    /// <param name="paramName">The parameter name</param>
    /// <param name="paramValue">The parameter value, or an empty string when not found</param>
    bool TryGetParameterValue(string paramName, out string paramValue);

    /// <summary>
    /// Get the value of the parameter with the given name from this source
    /// </summary>
    /// <param name="paramName">The parameter name</param>
    /// <returns>The parameter value</returns>
    string GetParameterValue(string paramName);

    /// <summary>
    /// Get a dictionary of all parameter names and values available from this source
    /// </summary>
    /// <returns>The parameters dictionary</returns>
    Dictionary<string, string> ToParametersDictionary();
}