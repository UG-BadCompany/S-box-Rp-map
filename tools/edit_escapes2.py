"""One-time edit, 30 Dec: the wide fire escape of dt_apartments.cs for Calloway Yard (dt_halls.cs, three) and 214 Foundry (downtown.cs), street trees kept off all fire escapes (dt_streets.cs), escape_walk.cs for all eight.
python edit_escapes2.py [check]     Originals in backups/20261230_escapes2."""
import shutil, sys
from pathlib import Path
T = Path(__file__).resolve().parent; B = T.parent / "backups" / "20261230_escapes2"


def load(n): raw = (T / n).read_bytes(); s = raw.decode("utf-8-sig"); return raw, s.replace("\r\n", "\n"), "\r\n" if "\r\n" in s else "\n"
def once(s, a, what):
    if s.count(a) != 1: sys.exit(f"{what}: found {s.count(a)} times: {a[:90]}")
    return s.index(a)
def cut(s, a, b, new, what): i = once(s, a, what); j = s.index(b, i); return s[:i] + new + s[j:]


apart = load("dt_apartments.cs")[1]; i = once(apart, "// Fire escape for players 0.81 m wide", "dt_apartments.cs"); fn = apart[i:apart.index("void Parapet( float W", i)]
# these two scripts have no OM: it goes inside the function
OM = '''	void OM( (Vector3 o, Vector3 u, Vector3 n) f, string m, string sides, float p0, float p1, float d0, float d1, float z0, float z1 )
	{
		foreach ( char c in sides ) switch ( c )
		{
			case 'F': FQ( f, m, V3( p0, d1, z0 ), V3( p1, d1, z0 ), V3( p1, d1, z1 ), V3( p0, d1, z1 ) ); break; case 'B': FQ( f, m, V3( p1, d0, z0 ), V3( p0, d0, z0 ), V3( p0, d0, z1 ), V3( p1, d0, z1 ) ); break;
			case 'R': FQ( f, m, V3( p1, d1, z0 ), V3( p1, d0, z0 ), V3( p1, d0, z1 ), V3( p1, d1, z1 ) ); break; case 'L': FQ( f, m, V3( p0, d0, z0 ), V3( p0, d1, z0 ), V3( p0, d1, z1 ), V3( p0, d0, z1 ) ); break;
			case 'T': FQ( f, m, V3( p0, d1, z1 ), V3( p1, d1, z1 ), V3( p1, d0, z1 ), V3( p0, d0, z1 ) ); break; case 'D': FQ( f, m, V3( p0, d0, z0 ), V3( p1, d0, z0 ), V3( p1, d1, z0 ), V3( p0, d1, z0 ) ); break;
		}
	}
'''
head = 'float t = .45f )\n{\n'; once(fn, head, "function"); fn = fn.replace(head, head + OM); once(fn, 'B( "black" );', "function")
out = {}

raw, s, nl = load("dt_halls.cs")
s = cut(s, "void FireEscape( ", "void Tank( float x, float y, float z )", fn.replace('B( "black" );', 'B( "iron" );'), "dt_halls.cs")
s = cut(s, 'FireEscape( Fr( -319.9f, .5f, -1, 0 ), 39f / 9 * 6.5f, 5 );', "\n", '''// each lowest flight starts beside a window or between two shop fronts, clear of every door; all end on the roof
	void Escape( (Vector3 o, Vector3 u, Vector3 n) f, float a0, int n ) => FireEscape( f, a0, a0 + 6.4f, Enumerable.Range( 1, n - 1 ).Select( k => FL( k ) + .75f ).Append( FL( n ) + 1.22f ).ToArray(), 43.15f, 1, FL( n ), .35f );
	Escape( Fr( -319.9f, .5f, -1, 0 ), 28.5f, 5 ); Escape( Fr( -237.5f, -80.5f, 1, 0 ), 29.3f, 3 ); Escape( Fr( -289.9f, -80.5f, 1, 0 ), 12.6f, 4 );''', "dt_halls.cs")
out["dt_halls.cs"] = (raw, s, nl)

raw, s, nl = load("downtown.cs")
i = once(s, "void Rail( Vector3 a, Vector3 b,", "downtown.cs"); s = s[:i] + fn + s[i:]
i = once(s, "float fx0 = 5.3f, fx1 = 9.7f;", "downtown.cs"); i = s.rindex("\n", 0, i) + 1; j = s.index("Downpipe( north, .7f, 43.1f, 57.1f );", i); j = s.rindex("\n", 0, j) + 1; old = s[i:j]
if old.count("\n") != 14 or "fx0" in s[j:] or "fx1" in s[j:]: sys.exit(f"downtown.cs: old escape has {old.count(chr(10))} lines or is used further down")
s = s[:i] + "\tFireEscape( north, 4.25f, 10.15f, new[] { L2 + .55f, L2 + H + .55f, L2 + 2 * H + .55f, P + .17f }, 43.035f, 1, R, T );   // between the two back doors, up to the roof\n" + s[j:]
out["downtown.cs"] = (raw, s, nl)

raw, s, nl = load("dt_streets.cs")
a = "foreach ( var q in stops ) { var (c, s, _) = Nearest( q.p ); treeOff[c].Add( (s, 8.5f) ); }"; once(s, a, "dt_streets.cs")
s = s.replace(a, a + "\nforeach ( var q in new Vector2[] { new( -319.9f, -31.2f ), new( -237.5f, -48f ) } ) { var (c, s, _) = Nearest( q ); treeOff[c].Add( (s, 4.7f) ); }	// no tree in front of the fire escapes of Calloway Yard")
a = "void Tree( Vector3 p, Vector2 d, float scale, bool ring )\n{\n"; once(s, a, "dt_streets.cs")
s = s.replace(a, "// middle of every fire escape on a street: trees beside them get the slim crown (2.7 m from the trunk, the others up to 3.6)\nvar escapes = new Vector2[] { new( -499.55f, -301.7f ), new( -488.55f, -301.7f ), new( -377.55f, -301.7f ), new( -319.9f, -31.2f ), new( -237.5f, -48f ) };\n" + a)
a = "STREET[(int)MathF.Abs( p.x * .37f + p.y * .53f ) % 4]"; once(s, a, "dt_streets.cs"); s = s.replace(a, 'escapes.Any( q => (q - V2( p )).Length < 10 ) ? "oak_tree_street_slim" : ' + a)
out["dt_streets.cs"] = (raw, s, nl)

raw, s, nl = load("escape_walk.cs")
a = "return res;"; k = s.rindex(a)
s = s[:k] + '''float FL( int k ) => 43.2f + (k == 0 ? 0 : 4.55f + (k - 1) * 4.2f);
void Yard( string name, Func<float, float, Vector3> W, float a0, int n ) => Test( name, W, a0, a0 + 6.4f, 1, Enumerable.Range( 1, n - 1 ).Select( k => FL( k ) + .75f ).Append( FL( n ) + 1.22f ).ToArray(), new[] { (a0 - .6f, 3f, 43.15f), (a0 + .2f, 1.66f, 43.15f) }, new[] { (-.4f, FL( n ) + 1.22f), (-2.6f, FL( n )) } );
Yard( "Calloway House", ( a, d ) => new Vector3( -319.9f - d, .5f - a, 0 ), 28.5f, 5 ); Yard( "Union Store", ( a, d ) => new Vector3( -237.5f + d, -80.5f + a, 0 ), 29.3f, 3 ); Yard( "Freight House", ( a, d ) => new Vector3( -289.9f + d, -80.5f + a, 0 ), 12.6f, 4 );
Test( "214 Foundry", ( a, d ) => new Vector3( -302 - a, -156.5f + d, 0 ), 4.25f, 10.15f, 1, new[] { 48.1f, 51.45f, 54.8f, 58.72f }, new[] { (3.7f, 3f, 43.035f), (4.4f, 1.66f, 43.035f) }, new[] { (-.4f, 58.72f), (-2.6f, 57.6f) } );
// crowns: from the trunk of every street tree to the nearest edge of a fire escape on the street (slim crown at most 2.75 m, the others 3.6)
foreach ( var (nm, x0, x1, y0, y1) in new[] { ("12 Market", -502.4f, -496.7f, -301.7f, -299.5f), ("14 Market", -491.4f, -485.7f, -301.7f, -299.5f), ("26 Market", -380.4f, -374.7f, -301.7f, -299.5f), ("Calloway House", -322.1f, -319.9f, -34.4f, -28f), ("Union Store", -237.5f, -235.3f, -51.2f, -44.8f) } )
{
	var near = scene.GetAllObjects( true ).Where( g => g.Name.StartsWith( "oak_tree_street" ) ).Select( g => { var p = g.WorldPosition / U; return (g.Name, d: MathF.Sqrt( MathF.Pow( MathF.Max( 0, MathF.Max( x0 - p.x, p.x - x1 ) ), 2 ) + MathF.Pow( MathF.Max( 0, MathF.Max( y0 - p.y, p.y - y1 ) ), 2 ) )); } ).OrderBy( q => q.d ).First();
	res.Add( $"tree nearest to {nm}: {near.Name}, {near.d:0.00} m{(near.d < (near.Name.EndsWith( "slim" ) ? 2.75f : 3.6f) ? "  TOO CLOSE" : "")}" );
}
''' + s[k:]
out["escape_walk.cs"] = (raw, s, nl)

for n, (raw, s, nl) in out.items(): print(n, "braces", s.count("{") - s.count("}"), "was", raw.decode("utf-8-sig").count("{") - raw.decode("utf-8-sig").count("}"))
if "check" in sys.argv: print("all places found, nothing written"); print(old); sys.exit()
B.mkdir(parents=True, exist_ok=True)
for n, (raw, s, nl) in out.items():
    if not (B / n).exists(): shutil.copyfile(T / n, B / n)
    (T / n).write_bytes((b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + s.replace("\n", nl).encode("utf-8")); print(n, "ok")
