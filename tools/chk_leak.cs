// Read-only. Dense rays from the cave and mine passages: leaks in the rock skin (ray meets the back of something, or gets out under the ground where the terrain is not open).
var scene = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" );
var hf = new float[2048 * 2048]; Buffer.BlockCopy( System.IO.File.ReadAllBytes( dir + "height.f32" ), 0, hf, 0, hf.Length * 4 ); float G( float x, float y ) { float fx = (x + 1280) / 1.25f - .5f, fy = (y + 1280) / 1.25f - .5f; int i = Math.Clamp( (int)fx, 0, 2046 ), j = Math.Clamp( (int)fy, 0, 2046 ); float u = fx - i, w = fy - j; return (hf[j * 2048 + i] * (1 - u) + hf[j * 2048 + i + 1] * u) * (1 - w) + (hf[(j + 1) * 2048 + i] * (1 - u) + hf[(j + 1) * 2048 + i + 1] * u) * w; }
var res = new List<string>(); string S( Vector3 v ) => $"{v.x / U:0.0},{v.y / U:0.0},{v.z / U:0.0}"; int rays = 0;
var stage = scene.Children.First( g => g.Name == "Ironvale Terrain" ).Components.Get<Terrain>();
foreach ( var r in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir + "chk_routes.json" ) ).RootElement.EnumerateArray() )
{
	var own = r.GetProperty( "root" ).GetString(); if ( own == "-" ) continue; if ( clock.Elapsed.TotalSeconds > 25 ) { res.Add( "TIME" ); break; } cancellationToken.ThrowIfCancellationRequested();
	var pts = r.GetProperty( "pts" ).EnumerateArray().Select( q => new Vector3( q[0].GetSingle(), q[1].GetSingle(), q[2].GetSingle() ) * U ).ToArray(); var found = new Dictionary<(int, int, int, string), (int n, Vector3 e, Vector3 d, Vector3 at)>(); var last = new Vector3( 1e9f );
	foreach ( var p in pts )
	{
		if ( (p - last).Length < 2.5f * U ) continue; last = p; var e = p + Vector3.Up * 62; if ( G( e.x / U, e.y / U ) - e.z / U < 1 ) continue;
		for ( int k = 0; k < 2400; k++ )
		{
			float z = 1 - 2 * (k + .5f) / 2400, q = MathF.Sqrt( 1 - z * z ), h = k * 2.399963f; var d = new Vector3( q * MathF.Cos( h ), q * MathF.Sin( h ), z ); rays++; var t = scene.Trace.Ray( e, e + d * 12000 ).WithoutTags( "trigger" ).Run();
			float len = t.Hit ? t.Distance : 12000; string kind = null; Vector3 at = default;
			for ( float s = 12; s < len; s += 12 ) { var c = e + d * s; float x = c.x / U, y = c.y / U; if ( c.z / U < G( x, y ) ) continue; at = c; var o = scene.Trace.Ray( c + Vector3.Up * 40, c - Vector3.Up * 40 ).WithoutTags( "trigger" ).Run(); if ( o.Hit && o.GameObject.Root.Name == "Ironvale Terrain" ) kind = "comes out through closed ground"; break; }
			if ( at == default ) { if ( !t.Hit ) { kind = "ends in the void under the ground"; at = e + d * 300; } else if ( t.GameObject.Root.Name == "Ironvale Terrain" ) { kind = "sees the ground from below"; at = t.HitPosition; } else if ( t.GameObject.Root.Name != own ) { kind = "sees " + t.GameObject.Root.Name; at = t.HitPosition; } }
			if ( kind is null ) continue; var key = ((int)(at.x / U / 4), (int)(at.y / U / 4), (int)(at.z / U / 4), kind); var f = found.GetValueOrDefault( key ); found[key] = (f.n + 1, e, d, at);
		}
	}
	res.Add( r.GetProperty( "name" ).GetString() + ": " + (found.Count == 0 ? "tight" : found.Values.Sum( v => v.n ) + " rays") ); foreach ( var f in found.OrderByDescending( f => f.Value.n ).Take( 7 ) ) res.Add( $"    {f.Value.n} {f.Key.Item4} at {S( f.Value.at )} seen from {S( f.Value.e )} dir {f.Value.d.x:0.00},{f.Value.d.y:0.00},{f.Value.d.z:0.00}" );
}
return string.Join( "\n", res ) + $"\n{rays} rays {clock.Elapsed.TotalSeconds:0} s";
