"""python indoor_area.py "<root name>" <script.cs> [more root/script pairs]: runs area scripts safely. First every kit model the script names must be compiled; if a run fails, it runs once more, then the newest backup (.build/indoor_backup) goes in at once. Then root meshes."""
import re, shutil, subprocess, sys
from sb import ROOT
T = ROOT / "tools"; K = ROOT / "ironvale_county" / "Assets" / "models" / "ironvale_kit"
def cs(*a): r = subprocess.run([sys.executable, "sb.py", "cs", *a], cwd=T, capture_output=True, text=True, encoding="utf-8", errors="replace"); return (r.stdout or "") + (r.stderr or "")
bad = lambda o: bool(re.search(r"^\W*(error )?CS\d{4}\b|\berror CS\d{4}|Exception:|^HOLD|Traceback|timed out", o, re.M)) or not o.strip()
def meshes(root): return next((l.strip() for l in cs("../.build/_root_meshes.cs").splitlines() if f'"{root}:' in l), f"ROOT MISSING {root}")
A = sys.argv[1:]
for root, f in zip(A[::2], A[1::2]):
    t = (T / f).read_text("utf-8-sig"); names = {p.stem for p in K.glob("*.vmdl")}; miss = [n for n in sorted(set(re.findall(r'"([a-z0-9_]+)[:" ]', t)) & names) if not (K / f"{n}.vmdl_c").exists()]
    if miss: print(f, "NOT RUN, models not compiled:", miss); continue
    print("before", meshes(root)); o = cs("lib.cs", f)
    if bad(o): print(f, "FAILED:", o[:500]); o = cs("lib.cs", f)
    if bad(o):
        b = sorted((ROOT / ".build" / "indoor_backup").glob(f + ".*"), key=lambda p: int(p.suffix[1:]))[-1]; shutil.copyfile(b, T / "indoor_back_tmp.cs"); r = cs("lib.cs", "indoor_back_tmp.cs"); (T / "indoor_back_tmp.cs").unlink(); print(f, "FAILED TWICE, backup", b.name, "put in:", "FAILED TOO " + r[:300] if bad(r) else "good")
    else: print(f, "ok", o.strip()[-60:].replace("\n", " "))
    print("after ", meshes(root))
