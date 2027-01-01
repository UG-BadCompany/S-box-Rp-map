"""Opens lift shafts in dt_hotel.cs, dt_finance.cs and dt_halls.cs for tools/lifts.cs. Backup: backups/20261229_lifts. Run once: python edit_lifts_towers.py"""
import re
from pathlib import Path


class Script:
    def __init__(self, name): self.p = Path(name); b = self.p.read_bytes(); self.bom = b[:3] == b"\xef\xbb\xbf"; self.s = b.decode("utf-8-sig"); self.nl = "\r\n" if "\r\n" in self.s else "\n"
    def swap(self, a, b, n=1): assert self.s.count(a) == n, (self.p.name, self.s.count(a), a[:90]); self.s = self.s.replace(a, b)
    def shafts(self, rows):
        top = "void Top( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, V3( x0, y0, z ), V3( x1, y0, z ), V3( x1, y1, z ), V3( x0, y1, z ) );"
        und = "void Under( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, V3( x0, y1, z ), V3( x1, y1, z ), V3( x1, y0, z ), V3( x0, y0, z ) );"
        self.swap(top, self.nl.join([
            "// Lift shafts (tools/lifts.cs): every floor and ceiling between z0 and z1 is left open over them.",
            "var shafts = new List<(float x0, float x1, float y0, float y1, float z0, float z1)> { " + ", ".join(rows) + " };",
            "void Beside( float x0, float x1, float y0, float y1, float z, Action<float, float, float, float> q )",
            "{",
            "\tforeach ( var s in shafts )",
            "\t{",
            "\t\tif ( x0 > s.x1 - .001f || x1 < s.x0 + .001f || y0 > s.y1 - .001f || y1 < s.y0 + .001f || z < s.z0 || z > s.z1 ) continue;",
            "\t\tif ( y0 < s.y0 ) Beside( x0, x1, y0, s.y0, z, q ); if ( y1 > s.y1 ) Beside( x0, x1, s.y1, y1, z, q ); float c = MathF.Max( y0, s.y0 ), d = MathF.Min( y1, s.y1 ); if ( x0 < s.x0 ) Beside( x0, s.x0, c, d, z, q ); if ( x1 > s.x1 ) Beside( s.x1, x1, c, d, z, q ); return;",
            "\t}",
            "\tq( x0, x1, y0, y1 );",
            "}",
            "void Top( string m, float x0, float x1, float y0, float y1, float z ) => Beside( x0, x1, y0, y1, z, ( a, b, c, d ) => Quad( m, V3( a, c, z ), V3( b, c, z ), V3( b, d, z ), V3( a, d, z ) ) );"]))
        self.swap(und, "void Under( string m, float x0, float x1, float y0, float y1, float z ) => Beside( x0, x1, y0, y1, z, ( a, b, c, d ) => Quad( m, V3( a, d, z ), V3( b, d, z ), V3( b, c, z ), V3( a, c, z ) ) );")
    def save(self): self.p.write_bytes((b"\xef\xbb\xbf" if self.bom else b"") + self.s.encode("utf-8")); print(self.p.name, "done")


# ---- Grand Hotel: lobby, guest floor, roof terrace; both lifts
h = Script("dt_hotel.cs"); h.shafts(["(-199.38f, -194.42f, -213.45f, -211.4f, 43f, 80.5f)"])
i = h.s.index("\tvoid Lifts( float z, float x, bool sign )"); j = h.s.index("\t// ---- ground floor", i)
h.s = h.s[:i] + h.nl.join(["\tvoid Lifts( float z, float x, bool sign )", "\t{\t// heading over the lift doors on the wall at y -211.2, facing north; the lifts themselves are built by lifts.cs",
    "\t\tvar f = Fr( x + 2.4f, -211.2f, 0, 1 ); if ( sign ) Text( \"LIFTS\", At( f, 2.4f, .03f, z + 2.62f ), f.n, .13f, new Color( .35f, .22f, .1f ), \"Georgia\" );", "\t}",
    "\t{\t// roof house over the two lift shafts, beside the stair head",
    "\t\tbld = \"Hotel stair\"; (float, float, float, float)[] lo = { (.85f, 2.05f, R, R + 2.2f), (3.35f, 4.55f, R, R + 2.2f) }; Wall( Fr( -194.2f, -211.2f, 0, 1 ), 5.2f, R, top2, .2f, BRICKH, null, \"brickh\", \"brickh\", lo ); Wall( Fr( -194.2f, -213.8f, 1, 0 ), 2.6f, R, top2, 0, BRICKH, null, \"brickh\", \"brickh\" ); Wall( Fr( -199.4f, -213.8f, 0, -1 ), 5.2f, R, top2, 0, BRICKH, null, \"brickh\", \"brickh\" );",
    "\t\tB( \"base\" ); Top( BITUMEN, -199.4f, -194.2f, -213.8f, -211.2f, top2 + .05f ); B( \"linen\" ); Under( SMOOTH, -199.4f, -194.2f, -213.8f, -211.2f, top2 - .02f ); Coping( new Vector2[] { new( -199.4f, -211.2f ), new( -199.4f, -213.8f ), new( -194.2f, -213.8f ), new( -194.2f, -211.2f ) }, top2, \"lime\", PLASTER, .2f, .1f, true );",
    "\t}", "", ""]) + h.s[j:]
h.swap("(float, float, float, float)[] bo = { (11.6f - HW, 11.6f + HW, F, F + DH) };", "(float, float, float, float)[] bo = { (11.6f - HW, 11.6f + HW, F, F + DH), (4.65f, 5.85f, F, F + 2.2f), (7.15f, 8.35f, F, F + 2.2f) };")
h.swap(".Append( Dr( xi1 + 202f ) )", ".Append( Dr( xi1 + 202f ) ).Append( (xi1 + 195.05f, xi1 + 196.25f, G, G + 2.2f) ).Append( (xi1 + 197.55f, xi1 + 198.75f, G, G + 2.2f) )")
h.save()

# ---- National Bank tower, Kessler Tower, Sixty Market: one lift each, the other doors say that they are closed
f = Script("dt_finance.cs"); f.shafts(["(-305.13f, -302.87f, -217.95f, -215.9f, 43f, 94.2f)", "(-252.73f, -250.47f, -211.25f, -209.2f, 43f, 116.9f)", "(-299.33f, -297.07f, -264.95f, -262.9f, 43f, 68f)"])
f.swap('O( f, EMIT, c - .12f, c + .12f, 0, .065f, z + 2.44f, z + 2.52f, "F" );', 'O( f, EMIT, c - .12f, c + .12f, 0, .065f, z + 2.44f, z + 2.52f, "F" ); B( "black" ); O( f, PLAIN, c - .3f, c + .3f, .02f, .028f, z + 1.5f, z + 1.66f, "FTBLR" ); Text( "OUT OF SERVICE", At( f, c, .034f, z + 1.58f ), f.n, .045f, new Color( .95f, .9f, .75f ) );')
f.swap('LiftDoor( sf, 4.7f, z, "bronze", "gold" ); LiftDoor( sf, 6.9f', 'LiftDoor( sf, 6.9f')
f.swap('(dc - HW, dc + HW, z, z + DH) ); DoorC( cx0 + dc, cy0 + .125f, z, 90, MDOOR, MFRAME, -95, new Color( .55f, .5f, .45f ) );', '(dc - HW, dc + HW, z, z + DH), (4.1f, 5.3f, z, z + 2.2f) ); DoorC( cx0 + dc, cy0 + .125f, z, 90, MDOOR, MFRAME, -95, new Color( .55f, .5f, .45f ) );')
f.swap('new[] { 1.3f, 3.6f, 5.9f, 8.2f } ) LiftDoor', 'new[] { 1.3f, 5.9f, 8.2f } ) LiftDoor', 2)
f.swap('B( st ); O( Fr( cx1, cy1, 0, 1 ), m, 0, 9.5f, 0, 0, z0, z1, "F" );', 'B( st ); { var g = Fr( cx1, cy1, 0, 1 ); O( g, m, 0, 3f, 0, 0, z0, z1, "F" ); O( g, m, 4.2f, 9.5f, 0, 0, z0, z1, "F" ); if ( z0 < L1 ) O( g, m, 3f, 4.2f, 0, 0, z0 + 2.2f, z1, "F" ); else for ( int k = 0; k < 18; k++ ) O( g, m, 3f, 4.2f, 0, 0, L1 + k * H + 2.2f, k == 17 ? z1 : L1 + (k + 1) * H, "F" ); }')
f.swap('foreach ( float a in new[] { 5.2f, 7.6f } ) LiftDoor( sf, a, z, "dark", "round" );', 'LiftDoor( sf, 7.6f, z, "dark", "round" );')
f.swap('Wall( sf, 9.8f, z, z + h, .25f, k == 0 ? STONE : PLASTER, PLASTER, k == 0 ? "precast2" : "core", "core", (dc - HW, dc + HW, z + o, z + o + DH) );', 'var gaps = new List<(float, float, float, float)> { (dc - HW, dc + HW, z + o, z + o + DH) }; if ( k < 7 ) gaps.Add( (4.6f, 5.8f, z, z + 2.2f) ); Wall( sf, 9.8f, z, z + h, .25f, k == 0 ? STONE : PLASTER, PLASTER, k == 0 ? "precast2" : "core", "core", gaps.ToArray() );')
f.save()

# ---- warehouses: the goods lift shafts were open already; the painted gates and the standing car go
g = Script("dt_halls.cs")
a = g.s.index('B( "iron" ); foreach ( float h in new[] { .05f, 1.15f, 2.3f } ) if ( k > 0 ) OB( pw'); b = g.s.index('B( "yellow" ); OB( pw, METAL, 7.3f', a); g.s = g.s[:a] + g.s[b:]
a = g.s.index('\t\t\tif ( k == 0 ) { B( "base" ); OB( cf, OLDBOARDS, .2f'); b = g.s.index("\n", a) + 1; g.s = g.s[:a] + g.s[b:]
g.swap("// lift gates; the car stands at street level", "// lintel of the goods lift; car, gates and buttons are built by lifts.cs")
g.swap('if ( k == 0 ) SlabAt( -.1f, CW, S3 - .1f, S1, z, CONCR, "floor" );', 'if ( k == 0 ) SlabAt( -.1f, CW, S2 - .15f, S1, z, CONCR, "floor" );')
g.save()
