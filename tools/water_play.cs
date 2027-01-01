// Cheap water in the PLAY scene (scenes/ironvale_play.scene, open and not playing). Run after every bake: python sb.py cs water_play.cs, then save and compile the play scene. Safe to run again.
// Why: the engine draws the whole scene a second time for every active WaterBody, wherever it is. The sea keeps its real water; Corrow Lake and the cavern pool get a plain moving surface
// (water_models.py) and a swimming volume of the same size. Assets/scripts/ironvale_water.csx brings the real water back for a player who is near. The master scene stays as it is.
const float U = 39.37008f; var ses = Editor.SceneEditorSession.Active; var s = ses.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_play.scene" || Game.IsPlaying ) throw new Exception( "open scenes/ironvale_play.scene, not playing" );
using var scope = s.Push(); var type = TypeLibrary.GetType( "IronvaleWater" ) ?? throw new Exception( "ironvale_water.csx did not compile" ); var report = new List<string>();
foreach ( var g in s.GetAllObjects( false ).Where( g => g.Name == "Cheap Water" && g.Parent == s ).ToArray() ) g.DestroyImmediate();
var root = new GameObject( true, "Cheap Water" ); root.NetworkMode = NetworkMode.Snapshot; root.Tags.Add( "world" );
var real = new List<GameObject>(); var plain = new List<GameObject>(); var swim = new List<GameObject>(); var mid = new List<Vector3>(); var half = new List<Vector2>(); var near = new List<float>(); var top = new List<float>();
var bodies = s.GetAllObjects( false ).SelectMany( g => g.Components.GetAll<WaterBody>( FindMode.EverythingInSelf ) ).ToArray();
foreach ( var (name, model, reach, up) in new[] { ("Corrow Lake", "water_lake", 90f, 150f), ("Cavern pool", "water_pool", 35f, 14f) } )
{
	var b = bodies.FirstOrDefault( w => w.GameObject.Name == name ) ?? throw new Exception( "no WaterBody " + name ); var g = b.GameObject; if ( g.Components.Count > 1 || g.Children.Any( c => !c.Flags.Contains( GameObjectFlags.NotSaved ) ) ) report.Add( name + ": has more than the water on it" );
	var m = Model.Load( $"models/ironvale_living/{model}.vmdl" ); if ( m is null || m.IsError ) throw new Exception( model + ".vmdl: run water_models.py and living_compile.cs" ); var size = b.Size; if ( (new Vector2( m.Bounds.Size.x, m.Bounds.Size.y ) - size).Length > 2 ) throw new Exception( $"{model} is {m.Bounds.Size}, the water {size}" );
	var at = g.WorldPosition; var p = new GameObject( true, name + " surface" ); p.Parent = root; p.WorldPosition = at; p.WorldRotation = g.WorldRotation; p.Tags.Add( "world" ); var r = p.Components.Create<ModelRenderer>(); r.Model = m; r.RenderType = ModelRenderer.ShadowRenderType.Off;
	var v = new GameObject( false, name + " swimming" ); v.Parent = root; v.WorldPosition = at; v.WorldRotation = g.WorldRotation; v.Tags.Add( "water" ); var c = v.Components.Create<BoxCollider>(); c.IsTrigger = true; c.Static = true; c.Scale = new Vector3( size.x, size.y, b.Depth ); c.Center = new Vector3( 0, 0, -b.Depth / 2 ); v.Components.Create<WaterVolume>(); v.Enabled = true;
	b.Enabled = true; g.Enabled = false; foreach ( var q in new[] { p, v, g } ) q.NetworkMode = NetworkMode.Snapshot;
	real.Add( g ); plain.Add( p ); swim.Add( v ); mid.Add( at ); half.Add( size / 2 ); near.Add( reach * U ); top.Add( up * U ); report.Add( $"{name}: {size.x / U:0} x {size.y / U:0} m at {at / U}, {b.Depth / U:0.0} m deep, real water within {reach} m" );
}
var w = root.Components.Create( type, false ); void Set( string n, object v ) => w.GetType().GetProperty( n ).SetValue( w, v ); Set( "RealWaters", real ); Set( "PlainWaters", plain ); Set( "SwimBoxes", swim ); Set( "WaterMiddles", mid ); Set( "WaterHalves", half ); Set( "NearReach", near ); Set( "TopReach", top ); w.Enabled = true;
ses.HasUnsavedChanges = true; report.Add( "active WaterBody left: " + string.Join( ", ", s.GetAllComponents<WaterBody>().Select( q => q.GameObject.Name ) ) ); return string.Join( "\n", report );
