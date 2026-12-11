# Baseline: TITANIUS 1.7.0.0 in MediaPortal 1.39

Messung am 11.12.2026 im isolierten x64-Testclient
(`…\Testmedien\MediaPortal\runtime-test`, eigenes `MediaPortalDirs.xml`).
Nichts davon berührt die echte Installation; die Testkonfiguration wurde
anschließend auf den vorherigen Skin zurückgestellt.

## Aufbau

1. `tree/skin/TITANIUS` → `runtime-test\Data\Skin\TITANIUS`
2. `Data\Config\MediaPortal.xml`: `skin/name = TITANIUS`, `startbasichome = yes`,
   `lastactivemodule = 35` (BasicHome). Backup: `MediaPortal.xml.bak-titanius`.
3. `Data\Cache\TITANIUS` gelöscht, Client mit `/windowed` gestartet, 90 s gewartet.
4. Fenstertitel geprüft, Log ausgewertet, Client per `CloseMainWindow()` beendet.

## Ergebnis

Der Skin **lädt und startet**: Fenstertitel „MediaPortal - Basic home“,
Logzeile `Main: Skin is TITANIUS using theme Skin default`, 525 XML ohne
Parse-Fehler, TexturePacker baut den Cache.

Damit ist belegt: 1.39 blockiert den Skin nicht vollständig — die Schäden sind
punktuell, aber eindeutig messbar.

### Fehlende Pflicht-Controls (`GUIWindow:OnWindowLoaded`)

| Fenster | fehlende Control-IDs | Treffer im Log |
|---|---|---|
| `videoOverlay.xml` | 0, 1, 2, 3, 4, 5, 6, 7, 8 | 18 |
| `musicOverlay.xml` | 0–12 | 26 |
| `MyMusicPlayingNow.xml` | 30, 31, 112, 998, 999 | 10 |
| `stdKeyboard.xml` | 2 | 2 |

**Einordnung (Referenzmessung):** Derselbe Lauf mit dem gebündelten **Titan
1.39** erzeugt 54 dieser Warnungen (videoOverlay 18, musicOverlay 26,
MyMusicPlayingNow 8, stdKeyboard 2) und **null** Typfehler
(`docs/logs/reference-titan-1.39.log`). Die fehlenden IDs sind also
Engine-Erwartungen, die der Referenzskin ebenfalls nicht erfüllt — kein
Titanius-Defekt. Nur DefaultWideHD implementiert sie vollständig.

MediaPortal erwartet diese IDs (Fenster-Properties `_videoRectangle`,
`_videoWindow`, `_labelPlayTime`, …). Fehlen sie, bleiben OSD/Overlay-Bereiche
leer bzw. ohne Fortschritt/Zeit — der Skin „läuft“, ist aber nicht vollständig.

### Weitere Logbefunde

- `GUIWindow:OnWindowLoaded … MyMusicPlayingNow.xml control id:1 ex: GUIImage
  kann nicht in GUILabelControl konvertiert werden` (2×) — der Skin liefert an
  ID 1 ein Bild, das Fenster erwartet dort ein Label. Ursache: doppelte ID 1 in
  `myMusicPlayingNow.hiddenmenu.xml` (Tab-Bild + Menü-Label). **Behoben**
  (Bild auf 9001, Pause-Icon auf 1901); Nachlauf: 0 Typfehler.
- `GUIWindowManager: Could not find window 87950` (2×) — Plugin-Fenster ohne
  Skin-Datei (LatestMediaHandler-Kontext).
- `GUIFontManager: Font with the name '-' does not exist` (4×) — Skin nutzt `-`
  als Fontname.
- `SkinTranslationsPlugin: Starting plugin … Translating skin` — die
  2011er-DLL läuft in 1.39 noch.
- TexturePacker-Warnungen „too large to be cached“ sind bei 1080p-Texturen
  normal und kein Fehler.

### Grenzen dieser Messung

Getestet wurde der Start bis BasicHome. TV, Radio, Musik, Videos, Bilder,
Einstellungen und Dialoge wurden **nicht** geöffnet; deren Zustand ist nur
statisch bewertet (siehe `PLAN-1.39.md`, Testmatrix). Der Lauf ist die
Referenz, gegen die der Port geprüft wird: Nach dem Port darf keine
`missing control id`-Zeile und kein `Could not find window` für Core-Fenster
mehr auftreten.

## Nachlauf nach Phase 1–4 (11.12.2026)

Gleicher Client, gleiche Startbedingung (BasicHome), Skin mit allen bisherigen
Änderungen:

- 0 Typfehler (`ex:`), 0 fehlende Imports, 0 unbekannte Fonts.
- Nur noch eine Font-Warnung: `waitcursor` — der Name kommt nicht aus dem Skin,
  sondern aus der Engine (Mauszeiger-Fenster).
- Die verbliebenen `missing control id`-Zeilen entsprechen dem Titan-Referenzlauf
  (54) plus zwei zusätzliche MyMusic-IDs; keine neuen Fenster betroffen.
- Log: `docs/logs/after-phase4-2026-12-11.log`.

## x86-Gegenprobe (gleicher Tag)

Derselbe Skin im 32-Bit-Client `runtime-test-x86` (eigene `data`-Struktur,
`SkinTranslations.dll` in `plugins/process` vorhanden und aktiv):

- Start erfolgreich: `Main: Skin is TITANIUS using theme Skin default`,
  Fenstertitel „MediaPortal - Startbildschirm“.
- **Dieselben** fehlenden Pflicht-IDs wie x64: 18× `videoOverlay`,
  26× `musicOverlay`, 10× `MyMusicPlayingNow`, 2× `stdKeyboard`.
- Zusätzlich derselbe Typfehler in `MyMusicPlayingNow.xml` (ID 1, Bild statt
  Label) — also architekturunabhängig.
- `SkinTranslationsPlugin` wird geladen, kein `BadImageFormatException`.

Log: `docs/logs/baseline-2026-12-11-x86.log`. Damit ist der Skin-Start auf
**x86 und x64** belegt; die verbleibenden Fehler sind Skin-Inhalt, nicht
Bitness.
