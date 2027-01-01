// Replaces the engine's low-detail background vehicles (vista_*) in the open master scene by the parked cars of kit_cars.py and the lorries of kit_plant.py, in place: same object, same parent,
// same heading, wheels on the ground. Shape and colour follow from the position, so a second run gives the same street; a run without vista vehicles changes nothing.
// Order: after the last area script, before split_planes.cs. Run: python sb.py cs lib.cs swap_cars.cs   then look at swap_cars_check.cs
var skipRoots = new HashSet<string> { "Hidden Places" };   // other agents own these; take a name out to include it
// By hand, found with swap_cars_check.cs: original position in metres -> shift along x and y, or NaN to leave the car out.
var byHand = new Dictionary<(int x, int y), (float dx, float dy)> { };
var shapes = new Dictionary<string, (string[] id, string[] colours, float w, float l, float h, float axle)>
{
	["car_saloon"] = (null, "default navy claret graphite stone bottle white".Split( ' ' ), 1.76f, 4.62f, 1.42f, 1.33f), ["car_estate"] = (null, "default stone graphite bottle silver claret".Split( ' ' ), 1.76f, 4.70f, 1.46f, 1.34f), ["car_hatch"] = (null, "default brick slate ochre black olive".Split( ' ' ), 1.64f, 3.90f, 1.41f, 1.17f),
	["car_pickup"] = (null, "default brick olive stone black white".Split( ' ' ), 1.86f, 5.35f, 1.74f, 1.62f), ["car_van"] = (null, "default navy silver ochre graphite".Split( ' ' ), 1.92f, 5.08f, 2.08f, 1.52f), ["truck_tractor"] = (null, "default red white".Split( ' ' ), 2.45f, 5.7f, 3.3f, 1.6f), ["trailer_low"] = (null, "default dark".Split( ' ' ), 2.5f, 9.6f, .95f, 3.6f),
};
// Nothing is touched before every model and every colour is known to load.
var ready = new Dictionary<string, Model>(); var missing = new List<string>(); foreach ( var (id, s) in shapes ) { var m = Model.Load( $"models/ironvale_kit/{id}.vmdl" ); if ( m is null || m.IsError || (m.Physics?.Parts.Count ?? 0) == 0 ) { missing.Add( id ); continue; } ready[id] = m; foreach ( var k in s.colours ) if ( k != "default" && !Enumerable.Range( 0, m.MaterialGroupCount ).Any( i => m.GetMaterialGroupName( i ) == k ) ) missing.Add( id + ":" + k ); }
if ( missing.Count > 0 ) return new { nothingChanged = true, missing };
string Of( ModelRenderer r ) => System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? r.Model?.Name ?? "" );
var all = scene.GetAllObjects( false ).Select( g => g.Components.Get<ModelRenderer>( FindMode.EverythingInSelf ) ).Where( r => r is not null && r.GetType() == typeof( ModelRenderer ) && r.Model is not null ).ToArray();
bool Off( ModelRenderer r ) => r.GameObject.Tags.Has( "parked" ) && !r.GameObject.Enabled;   // left out by an earlier run: tried again
string Kind( ModelRenderer r ) => !Off( r ) ? Of( r ) : Of( r ) switch { "car_van" => "vista_van", "car_pickup" => "vista_pickup", "truck_tractor" => "vista_truck", "trailer_low" => "vista_flatbed", _ => "vista_car" };
const string kinds = " vista_car vista_van vista_pickup vista_truck vista_flatbed ";
var placed = all.Where( r => r.GameObject.Enabled && shapes.ContainsKey( Of( r ) ) ).Select( r => (id: Of( r ), colour: string.IsNullOrEmpty( r.MaterialGroup ) ? "default" : r.MaterialGroup, at: r.WorldPosition / U) ).ToList();
var old = all.Where( r => kinds.Contains( " " + Kind( r ) + " " ) && !skipRoots.Contains( r.GameObject.Root.Name ) ).OrderBy( r => Kind( r ) == "vista_flatbed" ? 0 : 1 ).ThenBy( r => MathF.Round( r.WorldPosition.x / U, 1 ) ).ThenBy( r => MathF.Round( r.WorldPosition.y / U, 1 ) ).ToArray();
// Some area scripts stood a plain box into the old shells, as an object of its own: the new cars are solid themselves.
var boxes = scene.GetAllComponents<BoxCollider>().Where( b => !b.IsTrigger && b.GameObject.Components.Get<ModelRenderer>( FindMode.EverythingInSelf ) is null && b.GameObject.Children.Count == 0 && b.GameObject.Components.Get<MeshComponent>( FindMode.EverythingInSelf ) is null ).Select( b => (b, at: b.WorldTransform.PointToWorld( b.Center ) / U, s: b.Scale * b.WorldScale / U) ).Where( q => MathF.Max( q.s.x, q.s.y ) is > 2.4f and < 10.5f && MathF.Min( q.s.x, q.s.y ) is > 1.2f and < 3f && q.s.z is > .4f and < 3.4f ).ToList(); int boxesGone = 0;
var moved = new List<string>(); var left = new List<string>(); var notes = new List<string>(); var count = new Dictionary<string, int>(); int skipped = all.Count( r => kinds.Contains( " " + Of( r ) + " " ) && skipRoots.Contains( r.GameObject.Root.Name ) );
foreach ( var r in all ) if ( Of( r ) == "trailer_low" && r.GameObject.Tags.Has( "parked" ) ) r.GameObject.Tags.Add( "parkedtrailer" );
// Cars with lettering or a light bar that the area script built round the old shell: they keep place and height, whatever stands on them.
var police = scene.GetAllComponents<TextRenderer>().Where( q => (q.TextScope.Text ?? "") == "POLICE" ).Select( q => q.WorldPosition / U ).ToArray(); bool Police( Vector3 at ) => police.Any( q => (q - at).WithZ( 0 ).Length < 1.25f && MathF.Abs( q.z - at.z - .7f ) < .7f );
foreach ( var r in old )
{
	cancellationToken.ThrowIfCancellationRequested(); var g = r.GameObject; string was = Kind( r ); bool again = Off( r ); var o = g.WorldPosition / U; var look = (again ? g.WorldRotation * Rotation.FromYaw( -90 ) : g.WorldRotation).Forward.WithZ( 0 ).Normal; if ( again ) g.Enabled = true; var side = new Vector3( -look.y, look.x, 0 ); float floor = o.z + (again ? 0 : r.Model.Bounds.Mins.z / U); string where = $"{g.Root.Name} {was} {o.x:0.0},{o.y:0.0},{floor:0.00}";
	var c0 = o + look * (was == "vista_flatbed" && !again ? -4.55f : 0); int seed = Math.Abs( ((int)MathF.Round( o.x * 2 ) * 73856093) ^ ((int)MathF.Round( o.y * 2 ) * 19349663) ) % 9973;
	var ids = was switch { "vista_car" => new[] { "car_saloon", "car_estate", "car_hatch" }, "vista_van" => new[] { "car_van" }, "vista_pickup" => new[] { "car_pickup" }, "vista_truck" => new[] { "truck_tractor" }, _ => new[] { "trailer_low" } };
	var pick = ids.SelectMany( id => shapes[id].colours.Select( k => (id, k) ) ).Select( ( q, i ) => (q, cost: placed.Where( p => (p.at - c0).Length < 16 ).Sum( p => ((p.id == q.id ? 1f : 0) + (p.colour == q.k && p.colour != "default" ? .7f : 0) + (p.id == q.id && p.colour == q.k ? 2.5f : 0)) * (1.1f - (p.at - c0).Length / 16) ) + ((seed + i * 37) % 101) / 90f) ).OrderBy( q => q.cost ).First().q;
	var s = shapes[pick.id]; foreach ( var b in g.Components.GetAll<BoxCollider>( FindMode.EverythingInSelf ).ToArray() ) b.Destroy();   // stood in for the old shell
	float reach = was is "vista_flatbed" or "vista_truck" ? 3f : 1.3f; foreach ( var q in boxes.Where( q => q.b.IsValid() && q.b.GameObject.Root == g.Root && MathF.Abs( q.at.z - o.z - 1 ) < 1.3f && (q.at - c0).WithZ( 0 ).Length < reach ).ToArray() ) { if ( q.b.IsValid() ) q.b.GameObject.DestroyImmediate(); boxes.Remove( q ); boxesGone++; }
	var hand = byHand.TryGetValue( ((int)MathF.Round( o.x ), (int)MathF.Round( o.y )), out var byH ); if ( hand && float.IsNaN( byH.dx ) ) { left.Add( where + " by hand" ); g.Enabled = false; g.Name = "Parked car left out"; r.Model = ready[pick.id]; continue; } if ( hand ) { c0 += new Vector3( byH.dx, byH.dy, 0 ); moved.Add( where + $" by hand {byH.dx:0.0},{byH.dy:0.0}" ); }
	// wheels: four traces down; the car takes the slope of the ground
	(bool ok, Vector3 at, Rotation rot) Stand( Vector3 c )
	{
		var hit = new float[4]; int n = 0; foreach ( var (a, b) in new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) } ) { var p = c + look * a * s.axle + side * b * (s.w / 2 - .2f); var t = scene.Trace.Ray( new Vector3( p.x, p.y, floor + .8f ) * U, new Vector3( p.x, p.y, floor - .7f ) * U ).IgnoreGameObjectHierarchy( g ).WithoutTags( was == "vista_truck" ? "parkedtrailer" : "player" ).Run(); if ( !t.Hit || t.StartedSolid ) return (false, c.WithZ( floor ), Rotation.LookAt( look )); hit[n++] = t.HitPosition.z / U; }
		if ( hit.Max() - hit.Min() > .5f ) return (false, c.WithZ( floor ), Rotation.LookAt( look )); float f = (hit[0] + hit[1]) / 2, k = (hit[2] + hit[3]) / 2, l = (hit[0] + hit[2]) / 2, q = (hit[1] + hit[3]) / 2; var fw = (look * s.axle * 2 + Vector3.Up * (f - k)).Normal; var lf = (side * (s.w - .4f) + Vector3.Up * (l - q)).Normal; return (true, c.WithZ( (f + k) / 2 ), Rotation.LookAt( fw, Vector3.Cross( fw, lf ).Normal ));
	}
	string Hits( Vector3 at, Rotation rot ) { var e = new Vector3( s.l - .06f, s.w - .04f, s.h - .42f ); var m = (at + rot.Up * (.36f + e.z / 2)) * U; var t = scene.Trace.Box( e * U, m, m + rot.Up * .5f ).Rotated( rot ).IgnoreGameObjectHierarchy( g ).WithoutTags( "player", was == "vista_truck" ? "parkedtrailer" : "player" ).Run(); return t.Hit || t.StartedSolid ? $"{t.GameObject?.Root.Name}/{t.GameObject?.Name}" : null; }
	var best = Stand( c0 ); if ( !best.ok ) notes.Add( where + " stands on no even ground, kept its height" ); string hit0 = was == "vista_flatbed" || Police( best.at ) ? null : Hits( best.at, best.rot ); if ( hit0 is not null && hit0.Contains( "Lifeguard Pickup" ) ) hit0 = null;   // its rack and boards belong to it
	if ( hit0 is not null )
	{
		bool found = false; foreach ( var (a, b) in new[] { 0f, .15f, -.15f, .3f, -.3f, .5f, -.5f, .8f, -.8f, 1.2f, -1.2f }.SelectMany( a => new[] { 0f, .15f, -.15f, .3f, -.3f, .5f, -.5f }.Select( b => (a, b) ) ).OrderBy( q => MathF.Abs( q.a ) + MathF.Abs( q.b ) * 1.5f ) ) { var t = Stand( c0 + look * a + side * b ); if ( !t.ok || Hits( t.at, t.rot ) is not null ) continue; best = t; found = true; moved.Add( $"{where} {a:0.00} forward, {b:0.00} left, out of {hit0}" ); break; }
		if ( !found ) { left.Add( $"{where} stands in {hit0}" ); g.Enabled = false; }
	}
	var model = ready[pick.id]; r.Model = model; r.Tint = Color.White; r.MaterialGroup = pick.k == "default" ? null : pick.k; g.Name = pick.id; g.Tags.Add( "world" ); g.Tags.Add( "parked" ); if ( was == "vista_flatbed" ) g.Tags.Add( "parkedtrailer" ); g.WorldRotation = best.rot * Rotation.FromYaw( 90 ); g.WorldPosition = best.at * U; g.WorldScale = 1;
	var mc = g.Components.GetOrCreate<ModelCollider>(); mc.Model = model; mc.Static = true; placed.Add( (pick.id, pick.k, best.at) ); if ( g.Enabled ) { var kk = (was + " -> " + pick.id); count[kk] = count.GetValueOrDefault( kk ) + 1; }
}
int patrol = 0; foreach ( var g in scene.GetAllObjects( true ).Where( g => g.Tags.Has( "parked" ) ).ToArray() )
{	// patrol cars: white, and exactly as high as the shell was, so that the light bar sits on the roof
	if ( !Police( g.WorldPosition / U ) ) continue; patrol++; var r = g.Components.Get<ModelRenderer>(); var (id, colour, high) = g.Name switch { "car_van" => ("car_van", "default", 1.888f / 2.085f), "car_pickup" => ("car_pickup", "white", 1.80f / 1.745f), _ => ("car_saloon", "white", 1.466f / 1.425f) };
	r.Model = ready[id]; r.MaterialGroup = colour == "default" ? null : colour; g.Name = id; g.WorldScale = new Vector3( 1, 1, high ); if ( g.Components.Get<ModelCollider>() is { } mc ) mc.Model = ready[id];
}
return new { patrol, found = old.Length, count, boxesGone, skippedInOtherRoots = skipped, moved, leftOut = left, notes, seconds = clock.Elapsed.TotalSeconds };
