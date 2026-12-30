using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application;
using Payment.Application.BundleBrowsing;
using Payment.Application.Bundles;
using Payment.Application.Bundling;
using Payment.Application.Commissioning;
using Payment.Application.Depositing;
using Payment.Application.CouponCreating;
using Payment.Application.DiscountEvaluating;
using Payment.Application.Discounting;
using Payment.Application.Discounts;
using Payment.Application.Coupons;
using Payment.Application.GiftCardPurchasing;
using Payment.Application.GiftCardReading;
using Payment.Application.GiftCards;
using Payment.Application.Listing;
using Payment.Application.Products;
using Payment.Application.PurchasedBundles;
using Payment.Application.Purchasing;
using Payment.Application.Reversing;
using Payment.Application.Shopping;
using Payment.Application.ShoppingCarts;
using Payment.Application.PurchaseTokens;
using Payment.Application.WalletReading;
using Payment.Application.Wallets;
using Payment.Application.Purchases;
using Payment.Application.PlatformCommissions;
using Payment.Application.EarningEntries;
using Payment.Application.EarningsStatements;
using Payment.Application.EarningsTracking;
using Payment.Application.SalesReporting;
using Payment.Application.UsageReporting;
using Payment.Application.PayoutReviewing;
using Payment.Application.StatementIssuing;
using Payment.Contracts;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Persistence.Bundles;
using Payment.Infrastructure.Persistence.Products;
using Payment.Infrastructure.Persistence.PurchasedBundles;
using Payment.Infrastructure.Persistence.Coupons;
using Payment.Infrastructure.Persistence.Discounts;
using Payment.Infrastructure.Persistence.GiftCards;
using Payment.Infrastructure.Persistence.ShoppingCarts;
using Payment.Infrastructure.Persistence.PurchaseTokens;
using Payment.Infrastructure.Persistence.Wallets;
using Payment.Infrastructure.Persistence.Purchases;
using Payment.Infrastructure.Persistence.PlatformCommissions;
using Payment.Infrastructure.Persistence.EarningEntries;
using Payment.Infrastructure.Persistence.EarningsStatements;
using Shared.Infrastructure;
using Shared.Jobs.Contracts;

namespace Payment.Infrastructure;

public static class PaymentModuleExtensions
{
    public static IServiceCollection AddPaymentModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<PaymentDbContext>(configuration, "payment");
        services.AddHostedService<PaymentModuleInitializer>();
        services.AddAutoMapper(mapper => mapper.AddProfile<PaymentMapperProfile>());

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<PaymentDbContext>());
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IWalletReadRepository, WalletReadRepository>();
        services.AddScoped<IGiftCardRepository, GiftCardRepository>();
        services.AddScoped<IGiftCardReadRepository, GiftCardReadRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductReadRepository, ProductReadRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<ICouponReadRepository, CouponReadRepository>();
        services.AddScoped<IShoppingCartRepository, ShoppingCartRepository>();
        services.AddScoped<IShoppingCartReadRepository, ShoppingCartReadRepository>();
        services.AddScoped<IPurchaseTokenRepository, PurchaseTokenRepository>();
        services.AddScoped<IPurchaseTokenReadRepository, PurchaseTokenReadRepository>();
        services.AddScoped<IPurchaseRepository, PurchaseRepository>();
        services.AddScoped<IPurchaseReadRepository, PurchaseReadRepository>();
        services.AddScoped<IDiscountRepository, DiscountRepository>();
        services.AddScoped<IDiscountReadRepository, DiscountReadRepository>();
        services.AddScoped<IBundleRepository, BundleRepository>();
        services.AddScoped<IBundleReadRepository, BundleReadRepository>();
        services.AddScoped<IPurchasedBundleRepository, PurchasedBundleRepository>();
        services.AddScoped<IPurchasedBundleReadRepository, PurchasedBundleReadRepository>();
        services.AddScoped<IPlatformCommissionRepository, PlatformCommissionRepository>();
        services.AddScoped<IEarningEntryRepository, EarningEntryRepository>();
        services.AddScoped<IEarningEntryReadRepository, EarningEntryReadRepository>();
        services.AddScoped<IEarningsStatementRepository, EarningsStatementRepository>();
        services.AddScoped<IEarningsStatementReadRepository, EarningsStatementReadRepository>();

        services.AddScoped<WalletReadingQueries>();
        services.AddScoped<GiftCardPurchasingService>();
        services.AddScoped<GiftCardReadingQueries>();
        services.AddScoped<DepositingService>();
        services.AddScoped<DepositingQueries>();
        services.AddScoped<ReversingService>();
        services.AddScoped<ReversingQueries>();
        services.AddScoped<ListingService>();
        services.AddScoped<ListingQueries>();
        services.AddScoped<CouponCreatingService>();
        services.AddScoped<CouponCreatingQueries>();
        services.AddScoped<ShoppingService>();
        services.AddScoped<ShoppingQueries>();
        services.AddScoped<Payment.Domain.ShoppingCarts.BenefitCalculator>();
        services.AddScoped<PurchasingQueries>();
        services.AddScoped<DiscountingService>();
        services.AddScoped<DiscountingQueries>();
        services.AddScoped<DiscountEvaluatingQueries>();
        services.AddScoped<Payment.Domain.Discounts.DiscountOverlap>();
        services.AddScoped<BundlingService>();
        services.AddScoped<BundlingQueries>();
        services.AddScoped<BundleBrowsingQueries>();
        services.AddScoped<Payment.Domain.Discounts.DiscountComparisonPeriods>();
        services.AddScoped<CommissioningService>();
        services.AddScoped<CommissioningQueries>();
        services.AddScoped<Payment.Domain.EarningEntries.EarningsSplitter>();
        services.AddScoped<Payment.Domain.EarningsStatements.StatementIssuer>();
        services.AddScoped<EarningsTrackingService>();
        services.AddScoped<EarningsTrackingQueries>();
        services.AddScoped<SalesReportingQueries>();
        services.AddScoped<Payment.Domain.Usage.UsageSummarizer>();
        services.AddScoped<UsageReportingQueries>();
        services.AddScoped<Payment.Domain.EarningsStatements.PayoutApprover>();
        services.AddScoped<PayoutReviewingService>();
        services.AddScoped<PayoutReviewingQueries>();

        services.AddScoped<IJobHandler, DiscountStartJobHandler>();
        services.AddScoped<IJobHandler, DiscountEndJobHandler>();
        services.AddScoped<IPeriodicJobHandler, StatementIssuingJobHandler>();

        services.AddScoped<IPaymentApi, PaymentApi>();

        return services;
    }
}
