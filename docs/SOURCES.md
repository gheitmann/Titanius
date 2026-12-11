# TITANIUS — Quelleninventar (Stand 11.12.2026)

Ziel dieser Datei: alle verfügbaren Quellen für den Skin TITANIUS (MediaPortal 1)
nachweisen, mit Prüfsumme, Umfang und Verwendungszweck. Grundlage für den Port
auf MediaPortal 1.39.

## 1. Primärquelle: das vollständige Skin-Paket

| | |
|---|---|
| Datei | `TITANIUS.mpe1`, Version **1.7.0.0** (18.07.2015) |
| Bezug | `https://www.team-mediaportal.com/index.php?option=com_customtree&task=att_download&link_id=307&cf_id=24` |
| Größe | 139.068.420 Bytes (132,63 MB) |
| SHA-256 | `adfd6a1866d0dbd2ea0ca5daecc2de044e66c53e46307759380400e113dee8fc` |
| Extension-GUID | `57c02e19-815d-4dd1-93f2-fc90d61b5eaf` (muss bei einem Update erhalten bleiben) |
| Inhalt | 2.504 Dateien: 525 XML, 1.870 PNG, 66 JPG, 14 DB, 12 WAV, 3 TTF, 1 BMP, 1 DLL |
| Ablage | `_incoming/TITANIUS-1.7.0.0.mpe1`, entpackt nach `source/`, rekonstruiert nach `tree/` |

Das MPE1 ist ein ZIP. Die Dateien liegen GUID-prefixed unter
`Installer{CopyFile}/`; `MediaPortalExtension.xml` (2,7 MB) bildet jede Datei auf
ihr Ziel ab (`%Skin%\TITANIUS\…`, `%Fonts%\…`, `%Config%\thumbs\…`,
`%Base%\plugins\process\…`). `tools/` enthält kein Rekonstruktionsskript; die
Zuordnung wurde einmalig mit `xml.etree` aufgebaut (`tree/` = 2.504 Dateien).

Rekonstruierte Struktur:

```
tree/
  skin/TITANIUS/            525 XML, Media/, Sounds/, Translations/ (8 Sprachen), Themes/ (5)
  fonts/                    AvalonType.ttf, AvalonTypeBold_0.ttf, AvalonTypeLight_0.ttf
  data/thumbs/              Skin FanArt (11), LogoManager-Design, CDArt, OnlineVideos-Sprachflags
  base/plugins/process/     SkinTranslations.dll (2011, 12.800 B)
```

**Wichtig:** Es gibt kein öffentliches Quellcode-Repository. Die GitHub-Suche
(`titanius in:name`) liefert nur fremde Projekte (`titanius-launcher` u. a.),
kein MediaPortal-Skin-Repo. Das MPE1 ist damit die einzige vollständige Quelle;
alle Forum-Dateien sind Ergänzungen/Fragmente.

## 2. Forum (Hinweis des Nutzers)

| Quelle | Inhalt | Verwendung |
|---|---|---|
| Thread **123990** „TITANIUS 1.7.0.0 … fresh new look“ (73 Seiten) | Ankündigung, Changelog, Screenshots, Testteam, 2014–2017 | Historie, Feature-Umfang, bekannte Bugs |
| Unterforum **674** | Bug-Thread 124712, Mods 124718, Sprachen 124694, Tutorial 124695, Donate 128229 | Support-Struktur |
| Thread **124718** „MODS and THEMES“ | `ixdvc-mods.zip` (Themes/ixdvc-Mods + Fonts), `BasicHome.Trakt.xml`, `Trakt.SkinSettings.xml`, `MyMusicPlayingNow.albuminfo.xml`, `MyMusicPlayingNow.xml`, `trakt.png` | Community-Mods, optionale Patches → `community/` |
| Thread **124694** „in YOUR language“ | `ru.xml` | Übersetzung → `community/` |
| Thread **124695** Tutorial | `RadiusFillCorners.zip` (Button-Grafiken) | Grafik-Quelle |
| Thread **141674** „Skin Properties MediaPortal 1“ | Property-Listen, Stand **1.39**, ZIP/PDF | Property-Referenz beim Port |
| Wiki „Skin-Changes“ | Änderungen ohne Skin-Versionssprung | Kompatibilitätsregeln |
| Wiki „Skin Logic Expressions“ | Ausdruckssyntax | MP1-5257-Prüfung |

Heruntergeladen nach `community/` (6 Dateien, Prüfsummen im Git-Commit).

## 3. Elternskin und 1.39-Referenzen

TITANIUS basiert auf **Titan**. Titan wird im MediaPortal-1-Repository
versioniert, d. h. die komplette Skin-Quelle liegt offen:

- `mediaportal/MediaPortal.Base/skin/Titan` bei Tag **Release_1.6.0** → Basisstand
  zur Titanius-Entwicklung (1.161 Dateien).
- derselbe Pfad bei Tag **Release_1.39.0** → Zielstand (1.877 Dateien,
  Änderungsstand 13.10.2026).
- `mediaportal/MediaPortal.Base/skin/DefaultWideHD` bei **Release_1.39.0** →
  gepflegte 1.39-Referenz (452 XML), laut Skin-Properties-Thread die
  verbindliche Vergleichsbasis.

Delta Titan 1.12.0 → 1.39.0: 92 Root-XML-Dateien neu (316 XML inklusive der
Unterordner `BasicHome.*`), 91 Root-XML geändert, 29 Dateien entfernt.
Lokal installiert (1.39, 13.10.2026): `C:\ProgramData\Team MediaPortal\MediaPortal\skin\Titan`
und `…\DefaultWideHD` — identisch zum Repo-Stand und ohne Download nutzbar.

## 4. Werkzeuge und Erfahrung aus der Backdrop-Session

- `tools/check_skin_references.py` (Backdrop) — prüft Texturen, `mask`,
  Fonts, Imports und die 198 Window-IDs gegen MP 1.39.
- `Source/Artwork/mp139-window-ids.json` — gepinnte 1.39-Window-IDs
  (aus DefaultWideHD abgeleitet).
- Isolierter Runtime-Client `C:\Users\49152\Documents\Codex\Testmedien\MediaPortal\runtime-test`
  (x64, eigenes `MediaPortalDirs.xml`, eigenes Log) — dort wurde die
  Baselinemessung gefahren (siehe `BASELINE.md`).
- MPEI-Regel aus Backdrop: `UniqueFileList` nach dem Bauen mit MpeCore neu
  erzeugen, sonst installiert der Native-Installer neue Dateien nicht.
- Topbar-Fix aus Backdrop: 3004 → 3005 (3004 ist das Volume-Overlay).

## 5. Nicht verwendbare Quellen

- „TITANIUS Essential“ (Thread 124196) — MPDisplay++-Skin, anderes Produkt.
- „Titanium Extended“ (MP2) — anderer Skin-Engine, keine Codebasis.
- `SkinTranslations.dll` von 2011 — läuft laut Testlauf in 1.39 noch, ist aber
  eine unbelegte Altlast (siehe Plan, Phase 6).
