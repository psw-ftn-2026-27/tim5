# Broj nepročitanih notifikacija (`UnreadNotifications`)

Deljeni servis platformskog tima. Drži broj nepročitanih notifikacija prijavljenog korisnika,
koji zaglavlje aplikacije prikazuje pored zvona, i vezu uživo preko koje server javlja da je
stigla nova notifikacija. Servis je `providedIn: 'root'`, pa broj i veza nadživljavaju svaku
stranicu.

- Broj se učitava sam pri prijavi i nestaje pri odjavi, jer adresa njegovog `httpResource`-a
  zavisi od prijavljenog korisnika iz `core/auth`.
- `count()` je broj za prikaz, a `reload()` ga ponovo učitava sa servera.
- `reload()` poziva samo modul Notifications, posle svake svoje komande (označavanje,
  brisanje). Drugi moduli ga ne pozivaju i ne menjaju; notifikaciju šalju na serveru, kroz
  `INotificationsApi`.

## Veza uživo

- Pri prijavi servis otvara SignalR vezu na `/hubs/notifications` sa tokenom korisnika iz
  `core/auth`, a pri odjavi je zatvara. Nova prijava otvara novu vezu sa novim tokenom.
  Vezu otvara i zatvara `effect()`, jer prijavljen korisnik tu upravlja nečim izvan stabla
  komponenti.
- Server šalje poruku `NotificationReceived` bez sadržaja. Ona samo javlja da je notifikacija
  stigla: servis tada ponovo učitava broj sa servera, a ne menja ga sam.
- Prekinuta veza se sama ponovo uspostavlja (`withAutomaticReconnect`). Posle ponovnog
  povezivanja servis takođe ponovo učitava broj, jer je u međuvremenu nešto moglo da stigne.
- `arrivals()` je signal koji se menja pri svakoj poruci i svakom ponovnom povezivanju.
  Stranica `my-notifications` ga čita u zahtevu svog spiska samo na prvoj stranici, pa se tada
  spisak sam ponovo učita; na kasnijim stranicama spisak ostaje isti.
- Ako se veza ne uspostavi (server ne radi, token ne važi), uživo ne stiže ništa, a aplikacija
  radi normalno: broj i spisak se vide pri sledećem učitavanju.
- U razvoju `ng serve` prosleđuje `/hubs` serveru preko `proxy.conf.json` (`"ws": true`).
