"""One-time edit, 30 Dec: airstrip rims as ribbons, surfaces 1.3 to 2 mm apart, hairlines at Surfside windows.
python edit_flicker_a.py        checks every place first and writes nothing if one is missing; originals go to backups/20261230_fixlist (existing copies are kept)."""
import shutil
import sys
from pathlib import Path

T = Path(__file__).resolve().parent
B = T.parent / "backups" / "20261230_fixlist"

PATCH_NEW = r'''// Ground surfaces draped on the terrain. Each Patch notes its shape here; Commit then lays the rims, clear of every plate of the area. rimStops: rectangles (frame metres) of solid floors where loose grit ends.
void Patch( string fin, string m, float x0, float x1, float y0, float y1, Func<float, float, float> edge, float lift = .05f, float c = 1.25f )
{
	float E( float x, float y ) => edge( x, y ) + (Noise( x / 5 + 31, y / 5 + 17 ) - .5f) * 2.4f + (Noise( x / 1.9f, y / 1.9f ) - .5f) * .8f; float Z( float x, float y, float e ) { var w = W( V( x, y, 0 ) ); float top = Ground( w.x, w.y ); foreach ( var (a, b) in new[] { (.7f, 0f), (-.7f, 0f), (0f, .7f), (0f, -.7f), (.9f, .9f), (-.9f, .9f), (.9f, -.9f), (-.9f, -.9f) } ) top = MathF.Max( top, Ground( w.x + a, w.y + b ) ); return top - origin.z - .14f + (.14f + lift) * Smooth( -1.2f, 1.2f, e ); }
	int nx = (int)MathF.Ceiling( (x1 - x0) / c - .001f ), ny = (int)MathF.Ceiling( (y1 - y0) / c - .001f ); var es = new float[nx + 1, ny + 1]; var zs = new float[nx + 1, ny + 1];
	for ( int i = 0; i <= nx; i++ ) for ( int j = 0; j <= ny; j++ ) { es[i, j] = E( x0 + i * c, y0 + j * c ); zs[i, j] = Z( x0 + i * c, y0 + j * c, es[i, j] ); }
	bool Laid( int i, int j ) => i >= 0 && j >= 0 && i < nx && j < ny && !(es[i, j] < -2 && es[i + 1, j] < -2 && es[i, j + 1] < -2 && es[i + 1, j + 1] < -2);
	On( fin, () => { for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) { if ( !Laid( i, j ) ) continue; float x = x0 + i * c, y = y0 + j * c; Quad( m, V( x, y, zs[i, j] ), V( x + c, y, zs[i + 1, j] ), V( x + c, y + c, zs[i + 1, j + 1] ), V( x, y + c, zs[i, j + 1] ) ); } } );
	// height of the drawn plate, whichever way its squares are split
	float Plate( float x, float y )
	{
		int i = (int)MathF.Floor( (x - x0) / c ), j = (int)MathF.Floor( (y - y0) / c ); if ( !Laid( i, j ) ) return -99; float u = (x - x0) / c - i, v = (y - y0) / c - j, p = zs[i, j], q = zs[i + 1, j], r = zs[i + 1, j + 1], s = zs[i, j + 1];
		return MathF.Max( v <= u ? p + (q - p) * u + (r - q) * v : p + (r - s) * u + (s - p) * v, u + v <= 1 ? p + (q - p) * u + (s - p) * v : r + (s - r) * (1 - u) + (q - r) * (1 - v) );
	}
	float cut = -1.2f; while ( cut < 1.2f && (.14f + lift) * Smooth( -1.2f, 1.2f, cut ) < .14f ) cut += .02f;   // here the plate comes out of the ground
	int me = groundPlates.Count; groundPlates.Add( (E, cut, Plate) );
	// the rim fades out in loose grit on both sides of that line
	rimJobs.Add( () => { foreach ( var line in Contours( x0 - 1, x1 + 1, y0 - 1, y1 + 1, E, cut ) ) Ribbon( fin == "turf" ? "litterT" : "litter", line, true, new[] { (1.5f, 0f), (.8f, .36f), (.25f, .74f), (-.1f, .86f), (-.5f, .7f), (-1f, .34f), (-1.6f, 0f) }, ( x, y ) => GroundTop( x, y, .6f ) + .035f + me * .008f,
		( x, y ) => rimStops.Any( q => x > q.x0 && x < q.x1 && y > q.y0 && y < q.y1 ) || groundPlates.Skip( me + 1 ).Any( q => q.edge( x, y ) > q.cut + 1 ) ); } );
}
// Highest of the ground (looked at up to "reach" around, because the drawn terrain is coarser than the measured one) and the plates laid so far, in frame metres.
float GroundTop( float x, float y, float reach )
{
	var w = W( V( x, y, 0 ) ); float top = Ground( w.x, w.y ); if ( reach > 0 ) foreach ( var (a, b) in new[] { (reach, 0f), (-reach, 0f), (0f, reach), (0f, -reach) } ) top = MathF.Max( top, Ground( w.x + a, w.y + b ) );
	top -= origin.z; foreach ( var q in groundPlates ) top = MathF.Max( top, q.z( x, y ) ); return top;
}
// Closed lines where f passes "level", the higher side on the left, evenly spaced and rounded off.
List<List<Vector2>> Contours( float x0, float x1, float y0, float y1, Func<float, float, float> f, float level )
{
	const float s = .5f; int nx = (int)MathF.Ceiling( (x1 - x0) / s ), ny = (int)MathF.Ceiling( (y1 - y0) / s ); var e = new float[nx + 1, ny + 1]; for ( int i = 0; i <= nx; i++ ) for ( int j = 0; j <= ny; j++ ) e[i, j] = f( x0 + i * s, y0 + j * s ) - level;
	var next = new Dictionary<(int i, int j, int d), (int i, int j, int d)>(); var found = new List<List<Vector2>>();
	for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ )
	{
		var q = new[] { e[i, j], e[i + 1, j], e[i + 1, j + 1], e[i, j + 1] }; var side = new (int i, int j, int d)[] { (i, j, 0), (i + 1, j, 1), (i, j + 1, 0), (i, j, 1) };
		for ( int a = 0; a < 4; a++ ) if ( q[a] > 0 && q[(a + 1) % 4] <= 0 ) for ( int b = 1; b < 4; b++ ) { int g = (a + b) % 4; if ( q[g] <= 0 && q[(g + 1) % 4] > 0 ) { next[side[a]] = side[g]; break; } }
	}
	Vector2 At2( (int i, int j, int d) k ) { float a = e[k.i, k.j], b = k.d == 0 ? e[k.i + 1, k.j] : e[k.i, k.j + 1], t = a / (a - b); return new Vector2( x0 + (k.i + (k.d == 0 ? t : 0)) * s, y0 + (k.j + (k.d == 1 ? t : 0)) * s ); }
	while ( next.Count > 0 )
	{
		cancellationToken.ThrowIfCancellationRequested(); var k = next.Keys.First(); var raw = new List<Vector2>(); while ( next.Remove( k, out var to ) ) { raw.Add( At2( k ) ); k = to; }
		float len = 0; for ( int i = 0; i < raw.Count; i++ ) len += (raw[(i + 1) % raw.Count] - raw[i]).Length; if ( len < 3 ) continue;
		int n = Math.Max( 8, (int)MathF.Round( len / .7f ) ); var l = new List<Vector2>(); float at = 0; int m = 0; for ( int i = 0; i < n; i++ ) { float want = len * i / n; while ( m < raw.Count - 1 && at + (raw[m + 1] - raw[m]).Length < want ) { at += (raw[m + 1] - raw[m]).Length; m++; } var d = raw[(m + 1) % raw.Count] - raw[m]; l.Add( raw[m] + d * Math.Clamp( (want - at) / MathF.Max( .0001f, d.Length ), 0, 1 ) ); }
		for ( int pass = 0; pass < 3; pass++ ) { var c = l.ToArray(); for ( int i = 0; i < n; i++ ) l[i] = (c[(i + n - 1) % n] + c[i] * 2 + c[(i + 1) % n]) / 4; } found.Add( l );
	}
	return found;
}
// Strip of loose grit or worn earth along a line. rows run from its right to its left side: (metres to the right, density 0 to 1). The texture follows the line, so that nothing is stretched into stripes.
void Ribbon( string fin, List<Vector2> l, bool closed, (float o, float v)[] rows, Func<float, float, float> z, Func<float, float, bool> skip )
{
	int n = l.Count, last = closed ? n : n - 1; var run = new float[last + 1]; for ( int i = 1; i <= last; i++ ) run[i] = run[i - 1] + (l[i % n] - l[i - 1]).Length; if ( run[last] < .1f ) return; float per = closed ? MathF.Max( 1, MathF.Round( run[last] / 2 ) ) / run[last] : .5f;
	var p = new Vector3[last + 1, rows.Length]; var t = new Vector2[last + 1, rows.Length];
	for ( int i = 0; i <= last; i++ )
	{
		var a = l[closed ? (i + n - 1) % n : Math.Max( i - 1, 0 )]; var b = l[closed ? (i + 1) % n : Math.Min( i + 1, n - 1 )]; var d = (b - a).Normal;
		for ( int r = 0; r < rows.Length; r++ ) { var q = l[i % n] + new Vector2( d.y, -d.x ) * rows[r].o; p[i, r] = V( q.x, q.y, z( q.x, q.y ) ); t[i, r] = new Vector2( run[i] * per, .04f + .9f * Math.Clamp( rows[r].v * (.8f + .4f * Noise( q.x / 1.4f + 60, q.y / 1.4f + 60 )), 0, 1 ) ); }
	}
	On( fin, () => { for ( int i = 0; i < last; i++ ) for ( int r = 0; r + 1 < rows.Length; r++ )
	{
		var c = new[] { (i, r), (i + 1, r), (i + 1, r + 1), (i, r + 1) };
		foreach ( var k in new[] { new[] { 0, 1, 2 }, new[] { 0, 2, 3 } } ) { var g = k.Select( q => p[c[q].Item1, c[q].Item2] ).ToArray(); if ( Vector3.Cross( g[1] - g[0], g[2] - g[0] ).z < .002f ) continue; var mid = (g[0] + g[1] + g[2]) / 3; if ( skip( mid.x, mid.y ) ) continue; Face( LITTER, g, k.Select( q => t[c[q].Item1, c[q].Item2] ).ToArray() ); }   // inside a tight bend the strip folds over: left out
	} } );
}
'''

STRIP_OLD_A = '''Patch( "turf", GRASS, -46, 48, -38, -18, ( x, y ) => MathF.Min( MathF.Min( x + 43.5f, 45 - x ), 7.2f - MathF.Abs( y + 28 ) ) + .8f, .04f ); Patch( "ground", GRAVEL, 10, 42, -24, 0, ( x, y ) => MathF.Min( MathF.Min( x - 15, 35 - x ), MathF.Min( y + 22.2f, -1.4f - y ) ), .05f );'''
STRIP_NEW_A = '''// the turf runs on under the gravel of the hangar yard, so that their two rims do not lie on each other
	Patch( "turf", GRASS, -46, 48, -38, -14, ( x, y ) => MathF.Max( MathF.Min( MathF.Min( x + 43.5f, 45 - x ), 7.2f - MathF.Abs( y + 28 ) ) + .8f, MathF.Min( MathF.Min( x - 17.5f, 32.5f - x ), MathF.Min( y + 28, -17.6f - y ) ) ), .04f ); Patch( "ground", GRAVEL, 10, 42, -24, 0, ( x, y ) => MathF.Min( MathF.Min( x - 15, 35 - x ), MathF.Min( y + 22.2f, -1.4f - y ) ), .065f );
	rimStops.Add( (18, 32, -3.5f, -1.2f) ); rimStops.Add( (15.5f, 34.5f, -1.2f, 13.4f) );   // apron and floor of the hangar
	// two lines worn thin by wheels, patchy, along the middle of the strip
	foreach ( float o in new[] { -1.3f, 1.3f } ) Ribbon( "worn", Enumerable.Range( 0, 83 ).Select( i => new Vector2( -40 + i, -28 + o + (Noise( i / 7f, 50 ) - .5f) * 1.1f ) ).ToList(), false, new[] { (1f, 0f), (.45f, .5f), (0f, .62f), (-.45f, .5f), (-1f, 0f) }, ( x, y ) => GroundTop( x, y, 0 ) + .02f, ( x, y ) => false );'''

SKID_OLD = '''On( "dark", () => { foreach ( float o in new[] { -1.1f, 1.1f } ) for ( int i = 0; i < 14; i++ ) { Vector3 P( float t ) { float x = -6 + t * 29, y = -28 + o + MathF.Pow( MathF.Max( 0, t - .45f ) / .55f, 2 ) * 21; return V( x, y, GL( x, y ) + .075f ); } var a = P( i / 14f ); var b = P( (i + 1) / 14f ); if ( Hash( i, 61 ) < .15f ) continue;'''
SKID_NEW = '''On( "skid", () => { foreach ( float o in new[] { -1.1f, 1.1f } ) for ( int i = 0; i < 28; i++ ) { Vector3 P( float t ) { float x = -6 + t * 29, y = -28 + o + MathF.Pow( MathF.Max( 0, t - .45f ) / .55f, 2 ) * 21; return V( x, y, GroundTop( x, y, 0 ) + .028f ); } var a = P( i / 28f ); var b = P( (i + 1) / 28f ); if ( Hash( i / 2, 61 ) < .15f ) continue;'''

UP6 = ".Select( v => v + Vector3.Up * .006f ).ToArray();"
EDGE_OLD = "void Edge( Vector3 p, Vector3 q, Vector3 r, Vector3 s ) { var f = new[] { p, q, r, s };"
CAP_OLD = "var f = new[] { p, q, q + e, p + e };"
WAY = [(EDGE_OLD, EDGE_OLD[:-1] + UP6), (CAP_OLD, CAP_OLD[:-1] + UP6)]

EDITS = {
    "secrets.cs": [
        ("""["wire"] = (new( .07f, .07f, .07f ), false, 0, false),""", """["wire"] = (new( .07f, .07f, .07f ), false, 0, false), ["skid"] = (new( .12f, .12f, .13f ), false, 0, false), ["worn"] = (new( .98f, 1f, .92f ), false, 0, false),"""),
        ("""["litterT"] = (new( .40f, .74f, .52f ), false, 0, false)""", """["litterT"] = (new( .47f, .68f, .36f ), false, 0, false)"""),
        ("""var bins = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
""", """var bins = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
var groundPlates = new List<(Func<float, float, float> edge, float cut, Func<float, float, float> z)>(); var rimJobs = new List<Action>(); var rimStops = new List<(float x0, float x1, float y0, float y1)>();   // see Patch
"""),
        ("""void Commit( GameObject parent )
{
""", """void Commit( GameObject parent )
{
	foreach ( var job in rimJobs ) job(); rimJobs.Clear(); groundPlates.Clear(); rimStops.Clear();
"""),
        (STRIP_OLD_A, STRIP_NEW_A),
        (SKID_OLD, SKID_NEW),
    ],
    "camp.cs": [
        ("P( i, k * (Hw( i, k ) - .02f) ) };", "P( i, k * (Hw( i, k ) - .02f) ) }" + UP6),
        ("var f = new[] { E( a, -.02f ), E( b, -.02f ), E( b, fade ), E( a, fade ) };", "var f = new[] { E( a, -.02f ), E( b, -.02f ), E( b, fade ), E( a, fade ) }" + UP6),
        ("var q = new[] { P( i, 1, fade ), P( i + 1, 1, fade ), P( i + 1, 1, -.02f ), P( i, 1, -.02f ) };", "var q = new[] { P( i, 1, fade ), P( i + 1, 1, fade ), P( i + 1, 1, -.02f ), P( i, 1, -.02f ) }" + UP6),
    ],
    "rural.cs": WAY,
    "village.cs": WAY,
    "beach.cs": WAY,
    "cove.cs": [("OB( FrS( s, e, a, b ), WOODA, 0, b - a, -.08f, 0, lo, z - .03f );", "OB( FrS( s, e, a, b ), WOODA, 0, b - a, -.08f, 0, lo, z - .036f );")],
    "secrets_more.cs": [
        ("Rm( 879.62f, -797.08f, 883.4f, -790.32f, F + .002f,", "Rm( 879.62f, -797.08f, 883.4f, -790.32f, F + .005f,"),
        ("Rm( X0, Y0 + .12f, X1 - .12f, Y1 - .12f, zf + .002f,", "Rm( X0, Y0 + .12f, X1 - .12f, Y1 - .12f, zf + .005f,"),
        ("X1 - .12f, X1, zf + .003f, zf + 2.1f, \"carpet\" );", "X1 - .12f, X1, zf + .005f, zf + 2.1f, \"carpet\" );"),
    ],
    "dt_civic.cs": [("OB5( st, PLAIN, -8.4f, 8.4f, d + .012f, z + .11f, z + .152f );", "OB5( st, PLAIN, -8.4f, 8.4f, d + .012f, z + .11f, z + .155f );")],
    "industrial.cs": [
        ("Slab( ASPH, 344, -62.0f, 427, -60.9f, G + .008f ); Slab( ASPH, 392f, -42.4f, 393.1f, -2f, G + .008f );", "Slab( ASPH, 344, -62.0f, 427, -60.9f, G + .0112f ); Slab( ASPH, 392f, -42.4f, 393.1f, -2f, G + .0112f );"),
        ("""	float z = G + .0135f; void D( string m, float x, float y, float w, float l, float yaw ) { z += .00012f;""", """	float z = G + .0265f; void D( string m, float x, float y, float w, float l, float yaw ) { z += .00006f;"""),
        ("int n = 12; z += .00012f;", "int n = 12; z += .00006f;"),
    ],
    "works_east.cs": [("float z = G + .0135f; void D( string m,", "float z = G + .0215f; void D( string m,")],
    "waterfront.cs": [(
        "Face( ASP, new[] { V( 409.9f, -857.25f, 12.288f ), V( 416.5f, -857.25f, 12.288f ), V( 416.5f, -854.6f, 12.288f ), V( 414.6f, -851.9f, 12.288f ), V( 411.25f, -848f, 12.288f ), V( 410.6f, -849f, 12.288f ) } )",
        "Face( ASP, new[] { V( 409.9f, -857.25f, 12.282f ), V( 416.5f, -857.25f, 12.282f ), V( 416.5f, -854.6f, 12.282f ), V( 414.6f, -851.9f, 12.282f ), V( 411.25f, -848f, 12.282f ), V( 410.6f, -849f, 12.282f ) } )")],
    "badlands.cs": [(
        "low = MathF.Min( MathF.Min( e00, e10 ), MathF.Min( e11, e01 ) ); if ( top < -1.3f || low > .6f ) continue;",
        "low = MathF.Min( MathF.Min( e00, e10 ), MathF.Min( e11, e01 ) ); if ( top < -1.3f || low > .6f || x + .5f < -928 && MathF.Abs( y + 784.5f ) < 13 ) continue;   // no grit on the hangar's ramp")],
    "dt_streets.cs": [
        ("(float.IsNaN( z ) ? e.ez : MathF.Max( z, e.ez )) + .008f ); } Up( WALK, Gu(", "(float.IsNaN( z ) ? e.ez : MathF.Max( z, e.ez )) + .013f ); } Up( WALK, Gu("),
        ("var sd = new Vector3( -e.y, e.x, 0 ).Normal * .007f; var up = Vector3.Up * .005f; Up( PLAIN, p - sd + up,", "var sd = new Vector3( -e.y, e.x, 0 ).Normal * .007f; var up = Vector3.Up * .011f; Up( PLAIN, p - sd + up,"),
        ("if ( e.Length < .4f ) continue; var up = Vector3.Up * .005f; B( \"joint\" ); void J(", "if ( e.Length < .4f ) continue; var up = Vector3.Up * .011f; B( \"joint\" ); void J("),
        ("var lf = Vector3.Up * .0025f; B( \"slab\" );", "var lf = Vector3.Up * .0055f; B( \"slab\" );"),
        ("B( \"iron\" ); Up( METAL, Disc( .35f, .009f ) );", "B( \"iron\" ); Up( METAL, Disc( .35f, .0115f ) );"),
        ("Mark( p, d, PLAIN, .011f, (o - .012f, -.24f)", "Mark( p, d, PLAIN, .017f, (o - .012f, -.24f)"),
    ],
    "surfside.cs": [(
        """Quad( PLAST, P( s0, z0, .001f ), P( s0, z0, -wall ), P( s0, z1, -wall ), P( s0, z1, .001f ) ); Quad( PLAST, P( s1, z0, -wall ), P( s1, z0, .001f ), P( s1, z1, .001f ), P( s1, z1, -wall ) ); Quad( PLAST, P( s0, z0, .001f ), P( s1, z0, .001f ), P( s1, z0, -wall ), P( s0, z0, -wall ) ); Quad( PLAST, P( s1, z1, .001f ), P( s0, z1, .001f ), P( s0, z1, -wall ), P( s1, z1, -wall ) );""",
        """float wi = wall + .004f; // the reveal passes the room lining by 4 mm: two edges that only meet leave a hairline of daylight
	Quad( PLAST, P( s0, z0, .001f ), P( s0, z0, -wi ), P( s0, z1, -wi ), P( s0, z1, .001f ) ); Quad( PLAST, P( s1, z0, -wi ), P( s1, z0, .001f ), P( s1, z1, .001f ), P( s1, z1, -wi ) ); Quad( PLAST, P( s0, z0, .001f ), P( s1, z0, .001f ), P( s1, z0, -wi ), P( s0, z0, -wi ) ); Quad( PLAST, P( s1, z1, .001f ), P( s0, z1, .001f ), P( s0, z1, -wi ), P( s1, z1, -wi ) );""")],
}


def load(name):
    raw = (T / name).read_bytes(); s = raw.decode("utf-8-sig"); nl = "\r\n" if "\r\n" in s else "\n"; return raw, s.replace("\r\n", "\n"), nl


def change(name, s):
    for a, b in EDITS[name]:
        if s.count(a) != 1: sys.exit(f"{name}: found {s.count(a)} times: {a[:90]}")
        s = s.replace(a, b)
    if name == "secrets.cs":
        a = s.index("// Surface patch draped on the terrain; edge(x, y)"); b = s.index("float GL( float x, float y ) {"); s = s[:a] + PATCH_NEW + s[b:]
    return s


for name in EDITS: change(name, load(name)[1])
if "check" in sys.argv: sys.exit("all places found, nothing written")
B.mkdir(exist_ok=True)
for name in EDITS:
    raw, s, nl = load(name); out = change(name, s)
    if not (B / name).exists(): shutil.copyfile(T / name, B / name)
    (T / name).write_bytes((b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + out.replace("\n", nl).encode("utf-8")); print(name, len(EDITS[name]), "ok")
