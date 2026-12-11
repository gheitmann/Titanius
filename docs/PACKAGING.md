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

`tools/MpeInstall.cs` lädt ein Paket und ruft `PackageClass.Install(<ordner>)`.
Versuch am 11.12.2026 in einer Wegwerf-Kopie von `runtime-test-x86`:

- Laden aus dem entpackten Paket funktioniert, `Install` meldet Erfolg.
- **Es werden jedoch keine Dateien geschrieben.** Auch mit umgebogenen
  Pfaden (`MpeInstaller.PathProviders["MediaPortalPaths"].Paths` auf eine
  Wegwerf-Kopie), gesetzter `GeneralInfo.Location` (XML-Ordner oder `.mpe1`)
  und explizit angehakten Gruppen (`GroupItem.Checked = true`) bleibt der
  Zielbaum leer. `PackageClass.Install` ist damit **kein** headless
  Installationstest; die Methode verhält sich nur im Zusammenspiel mit dem
  MPE-Installer-Wizard erwartungsgemäß.
- Ein früherer Abgleich „2.545 byte-gleich“ verglich nur die bereits
  synchronisierte Skin-Kopie mit sich selbst und war **kein**
  Installationsbeleg.
- Der echte Lebenszyklus (Install → Update → Uninstall) muss mit
  `MpeInstaller.exe` laufen. Der Installer fordert per Manifest
  Administratorrechte; ein mittel-integerer Automatisierungsprozess kann
  deshalb keine Klicks senden (UIPI blockiert `PostMessage`/`SendInput` an
  Fenster mit höherer Integrität). Auch `schtasks /RL HIGHEST` und
  `Start-Process -Verb RunAs` verlangen eine UAC-Bestätigung.
  **Folge:** Die Installationsprobe ist der einzige Schritt, der manuell
  (oder mit elevated Driver) ausgeführt werden muss; Paket und Beschreibung
  sind geprüft, die Ausführung nicht.

Damit gilt für das Paket: Struktur, Listen, Version, GUID und Abhängigkeiten
sind geprüft; die Installer-Ausführung ist nicht belegt.

## Bekannte Grenzen

- Das MPEI ist 141 MB; GitHub lehnt Dateien über 100 MB ab, daher ist `dist/`
  nicht eingecheckt. Verteilung erfolgt über Release-Assets oder direkt.
- `SkinTranslations.dll` stammt von 2011, ist AnyCPU und läuft in x86 und x64;
  sie bleibt als optionale Beigabe im Paket.
