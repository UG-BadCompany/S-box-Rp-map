"""Lucky Gull: where the 30 machines and 2 scoreboards of the user's add-on ArcadeWorks (Workshop 3866894407) stand. Works without the editor.
    python arcade_plan.py          checks the plan (overlaps, walls, fittings, walkable ways) and writes tools/arcade_plan.txt for harbour2.cs, and a drawing .build/arcade_plan.png
Sizes: measured on 30 Dec 2026 from the add-on's own model files (inches, the machine's own space: +x its front, +y the player's right hand); feet: where its scripts put the player.
Coordinates: metres in the building (x east 0..20.2, y north 0..19; hall x 0.25..19.95, y 0.25..13.4). yaw: direction of the front."""
import math
from collections import deque
from pathlib import Path

I = .0254
# id: (x back, x front, y left, y right, height, feet x, feet y)
SIZE = {
    "airworks": (-50, 48, -25, 25, 35, 59, 0), "alpine_run": (-41, 50, -22, 22, 83, 58, 0), "arm_champ": (-22, 15, -19, 19, 73, 23, 0), "clawworks": (-26, 19, -19, 19, 81, 32, -4),
    "dart_bay": (-18, 13, -13, 13, 92, 99, 0), "drop_zone": (-22, 17, -20, 20, 86, 31, 15), "drum_storm": (-30, 28, -24, 24, 85, 35, 0), "ghost_gallery": (-33, 16, -26, 26, 94, 29, -12),
    "grid_kick": (-50, 47, -31, 40, 76, 58, 0), "high_tower": (-24, 32, -14, 14, 112, 50, 0), "hoopworks": (-52, 50, -19, 19, 98, 72, 0), "knockout": (-25, 17, -16, 16, 95, 35, 0),
    "mega_spin": (-21, 17, -25, 25, 89, 26, 0), "moto_rush": (-39, 56, -20, 20, 76, 65, 0), "nova_patrol": (-23, 18, -13, 13, 74, 29, -4), "orbit_stop": (-22, 22, -22, 22, 82, 35, 0),
    "pinballworks": (-32, 28, -14, 14, 73, 39, 0), "raceworks": (-31, 46, -17, 17, 73, 55, 0), "reaction_rush": (-21, 15, -18, 18, 66, 31, 0), "reel_deep": (-41, 23, -21, 21, 86, 32, 0),
    "rhythmworks": (-51, 28, -34, 34, 90, 37, 0), "ring_rally": (-42, 36, -22, 22, 84, 52, 0), "roll_score": (-64, 59, -15, 15, 81, 78, 0), "smash_attack": (-24, 22, -17, 17, 61, 38, 0),
    "snip_prize": (-25, 24, -18, 18, 78, 37, -7), "splash_derby": (-30, 38, -36, 36, 98, 47, 0), "stack_attack": (-23, 16, -16, 16, 79, 28, 10), "strikeworks": (-68, 62, -19, 28, 73, 90, 0),
    "table_titans": (-32, 32, -17, 17, 38, 7, 41), "token_tide": (-29, 29, -26, 34, 71, 33, 21), "scoreboard_stand": (-18, 13, -18, 18, 84, 32, 0), "scoreboard_wall": (0, 6, -39, 39, 57, 30, 0)}

GAP = .09


def row(ids, start, step, back, yaw, gap=GAP):
    """Machines side by side with their backs on one line. start: coordinate along the row, step: +1 or -1."""
    out = []; at = start
    for q in ids:
        b, f, l, r, *_ = SIZE[q]; w = (r - l) * I; mid = at + step * w / 2; off = (l + r) / 2 * I; back_off = -b * I
        c, s = round(math.cos(math.radians(yaw))), round(math.sin(math.radians(yaw)))
        # own +y in the world is (-s, c)
        if c: x = back + c * back_off; y = mid - c * off
        else: y = back + s * back_off; x = mid + s * off
        out.append((q, round(x, 3), round(y, 3), yaw)); at += step * (w + gap)
    return out


PLAN = []
PLAN += row(["splash_derby", "mega_spin", "ghost_gallery", "drum_storm", "drop_zone", "rhythmworks"], .95, 1, .33, 0, .16)        # along the west wall
PLAN += row(["reaction_rush", "nova_patrol", "knockout", "arm_champ"], 2.80, 1, 4.62, 180, .10)                                     # first island, west side
PLAN += row(["smash_attack", "orbit_stop"], 4.45, 1, 4.70, 0, .06)                                                                  # and east side, beside the table football
PLAN += [("table_titans", 5.15, 3.57, 270)]
PLAN += row(["strikeworks", "roll_score", "hoopworks", "airworks", "moto_rush", "raceworks"], 9.75, 1, 9.15, 270, .13)              # the long games side by side
PLAN += [("ring_rally", 11.08, 2.62, 180), ("alpine_run", 13.22, 2.62, 0)]                                                          # back to back behind the windows
PLAN += row(["dart_bay", "grid_kick"], 14.85, 1, .33, 90, .15)                                                                      # south wall, where there is no window
PLAN += row(["pinballworks", "stack_attack", "high_tower", "clawworks", "snip_prize", "reel_deep", "token_tide"], .55, 1, 19.87, 180, .09)     # along the east wall
PLAN += [("scoreboard_stand", 4.6, 8.75, 270), ("scoreboard_wall", 17.95, .262, 90)]
WALL_Z = {"scoreboard_wall": 2.25}

# fittings that stay (x0, y0, x1, y1), measured in the scene; the two columns of the old second island move to COLUMNS
COLUMNS = [(4.6, 2.5), (4.6, 6.76), (9.42, 8.92), (16.73, 8.92)]
FIT = {"door": (5.80, .19, 5.96, 1.39), "door 2": (9.04, .19, 9.20, 1.39), "window a": (.69, .24, 2.61, .71), "window b": (2.99, .24, 4.91, .71), "window c": (10.09, .24, 12.01, .71), "window d": (12.39, .24, 14.31, .71),
       "plinth": (7.25, 8.05, 8.35, 9.15), "prizes": (10.21, 12.93, 13.90, 13.40), "prize counter": (10.36, 11.25, 13.40, 11.94), "tokens": (2.76, 11.61, 4.64, 12.29), "change a": (.29, 10.96, .86, 11.74), "change b": (.29, 11.76, .86, 12.54),
       "tickets": (8.11, 12.80, 8.89, 13.37), "tickets 2": (19.34, 7.96, 19.91, 8.74), "snacks": (18.08, 9.31, 18.82, 12.19), "stool a": (17.45, 9.55, 17.95, 10.05), "stool b": (17.45, 10.5, 17.95, 11.0), "stool c": (17.45, 11.45, 17.95, 11.95),
       "bin": (16.98, 12.78, 17.43, 13.23), "bin 2": (7.28, .39, 7.72, .85), "palm": (18.19, 11.92, 19.68, 13.40)}
FIT.update({f"column {i}": (x - .23, y - .23, x + .23, y + .23) for i, (x, y) in enumerate(COLUMNS)})


def world(q, x, y, yaw, u, v):
    c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)); return x + (u * c - v * s) * I, y + (u * s + v * c) * I


def rect(q, x, y, yaw):
    b, f, l, r, *_ = SIZE[q]; p = [world(q, x, y, yaw, u, v) for u in (b, f) for v in (l, r)]; return min(a for a, _ in p), min(a for _, a in p), max(a for a, _ in p), max(a for _, a in p)


if __name__ == "__main__":
    bad = []; R = {q: rect(q, x, y, w) for q, x, y, w in PLAN}; assert len(R) == 32 == len(PLAN), len(R)
    for q, r in R.items():
        if r[0] < .25 or r[1] < .25 or r[2] > 19.95 or r[3] > 13.4: bad.append(f"{q} in the wall {r}")
    low = {q: r for q, r in R.items() if q not in WALL_Z}; allr = {**low, **FIT}; n = list(allr)
    for i, a in enumerate(n):
        for b in n[i + 1:]:
            if a in FIT and b in FIT: continue
            p, r = allr[a], allr[b]
            if min(p[2], r[2]) - max(p[0], r[0]) > .001 and min(p[3], r[3]) - max(p[1], r[1]) > .001: bad.append(f"{a} and {b} overlap")
    feet = {q: world(q, x, y, w, SIZE[q][5], SIZE[q][6]) for q, x, y, w in PLAN}
    G = .05; NX, NY = int(20.2 / G), int(13.65 / G)

    def flood(radius):
        ok = [[all(math.hypot(max(r[0] - x, 0, x - r[2]), max(r[1] - y, 0, y - r[3])) >= radius for r in allr.values()) and .25 + radius <= x <= 19.95 - radius and .25 + radius <= y <= 13.4 - radius for y in (j * G for j in range(NY))] for x in (i * G for i in range(NX))]
        s = (int(7.5 / G), int(1.9 / G)); assert ok[s[0]][s[1]], "door blocked"; seen = {s}; todo = deque([s])
        while todo:
            i, j = todo.popleft()
            for a, b in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
                if 0 <= a < NX and 0 <= b < NY and ok[a][b] and (a, b) not in seen: seen.add((a, b)); todo.append((a, b))
        return seen
    for radius, points in ((.595, {"token desk": (3.7, 10.9), "prize counter": (11.9, 10.5), "party room": (15.6, 12.6), "west aisle": (2.9, 8.8), "east aisle": (17.75, 6), "snacks": (16.8, 10.7), "front west": (4.6, 1.5), "behind lanes": (13, 10.0), "lanes": (13, 4.4), "office doors": (5.5, 12.7)}), (.33, feet)):
        seen = flood(radius)
        for name, (x, y) in points.items():
            near = min((math.hypot(i * G - x, j * G - y) for i, j in seen), default=9)
            if near > (.35 if radius > .5 else .30): bad.append(f"way of radius {radius} ends {near:.2f} m before {name} ({x:.2f}, {y:.2f})")
    lines = [f"{q} {x:.3f} {y:.3f} {w} {(SIZE[q][3] - SIZE[q][2]) * I:.3f} {(SIZE[q][1] - SIZE[q][0]) * I:.3f} {R[q][0]:.3f} {R[q][1]:.3f} {R[q][2]:.3f} {R[q][3]:.3f}" for q, x, y, w in PLAN]
    print("\n".join(lines)); print("PROBLEMS", len(bad)); print("\n".join(bad))
    try:
        from PIL import Image, ImageDraw
        S = 60; im = Image.new("RGB", (int(20.2 * S), int(13.65 * S)), "white"); d = ImageDraw.Draw(im); f = lambda x, y: (x * S, (13.65 - y) * S)
        for i, j in flood(.595): d.point(f(i * G, j * G), "green")
        for a, r in allr.items(): d.rectangle([f(r[0], r[3]), f(r[2], r[1])], outline="black", fill="#ddd" if a in FIT else "#9cf"); d.text(f(r[0] + .03, r[3] - .03), a[:14], "black")
        for a, (x, y) in feet.items(): d.ellipse([f(x - .2, y + .2), f(x + .2, y - .2)], outline="red")
        im.save(Path(__file__).resolve().parents[1] / ".build" / "arcade_plan.png")
    except ImportError: pass
    if not bad: Path(__file__).with_name("arcade_plan.txt").write_text("\n".join(lines) + "\n", "utf-8")
