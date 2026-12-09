using FluentAssertions;
using Payment.Domain.Bundles;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Bundles;

public class BundleTests
{
    private static readonly Guid OwnerId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly Guid OtherOwnerId = Guid.Parse("00000000-0000-0000-0000-000000000002");

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_bundle_without_a_name_is_rejected(string name)
    {
        var create = () => new Bundle(OwnerId, name, new Price(250), OwnedProducts());

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_bundle_with_another_owners_product_is_rejected()
    {
        var foreignProduct = new BundleProduct(Guid.NewGuid(), OtherOwnerId, new Price(200), false, false);

        var create = () => new Bundle(OwnerId, "Fortresses", new Price(250), [OwnedProduct(100), foreignProduct]);

        create.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(300)]
    [InlineData(301)]
    public void A_bundle_priced_at_zero_or_at_least_the_sum_of_its_product_prices_is_rejected(int price)
    {
        var create = () => new Bundle(OwnerId, "Fortresses", new Price(price), OwnedProducts());

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_bundle_with_another_bundle_is_not_created()
    {
        var otherBundle = new BundleProduct(Guid.NewGuid(), OwnerId, new Price(200), false, true);

        var create = () => new Bundle(OwnerId, "Fortresses", new Price(250), [OwnedProduct(100), otherBundle]);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_bundle_with_the_same_product_twice_is_rejected()
    {
        var product = OwnedProduct(200);

        var create = () => new Bundle(OwnerId, "Fortresses", new Price(300), [product, product]);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_change_to_a_price_equal_to_the_sum_of_the_product_prices_is_rejected()
    {
        var bundle = CreateBundle();

        var change = () => bundle.Change(OwnerId, "Fortresses", new Price(300), OwnedProducts());

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void Another_owners_bundle_cannot_be_changed()
    {
        var bundle = CreateBundle();

        var change = () => bundle.Change(OtherOwnerId, "Fortresses", new Price(200), OwnedProducts());

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void Another_owners_bundle_cannot_be_deleted()
    {
        var bundle = CreateBundle();

        var delete = () => bundle.Delete(OtherOwnerId);

        delete.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_bundle_with_fewer_than_two_products_is_not_published()
    {
        var product = OwnedProduct(200);
        var bundle = new Bundle(OwnerId, "Fortress", new Price(100), [product]);

        var publish = () => bundle.Publish(OwnerId, [product]);

        publish.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_bundle_with_an_archived_product_is_not_published()
    {
        var products = OwnedProducts();
        var bundle = new Bundle(OwnerId, "Fortresses", new Price(250), products);

        var publish = () => bundle.Publish(OwnerId, [products[0], products[1] with { IsArchived = true }]);

        publish.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(150)]
    [InlineData(100)]
    public void A_bundle_whose_price_is_not_below_the_current_sum_of_its_product_prices_is_not_published(int currentSecondPrice)
    {
        var products = OwnedProducts();
        var bundle = new Bundle(OwnerId, "Fortresses", new Price(250), products);

        var publish = () => bundle.Publish(OwnerId, [products[0], products[1] with { Price = new Price(currentSecondPrice) }]);

        publish.Should().Throw<DomainException>();
    }

    [Fact]
    public void Another_owners_bundle_cannot_be_published()
    {
        var products = OwnedProducts();
        var bundle = new Bundle(OwnerId, "Fortresses", new Price(250), products);

        var publish = () => bundle.Publish(OtherOwnerId, products);

        publish.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_published_bundle_cannot_be_changed()
    {
        var bundle = CreatePublishedBundle();

        var change = () => bundle.Change(OwnerId, "Fortresses", new Price(200), OwnedProducts());

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_published_bundle_cannot_be_deleted()
    {
        var bundle = CreatePublishedBundle();

        var delete = () => bundle.Delete(OwnerId);

        delete.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_archived_bundle_cannot_be_published_again()
    {
        var bundle = CreatePublishedBundle();
        bundle.Archive(OwnerId);

        var publish = () => bundle.Publish(OwnerId, OwnedProducts());

        publish.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_draft_bundle_cannot_be_archived()
    {
        var bundle = CreateBundle();

        var archive = () => bundle.Archive(OwnerId);

        archive.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_published_bundle_is_archived_when_one_of_its_products_is_archived()
    {
        var bundle = CreatePublishedBundle();

        bundle.ArchiveBecauseProductArchived(bundle.ProductIds[0]);

        bundle.Status.Should().Be(BundleStatus.Archived);
    }

    [Fact]
    public void A_draft_bundle_stays_a_draft_when_one_of_its_products_is_archived()
    {
        var bundle = CreateBundle();

        bundle.ArchiveBecauseProductArchived(bundle.ProductIds[0]);

        bundle.Status.Should().Be(BundleStatus.Draft);
    }

    [Fact]
    public void An_archived_bundle_stays_archived_when_one_of_its_products_is_archived_again()
    {
        var bundle = CreatePublishedBundle();
        bundle.Archive(OwnerId);

        var archive = () => bundle.ArchiveBecauseProductArchived(bundle.ProductIds[0]);

        archive.Should().NotThrow();
        bundle.Status.Should().Be(BundleStatus.Archived);
    }

    [Fact]
    public void A_published_bundle_stays_published_when_a_product_outside_it_is_archived()
    {
        var bundle = CreatePublishedBundle();

        bundle.ArchiveBecauseProductArchived(Guid.NewGuid());

        bundle.Status.Should().Be(BundleStatus.Published);
    }

    [Fact]
    public void The_price_for_a_buyer_is_lowered_by_the_regular_prices_of_the_bundle_products_they_already_own()
    {
        var products = OwnedProducts();
        var bundle = CreatePublishedBundle(products);

        var price = bundle.PriceFor(products, [products[0].ProductId]);

        price.BasePrice.Should().Be(250);
        price.OwnedDeduction.Should().Be(100);
        price.FinalPrice.Should().Be(150);
    }

    [Fact]
    public void The_price_for_a_buyer_does_not_drop_below_zero_when_the_products_they_own_cost_more_than_the_bundle()
    {
        var products = OwnedProducts();
        var bundle = CreatePublishedBundle(products);

        var price = bundle.PriceFor([products[0], products[1] with { Price = new Price(300) }], [products[1].ProductId]);

        price.FinalPrice.Should().Be(0);
    }

    [Fact]
    public void A_bundle_whose_products_the_buyer_all_owns_cannot_be_bought()
    {
        var products = OwnedProducts();
        var bundle = CreatePublishedBundle(products);

        var buy = () => bundle.EnsureCanBeBought(products, products.Select(product => product.ProductId).ToList());

        buy.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(150)]
    [InlineData(100)]
    public void A_bundle_no_longer_cheaper_than_the_current_sum_of_its_product_prices_cannot_be_bought(int currentSecondPrice)
    {
        var products = OwnedProducts();
        var bundle = CreatePublishedBundle(products);

        var buy = () => bundle.EnsureCanBeBought([products[0], products[1] with { Price = new Price(currentSecondPrice) }], []);

        buy.Should().Throw<DomainException>();
    }

    [Fact]
    public void Buying_a_bundle_unlocks_only_the_products_the_buyer_does_not_own_yet()
    {
        var products = OwnedProducts();
        var bundle = CreatePublishedBundle(products);

        var unlocked = bundle.ProductsToUnlock([products[0].ProductId]);

        unlocked.Should().BeEquivalentTo([products[1].ProductId]);
    }

    private static BundleProduct OwnedProduct(int price)
    {
        return new BundleProduct(Guid.NewGuid(), OwnerId, new Price(price), false, false);
    }

    private static List<BundleProduct> OwnedProducts()
    {
        return [OwnedProduct(100), OwnedProduct(200)];
    }

    private static Bundle CreateBundle()
    {
        return new Bundle(OwnerId, "Fortresses", new Price(250), OwnedProducts());
    }

    private static Bundle CreatePublishedBundle()
    {
        return CreatePublishedBundle(OwnedProducts());
    }

    private static Bundle CreatePublishedBundle(List<BundleProduct> products)
    {
        var bundle = new Bundle(OwnerId, "Fortresses", new Price(250), products);
        bundle.Publish(OwnerId, products);
        return bundle;
    }
}
