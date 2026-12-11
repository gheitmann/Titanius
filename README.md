# TITANIUS für MediaPortal 1.39

Inoffizieller Kompatibilitäts-Port des Community-Skins **TITANIUS** auf
MediaPortal 1.39 (x86 und x64). Kein Autoren-Update: der Skin stammt von
**powermarcel10**, letzte Fassung 1.7.0.0 vom 18.07.2015. Dieses Repository
führt ihn als eigenen Zweig weiter und nennt die Quelle bei jeder Änderung.

## Stand

- Upstream-Quelle vollständig importiert (`tree/`, Tag `v1.7.0.0-upstream`).
- **Phase 1 erledigt:** Topbar 3004→3005, DialogPreview 2012→4587, vier
  Trakt-IDs korrigiert; `DialogUserRating`, `PictureExifInfo`, `myNotifier`
  (+Facade/Hiddenmenu/Include), `settings_Extras` und die
  `common.default.background`-Includes ergänzt. Statisch: 0 ID-Mismatches,
  7 verbleibende Titan-Dateien sind Plugins/Legacy und dokumentiert.
- **Phase 2 teilweise erledigt:** doppelte Control-ID 1 in
  `myMusicPlayingNow.hiddenmenu.xml` und Pause-Icon-ID behoben — 0 Typfehler
  im Client. Die fehlenden Overlay-IDs sind auch im Referenzskin Titan offen
  und bleiben optionale Politur.
- **Phase 3 teilweise erledigt:** Radio-Hiddenmenu ist mit Titan 1.39
  strukturgleich (kein Port nötig); OSD-Speed-Anzeigen 2x–32x in Video- und
  TV-OSD ergänzt; Aufnahme-Thumbnails mit `keepaspectratio`/`centered`/`zoom`;
  12 leere Font-Angaben ersetzt. Offen: SkinSettings-Ausdrücke (MP1-5257).
- **Phase 4 teilweise erledigt:** 21 Fontnamen definiert, `titan.version.xml`
  ergänzt, defekte `common.overlays.xml`-Importe entfernt, 42 fehlende
  Texturen auf vorhandene Titanius-Assets umgebogen. Offen: nur noch
  40 plugin-provided Assets in der Baseline, keine eigenen Lücken.
- **Phase 5 erledigt:** alle fünf Themes laden (`using theme …`), 0 Typfehler.
- **Phase 6 erledigt:** MPEI `TITANIUS-1.8.0.0-MP139.mpe1` gebaut
  (2.592 Dateien, 141,9 MB, SHA-256 `10ef8799…98848`), GUID und Skin-Version
  unverändert, AnyCPU, MP-1.39-Abhängigkeit gesetzt, `SkinSettings.xml` mit
  `NeverOverwrite`. Pipeline und Prüfungen in `docs/PACKAGING.md`.
- **Phase 7 teilweise:** Fenster BasicHome, MyPictures, Settings, MyVideos,
  MyMusic, PlayingNow sowie mit aktivem TvPlugin TV Home, MyRadio und TV Guide
  geöffnet, jeweils 0 Typfehler; echte TV-Wiedergabe braucht einen Client mit
  laufendem TV-Service. Installer-Lebenszyklus offen (`docs/TESTMATRIX.md`).
- Statischer Befund und Runtime-Baseline: `docs/`, `report/`.
- Port-Plan: `docs/PLAN-1.39.md`.

## Quelle

| | |
|---|---|
| Paket | `TITANIUS.mpe1` 1.7.0.0 (18.07.2015) |
| Größe | 139.068.420 Bytes |
| SHA-256 | `adfd6a1866d0dbd2ea0ca5daecc2de044e66c53e46307759380400e113dee8fc` |
| Extension-GUID | `57c02e19-815d-4dd1-93f2-fc90d61b5eaf` |
| Ablage | Forum/Extensions-Repository; das MPE1 selbst wird wegen der GitHub-Dateigrenze (100 MB) nicht eingecheckt |
| Herkunft | `https://www.team-mediaportal.com/de/erweiterungen/skins/widescreen/titanius` |

Bestand: 2.504 Dateien — 525 XML, 1.870 PNG, 5 Themes, 8 Sprachdateien,
3 TTF, `SkinTranslations.dll`.

## Kompatibilität x86 / x64

Der Skin selbst ist architekturneutral: nur XML, PNG/JPG, WAV, TTF und DB.
Die einzige Binärdatei ist `base/plugins/process/SkinTranslations.dll`:

- PE32, Machine `0x014c`, **CorFlags `ILONLY = 1`, `32BITREQUIRED = 0`**
  → effektiv **AnyCPU**, lädt im 32- und im 64-Bit-Client.
- Im x64-Testclient belegt: `SkinTranslationsPlugin: Starting plugin` …
  `Translating skin`.
- x86-Gegenprobe erledigt: derselbe Skin startet im 32-Bit-Client, die
  `SkinTranslations.dll` lädt ohne `BadImageFormatException`
  (`docs/logs/baseline-2026-12-11-x86.log`).

Das MPEI-Paket bleibt **ein** Paket für beide Architekturen (MPE löst
`%Base%`, `%Skin%`, `%Fonts%` je Installation auf). Es werden keine
MP-Assemblies und keine architekturspezifischen Dateien mitgeliefert.
Prüfwerkzeug: `python tools/check_binary_arch.py`.

## Struktur

```
tree/skin/TITANIUS/     Skin-Quelle (525 XML, Media, Sounds, Translations, 5 Themes)
tree/fonts/             Avalon-Type-TTFs
tree/data/thumbs/       FanArt, LogoManager, CDArt, OnlineVideos-Sprachflags
tree/base/plugins/      SkinTranslations.dll (AnyCPU, 2011)
community/              Forum-Beiträge: Mods, Themes, ru.xml, Button-Grafiken
docs/                   SOURCES, BASELINE, PLAN-1.39, Baseline-Log
packaging/              MediaPortalExtension.xml der 1.7.0.0
report/                 skin-report.json (statischer Befund)
tools/                  skin_report.py, check_binary_arch.py, mp139-window-ids.json
```

## Prüfen

```powershell
python tools\skin_report.py          # Texturen, Fonts, Imports, Window-IDs
python tools\check_binary_arch.py    # Binärdateien auf x86/x64-Tauglichkeit
```

Der Report schreibt `report/skin-report.json`. Referenzskin-Pfad über
`MP_SKIN_DIR` überschreibbar (Standard:
`C:\ProgramData\Team MediaPortal\MediaPortal\skin`).

## Rechte

TITANIUS, alle Grafiken und Texte: **powermarcel10**. Dieses Repository ist
privat, dient der technischen Weiterentwicklung und veröffentlicht keine
fremden Binärpakete. Bei einer Weitergabe außerhalb dieses Repos ist die
Zustimmung des Autors einzuholen.
