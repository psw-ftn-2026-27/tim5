using Microsoft.EntityFrameworkCore;
using Payment.Application;
using Payment.Domain.Bundles;
using Payment.Domain.Products;
using Payment.Domain.PurchasedBundles;
using Payment.Domain.Coupons;
using Payment.Domain.Discounts;
using Payment.Domain.GiftCards;
using Payment.Domain.ShoppingCarts;
using Payment.Domain.PurchaseTokens;
using Payment.Domain.Wallets;
using Payment.Domain.Purchases;
using Payment.Domain.PlatformCommissions;
using Payment.Domain.EarningEntries;
using Payment.Domain.EarningsStatements;
using Payment.Infrastructure.Persistence.Bundles;
using Payment.Infrastructure.Persistence.PurchasedBundles;
using Payment.Infrastructure.Persistence.Purchases;
using Payment.Infrastructure.Persistence.Products;
using Payment.Infrastructure.Persistence.Coupons;
using Payment.Infrastructure.Persistence.Discounts;
using Payment.Infrastructure.Persistence.GiftCards;
using Payment.Infrastructure.Persistence.ShoppingCarts;
using Payment.Infrastructure.Persistence.PurchaseTokens;
using Payment.Infrastructure.Persistence.Wallets;
using Payment.Infrastructure.Persistence.PlatformCommissions;
using Payment.Infrastructure.Persistence.EarningEntries;
using Payment.Infrastructure.Persistence.EarningsStatements;

namespace Payment.Infrastructure.Persistence;

internal sealed class PaymentDbContext : DbContext, IUnitOfWork
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }

    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<GiftCard> GiftCards => Set<GiftCard>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<ShoppingCart> ShoppingCarts => Set<ShoppingCart>();
    public DbSet<PurchaseToken> PurchaseTokens => Set<PurchaseToken>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<Discount> Discounts => Set<Discount>();
    public DbSet<Bundle> Bundles => Set<Bundle>();
    public DbSet<PurchasedBundle> PurchasedBundles => Set<PurchasedBundle>();
    public DbSet<PlatformCommission> PlatformCommissions => Set<PlatformCommission>();
    public DbSet<EarningEntry> EarningEntries => Set<EarningEntry>();
    public DbSet<EarningsStatement> EarningsStatements => Set<EarningsStatement>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("payment");
        builder.ConfigureWallets();
        builder.ConfigureGiftCards();
        builder.ConfigureProducts();
        builder.ConfigureCoupons();
        builder.ConfigureShoppingCarts();
        builder.ConfigurePurchaseTokens();
        builder.ConfigurePurchases();
        builder.ConfigureDiscounts();
        builder.ConfigureBundles();
        builder.ConfigurePurchasedBundles();
        builder.ConfigurePlatformCommissions();
        builder.ConfigureEarningEntries();
        builder.ConfigureEarningsStatements();
    }
}
