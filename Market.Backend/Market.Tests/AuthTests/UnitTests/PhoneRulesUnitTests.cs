using Market.Application.Common;
using Market.Application.Modules.Auth.Commands.UpdateMe;

namespace Market.Tests.AuthTests.UnitTests;

/// <summary>
/// The optional phone rule shared by registration and the profile (see <see cref="PhoneRules"/>).
/// </summary>
public class PhoneRulesUnitTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("+387 61 123 456")]
    [InlineData("061/123-456")]
    [InlineData("(033) 123 456")]
    [InlineData("+38761123456")]
    public void BeValidPhone_EmptyOrWellFormed_ReturnsTrue(string? phone)
    {
        Assert.True(PhoneRules.BeValidPhone(phone));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("061-ABC-456")]
    [InlineData("12345")]               // fewer than 6 digits
    [InlineData("+387 61 123 456 789 01")] // more than 15 digits
    [InlineData("38761+123456")]        // "+" is allowed only at the start
    [InlineData("061.123.456")]         // dots are not allowed separators
    public void BeValidPhone_Malformed_ReturnsFalse(string phone)
    {
        Assert.False(PhoneRules.BeValidPhone(phone));
    }

    [Fact]
    public void UpdateMeValidator_InvalidPhone_ReportsErrorOnPhone()
    {
        // Arrange
        var validator = new UpdateMeCommandValidator();
        var command = new UpdateMeCommand { Firstname = "Amar", Lastname = "Buza", Phone = "12ab" };

        // Act
        var result = validator.Validate(command);

        // Assert
        var error = Assert.Single(result.Errors);
        Assert.Equal(nameof(UpdateMeCommand.Phone), error.PropertyName);
    }
}
