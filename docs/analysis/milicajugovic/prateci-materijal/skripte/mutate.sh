#!/usr/bin/env bash
# Ubacuje jedan privremeni kvar u produkcijski kod, pokrece sve Payment testove,
# ispisuje koji su testovi pali i vraca fajl na stanje iz git-a.
#
# Pokretanje iz foldera backend/, na cistom radnom direktorijumu:
#   ../docs/analysis/milicajugovic/prateci-materijal/skripte/mutate.sh <oznaka> <fajl> <stari tekst> <novi tekst>
#
# Primer (kvar 3 iz analize):
#   .../mutate.sh M3 Modules/Payment/Payment.Domain/Bundles/Bundle.cs \
#     "price.Value >= fullPrice)" "price.Value >= fullPrice - 1)"
#
# Stari tekst mora da se pojavi tacno jednom (proverava se po redovima, pa mora biti jednoredan).
# Pun izlaz testova ide u $LOG_DIR/<oznaka>.log (podrazumevano privremeni folder sistema).
set -u
label=$1; file=$2; old=$3; new=$4
LOG_DIR=${LOG_DIR:-${TMPDIR:-/tmp}}
log="$LOG_DIR/$label.log"

count=$(grep -cF -- "$old" "$file")
if [ "$count" != "1" ]; then echo "[$label] old text found $count times, abort"; exit 1; fi

python - "$file" "$old" "$new" <<'PY'
import sys
p, o, n = sys.argv[1:]
s = open(p, encoding='utf-8').read()
open(p, 'w', encoding='utf-8', newline='').write(s.replace(o, n, 1))
PY

echo "[$label] diff:"; git diff --stat -- "$file"; git diff -U0 -- "$file" | grep '^[-+] '
dotnet test Modules/Payment/Payment.Tests/Payment.Tests.csproj --logger "console;verbosity=normal" > "$log" 2>&1
grep -E "^\s+Failed Payment|error CS" "$log" | sed 's/\[.*//' | sort -u
grep -E "Total tests|^ +(Passed|Failed): " "$log"

git checkout -- "$file"
echo "[$label] restored:"; git status --short
