"""Writes the section "Outdoors" of docs/PLACEMENT.md from .build/place_rows.jsonl and leaves the rest of the file alone.
add(area, seriousness, position, object, wrong, right, script, proof) appends one fault; turned(...) writes the list of pieces that stand sideways or back to front against their wall, with the exact new yaw."""
import json, re, pathlib
R = pathlib.Path(__file__).resolve().parents[1]; B = R / ".build"; ROWS = B / "place_rows.jsonl"; DOC = R / "docs" / "PLACEMENT.md"
A, Z = "<!-- outdoors: begin (written by tools/place_write.py) -->", "<!-- outdoors: end -->"
def rows(): return [json.loads(l) for l in ROWS.read_text("utf-8").splitlines() if l.strip()] if ROWS.exists() else []
def add(area, s, pos, obj, wrong, right, script, proof, n=1):
    r = rows(); k = next((q for q in r if q["area"] == area and q["pos"] == pos and q["obj"] == obj), None); d = dict(no=k["no"] if k else len(r) + 1, area=area, s=s, pos=pos, obj=obj, wrong=wrong, right=right, script=script, proof=proof, n=n, status=k["status"] if k else "open")
    r = [d if q is k else q for q in r] if k else r + [d]; ROWS.write_text("\n".join(json.dumps(q) for q in r) + "\n", "utf-8"); return d["no"]
def lst(name, lines): (B / f"place_{name}.txt").write_text("\n".join(lines) + "\n", "utf-8"); return f"`.build/place_{name}.txt`"
def statuses(t):
    """status of every O row in the document; with several copies the last one that says more than "open" wins"""
    st = {}
    for l in t.splitlines():
        m = re.match(r"\| O(\d+) \|", l)
        if not m: continue
        v = l.rstrip().rstrip("|").rsplit("|", 1)[-1].strip(); n = int(m[1])
        if n not in st or v != "open": st[n] = v
    return st
def write(own=None):
    """own = {number: status} set by the inspector now; every other status is taken from the document, where the repair agents write it"""
    t = DOC.read_text("utf-8-sig") if DOC.exists() else "# Placement faults\n\n"; st = statuses(t); st.update(own or {}); r = rows()
    for q in r: q["status"] = st.get(q["no"], q["status"]).replace("|", "/")
    ROWS.write_text("\n".join(json.dumps(q) for q in r) + "\n", "utf-8")
    out = ["## Outdoors", "", A, "Seriousness: 1 absurd or blocking, 2 clearly wrong, 3 small. Positions x, y in metres. Yaw is the object's own yaw; the front of each model is in `tools/facing.json` (kit: -y at yaw 0). 'Pieces' counts every object with that fault. Pictures: `docs/shots/`.", ""]
    for a in dict.fromkeys(q["area"] for q in r):
        out += [f"### {a}", "", "| No | S | Pieces | Position | Object | What is wrong | What is right | Script | Proof | Status |", "|---|---|---|---|---|---|---|---|---|---|"]
        out += ["| O{no} | {s} | {n} | {pos} | {obj} | {wrong} | {right} | {script} | {proof} | {status} |".format(**{k: str(v).replace("|", "/") for k, v in q.items()}) for q in r if q["area"] == a] + [""]
    out.append(Z)
    # the section starts at its heading (the indoor writer replaces everything above it) and ends at the last end mark
    m = re.search(r"^## Outdoors[ \t]*$", t, re.M); head = t[:m.start()] if m else t; tail = t[t.rindex(Z) + len(Z):] if Z in t else ""
    DOC.write_text(head.replace(A, "").rstrip() + "\n\n" + "\n".join(out) + "\n" + tail.lstrip("\n"), "utf-8"); print("rows", len(r), "pieces", sum(q["n"] for q in r))
def turned(name, root, models, builder=None):
    """pieces whose real back is not at the wall: list with the yaw that puts it there"""
    import place_rules as P
    L = []
    for o in P.OUT:
        if not re.match(root, o["path"]) or not re.match(models + "$", o["m"]): continue
        d = {k: P.dist(o, k) for k in ("front", "back", "left", "right")}; w = {k: v[0] for k, v in d.items() if not re.search("wheel|bin", v[1])}
        k = "left" if w.get("left", 9) < .8 and "back" != min(w, key=w.get) else min(w, key=w.get) if w else "none"
        if o["m"] == "aircon" and w and min(w.values()) > .8: continue   # stands free on a roof
        if o["m"] == "security_light" and k == "front" and w[k] < .8: k = "left"
        if w and w[k] < .8: t = {"back": 0, "left": -90, "right": 90, "front": 180}[k]
        elif re.match("security|aircon", o["m"]): t = -90; k = "half inside the wall, sideways"
        else: continue
        if t: L.append(f"{o['m']}\t{o['p'][0]},{o['p'][1]},{o['p'][2]}\tyaw now {o['y']:.0f}\tyaw right {(o['y'] + t + 180) % 360 - 180:.0f}\twall at its {k}\t{o['path']}")
    return lst(name, L), len(L), L
