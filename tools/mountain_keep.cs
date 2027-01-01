// Writes tools/mountain_keep.bin: where the mountain pass in world.cs must leave the ground alone. Reads the scene, changes nothing in it.
// Run after new things were built in the hills, before world.cs: python sb.py cs lib.cs mountain_keep.cs
// 1024 x 1024 cells of 2.5 m. First map (bytes): 1 = something built stands on or cuts the ground. Second map (ushort): roof of what lies wholly below ground, (z + 60) in cm, 0 = nothing.
const int KN = 1024; const float KC = 2.5f; var keep = new byte[KN * KN]; var roof = new float[KN * KN]; Array.Fill( roof, -99f ); int parts = 0; var wide = new List<string>();
var hf = new float[KN * KN]; for ( int j = 0; j < KN; j++ ) for ( int i = 0; i < KN; i++ ) hf[j * KN + i] = Ground( (i + .5f) * KC - 1280, (j + .5f) * KC - 1280 );
int C( float v ) => Math.Clamp( (int)MathF.Floor( (v + 1280) / KC ), 0, KN - 1 );
void Mark( BBox b, string name )
{
	var lo = b.Mins / U; var hi = b.Maxs / U; if ( hi.x - lo.x > 260 || hi.y - lo.y > 260 ) { if ( wide.Count < 30 ) wide.Add( name ); return; } parts++;   // seas, sky and other sheets over half the map
	for ( int j = C( lo.y ); j <= C( hi.y ); j++ ) for ( int i = C( lo.x ); i <= C( hi.x ); i++ ) { int o = j * KN + i; float g = hf[o]; if ( lo.z > g + 14 ) continue; if ( hi.z < g - 2.5f ) roof[o] = MathF.Max( roof[o], hi.z ); else keep[o] = 1; }
}
foreach ( var top in scene.Children.Where( c => c.Name is not ("Nature" or "Cliffs" or "Ironvale Terrain" or "Road Network" or "Environment" or "Spawn Point" or "editor_camera") ).ToArray() )
{
	cancellationToken.ThrowIfCancellationRequested();
	foreach ( var r in top.GetComponentsInChildren<ModelRenderer>( true ) ) if ( r.Model is not null ) Mark( r.Bounds, top.Name + "/" + r.GameObject.Name );
	foreach ( var m in top.GetComponentsInChildren<MeshComponent>( true ) )
	{
		if ( m.Mesh is null ) continue; var b = m.GetWorldBounds(); if ( b.Size.x < 10 * U && b.Size.y < 10 * U ) { Mark( b, m.GameObject.Name ); continue; }
		foreach ( var f in m.Mesh.FaceHandles ) Mark( BBox.FromPoints( m.Mesh.GetFaceVertexPositions( f, m.WorldTransform ) ), top.Name + "/" + m.GameObject.Name );
	}
}
// Clearings and paths that the planting script keeps free are finished places too, even where no object stands.
var plan = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/nature.cs" ) ); int from = plan.IndexOf( "var sites = new[] {" ), to = plan.IndexOf( "};", from ), boxes = 0;
foreach ( System.Text.RegularExpressions.Match q in System.Text.RegularExpressions.Regex.Matches( System.Text.RegularExpressions.Regex.Replace( plan[from..to], "//.*", "" ), @"\((-?[\d.]+)f?, (-?[\d.]+)f?, ([\d.]+)f?, ([\d.]+)f?\)" ) )
{
	float V( int k ) => float.Parse( q.Groups[k].Value, System.Globalization.CultureInfo.InvariantCulture ); boxes++;
	for ( int j = C( V( 2 ) - V( 4 ) ); j <= C( V( 2 ) + V( 4 ) ); j++ ) for ( int i = C( V( 1 ) - V( 3 ) ); i <= C( V( 1 ) + V( 3 ) ); i++ ) keep[j * KN + i] = 1;
}
var bytes = new byte[KN * KN * 3]; keep.CopyTo( bytes, 0 ); for ( int o = 0; o < roof.Length; o++ ) { int v = roof[o] < -59 ? 0 : (int)((roof[o] + 60) * 100); bytes[KN * KN + o * 2] = (byte)v; bytes[KN * KN + o * 2 + 1] = (byte)(v >> 8); }
System.IO.File.WriteAllBytes( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/mountain_keep.bin" ), bytes );
return new { parts, wide, boxes, keptHectares = keep.Count( k => k == 1 ) * KC * KC / 10000, undergroundHectares = roof.Count( r => r > -59 ) * KC * KC / 10000, seconds = clock.Elapsed.TotalSeconds };
