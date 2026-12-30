# Analiza efektivnosti serverskih testova Payment modula

Zapis razgovora sa agentom (Claude Code), 30. 12. 2026, grana `development` na commitu `571583e`.
Poruke studentkinje su prenete doslovno, odgovori agenta bez međukoraka (čitanje fajlova,
pokretanje komandi). Prateći materijal (skripta, patch fajlovi) je u
[`prateci-materijal/`](prateci-materijal/README.md).

**Ishod ukratko:** od pet ubačenih kvarova testovi su uhvatili četiri. Nisu uhvatili
pooštrenu granicu cene paketa. Kvar zbog kog se ne naplaćuje *samo potraga* ne obara
nijedan od 399 testova. Predloženo rešenje (opisano, ne primenjeno) je dopuna postojećeg
testa plaćanja potrage proverom tačnog balansa i transakcije, sa novim imenom.

---

## 1. Kriterijumi za analizu

### Poruka

> Želim da sprovedemo analizu efektivnosti automatskih testova za Payment modul u ovom rešenju. Zanima me da li testovi stvarno štite od regresije ili samo podižu code coverage.
>
> Kontekst: u modulu su, između ostalog, prodaja treasure hunt-ova i paketi (bundles), kao i PurchaseToken (ranije TourPurchaseToken). Fokusiraj se na serverske testove ovog modula.
>
> Pre analize mi treba tvoja pomoć da razumem šta konkretno treba uzeti u obzir da se ona dobro sprovede. Brine me da će, ako ostanemo na visokom nivou (npr. "analiziraj kvalitet"), tvoja pažnja otići u pogrešnom pravcu.
>
> Kratko pogledaj kako su testovi organizovani, pa predloži 4-6 konkretnih kriterijuma. Za svaki navedi:
> - šta proveravamo,
> - zašto je to bitno za zaštitu od regresije,
> - kratak primer lošeg i dobrog testa.
>
> Na kraju predloži koja 2-3 kriterijuma su najvažnija za ovaj modul i zašto. Ne pokreći još analizu i ne menjaj kod. Daj mi dovoljno informacija da razumem, bez preopterećivanja tekstom.

### Odgovor

#### Kako su testovi organizovani

- **Unit/** (~22 fajla): domenska pravila po agregatu (`BundleTests`, `ShoppingCartTests`, `BenefitCalculatorTests`, `WalletTests`…).
- **Integration/** (~25 fajlova): po jedan par `*CommandTests` / `*QueryTests` po funkcionalnosti. Testovi idu kroz HTTP, a stanje proveravaju direktno u bazi. Zajednički početni podaci su u `Seeds/`.
- Kupovina potraga, paketa i `PurchaseToken` je uglavnom u `Integration/Shopping/ShoppingCommandTests.cs`, a paketi još u `Bundling/` i `Unit/Bundles/`.

#### Kriterijumi

**1. Da li test pada kad se ponašanje pokvari (oštrina provera)**
- *Šta proveravamo:* za svaki test zamislimo da neko pokvari jedan red u produkcijskom kodu, na primer da zaboravi skidanje EC sa novčanika. Da li bi test pao?
- *Zašto:* test koji izvršava kod a ne proverava njegov ishod diže pokrivenost, a ne štiti ni od čega.
- *Loš primer (stvarni):* `Tourist_pays_a_published_paid_treasure_hunt_...` (`ShoppingCommandTests.cs:320`) proverava token, kupovinu i prazan kontejner, ali **ne proverava stanje novčanika**.
- *Dobar primer (stvarni):* test plaćanja tura (`:225`) proverava tačan novi balans, iznos svake transakcije i tačan skup tokena.

Van baze znanja: ovo razmišljanje „pokvari jedan red i vidi da li test pada” je ručna verzija *mutacionog testiranja*. Sam cilj, zaštitu od regresija, pokriva lekcija `testovi/2-aspekti-kvaliteta-testa.md`.

**2. Da li odbijanje proverava *pravo* pravilo**
- *Šta proveravamo:* kad test očekuje odbijanje (`DomainException`, `400`), da li zna *koje* pravilo je okinulo.
- *Zašto:* ako proveri samo „nešto je bacilo izuzetak”, test ostaje zelen i kad pravilo koje testira nestane, jer odbijanje dolazi iz nekog drugog pravila.
- *Loš primer:* u `BundleTests` svi testovi odbijanja koriste samo `Should().Throw<DomainException>()`.
- *Dobar primer:* ulaz koji krši **tačno jedno** pravilo, dok je sve ostalo ispravno, uz par testova gde ista postavka sa ispravnom vrednošću prolazi.

**3. Nepromenjeno stanje posle neuspeha (atomičnost)**
- *Šta proveravamo:* posle odbijene operacije, da li test proverava da kontejner, novčanik, tokeni i kupovine **nisu dirani**.
- *Zašto:* kod plaćanja je najskuplja regresija polovičan upis.
- *Dobar primer (stvarni):* imena kao `..._is_rejected_and_leaves_the_cart_the_wallet_the_tokens_and_the_purchases_unchanged`. Test za neobjavljenu potragu (`:299`) ipak ne pominje novčanik.

**4. Pokrivenost svih vrsta proizvoda**
- *Šta proveravamo:* matricu *vrsta proizvoda* (tura, potraga, paket, besplatan proizvod) × *operacija*.
- *Zašto:* `TourPurchaseToken` je preimenovan u `PurchaseToken`, što znači da je kod generalizovan sa tura na sve proizvode. Klasična regresija posle takve promene je mesto koje i dalje tiho pretpostavlja turu.
- *Loš primer:* plaćanje potrage testirano je samo za najjednostavniji slučaj, dok ture imaju desetak varijanti.
- *Dobar primer:* bar jedan test u kom se u istom kontejneru plaćaju tura i potraga.

**5. Granice prema drugim modulima**
- *Šta proveravamo:* (a) situacije kad Exploration ili Games kažu „ne”; (b) Payment-ovi sopstveni `Contracts`, preko kojih drugi moduli pitaju „da li turista poseduje ovo”.
- *Zašto:* ugovor koji druga ekipa promeni ruši tuđu funkcionalnost bez greške pri kompajliranju.
- *Dobar primer (stvarni):* `Paying_a_cart_with_a_bundle_whose_tour_is_archived_in_exploration_...`.

**6. Granične vrednosti poslovnih pravila cene**
- *Šta proveravamo:* vrednosti tačno na granici i s obe strane granice.
- *Primer:* `BundleTests` testira cenu paketa 0, 300 (zbir) i 301. Da li igde postoji test da **299 prolazi**?

#### Najvažniji za ovaj modul

1. **Oštrina provera (1):** direktno odgovara na pitanje „zaštita ili samo pokrivenost”.
2. **Pokrivenost vrsta proizvoda (4):** generalizacija `PurchaseToken` i dodavanje potraga i paketa su najsvežije promene.
3. **Granice prema modulima (5):** kvar se ne vidi u Payment-u nego u tuđem modulu.

---

## 2. Analiza kriterijuma 1 i 4

### Poruka

> Slažem se sa kriterijumima. Sprovedi analizu za kriterijume 1 (oštrina provera) i 4 (pokrivenost vrsta proizvoda). Ostale preskoči, osim ako usput naiđeš na nešto ozbiljno.
>
> Za kriterijum 4 napravi matricu vrsta proizvoda × operacija i označi šta je pokriveno, šta delimično, a šta nije. Ako neka kombinacija po poslovnim pravilima nije moguća, označi je tako, a ne kao propust.
>
> Za kriterijum 1 nemoj samo da zamišljaš kvarove, nego ih isprobaj:
> 1. Proveri sa git status da nema nezavršenih izmena i da svi Payment testovi prolaze. Ako nije tako, stani i javi mi.
> 2. Izaberi 3-5 ključnih poslovnih pravila. Obavezno uključi skidanje EC sa novčanika pri plaćanju potrage.
> 3. Za svako privremeno pokvari jedan red produkcijskog koda, pokreni sve Payment testove, zabeleži da li je neki pao i koji, pa vrati kod.
> 4. Na kraju potvrdi sa git status da nije ostala nijedna izmena.
>
> Rezultat prikaži kao:
> - tabelu kvarova: šta je pokvareno, da li je neki test pao, koji,
> - matricu iz kriterijuma 4,
> - najviše 5 problema poređanih po ozbiljnosti, svaki sa lokacijom, mogućom posledicom i predlogom rešenja.
>
> Nemoj još da implementiraš rešenja.

### Odgovor

Pre početka: radni direktorijum čist, 399/399 Payment testova prolazi. Svaki kvar je ubačen
skriptom [`mutate.sh`](prateci-materijal/skripte/mutate.sh), testovi pokrenuti, fajl odmah
vraćen. Na kraju: `git status` → *nothing to commit, working tree clean*.

#### Tabela kvarova

| # | Šta je pokvareno | Pao neki test? | Koji |
|---|---|---|---|
| 1 | **Skidanje EC pri plaćanju potrage.** Novčanik se ne tereti kad u korpi ima samo jedna stavka (`ShoppingService.cs:189`, `> 0` → `> 1`) | Da, 3 | `Tourist_pays_a_tour_on_an_active_discount_with_a_coupon_...`, `Buyer_owning_one_bundle_product_pays_the_lowered_price_...`, `Tourist_without_a_wallet_pays_a_cart_with_only_a_free_tour_...` |
| | ↳ test plaćanja potrage (`Tourist_pays_a_published_paid_treasure_hunt_...`) | **Ne, prošao je** | Potraga nije naplaćena, a test je zelen |
| 2 | Payment više ne pita Games da li je potraga dostupna (`ShoppingService.cs:258`) | Da, 2 | `Adding_a_bundle_with_a_treasure_hunt_that_is_not_published_...`, `Paying_a_cart_with_a_treasure_hunt_that_is_not_published_...` |
| 3 | Cena paketa mora biti bar 2 EC ispod zbira umesto 1 EC (`Bundle.cs:167`) | **Ne** | 399/399 prolazi |
| 4 | Kupljeni paket beleži punu cenu umesto cene koju je kupac platio (`ShoppingService.cs:247`) | Da, 1 | `Buyer_owning_one_bundle_product_pays_the_lowered_price_...` |
| 5 | Proizvod iz paketa koji kupac već ima, a koji je postao nedostupan, blokira kupovinu (`Bundle.cs:101`) | Da, 1 | `BundleTests.A_bundle_whose_only_unavailable_product_the_buyer_already_owns_can_be_bought` |

Kvar 1 pogađa sve korpe sa jednom stavkom, ne samo potrage. Uhvatili su ga testovi tura,
slučajno, zato što i oni imaju korpu sa jednom stavkom. Sam test potrage ga ne bi uhvatio.

#### Matrica: vrste proizvoda × operacije

✅ pokriveno · ◐ delimično · ❌ nije pokriveno · ⊘ nije moguće po pravilima · ❓ pravilo nije jasno

| | Dodavanje u korpu | Plaćanje | Odbijanje: nedostupan proizvod | Popust | Kupon | Ugovor `HasPurchasedAsync` | Moje kupovine | Zarada autora | Izveštaj o korišćenju |
|---|---|---|---|---|---|---|---|---|---|
| **Tura** | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| **Potraga** | ❌ ¹ | ◐ ² | ✅ | ❌ | ❌ | ❌ | ❓ ³ | ❌ | ✅ |
| **Paket** | ✅ | ✅ | ✅ | ❓ ⁴ | ❓ ⁴ | ⊘ ⁵ | ✅ | ✅ | ✅ |
| **Besplatan proizvod** | ✅ tura | ✅ tura | ⊘ | ⊘ | ⊘ | ✅ tura | ✅ tura | ⊘ | ✅ tura |

1. Potraga se u korpu dodaje samo unutar paketa. Direktno dodavanje potrage nema test ni za uspeh ni za odbijanje.
2. Test proverava token, evidenciju kupovine i praznu korpu, ali ne i novčanik ni transakciju.
3. `GetPurchasedToursAsync` vraća sve tokene kao `PurchasedTourDto`, pa bi se kupljena potraga pojavila na listi „kupljenih tura”. Nije jasno da li je to namerno.
4. Ni `Discount` ni `Coupon` ne isključuju pakete, a nijedan test to ne pokriva. Treba odlučiti da li je popust ili kupon na paket dozvoljen.
5. Paket nema svoj token; pri kupovini se prave tokeni za njegove proizvode, pa se ugovor uvek pita za turu ili potragu.

Besplatna potraga i besplatan paket su ⊘: za besplatnu potragu Games ne pravi proizvod u
Payment-u (`price is null` znači da se može igrati), a paket mora imati cenu veću od nule.

#### Problemi, po ozbiljnosti

**1. Ugovor `HasPurchasedAsync` testiran je samo sa turama**
- *Lokacija:* `PurchasingQueryTests.cs:20` i `:32`. Games ga zove za potrage u `TreasureHuntPlayingService.cs:215` i `TreasureHuntBrowsingQueries.cs:46`.
- *Posledica:* ako neko suzi upit samo na ture, kupac plaćene potrage ne može da je igra, a svi Payment testovi ostaju zeleni.
- *Predlog:* test sa postojećim početnim podatkom `PurchaseTokenSeed.GalleriesHuntPurchasedBy...`. Ugovor nosi ime `tourId`; preimenovanje menja javni `Contracts` i dogovara se sa timom za Games.

**2. Test plaćanja potrage ne proverava naplatu**
- *Lokacija:* `ShoppingCommandTests.cs:320`.
- *Posledica:* greška u naplati koja pogađa samo potrage prošla bi neprimećeno (detaljno dokazano u odeljku 3).
- *Predlog:* proveriti tačan novi balans i transakciju potrage, kao test za ture na `:225`.

**3. Granica cene paketa je testirana samo sa strane odbijanja**
- *Lokacija:* `BundleTests.cs` testira 0, zbir i zbir+1. Pravilo je u `Bundle.cs:167`.
- *Posledica:* pooštravanje pravila (kvar 3) ne obara nijedan test.
- *Predlog:* test u kom cena „zbir − 1” uspeva.

**4. Kod potrage nisu pokriveni popust, kupon i zarada autora**
- *Lokacija:* nijedan test u `Discounting/`, `CouponCreating/`, `CheckoutBenefitsTests.cs` i `EarningsTracking/` ne pominje potragu.
- *Posledica:* izračunavanje cene danas ne zavisi od vrste proizvoda, pa je rizik umeren; prvi kod koji počne da razlikuje vrste nema mrežu ispod sebe.
- *Predlog:* jedan integracioni test u kom se potraga plaća sa kuponom, uz proveru zarade autora.

**5. Neka pravila nisu jasno definisana**
- *Lokacija:* popust i kupon na paket; potrage na listi „kupljenih tura” (`PurchaseTokenReadRepository.cs:24`).
- *Posledica:* ne zna se šta bi test trebalo da tvrdi.
- *Predlog:* da tim prvo donese odluku, pa tek onda test. Lista kupljenih tura je odgovor ka klijentu, pa njena izmena menja i tipove na frontendu.

Usput nije nađeno ništa ozbiljno iz preskočenih kriterijuma.

---

## 3. Problem 2: kvar koji pogađa samo potragu

### Poruka

> Hoću da se fokusiramo na problem 2: test plaćanja potrage ne proverava naplatu.
>
> Imam jednu zamerku. Kvar 1 je pogodio sve korpe sa jednom stavkom i oborio 3 druga testa, pa ne dokazuje da bi greška koja pogađa samo potrage prošla neprimećeno. Proveri to ovako:
>
> 1. Privremeno ubaci kvar zbog kog se samo potraga ne naplaćuje, dok se ture i paketi naplaćuju normalno. Pokreni sve Payment testove i zabeleži rezultat.
> 2. Dok je kvar aktivan, privremeno dopuni test potrage proverom tačnog novog balansa i transakcije. Pokreni ga i pokaži da li sada pada.
> 3. Ukloni kvar i potvrdi da dopunjeni test prolazi na ispravnom kodu.
> 4. Vrati sve izmene, potvrdi sa git status, a kod dopunjenog testa ispiši ovde.
>
> Zatim mi jednostavno objasni:
> - kako teče plaćanje potrage kroz kod, od zahteva do skidanja EC,
> - šta postojeći test proverava, a šta propušta,
> - zašto je bolje proveriti tačan balans nego samo da se balans promenio.
>
> Da li je bolje dopuniti postojeći test ili napraviti poseban samo za naplatu? Koje su prednosti i mane, i šta preporučuješ za ovaj modul?

### Odgovor

Zamerka je bila opravdana, a rezultat je potvrdio sumnju: kad se ne naplaćuje **samo
potraga**, svih 399 testova prolazi. Dopunjeni test istu grešku hvata.

#### Rezultat provere

| Korak | Stanje koda | Rezultat |
|---|---|---|
| 1 | Kvar: stavke koje Games prepozna kao potragu ne terete novčanik | **399/399 prolazi**, greška neprimećena |
| 2 | Isti kvar + dopunjeni test | Dopunjeni test **pada**: `Expected storedWallet.Balance to be 410, but found 500` |
| 3 | Ispravan kod + dopunjeni test | 399/399 prolazi |
| 4 | Sve vraćeno | `git status`: *nothing to commit, working tree clean* |

#### Privremeni kvar

U `ShoppingService.cs` (`CheckoutAsync`), umesto `wallet.Purchase(calculation.WalletItems, now);`
([`kvar-samo-potraga.patch`](prateci-materijal/kvar-samo-potraga.patch)):

```csharp
var huntIds = (await _gamesApi.GetStartLocationsAsync(entityIds)).Keys;
wallet.Purchase(calculation.WalletItems.Where(item => !huntIds.Contains(item.EntityId)).ToList(), now);
```

Games ugovor nema metodu „da li je ovo potraga”, ali `GetStartLocationsAsync` vraća samo
ID-jeve koje Games prepoznaje kao potrage, pa kvar preskače naplatu baš za njih. Da kvar
zaista pogađa potragu iz testa, potvrdio je korak 2.

#### Dopunjeni test

Dodate su četiri linije (`seededWallet` i poslednje tri provere). Ovako je test pokrenut u
koracima 2 i 3, pod starim imenom. Predloženo rešenje, sa novim imenom, je u odeljku 4 i u
[`dopuna-testa-potrage.patch`](prateci-materijal/dopuna-testa-potrage.patch).

```csharp
[Fact]
public async Task Tourist_pays_a_published_paid_treasure_hunt_and_gets_a_token_and_a_purchase_record_and_an_empty_cart()
{
    var seededCart = ShoppingCartSeed.BuyersCartWithPublishedHunt;
    var seededWallet = WalletSeed.BuyersWalletWithPublishedHuntInCart;
    var product = ProductSeed.PaidPublishedHunt;
    var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");
    using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
    var purchaseCountBefore = arrangeContext.Purchases.Count(purchase => purchase.TouristId == seededCart.TouristId);

    var response = await client.PostAsJsonAsync(
        "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, product.Price.Value));

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    using var assertContext = Factory.CreateContext<PaymentDbContext>();
    assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items.Should().BeEmpty();
    assertContext.PurchaseTokens
        .Where(token => token.TouristId == seededCart.TouristId)
        .Select(token => token.EntityId)
        .Should().BeEquivalentTo([product.EntityId]);
    assertContext.Purchases.Count(purchase => purchase.TouristId == seededCart.TouristId).Should().Be(purchaseCountBefore + 1);
    var storedWallet = assertContext.Wallets.Single(wallet => wallet.Id == seededWallet.Id);
    storedWallet.Balance.Should().Be(seededWallet.Balance - product.Price.Value);
    storedWallet.Transactions
        .Where(transaction => transaction.Type == TransactionType.Purchase)
        .Select(transaction => new { transaction.EntityId, Amount = transaction.Amount.Value })
        .Should().BeEquivalentTo([new { EntityId = (Guid?)product.EntityId, Amount = product.Price.Value }]);
}
```

#### Kako teče plaćanje potrage

1. **Zahtev:** `POST /api/payment/cart/checkout` šalje iznos koji je kupac video na ekranu. Kontroler poziva `ShoppingService.CheckoutAsync`.
2. **Učitavanje:** servis učitava korpu, proizvode i aktivne popuste i računa trenutnu cenu svake stavke.
3. **Dostupnost:** Payment pita Exploration za ture, a Games za potrage, da li je nešto postalo nedostupno (`ShoppingService.cs:254`). **Ovo je jedini korak u kom Payment uopšte zna da je stavka potraga.** Za ostatak plaćanja potraga je običan proizvod.
4. **Provera korpe:** `cart.Checkout(...)` odbija praznu korpu, nedostupnu stavku i iznos koji se razlikuje od prikazanog.
5. **Pogodnosti:** `BenefitCalculator` primenjuje kupon i poklon karticu i vraća `WalletItems`, stavke koje treba platiti u EC.
6. **Skidanje EC:** `wallet.Purchase(...)` (`Wallet.cs:34`) proverava da li ima dovoljno EC, dodaje po jednu transakciju za svaku stavku i radi `Balance -= total`.
7. **Ostalo:** evidencija kupovine, zarada autora i `PurchaseToken` za potragu. Na kraju se sve snima jednim `SaveChangesAsync`.

#### Šta postojeći test proverava, a šta propušta

- **Proverava:** odgovor 200, praznu korpu, token za potragu i da je broj kupovina veći za jedan.
- **Propušta:** sve iz koraka 6, dakle balans i transakciju. Ne proverava ni iznos u evidenciji kupovine, samo da je nastala. Test opisuje „kupac je *dobio* potragu”, a ne „kupac je *platio* potragu”.

#### Zašto tačan balans, a ne samo „balans se promenio”

Provera tipa `Balance.Should().BeLessThan(500)` prošla bi i kad je naplaćen **pogrešan
iznos**: puna cena umesto cene sa popustom, dvostruka naplata ili cena druge stavke. Tačan
balans `seededWallet.Balance - product.Price.Value` hvata svaku od njih, a pošto se računa
iz početnih podataka, a ne piše kao broj `410`, ne puca kad neko promeni cenu u seed-u.
Transakcija je posebna provera: balans može biti tačan, a da transakcija fali ili nosi
pogrešan proizvod, a upit „moje kupovine” čita baš transakcije.

#### Dopuniti postojeći test ili napraviti poseban?

Van baze znanja: za ovaj kompromis nije sigurno da ga pokriva neka lekcija; preporuka se oslanja i na pravila iz `backend/AGENTS.md`.

| | Dopuna postojećeg | Poseban test za naplatu |
|---|---|---|
| **Prednosti** | Jedan zahtev, sve posledice provereno na jednom mestu. Isti obrazac kao test plaćanja tura (`:225`). Nema dupliranog dela za pripremu i poziva. | Kratko ime koje tačno kaže šta puca. Kad padne, odmah se vidi da je problem naplata. |
| **Mane** | Duže ime i duži test. Prva neuspela provera zaustavlja test, pa se ostale ne vide u istom pokretanju. | Isti seed i isti HTTP zahtev ponovljeni u dva testa. Jedan uspešan zahtev razbijen na više testova, što otvara put istoj rupi. Još jedan spori integracioni test. |

**Preporuka: dopuniti postojeći test** i promeniti mu ime. Pravila modula kažu da uspešna
komanda mora proveriti *upisane posledice*, a skidanje EC je glavna posledica plaćanja.

---

## 4. Odluka

> Slažem se sa preporukom: rešenje je dopuna postojećeg testa sa novim imenom, jer je skidanje EC glavna posledica plaćanja i treba da se proveri zajedno sa ostalim posledicama istog zahteva. PR ne pravimo, rešenje ostaje samo opisano u analizi.

Predloženo rešenje je
[`prateci-materijal/dopuna-testa-potrage.patch`](prateci-materijal/dopuna-testa-potrage.patch):
test iz odeljka 3 sa novim imenom

```
Tourist_pays_a_published_paid_treasure_hunt_which_lowers_the_balance_by_its_price_and_gets_a_token_a_purchase_record_and_an_empty_cart
```

Pod novim imenom pokrenut je na ispravnom kodu i prolazi. Nije primenjen na kod u
repozitorijumu.

## Otvoreno

Problemi 1, 3, 4 i 5 iz odeljka 2 nisu rešavani u ovoj analizi.
