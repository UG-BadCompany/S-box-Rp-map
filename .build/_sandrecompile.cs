#line 1 "sandrecompile.cs"
var a = Editor.AssetSystem.FindByPath( "materials/ironvale_terrain/ironvale_sand.tmat" ); bool ok = false; int tries = 0; while ( !ok && tries++ < 12 ) { ok = a.Compile( true ); if ( !ok ) await System.Threading.Tasks.Task.Delay( 2000 ); }
var m = ResourceLibrary.Get<TerrainMaterial>( "materials/ironvale_terrain/ironvale_sand.tmat" ); foreach ( var t in Editor.SceneEditorSession.Active.Scene.GetAllComponents<Terrain>() ) { t.UpdateMaterialsBuffer(); t.SyncGPUTexture(); }
return new { ok, tries, m.UVScale, m.NormalStrength, built = System.IO.File.GetLastWriteTime( System.IO.Path.Combine( Project.Current.GetAssetsPath(), "materials", "ironvale_terrain", "ironvale_sand_tmat_bcr.generated.vtex_c" ) ).ToString( "HH:mm:ss" ) };
