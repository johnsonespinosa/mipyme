using Application.Common.Authentication;
using Application.Common.Data;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ApplicationTests.Features.Auth;

public sealed class LoginWebApplicationFactory : WebApplicationFactory<Presentation.Api.Program>
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    public LoginWebApplicationFactory()
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__Database", "Host=localhost;Database=test;Username=test;Password=test");
        Environment.SetEnvironmentVariable("Jwt__Secret", "super-secret-key-with-at-least-32-characters!");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "clean-architecture");
        Environment.SetEnvironmentVariable("Jwt__Audience", "developers");
        Environment.SetEnvironmentVariable("Jwt__ExpirationInMinutes", "60");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<IApplicationDbContext>();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            services.AddScoped<IApplicationDbContext>(serviceProvider =>
                serviceProvider.GetRequiredService<ApplicationDbContext>());
        });
    }

    public async Task SeedUserAsync(string email, string password, string role = "Administrador")
    {
        using var scope = Services.CreateScope();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        context.Users.Add(User.Create(email, passwordHasher.HashPassword(password), role));
        await context.SaveChangesAsync();
    }
}
