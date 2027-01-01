"""After a terrain change: did the ground move under finished areas? Compares .build/height.f32 with .build/height_before.f32."""
import array
from sb import ROOT


def load(name):
    a = array.array("f"); a.frombytes((ROOT / ".build" / name).read_bytes()); return a


a, b = load("height_before.f32"), load("height.f32")
c = lambda v: int((v + 1280) / 1.25)
SITES = {"downtown": (-330, -190, 213, 213), "industrial": (392, -44, 84, 46), "fernhollow": (-850, 560, 75, 40), "alder": (-850, 655, 60, 36), "port": (445, -915, 80, 70), "town east": (210, -890, 80, 40), "quarry": (985, -345, 80, 75), "farm": (70, 730, 70, 42),
         "mesa yard": (-900, -770, 65, 45), "dry fork station": (-866, -735, 20, 14), "lodge": (915, 600, 45, 24), "jetty and stair": (935, 655, 25, 30), "camp": (985, 621, 8, 8), "lookout": (768, 787, 6, 6), "overlook": (835, 632, 12, 8), "foundry entrance": (262, -105, 38, 26),
         "sable heights": (940, -841, 94, 84), "works": (345, -235, 75, 60), "village": (-10, 880, 70, 40), "birch road": (-850, 455, 75, 38), "tarn end": (-800, 935, 42, 34), "homestead": (-513, 862, 34, 28), "high bowl": (430, 290, 42, 34),
         "radar": (795, 1008, 40, 26), "salvage": (960, -165, 70, 32), "eagle basin": (1045, 380, 30, 25), "blackpine": (-185, -660, 60, 60), "cove": (-360, -980, 40, 70), "mine": (-790, -950, 80, 50), "slipway": (118, -960, 14, 32), "harbour row": (-54, -924, 60, 16), "lake": (890, 745, 200, 140)}
for n, (x, y, hx, hy) in SITES.items():
    worst = max(((abs(a[j * 2048 + i] - b[j * 2048 + i]), i * 1.25 - 1280, j * 1.25 - 1280) for j in range(c(y - hy), c(y + hy)) for i in range(c(x - hx), c(x + hx))))
    print(f"{n:18} moved at most {worst[0]:6.2f} m" + (f"  at {worst[1]:.0f},{worst[2]:.0f}" if worst[0] > .05 else ""))
