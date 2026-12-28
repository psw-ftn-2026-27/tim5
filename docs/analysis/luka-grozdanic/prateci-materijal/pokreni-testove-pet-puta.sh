#!/usr/bin/env bash
# Pokreće pun skup backend testova pet puta zaredom i čuva sažetak i ceo log svakog pokretanja,
# da poruka greške ne nestane ako test padne samo ponekad. Pokreće se iz korena repozitorijuma.
set -u
out="${1:-test-runs}"
mkdir -p "$out"
cd backend || exit 1
dotnet build -v q --nologo | tail -1
for i in 1 2 3 4 5; do
  echo "=== RUN $i" >> "../$out/summary.txt"
  dotnet test --no-build --nologo > "../$out/run$i.log" 2>&1
  grep -E "Passed!|Failed!" "../$out/run$i.log" >> "../$out/summary.txt"
done
cat "../$out/summary.txt"
