# Plan: TITANIUS vollständig auf MediaPortal 1.39 bringen

Stand 11.12.2026. Grundlage: Quelleninventar (`SOURCES.md`), statischer Befund
(`report/skin-report.json`) und Runtime-Baseline (`BASELINE.md`).

## 1. Ziel und Definition of Done

**Ziel:** TITANIUS 1.7.0.0 so ertüchtigen, dass er auf MediaPortal 1.39
(x86 und x64) vollständig funktioniert — ohne dass bestehende Gestaltung,
Themes und Plugin-Unterstützung verloren gehen.

„Vollständig“ heißt, alle Punkte sind belegt:

- [ ] Kein `missing control id` im Log für Core-Fenster (Start, TV, Radio,
      Musik, Videos, Bilder, Einstellungen, Dialoge, OSD/Overlays).
- [ ] Kein `Could not find window` für ein Core-Fenster; fehlende
      Plugin-Fenster sind namentlich als „Plugin nicht installiert“ erklärt.
- [ ] Jede Window-ID entspricht der 1.39-Referenz; keine Kollision
      (insbesondere Topbar vs. Volume-Overlay, DialogPreview vs. DialogMenu).
- [ ] Texturen, Fonts und Imports vollständig auflösbar (oder bewusst in einer
      Baseline mit Begründung).
- [ ] Radio (1.39-Neufassung), TV, Musik, Videos, Bilder, Settings und Dialoge
      im Testclient geöffnet und per Screenshot belegt.
- [ ] MPEI installiert, aktualisiert und deinstalliert auf einer sauberen
      1.39-Installation; GUID unverändert; Paketindex vollständig.
- [ ] **x86 und x64:** dasselbe Paket startet und rendert in beiden Clients;
      alle Binärdateien sind AnyCPU (`tools/check_binary_arch.py` grün).
- [ ] Kein Rückschritt bei Themes, Basichome-Editor-Verhalten und den
      dokumentierten Plugin-Fenstern.

## 2. Leitregeln (aus der Backdrop-Session)

1. **Der Elternskin ist die Wahrheit.** Titanius ist eine Titan-Ableitung.
   Titan 1.39 (Repo-Tag `Release_1.39.0`) liefert die 1.39-Fassung jedes
   geteilten Fensters. Nicht raten, sondern diffen.
2. **DefaultWideHD ist die zweite Referenz.** Wo Titan etwas nicht hat
   (neue Dialoge, Property-Muster), gilt DefaultWideHD 1.39.
3. **Statisch vor Runtime.** Referenz-/ID-/XML-Checks laufen in Sekunden;
   ein Client-Start kostet 60–90 s. Erst statisch grün, dann ein Lauf.
4. **Ein Lauf, viele Aussagen.** Alle Fensterprüfungen eines Änderungssatzes
   in einen Client-Lauf legen (Startfenster per `lastactivemodule`).
5. **Nur belegte Erfolge.** Ein `clicked` im Skript ist kein Beweis; Beleg ist
   die Logzeile, der Screenshot oder der Readback.
6. **Paketindex mitbauen.** Nach Änderungen am Dateisatz `UniqueFileList`
   neu erzeugen, sonst installiert der Native-Installer neue Dateien nicht.
7. **GUID und Skin-Version bleiben.** `57c02e19-…-fc90d61b5eaf` und
   `references.xml`-Version 1.4.0.0 nicht anfassen (beide 1.39-Referenzskins
   führen 1.4.0.0).

## 3. Phasen

### Phase 0 — Projekt und Beweisbasis (0,5 Tag)

- Neues Repo `Titanius-1.39` anlegen (getrennt von Backdrop und von
  `C:\OpenCode\MediaPortal`).
- Pristine-Import als Tag `v1.7.0.0`: `tree/`, `_incoming/TITANIUS-1.7.0.0.mpe1`,
  `community/`, `docs/`.
- `tools/skin_report.py` (vorhanden) als CI-Check; Ausgabe
  `report/skin-report.json` versionieren.
- Testclient-Skript an Titanius anpassen (`sync-skin.ps1` kopiert künftig
  `tree/skin/TITANIUS` statt Backdrop).

**Gate:** Baseline-Report und Baseline-Log sind eingecheckt; ein zweiter Lauf
liefert dieselben Zahlen.

### Phase 1 — Window-IDs und fehlende Core-Fenster (1–2 Tage)

1. **ID-Korrekturen** (aus dem statischen Befund):
   - `topbar.xml`, `topbarhome.xml`: 3004 → **3005** (3004 ist `VolumeOverlay`).
   - `DialogPreview.xml`: 2012 → **4587** (2012 ist `DialogMenu`).
   - Trakt-Dateien auf 1.39-IDs: 87277 (Related.Movies), 87278 (Related.Shows),
     87279 (Settings.Account), 87260 (Shouts); `Trakt.Popular.xml` prüfen.
2. **Fehlende Core-Fenster aus Titan 1.39 übernehmen und eindeutschen:**
   - `DialogUserRating.xml` (2022)
   - `myNotifier.xml` (3013) + `myNotifier.facade.xml` + `myNotifier.hiddenmenu.xml`
     + `MyHome.Main.MyNotifier.xml`
   - `PictureExifInfo.xml` (5000)
   - `myweather.xml` (2600) — entscheiden: alter Weather-Screen oder bewusst
     weglassen (1.39 nutzt WorldWeather/WorldWeatherLite)
   - `settings_Extras.xml` (97654), `tvgemist_main.xml`/`tvgemist_facade.xml` (6799)
   - `DialogNotify.generic.xml`, `DialogNotify.slideshow.xml`
   - `common.default.background.xml`, `common.default.background.overlay.xml`
   - `BasicHome.Blank.xml` und die `BasicHome.Main.*`-Bausteine, soweit
     Titanius sie nicht durch eigene Includes ersetzt.
   Jeweils: Layout/ Farben an Titanius anpassen (Titan-Fonts, Titanius-Overlay),
   nicht unverändert kopieren. Fehlende Medien aus Titan mitnehmen.
3. **Dubletten bereinigen:** 27 doppelte IDs, davon sind die meisten gewollte
   Versionsvarianten (`settingsScreen` vs. `settings_GUI_*`). Zu trennen sind
   echte Kollisionen (2012, 3004). Ergebnis dokumentieren.

**Gate:** `skin_report.py` meldet 0 ID-Mismatches gegen 1.39; jede fehlende
Titan-1.39-Datei ist vorhanden oder begründet ausgeschlossen (aktuell 7:
`basichome.blank`, `mp1studiosettings`, `myweather`, `pandora`,
`powercontrol`, `shoutcast`, `tvgemist` — Plugins bzw. Legacy).

### Phase 2 — OSD, Overlays und Dialog-Controls (0,5–1 Tag)

**Korrektur nach der Referenzmessung:** Die fehlenden Control-IDs in
`videoOverlay`, `musicOverlay`, `MyMusicPlayingNow` und `stdKeyboard` sind
keine Titanius-Lücke — der gebündelte Titan 1.39 erzeugt dieselben Warnungen.
Verpflichtend ist deshalb nur, was Titanius schlechter macht als Titan:

- **Erledigt:** doppelte ID 1 in `myMusicPlayingNow.hiddenmenu.xml`
  (Tab-Bild + Menü-Label) → Bild auf 9001; Pause-Icon in
  `MyMusicPlayingNow.xml` von ID 1 auf 1901. Log danach: 0 Typfehler.
- **Optional (Politur, aus DefaultWideHD):** die vom Engine erwarteten
  Overlay-Controls (Video 0–8, Musik 0–12, MyMusic 30/31/112/998/999,
  stdKeyboard 2) ergänzen, damit die Mini-OSDs vollständig sind. Nur machen,
  wenn die Optik darunter nicht leidet; DefaultWideHD ist die Vorlage.
- **Pflicht (aus Titan 1.39 übernehmen):** Geschwindigkeitsanzeigen
  2x/4x/8x/16x/32x, `osd_pause_bg2.png`, `keepaspectratio`/`centered` in
  Aufnahme-Listen, Untertitel-/Teletext-Sichtbarkeit beim Spulen.

**Gate:** 0 Typfehler; OSD-Speed-Anzeigen im Client sichtbar; keine neuen
Warnungen gegenüber dem Titan-Referenzlauf.

### Phase 3 — 1.39-Verhalten (1 Tag)

**Stand (11.12.2026):**
- **Radio (MP1-5253): geprüft, kein Port nötig.** `myradio.hiddenmenu.xml` hat
  in Titanius und Titan 1.39 dieselben 20 Controls (IDs, Typen, Labels,
  Texturen). Der 1.39-Commit war Formatierung; die Struktur ist identisch.
- **OSD-Speed-Anzeigen: erledigt.** 10 Controls (2x/4x/8x/16x/32x vor und
  zurück) aus Titan 1.39 in `videoOSD.xml` und `TVOSD.xml` ergänzt, IDs
  9101–9110, Texturen `video+Nx.png`/`video-Nx.png` bereits vorhanden.
- **Aufnahme-Liste: erledigt.** `#TV.RecordedTV.thumb` in `mytvrecordedtv.xml`
  mit `keepaspectratio`, `centered`, `zoom` wie in Titan 1.39.
- **Font-Reste: erledigt.** 12× `<font>-</font>` in OSD-Dateien durch `font12`
  ersetzt; einzige verbleibende Warnung ist die Engine-interne
  `waitcursor`-Meldung.
- **Offen:** SkinSettings-Ausdrücke gegen MP1-5257 prüfen (Einstellungen
  ändern, Skin neu laden, Werte lesen) und der Property-Inspector-Lauf
  (`/SkinProperties`).

- **Skin-Settings-Ausdrücke (MP1-5257):** Titanius nutzt SkinSettings intensiv
  (eigener Settings-Screen mit Live-Vorschau, Trakt.SkinSettings). Prüfen, ob
  Ausdrücke auf „stale properties“ bauen; Test: Einstellungen ändern, Skin
  neu laden, Werte prüfen.
- **MP1-5255 (Property-Inspector):** kein Skinfile nötig, aber im Testclient
  einmal starten (`/SkinProperties`) und sicherstellen, dass der Skin dabei
  nicht bricht.
- **Basichome-Bausteine:** Titanius hat eigene Includes; die 1.39-Titan-
  Struktur (`BasicHome.Main.*`, `common.window.home.xml`) nur übernehmen,
  wo Titanius dadurch keine eigenen Features verliert.

**Gate:** Radio-Fenster und Settings im Client geöffnet, Log ohne Fehler,
Screenshots abgelegt.

### Phase 4 — Referenzen: Texturen, Fonts, Imports (1–2 Tage)

- **115 unaufgelöste Texturen:** 29 sind in DefaultWideHD vorhanden,
  4 in Titan, 85 nirgends.
  - Vorhandene aus DWHD/Titan übernehmen (Lizenz: gleiche MP-Distribution).
  - Rest den Plugin-Paketen zuordnen (MyFilms, Clickfinder, Emulators2,
    FritzManager, ARGUS, TVSeries) — diese Grafiken gehören in das jeweilige
    Plugin-Paket, nicht in den Skin. Im Skin als „plugin-provided“ baseline.
  - Echte Skin-Grafiken (z. B. `black.bmp`, `Basic_focus.png`) selbst anlegen
    oder auf Titanius-Äquivalente umbiegen.
- **21 unbekannte Fontnamen:** `font13`, `font16`, `font18`, `font24`,
  `Segoe Light40`, `mediastream16`, `fontB22`, `dingbats`, `menu` usw.
  Entweder in `fonts.xml` definieren (Avalon-Familie) oder auf vorhandene
  Titanius-Fonts mappen. `-` als Fontname entfernen.
- **2 fehlende Imports:** `common.overlays.xml` (MailTip, mvCentral.Playlist)
  und `titan.version.xml` (4 Settings-Dateien) — Dateien übernehmen oder
  Imports reparieren.

**Gate:** `skin_report.py` läuft ohne unerwartete Referenz; jede Ausnahme steht
mit Grund in `report/reference-baseline.json`.

**Stand (11.12.2026):** 21 Fontnamen in `fonts.xml` definiert (Avalon-Familie,
Segoe UI Light für die drei Legacy-Namen), `titan.version.xml` ergänzt,
`common.overlays.xml`-Importe aus MailTip/mvCentral entfernt; 30 Texturen aus
Titan/DefaultWideHD übernommen und 34 weitere auf vorhandene Titanius-Assets
umgebogen (Liste: `report/art-mapping.json`). Verbleiben 48 Referenzen in der
Baseline: 40 plugin-provided und **8 echte Grafik-Lücken**
(`folder_focus`, `amazonlogo`, `coverart_logo`, `VisualizationTrackInfo`,
`logo_gap`, `logo_gapless`, `logo_crossfade`, `Animations\Background_stage`,
`BasicHomeBG\music_default.jpg`).

**Phase 4b — Grafik-Rest (offen, klein):** 8 Lücken ohne Äquivalent:
`folder_focus` (references.xml-Style), `amazonlogo` und `coverart_logo`
(Cover-Art-Grabber), `VisualizationTrackInfo`, `logo_gap`, `logo_gapless`,
`logo_crossfade` (Visualisierung) sowie `Animations\Background_stage`
(MusicMenu). `BasicHomeBG\music_default.jpg` gehört zu MyRadioLastFM und läuft
als plugin-provided. Entweder neu zeichnen oder die betroffenen Referenzen
entfernen; jede Erledigung streicht den Baseline-Eintrag.

### Phase 5 — Themes, Community-Dateien, Übersetzungen (0,5–1 Tag)

- 5 Themes (`As blue as blue can be`, `Blue for boys pink for girls`,
  `Box Fire!`, `Grey with holes`, `The aliens are coming!`) gegen die neuen
  Fenster prüfen: Theme-Dateien überschreiben per Dateiname; fehlende neue
  Fenster fallen auf den Basisskin zurück (ok), dürfen aber nicht auf fehlende
  Texturen zeigen.
- Community-Mods aus `community/` bewerten und als optionale Patches
  dokumentieren: `ixdvc-mods.zip`, Trakt-Basichome, MyMusic-Albuminfo,
  `ru.xml`, Button-Grafiken.
- Übersetzungen: 8 Sprachdateien im Skin gegen die neuen Labels ergänzen
  (mindestens EN/DE; `#(L(...))`-IDs prüfen).

**Gate:** Jedes Theme startet im Testclient; Screenshots je Theme.

### Phase 6 — Paketierung (0,5 Tag)

**Stand (11.12.2026): erledigt, Paket gebaut.**
- Pipeline: `tools/build_template.py` → `tools/MpeIndex` (MpeCore regeneriert
  die `UniqueFileList`) → `tools/package.py`; dokumentiert in
  `docs/PACKAGING.md`.
- Ergebnis: `TITANIUS-1.8.0.0-MP139.mpe1`, 141.868.291 Bytes,
  SHA-256 `88ae9ead…bb53d6`, 2.592 Dateien + Beschreibung = 2.593 ZIP-Einträge.
- GUID `57c02e19-815d-4dd1-93f2-fc90d61b5eaf` unverändert, Version 1.8.0.0,
  `PlatformCompatibility = AnyCPU`, Abhängigkeiten 1.4.0.0–1.999.999.999
  (WarnOnly) plus Skin 1.4.0.0.
- `SkinSettings.xml` wird mit `NeverOverwrite` ausgeliefert, damit
  Nutzereinstellungen beim Update erhalten bleiben.
- Installer-Ausführung noch nicht belegt: `PackageClass.Install` schreibt
  außerhalb der MPE-Umgebung keine Dateien; der echte Lebenszyklus gehört zu
  Phase 7 (siehe `docs/PACKAGING.md`, `docs/TESTMATRIX.md`).

- Neues MPEI mit MPE Maker/MpeCore bauen: gleiche Extension-GUID,
  Version **1.8.0.0** (neue Fenster, neues Verhalten), Min-Version 1.39.0.0.
- Dateien: Skin, Themes, Fonts, `translations`; **keine** MP-Assemblies.
- `SkinTranslations.dll` (2011): entweder als eigene Dependency behalten
  (läuft nachweislich) oder für 1.39 neu bauen und mitliefern — Entscheidung
  dokumentieren. Nicht ungeprüft ins Paket legen.
- `UniqueFileList`/Index mit MpeCore neu erzeugen und gegen die Dateizahl
  prüfen (Backdrop-Lehre: 2.574 Dateien im Paket ≠ 2.444 im Index).
- **Architektur:** ein Paket für x86 und x64. Keine MP-Assemblies, keine
  architekturspezifischen Dateien; jede mitgelieferte Binärdatei muss AnyCPU
  sein (`python tools/check_binary_arch.py`). `SkinTranslations.dll` ist
  geprüft AnyCPU (ILONLY, `32BITREQUIRED` = 0) und läuft im x64-Client; die
  x86-Gegenprobe gehört in Phase 7.
- Online-Metadaten (Icon, Screenshots, Beschreibung) aus der 1.7.0.0-Fassung
  übernehmen.

**Gate:** `installable == indexed == tatsächliche Dateizahl`; Installation,
Update und Deinstallation auf einer sauberen 1.39-Instanz.

### Phase 7 — Testmatrix und Release (2–3 Tage)

**Stand (11.12.2026): teilweise erledigt, siehe `docs/TESTMATRIX.md`.**
- Fenster direkt gestartet: BasicHome, MyPictures, Settings, MyVideos,
  MyMusic, MyMusicPlayingNow — alle geöffnet, 0 Typfehler.
- TV Home, MyRadio, TV Guide: `Could not find window` — TV-Plugin/Service im
  Testclient deaktiviert; offen für einen Client mit TV-Service.
- Themes: 5/5 laden, `using theme …`, 0 Typfehler.
- MPEI-Lebenszyklus (Install/Update/Uninstall über `MpeInstaller`) offen.

Jede Zeile wird im isolierten Client geöffnet, Log geprüft, Screenshot abgelegt:

| Bereich | Fenster |
|---|---|
| Start | BasicHome (Seite 1/2), ClassicHome, Exit-Menü |
| TV | TV Home, TV Guide (7/11 Zeilen), Recorded TV, TV OSD, Mini-EPG |
| Radio | MyRadio, Radio Guide, Recorded Radio, Radio OSD |
| Musik | MyMusic, PlayingNow (+ AlbumInfo), Playlist, Visualisierung |
| Video | MyVideos, Video OSD (alle Speed-States), Fullscreen |
| Bilder | MyPictures, Slideshow, EXIF-Info |
| Dialoge | DialogMenu, DialogPreview, DialogUserRating, DialogNotify, DialogFile, DialogSelect, Keyboard |
| Settings | Settings-Home, GUI, Skin-Settings mit Vorschau |
| Plugins | MovingPictures, TVSeries, OnlineVideos, Trakt, WorldWeather(Lite) — soweit installiert |

Danach: echte Installation auf **x64 und x86** (beide Clients:
`runtime-test` und `runtime-test-x86`), MPEI-Lebenszyklus auf beiden,
Forum-/Release-Notiz.

**Gate:** DoD aus Abschnitt 1 vollständig abgehakt.

## 4. Aufwand und Reihenfolge

| Phase | Aufwand | Nutzen |
|---|---|---|
| 0 Projekt/Baseline | 0,5 T | Reproduzierbarkeit |
| 1 IDs + Core-Fenster | 1–2 T | verhindert die sichtbarsten Ausfälle |
| 2 OSD/Overlays | 1 T | Video/Musik-OSD wieder vollständig |
| 3 1.39-Verhalten | 1 T | Radio, Settings, OSD-Tempo |
| 4 Referenzen | 1–2 T | keine stillen Grafik-/Font-Ausfälle |
| 5 Themes/Community | 0,5–1 T | kein Rückschritt |
| 6 Paket | 0,5 T | installierbar |
| 7 Test/Release | 2–3 T | belegte Fertigstellung |

Summe: **8–10 Arbeitstage**. Phase 1+2 liefern bereits einen sichtbar
funktionierenden 1.39-Skin; Phasen 3–5 machen ihn „vollständig“.

## 5. Risiken und offene Entscheidungen

1. **Rechte/Nachfolge — entschieden:** Das Projekt liegt als **privates**
   Repository `gheitmann/Titanius`; keine öffentliche Veröffentlichung als
   Autoren-Update. Attribution steht in `README.md`/`NOTICE.md`. Eine spätere
   Weitergabe außerhalb des Repos wird vorher mit dem Autor geklärt.
2. **Tote Plugins — entschieden:** MyWebradio (5670–5673), Shoutcast (2345),
   lastFM, Skype4MP **bleiben im Paket**. Sie werden nicht gelöscht, sondern
   dokumentiert (welche Fenster ohne Plugin leer bleiben) und bei Bedarf
   später aktualisiert. Kein Feature-Abbau.
3. **Systemfonts:** Die drei Avalon-TTFs werden systemweit installiert
   (Verhalten von 2015). Alternative: skin-lokale Fonts prüfen; sonst bleibt
   ein Windows-Font-Eintrag als Altlast.
4. **Themes:** 5 Themes müssen mit neuen Fenstern getestet werden; wenn ein
   Theme bricht, wird es nachgezogen oder aus dem Paket genommen.
5. **Umfang „vollständig“:** Plugin-Fenster zählen nur, soweit das Plugin
   installiert ist. Nicht installierbare Plugins werden dokumentiert, nicht
   nachgebaut.

## 6. Sofort nächste Schritte

1. Phase 1 ansetzen: ID-Fixes (topbar, DialogPreview, Trakt) + die vier
   fehlenden Kernfenster aus Titan 1.39.
2. Danach ein Client-Lauf in **x64 und x86**, der genau diese Fenster öffnet —
   Beleg gegen die Baseline aus `BASELINE.md`.
3. Tote Plugins nur dokumentieren, nicht entfernen (Entscheidung oben).
