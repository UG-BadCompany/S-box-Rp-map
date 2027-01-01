// Registers and compiles the assets written by make_palm.py, then reports what the engine made of them. Does not touch the scene.
var sub = "ironvale_palms"; var assets = Project.Current.GetAssetsPath(); var bad = new List<string>(); var wait = new List<string>();
// The editor's own content build compiles registered files in the background; asking it to compile at the same time is refused. So wait for it.
foreach ( var (kind, ext) in new[] { ("materials", "*.png"), ("materials", "*.vmat"), ("models", "*.vmdl") } )
	foreach ( var p in System.IO.Directory.GetFiles( System.IO.Path.Combine( assets, kind, sub ), ext ) ) { Editor.AssetSystem.RegisterFile( p ); if ( ext != "*.png" ) wait.Add( p ); }
bool Old( string p ) => !System.IO.File.Exists( p + "_c" ) || System.IO.File.GetLastWriteTimeUtc( p + "_c" ) < System.IO.File.GetLastWriteTimeUtc( p );
for ( int i = 0; i < 50 && wait.Any( Old ); i++ ) { cancellationToken.ThrowIfCancellationRequested(); await System.Threading.Tasks.Task.Delay( 500 ); }
foreach ( var p in wait.Where( Old ) ) { var a = Editor.AssetSystem.FindByPath( p ); if ( !(a?.Compile( true ) ?? false) ) bad.Add( "not compiled: " + System.IO.Path.GetFileName( p ) ); }
const System.Reflection.BindingFlags ANY = (System.Reflection.BindingFlags)52; // the detail-level members are internal
int Lods( Model m ) => (int)typeof( Model ).GetProperty( "MaxLodLevel", ANY ).GetValue( m ) + 1;
string Switch( Model m ) { try { return string.Join( "/", ((System.Collections.IEnumerable)typeof( Model ).GetMethod( "GetLodSwitchDistances", ANY ).Invoke( m, null )).Cast<object>().Select( d => $"{d:0}" ) ); } catch ( Exception e ) { return e.GetType().Name; } }
var rows = new List<string>();
foreach ( var p in System.IO.Directory.GetFiles( System.IO.Path.Combine( assets, "models", sub ), "*.vmdl" ) )
{
	var m = Model.Load( $"models/{sub}/{System.IO.Path.GetFileName( p )}" ); if ( m is null || m.IsError ) { bad.Add( "error model " + p ); continue; }
	rows.Add( $"{m.Name}: lods {Lods( m )}, triangles {string.Join( "/", Enumerable.Range( 0, Lods( m ) ).Select( l => m.GetIndexCountForLod( l ) / 3 ) )}, switch {Switch( m )}, size {m.Bounds.Mins / 39.37f} .. {m.Bounds.Maxs / 39.37f}, collision parts {m.Physics?.Parts.Count ?? 0}, materials {string.Join( ", ", m.Materials.Select( q => $"{q.Name}{(q.IsError ? " ERROR" : "")}" ) )}" );
}
return new { bad, rows };
