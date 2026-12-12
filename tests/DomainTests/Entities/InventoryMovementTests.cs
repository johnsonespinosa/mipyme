using Domain.Entities;
using Domain.Enums;
using FluentAssertions;

namespace DomainTests.Entities;

public class InventoryMovementTests
{
    private readonly Guid _inventoryId = Guid.NewGuid();
    private readonly Guid _productId = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();

    [Fact]
    public void Create_ValidEntry_ShouldSucceed()
    {
        var movement = InventoryMovement.Create(
            _inventoryId,
            _productId,
            InventoryMovementType.Entry,
            50,
            "Compra inicial",
            _userId);

        movement.Should().NotBeNull();
        movement.InventoryId.Should().Be(_inventoryId);
        movement.ProductId.Should().Be(_productId);
        movement.Type.Should().Be(InventoryMovementType.Entry);
        movement.Quantity.Should().Be(50);
        movement.Reason.Should().Be("Compra inicial");
        movement.UserId.Should().Be(_userId);
        movement.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_ValidExit_ShouldSucceed()
    {
        var movement = InventoryMovement.Create(
            _inventoryId,
            _productId,
            InventoryMovementType.Exit,
            25,
            "Venta a cliente",
            _userId);

        movement.Type.Should().Be(InventoryMovementType.Exit);
        movement.Quantity.Should().Be(25);
    }

    [Fact]
    public void Create_ValidAdjustment_ShouldSucceed()
    {
        var movement = InventoryMovement.Create(
            _inventoryId,
            _productId,
            InventoryMovementType.Adjustment,
            -5,
            "Merma detectada",
            _userId);

        movement.Type.Should().Be(InventoryMovementType.Adjustment);
        movement.Quantity.Should().Be(-5);
    }

    [Fact]
    public void Create_ZeroQuantity_ShouldThrow()
    {
        Action act = () => InventoryMovement.Create(
            _inventoryId,
            _productId,
            InventoryMovementType.Entry,
            0,
            "Test",
            _userId);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*cantidad no puede ser cero*");
    }

    [Fact]
    public void Create_ExitWithNegativeQuantity_ShouldThrow()
    {
        Action act = () => InventoryMovement.Create(
            _inventoryId,
            _productId,
            InventoryMovementType.Exit,
            -10,
            "Test",
            _userId);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*salida debe ser positiva*");
    }

    [Fact]
    public void Create_EntryWithNegativeQuantity_ShouldThrow()
    {
        Action act = () => InventoryMovement.Create(
            _inventoryId,
            _productId,
            InventoryMovementType.Entry,
            -10,
            "Test",
            _userId);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*entrada debe ser positiva*");
    }

    [Fact]
    public void Create_EmptyReason_ShouldThrow()
    {
        Action act = () => InventoryMovement.Create(
            _inventoryId,
            _productId,
            InventoryMovementType.Entry,
            10,
            "",
            _userId);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*motivo es obligatorio*");
    }

    [Fact]
    public void Create_WhitespaceReason_ShouldThrow()
    {
        Action act = () => InventoryMovement.Create(
            _inventoryId,
            _productId,
            InventoryMovementType.Entry,
            10,
            "   ",
            _userId);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*motivo es obligatorio*");
    }

    [Fact]
    public void Create_TrimsReason()
    {
        var movement = InventoryMovement.Create(
            _inventoryId,
            _productId,
            InventoryMovementType.Entry,
            10,
            "  Compra a proveedor  ",
            _userId);

        movement.Reason.Should().Be("Compra a proveedor");
    }
}