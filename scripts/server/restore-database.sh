#!/usr/bin/env bash
# Restores the database from one of the daily backups. Lists the backups, asks which one and
# asks for confirmation, then stops the backend, restores the database and starts the backend
# again, which applies any migrations the backup lacks. Everything written after the chosen
# backup is lost. Run it on the server from anywhere:
#   bash scripts/server/restore-database.sh
# It works in the clone this script belongs to, two levels above it.
set -euo pipefail

cd "$(dirname "$0")/../.."
compose="docker compose -f compose.production.yaml --env-file .env"

# The backups live in the backup service's volume, so they are listed through that container.
# The names hold the UTC time the backup was taken; the newest is listed first.
mapfile -t dumps < <($compose exec -T backup ls /backups | grep -E '^explorer-[0-9]{8}-[0-9]{6}\.dump$' | sort -r)
if [ "${#dumps[@]}" -eq 0 ]; then
  echo "Nema nijednog bekapa, ili servis backup ne radi (docker compose -f compose.production.yaml ps backup)." >&2
  exit 1
fi

# explorer-20261225-030000.dump -> 2026-12-25 03:00:00 UTC
backup_time() {
  local stamp=${1#explorer-}
  stamp=${stamp%.dump}
  echo "${stamp:0:4}-${stamp:4:2}-${stamp:6:2} ${stamp:9:2}:${stamp:11:2}:${stamp:13:2} UTC"
}

echo "Bekapi baze:"
for i in "${!dumps[@]}"; do
  echo "  $((i + 1))) $(backup_time "${dumps[$i]}")  ${dumps[$i]}"
done

read -r -p "Broj bekapa koji se vraća: " choice
if ! [[ "$choice" =~ ^[0-9]+$ ]] || [ "$choice" -lt 1 ] || [ "$choice" -gt "${#dumps[@]}" ]; then
  echo "Nepoznat izbor, ništa nije promenjeno." >&2
  exit 1
fi
dump=${dumps[$((choice - 1))]}
time=$(backup_time "$dump")

echo "Baza se vraća na bekap od $time. Gube se podaci upisani posle $time."
read -r -p "Upišite da za nastavak: " answer
if [ "$answer" != "da" ]; then
  echo "Odustano, ništa nije promenjeno."
  exit 1
fi

$compose stop backend
# pg_restore runs in the backup container, which has the connection in its PG* variables.
# The database is dropped and created empty first: restoring over it would keep tables that a
# newer migration created after the backup, and the backend would then fail to create them again
# when it applies that migration at startup.
if ! $compose exec -T backup sh -c 'dropdb --if-exists --force --maintenance-db=postgres "$PGDATABASE" && createdb --maintenance-db=postgres "$PGDATABASE" && pg_restore --no-owner --dbname="$PGDATABASE" "$1"' sh "/backups/$dump"; then
  echo "Vraćanje baze nije uspelo, pa backend ostaje zaustavljen, a baza je možda prazna. Proverite poruke iznad, pa ponovo pokrenite skriptu, sa istim ili drugim bekapom." >&2
  exit 1
fi
$compose start backend

# The health check goes through the frontend's Nginx, as a visitor's request would.
status=""
for _ in $(seq 1 12); do
  # 127.0.0.1, not localhost: in the frontend container localhost may resolve to ::1,
  # where Nginx does not listen.
  status=$($compose exec -T frontend wget -qO- http://127.0.0.1/api/health 2>/dev/null || true)
  if [ "$status" = "Healthy" ]; then
    echo "Baza je vraćena na bekap od $time, health check: Healthy."
    exit 0
  fi
  sleep 5
done
echo "Baza je vraćena na bekap od $time, ali health check ni posle 60 sekundi ne javlja Healthy." >&2
echo "Pogledajte log: docker compose -f compose.production.yaml logs --timestamps backend" >&2
exit 1
