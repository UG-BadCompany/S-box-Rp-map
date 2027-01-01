// Registers and compiles only the brand materials and models (kit_brand.py). Does not touch the scene.
var assets = Project.Current.GetAssetsPath(); var names = System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/brand_models.txt" ) ).Select( n => n.Trim() ).Where( n => n != "" ).ToArray();
var files = System.IO.Directory.GetFiles( System.IO.Path.Combine( assets, "materials/ironvale_kit" ), "kit_aether_*" ).Where( p => p.EndsWith( ".png" ) || p.EndsWith( ".vmat" ) ).Concat( names.Select( n => System.IO.Path.Combine( assets, "models/ironvale_kit", n + ".vmdl" ) ) ).ToArray();
foreach ( var p in files ) if ( Editor.AssetSystem.FindByPath( p ) is null ) Editor.AssetSystem.RegisterFile( p );
bool Old( string p ) => !p.EndsWith( ".png" ) && (!System.IO.File.Exists( p + "_c" ) || System.IO.File.GetLastWriteTimeUtc( p + "_c" ) < System.IO.File.GetLastWriteTimeUtc( p ));
for ( int i = 0; i < 70 && files.Any( Old ); i++ ) { cancellationToken.ThrowIfCancellationRequested(); await System.Threading.Tasks.Task.Delay( 500 ); }
var bad = new List<string>(); if ( files.Any( Old ) ) return new { stillOld = files.Count( Old ), bad, rows = files.Where( Old ).Select( System.IO.Path.GetFileName ).Take( 5 ).ToArray() }; foreach ( var p in files.Where( Old ).Take( 20 ) ) if ( !(Editor.AssetSystem.FindByPath( p )?.Compile( true ) ?? false) ) bad.Add( System.IO.Path.GetFileName( p ) );
var rows = names.Select( n => { var m = Model.Load( $"models/ironvale_kit/{n}.vmdl" ); if ( m is null || m.IsError ) return n + " ERROR"; var s = m.Bounds.Size / 39.37f; return $"{n} {s.x:0.0} x {s.y:0.0} x {s.z:0.0}, versions {m.MaterialGroupCount}, solid {m.Physics?.Parts.Count ?? 0}"; } ).ToArray();
return new { stillOld = files.Count( Old ), bad, rows };

