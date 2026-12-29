# TextComposerLib

[![NuGet](https://img.shields.io/nuget/v/TextComposerLib.svg)](https://www.nuget.org/packages/TextComposerLib)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com)
[![Tests](https://img.shields.io/badge/tests-722%20passing-brightgreen)](TextComposerLib.Tests)

**A .NET library for structured text generation — from simple string composition to complete code-library construction.**

TextComposerLib gives you composable, testable building blocks for producing text of any
shape: source code, reports, markup documents, configuration, generated files, and more.
It was originally built for [GMac](https://github.com/ga-explorer/GMac) — a DSL
source-to-source compiler for geometric algebra — and its computational core (index sets,
bit manipulation, combinatorics) is tuned for the demands of mathematically intensive code
generation. Version 2 is a complete modernization: fully reviewed, 722-test validated,
and documented end to end.

## Why TextComposerLib?

- **Composable by design** — every composer implements a common
  [`ITextComposer`](TextComposerLib/Text/ITextComposer.cs) interface with a
  non-destructive `GenerateText()` and `ClearText()`.
- **Accuracy first** — culture-invariant number formatting, UTF-8 default output, exact
  integer combinatorics (overflow-safe binomials, factored rationals), and a validation
  suite of 722 tests guarding every fix.
- **Deep text machinery** — parametric templates, region-based code injection, mapped
  segment transformation, column alignment, line headers, and an expression DSL —
  not just a `StringBuilder` wrapper.
- **A real computational core** — `IndexSet` / `SmallIndexSet` immutable ordered integer
  sets with geometric-algebra sign computations, combinadic ranking, and bit-twiddling
  utilities across 32/64/128-bit widths.
- **Document-ready** — fluent Markdown and AsciiDoc composers, and a multi-file project
  composer that writes whole directory trees.

## Getting started

```
dotnet add package TextComposerLib
```

```csharp
using TextComposerLib.Text.Linear;
using TextComposerLib.Text.Markdown;

// Compose code with indentation control
var code = new LinearTextComposer();
code.AppendLine("public class Demo")
    .AppendLine("{")
    .IncreaseIndentation()
    .AppendLine("public void Hello() => Console.WriteLine(\"Hi\");")
    .DecreaseIndentation()
    .AppendLine("}");
Console.WriteLine(code);

// Compose a Markdown document with the same fluent style
var md = new MarkdownComposer();
md.AppendHeader("Release Notes", 1);
md.AppendBlockCode("dotnet test", "bash");
md.AppendInlineLink("Docs", "https://example.com");
```

## Feature tour

| Area | What you get |
| --- | --- |
| **Linear composition** | Line-oriented builder with indentation, line headers (timestamps, counters), and multi-line-aware appending |
| **Structured lists** | List / stack / queue / priority-queue / dictionary / sequence composers with shared separator & affix model |
| **Documents** | Fluent `MarkdownComposer` (CommonMark + GFM: lists, task items, blockquotes, footnotes, tables, escaping) and a comprehensive `AsciiDocComposer` (admonitions, source/example/sidebar/quote blocks, tables, xrefs, attributes, checklists) |
| **Templates** | `ParametricTextComposer` with named placeholders and multi-line value alignment |
| **Code injection** | `RegionComposer`: parse marked slot regions, regenerate content, preserve surrounding code and indentation |
| **Text transformation** | `MappingComposer`: split text into marked/unmarked segments, transform, recombine |
| **Layout** | `TextColumnsComposer` (aligned columns) and `TableComposer` (headers, separators, transposition) |
| **Expression DSL** | Irony-based parser + visitor AST for nested list/dictionary expressions |
| **Integer sets** | `IndexSet` / `SmallIndexSet`: immutable, set algebra, GA signs (EGp/Op/contractions), combinadic ranking |
| **Combinatorics** | Pascal triangles, exact binomials, permutation enumeration, factored rationals |
| **Files & projects** | `TextFilesComposer`: virtual folder tree, finalize, save-all with logging |
| **Infrastructure** | Hierarchical XML settings, event log, progress reporting |
| **Code generation** | Typed JavaScript DOM/composer; MAT-file (Matlab) reader & writer |

## Documentation

- **[User Guide](docs/User-Guide.md)** — how to start with and make the most of every
  major feature, with runnable examples for each (all examples are verified against the
  library's test suite).
- **[Public API Reference](docs/Public-Api-Reference.md)** — the complete public API:
  all 229 types across 38 namespaces with signatures and documentation, generated from
  the compiled assembly.
- The [test suite](TextComposerLib.Tests) doubles as an extensive catalog of working
  examples for every component.

## What's new in version 2

Version 2 (the first release since 1.0.5 in 2018) is a ground-up review and modernization:

- **73+ bug fixes** — every critical and major defect found in a complete code review,
  each guarded by a regression test (bit-manipulation width edges, set-operation edge
  cases, composer output defects, culture-sensitive formatting, combinatorics overflow…).
- **A real validation suite** — 722 xUnit tests where there were none.
- **Full XML API documentation** (~4,450 doc comments) shipped inside the package.
- **Modern defaults** — UTF-8 output encoding, platform-neutral path separators,
  thread-safe parsing (Irony parser lock, per-thread JavaScript default composer).
- **Completed components** — `TreeTextComposer`, `AsciiDocComposer`, and `TableComposer`
  are now fully implemented; a common `ITextComposer` interface unifies all composers.
- **Clean build** — 0 warnings, 0 errors with nullable reference types enabled.

See the [release notes](https://www.nuget.org/packages/TextComposerLib/2.0.0) for the
full list. Version 2 targets .NET 10; the previous release targeted .NET Framework 4.0.

## Repository layout

```
TextComposerLib.slnx            Solution (library + tests)
TextComposerLib/                The library
  Text/                         Text composition (linear, structured, markdown, parametric, …)
  Structures/                   Index sets, bit manipulation, tuples, lists, combinatorics
  TextExpressions/              Expression DSL (parser, AST, visitors)
  Code/                         JavaScript code DOM, Matlab MAT-file support
  Files/ Settings/ Loggers/     Output and infrastructure components
TextComposerLib.Tests/          722-test validation suite
docs/                           User guide and public API reference
```

## Building and testing

```
dotnet build TextComposerLib/TextComposerLib.csproj
dotnet test  TextComposerLib.Tests/TextComposerLib.Tests.csproj
```

The test suite is fast (a few seconds), fully deterministic, and requires no network
access beyond the initial package restore.

## Contributing

Issues and pull requests are welcome. If you change the library, keep the suite green —
every public component has characterization tests that pin its documented behavior.
To regenerate the API reference after public-surface changes, run the generator in
`scripts/ApiDocGen` against the freshly built assembly.

## License

[MIT](LICENSE) — same as the original project.
