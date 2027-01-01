"""Paints the pictures of the Lucky Gull arcade (tools/arcade_art.html, own designs) with the installed Edge, without a window and without the net: .build/arcade_art/NAME.png
kit_arcade.py makes the textures of the map from them.   python arcade_art.py [atlas mask murals carpet]"""
import subprocess, sys, time
from pathlib import Path
R = Path(__file__).resolve().parents[1]; O = R / ".build" / "arcade_art"; O.mkdir(parents=True, exist_ok=True)
EDGE = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
for n in sys.argv[1:] or ["atlas", "mask", "murals", "carpet"]:
    s = 1024 if n == "carpet" else 2048; p = O / f"{n}.png"; p.unlink(missing_ok=True)
    subprocess.run([EDGE, "--headless=new", "--disable-gpu", "--disable-extensions", "--no-first-run", f"--user-data-dir={O / 'edge'}", "--hide-scrollbars", "--force-device-scale-factor=1", "--force-color-profile=srgb",
                    f"--window-size={s},{s + 200}", "--virtual-time-budget=4000", f"--screenshot={p}", (R / "tools" / "arcade_art.html").as_uri() + "?" + n], capture_output=True, timeout=90)
    for _ in range(40):
        if p.exists(): break
        time.sleep(.25)
    print(n, p.stat().st_size if p.exists() else "FAILED")
