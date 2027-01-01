// Aether Networks around the map. Root "Aether". Run: python sb.py cs lib.cs brand.cs   Models: kit_brand.py. What it is and how to change the logo: docs/BRAND.md
// Every place is one line in the list below. "outYaw" is the direction a sign looks to, in degrees (0 east, 90 north). Shelters, lamp posts, containers and walls are looked up
// in the scene, so after a rebuilt area only this script has to run again. A place that is not free or not there yet is left out and named in the answer.
var root = Root( "Aether" ); var skipped = new List<string>(); var placed = new List<string>(); int lamps = 0; string what = ""; Vector3 V3( float x, float y, float z ) => new( x, y, z );
GameObject Group( string n ) { var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); return g; }
var firstLook = new Dictionary<string, string> { ["billboard_"] = "grey", ["board_"] = "dark", ["sign_welcome_stone"] = "sand", ["sign_welcome_timber"] = "dark", ["sign_welcome_steel"] = "ember", ["poster_shelter_wide"] = "ember", ["poster_shelter"] = "dark", ["banner_lamp"] = "dark", ["poster_notice"] = "light_worn", ["poster_column"] = "green", ["panel_container"] = "dark_worn", ["plate_plinth"] = "sand", ["plate_wall"] = "bronze" };   // the first version of a model has no name in the engine
GameObject Kp( string id, Vector3 at, float yaw, GameObject parent, string look = null ) => KitPut( id, at, yaw, parent, look is null || firstLook.FirstOrDefault( q => id.StartsWith( q.Key ) ).Value == look ? null : look );
Vector3 At( Vector3 foot, float yaw, float x, float y, float z ) => foot + Rotation.FromYaw( yaw ) * new Vector3( x, y, z );
SceneTraceResult Probe( Vector3 a, Vector3 b ) => scene.Trace.Ray( a * U, b * U ).IgnoreGameObjectHierarchy( root ).Run();
float Floor( float x, float y, float from, float down = 14 ) { var r = Probe( V3( x, y, from ), V3( x, y, from - down ) ); return r.Hit && !r.StartedSolid ? r.EndPosition.z / U : float.NaN; }
bool Free( Vector3 foot, float yaw, float hx, float hy, float lo, float hi ) { var t = scene.Trace.Box( new BBox( V3( -hx, -hy, lo ) * U, V3( hx, hy, hi ) * U ), foot * U, (foot + Vector3.Up * .01f) * U ).Rotated( Rotation.FromYaw( yaw ) ).IgnoreGameObjectHierarchy( root ).Run(); if ( t.StartedSolid || t.Hit ) what = t.GameObject?.Name; return !t.StartedSolid && !t.Hit; }
void Done( string n, string id, Vector3 p, float o ) => placed.Add( FormattableString.Invariant( $"{n}|{id}|{p.x:0.00}|{p.y:0.00}|{p.z:0.00}|{(o % 360 + 360) % 360:0}" ) );
var parts = scene.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && r.GameObject.Root != root ).Select( r => (id: r.Model.Name.Split( '/' ).Last().Replace( ".vmdl", "" ), g: r.GameObject) ).ToArray();
GameObject Nearest( string id, float x, float y, float within = 4 ) => parts.Where( p => p.id.StartsWith( id ) ).OrderBy( p => (p.g.WorldPosition / U - V3( x, y, p.g.WorldPosition.z / U )).Length ).Where( p => (p.g.WorldPosition / U - V3( x, y, p.g.WorldPosition.z / U )).Length < within ).Select( p => p.g ).FirstOrDefault();

// ---------------------------------------------------------------- billboards: a carrier with a board. The foot stands on the lowest ground under it; footings and posts reach further down
var gBoards = Group( "Billboards" );
var carriers = new Dictionary<string, (float half, float y, float z)> { ["billboard_twin"] = (3.4f, -.20f, 6.0f), ["billboard_twin_lit"] = (3.4f, -.20f, 6.0f), ["billboard_mono"] = (0, -.55f, 7.2f), ["billboard_mono_lit"] = (0, -.55f, 7.2f), ["billboard_timber"] = (2.5f, -.10f, 3.3f), ["billboard_steel"] = (1.9f, -.20f, 4.3f), ["billboard_roof"] = (4.0f, -.20f, 2.7f) };
void Billboard( string name, float x, float y, float outYaw, string carrier, string look, string board, string design, float from = 0, int lit = 0 )
{
	var (half, by, bz) = carriers[carrier]; float yaw = outYaw + 90, z = 1e9f, top = -1e9f; bool roof = carrier == "billboard_roof";
	foreach ( float u in half > 0 ? new[] { -half, half } : new[] { 0f } ) foreach ( float v in roof ? new[] { 0f, 2.2f } : new[] { .15f } ) { var p = At( V3( x, y, 0 ), yaw, u, v, 0 ); float g = Floor( p.x, p.y, roof ? from : Ground( p.x, p.y ) + 6, roof ? 6 : 8 ); if ( float.IsNaN( g ) ) { skipped.Add( name + ": no ground" ); return; } z = MathF.Min( z, g ); top = MathF.Max( top, g ); }
	if ( top - z > (roof ? .06f : 1.2f) ) { skipped.Add( $"{name}: ground differs by {top - z:0.00}" ); return; }
	var foot = V3( x, y, z ); if ( !Free( foot + Vector3.Up * (bz - 1.4f), yaw, half + 1, .7f, 0, 2.8f ) ) { skipped.Add( $"{name}: not free, {what}" ); return; }
	Kp( carrier, foot, yaw, gBoards, look ); Kp( board, At( foot, yaw, 0, by, bz ), yaw, gBoards, design ); Done( name, board + ":" + design, At( foot, yaw, 0, by, bz ), outYaw );
	for ( int i = 0; i < lit; i++ ) { var l = Lamp( At( foot, yaw, (i - (lit - 1) / 2f) * 5.6f, roof ? -1.9f : -3.0f, bz - 1.6f ), 7.5f, new Color( 1f, .90f, .78f ) * 1.5f, gBoards ); l.GameObject.Name = "Billboard Lamp"; lamps++; }
}
Billboard( "Route 9 valley", -698.7f, 516.1f, 304, "billboard_mono", "grey", "board_aether_left", "dark" );
Billboard( "Route 9 East, city", -92.7f, -163.8f, 346, "billboard_twin_lit", "dark", "board_aether_line", "ember_city", 0, 2 );
Billboard( "Works, Route 9 East", 462f, -132f, 188, "billboard_twin", "green", "board_aether_left", "light_worn" );
Billboard( "Breaker Road, desert", -831.8f, -702.1f, 330, "billboard_timber", "grey", "board_aether_small_url", "ember_worn" );
Billboard( "Beach road, east", 48.0f, -827.8f, 358, "billboard_steel", "grey", "board_aether_small_left", "ember" );
Billboard( "Beach road, west", 117.5f, -843.6f, 181, "billboard_timber", "teak", "board_aether_small_url", "light" );
Billboard( "Freight Way valley", 179.5f, -759.8f, 54, "billboard_mono", "rust", "board_aether_url", "dark_worn" );
Billboard( "Roof, Canal House", -239.5f, -114.5f, 0, "billboard_roof", "rust", "board_aether_roof_left", "dark_city", 68.5f, 1 );
Billboard( "Roof, Capitol Avenue shops", -414.5f, -74.5f, 210, "billboard_roof", "dark", "board_aether_roof_line", "light", 54f, 1 );

// ---------------------------------------------------------------- welcome signs at the entrance roads
var gWelcome = Group( "Welcome signs" );
void Welcome( string name, float x, float y, float outYaw, string id, string look, float half )
{
	float yaw = outYaw + 90, z = 1e9f, top = -1e9f; foreach ( float u in new[] { -half, 0, half } ) { var p = At( V3( x, y, 0 ), yaw, u, 0, 0 ); float g = Floor( p.x, p.y, Ground( p.x, p.y ) + 4, 6 ); z = MathF.Min( z, g ); top = MathF.Max( top, g ); }
	if ( float.IsNaN( z ) || top - z > .55f || !Free( V3( x, y, top ), yaw, half, .4f, .3f, 2.4f ) ) { skipped.Add( $"{name}: ground differs by {top - z:0.00} or not free ({what})" ); return; }
	Kp( id, V3( x, y, z + (top - z) * .4f ), yaw, gWelcome, look ); Done( name, id + ":" + look, V3( x, y, z + 1.3f ), outYaw );
}
Welcome( "Welcome, Route 9 North", -356.2f, 48.2f, 105, "sign_welcome_steel", "ember", 2.9f );
foreach ( var (x, y) in new[] { (-559f, -286f), (-557.5f, -286.5f), (-561f, -285.5f), (-556f, -286f), (-558f, -288f), (-555f, -286.5f) } ) if ( !placed.Any( p => p.StartsWith( "Welcome, Dry" ) ) ) { int said = skipped.Count; Welcome( "Welcome, Dry Fork Road", x, y, 206, "sign_welcome_stone", "sand", 2.6f ); if ( skipped.Count > said && placed.Any( p => p.StartsWith( "Welcome, Dry" ) ) ) skipped.RemoveAt( said ); }
Welcome( "Welcome, Port Sable", 248.6f, -815.1f, 353, "sign_welcome_stone", "grey", 2.6f );
Welcome( "Welcome, Orchard Road", -640.8f, 610.6f, 194, "sign_welcome_timber", "brown", 2.1f );

// ---------------------------------------------------------------- bus shelters: a case round the glass end that oncoming drivers see, or on the back glass of the arched kind
var gTown = Group( "Town pieces" );
void Shelter( float x, float y, string look )
{
	var s = Nearest( "bus_shelter", x, y ); if ( s is null ) { skipped.Add( $"no shelter at {x},{y}" ); return; } var foot = s.WorldPosition / U; float yaw = s.WorldRotation.Yaw(); bool flat = parts.First( p => p.g == s ).id == "bus_shelter_flat";
	if ( flat ) { var p = At( foot, yaw, 1.98f, .19f, 0 ); Kp( "poster_shelter", p, yaw + 90, gTown, look ); Done( "Bus stop", "poster_shelter:" + look, p + Vector3.Up * 1.32f, yaw ); } else { var p = At( foot, yaw, -.87f, .693f, 0 ); Kp( "poster_shelter_wide", p, yaw, gTown, look ); Done( "Bus stop", "poster_shelter_wide:" + look, p + Vector3.Up * 1.51f, yaw - 90 ); }
}
Shelter( -189.4f, -83.7f, "dark" ); Shelter( -336.9f, -55.9f, "light" ); Shelter( -495.7f, -232.4f, "ember" ); Shelter( -262.8f, -189.4f, "dark_worn" ); Shelter( -388.2f, -83.7f, "ember" ); Shelter( -163.4f, -296.4f, "light" ); Shelter( -464f, -296.4f, "ember" );

// ---------------------------------------------------------------- banners on downtown lamp posts, hanging over the pavement
void Banner( float x, float y, string look )
{
	var s = Nearest( "lamp_street_arm", x, y ); if ( s is null ) { skipped.Add( $"no lamp post at {x},{y}" ); return; } var foot = s.WorldPosition / U; float yaw = s.WorldRotation.Yaw() + 90;
	if ( !Free( At( foot, yaw, .55f, 0, 3.3f ), yaw, .36f, .1f, 0, 2.1f ) ) { skipped.Add( $"banner at {x},{y}: not free, {what}" ); return; } Kp( "banner_lamp", foot, yaw, gTown, look ); Done( "Banner", "banner_lamp:" + look, At( foot, yaw, .47f, 0, 4.35f ), yaw - 90 );
}
Banner( -250.3f, -384.4f, "ember" ); Banner( -336.2f, -340f, "light" ); Banner( -205f, -284.4f, "light" ); Banner( -135.6f, -235.2f, "dark" ); Banner( -379f, -200.7f, "dark" );

// ---------------------------------------------------------------- pieces that stand on the ground: the nearest free, level spot within 3 m of the wish
void Stand( string name, float x, float y, float outYaw, string id, string look, float hx, float hy, float high, float from, float range = 3 )
{
	float yaw = outYaw + 90; foreach ( var (dx, dy) in Enumerable.Range( 0, 49 ).Select( i => ((i % 7 - 3) * range / 3f, (i / 7 - 3) * range / 3f) ).OrderBy( q => q.Item1 * q.Item1 + q.Item2 * q.Item2 ) )
	{
		var c = V3( x + dx, y + dy, 0 ); var g = new[] { (0f, 0f), (-hx, -hy), (hx, -hy), (hx, hy), (-hx, hy) }.Select( q => { var p = At( c, yaw, q.Item1, q.Item2, 0 ); return Floor( p.x, p.y, from, 5 ); } ).ToArray(); if ( g.Any( float.IsNaN ) || g.Max() - g.Min() > .05f ) continue; c.z = g.Min();
		if ( !Free( c, yaw, hx + .25f, hy + .25f, .12f, high ) ) continue; Kp( id, c, yaw, gTown, look ); Done( name, id + ":" + look, c + Vector3.Up * high * .55f, outYaw ); return;
	}
	skipped.Add( $"{name}: no free spot, last in the way {what}" );
}
Stand( "Arrival plate, Union Square", -189.6f, -158f, 0, "plate_plinth", "grey", .58f, .28f, 1.15f, 46f, 1.5f );
Stand( "Poster column, county plaza", -366f, -176f, 0, "poster_column", "green", .74f, .74f, 3.5f, 47.5f );
Stand( "Poster column, Anchor Plaza", 30f, -915f, 90, "poster_column", "black", .74f, .74f, 3.5f, 17.5f );
Stand( "Light column, bus depot", -506f, 2.6f, 0, "totem_light", null, .60f, .22f, 2.6f, 46.5f );
Stand( "Light column, Ocean Front Walk", -60f, -931f, 0, "totem_light", null, .60f, .22f, 2.6f, 17f );
Stand( "Notice board, City Hall", -386f, -147f, 270, "notice_board", "dark", .75f, .2f, 2.1f, 46f );

// ---------------------------------------------------------------- sheets on notice boards, panels on containers
void Notice( float x, float y, string look, float side, bool own = false ) { var s = own ? root.GetAllObjects( true ).FirstOrDefault( g => g.Name.Contains( "notice_board" ) ) : Nearest( "notice_board", x, y, 5 ); if ( s is null ) { skipped.Add( $"no notice board at {x},{y}" ); return; } float yaw = s.WorldRotation.Yaw(); var p = At( s.WorldPosition / U, yaw, side, -.012f, 1.315f ); Kp( "poster_notice", p, yaw, gTown, look ); Done( "Notice", "poster_notice:" + look, p, yaw - 90 ); }
Notice( -386f, -147f, "ember", -.33f, true ); Notice( -243.6f, -904.4f, "light_worn", .33f );
void Panel( string name, float x, float y, float z, float outYaw, string look, float reach = 1.2f ) => Wall( name, x, y, z, outYaw, "panel_container", look, 2.3f, .75f, .06f, reach );

// ---------------------------------------------------------------- pieces on walls: the wall is found by traces; all four corners must lie in one plane and nothing may stand in front
void Wall( string name, float x, float y, float z, float outYaw, string id, string look, float hw, float hh, float uneven = .02f, float reach = .6f )
{
	float yaw = outYaw + 90; var c = V3( x, y, z ); var face = Rotation.FromYaw( outYaw ).Forward; float near = 1e9f, far = -1e9f; foreach ( var (u, v) in new[] { (0f, 0f), (-hw, -hh), (hw, -hh), (hw, hh), (-hw, hh) } ) { var p = At( c, yaw, u, 0, v ); var r = Probe( p + face * reach, p - face * reach ); if ( !r.Hit || r.StartedSolid ) { skipped.Add( $"{name}: no wall" ); return; } float d = Vector3.Dot( r.EndPosition / U - c, face ); near = MathF.Min( near, d ); far = MathF.Max( far, d ); }
	if ( far - near > uneven ) { skipped.Add( $"{name}: wall not flat, {far - near:0.00}" ); return; } var at = c + face * far; if ( !Free( at + face * .35f, yaw, hw, .16f, -hh, hh ) ) { skipped.Add( $"{name}: something in front, {what}" ); return; }
	var side = Rotation.FromYaw( yaw ).Forward; var hung = parts.Where( q => { var b = q.g.Components.Get<ModelRenderer>().Bounds; if ( b.Size.Length > 200 ) return false; var w = b.Center / U - at; float s = (MathF.Abs( b.Size.x * side.x ) + MathF.Abs( b.Size.y * side.y )) / U / 2; return MathF.Abs( Vector3.Dot( w, face ) ) < .5f && MathF.Abs( Vector3.Dot( w, side ) ) < hw + s + .06f && MathF.Abs( w.z ) < hh + b.Size.z / U / 2 + .05f; } ).Select( q => q.id ).FirstOrDefault(); if ( hung is not null && !id.StartsWith( "panel" ) ) { skipped.Add( $"{name}: covers {hung}" ); return; }   // pictures and lamps have no collision
	Kp( id, at, yaw, gTown, look ); Done( name, id + ":" + look, at, outYaw );
}
// along a wall: the first spot of several that is flat and free
void Along( string name, float x, float y, float z, float outYaw, string id, float hw, float hh, float uneven, float step, int tries ) { int before = placed.Count, said = skipped.Count; var side = Rotation.FromYaw( outYaw + 90 ).Forward; for ( int i = 0; i < tries && placed.Count == before; i++ ) { var p = V3( x, y, z ) + side * (step * ((i + 1) / 2) * (i % 2 == 0 ? 1 : -1)); Wall( name, p.x, p.y, p.z, outYaw, id, null, hw, hh, uneven, .5f ); } if ( placed.Count > before ) skipped.RemoveRange( said, skipped.Count - said ); else skipped.RemoveRange( said, skipped.Count - said - 1 ); }
Along( "Light box, hotel lobby", -191.5f, -211.2f, 45.75f, 90, "lightbox_tall", .45f, .68f, .03f, .35f, 24 );
Along( "Light box, Depot filling station", -147f, -37.0f, 45.0f, 90, "lightbox_tall", .45f, .68f, .03f, .3f, 30 );
Wall( "Light box, The Meridian", -256.02f, -303.30f, 45.55f, 180, "lightbox_wide", null, 1.2f, .4f, .03f, .2f );
Wall( "Light box, Lucky Gull", -115.40f, -929.02f, 16.30f, 270, "lightbox_wide", null, 1.2f, .4f, .04f, .2f );
Panel( "Container, Port Sable", 485.3f, -881.0f, 13.85f, 270, "light_worn" );
Panel( "Container, Mesa Yard", -956.4f, -811.62f, 60.95f, 271.9f, "dark_worn" );
Panel( "Haulage depot wall", 547.97f, -47.2f, 39.5f, 180, "ember_worn", .4f );
System.IO.File.WriteAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/brand_places.txt" ), placed );
return new { signs = placed.Count, lamps, skipped, objects = scene.GetAllObjects( true ).Count( g => g.Root == root ), placed, seconds = clock.Elapsed.TotalSeconds };
