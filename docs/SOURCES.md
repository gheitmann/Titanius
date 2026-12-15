# TITANIUS — source inventory (as of 11.12.2026)

Purpose of this file: document all available sources for the TITANIUS skin
(MediaPortal 1), with checksum, scope and intended use. Basis for the port
to MediaPortal 1.39.

## 1. Primary source: the complete skin package

| | |
|---|---|
| File | `TITANIUS.mpe1`, version **1.7.0.0** (18.07.2015) |
| Origin | `https://www.team-mediaportal.com/index.php?option=com_customtree&task=att_download&link_id=307&cf_id=24` |
| Size | 139.068.420 bytes (132,63 MB) |
| SHA-256 | `adfd6a1866d0dbd2ea0ca5daecc2de044e66c53e46307759380400e113dee8fc` |
| Extension GUID | `57c02e19-815d-4dd1-93f2-fc90d61b5eaf` (must be preserved on an update) |
| Contents | 2.504 files: 525 XML, 1.870 PNG, 66 JPG, 14 DB, 12 WAV, 3 TTF, 1 BMP, 1 DLL |
| Storage | `_incoming/TITANIUS-1.7.0.0.mpe1`, extracted to `source/`, reconstructed to `tree/` |

The MPE1 is a ZIP. The files sit GUID-prefixed under
`Installer{CopyFile}/`; `MediaPortalExtension.xml` (2,7 MB) maps every file to
its destination (`%Skin%\TITANIUS\…`, `%Fonts%\…`, `%Config%\thumbs\…`,
`%Base%\plugins\process\…`). `tools/` contains no reconstruction script; the
mapping was built once with `xml.etree` (`tree/` = 2.504 files).

Reconstructed structure:

```
tree/
  skin/TITANIUS/            525 XML, Media/, Sounds/, Translations/ (8 languages), Themes/ (5)
  fonts/                    AvalonType.ttf, AvalonTypeBold_0.ttf, AvalonTypeLight_0.ttf
  data/thumbs/              skin fan art (11), LogoManager design, CDArt, OnlineVideos language flags
  base/plugins/process/     SkinTranslations.dll (2011, 12.800 B)
```

**Important:** There is no public source code repository. The GitHub search
(`titanius in:name`) yields only third-party projects (`titanius-launcher` and
others), no MediaPortal skin repo. The MPE1 is therefore the only complete
source; all forum files are supplements/fragments.

## 2. Forum (user's hint)

| Source | Content | Use |
|---|---|---|
| Thread **123990** "TITANIUS 1.7.0.0 … fresh new look" (73 pages) | Announcement, changelog, screenshots, test team, 2014–2017 | History, feature scope, known bugs |
| Subforum **674** | Bug thread 124712, mods 124718, languages 124694, tutorial 124695, donate 128229 | Support structure |
| Thread **124718** "MODS and THEMES" | `ixdvc-mods.zip` (Themes/ixdvc-Mods + Fonts), `BasicHome.Trakt.xml`, `Trakt.SkinSettings.xml`, `MyMusicPlayingNow.albuminfo.xml`, `MyMusicPlayingNow.xml`, `trakt.png` | Community mods, optional patches → `community/` |
| Thread **124694** "in YOUR language" | `ru.xml` | Translation → `community/` |
| Thread **124695** tutorial | `RadiusFillCorners.zip` (button graphics) | Graphics source |
| Thread **141674** "Skin Properties MediaPortal 1" | Property lists, as of **1.39**, ZIP/PDF | Property reference during the port |
| Wiki "Skin Changes" | Changes without a skin version bump | Compatibility rules |
| Wiki "Skin Logic Expressions" | Expression syntax | MP1-5257 check |

Downloaded to `community/` (6 files, checksums in the git commit).

## 3. Parent skin and 1.39 references

TITANIUS is based on **Titan**. Titan is versioned in the MediaPortal 1
repository, i.e. the complete skin source is openly available:

- `mediaportal/MediaPortal.Base/skin/Titan` at tag **Release_1.6.0** → base state
  for Titanius development (1.161 files).
- the same path at tag **Release_1.39.0** → target state (1.877 files,
  last changed 13.10.2026).
- `mediaportal/MediaPortal.Base/skin/DefaultWideHD` at **Release_1.39.0** →
  maintained 1.39 reference (452 XML), according to the skin properties thread the
  authoritative comparison basis.

Delta Titan 1.12.0 → 1.39.0: 92 root XML files new (316 XML including the
`BasicHome.*` subfolders), 91 root XML changed, 29 files removed.
Locally installed (1.39, 13.10.2026): `C:\ProgramData\Team MediaPortal\MediaPortal\skin\Titan`
and `…\DefaultWideHD` — identical to the repo state and usable without a download.

## 4. Tools and experience from the Backdrop session

- `tools/check_skin_references.py` (Backdrop) — checks textures, `mask`,
  fonts, imports and the 198 window IDs against MP 1.39.
- `Source/Artwork/mp139-window-ids.json` — pinned 1.39 window IDs
  (derived from DefaultWideHD).
- Isolated runtime client `C:\Users\49152\Documents\Codex\Testmedien\MediaPortal\runtime-test`
  (x64, own `MediaPortalDirs.xml`, own log) — the baseline measurement was run
  there (see `BASELINE.md`).
- MPEI rule from Backdrop: regenerate `UniqueFileList` with MpeCore after
  building, otherwise the native installer does not install new files.
- Topbar fix from Backdrop: 3004 → 3005 (3004 is the volume overlay).

## 5. Unusable sources

- "TITANIUS Essential" (thread 124196) — MPDisplay++ skin, a different product.
- "Titanium Extended" (MP2) — different skin engine, no code base.
- `SkinTranslations.dll` from 2011 — still runs in 1.39 according to the test run, but is
  an undocumented legacy burden (see plan, phase 6).
