// USER, 31 Dec 2026: no intact cars on parking lots, in garages or anywhere else, and no boats: real ones come with the server's car add-on. Trucks and trailers with their loads too (his last word, 09:50). Wrecks, the scrapyard, forklifts, food trucks and bicycles stay.
// Takes them out of the open master with everything that lies in or hangs on them. After the area scripts and swap_cars.cs; safe to run again.   python sb.py cs lib.cs no_vehicles.cs        .build/no_vehicles.txt = "look": only a report
var cars = "car_estate car_hatch car_pickup car_saloon car_van van_camper trailer_camper truck_mixer truck_tipper truck_tractor trailer_low trailer_flat trailer_curtain trailer_container".Split( ' ' ).ToHashSet();
var boats = "boat_cabin_cruiser boat_covered boat_cradle boat_cruiser boat_dinghy_sail boat_dory_cradle boat_dory boat_fishing boat_jetski boat_kayak_rack boat_launch_varnished boat_pedal boat_rowing_clinker boat_skiff boat_sloop boat_tender boat_trailer canoe_outrigger canoe_stand kayak".Split( ' ' ).ToHashSet();
var keepRoots = new HashSet<string> { "Hidden Places", "Caves" };	// scrapyard and secret spots
string Id( ModelRenderer r ) => System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? "" );
var all = scene.GetAllObjects( false ).Select( g => g.Components.Get<ModelRenderer>( FindMode.EverythingInSelf ) ).Where( r => r is not null && r.Model is not null ).ToArray();
var go = all.Where( r => (cars.Contains( Id( r ) ) || boats.Contains( Id( r ) )) && !keepRoots.Contains( r.GameObject.Root.Name ) ).ToArray(); var set = go.Select( r => r.GameObject ).ToHashSet();
BBox Hull( ModelRenderer r ) => r.Model.Bounds.Transform( r.WorldTransform );
var riders = new List<(ModelRenderer r, string on)>();
foreach ( var v in go )
{
	var b = Hull( v ); var wide = new BBox( b.Mins - new Vector3( 4, 4, 0 ) + Vector3.Up * 6, b.Maxs + new Vector3( 4, 4, Id( v ).StartsWith( "trailer" ) ? 130 : 14 ) );
	foreach ( var r in all ) { if ( set.Contains( r.GameObject ) || r.Model.ResourcePath.Contains( "models/ironvale/" ) || r.GameObject.Root.Name is "Signs" or "Living Map" ) continue; if ( (r.WorldPosition - v.WorldPosition).Length > 400 ) continue; var q = Hull( r ); if ( wide.Contains( q ) && !riders.Any( k => k.r == r ) ) riders.Add( (r, Id( v ) + " " + v.GameObject.Root.Name) ); }
}
foreach ( var v in go.Where( v => Id( v ) == "trailer_camper" ) ) { var b = Hull( v ).Grow( 60 ); foreach ( var r in all ) if ( Id( r ) is "awning_camp" or "light_festoon_short" && b.Contains( r.WorldPosition ) ) riders.Add( (r, "trailer_camper") ); foreach ( var l in scene.GetAllComponents<Light>().Where( l => b.Contains( l.WorldPosition ) ).ToArray() ) { l.GameObject.Name = "camper lamp"; l.GameObject.Enabled = false; } }
var flag = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/no_vehicles.txt" ); bool look = System.IO.File.Exists( flag ) && System.IO.File.ReadAllText( flag ).Trim() == "look";
var kids = go.SelectMany( v => v.GameObject.Children.Select( c => $"{c.Name} in {Id( v )}" ) ).GroupBy( s => s ).Select( g => $"{g.Count()}x {g.Key}" ).ToArray();
var lamps = scene.GetAllComponents<Light>().Where( l => l is not DirectionalLight && go.Any( v => Hull( v ).Grow( 8 ).Contains( l.WorldPosition ) ) ).ToArray();
var report = new { look, cars = go.Count( r => cars.Contains( Id( r ) ) ), boats = go.Count( r => boats.Contains( Id( r ) ) ), kids, lamps = lamps.Select( l => l.GameObject.Root.Name + "/" + l.GameObject.Name + " " + (l.WorldPosition / U).ToString() ).ToArray(), riders = riders.Select( q => $"{Id( q.r )} on {q.on} {(q.r.WorldPosition / U).x:0.0},{(q.r.WorldPosition / U).y:0.0},{(q.r.WorldPosition / U).z:0.0}" ).ToArray() };
var words = scene.GetAllObjects( false ).Select( g => g.Components.Get<TextRenderer>( FindMode.EverythingInSelf ) ).Where( t => t is not null && go.Any( v => Hull( v ).Grow( 5 ).Contains( t.WorldPosition ) ) ).ToArray(); if ( look ) return new { report, words = words.Select( t => t.Text ).ToArray() };
foreach ( var t in words ) if ( t.IsValid() ) t.GameObject.DestroyImmediate();
// Pieces the area scripts drew as part of a vehicle: light bars of the patrol cars, rack of the lifeguard pickup, canvas over a boat, stands under parked trailers, bodies for collision
int cut = 0, parts = 0; void Cut( string rootName, float x0, float y0, float z0, float x1, float y1, float z1 )
{
	foreach ( var m in scene.GetAllComponents<MeshComponent>().Where( m => m.GameObject.Root.Name == rootName && m.Mesh is not null && m.Model is not null ).ToArray() )
	{
		var b = m.Model.Bounds.Transform( m.WorldTransform ); if ( b.Maxs.x < x0 * U || b.Mins.x > x1 * U || b.Maxs.y < y0 * U || b.Mins.y > y1 * U || b.Maxs.z < z0 * U || b.Mins.z > z1 * U ) continue;
		var fs = m.Mesh.FaceHandles.Where( q => m.Mesh.GetFaceVertexPositions( q, m.WorldTransform ).All( v => v.x / U >= x0 && v.x / U <= x1 && v.y / U >= y0 && v.y / U <= y1 && v.z / U >= z0 && v.z / U <= z1 ) ).ToArray(); if ( fs.Length == 0 ) continue;
		cut += fs.Length; if ( fs.Length == m.Mesh.FaceHandles.Count() ) m.GameObject.DestroyImmediate(); else { m.Mesh.RemoveFaces( fs ); m.RebuildMesh(); }
	}
}
const float PX = -392f, PY = -80f; foreach ( var (x, y) in new[] { (44.4f, 51.8f), (44.4f, 54.6f), (44.4f, 60.2f), (44.4f, 68.6f), (44.3f, 71.4f), (13.6f, 77.1f) } ) Cut( "Downtown Police", PX + x - .9f, PY + y - .9f, 44.3f, PX + x + .9f, PY + y + .9f, 45.35f ); Cut( "Downtown Police", PX - 24.5f, PY + 75.1f, 45.95f, PX - 22.7f, PY + 76.9f, 46.55f );
foreach ( float x in new[] { 472.8f, 476.4f, 487.2f, 490.8f, 505.2f } ) Cut( "Port Sable", x - 1, -930f, 12.25f, x + 1, -929.3f, 13.3f ); Cut( "Port Sable", 398.5f, -951.6f, 12.25f, 400.5f, -950.9f, 13.3f );
foreach ( var g in scene.GetAllObjects( false ).Where( g => g.IsValid() && g is not Scene && (g.Name is "Lifeguard Pickup" or "Vehicle body" or "Pickup body" or "Lifted car collision" || g.Components.Get<ModelRenderer>( FindMode.EverythingInSelf ) is { } cm && Id( cm ) is "awning_camp" or "surfboard_fish_up" && (g.WorldPosition / U - new Vector3( -258.6f, -919.5f, g.WorldPosition.z / U )).Length < 1.6f || g.Name == "Boat canvas" && g.Parent?.Name == "Jetty") ).ToArray() ) if ( g.IsValid() ) { g.DestroyImmediate(); parts++; }
foreach ( var q in riders ) if ( q.r.GameObject.IsValid() ) q.r.GameObject.DestroyImmediate(); foreach ( var v in go ) if ( v.GameObject.IsValid() ) v.GameObject.DestroyImmediate();
Editor.SceneEditorSession.Active.HasUnsavedChanges = true; return new { cut, parts, report };
