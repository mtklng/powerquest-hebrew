#!/usr/bin/env python3
"""Get a Unity WebGL build of this project ready to be served as a web page.

Run it after every WebGL build:

    python3 Tools/prepare_web.py              # patches Builds/WebGL/index.html
    python3 Tools/prepare_web.py <build dir>

It changes two things in the page Unity generates:

 - turns on config.autoSyncPersistentDataPath, so saves and settings written by
   SaveIoStrategyWebGL reach the browser's storage and survive a closed tab;
 - sizes the canvas 960x540, the game's 16:9 shape, instead of Unity's 960x600.

Running it twice is harmless.
"""
import sys
from pathlib import Path

build = Path(sys.argv[1]) if len(sys.argv) > 1 else Path(__file__).resolve().parent.parent / "Builds" / "WebGL"
page = build / "index.html"
if not page.is_file():
    sys.exit(f"No index.html in {build}. Build for WebGL first.")

text = page.read_text(encoding="utf-8")
changes = []

off = "// config.autoSyncPersistentDataPath = true;"
on = "config.autoSyncPersistentDataPath = true;"
if off in text:
    text = text.replace(off, on)
    changes.append("saves are synced to browser storage")
elif on not in text:
    sys.exit("Could not find the autoSyncPersistentDataPath line; Unity's page template has changed.")

for old, new in (('canvas.style.height = "600px";', 'canvas.style.height = "540px";'), ("height=600", "height=540")):
    if old in text:
        text = text.replace(old, new)
        changes.append(f"{old} -> {new}")

page.write_text(text, encoding="utf-8")
print("Patched " + str(page) + ": " + ("; ".join(changes) if changes else "nothing left to change"))
