using Payment.Domain.Products;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Bundles;

public sealed class Bundle : AggregateRoot
{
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

        EnsurePriceBelowSum(Price, products);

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

        EnsurePriceBelowSum(price, products);

        Name = name;
        Price = price;
        _productIds.Clear();
        _productIds.AddRange(products.Select(product => product.ProductId));
    }

    private static void EnsurePriceBelowSum(Price price, IReadOnlyList<BundleProduct> products)
    {
        var fullPrice = products.Sum(product => product.Price.Value);
        if (price.Value <= 0 || price.Value >= fullPrice)
        {
            throw new DomainException("A bundle price must be above zero and below the sum of its product prices.");
        }
    }
}
