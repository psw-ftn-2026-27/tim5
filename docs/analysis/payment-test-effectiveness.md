# Analiza efektivnosti testova Payment modula

Ovaj dokument beleži razgovor o kriterijumima analize i kontrolisanoj mutation probi kuponskog popusta. Sačuvani su korisnički zahtevi, odgovori i opaženi rezultati. Testovi nisu menjani trajno.

## Razgovor

### Zahtev 1 — kriterijumi analize

```text
Želim da sprovedem analizu efektivnosti automatskih
testova u Payment modulu, sa fokusom na kupone,
poklon kartice i checkout.

Zanima me da li postojeći testovi stvarno štite
od regresija ili samo povećavaju code coverage.

Pre analize mi objasni koje konkretne kriterijume
treba uzeti u obzir i kako možemo dokazati da
postojeći testovi propuštaju greške.

Daj mi konkretne primere iz našeg projekta,
bez previše teorije.

Za sada ne menjaj kod, ne kreiraj grane
i ne radi commit ni push.
```

### Odgovor 1

Za analizu bih gledao da li testovi proveravaju **pravila i posledice koje korisnik vidi**, a ne samo da li se kod izvršio. Uputstva za backend već postavljaju isti kriterijum: zadržati test ako bi ga verovatna promena ponašanja oborila.

Konkretno, za kupone, poklon kartice i checkout proverio bih:

- **Granice pravila:** procenat kupona 0/100/101, važenje na dan isteka, poklon kartica tačno na isteku, minimalni i maksimalni iznos.
- **Pravilnu primenu:** kupon za proizvod popusta samo taj proizvod; kupon vlasnika bira odgovarajuću stavku; poklon kartica troši iznos kroz stavke bez negativnog ukupnog iznosa.
- **Kombinacije:** kupon pre poklon kartice, popusti na cene, više stavki i kartica koja pokriva deo ukupnog iznosa.
- **Posledice checkouta:** ukupna naplata, stanje novčanika, iskorišćena kartica, kupljeni proizvodi i sačuvani iznosi.
- **Odbijanja bez delimične izmene:** nevažeći kupon ili tuđa/istekla kartica ne smeju promeniti korpu, novčanik, kupovinu ili tokene.
- **Osetljivost na regresiju:** da li bi test pao ako se promeni granica, izostavi odbijanje ili pogrešno izračuna iznos? Sam prolazak kroz liniju koda nije dokaz zaštite.

Greške koje testovi propuštaju možemo dokazivati tako što za svako pravilo smislimo malu, realističnu izmenu ponašanja — na primer, primeniti kupon na pogrešnu stavku ili ne ograničiti vrednost poklon kartice na preostali iznos — pa proverimo da li postojeći test pada. U formalnom mutation testu alat pravi takve izmene; **mutant koji preživi** pokazuje da ga trenutni testovi nisu otkrili. To bi bio dokaz samo za konkretnu izmenu, ne dokaz da su testovi generalno loši. Još nisam pokretao takvu proveru.

Već postoje dobri primeri zaštite: `CheckoutBenefitsTests` proverava da preview ne menja sačuvano stanje i da checkout uz kupon i karticu naplati samo preostali iznos, uz proveru kupovine, novčanika, kartice i korpe. Tu su i testovi za odbijanje nevažećeg kupona i tuđe ili istekle kartice. `BenefitCalculatorTests` pokriva izbor najskuplje stavke za kupon vlasnika, primenu kupona na određeni proizvod i slučaj kada velika poklon kartica ne spušta ukupnu cenu ispod nule.

Ipak, iz samog koda testova vide se konkretna mesta gde treba tražiti moguće rupe:

- Test velike poklon kartice proverava slučaj u kom kartica pokriva ceo račun. Ne vidim u prikazanim testovima direktnu proveru **delimičnog pokrića preko više stavki**: koliko se skine sa svake stavke i da li preostali iznos naplate novčaniku ostaje tačan.
- Test kupona za proizvod proverava popust i ukupan iznos, ali ne proverava cenu **svake stavke** nakon obračuna. Pogrešna raspodela popusta mogla bi ostaviti isti zbir.
- Test kupona vlasnika koristi `BeEquivalentTo` za niz cena novčanika; time se proverava skup cena, ali ne nužno da je svaka cena vezana za odgovarajući proizvod. To je korisno mesto za probni mutant koji zameni popust na pogrešnu stavku.

Ovo su **kandidati za proveru**, ne potvrđeni propusti: treba pokušati odgovarajuće izmene i videti da li testovi padaju. Nisam menjao kod niti pokretao testove.

### Zahtev 2 — detaljna analiza tri potencijalna problema

```text
Slažem se sa predloženim kriterijumima.

Sada sprovedi detaljnu analizu postojećih Payment
testova, posebno BenefitCalculatorTests i
CheckoutBenefitsTests.

Fokusiraj se na tri potencijalna problema:
1. Delimično pokriće poklon karticom preko više stavki.
2. Pogrešna raspodela popusta kupona po proizvodima,
   uz isti ukupan iznos.
3. Pogrešno povezivanje cena sa proizvodima nakon
   primene kupona.

Za svaki problem navedi konkretan kod, postojeći test,
moguću regresiju i predlog dodatnog testa.

Razdvoji potvrđene probleme od pretpostavki.

Predloži najpogodniji problem za kontrolisanu
mutation probu i objasni zašto.

Za sada ne menjaj kod, ne radi commit ni push.
```

### Odgovor 2

## Potvrđeno u kodu

`BenefitCalculator` pravi niz cena u istom redosledu kao stavke korpe, primenjuje kupon na indeks koji vrati `FindTargetItem`, zatim pre poklon kartice čuva cenu po ID-u proizvoda. Poklon karticu raspoređuje redom kroz niz cena. Na kraju pravi `PurchaseItem` tako što ponovo povezuje cenu i stavku preko istog indeksa. To se vidi u `backend/Modules/Payment/Payment.Domain/ShoppingCarts/BenefitCalculator.cs`.

### 1. Delimično pokriće poklon karticom preko više stavki

**Postojeća zaštita:** `BenefitCalculatorTests` proverava karticu od 500 EC za stavku od 100 EC: iznos popusta je ograničen na 100, ukupno je 0 i nema wallet stavki. `CheckoutBenefitsTests` proverava naplatu uz karticu od 100 EC, ali ne pokazuje da li se pokriće raspodelilo preko više proizvoda.

**Potvrđena rupa u test pokriću:** nijedan od ta dva testa ne proverava delimično raspoređivanje poklon kartice preko granice između dve stavke. U `ApplyGiftCard` to se dešava kada prvi proizvod potroši samo deo iznosa kartice, a petlja nastavi na sledeći proizvod.

**Moguća regresija:** kod primeni ceo preostali iznos samo na prvu stavku ili ne nastavi na sledeću. Test sa jednom stavkom i karticom koja pokriva ceo račun i dalje može proći.

**Predlog testa:** unit test sa, recimo, cenama 60, 80 i 40 EC i karticom od 100 EC. Očekivane cene posle pokrića su 0, 40 i 40 EC; popust je 100 EC, ukupno 80 EC. Proveriti rezultat **po ID-u proizvoda**, ne samo zbir i skup cena.

### 2. Pogrešna raspodela popusta kupona uz isti ukupan iznos

**Postojeća zaštita:** test `An_owner_coupon_discounts_the_most_expensive_owned_item_and_floors_the_discount` proverava cene stavki kroz `WalletItems`, iako koristi `BeEquivalentTo`, koje ignoriše redosled. U tom konkretnom primeru pogrešno umanjenje prve stavke umesto najskuplje bi dalo drugi skup cena, pa test to открива.

Slabija provera је `A_product_coupon_only_discounts_its_product`: за производ од 200 EC и други од 300 EC очекује попуст 100 EC и укупан износ 400 EC. Не проверава цену сваког производа. Ако би се 100 EC одузело од погрешног производа, резултат 200 + 200 и даље задовољава те две асерције.

**Потврђена рупа у тој провери:** тест за производски купон не потврђује расподелу по производима, иако други тест покрива посебно правило купона власника.

**Могућа регресија:** у грани за купон одређеног производа систем израчуна попуст за циљни производ, али га одузме од друге ставке. Укупан износ и `CouponDiscount` могу остати тачни.

**Предлог теста:** у постојећем тесту за производски купон проверити `WalletItems` као парове `{EntityId, Price}`: циљни производ 100 EC, други 300 EC. Тако тест непосредно доказује и укупан обрачун и ком производу је попуст примењен.

### 3. Погрешно повезивање цена са производима после купона

**Постојећа заштита:** `PricesBeforeGiftCard` се прави из `items` и `adjustedPrices` по индексу, а затим се цена записује под `EntityId`. Постоји и одговарајући тест у `backend/Modules/Payment/Payment.Tests/Unit/EarningEntries/EarningsSplitterTests.cs`: `A_discount_and_a_coupon_lower_only_the_item_they_apply_to` проверава за два производа да је купонска цена повезана са купонским производом. То је стварна постојећа заштита овог правила на путу од калкулације до earning entries.

Интеграциони тест `Paying_with_a_gift_card_stores_each_earning_entry_at_its_price_before_the_gift_card_with_a_commission_of_twenty` проверава earning entries по ID-у производа, али нема купон. Насупрот томе, checkout тест са купоном и картицом проверава износе куповине у целини, не цене по производу.

**Закључак:** није потврђено да тестови уопште пропуштају погрешно повезивање после купона; постоји unit тест који га покрива. Потенцијална празнина је комбинација купона и поклон картице на више производа: та комбинација није проверена кроз earning entries у интеграционом checkout тесту.

**Могућа регресија:** цене се после купона помере или повежу са погрешним ID-ом, па укупан попуст и износ куповине остану исправни, али се цена пре поклон картице запише уз погрешан производ. Постојећи earnings splitter unit тест би вероватно ухватио општу грешку у мапирању купона; остаје претпоставка да би се нека регресија јавила само када су присутне и поклона картица и више ставки.

**Предлог теста:** проширити checkout интеграциони случај са купоном и поклоном картицом тако да провери `EarningEntries` по `ProductId` и `PaidPrice`. Очекујте да `PaidPrice` буде цена после купона, пре поклона картице, за сваки производ посебно.

## Предлог контролисане mutation пробе

Најпогоднија је **погрешна расподела у грани купона за одређени производ**. Намерно промените ту грану тако да се износ купона одузме од друге ставке, а затим покрените тест `A_product_coupon_only_discounts_its_product`.

То је јасна, локална промена са предвидљивим резултатом: тренутни тест би могао да прође јер проверава попуст и збир, али не проверу цена по производу. Ако прође, добили смо конкретан доказ да је тај тест слаб баш за расподелу, и нова асерција по `EntityId` би то поправила. Ова проба је једноставнија за тумачење од мутације покрића поклоном картицом, где постојећи обрачун садржи и редоследну расподелу.

Ово су налази из прегледа кода и асерција; mutation пробу нисам извршио, а код нисам мењао.

### Zahtev 3 — pokretanje testova i kontrolisana mutacija

```text
Želim da se fokusiramo na drugi problem,
pogrešnu raspodelu popusta kupona za određeni proizvod.

Prvo pokreni postojeće Payment testove da utvrdiš
početno stanje.

Zatim izvedi kontrolisanu mutation probu tako što
ćeš privremeno promeniti BenefitCalculator da
izračunati popust za određeni proizvod oduzme
od pogrešne stavke.

Pokreni ciljani test i kompletan skup Payment testova.
Zabeleži koji testovi prolaze, a koji padaju.

Objasni mi konkretno zašto postojeće asercije
otkrivaju ili propuštaju ovu grešku i kako bi izgledao
unapređen test koji proverava cenu po EntityId-u.

Ako je izvodljivo, privremeno dodaj predloženu aserciju
i proveri da li ona otkriva namernu grešku.

Pre izmene proveri da je radno stablo čisto.
Po završetku obavezno vrati sve privremene izmene
i proveri git status.

Ne radi commit, push niti trajne izmene aplikacionog koda.
Ne izmišljaj rezultate testiranja.
```

### Odgovor 3 — sprovedena proba

## Rezultati

Radno stablo je bilo čisto pre početka. Po završetku sam vratio oba privremeno izmenjena fajla; završni `git status --short` je prazan, a `git diff` za ta dva fajla nema razlika.

| Provera | Rezultat |
|---|---:|
| Početni ciljani test `A_product_coupon_only_discounts_its_product` | Prošao, 1/1 |
| Početni ceo Payment skup | Prošao, 390/390 |
| Ciljani test sa mutacijom, postojeće asercije | Prošao, 1/1 |
| Ceo Payment skup sa mutacijom | 389 prošlo, 1 pao |
| Ciljani test sa mutacijom i privremenom asercijom po `EntityId` | Pao, kako je očekivano |

## Šta je mutacija promenila

Privremeno sam izmenio `BenefitCalculator.cs`: za kupon vezan za određeni proizvod izračunao se popust nad ciljnim proizvodom, ali se iznos oduzimao od sledeće stavke. Ukupan popust i ukupna cena ostali su isti.

U ciljanom testu ciljni proizvod košta 200 EC, drugi 300 EC, a popust je 50%. Ispravne cene su 100 i 300 EC. Mutacija daje 200 i 200 EC. Obe varijante imaju popust 100 EC i zbir 400 EC.

Zato postojeće asercije u `A_product_coupon_only_discounts_its_product` — `CouponDiscount.Should().Be(100)` i `Total.Should().Be(400)` — nisu oborile mutaciju. One proveravaju iznose, ali ne i kom proizvodu pripada popust.

## Zašto je pao ceo skup

Jedini pad bio je u `EarningsSplitterTests.A_discount_and_a_coupon_lower_only_the_item_they_apply_to` u `EarningsSplitterTests.cs`.

Taj test proverava rezultate uparene sa `ProductId`. За производ са попустом очекује `PaidPrice` 140 и без купона; за производ са купоном очекује `PaidPrice` 50 и ID купона. Муtација је дала 90 и купон за први производ, па 100 и без купона за други. Дакле, постојећи скуп има заштиту од ове регресије низводно у обрачуну зараде, иако циљани тест калкулатора пропушта исту грешку.

## Provera predložene asercije

Privremeno sam dodao proveru cena po paru `(EntityId, Price)` u ciljani test. Ona je pala uz konkretno neslaganje:

- očekivano: ciljni proizvod 100 EC, drugi proizvod 300 EC
- dobijeno: oba proizvoda 200 EC

Ovakva asercija bi direktno zaštitila pravilo da kupon umanjuje cenu pravog proizvoda. I izmena calculator-a i privremena asercija su vraćene; nema trajnih izmena aplikacionog koda ni testova.

### Zahtev 4 — koristi unapređenog testa i ograničenja

```text
Razumem da kompletan skup testova ipak otkriva
ovu regresiju kroz EarningsSplitterTests.

Objasni mi zašto je uprkos tome korisno unaprediti
ciljani BenefitCalculator test.

Prikaži konkretan primer postojeće i unapređene
asercije i objasni razliku.

Objasni i ograničenja sprovedene analize, odnosno
šta na osnovu jednog mutanta možemo zaključiti,
a šta ne možemo.

Na kraju proceni složenost i vreme potrebno
za trajno unapređenje testova.

Ne menjaj kod.
```

### Odgovor 4

Unapređenje ciljanog `BenefitCalculator` testa i dalje je korisno zato što taj test proverava pravilo na mestu gde se obračun obavlja. Trenutno grešku otkrije tek `EarningsSplitterTests`, nizvodno. Ako se promeni tok obračuna zarade ili se pojavi drugi pozivalac `BenefitCalculator`, ciljano pravilo i dalje neće biti neposredno zaštićeno.

**Postojeća asercija:**

```csharp
calculation.CouponDiscount.Should().Be(100);
calculation.Total.Should().Be(400);
```

Obе проверe пролазе и када се погрешном производу скине 100 EC: у оба случаја попуст је 100, а укупан износ 400.

**Unapređena asercija:**

```csharp
calculation.WalletItems
    .Select(item => (item.EntityId, item.Price.Value))
    .Should().BeEquivalentTo([(productId, 100), (otherProductId, 300)]);
```

Ona proverava vezu između proizvoda i njegove cene. U našoj mutation probi je pala jer je dobila 200/200 umesto 100/300. Postojeće asercije i dalje imaju vrednost: popust i ukupan iznos treba proveravati zajedno sa cenama po proizvodu.

### Šta pokazuje jedan mutant

Ova proba pokazuje da:

- ciljani `BenefitCalculator` test, u svom postojećem obliku, propušta baš mutaciju koju smo napravili;
- ceo Payment skup je otkriva kroz `EarningsSplitterTests`;
- predložena provera po `EntityId` otkriva grešku direktno u ciljanom testu.

Ne pokazuje koliko drugih grešaka testovi propuštaju, niti da su svi kuponski slučajevi dobro pokriveni. Nismo isprobali друге врсте мутација — на пример, попуст на погрешан производ у случају купона власника, више производа са истом ценом или граничне вредности. Није то ни процена укупног квалитета Payment тестова; то је резултат једне конкретне контролисане измене.

### Složenost i vreme

Trajno unapređenje je malo: sačuvati ID drugog proizvoda u postojećem testu i dodati aserciju koja upoređuje parove ID–cena. Procena je oko **5–10 minuta**, uključujući ponovno pokretanje ciljanog testa. Kod nije menjan.

## Napomene o izvršavanju

- Pre početnog testa `git status --short` nije pokazao izmene; aktivna grana je bila `development`.
- Prvi pokušaj `dotnet test` u sandboxu nije stigao do izvršavanja testova zbog .NET CLI registry telemetry greške. Sa isključenim telemetry-jem sandbox i dalje nije vratio test rezultat; odobreno izvršavanje van sandboxa je omogućilo pokretanje testova.
- Početni kompletan Payment skup završio je sa 390 prolaza i 0 padova za 2 min 59 s.
- Mutacija je bila privremena i usmerena na kupon sa `ProductId`: iznos je oduzet od sledeće stavke (`(targetIndex + 1) % adjustedPrices.Length`).
- Sa mutacijom, ciljani `BenefitCalculatorTests.A_product_coupon_only_discounts_its_product` prošao je 1/1. Kompletan skup imao je 389 prolaza i 1 pad za 2 min 48 s: `EarningsSplitterTests.A_discount_and_a_coupon_lower_only_the_item_they_apply_to`.
- Privremena asercija po paru `(EntityId, Price)` u ciljanom testu pala je: očekivane cene 100/300 EC, dobijene 200/200 EC.
- Vraćanje privremenih fajlova je prvo bilo blokirano pisanjem `.git/index` u sandboxu. Odobreno `git restore` je uspešno vratilo fajlove; završni status je bio čist.
