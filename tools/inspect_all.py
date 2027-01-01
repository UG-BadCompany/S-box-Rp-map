"""Runs every measurable inspect check over the whole map, in short editor calls, and prints one line per result. python inspect_all.py [walk support faces door text invis twice roads stairs plant errors]"""
import json, re, sys, time
from sb import call, ROOT

B = ROOT / ".build"
AREAS = [l for l in (B / "inspect_area_all.txt").read_text("utf-8-sig").splitlines() if l.strip() and l.split()[0] != "sable_h"]
AREAS += ["civic -430 -333 -225 -90", "hotel -232 -130 -292 -90", "sable_h 840 1040 -930 -750", "sable_bay 785 1010 -1190 -925", "beach_w -320 -100 -1000 -835", "beach_m -110 110 -1000 -825", "beach_e 90 320 -1000 -825",
          "port 300 560 -1060 -825", "mine -885 -620 -1000 -885", "hollow -900 -700 840 1010", "sinkhole -560 -470 820 900", "highbowl 380 480 250 330", "northpass 740 850 975 1040", "bench 890 1035 -205 -130"]


def run(name):
    code, out, err = call("run_csharp", {"path": str(ROOT / "tools" / name)})
    if code: print(name, "FAILED", (err or out)[:400], flush=True); return None
    return out


def put(name, text): (B / name).write_text(text, "utf-8")


def resume(script, state):
    (B / state).unlink(missing_ok=True)
    for _ in range(12):
        out = run(script)
        if out is None: return
        print(re.sub(r"\s+", " ", out)[:900], flush=True)
        d = re.search(r'"done": (\d+).*?"of": (\d+)', out, re.S) or re.search(r"next (\d+) of (\d+)", out)
        if d and int(d[1]) >= int(d[2]): return


what = sys.argv[1:] or "walk support faces door text invis twice roads errors plant".split()
for w in what:
    print("#", w, time.strftime("%H:%M"), flush=True)
    if w == "walk":
        for i in range(0, len(AREAS), 6): put("inspect_area.txt", "\n".join(AREAS[i:i + 6])); print(run("inspect_walk.cs"), flush=True)
    elif w == "support": resume("inspect_support.cs", "inspect_support_at.txt")
    elif w == "faces": put("inspect_area.txt", "\n".join(AREAS)); resume("inspect_faces.cs", "inspect_faces_at.txt")
    elif w == "text":
        skip, rows = 0, []
        for _ in range(8):
            put("inspect_parts.txt", f"text skip{skip}"); out = run("inspect_misc.cs")
            if out is None: break
            rows += (B / f"inspect_misc_skip{skip}_text.txt").read_text("utf-8-sig").splitlines(); d = json.loads(out); skip = d["next"]
            if not d["late"]: break
        put("inspect_text.txt", "\n".join(rows)); print(len(rows), "texts with a fault", flush=True)
    elif w in ("door", "invis", "plant", "lamp"): put("inspect_parts.txt", w); print(re.sub(r"\s+", " ", run("inspect_misc.cs") or ""), flush=True)
    elif w == "errors": print(re.sub(r"\s+", " ", run("find_errors.cs") or "")[:600], flush=True)
    else: print(re.sub(r"\s+", " ", run(f"inspect_{w}.cs") or "")[:1500], flush=True)
