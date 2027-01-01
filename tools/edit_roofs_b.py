"""One-time edit, 30 Dec: narrow gaps in roofs found by see_through.py. python edit_roofs_b.py [check]     Originals in backups/20261230_roofs (existing copies are kept)."""
import shutil, sys
from pathlib import Path
T = Path(__file__).resolve().parent; B = T.parent / "backups" / "20261230_roofs"
E = {
    "dt_finance.cs": [
        # National Bank: the window bays stand 30 to 40 cm back, and nothing closed the step at the foot of each tier
        ("B( \"spandrel\" ); O( f, PLAIN, a0, a1, -.3f, -.24f, k == 0 ? z : z - H + 3.05f, zs - .12f, \"F\" );", "if ( k == 0 ) { B( \"limetrim\" ); O( f, PLAIN, a0, a1, -.42f, 0, z - .1f, z + .012f, \"T\" ); } B( \"spandrel\" ); O( f, PLAIN, a0, a1, -.3f, -.24f, k == 0 ? z : z - H + 3.05f, zs - .12f, \"F\" );"),
    ],
    "dt_halls.cs": [
        # Calloway Yard: the roof ended 5 cm before the inner side of its wall
        ("void Regions( Action<float, float, float, float> q ) { q( CW, Lu + .1f, -Ld - .1f, .1f ); q( -.1f, CW, -Ld - .1f, S3 - .1f ); q( -.1f, CW, S1, .1f ); }", "float eo = k == n ? .17f : .1f; void Regions( Action<float, float, float, float> q ) { q( CW, Lu + eo, -Ld - eo, eo ); q( -eo, CW, -Ld - eo, S3 - .1f ); q( -eo, CW, S1, eo ); }"),
    ],
    "works_east.cs": [
        # arch warehouse: both eaves were open between roof sheet and lining
        ("In( \"Lining\", () => Face( RIB, new[] { V( x0, y1, .06f ), V( x1, y1, .06f ), V( x1, y0, .06f ), V( x0, y0, .06f ) }, new[] { T( x0, y1 ), T( x1, y1 ), T( x1, y0 ), T( x0, y0 ) } ) ); }", "In( \"Lining\", () => Face( RIB, new[] { V( x0, y1, .06f ), V( x1, y1, .06f ), V( x1, y0, .06f ), V( x0, y0, .06f ) }, new[] { T( x0, y1 ), T( x1, y1 ), T( x1, y0 ), T( x0, y0 ) } ) ); if ( i == 0 ) In( \"Roof\", () => Quad( RIB, V( x0, y1, .06f ), V( x0, y0, .06f ), V( x0, y0, .14f ), V( x0, y1, .14f ) ) ); if ( i == 15 ) In( \"Roof\", () => Quad( RIB, V( x1, y0, .06f ), V( x1, y1, .06f ), V( x1, y1, .14f ), V( x1, y0, .14f ) ) ); }"),
    ],
    "harbour.cs": [
        # Row Houses: between the boards of the roof decks one saw into the ceiling
        ("Planks( .2f, .2f, HW - .2f, HD - .2f, RD ); Use( \"palet\" );", "Planks( .2f, .2f, HW - .2f, HD - .2f, RD ); Use( \"palet\" ); B( WOOD, .2f, .2f, RD - .05f, HW - .2f, HD - .2f, RD - .03f );"),
    ],
}
out = {}
for n, pairs in E.items():
    raw = (T / n).read_bytes(); s = raw.decode("utf-8-sig"); nl = "\r\n" if "\r\n" in s else "\n"; s = s.replace("\r\n", "\n")
    for a, b in pairs:
        if s.count(a) != 1: sys.exit(f"{n}: found {s.count(a)} times: {a[:100]}")
        s = s.replace(a, b)
    out[n] = (b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + s.replace("\n", nl).encode("utf-8")
if "check" in sys.argv: sys.exit("all places found, nothing written")
for n, b in out.items():
    if not (B / n).exists(): shutil.copyfile(T / n, B / n)
    (T / n).write_bytes(b); print(n, "ok")
