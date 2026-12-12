using FluentAssertions;
using Infrastructure.Authentication;

namespace ApplicationTests.Features.Auth;

public class PasswordHasherTests
{
    private readonly PasswordHasher _passwordHasher = new();

    [Fact]
    public void HashPassword_ThenVerifyCorrectPassword_ReturnsTrue()
    {
        var hash = _passwordHasher.HashPassword("Admin123!");

        hash.Should().Contain("-");
        _passwordHasher.VerifyPassword("Admin123!", hash).Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_WithWrongPassword_ReturnsFalse()
    {
        var hash = _passwordHasher.HashPassword("Admin123!");

        _passwordHasher.VerifyPassword("Wrong123!", hash).Should().BeFalse();
    }
}
