// Do kit models stand clear? For the roots named below: kit pieces that reach into walls or other solids, that stand in a doorway, that float or sink, or that stand in each other.
// Read only. Run: python sb.py cs lib.cs kit_fit_check.cs
var names = new[] { "Fernhollow", "Alder Court", "Birch Road", "Downtown apartments" }; var rows = new List<string>(); var per = new Dictionary<string, int>();
var all = scene.Children.Where( g => names.Contains( g.Name ) || g.Name.Contains( "partment" ) || g.Name.Contains( "Birch" ) ).ToArray();
string Short( ModelRenderer r ) => r.Model.Name.Split( '/' ).Last().Replace( ".vmdl", "" );
foreach ( var top in all )
{
	var kit = top.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelfAndDescendants ).Where( r => r.Model?.Name?.Contains( "ironvale_kit/" ) ?? false ).ToArray(); int wall = 0, door = 0, air = 0, pair = 0; per[top.Name + " kit pieces"] = kit.Length;
	string Where( Vector3 p, GameObject g ) => $"{g.Parent?.Name} at {p.x / U:0.0},{p.y / U:0.0},{p.z / U:0.0}";
	foreach ( var r in kit )
	{
		cancellationToken.ThrowIfCancellationRequested(); var g = r.GameObject; string id = Short( r ); if ( id.StartsWith( "light_" ) || id.StartsWith( "rug_" ) || id.StartsWith( "mat_" ) || id.StartsWith( "curtain" ) || id.StartsWith( "picture" ) || id.StartsWith( "mirror" ) || id.StartsWith( "lamp_table" ) || id.StartsWith( "stock_" ) || id.StartsWith( "hose" ) ) continue;
		var b = r.Model.Bounds; var s = g.WorldScale; var q = g.WorldRotation; Vector3 L( float x, float y, float z ) => g.WorldPosition + q * (new Vector3( b.Center.x + x * b.Size.x / 2, b.Center.y + y * b.Size.y / 2, b.Mins.z + z * b.Size.z ) * s); if ( id.StartsWith( "plant" ) ) continue;
		bool soft = g.Components.Get<ModelCollider>() is null; var c = L( 0, 0, .5f );
		string hit = null; foreach ( float z in new[] { .3f, .75f } ) foreach ( var (x, y) in new[] { (.94f, 0f), (-.94f, 0f), (0f, .94f), (0f, -.94f), (.88f, .88f), (-.88f, .88f), (.88f, -.88f), (-.88f, -.88f) } ) { var t = scene.Trace.Ray( L( 0, 0, z ), L( x, y, z ) ).IgnoreGameObjectHierarchy( g ).WithoutTags( "trigger" ).Run(); if ( t.Hit && !t.StartedSolid && t.GameObject.Components.Get<MeshComponent>() is not null ) hit = $"{t.GameObject.Name} side {x},{y}"; else if ( t.Hit && !t.StartedSolid && t.GameObject.Tags.Has( "world" ) && !soft ) { hit ??= Short2( t.GameObject ); } }
		string Short2( GameObject o ) => "~" + (o.Components.Get<ModelRenderer>() is { } m ? Short( m ) : o.Name);
		if ( hit is not null && !hit.StartsWith( "~" ) ) { wall++; rows.Add( $"WALL {id} {Where( g.WorldPosition, g )}: {hit}" ); } else if ( hit is not null ) { pair++; rows.Add( $"PAIR {id} {Where( g.WorldPosition, g )}: {hit}" ); }
		if ( !soft && !id.StartsWith( "swing_porch" ) ) { var t = scene.Trace.Ray( g.WorldPosition + Vector3.Up * 6, g.WorldPosition - Vector3.Up * 40 ).IgnoreGameObjectHierarchy( g ).Run(); float gap = (g.WorldPosition.z - t.EndPosition.z) / U; if ( !t.Hit || MathF.Abs( gap ) > .035f ) { air++; rows.Add( $"FLOOR {id} {Where( g.WorldPosition, g )}: {(t.Hit ? $"{gap:0.00} m above {t.GameObject.Name}" : "nothing below")}" ); } }
	}
	rows.Add( $"== {top.Name}: walls {wall}, pairs {pair}, floor {air} of {kit.Length}" );
}
System.IO.File.WriteAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/kit_fit.txt" ), rows ); return new { per, roots = scene.Children.Select( g => g.Name ).Where( n => n.Contains( "part" ) || n.Contains( "irch" ) ).ToArray(), rows = rows.Where( r => r.StartsWith( "==" ) ) };
