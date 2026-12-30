# Afstandsbediening voor Jellyfin

Bedien Jellyfin op je laptop of tv met je telefoon. Voor Jellyfin 12.0 en nieuwer.

## Installeren

1. Ga in Jellyfin naar **Controlepaneel > Plug-ins > Repository's beheren > Nieuwe repository**.
2. Vul een naam in, met dit adres:

       https://raw.githubusercontent.com/JOUW-GITHUB-NAAM/jellyfin-plugins/main/manifest.json

3. Ga terug naar **Plug-ins**, tik op **Beschikbaar**, open **Afstandsbediening** en kies **Installeren**.
4. Herstart Jellyfin via het **Controlepaneel**.

## Gebruiken

- **Laptop:** open `http://IP-VAN-JELLYFIN:8096/tv` en klik op Start.
- **Telefoon:** open `http://IP-VAN-JELLYFIN:8096/remote` en log in met hetzelfde account.

De broncode staat in `broncode.zip`. Licentie: GPL-3.0.
