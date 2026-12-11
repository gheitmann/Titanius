# MPEI bauen (TITANIUS 1.8 für MP 1.39)

Drei Schritte, alle Werkzeuge liegen im Repo:

```powershell
# 1. Paketbeschreibung aus dem Skin-Baum erzeugen
python tools\build_template.py

# 2. UniqueFileList mit MpeCore regenerieren (x86!)
#    einmalig kompilieren:
csc /platform:x86 /r:<MP>\MpeCore.dll /out:tools\MpeIndex.exe tools\MpeIndex.cs
tools\MpeIndex.exe packaging\template.xml packaging\indexed.xml

# 3. Paket zippen und prüfen
python tools\package.py
```

Ergebnis: `dist/TITANIUS-1.8.0.0-MP139.mpe1` plus `.sha256`.

## Warum Schritt 2 Pflicht ist

Das MPEI enthält zwei Dateilisten: die Gruppen (`Groups`) und die
serialisierte `UniqueFileList`. Ohne Regenerierung durch MpeCore enthält das
Paket zwar alle Dateien, der native Installer verarbeitet aber nur die alte
Liste. `package.py` bricht ab, wenn beide Listen nicht gleich lang sind.

## Prüfungen (Build-Gate)

| Prüfung | erwartet |
|---|---|
| Einträge in `Groups` | 2.584 |
| Einträge in `UniqueFileList` | 2.584 |
| ZIP-Einträge | 2.585 (Dateien + `MediaPortalExtension.xml`) |
| Name / GUID | `TITANIUS 1.8 (MP 1.39)` / `57c02e19-815d-4dd1-93f2-fc90d61b5eaf` |
| Version | 1.8.0.0 |
| Abhängigkeiten | MediaPortal/Installer `1.4.0.0–1.999.999.999` (WarnOnly), Skin `1.4.0.0` exakt |
| Architektur | `PlatformCompatibility = AnyCPU`, keine MP-Assemblies |

## Installationsprobe

`tools/MpeInstall.cs` installiert ein Paket in eine **Wegwerf-Kopie** des
Clients (nie in die echte Installation):

```powershell
csc /platform:x86 /r:MpeCore.dll /out:MpeInstall.exe tools\MpeInstall.cs
MpeInstall.exe <pfad>\MediaPortalExtension.xml <zielordner>\mp
```

Getestet am 11.12.2026 mit einer Kopie von `runtime-test-x86`:

- Entpacktes Paket (Ordner mit `MediaPortalExtension.xml`) laden, dann
  `PackageClass.Install(<MP-Ordner>)`.
- Ergebnis: `install finished`, 2.545 von 2.584 Zielen vorhanden und
  byte-gleich; Skin (inkl. `DialogUserRating.xml`) und
  `plugins/process/SkinTranslations.dll` liegen am richtigen Ort.
- **Nicht** geprüft: die 39 Dateien mit `%Config%` (36 Thumbs) und `%Fonts%`
  (3 TTFs) — diese Variablen setzt erst der echte `MpeInstaller`; die
  PackageClass-Probe schreibt sie nicht. Der Installer-Lebenszyklus
  (Install/Update/Uninstall) auf einer echten Instanz bleibt Phase 7.

## Bekannte Grenzen

- Das MPEI ist 141 MB; GitHub lehnt Dateien über 100 MB ab, daher ist `dist/`
  nicht eingecheckt. Verteilung erfolgt über Release-Assets oder direkt.
- `SkinTranslations.dll` stammt von 2011, ist AnyCPU und läuft in x86 und x64;
  sie bleibt als optionale Beigabe im Paket.
