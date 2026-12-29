using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

// Generates the full public API reference markdown for TextComposerLib from the
// compiled assembly + its XML documentation file.
// Usage: dotnet run -- <assembly.dll> <doc.xml> <output.md>

var assemblyPath = args[0];
var xmlPath = args[1];
var outputPath = args[2];

// Resolve the library's dependencies from its own directory or the NuGet cache
// (locations taken from the library's runtime deps.json)
var libDir = Path.GetDirectoryName(Path.GetFullPath(assemblyPath))!;
var depDirs = new List<string>();
var depsFile = Path.Combine(libDir, Path.GetFileNameWithoutExtension(assemblyPath) + ".deps.json");
if (File.Exists(depsFile))
{
    foreach (var line in File.ReadAllLines(depsFile))
    {
        var m = Regex.Match(line, @"""([^""]+)/([0-9][^""]*)""\s*:");
        if (m.Success)
            depDirs.Add(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".nuget", "packages", m.Groups[1].Value.ToLowerInvariant(), m.Groups[2].Value));
    }
}
AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
{
    var simpleName = new AssemblyName(e.Name).Name;
    var candidates = new List<string> { Path.Combine(libDir, simpleName + ".dll") };
    foreach (var dir in depDirs)
    {
        var libRoot = Path.Combine(dir, "lib");
        if (Directory.Exists(libRoot))
        {
            var tfm = Directory.GetDirectories(libRoot)
                .OrderByDescending(d => d).FirstOrDefault(d =>
                    File.Exists(Path.Combine(d, simpleName + ".dll")));
            if (tfm != null) candidates.Add(Path.Combine(tfm, simpleName + ".dll"));
        }
    }
    foreach (var c in candidates)
        if (File.Exists(c))
            try { return Assembly.LoadFrom(c); } catch { }
    return null;
};

var assembly = Assembly.LoadFrom(assemblyPath);

// ---- Load XML docs into a member-name -> doc lookup ----
var docs = new Dictionary<string, XElement>();
var docRoot = XDocument.Load(xmlPath).Root!;
foreach (var member in docRoot.Element("members")!.Elements("member"))
{
    var name = member.Attribute("name")?.Value;
    if (name != null) docs[name] = member;
}

string? GetDocText(string memberName, string elementName)
{
    if (!docs.TryGetValue(memberName, out var member)) return null;
    var el = member.Element(elementName);
    if (el == null) return null;
    var text = string.Join(" ", el.Nodes().Select(n => n.ToString(SaveOptions.None)));
    // normalize whitespace but keep <c>/<see> readable
    text = Regex.Replace(text, @"\s+", " ").Trim();
    // render common inline tags as markdown
    text = text.Replace("<c>", "`").Replace("</c>", "`");
    text = Regex.Replace(text, @"<see cref=""([^""]+)""\s*/>", m => $"`{SimplifyCref(m.Groups[1].Value)}`");
    text = Regex.Replace(text, @"<seealso cref=""([^""]+)""\s*/>", m => $"`{SimplifyCref(m.Groups[1].Value)}`");
    text = Regex.Replace(text, @"<paramref name=""([^""]+)""\s*/>", m => $"`{m.Groups[1].Value}`");
    text = Regex.Replace(text, @"<typeparamref name=""([^""]+)""\s*/>", m => $"`{m.Groups[1].Value}`");
    text = Regex.Replace(text, @"<para>\s*</para>", "");
    text = Regex.Replace(text, @"</?para>", " ");
    text = Regex.Replace(text, @"<b>", "**").Replace(@"</b>", "**");
    text = Regex.Replace(text, @"<i>", "*").Replace(@"</i>", "*");
    text = Regex.Replace(text, @"&lt;", "<").Replace(@"&gt;", ">").Replace(@"&amp;", "&");
    text = Regex.Replace(text, @"\s+", " ").Trim();
    return text.Length == 0 ? null : text;
}

string SimplifyCref(string cref)
{
    // "M:TextComposerLib.Text.Linear.LinearTextComposer.Append(System.String)" -> "Append(string)"
    var m = Regex.Match(cref, @"^([MPTFE]):(.+)$");
    if (!m.Success) return cref;
    var kind = m.Groups[1].Value;
    var full = m.Groups[2].Value;
    var namePart = full;
    var paramPart = "";
    var paren = full.IndexOf('(');
    if (paren >= 0)
    {
        namePart = full[..paren];
        paramPart = full[paren..];
    }
    var shortName = namePart.Split('.').Last();
    var genericBacktick = shortName.IndexOf('`');
    if (genericBacktick >= 0 && kind == "M")
    {
        // method with generic args: move `N to type params
        var arity = int.Parse(shortName[(genericBacktick + 1)..]);
        shortName = shortName[..genericBacktick];
        var typeParams = string.Join(", ", paramPart
            .Trim('(', ')')
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .TakeLast(arity)
            .Select(p => Regex.Replace(p.Split('.').Last().Split('`')[0] + "??", @"\?\?", "")));
        // too fragile; just drop params for generics
        return shortName + "<T>";
    }
    if (genericBacktick >= 0) shortName = shortName[..genericBacktick] + "<T>";
    if (kind == "M" && paramPart.Length > 0)
    {
        var ps = paramPart.Trim('(', ')')
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split('.').Last()
                .Replace("`0", "")
                .Replace("@", ""));
        return shortName + "(" + string.Join(", ", ps) + ")";
    }
    return shortName;
}

// ---- Signature formatting ----
string TypeName(Type t)
{
    if (t.IsArray)
    {
        var rank = t.GetArrayRank();
        var commas = rank == 1 ? "" : new string(',', rank - 1);
        return TypeName(t.GetElementType()!) + "[" + commas + "]";
    }
    if (t.IsByRef) return TypeName(t.GetElementType()!);
    if (t.IsPointer) return TypeName(t.GetElementType()!) + "*";
    if (t.IsGenericType)
    {
        var name = t.Name.Split('`')[0];
        var args = t.GetGenericArguments().Select(TypeName);
        return $"{name}<{string.Join(", ", args)}>";
    }
    return t.Name switch
    {
        "Int32" => "int", "Int64" => "long", "UInt32" => "uint", "UInt64" => "ulong",
        "Int16" => "short", "UInt16" => "ushort", "Byte" => "byte", "SByte" => "sbyte",
        "Single" => "float", "Double" => "double", "Decimal" => "decimal",
        "Boolean" => "bool", "String" => "string", "Char" => "char", "Object" => "object",
        "Void" => "void",
        _ => t.Name
    };
}

string FullTypeName(Type t)
{
    var ns = t.Namespace ?? "";
    var name = TypeName(t);
    return ns.Length > 0 ? $"{ns}.{name}" : name;
}

string ParamSig(ParameterInfo p, bool extensionThis)
{
    var prefix = "";
    if (p.Position == 0 && extensionThis) prefix = "this ";
    var type = TypeName(p.ParameterType);
    if (p.ParameterType.IsByRef) type = TypeName(p.ParameterType.GetElementType()!) + (p.IsOut ? " out" : " ref");
    var def = p.HasDefaultValue ? $" = {FormatDefault(p.DefaultValue)}" : "";
    return $"{prefix}{type} {p.Name}{def}";
}

string FormatDefault(object? d) => d switch
{
    null => "null",
    bool b => b ? "true" : "false",
    string s => $"\"{s}\"",
    _ => d.ToString() ?? "null"
};

// ---- Enumerate public types ----
var exportedTypes = assembly.GetExportedTypes()
    .Where(t => t.IsPublic)
    .OrderBy(t => t.Namespace)
    .ThenBy(t => t.Name)
    .ToList();

var sb = new StringBuilder();
sb.AppendLine("# TextComposerLib — Public API Reference");
sb.AppendLine();
sb.AppendLine($"Generated from `TextComposerLib.dll` (version {assembly.GetName().Version}, .NET 10).");
sb.AppendLine("Every public type and member is listed with its signature and documentation summary.");
sb.AppendLine();
sb.AppendLine("## Contents");
sb.AppendLine();

var namespaces = exportedTypes.Select(t => t.Namespace ?? "(global)").Distinct().OrderBy(n => n).ToList();
foreach (var ns in namespaces)
{
    var anchor = ns.ToLowerInvariant().Replace('.', '-').Replace('(', '-').Replace(')', '-');
    sb.AppendLine($"- [`{ns}`](#{anchor}) ({exportedTypes.Count(t => (t.Namespace ?? "(global)") == ns)} types)");
}
sb.AppendLine();

foreach (var ns in namespaces)
{
    sb.AppendLine($"## `{ns}`");
    sb.AppendLine();

    foreach (var type in exportedTypes.Where(t => (t.Namespace ?? "(global)") == ns))
    {
        EmitType(type);
    }
}

void EmitType(Type type)
{
    var kind = type.IsInterface ? "interface"
        : type.IsEnum ? "enum"
        : type.IsValueType ? "struct"
        : "class";

    var decl = $"public {kind} {TypeName(type)}";
    if (type.BaseType != null && type.BaseType != typeof(object) && type.BaseType != typeof(ValueType))
        decl += $" : {FullTypeName(type.BaseType)}";
    var ifaces = type.GetInterfaces()
        .Where(i => i.IsPublic)
        .Select(TypeName)
        .ToList();
    if (ifaces.Count > 0)
        decl += (type.BaseType != null && type.BaseType != typeof(object) && type.BaseType != typeof(ValueType) ? ", " : " : ")
            + string.Join(", ", ifaces);

    sb.AppendLine($"### {TypeName(type)}");
    sb.AppendLine();
    sb.AppendLine("```csharp");
    sb.AppendLine(decl);
    sb.AppendLine("```");
    sb.AppendLine();

    var typeDocName = $"T:{type.FullName}";
    var summary = GetDocText(typeDocName, "summary");
    if (summary != null)
    {
        sb.AppendLine(summary);
        sb.AppendLine();
    }
    var remarks = GetDocText(typeDocName, "remarks");
    if (remarks != null)
    {
        sb.AppendLine($"> {remarks}");
        sb.AppendLine();
    }

    if (type.IsEnum)
    {
        sb.AppendLine("**Values**");
        sb.AppendLine();
        sb.AppendLine("| Name | Description |");
        sb.AppendLine("| --- | --- |");
        foreach (var name in Enum.GetNames(type))
        {
            var d = GetDocText($"F:{type.FullName}.{name}", "summary") ?? "";
            sb.AppendLine($"| `{name}` | {d.Replace("|", "\\|")} |");
        }
        sb.AppendLine();
        return;
    }

    // Constructors
    var ctors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance)
        .OrderBy(c => c.GetParameters().Length).ToList();
    if (ctors.Count > 0 && !type.IsValueType)
    {
        sb.AppendLine("**Constructors**");
        sb.AppendLine();
        foreach (var c in ctors)
        {
            var ps = c.GetParameters().Select(p => ParamSig(p, false));
            sb.AppendLine("```csharp");
            sb.AppendLine($"public {type.Name}({string.Join(", ", ps)})");
            sb.AppendLine("```");
            var d = GetDocText($"M:{type.FullName}.#ctor" +
                (c.GetParameters().Length > 0
                    ? "(" + string.Join(",", c.GetParameters().Select(p => p.ParameterType.FullName)) + ")"
                    : ""), "summary");
            if (d != null) sb.AppendLine(d);
            sb.AppendLine();
        }
    }

    // Properties
    var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
        .OrderBy(p => p.Name).ToList();
    if (props.Count > 0)
    {
        sb.AppendLine("**Properties**");
        sb.AppendLine();
        sb.AppendLine("| Signature | Description |");
        sb.AppendLine("| --- | --- |");
        foreach (var p in props)
        {
            var getter = p.GetMethod?.IsPublic == true;
            var setter = p.SetMethod?.IsPublic == true;
            var access = getter && setter ? "{ get; set; }" : getter ? "{ get; }" : "{ set; }";
            var statik = p.GetMethod?.IsStatic == true || p.SetMethod?.IsStatic == true ? "static " : "";
            var sig = $"`public {statik}{TypeName(p.PropertyType)} {p.Name} {access}`";
            var d = GetDocText($"P:{type.FullName}.{p.Name}", "summary") ?? "";
            sb.AppendLine($"| {sig} | {d.Replace("|", "\\|")} |");
        }
        sb.AppendLine();
    }

    // Methods (public, declared on this type; include extension methods on static classes)
    var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
        .Where(m => !m.IsSpecialName) // skip property/event accessors, operators handled below
        .Where(m => !m.Name.StartsWith("op_") && !m.Name.StartsWith("get_") && !m.Name.StartsWith("set_"))
        .OrderBy(m => m.Name).ThenBy(m => m.GetParameters().Length).ToList();
    if (methods.Count > 0)
    {
        sb.AppendLine(type.IsAbstract && type.IsSealed ? "**Methods** (extension methods)" : "**Methods**");
        sb.AppendLine();
        foreach (var m in methods)
        {
            var isExt = type.IsAbstract && type.IsSealed && m.IsStatic &&
                        m.GetParameters().Length > 0 &&
                        m.GetParameters()[0].GetCustomAttribute<ParamArrayAttribute>() == null &&
                        m.GetParameters()[0].ParameterType.Namespace?.StartsWith("TextComposerLib") != true;
            var extThis = m.IsDefined(typeof(System.Runtime.CompilerServices.ExtensionAttribute), false);
            var ps = m.GetParameters().Select(p => ParamSig(p, extThis && p.Position == 0));
            var statik = m.IsStatic ? (extThis ? "" : "static ") : "";
            var generics = m.IsGenericMethodDefinition
                ? "<" + string.Join(", ", m.GetGenericArguments().Select(a => a.Name)) + ">"
                : "";
            sb.AppendLine("```csharp");
            sb.AppendLine($"public {statik}{TypeName(m.ReturnType)} {m.Name}{generics}({string.Join(", ", ps)})");
            sb.AppendLine("```");
            var docKey = $"M:{DocNameForMethod(m)}";
            var d = GetDocText(docKey, "summary");
            if (d != null) sb.AppendLine(d);
            sb.AppendLine();
        }
    }

    // Operators
    var ops = type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
        .Where(m => m.IsSpecialName && m.Name.StartsWith("op_") &&
                    m.Name is "op_Implicit" or "op_Explicit" or "op_Equality" or "op_Inequality")
        .OrderBy(m => m.Name).ToList();
    if (ops.Count > 0)
    {
        sb.AppendLine("**Operators**");
        sb.AppendLine();
        sb.AppendLine("| Operator | Description |");
        sb.AppendLine("| --- | --- |");
        foreach (var op in ops)
        {
            var opName = op.Name switch
            {
                "op_Implicit" => $"implicit operator {TypeName(op.ReturnType)}({TypeName(op.GetParameters()[0].ParameterType)})",
                "op_Explicit" => $"explicit operator {TypeName(op.ReturnType)}({TypeName(op.GetParameters()[0].ParameterType)})",
                "op_Equality" => $"operator ==({TypeName(op.GetParameters()[0].ParameterType)}, {TypeName(op.GetParameters()[1].ParameterType)})",
                "op_Inequality" => $"operator !=({TypeName(op.GetParameters()[0].ParameterType)}, {TypeName(op.GetParameters()[1].ParameterType)})",
                _ => op.Name
            };
            var d = GetDocText($"M:{DocNameForMethod(op)}", "summary") ?? "";
            sb.AppendLine($"| `{opName}` | {d.Replace("|", "\\|")} |");
        }
        sb.AppendLine();
    }

    // Events
    var events = type.GetEvents(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
        .OrderBy(e => e.Name).ToList();
    if (events.Count > 0)
    {
        sb.AppendLine("**Events**");
        sb.AppendLine();
        sb.AppendLine("| Signature | Description |");
        sb.AppendLine("| --- | --- |");
        foreach (var e in events)
        {
            var sig = $"`public event {TypeName(e.EventHandlerType!)} {e.Name}`";
            var d = GetDocText($"E:{type.FullName}.{e.Name}", "summary") ?? "";
            sb.AppendLine($"| {sig} | {d.Replace("|", "\\|")} |");
        }
        sb.AppendLine();
    }
}

string DocNameForMethod(MethodInfo m)
{
    var declaringFull = m.DeclaringType!.FullName!;
    var name = m.Name;
    if (m.IsGenericMethodDefinition)
        name += "`" + m.GetGenericArguments().Length;
    var ps = m.GetParameters()
        .Select(p =>
        {
            var pt = p.ParameterType;
            if (pt.IsByRef) pt = pt.GetElementType()!;
            var pn = pt.FullName ?? pt.Name;
            if (pt.IsGenericType)
            {
                // construct the metadata-style generic name
                var genericDef = pt.GetGenericTypeDefinition();
                var gname = (genericDef.FullName ?? genericDef.Name).Split('[')[0] + "[" +
                    string.Join(",", pt.GetGenericArguments().Select(a =>
                    {
                        var an = a.FullName ?? a.Name;
                        return a.IsGenericType ? "System.Collections.Generic.IEnumerable`1" : an;
                    })) + "]";
                return gname;
            }
            return pn;
        });
    var paramList = string.Join(",", ps);
    return paramList.Length > 0
        ? $"{declaringFull}.{name}({paramList})"
        : $"{declaringFull}.{name}";
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
File.WriteAllText(outputPath, sb.ToString());

var typeCount = exportedTypes.Count;
var memberCount = 0;
foreach (var t in exportedTypes)
{
    memberCount += t.GetConstructors(BindingFlags.Public | BindingFlags.Instance).Length;
    memberCount += t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly).Length;
    memberCount += t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
        .Count(m => !m.IsSpecialName);
}
Console.WriteLine($"Wrote {outputPath}: {namespaces.Count} namespaces, {typeCount} types, ~{memberCount} members");
