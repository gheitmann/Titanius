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
- Der Lifecycle ist headless über `ZipProviderClass.Load(.mpe1)` +
  `PackageClass.Install()/UnInstall()` nachgewiesen (isolierter Client
  `_lc/mp`, `tools/MpeLifecycle3.cs`): 1.7 → 2.459 Dateien, Update auf 1.8 →
  2.548 Dateien (alle 2.548 Skin-Ziele), `DialogUserRating.xml` vorhanden,
  `SkinSettings.xml` mit Nutzermarke erhalten, 3 Avalon-TTFs und
  `plugins/process/SkinTranslations.dll` kopiert, Uninstall entfernt die
  1.8-Dateien wieder (zurück auf 2.459).
- Wichtig: `PackageClass.Install()` kopiert **nichts**, wenn das Paket per
  `PackageClass.Load(xml)` geladen wurde — `ZipProvider` bleibt dann ohne
  Quelle und `CopyFile` schluckt die Ausnahme. Nur der Weg über
  `ZipProvider.Load(.mpe1)` funktioniert.
- Der GUI-Wizard (`MpeInstaller.exe`) bricht nach der Versionsabfrage ab,
  solange ein Registrierungseintrag der GUID existiert; der Eintrag wird bei
  jedem Versuch neu angelegt (`Installer (x64)\V2\<guid>` + `InstalledExtensions.xml`).
  Beide Stores wurden bereinigt (Backups `.bak-titanius*`).

## Grenzen

- Dialoge (Rating, Preview, UserRating) wurden nicht interaktiv geöffnet; sie
  sind statisch geprüft (IDs, Controls, XML) und im Client ohne Fehler geladen.
- SkinSettings-Ausdrücke (MP1-5257) sind nicht automatisiert geprüft.
- Kein Screenshot-Vergleich; Belege sind Logzeilen und Dateizahlen.

### Echte Installation (elevated Probe, 11.12.2026)

`tools/MpeReal.cs` lief mit `Start-Process -Verb RunAs` gegen die reale
Installation (`ProgramData\...\MediaPortal`, `Program Files\...\MediaPortal`,
`C:\Windows\Fonts`):

```
isElevated=True
install: files=2548 ratingDialog=True fonts=3 plugin=True registered=2629
uninstall: files=0 fonts=0 plugin=True
```

- 2.548 Skin-Dateien, `DialogUserRating.xml`, 3 Avalon-TTFs und
  `SkinTranslations.dll` wurden geschrieben; `registered=2629` zeigt die
  Uninstall-Liste.
- Nach `UnInstall()` ist der Skin-Ordner vollständig entfernt (0 Dateien),
  keine Fonts mehr; die vorhandene `plugins\process\SkinTranslations.dll`
  (Datum 13.10.) wurde gesichert und wiederhergestellt, nicht gelöscht.
- Keine Reste in `thumbs`/`cache`, GUID nicht mehr in `InstalledExtensions.xml`.

### GUI-Installation über den Wizard (11.12.2026, 1.8.0.2)

Der Wizard lief erst, nachdem die fehlenden `<Sections>` (Welcome Screen,
Install Section, Setup Complete) aus 1.7 wieder im Paket waren — ohne Sections
hatte er keine Seite und schloss sich sofort.

```
skin\TITANIUS            2548 Dateien
DialogUserRating.xml     vorhanden
SkinSettings.xml         vorhanden
themes                   vorhanden
Avalon-Fonts            3
SkinTranslations.dll     geschrieben (Zeitstempel 11.12.)
InstalledExtensions       TITANIUS 1.8 (MP 1.39) 1.8.0.2
```

Zusätzlich: `Force to uninstall on update = no` (sonst versucht der Wizard die
Vorversion zu deinstallieren und bricht bei leerer Uninstall-Liste ab) und
`DoUpdateInStartUp = false` in `InstallerSettings.xml` (der Auto-Update-Check
fragt den Katalog per http ab und scheitert an 308).

### Laufzeitmatrix mit dem installierten Stand (11.12.2026)

Client: `runtime-test` (x64, MediaPortal 1.39), Skin aus der echten
Installation synchronisiert (2.548 Dateien).

| Fenster | Skin geladen | Typfehler | missing control ids |
|---|---|---|---|
| 1 Home | TITANIUS | 0 | 0 |
| 2 Pictures | TITANIUS | 0 | 60 |
| 4 Settings | TITANIUS | 0 | 56 |
| 6 Videos | TITANIUS | 0 | 56 |
| 501 Music Songs | TITANIUS | 0 | 68 |
| 510 Now Playing | TITANIUS | 0 | 60 |
| 4587 DialogPreview (neue ID) | TITANIUS | 0 | 60 |
| 30 Radio | not_found | 0 | 62 |
| 600 TV Guide | not_found | 0 | 62 |
| 3 / 5 | not_found | 0 | – |

- 30 und 600 sind **keine** Skin-Fehler: derselbe Client meldet mit dem
  mitgelieferten Titan dieselben `not_found`-Zeilen (Live-TV/Radio im
  Testclient nicht erreichbar).
- 3 und 5 existieren in keinem der beiden Skins.
- Die 56–68 `missing control id`-Warnungen sind Engine-Erwartungen für
  Overlays (Video/Music/Keyboard); Titan erzeugt im selben Lauf 54–60.

### Themes

`tools/run_themes.py` schreibt das Theme in `SkinSettings.xml` (Section
`theme`, gelesen über `SKSettings`, **nicht** `MediaPortal.xml`):

| Theme | geladen | Typfehler |
|---|---|---|
| As blue as blue can be | ja | 0 |
| Blue for boys pink for girls | ja | 0 |
| Box Fire! | ja | 0 |
| Grey with holes | ja | 0 |
| The aliens are coming! | ja | 0 |

### Fenster-ID-Abdeckung

Titanius definiert **263** Fenster-IDs, Titan 167. Nur in Titan vorhanden sind
6 Plugin-Fenster (Shoutcast 2345, myweather 2600, tvgemist 6799,
PowerControl 7983, MP1StudioSettings 8917, Pandora 82341) — Plugins sind nicht
Teil des Skins.

### Deinstallation (11.12.2026)

Der Wizard-Uninstall über MPE braucht Adminrechte; ohne Elevation wurde
manuell aufgeräumt:

| Element | Ergebnis |
|---|---|
| `skin\TITANIUS` | entfernt (2.548 Dateien) |
| `Installer (x64)\V2\57c02e19-…` | entfernt (UninstallInfo 834 KB, BackUp-Baum) |
| `InstalledExtensions.xml` / `KnownExtensions.xml` | GUID-Einträge entfernt (Backups `.bak-titanius7-*`) |
| `plugins\process\SkinTranslations.dll` | unverändert: SHA-256 identisch mit dem Backup vor der Installation (`ea1123a8…`) |
| Avalon-Fonts | **3 Dateien bleiben**: `AvalonType.ttf`, `AvalonTypeBold_0.ttf`, `AvalonTypeLight_0.ttf` (Schreibrechte auf `C:\Windows\Fonts` fehlen) |

Der MPE-eigene Uninstall-Weg (`UnInstallInfoCollection.Load()`) wurde
vorbereitet (`tools/MpeUninstall.cs`), scheiterte aber an der Rechteabfrage.
