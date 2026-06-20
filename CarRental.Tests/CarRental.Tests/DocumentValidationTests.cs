using CarRental.Api.Models;
using CarRental.Api.Services;
using FluentAssertions;
using Xunit;

namespace CarRental.Tests;

public class DocumentValidationTests
{
    private readonly DocumentValidationService _service = new();

    [Theory]
    [InlineData("London")]
    [InlineData("Manchester")]
    [InlineData("Birmingham")]
    [InlineData("Edinburgh")]
    [InlineData("Bristol")]
    public void Domestic_WithNationalId_Passes(string location)
    {
        var result = _service.Validate(location, DocumentType.NationalId);
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData("London")]
    [InlineData("Manchester")]
    [InlineData("Birmingham")]
    public void Domestic_WithPassport_Fails(string location)
    {
        var result = _service.Validate(location, DocumentType.Passport);
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("National ID");
    }

    [Theory]
    [InlineData("Paris")]
    [InlineData("New York")]
    [InlineData("Tokyo")]
    [InlineData("Dubai")]
    [InlineData("Sydney")]
    public void International_WithPassport_Passes(string location)
    {
        var result = _service.Validate(location, DocumentType.Passport);
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Theory]
    [InlineData("Paris")]
    [InlineData("New York")]
    [InlineData("Tokyo")]
    public void International_WithNationalId_Fails(string location)
    {
        var result = _service.Validate(location, DocumentType.NationalId);
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Passport");
    }

    [Fact]
    public void UnknownLocation_WithPassport_Passes()
    {
        var result = _service.Validate("UnknownCity", DocumentType.Passport);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void UnknownLocation_WithNationalId_Fails()
    {
        var result = _service.Validate("UnknownCity", DocumentType.NationalId);
        result.IsValid.Should().BeFalse();
    }
}
