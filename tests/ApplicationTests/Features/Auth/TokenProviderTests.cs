using System.Security.Claims;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ApplicationTests.Features.Auth;

public class TokenProviderTests
{
    private const string Secret = "super-secret-key-with-at-least-32-characters!";
    private const string Issuer = "clean-architecture";
    private const string Audience = "developers";

    [Fact]
    public void Create_IncludesRequiredClaims()
    {
        var user = User.Create("admin@mipyme.cu", "hash", "Administrador");
        var tokenProvider = CreateTokenProvider();

        var result = tokenProvider.Create(user);

        var token = new JsonWebTokenHandler().ReadJsonWebToken(result.Token);

        token.Subject.Should().Be(user.Id.ToString());
        token.Claims.Should().Contain(claim =>
            claim.Type == JwtRegisteredClaimNames.Email && claim.Value == user.Email);
        token.Claims.Should().Contain(claim =>
            claim.Type == ClaimTypes.Role && claim.Value == "Administrador");
        token.Claims.Should().Contain(claim =>
            claim.Type == JwtRegisteredClaimNames.Jti && !string.IsNullOrWhiteSpace(claim.Value));
        token.Claims.Should().Contain(claim =>
            claim.Type == JwtRegisteredClaimNames.Iat && !string.IsNullOrWhiteSpace(claim.Value));
    }

    [Fact]
    public void Create_ReturnsExpirationFromConfiguration()
    {
        var user = User.Create("admin@mipyme.cu", "hash", "Administrador");
        var tokenProvider = CreateTokenProvider();

        var before = DateTime.UtcNow;
        var result = tokenProvider.Create(user);
        var after = DateTime.UtcNow;

        result.ExpiresAt.Should().BeAfter(before.AddMinutes(59));
        result.ExpiresAt.Should().BeBefore(after.AddMinutes(61));
    }

    [Fact]
    public void Create_GeneratesUniqueJti()
    {
        var user = User.Create("admin@mipyme.cu", "hash", "Administrador");
        var tokenProvider = CreateTokenProvider();
        var handler = new JsonWebTokenHandler();

        var first = handler.ReadJsonWebToken(tokenProvider.Create(user).Token);
        var second = handler.ReadJsonWebToken(tokenProvider.Create(user).Token);

        first.Id.Should().NotBeNullOrWhiteSpace();
        first.Id.Should().NotBe(second.Id);
    }

    private static TokenProvider CreateTokenProvider()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = Secret,
                ["Jwt:Issuer"] = Issuer,
                ["Jwt:Audience"] = Audience,
                ["Jwt:ExpirationInMinutes"] = "60"
            })
            .Build();

        return new TokenProvider(configuration);
    }
}
