// Read-only: every model in the master scene with place, direction, whether it stands under the sky, what it stands on and the free distance around it. Placement inspector (outdoors).
// Writes .build/place_objects.jsonl (metres). Local frame: f = -y (kit front), b = +y, r = +x, l = -x; distances start at the model's own box. Continues after .build/place_skip.txt.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" );
int skip = System.IO.File.Exists( dir + "place_skip.txt" ) ? int.Parse( System.IO.File.ReadAllText( dir + "place_skip.txt" ).Trim() ) : 0, i = 0; bool late = false; var inv = System.Globalization.CultureInfo.InvariantCulture;
string R( float v ) => (float.IsFinite( v ) ? v : 0).ToString( "0.##", inv ); string V( Vector3 v ) => $"[{R( v.x / U )},{R( v.y / U )},{R( v.z / U )}]"; string N( GameObject g ) => g is null ? "" : (g.Root == g ? g.Name : g.Parent.Name + "/" + g.Name);
var sky = new List<Vector3> { Vector3.Up }; for ( int a = 0; a < 8; a++ ) { float t = a * MathF.PI / 4; sky.Add( new Vector3( MathF.Cos( t ), MathF.Sin( t ), 1 ).Normal ); sky.Add( new Vector3( MathF.Cos( t + .4f ), MathF.Sin( t + .4f ), .35f ).Normal ); }
using var w = new System.IO.StreamWriter( dir + "place_objects.jsonl", skip > 0 );
foreach ( var r in s.GetAllComponents<ModelRenderer>().OrderBy( q => q.GameObject.Root.Name ).ToArray() )
{
	if ( i++ < skip ) continue; if ( clock.Elapsed.TotalSeconds > 45 ) { late = true; i--; break; } if ( (i & 63) == 0 ) cancellationToken.ThrowIfCancellationRequested();
	var g = r.GameObject; if ( r.Model is null || r is SkinnedModelRenderer ) continue; var x = g.WorldTransform; var lb = r.Model.Bounds; var wb = lb.Transform( x ); if ( wb.Size.Length > 400 * U ) continue;
	var top = x.PointToWorld( lb.Center.WithZ( lb.Maxs.z ) ); if ( top.z < wb.Maxs.z - 2 ) top = wb.Center.WithZ( wb.Maxs.z ); int open = 0; string over = "";
	for ( int k = 0; k < sky.Count; k++ ) { var h = s.Trace.Ray( top + Vector3.Up * 2, top + Vector3.Up * 2 + sky[k] * 4000 ).IgnoreGameObjectHierarchy( g ).Run(); if ( !h.Hit ) open++; if ( k == 0 ) over = h.Hit ? $"{R( h.Distance / U )} {N( h.GameObject )}" : ""; }
	var d = s.Trace.Ray( wb.Center.WithZ( wb.Mins.z + MathF.Min( 12, wb.Size.z * .5f ) ), wb.Center.WithZ( wb.Mins.z - 200 ) ).IgnoreGameObjectHierarchy( g ).Run();
	var outp = new List<string>(); var up = x.Rotation;
	foreach ( var (n, v) in new[] { ("f", new Vector3( 0, -1, 0 )), ("b", new Vector3( 0, 1, 0 )), ("l", new Vector3( -1, 0, 0 )), ("r", new Vector3( 1, 0, 0 )) } )
	{
		float half = v.x != 0 ? lb.Size.x / 2 : lb.Size.y / 2, side = v.x != 0 ? lb.Size.y / 2 : lb.Size.x / 2; var dirw = (up * v).WithZ( 0 ).Normal; var sidew = new Vector3( -dirw.y, dirw.x, 0 ); float best = 999; string on = "";
		foreach ( float hz in new[] { .25f, .7f, 1.4f } ) foreach ( float sd in new[] { -.6f, 0, .6f } )
		{
			var o = wb.Center.WithZ( wb.Mins.z + hz * U ) + dirw * MathF.Max( 0, half * x.Scale.y - 2 ) + sidew * sd * side; var h = s.Trace.Ray( o, o + dirw * (6 * U) ).IgnoreGameObjectHierarchy( g ).Run();
			float q = h.StartedSolid ? 0 : h.Hit ? (h.Distance - 2) / U : 6; if ( q < best ) { best = MathF.Max( 0, q ); on = h.Hit ? N( h.GameObject ) : ""; }
		}
		outp.Add( $"\"{n}\":{Json.Serialize( new object[] { MathF.Round( best, 2 ), on } ).Replace( "\n", "" ).Replace( "\r", "" )}" );
	}
	string path = ""; for ( var q = g; q is not null && q != s; q = q.Parent ) path = q.Name + (path == "" ? "" : "/" + path);
	var e = x.Rotation; w.WriteLine( $"{{\"i\":{i},\"path\":{Json.Serialize( path )},\"m\":{Json.Serialize( System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ?? r.Model.Name ?? "?" ) )},\"kit\":{((r.Model.ResourcePath ?? "").Contains( "ironvale_kit" ) ? 1 : 0)},\"v\":{Json.Serialize( r.MaterialGroup ?? "" )},\"p\":{V( g.WorldPosition )},\"y\":{R( e.Yaw() )},\"pr\":[{R( e.Pitch() )},{R( e.Roll() )}],\"s\":{R( x.Scale.x )},\"lo\":{V( lb.Mins )},\"hi\":{V( lb.Maxs )},\"wlo\":{V( wb.Mins )},\"whi\":{V( wb.Maxs )},\"open\":{open},\"over\":{Json.Serialize( over )},\"g\":{R( d.Hit ? d.EndPosition.z / U : -999 )},\"on\":{Json.Serialize( N( d.GameObject ) )},{string.Join( ",", outp )}}}" );
}
if ( late ) System.IO.File.WriteAllText( dir + "place_skip.txt", i.ToString() ); else System.IO.File.Delete( dir + "place_skip.txt" ); return new { next = i, late, seconds = clock.Elapsed.TotalSeconds };
