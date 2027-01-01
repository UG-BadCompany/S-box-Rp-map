// Sets kit models out for inspection in the empty erecting hall at Foundry Works (floor z 36.62). Run: python sb.py cs lib.cs kit_show.cs
// .build/kit_show.txt: model names or beginnings of names, separated by spaces ("chair_ table_"). "clear" removes the display. Never bake with it standing.
// Every colour version stands in a row along x from 306, 1.6 m apart (3.2 m for big ones); one model per row, rows 2.4 m apart going north from y -209. They face south.
var want = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/kit_show.txt" ) ).Split( new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries );
foreach ( var g in scene.Children.Where( g => g.Name == "Kit Display" ).ToArray() ) g.DestroyImmediate();
if ( want.Contains( "clear" ) ) return "cleared";
var root = Root( "Kit Display" ); float y = -209; var rows = new List<string>();
foreach ( var p in System.IO.Directory.GetFiles( System.IO.Path.Combine( Project.Current.GetAssetsPath(), "models", "ironvale_kit" ), "*.vmdl" ).OrderBy( p => p ) )
{
	var id = System.IO.Path.GetFileNameWithoutExtension( p ); if ( !want.Any( w => id.StartsWith( w ) ) ) continue; var m = Model.Load( $"models/ironvale_kit/{id}.vmdl" ); if ( m is null || m.IsError ) { rows.Add( id + ": ERROR" ); continue; }
	modelCache[id] = m; float w = MathF.Max( m.Bounds.Size.x, m.Bounds.Size.y ) / U, step = MathF.Max( 1.6f, w + .7f ), x = 306 + step / 2; y += MathF.Max( 0, w - 1.4f ) / 2;
	for ( int i = 0; i < Math.Max( 1, m.MaterialGroupCount ); i++, x += step ) { var g = Put( id, new Vector3( x, y, 36.62f ), i % 2 == 1 ? 25 : 0, root ); if ( i > 0 ) g.Components.Get<ModelRenderer>().MaterialGroup = m.GetMaterialGroupName( i ); }
	rows.Add( $"{id}: row y {y:0.0}, x 306..{x - step / 2:0}" ); y += 2.4f + MathF.Max( 0, w - 1.4f ) / 2; if ( y > -182 ) { rows.Add( "hall is full" ); break; }
}
return rows;
