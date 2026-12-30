"""Ugrađuje prekidače za namerne greške u KOPIJU backend-a (mut/backend).

Greška se uključuje promenljivom okruženja MUTANT, npr. MUTANT=3 ili MUTANT=3+23.
Nikada ne pokretati nad pravim repozitorijumom: skripta menja kod aplikacije.
"""
import re
B='mut/backend/'
P=B+'Modules/Payment/'
M_CS = '''namespace Shared.Domain;

public static class M
{
    private static readonly string[] Active = (System.Environment.GetEnvironmentVariable("MUTANT") ?? "").Split('+');

    public static bool On(int n) => System.Array.IndexOf(Active, n.ToString()) >= 0;
}
'''
open(B+'Shared/Shared.Domain/M.cs','w').write(M_CS)
def r(f,a,b):
    p=P+f; s=open(p,encoding='utf-8-sig',newline='').read().replace('\r\n','\n')
    assert s.count(a)==1,(f,a,s.count(a))
    s=s.replace(a,b)
    if 'using Shared.Domain;' not in s: s='using Shared.Domain;\n'+s
    open(p,'w',encoding='utf-8',newline='').write(s)
D='Payment.Domain/';SV='Payment.Application/Shopping/ShoppingService.cs'
BC=D+'ShoppingCarts/BenefitCalculator.cs';ES=D+'EarningEntries/EarningsSplitter.cs'
r(D+'ShoppingCarts/ShoppingCart.cs','currentTotal != shownTotal','(M.On(1) ? currentTotal < shownTotal : currentTotal != shownTotal)')
r(SV,'await _platformCommissionRepository.GetAsync() ?? PlatformCommission.CreateDefault()','(M.On(2) ? null : await _platformCommissionRepository.GetAsync()) ?? PlatformCommission.CreateDefault()')
r(ES,'parts[0] += amount - parts.Sum();','if (!M.On(3)) parts[0] += amount - parts.Sum();')
r(ES,'item.AuthorId, item.FullPrice, paidPrice, item.Price,','item.AuthorId, M.On(4) ? item.Price : item.FullPrice, paidPrice, M.On(5) ? paidPrice : item.Price,')
r(SV,'FindActiveDiscount(products[item.EntityId], discounts, DateOnly.FromDateTime(now))?.Id)','M.On(6) ? null : FindActiveDiscount(products[item.EntityId], discounts, DateOnly.FromDateTime(now))?.Id)')
r(BC,'couponMessage = "The coupon does not apply to any product in the cart.";','couponMessage = M.On(7) ? null : "The coupon does not apply to any product in the cart.";')
r(BC,'return -1;','return M.On(8) ? 0 : -1;')
r(SV,'            unavailableEntityIds.Contains(product.EntityId),\n            bundle is null','            !M.On(9) && unavailableEntityIds.Contains(product.EntityId),\n            bundle is null')
r(SV,'            product.OwnerId,\n            token is not null','            M.On(10) ? Guid.Empty : product.OwnerId,\n            token is not null')
r(SV,'.Where(product => productsToUnlock.Contains(product.ProductId))','.Where(product => M.On(11) || productsToUnlock.Contains(product.ProductId))')
r(SV,'giftCard!.Redeem(touristId, now);','if (!M.On(12)) giftCard!.Redeem(touristId, now);')
r(D+'Wallets/Wallet.cs','if (Balance < total)','if (M.On(13) ? Balance <= total : Balance < total)')
r(BC,'(int)Math.Floor(adjustedPrices[targetIndex] * coupon.DiscountPercentage / 100m)','(int)(M.On(14) ? Math.Ceiling(adjustedPrices[targetIndex] * coupon.DiscountPercentage / 100m) : Math.Floor(adjustedPrices[targetIndex] * coupon.DiscountPercentage / 100m))')
r(BC,'.OrderByDescending(line => line.item.Price)','.OrderByDescending(line => M.On(15) ? -line.item.Price : line.item.Price)')
r(SV,'new Price(bundle.PriceFor(bundleProducts, ownedProductIds).FinalPrice)','M.On(16) ? bundle.Price : new Price(bundle.PriceFor(bundleProducts, ownedProductIds).FinalPrice)')
r(D+'Coupons/Coupon.cs','return DateOnly.FromDateTime(now.ToUniversalTime()) <= ExpiresAt;','return M.On(17) ? DateOnly.FromDateTime(now.ToUniversalTime()) < ExpiresAt : DateOnly.FromDateTime(now.ToUniversalTime()) <= ExpiresAt;')
r(BC,'remaining -= applied;','if (!M.On(18)) remaining -= applied;')
r(SV,'new PurchasedBundle(touristId, bundle.Id, paidPrice, now)','new PurchasedBundle(touristId, bundle.Id, M.On(19) ? item.Price.Value : paidPrice, now)')
f='Payment.Infrastructure/Persistence/Purchases/PurchaseReadRepository.cs'
s=open(P+f,encoding='utf-8-sig').read(); m=re.search(r'(\w+)\.TouristId == touristId',s); assert m
r(f,m.group(0),'(M.On(20) || '+m.group(0)+')') if s.count(m.group(0))==1 else print('manual 20')
f='Payment.Tests/Integration/Seeds/CouponSeed.cs'; p=P+f
s=open(p,encoding='utf-8-sig').read(); assert s.count('new DateOnly(2027, 1, 15)')==3
s='using Shared.Domain;\n'+s.replace('new DateOnly(2027, 1, 15)','M.On(99) ? new DateOnly(2026, 12, 29) : new DateOnly(2027, 1, 15)')
open(p,'w',encoding='utf-8').write(s)
r(ES,'weightSum == 0 ? 0 : amount * weight / weightSum)','weightSum == 0 && !M.On(21) ? 0 : M.On(23) ? (int)((long)amount * weight / weightSum) : amount * weight / weightSum)')
r(ES,'if (!M.On(3)) parts[0] += amount - parts.Sum();','if (M.On(22)) { System.Array.Clear(parts); }\n        if (!M.On(3)) parts[0] += amount - parts.Sum();')
print('ok')
