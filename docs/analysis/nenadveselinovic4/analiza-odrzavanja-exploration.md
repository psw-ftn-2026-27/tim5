# Analiza lakoće održavanja: serverski kod modula Exploration

Zapis razgovora sa agentom (Claude Code), 30. 12. 2026, grana `development` na commitu `f5af55b`.
Analiza nije menjala kod. Jedina izmena bila je privremena (dokaz u koraku 3) i odmah je vraćena.

Prilozi:
- [`prilozi/dokaz-30-dana.patch`](prilozi/dokaz-30-dana.patch): privremena izmena kojom je dokazano da se pravilo napuštanja nalazi u četiri kopije, sa uputstvom za ponavljanje.
- [`prilozi/skica-varijanta-e.md`](prilozi/skica-varijanta-e.md): skica preporučenog rešenja (varijanta E).

Putanje u tekstu su relativne u odnosu na `backend/Modules/Exploration/`, osim gde je navedena puna putanja.

---

## 1. Šta ima smisla analizirati

### Pitanje

> Želim da sprovedemo analizu lakoće održavanja serverskog koda modula Exploration (backend/Modules/Exploration). Zanima me gde će sledeća izmena biti teška ili rizična, a ne samo koje su metrike crvene.
>
> Pre analize mi treba tvoja pomoć da razumem šta konkretno ima smisla analizirati da se to dobro sprovede. Ako ostanemo na visokom nivou, brine me da će analiza otići u pogrešnom pravcu. Daj mi dovoljno informacija da razumem, bez previše teksta. Još ne pokreći analizu i ne menjaj kod.

### Odgovor

Analiza održavanja treba da odgovori na jedno pitanje: **koliko košta i koliko je rizična sledeća izmena**. Zato ne kreće od metrika nego od izmena koje će verovatno doći. Metrike posle samo potvrđuju ili opovrgavaju ono što smo pretpostavili.

Pogledao sam samo strukturu modula (oko 190 `.cs` datoteka, četiri agregata, petnaestak grupa slučajeva korišćenja), da bi predlozi bili konkretni. Analizu nisam pokrenuo.

#### Polazna tačka: scenariji izmene

Pre svega nam treba 3 do 5 izmena koje su realne za ovaj domen. Na primer:

- ključna tačka koja traži završenu igru (Exploration pita Games kroz njegov kontrakt);
- tura koju otključava kupovina (Payment ili Exploration pita kroz `Exploration.Contracts`);
- novo stanje izvedbe ili novo pravilo napuštanja ture;
- nova statistika ili novi filter pretrage tura.

Za svaki scenario pratimo koje datoteke se menjaju, u kojim slojevima, i šta može da pukne bez upozorenja. To je jezgro analize.

#### Ose koje imaju smisla u ovom modulu

| Osa | Šta pitamo | Gde u Exploration-u |
|---|---|---|
| **Gde žive pravila** | Da li je svako pravilo na jednom mestu, u agregatu? Ili se isto pravilo ponavlja u servisu ili u upitu? | `Tour.cs`, `TourExecution.cs` (najveći domenski fajlovi), domenski servisi `TourExecutionStarter`, `TourReviewer` |
| **Rasipanje izmene** | Koliko datoteka mora da se menja kad se promeni oblik agregata? | Repozitorijumi za čitanje (`TourExecutionReadRepository`, `TourSearchReadRepository`…) projektuju agregat mimo domena, pa svaki od njih može da se zaboravi pri izmeni |
| **Javna površina** | Šta drugi moduli već koriste? Izmena tu znači pregovor sa drugim timom. | `Exploration.Contracts`, `ExplorationApi.cs` |
| **Granice grupa slučajeva korišćenja** | Da li su grupe jasno razdvojene? | U `Application` postoje parovi `TourExecution`/`TourExecutions` i `TourReviewing`/`TourReviews`. Vredi proveriti da li je to namerna podela ili je odgovornost razvučena |
| **Testovi kao sigurnosna mreža** | Da li će testovi uhvatiti grešku? Da li padaju i kad je izmena ispravna? | Veliki seedovi (`TourExecutionSeed` 234 linije) i integracioni testovi. Ako su vezani za detalje implementacije, svaka izmena agregata postaje skupa |
| **Perzistencija** | Šta izmena oblika agregata povlači u EF mapiranju i migracijama? | `Infrastructure/Persistence` |
| **Doslednost sa drugim modulima** | Da li Exploration odstupa od zajedničkog obrasca? | Odstupanje je ovde trošak održavanja, jer studenti uče poredeći module |

Lekcije koje pokrivaju ove ose:
- `1-domenski-sloj/4-agregat.md` i `5-domenski-servis.md`: gde pravilo pripada;
- `3-infrastrukturni-sloj/4-repozitorijumi.md`: repozitorijum za čitanje;
- `3-modularni-monolit/1-kontrakti.md`: javna površina;
- `testovi/2-aspekti-kvaliteta-testa.md`: otpornost testova na refaktorisanje.

Van baze znanja: istorija izmena iz git-a se često koristi kao dodatni signal. Datoteke koje se menjaju često i uz to su velike su „vruće tačke”. Datoteke koje se uvek menjaju zajedno otkrivaju skrivenu spregu koju struktura foldera ne pokazuje. Ovo je jeftino i zasnovano na stvarnim podacima, ali tim je mlad pa je istorija kratka. Vredi ga koristiti samo kao pomoćni signal.

#### Šta ne vredi analizirati

- **Same metrike** (broj linija, ciklomatska složenost): 215 linija u `Tour.cs` može biti sasvim zdrav bogat agregat.
- **Migracije i generisani kod.**
- **Stvari koje su namerno ovakve**: platformski kod, centralna registracija i struktura modula. Struktura je ista u svim modulima po pravilu projekta, pa nije nalaz.
- **Klijent**: van dometa, a i namerno je jednostavan.

#### Odluke koje su tvoje pre pokretanja

1. **Scenariji:** da li prihvataš ove sa spiska, ili imaš konkretne izmene koje tim planira?
2. **Testovi:** da li ulaze u analizu kao predmet (cena održavanja testova) ili samo kao sigurnosna mreža?
3. **Javna površina:** da li analiziramo i kako drugi moduli koriste `Exploration.Contracts`, ili samo unutrašnjost modula?
4. **Rezultat:** šta želiš da dobiješ? Npr. spisak rizičnih mesta, rangiran po verovatnoći izmene i po šteti ako se nešto propusti, svako uz scenario koji ga otkriva.

Kad odlučiš o ovome, mogu da pokrenem analizu.

---

## 2. Analiza

### Pitanje

> Odluke:
> 1. Scenariji su tri:
>    a) menja se pravilo kada se izvedba smatra napuštenom, na primer uz 24 sata bez aktivnosti dodaje se još jedan uslov;
>    b) izvedba dobija novo stanje, na primer pauzirana, koju turista sam pauzira;
>    c) dodaje se novi filter u pretragu tura.
> 2. Testovi ulaze samo kao sigurnosna mreža: da li bi neki test pao ako se jedno mesto zaboravi. Cena održavanja testova nije tema.
> 3. Samo unutrašnjost modula. Exploration.Contracts pomeni samo ako ga scenario dotakne.
> 4. Rezultat: rangirana lista od najviše 5 rizičnih mesta. Za svako navedi datoteku i liniju, scenario koji ga otkriva, koje sve datoteke moraju da se menjaju, šta bi puklo bez upozorenja, da li bi ga neki test uhvatio i predlog rešenja sa procenom truda.
>
> Najviše me zanima da li je isto pravilo napisano na više mesta. Pokreni analizu, ali ne menjaj kod. Svaku tvrdnju potkrepi mestom u kodu, a ono što nisi proverio označi kao pretpostavku.

### Tok rada

Agent je pretražio modul (bez `Migrations` i testova) po `Abandon`, `InactivityLimit`, `ResumeLimit`, `LastActivity` i `TourExecutionStatus.` i pročitao:
- `TourExecution`, `TourExecutionStarter`, `TourProgress`, `TourExecutionStatistics`, `TourReviewer`;
- `TourExecutionService`, `TourExecutionQueries`, `ExecutionHistoryQueries`, `TourBrowsingQueries`, `ExplorationApi`;
- `TourExecutionRepository`, `TourExecutionReadRepository`, `TourPreviewReadRepository`, `TourSearchReadRepository`;
- EF konfiguracije i imena svih integracionih testova u grupama `TourExecution`, `ExecutionHistory` i `TourBrowsing`.

### Odgovor

Najviše te zanimalo da li je isto pravilo napisano na više mesta. Jeste: **pravilo „izvedba se smatra napuštenom” postoji u četiri kopije**. Kopije se slažu danas, a nijedan test ne bi primetio da se razidu. Pored toga, scenario **(b) Pauzirana** nosi najveći rizik, iako se tu pravilo ne ponavlja: mnogo koda podrazumeva „aktivna izvedba znači `Status == Active`”. Scenario **(c) novi filter** je u dobrom stanju.

#### 1. Pravilo napuštanja u četiri kopije
**Scenario:** (a), delimično i (b)

**Kopije:**
- **Domen:** `Exploration.Domain/TourExecutions/TourExecution.cs:182-186` (`IsAbandonedAt`).
- **Aktivna tura:** `Exploration.Infrastructure/Persistence/TourExecutions/TourExecutionReadRepository.cs:25-30` (`GetActiveAsync`).
- **Istorija:** isti fajl, `:67` i `:82-84` (`GetHistoryAsync`).
- **Pregled ture:** `Exploration.Infrastructure/Persistence/Tours/TourPreviewReadRepository.cs:23` i `:49-52`.

Autori znaju za kopije. Komentari na `TourExecutionReadRepository.cs:22`, `:62` i `TourPreviewReadRepository.cs:20` kažu „repeating TourExecution.IsAbandonedAt”. To pomaže da se kopije nađu, ali ih ne drži usklađenim.

**Šta se menja:** sve četiri kopije. Ako novi uslov ne može da se napiše kao SQL (na primer, zavisi od pozicija u `RecordedPositions`, koje se čuvaju kao owned kolekcija), projekcije ne mogu da ga ponove. Pravila projekta pritom zabranjuju učitavanje agregata radi prikaza.

**Šta tiho puca** ako se promeni samo domen:
- Panel aktivne ture prikazuje turu, a provera pozicije baca izuzetak (`TourExecution.cs:61-64`).
- Lista istorije kaže „Active”, a detalji iste izvedbe kažu „Abandoned”. Detalji računaju preko domena (`ExecutionHistoryQueries.cs:54`).
- Pregled ture kaže `HasActiveExecution = true`, a pokretanje druge ture prolazi.

**Da li bi test uhvatio:** ne. Tri integraciona testa čuvaju samo pravilo od 24 sata:
- `TourExecutionQueryTests.cs:56`
- `ExecutionHistoryQueryTests.cs:41`
- `TourBrowsingQueryTests.cs:335`

Postojeći seedovi ne aktiviraju novi uslov, pa ti testovi i dalje prolaze. Pravilo „svako pravilo se testira jednom, na najnižem nivou” vodi ka tome da se novi uslov testira samo unit testom na `IsAbandonedAt`. To pravilo pretpostavlja da pravilo postoji na jednom mestu, a ovde ne postoji.

**Predlog** (od najmanjeg zahvata):
- **A. Samo ublažavanje, oko 1 h po izmeni:** uz svaku izmenu pravila dodati seed koji aktivira novi uslov i proveru u sva tri integraciona testa. Kopije ostaju.
- **B. Jedan izraz za sve projekcije, 2–3 h:** jedan zajednički LINQ izraz u Infrastructure koji koriste sve tri projekcije. Kopija bi ostalo dve (domen i izraz). Taj obrazac nije opisan u `backend/AGENTS.md`, pa ga mora odobriti platformski tim.
- **C. Napušteno stanje se čuva u bazi, 1–2 dana:** periodični posao (`IPeriodicJobHandler`, opisan u `backend/AGENTS.md`) upisuje `Abandoned`, a projekcije čitaju samo `Status`.

Van baze znanja: varijanta C pretvara izvedeno stanje (računa se pri svakom čitanju) u sačuvano stanje. Dobija se jedno mesto za pravilo i uslov koji ne mora da bude SQL. Cena je kašnjenje: između dva pokretanja posla, izvedba je u bazi još „Active”. Komande bi zato i dalje koristile `IsAbandonedAt`.

#### 2. Pretpostavka „aktivna izvedba znači `Status == Active`”
**Scenario:** (b)

**Mesta:**
- **Repozitorijum:** `Exploration.Infrastructure/Persistence/TourExecutions/TourExecutionRepository.cs:21-25` (`GetActiveByTouristAsync`). Koriste ga pokretanje, nastavak, provera pozicije i napuštanje (`TourExecutionService.cs:48`, `:74`, `:83`, `:107`).
- **Agregat:** `TourExecution.cs:112` (`Abandon`), `:185` (`IsAbandonedAt`) i `:213` (`EnsureActive`).
- **Projekcije:** `TourExecutionReadRepository.cs:29` i `TourPreviewReadRepository.cs:51`.
- **Statistika:** `TourExecutionStatistics.cs:19`, `inProgress = started - completed - abandoned`.

**Šta se menja:** enum `TourExecutionStatus.cs`, `TourExecution.cs` (pauziranje, odpauziranje i odnos prema napuštanju), repozitorijum, dve projekcije, `TourExecutionService` i kontroler za novu komandu. Migracija verovatno nije potrebna: status se čuva kao tekst (`TourExecutionConfiguration.cs:16`, `HasConversion<string>().HasMaxLength(20)`), a JSON šalje enume kao stringove (`backend/Host.Api/Program.cs:29`). Novu vrednost ipak mora da preslika i klijentski `api/` tip. Enum se šalje direktno u `ExecutionHistoryItemDto` i `ExecutionDetailsDto`.

**Šta tiho puca:** nigde nema `switch` nad statusom (proverio sam pretragom), pa kompajler ništa ne prijavljuje. Dodavanjem `Paused` bez ostalih izmena:
- turista sa pauziranom turom može da pokrene drugu, jer pravilo „najviše jedna aktivna” ne vidi pauziranu;
- napuštanje pauzirane ture vraća 404 „You have no active tour”;
- pauzirana izvedba nikad ne postaje napuštena, jer uslov od 24 h važi samo za `Active`;
- autorova statistika je tiho broji kao „u toku”.

**Da li bi test uhvatio:** ne. Nijedan postojeći test ne poznaje `Paused`, a dodavanje vrednosti enuma ne obara nijedan.

**Predlog:** pre koda napisati tabelu „stanje × pravilo”:
- jedna aktivna izvedba;
- napuštanje zbog neaktivnosti;
- napuštanje od strane turiste;
- provera pozicije;
- statistika.

Zatim u agregatu uvesti jednu metodu za upit koja kaže da li je izvedba „u toku” i nju koristiti umesto direktnih poređenja sa `Active`. Procena: oko 1 h za tabelu, 1 dan za implementaciju u otprilike 8 fajlova.

#### 3. Pravilo „može se nastaviti” u tri kopije, jedna u aplikacionom sloju
**Scenario:** (a) i (b)

**Kopije:**
- **Domen:** `Exploration.Domain/TourExecutions/TourExecutionStarter.cs:60` (`CanResume`).
- **Aplikacioni sloj:** `Exploration.Application/ExecutionHistory/ExecutionHistoryQueries.cs:54-56`. Ovo je `if` o poslovnom stanju u queries klasi, što `backend/AGENTS.md` naziva smellom.
- **Projekcija:** `TourExecutionReadRepository.cs:68` i `:108`.

Pravilo „samo poslednja izvedba ture” takođe postoji dva puta: `TourExecutionStarter.cs:79-82` i `TourExecutionReadRepository.cs:89-92`.

Razlika između `CanResume` i istorije je namerna. Istorija ne proverava kupovinu ni drugu aktivnu izvedbu, kako kaže komentar na `ExecutionHistoryQueries.cs:35-36`. Zajednički deo (napušteno, rok od 7 dana, poslednja izvedba) ipak je prepisan.

**Šta tiho puca:** ako novi uslov napuštanja ili pauza promeni ko može da nastavi, lista istorije i detalji izvedbe daju različit `CanBeContinued`.

**Da li bi test uhvatio:** delimično. `ExecutionHistoryQueryTests.cs:81` i `:94` čuvaju današnji slučaj, ali ne i nov.

**Predlog:** u `TourExecution` dodati metodu za upit, na primer `IsResumableAt(at)` (napuštena i u roku). Koristili bi je `Resume` (`TourExecution.cs:73-80`), `CanResume` i `ExecutionHistoryQueries`. Projekcija ostaje zasebna kopija. Procena: oko 1 h.

#### 4. `TimeWithoutPauses` prepisan i sudar sa značenjem „pauze”
**Scenario:** (b)

**Mesta:**
- **Original:** `TourExecution.cs:129-142`.
- **Kopija:** `TourExecutionReadRepository.cs:113-126`.

Postojeći `Pause` (`TourExecution.cs:82`) danas znači samo vreme bez aktivnosti pre nastavka napuštene ture. Na tom značenju zavise:
- trajanje (`Duration`, `:123-126`);
- deljenje putanje na delove (`PathParts` i `IsPausedBetween`, `:145-159` i `:206-209`).

**Šta se menja:** ako pauza koju turista sam zada treba da se ne računa u trajanje, mora da nastane zapis `Pause`. Time se istovremeno deli i putanja na mapi, što možda nije željeno. Svaka promena računanja trajanja ide u obe kopije.

**Šta tiho puca:** trajanje u listi istorije i u detaljima se razilazi.

**Da li bi test uhvatio:** samo ako seed sadrži nov slučaj. Danas trajanje bez pauze proveravaju `ExecutionHistoryQueryTests.cs:81` (lista) i `:94` (detalji).

**Predlog:** kopiju zameniti pozivom jedne statičke domenske metode nad listom pauza. Infrastructure sme da referencira Domain. Procena: oko 1 h. Pored toga, pre scenarija (b) treba odlučiti da li je turistina pauza isti pojam kao postojeći `Pause` ili drugi, jer je ime isto.

#### 5. Novi filter koji zahteva podatke drugog modula
**Scenario:** (c)

**Mesto:** `Exploration.Application/TourBrowsing/TourBrowsingQueries.cs:76-81` (`SearchesByPrice`).

Dobar deo: svi filteri nad sopstvenim podacima su na jednom mestu, `TourSearchReadRepository.cs:48-71`, i obe putanje ga koriste (`:21` i `:36`). Filter nad podacima modula (na primer ocena iz `TourReviews`) menja samo `TourSearchCriteriaDto.cs`, `Filter` i klijentski tip. To je nizak rizik.

**Gde je rizik:** filter koji se računa u memoriji ili zavisi od drugog modula, kao cena iz `IPaymentApi`. Ako se ne doda u grananje `SearchesByPrice`, upit ide putanjom koja seče stranicu u SQL-u pre filtriranja (`:51-58`). Tada su `TotalCount` i straničenje tiho pogrešni. Ime `SearchesByPrice` ne govori da je to pravilo „treba mi ceo skup ID-jeva”.

**Da li bi test uhvatio:** samo uz nov test po uzoru na `TourBrowsingQueryTests.cs:150` i `:250`.

**Predlog:** preimenovati metodu ili dodati komentar koji kaže to pravilo. Procena: oko 15 min. `Exploration.Contracts` nijedan scenario ne dotiče. `GetStartedAsync` (`TourExecutionReadRepository.cs:128-138`) gleda samo `Completed`.

#### Pretpostavke i ono što nisam proverio
- Nisam proverio klijenta. Da enum i `TourSearchCriteriaDto` moraju da se preslikaju tamo zaključujem iz pravila projekta, a ne iz koda.
- Nisam pokretao testove. Ocene „test bi uhvatio ili ne bi” zasnovane su na čitanju imena testova i seedova.
- Procene truda su grube i pretpostavljaju studenta koji poznaje modul.
- Nisam proverio da li EF Core može novi uslov iz scenarija (a) da prevede u SQL. To zavisi od uslova.
- Van top 5: pravilo „sledeća ključna tačka” ponovljeno je u `TourExecutionReadRepository.cs:44-50` (komentar na `:20` upućuje na `Tour.NextKeyPoint`). `ActivityLimit` u `TourReviewer.cs:10` iznosi 7 dana kao `ResumeLimit`, ali je to zasebno pravilo, ne kopija.

---

## 3. Dokaz problema i poređenje varijanti B, C i D

### Pitanje

> Biram stavku 1, pravilo napuštanja u četiri kopije.
>
> 1. Prvo mi dokaži problem. Privremeno dodaj nov uslov samo u TourExecution.IsAbandonedAt: aktivna izvedba je napuštena i ako je pokrenuta pre više od 30 dana. Pokreni Exploration testove i reci mi tačno koliko ih je prošlo i palo, ma kakav rezultat bio. Zatim vrati samo taj fajl na prethodno stanje i potvrdi da je git status čist.
>
> 2. Objasni mi problem kratko, na primeru šta turista vidi na ekranu.
>
> 3. Uporedi varijante B i C, i dodaj moju ideju D: pravilo se napiše jednom u domenu, kao izraz (Expression) koji EF ume da prevede u SQL. Koriste ga i IsAbandonedAt i sve tri projekcije. Da li bi to radilo, šta su mane i da li je u skladu sa pravilima projekta?
>
> 4. Preporuči jednu varijantu i pokaži skicu koda, bez trajnih izmena.

### Tok rada

1. `git status --short`: prazno.
2. Izmena jedne linije u `TourExecution.cs:185`, sačuvana u [`prilozi/dokaz-30-dana.patch`](prilozi/dokaz-30-dana.patch).
3. `dotnet test backend/Modules/Exploration/Exploration.Tests/Exploration.Tests.csproj`.
4. `git checkout -- …/TourExecution.cs`, zatim `git status --short`: prazno.
5. Pregled periodičnih poslova: `backend/Shared/Shared.Jobs.Contracts/IPeriodicJobHandler.cs`, primer `Payment.Application/StatementIssuing/StatementIssuingJobHandler.cs`, `backend/Shared/Shared.Jobs/README.md`, `backend/Shared/Shared.Tests/ExplorerApiFactory.cs`.

### Odgovor

#### Dokaz

Privremeno sam promenio jedan uslov u `Exploration.Domain/TourExecutions/TourExecution.cs:185`:

```csharp
|| (Status == TourExecutionStatus.Active && (at - LastActivity > InactivityLimit || at - StartedAt > TimeSpan.FromDays(30)));
```

Pokrenuo sam `dotnet test` nad `Exploration.Tests`:

> **Passed! Failed: 0, Passed: 298, Skipped: 0, Total: 298**

Zatim sam vratio fajl sa `git checkout` i potvrdio da je `git status --short` prazan, dakle stablo je čisto.

Nijedan test nije pao. Domen i tri projekcije sada primenjuju različita pravila, a ništa to ne prijavljuje. Nijedan seed nije pokrenut pre više od 30 dana (najstariji je `AddDays(-10)`, `TourExecutionSeed.cs:82`), pa nov uslov nijedan test ni ne aktivira.

#### Šta turista vidi

Turista je turu pokrenuo pre 31 dan i hodao je pre sat vremena:

| Ekran | Odakle dolazi | Prikazuje |
|---|---|---|
| Panel aktivne ture | projekcija `GetActiveAsync` | tura je aktivna, ide do sledeće ključne tačke |
| Turista dođe do tačke, provera pozicije | domen `RecordPosition` | greška „without activity for too long”. Poruka je pogrešna jer je bio aktivan |
| Lista istorije | projekcija `GetHistoryAsync` | „Aktivna” |
| Klik na istu izvedbu | domen, `ExecutionHistoryQueries.cs:54` | „Napuštena”, sa propuštenim tačkama i otkrivenom planiranom putanjom |
| Pregled ture | projekcija `GetPreviewAsync` | „imate aktivnu turu”, a pokretanje druge ture ipak prolazi |

Polja koja server šalje sam proverio. Kako ih klijent prikazuje je pretpostavka, klijent nisam čitao.

#### Poređenje B, C i D

Van baze znanja: izraz (`Expression<Func<...>>`) je lambda koja se ne prevodi u izvršni kod nego u stablo podataka. EF Core to stablo čita i pretvara u SQL. Isto stablo se može i kompajlirati i izvršiti u memoriji. Zbog toga ideja D na papiru radi.

**D radi samo delimično.**
- **Radi:** u `Where` i `Any` izraz se može direktno proslediti. To pokriva aktivnu turu i pregled.
- **Pretpostavka:** pregled koristi izraz u ugnježdenom `Any` unutar `Select`. Mislim da ga EF tamo ume da ugradi, ali to nisam probao.
- **Ne radi:** istorija koristi pravilo unutar ternarnog izraza u `Select` (`TourExecutionReadRepository.cs:82-84`). Izraz se tu ne može „pozvati” bez biblioteke kao LINQKit, koja je nova zavisnost, ili bez ručnog sklapanja stabla. Druga mogućnost je istoriju razbiti na dva upita.

**Mane D:**
- Domen sme da sadrži samo pravila koja EF ume da prevede u SQL, pa ga oblikuje perzistencija. Scenario „uslov zavisi od pozicija” bi i dalje bio nemoguć.
- Stabla izraza su nov koncept za studente.
- Domen bi izlagao `Expression<Func<...>>`. To je blizu onoga što `backend/AGENTS.md` zabranjuje za repozitorijume („no `Find(Expression<Func<T, bool>>)`”).

**Usklađenost:** D nije izričito zabranjen, ali obrazac nije opisan u pravilima. Prema pravilima projekta, to znači da mora da se pita platformski tim.

| | B: jedan izraz u Infrastructure | C: periodični posao čuva `Abandoned` | D: izraz u domenu |
|---|---|---|---|
| Kopija pravila | 2 (domen i izraz) | **1** (domen) | 1 |
| Uslov koji nije SQL | ne može | **može** | ne može |
| Istorija (`Select`) | isti problem kao D | trivijalno, čita `Status` | ne radi bez dodataka |
| Nov koncept | stabla izraza | ne, posao već postoji u projektu | stabla izraza |
| Po pravilima projekta | nije opisan, traži odobrenje | **opisan**: „Behaviour that must happen at a point in time … is a background job”. Primer postoji u `StatementIssuingJobHandler` u modulu Payment | nije opisan, traži odobrenje |
| Glavna mana | kopije i dalje mogu da se raziđu | kašnjenje do jednog intervala posla, i nema test kanala za periodični posao | zavisi od SQL-a |

Van baze znanja: C pretvara izvedeno stanje u sačuvano. Cena je kratak prozor posle isteka 24 h, dok posao još nije prošao. U tom prozoru komande već smatraju izvedbu napuštenom (domen), a ekrani je još prikazuju kao aktivnu (baza). To je ista nedoslednost kao danas, ali traje najviše jedan interval. Danas traje zauvek.

> Napomena uz zapis: ovu ocenu je sledeće pitanje s pravom osporilo. Danas se domen i projekcije slažu u svakom trenutku i razilaze se tek kad neko promeni samo jedno mesto. C bi zato uveo prozor nedoslednosti koji sada ne postoji. Vidi odeljak 4.

#### Preporuka u tom trenutku: C

C je jedina varijanta koja pravilo ostavlja na jednom mestu i dozvoljava bilo kakav uslov. Pored toga, koristi obrazac koji projekat već opisuje.

Dve odluke moraju da se donesu pre koda:
- **Interval:** predlažem 5 minuta. Od toga zavisi koliko traje prozor nedoslednosti. Ovo je odluka o proizvodu.
- **Testiranje periodičnog posla:** `ExplorerApiFactory` ima samo `RunJobHandlerAsync(kind, subjectId)` za jednokratne poslove. Ni Payment nema test za svoj periodični posao (pretraga u `Payment.Tests` ništa nije našla). Pomoćna metoda za periodični posao mora da se zatraži od platformskog tima.

Skica (ništa nije upisano). Domen: `IsAbandonedAt` ostaje jedino mesto pravila, a nova metoda drži `if` u agregatu, a ne u obradi posla:

```csharp
// TourExecution.cs
// Called by the periodic job, so an execution left without activity is stored as abandoned.
public void CloseIfAbandonedAt(DateTime at)
{
    if (Status == TourExecutionStatus.Active && IsAbandonedAt(at))
    {
        Abandon();
    }
}
```

Application, u grupi `TourExecution/`:

```csharp
public sealed class AbandonedExecutionClosingJobHandler : IPeriodicJobHandler
{
    public const string JobKind = "exploration.abandoned-execution-closing";
    public static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

    private readonly ITourExecutionRepository _executionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AbandonedExecutionClosingJobHandler(ITourExecutionRepository executionRepository, IUnitOfWork unitOfWork)
    {
        _executionRepository = executionRepository;
        _unitOfWork = unitOfWork;
    }

    public string Kind => JobKind;

    // A repeated run finds nothing new to close, because only active executions are loaded.
    public async Task ExecuteAsync()
    {
        var now = DateTime.UtcNow;
        foreach (var execution in await _executionRepository.GetAllActiveAsync())
        {
            execution.CloseIfAbandonedAt(now);
        }
        await _unitOfWork.SaveChangesAsync();
    }
}
```

Repozitorijum dobija metodu `GetAllActiveAsync()` (`Status == Active`). Učitavanje svih aktivnih izvedbi je u redu jer turista ima najviše jednu, pa je skup mali. To je pretpostavka o obimu, nisam merio.

Registracija ide po uzoru na Payment: `AddScoped<IPeriodicJobHandler, ...>()` u `AddExplorationModule` i `DefinePeriodicJob(...)` u `ExplorationModuleInitializer`. Oba fajla pripadaju modulu, nisu centralni.

Projekcije čitaju samo sačuvani status:

```csharp
// TourExecutionReadRepository.GetActiveAsync, umesto linija 25 i 28-30
.Where(execution => execution.TouristId == touristId && execution.Status == TourExecutionStatus.Active)

// GetHistoryAsync, umesto linija 82-84
Status = execution.Status,

// TourPreviewReadRepository, umesto linija 49-52
_dbContext.TourExecutions.Any(execution => execution.TouristId == userId && execution.Status == TourExecutionStatus.Active),
```

Šta C ne rešava i šta povlači:
- Rok za nastavak od 7 dana ostaje kopiran u projekciji (`TourExecutionReadRepository.cs:68`, `:108`). To je stavka 3 iz prethodne analize i zasebna izmena.
- Tri integraciona testa menjaju značenje: `TourExecutionQueryTests.cs:56`, `ExecutionHistoryQueryTests.cs:41` i `TourBrowsingQueryTests.cs:335`. Projekcije bi testirale seed sačuvan kao napušten, a zatvaranje bi se testiralo kroz posao.
- Postojeće zastarele aktivne izvedbe u bazi zatvorilo bi prvo pokretanje posla. Migracija nije potrebna.
- Procena: oko 1 dan sa testovima, plus dogovor sa platformskim timom oko testiranja periodičnog posla.

---

## 4. Ideja E i konačna preporuka

### Pitanje

> Dokaz je jasan. Pre odluke imam dve zamerke na C i još jednu ideju.
>
> Zamerke: danas se domen i projekcije slažu u svakom trenutku, a razilaze se tek ako neko promeni samo jedno mesto. C zato uvodi prozor nedoslednosti koji sada ne postoji. Uz to smo u zahtevima za nastavak izvedbe odlučili da se napuštenost proverava kad zatreba, bez posla u pozadini.
>
> Ideja E: pravilo postaje statička metoda u domenu nad običnim vrednostima, na primer TourExecution.IsAbandoned(status, lastActivity, at). IsAbandonedAt je poziva. Projekcije iz baze čitaju samo te vrednosti, a pravilo se primenjuje u memoriji, posle čitanja. Turista ima najviše jednu aktivnu izvedbu, a istorija je straničena i već se dovršava u memoriji. Ako pravilo zatraži nov podatak, na primer startedAt, metoda dobija nov parametar i kod se ne prevodi dok se ne isprave sva mesta.
>
> Proveri E kritički na sve tri projekcije: da li radi, šta su mane, da li je u skladu sa backend/AGENTS.md i koliko bi trajalo. Zatim uporedi E i C i daj konačnu preporuku sa kratkom skicom. Ako E ne valja, reci to otvoreno. Ne menjaj kod. Na kraju potvrdi da je git status prazan.

### Tok rada

Pretraga upotreba `InactivityLimit` (samo domen i tri projekcije, nijedan test) i provera da nijedan upit ne filtrira, ne broji i ne sortira po napuštenosti u SQL-u. Na kraju `git status --short`: prazno.

### Odgovor

Obe zamerke na C stoje i prihvatam ih:
- **Prozor nedoslednosti:** C uvodi nedoslednost koju današnji kod nema. To sam u prošloj poruci potcenio.
- **Odluka iz zahteva:** napuštenost se proverava kad zatreba, bez posla u pozadini, pa C ide protiv te odluke. Tu odluku nisam proverio u specifikaciji, uzimam je od tebe.

**E radi na sve tri projekcije i bolja je od C.** Ima dve stvarne slabosti, opisane ispod. Nijedna ne obara ideju.

#### E po projekcijama

| Projekcija | Radi? | Kako |
|---|---|---|
| **Istorija** (`TourExecutionReadRepository.cs:65-111`) | da, najlakše | Redovi se već materijalizuju (`:97`) i dovršavaju u memoriji (`:99-109`). Na `:82` se čita sirov `Status`, a pravilo se primenjuje u `:99-109`. Straničenje se ne menja, jer se po napuštenosti niti filtrira niti sortira, samo po `StartedAt` (`:94`). |
| **Aktivna tura** (`:23-60`) | da | U SQL-u ostaje `Status == Active`. U projekciju se uz DTO uzimaju još `Status` i `LastActivity`, a posle čitanja metoda vraća `null` ako je izvedba napuštena. Učitava se najviše jedan red. |
| **Pregled ture** (`TourPreviewReadRepository.cs:49-52`) | da, uz jedan upit više | `HasActiveExecution` se danas računa u SQL podupitu unutar projekcije ture. Pod E je to poseban mali upit (`Status` i `LastActivity` turistine aktivne izvedbe), a izračunat `bool` se predaje glavnom upitu kao parametar. |

Pretraga je potvrdila dve stvari. Nijedan upit u modulu danas ne filtrira, ne broji i ne sortira po napuštenosti u SQL-u: statistike računa domen u memoriji, a `GetStartedAsync` i `TourAuthoringReadRepository.cs:47` gledaju samo `Completed`. `InactivityLimit` koriste samo domen i ove tri projekcije, testovi ga ne koriste.

#### Mane E

1. **Zaštita kompajlera je slabija nego što izgleda.** Ako pravilo zatraži nov podatak, kompajler zaista natera sve pozive da se isprave. Ali `lastActivity`, `at`, a sutra i `startedAt` su svi `DateTime`. Zamenjen redosled argumenata se prevodi bez greške. Ublažava se imenovanim argumentima na svim pozivima.
2. **Ništa ne sprečava novu kopiju u SQL-u.** Neko ko piše četvrtu projekciju i dalje može da napiše `LastActivity >= now - ...`. Ublažava se tako što `InactivityLimit` postane `private`. Jedini spoljni korisnici su upravo ove tri projekcije, pa bi kopija morala ručno da napiše „24 h”, što se vidi na pregledu koda.
3. **E ne radi za filtriranje u SQL-u.** Ako se pojavi upit tipa „straniči ture po broju napuštanja”, E tu ne pomaže. Danas takvog upita nema.
4. **Pregled dobija jedan upit više**, a aktivna tura čita dva polja više. Zanemarljivo.
5. **Aktivna tura i pregled se oslanjaju na invarijantu** „najviše jedna sačuvana aktivna izvedba po turisti”. Čuva je `TourExecutionStarter.CloseOtherActiveExecution` (`:64-76`). Današnji SQL `Any` bi podneo i dve, `FirstOrDefault` bi uzeo proizvoljnu. To je pretpostavka da su podaci ispravni.

#### Usklađenost sa `backend/AGENTS.md`

- **Read side:** „a read use case may reuse them instead of duplicating the derivation in SQL”. E radi upravo to. Razlika je što je metoda statička, nad vrednostima, a ne nad stanjem agregata. Duh pravila se poštuje, ali vredi to napisati u opisu PR-a.
- **„Never load aggregates to display them”:** poštuje se, agregati se ne učitavaju.
- **„Business rules live in the domain”:** poštuje se, pravilo je na jednom mestu u domenu.
- **Reference:** Infrastructure sme da referencira Domain i već ga referencira (`TourExecution.InactivityLimit`).
- **Novi koncepti i biblioteke:** nema ih, samo običan C#.

#### Procena

Oko 2–3 h:
- domenska metoda i `private` limit: 15 min;
- tri projekcije: 1–1,5 h;
- pokretanje testova.

Ponašanje se ne menja, pa bi postojećih 298 testova trebalo da prođe. To je provera da refaktorisanje ništa nije pokvarilo, a ne dokaz da je pravilo objedinjeno. Kad se pravilo zaista promeni, i dalje treba seed koji nov uslov aktivira.

Ista tehnika rešava i rok za nastavak, koji je kopiran na `TourExecutionReadRepository.cs:68,108` i `ExecutionHistoryQueries.cs:54-56` (stavka 3 iz prve analize), za još oko 30 min.

#### E naspram C

| | C | E |
|---|---|---|
| Prozor nedoslednosti | uvodi ga | ne postoji, kao danas |
| Odluka „proverava se kad zatreba” | krši je | poštuje je |
| Kopija pravila | 1 | 1 (u SQL-u ostaje samo `Status == Active`, a to je izbor sačuvanih redova, ne pravilo) |
| Uslov koji nije SQL | može | može, ako projekcija pročita podatak |
| Filtriranje po napuštenosti u SQL-u | može | ne može |
| Trud / zavisnosti | oko 1 dan, plus platformski tim zbog testiranja posla | 2–3 h, bez zavisnosti |

**Konačna preporuka: E.** C bi imao smisla tek kad se pojavi upit koji mora da filtrira ili stranici po napuštenosti u bazi.

#### Skica (ništa nije upisano)

Ista skica je sačuvana odvojeno u [`prilozi/skica-varijanta-e.md`](prilozi/skica-varijanta-e.md).

```csharp
// TourExecution.cs
private static readonly TimeSpan InactivityLimit = TimeSpan.FromHours(24);

// The one place of the abandonment rule. Projections call it with the values they read,
// so the rule is never repeated in SQL.
public static bool IsAbandoned(TourExecutionStatus status, DateTime lastActivity, DateTime at)
{
    return status == TourExecutionStatus.Abandoned
        || (status == TourExecutionStatus.Active && at - lastActivity > InactivityLimit);
}

public bool IsAbandonedAt(DateTime at)
{
    return IsAbandoned(status: Status, lastActivity: LastActivity, at: at);
}
```

```csharp
// TourExecutionReadRepository.GetActiveAsync, sada async
var row = await _dbContext.TourExecutions
    .Where(execution => execution.TouristId == touristId && execution.Status == TourExecutionStatus.Active)
    .Join(/* tours, unchanged */)
    .Join(/* positions */, (executionTour, position) => new
    {
        executionTour.Execution.Status,
        executionTour.Execution.LastActivity,
        Execution = new ActiveTourExecutionDto(/* unchanged */)
    })
    .FirstOrDefaultAsync();

return row is null || TourExecution.IsAbandoned(status: row.Status, lastActivity: row.LastActivity, at: now)
    ? null
    : row.Execution;
```

```csharp
// TourExecutionReadRepository.GetHistoryAsync: :82-84 postaje "execution.Status," a :67 nestaje
var items = rows
    .Select(row =>
    {
        var status = TourExecution.IsAbandoned(status: row.Status, lastActivity: row.LastActivity, at: now)
            ? TourExecutionStatus.Abandoned
            : row.Status;
        return new ExecutionHistoryItemDto(
            row.Id, row.TourId, row.TourName, status, row.StartedAt,
            TimeWithoutPauses(/* unchanged */).TotalMinutes,
            row.CompletionPercentage,
            status == TourExecutionStatus.Abandoned && row.LastActivity >= resumableSince && row.IsLastOfTour);
    })
    .ToList();
```

```csharp
// TourPreviewReadRepository.GetPreviewAsync: :23 nestaje, a :49-52 postaje "hasActiveExecution,"
var activeExecution = await _dbContext.TourExecutions
    .Where(execution => execution.TouristId == userId && execution.Status == TourExecutionStatus.Active)
    .Select(execution => new { execution.Status, execution.LastActivity })
    .FirstOrDefaultAsync();
var hasActiveExecution = activeExecution is not null
    && !TourExecution.IsAbandoned(status: activeExecution.Status, lastActivity: activeExecution.LastActivity, at: now);
```

Za skicu sam pretpostavio jednu stvar, nisam je probao: da EF dozvoljava konstrukciju DTO-a unutar anonimnog tipa u završnoj projekciji. Današnji kod koristi iste konstrukcije, pa očekujem da radi.

Nijedan fajl nisam menjao. `git status --short` je prazan.
