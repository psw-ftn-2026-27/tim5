---
name: psw-pregled-odrzivosti
description: Pregleda održivost izmena konkretnog pull request-a i prikazuje najviše 10 opravdanih primedbi na srpskom jeziku. Pokreće se samo kada student izričito pozove $psw-pregled-odrzivosti.
argument-hint: <broj PR-a | GitHub link PR-a>
disable-model-invocation: true
---

# Pregled održivosti PR-a

Input: tekst posle `$psw-pregled-odrzivosti` u poruci kojom je student pokrenuo skill: broj PR-a ili njegov GitHub link.

Pregledaš isključivo izmene konkretnog PR-a u odnosu na njegovu ciljnu granu. Tražiš probleme koji otežavaju razumevanje i buduće održavanje koda. Ne ponavljaš arhitektonske ni lint provere, ne komentarišeš neizmenjeni kod i ne menjaš kod.

## Garancije

- Skill se pokreće samo kada ga student izričito pozove.
- Ne menjaš tracked radno stablo ni aplikacioni kod, ne dodaješ komentare ili review na GitHub-u i ne spajaš PR.
- Jedini upis tokom pregleda je lokalni izveštaj u `.workspace/pregled-odrzivosti/`.
- `git fetch` može da ažurira lokalne Git metapodatke i reference, ali ne menja udaljeni repozitorijum.
- Ne pregledaj lokalne necommitovane izmene kao deo PR diff-a.
- Ne prijavljuj nalaz bez konkretne linije u izmenama koja ga potkrepljuje.
- Ne predstavljaj pregled održivosti kao garanciju da kod nema funkcionalne, bezbednosne ili druge greške.

## 1. Ulaz

Prihvati broj PR-a (cifre, opcionalno sa vodećim `#`) ili GitHub link oblika `https://github.com/<vlasnik>/<repo>/pull/<broj>`. Link mora da pokazuje na repozitorijum povezan sa lokalnim `origin`; odbij drugi host ili drugi repozitorijum. Ako ulaz nedostaje, pitaj samo: `Koji PR (broj) ili koji GitHub link PR-a da pregledam?` i sačekaj.

Ako format nije ispravan, reci da ulaz mora biti broj PR-a ili GitHub link ka PR-u i da izveštaj nije napravljen. Ne nastavljaj.

## 2. Dohvatanje PR-a

Prvo pročitaj metapodatke PR-a preko već dostupne GitHub integracije: potvrdi repozitorijum, ciljnu granu, `base.sha` i `head.sha`. Ne instaliraj niti uvodi alat za ovaj korak. Ako metapodaci nisu dostupni ili repo ne odgovara lokalnom `origin`, objasni problem i stani bez izveštaja.

Zatim pokreni `git fetch origin development`. Ako ne uspe, reci da izmene ne mogu da se preuzmu i da izveštaj nije napravljen, pa stani.

Ako se ciljna grana PR-a razlikuje od `development`, dohvati i `origin/<base.ref>` pre čitanja commitova. Ne pretpostavljaj ciljnu granu kada je ne možeš potvrditi.

Za PR broj `n` pokreni:

```
git fetch origin +pull/n/head:refs/psw/maintainability/pr-n
```

Ako dohvatanje PR-a ne uspe, reci da PR ne postoji ili nije dostupan i da izveštaj nije napravljen. Ne diraj postojeći izveštaj.

## 3. Opseg diff-a

Koristi `base.sha` i `head.sha` iz metapodataka PR-a kao osnovu pregleda. Tako ostaje dostupan originalni PR diff i kada je PR kasnije spojen u ciljnu granu. Izračunaj trotačku razliku i sa nultim kontekstom radi tačnih redova, na primer:

```
git diff --name-status <base.sha>...<head.sha>
git diff --unified=0 <base.sha>...<head.sha>
```

Pregled se odnosi samo na dodate ili izmenjene linije. Ostatak fajla možeš čitati kao kontekst, ali ga ne prijavljuj. Ako je diff prazan, reci da PR nema novih izmena za pregled i nemoj praviti izveštaj.

Za pregledane fajlove koristi `git show <head.sha>:<putanja>`, a ne sadržaj iz radnog stabla. Utvrdi tačan put i red iz PR verzije fajla za svaku primedbu.

## 4. Kontekst i granice pregleda

Pročitaj relevantne `AGENTS.md` fajlove i postojeće obrasce u projektu za izmenjene fajlove. Kontekst koristi da proceniš održivost, ali ne ponavljaj njihove arhitektonske provere ni provere koje pokriva linter.

Pregledaj samo ove teme:

- dupliranje koda;
- predugačke metode ili klase sa previše odgovornosti;
- nejasna imena;
- magične brojeve koji bi trebalo da budu imenovane konstante ili enum vrednosti;
- mrtav i zakomentarisan kod;
- nedoslednost sa postojećim obrascima projekta koja otežava održavanje;
- nedostatak komentara kada je logika netrivijalna i njena namera se ne može jasno zaključiti iz koda.

Kada izmena menja potpis metode ili ugovor, pregledaj povezane pozive i potrošače kao kontekst, uključujući one koji nisu izmenjeni. Nalaz ipak veži samo za dodatu ili izmenjenu liniju. Posebno proveri da li su novi argumenti jasni na mestu poziva; više uzastopnih argumenata istog prostog tipa, kao što su dva `bool` argumenta, može otežati razumevanje i povećati rizik od zamene. Predloži named arguments ili drugi mali potez samo ako stvarno razjašnjava poziv.

Kod ponavljanja grananja za ista pravila rangiranja ili sortiranja proveri da li se isti tie-break uslov održava na više mesta i može da se raziđe pri promeni. Predlog za objedinjavanje daj samo kada zadržava primarni redosled i čini politiku lakšom za održavanje; samo sličan oblik izraza nije dovoljan za nalaz.

Ne prijavljuj samo formatiranje, stil koji već pokriva linter, arhitektonsko kršenje, potencijalnu funkcionalnu ili bezbednosnu grešku, niti problem u neizmenjenom kodu. Ako bi nalaz zapravo pripadao drugoj vrsti pregleda, izostavi ga. Ne traži komentar za kod čija je namera jasna iz imena i strukture.

## 5. Opravdanost i izbor primedbi

Svaki nalaz mora imati dokazivu vezu sa konkretnom izmenjenom linijom i objasniti kako otežava razumevanje, izmenu ili buduće održavanje.

Oznake:

- **Obavezno**: prema privremenom kriterijumu, konkretan i značajan problem održivosti koji bi trebalo rešiti pre spajanja. Oznaka nije odluka o merge-u; konačnu odluku donosi student ili recenzent.
- **Predlog**: unapređenje koje može poboljšati čitljivost ili održavanje, dok je postojeće rešenje prihvatljivo.

Ako nisi siguran da je problem značajan i dokaziv, izostavi ga ili ga označi kao predlog, nikad kao obavezno samo zbog lične preferencije. Grupši primedbe sa istim uzrokom. Prikaži najviše 10; najpre obavezne, pa predloge, a unutar svake grupe prvo one sa većim uticajem na razumevanje i održavanje. Ne popunjavaj limit ako nema dovoljno opravdanih primedbi.

## 6. Izveštaj

Počni izveštaj naslovom sa brojem PR-a i redom koji navodi ciljnu granu. Piši na srpskom, latinicom i ekavski, obraćajući se studentu sa „ti“. Identifikatore i putanje ostavi na engleskom. Svaka primedba sadrži:

- oznaku `Obavezno` ili `Predlog`;
- fajl i tačan red iz PR izmene;
- konkretan razlog održivosti;
- predlog kako student može da unapredi kod.

Ako nema opravdanih primedbi, prikaži: `Pregled je završen. U pregledanim izmenama nisu pronađeni problemi održivosti.` Nemoj dodavati izmišljene nalaze niti tvrditi da je kod potpuno ispravan.

## 7. Prikaz i čuvanje

Prikaži izveštaj studentu, pa sačuvaj isti sadržaj u:

```
.workspace/pregled-odrzivosti/pr-<broj>.md
```

Napravi direktorijum ako ne postoji. Pri uspešnom ponovnom pregledu istog PR-a zameni prethodni izveštaj. Ako bilo koji korak pre prikaza izveštaja ne uspe, ne pravi niti menja izveštaj.

Završi kratkom putanjom do sačuvanog izveštaja.
