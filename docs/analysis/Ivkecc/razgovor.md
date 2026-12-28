# Analiza kvaliteta softvera uz agente: da li testovi modula Games hvataju greške

- **Autor:** Ivkecc (tim Games)
- **Datum:** 2026-12-28
- **Vrsta analize:** kvalitet automatskih testova, tj. da li štite od regresije ili samo podižu pokrivenost
- **Obim:** `PlayerProgress`, `HuntRace`, `RaceScheduler`, `RaceEntry` i grupe `GoalSetting`, `RaceScheduling` i `RaceRegistration`
- **Problem u fokusu:** nijedan test ne proverava da se posao isteka cilja zakazuje, pomera i otkazuje
- **Predlog rešenja:** dva integraciona testa i seed posla, u `predlog-resenja/`; nisu dodati u `Games.Tests`

Razgovor je izvučen iz zapisa sesije sa agentom (Claude Code). Poruke su prenete doslovno, uz tri
tehničke izmene: nivo naslova je prilagođen dokumentu, uklonjene su oznake nalepljenog teksta, a
privremena putanja do patch fajla zamenjena je putanjom u ovom direktorijumu. Svaki poziv alata je
prikazan jednim redom sa opisom, bez izlaza. Skripte i rezultati su u `prateci-materijal/`.

---

### Student

Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.

Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.

---

### Agent

Kratko ću pogledati šta baza znanja kaže o testovima i kako su testovi ovde organizovani, da kriterijumi budu konkretni.

> *Agent je pokrenuo alat: Read knowledge base index and backend test conventions*

> *Agent je pokrenuo alat: List test files, test counts and coverage tooling*

> *Agent je pokrenuo alat: Read test quality lesson and check for coverage tooling*

> *Agent je pokrenuo alat: Read integration test lesson and a sample test*

> *Agent je pokrenuo alat: Check a sample test, coverage gate settings, and test counts*

> *Agent je pokrenuo alat: Check the diff coverage threshold and whether it blocks*

Merilo za celu analizu je jedno pitanje: **ako neko sutra pokvari ovo ponašanje, da li će neki test pasti, i to samo tada?** Pokrivenost na to ne odgovara, jer beleži da je red izvršen, a ne da je rezultat proveren. Kod vas CI već meri pokrivenost novih linija (prag 70%, samo izveštaj), pa taj broj koristite samo da nađete netestiran kod.

#### Šta analizirati, po prioritetu

**1. Da li testovi hvataju grešku?** Ovo je najdirektniji dokaz. Namerno se pokvari pravilo u domenu ili servisu (`>` u `>=`, obrisan uslov, izostavljeno čuvanje) i gleda se da li neki test pada. Ako svi prolaze, red je pokriven, ali nije zaštićen.

**2. Da li su provere dovoljno jake?** Slabi testovi se prepoznaju po ovome:
- Uspešna komanda proverava samo statusni kod, a ne i upis u bazu.
- Odbijena komanda ne proverava da je stanje ostalo nepromenjeno.
- Upit proverava da lista nije prazna, a ne da sadrži prave redove i izostavlja pogrešne.
- Očekivana vrednost se računa istim kodom koji se testira. Na primer, `ShoppingCommandTests` očekivanu cenu dobija preko `DiscountPercentage.ApplyTo`. Tu je to prihvatljivo, jer `DiscountPercentageTests` istu računicu proverava konkretnim brojevima. Bez tog drugog testa, greška bi prošla neopaženo.

**3. Šta nedostaje?** Ovde se kreće od pravila u kodu, a ne od postojećih testova. Za svako pravilo se traži test koji ga čuva: granične vrednosti, nedozvoljeni prelazi stanja, tuđi resurs, pogrešna uloga i saradnja između modula.

**4. Da li testovi padaju bez razloga?** To su provere teksta poruke, redosleda poziva ili tačnog broja redova, kao i zavisnost od vremena ili drugih testova. Takvi testovi uče tim da ignoriše crveno.

**5. Da li test vredi svoje cene?** Traže se testovi trivijalnog koda, isto pravilo provereno na više nivoa i nečitljivi testovi. Ovo je najčešći trag „nabijanja“ pokrivenosti, ali je manje opasno od rupa iz tačaka 1–3.

Van baze znanja: tehnika iz tačke 1 zove se **mutaciono testiranje**. Postoje alati koji je automatizuju (za .NET je to Stryker), ali bi to bila nova zavisnost za platformski tim. Za prvu analizu dovoljno je ručno uneti 10–15 ciljanih kvarova po modulu.

#### Kako da analiza ne odluta

- **Birajte po riziku.** Backend ima oko 1.140 test metoda, pa bi pregled svih bio površan. Bolje je krenuti od koda gde je greška skupa: novac (`Wallet`, `ShoppingCart`, popusti), životni ciklusi (ture, potrage) i prava pristupa.
- **Tražite dokaz za svaki nalaz.** „Testovi su uglavnom dobri“ nije nalaz. Nalaz je: „ako se obriše uslov X u klasi Y, nijedan test ne pada“.
- **Koristite pravila projekta kao merilo.** `backend/AGENTS.md` propisuje šta se testira i na kom nivou. Kontroler bez svog testa zato nije propust.
- **Odvojite rupe od viškova.** Rupe traže nove testove, a viškovi brisanje ili spajanje.
- **Odlučite unapred o frontendu.** Ima samo jedan test fajl (`map.spec.ts`), pa bih ga izostavio iz ove analize i zabeležio kao poznat rizik.

#### Predlog prvog koraka

Počeo bih od modula Payment, jer ima novac, mnogo pravila i oko 290 test metoda. Popisao bih pravila, upario ih sa testovima, pa na privremenoj kopiji koda uneo 10–15 kvarova. Rezultat bi bila tabela: pravilo, test koji ga čuva, da li je kvar uhvaćen i šta uraditi. Ako se pristup pokaže korisnim, isto ponavljamo za ostale module.

Da li da krenem sa ovom analizom modula Payment, ili ti je neki drugi modul važniji?

---

### Student

Važniji mi je modul Games, jer sam u njemu radio napredak igrača, lične ciljeve i trke na potrazi. Kreni od tog koda: agregati PlayerProgress i HuntRace, domenski servisi RaceScheduler i RaceEntry i grupe GoalSetting, RaceScheduling i RaceRegistration. Primeni tačke 1 i 2: ručno unesi 10–15 kvarova u pravila i proveri koje testove pogađaju, pa pregledaj da li su provere dovoljno jake. Za svaki kvar koji nijedan test ne uhvati navedi pravilo, mesto u kodu i kako bi izgledao test koji bi ga uhvatio. Frontend izostavi, kako si predložio. Pre nego što kreneš: objasni mi na jednom primeru iz Games-a kako izgleda ručno uneti kvar, i kako znam da je test „uhvatio" kvar, a ne pao iz nekog drugog razloga.

---

### Agent

Prvo čitam kod, da primer bude stvaran. `RaceEntry` i `RaceRegistration` nisu u spisku fajlova na `development`, pa proveravam i na kojoj su grani.

> *Agent je pokrenuo alat: Find the branch holding the race registration code*

> *Agent je pokrenuo alat: Read the progress, goal and race code on the current branch*

Kod prijave timova je na tvojoj grani `games/prijava-tima-na-trku` (još nije na `development`). Zato ću analizirati tu granu, u privremenoj kopiji, a tvoj radni folder ostaje netaknut.

> *Agent je pokrenuo alat: Clone the registration branch into a temp copy and read the race code*

> *Agent je pokrenuo alat: Read the progress and goal tests*

> *Agent je pokrenuo alat: Read the race tests*

> *Agent je pokrenuo alat: Read the first half of the race tests*

> *Agent je pokrenuo alat: Read the second half of the race tests*

> *Agent je pokrenuo alat: Read race repositories, controllers and test factory; check the environment*

Pre kvarova, evo objašnjenja na primeru.

**Kako izgleda ručno unet kvar.** Pravilo: trka prima najviše `MaxTeams` timova. U `HuntRace.RegisterTeam` menjam jedan znak:

```diff
- if (_teams.Count >= MaxTeams)
+ if (_teams.Count > MaxTeams)
```

Kod se i dalje kompajlira, ali trka za 2 tima sada prima i treći. Test `Team_beyond_the_race_team_limit_is_rejected` registruje dva tima i očekuje da treći bude odbijen, pa bi morao da padne.

**Kako znam da je kvar uhvaćen, a da test nije pao iz drugog razloga.** Moraju da važe sve četiri stvari:
1. **Pre kvara je sve zeleno**, na istom kodu i istoj bazi.
2. **Promenjeno je samo to jedno mesto** i kod se kompajlira. Greška u kompajliranju nije uhvaćen kvar.
3. **Poruka o padu govori o tom pravilu.** Ovde očekujem „očekivan `DomainException`, a nije bačen“. Pad zbog konekcije, isteka vremena ili seed podataka se ne računa.
4. **Kad se kvar vrati, sve je opet zeleno.**

Ako posle kvara nijedan test ne padne, kvar je **preživeo**, i to je rupa. Izuzetak je izmena koja uopšte ne menja ponašanje, pa nju nijedan test i ne može da uhvati.

Sada pokrećem polazno stanje, u kopiji i na zasebnoj test bazi.

> *Agent je pokrenuo alat: Run the Games tests unmodified in the temp copy as a baseline*

> *Agent je pokrenuo alat: Read progress repositories and check which outcomes tests observe*

Polazno stanje je zeleno: 564/564. Jedan prolaz traje oko 27 s, pa ću 15 kvarova rasporediti na paralelne kopije, svaku sa svojom bazom. Za svaki kvar i dalje se pokreće ceo skup testova modula Games.

> *Agent je pokrenuo alat: Run 15 mutations plus a control in parallel temp copies, each with its own test database*

Kontrola posle vraćanja koda je zelena, a 12 od 15 kvarova je preživelo. Kod kvara 05 sam očekivao da bude uhvaćen, pa proveravam i drugu polovinu istog uslova. Istovremeno proveravam predložene testove: moraju da prolaze na ispravnom kodu, a padaju na pokvarenom.

> *Agent je pokrenuo alat: Check the proposed tests pass on clean code and fail on the broken code, in parallel temp copies*

> *Agent je pokrenuo alat: Get line numbers of the mutated places*

Jedan moj predloženi test pada i na ispravnom kodu, pa tim padom nije ništa dokazao: vraća 404. Verovatno zato što seed nema posao isteka za taj cilj. Proveravam i ispravljam.

> *Agent je pokrenuo alat: Seed the goal expiry job, then recheck the removal test on clean and broken code in parallel*

Sada svaki predloženi test prolazi na ispravnom, a pada na pokvarenom kodu. Čuvam testove kao patch i uklanjam svoje privremene baze i kopije.

> *Agent je pokrenuo alat: Save the verified tests as a patch and remove the temporary databases and copies created here*

**Testovi su uhvatili samo 3 od 15 kvarova.** Pravila pri kreiranju i prijavi su uglavnom dobro zaštićena, a rupe su kod izmene, tačnih granica i posla koji ističe cilj. Ovo nije prosek za ceo modul, jer sam namerno birao mesta koja su mi delovala slabo.

Radio sam na kopiji grane `games/prijava-tima-na-trku`, jer `RaceEntry` i `RaceRegistration` još nisu na `development`. Tvoj kod nije menjan. Svih 564 testa Games-a prolazi i pre kvarova i posle njihovog vraćanja.

#### Uhvaćeni kvarovi
Sva tri pala su baš zbog pokvarenog pravila:
- **Limit timova** (`>=` u `>`): „očekivan `DomainException`, nije bačen“.
- **Novi kapiten** (`MinBy` u `MaxBy`): pogrešan `CaptainId`.
- **Prekid solo pokušaja pri ulasku u tim**: pala su dva testa, status je ostao `Started`.

#### Preživeli kvarovi

| Pravilo | Mesto i kvar | Test koji ga hvata |
|---|---|---|
| **Najvažnije** | | |
| Kod tima vidi samo njegov član | `HuntRaceReadRepository.cs:75`, kod se vraća svima | Igrač van tima otvara trku, `Code` je `null` |
| Novi cilj dobija posao isteka | `GoalSettingService.cs:35`, zakazivanje obrisano | Postavi cilj, posao postoji sa `RunAt` = rok |
| Novi rok pomera posao isteka | `GoalSettingService.cs:52`, zakazivanje obrisano | Promeni rok, `RunAt` je novi rok |
| Uklonjen cilj nestaje iz baze | `GoalSettingService.cs:63`, čuvanje obrisano | Ukloni cilj, nema ga u bazi, a posao je `Cancelled` |
| Pomerena trka ne sme da se preklopi | `RaceScheduler.cs:39`, provera obrisana | Pomeri trku u termin druge, odbijeno |
| **Ostala pravila** | | |
| Trka se ne pomera u prošlost | `HuntRace.cs:48`, provera obrisana | `Change` sa početkom pre sat vremena, odbijeno |
| Izmena cilja traži ispravan cilj i rok | `Goal.cs:42`, `Validate` obrisan | Cilj 0 ili rok `Now`, odbijeno |
| Cilj ne ističe pre roka | `Goal.cs:76`, uslov roka obrisan | `ExpireGoal` minut pre roka, ostaje `Active` |
| **Granice** | | |
| Limit sme da bude jednak broju timova | `HuntRace.cs:53`, `<` u `<=` | Dva tima, limit 2, prihvaćeno |
| Trka sme da se završi kad druga počinje | `RaceSchedule.cs:30`, prvo `<` u `<=` | Trka 8–10 pored trke 10–12, prihvaćeno |
| Titula se dobija na tačnom pragu | `PlayerProgress.cs:58`, drugo `<=` u `<` | 60 + 40 XP, upisan `Istraživač` |
| XP tačno na roku se računa | `Goal.cs:56`, `>` u `>=` | `EarnXp` u trenutku roka, napredak raste |

Primer jednog od njih:

```csharp
[Fact]
public void An_active_goal_before_its_deadline_does_not_expire()
{
    var progress = CreateProgressWithGoal(GoalType.CollectXp, 100);
    var goal = progress.Goals.Single();

    progress.ExpireGoal(goal.Id, Deadline.AddMinutes(-1));

    goal.Status.Should().Be(GoalStatus.Active);
    goal.ExpiredAt.Should().BeNull();
}
```

Napisao sam svih 12 testova. Prolaze na ispravnom kodu (577/577 zajedno sa starim), a padaju kad se unesu kvarovi. Test za uklanjanje cilja je prvo padao i na ispravnom kodu, jer seed nije imao posao isteka. Zato patch dodaje i taj red u `GamesJobSeed`.

#### Da li su provere dovoljno jake?
- **Dobre su kod prijave tima.** Komande proveravaju bazu, a odbijanja iz servisa i domena i da je stanje ostalo isto.
- **Slabe su kod ciljeva.** Nijedan test za `GoalSetting` ne gleda zakazani posao, iako testovi potrage to rade preko `GetScheduledJob`. Uspešno uklanjanje cilja nema nijedan test.
- **Delimične su u `HuntRaceTests`.** Odbijanja proveravaju samo izuzetak, ne i da je trka ostala ista. To je manji rizik.
- **Neki upiti nemaju test:** statistika ciljeva i pojedinačan cilj preko HTTP-a, administratorski pregled trka i sortiranje trka po udaljenosti. Tu nisam unosio kvarove.

Patch menja samo `Games.Tests`:
`prateci-materijal/dvanaest-testova-prve-runde.patch`

Folder je privremen, pa ga sačuvaj ako ti treba. Pošto PR za prijavu tima čeka spajanje, testove možeš dodati u njega ili u zaseban PR.

Da li da primenim ovaj patch na granu `games/prijava-tima-na-trku`, bez commita, da ga pregledaš?

---

### Student

Ne primenjuj patch, ta grana je već spojena. Želim da se fokusiram na jedan problem: zakazivanje posla isteka u GoalSettingService. Objasni mi detaljnije:
1. Zašto su ti redovi pokriveni testovima, a kvar ipak prolazi? Šta tačno proveravaju postojeći testovi ciljeva, a šta preskaču?
2. Šta bi se desilo u aplikaciji da neko obriše zakazivanje: kako bi to korisnik primetio i kada?
3. Pokaži mi kako izgleda test koji bi to uhvatio i zašto baš on, kao i zašto je to integracioni, a ne jedinični test.

---

### Agent

> *Agent je pokrenuo alat: Read the job scheduling service to trace what a missing job causes*

> *Agent je pokrenuo alat: Read the goals pages and the existing job assertion in the hunt tests*

Grana je spojena, pa kod čitam sa ažurnog `development`. Test ću napisati u obliku koji već koriste testovi potrage i proveriti ga na ispravnom i na pokvarenom kodu, opet samo u privremenoj kopiji.

> *Agent je pokrenuo alat: Verify the test on clean and broken code in two parallel temp clones, then remove them*

> *Agent je pokrenuo alat: Check why the test failed on the broken code*

Test pada samo na pokvarenom kodu, ali poruka nije zapisana. Po pravilu koje sam ti dao, moram da vidim i razlog pada.

> *Agent je pokrenuo alat: Rerun the one test on the broken code with its failure message, then clean up*

#### 1. Zašto su redovi pokriveni, a kvar prolazi

Pokrivenost beleži da je red 35 izvršen. Test za postavljanje cilja zaista prolazi kroz njega i posao se stvarno upiše u bazu, ali **nijedan test taj upis ne pogleda**.

| Postojeći test | Proverava | Preskače |
|---|---|---|
| `Explorer_sets_a_goal_and_it_is_stored_as_active_without_progress` | 204, broj ciljeva, tip, cilj, rok, status, napredak | Da li postoji posao |
| `Explorer_changes_an_active_goal_and_the_new_deadline_and_target_are_stored` | 204, nov cilj i rok, status | Da li je posao pomeren (red 52) |
| `The_expiry_job_makes_an_active_goal_past_its_deadline_expired` | Kad se posao izvrši, cilj istekne | Da li bi posao uopšte bio pokrenut |
| `An_active_goal_past_its_deadline_expires` (jedinični) | Pravilo u domenu | Sve izvan agregata |

Treći test najlakše zavara. On sam poziva `handler.ExecuteAsync(goalId)`, pa radi ono što bi u aplikaciji uradio zakazani posao. Testirani su početak i kraj lanca, ali ne i veza između njih:

**postavi cilj → [zakaži posao] → posao se pokrene → cilj istekne**

#### 2. Šta bi korisnik primetio i kada

Pretpostavimo da je obrisan red 35. Postavljanje cilja i dalje izgleda uspešno, a pogođeni su samo ciljevi postavljeni posle te izmene.

**Pre roka**, samo ako korisnik pokuša nešto od ovoga:
- **Briše cilj.** `CancelJobAsync` ne nalazi posao i vraća 404. Cilj ostaje, a korisnik vidi „No job of this kind is scheduled for the subject.“
- **Spušta cilj na već dostignut napredak.** Izmena pada iz istog razloga.

**Posle roka**, bez ikakve greške:
- Cilj ostaje među aktivnima sa tekstom „Deadline passed“, a napredak mu više ne raste.
- Ne pojavljuje se u istoriji, niti ulazi u statistiku kao istekao, pa je procenat ispunjenih lažno viši.
- I dalje zauzima jedno od 5 mesta. Posle pet takvih ciljeva korisnik ne može da postavi nov, a ne može ni da ih obriše.

Izlaz postoji samo slučajno: ako korisnik izmeni rok, red 52 napravi posao koji nedostaje.

Greška se zato može videti tek danima posle izmene koja ju je izazvala, i to bez greške u logu u trenutku isteka.

#### 3. Test koji to hvata

```csharp
[Fact]
public async Task Explorer_sets_a_goal_and_its_expiry_is_scheduled_for_its_deadline()
{
    var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
    var request = new GoalInputDto(GoalType.CollectXp, 100, FutureDeadline);

    var response = await client.PostAsJsonAsync("/api/games/goals", request);

    response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    using var assertContext = Factory.CreateContext<GamesDbContext>();
    var stored = assertContext.PlayerProgresses
        .Single(progress => progress.UserId == WellKnownUsers.SecondExplorer)
        .Goals.Single();
    var job = Factory.GetScheduledJob(GoalExpiryJobHandler.GoalExpiryKind, stored.Id);
    job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, FutureDeadline));
}
```

Potreban je i `using Shared.Domain.Jobs;`.

Proverio sam ga u privremenoj kopiji trenutnog `development`-a. Na ispravnom kodu prolazi. Kad se obriše red 35, pada samo on, sa porukom da je očekivan zakazan posao, a nađen `<null>`. Ostalih 40 testova napretka i ciljeva i dalje prolazi.

**Zašto baš ovaj test?** Poslednja provera odjednom hvata četiri greške: posao ne postoji, vezan je za pogrešan cilj, ima pogrešnu vrstu ili pogrešno vreme. Ne zavisi od toga kako servis iznutra radi, pa preživljava refaktorisanje. Isti oblik već koristi `TreasureHuntPlayingCommandTests`.

**Zašto integracioni?**
- **Domen ne zna za poslove.** `PlayerProgress.SetGoal` samo pravi cilj, pa jedinični test agregata nema šta da vidi. Zakazivanje je posao aplikacionog servisa.
- **Jedinični test servisa bi tražio lažni `IJobScheduler`.** Proveravao bi da je metoda pozvana, a ne da je posao sačuvan. `backend/AGENTS.md` zato za servise traži integracione testove kroz HTTP, bez lažnih repozitorijuma.
- **Pravilo isteka i dalje pripada jediničnim testovima**, jer živi u `Goal.Expire`.

Ovaj test ne pokriva red 52. Za njega treba sličan test: promeni rok, pa proveri da `RunAt` ima novu vrednost.

---

### Student

Napisao si da test ne pokriva red 52, pomeranje roka. Napiši i taj test, pa proveri oba na ispravnom i na pokvarenom kodu. Da li u Games-u postoji još mesta gde se posao zakazuje, pomera ili otkazuje, a nijedan test to ne proverava? Navedi ih u tabeli: mesto u kodu, šta se dešava sa poslom, i da li ga neki test proverava.

---

### Agent

Prvo popisujem sva mesta u Games-u koja diraju poslove, i sve testove koji ih gledaju.

> *Agent je pokrenuo alat: List every place in Games that schedules, moves or cancels a job, and the tests observing jobs*

> *Agent je pokrenuo alat: Read the hunt playing tests that observe jobs*

U Games-u ima 11 takvih mesta. Neću ih razvrstati samo čitanjem, nego i pokretanjem. Paralelno proveravam nova dva testa, brišem pozive na mestima koja deluju neprovereno i na onima koja deluju provereno, i gledam da li testovi uopšte stižu do pojedinih otkazivanja.

> *Agent je pokrenuo alat: Check both tests and the job call sites in parallel temp clones, then clean up*

Oba testa prolaze na ispravnom kodu, a svaki pada kad se obriše baš njegov red. U Games-u posao diraju 11 mesta: **5 je provereno, a 6 nije**. Svih 6 se odnosi na posao isteka cilja.

#### Test za pomeranje roka (red 52)

```csharp
[Fact]
public async Task Explorer_changes_the_deadline_of_a_goal_and_its_expiry_is_moved_to_the_new_deadline()
{
    var seeded = PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline;
    var goalId = seeded.Goals[0].Id;
    var client = Factory.CreateClientFor(seeded.UserId, "explorer");

    var response = await client.PutAsJsonAsync($"/api/games/goals/{goalId}", new GoalChangeDto(300, FutureDeadline));

    response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    var job = Factory.GetScheduledJob(GoalExpiryJobHandler.GoalExpiryKind, goalId);
    job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, FutureDeadline));
}
```

Uz njega ide i seed posla sa **starim** rokom u `GamesJobSeed` (dodaje se i u `All`). Bez njega bi `ScheduleJobAsync` napravio nov posao, pa test ne bi proveravao pomeranje.

```csharp
public static readonly ScheduledJob ActiveGoalPastItsDeadlineExpiry = new(
    GoalExpiryJobHandler.GoalExpiryKind,
    PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline.Goals[0].Id,
    PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline.Goals[0].Deadline,
    "920006");
```

#### Provera oba testa

| Kod | Rezultat | Poruka |
|---|---|---|
| Ispravan | 566/566 prolazi | |
| Bez reda 35 | Pada samo test za postavljanje | Očekivan zakazan posao, nađen `<null>` |
| Bez reda 52 | Pada samo test za pomeranje | Očekivan rok 1. 6. 2030, nađen stari 30. 11. 2026. |

Kvarove sam proverio nad testovima za `GoalSetting`, a ispravan kod nad svim testovima Games-a.

#### Sva mesta koja diraju posao

Kolona „Proverava ga test“ opisuje postojeće testove, bez nova dva.

| Mesto | Šta se dešava sa poslom | Proverava ga test |
|---|---|---|
| **Cilj** | | |
| `GoalSettingService.cs:35` | Zakazuje se pri postavljanju cilja | **Ne**, red se izvrši, ali se posao ne gleda (hvata ga nov test) |
| `GoalSettingService.cs:52` | Pomera se na nov rok | **Ne**, isto (hvata ga nov test) |
| `GoalSettingService.cs:48` | Otkazuje se kad izmena ispuni cilj | **Ne**, nijedan test ne stiže dotle |
| `GoalSettingService.cs:62` | Otkazuje se kad se cilj ukloni | **Ne**, nijedan test ne stiže dotle |
| `LocationChallengeActivationService.cs:107` | Otkazuje se kad XP iz izazova ispuni cilj | **Ne**, nijedan test ne stiže dotle |
| `TreasureHuntPlayingService.cs:162` | Otkazuje se kad XP iz potrage ispuni cilj | **Ne**, nijedan test ne stiže dotle |
| **Pokušaj potrage** | | |
| `TreasureHuntPlayingService.cs:66` | Zakazuje se na početku | Da |
| `TreasureHuntPlayingService.cs:80` | Otkazuje se pri odustajanju | Da |
| `TreasureHuntPlayingService.cs:102` | Pomera se posle kviza | Da |
| `TreasureHuntPlayingService.cs:148` | Otkazuje se na kraju potrage | Da |
| `TreasureHuntPlayingService.cs:152` | Pomera se posle provere lokacije | Da |

- **Neproverenih šest:** obrisao sam svih šest poziva odjednom i svih 564 postojećih testova je i dalje prošlo.
- **Proverenih pet:** kad sam obrisao njih, palo je pet testova, po jedan za svako mesto.
- **Četiri otkazivanja cilja:** ubacio sam izuzetak na ta mesta i ništa nije palo. Njih bi, za razliku od redova 35 i 52, otkrio i izveštaj o pokrivenosti.

#### Šta dalje

Sledeći bih napisao test za **red 62**. Ako otkazivanje nestane, posao se pokreće za obrisan cilj, handler baca `NotFoundException`, a Hangfire ponavlja pokušaje dok posao ne završi kao `Failed`. Uspešno uklanjanje cilja ionako nema nijedan test.

Preostala tri su manje hitna: zaostali posao tada zatiče ispunjen cilj, a `Goal.Expire` u tom slučaju ne radi ništa.

Sve sam radio u privremenim kopijama, pa u tvom repozitorijumu ništa nije promenjeno.

Da li da na novoj grani od `development` dodam ova dva testa i seed posla, bez commita?

---

### Student

Ne dodaj testove na novu granu. Sačuvaj kao markdown dokument ovu konverzaciju u direktorijum docs/analysis/Ivkecc. Ako je usput generisan interesantan propratni sadržaj (npr. prototipovi ili skripte za analizu), sačuvaj njih odvojeno. Tu uključi oba nova testa i seed posla kao predlog rešenja.

Na kraju formiraj commit na grani analysis/Ivkecc i uradi push. Zatim ispiši ovde u konzolu punu adresu commita na centralnom repozitorijumu. Primer: https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12
