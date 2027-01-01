"""Opens the two lift shafts of the hospital core in dt_medical.cs (floors G, 1, 2). Backup: backups/20261229_lifts. Run once: python edit_lifts_medical.py"""
from pathlib import Path
p = Path("dt_medical.cs"); s = p.read_bytes().decode("utf-8-sig"); bom = p.read_bytes()[:3] == b"\xef\xbb\xbf"; nl = "\r\n" if "\r\n" in s else "\n"
def swap(a, b):
    global s
    assert s.count(a) == 1, (s.count(a), a[:80]); s = s.replace(a, b)
# the lift itself (doors, frames, buttons) stands in lifts.cs; here only the floor sign above each door is left
i = s.index("void Lift( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z, string floor )"); j = s.index("// Two-part vertical-lift sectional door.")
s = s[:i] + nl.join(['void Lift( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z, string floor )', '{\t// floor sign above a lift door; the lift itself is built by lifts.cs', '\tB( "black" ); OB( f, PLAIN, a - .16f, a + .16f, 0, .05f, z + 2.4f, z + 2.58f ); Text( floor, At( f, a, .056f, z + 2.49f ), f.n, .1f, new Color( 1f, .35f, .1f ) );', '}', '']) + s[j:]
swap('Top( WHITETILE, X0 + .3f, X1 - .3f, -138.3f, Y1 - .02f, F );', 'foreach ( var (sa, sb, sc, sd) in new[] { (X0 + .3f, -450.75f, -138.3f, Y1 - .02f), (-446.15f, X1 - .3f, -138.3f, Y1 - .02f), (-450.75f, -446.15f, -138.3f, -137.75f), (-450.75f, -446.15f, -135.35f, Y1 - .02f) } ) Top( WHITETILE, sa, sb, sc, sd, F );')
swap('Part( true, -137.8f, -450.9f, -446.1f, z, zt, "sage", "wall" );', 'Part( true, -137.8f, -450.9f, -446.1f, z, zt, "sage", "wall", null, null, k < 3 ? new[] { Q( -450.2f, -449f, z, z + 2.2f ), Q( -448f, -446.8f, z, z + 2.2f ) } : null );')
p.write_bytes((b"\xef\xbb\xbf" if bom else b"") + s.encode("utf-8")); print("dt_medical.cs done")
