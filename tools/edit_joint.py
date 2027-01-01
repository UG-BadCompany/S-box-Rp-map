"""One-off edit, kept for reference: Sable Bay Road starts clear of the Drive, and cove.cs builds a flared joint between the two."""
import shutil
from sb import ROOT

T = ROOT / "tools"
shutil.copyfile(T / "cove.cs", ROOT / "backups" / "cove_before_joint.cs")
w = (T / "world.cs").read_text("utf-8-sig")
old = '"Sable Bay Road", 3.4f, new[]{ (800f,-842.4f,61.4f), (802,-880,58.4f)'
new = '"Sable Bay Road", 3.4f, new[]{ (800.4f,-849f,60.6f), (801,-859,60.05f), (802,-880,58.4f)'
assert old in w or new in w
(T / "world.cs").write_text(w.replace(old, new), "utf-8", newline="\n")
c = (T / "cove.cs").read_text("utf-8-sig").replace("\r\n", "\n")
block = '''{	// Flared joint between Sable Heights Drive, which climbs across the opening, and the bay road. Both edges are measured on the built roads.
	bld = "Road joint"; styles["flare"] = (Color.White, 0, true); B( "flare" ); const int FLX = 16, FLY = 14; repeat[ASPH] = 4;
	float Hit( float x, float y ) => scene.Trace.Ray( new Vector3( x, y, 75 ) * U, new Vector3( x, y, 50 ) * U ).Run().EndPosition.z / U;
	var ja = new Vector3[FLX + 1]; var jb = new Vector3[FLX + 1];
	for ( int i = 0; i <= FLX; i++ ) { float k = i / (float)FLX, xa = MathX.Lerp( 793.6f, 806.8f, k ), ya = -842.35f - (xa - 800) * .19f - 4.35f, xb = MathX.Lerp( 797.75f, 804.35f, k ), yb = -861.5f; ja[i] = new Vector3( xa, ya, Hit( xa, ya ) + .012f ); jb[i] = new Vector3( xb, yb, Hit( xb, yb ) + .012f ); }
	Vector3 J( int i, int j ) { float t = j / (float)FLY, s = t * t * (3 - 2 * t), side = MathF.Pow( t, .55f ); return new Vector3( MathX.Lerp( ja[i].x, jb[i].x, side ), MathX.Lerp( ja[i].y, jb[i].y, t ), MathX.Lerp( ja[i].z, jb[i].z, t * .6f + s * .4f ) ); }
	for ( int j = 0; j < FLY; j++ ) for ( int i = 0; i < FLX; i++ ) Quad( ASPH, J( i, j + 1 ), J( i + 1, j + 1 ), J( i + 1, j ), J( i, j ) );
	var drop = Vector3.Up * .7f; for ( int j = 0; j < FLY; j++ ) { var p = J( 0, j ); var q = J( 0, j + 1 ); Quad( ASPH, q, p, p - drop, q - drop ); p = J( FLX, j ); q = J( FLX, j + 1 ); Quad( ASPH, p, q, q - drop, p - drop ); }
}
'''
if "Road joint" not in c:
    i = c.index('bld = "Parking lot"; B( "asphalt" )'); i = c.rfind("\n", 0, i) + 1
    c = c[:i] + block + c[i:]
    (T / "cove.cs").write_text(c, "utf-8", newline="\n")
print("ok")
