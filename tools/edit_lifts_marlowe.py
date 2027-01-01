"""Opens the lift shaft of Marlowe House in dt_apartments.cs (function Tower). Backup: backups/20261229_lifts. Run once."""
from pathlib import Path
p = Path("dt_apartments.cs"); b = p.read_bytes(); bom = b[:3] == b"\xef\xbb\xbf"; s = b.decode("utf-8-sig")
def swap(a, c, n=1):
    global s
    assert s.count(a) == n, (s.count(a), a[:90]); s = s.replace(a, c)
swap("var hole = (11.6f, 14.4f, yd + 1.4f, yd + .05f + CD); part = \"i0\"; B( \"base\" ); Top( CHECK, 8.5f, 17.5f, .05f, D - .02f, G );",
     "var hole = (11.6f, 14.4f, yd + 1.4f, yd + .05f + CD); /* shaft of the lift, built by lifts.cs; the top ceiling stays closed */ var shaft = (8.9f, 11.4f, yd + .07f, yd + 2.1f); part = \"i0\"; B( \"base\" ); Tiles( ( a, b, c, e ) => Top( CHECK, a, b, c, e, G ), 8.5f, 17.5f, .05f, D - .02f, shaft );")
i = s.index("for ( int k = 1; k <= n; k++ ) { part = \"i\" + k / 4; B( \"base\" ); Tiles( ( a, b, c, e ) => Top( k == n ? BITUMEN"); j = s.index("\n", i); line = s[i:j]; assert line.count(", hole );") == 2
s = s[:i] + line.replace(", hole );", ", k == n ? new[] { hole } : new[] { hole, shaft } );") + s[j:]
swap('Pn( 8.1f, yd, 11.57f, yd, z, c, "hall", b );', 'Pn( 8.1f, yd, 11.57f, yd, z, c, "hall", b, (1.95f, .6f, 2.2f) );')
i = s.index("var lf = Fr( 9.9f, yd - .07f, 0, -1 );"); j = s.index("z + 1.15f, z + 1.21f );", i) + len("z + 1.15f, z + 1.21f );"); s = s[:i].rstrip(" ") + s[j:]
swap("// lift doors and shaft", "// opening of the lift; doors, cab and buttons are built by lifts.cs")
p.write_bytes((b"\xef\xbb\xbf" if bom else b"") + s.encode("utf-8")); print("done")
