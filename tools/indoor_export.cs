// Read-only: every prop with its surroundings, for the offline placement rules in indoor_rules.py. Indoor placement inspector.
// For each model object: pose, local bounds, "roof" (metres to the first solid thing above), "encl" (how many of 8 level rays end within 15 m), and for each of its own four sides
// (-y +x +y -x, model axes) at two heights: free distance from its side to the first thing, and to the first wall (editable mesh, models ignored), with names.
// Writes .build/indoor_objs.jsonl (props), .build/indoor_marks.jsonl (doors, lamps, text). Resumes from .build/indoor_at.txt; 40 s a run.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); string atFile = dir + "indoor_at.txt";
int start = System.IO.File.Exists( atFile ) ? int.Parse( System.IO.File.ReadAllText( atFile ) ) : 0;
float R( float v ) => float.IsFinite( v ) ? MathF.Round( v, 3 ) : 0; float[] V( Vector3 v ) => new[] { R( v.x / U ), R( v.y / U ), R( v.z / U ) };
string P( GameObject g ) { var l = new List<string>(); for ( var q = g; q is not null && q != s; q = q.Parent ) l.Insert( 0, q.Name ); return string.Join( "/", l ); }
var all = s.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && r.GetType().Name == "ModelRenderer" ).Where( r => { var n = r.GameObject.Root.Name; return !n.Contains( "Display" ) && !n.Contains( "Test" ) && !n.StartsWith( "Nature" ); } )
	.OrderBy( r => r.GameObject.Root.Name ).ThenBy( r => r.WorldPosition.x ).ThenBy( r => r.WorldPosition.y ).ThenBy( r => r.WorldPosition.z ).ToArray();
if ( start == 0 )
{
	using var mw = new System.IO.StreamWriter( dir + "indoor_marks.jsonl" );
	foreach ( var g in s.GetAllObjects( true ) )
	{
		foreach ( var c in g.Components.GetAll( FindMode.EnabledInSelf ) )
		{
			if ( c.GetType().Name == "Door" ) mw.WriteLine( System.Text.Json.JsonSerializer.Serialize( new { k = "door", path = P( g ), p = V( g.WorldPosition ), yaw = R( g.WorldRotation.Yaw() ), c = V( g.GetBounds().Center ), s = V( g.GetBounds().Size ) } ) );
			else if ( c is PointLight l ) mw.WriteLine( System.Text.Json.JsonSerializer.Serialize( new { k = "lamp", path = P( g ), p = V( g.WorldPosition ), r = R( l.Radius / U ) } ) );
			else if ( c is TextRenderer t ) mw.WriteLine( System.Text.Json.JsonSerializer.Serialize( new { k = "text", path = P( g ), p = V( g.WorldPosition ), yaw = R( g.WorldRotation.Yaw() ), t = t.TextScope.Text } ) );
		}
	}
}
SceneTraceResult Tr( Vector3 a, Vector3 b, GameObject self, bool wall )
{
	var t = s.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( self ); var h = t.Run();
	for ( int k = 0; wall && k < 6 && h.Hit && h.Component is not MeshComponent && h.Component is not Terrain && h.GameObject is not null; k++ ) { t = t.IgnoreGameObjectHierarchy( h.GameObject ); h = t.Run(); }
	return h;
}
var axes = new[] { new Vector3( 0, -1, 0 ), new Vector3( 1, 0, 0 ), new Vector3( 0, 1, 0 ), new Vector3( -1, 0, 0 ) }; int n = start, indoor = 0;
using ( var w = new System.IO.StreamWriter( dir + "indoor_objs.jsonl", start > 0 ) )
for ( ; n < all.Length && clock.Elapsed.TotalSeconds < 40; n++ )
{
	if ( (n & 127) == 0 ) cancellationToken.ThrowIfCancellationRequested();
	var r = all[n]; var g = r.GameObject; var x = g.WorldTransform; var lb = r.Model.Bounds; var wb = lb.Transform( x ); var c = wb.Center;
	var up = Tr( c.WithZ( wb.Maxs.z + .5f ), c.WithZ( wb.Maxs.z + 16 * U ), g, true ); if ( !up.Hit ) up = Tr( c, c + Vector3.Up * 16 * U, g, true );
	float roof = up.Hit ? up.Distance / U : -1; bool terr = up.Component is Terrain; int encl = 0;
	if ( up.Hit ) for ( int k = 0; k < 8; k++ ) { var d = Rotation.FromYaw( k * 45 + 7 ) * Vector3.Forward; var h = Tr( c.WithZ( wb.Mins.z + 1.2f * U ), c.WithZ( wb.Mins.z + 1.2f * U ) + d * 15 * U, g, true ); if ( h.Hit ) encl++; }
	object[] side = null; object[] back = null; var dn = Tr( c.WithZ( wb.Mins.z + 3 ), c.WithZ( wb.Mins.z - 4 * U ), g, false ); var dw = Tr( c.WithZ( wb.Mins.z + 3 ), c.WithZ( wb.Mins.z - 4 * U ), g, true ); bool inn = up.Hit && encl >= 5;
	if ( inn )
	{
		indoor++; var list = new List<object>();
		foreach ( var a in axes )
		{
			float half = MathF.Abs( a.x ) > 0 ? lb.Size.x / 2 : lb.Size.y / 2; half *= x.Scale.x;
			foreach ( float f in new[] { .15f, .6f } )
			{
				var o = x.PointToWorld( lb.Center.WithZ( lb.Mins.z + lb.Size.z * f ) ); var d = (g.WorldRotation * a).WithZ( 0 ).Normal; var h = Tr( o, o + d * (half + 6 * U), g, false ); var hw = h.Hit && h.Component is not MeshComponent ? Tr( o, o + d * (half + 6 * U), g, true ) : h;
				list.Add( new object[] { h.Hit ? R( (h.Distance - half) / U ) : 9, h.Hit ? h.GameObject?.Name : "", hw.Hit ? R( (hw.Distance - half) / U ) : 9, hw.Hit ? hw.GameObject?.Name : "" } );
			}
		}
		side = list.ToArray(); bool kit = r.Model.ResourcePath.Contains( "ironvale_kit" ); var bl = new List<object>();
		foreach ( var (u, v) in new[] { (-.42f, .1f), (.42f, .1f), (-.42f, .9f), (.42f, .9f), (0f, .5f) } )
		{	// from the front plane of the piece through its back: how far behind the back is the wall there?
			var q = kit ? new Vector3( lb.Center.x + u * lb.Size.x, lb.Mins.y - 1, lb.Mins.z + v * lb.Size.z ) : new Vector3( lb.Maxs.x + 1, lb.Center.y + u * lb.Size.y, lb.Mins.z + v * lb.Size.z ); float deep = ((kit ? lb.Size.y : lb.Size.x) + 1) * x.Scale.x; var o = x.PointToWorld( q ); var d = (g.WorldRotation * (kit ? new Vector3( 0, 1, 0 ) : new Vector3( -1, 0, 0 ))).Normal; var h = Tr( o, o + d * (deep + 1.5f * U), g, true ); bl.Add( new object[] { h.Hit ? R( (h.Distance - deep) / U ) : 9, h.Hit ? h.GameObject?.Name : "" } );
		}
		back = bl.ToArray();
	}
	var cu = Tr( c.WithZ( wb.Mins.z + 1 ), c.WithZ( wb.Maxs.z - .4f ), g, true ); var cd = Tr( c.WithZ( wb.Maxs.z - .4f ), c.WithZ( wb.Mins.z + 1 ), g, true ); string cut = inn && wb.Size.z > 6 && (cu.Hit || cd.Hit) ? $"{(cu.Hit ? cu.GameObject : cd.GameObject)?.Name} at z {(cu.Hit ? cu.EndPosition.z : cd.EndPosition.z) / U:0.00}" : null; var ang = g.WorldRotation;
	w.WriteLine( System.Text.Json.JsonSerializer.Serialize( new { i = n, path = P( g ), m = System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ), kit = r.Model.ResourcePath.Contains( "ironvale_kit" ), v = r.MaterialGroup, p = V( g.WorldPosition ), r = new[] { R( ang.Pitch() ), R( ang.Yaw() ), R( ang.Roll() ) }, s = R( g.WorldScale.x ), lo = V( lb.Mins ), hi = V( lb.Maxs ), wlo = V( wb.Mins ), whi = V( wb.Maxs ), roof = R( roof ), terr, encl, inn, down = dn.Hit ? R( dn.Distance / U - .0762f ) : 9, on = dn.GameObject?.Name, floor = dw.Hit ? R( dw.Distance / U - .0762f ) : 9, side, back, cut } ) );
}
System.IO.File.WriteAllText( atFile, n.ToString() ); return new { done = n, of = all.Length, indoor, seconds = clock.Elapsed.TotalSeconds };
