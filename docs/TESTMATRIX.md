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
| 1 | TV Home | **nicht geöffnet** — `Could not find window 1` | 0 |
| 30 | MyRadio | **nicht geöffnet** — `Could not find window 30` | 0 |
| 600 | TV Guide | **nicht geöffnet** — `Could not find window 600` | 0 |

TV und Radio sind im Testclient deaktiviert (kein TV-Service, TvPlugin aus), um
Fokus-/Verbindungsfehler bei den übrigen Tests zu vermeiden. Die drei Fenster
brauchen einen Client mit laufendem TV-Service; das ist der einzige offene
Runtime-Punkt.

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
  `MpeInstaller.exe`) wurde **nicht** ausgeführt: Der API-Weg
  (`PackageClass.Install`) schreibt außerhalb der MPE-Umgebung keine Dateien,
  und `MpeInstaller` gegen die echte Installation zu starten ist ohne
  ausdrückliche Freigabe nicht zulässig.

## Grenzen

- Dialoge (Rating, Preview, UserRating) wurden nicht interaktiv geöffnet; sie
  sind statisch geprüft (IDs, Controls, XML) und im Client ohne Fehler geladen.
- SkinSettings-Ausdrücke (MP1-5257) sind nicht automatisiert geprüft.
- Kein Screenshot-Vergleich; Belege sind Logzeilen und Dateizahlen.
