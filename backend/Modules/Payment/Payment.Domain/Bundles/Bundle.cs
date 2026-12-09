using Payment.Domain.Products;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Bundles;

public sealed class Bundle : AggregateRoot
{
    private const string PriceNotBelowSumMessage = "A bundle price must be above zero and below the sum of its product prices.";

    public Guid OwnerId { get; private set; }
    public string Name { get; private set; } = null!;
    public Price Price { get; private set; } = null!;
    public BundleStatus Status { get; private set; }
    private readonly List<Guid> _productIds = [];
    public IReadOnlyList<Guid> ProductIds => _productIds;

    private Bundle() { }

    public Bundle(Guid ownerId, string name, Price price, IReadOnlyList<BundleProduct> products)
        : base(Guid.NewGuid())
    {
        OwnerId = ownerId;
        SetContents(name, price, products);
        Status = BundleStatus.Draft;
    }

    public void Change(Guid requesterId, string name, Price price, IReadOnlyList<BundleProduct> products)
    {
        EnsureOwnedBy(requesterId);
        EnsureDraft("Only a draft bundle can be changed.");

        SetContents(name, price, products);
    }

    public void Delete(Guid requesterId)
    {
        EnsureOwnedBy(requesterId);
        EnsureDraft("Only a draft bundle can be deleted.");
    }

    public void Publish(Guid requesterId, IReadOnlyList<BundleProduct> products)
    {
        EnsureOwnedBy(requesterId);
        EnsureDraft("Only a draft bundle can be published.");

        if (products.Count < 2)
        {
            throw new DomainException("A bundle needs at least two products to be published.");
        }

        if (products.Any(product => product.IsArchived))
        {
            throw new DomainException("A bundle with an archived product cannot be published.");
        }

        EnsurePriceBelowSum(Price, products, PriceNotBelowSumMessage);

        Status = BundleStatus.Published;
    }

    public void Archive(Guid requesterId)
    {
        EnsureOwnedBy(requesterId);

        if (Status != BundleStatus.Published)
        {
            throw new DomainException("Only a published bundle can be archived.");
        }

        Status = BundleStatus.Archived;
    }

    public void ArchiveBecauseProductArchived(Guid productId)
    {
        if (Status == BundleStatus.Published && _productIds.Contains(productId))
        {
            Status = BundleStatus.Archived;
        }
    }

    public BuyerBundlePrice PriceFor(IReadOnlyList<BundleProduct> products, IReadOnlyCollection<Guid> ownedProductIds)
    {
        var ownedDeduction = products
            .Where(product => _productIds.Contains(product.ProductId) && ownedProductIds.Contains(product.ProductId))
            .Sum(product => product.Price.Value);

        return new BuyerBundlePrice(Price.Value, ownedDeduction);
    }

    public void EnsureCanBeBought(IReadOnlyList<BundleProduct> products, IReadOnlyCollection<Guid> ownedProductIds)
    {
        if (_productIds.All(ownedProductIds.Contains))
        {
            throw new DomainException("You already own every product in this bundle.");
        }

        EnsurePriceBelowSum(Price, products, "The bundle is no longer cheaper than its products bought separately.");
    }

    public IReadOnlyList<Guid> ProductsToUnlock(IReadOnlyCollection<Guid> ownedProductIds)
    {
        return _productIds.Where(productId => !ownedProductIds.Contains(productId)).ToList();
    }

    private void EnsureOwnedBy(Guid requesterId)
    {
        if (OwnerId != requesterId)
        {
            throw new DomainException("The bundle is not owned by this user.");
        }
    }

    private void EnsureDraft(string message)
    {
        if (Status != BundleStatus.Draft)
        {
            throw new DomainException(message);
        }
    }

    private void SetContents(string name, Price price, IReadOnlyList<BundleProduct> products)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A bundle must have a name.");
        }

        if (products.Any(product => product.OwnerId != OwnerId))
        {
            throw new DomainException("A bundle can contain only your own products.");
        }

        if (products.Any(product => product.IsBundle))
        {
            throw new DomainException("A bundle cannot contain another bundle.");
        }

        if (products.Select(product => product.ProductId).Distinct().Count() != products.Count)
        {
            throw new DomainException("A product can appear in a bundle only once.");
        }

        EnsurePriceBelowSum(price, products, PriceNotBelowSumMessage);

        Name = name;
        Price = price;
        _productIds.Clear();
        _productIds.AddRange(products.Select(product => product.ProductId));
    }

    private static void EnsurePriceBelowSum(Price price, IReadOnlyList<BundleProduct> products, string message)
    {
        var fullPrice = products.Sum(product => product.Price.Value);
        if (price.Value <= 0 || price.Value >= fullPrice)
        {
            throw new DomainException(message);
        }
    }
}
