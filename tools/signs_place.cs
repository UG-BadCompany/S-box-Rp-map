// Hangs the signs of signs_make.py under the root "Signs" of the open master and switches off the live texts they replace (tag "signed"; nothing is deleted).
// Safe to run twice. Undo: "off" in .build/signs/mode.txt and run again: the root goes, all texts come back.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" || Game.IsPlaying ) throw new Exception( "open the master scene, not playing" );
using var scope = s.Push(); var clock = System.Diagnostics.Stopwatch.StartNew(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/signs" ); var mode = dir + "/mode.txt"; bool off = System.IO.File.Exists( mode ) && System.IO.File.ReadAllText( mode ).Trim() == "off";
var rows = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( dir + "/place.json" ) ).RootElement.EnumerateArray().ToArray(); var models = new Dictionary<string, Model>();
if ( !off ) foreach ( var e in rows ) { var n = e.GetProperty( "model" ).GetString(); var m = Model.Load( n ); if ( m is null || m.IsError ) throw new Exception( "nothing changed, not compiled yet: " + n ); models[n] = m; }
var texts = s.GetAllObjects( false ).Select( g => g.Components.Get<TextRenderer>( FindMode.EverythingInSelf ) ).Where( t => t is not null ).ToDictionary( t => t.GameObject.Id );
// A text whose area script ran again since the census has a new id: found by its words and place.
var want = new HashSet<Guid>(); var gone = new List<string>(); int all = 0; var byWords = texts.Values.ToLookup( t => t.Text );
foreach ( var q in rows.SelectMany( e => e.GetProperty( "texts" ).EnumerateArray() ) )
{
	all++; var id = q.GetProperty( "id" ).GetGuid(); if ( texts.ContainsKey( id ) ) { want.Add( id ); continue; } var p = q.GetProperty( "at" ).EnumerateArray().Select( v => v.GetSingle() ).ToArray(); var t = byWords[q.GetProperty( "text" ).GetString()].FirstOrDefault( t => (t.WorldPosition - new Vector3( p[0], p[1], p[2] )).Length < 2 );
	if ( t is null ) gone.Add( q.GetProperty( "text" ).GetString() ); else want.Add( t.GameObject.Id );
}
if ( !off && gone.Count > all / 50 ) throw new Exception( $"nothing changed: {gone.Count} of {all} texts are gone, the map has changed since the census: signs_census.cs and signs_make.py again" );
foreach ( var g in s.Children.Where( g => g.Name == "Signs" ).ToArray() ) g.DestroyImmediate();
int back = 0; foreach ( var t in texts.Values.Where( t => t.GameObject.Tags.Has( "signed" ) ) ) { t.Enabled = true; t.GameObject.Tags.Remove( "signed" ); back++; }
int signs = 0, hidden = 0;
if ( !off )
{
	var root = new GameObject( true, "Signs" ); root.Tags.Add( "world" ); root.NetworkMode = NetworkMode.Never; var areas = new Dictionary<string, GameObject>();
	foreach ( var e in rows )
	{
		var area = e.GetProperty( "root" ).GetString(); if ( !areas.TryGetValue( area, out var home ) ) { areas[area] = home = new GameObject( true, "Signs " + area ); home.Parent = root; home.Tags.Add( "world" ); }
		var at = e.GetProperty( "at" ).EnumerateArray().Select( q => q.GetSingle() ).ToArray(); var g = new GameObject( false, $"Signs x{e.GetProperty( "signs" ).GetInt32()}" ); g.Parent = home; g.WorldPosition = new Vector3( at[0], at[1], at[2] ); g.Tags.Add( "world" );
		var r = g.Components.Create<ModelRenderer>(); r.Model = models[e.GetProperty( "model" ).GetString()]; r.RenderType = e.GetProperty( "size" ).GetInt32() == 2 ? ModelRenderer.ShadowRenderType.On : ModelRenderer.ShadowRenderType.Off; g.Enabled = true; signs += e.GetProperty( "signs" ).GetInt32();
	}
	foreach ( var id in want ) { var t = texts[id]; t.Enabled = false; t.GameObject.Tags.Add( "signed" ); hidden++; }
}
var left = s.GetAllComponents<TextRenderer>().Where( t => t.Active && !string.IsNullOrWhiteSpace( t.Text ) ).Select( t => t.GameObject.Root.Name + ": " + t.Text.Replace( "\n", " / " ) ).ToArray();
return new { gone, off, objects = off ? 0 : rows.Length, signs, textsOff = hidden, broughtBack = back, stillLive = left.Length, live = left.Take( 40 ), seconds = clock.Elapsed.TotalSeconds };
