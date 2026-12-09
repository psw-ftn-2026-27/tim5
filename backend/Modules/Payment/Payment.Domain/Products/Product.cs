using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Products;

public sealed class Product : AggregateRoot
{
    public Guid EntityId { get; private set; }
    public string Name { get; private set; } = null!;
    public Guid OwnerId { get; private set; }
    public Price Price { get; private set; } = null!;
    public bool IsArchived { get; private set; }

    private Product() { }

    public Product(Guid entityId, string name, Guid ownerId, Price price) : base(Guid.NewGuid())
    {
        EntityId = entityId;
        Name = name;
        OwnerId = ownerId;
        Price = price;
    }

    public void UpdateListing(string name, Price price)
    {
        Name = name;
        Price = price;
    }

    public void Archive()
    {
        IsArchived = true;
    }

    public void EnsureOwnedBy(Guid userId)
    {
        if (OwnerId != userId)
        {
            throw new DomainException("The product is not owned by this user.");
        }
    }
}
