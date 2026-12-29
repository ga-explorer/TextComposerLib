using System.Text;

namespace TextComposerLib.Text.Tabular;

/// <summary>
/// Prints a 2D array of strings as a text table framed with box-drawing characters.
/// Null cells are rendered as empty strings.
/// </summary>
public class ArrayPrinter
{
    #region Declarations

    static bool _isLeftAligned = false;

    const string CellLeftTop = "┌";
    const string CellRightTop = "┐";
    const string CellLeftBottom = "└";
    const string CellRightBottom = "┘";
    //const string CellHorizontalJointTop = "┬";
    //const string CellHorizontalJointbottom = "┴";
    const string CellVerticalJointLeft = "├";
    const string CellTJoint = "┼";
    const string CellVerticalJointRight = "┤";
    //const string CellHorizontalLine = "─";
    const string CellVerticalLine = "│";

    #endregion

    #region Private Methods

    private static int GetMaxCellWidth(string[,] arrValues)
    {
        var maxWidth = 1;

        for (var i = 0; i < arrValues.GetLength(0); i++)
        {
            for (var j = 0; j < arrValues.GetLength(1); j++)
            {
                var length = arrValues[i, j]?.Length ?? 0;
                if (length > maxWidth)
                {
                    maxWidth = length;
                }
            }
        }

        return maxWidth;
    }

    private static string GetDataInTableFormat(string[,] arrValues)
    {
        if (arrValues == null)
            return string.Empty;

        var dimension1Length = arrValues.GetLength(0);
        var dimension2Length = arrValues.GetLength(1);

        var maxCellWidth = GetMaxCellWidth(arrValues);
        var indentLength = (dimension2Length * maxCellWidth) + (dimension2Length - 1);

        var formattedString = new StringBuilder();

        //printing top line;
        formattedString.Append(CellLeftTop).Append(Indent(indentLength)).Append(CellRightTop).AppendLine();

        for (var i = 0; i < dimension1Length; i++)
        {
            var lineWithValues = new StringBuilder(CellVerticalLine);
            var line = new StringBuilder(CellVerticalJointLeft);
            for (var j = 0; j < dimension2Length; j++)
            {
                var cellText = arrValues[i, j] ?? string.Empty;
                var value = (_isLeftAligned) ? cellText.PadRight(maxCellWidth, ' ') : cellText.PadLeft(maxCellWidth, ' ');
                lineWithValues.Append(value).Append(CellVerticalLine);
                line.Append(Indent(maxCellWidth));
                if (j < (dimension2Length - 1))
                {
                    line.Append(CellTJoint);
                }
            }
            line.Append(CellVerticalJointRight);
            formattedString.Append(lineWithValues).AppendLine();
            if (i < (dimension1Length - 1))
            {
                formattedString.Append(line).AppendLine();
            }
        }

        //printing bottom line
        formattedString.Append(CellLeftBottom).Append(Indent(indentLength)).Append(CellRightBottom).AppendLine();

        return formattedString.ToString();
    }

    private static string Indent(int count)
    {
        return string.Empty.PadLeft(count, '─');
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Write the given 2D array of strings as a framed text table into the given text writer
    /// </summary>
    /// <param name="arrValues">The array of cell texts (null entries render as empty strings)</param>
    /// <param name="writer">The destination text writer</param>
    public static void PrintToStream(string[,] arrValues, StreamWriter writer)
    {
        if (arrValues == null)
            return;

        writer?.Write(GetDataInTableFormat(arrValues));
    }

    /// <summary>
    /// Write the given 2D array of strings as a framed text table to the console
    /// </summary>
    /// <param name="arrValues">The array of cell texts (null entries render as empty strings)</param>
    public static void PrintToConsole(string[,] arrValues)
    {
        if (arrValues == null)
            return;

        Console.WriteLine(GetDataInTableFormat(arrValues));
    }

    #endregion

    //static void Main(string[] args)
    //{
    //    int value = 997;
    //    string[,] arrValues = new string[5, 5];
    //    for (int i = 0; i < arrValues.GetLength(0); i++)
    //    {
    //        for (int j = 0; j < arrValues.GetLength(1); j++)
    //        {
    //            value++;
    //            arrValues[i, j] = value.ToString();
    //        }
    //    }
    //    ArrayPrinter.PrintToConsole(arrValues);
    //    Console.ReadLine();
    //}
}