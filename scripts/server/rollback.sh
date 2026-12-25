#!/usr/bin/env bash
# Rolls the server back to the previous version, exactly one step: the clone and IMAGE_TAG go to
# PREVIOUS_IMAGE_TAG, which is then emptied, so a second run refuses instead of going further back.
# The database is left as it is, with all data written since. Run it on the server from anywhere:
#   bash scripts/server/rollback.sh
# It works in the clone this script belongs to, two levels above it.
set -euo pipefail

# The whole script is one function called on the last line, so bash has read all of it before
# git checkout replaces this file with the previous commit's version (or removes it).
main() {
  cd "$(dirname "$0")/../.."
  local compose="docker compose -f compose.production.yaml --env-file .env"

  local previous
  previous=$(sed -n 's/^PREVIOUS_IMAGE_TAG=//p' .env | head -n 1)
  if [ -z "$previous" ]; then
    echo "Prethodne verzije nema: PREVIOUS_IMAGE_TAG u .env je prazan. Vraća se samo jedan korak." >&2
    exit 1
  fi

  # The previous images are already on the server and in GHCR, so nothing is built.
  echo "Vraćam server na verziju $previous."
  git checkout --detach "$previous"

  # Same replace-or-append as the deploy workflow.
  set_env() {
    if grep -q "^$1=" .env; then
      sed -i "s|^$1=.*|$1=$2|" .env
    else
      printf '%s=%s\n' "$1" "$2" >> .env
    fi
  }
  set_env IMAGE_TAG "$previous"
  set_env PREVIOUS_IMAGE_TAG ""
  $compose up -d

  # The health check goes through the frontend's Nginx, as a visitor's request would.
  local status=""
  for _ in $(seq 1 12); do
    # 127.0.0.1, not localhost: in the frontend container localhost may resolve to ::1,
    # where Nginx does not listen.
    status=$($compose exec -T frontend wget -qO- http://127.0.0.1/api/health 2>/dev/null || true)
    if [ "$status" = "Healthy" ]; then
      echo "Server radi verziju $previous, health check: Healthy."
      exit 0
    fi
    sleep 5
  done
  echo "Server je prebačen na verziju $previous, ali health check ni posle 60 sekundi ne javlja Healthy." >&2
  echo "Pogledajte log: docker compose -f compose.production.yaml logs --timestamps backend" >&2
  exit 1
}

main "$@"
