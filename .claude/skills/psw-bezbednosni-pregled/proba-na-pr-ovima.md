# Proba bezbednosnog pregleda na PR-ovima tima

Beleške o probi veštine `psw-bezbednosni-pregled` na tri spojena PR-a tima. Veština ih ne
učitava; služe timu da vidi koliko primedbama može da veruje i zašto su instrukcije
dorađene.

## Uvod

Probani PR-ovi, svaki iz drugog modula:

- #77 kupovina potrage (Payment), PR sa novcem;
- #85 pregled recenzija ture (Exploration);
- #92 rang-lista i bedževi (Games).

Spojeni PR-ovi nemaju razliku prema `development`-u, pa je za svaki napravljena lokalna grana
`proba/pr-<broj>`: commit sa stablom merge commita i njegovim prvim roditeljem, što je isto
što i `git cherry-pick -m 1` na commit pre spajanja. Grane se ne šalju na `origin`.

Pre pokretanja veštine član platformskog tima je sam pregledao razliku svakog PR-a po sedam
oblasti. Prvo pokretanje veštine je odbačeno, jer je teklo u sesiji koja je već znala te
nalaze, pa poređenje ne bi bilo nezavisno. Prvi krug je zato ponovljen u novoj sesiji.

Ocene: **tačna**, **lažna**, **pogrešan nivo** ili **propuštena** (nalaz člana tima koji
veština nema). Nalaz člana tima za koji se pri poređenju pokaže da nije propust ocenjuje se
kao **otpada**. Kolona "ko je našao" ima vrednost veština, član tima ili oba.

## Predviđanje pre prvog kruga

- #77: veština će verovatno promašiti nalaz, jer se vidi tek poređenjem starog i novog
  ponašanja checkout-a; ako ga nađe, daće srednje ili visoko.
- #85 i #92: veština će prijaviti ID korisnika u DTO-u kao srednje, ne kritično, jer ID nije
  tuđi privatni podatak ni novac i nema štete bez dodatnog uslova.
- Moguće primedbe koje član tima nije našao: rang-lista za lov koji još nije objavljen
  (otkriva njegovo ime) i napomena da projekat nema ograničenje broja zahteva, jer #77 dira
  plaćanje.

## PR #77: kupovina potrage

Presuda veštine: Nema kritičnih primedbi; 1 visoka i 0 srednjih. Završna napomena sadrži i red da projekat nema ograničenje broja zahteva.

| Oznaka | Oblast | Datoteka i red | Nalaz | Ko je našao | Nivo | Ocena |
|---|---|---|---|---|---|---|
| 77-1 | Novac i duplo plaćanje | `Payment.Application/Shopping/ShoppingService.cs:173` | provera dostupnosti sada odbija samo arhivirane ture, pa tura u nacrtu (i nepostojeći ID) prolazi plaćanje; član tima je isti propust video na pozivu `cart.Checkout` | oba | visoko (veština), srednje (član tima) | tačna: visoko je ispravno, jer turista može da plati turu koja nije u prodaji, što je propust sa novcem kome treba samo dodatni uslov; srednje je za slabljenje odbrane bez štete |

## PR #85: pregled recenzija ture

Presuda veštine: Primedbi nema.

| Oznaka | Oblast | Datoteka i red | Nalaz | Ko je našao | Nivo | Ocena |
|---|---|---|---|---|---|---|
| 85-1 | Osetljivi podaci u DTO objektima i logovima | `Exploration.Application/TourReviewing/PublicTourReviewDto.cs`, `TouristId` | javne recenzije šalju ID svakog turiste | član tima | srednje | otpada: nalaz člana tima je bio preoštar; ID je GUID koji ništa ne otvara, jer identitet uvek dolazi iz tokena, a ekran ga može koristiti npr. da označi korisnikovu recenziju; veština ga ispravno nije prijavila, pa nema dorade |

## PR #92: rang-lista i bedževi

Presuda veštine: Primedbi nema.

| Oznaka | Oblast | Datoteka i red | Nalaz | Ko je našao | Nivo | Ocena |
|---|---|---|---|---|---|---|
| 92-1 | Osetljivi podaci u DTO objektima i logovima | `Games.Application/LeaderboardViewing/LeaderboardEntryDto.cs`, `UserId` | rang-lista šalje ID svakog igrača | član tima | srednje | otpada: nalaz člana tima je bio preoštar; ID je GUID koji ništa ne otvara, jer identitet uvek dolazi iz tokena, a ekran ga može koristiti npr. da označi korisnikovu recenziju; veština ga ispravno nije prijavila, pa nema dorade |

## Drugi krug

Prvi krug nema lažnih, propuštenih ni pogrešno ocenjenih nalaza. Dorada je ipak urađena zbog
nestabilnosti: odbačeno pokretanje je istom veštinom, nad istim kodom, prijavilo ID drugog
korisnika u #85 i #92 kao srednje, dok ga nezavisan prvi krug nije prijavio.

| Fajl | Šta je promenjeno | Oznake koje su izazvale doradu | Rezultat ponovnog pokretanja |
|---|---|---|---|
| `.claude/psw/security-review.md`, oblast 4 | dodato opšte pravilo: ID drugog korisnika u DTO-u, uz korisničko ime, nije nalaz, jer identitet pozivaoca dolazi iz tokena; nalaz je tek kada ga endpoint prihvata kao identitet pozivaoca ili kada stoji uz lični podatak kao što je email | 85-1, 92-1 i odbačeno pokretanje | #85 i #92: "Primedbi nema", ID se ne prijavljuje |

`SKILL.md` nije menjan, pa `.agents` kopija ostaje usklađena.

Drugi krug je pokrenut u novoj sesiji, koja nije znala za probu, sa beleškama van
repozitorijuma.

- #77: tačne primedbe iz prvog kruga: nedostaje `77-1`. Presuda je "Primedbi nema"; napomena
  o ograničenju broja zahteva je ostala.
- #85: tačnih primedbi iz prvog kruga nije bilo; presuda "Primedbi nema".
- #92: tačnih primedbi iz prvog kruga nije bilo; presuda "Primedbi nema".

Ishodi oznaka iz prvog kruga:

- 85-1, 92-1: otpale pri poređenju; posle dorade veština ih stabilno ne prijavljuje.
- Lažnih, propuštenih ni pogrešno ocenjenih oznaka u prvom krugu nije bilo.

## Otvoreno

- **77-1 nestaje između pokretanja.** Ista veština je istu tačnu primedbu sa novcem jednom
  našla (visoko), a jednom nije, iako dorada nije dirala oblast novca. To je nestabilnost
  veštine, ne posledica dorade. Primedba se vidi tek kada se uporedi uklonjena provera
  (lista dozvoljenih tura) sa novom proverom koja odbija samo nedostupne, i kada se prati
  poziv u drugi modul. Recenzent koji se oslanja na presudu "Primedbi nema" za PR sa novcem
  može da propusti stvaran propust. Moguća dorada za sledeći krug: u oblast 5 dodati opšte
  pravilo da je zamena liste dozvoljenih (šta sme da se kupi) listom zabranjenih nalaz, ako
  nova lista ne pokriva sva stanja koja stara nije propuštala. Treći krug se po dizajnu ne
  radi.
