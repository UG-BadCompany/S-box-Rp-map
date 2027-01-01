"""One-off record: ask sys.argv, not the call stack, which kit script is running; repair owner files written meanwhile (29 Dec 2026)."""
import re
from pathlib import Path

T = Path(__file__).resolve().parent; p = T / "kit_core.py"; t = p.read_text("utf-8")
a, b = t.index('    f, me = sys._getframe(1), ""\n'), t.index('    d = ROOT / ".build" / "kit_owner"')
t = t[:a] + '    me = Path(sys.argv[0]).name; me = me if me.startswith("kit_") else ""   # blender_run.py puts the script here\n' + t[b:]
bad = "return None   # being repaired"; assert t.count(bad) == 1
t = t.replace(bad, "return other if other and other != me else None"); p.write_text(t, "utf-8")
n = 0
for q in (T.parent / ".build" / "kit_owner").glob("*.txt"):
    s = q.read_text("utf-8"); m = re.fullmatch(r"(kit_[a-z]+)_\d+_wrap\.py", s.strip())
    if m: q.write_text(m[1] + ".py", "utf-8"); n += 1
print("owner files repaired:", n)
for log in (T.parent / ".build" / "blender").glob("*.log"):
    c = re.findall(r"NAME CLASH: (\w+) belongs to (\S+);", log.read_text("utf-8", errors="replace"))
    if c: print(log.name, c)
