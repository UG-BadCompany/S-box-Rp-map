// Fits the radius of lamps to their rooms, so that they no longer shine through walls, floors and ground. Works on the open scene, any time, safe to run twice.
// After the last area script and BEFORE living.cs:   python sb.py cs lamp_leaks.cs   (until "done"),   python lamp_table.py,   python sb.py cs lamp_fix.cs
// A lamp that has been fitted carries the tag "lamp_fitted" and is left alone from then on; an area script that runs again makes new lamps without the tag.
// Old values: .build/lamp_fix_old.txt (id, radius, colour). .build/lamp_fix_mode.txt with "undo" puts them back.
const float U = 39.37008f; var ses = Editor.SceneEditorSession.Active; var sc = ses.Scene; if ( sc.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "open the master scene" ); using var scope = sc.Push();
var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build" ); string P( string n ) => System.IO.Path.Combine( dir, n ); var inv = System.Globalization.CultureInfo.InvariantCulture; float F( string s ) => float.Parse( s, inv );
var lights = sc.GetAllObjects( false ).SelectMany( g => g.Components.GetAll<PointLight>( FindMode.EverythingInSelf ) ).GroupBy( l => l.GameObject.Id.ToString() ).ToDictionary( g => g.Key, g => g.First() ); int done = 0, lost = 0;
if ( System.IO.File.Exists( P( "lamp_fix_mode.txt" ) ) && System.IO.File.ReadAllText( P( "lamp_fix_mode.txt" ) ).Trim() == "undo" )
{
	foreach ( var row in System.IO.File.ReadAllLines( P( "lamp_fix_old.txt" ) ).Reverse() ) { var q = row.Split( ' ' ); if ( !lights.TryGetValue( q[0], out var l ) || !l.Tags.Has( "lamp_fitted" ) ) { lost++; continue; } l.Radius = F( q[1] ); l.LightColor = new Color( F( q[2] ), F( q[3] ), F( q[4] ), F( q[5] ) ); done++; }
	foreach ( var l in lights.Values ) l.Tags.Remove( "lamp_fitted" ); ses.HasUnsavedChanges = true; return $"put back {done}, gone {lost}";
}
var old = new List<string>(); foreach ( var row in System.IO.File.ReadAllLines( P( "lamp_plan.txt" ) ) )
{
	var q = row.Split( ' ' ); if ( !lights.TryGetValue( q[0], out var l ) || l.Tags.Has( "lamp_fitted" ) || MathF.Abs( l.Radius / U - F( q[4] ) ) > .02f ) { lost++; continue; }
	var c = l.LightColor; old.Add( string.Join( " ", new[] { q[0] }.Concat( new[] { l.Radius, c.r, c.g, c.b, c.a }.Select( v => v.ToString( "0.#####", inv ) ) ) ) ); float f = F( q[6] );
	l.Radius = F( q[5] ) * U; l.LightColor = new Color( c.r * f, c.g * f, c.b * f, c.a ); l.Tags.Add( "lamp_fitted" ); done++;
}
System.IO.File.AppendAllLines( P( "lamp_fix_old.txt" ), old ); ses.HasUnsavedChanges = true; return $"fitted {done} lamps, {lost} already fitted or gone since the measurement; now run living.cs";
