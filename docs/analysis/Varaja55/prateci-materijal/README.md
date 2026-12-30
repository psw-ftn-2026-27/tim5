# Prateći materijal

Materijal iz analize opisane u [razgovoru](../razgovor.md).

- [rezultati.md](rezultati.md): sve ubačene greške i testovi koji su ih uhvatili.
- `predlog-resenja/`: predložene izmene kao patch datoteke. **Nisu primenjene na kod.**
  - `1-testovi-za-rizike.patch`: testovi za pet visokih rizika i test paketa koji otključava samo besplatne proizvode. Mogu da se dodaju odmah.
  - `2-prekoracenje-int.patch`: popravka prekoračenja u `EarningsSplitter` i test za nju. Primenjuje se posle prvog patch-a.
- `dokazni-testovi/`: grubi testovi (P1-P11, P19) kojima je potvrđeno da svaka propuštena greška menja ponašanje. Broj u imenu je broj greške. Ne prate konvencije projekta i nisu za dodavanje u rešenje.
- `skripte/`: ubacivanje grešaka, pokretanje testova i računanje pokrivenosti.

Patch datoteke su proverene 30.12.2026. na kopiji grane `development` (`5564eae`): svih 198 jediničnih testova modula Payment prolazi, kao i 7 pokrenutih integracionih (dva nova i testovi grupe `Commissioning`). Ceo integracioni skup sa patch-evima nije pokretan.

## Kako ponoviti analizu

Skripta `ubaci_greske.py` menja kod aplikacije, pa se pokreće **samo nad kopijom**, u praznom direktorijumu van repozitorijuma. Potrebni su PostgreSQL (podešen kao za obične testove), .NET 10 i Python. Komande su za Git Bash; `REPO` je putanja do repozitorijuma.

```bash
mkdir mut && git -C "$REPO" archive 73b1938 backend | tar -x -C mut
S="$REPO/docs/analysis/Varaja55/prateci-materijal/skripte"

python "$S/ubaci_greske.py"
dotnet build mut/backend/Modules/Payment/Payment.Tests

python "$S/pokreni.py" unit "FullyQualifiedName~Payment.Tests.Unit" 0,1,2,3
python "$S/pokreni.py" shop "FullyQualifiedName~Integration.Shopping" 0,1,2,3+5
```

Broj 0 znači da nijedna greška nije uključena, a `3+5` uključuje dve odjednom. Svako pokretanje pravi svoju bazu `explorer-mutation-<broj>-payment`, koju na kraju treba ručno obrisati.
