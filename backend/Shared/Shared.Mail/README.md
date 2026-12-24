# Slanje mejla (Shared.Mail)

Projekat `Shared.Mail` je platformski mehanizam za slanje mejla korisnicima platforme. Modul njime šalje obaveštenje sastavljeno iz šablona i podataka, na primer poziv u ekipu ili potvrdu kupovine. Korisnik ne čeka mail server, jer se mejl šalje u pozadini, a modul ne zna adrese korisnika, jer primaoce zadaje identifikatorom.

Projekat je u vlasništvu platformskog tima. Timovi ga koriste, ali ga ne menjaju i ne referenciraju.

## Šta modul vidi

Modul vidi samo projekat `Shared.Mail.Contracts`, koji ne referencira ništa. Projekat `Application` svakog modula ga već referencira, pa tim ne menja `.csproj`. U njemu je jedan interfejs, `IMailSender`, sa jednom metodom:

```csharp
void SendMail(string subject, string body, Dictionary<string, string> data, List<Guid> recipientIds);
```

Metoda prima naslov i telo šablona, podatke koji se u njih ubacuju i identifikatore korisnika kojima se mejl šalje.

## Pisanje šablona

Šablon su dva teksta, naslov i telo, u kojima se mesto za podatak piše imenom u vitičastim zagradama, na primer `{teamName}`. Ime sadrži samo slova, cifre i donju crtu. Isto mesto sme da se pojavi više puta i u naslovu i u telu.

Modul piše svoje šablone u kodu, kao konstante u direktorijumu slučaja korišćenja kome mejl pripada. Šabloni se ne čuvaju u bazi.

```csharp
private const string InvitationSubject = "Poziv u ekipu {teamName}";
private const string InvitationBody =
    "Zdravo,\n\n" +
    "pozvani ste u ekipu {teamName}. Poziv važi do {expiresAt}.\n";
```

Mejl je običan tekst, bez HTML-a. Podatke modul zadaje kao tekst, pa datum ili iznos sam formatira onako kako želi da ih korisnik vidi.

## Slanje mejla

Servis modula prima `IMailSender` kroz konstruktor, kao kontrakt bilo kog drugog modula, i poziva ga pre svog jedinog čuvanja:

```csharp
_mailSender.SendMail(
    InvitationSubject,
    InvitationBody,
    new Dictionary<string, string>
    {
        ["teamName"] = team.Name,
        ["expiresAt"] = team.InvitationExpiresAt.ToString("dd.MM.yyyy.")
    },
    [invitedUserId]);
await _unitOfWork.SaveChangesAsync();
```

Pravila slanja:

- Mejl se sastavlja odmah, u zahtevu modula. Ako za neko mesto u šablonu nije zadat podatak, ili je zadat prazan tekst, ceo mejl se odbija izuzetkom `DomainException`, koji middleware pretvara u odgovor 400, i nijedan mejl se ne šalje. Pošto se poziv nalazi pre čuvanja, odbijen mejl prekida i komandu modula.
- Adresu primaoca pronalazi servis za mejl. Modul je nikad ne dobija, a `IIdentityApi` je i ne nudi.
- Svaki primalac dobija zaseban mejl, koji se šalje kao zaseban pozadinski posao. Neuspeh kod jednog primaoca zato ne sprečava slanje ostalima i ne ponavlja slanje onima koji su mejl već dobili.
- Metoda ne čeka mail server, već samo preda mejlove za slanje. Da li je mejl zaista stigao modul ne saznaje. Nepostojeći korisnik ili pad mail servera vidi se samo u pozadini.
- Slanje se ponavlja i beleži po pravilima pozadinskih poslova (`Shared/Shared.Jobs/README.md`): neuspešno slanje se ponavlja najviše tri puta, a svaka greška se beleži u logu. Hangfire posao izvršava bar jednom, pa korisnik retko može dobiti isti mejl dvaput. Za obaveštenje je to prihvaćeno.
- Mejl se predaje za slanje u transakciji platforme, a ne u transakciji modula. Ako modul posle poziva ne uspe da sačuva svoje promene, mejl je ipak predat. To je isti prihvaćeni jaz konzistentnosti kao kod svakog poziva drugog modula (odeljak Events u `backend/AGENTS.md`).

## Lokalni razvoj

U lokalnom razvoju svi mejlovi idu na testni mail server Mailpit i nijedan ne stiže pravom primaocu. Mailpit prima mejl za bilo koju adresu i prikazuje ga u pregledaču.

Mailpit se preuzima sa stranice izdanja projekta Mailpit na GitHub-u i pokreće kao zaseban program, bez podešavanja (`mailpit`). Prima mejlove na portu `1025`, a pregled poslatih mejlova je na adresi `http://localhost:8025`. Podešavanje servera za razvoj je u odeljku `Mail` datoteke `Host.Api/appsettings.Development.json` (`Host`, `Port`, `From`). Vrednosti za produkciju su namerno prazne u `appsettings.json`.

Ako Mailpit nije pokrenut, slanje ne uspeva u pozadini, a Hangfire ga ponavlja i beleži grešku. Radnja korisnika time nije pogođena.

## Server

Na serveru nema Mailpit-a, pa mejlovi idu preko spoljnog SMTP servisa i stižu pravim primaocima. Odeljak `Mail` tada, pored `Host`, `Port` i `From`, ima i `Username` i `Password` naloga kod SMTP servisa i `EnableSsl`, koji uključuje šifrovanu vezu. Klasa `SmtpClient` podržava samo STARTTLS, a ne vezu šifrovanu od početka, pa SMTP servis mora da ga nudi, obično na portu `587`. Kada `Username` nije zadat, klasa `SmtpMailServer` se ne prijavljuje na server, pa Mailpit u lokalnom razvoju radi bez ovih podešavanja. Vrednosti za server se zadaju u `.env` na serveru (`compose.production.yaml`, odeljak „Postavljanje na server” u `README.md` u korenu repozitorijuma), a ne u repozitorijumu.

## Elementi projekta

Projekat je, kao i `Shared.Jobs`, jedan projekat podeljen na tri direktorijuma koji odgovaraju slojevima funkcionalnog modula.

- `Api` sadrži `MailDemoController` pod adresom `api/platform/mail-demo` i metodu `AddMailSendingControllers`.
- `Core` sadrži servis `MailSendingService`, koji implementira `IMailSender`, i servis `MailDeliveryService`, koji šalje mejl jednom primaocu kada ga Hangfire pozove. Tu su i interfejsi `IMailQueue` (veza sa Hangfire-om), `IMailServer` (veza sa mail serverom) i `IUserEmailDirectory`, kroz koji se čita adresa korisnika. Interfejs `IUserEmailDirectory` implementira projekat `Identity`, pa adresa ne prolazi ni kroz jedan modul. U direktorijumu `MailDemo` su probni šablon, DTO klase demo stranice, upitna klasa `MailDemoQueries` i interfejs `IDemoUserDirectory`, kroz koji demo stranica dobija spisak korisnika (identifikator i korisničko ime, najviše 50). I njega implementira projekat `Identity`, a odvojen je od `IUserEmailDirectory` da bi svaki interfejs služio jednoj grupi slučajeva korišćenja.
- `Infrastructure` sadrži Hangfire adapter u direktorijumu `Hangfire`, vezu sa mail serverom preko klase `SmtpClient` u direktorijumu `Smtp` i metodu `AddMailSending`. Hangfire podešava projekat `Shared.Jobs`; projekat `Shared.Mail` ga samo koristi.

Šablon je vrednosni objekat `MailTemplate` u `Shared.Domain/Mail`. On čuva pravila: naslov i telo nisu prazni, a mejl se ne sastavlja ako nedostaje podatak za neko mesto. Sastavljen mejl je `RenderedMail`.

Projekat nema šemu u bazi, jer se ništa ne čuva. Hangfire sam čuva predate mejlove dok ih ne pošalje.

## Probni mejl

Funkcionalnost se pokazuje na demo stranici `/platform/mail-demo`, koju koristi samo `administrator`. Stranica šalje probni šablon „Okupljanje ekipe” preko iste komande koju koriste moduli. Šablon ima mesta `{teamName}` i `{meetingTime}`.

- `GET api/platform/mail-demo/users` vraća najviše 50 korisnika, uređenih po korisničkom imenu, sa identifikatorom i korisničkim imenom. Adrese se ne vraćaju.
- `POST api/platform/mail-demo` sa telom `{ "recipientIds": ["..."], "data": { "teamName": "...", "meetingTime": "..." } }` predaje probni mejl za slanje svakom primaocu i vraća odgovor 204. Ako podatak nedostaje ili je prazan, vraća odgovor 400 sa porukom u polju `title`.

## Testovi

Testovi su u projektu `Shared.Mail.Tests`. Pravila šablona imaju jedinične testove. Slanje se testira kroz krajnju tačku demo stranice. Hangfire server je isključen u svakoj testnoj aplikaciji (`Jobs:RunServer` u klasi `ExplorerApiFactory`), pa predati mejl čeka u skladištu Hangfire-a, odakle ga test čita. Servis `MailDeliveryService` se za slanje jednom primaocu poziva direktno iz test fabrike. Fabrika projekta zamenjuje mail server probnim, koji beleži poslate mejlove umesto da ih šalje, jer je mail server spoljna zavisnost bez test instance (`backend/AGENTS.md`, Testing). Adresu korisnika daje pravi `Identity`, nad početnim podacima projekta `Identity.Tests`.
