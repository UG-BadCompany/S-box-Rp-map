"""Read only: the patched models of closed rooms (far_patch.py kit; without "write" they lie in .build/opt/patched) against the present ones, and a crash test of every fourth.
    python opt3_indoor_check.py [write]     write: compares the ones in Assets with .build/opt/originals"""
import collections
import re
import sys

from far_patch import A, KIT, O, closed   # noqa: F401
from test_letters import sweep

MESH = re.compile(r'_class = "RenderPrimitiveMesh" name = "([^"]+)"'); LOD = re.compile(r'\{ _class = "LODGroup" switch_threshold = ([\d.]+) meshes = \[ (.*?)\] \}')


def info(t):
    """{mesh: (materials, triangles)}, [(threshold, meshes)]"""
    m = [(q.group(1), q.start()) for q in MESH.finditer(t)] + [("", len(t))]; c = {}
    for (n, a), (_, b) in zip(m, m[1:]): c[n] = (len(re.findall(r'"[^"]+"', re.search(r"face_groups =\s*\[(.*?)\]", t[a:b], re.S).group(1))), t.count("group_index = ", a, b))
    return c, [(float(s), re.findall(r'"([^"]+)"', g)) for s, g in LOD.findall(t[t.rindex('_class = "LODGroupList"'):])]


if __name__ == "__main__":
    use = collections.Counter(re.findall(r'"(models/ironvale_(?:kit|living)/[^"]+)\.vmdl"', (A / "scenes" / "ironvale_play.scene").read_text("utf-8-sig")))
    S = A if "write" in sys.argv else O / "patched"; bad, tot, forms, files = [], [0, 0, 0, 0], collections.Counter(), []
    for d in ("ironvale_kit", "ironvale_living"):
        for p in sorted((A / "models" / d).glob("*.vmdl")):
            if not closed(p.stem): continue
            q = S / p.relative_to(A); f = O / "originals" / p.relative_to(A)
            if not q.exists(): continue
            a, b = (f if S == A and f.exists() else p).read_text("utf-8"), q.read_text("utf-8"); (ca, la), (cb, lb) = info(a), info(b); n = use[f"models/{d}/{p.stem}"]; listed = [x for _, g in lb for x in g]
            if sorted(listed) != sorted(cb) or [s for s, _ in lb] != sorted(s for s, _ in lb) or b.count("{") != b.count("}") or b.count("[") != b.count("]") or lb[-1][1] != ["gone"]: bad.append((p.stem, listed, list(cb), lb))
            forms[len(la), len(lb)] += 1; files.append(q)
            tot[0] += n * sum(ca[x][0] for _, g in la for x in g); tot[1] += n * sum(cb[x][0] for _, g in lb for x in g); tot[2] += 3 * n * sum(v for _, v in ca.values()); tot[3] += 3 * n * sum(v for _, v in cb.values())
    print("levels before, after: models", dict(forms), "| wrong", len(bad), bad[:3]); print("records", tot[0], "->", tot[1], "| triangle corners of all copies", tot[2], "->", tot[3])
    print("crash", [f.name for f in sweep(files[::4])], "of", len(files[::4]))
