// Harlan Flats: farmstead, roadside store, fields, private plot. Run: python sb.py cs lib.cs rural.cs
// Buildings are written in local metres (front faces -y, yard level z 0) and moved into place by At( origin, turn ).
const float YARD = 97f;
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

// A one-line .build/rural_only.txt rebuilds just the named parts while iterating; the full script clears and rebuilds everything.
var onlyFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/rural_only.txt" );
var only = System.IO.File.Exists( onlyFile ) ? System.IO.File.ReadAllText( onlyFile ).Trim().Split( ' ', StringSplitOptions.RemoveEmptyEntries ) : Array.Empty<string>();
var root = only.Length > 0 ? scene.GetAllObjects( true ).First( g => g.Name == "Harlan Flats" && g.Parent == scene ) : Root( "Harlan Flats" );
var ops = new List<(Vector3 lo, Vector3 hi)>();
var rng = new Random( 731 ); float R01() => (float)rng.NextDouble(); float Rr( float a, float b ) => a + (b - a) * R01();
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


// ======== Farmhouse. Local front -y is the porch side; turned so the porch faces east to the drive and wraps to the north.
if ( Part( "Farmhouse", new Vector3( 65, 740.5f, YARD ), 90 ) )
{
	const float FF = .6f, C1 = 3.3f, F2 = 3.6f, C2 = 6.2f, ZE = 6.45f, PI = .8f, LX = 11.4f, LY = 8.4f, W = .2f, CX = 5.7f, HW = 1.9f, RZ = ZE + LY / 2 * PI, WE = 3.55f, WP = .7f, WX0 = 3f, WX1 = 8.4f, WY = 13.4f;
	var F0 = new Vector3( 0, 0, 0 ); var R0 = new Vector3( LX, 0, 0 ); var K0 = new Vector3( LX, LY, 0 ); var L0 = new Vector3( 0, LY, 0 );   // starts of front, right, back and left walls
	var WR = new Vector3( WX1, LY, 0 ); var WB = new Vector3( WX1, WY, 0 ); var WL = new Vector3( WX0, WY, 0 );                              // wing right, back, left
	ops.Add( (new( WX0, LY - .001f, 0 ), new( WX1, LY + .001f, 3.5f )) );                                                                   // wing covers this part of the rear wall
	// Openings first
	Door( F0, Xp, 5.1f, 1.15f, FF, 2.3f, W, "trim", PAINTW, true, "wooden_door_01a", false, 100, new Color( .32f, .44f, .4f ) );
	Win( F0, Xp, 1.25f, 1.35f, .9f, 1.45f ); Win( F0, Xp, 2.55f, 1.35f, .9f, 1.45f ); Win( F0, Xp, 7.95f, 1.35f, .9f, 1.45f ); Win( F0, Xp, 9.35f, 1.35f, .9f, 1.45f );
	Win( F0, Xp, 1.9f, 4.4f, .9f, 1.45f ); Win( F0, Xp, 8.6f, 4.4f, .9f, 1.45f ); Win( F0, Xp, 5.25f, 4.4f, .9f, 1.45f );
	Win( R0, Yp, 1.4f, 1.35f, .9f, 1.45f ); Win( R0, Yp, 3f, 1.35f, .9f, 1.45f ); Win( R0, Yp, 6.65f, 1.35f, .9f, 1.45f ); Win( R0, Yp, 1.9f, 4.4f, .9f, 1.45f ); Win( R0, Yp, 5.9f, 4.4f, .9f, 1.45f ); Win( R0, Yp, 3.85f, 7.35f, .7f, .95f, .2f, "trim", PAINTW, false );
	Win( K0, Xm, 1f, 1.35f, .9f, 1.45f ); Win( K0, Xm, 9.5f, 2f, .7f, .8f ); Win( K0, Xm, 1f, 4.4f, .9f, 1.45f ); Win( K0, Xm, 9.2f, 4.4f, .9f, 1.45f );
	Win( L0, Ym, 6.7f, 1.35f, .9f, 1.45f ); Win( L0, Ym, 2.75f, 1.35f, .9f, 1.45f ); Win( L0, Ym, 6.3f, 4.4f, .9f, 1.45f ); Win( L0, Ym, 1.4f, 4.4f, .9f, 1.45f );
	Win( WR, Yp, 1.6f, 1.75f, 1.3f, 1.05f, .2f, "trim", PAINTW, true, 4 ); Win( WB, Xm, 1.2f, 1.75f, .9f, 1.05f ); Win( WB, Xm, 3.2f, 1.75f, .9f, 1.05f );
	Door( WL, Ym, 3.1f, 1f, FF, 2.25f, W, "trim", PAINTW, true, "wooden_door_01a", true, 105, new Color( .32f, .44f, .4f ) );
	Door( new( 4.8f, LY - W, 0 ), Xp, 0, 1.1f, FF, 2.3f, W, "trim", PAINTW, false ); { ops[^1] = (new( 4.8f, LY - W - .02f, FF ), new( 5.9f, LY + .05f, FF + 2.3f )); }
	void Inner( float x, float y0, float w, float z, float h, string leaf, bool end, float swing ) => Door( new( x + .12f, y0, 0 ), Yp, 0, w, z, h, .12f, "trim", PAINTW, false, leaf, end, swing, null, 0 );
	Inner( 4.4f, .75f, 1.35f, FF, 2.3f, null, false, 0 ); Inner( 6.9f, .75f, 1.1f, FF, 2.3f, null, false, 0 );
	Door( new( 4.4f, 7.7f, 0 ), Ym, 0, 1.02f, FF, 2.25f, .12f, "trim", PAINTW, false ); Hinge( Pl( "wooden_door_01b", 4.57f, 6.71f, FF + .01f, 8, .8f ), 172 );
	Inner( 6.9f, 6.75f, 1.02f, FF, 2.25f, null, false, 0 );
	Inner( 4.4f, 1.1f, 1.02f, F2, 2.2f, null, false, 0 ); Inner( 6.9f, 1.1f, 1.02f, F2, 2.2f, null, false, 0 ); Inner( 4.4f, 6.8f, 1.02f, F2, 2.2f, null, false, 0 ); Inner( 6.9f, 6.8f, 1.02f, F2, 2.2f, null, false, 0 );
	// Weatherboarding, corner boards, water table, foundation
	Func<float, (float, float)> Full( float l ) => _ => (0, l); Func<float, (float, float)> Gable( float l, float e, float p ) => z => z <= e ? (0, l) : ((z - e) / p, l - (z - e) / p);
	Use( "siding" ); Clap( PAINTW, F0, Xp, .72f, 6.4f, Full( LX ) ); Clap( PAINTW, F0, Xp, 6.4f, ZE + HW * PI - .05f, z => (CX - HW + MathF.Max( 0, z - ZE ) / PI, CX + HW - MathF.Max( 0, z - ZE ) / PI) );
	Clap( PAINTW, R0, Yp, .72f, RZ - .1f, Gable( LY, ZE, PI ) ); Clap( PAINTW, K0, Xm, .72f, 6.4f, Full( LX ) ); Clap( PAINTW, L0, Ym, .72f, RZ - .1f, Gable( LY, ZE, PI ) );
	Clap( PAINTW, WR, Yp, .72f, WE - .02f, Full( WY - LY ) ); Clap( PAINTW, WL, Ym, .72f, WE - .02f, Full( WY - LY ) ); Clap( PAINTW, WB, Xm, .72f, WE + 2.7f * WP - .08f, Gable( WX1 - WX0, WE, WP ) );
	Use( "trim" ); foreach ( var (x, y, sx, sy, z) in new[] { (0f, 0f, -1f, -1f, 6.35f), (LX, 0, 1, -1, 6.35f), (LX, LY, 1, 1, 6.35f), (0, LY, -1, 1, 6.35f), (WX0, WY, -1, 1, 3.45f), (WX1, WY, 1, 1, 3.45f) } )
	{ B( PAINTW, MathF.Min( x + sx * .035f, x - sx * .12f ), MathF.Min( y, y + sy * .035f ), .6f, MathF.Max( x + sx * .035f, x - sx * .12f ), MathF.Max( y, y + sy * .035f ), z ); B( PAINTW, MathF.Min( x, x + sx * .036f ), MathF.Min( y, y - sy * .12f ), .6f, MathF.Max( x, x + sx * .036f ), MathF.Max( y, y - sy * .12f ), z ); }
	foreach ( var (a, t, l) in new[] { (F0, Xp, LX), (R0, Yp, LY), (K0, Xm, LX), (L0, Ym, LY), (WR, Yp, WY - LY), (WB, Xm, WX1 - WX0), (WL, Ym, WY - LY) } )
		foreach ( var (p, q) in Cut( -.04f, l + .04f, Holes( a, t ).Where( h => h.z0 < .7f ).Select( h => (h.s0 - .1f, h.s1 + .1f) ) ) ) Bx( a, t, PAINTW, p, q, .56f, .73f, 0, .05f );
	Use( "brick" ); foreach ( var (a, t, l) in new[] { (F0, Xp, LX), (R0, Yp, LY), (K0, Xm, LX), (L0, Ym, LY), (WR, Yp, WY - LY), (WB, Xm, WX1 - WX0), (WL, Ym, WY - LY) } ) { var n = new Vector3( t.y, -t.x, 0 ); Quad( BRICK, (a + n * .02f).WithZ( -.3f ), (a + t * l + n * .02f).WithZ( -.3f ), (a + t * l + n * .02f).WithZ( .58f ), (a + n * .02f).WithZ( .58f ) ); }
	// Roofs
	float yr = LY / 2, o = .5f, g = .4f; Vector3 Zf( float x, float y ) => new( x, y, ZE + y * PI ); Vector3 Zb( float x, float y ) => new( x, y, ZE + (LY - y) * PI );
	Use( "roof" ); Roof( SHINGLE, new[] { Zf( -g, -o ), Zf( CX - HW - o, -o ), Zf( CX, HW ), Zf( CX, yr ), Zf( -g, yr ) }, Xp ); Roof( SHINGLE, new[] { Zf( CX + HW + o, -o ), Zf( LX + g, -o ), Zf( LX + g, yr ), Zf( CX, yr ), Zf( CX, HW ) }, Xp ); Roof( SHINGLE, new[] { Zb( LX + g, LY + o ), Zb( -g, LY + o ), Zb( -g, yr ), Zb( LX + g, yr ) }, Xp );
	float cz = ZE + HW * PI, ez = ZE - o * PI; Roof( SHINGLE, new[] { new Vector3( CX - HW - o, -o, ez ), new( CX, -o, cz ), new( CX, HW, cz ) }.ToArray() is var tri && Vector3.Cross( tri[1] - tri[0], tri[2] - tri[0] ).z > 0 ? tri : tri.Reverse().ToArray(), Yp );
	var tr2 = new[] { new Vector3( CX + HW + o, -o, ez ), new( CX, HW, cz ), new( CX, -o, cz ) }; Roof( SHINGLE, Vector3.Cross( tr2[1] - tr2[0], tr2[2] - tr2[0] ).z > 0 ? tr2 : tr2.Reverse().ToArray(), Yp );
	float wr = WE + (WX1 - WX0) / 2 * WP, wo = .4f; Roof( SHINGLE, new[] { new Vector3( WX0 - wo, WY + .35f, WE - wo * WP ), new( WX0 - wo, LY, WE - wo * WP ), new( CX, LY, wr ), new( CX, WY + .35f, wr ) }, Yp ); Roof( SHINGLE, new[] { new Vector3( WX1 + wo, LY, WE - wo * WP ), new( WX1 + wo, WY + .35f, WE - wo * WP ), new( CX, WY + .35f, wr ), new( CX, LY, wr ) }, Yp );
	T( SHINGLE, new( -g, yr, RZ + .02f ), new( LX + g, yr, RZ + .02f ), .26f, .07f ); T( SHINGLE, new( CX, -o, cz + .02f ), new( CX, HW, cz + .02f ), .22f, .06f ); T( SHINGLE, new( CX, LY, wr + .02f ), new( CX, WY + .35f, wr + .02f ), .22f, .06f );
	Use( "trim" ); foreach ( float x in new[] { -g + .02f, LX + g - .02f } ) { T( PAINTW, new( x, -o, ZE - o * PI - .13f ), new( x, yr, RZ - .13f ), .035f, .2f ); T( PAINTW, new( x, LY + o, ZE - o * PI - .13f ), new( x, yr, RZ - .13f ), .035f, .2f ); }
	T( PAINTW, new( CX - HW - o, -o + .02f, ez - .13f ), new( CX, -o + .02f, cz - .13f ), .035f, .18f ); T( PAINTW, new( CX + HW + o, -o + .02f, ez - .13f ), new( CX, -o + .02f, cz - .13f ), .035f, .18f ); foreach ( int k in new[] { -1, 1 } ) T( PAINTW, new( CX + k * (HW + .3f + wo), WY + .33f, WE - wo * WP - .12f ), new( CX, WY + .33f, wr - .12f ), .035f, .18f );
	Use( "steel" ); foreach ( var (a, b) in new[] { (new Vector3( -g, -o - .06f, ez - .06f ), new Vector3( CX - HW - o, -o - .06f, ez - .06f )), (new( CX + HW + o, -o - .06f, ez - .06f ), new( LX + g, -o - .06f, ez - .06f )), (new( -g, LY + o + .06f, ez - .06f ), new( LX + g, LY + o + .06f, ez - .06f )) } ) T( STEELP, a, b, .12f, .1f );
	foreach ( var (x, y, d) in new[] { (.2f, -.07f, -1f), (LX - .2f, -.07f, -1f), (.2f, LY + .07f, 1f), (LX - .2f, LY + .07f, 1f) } ) { float zb = d < 0 ? 3.9f : .15f; T( STEELP, new( x, y, zb ), new( x, y, 5.75f ), .07f, .09f ); T( STEELP, new( x, y, 5.72f ), new( x, y + d * .48f, ez - .08f ), .07f, .07f ); }
	// Chimney with corbelled cap and two pots
	Use( "brick" ); void Bk( float x0, float y0, float z0, float x1, float y1, float z1 ) => Box( BRICK, new( x0, y0, z0 ), new( x1, y1, z1 ) );
	Bk( -.78f, 2.7f, -.2f, .02f, 4.1f, 4.1f ); Bk( -.72f, 2.95f, 4.1f, -.02f, 3.85f, 10.5f ); for ( int k = 0; k < 5; k++ ) Bk( -.78f + k * .012f, 2.7f + k * .05f, 4.1f + k * .1f, .0f, 4.1f - k * .05f, 4.2f + k * .1f );
	Bk( -.77f, 2.9f, 10.25f, .03f, 3.9f, 10.4f ); Bk( -.82f, 2.85f, 10.4f, .08f, 3.95f, 10.58f ); Use( "round" ); foreach ( float y in new[] { 3.2f, 3.6f } ) Lathe( BRICK, new( -.37f, y, 10.55f ), new[] { (.13f, 0f), (.11f, .35f), (.13f, .38f), (.13f, .42f), (.09f, .42f), (.09f, .1f) }, 10, 1 );
	// Interior lining
	Room( W, W, 4.4f, 6f, FF, C1, "sage", PLAST, FLOORW, true ); Room( 4.52f, W, 6.9f, LY - W, FF, C1, "paper", WALLP, FLOORW, true, false, .95f, PLAST ); Room( 7.02f, W, LX - W, 4.9f, FF, C1, "cream", WALLQ, FLOORW, true, true, .95f, PLAST ); Room( 7.02f, 5.02f, LX - W, LY - W, FF, C1, "blue", PLAST, FLOORW );
	Room( W, 6.12f, 4.4f, LY - W, FF, C1, "white", PLAST, TILEB, true, true, 1.3f, TILEW ); Room( WX0 + W, LY + .02f, WX1 - W, WY - W, FF, 3.2f, "cream", PLAST, TILEB );
	Room( W, W, 4.4f, 4.7f, F2, C2, "blue", PLAST, FLOORK ); Room( W, 4.82f, 4.4f, LY - W, F2, C2, "cream", PLAST, FLOORK ); Room( 7.02f, W, LX - W, 4.7f, F2, C2, "sage", PLAST, FLOORK ); Room( 7.02f, 4.82f, LX - W, LY - W, F2, C2, "paper", WALLP, FLOORK ); Room( 4.52f, W, 6.9f, LY - W, F2, C2, "cream", PLAST, null );
	const float WS = 1.4f; var well = (5.6f, WS, 6.9f, 6.25f); Use( "floor" ); Deck( FLOORK, 4.4f, W, 7.02f, LY - W, F2, true, well ); Use( "white" ); Deck( CEILM, 4.52f, W, 6.9f, LY - W, C1, false, well );
	Skin( PLAST, new( 5.6f, 6.25f, C1 ), Ym, 6.25f - WS, F2 ); Skin( PLAST, new( 6.9f, 6.25f, C1 ), Ym, 6.25f - WS, F2 ); Skin( PLAST, new( 5.6f, WS, C1 ), Xp, 1.3f, F2 ); Skin( PLAST, new( 5.6f, 6.25f, C1 ), Xp, 1.3f, F2 ); Quad( PLAST, new( 6.9f, WS, C1 ), new( 5.6f, WS, C1 ), new( 5.6f, WS, F2 ), new( 6.9f, WS, F2 ) );
	Quad( PLAST, new( 5.6f, WS, C1 ), new( 5.6f, 6.25f, C1 ), new( 5.6f, 6.25f, F2 ), new( 5.6f, WS, F2 ) ); Use( "trim" ); B( PAINTW, 5.55f, WS - .05f, C1 - .02f, 5.61f, 6.25f, F2 + .02f ); B( PAINTW, 5.55f, WS - .06f, C1 - .02f, 6.9f, WS, F2 + .02f );
	// Stair: 16 risers of 187 mm, 270 mm going
	for ( int k = 0; k < 15; k++ )
	{
		float y = 2.2f + .27f * k, z = FF + .1875f * (k + 1); Use( "trim" ); B( PAINTW, 5.62f, y, z - .1875f, 6.89f, y + .02f, z - .03f ); Quad( PAINTW, new( 5.62f, y + .27f, FF ), new( 5.62f, y, FF ), new( 5.62f, y, z - .03f ), new( 5.62f, y + .27f, z - .03f ) );
		Use( "raw" ); B( POLISH, 5.58f, y - .025f, z - .035f, 6.9f, y + .27f, z ); if ( k > 0 ) { Use( "trim" ); foreach ( float dy in new[] { .06f, .195f } ) { float by = y + dy, tz = FF + .1875f + (by - 2.2f) / .27f * .1875f + .86f; T( PAINTW, new( 5.63f, by, z ), new( 5.63f, by, MathF.Min( tz, by > 2.9f ? 9 : 9 ) ), .025f, .025f, false ); } }
	}
	Use( "trim" ); B( PAINTW, 5.62f, 6.25f, F2 - .1875f, 6.89f, 6.27f, F2 - .02f ); Quad( PLAST, new( 6.9f, 6.24f, FF ), new( 5.62f, 6.24f, FF ), new( 5.62f, 6.24f, C1 + .2f ), new( 6.9f, 6.24f, C1 + .2f ) );
	B( PAINTW, 5.57f, 2.24f, FF, 5.69f, 2.36f, FF + 1.25f ); B( PAINTW, 5.55f, 2.22f, FF + 1.25f, 5.71f, 2.38f, FF + 1.3f ); B( PAINTW, 5.55f, 6.2f, F2, 5.67f, 6.32f, F2 + 1.05f ); B( PAINTW, 5.55f, WS - .1f, F2, 5.67f, WS + .02f, F2 + 1.05f );
	Use( "raw" ); T( POLISH, new( 5.63f, 2.3f, FF + .1875f + .93f ), new( 5.63f, 6.25f, FF + .1875f + .93f + 3.95f / .27f * .1875f ), .06f, .05f ); T( POLISH, new( 5.61f, WS - .04f, F2 + .95f ), new( 5.61f, 6.25f, F2 + .95f ), .06f, .05f ); T( POLISH, new( 5.61f, WS - .04f, F2 + .95f ), new( 6.9f, WS - .04f, F2 + .95f ), .06f, .05f );
	Use( "trim" ); for ( float y = WS + .15f; y < 6.2f; y += .13f ) T( PAINTW, new( 5.61f, y, F2 ), new( 5.61f, y, F2 + .93f ), .025f, .025f, false ); for ( float x = 5.75f; x < 6.88f; x += .13f ) T( PAINTW, new( x, WS - .04f, F2 ), new( x, WS - .04f, F2 + .93f ), .025f, .025f, false );
	// Porch across the front and round the north side
	const float D = .55f, PO = 2.3f, PY = 6f; Use( "deck" );
	for ( float x = .0f; x < LX + PO - .05f; x += .152f ) B( PAINTW, x, x > LX ? -PO : -PO, D - .035f, MathF.Min( x + .142f, LX + PO ), x > LX - .1f ? PY : 0, D );
	Use( "trim" ); void Rim( Vector3 a, Vector3 b ) { T( PAINTW, a.WithZ( D - .13f ), b.WithZ( D - .13f ), .05f, .19f ); for ( float q = .06f; q < (b - a).Length; q += .17f ) { var p = a + (b - a).Normal * q; T( PAINTW, p.WithZ( -.1f ), p.WithZ( D - .2f ), .08f, .08f, false ); } }
	Rim( new( 0, -PO + .03f, 0 ), new( LX + PO, -PO + .03f, 0 ) ); Rim( new( LX + PO - .03f, -PO, 0 ), new( LX + PO - .03f, PY, 0 ) ); Rim( new( .03f, -PO, 0 ), new( .03f, 0, 0 ) ); Rim( new( LX, PY - .03f, 0 ), new( LX + PO, PY - .03f, 0 ) );
	float bz = 3.08f; var posts = new List<Vector3>(); foreach ( float x in new[] { .12f, 2.35f, 4.55f, 6.85f, 9.1f, 11.35f, LX + PO - .12f } ) posts.Add( new( x, -PO + .12f, 0 ) ); foreach ( float y in new[] { .55f, 3.2f, PY - .12f } ) posts.Add( new( LX + PO - .12f, y, 0 ) );
	foreach ( var p in posts ) { B( PAINTW, p.x - .065f, p.y - .065f, D, p.x + .065f, p.y + .065f, bz - .2f ); B( PAINTW, p.x - .1f, p.y - .1f, D, p.x + .1f, p.y + .1f, D + .22f ); B( PAINTW, p.x - .09f, p.y - .09f, bz - .32f, p.x + .09f, p.y + .09f, bz - .26f ); bool side = p.y > -PO + .2f; foreach ( int k in new[] { -1, 1 } ) { var dir = side ? Yp : Xp; var e = p + dir * (k * .42f); if ( e.x < .1f || e.x > LX + PO || e.y > PY ) continue; T( PAINTW, (p + dir * (k * .06f)).WithZ( bz - .6f ), e.WithZ( bz - .2f ), .05f, .07f ); } }
	T( PAINTW, new( 0, -PO + .12f, bz - .1f ), new( LX + PO, -PO + .12f, bz - .1f ), .12f, .2f ); T( PAINTW, new( LX + PO - .12f, -PO, bz - .1f ), new( LX + PO - .12f, PY, bz - .1f ), .12f, .2f ); T( PAINTW, new( .06f, -PO, bz - .1f ), new( .06f, 0, bz - .1f ), .12f, .2f ); T( PAINTW, new( LX, PY - .06f, bz - .1f ), new( LX + PO, PY - .06f, bz - .1f ), .12f, .2f );
	Deck( CEILM, 0, -PO, LX + PO, 0, bz - .02f, false ); Deck( CEILM, LX, 0, LX + PO, PY, bz - .02f, false );
	void Rail( Vector3 a, Vector3 b ) { T( PAINTW, a.WithZ( D + .92f ), b.WithZ( D + .92f ), .08f, .05f ); T( PAINTW, a.WithZ( D + .14f ), b.WithZ( D + .14f ), .05f, .05f ); float l = (b - a).Length; int c = (int)(l / .13f); for ( int i = 1; i < c; i++ ) { var p = a + (b - a) * ((float)i / c); T( PAINTW, p.WithZ( D + .16f ), p.WithZ( D + .9f ), .03f, .03f, false ); } }
	for ( int i = 0; i + 1 < posts.Count; i++ ) if ( i != 2 ) Rail( posts[i], posts[i + 1] ); Rail( new( .12f, -PO + .12f, 0 ), new( .12f, 0, 0 ) ); 
	float px = LX + PO + .32f, pyo = -PO - .32f, zo = 3.08f, zi = 3.85f, sl = (zi - zo) / 2.62f; Use( "roof" ); Roof( SHINGLE, new Vector3[] { new( -.3f, pyo, zo ), new( px, pyo, zo ), new( LX, 0, zi ), new( -.3f, 0, zi ) }, Xp ); Roof( SHINGLE, new Vector3[] { new( px, pyo, zo ), new( px, PY + .3f, zo ), new( LX, PY + .3f, zi ), new( LX, 0, zi ) }, Yp );
	Use( "siding" ); Face( PAINTW, new Vector3[] { new( LX, PY, bz ), new( LX, PY, zi - .1f ), new( px - .3f, PY, zo ), new( px - .3f, PY, bz - .05f ) }.Reverse().ToArray() ); Face( PAINTW, new Vector3[] { new( 0, 0, bz ), new( 0, 0, zi - .1f ), new( 0, pyo + .3f, zo ), new( 0, pyo + .3f, bz - .05f ) } );
	Use( "deck" ); for ( int k = 0; k < 2; k++ ) { float y = -PO - .31f * (2 - k), z = D * (k + 1) / 3; foreach ( float q in new[] { .0f, .155f } ) B( PAINTW, 4.72f, y + q, z - .04f, 6.68f, y + q + .147f, z ); Use( "trim" ); B( PAINTW, 4.74f, y + .02f, -.05f, 6.66f, y + .04f, z - .04f ); foreach ( float x in new[] { 4.74f, 6.62f } ) B( PAINTW, x, y + .02f, -.05f, x + .04f, y + .33f, z - .04f ); Use( "deck" ); }
	Use( "trim" ); foreach ( float x in new[] { 4.62f, 6.78f } ) { B( PAINTW, x - .05f, -PO - .68f, 0, x + .05f, -PO - .58f, 1.05f ); T( PAINTW, new( x, -PO - .66f, 1f ), new( x, -PO + .06f, D + .92f ), .07f, .05f ); T( PAINTW, new( x, -PO - .33f, .1f ), new( x, -PO - .33f, 1.15f ), .03f, .03f, false ); }
	Use( "conc" ); Box( CONC, new( 4.4f, -PO - 1.6f, -.1f ), new( 7f, -PO - .62f, .04f ) ); Box( CONC, new( WX0 - 1.5f, 8.9f, -.1f ), new( WX0 + .02f, 10.6f, .58f ) ); Box( CONC, new( WX0 - 1.8f, 8.9f, -.1f ), new( WX0 - 1.5f, 10.6f, .39f ) ); Box( CONC, new( WX0 - 2.1f, 8.9f, -.1f ), new( WX0 - 1.8f, 10.6f, .19f ) );
	Kp( "bench_plank", 9.1f, -.55f, D, 3, "foam" ); Kp( "chair_adirondack", 2.3f, -.85f, D, 14 ); Pl( "wooden_table_03", 3.5f, -.6f, D, -90, .9f ); Kp( "chair_adirondack", LX + .75f, 2.2f, D, 82, "weathered" ); Kp( "mat_door", 5.7f, -.55f, D, 0 ); Kp( "pot_round", 4.45f, -1.55f, D, 20 ); Kp( "pot_belly", 6.95f, -1.5f, D, 60, "sand" ); Pl( "lantern", 3.5f, -.6f, D + .5f, 0 ); Kp( "light_wall_lantern", 4.75f, 0, 2.55f, 0, "bronze", false ); Glow( 5.7f, -1.2f, 2.7f, 5, .7f );
	Pl( "electricalmeter", 10.95f, LY + .03f, 1.9f, 90 ); Pl( "satellite_dish2", 8.9f, LY + .02f, 5.4f, 0, 1, false );
	// Living room
	Use( "brick" ); Bk( W, 2.55f, FF, .62f, 2.98f, 2.05f ); Bk( W, 3.82f, FF, .62f, 4.25f, 2.05f ); Bk( W, 2.98f, 1.5f, .62f, 3.82f, 2.05f ); Use( "dark" ); Box( BRICK, new( W, 2.98f, FF ), new( W + .06f, 3.82f, 1.5f ) ); Use( "brick" ); Box( BRICK, new( W, 2.55f, 2.05f ), new( .5f, 4.25f, C1 ) ); Use( "conc" ); Box( CONC, new( W, 2.45f, FF ), new( 1.1f, 4.35f, FF + .05f ) );
	Use( "raw" ); T( POLISH, new( .52f, 2.42f, 2.08f ), new( .52f, 4.38f, 2.08f ), .34f, .09f ); foreach ( var (y, z, r) in new[] { (3.25f, .72f, 0f), (3.5f, .72f, .1f), (3.38f, .84f, -.1f) } ) Rod( DARK, new( .42f - r, y - .25f, FF + z - .55f ), new( .42f + r, y + .3f, FF + z - .55f ), .055f, 7 );
	Pl( "picture_frame_01", .5f, 3.4f, 2.68f, 0 ); Pl( "sofa", 2.75f, 5.45f, FF, -90 ); Pl( "upholstered_armchair", 1.15f, 1.35f, FF - .039f, 35 ); Pl( "coffeetablea", 2.5f, 3.6f, FF, 90 ); Pl( "tv", 3.95f, 3.3f, FF + .56f, 180 ); Pl( "wooden_table_03", 3.95f, 3.3f, FF, 0 ); Pl( "books_01", .5f, 4.15f, 2.28f, 90 ); Pl( "picture_frame_02", 4.38f, 4.4f, 2.3f, 180 ); Pl( "picture_frame_01", 1.4f, 5.98f, 2.25f, -90 ); Pl( "books_03", 2.4f, 3.5f, FF + .55f, 20 );
	Use( "rug" ); Deck( RUGM, 1.45f, 2.55f, 3.45f, 4.75f, FF + .012f, true );
	// Hall, dining room, study
	Pl( "picture_frame_01", 4.54f, 3.6f, 2.35f, 0 ); Pl( "wooden_table_02", 9.1f, 2.5f, FF, 90, .86f ); foreach ( var (x, y, a) in new[] { (8.55f, 1.7f, 90f), (9.6f, 1.7f, 90f), (8.55f, 3.3f, -90f), (9.6f, 3.3f, -90f) } ) Pl( "wooden_chair", x, y, FF, a + Rr( -8, 8 ) );
	Pl( "cabinet_a3", 7.25f, 3.6f, FF, 0 ); Pl( "picture_frame_02", 7.04f, 3.6f, 2.2f, 0 ); Pl( "picture_frame_01", 9.1f, 4.88f, 2.3f, -90 ); Pl( "wooden_desk_01", 9.8f, 7.75f, FF, -90 ); Pl( "wooden_chair", 9.8f, 7.1f, FF, 80 ); Pl( "desk_lamp", 10.4f, 7.85f, FF + .87f, -120 ); Pl( "books_03", 9.3f, 7.9f, FF + 1.02f, -90 ); Pl( "cabinetb", 7.3f, 5.3f, FF, 0 ); Pl( "modern_shelving_a6", 10.9f, 5.05f, FF, 90, .95f );
	// Bathroom
	Pl( "bathtub_01", 1.25f, 7.65f, FF, 0 ); Pl( "toilet_a", .75f, 6.55f, FF, 0 ); Pl( "sink_01", 2.4f, 6.14f, FF, 90 ); Pl( "washingmachine", 2.78f, 7.72f, FF, -90 ); Pl( "towel_rail", 3f, 8.18f, 1.75f, -90 ); Use( "glass" ); Box( GALV, new( 2.1f, 6.125f, 1.95f ), new( 2.7f, 6.135f, 2.75f ) );
	// Kitchen: base units, worktop, wall cupboards
	float ky = WY - W; void Unit( float x0, float x1 ) { Use( "counter" ); Box( PAINTW, new( x0, ky - .56f, FF + .1f ), new( x1, ky, FF + .86f ) ); Use( "dark" ); Box( PAINTW, new( x0, ky - .5f, FF ), new( x1, ky, FF + .1f ) ); int c = (int)MathF.Round( (x1 - x0) / .5f ); for ( int i = 0; i < c; i++ ) { float a = x0 + (x1 - x0) * i / c + .015f, b = x0 + (x1 - x0) * (i + 1) / c - .015f; Use( "counter" ); foreach ( var (lo, hi) in new[] { (.14f, .64f), (.67f, .84f) } ) { B( PAINTW, a, ky - .58f, FF + lo, b, ky - .56f, FF + lo + .05f ); B( PAINTW, a, ky - .58f, FF + hi - .05f, b, ky - .56f, FF + hi ); B( PAINTW, a, ky - .58f, FF + lo, a + .05f, ky - .56f, FF + hi ); B( PAINTW, b - .05f, ky - .58f, FF + lo, b, ky - .56f, FF + hi ); } Use( "steel" ); B( GALV, (a + b) / 2 - .05f, ky - .61f, FF + .75f, (a + b) / 2 + .05f, ky - .59f, FF + .765f ); } Use( "raw" ); B( "wood_trim_03", x0 - .01f, ky - .61f, FF + .86f, x1 + .01f, ky, FF + .9f ); }
	Unit( 4.35f, 7.35f ); Pl( "old_cooker", 3.85f, ky - .4f, FF, -90 ); Pl( "fridge", 7.75f, ky - .56f, FF, -90, .85f ); Use( "steel" ); foreach ( var (x0, y0, x1, y1) in new[] { (5.55f, ky - .5f, 6.25f, ky - .47f), (5.55f, ky - .13f, 6.25f, ky - .1f), (5.55f, ky - .5f, 5.58f, ky - .1f), (6.22f, ky - .5f, 6.25f, ky - .1f) } ) B( GALV, x0, y0, FF + .89f, x1, y1, FF + .915f ); Use( "dark" ); Deck( GALV, 5.58f, ky - .47f, 6.22f, ky - .13f, FF + .904f, true ); Use( "steel" ); Rod( GALV, new( 5.9f, ky - .07f, FF + .9f ), new( 5.9f, ky - .07f, FF + 1.15f ), .012f ); Rod( GALV, new( 5.9f, ky - .07f, FF + 1.15f ), new( 5.9f, ky - .27f, FF + 1.12f ), .012f );
	Pl( "wooden_table_01", 6.4f, 10.4f, FF, 0, .84f ); Pl( "wooden_chair", 6.4f, 9.55f, FF, 95 ); Pl( "wooden_chair", 7.25f, 10.4f, FF, 185 ); Pl( "microwave", 4.75f, ky - .3f, FF + .9f, -90 ); Pl( "toaster", 7.0f, ky - .28f, FF + .9f, -90 ); Pl( "fryingpan", 3.85f, ky - .35f, FF + 1.0f, 30 ); Pl( "cereal_closed", 6.35f, 10.5f, FF + .8f, 20 );
	// Upstairs
	Kp( "bed_iron_double", 1.95f, 1.3f, F2, 180 ); Kp( "wardrobe_cottage", 3.95f, 3.7f, F2, 270, "blue" ); Pl( "wooden_table_03", .54f, 4.2f, F2, 0 ); Pl( "desk_lamp", .54f, 4.2f, F2 + .56f, 0 ); Pl( "picture_frame_01", .22f, 3.6f, F2 + 1.6f, 0 );
	Kp( "bed_iron_single", 1.32f, 6.6f, F2, 90, "black_blue" ); Pl( "cabinet_a3", 3f, 5.05f, F2, 90 );
	Kp( "bed_panel_double", 10.15f, 2.2f, F2, 270, "white_sage" ); Kp( "nightstand_drawers", 10.95f, 3.4f, F2, 270, "white" ); Pl( "wardrobe01", 9.2f, 4.35f, F2, -90 ); Pl( "wooden_chair", 7.6f, 3.9f, F2, -40 );
	foreach ( var (x, y, z, r) in new[] { (2.3f, 2.2f, C1, 5.5f), (5.1f, 4.4f, C1, 5f), (9.1f, 2.5f, C1, 5.5f), (9.1f, 6.6f, C1, 4.5f), (2.4f, 7.1f, C1, 4.5f), (5.7f, 10.9f, 3.2f, 6f), (2.3f, 2.4f, C2, 5.5f), (2.3f, 6.5f, C2, 5f), (9.1f, 2.4f, C2, 5.5f), (9.1f, 6.5f, C2, 5f), (5.2f, 4.4f, C2, 5.5f) } ) { if ( z == C2 ) Ka( "light_flush_drum light_flush_drum:navy light_flush_drum:cream", x, y, z, 0, 8, false ); else if ( x > 9 && y < 3 ) Hg( "light_basket:brown", x, y, z, .95f ); else if ( y > 10 ) Hg( "light_dome:white", x, y, z, .55f ); else Ka( "light_schoolhouse light_flush light_schoolhouse:green", x, y, z, 0, 8, false ); Glow( x, y, z - .5f, r, .9f ); }
	Done();
}

// ======== Gambrel barn, 24 x 14 m. Local front (-y) is the big gable door, facing west onto the yard.
if ( Part( "Barn", new Vector3( 100, 738, YARD ), -90 ) )
{
	const float BW = 14, BL = 24, EV = 4.2f, KX = 2.4f, KZ = 8f, BR = 10.4f, WT = .06f, LF = 3.5f, SL = .06f; float g1 = (KZ - EV) / KX, g2 = (BR - KZ) / (BW / 2 - KX);
	float Rl( float x ) { x = MathF.Min( x, BW - x ); return x < KX ? EV + x * g1 : KZ + (x - KX) * g2; }
	var F = new Vector3( 0, 0, 0 ); var R = new Vector3( BW, 0, 0 ); var K = new Vector3( BW, BL, 0 ); var L = new Vector3( 0, BL, 0 );
	void Big( Vector3 a, float s0, float s1, float h ) { Open( a, a == F ? Xp : Xm, s0, s1, -1, h, .3f, .1f ); Casing( a, a == F ? Xp : Xm, "trim", PAINTW, s0, s1, .0f, h, 0, .055f, .18f, false ); }
	Big( F, 4.6f, 9.4f, 4f ); Big( K, 5.2f, 8.8f, 3.05f );
	Win( F, Xp, 2.9f, 5.3f, .8f, 1.2f, WT, "trim", PAINTW, false ); Win( F, Xp, 10.3f, 5.3f, .8f, 1.2f, WT, "trim", PAINTW, false ); Win( K, Xm, 4.2f, 5.3f, .8f, 1.2f, WT, "trim", PAINTW, false ); Win( K, Xm, 9f, 5.3f, .8f, 1.2f, WT, "trim", PAINTW, false );
	foreach ( float s in new[] { 5.55f, 9.55f, 13.55f, 17.55f, 21.55f } ) Win( R, Yp, s, 1.45f, .9f, 1f, WT, "trim", PAINTW, false, 3 ); foreach ( float s in new[] { 1.55f, 5.55f, 9.55f, 13.55f, 17.55f } ) Win( L, Ym, s, 1.45f, .9f, 1f, WT, "trim", PAINTW, false, 3 );
	Door( L, Ym, 21.3f, 1.1f, 0, 2.25f, WT, "trim", PAINTW, true ); { ops[^1] = (ops[^1].lo + new Vector3( -.1f, 0, -1 ), ops[^1].hi + new Vector3( .2f, 0, 0 )); }
	Use( "red" ); Boards( PAINTW, F, Xp, BW, .25f, s => Rl( s ) - .06f ); Boards( PAINTW, K, Xm, BW, .25f, s => Rl( s ) - .06f ); Boards( PAINTW, R, Yp, BL, .25f, _ => EV - .05f ); Boards( PAINTW, L, Ym, BL, .25f, _ => EV - .05f );
	Use( "trim" ); foreach ( float x in new[] { 0f, BW } ) foreach ( float y in new[] { 0f, BL } ) { float sx = x > 0 ? 1 : -1, sy = y > 0 ? 1 : -1; B( PAINTW, MathF.Min( x - sx * .16f, x + sx * .045f ), MathF.Min( y, y + sy * .045f ), .2f, MathF.Max( x - sx * .16f, x + sx * .045f ), MathF.Max( y, y + sy * .045f ), EV + .1f ); B( PAINTW, MathF.Min( x, x + sx * .046f ), MathF.Min( y, y - sy * .16f ), .2f, MathF.Max( x, x + sx * .046f ), MathF.Max( y, y - sy * .16f ), EV - .05f ); }
	// Concrete strip footing and slab
	Use( "conc" ); foreach ( var (a, t, l) in new[] { (F, Xp, BW), (R, Yp, BL), (K, Xm, BW), (L, Ym, BL) } ) foreach ( var (p, q) in Cut( -.05f, l + .05f, Holes( a, t ).Where( h => h.z0 < .2f ).Select( h => (h.s0, h.s1) ) ) ) { var n = new Vector3( t.y, -t.x, 0 ); var u = a + t * p + n * .06f; var v = a + t * q - n * .22f; Box( CONC, new( MathF.Min( u.x, v.x ), MathF.Min( u.y, v.y ), -.3f ), new( MathF.Max( u.x, v.x ), MathF.Max( u.y, v.y ), .27f ) ); }
	Deck( CONC, -.02f, -.02f, BW + .02f, BL + .02f, SL, true ); foreach ( var (y0, y1, x0, x1) in new[] { (-1.1f, 0f, 4.5f, 9.5f), (BL, BL + 1.1f, 5.1f, 8.9f) } ) Quad( CONC, new( x0, y0, y0 < 0 ? -.02f : SL ), new( x1, y0, y0 < 0 ? -.02f : SL ), new( x1, y1, y0 < 0 ? SL : -.02f ), new( x0, y1, y0 < 0 ? SL : -.02f ) );
	// Roof sheets on boards
	Use( "tin" ); float ox = .4f, y0r = -.55f, y1r = BL + .55f, ze = EV - ox * g1; foreach ( int sd in new[] { 0, 1 } )
	{
		float Mx( float x ) => sd == 0 ? x : BW - x; Vector3[] Fix( Vector3[] p ) => Vector3.Cross( p[1] - p[0], p[2] - p[0] ).z > 0 ? p : p.Reverse().ToArray();
		Roof( RIB, Fix( new Vector3[] { new( Mx( -ox ), y1r, ze ), new( Mx( -ox ), y0r, ze ), new( Mx( KX + .04f ), y0r, KZ + .04f * g1 ), new( Mx( KX + .04f ), y1r, KZ + .04f * g1 ) } ), Yp, .06f, WOOD ); Roof( RIB, Fix( new Vector3[] { new( Mx( KX - .06f ), y1r, KZ ), new( Mx( KX - .06f ), y0r, KZ ), new( BW / 2, y0r, BR ), new( BW / 2, y1r, BR ) } ), Yp, .06f, WOOD );
	}
	T( GALV, new( BW / 2, y0r, BR + .02f ), new( BW / 2, y1r, BR + .02f ), .4f, .05f ); Use( "trim" );
	foreach ( float y in new[] { y0r + .02f, y1r - .02f } ) foreach ( int sd in new[] { -1, 1 } ) { float m = BW / 2; T( PAINTW, new( m + sd * (m + ox), y, ze - .1f ), new( m + sd * (m - KX), y, KZ - .1f ), .05f, .2f ); T( PAINTW, new( m + sd * (m - KX), y, KZ - .1f ), new( m, y, BR - .1f ), .05f, .2f ); } foreach ( float x in new[] { -ox - .02f, BW + ox + .02f } ) T( PAINTW, new( x, y0r, ze - .06f ), new( x, y1r, ze - .06f ), .04f, .16f );
	// Two louvred ventilators on the ridge
	foreach ( float y in new[] { 7f, 17f } ) { Use( "trim" ); foreach ( var (x, q) in new[] { (-.55f, -.55f), (.55f, -.55f), (-.55f, .55f), (.55f, .55f) } ) B( PAINTW, 7 + x - .06f, y + q - .06f, 9.8f, 7 + x + .06f, y + q + .06f, 11.4f ); for ( float z = 10.45f; z < 11.35f; z += .13f ) foreach ( int k in new[] { -1, 1 } ) { T( PAINTW, new( 7 - .5f, y + k * .53f, z ), new( 7.5f, y + k * .53f, z ), .06f, .09f, false ); T( PAINTW, new( 7 + k * .53f, y - .5f, z ), new( 7 + k * .53f, y + .5f, z ), .06f, .09f, false ); } Use( "dark" ); Box( PAINTW, new( 6.55f, y - .45f, 9.8f ), new( 7.45f, y + .45f, 11.35f ) );
		Use( "tin" ); var ap = new Vector3( 7, y, 12.2f ); var c = new Vector3[] { new( 6.25f, y - .75f, 11.4f ), new( 7.75f, y - .75f, 11.4f ), new( 7.75f, y + .75f, 11.4f ), new( 6.25f, y + .75f, 11.4f ) }; for ( int i = 0; i < 4; i++ ) Face( GALV, new[] { c[i], c[(i + 1) % 4], ap }, new Vector2[] { new( 0, .3f ), new( .5f, .3f ), new( .25f, .15f ) } ); Deck( GALV, 6.25f, y - .75f, 7.75f, y + .75f, 11.4f, false ); }
	Use( "steel" ); Rod( GALV, new( 7, 7, 12.1f ), new( 7, 7, 13.2f ), .018f ); Rod( GALV, new( 6.6f, 7, 12.75f ), new( 7.4f, 7, 12.75f ), .012f ); B( GALV, 7.2f, 6.99f, 12.95f, 7.5f, 7.01f, 13.15f ); B( GALV, 6.45f, 6.99f, 13.02f, 7.2f, 7.01f, 13.07f );
	// Sliding doors: front pair and rear pair parked open on their tracks
	void Leaf( Vector3 a, Vector3 t, float s, float w, float h ) { Use( "red" ); var n = new Vector3( t.y, -t.x, 0 ); var keep = ops.ToArray(); ops.Clear(); Boards( PAINTW, a + t * s + n * .1f, t, w, .12f, _ => h, .24f, false ); ops.AddRange( keep ); Use( "trim" ); foreach ( var (p, q, lo, hi) in new[] { (0f, w, .12f, .3f), (0, w, h - .18f, h), (0, w, h / 2 - .08f, h / 2 + .1f), (0, .18f, .3f, h - .18f), (w - .18f, w, .3f, h - .18f) } ) Bx( a, t, PAINTW, s + p, s + q, lo, hi, .105f, .14f );
		foreach ( var (lo, hi) in new[] { (.3f, h / 2 - .08f), (h / 2 + .1f, h - .18f) } ) { Vector3 P( float q, float z ) => (a + t * (s + q) + n * .12f).WithZ( z ); T( PAINTW, P( .18f, lo ), P( w - .18f, hi ), .03f, .14f, false ); T( PAINTW, P( .18f, hi ), P( w - .18f, lo ), .026f, .14f, false ); } Use( "steel" ); foreach ( float q in new[] { .35f, w - .35f } ) Bx( a, t, GALV, s + q - .04f, s + q + .04f, h - .1f, h + .22f, .14f, .16f ); }
	Leaf( F, Xp, 2.1f, 2.45f, 4.1f ); Leaf( F, Xp, 9.45f, 2.45f, 4.1f ); Leaf( K, Xm, 3.25f, 1.9f, 3.15f ); Leaf( K, Xm, 8.85f, 1.9f, 3.15f ); Use( "steel" ); Bx( F, Xp, GALV, 1.9f, 12.1f, 4.22f, 4.34f, .06f, .18f ); Bx( K, Xm, GALV, 3.05f, 10.95f, 3.27f, 3.39f, .06f, .18f );
	// Hay door, hood and hoist
	foreach ( var (a, t) in new[] { (F, Xp), (K, Xm) } ) { Use( "trim" ); Casing( a, t, "trim", PAINTW, 6f, 8f, 5f, 7.2f, .02f, .06f, .14f, false ); Bx( a, t, PAINTW, 6f, 8f, 5f, 5.14f, .02f, .06f ); Bx( a, t, PAINTW, 6.95f, 7.05f, 5.14f, 7.2f, .02f, .06f ); var n = new Vector3( t.y, -t.x, 0 ); foreach ( var (p, q) in new[] { (6f, 6.95f), (8f, 7.05f) } ) T( PAINTW, (a + t * p + n * .04f).WithZ( 5.14f ), (a + t * q + n * .04f).WithZ( 7.2f ), .025f, .12f, false ); }
	Use( "raw" ); T( WOOD, new( 7, 1, 9.95f ), new( 7, -1.5f, 9.95f ), .18f, .22f ); Use( "steel" ); Rod( GALV, new( 7, -1.35f, 9.85f ), new( 7, -1.35f, 8.9f ), .012f ); Lathe( GALV, new( 6.96f, -1.35f, 8.8f ), new[] { (.12f, 0f), (.09f, .02f), (.09f, .06f), (.12f, .08f), (0f, .08f) }, 12, .5f, true );
	// Frame: seven bents, plates, girts, common rafters, purlins, wind braces
	Use( "raw" ); var bents = new[] { .2f, 4f, 8f, 12f, 16f, 20f, 23.8f };
	foreach ( float y in bents )
	{
		foreach ( int sd in new[] { 0, 1 } )
		{
			float Mx( float x ) => sd == 0 ? x : BW - x; B( WOOD, MathF.Min( Mx( .08f ), Mx( .3f ) ), y - .11f, SL, MathF.Max( Mx( .08f ), Mx( .3f ) ), y + .11f, EV - .1f );
			T( WOOD, new( Mx( .16f ), y, EV - .1f ), new( Mx( KX + .1f ), y, KZ - .28f ), .16f, .24f ); T( WOOD, new( Mx( KX ), y, KZ - .3f ), new( BW / 2, y, BR - .28f ), .16f, .22f ); if ( sd == 0 || y != 16f ) T( WOOD, new( Mx( .3f ), y, 2.9f ), new( Mx( 1.45f ), y, 6.15f ), .12f, .16f );
			T( WOOD, new( Mx( 1.6f ), y, 6.5f ), new( Mx( 3.6f ), y, KZ - .25f ), .1f, .15f ); T( WOOD, new( Mx( 4.2f ), y, KZ - .4f ), new( Mx( 6.1f ), y, BR - .85f ), .1f, .14f );
		}
		if ( y > .5f && y < 23 ) { T( WOOD, new( KX, y, KZ - .45f ), new( BW - KX, y, KZ - .45f ), .15f, .22f ); T( WOOD, new( 7, y, KZ - .35f ), new( 7, y, BR - .35f ), .15f, .15f ); }
	}
	foreach ( int sd in new[] { 0, 1 } )
	{
		float Mx( float x ) => sd == 0 ? x : BW - x; T( WOOD, new( Mx( .17f ), .05f, EV - .05f ), new( Mx( .17f ), BL - .05f, EV - .05f ), .2f, .18f ); T( WOOD, new( Mx( KX + .02f ), .05f, KZ - .22f ), new( Mx( KX + .02f ), BL - .05f, KZ - .22f ), .18f, .2f );
		foreach ( float f in new[] { .33f, .66f } ) { T( WOOD, new( Mx( KX * f + .06f ), .05f, EV + (KZ - EV) * f - .13f ), new( Mx( KX * f + .06f ), BL - .05f, EV + (KZ - EV) * f - .13f ), .08f, .1f ); T( WOOD, new( Mx( KX + 4.6f * f ), .05f, KZ + 2.4f * f - .13f ), new( Mx( KX + 4.6f * f ), BL - .05f, KZ + 2.4f * f - .13f ), .1f, .08f ); }
		for ( float y = 1; y < BL; y += 1 ) if ( bents.All( b => MathF.Abs( b - y ) > .4f ) ) { T( WOOD, new( Mx( .1f ), y, EV - .02f ), new( Mx( KX ), y, KZ - .12f ), .05f, .12f, false ); T( WOOD, new( Mx( KX ), y, KZ - .12f ), new( BW / 2, y, BR - .12f ), .05f, .12f, false ); }
		for ( int i = 0; i + 1 < bents.Length; i++ ) foreach ( var (p, q) in new[] { (bents[i] + .1f, bents[i] + .95f), (bents[i + 1] - .1f, bents[i + 1] - .95f) } ) T( WOOD, new( Mx( .18f ), p, EV - 1f ), new( Mx( .18f ), q, EV - .12f ), .1f, .12f, false );
		var a = sd == 0 ? L : R; var t = sd == 0 ? Ym : Yp; foreach ( float z in new[] { 1.2f, 2.62f } ) foreach ( var (p, q) in Cut( .05f, BL - .05f, Holes( a, t ).Where( h => h.z0 < z + .07f && h.z1 > z - .07f ).Select( h => (h.s0, h.s1) ) ) ) Bx( a, t, WOOD, p, q, z - .07f, z + .07f, -.09f, -.03f );
	}
	T( WOOD, new( 7, .05f, BR - .2f ), new( 7, BL - .05f, BR - .2f ), .1f, .25f ); foreach ( var (a, t) in new[] { (F, Xp), (K, Xm) } ) foreach ( float z in new[] { 1.2f, 2.62f, 4.5f, 7.4f } ) foreach ( var (p, q) in Cut( .1f, BW - .1f, Holes( a, t ).Where( h => h.z0 < z + .07f && h.z1 > z - .07f ).Select( h => (h.s0, h.s1) ) ) ) { float lim = z > EV ? (z - EV) / g1 + .1f : .1f; Bx( a, t, WOOD, MathF.Max( p, lim ), MathF.Min( q, BW - lim ), z - .07f, z + .07f, -.1f, -.03f ); }
	foreach ( var (a, t) in new[] { (F, Xp), (K, Xm) } ) foreach ( float s in new[] { 2.5f, 5f, 9f, 11.5f } ) Bx( a, t, WOOD, s - .06f, s + .06f, 4.4f, Rl( s ) - .15f, -.2f, -.1f );
	// Hayloft over the two rear bays, on posts, with rail and stair
	foreach ( float y in new[] { 16f, 20f } ) { T( WOOD, new( .1f, y, LF - .36f ), new( BW - .1f, y, LF - .36f ), .22f, .28f ); foreach ( float x in new[] { 4.6f, 9.4f } ) { B( WOOD, x - .11f, y - .11f, SL, x + .11f, y + .11f, LF - .5f ); foreach ( int k in new[] { -1, 1 } ) T( WOOD, new( x + k * .08f, y, LF - 1.25f ), new( x + k * .8f, y, LF - .48f ), .1f, .13f, false ); } }
	for ( float x = .35f; x < BW; x += .665f ) T( WOOD, new( x, 15.9f, LF - .13f ), new( x, BL - .05f, LF - .13f ), .06f, .19f, false ); for ( float y = 15.85f; y < BL - .1f; y += .235f ) B( WOOD, .04f, y, LF - .035f, BW - .04f, y + .23f, LF );
	foreach ( float z in new[] { .5f, 1.02f } ) T( WOOD, new( .3f, 15.95f, LF + z ), new( 11.8f, 15.95f, LF + z ), .05f, .1f ); for ( float x = .35f; x < 11.7f; x += 1.95f ) T( WOOD, new( x, 15.95f, LF ), new( x, 15.95f, LF + 1.08f ), .09f, .09f ); foreach ( float x in new[] { 11.76f, 13.04f } ) T( WOOD, new( x, 15.95f, LF ), new( x, 15.95f, LF + 1.08f ), .09f, .09f ); T( WOOD, new( 13.04f, 15.95f, LF + 1.02f ), new( 13.7f, 15.95f, LF + 1.02f ), .05f, .1f );
	for ( int k = 0; k < 17; k++ ) B( WOOD, 11.9f, 12.05f + k * .225f, SL + (k + 1) * .1911f - .045f, 12.9f, 12.05f + k * .225f + .27f, SL + (k + 1) * .1911f ); foreach ( float x in new[] { 11.87f, 12.93f } ) { T( WOOD, new( x, 11.95f, SL + .06f ), new( x, 15.9f, LF - .12f ), .05f, .28f ); foreach ( float y in new[] { 12.15f, 14.1f } ) { float z = SL + (y - 11.9f) * .85f; T( WOOD, new( x, y, z ), new( x, y, z + 1.05f ), .07f, .07f ); } T( WOOD, new( x, 12.05f, SL + 1.13f ), new( x, 15.95f, LF + 1.05f ), .05f, .09f ); }
	// Two loose boxes under the loft
	foreach ( float y in new[] { 16.2f, 20f, 23.6f } ) for ( float z = .1f; z < 1.4f; z += .2f ) B( WOOD, .3f, y - .02f, z, 4.5f, y + .02f, z + .185f ); foreach ( var (p, q) in new[] { (16.2f, 17.9f), (20f, 21.7f) } ) for ( float z = .1f; z < 1.4f; z += .2f ) B( WOOD, 4.58f, p, z, 4.62f, q, z + .185f );
	Use( "ground" ); foreach ( float y in new[] { 16.3f, 20.1f } ) Deck( STUBBLE, .3f, y, 4.45f, y + 3.4f, SL + .015f, true );
	foreach ( var (x, y, z, a) in new[] { (1.2f, 17.2f, LF, 0f), (2.4f, 17.1f, LF, 4f), (1.2f, 17.9f, LF, 0f), (2.35f, 17.85f, LF, -3f), (1.7f, 17.5f, LF + .6f, 90f), (1.3f, 21.2f, LF, 90f), (2f, 21.3f, LF, 87f), (2.7f, 21.2f, LF, 92f), (1.6f, 21.2f, LF + .6f, 2f), (1.7f, 21.9f, LF + .6f, 0f), (11.5f, 21.6f, LF, 0f), (11.6f, 22.4f, LF, 3f), (10.4f, 22.2f, LF, 88f), (11.3f, 22f, LF + .6f, 90f), (5.4f, 22.9f, SL, 10f), (3.4f, 18.9f, SL, 80f) } ) KitAny( "hay_bale_square hay_bale_square:old", Wd( new Vector3( x, y, z > LF + .1f ? LF + .38f : z ) ), a + turn, part, 3 ); Kp( "trough_timber", 1.45f, 16.75f, SL, 0 ); Kp( "trough_timber", 1.45f, 20.5f, SL, 0, "raw" );
	// Working corner by the side door; the rest of the floor stays clear
	Kp( "workbench_plank", 13.43f, 7.1f, SL, -90 ); 
	Pl( "wooden_crate_02", 13.4f, 6f, SL + .91f, 20 ); Pl( "petrol_can_01", 13.45f, 8.4f, SL + .285f, 40 ); Pl( "toolchest", 13.5f, 10f, SL, 180 ); Kp( "wheelbarrow_garden", 1.3f, 3.2f, SL, 160, "rust" ); foreach ( var (x, y) in new[] { (.75f, 13.9f), (1.2f, 13.75f), (.8f, 14.4f) } ) Kp( "milk_churn", x, y, SL, x * 300, x > 1 ? "grey" : null ); PlR( "rake01", .3f, 5.1f, SL + .8f, Rotation.From( 0, 0, 0 ) ); PlR( "woodaxe", .32f, 5.5f, SL + .5f, Rotation.From( 0, 0, 180 ) ); Pl( "water_drum_01", .7f, 6.8f, SL, 0 ); Pl( "tractor_wheel", .35f, 9.2f, SL + .76f, 90 ); Pl( "woodencrate_01", 1.0f, 12.4f, SL, 5 );
	foreach ( var (x, y, z) in new[] { (7f, 4f, 7.4f), (7f, 12f, 7.4f), (7f, 18f, 3.05f), (7f, 20.2f, 7.4f) } ) { Hg( "light_dome light_dome:red", x, y, z, .95f ); Glow( x, y, z - 1.1f, z > 5 ? 13 : 8, 1.6f ); }
	foreach ( float x in new[] { 4.1f, 9.9f } ) Kp( "light_wall_swan", x, -.14f, 4.6f, 0, "red", false );
	Done();
}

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
	float L = alongX ? x1 - x0 : y1 - y0, S = alongX ? y1 - y0 : x1 - x0; int rows = (int)(S / row), seg = (int)MathF.Ceiling( L / 1.25f );
	Vector3 P( float a, float b, float up ) { float x = alongX ? x0 + a : x0 + b, y = alongX ? y0 + b : y0 + a; var v = Gp( x, y, up ); if ( up > 0 ) foreach ( var (dx, dy) in new[] { (.6f, 0f), (-.6f, 0f), (0f, .45f), (0f, -.45f) } ) v.z = MathF.Max( v.z, Gp( x + dx, y + dy, .02f ).z ); return v; }
	Use( style ); for ( int k = 0; k < rows; k++ )
	{
		float s = -N1( k * .33f + x0 ) * 1.6f, e = L + N1( k * .41f + y0 ) * 1.6f, b0 = k * row;
		float At( int i ) => i == 0 ? s : i == seg ? e : L * i / seg; float Up( int i, float h ) => i == 0 || i == seg ? -.06f : h;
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

if ( Part( "Ground", default, 0 ) )
{
	Way( 4.1f, .02f, false, false, true, V2( 84, 766.4f ), V2( 84, 740 ), V2( 84, 712 ), V2( 83.5f, 699 ) ); Way( 4.2f, .031f, false, true, false, V2( 85, 731 ), V2( 99.6f, 731 ) ); Way( 3.6f, .036f, false, true, true, V2( 85, 703 ), V2( 119, 703.4f ) ); Way( 2.3f, .031f, false, true, true, V2( 83, 710 ), V2( 46, 710 ) );
	Way( 6.2f, .031f, false, true, false, V2( 85, 761.5f ), V2( 98.9f, 761.5f ) ); Way( 1.7f, .048f, true, false, true, V2( 81, 700 ), V2( 74, 693 ), V2( 66, 686 ), V2( 64, 676 ), V2( 64, 641 ) ); Way( 1.7f, .031f, true, true, false, V2( 84, 736.5f ), V2( 70, 736.6f ), V2( 56, 736.8f ) );
	Way( 1.7f, .031f, true, false, true, V2( -96, 777 ), V2( -95, 768 ), V2( -90, 756 ), V2( -84, 744 ) );
	Use( "conc" ); for ( float x = 70.4f; x < 79.4f; x += .82f ) { float j = Rr( -.05f, .05f ); Box( CONC, new( x, 745.6f + j, 96.9f ), new( x + .72f, 746.75f + j, 97.045f ) ); }
	Done();
}
if ( Part( "Fences", default, 0 ) )
{
	// Private plot: 48 x 38 m clear inside, double gate on the yard side
	Fence( true, V2( 51, 713.4f ), V2( 51, 729 ), V2( 3, 729 ), V2( 3, 691 ), V2( 51, 691 ), V2( 51, 706.6f ) ); Gate( V2( 51, 713.4f ), 172, 3.2f ); Gate( V2( 51, 706.6f ), 188, 3.2f );
	// Paddock behind the barn
	Fence( true, V2( 124.3f, 738.3f ), V2( 124.3f, 752 ), V2( 138.6f, 752 ), V2( 138.6f, 709 ), V2( 128, 709 ) ); Fence( true, V2( 124.3f, 709 ), V2( 122.5f, 709 ), V2( 122.5f, 723.6f ) ); Gate( V2( 128, 709 ), 245, 3.4f );
	// Front garden pickets along the drive and the north side
	void Pickets( Vector2 a, Vector2 b ) { float l = (b - a).Length; var d = (b - a).Normal; for ( float q = 0; q <= l + .01f; q += .125f ) { var p = a + d * q; bool post = MathF.Abs( q % 2f ) < .06f || MathF.Abs( q % 2f ) > 1.94f; Use( "trim" ); T( PAINTW, Gp( p.x, p.y, post ? -.2f : .08f ), Gp( p.x, p.y, post ? 1.05f : .9f ), post ? .09f : .022f, post ? .09f : .07f, post ); } foreach ( float z in new[] { .25f, .7f } ) T( PAINTW, Gp( a.x, a.y, z ), Gp( b.x, b.y, z ), .035f, .07f ); }
	Pickets( V2( 79.2f, 745.2f ), V2( 79.2f, 739.2f ) ); Pickets( V2( 79.2f, 747.2f ), V2( 79.2f, 757.2f ) ); Pickets( V2( 79.2f, 757.2f ), V2( 51.2f, 757.2f ) );
	// Field boundaries, post and wire
	Fence( false, V2( -10, 688 ), V2( -10, 642 ), V2( 61, 642 ) ); Fence( false, V2( 67, 642 ), V2( 151, 642 ), V2( 151, 686.5f ), V2( 122, 688 ), V2( 72, 688 ) ); Fence( false, V2( 60, 687 ), V2( 25, 687.6f ), V2( -10, 688 ) ); Gate( V2( 60.4f, 687 ), 262, 3.2f );
	Fence( false, V2( -99, 768 ), V2( -146, 756 ), V2( -146, 696 ), V2( -58, 696 ), V2( -58, 768 ), V2( -91, 768 ) ); Gate( V2( -91, 768 ), 250, 3.4f ); Fence( false, V2( 151, 642 ), V2( 230, 642 ), V2( 230, 688 ), V2( 151, 686.5f ) );
	Done();
}
if ( Part( "Fields", default, 0 ) )
{
	Field( "soil", SOIL, -7, 59, 645, 685, true, .9f, .17f ); Field( "tilth", STUBBLE, 70, 148, 645, 685, true, .9f, .12f ); Field( "tilth", STUBBLE, 157, 226, 646, 684, true, .8f, .06f ); Done();
}
if ( Part( "Crops", default, 0 ) )
{
	Crop( "veg", 70, 148, 645, 685, true, .9f, .62f, .8f, .72f, .12f, .96f ); Done(); Crop( "wheat", 157, 226, 646, 684, true, .4f, .55f, .75f, .85f, .03f ); Done();
}
if ( Part( "Planting", default, 0 ) )
{
	for ( int j = 0; j < 5; j++ ) for ( int i = 0; i < 6; i++ ) { if ( i == 5 && j == 1 ) continue; float x = 5.5f + i * 5.6f + Rr( -.25f, .25f ), y = 738 + j * 6.2f + Rr( -.25f, .25f ); Pl( "oak_tree_3", x, y, Ground( x, y ) - .06f, Rr( 0, 360 ), Rr( .36f, .46f ) ); }
	for ( float y = 733; y < 770; y += 3.2f ) Pl( "beech_hedge_40x128", 1.2f + Rr( -.1f, .1f ), y, Ground( 1.2f, y ), 0 ); 
	foreach ( var (x, y) in new[] { (69.6f, 742.2f), (69.7f, 743.6f), (69.6f, 748.6f), (69.7f, 750.4f), (69.7f, 752.2f), (69.4f, 754f), (56f, 739.6f), (60.5f, 739.4f), (50.7f, 744.2f), (50.8f, 751.5f), (60f, 755.6f), (64.5f, 755.7f) } ) Pl( "beech_bush_regular_small", x, y, YARD - .05f, Rr( 0, 360 ), Rr( .55f, .8f ), false );
	foreach ( var (x, y) in new[] { (70.8f, 741.4f), (70.9f, 749.4f), (70.8f, 752.8f), (78.4f, 741.5f), (78.4f, 750f), (78.3f, 754f), (74f, 756.4f), (66f, 756.5f), (76f, 756.4f) } ) Pl( R01() < .5f ? "summer_flowers_01" : "summer_flowers_02", x, y, YARD, Rr( 0, 360 ), 1.1f, false );
	// Unmown margins along fences, walls and the yard edge
	void Tufts( Vector2 a, Vector2 b, float gap, float spread ) { float l = (b - a).Length; for ( float q = 0; q < l; q += gap * Rr( .5f, 1.5f ) ) { var p = Vector2.Lerp( a, b, q / l ) + new Vector2( Rr( -spread, spread ), Rr( -spread, spread ) ); Pl( new[] { "grass_clump_a", "tallgrass_c", "grass_weeds_01", "tallgrass_c" }[rng.Next( 4 )], p.x, p.y, Ground( p.x, p.y ) - .02f, Rr( 0, 360 ), Rr( .5f, .85f ), false ); } }
	Tufts( V2( 51.3f, 714 ), V2( 51.3f, 729.4f ), 2.2f, .3f ); Tufts( V2( 51, 729.5f ), V2( 3, 729.5f ), 2.6f, .3f ); Tufts( V2( 138.9f, 709 ), V2( 138.9f, 752 ), 2.4f, .3f ); Tufts( V2( 100, 723.5f ), V2( 122, 723.5f ), 2.5f, .15f ); Tufts( V2( 101, 738.6f ), V2( 122, 738.6f ), 2.6f, .15f ); Tufts( V2( 78.6f, 700 ), V2( 78.6f, 706 ), 2, .4f ); Tufts( V2( 78.5f, 715 ), V2( 78.5f, 734 ), 2.4f, .5f ); Tufts( V2( 89.6f, 708 ), V2( 89.6f, 724 ), 2.2f, .5f );
	Tufts( V2( 61, 643 ), V2( 61, 685 ), 2.8f, .5f ); Tufts( V2( 67.4f, 643 ), V2( 67.4f, 685 ), 2.8f, .5f ); Tufts( V2( -10, 643 ), V2( -10, 687 ), 3, .5f ); Tufts( V2( -10, 687 ), V2( 58, 687 ), 3, .5f ); Tufts( V2( 72, 688 ), V2( 150, 687.5f ), 3, .5f );
	// ploughed land and crops end in a ragged headland of grass and weeds
	foreach ( var (x0, x1, y0, y1) in new[] { (-7.6f, 59.6f, 644.4f, 685.6f), (69.4f, 148.6f, 644.4f, 685.6f), (156.4f, 226.6f, 645.4f, 684.6f) } ) foreach ( var (a, b) in new[] { (V2( x0, y0 ), V2( x1, y0 )), (V2( x1, y0 ), V2( x1, y1 )), (V2( x1, y1 ), V2( x0, y1 )), (V2( x0, y1 ), V2( x0, y0 )) } ) Tufts( a, b, 1.7f, 1.1f );
	Tufts( V2( -146, 697 ), V2( -58, 697 ), 2.6f, .8f ); Tufts( V2( -145.4f, 697 ), V2( -145.4f, 755 ), 2.6f, .8f ); Tufts( V2( -58.4f, 697 ), V2( -58.4f, 767 ), 2.6f, .8f ); Tufts( V2( 79.6f, 758 ), V2( 52, 758 ), 1.8f, .3f );
	// Hedgerows on the field edges
	void Hedge( Vector2 a, Vector2 b ) { float l = (b - a).Length; for ( float q = 0; q < l; q += Rr( 1.3f, 2.3f ) ) { var p = Vector2.Lerp( a, b, q / l ) + new Vector2( Rr( -.4f, .4f ), Rr( -.4f, .4f ) ); Pl( "beech_bush_regular_small", p.x, p.y, Ground( p.x, p.y ) - .1f, Rr( 0, 360 ), Rr( .9f, 1.35f ), false ); } }
	Hedge( V2( -11.5f, 641 ), V2( -11.5f, 688 ) ); Hedge( V2( 152.5f, 641 ), V2( 152.5f, 686 ) ); Hedge( V2( -10, 640.6f ), V2( 60, 640.6f ) ); Hedge( V2( 68, 640.8f ), V2( 150, 640.6f ) ); Hedge( V2( 231, 643 ), V2( 231.5f, 687 ) ); Hedge( V2( -147.5f, 698 ), V2( -147.2f, 754 ) ); Hedge( V2( -144, 694.6f ), V2( -60, 694.8f ) ); Hedge( V2( 1.6f, 690 ), V2( 1.4f, 728 ) ); Hedge( V2( 140.5f, 711 ), V2( 140.2f, 750 ) );
	foreach ( var (x, y) in new[] { (-128f, 744f), (-112f, 738f), (-124f, 722f), (-104f, 720f), (-88f, 730f), (-72f, 738f), (-78f, 716f), (-98f, 704f), (-120f, 706f), (-68f, 754f), (-108f, 752f), (131f, 746f), (134.5f, 744.8f), (133f, 747.6f) } ) Ka( "hay_bale_round hay_bale_round:old", x, y, Ground( x, y ) - .05f, Rr( 0, 360 ), 30 );
	Done();
}

// ======== Pole-framed machine shed, 20 x 8.5 m, open to the north. Local front is -y.
if ( Part( "Machine Shed", new Vector3( 119, 699.5f, YARD ), 180 ) )
{
	const float SX = 20, SY = 8.5f, HF = 4.3f, HB = 3.1f; float Hz( float y ) => HF + (HB - HF) * y / SY; var R = new Vector3( SX, 0, .12f ); var K = new Vector3( SX, SY, .12f ); var L = new Vector3( 0, SY, .12f );
	Use( "tin" ); Skin( RIB, K, Xm, SX, HB - .05f ); Skin( RIB, new( 0, SY - .03f, .12f ), Xp, SX, HB - .05f );
	void End( float x, bool right ) { var f = new Vector3[] { new( x, 0, .12f ), new( x, SY, .12f ), new( x, SY, HB - .05f ), new( x, 0, HF - .05f ) }; Face( RIB, right ? f : f.Reverse().ToArray() ); } End( SX, true ); End( SX - .03f, false ); End( 0, false ); End( .03f, true );
	Roof( RIB, new Vector3[] { new( -.35f, -.8f, Hz( -.8f ) + .12f ), new( SX + .35f, -.8f, Hz( -.8f ) + .12f ), new( SX + .35f, SY + .3f, Hz( SY + .3f ) + .12f ), new( -.35f, SY + .3f, Hz( SY + .3f ) + .12f ) }, Xp, .04f, RIB, GALV );
	Use( "raw" ); for ( int i = 0; i <= 5; i++ )
	{
		float x = Math.Clamp( i * 4f, .12f, SX - .12f ); foreach ( float y in new[] { .1f, 4.3f, SY - .14f } ) if ( y < 1 || y > 8 || i == 0 || i == 5 ) B( WOOD, x - .1f, y - .1f, -.2f, x + .1f, y + .1f, Hz( y ) - .16f );
		T( WOOD, new( x, -.6f, Hz( -.6f ) - .12f ), new( x, SY - .05f, HB - .12f ), .1f, .26f ); T( WOOD, new( x, .15f, HF - 1.2f ), new( x, 1.2f, Hz( 1.2f ) - .2f ), .08f, .12f ); foreach ( int k in new[] { -1, 1 } ) if ( x + k > 0 && x + k < SX ) T( WOOD, new( x + k * .08f, .1f, HF - 1.1f ), new( x + k * .95f, .1f, HF - .3f ), .1f, .1f );
	}
	T( WOOD, new( 0, .1f, HF - .3f ), new( SX, .1f, HF - .3f ), .14f, .24f ); for ( float y = -.6f; y < SY; y += 1.1f ) T( WOOD, new( -.3f, y, Hz( y ) + .04f ), new( SX + .3f, y, Hz( y ) + .04f ), .1f, .07f ); foreach ( float z in new[] { .6f, 1.7f, 2.75f } ) { T( WOOD, new( .1f, SY - .09f, z ), new( SX - .1f, SY - .09f, z ), .06f, .14f ); foreach ( float x in new[] { .09f, SX - .09f } ) T( WOOD, new( x, .1f, z ), new( x, SY - .1f, z ), .06f, .14f ); }
	Use( "way" ); Deck( GRAVEL, .05f, .0f, SX - .05f, SY - .05f, .03f, true );
	Use( "post" ); T( WOOD, new( 0, SY - .02f, .08f ), new( SX, SY - .02f, .08f ), .07f, .3f ); foreach ( float x in new[] { .02f, SX - .02f } ) T( WOOD, new( x, 0, .08f ), new( x, SY, .08f ), .07f, .3f );
	// Workbench wall
	Kp( "workbench_plank", 16.5f, SY - .55f, .03f, 0, "grey" ); Use( "raw" ); B( WOOD, 14.4f, SY - .16f, 1.25f, 18.6f, SY - .13f, 2.25f );
	for ( int i = 0; i < 9; i++ ) { Use( i % 3 == 0 ? "orange" : "steel" ); float x = 14.75f + i * .42f, h = .16f + .1f * (i * 7 % 3); B( GALV, x, SY - .19f, 1.95f - h, x + .035f, SY - .165f, 1.95f ); B( GALV, x - .03f, SY - .19f, 1.9f - h, x + .065f, SY - .165f, 1.96f - h ); }
	Pl( "toolchest", 13.6f, SY - .5f, .03f, -90 ); Pl( "petrol_can_01", 15.2f, SY - .55f, .32f, 60 ); Pl( "petrol_can_02", 15.6f, SY - .6f, .32f, 100 ); Pl( "wooden_crate_02", 17.6f, SY - .5f, .91f, -80 ); Pl( "can_long", 16.6f, SY - .45f, .91f, 0 ); Pl( "kitchen_shelving_01", 19.3f, 5.6f, .03f, 180 ); Pl( "cardboard_box", 19.3f, 5.9f, .47f, 180 ); Pl( "wooden_crate_01", 19.3f, 5.2f, 1.02f, 180 );
	foreach ( var (x, y) in new[] { (.75f, 7.7f), (1.6f, 7.8f), (.8f, 6.8f) } ) Pl( "oil_drum_a", x, y, .03f, x * 90 ); Pl( "gas_cylinder_tall", 2.5f, SY - .4f, .03f, 0 ); Pl( "tractor_wheel", 3.6f, SY - .55f, .79f, 90 ); Pl( "tractor_wheel", 5.3f, SY - .5f, .79f, 90 ); for ( int i = 0; i < 4; i++ ) PlR( "tyre", 6.9f, SY - .7f, .14f + i * .2f, Rotation.FromRoll( 90 ) ); Pl( "pallet", 1.2f, 4.6f, .03f, 0 ); Pl( "flourbag", 1.2f, 4.5f, .2f, 10, 4f ); Pl( "metal_ladder_01", 8.2f, SY - .22f, 1.68f, -90, 1f );
	// Hay wagon
	float wx = 9.6f, wy = 3.4f; Kp( "hay_wagon", wx, wy, .03f, 0 ); foreach ( var (x, y, z) in new[] { (-1.7f, -.4f, .99f), (-.7f, -.4f, .99f), (-1.7f, .1f, .99f), (-.7f, .1f, .99f), (.3f, -.38f, .99f), (.32f, .12f, .99f), (-1.2f, -.15f, 1.37f), (-.2f, -.12f, 1.37f) } ) KitAny( "hay_bale_square hay_bale_square:old", Wd( new Vector3( wx + x, wy + y, z ) ), turn + Rr( -4, 4 ), part, 2 );
	// Disc harrow
	Kp( "disc_harrow", 16.2f, 3.6f - .75f, .03f, 0 );
	foreach ( float x in new[] { 4f, 10f, 16f } ) { Hg( "light_dome light_dome:navy", x, 3.6f, Hz( 3.6f ) - .26f, .55f ); Glow( x, 3.6f, 3.1f, 7.5f, 1.1f, true ); }
	Done();
}

// ======== Concrete stave silo and a steel grain bin, between barn and shed
if ( Part( "Silos", new Vector3( 105, 715.2f, YARD ), 0 ) )
{
	const float SR = 2.7f, SH = 14.2f; Use( "round" ); Lathe( CONC, default, new[] { (SR + .25f, -.3f), (SR + .25f, .25f), (SR, .27f), (SR, SH) }, 40, 2.4f ); Style( "hoop", .62f, .6f, .58f, true, 40 ); Use( "hoop" ); for ( float z = .7f; z < SH; z += .62f ) Lathe( GALV, new( 0, 0, z ), new[] { (SR, -.012f), (SR + .02f, -.01f), (SR + .02f, .01f), (SR, .012f) }, 40, 1 );
	Use( "tank" ); Lathe( GALV, new( 0, 0, SH ), new[] { (SR, -.12f), (SR + .12f, -.12f), (SR + .12f, .02f), (SR * .93f, .75f), (SR * .74f, 1.4f), (SR * .46f, 1.95f), (SR * .16f, 2.2f), (.22f, 2.24f), (.22f, 2.5f), (.34f, 2.52f), (0f, 2.72f) }, 40, 1.4f ); Use( "steel" ); for ( int i = 0; i < 12; i++ ) { float a = i * MathF.Tau / 12, c = MathF.Cos( a ), s = MathF.Sin( a ); var p = new[] { (SR + .1f, .03f), (SR * .93f, .76f), (SR * .74f, 1.41f), (SR * .46f, 1.96f), (.24f, 2.21f) }; for ( int k = 0; k < 4; k++ ) T( GALV, new( p[k].Item1 * c, p[k].Item1 * s, SH + p[k].Item2 ), new( p[k + 1].Item1 * c, p[k + 1].Item1 * s, SH + p[k + 1].Item2 ), .05f, .04f, false ); }
	// Unloading chute (north) and caged ladder (west)
	Use( "round" ); Lathe( GALV, new( 0, SR + .1f, 0 ), new[] { (.48f, .9f), (.48f, SH - .2f) }, 14, 1.2f, false, -.02f, .52f ); Lathe( GALV, new( 0, SR + .1f, SH - .2f ), new[] { (.48f, 0f), (0f, .25f) }, 14, 1.2f, false, -.02f, .52f );
	void Ladder( float r, float h, float cage ) { Use( "steel" ); float x = -r - .22f; foreach ( float y in new[] { -.24f, .24f } ) T( GALV, new( x, y, .3f ), new( x, y, h + 1 ), .05f, .02f ); for ( float z = .6f; z < h + .9f; z += .3f ) Rod( GALV, new( x, -.24f, z ), new( x, .24f, z ), .014f, 5 ); for ( float z = 1.2f; z < h; z += 2 ) foreach ( float y in new[] { -.24f, .24f } ) T( GALV, new( x, y, z ), new( -r + .05f, y, z ), .03f, .03f, false );
		if ( cage <= 0 ) return; Vector3 C( int i, float z ) { float a = MathF.PI * (.5f + i / 8f); return new( x + .62f * MathF.Cos( a ), .36f * MathF.Sin( a ), z ); } for ( float z = cage; z < h + 1; z += .9f ) for ( int i = 0; i < 8; i++ ) T( GALV, C( i, z ), C( i + 1, z ), .012f, .05f, false ); for ( int i = 0; i <= 8; i += 2 ) T( GALV, C( i, cage ), C( i, h + 1 ), .012f, .04f, false ); }
	Ladder( SR, SH, 2.6f );
	org += new Vector3( 8.6f, .6f, 0 ); // no parts pending in this frame yet, so flush what was built first
	org -= new Vector3( 8.6f, .6f, 0 ); Done(); org += new Vector3( 8.6f, .6f, 0 );
	const float GR = 2.9f, GH = 5.6f; Use( "conc" ); Lathe( CONC, default, new[] { (GR + .3f, -.3f), (GR + .3f, .22f), (0f, .22f) }, 36, 2 ); Use( "round" ); var ring = new List<(float, float)>(); for ( float z = .22f; z < GH; z += .1f ) ring.Add( (GR + ((int)MathF.Round( (z - .22f) / .1f ) % 2 == 0 ? 0 : .03f), z) ); Lathe( GALV, default, ring.ToArray(), 40, 1.6f );
	Use( "tank" ); Lathe( GALV, new( 0, 0, GH ), new[] { (GR + .02f, -.15f), (GR + .16f, -.12f), (GR + .16f, -.06f), (.42f, 1.62f), (.42f, 1.95f), (.52f, 1.95f), (0f, 2.15f) }, 40, 1.6f ); Use( "steel" ); for ( int i = 0; i < 20; i++ ) { float a = i * MathF.Tau / 20, c = MathF.Cos( a ), s = MathF.Sin( a ); T( GALV, new( (GR + .14f) * c, (GR + .14f) * s, GH - .04f ), new( .44f * c, .44f * s, GH + 1.64f ), .05f, .05f, false ); T( GALV, new( (GR + .035f) * c, (GR + .035f) * s, .22f ), new( (GR + .035f) * c, (GR + .035f) * s, GH - .1f ), .06f, .05f, false ); }
	Ladder( GR, GH, 0 ); Use( "steel" ); B( STEELP, -.55f, GR - .05f, .3f, .55f, GR + .07f, 2.2f ); foreach ( float z in new[] { .8f, 1.7f } ) B( GALV, -.5f, GR + .06f, z, .5f, GR + .1f, z + .06f ); Rod( GALV, new( .7f, -GR + .5f, .5f ), new( 1.2f, -GR - 1.7f, 1.9f ), .1f, 10 );
	Done();
}

// ======== Windpump, stave water tank and stock trough
if ( Part( "Windpump", new Vector3( 73.2f, 727, YARD ), 0 ) )
{
	const float TH = 9.4f; Use( "steel" ); Vector3 Lg( int i, float z ) { float h = 1.15f - .98f * z / TH; return new( (i is 0 or 3 ? -h : h), (i < 2 ? -h : h), z ); }
	for ( int i = 0; i < 4; i++ ) { T( GALV, Lg( i, -.1f ), Lg( i, TH ), .07f, .07f ); for ( int k = 0; k < 6; k++ ) { float z0 = TH * k / 6, z1 = TH * (k + 1) / 6; int j = (i + 1) % 4; if ( k > 0 ) T( GALV, Lg( i, z0 ), Lg( j, z0 ), .04f, .05f, false ); Rod( GALV, Lg( i, z0 + (k == 0 ? .3f : 0) ), Lg( j, z1 ), .011f, 4 ); Rod( GALV, Lg( j, z0 + (k == 0 ? .3f : 0) ), Lg( i, z1 ), .011f, 4 ); } }
	Use( "raw" ); B( WOOD, -.5f, -.5f, TH - 1.05f, .5f, .5f, TH - 1f ); Use( "steel" ); Rod( GALV, new( 0, 0, 0 ), new( 0, 0, TH + .3f ), .022f ); for ( float z = .4f; z < TH - 1; z += .32f ) { float y = -(1.15f - .98f * z / TH); T( GALV, new( -.2f, y, z ), new( .2f, y, z ), .02f, .03f, false ); } foreach ( float x in new[] { -.2f, .2f } ) T( GALV, new( x, -1.15f, 0 ), new( x, -.3f, TH - 1 ), .03f, .03f, false );
	// wheel, gearbox and tail facing south-west; stave tank on its stand
	Kp( "windpump_head", 0, 0, TH + .2f, 305, null, false ); Vector3 c = new( 0, -5f, 0 ); Kp( "water_tower_timber", c.x, c.y, 0, 0 );
	Use( "steel" ); Rod( GALV, new( .12f, 0, .35f ), new( .12f, -3.4f, .35f ), .03f ); Rod( GALV, new( .12f, -3.4f, .35f ), new( .12f, -3.55f, 4.7f ), .03f ); Rod( GALV, c + new Vector3( 1.0f, 1.0f, 2.95f ), c + new Vector3( 1.25f, 1.25f, .5f ), .03f );
	Kp( "trough_steel", c.x + 1.35f, c.y + 3.4f, 0, 90 );
	Done();
}

// ======== Farm fuel tank on a cradle, by the shed
if ( Part( "Fuel Tank", new Vector3( 91.5f, 696.5f, YARD ), 0 ) )
{
	Use( "conc" ); Box( CONC, new( -2.9f, -1f, -.2f ), new( 1.7f, 1f, .1f ) ); Kp( "tank_fuel_farm", 0, 0, .1f, 0 );
	Pl( "fire_extinguisher", -2.6f, .7f, .1f, 180 ); Pl( "oil_drum_a", 2.3f, .4f, 0, 0 ); Done();
}

// ======== Hen house with a railed run
if ( Part( "Hen House", new Vector3( 55.5f, 731.4f, YARD ), 0 ) )
{
	const float CW = 2.7f, CD = 1.9f, Z0 = .62f, ZF = 2.15f; var F = new Vector3( 0, 0, 0 ); var R = new Vector3( CW, 0, 0 ); var K = new Vector3( CW, CD, 0 ); var L = new Vector3( 0, CD, 0 ); float Rg( float s ) => ZF + (.95f - MathF.Abs( s - .95f )) * .75f;
	Win( F, Xp, 1.55f, 1.15f, .7f, .55f, .05f, "trim", PAINTW, false, 3 ); Open( F, Xp, .35f, .7f, Z0 + .05f, Z0 + .5f, .05f ); Open( R, Yp, .55f, 1.3f, Z0 + .04f, 2.1f, .05f ); Casing( F, Xp, "trim", PAINTW, .35f, .7f, Z0 + .05f, Z0 + .5f, 0, .03f, .06f, false ); Casing( R, Yp, "trim", PAINTW, .55f, 1.3f, Z0 + .04f, 2.1f, 0, .03f, .07f, false );
	Use( "red" ); Boards( PAINTW, F, Xp, CW, Z0, _ => ZF, .2f ); Boards( PAINTW, K, Xm, CW, Z0, _ => ZF, .2f ); Boards( PAINTW, R, Yp, CD, Z0, Rg, .2f ); Boards( PAINTW, L, Ym, CD, Z0, Rg, .2f );
	Use( "raw" ); foreach ( float x in new[] { .08f, CW - .08f } ) foreach ( float y in new[] { .08f, CD - .08f } ) B( WOOD, x - .06f, y - .06f, -.1f, x + .06f, y + .06f, Z0 ); for ( float y = .01f; y < CD - .05f; y += .19f ) B( WOOD, 0, y, Z0 - .05f, CW, y + .185f, Z0 + .005f ); foreach ( float z in new[] { 1.2f, 1.5f } ) B( WOOD, .04f, 1.2f + (z - 1.2f), z, CW - .04f, 1.25f + (z - 1.2f), z + .05f );
	T( WOOD, new( .525f, -1.25f, .04f ), new( .525f, .02f, Z0 + .03f ), .32f, .03f ); for ( int i = 1; i < 7; i++ ) { float q = i / 7f; B( WOOD, .38f, -1.25f + 1.27f * q - .015f, .05f + .62f * q, .67f, -1.25f + 1.27f * q + .015f, .085f + .62f * q ); }
	Use( "trim" ); foreach ( float x in new[] { 0f, CW } ) foreach ( float y in new[] { 0f, CD } ) B( PAINTW, x - (x > 0 ? .06f : .035f), y - (y > 0 ? .06f : .035f), Z0, x + (x > 0 ? .035f : .06f), y + (y > 0 ? .035f : .06f), ZF ); Use( "roof" ); Roof( SHINGLE, new Vector3[] { new( -.25f, -.25f, ZF - .19f ), new( CW + .25f, -.25f, ZF - .19f ), new( CW + .25f, .95f, ZF + .72f ), new( -.25f, .95f, ZF + .72f ) }, Xp, .06f ); Roof( SHINGLE, new Vector3[] { new( CW + .25f, CD + .25f, ZF - .19f ), new( -.25f, CD + .25f, ZF - .19f ), new( -.25f, .95f, ZF + .72f ), new( CW + .25f, .95f, ZF + .72f ) }, Xp, .06f );
	// Door leaf open, nest box on the west end
	Use( "red" ); T( PAINTW, new( CW + .04f, 1.32f, .72f ), new( CW + .74f, 1.62f, .72f ), .03f, .02f ); { var h = new Vector3( CW + .04f, 1.33f, 0 ); var d = new Vector3( .92f, .38f, 0 ); for ( int i = 0; i < 4; i++ ) { var p = h + d * (.09f + i * .18f); T( PAINTW, p.WithZ( Z0 + .06f ), p.WithZ( 2.06f ), .17f, .03f ); } } B( PAINTW, -.42f, .3f, 1f, 0, 1.6f, 1.45f ); Use( "roof" ); T( SHINGLE, new( -.24f, .22f, 1.52f ), new( -.24f, 1.68f, 1.52f ), .5f, .03f );
	// Run: slim posts, rails and mesh drawn as fine wires
	Use( "post" ); var run = new Vector3[] { new( -.5f, -.1f, 0 ), new( -.5f, -4f, 0 ), new( 5.6f, -4f, 0 ), new( 5.6f, -.1f, 0 ), new( 2.75f, -.1f, 0 ) }; for ( int i = 0; i + 1 < run.Length; i++ ) { var a = run[i]; var b = run[i + 1]; float l = (b - a).Length; int n = (int)MathF.Ceiling( l / 2 ); for ( int k = 0; k <= n; k++ ) { var p = Vector3.Lerp( a, b, (float)k / n ); T( WOOD, p - Vector3.Up * .3f, p + Vector3.Up * 1.5f, .075f, .075f ); } foreach ( float z in new[] { .1f, 1.46f } ) T( WOOD, a.WithZ( z ), b.WithZ( z ), .04f, .07f ); Use( "wire" ); for ( float z = .22f; z < 1.45f; z += .11f ) T( GALV, a.WithZ( z ), b.WithZ( z ), .004f, .006f, false ); for ( float q = .11f; q < l; q += .11f ) { var p = Vector3.Lerp( a, b, q / l ); T( GALV, p.WithZ( .12f ), p.WithZ( 1.45f ), .004f, .004f, false ); } Use( "post" ); }
	Use( "ground" ); Deck( STUBBLE, -.45f, -3.95f, 5.55f, -.1f, .02f, true ); Kp( "trough_timber", 3.4f, -2f, .02f, 6 ); Done();
}

// ======== Harlan Flats Feed and Fuel: false-front store and a two-pump canopy where the farm drive leaves Orchard Road
void Sign( string text, Vector3 at, float yaw, float size, Color c, float weight = 700 )
{
	var g = new GameObject( true, "Sign " + text ) { Parent = part }; g.WorldPosition = Wd( at ) * U; g.WorldRotation = Rotation.FromYaw( yaw + turn + 180 ); var r = g.Components.Create<TextRenderer>(); r.TextScope = new TextRendering.Scope( text, c, 96, "Roboto Slab", (int)weight ); r.Scale = size; r.HorizontalAlignment = TextRenderer.HAlignment.Center; r.VerticalAlignment = TextRenderer.VAlignment.Center;
}
if ( Part( "Feed Store", new Vector3( 101.5f, 767.5f, YARD ), -90 ) )
{
	const float SW = 11, SD = 9, FF = .3f, CH = 3.3f, EV = 3.6f, WT = .18f, PIT = .5f, TOP = 5.5f; float rz = EV + SW / 2 * PIT; var F = new Vector3( 0, 0, 0 ); var R = new Vector3( SW, 0, 0 ); var K = new Vector3( SW, SD, 0 ); var L = new Vector3( 0, SD, 0 );
	Door( F, Xp, 4.95f, 1.1f, FF, 2.35f, WT, "trim", PAINTW, true, "wooden_door_01a", false, 100, new Color( .2f, .36f, .26f ) ); Win( F, Xp, 1f, FF + .65f, 2.9f, 1.75f, WT, "trim", PAINTW, true, 5 ); Win( F, Xp, 7.1f, FF + .65f, 2.9f, 1.75f, WT, "trim", PAINTW, true, 5 );
	Win( R, Yp, 1.6f, FF + 1f, 1f, 1.35f, WT ); Win( R, Yp, 4.1f, FF + 1f, 1f, 1.35f, WT ); Win( L, Ym, 6.4f, FF + 1f, 1f, 1.35f, WT ); Win( L, Ym, 3.9f, FF + 1f, 1f, 1.35f, WT ); Door( K, Xm, 1.6f, 1.05f, FF, 2.25f, WT, "trim", PAINTW, true, "wooden_door_01b", false, 95 );
	Door( new( 6.4f, 6.62f, 0 ), Xp, 0, 1.1f, FF, 2.25f, .12f, "trim", PAINTW, false ); { ops[^1] = (new( 6.4f, 6.55f, FF ), new( 7.5f, 6.8f, FF + 2.25f )); }
	Use( "storewall" ); Clap( PAINTW, F, Xp, .3f, TOP, _ => (0, SW) ); foreach ( var (a, t) in new[] { (R, Yp), (L, Ym) } ) Clap( PAINTW, a, t, .3f, EV - .02f, _ => (0, SD) ); Clap( PAINTW, K, Xm, .3f, rz - .08f, z => z <= EV ? (0, SW) : ((z - EV) / PIT, SW - (z - EV) / PIT) );
	Quad( PAINTW, new( SW, .16f, 3 ), new( 0, .16f, 3 ), new( 0, .16f, TOP ), new( SW, .16f, TOP ) ); Quad( PAINTW, new( SW, 0, EV - .1f ), new( SW, .16f, EV - .1f ), new( SW, .16f, TOP ), new( SW, 0, TOP ) ); Quad( PAINTW, new( 0, .16f, EV - .1f ), new( 0, 0, EV - .1f ), new( 0, 0, TOP ), new( 0, .16f, TOP ) );
	Use( "trim" ); B( PAINTW, -.12f, -.16f, TOP, SW + .12f, .22f, TOP + .1f ); B( PAINTW, -.06f, -.1f, TOP - .16f, SW + .06f, .18f, TOP ); for ( float x = .2f; x < SW; x += .53f ) B( PAINTW, x - .05f, -.13f, TOP - .32f, x + .05f, .02f, TOP - .14f ); foreach ( float x in new[] { 0f, SW } ) { B( PAINTW, x - (x > 0 ? .14f : .04f), -.045f, .25f, x + (x > 0 ? .04f : .14f), .02f, TOP - .1f ); B( PAINTW, x - .04f, x > 0 ? SD - .12f : SD - .12f, .25f, x + .04f, SD + .04f, EV ); }
	Use( "conc" ); foreach ( var (a, t, l) in new[] { (F, Xp, SW), (R, Yp, SD), (K, Xm, SW), (L, Ym, SD) } ) { var n = new Vector3( t.y, -t.x, 0 ); Quad( CONC, (a + n * .03f).WithZ( -.2f ), (a + t * l + n * .03f).WithZ( -.2f ), (a + t * l + n * .03f).WithZ( .3f ), (a + n * .03f).WithZ( .3f ) ); }
	Use( "tin" ); Roof( RIB, new Vector3[] { new( -.3f, SD + .35f, EV - .15f ), new( -.3f, .16f, EV - .15f ), new( SW / 2, .16f, rz ), new( SW / 2, SD + .35f, rz ) }, Yp, .1f ); Roof( RIB, new Vector3[] { new( SW + .3f, .16f, EV - .15f ), new( SW + .3f, SD + .35f, EV - .15f ), new( SW / 2, SD + .35f, rz ), new( SW / 2, .16f, rz ) }, Yp, .1f ); T( GALV, new( SW / 2, .16f, rz + .02f ), new( SW / 2, SD + .35f, rz + .02f ), .3f, .04f );
	// Boardwalk and awning
	Use( "deck" ); for ( float x = -.02f; x < SW - .05f; x += .1575f ) B( WOOD, x, -2f, FF - .04f, x + .15f, 0, FF ); Use( "trim" ); T( PAINTW, new( 0, -1.98f, FF - .14f ), new( SW, -1.98f, FF - .14f ), .05f, .22f ); foreach ( float x in new[] { .03f, SW - .03f } ) T( PAINTW, new( x, -2f, FF - .14f ), new( x, 0, FF - .14f ), .05f, .22f ); Use( "conc" ); Box( CONC, new( 4.2f, -2.4f, -.1f ), new( 6.8f, -2f, .15f ) );
	Use( "trim" ); foreach ( float x in new[] { .12f, 3.7f, 7.3f, SW - .12f } ) { B( PAINTW, x - .06f, -1.94f, FF, x + .06f, -1.82f, 2.95f ); foreach ( int k in new[] { -1, 1 } ) if ( x + k * .5f > 0 && x + k * .5f < SW ) T( PAINTW, new( x + k * .06f, -1.88f, 2.5f ), new( x + k * .45f, -1.88f, 2.85f ), .05f, .07f ); } T( PAINTW, new( 0, -1.88f, 2.95f ), new( SW, -1.88f, 2.95f ), .1f, .16f ); foreach ( float x in new[] { .06f, 2.8f, 5.5f, 8.2f, SW - .06f } ) T( PAINTW, new( x, -2.2f, 2.98f ), new( x, 0, 3.48f ), .05f, .1f );
	Use( "tin" ); Roof( RIB, new Vector3[] { new( -.2f, -2.3f, 3.05f ), new( SW + .2f, -2.3f, 3.05f ), new( SW + .2f, 0, 3.58f ), new( -.2f, 0, 3.58f ) }, Xp, .05f );
	Use( "green" ); B( PAINTW, 1.5f, -.07f, 3.95f, 9.5f, -.02f, 4.95f ); Sign( "HARLAN FLATS", new( 5.5f, -.09f, 4.62f ), -90, .24f, new Color( .93f, .89f, .76f ) ); Sign( "FEED  ·  FUEL  ·  GROCERIES", new( 5.5f, -.09f, 4.2f ), -90, .125f, new Color( .93f, .89f, .76f ) ); Use( "trim" ); foreach ( var (x0, z0, x1, z1) in new[] { (1.45f, 3.9f, 9.55f, 3.97f), (1.45f, 4.93f, 9.55f, 5f), (1.45f, 3.97f, 1.52f, 4.93f), (9.48f, 3.97f, 9.55f, 4.93f) } ) B( PAINTW, x0, -.09f, z0, x1, -.02f, z1 );
	// Shop and stock room
	Room( WT, WT, SW - WT, 6.62f, FF, CH, "cream", PLAST, FLOORK, true, true, .95f, PLAST ); Room( WT, 6.74f, SW - WT, SD - WT, FF, CH, "white", PLAST, CONC, true );
	Use( "counter" ); Box( PAINTW, new( .9f, 3.2f, FF ), new( 1.5f, 5.6f, FF + .92f ) ); for ( float y = 3.25f; y < 5.5f; y += .575f ) { Use( "trim" ); B( PAINTW, 1.5f, y, FF + .12f, 1.52f, y + .05f, FF + .82f ); B( PAINTW, 1.5f, y + .475f, FF + .12f, 1.52f, y + .525f, FF + .82f ); B( PAINTW, 1.5f, y, FF + .77f, 1.52f, y + .525f, FF + .82f ); B( PAINTW, 1.5f, y, FF + .12f, 1.52f, y + .525f, FF + .17f ); } Use( "raw" ); B( POLISH, .84f, 3.12f, FF + .92f, 1.6f, 5.68f, FF + .97f );
	Pl( "cash_register", 1.2f, 4.1f, FF + .97f, 0 ); Pl( "kickstool", .5f, 4.4f, FF, 0 ); Pl( "wooden_crate_02", 1.25f, 5.2f, FF + .97f, 10 );
	foreach ( float y in new[] { 3.1f, 5f } ) for ( int i = 0; i < 2; i++ ) Ka( "shelf_shop_gondola:green shelf_shop_gondola shelf_shop_gondola:navy", 5.0f + i * 1.21f, y, FF, 0, 5 ); int wall = 0; foreach ( var (id, v) in new[] { ("shelf_shop_bulk", (string)null), ("shelf_shop_tins", "green"), ("shelf_shop_packets", "green") } ) Kp( id, 2.8f + wall++ * 1.02f, 6.40f, FF, 0, v ); foreach ( float y in new[] { 1.8f, 2.65f, 3.5f } ) Pl( "fridge", SW - WT - .35f, y, FF, 180, .9f ); Pl( "chestfreezer", SW - WT - .5f, 5f, FF, 180 );
	Pl( "pallet", 8.9f, 1.05f, FF, 0 ); foreach ( var (x, y, z) in new[] { (8.7f, .85f, .15f), (9.15f, .85f, .15f), (8.7f, 1.3f, .15f), (9.15f, 1.3f, .15f), (8.9f, 1.05f, .33f) } ) Pl( "flourbag", x, y, FF + z, Rr( -8, 8 ), 4f );
	Pl( "woodencrate_01", 1f, 7.6f, FF, 4 ); Pl( "cardboard_carton_01", 2.3f, 8.1f, FF, 8 ); Pl( "cardboard_box", 3.3f, 8.2f, FF, -10 ); Pl( "kitchen_shelving_01", 5.6f, 8.35f, FF, -90 ); Pl( "wooden_desk_01", 10.35f, 7.65f, FF, 180 ); Pl( "wooden_chair", 9.6f, 7.3f, FF, 0 );
	foreach ( var (x, y) in new[] { (3f, 2.6f), (8f, 2.6f), (3f, 5.3f), (8f, 5.3f) } ) Kp( "light_tube", x, y, CH, 0, null, false ); Glow( 3.2f, 3.6f, CH - .5f, 7, 1.1f, true ); Glow( 7.8f, 3.6f, CH - .5f, 7, 1.1f, true ); Glow( 5.5f, 7.8f, CH - .5f, 5, .8f, true );
	Kp( "bench_plank", 2.45f, -.5f, FF, 0, "red" ); Kp( "bin_slatted", 6.75f, -.45f, FF, 0, "green" ); Kp( "newsbox_pedestal", 4.0f, -.45f, FF, 0, "green" ); Kp( "mailbox_wall", 4.55f, 0, FF + 1.15f, 0, "green" ); Pl( "wooden_crate_01", 7.7f, -.55f, FF, 90 ); Pl( "wooden_crate_02", 8.5f, -.5f, FF, 80 ); foreach ( float x in new[] { 4.75f, 6.25f } ) Kp( "light_wall_swan", x, -.02f, 2.7f, 0, null, false );
	Done();
}
if ( Part( "Fuel Canopy", new Vector3( 93.6f, 762, YARD ), 0 ) )
{
	// Local x east, y north. Island runs north-south so vehicles pass on both sides.
	Use( "conc" ); Box( CONC, new( -5f, -4.6f, -.1f ), new( 5f, 4.6f, .075f ) ); Use( "kerb" ); Box( CONC, new( -.6f, -2.6f, 0 ), new( .6f, 2.6f, .22f ) );
	Use( "trim" ); foreach ( float y in new[] { -2.1f, 2.1f } ) { B( STEELP, -.12f, y - .12f, .22f, .12f, y + .12f, 4.3f ); B( STEELP, -.18f, y - .18f, .22f, .18f, y + .18f, .3f ); } B( STEELP, -.1f, -4.1f, 4.18f, .1f, 4.1f, 4.38f ); foreach ( float y in new[] { -4f, -2.1f, 0, 2.1f, 4f } ) B( STEELP, -3.6f, y - .06f, 4.3f, 3.6f, y + .06f, 4.46f );
	Deck( CEILM, -3.75f, -4.25f, 3.75f, 4.25f, 4.45f, false ); foreach ( var (x0, y0, x1, y1) in new[] { (-3.8f, -4.3f, 3.8f, -4.24f), (-3.8f, 4.24f, 3.8f, 4.3f), (-3.8f, -4.24f, -3.74f, 4.24f), (3.74f, -4.24f, 3.8f, 4.24f) } ) B( STEELP, x0, y0, 4.36f, x1, y1, 4.92f ); Deck( GALV, -3.8f, -4.3f, 3.8f, 4.3f, 4.9f, true );
	Use( "green" ); foreach ( var (x0, y0, x1, y1) in new[] { (-3.82f, -4.32f, 3.82f, -4.3f), (-3.82f, 4.3f, 3.82f, 4.32f), (-3.82f, -4.3f, -3.8f, 4.3f), (3.8f, -4.3f, 3.82f, 4.3f) } ) B( STEELP, x0, y0, 4.42f, x1, y1, 4.6f );
	Sign( "HARLAN FUEL", new( 0, 4.33f, 4.75f ), 90, .15f, new Color( .1f, .24f, .15f ) ); Sign( "HARLAN FUEL", new( -3.83f, 0, 4.75f ), 180, .15f, new Color( .1f, .24f, .15f ) ); Sign( "HARLAN FUEL", new( 0, -4.33f, 4.75f ), -90, .15f, new Color( .1f, .24f, .15f ) );
	foreach ( float y in new[] { -1f, 1f } )
	{
		Kp( "fuel_pump", 0, y, .22f, 90 ); foreach ( int k in new[] { -1, 1 } ) { Sign( "REGULAR", new( k * .268f, y, 2.07f ), k > 0 ? 0 : 180, .055f, new Color( .93f, .9f, .8f ) ); Sign( "3.49", new( k * .256f, y, 1.68f ), k > 0 ? 0 : 180, .085f, new Color( .9f, .75f, .3f ) ); }
	}
	Pl( "fire_extinguisher", 0, -2.33f, .75f, 90 ); Kp( "bin_hooded", 0, 2.42f, .22f, 0 ); foreach ( float y in new[] { -2.5f, 2.5f } ) foreach ( float x in new[] { -2f, 2f } ) { Kp( "light_tube", x, y, 4.45f, 90, "grey", false ); } Glow( 0, 0, 3.9f, 8, 1, true );
	Done();
}
// ======== Vegetable plot, washing line, road sign, pole line, vehicles
if ( Part( "Garden", new Vector3( 40, 742, YARD ), 0 ) )
{
	for ( int b = 0; b < 4; b++ ) { float y = b * 2.6f; Use( "raw" ); foreach ( var (x0, y0, x1, y1) in new[] { (0f, y, 7f, y + .05f), (0, y + 1.35f, 7f, y + 1.4f), (0, y + .05f, .05f, y + 1.35f), (6.95f, y + .05f, 7f, y + 1.35f) } ) B( WOOD, x0, y0, -.05f, x1, y1, .24f ); Use( "soil" ); Deck( SOIL, .05f, y + .05f, 6.95f, y + 1.35f, .19f, true ); Use( "veg" ); for ( float r = .3f; r < 1.3f; r += .38f ) for ( float x = .3f; x < 6.8f; x += b % 2 == 0 ? .3f : .45f ) for ( int c = 0; c < 2; c++ ) { var g = clumps[2 + rng.Next( 3 )]; float a = R01() * 3.14f, w = b % 2 == 0 ? .16f : .24f; var d = new Vector3( MathF.Cos( a ), MathF.Sin( a ), 0 ) * w; var o = new Vector3( x, y + r, .17f ); var u = Vector3.Up * Rr( .22f, .38f ); Face( "grass", new[] { o - d, o + d, o + d + u, o - d + u }, new Vector2[] { new( g.u0, g.v1 ), new( g.u1, g.v1 ), new( g.u1, g.v0 ), new( g.u0, g.v0 ) } ); } }
	Kp( "bean_canes", 3.5f, 5.88f, .19f, 0 ); Kp( "yard_scarecrow", 8.4f, 6.6f, 0, 200 ); Kp( "bird_bath", 9.8f, 1.2f, 0, 0, "sand" );
	Kp( "wheelbarrow_garden", 8.2f, 3.2f, 0, 160 ); PlR( "rake01", 7.12f, 7.9f, .7f, Rotation.From( 0, 0, 0 ) ); Pl( "water_drum_01", -.6f, 9.6f, 0, 0 ); Done();
}
if ( Part( "Poles", default, 0 ) )
{
	float RoadY( float x ) { var l = new (float x, float y)[] { (-169, 762), (-130, 773), (-101, 781), (-72, 788), (-43, 792), (-13, 795), (27, 797), (67, 799), (80, 800) }; for ( int i = 0; i + 1 < l.Length; i++ ) if ( x <= l[i + 1].x ) return l[i].y + (l[i + 1].y - l[i].y) * (x - l[i].x) / (l[i + 1].x - l[i].x); return 800; }
	var line = new List<Vector3>(); foreach ( float x in new[] { -160f, -124f, -88f, -52f, -16f, 20f, 48f, 74f } ) { float y = RoadY( x ) - 8.4f; line.Add( Gp( x, y ) ); }
	var farm = new[] { line[^1], Gp( 76.5f, 759 ), Gp( 80, 741.5f ) };
	void Pole( Vector3 p, Vector3 along, bool cross ) { Pl( "telegraph_pole", p.x, p.y, p.z - .3f, MathF.Atan2( along.y, along.x ) * 57.3f ); var s = new Vector3( -along.y, along.x, 0 ).Normal; if ( !cross ) return; Use( "post" ); T( WOOD, p + s * 1.05f + Vector3.Up * 7.2f + along.Normal * .16f, p - s * 1.05f + Vector3.Up * 7.2f + along.Normal * .16f, .1f, .12f ); foreach ( int k in new[] { -1, 1 } ) T( WOOD, p + s * (k * .7f) + Vector3.Up * 7.18f + along.Normal * .16f, p + Vector3.Up * 6.6f + along.Normal * .14f, .03f, .05f ); Use( "cans" ); foreach ( float k in new[] { -.95f, -.45f, .45f, .95f } ) Lathe( GALV, p + s * k + along.Normal * .16f + Vector3.Up * 7.26f, new[] { (.025f, 0f), (.05f, .04f), (.045f, .08f), (.055f, .1f), (0f, .15f) }, 8, .5f ); }
	void Wire( Vector3 a, Vector3 b, float sag ) { Use( "cable" ); int n = 10; Vector3 P( int i ) { float q = (float)i / n; return Vector3.Lerp( a, b, q ) - Vector3.Up * (4 * sag * q * (1 - q)); } for ( int i = 0; i < n; i++ ) Extrude( RUBBER, new Vector2[] { new( -.011f, -.008f ), new( .011f, -.008f ), new( 0, .012f ) }, P( i ), P( i + 1 ), Vector3.Up ); }
	Vector3 Dir( Vector3[] l, int i ) => (l[Math.Min( l.Length - 1, i + 1 )] - l[Math.Max( 0, i - 1 )]).WithZ( 0 ).Normal; Vector3 Tip( Vector3[] l, int i, float k ) { var d = Dir( l, i ); return l[i] + new Vector3( -d.y, d.x, 0 ) * k + d * .16f + Vector3.Up * 7.38f; }
	foreach ( var l in new[] { line.ToArray(), farm } ) for ( int i = 0; i < l.Length; i++ ) { if ( l == farm && i == 0 ) continue; Pole( l[i], Dir( l, i ), true ); }
	var ln = line.ToArray(); for ( int i = 0; i + 1 < ln.Length; i++ ) foreach ( float k in new[] { -.95f, -.45f, .45f, .95f } ) Wire( Tip( ln, i, k ), Tip( ln, i + 1, k ), .55f );
	foreach ( float k in new[] { -.45f, .45f } ) { Wire( ln[^1] + new Vector3( k * 1.2f, -.1f, 7.3f ), Tip( farm, 1, k ), .4f ); Wire( Tip( farm, 1, k ), Tip( farm, 2, k ), .3f ); }
	Wire( Tip( farm, 1, .45f ), new( 63, 752.2f, 102.6f ), .3f ); Wire( Tip( farm, 2, -.45f ), new( 99.9f, 736.5f, 101.3f ), .35f ); Wire( Tip( farm, 1, -.45f ), new( 101.4f, 758.3f, 101.6f ), .5f ); Done();
}
if ( Part( "Roadside", default, 0 ) )
{
	// Board sign at the junction, readable from both directions on Orchard Road, and a mailbox
	Vector3 b = Gp( 90.6f, 789.5f ); float h = b.z; Kp( "signboard_farm", b.x, b.y, b.z, 90 );
	foreach ( int k in new[] { -1, 1 } ) { float yw = k > 0 ? 0 : 180; Sign( "HARLAN FLATS", b + new Vector3( k * .05f, 0, 2.82f ), yw, .18f, new Color( .93f, .89f, .76f ) ); Sign( "FEED & FUEL", b + new Vector3( k * .05f, 0, 2.4f ), yw, .2f, new Color( .93f, .89f, .76f ) ); Sign( "OPEN 7 - 7", b + new Vector3( k * .05f, 0, 2.0f ), yw, .13f, new Color( .9f, .75f, .3f ) ); }
	Pl( "vista_flatbed", 95.6f, 743.6f, YARD + .02f, 0 ); Pl( "vista_pickup", 87.4f, 751.8f, YARD - .02f, 262, 1, true, new Color( .5f, .62f, .6f ) );
	var c = Wd( new Vector3( 87.4f, 751.8f, YARD + .9f ) ) * U; foreach ( var (at, size) in new[] { (c, new Vector3( 2, 5.4f, 1.3f )), (Wd( new Vector3( 91.2f, 743.6f, YARD + .75f ) ) * U, new Vector3( 9.6f, 2.4f, .75f )) } ) { var g = new GameObject( true, "Vehicle collision" ) { Parent = part }; g.Tags.Add( "world" ); g.WorldPosition = at; var k = g.Components.Create<BoxCollider>(); k.Static = true; k.Scale = size * U; }
	Kp( "picnic_long", 75.3f, 743f, YARD, 25 ); Kp( "grill_kettle", 73.2f, 741.4f, YARD, 200 ); Kp( "mailbox_arched", 80.4f, 756.2f, YARD, 90 ); Kp( "mailbox_gable", 88.3f, 794.6f, Ground( 88.3f, 794.6f ), 180 );
	Kp( "hay_bale_stack", 96.5f, 733.2f, YARD, 12 ); foreach ( var (x, y) in new[] { (98.3f, 734.0f), (98.9f, 733.4f) } ) Kp( "milk_churn", x, y, YARD, x * 90, x > 98.5f ? "grey" : null ); Kp( "trough_steel", 130.4f, 742.6f, Ground( 130.4f, 742.6f ) - .02f, 20 ); Kp( "trough_stone", -92f, 733f, Ground( -92, 733 ) - .04f, 40, "sand" ); Done();
}
// ---- FitAll (the same text in every area script): sets hanging lights on the ceiling above them, wall pieces on the wall behind them, and turns open door leaves clear of
// what they stand in. It measures with rays, so it works for every place in the script. Lamps (the light itself) stay where they are. Returns what it did.
string FitAll( string faRoot )
{
	int faLights = 0, faWall = 0, faDoors = 0; var faTop = scene.Children.FirstOrDefault( g => g.Name == faRoot ); if ( faTop is null ) return "no root " + faRoot;
	SceneTraceResult FaRay( Vector3 a, Vector3 b, GameObject not ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( not ).UseRenderMeshes( true ).Run();
	Model FaKit( string id ) { var path = $"models/ironvale_kit/{id}.vmdl"; if ( Editor.AssetSystem.FindByPath( path ) is null ) return null; var m = Model.Load( path ); return m is null || m.IsError ? null : m; }
	var faHung = new Dictionary<string, string> { ["light_tube"] = "light_tube_hung", ["light_schoolhouse"] = "light_globe", ["light_flush"] = "light_dome", ["light_flush_drum"] = "light_drum" };
	string[] faNot = { "light_wall", "light_post", "light_table", "light_floor", "light_pier", "light_path", "light_festoon", "light_downlight" }, faOnWall = { "light_wall", "lantern_box", "lantern_barn", "lantern_cylinder", "extinguisher_wall", "mailbox_wall", "hose_reel", "clock_facade" }, faBackX = { "hand_dryer", "consumer_unit", "electrical_meter", "electrical_industrial_panel" };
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
		bool onWall = kit && faOnWall.Any( id.StartsWith ), backX = !kit && faBackX.Any( id.StartsWith ), bottle = !kit && id == "fire_extinguisher"; if ( !onWall && !backX && !bottle ) continue;
		var back = onWall ? g.WorldRotation.Left : bottle ? g.WorldRotation.Forward : g.WorldRotation.Backward; var mid = p + Vector3.Up * r.Model.Bounds.Center.z * g.WorldScale.z - back * 1.5f; var w = FaRay( mid, mid + back * 16, g ); if ( !w.Hit || MathF.Abs( w.Normal.z ) > .5f ) continue; float off = w.Distance - 1.5f - (bottle ? r.Model.Bounds.Maxs.x * g.WorldScale.x : 0); if ( off < .8f ) continue;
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
string fitted = FitAll( "Harlan Flats" );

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
string opened = SecretCuts( "Harlan Flats" );
return new { opened, fitted, faceTotal, lampCount, doorCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
