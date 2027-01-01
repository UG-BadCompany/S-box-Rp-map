// Read-only: every model object, is it carried by something? Floating (nothing below or beside it) and sunk (floor well above its feet).
// Physics rays first; render-mesh rays only for suspects. Resumes from .build/inspect_support_at.txt, 40 s a run; rows go to .build/inspect_support.txt
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" );
string atFile = dir + "inspect_support_at.txt"; int start = System.IO.File.Exists( atFile ) ? int.Parse( System.IO.File.ReadAllText( atFile ) ) : 0; var rows = new List<string>(); var skip = new HashSet<string> { "Kit Display", "Palms Test" };
var all = s.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && r.GetType().Name == "ModelRenderer" && !skip.Contains( r.GameObject.Root.Name ) ).OrderBy( r => r.GameObject.Root.Name ).ThenBy( r => r.WorldPosition.x ).ThenBy( r => r.WorldPosition.y ).ToArray();
var dirs = new List<Vector3>(); for ( int a = -1; a < 2; a++ ) for ( int b = -1; b < 2; b++ ) for ( int c = -1; c < 2; c++ ) if ( a != 0 || b != 0 || c != 0 ) dirs.Add( new Vector3( a, b, c ).Normal );
var ext = new Dictionary<Model, Vector3[]>(); int suspects = 0; long rays = 0;
Vector3[] Ext( Model m )
{
	if ( ext.TryGetValue( m, out var e ) ) return e; var v = m.GetVertices(); if ( v.Length == 0 ) return ext[m] = Array.Empty<Vector3>();
	var set = new List<Vector3>(); foreach ( var d in dirs ) { var best = v[0].Position; float bd = float.MinValue; foreach ( var q in v ) { float k = Vector3.Dot( q.Position, d ); if ( k > bd ) { bd = k; best = q.Position; } } set.Add( best ); }
	float lo = v.Min( q => q.Position.z ); var low = v.Where( q => q.Position.z < lo + .35f ).Select( q => q.Position ).ToArray(); for ( int i = 0; i < 10; i++ ) set.Add( low[i * (low.Length - 1) / 9] );
	return ext[m] = set.ToArray();
}
int k0 = start; for ( ; k0 < all.Length; k0++ )
{
	if ( clock.Elapsed.TotalSeconds > 40 ) break; if ( (k0 & 63) == 0 ) cancellationToken.ThrowIfCancellationRequested();
	var r = all[k0]; var g = r.GameObject; var x = g.WorldTransform; var p = Ext( r.Model ).Select( q => x.PointToWorld( q ) ).ToArray(); if ( p.Length == 0 ) continue;
	float lo = p.Min( q => q.z ), hi = p.Max( q => q.z ); var low = p.Where( q => q.z < lo + .5f ).Take( 12 ).ToArray();
	bool Hit( Vector3 a, Vector3 b, bool render, out SceneTraceResult h ) { rays++; var t = s.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( g ); if ( render ) t = t.UseRenderMeshes( true ); h = t.Run(); return h.Hit; }
	(float gap, float sunk, string on) Below( bool render )
	{
		float gap = 999, sunk = 999; string on = "";
		foreach ( var q in low )
		{
			if ( Hit( q + Vector3.Up * 4, q - Vector3.Up * 80, render, out var h ) ) { float d = q.z - h.EndPosition.z; if ( d < gap ) { gap = d; on = h.GameObject?.Name; } }
			float up = MathF.Min( hi - lo, 60 ); if ( up > 6 && Hit( q + Vector3.Up * up, q + Vector3.Up * .1f, render, out var h2 ) && h2.Normal.z > .7f && h2.Component is MeshComponent or Terrain ) sunk = MathF.Min( sunk, h2.EndPosition.z - q.z ); else sunk = 0;
		}
		return (gap, sunk, on);
	}
	bool Beside( bool render ) { foreach ( var q in p.Take( 26 ).Distinct() ) foreach ( var d in new[] { Vector3.Up, Vector3.Down, Vector3.Left, Vector3.Right, Vector3.Forward, Vector3.Backward } ) if ( Hit( q - d * 1.5f, q + d * 1.2f, render, out _ ) ) return true; return false; }
	var a1 = Below( false ); string verdict = null; float amount = 0;
	if ( a1.sunk > 1.2f && a1.sunk < 900 ) { verdict = "SUNK"; amount = a1.sunk; }
	else if ( a1.gap > .6f && !Beside( false ) ) { suspects++; var a2 = Below( true ); if ( a2.gap > .6f && !Beside( true ) ) { verdict = "FLOAT"; amount = a2.gap; a1 = a2; } }
	if ( verdict is null ) continue; var w = (p.Aggregate( Vector3.Zero, ( a, b ) => a + b ) / p.Length) / U;
	rows.Add( $"{verdict}\t{amount / U:0.000}\t{g.Root.Name}\t{g.Parent?.Name}\t{System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath )}\t{w.x:0.00},{w.y:0.00},{lo / U:0.00}\ton {a1.on}\tsize {(hi - lo) / U:0.00}" );
}
System.IO.File.WriteAllText( atFile, k0.ToString() ); if ( start == 0 ) System.IO.File.WriteAllLines( dir + "inspect_support.txt", rows ); else System.IO.File.AppendAllLines( dir + "inspect_support.txt", rows );
return new { start, done = k0, of = all.Length, suspects, rays, found = rows.Count, seconds = clock.Elapsed.TotalSeconds };
