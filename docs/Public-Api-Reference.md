# TextComposerLib — Public API Reference

Generated from `TextComposerLib.dll` (version 2.1.0.0, .NET 10).
Every public type and member is listed with its signature and documentation summary.

## Contents

- [`TextComposerLib`](#textcomposerlib) (4 types)
- [`TextComposerLib.Code.JavaScript`](#textcomposerlib-code-javascript) (20 types)
- [`TextComposerLib.Code.JavaScript.LibraryComposers`](#textcomposerlib-code-javascript-librarycomposers) (18 types)
- [`TextComposerLib.Code.JavaScript.LibraryComposers.ThreeJs`](#textcomposerlib-code-javascript-librarycomposers-threejs) (1 types)
- [`TextComposerLib.Code.JavaScript.Obsolete`](#textcomposerlib-code-javascript-obsolete) (4 types)
- [`TextComposerLib.Code.Matlab`](#textcomposerlib-code-matlab) (21 types)
- [`TextComposerLib.Files`](#textcomposerlib-files) (2 types)
- [`TextComposerLib.Generators.ThreeJs`](#textcomposerlib-generators-threejs) (3 types)
- [`TextComposerLib.Loggers`](#textcomposerlib-loggers) (1 types)
- [`TextComposerLib.Loggers.EventLog`](#textcomposerlib-loggers-eventlog) (2 types)
- [`TextComposerLib.Loggers.Progress`](#textcomposerlib-loggers-progress) (11 types)
- [`TextComposerLib.Settings`](#textcomposerlib-settings) (2 types)
- [`TextComposerLib.Structures`](#textcomposerlib-structures) (2 types)
- [`TextComposerLib.Structures.BitManipulation`](#textcomposerlib-structures-bitmanipulation) (7 types)
- [`TextComposerLib.Structures.Combinations`](#textcomposerlib-structures-combinations) (9 types)
- [`TextComposerLib.Structures.Extensions`](#textcomposerlib-structures-extensions) (9 types)
- [`TextComposerLib.Structures.IndexSets`](#textcomposerlib-structures-indexsets) (3 types)
- [`TextComposerLib.Structures.Lists`](#textcomposerlib-structures-lists) (7 types)
- [`TextComposerLib.Structures.Queues`](#textcomposerlib-structures-queues) (2 types)
- [`TextComposerLib.Structures.SubArray`](#textcomposerlib-structures-subarray) (2 types)
- [`TextComposerLib.Structures.Tuples`](#textcomposerlib-structures-tuples) (24 types)
- [`TextComposerLib.Text`](#textcomposerlib-text) (2 types)
- [`TextComposerLib.Text.AsciiDoc`](#textcomposerlib-text-asciidoc) (2 types)
- [`TextComposerLib.Text.Attributes`](#textcomposerlib-text-attributes) (2 types)
- [`TextComposerLib.Text.Columns`](#textcomposerlib-text-columns) (4 types)
- [`TextComposerLib.Text.Linear`](#textcomposerlib-text-linear) (2 types)
- [`TextComposerLib.Text.Linear.LineHeader`](#textcomposerlib-text-linear-lineheader) (6 types)
- [`TextComposerLib.Text.Literals`](#textcomposerlib-text-literals) (1 types)
- [`TextComposerLib.Text.Mapped`](#textcomposerlib-text-mapped) (4 types)
- [`TextComposerLib.Text.Markdown`](#textcomposerlib-text-markdown) (2 types)
- [`TextComposerLib.Text.Markdown.Tables`](#textcomposerlib-text-markdown-tables) (3 types)
- [`TextComposerLib.Text.Parametric`](#textcomposerlib-text-parametric) (7 types)
- [`TextComposerLib.Text.Region`](#textcomposerlib-text-region) (12 types)
- [`TextComposerLib.Text.Structured`](#textcomposerlib-text-structured) (10 types)
- [`TextComposerLib.Text.Tabular`](#textcomposerlib-text-tabular) (4 types)
- [`TextComposerLib.Text.Tree`](#textcomposerlib-text-tree) (1 types)
- [`TextComposerLib.TextExpressions`](#textcomposerlib-textexpressions) (6 types)
- [`TextComposerLib.TextExpressions.Ast`](#textcomposerlib-textexpressions-ast) (8 types)

## `TextComposerLib`

### StringBuilderExtensions

```csharp
public class StringBuilderExtensions
```

Extension methods for appending complex numbers to a `StringBuilder` using invariant-culture formatting and explicit separators between the real and imaginary parts.

**Methods** (extension methods)

```csharp
public StringBuilder Append(this StringBuilder s, Complex number)
```
Append a complex number in the form "a + b i" (with the sign of the imaginary part determining '+' or '-'). Parts equal to zero are omitted; a number with both parts zero appends "0".

```csharp
public StringBuilder Append(this StringBuilder s, Complex number, string doubleFormatString)
```
Append a complex number using the given numeric format string for both parts. Parts equal to zero are omitted; a number with both parts zero appends "0".

```csharp
public StringBuilder AppendComplexNumber(this StringBuilder s, double numberReal, double numberImaginary)
```
Append a complex number with the given real and imaginary parts using the general ("G") numeric format, in the form "a + b i" with an explicit sign separator.

```csharp
public StringBuilder AppendComplexNumber(this StringBuilder s, double numberReal, double numberImaginary, string doubleFormatString)
```
Append a complex number with the given real and imaginary parts using the given numeric format string, in the form "a + b i" with an explicit sign separator.

```csharp
public StringBuilder AppendLine(this StringBuilder s, Complex number)
```
Append a complex number followed by a line break, using the general ("G") numeric format for both parts.

```csharp
public StringBuilder AppendLine(this StringBuilder s, Complex number, string doubleFormatString)
```
Append a complex number followed by a line break, using the given numeric format string for both parts.

### StringRegExUtils

```csharp
public class StringRegExUtils
```

Extension methods for regular-expression based string replacement and removal.

**Methods** (extension methods)

```csharp
public string RegExRemoveAll(this string inputString, string regExString, RegexOptions options = None)
```
Remove all substrings of this string that match the given regular expression.

```csharp
public string RegExReplaceAll(this string inputString, string regExString, string replaceString, RegexOptions options = None)
```
Replace all substrings of this string that match the given regular expression with a fixed replacement string.

```csharp
public string RegExReplaceAll(this string inputString, string regExString, Func<string, string> replaceStringFunc, RegexOptions options = None)
```

### StringUtils

```csharp
public class StringUtils
```

Extension methods for common string manipulations: C# literal encoding/decoding, quoting, line splitting, hashing, and formatting helpers.

**Methods** (extension methods)

```csharp
public string DoubleQuote(this double value)
```
Format this number using the invariant culture and enclose the result in double quotes.

```csharp
public string DoubleQuote(this float value)
```
Format this number using the invariant culture and enclose the result in double quotes.

```csharp
public string DoubleQuote(this bool value)
```
Convert this value to its string representation and enclose the result in double quotes.

```csharp
public string DoubleQuote(this int value)
```
Convert this value to its string representation and enclose the result in double quotes.

```csharp
public string DoubleQuote(this string text)
```
Enclose the given string by double quotes. If the input is null or empty string an empty string is returned

```csharp
public string FormatAsTable(this string[,] items)
```

```csharp
public string GetHashSha256(this string text)
```
Compute the SHA-256 hash of the ASCII encoding of this string, formatted as upper-case hexadecimal text.

```csharp
public string GetHashSha256(this byte[] bytes)
```
Compute the SHA-256 hash of the given bytes, formatted as upper-case hexadecimal text.

```csharp
public string GetHashSha256(this string text, Encoding textEncoding)
```
Compute the SHA-256 hash of this string using the given text encoding, formatted as upper-case hexadecimal text.

```csharp
public bool IsEmptyOrSingleLine(this string text)
```
Returns true if this string is null, empty, or a single line; it contains no '\n' characters

```csharp
public bool IsMultiLine(this string text)
```
Returns true if this string is a multi-line string; it contains at least one '\n' character

```csharp
public bool IsNullOrEmpty(this string text)
```
Returns true if this string is null or an empty string.

```csharp
public bool IsSingleLine(this string text)
```
Returns true if this string is a single line; it contains no '\n' characters

```csharp
public int LinesCount(this string text)
```
Count number of lines in the given string by counting how many \n characters are in the string

```csharp
public char LiteralToCharValue(this string source)
```
Converts a C# literal string into a normal in-memory character value. See here: http://dotneteers.net/blogs/divedeeper/archive/2008/08/03/ParsingCSharpStrings.aspx

```csharp
public string LiteralToValue(this string source)
```
Converts a C# literal string into a normal in-memory string value. See here: http://dotneteers.net/blogs/divedeeper/archive/2008/08/03/ParsingCSharpStrings.aspx

```csharp
public string QuoteLiteralToValue(this string text)
```
Converts a full C# literal string, includng optional starting @ and inclosed within single or double quotes, into a normal in-memory string value.

```csharp
public string RemoveEmptyLines(this string text)
```
Remove all lines that are null, empty, or white-space, joining the remaining lines with `NewLine` .

```csharp
public string RemoveRepeatedEmptyLines(this string text)
```
Collapse runs of consecutive empty (or white-space) lines into a single empty line, joining the resulting lines with `NewLine` .

```csharp
public string Repeat(this string source, int count)
```
Repeat this string a number of times

```csharp
public string SetCharacterAt(this string text, int index, char c)
```
Return a new copy of the string with a single character changed

```csharp
public string SingleQuote(this string text)
```
Enclose the given string by single quotes. If the input is null or empty string an empty string is returned

```csharp
public string SplitAtFirstWhitespace(this string text, string out remText)
```

```csharp
public string[] SplitLines(this string text)
```
Split this string into lines on "\r\n" and "\n" boundaries. A null or empty input returns a single-element array containing the empty string.

```csharp
public string ToHtmlSafeLiteral(this string text)
```
HTML-encode this string and enclose the result in double quotes, producing an HTML-safe quoted literal. A null or empty input returns the literal """".

```csharp
public string ToHtmlSafeString(this string text)
```
Encode this string for safe inclusion in HTML content (e.g. <, >, & are escaped).

```csharp
public string ToStringFormatCode(this string text, string leftDel, string rightDel, bool verbatimFlag = false)
```
Generate a String.Format() text from the given text having left and right delimiters. For example given "let v[i] = v[i] + Multivector(#E[id]# = 'v[i]c[id]')".ToStringFormatCode("[", "]") Generates: "String.Format("let v{0} = v{0} + Multivector(#E{1}# = 'v{0}c{1}')", i, id)"

```csharp
public string ToValidFileName(this string text, char replaceChar = -)
```
Replace every character that is invalid in a file name with '_'. Note: the `replaceChar` argument is currently ignored and '_' is always used.

```csharp
public string ToValidPath(this string text, char replaceChar = _)
```
Replace every character that is invalid in a file path or file name with '_'. Note: the `replaceChar` argument is currently ignored and '_' is always used.

```csharp
public string TryGetSubstring(this string text, int startIndex, int length)
```
Similar to Substring but does not raise an error if the startIndex or length arguments are outside the string boundaries

```csharp
public string ValueToLiteral(this string value, bool verbatimFlag = false)
```
Convert the string to the equivalent C# string literal (without enclosing the string in double quotes) and inserting escape sequences as necessary.

```csharp
public string ValueToQuotedLiteral(this string value, bool verbatimFlag = false)
```
Convert the string to the equivalent C# string literal (enclosing the string in double quotes) and inserting escape sequences as necessary.

```csharp
public string VerbatimLiteralToValue(this string source)
```
Converts a C# verbatim literal string into a normal in-memory string value. See here: http://dotneteers.net/blogs/divedeeper/archive/2008/08/03/ParsingCSharpStrings.aspx

### TextComposerLibUtils

```csharp
public class TextComposerLibUtils
```

Library-wide utilities. Holds the library's global settings composer, whose values are loaded from (and chained to) the "TextComposerLibSettings.xml" file next to the assembly on first use.

## `TextComposerLib.Code.JavaScript`

### IJsCodeHtmlPageGenerator

```csharp
public interface IJsCodeHtmlPageGenerator
```

Implemented by classes that render an HTML page hosting generated JavaScript code.

**Properties**

| Signature | Description |
| --- | --- |
| `public string HtmlPageTitle { get; }` | The title of the rendered HTML page. |
| `public string HtmlTemplateText { get; }` | The HTML template text used to render the page. |
| `public IEnumerable<string> JavaScriptIncludes { get; }` | The URLs of the JavaScript files to include in the page. |

**Methods**

```csharp
public string GetJavaScriptCode()
```
Returns the JavaScript code rendered into the page.

### JavaScriptAttributesDictionary

```csharp
public class JavaScriptAttributesDictionary : TextComposerLib.Text.Attributes.TextAttributesDictionary, IReadOnlyDictionary<string, string>, IReadOnlyCollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
```

An attributes dictionary with separators formatted for inline JavaScript object literals (": " between key and value, "," + newline between entries).

**Constructors**

```csharp
public JavaScriptAttributesDictionary()
```
Initializes the dictionary with JavaScript-style separators.

### JavaScriptCodeComposer

```csharp
public class JavaScriptCodeComposer
```

Composes JavaScript source code line by line using an internal `LinearTextComposer` . A default instance is available through `DefaultComposer` — one lazily-created instance per thread; instance methods return the composer itself for fluent chaining.

**Properties**

| Signature | Description |
| --- | --- |
| `public static JavaScriptCodeComposer DefaultComposer { get; }` | The default composer used by the fluent extension methods of `JavaScriptCodeUtils` . Each thread transparently gets its own lazily-created instance, so concurrent threads never corrupt each other's output; instances are not shared across threads. |
| `public LinearTextComposer TextComposer { get; }` | The underlying linear text composer that accumulates the JavaScript code. |

**Methods**

```csharp
public JavaScriptCodeComposer AssignToVariable(string variableName, string codeText)
```
Emits an assignment line "<name> = <code>;".

```csharp
public JavaScriptCodeComposer AssignToVariableConst(string variableName, string codeText)
```
Emits a declaration line "const <name> = <code>;".

```csharp
public JavaScriptCodeComposer AssignToVariableLet(string variableName, string codeText)
```
Emits a declaration line "let <name> = <code>;".

```csharp
public JavaScriptCodeComposer Clear()
```
Clears all composed code.

```csharp
public JavaScriptCodeComposer CodeLine(string codeText)
```
Appends a single code line.

```csharp
public JavaScriptCodeComposer CodeLines(IEnumerable<string> codeTextList)
```

```csharp
public JavaScriptCodeComposer EmptyLine()
```
Appends an empty line.

```csharp
public JavaScriptCodeComposer EmptyLines(int count)
```
Appends the given number of empty lines.

```csharp
public string GetJsCode()
```
Returns all the JavaScript code composed so far.

```csharp
public string ToString()
```
Returns all the JavaScript code composed so far.

```csharp
public JavaScriptCodeComposer VarLet(string variableName)
```
Emits a "let <name>;" declaration line.

```csharp
public JavaScriptCodeComposer VarLet(string[] variableNames)
```
Emits a single "let <name1>, <name2>, ...;" declaration line for the given names.

### JavaScriptCodeUtils

```csharp
public class JavaScriptCodeUtils
```

Fluent extension methods for composing JavaScript code: variable declaration/assignment (JsSet/JsLet/JsConst), value construction (AsJs*), attribute value setting, and number/color/array-to-text conversions. The statement-emitting extensions write to `DefaultComposer` .

**Methods** (extension methods)

```csharp
public JsArray AsJsArrayVariable(this string jsVariableName, JsArray jsVariableValue = null)
```
Returns a `JsArray` referencing the variable with the given name, optionally carrying the assigned value.

```csharp
public JsBoolean AsJsBoolean(this bool literalValue)
```
Wraps a boolean literal in a `JsBoolean` .

```csharp
public JsBoolean AsJsBoolean(this string jsTextCode)
```
Converts text into a `JsBoolean` : "true"/"false" become literals, other text becomes raw JavaScript code.

```csharp
public JsBoolean AsJsBoolean(this JsType value)
```
Converts any `JsType` value into a `JsBoolean` , re-parsing its emitted code when needed.

```csharp
public JsBoolean AsJsBooleanVariable(this string jsVariableName, JsString jsVariableValue = null)
```
Returns a `JsBoolean` referencing the variable with the given name.

```csharp
public JsFloat32Array AsJsFloat32ArrayVariable(this string jsVariableName, JsFloat32Array jsVariableValue = null)
```
Returns a `JsFloat32Array` referencing the variable with the given name, optionally carrying the assigned value.

```csharp
public JsNumber AsJsNumber(this byte literalValue)
```
Wraps a byte literal in a `JsNumber` .

```csharp
public JsNumber AsJsNumber(this short literalValue)
```
Wraps a short literal in a `JsNumber` .

```csharp
public JsNumber AsJsNumber(this ushort literalValue)
```
Wraps an unsigned short literal in a `JsNumber` .

```csharp
public JsNumber AsJsNumber(this int literalValue)
```
Wraps an int literal in a `JsNumber` .

```csharp
public JsNumber AsJsNumber(this uint literalValue)
```
Wraps an unsigned int literal in a `JsNumber` .

```csharp
public JsNumber AsJsNumber(this long literalValue)
```
Wraps a long literal in a `JsNumber` .

```csharp
public JsNumber AsJsNumber(this ulong literalValue)
```
Wraps an unsigned long literal in a `JsNumber` .

```csharp
public JsNumber AsJsNumber(this float literalValue)
```
Wraps a float literal in a `JsNumber` .

```csharp
public JsNumber AsJsNumber(this double literalValue)
```
Wraps a double literal in a `JsNumber` .

```csharp
public JsNumber AsJsNumber(this string jsTextCode)
```
Converts text into a `JsNumber` : "NaN"/"Infinity" forms and numeric text become literals, other text becomes raw JavaScript code.

```csharp
public JsNumber AsJsNumberVariable(this string jsVariableName, JsNumber jsVariableValue = null)
```
Returns a `JsNumber` referencing the variable with the given name, optionally carrying the assigned value.

```csharp
public JsObject AsJsObject(this IReadOnlyDictionary<string, JsType> propertiesDictionary)
```

```csharp
public JsObject AsJsObjectVariable(this string jsVariableName, JsObject jsVariableValue = null)
```
Returns a `JsObject` referencing the variable with the given name, optionally carrying the assigned value.

```csharp
public JsString AsJsString(this string literalValue)
```
Wraps a .NET string in a `JsString` literal.

```csharp
public JsString AsJsStringVariable(this string jsVariableName, JsString jsVariableValue = null)
```
Returns a `JsString` referencing the variable with the given name, optionally carrying the assigned value.

```csharp
public JsTextCode AsJsTextCode(this string jsTextCode)
```
Wraps raw JavaScript source text in a `JsTextCode` .

```csharp
public JsType AsJsTypeVariable(this string jsVariableName, JsType jsVariableValue = null)
```
Returns a `JsTextCode` referencing the variable with the given name, optionally carrying the variable's assigned value code.

```csharp
public string GetHtmlCode(this IJsCodeHtmlPageGenerator scriptGenerator)
```
Generates the full HTML page by filling the generator's template with the page title, the JavaScript includes, and the generated JavaScript code.

```csharp
public JsBoolean JsConst(this string jsVariableName, JsBoolean jsVariableValue)
```
Emits "const <name> = <value>;" on the default composer and returns a `JsBoolean` bound to the variable.

```csharp
public JsBoolean JsConst(this JsBoolean jsVariableValue, string jsVariableName)
```
Emits "const <name> = <value>;" on the default composer and returns a `JsBoolean` bound to the variable. Value-first form of the same statement.

```csharp
public JsNumber JsConst(this string jsVariableName, JsNumber jsVariableValue)
```
Emits "const <name> = <value>;" on the default composer and returns a `JsNumber` bound to the variable.

```csharp
public JsNumber JsConst(this JsNumber jsVariableValue, string jsVariableName)
```
Emits "const <name> = <value>;" on the default composer and returns a `JsNumber` bound to the variable. Value-first form of the same statement.

```csharp
public JsString JsConst(this string jsVariableName, JsString jsVariableValue)
```
Emits "const <name> = <value>;" on the default composer and returns a `JsString` bound to the variable.

```csharp
public JsString JsConst(this JsString jsVariableValue, string jsVariableName)
```
Emits "const <name> = <value>;" on the default composer and returns a `JsString` bound to the variable. Value-first form of the same statement.

```csharp
public JsBoolean JsLet(this string jsVariableName, JsBoolean jsVariableValue)
```
Emits "let <name> = <value>;" on the default composer and returns a `JsBoolean` bound to the variable.

```csharp
public JsBoolean JsLet(this JsBoolean jsVariableValue, string jsVariableName)
```
Emits "let <name> = <value>;" on the default composer and returns a `JsBoolean` bound to the variable. Value-first form of the same statement.

```csharp
public JsNumber JsLet(this string jsVariableName, JsNumber jsVariableValue)
```
Emits "let <name> = <value>;" on the default composer and returns a `JsNumber` bound to the variable.

```csharp
public JsNumber JsLet(this JsNumber jsVariableValue, string jsVariableName)
```
Emits "let <name> = <value>;" on the default composer and returns a `JsNumber` bound to the variable. Value-first form of the same statement.

```csharp
public JsString JsLet(this string jsVariableName, JsString jsVariableValue)
```
Emits "let <name> = <value>;" on the default composer and returns a `JsString` bound to the variable.

```csharp
public JsString JsLet(this JsString jsVariableValue, string jsVariableName)
```
Emits "let <name> = <value>;" on the default composer and returns a `JsString` bound to the variable. Value-first form of the same statement.

```csharp
public JsBoolean JsSet(this string jsVariableName, JsBoolean jsVariableValue)
```
Emits "<name> = <value>;" on the default composer and returns a `JsBoolean` bound to the variable.

```csharp
public JsBoolean JsSet(this JsBoolean jsVariableValue, string jsVariableName)
```
Emits "<name> = <value>;" on the default composer and returns a `JsBoolean` bound to the variable. Value-first form of the same statement.

```csharp
public JsNumber JsSet(this string jsVariableName, JsNumber jsVariableValue)
```
Emits "<name> = <value>;" on the default composer and returns a `JsNumber` bound to the variable.

```csharp
public JsNumber JsSet(this JsNumber jsVariableValue, string jsVariableName)
```
Emits "<name> = <value>;" on the default composer and returns a `JsNumber` bound to the variable. Value-first form of the same statement.

```csharp
public JsString JsSet(this string jsVariableName, JsString jsVariableValue)
```
Emits "<name> = <value>;" on the default composer and returns a `JsString` bound to the variable.

```csharp
public JsString JsSet(this JsString jsVariableValue, string jsVariableName)
```
Emits "<name> = <value>;" on the default composer and returns a `JsString` bound to the variable. Value-first form of the same statement.

```csharp
public void SaveHtmlCode(this IJsCodeHtmlPageGenerator scriptGenerator, string filePath)
```
Writes the generator's complete HTML page to the given file.

```csharp
public void SaveJavaScriptCode(this IJsCodeHtmlPageGenerator scriptGenerator, string filePath)
```
Writes the generator's JavaScript code to the given file.

```csharp
public JavaScriptAttributesDictionary SetNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, IEnumerable<int> value, string valueDefault)
```

```csharp
public JavaScriptAttributesDictionary SetNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, IEnumerable<double> value, string valueDefault)
```

```csharp
public JavaScriptAttributesDictionary SetRgbaNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value)
```
Sets the attribute with the given key to the color's normalized RGBA numbers array literal "[r, g, b, a]" (components in 0..1).

```csharp
public JavaScriptAttributesDictionary SetRgbaNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value, Color valueDefault)
```
Sets the attribute with the given key to the color's normalized RGBA numbers array literal "[r, g, b, a]", with the given default color literal.

```csharp
public JavaScriptAttributesDictionary SetRgbHexValue(this JavaScriptAttributesDictionary composer, string key, Color value)
```
Sets the attribute with the given key to the color's RGB hex literal (e.g. "0x00ff00").

```csharp
public JavaScriptAttributesDictionary SetRgbHexValue(this JavaScriptAttributesDictionary composer, string key, Color value, Color valueDefault)
```
Sets the attribute with the given key to the color's RGB hex literal, with the given default color literal.

```csharp
public JavaScriptAttributesDictionary SetRgbNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value)
```
Sets the attribute with the given key to the color's normalized RGB numbers array literal "[r, g, b]" (components in 0..1).

```csharp
public JavaScriptAttributesDictionary SetRgbNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value, Color valueDefault)
```
Sets the attribute with the given key to the color's normalized RGB numbers array literal, with the given default color literal.

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, double value)
```
Sets the attribute with the given key to the double's text (general format), with default text "0".

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, int value)
```
Sets the attribute with the given key to the integer's text, with default text "0".

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, bool value)
```
Sets the attribute with the given key to "true" or "false".

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, double value, double valueDefault)
```
Sets the attribute with the given key to the double's text (general format), with the given default text.

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, int value, int valueDefault)
```
Sets the attribute with the given key to the integer's text, with the given default text.

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, bool value, bool valueDefault)
```
Sets the attribute with the given key to "true" or "false", with the given default text.

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<int> numbersList)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<double> numbersList)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<int> numbersList, int valuesPerLine)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<double> numbersList, int valuesPerLine)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<int> numbersList, int valuesPerLine, string commentPrefix)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<double> numbersList, int valuesPerLine, string commentPrefix)
```

```csharp
public double[] ToJavaScriptRgbaNumbersArray(this Color color)
```
Returns the color components normalized to 0..1 as "[r, g, b, a]".

```csharp
public double[] ToJavaScriptRgbaNumbersArray(this IEnumerable<Color> colorsList)
```

```csharp
public string ToJavaScriptRgbaNumbersArrayText(this Color color)
```
Renders the color as a JavaScript array literal of normalized RGBA components "[r, g, b, a]" (0..1).

```csharp
public string ToJavaScriptRgbaNumbersArrayText(this IEnumerable<Color> colorsList)
```

```csharp
public string ToJavaScriptRgbaNumbersArrayText(this IEnumerable<Color> colorsList, string commentPrefix)
```

```csharp
public string ToJavaScriptRgbHexText(this Color color)
```
Returns the color as a hex literal of the form "0xrrggbb".

```csharp
public int ToJavaScriptRgbInteger(this Color color)
```
Returns the color as a packed RGB integer (r + g*256 + b*65536).

```csharp
public double[] ToJavaScriptRgbNumbersArray(this Color color)
```
Returns the color components normalized to 0..1 as "[r, g, b]".

```csharp
public double[] ToJavaScriptRgbNumbersArray(this IEnumerable<Color> colorsList)
```

```csharp
public string ToJavaScriptRgbNumbersArrayText(this Color color)
```
Renders the color as a JavaScript array literal of normalized RGB components "[r, g, b]" (0..1).

```csharp
public string ToJavaScriptRgbNumbersArrayText(this IEnumerable<Color> colorsList)
```

```csharp
public string ToJavaScriptRgbNumbersArrayText(this IEnumerable<Color> colorsList, string commentPrefix)
```

### JsArray

```csharp
public class JsArray : TextComposerLib.Code.JavaScript.JsObjectType
```

A JavaScript array value, emitted either as an element list literal "[e1, e2, ...]", a sized constructor "new Array(size)", or an empty literal "[]".

**Constructors**

```csharp
public JsArray()
```
Initializes an empty array literal "[]".

```csharp
public JsArray(JsNumber argSize)
```
Initializes a sized array constructor emitting "new Array(size)".

```csharp
public JsArray(JsType[] argElements)
```
Initializes an element-list array literal "[e1, e2, ...]".

```csharp
public JsArray(JsTypeConstructor jsCodeSource, JsArray jsVariableValue = null)
```
Initializes a `JsArray` from the given constructor, optionally carrying the value assigned to the variable.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsVariableWithNoValue { get; }` | True when this array is a variable reference with no assigned value. |
| `public bool IsVariableWithValue { get; }` | True when this array is a variable reference carrying an assigned value. |
| `public JsArray JsValue { get; }` | The value assigned to the variable when this array is a variable reference (null when the variable carries no value); otherwise this instance itself. |

**Operators**

| Operator | Description |
| --- | --- |
| `implicit operator JsArray(JsType[])` |  |
| `implicit operator JsArray(string)` |  |
| `implicit operator string(JsArray)` |  |

### JsBoolean

```csharp
public class JsBoolean : TextComposerLib.Code.JavaScript.JsPrimitiveType
```

A JavaScript boolean value. May be a boolean literal, a variable reference, or raw JavaScript text code.

**Constructors**

```csharp
public JsBoolean(bool value)
```
Initializes a boolean literal.

**Properties**

| Signature | Description |
| --- | --- |
| `public Nullable<bool> CsValue { get; }` | The boolean literal value when this is a literal; otherwise null. |
| `public bool IsVariableWithNoValue { get; }` | True when this boolean is a variable reference with no assigned value. |
| `public bool IsVariableWithValue { get; }` | True when this boolean is a variable reference carrying an assigned value. |
| `public JsBoolean JsValue { get; }` | The value assigned to the variable when this boolean is a variable reference (null when the variable carries no value); otherwise this instance itself. |

**Methods**

```csharp
public string GetCsCode()
```
Returns the equivalent C# literal expression "true" or "false".

**Operators**

| Operator | Description |
| --- | --- |
| `implicit operator JsBoolean(string)` |  |
| `implicit operator string(JsBoolean)` |  |
| `implicit operator JsBoolean(bool)` |  |

### JsExpressionFactory

```csharp
public class JsExpressionFactory
```

Factory helper for composing typed JavaScript expression variables. All members of this class are currently disabled (commented out) and reserved for a future expression API.

### JsFloat32Array

```csharp
public class JsFloat32Array : TextComposerLib.Code.JavaScript.JsObjectType
```

A JavaScript Float32Array value, emitted as "new Float32Array()" or "new Float32Array(size)".

**Constructors**

```csharp
public JsFloat32Array(JsNumber argSize = null)
```
Initializes a Float32Array constructor expression, optionally with a size.

```csharp
public JsFloat32Array(JsTypeConstructor jsCodeSource, JsFloat32Array jsVariableValue = null)
```
Initializes a `JsFloat32Array` from the given constructor, optionally carrying the value assigned to the variable.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsVariableWithNoValue { get; }` | True when this array is a variable reference with no assigned value. |
| `public bool IsVariableWithValue { get; }` | True when this array is a variable reference carrying an assigned value. |
| `public JsFloat32Array JsValue { get; }` | The value assigned to the variable when this array is a variable reference (null when the variable carries no value); otherwise this instance itself. |

**Operators**

| Operator | Description |
| --- | --- |
| `implicit operator JsFloat32Array(string)` |  |
| `implicit operator string(JsFloat32Array)` |  |

### JsNull

```csharp
public class JsNull : TextComposerLib.Code.JavaScript.JsType
```

The JavaScript null value. Use the singleton `Value` instance.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsVariableWithNoValue { get; }` | Always false; null is never a variable. |
| `public bool IsVariableWithValue { get; }` | Always false; null is never a variable. |
| `public static JsNull Value { get; }` | The singleton null value instance. |

### JsNumber

```csharp
public class JsNumber : TextComposerLib.Code.JavaScript.JsPrimitiveType
```

A JavaScript number value. May be a numeric literal, a variable reference, or raw JavaScript text code.

**Constructors**

```csharp
public JsNumber(double value)
```
Initializes a numeric literal.

**Properties**

| Signature | Description |
| --- | --- |
| `public Nullable<double> CsValue { get; }` | The numeric literal value when this number is a literal; otherwise null. |
| `public bool IsVariableWithNoValue { get; }` | True when this number is a variable reference with no assigned value. |
| `public bool IsVariableWithValue { get; }` | True when this number is a variable reference carrying an assigned value. |
| `public JsNumber JsValue { get; }` | The value assigned to the variable when this number is a variable reference (null when the variable carries no value); otherwise this instance itself. |

**Methods**

```csharp
public string GetCsCode()
```
Returns the equivalent C# source expression: double.NaN, double.PositiveInfinity, double.NegativeInfinity, or the value in general ("G") format.

**Operators**

| Operator | Description |
| --- | --- |
| `implicit operator JsNumber(string)` |  |
| `implicit operator string(JsNumber)` |  |
| `implicit operator JsNumber(double)` |  |

### JsObject

```csharp
public class JsObject : TextComposerLib.Code.JavaScript.JsObjectType
```

A JavaScript object value, composed from a properties dictionary and emitted as an object literal of the form "{key: value, ...}".

**Constructors**

```csharp
public JsObject()
```
Initializes an empty object.

```csharp
public JsObject(IReadOnlyDictionary<string, JsType> propertiesDictionary)
```

```csharp
public JsObject(JsTypeConstructor jsCodeSource, JsObject jsVariableValue = null)
```
Initializes a `JsObject` from the given constructor, optionally carrying the value assigned to the variable.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsVariableWithNoValue { get; }` | True when this object is a variable reference with no assigned value. |
| `public bool IsVariableWithValue { get; }` | True when this object is a variable reference carrying an assigned value. |
| `public JsObject JsValue { get; }` | The value assigned to the variable when this object is a variable reference (null when the variable carries no value); otherwise this instance itself. |

**Operators**

| Operator | Description |
| --- | --- |
| `implicit operator JsObject(Dictionary<string, JsType>)` |  |
| `implicit operator JsObject(string)` |  |
| `implicit operator string(JsObject)` |  |

### JsObjectType

```csharp
public class JsObjectType : TextComposerLib.Code.JavaScript.JsType
```

Base class for JavaScript non-primitive (object-like) types such as `JsObject` , `JsArray` , and `JsFloat32Array` .

### JsPrimitiveType

```csharp
public class JsPrimitiveType : TextComposerLib.Code.JavaScript.JsType
```

Base class for JavaScript primitive values (numbers, strings, booleans) that can also be rendered as C# source code.

**Methods**

```csharp
public string GetCsCode()
```
When overridden, returns the equivalent C# source expression for this value.

### JsString

```csharp
public class JsString : TextComposerLib.Code.JavaScript.JsPrimitiveType
```

A JavaScript string value. May be a string literal, a variable reference, or raw JavaScript text code.

**Constructors**

```csharp
public JsString(string value)
```
Initializes a string literal.

**Properties**

| Signature | Description |
| --- | --- |
| `public string CsValue { get; }` | The unescaped literal value when this string is a literal; otherwise null. |
| `public bool IsVariableWithNoValue { get; }` | True when this string is a variable reference with no assigned value. |
| `public bool IsVariableWithValue { get; }` | True when this string is a variable reference carrying an assigned value. |
| `public JsString JsValue { get; }` | The value assigned to the variable when this string is a variable reference (null when the variable carries no value); otherwise this instance itself. |

**Methods**

```csharp
public string GetCsCode()
```
Returns the equivalent C# string literal expression (quoted and escaped).

**Operators**

| Operator | Description |
| --- | --- |
| `implicit operator string(JsString)` |  |
| `implicit operator JsString(string)` |  |

### JsTextCode

```csharp
public class JsTextCode : TextComposerLib.Code.JavaScript.JsType
```

A JavaScript value represented by raw, unvalidated JavaScript source text.

**Constructors**

```csharp
public JsTextCode(string jsTextCode)
```
Initializes the value from raw JavaScript source text.

**Properties**

| Signature | Description |
| --- | --- |
| `public string CsValue { get; }` | The emitted JavaScript code quoted as a C# string literal. |
| `public bool IsVariableWithNoValue { get; }` | True when this text code is a variable reference with no assigned value. |
| `public bool IsVariableWithValue { get; }` | True when this text code is a variable reference carrying an assigned value. |
| `public JsTextCode JsValue { get; }` | The value assigned to the variable when this text code is a variable reference (null when the variable carries no value); otherwise this instance itself. |

**Operators**

| Operator | Description |
| --- | --- |
| `implicit operator JsTextCode(string)` |  |
| `implicit operator string(JsTextCode)` |  |

### JsTextCodeConstructor

```csharp
public class JsTextCodeConstructor : TextComposerLib.Code.JavaScript.JsTypeConstructor
```

A `JsTypeConstructor` that emits a fixed piece of raw JavaScript source text.

**Constructors**

```csharp
public JsTextCodeConstructor(string jsTextCode)
```
Initializes the constructor with the given raw JavaScript source text.

**Properties**

| Signature | Description |
| --- | --- |
| `public string JsTextCode { get; }` | The raw JavaScript source text. |

**Methods**

```csharp
public string GetJsCode()
```
Returns the raw JavaScript source text unchanged.

### JsType

```csharp
public class JsType
```

Base class for all JavaScript type values composed by this library. Each instance wraps a `JsTypeConstructor` that supplies the emitted JavaScript code (a literal, a variable reference, or raw text code).

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsConstructor { get; }` | True when this type is a literal value built by a constructor (i.e. neither a variable nor raw text code). |
| `public bool IsTextCode { get; }` | True when this type is raw JavaScript text code. |
| `public bool IsVariable { get; }` | True when this type is a reference to a named JavaScript variable. |
| `public bool IsVariableOrTextCode { get; }` | True when this type is a variable reference or raw text code. |
| `public bool IsVariableWithNoValue { get; }` | When overridden, returns true when this type is a variable with no assigned value. |
| `public bool IsVariableWithValue { get; }` | When overridden, returns true when this type is a variable that carries an assigned value. |
| `public string VariableName { get; }` | The name of the variable this type is bound to, or an empty string when this type is not a variable. |

**Methods**

```csharp
public string GetJsCode()
```
Returns the JavaScript source code of this type.

```csharp
public string ToString()
```
Returns the JavaScript source code of this type.

**Operators**

| Operator | Description |
| --- | --- |
| `implicit operator JsType(bool)` |  |
| `implicit operator JsType(byte)` |  |
| `implicit operator JsType(short)` |  |
| `implicit operator JsType(ushort)` |  |
| `implicit operator JsType(int)` |  |
| `implicit operator JsType(uint)` |  |
| `implicit operator JsType(long)` |  |
| `implicit operator JsType(ulong)` |  |
| `implicit operator JsType(float)` |  |
| `implicit operator JsType(double)` |  |
| `implicit operator JsType(string)` |  |
| `implicit operator string(JsType)` |  |
| `implicit operator JsType(Dictionary<string, JsType>)` |  |

### JsTypeConstructor

```csharp
public class JsTypeConstructor
```

Base class for objects that supply the JavaScript source code of a `JsType` value. Concrete constructors represent literals, variable references, or raw text code.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsTextCode { get; }` | True when this constructor is raw JavaScript text code. |
| `public bool IsVariable { get; }` | True when this constructor is a named variable reference. |

**Methods**

```csharp
public string GetJsCode()
```
When overridden, returns the JavaScript source code supplied by this constructor.

```csharp
public string ToString()
```
Returns the JavaScript source code supplied by this constructor.

### JsUndefined

```csharp
public class JsUndefined : TextComposerLib.Code.JavaScript.JsType
```

The JavaScript undefined value. Use the singleton `Value` instance.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsVariableWithNoValue { get; }` | Always false; undefined is never a variable. |
| `public bool IsVariableWithValue { get; }` | Always false; undefined is never a variable. |
| `public static JsUndefined Value { get; }` | The singleton undefined value instance. |

### JsVariableConstructor

```csharp
public class JsVariableConstructor : TextComposerLib.Code.JavaScript.JsTypeConstructor
```

A `JsTypeConstructor` that emits a reference to a named JavaScript variable.

**Constructors**

```csharp
public JsVariableConstructor(string jsVariableName)
```
Initializes the constructor with the given variable name.

**Properties**

| Signature | Description |
| --- | --- |
| `public string JsVariableName { get; }` | The name of the referenced JavaScript variable. |

**Methods**

```csharp
public string GetJsCode()
```
Returns the variable name.

## `TextComposerLib.Code.JavaScript.LibraryComposers`

### JsClassConstructorData

```csharp
public class JsClassConstructorData : TextComposerLib.Code.JavaScript.LibraryComposers.JsClassMemberDefinitionData
```

Describes a JavaScript class constructor member of a parsed library class.

**Properties**

| Signature | Description |
| --- | --- |
| `public List<JsFunctionArgumentData> ArgumentDataList { get; }` | The constructor's argument descriptions. |
| `public string MemberJsName { get; }` | Always empty; constructors carry no member name. |

### JsClassDefinitionData

```csharp
public class JsClassDefinitionData
```

Describes a single class of a parsed JavaScript library: its constructor, static/instance properties and methods, and its position in the class hierarchy.

**Properties**

| Signature | Description |
| --- | --- |
| `public JsClassNameData ClassNameData { get; }` | The class's name data. |
| `public JsClassConstructorData ConstructorData { get; }` | The class's constructor data, or null when it defines none. |
| `public bool GenerateCode { get; }` | True when wrapper code should be generated for this class. |
| `public bool HasConstructor { get; }` | True when the class defines a constructor; when true, `ConstructorData` is not null. |
| `public JsLibraryData LibraryData { get; }` | The library containing this class. |
| `public IEnumerable<JsClassMethodDefinitionData> MethodsData { get; }` | The class's instance methods. |
| `public IEnumerable<JsClassPropertyDefinitionData> PropertiesData { get; }` | The class's instance properties. |
| `public IEnumerable<JsClassMethodDefinitionData> StaticMethodsData { get; }` | The class's static methods. |
| `public IEnumerable<JsClassPropertyDefinitionData> StaticPropertiesData { get; }` | The class's static properties. |
| `public JsClassDefinitionData SuperClassData { get; }` | The class's superclass definition, or null when the library has no such class. |
| `public JsClassNameData SuperClassNameData { get; }` | The class's superclass name data. |

**Methods**

```csharp
public JsClassDefinitionData AddMethod(JsClassMethodDefinitionData methodData)
```
Adds a method to the class's static or instance method collection depending on its declaration.

```csharp
public JsClassDefinitionData AddPropertyGet(JsClassPropertyDefinitionData propertyData)
```
Adds a property with a getter, or marks the existing one as readable when the name already exists.

```csharp
public JsClassDefinitionData AddPropertyGetSet(JsClassPropertyDefinitionData propertyData)
```
Adds a property with both getter and setter, or marks the existing one as get/set when the name already exists.

```csharp
public JsClassDefinitionData AddPropertySet(JsClassPropertyDefinitionData propertyData)
```
Adds a property with a setter, or marks the existing one as writable when the name already exists.

```csharp
public bool ContainsMethod(bool isStatic, string methodName)
```
Returns true when the class contains a method with the given name, searching static or instance members.

```csharp
public bool ContainsProperty(bool isStatic, string propertyName)
```
Returns true when the class contains a property with the given name, searching static or instance members.

```csharp
public JsClassDefinitionData CreateBuiltInSubClass(string className, bool generateCode)
```
Creates a built-in subclass of this class (not tied to the library's own namespace).

```csharp
public JsClassDefinitionData CreateLibrarySubClass(string className, bool generateCode)
```
Creates a subclass of this class; when code generation is requested, the subclass is parented under the library's own JavaScript namespace, otherwise it is created as a built-in class.

```csharp
public JsClassDefinitionData SetConstructor(JsClassConstructorData constructorData)
```
Sets the class's constructor data; throws `InvalidOperationException` when a constructor is already set.

```csharp
public string ToString()
```
Returns the class's JavaScript name.

### JsClassMemberDefinitionData

```csharp
public class JsClassMemberDefinitionData
```

Base class describing a single member (constructor, method, or property) of a parsed JavaScript library class.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsComputed { get; set; }` | True when the member is computed (e.g. a getter). |
| `public bool IsStatic { get; set; }` | True when the member is declared static. |
| `public string MemberCsName { get; }` | The member's C# name (the Pascal-cased JavaScript name). |
| `public string MemberJsName { get; }` | When overridden, the member's JavaScript name. |
| `public JsClassDefinitionData ParentClassData { get; }` | The class owning this member. |

### JsClassMethodBodyData

```csharp
public class JsClassMethodBodyData
```

Describes the parsed body of a JavaScript class method, giving access to its JSON syntax tree, its arguments, and the constants visible to it.

**Properties**

| Signature | Description |
| --- | --- |
| `public IReadOnlyDictionary<string, JsFunctionArgumentData> Arguments { get; set; }` | The method's arguments, keyed by JavaScript argument name. |
| `public JsClassDefinitionData ClassData { get; }` | The class owning the method. |
| `public IReadOnlyDictionary<string, JsConstantDefinitionData> GlobalConstants { get; }` | The library-level constants visible inside the method body. |
| `public JToken JsonTree { get; set; }` | The method body's JSON syntax tree, or null when the method has no body. |
| `public JsLibraryData LibraryData { get; }` | The library containing the method's class. |
| `public IReadOnlyDictionary<string, JsConstantDefinitionData> LocalConstants { get; set; }` | The constants declared inside the method body, keyed by name. |

**Methods**

```csharp
public JsClassNameData GetIdentifierType(string identifierName)
```
Resolves the class type of an identifier by looking it up first in local constants, then in arguments, then in global constants; falls back to the library's generic type class.

```csharp
public IEnumerable<JToken> GetReturnArgumentTrees()
```
Returns the JSON trees of the arguments of all return statements in the method body.

### JsClassMethodDefinitionData

```csharp
public class JsClassMethodDefinitionData : TextComposerLib.Code.JavaScript.LibraryComposers.JsClassMemberDefinitionData
```

Describes a JavaScript class method member of a parsed library class.

**Properties**

| Signature | Description |
| --- | --- |
| `public List<JsFunctionArgumentData> ArgumentDataList { get; }` | The method's argument descriptions. |
| `public string MemberJsName { get; }` | The method's JavaScript name. |
| `public bool ReturnsGenericClassType { get; }` | True when the method returns the library's generic type class. |
| `public bool ReturnsParentClassType { get; }` | True when the method returns an instance of its own parent class. |
| `public JsClassNameData ReturnType { get; }` | The method's return class type. |

### JsClassNameData

```csharp
public class JsClassNameData : IEquatable<JsClassNameData>
```

Identifies a class of a parsed JavaScript library by its (optionally parent-qualified) JavaScript name, and derives the corresponding C# wrapper names.

**Properties**

| Signature | Description |
| --- | --- |
| `public string ClassConstructorCsName { get; }` | The C# name of the class's constructor wrapper. |
| `public string ClassCsName { get; }` | The C# wrapper class name, "Js" + the JavaScript class name. |
| `public JsClassDefinitionData ClassData { get; }` | The class's definition data, or null when the library has no such class. |
| `public string ClassJsFullName { get; }` | The parent-qualified JavaScript class name, e.g. "parent.class". |
| `public string ClassJsName { get; }` | The JavaScript name of the class. |
| `public string ClassJsParentName { get; }` | The JavaScript name of the class's parent namespace/class, or an empty string. |
| `public bool HasParentName { get; }` | True when the class has a parent name. |
| `public JsLibraryData LibraryData { get; }` | The library containing the class. |

**Methods**

```csharp
public JsClassNameData <Clone>$()
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(JsClassNameData other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```
Returns the JavaScript class name.

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(JsClassNameData, JsClassNameData)` |  |
| `operator !=(JsClassNameData, JsClassNameData)` |  |

### JsClassPropertyDefinitionData

```csharp
public class JsClassPropertyDefinitionData : TextComposerLib.Code.JavaScript.LibraryComposers.JsClassMemberDefinitionData
```

Describes a JavaScript class property member of a parsed library class.

**Properties**

| Signature | Description |
| --- | --- |
| `public JsValueData DefaultValue { get; }` | The property's default value, or null when it has none. |
| `public bool HasGetMethod { get; }` | True when the property has a getter. |
| `public bool HasSetMethod { get; }` | True when the property has a setter. |
| `public string MemberJsName { get; }` | The property's JavaScript name. |
| `public string PrivateFieldCsName { get; }` | The C# name of the private backing field ("_" + camel-cased JavaScript name). |
| `public JsClassNameData PropertyType { get; }` | The property's class type. |

### JsConstantDefinitionData

```csharp
public class JsConstantDefinitionData
```

Describes a named constant of a parsed JavaScript library.

**Properties**

| Signature | Description |
| --- | --- |
| `public JsClassNameData ConstantType { get; }` | The constant's class type. |
| `public string CsVariableName { get; }` | The C# variable name ("$" replaced by "_", then Pascal-cased). |
| `public bool IsReferenced { get; }` | True when the constant is referenced by generated code. |
| `public string JsConstantName { get; }` | The constant's JavaScript name. |
| `public JsValueData ValueData { get; }` | The constant's value description. |

### JsFunctionArgumentData

```csharp
public class JsFunctionArgumentData
```

Describes a single argument of a JavaScript function or class constructor in a parsed library.

**Properties**

| Signature | Description |
| --- | --- |
| `public string ArgumentCsName { get; }` | The argument's C# parameter name ("arg" + Pascal-cased JavaScript name). |
| `public string ArgumentJsName { get; }` | The argument's JavaScript name. |
| `public JsClassNameData ArgumentType { get; }` | The argument's class type. |
| `public JsValueData DefaultValue { get; }` | The argument's default value, if any. |
| `public string DefaultValueJsCode { get; }` | The default value's JavaScript code, or an empty string when there is none. |

### JsLibraryData

```csharp
public class JsLibraryData
```

The parsed data model of a JavaScript library: its named constants and classes, plus the built-in class hierarchy (Type, PrimitiveType, ObjectType, Boolean, Number, String, Object, Array, Float32Array) created automatically for every library.

**Constructors**

```csharp
public JsLibraryData(string libraryJsName)
```
Initializes the library with the given JavaScript name and registers the built-in class hierarchy.

**Properties**

| Signature | Description |
| --- | --- |
| `public JsClassDefinitionData ArrayClassData { get; }` | The built-in "Array" class definition. |
| `public JsClassNameData ArrayClassNameData { get; }` | The class name data of the built-in "Array" class. |
| `public JsClassDefinitionData BooleanClassData { get; }` | The built-in "Boolean" class definition. |
| `public JsClassNameData BooleanClassNameData { get; }` | The class name data of the built-in "Boolean" class. |
| `public IEnumerable<JsClassDefinitionData> Classes { get; }` | The library's class definitions. |
| `public IEnumerable<JsConstantDefinitionData> Constants { get; }` | The library's named constants. |
| `public IReadOnlyDictionary<string, JsConstantDefinitionData> ConstantsDictionary { get; }` | The library's named constants, keyed by constant name. |
| `public JsClassDefinitionData Float32ArrayClassData { get; }` | The built-in "Float32Array" class definition. |
| `public JsClassNameData Float32ArrayClassNameData { get; }` | The class name data of the built-in "Float32Array" class. |
| `public string LibraryJsName { get; }` | The library's JavaScript name. |
| `public JsClassDefinitionData NumberClassData { get; }` | The built-in "Number" class definition. |
| `public JsClassNameData NumberClassNameData { get; }` | The class name data of the built-in "Number" class. |
| `public JsClassDefinitionData ObjectClassData { get; }` | The built-in "Object" class definition. |
| `public JsClassNameData ObjectClassNameData { get; }` | The class name data of the built-in "Object" class. |
| `public JsClassDefinitionData ObjectTypeClassData { get; }` | The built-in "ObjectType" class definition. |
| `public JsClassNameData ObjectTypeClassNameData { get; }` | The class name data of the built-in "ObjectType" class. |
| `public JsClassDefinitionData PrimitiveTypeClassData { get; }` | The built-in "PrimitiveType" class definition. |
| `public JsClassNameData PrimitiveTypeClassNameData { get; }` | The class name data of the built-in "PrimitiveType" class. |
| `public JsClassDefinitionData StringClassData { get; }` | The built-in "String" class definition. |
| `public JsClassNameData StringClassNameData { get; }` | The class name data of the built-in "String" class. |
| `public JsClassDefinitionData TypeClassData { get; }` | The root "Type" class definition of the built-in class hierarchy. |
| `public JsClassNameData TypeClassNameData { get; }` | The class name data of the root "Type" class. |

**Methods**

```csharp
public JsLibraryData AddClass(JsClassDefinitionData classData)
```
Adds the given class definition to the library.

```csharp
public JsLibraryData AddConstant(JsConstantDefinitionData variableData)
```
Adds the given constant definition to the library.

```csharp
public bool ContainsClass(string className)
```
Returns true when the library contains a class with the given name.

```csharp
public JsClassDefinitionData GetClassData(string className)
```
Returns the class definition with the given JavaScript class name.

```csharp
public JsClassDefinitionData GetClassData(JsClassNameData classNameData)
```
Returns the class definition matching the given class name data.

```csharp
public bool TryGetClassData(string className, JsClassDefinitionData out classData)
```

```csharp
public bool TryGetClassData(JsClassNameData classNameData, JsClassDefinitionData out classData)
```

```csharp
public bool TryGetConstantData(string variableName, JsConstantDefinitionData out variableData)
```

### JsLibraryParsingUtils

```csharp
public class JsLibraryParsingUtils
```

These two pages are useful for constructing and testing JSON query strings: https://support.smartbear.com/readyapi/docs/testing/jsonpath-reference.html https://jsonpath.com/

**Methods** (extension methods)

```csharp
public JsClassConstructorData ParseClassConstructorDefinition(this JsLibraryData libraryData, JsClassDefinitionData classData, JToken jsonTree)
```
Parses a class-constructor JSON AST node into a constructor description, including its arguments and any instance properties assigned inside its body.

```csharp
public JsClassDefinitionData ParseClassDefinition(this JsLibraryData libraryData, JToken jsonTree)
```
Parses a class-declaration JSON AST node into a full class definition, dispatching each member to the matching constructor, method, getter, or setter parser.

```csharp
public void ParseClassMethodBody(this JsLibraryData libraryData, JsClassDefinitionData classData, List<JsFunctionArgumentData> argumentDataList, JToken jsonTree)
```

```csharp
public JsClassMethodBodyData ParseClassMethodBodyData(this JsClassDefinitionData classData, IEnumerable<JsFunctionArgumentData> argumentsList, JToken jsonTree)
```

```csharp
public JsClassMethodDefinitionData ParseClassMethodDefinition(this JsClassDefinitionData classData, JToken jsonTree)
```
Parses a class-method JSON AST node into a method description, including its arguments, its inferred return type, and any instance properties assigned inside its body.

```csharp
public JsClassNameData ParseClassMethodReturnType(this JsClassMethodBodyData classMethodBodyData)
```
Infers a method's return class type from its body: "return this;" yields the parent class, "return identifier;" yields the identifier's resolved type, and anything else falls back to the library's generic "Type" class.

```csharp
public JsClassPropertyDefinitionData ParseClassPropertyDefinition(this JsClassDefinitionData classData, JToken jsonTree)
```
Parses a class-member JSON AST node (getter or setter) into a property description. The property type is not deduced from the body and falls back to the library's generic type class.

```csharp
public JsConstantDefinitionData ParseConstantDefinition(this JsLibraryData libraryData, JToken jsonTree)
```
Parses a single variable declarator JSON AST node into a constant definition; a missing initializer becomes an empty object value.

```csharp
public IEnumerable<JsConstantDefinitionData> ParseConstantDefinitions(this JsLibraryData libraryData, JToken jsonTree)
```
Parses all "const" variable declarations (skipping names starting with "_") in the given JSON AST into constant definitions.

```csharp
public JsFunctionArgumentData ParseFunctionArgument(this JsLibraryData libraryData, JToken jsonTree)
```
Parses a function-parameter JSON AST node ("Identifier" or "AssignmentPattern") into an argument description, using the assignment's right side as the argument's default value.

```csharp
public JsValueData ParseValue(this JsLibraryData libraryData, JToken jsonToken)
```
Parses a JSON AST value token (literal, identifier, new-expression, array/object expression, etc.) into a `JsValueData` description, resolving known library constants and class names along the way. Unrecognized tokens produce a `JsValueGeneralData` .

### JsValueClassConstructorData

```csharp
public class JsValueClassConstructorData : TextComposerLib.Code.JavaScript.LibraryComposers.JsValueData
```

A value described as a constructor call of a library class, carrying the constructor's parameter values.

**Constructors**

```csharp
public JsValueClassConstructorData(JsClassNameData valueType)
```
Initializes the constructor value for the given class type.

**Properties**

| Signature | Description |
| --- | --- |
| `public List<JsValueData> ParametersList { get; }` | The constructor call's parameter value descriptions. |

**Methods**

```csharp
public string GetCsCode()
```
Returns the C# constructor call text, e.g. "new JsClass(arg1, arg2)".

```csharp
public string GetJsCode()
```
Returns the JavaScript constructor call text, e.g. "new parent.Class(arg1, arg2)".

### JsValueConstantData

```csharp
public class JsValueConstantData : TextComposerLib.Code.JavaScript.LibraryComposers.JsValueData
```

A value that refers to a named library constant.

**Properties**

| Signature | Description |
| --- | --- |
| `public string CsName { get; }` | The constant's C# name ("$" replaced by "_", then Pascal-cased). |
| `public string JsName { get; }` | The constant's JavaScript name. |
| `public JsValueData ValueData { get; }` | The referenced constant's value description. |

**Methods**

```csharp
public string GetCsCode()
```
Returns the C# reference text "ThreeJsConstants.<CsName>".

```csharp
public string GetJsCode()
```
Returns the constant's JavaScript name.

### JsValueData

```csharp
public class JsValueData
```

Base class for value descriptions of a parsed JavaScript library. Each value has a class type and can be rendered both as JavaScript and as the equivalent C# expression.

**Properties**

| Signature | Description |
| --- | --- |
| `public JsClassNameData ValueType { get; }` | The value's class type. |

**Methods**

```csharp
public string GetCsCode()
```
When overridden, returns the equivalent C# expression of this value.

```csharp
public string GetJsCode()
```
When overridden, returns the JavaScript code of this value.

### JsValueGeneralData

```csharp
public class JsValueGeneralData : TextComposerLib.Code.JavaScript.LibraryComposers.JsValueData
```

A general-purpose value of a parsed library, described only by its JSON syntax tree; rendered as an empty object.

**Properties**

| Signature | Description |
| --- | --- |
| `public JToken JsonTree { get; }` | The value's JSON syntax tree. |

**Methods**

```csharp
public string GetCsCode()
```
Returns the C# expression "new JsObject()".

```csharp
public string GetJsCode()
```
Returns the empty object literal "{}".

### JsValueObjectConstructorData

```csharp
public class JsValueObjectConstructorData : TextComposerLib.Code.JavaScript.LibraryComposers.JsValueData, IReadOnlyDictionary<string, JsValueData>, IReadOnlyCollection<KeyValuePair<string, JsValueData>>, IEnumerable<KeyValuePair<string, JsValueData>>, IEnumerable
```

A value described as an object literal with named property values, e.g. "{x: 1, y: 2}". Implements `IReadOnlyDictionary<T>` over the properties.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of properties in the object. |
| `public JsValueData Item { get; }` |  |
| `public IEnumerable<string> Keys { get; }` | The property names of the object. |
| `public IEnumerable<JsValueData> Values { get; }` | The property values of the object. |

**Methods**

```csharp
public JsValueObjectConstructorData Add(string name, JsValueData value)
```
Adds a property with the given name and value.

```csharp
public JsValueObjectConstructorData Clear()
```
Removes all properties from the object.

```csharp
public bool ContainsKey(string key)
```
Returns true when the object contains a property with the given key.

```csharp
public string GetCsCode()
```
Returns the C# expression building an equivalent JsObject dictionary ending with ".AsJsObject()"; an empty object renders as "new JsObject()".

```csharp
public IEnumerator<KeyValuePair<string, JsValueData>> GetEnumerator()
```
Returns an enumerator over the property name/value pairs.

```csharp
public string GetJsCode()
```
Returns the JavaScript object literal text, e.g. "{x: 1, y: 2}"; an empty object renders as "{}".

```csharp
public bool TryGetValue(string key, JsValueData out value)
```

### JsValuePrimitiveData

```csharp
public class JsValuePrimitiveData : TextComposerLib.Code.JavaScript.LibraryComposers.JsValueData
```

A primitive value of a parsed library, wrapping a `JsPrimitiveType` literal expression.

**Properties**

| Signature | Description |
| --- | --- |
| `public JsPrimitiveType PrimitiveExpression { get; }` | The wrapped primitive literal expression, or null for a JavaScript null literal. |

**Methods**

```csharp
public string GetCsCode()
```
Returns the C# expression wrapping the primitive's C# code with the matching AsJs* extension (e.g. "(5).AsJsNumber()"); a null expression renders as "new JsObject()".

```csharp
public string GetJsCode()
```
Returns the wrapped primitive's JavaScript code; a null expression renders as "null".

### JsVariableDeclarationKind

```csharp
public enum JsVariableDeclarationKind : System.Enum, IComparable, ISpanFormattable, IFormattable, IConvertible
```

The JavaScript variable declaration keywords.

**Values**

| Name | Description |
| --- | --- |
| `Const` | The "const" declaration. |
| `Let` | The "let" declaration. |
| `Var` | The "var" declaration. |

## `TextComposerLib.Code.JavaScript.LibraryComposers.ThreeJs`

### ThreeJsLibraryComposer

```csharp
public class ThreeJsLibraryComposer
```

Parses three.js JavaScript source files into a `JsLibraryData` model and generates the C# wrapper classes (constants class, object factory, and per-class files) from templates.

**Methods** (extension methods)

```csharp
public static void Execute()
```
Runs the full pipeline: parses the three.js source files from a hard-coded path, generates the C# wrapper files into the same folder, and prints a summary to the console.

## `TextComposerLib.Code.JavaScript.Obsolete`

### JsCodeComponent

```csharp
public class JsCodeComponent
```

Base class for obsolete JavaScript code components: a named three.js-style object that can render itself as JavaScript constructor code. Superseded by the JsType-based API.

**Properties**

| Signature | Description |
| --- | --- |
| `public string DefaultParentName { get; set; }` | The default parent name qualifying the class name (e.g. "THREE"); may be empty. |
| `public string JavaScriptClassName { get; }` | When overridden, the JavaScript class name of this component. |
| `public string JavaScriptVariableName { get; set; }` | The JavaScript variable name assigned to the component; when empty the code is emitted inline. |

**Methods**

```csharp
public string GetJavaScriptCode()
```
When overridden, returns the component's JavaScript code.

```csharp
public string GetJavaScriptVariableNameOrCode()
```
Returns the component's variable name when set, otherwise its generated JavaScript code.

```csharp
public string ToString()
```
Returns the component's generated JavaScript code.

### JsCodeComponentSimple

```csharp
public class JsCodeComponentSimple : TextComposerLib.Code.JavaScript.Obsolete.JsCodeComponent
```

An obsolete JavaScript code component rendered as a simple constructor call "new [parent.]Class(arguments)" or "const name = new [parent.]Class(arguments)". Superseded by the JsType-based API.

**Methods**

```csharp
public string GetJavaScriptCode()
```
Returns the component's JavaScript constructor code, optionally assigned to a const variable.

```csharp
public string GetJavaScriptSetMethodCode(string prefixText)
```
Returns a JavaScript "<prefix>.set(arguments);" statement for this component.

### JsCodeComponentUtils

```csharp
public class JsCodeComponentUtils
```

Obsolete extension methods for the JsCodeComponent API: attribute value setting on `JavaScriptAttributesDictionary` , and number/color/component-to-text conversions for JavaScript output. Superseded by `JavaScriptCodeUtils` .

**Methods** (extension methods)

```csharp
public string GetHtmlCode(this IJsCodeHtmlPageGenerator scriptGenerator)
```
Generates the full HTML page by filling the generator's template with the page title, the JavaScript includes, and the generated JavaScript code.

```csharp
public void SaveHtmlCode(this IJsCodeHtmlPageGenerator scriptGenerator, string filePath)
```
Writes the generator's complete HTML page to the given file.

```csharp
public void SaveJavaScriptCode(this IJsCodeHtmlPageGenerator scriptGenerator, string filePath)
```
Writes the generator's JavaScript code to the given file.

```csharp
public JavaScriptAttributesDictionary SetNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, IEnumerable<int> value, string valueDefault)
```

```csharp
public JavaScriptAttributesDictionary SetNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, IEnumerable<double> value, string valueDefault)
```

```csharp
public JavaScriptAttributesDictionary SetRgbaNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value)
```
Sets the attribute with the given key to the color's normalized RGBA numbers array literal "[r, g, b, a]".

```csharp
public JavaScriptAttributesDictionary SetRgbaNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value, Color valueDefault)
```
Sets the attribute with the given key to the color's normalized RGBA numbers array literal, with the given default color literal.

```csharp
public JavaScriptAttributesDictionary SetRgbHexValue(this JavaScriptAttributesDictionary composer, string key, Color value)
```
Sets the attribute with the given key to the color's RGB hex literal (e.g. "0x00ff00").

```csharp
public JavaScriptAttributesDictionary SetRgbHexValue(this JavaScriptAttributesDictionary composer, string key, Color value, Color valueDefault)
```
Sets the attribute with the given key to the color's RGB hex literal, with the given default color literal.

```csharp
public JavaScriptAttributesDictionary SetRgbNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value)
```
Sets the attribute with the given key to the color's normalized RGB numbers array literal "[r, g, b]".

```csharp
public JavaScriptAttributesDictionary SetRgbNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value, Color valueDefault)
```
Sets the attribute with the given key to the color's normalized RGB numbers array literal, with the given default color literal.

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, double value)
```
Sets the attribute with the given key to the double's text (general format), with default text "0".

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, int value)
```
Sets the attribute with the given key to the integer's text, with default text "0".

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, bool value)
```
Sets the attribute with the given key to "true" or "false".

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, JsCodeComponent value)
```
Sets the attribute with the given key to the component's variable name or code.

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, double value, double valueDefault)
```
Sets the attribute with the given key to the double's text (general format), with the given default text.

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, int value, int valueDefault)
```
Sets the attribute with the given key to the integer's text, with the given default text.

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, bool value, bool valueDefault)
```
Sets the attribute with the given key to "true" or "false", with the given default text.

```csharp
public JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, JsCodeComponent value, JsCodeComponent valueDefault)
```
Sets the attribute with the given key to the component's variable name or code, with the given default component.

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<int> numbersList)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<double> numbersList)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<int> numbersList, int valuesPerLine)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<double> numbersList, int valuesPerLine)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<int> numbersList, int valuesPerLine, string commentPrefix)
```

```csharp
public string ToJavaScriptNumbersArrayText(this IEnumerable<double> numbersList, int valuesPerLine, string commentPrefix)
```

```csharp
public string ToJavaScriptObjectsArrayText(this IEnumerable<JsCodeComponentWithAttributes> elementsList)
```

```csharp
public double[] ToJavaScriptRgbaNumbersArray(this Color color)
```
Returns the color components normalized to 0..1 as "[r, g, b, a]".

```csharp
public double[] ToJavaScriptRgbaNumbersArray(this IEnumerable<Color> colorsList)
```

```csharp
public string ToJavaScriptRgbaNumbersArrayText(this Color color)
```
Renders the color as a JavaScript array literal of normalized RGBA components "[r, g, b, a]".

```csharp
public string ToJavaScriptRgbaNumbersArrayText(this IEnumerable<Color> colorsList)
```

```csharp
public string ToJavaScriptRgbaNumbersArrayText(this IEnumerable<Color> colorsList, string commentPrefix)
```

```csharp
public string ToJavaScriptRgbHexText(this Color color)
```
Returns the color as a hex literal of the form "0xrrggbb".

```csharp
public int ToJavaScriptRgbInteger(this Color color)
```
Returns the color as a packed RGB integer (r + g*256 + b*65536).

```csharp
public double[] ToJavaScriptRgbNumbersArray(this Color color)
```
Returns the color components normalized to 0..1 as "[r, g, b]".

```csharp
public double[] ToJavaScriptRgbNumbersArray(this IEnumerable<Color> colorsList)
```

```csharp
public string ToJavaScriptRgbNumbersArrayText(this Color color)
```
Renders the color as a JavaScript array literal of normalized RGB components "[r, g, b]".

```csharp
public string ToJavaScriptRgbNumbersArrayText(this IEnumerable<Color> colorsList)
```

```csharp
public string ToJavaScriptRgbNumbersArrayText(this IEnumerable<Color> colorsList, string commentPrefix)
```

### JsCodeComponentWithAttributes

```csharp
public class JsCodeComponentWithAttributes : TextComposerLib.Code.JavaScript.Obsolete.JsCodeComponent
```

An obsolete JavaScript code component rendered as a constructor call with an attributes dictionary (rendered as an object literal) followed by per-attribute assignment statements. Superseded by the JsType-based API.

**Properties**

| Signature | Description |
| --- | --- |
| `public string Description { get; set; }` | An optional description emitted as a "// " comment above the component code. |

**Methods**

```csharp
public string GetJavaScriptCode()
```
Returns the component's JavaScript code: constructor call with attributes, per-attribute assignments, and any additional code.

```csharp
public void UpdateComponentAttributes(JavaScriptAttributesDictionary attributesDictionary)
```
When overridden, fills the dictionary with attributes assigned to the component after construction.

```csharp
public void UpdateConstructorAttributes(JavaScriptAttributesDictionary attributesDictionary)
```
When overridden, fills the dictionary with attributes passed to the component's constructor.

## `TextComposerLib.Code.Matlab`

### ComplexOf<T>

```csharp
public struct ComplexOf<T> : IEquatable<ComplexOf<T>>
```

A structure representing a complex number where real and imaginary parts are of type T.

**Properties**

| Signature | Description |
| --- | --- |
| `public T Imaginary { get; }` | Gets imaginary part. |
| `public T Real { get; }` | Gets real part. |

**Methods**

```csharp
public bool Equals(ComplexOf<T> other)
```

```csharp
public bool Equals(object obj)
```
Equality check.

```csharp
public int GetHashCode()
```
Gets has code of the number.

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(ComplexOf<T>, ComplexOf<T>)` |  |
| `operator !=(ComplexOf<T>, ComplexOf<T>)` |  |

### CompressionUsage

```csharp
public enum CompressionUsage : System.Enum, IComparable, ISpanFormattable, IFormattable, IConvertible
```

Describes compression usage strategy for writing files.

**Values**

| Name | Description |
| --- | --- |
| `Never` | Never use compression. |
| `Always` | Always use compression. |

### DataBuilder

```csharp
public class DataBuilder
```

Class for building arrays that later can be written to a .mat file.

**Constructors**

```csharp
public DataBuilder()
```

**Methods**

```csharp
public IArrayOf<T> NewArray<T>(int[] dimensions)
```

```csharp
public IArrayOf<T> NewArray<T>(T[] data, int[] dimensions)
```

```csharp
public ICellArray NewCellArray(int[] dimensions)
```
Create a new cell array.

```csharp
public ICharArray NewCharArray(string contents)
```
Create a new character array.

```csharp
public ICharArray NewCharArray(string contents, int[] dimensions)
```
Create a new character array of specified dimensions.

```csharp
public IArray NewEmpty()
```
Create a new empty array.

```csharp
public IMatFile NewFile(IEnumerable<IVariable> variables)
```

```csharp
public ISparseArrayOf<T> NewSparseArray<T>(int[] dimensions)
```

```csharp
public IStructureArray NewStructureArray(IEnumerable<string> fields, int[] dimensions)
```

```csharp
public IVariable NewVariable(string name, IArray value, bool isGlobal = false)
```
Create a new variable.

### DatetimeAdapter

```csharp
public class DatetimeAdapter
```

A better interface for using datetime objects.

**Constructors**

```csharp
public DatetimeAdapter(IArray array)
```
Initializes a new instance of the `DatetimeAdapter` class.

**Properties**

| Signature | Description |
| --- | --- |
| `public int[] Dimensions { get; }` | Gets datetime array dimensions. |
| `public Nullable<DateTimeOffset> Item { get; }` |  |

### DimensionCalculator

```csharp
public class DimensionCalculator
```

Extension method related to dimension calculations.

**Methods** (extension methods)

```csharp
public int DimFlatten(this int[] dimensions, int[] indices)
```
Convert a sequence of indices into a single index (according to Matlab rules).

```csharp
public int NumberOfElements(this int[] dimensions)
```
Calculate the number of elements in an array given its dimensions.

```csharp
public Array UnflattenArray<T>(this int[] dimensions, T[] data)
```

### DurationAdapter

```csharp
public class DurationAdapter
```

A better interface for using duration objects.

**Constructors**

```csharp
public DurationAdapter(IArray array)
```
Initializes a new instance of the `DurationAdapter` class.

**Properties**

| Signature | Description |
| --- | --- |
| `public int[] Dimensions { get; }` | Gets duration array dimensions. |
| `public TimeSpan Item { get; }` |  |

### HandlerException

```csharp
public class HandlerException : System.Exception, ISerializable
```

Exception related to Matlab data handling.

**Constructors**

```csharp
public HandlerException(string message, Exception innerException = null)
```
Initializes a new instance of the `HandlerException` class.

### IArray

```csharp
public interface IArray
```

Parent data accessing interface for all Matlab classes.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | Gets the total number of elements in the array. |
| `public int[] Dimensions { get; }` | Gets dimensions of the array. |
| `public bool IsEmpty { get; }` | Gets a value indicating whether the array is empty. |

**Methods**

```csharp
public double[,] ConvertTo2dDoubleArray()
```
Tries to convert the array to a 2-dimensional array of Double values.

```csharp
public Complex[] ConvertToComplexArray()
```
Tries to convert the array to an array of Complex values.

```csharp
public double[] ConvertToDoubleArray()
```
Tries to convert the array to an array of Double values.

```csharp
public Array ConvertToMultidimensionalDoubleArray()
```
Tries to convert the array to a multidimensional array of Double values.

### IArrayOf<T>

```csharp
public interface IArrayOf<T> : IArray
```

An interface providing access to array's contents.

> Possible values of T * for numerical arrays: Int8, UInt8, Int16, UInt16, Int32, UInt32, Int64, UInt64, Single, Double, ComplexOf<TReal> (where TReal is one of Int8, UInt8, Int16, UInt16, Int32, UInt32, Int64, UInt64, Single), Complex; * for sparse arrays: Double, Complex, Boolean; * for character arrays: UInt8, UInt16, Char; * for logical arrays: Boolean; * for cell arrays: IArray; * for structure arrays: IReadOnlyDictionary<string, IArray>.

**Properties**

| Signature | Description |
| --- | --- |
| `public T[] Data { get; }` | Gets all data as an array. |
| `public T Item { get; set; }` |  |

### ICellArray

```csharp
public interface ICellArray : IArrayOf<IArray>, IArray
```

Matlab's cell array.

### ICharArray

```csharp
public interface ICharArray : IArrayOf<char>, IArray
```

Matlab's character array.

**Properties**

| Signature | Description |
| --- | --- |
| `public string String { get; }` | Gets the contained string. |

### IMatFile

```csharp
public interface IMatFile
```

An interface for accessing the contents of .mat files.

**Properties**

| Signature | Description |
| --- | --- |
| `public IVariable Item { get; set; }` |  |
| `public IVariable[] Variables { get; }` | Gets a list of variables present in the file. |

**Methods**

```csharp
public bool TryGetVariable(string name, IVariable out variable)
```

### IMatObject

```csharp
public interface IMatObject : IArrayOf<IReadOnlyDictionary<string, IArray>>, IArray
```

An interface to access Matlab objects (more precisely, "object arrays"). This is very similar to the `IStructureArray` interface: an object holds fields that you can access, and the name of its class. Additionally, you can treat is as an array of dictionaries mapping field names to contents of fields.

**Properties**

| Signature | Description |
| --- | --- |
| `public string ClassName { get; }` | Gets the name of object's class. |
| `public IEnumerable<string> FieldNames { get; }` | Gets the names of object's fields. |
| `public IArray Item { get; set; }` |  |

### ISparseArrayOf<T>

```csharp
public interface ISparseArrayOf<T> : IArrayOf<T>, IArray
```

Matlab's sparse array.

> Possible values of T: Double, Complex, Boolean.

**Properties**

| Signature | Description |
| --- | --- |
| `public IReadOnlyDictionary<ValueTuple<int, int>, T> Data { get; }` | Gets a dictionary mapping indices to values. |

### IStructureArray

```csharp
public interface IStructureArray : IArrayOf<IReadOnlyDictionary<string, IArray>>, IArray
```

Matlab's structure array.

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<string> FieldNames { get; }` | Gets a list of all fields in the structure. |
| `public IArray Item { get; set; }` |  |

### IVariable

```csharp
public interface IVariable
```

An interface for accessing the variable contents.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsGlobal { get; }` | Gets a value indicating whether the variable is global. |
| `public string Name { get; set; }` | Gets or sets the name of the variable. |
| `public IArray Value { get; }` | Gets the value of the variable. |

### MatFileReader

```csharp
public class MatFileReader
```

Class for reading .mat files.

**Constructors**

```csharp
public MatFileReader(Stream stream)
```
Initializes a new instance of the `MatFileReader` class with a stream.

**Methods**

```csharp
public IMatFile Read()
```
Reads the contents of a .mat file from the stream.

### MatFileWriter

```csharp
public class MatFileWriter
```

Class for writing .mat files.

**Constructors**

```csharp
public MatFileWriter(Stream stream)
```
Initializes a new instance of the `MatFileWriter` class with a stream and default options.

```csharp
public MatFileWriter(Stream stream, MatFileWriterOptions options)
```
Initializes a new instance of the `MatFileWriter` class with a stream.

**Methods**

```csharp
public void Write(IMatFile file)
```
Writes a .mat file.

### MatFileWriterOptions

```csharp
public struct MatFileWriterOptions
```

Options for writing .mat files.

**Properties**

| Signature | Description |
| --- | --- |
| `public static MatFileWriterOptions Default { get; }` | Gets default options. |
| `public CompressionUsage UseCompression { get; set; }` | Gets or sets a value indicating whether to compress all variables when writing the file. |

### StringAdapter

```csharp
public class StringAdapter
```

A better interface for using string objects.

**Constructors**

```csharp
public StringAdapter(IArray array)
```
Initializes a new instance of the `StringAdapter` class.

**Properties**

| Signature | Description |
| --- | --- |
| `public int[] Dimensions { get; }` | Gets string array dimensions. |
| `public string Item { get; }` |  |

### TableAdapter

```csharp
public class TableAdapter
```

A better interface for using table objects.

**Constructors**

```csharp
public TableAdapter(IArray array)
```
Initializes a new instance of the `TableAdapter` class.

**Properties**

| Signature | Description |
| --- | --- |
| `public string Description { get; }` | Gets table description. |
| `public IArray Item { get; }` |  |
| `public int NumberOfRows { get; }` | Gets the number of rows in the table. |
| `public int NumberOfVariables { get; }` | Gets the number of variables in the table. |
| `public string[] RowNames { get; }` | Gets row names. |
| `public string[] VariableNames { get; }` | Gets variable names. |

## `TextComposerLib.Files`

### TextFileComposer

```csharp
public class TextFileComposer
```

This composer class uses an internal linear composer to create text in memory. After the text is complete the method FinalizeText() can be called to set the final text member and remove the linear composer from memory. Also the SaveText() method can be called to finalize the text and save it into a file on disk

**Constructors**

```csharp
public TextFileComposer(string filePath)
```
Initializes a file composer for the given file path with an empty final text.

**Properties**

| Signature | Description |
| --- | --- |
| `public string FilePath { get; }` | The path of this file |
| `public string FinalText { get; }` | The final text of this file composer |
| `public int FinalTextCharactersCount { get; }` | The number of characters in the final text of this composer |
| `public int FinalTextLinesCount { get; }` | The number of lines in the final text of this composer |
| `public bool IsFinalized { get; }` | True if the contents of this file are finalized. The Clear() method resets this to false |
| `public bool IsSavedToDisk { get; }` | True if the contents of this file are saved to disk. The Clear() method resets this to false |
| `public LinearTextComposer TextComposer { get; }` | The linear composer used in creating the final text for this file before it's finalized |

**Methods**

```csharp
public TextFileComposer Clear()
```
Clear the final text and the linear text composer

```csharp
public TextFileComposer FinalizeText()
```
Set final text to the text generated from the linear composer and clear the linear composer

```csharp
public TextFileComposer FinalizeText(Func<string, string> textMapping)
```

```csharp
public string GenerateStatistics()
```
Get a string describing some statistics about the final text of this composer

```csharp
public string ToString()
```
Returns the final text, or a placeholder message when the contents are not finalized yet or already saved to disk.

### TextFilesComposer

```csharp
public class TextFilesComposer : IDictionary<string, TextFileComposer>, ICollection<KeyValuePair<string, TextFileComposer>>, IEnumerable<KeyValuePair<string, TextFileComposer>>, IEnumerable
```

Composes, finalizes, and saves multiple named text files organized under a root folder, with navigation of relative sub-folders and selection of active files. Also serves as an IDictionary of file composers keyed by file path.

**Constructors**

```csharp
public TextFilesComposer()
```
Initializes the composer using the platform's directory-separator character as the path separator.

```csharp
public TextFilesComposer(string pathSeparator)
```
Initializes the composer with the given path separator.

**Properties**

| Signature | Description |
| --- | --- |
| `public TextFileComposer ActiveFileComposer { get; }` | The linear text composer associated with the active file, or null when there is no active file ( `HasActiveFile` is false) |
| `public string ActiveFileFinalText { get; }` | The final text of the active file |
| `public string ActiveFileName { get; }` | The name of the active file |
| `public string ActiveFilePath { get; }` | The full path of the active file |
| `public LinearTextComposer ActiveFileTextComposer { get; }` | The linear composer of the active file, or null when there is no active file. (The return type is kept non-nullable for API compatibility; the null value marks the "no active file" state guarded by `HasActiveFile` .) |
| `public string ActiveFolder { get; }` | The path of the active folder |
| `public int ActiveFolderLevel { get; }` | The level of the active folder |
| `public bool AreAllFilesFinalized { get; }` | The base folder where all text files will be written |
| `public bool AreSomeFilesNotFinalized { get; }` |  |
| `public string ComposerLog { get; }` | The log of this composer containing any messages or errors during its operation |
| `public int Count { get; }` | The number of composed files. |
| `public IEnumerable<string> FilePaths { get; }` | All the relative file paths of this composer |
| `public IEnumerable<TextFileComposer> Files { get; }` | All the file composers of this composer |
| `public Encoding FilesEncoding { get; set; }` | The encoding of all text files in this composer. The default is UTF-8 without BOM |
| `public TextFileComposer FirstFileComposer { get; }` | The the first text file composer of this composer |
| `public string FirstFileFinalText { get; }` | The final text of the first text file composer of this composer |
| `public LinearTextComposer FirstFileTextComposer { get; }` | The linear text composer associated with the first text file of this composer, or null when there are no files |
| `public IEnumerable<string> FolderPaths { get; }` | All the folders of this composer |
| `public IEnumerable<string> FullFilePaths { get; }` | All the full file paths of this composer |
| `public bool HasActiveFile { get; }` | True if there is an active file |
| `public bool IsReadOnly { get; }` | Always false. |
| `public TextFileComposer Item { get; set; }` |  |
| `public ICollection<string> Keys { get; }` | The file paths of all composed files. |
| `public string PathSeparator { get; }` | Get the path separator for the folders |
| `public string RootFolder { get; set; }` | The main root folder of this composer |
| `public ICollection<TextFileComposer> Values { get; }` | The file composers of all composed files. |

**Methods**

```csharp
public void Add(KeyValuePair<string, TextFileComposer> item)
```

```csharp
public void Add(string key, TextFileComposer value)
```
Adds a file composer under the given file path; a null composer is replaced by a fresh one for the path.

```csharp
public void Clear()
```
Clears the active file and folder, all file composers, and the log.

```csharp
public bool Contains(KeyValuePair<string, TextFileComposer> item)
```

```csharp
public bool ContainsKey(string key)
```
Returns true when a file composer exists under the given file path.

```csharp
public void CopyTo(KeyValuePair<string, TextFileComposer>[] array, int arrayIndex)
```

```csharp
public TextFilesComposer DownFolder(string folderPath)
```
Go down to a child of the active folder with the given relative path, and unselect the active file

```csharp
public TextFilesComposer FinalizeActiveFile()
```
Finalize the text of the active file of this composer. If AutoSaveFinalizedFiles is true, this saves the file to disk under the main root folder

```csharp
public TextFilesComposer FinalizeActiveFile(Action<TextFileComposer> action)
```

```csharp
public TextFilesComposer FinalizeAllFiles()
```
For all files in this composer finalize the text in the files if not already finalized

```csharp
public TextFilesComposer FinalizeAllFiles(Action<TextFileComposer> action)
```

```csharp
public string GenerateStatistics()
```
Generate a string containing some statistics about the final text inside the files of this composer

```csharp
public IEnumerator<KeyValuePair<string, TextFileComposer>> GetEnumerator()
```
Returns an enumerator over the registered file path/composer pairs.

```csharp
public string GetFileFinalContents(string filePath)
```
Read the contents of the given file from disk. The path is relative to the main root folder of the composer

```csharp
public TextFilesComposer InitializeFile(string fileName)
```
Set the given file to be the active file and clear its composer. If the file doesn't exist it's created.

```csharp
public TextFilesComposer InitializeFile(string fileName, Action<TextFileComposer> initAction)
```

```csharp
public TextFilesComposer InitializeFile(string fileName, string code)
```
Set the given file to be the active file and write the given code into its composer. If the file doesn't exist it's created.

```csharp
public bool Remove(string key)
```
Removes the file composer registered under the given file path.

```csharp
public bool Remove(KeyValuePair<string, TextFileComposer> item)
```

```csharp
public bool SaveActiveFile(bool unselect = true)
```
Finalize and save the active file under the main folder. If the unselect input is true, the active file is unselected afte saving

```csharp
public bool SaveActiveFile(string rootFolder, bool unselect = true)
```
Finalize and save the active file under the given root folder. If the unselect input is true, the active file is unselected after saving

```csharp
public bool SaveActiveFile(Action<TextFileComposer> action, bool unselect = true)
```

```csharp
public bool SaveActiveFile(string rootFolder, Action<TextFileComposer> action, bool unselect = true)
```

```csharp
public bool SaveFile(string filePath)
```
Save a single file of this composer to a disk under the main root folder

```csharp
public bool SaveFile(string rootFolder, string filePath)
```
Save a single file of this composer to a disk under the given root folder

```csharp
public bool SaveToFolder()
```
Save all files and their text contents to disk under the main root folder

```csharp
public bool SaveToFolder(string rootFolder)
```
Save all files and their text contents to disk under the given root folder

```csharp
public bool SaveToFolder(Action<TextFileComposer> action)
```

```csharp
public bool SaveToFolder(string rootFolder, Action<TextFileComposer> action)
```

```csharp
public bool SaveToSingleFile(string filePath)
```
Save all files contents to a single disk file. this function will not automatically clear files contents if AutoClearSavedFiles is true

```csharp
public TextFilesComposer SelectFile(string fileName)
```
Set the given file to be the active file. If the file doesn't exist it's created.

```csharp
public TextFilesComposer SelectFile(string fileName, Action<TextFileComposer> action)
```

```csharp
public TextFilesComposer SelectFolder()
```
Set the active folder to be an empty string

```csharp
public TextFilesComposer SelectFolder(string folderPath)
```
Set the active folder to the given path and unselect the active file

```csharp
public string ToString()
```
Renders all composed files, each with its final contents, read from the root folder.

```csharp
public bool TryGetValue(string key, TextFileComposer out value)
```

```csharp
public TextFilesComposer UnselectActiveFile()
```
Clears the information of the active file so that HasActiveFile returna false.

```csharp
public TextFilesComposer UnselectActiveFile(Action<TextFileComposer> action)
```

```csharp
public TextFilesComposer UpFolder()
```
Go up one level to the direct parent of the active folder if possible, and unselect the active file

```csharp
public TextFilesComposer UpFolder(int n)
```
Go up n levels (n > 0) to a parent of the active folder if possible, and unselect the active file

## `TextComposerLib.Generators.ThreeJs`

### ThreeJsComponentData

```csharp
public class ThreeJsComponentData
```

Describes a single three.js component wrapper class: its JavaScript and C# class names, namespace, base class, and its members (constructor arguments and plain members).

**Constructors**

```csharp
public ThreeJsComponentData()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public int ConstructorArgumentsCount { get; }` | The number of constructor arguments added so far. |
| `public string CSharpBaseClassName { get; set; }` | The component's C# base class name. |
| `public string CSharpClassName { get; set; }` | The component's C# wrapper class name. |
| `public string CSharpNameSpace { get; set; }` | The component's C# namespace. |
| `public string JavaScriptClassName { get; set; }` | The component's JavaScript class name. |
| `public List<ThreeJsComponentMemberData> MembersList { get; }` | The component's member descriptions. |

**Methods**

```csharp
public ThreeJsComponentData AddConstructorArgument(string memberName, string typeName)
```
Adds a constructor argument member with both getter and setter.

```csharp
public ThreeJsComponentData AddConstructorArgumentGetOnly(string memberName, string typeName)
```
Adds a constructor argument member with a getter only.

```csharp
public ThreeJsComponentData AddMember(string memberName, string typeName)
```
Adds a plain (non-constructor) member with both getter and setter.

```csharp
public ThreeJsComponentData AddMemberGetOnly(string memberName, string typeName)
```
Adds a plain (non-constructor) member with a getter only.

### ThreeJsComponentMemberData

```csharp
public class ThreeJsComponentMemberData
```

Describes a single member of a three.js component wrapper: its JavaScript and C# names, its C# type, whether a getter/setter is generated, and its constructor-argument position when applicable.

**Constructors**

```csharp
public ThreeJsComponentMemberData()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public int ConstructorArgumentIndex { get; set; }` | The member's index among the constructor arguments, or -1 when it is not one. |
| `public string CSharpName { get; set; }` | The member's C# name. |
| `public string CSharpTypeName { get; set; }` | The member's C# type name. |
| `public bool GenerateGet { get; set; }` | True when a getter is generated for the member. |
| `public bool GenerateSet { get; set; }` | True when a setter is generated for the member. |
| `public bool IsConstructorArgument { get; }` | True when the member is a constructor argument. |
| `public string JavaScriptName { get; set; }` | The member's JavaScript name. |

### ThreeJsLibGenerator

```csharp
public class ThreeJsLibGenerator
```

Generates three.js component wrapper code from a list of `ThreeJsComponentData` descriptions, mapping three.js member types (Number, Boolean, String, ...) to C# wrapper type names.

**Constructors**

```csharp
public ThreeJsLibGenerator()
```
Initializes the generator with the default three.js-to-C# type mapping.

**Properties**

| Signature | Description |
| --- | --- |
| `public List<ThreeJsComponentData> ComponentsList { get; }` | The component descriptions to generate code for. |
| `public string NameSpace { get; }` | The namespace declaration text emitted into the generated code. |
| `public LinearTextComposer TextComposer { get; }` | The text composer accumulating the generated code. |

**Methods**

```csharp
public ThreeJsComponentData AddComponent(string nameSpace, string baseClassName, string className)
```
Creates and registers a new component description with a "Tj"-prefixed C# class name.

## `TextComposerLib.Loggers`

### CompositeTextWriter

```csharp
public class CompositeTextWriter : System.IO.TextWriter, IDisposable, IAsyncDisposable
```

A text writer that forwards all output to two underlying writers simultaneously (e.g. the console and a log file). The second writer is disposed on disposal; the first is left open.

**Constructors**

```csharp
public CompositeTextWriter(TextWriter first, TextWriter second)
```
A text writer that forwards all output to two underlying writers simultaneously (e.g. the console and a log file). The second writer is disposed on disposal; the first is left open.

**Properties**

| Signature | Description |
| --- | --- |
| `public Encoding Encoding { get; }` | The encoding of the first underlying writer. |

**Methods**

```csharp
public void Flush()
```
Flushes both underlying writers.

```csharp
public void Write(char value)
```
Writes a character to both underlying writers.

```csharp
public void Write(string value)
```
Writes a string to both underlying writers.

```csharp
public void WriteLine(string value)
```
Writes a line to both underlying writers.

## `TextComposerLib.Loggers.EventLog`

### EventLogComposer

```csharp
public class EventLogComposer
```

Composes a hierarchical event log: events are started and ended by ID, may be nested as sub-events, and expose their names, timings, and spans.

**Constructors**

```csharp
public EventLogComposer()
```

**Methods**

```csharp
public IEnumerable<EventLogComposerPeriod> ActiveEvents()
```
Returns all event periods that have not ended yet.

```csharp
public void Clear()
```
Clears all recorded events.

```csharp
public EventLogComposerPeriod EndEvent(int id)
```
Ends the event with the given ID and restores its parent as the active event. When the ended event is not the innermost open event, all its still-open descendants are implicitly ended (innermost first) before the event itself is ended.

```csharp
public IEnumerable<string> EventNames()
```
Returns the distinct names of all recorded events.

```csharp
public IEnumerable<EventLogComposerPeriod> Events()
```
Returns all recorded event periods.

```csharp
public IEnumerable<EventLogComposerPeriod> Events(string eventName)
```
Returns all event periods with the given name.

```csharp
public IEnumerable<EventLogComposerPeriod> RootEvents()
```
Returns all root event periods (events started while no other event was active).

```csharp
public IEnumerable<EventLogComposerPeriod> RootEvents(string eventName)
```
Returns all event periods with the given name, searching the whole root-event trees including the sub-events of matching events (a matching event is yielded and its sub-events are still searched for further matches).

```csharp
public Dictionary<string, TimeSpan> RootEventsSpan()
```
Computes the total time span of the top-level root events grouped by event name. Each root occurrence is summed exactly once, even when a root event contains a nested event with the same name.

```csharp
public string RootEventsSpanToString()
```
Renders the root-events spans as a "name: span" line per event name.

```csharp
public int StartEvent(string eventName)
```
Starts a new event, nested under the currently active event when there is one, and makes it the active event.

```csharp
public string ToString()
```
Renders all recorded event periods, one per line.

### EventLogComposerPeriod

```csharp
public class EventLogComposerPeriod
```

A single period in an event log: a named event with a start time, an end time, and its nested sub-events.

**Properties**

| Signature | Description |
| --- | --- |
| `public DateTime End { get; }` | The event's end time. |
| `public bool EventEnded { get; }` | True when the event has ended. |
| `public int EventId { get; }` | The event's unique ID. |
| `public string EventName { get; }` | The event's name. |
| `public bool HasParentEvent { get; }` | True when this event is nested inside a parent event. |
| `public bool HasSubEvents { get; }` | True when this event has sub-events. |
| `public EventLogComposerPeriod ParentEvent { get; }` | The parent event period, or null for a root event. |
| `public TimeSpan Span { get; }` | The time span between the event's start and end. |
| `public DateTime Start { get; }` | The event's start time. |
| `public IEnumerable<EventLogComposerPeriod> SubEvents { get; }` | The sub-events of this event. |
| `public int SubEventsCount { get; }` | The number of sub-events of this event. |

**Methods**

```csharp
public string ToString()
```
Renders the event as "<id> name: start -> end = span" (or "not ended").

## `TextComposerLib.Loggers.Progress`

### ErrorEventArgs

```csharp
public class ErrorEventArgs : TextComposerLib.Loggers.Progress.ProgressEventArgs
```

A progress event carrying the exception that caused the error.

**Properties**

| Signature | Description |
| --- | --- |
| `public Exception Error { get; }` | The exception describing the error. |

### ErrorEventHandler

```csharp
public class ErrorEventHandler : System.MulticastDelegate, ICloneable, ISerializable
```

Handler of `ErrorEventArgs` events.

**Constructors**

```csharp
public ErrorEventHandler(object object, IntPtr method)
```

**Methods**

```csharp
public IAsyncResult BeginInvoke(object sender, ErrorEventArgs eventArgs, AsyncCallback callback, object object)
```

```csharp
public void EndInvoke(IAsyncResult result)
```

```csharp
public void Invoke(object sender, ErrorEventArgs eventArgs)
```

### IProgressReportSource

```csharp
public interface IProgressReportSource
```

Implemented by classes that report their progress through an associated `ProgressComposer` .

**Properties**

| Signature | Description |
| --- | --- |
| `public ProgressComposer Progress { get; }` | The progress composer object used for reporting progress events on this class |
| `public string ProgressSourceId { get; }` | The ID of this class as a progress reporting source |

### ProgressComposer

```csharp
public class ProgressComposer
```

This class can be used report progress of long processes.

**Constructors**

```csharp
public ProgressComposer()
```
Initializes an enabled progress composer with an empty history.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool DisableAfterNextReport { get; set; }` | This progress composer is automatically disabled after the next report |
| `public bool Enabled { get; set; }` | If false, calles to reporting methods will not be rigistered or raise any events |
| `public ProgressComposerHistory History { get; }` | If this member is enabled, it rigisters the progress history as ProgressEventArgs objects |
| `public ProgressComposerStatus Status { get; }` | The status of the operation being monitored for progress |

**Methods**

```csharp
public void CheckRequestStop()
```
This method should be called at any desired point in the monitored process to raise an exception and interrupt progress if the status of the progress composer is changed to RunningRequestStop earlier to fulfill the stop request.

```csharp
public void RequestStop()
```
Request for the process to stop running as soon as possible. Later calles to CheckRequestStop() will raise an exception to fulfil the stop request

```csharp
public ProgressComposer Reset(bool enabled = true)
```
Resets the composer: clears the started processes and history, resets the status, and sets the enabled flag.

**Events**

| Signature | Description |
| --- | --- |
| `public event ErrorEventHandler ErrorEvent` | Raised for every registered error event. |
| `public event ProgressEventHandler ProgressEvent` | Raised for every registered progress event. |

### ProgressComposerHistory

```csharp
public class ProgressComposerHistory
```

This class can be used to rigister a history of progress events that can be read at any time either fully or partially

**Constructors**

```csharp
public ProgressComposerHistory()
```
Initializes an enabled history that is not cleared on read.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool ClearOnRead { get; set; }` | If true, a read operation on the history clears it after reading |
| `public bool Enabled { get; set; }` | If false, no new progress events are stored in the history. Old events are not cleared however. |
| `public bool HasErrorsOrFailures { get; }` | True if the progress history contains any events of kind error or of result failure |

**Methods**

```csharp
public ProgressComposerHistory Clear()
```
Clears all progress history events

```csharp
public List<ProgressEventArgs> ReadHistory()
```
Reads the full progress events history

```csharp
public int ReadHistory(int startIndex, ProgressEventArgs[] out result)
```

```csharp
public int ReadHistory(int startIndex, List<ProgressEventArgs> result)
```

```csharp
public string ToString()
```
Renders all stored progress events, one per line.

### ProgressComposerStatus

```csharp
public enum ProgressComposerStatus : System.Enum, IComparable, ISpanFormattable, IFormattable, IConvertible
```

The status of the operation monitored by a `ProgressComposer` .

**Values**

| Name | Description |
| --- | --- |
| `NotRunning` | The operation is not running |
| `Running` | The operation is running |
| `RunningRequestStop` | The operation is running and a stop request is in place |

### ProgressEventArgs

```csharp
public class ProgressEventArgs : System.EventArgs
```

Describes a single progress event raised by a `ProgressComposer` on an `IProgressReportSource` .

**Properties**

| Signature | Description |
| --- | --- |
| `public string Details { get; }` | The event's details text, if any. |
| `public TimeSpan Duration { get; }` | The time span between the event's start and finish times. |
| `public string DurationText { get; }` | The duration rendered in general format; empty when start and finish coincide. |
| `public DateTime FinishTime { get; }` | The event's finish time. |
| `public string FinishTimeText { get; }` | The finish time rendered in the round-trip ("O") format. |
| `public string FullTimingText { get; }` | The full timing text: the start time, or "start => finish < duration >" when the times differ. |
| `public string FullTitle { get; }` | The full title: the source, optional kind/result tags, and the title. |
| `public ProgressEventArgsKind Kind { get; }` | The event's kind. |
| `public string KindText { get; }` | The kind name ("Start", "Finish", "Error", "Warning"), or an empty string for Normal. |
| `public int ProgressId { get; }` | The event's unique ID. |
| `public ProgressEventArgsResult Result { get; }` | The event's result. |
| `public string ResultText { get; }` | The result name ("Success", "Failure"), or an empty string for Normal. |
| `public IProgressReportSource Source { get; }` | The source that raised the event. |
| `public string SourceId { get; }` | The progress source ID of the raising source. |
| `public DateTime StartTime { get; }` | The event's start time. |
| `public string StartTimeText { get; }` | The start time rendered in the round-trip ("O") format. |
| `public string Title { get; }` | The event's title. |

**Methods**

```csharp
public string ToString()
```
Renders the event as its ID, timing, full title, and (indented) details.

### ProgressEventArgsKind

```csharp
public enum ProgressEventArgsKind : System.Enum, IComparable, ISpanFormattable, IFormattable, IConvertible
```

The kind of a progress event: a plain report, or a start/finish/error/warning marker.

**Values**

| Name | Description |
| --- | --- |
| `Normal` | A plain progress report. |
| `Start` | Marks the start of a reported operation. |
| `Finish` | Marks the finish of a reported operation. |
| `Error` | An error report. |
| `Warning` | A warning report. |

### ProgressEventArgsResult

```csharp
public enum ProgressEventArgsResult : System.Enum, IComparable, ISpanFormattable, IFormattable, IConvertible
```

The result of a progress event: normal, success, or failure.

**Values**

| Name | Description |
| --- | --- |
| `Normal` | No particular result. |
| `Success` | The reported operation succeeded. |
| `Failure` | The reported operation failed. |

### ProgressEventHandler

```csharp
public class ProgressEventHandler : System.MulticastDelegate, ICloneable, ISerializable
```

Handler of `ProgressEventArgs` events.

**Constructors**

```csharp
public ProgressEventHandler(object object, IntPtr method)
```

**Methods**

```csharp
public IAsyncResult BeginInvoke(object sender, ProgressEventArgs eventArgs, AsyncCallback callback, object object)
```

```csharp
public void EndInvoke(IAsyncResult result)
```

```csharp
public void Invoke(object sender, ProgressEventArgs eventArgs)
```

### ProgressUtils

```csharp
public class ProgressUtils
```

Extension methods for reporting progress on `IProgressReportSource` objects: start/finish of processes, normal progress, warnings, and errors.

**Methods** (extension methods)

```csharp
public void CheckProgressRequestStop(this IProgressReportSource source)
```
Check if the progress object's status is RunningRequestStop and raise an exception to interrupt running process if so.

```csharp
public bool IsProgressStatusNotRunning(this IProgressReportSource source)
```
True if the progress object is not null and has a status of NotRunning

```csharp
public bool IsProgressStatusRunning(this IProgressReportSource source)
```
True if the progress object is not null and has a status of Running

```csharp
public bool IsProgressStatusRunningRequestStop(this IProgressReportSource source)
```
True if the progress object is not null and has a status of RunningRequestStop

```csharp
public bool IsReady(this ProgressComposer progress)
```
Returns true if the given progress conposer is not null and enabled

```csharp
public int ReportError(this IProgressReportSource source, Exception error)
```
Reports an error

```csharp
public int ReportError(this IProgressReportSource source, string title, Exception error)
```
Reports an error

```csharp
public int ReportError(this IProgressReportSource source, string title, string details, Exception error)
```
Reports an error

```csharp
public int ReportError<T>(this IProgressReportSource source, string title, T details, Exception error)
```

```csharp
public int ReportError(this IProgressReportSource source, string title, Func<string> details, Exception error)
```

```csharp
public int ReportFinish(this IProgressReportSource source, int progressStartId, ProgressEventArgsResult result = Normal)
```
Reports the end of a process

```csharp
public int ReportFinish(this IProgressReportSource source, int progressStartId, string details, ProgressEventArgsResult result = Normal)
```
Reports the end of a process

```csharp
public int ReportFinish<T>(this IProgressReportSource source, int progressStartId, T details, ProgressEventArgsResult result = Normal)
```

```csharp
public int ReportFinish(this IProgressReportSource source, int progressStartId, Func<string> details, ProgressEventArgsResult result = Normal)
```

```csharp
public int ReportNormal(this IProgressReportSource source, string title, ProgressEventArgsResult result = Normal)
```
Reports normal progress

```csharp
public int ReportNormal(this IProgressReportSource source, string title, bool isSuccess)
```
Reports normal progress

```csharp
public int ReportNormal(this IProgressReportSource source, string title, string details, ProgressEventArgsResult result = Normal)
```
Reports normal progress

```csharp
public int ReportNormal<T>(this IProgressReportSource source, string title, T details, ProgressEventArgsResult result = Normal)
```

```csharp
public int ReportNormal(this IProgressReportSource source, string title, Func<string> details, ProgressEventArgsResult result = Normal)
```

```csharp
public int ReportNormal(this IProgressReportSource source, string title, string details, bool isSuccess)
```
Reports normal progress

```csharp
public int ReportNormal<T>(this IProgressReportSource source, string title, T details, bool isSuccess)
```

```csharp
public int ReportNormal(this IProgressReportSource source, string title, Func<string> details, bool isSuccess)
```

```csharp
public int ReportStart(this IProgressReportSource source, string title, string details = "")
```
Reports the start of a process with normal result

```csharp
public int ReportStart<T>(this IProgressReportSource source, string title, T details)
```

```csharp
public int ReportStart(this IProgressReportSource source, string title, Func<string> details)
```

```csharp
public int ReportWarning(this IProgressReportSource source, string title, ProgressEventArgsResult result = Normal)
```
Reports a warning

```csharp
public int ReportWarning(this IProgressReportSource source, string title, string details, ProgressEventArgsResult result = Normal)
```
Reports a warning

```csharp
public int ReportWarning<T>(this IProgressReportSource source, string title, T details, ProgressEventArgsResult result = Normal)
```

```csharp
public int ReportWarning(this IProgressReportSource source, string title, Func<string> details, ProgressEventArgsResult result = Normal)
```

```csharp
public bool RequestProgressStop(this IProgressReportSource source)
```
Try change the status of the progress object into RunningRequestStop if possible and return true if successful

```csharp
public void ResetProgress(this IProgressReportSource source)
```
Reset the progress object if not null

```csharp
public bool SetProgressNotRunning(this IProgressReportSource source)
```
Set the progress object's status to NotRunning if possible and return true if successful. If the progress object is null or has status NotRunning this method returns false

```csharp
public bool SetProgressRunning(this IProgressReportSource source)
```
Set the progress object's status to Running if possible and return true if successful. If the progress object is null or has any status other than NotRunning this method returns false

## `TextComposerLib.Settings`

### SettingsComposer

```csharp
public class SettingsComposer : IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
```

The settings composer is a dictionary containing string keys and values that can be added, updated, and removed in memory and saved to or loaded from disk.

**Constructors**

```csharp
public SettingsComposer()
```
Create a top-level settings composer having no parent

```csharp
public SettingsComposer(SettingsXmlConverter converter)
```
Create a top-level settings composer having no parent and make a copy of the given XML converter

```csharp
public SettingsComposer(SettingsComposer parent)
```
Create a child settings composer with the given parent

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<SettingsComposer> ComposersChain { get; }` | Return a list of all composers starting from this one upwards |
| `public int Count { get; }` | The number of settings items stored inside this composer |
| `public string FilePath { get; set; }` | An optional file path to be used for saving and reading settings from disk |
| `public bool IsChild { get; }` | True if this composer has a parent settings composer |
| `public bool IsReadOnly { get; }` | Always false. |
| `public bool IsTopLevel { get; }` | True if this composer has no parent settings composer |
| `public string Item { get; set; }` |  |
| `public ICollection<string> Keys { get; }` | The keys of the items of this composer |
| `public SettingsComposer Parent { get; }` | The parent settings composer of this settings composer that provides its default values, or null when this is a top-level composer |
| `public ICollection<string> Values { get; }` | The values of the items of this composer |
| `public SettingsXmlConverter XmlConverter { get; }` | The XML converter used to export and import settings as XML structures. If this is a child settings composer its XML converter is the same as its parent composer so that all children of the same top-level composer have the same XML converter object in common |

**Methods**

```csharp
public void Add(KeyValuePair<string, string> item)
```

```csharp
public void Add(string key, string value)
```
Add a new item to the settings of this composer without regard to parents contents. If the key is already in this settings its value is simply updated

```csharp
public bool ChainContains(KeyValuePair<string, string> item)
```

```csharp
public bool ChainContains(string key, string value)
```
True if this composer or one of its parents contains the given item

```csharp
public bool ChainContainsKey(string key)
```
True if this composer or one of its parents contains the given key

```csharp
public IEnumerable<XElement> ChainItemsToXElements()
```
Convert the settings items of this composer and its parents into a list of XElement objects

```csharp
public string ChainToFile()
```
Save the settings of this composer and its parents to an XML file

```csharp
public string ChainToFile(string filePath)
```
Save the settings of this composer and its parents to an XML file

```csharp
public XDocument ChainToXDocument()
```
Convert the settings of this composer and its parents into an XDocument object

```csharp
public string ChainToXDocumentText()
```
Convert the settings of this composer and its parents into an XDocument equivalent text

```csharp
public XElement ChainToXElement()
```
Convert the settings of this composer and its parents into an XElement object

```csharp
public void Clear()
```
Clear all items in this composer without affecting its parents

```csharp
public SettingsComposer ClearItems()
```
Remove all items from this settings composer without changing its parents

```csharp
public bool Contains(KeyValuePair<string, string> item)
```

```csharp
public bool Contains(string key, string value)
```
Searches for the given item inside this composer only, not its parents

```csharp
public bool ContainsKey(string key)
```
Searches for a key in this composer only without searching its parents

```csharp
public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex)
```

```csharp
public IEnumerable<SettingsComposer> FindAllComposers(string key)
```
Search this composer and its parents upwards for all omposers containing the given key

```csharp
public SettingsComposer FindComposer(string key)
```
Search this composer and its parents upwards until the first parent containing the given key is found

```csharp
public SettingsComposer FindComposer(KeyValuePair<string, string> item)
```

```csharp
public SettingsComposer FindComposer(string key, string value)
```
Search this composer and its parents upwards until the first parent containing the given item is found

```csharp
public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
```
Returns an enumerator over this composer's own settings items.

```csharp
public IEnumerable<XElement> ItemsToXElements()
```
Convert the settings items of this composer into a list of XElement objects without reading settings of its parent composers

```csharp
public IEnumerable<string> ReadAllKeys()
```
Return all unique keys of this composer and its parents

```csharp
public SettingsComposer ReadAllSettings()
```
Reads all settings of this composer and its parents into a single composer If a key is present in a parent and child, the item of the child is returned and the parent's item is discarded

```csharp
public bool Remove(KeyValuePair<string, string> item)
```

```csharp
public bool Remove(string key)
```
Removes an item from this composer only without changing its parents

```csharp
public string ToFile()
```
Save the settings of this composer to an XML file without reading its parents

```csharp
public string ToFile(string filePath)
```
Save the settings of this composer to an XML file without reading its parents

```csharp
public string ToString()
```
Renders this composer's own settings items as an XML document text.

```csharp
public XDocument ToXDocument()
```
Convert the settings of this composer into an XDocument object without reading settings of its parent composers

```csharp
public string ToXDocumentText()
```
Convert the settings of this composer into an XDocument equivalent text without reading settings of its parent composers

```csharp
public XElement ToXElement()
```
Convert the settings of this composer into an XElement object without reading settings of its parent composers

```csharp
public bool TryGetValue(string key, string out value)
```

```csharp
public bool TryGetValueFromChain(string key, string out value)
```

```csharp
public SettingsComposer UpdateFrom(SettingsComposer source, bool ignoreChain = true)
```
Update the settings using the given source. If the ignoreChain flag is true (the default), this composer is updated without regard to the contents of its parents. If the ignoreChain is false, only items not present in the chain (meaning both key and value per item) are modified in this composer.

```csharp
public SettingsComposer UpdateFrom(Dictionary<string, string> source, bool ignoreChain = true)
```

```csharp
public SettingsComposer UpdateFrom(IEnumerable<KeyValuePair<string, string>> source, bool ignoreChain = true)
```

```csharp
public SettingsComposer UpdateFrom(XDocument source, bool ignoreChain = true)
```
Update the settings using a legal XDocument object

```csharp
public SettingsComposer UpdateFrom(XElement source, bool ignoreChain = true)
```
Update the settings dictionary using a legal XElement object

```csharp
public string UpdateFromFile(bool ignoreChain = true)
```
Read the XML document file associated with this composer and update settings based on the file's contents

```csharp
public string UpdateFromFile(string filePath, bool ignoreChain = true)
```
Read the XML document file associated with this composer and update settings based on the file's contents

```csharp
public SettingsComposer UpdateItemsFrom(XElement[] sourceList)
```
Update the settings items using a list of legal XElement objects each containing a single item's data

```csharp
public SettingsComposer UpdateItemsFrom(bool ignoreChain, XElement[] sourceList)
```
Update the settings items using a list of legal XElement objects each containing a single item's data

```csharp
public SettingsComposer UpdateItemsFrom(IEnumerable<XElement> sourceList, bool ignoreChain = true)
```

### SettingsXmlConverter

```csharp
public class SettingsXmlConverter
```

This class can convert settings dictionaries to and from XML elements and documents

**Properties**

| Signature | Description |
| --- | --- |
| `public string ItemXElementName { get; set; }` | The XML element name of a single settings item. |
| `public string KeyXAttributeName { get; set; }` | The XML attribute name holding the item's key. |
| `public string SettingsXElementName { get; set; }` | The XML element name of the root settings element. |
| `public bool StoreItemValueAsXAttribute { get; set; }` | True to store item values as XML attributes instead of element text. |
| `public Encoding TextEncoding { get; set; }` | The text encoding used when writing XML; a null value is coerced to `UTF8` . |
| `public string ValueXAttributeName { get; set; }` | The XML attribute name holding the item's value. |

**Methods**

```csharp
public IEnumerable<XElement> ItemsToXElements(IEnumerable<KeyValuePair<string, string>> itemsList)
```

```csharp
public XElement ItemToXElement(KeyValuePair<string, string> item)
```

```csharp
public XElement ItemToXElement(string key, string value)
```
Convert the given (key, value) settings item into an XElement object

```csharp
public XDocument SettingsToXDocument(IDictionary<string, string> settings)
```

```csharp
public string SettingsToXDocumentText(IDictionary<string, string> settings)
```

```csharp
public XElement SettingsToXElement(IDictionary<string, string> settings)
```

```csharp
public Dictionary<string, string> XDocumentToSettings(XDocument source)
```
Convert the given XDocument object into a settings dictionary assuming it contains zero or more child XElement objects containing setings items. Any redundant keys will override their old values without raising errors

```csharp
public IEnumerable<KeyValuePair<string, string>> XElementsToItems(IEnumerable<XElement> sourceList)
```

```csharp
public Dictionary<string, string> XElementsToSettings(XElement[] sourceList)
```
Convert the given list of XElement objects into a settings dictionary. Any redundant keys will override their old values without raising errors

```csharp
public Dictionary<string, string> XElementsToSettings(IEnumerable<XElement> sourceList)
```

```csharp
public KeyValuePair<string, string> XElementToItem(XElement source)
```
Convert a legal XElement object into a settings item

```csharp
public Dictionary<string, string> XElementToSettings(XElement source)
```
Convert the given XElement object into a settings dictionary assuming it contains zero or more child XElement objects containing setings items. Any redundant keys will override their old values without raising errors

## `TextComposerLib.Structures`

### IntegerSequenceGenerator

```csharp
public class IntegerSequenceGenerator
```

A thread-unsafe generator of monotonically increasing integer identifiers, optionally formatted as strings using a template with a count placeholder.

**Constructors**

```csharp
public IntegerSequenceGenerator()
```
Create a generator starting at 0 with an increment of 1.

```csharp
public IntegerSequenceGenerator(int initialValue, int increment)
```
Create a generator with the given initial value and increment.

```csharp
public IntegerSequenceGenerator(string template, string templatePlaceholder, string integerFormatting)
```
Create a generator with the given string-ID template, count placeholder, and count formatting; counting starts at 0 with an increment of 1.

**Properties**

| Signature | Description |
| --- | --- |
| `public int IncrementValue { get; }` | The amount added to `NextCountValue` after each generated ID. |
| `public int NextCountValue { get; }` | The next value returned by `GetNewCountId` . |

**Methods**

```csharp
public int GetNewCountId()
```
Return the current count value and advance the counter by the increment.

```csharp
public string GetNewStringId()
```
Generate a new string ID by replacing the count placeholder inside `StringIdTemplate` with the formatted new count value. The count value is formatted using the invariant culture.

```csharp
public string GetNewStringId(string prefix)
```
Generate a new string ID from the given prefix followed by the formatted new count value. The count value is formatted using the invariant culture.

```csharp
public void ResetCounter()
```
Reset the counter to the initial value this generator was created with.

```csharp
public void ResetCounter(int value)
```
Reset the counter to the given value.

```csharp
public void SetIncrement(int value)
```
Change the increment added to the counter after each generated value.

```csharp
public void SetStringIdTemplate(string template, string templatePlaceholder, string integerFormatting)
```
Set the string-ID template, count placeholder, and count formatting used by `GetNewStringId` .

### TextUtils

```csharp
public class TextUtils
```

Extension methods for concatenating sequences of strings with optional separators and affixes.

**Methods** (extension methods)

```csharp
public string ConcatenateText(this IEnumerable<string> items)
```

```csharp
public string ConcatenateText(this IEnumerable<string> items, string separator)
```

```csharp
public string ConcatenateText(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public string ConcatenateText(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

## `TextComposerLib.Structures.BitManipulation`

### BitVector

```csharp
public class BitVector : IReadOnlyList<bool>, IReadOnlyCollection<bool>, IEnumerable<bool>, IEnumerable
```

A fixed-size vector of boolean values stored as a dense array of 64-bit words. Bit position 0 is the least significant bit of the first word.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The total number of bits in this vector (64 times the word count) |
| `public int FalseCount { get; }` | The number of bits set to false in this vector |
| `public bool IsAllFalse { get; }` | True if all bits of this vector are set to false |
| `public bool IsAllTrue { get; }` | True if all bits of this vector are set to true |
| `public bool Item { get; set; }` |  |
| `public int TrueCount { get; }` | The number of bits set to true in this vector |
| `public int WordCount { get; }` | The number of 64-bit words in this vector |

**Methods**

```csharp
public static BitVector Create(IEnumerable<bool> booleanList)
```

```csharp
public static BitVector CreateAllFalse(int wordCount)
```
Create a bit vector with the given number of 64-bit words, all bits set to false

```csharp
public static BitVector CreateAllTrue(int wordCount)
```
Create a bit vector with the given number of 64-bit words, all bits set to true

```csharp
public static BitVector CreateRandom(int wordCount, Random randomGenerator)
```
Create a bit vector with random bit contents using the given random generator

```csharp
public BitVector GetCopy()
```
Create an independent copy of this bit vector

```csharp
public IEnumerator<bool> GetEnumerator()
```
Enumerate the boolean values of all bits of this vector in increasing position order

```csharp
public IEnumerable<int> GetFalsePositions()
```
Enumerate the positions of all bits set to false in this vector, in increasing order

```csharp
public IEnumerable<int> GetTruePositions()
```
Enumerate the positions of all bits set to true in this vector, in increasing order

```csharp
public BitVector InPlaceAnd(BitVector v2, bool notFlag = false)
```
Compute the bitwise AND of this vector with a second equally-sized vector in place. When notFlag is true the second operand is complemented before the operation

```csharp
public BitVector InPlaceNot()
```
Invert all bits of this vector in place

```csharp
public BitVector InPlaceOr(BitVector v2, bool notFlag = false)
```
Compute the bitwise OR of this vector with a second equally-sized vector in place. When notFlag is true the second operand is complemented before the operation

```csharp
public BitVector InPlaceXor(BitVector v2, bool notFlag = false)
```
Compute the bitwise XOR of this vector with a second equally-sized vector in place. When notFlag is true the second operand is complemented before the operation

```csharp
public BitVector SetAllBits(bool value)
```
Set all bits of this vector to the given value

### IndexBitSet

```csharp
public struct IndexBitSet : IReadOnlyList<int>, IReadOnlyCollection<int>, IEnumerable<int>, IEnumerable, IComparable<IndexBitSet>, IEquatable<IndexBitSet>
```

Represents the pure low-level bit storage and basic set operations for indices. This structure efficiently stores a set of non-negative integer indices using a compact bit representation, either as a single 64-bit word or as an array of 64-bit blocks for arbitrary precision.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | Gets the number of indices (set bits) in the set. |
| `public int FirstIndex { get; }` | Gets the smallest index present in the set, or 0 if the set is empty. |
| `public bool IsEmpty { get; }` | Indicates whether the set contains no indices. |
| `public bool IsUInt64 { get; }` | Indicates whether the set is stored as a single 64-bit word (i.e., fits within 64 bits). |
| `public int Item { get; }` |  |
| `public int LastIndex { get; }` | Gets the largest index present in the set, or 0 if the set is empty. |
| `public static IndexBitSet Zero { get; }` | Returns an empty index set with no bits set. |

**Methods**

```csharp
public IndexBitSet Add(IndexBitSet other)
```
Performs arbitrary-precision addition of this set (treated as a binary number) with another set.

```csharp
public IndexBitSet AddRange(int start, int count)
```
Alias for SetBitsInRange.

```csharp
public bool All(Func<int, bool> predicate)
```

```csharp
public bool Any(Func<int, bool> predicate)
```

```csharp
public IndexBitSet BitwiseAnd(IndexBitSet other)
```
Performs bitwise AND with another set.

```csharp
public IndexBitSet BitwiseAndNot(IndexBitSet other)
```
Performs bitwise AND NOT with another set (this & ~other).

```csharp
public IndexBitSet BitwiseImplies(IndexBitSet other, int maxIndex)
```
Computes the implication (this → other) within the universe [0, maxIndex]: complement(this) OR other.

```csharp
public IndexBitSet BitwiseNand(IndexBitSet other, int maxIndex)
```
Computes the NAND of this set and another within the universe [0, maxIndex].

```csharp
public IndexBitSet BitwiseNor(IndexBitSet other, int maxIndex)
```
Computes the NOR of this set and another within the universe [0, maxIndex].

```csharp
public IndexBitSet BitwiseNot(int maxIndex)
```
Computes the bitwise NOT (complement) within the universe [0, maxIndex].

```csharp
public IndexBitSet BitwiseOr(IndexBitSet other)
```
Performs bitwise OR with another set.

```csharp
public IndexBitSet BitwiseOrNot(IndexBitSet other, int maxIndex)
```
Computes the OR of this set with the complement of another set within the universe [0, maxIndex].

```csharp
public IndexBitSet BitwiseXnor(IndexBitSet other, int maxIndex)
```
Computes the XNOR of this set and another within the universe [0, maxIndex].

```csharp
public IndexBitSet BitwiseXor(IndexBitSet other)
```
Performs bitwise XOR with another set.

```csharp
public IndexBitSet ClearBitsAbove(int index)
```
Clears all bits above a given index (i.e., keeps only indices <= index).

```csharp
public IndexBitSet ClearBitsBelow(int index)
```
Clears all bits below a given index (i.e., keeps only indices >= index).

```csharp
public IndexBitSet ClearBitsInRange(int start, int count)
```
Clears all bits in the range [start, start + count - 1].

```csharp
public int CompareTo(IndexBitSet other)
```

```csharp
public IndexBitSet CompressByMask(IndexBitSet mask)
```
Compresses selected bits from this set into consecutive low bits. This is the software equivalent of a PEXT operation. For each set bit in the mask, in increasing order, the corresponding bit from this set is copied into output bit 0, 1, 2, ...

```csharp
public bool Contains(IndexBitSet other)
```
Determines whether this set contains all indices of another set.

```csharp
public bool ContainsAny(IndexBitSet other)
```
Determines whether this set shares at least one index with another set.

```csharp
public bool ContainsNone(IndexBitSet other)
```
Determines whether this set shares no indices with another set.

```csharp
public int CopyByOneBitsTo<T>(IReadOnlyList<T> source, Span<T> destination)
```

```csharp
public int CopyByOneBitsTo<T>(ReadOnlySpan<T> source, Span<T> destination)
```

```csharp
public int CopyByZeroBitsTo<T>(IReadOnlyList<T> source, Span<T> destination)
```

```csharp
public int CopyByZeroBitsTo<T>(ReadOnlySpan<T> source, Span<T> destination)
```

```csharp
public void CopyTo(Span<ulong> destination)
```

```csharp
public int CountSetBitsInRange(int start, int count)
```
Counts set bits inside the range [start, start + count - 1].

```csharp
public double Density(int universeLength)
```
Returns the density of set bits inside the finite universe [0, universeLength).

```csharp
public IndexBitSet DepositByMask(IndexBitSet mask)
```
Deposits consecutive low bits from this set into the positions selected by the mask. This is the software equivalent of a PDEP operation. Bit 0 of this set is written to the first mask bit, bit 1 to the second mask bit, and so on.

```csharp
public IEnumerable<IndexBitSet> EnumerateSubsets()
```
Enumerates all submasks (subsets) of the current index set in descending integer order. For example, if the set is {0, 2}, yields {0, 2}, {2}, {0}, and {}.

```csharp
public bool Equals(IndexBitSet other)
```

```csharp
public bool Equals(object obj)
```

```csharp
public IndexBitSet Except(IndexBitSet other)
```
Returns this set minus another set.

```csharp
public IndexBitSet ExtractRange(int start, int count)
```
Extracts a sub-range of the set by first shifting right by 'start' bits and then keeping only the lower 'count' bits.

```csharp
public T[] FilterByOneBits<T>(IReadOnlyList<T> source)
```

```csharp
public T[] FilterByZeroBits<T>(IReadOnlyList<T> source)
```

```csharp
public void ForEach(Action<int> action)
```

```csharp
public static IndexBitSet FromBlocks(ReadOnlySpan<ulong> blocks)
```

```csharp
public static IndexBitSet FromBooleanSpan(ReadOnlySpan<bool> values)
```

```csharp
public static IndexBitSet FromBytes(ReadOnlySpan<byte> bytes)
```

```csharp
public static IndexBitSet FromGrayCode(IndexBitSet grayCode)
```
Converts a Gray code pattern back into its standard binary pattern.

```csharp
public static IndexBitSet FromIndices(IEnumerable<int> indices)
```

```csharp
public static IndexBitSet FromMaskOfSize(int count)
```
Creates a set containing all indices from 0 to count-1 (a dense block of bits).

```csharp
public static IndexBitSet FromMaskOfSize(int firstIndex, int count)
```
Creates a set containing a consecutive range of indices starting from firstIndex of given count.

```csharp
public static IndexBitSet FromPosition(int index)
```
Creates a set containing a single index.

```csharp
public static IndexBitSet FromPositionList(ReadOnlySpan<int> indexArray)
```

```csharp
public static IndexBitSet FromPositionPair(int index1, int index2)
```
Creates a set containing two distinct indices (index1 < index2).

```csharp
public static IndexBitSet FromPositionTriplet(int index1, int index2, int index3)
```
Creates a set containing three distinct indices in strictly increasing order.

```csharp
public static IndexBitSet FromPredicate(int length, Func<int, bool> predicate)
```

```csharp
public static IndexBitSet FromUInt64Pattern(ulong bitPattern)
```
Creates an index set from a 64-bit bit pattern.

```csharp
public int GetByteCount()
```
Gets the minimal number of bytes needed to serialize the set using little-endian byte order.

```csharp
public IEnumerable<ValueTuple<int, int>> GetContiguousRanges()
```
Enumerates contiguous sequences of set indices as (Start, Length) pairs. Highly optimized using bitwise arithmetic to skip intermediate zeros and ones.

```csharp
public IEnumerator<int> GetEnumerator()
```
Enumerates all indices in the set in increasing order.

```csharp
public int GetHashCode()
```

```csharp
public IEnumerable<int> GetIndices()
```
Returns an enumerable sequence of all indices in the set in increasing order.

```csharp
public int[] GetIndicesAsArray()
```
Extracts all set indices into a newly allocated integer array with optimal performance.

```csharp
public ReadOnlySpan<int> GetIndicesAsSpan()
```
Gets a read-only span over the explicitly extracted indices. Note: Callers should prefer `TryGetIndices(Int32}, Int32)` for zero-allocation performance.

```csharp
public int GetNextClearBit(int startIndex)
```
Returns the first clear bit at or after startIndex. Returns -1 only if no clear bit exists within the supported int index space.

```csharp
public int GetNextSetBit(int startIndex)
```
Finds the index of the first-set bit at or after the specified starting index. Returns -1 if no further set bits exist.

```csharp
public int GetPreviousClearBit(int startIndex)
```
Returns the last clear bit at or before startIndex, or -1 if all bits in [0, startIndex] are set.

```csharp
public int GetPreviousSetBit(int startIndex)
```
Returns the last set bit at or before startIndex, or -1 if none exists.

```csharp
public IEnumerable<ValueTuple<int, int>> GetZeroRanges(int universeLength)
```
Enumerates contiguous zero-bit ranges inside the finite universe [0, universeLength).

```csharp
public int HammingDistance(IndexBitSet other)
```
Computes the Hamming distance between this set and another (the number of indices that differ).

```csharp
public bool HasSingleBit()
```
Checks whether the set contains exactly one index.

```csharp
public IndexBitSet Intersect(IndexBitSet other)
```
Returns the intersection of this set and another set.

```csharp
public int IntersectCount(IndexBitSet other)
```
Computes the number of indices that are common to this set and another (intersection cardinality).

```csharp
public bool IsBitSet(int index)
```
Determines whether the set contains a specific index.

```csharp
public bool IsDisjoint(IndexBitSet other)
```
Determines whether this set is disjoint from another set (i.e., they share no indices).

```csharp
public bool IsProperSubsetOf(IndexBitSet other)
```
Determines whether this set is a proper subset of another set.

```csharp
public bool IsProperSupersetOf(IndexBitSet other)
```
Determines whether this set is a proper superset of another set.

```csharp
public bool IsRangeEmpty(int start, int count)
```
Determines whether the range [start, start + count - 1] contains no set bits.

```csharp
public bool IsRangeFull(int start, int count)
```
Determines whether every bit in the range [start, start + count - 1] is set.

```csharp
public bool IsSubsetOf(IndexBitSet other)
```
Determines whether this set is a subset of another set.

```csharp
public bool IsSupersetOf(IndexBitSet other)
```
Determines whether this set is a superset of another set.

```csharp
public bool IsValid()
```
Validates the internal state: if Blocks is not null, it must have no trailing zero blocks.

```csharp
public double JaccardSimilarity(IndexBitSet other)
```
Computes the Jaccard similarity coefficient between this set and another: |intersection| / |union|. Returns 1.0 if both sets are empty.

```csharp
public IndexBitSet KeepBitsInRange(int start, int count)
```
Keeps only bits in the range [start, start + count - 1]. Bits outside the range are cleared.

```csharp
public IndexBitSet KeepRange(int start, int count)
```
Alias for KeepBitsInRange.

```csharp
public IndexBitSet NextBinary()
```
Increments the set by one (adds 1 to the underlying binary number).

```csharp
public IndexBitSet NextGrayCode()
```
Gets the next bit pattern in the Gray code sequence from the current bit pattern.

```csharp
public double OverlapCoefficient(IndexBitSet other)
```
Computes the overlap coefficient between this set and another: |intersection| / min(|this|, |other|). Returns 0.0 if the smaller set is empty.

```csharp
public bool Overlaps(IndexBitSet other)
```
Determines whether this set overlaps with another set (i.e., they share at least one index).

```csharp
public IndexBitSet PrevBinary()
```
Decrements the set by one (subtracts 1 from the underlying binary number).

```csharp
public IndexBitSet PrevGrayCode()
```
Gets the previous bit pattern in the Gray code sequence from the current bit pattern.

```csharp
public int Rank(int index)
```
Computes the Rank of the index: the number of set bits strictly less than the given index. This complements the indexer (Select) operation.

```csharp
public IndexBitSet RemoveRange(int start, int count)
```
Alias for ClearBitsInRange.

```csharp
public IndexBitSet ReverseBits(int bitLength)
```
Reverses the bits of the set within a specified universe size. Index 0 swaps with (bitLength - 1), 1 with (bitLength - 2), etc.

```csharp
public IndexBitSet RotateLeft(int offset, int bitLength)
```
Rotates bits left within a finite bit universe [0, bitLength - 1]. Bits outside the universe are discarded.

```csharp
public IndexBitSet RotateRight(int offset, int bitLength)
```
Rotates bits right within a finite bit universe [0, bitLength - 1]. Bits outside the universe are discarded.

```csharp
public IndexBitSet Select(Func<int, int> selector)
```

```csharp
public IndexBitSet SetBit(int index, bool value)
```
Sets or clears a bit depending on the given value.

```csharp
public IndexBitSet SetBitsInRange(int start, int count)
```
Sets all bits in the range [start, start + count - 1].

```csharp
public bool SetEquals(IndexBitSet other)
```
Determines whether this set equals another set.

```csharp
public IndexBitSet ShiftLeft(int offset)
```
Shifts the bit pattern to the left by a given offset (effectively adding the offset to every index).

```csharp
public IndexBitSet ShiftRight(int offset)
```
Shifts the bit pattern to the right by a given offset (effectively subtracting the offset from every index). Indices that become negative are discarded.

```csharp
public IndexBitSet Skip(int count)
```
Skips the first count indices by ordinal position.

```csharp
public IndexBitSet Subtract(IndexBitSet other)
```
Performs arbitrary-precision subtraction of another set from this set.

```csharp
public IndexBitSet SymmetricExcept(IndexBitSet other)
```
Returns the symmetric difference of this set and another set.

```csharp
public IndexBitSet Take(int count)
```
Takes the first count indices by ordinal position.

```csharp
public T[] ToArray<T>(int size, Func<bool, T> bitMapping)
```

```csharp
public T[] ToArray<T>(int size, T trueValue, T falseValue)
```

```csharp
public string ToBinaryString()
```
Returns the binary string representation of the underlying bits (little-endian: lowest index is rightmost bit).

```csharp
public bool[] ToBooleanArray(int size)
```
Creates a boolean array of the given size where each element is true if the corresponding index is present in the set and false otherwise.

```csharp
public byte[] ToByteArray()
```
Serializes the set into a minimal little-endian byte array.

```csharp
public IndexBitSet ToggleBit(int index)
```
Toggles the presence of a given index (adds it if absent, removes it if present).

```csharp
public IndexBitSet ToggleBitsInRange(int start, int count)
```
Toggles all bits in the range [start, start + count - 1].

```csharp
public IndexBitSet ToggleRange(int start, int count)
```
Alias for ToggleBitsInRange.

```csharp
public IndexBitSet ToGrayCode()
```
Converts this set, treating it as a standard binary pattern, into its corresponding Gray code pattern.

```csharp
public IndexSet ToIndexSet()
```
Converts this index set storage into a general `IndexSet` .

```csharp
public string ToString()
```
Returns a mathematical set representation of the indices (e.g., "{0, 2, 5}").

```csharp
public ulong ToUInt64()
```
Converts the set to a 64-bit pattern. Throws if the set cannot fit into 64 bits.

```csharp
public ulong[] ToUInt64Array()
```
Returns a normalized copy of the underlying 64-bit blocks. Empty sets return an empty array.

```csharp
public bool TryCopyBlocksTo(Span<ulong> destination)
```

```csharp
public bool TryGetFirstIndex(int out index)
```

```csharp
public bool TryGetIndexAt(int ordinal, int out index)
```

```csharp
public int TryGetIndexPosition(int index)
```
Tries to get the ordinal position of a given index within the sorted set.

```csharp
public bool TryGetIndices(Span<int> destination, int out written)
```

```csharp
public bool TryGetLastIndex(int out index)
```

```csharp
public bool TryGetNextClearBit(int startIndex, int out index)
```

```csharp
public bool TryGetNextSetBit(int startIndex, int out index)
```

```csharp
public bool TryGetPosition(int index, int out position)
```

```csharp
public bool TryGetPreviousClearBit(int startIndex, int out index)
```

```csharp
public bool TryGetPreviousSetBit(int startIndex, int out index)
```

```csharp
public bool TryGetUInt64(ulong out pattern)
```

```csharp
public IndexBitSet TryInsert(int index)
```
Attempts to insert an index into the set. If the index is already present, the original set is returned.

```csharp
public IndexBitSet TryRemove(int index)
```
Attempts to remove an index from the set. If the index is not present, the original set is returned.

```csharp
public bool TryWriteBytes(Span<byte> destination)
```

```csharp
public IndexBitSet Union(IndexBitSet other)
```
Returns the union of this set and another set.

```csharp
public int UnionCount(IndexBitSet other)
```
Computes the number of indices that are in the union of this set and another (union cardinality).

```csharp
public IndexBitSet Where(Func<int, bool> predicate)
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(IndexBitSet, IndexBitSet)` |  |
| `implicit operator IndexSet(IndexBitSet)` |  |
| `implicit operator IndexBitSet(IndexSet)` |  |
| `operator !=(IndexBitSet, IndexBitSet)` |  |

### Int32BitUtils

```csharp
public class Int32BitUtils
```

See here for reference: https://graphics.stanford.edu/~seander/bithacks.html

**Properties**

| Signature | Description |
| --- | --- |
| `public static int MaxBitPatternSize { get; }` | The largest bit pattern that can be handled |
| `public static int MaxBitPosition { get; }` | The maximum possible value for a bit position |
| `public static int MinBitPosition { get; }` | The minimum possible value for a bit position |

**Methods** (extension methods)

```csharp
public int AppendPattern(this int bitPattern1, int size, int bitPattern2)
```
Given two bit patterns and a bit size, this shifts the first pattern by size bits to the left and appends the second to combine the two patterns using an OR bitwise operation. For example 1010.AppendPattern(5, 0001) gives 1010 0 0001

```csharp
public bool BitToBoolean(this int bitPattern, int bitPosition)
```
Returns true or false depending on the value of the bit at the given position being 1 or 0.

```csharp
public int BooleansToPattern(this IEnumerable<bool> boolsSeq)
```

```csharp
public static int BooleansToPattern(bool[] boolsSeq)
```
Converts a sequence of boolean values into a bit pattern. The first item in the sequence corresponds to a 1 or 0 in the LSB of the pattern and so on.

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, int bitPattern, string zeroElement)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, int bitPattern, string zeroElement, string separator)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, int bitPattern, string zeroElement, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, int bitPattern, string zeroElement, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public IEnumerable<string> ConcatenateUsingPatterns(this IEnumerable<string> stringsList, IEnumerable<int> bitPatternsList, string zeroElement)
```

```csharp
public int CountOnes(this int bitPattern)
```
Count the number of ones in the given bit pattern

```csharp
public static int CreateBitMask(int bitsCount)
```
Create a full-width-safe mask containing a number of ones as given. For example CreateBitMask(3) returns 111 (i.e. 7 decimal). Returns all ones (-1) when `bitsCount` equals the full 32-bit width, and 0 when it is 0. This is the consistently-named counterpart of `CreateBitMask(Int32)` , `CreateBitMask(Int32)` and `CreateBitMask(Int32)` .

```csharp
public static int CreateMask(int bitsCount)
```
Create a mask containing a number of ones as given. For example CreateFullMask(3) returns 111 (i.e. 7 decimal)

```csharp
public static int CreateMask(int bitPosition1, int bitPosition2)
```
Create a mask where all positions between the given are set to 1

```csharp
public int FirstOneBitPosition(this int bitPattern)
```
Returns the bit position of the first one bit in the given pattern. If the pattern is zero this returns -1.

```csharp
public int Gcd(this int a, int b)
```
Computes the Greatest Common Divisor (GCD) of two integers using the Euclidean algorithm

```csharp
public int GcdBinary(this int a, int b)
```
Computes the Greatest Common Divisor (GCD) of two integers using the binary GCD algorithm (Stein's algorithm). Highly efficient for large integers, using bit operations instead of modulus.

```csharp
public IEnumerable<int> GetBasicPatterns(this int bitPattern)
```
Split the given pattern into its basic patterns each containing a single 1. For example GetBasicPatterns(14) gives {2, 4, 8}

```csharp
public static IEnumerable<int> GetInt32TestPatterns()
```
Generate some patterns containing 1, 2, and 3 bits to test functions of this class

```csharp
public IEnumerable<KeyValuePair<int, T>> GetMappedRange<T>(this int count, Func<int, T> mappingFunc)
```

```csharp
public IEnumerable<KeyValuePair<int, T>> GetMappedRange<T>(this int count, int offset, Func<int, T> mappingFunc)
```

```csharp
public IEnumerable<int> GetProperSubPatterns(this int bitPattern)
```
Split the given pattern into its proper sub-patterns. For example GetProperSubPatterns(11) gives {1, 2, 3, 8, 9, 10} (i.e. the proper sub-patterns of 1011 are 0001, 0010, 0011, 1000, 1001, and 1010)

```csharp
public IEnumerable<int> GetProperSuperPatterns(this int bitPattern, int bitsCount)
```
Finds all proper super patterns of the given pattern having a given number of bits.

```csharp
public IEnumerable<int> GetProperSuperPatternsInside(this int bitPattern, int superPattern)
```
Finds all proper super patterns of the given pattern that are sub-patterns of another superPattern.

```csharp
public IEnumerable<int> GetRange(this int count)
```
Get the integers in the range 0 .. count-1

```csharp
public IEnumerable<T> GetRange<T>(this int count, Func<int, T> indexMapping)
```

```csharp
public IEnumerable<int> GetRange(this int count, int offset)
```
Get the integers in the range offset .. offset+count-1

```csharp
public IEnumerable<int> GetSetBitPositions(this int bitPattern)
```
Returns the positions of the set bits (ones) in the given bit pattern in increasing order. This is an alias of `PatternToPositions(Int32)` under the canonical name used by `GetSetBitPositions(UInt64)` and `GetSetBitPositions(UInt128)` .

```csharp
public IEnumerable<int> GetSubPatterns(this int bitPattern)
```
Split the given pattern into its sub patterns. For example GetSubPatterns(11) gives {0, 1, 2, 3, 8, 9, 10, 11} (i.e. the sub-patterns of 1011 are 0000, 0001, 0010, 0011, 1000, 1001, 1010, and 1011)

```csharp
public IEnumerable<int> GetSuperPatterns(this int bitPattern, int bitsCount)
```
Finds all super patterns of the given pattern having a given number of bits.

```csharp
public IEnumerable<int> GetSuperPatternsInside(this int bitPattern, int superPattern)
```
Finds all super patterns of the given pattern that are sub-patterns of another superPattern.

```csharp
public int IntegerCount(this int minValue, int maxValue)
```
Get the inclusive number of integers between minValue and maxValue

```csharp
public int InvertBitAt(this int bitPattern, int bitPosition)
```
Inverts the value of the bit at the given position

```csharp
public int InvertBitsAt(this int bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public int InvertBitsAt(this int bitPattern, int[] bitPositions)
```
Inverts the bits at the given positions

```csharp
public bool IsBasicPattern(this int bitPattern)
```
Returns true if this is a basic pattern (i.e. an integer between 1 and 2^30 that is a power of 2)

```csharp
public bool IsEven(this int bitPattern)
```
Tests if bitPattern is an even integer

```csharp
public bool IsEven(this int bitPattern, int maxValue)
```
Tests if bitPattern is an even integer not larger than the given max value

```csharp
public int IsEvenToBinaryInteger(this int bitPattern)
```
If bitPattern is an even integer returns 1, else 0

```csharp
public int IsEvenToBipolarInteger(this int bitPattern)
```
If bitPattern is an even integer returns 1, else -1

```csharp
public bool IsOdd(this int bitPattern)
```
Tests if bitPattern is an odd integer

```csharp
public bool IsOdd(this int bitPattern, int maxValue)
```
Tests if bitPattern is an odd integer not larger than the given max value

```csharp
public int IsOddToBinaryInteger(this int bitPattern)
```
If bitPattern is an odd integer returns 1, else 0

```csharp
public int IsOddToBipolarInteger(this int bitPattern)
```
If bitPattern is an odd integer returns 1, else -1

```csharp
public bool IsOneAt(this int bitPattern, int bitPosition)
```
Tests if the bit at the given position is a one

```csharp
public bool IsProperSubPatternOf(this int bitPattern, int superPattern)
```
Returns true if the given bit pattern is a proper sub pattern of the other input.

```csharp
public bool IsProperSuperPatternOf(this int bitPattern, int subPattern)
```
Returns true if the given bit pattern is a proper super pattern of the other input.

```csharp
public bool IsSubPatternOf(this int bitPattern, int superPattern)
```
Returns true if the given bit pattern is a sub pattern of the other input.

```csharp
public bool IsSuperPatternOf(this int bitPattern, int subPattern)
```
Returns true if the given bit pattern is a super pattern of the other input.

```csharp
public bool IsValidBitPattern(this string s)
```
True if the given string consists only of 1's and 0's and has length lass than 32 charactrers

```csharp
public bool IsValidBitPattern(this string s, int bitsCount)
```
True if the given string consists only of 1's and 0's and has length lass than 32 charactrers and equal to the given bitsCount

```csharp
public bool IsValidSign(this int value)
```
If value is -1, 0, or 1

```csharp
public bool IsZeroAt(this int bitPattern, int bitPosition)
```
Tests if the bit at the given position is a zero

```csharp
public bool IsZeroOrBasicPattern(this int bitPattern)
```
Returns true if this is a zero or basic pattern (i.e. an integer between 0 and 2^30 that is a power of 2)

```csharp
public int LastOneBitPosition(this int bitPattern)
```
Returns the bit position of the last one bit in the given pattern. If the pattern is zero this returns -1.

```csharp
public IEnumerable<T> MapRange<T>(this int count, Func<int, T> mappingFunc)
```

```csharp
public IEnumerable<T> MapRange<T>(this int count, int offset, Func<int, T> mappingFunc)
```

```csharp
public int Max(this int a, int b)
```
Get the maximum of two integers

```csharp
public int Max(this int a, int b, int c)
```
Get the maximum of three integers

```csharp
public int MergeWithPattern(this int bitPattern1, int bitMask, int bitPattern2)
```
This selects the bits from pattern1 where bitMask has a zero and bits from pattern2 where bitMask has a one into a single pattern.

```csharp
public int Min(this int a, int b)
```
Get the minimum of two integers

```csharp
public int Min(this int a, int b, int c)
```
Get the minimum of three integers

```csharp
public int NextPermutation(this int bitPattern)
```
Suppose we have a pattern of N bits set to 1 in an integer and we want the next permutation of N (1 bits) in a lexicographical sense. For example, if N is 3 and the bit pattern is 00010011, the next patterns would be 00010101, 00010110, 00011001,00011010, 00011100, 00100011, and so forth.

```csharp
public int NormalizeSign(this int sign)
```
Convert an arbitrary integer into a sign value in {-1, 0, 1}

```csharp
public static IEnumerable<int> OnesPermutations(int patternSize, int onesCount)
```
Constructs all distinct patterns of fixed size containing a given number of ones

```csharp
public static IEnumerable<int> PatternsBetween(int firstPattern, int secondPattern)
```
Gets the numbers between two patterns.

```csharp
public IEnumerable<bool> PatternToBooleans(this int bitPattern)
```
Converts the given pattern into a list of boolean values

```csharp
public IEnumerable<bool> PatternToBooleans(this int bitPattern, int bitsCount)
```
Converts the given pattern into a list of boolean values with a given number of items

```csharp
public int PatternToMask(this int bitPattern)
```
Create a full mask that contains the given pattern

```csharp
public IEnumerable<int> PatternToPositions(this int bitPattern)
```
Returns a list of bit positions where ones are present in the given bit pattern

```csharp
public IEnumerable<T> PatternToSequence<T>(this int bitPattern, T zeroItem, T oneItem)
```

```csharp
public IEnumerable<T> PatternToSequence<T>(this int bitPattern, int bitsCount, T zeroItem, T oneItem)
```

```csharp
public string PatternToString(this int bitPattern)
```
Converts the given bit pattern into a string of '1' and '0' characters with the MSB at the first character and the LSB at the last character

```csharp
public string PatternToString(this int bitPattern, int bitsCount)
```
Converts the given bit pattern into a string of '1' and '0' characters with the MSB at the first character and the LSB at the last character

```csharp
public IEnumerable<T> PickItemsUsingPattern<T>(this IEnumerable<T> items, int bitPattern)
```

```csharp
public IEnumerable<T> PickUsingPattern<T>(this IEnumerable<T> items, int bitPattern)
```

```csharp
public int PositionsToPattern(this IEnumerable<int> bitPositions)
```

```csharp
public static int PositionsToPattern(int[] bitPositions)
```
Returns a bit pattern containing ones at the positions given in a list of bit positions

```csharp
public int Power2LowerLimit(this int bitPattern)
```
Returns the largest integer that is a power of 2 (i.e. 1, 2, 4, 8, 16, etc.) that is smaller or equal to the given integer. If the given integer is 0 this returns 0.

```csharp
public int Power2LowerLimitExponent(this int n)
```
Returns the largest exponent k such that 2^k is less or equal to n. If n == 0 returns -1 (since no 2^k less or equal 0 for finite k).

```csharp
public int Power2UpperLimit(this int bitPattern)
```
Returns the smallest integer that is a power of 2 (i.e. 1, 2, 4, 8, 16, etc.) that is larger or equal to the given integer. If the given integer is 0 this returns 0.

```csharp
public int Power2UpperLimitExponent(this int n)
```
Returns the smallest exponent k such that 2^k >= n. For n == 0, returns 0 (since 2^0 = 1 >= 0).

```csharp
public Dictionary<int, T> RangeToDictionary<T>(this int count, Func<int, T> keyValueFunc)
```

```csharp
public IEnumerable<T> Repeat<T>(this int count, T value)
```

```csharp
public int ReverseBits(this int bitPattern, int bitsCount)
```
Reverse the order of bits in the given bit pattern

```csharp
public int SetBitAt(this int bitPattern, int bitPosition, bool value)
```
Sets a bit at the given position using a boolean value

```csharp
public int SetBitsToOneAt(this int bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public int SetBitsToOneAt(this int bitPattern, int[] bitPositions)
```
Sets the bits at the given positions to one

```csharp
public int SetBitsToZeroAt(this int bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public int SetBitsToZeroAt(this int bitPattern, int[] bitPositions)
```
Sets the bits at the given positions to zero

```csharp
public int SetBitToOneAt(this int bitPattern, int bitPosition)
```
Sets the bit at the given position to one

```csharp
public int SetBitToZeroAt(this int bitPattern, int bitPosition)
```
Sets the bit at the given position to zero

```csharp
public void SplitByLargestBasicPattern(this int bitPattern, int out basicPattern, int out subPattern)
```

```csharp
public void SplitBySmallestBasicPattern(this int bitPattern, int out basicPattern, int out subPattern)
```

```csharp
public int StringToPattern(this string binaryString)
```
Converts the given string into a bit pattern by putting a 1 at the positions corresponding to where the '1' character is found in the string. The MSB in the pattern is the first character.

```csharp
public int StringToPattern(this string binaryString, char oneChar)
```
Converts the given string into a bit pattern by putting a 1 at the positions corresponding to where the oneChar character is found in the string. The MSB in the pattern is the first character of the string while the LSB is the last character.

```csharp
public int ToBinaryInteger(this bool value)
```
Converts the given boolean into 1 (true) or 0 (false)

```csharp
public int ToBipolarInteger(this bool value)
```
Converts the given boolean into 1 (true) or -1 (false)

```csharp
public bool TryGetMaxValue(this IEnumerable<int> valuesList, int out maxValue)
```

```csharp
public bool TryGetMinValue(this IEnumerable<int> valuesList, int out minValue)
```

```csharp
public static IEnumerable<int> ZerosPermutations(int patternSize, int zerosCount)
```
Constructs all distinct patterns of fixed size containing a given number of zeros

### TriStateValue

```csharp
public struct TriStateValue : IEquatable<TriStateValue>, IComparable<TriStateValue>
```

A three-valued logic value that can be True (1), False (-1), or Undecided (0). Arithmetic and logic operators follow Kleene three-valued logic semantics.

**Properties**

| Signature | Description |
| --- | --- |
| `public static TriStateValue False { get; }` | The false value (stored as -1) |
| `public bool IsFalse { get; }` | True if this value equals False |
| `public bool IsFalseOrUndecided { get; }` | True if this value is either False or Undecided |
| `public bool IsTrue { get; }` | True if this value equals True |
| `public bool IsTrueOrFalse { get; }` | True if this value is either True or False (i.e. decided) |
| `public bool IsTrueOrUndecided { get; }` | True if this value is either True or Undecided |
| `public bool IsUndecided { get; }` | True if this value equals Undecided |
| `public static TriStateValue True { get; }` | The true value (stored as +1) |
| `public static TriStateValue Undecided { get; }` | The undecided value (stored as 0) |
| `public int Value { get; }` | The internal integer storage: +1 for True, -1 for False, and 0 for Undecided |

**Methods**

```csharp
public int CompareTo(TriStateValue other)
```
Compare this value with another based on the stored integer values (False < Undecided < True)

```csharp
public static TriStateValue CreateFromInt32(int valueValue)
```
Create a tri-state value from a 32-bit integer: positive maps to True, negative maps to False, and zero maps to Undecided

```csharp
public bool Equals(TriStateValue other)
```
Compare this value with another for equality based on the stored integer values

```csharp
public bool Equals(object obj)
```
Compare this value with an arbitrary object for equality

```csharp
public int GetHashCode()
```
Compute the hash code of the stored integer value

```csharp
public TriStateValue Power(int powerValue)
```
Raise this value to an integer power. Any value raised to the power 0 is True. True raised to any power is True; False depends on the parity of the power; Undecided raised to a positive power is Undecided, while a negative power of Undecided is undefined and throws an exception

```csharp
public float ToFloat32()
```
Convert this value to its single-precision representation (+1, 0, or -1)

```csharp
public double ToFloat64()
```
Convert this value to its double-precision representation (+1, 0, or -1)

```csharp
public int ToInt32()
```
Convert this value to its 32-bit integer representation (+1, 0, or -1)

```csharp
public long ToInt64()
```
Convert this value to its 64-bit integer representation (+1, 0, or -1)

```csharp
public string ToString()
```
Get the string representation of the stored integer value (+1, 0, or -1)

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(TriStateValue, TriStateValue)` | Equality comparison based on the stored integer values |
| `operator !=(TriStateValue, TriStateValue)` | Inequality comparison based on the stored integer values |

### UInt128BitUtils

```csharp
public class UInt128BitUtils
```

Utility class for bit-level manipulation of 128-bit unsigned integer patterns. Bit position 0 is the least significant bit and position 127 the most significant bit

**Properties**

| Signature | Description |
| --- | --- |
| `public static int MaxBitPatternSize { get; }` | The largest bit pattern that can be handled |
| `public static int MaxBitPosition { get; }` | The maximum possible value for a bit position |
| `public static int MinBitPosition { get; }` | The minimum possible value for a bit position |

**Methods** (extension methods)

```csharp
public UInt128 AppendPattern(this UInt128 bitPattern1, int size, UInt128 bitPattern2)
```
Given two bit patterns and a bit size, this shifts the first pattern by size bits to the left and appends the second to combine the two patterns using an OR bitwise operation. For example 1010.AppendPattern(5, 0001) gives 1010 UInt128.Zero 0001

```csharp
public bool BitToBoolean(this UInt128 bitPattern, int bitPosition)
```
Returns true or false depending on the value of the bit at the given position being UInt128.One or UInt128.Zero.

```csharp
public UInt128 BooleansToPattern(this IEnumerable<bool> boolSeq)
```

```csharp
public static UInt128 BooleansToPattern(bool[] boolSeq)
```
Converts a sequence of boolean values into a bit pattern. The first item in the sequence corresponds to a UInt128.One or UInt128.Zero in the LSB of the pattern and so on.

```csharp
public UInt128 ComplementBits(this UInt128 bitPattern)
```
Compute the bitwise complement of all 128 bits of the given pattern

```csharp
public UInt128 ComplementBits(this UInt128 bitPattern, int bitCount)
```
Compute the bitwise complement of the given pattern restricted to the lower bitCount bits (the remaining bits are cleared)

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, UInt128 bitPattern, string zeroElement)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, UInt128 bitPattern, string zeroElement, string separator)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, UInt128 bitPattern, string zeroElement, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, UInt128 bitPattern, string zeroElement, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public IEnumerable<string> ConcatenateUsingPatterns(this IEnumerable<string> stringsList, IEnumerable<UInt128> bitPatternsList, string zeroElement)
```

```csharp
public int CountOnes(this UInt128 bitPattern)
```
Count the number of ones in the given bit pattern

```csharp
public bool CountOnesEquals(this UInt128 bitPattern, int onesCount)
```
Return true if the number of ones in the given bit pattern is equal to the given count

```csharp
public static UInt128 CreateBitMask(int bitsCount)
```
Create a full-width-safe mask containing a number of ones as given. For example CreateBitMask(3) returns 111 (i.e. 7 decimal). Returns all ones when `bitsCount` equals the full 128-bit width, and 0 when it is 0. This is the consistently-named counterpart of `CreateBitMask(Int32)` , `CreateBitMask(Int32)` and `CreateBitMask(Int32)` .

```csharp
public UInt128 CreateBitMaskUInt128(this int bitsCount)
```
Create a mask containing a number of ones as given. For example CreateFullMask(3) returns 111 (i.e. 7 decimal)

```csharp
public static UInt128 CreateMask(int bitPosition1, int bitPosition2)
```
Create a mask where all positions between the given are set to 1

```csharp
public Pair<int> FirstLastOneBitPosition(this UInt128 bitPattern)
```
Returns the positions of the first (lowest) and last (highest) one bits in the given pattern as a pair. If the pattern is zero both positions are -1

```csharp
public int FirstOneBitPosition(this UInt128 bitPattern)
```
Returns the bit position of the first one bit in the given pattern. If the pattern is zero this returns -1.

```csharp
public IEnumerable<UInt128> GetBasicPatterns(this UInt128 bitPattern)
```
Split the given pattern into its basic patterns each containing a single UInt128.One. For example GetBasicPatterns(14) gives {2, 4, 8}

```csharp
public IEnumerable<KeyValuePair<UInt128, T>> GetMappedRange<T>(this UInt128 count, Func<UInt128, T> mappingFunc)
```

```csharp
public IEnumerable<KeyValuePair<UInt128, T>> GetMappedRange<T>(this UInt128 count, UInt128 offset, Func<UInt128, T> mappingFunc)
```

```csharp
public int GetNthSetBitPosition(this UInt128 bits, int index)
```
Gets the position of the k-th set bit (1) in the bit pattern, scanning from LSB (bit 0) to MSB (bit 127).

```csharp
public IEnumerable<UInt128> GetProperSubPatterns(this UInt128 bitPattern)
```
Split the given pattern into its proper sub-patterns. For example GetProperSubPatterns(11) gives {UInt128.One, 2, 3, 8, 9, 10} (i.e. the proper sub-patterns of 1011 are 0001, 0010, 0011, 1000, 1001, and 1010)

```csharp
public IEnumerable<UInt128> GetProperSuperPatterns(this UInt128 bitPattern, int bitsCount)
```
Finds all proper super patterns of the given pattern having a given number of bits.

```csharp
public IEnumerable<UInt128> GetProperSuperPatternsInside(this UInt128 bitPattern, UInt128 superPattern)
```
Finds all proper super patterns of the given pattern that are sub-patterns of another superPattern.

```csharp
public IEnumerable<UInt128> GetRange(this UInt128 count)
```
Get the integers in the range 0 .. count-1

```csharp
public IEnumerable<UInt128> GetRange(this UInt128 count, UInt128 offset)
```
Get the integers in the range offset .. offset+count-1

```csharp
public IEnumerable<T> GetRange<T>(this UInt128 count, Func<UInt128, T> mappingFunc)
```

```csharp
public IEnumerable<T> GetSetBitMappedPositions<T>(this UInt128 bitPattern, Func<int, T> indexMapping)
```

```csharp
public IEnumerable<int> GetSetBitPositions(this UInt128 bitPattern)
```
Returns a list of bit positions where ones are present in the given bit pattern

```csharp
public int[] GetSetBitPositionsAsArray(this UInt128 value)
```
Converts an UInt128 bit pattern into an array containing the positions of set bits (1s), ordered from the least significant bit (0 min) to most (127 max).

```csharp
public ReadOnlySpan<int> GetSetBitPositionsAsSpan(this UInt128 value)
```
Converts an UInt128 bit pattern into a ReadOnlySpan containing the positions of set bits (1s), ordered from the least significant bit (0 min) to most (127 max).

```csharp
public IEnumerable<int> GetSetBitPositionsReversed(this UInt128 bitPattern)
```
Returns a list of bit positions where ones are present in the given bit pattern

```csharp
public IEnumerable<UInt128> GetSubBitPatterns(this UInt128 bitPattern)
```
Enumerate all sub-patterns of the given pattern (i.e. all patterns obtained by clearing zero or more of its one bits), including the zero pattern and the pattern itself

```csharp
public IEnumerable<UInt128> GetSubBitPatternsInGrayOrder(this UInt128 bitPattern)
```
Enumerate all sub-patterns of the given pattern in Gray code order, where each successive sub-pattern differs from the previous one by exactly one bit

```csharp
public IEnumerable<UInt128> GetSubBitPatternsOfSize(this UInt128 bitPattern, int k)
```
Enumerate all sub-patterns of the given pattern containing exactly k one bits

```csharp
public IEnumerable<UInt128> GetSubBitPatternsOfSizeInGrayOrder(this UInt128 bitPattern, int k)
```
Enumerate all sub-patterns of the given pattern containing exactly k one bits, in an order where successive sub-patterns differ by a minimal number of bits

```csharp
public IEnumerable<UInt128> GetSubBitPatternsOfSizeInRange(this UInt128 bitPattern, int minSize, int maxSize)
```
Enumerate all sub-patterns of the given pattern whose number of one bits lies between minSize and maxSize (inclusive)

```csharp
public IEnumerable<UInt128> GetSubBitPatternsOfSizeInRangeInGrayOrder(this UInt128 bitPattern, int minSize, int maxSize)
```
Enumerate all sub-patterns of the given pattern whose number of one bits lies between minSize and maxSize (inclusive), with the sub-patterns of each size visited in a Gray-combination order

```csharp
public IEnumerable<UInt128> GetSubPatterns(this UInt128 bitPattern)
```
Split the given pattern into its sub patterns. For example GetSubPatterns(11) gives {UInt128.Zero, UInt128.One, 2, 3, 8, 9, 10, 11} (i.e. the sub-patterns of 1011 are 0000, 0001, 0010, 0011, 1000, 1001, 1010, and 1011)

```csharp
public IEnumerable<UInt128> GetSuperPatterns(this UInt128 bitPattern, int bitsCount)
```
Finds all super patterns of the given pattern having a given number of bits.

```csharp
public IEnumerable<UInt128> GetSuperPatternsInside(this UInt128 bitPattern, UInt128 superPattern)
```
Finds all super patterns of the given pattern that are sub-patterns of another superPattern.

```csharp
public UInt128 InvertBitAt(this UInt128 bitPattern, int bitPosition)
```
Inverts the value of the bit at the given position

```csharp
public UInt128 InvertBitsAt(this UInt128 bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public UInt128 InvertBitsAt(this UInt128 bitPattern, int[] bitPositions)
```
Inverts the bits at the given positions

```csharp
public bool IsBasicPattern(this UInt128 bitPattern)
```
Returns true if this is a basic pattern (i.e. an integer between UInt128.One and 2^30 that is a power of 2)

```csharp
public bool IsEven(this UInt128 bitPattern)
```
Tests if bitPattern is an even integer

```csharp
public bool IsOdd(this UInt128 bitPattern)
```
Tests if bitPattern is an odd integer

```csharp
public bool IsOneAt(this UInt128 bitPattern, int bitPosition)
```
Tests if the bit at the given position is a one

```csharp
public bool IsProperSubPatternOf(this UInt128 bitPattern, UInt128 superPattern)
```
Returns true if the given bit pattern is a proper sub pattern of the other input.

```csharp
public bool IsProperSuperPatternOf(this UInt128 bitPattern, UInt128 subPattern)
```
Returns true if the given bit pattern is a proper super pattern of the other input.

```csharp
public bool IsSubPatternOf(this UInt128 bitPattern, UInt128 superPattern)
```
Returns true if the given bit pattern is a sub pattern of the other input.

```csharp
public bool IsSuperPatternOf(this UInt128 bitPattern, UInt128 subPattern)
```
Returns true if the given bit pattern is a super pattern of the other input.

```csharp
public bool IsValidBitPattern(this string s)
```
True if the given string consists only of UInt128.One's and 0's and has length lass than 128 charactrers

```csharp
public bool IsValidBitPattern(this string s, int bitsCount)
```
True if the given string consists only of UInt128.One's and UInt128.Zero's and has length lass than 32 charactrers and equal to the given bitsCount

```csharp
public bool IsZeroAt(this UInt128 bitPattern, int bitPosition)
```
Tests if the bit at the given position is a zero

```csharp
public bool IsZeroOrBasicPattern(this UInt128 bitPattern)
```
Returns true if this is a zero or basic pattern (i.e. an integer between UInt128.Zero and 2^30 that is a power of 2)

```csharp
public int LastOneBitPosition(this UInt128 bitPattern)
```
Returns the bit position of the last one bit in the given pattern. If the pattern is zero this returns -UInt128.One.

```csharp
public IEnumerable<T> MapRange<T>(this UInt128 count, Func<UInt128, T> mappingFunc)
```

```csharp
public IEnumerable<T> MapRange<T>(this UInt128 count, UInt128 offset, Func<UInt128, T> mappingFunc)
```

```csharp
public UInt128 Max(this UInt128 a, UInt128 b)
```
Get the maximum of two unsigned 128-bit integers

```csharp
public UInt128 Max(this UInt128 a, UInt128 b, UInt128 c)
```
Get the maximum of three unsigned 128-bit integers

```csharp
public UInt128 MergeWithPattern(this UInt128 bitPattern1, UInt128 bitMask, UInt128 bitPattern2)
```
This selects the bits from pattern1 where bitMask has a zero and bits from pattern2 where bitMask has a one into a single pattern.

```csharp
public UInt128 Min(this UInt128 a, UInt128 b)
```
Get the minimum of two unsigned 128-bit integers

```csharp
public UInt128 Min(this UInt128 a, UInt128 b, UInt128 c)
```
Get the minimum of three unsigned 128-bit integers

```csharp
public UInt128 NextPermutation(this UInt128 bitPattern)
```
Suppose we have a pattern of N bits set to UInt128.One in an integer and we want the next permutation of N (UInt128.One bits) in a lexicographical sense. For example, if N is 3 and the bit pattern is 00010011, the next patterns would be 00010101, 00010110, 00011001,00011010, 00011100, 00100011, and so forth.

```csharp
public static IEnumerable<UInt128> OnesPermutations(int patternSize, int onesCount)
```
Constructs all distinct patterns of fixed size containing a given number of ones

```csharp
public static IEnumerable<UInt128> PatternsBetween(UInt128 firstPattern, UInt128 secondPattern)
```
Gets the numbers between two patterns.

```csharp
public IEnumerable<bool> PatternToBooleans(this UInt128 bitPattern)
```
Converts the given pattern into a list of boolean values

```csharp
public IEnumerable<bool> PatternToBooleans(this UInt128 bitPattern, int bitsCount)
```
Converts the given pattern into a list of boolean values with a given number of items

```csharp
public UInt128 PatternToMask(this UInt128 bitPattern)
```
Create a full mask that contains the given pattern

```csharp
public IEnumerable<T> PatternToSequence<T>(this UInt128 bitPattern, T zeroItem, T oneItem)
```

```csharp
public IEnumerable<T> PatternToSequence<T>(this UInt128 bitPattern, int bitsCount, T zeroItem, T oneItem)
```

```csharp
public string PatternToString(this UInt128 bitPattern)
```
Converts the given bit pattern into a string of 'UInt128.One' and 'UInt128.Zero' characters with the MSB at the first character and the LSB at the last character

```csharp
public string PatternToString(this UInt128 bitPattern, int bitsCount)
```
Converts the given bit pattern into a string of 'UInt128.One' and 'UInt128.Zero' characters with the MSB at the first character and the LSB at the last character

```csharp
public string PatternToString(this UInt128 bitPattern, IEnumerable<char> items)
```

```csharp
public string PatternToStringPadRight(this UInt128 bitPattern, int bitsCount, int leftBitsCount, char paddingChar = -)
```
Converts the given bit pattern into a string of the given size where the left-most bits are taken from the pattern and the remaining positions are filled with the given padding character

```csharp
public IEnumerable<KeyValuePair<UInt128, T>> PickIndexedItemsUsingPattern<T>(this IEnumerable<T> items, UInt128 bitPattern)
```

```csharp
public IEnumerable<T> PickItemsUsingPattern<T>(this IEnumerable<T> items, UInt128 bitPattern)
```

```csharp
public IEnumerable<T> PickUsingPattern<T>(this IEnumerable<T> items, UInt128 bitPattern)
```

```csharp
public UInt128 PositionsToPattern(this IEnumerable<int> bitPositions)
```

```csharp
public static UInt128 PositionsToPattern(int[] bitPositions)
```
Returns a bit pattern containing ones at the positions given in a list of bit positions

```csharp
public UInt128 Power2LowerLimit(this UInt128 bitPattern)
```
Returns the largest integer that is a power of 2 (i.e. UInt128.One, 2, 4, 8, 16, etc.) that is smaller or equal to the given integer. If the given integer is 0 this returns 0.

```csharp
public UInt128 Power2UpperLimit(this UInt128 bitPattern)
```
Returns the smallest integer that is a power of 2 (i.e. UInt128.One, 2, 4, 8, 16, etc.) that is larger or equal to the given integer. If the given integer is UInt128.Zero this returns 0.

```csharp
public T[] RangeToArray<T>(this UInt128 count, Func<UInt128, T> keyValueFunc)
```

```csharp
public Dictionary<UInt128, T> RangeToDictionary<T>(this UInt128 count, Func<UInt128, T> keyValueFunc)
```

```csharp
public IEnumerable<T> Repeat<T>(this UInt128 count, T value)
```

```csharp
public UInt128 ReverseBits(this UInt128 bitPattern)
```
Reverse all 128 bits of input UInt128.

```csharp
public UInt128 ReversePrefixBits(this UInt128 bitPattern, int n)
```
Reverse lowest n bits of input UInt128.

```csharp
public UInt128 ReverseSliceBits(this UInt128 bitPattern, int start, int end)
```
Reverse bits within an arbitrary slice [start..end], inclusive (0 = LSB). Optimized so [0..127] simply calls ReverseBits().

```csharp
public UInt128 ReverseSuffixBits(this UInt128 bitPattern, int n)
```
Reverse highest n bits of input UInt128.

```csharp
public UInt128 SetBitAt(this UInt128 bitPattern, int bitPosition, bool value)
```
Sets a bit at the given position using a boolean value

```csharp
public UInt128 SetBitsToOneAt(this UInt128 bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public UInt128 SetBitsToOneAt(this UInt128 bitPattern, int[] bitPositions)
```
Sets the bits at the given positions to one

```csharp
public UInt128 SetBitsToZeroAt(this UInt128 bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public UInt128 SetBitsToZeroAt(this UInt128 bitPattern, int[] bitPositions)
```
Sets the bits at the given positions to zero

```csharp
public UInt128 SetBitToOneAt(this UInt128 bitPattern, int bitPosition)
```
Sets the bit at the given position to one

```csharp
public UInt128 SetBitToZeroAt(this UInt128 bitPattern, int bitPosition)
```
Sets the bit at the given position to zero

```csharp
public UInt128 ShiftOnes(this UInt128 bitPattern, int offset)
```
Shift the given pattern left (positive offset) or right (negative offset) without letting any one bit fall out of the 128-bit range; an offset that would discard a one bit throws an exception

```csharp
public static Pair<UInt128> Sort(UInt128 a, UInt128 b)
```
Sort two unsigned 128-bit integers into an ascending pair

```csharp
public static Triplet<UInt128> Sort(UInt128 a, UInt128 b, UInt128 c)
```
Sort three unsigned 128-bit integers into an ascending triplet

```csharp
public void SplitByLargestBasicPattern(this UInt128 bitPattern, UInt128 out basicPattern, UInt128 out subPattern)
```

```csharp
public void SplitBySmallestBasicPattern(this UInt128 bitPattern, UInt128 out basicPattern, UInt128 out subPattern)
```

```csharp
public UInt128 StringToPattern(this string binaryString, char oneChar)
```
Converts the given string into a bit pattern by putting a UInt128.One at the positions corresponding to where the oneChar character is found in the string. The MSB in the pattern is the first character of the string while the LSB is the last character.

```csharp
public UInt128 StringToUnsignedLongPattern(this string binaryString)
```
Converts the given string into a bit pattern by putting a UInt128.One at the positions corresponding to where the 'UInt128.One' character is found in the string. The MSB in the pattern is the first character.

```csharp
public bool TryGetMaxValue(this IEnumerable<UInt128> valuesList, UInt128 out maxValue)
```

```csharp
public bool TryGetMinValue(this IEnumerable<UInt128> valuesList, UInt128 out minValue)
```

```csharp
public int TryGetNthSetBitPosition(this UInt128 bits, int index)
```
Gets the position of the k-th set bit (1) in the bit pattern, scanning from LSB (bit 0) to MSB (bit 127).

```csharp
public static IEnumerable<UInt128> ZerosPermutations(int patternSize, int zerosCount)
```
Constructs all distinct patterns of fixed size containing a given number of zeros

### UInt32BitUtils

```csharp
public class UInt32BitUtils
```

See here for reference: https://graphics.stanford.edu/~seander/bithacks.html

**Properties**

| Signature | Description |
| --- | --- |
| `public static int MaxBitPatternSize { get; }` | The largest bit pattern that can be handled |
| `public static int MaxBitPosition { get; }` | The maximum possible value for a bit position |
| `public static int MinBitPosition { get; }` | The minimum possible value for a bit position |

**Methods** (extension methods)

```csharp
public uint AppendPattern(this uint bitPattern1, int size, uint bitPattern2)
```
Given two bit patterns and a bit size, this shifts the first pattern by size bits to the left and appends the second to combine the two patterns using an OR bitwise operation. For example 1010.AppendPattern(5, 0001) gives 1010 0U 0001

```csharp
public uint BinaryToGrayCode(this uint binary)
```
Converts this standard binary pattern into its corresponding 32-bit Gray code pattern.

```csharp
public bool BitToBoolean(this uint bitPattern, int bitPosition)
```
Returns true or false depending on the value of the bit at the given position being 1U or 0U.

```csharp
public uint BooleansToPattern(this IEnumerable<bool> boolsSeq)
```

```csharp
public static uint BooleansToPattern(bool[] boolsSeq)
```
Converts a sequence of boolean values into a bit pattern. The first item in the sequence corresponds to a 1U or 0U in the LSB of the pattern and so on.

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, uint bitPattern, string zeroElement)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, uint bitPattern, string zeroElement, string separator)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, uint bitPattern, string zeroElement, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, uint bitPattern, string zeroElement, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public IEnumerable<string> ConcatenateUsingPatterns(this IEnumerable<string> stringsList, IEnumerable<uint> bitPatternsList, string zeroElement)
```

```csharp
public int CountOnes(this uint bitPattern)
```
Count the number of ones in the given bit pattern

```csharp
public static uint CreateBitMask(int bitsCount)
```
Create a full-width-safe mask containing a number of ones as given. For example CreateBitMask(3) returns 111 (i.e. 7 decimal). Returns all ones when `bitsCount` equals the full 32-bit width, and 0 when it is 0. This is the consistently-named counterpart of `CreateBitMask(Int32)` , `CreateBitMask(Int32)` and `CreateBitMask(Int32)` .

```csharp
public static uint CreateMask(int bitsCount)
```
Create a mask containing a number of ones as given. For example CreateFUlMask(3) returns 111 (i.e. 7 decimal)

```csharp
public static uint CreateMask(int bitPosition1, int bitPosition2)
```
Create a mask where all positions between the given are set to 1

```csharp
public int FirstOneBitPosition(this uint bitPattern)
```
Returns the bit position of the first one bit in the given pattern. If the pattern is zero this returns -1.

```csharp
public IEnumerable<uint> GetBasicPatterns(this uint bitPattern)
```
Split the given pattern into its basic patterns each containing a single 1U. For example GetBasicPatterns(14) gives {2, 4, 8}

```csharp
public IEnumerable<KeyValuePair<uint, T>> GetMappedRange<T>(this uint count, Func<uint, T> mappingFunc)
```

```csharp
public IEnumerable<KeyValuePair<uint, T>> GetMappedRange<T>(this uint count, uint offset, Func<uint, T> mappingFunc)
```

```csharp
public IEnumerable<uint> GetProperSubPatterns(this uint bitPattern)
```
Split the given pattern into its proper sub-patterns. For example GetProperSubPatterns(11) gives {1U, 2, 3, 8, 9, 10} (i.e. the proper sub-patterns of 1011 are 0001, 0010, 0011, 1000, 1001, and 1010)

```csharp
public IEnumerable<uint> GetProperSuperPatterns(this uint bitPattern, int bitsCount)
```
Finds all proper super patterns of the given pattern having a given number of bits.

```csharp
public IEnumerable<uint> GetProperSuperPatternsInside(this uint bitPattern, uint superPattern)
```
Finds all proper super patterns of the given pattern that are sub-patterns of another superPattern.

```csharp
public IEnumerable<uint> GetRange(this uint count)
```
Get the integers in the range 0 .. count-1

```csharp
public IEnumerable<uint> GetRange(this uint count, uint offset)
```
Get the integers in the range offset .. offset+count-1

```csharp
public IEnumerable<int> GetSetBitPositions(this uint bitPattern)
```
Returns the positions of the set bits (ones) in the given bit pattern in increasing order. This is an alias of `PatternToPositions(UInt32)` under the canonical name used by `GetSetBitPositions(UInt64)` and `GetSetBitPositions(UInt128)` .

```csharp
public IEnumerable<uint> GetSubPatterns(this uint bitPattern)
```
Split the given pattern into its sub patterns. For example GetSubPatterns(11) gives {0U, 1U, 2, 3, 8, 9, 10, 11} (i.e. the sub-patterns of 1011 are 0000, 0001, 0010, 0011, 1000, 1001, 1010, and 1011)

```csharp
public IEnumerable<uint> GetSuperPatterns(this uint bitPattern, int bitsCount)
```
Finds all super patterns of the given pattern having a given number of bits.

```csharp
public IEnumerable<uint> GetSuperPatternsInside(this uint bitPattern, uint superPattern)
```
Finds all super patterns of the given pattern that are sub-patterns of another superPattern.

```csharp
public static IEnumerable<uint> GetUInt32TestPatterns()
```
Generate some patterns containing 1, 2, and 3 bits to test functions of this class

```csharp
public uint GrayCodeToBinary(this uint gray)
```
Performs an optimal logarithmic XOR cascade to convert a 32-bit Gray code to standard binary.

```csharp
public uint InvertBitAt(this uint bitPattern, int bitPosition)
```
Inverts the value of the bit at the given position

```csharp
public uint InvertBitsAt(this uint bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public uint InvertBitsAt(this uint bitPattern, int[] bitPositions)
```
Inverts the bits at the given positions

```csharp
public bool IsBasicPattern(this uint bitPattern)
```
Returns true if this is a basic pattern (i.e. an integer between 1U and 2^30 that is a power of 2)

```csharp
public bool IsEven(this uint bitPattern)
```
Tests if bitPattern is an even integer

```csharp
public bool IsOdd(this uint bitPattern)
```
Tests if bitPattern is an odd integer

```csharp
public bool IsOneAt(this uint bitPattern, int bitPosition)
```
Tests if the bit at the given position is a one

```csharp
public bool IsProperSubPatternOf(this uint bitPattern, uint superPattern)
```
Returns true if the given bit pattern is a proper sub pattern of the other input.

```csharp
public bool IsProperSuperPatternOf(this uint bitPattern, uint subPattern)
```
Returns true if the given bit pattern is a proper super pattern of the other input.

```csharp
public bool IsSubPatternOf(this uint bitPattern, uint superPattern)
```
Returns true if the given bit pattern is a sub pattern of the other input.

```csharp
public bool IsSuperPatternOf(this uint bitPattern, uint subPattern)
```
Returns true if the given bit pattern is a super pattern of the other input.

```csharp
public bool IsValidBitPattern(this string s)
```
True if the given string consists only of 1U's and 0U's and has length lass than 32 charactrers

```csharp
public bool IsValidBitPattern(this string s, int bitsCount)
```
True if the given string consists only of 1U's and 0U's and has length lass than 32 charactrers and equal to the given bitsCount

```csharp
public bool IsZeroAt(this uint bitPattern, int bitPosition)
```
Tests if the bit at the given position is a zero

```csharp
public bool IsZeroOrBasicPattern(this uint bitPattern)
```
Returns true if this is a zero or basic pattern (i.e. an integer between 0U and 2^30 that is a power of 2)

```csharp
public int LastOneBitPosition(this uint bitPattern)
```
Returns the bit position of the last one bit in the given pattern. If the pattern is zero this returns -1U.

```csharp
public int Log2Ceiling(this uint x)
```
Computes the ceiling of log base 2 of the given 32-bit integer (i.e. the smallest k such that 2^k is greater or equal to x). https://stackoverflow.com/questions/3272424/compute-fast-log-base-2-ceiling

```csharp
public IEnumerable<T> MapRange<T>(this uint count, Func<uint, T> mappingFunc)
```

```csharp
public IEnumerable<T> MapRange<T>(this uint count, uint offset, Func<uint, T> mappingFunc)
```

```csharp
public uint Max(this uint a, uint b)
```
Get the maximum of two unsigned integers

```csharp
public uint Max(this uint a, uint b, uint c)
```
Get the maximum of three unsigned integers

```csharp
public uint MergeWithPattern(this uint bitPattern1, uint bitMask, uint bitPattern2)
```
This selects the bits from pattern1 where bitMask has a zero and bits from pattern2 where bitMask has a one into a single pattern.

```csharp
public uint Min(this uint a, uint b)
```
Get the minimum of two unsigned integers

```csharp
public uint Min(this uint a, uint b, uint c)
```
Get the minimum of three unsigned integers

```csharp
public uint NextPermutation(this uint bitPattern)
```
Suppose we have a pattern of N bits set to 1U in an integer and we want the next permutation of N (1U bits) in a lexicographical sense. For example, if N is 3 and the bit pattern is 00010011, the next patterns woUd be 00010101, 00010110, 00011001,00011010, 00011100, 00100011, and so forth.

```csharp
public static IEnumerable<uint> OnesPermutations(int patternSize, int onesCount)
```
Constructs all distinct patterns of fixed size containing a given number of ones

```csharp
public static IEnumerable<uint> PatternsBetween(uint firstPattern, uint secondPattern)
```
Gets the numbers between two patterns.

```csharp
public IEnumerable<bool> PatternToBooleans(this uint bitPattern)
```
Converts the given pattern into a list of boolean values

```csharp
public IEnumerable<bool> PatternToBooleans(this uint bitPattern, int bitsCount)
```
Converts the given pattern into a list of boolean values with a given number of items

```csharp
public uint PatternToMask(this uint bitPattern)
```
Create a fUl mask that contains the given pattern

```csharp
public IEnumerable<int> PatternToPositions(this uint bitPattern)
```
Returns a list of bit positions where ones are present in the given bit pattern

```csharp
public IEnumerable<T> PatternToSequence<T>(this uint bitPattern, T zeroItem, T oneItem)
```

```csharp
public IEnumerable<T> PatternToSequence<T>(this uint bitPattern, int bitsCount, T zeroItem, T oneItem)
```

```csharp
public string PatternToString(this uint bitPattern)
```
Converts the given bit pattern into a string of '1U' and '0U' characters with the MSB at the first character and the LSB at the last character

```csharp
public string PatternToString(this uint bitPattern, int bitsCount)
```
Converts the given bit pattern into a string of '1U' and '0U' characters with the MSB at the first character and the LSB at the last character

```csharp
public string PatternToStringPadRight(this uint bitPattern, int bitsCount, int leftBitsCount, char paddingChar = -)
```
Converts the given bit pattern into a string of the given size where the left-most bits are taken from the pattern and the remaining positions are filled with the given padding character

```csharp
public IEnumerable<KeyValuePair<uint, T>> PickIndexedItemsUsingPattern<T>(this IEnumerable<T> items, uint bitPattern)
```

```csharp
public IEnumerable<T> PickItemsUsingPattern<T>(this IEnumerable<T> items, uint bitPattern)
```

```csharp
public IEnumerable<T> PickUsingPattern<T>(this IEnumerable<T> items, uint bitPattern)
```

```csharp
public uint PositionsToPattern(this IEnumerable<int> bitPositions)
```

```csharp
public static uint PositionsToPattern(int[] bitPositions)
```
Returns a bit pattern containing ones at the positions given in a list of bit positions

```csharp
public uint Power2LowerLimit(this uint bitPattern)
```
Returns the largest integer that is a power of 2 (i.e. 1U, 2, 4, 8, 16, etc.) that is smaller or equal to the given integer. If the given integer is 0 this returns 0.

```csharp
public uint Power2UpperLimit(this uint bitPattern)
```
Returns the smallest integer that is a power of 2 (i.e. 1U, 2, 4, 8, 16, etc.) that is larger or equal to the given integer. If the given integer is 0U this returns 0.

```csharp
public Dictionary<uint, T> RangeToDictionary<T>(this uint count, Func<uint, T> keyValueFunc)
```

```csharp
public IEnumerable<T> Repeat<T>(this uint count, T value)
```

```csharp
public uint ReverseBits(this uint bitPattern)
```
Reverse all 32 bits of input uint.

```csharp
public uint ReversePrefixBits(this uint bitPattern, int n)
```
Reverse lowest n bits of input uint.

```csharp
public static uint ReverseSliceBits(uint bitPattern, int start, int end)
```
Reverse bits within an arbitrary slice [start..end], inclusive (0 = LSB). Optimized so [0..31] simply calls ReverseBits().

```csharp
public static uint ReverseSuffixBits(uint bitPattern, int n)
```
Reverse highest n bits of input uint.

```csharp
public uint SetBitAt(this uint bitPattern, int bitPosition, bool value)
```
Sets a bit at the given position using a boolean value

```csharp
public uint SetBitsToOneAt(this uint bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public uint SetBitsToOneAt(this uint bitPattern, int[] bitPositions)
```
Sets the bits at the given positions to one

```csharp
public uint SetBitsToZeroAt(this uint bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public uint SetBitsToZeroAt(this uint bitPattern, int[] bitPositions)
```
Sets the bits at the given positions to zero

```csharp
public uint SetBitToOneAt(this uint bitPattern, int bitPosition)
```
Sets the bit at the given position to one

```csharp
public uint SetBitToZeroAt(this uint bitPattern, int bitPosition)
```
Sets the bit at the given position to zero

```csharp
public void SplitByLargestBasicPattern(this uint bitPattern, uint out basicPattern, uint out subPattern)
```

```csharp
public void SplitBySmallestBasicPattern(this uint bitPattern, uint out basicPattern, uint out subPattern)
```

```csharp
public uint StringToPattern(this string binaryString, char oneChar)
```
Converts the given string into a bit pattern by putting a 1U at the positions corresponding to where the oneChar character is found in the string. The MSB in the pattern is the first character of the string while the LSB is the last character.

```csharp
public uint StringToUnsignedLongPattern(this string binaryString)
```
Converts the given string into a bit pattern by putting a 1U at the positions corresponding to where the '1U' character is found in the string. The MSB in the pattern is the first character.

```csharp
public bool TryGetMaxValue(this IEnumerable<uint> valuesList, uint out maxValue)
```

```csharp
public bool TryGetMinValue(this IEnumerable<uint> valuesList, uint out minValue)
```

```csharp
public static IEnumerable<uint> ZerosPermutations(int patternSize, int zerosCount)
```
Constructs all distinct patterns of fixed size containing a given number of zeros

### UInt64BitUtils

```csharp
public class UInt64BitUtils
```

See here for reference: https://graphics.stanford.edu/~seander/bithacks.html

**Properties**

| Signature | Description |
| --- | --- |
| `public static int MaxBitPatternSize { get; }` | The largest bit pattern that can be handled |
| `public static int MaxBitPosition { get; }` | The maximum possible value for a bit position |
| `public static int MinBitPosition { get; }` | The minimum possible value for a bit position |

**Methods** (extension methods)

```csharp
public ulong AppendPattern(this ulong bitPattern1, int size, ulong bitPattern2)
```
Given two bit patterns and a bit size, this shifts the first pattern by size bits to the left and appends the second to combine the two patterns using an OR bitwise operation. For example 1010.AppendPattern(5, 0001) gives 1010 0ul 0001

```csharp
public ulong BinaryToGrayCode(this ulong binary)
```
Converts this standard binary pattern into its corresponding Gray code pattern.

```csharp
public bool BitToBoolean(this ulong bitPattern, int bitPosition)
```
Returns true or false depending on the value of the bit at the given position being 1ul or 0ul.

```csharp
public ulong BooleansToPattern(this IEnumerable<bool> boolsSeq)
```

```csharp
public static ulong BooleansToPattern(bool[] boolsSeq)
```
Converts a sequence of boolean values into a bit pattern. The first item in the sequence corresponds to a 1ul or 0ul in the LSB of the pattern and so on.

```csharp
public ulong ComplementBits(this ulong bitPattern)
```
Compute the bitwise complement of all 64 bits of the given pattern

```csharp
public ulong ComplementBits(this ulong bitPattern, int bitCount)
```
Compute the bitwise complement of the given pattern restricted to the lower bitCount bits (the remaining bits are cleared)

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, ulong bitPattern, string zeroElement)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, ulong bitPattern, string zeroElement, string separator)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, ulong bitPattern, string zeroElement, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public string ConcatenateUsingPattern(this IEnumerable<string> stringsList, ulong bitPattern, string zeroElement, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public IEnumerable<string> ConcatenateUsingPatterns(this IEnumerable<string> stringsList, IEnumerable<ulong> bitPatternsList, string zeroElement)
```

```csharp
public int CountOnes(this ulong bitPattern)
```
Count the number of ones in the given bit pattern

```csharp
public bool CountOnesEquals(this ulong bitPattern, int onesCount)
```
Return true if the number of ones in the given bit pattern is equal to the given count

```csharp
public static ulong CreateBitMask(int bitsCount)
```
Create a full-width-safe mask containing a number of ones as given. For example CreateBitMask(3) returns 111 (i.e. 7 decimal). Returns all ones when `bitsCount` equals the full 64-bit width, and 0 when it is 0. This is the consistently-named counterpart of `CreateBitMask(Int32)` , `CreateBitMask(Int32)` and `CreateBitMask(Int32)` .

```csharp
public ulong CreateBitMaskUInt64(this int bitsCount)
```
Create a mask containing a number of ones as given. For example CreateFullMask(3) returns 111 (i.e. 7 decimal)

```csharp
public static ulong CreateMask(int bitPosition1, int bitPosition2)
```
Create a mask where all positions between the given are set to 1

```csharp
public Pair<int> FirstLastOneBitPosition(this ulong bitPattern)
```
Returns the positions of the first (lowest) and last (highest) one bits in the given pattern as a pair. If the pattern is zero both positions are -1

```csharp
public int FirstOneBitPosition(this ulong bitPattern)
```
Returns the bit position of the first one bit in the given pattern. If the pattern is zero this returns -1.

```csharp
public IEnumerable<ulong> GetBasicPatterns(this ulong bitPattern)
```
Split the given pattern into its basic patterns each containing a single 1ul. For example GetBasicPatterns(14) gives {2, 4, 8}

```csharp
public static IEnumerable<long> GetInt64TestPatterns()
```
Generate some patterns containing 1, 2, and 3 bits to test functions of this class

```csharp
public IEnumerable<KeyValuePair<ulong, T>> GetMappedRange<T>(this ulong count, Func<ulong, T> mappingFunc)
```

```csharp
public IEnumerable<KeyValuePair<ulong, T>> GetMappedRange<T>(this ulong count, ulong offset, Func<ulong, T> mappingFunc)
```

```csharp
public int GetNthSetBitPosition(this ulong bits, int index)
```
Gets the position of the k-th set bit (1) in the bit pattern, scanning from LSB (bit 0) to MSB (bit 63).

```csharp
public IEnumerable<ulong> GetProperSubPatterns(this ulong bitPattern)
```
Split the given pattern into its proper sub-patterns. For example GetProperSubPatterns(11) gives {1ul, 2, 3, 8, 9, 10} (i.e. the proper sub-patterns of 1011 are 0001, 0010, 0011, 1000, 1001, and 1010)

```csharp
public IEnumerable<ulong> GetProperSuperPatterns(this ulong bitPattern, int bitsCount)
```
Finds all proper super patterns of the given pattern having a given number of bits.

```csharp
public IEnumerable<ulong> GetProperSuperPatternsInside(this ulong bitPattern, ulong superPattern)
```
Finds all proper super patterns of the given pattern that are sub-patterns of another superPattern.

```csharp
public IEnumerable<ulong> GetRange(this ulong count)
```
Get the integers in the range 0 .. count-1

```csharp
public IEnumerable<ulong> GetRange(this ulong count, ulong offset)
```
Get the integers in the range offset .. offset+count-1

```csharp
public IEnumerable<T> GetRange<T>(this ulong count, Func<ulong, T> mappingFunc)
```

```csharp
public IEnumerable<T> GetSetBitMappedPositions<T>(this ulong bitPattern, Func<int, T> indexMapping)
```

```csharp
public IEnumerable<int> GetSetBitPositions(this ulong bitPattern)
```
Returns a list of bit positions where ones are present in the given bit pattern

```csharp
public int[] GetSetBitPositionsAsArray(this ulong value)
```
Converts an ulong bit pattern into an array containing the positions of set bits (1s), ordered from the least significant bit (0 min) to most (63 max).

```csharp
public ReadOnlySpan<int> GetSetBitPositionsAsSpan(this ulong value)
```
Converts an ulong bit pattern into a ReadOnlySpan containing the positions of set bits (1s), ordered from the least significant bit (0 min) to most (63 max).

```csharp
public IEnumerable<int> GetSetBitPositionsReversed(this ulong bitPattern)
```
Returns a list of bit positions where ones are present in the given bit pattern

```csharp
public IEnumerable<ulong> GetSubBitPatterns(this ulong bitPattern)
```
Enumerate all sub-patterns of the given pattern (i.e. all patterns obtained by clearing zero or more of its one bits), including the zero pattern and the pattern itself

```csharp
public IEnumerable<ulong> GetSubBitPatternsInGrayOrder(this ulong bitPattern)
```
Enumerate all sub-patterns of the given pattern in Gray code order, where each successive sub-pattern differs from the previous one by exactly one bit

```csharp
public IEnumerable<ulong> GetSubBitPatternsOfSize(this ulong bitPattern, int k)
```
Enumerate all sub-patterns of the given pattern containing exactly k one bits

```csharp
public IEnumerable<ulong> GetSubBitPatternsOfSizeInGrayOrder(this ulong bitPattern, int k)
```
Enumerate all sub-patterns of the given pattern containing exactly k one bits, in an order where successive sub-patterns differ by a minimal number of bits

```csharp
public IEnumerable<ulong> GetSubBitPatternsOfSizeInRange(this ulong bitPattern, int minSize, int maxSize)
```
Enumerate all sub-patterns of the given pattern whose number of one bits lies between minSize and maxSize (inclusive)

```csharp
public IEnumerable<ulong> GetSubBitPatternsOfSizeInRangeInGrayOrder(this ulong bitPattern, int minSize, int maxSize)
```
Enumerate all sub-patterns of the given pattern whose number of one bits lies between minSize and maxSize (inclusive), with the sub-patterns of each size visited in a Gray-combination order

```csharp
public IEnumerable<ulong> GetSubPatterns(this ulong bitPattern)
```
Split the given pattern into its sub patterns. For example GetSubPatterns(11) gives {0ul, 1ul, 2, 3, 8, 9, 10, 11} (i.e. the sub-patterns of 1011 are 0000, 0001, 0010, 0011, 1000, 1001, 1010, and 1011)

```csharp
public IEnumerable<ulong> GetSuperPatterns(this ulong bitPattern, int bitsCount)
```
Finds all super patterns of the given pattern having a given number of bits.

```csharp
public IEnumerable<ulong> GetSuperPatternsInside(this ulong bitPattern, ulong superPattern)
```
Finds all super patterns of the given pattern that are sub-patterns of another superPattern.

```csharp
public static IEnumerable<ulong> GetUInt64TestPatterns()
```
Generate some patterns containing 1, 2, and 3 bits to test functions of this class

```csharp
public ulong GrayCodeToBinary(this ulong gray)
```
Performs an optimal logarithmic XOR cascade to convert a 64-bit Gray code to standard binary.

```csharp
public ulong InvertBitAt(this ulong bitPattern, int bitPosition)
```
Inverts the value of the bit at the given position

```csharp
public ulong InvertBitsAt(this ulong bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public ulong InvertBitsAt(this ulong bitPattern, int[] bitPositions)
```
Inverts the bits at the given positions

```csharp
public bool IsBasicPattern(this ulong bitPattern)
```
Returns true if this is a basic pattern (i.e. an integer between 1ul and 2^30 that is a power of 2)

```csharp
public bool IsEven(this ulong bitPattern)
```
Tests if bitPattern is an even integer

```csharp
public bool IsOdd(this ulong bitPattern)
```
Tests if bitPattern is an odd integer

```csharp
public bool IsOneAt(this ulong bitPattern, int bitPosition)
```
Tests if the bit at the given position is a one

```csharp
public bool IsProperSubPatternOf(this ulong bitPattern, ulong superPattern)
```
Returns true if the given bit pattern is a proper sub pattern of the other input.

```csharp
public bool IsProperSuperPatternOf(this ulong bitPattern, ulong subPattern)
```
Returns true if the given bit pattern is a proper super pattern of the other input.

```csharp
public bool IsSubPatternOf(this ulong bitPattern, ulong superPattern)
```
Returns true if the given bit pattern is a sub pattern of the other input.

```csharp
public bool IsSuperPatternOf(this ulong bitPattern, ulong subPattern)
```
Returns true if the given bit pattern is a super pattern of the other input.

```csharp
public bool IsValidBitPattern(this string s)
```
True if the given string consists only of 1ul's and 0ul's and has length lass than 32 charactrers

```csharp
public bool IsValidBitPattern(this string s, int bitsCount)
```
True if the given string consists only of 1ul's and 0ul's and has length lass than 32 charactrers and equal to the given bitsCount

```csharp
public bool IsZeroAt(this ulong bitPattern, int bitPosition)
```
Tests if the bit at the given position is a zero

```csharp
public bool IsZeroOrBasicPattern(this ulong bitPattern)
```
Returns true if this is a zero or basic pattern (i.e. an integer between 0ul and 2^30 that is a power of 2)

```csharp
public int LastOneBitPosition(this ulong bitPattern)
```
Returns the bit position of the last one bit in the given pattern. If the pattern is zero this returns -1ul.

```csharp
public int Log2Ceiling(this ulong x)
```
https://stackoverflow.com/questions/3272424/compute-fast-log-base-2-ceiling

```csharp
public IEnumerable<T> MapRange<T>(this ulong count, Func<ulong, T> mappingFunc)
```

```csharp
public IEnumerable<T> MapRange<T>(this ulong count, ulong offset, Func<ulong, T> mappingFunc)
```

```csharp
public ulong Max(this ulong a, ulong b)
```
Get the maximum of two unsigned integers

```csharp
public ulong Max(this ulong a, ulong b, ulong c)
```
Get the maximum of three unsigned integers

```csharp
public ulong MergeWithPattern(this ulong bitPattern1, ulong bitMask, ulong bitPattern2)
```
This selects the bits from pattern1 where bitMask has a zero and bits from pattern2 where bitMask has a one into a single pattern.

```csharp
public ulong Min(this ulong a, ulong b)
```
Get the minimum of two unsigned integers

```csharp
public ulong Min(this ulong a, ulong b, ulong c)
```
Get the minimum of three unsigned integers

```csharp
public ulong NextPermutation(this ulong bitPattern)
```
Suppose we have a pattern of N bits set to 1ul in an integer and we want the next permutation of N (1ul bits) in a lexicographical sense. For example, if N is 3 and the bit pattern is 00010011, the next patterns would be 00010101, 00010110, 00011001,00011010, 00011100, 00100011, and so forth.

```csharp
public static IEnumerable<ulong> OnesPermutations(int patternSize, int onesCount)
```
Constructs all distinct patterns of fixed size containing a given number of ones

```csharp
public static IEnumerable<ulong> PatternsBetween(ulong firstPattern, ulong secondPattern)
```
Gets the numbers between two patterns.

```csharp
public IEnumerable<bool> PatternToBooleans(this ulong bitPattern)
```
Converts the given pattern into a list of boolean values

```csharp
public IEnumerable<bool> PatternToBooleans(this ulong bitPattern, int bitsCount)
```
Converts the given pattern into a list of boolean values with a given number of items

```csharp
public ulong PatternToMask(this ulong bitPattern)
```
Create a full mask that contains the given pattern

```csharp
public IEnumerable<T> PatternToSequence<T>(this ulong bitPattern, T zeroItem, T oneItem)
```

```csharp
public IEnumerable<T> PatternToSequence<T>(this ulong bitPattern, int bitsCount, T zeroItem, T oneItem)
```

```csharp
public string PatternToString(this ulong bitPattern)
```
Converts the given bit pattern into a string of '1ul' and '0ul' characters with the MSB at the first character and the LSB at the last character

```csharp
public string PatternToString(this ulong bitPattern, int bitsCount)
```
Converts the given bit pattern into a string of '1ul' and '0ul' characters with the MSB at the first character and the LSB at the last character

```csharp
public string PatternToString(this ulong bitPattern, IEnumerable<char> items)
```

```csharp
public string PatternToStringPadRight(this ulong bitPattern, int bitsCount, int leftBitsCount, char paddingChar = -)
```
Converts the given bit pattern into a string of the given size where the left-most bits are taken from the pattern and the remaining positions are filled with the given padding character

```csharp
public IEnumerable<KeyValuePair<ulong, T>> PickIndexedItemsUsingPattern<T>(this IEnumerable<T> items, ulong bitPattern)
```

```csharp
public IEnumerable<T> PickItemsUsingPattern<T>(this IEnumerable<T> items, ulong bitPattern)
```

```csharp
public IEnumerable<T> PickUsingPattern<T>(this IEnumerable<T> items, ulong bitPattern)
```

```csharp
public ulong PositionsToPattern(this IEnumerable<int> bitPositions)
```

```csharp
public static ulong PositionsToPattern(int[] bitPositions)
```
Returns a bit pattern containing ones at the positions given in a list of bit positions

```csharp
public ulong Power2LowerLimit(this ulong bitPattern)
```
Returns the largest integer that is a power of 2 (i.e. 1ul, 2, 4, 8, 16, etc.) that is smaller or equal to the given integer. If the given integer is 0 this returns 0.

```csharp
public ulong Power2UpperLimit(this ulong bitPattern)
```
Returns the smallest integer that is a power of 2 (i.e. 1ul, 2, 4, 8, 16, etc.) that is larger or equal to the given integer. If the given integer is 0ul this returns 0.

```csharp
public T[] RangeToArray<T>(this ulong count, Func<ulong, T> keyValueFunc)
```

```csharp
public Dictionary<ulong, T> RangeToDictionary<T>(this ulong count, Func<ulong, T> keyValueFunc)
```

```csharp
public IEnumerable<T> Repeat<T>(this ulong count, T value)
```

```csharp
public ulong ReverseBits(this ulong bitPattern)
```
Reverse all 64 bits of input ulong.

```csharp
public ulong ReversePrefixBits(this ulong bitPattern, int n)
```
Reverse lowest n bits of input ulong.

```csharp
public ulong ReverseSliceBits(this ulong bitPattern, int start, int end)
```
Reverse bits within an arbitrary slice [start..end], inclusive (0 = LSB). Optimized so [0..63] simply calls ReverseBits().

```csharp
public ulong ReverseSuffixBits(this ulong bitPattern, int n)
```
Reverse highest n bits of input ulong.

```csharp
public ulong SetBitAt(this ulong bitPattern, int bitPosition, bool value)
```
Sets a bit at the given position using a boolean value

```csharp
public ulong SetBitsToOneAt(this ulong bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public ulong SetBitsToOneAt(this ulong bitPattern, int[] bitPositions)
```
Sets the bits at the given positions to one

```csharp
public ulong SetBitsToZeroAt(this ulong bitPattern, IEnumerable<int> bitPositions)
```

```csharp
public ulong SetBitsToZeroAt(this ulong bitPattern, int[] bitPositions)
```
Sets the bits at the given positions to zero

```csharp
public ulong SetBitToOneAt(this ulong bitPattern, int bitPosition)
```
Sets the bit at the given position to one

```csharp
public ulong SetBitToZeroAt(this ulong bitPattern, int bitPosition)
```
Sets the bit at the given position to zero

```csharp
public ulong ShiftOnes(this ulong bitPattern, int offset)
```
Shift the given pattern left (positive offset) or right (negative offset) without letting any one bit fall out of the 64-bit range; an offset that would discard a one bit throws an exception

```csharp
public static Pair<ulong> Sort(ulong a, ulong b)
```
Sort two unsigned integers into an ascending pair

```csharp
public static Triplet<ulong> Sort(ulong a, ulong b, ulong c)
```
Sort three unsigned integers into an ascending triplet

```csharp
public void SplitByLargestBasicPattern(this ulong bitPattern, ulong out basicPattern, ulong out subPattern)
```

```csharp
public void SplitBySmallestBasicPattern(this ulong bitPattern, ulong out basicPattern, ulong out subPattern)
```

```csharp
public ulong StringToPattern(this string binaryString, char oneChar)
```
Converts the given string into a bit pattern by putting a 1ul at the positions corresponding to where the oneChar character is found in the string. The MSB in the pattern is the first character of the string while the LSB is the last character.

```csharp
public ulong StringToUnsignedLongPattern(this string binaryString)
```
Converts the given string into a bit pattern by putting a 1ul at the positions corresponding to where the '1ul' character is found in the string. The MSB in the pattern is the first character.

```csharp
public bool TryGetMaxValue(this IEnumerable<ulong> valuesList, ulong out maxValue)
```

```csharp
public bool TryGetMinValue(this IEnumerable<ulong> valuesList, ulong out minValue)
```

```csharp
public int TryGetNthSetBitPosition(this ulong bits, int index)
```
Gets the position of the k-th set bit (1) in the bit pattern, scanning from LSB (bit 0) to MSB (bit 63).

```csharp
public static IEnumerable<ulong> ZerosPermutations(int patternSize, int zerosCount)
```
Constructs all distinct patterns of fixed size containing a given number of zeros

## `TextComposerLib.Structures.Combinations`

### BinaryCombinationsUtilsUInt64

```csharp
public class BinaryCombinationsUtilsUInt64
```

General utilities for computing Combinations of the form C(n, 2)

**Methods** (extension methods)

```csharp
public static ulong CombinadicPatternToIndex(ulong pattern)
```
Converts a two-bit combinadic pattern back into its combinadic index (the inverse of `IndexToCombinadicPattern(UInt64)` ).

```csharp
public static ulong CombinadicToIndex(Pair<ulong> combinadic)
```

```csharp
public static ulong CombinadicToIndex(int i1, int i2)
```
Converts two indices into their C(n, 2) combinadic index.

```csharp
public static ulong CombinadicToIndex(ulong n1, ulong n2)
```
Converts two indices into their C(n, 2) combinadic index.

```csharp
public static Pair<ulong> IndexToCombinadic(ulong index)
```
Converts a C(n, 2) combinadic index into the pair (n1, n2), n1 < n2, such that index = n1 + n2*(n2-1)/2.

```csharp
public static ulong IndexToCombinadicPattern(ulong index)
```
Converts a C(n, 2) combinadic index into a 64-bit pattern with exactly two set bits, at positions n1 and n2.

### Combination

```csharp
public class Combination
```

https://www.developertyrone.com/blog/generating-the-mth-lexicographical-element-of-a-mathematical-combination/

**Constructors**

```csharp
public Combination(long n, long k)
```
Initializes the lexicographically first k-combination of n items, i.e. {0, 1, ..., k-1}.

```csharp
public Combination(long n, long k, long[] a)
```
Initializes a k-combination directly from the given elements.

**Properties**

| Signature | Description |
| --- | --- |
| `public long Count { get; }` | Gets the number of elements in this combination (the subset size k). |
| `public long Item { get; }` |  |

**Methods**

```csharp
public static long Choose(long n, long k)
```
Computes the binomial coefficient C(n, k).

```csharp
public bool IsValid()
```
Determines whether the stored elements are within range, distinct, and lexicographically ordered.

```csharp
public Combination Successor()
```
Returns the lexicographic successor of this combination, or null when this is the last combination. A combination with k = 0 has no successor.

```csharp
public string ToString()
```
Returns a string of the form `{ 0 1 2 }` .

### CombinationsUtilsUInt64

```csharp
public class CombinationsUtilsUInt64
```

Utilities for combinadic encoding and decoding over 64-bit integers, backed by a cached `PascalTriangleUInt64` for binomial-coefficient lookups.

**Properties**

| Signature | Description |
| --- | --- |
| `public static int MaxSetSize { get; }` | The maximum set size supported by the cached Pascal triangle (64). |

**Methods** (extension methods)

```csharp
public ulong CombinadicPatternToIndex(this ulong combinadicPattern)
```
Encodes a combinadic bit pattern back into its combinadic index (the inverse of `IndexToCombinadicPattern(UInt64, Int32)` ).

```csharp
public void CombinadicPatternToIndex(this ulong combinadicPattern, int out onesCount, ulong out index)
```

```csharp
public ulong ComputeBinomialCoefficient(this int setSize, int subsetSize)
```
Compute the binomial coefficient C(n, k) where n is the set size and k is the subset size https://www.developertyrone.com/blog/generating-the-mth-lexicographical-element-of-a-mathematical-combination/

```csharp
public static ulong ComputeTake2BinomialCoefficient(int setSize)
```
Compute the binomial coefficient C(n, 2) where n is the set size using the simple relation: C(n, 2) = n * (n - 1) / 2

```csharp
public ulong GetBinomialCoefficient(this uint setSize, uint subsetSize)
```
Computes the binomial coefficient C(setSize, subsetSize), using the cached Pascal triangle when setSize <= 64.

```csharp
public ulong GetBinomialCoefficient(this int setSize, int subsetSize)
```
Computes the binomial coefficient C(setSize, subsetSize), using the cached Pascal triangle when setSize <= 64.

```csharp
public IReadOnlyList<ulong> GetBinomialCoefficients(this int setSize)
```
Returns the full row of binomial coefficients C(setSize, k) for k = 0..setSize, exploiting the symmetry of Pascal's triangle.

```csharp
public ulong GetMaxBinomialCoefficient(this int setSize)
```
Returns the largest binomial coefficient in row setSize of Pascal's triangle (the middle entry).

```csharp
public static int GetMaximalRowIndex(ulong value, int columnIndex)
```
Returns the largest row index n with C(n, columnIndex) <= value.

```csharp
public IEnumerable<int> IndexToCombinadic(this ulong index, int digitsCount)
```
Decodes a combinadic index into its digits, yielded in decreasing order of significance.

```csharp
public ulong IndexToCombinadicPattern(this ulong index, int digitsCount)
```
Decodes a combinadic index into a 64-bit bit pattern with exactly digitsCount set bits.

### CombinatorialUtils

```csharp
public class CombinatorialUtils
```

General combinatorial enumeration helpers: permutations and combinations (with or without repetition) of items of an arbitrary list.

**Methods** (extension methods)

```csharp
public IEnumerable<T[]> GetCombinationsDistinct<T>(this IReadOnlyList<T> items, int setSize)
```

```csharp
public IEnumerable<IEnumerable<T>> GetCombinationsRepeated<T>(this IReadOnlyList<T> list, int length)
```

```csharp
public IEnumerable<IEnumerable<T>> GetPermutationsDistinct<T>(this IReadOnlyList<T> list, int length)
```

```csharp
public IEnumerable<IEnumerable<T>> GetPermutationsRepeated<T>(this IReadOnlyList<T> list, int length)
```

### FactoredRationalInt64

```csharp
public class FactoredRationalInt64 : IReadOnlyDictionary<ulong, int>, IReadOnlyCollection<KeyValuePair<ulong, int>>, IEnumerable<KeyValuePair<ulong, int>>, IEnumerable
```

This class represents a rational number stored internally using a product of powers of primes. This is useful for automatically simplifying expressions involving products of factorials, permutations, and combinations.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of distinct prime factors. |
| `public int Item { get; }` |  |
| `public IEnumerable<ulong> Keys { get; }` | The prime factors, in increasing order. |
| `public long Sign { get; }` | -1 when the value is negative; +1 otherwise. |
| `public IEnumerable<int> Values { get; }` | The powers of the prime factors, matching the order of `Keys` . |

**Methods**

```csharp
public FactoredRationalInt64 Clear()
```
Resets this rational to +1 (clears all prime factors and the negative sign).

```csharp
public bool ContainsKey(ulong key)
```
Determines whether the given prime factor is present.

```csharp
public static FactoredRationalInt64 Create()
```
Creates a new instance representing the value +1.

```csharp
public FactoredRationalInt64 DivideCombination(int n, int k)
```
Divides this rational by the binomial coefficient C(n, k).

```csharp
public FactoredRationalInt64 DivideCombination(uint n, uint k)
```
Divides this rational by the binomial coefficient C(n, k).

```csharp
public FactoredRationalInt64 DivideCombination(long n, long k)
```
Divides this rational by the binomial coefficient C(n, k).

```csharp
public FactoredRationalInt64 DivideCombination(ulong n, ulong k)
```
Divides this rational by the binomial coefficient C(n, k).

```csharp
public FactoredRationalInt64 DivideFactorial(int n)
```
Divides this rational by n! (n factorial).

```csharp
public FactoredRationalInt64 DivideFactorial(uint n)
```
Divides this rational by n! (n factorial).

```csharp
public FactoredRationalInt64 DivideFactorial(long n)
```
Divides this rational by n! (n factorial).

```csharp
public FactoredRationalInt64 DivideFactorial(ulong n)
```
Divides this rational by n! (n factorial).

```csharp
public FactoredRationalInt64 DividePermutation(int n, int k)
```
Divides this rational by the permutation count P(n, k) = n!/(n-k)!.

```csharp
public FactoredRationalInt64 DividePermutation(uint n, uint k)
```
Divides this rational by the permutation count P(n, k) = n!/(n-k)!.

```csharp
public FactoredRationalInt64 DividePermutation(long n, long k)
```
Divides this rational by the permutation count P(n, k) = n!/(n-k)!.

```csharp
public FactoredRationalInt64 DividePermutation(ulong n, ulong k)
```
Divides this rational by the permutation count P(n, k) = n!/(n-k)!.

```csharp
public FactoredRationalInt64 DividePower(int n, int power)
```
Divides this rational by n raised to the given power.

```csharp
public FactoredRationalInt64 DividePower(uint n, int power)
```
Divides this rational by n raised to the given power.

```csharp
public FactoredRationalInt64 DividePower(long n, int power)
```
Divides this rational by n raised to the given power.

```csharp
public FactoredRationalInt64 DividePower(ulong n, int power)
```
Divides this rational by n raised to the given power.

```csharp
public FactoredRationalInt64 DivideValue(int n)
```
Divides this rational by the given int value.

```csharp
public FactoredRationalInt64 DivideValue(uint n)
```
Divides this rational by the given uint value.

```csharp
public FactoredRationalInt64 DivideValue(long n)
```
Divides this rational by the given long value.

```csharp
public FactoredRationalInt64 DivideValue(ulong n)
```
Divides this rational by the given ulong value.

```csharp
public FactoredRationalInt64 DivideValues(IEnumerable<int> nValues)
```

```csharp
public FactoredRationalInt64 DivideValues(IEnumerable<uint> nValues)
```

```csharp
public FactoredRationalInt64 DivideValues(IEnumerable<long> nValues)
```

```csharp
public FactoredRationalInt64 DivideValues(IEnumerable<ulong> nValues)
```

```csharp
public FactoredRationalInt64 DivideValues(int[] nValues)
```
Divides this rational by all given int values.

```csharp
public FactoredRationalInt64 DivideValues(uint[] nValues)
```
Divides this rational by all given uint values.

```csharp
public FactoredRationalInt64 DivideValues(long[] nValues)
```
Divides this rational by all given long values.

```csharp
public FactoredRationalInt64 DivideValues(ulong[] nValues)
```
Divides this rational by all given ulong values.

```csharp
public FactoredRationalInt64 GetCopy()
```
Returns an independent copy of this rational number.

```csharp
public IEnumerator<KeyValuePair<ulong, int>> GetEnumerator()
```
Enumerates the prime-factor/power pairs in increasing order of the primes.

```csharp
public bool Remove(ulong primeFactor)
```
Removes the given prime factor.

```csharp
public FactoredRationalInt64 SetNegative()
```
Toggles the negative sign.

```csharp
public FactoredRationalInt64 SetNegativeSign(bool isNegative)
```
Sets or clears the negative sign.

```csharp
public FactoredRationalInt64 SetValue(long n)
```
Resets this rational to the given integer value.

```csharp
public FactoredRationalInt64 TimesCombination(int n, int k)
```
Multiplies this rational by the binomial coefficient C(n, k).

```csharp
public FactoredRationalInt64 TimesCombination(uint n, uint k)
```
Multiplies this rational by the binomial coefficient C(n, k).

```csharp
public FactoredRationalInt64 TimesCombination(long n, long k)
```
Multiplies this rational by the binomial coefficient C(n, k).

```csharp
public FactoredRationalInt64 TimesCombination(ulong n, ulong k)
```
Multiplies this rational by the binomial coefficient C(n, k).

```csharp
public FactoredRationalInt64 TimesFactorial(int n)
```
Multiplies this rational by n! (n factorial).

```csharp
public FactoredRationalInt64 TimesFactorial(uint n)
```
Multiplies this rational by n! (n factorial).

```csharp
public FactoredRationalInt64 TimesFactorial(long n)
```
Multiplies this rational by n! (n factorial).

```csharp
public FactoredRationalInt64 TimesFactorial(ulong n)
```
Multiplies this rational by n! (n factorial).

```csharp
public FactoredRationalInt64 TimesPermutation(int n, int k)
```
Multiplies this rational by the permutation count P(n, k) = n!/(n-k)!.

```csharp
public FactoredRationalInt64 TimesPermutation(uint n, uint k)
```
Multiplies this rational by the permutation count P(n, k) = n!/(n-k)!.

```csharp
public FactoredRationalInt64 TimesPermutation(long n, long k)
```
Multiplies this rational by the permutation count P(n, k) = n!/(n-k)!.

```csharp
public FactoredRationalInt64 TimesPermutation(ulong n, ulong k)
```
Multiplies this rational by the permutation count P(n, k) = n!/(n-k)!.

```csharp
public FactoredRationalInt64 TimesPower(int n, int power)
```
Multiplies this rational by n raised to the given power.

```csharp
public FactoredRationalInt64 TimesPower(uint n, int power)
```
Multiplies this rational by n raised to the given power.

```csharp
public FactoredRationalInt64 TimesPower(long n, int power)
```
Multiplies this rational by n raised to the given power.

```csharp
public FactoredRationalInt64 TimesPower(ulong n, int power)
```
Multiplies this rational by n raised to the given power.

```csharp
public FactoredRationalInt64 TimesValue(int n)
```
Multiplies this rational by the given int value.

```csharp
public FactoredRationalInt64 TimesValue(uint n)
```
Multiplies this rational by the given uint value.

```csharp
public FactoredRationalInt64 TimesValue(long n)
```
Multiplies this rational by the given long value.

```csharp
public FactoredRationalInt64 TimesValue(ulong n)
```
Multiplies this rational by the given ulong value.

```csharp
public FactoredRationalInt64 TimesValues(IEnumerable<int> nValues)
```

```csharp
public FactoredRationalInt64 TimesValues(IEnumerable<uint> nValues)
```

```csharp
public FactoredRationalInt64 TimesValues(IEnumerable<long> nValues)
```

```csharp
public FactoredRationalInt64 TimesValues(IEnumerable<ulong> nValues)
```

```csharp
public FactoredRationalInt64 TimesValues(int[] nValues)
```
Multiplies this rational by all given int values.

```csharp
public FactoredRationalInt64 TimesValues(uint[] nValues)
```
Multiplies this rational by all given uint values.

```csharp
public FactoredRationalInt64 TimesValues(long[] nValues)
```
Multiplies this rational by all given long values.

```csharp
public FactoredRationalInt64 TimesValues(ulong[] nValues)
```
Multiplies this rational by all given ulong values.

```csharp
public EDecimal ToEDecimal()
```
Converts this rational to an arbitrary-precision decimal.

```csharp
public EFloat ToEFloat()
```
Converts this rational to an arbitrary-precision float.

```csharp
public EInteger ToEInteger()
```
Converts this rational to an arbitrary-precision integer.

```csharp
public float ToFloat32()
```
Converts this rational to a single-precision floating-point value (possibly inexact).

```csharp
public double ToFloat64()
```
Converts this rational to a double-precision floating-point value (possibly inexact).

```csharp
public int ToInt32()
```
Converts this rational to a 32-bit signed integer.

```csharp
public long ToInt64()
```
Converts this rational to a 64-bit signed integer.

```csharp
public uint ToUInt32()
```
Converts this rational to a 32-bit unsigned integer.

```csharp
public ulong ToUInt64()
```
Converts this rational to a 64-bit unsigned integer.

```csharp
public bool TryGetValue(ulong key, int out value)
```

```csharp
public Tuple<bool, EDecimal> TryToEDecimal()
```
Attempts to convert this rational to an arbitrary-precision decimal.

```csharp
public Tuple<bool, EFloat> TryToEFloat()
```
Attempts to convert this rational to an arbitrary-precision float.

```csharp
public Tuple<bool, EInteger> TryToEInteger()
```
Attempts to convert this rational to an arbitrary-precision integer.

```csharp
public Tuple<bool, float> TryToFloat32()
```
Attempts to convert this rational to a single-precision floating-point value.

```csharp
public Tuple<bool, double> TryToFloat64()
```
Attempts to convert this rational to a double-precision floating-point value.

```csharp
public Tuple<bool, int> TryToInt32()
```
Attempts to convert this rational to a 32-bit signed integer.

```csharp
public Tuple<bool, long> TryToInt64()
```
Attempts to convert this rational to a 64-bit signed integer.

```csharp
public Tuple<bool, uint> TryToUInt32()
```
Attempts to convert this rational to a 32-bit unsigned integer.

```csharp
public Tuple<bool, ulong> TryToUInt64()
```
Attempts to convert this rational to a 64-bit unsigned integer.

### PascalTriangleUInt16

```csharp
public class PascalTriangleUInt16
```

A cached Pascal triangle of binomial coefficients stored as ushort values, supporting rows 0 through 18.

**Constructors**

```csharp
public PascalTriangleUInt16(int maxRowIndex)
```
Initializes the triangle rows 0 through maxRowIndex. A maxRowIndex of 0 produces a triangle containing only the row {1}.

**Properties**

| Signature | Description |
| --- | --- |
| `public ushort Item { get; }` |  |
| `public int RowsCount { get; }` | The number of computed rows (maxRowIndex + 1). |

**Methods**

```csharp
public string ToString()
```
Formats the triangle as nested brace-enclosed rows.

### PascalTriangleUInt32

```csharp
public class PascalTriangleUInt32
```

A cached Pascal triangle of binomial coefficients stored as uint values, supporting rows 0 through 34.

**Constructors**

```csharp
public PascalTriangleUInt32(int maxRowIndex)
```
Initializes the triangle rows 0 through maxRowIndex. A maxRowIndex of 0 produces a triangle containing only the row {1}.

**Properties**

| Signature | Description |
| --- | --- |
| `public uint Item { get; }` |  |
| `public int RowsCount { get; }` | The number of computed rows (maxRowIndex + 1). |

**Methods**

```csharp
public string ToString()
```
Formats the triangle as nested brace-enclosed rows.

### PascalTriangleUInt64

```csharp
public class PascalTriangleUInt64
```

A cached Pascal triangle of binomial coefficients stored as ulong values, supporting rows 0 through 67.

**Constructors**

```csharp
public PascalTriangleUInt64()
```
Initializes the triangle with the maximal number of rows (0 through 67).

```csharp
public PascalTriangleUInt64(int maxRowIndex)
```
Initializes the triangle rows 0 through maxRowIndex. A maxRowIndex of 0 produces a triangle containing only the row {1}.

**Properties**

| Signature | Description |
| --- | --- |
| `public ulong Item { get; }` |  |
| `public int RowsCount { get; }` | The number of computed rows (maxRowIndex + 1). |

**Methods**

```csharp
public IReadOnlyList<ulong> GetRow(int r)
```
Gets the stored (symmetry-truncated) row r, containing C(r, 0) through C(r, r/2).

```csharp
public string ToString()
```
Formats the triangle as nested brace-enclosed rows.

### UInt64Combination

```csharp
public class UInt64Combination
```

Represents a single k-combination of a set of at most 64 elements and supports iterating the lexicographic sequence of all combinations via `Successor` .

**Constructors**

```csharp
public UInt64Combination(int setSize, int subsetSize)
```
Initializes the lexicographically first subsetSize-combination of setSize items, i.e. {0, 1, ..., subsetSize-1}.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | Gets the number of elements in this combination (the subset size). |
| `public int Item { get; }` |  |
| `public static int MaxSetSize { get; }` | The maximum supported set size (64). |
| `public int SetSize { get; }` | The total number of items n in the underlying set. |
| `public int SubsetSize { get; }` | The number of selected items k. |

**Methods**

```csharp
public ulong GetBinomialCoefficient(int subsetSize)
```
Computes the binomial coefficient C(SetSize, subsetSize).

```csharp
public UInt64Combination Successor()
```
Returns the lexicographic successor of this combination, or null when this is the last combination. A combination with subset size 0 has no successor.

## `TextComposerLib.Structures.Extensions`

### ArrayExtensions

```csharp
public class ArrayExtensions
```

Extension methods for 1D, 2D and 3D arrays: validation, copying, read-only views, item mapping and enumeration.

**Methods** (extension methods)

```csharp
public double[,] Add(this double[,] array1, double[,] array2)
```

```csharp
public T[] ArrayReverse<T>(this IReadOnlyList<T> array)
```

```csharp
public IEnumerable<T[]> ColumnsToArrays1D<T>(this T[,] arrayIn)
```

```csharp
public T[] ColumnToArray1D<T>(this T[,] arrayIn, int columnIndex)
```

```csharp
public T[] Concat<T>(this T[] source1, IEnumerable<T> source2)
```

```csharp
public T[] CopyOf<T>(this T[] source, int newLength)
```

```csharp
public T[] CopyOfRange<T>(this T[] source, int from, int to)
```

```csharp
public void Fill<T>(this T[] source, int i0, int i1, T v)
```

```csharp
public T[,] GetArrayCopy<T>(this T[,] array)
```

```csharp
public IEnumerable<T> GetColumnItems<T>(this T[,] array, int columnIndex)
```

```csharp
public IEnumerable<T1> GetColumnItems<T, T1>(this T[,] array, Func<T, T1> mappingFunc, int columnIndex)
```

```csharp
public IEnumerable<Tuple<int, T>> GetIndexItemTuples<T>(this T[] array)
```

```csharp
public IEnumerable<Tuple<int, int, T>> GetIndexItemTuples<T>(this T[,] array)
```

```csharp
public IEnumerable<Tuple<int, int, int, T>> GetIndexItemTuples<T>(this T[,,] array)
```

```csharp
public IEnumerable<Tuple<int, T1>> GetIndexItemTuples<T, T1>(this T[] array, Func<T, T1> mappingFunc)
```

```csharp
public IEnumerable<Tuple<int, T>> GetIndexItemTuples<T>(this T[] array, Func<T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, T>> GetIndexItemTuples<T>(this T[] array, Func<int, T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, int, T1>> GetIndexItemTuples<T, T1>(this T[,] array, Func<T, T1> mappingFunc)
```

```csharp
public IEnumerable<Tuple<int, int, T>> GetIndexItemTuples<T>(this T[,] array, Func<T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, int, T>> GetIndexItemTuples<T>(this T[,] array, Func<int, int, T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, int, int, T1>> GetIndexItemTuples<T, T1>(this T[,,] array, Func<T, T1> mappingFunc)
```

```csharp
public IEnumerable<Tuple<int, int, int, T>> GetIndexItemTuples<T>(this T[,,] array, Func<T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, int, int, T>> GetIndexItemTuples<T>(this T[,,] array, Func<int, int, int, T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, T1>> GetIndexItemTuples<T, T1>(this T[] array, Func<T, T1> mappingFunc, Func<T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, T1>> GetIndexItemTuples<T, T1>(this T[] array, Func<T, T1> mappingFunc, Func<int, T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, int, T1>> GetIndexItemTuples<T, T1>(this T[,] array, Func<T, T1> mappingFunc, Func<T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, int, T1>> GetIndexItemTuples<T, T1>(this T[,] array, Func<T, T1> mappingFunc, Func<int, int, T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, int, int, T1>> GetIndexItemTuples<T, T1>(this T[,,] array, Func<T, T1> mappingFunc, Func<T, bool> selectionFunc)
```

```csharp
public IEnumerable<Tuple<int, int, int, T1>> GetIndexItemTuples<T, T1>(this T[,,] array, Func<T, T1> mappingFunc, Func<int, int, int, T, bool> selectionFunc)
```

```csharp
public IEnumerable<T> GetItems<T>(this T[,] array, bool columnMajorOrder = true)
```

```csharp
public IEnumerable<T1> GetItems<T, T1>(this T[,] array, Func<T, T1> mappingFunc, bool columnMajorOrder = true)
```

```csharp
public IEnumerable<T> GetRowItems<T>(this T[,] array, int rowIndex)
```

```csharp
public IEnumerable<T1> GetRowItems<T, T1>(this T[,] array, Func<T, T1> mappingFunc, int rowIndex)
```

```csharp
public T[] GetShallowCopy<T>(this T[] arrayIn)
```

```csharp
public T[] GetShallowCopy<T>(this T[] arrayIn, IReadOnlyList<int> indicesList)
```

```csharp
public T[] GetShallowCopy<T>(this T[] arrayIn, int i1, int i2)
```

```csharp
public T[,] GetShallowCopy<T>(this T[,] arrayIn, IReadOnlyList<int> rowIndicesList, IReadOnlyList<int> colIndicesList)
```

```csharp
public T[,] GetShallowCopy<T>(this T[,] arrayIn, int i1, int i2, int j1, int j2)
```

```csharp
public T[,,] GetShallowCopy<T>(this T[,,] arrayIn, int i1, int i2, int j1, int j2, int k1, int k2)
```

```csharp
public T[,] GetSubArray<T>(this T[,] array, int row1, int col1, int rowCount, int colCount)
```

```csharp
public bool IsSquare<T>(this T[,] itemArray)
```

```csharp
public TOut[] MapItems<TIn, TOut>(this IReadOnlyList<TIn> array1, Func<TIn, TOut> itemMapping)
```

```csharp
public TOut[] MapItems<TIn, TOut>(this IReadOnlyList<TIn> array1, Func<int, TIn, TOut> itemMapping)
```

```csharp
public TOut[] MapItems<TIn, TOut>(this TIn[] arrayIn, Func<TIn, TOut> mapFunc)
```

```csharp
public TOut[,] MapItems<TIn, TOut>(this TIn[,] arrayIn, Func<TIn, TOut> mapFunc)
```

```csharp
public TOut[,,] MapItems<TIn, TOut>(this TIn[,,] arrayIn, Func<TIn, TOut> mapFunc)
```

```csharp
public TOut[,] MapItems<TIn, TOut>(this TIn[,] array1, Func<int, int, TIn, TOut> itemMapping)
```

```csharp
public T[,] MapItems<T>(this T[,] array1, T item2, Func<T, T, T> itemMapping)
```

```csharp
public T[,] MapItems<T>(this T item1, T[,] array2, Func<T, T, T> itemMapping)
```

```csharp
public T[,] MapItems<T>(this T[,] array1, T[,] array2, Func<T, T, T> itemMapping)
```

```csharp
public T[] MapItems<T>(this IReadOnlyList<T> array1, IReadOnlyList<T> array2, T initItem, Func<T, T, T> itemMapping)
```

```csharp
public T[,] MapItems<T>(this T[,] array, Func<T, T> itemMapping, T initItem, Func<T, bool> itemFilter)
```

```csharp
public T[,] MapItems<T>(this T[,] array1, T[,] array2, T initItem, Func<T, T, T, T> accumulatorFunc)
```

```csharp
public T[,] MapItems<T>(this T[,] array1, T[,] array2, T initItem, Func<T, T, T> itemMapping)
```

```csharp
public TOut[] MapItems<TIn1, TIn2, TOut>(this IReadOnlyList<TIn1> array1, IReadOnlyList<TIn2> array2, Func<TIn1> initFunc1, Func<TIn2> initFunc2, Func<TIn1, TIn2, TOut> itemMapping)
```

```csharp
public TOut[,] MapItems<TIn1, TIn2, TOut>(this TIn1[,] array1, TIn2[,] array2, Func<TIn1> initFunc1, Func<TIn2> initFunc2, Func<TIn1, TIn2, TOut> itemMapping)
```

```csharp
public TOut[,] MapItems<TIn1, TIn2, TOut>(this TIn1[,] array1, TIn2[,] array2, Func<TIn1> initFunc1, Func<TIn2> initFunc2, Func<TOut> accumulatorInitFunc, Func<TOut, TIn1, TIn2, TOut> accumulatorFunc)
```

```csharp
public IEnumerable<T[]> RowsToArrays1D<T>(this T[,] arrayIn)
```

```csharp
public T[] RowToArray1D<T>(this T[,] arrayIn, int rowIndex)
```

```csharp
public void SetItems<T>(this T[] array, Func<T, T> mapFunc)
```

```csharp
public void SetItems<T>(this T[,] array, Func<T, T> mapFunc)
```

```csharp
public void SetItems<T>(this T[,,] array, Func<T, T> mapFunc)
```

```csharp
public Pair<int> Size<T>(this T[,] itemArray)
```

```csharp
public double[,] Subtract(this double[,] array1, double[,] array2)
```

```csharp
public T[] ToArray1D<T>(this T[,] array, bool columnMajorOrder = true)
```

```csharp
public List<T> ToList<T>(this T[,] array, bool columnMajorOrder = true)
```

```csharp
public T[,] Transpose<T>(this T[,] array)
```

```csharp
public void ValidateLength<T>(this T[] itemArray, int size)
```

```csharp
public void ValidateLength<T>(this T[] itemArray, int minSize, int maxSize)
```

```csharp
public void ValidateMaxLength<T>(this T[] itemArray, int size)
```

```csharp
public void ValidateMinLength<T>(this T[] itemArray, int size)
```

```csharp
public Array2DAsReadOnlyList<T> ViewColumn<T>(this T[,] array, int colIndex)
```

```csharp
public IEnumerable<Array2DAsReadOnlyList<double>> ViewColumns(this double[,] array)
```

```csharp
public Array2DAsReadOnlyList<T> ViewDiagonal<T>(this T[,] array)
```

```csharp
public Array2DAsReadOnlyList<T> ViewFullColumnMajor<T>(this T[,] array)
```

```csharp
public Array2DAsReadOnlyList<T> ViewFullRowMajor<T>(this T[,] array)
```

```csharp
public Array2DAsReadOnlyList<T> ViewItems<T>(this T[,] array, ValueTuple<int, int>[] indexPairs)
```

```csharp
public Array2DAsReadOnlyList<T> ViewItems<T>(this T[,] array, IReadOnlyList<IPair<int>> indexPairList)
```

```csharp
public Array2DAsReadOnlyList<T> ViewItems<T>(this T[,] array, int count, Func<int, Pair<int>> indexToIndexPairMap)
```

```csharp
public Array2DAsReadOnlyList<T> ViewRow<T>(this T[,] array, int rowIndex)
```

```csharp
public Array2DAsReadOnlyList<TIn, TOut> ViewRow<TIn, TOut>(this TIn[,] array, Func<TIn, TOut> itemMap, int rowIndex)
```

```csharp
public IEnumerable<Array2DAsReadOnlyList<T>> ViewRows<T>(this T[,] array)
```

```csharp
public Array2DAsReadOnlyList<T> ViewSubDiagonal<T>(this T[,] array, int offset)
```

### CollectionExtensions

```csharp
public class CollectionExtensions
```

Extension methods for collections and dictionaries.

**Methods** (extension methods)

```csharp
public T AddOrUpdate<TKey, T>(this IDictionary<TKey, T> target, TKey key, T value, T updateValue)
```

```csharp
public T AddOrUpdate<TKey, T>(this IDictionary<TKey, T> target, TKey key, T value, Func<TKey, T, T> updateValueFactory)
```

```csharp
public T AddOrUpdate<TKey, T>(this IDictionary<TKey, T> target, TKey key, Func<TKey, T> newValueFactory, Func<TKey, T, T> updateValueFactory)
```

```csharp
public void AddRange<T>(this ICollection<T> target, IEnumerable<T> values)
```

```csharp
public void AddThese<T>(this ICollection<T> target, T a, T b, T[] more)
```

```csharp
public void AddTo<TKey, TValue>(this IDictionary<TKey, IList<TValue>> c, TKey key, TValue value)
```

```csharp
public void EnsureDefault<TKey, T>(this IDictionary<TKey, T> target, TKey key, T defaultValue)
```

```csharp
public void EnsureDefault<TKey, T>(this IDictionary<TKey, T> target, TKey key, Func<TKey, T> defaultValueFactory)
```

```csharp
public T GetOrAdd<TKey, T>(this IDictionary<TKey, T> target, TKey key, Func<TKey, T> valueFactory)
```

```csharp
public T GetOrAdd<TKey, T>(this IDictionary<TKey, T> target, TKey key, T value)
```

```csharp
public T GetOrDefault<TKey, T>(this IDictionary<TKey, T> target, TKey key)
```

```csharp
public T GetOrDefault<TKey, T>(this IDictionary<TKey, T> target, TKey key, T defaultValue)
```

```csharp
public T GetOrDefault<TKey, T>(this IDictionary<TKey, T> target, TKey key, Func<TKey, T> valueFactory)
```

```csharp
public bool IsSortedAscending<T>(this ICollection<T> sequence)
```

```csharp
public bool IsSortedDescending<T>(this ICollection<T> sequence)
```

```csharp
public void Register<T>(this ICollection<T> target, T value)
```

```csharp
public int Remove<T>(this ICollection<T> target, IEnumerable<T> values)
```

```csharp
public void SetOrRemove<TKey, T>(this IDictionary<TKey, T> target, TKey key, T value)
```

### DictionaryExtensions

```csharp
public class DictionaryExtensions
```

Extension methods for dictionaries and sequences of key-value pairs.

**Methods** (extension methods)

```csharp
public void AddOrSet<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
```

```csharp
public void AddOrSet<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key, TValue value)
```

```csharp
public KeyValuePair<TKey, TValue> First<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> pairsList, Func<TValue, TValue> valueMapping)
```

```csharp
public IEnumerable<Tuple<TKey, TValue1, TValue2>> FullOuterJoin<TKey, TValue1, TValue2>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2)
```

```csharp
public IEnumerable<KeyValuePair<TKey, TValue3>> FullOuterJoin<TKey, TValue1, TValue2, TValue3>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2, Func<TValue1, TValue2, TValue3> mappingFunc)
```

```csharp
public IEnumerable<Tuple<TKey, TValue1, TValue2>> FullOuterJoin<TKey, TValue1, TValue2>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2, TValue1 defaultValue1, TValue2 defaultValue2)
```

```csharp
public IEnumerable<KeyValuePair<TKey, TValue3>> FullOuterJoin<TKey, TValue1, TValue2, TValue3>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2, TValue1 defaultValue1, TValue2 defaultValue2, Func<TValue1, TValue2, TValue3> mappingFunc)
```

```csharp
public int GetMaxIndex<T>(this IReadOnlyDictionary<int, T> basisScalarDictionary)
```

```csharp
public int GetMinIndex(this IReadOnlyDictionary<int, double> basisScalarDictionary)
```

```csharp
public TValue GetValue<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dict, TKey key, TValue defaultValue = null)
```

```csharp
public IEnumerable<Tuple<TKey, TValue1, TValue2>> InnerJoin<TKey, TValue1, TValue2>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2)
```

```csharp
public IEnumerable<KeyValuePair<TKey, TValue3>> InnerJoin<TKey, TValue1, TValue2, TValue3>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2, Func<TValue1, TValue2, TValue3> mappingFunc)
```

```csharp
public IEnumerable<KeyValuePair<TKey, TValue1>> LeftAntiJoin<TKey, TValue1, TValue2>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2)
```

```csharp
public IEnumerable<Tuple<TKey, TValue1, TValue2>> LeftOuterJoin<TKey, TValue1, TValue2>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2)
```

```csharp
public IEnumerable<Tuple<TKey, TValue1, TValue2>> LeftOuterJoin<TKey, TValue1, TValue2>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2, TValue2 defaultValue2)
```

```csharp
public IEnumerable<KeyValuePair<TKey, TValue3>> LeftOuterJoin<TKey, TValue1, TValue2, TValue3>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2, TValue2 defaultValue2, Func<TValue1, TValue2, TValue3> mappingFunc)
```

```csharp
public void Remove<TKey, TValue>(this IDictionary<TKey, TValue> dict, IEnumerable<TKey> keysList)
```

```csharp
public IEnumerable<KeyValuePair<TKey, TValue2>> RightAntiJoin<TKey, TValue1, TValue2>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2)
```

```csharp
public IEnumerable<Tuple<TKey, TValue1, TValue2>> RightOuterJoin<TKey, TValue1, TValue2>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2)
```

```csharp
public IEnumerable<Tuple<TKey, TValue1, TValue2>> RightOuterJoin<TKey, TValue1, TValue2>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2, TValue1 defaultValue1)
```

```csharp
public IEnumerable<KeyValuePair<TKey, TValue3>> RightOuterJoin<TKey, TValue1, TValue2, TValue3>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2, Func<TValue1, TValue2, TValue3> mappingFunc)
```

```csharp
public IEnumerable<KeyValuePair<TKey, TValue3>> RightOuterJoin<TKey, TValue1, TValue2, TValue3>(this IReadOnlyDictionary<TKey, TValue1> dictionary1, IReadOnlyDictionary<TKey, TValue2> dictionary2, TValue1 defaultValue1, Func<TValue1, TValue2, TValue3> mappingFunc)
```

```csharp
public Dictionary<TKey, TValue2> ToDictionary<TKey, TValue1, TValue2>(this IEnumerable<KeyValuePair<TKey, TValue1>> pairsList, Func<TValue1, TValue2> mappingFunc)
```

```csharp
public Dictionary<TKey, TValue2> ToDictionary<TKey, TValue1, TValue2>(this IEnumerable<KeyValuePair<TKey, TValue1>> pairsList, Func<TKey, TValue1, TValue2> mappingFunc)
```

```csharp
public bool TryAdd<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key, TValue value)
```

```csharp
public void UpdateValues<TKey, TValue>(this IDictionary<TKey, TValue> dict, Func<TValue, TValue> mappingFunc)
```

### EFloatExtensions

```csharp
public class EFloatExtensions
```

Extension methods for `EFloat` values. Contains no active members; earlier implementations are kept as commented-out code for reference.

### IntegerExtensions

```csharp
public class IntegerExtensions
```

Extension methods for integer types: prime factorization, divisors, GCD/LCM, powers of two and integer powers.

**Methods** (extension methods)

```csharp
public int Abs(this int a)
```
Returns the absolute value of the integer.

```csharp
public int Gcd(this IEnumerable<int> intList)
```

```csharp
public int Gcd(this int a, int b)
```
Greatest Common Divisor https://en.wikipedia.org/wiki/Greatest_common_divisor https://stackoverflow.com/questions/18541832/c-sharp-find-the-greatest-common-divisor

```csharp
public IEnumerable<byte> GetFactors(this byte x, bool properOnly = false)
```
Computes the prime factorization of the value using Open.Numeric.Primes.

```csharp
public IEnumerable<short> GetFactors(this short x, bool properOnly = false)
```
Computes the prime factorization of the value using Open.Numeric.Primes.

```csharp
public IEnumerable<ushort> GetFactors(this ushort x, bool properOnly = false)
```
Computes the prime factorization of the value using Open.Numeric.Primes.

```csharp
public IEnumerable<int> GetFactors(this int x, bool properOnly = false)
```
Computes the prime factorization of the value using Open.Numeric.Primes.

```csharp
public IEnumerable<uint> GetFactors(this uint x, bool properOnly = false)
```
Computes the prime factorization of the value using Open.Numeric.Primes.

```csharp
public IEnumerable<ulong> GetFactors(this ulong x, bool properOnly = false)
```
Computes the prime factorization of the value using Open.Numeric.Primes.

```csharp
public IEnumerable<int> GetFactorsTrivial(this int x, bool properOnly = false)
```
Trivial trial by division factorization

```csharp
public long GetFirstFactorParallel(this long inputNum)
```
=================================================================== Copyright(C)2012 Alexander Bell =================================================================== parallel algorithm accepts Int64 Num and returns either first found not-trivial factor, or number 1. Note: not-trivial factor can be relatively small composite number, thus it requires subsequent factoring of itself, adding very small overhead, because its value is far less than SQRT(Num) This algorithm provides significant performance boost in comparison to serial implementation while prime factoring big prime numbers, like for e.g. 18-digit primes: 999999999999999989 999999999999999967 999999999999999877 999999999999999863 999999999999999829 or 17-digit primes: 99999999999999997 99999999999999977 99999999999999961 99999999999999943 99999999999999919

```csharp
public long IntegerPower(this int n, int exp)
```
Compute the integer power on an integer using exponentiation by squaring method https://en.wikipedia.org/wiki/Exponentiation_by_squaring

```csharp
public bool IsPowerOf2(this int n)
```
Determines whether the integer is a positive power of two.

```csharp
public bool IsPowerOf2(this long n)
```
Determines whether the integer is a positive power of two.

```csharp
public int Lcm(this IEnumerable<int> intList)
```

```csharp
public int Lcm(this int a, int b)
```
Least Common Multiple https://en.wikipedia.org/wiki/Least_common_multiple

```csharp
public ulong Power(this uint n, int exp)
```
Compute the integer power on an integer using exponentiation by squaring method https://en.wikipedia.org/wiki/Exponentiation_by_squaring

```csharp
public long Power(this long n, int exp)
```
Compute the integer power on an integer using exponentiation by squaring method https://en.wikipedia.org/wiki/Exponentiation_by_squaring

```csharp
public ulong Power(this ulong n, int exp)
```
Compute the integer power on an integer using exponentiation by squaring method https://en.wikipedia.org/wiki/Exponentiation_by_squaring

```csharp
public int Power2Ceiling(this int n)
```
Finds the smallest power of 2 that is >= n

```csharp
public long Power2Ceiling(this long n)
```
Finds the smallest power of 2 that is >= n

```csharp
public List<long> PrimeFactoringSerial(this long inputNum)
```
======================================================= Copyright(C)2012 Alexander Bell ======================================================= get list of prime factors of Int64 Num in serial mode

### KeyValuePairExtensions

```csharp
public class KeyValuePairExtensions
```

Extension methods for key-value pairs and their conversions.

**Methods** (extension methods)

```csharp
public Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> keyValuePairList)
```

```csharp
public Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(this IEnumerable<Tuple<TKey, TValue>> keyValuePairList)
```

```csharp
public KeyValuePair<TKey, TValue> ToKeyValuePair<TKey, TValue>(this Tuple<TKey, TValue> tuple)
```

```csharp
public IEnumerable<KeyValuePair<TKey, TValue>> ToKeyValuePairs<TKey, TValue>(this IEnumerable<Tuple<TKey, TValue>> tupleList)
```

```csharp
public Tuple<TKey, TValue> ToTuple<TKey, TValue>(this KeyValuePair<TKey, TValue> keyValuePair)
```

```csharp
public IEnumerable<Tuple<TKey, TValue>> ToTuples<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> keyValuePairList)
```

### ListExtensions

```csharp
public class ListExtensions
```

Extension methods for lists and sequences.

**Methods** (extension methods)

```csharp
public void AddDistinct(this IList<int> list, int item)
```

```csharp
public void AddIfNotNull<T>(this IList<T> list, T item)
```

```csharp
public T GetAndRemoveItemAt<T>(this IList<T> list, int index)
```

```csharp
public T GetFirstItem<T>(this IList<T> list)
```

```csharp
public IEnumerable<T> GetItems<T>(this IReadOnlyList<T> list, int index, int count)
```

```csharp
public IEnumerable<T> GetItemsBetween<T>(this IReadOnlyList<T> list, int index1, int index2)
```

```csharp
public T GetLastItem<T>(this IList<T> list)
```

```csharp
public bool RemoveBySwap<T>(this IList<T> list, T item)
```

```csharp
public IEnumerable<T> Sample<T>(this IReadOnlyList<T> sValues, int skipCount)
```

```csharp
public IEnumerable<T> Sample<T>(this IReadOnlyList<T> sValues, int startIndex, int skipCount)
```

```csharp
public T2[] SelectToArray<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
```

```csharp
public ImmutableArray<T2> SelectToImmutableArray<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
```

```csharp
public ImmutableList<T2> SelectToImmutableList<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
```

```csharp
public ImmutableSortedSet<T2> SelectToImmutableSortedSet<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
```

```csharp
public List<T2> SelectToList<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
```

```csharp
public IList<T> SetItemFirst<T>(this IList<T> list, int oldIndex)
```

```csharp
public IList<T> SetItemIndex<T>(this IList<T> list, int oldIndex, int newIndex)
```

```csharp
public IList<T> SetItemLast<T>(this IList<T> list, int oldIndex)
```

```csharp
public int SortWithSwapCount<T>(this IList<T> inputArray)
```

```csharp
public IReadOnlyList<T> SubList<T>(this IReadOnlyList<T> list, int index)
```

```csharp
public IReadOnlyList<T> SubList<T>(this IReadOnlyList<T> list, int index, int count)
```

```csharp
public IList<T> SwapItems<T>(this IList<T> list, int index1, int index2)
```

```csharp
public IEnumerable<Tuple<int, T>> ToIndexItemTuples<T>(this IEnumerable<T> itemsList)
```

### SequenceExtensions

```csharp
public class SequenceExtensions
```

Extension methods for sequences of values.

**Methods** (extension methods)

```csharp
public int BitwiseXor(this IEnumerable<int> sequence)
```

```csharp
public T FirstItem<T>(this IEnumerable<T> source)
```

```csharp
public T FirstItemOrDefault<T>(this IEnumerable<T> source, T defaultValue = null)
```

```csharp
public T2 FoldItems<T, T2>(this IEnumerable<T> sequence, T2 initialValue, Func<T2, T, T2> itemMapping)
```

```csharp
public ValueTuple<int, double> GetMaxValueIndex(this IEnumerable<double> valueList)
```

```csharp
public ValueTuple<int, double> GetMinValueIndex(this IEnumerable<double> valueList)
```

```csharp
public IEnumerable<T2> MapItems<T, T2>(this IEnumerable<T> sequence, Func<T, T2> itemMapping)
```

```csharp
public IEnumerable<T2> MapItems<T, T2>(this IEnumerable<T> sequence, Func<int, T, T2> itemMapping)
```

```csharp
public T ReduceItems<T>(this IEnumerable<T> sequence, Func<T, T, T> itemMapping)
```

```csharp
public IEnumerable<T2> ScanItems<T, T2>(this IEnumerable<T> sequence, T2 initialValue, Func<T2, T, T2> itemMapping)
```

```csharp
public T SecondItem<T>(this IEnumerable<T> source)
```

```csharp
public T SecondItemOrDefault<T>(this IEnumerable<T> source, T defaultValue = null)
```

```csharp
public KeyValuePair<int, T> SelectFirstIndexValueWhere<T>(this IEnumerable<T> sequence, Func<T, bool> valueFilter)
```

```csharp
public KeyValuePair<int, T> SelectFirstIndexValueWhere<T>(this IEnumerable<T> sequence, Func<int, T, bool> valueFilter)
```

```csharp
public int SelectFirstIndexWhere<T>(this IEnumerable<T> sequence, Func<T, bool> valueFilter)
```

```csharp
public int SelectFirstIndexWhere<T>(this IEnumerable<T> sequence, Func<int, T, bool> valueFilter)
```

```csharp
public IEnumerable<KeyValuePair<int, T>> SelectIndexValueWhere<T>(this IEnumerable<T> sequence, Func<T, bool> valueFilter)
```

```csharp
public IEnumerable<KeyValuePair<int, T>> SelectIndexValueWhere<T>(this IEnumerable<T> sequence, Func<int, T, bool> valueFilter)
```

```csharp
public IEnumerable<int> SelectIndexWhere<T>(this IEnumerable<T> sequence, Func<T, bool> valueFilter)
```

```csharp
public IEnumerable<int> SelectIndexWhere<T>(this IEnumerable<T> sequence, Func<int, T, bool> valueFilter)
```

```csharp
public IEnumerable<T> SortDistinct<T>(this IEnumerable<T> sequence)
```

```csharp
public SortedSet<T> ToSortedSet<T>(this IEnumerable<T> sequence)
```

### StackExtensions

```csharp
public class StackExtensions
```

Extension methods for stacks.

**Methods** (extension methods)

```csharp
public void Push<T>(this Stack<T> stack, IEnumerable<T> itemsList)
```

## `TextComposerLib.Structures.IndexSets`

### IndexSet

```csharp
public struct IndexSet : IReadOnlyList<int>, IReadOnlyCollection<int>, IEnumerable<int>, IEnumerable, IEquatable<IndexSet>, IComparable<IndexSet>
```

Represents an ordered set of distinct, non-negative integer indices that is used throughout the GeometricAlgebraFulcrumLib library to denote the basis blade `e_A = e_{a_0} ∧ e_{a_1} ∧ … ∧ e_{a_{k-1}}` in a geometric algebra. **Storage strategy.** The set is stored efficiently as either: <list type="bullet"> <item>A single 64-bit bitmask (`IsUInt64`) when every index is strictly less than 64. This is the fast path and is used by virtually every realistic geometric algebra computation in dimensions `n < 64`.</item> <item>An array of 64-bit blocks (`BlocksInternal`) when at least one index is ≥ 64, providing arbitrary-precision support.</item> </list> **Immutability.** The struct is a `readonly` value type. Every "mutating" operation returns a fresh `IndexSet` instance so the original is never modified. This is critical for correctness when the same index set is referenced from multiple computational threads. **Ordering.** All operations preserve the natural ascending order of indices, which is required for canonical blade representation. **Interfaces implemented.** <list type="bullet"> <item> `IReadOnlyList<T>` — enables LINQ-style iteration and indexed access over the sorted indices.</item> <item> `IEquatable<T>` — value-based equality via `Equals(IndexBitSet)`.</item> <item> `IComparable<T>` — lexicographic ordering of the underlying bit representation.</item> </list>

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of indices in the set, equal to the grade of the basis blade. **Note.** For an `n`-dimensional geometric algebra, the grade satisfies `0 ≤ k ≤ n`, and there are `C(n, k)` distinct blades of grade `k`. |
| `public static IndexSet EmptySet { get; }` | The canonical empty index set, also interpreted as the scalar identity blade `e_∅ = 1` in geometric algebra. Cached as a static singleton so that all empty sets share the same underlying storage reference, reducing GC pressure. |
| `public int FirstIndex { get; }` | The smallest index in the set. |
| `public Pair<int> FirstIndexPair { get; }` | Returns the first two indices of the set as a pair. If the set has fewer than two indices, the missing positions are filled with zeros. **Implementation.** Uses `TrailingZeroCount(UInt64)` to find set bits in `O(1)` on the UInt64 path. For block arrays, scans blocks left-to-right until two bits are found. |
| `public Triplet<int> FirstIndexTriplet { get; }` | Returns the first three indices of the set as a triplet. Missing positions are filled with zeros. Useful for fast extraction of `e_{a,b,c}` trivector signatures without enumerating the full set. |
| `public int Grade { get; }` | The grade of the basis blade (alias of `Count`). Provided for code clarity when the geometric-algebra meaning is intended. |
| `public Pair<int> IndexRange { get; }` | Convenience pair containing `FirstIndex` and `LastIndex` . Returns `(0, 0)` for the empty set (callers should check `IsEmptySet` first). |
| `public bool IsDenseSet { get; }` | `true` if the set is dense — i.e., contains every integer in `[FirstIndex, LastIndex]` . |
| `public bool IsEmptySet { get; }` | `true` if the set is empty (no indices). Equivalent to `Grade == 0` and to the scalar blade `1` . |
| `public bool IsGradeEven { get; }` | `true` if the grade is even. See `IsGradeOdd` . |
| `public bool IsGradeOdd { get; }` | `true` if the grade is odd. Determines the sign of grade involution: `^e_A = (-1)^\|A\| e_A`. |
| `public bool IsPairSet { get; }` | `true` if the set contains exactly two indices (grade 2). |
| `public bool IsSparseSet { get; }` | `true` if the set is sparse — i.e., the spread `(LastIndex - FirstIndex + 1)` exceeds `Count`, meaning at least one index in the range is missing. Useful for choosing between dense vs sparse iteration strategies. |
| `public bool IsTripletSet { get; }` | `true` if the set contains exactly three indices (grade 3). |
| `public bool IsUInt64Set { get; }` | `true` if the set is stored as a single `ulong` bitmask (i.e., every index < 64). This is the high-performance fast path. |
| `public bool IsUnitSet { get; }` | `true` if the set contains exactly one index (grade 1). |
| `public int Item { get; }` |  |
| `public int LastIndex { get; }` | The largest index in the set. |

**Methods**

```csharp
public IndexSet Add(IndexSet other)
```
Performs arbitrary-precision addition of this index set (interpreted as a binary number) with `other`. Useful for iterating through combinatorial spaces where the natural counter exceeds 64 bits.

```csharp
public bool All(Func<int, bool> predicate)
```

```csharp
public IntegerSign AntiCommutatorSign(IndexSet other)
```
Computes the anti-commutator sign for the product of two blades. **Definition.** The anti-commutator is `(e_A e_B + e_B e_A)/2`. Its sign relative to `e_{A∪B}` (assuming `A ∩ B = ∅`) is `(-1)^(|A|·|B|)`. Returns `Positive` if the blades commute; `Negative` if they anti-commute.

```csharp
public bool Any(Func<int, bool> predicate)
```

```csharp
public ReadOnlySpan<int> AsSpan()
```
Returns a `ReadOnlySpan<T>` over the indices. **Allocation note.** For UInt64 sets the span is over a stack-allocated buffer (no allocation). For block-array sets, an array is allocated and the span is over that array.

```csharp
public IndexSet ClearIndicesAbove(int index)
```
Returns a new index set with all indices strictly above `index` removed.

```csharp
public IndexSet ClearIndicesBelow(int index)
```
Returns a new index set with all indices strictly below `index` removed.

```csharp
public IndexSet ClearIndicesInRange(int start, int count)
```
Removes all indices in the range `[start, start + count - 1]` . Indices outside the range are preserved.

```csharp
public IntegerSign CliffordConjugateSign()
```
Returns the sign factor for Clifford conjugation `†e_A = ^(~e_A) = ~(^e_A)`. **Formula.** `†e_A = (-1)^(k(k+1)/2) · e_A`.

```csharp
public IntegerSign CommutatorSign(IndexSet other)
```
Computes the commutator sign `(e_A e_B − e_B e_A)/2`. **Definition.** The commutator vanishes (sign = 0) when `(-1)^(|A|·|B|) = +1`; otherwise it equals `±e_A e_B`.

```csharp
public int CompareTo(IndexSet other)
```
Lexicographic comparison of two index sets by their underlying bit representation. Blocks are compared from most-significant to least-significant. **Usage.** Sorting, ordered dictionaries, deterministic iteration.

```csharp
public IndexSet CompressByMask(IndexSet mask)
```
Compresses selected indices from this set into consecutive low positions, software-equivalent of the BMI2 `PEXT` instruction. **Operation.** For each set index in `mask` (in ascending order), the corresponding bit from this set is copied to position 0, 1, 2, … of the output.

```csharp
public bool Contains(int index)
```
Convenience alias of `SetContains(Int32)` for set-theoretic style.

```csharp
public int CopyByClearBitsTo<T>(IReadOnlyList<T> source, Span<T> destination)
```

```csharp
public int CopyByClearBitsTo<T>(ReadOnlySpan<T> source, Span<T> destination)
```

```csharp
public int CopyBySetBitsTo<T>(IReadOnlyList<T> source, Span<T> destination)
```

```csharp
public int CopyBySetBitsTo<T>(ReadOnlySpan<T> source, Span<T> destination)
```

```csharp
public int CountSetIndicesInRange(int start, int count)
```
Counts the number of set indices within the range `[start, start + count - 1]` .

```csharp
public static IndexSet Create(int[] indexArray)
```
Creates an index set from an array of indices. The array may contain duplicates and need not be sorted; the result is the distinct sorted set.

```csharp
public static IndexSet Create(Span<int> indexArray)
```

```csharp
public static IndexSet Create(ReadOnlySpan<int> indexArray)
```

```csharp
public static IndexSet Create(IReadOnlyList<int> indexArray, bool assumeOrderedDistinct)
```

```csharp
public static IndexSet Create(IEnumerable<int> indexArray, bool assumeOrderedDistinct)
```

```csharp
public static IndexSet CreateDense(int count)
```
Creates a dense index set `{0, 1, ..., count-1}` . Useful for representing the pseudoscalar of a `count` -dimensional space.

```csharp
public static IndexSet CreateDense(int firstIndex, int count)
```
Creates a dense index set `{firstIndex, firstIndex+1, ..., firstIndex+count-1}` .

```csharp
public static IndexSet CreateFromUInt128Pattern(UInt128 bitPattern)
```
Creates an index set from a 128-bit pattern. **Storage selection.** If the pattern fits in 64 bits, the set is stored as a single block; otherwise as a two-element block array.

```csharp
public static IndexSet CreateFromUInt32Pattern(uint bitPattern)
```
Creates an index set from a 32-bit bit pattern. Bit `i` being set means index `i` is in the set. A zero pattern yields `EmptySet` .

```csharp
public static IndexSet CreateFromUInt64Pattern(ulong bitPattern)
```
Creates an index set from a 64-bit bit pattern. A zero pattern yields `EmptySet` .

```csharp
public int DecodeCombinadicToInt32()
```
Decodes this index set to its combinadic integer representation (32-bit). The combinadic `(c_1, c_2, …, c_k)` of this set satisfies `N = Σ C(c_i, i)` for `i = 1…k`. This is the inverse of `EncodeUInt64AsCombinadic(Int32, Int32)`.

```csharp
public ulong DecodeCombinadicToUInt64()
```
Decodes this index set to its combinadic integer representation (64-bit). **Algorithm.** Walk the set bits left to right; for the `k`-th set bit at position `n`, add `C(n, k)` to the accumulator. **Complexity.** `O(Count)` with `O(1)` per-iteration using `TrailingZeroCount(UInt64)` on the UInt64 path.

```csharp
public IndexSet Decrement()
```
Decrements the index set by 1.

```csharp
public double Density(int universeLength)
```
Returns the density of this set within the finite universe `[0, universeLength)`, defined as `Count ∩ [0, universeLength) / universeLength`. Useful for diagnosing sparse vs dense representations.

```csharp
public IndexSet DepositByMask(IndexSet mask)
```
Deposits consecutive low indices from this set into the positions selected by `mask`, software-equivalent of BMI2 `PDEP`. Index 0 of this set is written to the first mask position, index 1 to the second, and so on.

```csharp
public ValueTuple<IntegerSign, IndexSet> EGp(IndexSet other)
```
Returns both the sign and the resulting blade of the Euclidean geometric product `e_A · e_B = sign · e_{A Δ B}`. **Fused.** Computes sign and XOR in a single pass via `CalculateExactSwaps(IndexSet, IndexSet, IndexSet)`.

```csharp
public IntegerSign EGpSign(IndexSet other)
```
Returns the sign factor `(±1)` of the Euclidean geometric product `e_A · e_B`. **Mathematical definition.** `e_A · e_B = (-1)^s · e_{A Δ B}`, where `s` is the number of adjacent swaps needed to sort the concatenated sequence `(A, B)`. **Implementation.** Delegates to `SetCountSwaps(IndexSet)` and tests the parity bit.

```csharp
public ValueTuple<IntegerSign, IndexSet> ELcp(IndexSet other)
```
Returns both the sign and the resulting blade of the left contraction.

```csharp
public IntegerSign ELcpSign(IndexSet other)
```
Returns the sign of the Euclidean left contraction `e_A ⌋ e_B`. **Definition.** `e_A ⌋ e_B = 0` if `A ⊄ B`; otherwise `e_A ⌋ e_B = e_A · e_B` (since `A ⊂ B` implies `A Δ B = B \ A`).

```csharp
public static IndexSet EncodeUInt64AsCombinadic(int intValue, int digitsCount)
```
Encodes a non-negative integer into a combinadic representation of `digitsCount` digits and returns the corresponding index set. **Combinadics.** The combinadic number system expresses an integer `N` as a strictly-increasing sequence `(c_1, c_2, …, c_k)` such that `N = Σ C(c_i, i)`. This gives a bijection between `[0, C(n,k)-1]` and the set of `k`-element subsets of `{0,…,n-1}`, which is precisely the set of grade-`k` blades in an `n`-dimensional space. Used to enumerate blades of a fixed grade in dense iteration order.

```csharp
public static IndexSet EncodeUInt64AsCombinadic(ulong intValue, int digitsCount)
```
64-bit overload of `EncodeUInt64AsCombinadic(Int32, Int32)` .

```csharp
public bool Equals(object obj)
```
Determines whether the specified `Object` is equal to this set. Returns `false` for null or non- `IndexSet` operands.

```csharp
public bool Equals(IndexSet other)
```
Value-based equality: two index sets are equal iff they contain exactly the same indices (which, given canonical storage, is equivalent to bit-identical storage).

```csharp
public ValueTuple<IntegerSign, IndexSet> ERcp(IndexSet other)
```
Returns both the sign and the resulting blade of the right contraction.

```csharp
public IntegerSign ERcpSign(IndexSet other)
```
Returns the sign of the Euclidean right contraction `e_A ⌊ e_B`. **Definition.** `e_A ⌊ e_B = 0` if `B ⊄ A`; otherwise `e_A ⌊ e_B = e_A · e_B`.

```csharp
public ValueTuple<IntegerSign, IndexSet> ESp(IndexSet other)
```
Returns both the sign and the (always-empty) resulting blade of the scalar product.

```csharp
public IntegerSign ESpSign(IndexSet other)
```
Returns the sign of the Euclidean scalar product `<e_A, e_B>_0`. **Definition.** The scalar product is `0` unless `A == B`; in that case it equals `(-1)^(k(k-1)/2)` where `k = |A|`.

```csharp
public IndexSet Except(IndexSet other)
```
Alias of `SetDifference(IndexSet)` .

```csharp
public IndexSet ExtractRange(int start, int count)
```
Extracts a sub-range of the set by shifting right by `start` positions and keeping only the lower `count` positions. Indices are re-indexed starting at 0, so the result may overlap with other parts of the original set under a different indexing scheme.

```csharp
public T[] FilterByClearBits<T>(IReadOnlyList<T> source)
```

```csharp
public T[] FilterBySetBits<T>(IReadOnlyList<T> source)
```

```csharp
public IndexSet FlipIndices()
```
Reverses the indices within the natural range `[0, LastIndex]`: each index `i` becomes `LastIndex - i`.

```csharp
public IndexSet FlipIndices(int setSize)
```
Reverses the indices within the range `[0, setSize - 1]`: each index `i` becomes `setSize - 1 - i`. `setSize` must be strictly greater than `LastIndex`.

```csharp
public void ForEach(Action<int> action)
```

```csharp
public static IndexSet FromBooleanSpan(ReadOnlySpan<bool> values)
```

```csharp
public static IndexSet FromBytes(ReadOnlySpan<byte> bytes)
```

```csharp
public static IndexSet FromGrayCode(IndexSet grayCode)
```
Converts a Gray code pattern back to standard binary. **Formula.** `bin = gray XOR (gray >> 1) XOR (gray >> 2) XOR …`.

```csharp
public static IndexSet FromIndices(IEnumerable<int> indices)
```

```csharp
public static IndexSet FromPredicate(int length, Func<int, bool> predicate)
```

```csharp
public ulong GetBladeSpaceSize(int spaceDimension)
```
Returns the binomial coefficient `C(spaceDimension, Count)`: the total number of grade-`Count` basis blades in an `spaceDimension`-dimensional geometric algebra.

```csharp
public int GetByteCount()
```
Gets the minimal number of bytes needed to serialize this index set. Equals `8 · blockCount` for block-array storage, or `ceil((LastIndex+1)/8)` for UInt64 storage.

```csharp
public IEnumerable<ValueTuple<int, int>> GetContiguousRanges()
```
Enumerates contiguous sequences of set indices as `(Start, Length)` pairs. For example, `{1, 2, 3, 7, 8}` yields `(1, 3)` and `(7, 2)`.

```csharp
public IEnumerator<int> GetEnumerator()
```
Returns an enumerator over the indices in ascending order, enabling `foreach` syntax.

```csharp
public int GetHashCode()
```
Hash code delegating to `GetHashCode`. Equal sets produce equal hash codes (required for use as dictionary keys), but the converse is not guaranteed.

```csharp
public int GetIndexPosition(int index)
```
Returns the 0-based ordinal position of `index` in this set — i.e., how many members of the set are strictly smaller than `index`. For example, for `{1, 4, 7}`, the position of `4` is `1`.

```csharp
public IEnumerable<int> GetIndices()
```
Lazily enumerates all indices in ascending order. **Implementation.** Uses `TrailingZeroCount(UInt64)` to extract each set bit in `O(1)`, giving total complexity `O(Count)` on the UInt64 path.

```csharp
public IEnumerable<T> GetIndices<T>(Func<int, T> indexMapFunc)
```

```csharp
public int[] GetIndicesAsArray()
```
Extracts all set indices into a newly allocated integer array.

```csharp
public ReadOnlySpan<int> GetIndicesAsSpan()
```
Gets a read-only span over the extracted indices. **Note.** Allocates an array internally for block-array storage. Prefer `TryGetIndices(Int32}, Int32)` for zero-allocation scenarios.

```csharp
public int[] GetInternalIndexArray()
```
Materializes the indices into a fresh `int[]` in ascending order. Allocates one array of length `Count` .

```csharp
public IndexSet GetNext()
```
Returns the next index set in lexicographic order (treating the underlying bitmask as a binary integer and adding 1).

```csharp
public int GetNextClearIndex(int startIndex)
```
Finds the first clear (absent) index at or after `startIndex` .

```csharp
public IndexSet GetNextSameSize()
```
Returns the next index set with the same cardinality (grade) in colexicographic order. **UInt64 path.** Uses Gosper's hack — a constant-time bit-twiddling formula that advances to the next bitmask of the same Hamming weight. **Block-array path.** Falls back to direct array manipulation.

```csharp
public int GetNextSetIndex(int startIndex)
```
Finds the first set index at or after `startIndex` . Returns `-1` if no further set indices exist.

```csharp
public IndexSet GetPrev()
```
Returns the previous index set in lexicographic order (binary integer - 1).

```csharp
public int GetPreviousClearIndex(int startIndex)
```
Finds the last clear (absent) index at or before `startIndex` .

```csharp
public int GetPreviousSetIndex(int startIndex)
```
Finds the last set index at or before `startIndex` .

```csharp
public IndexSet GetPrevSameSize()
```
Returns the previous index set with the same cardinality in colexicographic order. **Algorithm.** Use the duality `prev(C(n,k)) = ~(next(~C))` within the universe `[0, n]`.

```csharp
public IEnumerable<int> GetReversedIndices()
```
Enumerates the indices in **descending** order. Useful for canonical re-orientation of blades.

```csharp
public IEnumerable<T> GetReversedIndices<T>(Func<int, T> indexMapFunc)
```

```csharp
public IndexSet GetSubset(int index, int count)
```
Returns a subset of the indices (by ordinal position) as a new index set.

```csharp
public IEnumerable<IndexSet> GetSubsets()
```
Enumerates all `2^k` subsets of this index set in descending combinatorial order (so the full set comes first and the empty set last). **Note.** This enumeration order intentionally differs from `GetSubsets`, which groups subsets by increasing size (empty set first, full set last). This is documented behavior of both types. **UInt64 path.** Uses Gosper's hack: `sub = (sub - 1) & mask` iterates through all submasks of `mask` in `O(1)` per step, with zero allocations. **Block-array path.** Falls back to a binary counter over the indices. **Complexity.** `O(2^k)` total enumerations, `O(1)` work each on UInt64 path.

```csharp
public IEnumerable<IndexSet> GetSubsetsOfSize(int size)
```
Enumerates all subsets of exactly the given size. **UInt64 path.** Uses the bit-twiddling `GetSubBitPatternsOfSize(UInt64, Int32)` enumerator based on Gosper's hack for fixed-Hamming-weight iteration. **Block-array path.** Uses `GetDistinctCombinations(Int32}, Int32)` as a fallback.

```csharp
public IEnumerable<IndexSet> GetSubsetsOfSizeInRange(int maxSize)
```
Enumerates all subsets of size in the range `[0, maxSize]`. This is the dense enumeration of all grades up to `maxSize`, used when iterating over a graded subspace of the algebra.

```csharp
public IEnumerable<IndexSet> GetSubsetsOfSizeInRange(int minSize, int maxSize)
```
Enumerates all subsets whose size lies in the inclusive range `[minSize, maxSize]` .

```csharp
public IEnumerable<IndexSet> GetUnitSubsets()
```
Enumerates each index of this set as a singleton (unit) `IndexSet`. For example, `{1,4,7}.GetUnitSubsets()` yields `{1}, {4}, {7}`.

```csharp
public IEnumerable<ValueTuple<int, int>> GetZeroRanges(int universeLength)
```
Enumerates contiguous zero-index ranges inside the finite universe `[0, universeLength)`. These are the "gaps" in the set within the given universe.

```csharp
public IntegerSign GradeInvolutionSign()
```
Returns the sign factor for grade involution `^e_A` (which negates each grade-1 vector). **Formula.** `^e_A = (-1)^k · e_A`.

```csharp
public int HammingDistance(IndexSet other)
```
Computes the Hamming distance `|A Δ B|` without allocating an intermediate set. **Algorithm.** XORs the blocks and sums popcounts.

```csharp
public IndexSet HodgeDual(int spaceDimension)
```
Returns the Hodge dual of this blade in a space of dimension `spaceDimension`. The dual maps a grade-`k` blade to a grade-`(n-k)` blade. **Implementation.** `*A = complement of A in [0, n-1]`.

```csharp
public ValueTuple<IntegerSign, IndexSet> HodgeDualWithSign(int spaceDimension)
```
Returns the Hodge dual together with its sign factor. **Sign.** Determined by the permutation needed to move the indices of `A` past the indices of `*A` (their order in the combined sequence).

```csharp
public IndexSet Increment()
```
Increments the index set by 1.

```csharp
public IndexSet Insert(int index)
```
Inserts `index` into the set. The index must not already be present and must be non-negative. **Fast path.** For UInt64 storage and `index < 64`, performs a single bit test and OR with no allocation.

```csharp
public IndexSet InsertRange(ReadOnlySpan<int> indices)
```

```csharp
public IndexSet Intersect(IndexSet other)
```
Alias of `SetIntersect(IndexSet)` .

```csharp
public static IndexSet IntersectAll(ReadOnlySpan<IndexSet> sets)
```

```csharp
public int IntersectCount(IndexSet other)
```
Computes `|this ∩ other|` without allocating an intermediate intersection set. **Algorithm.** ANDs the underlying blocks and accumulates the popcount of each block.

```csharp
public bool IsRangeEmpty(int start, int count)
```
Determines whether the range `[start, start + count - 1]` contains no set indices.

```csharp
public bool IsRangeFull(int start, int count)
```
Determines whether every index in the range `[start, start + count - 1]` is set.

```csharp
public bool IsValid()
```
Validates the internal storage. The invariant is: no trailing zero blocks, and either `IsUInt64` is `true` or `BlocksInternal` is non-null and non-empty.

```csharp
public bool IsValidInSpace(int spaceDimension)
```
Determines whether this blade can exist in a space of dimension `spaceDimension`. A blade with maximum index `i` requires `dimension > i`.

```csharp
public double JaccardSimilarity(IndexSet other)
```
Jaccard similarity: `|A ∩ B| / |A ∪ B|`. Returns `1.0` if both sets are empty (convention).

```csharp
public IndexSet KeepIndicesInRange(int start, int count)
```
Keeps only indices in the range `[start, start + count - 1]` . All indices outside the range are removed.

```csharp
public IndexSet MapIndicesByOrderValue(Func<int, int, int> indexMapping)
```

```csharp
public IndexSet MapIndicesByValue(Func<int, int> indexMapping)
```

```csharp
public IndexSet NextGrayCode()
```
Returns the next index set in the Gray code sequence. The next Gray code differs from the current one by exactly one bit.

```csharp
public ValueTuple<IntegerSign, IndexSet> Op(IndexSet other)
```
Returns both the sign and the resulting blade of the outer product.

```csharp
public IntegerSign OpSign(IndexSet other)
```
Returns the sign of the outer (wedge) product `e_A ∧ e_B`. **Definition.** `e_A ∧ e_B = 0` if `A ∩ B ≠ ∅` (the blades share a vector); otherwise `e_A ∧ e_B = e_A · e_B`.

```csharp
public double OverlapCoefficient(IndexSet other)
```
Overlap coefficient: `|A ∩ B| / min(|A|, |B|)`. Returns `0.0` if the smaller set is empty.

```csharp
public static IndexSet Pair(int index1, int index2)
```
Creates an index set containing exactly two indices. Represents a grade-2 basis bivector `e_index1 ∧ e_index2` .

```csharp
public IndexSet PrevGrayCode()
```
Returns the previous index set in the Gray code sequence.

```csharp
public int Rank(int index)
```
Computes the rank of an index: the number of set indices strictly less than `index`. **Complementarity.** This is the inverse of the indexer `Item`: `this[Rank(i)] == i` whenever `i` is in the set.

```csharp
public ValueTuple<IntegerSign, IndexSet> RegressiveProduct(IndexSet other, int spaceDimension)
```
Computes the regressive product (meet) sign and blade for two blades in a space of dimension `spaceDimension`. **Definition.** `A ∨ B = *((*A) ∧ (*B))` where `*X` is the Hodge dual within `[0, spaceDimension)`. **Sign accounting.** Each dual contributes a factor `(-1)^(grade·(n−grade))`.

```csharp
public IndexSet Remove(int index)
```
Removes `index` from the set. Throws if the index is absent.

```csharp
public IndexSet RemoveRange(ReadOnlySpan<int> indices)
```

```csharp
public IndexSet ReverseIndices(int bitLength)
```
Reverses the indices within a universe of size `bitLength`: index `i` maps to `bitLength - 1 - i`.

```csharp
public IntegerSign ReverseSign()
```
Returns the sign factor for the grade-reversal operation `~e_A` (which reverses the order of the wedge factors). **Formula.** `~e_A = (-1)^(k(k-1)/2) · e_A`. **Effect.** Reverses signs for grades `2, 3` (mod 4 cycle).

```csharp
public IndexSet RotateLeft(int offset, int bitLength)
```
Rotates indices left by `offset` positions within the finite universe `[0, bitLength - 1]`. For example, `{0, 2}` rotated left by 1 in a universe of size 4 gives `{1, 3}`. Indices outside the universe are discarded.

```csharp
public IndexSet RotateRight(int offset, int bitLength)
```
Right-rotation counterpart of `RotateLeft(Int32, Int32)` .

```csharp
public static ValueTuple<IntegerSign, IndexSet> SandwichProduct(IndexSet bladeA, IndexSet bladeB)
```
Computes the sandwich product `e_A · e_B · e_A` sign and blade for unit blades `A` (used for versor-sandwich transformations such as reflections and rotations). **Implementation.** Two geometric-product evaluations are chained.

```csharp
public IndexSet SelectIndices(Func<int, int> selector)
```

```csharp
public double SelfDensity()
```
Returns the density of this set relative to its own range `[0, LastIndex]` . Returns `0.0` for empty sets.

```csharp
public IndexSet SetBit(int index, bool value)
```
Sets or clears `index` depending on `value` .

```csharp
public IndexSet SetComplement()
```
Computes the complement of this set within the universe `[0, LastIndex]`. Returns this same instance if the set is empty.

```csharp
public IndexSet SetComplement(int maxIndex)
```
Computes the complement of this set within the universe `[0, maxIndex]` .

```csharp
public bool SetContains(int index)
```
Determines whether this set contains `index`. **Complexity.** `O(1)` on the UInt64 path.

```csharp
public bool SetContains(IndexSet indexSet2)
```
Alias of `SetIsSupersetOf(IndexSet)` — does this set contain all indices of `indexSet2` ?

```csharp
public bool SetContainsAll(IndexSet other)
```
Determines whether this set contains all indices of `other` (alias of `SetIsSupersetOf(IndexSet)` ).

```csharp
public bool SetContainsAny(IndexSet other)
```
Determines whether this set shares at least one index with `other` .

```csharp
public bool SetContainsNone(IndexSet other)
```
Determines whether this set shares no indices with `other` (alias of `SetIsDisjoint(IndexSet)` ).

```csharp
public bool SetContainsSingleIndex(int index)
```
Determines whether the set consists of exactly one index equal to `index` .

```csharp
public int SetCountSwaps(int index2)
```
Computes the number of adjacent swaps required to merge this set with a single index, i.e., to sort the concatenation of this set's indices with `[index2]`. Equivalent to `SetCountSwaps(IndexSet)` applied to the unit set `{index2}`.

```csharp
public int SetCountSwaps(IndexSet indexSet2)
```
Computes the number of adjacent swaps required to merge this set with `indexSet2` .

```csharp
public int SetCountSwaps(int index2, IndexSet out xorIndexSet)
```

```csharp
public int SetCountSwaps(IndexSet indexSet2, IndexSet out xorIndexSet)
```

```csharp
public int SetCountSwaps(int index2, IndexSet out xorIndexSet, IndexSet out andIndexSet)
```

```csharp
public int SetCountSwaps(IndexSet indexSet2, IndexSet out xorIndexSet, IndexSet out andIndexSet)
```

```csharp
public int SetCountSwapsWithSelf()
```
Computes the number of adjacent transpositions needed to sort the concatenated index sequence of this set with itself, i.e., the number of inversions within the set. For a grade-`k` blade this is `k(k-1)/2` by direct count.

```csharp
public IndexSet SetDifference(int index2)
```
Difference with a single index (alias of `TryRemove(Int32)` ).

```csharp
public IndexSet SetDifference(IndexSet indexSet2)
```
Set difference: `this \ `indexSet2`` .

```csharp
public bool SetDisjoint(IndexSet indexSet2)
```
Determines whether this set is disjoint from `indexSet2` .

```csharp
public bool SetEquals(IndexSet other)
```
Alias of `Equals(IndexSet)` for clarity in set-theoretic contexts.

```csharp
public IndexSet SetIndicesInRange(int start, int count)
```
Sets all indices in the range `[start, start + count - 1]` . Existing indices outside the range are preserved.

```csharp
public IndexSet SetIntersect(int index2)
```
Intersection with a single index. Returns the singleton `{index}` if `index2` is present; otherwise `EmptySet` .

```csharp
public IndexSet SetIntersect(IndexSet indexSet2)
```
Set intersection: `this ∩ `indexSet2`` .

```csharp
public bool SetIsDisjoint(IndexSet other)
```
Determines whether this set and `other` are disjoint.

```csharp
public bool SetIsProperSubsetOf(IndexSet other)
```
Determines whether this set is a **proper** subset of `other` (strict inclusion: this ⊊ other).

```csharp
public bool SetIsProperSupersetOf(IndexSet other)
```
Determines whether this set is a **proper** superset of `other` .

```csharp
public bool SetIsSubsetOf(IndexSet indexSet2)
```
Determines whether this set is a subset of `indexSet2` .

```csharp
public bool SetIsSupersetOf(IndexSet indexSet2)
```
Determines whether this set is a superset of `indexSet2` .

```csharp
public IndexSet SetMerge(int index2)
```
Symmetric difference (XOR) with a single index: toggles the membership of `index2`. Equivalent to `{this Δ {index2}}`.

```csharp
public IndexSet SetMerge(IndexSet indexSet2)
```
Symmetric difference: `this Δ `indexSet2`` .

```csharp
public ValueTuple<int, IndexSet> SetMergeCountSwaps(int index2)
```
Merges with a single index, returning both the swap count and the resulting symmetric-difference set.

```csharp
public ValueTuple<int, IndexSet> SetMergeCountSwaps(IndexSet indexSet2)
```
Merges with another index set, returning the swap count and resulting symmetric-difference set.

```csharp
public ValueTuple<int, IndexSet, IndexSet> SetMergeCountSwapsTrackCommon(int index2)
```
Merges with a single index, additionally tracking the common (intersection) set. Used by outer-product sign computations where a non-trivial common set forces the result to be zero.

```csharp
public ValueTuple<int, IndexSet, IndexSet> SetMergeCountSwapsTrackCommon(IndexSet indexSet2)
```
Merges with another index set, additionally tracking the common set.

```csharp
public bool SetOverlaps(IndexSet indexSet2)
```
Determines whether this set overlaps (shares at least one index with) `indexSet2` .

```csharp
public bool SetOverlaps(HashSet<int> indexSet2)
```

```csharp
public IndexSet SetUnion(int index2)
```
Union with a single index. Same as `TryInsert(Int32)` .

```csharp
public IndexSet SetUnion(IndexSet indexSet2)
```
Set union: `this ∪ `indexSet2`` .

```csharp
public IndexSet ShiftIndices(int offset)
```
Shifts every index in the set by `offset`. Positive offsets shift indices upward; negative offsets downward. The operation throws if any index would become negative.

```csharp
public IndexSet Skip(int count)
```
Skips the first `count` indices by ordinal position. If `count` ≥ `Count` , returns `EmptySet` .

```csharp
public ValueTuple<IndexSet, IndexSet> SplitByFirstIndex()
```
Splits the set into the first index (as a unit set) and the remaining set. For example, `{1, 4, 7}` splits into `({1}, {4, 7})`.

```csharp
public ValueTuple<IndexSet, IndexSet> SplitByLastIndex()
```
Splits the set into the last index (as a unit set) and the remaining set. For example, `{1, 4, 7}` splits into `({7}, {1, 4})`.

```csharp
public IndexSet Subtract(IndexSet other)
```
Performs arbitrary-precision subtraction of `other` from this set.

```csharp
public IndexSet SymmetricExcept(IndexSet other)
```
Alias of `SetMerge(IndexSet)` .

```csharp
public IndexSet Take(int count)
```
Takes the first `count` indices by ordinal position. If `count` ≥ `Count`, returns this set unchanged.

```csharp
public T[] ToArray<T>(int size, Func<bool, T> bitMapping)
```

```csharp
public T[] ToArray<T>(int size, T trueValue, T falseValue)
```

```csharp
public string ToBinaryString()
```
Returns the binary string representation of the underlying bits, big-endian: index 0 is the rightmost character, the highest set index is the leftmost.

```csharp
public bool[] ToBooleanArray(int size)
```
Creates a boolean array of length `size` where `true` indicates a set index.

```csharp
public byte[] ToByteArray()
```
Serializes this index set into a minimal little-endian byte array. The first byte contains the lowest 8 indices; the high bit of each byte is the lowest index of that group.

```csharp
public IndexSet Toggle(int index)
```
Toggles `index` in the set (inserts if absent, removes if present).

```csharp
public IndexSet ToggleIndicesInRange(int start, int count)
```
Toggles all indices in the range `[start, start + count - 1]` .

```csharp
public IndexSet ToggleRange(ReadOnlySpan<int> indices)
```

```csharp
public IndexSet ToGrayCode()
```
Converts this index set, treated as a standard binary pattern, to its corresponding Gray code pattern. **Formula.** `gray = bin XOR (bin >> 1)`. Consecutive Gray codes differ in exactly one bit position, which is useful for enumerating all blades with minimal transition cost.

```csharp
public int ToInt32()
```
Converts the set to a 32-bit signed integer bitmask. Valid only if every index is < 31.

```csharp
public long ToInt64()
```
Converts the set to a 64-bit signed integer bitmask. Valid only if every index is < 63.

```csharp
public string ToSetString()
```
Returns a mathematical set notation string, e.g., `{0, 2, 5}` or `{}` for the empty set.

```csharp
public string ToString()
```
Returns a string representation in the form `<a, b, c>` (e.g., `<1, 4, 7>`). **Note.** This format intentionally differs from `ToString`, which prefixes the type name (`SmallIndexSet<a, b, c>`). This is documented behavior of both types.

```csharp
public UInt128 ToUInt128()
```
Converts the set to a 128-bit unsigned integer bitmask. Valid only if every index is < 128. **Assembly.** Block 0 occupies the low 64 bits; block 1 (if any) occupies the high 64 bits.

```csharp
public uint ToUInt32()
```
Converts the set to a 32-bit unsigned integer bitmask. Valid only if every index is < 32.

```csharp
public ulong ToUInt64()
```
Converts the set to a 64-bit unsigned integer bitmask. Valid only if the set is stored as a UInt64 block.

```csharp
public ulong[] ToUInt64Array()
```
Returns a normalized copy of the underlying 64-bit blocks. Empty sets return an empty array. "Normalized" means: trailing zero blocks are trimmed.

```csharp
public static IndexSet Triplet(int index1, int index2, int index3)
```
Creates an index set containing exactly three indices. Represents a grade-3 basis trivector.

```csharp
public bool TryCopyBlocksTo(Span<ulong> destination)
```

```csharp
public bool TryGetFirstIndex(int out index)
```

```csharp
public bool TryGetIndexAt(int ordinal, int out index)
```

```csharp
public int TryGetIndexPosition(int index)
```
Attempts to find the ordinal position of `index` in the set. **Performance.** On the UInt64 path this is `O(1)` using a precomputed popcount of the low bits. On the block-array path it is `O(L)` where `L = ceil(LastIndex / 64)`.

```csharp
public bool TryGetIndices(Span<int> destination, int out written)
```

```csharp
public bool TryGetLastIndex(int out index)
```

```csharp
public bool TryGetNextClearIndex(int startIndex, int out index)
```

```csharp
public bool TryGetNextSetIndex(int startIndex, int out index)
```

```csharp
public bool TryGetPosition(int index, int out position)
```

```csharp
public bool TryGetPreviousClearIndex(int startIndex, int out index)
```

```csharp
public bool TryGetPreviousSetIndex(int startIndex, int out index)
```

```csharp
public ValueTuple<bool, ulong> TryGetUInt64()
```
Attempts to retrieve the set as a 64-bit bitmask. Returns `(false, 0)` if the set cannot fit in 64 bits.

```csharp
public IndexSet TryInsert(int index)
```
Inserts `index` if absent; returns this set otherwise. Never throws.

```csharp
public IndexSet TryRemove(int index)
```
Removes `index` if present; returns this set otherwise. Never throws.

```csharp
public bool TryWriteBytes(Span<byte> destination)
```

```csharp
public IndexSet Union(IndexSet other)
```
Alias of `SetUnion(IndexSet)` .

```csharp
public static IndexSet UnionAll(ReadOnlySpan<IndexSet> sets)
```

```csharp
public int UnionCount(IndexSet other)
```
Computes `|this ∪ other|` without allocating an intermediate set. Uses the inclusion-exclusion identity: `|A ∪ B| = |A| + |B| − |A ∩ B|` .

```csharp
public static IndexSet Unit(int index)
```
Creates a unit index set containing exactly one index. This represents a grade-1 basis vector `e_index` .

```csharp
public IndexSet Where(Func<int, bool> predicate)
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(IndexSet, IndexSet)` | Value-equality operator. Compares the underlying bitmasks block-by-block. |
| `explicit operator int(IndexSet)` |  |
| `explicit operator uint(IndexSet)` |  |
| `explicit operator long(IndexSet)` |  |
| `explicit operator ulong(IndexSet)` |  |
| `explicit operator IndexSet(int)` |  |
| `explicit operator IndexSet(ulong)` |  |
| `explicit operator SmallIndexSet(IndexSet)` |  |
| `explicit operator IndexSet(SmallIndexSet)` |  |
| `operator !=(IndexSet, IndexSet)` | Value-inequality operator. |

### IndexSetUtils

```csharp
public class IndexSetUtils
```

A static utility class providing extension and factory methods that revolve around the `IndexSet` value type. These helpers form a thin adapter layer between ordinary CLR collections (arrays, spans, enumerables, tuple-like interfaces) and the bit-packed `IndexSet` representation used throughout the GeometricAlgebraFulcrumLib library. **Categories of functionality.** <list type="bullet"> <item>Allocation-tuned dictionary construction keyed by `IndexSet`.</item> <item>Bit-pattern construction for single and paired indices, optimised for the UInt64 fast path of `IndexSet`.</item> <item>Conversion of scalar indices, pairs, triplets, quads, quints, hexads, arrays, enumerables, and immutable sorted sets into canonical `IndexSet` instances.</item> <item>Item extraction from arbitrary lists, optionally tolerating out-of-range indices.</item> <item>Ordering utilities for two or three index sets using the canonical lexicographic order of their underlying bitmasks.</item> <item>An in-place bubble-sort that simultaneously counts the adjacent swaps required to canonicalise an index array, returning the sign-defining swap count used in geometric product computations.</item> </list> **Design notes.** All public methods are annotated with `MethodImplAttribute`(`AggressiveInlining`) because the call sites are typically located inside tight loops over basis-blade indices. Inlining these adapters makes their overhead effectively zero — they exist purely to keep the public API ergonomic without sacrificing the raw performance of the underlying `IndexSet` operations.

**Methods** (extension methods)

```csharp
public static Dictionary<IndexSet, T> CreateIndexSetDictionary<T>()
```

```csharp
public IEnumerable<Tuple<int, T>> GetExistingIndexItems<T>(this IReadOnlyList<T> itemList, IndexSet indexSet)
```

```csharp
public IEnumerable<T> GetExistingItems<T>(this IReadOnlyList<T> itemList, IndexSet indexSet)
```

```csharp
public IEnumerable<Tuple<int, T>> GetIndexItems<T>(this IReadOnlyList<T> itemList, IndexSet indexSet)
```

```csharp
public IEnumerable<T> GetItems<T>(this IReadOnlyList<T> itemList, IndexSet indexSet)
```

```csharp
public ulong IndexPairToUInt64IndexSetBitPattern(this IPair<int> indexPair)
```

```csharp
public static ulong IndexPairToUInt64IndexSetBitPattern(int index1, int index2)
```
Converts a pair of indices into a 64-bit bitmask with both corresponding bits set. The indices need not be ordered; the OR operation is commutative. **Formula.** `bitPattern = (1UL << index1) | (1UL << index2)`. **Note on duplicates.** If `index1 == index2`, the result is identical to `IndexToUInt64IndexSetBitPattern(Int32)`; OR is idempotent so no special handling is required.

```csharp
public ulong IndexToUInt64IndexSetBitPattern(this int index)
```
Converts a single non-negative index into the 64-bit bitmask representation that would be used by an `IndexSet` stored in UInt64 mode. **Formula.** `bitPattern = 1UL << index`. **Range check.** The index must lie in `[0, 63]`; outside this range a 64-bit pattern cannot represent the index and the method throws. **Use case.** Building ad-hoc UInt64 bitmasks for fast set-algebra operations without going through a full `IndexSet` construction.

```csharp
public static Pair<IndexSet> Sort(IndexSet a, IndexSet b)
```
Returns the two input `IndexSet` instances sorted in ascending lexicographic order of their underlying bitmasks. **Ordering.** Uses `CompareTo(IndexSet)` which compares the canonical bitmask representations block-by-block from most-significant to least-significant. **Use case.** Canonicalising pairs of operands for symmetric operations (e.g., union, intersection) so that memoization keys are independent of input order.

```csharp
public static Triplet<IndexSet> Sort(IndexSet a, IndexSet b, IndexSet c)
```
Returns the three input `IndexSet` instances sorted in ascending lexicographic order of their underlying bitmasks. **Algorithm.** An unrolled comparison network — exactly three comparisons in the worst case, with no allocations other than the result `Triplet<T>`. This is the minimal number of comparisons needed to fully sort three elements. **Use case.** Canonicalising the three operands of ternary geometric-algebra operations (e.g., triple products) for memoization and equality testing.

```csharp
public ValueTuple<IndexSet, int> SortWithAdjacentSwapCount(this int[] indexArray, bool cloneArray = false)
```
Sorts an integer array in ascending order using bubble sort and returns both the corresponding canonical `IndexSet` and the number of adjacent swaps that were performed. **Mathematical significance.** The parity of the swap count is exactly the sign-defining exponent in the Euclidean geometric product of basis blades. For a blade `e_A = e_{a_0} ∧ … ∧ e_{a_{k-1}}` whose indices are not yet sorted, the canonical ordered blade `e_{A'}` satisfies `e_A = (-1)^s · e_{A'}`, where `s` is the minimum number of adjacent swaps needed to sort `(a_0, …, a_{k-1})` into ascending order. This method computes that `s` directly as a side effect of the sort. **Duplicate detection.** If two indices in the array are equal, the corresponding basis blade would be zero (the wedge of a vector with itself vanishes). The method signals this by returning `(`EmptySet`, -1)` — the sentinel `-1` indicating an illegal input. **Algorithm.** Textbook bubble sort with two standard optimisations: <list type="bullet"> <item> **Early termination.** If a full inner pass completes without any swap, the array is already sorted and the outer loop exits.</item> <item> **Shrinking window.** After the `i`-th outer pass, the last `i` elements are guaranteed to be in their final positions, so the inner loop runs only `n - i - 1` iterations.</item> </list> **Complexity.** <list type="bullet"> <item>Time: `O(n²)` worst case, `O(n)` best case (already-sorted input).</item> <item>Space: `O(1)` auxiliary (in-place on the input array, or on a clone if requested).</item> </list> **Why bubble sort?** The swap count is, by definition, the number of adjacent transpositions — exactly what bubble sort performs. Faster algorithms (quicksort, heapsort) perform long-range swaps and do not naturally yield the adjacent-swap count. For small `n` (typical basis-blade cardinalities are ≤ ~16), the quadratic cost is negligible. **Clone option.** When `cloneArray` is `true`, the input array is cloned before sorting so the caller's data is preserved. When `false`, the sort is performed in-place on the input array — the caller must not rely on the original ordering afterwards.

```csharp
public IndexSet ToDenseIndexSet(this int count)
```
Lifts a bare integer `n` into a dense `IndexSet``{0, 1, ..., n-1}`. **Typical use.** Constructing the pseudoscalar or the full-grade subspace of an `n`-dimensional geometric algebra.

```csharp
public IndexSet ToDenseIndexSet(this int firstIndex, int count)
```
Constructs a dense `IndexSet``{firstIndex, firstIndex+1, ..., firstIndex+count-1}`. **Use case.** Slicing a contiguous range of basis-vector indices out of a larger space, e.g., extracting the "vector part" of a higher-dimensional algebra.

```csharp
public IndexSet ToIndexSet(this ImmutableSortedSet<int> indexList)
```

```csharp
public IndexSet ToIndexSet(this IPair<int> indexList, bool assumeDistinctSorted)
```

```csharp
public IndexSet ToIndexSet(this ITriplet<int> indexList, bool assumeDistinctSorted)
```

```csharp
public IndexSet ToIndexSet(this IQuad<int> indexList, bool assumeDistinctSorted)
```

```csharp
public IndexSet ToIndexSet(this IQuint<int> indexList, bool assumeDistinctSorted)
```

```csharp
public IndexSet ToIndexSet(this IHexad<int> indexList, bool assumeDistinctSorted)
```

```csharp
public IndexSet ToIndexSet(this IEnumerable<int> indexList, bool assumeDistinctSorted)
```

```csharp
public IndexSet ToIndexSet(this int[] indexArray, bool assumeDistinctSorted)
```
Converts an `int[]` into an `IndexSet`. **Empty-array short-circuit.** Returns the cached singleton `EmptySet` when the input array is empty, avoiding any allocation. **Fast path.** Routes directly to `Create(Int32[])` (which trusts the caller's distinct-sorted assertion). **Safe path.** Deduplicates and sorts before construction.

```csharp
public IndexSet ToPairIndexSet(this IPair<int> indexPair)
```

```csharp
public IndexSet ToTripletIndexSet(this ITriplet<int> indexTriplet)
```

```csharp
public IndexSet ToUInt64IndexSet(this ulong bitPattern)
```
Converts a 64-bit bitmask into an `IndexSet` by enumerating the positions of its set bits and constructing the corresponding index collection. **Algorithm.** <list type="number"> <item>Enumerate the set bits via `GetSetBitPositions(UInt64)` (which uses `TrailingZeroCount(UInt64)` for `O(1)` per-bit extraction).</item> <item>Materialise the resulting positions into an `int[]`.</item> <item>Construct the `IndexSet` directly from the array, asserting that the indices are already distinct and sorted (which they are by construction).</item> </list> **Allocation profile.** One `int[]` of length `PopCount(bitPattern)` plus the resulting `IndexSet` storage.

```csharp
public IndexSet ToUnitIndexSet(this int index)
```
Lifts a single integer index into a unit `IndexSet` — i.e., the grade-1 basis blade `e_index`. This is the canonical way to construct a vector basis blade from a raw integer. The underlying storage is selected automatically by `Unit(Int32)`; for indices `< 64` this means a single inline UInt64 block.

### SmallIndexSet

```csharp
public struct SmallIndexSet : IReadOnlyList<int>, IReadOnlyCollection<int>, IEnumerable<int>, IEnumerable, IEquatable<SmallIndexSet>, IComparable<SmallIndexSet>
```

Represents an ordered set of at most 7 distinct, non-negative integer indices, stored internally as a bit-packed `UInt64` . Used to denote basis blades in geometric algebra computations where the blade grade is known to be small. All operations preserve the canonical ascending order of the indices.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of indices in the set. |
| `public static SmallIndexSet EmptySet { get; }` | The canonical empty set, also interpreted as the scalar identity blade. |
| `public int FirstIndex { get; }` | The smallest index in the set, or 0 for the empty set. |
| `public Hexad<int> FirstIndexHexad { get; }` | The first six indices of the set as a Hexad<int>. Missing positions are filled with 0; the empty set yields a zero hexad. |
| `public Pair<int> FirstIndexPair { get; }` | The first two indices of the set as a Pair<int>. Missing positions are filled with 0; the empty set yields new Pair<int>(0, 0). |
| `public Quad<int> FirstIndexQuad { get; }` | The first four indices of the set as a Quad<int>. Missing positions are filled with 0; the empty set yields a zero quad. |
| `public Quint<int> FirstIndexQuint { get; }` | The first five indices of the set as a Quint<int>. Missing positions are filled with 0; the empty set yields a zero quint. |
| `public Triplet<int> FirstIndexTriplet { get; }` | The first three indices of the set as a Triplet<int>. Missing positions are filled with 0; the empty set yields a zero triplet. |
| `public Pair<int> IndexRange { get; }` | The pair (FirstIndex, LastIndex); (0, 0) for the empty set. |
| `public bool IsDenseSet { get; }` | True when the set contains every index in [FirstIndex, LastIndex]; false for the empty set. |
| `public bool IsEmptySet { get; }` | True when the set contains no indices. |
| `public bool IsPairSet { get; }` | True when the set contains exactly two indices. |
| `public bool IsSparseSet { get; }` | True when the range [FirstIndex, LastIndex] spans more positions than there are members; true for the empty set. |
| `public bool IsTripletSet { get; }` | True when the set contains exactly three indices. |
| `public bool IsUInt64Set { get; }` | True when every index is < 64, i.e. the set fits in a single 64-bit bit pattern. |
| `public bool IsUnitSet { get; }` | True when the set contains exactly one index. |
| `public int Item { get; }` |  |
| `public int LastIndex { get; }` | The largest index in the set, or 0 for the empty set. |
| `public int Length { get; }` | The number of indices in the set (alias of `Count` ). |

**Methods**

```csharp
public ReadOnlySpan<int> AsSpan()
```
Returns a read-only span over the indices (allocates the backing array internally).

```csharp
public int CompareTo(SmallIndexSet other)
```
Compares this set with another by comparing indices from the largest to the smallest; a proper prefix sorts before a set that extends it.

```csharp
public static SmallIndexSet Create(int index1)
```
Creates a small index set containing the single given index.

```csharp
public static SmallIndexSet Create(int[] indexArray)
```
Creates a small index set from an array of at most 7 indices. An empty array yields the empty set.

```csharp
public static SmallIndexSet Create(Span<int> indexArray)
```

```csharp
public static SmallIndexSet Create(ReadOnlySpan<int> indexArray)
```

```csharp
public static SmallIndexSet Create(int index1, int index2)
```
Creates a small index set containing the two given indices.

```csharp
public static SmallIndexSet Create(IReadOnlyList<int> indexArray, bool assumeOrderedDistinct)
```

```csharp
public static SmallIndexSet Create(IEnumerable<int> indexArray, bool assumeOrderedDistinct)
```

```csharp
public static SmallIndexSet Create(int index1, int index2, int index3)
```
Creates a small index set containing the three given indices.

```csharp
public static SmallIndexSet Create(int index1, int index2, int index3, int index4)
```
Creates a small index set containing the four given indices.

```csharp
public static SmallIndexSet Create(int index1, int index2, int index3, int index4, int index5)
```
Creates a small index set containing the five given indices.

```csharp
public static SmallIndexSet Create(int index1, int index2, int index3, int index4, int index5, int index6)
```
Creates a small index set containing the six given indices.

```csharp
public static SmallIndexSet Create(int index1, int index2, int index3, int index4, int index5, int index6, int index7)
```
Creates a small index set containing the seven given indices.

```csharp
public static SmallIndexSet CreateDense(int count)
```
Creates a dense index set `{0, 1, ..., count-1}` .

```csharp
public static SmallIndexSet CreateDense(int firstIndex, int count)
```
Creates a dense index set `{firstIndex, ..., firstIndex + count - 1}` .

```csharp
public static SmallIndexSet CreateFromUInt32Pattern(uint bitPattern)
```
Creates an index set from a 32-bit bit pattern: set bit `i` means index `i` is in the set. A zero pattern yields the empty set.

```csharp
public static SmallIndexSet CreateFromUInt64Pattern(ulong bitPattern)
```
Creates an index set from a 64-bit bit pattern: set bit `i` means index `i` is in the set. A zero pattern yields the empty set.

```csharp
public int DecodeCombinadicToInt32()
```
https://en.wikipedia.org/wiki/Combinatorial_number_system

```csharp
public ulong DecodeCombinadicToUInt64()
```
https://en.wikipedia.org/wiki/Combinatorial_number_system

```csharp
public static SmallIndexSet EncodeUInt64AsCombinadic(int intValue, int digitsCount)
```
Encodes a non-negative integer as a combinadic with the given number of digits and returns the corresponding index set (the inverse of `DecodeCombinadicToUInt64` ).

```csharp
public static SmallIndexSet EncodeUInt64AsCombinadic(ulong intValue, int digitsCount)
```
Encodes a 64-bit integer as a combinadic with the given number of digits and returns the corresponding index set.

```csharp
public bool Equals(object obj)
```
Determines whether the given object is an equal small index set.

```csharp
public bool Equals(SmallIndexSet other)
```
Value equality: two sets are equal when they contain the same indices.

```csharp
public IEnumerator<int> GetEnumerator()
```
Returns an enumerator over the indices in ascending order.

```csharp
public int GetHashCode()
```
Computes a hash code by mixing the index count with the bit-packed internal representation of the set. Equal sets always produce equal hash codes, and distinct sets spread over the full 32-bit hash space (unlike a plain XOR of indices, where e.g. {0, 3} and {1, 2} collide).

```csharp
public int GetIndexPosition(int index)
```
Returns the 0-based ordinal position of the given index within the set.

```csharp
public IEnumerable<int> GetIndices()
```
Enumerates all indices in ascending order.

```csharp
public IEnumerable<T> GetIndices<T>(Func<int, T> indexMapFunc)
```

```csharp
public int[] GetInternalIndexArray()
```
Materializes the indices into a newly allocated array in ascending order.

```csharp
public IEnumerable<int> GetReversedIndices()
```
Enumerates all indices in descending order.

```csharp
public IEnumerable<T> GetReversedIndices<T>(Func<int, T> indexMapFunc)
```

```csharp
public SmallIndexSet GetSubset(int index, int count)
```
Returns the subset given by the ordinal range [index, index + count - 1].

```csharp
public IEnumerable<SmallIndexSet> GetSubsets()
```
Enumerates all 2^Count subsets of this set, grouped by increasing size.

```csharp
public IEnumerable<SmallIndexSet> GetSubsets(int k)
```
Enumerates all subsets of size `k` . Values of k outside [0, Count] produce an empty enumeration.

```csharp
public IEnumerable<SmallIndexSet> GetSubsetsOfSize(int size)
```
Enumerates all subsets of exactly the given size. Values outside [0, Count] produce an empty enumeration.

```csharp
public IEnumerable<SmallIndexSet> GetSubsetsOfSizeInRange(int maxSize)
```
Enumerates all subsets of size in the range [0, maxSize].

```csharp
public IEnumerable<SmallIndexSet> GetSubsetsOfSizeInRange(int minSize, int maxSize)
```
Enumerates all subsets whose size lies in the inclusive range [minSize, maxSize].

```csharp
public IEnumerable<SmallIndexSet> GetUnitSubsets()
```
Yields each index of the set as a singleton (unit) index set.

```csharp
public SmallIndexSet Insert(int index)
```
Inserts the given index into the set.

```csharp
public bool IsValid()
```
Validates the internal storage: indices must be non-negative and strictly ascending. The empty set is always valid.

```csharp
public SmallIndexSet MapIndicesByOrderValue(Func<int, int, int> indexMapping)
```

```csharp
public SmallIndexSet MapIndicesByValue(Func<int, int> indexMapping)
```

```csharp
public SmallIndexSet Remove(int index)
```
Removes the given index from the set.

```csharp
public bool SetContains(int index)
```
Determines whether the given index is a member of this set.

```csharp
public bool SetContains(SmallIndexSet indexSet2)
```
Determines whether this set contains all indices of the given set. Every set contains the empty set.

```csharp
public bool SetContainsSingleIndex(int index)
```
Determines whether this set consists of exactly the single given index.

```csharp
public int SetCountSwaps(int index2)
```
Computes the number of adjacent swaps needed to merge this set with the given operand, i.e. to sort the concatenation of both index sequences.

```csharp
public int SetCountSwaps(SmallIndexSet indexSet2)
```
Computes the number of adjacent swaps needed to merge this set with the given operand, i.e. to sort the concatenation of both index sequences.

```csharp
public int SetCountSwapsWithSelf()
```
Computes the number of adjacent swaps needed to sort the concatenation of this set with itself; equals Count*(Count-1)/2.

```csharp
public SmallIndexSet SetDifference(int index2)
```
Removes the given index from this set if present.

```csharp
public SmallIndexSet SetDifference(SmallIndexSet indexSet2)
```
Computes the difference of this set and the given set (indices of this set absent from indexSet2).

```csharp
public SmallIndexSet SetIntersect(int index2)
```
Intersects this set with a single index: yields {index2} when present, else the empty set.

```csharp
public SmallIndexSet SetIntersect(SmallIndexSet indexSet2)
```
Computes the intersection of this set with the given set.

```csharp
public bool SetIsSubsetOf(SmallIndexSet indexSet2)
```
Determines whether this set is a subset of the given set.

```csharp
public bool SetIsSupersetOf(SmallIndexSet indexSet2)
```
Determines whether this set is a superset of the given set. Every set is a superset of the empty set.

```csharp
public SmallIndexSet SetMerge(int index2)
```
Computes the symmetric difference with a single index: toggles membership of index2.

```csharp
public SmallIndexSet SetMerge(SmallIndexSet indexSet2)
```
Computes the symmetric difference of this set with the given set.

```csharp
public ValueTuple<int, SmallIndexSet> SetMergeCountSwaps(int index2)
```
Merges this set with the given operand while counting the adjacent swaps performed by the merge-sort network.

```csharp
public ValueTuple<int, SmallIndexSet> SetMergeCountSwaps(SmallIndexSet indexSet2)
```
Merges this set with the given operand while counting the adjacent swaps performed by the merge-sort network.

```csharp
public ValueTuple<int, SmallIndexSet, SmallIndexSet> SetMergeCountSwapsTrackCommon(int index2)
```
Merges this set with the given operand while counting the adjacent swaps and additionally tracking the common (intersection) indices.

```csharp
public ValueTuple<int, SmallIndexSet, SmallIndexSet> SetMergeCountSwapsTrackCommon(SmallIndexSet indexSet2)
```
Merges this set with the given operand while counting the adjacent swaps and additionally tracking the common (intersection) indices.

```csharp
public bool SetOverlaps(SmallIndexSet indexSet2)
```
Determines whether this set shares at least one index with the given set.

```csharp
public SmallIndexSet SetUnion(int index2)
```
Adds the given index to this set (union with a singleton set).

```csharp
public SmallIndexSet SetUnion(SmallIndexSet indexSet2)
```
Computes the union of this set with the given set.

```csharp
public SmallIndexSet ShiftIndices(int offset)
```
Shifts every index by the given signed offset; the empty set is returned unchanged.

```csharp
public ValueTuple<SmallIndexSet, SmallIndexSet> SplitByFirstIndex()
```
Splits the set into its first index (as a unit set) and the remaining indices.

```csharp
public ValueTuple<SmallIndexSet, SmallIndexSet> SplitByLastIndex()
```
Splits the set into its last index (as a unit set) and the remaining indices.

```csharp
public int ToInt32()
```
Converts the set to a signed 32-bit bit pattern; valid only when every index is < 31. Returns 0 for the empty set.

```csharp
public long ToInt64()
```
Converts the set to a signed 64-bit bit pattern; valid only when every index is < 63. Returns 0 for the empty set.

```csharp
public string ToString()
```
Returns a string of the form `SmallIndexSet<a, b, c>` .

```csharp
public uint ToUInt32()
```
Converts the set to an unsigned 32-bit bit pattern; valid only when every index is < 32. Returns 0 for the empty set.

```csharp
public ulong ToUInt64()
```
Converts the set to an unsigned 64-bit bit pattern; valid only when all indices are < 64. Returns 0 for the empty set.

```csharp
public int TryGetIndexPosition(int index)
```
Attempts to locate the ordinal position of the given index.

```csharp
public ValueTuple<bool, ulong> TryGetUInt64()
```
Attempts to obtain the 64-bit bit pattern of the set.

```csharp
public SmallIndexSet TryInsert(int index)
```
Inserts the given index if absent; otherwise returns this set unchanged.

```csharp
public SmallIndexSet TryRemove(int index)
```
Removes the given index if present; otherwise returns this set unchanged.

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(SmallIndexSet, SmallIndexSet)` | Value-equality operator (see `Equals(SmallIndexSet)` ). |
| `explicit operator int(SmallIndexSet)` |  |
| `explicit operator uint(SmallIndexSet)` |  |
| `explicit operator long(SmallIndexSet)` |  |
| `explicit operator ulong(SmallIndexSet)` |  |
| `explicit operator SmallIndexSet(int)` |  |
| `explicit operator SmallIndexSet(ulong)` |  |
| `operator !=(SmallIndexSet, SmallIndexSet)` | Value-inequality operator. |

## `TextComposerLib.Structures.Lists`

### Array2DAsReadOnlyList<T>

```csharp
public class Array2DAsReadOnlyList<T> : IReadOnlyList<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
```

A read-only list view over selected cells of a 2D array. Each view index is mapped to a (row, column) pair by `IndexToIndexPairMap` .

**Properties**

| Signature | Description |
| --- | --- |
| `public T[,] BaseArray { get; }` | The underlying 2D array. |
| `public int Count { get; }` | The number of cells visible through this view. |
| `public Func<int, Pair<int>> IndexToIndexPairMap { get; }` | The function mapping each view index to its (row, column) pair in the base array. |
| `public T Item { get; }` |  |

**Methods**

```csharp
public IEnumerator<T> GetEnumerator()
```
Enumerates the visible cells in view-index order.

### Array2DAsReadOnlyList<TIn, TOut>

```csharp
public class Array2DAsReadOnlyList<TIn, TOut> : IReadOnlyList<TOut>, IReadOnlyCollection<TOut>, IEnumerable<TOut>, IEnumerable
```

A read-only list view over selected cells of a 2D array, with an item-mapping function applied to each cell. Each view index is mapped to a (row, column) pair by `IndexToIndexPairMap` and the cell value is transformed by `ItemMap` .

**Properties**

| Signature | Description |
| --- | --- |
| `public TIn[,] BaseArray { get; }` | The underlying 2D array. |
| `public int Count { get; }` | The number of cells visible through this view. |
| `public Func<int, Pair<int>> IndexToIndexPairMap { get; }` | The function mapping each view index to its (row, column) pair in the base array. |
| `public TOut Item { get; }` |  |
| `public Func<TIn, TOut> ItemMap { get; }` | The function transforming each selected cell value into a view item. |

**Methods**

```csharp
public IEnumerator<TOut> GetEnumerator()
```
Enumerates the mapped items of the visible cells in view-index order.

### BijectiveList<TKey, TValue>

```csharp
public class BijectiveList<TKey, TValue> : IReadOnlyList<TValue>, IReadOnlyCollection<TValue>, IEnumerable<TValue>, IEnumerable
```

A read-only list wrapper in which each value maps to a unique key through the `ValueToKeyMap` function, giving O(1) key- and value-based lookups.

**Constructors**

```csharp
public BijectiveList`2(IReadOnlyList<TValue> valueList, Func<TValue, TKey> valueToKeyMap)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of values in the list. |
| `public TValue Item { get; }` |  |
| `public IEnumerable<TKey> Keys { get; }` | The keys of the values in the list. |
| `public IEnumerable<TValue> Values { get; }` | The values in the list. |
| `public Func<TValue, TKey> ValueToKeyMap { get; }` | The function mapping each value to its unique key. |

**Methods**

```csharp
public bool ContainsIndex(int index)
```
Determines whether the given position is within the list.

```csharp
public bool ContainsKey(TKey key)
```

```csharp
public bool ContainsValue(TValue value)
```

```csharp
public IEnumerator<TValue> GetEnumerator()
```
Enumerates the values in the list.

```csharp
public int GetIndexByKey(TKey key)
```

```csharp
public int GetIndexByValue(TValue value)
```

```csharp
public KeyValuePair<int, TKey> GetIndexKeyByValue(TValue value)
```

```csharp
public KeyValuePair<int, TValue> GetIndexValueByKey(TKey key)
```

```csharp
public TKey GetKeyByIndex(int index)
```
Gets the key of the value at the given position.

```csharp
public TKey GetKeyByValue(TValue value)
```

```csharp
public KeyValuePair<TKey, TValue> GetKeyValueByIndex(int index)
```
Gets the key-value pair at the given position.

```csharp
public TValue GetValueByIndex(int index)
```
Gets the value at the given position.

```csharp
public TValue GetValueByKey(TKey key)
```

```csharp
public Tuple<bool, int> TryGetIndexByKey(TKey key)
```

```csharp
public Tuple<bool, int> TryGetIndexByValue(TValue value)
```

```csharp
public Tuple<bool, int, TKey> TryGetIndexKeyByValue(TValue value)
```

```csharp
public Tuple<bool, int, TValue> TryGetIndexValueByKey(TKey key)
```

```csharp
public Tuple<bool, TKey> TryGetKeyByIndex(int index)
```
Attempts to get the key of the value at the given position.

```csharp
public Tuple<bool, TKey> TryGetKeyByValue(TValue value)
```

```csharp
public Tuple<bool, TKey, TValue> TryGetKeyValueByIndex(int index)
```
Attempts to get the key-value pair at the given position.

```csharp
public Tuple<bool, TValue> TryGetValueByIndex(int index)
```
Attempts to get the value at the given position.

```csharp
public Tuple<bool, TValue> TryGetValueByKey(TKey key)
```

### ItemAsReadOnlyList<T>

```csharp
public struct ItemAsReadOnlyList<T> : IReadOnlyList<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
```

A read-only list wrapping a single value, with a count of 1.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | Always 1. |
| `public T Item { get; }` |  |
| `public T Value { get; }` | The single wrapped value. |

**Methods**

```csharp
public IEnumerator<T> GetEnumerator()
```
Enumerates the single wrapped value.

### ItemsPairAsReadOnlyList<T>

```csharp
public struct ItemsPairAsReadOnlyList<T> : IReadOnlyList<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
```

A read-only list wrapping two values, with a count of 2.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | Always 2. |
| `public T Item { get; }` |  |
| `public T Value1 { get; }` | The first wrapped value (index 0). |
| `public T Value2 { get; }` | The second wrapped value (index 1). |

**Methods**

```csharp
public IEnumerator<T> GetEnumerator()
```
Enumerates the two wrapped values.

### KeyValueList<TKey, TValue>

```csharp
public class KeyValueList<TKey, TValue> : IReadOnlyList<TValue>, IReadOnlyCollection<TValue>, IEnumerable<TValue>, IEnumerable
```

An ordered list of key-value pairs with O(1) key-based lookup. Keys must be unique.

**Constructors**

```csharp
public KeyValueList`2()
```
Initializes an empty `KeyValueList<T>` .

```csharp
public KeyValueList`2(int capacity)
```
Initializes an empty `KeyValueList<T>` with the given initial capacity.

```csharp
public KeyValueList`2(IEnumerable<KeyValuePair<TKey, TValue>> keyValuePairs)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of key-value pairs in the list. |
| `public TValue Item { get; set; }` |  |
| `public IReadOnlyList<TKey> Keys { get; }` | The keys in the list, in insertion order. |
| `public IEnumerable<KeyValuePair<TKey, TValue>> KeyValuePairs { get; }` | Enumerates all key-value pairs in the list, in insertion order. |
| `public IReadOnlyList<TValue> Values { get; }` | The values in the list, in insertion order. |

**Methods**

```csharp
public KeyValueList<TKey, TValue> Append(IEnumerable<KeyValuePair<TKey, TValue>> keyValuePairs)
```

```csharp
public KeyValueList<TKey, TValue> Append(TKey key, TValue value)
```

```csharp
public KeyValueList<TKey, TValue> Clear()
```
Removes all key-value pairs from the list.

```csharp
public bool ContainsIndex(int index)
```
Determines whether the given position is within the list.

```csharp
public bool ContainsKey(TKey key)
```

```csharp
public IEnumerator<TValue> GetEnumerator()
```
Enumerates the values in the list, in insertion order.

```csharp
public int GetIndexByKey(TKey key)
```

```csharp
public KeyValuePair<int, TValue> GetIndexValueByKey(TKey key)
```

```csharp
public TKey GetKeyByIndex(int index)
```
Gets the key stored at the given position.

```csharp
public KeyValuePair<TKey, TValue> GetKeyValueByIndex(int index)
```
Gets the key-value pair stored at the given position.

```csharp
public TValue GetValueByIndex(int index)
```
Gets the value stored at the given position.

```csharp
public TValue GetValueByKey(TKey key)
```

```csharp
public bool RemoveByIndex(int index)
```
Removes the key-value pair at the given position and re-indexes the remaining keys.

```csharp
public bool RemoveByKey(TKey key)
```

```csharp
public bool TryGetIndex(TKey key, int out index)
```

```csharp
public bool TryGetIndexValue(TKey key, int out index, TValue out value)
```

```csharp
public bool TryGetValue(TKey key, TValue out value)
```

### SparseList<T>

```csharp
public class SparseList<T> : IReadOnlyList<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
```

A list that stores only non-default values in a sorted index dictionary. Unset positions read as `DefaultValue` ; `Count` is the logical length.

**Constructors**

```csharp
public SparseList`1(T defaultValue)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The logical length of the list (high-water mark); it grows when writing past the end. |
| `public T DefaultValue { get; }` | The value returned for positions that have not been set. Never null. |
| `public int FirstIndex { get; }` | The smallest stored index, or -1 when the list stores no entries. |
| `public IEnumerable<KeyValuePair<int, T>> IndexItemPairs { get; }` | The stored (index, value) entries, in index order. |
| `public KeyCollection<int, T> Indices { get; }` | The sorted indices of the stored (non-default) entries. |
| `public T Item { get; set; }` |  |
| `public ValueCollection<int, T> Items { get; }` | The stored (non-default) values, in index order. |
| `public int LastIndex { get; }` | The largest stored index, or -1 when the list stores no entries. |
| `public int SparseCount { get; }` | The number of stored (non-default) entries. |

**Methods**

```csharp
public void Add(T value)
```

```csharp
public void Clear()
```
Removes all stored entries and resets `Count` to zero.

```csharp
public IEnumerator<T> GetEnumerator()
```
Enumerates all logical items from index 0 to `Count` - 1, filling gaps with `DefaultValue` .

```csharp
public int ResetCount()
```
Shrinks `Count` to one past the largest stored index (or 0 when empty).

## `TextComposerLib.Structures.Queues`

### PriorityQueue<TPriority, TValue>

```csharp
public class PriorityQueue<TPriority, TValue> : ICollection<KeyValuePair<TPriority, TValue>>, IEnumerable<KeyValuePair<TPriority, TValue>>, IEnumerable
```

Priority queue based on binary heap, Elements with minimum priority dequeued first

**Constructors**

```csharp
public PriorityQueue`2()
```
Initializes a new instance of priority queue with default initial capacity and default priority comparer

```csharp
public PriorityQueue`2(int capacity)
```
Initializes a new instance of priority queue with specified initial capacity and default priority comparer

```csharp
public PriorityQueue`2(IComparer<TPriority> comparer)
```

```csharp
public PriorityQueue`2(IEnumerable<KeyValuePair<TPriority, TValue>> data)
```

```csharp
public PriorityQueue`2(int capacity, IComparer<TPriority> comparer)
```

```csharp
public PriorityQueue`2(IEnumerable<KeyValuePair<TPriority, TValue>> data, IComparer<TPriority> comparer)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | Gets number of elements in the priority queue |
| `public bool IsEmpty { get; }` | Gets whether priority queue is empty |
| `public bool IsReadOnly { get; }` | Gets a value indicating whether the collection is read-only. |

**Methods**

```csharp
public void Add(KeyValuePair<TPriority, TValue> item)
```

```csharp
public void Clear()
```
Clears the collection

```csharp
public bool Contains(KeyValuePair<TPriority, TValue> item)
```

```csharp
public void CopyTo(KeyValuePair<TPriority, TValue>[] array, int arrayIndex)
```

```csharp
public KeyValuePair<TPriority, TValue> Dequeue()
```
Dequeues element with minimum priority and return its priority and value as `KeyValuePair<T>`

```csharp
public TValue DequeueValue()
```
Dequeues element with minimum priority and return its value

```csharp
public void Enqueue(TPriority priority, TValue value)
```

```csharp
public IEnumerator<KeyValuePair<TPriority, TValue>> GetEnumerator()
```
Returns an enumerator that iterates through the collection.

```csharp
public static PriorityQueue<TPriority, TValue> MergeQueues(PriorityQueue<TPriority, TValue> pq1, PriorityQueue<TPriority, TValue> pq2)
```

```csharp
public static PriorityQueue<TPriority, TValue> MergeQueues(PriorityQueue<TPriority, TValue> pq1, PriorityQueue<TPriority, TValue> pq2, IComparer<TPriority> comparer)
```

```csharp
public KeyValuePair<TPriority, TValue> Peek()
```
Returns priority and value of the element with minimun priority, without removing it from the queue

```csharp
public TValue PeekValue()
```
Returns value of the element with minimun priority, without removing it from the queue

```csharp
public bool Remove(KeyValuePair<TPriority, TValue> item)
```

### SetQueue<T>

```csharp
public class SetQueue<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
```

A FIFO queue that silently ignores values already waiting in the queue. Once a value is dequeued it may be enqueued again.

**Constructors**

```csharp
public SetQueue`1()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of values currently in the queue. |
| `public bool IsEmpty { get; }` | True when the queue holds no values. |

**Methods**

```csharp
public SetQueue<T> Clear()
```
Removes all values from the queue and its duplicate-tracking set.

```csharp
public T Dequeue()
```
Removes and returns the value at the front of the queue, also removing it from the duplicate-tracking set so it can be enqueued again.

```csharp
public SetQueue<T> Enqueue(T value)
```

```csharp
public IEnumerator<T> GetEnumerator()
```
Enumerates the queued values in FIFO order.

```csharp
public T Peek()
```
Returns the value at the front of the queue without removing it.

## `TextComposerLib.Structures.SubArray`

### SubArray<T>

```csharp
public class SubArray<T> : IReadOnlyList<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
```

This class represents a sub-array of a 1D base array. The sub-array is specified by a first and last index of the base array. The sub-array can be in reverse order by making the last index less than the first index.

**Constructors**

```csharp
public SubArray`1(T[] baseArray, int baseFirstIndex, int baseLastIndex)
```

```csharp
public SubArray`1(T[] baseArray, bool isReversed, int baseIndex1, int baseIndex2)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public T[] BaseArray { get; }` | The base array of this sub-array |
| `public int BaseArrayFirstIndex { get; }` | The first index of the base array correspondent to the zero index of this sub-array |
| `public int BaseArrayLargerIndex { get; }` | The larger index of the base array. If the sub-array is in the reverse order this will equal BaseArrayFirstIndex |
| `public int BaseArrayLastIndex { get; }` | The last index of the base array corresponding to the max index of the sub-array |
| `public int BaseArraySmallerIndex { get; }` | The smaller index of the base array. If the sub-array is in the reverse order this will equal BaseArrayLastIndex |
| `public int Count { get; }` | The number of items in this sub-array |
| `public T FirstItem { get; }` | The first item of this sub-array |
| `public bool IsReversed { get; set; }` | Defines the order of the sub-array relative to the base array |
| `public T Item { get; set; }` |  |
| `public int LastIndex { get; }` | The last index in this sub-array |
| `public T LastItem { get; }` | The last item of this sub-array |

**Methods**

```csharp
public int BaseIndexToSubIndex(int baseIndex)
```
Get the sub-array index corresponding to the given base array index without performing any boundary checks

```csharp
public IEnumerator<T> GetEnumerator()
```
Enumerate the items of this sub-array in their sub-array order (reversed order relative to the base array when IsReversed is true)

```csharp
public SubArray<T> GetSubArray(int firstIndex, int lastIndex)
```
Given two indices of this sub-array this methods converts them into base array indices and create a new sub-array based on them

```csharp
public SubArray<T> GetSubArray(bool isReverse, int index1, int index2)
```
Given two indices of this sub-array this methods converts them into base array indices and create a new sub-array based on them

```csharp
public SubArray<T> ResetBaseLimits(int baseFirstIndex, int baseLastIndex)
```
Reset the first and last base array indices of this sub-array. The order is defined implicitly from the two arguments. If the two index arguments are equal the current order is preserved

```csharp
public SubArray<T> ResetBaseLimits(T[] baseArray, bool isReversed, int baseIndex1, int baseIndex2)
```

```csharp
public int SubIndexToBaseIndex(int subIndex)
```
Get the base array index corresponding to the given sub-array index without performing any boundary checks

### SubArrayUtils

```csharp
public class SubArrayUtils
```

Helper methods for creating `SubArray<T>` views over base arrays.

**Methods** (extension methods)

```csharp
public SubArray<T> GetSubArray<T>(this T[] baseArray, bool isReversed = false)
```

```csharp
public SubArray<T> GetSubArray<T>(this T[] baseArray, int baseFirstIndex, int baseLastIndex)
```

```csharp
public SubArray<T> GetSubArray<T>(this T[] baseArray, bool isReversed, int baseIndex)
```

```csharp
public SubArray<T> GetSubArray<T>(this T[] baseArray, bool isReversed, int baseIndex1, int baseIndex2)
```

## `TextComposerLib.Structures.Tuples`

### Hexad<T>

```csharp
public class Hexad<T> : IHexad<T>, IEquatable<Hexad<T>>
```

This structure represents an immutable hexad of items of the same type

**Constructors**

```csharp
public Hexad`1(T item1, T item2, T item3, T item4, T item5, T item6)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public T Item1 { get; }` | The first item of the hexad. |
| `public T Item2 { get; }` | The second item of the hexad. |
| `public T Item3 { get; }` | The third item of the hexad. |
| `public T Item4 { get; }` | The fourth item of the hexad. |
| `public T Item5 { get; }` | The fifth item of the hexad. |
| `public T Item6 { get; }` | The sixth item of the hexad. |

**Methods**

```csharp
public Hexad<T> <Clone>$()
```

```csharp
public void Deconstruct(T out item1, T out item2, T out item3, T out item4, T out item5, T out item6)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(Hexad<T> other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(Hexad<T>, Hexad<T>)` |  |
| `operator !=(Hexad<T>, Hexad<T>)` |  |

### IHexad<TValue>

```csharp
public interface IHexad<TValue>
```

Read-only covariant interface for a hexad of items of the same type.

**Properties**

| Signature | Description |
| --- | --- |
| `public TValue Item1 { get; }` | The first item of the hexad. |
| `public TValue Item2 { get; }` | The second item of the hexad. |
| `public TValue Item3 { get; }` | The third item of the hexad. |
| `public TValue Item4 { get; }` | The fourth item of the hexad. |
| `public TValue Item5 { get; }` | The fifth item of the hexad. |
| `public TValue Item6 { get; }` | The sixth item of the hexad. |

### IInt32IndexedValue<T>

```csharp
public interface IInt32IndexedValue<T>
```

Read-only covariant interface for a value paired with a 32-bit integer index.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Index { get; }` | The index of the value. |
| `public T Value { get; }` | The value stored at the index. |

### IndexPair

```csharp
public struct IndexPair : IPair<int>, IEquatable<IPair<int>>, IEquatable<IndexPair>, IComparable<IPair<int>>, IComparable<IndexPair>
```

A readonly pair of non-negative integer indices. Comparison and equality are lexicographic on (Index1, Index2).

**Properties**

| Signature | Description |
| --- | --- |
| `public int Index1 { get; }` | The first index of the pair. |
| `public int Index2 { get; }` | The second index of the pair. |
| `public bool IsSymmetric { get; }` | True when both indices of the pair are equal. |
| `public int Item1 { get; }` | Alias of `Index1` ; the first item of the pair. |
| `public int Item2 { get; }` | Alias of `Index2` ; the second item of the pair. |

**Methods**

```csharp
public int CompareTo(IPair<int> other)
```

```csharp
public int CompareTo(IndexPair other)
```
Compares this pair with `other` lexicographically on (Index1, Index2).

```csharp
public void Deconstruct(int out index1, int out index2)
```

```csharp
public bool Equals(IndexPair other)
```
Indicates whether this pair has the same indices as `other` .

```csharp
public bool Equals(IPair<int> other)
```

```csharp
public bool Equals(object obj)
```
Indicates whether `obj` is an IndexPair or IPair<int> with the same indices.

```csharp
public int GetHashCode()
```
Returns a hash code computed from the two indices.

```csharp
public string ToString()
```
Returns a text representation of the form "<i1, i2>".

```csharp
public IndexPair Transpose()
```
Returns the transposed pair (Index2, Index1).

### IndexRange

```csharp
public class IndexRange : IReadOnlyList<int>, IReadOnlyCollection<int>, IEnumerable<int>, IEnumerable, IEquatable<IndexRange>
```

A sealed record representing the inclusive integer index range [Index1, Index2]. It implements `IReadOnlyList<T>` where this[index] = Index1 + index and Count = Index2 - Index1 + 1; the count may be zero or negative when Index1 > Index2, in which case the range is invalid and enumerates no items.

**Constructors**

```csharp
public IndexRange(int index2)
```
Initializes the range [0, index2].

```csharp
public IndexRange(int index1, int index2)
```
Initializes the range [index1, index2].

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of items in the range, computed as Index2 - Index1 + 1. This may be zero or negative when the range is invalid. |
| `public int Index1 { get; }` | The first (inclusive) index of the range. |
| `public int Index2 { get; }` | The second (inclusive) index of the range. |
| `public bool IsCountEven { get; }` | True when the range is valid and its count is even; false for an invalid range. |
| `public bool IsCountOdd { get; }` | True when the range is valid and its count is odd; false for an invalid range. |
| `public bool IsValid { get; }` | True when the range contains at least one index (Count > 0). |
| `public int Item { get; }` |  |

**Methods**

```csharp
public IndexRange <Clone>$()
```

```csharp
public void DecreaseIndex1()
```
Decreases the first index of the range by one and recomputes the count.

```csharp
public void DecreaseIndex2()
```
Decreases the second index of the range by one and recomputes the count.

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(IndexRange other)
```

```csharp
public IEnumerator<int> GetEnumerator()
```
Enumerates the integers Index1 through Index2; an invalid range enumerates no items.

```csharp
public int GetHashCode()
```

```csharp
public IEnumerable<T> GetItems<T>(IReadOnlyList<T> itemList)
```

```csharp
public void IncreaseIndex1()
```
Increases the first index of the range by one and recomputes the count.

```csharp
public void IncreaseIndex2()
```
Increases the second index of the range by one and recomputes the count.

```csharp
public string ToString()
```
Returns a text representation of the range.

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(IndexRange, IndexRange)` |  |
| `operator !=(IndexRange, IndexRange)` |  |

### Int32IndexedFloat64

```csharp
public class Int32IndexedFloat64 : IInt32IndexedValue<double>, IEquatable<Int32IndexedFloat64>
```

An immutable record pairing a 32-bit integer index with a double-precision value, with value equality.

**Constructors**

```csharp
public Int32IndexedFloat64(IInt32IndexedValue<double> indexedValue)
```

```csharp
public Int32IndexedFloat64(int index, double value)
```
Initializes an indexed value from its index and value.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Index { get; }` | The index of the value. |
| `public double Value { get; }` | The value stored at the index. |

**Methods**

```csharp
public Int32IndexedFloat64 <Clone>$()
```

```csharp
public void Deconstruct(int out index, double out value)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(Int32IndexedFloat64 other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(Int32IndexedFloat64, Int32IndexedFloat64)` |  |
| `operator !=(Int32IndexedFloat64, Int32IndexedFloat64)` |  |

### Int32IndexedValue<T>

```csharp
public class Int32IndexedValue<T> : IInt32IndexedValue<T>, IEquatable<Int32IndexedValue<T>>
```

An immutable record pairing a 32-bit integer index with a value of type T, with value equality.

**Constructors**

```csharp
public Int32IndexedValue`1(IInt32IndexedValue<T> indexedValue)
```

```csharp
public Int32IndexedValue`1(int index, T value)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public int Index { get; }` | The index of the value. |
| `public T Value { get; }` | The value stored at the index. |

**Methods**

```csharp
public Int32IndexedValue<T> <Clone>$()
```

```csharp
public void Deconstruct(int out index, T out value)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(Int32IndexedValue<T> other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(Int32IndexedValue<T>, Int32IndexedValue<T>)` |  |
| `operator !=(Int32IndexedValue<T>, Int32IndexedValue<T>)` |  |

### Int32Pair

```csharp
public class Int32Pair : IPair<int>, IComparable<Int32Pair>, IEquatable<Int32Pair>
```

An immutable record pair of 32-bit integers with value equality and lexicographic comparison on (Item1, Item2).

**Constructors**

```csharp
public Int32Pair(IPair<int> pair)
```

```csharp
public Int32Pair(int item1, int item2)
```
Initializes a pair from its two items.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Item1 { get; }` | The first item of the pair. |
| `public int Item2 { get; }` | The second item of the pair. |

**Methods**

```csharp
public Int32Pair <Clone>$()
```

```csharp
public int CompareTo(Int32Pair other)
```
Compares this pair with `other` lexicographically on (Item1, Item2).

```csharp
public void Deconstruct(int out item1, int out item2)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(Int32Pair other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```
Returns a text representation of the pair.

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(Int32Pair, Int32Pair)` |  |
| `operator !=(Int32Pair, Int32Pair)` |  |

### IntegerSign

```csharp
public struct IntegerSign : IComparable<IntegerSign>, IEquatable<IntegerSign>
```

A readonly record struct representing an integer sign restricted to the values -1, 0, and +1. It is comparable, implicitly convertible to int, and supports sign arithmetic (negation, products of a sign with numbers and with other signs).

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsNegative { get; }` | True when the value is -1. |
| `public bool IsNotNegative { get; }` | True when the value is 0 or +1. |
| `public bool IsNotPositive { get; }` | True when the value is 0 or -1. |
| `public bool IsNotZero { get; }` | True when the value is not 0, i.e. it is +1 or -1. |
| `public bool IsPositive { get; }` | True when the value is +1. |
| `public bool IsZero { get; }` | True when the value is 0. |
| `public static IntegerSign Negative { get; }` | The negative sign (-1). |
| `public static IntegerSign Positive { get; }` | The positive sign (+1). |
| `public int Value { get; }` | The underlying integer value of the sign: -1, 0, or 1. |
| `public static IntegerSign Zero { get; }` | The zero sign (0). |

**Methods**

```csharp
public int CompareTo(IntegerSign other)
```
Compares this sign with `other` by their underlying values.

```csharp
public static IntegerSign CreateFromInt32(int signValue)
```
Maps any 32-bit integer to its matching sign: positive for values > 0, negative for values < 0, and zero for 0.

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(IntegerSign other)
```

```csharp
public int GetHashCode()
```

```csharp
public IntegerSign GetNegative()
```
Returns the negation of this sign (Positive becomes Negative, Negative becomes Positive, Zero stays Zero).

```csharp
public IntegerSign Power(int powerValue)
```
Raises this sign to the given integer power: Positive always yields Positive, Negative yields Positive for even powers and Negative for odd powers, and Zero yields Zero for positive powers.

```csharp
public float ToFloat32()
```
Converts this sign to a single-precision number (-1, 0, or 1).

```csharp
public double ToFloat64()
```
Converts this sign to a double-precision number (-1, 0, or 1).

```csharp
public int ToInt32()
```
Converts this sign to a 32-bit integer (-1, 0, or 1).

```csharp
public long ToInt64()
```
Converts this sign to a 64-bit integer (-1, 0, or 1).

```csharp
public string ToString()
```
Returns the underlying value of the sign as text.

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(IntegerSign, IntegerSign)` |  |
| `implicit operator int(IntegerSign)` |  |
| `operator !=(IntegerSign, IntegerSign)` |  |

### IPair<TValue>

```csharp
public interface IPair<TValue>
```

Read-only covariant interface for a pair of items of the same type.

**Properties**

| Signature | Description |
| --- | --- |
| `public TValue Item1 { get; }` | The first item of the pair. |
| `public TValue Item2 { get; }` | The second item of the pair. |

### IPair2D<TValue>

```csharp
public interface IPair2D<TValue>
```

Read-only covariant interface for four items of the same type arranged as a 2x2 grid. The first digit of each item name is the row and the second is the column.

**Properties**

| Signature | Description |
| --- | --- |
| `public TValue Item11 { get; }` | The item at row 1, column 1 of the 2x2 grid. |
| `public TValue Item12 { get; }` | The item at row 1, column 2 of the 2x2 grid. |
| `public TValue Item21 { get; }` | The item at row 2, column 1 of the 2x2 grid. |
| `public TValue Item22 { get; }` | The item at row 2, column 2 of the 2x2 grid. |

### IQuad<TValue>

```csharp
public interface IQuad<TValue>
```

Read-only covariant interface for a quad of items of the same type.

**Properties**

| Signature | Description |
| --- | --- |
| `public TValue Item1 { get; }` | The first item of the quad. |
| `public TValue Item2 { get; }` | The second item of the quad. |
| `public TValue Item3 { get; }` | The third item of the quad. |
| `public TValue Item4 { get; }` | The fourth item of the quad. |

### IQuint<TValue>

```csharp
public interface IQuint<TValue>
```

Read-only covariant interface for a quint of items of the same type.

**Properties**

| Signature | Description |
| --- | --- |
| `public TValue Item1 { get; }` | The first item of the quint. |
| `public TValue Item2 { get; }` | The second item of the quint. |
| `public TValue Item3 { get; }` | The third item of the quint. |
| `public TValue Item4 { get; }` | The fourth item of the quint. |
| `public TValue Item5 { get; }` | The fifth item of the quint. |

### ITriplet<TValue>

```csharp
public interface ITriplet<TValue>
```

Read-only covariant interface for a triplet of items of the same type.

**Properties**

| Signature | Description |
| --- | --- |
| `public TValue Item1 { get; }` | The first item of the triplet. |
| `public TValue Item2 { get; }` | The second item of the triplet. |
| `public TValue Item3 { get; }` | The third item of the triplet. |

### IUInt64IndexedValue<T>

```csharp
public interface IUInt64IndexedValue<T>
```

Read-only covariant interface for a value paired with a 64-bit unsigned integer index.

**Properties**

| Signature | Description |
| --- | --- |
| `public ulong Index { get; }` | The index of the value. |
| `public T Value { get; }` | The value stored at the index. |

### MutablePair<T>

```csharp
public class MutablePair<T> : IPair<T>
```

This class represents a mutable pair of items of the same type

**Constructors**

```csharp
public MutablePair`1()
```
Initializes an empty mutable pair with both items set to their default value.

```csharp
public MutablePair`1(T firstItem)
```

```csharp
public MutablePair`1(IPair<T> pair)
```

```csharp
public MutablePair`1(Tuple<T, T> tuple)
```

```csharp
public MutablePair`1(T firstItem, T secondItem)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public T Item1 { get; set; }` | The first item of the pair. |
| `public T Item2 { get; set; }` | The second item of the pair. |

**Methods**

```csharp
public MutablePair<T> GetCopy()
```
Returns a shallow copy of this pair.

```csharp
public MutablePair<T> NextPair(T nextItem)
```

```csharp
public MutablePair<T> PreviousPair(T previousItem)
```

```csharp
public MutablePair<T> SwapItems()
```
Updates this pair to contain (this.Item2, this.Item1)

```csharp
public string ToString()
```
Returns a multi-line text representation of the pair.

### Pair<T>

```csharp
public class Pair<T> : IPair<T>, IEquatable<Pair<T>>
```

This structure represents an immutable pair of items of the same type

**Constructors**

```csharp
public Pair`1(IPair<T> pair)
```

```csharp
public Pair`1(T item1, T item2)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public T Item1 { get; }` | The first item of the pair. |
| `public T Item2 { get; }` | The second item of the pair. |

**Methods**

```csharp
public Pair<T> <Clone>$()
```

```csharp
public void Deconstruct(T out item1, T out item2)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(Pair<T> other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(Pair<T>, Pair<T>)` |  |
| `implicit operator Pair<T>(ValueTuple<T, T>)` |  |
| `operator !=(Pair<T>, Pair<T>)` |  |

### Pair2D<T>

```csharp
public class Pair2D<T> : IPair2D<T>, IEquatable<Pair2D<T>>
```

An immutable record of four items of the same type arranged as a 2x2 grid. The first digit of each item name is the row and the second is the column.

**Constructors**

```csharp
public Pair2D`1(T item11, T item12, T item21, T item22)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public T Item11 { get; }` | The item at row 1, column 1 of the 2x2 grid. |
| `public T Item12 { get; }` | The item at row 1, column 2 of the 2x2 grid. |
| `public T Item21 { get; }` | The item at row 2, column 1 of the 2x2 grid. |
| `public T Item22 { get; }` | The item at row 2, column 2 of the 2x2 grid. |

**Methods**

```csharp
public Pair2D<T> <Clone>$()
```

```csharp
public void Deconstruct(T out item11, T out item12, T out item21, T out item22)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(Pair2D<T> other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(Pair2D<T>, Pair2D<T>)` |  |
| `operator !=(Pair2D<T>, Pair2D<T>)` |  |

### Quad<T>

```csharp
public class Quad<T> : IQuad<T>, IEquatable<Quad<T>>
```

This structure represents an immutable quad of items of the same type

**Constructors**

```csharp
public Quad`1(T item1, T item2, T item3, T item4)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public T Item1 { get; }` | The first item of the quad. |
| `public T Item2 { get; }` | The second item of the quad. |
| `public T Item3 { get; }` | The third item of the quad. |
| `public T Item4 { get; }` | The fourth item of the quad. |

**Methods**

```csharp
public Quad<T> <Clone>$()
```

```csharp
public void Deconstruct(T out item1, T out item2, T out item3, T out item4)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(Quad<T> other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(Quad<T>, Quad<T>)` |  |
| `operator !=(Quad<T>, Quad<T>)` |  |

### Quint<T>

```csharp
public class Quint<T> : IQuint<T>, IEquatable<Quint<T>>
```

This structure represents an immutable quint of items of the same type

**Constructors**

```csharp
public Quint`1(T item1, T item2, T item3, T item4, T item5)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public T Item1 { get; }` | The first item of the quint. |
| `public T Item2 { get; }` | The second item of the quint. |
| `public T Item3 { get; }` | The third item of the quint. |
| `public T Item4 { get; }` | The fourth item of the quint. |
| `public T Item5 { get; }` | The fifth item of the quint. |

**Methods**

```csharp
public Quint<T> <Clone>$()
```

```csharp
public void Deconstruct(T out item1, T out item2, T out item3, T out item4, T out item5)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(Quint<T> other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(Quint<T>, Quint<T>)` |  |
| `operator !=(Quint<T>, Quint<T>)` |  |

### Triplet<T>

```csharp
public class Triplet<T> : ITriplet<T>, IEquatable<Triplet<T>>
```

This structure represents an immutable triplet of items of the same type

**Constructors**

```csharp
public Triplet`1(T item1, T item2, T item3)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public T Item1 { get; }` | The first item of the triplet. |
| `public T Item2 { get; }` | The second item of the triplet. |
| `public T Item3 { get; }` | The third item of the triplet. |

**Methods**

```csharp
public Triplet<T> <Clone>$()
```

```csharp
public void Deconstruct(T out item1, T out item2, T out item3)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(Triplet<T> other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(Triplet<T>, Triplet<T>)` |  |
| `operator !=(Triplet<T>, Triplet<T>)` |  |

### TupleUtils

```csharp
public class TupleUtils
```

Extension and static utility methods for tuples of two to six items (pairs, triplets, quads, quints, and hexads) and for sequences of System.Tuple items.

**Methods** (extension methods)

```csharp
public T GetItem<T>(this IPair<T> pair, int index)
```

```csharp
public T GetItem<T>(this ITriplet<T> triplet, int index)
```

```csharp
public T GetItem<T>(this IQuad<T> quad, int index)
```

```csharp
public T GetItem<T>(this IQuint<T> quint, int index)
```

```csharp
public T GetItem<T>(this IHexad<T> hexad, int index)
```

```csharp
public T[] GetItemArray<T>(this IPair<T> pair)
```

```csharp
public T[] GetItemArray<T>(this ITriplet<T> triplet)
```

```csharp
public T[] GetItemArray<T>(this IQuad<T> quad)
```

```csharp
public T[] GetItemArray<T>(this IQuint<T> quint)
```

```csharp
public T[] GetItemArray<T>(this IHexad<T> hexad)
```

```csharp
public Hexad<T> GetItemHexad<T>(this IReadOnlyList<T> itemArray, int index)
```

```csharp
public Pair<T> GetItemPair<T>(this IReadOnlyList<T> itemArray, int index)
```

```csharp
public Quad<T> GetItemQuad<T>(this IReadOnlyList<T> itemArray, int index)
```

```csharp
public Quint<T> GetItemQuint<T>(this IReadOnlyList<T> itemArray, int index)
```

```csharp
public IEnumerable<T> GetItems<T>(this IPair<T> pair)
```

```csharp
public IEnumerable<T> GetItems<T>(this ITriplet<T> triplet)
```

```csharp
public IEnumerable<T> GetItems<T>(this IQuad<T> quad)
```

```csharp
public IEnumerable<T> GetItems<T>(this IQuint<T> quint)
```

```csharp
public IEnumerable<T> GetItems<T>(this IHexad<T> hexad)
```

```csharp
public Triplet<T> GetItemTriplet<T>(this IReadOnlyList<T> itemArray, int index)
```

```csharp
public Pair<T> GetPair_1<T>(this IPair2D<T> pair2D)
```

```csharp
public Pair<T> GetPair_2<T>(this IPair2D<T> pair2D)
```

```csharp
public Pair<T> GetPair1_<T>(this IPair2D<T> pair2D)
```

```csharp
public Pair<T> GetPair2_<T>(this IPair2D<T> pair2D)
```

```csharp
public IEnumerable<Pair<T>> GetPairsChain<T>(this IEnumerable<T> itemsList)
```

```csharp
public IEnumerable<Pair<T>> GetPairsSequence<T>(this IEnumerable<T> itemsList)
```

```csharp
public T2 LeftFoldItems<T, T2>(this IPair<T> pair, T2 initialValue, Func<T2, T, T2> itemMapping)
```

```csharp
public T2 LeftFoldItems<T, T2>(this ITriplet<T> triplet, T2 initialValue, Func<T2, T, T2> itemMapping)
```

```csharp
public T2 LeftFoldItems<T, T2>(this IQuad<T> quad, T2 initialValue, Func<T2, T, T2> itemMapping)
```

```csharp
public T LeftReduceItems<T>(this ITriplet<T> triplet, Func<T, T, T> itemMapping)
```

```csharp
public T LeftReduceItems<T>(this IQuad<T> quad, Func<T, T, T> itemMapping)
```

```csharp
public IEnumerable<T2> LeftScanItems<T, T2>(this IPair<T> pair, T2 initialValue, Func<T2, T, T2> itemMapping)
```

```csharp
public IEnumerable<T2> LeftScanItems<T, T2>(this ITriplet<T> triplet, T2 initialValue, Func<T2, T, T2> itemMapping)
```

```csharp
public IEnumerable<T2> LeftScanItems<T, T2>(this IQuad<T> quad, T2 initialValue, Func<T2, T, T2> itemMapping)
```

```csharp
public IEnumerable<Tuple<T3, T2>> MapItem1<T1, T2, T3>(this IEnumerable<Tuple<T1, T2>> tupleList, Func<T1, T3> itemMapping)
```

```csharp
public IEnumerable<Tuple<T3, T2>> MapItem1<T1, T2, T3>(this IEnumerable<Tuple<T1, T2>> tupleList, Func<T1, T2, T3> itemMapping)
```

```csharp
public IEnumerable<Tuple<T1, T3>> MapItem2<T1, T2, T3>(this IEnumerable<Tuple<T1, T2>> tupleList, Func<T2, T3> itemMapping)
```

```csharp
public IEnumerable<Tuple<T1, T3>> MapItem2<T1, T2, T3>(this IEnumerable<Tuple<T1, T2>> tupleList, Func<T1, T2, T3> itemMapping)
```

```csharp
public Pair<T2> MapItems<T, T2>(this IPair<T> pair, Func<T, T2> itemMapping)
```

```csharp
public Pair<T2> MapItems<T, T2>(this IPair<T> pair, Func<int, T, T2> itemMapping)
```

```csharp
public Triplet<T2> MapItems<T, T2>(this ITriplet<T> triplet, Func<T, T2> itemMapping)
```

```csharp
public Triplet<T2> MapItems<T, T2>(this ITriplet<T> triplet, Func<int, T, T2> itemMapping)
```

```csharp
public Quad<T2> MapItems<T, T2>(this IQuad<T> quad, Func<T, T2> itemMapping)
```

```csharp
public Quad<T2> MapItems<T, T2>(this IQuad<T> quad, Func<int, T, T2> itemMapping)
```

```csharp
public IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<IPair<T>> tupleList, Func<T, T, T2> itemMapping)
```

```csharp
public IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<ITriplet<T>> tupleList, Func<T, T, T, T2> itemMapping)
```

```csharp
public IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<IQuad<T>> tupleList, Func<T, T, T, T, T2> itemMapping)
```

```csharp
public IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<IQuint<T>> tupleList, Func<T, T, T, T, T, T2> itemMapping)
```

```csharp
public IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<IHexad<T>> tupleList, Func<T, T, T, T, T, T, T2> itemMapping)
```

```csharp
public T Max<T>(this IPair<T> pair)
```

```csharp
public T Max<T>(this ITriplet<T> triplet)
```

```csharp
public T Max<T>(this IQuad<T> quad)
```

```csharp
public T Max<T>(this IQuint<T> quint)
```

```csharp
public T Max<T>(this IHexad<T> hexad)
```

```csharp
public T Min<T>(this IPair<T> pair)
```

```csharp
public T Min<T>(this ITriplet<T> triplet)
```

```csharp
public T Min<T>(this IQuad<T> quad)
```

```csharp
public T Min<T>(this IQuint<T> quint)
```

```csharp
public T Min<T>(this IHexad<T> hexad)
```

```csharp
public int Mod(this int a, int b)
```
Find the modulus of a over b assuming b is a positive integer See this for more details: https://blogs.msdn.microsoft.com/ericlippert/2011/12/05/whats-the-difference-remainder-vs-modulus/

```csharp
public long Mod(this long m, long n)
```
Computes the modulus of m over n, always returning a non-negative result for a positive divisor.

```csharp
public Pair<T> NextPair<T>(this IPair<T> pair, T nextItem)
```

```csharp
public Quad<T> NextQuad<T>(this IQuad<T> quad, T nextItem)
```

```csharp
public Triplet<T> NextTriplet<T>(this ITriplet<T> triplet, T nextItem)
```

```csharp
public Pair<T> PreviousPair<T>(this IPair<T> pair, T previousItem)
```

```csharp
public Quad<T> PreviousQuad<T>(this IQuad<T> quad, T previousItem)
```

```csharp
public Triplet<T> PreviousTriplet<T>(this ITriplet<T> triplet, T previousItem)
```

```csharp
public T2 ReduceItems<T, T2>(this IPair<T> pair, Func<T, T, T2> itemMapping)
```

```csharp
public T2 ReduceItems<T, T2>(this ITriplet<T> triplet, Func<T, T, T, T2> itemMapping)
```

```csharp
public T2 ReduceItems<T, T2>(this IQuad<T> quad, Func<T, T, T, T, T2> itemMapping)
```

```csharp
public Pair<T> ReverseItems<T>(this IPair<T> pair)
```

```csharp
public Triplet<T> ReverseItems<T>(this ITriplet<T> triplet)
```

```csharp
public Quad<T> ReverseItems<T>(this IQuad<T> quad)
```

```csharp
public Quint<T> ReverseItems<T>(this IQuint<T> quint)
```

```csharp
public Hexad<T> ReverseItems<T>(this IHexad<T> hexad)
```

```csharp
public T2 RightFoldItems<T, T2>(this IPair<T> pair, T2 initialValue, Func<T, T2, T2> itemMapping)
```

```csharp
public T2 RightFoldItems<T, T2>(this ITriplet<T> triplet, T2 initialValue, Func<T, T2, T2> itemMapping)
```

```csharp
public T2 RightFoldItems<T, T2>(this IQuad<T> quad, T2 initialValue, Func<T, T2, T2> itemMapping)
```

```csharp
public T RightReduceItems<T>(this ITriplet<T> triplet, Func<T, T, T> itemMapping)
```

```csharp
public T RightReduceItems<T>(this IQuad<T> quad, Func<T, T, T> itemMapping)
```

```csharp
public IEnumerable<T2> RightScanItems<T, T2>(this IPair<T> pair, T2 initialValue, Func<T, T2, T2> itemMapping)
```

```csharp
public IEnumerable<T2> RightScanItems<T, T2>(this ITriplet<T> triplet, T2 initialValue, Func<T, T2, T2> itemMapping)
```

```csharp
public IEnumerable<T2> RightScanItems<T, T2>(this IQuad<T> quad, T2 initialValue, Func<T, T2, T2> itemMapping)
```

```csharp
public Triplet<T> RotateBackward<T>(this ITriplet<T> triplet)
```

```csharp
public Quad<T> RotateBackward<T>(this IQuad<T> quad)
```

```csharp
public Triplet<T> RotateForward<T>(this ITriplet<T> triplet)
```

```csharp
public Quad<T> RotateForward<T>(this IQuad<T> quad)
```

```csharp
public Pair<T> SortItems<T>(this IPair<T> pair)
```

```csharp
public Triplet<T> SortItems<T>(this ITriplet<T> triplet)
```

```csharp
public Quad<T> SortItems<T>(this IQuad<T> quad)
```

```csharp
public Quint<T> SortItems<T>(this IQuint<T> quint)
```

```csharp
public Hexad<T> SortItems<T>(this IHexad<T> hexad)
```

```csharp
public static Pair<T> SortItems<T>(T item1, T item2)
```

```csharp
public IEnumerable<Tuple<T2, T1>> SwapItem12<T1, T2>(this IEnumerable<Tuple<T1, T2>> tupleList)
```

```csharp
public Pair<T> SwapItems<T>(this IPair<T> pair)
```

```csharp
public Pair<T> ToPair<T>(this IPair<T> pair)
```

```csharp
public IPair<T> ToPair<T>(this Tuple<T, T> tuple)
```

```csharp
public Pair2D<T> ToPair2D<T>(this IPair2D<T> pair2D)
```

```csharp
public Quad<T> ToQuad<T>(this IQuad<T> quad)
```

```csharp
public IQuad<T> ToQuad<T>(this Tuple<T, T, T, T> tuple)
```

```csharp
public string ToText<T>(this IPair<T> pair)
```

```csharp
public string ToText<T>(this ITriplet<T> triplet)
```

```csharp
public string ToText<T>(this IQuad<T> quad)
```

```csharp
public Triplet<T> ToTriplet<T>(this ITriplet<T> triplet)
```

```csharp
public ITriplet<T> ToTriplet<T>(this Tuple<T, T, T> tuple)
```

```csharp
public Tuple<T, T> ToTuple<T>(this IPair<T> pair)
```

```csharp
public Tuple<T, T, T> ToTuple<T>(this ITriplet<T> triplet)
```

```csharp
public Tuple<T, T, T, T> ToTuple<T>(this IQuad<T> quad)
```

### UInt32Pair

```csharp
public class UInt32Pair : IPair<uint>, IComparable<UInt32Pair>, IEquatable<UInt32Pair>
```

An immutable record pair of unsigned 32-bit integers with value equality and lexicographic comparison on (Item1, Item2).

**Constructors**

```csharp
public UInt32Pair(IPair<uint> pair)
```

```csharp
public UInt32Pair(uint item1, uint item2)
```
Initializes a pair from its two items.

**Properties**

| Signature | Description |
| --- | --- |
| `public uint Item1 { get; }` | The first item of the pair. |
| `public uint Item2 { get; }` | The second item of the pair. |

**Methods**

```csharp
public UInt32Pair <Clone>$()
```

```csharp
public int CompareTo(UInt32Pair other)
```
Compares this pair with `other` lexicographically on (Item1, Item2).

```csharp
public void Deconstruct(uint out item1, uint out item2)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(UInt32Pair other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```
Returns a text representation of the pair.

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(UInt32Pair, UInt32Pair)` |  |
| `operator !=(UInt32Pair, UInt32Pair)` |  |

### UInt64IndexedFloat64

```csharp
public class UInt64IndexedFloat64 : IUInt64IndexedValue<double>, IEquatable<UInt64IndexedFloat64>
```

An immutable record pairing a 64-bit unsigned integer index with a double-precision value, with value equality.

**Constructors**

```csharp
public UInt64IndexedFloat64(IUInt64IndexedValue<double> indexedValue)
```

```csharp
public UInt64IndexedFloat64(ulong index, double value)
```
Initializes an indexed value from its index and value.

**Properties**

| Signature | Description |
| --- | --- |
| `public ulong Index { get; }` | The index of the value. |
| `public double Value { get; }` | The value stored at the index. |

**Methods**

```csharp
public UInt64IndexedFloat64 <Clone>$()
```

```csharp
public void Deconstruct(ulong out index, double out value)
```

```csharp
public bool Equals(object obj)
```

```csharp
public bool Equals(UInt64IndexedFloat64 other)
```

```csharp
public int GetHashCode()
```

```csharp
public string ToString()
```

**Operators**

| Operator | Description |
| --- | --- |
| `operator ==(UInt64IndexedFloat64, UInt64IndexedFloat64)` |  |
| `operator !=(UInt64IndexedFloat64, UInt64IndexedFloat64)` |  |

## `TextComposerLib.Text`

### ITextComposer

```csharp
public interface ITextComposer
```

Common interface for text composers: components that build text incrementally and can render it to a string.

**Methods**

```csharp
public void ClearText()
```
Clear all composed text and reset the composer to its initial empty state (configuration such as separators and indentation settings is preserved).

```csharp
public string GenerateText()
```
Render the text composed so far to a string WITHOUT clearing or resetting the composer (non-destructive).

### TextUtils

```csharp
public class TextUtils
```

Text composition utilities: concatenating sequences of texts and items with separators and affixes, and prefixing, suffixing, or mapping the lines and items of texts

**Methods** (extension methods)

```csharp
public static string Concatenate(string[] items)
```
Concatenate the given texts with no separator, for example a, b, c produce "abc"

```csharp
public static string Concatenate<T>(T[] items)
```

```csharp
public string Concatenate(this IEnumerable<string> items)
```

```csharp
public string Concatenate(this IEnumerable<StructuredTextItem> items)
```

```csharp
public string Concatenate<T>(this IEnumerable<T> items)
```

```csharp
public string Concatenate(this IEnumerable<string> items, string separator)
```

```csharp
public string Concatenate(this IEnumerable<StructuredTextItem> items, string separator)
```

```csharp
public string Concatenate<T>(this IEnumerable<T> items, string separator)
```

```csharp
public string Concatenate(this IEnumerable<string> items, string separator, int maxLineLength)
```

```csharp
public string Concatenate(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public string Concatenate(this IEnumerable<StructuredTextItem> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public string Concatenate<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public string Concatenate(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public string Concatenate<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public IEnumerable<string> JoinPairs(this IEnumerable<string> first, IEnumerable<string> second)
```

```csharp
public IEnumerable<string> JoinPairs(this IEnumerable<string> first, IEnumerable<string> second, string separator)
```

```csharp
public IEnumerable<string> JoinPairs(this IEnumerable<string> first, IEnumerable<string> second, string separator, string prefix, string suffix)
```

```csharp
public string MapTextLines(this string text, Func<string, string> mapFunc)
```

```csharp
public IEnumerable<string> PrefixSuffixTextItems(this IEnumerable<string> textItems, string prefixText, string suffixText)
```

```csharp
public IEnumerable<string> PrefixSuffixTextItems(this IEnumerable<string> textItems, char prefixChar, string suffixChar)
```

```csharp
public string PrefixSuffixTextLines(this string text, string prefixText, string suffixText)
```
Wrap each line of the given text with the given prefix and suffix texts, keeping the line breaks

```csharp
public string PrefixSuffixTextLines(this string text, char prefixChar, char suffixChar)
```
Wrap each line of the given text with the given prefix and suffix characters, keeping the line breaks

```csharp
public IEnumerable<string> PrefixTextItems(this IEnumerable<string> textItems, string prefixText)
```

```csharp
public IEnumerable<string> PrefixTextItems(this IEnumerable<string> textItems, char prefixChar)
```

```csharp
public string PrefixTextLines(this string text, string prefixText)
```
Prefix each line of the given text with the given prefix text, keeping the line breaks

```csharp
public string PrefixTextLines(this string text, char prefixChar)
```
Prefix each line of the given text with the given prefix character, keeping the line breaks

```csharp
public IEnumerable<string> SuffixTextItems(this IEnumerable<string> textItems, string suffixText)
```

```csharp
public IEnumerable<string> SuffixTextItems(this IEnumerable<string> textItems, char suffixChar)
```

```csharp
public string SuffixTextLines(this string text, string suffixText)
```
Suffix each line of the given text with the given suffix text, keeping the line breaks

```csharp
public string SuffixTextLines(this string text, char suffixChar)
```
Suffix each line of the given text with the given suffix character, keeping the line breaks

## `TextComposerLib.Text.AsciiDoc`

### AsciiDocComposer

```csharp
public class AsciiDocComposer : TextComposerLib.Text.Linear.LinearTextComposer, ITextComposer
```

A linear text composer with fluent helpers for appending AsciiDoc markup elements (titles, section headings, code blocks, list items, emphasis, rules, etc.) to the composed document

**Constructors**

```csharp
public AsciiDocComposer()
```

**Methods**

```csharp
public AsciiDocComposer Append(string text)
```
Append the given text directly. Hides the base `Append(String)` to return the more derived `AsciiDocComposer` type so the AsciiDoc fluent helpers remain reachable when chaining.

```csharp
public AsciiDocComposer AppendAdmonitionBlock(string admonition, string[] lines)
```
Append an AsciiDoc admonition block: a '[ADMONITION]' attribute line (with the admonition keyword upper-cased) followed by an '====' fenced block containing the given lines. A null or empty lines array emits nothing

```csharp
public AsciiDocComposer AppendAnchor(string id, string reftext = "")
```
Append an AsciiDoc anchor (reference target) line like "[[id,reftext]]" as a full line at a new line. An empty reftext renders just "[[id]]"

```csharp
public AsciiDocComposer AppendAttribute(string name, string value)
```
Append an AsciiDoc document attribute line like ":name: value" as a full line at a new line. An empty value renders just ":name:"

```csharp
public AsciiDocComposer AppendAttributeReference(string name)
```
Append an AsciiDoc document attribute reference like "{name}"

```csharp
public AsciiDocComposer AppendBlockCode(string codeText, string langName = "")
```
Append an AsciiDoc fenced code block delimited by '----' lines, optionally introduced by a '[source,lang]' attribute line when a language name is given. The block starts at a new line and the closing fence is followed by a new line, so any text appended afterwards starts on a new line

```csharp
public AsciiDocComposer AppendBlockquoteLines(string[] lines)
```
Append an AsciiDoc blockquote block delimited by '____' lines containing the given lines. A null or empty lines array emits nothing

```csharp
public AsciiDocComposer AppendBlockTitle(string title)
```
Append an AsciiDoc block title line like ".Title" as a full line at a new line

```csharp
public AsciiDocComposer AppendBold(string text)
```
Append the given text wrapped with AsciiDoc bold (strong emphasis) markers, for example "*text*"

```csharp
public AsciiDocComposer AppendBulletItem(string text, int level = 1)
```
Append an AsciiDoc bullet list item line like "* item" as a full line at a new line. Nested items use several '*' characters, for example "** item" at level 2

```csharp
public AsciiDocComposer AppendCaution(string text)
```
Append a single-line AsciiDoc caution admonition like "CAUTION: text" as a full line at a new line

```csharp
public AsciiDocComposer AppendChecklistItem(string text, bool isCompleted = false, int level = 1)
```
Append an AsciiDoc checklist (task list) item line like "* [x] item" or "* [ ] item" as a full line at a new line, with bullet markers repeated per nesting level like `AppendBulletItem(String, Int32)`

```csharp
public AsciiDocComposer AppendComment(string text)
```
Append an AsciiDoc single-line comment like "// text" as a full line at a new line

```csharp
public AsciiDocComposer AppendCommentBlock(string[] lines)
```
Append an AsciiDoc comment block delimited by '////' lines containing the given lines. A null or empty lines array emits nothing

```csharp
public AsciiDocComposer AppendExampleBlock(string[] lines)
```
Append an AsciiDoc example block delimited by '====' lines containing the given lines. A null or empty lines array emits nothing

```csharp
public AsciiDocComposer AppendFootnote(string text)
```
Append an AsciiDoc footnote like "footnote:[text]"

```csharp
public AsciiDocComposer AppendHeading(string text, int level = 1)
```
Append an AsciiDoc section heading line like "= Section", "== Section", ... as a full line at a new line. The level is the number of '=' characters (clamped to the 1..6 range); level 1 renders "= Section" and level 2 renders "== Section"

```csharp
public AsciiDocComposer AppendHighlight(string text)
```
Append the given text wrapped with AsciiDoc highlight markers, for example "#text#"

```csharp
public AsciiDocComposer AppendHorizontalRule()
```
Append an AsciiDoc horizontal rule line of three single-quote characters ("'''") as a full line at a new line

```csharp
public AsciiDocComposer AppendImage(string url, string alt = "")
```
Append an AsciiDoc block image line like "image::url[alt]" as a full line at a new line

```csharp
public AsciiDocComposer AppendImportant(string text)
```
Append a single-line AsciiDoc important admonition like "IMPORTANT: text" as a full line at a new line

```csharp
public AsciiDocComposer AppendInlineImage(string url, string alt = "")
```
Append an AsciiDoc inline image like "image:url[alt]"

```csharp
public AsciiDocComposer AppendItalic(string text)
```
Append the given text wrapped with AsciiDoc italic (emphasis) markers, for example "_text_"

```csharp
public AsciiDocComposer AppendLabeledItem(string label, string text)
```
Append an AsciiDoc labeled (definition) list entry line like "label:: text" as a full line at a new line. An empty item text renders just "label::"

```csharp
public AsciiDocComposer AppendLine()
```
Append a line break. Hides the base `AppendLine` to return the more derived `AsciiDocComposer` type.

```csharp
public AsciiDocComposer AppendLine(string text)
```
Append the given text followed by a line break. Hides the base `AppendLine(String)` to return the more derived `AsciiDocComposer` type so the AsciiDoc fluent helpers remain reachable when chaining.

```csharp
public AsciiDocComposer AppendLineBreak()
```
Append an AsciiDoc hard line break marker (" +") at the end of the current line WITHOUT a new line; the caller adds the new line

```csharp
public AsciiDocComposer AppendLink(string text, string url)
```
Append an AsciiDoc link like "link:url[text]"

```csharp
public AsciiDocComposer AppendMonospace(string text)
```
Append the given text wrapped with AsciiDoc monospace markers, for example "`text`"

```csharp
public AsciiDocComposer AppendNote(string text)
```
Append a single-line AsciiDoc note admonition like "NOTE: text" as a full line at a new line

```csharp
public AsciiDocComposer AppendNumberedItem(string text, int level = 1)
```
Append an AsciiDoc numbered (ordered) list item line like ". item" as a full line at a new line. The level is the number of '.' characters (clamped to the 1..6 range); level 1 renders ". item" and level 2 renders ".. item"

```csharp
public AsciiDocComposer AppendOpenBlock(string[] lines)
```
Append an AsciiDoc open block delimited by '--' lines containing the given lines. A null or empty lines array emits nothing

```csharp
public AsciiDocComposer AppendPageBreak()
```
Append an AsciiDoc page break line "<<<" as a full line at a new line

```csharp
public AsciiDocComposer AppendPassthroughBlock(string[] lines)
```
Append an AsciiDoc passthrough block delimited by '++++' lines containing the given lines. A null or empty lines array emits nothing

```csharp
public AsciiDocComposer AppendQuoteAttribution(string text)
```
Append an AsciiDoc quote attribution line like "-- text" as a full line at a new line

```csharp
public AsciiDocComposer AppendSidebarBlock(string[] lines)
```
Append an AsciiDoc sidebar block delimited by '****' lines containing the given lines. A null or empty lines array emits nothing

```csharp
public AsciiDocComposer AppendSourceBlock(string codeText, string langName = "")
```
Append an AsciiDoc source block: when the language name is non-empty a '[source,lang]' attribute line is emitted first, followed by the same '----' fenced code block as `AppendBlockCode(String, String)` . An empty language name renders exactly the plain fenced block

```csharp
public AsciiDocComposer AppendSubscript(string text)
```
Append the given text wrapped with AsciiDoc subscript markers, for example "~text~"

```csharp
public AsciiDocComposer AppendSuperscript(string text)
```
Append the given text wrapped with AsciiDoc superscript markers, for example "^text^"

```csharp
public AsciiDocComposer AppendTableEnd()
```
Append an AsciiDoc table end delimiter line "|===" as a full line at a new line

```csharp
public AsciiDocComposer AppendTableHeaderRow(string[] cells)
```
Append the header row of an AsciiDoc table. An AsciiDoc table header is just the first row of the table, so this renders exactly like `AppendTableRow(String[])` ; it is kept as a distinct name for readability

```csharp
public AsciiDocComposer AppendTableRow(string[] cells)
```
Append one AsciiDoc table row line like "| a | b | c" as a full line at a new line. A null or empty cells array emits nothing

```csharp
public AsciiDocComposer AppendTableStart(string columnSpec = null)
```
Append an AsciiDoc table start: an optional '[cols="spec"]' attribute line (when the column specification is non-empty) followed by a '|===' delimiter line, both as full lines at a new line

```csharp
public AsciiDocComposer AppendTip(string text)
```
Append a single-line AsciiDoc tip admonition like "TIP: text" as a full line at a new line

```csharp
public AsciiDocComposer AppendTitle(string text)
```
Append an AsciiDoc document title line like "= Title" as a full line at a new line

```csharp
public AsciiDocComposer AppendWarning(string text)
```
Append a single-line AsciiDoc warning admonition like "WARNING: text" as a full line at a new line

```csharp
public AsciiDocComposer AppendXref(string id, string text)
```
Append an AsciiDoc cross-reference like "<<id,text>>"

### AsciiDocUtils

```csharp
public class AsciiDocUtils
```

String transformation helpers for AsciiDoc inline and block markup.

**Methods** (extension methods)

```csharp
public static string ToAsciiDocAdmonitionAttribute(string admonition)
```
Create an AsciiDoc admonition block attribute line like "[NOTE]" with the admonition keyword upper-cased.

```csharp
public static string ToAsciiDocAdmonitionLine(string admonition, string text)
```
Create a single-line AsciiDoc admonition like "NOTE: text" with the admonition keyword upper-cased.

```csharp
public string ToAsciiDocAnchor(this string id, string reftext = "")
```
Create an AsciiDoc anchor (reference target) line like "[[id,reftext]]". An empty reftext renders just "[[id]]".

```csharp
public string ToAsciiDocAttribute(this string name, string value)
```
Convert the given name and value into an AsciiDoc document attribute line like ":name: value". An empty value renders just ":name:".

```csharp
public string ToAsciiDocAttributeReference(this string name)
```
Create an AsciiDoc document attribute reference like "{name}".

```csharp
public string ToAsciiDocBlockTitle(this string title)
```
Convert the given text into an AsciiDoc block title line like ".Title".

```csharp
public string ToAsciiDocBulletItem(this string text, int level = 1)
```
Convert the given text into an AsciiDoc bullet list item like "* text". The level is clamped to the 1..6 range; level 1 renders "* item" and level 2 renders "** item".

```csharp
public string ToAsciiDocChecklistItem(this string text, bool isCompleted = false, int level = 1)
```
Convert the given text into an AsciiDoc checklist (task list) item like "* [x] text" or "* [ ] text", with bullet markers repeated per nesting level like bullet items.

```csharp
public string ToAsciiDocComment(this string text)
```
Create an AsciiDoc single-line comment like "// text".

```csharp
public string ToAsciiDocFootnote(this string text)
```
Create an AsciiDoc footnote like "footnote:[text]".

```csharp
public string ToAsciiDocHighlight(this string text)
```
Wrap the given text with AsciiDoc highlight markers, for example "#text#".

```csharp
public string ToAsciiDocImage(this string url, string alt = "")
```
Create an AsciiDoc block image like "image::url[alt]".

```csharp
public string ToAsciiDocInlineImage(this string url, string alt = "")
```
Create an AsciiDoc inline image like "image:url[alt]".

```csharp
public string ToAsciiDocLabeledItem(this string label, string text)
```
Convert the given label and text into an AsciiDoc labeled (definition) list entry like "label:: text". An empty item text renders just "label::".

```csharp
public static string ToAsciiDocLineBreak()
```
Create an AsciiDoc hard line break marker: a space followed by a plus (" +") to append at the end of a line (the caller adds the new line).

```csharp
public string ToAsciiDocLink(this string text, string url)
```
Create an AsciiDoc link like "link:url[text]".

```csharp
public string ToAsciiDocMonospace(this string text)
```
Wrap the given text with AsciiDoc monospace markers, for example "`text`".

```csharp
public string ToAsciiDocNumberedItem(this string text, int level = 1)
```
Convert the given text into an AsciiDoc numbered (ordered) list item like ". text". The level is clamped to the 1..6 range; level 1 renders ". item" and level 2 renders ".. item".

```csharp
public string ToAsciiDocQuoteAttribution(this string text)
```
Create an AsciiDoc quote attribution line like "-- text".

```csharp
public string ToAsciiDocSourceBlockAttribute(this string langName)
```
Create an AsciiDoc source block attribute line like "[source,lang]".

```csharp
public string ToAsciiDocSubscript(this string text)
```
Wrap the given text with AsciiDoc subscript markers, for example "~text~".

```csharp
public string ToAsciiDocSuperscript(this string text)
```
Wrap the given text with AsciiDoc superscript markers, for example "^text^".

```csharp
public static string ToAsciiDocTableColumnSpec(string columnSpec)
```
Create an AsciiDoc table column specification attribute line like "[cols=\"1,2\"]".

```csharp
public static string ToAsciiDocTableRow(string[] cells)
```
Convert the given cells into an AsciiDoc table row line like "| a | b | c". Null or empty cells render as empty strings.

```csharp
public string ToAsciiDocXref(this string id, string text)
```
Create an AsciiDoc cross-reference like "<<id,text>>".

## `TextComposerLib.Text.Attributes`

### AttributesTextComposer

```csharp
public class AttributesTextComposer : TextComposerLib.Text.Linear.LinearTextComposer, ITextComposer
```

This class is a linear text composer that can also hold a list of attribute-value pairs to be composed inside the final text

**Constructors**

```csharp
public AttributesTextComposer()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public TextAttributesDictionary AttributesDictionary { get; }` | The attributes dictionary associated with this composer |
| `public string AttributesText { get; }` | The composed "name: value" texts of all non-hidden attributes |
| `public bool ContainsNonDefaultAttributes { get; }` | True if the attributes dictionary contains at least one non-hidden attribute |

**Methods**

```csharp
public AttributesTextComposer AppendAtNewLineAttributesText()
```
Append the attributes text to this composer making sure it starts at a new line

```csharp
public AttributesTextComposer AppendAttributesText()
```
Append the attributes text to the current line buffer of this composer

```csharp
public AttributesTextComposer AppendLineAtNewLineAttributesText()
```
Append the attributes text as a full line at a new line of this composer

```csharp
public AttributesTextComposer AppendLineAttributesText()
```
Append the attributes text as a full line of this composer

```csharp
public LinearTextComposer Clear()
```
Clear both the text and the attributes of this composer

```csharp
public AttributesTextComposer RemoveAttribute(string name)
```
Remove the attribute with the given name

```csharp
public AttributesTextComposer SetAttributeValue(string key, string value)
```
Set a text value of the attribute with the given name

```csharp
public AttributesTextComposer SetAttributeValue(string key, string value, string valueDefault)
```
Set a text value and its default value for the attribute with the given name

```csharp
public AttributesTextComposer SetAttributeValue(string key, string value, Predicate<string> isDefaultPredicate)
```

### TextAttributesDictionary

```csharp
public class TextAttributesDictionary : IReadOnlyDictionary<string, string>, IReadOnlyCollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
```

A dictionary of named text attributes rendered as "name: value" pairs joined by the `AttributesSeparator` . Attributes whose value equals their default value are hidden from the normal `Attributes` view when configured to do so.

**Constructors**

```csharp
public TextAttributesDictionary()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<string> AllAttributes { get; }` | The "name: value" texts of all attributes including hidden ones |
| `public string AllAttributesText { get; }` | The "name: value" texts of all attributes (including hidden ones) joined by the attributes separator |
| `public IEnumerable<KeyValuePair<string, string>> AllKeyValuesPairs { get; }` | The name/value pairs of all attributes including hidden ones |
| `public IEnumerable<string> Attributes { get; }` | The "name: value" texts of all non-hidden attributes |
| `public string AttributesSeparator { get; set; }` | The separator inserted between each two attributes in the composed attributes text |
| `public string AttributesText { get; }` | The "name: value" texts of all non-hidden attributes joined by the attributes separator |
| `public bool ContainsNonDefaultAttributes { get; }` | True if this dictionary contains at least one non-hidden attribute |
| `public int Count { get; }` | The number of attributes in this dictionary (including hidden ones) |
| `public string Item { get; set; }` |  |
| `public IEnumerable<string> Keys { get; }` | The names of all attributes in this dictionary |
| `public string KeyValueSeparator { get; set; }` | The separator inserted between an attribute name and its value |
| `public IEnumerable<KeyValuePair<string, string>> KeyValuesPairs { get; }` | The name/value pairs of all non-hidden attributes |
| `public IEnumerable<string> Values { get; }` | The values of all attributes in this dictionary |

**Methods**

```csharp
public TextAttributesDictionary Clear()
```
Remove all attributes from this dictionary

```csharp
public bool ContainsKey(string key)
```
Returns true if an attribute with the given name exists in this dictionary

```csharp
public TextAttributesDictionary DisableAttributeValueDefault(string key)
```
Disable hiding of the default value of the attribute with the given name

```csharp
public string GetAttributeValueDefault(string key, string valueDefault)
```
Get the default value of the attribute with the given name, creating the attribute with an empty default when it does not exist

```csharp
public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
```
Get an enumerator over the name/value pairs of all attributes in this dictionary

```csharp
public TextAttributesDictionary RemoveAttribute(string name)
```
Remove the attribute with the given name from this dictionary

```csharp
public TextAttributesDictionary RemoveAttributes(string[] attributeNames)
```
Remove the attributes with the given names from this dictionary

```csharp
public TextAttributesDictionary SetAttributeValueDefault(string key, string valueDefault)
```
Set the default value of the attribute with the given name

```csharp
public TextAttributesDictionary SetAttributeValueToDefault(string key)
```
Set the value of the attribute with the given name to its default value

```csharp
public TextAttributesDictionary SetNumberValue(string key, double value)
```
Set a number value of the attribute with the given name. The number is formatted using the invariant culture so the decimal point is always '.'.

```csharp
public TextAttributesDictionary SetTextValue(string key, string value)
```
Set a text value of the attribute with the given name

```csharp
public TextAttributesDictionary SetTextValue(string key, string value, string valueDefault)
```
Set a text value and its default value for the attribute with the given name; the attribute is hidden when its value equals its default

```csharp
public TextAttributesDictionary SetTextValue(string key, string value, Predicate<string> isDefaultPredicate)
```

```csharp
public bool TryGetValue(string key, string out value)
```

## `TextComposerLib.Text.Columns`

### TextColumn

```csharp
public class TextColumn : System.Collections.Generic.List<string>, IList<string>, ICollection<string>, IEnumerable<string>, IEnumerable, IList, ICollection, IReadOnlyList<string>, IReadOnlyCollection<string>
```

A single column of strings inside a `TextColumnsComposer` . Each entry of the list is the text of one row in the column.

**Constructors**

```csharp
public TextColumn()
```

### TextColumnAlignment

```csharp
public enum TextColumnAlignment : System.Enum, IComparable, ISpanFormattable, IFormattable, IConvertible
```

The horizontal alignment of cell texts inside a column of a `TextColumnsComposer`

**Values**

| Name | Description |
| --- | --- |
| `Left` | Cell texts are padded on the right (flush left) |
| `Right` | Cell texts are padded on the left (flush right) |

### TextColumnsComposer

```csharp
public class TextColumnsComposer : IEnumerable<TextColumn>, IEnumerable, ITextComposer
```

A composer that arranges text into fixed columns. Each column is a list of cell texts; cells are padded to the column's maximum width and rows are joined with the `ColumnSeparator` . For example columns [a, bb] and [c] with separator " | " produce "a | c" and "bb | " on two lines.

**Constructors**

```csharp
public TextColumnsComposer(int columnsCount)
```
Create a text columns composer with the given number of empty columns

```csharp
public TextColumnsComposer(string[,] columnsData)
```

```csharp
public TextColumnsComposer(string[][] columnsData)
```
Create a text columns composer from an array of column item arrays

```csharp
public TextColumnsComposer(List<string[]> columnsData)
```

```csharp
public TextColumnsComposer(List<string>[] columnsData)
```

```csharp
public TextColumnsComposer(IEnumerable<string> columnsData, int columnsCount)
```

**Properties**

| Signature | Description |
| --- | --- |
| `public int ColumnsCount { get; }` | The number of columns in this composer |
| `public string ColumnSeparator { get; set; }` | The text inserted between each two adjacent columns in the generated text (defaults to an empty string) |
| `public TextColumnAlignment DefaultColumnAlignment { get; set; }` | The default alignment of the text inside all columns (used when no specific column alignment is set) |
| `public TextRowAlignment DefaultRowAlignment { get; set; }` | The default alignment of multi-line cell content inside all rows (used when no specific row alignment is set) |
| `public string Item { get; set; }` |  |
| `public int RowsCount { get; }` | The number of rows in this composer (the maximum item count over all columns) |

**Methods**

```csharp
public TextColumnsComposer AddAsLastRow(string[] rowData)
```
Add the given strings as the last row of this composer

```csharp
public TextColumnsComposer AddAsLastRow(IEnumerable<string> rowData)
```

```csharp
public TextColumnsComposer AppendEmptyStringsToColumns(int count = 1)
```
Add the given number of empty strings to the end of each column

```csharp
public TextColumnsComposer AppendToColumns(string[] rowData)
```
Add the given strings to this composer as the last item in each column

```csharp
public TextColumnsComposer AppendToColumns(IEnumerable<string> rowData)
```

```csharp
public string GenerateText()
```
Generate the full text of all columns: each cell is padded to its column width (respecting the column and row alignments), cells are joined with the column separator, and rows are placed on separate lines

```csharp
public TextColumnAlignment GetColumnAlignment(int columnIndex)
```
Get the text alignment used inside the column with the given index

```csharp
public IEnumerator<TextColumn> GetEnumerator()
```
Get an enumerator over the columns of this composer

```csharp
public TextRowAlignment GetRowAlignment(int rowIndex)
```
Get the multi-line content alignment used inside the row with the given index

```csharp
public TextColumn GetTextColumn(int columnIndex)
```
Get the column with the given index

```csharp
public TextColumnsComposer Reset()
```
Clear the data in this composer and keep the current number of columns

```csharp
public TextColumnsComposer Reset(int columnsCount)
```
Clear the data in this composer and reset its columns to the given number

```csharp
public TextColumnsComposer Reset(string[,] columnsData)
```

```csharp
public TextColumnsComposer Reset(string[][] columnsData)
```
Reset the data of this composer using an array of columns. Each column is an array of strings in the rows of the column.

```csharp
public TextColumnsComposer Reset(List<string[]> columnsData)
```

```csharp
public TextColumnsComposer Reset(List<string>[] columnsData)
```

```csharp
public TextColumnsComposer Reset(IEnumerable<string> columnsData, int columnsCount)
```

```csharp
public TextColumnsComposer SetColumnAlignment(TextColumnAlignment alignment, int columnIndex)
```
Set the text alignment used inside the column with the given index

```csharp
public TextColumnsComposer SetColumnAlignment(TextColumnAlignment alignment, int[] columnIndexList)
```
Set the text alignment used inside the columns with the given indices

```csharp
public TextColumnsComposer SetRowAlignment(TextRowAlignment alignment, int rowIndex)
```
Set the multi-line content alignment used inside the row with the given index

```csharp
public TextColumnsComposer SetRowAlignment(TextRowAlignment alignment, int[] rowIndexList)
```
Set the multi-line content alignment used inside the rows with the given indices

```csharp
public string ToString()
```
Get the full text of this composer (same as `GenerateText` )

### TextRowAlignment

```csharp
public enum TextRowAlignment : System.Enum, IComparable, ISpanFormattable, IFormattable, IConvertible
```

The vertical alignment of multi-line cell content inside a row of a `TextColumnsComposer`

**Values**

| Name | Description |
| --- | --- |
| `Top` | Multi-line cell content starts at the top of the row |
| `Bottom` | Multi-line cell content ends at the bottom of the row |

## `TextComposerLib.Text.Linear`

### LinearTextComposer

```csharp
public class LinearTextComposer : ITextComposer
```

A linear text composer that accumulates text line-by-line. Appended text goes into a pending line buffer that is flushed into the stored lines when a full line is completed. Each stored line is prefixed by the texts of the registered line header objects followed by the current indentation string.

**Constructors**

```csharp
public LinearTextComposer()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public bool ClearOnRead { get; set; }` | If set to true a call to ToString() method clears the contents of this text builder |
| `public string CurrentText { get; }` | The current text in the log. This does not clear the contents of the log. The ToString() method returns the same value but clears the log completely. |
| `public string IndentationDefault { get; set; }` | Get or set the default indentation string |
| `public int IndentationLevel { get; }` | Get the current indentation level |
| `public string IndentationString { get; }` | Get the current full indentation string |
| `public int IndentationWidth { get; }` | Get the current indentation width |
| `public string LineBufferText { get; }` | Get the contents of the log line buffer |
| `public string LineHeadersSeparator { get; set; }` | The separator of each two header objects text |
| `public int LinesCount { get; }` | The current number of lines in the log including the log line buffer if not empty |
| `public IEnumerable<string> LinesText { get; }` | Get a list of all lines in the log including the contents of the log line buffer if not empty |
| `public int StoredLinesCount { get; }` | The current number of lines in the log not including the log line buffer |
| `public IEnumerable<string> StoredLinesText { get; }` | Get a list of all lines in the log not including the contents of the log line buffer |

**Methods**

```csharp
public LtcLineCount AddLineCountHeader()
```
Create and add a line counter header object to the header objects of the log

```csharp
public LtcLineCount AddLineCountHeader(string formatString)
```
Create and add a line counter header object to the header objects of the log

```csharp
public LtcLineHeader AddLineHeader(LtcLineHeader lineHeader)
```
Add the given line header object to the header objects of the log

```csharp
public LtcStopWatch AddStopWatchHeader()
```
Create and add a stop watch header object to the header objects of the log

```csharp
public LtcStopWatch AddStopWatchHeader(bool resetOnRead)
```
Create and add a stop watch header object with the given reset-on-read behavior to the header objects of the log

```csharp
public LtcStopWatch AddStopWatchHeader(string formatString)
```
Create and add a stop watch header object with the given format string to the header objects of the log

```csharp
public LtcStopWatch AddStopWatchHeader(bool resetOnRead, string formatString)
```
Create and add a stop watch header object with the given reset-on-read behavior and format string to the header objects of the log

```csharp
public LtcTimeStamp AddTimeStampHeader()
```
Create and add a time stamp header object to the header objects of the log

```csharp
public LtcTimeStamp AddTimeStampHeader(string formatString)
```
Create and add a time stamp header object with the given format string to the header objects of the log

```csharp
public LinearTextComposer Append<T>(T text)
```

```csharp
public LinearTextComposer Append(string text)
```
Append text to the log line buffer and add more lines if needed (if text is multi-line)

```csharp
public LinearTextComposer AppendAtNewLine()
```
Make sure the log line buffer is currently empty by adding it to the log lines if it has text

```csharp
public LinearTextComposer AppendAtNewLine(string text)
```
If the log line buffer is empty this function just appends the text to the buffer. If the log line buffer is not empty this function first adds the buffer to the log lines then appends the text

```csharp
public LinearTextComposer AppendCharacters(char c, int n = 1)
```
Append n copies of the given character to the log line buffer

```csharp
public LinearTextComposer AppendEmptyLines(int n)
```
Append a number of empty lines at the end of this linear text composer If the buffer is not empty it's contents are added to the text before adding the empty lines

```csharp
public LinearTextComposer AppendLine()
```
Append a full empty line to the log line buffer and add the buffer to the log lines then clear the buffer. When the pending line buffer is empty a plain empty line is added without any line headers or indentation text

```csharp
public LinearTextComposer AppendLine<T>(T text)
```

```csharp
public LinearTextComposer AppendLine(string text)
```
Append a full line of text to the log line buffer and add the buffer to the log lines then clear the buffer

```csharp
public LinearTextComposer AppendLineAtNewLine()
```
If the log line buffer is empty this function just appends a full empty new line. If the log line buffer is not empty this function first adds the buffer to the log lines then appends a full empty new line.

```csharp
public LinearTextComposer AppendLineAtNewLine(string text)
```
If the log line buffer is empty this function just appends the text to the buffer as a full new line. If the log line buffer is not empty this function first adds the buffer to the log lines then appends the text as a full new line.

```csharp
public LinearTextComposer AppendNewLine()
```
Append a full line of text to the log line buffer and add the buffer to the log lines then clear the buffer

```csharp
public LinearTextComposer AppendNewLine<T>(T text)
```

```csharp
public LinearTextComposer AppendNewLine(string text)
```
Append a full empty line to the log line buffer and then append text to the buffer

```csharp
public LinearTextComposer AppendSpaces(int n = 1)
```
Append n space characters to the log line buffer

```csharp
public void AppendToFile(string fileName)
```
Append the full text of the log into a text file

```csharp
public void AppendToStream(TextWriter stream)
```
Append the full text of the log into a text stream

```csharp
public LinearTextComposer Clear()
```
Clear the log lines and line buffer and reset all header objects without removing any of them

```csharp
public LinearTextComposer ClearIndentation()
```
Clear the indentation line header object

```csharp
public LinearTextComposer ClearLastLine()
```
Clear the log line buffer only

```csharp
public LinearTextComposer ClearText()
```
Remove all text from log including last line without resetting any of the indentation or line header objects

```csharp
public LinearTextComposer DecreaseIndentation()
```
Decrease the indentation by one level

```csharp
public LinearTextComposer IncreaseIndentation()
```
Increase the indentation by one level using the default indentation

```csharp
public LinearTextComposer IncreaseIndentation(string indent)
```
Increase the indentation by one level using the given string

```csharp
public void SaveToFile(string fileName)
```
Save the full text of the log into a text file

```csharp
public string ToString()
```
Get the current full text of the log; clears the log if `ClearOnRead` is true

```csharp
public LinearTextComposer Trim(int i)
```
Remove i characters from the right of the log string

### LinearTextComposerUtils

```csharp
public class LinearTextComposerUtils
```

Extension methods that generate text from parametric text templates and append it to a linear text composer in several line-breaking modes

**Methods** (extension methods)

```csharp
public LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, object[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer

```csharp
public LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, string[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer

```csharp
public LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
```

```csharp
public LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer

```csharp
public LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer

```csharp
public LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer

```csharp
public LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, object[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line

```csharp
public LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line

```csharp
public LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
```

```csharp
public LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line

```csharp
public LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line

```csharp
public LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
```
Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line

```csharp
public LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, object[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer

```csharp
public LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer

```csharp
public LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
```

```csharp
public LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
```
Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer

```csharp
public LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
```
Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer

```csharp
public LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
```
Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer

```csharp
public LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, object[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer

```csharp
public LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer

```csharp
public LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
```

```csharp
public LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
```
Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer

```csharp
public LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
```
Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer

```csharp
public LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
```
Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer

```csharp
public LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, object[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer

```csharp
public LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string[] parametersValues)
```
Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer

```csharp
public LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
```

```csharp
public LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
```
Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer

```csharp
public LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
```
Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer

```csharp
public LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
```
Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer

## `TextComposerLib.Text.Linear.LineHeader`

### LtcIndentation

```csharp
public class LtcIndentation : TextComposerLib.Text.Linear.LineHeader.LtcLineHeader
```

A line header object that renders a fixed-width, character-based indentation (IndentationLevel x IndentationWidth characters) as its header text

**Constructors**

```csharp
public LtcIndentation()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public char IndentationCharacter { get; set; }` | The character used for each indentation position |
| `public int IndentationLevel { get; set; }` | The number of indentation levels (negative values are ignored) |
| `public string IndentationString { get; }` | The full indentation string (IndentationLevel x IndentationWidth characters) |
| `public int IndentationWidth { get; set; }` | The number of characters of each indentation level (1 to 10) |

**Methods**

```csharp
public string GetHeaderText()
```
Get the current full indentation string

```csharp
public void Reset()
```
Reset the indentation level to zero

### LtcLineCount

```csharp
public class LtcLineCount : TextComposerLib.Text.Linear.LineHeader.LtcLineHeader
```

A line header object that renders the current line count of its parent `LinearTextComposer` as its header text

**Constructors**

```csharp
public LtcLineCount(LinearTextComposer parentComposer)
```
Create a line count line header with the default format string

```csharp
public LtcLineCount(LinearTextComposer parentComposer, string formatString)
```
Create a line count line header with the given format string

**Properties**

| Signature | Description |
| --- | --- |
| `public string FormatString { get; }` | The format string used to render the line count, or an empty string to use the default format |
| `public LinearTextComposer ParentComposer { get; }` | The parent linear text composer whose line count is rendered |

**Methods**

```csharp
public string GetHeaderText()
```
Get the current line count of the parent composer formatted with this header's format string

```csharp
public void Reset()
```
Reset this header; a line count holds no state so this does nothing

### LtcLineHeader

```csharp
public class LtcLineHeader
```

The base class of all line header objects whose text is prefixed to each line of a `LinearTextComposer`

**Methods**

```csharp
public string GetHeaderText()
```
Get current text of this line header

```csharp
public void Reset()
```
Reset all data related to this line header

```csharp
public string ToString()
```
Get the current text of this line header (same as `GetHeaderText` )

### LtcStackIndentation

```csharp
public class LtcStackIndentation : TextComposerLib.Text.Linear.LineHeader.LtcLineHeader
```

A line header object that renders a stack of indentation strings as its header text. The indentation of each level is prepended bottom-of-stack first, and the default indentation (four spaces) is used when pushing a level without an explicit string.

**Constructors**

```csharp
public LtcStackIndentation()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public string DefaultIndentation { get; set; }` | The indentation string used when pushing a level without an explicit string |
| `public int IndentationLevel { get; }` | The current number of indentation levels |
| `public string IndentationString { get; }` | The full indentation string combining all levels from outermost to innermost |
| `public int IndentationWidth { get; }` | The total number of characters of all indentation levels |

**Methods**

```csharp
public string GetHeaderText()
```
Get the current full indentation string

```csharp
public void PopIndentation()
```
Pop the innermost indentation level, if any

```csharp
public void PushIndentation()
```
Push a new indentation level using the default indentation string

```csharp
public void PushIndentation(string indent)
```
Push a new indentation level using the given indentation string

```csharp
public void Reset()
```
Remove all indentation levels

```csharp
public string ToString()
```
Get the current full indentation string (same as GetHeaderText)

### LtcStopWatch

```csharp
public class LtcStopWatch : TextComposerLib.Text.Linear.LineHeader.LtcLineHeader
```

A line header object that renders the elapsed time of an internal stop watch as its header text

**Constructors**

```csharp
public LtcStopWatch()
```
Create a stop watch line header with the default format string; the stop watch starts immediately

```csharp
public LtcStopWatch(string formatString)
```
Create a stop watch line header with the given format string; the stop watch starts immediately

**Properties**

| Signature | Description |
| --- | --- |
| `public string FormatString { get; set; }` | The format string used to render the elapsed time, or an empty string to use the default format |
| `public bool ResetOnRead { get; set; }` | If true, each call to GetHeaderText() method results in a call to Reset() method |

**Methods**

```csharp
public string GetHeaderText()
```
Get the elapsed time of the internal stop watch formatted with this header's format string; resets the stop watch when `ResetOnRead` is true

```csharp
public void Reset()
```
Stop, reset, and restart the internal stop watch

### LtcTimeStamp

```csharp
public class LtcTimeStamp : TextComposerLib.Text.Linear.LineHeader.LtcLineHeader
```

A line header object that renders the current local time as its header text

**Constructors**

```csharp
public LtcTimeStamp()
```
Create a time stamp line header with the default format string

```csharp
public LtcTimeStamp(string formatString)
```
Create a time stamp line header with the given format string

**Properties**

| Signature | Description |
| --- | --- |
| `public string FormatString { get; }` | The format string used to render the current time, or an empty string to use the default culture-invariant format |

**Methods**

```csharp
public string GetHeaderText()
```
Get the current local time formatted using this header's format string. The format is always rendered with the invariant culture so the output does not depend on the current culture

```csharp
public void Reset()
```
Reset this header; a time stamp holds no state so this does nothing

## `TextComposerLib.Text.Literals`

### HtmlLiterals

```csharp
public class HtmlLiterals
```

HTML entity string constants for Greek letters and mathematical operators, for example "&alpha;" for the lowercase Greek letter alpha

**Properties**

| Signature | Description |
| --- | --- |
| `public static string LowerAlpha { get; }` | The HTML entity for the lowercase Greek letter Alpha |
| `public static string LowerBeta { get; }` | The HTML entity for the lowercase Greek letter Beta |
| `public static string LowerChi { get; }` | The HTML entity for the lowercase Greek letter Chi |
| `public static string LowerDelta { get; }` | The HTML entity for the lowercase Greek letter Delta |
| `public static string LowerEpsilon { get; }` | The HTML entity for the lowercase Greek letter Epsilon |
| `public static string LowerEta { get; }` | The HTML entity for the lowercase Greek letter Eta |
| `public static string LowerGeomma { get; }` | The HTML entity for the lowercase Greek letter Gamma |
| `public static string LowerIota { get; }` | The HTML entity for the lowercase Greek letter Iota |
| `public static string LowerKappa { get; }` | The HTML entity for the lowercase Greek letter Kappa |
| `public static string LowerLambda { get; }` | The HTML entity for the lowercase Greek letter Lambda |
| `public static string LowerMu { get; }` | The HTML entity for the lowercase Greek letter Mu |
| `public static string LowerNu { get; }` | The HTML entity for the lowercase Greek letter Nu |
| `public static string LowerOmega { get; }` | The HTML entity for the lowercase Greek letter Omega |
| `public static string LowerOmicron { get; }` | The HTML entity for the lowercase Greek letter Omicron |
| `public static string LowerPhi { get; }` | The HTML entity for the lowercase Greek letter Phi |
| `public static string LowerPi { get; }` | The HTML entity for the lowercase Greek letter Pi |
| `public static string LowerPsi { get; }` | The HTML entity for the lowercase Greek letter Psi |
| `public static string LowerRho { get; }` | The HTML entity for the lowercase Greek letter Rho |
| `public static string LowerSigma { get; }` | The HTML entity for the lowercase Greek letter Sigma |
| `public static string LowerTau { get; }` | The HTML entity for the lowercase Greek letter Tau |
| `public static string LowerTheta { get; }` | The HTML entity for the lowercase Greek letter Theta |
| `public static string LowerUpsilon { get; }` | The HTML entity for the lowercase Greek letter Upsilon |
| `public static string LowerXi { get; }` | The HTML entity for the lowercase Greek letter Xi |
| `public static string LowerZeta { get; }` | The HTML entity for the lowercase Greek letter Zeta |
| `public static string MathMinusSign { get; }` | The HTML entity for the minus sign |
| `public static string UpperAlpha { get; }` | The HTML entity for the uppercase Greek letter Alpha |
| `public static string UpperBeta { get; }` | The HTML entity for the uppercase Greek letter Beta |
| `public static string UpperChi { get; }` | The HTML entity for the uppercase Greek letter Chi |
| `public static string UpperDelta { get; }` | The HTML entity for the uppercase Greek letter Delta |
| `public static string UpperEpsilon { get; }` | The HTML entity for the uppercase Greek letter Epsilon |
| `public static string UpperEta { get; }` | The HTML entity for the uppercase Greek letter Eta |
| `public static string UpperGeomma { get; }` | The HTML entity for the uppercase Greek letter Gamma |
| `public static string UpperIota { get; }` | The HTML entity for the uppercase Greek letter Iota |
| `public static string UpperKappa { get; }` | The HTML entity for the uppercase Greek letter Kappa |
| `public static string UpperLambda { get; }` | The HTML entity for the uppercase Greek letter Lambda |
| `public static string UpperMu { get; }` | The HTML entity for the uppercase Greek letter Mu |
| `public static string UpperNu { get; }` | The HTML entity for the uppercase Greek letter Nu |
| `public static string UpperOmega { get; }` | The HTML entity for the uppercase Greek letter Omega |
| `public static string UpperOmicron { get; }` | The HTML entity for the uppercase Greek letter Omicron |
| `public static string UpperPhi { get; }` | The HTML entity for the uppercase Greek letter Phi |
| `public static string UpperPi { get; }` | The HTML entity for the uppercase Greek letter Pi |
| `public static string UpperPsi { get; }` | The HTML entity for the uppercase Greek letter Psi |
| `public static string UpperRho { get; }` | The HTML entity for the uppercase Greek letter Rho |
| `public static string UpperSigma { get; }` | The HTML entity for the uppercase Greek letter Sigma |
| `public static string UpperTau { get; }` | The HTML entity for the uppercase Greek letter Tau |
| `public static string UpperTheta { get; }` | The HTML entity for the uppercase Greek letter Theta |
| `public static string UpperUpsilon { get; }` | The HTML entity for the uppercase Greek letter Upsilon |
| `public static string UpperXi { get; }` | The HTML entity for the uppercase Greek letter Xi |
| `public static string UpperZeta { get; }` | The HTML entity for the uppercase Greek letter Zeta |

## `TextComposerLib.Text.Mapped`

### MappedUtils

```csharp
public class MappedUtils
```

Factory and transformation extension methods for mapping composers and their segments

**Methods** (extension methods)

```csharp
public MappingComposer ComposeToDelimitedMapping(this string text, string leftDel, string rightDel)
```
Create and initialize a mapping composer using marking with delimited text

```csharp
public MappingComposer ComposeToIdentifiedMapping(this string text, string leftDel)
```
Create and initialize a mapping composer using marking with identifiers

```csharp
public void TransformByIndexUsing(this IEnumerable<MappingComposerSegment> segments, Func<int, string> transList)
```

```csharp
public void TransformByIndexUsing(this IEnumerable<MappingComposerSegment> segments, IDictionary<int, string> transTable)
```

```csharp
public void TransformByIndexUsing(this IEnumerable<MappingComposerSegment> segments, string[] transArray)
```

```csharp
public void TransformByKindIndexUsing(this IEnumerable<MappingComposerSegment> segments, Func<int, string> transList)
```

```csharp
public void TransformByKindIndexUsing(this IEnumerable<MappingComposerSegment> segments, IDictionary<int, string> transTable)
```

```csharp
public void TransformByKindIndexUsing(this IEnumerable<MappingComposerSegment> segments, string[] transArray)
```

```csharp
public void TransformByMarkedIndexUsing(this IEnumerable<MappingComposerSegment> segments, Func<int, string> transList)
```

```csharp
public void TransformByMarkedIndexUsing(this IEnumerable<MappingComposerSegment> segments, IDictionary<int, string> transTable)
```

```csharp
public void TransformByMarkedIndexUsing(this IEnumerable<MappingComposerSegment> segments, string[] transArray)
```

```csharp
public void TransformByUnmarkedIndexUsing(this IEnumerable<MappingComposerSegment> segments, Func<int, string> transList)
```

```csharp
public void TransformByUnmarkedIndexUsing(this IEnumerable<MappingComposerSegment> segments, IDictionary<int, string> transTable)
```

```csharp
public void TransformByUnmarkedIndexUsing(this IEnumerable<MappingComposerSegment> segments, string[] transArray)
```

```csharp
public void TransformUsing(this IEnumerable<MappingComposerSegment> segments, Func<string, string> transFunc)
```

```csharp
public void TransformUsing(this IEnumerable<MappingComposerSegment> segments, ITextExpressionVisitor<string> transConverter)
```

```csharp
public void TransformUsing(this IEnumerable<MappingComposerSegment> segments, Func<MappingComposerSegment, string> transFunc)
```

```csharp
public void TransformUsing(this IEnumerable<MappingComposerSegment> segments, IDictionary<string, string> transTable)
```

### MappingComposer

```csharp
public class MappingComposer
```

Splits a text into marked and unmarked segments, either delimited (for example "#name#" between "#" delimiters) or identified (a left delimiter followed by an identifier name, for example "#{name}"). Identical segments are de-duplicated by their original text; individual unique segments can then be transformed and the final text is re-composed from all segments in order.

**Constructors**

```csharp
public MappingComposer()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public string FinalText { get; }` | The final text of this composer |
| `public bool HasFixedSegments { get; }` | True if this composer has segments with identical initial and final text |
| `public bool HasMarkedSegments { get; }` | True if this composer has segments with marked initial text |
| `public bool HasTransformedSegments { get; }` | True if this composer has segments with different initial and final text |
| `public bool HasUnmarkedSegments { get; }` | True if this composer has segments with unmarked initial text |
| `public SegmentMarkingMethod MarkingMethod { get; }` | The marking method for all marked segments in the text of this composer |
| `public string OriginalText { get; }` | The original text of this composer (empty until a text is set through SetDelimitedText or SetIdentifiedText) |
| `public IEnumerable<MappingComposerSegment> Segments { get; }` | Returns all the segments of this composer in their original order and repetition |
| `public IEnumerable<MappingComposerSegment> UniqueFixedSegments { get; }` | Returnes the unique segments of this composer having identical initial and final text |
| `public IEnumerable<MappingComposerSegment> UniqueMarkedSegments { get; }` | Returnes the unique segments of this composer having marked initial text |
| `public int UniqueMarkedSegmentsCount { get; }` | The number of unique marked segments |
| `public IEnumerable<MappingComposerSegment> UniqueSegments { get; }` | Returns the unique segments of this composer ordered by their apearance |
| `public int UniqueSegmentsCount { get; }` | The number of unique segments |
| `public IEnumerable<MappingComposerSegment> UniqueTransformedSegments { get; }` | Returnes the unique segments of this composer having different initial and final text |
| `public IEnumerable<MappingComposerSegment> UniqueUnmarkedSegments { get; }` | Returnes the unique segments of this composer having unmarked initial text |
| `public int UniqueUnmarkedSegmentsCount { get; }` | The number of unique unmarked segments |

**Methods**

```csharp
public MappingComposer SetDelimitedText(string text, string leftDel, string rightDel)
```
Set the text and delimiters of this composer

```csharp
public MappingComposer SetIdentifiedText(string text, string leftDel)
```
Set the text and delimiters of this composer

```csharp
public string ToString()
```
Get the final text of this composer (same as `FinalText` )

### MappingComposerSegment

```csharp
public class MappingComposerSegment
```

A single marked or unmarked segment of a `MappingComposer` . A marked segment carries its delimiters and initial text; transforming the segment replaces its final text, and the parent composer renders all segments in order to produce the final output.

**Properties**

| Signature | Description |
| --- | --- |
| `public string FinalText { get; }` | The final text after transforming the initial text |
| `public int Index { get; }` | The order of the first apperance of this segment inside the parent mapping composer |
| `public string InitialText { get; }` | The initial text (without the delimiters) of this segment |
| `public bool IsFixed { get; }` | True if the initial and final texts are identical |
| `public bool IsMarked { get; }` | True if this is a marked segment |
| `public bool IsMarkedByDelimiters { get; }` | True if this is a marked segment using the delimiters method |
| `public bool IsMarkedByIdentifier { get; }` | True if this is a marked segment using the identifier method |
| `public bool IsTransformed { get; }` | True if the final text is not the same as the initial text |
| `public bool IsUnmarked { get; }` | True if this is an unmarked segment |
| `public int KindIndex { get; }` | If this is a marked segment, this gives its relative order among other marked segments inside the parent mapping composer. If this is an unmarked segment, this gives its relative order among other unmarked segments inside the parent mapping composer. |
| `public string LeftDelimiter { get; }` | The left delimiter of this segment |
| `public int MarkedIndex { get; }` | If this is a marked segment, this property gives its relative order among other marked segments inside the parent mapping composer. If this is an unmarked segment this property is -1 |
| `public string OriginalText { get; }` | The full text of this segment including the delimiters, if present |
| `public string RightDelimiter { get; }` | The right delimiter of this segment |
| `public int UnmarkedIndex { get; }` | If this is an unmarked segment, this property gives its relative order among other unmarked segments inside the parent mapping composer. If this is a marked segment this property is -1 |

**Methods**

```csharp
public string ToString()
```
Get the final text of this segment (same as `FinalText` )

```csharp
public void TransformByIndexUsing(Func<int, string> transTable)
```

```csharp
public void TransformByIndexUsing(IDictionary<int, string> transTable)
```

```csharp
public void TransformByIndexUsing(string[] transArray)
```
Apply the given transformation to the Index of this segment to get the final text

```csharp
public void TransformByKindIndexUsing(Func<int, string> transTable)
```

```csharp
public void TransformByKindIndexUsing(IDictionary<int, string> transTable)
```

```csharp
public void TransformByKindIndexUsing(string[] transArray)
```
Apply the given transformation to the initial text of this segment to get the final text

```csharp
public void TransformByMarkedIndexUsing(Func<int, string> transTable)
```

```csharp
public void TransformByMarkedIndexUsing(IDictionary<int, string> transTable)
```

```csharp
public void TransformByMarkedIndexUsing(string[] transArray)
```
Apply the given transformation to the MarkedIndex of this segment to get the final text

```csharp
public void TransformByUnmarkedIndexUsing(Func<int, string> transTable)
```

```csharp
public void TransformByUnmarkedIndexUsing(IDictionary<int, string> transTable)
```

```csharp
public void TransformByUnmarkedIndexUsing(string[] transArray)
```
Apply the given transformation to the UnmarkedIndex of this segment to get the final text

```csharp
public void TransformUsing(Func<string, string> transFunc)
```

```csharp
public void TransformUsing(Func<MappingComposerSegment, string> transFunc)
```

```csharp
public void TransformUsing(ITextExpressionVisitor<string> transConverter)
```

```csharp
public void TransformUsing(IDictionary<string, string> transTable)
```

### SegmentMarkingMethod

```csharp
public enum SegmentMarkingMethod : System.Enum, IComparable, ISpanFormattable, IFormattable, IConvertible
```

The marking method for a marked mapping composer segment

**Values**

| Name | Description |
| --- | --- |
| `Delimited` | A marked segment is marked using a pair of delimiters, for example [\|any text\|] |
| `Identified` | A merked segment is marked using a left delimiter followed by an identifier name for example #var_123 |

## `TextComposerLib.Text.Markdown`

### MarkdownComposer

```csharp
public class MarkdownComposer : TextComposerLib.Text.Linear.LinearTextComposer, ITextComposer
```

A linear text composer with fluent helpers for appending Markdown markup elements (headers, emphasis, links, code blocks, rules, etc.) to the composed document

**Constructors**

```csharp
public MarkdownComposer()
```

**Methods**

```csharp
public MarkdownComposer AppendBlockCode(string codeText, string langName = "")
```
Append a Markdown fenced code block with an optional language name

```csharp
public MarkdownComposer AppendBlockquote(string text)
```
Append a Markdown blockquote line prefixed with "> "

```csharp
public MarkdownComposer AppendBlockquoteLines(string[] lines)
```
Append a multi-line Markdown blockquote as full lines at a new line: each line is prefixed with "> " and empty lines render as just ">"

```csharp
public MarkdownComposer AppendBulletItem(string text, int level = 1)
```
Append a Markdown bullet list item at a new line, with nesting level support

```csharp
public MarkdownComposer AppendEmphasis(string text, bool asterisks = false)
```
Append the given text wrapped with Markdown emphasis markers ('_' or '*')

```csharp
public MarkdownComposer AppendEscaped(string text)
```
Append the given text with its Markdown special characters backslash-escaped so it renders literally

```csharp
public MarkdownComposer AppendFootnote(string label, string text)
```
Append a Markdown footnote definition like [^label]: text as a full line at a new line

```csharp
public MarkdownComposer AppendFootnoteReference(string label)
```
Append a Markdown footnote reference like [^label]

```csharp
public MarkdownComposer AppendHeader(string text, int level = 1)
```
Append a Markdown ATX header of the given level at a new line

```csharp
public MarkdownComposer AppendHorizontalRule(int n = 3)
```
Append a Markdown horizontal rule of '-' characters as a full line at a new line

```csharp
public MarkdownComposer AppendHorizontalRule_Asterisks(int n = 3)
```
Append a Markdown horizontal rule of '*' characters as a full line at a new line

```csharp
public MarkdownComposer AppendHorizontalRule_Hyphens(int n = 3)
```
Append a Markdown horizontal rule of '-' characters as a full line at a new line

```csharp
public MarkdownComposer AppendHorizontalRule_Underscores(int n = 3)
```
Append a Markdown horizontal rule of '_' characters as a full line at a new line

```csharp
public MarkdownComposer AppendInlineCode(string codeText, bool addSpaces = false)
```
Append the given text wrapped with Markdown inline code backticks

```csharp
public MarkdownComposer AppendInlineImage(string text, string url, string title = "")
```
Append a Markdown inline image like ![text](url "title")

```csharp
public MarkdownComposer AppendInlineLink(string text, string url, string title = "")
```
Append a Markdown inline link like [text](url "title")

```csharp
public MarkdownComposer AppendLineBreak()
```
Append a Markdown hard line break marker (two trailing spaces) at the end of the current line WITHOUT a new line; the caller adds the new line

```csharp
public MarkdownComposer AppendNestedBlockquote(string text, int level = 1)
```
Append a nested Markdown blockquote line with the given nesting level, like ">> text" at level 2

```csharp
public MarkdownComposer AppendOrderedItem(string text, int number = 1, int level = 1)
```
Append a Markdown ordered list item at a new line, with numbering and nesting level support

```csharp
public MarkdownComposer AppendReference(string refText, string url, string title = "")
```
Append a Markdown link reference definition like [refText]: url "title" as a full line at a new line

```csharp
public MarkdownComposer AppendReferenceImage(string text, string refText)
```
Append a Markdown reference image like ![text][refText]

```csharp
public MarkdownComposer AppendReferenceImage(string text, int refNumber)
```
Append a Markdown numeric reference image like ![text][1]

```csharp
public MarkdownComposer AppendReferenceLink(string refText)
```
Append a Markdown reference shortcut link like [refText]

```csharp
public MarkdownComposer AppendReferenceLink(string text, string refText)
```
Append a Markdown reference link like [text][refText]

```csharp
public MarkdownComposer AppendReferenceLink(string text, int refNumber)
```
Append a Markdown numeric reference link like [text][1]

```csharp
public MarkdownComposer AppendStrikethrough(string text)
```
Append the given text wrapped with Markdown strikethrough markers

```csharp
public MarkdownComposer AppendStrongEmphasis(string text, bool asterisks = false)
```
Append the given text wrapped with Markdown strong emphasis markers ('__' or '**')

```csharp
public MarkdownComposer AppendTaskItem(string text, bool isCompleted = false, int level = 1)
```
Append a GFM task list item at a new line, with completion state and nesting level support

```csharp
public MarkdownComposer AppendUnderlinedHeader(string text, int level = 1)
```
Append a Markdown setext (underlined) header at a new line

```csharp
public MarkdownComposer AppendUrl(string url)
```
Append a Markdown auto-link wrapping the URL in angle brackets like <url>

### MarkdownUtils

```csharp
public class MarkdownUtils
```

Extension methods that convert strings and collections into Markdown markup elements like headers, emphasis, links, code blocks, and tables

**Methods** (extension methods)

```csharp
public MarkdownTable MapToMarkdownTable<T>(this IReadOnlyList<T> rowItems, IReadOnlyList<string> columnHeaders, IReadOnlyList<Func<T, string>> mappingFunctions)
```

```csharp
public string ToMarkdownBlockCode(this string codeText, string langName = "")
```
Create a Markdown fenced code block like ```lang ... ```. The code text is placed on its own line between the fences.

```csharp
public string ToMarkdownBlockquote(this string text, int level = 1)
```
Create a Markdown blockquote line prefixed with "> ". The level is clamped to the 1..6 range; for example "text" at level 2 produces ">> text" followed by a new line.

```csharp
public string ToMarkdownBulletItem(this string text, int level = 1)
```
Convert the given text into a Markdown bullet list item like "- text". The level is clamped to the 1..6 range and nested levels are indented 2 spaces per level beyond 1.

```csharp
public string ToMarkdownEmphasis(this string text, bool asterisks = false)
```
Wrap the given text with Markdown emphasis markers ('_' by default, or '*' when asterisks is true). For example "text" becomes "_text_".

```csharp
public string ToMarkdownEscaped(this string text)
```
Backslash-escape the Markdown special characters of the given text so arbitrary text renders literally. The backslash is escaped first, then each of ` * _ { } [ ] ( ) # + - . ! | < >.

```csharp
public string ToMarkdownFootnote(this string label, string text)
```
Create a Markdown footnote definition line like [^label]: text.

```csharp
public string ToMarkdownFootnoteReference(this string label)
```
Create a Markdown footnote reference like [^label].

```csharp
public string ToMarkdownHeader(this string text, int level = 1)
```
Convert the given text into a Markdown ATX header line. The level is clamped to the 1..6 range; for example "Title" at level 2 produces "## Title" followed by a new line.

```csharp
public static string ToMarkdownHorizontalRule(int n = 3)
```
Create a Markdown horizontal rule of the given number of '-' characters (minimum 3).

```csharp
public static string ToMarkdownHorizontalRule_Asterisks(int n = 3)
```
Create a Markdown horizontal rule of the given number of '*' characters (minimum 3).

```csharp
public static string ToMarkdownHorizontalRule_Hyphens(int n = 3)
```
Create a Markdown horizontal rule of the given number of '-' characters (minimum 3).

```csharp
public static string ToMarkdownHorizontalRule_Underscores(int n = 3)
```
Create a Markdown horizontal rule of the given number of '_' characters (minimum 3).

```csharp
public string ToMarkdownInlineCode(this string codeText, bool addSpaces = false)
```
Wrap the given text with Markdown inline code backticks, optionally padded with spaces like ` code `.

```csharp
public string ToMarkdownInlineImage(this string text, string url, string title = "")
```
Create a Markdown inline image like ![text](url "title").

```csharp
public string ToMarkdownInlineLink(this string text, string url, string title = "")
```
Create a Markdown inline link like [text](url "title").

```csharp
public static string ToMarkdownLineBreak()
```
Create a Markdown hard line break marker: exactly two trailing spaces to append at the end of a line (the caller adds the new line).

```csharp
public string ToMarkdownOrderedItem(this string text, int number = 1, int level = 1)
```
Convert the given text into a Markdown ordered list item like "1. text". The level is clamped to the 1..6 range and nested levels are indented 3 spaces per level beyond 1.

```csharp
public string ToMarkdownReference(this string refText, string url, string title = "")
```
Create a Markdown link reference definition like [refText]: url "title".

```csharp
public string ToMarkdownReferenceImage(this string text, string refText)
```
Create a Markdown reference image like ![text][refText].

```csharp
public string ToMarkdownReferenceImage(this string text, int refNumber)
```
Create a Markdown numeric reference image like ![text][1].

```csharp
public string ToMarkdownReferenceLink(this string refText)
```
Create a Markdown reference shortcut link like [refText].

```csharp
public string ToMarkdownReferenceLink(this string text, string refText)
```
Create a Markdown reference link like [text][refText].

```csharp
public string ToMarkdownReferenceLink(this string text, int refNumber)
```
Create a Markdown numeric reference link like [text][1].

```csharp
public string ToMarkdownStrikethrough(this string text)
```
Wrap the given text with Markdown strikethrough markers. For example "text" becomes "~~text~~".

```csharp
public string ToMarkdownStrongEmphasis(this string text, bool asterisks = false)
```
Wrap the given text with Markdown strong emphasis markers ('__' by default, or '**' when asterisks is true). For example "text" becomes "__text__".

```csharp
public MarkdownTable ToMarkdownTable<T>(this T[,] items)
```

```csharp
public static MarkdownTable ToMarkdownTable<T>(T[] items)
```

```csharp
public MarkdownTable ToMarkdownTable<T>(this IEnumerable<T> items, bool useAsColumnTitles)
```

```csharp
public string ToMarkdownTaskItem(this string text, bool isCompleted = false, int level = 1)
```
Convert the given text into a GFM task list item like "- [x] text" or "- [ ] text". The level is clamped to the 1..6 range and nested levels are indented 2 spaces per level beyond 1 like bullet items.

```csharp
public string ToMarkdownUnderlinedHeader(this string text, int level = 1)
```
Convert the given text into a Markdown setext (underlined) header. Level 1 underlines the text with '=' characters and level 2 with '-' characters.

```csharp
public string ToMarkdownUrl(this string url)
```
Create a Markdown auto-link wrapping the URL in angle brackets like <url>.

## `TextComposerLib.Text.Markdown.Tables`

### MarkdownTable

```csharp
public class MarkdownTable
```

A Markdown pipe table: a set of named columns, each a list of cell texts with an optional title and alignment. The table renders as a title row, an alignment separator row, and one row per table row, all in the pipe format like "| a | b |".

**Constructors**

```csharp
public MarkdownTable()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<MarkdownTableColumn> Columns { get; }` | The columns of this table ordered by their column index |
| `public int ColumnsCount { get; }` | The number of columns in this table |
| `public MarkdownTableColumn Item { get; }` |  |
| `public MarkdownTableColumn Item { get; }` |  |
| `public int MarkdownHeight { get; }` | The total number of rendered rows of this table (title, separator, and data rows) |
| `public IEnumerable<string> MarkdownRows { get; }` | The Markdown data rows of this table, like "\| a \| b \|", one per table row |
| `public string MarkdownSeparator { get; }` | The Markdown alignment separator row of this table, like "\|:---:\|:---:\|" |
| `public string MarkdownTitle { get; }` | The Markdown title row of this table, like "\| a \| b \|" |
| `public int MarkdownWidth { get; }` | The total number of characters of the widest rendered row of this table |
| `public int RowsCount { get; }` | The number of rows in this table (the maximum cell count over all columns) |

**Methods**

```csharp
public MarkdownTableColumn AddColumn(string name, string title = "")
```
Add a new column with the given name and optional title. Adding a column with an existing name replaces that column (keeping its position) with an empty one.

```csharp
public MarkdownTableColumn AddColumn(string name, MarkdownTableColumnAlignment alignment, string title = "")
```
Add a new column with the given name, alignment, and optional title. Adding a column with an existing name replaces that column (keeping its position) with an empty one.

```csharp
public MarkdownTable Clear()
```
Remove all columns from this table

```csharp
public bool RemoveColumn(string name)
```
Remove the column with the given name from this table

```csharp
public bool RemoveColumn(int index)
```
Remove the column with the given index from this table

```csharp
public MarkdownTable SetColumnIndex(string name, int newIndex)
```
Change the index of the column with the given name, shifting the indices of the columns between the old and new positions

```csharp
public MarkdownTable SetColumnIndex(int oldIndex, int newIndex)
```
Change the index of the column with the given old index, shifting the indices of the columns between the old and new positions

```csharp
public string ToString()
```
Render this table as Markdown: the title row, the alignment separator row, and one line per data row, each ending with a new line

```csharp
public bool TryGetColumn(string name, MarkdownTableColumn out column)
```

```csharp
public bool TryGetColumn(int index, MarkdownTableColumn out column)
```

### MarkdownTableColumn

```csharp
public class MarkdownTableColumn : System.Collections.Generic.List<string>, IList<string>, ICollection<string>, IEnumerable<string>, IEnumerable, IList, ICollection, IReadOnlyList<string>, IReadOnlyCollection<string>
```

A single column of a `MarkdownTable` : a list of cell texts with a name, an optional rendered title, and a cell alignment. Cells are padded to the column's Markdown width (at least 5 characters) when rendered.

**Properties**

| Signature | Description |
| --- | --- |
| `public MarkdownTableColumnAlignment ColumnAlignment { get; set; }` | The alignment of the cells inside this column (default is center) |
| `public int ColumnIndex { get; }` | The order of this column inside its parent table |
| `public string ColumnName { get; }` | The unique name of this column inside its parent table |
| `public string ColumnTitle { get; set; }` | The title text rendered in the title row of the table |
| `public IEnumerable<string> MarkdownItems { get; }` | The cell texts of this column, each escaped for safe rendering inside a table row and padded to the column's Markdown width |
| `public string MarkdownSeparator { get; }` | The alignment separator row text of this column, like ":---:" for centered cells |
| `public string MarkdownTitle { get; }` | The title of this column, escaped for safe rendering inside a table row and padded to the column's Markdown width |
| `public int MarkdownWidth { get; }` | The rendered width of this column: the maximum of 5, the title length, and the longest non-empty escaped cell length (widths are computed from the escaped text that is actually rendered) |

**Methods**

```csharp
public string MarkdownItem(int index)
```
Get the cell text at the given row index, escaped for safe rendering inside a table row and padded to the column's Markdown width; out-of-range rows render as spaces

### MarkdownTableColumnAlignment

```csharp
public enum MarkdownTableColumnAlignment : System.Enum, IComparable, ISpanFormattable, IFormattable, IConvertible
```

The horizontal alignment of the cell texts inside a Markdown table column

**Values**

| Name | Description |
| --- | --- |
| `Left` | The column separator uses only dashes, like "-----" |
| `Center` | The column separator is surrounded by colons, like ":---:" |
| `Right` | The column separator ends with a colon, like "----:" |

## `TextComposerLib.Text.Parametric`

### IParametricTextComposerValueSource

```csharp
public interface IParametricTextComposerValueSource
```

Any class implementing this interface can be used to fill the values of parameters of a parametric text composer object

**Methods**

```csharp
public bool ContainsParameter(string paramName)
```
Returns true if a parameter with the given name is available from this source

```csharp
public string GetParameterValue(string paramName)
```
Get the value of the parameter with the given name from this source

```csharp
public Dictionary<string, string> ToParametersDictionary()
```
Get a dictionary of all parameter names and values available from this source

```csharp
public bool TryGetParameterValue(string paramName, string out paramValue)
```

### ParametricTemplate

```csharp
public class ParametricTemplate
```

A ready-made parametric template for generating a C# property bound to a private field, based on the type_name, js_var_name, and cs_var_name parameters

**Constructors**

```csharp
public ParametricTemplate()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public string CsVarName { get; set; }` | The C# name of the public property |
| `public string JsVarName { get; set; }` | The JavaScript-style name of the private backing field |
| `public string TypeName { get; set; }` | The name of the property type |

**Methods**

```csharp
public ParametricTemplate ClearParameters()
```
Set all parameters of this template to empty strings

```csharp
public ParametricTemplate SetTypeName(string typeName)
```
Set the name of the property type

```csharp
public string ToString()
```
Generate the C# property text from the current parameters values

### ParametricTextComposer

```csharp
public class ParametricTextComposer : ITextComposer
```

A text template with named parameters delimited inside the template text by a left and right delimiter (default "#" and "#", for example "#name#"). Parameter values are bound through the indexer or the SetParametersValues methods and the final text is produced by GenerateText, optionally aligning the continuation lines of multi-line parameter values under the parameter placeholder.

**Constructors**

```csharp
public ParametricTextComposer()
```
Create a parametric text composer with the default delimiters # # and empty template text

```csharp
public ParametricTextComposer(string templateText)
```
Create a parametric text composer with the default delimiters # #

```csharp
public ParametricTextComposer(string leftDelimiter, string rightDelimiter)
```
Create a parametric text composer with the given delimiters and empty template text

```csharp
public ParametricTextComposer(string leftDelimiter, string rightDelimiter, string templateText)
```
Create a parametric text composer with the given delimiters and template text; the parameters inside the template text are extracted automatically

**Properties**

| Signature | Description |
| --- | --- |
| `public bool AlignMultiLineParameterValues { get; set; }` | If true, when a parameter value has multiple lines the second and following lines are added with leading spaces equal to the characters before the parameter placeholder up to the beginning of line |
| `public bool IgnoreUndefinedParameters { get; set; }` | If true (the dafault) reading and writting values to parameters not defined in the template is ignored and no errors are raised |
| `public string Item { get; set; }` |  |
| `public string LeftDelimiter { get; }` | The left delimiter for the template parameters inside the template text |
| `public IEnumerable<string> Parameters { get; }` | A list of parameter names for this template |
| `public string RightDelimiter { get; }` | The right delimiter for the template parameters inside the template text |
| `public string TemplateText { get; }` | The template text |

**Methods**

```csharp
public ParametricTextComposer ClearBindings()
```
Set all template parameters values to empty strings

```csharp
public bool ContainsParameter(string paramName)
```
Returns true if the template contains a parameter with the given name

```csharp
public string GenerateCSharpClass(string className = "ParametricTemplate")
```
Generate the C# source code of a class wrapping this template: private fields and public properties for each parameter, parameter set methods, a ClearBindings method, and a ToString method that generates the template text. All template objects used here are local to the call, so concurrent calls cannot interleave their parameter bindings

```csharp
public static string GenerateFrom(string leftDelimiter, string rightDelimiter, string templateText, string[] values)
```
Generate text from the given template text and template parameters values. The values are assigned to parameters in the order the parameter appears in the template text

```csharp
public string GenerateText()
```
Generate text from the template using the current values of the template parameters

```csharp
public string GenerateUsing(object[] values)
```
Bind the template parameters with the given values.ToString() in the same order of parameter use inside template text then generate the text from the template

```csharp
public string GenerateUsing(string[] values)
```
Bind the template parameters with the given values in the same order of parameter use inside template text then generate the text from the template

```csharp
public ParametricTextComposer LoadTemplateText(string filePath)
```
Change the template text and automatically extract the parameters by loading text from a given file. All previous parameter bindings are deleted

```csharp
public ParametricTextComposer SetDelimiters(string leftRightDelimiter)
```
Change the parameter name delimiters and automatically extract the parameters. All previous bindings are deleted

```csharp
public ParametricTextComposer SetDelimiters(string leftDelimiter, string rightDelimiter)
```
Change the parameter name delimiters and automatically extract the parameters. All previous bindings are deleted

```csharp
public ParametricTextComposer SetParametersValues(string[] paramsValues)
```
Override parameters values using the supplied parameters values in the paramsValues array where the even indexed strings in the array are parameter names and the odd indexed strings are their values

```csharp
public ParametricTextComposer SetParametersValues(object[] paramsValues)
```
Override parameters values using the supplied parameters values in the paramsValues array where the even indexed strings in the array are parameter names and the odd indexed strings are thier values The strings are extracted using ToString() on each array item

```csharp
public ParametricTextComposer SetParametersValues(IDictionary<string, string> paramsValues)
```

```csharp
public ParametricTextComposer SetParametersValues(IParametricTextComposerValueSource paramsValues)
```
Override the parameters values using the given collection of list text builders where the key is the parameter name and the selected builder's output is the parameter value

```csharp
public ParametricTextComposer SetTemplate(string leftDelimiter, string rightDelimiter, string templateText)
```
Change the parameter name delimiters and the template text and automatically extract the parameters. All previous bindings are deleted

```csharp
public ParametricTextComposer SetTemplateText(string templateText)
```
Change the template text and automatically extract the parameters. All previous bindings are deleted

```csharp
public string ToString()
```
Get the template text of this composer (not the generated text)

### ParametricTextComposerCollection

```csharp
public class ParametricTextComposerCollection : IDictionary<string, ParametricTextComposer>, ICollection<KeyValuePair<string, ParametricTextComposer>>, IEnumerable<KeyValuePair<string, ParametricTextComposer>>, IEnumerable
```

A named collection of parametric text templates that can be parsed from a simple text format. The format is a "delimiters left right" directive line followed by "begin name" ... "end name" blocks; "//" comment lines and empty lines are ignored. The IgnoreUndefinedParameters and AlignMultiLineParameterValues settings apply to all contained templates.

**Constructors**

```csharp
public ParametricTextComposerCollection()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public bool AlignMultiLineParameterValues { get; set; }` | If true, when a parameter value has multiple lines the second and following lines are added with leading spaces equal to the characters before the parameter placeholder up to the beginning of line |
| `public int Count { get; }` | The number of templates in this collection |
| `public bool IgnoreUndefinedParameters { get; set; }` | If true (the dafault) reading and writting values to binding parameters not defined in the template is ignored and no errors are raised |
| `public bool IsReadOnly { get; }` | Always false |
| `public ParametricTextComposer Item { get; set; }` |  |
| `public ICollection<string> Keys { get; }` | The names of all templates in this collection |
| `public ICollection<ParametricTextComposer> Values { get; }` | The templates of this collection |

**Methods**

```csharp
public void Add(KeyValuePair<string, ParametricTextComposer> item)
```

```csharp
public void Add(string key, ParametricTextComposer value)
```
Add a template with the given name to this collection

```csharp
public void Clear()
```
Remove all templates from this collection

```csharp
public bool Contains(KeyValuePair<string, ParametricTextComposer> item)
```

```csharp
public bool ContainsKey(string key)
```
Returns true if a template with the given name exists in this collection

```csharp
public void CopyTo(KeyValuePair<string, ParametricTextComposer>[] array, int arrayIndex)
```

```csharp
public IEnumerator<KeyValuePair<string, ParametricTextComposer>> GetEnumerator()
```
Get an enumerator over the name/template pairs of this collection

```csharp
public void Parse(string text)
```
Parse the given text and add the templates it defines to this collection

```csharp
public void ParseFile(string filePath)
```
Read the given file and parse its contents, adding the templates it defines to this collection

```csharp
public bool Remove(string key)
```
Remove the template with the given name from this collection

```csharp
public bool Remove(KeyValuePair<string, ParametricTextComposer> item)
```

```csharp
public void SaveToFile(string filePath)
```
Save all templates of this collection into the given file using the collection file format, so it can be re-read later with `ParseFile(String)`

```csharp
public ParametricTextComposerCollection SubCollection(IEnumerable<string> templatesNames)
```

```csharp
public ParametricTextComposerCollection SubCollection(string[] templatesNames)
```
Create a new ParametricTextBuilderCollection object and add some templates from this object (by reference) to the new object

```csharp
public bool TryGetValue(string key, ParametricTextComposer out value)
```

### ParametricUtils

```csharp
public class ParametricUtils
```

Extension methods for generating text from single parametric templates and from all templates of a parametric template collection at once

**Methods** (extension methods)

```csharp
public Dictionary<string, string> GenerateText(this ParametricTextComposerCollection composer)
```
Generate text from each template based on the given parameters. This should be used if all templates parameters are properly initialized

```csharp
public string GenerateText(this ParametricTextComposer composer, object[] paramsValues)
```
Generate the given template text from the supplied parameters values

```csharp
public string GenerateText(this ParametricTextComposer composer, string[] paramsValues)
```
Generate the given template text from the supplied parameters values

```csharp
public string GenerateText(this ParametricTextComposer composer, IDictionary<string, string> paramsValues)
```

```csharp
public string GenerateText(this ParametricTextComposer composer, IParametricTextComposerValueSource paramsValues)
```
Generate the given template text from the supplied parameters values

```csharp
public Dictionary<string, string> GenerateText(this ParametricTextComposerCollection composer, object[] paramsValues)
```
Apply the given parameters values to all templates in this collection and generate text from each template based on the given parameters. This should be used if all templates use common or similar set of parameters

```csharp
public Dictionary<string, string> GenerateText(this ParametricTextComposerCollection composer, string[] paramsValues)
```
Apply the given parameters values to all templates in this collection and generate text from each template based on the given parameters. This should be used if all templates use common or similar set of parameters

```csharp
public Dictionary<string, string> GenerateText(this ParametricTextComposerCollection composer, IDictionary<string, string> paramsValues)
```

```csharp
public Dictionary<string, string> GenerateText(this ParametricTextComposerCollection composer, IParametricTextComposerValueSource paramsValues)
```
Apply the given parameters values to all templates in this collection and generate text from each template based on the given parameters. This should be used if all templates use common or similar set of parameters

```csharp
public string GenerateText(this ParametricTextComposer composer, string paramName, object paramValue)
```
Generate the given template text from the supplied parameters values

```csharp
public string GenerateText(this ParametricTextComposer composer, string paramName, string paramValue)
```
Generate the given template text from the supplied parameters values

```csharp
public Dictionary<string, string> GenerateText(this ParametricTextComposerCollection composer, string paramName, object paramValue)
```
Apply the given parameters values to all templates in this collection and generate text from each template based on the given parameters. This should be used if all templates use common or similar set of parameters

```csharp
public Dictionary<string, string> GenerateText(this ParametricTextComposerCollection composer, string paramName, string paramValue)
```
Apply the given parameters values to all templates in this collection and generate text from each template based on the given parameters. This should be used if all templates use common or similar set of parameters

```csharp
public Dictionary<string, string> GenerateUsing(this ParametricTextComposerCollection composer, object[] paramsValues)
```
Apply the given parameters values to all templates in this collection and generate text from each template based on the given parameters. This should be used if all templates use common or similar set of parameters at least in their numbers and order

```csharp
public Dictionary<string, string> GenerateUsing(this ParametricTextComposerCollection composer, string[] paramsValues)
```
Apply the given parameters values to all templates in this collection and generate text from each template based on the given parameters. This should be used if all templates use common or similar set of parameters at least in their numbers and order

```csharp
public Dictionary<string, string> GenerateUsing(this ParametricTextComposerCollection composer, string paramName, object paramValue)
```
Apply the given parameters values to all templates in this collection and generate text from each template based on the given parameters. This should be used if all templates use common or similar set of parameters at least in their numbers and order

```csharp
public Dictionary<string, string> GenerateUsing(this ParametricTextComposerCollection composer, string paramName, string paramValue)
```
Apply the given parameters values to all templates in this collection and generate text from each template based on the given parameters. This should be used if all templates use common or similar set of parameters at least in their numbers and order

### StringSequenceTemplate

```csharp
public class StringSequenceTemplate : TextComposerLib.Text.Parametric.ParametricTextComposer, ITextComposer
```

A parametric text template for generating a sequence of strings with an increasing index. The default template is "#name##index#", for example "item0", "item1", ...

**Constructors**

```csharp
public StringSequenceTemplate()
```
Create a string sequence template with the default template "#name##index#"

```csharp
public StringSequenceTemplate(string templateText)
```
Create a string sequence template with the given template text and default delimiters

```csharp
public StringSequenceTemplate(string leftDelimiter, string rightDelimiter)
```
Create a string sequence template with the given delimiters and empty template text

```csharp
public StringSequenceTemplate(string leftDelimiter, string rightDelimiter, string templateText)
```
Create a string sequence template with the given delimiters and template text

**Properties**

| Signature | Description |
| --- | --- |
| `public string IndexFormatString { get; set; }` | The format string used to format the index value, or null to use the default format |
| `public int IndexValue { get; set; }` | The current index value; incremented each time the next string is generated |
| `public string NameParamValue { get; set; }` | Get or set the value of the name parameter |

**Methods**

```csharp
public void ClearFormatStrings()
```
Remove the index format string so the default format is used

```csharp
public string GenerateNextString()
```
Bind the name and formatted index parameters, increment the index, and generate the next string in the sequence

### UniqueNameComposer

```csharp
public class UniqueNameComposer : TextComposerLib.Text.Parametric.ParametricTextComposer, ITextComposer
```

A parametric text template for generating unique names from base names. The first request for a base name returns it unchanged; later requests append an increasing index using the default template "#name##index#", for example "item", "item1", "item2", ...

**Constructors**

```csharp
public UniqueNameComposer()
```
Create a unique name composer with the default template "#name##index#"

```csharp
public UniqueNameComposer(string leftDelimiter, string rightDelimiter)
```
Create a unique name composer with the given delimiters and default template text

```csharp
public UniqueNameComposer(string leftDelimiter, string rightDelimiter, string templateText)
```
Create a unique name composer with the given delimiters and template text

**Properties**

| Signature | Description |
| --- | --- |
| `public string IndexFormatString { get; set; }` | The format string used to format the appended index, or null to use the default format |
| `public string IndexParamValue { get; set; }` | Get or set the value of the index parameter |
| `public string NameParamValue { get; set; }` | Get or set the value of the name parameter |

**Methods**

```csharp
public string GetUniqueName(string baseName)
```
Get a unique name derived from the given base name: the base name itself when first requested, or the base name with an appended increasing index otherwise

```csharp
public void Reset()
```
Clear all previously generated names and reset the template parameters values

## `TextComposerLib.Text.Region`

### IRcRegion

```csharp
public interface IRcRegion : IRcTemplatePart
```

The main interface for both fixed and slot text regions

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsFixed { get; }` | True if the text region is fixed |
| `public bool IsSlot { get; }` | True if the text region is a slot |

### IRcTag

```csharp
public interface IRcTag : IRcTemplatePart
```

The main interface for both fixed and slot text tags inside slot text regions

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsFixed { get; }` | True if the tag is fixed |
| `public bool IsSlot { get; }` | True if the tag is a slot |

### IRcTemplatePart

```csharp
public interface IRcTemplatePart
```

A part of a region text template: the whole template, one of its regions, or one of the tags inside a slot region. Each part exposes its text lines in three views.

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<string> GeneratedTextLines { get; }` | The unmarked text lines inside the tag |
| `public IEnumerable<string> TemplateTextLines { get; }` | The marked text lines inside the tag |
| `public IEnumerable<string> TextLines { get; }` | The text lines inside the tag |

### RcFixedRegion

```csharp
public class RcFixedRegion : IRcRegion, IRcTemplatePart
```

A fixed region of text that will be preserved in the final generated text

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<string> GeneratedTextLines { get; }` | The generated text lines of this region (same as `TextLines` ) |
| `public bool IsFixed { get; }` | Always true: this region is fixed text |
| `public bool IsSlot { get; }` | Always false: this region is not a slot |
| `public IEnumerable<string> TemplateTextLines { get; }` | The template text lines of this region (same as `TextLines` ) |
| `public IEnumerable<string> TextLines { get; }` | The text lines of this region (fixed regions have a single view of their lines) |

**Methods**

```csharp
public RcFixedRegion AddText(string text, string linePrefix = null)
```
Add text to this region

```csharp
public RcFixedRegion AddTextLines(IEnumerable<string> textLines)
```

```csharp
public RcFixedRegion AddTextLines(string[] textLines)
```
Add text lines to this region

```csharp
public RcFixedRegion ClearText()
```
Clear all text in this region

```csharp
public RcFixedRegion CreateCopy()
```
Create an exact copy of this region

```csharp
public RcFixedRegion SetText(string text, string linePrefix = null)
```
Set text of this region

```csharp
public string ToString()
```
Get the text lines of this region, each terminated by a new line

### RcFixedTag

```csharp
public class RcFixedTag : IRcTag, IRcTemplatePart
```

This class is a fixed text tag inside a slot text region

**Properties**

| Signature | Description |
| --- | --- |
| `public string BeginTagLine { get; }` | The text line marking the baginning of this tag |
| `public RcLineMarker FixedTagMarker { get; }` | The marker of a fixed tag inside a slot region |
| `public IEnumerable<string> GeneratedTextLines { get; }` | The generated text lines of this tag (its fixed lines without the marker line) |
| `public bool IsFixed { get; }` | Always true: this tag is fixed text |
| `public bool IsSlot { get; }` | Always false: this tag is not a slot |
| `public IEnumerable<string> TemplateTextLines { get; }` | The template text lines of this tag (same as `TextLines` ) |
| `public IEnumerable<string> TextLines { get; }` | All text lines of this tag: its begin marker line followed by its fixed text lines |

**Methods**

```csharp
public RcFixedTag AddText(string text, string linePrefix = null)
```
Add text to this tag

```csharp
public RcFixedTag AddTextLines(IEnumerable<string> textLines)
```

```csharp
public RcFixedTag AddTextLines(string[] textLines)
```
Add text lines to this tag

```csharp
public RcFixedTag ClearText()
```
Clear all text of this tag

```csharp
public RcFixedTag SetText(string text, string linePrefix = null)
```
Set text of this tag

```csharp
public string ToString()
```
Get all text lines of this tag joined by the environment new line

### RcLineMarker

```csharp
public class RcLineMarker
```

This class represents a starting marker for a text line

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsReady { get; }` | True if this marker contains useful information |
| `public string MarkerName { get; }` | The descriptive name of this marker |
| `public string MarkerText { get; set; }` | Get or set the marker parts that should be separated by spaces |

**Methods**

```csharp
public void Reset()
```
Clear marker text

```csharp
public string ToString()
```
Get the marker text of this line marker

### RcSlotRegion

```csharp
public class RcSlotRegion : IRcRegion, IRcTemplatePart
```

A slot region of text that will be modified in the final generated text

**Properties**

| Signature | Description |
| --- | --- |
| `public string BeginRegionLine { get; }` | The text line marking the end of this slot region |
| `public string EndRegionLine { get; }` | The text line marking the end of this slot region |
| `public IRcTag FirstTag { get; }` | The first tag of this region, or null when the region has no tags |
| `public RcLineMarker FixedTagMarker { get; }` | The marker of a fixed tag inside this slot region |
| `public IEnumerable<RcFixedTag> FixedTags { get; }` | The fixed text tags of this region |
| `public IEnumerable<string> GeneratedTextLines { get; }` | The generated text lines of this region (the generated lines of all its tags, without the marker lines) |
| `public bool IsFixed { get; }` | Always false: this region is not fixed text |
| `public bool IsSlot { get; }` | Always true: this region is a slot |
| `public RcLineMarker JoinSlotTagsBeginMarker { get; }` | The marker of the begin line of a joined multi-line slot tag |
| `public RcLineMarker JoinSlotTagsEndMarker { get; }` | The marker of the end line of a joined multi-line slot tag |
| `public IRcTag LastTag { get; }` | The last tag of this region, or null when the region has no tags |
| `public string LinePrefix { get; }` | A prefix to each line in the generated text |
| `public RcLineMarker RegionBeginMarker { get; }` | The marker at the beginning of a slot region |
| `public RcLineMarker RegionEndMarker { get; }` | The marker at the end of a slot region |
| `public RcLineMarker SlotTagMarker { get; }` | The marker of a slot tag inside this slot region |
| `public IEnumerable<RcSlotTag> SlotTags { get; }` | The slot tags of this region |
| `public IEnumerable<IRcTag> Tags { get; }` | The text lines generated inside this slot region |
| `public int TagsCount { get; }` | The number of tags in this region |
| `public string TagString { get; }` | A tag text associated with this slot region |
| `public IEnumerable<string> TemplateTextLines { get; }` | The template text lines of this region: its begin marker line, the template text lines of all its tags, and its end marker line |
| `public IEnumerable<string> TextLines { get; }` | All text lines of this region: its begin marker line, the text lines of all its tags, and its end marker line |

**Methods**

```csharp
public RcFixedTag AddFixedText(string text, string linePrefix = null)
```
Add fixed text to this region

```csharp
public RcFixedTag AddFixedTextLines(IEnumerable<string> textLines)
```

```csharp
public RcFixedTag AddFixedTextLines(string[] textLines)
```
Add fixed text lines to this region

```csharp
public RcSlotTag AddSlotTag(string tagString, string linePrefix = null)
```
Add a slot tag to this region

```csharp
public RcSlotRegion Clear()
```
Clear this region including tag string and line prefix data

```csharp
public RcSlotRegion ClearTags()
```
Clear tags of this region

```csharp
public string ToString()
```
Get all text lines of this region joined by the environment new line

```csharp
public string VerifyMarkers()
```
Verify that all line markers are well defined and have no conflicts

### RcSlotTag

```csharp
public class RcSlotTag : IRcTag, IRcTemplatePart
```

This class is a slot text tag inside a slot text region

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<string> GeneratedTextLines { get; }` | The generated text lines of this tag (without the marker lines) |
| `public bool IsFixed { get; }` | Always false: this tag is not fixed text |
| `public bool IsMultiLine { get; }` | True if the TagString spans multiple lines |
| `public bool IsSingleLine { get; }` | True if the TagString spans one line only |
| `public bool IsSlot { get; }` | Always true: this tag is a slot |
| `public RcLineMarker JoinSlotTagsBeginMarker { get; }` | The marker of begin joining several slot tags into a single multi-line slot tag inside a slot region |
| `public RcLineMarker JoinSlotTagsEndMarker { get; }` | The marker of end joining several slot tags into a single multi-line slot tag inside a slot region |
| `public string LinePrefix { get; }` | A fixed whitespace to be prefixed to each line in the generated text |
| `public RcLineMarker SlotTagMarker { get; }` | The marker of a slot tag inside a slot region |
| `public string TagString { get; set; }` | A tag text associated with this slot tag |
| `public IEnumerable<string> TemplateTextLines { get; }` | The template text lines of this tag: the join markers (for a multi-line tag) and one slot tag marker line per tag string line |
| `public IEnumerable<string> TextLines { get; }` | All text lines of this tag: the join markers (for a multi-line tag), one slot tag marker line per tag string line, and the generated text lines |

**Methods**

```csharp
public RcSlotTag AddGeneratedText(string tsxt)
```
Add generated text to this tag

```csharp
public RcSlotTag AddGeneratedTextLines(IEnumerable<string> textLines)
```

```csharp
public RcSlotTag AddGeneratedTextLines(string[] textLines)
```
Add generated text lines of to this tag

```csharp
public RcSlotTag ClearGeneratedText()
```
Clear the generated text of this tag

```csharp
public RcSlotTag SetGeneratedText(string text)
```
Set the generated text of this slot tag

```csharp
public RcSlotTag SetGeneratedTextLines(IEnumerable<string> textLines)
```

```csharp
public RcSlotTag SetGeneratedTextLines(string[] textLines)
```
Set the generated text lines of this slot tag

```csharp
public string ToString()
```
Get all text lines of this tag joined by the environment new line

### RcTemplate

```csharp
public class RcTemplate : IRcTemplatePart
```

This template can be used to inject text at specific regions in a text template Each region may contain several tags where text can be generated based on the tag strings The processing of text is line-by-line. This is suitable for creating code injection template engines

**Constructors**

```csharp
public RcTemplate()
```
Create an empty region template with the default line markers

**Properties**

| Signature | Description |
| --- | --- |
| `public IRcRegion FirstRegion { get; }` | The first region of this template, or null when the template has no regions |
| `public IEnumerable<RcFixedRegion> FixedRegions { get; }` | The fixed regions of this template |
| `public RcLineMarker FixedTagMarker { get; }` | The marker of a fixed tag inside a slot region |
| `public IEnumerable<string> GeneratedTextLines { get; }` | The generated text lines of this template (the generated text lines of all its regions in order) |
| `public RcLineMarker JoinSlotTagsBeginMarker { get; }` | The marker of begin joining several slot tags into a single multi-line slot tag inside a slot region |
| `public RcLineMarker JoinSlotTagsEndMarker { get; }` | The marker of end joining several slot tags into a single multi-line slot tag inside a slot region |
| `public IRcRegion LastRegion { get; }` | The last region of this template, or null when the template has no regions |
| `public RcLineMarker RegionBeginMarker { get; }` | The marker at the beginning of a slot region |
| `public RcLineMarker RegionEndMarker { get; }` | The marker at the end of a slot region |
| `public IEnumerable<IRcRegion> Regions { get; }` | The regions of this template |
| `public int RegionsCount { get; }` | The number of regions in this template |
| `public IEnumerable<RcSlotRegion> SlotRegions { get; }` | The slot region of this template where text can be injected |
| `public RcLineMarker SlotTagMarker { get; }` | The marker of a slot tag inside a slot region |
| `public IEnumerable<string> TemplateTextLines { get; }` | The template text lines of this template (the template text lines of all its regions in order) |
| `public IEnumerable<string> TextLines { get; }` | All text lines of this template (the text lines of all its regions in order) |

**Methods**

```csharp
public RcFixedRegion AddFixedRegion(string text, string linePrefix = null)
```
Add fixed text at the end of this template. Returns null when the text is null or empty and no region is created

```csharp
public RcFixedRegion AddFixedRegionLines(IEnumerable<string> textLines)
```

```csharp
public RcFixedRegion AddFixedRegionLines(string[] textLines)
```
Add the given text lines as a fixed region at the end of this template

```csharp
public RcSlotRegion AddSlotRegion(string tagString, string linePrefix = null)
```
Add a slot region at the end of this template

```csharp
public RcTemplate ClearRegions()
```
Remove all regions from this template

```csharp
public RcTemplate CreateCopy()
```
Create an exact copy of this template

```csharp
public string ToString()
```
Get all text lines of this template joined by the environment new line

```csharp
public RcTemplate TransformUsing(RcTemplateProcessor composer)
```
Use the given region composer to visit all regions and tags in this template making changes to the template that include, but not limited to, generating text based on tag strings inside slot tags

```csharp
public string VerifyMarkers()
```
Verify that all line markers are well defined and have no conflicts

### RcTemplateProcessor

```csharp
public class RcTemplateProcessor
```

This class can be used to operate on a region template to change any of its contents

**Methods**

```csharp
public RcTemplate TransformTemplate(RcTemplate template)
```
Visit all regions and tags in the given template making changes to the template that include, but not limited to, generating text based on tag strings inside slot tags

### RegionComposer

```csharp
public class RegionComposer
```

This composer holds a region template object and some methods to manipulate its structure and generate text inside its slot tags

**Constructors**

```csharp
public RegionComposer()
```
Create a region composer with a new empty region template

**Properties**

| Signature | Description |
| --- | --- |
| `public RcTemplate Template { get; }` | The region template of this composer |

**Methods**

```csharp
public string GenerateText(Func<string, string> transFunc)
```

```csharp
public string GenerateText(Dictionary<string, string> transDict)
```

```csharp
public string GenerateText(ITextExpressionVisitor<string> transFunc)
```

```csharp
public string ToString()
```
Get the full text of the template of this composer (same as GenerateText with no transformation applied to previously generated tags)

```csharp
public RcTemplate UpdateTemplate(RcTemplateProcessor templateProcessor)
```
Update the structure of the region template using the given template processor

```csharp
public RcTemplate UpdateTemplate(string templateText)
```
Update the structure of the region template by directly parsing template text

### RegionUtils

```csharp
public class RegionUtils
```

Extension methods for reading the text of region template parts and for parsing region template text into regions and tags

**Methods** (extension methods)

```csharp
public string GetGeneratedText(this IRcTemplatePart region)
```
Get the full generated text of the given template part: its generated text lines joined by the environment new line

```csharp
public string GetTemplateText(this IRcTemplatePart region)
```
Get the full template text of the given template part: its template text lines joined by the environment new line

```csharp
public string GetText(this IRcTemplatePart region)
```
Get the full text of the given template part: its text lines joined by the environment new line

```csharp
public RcSlotRegion ParseTemplate(this RcSlotRegion region, string templateText)
```
Parse the given text template to add tags to a slot region if template syntax is correct

```csharp
public RcTemplate ParseTemplate(this RcTemplate template, string templateText)
```
Parse the given text to add regions to a region template if text syntax is correct

## `TextComposerLib.Text.Structured`

### DictionaryTextComposer

```csharp
public class DictionaryTextComposer : IDictionary<string, StructuredTextItem>, ICollection<KeyValuePair<string, StructuredTextItem>>, IEnumerable<KeyValuePair<string, StructuredTextItem>>, IEnumerable, IStructuredTextComposer, ITextComposer
```

A structured text composer based on a dictionary of key to `StructuredTextItem` mappings. The final text is FinalPrefix followed by the entries (each rendered as KeyPrefix + key + KeySuffix + item prefix/text/suffix) separated by `Separator` , followed by FinalSuffix.

**Constructors**

```csharp
public DictionaryTextComposer()
```
Create an empty dictionary text composer with an empty separator and affixes

```csharp
public DictionaryTextComposer(string separator)
```
Create an empty dictionary text composer with the given separator

**Properties**

| Signature | Description |
| --- | --- |
| `public string ActiveItemPrefix { get; set; }` | The prefix of the value items added through the Add methods |
| `public string ActiveItemSuffix { get; set; }` | The suffix of the value items added through the Add methods |
| `public int Count { get; }` | The number of items in this composer |
| `public string FinalPrefix { get; set; }` | The text inserted once before all entries in the final text |
| `public string FinalSuffix { get; set; }` | The text inserted once after all entries in the final text |
| `public bool IsReadOnly { get; }` | Always false |
| `public StructuredTextItem Item { get; set; }` |  |
| `public string KeyPrefix { get; set; }` | The text inserted before each entry's key in the final text |
| `public ICollection<string> Keys { get; }` | The keys of all items in this composer |
| `public string KeySuffix { get; set; }` | The text inserted after each entry's key in the final text |
| `public bool ReverseItems { get; set; }` | If true the entries are combined in reverse order in the final text |
| `public string Separator { get; set; }` | The text inserted between each two consecutive entries |
| `public bool UpdateByRemoveInsert { get; set; }` | If set to true updating an existing key will remove the entry then insert a new one into the internal dictionary. Note that .NET dictionaries may reuse the freed slot of the removed entry, so the entry order is NOT guaranteed to change and update order is not tracked; the insertion order of the enumeration may remain the same. |
| `public ICollection<StructuredTextItem> Values { get; }` | The items of all entries in this composer |

**Methods**

```csharp
public void Add(KeyValuePair<string, StructuredTextItem> item)
```

```csharp
public void Add(string key, StructuredTextItem value)
```
Add an item with the given key

```csharp
public void Add(string key, string value)
```
Add an item with the given key, wrapping the value with the active item prefix/suffix

```csharp
public void Add(string key, string prefix, string value, string suffix)
```
Add an item with the given key and the given item prefix/text/suffix

```csharp
public void Clear()
```
Remove all items from this composer

```csharp
public bool Contains(KeyValuePair<string, StructuredTextItem> item)
```

```csharp
public bool ContainsKey(string key)
```
Returns true if an item with the given key exists in this composer

```csharp
public void CopyTo(KeyValuePair<string, StructuredTextItem>[] array, int arrayIndex)
```

```csharp
public string Generate()
```
Generate the final text from all entries, each rendered as KeyPrefix + key + KeySuffix + item prefix/text/suffix, separated by the separator and surrounded by the final prefix/suffix

```csharp
public string Generate(Func<StructuredTextItem, string> itemFunc)
```

```csharp
public string Generate(Func<KeyValuePair<string, StructuredTextItem>, string> itemFunc)
```

```csharp
public string Generate(Func<string, string> keyFunc, Func<StructuredTextItem, string> valueFunc)
```

```csharp
public string Generate(Func<string, string> keyFunc, Func<string, string> valueFunc)
```

```csharp
public IEnumerator<KeyValuePair<string, StructuredTextItem>> GetEnumerator()
```
Get an enumerator over the key/value pairs of this composer

```csharp
public bool Remove(string key)
```
Remove the item with the given key from this composer

```csharp
public bool Remove(KeyValuePair<string, StructuredTextItem> item)
```

```csharp
public string ToString()
```
Get the final text of this composer (same as `Generate` )

```csharp
public bool TryGetValue(string key, StructuredTextItem out value)
```

### IStructuredTextComposer

```csharp
public interface IStructuredTextComposer
```

Common interface for all structured text composers. A structured composer holds a collection of text items and combines them into a final string using a separator between items, an optional prefix/suffix around each item, and an optional prefix/suffix around the whole result. For example items a,b,c with `Separator` ", " produce "a, b, c".

**Properties**

| Signature | Description |
| --- | --- |
| `public string ActiveItemPrefix { get; set; }` | The text inserted before each item in the final text |
| `public string ActiveItemSuffix { get; set; }` | The text inserted after each item in the final text |
| `public string FinalPrefix { get; set; }` | The text inserted once before all items in the final text |
| `public string FinalSuffix { get; set; }` | The text inserted once after all items in the final text |
| `public bool ReverseItems { get; set; }` | If true the items are combined in reverse order in the final text |
| `public string Separator { get; set; }` | The text inserted between each two consecutive items in the final text |

**Methods**

```csharp
public string Generate()
```
Generate the final string using default item conversion method

```csharp
public string Generate(Func<StructuredTextItem, string> itemFunc)
```

### ListComposerCollection

```csharp
public class ListComposerCollection : IDictionary<string, ListTextComposer>, ICollection<KeyValuePair<string, ListTextComposer>>, IEnumerable<KeyValuePair<string, ListTextComposer>>, IEnumerable, IParametricTextComposerValueSource
```

A named collection of `ListTextComposer` objects that can be configured as a group and used as a parameter value source for parametric text composers.

**Constructors**

```csharp
public ListComposerCollection()
```
Create an empty list composer collection

```csharp
public ListComposerCollection(string[] composersNames)
```
Create a list composer collection with an empty list composer for each given name

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of composers in this collection |
| `public bool IsReadOnly { get; }` | Always false |
| `public ListTextComposer Item { get; set; }` |  |
| `public ICollection<string> Keys { get; }` | The names of all composers in this collection |
| `public ICollection<ListTextComposer> Values { get; }` | The composers of this collection |

**Methods**

```csharp
public void Add(KeyValuePair<string, ListTextComposer> item)
```

```csharp
public void Add(string key, ListTextComposer value)
```
Add a list composer with the given name

```csharp
public ListTextComposer AddComposer(string key, string separator)
```
Create and add a new list composer with the given name and separator

```csharp
public void AddTextItems(Dictionary<string, string> itemsDict)
```

```csharp
public void Clear()
```
Remove all composers from this collection

```csharp
public void ClearText()
```
Clear the items of all list composers in this collection without removing the composers

```csharp
public bool Contains(KeyValuePair<string, ListTextComposer> item)
```

```csharp
public bool ContainsKey(string key)
```
Returns true if a composer with the given name exists in this collection

```csharp
public bool ContainsParameter(string paramName)
```
Returns true if a composer with the given parameter name exists in this collection

```csharp
public void CopyTo(KeyValuePair<string, ListTextComposer>[] array, int arrayIndex)
```

```csharp
public IEnumerator<KeyValuePair<string, ListTextComposer>> GetEnumerator()
```
Get an enumerator over the name/composer pairs of this collection

```csharp
public string GetParameterValue(string paramName)
```
Get the final generated text of the composer with the given parameter name

```csharp
public bool Remove(string key)
```
Remove the composer with the given name from this collection

```csharp
public bool Remove(KeyValuePair<string, ListTextComposer> item)
```

```csharp
public void SetFinalPostfix(string listPostfix)
```
Set the final suffix of all list composers in this collection

```csharp
public void SetFinalPrefix(string listPrefix)
```
Set the final prefix of all list composers in this collection

```csharp
public void SetItemPrefix(string itemPrefix)
```
Set the active item prefix of all list composers in this collection

```csharp
public void SetItemSuffix(string itemPostfix)
```
Set the active item suffix of all list composers in this collection

```csharp
public void SetSeparator(string separator)
```
Set the separator of all list composers in this collection

```csharp
public Dictionary<string, string> ToParametersDictionary()
```
Create a dictionary of parameter names to the final generated texts of all composers in this collection

```csharp
public bool TryGetParameterValue(string paramName, string out paramValue)
```

```csharp
public bool TryGetValue(string key, ListTextComposer out value)
```

### ListTextComposer

```csharp
public class ListTextComposer : System.Collections.Generic.List<StructuredTextItem>, IList<StructuredTextItem>, ICollection<StructuredTextItem>, IEnumerable<StructuredTextItem>, IEnumerable, IList, ICollection, IReadOnlyList<StructuredTextItem>, IReadOnlyCollection<StructuredTextItem>, IStructuredTextComposer, ITextComposer
```

A structured text composer based on a list of `StructuredTextItem` objects. The final text is FinalPrefix followed by the items (each rendered as prefix + text + suffix) separated by `Separator` , followed by FinalSuffix. For example items a,b,c with Separator ", " produce "a, b, c".

**Constructors**

```csharp
public ListTextComposer()
```
Create an empty list text composer with an empty separator and affixes

```csharp
public ListTextComposer(string separator)
```
Create an empty list text composer with the given separator

**Properties**

| Signature | Description |
| --- | --- |
| `public string ActiveItemPrefix { get; set; }` | The prefix added to each item added through the Add/AddRange methods |
| `public string ActiveItemSuffix { get; set; }` | The suffix added to each item added through the Add/AddRange methods |
| `public string FinalPrefix { get; set; }` | The text inserted once before all items in the final text |
| `public string FinalSuffix { get; set; }` | The text inserted once after all items in the final text |
| `public bool ReverseItems { get; set; }` | If true the items are combined in reverse order in the final text |
| `public string Separator { get; set; }` | The text inserted between each two consecutive items |

**Methods**

```csharp
public ListTextComposer Add()
```
Add a single empty item to the list

```csharp
public ListTextComposer Add(string item)
```
Add a single item wrapped with the active item prefix/suffix

```csharp
public ListTextComposer Add(StructuredTextItem item)
```
Add a single pre-built item as-is: the item keeps its own prefix/suffix and the active item prefix/suffix are not applied to it. This method hides the inherited `Add()` method but still adds the item to the list

```csharp
public ListTextComposer Add<T>(T item)
```

```csharp
public ListTextComposer AddIfNotEmpty(string item)
```
Add a single non-empty item wrapped with the active item prefix/suffix

```csharp
public ListTextComposer AddIfNotEmpty<T>(T item)
```

```csharp
public ListTextComposer AddRange(IEnumerable<string> items)
```

```csharp
public ListTextComposer AddRange<T>(IEnumerable<T> items)
```

```csharp
public ListTextComposer AddRange(string[] items)
```
Add all the given items wrapped with the active item prefix/suffix

```csharp
public ListTextComposer AddRange<T>(T[] items)
```

```csharp
public ListTextComposer AddRangeIfNotEmpty(IEnumerable<string> items)
```

```csharp
public ListTextComposer AddRangeIfNotEmpty<T>(IEnumerable<T> items)
```

```csharp
public ListTextComposer AddRangeIfNotEmpty(string[] items)
```
Add all the given non-empty items wrapped with the active item prefix/suffix

```csharp
public ListTextComposer AddRangeIfNotEmpty<T>(T[] items)
```

```csharp
public string Generate()
```
Generate the final text from all items, each rendered as prefix + text + suffix, separated by the separator and surrounded by the final prefix/suffix

```csharp
public string Generate(Func<StructuredTextItem, string> itemFunc)
```

```csharp
public string ToString()
```
Get the final text of this composer (same as `Generate` )

### PriorityQueueTextComposer<TPriority>

```csharp
public class PriorityQueueTextComposer<TPriority> : TextComposerLib.Structures.Queues.PriorityQueue<TPriority, StructuredTextItem>, ICollection<KeyValuePair<TPriority, StructuredTextItem>>, IEnumerable<KeyValuePair<TPriority, StructuredTextItem>>, IEnumerable, IStructuredTextComposer, ITextComposer
```

A structured text composer based on a priority queue of `StructuredTextItem` objects. The final text contains the items in priority order (smallest priority first, or largest first when `ReverseItems` is set) without consuming the queue. Each item is rendered as prefix + text + suffix, items are separated by `Separator` , and the whole result is wrapped in the final prefix/suffix.

**Constructors**

```csharp
public PriorityQueueTextComposer`1()
```
Create an empty priority queue text composer with an empty separator and affixes

```csharp
public PriorityQueueTextComposer`1(string separator)
```
Create an empty priority queue text composer with the given separator

**Properties**

| Signature | Description |
| --- | --- |
| `public string ActiveItemPrefix { get; set; }` | The prefix added to each item enqueued through the Enqueue methods |
| `public string ActiveItemSuffix { get; set; }` | The suffix added to each item enqueued through the Enqueue methods |
| `public string FinalPrefix { get; set; }` | The text inserted once before all items in the final text |
| `public string FinalSuffix { get; set; }` | The text inserted once after all items in the final text |
| `public bool ReverseItems { get; set; }` | If true the items are combined from the largest priority to the smallest |
| `public string Separator { get; set; }` | The text inserted between each two consecutive items |

**Methods**

```csharp
public PriorityQueueTextComposer<TPriority> Enqueue(TPriority priority)
```

```csharp
public PriorityQueueTextComposer<TPriority> Enqueue(TPriority priority, string item)
```

```csharp
public PriorityQueueTextComposer<TPriority> Enqueue<T>(TPriority priority, T item)
```

```csharp
public string Generate()
```
Generate the final text from all items in priority order (smallest priority first unless `ReverseItems` is set), separated by the separator and surrounded by the final prefix/suffix. The queue is not modified.

```csharp
public string Generate(Func<StructuredTextItem, string> itemFunc)
```

```csharp
public string ToString()
```
Get the final text of this composer (same as `Generate` )

### QueueTextComposer

```csharp
public class QueueTextComposer : System.Collections.Generic.Queue<StructuredTextItem>, IEnumerable<StructuredTextItem>, IEnumerable, ICollection, IReadOnlyCollection<StructuredTextItem>, IStructuredTextComposer, ITextComposer
```

A structured text composer based on a queue of `StructuredTextItem` objects. Items are generated in FIFO order; use `ReverseItems` to reverse that order. Each item is rendered as prefix + text + suffix, items are separated by `Separator` , and the whole result is wrapped in the final prefix/suffix.

**Constructors**

```csharp
public QueueTextComposer()
```
Create an empty queue text composer with an empty separator and affixes

```csharp
public QueueTextComposer(string separator)
```
Create an empty queue text composer with the given separator

**Properties**

| Signature | Description |
| --- | --- |
| `public string ActiveItemPrefix { get; set; }` | The prefix added to each item enqueued through the Enqueue/EnqueueRange methods |
| `public string ActiveItemSuffix { get; set; }` | The suffix added to each item enqueued through the Enqueue/EnqueueRange methods |
| `public string FinalPrefix { get; set; }` | The text inserted once before all items in the final text |
| `public string FinalSuffix { get; set; }` | The text inserted once after all items in the final text |
| `public bool ReverseItems { get; set; }` | If true the items are combined in reverse queue order |
| `public string Separator { get; set; }` | The text inserted between each two consecutive items |

**Methods**

```csharp
public QueueTextComposer Dequeue(int n)
```
Dequeue up to n items from the head of the queue

```csharp
public QueueTextComposer Enqueue()
```
Enqueue a single empty item

```csharp
public QueueTextComposer Enqueue(string item)
```
Enqueue a single item wrapped with the active item prefix/suffix

```csharp
public QueueTextComposer Enqueue<T>(T item)
```

```csharp
public QueueTextComposer EnqueueRange(IEnumerable<string> items)
```

```csharp
public QueueTextComposer EnqueueRange<T>(IEnumerable<T> items)
```

```csharp
public QueueTextComposer EnqueueRange(string[] items)
```
Enqueue all the given items wrapped with the active item prefix/suffix

```csharp
public QueueTextComposer EnqueueRange<T>(T[] items)
```

```csharp
public string Generate()
```
Generate the final text from all items in queue order (unless `ReverseItems` is set), separated by the separator and surrounded by the final prefix/suffix

```csharp
public string Generate(Func<StructuredTextItem, string> itemFunc)
```

```csharp
public string ToString()
```
Get the final text of this composer (same as `Generate` )

### SequenceTextComposer

```csharp
public class SequenceTextComposer : IEnumerable<string>, IEnumerable, IStructuredTextComposer, ITextComposer
```

A structured text composer based on a lazily evaluated sequence of strings. Each item is wrapped with the active item prefix/suffix, items are separated by `Separator` , and the whole result is wrapped in the final prefix/suffix. For example items a,b,c with Separator ", " and active affixes "["/"]" produce "[a], [b], [c]".

**Constructors**

```csharp
public SequenceTextComposer()
```
Create an empty sequence text composer

```csharp
public SequenceTextComposer(string separator)
```
Create an empty sequence text composer with the given separator

**Properties**

| Signature | Description |
| --- | --- |
| `public string ActiveItemPrefix { get; set; }` | The prefix added to each item in the final text |
| `public string ActiveItemSuffix { get; set; }` | The suffix added to each item in the final text |
| `public string FinalPrefix { get; set; }` | The text inserted once before all items in the final text |
| `public string FinalSuffix { get; set; }` | The text inserted once after all items in the final text |
| `public bool ReverseItems { get; set; }` | If true the items are combined in reverse order in the final text |
| `public string Separator { get; set; }` | The text inserted between each two consecutive items |

**Methods**

```csharp
public SequenceTextComposer Append(IEnumerable<string> sequence)
```

```csharp
public SequenceTextComposer Append(string[] sequence)
```
Append the given items to the sequence

```csharp
public SequenceTextComposer Append<T>(IEnumerable<T> sequence)
```

```csharp
public SequenceTextComposer Append<T>(T[] sequence)
```

```csharp
public SequenceTextComposer Clear()
```
Remove all items from this composer

```csharp
public string Generate()
```
Generate the final text from all items, each wrapped with the active item prefix/suffix, separated by the separator, and surrounded by the final prefix/suffix

```csharp
public string Generate(Func<StructuredTextItem, string> itemFunc)
```

```csharp
public string Generate(Func<string, string> itemFunc)
```

```csharp
public IEnumerator<string> GetEnumerator()
```
Get an enumerator over the items of this composer

```csharp
public string ToString()
```
Get the final text of this composer (same as `Generate` )

### StackTextComposer

```csharp
public class StackTextComposer : System.Collections.Generic.Stack<StructuredTextItem>, IEnumerable<StructuredTextItem>, IEnumerable, ICollection, IReadOnlyCollection<StructuredTextItem>, IStructuredTextComposer, ITextComposer
```

A structured text composer based on a stack of `StructuredTextItem` objects. Items are generated top-of-stack first (LIFO order); use `ReverseItems` to generate them bottom-first. Each item is rendered as prefix + text + suffix, items are separated by `Separator` , and the whole result is wrapped in the final prefix/suffix.

**Constructors**

```csharp
public StackTextComposer()
```
Create an empty stack text composer with an empty separator and affixes

```csharp
public StackTextComposer(string separator)
```
Create an empty stack text composer with the given separator

**Properties**

| Signature | Description |
| --- | --- |
| `public string ActiveItemPrefix { get; set; }` | The prefix added to each item pushed through the Push/PushRange methods |
| `public string ActiveItemSuffix { get; set; }` | The suffix added to each item pushed through the Push/PushRange methods |
| `public string FinalPrefix { get; set; }` | The text inserted once before all items in the final text |
| `public string FinalSuffix { get; set; }` | The text inserted once after all items in the final text |
| `public bool ReverseItems { get; set; }` | If true the items are combined in reverse stack order (bottom first) |
| `public string Separator { get; set; }` | The text inserted between each two consecutive items |

**Methods**

```csharp
public string Generate()
```
Generate the final text from all items in stack order (top first unless `ReverseItems` is set), separated by the separator and surrounded by the final prefix/suffix

```csharp
public string Generate(Func<StructuredTextItem, string> itemFunc)
```

```csharp
public StackTextComposer Pop(int n)
```
Pop up to n items from the top of the stack

```csharp
public StackTextComposer Push()
```
Push a single empty item onto the stack

```csharp
public StackTextComposer Push(string item)
```
Push a single item wrapped with the active item prefix/suffix

```csharp
public StackTextComposer Push<T>(T item)
```

```csharp
public StackTextComposer PushRange(IEnumerable<string> items)
```

```csharp
public StackTextComposer PushRange<T>(IEnumerable<T> items)
```

```csharp
public StackTextComposer PushRange<T>(T[] items)
```

```csharp
public StackTextComposer PushRange(string[] items)
```
Push all the given items wrapped with the active item prefix/suffix

```csharp
public string ToString()
```
Get the final text of this composer (same as `Generate` )

### StructuredTextComposerUtils

```csharp
public class StructuredTextComposerUtils
```

Factory and helper extension methods for the structured text composers: creating list, stack, queue, and sequence composers from item collections, and adding parametric template output to list composers

**Methods** (extension methods)

```csharp
public void Add(this ListTextComposer textBuilder, ParametricTextComposer template, object[] paramsValues)
```
Generate the given template text from the supplied parameters values and add its output to the given text builder

```csharp
public void Add(this ListTextComposer textBuilder, ParametricTextComposer template, string[] paramsValues)
```
Generate the given template text from the supplied parameters values and add its output to the given text builder

```csharp
public void Add(this ListTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> paramsValues)
```

```csharp
public void Add(this ListTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource paramsValues)
```
Generate the given template text from the supplied parameters values and add its output to the given text builder

```csharp
public ListComposerCollection AddTextItems(this ListComposerCollection textBuilder, ParametricTextComposerCollection templates, object[] paramsValues)
```
Generate a dictionary of names-values and add the values in the dictionary to the given text builders collection

```csharp
public ListComposerCollection AddTextItems(this ListComposerCollection textBuilder, ParametricTextComposerCollection templates, string[] paramsValues)
```
Generate a dictionary of names-values and add the values in the dictionary to the given text builders collection

```csharp
public ListComposerCollection AddTextItems(this ListComposerCollection textBuilder, ParametricTextComposerCollection templates, IDictionary<string, string> paramsValues)
```

```csharp
public ListComposerCollection AddTextItems(this ListComposerCollection textBuilder, ParametricTextComposerCollection templates, IParametricTextComposerValueSource paramsValues)
```
Generate a dictionary of names-values and add the values in the dictionary to the given text builders collection

```csharp
public ListTextComposer ComposeToList(this IEnumerable<string> items)
```

```csharp
public ListTextComposer ComposeToList(this IEnumerable<StructuredTextItem> items)
```

```csharp
public ListTextComposer ComposeToList<T>(this IEnumerable<T> items)
```

```csharp
public ListTextComposer ComposeToList(this IEnumerable<string> items, string separator)
```

```csharp
public ListTextComposer ComposeToList(this IEnumerable<StructuredTextItem> items, string separator)
```

```csharp
public ListTextComposer ComposeToList<T>(this IEnumerable<T> items, string separator)
```

```csharp
public ListTextComposer ComposeToList(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public ListTextComposer ComposeToList(this IEnumerable<StructuredTextItem> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public ListTextComposer ComposeToList<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public ListTextComposer ComposeToList(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public ListTextComposer ComposeToList<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public QueueTextComposer ComposeToQueue(this IEnumerable<string> items)
```

```csharp
public QueueTextComposer ComposeToQueue(this IEnumerable<StructuredTextItem> items)
```

```csharp
public QueueTextComposer ComposeToQueue<T>(this IEnumerable<T> items)
```

```csharp
public QueueTextComposer ComposeToQueue(this IEnumerable<string> items, string separator)
```

```csharp
public QueueTextComposer ComposeToQueue(this IEnumerable<StructuredTextItem> items, string separator)
```

```csharp
public QueueTextComposer ComposeToQueue<T>(this IEnumerable<T> items, string separator)
```

```csharp
public QueueTextComposer ComposeToQueue(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public QueueTextComposer ComposeToQueue(this IEnumerable<StructuredTextItem> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public QueueTextComposer ComposeToQueue<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public QueueTextComposer ComposeToQueue(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public QueueTextComposer ComposeToQueue<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public SequenceTextComposer ComposeToSequence(this IEnumerable<string> items)
```

```csharp
public SequenceTextComposer ComposeToSequence(this IEnumerable<StructuredTextItem> items)
```

```csharp
public SequenceTextComposer ComposeToSequence<T>(this IEnumerable<T> items)
```

```csharp
public SequenceTextComposer ComposeToSequence(this IEnumerable<string> items, string separator)
```

```csharp
public SequenceTextComposer ComposeToSequence(this IEnumerable<StructuredTextItem> items, string separator)
```

```csharp
public SequenceTextComposer ComposeToSequence<T>(this IEnumerable<T> items, string separator)
```

```csharp
public SequenceTextComposer ComposeToSequence(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public SequenceTextComposer ComposeToSequence(this IEnumerable<StructuredTextItem> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public SequenceTextComposer ComposeToSequence<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public SequenceTextComposer ComposeToSequence(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public SequenceTextComposer ComposeToSequence<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public StackTextComposer ComposeToStack(this IEnumerable<string> items)
```

```csharp
public StackTextComposer ComposeToStack(this IEnumerable<StructuredTextItem> items)
```

```csharp
public StackTextComposer ComposeToStack<T>(this IEnumerable<T> items)
```

```csharp
public StackTextComposer ComposeToStack(this IEnumerable<string> items, string separator)
```

```csharp
public StackTextComposer ComposeToStack(this IEnumerable<StructuredTextItem> items, string separator)
```

```csharp
public StackTextComposer ComposeToStack<T>(this IEnumerable<T> items, string separator)
```

```csharp
public StackTextComposer ComposeToStack(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public StackTextComposer ComposeToStack(this IEnumerable<StructuredTextItem> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public StackTextComposer ComposeToStack<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix)
```

```csharp
public StackTextComposer ComposeToStack(this IEnumerable<string> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public StackTextComposer ComposeToStack<T>(this IEnumerable<T> items, string separator, string finalPrefix, string finalSuffix, string itemPrefix, string itemSuffix)
```

```csharp
public void Insert(this ListTextComposer textBuilder, int index, ParametricTextComposer template, object[] paramsValues)
```
Generate the given template text from the supplied parameters values and add its output to the given text builder at the given index

```csharp
public void Insert(this ListTextComposer textBuilder, int index, ParametricTextComposer template, string[] paramsValues)
```
Generate the given template text from the supplied parameters values and add its output to the given text builder at the given index

```csharp
public void Insert(this ListTextComposer textBuilder, int index, ParametricTextComposer template, IDictionary<string, string> paramsValues)
```

```csharp
public void Insert(this ListTextComposer textBuilder, int index, ParametricTextComposer template, IParametricTextComposerValueSource paramsValues)
```
Generate the given template text from the supplied parameters values and add its output to the given text builder at the given index

```csharp
public StructuredTextItem ToTextItem(this IStructuredTextComposer composer, string text)
```
Create and initialize a StructuredTextItem object from the given input string using the active item prefix and suffix of the composer

```csharp
public StructuredTextItem ToTextItem<T>(this IStructuredTextComposer composer, T text)
```

```csharp
public StructuredTextItem ToTextItem(this string text, string prefix, string suffix)
```
Create and initialize a StructuredTextItem object from the given inputs

```csharp
public StructuredTextItem ToTextItem<T>(this T text, string prefix, string suffix)
```

### StructuredTextItem

```csharp
public class StructuredTextItem
```

A single text item inside a structured text composer. The item is rendered as Prefix + Text + Suffix in the final composed text.

**Constructors**

```csharp
public StructuredTextItem(string text)
```
Create a text item with empty prefix and suffix

```csharp
public StructuredTextItem(string prefix, string text, string suffix)
```
Create a text item with the given prefix, text, and suffix

**Properties**

| Signature | Description |
| --- | --- |
| `public static StructuredTextItem Empty { get; }` | A shared empty text item with empty prefix, text, and suffix |
| `public string Prefix { get; }` | The text inserted before this item's text |
| `public string Suffix { get; }` | The text inserted after this item's text |
| `public string Text { get; }` | The text of this item |

**Methods**

```csharp
public string ToString()
```
Get the full text of this item as Prefix + Text + Suffix

## `TextComposerLib.Text.Tabular`

### ArrayPrinter

```csharp
public class ArrayPrinter
```

Prints a 2D array of strings as a text table framed with box-drawing characters. Null cells are rendered as empty strings.

**Constructors**

```csharp
public ArrayPrinter()
```

**Methods**

```csharp
public static void PrintToConsole(string[,] arrValues)
```

```csharp
public static void PrintToStream(string[,] arrValues, StreamWriter writer)
```

### TableComposer

```csharp
public class TableComposer
```

A simple table composer: a 2D grid of string cells with per-row and per-column header info. The ToString method renders the table as aligned, fixed-width text. Layout rules: <list type="bullet"> <item>When `RenderByRows` is true (the default) each table row is rendered as one output line, preceded by a header line of column headers.</item> <item>When `RenderByColumns` is true the table is transposed before rendering: each table column becomes one output line (the row and column headers swap roles) and the same layout rules are then applied to the transposed grid.</item> <item>The first cell of each line is the row header (or the column header when rendering by columns); the remaining cells are the table cells. Every cell is padded with spaces to its column width, including the last cell of a line.</item> <item>Column widths are computed per column from all its cells and its header. When `EqualColumnWidths` is true, all columns (including the header column) use the width of the widest column instead.</item> <item>Adjacent cells in a line are separated by `ColumnSeparator` (a single space by default).</item> <item>When `RowSeparator` is non-empty, a line made of the separator text repeated (and truncated if needed) to span exactly the rendered grid width is inserted between the header line and the first row, and between each two consecutive row lines. By default it is empty and no separator lines are rendered.</item> </list>

**Constructors**

```csharp
public TableComposer(int rows, int columns)
```
Create a table composer with the given number of rows and columns. All cells are initialized to null and all headers to empty strings.

**Properties**

| Signature | Description |
| --- | --- |
| `public int Columns { get; }` | The number of columns in this table |
| `public string ColumnSeparator { get; set; }` | The text inserted between each two adjacent cells of a rendered line (a single space by default) |
| `public TableComposerColumn[] ColumnsInfo { get; }` | The header info objects of the table columns |
| `public bool EqualColumnWidths { get; set; }` | If true all columns (including the header column) are padded to the width of the widest column instead of using per-column widths. Defaults to false |
| `public string[,] Items { get; }` | The 2D array of cell texts (first index is the row, second is the column) |
| `public bool RenderByColumns { get; set; }` | The inverse of `RenderByRows` : when set to true the table is transposed and each table column is rendered as one output line |
| `public bool RenderByRows { get; set; }` | If true (the default) each table row is rendered as one output line. If false the table is transposed and each table column is rendered as one output line instead |
| `public int Rows { get; }` | The number of rows in this table |
| `public string RowSeparator { get; set; }` | When non-empty, a line of this text repeated to span the rendered grid width is inserted between each two consecutive rendered lines. The default is an empty string, meaning no row separator lines are rendered |
| `public TableComposerRow[] RowsInfo { get; }` | The header info objects of the table rows |

**Methods**

```csharp
public string ToString()
```
Render this table as fixed-width aligned text (see the class documentation for the exact layout rules). Each rendered line is terminated by a new line. Returns an empty string when there are no rows or no columns.

### TableComposerColumn

```csharp
public class TableComposerColumn
```

The header info of a single column in a `TableComposer`

**Constructors**

```csharp
public TableComposerColumn()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public string Header { get; set; }` | The header text of the column, rendered in the header line of the table (defaults to an empty string) |

### TableComposerRow

```csharp
public class TableComposerRow
```

The header info of a single row in a `TableComposer`

**Constructors**

```csharp
public TableComposerRow()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public string Header { get; set; }` | The header text of the row, rendered as the first cell of the row line (defaults to an empty string) |

## `TextComposerLib.Text.Tree`

### TreeTextComposer

```csharp
public class TreeTextComposer : IReadOnlyDictionary<string, TreeTextComposer>, IReadOnlyCollection<KeyValuePair<string, TreeTextComposer>>, IEnumerable<KeyValuePair<string, TreeTextComposer>>, IEnumerable
```

A tree of text composer nodes addressed by dot-separated path keys (for example "childName.grandchildName"). Each node is a name-to-child dictionary: children are created with `AddChild(String)` / `GetOrAddChild(String)` (or the whole path at once with `GetOrAddPath(String)` ) and looked up with the indexer, `ContainsKey(String)` , and `TryGetValue(String, TreeTextComposer)` using dotted path keys.

**Constructors**

```csharp
public TreeTextComposer()
```
Create a root tree text composer node

**Properties**

| Signature | Description |
| --- | --- |
| `public int Count { get; }` | The number of named children of this node |
| `public bool IsLeaf { get; }` | True if this node has no named children |
| `public bool IsRoot { get; }` | True if this node is the tree root (has no parent) |
| `public TreeTextComposer Item { get; }` |  |
| `public IEnumerable<string> Keys { get; }` | The names of the named (direct) children of this node. The dictionary surface of this class uses direct child names, not dotted paths; use the indexer, `ContainsKey(String)` , or `TryGetValue(String, TreeTextComposer)` for path-based lookups |
| `public TreeTextComposer ParentNode { get; }` | The parent node of this node, or null for the root node |
| `public IEnumerable<TreeTextComposer> Values { get; }` | The named (direct) children of this node |

**Methods**

```csharp
public TreeTextComposer AddChild(string childName)
```
Add a new child node with the given name to this node

```csharp
public bool ContainsChild(string childName)
```
Returns true if this node contains a direct child with the given name

```csharp
public bool ContainsKey(string key)
```
Returns true if the node at the given dot-separated path key exists under this node

```csharp
public TreeTextComposer GetChild(string childName)
```
Get the direct child with the given name

```csharp
public IEnumerator<KeyValuePair<string, TreeTextComposer>> GetEnumerator()
```
Get an enumerator over the name/child pairs of this node

```csharp
public TreeTextComposer GetOrAddChild(string childName)
```
Get the direct child with the given name, creating it if it does not exist yet

```csharp
public TreeTextComposer GetOrAddPath(string key)
```
Get the node at the given dot-separated path key, creating any missing intermediate nodes along the path

```csharp
public bool TryGetChild(string childName, TreeTextComposer out value)
```

```csharp
public bool TryGetValue(string key, TreeTextComposer out value)
```

## `TextComposerLib.TextExpressions`

### ITextExpressionVisitor

```csharp
public interface ITextExpressionVisitor
```

Visitor over the text-expression AST, with a callback per node kind.

**Methods**

```csharp
public void Visit(TeLiteralNumber textExpr)
```
Visits a literal number expression.

```csharp
public void Visit(TeLiteralString textExpr)
```
Visits a literal string expression.

```csharp
public void Visit(TeIdentifier textExpr)
```
Visits an identifier expression.

```csharp
public void Visit(TeList textExpr)
```
Visits a list expression.

```csharp
public void Visit(TeDictionary textExpr)
```
Visits a dictionary expression.

```csharp
public void Visit(ISimpleTextExpression textExpr)
```
Visits any simple expression not matched by a more specific overload.

```csharp
public void Visit(ICompositeTextExpression textExpr)
```
Visits any composite expression not matched by a more specific overload.

```csharp
public void Visit(ITextExpression textExpr)
```
Visits any expression not matched by a more specific overload.

### ITextExpressionVisitor<T>

```csharp
public interface ITextExpressionVisitor<T>
```

Visitor over the text-expression AST that produces a value of type `T` for each node kind.

**Methods**

```csharp
public T Visit(TeLiteralNumber textExpr)
```
Visits a literal number expression.

```csharp
public T Visit(TeLiteralString textExpr)
```
Visits a literal string expression.

```csharp
public T Visit(TeIdentifier textExpr)
```
Visits an identifier expression.

```csharp
public T Visit(TeList textExpr)
```
Visits a list expression.

```csharp
public T Visit(TeDictionary textExpr)
```
Visits a dictionary expression.

```csharp
public T Visit(ISimpleTextExpression textExpr)
```
Visits any simple expression not matched by a more specific overload.

```csharp
public T Visit(ICompositeTextExpression textExpr)
```
Visits any composite expression not matched by a more specific overload.

```csharp
public T Visit(ITextExpression textExpr)
```
Visits any expression not matched by a more specific overload.

### TextExpressionComposer

```csharp
public class TextExpressionComposer : TextComposerLib.TextExpressions.TextExpressionVisitor, ITextExpressionVisitor
```

A visitor that renders a text-expression AST back into DSL concrete syntax using a `LinearTextComposer` , with dictionaries formatted across indented lines.

**Properties**

| Signature | Description |
| --- | --- |
| `public LinearTextComposer TextComposer { get; }` | The text composer that accumulates the rendered expression text. |

**Methods**

```csharp
public static string Generate(ITextExpression textExpr)
```
Renders the given expression into DSL concrete syntax text.

```csharp
public void Visit(TeLiteralNumber textExpr)
```
Appends the literal number's text.

```csharp
public void Visit(TeLiteralString textExpr)
```
Appends the literal string's quoted text.

```csharp
public void Visit(TeIdentifier textExpr)
```
Appends the identifier's text.

```csharp
public void Visit(TeList textExpr)
```
Renders the list, e.g. "name[item1, item2]".

```csharp
public void Visit(TeDictionary textExpr)
```
Renders the dictionary across indented lines, with one "key : value" entry per line.

### TextExpressionParser

```csharp
public class TextExpressionParser
```

Parses text written in the text-expression DSL (literals, identifiers, lists, dictionaries) into an `ITextExpression` AST using the Irony-based `TextExpressionDslGrammar` .

**Methods** (extension methods)

```csharp
public ITextExpression ParseToTextExpression(this string textExpr)
```
Parses the given DSL text into a text-expression AST. Throws `InvalidOperationException` on syntax errors.

```csharp
public static string Translate_Identifier(ParseTreeNode node)
```
Returns the text of an Identifier parse-tree node.

```csharp
public string TryParseToTextExpression(this string textExpr, ITextExpression out expr)
```

### TextExpressionVisitor

```csharp
public class TextExpressionVisitor : ITextExpressionVisitor
```

Base class for text-expression AST visitors without a result value. Concrete visitors implement the typed `Visit(TeLiteralNumber)` -style overloads; the non-specific overloads dispatch by runtime type.

**Methods**

```csharp
public void Visit(TeLiteralNumber textExpr)
```
When overridden, visits a literal number expression.

```csharp
public void Visit(TeLiteralString textExpr)
```
When overridden, visits a literal string expression.

```csharp
public void Visit(TeIdentifier textExpr)
```
When overridden, visits an identifier expression.

```csharp
public void Visit(TeList textExpr)
```
When overridden, visits a list expression.

```csharp
public void Visit(TeDictionary textExpr)
```
When overridden, visits a dictionary expression.

```csharp
public void Visit(ISimpleTextExpression textExpr)
```
Dispatches a simple expression to its concrete-type overload.

```csharp
public void Visit(ICompositeTextExpression textExpr)
```
Dispatches a composite expression to its concrete-type overload.

```csharp
public void Visit(ITextExpression textExpr)
```
Dispatches any expression to its concrete-type overload.

### TextExpressionVisitor<T>

```csharp
public class TextExpressionVisitor<T> : ITextExpressionVisitor<T>
```

Base class for text-expression AST visitors producing a result of type `T` . Concrete visitors implement the typed `Visit(TeLiteralNumber)` -style overloads; the non-specific overloads dispatch by runtime type.

**Methods**

```csharp
public T Visit(TeLiteralNumber textExpr)
```
When overridden, visits a literal number expression.

```csharp
public T Visit(TeLiteralString textExpr)
```
When overridden, visits a literal string expression.

```csharp
public T Visit(TeIdentifier textExpr)
```
When overridden, visits an identifier expression.

```csharp
public T Visit(TeList textExpr)
```
When overridden, visits a list expression.

```csharp
public T Visit(TeDictionary textExpr)
```
When overridden, visits a dictionary expression.

```csharp
public T Visit(ISimpleTextExpression textExpr)
```
Dispatches a simple expression to its concrete-type overload.

```csharp
public T Visit(ICompositeTextExpression textExpr)
```
Dispatches a composite expression to its concrete-type overload.

```csharp
public T Visit(ITextExpression textExpr)
```
Dispatches any expression to its concrete-type overload.

## `TextComposerLib.TextExpressions.Ast`

### ICompositeTextExpression

```csharp
public interface ICompositeTextExpression : ITextExpression
```

A composite text expression (a list or a dictionary) that may carry a name and contains child expressions.

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<ITextExpression> ChildExpressions { get; }` | The child expressions contained in this composite expression. |
| `public bool IsNamed { get; }` | True when this expression carries a non-empty name. |
| `public bool IsNameless { get; }` | True when this expression has no name. |
| `public TeIdentifier Name { get; }` | The name identifier of this expression, or null when nameless. |

### ISimpleTextExpression

```csharp
public interface ISimpleTextExpression : ITextExpression
```

A simple (leaf) text expression: a literal number, a literal string, or an identifier.

### ITextExpression

```csharp
public interface ITextExpression
```

A node of the text-expression AST: a literal number, a literal string, an identifier, a list, or a dictionary of expressions.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsComposite { get; }` | True when this expression is a composite (list or dictionary) expression. |
| `public bool IsDictionary { get; }` | True when this expression is a dictionary. |
| `public bool IsIdentifier { get; }` | True when this expression is an identifier. |
| `public bool IsList { get; }` | True when this expression is a list. |
| `public bool IsLiteral { get; }` | True when this expression is a literal number or string. |
| `public bool IsLiteralNumber { get; }` | True when this expression is a literal number. |
| `public bool IsLiteralString { get; }` | True when this expression is a literal string. |
| `public bool IsNamedDictionary { get; }` | True when this expression is a named dictionary (e.g. "name{...}"). |
| `public bool IsNamedList { get; }` | True when this expression is a named list (e.g. "name[...]"). |
| `public bool IsNamelessDictionary { get; }` | True when this expression is a nameless dictionary (e.g. "{...}"). |
| `public bool IsNamelessList { get; }` | True when this expression is a nameless list (e.g. "[...]"). |
| `public bool IsQualifiedIdentifier { get; }` | True when this expression is a dot-qualified identifier. |
| `public bool IsSimple { get; }` | True when this expression is a simple (leaf) expression. |
| `public bool IsSingleIdentifier { get; }` | True when this expression is a single (non-qualified) identifier. |
| `public string Text { get; }` | The expression rendered as text in the DSL concrete syntax. |
| `public string TextLiteral { get; }` | The expression's `Text` quoted as a string literal. |

**Methods**

```csharp
public ITextExpression CreateCopy()
```
Creates a deep copy of this expression.

### TeDictionary

```csharp
public class TeDictionary : System.Collections.Generic.Dictionary<string, ITextExpression>, IDictionary<string, ITextExpression>, ICollection<KeyValuePair<string, ITextExpression>>, IEnumerable<KeyValuePair<string, ITextExpression>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<string, ITextExpression>, IReadOnlyCollection<KeyValuePair<string, ITextExpression>>, ISerializable, IDeserializationCallback, ICompositeTextExpression, ITextExpression
```

A dictionary text expression: an optional name followed by a "{key : value, ...}" collection of named child expressions.

**Constructors**

```csharp
public TeDictionary()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<ITextExpression> ChildExpressions { get; }` | The child expressions held as dictionary values. |
| `public bool IsComposite { get; }` | Always true; a dictionary is a composite expression. |
| `public bool IsDictionary { get; }` | Always true. |
| `public bool IsIdentifier { get; }` | Always false; a dictionary is not an identifier. |
| `public bool IsList { get; }` | Always false; a dictionary is not a list. |
| `public bool IsLiteral { get; }` | Always false; a dictionary is not a literal. |
| `public bool IsLiteralNumber { get; }` | Always false; a dictionary is not a number literal. |
| `public bool IsLiteralString { get; }` | Always false; a dictionary is not a string literal. |
| `public bool IsNamed { get; }` | True when this dictionary carries a non-empty name. |
| `public bool IsNamedDictionary { get; }` | True when a name is set and it is non-empty. |
| `public bool IsNamedList { get; }` | Always false; a dictionary is not a named list. |
| `public bool IsNameless { get; }` | True when this dictionary has no name. |
| `public bool IsNamelessDictionary { get; }` | True when no name is set or the name is empty. |
| `public bool IsNamelessList { get; }` | Always false; a dictionary is not a nameless list. |
| `public bool IsQualifiedIdentifier { get; }` | Always false; a dictionary is not a qualified identifier. |
| `public bool IsSimple { get; }` | Always false; a dictionary is a composite expression. |
| `public bool IsSingleIdentifier { get; }` | Always false; a dictionary is not a single identifier. |
| `public TeIdentifier Name { get; set; }` | The name identifier of this dictionary, or null when nameless. |
| `public string Text { get; }` | The dictionary rendered in DSL concrete syntax, e.g. "name{key1 : value1, key2 : value2}". |
| `public string TextLiteral { get; }` | The dictionary's `Text` quoted as a string literal. |

**Methods**

```csharp
public ITextExpression CreateCopy()
```
Creates a deep copy of this dictionary, copying each child expression.

```csharp
public string ToString()
```
Returns the dictionary's `Text` .

### TeIdentifier

```csharp
public class TeIdentifier : ISimpleTextExpression, ITextExpression
```

An identifier text expression: a single name (e.g. "width") or a dot-qualified name (e.g. "style.width").

**Constructors**

```csharp
public TeIdentifier(string name)
```
Initializes the identifier with the given text.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool HasName { get; }` | True when the identifier text is non-empty. |
| `public bool IsComposite { get; }` | Always false; an identifier is not composite. |
| `public bool IsDictionary { get; }` | Always false; an identifier is not a dictionary. |
| `public bool IsIdentifier { get; }` | Always true. |
| `public bool IsList { get; }` | Always false; an identifier is not a list. |
| `public bool IsLiteral { get; }` | Always false; an identifier is not a literal. |
| `public bool IsLiteralNumber { get; }` | Always false; an identifier is not a number literal. |
| `public bool IsLiteralString { get; }` | Always false; an identifier is not a string literal. |
| `public bool IsNamedDictionary { get; }` | Always false; an identifier is not a named dictionary. |
| `public bool IsNamedList { get; }` | Always false; an identifier is not a named list. |
| `public bool IsNamelessDictionary { get; }` | Always false; an identifier is not a nameless dictionary. |
| `public bool IsNamelessList { get; }` | Always false; an identifier is not a nameless list. |
| `public bool IsQualifiedIdentifier { get; }` | True when the identifier contains a dot (is qualified). |
| `public bool IsSimple { get; }` | Always true; an identifier is a simple expression. |
| `public bool IsSingleIdentifier { get; }` | True when the identifier contains no dot. |
| `public string[] Split { get; }` | The identifier split into its dot-separated parts. |
| `public string Text { get; set; }` | The identifier text. |
| `public string TextLiteral { get; }` | The identifier text quoted as a string literal. |

**Methods**

```csharp
public ITextExpression CreateCopy()
```
Creates a copy of this identifier.

```csharp
public string ToString()
```
Returns the identifier text.

### TeList

```csharp
public class TeList : System.Collections.Generic.List<ITextExpression>, IList<ITextExpression>, ICollection<ITextExpression>, IEnumerable<ITextExpression>, IEnumerable, IList, ICollection, IReadOnlyList<ITextExpression>, IReadOnlyCollection<ITextExpression>, ICompositeTextExpression, ITextExpression
```

A list text expression: an optional name followed by a "[item1, item2, ...]" collection of child expressions.

**Constructors**

```csharp
public TeList()
```

**Properties**

| Signature | Description |
| --- | --- |
| `public IEnumerable<ITextExpression> ChildExpressions { get; }` | The child expressions held as list items. |
| `public bool IsComposite { get; }` | Always true; a list is a composite expression. |
| `public bool IsDictionary { get; }` | Always false; a list is not a dictionary. |
| `public bool IsIdentifier { get; }` | Always false; a list is not an identifier. |
| `public bool IsList { get; }` | Always true. |
| `public bool IsLiteral { get; }` | Always false; a list is not a literal. |
| `public bool IsLiteralNumber { get; }` | Always false; a list is not a number literal. |
| `public bool IsLiteralString { get; }` | Always false; a list is not a string literal. |
| `public bool IsNamed { get; }` | True when this list carries a non-empty name. |
| `public bool IsNamedDictionary { get; }` | Always false; a list is not a named dictionary. |
| `public bool IsNamedList { get; }` | True when a name is set and it is non-empty. |
| `public bool IsNameless { get; }` | True when this list has no name. |
| `public bool IsNamelessDictionary { get; }` | Always false; a list is not a nameless dictionary. |
| `public bool IsNamelessList { get; }` | True when no name is set or the name is empty. |
| `public bool IsQualifiedIdentifier { get; }` | Always false; a list is not a qualified identifier. |
| `public bool IsSimple { get; }` | Always false; a list is a composite expression. |
| `public bool IsSingleIdentifier { get; }` | Always false; a list is not a single identifier. |
| `public TeIdentifier Name { get; set; }` | The name identifier of this list, or null when nameless. |
| `public string Text { get; }` | The list rendered in DSL concrete syntax, e.g. "name[item1, item2]" or "[item1, item2]". |
| `public string TextLiteral { get; }` | The list's `Text` quoted as a string literal. |

**Methods**

```csharp
public ITextExpression CreateCopy()
```
Creates a deep copy of this list, copying each child expression.

```csharp
public string ToString()
```
Returns the list's `Text` .

### TeLiteralNumber

```csharp
public class TeLiteralNumber : ISimpleTextExpression, ITextExpression
```

A numeric literal text expression holding the number's text (rendered culture-invariant for floating-point types).

**Constructors**

```csharp
public TeLiteralNumber(int number)
```
Initializes the literal from an int.

```csharp
public TeLiteralNumber(long number)
```
Initializes the literal from a long.

```csharp
public TeLiteralNumber(float number)
```
Initializes the literal from a float, rendered in general format using the invariant culture.

```csharp
public TeLiteralNumber(double number)
```
Initializes the literal from a double, rendered in general format using the invariant culture.

```csharp
public TeLiteralNumber(string number)
```
Initializes the literal from the number's text.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsComposite { get; }` | Always false; a number literal is not composite. |
| `public bool IsDictionary { get; }` | Always false; a number literal is not a dictionary. |
| `public bool IsIdentifier { get; }` | Always false; a number literal is not an identifier. |
| `public bool IsList { get; }` | Always false; a number literal is not a list. |
| `public bool IsLiteral { get; }` | Always true. |
| `public bool IsLiteralNumber { get; }` | Always true. |
| `public bool IsLiteralString { get; }` | Always false; this is not a string literal. |
| `public bool IsNamedDictionary { get; }` | Always false; a number literal is not a named dictionary. |
| `public bool IsNamedList { get; }` | Always false; a number literal is not a named list. |
| `public bool IsNamelessDictionary { get; }` | Always false; a number literal is not a nameless dictionary. |
| `public bool IsNamelessList { get; }` | Always false; a number literal is not a nameless list. |
| `public bool IsQualifiedIdentifier { get; }` | Always false; a number literal is not a qualified identifier. |
| `public bool IsSimple { get; }` | Always true; a number literal is a simple expression. |
| `public bool IsSingleIdentifier { get; }` | Always false; a number literal is not a single identifier. |
| `public string Text { get; set; }` | The number's text. |
| `public string TextLiteral { get; }` | The number's text quoted as a string literal. |

**Methods**

```csharp
public ITextExpression CreateCopy()
```
Creates a copy of this literal.

```csharp
public string ToString()
```
Returns the number's text.

### TeLiteralString

```csharp
public class TeLiteralString : ISimpleTextExpression, ITextExpression
```

A string literal text expression holding the unescaped string value.

**Constructors**

```csharp
public TeLiteralString(string text)
```
Initializes the literal with the given unescaped string value.

**Properties**

| Signature | Description |
| --- | --- |
| `public bool IsComposite { get; }` | Always false; a string literal is not composite. |
| `public bool IsDictionary { get; }` | Always false; a string literal is not a dictionary. |
| `public bool IsIdentifier { get; }` | Always false; a string literal is not an identifier. |
| `public bool IsList { get; }` | Always false; a string literal is not a list. |
| `public bool IsLiteral { get; }` | Always true. |
| `public bool IsLiteralNumber { get; }` | Always false; this is not a number literal. |
| `public bool IsLiteralString { get; }` | Always true. |
| `public bool IsNamedDictionary { get; }` | Always false; a string literal is not a named dictionary. |
| `public bool IsNamedList { get; }` | Always false; a string literal is not a named list. |
| `public bool IsNamelessDictionary { get; }` | Always false; a string literal is not a nameless dictionary. |
| `public bool IsNamelessList { get; }` | Always false; a string literal is not a nameless list. |
| `public bool IsQualifiedIdentifier { get; }` | Always false; a string literal is not a qualified identifier. |
| `public bool IsSimple { get; }` | Always true; a string literal is a simple expression. |
| `public bool IsSingleIdentifier { get; }` | Always false; a string literal is not a single identifier. |
| `public string Text { get; set; }` | The unescaped string value. |
| `public string TextLiteral { get; }` | The string value quoted (and escaped) as a literal. |

**Methods**

```csharp
public ITextExpression CreateCopy()
```
Creates a copy of this literal.

```csharp
public string ToString()
```
Returns the string value quoted as a literal.

