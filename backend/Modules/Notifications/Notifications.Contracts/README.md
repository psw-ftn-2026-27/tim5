# Slanje notifikacija

Modul Notifications čuva notifikacije korisnika i prikazuje ih na stranici `/notifications`,
sa brojem nepročitanih u zaglavlju. Tvoj modul samo kaže kome, šta i kuda vodi; kako
notifikacija stiže do korisnika nije tvoja briga.

## Kontrakt `INotificationsApi`

```cs
public interface INotificationsApi
{
    Task SendAsync(Guid recipientId, NotificationType type, string title, string text, string? link);
}

public enum NotificationType { Payment, Club, Announcement, Challenge }
```

- `recipientId`: identifikator korisnika kome je notifikacija namenjena.
- `type`: jedan tip sa spiska. Nov tip dodaje platformski tim, na zahtev.
- `title`, `text`: obavezni; korisnik ih vidi u spisku, pa neka budu razumljivi bez klika.
- `link`: adresa stranice na klijentu koja počinje sa `/` (npr. `/payment/wallet`), ili
  `null` kada notifikacija nikuda ne vodi. Spoljna adresa (`https://...`, `//...`) se odbija.

Prazan naslov ili tekst i neispravan link bacaju `DomainException`.

## Kako da pošalješ notifikaciju

1. Zatraži od platformskog tima referencu na `Notifications.Contracts` iz projekta
   `<Modul>.Application` (vidi `docs/protocols/zahtevi-platformskom-timu.md`).
2. Primi `INotificationsApi` kroz konstruktor servisa koji izvršava komandu, kao svaki drugi
   kontrakt.
3. Pozovi `SendAsync` **posle** `SaveChangesAsync` svoje komande. Notifikacija se čuva u
   transakciji modula Notifications, a ne u tvojoj, pa poziv posle čuvanja znači da
   korisnik nikad ne dobije notifikaciju o nečemu što nije sačuvano.

Primer, uplata na novčanik u modulu Payment:

```cs
public async Task DepositAsync(Guid touristId, Guid administratorId, DepositDto dto)
{
    // ... učitaj novčanik, pozovi domensku metodu ...
    await _unitOfWork.SaveChangesAsync();

    await _notificationsApi.SendAsync(
        touristId,
        NotificationType.Payment,
        "Uplata na novčanik",
        $"Na tvoj novčanik je uplaćeno {dto.Amount} AC.",
        "/payment/wallet");
}
```

## Stranica na koju vodi link

Klik na notifikaciju vodi na adresu iz `link`. Modul Notifications ne zna da li objekat
na toj adresi još postoji (klub je možda obrisan). Zato stranica tvog modula na koju link
vodi mora sama da prikaže razumljivu poruku kada objekat ne postoji, kao i za svaku
nepostojeću adresu.
