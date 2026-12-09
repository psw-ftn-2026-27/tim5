using Payment.Domain.Products;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.ShoppingCarts;

public sealed class ShoppingCart : AggregateRoot
{
    public Guid TouristId { get; private set; }
    private readonly List<OrderItem> _items = [];
    public IReadOnlyList<OrderItem> Items => _items;
    public int Total => _items.Sum(item => item.Price.Value);

    private ShoppingCart() { }

    public ShoppingCart(Guid touristId) : base(Guid.NewGuid())
    {
        TouristId = touristId;
    }

    public void AddItem(
        Guid entityId,
        string name,
        Price price,
        Guid ownerId,
        bool isPurchased,
        bool isUnavailable,
        IReadOnlyList<Guid> bundleProductIds)
    {
        if (_items.Any(item => item.EntityId == entityId))
        {
            throw new DomainException("The product is already in the cart.");
        }

        if (isUnavailable)
        {
            throw new DomainException("The product is no longer for sale.");
        }

        if (isPurchased)
        {
            throw new DomainException("The product has already been purchased.");
        }

        if (ownerId == TouristId)
        {
            throw new DomainException("A tourist cannot add their own product to the cart.");
        }

        if (_items.Any(item => bundleProductIds.Contains(item.EntityId)))
        {
            throw new DomainException("A product of this bundle is already in the cart. Remove it first.");
        }

        if (_items.Any(item => item.BundleProductIds.Contains(entityId)))
        {
            throw new DomainException("This product is part of a bundle that is already in the cart.");
        }

        if (_items.Any(item => item.BundleProductIds.Intersect(bundleProductIds).Any()))
        {
            throw new DomainException("This bundle shares a product with a bundle already in the cart.");
        }

        _items.Add(new OrderItem(entityId, name, price, bundleProductIds));
    }

    public IReadOnlyList<OrderItem> Checkout(
        IReadOnlyCollection<Guid> unavailableEntityIds,
        IReadOnlyDictionary<Guid, Price> currentPrices,
        int shownTotal)
    {
        if (_items.Count == 0)
        {
            throw new DomainException("An empty cart cannot be paid.");
        }

        var unavailableNames = _items
            .Where(item => unavailableEntityIds.Contains(item.EntityId))
            .Select(item => item.Name)
            .ToList();
        if (unavailableNames.Count > 0)
        {
            throw new DomainException(
                $"These products are no longer available: {string.Join(", ", unavailableNames)}. Remove them from the cart.");
        }

        // The tourist pays only the total they saw; any price change since then rejects the payment.
        var currentTotal = _items.Sum(item => currentPrices[item.EntityId].Value);
        if (currentTotal != shownTotal)
        {
            throw new DomainException("Prices in your cart have changed. Check the new total and try again.");
        }

        foreach (var item in _items)
        {
            item.ChangePrice(currentPrices[item.EntityId]);
        }

        var items = _items.ToList();
        _items.Clear();
        return items;
    }

    public void ChangeItemPrice(Guid entityId, Price price)
    {
        var item = _items.FirstOrDefault(item => item.EntityId == entityId)
            ?? throw new NotFoundException($"Tour {entityId} is not in the cart.");

        item.ChangePrice(price);
    }

    public void RemoveItem(Guid entityId)
    {
        var item = _items.FirstOrDefault(item => item.EntityId == entityId)
            ?? throw new NotFoundException($"Product {entityId} is not in the cart.");

        _items.Remove(item);
    }
}
