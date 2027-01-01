// Sets the casino kit out on the empty coastal plain (x 60 to 160, y -800 to -760), root "Casino Display"; .build/casino_show.txt lists "model[:version][@yaw]" items, rows split by "/". "clear" removes it.
var want = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/casino_show.txt" ) ).Trim(); foreach ( var g in scene.Children.Where( g => g.Name == "Casino Display" ).ToArray() ) g.DestroyImmediate(); if ( want.StartsWith( "clear" ) ) return "cleared";
var root = Root( "Casino Display" ); float y = -790; var rows = new List<string>(); await Mats( "materials/sbox/wall/concrete_painted_a.vmat" ); Box( "materials/sbox/wall/concrete_painted_a.vmat", new Vector3( 70, -795, 12.2f ), new Vector3( 130, -745, 12.7f ) ); Flush( "Slab", root );
foreach ( var row in want.Split( '/' ) )
{
	float x = 80, deep = 0; foreach ( var item in row.Split( ' ', StringSplitOptions.RemoveEmptyEntries ) ) { var a = item.Split( '@' ); var b = a[0].Split( ':' ); float yaw = a.Length > 1 ? float.Parse( a[1] ) : 0; var g = KitPut( b[0], new Vector3( 0, 0, 0 ), yaw, root, b.Length > 1 ? b[1] : null ); var r = g.Components.Get<ModelRenderer>(); var bb = r.Bounds; float w = bb.Size.x / U; g.WorldPosition = new Vector3( x - bb.Mins.x / U, y, 12.7f - MathF.Min( 0, bb.Mins.z / U ) ) * U; rows.Add( $"{item} x {x + w / 2:0.0} y {y:0.0} size {bb.Size / U}" ); x += w + .5f; deep = MathF.Max( deep, bb.Size.y / U ); } y += deep + 2.2f;
}
return rows;
