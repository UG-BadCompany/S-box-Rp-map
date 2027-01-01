"""One-off record: camp trees and keep-clear paths in nature.cs (29 Dec 2026)."""
import shutil
from pathlib import Path

T = Path(__file__).resolve().parent; p = T / "nature.cs"; t = p.read_text("utf-8")
if "campWays" in t: raise SystemExit("already done")
shutil.copyfile(p, T.parent / "backups" / "nature_before_camp.cs")


def swap(a, b):
    global t
    assert t.count(a) == 1, a
    t = t.replace(a, b)


swap("float Site( float x, float y ) { float d = 1e9f;", """// Beach Campground: its buildings and sites as boxes, its loop and footpaths as lines (points, half width).
var camp = new[] { (-205f, -879f, 9f, 5f), (-212f, -883.5f, 3f, 3f), (-219.5f, -875f, 3f, 2f), (-219f, -891.5f, 5f, 11.5f), (-235.5f, -894.5f, 9.5f, 10.5f), (-256.5f, -895f, 7.5f, 5f), (-226f, -934f, 4f, 4f), (-240f, -872f, 4.5f, 4.5f), (-254.5f, -872f, 4.5f, 4.5f), (-268.5f, -872f, 4.5f, 4.5f), (-289f, -882f, 4.5f, 4.5f), (-292f, -897f, 4.5f, 4.5f), (-286f, -910f, 4.5f, 4.5f), (-271f, -917f, 4.5f, 4.5f), (-257f, -918f, 4.5f, 4.5f), (-243f, -918f, 4.5f, 4.5f), (-278f, -896f, 4.5f, 4.5f), (-297.6f, -935.4f, 2f, 2f) };
var campWays = new (float w, float[] p)[] {
	(2f, new[] { -226f, -884, -233, -879.6f, -245, -878.5f, -262, -878.5f, -275, -880.5f, -283, -887, -285, -896, -281, -904.6f, -271, -909.6f, -257, -911, -243, -911, -231.6f, -907, -226, -899, -224.6f, -891, -226, -884 }),
	(.8f, new[] { -232f, -907, -226, -926, -222.6f, -929, -218, -938, -217, -946, -213.6f, -956, -206, -966.6f, -198.4f, -975, -192, -986 }),
	(.8f, new[] { -198.6f, -889.6f, -197.2f, -896, -197.6f, -908, -198.6f, -918, -197.6f, -927, -195.6f, -934.8f }),
	(.8f, new[] { -286f, -890.6f, -308, -880.6f }), (.8f, new[] { -264f, -898, -262, -880 }), (.8f, new[] { -258f, -898, -258, -909 }) };
float Camp( float x, float y )
{
	if ( x > -180 || x < -320 || y > -855 || y < -998 ) return 1e9f; float d = 1e9f; var q = new Vector2( x, y );
	foreach ( var (cx, cy, hx, hy) in camp ) d = MathF.Min( d, MathF.Max( MathF.Abs( x - cx ) - hx, MathF.Abs( y - cy ) - hy ) );
	foreach ( var (w, p) in campWays ) for ( int i = 0; i + 3 < p.Length; i += 2 ) { var a = new Vector2( p[i], p[i + 1] ); var e = new Vector2( p[i + 2], p[i + 3] ) - a; d = MathF.Min( d, (q - a - e * Math.Clamp( Vector2.Dot( q - a, e ) / e.LengthSquared, 0, 1 )).Length - w ); }
	return d;
}
bool shade = false;   // hand-placed trees may stand close to a path or a pitch
float Site( float x, float y ) { float d = 1e9f;""")
swap("if ( Site( x, y ) < (tree ? canopy : 3.5f) ) return false;", "if ( Site( x, y ) < (tree ? canopy : 3.5f) || Camp( x, y ) < (shade || !tree ? .9f : 4) ) return false;")
swap("	// 5c. Coastal scrub between", """	// 5b. Campground: shade behind and between the pitches; bushes at the back of one spot that is not on the loop.
	bool passWas = shorePass; shorePass = shade = true; int campTrees = 0;
	foreach ( var (x, y) in new[] { (-247.3f, -865.5f), (-261.5f, -865f), (-276f, -866.5f), (-297f, -878f), (-299.5f, -892f), (-298.5f, -903f), (-294f, -915f), (-279f, -923.5f), (-264f, -925f), (-250f, -925.5f), (-270f, -886f), (-252f, -886.5f), (-268f, -903f), (-250f, -905f), (-212f, -870f), (-304f, -885f), (-303f, -909f), (-289f, -922f) } )
		for ( int k = 0; k < 14; k++ ) if ( Try( Pick( ("oak_tree_3#mature", 3), ("weed_tree_large#slim", 1.4f), ("oak_tree_3#young", 1.6f) ), x + (R01() - .5f) * k * .3f, y + (R01() - .5f) * k * .3f, .45f, .6f ) ) { campTrees++; break; }
	foreach ( var (x, y) in new[] { (-295.2f, -931.6f), (-293.9f, -933.4f), (-296.9f, -930.6f), (-293.4f, -935.6f), (-298.9f, -930.2f) } )
		for ( int k = 0; k < 8; k++ ) if ( Try( Pick( ("oak_tree_3#bush", 2), ("budleja#shrub", 2), ("pine_bush_regular_a", 1) ), x + (R01() - .5f) * k * .2f, y + (R01() - .5f) * k * .2f, .8f, .5f ) ) break;
	shade = false; shorePass = passWas; System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/camp_trees.txt" ), $"{campTrees} of 18" );
	// 5c. Coastal scrub between""")
p.write_text(t, "utf-8"); print("done"); print("\n".join(t.splitlines()[-14:]))
