"""One-time edit of the surface agent: gravel and turf plates in secrets.cs and Mesa Yard get a rim that fades out into the ground."""
from edit_surfaces_1 import edit, LIT

RIM = """	// the rim fades out in loose grit instead of ending in a cut line; e = +.6 dense, e = -1.3 gone
	On( LITF, () => { for ( float x = x0 - 1; x < x1 + 1; x += 1 ) for ( float y = y0 - 1; y < y1 + 1; y += 1 )
	{
		float e00 = E( x, y ), e10 = E( x + 1, y ), e11 = E( x + 1, y + 1 ), e01 = E( x, y + 1 ), top = MathF.Max( MathF.Max( e00, e10 ), MathF.Max( e11, e01 ) ), low = MathF.Min( MathF.Min( e00, e10 ), MathF.Min( e11, e01 ) ); if ( top < -1.3f || low > .6f ) continue;
		var along = new Vector2( -(e01 + e11 - e00 - e10), e10 + e11 - e00 - e01 ); along = along.Length > .01f ? along.Normal : new Vector2( 1, 0 );
		Vector3 Pt( int i ) { float px = x + (i is 1 or 2 ? 1 : 0), py = y + (i > 1 ? 1 : 0); return V( px, py, ZTOP ); } Vector2 Uv( int i ) { float px = x + (i is 1 or 2 ? 1 : 0), py = y + (i > 1 ? 1 : 0), e = i == 0 ? e00 : i == 1 ? e10 : i == 2 ? e11 : e01; return new Vector2( (px * along.x + py * along.y) / 2, .03f + .93f * Math.Clamp( (e + 1.3f) / 1.9f, 0, 1 ) ); }
		foreach ( var t in new[] { new[] { 0, 1, 2 }, new[] { 0, 2, 3 } } ) Face( LITTER, t.Select( Pt ).ToArray(), t.Select( Uv ).ToArray() );
	} } );
"""
if __name__ == "__main__":
    edit("secrets.cs",
         ('GRAVEL = "floor_gravel_sand_a", ', f'GRAVEL = "floor_gravel_sand_a", LITTER = "{LIT}", '), ("await Mats( ROUGH,", "await Mats( LITTER, ROUGH,"),
         ('	["ground"] = (new( .56f, .50f, .43f ), true, 40, false),', '	["litter"] = (new( .80f, .72f, .62f ), false, 0, false), ["litterT"] = (new( .62f, .66f, .42f ), false, 0, false), ["ground"] = (new( .56f, .50f, .43f ), true, 40, false),'),
         ("Quad( m, V( x, y, Z( x, y ) ), V( x + c, y, Z( x + c, y ) ), V( x + c, y + c, Z( x + c, y + c ) ), V( x, y + c, Z( x, y + c ) ) ); } } );\n",
          "Quad( m, V( x, y, Z( x, y ) ), V( x + c, y, Z( x + c, y ) ), V( x + c, y + c, Z( x + c, y + c ) ), V( x, y + c, Z( x, y + c ) ) ); } } );\n"
          "	float High( float x, float y ) { var w = W( V( x, y, 0 ) ); float top = Ground( w.x, w.y ); foreach ( var (a, b) in new[] { (.6f, 0f), (-.6f, 0f), (0f, .6f), (0f, -.6f) } ) top = MathF.Max( top, Ground( w.x + a, w.y + b ) ); return MathF.Max( Z( x, y ), top - origin.z ) + .02f; }\n"
          + RIM.replace("ZTOP", "High( px, py )").replace("LITF", 'fin == "turf" ? "litterT" : "litter"')))
    edit("badlands.cs",
         ('GRAVEL = "floor_gravel_sand_a", ', f'GRAVEL = "floor_gravel_sand_a", LITTER = "{LIT}", '), ("await Mats( ", "await Mats( LITTER, "),
         ('["ground"] = (new( .56f, .47f, .39f ), true, 40, false),', '["litter"] = (new( .80f, .68f, .56f ), false, 0, false), ["ground"] = (new( .56f, .47f, .39f ), true, 40, false),'),
         ("V( x + c, y + c, Z( x + c, y + c ) ), V( x, y + c, Z( x, y + c ) ) );\n		}\n",
          "V( x + c, y + c, Z( x + c, y + c ) ), V( x, y + c, Z( x, y + c ) ) );\n		}\n		float E( float x, float y ) => Edge( x, y ); float x0 = X0, x1 = X1, y0 = Y0, y1 = Y1;\n"
          + RIM.replace("ZTOP", "MathF.Max( Z( px, py ), Ground( W( V( px, py, 0 ) ).x, W( V( px, py, 0 ) ).y ) - 59.5f ) + .02f").replace("	On( LITF, () => { for", "		{ rim = () => { for").replace("	} } );", "	} }; }")),
         ('	// Ranch wire on timber posts, steel corner', '	On( "litter", rim );\n	// Ranch wire on timber posts, steel corner'),
         ('	On( "ground", () =>\n	{\n		const float c = 2f; float X0 = -937', '	Action rim = null; On( "ground", () =>\n	{\n		const float c = 2f; float X0 = -937'))
    edit("underground.cs", ("- dir * .27f", "- dir * .31f"))
