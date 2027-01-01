"""Close-up review of kit models on a private stage: python homeshow.py "name=wide,back,high,pitch=model model:version@turn ..." (metres; camera x along the row). Shown, rendered and removed in one go."""
import sys, subprocess
from sb import ROOT
T = ROOT / "tools"; U = 39.37008; rows, shots = [], []
for r, a in enumerate(sys.argv[1:]):
    n, v, m = a.split("=", 2); x, back, high, pitch = map(float, v.split(",")); rows.append(m); y = 560 + r * 14
    shots.append(f"{n}={(-700 + x) * U:.0f},{(y - back) * U:.0f},{(420 + high) * U:.0f}/{pitch:.0f},90,0")
def run(rs):
    p = ROOT / ".build" / "homestage.cs"; p.write_text("var stage = new string[] { " + ", ".join('"' + r + '"' for r in rs) + " };\n", "utf-8")
    return subprocess.run([sys.executable, "sb.py", "cs", "lib.cs", str(p), "homeshow.cs"], cwd=T, capture_output=True, text=True).stdout[-900:]
print(run(rows))
try: print(subprocess.run([sys.executable, "shoot.py"] + shots, cwd=T, capture_output=True, text=True).stdout)
finally: print(run([]))
