"""Walk test of the casino block and the arcade with a 32 inch player box: python casino_routes.py casino|arcade  (casino_flood.cs does the walking)"""
import subprocess, sys
from sb import ROOT

L = lambda x, y, z: (x - 276, y - 356, z)
CASINO = ("-321 -382 -230 -293", L(9.5, 57.5, 43.2), {
    "lobby": L(10, 49, 43.2), "valet_door": L(-1.2, 48, 43.2), "forecourt": L(-20, 45, 43.1), "carpark": L(-38, 48, 43.1), "parkade_front": L(-24, 31, 43.1), "coat_check": L(4.9, 41.6, 43.2), "cage": L(9, 41.4, 43.2), "count_room": L(9.8, 34.5, 43.2), "vault": L(2.6, 37, 43.2),
    "security": L(8.6, 29.5, 43.2), "staff_corridor": L(1.4, 20, 43.2), "staff_room": L(5, 22, 43.2), "men": L(9.8, 11.6, 43.2), "ladies": L(9.8, 18.6, 43.2), "loading": L(6, 5, 43.2), "bar_store": L(13.8, 6, 43.2), "high_room": L(28, 7.5, 43.2), "lounge": L(28.5, 45, 43.2), "behind_bar": L(24.85, 52, 43.2),
    "stage": L(35, 52.6, 43.56), "hall_middle": L(24.4, 22.6, 43.2), "slot_aisle": L(24.4, 33.5, 43.2), "wheel_front": L(23, 12.4, 43.2), "east_exit": L(39.2, 17.6, 43.15), "stair_landing": L(21.8, 54.6, 45.6), "function_west": L(8, 48, 48), "function_east": L(31, 48, 48), "front_roof": L(12, 48, 53.1), "roof_landing": L(30.6, 39.2, 53.1),
    "hall_roof": L(20, 20, 49.2), "yard_stair_top": L(36.4, -.5, 49.2), "yard": L(12, -12, 43.1), "plot": L(31, -14, 43.1), "gate_granite": L(19.7, -25.5, 43.1), "cubicle": L(3.6, 13.5, 43.2)})
ARCADE = ("-137 -934 -106 -903", (-125.5, -932.5, 14.2), {"hall_west": (-131, -921, 14.2), "hall_middle": (-123, -920, 14.2), "hall_east": (-115, -920, 14.2), "alley": (-123, -908.3, 14.2), "gull_alley": (-109.2, -918, 14.2), "party_room": (-117.1, -911.8, 14.2), "office": (-121, -911.6, 14.2), "toilet": (-131.0, -913.6, 14.2), "store": (-128.2, -911.6, 14.2), "behind_prizes": (-120.8, -916.4, 14.2), "change_desk": (-129.3, -915.7, 14.2), "behind_snacks": (-113.6, -918.4, 14.2), "cubicle": (-131.9, -911.6, 14.2)})
box, s, goals = {"casino": CASINO, "arcade": ARCADE}[sys.argv[1]]
(ROOT / ".build" / "flood.txt").write_text(box + " " + " ".join(f"{v:.2f}" for v in s) + "\n" + "\n".join(f"{n} " + " ".join(f"{v:.2f}" for v in p) for n, p in goals.items()), "utf-8")
subprocess.run([sys.executable, "sb.py", "cs", "casino_flood.cs"], cwd=ROOT / "tools")
