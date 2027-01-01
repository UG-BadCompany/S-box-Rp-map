"""Puts tools/secret_cuts.txt into the area scripts that carry hidden openings, and renews it there. Agreed with their owners on 29 Dec 2026."""
import re
from pathlib import Path
T = Path(__file__).resolve().parent
ROOTS = {"heights": "Sable Heights", "village": "Harlan Village", "rural": "Harlan Flats", "suburbs3": "Birch Road", "surfside": "Surfside", "underground": "Underground Network", "dt_retail": "Downtown Retail"}
block = (T / "secret_cuts.txt").read_text("utf-8-sig").replace("\r\n", "\n").rstrip("\n") + "\n"
for f, root in ROOTS.items():
    t = (T / (f + ".cs")).read_bytes().decode("utf-8-sig"); cr = "\r\n" in t; t = t.replace("\r\n", "\n"); call = f'string opened = SecretCuts( "{root}" );\n'
    if call in t:
        i = t.index("\n// ---- SecretCuts"); j = t.index(call); t = t[:i] + block + t[j:]
    elif "// ---- Settle:" in t:
        i = t.index("\n// ---- Settle:"); t = t[:i] + block + call + t[i:]
    else:
        m = [q for q in re.finditer(r"\nstring fitted = FitAll\([^\n]*\n", t)][-1]; i = m.end(); t = t[:i] + block.lstrip("\n") if False else t[:i] + block + call + t[i:]
    if "opened," not in t: k = t.rindex("return new {"); t = t[:k] + "return new { opened," + t[k + len("return new {"):]
    (T / (f + ".cs")).write_bytes((t.replace("\n", "\r\n") if cr else t).encode("utf-8")); print(f, "ok", t.count("string SecretCuts("), t.count(call))
