# Pozadinski poslovi (Shared.Jobs)

Projekat `Shared.Jobs` je platformski mehanizam za zakazivanje pozadinskih poslova. Modul njime zakazuje ponašanje koje zavisi od vremena, na primer promenu stanja ekipe, istek cilja ili kraj popusta. Posao se izvrši u zadatom trenutku, pouzdano i najviše jednom uspešno, a modul za to ne piše sopstvenu infrastrukturu. Poslove čuva i izvršava biblioteka Hangfire, ali je modul ne vidi i ne zavisi od nje.

Projekat je u vlasništvu platformskog tima. Timovi ga koriste, ali ga ne menjaju i ne referenciraju.

## Šta modul vidi

Modul vidi samo projekat `Shared.Jobs.Contracts`, koji ne referencira ništa. Projekat `Application` svakog modula ga već referencira, pa tim ne menja `.csproj`. U njemu su tri interfejsa:

- `IJobScheduler` je jedini interfejs kroz koji modul zakazuje, pomera i otkazuje poslove i definiše periodične poslove.
- `IJobHandler` je obrada jednokratnog posla jedne vrste. Piše je modul.
- `IPeriodicJobHandler` je obrada periodičnog posla jedne vrste. Piše je modul.

Posao određuju njegova **vrsta** i **predmet**. Vrsta je tekst koji modul bira, a dobro je da počne imenom modula, na primer `social.team-expiry`. Predmet je identifikator onoga na šta se posao odnosi, na primer ekipe. Jedna vrsta i jedan predmet određuju tačno jedan posao, i to trajno: izvršen ili otkazan posao se ne zakazuje ponovo.

## Zakazivanje i pomeranje posla

Servis modula prima `IJobScheduler` kroz konstruktor, kao kontrakt bilo kog drugog modula, i poziva ga pre svog jedinog čuvanja:

```csharp
await _jobScheduler.ScheduleJobAsync("social.team-expiry", team.Id, team.ExpiresAt);
```

Ako posao iste vrste i predmeta već postoji, isti poziv ga pomera na novo vreme i ne pravi nov posao. Zato zakazivanje i pomeranje nisu dve metode. Vreme se zadaje u UTC-u. Vreme koje je već prošlo nije greška: takav posao se izvrši odmah.

Ako je posao već izvršen, otkazan ili neuspešan, pomeranje se odbija izuzetkom `DomainException`, koji middleware pretvara u odgovor 400.

## Otkazivanje posla

```csharp
await _jobScheduler.CancelJobAsync("social.team-expiry", team.Id);
```

Otkazan posao se ne izvršava. Otkazivanje posla koji ne postoji završava se izuzetkom `NotFoundException`, a otkazivanje izvršenog, već otkazanog ili neuspešnog posla izuzetkom `DomainException`.

Zakazani posao se čuva u šemi `jobs`, u transakciji platforme, a ne u transakciji modula. Ako modul posle zakazivanja ne uspe da sačuva svoje promene, posao ostaje zakazan. To je isti prihvaćeni jaz konzistentnosti kao kod svakog poziva drugog modula (odeljak Events u `backend/AGENTS.md`), pa se za njega ne pišu kompenzacioni mehanizmi. Obrada zato uvek proverava stanje agregata pre nego što ga promeni.

## Obrada posla

Za svaku vrstu koju zakazuje, modul piše obradu u svom `Application` projektu, u direktorijumu slučaja korišćenja kome posao pripada:

```csharp
public sealed class TeamExpiryJobHandler : IJobHandler
{
    private readonly ITeamRepository _teamRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TeamExpiryJobHandler(ITeamRepository teamRepository, IUnitOfWork unitOfWork)
    {
        _teamRepository = teamRepository;
        _unitOfWork = unitOfWork;
    }

    public string Kind => "social.team-expiry";

    public async Task ExecuteAsync(Guid subjectId)
    {
        var team = await _teamRepository.GetAsync(subjectId);
        team.Expire(DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }
}
```

Obrada je komanda kao i svaka druga: učita agregat, pozove njegovu metodu i sačuva jednom. Modul je registruje u svojoj metodi `AddXxxModule`:

```csharp
services.AddScoped<IJobHandler, TeamExpiryJobHandler>();
```

Pravila za obradu:

- Platforma ne preskače zakasnele poslove. Da li kasno izvršenje još ima smisla, odlučuje obrada, odnosno agregat koji ona poziva.
- Hangfire izvršava posao bar jednom. Platforma zato beleži uspešno izvršenje i odbija ponovno, ali obrada ipak treba da podnese i ponovljen poziv.
- Neuspešna obrada se ponavlja najviše tri puta, a svaka greška se beleži u logu. Ako obrada pukne, platforma ne beleži izvršenje, pa sledeći pokušaj ponovo poziva obradu.
- Posao čija obrada ne uspe ni posle svih ponavljanja postaje **neuspešan**. Administrator ga vidi na pregledu poslova i može ručno da ga pokrene još jednom (odeljak Pregled poslova). Modul ga ne može ni pomeriti ni otkazati.

## Periodični posao

Periodični posao se izvršava u zadatom ritmu, jednom u svakom periodu. Modul piše `IPeriodicJobHandler`, isto kao jednokratnu obradu, ali bez predmeta, i registruje ga u `AddXxxModule`:

```csharp
services.AddScoped<IPeriodicJobHandler, LeaderboardRefreshJobHandler>();
```

Definiciju zadaje kod, ne korisnik. Modul je zadaje iz svog inicijalizatora (`<Name>ModuleInitializer`) pri pokretanju servera:

```csharp
var jobScheduler = scope.ServiceProvider.GetRequiredService<IJobScheduler>();
jobScheduler.DefinePeriodicJob("social.leaderboard-refresh", TimeSpan.FromMinutes(15));
```

Nova definicija iste vrste zamenjuje raniju, pa ponovno pokretanje servera ne pravi duplikat. Razmak mora biti ceo broj minuta koji deli sat (1, 2, 3, 4, 5, 6, 10, 12, 15, 20 ili 30 minuta) ili ceo broj sati koji deli dan (1, 2, 3, 4, 6, 8, 12 ili 24 sata). Za svaki drugi razmak server se ne pokreće.

## Pregled poslova

Administrator na stranici `/platform/jobs` vidi poslove svih modula i periodične poslove, otvara detalje neuspešnog posla i ručno ga ponovo pokreće. Krajnje tačke koristi samo `administrator`:

- `GET api/platform/jobs?page=1&pageSize=20` vraća stranicu poslova svih modula, od najnovijeg, sa vrstom, predmetom, vremenom i stanjem, i sve periodične poslove sa poslednjim izvršavanjem.
- `GET api/platform/jobs/{id}` vraća zabeležene greške i broj pokušaja posla.
- `POST api/platform/jobs/{id}/retry` ponovo pokreće neuspešan posao. Posao se vraća u zakazan, a Hangfire-u se ponovo predaje isti posao, pa nov posao ne nastaje. To je jedan pokušaj, bez novih automatskih ponavljanja: ako uspe, posao je izvršen, a ako ne uspe, ponovo je neuspešan, uz novu zabeleženu grešku.

Greške i broj pokušaja se ne čuvaju u agregatu `ScheduledJob`, nego se čitaju iz Hangfire-a, koji ih beleži za svaki pokušaj.

## Elementi projekta

Projekat je, kao i `Identity`, jedan projekat podeljen na tri direktorijuma koji odgovaraju slojevima funkcionalnog modula.

- `Api` sadrži `JobsDemoController` pod adresom `api/platform/jobs-demo`, `JobsOverviewController` pod adresom `api/platform/jobs` i metodu `AddJobSchedulingControllers`.
- `Core` sadrži servis `JobSchedulingService`, koji implementira `IJobScheduler`, i servis `JobExecutionService`, koji izvršava poslove kada ih Hangfire pozove. Odvojeni su da bi obrada modula smela da koristi `IJobScheduler`. `JobExecutionService` beleži i neuspeh posla koji je potrošio sva ponavljanja. Grupa `JobsOverview` sadrži upitnu klasu `JobsOverviewQueries` i servis `JobsOverviewService` za ručno ponovno pokretanje. Tu su i upitna klasa `JobsDemoQueries`, obrade probnih poslova i interfejsi repozitorijuma i Hangfire adaptera.
- `Infrastructure` sadrži `JobsDbContext` na šemi `jobs`, sa migracijama u `Persistence/Migrations`, i Hangfire adapter u direktorijumu `Hangfire`. U adapteru je i filter `JobFailureFilter`, koji posle poslednjeg neuspešnog pokušaja posla poziva beleženje neuspeha. Hangfire sam pravi svoje tabele u šemi `hangfire`. Tu su i metoda `AddJobScheduling` i inicijalizator, koji primenjuje migracije i definiše probni periodični posao.

Zakazani jednokratni posao je deljeni agregat `ScheduledJob` u `Shared.Domain/Jobs`. On čuva pravila: izvršen, otkazan ili neuspešan posao ne može da se pomeri, otkaže ni ponovo izvrši; neuspešnim postaje samo zakazan posao, a ručno se ponovo pokreće samo neuspešan.

## Probni poslovi

Funkcionalnost se pokazuje na demo stranici `/platform/jobs-demo`, koju koristi samo `administrator`. Stranica zakazuje, pomera i otkazuje probne poslove vrste `platform.demo` preko istih komandi koje koriste moduli. Krajnje tačke su:

- `GET api/platform/jobs-demo` vraća probne poslove sa vremenom i stanjem i poslednje izvršavanje periodičnog probnog posla `platform.demo-periodic`, koji se izvršava svakog minuta.
- `PUT api/platform/jobs-demo/jobs/{subjectId}` sa telom `{ "runAt": "..." }` zakazuje probni posao ili ga pomera.
- `DELETE api/platform/jobs-demo/jobs/{subjectId}` otkazuje probni posao.

## Testovi

Testovi su u projektu `Shared.Jobs.Tests`. Hangfire server je isključen u svakoj testnoj aplikaciji podešavanjem `Jobs:RunServer` u klasi `ExplorerApiFactory`, pa se tokom testa nijedan posao ne izvršava u pozadini. Servis `JobExecutionService` se za izvršavanje posla i beleženje neuspeha poziva direktno iz test fabrike. Fabrika projekta registruje probnu obradu vrste `test.recording`, koja beleži pozive. To je jedini dozvoljeni izuzetak od pravila o test dvojnicima (`backend/AGENTS.md`, Testing).

## Testiranje poslova u modulu

Modul ne vidi `JobsDbContext` ni šemu `jobs`. Poslove u testu zadaje, posmatra i obrađuje kroz tri metode klase `ExplorerApiFactory` iz projekta `Shared.Tests`, koji test projekat modula već referencira. U testovima se nijedan posao ne izvršava sam, jer je Hangfire server isključen. Zato test zakazivanja proverava stanje i vreme posla, a posledicu posla proverava test obrade.

**Početno stanje.** Modul koji koristi poslove uvek poziva `ReseedJobs` u konstruktoru svog `BaseIntegrationTest`, pored `Reseed` za svoju bazu. Metoda pre svakog testa briše sve poslove i upisuje zadate, pa nijedan test ne zatiče poslove prethodnog. Modul koji nema zakazane poslove u početnom stanju poziva je sa `[]`:

```csharp
Factory.Reseed<PaymentDbContext>(PaymentSeed.All);
Factory.ReseedJobs(PaymentJobSeed.All);
```

Zakazani poslovi su imenovane instance `ScheduledJob` u seed klasi modula, napravljene kroz konstruktor i metode agregata, kao i svaki drugi seed. Spoljni identifikator posla je izmišljen brojčani tekst, kao u `Shared.Jobs.Tests`:

```csharp
public static readonly ScheduledJob ScheduledDiscountEnd = new(
    "payment.discount-end",
    DiscountSeed.ActiveDiscount.Id,
    new DateTime(2030, 1, 10, 9, 0, 0, DateTimeKind.Utc),
    "910001");
```

**Test zakazivanja.** Akcija je HTTP zahtev komande koja zakazuje, pomera ili otkazuje posao. Posao se zatim čita metodom `GetScheduledJob(kind, subjectId)`, koja vraća `ScheduledJobView(Status, RunAt)` ili `null` kad posla nema i ništa ne menja:

```csharp
var job = Factory.GetScheduledJob("payment.discount-end", discountId);
job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, endsAt));
```

**Test obrade.** Obrada nema HTTP ulaz, pa je akcija poziv `RunJobHandlerAsync(kind, subjectId)`. Metoda otvara scope i poziva `IJobHandler` te vrste, kao što to radi platforma kad posao dospe. Posledica se proverava u bazi modula, kroz `CreateContext`:

```csharp
await Factory.RunJobHandlerAsync("payment.discount-end", discount.Id);

using var assertContext = Factory.CreateContext<PaymentDbContext>();
```

Pokretanje obrade iz test fabrike i posmatranje kroz `GetScheduledJob` su izuzeci od pravila integracionih testova koji važe za sve module (`backend/AGENTS.md`, Testing).

Migracija se dodaje komandom:

```
dotnet ef migrations add X --project Shared/Shared.Jobs --startup-project Host.Api --context JobsDbContext --output-dir Infrastructure/Persistence/Migrations
```
