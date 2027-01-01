"""Cost of the baked play scene, counted from files (opt_scene.py, opt_inventory.py first).   python opt_count.py [tables | textures | views]
A "part" is one object times one material at one detail level: what the renderer has to cull and draw. The engine joins equal parts into one instanced
draw, so parts are not the DrawCalls number of perf_views.py; they rise and fall together. Occlusion is not simulated."""
import collections, json, math, sys
from pathlib import Path
R = Path(__file__).resolve().parents[1]; O = R / ".build" / "opt"; U = 39.37008
rows = json.loads((O / "scene.json").read_text("utf-8")); M = json.loads((O / "models.json").read_text()); C = collections.Counter
STRUCT = lambda p: p.startswith("models/ironvale/") and p.split("/")[2] not in ("letters", "lettering", "living_panes")


def levels(m):
    """[(parts, triangles)] per level the renderer really has (LodCount), and the switch values."""
    out = []
    for l in range(m["lods"]):
        d = [q for k in m["meshes"] if k["lod"] >> l & 1 and k["group"] & m["groups"] for q in k["draws"]]; out.append((len(d), sum(q[1] for q in d) // 3))
    return out, m["switch"]


L = {p: levels(m) for p, m in M.items()}


def kind(r):
    p = r["Model"]["Path"]; s = p.split("/")
    if s[1] == "ironvale": return {"letters": "sign letters", "lettering": "sign letters", "living_panes": "window panes", "road_network": "roads", "palms": "plants"}.get(s[2], "structure")
    if s[1] in ("ironvale_palms",) or any(k in p for k in ("nature/weeds", "shrubs", "/trees/", "grass", "ivy")): return "plants"
    return "kit props" if s[1] in ("ironvale_kit", "ironvale_living") else "engine props"


def pick(p, metres, scale, px=1920, fov=80, bias=1.0):
    """The level the renderer picks: gpu_driven_cull.slangh MeshLod()."""
    lv, sw = L[p]; n = len(lv)
    if n <= 1: return 0
    px_wide = max(1e-9, min(1, .5 / max(1e-6, metres * U * math.tan(math.radians(fov / 2))))) * px * bias; metric = 50 / px_wide
    for i in range(len(sw) - 1, 0, -1):
        if 0 < sw[i] * scale < metric: return min(i, n - 1)
    return 0


draw = [r for r in rows if r["t"] == "ModelRenderer" and r.get("Model") and r["on"]]
for r in draw: r["kind"] = kind(r); r["m"] = M[r["Model"]["Path"]]

if __name__ == "__main__":
    what = sys.argv[1] if len(sys.argv) > 1 else "tables"
    if what == "tables":
        def table(key, title):
            t = collections.defaultdict(C)
            for r in draw:
                lv, sw = L[r["Model"]["Path"]]; g = t[key(r)]; g["objects"] += 1; g["parts"] += lv[0][0]; g["tris"] += lv[0][1]; g["far parts"] += lv[-1][0]; g["far tris"] += lv[-1][1]; g["sun shadow parts"] += lv[0][0] if r["RenderType"] != "Off" else 0; g["one level"] += len(lv) == 1; g["moves"] += r["moves"]
            cols = ["objects", "parts", "tris", "far parts", "far tris", "sun shadow parts", "one level", "moves"]; print(f"\n{title:30}" + "".join(f"{c:>17}" for c in cols))
            for k in sorted(t, key=lambda k: -t[k]["parts"]): print(f"{str(k):30}" + "".join(f"{t[k][c]:17,}" for c in cols))
            print(f"{'all':30}" + "".join(f"{sum(q[c] for q in t.values()):17,}" for c in cols))
        table(lambda r: r["kind"], "kind"); table(lambda r: r["root"], "district")
        lamps = collections.defaultdict(C)
        for r in rows:
            if r["t"] in ("PointLight", "SpotLight", "EnvmapProbe", "ParticleEffect"): lamps[r["root"]][r["t"]] += 1; lamps[r["root"]]["shadow"] += bool(r.get("Shadows")); lamps[r["root"]]["off by day"] += not r["on"]
        print("\nlamps:", {k: sum(q[k] for q in lamps.values()) for k in ("PointLight", "SpotLight", "shadow", "off by day", "EnvmapProbe", "ParticleEffect")})
        for k in sorted(lamps, key=lambda k: -lamps[k]["PointLight"]): print(f"   {k:30}", dict(lamps[k]))
        use = C(r["Model"]["Path"] for r in draw); cost = lambda p: use[p] * L[p][0][0][0]
        print("\n30 models with the most parts (uses x materials)"); [print(f"   {cost(p):6,} parts {use[p]:5} uses {L[p][0][0][0]:3} mats {L[p][0][0][1]:7,} tris, levels {[a for a in L[p][0]]} switch {[round(s) for s in L[p][1]]} {p}") for p in sorted(use, key=cost, reverse=True)[:30]]
        ctri = lambda p: use[p] * L[p][0][0][1]; print("\n30 models with the most triangles (uses x near level)"); [print(f"   {ctri(p):10,} tris {use[p]:5} uses {L[p][0][0][1]:7,} each {p}") for p in sorted(use, key=ctri, reverse=True)[:30]]
        kit = [p for p in M if "/ironvale_kit/" in p or "/ironvale_living/" in p]; bad = [p for p in kit if len(L[p][1]) > len(L[p][0])]
        print("\nkit models in the scene:", len(kit), "with an empty last level that the renderer does not have:", len(bad), "objects with them:", sum(use[p] for p in bad))
        s = [p for p in use if STRUCT(p)]; print("baked models used", len(s), "materials per model:", sorted(C(L[p][0][0][0] for p in s).items())); print("model file MB in use", round(sum(m["bytes"] for m in M.values()) / 1048576))
