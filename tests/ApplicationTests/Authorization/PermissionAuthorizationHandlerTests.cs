using System.Security.Claims;
using FluentAssertions;
using Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace ApplicationTests.Authorization;

public class PermissionAuthorizationHandlerTests
{
    private readonly Mock<IServiceScopeFactory> _serviceScopeFactoryMock;
    private readonly Mock<IServiceScope> _serviceScopeMock;
    private readonly Mock<IServiceProvider> _serviceProviderMock;
    private readonly Mock<IPermissionProvider> _permissionProviderMock;

    public PermissionAuthorizationHandlerTests()
    {
        _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
        _serviceScopeMock = new Mock<IServiceScope>();
        _serviceProviderMock = new Mock<IServiceProvider>();
        _permissionProviderMock = new Mock<IPermissionProvider>();

        _serviceScopeMock.Setup(serviceScope => serviceScope.ServiceProvider).Returns(_serviceProviderMock.Object);
        _serviceScopeFactoryMock.Setup(scopeFactory => scopeFactory.CreateScope()).Returns(_serviceScopeMock.Object);
        
        // Setup the service provider to return the permission provider when requested
        _serviceProviderMock
            .Setup(serviceProvider => serviceProvider.GetService(typeof(IPermissionProvider)))
            .Returns(_permissionProviderMock.Object);
    }

    [Fact]
    public async Task HandleRequirementAsync_UserNotAuthenticated_ShouldFail()
    {
        // Arrange
        var handler = new PermissionAuthorizationHandler(_serviceScopeFactoryMock.Object);
        var requirement = new PermissionRequirement(Permissions.ProductsRead);
        var context = CreateAuthorizationHandlerContext(
            requirement,
            claims: [],
            isAuthenticated: false);

        // Act
        await handler.HandleAsync(context);

        // Assert
        context.HasSucceeded.Should().BeFalse();
        context.HasFailed.Should().BeTrue();
    }

    [Fact]
    public async Task HandleRequirementAsync_AuthenticatedUserWithoutPermission_ShouldFail()
    {
        // Arrange
        var handler = new PermissionAuthorizationHandler(_serviceScopeFactoryMock.Object);
        var requirement = new PermissionRequirement(Permissions.ProductsRead);
        var userId = Guid.NewGuid();
        var context = CreateAuthorizationHandlerContext(
            requirement,
            claims: [new Claim(ClaimTypes.NameIdentifier, userId.ToString())],
            isAuthenticated: true);

        _permissionProviderMock
            .Setup(permissionProvider => permissionProvider.GetForUserIdAsync(userId))
            .ReturnsAsync(new List<string> { Permissions.ProductsWrite }); // tiene write pero no read

        // Act
        await handler.HandleAsync(context);

        // Assert
        context.HasSucceeded.Should().BeFalse();
        context.HasFailed.Should().BeTrue();
    }

    [Fact]
    public async Task HandleRequirementAsync_AuthenticatedUserWithPermission_ShouldSucceed()
    {
        // Arrange
        var handler = new PermissionAuthorizationHandler(_serviceScopeFactoryMock.Object);
        var requirement = new PermissionRequirement(Permissions.ProductsRead);
        var userId = Guid.NewGuid();
        var context = CreateAuthorizationHandlerContext(
            requirement,
            claims: [new Claim(ClaimTypes.NameIdentifier, userId.ToString())],
            isAuthenticated: true);

        _permissionProviderMock
            .Setup(permissionProvider => permissionProvider.GetForUserIdAsync(userId))
            .ReturnsAsync(new List<string> { Permissions.ProductsRead, Permissions.ProductsWrite });

        // Act
        await handler.HandleAsync(context);

        // Assert
        context.HasSucceeded.Should().BeTrue();
        context.HasFailed.Should().BeFalse();
    }

    [Fact]
    public async Task HandleRequirementAsync_InvalidUserId_ShouldFail()
    {
        // Arrange
        var handler = new PermissionAuthorizationHandler(_serviceScopeFactoryMock.Object);
        var requirement = new PermissionRequirement(Permissions.ProductsRead);
        var context = CreateAuthorizationHandlerContext(
            requirement,
            claims: [new Claim(ClaimTypes.NameIdentifier, "not-a-guid")],
            isAuthenticated: true);

        // Act
        await handler.HandleAsync(context);

        // Assert
        context.HasSucceeded.Should().BeFalse();
        context.HasFailed.Should().BeTrue();
    }

    private static AuthorizationHandlerContext CreateAuthorizationHandlerContext(
        IAuthorizationRequirement requirement,
        IEnumerable<Claim> claims,
        bool isAuthenticated)
    {
        var identity = new ClaimsIdentity(claims, isAuthenticated ? "Test" : "");
        var principal = new ClaimsPrincipal(identity);
        return new AuthorizationHandlerContext([requirement], principal, null);
    }
}