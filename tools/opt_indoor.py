"""Which objects stand inside closed rooms (far_open.py), what they cost, and which models are used only there.   python opt_indoor.py
Writes .build/opt/indoor_models.json: {kit model: share of its uses that are indoors}: the list for the shorter distances of kit_far.py."""
import collections, json
from opt_count import draw, L, O
from kit_far import INDOOR   # names only
S = json.loads((O / "open.json").read_text()); LIM = .12; C = collections.Counter
t = collections.defaultdict(C); per = collections.defaultdict(list)
for r in draw:
    lv = L[r["Model"]["Path"]][0]; q = S[r["id"]]; k = "indoor" if q <= LIM else "half open" if q < .35 else "outdoor"; t[r["kind"]][k] += 1; t[r["kind"]][k + " parts"] += lv[0][0]; t[r["kind"]][k + " far parts"] += lv[-1][0]; per[r["Model"]["Path"]].append(q <= LIM)
for k, c in t.items(): print(f"{k:14}", {a: c[a] for a in sorted(c)})
cls = collections.defaultdict(C)
for p, q in per.items():
    s = sum(q) / len(q); fam = "kit" if "/ironvale_kit/" in p or "/ironvale_living/" in p else "engine" if "/ironvale" not in p else None
    if fam: g = "only indoors" if s == 1 else "mostly (80 %+)" if s >= .8 else "mixed" if s > .2 else "outdoors"; c = cls[fam, g]; c["models"] += 1; c["objects"] += len(q); c["indoor objects"] += sum(q); c["indoor parts"] += sum(q) * L[p][0][0][0]
for k in sorted(cls): print(k, dict(cls[k]))
kit = {p.rsplit("/", 1)[1][:-5]: round(sum(q) / len(q), 2) for p, q in per.items() if "/ironvale_kit/" in p}; (O / "indoor_models.json").write_text(json.dumps(kit, indent=0))
new = [n for n, s in kit.items() if s >= .8 and not INDOOR.match(n)]; odd = [n for n, s in kit.items() if s <= .5 and INDOOR.match(n)]; print("\nindoors by measurement but not in the INDOOR name rule:", len(new), new[:60]); print("\nin the name rule but standing outdoors:", len(odd), [(n, kit[n]) for n in odd][:40])
print("\nengine models used indoors that nothing makes disappear (parts, uses):"); rows = sorted(((sum(q) * L[p][0][-1][0], sum(q), len(q), p) for p, q in per.items() if "/ironvale" not in p), reverse=True)[:20]; [print("  ", *r) for r in rows]
