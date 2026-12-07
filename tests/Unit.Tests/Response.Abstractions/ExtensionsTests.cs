using Ogu.Response.Abstractions;
using System.ComponentModel;

namespace Unit.Tests.Response.Abstractions;

public class ExtensionsTests
{
    [Fact]
    public void GetValue_WithCorrectEnumType_ShouldReturnEnumValue()
    {
        const Sample sample = Sample.Second;

        // Act
        var value = Extensions.GetValue(sample);

        // Assert
        Assert.NotEqual(66, value);
        Assert.Equal((short)66, value);
    }

    [Theory]
    [InlineData((short)-1)]
    [InlineData((short)0)]
    [InlineData((short)123)]
    public void GetValue_WithUndefinedEnumValue_ShouldReturnUnderlyingValue(short expected)
    {
        var sample = (Sample)expected;

        // Act
        var value = Extensions.GetValue(sample);

        // Assert
        Assert.Equal(expected, Assert.IsType<short>(value));
    }

    [Fact]
    public void GetValue_WithCombinedFlags_ShouldReturnUnderlyingValue()
    {
        const SampleFlags sample = SampleFlags.First | SampleFlags.Second;

        // Act
        var value = Extensions.GetValue(sample);

        // Assert
        Assert.Equal(3L, Assert.IsType<long>(value));
    }

    [Theory]
    [InlineData(ulong.MaxValue)]
    [InlineData(ulong.MaxValue - 1)]
    public void GetValue_WithUnsignedEnum_ShouldReturnUnderlyingValue(ulong expected)
    {
        var sample = (UnsignedSample)expected;

        // Act
        var value = Extensions.GetValue(sample);

        // Assert
        Assert.Equal(expected, Assert.IsType<ulong>(value));
    }

    [Fact]
    public void GetTitleFromEnum_WhenFound_ShouldReturnEnumTitle()
    {
        const Sample sample = Sample.First;

        // Act
        var title = Extensions.GetTitleFromEnum<Sample>(sample.ToString());

        // Assert
        Assert.NotNull(title);
        Assert.Equal("First Title", title);
    }

    [Fact]
    public void GetTitleFromEnum_WhenNotFound_ShouldReturnEnumTitle()
    {
        const Sample sample = Sample.Second;

        // Act
        var title = Extensions.GetTitleFromEnum<Sample>(sample.ToString());

        // Assert
        Assert.Null(title);
    }

    [Fact]
    public void GetDescriptionFromEnum_WhenFound_ShouldReturnEnumDescription()
    {
        const Sample sample = Sample.First;

        // Act
        var description = Extensions.GetDescriptionFromEnum<Sample>(sample.ToString());

        // Assert
        Assert.NotNull(description);
        Assert.Equal("First Description", description);
    }

    [Fact]
    public void GetDescriptionFromEnum_WhenNotFound_ShouldReturnEnumDescription()
    {
        const Sample sample = Sample.Second;

        // Act
        var description = Extensions.GetDescriptionFromEnum<Sample>(sample.ToString());

        // Assert
        Assert.Null(description);
    }

    [Fact]
    public void GetTracesFromEnum_WhenFound_ShouldReturnEnumTraces()
    {
        const Sample sample = Sample.First;

        // Act
        var traces = Extensions.GetTracesFromEnum<Sample>(sample.ToString());

        Assert.NotNull(traces);
        Assert.Equal("First Traces", traces);
    }

    [Fact]
    public void GetTracesFromEnum_WhenNotFound_ShouldReturnEnumTraces()
    {
        const Sample sample = Sample.Second;

        // Act
        var traces = Extensions.GetTracesFromEnum<Sample>(sample.ToString());

        // Assert
        Assert.Null(traces);
    }

    [Fact]
    public void GetHelpLinkFromEnum_WhenFound_ShouldReturnEnumHelpLink()
    {
        const Sample sample = Sample.First;

        // Act
        var helpLink = Extensions.GetHelpLinkFromEnum<Sample>(sample.ToString());

        // Assert
        Assert.NotNull(helpLink);
        Assert.Equal("First HelpLink", helpLink);
    }

    [Fact]
    public void GetHelpLinkFromEnum_WhenNotFound_ShouldReturnEnumHelpLink()
    {
        const Sample sample = Sample.Second;

        // Act
        var helpLink = Extensions.GetHelpLinkFromEnum<Sample>(sample.ToString());

        // Assert
        Assert.Null(helpLink);
    }

    [Fact]
    public void GetErrorAttributeFromEnum_WhenFound_ShouldReturnErrorAttribute()
    {
        const Sample sample = Sample.Third;

        // Act
        var errorAttribute = Extensions.GetErrorAttributeFromEnum<Sample>(sample.ToString());

        // Assert
        Assert.NotNull(errorAttribute);
        Assert.Equal("Third Title", errorAttribute.Title);
        Assert.Equal("Third Description", errorAttribute.Description);
        Assert.Equal("Third Traces", errorAttribute.Traces);
        Assert.Equal("Third HelpLink", errorAttribute.HelpLink);
    }

    [Fact]
    public void GetErrorAttributeFromEnum_WhenNotFound_ShouldReturnNull()
    {
        const Sample sample = Sample.Second;

        // Act
        var errorAttribute = Extensions.GetErrorAttributeFromEnum<Sample>(sample.ToString());

        // Assert
        Assert.Null(errorAttribute);
    }

    [Flags]
    public enum SampleFlags : long
    {
        First = 1,
        Second = 2
    }

    public enum UnsignedSample : ulong
    {
        Maximum = ulong.MaxValue
    }

    public enum Sample : short
    {
        [Title("First Title")]
        [Description("First Description")]
        [Traces("First Traces")]
        [HelpLink("First HelpLink")]
        First = 55,

        Second = 66,

        [Error("Third Title", "Third Description", "Third Traces", "Third HelpLink")]
        Third = 77
    }
}