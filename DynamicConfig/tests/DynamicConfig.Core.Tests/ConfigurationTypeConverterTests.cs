using DynamicConfig.Core.Models;

namespace DynamicConfig.Core.Tests;

public class ConfigurationTypeConverterTests
{
    [Fact]
    public void Convert_String_ReturnsValue()
    {
        var item = CreateItem("string", "soty.io");
        var result = Core.Conversion.ConfigurationTypeConverter.Convert<string>(item);
        Assert.Equal("soty.io", result);
    }

    [Fact]
    public void Convert_Int_ReturnsValue()
    {
        var item = CreateItem("int", "50");
        var result = Core.Conversion.ConfigurationTypeConverter.Convert<int>(item);
        Assert.Equal(50, result);
    }

    [Fact]
    public void Convert_Double_ReturnsValue()
    {
        var item = CreateItem("double", "149.90");
        var result = Core.Conversion.ConfigurationTypeConverter.Convert<double>(item);
        Assert.Equal(149.90, result);
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("0", false)]
    [InlineData("true", true)]
    public void Convert_Bool_ReturnsValue(string value, bool expected)
    {
        var item = CreateItem("bool", value);
        var result = Core.Conversion.ConfigurationTypeConverter.Convert<bool>(item);
        Assert.Equal(expected, result);
    }

    private static ConfigurationItem CreateItem(string type, string value) =>
        new()
        {
            Id = 1,
            Name = "TestKey",
            Type = type,
            Value = value,
            IsActive = true,
            ApplicationName = "SERVICE-A",
            UpdatedAt = DateTime.UtcNow
        };
}
