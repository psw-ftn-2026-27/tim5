# Analiza kvaliteta testova: kupovina u modulu Payment

Razgovor studenta Varaja55 i Claude Code alata (model Opus 5.6), 30.12.2026.

Poruke su prenete doslovno. Izostavljeni su pozivi alata, kratke poruke o napretku i završni zahtev da se razgovor sačuva; naslovi u odgovorima su spušteni za dva nivoa. Analiza je rađena nad revizijom `73b1938`. Skripte, rezultati i predlozi izmena su u direktorijumu [prateci-materijal](prateci-materijal/README.md).

## Student

Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.

Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.

## Claude

Pitanje koje vodi celu analizu je: **ako neko sutra pokvari ovo ponašanje, da li će neki test pasti?** „Analiziraj kvalitet“ je preširoko jer me vuče ka onome što se lako vidi: imenima, formatu i procentu pokrivenosti. Zato bih analizu podelio na četiri konkretna pitanja, poređana po važnosti.

##### 1. Da li testovi hvataju namerno ubačenu grešku?
*Van baze znanja:* ovo je mutaciono testiranje. U kod se ubaci mala greška (`>` postane `>=`, obriše se provera ili izostavi čuvanje) i pokrenu se testovi. Ako svi prođu, taj red je pokriven, ali nije zaštićen. To je **najdirektniji dokaz** za tvoje pitanje, dok je ostalo procena na osnovu čitanja koda.

##### 2. Da li provere mogu da propuste grešku?
Tražio bih testove koji prolaze i kada je kod pogrešan:
- **Odbijanje iz pogrešnog razloga.** Testovi domena često proveravaju samo `Throw<DomainException>()`. Ako objekat prekrši neko drugo pravilo, test prolazi iako ne proverava ono što mu piše u imenu. Pošto po konvenciji ne proveravamo tekst poruke, na ovo treba posebno paziti.
- **Nepotpun ishod.** Komanda vrati 204, a test ne proveri šta je upisano u bazu. Slično tome, kod odbijanja ne proveri da ništa nije upisano.
- **Slaba očekivanja.** Upit se proverava nad podacima u kojima bi i pogrešan filter dao isti rezultat.

##### 3. Šta važno nije testirano?
Ovde se kreće od **poslovnih pravila, a ne od testova**. Izlistaju se pravila agregata i domenskih servisa, pa se za svako traži test. Najveći rizik nose:
- granične vrednosti (ako se odbijaju 59 i 181, da li se prihvataju 60 i 180?)
- nedozvoljeni prelazi stanja
- pristup tuđim podacima
- novac i rokovi
- saradnja između modula

Pokrivenost je ovde korisna samo u jednom smeru: nepokriven red sigurno nije testiran, a pokriven možda jeste.

##### 4. Koliko testovi koštaju?
- **Lažne uzbune:** test pada posle refaktorisanja iako ponašanje i dalje radi.
- **Balast:** test trivijalnog koda ili pravilo koje se bez potrebe proverava na više nivoa. Ovo je najbliže „nabijanju“ pokrivenosti.
- **Nestabilnost** (*van baze znanja*): rezultat zavisi od trenutnog vremena ili redosleda izvršavanja.

#### Šta ne bih koristio kao merilo
To su ukupan procenat pokrivenosti, broj testova i broj provera po testu. Stil i imenovanje bih gledao samo ako skrivaju šta test proverava.

#### Kako bih to primenio ovde
Na serveru ima oko 1.300 test metoda, pa bi površan pregled svih dao uopštene zaključke. Klijent ima samo jednu test datoteku, pa tu nema šta da se ocenjuje. To bih samo zabeležio kao rizik.

1. Izaberemo 3–4 rizične celine, na primer kupovinu u Payment, igranje potrage u Games i izvođenje ture u Exploration.
2. Za svaku napravim spisak pravila i povežem ih sa testovima (pitanje 3).
3. Pročitam te testove i zabeležim sumnjive provere (pitanja 2 i 4).
4. Sumnje proverim ubacivanjem 10–15 grešaka po celini u odvojenoj kopiji koda (pitanje 1). Radio bih to ručno, jer bi alat kao što je Stryker.NET bio nova zavisnost, o kojoj odlučuje platformski tim.

Svaki nalaz bi imao isti oblik: **pravilo → greška koja prolazi neprimećeno → test koji nedostaje ili ne valja → ozbiljnost**. Na kraju bi za svaku celinu dobio i odnos uhvaćenih i ubačenih grešaka. Pošto greške biram ja, to je pokazatelj, a ne precizna mera.

Za osnovu pročitaj `docs/knowledge-base/testovi/2-aspekti-kvaliteta-testa.md`, a za to šta uopšte zaslužuje test `3-mapa-testiranja-serverskih-komponenti.md`.

Koje celine su ti najvažnije? Ako nemaš jasan izbor, počeo bih od **kupovine u Payment**, jer su tu greške najskuplje i zavisi od drugih modula.

## Student

moze

## Claude

**Testovi za kupovinu nisu prazno nabijanje pokrivenosti, ali štite manje nego što brojka kaže.** Pokrivenost je 98,1%, a testovi su uhvatili samo **8 od 20** grešaka koje sam namerno ubacio.

Greške sam uglavnom birao tamo gde sam sumnjao na rupu, pa 8/20 nije prosek za ceo modul. Svih 12 propuštenih stvarno menja ponašanje: za svaku sam napisao test koji prolazi na ispravnom kodu, a pada kad je greška uključena.

#### Hitno: testovi će pasti 16. januara 2027.
Kuponi u `CouponSeed.cs` (linije 13, 21 i 29) imaju fiksan datum isteka, 15.1.2027. Kada sam simulirao istek, palo je 5 testova kupovine. Pošto PR provera zahteva da svi testovi prođu, to bi moglo da blokira PR-ove svim timovima. Popravka je datum računat od današnjeg, kao u `DiscountSeed`.

#### Šta testovi ne hvataju

| Pravilo | Greška koja prolazi neprimećeno | Ozbiljnost |
|---|---|---|
| Kupac plaća samo iznos koji je video | Cena poraste, a kupovina ipak prođe; testirano je samo pojeftinjenje | visoka |
| Važi provizija koju je postavio administrator | Uvek se obračuna podrazumevanih 20% | visoka |
| Zarada od paketa se deli bez ostatka | Od 200 EC evidentira se 198; svi primeri u testovima su deljivi | visoka |
| Autor zarađuje samo od otključanih proizvoda | Zarada se upiše i za turu koju kupac već ima | visoka |
| Kupon za proizvod važi samo za taj proizvod | Popust se primeni na drugi proizvod | visoka |
| Neprimenljiv kupon se odbija | Kupovina prođe bez popusta i bez poruke | srednja |
| Arhivirana tura ne može u korpu | Doda se u korpu, ali je plaćanje ipak odbija | srednja |
| Autor ne kupuje svoj proizvod | Može da ga doda u korpu | srednja |
| Evidencija za izveštaje (4 greške) | Pogrešna puna cena, cena pre kupona, veza sa popustom ili plaćena cena paketa | srednja |

#### Šta je dobro
- **Novčanik:** granice su testirane u oba smera (tačno dovoljno i 1 EC manje).
- **Odbijena plaćanja:** testovi uglavnom proveravaju da se korpa, novčanik i tokeni nisu promenili.
- **Balast:** nisam našao ozbiljan višak testova u ovom delu.

#### Zašto se ovo dešava
1. **Primeri su previše zgodni:** deljivi iznosi, podrazumevana provizija i promena cene samo u jednom smeru.
2. **Proverava se kupac, a ne autor.** Samo jedan integracioni test gleda zaradu upisanu pri plaćanju. Testovi izveštaja koriste unapred pripremljene podatke, pa ne vide ako kupovina upiše pogrešne.
3. **Pravilo je testirano, ali ne i njegovo povezivanje.** Domen odbija sopstveni proizvod, ali nijedan test ne proverava da servis prosleđuje pravog vlasnika.
4. **Ime testa obećava više nego što proverava.** `An_expired_or_inapplicable_coupon...` testira samo istekao kupon.

Istovremeno plaćanje iste korpe nisam ispitivao, a za njega nisam našao ni test. Repozitorijum nije menjan, a privremene baze su obrisane.

#### Predlog
Prvo popraviti datume kupona, pa dodati testove za pet visokih rizika. Deo njih je samo nov primer u postojećem testu. Pošto je Payment modul drugog podtima, najbolje je da im prvo pošalješ ove nalaze.

Želiš li da pripremim te izmene na posebnoj grani, ili da istu analizu prvo uradim za igranje potrage u Games?

## Student

Ne pravi izmene u repozitorijumu, ostajemo na analizi.
Za 5 visokih rizika pokaži testove koji hvataju grešku i za svaki reci
da li je to nov primer u postojećem testu ili nov test.
Kod provizije i podele zarade od paketa pokaži na kom mestu
u kodu bi greška nastala i zašto je postojeći testovi ne vide.

## Claude

Od pet testova, **jedan je nov primer u postojećem testu, a četiri su nova**. Pokrenuo sam ih u privremenoj kopiji: svi prolaze na ispravnom kodu, a svaki pada kada uključim njegovu grešku. Repozitorijum nije menjan.

#### 1. Kupac plaća samo iznos koji je video: nov primer
U `ShoppingCartTests.cs` postojeći `[Fact]` postaje `[Theory]`. Primer 140 (pojeftinjenje) već postoji, a 260 (poskupljenje) je nov.

```cs
[Theory]
[InlineData(140)]
[InlineData(260)]
public void Paying_a_cart_whose_current_total_differs_from_the_total_the_tourist_saw_is_rejected_and_the_items_stay_the_same(int currentSecondTourPrice)
{
    // ostatak testa je isti, menja se samo ova linija:
    var checkout = () => cart.Checkout([], CurrentPrices(150, currentSecondTourPrice), 350);
}
```

#### 2. Važi provizija koju je postavio administrator: nov test
**Gde bi greška nastala:** `ShoppingService.cs:215`

```cs
var commission = await _platformCommissionRepository.GetAsync() ?? PlatformCommission.CreateDefault();
```

Greška je ako se sačuvana provizija ne pročita, pa uvek važi podrazumevanih 20%.

**Zašto je postojeći testovi ne vide:**
- U početnim podacima nema sačuvane provizije, pa svako plaćanje u testovima ionako koristi 20%. Ispravan i pogrešan kod daju isti rezultat.
- Testovi u `Commissioning` proveravaju da je nova provizija upisana, ali ne i da je plaćanje koristi.
- `EarningsSplitterTests` sam prosleđuje `CreateDefault()`, pa ne prolazi kroz ovu liniju.

Potrebni su početni podaci sa promenjenom provizijom:

```cs
internal static class PlatformCommissionSeed
{
    public static readonly PlatformCommission CommissionChangedToThirtyFive = PlatformCommission.CreateDefault();

    static PlatformCommissionSeed()
    {
        CommissionChangedToThirtyFive.ChangeRate(
            new CommissionPercentage(35), new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));
    }
}

// PaymentSeed.cs
public static object[] WithChangedCommission => [.. All, PlatformCommissionSeed.CommissionChangedToThirtyFive];
```

Test ide u `CheckoutBenefitsTests.cs`:

```cs
[Fact]
public async Task Paying_after_the_administrator_changed_the_commission_stores_the_earning_entry_with_the_changed_commission()
{
    Factory.Reseed<PaymentDbContext>(PaymentSeed.WithChangedCommission);
    var cart = ShoppingCartSeed.BuyersCartWithPublishedHunt;
    var client = Factory.CreateClientFor(cart.TouristId, "explorer");

    var response = await client.PostAsJsonAsync(
        "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, ProductSeed.PaidPublishedHunt.Price.Value));

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    var purchaseId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
    using var assertContext = Factory.CreateContext<PaymentDbContext>();
    var entry = assertContext.EarningEntries.Single(entry => entry.PurchaseId == purchaseId);
    entry.Commission.Value.Should().Be(35);
    entry.AuthorShare.Should().Be(58); // 65% od 90 je 58,5, zaokruženo naniže
}
```

Proviziju ne bih dodao u `PaymentSeed.All`, jer drugi testovi računaju na to da ona nije sačuvana. `Reseed` unutar testa danas koristi samo Identity, kao opisan izuzetak u `backend/AGENTS.md`, pa bi za Payment to trebalo dogovoriti sa platformskim timom.

#### 3. Zarada od paketa se deli bez ostatka: nov test
**Gde bi greška nastala:** `EarningsSplitter.cs:53-54`

```cs
var parts = weights.Select(weight => weightSum == 0 ? 0 : amount * weight / weightSum).ToArray();
parts[0] += amount - parts.Sum();
```

Prva linija svaki deo zaokružuje naniže, a druga ostatak dodaje prvom proizvodu. Bez druge linije, 200 EC na tri jednaka proizvoda postaje 66 + 66 + 66 = 198.

**Zašto je postojeći testovi ne vide:** svi primeri su deljivi (400 na 160 + 240, 300 na 120 + 180). Ostatak je uvek 0, pa se druga linija izvrši, ali ništa ne promeni. Zato je linija pokrivena, a nije zaštićena.

Test ide u `EarningsSplitterTests.cs`:

```cs
[Fact]
public void The_EC_left_over_when_a_bundle_price_does_not_divide_evenly_goes_to_its_first_product()
{
    var firstId = Guid.NewGuid();
    var secondId = Guid.NewGuid();
    var thirdId = Guid.NewGuid();
    var bundleProducts = new List<BundleProduct>
    {
        new(firstId, "First", AuthorId, new Price(100), false, false),
        new(secondId, "Second", AuthorId, new Price(100), false, false),
        new(thirdId, "Third", AuthorId, new Price(100), false, false)
    };
    var bundle = new Bundle(AuthorId, "Bundle", new Price(200), bundleProducts);
    var calculation = new BenefitCalculator().Calculate(
        [new CheckoutItem(bundle.Id, "Bundle", 200, AuthorId)], null, null, null, BuyerId, Now);
    var soldItems = new List<SoldItem> { new(bundle.Id, AuthorId, 200, 200, null) };

    var entries = Split(soldItems, calculation, new Dictionary<Guid, IReadOnlyList<BundleProduct>> { [bundle.Id] = bundleProducts });

    entries.Select(entry => (entry.ProductId, entry.PaidPrice))
        .Should().BeEquivalentTo([(firstId, 68), (secondId, 66), (thirdId, 66)]);
}
```

#### 4. Zarada samo od otključanih proizvoda: nov test
**Gde bi greška nastala:** `ShoppingService.cs:156-158`, ako nestane filter `.Where(product => productsToUnlock.Contains(product.ProductId))`. Tada se zarada od paketa deli i na turu koju kupac već ima.

**Zašto je postojeći testovi ne vide:**
- Jedinični test sam filtrira proizvode pre poziva `Split`, pa ne proverava da to radi i servis.
- Integracioni test kupovine paketa proverava novčanik, tokene i kupljeni paket, ali ne i upisanu zaradu.

Test ide u `CheckoutBenefitsTests.cs`:

```cs
[Fact]
public async Task Buyer_owning_one_bundle_product_brings_earnings_only_for_the_product_the_bundle_unlocks()
{
    var cart = ShoppingCartSeed.CartWithBundleOfBuyerOwningOneBundleProduct;
    var loweredPrice = BundleSeed.PublishedBundleOfExplorer.Price.Value - ProductSeed.PaidTour.Price.Value;
    var client = Factory.CreateClientFor(cart.TouristId, "explorer");

    var response = await client.PostAsJsonAsync(
        "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, loweredPrice));

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    var purchaseId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
    using var assertContext = Factory.CreateContext<PaymentDbContext>();
    assertContext.EarningEntries
        .Where(entry => entry.PurchaseId == purchaseId)
        .Select(entry => new { entry.ProductId, entry.PaidPrice })
        .ToList()
        .Should().BeEquivalentTo([new { ProductId = ProductSeed.SecondPaidTour.EntityId, PaidPrice = loweredPrice }]);
}
```

#### 5. Kupon za proizvod važi samo za taj proizvod: nov test
Postojeći test ima kupon za proizvod koji **jeste** u korpi. Ovde nije, a u korpi je drugi proizvod istog autora. Test ide u `BenefitCalculatorTests.cs`:

```cs
[Fact]
public void A_product_coupon_whose_product_is_not_in_the_cart_is_reported_and_discounts_no_other_product()
{
    var coupon = new Coupon("PRODUCT1", OwnerId, Guid.NewGuid(), 50, new DateOnly(2026, 11, 17), Now);
    var items = new List<CheckoutItem> { new(Guid.NewGuid(), "Other product of the same owner", 200, OwnerId) };

    var calculation = new BenefitCalculator().Calculate(items, coupon, coupon.Code, null, CustomerId, Now);

    calculation.CouponMessage.Should().NotBeNullOrWhiteSpace();
    calculation.CouponDiscount.Should().Be(0);
    calculation.Total.Should().Be(200);
}
```

Provera poruke štiti i pravilo da se neprimenljiv kupon odbija, koje je u prethodnoj tabeli imalo srednju ozbiljnost.

#### Šta iz ovoga poneti
Kod provizije i podele zarade linija se izvršava, ali **test koristi podatke za koje ispravan i pogrešan kod daju isti rezultat**. Zato pri pregledu testa pitaj: „Da ova linija ne postoji, da li bi se očekivana vrednost promenila?“

## Student

Fokusirajmo se na podelu zarade od paketa. Pokaži kod koji deli iznos,
grešku koju si ubacio i postojeće testove. Objasni na primeru od 200 EC
kako nastaje 198 i zašto testovi to ne vide. Ne menjaj repozitorijum.

## Claude

#### Kod koji deli iznos
`EarningsSplitter.cs:50-56`; `amount` je iznos za podelu, a `weights` su pojedinačne cene proizvoda iz paketa:

```cs
private static int[] SplitProportionally(int amount, IReadOnlyList<int> weights)
{
    var weightSum = weights.Sum();
    var parts = weights.Select(weight => weightSum == 0 ? 0 : amount * weight / weightSum).ToArray();
    parts[0] += amount - parts.Sum();
    return parts;
}
```

#### Greška koju sam ubacio
U privremenoj kopiji sam isključio dodavanje ostatka, kao da je neko obrisao tu liniju:

```diff
  var parts = weights.Select(weight => weightSum == 0 ? 0 : amount * weight / weightSum).ToArray();
- parts[0] += amount - parts.Sum();
  return parts;
```

#### Kako od 200 nastaje 198
Paket košta 200 EC i ima tri proizvoda, svaki sa cenom 100. Zbir cena je 300.

| Korak | Prvi | Drugi | Treći | Zbir |
|---|---|---|---|---|
| Tačan deo: 200 × 100 / 300 | 66,67 | 66,67 | 66,67 | 200 |
| Deljenje celih brojeva u C# odbacuje decimale | 66 | 66 | 66 | **198** |
| Ispravan kod: ostatak 200 − 198 = 2 ide prvom | **68** | 66 | 66 | **200** |

Sa greškom se stane kod drugog reda. Kupac je platio 200 EC, a kao zarada je evidentirano 198. Preostala 2 EC ne dobijaju ni autor ni platforma, a sistem ne prijavljuje grešku.

#### Postojeći testovi
Dva testa u `EarningsSplitterTests.cs` proveravaju podelu paketa. Ovde su samo bitni delovi.

**Test 1** (linije 38-61): paket od 500 EC za kupca koji već ima proizvod od 100, pa se deli 400.

```cs
new(cheaperId, "Cheaper", AuthorId, new Price(200), false, false),
new(dearerId, "Dearer", AuthorId, new Price(300), false, false)
// ...
.Should().BeEquivalentTo([(cheaperId, 160, (Guid?)bundle.Id), (dearerId, 240, (Guid?)bundle.Id)]);
```

**Test 2** (linije 64-83): iste cene, paket od 400 EC i kupon od 25%. Dele se cena pre kupona (400) i plaćena cena (300).

```cs
.Should().BeEquivalentTo([(cheaperId, (int?)160, 120), (dearerId, (int?)240, 180)]);
```

#### Zašto ne vide grešku
U oba testa zbir cena je 500, a svako deljenje daje ceo broj:

| Iznos | Proizvod od 200 | Proizvod od 300 | Zbir | Ostatak |
|---|---|---|---|---|
| 400 | 400 × 200 / 500 = 160 | 400 × 300 / 500 = 240 | 400 | **0** |
| 300 | 300 × 200 / 500 = 120 | 300 × 300 / 500 = 180 | 300 | **0** |

Linija koja dodaje ostatak se izvrši, ali radi `parts[0] += 0`. Rezultat je isti i kada je obrišeš, pa testovi prolaze.

Ni integracioni test kupovine paketa ne pomaže. Kupac tu otključava samo jedan proizvod, koji dobija ceo iznos, a test uz to ne proverava zaradu.

Zato pokrivenost ovde vara: ona beleži da se linija **izvršila**, a ne da je **uticala na rezultat**. Testovi dobro štite srazmernu podelu, ali ne i pravilo da zbir delova mora biti jednak plaćenom iznosu. Za to je potreban primer sa ostatkom, kao što je 200 EC na tri jednaka proizvoda: očekuje se 68, 66 i 66, a sa greškom test dobija 66, 66 i 66 i pada.

## Student

Moja ideja: dodati test sa 200 EC na tri jednaka proizvoda (68, 66, 66)
i u testovima podele uvek proveravati da je zbir delova jednak iznosu.

1. Da li je sam zbir dovoljan, ili bi prošla i podela 200, 0, 0?
2. Da li ima smisla da ceo ostatak uvek dobije prvi proizvod?
   Od čega zavisi ko je prvi i da li je to negde propisano?
3. Koje još slučajeve pokriti: sve cene 0, prazna lista,
   prekoračenje int-a kod amount * weight?

Pokaži konačan kod testova. Ne menjaj repozitorijum.

## Claude

Tvoja ideja je dobra, uz jednu izmenu: **tri tačna iznosa (68, 66, 66) su jača provera od zbira.** Usput sam našao i pravu grešku u kodu: kod velikih iznosa `int` se prekorači i podela bude pogrešna.

#### 1. Da li je zbir dovoljan?
Nije. Podela 200, 0, 0 bi prošla, jer je zbir 200. Zbir ne vidi ni prekoračenje, jer linija sa ostatkom razliku dodeli prvom proizvodu i tako sakrije grešku.

Kada test navede tačan iznos svakog proizvoda, zbir je već proveren, pa ga ne bih dodavao u svaki test. Podelu 200, 0, 0 hvataju i postojeća dva testa.

#### 2. Da li ostatak treba da dobije prvi proizvod?
Kao jednostavno pravilo je prihvatljivo, ali ima dve slabosti:

- **Ko je prvi nije određeno.** `ProductRepository.GetByEntitiesAsync` nema `OrderBy`, pa baza ne garantuje redosled. To ne mora biti redosled iz paketa.
- **Prvi može biti besplatan proizvod.** Za cene 0, 100, 100, 100 i iznos 200, besplatni dobija 2 EC.

Uticaj je mali, jer svi proizvodi u paketu imaju istog autora. Menja se zarada po proizvodu, a zbog zaokruživanja ponekad i ukupan udeo autora. Na primer, za iznos 50 i cene 10 i 80, autor dobija 39 ili 40 EC, zavisno od redosleda.

Pravilo sam našao samo u komentaru u `EarningsSplitter.cs:49`. Commit navodi specifikaciju `payment-mesecni-obracun-zarade`, ali je nemam lokalno, pa pitaj Payment podtim.

**Preporuka:** ostatak neka dobije najskuplji proizvod, a ako ih je više, prvi po redosledu iz `bundle.ProductIds`. Test 68, 66, 66 važi i tada, ako se u njemu poštuje isti redosled.

#### 3. Koje još slučajeve pokriti?

| Slučaj | Može li da se desi? | Test |
|---|---|---|
| Sve cene 0 | Da: kupac već ima sve plaćene proizvode, a paket mu otključava samo besplatne. Iznos je tada uvek 0. | **Da.** Bez provere `weightSum == 0` kupovina bi pukla zbog deljenja nulom. |
| Prazna lista | Ne kroz kupovinu: `EnsureCanBeBought` odbija kupca koji već ima sve proizvode. | **Ne ovde.** To pravilo već ima test u `BundleTests`. |
| Prekoračenje `int`-a | Da: u domenu nisam našao gornju granicu cene. Dovoljno je da proizvod iznosa i cene pređe 2.147.483.647. | **Da, i danas pada.** |

Primer prekoračenja: paket od 90.000 EC sa dva proizvoda od po 50.000 treba da se podeli na 45.000 i 45.000, a **kod daje 87.950 i 2.050**. Popravka je mala:

```cs
(int)((long)amount * weight / weightSum)
```

Druga mogućnost je najveća dozvoljena cena, ali to je poslovna odluka. Tako velike cene su malo verovatne, pa ovo nije hitno.

#### Konačan kod
Sve ide u `EarningsSplitterTests.cs`:

```cs
[Fact]
public void The_EC_left_over_when_a_bundle_price_does_not_divide_evenly_goes_to_its_first_product()
{
    var first = CreateProduct(100);
    var second = CreateProduct(100);
    var third = CreateProduct(100);
    var bundle = new Bundle(AuthorId, "Bundle", new Price(200), [first, second, third]);

    var entries = SplitBundle(bundle, 200, [first, second, third]);

    entries.Select(entry => (entry.ProductId, entry.PaidPrice))
        .Should().BeEquivalentTo([(first.ProductId, 68), (second.ProductId, 66), (third.ProductId, 66)]);
}

[Fact]
public void A_bundle_that_unlocks_only_free_products_brings_an_entry_of_zero_EC_for_each_of_them()
{
    var owned = CreateProduct(100);
    var firstFree = CreateProduct(0);
    var secondFree = CreateProduct(0);
    var bundle = new Bundle(AuthorId, "Bundle", new Price(80), [owned, firstFree, secondFree]);
    var priceForBuyer = bundle.PriceFor([owned, firstFree, secondFree], [owned.ProductId]).FinalPrice;

    var entries = SplitBundle(bundle, priceForBuyer, [firstFree, secondFree]);

    entries.Select(entry => (entry.ProductId, entry.PaidPrice))
        .Should().BeEquivalentTo([(firstFree.ProductId, 0), (secondFree.ProductId, 0)]);
}

[Fact]
public void An_expensive_bundle_is_split_in_proportion_to_individual_prices()
{
    var first = CreateProduct(50_000);
    var second = CreateProduct(50_000);
    var bundle = new Bundle(AuthorId, "Bundle", new Price(90_000), [first, second]);

    var entries = SplitBundle(bundle, 90_000, [first, second]);

    entries.Select(entry => (entry.ProductId, entry.PaidPrice))
        .Should().BeEquivalentTo([(first.ProductId, 45_000), (second.ProductId, 45_000)]);
}

private static BundleProduct CreateProduct(int price)
{
    return new BundleProduct(Guid.NewGuid(), "Tour", AuthorId, new Price(price), false, false);
}

private static IReadOnlyList<EarningEntry> SplitBundle(Bundle bundle, int price, IReadOnlyList<BundleProduct> unlockedProducts)
{
    var calculation = new BenefitCalculator().Calculate(
        [new CheckoutItem(bundle.Id, "Bundle", price, AuthorId)], null, null, null, BuyerId, Now);
    var soldItems = new List<SoldItem> { new(bundle.Id, AuthorId, bundle.Price.Value, price, null) };

    return Split(soldItems, calculation, new Dictionary<Guid, IReadOnlyList<BundleProduct>> { [bundle.Id] = unlockedProducts });
}
```

#### Provera u privremenoj kopiji
Pokretao sam sve jedinične testove za Payment:

| Kod | Rezultat |
|---|---|
| Današnji | 190 prolazi, pada samo test za skup paket |
| Sa popravkom `long` | Svih 191 prolazi |
| Popravka, ali bez dodavanja ostatka | Pada test 68, 66, 66 |
| Popravka, ali bez provere `weightSum == 0` | Pada test sa besplatnim proizvodima |

Test za skup paket zato treba dodati **zajedno sa popravkom**, inače obara PR proveru. Druga dva mogu odmah. Repozitorijum nije menjan.
