"""Writes the kit-home rows into docs/KIT_GUIDE.md from .build/kith_bounds.txt and kit_home.py."""
import re
from sb import ROOT
src = (ROOT / "tools/kit_home.py").read_text("utf-8"); names = re.findall(r'(?:make\(|beds\("\w+", )"(\w+)"', src)
B = {}
for l in (ROOT / ".build/kith_bounds.txt").read_text("utf-8-sig").split("== KIT")[1].splitlines():
    m = re.match(r"(\w+) (\S+),(\S+),(\S+) > (\S+),(\S+),(\S+)", l)
    if m: v = list(map(float, m.groups()[1:])); B[m[1]] = f"{v[3]-v[0]:.2f} x {v[4]-v[1]:.2f} x {v[5]-v[2]:.2f}"
FOR = {"sofa": "living rooms, lounges", "armchair": "living rooms, bedrooms, lobbies", "table_side": "beside sofas and beds", "table_coffee": "in front of sofas", "table_banquet": "mansions", "table": "dining", "chair": "dining, desks", "bed": "bedrooms, hotels; head at +y", "nightstand": "beside beds", "wardrobe": "bedrooms, back at +y", "dresser": "bedrooms, halls, back at +y", "bookcase": "living rooms, studies, back at +y", "desk": "studies, bedrooms, back at +y", "lamp_floor": "living rooms", "lamp_table": "nightstands, desks", "lamp_pendant": "origin at the floor, ceiling plate at 2.60: older than light_*, use those", "lamp_chandelier": "origin at the floor, ceiling plate at 2.60: use light_arms_*", "rug": "floors, no collision", "curtain": "origin at hem, back on the wall; rod at 1.62 (tied 2.42), 1.6 m window; scale to the window", "picture": "origin at the floor, back on the wall, middle at 1.60", "mirror": "origin at the floor, back on the wall, middle at 1.60", "tv": "living rooms, back at +y", "stool": "kitchens, counters, seat 0.66", "cooker": "kitchens, back at +y", "fridge": "kitchens, back at +y", "bathtub": "bathrooms, tap at +x", "basin": "bathrooms, origin on the wall", "toilet": "bathrooms, origin on the wall", "plant": "homes, hotels, offices", "coat_stand": "halls", "bench_shoes": "halls, not at the foot of a stair", "bench_potting": "greenhouses, sheds, back at +y", "kennel": "gardens", "yard_line": "gardens; posts go 0.3 into the ground", "yard_goal": "greens, mouth to -y", "yard_compost": "gardens, allotments", "yard_scarecrow": "fields, allotments", "crop": "vegetable beds: 1.6 m of a row along x, no collision except beans"}
rows = ["| **Homes and hotels (kit-home)** | fronts face -y | first version = default, write it without a colon | |"]
for n in names:
    i = src.find(f'make("{n}"'); beds = i < 0
    seg = src[i if i >= 0 else src.find(f'"{n}"'):]; seg = seg[:seg.find("\n")]; seg = seg.split("make(")[1] if not beds else seg
    vs = re.findall(r'(\w+)="', seg); vs = ["oat", "slate", "olive", "denim", "rust"] if "**SOFT" in seg else ["tan", "oxblood", "black", "cream"] if "**LEATHER" in seg else ["linen", "blue", "sage", "white", "rust"] if "**CLOTH" in seg else vs
    if "**B3" in seg: pass
    use = next(FOR[k] for k in sorted(FOR, key=len, reverse=True) if n.startswith(k)); rows.append(f"| {n} | {B.get(n, '?')} | {', '.join(vs)} | {use} |")
p = ROOT / "docs/KIT_GUIDE.md"; t = p.read_text("utf-8"); t = re.sub(r"\| \*\*Homes and hotels \(kit-home\).*?(?=\n\| \*\*|\Z)", "", t, flags=re.S).rstrip() + "\n" + "\n".join(rows) + "\n"
p.write_text(t, "utf-8"); print(len(rows) - 1, "rows"); print("\n".join(rows[:4] + rows[23:26] + rows[-2:]))
