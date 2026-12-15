# Building the MPEI (TITANIUS 1.8 for MP 1.39)

Three steps, all tools live in the repo:

```powershell
# 1. Generate the package description from the skin tree
python tools\build_template.py

# 2. Regenerate the UniqueFileList with MpeCore (x86!)
#    compile once:
csc /platform:x86 /r:<MP>\MpeCore.dll /out:tools\MpeIndex.exe tools\MpeIndex.cs
tools\MpeIndex.exe packaging\template.xml packaging\indexed.xml

# 3. Zip the package and verify
python tools\package.py
```

Result: `dist/TITANIUS-1.8.0.0-MP139.mpe1` plus `.sha256`.

## Why step 2 is mandatory

The MPEI contains two file lists: the groups (`Groups`) and the serialized
`UniqueFileList`. Without regeneration by MpeCore, the package does contain
all files, but the native installer only processes the old list. `package.py`
aborts if both lists are not the same length.

## Checks (build gate)

| Check | expected |
|---|---|
| Entries in `Groups` | 2.584 |
| Entries in `UniqueFileList` | 2.584 |
| ZIP entries | 2.585 (files + `MediaPortalExtension.xml`) |
| Name / GUID | `TITANIUS 1.8 (MP 1.39)` / `57c02e19-815d-4dd1-93f2-fc90d61b5eaf` |
| Version | 1.8.0.0 |
| Dependencies | MediaPortal/Installer `1.4.0.0–1.999.999.999` (WarnOnly), Skin `1.4.0.0` exact |
| Architecture | `PlatformCompatibility = AnyCPU`, no MP assemblies |

## Installation test

`tools/MpeInstall.cs` loads a package and calls `PackageClass.Install(<folder>)`.
Attempt on 11.12.2026 in a throwaway copy of `runtime-test-x86`:

- Loading from the unpacked package works, `Install` reports success.
- **However, no files are written.** Even with redirected paths
  (`MpeInstaller.PathProviders["MediaPortalPaths"].Paths` pointed at a
  throwaway copy), a set `GeneralInfo.Location` (XML folder or `.mpe1`)
  and explicitly checked groups (`GroupItem.Checked = true`), the target tree
  stays empty. `PackageClass.Install` is therefore **not** a headless
  installation test; the method only behaves as expected in interaction with
  the MPE installer wizard.
- An earlier comparison "2.545 byte-identical" compared only the already
  synchronized skin copy with itself and was **not** installation evidence.
- The lifecycle is proven headless (`tools/MpeLifecycle3.cs`): the package
  **must** be opened via `ZipProviderClass.Load(.mpe1)`; only then does
  `PackageClass.ZipProvider` have a source and `CopyFile` copies. With
  `PackageClass.Load(xml)`, `Install()` runs without errors but copies
  nothing (exception is swallowed in `CopyFile`).
- `MpeInstaller.exe` requires administrator rights; a medium-integrity process
  cannot send clicks (UIPI). The GUI wizard creates an entry in
  `Installer (x64)\V2` before copying and then aborts as long as this entry
  exists — clean both stores before a new attempt.

Therefore, for the package: structure, lists, version, GUID, dependencies and
the complete install/update/uninstall run are proven (headless, isolated
client). Only the GUI wizard run is still missing.

## Known limits

- The MPEI is 141 MB; GitHub rejects files over 100 MB, therefore `dist/` is
  not checked in. Distribution happens via release assets or directly.
- `SkinTranslations.dll` dates from 2011, is AnyCPU and runs on x86 and x64;
  it remains in the package as an optional add-on.
