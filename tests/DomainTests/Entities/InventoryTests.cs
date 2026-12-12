using Domain.Entities;
using FluentAssertions;

namespace DomainTests.Entities;

public class InventoryTests
{
    private readonly Guid _productId = Guid.NewGuid();

    [Fact]
    public void Create_ValidData_ShouldSucceed()
    {
        var inventory = Inventory.Create(_productId, 100, 10);

        inventory.Should().NotBeNull();
        inventory.ProductId.Should().Be(_productId);
        inventory.Available.Should().Be(100);
        inventory.Reserved.Should().Be(0);
        inventory.Minimum.Should().Be(10);
        inventory.IsBelowMinimum.Should().BeFalse();
    }

    [Fact]
    public void Create_ZeroAvailable_ShouldSucceed()
    {
        var inventory = Inventory.Create(_productId, 0, 5);

        inventory.Available.Should().Be(0);
        inventory.IsBelowMinimum.Should().BeTrue();
    }

    [Fact]
    public void Create_NegativeAvailable_ShouldThrow()
    {
        Action act = () => Inventory.Create(_productId, -1, 0);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*stock disponible inicial no puede ser negativo*");
    }

    [Fact]
    public void Create_NegativeMinimum_ShouldThrow()
    {
        Action act = () => Inventory.Create(_productId, 10, -5);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*stock mínimo no puede ser negativo*");
    }

    [Fact]
    public void RegisterEntry_ValidQuantity_ShouldIncreaseAvailable()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        inventory.RegisterEntry(25, "Compra a proveedor", Guid.NewGuid());

        inventory.Available.Should().Be(75);
    }

    [Fact]
    public void RegisterEntry_ZeroQuantity_ShouldThrow()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        var act = () => inventory.RegisterEntry(0, "Compra", Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*cantidad debe ser mayor a cero*");
    }

    [Fact]
    public void RegisterEntry_NegativeQuantity_ShouldThrow()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        var act = () => inventory.RegisterEntry(-5, "Compra", Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*cantidad debe ser mayor a cero*");
    }

    [Fact]
    public void RegisterEntry_EmptyReason_ShouldThrow()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        var act = () => inventory.RegisterEntry(10, "", Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*motivo es obligatorio*");
    }

    [Fact]
    public void RegisterExit_ValidQuantity_ShouldDecreaseAvailable()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        inventory.RegisterExit(20, "Venta a cliente", Guid.NewGuid());

        inventory.Available.Should().Be(30);
    }

    [Fact]
    public void RegisterExit_InsufficientStock_ShouldThrowInvalidOperationException()
    {
        var inventory = Inventory.Create(_productId, 10, 5);

        var act = () => inventory.RegisterExit(15, "Venta", Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Stock insuficiente*")
            .WithMessage("*Disponible: 10*")
            .WithMessage("*Solicitado: 15*");
    }

    [Fact]
    public void RegisterExit_ZeroQuantity_ShouldThrow()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        var act = () => inventory.RegisterExit(0, "Venta", Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*cantidad debe ser mayor a cero*");
    }

    [Fact]
    public void RegisterExit_EmptyReason_ShouldThrow()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        var act = () => inventory.RegisterExit(5, "", Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*motivo es obligatorio*");
    }

    [Fact]
    public void RegisterAdjustment_Positive_ShouldIncreaseAvailable()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        inventory.RegisterAdjustment(15, "Ajuste por inventario físico", Guid.NewGuid());

        inventory.Available.Should().Be(65);
    }

    [Fact]
    public void RegisterAdjustment_Negative_ShouldDecreaseAvailable()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        inventory.RegisterAdjustment(-10, "Merma detectada", Guid.NewGuid());

        inventory.Available.Should().Be(40);
    }

    [Fact]
    public void RegisterAdjustment_ResultingInNegative_ShouldThrow()
    {
        var inventory = Inventory.Create(_productId, 5, 0);

        var act = () => inventory.RegisterAdjustment(-10, "Ajuste incorrecto", Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*resultaría en stock negativo*");
    }

    [Fact]
    public void RegisterAdjustment_EmptyReason_ShouldThrow()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        var act = () => inventory.RegisterAdjustment(5, "", Guid.NewGuid());

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*motivo es obligatorio*");
    }

    [Fact]
    public void Reserve_ValidQuantity_ShouldMoveFromAvailableToReserved()
    {
        var inventory = Inventory.Create(_productId, 50, 10);

        inventory.Reserve(15);

        inventory.Available.Should().Be(35);
        inventory.Reserved.Should().Be(15);
    }

    [Fact]
    public void Reserve_InsufficientStock_ShouldThrow()
    {
        var inventory = Inventory.Create(_productId, 10, 5);

        var act = () => inventory.Reserve(15);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Stock insuficiente para reservar*");
    }

    [Fact]
    public void ReleaseReservation_ValidQuantity_ShouldMoveFromReservedToAvailable()
    {
        var inventory = Inventory.Create(_productId, 50, 10);
        inventory.Reserve(15);

        inventory.ReleaseReservation(10);

        inventory.Available.Should().Be(45);
        inventory.Reserved.Should().Be(5);
    }

    [Fact]
    public void ReleaseReservation_MoreThanReserved_ShouldThrow()
    {
        var inventory = Inventory.Create(_productId, 50, 10);
        inventory.Reserve(10);

        var act = () => inventory.ReleaseReservation(15);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*No hay suficientes unidades reservadas*");
    }

    [Fact]
    public void IsBelowMinimum_WhenAtMinimum_ShouldReturnTrue()
    {
        var inventory = Inventory.Create(_productId, 10, 10);

        inventory.IsBelowMinimum.Should().BeTrue();
    }

    [Fact]
    public void IsBelowMinimum_WhenAboveMinimum_ShouldReturnFalse()
    {
        var inventory = Inventory.Create(_productId, 15, 10);

        inventory.IsBelowMinimum.Should().BeFalse();
    }

    [Fact]
    public void IsBelowMinimum_WhenZeroMinimum_ShouldReturnFalse()
    {
        var inventory = Inventory.Create(_productId, 5, 0);

        inventory.IsBelowMinimum.Should().BeFalse();
    }
}