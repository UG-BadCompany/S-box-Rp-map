// Can a player reach every key of the cinema panel? The same look as the engine's player controller (ray, then balls of 2 and 4 units, 130 units long, first solid thing counts), from many places. Reads only.
// Run: python sb.py cs cinema_check.cs   In the master and, after each bake, in the play scene. Must say 0 wrong.
const float U = 39.37008f; var sc = Editor.SceneEditorSession.Active.Scene; using var scope = sc.Push(); var o = new List<string>(); int wrong = 0, tried = 0;
var ty = TypeLibrary.GetType( "IronvaleTheater" ).TargetType; var c = sc.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType() == ty ); T Get<T>( string n ) => (T)ty.GetProperty( n ).GetValue( c );
var keys = Get<List<GameObject>>( "PostButtons" ); var states = Get<List<Model>>( "StateModels" ); var sign = Get<ModelRenderer>( "StateSign" );
if ( keys.Count != 9 || keys.Any( k => !k.IsValid() || k.Components.Get<Sandbox.Mapping.Button>() is null || k.Components.Get<Collider>() is null ) ) { wrong++; o.Add( $"keys: {keys.Count}, broken {keys.Count( k => !k.IsValid() )}" ); }
if ( states.Count != 9 || states.Any( m => m is null || m.IsError ) || !sign.IsValid() ) { wrong++; o.Add( "display broken" ); }
if ( c.GameObject.NetworkMode != NetworkMode.Object ) { wrong++; o.Add( "the cinema is no network object" ); }
GameObject Look( Vector3 eye, Vector3 dir )
{
	float reach = 130; foreach ( float r in new[] { 0f, 2f, 4f } )
	{
		float len = reach - r; if ( len <= 0 ) break; var q = sc.Trace.Ray( eye, eye + dir * len ); if ( r > 0 ) q = q.Radius( r ); var t = q.HitTriggers().Run(); if ( !t.Hit ) continue;
		for ( var g = t.Collider?.GameObject ?? t.GameObject; g is not null && g is not Scene; g = g.Parent ) if ( g.Components.Get<Sandbox.Mapping.Button>() is not null ) return g; if ( r == 0 ) reach = t.Distance;
	}
	return null;
}
foreach ( var k in keys.Where( k => k.IsValid() ) )
{
	var m = k.Components.Get<ModelRenderer>().Bounds.Center; var front = k.WorldRotation * new Vector3( 0, -1, 0 ); var side = Vector3.Cross( front, Vector3.Up ); int bad = 0;
	foreach ( float away in new[] { .6f, 1.0f, 1.6f, 2.2f } ) foreach ( float aside in new[] { -.7f, -.3f, 0f, .3f, .7f } ) foreach ( float high in new[] { 1.05f, 1.62f } ) foreach ( float off in new[] { 0f, 1.2f, -1.2f } )
	{
		var eye = (m + front * away * U + side * aside * U).WithZ( 44.2f * U + high * U ); if ( sc.Trace.Ray( eye, eye + Vector3.Up ).Run().StartedSolid ) continue; tried++; var got = Look( eye, (m + side * off - eye).Normal ); if ( got != k ) { bad++; if ( bad == 1 ) o.Add( $"{k.Name}: from {away} m, aside {aside}, eye {high}: meets {got?.Name ?? "nothing"}" ); }
	}
	wrong += bad;
}
o.Add( $"{tried} looks at {keys.Count} keys, {wrong} wrong" ); return string.Join( "\n", o );
