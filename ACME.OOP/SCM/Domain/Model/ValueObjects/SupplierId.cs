namespace ACME.OOP.SCM.Domain.Model.ValueObjects;

/// <summary>
/// Represents a unique identifier for a supplier in the Supply Chain Management (SCM) bounded context.
/// </summary>
public record SupplierId
{
    public string Identifier { get; init; }

    public SupplierId(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier))
            throw new ArgumentException("Supplier ID cannot be empty.", nameof(identifier));
        Identifier = identifier;
    }
}