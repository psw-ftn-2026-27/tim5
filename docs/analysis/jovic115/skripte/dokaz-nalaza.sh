#!/usr/bin/env bash
# Dokazi nalaza V1 i V2 i kontrolni pozivi iz analize bezbednosti (analiza-bezbednosti.md).
# SAMO za lokalni razvoj: backend pokrenut u Development okruženju na http://localhost:5000
# (iz backend/Host.Api: ASPNETCORE_ENVIRONMENT=Development dotnet run) i lokalna baza explorer
# sa demo nalozima. Skripta u lokalnoj bazi pravi privremenu turu i proizvod i na kraju ih briše.
set -u
B=http://localhost:5000
PSQL_BIN=${PSQL_BIN:-"/c/Program Files/PostgreSQL/18/bin/psql.exe"}
psql_q() { PGPASSWORD=admin "$PSQL_BIN" -U postgres -h localhost -d explorer -t -A -c "$1"; }
login() { curl -s -X POST $B/api/identity/login -H "Content-Type: application/json" -d "{\"email\":\"$1\",\"password\":\"$2\"}"; }
token() { login "$1" "$2" | sed 's/.*"accessToken":"\([^"]*\)".*/\1/'; }

echo "--- V1: 30 pogrešnih prijava, pa ispravna"
for i in $(seq 1 30); do
  curl -s -o /dev/null -w '%{http_code}\n' -X POST $B/api/identity/login -H 'Content-Type: application/json' \
    -d '{"email":"explorer1@explorer.dev","password":"Wrong1!"}'
done | sort | uniq -c
curl -s -o /dev/null -w "ispravna lozinka posle 30 promašaja: %{http_code}\n" -X POST $B/api/identity/login \
  -H 'Content-Type: application/json' -d '{"email":"explorer1@explorer.dev","password":"Password1!"}'

T1=$(token explorer1@explorer.dev 'Password1!')
T2=$(token explorer2@explorer.dev 'Password1!')

echo "--- S1: zaglavlja odgovora backenda"
curl -s -D - -o /dev/null $B/api/payment/wallets/mine -H "Authorization: Bearer $T1" | tr -d '\r'

echo "--- Kontrolni pozivi (očekuje se 401, 403, 404, 404)"
curl -s -o /dev/null -w "neprijavljen -> moj novčanik: %{http_code}\n" $B/api/payment/wallets/mine
curl -s -o /dev/null -w "explorer -> admin lista turista: %{http_code}\n" "$B/api/payment/tourists?username=a" -H "Authorization: Bearer $T2"
TID=$(curl -s $B/api/exploration/tours/mine -H "Authorization: Bearer $T1" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
curl -s -o /dev/null -w "explorer2 -> statistika tuđe ture: %{http_code}\n" $B/api/exploration/tours/mine/$TID/statistics -H "Authorization: Bearer $T2"
curl -s -o /dev/null -w "explorer2 -> tuđa tura (mine/id): %{http_code}\n" $B/api/exploration/tours/mine/$TID -H "Authorization: Bearer $T2"

echo "--- V2: kupovina ture u nacrtu"
TOUR=$(curl -s -X POST $B/api/exploration/tours -H "Authorization: Bearer $T1" -H "Content-Type: application/json" \
  -d '{"name":"Bezbednost proba nacrt","description":"Privremena tura za dokaz nalaza.","difficulty":"Easy","tags":["proba"],"recommendedGroupSize":{"min":1,"max":4}}' \
  | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "status ture: $(psql_q "select \"Status\" from exploration.\"Tours\" where \"Id\"='$TOUR'")"
# Stanje kada PublishAsync napravi proizvod u Payment-u, a čuvanje ture u Exploration-u ne uspe.
psql_q "insert into payment.\"Products\" values (gen_random_uuid(), '$TOUR', 'Bezbednost proba nacrt', '20000000-0000-0000-0000-000000000001', 0, current_date)" > /dev/null
curl -s -o /dev/null -w "explorer2 vidi pregled nacrta: %{http_code}\n" $B/api/exploration/tours/published/$TOUR -H "Authorization: Bearer $T2"
curl -s -o /dev/null -w "dodavanje u korpu: %{http_code}\n" -X POST $B/api/payment/cart/items -H "Authorization: Bearer $T2" \
  -H "Content-Type: application/json" -d "{\"entityId\":\"$TOUR\"}"
PUR=$(curl -s -X POST $B/api/payment/cart/checkout -H "Authorization: Bearer $T2" -H "Content-Type: application/json" \
  -d '{"couponCode":null,"giftCardId":null,"shownTotal":0}' | tr -d '"')
echo "plaćanje, ID kupovine: $PUR"
echo "token kupovine za nacrt: $(psql_q "select count(*) from payment.\"TourPurchaseTokens\" where \"EntityId\"='$TOUR'")"

echo "--- Čišćenje lokalne baze"
psql_q "delete from payment.\"TourPurchaseTokens\" where \"EntityId\"='$TOUR'" > /dev/null
psql_q "delete from payment.\"Purchases\" where \"Id\"='$PUR'" > /dev/null
psql_q "delete from payment.\"Products\" where \"EntityId\"='$TOUR'" > /dev/null
psql_q "delete from exploration.\"Tours\" where \"Id\"='$TOUR'" > /dev/null
echo "gotovo"
