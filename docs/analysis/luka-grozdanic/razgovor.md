# Analiza kvaliteta softvera uz agente: efektivnost automatskih testova

- **Autor:** luka-grozdanic (platformski tim)
- **Datum:** 2026-12-27
- **Vrsta analize:** efektivnost automatskih testova da pronađu regresije
- **Obim:** platformski kod, `backend/Shared/*` i `backend/Host.Tests`
- **Problem u fokusu:** testovi koji nasumično padaju (pravljenje test baza pod gužvom)
- **Rešenje:** commit `beed8ac` na grani `platforma/stabilnost-testova`, spojen u `development`
  preko PR #108, a zatim u `main` preko PR #109

Razgovor je izvučen iz zapisa sesije sa agentom (Claude Code). Poruke studenta i agenta su
prenete doslovno; svaki poziv alata je prikazan jednim redom sa njegovim opisom, bez izlaza.
Raniji deo iste sesije, o postavljanju aplikacije na server, nije deo ove analize i izostavljen je.
Rezultati merenja i skripte su u `prateci-materijal/`. Kada razgovor kaže da commit nije poslat na
GitHub, to opisuje stanje u tom trenutku; grana je kasnije poslata i spojena (PR #108 i #109).

---

### Student

Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.

Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.

---

### Agent

> *Agent je pokrenuo alat: Read the test-quality lesson and list test projects*

Najveći rizik je da se analiza svede na pitanje „koliko koda testovi izvrše”. Lekcija `testovi/2-aspekti-kvaliteta-testa.md` kaže da visoka pokrivenost ništa ne garantuje: test bez pravih provera daje istu pokrivenost kao dobar test. Zato analizu treba voditi od **pravila koja sistem mora da čuva**, a ne od koda.

#### Šta konkretno analizirati

**1. Da li je svako važno pravilo zaštićeno?** Ovo je glavno pitanje.
- Izvor pravila su odeljci `Pravila` u specifikacijama i metode agregata koje bacaju izuzetak.
- Za svako pravilo proveri postoji li test koji pada kad se pravilo pokvari.
- Rezultat je spisak **nezaštićenih pravila**. To je stvarna rupa, bez obzira na procenat pokrivenosti.

**2. Koliko su provere jake (zaštita od regresija).** Tipični znaci „nabijene” pokrivenosti:
- test bez ijedne provere, ili samo sa `NotBeNull()`;
- testovi konstruktora i svojstava, na primer `New_tour_has_appropriate_name`;
- integracioni test koji proverava samo statusni kod, a ne i šta se promenilo u bazi.

Najkorisnije pitanje za svaki test: *koja verovatna izmena koda bi ga oborila?* Ako takve izmene nema, test ništa ne štiti.

**3. Da li testovi padaju bez razloga (otpornost na refaktorisanje).**
- provera teksta poruke izuzetka umesto vrste izuzetka;
- provera internih poziva i redosleda umesto ishoda;
- test vezan za privatnu strukturu umesto za HTTP ugovor i stanje u bazi.

**4. Da li je test na pravom nivou** (`testovi/3-mapa-testiranja-serverskih-komponenti.md`).
- Pravilo u agregatu treba da ima jedinični test.
- Koordinacija u servisu treba da ima integracioni test kroz HTTP.
- Trivijalni kod ne treba da ima test.
- Traži i suprotno: isto pravilo testirano na tri nivoa. To je trošak bez dobiti.
- Poslovna logika u servisu, a ne u agregatu, je hibridna klasa. Takav nalaz je problem dizajna, ne problem testova.

**5. Integracioni testovi** (`testovi/4-integracioni-testovi.md`).
- Baza treba da bude prava (upravljana zavisnost), a mejl i spoljni sistemi zamenjeni (neupravljane zavisnosti).
- Testovi moraju biti nezavisni jedni od drugih. Konkretan trag: 5 testova u `Shared.Mail.Tests` je ranije palo u punom pokretanju, a prošlo kad su pokrenuti sami. To je znak zavisnosti između testova.

**6. Lakoća održavanja**, kao sporedna ocena: imena kao rečenice o domenu, tri jasna dela testa, oslanjanje na početne podatke koji preživljavaju rast.

#### Šta ne treba brkati sa rupom

- Frontend namerno nema testove (`AGENTS.md`), pa to nije nalaz.
- Odbijanja bez prijave i sa pogrešnom ulogom treba da postoje, ali su šablonska. Proveri samo da li postoje, ne analiziraj ih dublje.
- Mali broj testova u modulu nije problem ako su pravila zaštićena.

Van baze znanja: tačka 2 se može proveriti i mašinski, **mutacionim testiranjem**. Alat namerno kvari kod, na primer menja `>` u `>=` ili briše proveru, i beleži koje „mutante” nijedan test ne obori. To je nov alat u projektu, pa bi išao preko platformskog tima. Isti efekat se ručno dobija tako što na desetak ključnih pravila zamislimo kvar i proverimo koji bi test pao.

#### Kako da analiza izgleda na kraju

- Po modulu, tabela testova sa kolonama: koje pravilo test štiti, nivo, ocene po četiri aspekta, odluka (zadrži, ojačaj, obriši).
- Spisak nezaštićenih pravila.
- Spisak testova koji padaju bez razloga.

Testovi postoje u 10 projekata (6 modula, `Host.Tests` i tri `Shared.*`), pa bih išao modul po modul, a ne sve odjednom.

Kojim modulom ili delom bi hteo da počnemo: svojim platformskim kodom (`Shared.*` i `Host.Tests`) ili nekim feature modulom?

---

### Student

Počnimo sa platformskim kodom: Shared.* i Host.Tests.

---

### Agent

> *Agent je pokrenuo alat: List platform test files with line counts*

> *Agent je pokrenuo alat: Read mail tests and list mail production code*

> *Agent je pokrenuo alat: Read mail production code and the shared test factory*

> *Agent je pokrenuo alat: Read all jobs tests*

Now the production side of Jobs, to see which rules exist and which aren't tested.

---

### Agent

> *Agent je pokrenuo alat: Read ScheduledJob aggregate and jobs services*

> *Agent je pokrenuo alat: Read all Host.Tests files*

> *Agent je pokrenuo alat: Search earlier transcript for the mail test failure message*

> *Agent je pokrenuo alat: Check which jobs paths have any test and read the failure filter*

#### Analiza testova platforme: `Shared.*` i `Host.Tests`

**Ukratko:** pokrivenost ovde nije veštački podignuta. Testovi uglavnom proveravaju ponašanje, a ne redove:
- integracioni testovi proveravaju i HTTP odgovor i stanje u bazi;
- izuzeci se proveravaju po vrsti, a ne po tekstu poruke;
- zamene postoje samo za neupravljane zavisnosti (SMTP server i rukovalac posla za test).

Glavni nalaz su **rupe**: nekoliko važnih pravila nijedan test ne štiti. Trivijalnih testova skoro nema.

Sve sam pročitao iz koda, a testove nisam pokretao.

##### 1. Nezaštićena pravila, po važnosti

| # | Pravilo | Gde je | Verovatna izmena koja bi prošla neprimećeno | Važnost |
|---|---|---|---|---|
| 1 | Ako rukovalac posla padne, ništa se ne upisuje: posao ostaje `Scheduled`, pa ga Hangfire ponovo pokreće. | `JobExecutionService.cs:31-42` | `SaveChangesAsync` se pomeri pre poziva rukovaoca. Tada je posao zapisan kao izvršen iako je pao i nikad se ne ponavlja. | visoka |
| 2 | Health check javlja `Unhealthy` (503) kada baza nije dostupna. | `DatabaseHealthCheck.cs` | Neko uhvati izuzetak i vrati `Healthy`. Test i dalje prolazi, a `deploy.yml`, `rollback.sh` i `restore-database.sh` se oslanjaju baš na ovaj odgovor. | visoka |
| 3 | Kad Hangfire potroši ponovne pokušaje, posao se zapisuje kao `Failed`. Mejlovi i periodični poslovi se pritom preskaču. | `JobFailureFilter.cs:24-49` | Pogrešan uslov u filteru. Posao zauvek ostaje `Scheduled` i u pregledu se ne može ponovo pokrenuti. | srednja (teško se testira) |
| 4 | Detalji posla: broj pokušaja i greške, čitani iz Hangfire-a. | `GET /api/platform/jobs/{id}` | Bilo šta u `HangfireJobHistoryReadRepository`. | srednja |
| 5 | Periodični poslovi: definisanje, izvršavanje i spisak u pregledu. | `JobExecutionService.cs:59`, `JobsOverviewQueries` | Pogrešan rukovalac ili prazan spisak. | niska do srednja |
| 6 | Mejl za nepoznatog primaoca se odbija. | `MailDeliveryService.cs:21` | Uklonjena provera na `null`. | niska |
| 7 | Arhitektura: ne proverava se da `Identity` ne zavisi od feature modula, nego samo obrnuto. | `ModuleIsolationTests.cs` | `Identity` počne da koristi `Exploration.Domain`. | niska |

Rupe 1 i 2 se jeftino zatvaraju:
- Za 1 treba rukovalac za test koji baca izuzetak, uz proveru da je posao ostao `Scheduled`.
- Za 2 treba `DatabaseHealthCheck` pozvan sa nizom za vezu ka bazi koja ne postoji. Ishod mora biti `Unhealthy`.

##### 2. Slabosti postojećih testova

- **Mejl testovi su vezani za Hangfire.** `GetEnqueuedDeliveries` (`BaseIntegrationTest.cs:43-51`) čita argumente posla po rednom broju (`Args[0]`, `Args[1]`). Ako se redosled parametara u `DeliverMailAsync` promeni, testovi padaju iako mejl radi, što je lažni pozitiv. Komentar objašnjava zašto je tako urađeno, jer platforma ne čuva mejlove. Kompromis je prihvatljiv, ali treba da se zna.
- **Delimično ponavljanje.** `Moving_an_executed_job_is_rejected...` (integracioni) i `Executed_job_cannot_be_rescheduled` (jedinični) štite isto pravilo. Integracioni test dodaje proveru odgovora 400 i neizmenjene baze, pa je opravdan, ali bi taj prevod `DomainException` u 400 bilo dovoljno proveriti na jednom mestu.
- **Jedanaest jediničnih testova za isti uslov `EnsureScheduled`.** Ovo nije višak: svaki štiti poziv uslova iz druge metode, pa uklonjen poziv obara tačno jedan test.

##### 3. Nezavisnost testova

Ranije je u punom pokretanju palo pet testova u `Shared.Mail.Tests`. To je tačno broj integracionih testova u tom projektu (1 + 4), a četiri jedinična su prošla. Zato je verovatnije da je jednom pao zajednički `MailApiFactory` pri pokretanju (pravljenje baze ili migracije), nego sami testovi. Poruka greške nije sačuvana, pa ovo nije potvrđeno. Treba ga ponoviti: pun `dotnet test` pokrenut nekoliko puta zaredom.

##### 4. Šta je dobro i ne treba dirati

- Testovi poslova proveravaju i ishod u bazi i to da rukovalac nije pozvan, što je koordinacija servisa (`JobExecutionCommandTests.cs:34-47`).
- `Overview_shows_the_jobs_of_every_kind...` poredi tačan skup identifikatora, a ne samo broj.
- Arhitektonski testovi štite pravila iz `AGENTS.md`, koja se inače lako prekrše neprimećeno.
- Odbijanja bez prijave i sa pogrešnom ulogom postoje za sve komande, kako `backend/AGENTS.md` traži.
- Imena testova su rečenice o domenu.

Predlažem dva sledeća koraka: ponovo pokrenuti pun skup testova da vidimo da li se pad mejl testova ponavlja, pa na novoj grani zatvoriti rupe 1 i 2. Ostale bih zapisao kao poznate i odlučio da li ih vredi zatvarati.

Da li da sada pet puta zaredom pokrenem ceo `dotnet test`, da proverimo pad mejl testova?

---

### Student

Moze

---

### Agent

> *Agent je pokrenuo alat: Build once, then run the full backend test suite five times*

Pokrenuo sam build, a zatim pet punih `dotnet test` zaredom u pozadini. Svako pokretanje traje oko minut-dva. Za svako ću sačuvati ceo log, da poruka greške ovaj put ne nestane ako se pad ponovi. Javiću rezultat kad se završi.

---

### Student

Javi kad se završi

---

### Agent

Javiću čim se svih pet pokretanja završi. Do sada nisam dobio obaveštenje.

---

### Student

Kakvo je stanje testova?

---

### Agent

> *Agent je pokrenuo alat: Show progress of the five test runs*

> *Agent je pokrenuo alat: Read the Games failure messages from runs 2 and 4*

> *Agent je pokrenuo alat: Show the full stack and which Games test classes failed*

Četiri od pet pokretanja su gotova, peto još traje.

| Pokretanje | Rezultat |
|---|---|
| 1 | sve prošlo |
| 2 | `Games.Tests`: 250 od 508 palo |
| 3 | sve prošlo |
| 4 | `Games.Tests`: 250 od 508 palo, isto kao u 2 |

`Shared.Mail.Tests` je prošao svih četiri puta.

**Uzrok je pronađen i nije u samim testovima.** Svih 250 testova pada na istom mestu, zbog prekoračenja vremena:

```
Npgsql.NpgsqlException : Exception while reading from stream
---- System.TimeoutException : Timeout during reading attempt
   at Shared.Tests.ExplorerApiFactory.RecreateDatabase() ... ExplorerApiFactory.cs:line 161
   at Games.Tests.Integration.GamesApiFactory..ctor()
```

Red 161 je `DROP DATABASE IF EXISTS ... WITH (FORCE)` u zajedničkoj fabrici. `dotnet test` pokreće svih devet test projekata istovremeno. Svaki na početku briše i ponovo pravi svoju bazu na istom PostgreSQL serveru, a PostgreSQL te naredbe izvršava jednu po jednu. Kad se naredba zaglavi duže od podrazumevanih 30 sekundi Npgsql-a, fabrika tog projekta ne nastane. Zato padaju svi integracioni testovi tog projekta (250), a jedinični (258) prolaze. Oba neuspešna pokretanja su trajala 33–35 s, što odgovara tom roku.

Ovo potvrđuje i raniji pad pet `Shared.Mail.Tests`: to su bili tačno svi integracioni testovi tog projekta. Mehanizam je isti, samo je tada „izgubio” drugi projekat.

**Šta to znači za analizu.** Ovo nije slab test nego krhko okruženje testova. Šteta je ipak stvarna: lekcija o kvalitetu testa kaže da tim koji navikne da crven test ne znači grešku prestaje da čita testove. Pad svakog drugog punog pokretanja je upravo to.

**Predlog ispravke.** Ispravka je u `Shared/Shared.Tests/ExplorerApiFactory.cs`, a to je platformski fajl. Na naredbe u `RecreateDatabase` treba postaviti duži rok, na primer `command.CommandTimeout = 120;`. Druga mogućnost je ukidanje roka, sa `0`. Naredba tada čeka svoj red umesto da odustane. Ponašanje testova se ne menja, samo prestaju lažni padovi.

Javiću rezultat petog pokretanja čim se završi. Zatim mogu na novoj grani da napravim ovu ispravku, zajedno sa testovima za rupe 1 i 2 iz analize, ako želiš.

---

### Sistem

*Pozadinsko pokretanje testova je završeno.*

---

### Agent

> *Agent je pokrenuo alat: Show the fifth test run result*

Peto pokretanje je prošlo bez ijednog pada. Konačni rezultat je 3 od 5 punih pokretanja zeleno.

| Pokretanje | Rezultat |
|---|---|
| 1, 3, 5 | svih 1356 testova prošlo |
| 2, 4 | 250 integracionih testova u `Games.Tests` palo, svi u `RecreateDatabase` (`ExplorerApiFactory.cs:161`) |

Drugih padova nije bilo. Svi testovi iz platformskog dela (`Shared.*` i `Host.Tests`) prošli su svih pet puta. Zaključak se time ne menja. Pad zavisi od toga koji projekat zakasni na zajednički PostgreSQL dok se baze prave, a ne od koda testova.

Celi logovi su sačuvani, ako ti zatrebaju:
- `<privremeni direktorijum sesije>\run2.log`
- `<privremeni direktorijum sesije>\run4.log`

Predlog za sledeći korak je i dalje isti. Na novoj grani od `development`-a:
1. U `Shared/Shared.Tests/ExplorerApiFactory.cs` (platformski fajl) naredbe u `RecreateDatabase` dobijaju duži rok.
2. Test: posao čiji rukovalac padne ostaje `Scheduled` (rupa 1).
3. Test: health check javlja `Unhealthy` kad baza nije dostupna (rupa 2).

Da napravim granu i ove tri izmene, bez commit-a dok ih ne pregledaš?

---

### Student

Moze

---

### Agent

> *Agent je pokrenuo alat: Check tree, read health check class and test-double rules*

> *Agent je pokrenuo alat: Create the branch and check test project references and seed usage*

Now the three edits. First the factory (platform file), then the failing handler with its seed and test.

---

### Agent

> *Agent je pokrenuo alat: Edit*

> *Agent je pokrenuo alat: Edit*

> *Agent je pokrenuo alat: Edit*

> *Agent je pokrenuo alat: Edit*

> *Agent je pokrenuo alat: Edit*

> *Agent je pokrenuo alat: Edit*

> *Agent je pokrenuo alat: Write*

> *Agent je pokrenuo alat: Build and run jobs and host test projects*

Both pass. Now I check that the new tests actually catch the breakage they target: I break the production code temporarily, run, then restore it.

---

### Agent

> *Agent je pokrenuo alat: Temporarily break both rules, run the tests, then restore the code*

> *Agent je pokrenuo alat: Run the full backend test suite five times with the fix*

Izmene su na grani `platforma/stabilnost-testova`, napravljenoj od svežeg `development`-a. Commit još nisam napravio.

#### Šta je izmenjeno

**1. Rok čekanja pri pravljenju test baze** (`Shared/Shared.Tests/ExplorerApiFactory.cs`, platformski fajl):
```csharp
// dotnet test starts every test assembly at once, and PostgreSQL runs their DROP and CREATE
// DATABASE one after another. A longer timeout (in seconds) than Npgsql's 30 lets an assembly
// wait its turn instead of failing all its integration tests.
command.CommandTimeout = 120;
```

**2. Rupa 1: posao čiji rukovalac padne ostaje zakazan** (`Shared.Jobs.Tests`).
- `RecordingJobHandler` za jedan poznati subjekat zabeleži poziv, pa baci izuzetak. I dalje je to jedina zamena koju `backend/AGENTS.md` dozvoljava za poslove; nisam dodao novu.
- Novi seed `ScheduledFailingRecordingJob`.
- Novi test `Job_whose_handler_fails_stays_scheduled_so_it_can_run_again` proverava da je status `Scheduled` i da `ExecutedAt` nije upisan.

**3. Rupa 2: health check bez baze javlja `Unhealthy`** (`Host.Tests/Integration/HealthCheckQueryTests.cs`).
- Novi test `Backend_is_unhealthy_when_it_cannot_reach_the_database` poziva `DatabaseHealthCheck` direktno, sa vezom ka bazi koja ne postoji.
- Kroz HTTP ovo ne može da se proveri: aplikacija bez baze ne može ni da se pokrene, jer migracije idu pri startu.

#### Provere

- `dotnet build` prolazi bez grešaka i upozorenja. `Shared.Jobs.Tests` prolazi 32/32, a `Host.Tests` 65/65.
- **Proba kvarom.** Privremeno sam pokvario proizvodni kod:
  - `SaveChangesAsync` sam premestio pre poziva rukovaoca;
  - u `catch` sam vratio `Healthy` umesto `Unhealthy`.

  U oba slučaja je pao tačno novi test i nijedan drugi. Tako se vidi da te kvarove ranije ništa nije hvatalo. Kod je posle toga vraćen, što `git status` potvrđuje.
- **Ispravka roka.** Sada se pet punih pokretanja izvršava u pozadini. Pre ispravke su dva od pet pala, pa ću rezultat javiti kad se završe. Tek tada znamo da li ispravka zaista radi.

Kada rezultat stigne, odlučićemo o commit-u.

---

### Sistem

*Pozadinsko pokretanje testova je završeno.*

---

### Agent

> *Agent je pokrenuo alat: Summarize the five runs after the fix*

Duži rok čekanja je rešio problem: sa ispravkom je svih 5 punih pokretanja prošlo bez ijednog pada. Pre ispravke su 2 od 5 pokretanja padala.

| | Pre ispravke | Posle ispravke |
|---|---|---|
| Zelena puna pokretanja | 3 od 5 | 5 od 5 |
| Pad u `RecreateDatabase` | 2 puta, po 250 testova | nijednom |

Svaki od 9 test projekata je svaki put prošao, ukupno 1358 testova. To je 1356 starih i 2 nova testa. Pet pokretanja ne dokazuje da pad više nikad ne može da se desi. Ali pre ispravke je padalo svako drugo pokretanje, pa je ovo jak znak da je uzrok otklonjen.

Na grani `platforma/stabilnost-testova` su izmene u pet fajlova; nijedna još nije u commit-u:
- `backend/Shared/Shared.Tests/ExplorerApiFactory.cs` (platformski fajl);
- `backend/Shared/Shared.Jobs.Tests/Integration/RecordingJobHandler.cs`;
- `backend/Shared/Shared.Jobs.Tests/Integration/Seeds/ScheduledJobSeed.cs`;
- `backend/Shared/Shared.Jobs.Tests/Integration/JobExecution/JobExecutionCommandTests.cs`;
- `backend/Host.Tests/Integration/HealthCheckQueryTests.cs`.

U `backend/AGENTS.md` piše da zamena za poslove „records each call”. To i dalje važi, samo sada za jedan subjekat i baca izuzetak. Smatram da opis zbog toga ne treba menjati, jer i dalje postoji samo ta jedna zamena.

Iz analize su ostale nezatvorene rupe 3–7: filter neuspelih poslova, detalji posla, periodični poslovi, nepoznat primalac mejla i provera da `Identity` ne zavisi od modula. Za njih predlažem da ih zapišemo kao poznate, pa da odlučimo koje vredi zatvoriti. Najteža za testiranje je rupa 3.

Da napravim jedan commit ovih pet izmena na grani `platforma/stabilnost-testova`, pod tvojim imenom, bez slanja na GitHub?

---

### Student

Moze, napravi commit

---

### Agent

> *Agent je pokrenuo alat: Commit the five test changes*

Napravio sam commit `beed8ac` na grani `platforma/stabilnost-testova`, pod tvojim imenom. Nisam ga slao na GitHub.

Sledeći koraci su na tebi:
1. Pošalji granu sa `git push -u origin platforma/stabilnost-testova`.
2. Otvori PR prema `development`-u i napiši opis. U njemu treba da piše:
   - **Uzrok pada:** svi test projekti istovremeno prave svoje baze na istom PostgreSQL serveru, pa je naredba `DROP DATABASE` prekoračivala podrazumevani rok od 30 sekundi.
   - **Dokaz ispravke:** pre ispravke su 3 od 5 punih pokretanja bila zelena, a posle 5 od 5.
   - **Novi testovi:** pokrivaju dve rupe, rukovalac posla koji padne i health check bez baze. Oba testa sam proverio namernim kvarom u proizvodnom kodu i oba su pala.

Rupe 3–7 iz analize su i dalje otvorene. Kad budeš hteo, odlučićemo koje vredi zatvoriti.

---

### Student

Da li je za zadatak "Analiza kvaliteta softvera uz agente" potrebno još nešto osim odbrane?

---

### Agent

> *Agent je pokrenuo alat: Grep*

> *Agent je pokrenuo alat: Search docs for the assignment description*

Ne mogu to pouzdano da kažem, jer opisa zadatka „Analiza kvaliteta softvera uz agente” nema u repozitorijumu. Pretražio sam `docs/`, `README.md`, `.github/` i `.workspace/` i ne pominje se ni zadatak ni odbrana. Šta se predaje određuje tekst zadatka ili asistentkinja, pa ne bih nagađao.

Ono što je urađeno može da se pokaže iz same grane i poruka:
- **analiza:** pravila koja nijedan test ne štiti (rupe 1–7), slabosti postojećih testova, dobri primeri;
- **dokaz o padovima:** pre ispravke su 3 od 5 punih pokretanja bila zelena, posle 5 od 5;
- **zatvorene rupe 1 i 2:** proverene namernim kvarom u proizvodnom kodu;
- **commit:** `beed8ac` na grani `platforma/stabilnost-testova`.

U repozitorijumu postoji i vreština `/psw-izvoz-razgovora`. Ona pakuje razgovore sa agentom u arhivu za predaju po uputstvima istraživanja. Ako zadatak traži predaju razgovora, verovatno je to taj korak. Pokreće se samo kad je ti ukucaš.

Možeš li da nalepiš tekst zadatka, pa da proverim šta od njega još nije pokriveno?

---

### Student

Analiza kvaliteta softvera uz agente
Cilj zadatka je da isprobaš rad sa agentskom tehnologijom van standardnog zahtevi/dizajn/implementacija ciklusa.

Biraš jednu vrstu analize koju sprovodiš nad svojim repozitorijumom:

Upotrebljivost korisničkog interfejsa
Performanse serverske ili klijentske aplikacije
Lakoća održavanja serverske ili klijentske aplikacije
Efektivnost automatskih testova da pronađu regresije
Bezbednost kompletne aplikacije
Za rešavanje zadatka je potrebno izdvojiti okvirno jedan fokusiran sat da se sprovede sledeći algoritam:

Kažeš agentu da želiš da sprovedeš određenu analizu i tražiš od njega da ti pomogne da preciziraš kakav oblik analize da sprovedeš. Za to te može služiti prompt poput:
Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.

Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.
Po potrebi tražiš dodatna objašnjenja i primere (npr. kroz /btw) da razumeš sve što treba. Zatim tražiš da se analiza pokrene za date kriterijume, gde pored identifikovanih problema tražiš i predlog rešenja.
Kada dobiješ rezultate analize, uhvati se problema koji te najviše interesuje i traži da ti agent detaljnije objasni šta je problem i kako bi rešenje izgledalo. Ovo možeš realizovati kroz više razmena i slobodno usmeri konverzaciju sa svojim idejama vezanim za problem i moguće rešenje.
Na odbrani ćeš asistentu u tri minuta objasniti:

Kakvu si analizu sproveo.
Šta je bio problem na koji si se fokusirao u koraku 3.
Šta je rešenje tog problema.


 evo tekst

---

### Agent

Po ovom tekstu se ne predaje ništa osim odbrane. Zadatak ne traži ni commit, ni PR, ni izveštaj u fajlu. Ono što smo uradili već ga uglavnom pokriva:

| Korak zadatka | Stanje |
|---|---|
| 1. Agent pomaže da se precizira analiza | urađeno: tvoj prompt i objašnjenje šta treba analizirati |
| 2. Dodatna objašnjenja po potrebi, pa analiza sa predlozima rešenja | analiza i predlozi su urađeni; dodatna pitanja nisi postavljao, a to je i „po potrebi” |
| 3. Detaljnije razmene o problemu koji te najviše zanima, uz tvoje ideje | **slabije pokriveno**: problem smo rešili, ali ga nismo razgovarali |

Korak 3 je i ono o čemu na odbrani pričaš. Do sada sam ja predlagao, a ti si odgovarao „može”. Zadatak traži da ti usmeravaš razgovor svojim idejama. Zato predlažem još nekoliko razmena o jednom problemu, da ga zaista razumeš i odbraniš.

Imaš dva dobra kandidata:
- **Testovi koji nasumično padaju.** Ovo je najjača priča: uzrok je pronađen merenjem, a rešenje dokazano sa 3/5 → 5/5. Za razmenu ima dosta pitanja. Zašto PostgreSQL pravljenje baza izvršava jedno po jedno? Da li je duži rok najbolje rešenje? Alternative su da projekti ne rade paralelno, ili da sve koristi jednu bazu. Šta svaka od njih košta?
- **Pravila koja nijedan test ne štiti**, na primer rukovalac posla koji padne. Ovo je bliže pitanju „nabijena pokrivenost ili prava zaštita”. Proba kvarom je dobar dokaz.

Kostur za tri minuta, na primeru prvog problema:
1. **Analiza (30 s):** efektivnost testova u otkrivanju regresija, za platformski kod. Kriterijumi su bili zaštićena pravila, jačina provera, otpornost na refaktorisanje, pravi nivo i nezavisnost testova.
2. **Problem (1 min 30 s):** pun `dotnet test` pada u otprilike svakom drugom pokretanju. Uvek pada ceo integracioni deo jednog projekta, zbog roka od 30 s pri pravljenju test baze, dok devet projekata čeka na isti PostgreSQL. Šteta je to što tim koji navikne na lažno crvene testove prestaje da im veruje.
3. **Rešenje (1 min):** duži rok čekanja u zajedničkoj fabrici testova. Dokaz je 3/5 pre i 5/5 posle. Pomeni i alternative i zašto ova ima najmanji trošak.

Koji od ta dva problema želiš da uzmeš za korak 3 i odbranu?

---

### Student

Uzimam testove koji nasumično padaju. Prvo mi objasni zašto PostgreSQL DROP i CREATE DATABASE izvršava jedno po jedno, a obični upiti mogu paralelno.

---

### Agent

Prvo jedna ispravka. Ranije sam napisao da PostgreSQL te naredbe izvršava „jednu po jednu”. To je bilo preterano pojednostavljeno, a tvoje pitanje to dobro otkriva. PostgreSQL nema pravilo „samo jedan CREATE DATABASE odjednom”. Više takvih naredbi može da krene istovremeno, ali se otimaju o nekoliko zajedničkih resursa koje obični upiti skoro ne dodiruju. Zato se u praksi ponašaju kao da čekaju u redu.

Van baze znanja: kako PostgreSQL izvršava upite i pravi baze.

**Obični upit.** Svaka veza ima svoj serverski proces. Upit čita i menja nekoliko stranica tabele u zajedničkoj memoriji (shared buffers). Zaključava samo redove koje menja. Čitaoci i pisci se zbog MVCC-a uglavnom ne čekaju. Hiljadu veza koje rade nad različitim redovima zato stvarno radi paralelno: svaka dira mali deo podataka.

**Baza je direktorijum fajlova na disku, a ne red u tabeli.**
- `CREATE DATABASE` pravi kopiju šablonske baze `template1`, sa svim sistemskim tabelama, fajl po fajl. Pošto baza mora da preživi pad servera, kopija mora trajno da se zapiše. U novijim verzijama se ceo sadržaj šablona upisuje u WAL, dnevnik izmena. U starijem načinu (`FILE_COPY`) se traži checkpoint, odnosno upis svih izmenjenih stranica iz memorije na disk.
- `DROP DATABASE ... WITH (FORCE)` prvo prekida sve veze ka toj bazi i čeka da se njihovi procesi ugase. Zatim izbacuje stranice te baze iz zajedničke memorije i briše njen direktorijum.

**Gde se sudaraju:**
- **Disk i WAL.** Postoji jedan WAL i jedan disk. Devet istovremenih kopiranja šablona piše u isti dnevnik i na isti disk, pa svako traje mnogo duže nego kad radi samo.
- **Checkpointer je jedan proces.** Kada više naredbi traži checkpoint, one čekaju isti proces, a on radi jedan checkpoint za drugim.
- **Brave na nivou baze.** `CREATE DATABASE` zaključava šablon, a `DROP DATABASE` ciljnu bazu. Uz to se u istom trenutku dižu i migracije drugih test projekata, koje takođe pišu u WAL.

Naš slučaj ima još jedan bitan detalj. Svih devet projekata pravi bazu u **istih nekoliko sekundi** na početku pokretanja. Tako se sva ova skupa operacija nagomila odjednom, na lokalnom serveru na Windows-u. Kad redosled ispadne loše, nečija naredba pređe 30 sekundi i Npgsql odustane, iako bi uspela da je sačekala.

Za odbranu je važno šta je izmereno, a šta zaključeno:
- **Izmereno:** pad je uvek na `DROP DATABASE` u `RecreateDatabase`, posle prekoračenja roka. Sa dužim rokom je svih 5 pokretanja prošlo.
- **Zaključeno, ali neizmereno:** koji od tri resursa iz spiska pravi najveće čekanje.

To može da se izmeri. Dok pun `dotnet test` radi, jedan upit nad `pg_stat_activity` pokazuje na šta svaka veza čeka (`wait_event`). Zanima li te da to izmerimo, ili prelazimo na alternative za rešenje?

---

### Student

Mjerenje nije potrebno, prelazimo na alternative. Meni deluje da je duži rok samo zakrpa. Da li bi bilo bolje da test projekti ne rade paralelno ili da se baza ne pravi iznova svaki put, nego samo očiste tabele?

---

### Agent

Sumnja da je duži rok „samo zakrpa” je opravdana, ali je zakrpa nešto drugo. Zakrpa bi bila ponovni pokušaj posle pada, jer krije grešku. Ovde greške nema: posao pravljenja baze mora da se obavi i čekanje na red je ispravno ponašanje. Rok od 30 sekundi je samo proizvoljna granica posle koje Npgsql odustaje. Duži rok kaže „ova operacija pod opterećenjem traje duže, sačekaj je”.

Rizik ipak postoji. Ako server zaista zaglavi, pad stiže posle 120 s umesto posle 30 s. A ako se dodaju novi test projekti, gužva raste i 120 s može opet da ne bude dovoljno.

Van baze znanja: kako se pokreću test projekti i kako se priprema test baza. Lekcija o platformskom radnom okviru za testove opisuje `Reseed`, ali ne i ova dva izbora.

#### A: test projekti ne rade paralelno

Uključuje se jednim podešavanjem pokretača testova: najviše jedan test proces odjednom (`MaxCpuCount=1`). Gužve tada nema.

Cena je vreme. Sada svih devet projekata radi istovremeno, pa pun `dotnet test` traje koliko najduži projekat, oko 3–5 minuta. Jedan za drugim, trajao bi otprilike koliko svi zajedno, verovatno 8–12 minuta. To je moja procena, nisam je merio. Usporilo bi i lokalno pokretanje i CI na svakom PR-u, samo da bi se uklonilo nekoliko sekundi gužve na početku. Plaća se ceo tok rada za problem koji traje na startu.

#### B: baza se ne pravi iznova, samo se brišu tabele

Brisanje tabela već postoji: `Reseed` pre **svakog testa** prazni tabele i upisuje početne podatke. Baza se pravi iznova samo jednom po pokretanju, i to iz drugog razloga: da šema baze bude tačno ona koju opisuju migracije na trenutnoj grani.

Zamisli ovo bez ponovnog pravljenja:
1. Na jednoj grani pokreneš testove i migracija `AddTourRating` se primeni na test bazu.
2. Pređeš na granu bez te migracije, ili je, po protokolu za konflikte, obrišeš i napraviš iznova pod drugim imenom.
3. Test baza i dalje ima staru kolonu i zapis o staroj migraciji. Testovi rade nad šemom koja ne odgovara kodu. Pokretanje tada pada zbog migracije koje nema, ili, gore, prolazi nad pogrešnom šemom.

Ovim bi se nasumičan pad zamenio pogrešnim rezultatom koji zavisi od toga šta si ranije pokretao. To je teže primetiti nego crveni test. Moglo bi da se upoređuju migracije, pa da se baza pravi iznova samo kad se razlikuju. To je, međutim, nov kod u platformi, a i dalje bi radio kada se dve grane razlikuju.

#### C: red čekanja za pravljenje baza

Postoji i treća mogućnost, između ove dve. Pre pravljenja baze projekat uzme zajedničku bravu na serveru (PostgreSQL advisory lock), pa projekti prave baze strogo jedan po jedan, a testove i dalje izvršavaju paralelno. Ovo je „pravi” red čekanja umesto prećutnog čekanja kroz rok. Postaje vredno ako 120 s jednom prestane da bude dovoljno, jer gužvu uklanja potpuno, a ne samo strpljivo čeka da prođe.

| | Uklanja uzrok | Cena |
|---|---|---|
| Duži rok | ne, ali čeka ispravno | jedan red; spor pad ako server zaista zaglavi |
| A: bez paralelnog rada | da | pun skup testova traje otprilike 2–3 puta duže |
| B: samo brisanje tabela | da | šema može da ne odgovara grani, pa rezultati postaju pogrešni |
| C: red za pravljenje baza | da | dvadesetak redova u fabrici |

Moja preporuka je da duži rok ostane, a da se C napravi kad se gužva vrati.

Na odbrani je najjače da objasniš zašto B izgleda kao najbolje rešenje, a zapravo je najrizičnije. Šta od ovoga ti deluje ubedljivo, a gde se ne slažeš?

---

### Student

Ubedljivo mi je da B izgleda najjednostavnije, ali je najrizičnije, jer bi testovi mogli da prođu nad pogrešnom šemom, a to je gore od crvenog testa. A mi je preskupo zbog vremena na svakom PR-u. Slažem se da duži rok ostane. Ovo je dovoljno?

---

### Agent

Da, dovoljno je. Prošao si sve korake zadatka:
- precizirao si analizu;
- dobio si nalaze sa predlozima rešenja;
- izabrao si jedan problem i razumeo njegov uzrok;
- uporedio si alternative i sam odlučio, uz obrazloženje.

Tvoja dva zaključka su upravo jezgro odbrane: B je najrizičnije jer pogrešna šema daje lažno zelen rezultat, a A je preskupo zbog vremena na svakom PR-u.

#### Za tri minuta

1. **Kakva analiza (30 s).** Efektivnost automatskih testova da pronađu regresije, na platformskom kodu (`Shared.*`, `Host.Tests`). Nisam gledao pokrivenost, nego da li je svako pravilo zaštićeno, koliko su provere jake, da li testovi padaju bez razloga i da li su nezavisni.

2. **Problem (1 min 15 s).** Pun `dotnet test` je padao otprilike svaki drugi put. Merenje: 3 od 5 pokretanja zeleno. Svaki put pada ceo integracioni deo jednog projekta, a jedinični testovi prolaze, pa greška nije u testovima nego u pripremi. Devet projekata istovremeno pravi svoje test baze na istom PostgreSQL-u. Pravljenje baze je skupa operacija na disku, pa se zagušuju i naredba prekorači rok od 30 sekundi. Šteta: tim koji navikne na lažno crvene testove prestaje da im veruje.

3. **Rešenje (1 min 15 s).** Duži rok čekanja pri pravljenju test baze, jedan red u zajedničkoj fabrici. Posle toga je 5 od 5 pokretanja zeleno. Odbacio sam dve alternative:
   - pokretanje projekata jedan za drugim uklanja gužvu, ali utrostručuje vreme na svakom PR-u;
   - brisanje tabela umesto ponovnog pravljenja baze izgleda najjednostavnije, ali posle promene grane testovi mogu da rade nad šemom koja ne odgovara kodu i da prođu, a to je gore od crvenog testa.

   Ako gužva poraste sa novim modulima, sledeći korak je red čekanja za pravljenje baza.

Ako asistent pita šta još nije urađeno: rupe 3–7 iz analize su zapisane, ali nisu zatvorene.

---

### Student

close
