"""Unlit twins of all kit models with glowing parts: models/ironvale_living/NAME.vmdl is models/ironvale_kit/NAME.vmdl with every lit material exchanged for a dark one.
The day script swaps a lamp for its twin when it goes out (scripts may not exchange single materials). Run after any change to a kit lamp: python living_lamps.py, then python sb.py cs living_compile.cs
Unchanged files are not written again. The kit itself is not touched."""
import re
from pathlib import Path

A = Path(__file__).resolve().parents[1] / "ironvale_county" / "Assets"; KIT, OUT = A / "models" / "ironvale_kit", A / "models" / "ironvale_living"; OUT.mkdir(exist_ok=True)
LIT = re.compile(r'materials/(?:ironvale_kit/(?:kit_light_lit_\w+|kit_glow_\w+|kit_fun_glow_\w+|kit_aether_\w+_(?:lit|glow))|sbox/fx/light_100)\.vmat')
SKIP = ("signal_", "button_", "cooker_", "tv_", "monitor", "laptop", "arcade", "fire", "gate_speed")


def off(m):
    plain = {"kit_aether_wide_lit": "kit_aether_wide_light", "kit_aether_tall_lit": "kit_aether_tall_light", "kit_aether_orange_glow": "kit_aether_orange"}.get(Path(m).stem)      # a print stays readable without its light
    if plain: return f"materials/ironvale_kit/{plain}.vmat"
    n = "off_linen" if "linen" in m or "paper" in m else "off_dark" if "light_100" in m or "glow" in m or "bulb" in m else "off_opal"; return f"materials/ironvale_living/{n}.vmat"


made = kept = 0
for p in sorted(KIT.glob("*.vmdl")):
    if p.stem.startswith(SKIP): continue
    t = p.read_text("utf-8")
    slots = sorted({m for g in re.findall(r"face_groups = \[([^\]]*)\]", t) for m in re.findall(r'"([^"]+)"', g)}); base = [m for m in slots if LIT.fullmatch(m)]
    if not LIT.search(t): continue
    i = t.index("_class = \"MaterialGroupList\""); end = t.index("\n", i); head = t[i:end]

    def group(m):
        """One remap list: a lit target becomes dark, and lit slots that the version leaves alone are added."""
        pairs = re.findall(r'\{ from = "([^"]+)" to = "([^"]+)" \}', m.group(1)); have = {a for a, _ in pairs}; pairs = [(a, off(b) if LIT.fullmatch(b) else b) for a, b in pairs] + [(a, off(a)) for a in base if a not in have]
        return "remaps = [ " + ", ".join(f'{{ from = "{a}" to = "{b}" }}' for a, b in pairs) + " ]"

    new = t[:i] + re.sub(r"remaps = \[((?:[^\[\]])*)\]", group, head) + t[end:]; q = OUT / p.name
    if q.exists() and q.read_text("utf-8") == new: kept += 1; continue
    q.write_text(new, "utf-8"); made += 1
print(f"{made} twins written, {kept} unchanged, {len(list(OUT.glob('*.vmdl')))} in all")
