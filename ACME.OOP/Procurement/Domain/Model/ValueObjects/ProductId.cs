namespace ACME.OOP.Procurement.Domain.Model.ValueObjects;

/// <summary>
/// Represents a unique identifier for a product in the Procurement bounded context, using a Guid.
/// </summary>
public record ProductId
{
    public Guid Id { get; init; }

    public ProductId(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Product ID cannot be an empty GUID.", nameof(id));
        Id = id;
    }

    public static ProductId New() => new(Guid.NewGuid());
}