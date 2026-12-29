using TextComposerLib.Structures.BitManipulation;

namespace TextComposerLib.Tests.BitManipulation;

public class TriStateValueTests
{
    [Fact]
    public void AndOperator_FollowsKleeneLogic()
    {
        Assert.Equal(TriStateValue.True, TriStateValue.True & TriStateValue.True);
        Assert.Equal(TriStateValue.False, TriStateValue.True & TriStateValue.False);
        Assert.Equal(TriStateValue.False, TriStateValue.False & TriStateValue.Undecided);
        Assert.Equal(TriStateValue.Undecided, TriStateValue.True & TriStateValue.Undecided);
        Assert.Equal(TriStateValue.Undecided, TriStateValue.Undecided & TriStateValue.Undecided);
    }

    [Fact]
    public void OrOperator_FollowsKleeneLogic()
    {
        Assert.Equal(TriStateValue.True, TriStateValue.True | TriStateValue.False);
        Assert.Equal(TriStateValue.True, TriStateValue.Undecided | TriStateValue.True);
        Assert.Equal(TriStateValue.False, TriStateValue.False | TriStateValue.False);
        Assert.Equal(TriStateValue.Undecided, TriStateValue.False | TriStateValue.Undecided);
        Assert.Equal(TriStateValue.Undecided, TriStateValue.Undecided | TriStateValue.Undecided);
    }

    [Fact]
    public void XorOperator_FollowsKleeneLogic()
    {
        Assert.Equal(TriStateValue.False, TriStateValue.True ^ TriStateValue.True);
        Assert.Equal(TriStateValue.True, TriStateValue.True ^ TriStateValue.False);
        Assert.Equal(TriStateValue.Undecided, TriStateValue.True ^ TriStateValue.Undecided);
        Assert.Equal(TriStateValue.Undecided, TriStateValue.Undecided ^ TriStateValue.Undecided);
    }

    [Fact]
    public void NotOperator_FollowsKleeneLogic()
    {
        Assert.Equal(TriStateValue.False, !TriStateValue.True);
        Assert.Equal(TriStateValue.True, !TriStateValue.False);
        Assert.Equal(TriStateValue.Undecided, !TriStateValue.Undecided);
        Assert.Equal(TriStateValue.False, -TriStateValue.True);
        Assert.Equal(TriStateValue.True, -TriStateValue.False);
        Assert.Equal(TriStateValue.Undecided, -TriStateValue.Undecided);
    }

    [Fact]
    public void Power_ZeroExponent_ReturnsTrue()
    {
        //Regression: Undecided.Power(0) previously threw an exception;
        //any value raised to the power zero is True
        Assert.Equal(TriStateValue.True, TriStateValue.Undecided.Power(0));
        Assert.Equal(TriStateValue.True, TriStateValue.True.Power(0));
        Assert.Equal(TriStateValue.True, TriStateValue.False.Power(0));
    }

    [Fact]
    public void Power_PositiveExponents_FollowSignRules()
    {
        Assert.Equal(TriStateValue.True, TriStateValue.True.Power(5));
        Assert.Equal(TriStateValue.False, TriStateValue.False.Power(3));
        Assert.Equal(TriStateValue.True, TriStateValue.False.Power(2));
        Assert.Equal(TriStateValue.Undecided, TriStateValue.Undecided.Power(2));
    }

    [Fact]
    public void Power_NegativeExponentOfUndecided_Throws()
    {
        Assert.Throws<InvalidOperationException>(
            () => TriStateValue.Undecided.Power(-1)
        );
    }

    [Fact]
    public void EqualityAndComparison_FollowStoredValues()
    {
        Assert.True(TriStateValue.True == TriStateValue.True);
        Assert.True(TriStateValue.True != TriStateValue.False);
        Assert.True(TriStateValue.False < TriStateValue.Undecided);
        Assert.True(TriStateValue.Undecided < TriStateValue.True);
        Assert.Equal(1, TriStateValue.True.ToInt32());
        Assert.Equal(-1, TriStateValue.False.ToInt32());
        Assert.Equal(0, TriStateValue.Undecided.ToInt32());
    }
}
