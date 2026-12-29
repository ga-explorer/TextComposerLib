# TextComposerLib — User Guide

A practical guide to getting started with TextComposerLib and making the most of its most
important features. For the complete type/member listing, see the
[Public API Reference](Public-Api-Reference.md).

## Contents

1. [Installation and first steps](#1-installation-and-first-steps)
2. [The common composer interface](#2-the-common-composer-interface)
3. [Linear text composition](#3-linear-text-composition)
4. [Structured composers: lists, stacks, queues, dictionaries](#4-structured-composers)
5. [Markdown and AsciiDoc documents](#5-markdown-and-asciidoc-documents)
6. [Parametric templates](#6-parametric-templates)
7. [Region-based code injection](#7-region-based-code-injection)
8. [Mapped text transformation](#8-mapped-text-transformation)
9. [Column-aligned and tabular text](#9-column-aligned-and-tabular-text)
10. [The text-expression DSL](#10-the-text-expression-dsl)
11. [Index sets: the geometric-algebra core](#11-index-sets-the-geometric-algebra-core)
12. [Combinatorics helpers](#12-combinatorics-helpers)
13. [Composing whole files](#13-composing-whole-files)
14. [Settings, logging, and progress reporting](#14-settings-logging-and-progress-reporting)
15. [Generating JavaScript code](#15-generating-javascript-code)
16. [Practical notes](#16-practical-notes)

---

## 1. Installation and first steps

TextComposerLib targets .NET 10:

```
dotnet add package TextComposerLib
```

The core namespace you will use most often:

```csharp
using TextComposerLib.Text.Linear;      // LinearTextComposer
using TextComposerLib.Text;             // ITextComposer, structured composers live nearby
```

A first program:

```csharp
using TextComposerLib.Text.Linear;

var composer = new LinearTextComposer();

composer
    .AppendLine("public class Demo")
    .AppendLine("{")
    .IncreaseIndentation()
    .AppendLine("public void Hello() => Console.WriteLine(\"Hi\");")
    .DecreaseIndentation()
    .AppendLine("}");

Console.WriteLine(composer);
```

Output:

```csharp
public class Demo
{
    public void Hello() => Console.WriteLine("Hi");
}
```

## 2. The common composer interface

All the main composers implement [`ITextComposer`](../TextComposerLib/Text/ITextComposer.cs),
which standardizes the two operations every composer supports:

```csharp
public interface ITextComposer
{
    string GenerateText();  // render WITHOUT clearing (non-destructive, repeatable)
    void ClearText();       // clear composed text, keep configuration
}
```

Use it when a method should accept any composer:

```csharp
string RenderReport(ITextComposer composer) => composer.GenerateText();
```

`ToString()` is also available on every composer, but note: on `LinearTextComposer` (and its
Markdown/AsciiDoc subclasses) `ToString()` honors the `ClearOnRead` flag, while
`GenerateText()` never clears. Prefer `GenerateText()` when in doubt.

## 3. Linear text composition

`LinearTextComposer` is the workhorse: a line-oriented text builder with indentation,
line headers, and multi-line-aware appending.

**Key behaviors:**

- Appended text goes into a pending line buffer; a line is stored when completed
  (via `AppendLine` or a `'\n'` inside appended text).
- Each stored line is prefixed by all registered **line headers** (timestamp, line
  numbers, a stopwatch — see `TextComposerLib.Text.Linear.LineHeader`) followed by
  the current indentation.

**Indentation** — `IncreaseIndentation()` / `DecreaseIndentation()` push and pop levels;
`IndentationWidth` and `IndentationDefault` control the indent unit:

```csharp
var c = new LinearTextComposer { IndentationWidth = 4 };

c.AppendAtNewLine("section:")
 .IncreaseIndentation()
 .AppendLine("item 1")
 .AppendLine("item 2")
 .DecreaseIndentation()
 .AppendLine("end");
```

**Line headers** decorate every line automatically:

```csharp
using TextComposerLib.Text.Linear.LineHeader;

var log = new LinearTextComposer { LineHeadersSeparator = " | " };
log.AddLineHeader(new LtcTimeStamp("HH:mm:ss.fffffff"));
log.AddLineHeader(new LtcLineCount(log, "0000"));

log.AppendLine("started");
log.AppendLine("finished");
// 21:14:03.0000011 | 0001started
// 21:14:03.0000294 | 0002finished
```

(`LtcLineCount` takes the owning composer in its constructor; every line header class
lives in `TextComposerLib.Text.Linear.LineHeader`. The separator is inserted *between*
headers only — the line's indentation follows the last header directly, so include any
trailing separator in `IndentationDefault` if you want one before the content.)

**Handy members:** `AppendAtNewLine`, `AppendLineAtNewLine` (start a new line first if the
buffer is non-empty), `AppendEmptyLines(n)`, `Trim(n)`, `Clear()`.

## 4. Structured composers

For collections of text items, the structured composers give you separator/prefix/suffix
control in one place. All live in `TextComposerLib.Text.Structured` and share the same
model:

| Composer | Underlying collection | Output order |
| --- | --- | --- |
| `ListTextComposer` | `List<T>` | insertion order |
| `StackTextComposer` | `Stack<T>` | last-in-first-out |
| `QueueTextComposer` | `Queue<T>` | first-in-first-out |
| `PriorityQueueTextComposer<TPriority>` | min-heap | ascending priority |
| `DictionaryTextComposer` | dictionary | insertion order |
| `SequenceTextComposer` | lazy sequence | source order |

Every one of them supports:

- `Separator` — text between items
- `ActiveItemPrefix` / `ActiveItemSuffix` — wrapped around each added item
- `FinalPrefix` / `FinalSuffix` — around the whole generated text
- `ReverseItems` — reverse the output order

Example — a comma-separated argument list:

```csharp
using TextComposerLib.Text.Structured;

var args = new ListTextComposer(", ")
{
    ActiveItemPrefix = "/*arg*/ "
};

args.Add("width").Add("height").Add("depth");

Console.WriteLine(args.Generate());
// /*arg*/ width, /*arg*/ height, /*arg*/ depth
```

Pre-built items keep their own affixes: `composer.Add(new StructuredTextItem("<", "b", ">"))`
adds `<b>` as-is, ignoring the active prefix/suffix.

Priority queue — items come out in priority order, not insertion order:

```csharp
var jobs = new PriorityQueueTextComposer<int>(", ");

jobs.Enqueue(3, "cleanup").Enqueue(1, "init").Enqueue(2, "run");

Console.WriteLine(jobs.Generate());
// init, run, cleanup
```

## 5. Markdown and AsciiDoc documents

`MarkdownComposer` (CommonMark + GFM) and `AsciiDocComposer` (full AsciiDoc) are linear
composers with fluent markup helpers, so everything from section 3 applies to them as well.

**Markdown** — headers, emphasis/strong/strikethrough, inline and reference links/images,
inline code, fenced code blocks, blockquotes (single-line, multi-line, nested), bullet /
ordered / task lists with nesting, footnotes, hard line breaks, horizontal rules, and text
escaping:

```csharp
using TextComposerLib.Text.Markdown;

var md = new MarkdownComposer();

md.AppendHeader("Release Notes", 1);
md.AppendLineAtNewLine();
md.AppendStrongEmphasis("version 2", asterisks: true);
md.AppendLineAtNewLine();
md.AppendBulletItem("70+ bug fixes");
md.AppendBulletItem("highlights:", 1);
md.AppendBulletItem("new Markdown and AsciiDoc composers", 2);   // nested item
md.AppendTaskItem("review the guide", isCompleted: true);
md.AppendTaskItem("ship the release");
md.AppendBlockquoteLines("Everything passed.", "No regressions.");
md.AppendFootnoteReference("1");
md.AppendLineAtNewLine();
md.AppendFootnote("1", "As verified by the 825-test suite.");
md.AppendBlockCode("dotnet test", "bash");
md.AppendInlineLink("Read the docs", "https://example.com/docs");
md.AppendEscaped("literal *stars* and |pipes|");   // renders as-is
```

Markdown **tables** can be built directly from data (cells containing `|` or line breaks
are escaped automatically):

```csharp
using TextComposerLib.Text.Markdown;

var table = new[,] { { "Name", "Version" }, { "TextComposerLib", "2.0" }, { "Irony", "1.5" } }
    .ToMarkdownTable();

Console.WriteLine(table);
```

**AsciiDoc** — the composer covers the full format: document titles and section headings,
document attributes, admonitions (single-line and block style), all delimited blocks
(source, example, sidebar, quote, open, passthrough, comment), bullet / numbered /
checklist / labeled lists with nesting, tables, inline markup (bold, italic, monospace,
highlight, super/subscript, footnotes), links, images, cross-references, anchors, hard
line breaks, and page breaks:

```csharp
using TextComposerLib.Text.AsciiDoc;

var adoc = new AsciiDocComposer();

adoc.AppendTitle("Sample Document")
    .AppendAttribute("author", "Jane Doe")
    .AppendHeading("Overview", 2);

adoc.AppendLine("This document has *bold*, _italic_ and `mono` text.");
adoc.AppendBulletItem("top item");
adoc.AppendBulletItem("nested item", 2);
adoc.AppendChecklistItem("done task", isCompleted: true);
adoc.AppendSourceBlock("var x = 1;", "js");        // [source,js] + ---- fence
adoc.AppendNote("Check the variable above.");
adoc.AppendBlockquoteLines("Quote line 1", "Quote line 2");
adoc.AppendQuoteAttribution("Jane Doe");

adoc.AppendTableStart("2,1");                      // [cols="2,1"] + |===
adoc.AppendTableHeaderRow("Name", "Value");
adoc.AppendTableRow("alpha", "1");
adoc.AppendTableEnd();

adoc.AppendXref("overview", "back to top");        // <<overview,back to top>>
adoc.AppendPageBreak();
```

## 6. Parametric templates

`ParametricTextComposer` renders text templates with named placeholders. The default
delimiters are `#...#`:

```csharp
using TextComposerLib.Text.Parametric;

var greeting = new ParametricTextComposer("Dear #name#,\n\nYour order #order# has shipped.");

greeting["name"] = "Ada";
greeting["order"] = "G-1234";

Console.WriteLine(greeting.GenerateText());
```

- Set values through the indexer or `SetParametersValues`.
- Custom delimiters: the constructor takes
  `new ParametricTextComposer(template, leftDelimiter, rightDelimiter)` — handy when the
  template itself contains `#` (e.g. Markdown headings).
- Multi-line values are aligned to the template line's indentation when
  `AlignMultiLineParameterValues` is true (the default), which keeps generated code tidy:

```csharp
var body = new ParametricTextComposer(
    "public void Handle()\n{\n    #statements#\n}");

body["statements"] = "DoFirst();\nDoSecond();";
// both statements get the 4-space indent of the #statements# line
```

For many templates at once, `ParametricTextComposerCollection` parses template files
(`//` comment lines, `begin template <name>` ... `end template`) and lets you generate from
any of them by name; `SubCollection(...)` derives scoped collections that inherit
parameters.

## 7. Region-based code injection

`RegionComposer` parses text containing named *slot regions* marked by line markers, and
regenerates the document with new content injected into the slots — the classic
"regenerate code while preserving user edits" tool. Configure the six markers, then parse:

```csharp
using TextComposerLib.Text.Region;

var composer = new RegionComposer();

//Slot regions are marked by these lines (customize to taste):
composer.Template.RegionBeginMarker.MarkerText = "begin generated";
composer.Template.RegionEndMarker.MarkerText   = "end generated";
composer.Template.SlotTagMarker.MarkerText     = "slot";
composer.Template.FixedTagMarker.MarkerText    = "fixed";
composer.Template.JoinSlotTagsBeginMarker.MarkerText = "begin joined";
composer.Template.JoinSlotTagsEndMarker.MarkerText   = "end joined";

composer.UpdateTemplate("""
    // file header
    begin generated methods
    slot HelloWorld
    end generated
    // file footer
    """);

//Regenerate: replace the body of the 'HelloWorld' slot tag
var output = composer.GenerateText(tag => $"void {tag}() {{ ... }}");
```

- `GenerateText(Func<string, string>)` transforms each slot tag string into its content.
- `GenerateText(Dictionary<string, string>)` maps tag strings to fixed texts.
- Regions keep their **line prefix** (leading indentation before the begin marker), so
  injected code is correctly indented.
- `RcTemplate.CreateCopy()` deep-copies a parsed template; `RcTemplateProcessor`
  subclasses implement custom transform strategies.

## 8. Mapped text transformation

`MappingComposer` splits text into **segments** — marked (by delimiters) and unmarked —
then transforms the marked ones:

```csharp
using TextComposerLib.Text.Mapped;

var mapper = new MappingComposer();

mapper.SetDelimitedText("Hello #name#, welcome to #place#!", "#", "#");

foreach (var segment in mapper.UniqueMarkedSegments)
    segment.TransformUsing(s => s.InitialText.ToUpperInvariant());

Console.WriteLine(mapper.FinalText);
// Hello NAME, welcome to PLACE!
```

- `SetDelimitedText(text, leftDel, rightDel)` — segments between the delimiters.
- `SetIdentifiedText(text, leftDel)` — segments are the identifiers that follow the
  delimiter (e.g. `$name`), supporting multi-character delimiters like `#{`.
- `TransformUsing` overloads accept a function, a table, or a text-expression visitor.
- Repeated marked segments share one `MappingComposerSegment` object, so a single
  `TransformUsing` call updates every occurrence.

## 9. Column-aligned and tabular text

`TextColumnsComposer` renders items in fixed-width columns with per-column and per-row
alignment:

```csharp
using TextComposerLib.Text.Columns;

var table = new TextColumnsComposer(2) { ColumnSeparator = " | " };

table.AppendToColumns("Name:", "Lovelace");
table.AppendToColumns("Born:", "1815");
table.AppendToColumns("Field:", "Mathematics");

Console.WriteLine(table.GenerateText());
// Name: | Lovelace
// Born: | 1815
// Field: | Mathematics
```

- Construct from a `string[,]` or `string[][]` directly.
- `this[row, column]` get/set pads with empty strings as needed.
- Per-column specs (`TextColumnSpecs`) and per-row specs (`TextRowSpecs`) control
  alignment (`TextColumnAlignment`, `TextRowAlignment`) and widths.

`TableComposer` (in `TextComposerLib.Text.Tabular`) renders a classic grid with headers:

```csharp
using TextComposerLib.Text.Tabular;

var grid = new TableComposer(2, 2);

grid.RowsInfo[0].Header = "R1";
grid.RowsInfo[1].Header = "R2";
grid.ColumnsInfo[0].Header = "C1";
grid.ColumnsInfo[1].Header = "C2";
grid.Items[0, 0] = "a";
grid.Items[0, 1] = "b";
grid.Items[1, 0] = "c";
grid.Items[1, 1] = "d";

grid.ColumnSeparator = " | ";
grid.RowSeparator = "-";
Console.WriteLine(grid);
```

Set `RenderByColumns = true` to transpose, or `EqualColumnWidths = true` to force uniform
column widths.

## 10. The text-expression DSL

`TextComposerLib.TextExpressions` defines a small expression language for nested lists and
dictionaries, parsed with Irony:

```
config[1, "two", point { x : 1, y : 2 }]
```

```csharp
using TextComposerLib.TextExpressions;
using TextComposerLib.TextExpressions.Ast;

var expr = "config[1, 2, point { x : 1, y : 2 }]".ParseToTextExpression();

var list = (TeList)expr;                       // named list "config"
var dict = (TeDictionary)list[2];              // point { x : 1, y : 2 }
var x = ((TeLiteralNumber)dict["x"]).Text;     // "1"
```

The AST (`TeList`, `TeDictionary`, `TeIdentifier`, `TeLiteralNumber`, `TeLiteralString`)
is visitable: implement `TextExpressionVisitor<T>` or use the built-in
`TextExpressionComposer.Generate(expr)` to render an AST back to DSL text. Parsing is
thread-safe (the shared Irony parser is locked internally).

## 11. Index sets: the geometric-algebra core

TextComposerLib grew out of geometric-algebra code generation, and its computational core
is a family of ordered integer set structures used to model basis blades.

`IndexSet` — an immutable, compact set of non-negative integers (single `ulong` fast path,
block arrays beyond 64 bits):

```csharp
using TextComposerLib.Structures.IndexSets;

var a = IndexSet.Create(1, 2, 3);
var b = IndexSet.Create(3, 4);

var union = a | b;                 // {1, 2, 3, 4}
var inter = a & b;                 // {3}
var diff = a - b;                  // {1, 2}
var contains = union.SetContains(4);   // true

foreach (var subset in a.GetSubsets())
    Console.WriteLine(subset);

//Geometric-algebra signs and products (IntegerSign: Positive / Negative / Zero):
var gpSign = a.EGpSign(b);            // sign of the geometric product a*b
var opSign = a.OpSign(b);             // sign of the outer product
var lcpSign = a.ELcpSign(b);          // sign of the left contraction
int swaps = a.SetCountSwaps(b);       // number of index swaps reordering a into b
var reversedSign = a.ReverseSign();   // sign of the reverse of blade a
```

`SmallIndexSet` — the same concept optimized for at most 7 indices, packed into one
`ulong`; use it in hot loops. The two types interoperate through explicit conversions:

```csharp
SmallIndexSet small = (SmallIndexSet)IndexSet.Create(2, 5, 9);  // throws if > 7 indices
IndexSet back = (IndexSet)small;                                   // widening always succeeds
```

Combinadic encoding maps between ranks and fixed-size sets — the basis of dense blade
indexing in GA libraries:

```csharp
//The 3-element set at rank 42, and back:
var blade = IndexSet.EncodeUInt64AsCombinadic(42, 3);
ulong rank = blade.DecodeCombinadicToUInt64();   // 42
```

## 12. Combinatorics helpers

`TextComposerLib.Structures.Combinations` provides exact integer combinatorics:

```csharp
using TextComposerLib.Structures.Combinations;

ulong c = 65.ComputeBinomialCoefficient(32);        // exact, overflow-safe

//All 64-bit patterns with 3 set bits (static method):
foreach (var pattern in UInt64BitUtils.OnesPermutations(6, 3))
    Console.WriteLine(Convert.ToString((long)pattern, 2));

var pascal = new PascalTriangleUInt64(30);           // cached binomial rows
ulong choose = pascal[10, 5];                        // 252
```

`FactoredRationalInt64` represents rationals as products of prime powers and computes
products/quotients of factorials, permutations, and combinations **exactly** — convenient
for closed-form GA coefficient formulas:

```csharp
var r = FactoredRationalInt64.Create()
    .TimesCombination(10, 5)
    .DivideFactorial(3);

Console.WriteLine(r.ToFloat64());  // exact rational, converted to double
```

## 13. Composing whole files

`TextFilesComposer` manages an in-memory tree of files, then saves them all:

```csharp
using TextComposerLib.Files;

var project = new TextFilesComposer();   // platform path separator, UTF-8 by default

project
    .InitializeFile("src/Program.cs", "// auto-generated")
    .ActiveFileTextComposer.AppendLine("class Program {}");

project
    .SelectFolder("src/generated")
    .InitializeFile("Math.cs", "namespace Gen { }");

project.FinalizeAllFiles();
project.SaveToFolder("/path/to/output");
```

- `SelectFolder` / `DownFolder` / `UpFolder` navigate the virtual folder tree;
  `SelectFile` creates-or-opens a file under the active folder.
- `FinalizeText()` freezes a file's text; `SaveToFolder(root)` finalizes everything,
  creates directories, and writes all files, returning `false` and logging errors on
  failures (check `ComposerLog`).
- Default encoding is UTF-8 without BOM (`FilesEncoding` to change). The path separator
  is `Path.DirectorySeparatorChar`; pass a custom one to the constructor for
  platform-independent layouts.

`TextFileComposer` is the single-file variant (compose → `FinalizeText()` →
`SaveToDisk(rootFolder)`).

## 14. Settings, logging, and progress reporting

**Settings** — `SettingsComposer` is a string dictionary with a parent chain (children
inherit and can override), XML import/export, and tolerant `Add`/`Update` semantics:

```csharp
using TextComposerLib.Settings;

var defaults = new SettingsComposer();
defaults["indent"] = "4";

var userSettings = new SettingsComposer(defaults);
userSettings["indent"] = "2";

Console.WriteLine(userSettings["indent"]);    // "2" (own value)
Console.WriteLine(userSettings["missing"]);   // "" (not found anywhere)
```

Save/load with `ToFile()` / `UpdateFromFile()` (set `FilePath` or pass a path); the
converter's element/attribute names are configurable via `SettingsXmlConverter`.

**Event log** — `EventLogComposer` times nested operations:

```csharp
using TextComposerLib.Loggers.EventLog;

var log = new EventLogComposer();

var outerId = log.StartEvent("render");
var innerId = log.StartEvent("step");
log.EndEvent(innerId);
log.EndEvent(outerId);     // ending an ancestor implicitly ends still-open descendants

Console.WriteLine(log.RootEventsSpanToString());
```

**Progress reporting** — implement `IProgressReportSource` (a `ProgressSourceId` string
plus a `Progress` composer) and report through the extension methods; UIs subscribe to
`ProgressEvent` / `ErrorEvent`:

```csharp
var source = new MyProgressSource();   // implements IProgressReportSource

var id = source.ReportStart("compiling", "templates/*.tpl");
try { /* work */ source.ReportNormal("compiling", "50%"); }
finally { source.ReportFinish(id, "done", ProgressEventArgsResult.Success); }

source.Progress.RequestStop();         // ask a running operation to cancel;
source.Progress.CheckRequestStop();    // it throws OperationCanceledException at the next check
```

## 15. Generating JavaScript code

`TextComposerLib.Code.JavaScript` provides a typed DOM for JavaScript expressions and
statements. The fluent extension methods emit into `JavaScriptCodeComposer.DefaultComposer`
(a per-thread instance):

```csharp
using TextComposerLib.Code.JavaScript;

var x = "x".JsLet(3.AsJsNumber());                    // emits: let x = 3;
var y = "y".JsLet(new JsNumber(4.5));                 // emits: let y = 4.5;
var title = "title".JsSet("three.js".AsJsString());   // emits: title = "three.js";

var obj = new JsObject(new Dictionary<string, JsType>
{
    ["name"] = "three.js".AsJsString(),
    ["size"] = 10.AsJsNumber(),
    ["tags"] = new JsArray("a".AsJsString(), "b".AsJsString())
});

//Emit any statement from pre-built values:
JavaScriptCodeComposer.DefaultComposer
    .CodeLine($"const config = {obj.GetJsCode()};");

Console.WriteLine(JavaScriptCodeComposer.DefaultComposer);
```

Every JS value type (`JsNumber`, `JsString`, `JsBoolean`, `JsArray`, `JsObject`,
`JsFloat32Array`, `JsTextCode` for raw snippets) implements `GetJsCode()`/`GetCsCode()`
and supports variable binding (`AsJsNumberVariable`, `JsSet`, `JsLet`, `JsConst`).

## 16. Practical notes

**Output accuracy**
- Number formatting across the library is culture-invariant — generated code always uses
  `.` as the decimal separator regardless of the current culture.
- Files default to UTF-8 without BOM; change via `FilesEncoding` / the `encoding`
  parameter of `SaveToDisk`/`GetFinalContents`.

**Thread safety**
- Safe for concurrent use: text-expression parsing (internally locked),
  `JavaScriptCodeComposer.DefaultComposer` (per-thread), the static parametric templates,
  string hashing, `StringRegExUtils` (cached compiled regexes).
- Not thread-safe by design: individual composer *instances* (`LinearTextComposer`,
  `TextFileComposer`, `RegionComposer`, …) — guard shared instances externally.

**Performance tips**
- Prefer `IndexSet`/`SmallIndexSet` over `HashSet<int>` for blade index sets — the
  UInt64 fast path makes union/intersection/containment single-instruction operations.
- Structured composers render via `Generate()`; calling it repeatedly re-renders without
  consuming the items.
- `PascalTriangleUInt64` caches rows: construct one for the maximum n you need and reuse
  it instead of recomputing binomials.

**Where to go next**
- [Public API Reference](Public-Api-Reference.md) — every public type and member.
- The test suite (`TextComposerLib.Tests` in the repository) doubles as a large catalog
  of working examples for each component.
