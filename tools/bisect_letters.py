"""Finds the smallest set of triangles of a letter model that still kills the resource compiler: python bisect_letters.py file.vmdl [seconds]"""
import re, sys, time
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
from test_letters import crashes

p = Path(sys.argv[1]); t = p.read_text("utf-8"); end = time.time() + float(sys.argv[2]) if len(sys.argv) > 2 else time.time() + 80
F = re.findall(r"\{ group_index = 0 vertices = \[ \d+, \d+, \d+ \] \}", t); a = t.index("faces = [ ") + 10; b = t.rindex(" ] } }, ] },")
make = lambda fs: t[:a] + ", ".join(fs) + t[b:]
run = lambda sets: list(ThreadPoolExecutor(6).map(lambda q: crashes(make(q[1]), f"{p.stem}_{q[0]}"), enumerate(sets)))
print("whole:", crashes(make(F), "w"), "triangles", len(F)); cur, n = F, 2
while time.time() < end and len(cur) > 1:
    k = max(1, len(cur) // n); parts = [cur[i:i + k] for i in range(0, len(cur), k)]; sets = parts + ([sum(parts[:i] + parts[i + 1:], []) for i in range(len(parts))] if len(parts) > 2 else [])
    hit = next((s for s, bad in zip(sets, run(sets)) if bad), None)
    if hit: cur = hit; n = 2 if len(hit) <= k else max(2, n - 1); print(round(end - time.time()), "s left:", len(cur), flush=True)
    elif n >= len(cur): break
    else: n = min(len(cur), n * 2)
P = [tuple(map(float, m)) for m in re.findall(r"\[ (\S+), (\S+), (\S+) \]", t[t.index('name = "position"'):t.index("face_vertices_stream_data")])]
print("left:", len(cur))
for f in cur[:12]:
    i = list(map(int, re.findall(r"\d+", f)))[1:]; print(i, [P[j] for j in i])
