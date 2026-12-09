using Payment.Domain.Products;
using Shared.Domain;

namespace Payment.Domain.ShoppingCarts;

public sealed class OrderItem : Entity
{
    public Guid EntityId { get; private set; }
    public string Name { get; private set; } = null!;
    public Price Price { get; private set; } = null!;
    private readonly List<Guid> _bundleProductIds = [];
    public IReadOnlyList<Guid> BundleProductIds => _bundleProductIds;

    private OrderItem() { }

    public OrderItem(Guid entityId, string name, Price price, IReadOnlyList<Guid> bundleProductIds) : base(Guid.NewGuid())
    {
        EntityId = entityId;
        Name = name;
        Price = price;
        _bundleProductIds.AddRange(bundleProductIds);
    }

    internal void ChangePrice(Price price)
    {
        Price = price;
    }
}
