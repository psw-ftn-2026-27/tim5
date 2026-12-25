#!/bin/sh
# Writes one backup of the database to /backups and keeps the newest seven. Runs inside the
# backup service of compose.production.yaml, daily by itself, or by hand on the server:
#   docker compose -f compose.production.yaml exec backup sh /scripts/backup-database.sh
# pg_dump reads the connection from the PG* variables the service sets.
set -eu

name="explorer-$(date -u +%Y%m%d-%H%M%S).dump"

# The dump gets its final name only once it is complete, so a failed run leaves no file that
# looks like a backup.
if ! pg_dump --format=custom --file="/backups/$name.tmp"; then
  rm -f "/backups/$name.tmp"
  echo "Backup failed: pg_dump did not finish, no backup written." >&2
  exit 1
fi
mv "/backups/$name.tmp" "/backups/$name"
echo "Backup written: /backups/$name"

# The names hold the UTC time, so a reverse sort lists the newest first.
ls /backups | grep -E '^explorer-[0-9]{8}-[0-9]{6}\.dump$' | sort -r | tail -n +8 | while read -r old; do
  rm -f "/backups/$old"
  echo "Old backup deleted: /backups/$old"
done
