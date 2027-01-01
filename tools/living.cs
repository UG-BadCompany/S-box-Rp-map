// The living systems: traffic lights, day and night with every lamp, the cinema in the Majestic theatre. Run: python sb.py cs lib.cs living.cs
// Run it LAST, after all area scripts and before saving and baking: it stores links to the lamps, signal heads and windows that exist now.
// The behaviour is in Assets/scripts/ironvale_*.csx, the numbers in ironvale_data.csx. Outside the root "Living Map" only the room lamps (lamp_add.cs) are switched off.
// .build/living_parts.txt may hold "signals", "lamps", "theater" to build only these; without the file everything is built.
var partsFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/living_parts.txt" ); var parts = System.IO.File.Exists( partsFile ) ? System.IO.File.ReadAllText( partsFile ) : "signals lamps theater";
Vector3 V3( float x, float y, float z ) => new( x, y, z );
TypeDescription Script( string n ) => TypeLibrary.GetType( n ) ?? throw new Exception( n + " did not compile: run living_check.cs" );
var signalType = Script( "IronvaleSignals" ); var dayType = Script( "IronvaleDayNight" ); var dataType = Script( "IronvaleData" ).TargetType;
void SetP( Component c, string n, object v ) => c.GetType().GetProperty( n ).SetValue( c, v );
T Get<T>( object o, string field ) => (T)o.GetType().GetField( field ).GetValue( o );
Array Data( string n ) => (Array)dataType.GetField( n ).GetValue( null );
var root = Root( "Living Map" ); var report = new List<string>(); var allRenderers = scene.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && r.GameObject.Root != root && r.GameObject.Root.Name != "Kit Display" ).ToArray();
string Id( Model m ) => System.IO.Path.GetFileNameWithoutExtension( m.ResourcePath );

// ---------------------------------------------------------------- traffic lights
if ( parts.Contains( "signals" ) )
{
	var places = Data( "Junctions" ).Cast<object>().Select( j => (name: Get<string>( j, "Name" ), at: new Vector2( Get<float>( j, "X" ), Get<float>( j, "Y" ) )) ).ToArray();
	var heads = new List<ModelRenderer>(); var hj = new List<int>(); var ha = new List<bool>(); var walks = new List<ModelRenderer>(); var wj = new List<int>(); int lost = 0;
	foreach ( var r in allRenderers.Where( r => Id( r.Model ) is "signal_head" or "signal_walk" ) )
	{
		var p = r.WorldPosition / U; int j = Enumerable.Range( 0, places.Length ).OrderBy( i => (places[i].at - new Vector2( p.x, p.y )).Length ).First(); if ( (places[j].at - new Vector2( p.x, p.y )).Length > 30 ) { lost++; continue; }
		var f = r.WorldRotation * new Vector3( 0, -1, 0 ); if ( Id( r.Model ) == "signal_head" ) { heads.Add( r ); hj.Add( j ); ha.Add( MathF.Abs( f.y ) > MathF.Abs( f.x ) ); } else { walks.Add( r ); wj.Add( j ); }
	}
	for ( int j = 0; j < places.Length; j++ ) { int a = Enumerable.Range( 0, heads.Count ).Count( i => hj[i] == j && ha[i] ), s = hj.Count( q => q == j ) - a; if ( a == 0 || s == 0 ) report.Add( $"PROBLEM {places[j].name}: {a} avenue heads, {s} street heads" ); }
	var g = new GameObject( true, "Traffic Lights" ); g.Parent = root; var c = g.Components.Create( signalType, false ); SetP( c, "Heads", heads ); SetP( c, "HeadJunction", hj ); SetP( c, "HeadAvenue", ha ); SetP( c, "Walks", walks ); SetP( c, "WalkJunction", wj ); c.Enabled = true;
	report.Add( $"traffic lights: {places.Length} junctions, {heads.Count} heads, {walks.Count} walk lights, {lost} belong to no junction" );
}

// ---------------------------------------------------------------- lamps
if ( parts.Contains( "lamps" ) )
{
	var kindNames = Data( "Kinds" ).Cast<object>().Select( k => Get<string>( k, "Name" ) ).ToList(); int K( string n ) { int i = kindNames.IndexOf( n ); return i >= 0 ? i : throw new Exception( "no lamp kind " + n ); }
	string Region( string r ) => r switch
	{
		"Tunnels" or "Underground Network" or "Caves" or "Hidden Rooms" or "Night Club" or "Fight Club" => "below", "Copperhead Mine" => "mine",
		"Fernhollow" or "Alder Court" or "Birch Road" => "suburb", "Sable Heights" or "Sable Cove" => "rich",
		"Town Beach" or "Harbour Town" or "Harbour Row" or "Surfside" => "beach", "Port Sable" or "Industrial District" or "Foundry Works" or "Works East" or "Works Extension" => "works",
		"Harlan Village" => "village", "Harlan Flats" or "Islands" or "Offroad" or "Badlands" or "Corrow Highlands" or "Corrow Lake Cabins" or "Hidden Places" or "Beach Campground" or "Kessler Quarry" => "rural",
		_ => "city"
	};
	var posts = new[] { "lamp_street_arm", "lamp_street_slim", "street_lamp_short", "street_lamp_tall", "lamp_globe_twin", "lamp_classic", "light_post_", "mast_flood" };
	var porches = new[] { "light_wall_lantern", "lantern_box", "lantern_barn", "lantern_cylinder", "light_wall_swan", "light_pier", "security_light", "light_lantern_hung" }; var gardens = new[] { "light_path_teak", "lantern_teak", "lamp_bollard" };
	bool Any( string s, params string[] list ) => list.Any( s.Contains );
	// What a room or lamp is used for. place = names of the objects above it; model = the lamp model beside it, or null; p in metres.
	string KindOf( string rootName, string place, string model, Vector3 p )
	{
		if ( rootName == "Gun Store" ) return "shop"; if ( rootName is "Elevators" or "Casino" ) return "always"; // cab lamps burn day and night
		if ( rootName == "Aether" ) return model?.StartsWith( "lightbox" ) == true ? "always" : "street";	// light boxes on walls burn all day, boards, light columns and their lamps from dusk to dawn
		var region = Region( rootName ); model ??= "";
		if ( region == "below" || model.StartsWith( "signage" ) || model.StartsWith( "fire_exit" ) || model.StartsWith( "arcade" ) ) return "always";
		if ( region == "mine" ) return Any( place, "Surface", "Assay", "Winding" ) ? "rural" : "always";
		if ( model.StartsWith( "furnace_" ) || model.StartsWith( "ladle_" ) || model.StartsWith( "flask_" ) || model.StartsWith( "press_forging" ) ) return "always";	// hot metal glows day and night
		if ( Any( model, "neon", "marquee" ) ) return "neon";
		if ( Any( place, "Lighthouse" ) ) return "beacon";
		if ( posts.Any( model.StartsWith ) ) return region == "rural" ? "rural" : region == "works" ? "works" : region == "rich" ? "garden" : "street";
		if ( gardens.Any( model.StartsWith ) ) return "garden";
		if ( model.StartsWith( "light_festoon" ) || model is "ferris_wheel" or "ride_carousel" or "booth_ticket" ) return region == "rural" ? "rural" : "neon";
		if ( porches.Any( model.StartsWith ) ) return region is "rural" or "village" ? "rural" : region == "works" ? "works" : "porch";
		if ( rootName is "Downtown Police" or "Downtown Medical" || Any( place, "Parkade", "Station canopy", "Rescue Station", "Vehicle ramp" ) ) return "always";
		if ( model == "lantern" && region is "rural" or "beach" && Any( place, "Camp", "Jetty", "Sites", "Site Eleven", "Pier" ) ) return "rural";
		if ( rootName == "Downtown Finance" || rootName == "Downtown Civic" || Any( place, "Convention", "Library", "Town Hall", "Surgery", "Volunteer", "office", "Ranger", "Chapel" ) ) return "office";
		if ( rootName == "Downtown Hotel and Square" ) return p.y < -243 ? "shop" : p.x > -168 ? "venue" : p.z < 49 ? "venue" : "home";
		if ( rootName == "Downtown Apartments" ) return Any( place, "site" ) ? "works" : Any( place, "corner", "Laundrette" ) && p.z < 47 ? "shop" : "home";
		if ( Any( place, "Night club", "Pub", "Beach Bar", "Pier", "Diner", "Club", "Pelican", "Lodge", "Burger", "Arcade" ) ) return "venue";
		if ( Any( place, "Cottage", "Row Houses", "Bungalow", "Motel", "Hotel", "Studios", "House No", "Farmhouse", "Cabin", "Hut", "Ledge" ) || region == "suburb" && !Any( place, "shop" ) ) return "home";
		if ( rootName == "Sable Heights" ) return "home";
		return region == "rural" ? "home" : "shop";
	}
	float Cell( string kind ) => kind switch { "home" => 4.5f, "office" => 9f, "shop" => 14f, "venue" => 16f, "always" => 40f, _ => 0f };
	string Place( GameObject g ) { var s = ""; for ( var q = g.Parent; q is not null && q is not Scene && q != g.Root; q = q.Parent ) s += "/" + q.Name; return s + "/"; }

	var circuits = new List<(int kind, int seed)>(); var byKey = new Dictionary<string, int>();
	static int Hash( string s ) { uint h = 2166136261; foreach ( char c in s ) h = (h ^ c) * 16777619; h ^= h >> 15; return (int)(h % 9973); }
	int Circuit( string kind, string rootName, string place, Vector3 p, string extra = "" )
	{
		float c = Cell( kind ); var key = c == 0 ? $"{kind}|{rootName}|{MathF.Round( p.x )}|{MathF.Round( p.y )}|{MathF.Round( p.z )}" : $"{kind}|{rootName}|{place}|{MathF.Floor( p.x / c )}|{MathF.Floor( p.y / c )}|{MathF.Floor( p.z / 3.4f )}"; key += extra;
		if ( !byKey.TryGetValue( key, out int id ) ) { byKey[key] = id = circuits.Count; circuits.Add( (K( kind ), Hash( key )) ); } return id;
	}

	// glass that glows
	bool Glowing( string path ) { var f = System.IO.Path.GetFileNameWithoutExtension( path ?? "" ); return f.Contains( "_lit_" ) || f == "light_100" || f.EndsWith( "_on" ) || f.Contains( "emissive" ) || f == "lantern_flame" || f.StartsWith( "kit_glow" ) || f.StartsWith( "kit_fun_glow" ) || f.StartsWith( "kit_aether" ) && (f.EndsWith( "_lit" ) || f.EndsWith( "_glow" )); }
	// how a lamp model goes dark: kit models have an unlit twin (living_lamps.py), engine models have versions named on or off. Others stay as they are.
	var typeOn = new List<Model>(); var typeOff = new List<Model>(); var versionOn = new List<string>(); var versionOff = new List<string>(); var typeOf = new Dictionary<string, int>(); var noTwin = new HashSet<string>();
	int TypeOf( Model m )
	{
		if ( typeOf.TryGetValue( m.ResourcePath, out int k ) ) return k; k = -1; var names = Enumerable.Range( 0, m.MaterialGroupCount ).Select( m.GetMaterialGroupName ).ToArray(); var v = names.FirstOrDefault( n => n.ToLower() == "on" ); var w = names.FirstOrDefault( n => n.ToLower() == "off" ); Model twin = null;
		if ( m.ResourcePath.Contains( "ironvale_kit" ) ) { var path = $"models/ironvale_living/{Id( m )}.vmdl"; if ( Editor.AssetSystem.FindByPath( path ) is not null ) twin = Model.Load( path ); if ( twin is null || twin.IsError ) { noTwin.Add( Id( m ) ); return typeOf[m.ResourcePath] = -1; } }
		else if ( v is null && w is null ) { noTwin.Add( Id( m ) ); return typeOf[m.ResourcePath] = -1; }
		k = typeOn.Count; typeOn.Add( twin is null ? null : m ); typeOff.Add( twin ); versionOn.Add( v ?? "default" ); versionOff.Add( w ?? "default" ); return typeOf[m.ResourcePath] = k;
	}
	var skip = new[] { "signal_", "cooker_", "tv_", "monitor", "laptop", "fire_ring", "firebowl" };
	var lens = allRenderers.Where( r => !skip.Any( Id( r.Model ).StartsWith ) && r.Model.Materials.Any( m => Glowing( m?.ResourcePath ) ) ).Select( r => (r, s: TypeOf( r.Model ), at: r.Bounds.Center / U, box: r.Bounds) ).ToArray();
	var lensCircuit = new int[lens.Length]; for ( int i = 0; i < lens.Length; i++ ) { var o = lens[i].r.GameObject; var pl = Place( o ); lensCircuit[i] = Circuit( KindOf( o.Root.Name, pl, Id( lens[i].r.Model ), lens[i].at ), o.Root.Name, pl, lens[i].at ); }
	cancellationToken.ThrowIfCancellationRequested();

	// each light belongs to the lamp model it sits in, otherwise to its room
	var grid = new Dictionary<(int, int), List<int>>(); for ( int i = 0; i < lens.Length; i++ ) { var c = lens[i].box.Center; var k = ((int)MathF.Floor( c.x / 400 ), (int)MathF.Floor( c.y / 400 )); if ( !grid.TryGetValue( k, out var l ) ) grid[k] = l = new(); l.Add( i ); }
	var lights = scene.GetAllObjects( false ).SelectMany( g => g.Components.GetAll<PointLight>( FindMode.EverythingInSelf ) ).Where( l => l.GameObject.Root != root && (l.Active || l.Tags.Has( "room_lamp" )) ).ToArray(); var lightRows = new List<(PointLight l, int c)>(); int fires = 0;
	foreach ( var l in lights )
	{
		var p = l.WorldPosition; var k = ((int)MathF.Floor( p.x / 400 ), (int)MathF.Floor( p.y / 400 )); int best = -1; float bd = 100;
		for ( int a = -1; a < 2; a++ ) for ( int b = -1; b < 2; b++ ) if ( grid.TryGetValue( (k.Item1 + a, k.Item2 + b), out var near ) ) foreach ( var i in near ) { float d = lens[i].box.ClosestPoint( p ).Distance( p ); if ( d < bd ) { bd = d; best = i; } }
		if ( best >= 0 && l.GameObject.Root.Name != "Gun Store" ) { lightRows.Add( (l, lensCircuit[best]) ); continue; }
		var pl = Place( l.GameObject ); var name = l.GameObject.Root.Name; var kind = KindOf( name, pl, null, p / U ); var sky = !scene.Trace.Ray( p + Vector3.Up * 4, p + Vector3.Up * 4000 ).Run().Hit;
		if ( sky && kind != "always" && kind != "beacon" ) { kind = Region( name ) switch { "rural" or "village" or "mine" => "rural", "works" => "works", "rich" => "garden", "beach" => "neon", _ => "street" }; fires++; }
		lightRows.Add( (l, Circuit( kind, name, pl, p / U )) );
	}

	// post lamps that so far only had glowing glass get a light of their own, switched off in the saved scene: the script gives light to the nearest ones only
	var heads2 = new Dictionary<string, (Vector3 at, float r)> { ["lamp_street_arm"] = (V3( 0, -2.05f, 5.9f ), 16), ["lamp_street_slim"] = (V3( 0, -2.10f, 6.2f ), 16), ["lamp_globe_twin"] = (V3( 0, 0, 4.0f ), 12), ["light_post_globes"] = (V3( 0, 0, 3.2f ), 11), ["light_post_globes_five"] = (V3( 0, 0, 3.0f ), 11), ["light_post_lantern"] = (V3( 0, 0, 2.7f ), 10) };
	var lit = new HashSet<int>( lightRows.Select( q => q.c ) ); var extra = new GameObject( true, "Street Light" ); extra.Parent = root; int added = 0;
	for ( int i = 0; i < lens.Length; i++ )
	{
		var id = Id( lens[i].r.Model ); if ( !heads2.TryGetValue( id, out var h ) )
		{	// the engine's street lamps: the head is at the far end of the arm
			if ( !id.StartsWith( "street_lamp" ) ) continue; var b = lens[i].r.Model.Bounds; float ex = MathF.Abs( b.Maxs.x ) > MathF.Abs( b.Mins.x ) ? b.Maxs.x : b.Mins.x, ey = MathF.Abs( b.Maxs.y ) > MathF.Abs( b.Mins.y ) ? b.Maxs.y : b.Mins.y;
			h = (V3( MathF.Abs( ex ) > MathF.Abs( ey ) ? ex * .85f : 0, MathF.Abs( ex ) > MathF.Abs( ey ) ? 0 : ey * .85f, b.Maxs.z * .88f ) / U, 14);
		}
		if ( !lit.Add( lensCircuit[i] ) ) continue; var t = lens[i].r.WorldTransform; var l = Lamp( (t.PointToWorld( h.at * U )) / U, h.r, new Color( 1.6f, 1.31f, .96f, 1 ), extra ); l.Enabled = false; lightRows.Add( (l, lensCircuit[i]) ); added++;
	}

		// spots: on the same circuits, near and far like the others. "always" where the place is, otherwise by the use of the place
		var spotRows = scene.GetAllComponents<SpotLight>().Where( s => s.GameObject.Root != root ).Select( s => { var pl = Place( s.GameObject ); var name = s.GameObject.Root.Name; return (s, c: Circuit( name == "Kessler Quarry" ? "works" : KindOf( name, pl, null, s.WorldPosition / U ), name, pl, s.WorldPosition / U )); } ).ToList();
		foreach ( var q in lightRows ) if ( q.l.Tags.Has( "room_lamp" ) ) q.l.Enabled = false;	// tools/lamp_add.cs: the script gives light to the nearest ones only
		// lamps under the ground burn only for eyes below it or at a way down (tools/holes*.json: openings in the terrain); lamps near a mouth in a hillside or in the open vehicle ramp are left alone
		var ways = new List<(Vector3 lo, Vector3 hi, bool wide, Vector3 mid, float hx, float hy)>(); foreach ( var hf in System.IO.Directory.GetFiles( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools" ), "holes*.json" ) ) foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( hf ) ).RootElement.EnumerateArray() )
		{
			float G( string k ) => e.GetProperty( k ).GetSingle(); float hx = G( "hx" ), hy = G( "hy" ), x = G( "x" ), y = G( "y" ), top = Ground( x, y ), m = System.IO.Path.GetFileName( hf ) is "holes.json" or "holes_caves.json" or "holes_mine.json" ? 7 : 3; ways.Add( (V3( x - hx - m, y - hy - m, top - 9 ), V3( x + hx + m, y + hy + m, top + 2.6f ), hx > 4 || hy > 4, V3( x, y, top ), hx, hy) );
		}
		float Roof( Vector3 p )
		{
			float low = 1e9f; for ( int a = 0; a < 16; a++ ) for ( int r = 0; r < 4; r++ ) low = MathF.Min( low, Ground( p.x + MathF.Cos( a * .3927f ) * r * 5, p.y + MathF.Sin( a * .3927f ) * r * 5 ) ); if ( low < p.z + .5f ) return 1e9f;
			foreach ( var w in ways ) if ( w.wide && MathF.Abs( p.x - w.mid.x ) < w.hx + 8 && MathF.Abs( p.y - w.mid.y ) < w.hy + 8 ) return 1e9f; return (low - .3f) * U;
		}
		var roofs = lightRows.Select( q => q.l.WorldPosition ).Concat( spotRows.Select( q => q.s.WorldPosition ) ).Select( q => Roof( q / U ) ).ToList();

	// neon and lamp faces built into the buildings (material light_100, one style per object)
	var glowRows = new List<(GameObject g, int c)>();
	foreach ( var mc in scene.GetAllComponents<MeshComponent>() )
	{
		if ( mc.Mesh is null || mc.GameObject.Root == root || !mc.Mesh.FaceHandles.Any() || mc.Mesh.FaceHandles.Any( f => mc.Mesh.GetFaceMaterial( f )?.ResourcePath != "materials/sbox/fx/light_100.vmat" ) ) continue;
		var o = mc.GameObject; var n = o.Name.ToLower(); var p = mc.WorldPosition / U; var pl = Place( o ) + o.Name; var name = o.Root.Name; if ( Any( n, "molten", "ember", "foxfire", "screen", "scope", "greenlit" ) ) continue;
		var kind = Any( n, "neon" ) || n is "bulb" && Any( pl, "front" ) || n.EndsWith( " bulb" ) || n.EndsWith( "globe" ) ? "neon" : n is "red" || n.EndsWith( "|red" ) ? Any( pl, "Fire station", "Theatre" ) ? "always" : "beacon" : n is "roomlit" ? "window" : Any( pl, "Floodlights" ) ? "rural" : KindOf( name, pl, null, p );
		if ( kind == "always" ) continue; glowRows.Add( (o, Circuit( kind, name, pl, p, "|glow" )) );
	}

	// lit windows of rooms that nobody can enter: a pane in front of the painted dark room behind the glass, only there while it is lit
	var paneMat = Material.Load( "materials/ironvale_living/window_glow.vmat" ); if ( paneMat is null || paneMat.IsError ) throw new Exception( "window_glow.vmat: run living_textures.py" );
	var sheets = new Dictionary<string, List<(Vector3[] p, int look)>>(); int windows = 0, realRooms = 0;
	void Pane( string building, Vector3[] q, string kind )
	{
		var c = (q[0] + q[2]) / 2; int h = Hash( $"{c.x:0.0}|{c.y:0.0}|{c.z:0.0}" ); if ( h % 100 >= 62 ) return; windows++; int group = h / 100 % 5; var key = $"{building}|{MathF.Floor( c.x / 45 )}|{MathF.Floor( c.y / 45 )}|{kind}|{group}";
		if ( !sheets.TryGetValue( key, out var l ) ) sheets[key] = l = new(); l.Add( (q, kind == "office" ? 3 : h / 500 % 3) );
	}
	bool LampBehind( Vector3 at ) { var q = at * U; var k = ((int)MathF.Floor( q.x / 400 ), (int)MathF.Floor( q.y / 400 )); for ( int a = -1; a < 2; a++ ) for ( int b = -1; b < 2; b++ ) if ( grid.TryGetValue( (k.Item1 + a, k.Item2 + b), out var near ) ) foreach ( int i in near ) { var d = lens[i].at - at; if ( MathF.Abs( d.z ) < 2.6f && d.WithZ( 0 ).Length < 4.2f ) return true; } return false; }
	var facing = new HashSet<(int, int, int)>();
	bool Painted( MeshComponent m ) => m.GameObject.Name is "room" or "void"; var paintedAt = new HashSet<(int, int, int)>(); (int, int, int) Metre( Vector3 v ) => ((int)MathF.Round( v.x ), (int)MathF.Round( v.y ), (int)MathF.Round( v.z ));
	foreach ( var mc in scene.GetAllComponents<MeshComponent>().OrderBy( m => Painted( m ) ? 0 : 1 ).ToArray() )
	{
		if ( mc.Mesh is null || Region( mc.GameObject.Root.Name ) is "below" or "mine" or "rural" || mc.GameObject.Root == root || mc.GameObject.Root.Name is "Elevators" or "Aether" ) continue; cancellationToken.ThrowIfCancellationRequested();
		bool painted = Painted( mc ); var name = mc.GameObject.Root.Name; var pl = Place( mc.GameObject ); if ( !painted && Any( pl, "Door", "door" ) ) continue;
		foreach ( var f in mc.Mesh.FaceHandles )
		{
			var m = mc.Mesh.GetFaceMaterial( f )?.ResourcePath ?? ""; if ( !painted && !m.Contains( "glass" ) ) continue;
			var w = mc.Mesh.GetFaceVertexPositions( f, mc.WorldTransform ).Select( v => v / U ).ToArray(); if ( w.Length != 4 ) continue; mc.Mesh.ComputeFaceNormal( f, out var n0 ); var n = (mc.WorldRotation * n0).Normal; if ( MathF.Abs( n.z ) > .1f ) continue;
			var up = w.Max( v => v.z ) - w.Min( v => v.z ); var wide = MathF.Max( (w[1] - w[0]).WithZ( 0 ).Length, (w[2] - w[1]).WithZ( 0 ).Length ); if ( up < .5f || wide < .35f || up * wide > 9 ) continue;
			var c = (w[0] + w[1] + w[2] + w[3]) / 4; float back = -.045f;
			if ( painted ) { var q = Metre( c ); for ( int i = 0; i < 27; i++ ) paintedAt.Add( (q.Item1 + i % 3 - 1, q.Item2 + i / 3 % 3 - 1, q.Item3 + i / 9 - 1) ); }
			else
			{
				if ( paintedAt.Contains( Metre( c ) ) ) continue;
				if ( scene.Trace.Ray( (c + n * .7f) * U, (c + n * .7f + Vector3.Up * 90) * U ).Run().Hit ) continue;	// not the outer side
				var hit = scene.Trace.Ray( (c - n * .07f) * U, (c - n * 1.3f) * U ).Run(); float deep = hit.Hit && !hit.StartedSolid ? (hit.HitPosition / U - c).Length : 0;
				if ( deep >= .06f ) back = deep - .02f; else if ( LampBehind( c - n * 2.2f ) ) { realRooms++; continue; } else back = .09f;
			}
			if ( !facing.Add( ((int)MathF.Round( c.x * 4 ), (int)MathF.Round( c.y * 4 ), (int)MathF.Round( c.z * 4 )) ) ) continue;
			// four corners seen from outside: bottom left, bottom right, top right, top left
			var right = Vector3.Cross( Vector3.Up, n ).Normal; var o2 = w.Select( v => (v, r: Vector3.Dot( v - c, right ), z: v.z - c.z) ).ToArray(); float r0 = o2.Min( v => v.r ), r1 = o2.Max( v => v.r ), z0 = o2.Min( v => v.z ), z1 = o2.Max( v => v.z ); var b0 = c - n * back;
			var pk = KindOf( name, pl, null, c ); Pane( $"{name}|{pl}", new[] { b0 + right * r0 + Vector3.Up * z0, b0 + right * r1 + Vector3.Up * z0, b0 + right * r1 + Vector3.Up * z1, b0 + right * r0 + Vector3.Up * z1 }, pk is "office" ? "office" : "window" );
		}
	}
	// the panes become finished models here, so that they may lie switched off in the scene
	var paneRoot = new GameObject( true, "Lit Windows" ); paneRoot.Parent = root; var paneRows = new List<(GameObject g, int c)>(); var dir = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "models", "ironvale", "living_panes" ); System.IO.Directory.CreateDirectory( dir ); matCache["pane"] = paneMat; var fresh = new List<string>(); var keep = new HashSet<string>();
	foreach ( var (key, list) in sheets.OrderBy( s => s.Key ) )
	{
		cancellationToken.ThrowIfCancellationRequested(); ulong h = 1469598103934665603UL; foreach ( char ch in string.Join( ";", list.Select( q => $"{q.look}{q.p[0]:0.00}{q.p[2]:0.00}" ) ) ) h = (h ^ ch) * 1099511628211UL; var rel = $"models/ironvale/living_panes/{h:x16}.vmdl"; var file = System.IO.Path.Combine( dir, $"{h:x16}.vmdl" ); keep.Add( $"{h:x16}" );
		var at = list[0].p[0]; if ( !System.IO.File.Exists( file ) )
		{
			foreach ( var (q, look) in list ) { float u = look % 2 * .5f, v = look / 2 * .5f; Face( "pane", q, new[] { new Vector2( u + .01f, v + .49f ), new Vector2( u + .49f, v + .49f ), new Vector2( u + .49f, v + .01f ), new Vector2( u + .01f, v + .01f ) } ); }
			var mc = Flush( "pane", paneRoot, false, 0, null, false ); mc.GameObject.WorldPosition = mc.GameObject.WorldPosition; var made = Editor.EditorUtility.CreateModelFromMeshComponents( new[] { mc }, file ); if ( made is null && !System.IO.File.Exists( file ) ) throw new Exception( "pane model " + rel ); System.IO.File.WriteAllText( file + ".at", $"{mc.WorldPosition.x} {mc.WorldPosition.y} {mc.WorldPosition.z}" ); mc.GameObject.DestroyImmediate(); fresh.Add( file );
		}
		var pos = System.IO.File.ReadAllText( file + ".at" ).Split( ' ' ).Select( float.Parse ).ToArray(); var kindName = key.Split( '|' )[^2];
		var g = new GameObject( false, "Lit window" ); g.Parent = paneRoot; g.WorldPosition = V3( pos[0], pos[1], pos[2] ); g.Tags.Add( "world" ); var r = g.Components.Create<ModelRenderer>(); r.Model = Model.Load( rel ); r.RenderType = ModelRenderer.ShadowRenderType.Off;
		paneRows.Add( (g, circuits.Count) ); circuits.Add( (K( kindName ), Hash( key )) );
	}

	// rooms with very many lamps switch in portions, then everything is sorted by circuit
	var count = new Dictionary<int, int>(); var split = new Dictionary<(int, int), int>(); for ( int i = 0; i < lens.Length; i++ ) { int c = lensCircuit[i], n = count.GetValueOrDefault( c ); count[c] = n + 1; if ( n >= 12 ) { var k = (c, n / 12); if ( !split.TryGetValue( k, out int id ) ) { split[k] = id = circuits.Count; circuits.Add( circuits[c] ); } lensCircuit[i] = id; } }
	int always = K( "always" ); var lensRows = lens.Select( ( q, i ) => (q.r, q.s, c: lensCircuit[i]) ).Where( q => q.s >= 0 && (circuits[q.c].kind != always || typeOff[q.s] is null) ).OrderBy( q => q.c ).ToArray();
	List<int> First( IEnumerable<int> sorted ) { var a = new int[circuits.Count + 1]; foreach ( int c in sorted ) a[c + 1]++; for ( int i = 1; i < a.Length; i++ ) a[i] += a[i - 1]; return a.ToList(); }
	var glowsSorted = glowRows.OrderBy( q => q.c ).ToArray(); var panesSorted = paneRows.OrderBy( q => q.c ).ToArray();
	var go = new GameObject( true, "Day and Night" ); go.Parent = root; var d2 = go.Components.Create( dayType, false );
	foreach ( var sun in scene.GetAllComponents<DirectionalLight>() ) sun.ShadowBias = 0;	// any more lets sunlight into rooms along the ceiling; IronvaleDayNight raises it only under the open sky
	SetP( d2, "Sun", scene.GetAllComponents<DirectionalLight>().First() ); SetP( d2, "SkyBox", scene.GetAllComponents<SkyBox2D>().First() ); SetP( d2, "HazeFog", scene.GetAllComponents<GradientFog>().First() ); SetP( d2, "SkyMaterial", Material.Load( "materials/sky/atmosphere_sky.vmat" ) );
	SetP( d2, "CircuitKind", circuits.Select( c => c.kind ).ToList() ); SetP( d2, "CircuitSeed", circuits.Select( c => c.seed ).ToList() ); SetP( d2, "Lights", lightRows.Select( q => q.l ).ToList() ); SetP( d2, "LightCircuit", lightRows.Select( q => q.c ).ToList() ); SetP( d2, "LightRoof", roofs ); SetP( d2, "LightRoom", lightRows.Select( q => q.l.Tags.Has( "room_lamp" ) ).Concat( spotRows.Select( q => false ) ).ToList() ); SetP( d2, "Spots", spotRows.Select( q => q.s ).ToList() ); SetP( d2, "SpotCircuit", spotRows.Select( q => q.c ).ToList() ); SetP( d2, "WayMins", ways.Select( w => w.lo * U ).ToList() ); SetP( d2, "WayMaxs", ways.Select( w => w.hi * U ).ToList() );
	SetP( d2, "Lenses", lensRows.Select( q => q.r ).ToList() ); SetP( d2, "LensType", lensRows.Select( q => q.s ).ToList() ); SetP( d2, "ModelOn", typeOn ); SetP( d2, "ModelOff", typeOff ); SetP( d2, "VersionOn", versionOn ); SetP( d2, "VersionOff", versionOff ); SetP( d2, "LensFirst", First( lensRows.Select( q => q.c ) ) );
	SetP( d2, "Glows", glowsSorted.Select( q => q.g ).ToList() ); SetP( d2, "GlowFirst", First( glowsSorted.Select( q => q.c ) ) ); SetP( d2, "Panes", panesSorted.Select( q => q.g ).ToList() ); SetP( d2, "PaneFirst", First( panesSorted.Select( q => q.c ) ) ); d2.Enabled = true;
	report.Add( $"spots: {spotRows.Count} (" + string.Join( ", ", spotRows.GroupBy( q => q.s.GameObject.Root.Name + " " + kindNames[circuits[q.c].kind] ).Select( g => g.Count() + " " + g.Key ) ) + ")" ); report.Add( $"lamps under the ground that go out for eyes above it: {roofs.Count( r => r < 1e8f )}, ways down: {ways.Count}" ); report.Add( $"lamps: {circuits.Count} circuits, {lightRows.Count} lights ({added} new ones at street lamps, {fires} open fires and lamps without a model), {lensRows.Length} lamp models that switch, {glowRows.Count} neon and lamp faces, {windows} lit windows in {paneRows.Count} sheets ({fresh.Count} new), {realRooms} panes of glass with a real room behind" );
	foreach ( var n in new[] { "Casino", "Night Club", "Fight Club", "Music Bar", "Islands", "Gun Store", "Works Extension", "Hidden Rooms", "Elevators", "Aether" } ) report.Add( $"   {n}: {lightRows.Count( q => q.l.GameObject.Root.Name == n )} of {lights.Count( l => l.GameObject.Root.Name == n )} lights ({string.Join( ", ", lightRows.Where( q => q.l.GameObject.Root.Name == n ).GroupBy( q => kindNames[circuits[q.c].kind] ).Select( g => g.Count() + " " + g.Key ) )}), {lensRows.Count( q => q.r.GameObject.Root.Name == n )} switching lamp models, {glowRows.Count( q => q.g.Root.Name == n )} glowing faces, windows {sheets.Where( s => s.Key.StartsWith( n + "|" ) ).Sum( s => s.Value.Count )}" );
	report.AddRange( circuits.GroupBy( c => c.kind ).OrderBy( g => g.Key ).Select( g => $"   {kindNames[g.Key]}: {g.Count()} circuits, {lightRows.Count( l => circuits[l.c].kind == g.Key )} lights" ) );
	if ( noTwin.Count > 0 ) report.Add( "   always glowing, no dark version: " + string.Join( " ", noTwin ) );
	var stale = System.IO.Directory.GetFiles( dir, "*.vmdl" ).Count( f => !keep.Contains( System.IO.Path.GetFileNameWithoutExtension( f ) ) ); if ( stale > 0 ) report.Add( $"   {stale} old window models are no longer used (models/ironvale/living_panes)" );
}
// ---------------------------------------------------------------- the cinema in the Majestic theatre (dt_hotel.cs: opening x -159.4..-146.4, z 44.2..51.4, wall face y -228, audience to the north)
if ( parts.Contains( "theater" ) )
{
	var cinemaType = Script( "IronvaleTheater" ); const float ax = -152.85f, foot = 44.62f, lift = 6.9f;
	// everything that moves or is pressed hangs under one network object: the host's state travels with it
	var cinema = new GameObject( true, "Cinema" ); cinema.Parent = root; cinema.WorldPosition = V3( ax, -229.3f, foot ) * U; cinema.Tags.Add( "world" );
	var screen = KitPut( "screen_cinema", V3( ax, -229.3f, foot + lift ), 180, cinema, null, 1, null, false );
	var picture = new GameObject( true, "Picture" ); picture.Parent = screen; picture.WorldPosition = V3( ax, -229.3f + .070f, foot + lift + 2.62f ) * U; picture.WorldRotation = Rotation.FromYaw( 90 ); picture.WorldScale = 4.8f * U / 612 / .05f;
	var wp = picture.Components.Create<Sandbox.WorldPanel>( false ); wp.PanelSize = new Vector2( 1000, 612 ); wp.RenderScale = 1; wp.InteractionRange = 0;
	// title card: one lit rectangle in front of the cloth, saved switched off
	var cardFile = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "models", "ironvale_living", "title_card.vmdl" );
	if ( !System.IO.File.Exists( cardFile ) )
	{
		var cardMat = Material.Load( "materials/ironvale_living/title_card.vmat" ); if ( cardMat is null || cardMat.IsError ) throw new Exception( "title_card.vmat: run living_card.ps1 and living_compile.cs" ); matCache["card"] = cardMat; const float hw = 4.265f, hh = 2.40f;
		Face( "card", new[] { V3( hw, 0, -hh ), V3( -hw, 0, -hh ), V3( -hw, 0, hh ), V3( hw, 0, hh ) }, new[] { new Vector2( 0, 1 ), new Vector2( 1, 1 ), new Vector2( 1, 0 ), new Vector2( 0, 0 ) } ); var cm = Flush( "card", root, false, 0, null, false ); cm.GameObject.WorldPosition = 0; var cardMesh = cm.Mesh; Editor.EditorUtility.CreateModelFromMeshComponents( new[] { cm }, cardFile ); cm.GameObject.DestroyImmediate(); report.Add( "title card model written: run living_compile.cs and living.cs once more" );
	}
	var card = new GameObject( false, "Title Card" ); card.Parent = screen; card.WorldPosition = (V3( ax, -229.3f + .064f, foot + lift + 2.62f ) + V3( 4, 0, -2 )) * U;	// Flush puts the origin of a mesh on its first corner, rounded to metres
	 card.WorldRotation = Rotation.Identity; card.WorldScale = 1; card.Tags.Add( "world" ); var cr = card.Components.Create<ModelRenderer>(); cr.Model = Model.Load( "models/ironvale_living/title_card.vmdl" ); cr.RenderType = ModelRenderer.ShadowRenderType.Off; if ( cr.Model is null || cr.Model.IsError ) report.Add( "PROBLEM: title card model is not compiled yet" );
	var c = cinema.Components.Create( cinemaType, false ); SetP( c, "TitleCard", card ); SetP( c, "FlownFrame", screen ); SetP( c, "PagePanel", wp ); SetP( c, "PictureScale", 4.8f * U / 612 / .05f ); SetP( c, "Lowered", V3( ax, -229.3f, foot ) * U ); SetP( c, "LiftBy", V3( 0, 0, lift ) * U ); SetP( c, "HallMins", V3( -165.6f, -239.6f, 43.1f ) * U ); SetP( c, "HallMaxs", V3( -140.1f, -204.4f, 54.6f ) * U );	/* inner faces in dt_hotel.cs: walls, doors to the foyer, ceiling. The roof (55.6) is outside */
	// the panel on the wall beside the stage, in reach from the head of the steps. Models and places of the keys: kit_cinema.py (KEYS). Order = IronvaleTheater.Press.
	var wall = V3( -162.0f, -228f, 44.2f + 1.36f ); KitPut( "cinema_panel", wall, 180, cinema ); var buttons = new List<GameObject>();
	(string key, float x, float z, string say)[] keys = { ("play", -.375f, .03f, "Play|Starts a YouTube video or goes on after a pause"), ("pause", -.125f, .03f, "Pause|Stops the film for everybody, press again to go on"), ("stop", .125f, .03f, "Stop|Ends the film for everybody"), ("next", .375f, .03f, "Next|Shows the next film of the list"),
		("screen", -.40f, -.205f, "Screen|Lowers or raises it"), ("lights", -.20f, -.205f, "House lights|Down or up"), ("off", .40f, -.205f, "Off for me|Picture and sound off or on, only on your own display"), ("quieter", 0, -.205f, "Quieter|Only on your own computer, hold to go on"), ("louder", .20f, -.205f, "Louder|Only on your own computer, hold to go on") };
	foreach ( var (key, kx, kz, say) in keys )
	{
		var b = KitPut( "cinema_key_" + key, wall + V3( -kx, .052f, kz ), 180, cinema ); b.Name = "Cinema key " + key; buttons.Add( b ); foreach ( var q in b.Components.GetAll<Collider>() ) q.Static = false;
		var bc = b.Components.Create<Sandbox.Mapping.Button>(); bc.Mode = Sandbox.Mapping.Button.ButtonMode.Continuous; bc.Move = true; bc.MoveTarget = b; bc.MoveDelta = new Vector3( 0, .012f * U, 0 ); bc.AnimationTime = .08f; bc.OnSound = ResourceLibrary.Get<SoundEvent>( "sounds/kenney/ui/ui.button.press.sound" ); bc.TooltipTitle = bc.TooltipTitleOff = say.Split( '|' )[0]; bc.TooltipDescription = bc.TooltipDescriptionOff = say.Split( '|' )[1]; bc.TooltipIcon = bc.TooltipIconOff = "theaters";
	}
	var states = new[] { "up", "moving", "ready", "playing", "paused", "last", "none", "off", "added" }.Select( n => Model.Load( $"models/ironvale_kit/cinema_state_{n}.vmdl" ) ).ToList(); if ( states.Any( m => m is null || m.IsError ) ) throw new Exception( "cinema_state models are not compiled yet" );
	var sign = KitPut( "cinema_state_up", wall + V3( 0, .0535f, .225f ), 180, cinema, null, 1, null, false ); sign.Name = "Cinema display"; SetP( c, "StateSign", sign.Components.Get<ModelRenderer>() ); SetP( c, "StateModels", states );
	SetP( c, "PostButtons", buttons ); c.Enabled = true; foreach ( var g in cinema.Children ) g.NetworkMode = NetworkMode.Snapshot; picture.NetworkMode = card.NetworkMode = NetworkMode.Snapshot; cinema.NetworkMode = NetworkMode.Object;
	report.Add( "cinema: screen at x -152.85, y -229.3, raised; control panel on the wall at x -162.0, y -228, middle 1.36 above the stage floor (right of the stage seen from the seats)" );
}
report.Add( $"{clock.Elapsed.TotalSeconds:0.0} s" );
return string.Join( "\n", report );
