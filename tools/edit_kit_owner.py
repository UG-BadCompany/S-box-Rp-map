"""One-off record: a model name belongs to one kit script (29 Dec 2026)."""
import re
from pathlib import Path

T = Path(__file__).resolve().parent; p = T / "kit_core.py"; t = p.read_text("utf-8")
assert "def owner(" not in t
a = 'def make(name, build, skins, switch=(0, 55, 170), surface="wood"):'
assert t.count(a) == 1
t = t.replace(a, '''def owner(name):
    """The kit script that owns a model name, or None when it is ours: two scripts with one name would overwrite each other."""
    f, me = sys._getframe(1), ""
    while f:
        n = Path(f.f_code.co_filename).name
        if n.startswith("kit_") and n != "kit_core.py": me = n
        f = f.f_back
    d = ROOT / ".build" / "kit_owner"; d.mkdir(parents=True, exist_ok=True); q = d / f"{name}.txt"
    if not me: return None
    if not q.exists(): q.write_text(me, "utf-8")
    other = q.read_text("utf-8").strip(); return other if other and other != me else None


''' + a)
b = "    if len(sys.argv) > 1 and name not in sys.argv[1:]: return\n"
assert t.count(b) == 1
t = t.replace(b, b + '    if other := owner(name): print(f"NAME CLASH: {name} belongs to {other}; not written, choose another name"); return\n')
p.write_text(t, "utf-8")

d = T.parent / ".build" / "kit_owner"; d.mkdir(parents=True, exist_ok=True); n = 0
order = sorted((q for q in T.glob("kit_*.py") if q.name != "kit_core.py"), key=lambda q: q.name == "kit_wild.py")   # kit_wild gives way in the three known clashes
for f in order:
    for name in re.findall(r'make\(\s*"([a-z0-9_]+)"', f.read_text("utf-8")):
        q = d / f"{name}.txt"
        if not q.exists(): q.write_text(f.name, "utf-8"); n += 1
print("owners recorded:", n)
