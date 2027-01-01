"""One-time edit, 30 Dec: fire escapes in dt_apartments.cs that a player can climb; picket edges (surfside.cs); closed eaves (industrial2.cs); clear wording for routes without a door (sec_walk.cs).
python edit_escapes.py [check]     Originals in backups/20261230_escapes."""
import shutil, sys
from pathlib import Path
T = Path(__file__).resolve().parent; B = T.parent / "backups" / "20261230_escapes"

NEW = r'''// Fire escape for players 0.81 m wide: a walkway along the wall and a stair lane outside it, both 0.97 m clear or more. Every flight goes from the start end (s = 0) to the far end;
// there you step into the walkway, go back and take the next one. The lane is open over the whole flight, so the head room is 2.1 m and more everywhere.
// zs: levels of the platforms; ground: level of the street; dir 1: flights rise towards a1, -1 towards a0; roof: level of the roof behind a last platform on top of the roof wall (0 = none), t: thickness of that wall.
const float ELAND = 1.1f, EMID = 1.16f, EOUT = 2.2f;
void FireEscape( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float[] zs, float ground, int dir, float roof = 0, float t = .45f )
{
	B( "black" ); float len = a1 - a0, run = len - 2 * ELAND; float S( float s ) => dir > 0 ? a0 + s : a1 - s; Vector3 E( float s, float d, float z ) => At( f, S( s ), d, z );
	void Box3( string sides, float s0, float s1, float d0, float d1, float z0, float z1 ) => OM( f, METAL, sides, MathF.Min( S( s0 ), S( s1 ) ), MathF.Max( S( s0 ), S( s1 ) ), d0, d1, z0, z1 );
	void Grate( float s0, float s1, float d0, float d1, float z ) { int n = (int)MathF.Round( (d1 - d0) / .1f ); float p = (d1 - d0) / n; for ( int i = 0; i < n; i++ ) Box3( "TDFB", s0, s1, d0 + i * p + .012f, d0 + (i + 1) * p - .012f, z - .03f, z ); int c = Math.Max( 1, (int)MathF.Round( (s1 - s0) / 1.05f ) ); for ( int i = 0; i <= c; i++ ) { float s = s0 + .02f + (s1 - s0 - .04f) * i / c; Box3( "DLR", s - .02f, s + .02f, d0, d1, z - .09f, z - .03f ); } }
	void Stair( float s0, float z0, float s1, float z1, int n )
	{	// n risers; the last one is the platform itself
		float g = (s1 - s0) / (n - 1), r = (z1 - z0) / n; for ( int i = 1; i < n; i++ ) Box3( "TDLR", s0 + (i - 1) * g - .015f, s0 + i * g + .015f, EMID + .025f, EOUT - .045f, z0 + i * r - .03f, z0 + i * r );
		foreach ( float d in new[] { EMID + .018f, EOUT - .038f } )
		{
			var p = E( s0 - .02f, d, z0 + r * .55f ); var q = E( s1, d, z1 - r * .62f ); Bar( METAL, p, q, .014f, .2f ); var up = Vector3.Up * .95f; Bar( METAL, p + up, q + up, .035f, .035f ); Bar( METAL, p + up * .55f, q + up * .55f, .014f, .03f );
			int posts = 5; for ( int i = 0; i <= posts; i++ ) { var c = Vector3.Lerp( p, q, i / (float)posts ); Bar( METAL, c, c + up, .025f, .025f ); }
		}
	}
	var all = roof > 0 ? zs.Append( zs[^1] ).ToArray() : zs;
	for ( int k = 0; k < zs.Length; k++ )
	{
		float z = zs[k]; bool last = k == zs.Length - 1, onWall = last && roof > 0;
		Grate( 0, len, .03f, EMID, z ); Grate( 0, ELAND, EMID, EOUT - .02f, z ); Grate( len - ELAND, len, EMID, EOUT - .02f, z );
		Box3( "FBTDLR", 0, len, EOUT - .03f, EOUT, z - .17f, z ); Box3( "FBTD", ELAND, len - ELAND, EMID - .02f, EMID, z - .17f, z ); Box3( "FBD", 0, len, .0f, .03f, z - .17f, z ); foreach ( float s in new[] { 0f, len - .03f } ) Box3( "LRTD", s, s + .03f, .03f, EOUT - .03f, z - .17f, z - .001f ); foreach ( float s in new[] { ELAND, len - ELAND - .03f } ) Box3( "LRD", s, s + .03f, EMID, EOUT - .03f, z - .17f, z - .031f );
		foreach ( float s in new[] { .06f, len / 3, len * 2 / 3, len - .06f } ) { Bar( METAL, E( s, .02f, z - 1.15f ), E( s, s > 1 && s < len - 1 ? EMID - .03f : EOUT - .1f, z - .16f ), .05f, .05f ); Box3( "FTDLR", s - .05f, s + .05f, 0, .02f, z - 1.3f, z - 1f ); }
		Rail( E( .02f, EOUT - .015f, z ), E( len - .02f, EOUT - .015f, z ), 1.05f, .16f, true ); foreach ( float s in new[] { .015f, len - .015f } ) Rail( E( s, .05f, z ), E( s, EOUT - .02f, z ), 1.05f, .16f, true );
		Rail( E( ELAND + .02f, EMID - .01f, z ), E( len - ELAND, EMID - .01f, z ), 1.05f, .16f, true ); if ( last ) Rail( E( ELAND + .015f, EMID, z ), E( ELAND + .015f, EOUT - .03f, z ), 1.05f, .16f, true );
		if ( k > 0 ) Stair( ELAND, zs[k - 1], len - ELAND, z, (int)MathF.Ceiling( (z - zs[k - 1]) / .242f ) );
		if ( onWall )
		{	// over the roof wall and down to the roof
			float m = len / 2, w = .55f; foreach ( var (p, q) in new[] { (0f, m - w), (m + w, len) } ) Rail( E( p + .015f, .04f, z ), E( q - .015f, .04f, z ), 1.05f, .16f, true ); int n = (int)MathF.Ceiling( (z - roof) / .242f ); float r = (z - roof) / n, d0 = -t - .1f; Box3( "FBTDLR", m - w, m + w, d0, .03f, z - .035f, z );
			for ( int i = 1; i < n; i++ ) Box3( "TDFB", m - w, m + w, d0 - i * .27f - .015f, d0 - (i - 1) * .27f + .015f, z - i * r - .03f, z - i * r ); foreach ( float s in new[] { m - w - .01f, m + w + .01f } ) { var p = E( s, d0, z - r * .5f ); var q = E( s, d0 - (n - 1) * .27f, roof + r * .4f ); Bar( METAL, p, q, .014f, .2f ); Bar( METAL, p + Vector3.Up * .95f, q + Vector3.Up * .95f, .035f, .035f ); foreach ( var c in new[] { p, q } ) Bar( METAL, c, c + Vector3.Up * .95f, .025f, .025f ); Rail( E( s, 0, z ), E( s, d0, z ), .98f, .2f ); }
		}
	}
	int steps = (int)MathF.Ceiling( (zs[0] - ground) / .248f ); float foot = len - ELAND - (steps - 1) * .205f; Stair( foot, ground, len - ELAND, zs[0], steps ); Box3( "FTBLR", foot - .12f, foot + .2f, EMID, EOUT - .02f, ground - .1f, ground + .012f );
}
'''


def load(n): raw = (T / n).read_bytes(); s = raw.decode("utf-8-sig"); nl = "\r\n" if "\r\n" in s else "\n"; return raw, s.replace("\r\n", "\n"), nl


E = {
    "dt_apartments.cs": [
        ("FireEscape( f0, 3.75f, 7.85f, Enumerable.Range( 1, n - 1 ).Select( k => zf[k] + .62f ).ToArray() );", "FireEscape( f0, 3.2f, 8.9f, Enumerable.Range( 1, n - 1 ).Select( k => zf[k] + .62f ).ToArray(), 43.15f, -1 );"),
        ("FireEscape( fe, 5.5f, 11.5f, new[] { zf[1] + .7f, zf[2] + .7f, zf[3] + .7f, zf[4] + .7f } );", "part = \"fe\"; FireEscape( fe, 5.3f, 11.6f, new[] { zf[1] + .7f, zf[2] + .7f, zf[3] + .7f, zf[4] + .7f, Pz + .17f }, 43.07f, 1, R, T ); part = \"x2\";"),
        ("Rail( V3( 3.15f, -2.1f, 43.33f ), V3( W - .1f, -2.1f, 43.33f ), .85f, .15f );", "foreach ( var (ra, rb) in fire ? new[] { (3.15f, 8.7f), (10.1f, W - .1f) } : new[] { (3.15f, W - .1f) } ) Rail( V3( ra, -2.1f, 43.33f ), V3( rb, -2.1f, 43.33f ), .85f, .15f );   // gap at the foot of the fire escape"),
    ],
    "surfside.cs": [
        ("Quad( PAINTW, o - s - Vector3.Up * .05f, o + s - Vector3.Up * .05f, o + s + Vector3.Up * .95f, o - s + Vector3.Up * .95f ); }", "Quad( PAINTW, o - s - Vector3.Up * .05f, o + s - Vector3.Up * .05f, o + s + Vector3.Up * .95f, o - s + Vector3.Up * .95f ); var w = n * (k * .024f); Quad( PAINTW, o + s - Vector3.Up * .05f, o + s - w * 2 - Vector3.Up * .05f, o + s - w * 2 + Vector3.Up * .95f, o + s + Vector3.Up * .95f ); if ( k > 0 ) Quad( PAINTW, o - s + Vector3.Up * .95f, o + s + Vector3.Up * .95f, o + s - w * 2 + Vector3.Up * .95f, o - s - w * 2 + Vector3.Up * .95f ); }   // edges and top, or one looks through between the two faces"),
    ],
    "industrial2.cs": [
        ("In( \"Hall roof\", () => { foreach ( var g in up ) Face( MP, g ); } );", "In( \"Hall roof\", () => { foreach ( var g in up ) { Face( MP, g ); var (e0, e1) = s > 0 ? (g[3], g[2]) : (g[0], g[1]); var dn = Vector3.Up * .012f; if ( s > 0 ) Quad( MP, e1 - dn, e0 - dn, e0, e1 ); else Quad( MP, e0 - dn, e1 - dn, e1, e0 ); } } );   // with the edge at the eaves"),
    ],
    "sec_walk.cs": [
        ("res.Add( $\"{name}: open {(there ?? \"ok\")} / back {(home ?? \"ok\")} / shut {(shut is null ? \"NOT STOPPED\"", "bool door = r.GetProperty( \"leaves\" ).GetArrayLength() > 0; res.Add( $\"{name}: open {(there ?? \"ok\")} / back {(home ?? \"ok\")} / shut {(!door ? \"open way, no door\" : shut is null ? \"NOT STOPPED\""),
    ],
}
out = {}
for n, pairs in E.items():
    raw, s, nl = load(n)
    for a, b in pairs:
        if s.count(a) != 1: sys.exit(f"{n}: found {s.count(a)} times: {a[:90]}")
        s = s.replace(a, b)
    if n == "dt_apartments.cs":
        a = s.index("void FireEscape( ("); b = s.index("void Parapet( float W", a); s = s[:a] + NEW + s[b:]
    out[n] = (b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + s.replace("\n", nl).encode("utf-8")
if "check" in sys.argv: sys.exit("all places found, nothing written")
B.mkdir(parents=True, exist_ok=True)
for n, b in out.items():
    if not (B / n).exists(): shutil.copyfile(T / n, B / n)
    (T / n).write_bytes(b); print(n, "ok")
