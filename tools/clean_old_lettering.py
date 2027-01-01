"""Removes the text models my first sign fix wrote on 29 Dec 2026 after 16:00: never compiled, used by no bake. Older lettering stays."""
import json, time
from pathlib import Path

R = Path(__file__).resolve().parents[1]; D = R / "ironvale_county" / "Assets" / "models" / "ironvale" / "lettering"; since = time.mktime((2026, 12, 29, 16, 0, 0, 0, 0, -1))
used = set()
for f in (R / ".build" / "bake" / "lettering.txt", R / ".build" / "workshop_master" / "cache" / "lettering.txt", R / ".build" / "lettering_27dec.txt"):
    if f.exists(): used |= {e["model"].split("/")[-1] for e in json.loads(f.read_text("utf-8-sig"))}
play = (R / "ironvale_county" / "Assets" / "scenes" / "ironvale_play.scene").read_text("utf-8", errors="replace")
gone = kept = 0
for p in D.glob("*.vmdl"):
    if p.with_name(p.name + "_c").exists() or p.stat().st_mtime < since: continue
    if p.name in used or p.stem in play: kept += 1; continue
    for q in (p, p.with_name(p.name + ".meta")): q.unlink(missing_ok=True)
    gone += 1
print("removed", gone, "kept", kept)
