using TextComposerLib.Code.Matlab;

namespace TextComposerLib.Tests.Code;

/// <summary>
/// Validation tests for the Matlab data structures: MiNum matrix elements and the
/// DataExtraction type-conversion functions.
/// </summary>
public class MatlabDataTests
{
    [Fact]
    public void MiNum_StoresItsData()
    {
        var element = new MiNum<byte>(new byte[] { 1, 2, 3 });

        Assert.Equal(new byte[] { 1, 2, 3 }, element.Data);
    }

    [Fact]
    public void GetDataAsDouble_ConvertsByteArray()
    {
        var element = new MiNum<byte>(new byte[] { 1, 2, 3 });

        Assert.Equal(new double[] { 1, 2, 3 }, DataExtraction.GetDataAsDouble(element));
    }

    [Fact]
    public void GetDataAsDouble_ConvertsInt32Array()
    {
        var element = new MiNum<int>(new[] { -2, 5, 100 });

        Assert.Equal(new double[] { -2, 5, 100 }, DataExtraction.GetDataAsDouble(element));
    }

    [Fact]
    public void GetDataAsDouble_ReturnsDoubleArrayDirectly()
    {
        var element = new MiNum<double>(new[] { 1.5, 2.5 });

        Assert.Equal(new double[] { 1.5, 2.5 }, DataExtraction.GetDataAsDouble(element));
    }

    [Fact]
    public void GetDataAsDouble_ConvertsSingleArray()
    {
        var element = new MiNum<float>(new[] { 0.5f, 1.5f });

        Assert.Equal(new double[] { 0.5, 1.5 }, DataExtraction.GetDataAsDouble(element));
    }

    [Fact]
    public void GetDataAsSingle_ConvertsDoubleArray()
    {
        var element = new MiNum<double>(new[] { 2.5 });

        Assert.Equal(new float[] { 2.5f }, DataExtraction.GetDataAsSingle(element));
    }

    [Fact]
    public void GetDataAsUInt8_ReturnsByteArrayDirectly()
    {
        var element = new MiNum<byte>(new byte[] { 10, 20 });

        Assert.Equal(new byte[] { 10, 20 }, DataExtraction.GetDataAsUInt8(element));
    }

    [Fact]
    public void GetDataAsInt32_ReturnsInt32ArrayDirectly()
    {
        var element = new MiNum<int>(new[] { int.MinValue, int.MaxValue });

        Assert.Equal(new[] { int.MinValue, int.MaxValue }, DataExtraction.GetDataAsInt32(element));
    }

    [Fact]
    public void GetDataAsInt16_ConvertsInt32Array()
    {
        var element = new MiNum<int>(new[] { 1, 2 });

        Assert.Equal(new short[] { 1, 2 }, DataExtraction.GetDataAsInt16(element));
    }

    [Fact]
    public void GetDataAsDouble_NonNumericElement_ThrowsHandlerException()
    {
        // MiNum<char> is numeric-storage-shaped but has no conversion case in DataExtraction.
        var element = new MiNum<char>(new[] { 'a', 'b' });

        Assert.Throws<HandlerException>(
            () => DataExtraction.GetDataAsDouble(element));
    }

    [Fact]
    public void GetDataAsSingle_NonNumericElement_ThrowsHandlerException()
    {
        var element = new MiNum<char>(new[] { 'a' });

        Assert.Throws<HandlerException>(
            () => DataExtraction.GetDataAsSingle(element));
    }
}
