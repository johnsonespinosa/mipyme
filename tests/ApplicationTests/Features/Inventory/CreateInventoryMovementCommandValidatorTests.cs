using Application.Features.Inventory.Commands;
using Application.Features.Inventory.Validators;
using FluentAssertions;

namespace ApplicationTests.Features.Inventory;

public class CreateInventoryMovementCommandValidatorTests
{
    private readonly CreateInventoryMovementCommandValidator _validator = new();

    [Theory]
    [InlineData("Entry")]
    [InlineData("entry")]
    [InlineData(" ENTRY ")]
    public void Validate_TypeName_IsValid(string type)
    {
        var command = new CreateInventoryMovementCommand(Guid.NewGuid(), type, 1, "Test");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("1")]
    [InlineData("2")]
    [InlineData("3")]
    [InlineData("Entry,Exit")]
    [InlineData("Invalid")]
    public void Validate_TypeNumericOrInvalid_IsInvalid(string type)
    {
        var command = new CreateInventoryMovementCommand(Guid.NewGuid(), type, 1, "Test");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(error =>
            error.ErrorMessage == "Tipo inválido. Use Entry, Exit o Adjustment.");
    }
}
