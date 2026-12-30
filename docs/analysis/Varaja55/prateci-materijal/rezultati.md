# Rezultati ubacivanja grešaka

Revizija `73b1938`, modul Payment, 390 testova (svi prolaze bez grešaka). Pokrivenost datoteka vezanih za kupovinu: 677 od 690 linija (98,1%).

**Uhvaćeno je 8 od 20 grešaka.** Greške su uglavnom birane tamo gde se sumnjalo na rupu, pa odnos nije prosek za ceo modul.

| Br. | Ubačena greška | Ishod | Test koji je pao |
|---|---|---|---|
| 1 | Plaćanje se odbija samo ako je cena pala, ne i ako je porasla | propuštena | |
| 2 | Sačuvana provizija se ne čita, uvek važi 20% | propuštena | |
| 3 | Ostatak pri podeli zarade od paketa se ne dodaje | propuštena | |
| 4 | Kao puna cena upisuje se cena sa popustom | propuštena | |
| 5 | Kao cena pre kupona upisuje se plaćena cena | propuštena | |
| 6 | Uz zaradu se ne upisuje popust | propuštena | |
| 7 | Neprimenljiv kupon se ne prijavljuje | propuštena | |
| 8 | Kupon za proizvod koji nije u korpi važi za prvi proizvod | propuštena | |
| 9 | Nedostupan proizvod može u korpu | propuštena | |
| 10 | Autor može da doda svoj proizvod u korpu | propuštena | |
| 11 | Zarada od paketa se upisuje i za proizvode koje kupac već ima | propuštena | |
| 12 | Poklon kartica se ne označava kao iskorišćena | uhvaćena | `Buyer_checks_out_with_a_coupon_and_gift_card...` i još 1 |
| 13 | Stanje tačno jednako iznosu nije dovoljno | uhvaćena | `Purchase_with_a_balance_exactly_equal_to_the_total...` |
| 14 | Popust kupona se zaokružuje naviše | uhvaćena | `An_owner_coupon_discounts_the_most_expensive_owned_item...` |
| 15 | Kupon se primenjuje na najjeftiniji proizvod | uhvaćena | `An_owner_coupon_discounts_the_most_expensive_owned_item...` |
| 16 | Cena paketa se ne umanjuje za proizvode koje kupac ima | uhvaćena | `Buyer_owning_one_bundle_product_pays_the_lowered_price...` |
| 17 | Kupon ne važi na dan isteka | uhvaćena | `A_coupon_is_valid_through_its_expiry_date_in_utc` i još 2 |
| 18 | Isti iznos poklon kartice se odbija od svakog proizvoda | uhvaćena | `Buyer_checks_out_with_a_coupon_and_gift_card...` i još 1 |
| 19 | Kao plaćena cena paketa upisuje se cena pre kupona | propuštena | |
| 20 | Kupovinu može da vidi i drugi korisnik | uhvaćena | `A_buyer_can_read_their_purchase_but_another_user_cannot` |

Greške 1-11 i 19 prošle su jedinične testove i testove grupe `Shopping` pojedinačno, a ostalih 153 integraciona testa sa svim tim greškama uključenim odjednom. Dokazni testovi prolaze bez grešaka, a padaju sa njima, pa nijedna greška nije bez uticaja.

## Istek kupona u početnim podacima

Prekidač 99 simulira dan posle isteka kupona iz `CouponSeed.cs` (15.1.2027). Tada padaju:

- `Checkout_preview_takes_the_coupon_off_the_lowered_bundle_price`
- `Tourist_pays_a_tour_on_an_active_discount_with_a_coupon_and_pays_the_discounted_price_reduced_by_the_coupon`
- `Buyer_previews_a_coupon_and_gift_card_without_changing_saved_state`
- `Buyer_checks_out_for_zero_EC_without_a_wallet_transaction`
- `Buyer_checks_out_with_a_coupon_and_gift_card_and_pays_only_the_remaining_amount`

## Dodatni prekidači za podelu zarade

| Br. | Značenje |
|---|---|
| 21 | Uklanja proveru `weightSum == 0` |
| 22 | Ceo iznos dobija prvi proizvod; hvataju je dva postojeća testa |
| 23 | Popravka prekoračenja `int`-a, nije greška |

Bez popravke se paket od 90.000 EC sa dva proizvoda od po 50.000 deli na 87.950 i 2.050 umesto na 45.000 i 45.000.
