# Prateći materijal analize

- `rezultati.md`: ishod svakog pokretanja, za 15 kvarova i za poslove isteka.
- `skripte/kvarovi.py`: unosi 15 kvarova, jedan po jedan, i pokreće testove modula Games.
- `skripte/poslovi.py`: proverava dva nova testa i 11 mesta koja diraju zakazani posao.
- `dvanaest-testova-prve-runde.patch`: testovi za 12 kvarova koje postojeći testovi nisu uhvatili.

Patch iz prve runde i `predlog-resenja/testovi-isteka-cilja.patch` ne treba primenjivati zajedno: oba dodaju
isti seed i testove za redove 35 i 52. Za te redove važi novija verzija iz `predlog-resenja/`.
