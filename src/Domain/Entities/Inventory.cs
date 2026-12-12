using SharedKernel;

namespace Domain.Entities;

public class Inventory : Entity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ProductId { get; private set; }
    public int Available { get; private set; }
    public int Reserved { get; private set; }
    public int Minimum { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Inventory() { }

    public static Inventory Create(Guid productId, int initialAvailable, int minimum = 0)
    {
        if (initialAvailable < 0)
        {
            throw new InvalidOperationException("El stock disponible inicial no puede ser negativo");
        }

        if (minimum < 0)
        {
            throw new InvalidOperationException("El stock mínimo no puede ser negativo");
        }

        return new Inventory
        {
            ProductId = productId,
            Available = initialAvailable,
            Reserved = 0,
            Minimum = minimum,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void RegisterEntry(int quantity, string reason, Guid userId)
    {
        if (quantity <= 0)
        {
            throw new InvalidOperationException("La cantidad debe ser mayor a cero para una entrada");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new InvalidOperationException("El motivo es obligatorio");
        }

        Available += quantity;
    }

    public void RegisterExit(int quantity, string reason, Guid userId)
    {
        if (quantity <= 0)
        {
            throw new InvalidOperationException("La cantidad debe ser mayor a cero para una salida");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new InvalidOperationException("El motivo es obligatorio");
        }

        if (Available - quantity < 0)
        {
            throw new InvalidOperationException($"Stock insuficiente. Disponible: {Available}, Solicitado: {quantity}");
        }

        Available -= quantity;
    }

    public void RegisterAdjustment(int quantity, string reason, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new InvalidOperationException("El motivo es obligatorio");
        }

        var newAvailable = Available + quantity;
        if (newAvailable < 0)
        {
            throw new InvalidOperationException($"El ajuste resultaría en stock negativo. Disponible: {Available}, Ajuste: {quantity}");
        }

        Available = newAvailable;
    }

    public void Reserve(int quantity)
    {
        if (quantity <= 0)
        {
            throw new InvalidOperationException("La cantidad a reservar debe ser mayor a cero");
        }

        if (Available - quantity < 0)
        {
            throw new InvalidOperationException($"Stock insuficiente para reservar. Disponible: {Available}, Solicitado: {quantity}");
        }

        Available -= quantity;
        Reserved += quantity;
    }

    public void ReleaseReservation(int quantity)
    {
        if (quantity <= 0)
        {
            throw new InvalidOperationException("La cantidad a liberar debe ser mayor a cero");
        }

        if (Reserved - quantity < 0)
        {
            throw new InvalidOperationException($"No hay suficientes unidades reservadas para liberar. Reservado: {Reserved}, Solicitado: {quantity}");
        }

        Reserved -= quantity;
        Available += quantity;
    }

    public bool IsBelowMinimum => Available <= Minimum;
}