"""One-time edit, 30 Dec, after the first pictures of the airstrip: worn lines without cross stripes, tyre marks as soft ribbons, plates that stay under the ground beyond their rim on uneven land."""
from pathlib import Path

f = Path(__file__).resolve().parent / "secrets.cs"; raw = f.read_bytes(); s = raw.decode("utf-8-sig"); nl = "\r\n" if "\r\n" in s else "\n"; s = s.replace("\r\n", "\n")
E = [
    ("new[] { (1f, 0f), (.45f, .5f), (0f, .62f), (-.45f, .5f), (-1f, 0f) }", "new[] { (1.1f, 0f), (.55f, .35f), (0f, .7f), (-.55f, .35f), (-1.1f, 0f) }"),
    ("float top = Ground( w.x, w.y ); foreach ( var (a, b) in new[] { (.7f, 0f), (-.7f, 0f), (0f, .7f), (0f, -.7f), (.9f, .9f), (-.9f, .9f), (.9f, -.9f), (-.9f, -.9f) } ) top = MathF.Max( top, Ground( w.x + a, w.y + b ) ); return top - origin.z - .14f + (.14f + lift) * Smooth( -1.2f, 1.2f, e ); }",
     "float top = Ground( w.x, w.y ), low = top; foreach ( var (a, b) in new[] { (.7f, 0f), (-.7f, 0f), (0f, .7f), (0f, -.7f), (.9f, .9f), (-.9f, .9f), (.9f, -.9f), (-.9f, -.9f) } ) { float q = Ground( w.x + a, w.y + b ); top = MathF.Max( top, q ); low = MathF.Min( low, q ); } return low - origin.z - .14f + (top - low + .14f + lift) * Smooth( -1.2f, 1.2f, e ); }"),
    ('["skid"] = (new( .12f, .12f, .13f ), false, 0, false)', '["skid"] = (new( .30f, .32f, .36f ), false, 0, false)'),
]
for a, b in E:
    assert s.count(a) == 1, (s.count(a), a[:80]); s = s.replace(a, b)
a = s.index('	On( "skid", () => {'); b = s.index("\n", a) + 1
s = s[:a] + '''	foreach ( float o in new[] { -1.1f, 1.1f } ) foreach ( var (from, to) in new[] { (0f, .22f), (.3f, .56f), (.62f, 1f) } ) Ribbon( "skid", Enumerable.Range( 0, 13 ).Select( i => { float t = from + (to - from) * i / 12; return new Vector2( -6 + t * 29, -28 + o + MathF.Pow( MathF.Max( 0, t - .45f ) / .55f, 2 ) * 21 ); } ).ToList(), false, new[] { (.2f, 0f), (.05f, .7f), (-.05f, .7f), (-.2f, 0f) }, ( x, y ) => GroundTop( x, y, 0 ) + .028f, ( x, y ) => false );
''' + s[b:]
f.write_bytes((b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + s.replace("\n", nl).encode("utf-8")); print("ok")
