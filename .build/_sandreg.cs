#line 1 "sandreg.cs"
var dir = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "materials", "ironvale_terrain" );
foreach ( var p in System.IO.Directory.GetFiles( dir, "*.png" ) ) Editor.AssetSystem.RegisterFile( p );
var a = Editor.AssetSystem.RegisterFile( System.IO.Path.Combine( dir, "ironvale_sand.tmat" ) ); bool ok = a.Compile( true ); var m = ResourceLibrary.Get<TerrainMaterial>( "materials/ironvale_terrain/ironvale_sand.tmat" );
return new { ok, loaded = m is not null, w = m?.BCRTexture?.Width, n = m?.NHOTexture?.Width, surface = m?.Surface?.ToString(), err = m?.IsError };
