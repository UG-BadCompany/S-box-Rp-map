"""Runs indoor_see.py sheet after sheet, one at a time: python indoor_loop.py <sheets at most> <cap> "<building>" ["<building>" ...]. Pauses when video memory runs high, stops at the first render trouble or a hold. Log: .build/indoor_see.txt"""
import subprocess, sys, time, re
from sb import ROOT
n, cap = int(sys.argv[1]), sys.argv[2]; log = open(ROOT / ".build" / "indoor_see.txt", "a", encoding="utf-8")
for b in sys.argv[3:]:
    while n > 0:
        r = subprocess.run([sys.executable, "indoor_see.py", b, "6", cap], cwd=ROOT / "tools", capture_output=True, text=True, encoding="utf-8", errors="replace"); t = (r.stdout + r.stderr[-400:]).strip(); print(t, flush=True); log.write(t + "\n"); log.flush(); n -= 1
        if "all seen" in t: break
        if "STOPPED" in t or "Traceback" in t or "HOLD" in t: sys.exit("stopped")
        m = [int(q) for q in re.findall(r"video memory (\d+)", t)]; time.sleep(25 if m and max(m) > 6200 else 4)
