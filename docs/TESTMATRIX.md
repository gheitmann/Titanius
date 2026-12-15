# Test matrix TITANIUS 1.8 in MediaPortal 1.39

Run on 11.12.2026 in the isolated x64 client
(`…\Testmedien\MediaPortal\runtime-test`) with `tools/run_window.py`: the client
starts directly in the target window ID, after 75 s the log and skin name are
checked, then the configuration is restored.

## Windows

| ID | Window | Result | Type errors |
|---|---|---|---|
| 35 | BasicHome | opened (title „MediaPortal - Basic home“) | 0 |
| 2 | MyPictures | opened | 0 |
| 4 | Settings | opened | 0 |
| 6 | MyVideos | opened | 0 |
| 501 | MyMusic (Songs) | opened | 0 |
| 510 | MyMusicPlayingNow | opened | 0 |
| 1 | TV Home | opened (TvPlugin activated) | 0 |
| 30 | MyRadio | opened (TvPlugin activated) | 0 |
| 600 | TV Guide | opened (TvPlugin activated) | 0 |

TV, Radio and TV Guide were tested in the second run with `TvPlugin` active:
the windows load and render the skin, even without a connected TV service. One
genuine type error surfaced in the process: in `tvOSD.xml` the ID 32 appeared
twice (textbox „On tv NOW and NEXT“ and button „Channel Button Down“); the
textbox was renumbered to 9032. Afterwards all three windows showed 0 type
errors.

Only a client with a **running** TV service remains open for real TV playback
(channel switching, recording, timeshift).

## Themes

The theme is set via `SkinSettings.xml` (`section theme → name`), then the
client restarts. All five themes load and render, each without type errors:

| Theme | Log line | Type errors |
|---|---|---|
| As blue as blue can be | `using theme As blue as blue can be` | 0 |
| Blue for boys pink for girls | `using theme Blue for boys pink for girls` | 0 |
| Box Fire! | `using theme Box Fire!` | 0 |
| Grey with holes | `using theme Grey with holes` | 0 |
| The aliens are coming! | `using theme The aliens are coming!` | 0 |

## Package

- 2.592 files, `UniqueFileList` = group list, ZIP = 2.593 entries.
- GUID and skin version unchanged, `PlatformCompatibility = AnyCPU`.
- The lifecycle is proven headless via `ZipProviderClass.Load(.mpe1)` +
  `PackageClass.Install()/UnInstall()` (isolated client `_lc/mp`,
  `tools/MpeLifecycle3.cs`): 1.7 → 2.459 files, update to 1.8 → 2.548 files
  (all 2.548 skin targets), `DialogUserRating.xml` present, `SkinSettings.xml`
  preserved with user marker, 3 Avalon TTFs and
  `plugins/process/SkinTranslations.dll` copied, uninstall removes the
  1.8 files again (back to 2.459).
- Important: `PackageClass.Install()` copies **nothing** when the package was
  loaded via `PackageClass.Load(xml)` — `ZipProvider` then remains without a
  source and `CopyFile` swallows the exception. Only the path via
  `ZipProvider.Load(.mpe1)` works.
- The GUI wizard (`MpeInstaller.exe`) aborts after the version query as long
  as a registry entry for the GUID exists; the entry is recreated on every
  attempt (`Installer (x64)\V2\<guid>` + `InstalledExtensions.xml`). Both
  stores were cleaned up (backups `.bak-titanius*`).

## Limits

- Dialogs (Rating, Preview, UserRating) were not opened interactively; they are
  checked statically (IDs, controls, XML) and loaded in the client without
  errors.
- SkinSettings expressions (MP1-5257) are not checked automatically.
- No screenshot comparison; evidence is log lines and file counts.

### Real installation (elevated probe, 11.12.2026)

`tools/MpeReal.cs` ran with `Start-Process -Verb RunAs` against the real
installation (`ProgramData\...\MediaPortal`, `Program Files\...\MediaPortal`,
`C:\Windows\Fonts`):

```
isElevated=True
install: files=2548 ratingDialog=True fonts=3 plugin=True registered=2629
uninstall: files=0 fonts=0 plugin=True
```

- 2.548 skin files, `DialogUserRating.xml`, 3 Avalon TTFs and
  `SkinTranslations.dll` were written; `registered=2629` shows the uninstall
  list.
- After `UnInstall()` the skin folder is completely removed (0 files), no fonts
  left; the existing `plugins\process\SkinTranslations.dll` (dated 13.10.) was
  backed up and restored, not deleted.
- No leftovers in `thumbs`/`cache`, GUID no longer in `InstalledExtensions.xml`.

### GUI installation via the wizard (11.12.2026, 1.8.0.2)

The wizard only ran after the missing `<Sections>` (Welcome Screen, Install
Section, Setup Complete) from 1.7 were back in the package — without sections
it had no page and closed immediately.

```
skin\TITANIUS            2548 Dateien
DialogUserRating.xml     vorhanden
SkinSettings.xml         vorhanden
themes                   vorhanden
Avalon-Fonts             3
SkinTranslations.dll     geschrieben (Zeitstempel 11.12.)
InstalledExtensions       TITANIUS 1.8 (MP 1.39) 1.8.0.2
```

Additionally: `Force to uninstall on update = no` (otherwise the wizard tries
to uninstall the previous version and aborts on an empty uninstall list) and
`DoUpdateInStartUp = false` in `InstallerSettings.xml` (the auto-update check
queries the catalog via http and fails with 308).

### Runtime matrix against the installed build (11.12.2026)

Client: `runtime-test` (x64, MediaPortal 1.39), skin synced from the real
installation (2.548 files).

| Window | Skin loaded | Type errors | missing control ids |
|---|---|---|---|
| 1 Home | TITANIUS | 0 | 0 |
| 2 Pictures | TITANIUS | 0 | 60 |
| 4 Settings | TITANIUS | 0 | 56 |
| 6 Videos | TITANIUS | 0 | 56 |
| 501 Music Songs | TITANIUS | 0 | 68 |
| 510 Now Playing | TITANIUS | 0 | 60 |
| 4587 DialogPreview (new ID) | TITANIUS | 0 | 60 |
| 30 Radio | not_found | 0 | 62 |
| 600 TV Guide | not_found | 0 | 62 |
| 3 / 5 | not_found | 0 | – |

- 30 and 600 are **not** skin errors: the same client reports the same
  `not_found` lines with the bundled Titan (live TV/Radio not reachable in the
  test client).
- 3 and 5 exist in neither of the two skins.
- The 56–68 `missing control id` warnings are engine expectations for
  overlays (video/music/keyboard); Titan produces 54–60 in the same run.

### Themes

`tools/run_themes.py` writes the theme into `SkinSettings.xml` (section
`theme`, read via `SKSettings`, **not** `MediaPortal.xml`):

| Theme | loaded | Type errors |
|---|---|---|
| As blue as blue can be | yes | 0 |
| Blue for boys pink for girls | yes | 0 |
| Box Fire! | yes | 0 |
| Grey with holes | yes | 0 |
| The aliens are coming! | yes | 0 |

### Window ID coverage

Titanius defines **263** window IDs, Titan 167. Present only in Titan are
6 plugin windows (Shoutcast 2345, myweather 2600, tvgemist 6799,
PowerControl 7983, MP1StudioSettings 8917, Pandora 82341) — plugins are not
part of the skin.

### Uninstallation (11.12.2026)

The wizard uninstall via MPE requires admin rights; without elevation the
cleanup was done manually:

| Element | Result |
|---|---|
| `skin\TITANIUS` | removed (2.548 files) |
| `Installer (x64)\V2\57c02e19-…` | removed (UninstallInfo 834 KB, BackUp tree) |
| `InstalledExtensions.xml` / `KnownExtensions.xml` | GUID entries removed (backups `.bak-titanius7-*`) |
| `plugins\process\SkinTranslations.dll` | unchanged: SHA-256 identical to the backup before installation (`ea1123a8…`) |
| Avalon fonts | removed: `AvalonType.ttf`, `AvalonTypeBold_0.ttf`, `AvalonTypeLight_0.ttf` (elevated, no registry entries left) |

MPE's own uninstall path (`UnInstallInfoCollection.Load()`) was prepared
(`tools/MpeUninstall.cs`), but failed at the elevation prompt.
