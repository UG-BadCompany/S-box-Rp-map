"""Checks every kit model name and colour version written in area scripts, without the editor: python kit_names_check.py dt_police dt_medical ..."""
import re, sys
from sb import ROOT
D = ROOT / "ironvale_county" / "Assets" / "models" / "ironvale_kit"; K = {}
for p in D.glob("*.vmdl"): K[p.stem] = set(re.findall(r'"MaterialGroup" name = "(\w+)"', p.read_text("utf-8")[-400000:] + p.read_text("utf-8")[:20000]))
heads = {re.sub("_[smlx]$", "", k) for k in K}
for f in sys.argv[1:]:
    bad = set(); n = 0; t = (ROOT / "tools" / (f + ".cs")).read_text("utf-8-sig")
    for lit in re.findall(r'"([a-z][a-z0-9_:]*(?: [a-z][a-z0-9_:]*)*)"', t):
        w = lit.split()
        if not any(x.split(":")[0] in K or x.split(":")[0] in heads for x in w): continue
        for x in w:
            a, _, v = x.partition(":"); n += 1; m = a if a in K else a + "_m" if a + "_m" in K else a + "_l" if a + "_l" in K else None
            if m is None: bad.add("no model " + x)
            elif v and v not in K[m]: bad.add(f"no version {x} (has {'/'.join(sorted(K[m]))}; the first version is written without a colon)")
    print(f, n, "names,", sorted(bad) or "all fine")
