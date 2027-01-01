var scene = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var o = new List<string>(); string S( Vector3 v ) => $"{v.x / U:0.00},{v.y / U:0.00},{v.z / U:0.00}";
var e = new Vector3( -372, -1060, 10 ) * U; // the dark splinter in chk_h_cliff
foreach ( var (px, py) in new[] { (322f, 300f), (322f, 320f), (325f, 340f), (318f, 330f) } ) { } 
for ( float yaw = 52; yaw < 64; yaw += .5f ) for ( float pitch = -3; pitch < 5; pitch += .5f ) { var d = Rotation.From( pitch, yaw, 0 ).Forward; var t = scene.Trace.Ray( e, e + d * 2000 ).Run(); if ( t.Hit && t.GameObject.Root.Name != "Ironvale Terrain" ) o.Add( $"{yaw}/{pitch} {t.GameObject.Root.Name}/{t.GameObject.Name} {S( t.HitPosition )}" ); }
// loose islands of cave and mine rock: connected pieces of each skin joined over meshes by their corners
foreach ( var rn in new[] { "Caves", "Copperhead Mine" } )
{
	var id = new Dictionary<(int, int, int), int>(); var par = new List<int>(); var lo = new List<Vector3>(); var hi = new List<Vector3>(); var cnt = new List<int>(); int F( int a ) { while ( par[a] != a ) a = par[a] = par[par[a]]; return a; }
	foreach ( var m in scene.Children.First( g => g.Name == rn ).GetAllObjects( true ).Where( g => g.Name.Contains( " rock " ) || g.Name.StartsWith( "Rock " ) ).Select( g => g.Components.Get<MeshComponent>() ).Where( m => m?.Mesh is not null ) ) foreach ( var f in m.Mesh.FaceHandles ) { int first = -1; foreach ( var p in m.Mesh.GetFaceVertexPositions( f, m.WorldTransform ) ) { var k = ((int)MathF.Round( p.x * 2 ), (int)MathF.Round( p.y * 2 ), (int)MathF.Round( p.z * 2 )); if ( !id.TryGetValue( k, out var i ) ) { i = par.Count; id[k] = i; par.Add( i ); lo.Add( p ); hi.Add( p ); cnt.Add( 0 ); } if ( first < 0 ) first = i; else { int a = F( first ), b = F( i ); if ( a != b ) { par[b] = a; lo[a] = Vector3.Min( lo[a], lo[b] ); hi[a] = Vector3.Max( hi[a], hi[b] ); cnt[a] += cnt[b]; } } } if ( first >= 0 ) cnt[F( first )]++; }
	var parts = Enumerable.Range( 0, par.Count ).Where( i => par[i] == i ).OrderByDescending( i => cnt[i] ).ToArray(); o.Add( $"{rn}: {parts.Length} separate pieces of rock skin" ); foreach ( var i in parts.Take( 40 ) ) o.Add( $"  {cnt[i]} faces, middle {S( (lo[i] + hi[i]) / 2 )} size {S( hi[i] - lo[i] )}" );
}
return string.Join( "\n", o );
