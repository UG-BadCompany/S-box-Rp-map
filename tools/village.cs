// Harlan Village: church, store, diner, volunteer hall and two houses on Chapel Road. Run: python sb.py cs lib.cs village.cs
// The building helpers below are a copy of those in rural.cs.
// Buildings are written in local metres (front faces -y, yard level z 0) and moved into place by At( origin, turn ).
const float YARD = 97.5f;
const string PAINTW = "wood_trim_painted", WOOD = "wood_trim_weathered_blend_01", DARK = "wood_trim_weathered_blend_02", POLISH = "materials/sbox/trimsheets/wood/wood_trim_polished.vmat", GLASS = "materials/sbox/glass/glass_a.vmat",
	SHINGLE = "roof_tile_a", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", TIN = "corrugated_roof_a", GALV = "metal_trim_galvanized", STEELP = "metal_trim_painted_01", CONC = "materials/sbox/wall/concrete_rough_a.vmat",
	PLAST = "plasterbark", CEILM = "materials/sbox/ceiling/ceiling_plaster_01.vmat", BRICK = "wall_brick_b", FLOORW = "woodenflooringa", FLOORK = "materials/sbox/floor/wooden_flooring_b.vmat", TILEB = "materials/sbox/floor/tile_a.vmat", TILEW = "materials/sbox/wall/tile_a.vmat", LIGHT = "materials/sbox/fx/light_100.vmat",
	GRAVEL = "floor_gravel_sand_a", VERGE = "decal_trim_dirt_b", RUGM = "wallpaperpatternc", DIRT = "floor_dirt_c", SOIL = "floor_dirt_d", STUBBLE = "floor_dirt_b", WALLP = "wallpaperstripes", WALLQ = "wallpaperpatterna", RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", RUST = "materials/sbox/trimsheets/metal/rust_trim.vmat";
await Mats( PAINTW, WOOD, DARK, POLISH, GLASS, SHINGLE, RIB, TIN, GALV, STEELP, CONC, PLAST, CEILM, BRICK, FLOORW, FLOORK, TILEB, TILEW, LIGHT, GRAVEL, VERGE, RUGM, "wood_trim_03", DIRT, SOIL, STUBBLE, WALLP, WALLQ, RUBBER, RUST );
repeat[CONC] = 3.2f; repeat[FLOORW] = 2.6f; repeat[FLOORK] = 2.6f; repeat[GRAVEL] = 3; repeat[DIRT] = 3; repeat[SOIL] = 3; repeat[STUBBLE] = 3; repeat[PLAST] = 1.5f; repeat[TILEW] = 2.4f;
string Sb( string p ) => string.Join( ' ', p.Split( ' ' ).Select( q => "models/sbox/" + q + "/" + q[(q.LastIndexOf( '/' ) + 1)..] + ".vmdl" ) );
await Models( "old_cooker fridge washingmachine wardrobe01 wooden_desk_01 cabinet_a3 cabinetb bed_frame_01 modern_shelving_a6 chestfreezer microwave coffeetablea bench_table_01 wooden_crate_01 wooden_crate_02 rake01 woodaxe wheelbarrow water_drum_01 wooden_door_01a wooden_door_01b wooden_door_01d lantern pendant_light sconce_wall_light electricalmeter satellite_dish2 toolchest "
	+ "vista_hay_bale_1 vista_hay_bale_2 vista_pickup vista_flatbed summer_flowers_01 summer_flowers_02 summer_flowers_04 beech_hedge_40x128 beech_hedge_40x64 beech_bush_regular_small tallgrass_a tallgrass_b tallgrass_c grass_clump_a grass_weeds_01 dock_weed_clump oak_tree_3 telegraph_pole flourbag book_01 cereal_closed fryingpan largesaucepan toaster cardboard_box blackbin "
	+ Sb( "home/sofa home/upholstered_armchair home/tv home/wooden_chair home/wooden_table_02 home/wooden_table_03 home/wooden_table_01 home/clock_01 home/picture_frame_01 home/picture_frame_02 home/bentwood_chair home/radiator shop/cash_register shop/kickstool bathroom/toilet_a bathroom/bathroomprops/towel_rail park/timber_park_bench vehicles/wheels/tractor_wheel industrial/wall_light industrial/ceiling_light" )
	+ " models/sbox/bathroom/bathtub/bathtub_01.vmdl models/sbox/bathroom/sink/sink_01.vmdl models/sbox/kitchen/kitchen_shelving/kitchen_shelving_01.vmdl models/sbox/industrial/petrol_can/petrol_can_01.vmdl models/sbox/industrial/petrol_can/petrol_can_02.vmdl models/sbox/warehouse/oil_drums/oil_drum_a.vmdl models/sbox/warehouse/woodencrates/woodencrate_01.vmdl models/sbox/office/desk_lamp/desk_lamp.vmdl"
	+ " models/sbox/industrial/metal_ladder_01/metal_ladder_01.vmdl models/sbox/street/book_01/books_01.vmdl models/sbox/street/book_01/books_03.vmdl models/sbox/construction/step_ladder/step_ladder_01.vmdl models/sbox/vehicles/wheels/car_tyre/tyre.vmdl models/sbox/vehicles/wheels/car_tyre/tyre_with_rim.vmdl models/sbox/warehouse/wooden_pallet/pallet.vmdl models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl models/sbox/warehouse/cardboard_carton_01/cardboard_carton_01.vmdl models/sbox/kitchen/packaged_food/can_long.vmdl models/sbox/kitchen/cola_can/cola_can.vmdl models/sbox/industrial/fire_extinguisher/fire_extinguisher.vmdl models/sbox/industrial/gas_cylinder_tall/gas_cylinder_tall.vmdl" );
matCache["grass"] = modelCache["tallgrass_a"].Materials[0];
string M( string tail ) => modelCache.Keys.First( k => k == tail || k.EndsWith( "/" + tail + ".vmdl" ) );

// A one-line .build/village_only.txt rebuilds just the named parts while iterating; the full script clears and rebuilds everything.
var onlyFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/village_only.txt" );
var only = System.IO.File.Exists( onlyFile ) ? System.IO.File.ReadAllText( onlyFile ).Trim().Split( ' ', StringSplitOptions.RemoveEmptyEntries ) : Array.Empty<string>();
var root = only.Length > 0 ? scene.GetAllObjects( true ).First( g => g.Name == "Harlan Village" && g.Parent == scene ) : Root( "Harlan Village" );
var ops = new List<(Vector3 lo, Vector3 hi)>();
var rng = new Random( 880 ); float R01() => (float)rng.NextDouble(); float Rr( float a, float b ) => a + (b - a) * R01();
Vector3 org = default; float turn = 0; GameObject part = null; int lampCount = 0;
var bufs = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadow)>();
void Style( string key, float r, float g, float b, bool solid = true, float smooth = 0, bool shadow = true ) => styles[key] = (new Color( r, g, b ), solid, smooth, shadow);
void Use( string key ) { if ( !styles.ContainsKey( key ) ) throw new Exception( "style " + key ); if ( !bufs.TryGetValue( key, out var l ) ) bufs[key] = l = new(); faces = l; }
Vector3 Wd( Vector3 l ) { float a = turn * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return new Vector3( org.x + l.x * c - l.y * s, org.y + l.x * s + l.y * c, org.z + l.z ); }
bool Part( string name, Vector3 origin, float yaw )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( only.Length > 0 && !only.Contains( name ) ) return false;
	foreach ( var g in root.Children.Where( g => g.Name == name ).ToArray() ) g.DestroyImmediate();
	part = new GameObject( true, name ) { Parent = root }; part.Tags.Add( "world" ); org = origin; turn = yaw; bufs.Clear(); ops.Clear(); return true;
}
void Done()
{
	foreach ( var (key, list) in bufs.ToArray() )
	{
		var s = styles[key]; for ( int i = 0; i < list.Count; i += 4500 )
		{
			faces = list.Skip( i ).Take( 4500 ).Select( f => (f.m, f.p.Select( Wd ).ToArray(), f.uv) ).ToList();
			Flush( part.Name + " " + key, part, s.solid, s.smooth, s.tint, s.shadow );
		}
	}
	bufs.Clear();
}
GameObject Pl( string id, float x, float y, float z, float yaw, float scale = 1, bool solid = true, Color? tint = null ) => Put( M( id ), Wd( new Vector3( x, y, z ) ), yaw + turn, part, scale, null, solid, tint );
GameObject PlR( string id, float x, float y, float z, Rotation rot, float scale = 1, bool solid = true ) => Put( M( id ), Wd( new Vector3( x, y, z ) ), 0, part, scale, Rotation.FromYaw( turn ) * rot, solid );
// Ironvale's own models (they face local -y at turn 0): Kp one model and version, Ka a mixed choice, Hg a hanging light with its drop from the ceiling.
GameObject Kp( string id, float x, float y, float z, float yaw, string version = null, bool solid = true, float scale = 1 ) => KitPut( id, Wd( new Vector3( x, y, z ) ), yaw + turn, part, version, scale, null, solid );
GameObject Ka( string choices, float x, float y, float z, float yaw, float near = 14, bool solid = true ) => KitAny( choices, Wd( new Vector3( x, y, z ) ), yaw + turn, part, near, solid );
GameObject Hg( string choices, float x, float y, float z, float drop, float yaw = 0 ) => HangAny( choices, Wd( new Vector3( x, y, z ) ), drop, part, yaw + turn );
void Glow( float x, float y, float z, float radius, float power = 1, bool cool = false ) { Lamp( Wd( new Vector3( x, y, z ) ), radius, (cool ? new Color( .92f, .96f, 1f ) : new Color( 1f, .84f, .62f )) * power, part ); lampCount++; }

// ---- Timber: a squared member with the grain along its length. w is horizontal, h vertical (on posts: w along y, h along x).
void T( string m, Vector3 a, Vector3 b, float w, float h, bool caps = true )
{
	var f = (b - a).Normal; var up = MathF.Abs( f.z ) > .95f ? Vector3.Forward : Vector3.Up; var r = Vector3.Cross( f, up ).Normal; var u = Vector3.Cross( r, f ).Normal; float len = (b - a).Length, S = 2.2f, u0 = R01(); bool sheet = m.Contains( "trim" );
	Vector3 P( Vector3 o, float x, float y ) => o + r * (x * w / 2) + u * (y * h / 2);
	void Side( float x0, float y0, float x1, float y1, float e )
	{
		float k = MathF.Min( 1 / S, sheet ? .4f / e : 9 ), v = sheet ? .12f + R01() * (.4f - e * k) : R01();
		Face( m, new[] { P( b, x0, y0 ), P( b, x1, y1 ), P( a, x1, y1 ), P( a, x0, y0 ) }, new[] { new Vector2( u0 + len / S, v ), new Vector2( u0 + len / S, v + e * k ), new Vector2( u0, v + e * k ), new Vector2( u0, v ) } );
	}
	Side( -1, -1, 1, -1, w ); Side( 1, -1, 1, 1, h ); Side( 1, 1, -1, 1, w ); Side( -1, 1, -1, -1, h );
	if ( !caps ) return; Vector2[] C() => new[] { new Vector2( .1f, .2f ), new Vector2( .1f + w / S, .2f ), new Vector2( .1f + w / S, .2f + h / S ), new Vector2( .1f, .2f + h / S ) };
	Face( m, new[] { P( a, -1, -1 ), P( a, 1, -1 ), P( a, 1, 1 ), P( a, -1, 1 ) }, C() ); Face( m, new[] { P( b, -1, 1 ), P( b, 1, 1 ), P( b, 1, -1 ), P( b, -1, -1 ) }, C() );
}
void B( string m, float x0, float y0, float z0, float x1, float y1, float z1 )
{
	float X = x1 - x0, Y = y1 - y0, Z = z1 - z0, cx = (x0 + x1) / 2, cy = (y0 + y1) / 2, cz = (z0 + z1) / 2;
	if ( X >= Y && X >= Z ) T( m, new( x0, cy, cz ), new( x1, cy, cz ), Y, Z ); else if ( Y >= Z ) T( m, new( cx, y0, cz ), new( cx, y1, cz ), X, Z ); else T( m, new( cx, cy, z0 ), new( cx, cy, z1 ), Y, X );
}
// ---- Openings and wall skins
List<(float a, float b)> Cut( float a, float b, IEnumerable<(float a, float b)> holes )
{
	var res = new List<(float, float)>(); float at = a; foreach ( var h in holes.OrderBy( h => h.a ) ) { if ( h.b <= at || h.a >= b ) continue; if ( h.a > at + .002f ) res.Add( (at, h.a) ); at = MathF.Max( at, h.b ); }
	if ( at < b - .002f ) res.Add( (at, b) ); return res;
}
// Openings crossing the vertical plane through a along t, as (s0, s1, z0, z1).
List<(float s0, float s1, float z0, float z1)> Holes( Vector3 a, Vector3 t )
{
	var n = new Vector3( t.y, -t.x, 0 ); var res = new List<(float, float, float, float)>();
	foreach ( var (lo, hi) in ops ) { float d0 = Vector3.Dot( lo - a, n ), d1 = Vector3.Dot( hi - a, n ); if ( MathF.Min( d0, d1 ) > .004f || MathF.Max( d0, d1 ) < -.004f ) continue; float s0 = Vector3.Dot( lo - a, t ), s1 = Vector3.Dot( hi - a, t ); res.Add( (MathF.Min( s0, s1 ), MathF.Max( s0, s1 ), lo.z, hi.z) ); }
	return res;
}
void Skin( string m, Vector3 a, Vector3 t, float len, float z1, Vector2[] _ = null )
{
	var hs = Holes( a, t ); var ss = new SortedSet<float> { 0, len }; foreach ( var h in hs ) { if ( h.s0 > 0 && h.s0 < len ) ss.Add( h.s0 ); if ( h.s1 > 0 && h.s1 < len ) ss.Add( h.s1 ); }
	var s = ss.ToArray(); for ( int i = 0; i + 1 < s.Length; i++ ) { float mid = (s[i] + s[i + 1]) / 2; foreach ( var (p, q) in Cut( a.z, z1, hs.Where( h => h.s0 < mid && h.s1 > mid ).Select( h => (h.z0, h.z1) ) ) ) Quad( m, (a + t * s[i]).WithZ( p ), (a + t * s[i + 1]).WithZ( p ), (a + t * s[i + 1]).WithZ( q ), (a + t * s[i]).WithZ( q ) ); }
}
// Horizontal sheet with rectangular holes.
void Deck( string m, float x0, float y0, float x1, float y1, float z, bool up, params (float x0, float y0, float x1, float y1)[] holes )
{
	var xs = new SortedSet<float> { x0, x1 }; foreach ( var h in holes ) { if ( h.x0 > x0 && h.x0 < x1 ) xs.Add( h.x0 ); if ( h.x1 > x0 && h.x1 < x1 ) xs.Add( h.x1 ); }
	var x = xs.ToArray(); for ( int i = 0; i + 1 < x.Length; i++ ) { float mid = (x[i] + x[i + 1]) / 2; foreach ( var (p, q) in Cut( y0, y1, holes.Where( h => h.x0 < mid && h.x1 > mid ).Select( h => (h.y0, h.y1) ) ) ) { var f = new Vector3[] { new( x[i], p, z ), new( x[i + 1], p, z ), new( x[i + 1], q, z ), new( x[i], q, z ) }; if ( !up ) Array.Reverse( f ); Face( m, f ); } }
}
// Lapped weatherboards on the wall through a along t; span( z ) gives the wall's extent at a height (gables).
void Clap( string m, Vector3 a, Vector3 t, float z0, float z1, Func<float, (float a, float b)> span, float course = .17f )
{
	var n = new Vector3( t.y, -t.x, 0 ); var hs = Holes( a, t );
	for ( float c = z0; c < z1 - .01f; c += course )
	{
		float top = MathF.Min( z1, c + course ), u0 = R01() * 5, v0 = .13f + R01() * .3f;
		var zs = new SortedSet<float> { c, top }; foreach ( var h in hs ) { if ( h.z0 > c + .002f && h.z0 < top - .002f ) zs.Add( h.z0 ); if ( h.z1 > c + .002f && h.z1 < top - .002f ) zs.Add( h.z1 ); }
		var z = zs.ToArray(); for ( int i = 0; i + 1 < z.Length; i++ )
		{
			float lo = z[i], hi = z[i + 1], mid = (lo + hi) / 2; var s0 = span( lo ); var s1 = span( hi ); float D( float q ) => .032f - .028f * (q - c) / course;
			foreach ( var (p, q) in Cut( s0.a, s0.b, hs.Where( h => h.z0 < mid && h.z1 > mid ).Select( h => (h.s0, h.s1) ) ) )
			{
				float pt = MathF.Max( p, s1.a ), qt = MathF.Min( q, s1.b ); if ( qt <= pt + .003f ) { pt = qt = (pt + qt) / 2; pt -= .002f; qt += .002f; }
				Vector3 P( float s, float h, float d ) => (a + t * s + n * d).WithZ( h ); Vector2 V( float s, float h ) => new( u0 + s / 2.2f, v0 + (hi - h) / 2.2f );
				Face( m, new[] { P( p, lo, D( lo ) ), P( q, lo, D( lo ) ), P( qt, hi, D( hi ) ), P( pt, hi, D( hi ) ) }, new[] { V( p, lo ), V( q, lo ), V( qt, hi ), V( pt, hi ) } );
				if ( i == 0 ) Face( m, new[] { P( p, lo - .05f, .001f ), P( q, lo - .05f, .001f ), P( q, lo, D( lo ) ), P( p, lo, D( lo ) ) }, new[] { V( p, lo ), V( q, lo ), V( q, lo + .02f ), V( p, lo + .02f ) } );
			}
		}
	}
}
// Vertical boards with cover battens; roof( s ) gives the wall top.
void Boards( string m, Vector3 a, Vector3 t, float len, float z0, Func<float, float> roof, float width = .28f, bool battens = true, float d = 0 )
{
	var n = new Vector3( t.y, -t.x, 0 ); var hs = Holes( a, t ); var marks = new SortedSet<float> { 0, len }; int count = Math.Max( 1, (int)MathF.Round( len / width ) ); for ( int i = 1; i < count; i++ ) marks.Add( len * i / count ); foreach ( var h in hs ) { if ( h.s0 > 0 && h.s0 < len ) marks.Add( h.s0 ); if ( h.s1 > 0 && h.s1 < len ) marks.Add( h.s1 ); }
	var s = marks.ToArray(); var skin = faces; Use( "raw" ); var inner = faces; faces = skin; Vector3 P( float q, float z, float o ) => (a + t * q + n * (d + o)).WithZ( z );
	for ( int i = 0; i + 1 < s.Length; i++ )
	{
		float p = s[i], q = s[i + 1], mid = (p + q) / 2, v = .13f + R01() * .26f, u = R01() * 3, o = R01() * .006f; if ( q - p < .004f ) continue; var segs = Cut( z0, MathF.Max( roof( p ), roof( q ) ), hs.Where( h => h.s0 < mid && h.s1 > mid ).Select( h => (h.z0, h.z1) ) );
		foreach ( var (lo, hi) in segs )
		{
			float tp = MathF.Min( hi, roof( p ) ), tq = MathF.Min( hi, roof( q ) ); if ( MathF.Max( tp, tq ) <= lo ) continue; tp = MathF.Max( tp, lo + .001f ); tq = MathF.Max( tq, lo + .001f ); Vector2 V( float e, float z ) => new( u + z / 2.2f, v + (e - p) / 2.2f );
			var f = new[] { P( p, lo, o ), P( q, lo, o ), P( q, tq, o ), P( p, tp, o ) }; var c = new[] { V( p, lo ), V( q, lo ), V( q, tq ), V( p, tp ) }; Face( m, f, c );
			var g = f.Select( x => x - n * (.03f + o) ).Reverse().ToArray(); inner.Add( (WOOD, g, c.Reverse().ToArray()) );
		}
	}
	if ( battens ) for ( int i = 0; i <= count; i++ ) { float q = Math.Clamp( len * i / count, .03f, len - .03f ); foreach ( var (lo, hi) in Cut( z0, roof( q ) - .02f, hs.Where( h => h.s0 < q + .02f && h.s1 > q - .02f ).Select( h => (h.z0, h.z1) ) ) ) T( m, P( q, lo, .018f ), P( q, hi, .018f ), MathF.Abs( t.y ) > .5f ? .055f : .03f, MathF.Abs( t.y ) > .5f ? .03f : .055f, false ); }
}
// Roof slab: polygon counter-clockwise from above, eave gives the horizontal course direction.
void Roof( string m, Vector3[] top, Vector3 eave, float thick = .13f, string under = PAINTW, string edge = PAINTW )
{
	var nrm = Vector3.Cross( top[1] - top[0], top[2] - top[0] ).Normal; var down = Vector3.Cross( nrm, eave ).Normal; if ( down.z > 0 ) down = -down; float r = repeat.GetValueOrDefault( m, 3.2512f ); var drop = Vector3.Up * thick;
	Face( m, top, top.Select( p => new Vector2( Vector3.Dot( p, eave ), Vector3.Dot( p, down ) ) / r ).ToArray() ); Face( under, top.Select( p => p - drop ).Reverse().ToArray(), top.Select( p => new Vector2( Vector3.Dot( p, eave ) / 2.2f, .14f + .36f * ((Vector3.Dot( p, down ) % 50) / 50) ) ).Reverse().ToArray() );
	for ( int i = 0; i < top.Length; i++ ) { var a = top[i]; var b = top[(i + 1) % top.Length]; float l = (b - a).Length / 2.2f; Face( edge, new[] { a - drop, b - drop, b, a }, new[] { new Vector2( 0, .3f ), new Vector2( l, .3f ), new Vector2( l, .24f ), new Vector2( 0, .24f ) } ); }
}
// Turned surface: profile of (radius, height) from bottom to top round a vertical axis, or along +x when flat.
void Lathe( string m, Vector3 c, (float r, float z)[] prof, int sides, float rep, bool flat = false, float from = 0, float to = 1 )
{
	float run = 0; for ( int k = 0; k + 1 < prof.Length; k++ )
	{
		var (r0, z0) = prof[k]; var (r1, z1) = prof[k + 1]; float dl = MathF.Sqrt( (r1 - r0) * (r1 - r0) + (z1 - z0) * (z1 - z0) ), R = MathF.Max( r0, r1 ); int laps = Math.Max( 1, (int)MathF.Round( MathF.Tau * prof.Max( p => p.r ) / rep ) );
		for ( int i = 0; i < sides; i++ )
		{
			float a0 = (from + (to - from) * i / sides) * MathF.Tau, a1 = (from + (to - from) * (i + 1) / sides) * MathF.Tau, u0 = (float)i / sides * laps, u1 = (float)(i + 1) / sides * laps;
			Vector3 P( float a, float r, float z ) => flat ? c + new Vector3( z, r * MathF.Cos( a ), r * MathF.Sin( a ) ) : c + new Vector3( r * MathF.Cos( a ), r * MathF.Sin( a ), z );
			var p = new List<Vector3> { P( a0, r0, z0 ) }; var t = new List<Vector2> { new( u0, -run / rep ) }; if ( r0 > .001f ) { p.Add( P( a1, r0, z0 ) ); t.Add( new( u1, -run / rep ) ); }
			p.Add( P( a1, r1, z1 ) ); t.Add( new( u1, -(run + dl) / rep ) ); if ( r1 > .001f ) { p.Add( P( a0, r1, z1 ) ); t.Add( new( u0, -(run + dl) / rep ) ); }
			Face( m, p.ToArray(), t.ToArray() );
		}
		run += dl;
	}
}
void Rod( string m, Vector3 a, Vector3 b, float r, int sides = 6 ) { var s = Enumerable.Range( 0, sides ).Select( i => new Vector2( MathF.Cos( i * MathF.Tau / sides ), MathF.Sin( i * MathF.Tau / sides ) ) * r ).ToArray(); Extrude( m, s, a, b, MathF.Abs( (b - a).Normal.z ) > .95f ? Vector3.Forward : Vector3.Up ); }

// ---- Joinery. A wall line is a (start), t (left to right seen from outside); s runs along it, d is outward from the face.
void Bx( Vector3 a, Vector3 t, string m, float s0, float s1, float z0, float z1, float d0, float d1 )
{
	var n = new Vector3( t.y, -t.x, 0 ); var p = a + t * s0 + n * d0; var q = a + t * s1 + n * d1; B( m, MathF.Min( p.x, q.x ), MathF.Min( p.y, q.y ), z0, MathF.Max( p.x, q.x ), MathF.Max( p.y, q.y ), z1 );
}
void Open( Vector3 a, Vector3 t, float s0, float s1, float z0, float z1, float wall, float front = .03f )
{
	var n = new Vector3( t.y, -t.x, 0 ); var p = a + t * s0 + n * front; var q = a + t * s1 - n * (wall + .01f); ops.Add( (new Vector3( MathF.Min( p.x, q.x ), MathF.Min( p.y, q.y ), z0 ), new Vector3( MathF.Max( p.x, q.x ), MathF.Max( p.y, q.y ), z1 )) );
}
void Lining( Vector3 a, Vector3 t, string trim, string m, float s0, float s1, float z0, float z1, float wall, bool sill )
{
	Use( trim ); Bx( a, t, m, s0, s0 + .025f, z0, z1, -wall, .02f ); Bx( a, t, m, s1 - .025f, s1, z0, z1, -wall, .02f ); Bx( a, t, m, s0, s1, z1 - .025f, z1, -wall, .02f ); if ( sill ) Bx( a, t, m, s0, s1, z0, z0 + .025f, -wall, .02f );
}
void Casing( Vector3 a, Vector3 t, string trim, string m, float s0, float s1, float z0, float z1, float d0, float d1, float w, bool head )
{
	Use( trim ); Bx( a, t, m, s0 - w, s0, z0, z1 + w, d0, d1 ); Bx( a, t, m, s1, s1 + w, z0, z1 + w, d0, d1 ); Bx( a, t, m, s0, s1, z1, z1 + w, d0, d1 ); if ( head ) Bx( a, t, m, s0 - w - .04f, s1 + w + .04f, z1 + w, z1 + w + .035f, d0, d1 + .035f );
}
void Pane( Vector3 a, Vector3 t, float s0, float s1, float z0, float z1, float d )
{
	var n = new Vector3( t.y, -t.x, 0 ); Vector3 P( float s, float z, float o ) => (a + t * s + n * (d + o)).WithZ( z ); Use( "glass" );
	Quad( GLASS, P( s0, z0, .002f ), P( s1, z0, .002f ), P( s1, z1, .002f ), P( s0, z1, .002f ) ); Quad( GLASS, P( s1, z0, -.002f ), P( s0, z0, -.002f ), P( s0, z1, -.002f ), P( s1, z1, -.002f ) );
}
// Double-hung sash window, two panes over two.
void Win( Vector3 a, Vector3 t, float s0, float z0, float w, float h, float wall = .2f, string trim = "trim", string m = PAINTW, bool inside = true, int cols = 2 )
{
	float s1 = s0 + w, z1 = z0 + h, zm = z0 + h * .5f; Open( a, t, s0, s1, z0, z1, wall ); Lining( a, t, trim, m, s0, s1, z0, z1, wall, true ); Casing( a, t, trim, m, s0, s1, z0, z1, 0, .05f, .1f, true );
	Bx( a, t, m, s0 - .15f, s1 + .15f, z0 - .05f, z0, -.02f, .1f ); Bx( a, t, m, s0 - .1f, s1 + .1f, z0 - .13f, z0 - .05f, 0, .045f );
	if ( inside ) { Casing( a, t, trim, m, s0, s1, z0, z1, -wall - .02f, -wall, .08f, false ); Bx( a, t, m, s0 - .12f, s1 + .12f, z0 - .03f, z0, -wall - .07f, -wall + .01f ); }
	foreach ( var (lo, hi, d) in new[] { (zm - .02f, z1 - .025f, -.055f), (z0 + .025f, zm + .02f, -.095f) } )
	{
		Use( trim ); float e = .045f, l = s0 + .025f, r = s1 - .025f; Bx( a, t, m, l, l + e, lo, hi, d, d + .035f ); Bx( a, t, m, r - e, r, lo, hi, d, d + .035f ); Bx( a, t, m, l + e, r - e, lo, lo + e, d, d + .035f ); Bx( a, t, m, l + e, r - e, hi - e, hi, d, d + .035f );
		for ( int c = 1; c < cols; c++ ) { float x = l + e + (r - l - 2 * e) * c / cols; Bx( a, t, m, x - .011f, x + .011f, lo + e, hi - e, d + .006f, d + .03f ); }
		Pane( a, t, l + e, r - e, lo + e, hi - e, d + .017f );
	}
}
// Doors are placed standing open; close is the turn that shuts them, driven by the engine's own door component.
int doorCount = 0; void Hinge( GameObject g, float close ) { while ( close > 180 ) close -= 360; while ( close < -180 ) close += 360; foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; var d = g.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = close; d.OpenAwayFromPlayer = false; d.AutoClose = false; doorCount++; }
// Cased doorway. leaf: model id; the leaf stands open at swing degrees measured from closed, hinged at the s0 or s1 jamb, inside (-1) or outside (+1).
void Door( Vector3 a, Vector3 t, float s0, float w, float z0, float h, float wall, string trim, string m, bool head, string leaf = null, bool hingeAtEnd = false, float swing = 95, Color? tint = null, float din = 0 )
{
	float s1 = s0 + w, z1 = z0 + h; Open( a, t, s0, s1, z0, z1, wall ); Lining( a, t, trim, m, s0, s1, z0, z1, wall, false ); Casing( a, t, trim, m, s0, s1, z0, z1, 0, .035f, .1f, head ); Casing( a, t, trim, m, s0, s1, z0, z1, -wall - .025f, -wall, .1f, false );
	if ( leaf is null ) return; var n = new Vector3( t.y, -t.x, 0 ); var hinge = a + t * (hingeAtEnd ? s1 - .03f : s0 + .03f) - n * (wall - .03f + din); var shut = hingeAtEnd ? -t : t; float g = swing * MathF.PI / 180; var dir = shut * MathF.Cos( g ) - n * MathF.Sin( g );
	float open = MathF.Atan2( dir.x, -dir.y ) * 180 / MathF.PI; Hinge( Pl( leaf, hinge.x, hinge.y, z0 + .01f, open, (w - .06f) / 1.21f, true, tint ), MathF.Atan2( shut.x, -shut.y ) * 180 / MathF.PI - open );
}
// Room lining: four walls facing in, floor and ceiling; openings are taken from ops, so cut them first.
void Room( float x0, float y0, float x1, float y1, float z0, float z1, string style, string wall, string floor, bool skirt = true, bool lid = true, float wainscot = 0, string wmat = null )
{
	var lines = new[] { (new Vector3( x0, y1, z0 ), new Vector3( 1, 0, 0 ), x1 - x0), (new Vector3( x1, y0, z0 ), new Vector3( -1, 0, 0 ), x1 - x0), (new Vector3( x0, y0, z0 ), new Vector3( 0, 1, 0 ), y1 - y0), (new Vector3( x1, y1, z0 ), new Vector3( 0, -1, 0 ), y1 - y0) };
	foreach ( var (a, t, len) in lines )
	{
		Use( style ); if ( wainscot > 0 ) { Use( "white" ); Skin( wmat, a, t, len, z0 + wainscot ); Use( style ); Skin( wall, a.WithZ( z0 + wainscot ), t, len, z1 ); } else Skin( wall, a, t, len, z1 );
		if ( !skirt ) continue; var hs = Holes( a, t ); Use( "trim" ); foreach ( var (p, q) in Cut( 0, len, hs.Where( h => h.z0 < z0 + .1f && h.z1 > z0 + .1f ).Select( h => (h.s0 - .1f, h.s1 + .1f) ) ) ) Bx( a, t, PAINTW, p, q, z0, z0 + .15f, 0, .02f );
		foreach ( var (p, q) in Cut( 0, len, hs.Where( h => h.z1 > z1 - .07f && h.z0 < z1 ).Select( h => (h.s0, h.s1) ) ) ) Bx( a, t, PAINTW, p, q, z1 - .07f, z1, 0, .04f ); if ( wainscot > 0 ) foreach ( var (p, q) in Cut( 0, len, hs.Where( h => h.z0 < z0 + wainscot && h.z1 > z0 + wainscot ).Select( h => (h.s0 - .08f, h.s1 + .08f) ) ) ) Bx( a, t, PAINTW, p, q, z0 + wainscot - .02f, z0 + wainscot + .03f, 0, .03f );
	}
	if ( floor != null ) { Use( "floor" ); Deck( floor, x0 - .13f, y0 - .13f, x1 + .13f, y1 + .13f, z0, true ); }
	if ( lid ) { Use( "white" ); Deck( CEILM, x0, y0, x1, y1, z1, false ); }
}
Style( "trim", .64f, .64f, .61f ); Style( "white", .86f, .86f, .82f ); Style( "siding", .56f, .56f, .52f, true, 0, false ); Style( "glass", 1, 1, 1, true, 0, false ); Style( "raw", 1, 1, 1 ); Style( "floor", 1, 1, 1 ); Style( "roof", .8f, .8f, .8f ); Style( "tin", .72f, .73f, .74f ); Style( "brick", .9f, .85f, .82f );
Style( "cream", .82f, .77f, .64f ); Style( "sage", .6f, .66f, .56f ); Style( "blue", .6f, .68f, .74f ); Style( "paper", .95f, .92f, .86f ); Style( "deck", .62f, .62f, .6f ); Style( "red", .46f, .115f, .085f ); Style( "conc", .85f, .84f, .8f ); Style( "steel", .8f, .8f, .8f ); Style( "round", .85f, .86f, .87f, true, 40 ); Style( "ground", 1, 1, 1, true, 30, false );
Style( "dark", .06f, .06f, .06f ); Style( "lit", 1, .93f, .8f, false, 0, false ); Style( "green", .16f, .3f, .2f ); Style( "tank", .82f, .8f, .74f, true, 40 ); Style( "rust", .6f, .5f, .45f, true, 40 ); Style( "wire", .5f, .5f, .5f, false, 0, false ); Style( "straw", .95f, .8f, .42f, false, 0, false ); Style( "crop", .75f, .95f, .5f, false, 0, false ); Style( "counter", .5f, .58f, .55f ); Style( "storewall", .62f, .55f, .36f, true, 0, false ); Style( "kerb", .95f, .8f, .3f ); Style( "cable", .08f, .08f, .08f, false, 0, false ); Style( "rug", .62f, .3f, .24f ); Style( "tyre", .16f, .16f, .16f, true, 40 );
var Xp = new Vector3( 1, 0, 0 ); var Xm = new Vector3( -1, 0, 0 ); var Yp = new Vector3( 0, 1, 0 ); var Ym = new Vector3( 0, -1, 0 );


// ---- Ground work, fences and other pieces that follow the terrain. These parts are written in world metres.
float N1( float v ) { float f = MathF.Floor( v ); float H( float q ) { float s = MathF.Sin( q * 127.1f ) * 43758.55f; return s - MathF.Floor( s ); } float u = v - f; u = u * u * (3 - 2 * u); return H( f ) * (1 - u) + H( f + 1 ) * u; }
Vector3 Gp( float x, float y, float up = 0 ) => new( x, y, Ground( x, y ) + up );
List<Vector2> Resample( Vector2[] pts, float step ) { var r = new List<Vector2>(); for ( int i = 0; i + 1 < pts.Length; i++ ) { float l = (pts[i + 1] - pts[i]).Length; int n = Math.Max( 1, (int)MathF.Round( l / step ) ); for ( int k = 0; k < n; k++ ) r.Add( Vector2.Lerp( pts[i], pts[i + 1], (float)k / n ) ); } r.Add( pts[^1] ); return r; }
// Gravel way with wandering edges that fade into the grass. ruts leaves the grass standing between two wheel lines.
void Way( float half, float lift, bool ruts, bool capStart, bool capEnd, params Vector2[] pts )
{
	var l = Resample( pts, 1.6f ); var dir = l.Select( ( p, i ) => (l[Math.Min( l.Count - 1, i + 1 )] - l[Math.Max( 0, i - 1 )]).Normal ).ToArray(); float seed = pts[0].x + pts[0].y * 3;
	Vector3 P( int i, float o ) { var q = l[i] + new Vector2( -dir[i].y, dir[i].x ) * o; return Gp( q.x, q.y, lift ); }
	void Band( float c, float h, float fade, float sd )
	{
		for ( int i = 0; i + 1 < l.Count; i++ )
		{
			int j = i + 1; float a0 = c - h - N1( i * .7f + sd ) * .4f * MathF.Min( 1, h ), a1 = c - h - N1( j * .7f + sd ) * .4f * MathF.Min( 1, h ), b0 = c + h + N1( i * .6f + sd + 40 ) * .4f * MathF.Min( 1, h ), b1 = c + h + N1( j * .6f + sd + 40 ) * .4f * MathF.Min( 1, h ); int n = Math.Max( 1, (int)(h * 1.2f) );
			for ( int k = 0; k < n; k++ ) { float u = (float)k / n, w = (float)(k + 1) / n; Face( GRAVEL, new[] { P( i, b0 + (a0 - b0) * u ), P( i, b0 + (a0 - b0) * w ), P( j, b1 + (a1 - b1) * w ), P( j, b1 + (a1 - b1) * u ) } ); }
			float u0 = i * 1.6f / 3, u1 = j * 1.6f / 3; void Edge( Vector3 p, Vector3 q, Vector3 r, Vector3 s ) { var f = new[] { p, q, r, s }.Select( v => v + Vector3.Up * .006f ).ToArray(); var uv = new Vector2[] { new( u0, .02f ), new( u1, .02f ), new( u1, .97f ), new( u0, .97f ) }; if ( Vector3.Cross( q - p, r - p ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
			Edge( P( i, b0 + fade ), P( j, b1 + fade ), P( j, b1 - .004f ), P( i, b0 - .004f ) ); Edge( P( i, a0 - fade ), P( j, a1 - fade ), P( j, a1 + .004f ), P( i, a0 + .004f ) );
		}
		foreach ( var (on, i, sg) in new[] { (capStart, 0, -1f), (capEnd, l.Count - 1, 1f) } ) if ( on ) { var e = new Vector3( dir[i].x, dir[i].y, 0 ) * (sg * fade); var p = P( i, c - h - .2f ); var q = P( i, c + h + .2f ); float w = h * 2 / 3; var f = new[] { p, q, q + e, p + e }.Select( v => v + Vector3.Up * .006f ).ToArray(); var uv = new Vector2[] { new( 0, .97f ), new( w, .97f ), new( w, .02f ), new( 0, .02f ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
	}
	Use( "way" ); if ( ruts ) { Band( .82f, .34f, .5f, seed ); Band( -.82f, .34f, .5f, seed + 9 ); } else Band( 0, half, 1.3f, seed );
}
// Board fence (rails) or post and wire along a line; gaps are left out by giving separate runs.
void Fence( bool rails, params Vector2[] pts )
{
	for ( int s = 0; s + 1 < pts.Length; s++ )
	{
		float len = (pts[s + 1] - pts[s]).Length; int n = Math.Max( 1, (int)MathF.Round( len / (rails ? 2.5f : 3.6f) ) ); var d = (pts[s + 1] - pts[s]).Normal; Vector3 P( int k ) { var q = Vector2.Lerp( pts[s], pts[s + 1], (float)k / n ); return Gp( q.x, q.y ); }
		for ( int k = 0; k <= n; k++ )
		{
			var a = P( k ); bool end = k == 0 || k == n; float w = rails ? .11f : end ? .15f : .085f, h = rails ? 1.32f : end ? 1.45f : 1.25f + Rr( -.04f, .04f ); Use( rails ? "fence" : "post" ); if ( k < n || s + 2 == pts.Length ) T( WOOD, a - Vector3.Up * .35f, a + new Vector3( Rr( -.02f, .02f ), Rr( -.02f, .02f ), h ), w, w );
			if ( k == n ) break; var b = P( k + 1 ); var side = new Vector3( -d.y, d.x, 0 ) * (rails ? .072f : .05f);
			if ( rails ) foreach ( float z in new[] { .38f, .78f, 1.18f } ) T( WOOD, a + side + Vector3.Up * z, b + side + Vector3.Up * (z + Rr( -.012f, .012f )), .032f, .14f );
			else { Use( "wire" ); foreach ( float z in new[] { .3f, .58f, .86f, 1.12f } ) { var m = (a + b) / 2 + side + Vector3.Up * (z - .02f); Extrude( GALV, new Vector2[] { new( -.006f, -.004f ), new( .006f, -.004f ), new( 0, .007f ) }, a + side + Vector3.Up * z, m, Vector3.Up ); Extrude( GALV, new Vector2[] { new( -.006f, -.004f ), new( .006f, -.004f ), new( 0, .007f ) }, m, b + side + Vector3.Up * z, Vector3.Up ); } if ( end ) { Use( "post" ); T( WOOD, a + Vector3.Up * .95f, Vector3.Lerp( a, b, .5f ) + Vector3.Up * .05f, .07f, .07f ); } }
		}
	}
}
// Five-bar field gate hung at a, leaf running along heading (degrees).
void Gate( Vector2 a, float heading, float w )
{
	// post in the ground, the leaf is a model scaled to the opening; steel gates on the fields, timber near the houses
	float r = heading * MathF.PI / 180; var d = new Vector3( MathF.Cos( r ), MathF.Sin( r ), 0 ); var o = Gp( a.x, a.y, .06f ); Use( "fence" ); T( WOOD, o - Vector3.Up * .5f, o + Vector3.Up * 1.5f, .18f, .18f );
	KitPut( w > 3.3f || a.y < 690 ? "gate_field_steel" : "gate_field_timber", o + d * .13f, heading, part, a.y < 690 ? "red" : null ).WorldScale = new Vector3( w / 3.2f, 1, 1 );
}
// Worked ground: ridges and furrows that follow the terrain, with ragged headlands.
void Field( string style, string m, float x0, float x1, float y0, float y1, bool alongX, float row, float ridge )
{
	float L = alongX ? x1 - x0 : y1 - y0, S = alongX ? y1 - y0 : x1 - x0; int rows = (int)(S / row), seg = (int)MathF.Ceiling( L / 2.5f );
	Vector3 P( float a, float b, float up ) { float x = alongX ? x0 + a : x0 + b, y = alongX ? y0 + b : y0 + a; return Gp( x, y, up ); }
	Use( style ); for ( int k = 0; k < rows; k++ )
	{
		float s = -N1( k * .33f + x0 ) * 1.6f, e = L + N1( k * .41f + y0 ) * 1.6f, b0 = k * row;
		float At( int i ) => s + (e - s) * i / seg; float Up( int i, float h ) => i == 0 || i == seg ? -.06f : h;
		for ( int i = 0; i < seg; i++ ) foreach ( var (p, hp, q, hq) in new[] { (b0, .05f, b0 + row * .5f, .05f + ridge), (b0 + row * .5f, .05f + ridge, b0 + row, .05f) } )
			{ var f = new[] { P( At( i ), p, Up( i, hp ) ), P( At( i + 1 ), p, Up( i + 1, hp ) ), P( At( i + 1 ), q, Up( i + 1, hq ) ), P( At( i ), q, Up( i, hq ) ) }; if ( k == 0 && p == b0 ) { f[0].z -= .12f; f[1].z -= .12f; } if ( k == rows - 1 && p > b0 ) { f[2].z -= .12f; f[3].z -= .12f; } if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) Array.Reverse( f ); Face( m, f ); }
	}
}
// Standing crop: leaf cards from the engine's grass sheet planted along the ridges.
var clumps = new (float u0, float u1, float v0, float v1)[] { (.12f, .3f, .05f, .395f), (.7f, .93f, .1f, .4f), (.1f, .38f, .69f, .985f), (.47f, .62f, .69f, .985f), (.7f, .92f, .69f, .985f) };
void Crop( string style, float x0, float x1, float y0, float y1, bool alongX, float row, float gap, float w, float h, float up, float thin = 1 )
{
	Use( style ); float L = alongX ? x1 - x0 : y1 - y0, S = alongX ? y1 - y0 : x1 - x0; for ( float b = row * .5f; b < S - .3f; b += row ) for ( float a = .6f + R01() * gap; a < L - .6f; a += gap * Rr( .8f, 1.2f ) )
	{
		if ( R01() > thin ) continue; float x = alongX ? x0 + a : x0 + b + Rr( -.06f, .06f ), y = alongX ? y0 + b + Rr( -.06f, .06f ) : y0 + a; var o = Gp( x, y, up ); float k = Rr( .8f, 1.15f ); var g = clumps[rng.Next( clumps.Length )]; float t = R01() * MathF.PI; var r = new Vector3( MathF.Cos( t ), MathF.Sin( t ), 0 ) * (w * k / 2); var lean = new Vector3( Rr( -.08f, .08f ), Rr( -.08f, .08f ), h * k );
		Face( "grass", new[] { o - r, o + r, o + r + lean, o - r + lean }, new Vector2[] { new( g.u0, g.v1 ), new( g.u1, g.v1 ), new( g.u1, g.v0 ), new( g.u0, g.v0 ) } );
	}
}
Style( "verge", 1, 1, 1, false, 0, false ); Style( "way", .92f, .9f, .86f, true, 0, false ); Style( "fence", .78f, .76f, .72f ); Style( "post", .7f, .68f, .64f ); Style( "soil", .82f, .7f, .6f, true, 30, false ); Style( "tilth", .95f, .85f, .7f, true, 30, false ); Style( "wheat", .95f, 1f, .5f, false, 0, false ); Style( "veg", .8f, 1f, .55f, false, 0, false ); Style( "orange", .7f, .16f, .08f ); Style( "cans", .75f, .75f, .72f, true, 40 );
Vector2 V2( float x, float y ) => new( x, y );

void Sign( string text, Vector3 at, float yaw, float size, Color c, float weight = 700 )
{
	var g = new GameObject( true, "Sign " + text ) { Parent = part }; g.WorldPosition = Wd( at ) * U; g.WorldRotation = Rotation.FromYaw( yaw + turn + 180 ); var r = g.Components.Create<TextRenderer>(); r.TextScope = new TextRendering.Scope( text, c, 96, "Roboto Slab", (int)weight ); r.Scale = size; r.HorizontalAlignment = TextRenderer.HAlignment.Center; r.VerticalAlignment = TextRenderer.VAlignment.Center;
}

// ---- Village additions to the helpers
await Mats( "stone_brick_tile_01", "roof_bitumen_panels", "materials/sbox/floor/tile_b.vmat", "materials/sbox/floor/tile_c.vmat" );
await Models( "street_lamp_short wheely_bin_vista aircon vista_car models/sbox/street/postbox/postbox.vmdl models/sbox/kitchen/kitchen_work_counter_03/kitchen_work_counter_03.vmdl" );
Style( "bluewall", .42f, .5f, .55f, true, 0, false ); Style( "ochre", .62f, .47f, .27f, true, 0, false ); Style( "hallwall", .5f, .54f, .43f, true, 0, false ); Style( "chapel", .62f, .62f, .59f, true, 0, false ); Style( "slate", .6f, .62f, .66f ); Style( "bronze", .5f, .36f, .16f, true, 40 ); Style( "seat", .55f, .1f, .08f ); Style( "cushion", .55f, .1f, .08f, true, 50 ); Style( "chrome", .85f, .87f, .9f, true, 40 ); Style( "stone", .75f, .74f, .7f ); Style( "navy", .13f, .19f, .3f ); Style( "brickred", .8f, .62f, .55f );
Func<float, (float, float)> Full( float l ) => _ => (0, l); Func<float, (float, float)> Gab( float l, float e, float p ) => z => z <= e ? (0, l) : ((z - e) / p, l - (z - e) / p);
Vector3[] Up3( params Vector3[] p ) => Vector3.Cross( p[1] - p[0], p[2] - p[0] ).z > 0 ? p : p.Reverse().ToArray();
void Corner( string m, float x, float y, float sx, float sy, float z0, float z1, float w = .13f ) { Use( "trim" ); B( m, MathF.Min( x + sx * .036f, x - sx * w ), MathF.Min( y, y + sy * .037f ), z0, MathF.Max( x + sx * .036f, x - sx * w ), MathF.Max( y, y + sy * .037f ), z1 ); B( m, MathF.Min( x, x + sx * .037f ), MathF.Min( y, y - sy * w ), z0, MathF.Max( x, x + sx * .037f ), MathF.Max( y, y - sy * w ), z1 ); }
void Plinth( string style, string m, float z0, float z1, params (Vector3 a, Vector3 t, float l)[] walls ) { Use( style ); foreach ( var (a, t, l) in walls ) { var n = new Vector3( t.y, -t.x, 0 ); foreach ( var h in Holes( a, t ).Where( h => h.z0 < z1 - .02f && h.z0 > z0 + .05f && h.s1 - h.s0 < 3 ) ) { var u = a + t * h.s0 + n * .035f; var v = a + t * h.s1 + n * .035f; Quad( m, u.WithZ( z0 ), v.WithZ( z0 ), v.WithZ( h.z0 ), u.WithZ( h.z0 ) ); Quad( m, u.WithZ( h.z0 ), v.WithZ( h.z0 ), (v - n * .24f).WithZ( h.z0 + .002f ), (u - n * .24f).WithZ( h.z0 + .002f ) ); } foreach ( var (p, q) in Cut( -.03f, l + .03f, Holes( a, t ).Where( h => h.z0 < z1 - .02f ).Select( h => (h.s0, h.s1) ) ) ) { var u = a + t * p + n * .035f; var v = a + t * q + n * .035f; Quad( m, u.WithZ( z0 ), v.WithZ( z0 ), v.WithZ( z1 ), u.WithZ( z1 ) ); Quad( m, u.WithZ( z1 ), v.WithZ( z1 ), (v - n * .04f).WithZ( z1 ), (u - n * .04f).WithZ( z1 ) ); } } }
void Steps( float x0, float x1, float y, float top, int n, float going = .3f ) { Use( "conc" ); for ( int k = 0; k < n; k++ ) Box( CONC, new( x0, y - going * (n - k), -.15f ), new( x1, y - going * (n - k - 1), top * (k + 1) / (n + 1) ) ); }
// Gable roof with its ridge along y, barge boards on both ends
void Gable( string m, float x0, float x1, float y0, float y1, float eave, float pitch, float over, string style = "roof", float thick = .12f, string under = PAINTW )
{
	float c = (x0 + x1) / 2, r = eave + (x1 - x0) / 2 * pitch, e = eave - over * pitch; Use( style ); Roof( m, Up3( new( x0 - over, y1, e ), new( x0 - over, y0, e ), new( c, y0, r ), new( c, y1, r ) ), Yp, thick, under ); Roof( m, Up3( new( x1 + over, y0, e ), new( x1 + over, y1, e ), new( c, y1, r ), new( c, y0, r ) ), Yp, thick, under ); T( m == RIB ? GALV : m, new( c, y0, r + .02f ), new( c, y1, r + .02f ), .26f, .06f );
	Use( "trim" ); foreach ( float y in new[] { y0 + .02f, y1 - .02f } ) foreach ( int k in new[] { -1, 1 } ) T( PAINTW, new( c + k * ((x1 - x0) / 2 + over), y, e - thick ), new( c, y, r - thick ), .036f, .19f );
}
void Strip( float x, float y, float z, bool alongY = true ) => Kp( "light_tube", x, y, z + .02f, alongY ? 90 : 0, null, false );
// Panelled counter: front on the line a,t with the body behind it
void Counter( Vector3 a, Vector3 t, float len, float depth, float h, string style, string top, float z, float unit = .6f )
{
	Use( style ); Bx( a, t, PAINTW, 0, len, z + .1f, z + h - .04f, -depth, 0 ); int c = Math.Max( 1, (int)MathF.Round( len / unit ) ); for ( int i = 0; i < c; i++ ) { float p = len * i / c + .02f, q = len * (i + 1) / c - .02f; Bx( a, t, PAINTW, p, q, z + .14f, z + .2f, 0, .02f ); Bx( a, t, PAINTW, p, q, z + h - .13f, z + h - .07f, 0, .02f ); Bx( a, t, PAINTW, p, p + .06f, z + .2f, z + h - .13f, 0, .02f ); Bx( a, t, PAINTW, q - .06f, q, z + .2f, z + h - .13f, 0, .02f ); } Use( "dark" ); Bx( a, t, PAINTW, .02f, len - .02f, z, z + .1f, -depth + .02f, -.05f ); Use( "raw" ); Bx( a, t, top, -.03f, len + .03f, z + h - .04f, z + h, -depth - .02f, .05f );
}
void Goods( float x0, float x1, float y, float z0, float yaw, params float[] tiers ) { foreach ( float z in tiers ) for ( float x = x0 + .16f; x < x1 - .1f; x += Rr( .22f, .55f ) ) Pl( new[] { "can_long", "cereal_closed", "cola_can", "can_long" }[rng.Next( 4 )], x, y, z0 + z, yaw, 1, false ); }
void GableSkin( string m, float x0, float x1, float y, float z, float peak, bool facesPlusY ) { var g = new Vector3[] { new( x0, y, z ), new( x1, y, z ), new( x1, y, z + .1f ), new( (x0 + x1) / 2, y, peak ), new( x0, y, z + .1f ) }; Face( m, facesPlusY ? g.Reverse().ToArray() : g ); }

// ======== Harlan Chapel: timber nave, entrance tower with belfry and spire. Local front -y faces east to the road.
if ( Part( "Chapel", new Vector3( -14.5f, 881.5f, YARD ), 90 ) )
{
	const float NW = 10, NL = 18, EV = 4.6f, P = 1f, FF = .5f, W = .2f, TX0 = 3.1f, TX1 = 6.9f, TY = -3.4f, TH = 9.4f; float rz = EV + NW / 2 * P;
	var F = new Vector3( 0, 0, 0 ); var R = new Vector3( NW, 0, 0 ); var K = new Vector3( NW, NL, 0 ); var L = new Vector3( 0, NL, 0 ); var TF = new Vector3( TX0, TY, 0 ); var TR = new Vector3( TX1, TY, 0 ); var TL = new Vector3( TX0, 0, 0 );
	void Lancet( Vector3 a, Vector3 t, float s, float z, float w, float h, float wall )
	{   // sash under a steep pointed hood
		Win( a, t, s, z, w, h, wall ); var n = new Vector3( t.y, -t.x, 0 ); Vector3 Q( float q, float zz, float d ) => (a + t * q + n * d).WithZ( zz ); float c = s + w / 2, b = z + h + .13f, top = b + w * .8f;
		Use( "trim" ); Face( PAINTW, new[] { Q( s - .1f, b, .03f ), Q( s + w + .1f, b, .03f ), Q( c, top, .03f ) }, new Vector2[] { new( 0, .4f ), new( .5f, .4f ), new( .25f, .15f ) } ); T( PAINTW, Q( s - .16f, b - .02f, .05f ), Q( c, top + .05f, .05f ), .07f, .1f ); T( PAINTW, Q( s + w + .16f, b - .02f, .05f ), Q( c, top + .05f, .05f ), .07f, .1f );
	}
	foreach ( float s in new[] { 1.7f, 4.9f, 8.1f, 11.3f, 14.5f } ) { Lancet( R, Yp, s, 1.5f, 1f, 1.95f, W ); Lancet( L, Ym, NL - 1f - s, 1.5f, 1f, 1.95f, W ); }
	foreach ( float s in new[] { 1.05f, 7.95f } ) Lancet( F, Xp, s, 1.5f, 1f, 1.95f, W ); Lancet( TF, Xp, 1.45f, 4.9f, .9f, 1.5f, W ); Lancet( TR, Yp, 1.2f, 1.6f, .8f, 1.6f, W ); Lancet( TL, Ym, 1.4f, 1.6f, .8f, 1.6f, W );
	Door( TF, Xp, 1.05f, 1.7f, FF, 2.6f, W, "trim", PAINTW, true ); foreach ( int k in new[] { -1, 1 } ) { var g = Pl( "wooden_door_01d", 5 + k * .83f, TY + W - .02f, FF + .01f, k < 0 ? 172 : 188, 1, true, new Color( .42f, .16f, .12f ) ); g.WorldScale = new Vector3( .9f, .69f, .945f ); Hinge( g, k < 0 ? -82 : 82 ); }
	Door( new( TX0 + W, 0, 0 ), Xp, .85f, 1.7f, FF, 2.5f, W, "trim", PAINTW, false ); { ops[^1] = (new( 4.15f, -.05f, FF ), new( 5.85f, W + .03f, FF + 2.5f )); }
	ops.Add( (new( TX0, -.001f, 0 ), new( TX1, .001f, 7.6f )) );   // tower covers this part of the nave front
	Use( "chapel" ); Clap( PAINTW, F, Xp, .55f, rz - .1f, Gab( NW, EV, P ) ); Clap( PAINTW, K, Xm, .55f, rz - .1f, Gab( NW, EV, P ) ); Clap( PAINTW, R, Yp, .55f, EV - .02f, Full( NL ) ); Clap( PAINTW, L, Ym, .55f, EV - .02f, Full( NL ) );
	Clap( PAINTW, TF, Xp, .55f, TH, Full( TX1 - TX0 ) ); Clap( PAINTW, TR, Yp, .55f, TH, Full( -TY ) ); Clap( PAINTW, TL, Ym, .55f, TH, Full( -TY ) ); Clap( PAINTW, new( TX1, .4f, 0 ), Xm, 7.4f, TH, Full( TX1 - TX0 ) ); foreach ( var (a, t) in new[] { (new Vector3( TX1, 0, 0 ), Yp), (new Vector3( TX0, .4f, 0 ), Ym) } ) Clap( PAINTW, a, t, 7.2f, TH, Full( .4f ) );
	Corner( PAINTW, 0, 0, -1, -1, .5f, EV + .05f ); Corner( PAINTW, NW, 0, 1, -1, .5f, EV + .05f ); Corner( PAINTW, 0, NL, -1, 1, .5f, EV + .05f ); Corner( PAINTW, NW, NL, 1, 1, .5f, EV + .05f ); Corner( PAINTW, TX0, TY, -1, -1, .5f, TH, .16f ); Corner( PAINTW, TX1, TY, 1, -1, .5f, TH, .16f ); Corner( PAINTW, TX0, .4f, -1, 1, 7.4f, TH ); Corner( PAINTW, TX1, .4f, 1, 1, 7.4f, TH );
	Plinth( "stone", "stone_brick_tile_01", -.3f, .56f, (F, Xp, NW), (R, Yp, NL), (K, Xm, NW), (L, Ym, NL), (TF, Xp, TX1 - TX0), (TR, Yp, -TY), (TL, Ym, -TY) );
	Gable( SHINGLE, 0, NW, -.35f, NL + .35f, EV, P, .45f, "slate", .12f, WOOD );
	// Belfry: louvred stage, cornice, bell, broach spire
	float cx = 5, cy = -1.5f, hb = 1.72f, b0 = TH + .25f, b1 = TH + 2.7f; void Ring( float h, float z0, float z1 ) { B( PAINTW, cx - h, cy - h, z0, cx + h, cy - h + .12f, z1 ); B( PAINTW, cx - h, cy + h - .12f, z0, cx + h, cy + h, z1 ); B( PAINTW, cx - h, cy - h + .12f, z0, cx - h + .12f, cy + h - .12f, z1 ); B( PAINTW, cx + h - .12f, cy - h + .12f, z0, cx + h, cy + h - .12f, z1 ); }
	Use( "trim" ); Ring( 2.12f, TH - .02f, TH + .1f ); Ring( 2.02f, TH - .18f, TH - .02f ); Deck( PAINTW, cx - 2.1f, cy - 2.1f, cx + 2.1f, cy + 2.1f, TH + .1f, true ); Deck( PAINTW, cx - 2.05f, cy - 2.05f, cx + 2.05f, cy + 2.05f, TH - .1f, false ); foreach ( int ix in new[] { -1, 1 } ) foreach ( int iy in new[] { -1, 1 } ) B( PAINTW, cx + ix * hb - .17f, cy + iy * hb - .17f, TH + .1f, cx + ix * hb + .17f, cy + iy * hb + .17f, b1 );
	Ring( hb + .06f, TH + .1f, b0 + .35f ); Ring( hb + .06f, b1 - .4f, b1 ); foreach ( int k in new[] { -1, 1 } ) for ( float z = b0 + .42f; z < b1 - .42f; z += .16f ) foreach ( var (p, q) in new[] { (-hb + .15f, -.82f), (.82f, hb - .15f) } ) { T( PAINTW, new( cx + p, cy + k * hb, z ), new( cx + q, cy + k * hb, z ), .1f, .06f, false ); T( PAINTW, new( cx + k * hb, cy + p, z ), new( cx + k * hb, cy + q, z ), .1f, .06f, false ); }
	foreach ( int k in new[] { -1, 1 } ) foreach ( float q in new[] { -.78f, .78f } ) { B( PAINTW, cx + q - .05f, cy + k * hb - .07f, b0 + .35f, cx + q + .05f, cy + k * hb + .07f, b1 - .4f ); B( PAINTW, cx + k * hb - .07f, cy + q - .05f, b0 + .35f, cx + k * hb + .07f, cy + q + .05f, b1 - .4f ); }
	Use( "raw" ); T( WOOD, new( cx - hb, cy, b1 - .5f ), new( cx + hb, cy, b1 - .5f ), .2f, .22f ); Kp( "bell_church", cx, cy, b1 - .61f, 90, null, false );
	Use( "trim" ); Ring( 2.02f, b1, b1 + .12f ); Ring( 2.14f, b1 + .12f, b1 + .22f ); Deck( PAINTW, cx - 2.1f, cy - 2.1f, cx + 2.1f, cy + 2.1f, b1 + .02f, false ); float sb = b1 + .22f, st = sb + 7.6f;
	Use( "slate" ); { Vector3 O( int i, float r, float z ) { float a = (i + .5f) * MathF.PI / 4; return new( cx + r * MathF.Cos( a ), cy + r * MathF.Sin( a ), z ); } var sq = new Vector3[] { new( cx + 2.14f, cy - 2.14f, sb ), new( cx + 2.14f, cy + 2.14f, sb ), new( cx - 2.14f, cy + 2.14f, sb ), new( cx - 2.14f, cy - 2.14f, sb ) }; var ap = new Vector3( cx, cy, st ); float zo = sb + 1.5f, ro = 1.72f;
		void Tri( params Vector3[] p ) { var m = (p[0] + p[1]) / 2; var ev = (p[1] - p[0]).Normal; var up = (p[^1] - m).Normal; Face( SHINGLE, p, p.Select( v => new Vector2( Vector3.Dot( v - m, ev ), -Vector3.Dot( v - m, up ) ) / 3.2512f ).ToArray() ); }
		for ( int i = 0; i < 8; i++ ) Tri( O( i, ro, zo ), O( i + 1, ro, zo ), ap ); for ( int i = 0; i < 4; i++ ) { int e = i * 2 + 7; Tri( sq[i], sq[(i + 1) % 4], O( e + 1, ro, zo ), O( e, ro, zo ) ); var c = sq[(i + 1) % 4]; Tri( c, O( e + 2, ro, zo ), O( e + 1, ro, zo ) ); } }
	Use( "bronze" ); Rod( GALV, new( cx, cy, st - .3f ), new( cx, cy, st + 1.5f ), .03f, 8 ); Lathe( GALV, new( cx, cy, st + .1f ), new[] { (0f, -.12f), (.1f, -.06f), (.12f, 0f), (.1f, .06f), (0f, .12f) }, 12, 1 ); T( GALV, new( cx - .32f, cy, st + 1.05f ), new( cx + .32f, cy, st + 1.05f ), .05f, .05f );
	Steps( 3.7f, 6.3f, TY, FF, 3, .32f ); foreach ( float x in new[] { 3.75f, 6.25f } ) { Use( "steel" ); Rod( GALV, new( x, TY - .1f, .3f ), new( x, TY - .1f, FF + .95f ), .02f ); Rod( GALV, new( x, TY - .9f, .1f ), new( x, TY - .9f, 1.05f ), .02f ); Rod( GALV, new( x, TY - .9f, 1.05f ), new( x, TY - .1f, FF + .95f ), .022f ); }
	// Inside: porch, nave, sanctuary
	Room( TX0 + W, TY + W, TX1 - W, -.01f, FF, 3.7f, "white", PLAST, FLOORK, true, true, 1.1f, PLAST ); Room( W, W, NW - W, NL - W, FF, EV, "white", PLAST, FLOORK, true, false ); Use( "white" ); GableSkin( PLAST, W, NW - W, W, EV, rz - .1f, true ); GableSkin( PLAST, W, NW - W, NL - W, EV, rz - .1f, false );
	Use( "raw" ); foreach ( float y in new[] { .35f, 3.2f, 6.4f, 9.6f, 12.8f, 16f } ) { T( DARK, new( W, y, EV - .05f ), new( NW - W, y, EV - .05f ), .18f, .26f ); foreach ( int k in new[] { -1, 1 } ) { T( DARK, new( 5 + k * 4.8f, y, EV - .05f ), new( 5, y, rz - .33f ), .16f, .22f ); T( DARK, new( 5 + k * .1f, y, EV + .3f ), new( 5 + k * 2.3f, y, EV + 2.25f ), .1f, .14f ); T( DARK, new( 5 + k * 4.78f, y, 3.2f ), new( 5 + k * 3.7f, y, EV - .15f ), .12f, .16f ); B( DARK, 5 + k * 4.72f - .08f, y - .09f, FF, 5 + k * 4.72f + .08f, y + .09f, EV - .1f ); } T( DARK, new( 5, y, EV ), new( 5, y, rz - .4f ), .16f, .16f ); }
	foreach ( int k in new[] { -1, 1 } ) foreach ( float q in new[] { 1.2f, 2.5f, 3.8f } ) T( DARK, new( 5 + k * q, W, rz - q - .2f ), new( 5 + k * q, NL - W, rz - q - .2f ), .1f, .1f );
	for ( int r = 0; r < 9; r++ ) foreach ( float x in new[] { 2.3f, 7.7f } ) Kp( "pew_timber", x, 3.55f + r * 1.08f, FF, 180 ); Use( "rug" ); Deck( RUGM, 4.35f, .4f, 5.65f, 14.2f, FF + .012f, true );
	Use( "floor" ); Box( FLOORW, new( .6f, 14.4f, FF ), new( 9.4f, NL - W, FF + .18f ) ); Box( FLOORW, new( .9f, 14.7f, FF + .18f ), new( 9.1f, NL - W, FF + .36f ) ); Kp( "altar_table", 5, 16.55f, FF + .36f, 0 ); Kp( "lectern_timber", 2.5f, 15.5f, FF + .36f, 0 ); Use( "raw" ); B( DARK, 4.9f, 17.7f, 2.9f, 5.1f, 17.79f, 5.6f ); B( DARK, 4.25f, 17.7f, 4.6f, 5.75f, 17.79f, 4.8f );
	foreach ( float x in new[] { 7.4f, 8.2f } ) Pl( "wooden_chair", x, 17.1f, FF + .36f, -90 ); Pl( "wooden_table_03", 3.75f, -2.4f, FF, 0 ); Pl( "books_03", 3.75f, -2.4f, FF + .55f, 30 );
	foreach ( float y in new[] { 3.2f, 6.4f, 9.6f, 12.8f } ) Hg( "light_ring_small", 5, y, EV - .18f, 1.5f, y * 20 ); Glow( 5, 4.8f, 3.4f, 9, 1.4f ); Glow( 5, 11, 3.4f, 9, 1.4f ); Glow( 5, 16f, 3.8f, 7, 1.3f ); Glow( 5, -1.6f, 3.1f, 4.5f, .8f );
	Done();
}

// ======== Two bungalows. Local front -y faces the road. gableFront turns the ridge; furnish fills the rooms.
void House( string name, Vector3 at, string wall, Color paint, bool gableFront, bool furnish )
{
	if ( !Part( name, at, 90 ) ) return;
	const float LX = 10, LY = 9, FF = .5f, C1 = 3.1f, EV = 3.35f, PT = .62f, W = .18f, XM = 5.5f; var F = new Vector3( 0, 0, 0 ); var R = new Vector3( LX, 0, 0 ); var K = new Vector3( LX, LY, 0 ); var L = new Vector3( 0, LY, 0 );
	Door( F, Xp, 3.9f, 1.05f, FF, 2.25f, W, "trim", PAINTW, true, "wooden_door_01a", false, 98, paint ); Win( F, Xp, 1.2f, 1.35f, 1.7f, 1.35f, W, "trim", PAINTW, true, 4 ); Win( F, Xp, 7.1f, 1.35f, 1.1f, 1.35f, W );
	Win( L, Ym, 6.2f, 1.35f, 1f, 1.35f, W ); Win( L, Ym, 1.4f, 1.6f, 1.1f, 1.1f, W ); Win( R, Yp, 1.4f, 1.35f, 1f, 1.35f, W ); Win( R, Yp, 4.65f, 1.9f, .6f, .7f, W ); Win( R, Yp, 6.9f, 1.35f, 1f, 1.35f, W ); Win( K, Xm, 1.6f, 1.35f, 1f, 1.35f, W ); Win( K, Xm, 6.5f, 1.6f, 1.2f, 1.05f, W ); Door( K, Xm, 8.2f, 1.02f, FF, 2.2f, W, "trim", PAINTW, true, "wooden_door_01a", true, 88, paint );
	void In( float y, string leaf ) { Door( new( XM + .12f, y, 0 ), Yp, 0, 1.02f, FF, 2.2f, .12f, "trim", PAINTW, false ); if ( leaf != null ) Hinge( Pl( leaf, XM + .1f, y + .03f, FF + .01f, 88, .8f ), 92 ); }
	In( 2.4f, "wooden_door_01b" ); In( 4.15f, null ); In( 6.9f, "wooden_door_01b" ); Door( new( .9f, 5.4f, 0 ), Xp, 0, 1.5f, FF, 2.25f, .12f, "trim", PAINTW, false );
	Use( wall ); float rz; if ( gableFront ) { rz = EV + LX / 2 * PT; Clap( PAINTW, F, Xp, .55f, rz - .1f, Gab( LX, EV, PT ) ); Clap( PAINTW, K, Xm, .55f, rz - .1f, Gab( LX, EV, PT ) ); Clap( PAINTW, R, Yp, .55f, EV - .02f, Full( LY ) ); Clap( PAINTW, L, Ym, .55f, EV - .02f, Full( LY ) ); Gable( SHINGLE, 0, LX, -.4f, LY + .4f, EV, PT, .45f ); }
	else { rz = EV + LY / 2 * PT; Clap( PAINTW, R, Yp, .55f, rz - .1f, Gab( LY, EV, PT ) ); Clap( PAINTW, L, Ym, .55f, rz - .1f, Gab( LY, EV, PT ) ); Clap( PAINTW, F, Xp, .55f, EV - .02f, Full( LX ) ); Clap( PAINTW, K, Xm, .55f, EV - .02f, Full( LX ) );
		Use( "roof" ); float e = EV - .45f * PT; Roof( SHINGLE, new Vector3[] { new( -.4f, -.45f, e ), new( LX + .4f, -.45f, e ), new( LX + .4f, LY / 2, rz ), new( -.4f, LY / 2, rz ) }, Xp ); Roof( SHINGLE, new Vector3[] { new( LX + .4f, LY + .45f, e ), new( -.4f, LY + .45f, e ), new( -.4f, LY / 2, rz ), new( LX + .4f, LY / 2, rz ) }, Xp ); T( SHINGLE, new( -.4f, LY / 2, rz + .02f ), new( LX + .4f, LY / 2, rz + .02f ), .26f, .06f ); Use( "trim" ); foreach ( float x in new[] { -.38f, LX + .38f } ) foreach ( int k in new[] { -1, 1 } ) T( PAINTW, new( x, LY / 2 + k * (LY / 2 + .45f), e - .12f ), new( x, LY / 2, rz - .12f ), .036f, .19f ); }
	foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (LX, 0, 1, -1), (0, LY, -1, 1), (LX, LY, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, .5f, EV ); Plinth( gableFront ? "brick" : "stone", gableFront ? BRICK : "stone_brick_tile_01", -.3f, .56f, (F, Xp, LX), (R, Yp, LY), (K, Xm, LX), (L, Ym, LY) );
	// Attic vents, chimney, gutters
	Use( "trim" ); foreach ( var (a, t, l) in gableFront ? new[] { (F, Xp, LX), (K, Xm, LX) } : new[] { (R, Yp, LY), (L, Ym, LY) } ) { float c = l / 2, zv = rz - 1.75f; Bx( a, t, PAINTW, c - .42f, c - .34f, zv, zv + .8f, .02f, .06f ); Bx( a, t, PAINTW, c + .34f, c + .42f, zv, zv + .8f, .02f, .06f ); Bx( a, t, PAINTW, c - .42f, c + .42f, zv + .8f, zv + .88f, .02f, .07f ); Bx( a, t, PAINTW, c - .42f, c + .42f, zv - .08f, zv, .02f, .07f ); for ( float z = zv + .04f; z < zv + .78f; z += .095f ) Bx( a, t, PAINTW, c - .34f, c + .34f, z, z + .05f, .015f, .05f ); }
	Use( "brick" ); { float chx = gableFront ? 7.8f : 2.2f, chy = 6.2f, zt = rz + .9f; Box( BRICK, new( chx - .32f, chy - .32f, EV ), new( chx + .32f, chy + .32f, zt ) ); Box( BRICK, new( chx - .39f, chy - .39f, zt - .2f ), new( chx + .39f, chy + .39f, zt ) ); Use( "round" ); Lathe( BRICK, new( chx, chy, zt ), new[] { (.13f, 0f), (.11f, .32f), (.13f, .36f), (.09f, .36f), (.09f, .05f) }, 10, 1 ); }
	Use( "steel" ); if ( gableFront ) foreach ( float x in new[] { -.5f, LX + .5f } ) { T( STEELP, new( x, -.4f, EV - .33f ), new( x, LY + .4f, EV - .33f ), .11f, .09f ); float w = x < 0 ? -.07f : LX + .07f; T( STEELP, new( w, LY - .25f, .1f ), new( w, LY - .25f, EV - .6f ), .08f, .07f ); T( STEELP, new( w, LY - .25f, EV - .62f ), new( x, LY - .25f, EV - .36f ), .07f, .07f ); } else foreach ( float y in new[] { -.5f, LY + .5f } ) { T( STEELP, new( -.4f, y, EV - .33f ), new( LX + .4f, y, EV - .33f ), .11f, .09f ); float w = y < 0 ? -.07f : LY + .07f; T( STEELP, new( LX - .25f, w, .1f ), new( LX - .25f, w, EV - .6f ), .07f, .08f ); T( STEELP, new( LX - .25f, w, EV - .62f ), new( LX - .25f, y, EV - .36f ), .07f, .07f ); }
	// Porch
	float px0 = gableFront ? 0 : 2.6f, px1 = gableFront ? LX : 6.3f, PD = gableFront ? 2.3f : 1.7f; Use( "deck" ); for ( float x = px0; x < px1 - .05f; x += .152f ) B( WOOD, x, -PD, FF - .08f, MathF.Min( px1, x + .145f ), 0, FF - .04f ); Use( "trim" ); T( PAINTW, new( px0, -PD + .02f, FF - .17f ), new( px1, -PD + .02f, FF - .17f ), .05f, .2f ); foreach ( float x in new[] { px0 + .02f, px1 - .02f } ) T( PAINTW, new( x, -PD, FF - .17f ), new( x, 0, FF - .17f ), .05f, .2f ); for ( float x = px0 + .1f; x < px1; x += .18f ) T( PAINTW, new( x, -PD + .03f, -.1f ), new( x, -PD + .03f, FF - .25f ), .04f, .09f, false );
	foreach ( float x in gableFront ? new[] { .2f, 3.4f, 5.45f, LX - .2f } : new[] { px0 + .1f, px1 - .1f } ) { if ( gableFront ) { Use( "brick" ); Box( BRICK, new( x - .2f, -PD + .02f, -.1f ), new( x + .2f, -PD + .42f, 1.35f ) ); Use( "trim" ); B( PAINTW, x - .24f, -PD - .02f, 1.35f, x + .24f, -PD + .46f, 1.42f ); B( PAINTW, x - .11f, -PD + .11f, 1.42f, x + .11f, -PD + .33f, 2.72f ); } else { B( PAINTW, x - .07f, -PD + .05f, FF - .04f, x + .07f, -PD + .19f, 2.8f ); B( PAINTW, x - .1f, -PD + .02f, FF - .04f, x + .1f, -PD + .22f, FF + .2f ); } }
	float yb = gableFront ? -PD + .22f : -PD + .12f, zb = gableFront ? 2.82f : 2.88f; Use( "trim" ); T( PAINTW, new( px0, yb, zb ), new( px1, yb, zb ), .16f, .2f );
	if ( gableFront ) { Use( "roof" ); Roof( SHINGLE, new Vector3[] { new( -.3f, -PD - .3f, 2.98f ), new( LX + .3f, -PD - .3f, 2.98f ), new( LX + .3f, 0, 3.7f ), new( -.3f, 0, 3.7f ) }, Xp, .08f ); Use( "white" ); Deck( CEILM, 0, -PD + .1f, LX, 0, 2.9f, false ); Use( wall ); foreach ( float x in new[] { 0f, LX } ) { var f = new Vector3[] { new( x, -PD + .15f, 2.88f ), new( x, 0, 2.88f ), new( x, 0, 3.6f ), new( x, -PD + .15f, 3.0f ) }; Face( PAINTW, x > 0 ? f : f.Reverse().ToArray() ); } }
	else { float c = (px0 + px1) / 2, h = (px1 - px0) / 2; Use( "white" ); Deck( CEILM, px0, -PD, px1, 0, 2.96f, false ); Use( wall ); Face( PAINTW, new Vector3[] { new( px0, -PD + .06f, 2.95f ), new( px1, -PD + .06f, 2.95f ), new( c, -PD + .06f, 2.95f + h * .6f ) } ); Gable( SHINGLE, px0, px1, -PD - .25f, 1.4f, 3.05f, .6f, .25f ); Use( "trim" ); foreach ( float x in new[] { px0 + .1f, px1 - .1f } ) T( PAINTW, new( x, -PD, zb ), new( x, 0, zb ), .12f, .18f ); }
	Steps( 3.8f, 5.05f, -PD, FF - .04f, 2 ); void Rl( float a, float b ) { T( PAINTW, new( a, yb, FF + .86f ), new( b, yb, FF + .86f ), .07f, .05f ); T( PAINTW, new( a, yb, FF + .1f ), new( b, yb, FF + .1f ), .05f, .05f ); for ( float x = a + .13f; x < b; x += .13f ) T( PAINTW, new( x, yb, FF + .1f ), new( x, yb, FF + .86f ), .028f, .028f, false ); } Use( "trim" ); if ( gableFront ) { Rl( .4f, 3.2f ); Rl( 5.65f, LX - .4f ); } else { Rl( px0 + .17f, 3.7f ); Rl( 5.15f, px1 - .17f ); }
	Use( "conc" ); Box( CONC, new( .65f, LY, -.1f ), new( 1.95f, LY + 1.1f, FF - .05f ) ); Box( CONC, new( .65f, LY + 1.1f, -.1f ), new( 1.95f, LY + 1.4f, .22f ) ); Pl( "electricalmeter", LX + .03f, 8.3f, 1.8f, 0 ); Kp( "light_wall_lantern", 5.3f, 0, 2.5f, 0, gableFront ? "green" : null, false ); Kp( "hose_reel", LX + .03f, 6.6f, .95f, 90, gableFront ? "turq" : null ); Kp( "mailbox_wall", 5.35f, 0, FF + 1.1f, 0, gableFront ? "red" : "white" );
	// Living room, kitchen, two bedrooms, bathroom
	Room( W, W, XM, 5.4f, FF, C1, gableFront ? "sage" : "white", PLAST, FLOORW ); Room( W, 5.52f, XM, LY - W, FF, C1, "cream", PLAST, TILEB ); Room( XM + .12f, W, LX - W, 3.9f, FF, C1, gableFront ? "blue" : "white", PLAST, FLOORK ); Room( XM + .12f, 4.02f, LX - W, 5.9f, FF, C1, "white", PLAST, TILEB, true, true, 1.25f, TILEW ); Room( XM + .12f, 6.02f, LX - W, LY - W, FF, C1, gableFront ? "paper" : "white", gableFront ? WALLP : PLAST, FLOORK );
	foreach ( var (x, y) in new[] { (2.8f, 2.8f), (2.8f, 7.1f), (7.7f, 2f), (7.7f, 5f), (7.7f, 7.4f) } ) Ka( "light_schoolhouse light_flush_drum light_schoolhouse:white light_flush:white", x, y, C1, 0, 6, false ); foreach ( var (x, y, r) in new[] { (2.8f, 2.8f, 6f), (2.8f, 7.1f, 5f), (7.7f, 2f, 5f), (7.7f, 6.4f, 6f) } ) Glow( x, y, C1 - .5f, r, 1f );
	Pl( "bathtub_01", 8.7f, 5.4f, FF, 0 ); Pl( "toilet_a", 9.35f, 4.45f, FF, 180 ); Pl( "sink_01", 7.6f, 4.05f, FF, 90 ); Pl( "radiator", 5.44f, 1.4f, FF + .1f, 180 );
	float ky = LY - W; Counter( new( .9f + 1.15f, ky - .58f, 0 ), Xp, 1.7f, .58f, .9f, "counter", "wood_trim_03", FF, .56f ); Counter( new( 4.5f, ky - .58f, 0 ), Xp, .95f, .58f, .9f, "counter", "wood_trim_03", FF, .5f ); Pl( "old_cooker", 4.12f, ky - .4f, FF, -90 ); Use( "steel" ); foreach ( var (x0, y0, x1, y1) in new[] { (2.6f, 8.36f, 3.2f, 8.39f), (2.6f, 8.68f, 3.2f, 8.71f), (2.6f, 8.36f, 2.63f, 8.71f), (3.17f, 8.36f, 3.2f, 8.71f) } ) B( GALV, x0, y0, FF + .89f, x1, y1, FF + .915f ); Rod( GALV, new( 2.9f, 8.75f, FF + .9f ), new( 2.9f, 8.75f, FF + 1.14f ), .012f ); Rod( GALV, new( 2.9f, 8.75f, FF + 1.14f ), new( 2.9f, 8.55f, FF + 1.12f ), .012f ); Use( "dark" ); Deck( GALV, 2.63f, 8.39f, 3.17f, 8.68f, FF + .904f, true );
	if ( furnish )
	{
		Pl( "fridge", 5.1f, 6f, FF, 180, .82f ); Pl( "wooden_table_01", 3.9f, 6.4f, FF, 0, .82f ); Pl( "wooden_chair", 3.9f, 5.65f, FF, 90 ); Pl( "wooden_chair", 3.15f, 6.4f, FF, 5 ); Pl( "sofa", 3.5f, 4.8f, FF, -90 ); Pl( "upholstered_armchair", .8f, 3f, FF - .039f, 5 ); Pl( "coffeetablea", 3.2f, 3.5f, FF, 90 ); Pl( "wooden_table_03", 2.05f, .55f, FF, 90 ); Pl( "tv", 2.05f, .55f, FF + .56f, 90 ); Pl( "picture_frame_01", .2f, 4.4f, 2.1f, 0 ); Pl( "picture_frame_02", 3.6f, 5.38f, 2.1f, -90 ); Use( "rug" ); Deck( RUGM, 1.6f, 2.4f, 4.2f, 4.3f, FF + .012f, true );
		Kp( "bed_panel_double", 8.62f, 2.05f, FF, 270, "walnut_rust" ); Kp( "wardrobe_panel", 6.5f, .52f, FF, 180, "white" ); Kp( "bed_iron_single", 8.63f, 7.75f, FF, 270 ); Kp( "nightstand_open", 9.4f, 6.8f, FF, 270 ); Pl( "cabinet_a3", 6.4f, 8.6f, FF, -90 ); Kp( "chair_adirondack", 1.4f, -1.0f, FF - .04f, 12, "turq" ); Kp( "bench_plank", 7.8f, -.5f, FF - .04f, 0, "grey" ); Kp( "pot_round", 5.35f, -.35f, FF - .04f, 0, "blue" ); Kp( "mat_door", 4.4f, -.45f, FF - .04f, 0, "green" );
	}
	else { Pl( "cardboard_carton_01", 4.7f, 4.7f, FF, 12 ); Pl( "step_ladder_01", 3.6f, 4.6f, FF, 30 ); Use( "fence" ); T( WOOD, new( 7.4f, -4.2f, -.3f ), new( 7.4f, -4.2f, 1.5f ), .09f, .09f ); Use( "navy" ); B( PAINTW, 6.75f, -4.27f, .95f, 7.36f, -4.23f, 1.42f ); Sign( "TO LET", new( 7.05f, -4.285f, 1.19f ), -90, .1f, new Color( .95f, .93f, .85f ) ); }
	Done();
}
House( "House No 4", new Vector3( -14, 861, YARD ), "bluewall", new Color( .5f, .2f, .16f ), true, true ); House( "House No 2", new Vector3( -13.4f, 845, YARD ), "ochre", new Color( .22f, .34f, .3f ), false, false );

// ======== Two-storey brick general store. Local front -y faces west onto Chapel Road.
if ( Part( "General Store", new Vector3( 8.4f, 857.5f, YARD ), -90 ) )
{
	const float SW = 11, SD = 12, FF = .18f, C1 = 3.7f, F2 = 4f, C2 = 6.7f, TOP = 7.9f, W = .3f; var F = new Vector3( 0, 0, 0 ); var R = new Vector3( SW, 0, 0 ); var K = new Vector3( SW, SD, 0 ); var L = new Vector3( 0, SD, 0 ); var walls = new[] { (F, Xp, SW), (R, Yp, SD), (K, Xm, SW), (L, Ym, SD) };
	Door( F, Xp, 4.9f, 1.2f, FF, 2.5f, W, "trim", PAINTW, true, "wooden_door_01a", false, 98, new Color( .16f, .22f, .34f ) ); Win( F, Xp, .75f, FF + .75f, 3.6f, 2.15f, W, "trim", PAINTW, true, 4 ); Win( F, Xp, 6.65f, FF + .75f, 3.6f, 2.15f, W, "trim", PAINTW, true, 4 );
	foreach ( float s in new[] { 1.3f, 3.75f, 6.25f, 8.7f } ) Win( F, Xp, s, 4.75f, 1f, 1.65f, W ); foreach ( float s in new[] { 2f, 5.4f, 9f } ) { Win( R, Yp, s, 4.75f, 1f, 1.5f, W ); Win( L, Ym, s, 4.75f, 1f, 1.5f, W ); } Win( R, Yp, 9f, 1.5f, 1f, 1.3f, W ); Win( K, Xm, 2f, 4.75f, 1f, 1.5f, W ); Win( K, Xm, 7.6f, 4.75f, 1f, 1.5f, W ); Door( K, Xm, 4.2f, 1.2f, FF, 2.4f, W, "trim", PAINTW, false, "wooden_door_01b", false, 92 );
	Door( new( 8.2f, 8.62f, 0 ), Xp, 0, 1.1f, FF, 2.3f, .12f, "trim", PAINTW, false ); { ops[^1] = (new( 8.2f, 8.55f, FF ), new( 9.3f, 8.8f, FF + 2.3f )); }
	Use( "brickred" ); foreach ( var (a, t, l) in walls ) { Skin( BRICK, a.WithZ( -.3f ), t, l, TOP ); void Pier( float s0, float s1, float z0, float z1, float d ) { var n = new Vector3( t.y, -t.x, 0 ); var p = a + t * s0; var q = a + t * s1 + n * d; Box( BRICK, new( MathF.Min( p.x, q.x ), MathF.Min( p.y, q.y ), z0 ), new( MathF.Max( p.x, q.x ), MathF.Max( p.y, q.y ), z1 ) ); } Pier( 0, .5f, -.2f, TOP, .07f ); Pier( l - .5f, l, -.2f, TOP, .07f ); Pier( .5f, l - .5f, TOP - .36f, TOP - .1f, .1f ); }
	Use( "stone" ); foreach ( var (a, t, l) in walls ) Bx( a, t, CONC, -.12f, l + .12f, TOP, TOP + .12f, -.4f, .14f ); foreach ( var h in Holes( F, Xp ).Where( h => h.z0 > 4 ) ) Bx( F, Xp, CONC, h.s0 - .2f, h.s1 + .2f, h.z1 + .14f, h.z1 + .36f, 0, .07f );
	Use( "trim" ); Bx( F, Xp, PAINTW, .1f, SW - .1f, 3.25f, 4.05f, 0, .12f ); Bx( F, Xp, PAINTW, 0, SW, 4.05f, 4.2f, 0, .34f ); for ( float x = .3f; x < SW - .1f; x += .65f ) Bx( F, Xp, PAINTW, x - .05f, x + .05f, 3.86f, 4.05f, .12f, .28f ); Bx( F, Xp, PAINTW, 0, SW, 7.35f, 7.5f, .1f, .42f ); for ( float x = .3f; x < SW - .1f; x += .65f ) Bx( F, Xp, PAINTW, x - .05f, x + .05f, 7.1f, 7.35f, 0, .34f );
	Use( "navy" ); Bx( F, Xp, PAINTW, .9f, SW - .9f, 3.36f, 3.86f, .12f, .15f ); Sign( "HARLAN GENERAL STORE", new( SW / 2, -.17f, 3.61f ), -90, .185f, new Color( .93f, .84f, .58f ) );
	foreach ( var (a, b) in new[] { (.75f, 4.35f), (6.65f, 10.25f) } ) { Use( "navy" ); Bx( F, Xp, PAINTW, a - .1f, b + .1f, 0, FF + .62f, 0, .06f ); Use( "trim" ); for ( float x = a; x < b - .1f; x += .9f ) { Bx( F, Xp, PAINTW, x + .06f, x + .84f, FF + .08f, FF + .13f, .06f, .08f ); Bx( F, Xp, PAINTW, x + .06f, x + .84f, FF + .48f, FF + .53f, .06f, .08f ); Bx( F, Xp, PAINTW, x + .06f, x + .11f, FF + .13f, FF + .48f, .06f, .08f ); Bx( F, Xp, PAINTW, x + .79f, x + .84f, FF + .13f, FF + .48f, .06f, .08f ); } }
	Use( "navy" ); Bx( R, Yp, PAINTW, 1f, 8f, 1.5f, 3.5f, 0, .03f ); Sign( "HARLAN\nGENERAL STORE", new( SW + .036f, 4.5f, 2.5f ), 0, .27f, new Color( .9f, .82f, .6f ) );
	// Striped canvas awning
	for ( int i = 0; i < 22; i++ ) { float x0 = .1f + i * (SW - .2f) / 22, x1 = .1f + (i + 1) * (SW - .2f) / 22; Use( i % 2 == 0 ? "navy" : "white" ); var q = new Vector3[] { new( x0, -1.5f, 2.72f ), new( x1, -1.5f, 2.72f ), new( x1, -.12f, 3.25f ), new( x0, -.12f, 3.25f ) }; Face( PLAST, q ); Face( PLAST, q.Select( v => v - Vector3.Up * .012f ).Reverse().ToArray() ); var d = new Vector3[] { new( x0, -1.5f, 2.5f ), new( x1, -1.5f, 2.5f ), new( x1, -1.5f, 2.72f ), new( x0, -1.5f, 2.72f ) }; Face( PLAST, d ); Face( PLAST, d.Select( v => v + new Vector3( 0, .01f, 0 ) ).Reverse().ToArray() ); } Use( "steel" ); foreach ( float x in new[] { .15f, SW - .15f } ) Rod( GALV, new( x, -.1f, 2.6f ), new( x, -1.48f, 2.7f ), .015f ); Rod( GALV, new( .1f, -1.49f, 2.7f ), new( SW - .1f, -1.49f, 2.7f ), .015f );
	Use( "tin" ); Deck( "roof_bitumen_panels", .3f, .3f, SW - .3f, SD - .3f, TOP - .55f, true ); Use( "brickred" ); foreach ( var (a, t, l) in new[] { (new Vector3( .3f, SD - .3f, TOP - .55f ), Xp, SW - .6f), (new( SW - .3f, .3f, TOP - .55f ), Xm, SW - .6f), (new( .3f, .3f, TOP - .55f ), Yp, SD - .6f), (new( SW - .3f, SD - .3f, TOP - .55f ), Ym, SD - .6f) } ) Skin( BRICK, a, t, l, TOP );
	Steps( 4.7f, 6.3f, 0, FF, 1, .35f );
	// Shop, stock room, and a clear upper floor reached by the stock-room stair
	Room( W, W, SW - W, 8.62f, FF, C1, "sage", PLAST, "materials/sbox/floor/tile_b.vmat", true, true, 1f, PLAST ); Room( W, 8.74f, SW - W, SD - W, FF, C1, "white", PLAST, CONC, true, false ); var well = (.45f, 8.95f, 4.6f, 10f); Use( "white" ); Deck( CEILM, W, 8.74f, SW - W, SD - W, C1, false, well ); Room( W, W, SW - W, SD - W, F2, C2, "cream", PLAST, null ); Use( "floor" ); Deck( FLOORK, W, W, SW - W, SD - W, F2, true, well );
	Use( "trim" ); B( PAINTW, .4f, 8.9f, C1 - .01f, 4.65f, 8.95f, F2 + .01f ); B( PAINTW, .4f, 10f, C1 - .01f, 4.65f, 10.05f, F2 + .01f ); B( PAINTW, 4.6f, 8.95f, C1 - .01f, 4.65f, 10f, F2 + .01f ); B( PAINTW, .4f, 8.95f, C1 - .01f, .45f, 10f, F2 + .01f );
	Use( "raw" ); const int RS = 20; float rise = (F2 - FF) / RS, go = .215f; for ( int k = 0; k < RS - 1; k++ ) B( WOOD, 5.3f - (k + 1) * go - .02f, 8.98f, FF + (k + 1) * rise - .04f, 5.3f - k * go, 9.97f, FF + (k + 1) * rise ); foreach ( float y in new[] { 8.97f, 9.98f } ) T( WOOD, new( 5.35f, y, FF + .08f ), new( 1.2f, y, F2 - .16f ), .05f, .26f ); T( WOOD, new( 5.2f, 10.02f, FF + 1.15f ), new( 1.4f, 10.02f, F2 + .9f ), .05f, .08f ); foreach ( float x in new[] { 5.1f, 3.1f } ) T( WOOD, new( x, 10.02f, FF + (5.3f - x) * .888f ), new( x, 10.02f, FF + (5.3f - x) * .888f + 1.1f ), .06f, .06f );
	foreach ( var (a, b) in new[] { (new Vector3( 1.3f, 10.03f, F2 ), new Vector3( 4.63f, 10.03f, F2 )), (new Vector3( 4.63f, 8.9f, F2 ), new Vector3( 4.63f, 10.03f, F2 )), (new Vector3( .45f, 8.9f, F2 ), new Vector3( 4.63f, 8.9f, F2 )) } ) { foreach ( float z in new[] { .5f, .98f } ) T( WOOD, a + Vector3.Up * z, b + Vector3.Up * z, .05f, .08f ); int n = (int)MathF.Ceiling( (b - a).Length / 1.2f ); for ( int i = 0; i <= n; i++ ) T( WOOD, Vector3.Lerp( a, b, (float)i / n ), Vector3.Lerp( a, b, (float)i / n ) + Vector3.Up * 1.02f, .07f, .07f ); } Use( "floor" ); Deck( FLOORK, .44f, 8.94f, 1.22f, 10.01f, F2, true ); B( WOOD, .44f, 8.95f, F2 - .1f, 1.24f, 10f, F2 - .005f );
	// Fittings
	Counter( new( 1.95f, 3.4f, 0 ), Yp, 3.4f, .65f, .95f, "navy", POLISH, FF, .85f ); Pl( "cash_register", 1.65f, 4.9f, FF + .95f, 0 ); Pl( "kickstool", .75f, 5.2f, FF, 0 );
	foreach ( float y in new[] { 3f, 5.6f } ) for ( int i = 0; i < 3; i++ ) Ka( "shelf_shop_gondola shelf_shop_gondola:green shelf_shop_gondola:navy", 4.6f + i * 1.21f, y, FF, 0, 5 ); int wall = 0; foreach ( var id in new[] { "shelf_shop_tins", "shelf_shop_packets", "shelf_shop_bottles" } ) Kp( id, 1.02f + wall++ * 1.02f, 8.40f, FF, 0 ); foreach ( float y in new[] { 2.6f, 3.6f, 4.6f, 5.6f } ) Pl( "fridge", SW - W - .35f, y, FF, 180, .9f ); foreach ( var (x, y) in new[] { (1.1f, 1.1f), (2.1f, 1f), (9.2f, 1.1f) } ) { Pl( "wooden_crate_01", x, y, FF, 90 ); Pl( "wooden_crate_02", x, y, FF + .18f, 80 ); } foreach ( var (x, y, z) in new[] { (7.7f, 1f, 0f), (8.2f, 1f, 0f), (7.95f, 1f, .32f) } ) Pl( "flourbag", x, y, FF + z, Rr( -9, 9 ), 4 );
	Pl( "kitchen_shelving_01", 10.2f, 10.8f, FF, 180 ); Pl( "cardboard_carton_01", 9.9f, 9.5f, FF, 6 ); Pl( "woodencrate_01", 8.2f, 11.2f, FF, 3 );
	foreach ( var (x, y) in new[] { (3f, 2.6f), (8f, 2.6f), (3f, 6f), (8f, 6f) } ) Strip( x, y, C1 - .02f, false ); Glow( 5.5f, 4.4f, C1 - .5f, 9, 1.5f, true ); Glow( 6.5f, 10.2f, C1 - .5f, 6, 1f, true ); foreach ( var (x, y) in new[] { (3f, 4f), (8f, 4f), (7f, 9f) } ) Hg( "light_dome:navy", x, y, C2, .55f ); Glow( 5.5f, 5.5f, C2 - .5f, 10, 1.5f );
	Kp( "bench_park_cast", 2.5f, -.5f, .075f, 0, "green" ); Kp( "bin_square", 6.75f, -.45f, .075f, 0, "teak" ); Kp( "newsbox_rack", 7.4f, -.42f, .075f, 0 ); Kp( "phone_pedestal", 9.6f, -.4f, .075f, 0 ); Kp( "rack_wave", 4.2f, -2.2f, .075f, 0, "black" ); Kp( "bicycle_cruiser", 3.9f, -2.1f, .075f, 2, "foam" ); Pl( "water_drum_01", SW + .5f, 11f, 0, 0 ); Done();
}

// ======== Chapel Road Diner: steel-clad, long window band, counter stools and booths
if ( Part( "Diner", new Vector3( 9, 881, YARD ), -90 ) )
{
	const float DW = 15, DD = 8, FF = .35f, C1 = 3.05f, TOP = 3.75f, W = .16f; var F = new Vector3( 0, 0, 0 ); var R = new Vector3( DW, 0, 0 ); var K = new Vector3( DW, DD, 0 ); var L = new Vector3( 0, DD, 0 ); var walls = new[] { (F, Xp, DW), (R, Yp, DD), (K, Xm, DW), (L, Ym, DD) };
	Door( F, Xp, 6.95f, 1.1f, FF, 2.3f, W, "chrome", STEELP, false, "wooden_door_01a", false, 96, new Color( .55f, .13f, .1f ) ); foreach ( float s in new[] { .7f, 2.75f, 4.8f, 8.45f, 10.5f, 12.55f } ) Win( F, Xp, s, FF + .95f, 1.75f, 1.35f, W, "chrome", STEELP, true, 1 ); foreach ( var (a, t) in new[] { (R, Yp), (L, Ym) } ) Win( a, t, a == R ? .7f : 5.3f, FF + .95f, 1.9f, 1.35f, W, "chrome", STEELP, true, 1 );
	Win( K, Xm, 2f, FF + 1.3f, 1f, .9f, W, "chrome", STEELP ); Door( K, Xm, 6f, 1.05f, FF, 2.2f, W, "chrome", STEELP, false, "wooden_door_01b", false, 95 ); Door( new( 11.3f, 5.02f, 0 ), Xp, 0, 1.1f, FF, 2.25f, .12f, "trim", PAINTW, false ); { ops[^1] = (new( 11.3f, 4.95f, FF ), new( 12.4f, 5.2f, FF + 2.25f )); }
	Use( "chrome" ); foreach ( var (a, t, l) in walls ) { var hs = Holes( a, t ); var n = new Vector3( t.y, -t.x, 0 ); Vector3 P( float s, float zz, float d ) => (a + t * s + n * d).WithZ( zz ); for ( float z = .1f; z < TOP - .5f; z += .1f ) foreach ( var (p, q) in Cut( 0, l, hs.Where( h => h.z0 < z + .099f && h.z1 > z ).Select( h => (h.s0 - .01f, h.s1 + .01f) ) ) ) { Face( GALV, new[] { P( p, z, 0 ), P( q, z, 0 ), P( q, z + .05f, .022f ), P( p, z + .05f, .022f ) }, new Vector2[] { new( p / 2, .3f ), new( q / 2, .3f ), new( q / 2, .27f ), new( p / 2, .27f ) } ); Face( GALV, new[] { P( p, z + .05f, .022f ), P( q, z + .05f, .022f ), P( q, z + .1f, 0 ), P( p, z + .1f, 0 ) }, new Vector2[] { new( p / 2, .27f ), new( q / 2, .27f ), new( q / 2, .24f ), new( p / 2, .24f ) } ); } }
	Use( "seat" ); foreach ( var (a, t, l) in walls ) { foreach ( var (p, q) in Cut( 0, l, Holes( a, t ).Where( h => h.z0 < 1.1f ).Select( h => (h.s0 - .11f, h.s1 + .11f) ) ) ) Bx( a, t, STEELP, p, q, .98f, 1.14f, 0, .035f ); Bx( a, t, STEELP, -.02f, l + .02f, 2.84f, 3.1f, 0, .06f ); }
	Use( "chrome" ); foreach ( var (x, y, q) in new[] { (0f, 0f, .5f), (DW, 0, .75f), (DW, DD, 0f), (0, DD, .25f) } ) Lathe( GALV, new( x, y, 0 ), new[] { (.055f, .05f), (.055f, TOP - .5f) }, 6, .7f, false, q, q + .25f );
	foreach ( var (h, z0, z1) in new[] { (.5f, TOP - .5f, TOP - .42f), (.46f, TOP - .42f, TOP - .08f), (.5f, TOP - .08f, TOP) } ) { Use( h > .47f ? "chrome" : "white" ); for ( int i = 0; i < 4; i++ ) { var (a, t, l) = walls[i]; var n = new Vector3( t.y, -t.x, 0 ); Quad( STEELP, (a + n * h).WithZ( z0 ), (a + t * l + n * h).WithZ( z0 ), (a + t * l + n * h).WithZ( z1 ), (a + n * h).WithZ( z1 ) ); Lathe( STEELP, new( a.x, a.y, 0 ), new[] { (h, z0), (h, z1) }, 8, .8f, false, .5f + i * .25f, .75f + i * .25f ); } }
	Use( "white" ); void Slab( float h, float z, bool up ) { var p = new List<Vector3>(); foreach ( var (x, y, s) in new[] { (0f, 0f, .5f), (DW, 0f, .75f), (DW, DD, 0f), (0f, DD, .25f) } ) for ( int i = 0; i <= 8; i++ ) { float a = (s + i / 32f) * MathF.Tau; p.Add( new( x + h * MathF.Cos( a ), y + h * MathF.Sin( a ), z ) ); } if ( !up ) p.Reverse(); var mid = new Vector3( DW / 2, DD / 2, z ); for ( int i = 0; i < p.Count; i++ ) Face( STEELP, new[] { p[i], p[(i + 1) % p.Count], mid } ); }   // as triangles: the one face of 36 corners was lost, the diner had no roof
	 Slab( .5f, TOP, true ); Slab( .5f, TOP - .5f, false );
	Pl( "aircon", 11, 5.5f, TOP, 0, 1.6f ); Use( "steel" ); Rod( GALV, new( 4.5f, 6.6f, TOP ), new( 4.5f, 6.6f, TOP + 1.1f ), .14f, 12 );
	for ( float x = 3.2f; x < 12; x += 2.15f ) { B( GALV, x - .03f, .1f, TOP, x + .03f, .16f, TOP + 1.25f ); T( GALV, new( x, 1f, TOP ), new( x, .15f, TOP + 1.1f ), .04f, .04f ); } Use( "seat" ); B( STEELP, 2.7f, .02f, TOP + .3f, 12.3f, .1f, TOP + 1.3f ); Use( "chrome" ); foreach ( float z in new[] { .26f, 1.27f } ) B( STEELP, 2.65f, -.02f, TOP + z, 12.35f, .12f, TOP + z + .06f ); Sign( "CHAPEL ROAD DINER", new( 7.5f, -.005f, TOP + .82f ), -90, .33f, new Color( 1f, .95f, .8f ) );
	Plinth( "conc", CONC, -.3f, .12f, walls ); Steps( 6.6f, 8.4f, 0, FF, 2 ); Box( CONC, new( 7.6f, DD, -.1f ), new( 9.4f, DD + 1.2f, FF - .04f ) ); Box( CONC, new( 7.6f, DD + 1.2f, -.1f ), new( 9.4f, DD + 1.5f, .16f ) );
	Room( W, W, DW - W, 5.02f, FF, C1, "cream", PLAST, "materials/sbox/floor/tile_c.vmat", true, true, .9f, TILEW ); Room( W, 5.14f, DW - W, DD - W, FF, C1, "white", PLAST, TILEB, true, true, 1.6f, TILEW );
	// Counter, stools, back bar
	Counter( new( 2.2f, 3.35f, 0 ), Xp, 8.2f, .55f, 1.02f, "seat", "wood_trim_03", FF, .82f ); Use( "chrome" ); Bx( new( 2.2f, 3.35f, 0 ), Xp, GALV, -.03f, 8.23f, FF + .975f, FF + 1.022f, .05f, .065f ); Rod( GALV, new( 2.3f, 3.22f, FF + .2f ), new( 10.3f, 3.22f, FF + .2f ), .025f, 8 ); for ( float x = 2.75f; x < 10.2f; x += .92f ) Kp( "stool_bar_padded", x, 2.78f, FF, 180 + x * 40 % 30 );
	Use( "chrome" ); B( STEELP, 2.2f, 4.55f, FF + .1f, 9f, 5f, FF + .9f ); B( GALV, 2.18f, 4.5f, FF + .9f, 9.02f, 5.01f, FF + .94f ); foreach ( float z in new[] { 1.5f, 1.85f } ) B( GALV, 2.4f, 4.74f, FF + z, 6f, 5f, FF + z + .025f ); Goods( 2.5f, 5.9f, 4.87f, FF, -90, 1.525f, 1.875f ); Pl( "toaster", 3.2f, 4.75f, FF + .94f, -90 ); Pl( "microwave", 4.6f, 4.75f, FF + .94f, -90 ); Pl( "cash_register", 9.8f, 3.65f, FF + 1.02f, 90 ); Use( "dark" ); B( PAINTW, 6.5f, 4.98f, FF + 1.35f, 8.8f, 5.01f, FF + 2.2f ); Sign( "BREAKFAST ALL DAY\nEGGS 4.50   PIE 3.00\nCOFFEE 1.25   BURGER 6.75", new( 7.65f, 4.965f, FF + 1.77f ), -90, .06f, new Color( .9f, .86f, .72f ) );
	// Booths along the front windows
	foreach ( float x in new[] { 1.3f, 3.2f, 5.1f, 9.6f, 11.5f, 13.4f } ) { Kp( "booth_seat", x - .62f, W + .73f, FF, 90 ); Kp( "booth_seat", x + .62f, W + .73f, FF, 270 ); foreach ( float y in new[] { .41f, 1.17f } ) Kp( "table_restaurant_square", x, W + y, FF, 0, "red" ); }
	Pl( "old_cooker", 2f, 7.45f, FF, -90 ); Pl( "old_cooker", 2.85f, 7.45f, FF, -90 ); Pl( "kitchen_work_counter_03", 5.3f, 6.95f, FF, -90 ); Pl( "fridge", 14.3f, 6.2f, FF, 180, .9f ); Pl( "chestfreezer", 12.6f, 7.35f, FF, -90 ); Pl( "kitchen_shelving_01", .65f, 6.4f, FF, 0 ); Use( "chrome" ); B( GALV, 1.5f, 6.9f, FF + 2f, 3.4f, 7.83f, FF + 2.35f );
	foreach ( float x in new[] { 3f, 7.5f, 12f } ) { Strip( x, 2.4f, C1 - .02f, false ); Strip( x, 6.5f, C1 - .02f, false ); } Glow( 3.8f, 2.3f, C1 - .4f, 8, 1.4f ); Glow( 11.2f, 2.3f, C1 - .4f, 8, 1.4f ); Glow( 7, 6.5f, C1 - .4f, 8, 1.2f, true );
	Done();
}

// ======== Volunteer hall: 14 x 22 m, clear floor for players, sliding vehicle doors on the south side
if ( Part( "Volunteer Hall", new Vector3( 10, 904.5f, YARD ), -90 ) )
{
	const float HW = 14, HD = 22, FF = .15f, EV = 4.6f, PT = .55f, W = .2f, YB = 17.8f; float rz = EV + HW / 2 * PT; var F = new Vector3( 0, 0, 0 ); var R = new Vector3( HW, 0, 0 ); var K = new Vector3( HW, HD, 0 ); var L = new Vector3( 0, HD, 0 );
	Door( F, Xp, 6f, 2f, FF, 2.5f, W, "trim", PAINTW, true ); foreach ( int k in new[] { -1, 1 } ) { var g = Pl( "wooden_door_01a", 7 + k * .98f, W - .02f, FF + .01f, k < 0 ? 172 : 188, 1, true, new Color( .2f, .3f, .2f ) ); g.WorldScale = new Vector3( .9f, .81f, .905f ); Hinge( g, k < 0 ? -82 : 82 ); }
	foreach ( float s in new[] { 1.6f, 11.2f } ) Win( F, Xp, s, 1.3f, 1.2f, 1.8f, W, "trim", PAINTW, true, 3 ); foreach ( float s in new[] { 1.6f, 4.8f, 15.6f, 19.2f } ) Win( R, Yp, s, 1.3f, 1.2f, 1.8f, W, "trim", PAINTW, true, 3 ); foreach ( float s in new[] { 1.6f, 6.2f, 9.8f, 13.4f, 17f } ) Win( L, Ym, s, 1.3f, 1.2f, 1.8f, W, "trim", PAINTW, true, 3 );
	Door( R, Yp, 8.8f, 3.8f, FF, 3.3f, W, "trim", PAINTW, true ); { ops[^1] = (ops[^1].lo.WithZ( -1 ), ops[^1].hi); } Door( K, Xm, 9.6f, 1.05f, FF, 2.25f, W, "trim", PAINTW, true, "wooden_door_01b", false, 95 ); foreach ( float x in new[] { 2.9f, 9.9f } ) Door( new( x, YB, 0 ), Xp, 0, 1.15f, FF, 2.25f, .12f, "trim", PAINTW, false ); ops.Add( (new( 4.7f, YB - .02f, FF + 1f ), new( 6.6f, YB + .14f, FF + 2.1f )) ); Casing( new( 0, YB, 0 ), Xp, "trim", PAINTW, 4.7f, 6.6f, FF + 1f, FF + 2.1f, 0, .03f, .09f, false );
	Use( "hallwall" ); Clap( PAINTW, F, Xp, .4f, rz - .1f, Gab( HW, EV, PT ) ); Clap( PAINTW, K, Xm, .4f, rz - .1f, Gab( HW, EV, PT ) ); Clap( PAINTW, R, Yp, .4f, EV - .02f, Full( HD ) ); Clap( PAINTW, L, Ym, .4f, EV - .02f, Full( HD ) ); foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (HW, 0, 1, -1), (0, HD, -1, 1), (HW, HD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, .35f, EV, .18f );
	Plinth( "brick", BRICK, -.3f, .42f, (F, Xp, HW), (R, Yp, HD), (K, Xm, HW), (L, Ym, HD) ); Gable( RIB, 0, HW, -.45f, HD + .45f, EV, PT, .5f, "tin", .07f, WOOD );
	Use( "green" ); Bx( F, Xp, PAINTW, 3.2f, 10.8f, 4.5f, 5.3f, .03f, .08f ); Sign( "HARLAN VOLUNTEER HALL", new( 7, -.095f, 4.9f ), -90, .23f, new Color( .94f, .9f, .76f ) );
	Use( "trim" ); foreach ( float x in new[] { 5.2f, 8.8f } ) { B( PAINTW, x - .07f, -1.7f, 0, x + .07f, -1.56f, 2.9f ); T( PAINTW, new( x, -1.7f, 2.95f ), new( x, 0, 2.95f ), .1f, .14f ); } T( PAINTW, new( 5f, -1.63f, 3.02f ), new( 9f, -1.63f, 3.02f ), .12f, .16f ); Gable( RIB, 5f, 9f, -1.95f, 0, 3.1f, .35f, .2f, "tin", .06f ); Use( "hallwall" ); Face( PAINTW, new Vector3[] { new( 5, -1.6f, 3.1f ), new( 9, -1.6f, 3.1f ), new( 7, -1.6f, 3.78f ) } ); Use( "conc" ); Box( CONC, new( 5f, -1.9f, -.1f ), new( 9f, 0, .1f ) ); Quad( CONC, new( HW - .02f, 8.7f, FF ), new( HW + 1.3f, 8.7f, .01f ), new( HW + 1.3f, 12.7f, .01f ), new( HW - .02f, 12.7f, FF ) );
	foreach ( float s in new[] { 6.72f, 12.75f } ) { Use( "green" ); for ( float q = 0; q < 1.94f; q += .195f ) Bx( R, Yp, PAINTW, s + q, s + q + .19f, FF + .08f, 3.55f, .06f, .09f ); Use( "trim" ); foreach ( var (p, q, lo, hi) in new[] { (0f, 1.95f, .23f, .4f), (0, 1.95f, 3.37f, 3.55f), (0, 1.95f, 1.8f, 1.95f), (0, .14f, .4f, 3.37f), (1.81f, 1.95f, .4f, 3.37f) } ) Bx( R, Yp, PAINTW, s + p, s + q, lo, hi, .09f, .115f ); } Use( "steel" ); Bx( R, Yp, GALV, 6.7f, 14.7f, 3.66f, 3.76f, .05f, .14f );
	Room( W, W, HW - W, YB, FF, EV, "cream", PLAST, FLOORK, true, false, 1.2f, PAINTW ); Room( W, YB + .12f, 6.9f, HD - W, FF, 3.2f, "cream", PLAST, TILEB ); Room( 7.02f, YB + .12f, HW - W, HD - W, FF, 3.2f, "white", PLAST, CONC ); Use( "white" ); GableSkin( PLAST, W, HW - W, W, EV, rz - .08f, true ); GableSkin( PLAST, W, HW - W, YB, EV, rz - .08f, false );
	Use( "raw" ); foreach ( float y in new[] { .35f, 3.4f, 6.9f, 10.7f, 14.4f, 17.6f } ) { T( WOOD, new( W, y, EV - .02f ), new( HW - W, y, EV - .02f ), .18f, .28f ); T( WOOD, new( 7, y, EV ), new( 7, y, rz - .35f ), .16f, .18f ); foreach ( int k in new[] { -1, 1 } ) { T( WOOD, new( 7 + k * 6.75f, y, EV - .12f ), new( 7, y, rz - .3f ), .16f, .2f ); T( WOOD, new( 7 + k * .1f, y, EV + .2f ), new( 7 + k * 3.4f, y, EV + 1.72f ), .12f, .15f ); T( WOOD, new( 7 + k * 3.5f, y, EV ), new( 7 + k * 3.5f, y, EV + 1.65f ), .12f, .12f ); T( WOOD, new( 7 + k * 6.78f, y, 3.75f ), new( 7 + k * 5.9f, y, EV - .12f ), .12f, .15f ); } }
	foreach ( int k in new[] { -1, 1 } ) foreach ( float q in new[] { 1.7f, 3.5f, 5.3f } ) T( WOOD, new( 7 + k * q, W, rz - q * PT - .15f ), new( 7 + k * q, YB, rz - q * PT - .15f ), .1f, .12f );
	Use( "raw" ); B( POLISH, 4.6f, YB - .25f, FF + .97f, 6.7f, YB + .3f, FF + 1.01f ); Counter( new( 1f, HD - W - .58f, 0 ), Xp, 2.2f, .58f, .9f, "counter", "wood_trim_03", FF ); Counter( new( 5.98f, HD - W - .58f, 0 ), Xp, .85f, .58f, .9f, "counter", "wood_trim_03", FF ); /* the back door stays free */ Pl( "old_cooker", 5.6f, HD - W - .42f, FF, -90 ); Pl( "fridge", .6f, 18.9f, FF, 0, .85f ); Pl( "kitchen_shelving_01", 13.3f, 21.03f, FF, 180 ); for ( int i = 0; i < 5; i++ ) Pl( "wooden_chair", 7.6f + i * .55f, 21.3f, FF, -90 ); Pl( "wooden_table_02", 12f, 21.2f, FF, -90 ); Pl( "fire_extinguisher", 9.4f, YB - .1f, FF + .8f, -90 ); Pl( "clock_01", 8.3f, YB - .02f, 3.5f, -90, .4f );
	foreach ( float y in new[] { 3.4f, 8.8f, 14.4f } ) foreach ( float x in new[] { 3.8f, 10.2f } ) Hg( "light_dome light_dome:navy", x, y, EV + .3f, .95f ); foreach ( float y in new[] { 3.2f, 9f, 14.8f } ) Glow( 7, y, 4.2f, 11f, 1.7f ); Glow( 5.8f, 20, 2.7f, 7f, 1.2f );
	Done();
}

// ======== Ground, pavements, churchyard, vacant lot, street furniture (world metres)
if ( Part( "Village Ground", default, 0 ) )
{
	void Walk( float x0, float y0, float x1, float y1 ) { Use( "conc" ); bool ax = x1 - x0 > y1 - y0; float l = ax ? x1 - x0 : y1 - y0; int n = Math.Max( 1, (int)MathF.Round( l / 1.5f ) ); for ( int i = 0; i < n; i++ ) { float a = l * i / n + .006f, b = l * (i + 1) / n - .006f; Box( CONC, ax ? new( x0 + a, y0, YARD - .1f ) : new( x0, y0 + a, YARD - .1f ), ax ? new( x0 + b, y1, YARD + .075f ) : new( x1, y0 + b, YARD + .075f ) ); } }
	foreach ( var (a, b) in new[] { (843f, 860f), (866f, 882.6f), (888.4f, 906f) } ) Walk( 5.2f, a, 7f, b ); foreach ( var (a, b) in new[] { (843f, 873.4f), (879.6f, 906f) } ) Walk( -7f, a, -5.2f, b );
	Walk( 7, 846.6f, 8.36f, 857.4f ); Walk( 7, 872.4f, 8.4f, 874.6f ); Walk( 7, 895.5f, 8.1f, 899.5f ); Walk( -11.1f, 848.8f, -7, 850f ); Walk( -11.1f, 864.8f, -7, 866f ); Walk( -10.1f, 885.2f, -7, 887.8f );
	Way( 2.4f, .02f, false, true, true, V2( 4.6f, 885.4f ), V2( 20, 885.4f ), V2( 34, 885.4f ) ); Way( 1.9f, .031f, false, false, false, V2( 20.7f, 886.4f ), V2( 20.7f, 889.4f ) ); Way( 5.2f, .031f, false, true, true, V2( 24, 879 ), V2( 24, 861 ) ); Way( 2.2f, .042f, false, true, true, V2( 4.6f, 863 ), V2( 20, 863 ) ); Way( 2.2f, .02f, false, true, true, V2( -4.6f, 876.5f ), V2( -57, 876.5f ) ); Way( 2.2f, .031f, false, true, true, V2( -57, 875 ), V2( -57, 867 ) );
	Done();
}
if ( Part( "Village Fences", default, 0 ) )
{
	void Pickets( Vector2 a, Vector2 b ) { float l = (b - a).Length; var d = (b - a).Normal; for ( float q = 0; q <= l + .01f; q += .125f ) { var p = a + d * q; bool post = MathF.Abs( q % 2f ) < .06f || MathF.Abs( q % 2f ) > 1.94f; Use( "trim" ); T( PAINTW, Gp( p.x, p.y, post ? -.2f : .08f ), Gp( p.x, p.y, post ? 1.05f : .9f ), post ? .09f : .022f, post ? .09f : .07f, post ); } foreach ( float z in new[] { .25f, .7f } ) T( PAINTW, Gp( a.x, a.y, z ), Gp( b.x, b.y, z ), .035f, .07f ); }
	Pickets( V2( -7.6f, 866.4f ), V2( -7.6f, 872.6f ) ); Pickets( V2( -7.6f, 859.6f ), V2( -7.6f, 864.4f ) ); Pickets( V2( -7.6f, 859.6f ), V2( -26, 859.6f ) ); Pickets( V2( -7.6f, 872.6f ), V2( -26, 872.6f ) ); Pickets( V2( -7.6f, 850.4f ), V2( -7.6f, 858.6f ) ); Pickets( V2( -7.6f, 843.5f ), V2( -7.6f, 848.4f ) );
	Pickets( V2( -7.8f, 888.6f ), V2( -7.8f, 905 ) ); Pickets( V2( -7.8f, 880.2f ), V2( -7.8f, 884.4f ) ); Pickets( V2( -7.8f, 905 ), V2( -36, 905 ) );
	// Vacant lot, 30 x 26 m, open double gate onto the lane
	Fence( true, V2( -54.6f, 871 ), V2( -42, 871 ), V2( -42, 845 ), V2( -72, 845 ), V2( -72, 871 ), V2( -59.4f, 871 ) ); Gate( V2( -59.4f, 871 ), 262, 2.3f ); Gate( V2( -54.6f, 871 ), 278, 2.3f ); Done();
}
if ( Part( "Churchyard", default, 0 ) )
{
	// four shapes of our own and four of the lake graveyard's, faces to the path in the east, all a little out of true
	for ( int i = 0; i < 17; i++ )
	{
		float x = -13 - (i % 6) * 3.4f + Rr( -.2f, .2f ), y = 896 + (i / 6) * 3 + Rr( -.15f, .15f ); Ka( "headstone_round headstone_square headstone_cross gravestone_shoulder headstone_round:sand gravestone_round headstone_square:dark gravestone_cross headstone_round:dark headstone_cross:sand", x, y, YARD - .02f, 90 + Rr( -5, 5 ), 12 ); if ( i % 4 == 0 ) Pl( "summer_flowers_01", x + .6f, y, YARD, Rr( 0, 360 ), .5f, false );
	}
	Kp( "signboard_church", -8.6f, 882.9f, YARD, 90, "dark" ); Sign( "HARLAN CHAPEL\nSUNDAY 10 AM\nALL WELCOME", new( -8.56f, 882.9f, YARD + 1.45f ), 0, .085f, new Color( .12f, .14f, .16f ) ); Done();
}
if ( Part( "Street", default, 0 ) )
{
	foreach ( var (x, y) in new[] { (7.3f, 844.6f), (-7.3f, 858.9f), (7.3f, 865.4f), (-7.3f, 879.2f), (7.3f, 889.2f), (-7.3f, 906f) } ) Kp( "lamp_street_arm", x, y, YARD, x > 0 ? 270 : 90, "green" ); Kp( "postbox_round", 7.7f, 859.2f, YARD, 270 ); Kp( "notice_board", 7.75f, 862.0f, YARD, 270 ); Kp( "bench_park_cast", 7.7f, 868.0f, YARD, 270, "old" );
	foreach ( var (id, x, y, v) in new[] { ("mailbox_arched", -7.35f, 867.6f, "white"), ("mailbox_gable", -7.35f, 851.2f, (string)null) } ) Kp( id, x, y, YARD, 90, v ); Kp( "hydrant_slim", 7.45f, 843.4f, YARD, 270 ); Pl( "wheely_bin_vista", 21, 847.3f, YARD, 90, 1, false ); Pl( "wheely_bin_vista", 18.4f, 869, YARD, 0, 1, false );
	foreach ( var (x, y) in new[] { (-9.6f, 854.6f), (-9.3f, 862.4f), (-9.3f, 869.8f), (-20, 856.8f), (-11.2f, 889.4f), (-11.6f, 880.8f), (-22f, 893.4f), (-28f, 893.2f), (8.7f, 889.2f), (8.7f, 893.6f), (8.7f, 901.3f), (8.7f, 904), (8.2f, 867.8f), (8.2f, 870.4f), (8.2f, 877.4f), (8.2f, 879.6f) } ) Pl( "beech_bush_regular_small", x, y, YARD - .05f, Rr( 0, 360 ), Rr( .45f, .7f ), false );
	foreach ( var (x, y) in new[] { (-9.4f, 847), (-9.4f, 852f), (-9.6f, 863.6f), (-9.6f, 867.6f), (-9.4f, 884f), (8.2f, 868.9f), (8.2f, 878.4f) } ) Pl( "summer_flowers_02", x, y, YARD, Rr( 0, 360 ), .8f, false ); for ( float y = 846; y < 873; y += 3.2f ) Pl( "beech_hedge_40x128", -27.5f, y, YARD, 0 );
	foreach ( var (x, y, s) in new[] { (-23.6f, 849f, .7f), (-33.5f, 900f, .9f), (-39f, 886f, 1f), (37f, 871f, 1f), (42f, 895f, 1.1f), (37f, 851f, .85f), (-34f, 862f, .85f) } ) Pl( "oak_tree_3", x, y, YARD - .08f, Rr( 0, 360 ), s ); foreach ( var (x, y) in new[] { (33f, 860f), (37.5f, 860.5f), (34f, 855f) } ) Ka( "picnic_long picnic_long:green picnic_long:grey picnic_round", x, y, YARD, Rr( 0, 180 ), 20 ); Kp( "bin_basket", 35.6f, 857.6f, YARD, 40 ); Kp( "grill_gas", 31.2f, 856.4f, YARD, 60, "red" );
	void Park( string id, float x, float y, float yaw, Color c, Vector3 size ) { Pl( id, x, y, YARD + (id == "vista_pickup" ? -.014f : .025f), yaw, 1, false, c ); var g = new GameObject( true, "Vehicle collision" ) { Parent = part }; g.Tags.Add( "world" ); g.WorldPosition = new Vector3( x, y, YARD + size.z / 2 + .2f ) * U; g.WorldRotation = Rotation.FromYaw( yaw ); var k = g.Components.Create<BoxCollider>(); k.Static = true; k.Scale = size * U; } Park( "vista_pickup", 26.4f, 874.5f, 180, new Color( .55f, .2f, .16f ), new( 5.4f, 2, 1.3f ) ); Park( "vista_car", 26.2f, 867.5f, 182, new Color( .6f, .66f, .7f ), new( 4.8f, 1.8f, 1.1f ) );
	// Pole line up the west side with service drops
	void Wire( Vector3 a, Vector3 b, float sag ) { Use( "cable" ); int n = 8; Vector3 P( int i ) { float q = (float)i / n; return Vector3.Lerp( a, b, q ) - Vector3.Up * (4 * sag * q * (1 - q)); } for ( int i = 0; i < n; i++ ) Extrude( RUBBER, new Vector2[] { new( -.011f, -.008f ), new( .011f, -.008f ), new( 0, .012f ) }, P( i ), P( i + 1 ), Vector3.Up ); }
	var ps = new[] { V2( -8.6f, 812 ), V2( -8.4f, 842.6f ), V2( -8.4f, 874.2f ), V2( -8.4f, 906.6f ) }.Select( p => Gp( p.x, p.y ) ).ToArray(); foreach ( var p in ps ) { Pl( "telegraph_pole", p.x, p.y, p.z - .3f, 90 ); Use( "post" ); T( WOOD, p + new Vector3( -.9f, .16f, 7.2f ), p + new Vector3( .9f, .16f, 7.2f ), .1f, .12f ); Use( "cans" ); foreach ( float k in new[] { -.8f, 0, .8f } ) Lathe( GALV, p + new Vector3( k, .16f, 7.26f ), new[] { (.025f, 0f), (.05f, .04f), (.045f, .08f), (.055f, .1f), (0f, .15f) }, 8, .5f ); }
	for ( int i = 0; i + 1 < ps.Length; i++ ) foreach ( float k in new[] { -.8f, 0, .8f } ) Wire( ps[i] + new Vector3( k, .16f, 7.38f ), ps[i + 1] + new Vector3( k, .16f, 7.38f ), .45f ); foreach ( var (i, to) in new[] { (1, new Vector3( 8.3f, 848.5f, YARD + 7.2f )), (1, new Vector3( -13.4f, 846, YARD + 3.2f )), (2, new Vector3( 8.6f, 879, YARD + 3.5f )), (2, new Vector3( -14, 870.5f, YARD + 3.3f )), (3, new Vector3( 10, 903, YARD + 4.6f )) } ) Wire( ps[i] + new Vector3( 0, .16f, 7.3f ), to, .3f );
	// Trail head board where Old Ridge Trail leaves Corrow Pass
	var tb = Gp( 249f, 855.5f ); float ta = 117 * MathF.PI / 180; var tn = new Vector3( MathF.Cos( ta ), MathF.Sin( ta ), 0 ); var ts = new Vector3( -tn.y, tn.x, 0 ); Kp( "signboard_trail", tb.x, tb.y, tb.z, 117 + 90, "green" ); Sign( "OLD RIDGE TRAIL\nFOUNDRY  -  4 x 4 ONLY", tb + tn * .056f + Vector3.Up * 1.43f, 117, .072f, new Color( .95f, .9f, .75f ) );
	Done();
}
// ======== Edges: the village runs out into the land instead of stopping at a lawn (world metres)
await Models( "grass_clump_a tallgrass_c grass_weeds_01 weed_tree_small" );
if ( Part( "Edges", default, 0 ) )
{
	bool Clear( float x, float y ) => !(MathF.Abs( x ) < 7.4f && y < 912) && !(x > 4 && x < 37 && y > 882.6f && y < 888.4f) && !(x > 18 && x < 30 && y > 860 && y < 889) && !(x > 4 && x < 22 && y > 860.4f && y < 865.6f) && !(x < -4 && x > -60 && y > 874 && y < 879) && y > 806;
	void Tufts( float gap, float spread, params Vector2[] l ) { for ( int s = 0; s + 1 < l.Length; s++ ) { float len = (l[s + 1] - l[s]).Length; for ( float q = 0; q < len; q += gap * Rr( .5f, 1.5f ) ) { var p = Vector2.Lerp( l[s], l[s + 1], q / len ) + new Vector2( Rr( -spread, spread ), Rr( -spread, spread ) ); if ( Clear( p.x, p.y ) ) Pl( new[] { "grass_clump_a", "tallgrass_c", "grass_weeds_01", "tallgrass_c" }[rng.Next( 4 )], p.x, p.y, Ground( p.x, p.y ) - .02f, Rr( 0, 360 ), Rr( .45f, .8f ), false ); } } }
	// old hedgerow: broken line of bushes, saplings and a standard oak now and then, over the grass bank it grew from
	void Hedge( params Vector2[] l ) { for ( int s = 0; s + 1 < l.Length; s++ ) { float len = (l[s + 1] - l[s]).Length; for ( float q = 0; q < len; q += Rr( 1.2f, 2.6f ) ) { if ( R01() < .08f ) { q += Rr( 3, 6 ); continue; } var p = Vector2.Lerp( l[s], l[s + 1], q / len ) + new Vector2( Rr( -.7f, .7f ), Rr( -.7f, .7f ) ); if ( !Clear( p.x, p.y ) ) continue; float g = Ground( p.x, p.y ); int k = rng.Next( 14 ); if ( k == 0 ) Pl( "oak_tree_3", p.x, p.y, g - .08f, Rr( 0, 360 ), Rr( .55f, .9f ) ); else if ( k < 4 ) Pl( "weed_tree_small", p.x, p.y, g - .05f, Rr( 0, 360 ), Rr( .6f, 1.1f ), false ); else Pl( "beech_bush_regular_small", p.x, p.y, g - .1f, Rr( 0, 360 ), Rr( .8f, 1.35f ), false ); } Tufts( 2.4f, 1.6f, l[s], l[s + 1] ); } }
	Hedge( V2( 33, 838 ), V2( 47, 846 ), V2( 53, 866 ), V2( 50, 889 ), V2( 41, 905 ), V2( 27, 916 ), V2( 10, 920 ) ); Hedge( V2( -10, 917 ), V2( -25, 912 ), V2( -38, 908 ), V2( -44, 893 ), V2( -46, 881 ) ); Hedge( V2( -75, 873 ), V2( -75.5f, 858 ), V2( -74, 843 ), V2( -57, 841.5f ), V2( -40, 842.5f ), V2( -28.5f, 841 ), V2( -12, 838.5f ) );
	// field fence running away from the hedge to the trees, and a track worn from the lot gate
	Fence( false, V2( 53, 866 ), V2( 68, 863 ), V2( 84, 866 ) ); Fence( false, V2( -46, 881 ), V2( -61, 889 ), V2( -78, 893 ) ); Way( 1.5f, .042f, true, true, true, V2( -57, 876.5f ), V2( -66, 878 ), V2( -78, 883 ), V2( -92, 891 ) );
	// long grass against fences, walls and gravel, where no mower goes
	Tufts( 1.9f, .28f, V2( -42.3f, 845 ), V2( -72, 844.7f ), V2( -72.3f, 871 ), V2( -59.6f, 871.3f ) ); Tufts( 1.9f, .3f, V2( -42, 871.2f ), V2( -41.7f, 845 ) ); Tufts( 1.5f, .25f, V2( -36.3f, 905.3f ), V2( -8, 905.3f ) ); Tufts( 2.2f, .5f, V2( 8, 881.6f ), V2( 17, 881.8f ) ); Tufts( 2.2f, .45f, V2( 30.2f, 862 ), V2( 30.2f, 881 ), V2( 37, 882.2f ) ); Tufts( 2.4f, .4f, V2( 20, 846.2f ), V2( 20.6f, 857.6f ), V2( 8, 858.5f ) ); Tufts( 2, .4f, V2( -10, 879.8f ), V2( -56, 879.8f ) ); Tufts( 2.4f, .4f, V2( -28, 846 ), V2( -28.2f, 873 ), V2( -41, 873.6f ) ); Tufts( 2, .35f, V2( 33, 905 ), V2( 10.5f, 905.3f ) ); Tufts( 2.4f, .7f, V2( 7.8f, 812 ), V2( 7.9f, 842 ) ); Tufts( 2.4f, .7f, V2( -7.9f, 812 ), V2( -7.9f, 842 ) );
	Done();
}
// ---- FitAll (the same text in every area script): sets hanging lights on the ceiling above them, wall pieces on the wall behind them, and turns open door leaves clear of
// what they stand in. It measures with rays, so it works for every place in the script. Lamps (the light itself) stay where they are. Returns what it did.
string FitAll( string faRoot )
{
	int faLights = 0, faWall = 0, faDoors = 0; var faTop = scene.Children.FirstOrDefault( g => g.Name == faRoot ); if ( faTop is null ) return "no root " + faRoot;
	SceneTraceResult FaRay( Vector3 a, Vector3 b, GameObject not ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( not ).UseRenderMeshes( true ).Run();
	Model FaKit( string id ) { var path = $"models/ironvale_kit/{id}.vmdl"; if ( Editor.AssetSystem.FindByPath( path ) is null ) return null; var m = Model.Load( path ); return m is null || m.IsError ? null : m; }
	var faHung = new Dictionary<string, string> { ["light_tube"] = "light_tube_hung", ["light_schoolhouse"] = "light_globe", ["light_flush"] = "light_dome", ["light_flush_drum"] = "light_drum" };
	string[] faNot = { "light_wall", "light_post", "light_table", "light_floor", "light_pier", "light_path", "light_festoon", "light_downlight" }, faOnWall = { "light_wall", "lantern_box", "lantern_barn", "lantern_cylinder", "extinguisher_wall", "mailbox_wall", "hose_reel", "clock_facade" }, faBackX = { "hand_dryer", "consumerunit", "electricalmeter", "electricalindustrialpanel" };
	foreach ( var r in faTop.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
	{
		var g = r.GameObject; if ( r.Model is null || g.WorldRotation.Up.z < .995f ) continue; var path = r.Model.ResourcePath ?? ""; var id = System.IO.Path.GetFileNameWithoutExtension( path ); bool kit = path.Contains( "ironvale_kit" ); var p = g.WorldPosition;
		if ( kit && id.StartsWith( "light_" ) && !faNot.Any( id.StartsWith ) )
		{
			var h = FaRay( p - Vector3.Up * 2, p + Vector3.Up * 240, g ); if ( !h.Hit ) foreach ( var (a, b) in new[] { (40, 0), (-40, 0), (0, 40), (0, -40), (70, 70), (-70, -70) } ) { h = FaRay( p + new Vector3( a, b, -2 ), p + new Vector3( a, b, 240 ), g ); if ( h.Hit ) break; }
			if ( !h.Hit || (h.GameObject?.Name ?? "").StartsWith( "light_" ) ) continue; float gap = h.Distance - 2; if ( gap < .6f || gap > 170 ) continue;
			float want = -r.Model.Bounds.Mins.z * g.WorldScale.z + gap; var stem = id.Length > 2 && id[^2] == '_' && "smlx".Contains( id[^1] ) ? id[..^2] : gap > 16 && faHung.TryGetValue( id, out var other ) ? other : null;
			if ( stem is not null && gap > 4 )
			{	// the family has several lengths: take the one that ends nearest to where the light hangs now
				var best = new[] { "_s", "_m", "_l", "_x" }.Select( q => FaKit( stem + q ) ).Where( m => m is not null ).OrderBy( m => MathF.Abs( -m.Bounds.Mins.z * g.WorldScale.z - want ) ).FirstOrDefault();
				if ( best is not null && best != r.Model ) { var skin = r.MaterialGroup; r.Model = best; r.MaterialGroup = skin is not null && Enumerable.Range( 0, best.MaterialGroupCount ).Any( i => best.GetMaterialGroupName( i ) == skin ) ? skin : best.GetMaterialGroupName( 0 ); }
			}
			g.WorldPosition = p.WithZ( p.z + gap - .15f ); faLights++; continue;
		}
		bool onWall = kit && faOnWall.Any( id.StartsWith ), backX = !kit && faBackX.Any( id.StartsWith ); if ( !onWall && !backX ) continue;
		var back = onWall ? g.WorldRotation.Left : g.WorldRotation.Backward; var mid = p + Vector3.Up * r.Model.Bounds.Center.z * g.WorldScale.z - back * 1.5f; var w = FaRay( mid, mid + back * 16, g ); if ( !w.Hit || MathF.Abs( w.Normal.z ) > .5f ) continue; float off = w.Distance - 1.5f; if ( off < .8f ) continue;
		g.WorldPosition = p + back * (off - .4f); faWall++;
	}
	foreach ( var d in faTop.Components.GetAll<Sandbox.Mapping.Door>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
	{
		var g = d.GameObject; if ( g.Name.Contains( "plywood" ) || g.Name.Contains( "board" ) || g.Name.Contains( "Dock" ) || g.Name.Contains( "ell " ) || MathF.Abs( d.TargetAngle ) < 40 ) continue; var r = g.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).FirstOrDefault(); if ( r?.Model is null ) continue;
		var lb = r.Model.Bounds.Transform( g.WorldTransform.ToLocal( r.WorldTransform ) ); bool alongX = lb.Size.x > lb.Size.y; float lo = alongX ? lb.Mins.x : lb.Mins.y, hi = alongX ? lb.Maxs.x : lb.Maxs.y, free = MathF.Abs( lo ) > MathF.Abs( hi ) ? lo : hi, len = MathF.Abs( free ), side = alongX ? lb.Center.y : lb.Center.x; if ( len < 24 || len > 60 || lb.Size.z < 60 ) continue; var start = g.WorldRotation;
		bool Blocked( float turn ) { var q = start * Rotation.FromYaw( turn ); Vector3 L( float t, float z ) => g.WorldPosition + q * ((alongX ? new Vector3( t, side, z ) : new Vector3( side, t, z )) * g.WorldScale); foreach ( float z in new[] { 5f, 20, 38, 60, 76 } ) if ( scene.Trace.Ray( L( MathF.Sign( free ) * 14, lb.Mins.z + z ), L( MathF.Sign( free ) * (len - 1f), lb.Mins.z + z ) ).IgnoreGameObjectHierarchy( g ).Run().Hit ) return true; return false; }
		if ( !Blocked( 0 ) ) continue; for ( float turn = 3; turn <= 36; turn += 3 ) { float t = turn * MathF.Sign( d.TargetAngle ); if ( Blocked( t ) ) continue; g.WorldRotation = start * Rotation.FromYaw( t ); d.TargetAngle -= t; faDoors++; break; }
	}
	// two of the same plant grown into each other: the second one goes
	var faPlants = new Dictionary<(string, int, int), List<Vector3>>(); int faTwins = 0;
	foreach ( var r in faTop.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
	{
		var id = System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? "" ); if ( !(id.StartsWith( "grass_" ) || id.StartsWith( "tall" ) || id.StartsWith( "beech_bush" ) || id.StartsWith( "summer_flowers" ) || id.StartsWith( "dock_weed" )) ) continue; var p = r.WorldPosition; int x = (int)MathF.Floor( p.x / 24 ), y = (int)MathF.Floor( p.y / 24 ); bool twin = false;
		for ( int a = -1; a < 2; a++ ) for ( int b = -1; b < 2; b++ ) if ( faPlants.TryGetValue( (id, x + a, y + b), out var l ) && l.Any( q => (q - p).Length < 20 ) ) twin = true;
		if ( twin ) { r.GameObject.DestroyImmediate(); faTwins++; continue; } if ( !faPlants.TryGetValue( (id, x, y), out var own ) ) faPlants[(id, x, y)] = own = new(); own.Add( p );
	}
	return $"{faLights} lights to the ceiling, {faWall} pieces to the wall, {faDoors} door leaves turned, {faTwins} twin plants removed";
}
string fitted = FitAll( "Harlan Village" );

// ---- SecretCuts (the same text in every area script that uses it; source tools/secret_cuts.txt): openings for the hidden places, listed in tools/secret_cuts.json.
// "cut": that box (metres) is taken out of the script's own still meshes; secrets_more.cs closes every edge. "clear": the script's models of that name in the box go.
// Safe to repeat: what is already open stays open. Change the list, never the copies of this block.
string SecretCuts( string scRoot )
{
	var scTop = scene.Children.FirstOrDefault( g => g.Name == scRoot ); var scFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/secret_cuts.json" ); if ( scTop is null || !System.IO.File.Exists( scFile ) ) return "no secret cuts";
	int scFaces = 0, scGone = 0, scMeshes = 0;
	bool ScMoves( GameObject g ) { for ( ; g is not null && g is not Scene; g = g.Parent ) if ( g.Components.Get<Sandbox.Mapping.Door>( FindMode.EverythingInSelf ) is not null ) return true; return false; }
	List<List<(Vector3 p, Vector2 t)>> ScConvex( List<(Vector3 p, Vector2 t)> f )
	{
		var done = new List<List<(Vector3, Vector2)>>(); var n = Vector3.Zero; for ( int i = 1; i + 1 < f.Count; i++ ) n += Vector3.Cross( f[i].p - f[0].p, f[i + 1].p - f[0].p ); n = n.Normal; var r = f.ToList();
		float Turn( List<(Vector3 p, Vector2 t)> q, int i ) => Vector3.Dot( Vector3.Cross( q[i].p - q[(i + q.Count - 1) % q.Count].p, q[(i + 1) % q.Count].p - q[i].p ), n );
		if ( Enumerable.Range( 0, r.Count ).All( i => Turn( r, i ) > -1e-5f ) ) { done.Add( r ); return done; }
		for ( int guard = 0; r.Count > 3 && guard < 400; guard++ )
		{
			int ear = -1; for ( int i = 0; i < r.Count && ear < 0; i++ ) { if ( Turn( r, i ) <= 1e-7f ) continue; var (a, b, c) = (r[(i + r.Count - 1) % r.Count].p, r[i].p, r[(i + 1) % r.Count].p); if ( !r.Any( q => (q.p - a).Length > 1e-4f && (q.p - b).Length > 1e-4f && (q.p - c).Length > 1e-4f && Vector3.Dot( Vector3.Cross( b - a, q.p - a ), n ) > 0 && Vector3.Dot( Vector3.Cross( c - b, q.p - b ), n ) > 0 && Vector3.Dot( Vector3.Cross( a - c, q.p - c ), n ) > 0 ) ) ear = i; }
			if ( ear < 0 ) break; done.Add( new() { r[(ear + r.Count - 1) % r.Count], r[ear], r[(ear + 1) % r.Count] } ); r.RemoveAt( ear );
		}
		if ( r.Count >= 3 ) done.Add( r ); return done;
	}
	foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( scFile ) ).RootElement.EnumerateArray() )
	{
		if ( e.GetProperty( "root" ).GetString() != scRoot ) continue; var b = e.GetProperty( "box" ).EnumerateArray().Select( x => x.GetSingle() ).ToArray(); var lo = new Vector3( b[0], b[1], b[2] ); var hi = new Vector3( b[3], b[4], b[5] );
		if ( e.TryGetProperty( "clear", out var what ) )
		{
			foreach ( var r in scTop.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).ToArray() ) { var p = r.WorldPosition / U; if ( p.x > lo.x && p.y > lo.y && p.z > lo.z && p.x < hi.x && p.y < hi.y && p.z < hi.z && (r.Model?.ResourcePath ?? "").Contains( what.GetString() ) && !ScMoves( r.GameObject ) ) { r.GameObject.DestroyImmediate(); scGone++; } }
			continue;
		}
		var planes = new (Vector3 n, float d)[] { (new( 1, 0, 0 ), hi.x), (new( -1, 0, 0 ), -lo.x), (new( 0, 1, 0 ), hi.y), (new( 0, -1, 0 ), -lo.y), (new( 0, 0, 1 ), hi.z), (new( 0, 0, -1 ), -lo.z) }; var box = new BBox( lo * U, hi * U );
		foreach ( var mc in scTop.Components.GetAll<MeshComponent>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
		{
			if ( mc.Mesh is null || mc.Model is null || !mc.Model.Bounds.Transform( mc.WorldTransform ).Overlaps( box ) || ScMoves( mc.GameObject ) ) continue; cancellationToken.ThrowIfCancellationRequested();
			var m = mc.Mesh; var to = mc.WorldTransform; var old = new List<HalfEdgeMesh.FaceHandle>(); var fresh = new List<(Material m, List<(Vector3 p, Vector2 t)> f)>();
			foreach ( var f in m.FaceHandles )
			{
				var pos = m.GetFaceVertexPositions( f, to ).Select( v => v / U ).ToArray(); if ( pos.Length < 3 || planes.Any( q => pos.All( v => Vector3.Dot( v, q.n ) >= q.d - .0015f ) ) ) continue;
				var uv = m.GetFaceTextureCoords( f ).ToArray(); if ( uv.Length != pos.Length ) uv = new Vector2[pos.Length]; var keep = new List<List<(Vector3 p, Vector2 t)>>(); bool hit = false;
				foreach ( var part in ScConvex( pos.Select( ( v, i ) => (v, uv[i]) ).ToList() ) )
				{
					var rest = part; var mine = new List<List<(Vector3 p, Vector2 t)>>();
					foreach ( var (n, d) in planes )
					{
						var o = new List<(Vector3 p, Vector2 t)>(); var i2 = new List<(Vector3 p, Vector2 t)>(); float S( Vector3 v ) => Vector3.Dot( v, n ) - d;
						if ( rest.All( q => S( q.p ) <= .0015f ) ) continue; if ( rest.All( q => S( q.p ) >= -.0015f ) ) { mine.Add( rest ); rest = null; break; }
						for ( int i = 0; i < rest.Count; i++ ) { var q = rest[i]; var w = rest[(i + 1) % rest.Count]; float sq = S( q.p ), sw = S( w.p ); if ( sq >= 0 ) o.Add( q ); if ( sq <= 0 ) i2.Add( q ); if ( sq * sw < 0 ) { float k = sq / (sq - sw); var c = (q.p + (w.p - q.p) * k, q.t + (w.t - q.t) * k); o.Add( c ); i2.Add( c ); } }
						if ( o.Count >= 3 ) mine.Add( o ); if ( i2.Count < 3 ) { rest = null; break; } rest = i2;
					}
					if ( rest is null ) keep.Add( part ); else { hit = true; keep.AddRange( mine ); }
				}
				if ( !hit ) continue; old.Add( f ); foreach ( var k in keep ) { var ar = Vector3.Zero; for ( int i = 1; i + 1 < k.Count; i++ ) ar += Vector3.Cross( k[i].p - k[0].p, k[i + 1].p - k[0].p ); if ( ar.Length > 2e-5f ) fresh.Add( (m.GetFaceMaterial( f ), k) ); }
			}
			if ( old.Count == 0 ) continue; m.RemoveFaces( old ); scFaces += old.Count; scMeshes++;
			foreach ( var (mat, k) in fresh ) { var h = m.AddFace( m.AddVertices( k.Select( q => to.PointToLocal( q.p * U ) ).ToArray() ) ); if ( !h.IsValid ) continue; m.SetFaceMaterial( h, mat ); m.SetFaceTextureCoords( h, k.Select( q => q.t ).ToArray() ); }
			mc.Mesh = m; mc.RebuildMesh();
		}
	}
	return $"{scFaces} faces opened in {scMeshes} meshes, {scGone} models cleared";
}
string opened = SecretCuts( "Harlan Village" );
return new { opened, fitted, faceTotal, lampCount, doorCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
