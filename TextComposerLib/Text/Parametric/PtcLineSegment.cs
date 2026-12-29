namespace TextComposerLib.Text.Parametric;

internal sealed class PtcLineSegment
{
    internal string SegmentText { get; }

    /// <summary>
    /// The parameter of a parametric segment, or null for a fixed segment
    /// </summary>
    internal PtcParameter? SegmentParameter { get; }

    internal bool IsFixed => SegmentParameter == null;

    internal bool IsParametric => SegmentParameter != null;


    internal PtcLineSegment(string segmentText)
    {
        SegmentText = segmentText;

        SegmentParameter = null;
    }

    internal PtcLineSegment(PtcParameter segmentParameter)
    {
        SegmentText = segmentParameter.ParameterPlaceholder;

        SegmentParameter = segmentParameter;
    }


    public override string ToString()
    {
        return SegmentText;
    }
}