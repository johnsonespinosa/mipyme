using Application.Common.Authentication;
using Application.Features.Auth.Errors;
using Application.Features.Auth.Login;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SharedKernel;

namespace ApplicationTests.Features.Auth;

public class LoginCommandHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<ITokenProvider> _tokenProvider = new();

    public LoginCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsTokenAndUpdatesLastLogin()
    {
        var user = User.Create("admin@mipyme.cu", "hash", "Administrador");
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasher.Setup(hasher => hasher.VerifyPassword("Admin123!", "hash")).Returns(true);
        _tokenProvider
            .Setup(provider => provider.Create(user))
            .Returns(new AccessTokenResult("access-token", DateTime.UtcNow.AddMinutes(60)));

        var handler = CreateHandler();

        var result = await handler.Handle(
            new LoginCommand("admin@mipyme.cu", "Admin123!"),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Token.Should().Be("access-token");
        user.LastLoginAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_UnknownEmail_ReturnsInvalidCredentials()
    {
        var handler = CreateHandler();

        var result = await handler.Handle(
            new LoginCommand("unknown@mipyme.cu", "Admin123!"),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidCredentials);
        result.Error.Type.Should().Be(ErrorType.Unauthorized);
        _tokenProvider.Verify(provider => provider.Create(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WrongPassword_ReturnsInvalidCredentials()
    {
        _context.Users.Add(User.Create("admin@mipyme.cu", "hash", "Administrador"));
        await _context.SaveChangesAsync();

        _passwordHasher.Setup(hasher => hasher.VerifyPassword(It.IsAny<string>(), "hash")).Returns(false);

        var handler = CreateHandler();

        var result = await handler.Handle(
            new LoginCommand("admin@mipyme.cu", "Wrong123!"),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidCredentials);
    }

    [Fact]
    public async Task Handle_InactiveUser_ReturnsInvalidCredentials()
    {
        var user = User.Create("admin@mipyme.cu", "hash", "Administrador");
        user.Deactivate();
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasher.Setup(hasher => hasher.VerifyPassword(It.IsAny<string>(), "hash")).Returns(true);

        var handler = CreateHandler();

        var result = await handler.Handle(
            new LoginCommand("admin@mipyme.cu", "Admin123!"),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidCredentials);
        user.LastLoginAt.Should().BeNull();
        _tokenProvider.Verify(provider => provider.Create(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_EmailWithUppercaseAndWhitespace_IsNormalized()
    {
        var user = User.Create("admin@mipyme.cu", "hash", "Administrador");
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasher.Setup(hasher => hasher.VerifyPassword(It.IsAny<string>(), "hash")).Returns(true);
        _tokenProvider
            .Setup(provider => provider.Create(It.IsAny<User>()))
            .Returns(new AccessTokenResult("access-token", DateTime.UtcNow.AddMinutes(60)));

        var handler = CreateHandler();

        var result = await handler.Handle(
            new LoginCommand("  Admin@Mipyme.CU  ", "Admin123!"),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Token.Should().Be("access-token");
    }

    private LoginCommandHandler CreateHandler() =>
        new(_context, _passwordHasher.Object, _tokenProvider.Object, NullLogger<LoginCommandHandler>.Instance);
}
