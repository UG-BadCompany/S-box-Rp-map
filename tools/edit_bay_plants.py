"""One-off record: Sable Bay hillside may grow again; exact keep-clear boxes; no dark pebble streak on the bay's sand (29 Dec 2026)."""
import shutil
from pathlib import Path

T = Path(__file__).resolve().parent; B = T.parent / "backups"


def edit(name, pairs):
    p = T / name; t = p.read_text("utf-8")
    for a, b in pairs:
        assert t.count(a) == 1, (name, t.count(a), a)
        t = t.replace(a, b)
    shutil.copyfile(p, B / (p.stem + "_before_bay_plants" + p.suffix)); p.write_text(t, "utf-8"); print(name, "done")


edit("nature.cs", [
    ("(930f, -1085f, 52f, 40f), ", ""),   # stood for the old cliff
    ("(866f, -1122f, 21f, 12f), ", ""),
    ("float Camp( float x, float y )\n{\n", """// Sable Bay (cove.cs): lot, dune walk, club, fences, fire bowl, walk to the jetty, the two groups on the sand, one more spot.
var bayKeep = new (float x0, float x1, float y0, float y1)[] { (843, 889, -1137, -1108), (885, 917, -1137, -1127), (909, 934, -1159, -1133), (847, 871, -1137, -1135), (890, 911, -1131.5f, -1128), (933, 942, -1152, -1148.5f), (948, 964, -1151.2f, -1148), (942, 951, -1158, -1149), (930, 962, -1182, -1154), (885, 908, -1179, -1159), (951, 988, -1180, -1164), (997, 1004, -1135, -1124) };
float Camp( float x, float y )
{
	if ( x > 830 && x < 1015 && y < -1100 && y > -1195 ) { float b = 1e9f; foreach ( var k in bayKeep ) b = MathF.Min( b, MathF.Max( MathF.Max( k.x0 - x, x - k.x1 ), MathF.Max( k.y0 - y, y - k.y1 ) ) ); return b; }
"""),
])
edit("world.cs", [("else { a = 9; b = 4; f = MathF.Max( pebble * .5f,", "else { a = 9; b = 4; f = MathF.Max( pebble * (x > 742 ? .08f : .5f),")])
