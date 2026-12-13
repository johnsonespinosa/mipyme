using Application.Common.Authentication;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Authentication;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Security.Cryptography;

namespace ApplicationTests.Infrastructure.Data;

public class DataSeederTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasher = new();

    public DataSeederTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var publisher = new Mock<MediatR.IPublisher>().Object;
        _context = new ApplicationDbContext(options, publisher);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task Seed_ExistingAdminWithValidHash_DoesNotRehash()
    {
        // Arrange — admin con hash PBKDF2 válido (formato hash-salt)
        var validHash = "A1B2C3D4E5F678901234567890ABCDEF1234567890ABCDEF1234567890ABCDEF-1234567890ABCDEF";
        var admin = User.Create("admin@mipyme.cu", validHash, "Administrador");
        _context.Users.Add(admin);
        await _context.SaveChangesAsync();

        var logger = NullLogger<DataSeeder>.Instance;
        var seeder = new DataSeeder(_context, _passwordHasher.Object, logger);

        // Act
        await seeder.SeedAsync();

        // Assert — hash no cambió, VerifyPassword no llamado
        var persisted = await _context.Users.FirstAsync(u => u.Email == "admin@mipyme.cu");
        persisted.PasswordHash.Should().Be(validHash);
        _passwordHasher.Verify(h => h.HashPassword(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Seed_ExistingAdminWithLegacyHash_MigratesToPbkdf2()
    {
        // Arrange — admin con hash SHA-256 legacy (64 chars, sin '-')
        var legacyHash = new string('A', 64);
        var admin = User.Create("admin@mipyme.cu", legacyHash, "Administrador");
        _context.Users.Add(admin);
        await _context.SaveChangesAsync();

        // PasswordHasher real para verificar que el nuevo hash funciona
        var realHasher = new PasswordHasher();
        var newHash = realHasher.HashPassword("Admin123!");

        _passwordHasher.Setup(h => h.HashPassword("Admin123!")).Returns(newHash);

        var logger = NullLogger<DataSeeder>.Instance;
        var seeder = new DataSeeder(_context, _passwordHasher.Object, logger);

        // Act
        await seeder.SeedAsync();

        // Assert — hash migrado a formato PBKDF2 (contiene '-'), VerifyPassword funciona
        var persisted = await _context.Users.FirstAsync(u => u.Email == "admin@mipyme.cu");
        persisted.PasswordHash.Should().Contain("-");
        persisted.PasswordHash.Should().NotBe(legacyHash);
        
        // Verificar que el nuevo hash valida correctamente la contraseña
        var parts = persisted.PasswordHash.Split('-');
        var hash = Convert.FromHexString(parts[0]);
        var salt = Convert.FromHexString(parts[1]);
        
        var inputHash = Rfc2898DeriveBytes.Pbkdf2(
            "Admin123!", salt, 500000, HashAlgorithmName.SHA512, 32);
        
        CryptographicOperations.FixedTimeEquals(hash, inputHash).Should().BeTrue();
    }
}