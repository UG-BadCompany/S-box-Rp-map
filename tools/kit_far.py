"""Lets every kit model disappear where it is only a few pixels high: adds a last detail level without a mesh (tested in the engine on 29 Dec 2026).
    python kit_far.py          show what would change
    python kit_far.py write    write it (the editor then compiles all of them again, several minutes: nobody else should be working)
Distances for a 1080 line screen: threshold / 3.4 = metres. kit_core.make() uses far() too, so a model keeps its distance when its script runs again."""
import re, sys
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

D = Path(__file__).resolve().parents[1] / "ironvale_county" / "Assets" / "models" / "ironvale_kit"
LINE = '{{ _class = "LODGroup" switch_threshold = {:.1f} meshes = [ ] }}, '


INDOOR = re.compile(r"^(armchair|basin|bath|bed_|bookcase|cabinet_(file|steel|kitchen|med)|coat|cooker|desk|dresser|fridge|lamp_(table|floor|pendant|chandelier)|light_(?!post|pier|festoon|path|wall)|machine_|mat_|mirror|monitor|nightstand|picture|rug_|seat_theatre|shelf_|sofa_(?!teak)|toilet|tv_|wardrobe|xray|laptop|telephone|locker)")


RANGE = re.compile(r"^(target_|plate_(round|wall)|gong_|sign_dist_|rail_target)")   # shooters must see these from their lanes, up to 250 m


def far(size, name=""):
    """size: largest side in metres -> threshold, or 0 for never."""
    if RANGE.match(name): return round(430 * 3.4)
    if INDOOR.match(name): return round(min(90, 75 if size <= .35 else 90) * 3.4)
    for most, metres in ((.35, 75), (.7, 110), (1.3, 170), (2.6, 280), (6, 520)):
        if size <= most: return round(metres * 3.4)
    return 0


def patch(p):
    t = p.read_text("utf-8"); a = t.index("position_3d"); b = t.index("face_vertices_stream_data", a); v = [tuple(map(float, m)) for m in re.findall(r"\[ (\S+), (\S+), (\S+) \]", t[a:b])]
    size = max(max(q[i] for q in v) - min(q[i] for q in v) for i in range(3)) / 39.37; f = far(size, p.stem); i = t.rindex('_class = "LODGroupList"'); tail = re.sub(r'\{ _class = "LODGroup" switch_threshold = [\d.]+ meshes = \[ \] \}, ', "", t[i:])
    last = max(float(x) for x in re.findall(r"switch_threshold = ([\d.]+)", tail)); f = max(f, last * 1.25) if f else 0
    if f: j = tail.rindex("] }, ") + 5; tail = tail[:j] + LINE.format(f) + tail[j:]
    new = t[:i] + tail
    if '"gone"' in t: return p.stem, size, f, False   # these have the newer last level of far_patch.py; do not add the old one (30 Dec)
    if new != t and "write" in sys.argv: p.write_text(new, "utf-8")
    return p.stem, size, f, new != t


if __name__ == "__main__":
    with ProcessPoolExecutor(8) as pool: r = list(pool.map(patch, sorted(D.glob("*.vmdl")), chunksize=8))
    print("models", len(r), "changed", sum(x[3] for x in r)); g = {}
    for n, s, f, _ in r: g.setdefault(round(f / 3.4), []).append(n)
    for m in sorted(g): print(f"{'never' if not m else str(m) + ' m':>7}: {len(g[m]):4}  e.g. {', '.join(g[m][:6])}")
