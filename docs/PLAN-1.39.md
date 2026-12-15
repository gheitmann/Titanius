# Plan: Bringing TITANIUS fully onto MediaPortal 1.39

As of 11.12.2026. Basis: source inventory (`SOURCES.md`), static findings
(`report/skin-report.json`) and runtime baseline (`BASELINE.md`).

## 1. Goal and Definition of Done

**Goal:** enable TITANIUS 1.7.0.0 so that it works fully on MediaPortal 1.39
(x86 and x64) — without losing the existing design, themes and plugin support.

"Fully" means every item is proven:

- [ ] No `missing control id` in the log for core windows (home, TV, radio,
      music, videos, pictures, settings, dialogs, OSD/overlays).
- [ ] No `Could not find window` for a core window; missing plugin windows are
      explained by name as "plugin not installed".
- [ ] Every window ID matches the 1.39 reference; no collisions (especially
      topbar vs. volume overlay, DialogPreview vs. DialogMenu).
- [ ] Textures, fonts and imports fully resolvable (or deliberately kept in a
      baseline with a justification).
- [ ] Radio (1.39 rewrite), TV, music, videos, pictures, settings and dialogs
      opened in the test client and evidenced by screenshot.
- [ ] MPEI installs, updates and uninstalls on a clean 1.39 installation; GUID
      unchanged; package index complete.
- [ ] **x86 and x64:** the same package starts and renders in both clients;
      all binaries are AnyCPU (`tools/check_binary_arch.py` green).
- [ ] No regression in themes, BasicHome editor behaviour and the documented
      plugin windows.

## 2. Guiding rules (from the backdrop session)

1. **The parent skin is the truth.** Titanius is a Titan derivative.
   Titan 1.39 (repo tag `Release_1.39.0`) supplies the 1.39 version of every
   shared window. Do not guess — diff.
2. **DefaultWideHD is the second reference.** Where Titan lacks something
   (new dialogs, property patterns), DefaultWideHD 1.39 applies.
3. **Static before runtime.** Reference/ID/XML checks run in seconds; one
   client start costs 60–90 s. Green statically first, then a run.
4. **One run, many statements.** Put all window checks of a change set into a
   single client run (starting window via `lastactivemodule`).
5. **Only proven successes.** A `clicked` in the script is no proof; proof is
   the log line, the screenshot or the readback.
6. **Build the package index as well.** After changes to the file set
   regenerate `UniqueFileList`, otherwise the native installer will not install
   new files.
7. **GUID and skin version stay.** Do not touch `57c02e19-…-fc90d61b5eaf` and
   `references.xml` version 1.4.0.0 (both 1.39 reference skins carry 1.4.0.0).

## 3. Phases

### Phase 0 — Project and evidence base (0.5 day)

- Create the new repo `Titanius-1.39` (separate from backdrop and from
  `C:\OpenCode\MediaPortal`).
- Pristine import as tag `v1.7.0.0`: `tree/`, `_incoming/TITANIUS-1.7.0.0.mpe1`,
  `community/`, `docs/`.
- `tools/skin_report.py` (already present) as a CI check; version the
  `report/skin-report.json` output.
- Adapt the test client script to Titanius (`sync-skin.ps1` will copy
  `tree/skin/TITANIUS` instead of backdrop).

**Gate:** baseline report and baseline log are checked in; a second run
yields the same numbers.

### Phase 1 — Window IDs and missing core windows (1–2 days)

1. **ID fixes** (from the static findings):
   - `topbar.xml`, `topbarhome.xml`: 3004 → **3005** (3004 is `VolumeOverlay`).
   - `DialogPreview.xml`: 2012 → **4587** (2012 is `DialogMenu`).
   - Trakt files to 1.39 IDs: 87277 (Related.Movies), 87278 (Related.Shows),
     87279 (Settings.Account), 87260 (Shouts); check `Trakt.Popular.xml`.
2. **Take over the missing core windows from Titan 1.39 and localize them to
   German:**
   - `DialogUserRating.xml` (2022)
   - `myNotifier.xml` (3013) + `myNotifier.facade.xml` + `myNotifier.hiddenmenu.xml`
     + `MyHome.Main.MyNotifier.xml`
   - `PictureExifInfo.xml` (5000)
   - `myweather.xml` (2600) — decide: old weather screen or deliberately
     omitted (1.39 uses WorldWeather/WorldWeatherLite)
   - `settings_Extras.xml` (97654), `tvgemist_main.xml`/`tvgemist_facade.xml` (6799)
   - `DialogNotify.generic.xml`, `DialogNotify.slideshow.xml`
   - `common.default.background.xml`, `common.default.background.overlay.xml`
   - `BasicHome.Blank.xml` and the `BasicHome.Main.*` building blocks, as far as
     Titanius does not replace them with its own includes.
   In each case: adapt layout/colours to Titanius (Titan fonts, Titanius
   overlay), do not copy unchanged. Carry over missing media from Titan.
3. **Clean up duplicates:** 27 duplicate IDs, most of which are intentional
   version variants (`settingsScreen` vs. `settings_GUI_*`). The real
   collisions (2012, 3004) have to be separated. Document the result.

**Gate:** `skin_report.py` reports 0 ID mismatches against 1.39; every missing
Titan 1.39 file is either present or excluded with a reason (currently 7:
`basichome.blank`, `mp1studiosettings`, `myweather`, `pandora`,
`powercontrol`, `shoutcast`, `tvgemist` — plugins or legacy).

### Phase 2 — OSD, overlays and dialog controls (0.5–1 day)

**Correction after the reference measurement:** the missing control IDs in
`videoOverlay`, `musicOverlay`, `MyMusicPlayingNow` and `stdKeyboard` are not a
Titanius gap — the bundled Titan 1.39 produces the same warnings. Mandatory is
therefore only what Titanius does worse than Titan:

- **Done:** duplicate ID 1 in `myMusicPlayingNow.hiddenmenu.xml`
  (tab image + menu label) → image to 9001; pause icon in
  `MyMusicPlayingNow.xml` from ID 1 to 1901. Log afterwards: 0 type errors.
- **Optional (polish, from DefaultWideHD):** add the overlay controls the
  engine expects (video 0–8, music 0–12, MyMusic 30/31/112/998/999,
  stdKeyboard 2) so the mini OSDs are complete. Only do this if the visual
  result does not suffer; DefaultWideHD is the template.
- **Mandatory (take over from Titan 1.39):** speed indicators
  2x/4x/8x/16x/32x, `osd_pause_bg2.png`, `keepaspectratio`/`centered` in
  recording lists, subtitle/teletext visibility while seeking.

**Gate:** 0 type errors; OSD speed indicators visible in the client; no new
warnings compared with the Titan reference run.

### Phase 3 — 1.39 behaviour (1 day)

**Status (11.12.2026):**
- **Radio (MP1-5253): checked, no port needed.** In Titanius and Titan 1.39,
  `myradio.hiddenmenu.xml` has the same 20 controls (IDs, types, labels,
  textures). The 1.39 commit was formatting; the structure is identical.
- **OSD speed indicators: done.** 10 controls (2x/4x/8x/16x/32x forward and
  back) added from Titan 1.39 in `videoOSD.xml` and `TVOSD.xml`, IDs
  9101–9110, textures `video+Nx.png`/`video-Nx.png` already present.
- **Recording list: done.** `#TV.RecordedTV.thumb` in `mytvrecordedtv.xml`
  with `keepaspectratio`, `centered`, `zoom` as in Titan 1.39.
- **Font remnants: done.** 12× `<font>-</font>` in OSD files replaced by
  `font12`; the only remaining warning is the engine-internal
  `waitcursor` message.
- **Open:** check SkinSettings expressions against MP1-5257 (change settings,
  reload the skin, read values) and the property inspector run
  (`/SkinProperties`).

- **Skin settings expressions (MP1-5257):** Titanius uses SkinSettings
  heavily (own settings screen with live preview, Trakt.SkinSettings). Check
  whether expressions rely on "stale properties"; test: change settings,
  reload the skin, check the values.
- **MP1-5255 (property inspector):** no skin file needed, but start it once in
  the test client (`/SkinProperties`) and make sure the skin does not break.
- **BasicHome building blocks:** Titanius has its own includes; adopt the
  1.39 Titan structure (`BasicHome.Main.*`, `common.window.home.xml`) only
  where Titanius does not lose its own features in the process.

**Gate:** radio window and settings opened in the client, log without errors,
screenshots saved.

### Phase 4 — References: textures, fonts, imports (1–2 days)

- **115 unresolved textures:** 29 are present in DefaultWideHD,
  4 in Titan, 85 nowhere.
  - Take over the existing ones from DWHD/Titan (licence: same MP distribution).
  - Assign the rest to the plugin packages (MyFilms, Clickfinder, Emulators2,
    FritzManager, ARGUS, TVSeries) — these graphics belong in the respective
    plugin package, not in the skin. Baseline them in the skin as
    "plugin-provided".
  - Create genuine skin graphics yourself (e.g. `black.bmp`, `Basic_focus.png`)
    or remap them to Titanius equivalents.
- **21 unknown font names:** `font13`, `font16`, `font18`, `font24`,
  `Segoe Light40`, `mediastream16`, `fontB22`, `dingbats`, `menu` etc.
  Either define them in `fonts.xml` (Avalon family) or map them to existing
  Titanius fonts. Remove `-` as a font name.
- **2 missing imports:** `common.overlays.xml` (MailTip, mvCentral.Playlist)
  and `titan.version.xml` (4 settings files) — take over the files or repair
  the imports.

**Gate:** `skin_report.py` runs without unexpected references; every exception
is listed with a reason in `report/reference-baseline.json`.

**Status (11.12.2026):** 21 font names defined in `fonts.xml` (Avalon family,
Segoe UI Light for the three legacy names), `titan.version.xml` added,
`common.overlays.xml` imports removed from MailTip/mvCentral; 30 textures taken
over from Titan/DefaultWideHD and another 34 remapped to existing Titanius
assets (list: `report/art-mapping.json`). 48 references remain in the
baseline: 40 plugin-provided and **8 genuine graphics gaps**
(`folder_focus`, `amazonlogo`, `coverart_logo`, `VisualizationTrackInfo`,
`logo_gap`, `logo_gapless`, `logo_crossfade`, `Animations\Background_stage`,
`BasicHomeBG\music_default.jpg`).

**Phase 4b — remaining graphics (open, small):** 8 gaps without an equivalent:
`folder_focus` (references.xml style), `amazonlogo` and `coverart_logo`
(cover-art grabber), `VisualizationTrackInfo`, `logo_gap`, `logo_gapless`,
`logo_crossfade` (visualization) as well as `Animations\Background_stage`
(MusicMenu). `BasicHomeBG\music_default.jpg` belongs to MyRadioLastFM and runs
as plugin-provided. Either redraw them or remove the affected references; every
completion removes the baseline entry.

### Phase 5 — Themes, community files, translations (0.5–1 day)

- Check 5 themes (`As blue as blue can be`, `Blue for boys pink for girls`,
  `Box Fire!`, `Grey with holes`, `The aliens are coming!`) against the new
  windows: theme files override by file name; missing new windows fall back to
  the base skin (fine), but must not point to missing textures.
- Evaluate community mods from `community/` and document them as optional
  patches: `ixdvc-mods.zip`, Trakt BasicHome, MyMusic album info,
  `ru.xml`, button graphics.
- Translations: extend 8 language files in the skin with the new labels
  (at least EN/DE; check `#(L(...))` IDs).

**Gate:** every theme starts in the test client; screenshots per theme.

### Phase 6 — Packaging (0.5 day)

**Status (11.12.2026): done, package built.**
- Pipeline: `tools/build_template.py` → `tools/MpeIndex` (MpeCore regenerates
  `UniqueFileList`) → `tools/package.py`; documented in
  `docs/PACKAGING.md`.
- Result: `TITANIUS-1.8.0.0-MP139.mpe1`, 141,868,295 bytes,
  SHA-256 `10ef8799…98848`, 2,592 files + description = 2,593 ZIP entries.
- GUID `57c02e19-815d-4dd1-93f2-fc90d61b5eaf` unchanged, version 1.8.0.0,
  `PlatformCompatibility = AnyCPU`, dependencies 1.4.0.0–1.999.999.999
  (WarnOnly) plus skin 1.4.0.0.
- `SkinSettings.xml` ships with `NeverOverwrite` so that user settings survive
  an update.
- Installer execution not yet proven: `PackageClass.Install` writes no files
  outside the MPE environment; the real lifecycle belongs to
  phase 7 (see `docs/PACKAGING.md`, `docs/TESTMATRIX.md`).

- Build the new MPEI with MPE Maker/MpeCore: same extension GUID,
  version **1.8.0.0** (new windows, new behaviour), min version 1.39.0.0.
- Files: skin, themes, fonts, `translations`; **no** MP assemblies.
- `SkinTranslations.dll` (2011): either keep it as a separate dependency
  (provably works) or rebuild it for 1.39 and ship it — document the decision.
  Do not put it into the package untested.
- Regenerate `UniqueFileList`/index with MpeCore and check it against the file
  count (backdrop lesson: 2,574 files in the package ≠ 2,444 in the index).
- **Architecture:** one package for x86 and x64. No MP assemblies, no
  architecture-specific files; every shipped binary must be AnyCPU
  (`python tools/check_binary_arch.py`). `SkinTranslations.dll` is
  verified AnyCPU (ILONLY, `32BITREQUIRED` = 0) and runs in the x64 client; the
  x86 counter-check belongs to phase 7.
- Take over the online metadata (icon, screenshots, description) from the
  1.7.0.0 version.

**Gate:** `installable == indexed == actual file count`; installation, update
and uninstallation on a clean 1.39 instance.

### Phase 7 — Test matrix and release (2–3 days)

**Status (11.12.2026): partly done, see `docs/TESTMATRIX.md`.**
- Windows started directly: BasicHome, MyPictures, Settings, MyVideos,
  MyMusic, MyMusicPlayingNow and, with TvPlugin active, TV Home, MyRadio and
  TV Guide — all opened, 0 type errors (the `tvOSD.xml` ID-32 duplicate was
  fixed in the process).
- Themes: 5/5 load, `using theme …`, 0 type errors.
- MPEI lifecycle (install/update/uninstall via `MpeInstaller`) open.

Every row is opened in the isolated client, the log checked, a screenshot
saved:

| Area | Windows |
|---|---|
| Home | BasicHome (page 1/2), ClassicHome, exit menu |
| TV | TV Home, TV Guide (7/11 rows), Recorded TV, TV OSD, mini EPG |
| Radio | MyRadio, Radio Guide, Recorded Radio, Radio OSD |
| Music | MyMusic, PlayingNow (+ AlbumInfo), playlist, visualization |
| Video | MyVideos, Video OSD (all speed states), fullscreen |
| Pictures | MyPictures, slideshow, EXIF info |
| Dialogs | DialogMenu, DialogPreview, DialogUserRating, DialogNotify, DialogFile, DialogSelect, Keyboard |
| Settings | Settings home, GUI, skin settings with preview |
| Plugins | MovingPictures, TVSeries, OnlineVideos, Trakt, WorldWeather(Lite) — as far as installed |

Afterwards: real installation on **x64 and x86** (both clients:
`runtime-test` and `runtime-test-x86`), MPEI lifecycle on both, forum/release
note.

**Gate:** DoD from section 1 fully checked off.

## 4. Effort and order

| Phase | Effort | Benefit |
|---|---|---|
| 0 Project/baseline | 0.5 d | reproducibility |
| 1 IDs + core windows | 1–2 d | prevents the most visible failures |
| 2 OSD/overlays | 1 d | video/music OSD complete again |
| 3 1.39 behaviour | 1 d | radio, settings, OSD speed |
| 4 References | 1–2 d | no silent graphics/font failures |
| 5 Themes/community | 0.5–1 d | no regression |
| 6 Package | 0.5 d | installable |
| 7 Test/release | 2–3 d | proven completion |

Total: **8–10 working days**. Phases 1+2 already deliver a visibly working
1.39 skin; phases 3–5 make it "complete".

## 5. Risks and open decisions

1. **Rights/succession — decided:** the project lives as a **private**
   repository `gheitmann/Titanius`; no public release as an author update.
   Attribution is in `README.md`/`NOTICE.md`. Any later distribution outside
   the repo is cleared with the author beforehand.
2. **Dead plugins — decided:** MyWebradio (5670–5673), Shoutcast (2345),
   lastFM, Skype4MP **stay in the package**. They are not deleted but
   documented (which windows stay empty without the plugin) and updated later
   if needed. No feature reduction.
3. **System fonts:** the three Avalon TTFs are installed system-wide
   (behaviour from 2015). Alternative: check skin-local fonts; otherwise a
   Windows font entry remains as legacy baggage.
4. **Themes:** 5 themes must be tested with the new windows; if a theme breaks,
   it is fixed up or removed from the package.
5. **Scope of "fully":** plugin windows count only as far as the plugin is
   installed. Plugins that cannot be installed are documented, not rebuilt.

## 6. Immediate next steps

1. Start phase 1: ID fixes (topbar, DialogPreview, Trakt) + the four missing
   core windows from Titan 1.39.
2. Then one client run on **x64 and x86** that opens exactly these windows —
   evidence against the baseline from `BASELINE.md`.
3. Document dead plugins only, do not remove them (decision above).
