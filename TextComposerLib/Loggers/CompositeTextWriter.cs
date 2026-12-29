using System.Text;

namespace TextComposerLib.Loggers;

/// <summary>
/// A text writer that forwards all output to two underlying writers simultaneously
/// (e.g. the console and a log file). The second writer is disposed on disposal; the first is left open.
/// </summary>
/// <param name="first">The first underlying writer (kept open on dispose, e.g. Console.Out).</param>
/// <param name="second">The second underlying writer (disposed on dispose).</param>
public sealed class CompositeTextWriter(TextWriter first, TextWriter second) : TextWriter
{
    private readonly TextWriter _first = first ?? throw new ArgumentNullException(nameof(first));
    private readonly TextWriter _second = second ?? throw new ArgumentNullException(nameof(second));

    /// <summary>The encoding of the first underlying writer.</summary>
    public override Encoding Encoding => _first.Encoding;

    /// <summary>Writes a character to both underlying writers.</summary>
    /// <param name="value">The character to write.</param>
    public override void Write(char value)
    {
        _first.Write(value);
        _second.Write(value);
    }

    /// <summary>Writes a string to both underlying writers.</summary>
    /// <param name="value">The string to write.</param>
    public override void Write(string? value)
    {
        _first.Write(value);
        _second.Write(value);
    }

    /// <summary>Writes a line to both underlying writers.</summary>
    /// <param name="value">The line to write.</param>
    public override void WriteLine(string? value)
    {
        _first.WriteLine(value);
        _second.WriteLine(value);
    }

    /// <summary>Flushes both underlying writers.</summary>
    public override void Flush()
    {
        _first.Flush();
        _second.Flush();
    }

    /// <summary>Disposes the second underlying writer, leaving the first one open.</summary>
    /// <param name="disposing">True when disposing managed resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // Only dispose the file writer if you own it; leave Console.Out open
            _second.Dispose();
        }
        base.Dispose(disposing);
    }
}