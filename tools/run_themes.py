"""Start the isolated x64 client once per TITANIUS theme and report which theme
the skin engine actually loads.

Usage: python tools/run_themes.py [seconds]
"""
from __future__ import annotations

import os
import re
import shutil
import subprocess
import time

CLIENT = r"C:\Users\49152\Documents\Codex\Testmedien\MediaPortal\runtime-test"
CONFIG = os.path.join(CLIENT, "Data", "Config", "MediaPortal.xml")
LOG = os.path.join(CLIENT, "Data", "Log", "MediaPortal.log")
SKIN_DIR = os.path.join(CLIENT, "Data", "Skin", "TITANIUS")
SKIN_SETTINGS = os.path.join(SKIN_DIR, "SkinSettings.xml")
SECONDS = int(__import__("sys").argv[1]) if len(__import__("sys").argv) > 1 else 45


def close() -> None:
    subprocess.run(["powershell.exe", "-NoProfile", "-Command",
                    "Get-Process MediaPortal -ErrorAction SilentlyContinue | Stop-Process -Force; Start-Sleep -Seconds 3"],
                   capture_output=True, text=True, errors="replace")


def main() -> None:
    themes = sorted(d for d in os.listdir(os.path.join(SKIN_DIR, "themes"))
                    if os.path.isdir(os.path.join(SKIN_DIR, "themes", d)))
    shutil.copy2(SKIN_SETTINGS, SKIN_SETTINGS + ".themetest")
    original = open(SKIN_SETTINGS + ".themetest", encoding="utf-8").read()
    for theme in themes:
        close()
        text = re.sub(r'(<section name="theme">\s*<entry name="name">)[^<]*(</entry>)',
                      lambda m: m.group(1) + theme + m.group(2), original, count=1)
        open(SKIN_SETTINGS, "w", encoding="utf-8").write(text)
        if os.path.exists(LOG):
            os.remove(LOG)
        subprocess.Popen([os.path.join(CLIENT, "MediaPortal", "MediaPortal.exe"), "/windowed"],
                         cwd=os.path.join(CLIENT, "MediaPortal"))
        time.sleep(SECONDS)
        data = open(LOG, encoding="utf-8", errors="replace").read() if os.path.exists(LOG) else ""
        used = re.search(r"Skin is (\S+) using theme (.+)", data)
        print(f"{theme:32} -> {used.group(2).strip() if used else 'KEINE ZEILE'} | ex={data.count(' ex:')}")
    close()
    shutil.copy2(SKIN_SETTINGS + ".themetest", SKIN_SETTINGS)


if __name__ == "__main__":
    main()
