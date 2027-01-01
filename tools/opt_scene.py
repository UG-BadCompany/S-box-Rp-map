"""Reads the baked play scene and writes .build/opt/scene.json: one row per object part that draws, lights or collides. File only, no editor. Counted, not estimated."""
import json, math, sys, collections
from pathlib import Path
R = Path(__file__).resolve().parents[1]; O = R / ".build" / "opt"; O.mkdir(parents=True, exist_ok=True)
SCENE = Path(sys.argv[1]) if len(sys.argv) > 1 else R / "ironvale_county" / "Assets" / "scenes" / "ironvale_play.scene"
v3 = lambda s, d=(0., 0., 0.): tuple(float(x) for x in s.split(",")) if s else d


def mul(a, b): ax, ay, az, aw = a; bx, by, bz, bw = b; return (aw * bx + ax * bw + ay * bz - az * by, aw * by - ax * bz + ay * bw + az * bx, aw * bz + ax * by - ay * bx + az * bw, aw * bw - ax * bx - ay * by - az * bz)


def rot(q, v):
    x, y, z, w = q; vx, vy, vz = v; tx, ty, tz = 2 * (y * vz - z * vy), 2 * (z * vx - x * vz), 2 * (x * vy - y * vx)
    return (vx + w * tx + y * tz - z * ty, vy + w * ty + z * tx - x * tz, vz + w * tz + x * ty - y * tx)


rows, types, sample, objects = [], collections.Counter(), {}, 0


def walk(g, root, path, P, Q, S, on, moves):
    global objects
    objects += 1; q = v3(g.get("Rotation"), (0, 0, 0, 1)); s = v3(g.get("Scale"), (1, 1, 1)); p = v3(g.get("Position"))
    n = math.sqrt(sum(c * c for c in q)) or 1; q = tuple(c / n for c in q)
    W = tuple(a + b for a, b in zip(P, rot(Q, tuple(c * d for c, d in zip(p, S))))); Q2 = mul(Q, q); S2 = tuple(a * b for a, b in zip(S, s)); on = on and g.get("Enabled", True)
    comps = g.get("Components") or []; moves = moves or any("Door" in c.get("__type", "") or "Rigidbody" in c.get("__type", "") for c in comps)
    for c in comps:
        t = c.get("__type", "?").replace("Sandbox.", ""); types[t] += 1; sample.setdefault(t, c)
        if t in ("Transform",): continue
        rows.append(dict(t=t, root=root, path=path, name=g.get("Name"), pos=[round(k, 2) for k in W], rot=[round(k, 5) for k in Q2], scale=[round(k, 4) for k in S2], on=on and c.get("__enabled", True), net=g.get("NetworkMode"), moves=moves, id=g["__guid"],
                         **{k: c[k] for k in ("Model", "MaterialGroup", "MaterialOverride", "RenderType", "Tint", "LodOverride", "Shadows", "Radius", "ConeOuter", "LightColor", "Attenuation", "FogMode", "FogStrength", "Static", "BodyGroups", "Text", "Materials", "CreateAttachments", "UseAnimGraph") if k in c}))
    for k in g.get("Children") or []: walk(k, root, path + "/" + (g.get("Name") or ""), W, Q2, S2, on, moves)


sys.setrecursionlimit(5000); d = json.loads(SCENE.read_text("utf-8-sig"))
for g in d["GameObjects"]: walk(g, g.get("Name"), "", (0, 0, 0), (0, 0, 0, 1), (1, 1, 1), True, False)
(O / "scene.json").write_text(json.dumps(rows), "utf-8"); (O / "scene_samples.json").write_text(json.dumps(sample, indent=1)[:4000000], "utf-8")
print("objects", objects, "size MB", round(SCENE.stat().st_size / 1048576, 1)); print(types.most_common()); print("top keys", [k for k in d if k != "GameObjects"])
