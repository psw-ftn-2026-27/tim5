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

## Postavljanje na server

Server se pokreće iz zasebnog compose fajla `compose.production.yaml`, a lokalni `compose.yaml` ostaje razvojno okruženje. Polazna tačka je Linux server sa Docker-om i domen. Prvo pokretanje je ručno, a posle njega se svaka nova verzija sa `main` postavlja automatski (vidi [Automatsko postavljanje](#automatsko-postavljanje)).

1. Usmerite domen na server: DNS A zapis domena pokazuje na javnu IP adresu servera. Bez toga Let's Encrypt ne izdaje sertifikat.
2. Donesite repozitorijum na server (`git clone`), jer server iz klona čita `compose.production.yaml` i `Caddyfile`. Backend i frontend se na serveru ne grade: njihove slike se preuzimaju iz GHCR-a (`ghcr.io/psw-ftn-2026-27/tim5-backend` i `tim5-frontend`), sa oznakom commita. Fajl opisuje servise `proxy`, `frontend`, `backend`, `db` i `backup` (vidi [Oporavak servera](#oporavak-servera)), bez Mailpit-a.
3. Kopirajte `.env.production.example` u `.env` pored compose fajla i popunite sve vrednosti: domen (`DOMAIN`), lozinku baze, nasumični JWT ključ od najmanje 32 bajta, pristup SMTP servisu (`MAIL_HOST`, `MAIL_USERNAME`, `MAIL_PASSWORD`, `MAIL_FROM`) mejl i lozinku prvog administratora (`ADMIN_EMAIL`, `ADMIN_PASSWORD`) i lozinku probnih naloga (`DEMO_PASSWORD`). Obe lozinke moraju da ispune pravila Identity-ja: najmanje 6 znakova, uz bar jedno veliko slovo, jedno malo slovo, jednu cifru i jedan znak koji nije ni slovo ni cifra. Lozinka koja ih ne ispunjava zaustavlja pokretanje backenda, a log imenuje pravilo koje nije ispunjeno. Git ignoriše `.env`, a popunjene vrednosti nikad ne ulaze u repozitorijum. SMTP servis mora da nudi STARTTLS, obično na portu `587`, jer `SmtpClient` ne podržava vezu šifrovanu od početka.
4. U `.env` upišite `IMAGE_TAG`: pun SHA commita sa `main` čije su slike već objavljene (posle uspešnog workflow-a `Deploy`). Ako su paketi u GHCR-u privatni, jednom se prijavite na registar (`docker login ghcr.io`, sa GitHub tokenom koji ima pravo `read:packages`). Zatim pokrenite Compose:

   ```sh
   docker compose -f compose.production.yaml --env-file .env up -d
   ```

   Spolja je otvoren samo `proxy` (Caddy), na portovima 80 i 443. Caddy sam dobija sertifikat za domen, obnavlja ga pre isteka i preusmerava HTTP na HTTPS. Sve zahteve prosleđuje frontendu, čiji Nginx, kao i lokalno, prosleđuje `/api` i `/hubs` backendu. Baza nije dostupna spolja.
5. Backend se pokreće u okruženju `Production`: primenjuje migracije i, ako je `DEMO_CONTENT_ENABLED=true` i baza je prazna, jednom upisuje probni sadržaj (ture, proizvode i blogove) i probne turiste `explorer1–3@explorer.dev` sa lozinkom `DEMO_PASSWORD`, nikad `Password1!`. Razvojni administratori `admin1` i `admin2` se na serveru ne upisuju. Zatim, ako nijedan administrator ne postoji, pravi administratora sa mejlom i lozinkom iz `.env` (korisničko ime `administrator`). Postojeći nalog se nikad ne menja, pa se promenjena lozinka administratora pri ponovnom pokretanju ne vraća. Ako administratora nema, a `ADMIN_EMAIL` ili `ADMIN_PASSWORD` nije popunjen, backend se ne pokreće, a log (`docker compose -f compose.production.yaml logs backend`) imenuje podešavanje koje nedostaje. Isto važi kada je probni sadržaj uključen, a `DEMO_PASSWORD` nije popunjen.
6. Otvorite `https://<domen>` i proverite tri stvari:
   - prijavu kao administrator, sa mejlom i lozinkom iz `.env`;
   - probni mejl: na stranici `/platform/mail-demo` pošaljite poruku sebi i proverite da je stigla u pravo sanduče;
   - obaveštenje uživo: na stranici `/notifications/demo` pošaljite probno obaveštenje sebi i proverite da je stiglo bez osvežavanja stranice. Obaveštenje je vrste `Announcement`, pa stiže samo ako tu vrstu niste isključili u podešavanjima obaveštenja.

Neuspelo slanje mejla vidi se samo u logu backenda, jer se mejl šalje u pozadini. Za zaustavljanje koristite `docker compose -f compose.production.yaml down`; podaci baze i sertifikat ostaju u imenovanim volume-ima.

### Automatsko postavljanje

Workflow `.github/workflows/deploy.yml` se pokreće kada se `CI` uspešno završi za push na `main`. Ako `CI` padne, ne radi ništa i server ostaje na prethodnoj verziji. Inače napravi slike backenda i frontenda, objavi ih u GHCR sa oznakom commita (stare slike ostaju) i preko SSH-a na serveru prebaci klon na taj commit, povuče nove slike, upiše `IMAGE_TAG` i `PREVIOUS_IMAGE_TAG` u `.env` i pokrene `up -d`. Ako preuzimanje slika ne uspe, klon se vraća na prethodni commit, a `.env` i kontejneri ostaju kakvi su bili.

Pre prvog automatskog postavljanja:

- U podešavanjima repozitorijuma (Settings → Secrets and variables → Actions) dodajte pet tajni: `SSH_HOST` (adresa servera), `SSH_USER` (korisnik na serveru), `SSH_PRIVATE_KEY` (privatni ključ čiji je javni par u `~/.ssh/authorized_keys` tog korisnika), `SSH_KNOWN_HOSTS` (red za server iz `~/.ssh/known_hosts` računara koji mu je već pristupio) i `DEPLOY_PATH` (direktorijum klona na serveru).
- Korisnik na serveru mora da može da pokreće `docker` (na primer, član grupe `docker`).
- Klon na serveru ne sme da ima lokalne izmene praćenih fajlova, jer bi ih `git checkout` odbio. `.env` nije praćen, pa ostaje.
- Ako je repozitorijum privatan, klon na serveru mora sam da može da uradi `git fetch`, na primer preko deploy key-a samo za čitanje.
- Kada je sve iznad podešeno, u istom delu podešavanja, na kartici Variables, dodajte promenljivu `DEPLOY_ENABLED` sa vrednošću `true`. Dok je nema, posao `deploy` je preskočen, a slike se i dalje objavljuju u GHCR. Kada je uključena, a neka tajna nedostaje, posao `deploy` pada.

Koja verzija radi vidi se u koloni `IMAGE` izlaza komande `docker compose -f compose.production.yaml ps`, a oznaka prethodne verzije u `PREVIOUS_IMAGE_TAG` u `.env`.

### Oporavak servera

Sve komande u nastavku se pokreću na serveru, u direktorijumu klona.

- **Health check.** `https://<domen>/api/health` vraća `Healthy` (200) kada backend radi i ima vezu sa bazom, a `Unhealthy` (503) kada je nema, bez drugih detalja. Posao `deploy` posle `up -d` čeka do 60 sekundi da health check javi `Healthy`; ako ne javi, posao je crven, a server ostaje na novoj verziji dok je održavalac ne vrati.
- **Vraćanje prethodne verzije.** `bash scripts/server/rollback.sh` prebacuje klon na commit iz `PREVIOUS_IMAGE_TAG`, upisuje ga kao `IMAGE_TAG`, prazni `PREVIOUS_IMAGE_TAG`, pokreće `up -d` i ispisuje rezultat health check-a. Slike se ne grade ponovo, a baza ostaje sa svim podacima. Vraća se tačno jedan korak: drugo pokretanje odbija, jer prethodne verzije više nema. Zato nova verzija sme samo da proširuje šemu baze, pa posao `migrations` na PR-u odbija migraciju koja u metodi `Up` briše ili preimenuje kolonu ili tabelu.
- **Logovi.** `docker compose -f compose.production.yaml logs --timestamps` prikazuje logove svih kontejnera na jednom mestu, sa imenom kontejnera i vremenom (za jedan servis dodajte njegovo ime, na primer `backend`). Docker čuva do pet fajlova od 10 MB po kontejneru, što je za ovu aplikaciju otprilike nedelju dana.
- **Bekapi.** Servis `backup` pravi bekap baze odmah po pokretanju, a zatim svakih 24 sata, u volume `postgres-backups`, odvojen od podataka baze. Čuva se poslednjih sedam bekapa, a stariji se brišu. Neuspeo bekap vidi se u logu servisa (`docker compose -f compose.production.yaml logs backup`) i kao dan koji fali u spisku bekapa. Bekap van rasporeda: `docker compose -f compose.production.yaml exec backup sh /scripts/backup-database.sh`.
- **Vraćanje baze na bekap.** `bash scripts/server/restore-database.sh` ispisuje bekape sa vremenom nastanka, pita koji se vraća i traži potvrdu (`da`). Zatim zaustavlja backend, vraća bazu i ponovo pokreće backend, koji primenjuje migracije koje bekapu fale. Gube se svi podaci upisani posle izabranog bekapa.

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
| `/psw-bezbednosni-pregled` | Pre nego što odobrite tuđi pull request, ili nad svojom granom pre nego što ga otvorite. Pozivate je sa brojem PR-a ili imenom grane, na primer `/psw-bezbednosni-pregled 123`. Agent pregleda izmene u odnosu na `development` samo sa stanovišta bezbednosti i daje primedbe sa nivoom (kritično, visoko, srednje), razlogom i ispravkom, a na vrhu presudu da li PR sme da se spoji. Izveštaj se čuva u `.workspace/bezbednosni-pregled/`. Za PR sa novcem veština ne sme biti jedina provera. |
| `/psw-pregled-odrzivosti` | Kada želite da pregledate konkretan PR samo sa stanovišta održivosti. Pozivate je sa brojem PR-a ili GitHub linkom. Agent navodi najviše 10 opravdanih primedbi na srpskom, označenih kao obavezne ili predlozi, i čuva izveštaj u `.workspace/pregled-odrzivosti/`. |
| `/psw-izvoz-razgovora` | Ako učestvujete u istraživanju (pratite obaveštenje na Canvasu). Veština pakuje vaše razgovore sa agentom u jednu arhivu. |

Objašnjenje agenta koje izlazi iz okvira baze znanja počinje oznakom `Van baze znanja:`.
