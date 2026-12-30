# Analiza kvaliteta testova: konverzacija

Razgovor sa Claude Code (Opus 5.6), 30. 12. 2026, nad komitom `5564eae`. Poruke i završni odgovori su
doslovni (naslovi u odgovorima su spušteni za dva nivoa); izostavljene su kratke poruke o toku rada i pozivi alata.

Propratni sadržaj:

- [Primeri testova za pristup tuđim turama](pristup-tudjim-turama.md)
- [`skripte/mutacije.py`](skripte/mutacije.py): mutacije iz analize, za ponovno pokretanje
- [`skripte/popis-ruta.py`](skripte/popis-ruta.py): popis ruta koje primaju ID

> Procena štete za brisanje tačke iz 2. dela ispravljena je u 3. delu.

## 1. Šta analizirati

### Pitanje

> Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.
>
> Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
> Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.

### Odgovor

Cela analiza se može svesti na jedno pitanje: **ako neko sutra pokvari ovo ponašanje, da li će neki test pasti?** Coverage na to ne odgovara, jer beleži samo da se red izvršio. Zato analizu ne treba voditi pitanjem „da li je test lep“, nego „koju grešku hvata“.

Pogledao sam strukturu testova, pravila i nekoliko primera. Ovo još nije ocena kvaliteta.

#### Šta analizirati, po važnosti

**1. Snaga provera: da li test primećuje grešku?**
- Komanda koja vrati 204, a test ne proveri šta je upisano u bazu.
- Slabe provere, npr. `NotBeNull` ili „lista nije prazna“, tamo gde je bitna konkretna vrednost.
- Očekivana vrednost izračunata istim kodom koji se testira. Na primer, `ShoppingCommandTests` računa očekivanu cenu preko domenske metode `Percentage.ApplyTo`. To je u redu samo ako jedinični test proverava `ApplyTo` konkretnim brojevima.

**2. Rupe: koje pravilo nema nijedan test?**
- Krenuti od koda ka testovima: popisati grananja i `throw` u domenu, pa za svako naći test.
- Posebno gledati granične vrednosti (tačno 100 karaktera, istek popusta), zabranjene prelaze stanja i pristup tuđim resursima.

**3. Raspored po riziku: da li su testovi tamo gde greška najviše košta?**
- Novac, prava pristupa i veze između modula zaslužuju više pažnje od jednostavnog CRUD-a.
- Broj testova ne govori mnogo: Games ima oko 520 test metoda, Social oko 120, a to može biti i opravdano.

**4. Lažne uzbune: da li test pada kad ponašanje nije pokvareno?**
- Vezanost za detalje implementacije, zavisnost od trenutnog vremena ili od tačnog broja redova u bazi.
- Tekst poruka izuzetaka možemo preskočiti: `WithMessage` se ne koristi nigde.

**5. Balast: koji test može da se obriše bez gubitka?**
- Testovi trivijalnog koda i isto pravilo provereno na više nivoa. Ovde se najčešće vidi „nabijanje“ coverage-a.

#### Kako doći do dokaza

Čitanje testova daje samo procenu.

Van baze znanja:
**mutaciono testiranje** daje dokaz. Namerno se pokvari kod (`>` u `>=`, obriše se provera ili `SaveChangesAsync`) i pokrenu se testovi. Ako svi prođu, našli smo rupu. Može ručno, na 10 do 15 ciljanih izmena, bez nove biblioteke.

Coverage i tada koristi, ali obrnuto: nizak procenat pouzdano pokazuje šta nije testirano.

#### Šta bi nas odvuklo u stranu

- Imenovanje, formatiranje i ukupan procenat pokrivenosti.
- Prijavljivanje namernih odluka kao propusta. Po `backend/AGENTS.md`, DTO-ovi i kontroleri nemaju svoje testove, a odbijanja zbog autentifikacije i uloge proveravaju samo odgovor.
- Frontend: ima samo jedan spec fajl, pa je to pitanje da li testovi trebaju, a ne koliko su dobri.

#### Predlog obima

Krenuo bih od jednog modula, i to **Payment**, jer tamo greške koštaju novac. Za svako važno pravilo zabeležio bih koji ga test štiti, koju izmenu taj test ne bi uhvatio i kolika je šteta. Najsumnjivija mesta bih potvrdio mutacijama, u privremenoj kopiji koda. Rezultat je kratka lista rupa po riziku i lista testova za brisanje, a isti postupak se posle ponovi na ostalim modulima.

Da li da krenem od Payment modula, ili ti je neki drugi važniji?

## 2. Analiza modula Exploration

### Pitanje

> krenimo od Exploration modula, jer njega najbolje poznajem (radio sam statistiku izvedbi, pokazatelje, ocene i analitiku zona), pa cu moci da procenim nalaze.
>
> pokreni analizu za kriterijume 1, 2 i 4:
> - snaga provera: komande koje ne proveravaju sta je upisano, slabe provere i ocekivanja izracunata istim kodom
> - rupe: pravila u domenu bez testa, posebno granicne vrednosti, zabranjeni prelazi stanja i pristup tudjim turama
> - lazne uzbune: zavisnost od trenutnog vremena i od tacnog broja redova u semenu
>
> za svaki problem napisi gde je, zasto je problem, kolika je steta i predlog resenja. najsumnjivija mesta potvrdi rucnim mutacijama u privremenoj kopiji koda, 10 do 15 ciljanih izmena (npr. > u >=, brisanje provere ili SaveChangesAsync), i za svaku zabelezi da li je neki test pao. na kraju daj kratku listu rupa po riziku.

### Odgovor

Testovi u Exploration modulu su stvarni, a ne nabijanje coverage-a, ali imaju prepoznatljive rupe. Od 15 ciljanih mutacija testovi su uhvatili jednu, a 14 je preživelo. **To nije ocena celog skupa**, jer sam namerno birao najsumnjivija mesta. Kod je na svim tim mestima trenutno ispravan, samo ga test ne čuva.

Pre izmena je prolazio 361 od 361 testa. Dve dodatne kontrolne izmene su uhvaćene, pa postupku verujem. Tvoj repo nije menjan, a privremene kopije i baze sam obrisao.

#### 1. Pristup tuđim turama

| Gde | Mutacija | Pao test? | Šteta |
|---|---|---|---|
| `TourAuthoringReadRepository.cs:60` | `mine/{id}` bez provere autora | Ne | **Visoka:** svako čita tajne tačaka tuđe ture |
| `KeyPointAuthoringService.cs:61` | brisanje tačke bez provere vlasnika | Ne | **Visoka:** svako menja tuđi nacrt |

**Zašto:** pristup tuđoj turi je u ovom servisu testiran samo za dodavanje tačke. Čitanjem sam video da isti test nedostaje i za izmenu tačke, dužinu ture i vreme prevoza.
**Rešenje:** po jedan test „tuđa tura → 404, ništa nije promenjeno“ za svaku od tih akcija.

#### 2. Rupe u pravilima

| Gde | Mutacija | Pao test? | Šteta |
|---|---|---|---|
| `TourProgress.cs:7` | blizina tačke 20 → 90 m | Ne | **Visoka:** tačka i tajna se otključavaju izdaleka |
| `TourReviewer.cs:64` | gleda se prva umesto poslednje izvedbe | Ne | **Srednja:** odbija se turista koji je juče šetao |
| `DemandAnalysis.cs:36` | zonu pokriva i tura koja samo prolazi | Ne | **Srednja:** pogrešna analitika |
| `Zone.cs:12` | širina zone 0,0127 → 0,0125 | Ne | **Srednja:** sačuvane zone tura se pomeraju |
| `Tour.cs:156` | dužina se menja i objavljenoj turi | Ne | **Srednja** |
| `TourExecutionStarter.cs:55` | ponuda za nastavak uz drugu aktivnu turu | Ne | **Niska:** nastavak se ipak odbija |
| `DemandAnalysis.cs:86` | pokrivene zone pre istaknutih | Ne | **Niska** |
| `Tour.cs:9` | minimalan opis 100 → 50 znakova | Ne | **Niska** |
| `Tour.cs:219` | ponovno arhiviranje | Ne | **Niska:** gubi se prvo vreme arhiviranja |
| `TourReviewer.cs:65` | `>` u `>=` za 7 dana | Ne | **Niska** |

**Zašto:** testovi koriste vrednosti daleko od granice (11 m i 100 m, opis od 12 znakova) ili samo jednu izvedbu ili zonu.
**Rešenje:** jedinični testovi tik oko granice (npr. oko 19 i 21 m, 99 znakova, tačno 7 dana), sa dve izvedbe i sa više zona.

#### 3. Snaga provera

- **Upis u bazu je dobro pokriven.** Uspešne komande proveravaju bazu, a brisanje `SaveChangesAsync` iz izmene ocene je **oborilo test**.
- **Dodavanje tačke** (`KeyPointAuthoringCommandTests.cs:42`): uvek javna tačka bez tajne **prolazi testove**. Test proverava naziv, redosled i sliku, ali ne tajnu, vidljivost, opis i lokaciju. Šteta je **visoka**. Rešenje: proveriti sva polja, sa `IsPublic = false` i unetom tajnom.
- **„Može da se nastavi“ u istoriji** (`TourExecutionReadRepository.cs:108`): uklanjanje roka i uslova „poslednja izvedba“ **prolazi testove**, jer se proverava samo `true`. Šteta je **srednja**. Rešenje: dodati slučaj sa `false`; seme već ima izvedbu staru 10 dana.
- **Očekivanja istim kodom:** pravi problem je samo `Zone`, jer testovi granice računaju preko same klase. Rešenje: jedan test sa ručno upisanim granicama. Udaljenost i trajanje su provereni konkretnim brojevima.

#### 4. Lažne uzbune

**Broj redova:** dodao sam tri ispravna reda u seme i pala su **4 testa**, iako ponašanje nije pokvareno:
- **Nova pretraga** obara dva testa u `DemandAnalyticsQueryTests` (upisani tagovi i nula za drugu nedelju).
- **Nova tura** obara `A_tour_is_found_only_when_it_meets_every_chosen_criterion`.
- **Nova ocena** obara test sa rečnikom korisničkih imena, `TourReviewingQueryTests.cs:49`.

Šteta je **srednja**, jer koči svakoga ko širi seme. Rešenje: očekivanja izvesti iz `Seed.All`, kao što većina testova već radi.

**Vreme:** čitanjem nisam našao test koji će pasti zbog datuma. Osam provera dozvoljava odstupanje od jednog minuta, što može da smeta samo pri debagovanju. `Tour.Archive()` sam čita sat, pa test proverava samo da vreme postoji; rešenje je da ga primi kao parametar, kao `Publish`.

#### Rupe po riziku

1. Čitanje i izmena tuđe ture
2. Tajna i vidljivost pri dodavanju tačke
3. Granica od 20 m
4. Ocena po poslednjoj izvedbi
5. Analitika zona: pokrivenost i veličina zone
6. „Može da se nastavi“ i dužina objavljene ture
7. Krhko seme, pa ostale granice

Nalazi 4, 5 i „može da se nastavi“ su iz delova koje si radio, pa tu najbolje možeš da proceniš da li sam dobro razumeo pravila.

Da li da napišem testove za prve tri stavke? Menjao bih samo `Exploration.Tests`.

## 3. Pristup tuđim turama

### Pitanje

> jos ne pisi testove u repo. najvise me zanima problem 1, pristup tudjim turama. objasni detaljnije:
> - zasto je pristup tudjoj turi testiran samo za dodavanje tacke, a ne za citanje, izmenu i brisanje, i da li je to slucajnost ili obrazac u projektu
> - kako tacno izgleda regresija: koji red koda neko moze da izmeni, i sta tada napadac vidi ili menja
> - kako bi izgledalo resenje, sa jednim primerom testa za mine/{id} (tudja tura vraca 404) i za brisanje tacke (404 i tacka i dalje postoji u bazi)
> - da li bi jedan zajednicki obrazac ili parametrizovan test pokrio sve akcije, umesto da se pise poseban test za svaku
> primer testa sacuvaj kao propratni sadrzaj u docs/analysis/stanoje31, ne u Exploration.Tests.

### Odgovor

Primeri testova su u `docs/analysis/stanoje31/pristup-tudjim-turama.md`. Pokrenuo sam ih u privremenoj kopiji: sa ispravnim kodom prolaze, a kad uklonim proveru vlasnika, padaju. U `Exploration.Tests` ništa nije menjano, a novi fajl nije komitovan.

**Ispravka prethodnog nalaza:** brisanju tačke sam dao preveliku štetu, a propustio sam opasniju komandu, dodavanje vremena prevoza. Obrazloženje je u delu 2.

#### 1. Slučajnost ili obrazac?

Obrazac je: kad više akcija deli istu proveru vlasnika, često se testira samo deo njih.

- **Tačke i `mine/{id}`** su stigli u istom komitu (`dc35c88`, 16. 11). Dodavanje, izmena, brisanje i dužina imaju testove za anonimnog korisnika i administratora, a „tuđu turu“ ima samo dodavanje.
- **Verovatan razlog:** sve četiri komande zovu `GetOwnedTourAsync`, pa deluje da je jedan test dovoljan. To je moja pretpostavka, jer u komitu nije obrazloženo.
- **Vreme prevoza** nema nijedan test odbijanja još od početnog projekta.
- **Nije svuda tako:** arhiviranje, reaktivacija, veličina grupe, objava i statistika imaju taj test.
- **Drugi moduli:** sličnu rupu vidim kod brisanja tuđeg komentara (Social) i arhiviranja tuđeg paketa (Payment). To zaključujem po nazivima testova, bez mutacija.

`backend/AGENTS.md` traži za svaku komandu po jedno odbijanje za svaki sloj koji može da je odbije. Za komande je ovo zato odstupanje od pravila. Za upite pravilo nije tako izričito.

#### 2. Kako izgleda regresija

**Čitanje**, `TourAuthoringReadRepository.cs:60`:
```diff
- .Where(tour => tour.Id == tourId && tour.AuthorId == authorId)
+ .Where(tour => tour.Id == tourId)
```
Ovo lako nastane pri preradi upita. ID objavljene ture je javan, pa svaki prijavljeni istraživač može da pošalje `GET mine/{id}`. Sa ovom izmenom sam umesto 404 dobio 200 i sve tačke ture, i skrivene, sa lokacijama i tajnama. Na primer: `"secret":"Jedan hodnik galerija vodi ispod samog Dunava."`, uz `"isPublic":false`. To je sadržaj koji turista inače otključava kupovinom i obilaskom.

**Izmene**, npr. `RemoveKeyPointAsync` (`KeyPointAuthoringService.cs:63`):
```diff
- var tour = await GetOwnedTourAsync(tourId, authorId);
+ var tour = await _tourRepository.GetByIdAsync(tourId);
```

| Akcija bez provere | Šta napadač menja | Stvarni rizik |
|---|---|---|
| Vreme prevoza | dodaje lažno vreme **objavljenoj** turi | **Visok:** ID je javan, a domen ne traži nacrt |
| Izmena i brisanje tačke, dužina | samo nacrte, jer objavljenu turu štiti domen | **Srednji:** mora da zna nasumičan ID nacrta |

Ako neko pokvari sam `GetOwnedTourAsync` u servisu za tačke, postojeći test za dodavanje bi to uhvatio. Rupa je kad jedna akcija prestane da ga koristi.

#### 3. Rešenje

Test za brisanje; test za `mine/{id}` je u fajlu i proverava samo 404, jer upit ništa ne menja:

```cs
var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
var keyPointId = TourSeed.MeasuredDraftQuay.KeyPoints[0].Id;

var response = await client.DeleteAsync($"/api/exploration/tours/{TourSeed.MeasuredDraftQuay.Id}/key-points/{keyPointId}");

response.StatusCode.Should().Be(HttpStatusCode.NotFound);
using var assertContext = Factory.CreateContext<ExplorationDbContext>();
assertContext.Tours.Single(tour => tour.Id == TourSeed.MeasuredDraftQuay.Id)
    .KeyPoints.Should().Contain(keyPoint => keyPoint.Id == keyPointId);
```

Tura mora da bude nacrt. Kod objavljene bi zahtev odbio i domen, pa test ne bi izolovao proveru vlasnika.

#### 4. Jedan parametrizovan test ili posebni?

Parametrizovan test može da pokrije sve četiri nepokrivene komande. Napisao sam ga i svaka od četiri mutacije obara baš svoj red. Čitanje ipak ostaje poseban test.

| | Parametrizovan | Posebni testovi |
|---|---|---|
| Kod | jedan test i red po akciji | 4 kratka testa |
| Kad padne | akcija se vidi iz parametara | naziv odmah kaže šta je puklo |
| Uklapanje u projekat | meša dve grupe funkcionalnosti; `[Theory]` je po pravilima za varijacije prostih ulaza | isti oblik kao postojeći testovi |
| Nova akcija | mora se ručno dodati | mora se ručno dodati |

**Preporučujem posebne testove:** ukupno pet, četiri za komande i jedan za čitanje. Parametrizovan štedi malo koda, a nijedan pristup sam ne otkriva novu akciju bez testa. To može da reši pitanje pri pregledu PR-a: „Ima li svaka akcija sa `{id}` test za tuđi resurs?“

## 4. Može li se rupa otkriti automatski

### Pitanje

> na kraju si rekao da ni parametrizovan ni posebni testovi ne otkrivaju novu akciju bez testa za tudji resurs. da li bi to moglo da se resi automatski, na primer arhitekturnim testom koji prodje kroz sve akcije kontrolera sa {id} u ruti i proveri da za svaku postoji test sa imenom koje pominje tudju turu, ili testom koji za svaku takvu rutu posalje zahtev kao drugi korisnik i ocekuje 404? sta su prednosti i mane, i koji bi ti izabrao za ovaj projekat? kod nemoj da pises u repo, samo objasni.

### Odgovor

Može, ali nijedna od te dve varijante ne bih izabrao u tom obliku. Izabrao bih treću: **test koji traži da svaka ruta sa ID-jem bude svesno razvrstana**. On ne dokazuje da je zaštita ispravna, već sprečava da nova akcija prođe neprimećeno.

Glavna prepreka je što `{id}` u ruti ne znači „nečiji resurs“. Projekat ima 122 takve rute, od toga 22 u Exploration modulu. Po mom čitanju, kod njih 13 stranac treba da dobije 404. Ostale su namerno dostupne drugima, npr. pregled objavljene ture, recenzije i pokretanje kupljene ture. U Games modulu većinu tih ruta sme da koristi samo administrator.

Van baze znanja:

#### A: Provera da postoji test sa odgovarajućim imenom

- **Prednost:** brza je i ne traži bazu.
- **Ime nije dokaz:** prazan test sa dobrim imenom prolazi.
- **Nema pouzdane veze između akcije i testa:** test gađa URL kao tekst, a ArchUnitNET vidi zavisnosti između tipova, ne URL-ove.
- **Sudara se sa pravilima projekta:** imena testova su rečenice o domenu, bez naziva metoda. Ovde bi morala da prate mašinski format.

To je ista zamka kao coverage: meri se prisustvo testa, a ne zaštita.

#### B: Zahtev kao drugi korisnik na svaku rutu

- **Prednost:** proverava stvarno ponašanje.
- **Lako daje lažnu sigurnost:** sa nasumičnim ID-jem svaka ruta vraća 404, i kad provere vlasnika nema. Isto važi za postojeću turu sa nepostojećom tačkom.
- **Zato nije stvarno automatska:** za svaku rutu treba pravi tuđi resurs, u pravom stanju i sa ispravnim telom zahteva. To se ne može izvesti iz rute.
- **404 nije ceo dokaz:** za komande treba proveriti i da se baza nije promenila.

#### C: Popis ruta (moj izbor)

Test pročita sve rute modula sa ID-jem iz pokrenute aplikacije i uporedi ih sa ručnim popisom:

| Ruta | Odluka |
|---|---|
| `DELETE tours/{id}/key-points/{keyPointId}` | ima vlasnika, stranac dobija 404 |
| `GET tours/published/{id}` | javno, objavljene ture vide svi |

Nova ruta koja nije u popisu obara test, sa porukom „odluči da li ovaj resurs ima vlasnika“.

- **Prednosti:** nova ruta ne može da se provuče, izuzeci su zapisani sa razlogom i nije potrebna nova biblioteka.
- **Mane:** popis se održava ručno, a neko može pogrešno da upiše „javno“ ili da ne napiše test. To se bar vidi u PR-u.

Jača verzija spaja popis sa parametrizovanim testom: svaka ruta mora da bude ili red u testu ili obrazložen izuzetak. Tada je pokriveno i ponašanje, ali je test teži za čitanje.

#### Šta bih uradio u ovom projektu

1. **Prvo pet testova koji nedostaju.** Oni zatvaraju današnju rupu, a popis samo sprečava buduće.
2. **Zatim običan popis (C), prvo u Exploration modulu.** Jaču verziju bih ostavio za slučaj da se propusti ponove.
3. **Pre toga dogovor sa platformskim timom.** Ovo je nov obrazac, a moduli treba da imaju istu strukturu. Do dogovora služi pitanje pri pregledu PR-a.

Ako tim proceni da je popis previše za održavanje, pet testova i pitanje u PR-u su prihvatljiv minimum. Varijantu A ne bih uvodio ni tada, jer daje zeleno svetlo bez zaštite.
