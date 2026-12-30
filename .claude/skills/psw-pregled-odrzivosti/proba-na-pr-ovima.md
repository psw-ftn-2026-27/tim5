# Proba pregleda održivosti na PR-ovima tima

Proba je sprovedena na tri stvarna spojena PR-a iz različitih modula, koristeći originalne PR `base.sha` i `head.sha` i sadržaj na tačnim commitovima. Time su pregledane izmene samih PR-ova, bez kasnijeg koda sa `development` grane.

| PR | Modul | Base | Head | Rezultat prve nezavisne probe |
|---|---|---|---|---|
| #77 — kupovina proizvoda i potraga | Payment | `e4427016da708a54e94ee98db10b67eae2d7e47e` | `68fbf4c91fb4ee0fd3e752854fc1f4d85aee0193` | Jedan predlog za čitljivost poziva sa dva uzastopna `bool` argumenta. |
| #85 — pregled recenzija ture | Exploration | `d7f02da46d036bddb1ab6fdc094870b29e341338` | `d8745e79ba4dfd36ed89a7030147e831b1ed73b4` | Jedan predlog za ponovljeni tie-break redosled u sortiranju. |
| #92 — rang-lista i bedževi | Games | `914682f4e6642d86b4721f4d35a15f75d0241420` | `12784a3d84aced8c927835eea94dae96a20789f7` | Nema opravdanih primedbi održivosti. |

## PR #77

- **Predlog** — `backend/Modules/Payment/Payment.Application/Shopping/ShoppingService.cs:82`: izmenjeni poziv prosleđuje `isPurchased` i `isUnavailable` kao uzastopne pozicione `bool` vrednosti. Njihova uloga zavisi od redosleda parametara u `ShoppingCart.AddItem`, pa je poziv lakše pogrešno pročitati ili promeniti. Predlog je da se na mestu poziva koriste named arguments.
- Lažna upozorenja: nijedno potvrđeno. Dosledno preimenovanje `TourPurchaseToken` u `PurchaseToken` nije prijavljeno jer nije nejasno i usklađeno je kroz izmenjene reference.

## PR #85

- **Predlog** — `backend/Modules/Exploration/Exploration.Infrastructure/Persistence/TourReviews/TourReviewReadRepository.cs:93`: grane za najvišu i najnižu ocenu ponavljaju newest-first tie-break po vremenu i ID-u, kao i podrazumevana grana. Ako se pravilo tie-break-a promeni, više grana moraće da se uskladi. Predlog je da se zajednički redosled objedini u malu, čitljivu kompoziciju koja čuva primarni redosled po oceni.
- Lažna upozorenja: nijedno potvrđeno. `Enumerable.Range(1, 5)` nije prijavljen kao magičan broj jer ga neposredni komentar objašnjava kao opseg ocena.

## PR #92

- Pregled nije našao opravdane probleme održivosti u izmenama.
- Lažna upozorenja: nijedno potvrđeno. Ponavljanje linka za rang-listu na različitim ulaznim mestima nije dupliranje implementacije, a veličina stranice je imenovana.

## Dorada instrukcija i ponovna proba

Posle prve probe instrukcije su dopunjene da pregled obuhvati povezane pozive kao kontekst kada se menja potpis ili ugovor, uz obavezno vezivanje nalaza za izmenjenu liniju. Dodato je uputstvo za procenu uzastopnih argumenata istog tipa i ponovljenih tie-break uslova, uz upozorenje da sličan oblik koda sam po sebi nije dovoljan za primedbu.

U ponovnoj nezavisnoj probi PR #77 i PR #85 zadržali su iste predloge, a PR #92 i dalje nije imao opravdan nalaz. Nisu se pojavila lažna upozorenja. Pregled nije pokazao druge potvrđene propuštene probleme; ovo je kvalitativna proba na tri PR-a, a ne garancija potpunosti budućih pregleda.

Nevažeći PR broj #999999 vraćen je sa HTTP 404, a za njega nije napravljen lokalni izveštaj.

Ulaz u obliku canonical GitHub URL-a za PR #92 uspešno je razrešen na isti broj PR-a i ciljnu granu `development`; lokalni izveštaj je pronađen na očekivanoj putanji `pr-92.md`.

## Provera osnove poređenja

Kada su PR metapodaci dostupni, proba koristi zabeležene originalne `base.sha...head.sha` vrednosti za PR #77, #85 i #92. Diff je računat iz tih originalnih SHA vrednosti: #77 ima 40 fajlova, #85 ima 20, a #92 ima 44. Time kasniji sadržaj `development` ne ulazi u pregled.

Rezervni put je prvo proveren na PR #92: `git diff --name-status origin/development...refs/psw/maintainability/pr-92` je bio prazan, pa skill treba da prijavi da nema izmena za pregled i da ne kreira izveštaj u rezervnom režimu. Metapodacima dostupan pregled istog PR-a daje 44 fajla koristeći originalne SHA vrednosti. Razlika je namerna: rezervni režim poredi sa trenutnim `origin/development`, ne sa originalnim PR base commitom.

Zatim je rezervni put proveren na stvarnom PR-u #127, koji ima neprazan diff prema ažuriranom `origin/development` (`b3f4fd3`). Komanda `git diff --name-status origin/development...refs/psw/maintainability/pr-127` vratila je tačno četiri dodata fajla — dva `SKILL.md`, `openai.yaml` i dokument proba — a `git diff --shortstat` prijavio je 4 fajla, 285 dodatih linija. Time je potvrđeno da rezervni režim može pregledati stvarne izmene kada su PR metapodaci nedostupni, uz osnovu poređenja navedenu u izveštaju.

Ova provera potvrđuje razlikovanje dve osnove poređenja, ponašanje za spojeni PR sa praznim diffom i rezervni pregled stvarnog PR-a sa nepraznim diffom. Ne tvrdi da rezervni režim može rekonstruisati originalni diff kada GitHub metapodaci nisu dostupni.

## Ograničenje probe

Kada se problem vidi samo u posledicama po neizmenjene potrošače, pravilo da se nalaz veže za liniju izmena može ograničiti prijavljivanje. Povezani pozivi se zato pregledaju kao kontekst, ali se ne prijavljuju samostalno kao nalaz ako izmenjena linija ne potkrepljuje problem.

## Kontrolisana proba klasifikacije i ograničenja

Ova proba je odvojena od tri pregleda stvarnih PR-ova. Korišćen je konstruisan kontrolni slučaj sa 12 opravdanih kandidata za nalaz. Kandidati su poređani po uticaju na razumevanje i održavanje; prva dva su značajni problemi, a preostalih deset su predlozi:

| Rang | Kandidat | Oznaka | Obrazloženje prioriteta |
|---:|---|---|---|
| 1 | Ista poslovna odluka implementirana na dva mesta i već se razlikuje | Obavezno | Najveći rizik budućih nedoslednih izmena. |
| 2 | Duga metoda sa više odvojenih odgovornosti i ponovljenom obradom grešaka | Obavezno | Znatno otežava lokalno razumevanje i bezbednu izmenu. |
| 3 | Nejasan naziv javne metode koja se poziva iz više modula | Predlog | Otežava razumevanje ugovora na više mesta. |
| 4 | Dva uzastopna poziciona `bool` argumenta na važnom pozivu | Predlog | Povećava rizik pogrešnog čitanja ili zamene. |
| 5 | Ponavljan tie-break redosled u više grana sortiranja | Predlog | Pravilo može da se raziđe pri budućoj izmeni. |
| 6 | Mrtva grana u novoj metodi | Predlog | Dodaje kod koji održavaoca navodi na nepostojeći tok. |
| 7 | Zakomentarisana stara implementacija pored aktivnog toka | Predlog | Stvara nejasnoću oko važeće verzije. |
| 8 | Magični broj bez objašnjenja u novom pravilu | Predlog | Značenje i razlog vrednosti nisu vidljivi. |
| 9 | Klasa skuplja nepovezane odgovornosti u uvedenoj izmeni | Predlog | Promene jednog dela mogu nepotrebno uticati na drugi. |
| 10 | Ista transformacija podataka ponovljena u više novih metoda | Predlog | Ispravke će morati da se ponavljaju. |
| 11 | Opaque netrivijalna računica bez objašnjenja namere | Predlog | Teško je proceniti zašto koraci moraju tim redom. |
| 12 | Novo ime lokalne promenljive ne razlikuje dva slična pojma | Predlog | Usporava čitanje, ali je opseg problema lokalizovan. |

Rezultat kontrolisane primene pravila: prikazani su kandidati 1–10, redom po rangu; kandidati 1–2 su označeni kao obavezni, a 3–10 kao predlozi. Kandidati 11–12 su opravdani, ali nisu prikazani zbog limita. Dakle, proba proverava izbor najuticajnijih 10 među 12 opravdanih nalaza, a ne samo odbacivanje nevažećih kandidata.

Ovo je ručna, kontrolisana proba primene kriterijuma na konstruisane primere, odvojena od stvarnih PR pregleda. Nije automatizovana evaluacija modela niti dokaz da će budući pregledi uvek rangirati nalaze bez greške.
