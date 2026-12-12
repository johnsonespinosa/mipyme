using Application.Features.Inventory.Commands;
using Domain.Enums;
using FluentValidation;

namespace Application.Features.Inventory.Validators;

internal sealed class CreateInventoryMovementCommandValidator : AbstractValidator<CreateInventoryMovementCommand>
{
    public CreateInventoryMovementCommandValidator()
    {
        RuleFor(command => command.ProductId)
            .NotEmpty();

        RuleFor(command => command.Type)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(BeValidMovementType)
            .WithMessage("Tipo inválido. Use Entry, Exit o Adjustment.");

        RuleFor(command => command.Reason)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(command => command.Quantity)
            .GreaterThan(0)
            .When(command => IsType(command.Type, InventoryMovementType.Entry) ||
                             IsType(command.Type, InventoryMovementType.Exit))
            .WithMessage("Entry y Exit requieren cantidad mayor a cero.");

        RuleFor(command => command.Quantity)
            .NotEqual(0)
            .When(command => IsType(command.Type, InventoryMovementType.Adjustment))
            .WithMessage("Adjustment requiere cantidad distinta de cero.");
    }

    private static bool BeValidMovementType(string type) =>
        Enum.TryParse<InventoryMovementType>(type, ignoreCase: true, out var parsed) &&
        Enum.IsDefined(parsed);

    private static bool IsType(string type, InventoryMovementType expected) =>
        string.Equals(type, expected.ToString(), StringComparison.OrdinalIgnoreCase);
}
