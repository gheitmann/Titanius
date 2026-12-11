# Testmatrix TITANIUS 1.8 in MediaPortal 1.39

Durchgeführt am 11.12.2026 im isolierten x64-Client
(`…\Testmedien\MediaPortal\runtime-test`) mit `tools/run_window.py`: Der Client
startet direkt in der Ziel-Window-ID, nach 75 s werden Log und Skinname geprüft,
danach wird die Konfiguration zurückgestellt.

## Fenster

| ID | Fenster | Ergebnis | Typfehler |
|---|---|---|---|
| 35 | BasicHome | geöffnet (Titel „MediaPortal - Basic home“) | 0 |
| 2 | MyPictures | geöffnet | 0 |
| 4 | Settings | geöffnet | 0 |
| 6 | MyVideos | geöffnet | 0 |
| 501 | MyMusic (Songs) | geöffnet | 0 |
| 510 | MyMusicPlayingNow | geöffnet | 0 |
| 1 | TV Home | geöffnet (TvPlugin aktiviert) | 0 |
| 30 | MyRadio | geöffnet (TvPlugin aktiviert) | 0 |
| 600 | TV Guide | geöffnet (TvPlugin aktiviert) | 0 |

TV, Radio und TV-Guide wurden im zweiten Durchlauf mit aktivem `TvPlugin`
getestet: Die Fenster laden und rendern den Skin, auch ohne verbundenen
TV-Service. Dabei fiel ein echter Typfehler auf: in `tvOSD.xml` lag die ID 32
doppelt (Textbox „On tv NOW and NEXT“ und Button „Channel Button Down“); die
Textbox wurde auf 9032 umnummeriert. Danach alle drei Fenster mit 0 Typfehlern.

Offen bleibt nur ein Client mit **laufendem** TV-Service für echte
TV-Wiedergabe (Umschalten, Aufnahme, Timeshift).

## Themes

Theme wird über `SkinSettings.xml` (`section theme → name`) gesetzt, dann startet
der Client neu. Alle fünf Themes laden und rendern, jeweils ohne Typfehler:

| Theme | Logzeile | Typfehler |
|---|---|---|
| As blue as blue can be | `using theme As blue as blue can be` | 0 |
| Blue for boys pink for girls | `using theme Blue for boys pink for girls` | 0 |
| Box Fire! | `using theme Box Fire!` | 0 |
| Grey with holes | `using theme Grey with holes` | 0 |
| The aliens are coming! | `using theme The aliens are coming!` | 0 |

## Paket

- 2.592 Dateien, `UniqueFileList` = Gruppenliste, ZIP = 2.593 Einträge.
- GUID und Skin-Version unverändert, `PlatformCompatibility = AnyCPU`.
- Der echte Installer-Lebenszyklus (Install/Update/Uninstall über
  `MpeInstaller.exe`) wurde **nicht** ausgeführt: Der Installer läuft elevated,
  UIPI blockiert automatisierte Klicks, und UAC-Aktionen (RunAs, geplante
  Aufgabe mit `/RL HIGHEST`) verlangen eine Bestätigung durch den Nutzer.
  Ein früherer MpeCore-Versuch hat nur einen leeren Eintrag in
  `KnownExtensions.xml` hinterlassen; der wurde samt Ordner
  `Installer\V2\57c02e19-…` entfernt (Backups neben den XML-Dateien).

## Grenzen

- Dialoge (Rating, Preview, UserRating) wurden nicht interaktiv geöffnet; sie
  sind statisch geprüft (IDs, Controls, XML) und im Client ohne Fehler geladen.
- SkinSettings-Ausdrücke (MP1-5257) sind nicht automatisiert geprüft.
- Kein Screenshot-Vergleich; Belege sind Logzeilen und Dateizahlen.
