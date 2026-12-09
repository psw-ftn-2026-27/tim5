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
        var foreignProduct = new BundleProduct(Guid.NewGuid(), OtherOwnerId, new Price(200));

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

    private static BundleProduct OwnedProduct(int price)
    {
        return new BundleProduct(Guid.NewGuid(), OwnerId, new Price(price));
    }

    private static List<BundleProduct> OwnedProducts()
    {
        return [OwnedProduct(100), OwnedProduct(200)];
    }

    private static Bundle CreateBundle()
    {
        return new Bundle(OwnerId, "Fortresses", new Price(250), OwnedProducts());
    }
}
