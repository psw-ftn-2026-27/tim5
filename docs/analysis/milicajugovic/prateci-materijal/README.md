# Prateći materijal

Fajlovi koji su nastali tokom analize opisane u [`../razgovor.md`](../razgovor.md). Nijedan
nije primenjen na kod u repozitorijumu; služe da se eksperimenti mogu ponoviti.

| Fajl | Šta je |
|---|---|
| `skripte/mutate.sh` | Skripta za proveru kvarova: ubaci jedan kvar, pokreni sve Payment testove, ispiši pale testove i vrati fajl. Njome su izvedeni kvarovi 1–5. |
| `kvar-samo-potraga.patch` | Privremeni kvar zbog kog se ne naplaćuje samo potraga (ture i paketi normalno). Sa njim svih 399 testova prolazi. |
| `dopuna-testa-potrage.patch` | Predloženo rešenje problema 2: postojeći test plaćanja potrage dopunjen proverom tačnog balansa i transakcije, sa novim imenom. |

## Kvarovi izvedeni skriptom

Pokretano iz `backend/`, na čistom radnom direktorijumu:

```bash
S=../docs/analysis/milicajugovic/prateci-materijal/skripte/mutate.sh
SVC=Modules/Payment/Payment.Application/Shopping/ShoppingService.cs
BUNDLE=Modules/Payment/Payment.Domain/Bundles/Bundle.cs

$S M1 $SVC "if (calculation.WalletItems.Count > 0)" "if (calculation.WalletItems.Count > 1)"
$S M2 $SVC "return unavailableTourIds.Union(unavailableHuntIds).ToList();" "return unavailableTourIds.ToList();"
$S M3 $BUNDLE "price.Value >= fullPrice)" "price.Value >= fullPrice - 1)"
$S M4 $SVC "_purchasedBundleRepository.Add(new PurchasedBundle(touristId, bundle.Id, paidPrice, now));" \
           "_purchasedBundleRepository.Add(new PurchasedBundle(touristId, bundle.Id, bundle.Price.Value, now));"
$S M5 $BUNDLE "&& !ownedProductIds.Contains(product.ProductId))" ")"
```

U logu se pojavljuju redovi `Failed executing DbCommand`. To je izlaz EF-a pri pripremi
baze i pojavljuje se i kad svi testovi prolaze; nije pad testa.

## Provera kvara samo za potragu

Iz korena repozitorijuma:

```bash
P=docs/analysis/milicajugovic/prateci-materijal
git apply $P/kvar-samo-potraga.patch                 # 1. kvar: svih 399 testova prolazi
git apply $P/dopuna-testa-potrage.patch              # 2. uz dopunu: test potrage pada (410 očekivano, 500 nađeno)
git apply -R $P/kvar-samo-potraga.patch              # 3. bez kvara: dopunjeni test prolazi
git checkout -- backend                              # 4. vraćanje
```

Koraci 1–3 su izvedeni sa starim imenom testa. Dopuna sa novim imenom
(`..._which_lowers_the_balance_by_its_price_...`) posebno je pokrenuta na ispravnom kodu i prolazi.
