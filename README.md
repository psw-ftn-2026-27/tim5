# Explorer

Explorer je nastavni projekat: platforma za istraživanje turističkih sadržaja koju jedan tim studenata razvija kao modularni monolit (ASP.NET Core, Angular, PostgreSQL). Pre prvog rada pratite protokol [Podešavanje radne stanice](docs/protocols/podesavanje-radne-stanice.md). Gradivo koje pokriva predmet i koje razvijamo kroz rad na projektu je u [bazi znanja](docs/knowledge-base).

## Lokalno pokretanje

Za nativno pokretanje pratite protokol [Podešavanje radne stanice](docs/protocols/podesavanje-radne-stanice.md).

### Docker Compose

Potreban je pokrenut Docker sa Docker Compose-om i podrškom za Linux kontejnere. U korenu repozitorijuma kopirajte `.env.example` u `.env` (npr. `Copy-Item .env.example .env` u PowerShell-u). U `.env` postavite lokalnu lozinku za PostgreSQL i nasumični JWT ključ od najmanje 32 bajta. Git ignoriše `.env`.

```sh
docker compose up --build
```

Compose pokreće Angular preko Nginx-a, ASP.NET Core backend, PostgreSQL i Mailpit. Backend sačeka da PostgreSQL postane spreman i zatim pokreće postojeće migracije i Development seedove. Hangfire koristi istu bazu, a mejlovi se šalju u Mailpit preko interne mreže.

- Aplikacija je na [localhost:4200](http://localhost:4200). Promenljiva `FRONTEND_PORT` menja lokalni port.
- Mailpit je na [localhost:8025](http://localhost:8025). Promenljiva `MAILPIT_PORT` menja lokalni port.

U drugom terminalu pokrenite `docker compose ps`. Sva četiri servisa treba da rade, a baza treba da ima status `healthy`. Pratite `docker compose logs backend db frontend mailpit` za stanje i greške. Pri prvom pokretanju backend log prikazuje primenu migracija. Sačekajte `Application started`, pa prijavom i pregledom sadržaja potvrdite da su razvojni seedovi dostupni.

1. Otvorite [stranicu za prijavu](http://localhost:4200/login) direktno u pregledaču. Za pregled tura, proizvoda i blogova prijavite se kao `explorer1@explorer.dev`. Dostupni su i `explorer2@explorer.dev` i `explorer3@explorer.dev`.
2. Za platformske probe prijavite se kao `admin1@explorer.dev` ili `admin2@explorer.dev`. Ovi nalozi i demo explorer nalozi koriste razvojnu lozinku `Password1!`.
3. Na [Jobs Demo](http://localhost:4200/platform/jobs-demo) zakažite probni posao i proverite da je izvršen. Na [Mail Demo](http://localhost:4200/platform/mail-demo) pošaljite probnu poruku i proverite prijem u [Mailpit-u](http://localhost:8025/). Ako ste promenili portove, koristite vrednosti iz `.env` i za ove adrese.

Nginx prosleđuje `/api` i `/hubs` backendu. WebSocket prelazak na HTTP 101 i prenos poruke provereni su kroz Nginx sa probnim serverom. Prijava na stvarni SignalR hub i prijem notifikacije proveravaju se nakon integracije grane sa SignalR hubom.

Ako je lokalni port zauzet, podesite odgovarajući port u `.env` i ponovite pokretanje. Ako se backend ne pokrene, prvo proverite status baze i logove backenda.

Za zaustavljanje koristite `docker compose down`. PostgreSQL podaci ostaju u imenovanom volume-u i vraćaju se pri ponovnom pokretanju. Komanda `docker compose down --volumes` služi samo za namerno brisanje lokalne Compose baze zajedno sa svim podacima u njenom volume-u.

#### Izdvojeno demonstraciono okruženje

Izaberite ime Compose projekta da demonstracija dobije svoje kontejnere, mrežu i PostgreSQL volume. Koristite isto `-p` ime pri svakoj komandi da ponovo otvorite isto okruženje i podatke.

```sh
docker compose -p explorer-i32-demo up --build -d
docker compose -p explorer-i32-demo ps
docker compose -p explorer-i32-demo logs backend db frontend mailpit
docker compose -p explorer-i32-demo down
docker compose -p explorer-i32-demo up -d
```

Ovim imenom Compose koristi volume `explorer-i32-demo_postgres-data`. Opcija `-p` razdvaja Compose resurse. Ako istovremeno pokrećete više okruženja, svakom dodelite slobodne host portove preko `FRONTEND_PORT` i `MAILPIT_PORT`. Ako za demonstraciju koristite drugi env fajl, prosledite isti `--env-file` uz svaku komandu i držite taj fajl izvan Git-a.

## Moduli

Platforma ima četiri funkcionalna modula. `Exploration` i `Games` su osnovni moduli, jer nude iskustva zbog kojih korisnici dolaze na platformu. `Social` i `Payment` su pomoćni moduli, koji ta iskustva šire i naplaćuju. Svaki zahtev treba da služi cilju svog modula, pa ciljeve opisane u nastavku koristite kao oslonac kada razmatrate zahteve.

### Exploration

Exploration pretvara kretanje kroz prostor u otkrivanje. Korisnik ne obilazi samo lokacije, već ih otkriva, a svako mesto do kog stigne otvara deo priče koji tom mestu daje smisao. Prvi oblik takvog iskustva je tura: niz ključnih tačaka koji je osmislio autor, gde svaka tačka spaja lokaciju sa delom priče. Modul ipak nije određen turom, već spojem mesta i priče, pa mu se vremenom mogu pridružiti i drugi oblici istraživanja. Iskustvo koje modul nudi počiva na prisutnosti, divljenju i doživljaju uzvišenog, odnosno na pažnji nekoga ko želi da razume gde se nalazi. Korisnik dobija bogatiji doživljaj grada, staze ili predela nego što mu pružaju mapa ili turistički vodič. Autor dobija sredstvo da takva iskustva osmisli i objavi. Platforma dobija svoj glavni proizvod, sadržaj zbog kog korisnici dolaze i za koji plaćaju.

### Games

Ako Exploration istraživanje pretvara u priču, Games ga pretvara u igru. I ovaj modul se odvija u prostoru, ali dok Exploration traži pažnju, Games poziva na akciju kroz izazove, susrete i ciljeve. Primeri su kviz na koji se odgovara kod znamenitosti ili skrivena lokacija koja se pronalazi na osnovu tragova. Iskustvo počiva na zabavi, interakciji, nadmetanju i zadovoljstvu rešenog izazova. Dva osnovna modula se namerno preklapaju, jer oba opisuju boravak u prostoru. Razlika među njima je u naglasku: Exploration teži smislu i pripovedanju, a Games igri i izazovu. Korisnik dobija razlog da izađe napolje i da se vraća. Autori dobijaju još jednu vrstu sadržaja koju mogu da osmisle. Platforma dobija drugu liniju proizvoda i sadržaj koji se igra iznova, pa korisnici ostaju aktivni i između tura.

### Social

Social postoji zbog mrežnog efekta: što više ljudi učestvuje, platforma vredi više svakom od njih. Modul gradi angažovanost kroz odnose među ljudima, kao što su blogovi, klubovi, gilde i rang-liste. Podržava dve vrste odnosa. Prvi je odnos autora i ljudi koji kupuju i prate njegov rad. Drugi je odnos među korisnicima koji prolaze iste avanture, pa razmenjuju utiske, nadmeću se ili se udružuju. Social sam ne stvara iskustva, već ih pojačava. Korisnik dobija zajednicu, priznanje i društvo. Autor dobija publiku i povratnu informaciju. Platforma dobija korisnike koji ostaju, preporuke od usta do usta i lakše otkrivanje sadržaja.

### Payment

Payment pretvara sadržaj platforme u prihod, pre svega sadržaj osnovnih modula. Nudi uobičajene funkcionalnosti kupovine: katalog, korpu i plaćanje, istoriju kupovina, pakete, akcije i popuste, a kasnije možda i pretplate. Prodavcu pruža analitiku o tome šta se prodaje i koliko donosi, a kupcu pregled onoga što poseduje i koliko je potrošio. Modul prodaje proizvode kao apstrakciju, pa može da proda turu, igru ili paket koji sadrži oba, a da ne poznaje njihovu unutrašnju strukturu. Modul kome proizvod pripada pita Payment da li je proizvod kupljen. Kupovina je dobro poznat problem, pa je ovde cilj uobičajen i pouzdan dizajn, a ne novina. Platforma ostvaruje prihod, a autori zarađuju, čime se finansira nov sadržaj. Korisnik dobija poznat način kupovine kome može da veruje.

## Veštine za rad sa agentom

Projekat razvijate uz agenta Claude Code i uz pomoć veština koje smo definisali. Veštine u isto vreme razvijaju funkcionalnosti i vas podučavaju, gde je naš glavni cilj da razvijemo vaše sposobnosti.

Jedan student vodi jednu funkcionalnost od zahteva do pull request-a, ovim redom:

| Veština | Šta joj dajete | Šta je rezultat |
|---|---|---|
| `/psw-zahtevi` | Tekst zahteva | Po jednu specifikaciju za svaku funkcionalnost, sa namerom, ponašanjem i pravilima |
| `/psw-dizajn` | Jednu specifikaciju | Istu specifikaciju dopunjenu dizajnom: korisničko iskustvo, domenski model, tok poruka i dizajn testova |
| `/psw-implementacija` | Specifikaciju sa odobrenim dizajnom | Kod na novoj grani, lokalni commit i siže koji će vam pomoći da formirate opis pull request-a |

Tokom implementacije agent piše kod u pozadini, a vi predviđate kako će taj kod izgledati i zatim predviđanje poredite sa napisanim kodom. Slanje grane i otvaranje pull request-a ostaju vaš posao, po protokolu [Rad sa granama i pull request-ovima](docs/protocols/rad-sa-granama.md).

Ostale veštine pozivate po potrebi:

| Veština | Kada je pozivate |
|---|---|
| `/psw-pitaj` | Kada vam deo koda nije jasan. Agent objašnjava šta kod radi i zašto je tako napisan, pojmovima iz baze znanja. |
| `/psw-ucenje` | Kada se spremate za proveru znanja na vežbama i usmeni ispit na kraju. Agent postavlja pitanja o kodu koji ste sami napisali. Uz poziv možete navesti deo gradiva, na primer `/psw-ucenje klijent` koje želite posebno da obradite. |
| `/psw-izvoz-razgovora` | Ako učestvujete u istraživanju (pratite obaveštenje na Canvasu). Veština pakuje vaše razgovore sa agentom u jednu arhivu. |

Objašnjenje agenta koje izlazi iz okvira baze znanja počinje oznakom `Van baze znanja:`.
