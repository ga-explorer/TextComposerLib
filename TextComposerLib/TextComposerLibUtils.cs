using TextComposerLib.Settings;

namespace TextComposerLib;

/// <summary>
/// Library-wide utilities. Holds the library's global settings composer, whose values are loaded from (and
/// chained to) the "TextComposerLibSettings.xml" file next to the assembly on first use.
/// </summary>
public static class TextComposerLibUtils
{
    private static SettingsComposer SettingsDefaults { get; }
        = new SettingsComposer();

    /// <summary>
    /// The library's global settings, chained to a defaults composer and bound to the settings file
    /// next to the assembly.
    /// </summary>
    internal static SettingsComposer Settings { get; }
        = new SettingsComposer(SettingsDefaults);


    static TextComposerLibUtils()
    {
        //Set default settings
        //SettingsDefaults["graphvizFolder"] = @"C:\Program Files (x86)\Graphviz2.38\bin";

        //Define settings file for GeometricAlgebraFulcrumLib.Utilities.Text
        Settings.FilePath =
            Path.Combine(
                Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? string.Empty,
                "TextComposerLibSettings.xml");

        //Try reading settings file
        var result = Settings.UpdateFromFile(false);

        if (string.IsNullOrEmpty(result) == false)
            //Error wilr reading settings file, tru saving a default settings file
            Settings.ChainToFile();
    }
}