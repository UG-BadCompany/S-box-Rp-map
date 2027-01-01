"""Writes the list of kit_plant.py models into docs/KIT_GUIDE.md, between the kit-plant marks. Sizes come from the model files, texts from the docstrings.   python kit_plant_table.py"""
import re
from pathlib import Path

R = Path(__file__).resolve().parents[1]; src = (R / "tools" / "kit_plant.py").read_text("utf-8") + "\n" + (R / "tools" / "kit_cars.py").read_text("utf-8"); rows = []
for f in sorted((R / ".build" / "kit_plant").glob("*.vmdl"), key=lambda f: src.find(f"def {f.stem}(k)")):
    name = f.stem; m = re.search(rf'def {name}\(k\):\s*"""(.*?)"""', src, re.S)
    if not m: print("no text for", name); continue
    t = f.read_text("utf-8"); a = t.index("position_3d"); b = t.index("face_vertices_stream_data", a); v = [tuple(map(float, q)) for q in re.findall(r"\[ (\S+), (\S+), (\S+) \]", t[a:b])]
    size = " x ".join(f"{(max(q[i] for q in v) - min(q[i] for q in v)) / 39.37:.2f}" for i in range(3)); more = re.findall(r'"MaterialGroup" name = "(\w+)"', t); rows.append(f"| {name} | {size} | {'first unnamed' + ('; ' + ', '.join(more) if more else '')} | {m.group(1).split(chr(10))[0]} |")
block = "<!-- kit-plant -->\n\n**Works, plant, building site (kit-plant).** Made by `kit_plant.py` into `.build/kit_plant/`; `kit_plant_install.py` crash-tests every file and copies the sound ones. Lorries, trailers and cars look to -y. Cars: `kit_cars.py`; `kit_cars_view.py` shows one without the editor.\n\n| Model | Size (m) | Versions | What it is |\n|---|---|---|---|\n" + "\n".join(rows) + "\n\n<!-- /kit-plant -->\n"
g = R / "docs" / "KIT_GUIDE.md"; t = g.read_text("utf-8"); t = re.sub(r"<!-- kit-plant -->.*?<!-- /kit-plant -->\n", lambda m: block, t, flags=re.S) if "<!-- kit-plant -->" in t else t.rstrip() + "\n\n" + block; g.write_text(t, "utf-8"); print(len(rows), "rows")
