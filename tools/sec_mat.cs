// Read only, for secrets_more.cs: what surrounds a point. Lines in .build/sec_mat.txt: name x y z. Gives hit position, object, material and tint in six directions.
var sb = new System.Text.StringBuilder(); var file = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/sec_mat" ); var cul = System.Globalization.CultureInfo.InvariantCulture;
string Mat( SceneTraceResult t )
{
	var mc = t.GameObject?.Components.Get<MeshComponent>(); if ( mc?.Mesh is null ) return t.Component is Terrain ? "TERRAIN" : t.GameObject?.Components.Get<ModelRenderer>()?.Model?.ResourcePath ?? "?";
	string best = "?"; float off = 1e9f; var m = mc.Mesh; foreach ( var f in m.FaceHandles ) { var p = m.GetFaceVertexPositions( f, mc.WorldTransform ).ToArray(); if ( p.Length < 3 ) continue; var n = Vector3.Cross( p[1] - p[0], p[2] - p[0] ).Normal; if ( MathF.Abs( Vector3.Dot( n, t.HitPosition - p[0] ) ) > .3f || Vector3.Dot( n, t.Normal ) < .9f ) continue; var b = BBox.FromPoints( p ); float d = (b.ClosestPoint( t.HitPosition ) - t.HitPosition).Length; if ( d < off ) { off = d; best = (m.GetFaceMaterial( f )?.ResourcePath ?? "none"); } }
	return $"{best} tint {mc.Color.r:0.00},{mc.Color.g:0.00},{mc.Color.b:0.00}";
}
foreach ( var line in System.IO.File.ReadAllLines( file + ".txt" ) )
{
	var a = line.Split( ' ', StringSplitOptions.RemoveEmptyEntries ); if ( a.Length < 4 ) continue; var p = new Vector3( float.Parse( a[1], cul ), float.Parse( a[2], cul ), float.Parse( a[3], cul ) ) * U; sb.AppendLine( $"## {a[0]} {p / U}" );
	foreach ( var (n, d) in new[] { ("E", new Vector3( 1, 0, 0 )), ("W", new Vector3( -1, 0, 0 )), ("N", new Vector3( 0, 1, 0 )), ("S", new Vector3( 0, -1, 0 )), ("up", Vector3.Up), ("dn", Vector3.Down) } )
	{ var t = scene.Trace.Ray( p, p + d * 30 * U ).WithoutTags( "trigger" ).Run(); if ( !t.Hit ) { sb.AppendLine( $"  {n} -" ); continue; } var h = t.HitPosition / U; sb.AppendLine( $"  {n} {h.x:0.000},{h.y:0.000},{h.z:0.000} {t.GameObject.Root.Name}/{t.GameObject.Name} | {Mat( t )}" ); }
}
System.IO.File.WriteAllText( file + "_out.txt", sb.ToString() ); return sb.Length;
