# Afstandsbediening voor Jellyfin

Bedien Jellyfin op je tv of laptop vanuit de Jellyfin-app op je telefoon. Voor Jellyfin 12.0 en nieuwer.

## Installeren

1. Ga in Jellyfin naar **Controlepaneel > Plug-ins > Repository's beheren > Nieuwe repository**.
2. Vul een naam in, met dit adres:

       https://raw.githubusercontent.com/Reugabronk/Jellyfin-Remote/main/plugins/manifest.json

3. Ga terug naar **Plug-ins**, tik op **Beschikbaar**, open **Afstandsbediening** en kies **Installeren**.
4. Herstart Jellyfin via het **Controlepaneel**.
5. Ververs Jellyfin op je tv of laptop, en sluit de Jellyfin-app op je telefoon en open hem opnieuw.

## Gebruiken

1. Zet Jellyfin aan op je tv of laptop. Aparte adressen zijn niet nodig.
2. Open de Jellyfin-app op je telefoon met hetzelfde account en tik bovenin op het icoon van de afstandsbediening.

- **Pijltjes:** bij je eerste pijltje schakelt een browser op de laptop naar de tv-weergave van Jellyfin. Terugzetten kan onder **Weergave op het scherm**.
- **Film kiezen:** via **Films en series**, of open een film in de app en tik daarna op de afstandsbediening.
- **Andere clients:** alles wat Jellyfin op afstand laat bedienen werkt, bijvoorbeeld Jellyfin MPV Shim en Android TV. Je ziet alleen de knoppen die het apparaat kent.
- **Swiftfin** laadt de webclient niet en krijgt de knop dus niet. Gebruik daar `/remote` achter je Jellyfin-adres.

De broncode staat in `broncode.zip`. Licentie: GPL-3.0.