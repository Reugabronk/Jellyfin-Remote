# Afstandsbediening, plug-in voor Jellyfin 12.x

Bedien Jellyfin op je laptop of tv met je telefoon. Getest met Jellyfin 12.4, met Chrome op de laptop en de browsermotoren van Chrome en Safari op de telefoon.

## Installeren (Docker)

1. Pak deze zip uit op je Jellyfin-node.
2. Voer in de uitgepakte map uit: `sh installeer.sh`
   Heet je container niet `jellyfin`? Dan: `sh installeer.sh naam-van-je-container`

Het script kopieert de plug-in, zet de rechten goed en herstart Jellyfin. Wie op dat moment kijkt, wordt onderbroken.

Gebruik je geen Docker, of wil je het zelf doen? Zet de map `Afstandsbediening_1.0.0.0` in de map `plugins` van Jellyfin en herstart Jellyfin. **Let op:** de gebruiker waaronder Jellyfin draait, moet in die map kunnen schrijven. Anders start Jellyfin niet meer op.

## Gebruiken

1. **Laptop:** open `http://IP-VAN-JELLYFIN:8096/tv` en klik op Start. Dat regelt volledig scherm, de tv-weergave en automatisch afspelen. Log de eerste keer in.
2. **Telefoon:** open `http://IP-VAN-JELLYFIN:8096/remote` en log in met hetzelfde account, of met Quick Connect.

Zet `/remote` op het beginscherm van je telefoon via Delen > Zet op beginscherm. Gebruik je een eigen domein met https, dan werken `/tv` en `/remote` daar ook.

Zet de slaapstand van je laptop uit zolang hij aan de tv hangt.

## Goed om te weten

- Bij Controlepaneel > Plug-ins staat bij deze plug-in een melding dat de details niet uit de repository komen. Dat klopt: hij is zelfgemaakt.
- De losse container `jellyfin-remote` is niet meer nodig. Verwijder hem met `docker compose down` in de map `jellyfin-afstandsbediening`.
- Thuis via http is je wachtwoord niet versleuteld. Gebruik buitenshuis alleen je https-adres of je VPN.

## Verwijderen

Via Controlepaneel > Plug-ins > Afstandsbediening > Deïnstalleren, en herstart Jellyfin.

Start Jellyfin niet meer op? Verwijder dan de map en herstart:

    docker exec -u 0 jellyfin sh -c 'rm -rf /config/plugins/Afstandsbediening_* /config/data/plugins/Afstandsbediening_*'
    docker restart jellyfin

## Zelf bouwen

De broncode staat in `broncode`. Met de .NET 10 SDK: `dotnet build -c Release`. Dit haalt `Jellyfin.Controller` 12.0.0 op van NuGet. Zelf heb ik gebouwd tegen de broncode van 12.0; de weg via NuGet is niet getest.
