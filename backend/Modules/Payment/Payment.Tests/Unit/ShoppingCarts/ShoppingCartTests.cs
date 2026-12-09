using FluentAssertions;
using Payment.Domain.Products;
using Payment.Domain.ShoppingCarts;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.ShoppingCarts;

public class ShoppingCartTests
{
    private static readonly Guid Author = Guid.Parse("00000000-0000-0000-0006-000000000001");
    private static readonly Guid FirstTour = Guid.Parse("00000000-0000-0000-0006-000000000011");
    private static readonly Guid SecondTour = Guid.Parse("00000000-0000-0000-0006-000000000012");
    private static readonly Guid Bundle = Guid.Parse("00000000-0000-0000-0006-000000000021");
    private static readonly Guid ThirdTour = Guid.Parse("00000000-0000-0000-0006-000000000013");
    private static readonly Guid OtherBundle = Guid.Parse("00000000-0000-0000-0006-000000000022");

    private static ShoppingCart CreateCartWithOneTour()
    {
        var cart = new ShoppingCart(WellKnownUsers.Explorer);
        cart.AddItem(FirstTour, "Petrovaradinska tvrdjava", new Price(150), Author, false, false, []);
        return cart;
    }

    private static Dictionary<Guid, Price> CurrentPrices(int firstTourPrice, int secondTourPrice)
    {
        return new Dictionary<Guid, Price>
        {
            [FirstTour] = new Price(firstTourPrice),
            [SecondTour] = new Price(secondTourPrice)
        };
    }

    [Fact]
    public void A_free_tour_is_added_to_the_cart_and_the_total_stays_the_same()
    {
        var cart = CreateCartWithOneTour();
        var totalBefore = cart.Total;

        cart.AddItem(SecondTour, "Dunavski kej", new Price(0), Author, false, false, []);

        cart.Items.Select(item => item.EntityId).Should().BeEquivalentTo([FirstTour, SecondTour]);
        cart.Total.Should().Be(totalBefore);
    }

    [Fact]
    public void A_tour_already_in_the_cart_is_rejected_and_the_cart_stays_the_same()
    {
        var cart = CreateCartWithOneTour();

        var add = () => cart.AddItem(FirstTour, "Petrovaradinska tvrdjava", new Price(150), Author, false, false, []);

        add.Should().Throw<DomainException>();
        cart.Items.Should().ContainSingle(item => item.EntityId == FirstTour);
    }

    [Fact]
    public void A_product_owned_by_the_tourist_of_the_cart_is_rejected_and_the_cart_stays_the_same()
    {
        var cart = CreateCartWithOneTour();

        var add = () => cart.AddItem(SecondTour, "Novosadska sinagoga", new Price(200), WellKnownUsers.Explorer, false, false, []);

        add.Should().Throw<DomainException>();
        cart.Items.Should().ContainSingle(item => item.EntityId == FirstTour);
    }

    [Fact]
    public void A_bundle_whose_product_is_already_in_the_cart_is_rejected_and_the_cart_stays_the_same()
    {
        var cart = CreateCartWithOneTour();

        var add = () => cart.AddItem(Bundle, "Tvrdjava i sinagoga", new Price(300), Author, false, false, [FirstTour, SecondTour]);

        add.Should().Throw<DomainException>();
        cart.Items.Should().ContainSingle(item => item.EntityId == FirstTour);
    }

    [Fact]
    public void A_product_that_is_part_of_a_bundle_already_in_the_cart_is_rejected_and_the_cart_stays_the_same()
    {
        var cart = new ShoppingCart(WellKnownUsers.Explorer);
        cart.AddItem(Bundle, "Tvrdjava i sinagoga", new Price(300), Author, false, false, [FirstTour, SecondTour]);

        var add = () => cart.AddItem(SecondTour, "Novosadska sinagoga", new Price(200), Author, false, false, []);

        add.Should().Throw<DomainException>();
        cart.Items.Should().ContainSingle(item => item.EntityId == Bundle);
    }

    [Fact]
    public void A_bundle_sharing_a_product_with_a_bundle_already_in_the_cart_is_rejected_and_the_cart_stays_the_same()
    {
        var cart = new ShoppingCart(WellKnownUsers.Explorer);
        cart.AddItem(Bundle, "Tvrdjava i sinagoga", new Price(300), Author, false, false, [FirstTour, SecondTour]);

        var add = () => cart.AddItem(OtherBundle, "Sinagoga i katedrala", new Price(250), Author, false, false, [SecondTour, ThirdTour]);

        add.Should().Throw<DomainException>();
        cart.Items.Should().ContainSingle(item => item.EntityId == Bundle);
    }

    [Fact]
    public void Total_of_a_cart_with_two_tours_is_the_sum_of_their_prices()
    {
        var cart = CreateCartWithOneTour();

        cart.AddItem(SecondTour, "Novosadska sinagoga", new Price(200), Author, false, false, []);

        cart.Total.Should().Be(350);
    }

    [Fact]
    public void Removing_a_tour_from_a_cart_with_two_tours_removes_only_that_tour()
    {
        var cart = CreateCartWithOneTour();
        cart.AddItem(SecondTour, "Novosadska sinagoga", new Price(200), Author, false, false, []);

        cart.RemoveItem(FirstTour);

        cart.Items.Should().ContainSingle(item => item.EntityId == SecondTour);
    }

    [Fact]
    public void Removing_a_tour_that_is_not_in_the_cart_is_rejected_as_not_existing()
    {
        var cart = CreateCartWithOneTour();

        var remove = () => cart.RemoveItem(SecondTour);

        remove.Should().Throw<NotFoundException>();
        cart.Items.Should().ContainSingle(item => item.EntityId == FirstTour);
    }

    [Fact]
    public void A_tour_the_tourist_has_already_purchased_is_rejected_and_the_cart_stays_the_same()
    {
        var cart = CreateCartWithOneTour();

        var add = () => cart.AddItem(SecondTour, "Novosadska sinagoga", new Price(200), Author, true, false, []);

        add.Should().Throw<DomainException>();
        cart.Items.Should().ContainSingle(item => item.EntityId == FirstTour);
    }

    [Fact]
    public void A_product_that_is_no_longer_for_sale_is_rejected_and_the_cart_stays_the_same()
    {
        var cart = CreateCartWithOneTour();

        var add = () => cart.AddItem(SecondTour, "Novosadska sinagoga", new Price(200), Author, false, true, []);

        add.Should().Throw<DomainException>();
        cart.Items.Should().ContainSingle(item => item.EntityId == FirstTour);
    }

    [Fact]
    public void Paying_an_empty_cart_is_rejected()
    {
        var cart = new ShoppingCart(WellKnownUsers.Explorer);

        var checkout = () => cart.Checkout([FirstTour, SecondTour], new Dictionary<Guid, Price>(), 0);

        checkout.Should().Throw<DomainException>();
    }

    [Fact]
    public void Paying_a_cart_with_the_total_the_tourist_saw_returns_both_tours_at_their_current_prices_and_leaves_the_cart_empty()
    {
        var cart = CreateCartWithOneTour();
        cart.AddItem(SecondTour, "Novosadska sinagoga", new Price(200), Author, false, false, []);

        var items = cart.Checkout([FirstTour, SecondTour], CurrentPrices(150, 140), 290);

        items.Select(item => new { item.EntityId, item.Price })
            .Should().BeEquivalentTo([new { EntityId = FirstTour, Price = new Price(150) }, new { EntityId = SecondTour, Price = new Price(140) }]);
        cart.Items.Should().BeEmpty();
    }

    [Fact]
    public void Paying_a_cart_whose_current_total_differs_from_the_total_the_tourist_saw_is_rejected_and_the_items_stay_the_same()
    {
        var cart = CreateCartWithOneTour();
        cart.AddItem(SecondTour, "Novosadska sinagoga", new Price(200), Author, false, false, []);

        var checkout = () => cart.Checkout([FirstTour, SecondTour], CurrentPrices(150, 140), 350);

        checkout.Should().Throw<DomainException>();
        cart.Items.Select(item => new { item.EntityId, item.Price })
            .Should().BeEquivalentTo([new { EntityId = FirstTour, Price = new Price(150) }, new { EntityId = SecondTour, Price = new Price(200) }]);
    }

    [Fact]
    public void Paying_a_cart_whose_second_product_is_no_longer_for_sale_is_rejected_and_the_cart_keeps_both_products()
    {
        var cart = CreateCartWithOneTour();
        cart.AddItem(SecondTour, "Novosadska sinagoga", new Price(200), Author, false, false, []);

        var checkout = () => cart.Checkout([FirstTour], CurrentPrices(150, 200), 350);

        checkout.Should().Throw<DomainException>();
        cart.Items.Select(item => item.EntityId).Should().BeEquivalentTo([FirstTour, SecondTour]);
    }
}
