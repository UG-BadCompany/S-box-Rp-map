// Walks a player hull (0.8 x 0.8 x 1.83 m, steps of 0.45 m) and a lorry (9 x 2.6 x 4.1 m) through the Works. Read-only, doors count as open.
// Run: python sb.py cs lib.cs works_check.cs
const float F = 36.62f, G = 36.57f; var rows = new List<string>(); int fine = 0;
void Walk( string name, float z, params (float x, float y)[] p )
{
	var at = new Vector3( p[0].x, p[0].y, z + .1f ) * U; var half = new Vector3( 15.8f, 15.8f, 0 ); BBox Hull() => new( -half, half + Vector3.Up * 72 ); float hi = -99;
	SceneTraceResult T( Vector3 a, Vector3 b ) => scene.Trace.Box( Hull(), a, b ).WithoutTags( "door" ).Run();
	for ( int k = 1; k < p.Length; k++ )
	{
		var goal = new Vector3( p[k].x, p[k].y, 0 ) * U; int guard = 0;
		while ( (goal - at).WithZ( 0 ).Length > 3 )
		{
			if ( ++guard > 4000 ) break; var d = (goal - at).WithZ( 0 ); var step = d.Normal * MathF.Min( 4, d.Length ); var s = T( at + Vector3.Up * 1, at + Vector3.Up * 1 + step ); Vector3 next;
			if ( !s.Hit && !s.StartedSolid ) next = at + step; else { var up = T( at + Vector3.Up, at + Vector3.Up * 18 ); var top = up.EndPosition; var f = T( top, top + step ); if ( f.Hit || f.StartedSolid ) { rows.Add( $"{name}: stuck at {at.x / U:0.00},{at.y / U:0.00},{at.z / U - F:0.00} towards point {k}: {f.GameObject?.Name} / {f.GameObject?.Parent?.Name}" ); return; } next = f.EndPosition; }
			var down = T( next + Vector3.Up * 1, next - Vector3.Up * 40 ); if ( !down.Hit ) { rows.Add( $"{name}: falls at {next.x / U:0.00},{next.y / U:0.00},{next.z / U - F:0.00}" ); return; } at = down.EndPosition; hi = MathF.Max( hi, at.z / U - F );
		}
	}
	fine++; rows.Add( $"ok {name}: ends {at.z / U - F:0.00} over the floor, highest {hi:0.00}" );
}
void Lorry( string name, params (float x, float y)[] p )
{
	var pts = p.Select( q => new Vector3( q.x, q.y, 0 ) ).ToArray(); var len = new float[pts.Length]; for ( int i = 1; i < pts.Length; i++ ) len[i] = len[i - 1] + (pts[i] - pts[i - 1]).Length;
	Vector3 On( float s ) { for ( int i = 1; i < pts.Length; i++ ) if ( s <= len[i] || i == pts.Length - 1 ) return Vector3.Lerp( pts[i - 1], pts[i], (s - len[i - 1]) / (len[i] - len[i - 1]) ); return pts[0]; }
	for ( float s = 9; s <= len[^1]; s += .35f )
	{
		var a = On( s ); var b = On( s - 7.5f ); var d = (a - b).Normal; var c = a - d * 4.5f; var r = Rotation.LookAt( d ); var ext = new Vector3( 9, 2.6f, 3.8f ) * U; var o = (c + Vector3.Up * (G + .3f + 1.9f)) * U;
		var t = scene.Trace.Box( ext, o, o + d * .2f * U ).Rotated( r ).WithoutTags( "door" ).Run(); if ( t.Hit || t.StartedSolid ) { rows.Add( $"LORRY {name}: hits {t.GameObject?.Name} / {t.GameObject?.Parent?.Name} at front {a.x:0.0},{a.y:0.0}, contact {t.HitPosition / U}" ); return; }
	}
	fine++; rows.Add( $"ok lorry {name}, {len[^1]:0} m" );
}
Lorry( "gate, Kiln Lane, turning loop", (440, -130), (440, -112), (443, -105.4f), (450, -104.6f), (552, -104.6f), (563, -105) );
Lorry( "lane, spine to the end", (500, -104.6f), (517, -104.4f), (524, -100), (526.4f, -92), (526.4f, 26) );
Lorry( "spine into the plant, below the batching tower", (526.4f, -60), (525.4f, -72), (521, -78.6f), (514, -80), (490, -80) );
Lorry( "spine into Eastgate door 1", (526.6f, -24), (526.4f, -34), (524, -43), (518, -47.6f), (512, -48), (498, -48) );
Lorry( "spine into Eastgate door 2", (522.6f, -62), (522.6f, -46), (520.4f, -37.8f), (514, -34.8f), (500, -34.8f) );
Lorry( "spine into the depot, door 1", (522.6f, -92), (524, -82), (532, -76.4f), (546, -76), (551.4f, -73), (552.6f, -66), (552.6f, -50) );
Lorry( "depot, weighbridge", (547.3f, -96), (547.3f, -76) ); Lorry( "depot, lorry wash", (541.5f, -86), (539.8f, -75), (538, -66), (538, -35) ); Lorry( "depot, door 3 west", (530, -58.1f), (560, -58.1f) );
Lorry( "spine to the garage hall", (526.4f, -50), (527, -34), (533, -27), (541, -30.2f), (562, -30.2f) );
Lorry( "spine into the building site", (526.4f, 0), (525.4f, 9), (521, 15.4f), (514, 16.5f), (490, 16.5f) );
Lorry( "spine into the bottle works", (526.4f, -10), (526.2f, 0), (529, 6.4f), (536, 7.6f), (546, 7.6f) );
Lorry( "gate, Timber Lane, water works", (440, -125), (440, -112), (437, -105.4f), (430, -101.4f), (352, -101.4f), (344, -102), (343, -110), (343, -120) );
Lorry( "merchant yard", (420, -101.4f), (380, -101.4f), (372.6f, -105), (370.2f, -111), (370.3f, -125), (371.2f, -130.4f), (376, -132.6f), (384, -132.6f) ); 
Walk( "plant office", G, (511, -88), (510.6f, -91), (510.6f, -93), (511.2f, -94) );
Walk( "Eastgate personnel door", G, (518, -41.45f), (512, -41.45f), (490, -41.45f) ); Walk( "Eastgate back door", G, (506.1f, -54.8f), (506.1f, -50) );
Walk( "depot door, loft", G, (558, -69.0f), (558, -63), (566.4f, -52), (566.4f, -44.4f), (562, -43.6f), (551.6f, -43.6f) );
Walk( "garage hall", G, (544.6f, -26), (550, -26), (559.4f, -30), (559.4f, -36) );
Walk( "building site to the top", G, (512, 9), (494, 9), (494, -9), (486.4f, -9), (486.42f, -6.6f), (486.42f, -2.4f), (485.1f, -2.4f), (485.1f, -6.6f), (486.42f, -6.7f), (486.42f, -2.4f), (485.1f, -2.4f), (485.1f, -6.6f), (486.42f, -6.7f), (486.42f, -2.4f), (485.1f, -2.4f), (485.1f, -6.7f), (486, -9), (498, -12) );
Walk( "bottle works: gallery, terrace", G, (532, 7.6f), (542, 7.6f), (546, 11), (556.6f, 14), (556.8f, 19.9f), (549, 19.9f), (549, 21.4f), (549.95f, 21.4f), (549.95f, 23.75f), (542.3f, 23.75f), (542.3f, 21.2f), (540, 17.6f) );
Walk( "bottle works: batch room", G, (540, 12), (540, 18) );
Walk( "canteen, changing room", G, (413.55f, -111.6f), (413.55f, -114.8f), (414.5f, -115.3f), (416.3f, -115.1f), (426.5f, -115.0f) );
Walk( "canteen, passage, changing room", G, (413.55f, -112), (413.55f, -114.8f), (414.55f, -115.6f), (414.55f, -121.8f), (413.45f, -122.2f), (413.45f, -124.2f), (418.8f, -124.4f) );
Walk( "union office", G, (413.55f, -112), (413.55f, -115.6f), (413.0f, -116.4f), (413.0f, -122.3f), (414.6f, -122.4f), (416.6f, -122.4f), (418.6f, -122.4f), (425, -122.4f) );
Walk( "kitchen", G, (425.15f, -130), (425.15f, -124.4f), (426.95f, -124.2f), (426.95f, -122.0f) );
Walk( "merchant shop", G, (380.95f, -111), (380.95f, -115.4f), (381.4f, -120), (382.55f, -124), (382.55f, -128) );
Walk( "water works, stair, tank bridge", G, (341, -116), (329, -124.6f), (329, -130), (335.2f, -130) );
Walk( "pump house", G, (328.55f, -103.6f), (328.55f, -109.4f), (327, -110.45f) );
if ( System.IO.File.Exists( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/works_secrets.txt" ) ) ) { Walk( "hidden stair", F + 8.8f, (539.6f, 16.1f), (537.9f, 16.1f), (537.9f, 21.8f), (539.6f, 21), (540.2f, 17.4f) ); Walk( "hidden room", F, (327, -110.45f), (323.9f, -110.45f) ); }
return new { fine, of = rows.Count, bad = rows.Where( r => !r.StartsWith( "ok" ) ).ToArray(), ok = rows.Where( r => r.StartsWith( "ok" ) ).ToArray(), seconds = clock.Elapsed.TotalSeconds };
