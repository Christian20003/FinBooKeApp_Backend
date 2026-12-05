using FinBooKeApp.Core.Shared.Types;

namespace FinBooKeApp.Tests.Core.Shared.Types;

public class ColorUnitTest
{
    [Theory]
    [InlineData("#ff66ee")]
    [InlineData("rgb(55,201,66)")]
    [InlineData("cmyk(15, 55, 98, 30)")]
    [InlineData("hsl(250, 28%, 8%)")]
    public void IsValid_WhenColorHasValidFormat_ReturnTrue(string color)
    {
        var result = Color.IsValid(color);

        Assert.True(result);
    }

    [Theory]
    [InlineData("#ff6ee")]
    [InlineData("(55,201,66)")]
    [InlineData("Hello World")]
    [InlineData("250")]
    public void IsValid_WhenColorHasInvalidFormat_ReturnFalse(string color)
    {
        var result = Color.IsValid(color);

        Assert.False(result);
    }
}
