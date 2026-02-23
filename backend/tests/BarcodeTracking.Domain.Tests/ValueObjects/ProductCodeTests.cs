using BarcodeTracking.Domain.ValueObjects;
using FluentAssertions;

namespace BarcodeTracking.Domain.Tests.ValueObjects;

public class ProductCodeTests
{
    [Theory]
    [InlineData("A1B2-C3D4-E5F6-G7H8")]
    [InlineData("0000-0000-0000-0000")]
    [InlineData("AAAA-BBBB-CCCC-DDDD")]
    public void Create_ValidCode_ReturnsProductCode(string input)
    {
        var result = ProductCode.Create(input);
        result.Value.Should().Be(input.ToUpperInvariant());
    }

    [Fact]
    public void Create_LowercaseInput_NormalizesToUppercase()
    {
        var result = ProductCode.Create("a1b2-c3d4-e5f6-g7h8");
        result.Value.Should().Be("A1B2-C3D4-E5F6-G7H8");
    }

    [Theory]
    [InlineData("A1B2C3D4E5F6G7H8")]       // missing dashes
    [InlineData("A1B2-C3D4-E5F6-G7H")]     // too short
    [InlineData("A1B2-C3D4-E5F6-G7H88")]   // too long
    [InlineData("A1B2-C3D4-E5F6-G7H!")]    // special char
    [InlineData("")]                         // empty
    public void Create_InvalidCode_ThrowsArgumentException(string input)
    {
        var act = () => ProductCode.Create(input);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ToRawCode_ReturnsCodeWithoutDashes()
    {
        var code = ProductCode.Create("A1B2-C3D4-E5F6-G7H8");
        code.ToRawCode().Should().Be("A1B2C3D4E5F6G7H8");
    }

    [Fact]
    public void Equality_SameValue_AreEqual()
    {
        var a = ProductCode.Create("A1B2-C3D4-E5F6-G7H8");
        var b = ProductCode.Create("A1B2-C3D4-E5F6-G7H8");
        a.Should().Be(b);
    }

    [Fact]
    public void Equality_DifferentValue_AreNotEqual()
    {
        var a = ProductCode.Create("A1B2-C3D4-E5F6-G7H8");
        var b = ProductCode.Create("0000-0000-0000-0000");
        a.Should().NotBe(b);
    }
}
