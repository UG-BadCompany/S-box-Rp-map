"""One-off record: hand-placed camp trees only need room for the trunk (29 Dec 2026)."""
from pathlib import Path

p = Path(__file__).resolve().parent / "nature.cs"; t = p.read_text("utf-8")


def swap(a, b):
    global t
    assert t.count(a) == 1, a
    t = t.replace(a, b)


swap("bool shade = false;   // hand-placed trees may stand close to a path or a pitch", "bool shade = false; var byHand = new HashSet<(float, float)>();   // hand-placed trees may stand close to a path or a pitch")
swap("placed.Add( (id, x, y, scale, R01() * 360) ); return true;", "placed.Add( (id, x, y, scale, R01() * 360) ); if ( shade ) byHand.Add( (x, y) ); return true;")
swap(".Radius( (IsTree( id ) ? 1.6f : .5f) * U ).Run();", ".Radius( (byHand.Contains( (x, y) ) ? .3f : IsTree( id ) ? 1.6f : .5f) * U ).Run();")
p.write_text(t, "utf-8"); print("done")
