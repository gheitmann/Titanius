# TITANIUS for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/skins/widescreen/titanius
- Original author(s): powermarcel10
- Licence: No licence file was found in the original package; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Unofficial compatibility port of the community skin **TITANIUS** to MediaPortal
1.39 (x86 and x64). Not an author update: the skin is by **powermarcel10**, last
version 1.7.0.0 from 18 July 2015. This repository continues it as its own branch
and names the source for every change.

## Status

- Upstream source imported in full (`tree/`, tag `v1.7.0.0-upstream`).
- **Phase 1 done:** topbar 3004 to 3005, DialogPreview 2012 to 4587, four Trakt
  IDs corrected; `DialogUserRating`, `PictureExifInfo`, `myNotifier`
  (+facade/hiddenmenu/include), `settings_Extras` and the
  `common.default.background` includes added. Static result: 0 ID mismatches,
  7 remaining Titan files are plugins/legacy and documented.
- **Phase 2 partly done:** duplicate control ID 1 in
  `myMusicPlayingNow.hiddenmenu.xml` and the pause icon ID fixed - 0 type errors
  in the client. The missing overlay IDs are also open in the reference skin
  Titan and remain optional polish.
- **Phase 3 partly done:** the radio hidden menu is structurally identical to
  Titan 1.39 (no port needed); OSD speed indicators 2x-32x added to video and TV
  OSD; recording thumbnails with `keepaspectratio`/`centered`/`zoom`; 12 empty
  font entries replaced. Open: SkinSettings expressions (MP1-5257).
- **Phase 4 partly done:** 21 font names defined, `titan.version.xml` added,
  broken `common.overlays.xml` imports removed, 42 missing textures remapped to
  existing Titanius assets. Open: only 40 plugin-provided assets in the baseline,
  no gaps of our own.
- **Phase 5 done:** all five themes load (`using theme ...`), 0 type errors.
- **Phase 6 done:** current MPEI `TITANIUS-1.8.0.2-MP139.mpe1` built
  (2,592 files, 141,869,328 bytes, SHA-256
  `19becdbf97050eaafc2a50dab4974819ec6e7e259b2779bc8588ba84b5c2bb0c`),
  GUID and skin version unchanged, AnyCPU, MediaPortal 1.39 dependency set,
  `SkinSettings.xml` with `NeverOverwrite`. 1.8.0.1 disables forced uninstall
  on update; 1.8.0.2 restores the installer wizard sections. Pipeline and
  checks in `docs/PACKAGING.md`.
- **Phase 7 partly done:** windows BasicHome, MyPictures, Settings, MyVideos,
  MyMusic, PlayingNow and, with TvPlugin active, TV Home, MyRadio and TV Guide
  opened, 0 type errors each; real TV playback needs a client with a running TV
  service. Installer lifecycle verified for 1.8.0.2 (`docs/TESTMATRIX.md`).
- Static findings and runtime baseline: `docs/`, `report/`.
- Port plan: `docs/PLAN-1.39.md`.

## Source

| | |
|---|---|
| Package | `TITANIUS.mpe1` 1.7.0.0 (18 July 2015) |
| Size | 139,068,420 bytes |
| SHA-256 | `adfd6a1866d0dbd2ea0ca5daecc2de044e66c53e46307759380400e113dee8fc` |
| Extension GUID | `57c02e19-815d-4dd1-93f2-fc90d61b5eaf` |
| Location | Forum/extensions repository; the MPE1 itself is not committed because of the GitHub file size limit (100 MB) |
| Origin | `https://www.team-mediaportal.com/de/erweiterungen/skins/widescreen/titanius` |

Contents: 2,504 files - 525 XML, 1,870 PNG, 5 themes, 8 language files,
3 TTF, `SkinTranslations.dll`.

## x86 / x64 compatibility

The skin itself is architecture neutral: only XML, PNG/JPG, WAV, TTF and DB.
The only binary is `base/plugins/process/SkinTranslations.dll`:

- PE32, machine `0x014c`, **CorFlags `ILONLY = 1`, `32BITREQUIRED = 0`**
  -> effectively **AnyCPU**, loads in the 32-bit and the 64-bit client.
- Proven in the x64 test client: `SkinTranslationsPlugin: Starting plugin` ...
  `Translating skin`.
- x86 cross-check done: the same skin starts in the 32-bit client, the
  `SkinTranslations.dll` loads without `BadImageFormatException`
  (`docs/logs/baseline-2026-12-11-x86.log`).

The MPEI package stays **one** package for both architectures (MPE resolves
`%Base%`, `%Skin%`, `%Fonts%` per installation). No MediaPortal assemblies and
no architecture-specific files are shipped. Check tool:
`python tools/check_binary_arch.py`.

## Structure

```
tree/skin/TITANIUS/     skin source (525 XML, media, sounds, translations, 5 themes)
tree/fonts/             Avalon-type TTFs
tree/data/thumbs/       fanart, LogoManager, CDArt, OnlineVideos language flags
tree/base/plugins/      SkinTranslations.dll (AnyCPU, 2011)
community/              forum posts: mods, themes, ru.xml, button graphics
docs/                   SOURCES, BASELINE, PLAN-1.39, baseline log
packaging/              MediaPortalExtension.xml of 1.7.0.0
report/                 skin-report.json (static findings)
tools/                  skin_report.py, check_binary_arch.py, mp139-window-ids.json
```

## Checking

```powershell
python tools\skin_report.py          # textures, fonts, imports, window IDs
python tools\check_binary_arch.py    # binaries for x86/x64 suitability
```

The report writes `report/skin-report.json`. The reference skin path can be
overridden with `MP_SKIN_DIR` (default:
`C:\ProgramData\Team MediaPortal\MediaPortal\skin`).

## Rights

TITANIUS, all graphics and texts: **powermarcel10**. This repository is private,
serves the technical continuation and does not publish third-party binary
packages. Redistribution outside this repository requires the author's consent.
