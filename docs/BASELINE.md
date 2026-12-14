# Baseline: TITANIUS 1.7.0.0 in MediaPortal 1.39

Measured on 11.12.2026 in the isolated x64 test client
(`…\Testmedien\MediaPortal\runtime-test`, separate `MediaPortalDirs.xml`).
None of this touches the real installation; the test configuration was
afterwards reset to the previous skin.

## Setup

1. `tree/skin/TITANIUS` → `runtime-test\Data\Skin\TITANIUS`
2. `Data\Config\MediaPortal.xml`: `skin/name = TITANIUS`, `startbasichome = yes`,
   `lastactivemodule = 35` (BasicHome). Backup: `MediaPortal.xml.bak-titanius`.
3. `Data\Cache\TITANIUS` deleted, client started with `/windowed`, waited 90 s.
4. Window title checked, log evaluated, client closed via `CloseMainWindow()`.

## Result

The skin **loads and starts**: window title „MediaPortal - Basic home“,
log line `Main: Skin is TITANIUS using theme Skin default`, 525 XML without
parse errors, TexturePacker builds the cache.

This proves: 1.39 does not block the skin completely — the damage is
localized, but clearly measurable.

### Missing mandatory controls (`GUIWindow:OnWindowLoaded`)

| Window | missing control IDs | hits in log |
|---|---|---|
| `videoOverlay.xml` | 0, 1, 2, 3, 4, 5, 6, 7, 8 | 18 |
| `musicOverlay.xml` | 0–12 | 26 |
| `MyMusicPlayingNow.xml` | 30, 31, 112, 998, 999 | 10 |
| `stdKeyboard.xml` | 2 | 2 |

**Classification (reference measurement):** The same run with the bundled **Titan
1.39** produces 54 of these warnings (videoOverlay 18, musicOverlay 26,
MyMusicPlayingNow 8, stdKeyboard 2) and **zero** type errors
(`docs/logs/reference-titan-1.39.log`). The missing IDs are therefore
engine expectations that the reference skin does not fulfill either — not a
Titanius defect. Only DefaultWideHD implements them completely.

MediaPortal expects these IDs (window properties `_videoRectangle`,
`_videoWindow`, `_labelPlayTime`, …). If they are missing, OSD/overlay areas
remain empty or without progress/time — the skin "runs", but is not complete.

### Further log findings

- `GUIWindow:OnWindowLoaded … MyMusicPlayingNow.xml control id:1 ex: GUIImage
  kann nicht in GUILabelControl konvertiert werden` (2×) — the skin supplies an
  image at ID 1, the window expects a label there. Cause: duplicate ID 1 in
  `myMusicPlayingNow.hiddenmenu.xml` (tab image + menu label). **Fixed**
  (image to 9001, pause icon to 1901); follow-up run: 0 type errors.
- `GUIWindowManager: Could not find window 87950` (2×) — plugin window without
  a skin file (LatestMediaHandler context).
- `GUIFontManager: Font with the name '-' does not exist` (4×) — skin uses `-`
  as font name.
- `SkinTranslationsPlugin: Starting plugin … Translating skin` — the
  2011 DLL still runs in 1.39.
- TexturePacker warnings "too large to be cached" are normal with 1080p
  textures and not an error.

### Limits of this measurement

The test covered startup up to BasicHome. TV, radio, music, videos, pictures,
settings and dialogs were **not** opened; their state is only
assessed statically (see `PLAN-1.39.md`, test matrix). The run is the
reference against which the port is checked: after the port, no
`missing control id` line and no `Could not find window` for core windows
may appear any more.

## Follow-up run after phases 1–4 (11.12.2026)

Same client, same start condition (BasicHome), skin with all previous
changes:

- 0 type errors (`ex:`), 0 missing imports, 0 unknown fonts.
- Only one font warning left: `waitcursor` — the name does not come from the
  skin, but from the engine (mouse cursor window).
- The remaining `missing control id` lines match the Titan reference run
  (54) plus two additional MyMusic IDs; no new windows affected.
- Log: `docs/logs/after-phase4-2026-12-11.log`.

## x86 cross-check (same day)

The same skin in the 32-bit client `runtime-test-x86` (separate `data`
structure, `SkinTranslations.dll` present and active in `plugins/process`):

- Startup successful: `Main: Skin is TITANIUS using theme Skin default`,
  window title „MediaPortal - Startbildschirm“.
- **The same** missing mandatory IDs as x64: 18× `videoOverlay`,
  26× `musicOverlay`, 10× `MyMusicPlayingNow`, 2× `stdKeyboard`.
- In addition the same type error in `MyMusicPlayingNow.xml` (ID 1, image instead
  of a label) — that is, independent of architecture.
- `SkinTranslationsPlugin` is loaded, no `BadImageFormatException`.

Log: `docs/logs/baseline-2026-12-11-x86.log`. This proves the skin start on
**x86 and x64**; the remaining errors are skin content, not
bitness.
