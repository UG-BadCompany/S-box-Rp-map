// Read-only: doors and lettering of the master scene for the outdoor placement rules -> .build/place_doors.jsonl, .build/place_texts.jsonl (metres; text front = direction it is read from).
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var inv = System.Globalization.CultureInfo.InvariantCulture; int nd = 0, nt = 0;
string R( float v ) => (float.IsFinite( v ) ? v : 0).ToString( "0.##", inv ); string V( Vector3 v ) => $"[{R( v.x / U )},{R( v.y / U )},{R( v.z / U )}]"; string N( GameObject g ) => g is null ? "" : (g.Root == g ? g.Name : g.Parent.Name + "/" + g.Name);
string Path( GameObject g ) { string p = ""; for ( var q = g; q is not null && q != s; q = q.Parent ) p = q.Name + (p == "" ? "" : "/" + p); return p; }
using ( var w = new System.IO.StreamWriter( dir + "place_doors.jsonl" ) ) foreach ( var g in s.GetAllObjects( true ) )
{
	if ( !g.Components.GetAll( FindMode.EverythingInSelf ).Any( c => c.GetType().Name == "Door" ) ) continue; var b = g.GetBounds(); nd++;
	w.WriteLine( $"{{\"path\":{Json.Serialize( Path( g ) )},\"p\":{V( g.WorldPosition )},\"y\":{R( g.WorldRotation.Yaw() )},\"lo\":{V( b.Mins )},\"hi\":{V( b.Maxs )}}}" );
}
using ( var w = new System.IO.StreamWriter( dir + "place_texts.jsonl" ) ) foreach ( var t in s.GetAllComponents<TextRenderer>() )
{
	var g = t.GameObject; var f = g.WorldRotation.Backward; var p = g.WorldPosition + f * 3; int open = 0; for ( int k = 0; k < 9; k++ ) { float a = k * MathF.PI / 4; if ( !s.Trace.Ray( p, p + (k == 8 ? Vector3.Up : new Vector3( MathF.Cos( a ), MathF.Sin( a ), 1 ).Normal) * 4000 ).Run().Hit ) open++; }
	var h = s.Trace.Ray( p, p + f * 12 * U ).Run(); var d = s.Trace.Ray( p, p - Vector3.Up * 40 * U ).Run(); nt++; if ( (nt & 63) == 0 ) cancellationToken.ThrowIfCancellationRequested();
	w.WriteLine( $"{{\"path\":{Json.Serialize( Path( g ) )},\"t\":{Json.Serialize( t.TextScope.Text ?? "" ).Replace( "\n", " " )},\"p\":{V( g.WorldPosition )},\"front\":{R( MathF.Atan2( f.y, f.x ) * 57.29578f )},\"cap\":{R( t.Scale * .7f * t.TextScope.FontSize / U )},\"open\":{open},\"free\":{R( h.Hit ? h.Distance / U : 12 )},\"at\":{Json.Serialize( h.Hit ? N( h.GameObject ) : "" )},\"up\":{R( d.Hit ? d.Distance / U : 99 )}}}" );
}
return new { nd, nt };
