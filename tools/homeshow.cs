// Own review stage high above the suburbs, so that nobody's display in the hall is disturbed. Written and removed by homeshow.py.
await Mats( "plasterbark" ); var root = Root( "Kit Home Stage" ); if ( stage.Length == 0 ) { root.DestroyImmediate(); return "removed"; }
const float X0 = -700, Y0 = 560, Z0 = 420; var bad = new List<string>();
for ( int r = 0; r < stage.Length; r++ )
{
	float y = Y0 + r * 14, x = 0; Box( "plasterbark", new Vector3( X0 - 1, y - 6, Z0 - .2f ), new Vector3( X0 + 16, y + 1.45f, Z0 ) ); Box( "plasterbark", new Vector3( X0 - 1, y + 1.4f, Z0 ), new Vector3( X0 + 16, y + 1.6f, Z0 + 3 ) ); Flush( "stage", root, false, 0, new Color( .62f, .60f, .57f ) );
	foreach ( var q in stage[r].Split( ' ', StringSplitOptions.RemoveEmptyEntries ) )
	{
		var p = q.Split( '@' ); var n = p[0].Split( ':' ); float turn = p.Length > 1 ? float.Parse( p[1] ) : 0; bool wall = System.Text.RegularExpressions.Regex.IsMatch( n[0], "^(picture|mirror|curtain|basin|toilet)" );
		try { var m = Model.Load( $"models/ironvale_kit/{n[0]}.vmdl" ); float w = m.Bounds.Size.x / U; if ( turn != 0 ) w = MathF.Max( w, m.Bounds.Size.y / U ); x += w / 2; KitPut( n[0], new Vector3( X0 + x, wall ? y + 1.4f : y, Z0 ), turn, root, n.Length > 1 ? n[1] : null ); x += w / 2 + .25f; } catch ( Exception e ) { bad.Add( q + " " + e.Message ); }
	}
}
return new { bad };
