// Earth shoulders under road edges that hung in the air (check of 30 Dec, point 7): the flared joint of Sable Bay Road and Sable Heights Drive. Root "Road Shoulders".
// python sb.py cs lib.cs shoulders.cs     after cove.cs and roads.cs; safe to run again.
const string EARTH = "floor_dirt_b"; await Mats( EARTH ); repeat[EARTH] = 2.8f; var root = Root( "Road Shoulders" ); int strips = 0; float worst = 0;
float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
foreach ( int s in new[] { 0, 1 } )
{
	float xa = s == 0 ? 793.6f : 806.8f, ya = -842.35f - (xa - 800) * .19f - 4.35f, xb = s == 0 ? 797.75f : 804.35f, d = s == 0 ? -1 : 1; const int NJ = 16, NK = 6; var p = new Vector3[NJ + 1, NK + 1];
	for ( int j = 0; j <= NJ; j++ )
	{
		float v = j / (float)NJ, x = MathX.Lerp( xa, xb, MathF.Pow( v, .55f ) ), y = MathX.Lerp( ya, -861.5f, v ); var hit = scene.Trace.Ray( new Vector3( x - d * .12f, y, 66 ) * U, new Vector3( x - d * .12f, y, 55 ) * U ).Run(); float top = hit.EndPosition.z / U - .02f; worst = MathF.Max( worst, top - Ground( x + d * .3f, y ) );
		for ( int k = 0; k <= NK; k++ )
		{
			float o = k == 0 ? -.10f : .15f + (k - 1) * .85f, px = x + d * o, g = Ground( px, y ), z = k == 0 ? top : top - .04f - MathF.Max( 0, o - .5f ) * .46f; z += k is > 1 and < NK ? MathF.Sin( px * 2.3f + y * 1.7f ) * .05f : 0; p[j, k] = new Vector3( px, y + (k > 1 ? MathF.Sin( k * 2.1f + j ) * .12f : 0), k == NK ? MathF.Min( g, z ) - .12f : MathF.Max( z, g + .02f - (k > 3 ? .1f : 0) ) );
		}
	}
	for ( int j = 0; j < NJ; j++ ) for ( int k = 0; k < NK; k++ ) { var q = new[] { p[j, k], p[j + 1, k], p[j + 1, k + 1], p[j, k + 1] }; if ( Vector3.Cross( q[1] - q[0], q[2] - q[0] ).z < 0 ) Array.Reverse( q ); Face( EARTH, new[] { q[0], q[1], q[2] } ); Face( EARTH, new[] { q[0], q[2], q[3] } ); }
	Flush( "Shoulder " + s, root, true, 60, new Color( .78f, .74f, .64f ), false ); strips++;
}
// the trail post that stood in the lane of Smugglers Track
var post = scene.GetAllObjects( true ).Where( g => g.IsValid() && g.Root?.Name == "Beach Campground" && (g.WorldPosition / U - new Vector3( -308.4f, -881.3f, g.WorldPosition.z / U )).Length < .7f && g.Components.Get<ModelRenderer>() is not null ).ToArray(); var said = post.Select( g => $"{g.Name} {g.WorldPosition / U}" ).ToArray(); foreach ( var g in post ) { var side = new Vector3( 2.4f, .4f, 0 ); var at = g.WorldPosition / U + side; g.WorldPosition = new Vector3( at.x, at.y, Ground( at.x, at.y ) - .03f ) * U; }
return new { strips, highestGapFilled = worst, movedPosts = said };
