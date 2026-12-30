#!/bin/sh
# Zet de plug-in in je Jellyfin-container en herstart die container.
# Gebruik: sh installeer.sh [naam van de container]     (zonder naam: jellyfin)
set -e
C=${1:-jellyfin}
P=Afstandsbediening_1.0.0.0
cd "$(dirname "$0")"

# Zoek de plug-inmap: officieel image = /config/plugins, linuxserver = /config/data/plugins
D=$(docker exec "$C" sh -c 'for d in "$JELLYFIN_DATA_DIR" /config/data /config; do
  if [ -n "$d" ] && [ -d "$d/plugins" ]; then echo "$d/plugins"; break; fi; done')
if [ -z "$D" ]; then
  echo "Geen map met plug-ins gevonden in container '$C'. Er is niets veranderd."
  exit 1
fi

# Oude versie weg, nieuwe erin, en de map van dezelfde gebruiker maken als Jellyfin zelf
docker exec -u 0 "$C" sh -c "rm -rf '$D'/Afstandsbediening_*"
docker cp "$P" "$C:$D/"
docker exec -u 0 "$C" sh -c "chown -R \$(stat -c %u:%g '$D') '$D/$P'"

docker restart "$C"
echo "Klaar. Open over een halve minuut /remote op je telefoon en /tv op je laptop."
