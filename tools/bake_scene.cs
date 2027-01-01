// Step 2 of 2, run by bake.py on scenes/ironvale_play.scene, a fresh copy of the master: swaps editable meshes for the baked models and saves.
var ses = Editor.SceneEditorSession.Active; var s = ses.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_play.scene" || Game.IsPlaying ) throw new Exception( "open scenes/ironvale_play.scene, not playing" );
using var scope = s.Push(); foreach ( var g in s.Children.Where( g => g.Name == "Block" || g.Name.Contains( "Display" ) || g.Name.EndsWith( " Test" ) ).ToArray() ) g.DestroyImmediate();   // loose hand-drawn shapes stay in the master, never in the played copy
var work = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/bake" ); var clock = System.Diagnostics.Stopwatch.StartNew();
var byId = s.GetAllObjects( false ).ToDictionary( g => g.Id ); int swapped = 0, removed = 0; var grounds = new Dictionary<string, int>();
// The box of the original counts points that belong to no face (left where faces were taken away); a model with a far level does not. True if the model holds every face of its source text (30 Dec: five such models).
bool OnlyLoosePoints( Model model )
{
	var t = System.IO.File.ReadAllText( Editor.AssetSystem.FindByPath( model.ResourcePath ).AbsolutePath ); var inv = System.Globalization.CultureInfo.InvariantCulture; var need = new BBox(); bool any = false; int loose = 0;
	foreach ( var part in t.Split( "_class = \"RenderPrimitiveMesh\"" ).Skip( 1 ) )
	{
		int j = part.IndexOf( "position_3d" ), k = part.IndexOf( "face_vertices_stream_data" ); if ( j < 0 || k < j ) return false; var v = System.Text.RegularExpressions.Regex.Matches( part[j..k], @"\[\s*(-?[\d.eE+-]+),\s*(-?[\d.eE+-]+),\s*(-?[\d.eE+-]+)\s*\]" ).Select( m => new Vector3( float.Parse( m.Groups[1].Value, inv ), float.Parse( m.Groups[2].Value, inv ), float.Parse( m.Groups[3].Value, inv ) ) ).ToArray(); var used = new HashSet<int>();
		foreach ( System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches( part, @"vertices =\s*\[([\d,\s]+)\]" ) ) foreach ( var n in m.Groups[1].Value.Split( ',', StringSplitOptions.RemoveEmptyEntries ) ) if ( int.TryParse( n.Trim(), out int q ) ) used.Add( q );
		loose += v.Length - used.Count; foreach ( int q in used ) { if ( q >= v.Length ) return false; if ( !any ) { need = new BBox( v[q], v[q] ); any = true; } else need = need.AddPoint( v[q] ); }
	}
	return any && loose > 0 && (model.Bounds.Mins - need.Mins).Length + (model.Bounds.Maxs - need.Maxs).Length < 1f;
}
foreach ( var f in System.IO.Directory.GetFiles( work, "*.json" ) ) foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( f ) ).RootElement.EnumerateArray() )
{
	System.Text.Json.JsonElement P( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
	var model = Model.Load( P( "model" ).GetString() ); if ( model is null || model.IsError ) throw new Exception( "missing " + P( "model" ).GetString() );
	var b = P( "box" ).EnumerateArray().Select( x => x.GetSingle() ).ToArray(); if ( (model.Bounds.Mins - new Vector3( b[0], b[1], b[2] )).Length + (model.Bounds.Maxs - new Vector3( b[3], b[4], b[5] )).Length > 1f && !OnlyLoosePoints( model ) ) throw new Exception( "size differs from the original: " + model.ResourcePath );
	var ids = P( "objects" ).EnumerateArray().Select( x => x.GetGuid() ).ToArray(); if ( !byId.TryGetValue( ids[0], out var go ) ) throw new Exception( "object not found: bake the models again" );
	var t = P( "tint" ).EnumerateArray().Select( x => x.GetSingle() ).ToArray(); bool still = P( "fixedInPlace" ).GetBoolean();
	go.Components.Get<MeshComponent>( FindMode.EverythingInSelf ).Destroy();
	var r = go.Components.Create<ModelRenderer>(); r.Model = model; r.Tint = new Color( t[0], t[1], t[2], t[3] ); r.RenderType = Enum.Parse<ModelRenderer.ShadowRenderType>( P( "shadow" ).GetString() );
	if ( P( "solid" ).GetBoolean() ) { var c = go.Components.Create<ModelCollider>(); c.Model = model; c.Static = still; var kind = P( "ground" ).GetString(); if ( kind != "" ) { c.Surface = ResourceLibrary.Get<Surface>( $"surfaces/ironvale/{kind}.surface" ) ?? throw new Exception( "no surface " + kind + ": run make_surfaces.py and drive.cs" ); grounds[kind] = grounds.GetValueOrDefault( kind ) + 1; } }
	// The rotation is already in the baked geometry. Position is untouched, so parts still swing about their parent hinge.
	go.WorldRotation = Rotation.Identity; go.WorldScale = 1;
	swapped++; foreach ( var id in ids.Skip( 1 ) ) if ( byId.TryGetValue( id, out var extra ) ) { extra.DestroyImmediate(); removed++; }
}
// Printed lettering replaces the live text objects (bake_text.cs).
int texts = 0, lettering = 0;
if ( System.IO.File.Exists( work + "/lettering.txt" ) )
{
	var signRoot = new GameObject( true, "Sign Lettering" ); signRoot.Tags.Add( "world" );
	foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( work + "/lettering.txt" ) ).RootElement.EnumerateArray() )
	{
		System.Text.Json.JsonElement P( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
		var model = Model.Load( P( "model" ).GetString() ); if ( model is null || model.IsError ) throw new Exception( "missing " + P( "model" ).GetString() );
		var at = P( "position" ).EnumerateArray().Select( x => x.GetSingle() ).ToArray(); var door = P( "door" ).GetGuid();
		var g = new GameObject( false, "Lettering" ); g.Parent = door != Guid.Empty && byId.TryGetValue( door, out var leaf ) ? leaf : signRoot; g.WorldPosition = new Vector3( at[0], at[1], at[2] ); g.WorldRotation = Rotation.Identity; g.WorldScale = 1; g.Tags.Add( "world" );
		// the live text takes its colour as seen on screen, a tint counts in light
		var r = g.Components.Create<ModelRenderer>(); r.Model = model; var ink = P( "tint" ).EnumerateArray().Select( x => x.GetSingle() ).ToArray(); r.Tint = new Color( MathF.Pow( ink[0], 2.2f ), MathF.Pow( ink[1], 2.2f ), MathF.Pow( ink[2], 2.2f ) ); r.RenderType = ModelRenderer.ShadowRenderType.Off; g.Enabled = true; lettering++;
	}
	foreach ( var t in s.GetAllObjects( false ).SelectMany( g => g.Components.GetAll<TextRenderer>( FindMode.EverythingInSelf ) ).ToArray() ) { var g = t.GameObject; t.Destroy(); texts++; if ( g.Children.Count == 0 && g.Components.Count <= 1 ) g.Destroy(); }
}
// Small props and light fittings cast no shadow: nobody misses it, and each one is another draw call for the sun.
int unshadowed = 0; foreach ( var r in s.GetAllComponents<ModelRenderer>().ToArray() ) { if ( r.Model is null || r.RenderType == ModelRenderer.ShadowRenderType.Off ) continue; var n = r.Model.Name; if ( r.Bounds.Size.Length < 26 || n.Contains( "ironvale_kit/light_" ) && !n.Contains( "light_post" ) ) { r.RenderType = ModelRenderer.ShadowRenderType.Off; unshadowed++; } }
await System.Threading.Tasks.Task.Delay( 200 );
int left = s.GetAllComponents<MeshComponent>().Count();
foreach ( var g in s.GetAllObjects( false ).Where( g => g.NetworkMode == NetworkMode.Never && g.Name != "editor_camera" ).ToArray() ) g.NetworkMode = NetworkMode.Snapshot;
// Each door is its own network object, otherwise only the person who opened it sees it open.
int doors = 0; foreach ( var d in s.GetAllComponents<Sandbox.Mapping.Door>().ToArray() ) { d.GameObject.NetworkMode = NetworkMode.Object; doors++; }
var file = Editor.AssetSystem.FindByPath( "scenes/ironvale_play.scene" ).AbsolutePath; var before = System.IO.File.GetLastWriteTimeUtc( file ); ses.HasUnsavedChanges = true; ses.Save( false );
if ( System.IO.File.GetLastWriteTimeUtc( file ) <= before ) throw new Exception( "not written" );
if ( texts > 0 && lettering == 0 ) throw new Exception( "no letters were placed" );
return new { grounds, unshadowed, swapped, removed, texts, lettering, doors, editableMeshesLeft = left, objects = s.GetAllObjects( true ).Count(), megabytes = new System.IO.FileInfo( file ).Length / 1048576f, seconds = clock.Elapsed.TotalSeconds };
