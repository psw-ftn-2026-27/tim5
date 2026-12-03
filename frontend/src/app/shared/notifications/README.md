# Broj nepročitanih notifikacija (`UnreadNotifications`)

Deljeni servis platformskog tima. Drži broj nepročitanih notifikacija prijavljenog korisnika,
koji zaglavlje aplikacije prikazuje pored zvona. Servis je `providedIn: 'root'`, pa broj
nadživljava svaku stranicu.

- Broj se učitava sam pri prijavi i nestaje pri odjavi, jer adresa njegovog `httpResource`-a
  zavisi od prijavljenog korisnika iz `core/auth`.
- `count()` je broj za prikaz, a `reload()` ga ponovo učitava sa servera.
- `reload()` poziva samo modul Notifications, posle svake svoje komande (označavanje,
  brisanje). Drugi moduli ga ne pozivaju i ne menjaju; notifikaciju šalju na serveru, kroz
  `INotificationsApi`.
