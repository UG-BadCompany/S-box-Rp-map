"""Fixed views of the casino from eye height (master scene, local metres of casino.cs): python casino_views.py before|after [name ...]   -> docs/shots/cas4_<when>_<name>.png"""
import subprocess, sys
V = {"entry": (16.6, 42.6, 270, -2), "hall": (12.6, 38.4, 310, -3), "slots": (28.9, 37.6, 215, 0), "tables": (30.4, 28.0, 215, 0), "pit": (18.3, 21.3, 0, -6), "wheel": (24.6, 17.0, 262, -6), "cage": (22.0, 33.6, 82, -5), "high_door": (28.2, 14.4, 305, -3), "ceiling": (16.6, 38.8, 292, -28), "high": (19.6, 8.4, 335, -3), "lobby": (9.5, 54.6, 285, -4), "lobby2": (17.6, 49.8, 195, -4), "lounge": (33.4, 45.2, 140, -4), "west": (30.6, 21.2, 160, -4)}
when = sys.argv[1]; names = sys.argv[2:] or list(V)
for i in range(0, len(names), 5):
    subprocess.run([sys.executable, "shoot.py", *(f"cas4_{when}_{n}={(V[n][0] - 276) * 39.37008:.0f},{(V[n][1] - 356) * 39.37008:.0f},{(43.2 + 1.7) * 39.37008:.0f}/{V[n][3]},{V[n][2]},0" for n in names[i:i + 5])])
