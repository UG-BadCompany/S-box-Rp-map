// Harbour Town: hotel, arcade, chip shop, ices, surf shop, rescue station, town hall, surgery, cottages, promenade and Strand Street. Run: python sb.py cs lib.cs harbour2.cs
// The helpers down to the marker are a copy of those in harbour.cs and village.cs. Every part is written in local metres (front faces -y, south) and moved by Part( origin ).
// YARD is the local zero: street +.04, paving and floors +.14 (so front doors have no lip under the door head).
const float YARD = 14.06f;
const string PAINTW = "wood_trim_painted", WOOD = "wood_trim_weathered_blend_01", DARK = "wood_trim_weathered_blend_02", POLISH = "materials/sbox/trimsheets/wood/wood_trim_polished.vmat", GLASS = "materials/sbox/glass/glass_a.vmat",
	SHINGLE = "roof_tile_a", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", GALV = "metal_trim_galvanized", STEELP = "metal_trim_painted_01", CONC = "materials/sbox/wall/concrete_rough_a.vmat",
	PLAST = "plasterbark", CEILM = "materials/sbox/ceiling/ceiling_plaster_01.vmat", BRICK = "wall_brick_b", FLOORW = "woodenflooringa", FLOORK = "materials/sbox/floor/wooden_flooring_b.vmat", TILEB = "materials/sbox/floor/tile_a.vmat", TILEW = "materials/sbox/wall/tile_a.vmat", TILEC = "floor_pavement_tile_a", WTILE = "floortilec",
	GRAVEL = "floor_gravel_sand_a", VERGE = "decal_trim_dirt_b", RUGM = "wallpaperpatternc", RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", STONE = "stone_brick_tile_01", ASPH = "floor_asphalt_b";
const string STUC = "plasterbark", CLAY = "clay", PAVER = "floor_pavement_tile_a", LAVA = "cliff_rock_a", NEON = "materials/sbox/fx/light_100.vmat", PALE = "materials/sbox/wall/concrete_painted_a.vmat", SAND = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( PAINTW, WOOD, DARK, POLISH, GLASS, SHINGLE, RIB, GALV, STEELP, CONC, PLAST, CEILM, BRICK, FLOORW, FLOORK, TILEB, TILEW, WTILE, GRAVEL, VERGE, RUGM, RUBBER, STONE, ASPH, "wood_trim_03" );
repeat[CONC] = 3.2f; repeat[FLOORW] = 2.6f; repeat[FLOORK] = 2.6f; repeat[GRAVEL] = 3; repeat[PLAST] = 1.5f; repeat[TILEW] = 2.4f; repeat[WTILE] = 1.2f; repeat[ASPH] = 4;
string Sb( string p ) => string.Join( ' ', p.Split( ' ' ).Select( q => "models/sbox/" + q + "/" + q[(q.LastIndexOf( '/' ) + 1)..] + ".vmdl" ) );
await Models( "old_cooker fridge wardrobe01 cabinet_a3 bed_frame_01 chestfreezer microwave coffeetablea bench_table_01 wooden_crate_01 wooden_crate_02 water_drum_01 wooden_door_01a wooden_door_01b wooden_door_01d lantern pendant_light toolchest street_lamp_short largesaucepan toaster cardboard_box blackbin wheelbarrow "
	+ Sb( "home/sofa home/upholstered_armchair home/tv home/wooden_chair home/wooden_table_02 home/wooden_table_03 home/wooden_table_01 home/picture_frame_01 home/picture_frame_02 home/bentwood_chair shop/cash_register shop/kickstool bathroom/toilet_a park/timber_park_bench industrial/wall_light" )
	+ " models/sbox/bathroom/sink/sink_01.vmdl models/sbox/kitchen/kitchen_shelving/kitchen_shelving_01.vmdl models/sbox/warehouse/oil_drums/oil_drum_a.vmdl models/sbox/warehouse/woodencrates/woodencrate_01.vmdl models/sbox/street/book_01/books_03.vmdl models/sbox/vehicles/wheels/car_tyre/tyre.vmdl models/sbox/warehouse/wooden_pallet/pallet.vmdl models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl models/sbox/kitchen/packaged_food/can_long.vmdl models/sbox/kitchen/cola_can/cola_can.vmdl cereal_closed" );
var wells = new List<Vector2>();   // empty tree wells, returned at the end for whoever plants the palms
string M( string tail ) => modelCache.Keys.First( k => k == tail || k.EndsWith( "/" + tail + ".vmdl" ) );

// A one-line .build/harbour2_only.txt rebuilds just the named parts (names separated by |) while iterating.
var onlyFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/harbour2_only.txt" );
var only = System.IO.File.Exists( onlyFile ) ? System.IO.File.ReadAllText( onlyFile ).Trim().Split( '|', StringSplitOptions.RemoveEmptyEntries ) : Array.Empty<string>();
var root = only.Length > 0 ? scene.GetAllObjects( true ).First( g => g.Name == "Harbour Town" && g.Parent == scene ) : Root( "Harbour Town" );
var ops = new List<(Vector3 lo, Vector3 hi)>();
var rng = new Random( 941 ); float R01() => (float)rng.NextDouble(); float Rr( float a, float b ) => a + (b - a) * R01();
Vector3 org = default; float turn = 0; GameObject part = null; int lampCount = 0;
var bufs = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadow)>();
void Style( string key, float r, float g, float b, bool solid = true, float smooth = 0, bool shadow = true ) => styles[key] = (new Color( r, g, b ), solid, smooth, shadow);
void Use( string key ) { key = key switch { "whitef" or "whitewash" => "white", "black" or "iron" => "dark", "chrome" => "steel", "inkr" => "redpaint", "inkn" => "navy", "tileblue" => "seablue", _ => key }; if ( !styles.ContainsKey( key ) ) throw new Exception( "style " + key ); if ( !bufs.TryGetValue( key, out var l ) ) bufs[key] = l = new(); faces = l; }
Vector3 Wd( Vector3 l ) { float a = turn * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return new Vector3( org.x + l.x * c - l.y * s, org.y + l.x * s + l.y * c, org.z + l.z ); }
bool Part( string name, Vector3 origin, float yaw )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( only.Length > 0 && !only.Contains( name ) ) return false;
	foreach ( var g in root.Children.Where( g => g.Name == name ).ToArray() ) g.DestroyImmediate();
	part = new GameObject( true, name ) { Parent = root }; part.Tags.Add( "world" ); org = origin; turn = yaw; bufs.Clear(); ops.Clear(); return true;
}
var pools = new Dictionary<(string pool, string key), List<(string m, Vector3[] p, Vector2[] uv)>>();
void Done()
{
	var pool = only.Length > 0 ? null : part.Name switch { "Cottage 1" or "Cottage 2" or "Cottage 3" => "Cottages west", "Cottage 4" or "Cottage 5" or "Cottage 6" => "Cottages east", "Burger Stand" or "Shave Ice" or "Surf Shop" => "Shops east", "Rescue Station" or "Town Hall" or "Surgery" => "Civic row", _ => null };
	foreach ( var (key, list) in bufs.ToArray() )
	{
		if ( pool is not null && list.Count < 200 ) { if ( !pools.TryGetValue( (pool, key), out var q ) ) pools[(pool, key)] = q = new(); q.AddRange( list.Select( f => (f.m, f.p.Select( Wd ).ToArray(), f.uv) ) ); continue; }
		var s = styles[key]; for ( int i = 0; i < list.Count; i += 4500 )
		{
			faces = list.Skip( i ).Take( 4500 ).Select( f => (f.m, f.p.Select( Wd ).ToArray(), f.uv) ).ToList();
			Flush( part.Name + " " + key, part, s.solid, s.smooth, s.tint, s.shadow );
		}
	}
	bufs.Clear();
}
// Small meshes of neighbouring houses share one object per colour; written at the end of a full run.
void Pools()
{
	foreach ( var g in pools.GroupBy( q => q.Key.pool ) ) { var o = new GameObject( true, g.Key + " fittings" ) { Parent = root }; o.Tags.Add( "world" ); foreach ( var (k, l) in g ) { var s = styles[k.key]; faces = l; Flush( g.Key + " " + k.key, o, s.solid, s.smooth, s.tint, s.shadow ); } }
	pools.Clear();
}
// Kit models (docs/KIT_GUIDE.md) in the part's own frame; their front is -y at yaw 0.
GameObject Kt( string id, float x, float y, float z, float yaw = 0, string ver = null, bool solid = true ) => KitPut( id, Wd( v3( x, y, z ) ), yaw + turn, part, ver, 1, null, solid );
GameObject Ka( string choices, float x, float y, float z, float yaw = 0, float near = 16, bool solid = true ) => KitAny( choices, Wd( v3( x, y, z ) ), yaw + turn, part, near, solid );
void Bench( float x, float y, float z, float yaw ) => Ka( "bench_park_cast:white bench_plank:foam bench_curved:pale bench_park_cast bench_plank bench_plank:grey", x, y, z, yaw + 90, 30 );
void Bin( float x, float y, float z ) => Ka( "bin_slatted:white bin_square:white bin_slatted bin_hooded:navy", x, y, z, 180, 40 );
void Hang( float x, float y, float z ) => Ka( part.Name switch { "Hotel" => "light_schoolhouse light_schoolhouse:white", "Town Hall" => "light_schoolhouse:black", "Shave Ice" => "light_dome_s:white", "Surf Shop" => "light_rattan_m:white", _ => "light_rattan_s:white light_schoolhouse:white light_flush:white light_dome_s:navy" }, x, y, z, 0, 9, false );
void LeanBack( GameObject g, float yaw, float deg ) { var q = Rotation.FromYaw( yaw + turn ); float a = deg * MathF.PI / 180; g.WorldRotation = Rotation.LookAt( q.Forward, Vector3.Up * MathF.Cos( a ) + q.Left * MathF.Sin( a ) ); }
GameObject Pl( string id, float x, float y, float z, float yaw, float scale = 1, bool solid = true, Color? tint = null ) => Put( M( id ), Wd( new Vector3( x, y, z ) ), yaw + turn, part, scale, null, solid, tint );
GameObject PlR( string id, float x, float y, float z, Rotation rot, float scale = 1, bool solid = true ) => Put( M( id ), Wd( new Vector3( x, y, z ) ), 0, part, scale, Rotation.FromYaw( turn ) * rot, solid );
void Glow( float x, float y, float z, float radius, float power = 1, bool cool = false ) { Lamp( Wd( new Vector3( x, y, z ) ), radius, (cool ? new Color( .92f, .96f, 1f ) : new Color( 1f, .84f, .62f )) * power, part ); lampCount++; }

// ---- Timber: a squared member with the grain along its length. w is horizontal, h vertical (on posts: w along y, h along x).
void T( string m, Vector3 a, Vector3 b, float w, float h, bool caps = true )
{
	if ( m == CLAY ) { Rod( PAVER, a, b, .12f, 8 ); return; } var f = (b - a).Normal; var up = MathF.Abs( f.z ) > .95f ? Vector3.Forward : Vector3.Up; var r = Vector3.Cross( f, up ).Normal; var u = Vector3.Cross( r, f ).Normal; float len = (b - a).Length, S = 2.2f, u0 = R01(); bool sheet = m.Contains( "trim" );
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
	if ( m == CLAY ) { ClayRoof( top, eave, thick ); return; } var nrm = Vector3.Cross( top[1] - top[0], top[2] - top[0] ).Normal; var down = Vector3.Cross( nrm, eave ).Normal; if ( down.z > 0 ) down = -down; float r = repeat.GetValueOrDefault( m, 3.2512f ); var drop = Vector3.Up * thick;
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
// Casement window set back in the wall. Look( ... ) sets the style for the windows that follow: frame style, reveal style, arch rise, timber lintel, outside casing.
string wf = "whitef", wrev = "stucco"; float wrise = 0; bool wlint = false, wcase = false; void Look( string frame, string reveal, float rise = 0, bool lintel = false, bool casing = false ) { wf = frame; wrev = reveal; wrise = rise; wlint = lintel; wcase = casing; }
void Win( Vector3 a, Vector3 t, float s0, float z0, float w, float h, float wall = .2f, string trim = "trim", string m = PAINTW, bool inside = true, int cols = 2 )
{
	float s1 = s0 + w, z1 = z0 + h, e = .055f, d0 = -.12f, d1 = -.07f; var n = new Vector3( t.y, -t.x, 0 ); Vector3 P( float s, float z, float d ) => (a + t * s + n * d).WithZ( z ); Open( a, t, s0, s1, z0, z1, wall ); Use( wrev );
	Quad( PLAST, P( s0, z0, .001f ), P( s0, z0, -wall ), P( s0, z1, -wall ), P( s0, z1, .001f ) ); Quad( PLAST, P( s1, z0, -wall ), P( s1, z0, .001f ), P( s1, z1, .001f ), P( s1, z1, -wall ) ); Quad( PLAST, P( s0, z0, .001f ), P( s1, z0, .001f ), P( s1, z0, -wall ), P( s0, z0, -wall ) ); Quad( PLAST, P( s1, z1, .001f ), P( s0, z1, .001f ), P( s0, z1, -wall ), P( s1, z1, -wall ) );
	Use( wf ); Bx( a, t, m, s0, s0 + e, z0, z1, d0, d1 ); Bx( a, t, m, s1 - e, s1, z0, z1, d0, d1 ); Bx( a, t, m, s0 + e, s1 - e, z0, z0 + e, d0, d1 ); Bx( a, t, m, s0 + e, s1 - e, z1 - e, z1, d0, d1 ); int c = w < 1 ? 1 : Math.Min( cols, 3 ); for ( int i = 1; i < c; i++ ) { float x = s0 + w * i / c; Bx( a, t, m, x - .03f, x + .03f, z0 + e, z1 - e, d0, d1 ); } if ( h > 1.6f ) { float z = z0 + h * .7f; Bx( a, t, m, s0 + e, s1 - e, z - .02f, z + .02f, d0 + .01f, d1 - .01f ); }
	if ( wrise > 0 ) Arcs( a, t, wrev, PLAST, s0, s1, z1, MathF.Min( wrise, w / 2 ), 0, -wall, 6 ); Use( "white" ); Bx( a, t, PAINTW, s0 - .1f, s1 + .1f, z0 - .07f, z0, -.02f, .07f ); if ( wlint ) { Use( "lanai" ); Bx( a, t, WOOD, s0 - .16f, s1 + .16f, z1, z1 + .17f, -.02f, .045f ); } if ( wcase ) Casing( a, t, "trim", PAINTW, s0, s1, z0, z1, 0, .045f, .09f, false ); Pane( a, t, s0 + e, s1 - e, z0 + e, z1 - e, -.095f );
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


// Made bed: quilt with turned-down sheet and two pillows on a plain mattress whose head end is at c, running along dir.
Style( "quilt", .42f, .5f, .62f ); Style( "quilt2", .6f, .34f, .28f );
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
			float u0 = i * 1.6f / 3, u1 = j * 1.6f / 3; void Edge( Vector3 p, Vector3 q, Vector3 r, Vector3 s ) { var f = new[] { p, q, r, s }; var uv = new Vector2[] { new( u0, .02f ), new( u1, .02f ), new( u1, .97f ), new( u0, .97f ) }; if ( Vector3.Cross( q - p, r - p ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
			Edge( P( i, b0 + fade ), P( j, b1 + fade ), P( j, b1 - .02f ), P( i, b0 - .02f ) ); Edge( P( i, a0 - fade ), P( j, a1 - fade ), P( j, a1 + .02f ), P( i, a0 + .02f ) );
		}
		foreach ( var (on, i, sg) in new[] { (capStart, 0, -1f), (capEnd, l.Count - 1, 1f) } ) if ( on ) { var e = new Vector3( dir[i].x, dir[i].y, 0 ) * (sg * fade); var p = P( i, c - h - .2f ); var q = P( i, c + h + .2f ); float w = h * 2 / 3; var f = new[] { p, q, q + e, p + e }; var uv = new Vector2[] { new( 0, .97f ), new( w, .97f ), new( w, .02f ), new( 0, .02f ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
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
	float r = heading * MathF.PI / 180; var d = new Vector3( MathF.Cos( r ), MathF.Sin( r ), 0 ); var o = Gp( a.x, a.y, .12f ); Use( "fence" ); T( WOOD, o - Vector3.Up * .5f, o + Vector3.Up * 1.45f, .18f, .18f ); var q = o + d * .16f; foreach ( float z in new[] { .06f, .28f, .5f, .74f, 1.04f } ) T( WOOD, q + Vector3.Up * z, q + d * w + Vector3.Up * z, .035f, z > 1 ? .1f : .08f );
	foreach ( float k in new[] { 0f, w } ) T( WOOD, q + d * k, q + d * k + Vector3.Up * 1.1f, .07f, .07f ); T( WOOD, q + new Vector3( -d.y, d.x, 0 ) * .03f + Vector3.Up * .1f, q + d * w * .97f + new Vector3( -d.y, d.x, 0 ) * .03f + Vector3.Up * 1f, .03f, .08f ); Use( "steel" ); foreach ( float z in new[] { .2f, .95f } ) B( GALV, MathF.Min( o.x, q.x ) - .02f, MathF.Min( o.y, q.y ) - .02f, o.z + z, MathF.Max( o.x, q.x ) + .02f, MathF.Max( o.y, q.y ) + .02f, o.z + z + .05f );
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
Style( "verge", 1, 1, 1, false, 0, false ); Style( "way", .92f, .9f, .86f, true, 0, false ); Style( "fence", .78f, .76f, .72f ); Style( "post", .7f, .68f, .64f ); Style( "soil", .82f, .7f, .6f, true, 30, false ); Style( "tilth", .95f, .85f, .7f, true, 30, false ); Style( "wheat", .95f, 1f, .5f, false, 0, false ); Style( "veg", .8f, 1f, .55f, false, 0, false ); Style( "orange", .7f, .16f, .08f ); Style( "cans", .75f, .75f, .72f, true, 40 );
Vector2 V2( float x, float y ) => new( x, y );

void Sign( string text, Vector3 at, float yaw, float size, Color c, float weight = 700 )
{
	var g = new GameObject( true, "Sign " + text ) { Parent = part }; g.WorldPosition = Wd( at ) * U; g.WorldRotation = Rotation.FromYaw( yaw + turn + 180 ); var r = g.Components.Create<TextRenderer>(); r.TextScope = new TextRendering.Scope( text, c, 96, "Roboto Slab", (int)weight ); r.Scale = size; r.HorizontalAlignment = TextRenderer.HAlignment.Center; r.VerticalAlignment = TextRenderer.VAlignment.Center;
}

// ---- Village additions to the helpers
Style( "bluewall", .42f, .5f, .55f, true, 0, false ); Style( "ochre", .62f, .47f, .27f, true, 0, false ); Style( "hallwall", .5f, .54f, .43f, true, 0, false ); Style( "chapel", .62f, .62f, .59f, true, 0, false ); Style( "slate", .6f, .62f, .66f ); Style( "bronze", .5f, .36f, .16f, true, 40 ); Style( "seat", .55f, .1f, .08f ); Style( "cushion", .55f, .1f, .08f, true, 50 ); Style( "chrome", .85f, .87f, .9f, true, 40 ); Style( "stone", .75f, .74f, .7f ); Style( "navy", .13f, .19f, .3f ); Style( "brickred", .8f, .62f, .55f );
Func<float, (float, float)> Full( float l ) => _ => (0, l); Func<float, (float, float)> Gab( float l, float e, float p ) => z => z <= e ? (0, l) : ((z - e) / p, l - (z - e) / p);
Vector3[] Up3( params Vector3[] p ) => Vector3.Cross( p[1] - p[0], p[2] - p[0] ).z > 0 ? p : p.Reverse().ToArray();
void Corner( string m, float x, float y, float sx, float sy, float z0, float z1, float w = .13f ) { Use( "trim" ); B( m, MathF.Min( x + sx * .036f, x - sx * w ), MathF.Min( y, y + sy * .037f ), z0, MathF.Max( x + sx * .036f, x - sx * w ), MathF.Max( y, y + sy * .037f ), z1 ); B( m, MathF.Min( x, x + sx * .037f ), MathF.Min( y, y - sy * w ), z0, MathF.Max( x, x + sx * .037f ), MathF.Max( y, y - sy * w ), z1 ); }
void Plinth( string style, string m, float z0, float z1, params (Vector3 a, Vector3 t, float l)[] walls ) { Use( style ); foreach ( var (a, t, l) in walls ) { var n = new Vector3( t.y, -t.x, 0 ); foreach ( var h in Holes( a, t ).Where( h => h.z0 < z1 - .02f && h.z0 > z0 + .05f && h.s1 - h.s0 < 3 ) ) { var u = a + t * h.s0 + n * .029f; var v = a + t * h.s1 + n * .029f; Quad( m, u.WithZ( z0 ), v.WithZ( z0 ), v.WithZ( h.z0 ), u.WithZ( h.z0 ) ); Quad( m, u.WithZ( h.z0 ), v.WithZ( h.z0 ), (v - n * .24f).WithZ( h.z0 + .002f ), (u - n * .24f).WithZ( h.z0 + .002f ) ); } foreach ( var (p, q) in Cut( -.03f, l + .03f, Holes( a, t ).Where( h => h.z0 < z1 - .02f ).Select( h => (h.s0, h.s1) ) ) ) { var u = a + t * p + n * .029f; var v = a + t * q + n * .029f; Quad( m, u.WithZ( z0 ), v.WithZ( z0 ), v.WithZ( z1 ), u.WithZ( z1 ) ); Quad( m, u.WithZ( z1 ), v.WithZ( z1 ), (v - n * .04f).WithZ( z1 ), (u - n * .04f).WithZ( z1 ) ); } } }
void Steps( float x0, float x1, float y, float top, int n, float going = .3f ) { Use( "conc" ); for ( int k = 0; k < n; k++ ) Box( CONC, new( x0, y - going * (n - k), -.15f ), new( x1, y - going * (n - k - 1), top * (k + 1) / (n + 1) ) ); }
// Gable roof with its ridge along y, barge boards on both ends
void Gable( string m, float x0, float x1, float y0, float y1, float eave, float pitch, float over, string style = "roof", float thick = .12f, string under = PAINTW )
{
	float c = (x0 + x1) / 2, r = eave + (x1 - x0) / 2 * pitch, e = eave - over * pitch; Use( style ); Roof( m, Up3( new( x0 - over, y1, e ), new( x0 - over, y0, e ), new( c, y0, r ), new( c, y1, r ) ), Yp, thick, under ); Roof( m, Up3( new( x1 + over, y0, e ), new( x1 + over, y1, e ), new( c, y1, r ), new( c, y0, r ) ), Yp, thick, under ); T( m == RIB ? GALV : m, new( c, y0, r + .02f ), new( c, y1, r + .02f ), .26f, .06f );
	Use( "trim" ); foreach ( float y in new[] { y0 + .02f, y1 - .02f } ) foreach ( int k in new[] { -1, 1 } ) T( PAINTW, new( c + k * ((x1 - x0) / 2 + over), y, e - thick ), new( c, y, r - thick ), .036f, .19f );
}
void Strip( float x, float y, float z, bool alongY = true ) => PlR( "industrial_strip_light", x, y, z, Rotation.FromYaw( alongY ? 90 : 0 ), 1, false );
// Panelled counter: front on the line a,t with the body behind it
void Counter( Vector3 a, Vector3 t, float len, float depth, float h, string style, string top, float z, float unit = .6f )
{
	Use( style ); Bx( a, t, PAINTW, 0, len, z + .1f, z + h - .04f, -depth, 0 ); int c = Math.Max( 1, (int)MathF.Round( len / unit ) ); for ( int i = 0; i < c; i++ ) { float p = len * i / c + .02f, q = len * (i + 1) / c - .02f; Bx( a, t, PAINTW, p, q, z + .14f, z + .2f, 0, .02f ); Bx( a, t, PAINTW, p, q, z + h - .13f, z + h - .07f, 0, .02f ); Bx( a, t, PAINTW, p, p + .06f, z + .2f, z + h - .13f, 0, .02f ); Bx( a, t, PAINTW, q - .06f, q, z + .2f, z + h - .13f, 0, .02f ); } Use( "dark" ); Bx( a, t, PAINTW, .02f, len - .02f, z, z + .1f, -depth + .02f, -.05f ); Use( "raw" ); Bx( a, t, top, -.03f, len + .03f, z + h - .04f, z + h, -depth - .02f, .05f );
}
void Goods( float x0, float x1, float y, float z0, float yaw, params float[] tiers ) { foreach ( float z in tiers ) for ( float x = x0 + .16f; x < x1 - .1f; x += Rr( .22f, .55f ) ) Pl( new[] { "can_long", "cereal_closed", "cola_can", "can_long" }[rng.Next( 4 )], x, y, z0 + z, yaw, 1, false ); }
void GableSkin( string m, float x0, float x1, float y, float z, float peak, bool facesPlusY ) { var g = new Vector3[] { new( x0, y, z ), new( x1, y, z ), new( x1, y, z + .1f ), new( (x0 + x1) / 2, y, peak ), new( x0, y, z + .1f ) }; Face( m, facesPlusY ? g.Reverse().ToArray() : g ); }

// ======================== end of the copied helpers
const float WT = .2f;
Style( "rope", .5f, .42f, .3f, false, 0, false ); Style( "black", .07f, .07f, .075f, true, 40 ); Style( "street", .8f, .8f, .82f, true, 0, false ); Style( "stade", .9f, .86f, .78f, true, 0, false ); Style( "tar", .12f, .115f, .11f ); Style( "tin2", .5f, .56f, .6f ); Style( "wallstone", .72f, .7f, .66f );
Style( "h1", .62f, .3f, .24f ); Style( "h2", .3f, .5f, .62f ); Style( "h3", .8f, .68f, .32f ); Style( "h4", .36f, .54f, .42f ); Style( "h5", .8f, .55f, .52f ); Style( "pub", .86f, .84f, .77f ); Style( "shopw", .22f, .42f, .5f );
Color navy = new( .12f, .18f, .3f ), oxide = new( .45f, .14f, .1f ), teal = new( .1f, .34f, .36f ), sun = new( .75f, .52f, .14f ), leafg = new( .14f, .3f, .2f );
void Slabs( float x0, float y0, float x1, float y1, float z, float cell = 2 ) { Use( "slab" ); int nx = Math.Max( 1, (int)MathF.Round( (x1 - x0) / cell ) ), ny = Math.Max( 1, (int)MathF.Round( (y1 - y0) / cell ) ); for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) Box( PALE, v3( x0 + (x1 - x0) * i / nx + .006f, y0 + (y1 - y0) * j / ny + .006f, z - .3f ), v3( x0 + (x1 - x0) * (i + 1) / nx - .006f, y0 + (y1 - y0) * (j + 1) / ny - .006f, z ) ); }
Vector3 v3( float x, float y, float z = 0 ) => new( x, y, z );

// One wall face: starts at a, runs along t (left to right as seen from the side it faces), z0..z1; openings already cut are left out. Optional skirting and cornice.
void Sk( string style, string m, Vector3 a, Vector3 t, float len, float z0, float z1, bool skirt = true )
{
	a = a.WithZ( z0 ); Use( style ); Skin( m, a, t, len, z1 ); if ( !skirt ) return; Use( "trim" );
	foreach ( var (p, q) in Cut( 0, len, Holes( a, t ).Where( h => h.z0 < z0 + .1f && h.z1 > z0 + .1f ).Select( h => (h.s0 - .1f, h.s1 + .1f) ) ) ) Bx( a, t, PAINTW, p, q, z0, z0 + .14f, 0, .02f );
}
// Roof with its ridge along x, sealed gable triangles, barge boards, eaves gutter
void RoofX( float x0, float x1, float D, float eave, float pitch, float over, float ends, string gable, string gm, string style = "slate", string m = SHINGLE )
{
	float rz = eave + D / 2 * pitch, e = eave - over * pitch, a = x0 - ends, b = x1 + ends; Use( style );
	Roof( m, new Vector3[] { v3( a, -over, e ), v3( b, -over, e ), v3( b, D / 2, rz ), v3( a, D / 2, rz ) }, Xp, .12f ); Roof( m, new Vector3[] { v3( b, D + over, e ), v3( a, D + over, e ), v3( a, D / 2, rz ), v3( b, D / 2, rz ) }, Xp, .12f ); T( m, v3( a, D / 2, rz + .02f ), v3( b, D / 2, rz + .02f ), .26f, .06f );
	Use( "trim" ); foreach ( float x in new[] { a + .02f, b - .02f } ) foreach ( int k in new[] { -1, 1 } ) T( PAINTW, v3( x, D / 2 + k * (D / 2 + over), e - .12f ), v3( x, D / 2, rz - .12f ), .036f, .17f );
	Use( "steel" ); foreach ( float y in new[] { -over - .05f, D + over + .05f } ) T( STEELP, v3( a, y, e - .08f ), v3( b, y, e - .08f ), .11f, .09f );
	Use( gable ); foreach ( float x in new[] { x0, x1 } ) { var f = new[] { v3( x, 0, eave - .02f ), v3( x, D, eave - .02f ), v3( x, D / 2, rz - .06f ) }; if ( x == x0 ) Array.Reverse( f ); Face( gm, f ); }
}
void Chimney( float x, float y, float z0, float z1 ) { Use( "brick" ); Box( BRICK, v3( x - .42f, y - .3f, z0 ), v3( x + .42f, y + .3f, z1 ) ); Box( BRICK, v3( x - .48f, y - .36f, z1 - .2f ), v3( x + .48f, y + .36f, z1 ) ); Use( "round" ); foreach ( float k in new[] { -.2f, .2f } ) Lathe( BRICK, v3( x + k, y, z1 ), new[] { (.12f, 0f), (.1f, .3f), (.12f, .34f), (.08f, .34f), (.08f, .05f) }, 8, 1 ); }
void Shutters( float s0, float w, float z0, float h, string style ) { Use( style ); foreach ( float p in new[] { s0 - .52f, s0 + w + .12f } ) { Bx( v3( 0, 0 ), Xp, PAINTW, p, p + .4f, z0, z0 + h, 0, .06f ); foreach ( float q in new[] { .08f, h * .5f, h - .08f } ) Bx( v3( 0, 0 ), Xp, PAINTW, p + .03f, p + .37f, z0 + q - .04f, z0 + q + .04f, .06f, .075f ); } }
// Closed-string straight stair between y0 and y1 climbing along dir from start; treads are n-1, the last riser meets the floor
void Flight( Vector3 start, Vector3 dir, float y0, float y1, float rise, float go, int n, bool acrossX )
{
	Use( "raw" ); for ( int k = 0; k < n - 1; k++ )
	{
		float a = k * go - .02f, b = (k + 1) * go, z = start.z + (k + 1) * rise; var p = start + dir * a; var q = start + dir * b;
		if ( acrossX ) { float lo = MathF.Min( p.y, q.y ), hi = MathF.Max( p.y, q.y ), f = dir.y > 0 ? p.y : p.y - .02f; B( FLOORW, y0, lo, z - .04f, y1, hi, z ); Box( PAINTW, v3( y0, f + (dir.y > 0 ? .02f : -.02f), z - rise ), v3( y1, f + (dir.y > 0 ? .04f : 0), z - .04f ) ); }
		else { float lo = MathF.Min( p.x, q.x ), hi = MathF.Max( p.x, q.x ), f = dir.x > 0 ? p.x + .02f : p.x - .04f; B( FLOORW, lo, y0, z - .04f, hi, y1, z ); Box( PAINTW, v3( f, y0, z - rise ), v3( f + .02f, y1, z - .04f ) ); }
	}
}

// Built leaf on a hinge, made in its shut position and then turned open; the parts under the hinge object move with it.
void Leaf( string name, Vector3 hinge, float stand, float target, params (string style, Action build)[] parts )
{
	var k = new GameObject( true, name ) { Parent = part }; k.Tags.Add( "world" ); k.WorldPosition = Wd( hinge ) * U;
	foreach ( var (st, build) in parts ) { var keep = faces; faces = new(); build(); faces = faces.Select( f => (f.m, f.p.Select( Wd ).ToArray(), f.uv) ).ToList(); var mc = Flush( name + " " + st, k, true, 0, styles[st].tint ); mc.Static = false; faces = keep; }
	k.WorldRotation = Rotation.FromYaw( stand ); Hinge( k, target );
}
// Overhead door: built shut, its top edge at hinge, then swung up and inwards. The pivot's up axis is the hinge line (world x; for parts that are not turned).
void Lift( string name, Vector3 hinge, params (string style, Action build)[] parts )
{
	var k = new GameObject( true, name ) { Parent = part }; k.Tags.Add( "world" ); k.WorldPosition = Wd( hinge ) * U; var pv = new GameObject( true, name + " pivot" ) { Parent = part }; pv.WorldPosition = k.WorldPosition; pv.WorldRotation = Rotation.FromPitch( 90 );
	foreach ( var (st, build) in parts ) { var keep = faces; faces = new(); build(); faces = faces.Select( f => (f.m, f.p.Select( Wd ).ToArray(), f.uv) ).ToList(); var mc = Flush( name + " " + st, k, true, 0, styles[st].tint ); mc.Static = false; faces = keep; }
	k.WorldRotation = Rotation.FromAxis( Vector3.Forward, 90 ); Hinge( k, -90 ); k.Components.Get<Sandbox.Mapping.Door>().Pivot = pv;
}
void Rug( float x0, float y0, float x1, float y1, float z ) { Use( "rug" ); Deck( RUGM, x0, y0, x1, y1, z + .012f, true ); }

// ======================== Harbour Town helpers
await Mats( "roof_bitumen_panels" ); await Models( "vista_car vista_pickup vista_van vista_truck beech_bush_regular_small beech_hedge_40x128 summer_flowers_02 oak_tree_3 models/sbox/street/street_signs/sign_stop.vmdl models/sbox/office/office_chair/office_chair.vmdl wooden_desk_01 models/sbox/industrial/lockers/locker_group_01.vmdl models/sbox/street/postbox/postbox.vmdl" );
Style( "hotelw", .84f, .83f, .78f ); Style( "seablue", .2f, .4f, .52f ); Style( "pink", .82f, .55f, .55f, true, 0, false ); Style( "mint", .52f, .74f, .64f, true, 0, false ); Style( "surf", .16f, .46f, .48f ); Style( "lemon", .82f, .74f, .45f, true, 0, false ); Style( "whitewash", .88f, .88f, .85f ); Style( "tileblue", .2f, .36f, .55f ); Style( "setts", .82f, .78f, .72f, true, 0, false ); Style( "mark", .92f, .92f, .88f, false, 0, false ); Style( "rock", .5f, .47f, .42f, true, 35 ); Style( "stonew", .84f, .8f, .72f ); Style( "bitumen", .7f, .7f, .7f ); Style( "flagr", .75f, .12f, .1f, false, 0, false ); Style( "flagy", .9f, .7f, .15f, false, 0, false ); Style( "flagb", .12f, .32f, .6f, false, 0, false ); Style( "clockface", .92f, .9f, .82f, true, 0, false ); Style( "redpaint", .55f, .07f, .05f ); Style( "books1", .4f, .1f, .08f ); Style( "books2", .1f, .22f, .32f ); Style( "books3", .5f, .42f, .25f ); Style( "biscuit", .72f, .48f, .24f, true, 40 ); Style( "scoop", .9f, .78f, .72f, true, 50 ); Style( "bluelamp", .2f, .4f, .95f, false, 40, false );
Color white = new( .85f, .85f, .82f ), plum = new( .3f, .14f, .24f );
float Lh( float w ) => 2.272f * (w - .06f) + .065f;   // opening height that clears a leaf of this width when shut
void Dr( Vector3 a, Vector3 t, float s, float w, float z, float wall, string leaf = "wooden_door_01b", bool end = false, float swing = 93, Color? tint = null, bool head = false ) { Door( a, t, s, w, z, Lh( w ), wall, "trim", PAINTW, head, leaf, end, swing, tint ); if ( wall > .15f ) { Use( "slab" ); Bx( a, t, PALE, s, s + w, z - .12f, z - .004f, -wall - .02f, -.001f ); } }
void Gap( Vector3 a, Vector3 t, float s, float w, float z, float h, float wall ) => Door( a, t, s, w, z, h, wall, "trim", PAINTW, false );
// Room with floor and ceiling reaching to the middle of a thin partition, so that neighbours meet without overlapping
void Rm( float x0, float y0, float x1, float y1, float z0, float z1, string style, string floor, string ceil = CEILM, float wains = 0, string wmat = null, (float, float, float, float)? wellUp = null, (float, float, float, float)? wellDown = null, string fstyle = "floor" )
{
	Room( x0, y0, x1, y1, z0, z1, style, PLAST, null, true, false, wains, wmat ); const float e = .05f;
	if ( floor != null ) { Use( fstyle ); if ( wellDown is { } w ) Deck( floor, x0 - e, y0 - e, x1 + e, y1 + e, z0, true, w ); else Deck( floor, x0 - e, y0 - e, x1 + e, y1 + e, z0, true ); }
	if ( ceil != null ) { Use( "white" ); if ( wellUp is { } w ) Deck( ceil, x0 - e, y0 - e, x1 + e, y1 + e, z1, false, w ); else Deck( ceil, x0 - e, y0 - e, x1 + e, y1 + e, z1, false ); }
}
void Hip( float x0, float x1, float y0, float y1, float eave, float pitch, float over, string style = "slate", string m = SHINGLE )
{
	float a = x0 - over, b = x1 + over, c = y0 - over, d = y1 + over, e = eave - over * pitch, h = MathF.Min( b - a, d - c ) / 2, rz = e + h * pitch; bool ax = b - a >= d - c; var r0 = ax ? v3( a + h, (c + d) / 2, rz ) : v3( (a + b) / 2, c + h, rz ); var r1 = ax ? v3( b - h, (c + d) / 2, rz ) : v3( (a + b) / 2, d - h, rz ); bool pt = (r1 - r0).Length < .02f;
	var q = new[] { v3( a, c, e ), v3( b, c, e ), v3( b, d, e ), v3( a, d, e ) }; Use( style );
	if ( pt ) { for ( int i = 0; i < 4; i++ ) Roof( m, new[] { q[i], q[(i + 1) % 4], r0 }, i % 2 == 0 ? Xp : Yp ); }
	else if ( ax ) { Roof( m, new[] { q[0], q[1], r1, r0 }, Xp ); Roof( m, new[] { q[1], q[2], r1 }, Yp ); Roof( m, new[] { q[2], q[3], r0, r1 }, Xp ); Roof( m, new[] { q[3], q[0], r0 }, Yp ); }
	else { Roof( m, new[] { q[0], q[1], r0 }, Xp ); Roof( m, new[] { q[1], q[2], r1, r0 }, Yp ); Roof( m, new[] { q[2], q[3], r1 }, Xp ); Roof( m, new[] { q[3], q[0], r0, r1 }, Yp ); }
	if ( !pt ) T( m, r0 + Vector3.Up * .02f, r1 + Vector3.Up * .02f, .26f, .06f ); if ( pt ) for ( int i = 0; i < 4; i++ ) T( m, q[i], r0, .16f, .06f, false ); else for ( int i = 0; i < 4; i++ ) T( m, q[i], (ax ? i is 0 or 3 : i is 0 or 1) ? r0 : r1, .2f, .06f, false );
	Use( "steel" ); T( STEELP, v3( a, c - .05f, e - .08f ), v3( b, c - .05f, e - .08f ), .11f, .09f ); T( STEELP, v3( a, d + .05f, e - .08f ), v3( b, d + .05f, e - .08f ), .11f, .09f ); T( STEELP, v3( a - .05f, c, e - .08f ), v3( a - .05f, d, e - .08f ), .11f, .09f ); T( STEELP, v3( b + .05f, c, e - .08f ), v3( b + .05f, d, e - .08f ), .11f, .09f );
}
(Vector3 a, Vector3 t, float l)[] Sides( float w, float d ) => new[] { (v3( 0, 0 ), Xp, w), (v3( w, 0 ), Yp, d), (v3( w, d ), Xm, w), (v3( 0, d ), Ym, d) };
void Shell( string style, string m, float w, float d, float top ) { Use( style ); foreach ( var (a, t, l) in Sides( w, d ) ) Skin( m, a.WithZ( -.3f ), t, l, top ); }
// Flat roof behind a parapet, with stone coping
void Flat( string style, string m, float w, float d, float top, float roof )
{
	Use( "bitumen" ); Deck( "roof_bitumen_panels", .25f, .25f, w - .25f, d - .25f, roof, true ); Use( style ); foreach ( var (a, t, l) in new[] { (v3( .25f, d - .25f, roof ), Xp, w - .5f), (v3( w - .25f, .25f, roof ), Xm, w - .5f), (v3( .25f, .25f, roof ), Yp, d - .5f), (v3( w - .25f, d - .25f, roof ), Ym, d - .5f) } ) Skin( m, a, t, l, top );
	Use( "stone" ); foreach ( var (a, t, l) in Sides( w, d ) ) Bx( a, t, CONC, -.08f, l + .08f, top, top + .1f, -.33f, .1f );
}
void Awning( float x0, float x1, float z, float depth, string a, string b, int n )
{
	for ( int i = 0; i < n; i++ ) { float p = x0 + (x1 - x0) * i / n, q = x0 + (x1 - x0) * (i + 1) / n; Use( i % 2 == 0 ? a : b ); var f = new[] { v3( p, -depth, z - .5f ), v3( q, -depth, z - .5f ), v3( q, -.05f, z ), v3( p, -.05f, z ) }; Face( PLAST, f ); Face( PLAST, f.Select( v => v - Vector3.Up * .012f ).Reverse().ToArray() ); var g = new[] { v3( p, -depth, z - .7f ), v3( q, -depth, z - .7f ), v3( q, -depth, z - .5f ), v3( p, -depth, z - .5f ) }; Face( PLAST, g ); Face( PLAST, g.Select( v => v + v3( 0, .01f ) ).Reverse().ToArray() ); }
	Use( "steel" ); foreach ( float x in new[] { x0, x1 } ) Rod( GALV, v3( x, -.05f, z - .6f ), v3( x, -depth, z - .52f ), .015f );
}
void Board( float x0, float x1, float z0, float z1, string style, string text, float size, Color c, float d = .04f ) { Use( style ); Bx( v3( 0, 0 ), Xp, PAINTW, x0, x1, z0, z1, d, d + .05f ); Sign( text, v3( (x0 + x1) / 2, -d - .07f, (z0 + z1) / 2 ), -90, size, c ); }
// Straight handrail with balusters on a floor
void Guard( Vector3 a, Vector3 b, float gap = .17f, string m = WOOD, string st = "raw" ) { Use( st ); foreach ( float z in new[] { .1f, .98f } ) T( m, a + Vector3.Up * z, b + Vector3.Up * z, .05f, .07f ); int n = Math.Max( 1, (int)MathF.Ceiling( (b - a).Length / gap ) ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( m, p, p + Vector3.Up * .98f, i % 8 == 0 || i == n ? .06f : .03f, i % 8 == 0 || i == n ? .06f : .03f, false ); } }
void SlopeRail( Vector3 a, Vector3 b ) { Use( "raw" ); T( WOOD, a + Vector3.Up * .02f, b + Vector3.Up * .02f, .05f, .28f ); T( POLISH, a + Vector3.Up * 1.02f, b + Vector3.Up * 1.02f, .05f, .07f ); int n = (int)((b - a).Length / .55f); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( WOOD, p, p + Vector3.Up * 1f, .04f, .04f, false ); } }
void Case( Vector3 a, Vector3 t, float len, float z, float h, bool books = true )
{
	Use( "raw" ); int n = (int)(h / .4f); foreach ( float s in new[] { 0, len - .04f } ) Bx( a, t, DARK, s, s + .04f, z, z + h, 0, .3f ); Bx( a, t, DARK, .04f, len - .04f, z, z + h, 0, .045f ); for ( int i = 0; i <= n; i++ ) Bx( a, t, DARK, .04f, len - .04f, z + (h - .03f) * i / n, z + (h - .03f) * i / n + .03f, .045f, .3f ); if ( !books ) return;
	for ( int i = 0; i < n; i++ ) for ( float s = .06f; s < len - .1f; ) { float w = Rr( .16f, .34f ); if ( s + w > len - .05f ) break; if ( R01() < .9f ) { Use( "books" + (1 + rng.Next( 3 )) ); Bx( a, t, PLAST, s, s + w, z + (h - .03f) * i / n + .03f, z + (h - .03f) * i / n + .03f + Rr( .2f, .3f ), .045f, Rr( .2f, .26f ) ); } s += w + .01f; }
}
void Bunting( Vector3 a, Vector3 b, float sag = .7f )
{
	float l = (b - a).Length; int n = Math.Max( 4, (int)(l / .45f) ); Vector3 P( float q ) => Vector3.Lerp( a, b, q ) - Vector3.Up * (4 * sag * q * (1 - q)); Use( "rope" ); for ( int i = 0; i < 8; i++ ) T( RUBBER, P( i / 8f ), P( (i + 1) / 8f ), .015f, .015f, false );
	for ( int i = 0; i < n; i++ ) { Use( new[] { "flagr", "flagy", "flagb", "white" }[i % 4] ); var p = P( (i + .15f) / n ); var q = P( (i + .85f) / n ); var r = (p + q) / 2 - Vector3.Up * .34f; Face( PLAST, new[] { p, r, q } ); Face( PLAST, new[] { q, r, p } ); }
}
void Rock( float x, float y, float z, float r, int seed )
{
	Vector3 P( int i, int j ) { float a = i / 9f * MathF.Tau, b = (j / 5f - .5f) * MathF.PI, k = j is 0 or 5 ? 1 : .72f + .5f * N1( seed * 7.3f + (i % 9) * 1.7f + j * 3.1f ); return v3( x + r * k * MathF.Cos( a ) * MathF.Cos( b ), y + r * .85f * k * MathF.Sin( a ) * MathF.Cos( b ), z + r * .62f * k * MathF.Sin( b ) ); }
	Use( "rock" ); for ( int j = 0; j < 5; j++ ) for ( int i = 0; i < 9; i++ ) Face( CONC, j == 0 ? new[] { P( i, 0 ), P( i + 1, 1 ), P( i, 1 ) } : j == 4 ? new[] { P( i, 4 ), P( i + 1, 4 ), P( i, 5 ) } : new[] { P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) } );
}
void Pave( string st, string m, float x0, float y0, float x1, float y1, float z = .14f ) { Use( st ); int nx = Math.Max( 1, (int)MathF.Ceiling( (x1 - x0) / 8 ) ), ny = Math.Max( 1, (int)MathF.Ceiling( (y1 - y0) / 8 ) ); for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) Deck( m, x0 + (x1 - x0) * i / nx, y0 + (y1 - y0) * j / ny, x0 + (x1 - x0) * (i + 1) / nx, y0 + (y1 - y0) * (j + 1) / ny, z, true ); foreach ( var (a, t, l) in new[] { (v3( x0, y0, z - .5f ), Xp, x1 - x0), (v3( x1, y0, z - .5f ), Yp, y1 - y0), (v3( x1, y1, z - .5f ), Xm, x1 - x0), (v3( x0, y1, z - .5f ), Ym, y1 - y0) } ) { var e = a + t * l; Quad( m, a, e, e.WithZ( z ), a.WithZ( z ) ); } }
void KitchenRun( float x, float y, float len, float z ) { Counter( v3( x, y - .58f ), Xp, len, .58f, .9f, "counter", "wood_trim_03", z, .56f ); Ka( "cooker_enamel cooker_range:cream cooker_enamel:cream", x + len + .39f, y - .33f, z, 0, 40 ); }
// Road centre lines, for pavements and markings that follow them
var roadPts = new Dictionary<string, Vector2[]>(); { var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ).TrimStart( '\uFEFF' ) ); foreach ( var r in doc.RootElement.EnumerateArray() ) { var o = r.EnumerateObject().ToDictionary( p => p.Name.ToLowerInvariant(), p => p.Value ); if ( o["id"].GetString() is "strand" or "row" ) roadPts[o["id"].GetString()] = o["pts"].EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).ToArray(); } }
float StrandY( float x ) { var p = roadPts["strand"]; for ( int i = 0; i + 1 < p.Length; i++ ) if ( p[i].x <= x && p[i + 1].x >= x && p[i].y < -872 ) return p[i].y + (p[i + 1].y - p[i].y) * (x - p[i].x) / MathF.Max( .01f, p[i + 1].x - p[i].x ); return -880; }
float RowX( float y ) { var p = roadPts["row"]; for ( int i = 0; i + 1 < p.Length; i++ ) if ( p[i].y >= y && p[i + 1].y <= y ) return p[i].x + (p[i + 1].x - p[i].x) * (p[i].y - y) / MathF.Max( .01f, p[i].y - p[i + 1].y ); return -65; }

// ======================== California additions
await Mats( PAVER, LAVA, NEON, PALE ); repeat[LAVA] = 2.4f; repeat[PAVER] = 3.25f; repeat[PALE] = 3.25f;
Style( "clay", 1, .5f, .32f, true, 55 ); Style( "eave", .62f, .5f, .38f, true, 0, false ); Style( "timberd", .3f, .19f, .12f ); Style( "whitef", .8f, .8f, .78f, true, 0, false );
Style( "stucco", 1, .97f, .91f ); Style( "sand", .86f, .74f, .56f ); Style( "coral", .95f, .52f, .43f ); Style( "turq", .2f, .66f, .66f ); Style( "seaf", .6f, .84f, .74f ); Style( "skyb", .52f, .74f, .88f ); Style( "shake", .95f, .8f, .64f ); Style( "tinroof", .5f, .74f, .66f ); Style( "lava", 1, .95f, .9f ); Style( "lanai", .72f, .5f, .32f ); Style( "terra", .95f, .55f, .38f, true, 0, false ); Style( "board1", .8f, .69f, .54f, true, 0, false ); Style( "board2", .72f, .61f, .47f, true, 0, false ); Style( "palet", 1, .95f, .86f );
Style( "neonw", 1, .92f, .75f, false, 0, false ); Style( "neonp", 1, .2f, .4f, false, 0, false ); Style( "neont", .1f, .9f, .8f, false, 0, false ); Style( "neony", 1, .7f, .12f, false, 0, false ); Style( "globe", 1, .93f, .8f, false, 60, false ); Style( "screen", .12f, .35f, .6f, false, 0, false );
Style( "inkn", .1f, .16f, .28f, false, 0, false ); Style( "inkw", .95f, .94f, .9f, false, 0, false ); Style( "inkr", .7f, .08f, .06f, false, 0, false ); Style( "inkt", .04f, .4f, .42f, false, 0, false ); Style( "signg", .02f, .3f, .16f );
Style( "lemonw", .95f, .84f, .5f ); Style( "iron", .05f, .05f, .055f ); Style( "lampw", .9f, .92f, .9f, true, 40 ); Style( "water", .35f, .8f, .9f, false, 0, false ); Style( "poolb", .2f, .62f, .75f, false, 0, false ); Style( "bike", .32f, .66f, .62f, true, 0, false ); Style( "yel", .95f, .7f, .1f, false, 0, false ); Style( "redkerb", .8f, .12f, .08f ); Style( "kerbp", .8f, .8f, .8f ); Style( "court", .16f, .46f, .56f, true, 0, false ); Style( "court2", .86f, .5f, .34f, true, 0, false ); Style( "ramp", 1, .9f, .74f, true, 40 ); Style( "bulb", 1f, .85f, .5f, false, 40, false ); Style( "picket", .92f, .92f, .88f ); Style( "slab", .93f, .96f, 1, true, 0, false ); Style( "sandy", .84f, .79f, .7f, true, 0, false ); Style( "drift", .84f, .79f, .7f, false, 0, false ); Style( "agave", .34f, .52f, .4f, false, 0, false ); Style( "sail", .97f, .95f, .88f, false, 0 ); Style( "sail2", .25f, .7f, .7f, false, 0 );
// Barrel tile over a planar roof polygon: one rounded roll every 30 cm running down the slope, clipped to the polygon, with rounded butts at the eave.
void ClayRoof( Vector3[] top, Vector3 eave, float thick )
{
	var nrm = Vector3.Cross( top[1] - top[0], top[2] - top[0] ).Normal; var down = Vector3.Cross( nrm, eave ).Normal; if ( down.z > 0 ) down = -down; if ( Vector3.Dot( Vector3.Cross( eave, -down ), nrm ) < 0 ) eave = -eave;
	var o = top[0]; var q = top.Select( p => new Vector2( Vector3.Dot( p - o, eave ), Vector3.Dot( p - o, down ) ) ).ToArray(); float s0 = q.Min( p => p.x ), s1 = q.Max( p => p.x ), low = q.Max( p => p.y ); int n = Math.Max( 1, (int)MathF.Round( (s1 - s0) / .3f ) ); float w = (s1 - s0) / n;
	(float a, float b) Span( float s ) { float a = 1e9f, b = -1e9f; for ( int i = 0; i < q.Length; i++ ) { var p = q[i]; var r = q[(i + 1) % q.Length]; if ( MathF.Min( p.x, r.x ) > s + .0005f || MathF.Max( p.x, r.x ) < s - .0005f ) continue; if ( MathF.Abs( p.x - r.x ) < .001f ) { a = MathF.Min( a, MathF.Min( p.y, r.y ) ); b = MathF.Max( b, MathF.Max( p.y, r.y ) ); continue; } float y = p.y + (r.y - p.y) * Math.Clamp( (s - p.x) / (r.x - p.x), 0, 1 ); a = MathF.Min( a, y ); b = MathF.Max( b, y ); } return (a, b); }
	Vector3 P( float s, float t, float h ) => o + eave * s + down * t + nrm * h; var prof = new[] { (0f, .012f), (.2f, .075f), (.5f, .105f), (.8f, .075f), (1f, .012f) }; Use( "clay" );
	for ( int i = 0; i < n; i++ )
	{
		float u0 = R01(), v0 = R01() * .02f; var sp = prof.Select( p => Span( Math.Clamp( s0 + (i + p.Item1) * w, s0 + .001f, s1 - .001f ) ) ).ToArray();
		for ( int k = 0; k < 4; k++ ) { float a = s0 + (i + prof[k].Item1) * w, b = s0 + (i + prof[k + 1].Item1) * w; if ( MathF.Max( sp[k].b - sp[k].a, sp[k + 1].b - sp[k + 1].a ) < .01f ) continue; Vector2 V( float s, float t ) => new( u0 + (s - s0 - i * w) / 5.6f, v0 + t / 5.6f ); var cp = new List<(Vector3 p, Vector2 t)> { (P( a, sp[k].b, prof[k].Item2 ), V( a, sp[k].b )), (P( b, sp[k + 1].b, prof[k + 1].Item2 ), V( b, sp[k + 1].b )) }; if ( sp[k + 1].b - sp[k + 1].a > .006f ) cp.Add( (P( b, sp[k + 1].a, prof[k + 1].Item2 ), V( b, sp[k + 1].a )) ); if ( sp[k].b - sp[k].a > .006f ) cp.Add( (P( a, sp[k].a, prof[k].Item2 ), V( a, sp[k].a )) ); if ( cp.Count > 2 ) Face( PAVER, cp.Select( c => c.p ).ToArray(), cp.Select( c => c.t ).ToArray() ); }
		if ( sp[2].b > low - .01f && sp[0].b > low - .01f && sp[4].b > low - .01f ) Face( PAVER, new[] { P( s0 + i * w, low, -.02f ), P( s0 + (i + 1) * w, low, -.02f ), P( s0 + (i + .8f) * w, low, .075f ), P( s0 + (i + .5f) * w, low, .105f ), P( s0 + (i + .2f) * w, low, .075f ) } );
	}
	Use( "eave" ); var drop = Vector3.Up * thick; Face( PAINTW, top.Select( p => p - drop ).Reverse().ToArray() ); for ( int i = 0; i < top.Length; i++ ) { var a = top[i]; var b = top[(i + 1) % top.Length]; float l = (b - a).Length / 2.2f; Face( PAINTW, new[] { a - drop, b - drop, b, a }, new[] { new Vector2( 0, .3f ), new Vector2( l, .3f ), new Vector2( l, .24f ), new Vector2( 0, .24f ) } ); }
	Use( "clay" );
}
// Hawaiian double-pitched hip: a low skirt with deep eaves (front deeper, over the lanai) and a steeper hip above it
void HipD( float x0, float x1, float y0, float y1, float z, float pitch, float front, float side, float drop, string style, string m )
{
	float e = z - drop; var i0 = v3( x0, y0, z ); var i1 = v3( x1, y0, z ); var i2 = v3( x1, y1, z ); var i3 = v3( x0, y1, z ); var a0 = v3( x0 - side, y0 - front, e ); var a1 = v3( x1 + side, y0 - front, e ); var a2 = v3( x1 + side, y1 + side, e ); var a3 = v3( x0 - side, y1 + side, e );
	Use( style ); Roof( m, new[] { a0, a1, i1, i0 }, Xp, .1f ); Roof( m, new[] { a1, a2, i2, i1 }, Yp, .1f ); Roof( m, new[] { a2, a3, i3, i2 }, Xp, .1f ); Roof( m, new[] { a3, a0, i0, i3 }, Yp, .1f ); foreach ( var (p, q) in new[] { (a0, i0), (a1, i1), (a2, i2), (a3, i3) } ) T( m, p, q, .18f, .05f, false ); Hip( x0, x1, y0, y1, z + .04f, pitch, .12f, style, m );
}
// Rounded top of an opening s0..s1 whose head is at z1: spandrels front and back with a curved soffit
void Arcs( Vector3 a, Vector3 t, string style, string m, float s0, float s1, float z1, float rise, float dOut, float dIn, int seg = 8 )
{
	var n = new Vector3( t.y, -t.x, 0 ); Vector3 P( float s, float z, float d ) => (a + t * s + n * d).WithZ( z ); Use( style ); float c = (s0 + s1) / 2, h = (s1 - s0) / 2, top = z1 - .015f; (float s, float z) Q( int i ) { float g = MathF.PI * i / seg; return (c - h * MathF.Cos( g ), top - rise + rise * MathF.Sin( g )); }
	for ( int i = 0; i < seg; i++ ) { var p = Q( i ); var q = Q( i + 1 ); Quad( m, P( p.s, p.z, dOut ), P( q.s, q.z, dOut ), P( q.s, z1, dOut ), P( p.s, z1, dOut ) ); Quad( m, P( q.s, q.z, dIn ), P( p.s, p.z, dIn ), P( p.s, z1, dIn ), P( q.s, z1, dIn ) ); Quad( m, P( p.s, p.z, dOut ), P( p.s, p.z, dIn ), P( q.s, q.z, dIn ), P( q.s, q.z, dOut ) ); }
}
// Wall with arched openings (s0, s1, bottom, head, rise)
void ArcWall( Vector3 a, Vector3 t, float len, float z0, float z1, float wall, string style, bool ends, params (float s0, float s1, float zb, float zt, float rise)[] ar )
{
	var n = new Vector3( t.y, -t.x, 0 ); Vector3 P( float s, float z, float d ) => (a + t * s + n * d).WithZ( z ); foreach ( var h in ar ) Open( a, t, h.s0, h.s1, h.zb, h.zt, wall, .01f ); Use( style ); Skin( STUC, a.WithZ( z0 ), t, len, z1 ); Skin( STUC, P( len, z0, -wall ), -t, len, z1 ); Quad( STUC, P( 0, z1, 0 ), P( len, z1, 0 ), P( len, z1, -wall ), P( 0, z1, -wall ) );
	if ( ends ) { Quad( STUC, P( 0, z0, -wall ), P( 0, z0, 0 ), P( 0, z1, 0 ), P( 0, z1, -wall ) ); Quad( STUC, P( len, z0, 0 ), P( len, z0, -wall ), P( len, z1, -wall ), P( len, z1, 0 ) ); }
	foreach ( var h in ar ) { float zs = h.zt - .015f - h.rise; Quad( STUC, P( h.s0, h.zb, 0 ), P( h.s0, h.zb, -wall ), P( h.s0, zs, -wall ), P( h.s0, zs, 0 ) ); Quad( STUC, P( h.s1, h.zb, -wall ), P( h.s1, h.zb, 0 ), P( h.s1, zs, 0 ), P( h.s1, zs, -wall ) ); if ( h.zb > z0 + .05f ) Quad( STUC, P( h.s0, h.zb, 0 ), P( h.s1, h.zb, 0 ), P( h.s1, h.zb, -wall ), P( h.s0, h.zb, -wall ) ); Arcs( a, t, style, STUC, h.s0, h.s1, h.zt, h.rise, 0, -wall ); }
}
// Curved Mission parapet standing on a front wall: round crown, shoulder, swept sides
void Mission( float c, float half, float z0, float z1, float y0, float thick, string style )
{
	var r = new List<(float x, float z)>(); float H = z1 - z0; for ( int i = 0; i <= 6; i++ ) { float g = MathF.PI / 2 * i / 6; r.Add( (.4f * MathF.Sin( g ), .62f + .38f * MathF.Cos( g )) ); } r.Add( (.4f, .52f) ); for ( int i = 0; i <= 5; i++ ) { float g = MathF.PI / 2 * i / 5; r.Add( (.44f + .38f * i / 5f, .14f + .38f * (1 - MathF.Sin( g ))) ); } r.Add( (1, .14f) ); r.Add( (1, 0) );
	var p = r.AsEnumerable().Reverse().Select( q => (x: c - q.x * half, z: z0 + q.z * H) ).Concat( r.Skip( 1 ).Select( q => (x: c + q.x * half, z: z0 + q.z * H) ) ).ToArray(); Use( style );
	for ( int i = 0; i + 1 < p.Length; i++ ) { var a = p[i]; var b = p[i + 1]; if ( b.x - a.x > .002f ) { Quad( STUC, v3( a.x, y0, z0 ), v3( b.x, y0, z0 ), v3( b.x, y0, b.z ), v3( a.x, y0, a.z ) ); Quad( STUC, v3( b.x, y0 + thick, z0 ), v3( a.x, y0 + thick, z0 ), v3( a.x, y0 + thick, a.z ), v3( b.x, y0 + thick, b.z ) ); } Quad( STUC, v3( a.x, y0, a.z ), v3( b.x, y0, b.z ), v3( b.x, y0 + thick, b.z ), v3( a.x, y0 + thick, a.z ) ); }
	Use( "white" ); for ( int i = 1; i + 2 < p.Length; i++ ) { var a = v3( p[i].x, y0 + thick / 2, p[i].z ); var b = v3( p[i + 1].x, y0 + thick / 2, p[i + 1].z ); if ( (b - a).Length > .02f ) T( PAINTW, a, b, thick + .14f, .09f ); }
}
void Tails( Vector3 a, Vector3 b, Vector3 reach, float step = .9f ) { Use( "timberd" ); int n = Math.Max( 1, (int)((b - a).Length / step) ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( DARK, p, p + reach, .08f, .13f ); } }
// Stroke letters: neon tube or painted bars, no text objects
var font = new Dictionary<char, string> { ['A'] = "0,0 1,4 2,0;.35,1.4 1.65,1.4", ['B'] = "0,0 0,4 1.5,4 2,3.5 2,2.6 1.5,2.1 0,2.1;1.5,2.1 2,1.6 2,.5 1.5,0 0,0", ['C'] = "2,.7 1.4,0 .6,0 0,.7 0,3.3 .6,4 1.4,4 2,3.3", ['D'] = "0,0 0,4 1.3,4 2,3.2 2,.8 1.3,0 0,0", ['E'] = "2,0 0,0 0,4 2,4;0,2 1.6,2", ['F'] = "0,0 0,4 2,4;0,2 1.6,2", ['G'] = "2,3.3 1.4,4 .6,4 0,3.3 0,.7 .6,0 1.4,0 2,.7 2,1.8 1.1,1.8", ['H'] = "0,0 0,4;2,0 2,4;0,2 2,2", ['I'] = "1,0 1,4", ['K'] = "0,0 0,4;2,4 0,1.8;.7,2.5 2,0", ['L'] = "0,4 0,0 2,0", ['M'] = "0,0 0,4 1,2 2,4 2,0", ['N'] = "0,0 0,4 2,0 2,4", ['O'] = "0,.7 0,3.3 .6,4 1.4,4 2,3.3 2,.7 1.4,0 .6,0 0,.7", ['P'] = "0,0 0,4 1.5,4 2,3.4 2,2.4 1.5,1.9 0,1.9", ['Q'] = "0,.7 0,3.3 .6,4 1.4,4 2,3.3 2,.7 1.4,0 .6,0 0,.7;1.2,1 2,0", ['R'] = "0,0 0,4 1.5,4 2,3.4 2,2.4 1.5,1.9 0,1.9;1,1.9 2,0", ['S'] = "0,.6 .6,0 1.4,0 2,.6 2,1.5 1.5,2 .5,2 0,2.5 0,3.4 .6,4 1.4,4 2,3.4", ['T'] = "1,0 1,4;0,4 2,4", ['U'] = "0,4 0,.7 .6,0 1.4,0 2,.7 2,4", ['V'] = "0,4 1,0 2,4", ['W'] = "0,4 .4,0 1,2.6 1.6,0 2,4", ['Y'] = "0,4 1,2 2,4;1,2 1,0", ['Z'] = "0,4 2,4 0,0 2,0", ['X'] = "0,0 2,4;0,4 2,0", ['J'] = "2,4 2,.7 1.4,0 .6,0 0,.7", ['0'] = "0,.7 0,3.3 .6,4 1.4,4 2,3.3 2,.7 1.4,0 .6,0 0,.7", ['5'] = "2,4 0,4 0,2.3 1.4,2.3 2,1.7 2,.6 1.4,0 .6,0 0,.6", ['6'] = "2,3.4 1.4,4 .6,4 0,3.3 0,.7 .6,0 1.4,0 2,.7 2,1.6 1.4,2.2 0,2.2", ['7'] = "0,4 2,4 .7,0", ['8'] = ".6,2.1 0,2.7 0,3.4 .6,4 1.4,4 2,3.4 2,2.7 1.4,2.1 .6,2.1 0,1.5 0,.6 .6,0 1.4,0 2,.6 2,1.5 1.4,2.1", ['9'] = "0,.6 .6,0 1.4,0 2,.7 2,3.3 1.4,4 .6,4 0,3.3 0,2.4 .6,1.8 2,1.8", ['1'] = ".4,3.2 1,4 1,0", ['2'] = "0,3.3 .6,4 1.4,4 2,3.3 2,2.6 0,0 2,0", ['3'] = "0,3.4 .6,4 1.4,4 2,3.4 2,2.6 1.4,2 .8,2;1.4,2 2,1.4 2,.6 1.4,0 .6,0 0,.6", ['4'] = "1.5,0 1.5,4 0,1.3 2,1.3", ['-'] = ".4,2 1.6,2" };
void Letters( string text, Vector3 c, Vector3 t, float h, string style, string m, float w, Vector3? upv = null, float deep = 0 )
{
	var up = upv ?? Vector3.Up; float Adv( char k ) => k is 'I' or '1' ? .4f : k == ' ' ? .45f : .74f; float len = text.Sum( Adv ) - .22f, at = -len / 2; Use( style ); var ci = System.Globalization.CultureInfo.InvariantCulture;
	foreach ( char k in text ) { if ( font.TryGetValue( k, out var g ) ) foreach ( var line in g.Split( ';' ) ) { float off = k is 'I' or '1' ? -.17f : 0; var p = line.Split( ' ' ).Select( q => q.Split( ',' ).Select( z => float.Parse( z, ci ) ).ToArray() ).Select( q => c + t * ((at + off + q[0] * .26f) * h) + up * ((q[1] / 4 - .5f) * h) ).ToArray(); for ( int i = 0; i + 1 < p.Length; i++ ) { var d = (p[i + 1] - p[i]).Normal * (w * .4f); T( m, p[i] - d, p[i + 1] + d, w, deep > 0 ? deep : w, false ); } } at += Adv( k ); }
}
void Tube( string style, float w, params Vector3[] p ) { Use( style ); for ( int i = 0; i + 1 < p.Length; i++ ) T( NEON, p[i], p[i + 1], w, w, false ); }
void Burst( Vector3 c, float r, string style ) { Use( style ); for ( int i = 0; i < 8; i++ ) { float a = i * MathF.PI / 8, k = i % 2 == 0 ? r : r * .55f; var d = v3( MathF.Cos( a ) * k, 0, MathF.Sin( a ) * k ); T( NEON, c - d, c + d, .045f, .045f, false ); } }
// Sunset and rolling waves painted on a wall
void Mural( Vector3 a, Vector3 t, float s0, float s1, float z0, float z1 )
{
	var n = new Vector3( t.y, -t.x, 0 ); Vector3 P( float s, float z, float d ) => (a + t * s + n * d).WithZ( z ); float H = z1 - z0; Use( "lemon" ); Quad( STUC, P( s0, z0, .008f ), P( s1, z0, .008f ), P( s1, z1, .008f ), P( s0, z1, .008f ) ); float c = s0 + (s1 - s0) * .62f; Use( "coral" ); Face( STUC, Enumerable.Range( 0, 20 ).Select( i => P( c + H * .3f * MathF.Cos( i * MathF.Tau / 20 ), z0 + H * .6f + H * .3f * MathF.Sin( i * MathF.Tau / 20 ), .014f ) ).ToArray() );
	int k = 0; foreach ( var (st, h, amp, len) in new[] { ("skyb", .58f, .1f, 3.1f), ("turq", .42f, .12f, 2.3f), ("seablue", .22f, .09f, 1.7f) } ) { Use( st ); int m = (int)((s1 - s0) / (len / 6)); float d = .02f + k * .006f; float Z( float s ) { float q = (s / len + k * .37f) % 1; return z0 + H * (h + amp * (q < .7f ? q / .7f * q / .7f : (1 - q) / .3f)); } for ( int i = 0; i < m; i++ ) { float p = s0 + (s1 - s0) * i / m, q = s0 + (s1 - s0) * (i + 1) / m; Quad( STUC, P( p, z0, d ), P( q, z0, d ), P( q, Z( q ), d ), P( p, Z( p ), d ) ); } k++; }
}
void Carved( float x, float y, float z0, float z1, float r = .11f ) { Use( "lanai" ); float h = z1 - z0; Lathe( WOOD, v3( x, y, z0 ), new[] { (r * 1.5f, 0f), (r * 1.5f, .22f), (r, .3f), (r * 1.25f, h * .4f), (r * .75f, h * .5f), (r * 1.25f, h * .6f), (r, h - .3f), (r * 1.6f, h - .12f), (r * 1.6f, h) }, 8, .8f ); }
void Picket( Vector3 a, Vector3 b ) { Use( "picket" ); int n = Math.Max( 1, (int)((b - a).Length / .19f) ); foreach ( float z in new[] { .28f, .7f } ) T( PAINTW, a + Vector3.Up * z, b + Vector3.Up * z, .035f, .07f, false ); bool ay = MathF.Abs( b.y - a.y ) > MathF.Abs( b.x - a.x ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( PAINTW, p - Vector3.Up * .1f, p + Vector3.Up * .95f, ay ? .085f : .022f, ay ? .022f : .085f, false ); } }
// Rope slung between short round posts
void Ropes( Vector3 a, Vector3 b, float step = 2.2f ) { int n = Math.Max( 1, (int)MathF.Round( (b - a).Length / step ) ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); Use( "palet" ); Rod( WOOD, p - Vector3.Up * .4f, p + Vector3.Up * .85f, .065f, 7 ); if ( i == n ) break; var q = Vector3.Lerp( a, b, (i + 1f) / n ); Use( "rope" ); for ( int k = 0; k < 5; k++ ) { Vector3 R( float u ) => Vector3.Lerp( p, q, u ) + Vector3.Up * (.74f - .8f * u * (1 - u)); T( RUBBER, R( k / 5f ), R( (k + 1) / 5f ), .035f, .035f, false ); } } }
void Globes( float x, float y, float dx, float dy, bool lit, float h = 4.3f ) { Kt( "lamp_globe_twin", x, y, .12f, MathF.Abs( dy ) > .5f ? 90 : 0 ); if ( lit ) Glow( x, y, h + .6f, 13, 1.6f ); }
// Sand yard with a flush edge; a thin sand drift with a ragged outline; an agave rosette
void Yard( float x0, float y0, float x1, float y1 ) { Use( "sandy" ); Deck( SAND, x0, y0, x1, y1, .1f, true ); Use( "slab" ); foreach ( var (a, b, c, d) in new[] { (x0, y0, x1, y0 + .12f), (x0, y1 - .12f, x1, y1), (x0, y0 + .12f, x0 + .12f, y1 - .12f), (x1 - .12f, y0 + .12f, x1, y1 - .12f) } ) Box( PALE, v3( a, b, -.3f ), v3( c, d, .125f ) ); }
void Drift( float x, float y, float rx, float ry, float z = .147f ) { Use( "drift" ); float s = x * 3.1f + y; Vector3 E( int i ) { i %= 22; return v3( x + rx * (.55f + .45f * N1( s + i * .9f )) * MathF.Cos( i * MathF.Tau / 22 ), y + ry * (.55f + .45f * N1( s + i * 1.1f + 9 )) * MathF.Sin( i * MathF.Tau / 22 ), z ); } for ( int i = 0; i < 22; i++ ) Face( SAND, new[] { E( i ), E( i + 1 ), v3( x, y, z + .035f ) } ); }
void Agave( float x, float y, float z, float r ) { Use( "agave" ); float a0 = R01() * 6; for ( int ring = 0; ring < 2; ring++ ) for ( int i = 0; i < 8; i++ ) { float a = a0 + (i + ring * .5f) * MathF.Tau / 8, l = r * (ring == 0 ? 1 : .7f), up = ring == 0 ? .5f : 1.1f; var d = v3( MathF.Cos( a ), MathF.Sin( a ) ); var s = v3( -d.y, d.x ) * (r * .13f); var c = v3( x, y, z ); var m = c + d * (l * .5f) + Vector3.Up * (l * up * .55f); var e = c + d * l + Vector3.Up * (l * up * .8f); foreach ( var f in new[] { new[] { c - s, m - s, m + s, c + s }, new[] { m - s, e, m + s } } ) { Face( PLAST, f ); Face( PLAST, f.Reverse().ToArray() ); } } }
// Shade sail: four corners on posts, stretched to a sagging middle
void Sail( string style, params Vector3[] c ) { Use( "lampw" ); foreach ( var p in c ) if ( p.z < 3.6f ) Rod( STEELP, p.WithZ( 0 ), p + Vector3.Up * .1f, .05f, 8 ); Vector3 P( int i, int j ) { float u = i / 4f, v = j / 4f; return Vector3.Lerp( Vector3.Lerp( c[0], c[1], u ), Vector3.Lerp( c[3], c[2], u ), v ) - Vector3.Up * (.35f * MathF.Sin( u * MathF.PI ) * MathF.Sin( v * MathF.PI )); } Use( style ); for ( int i = 0; i < 4; i++ ) for ( int j = 0; j < 4; j++ ) { var f = new[] { P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) }; Face( PLAST, f ); Face( PLAST, f.Select( q => q - Vector3.Up * .01f ).Reverse().ToArray() ); } }
// Beach shower on its own round pan
void Shower( float x, float y ) => Ka( "shower_post_steel:white shower_post_timber:white shower_post_steel:turq", x, y, .14f, 180, 60 );
void BikeRack( float x, float y, int n, bool alongX = true ) { float m = (n - 1) * .4f; Ka( "rack_wave:turq rack_hoops rack_wave", x + (alongX ? m : 0), y + (alongX ? 0 : m), .14f, alongX ? 0 : 90, 60 ); }
// Beach cruiser parked along y, front wheel to +y
void Cruiser( float x, float y, string style, bool board ) => Ka( "bicycle_cruiser bicycle_cruiser:butter bicycle_cruiser:foam bicycle_cruiser:red bicycle_trail:coral bicycle_road:sky", x, y, .14f, 180 + (board ? 4 : -5), 12 );




// ======== The Breakwater Hotel, 24 x 14 m, three floors: Spanish Colonial Revival with an arcade, a roof terrace over it, balconies and a corner tower
void Hotel()
{
	if ( !Part( "Hotel", v3( -171, -929, YARD ), 0 ) ) return;
	const float HW = 24, HD = 14, FF = .14f, C1 = 3.36f, F2 = 3.66f, C2 = 6.36f, F3 = 6.66f, C3 = 9.36f, EV = 9.6f, W = WT, PT = .32f, TX = 18.6f, TY = 5.4f; var F = v3( 0, 0 ); var R = v3( HW, 0 ); var K = v3( HW, HD ); var L = v3( 0, HD ); Color tq = new( .2f, .6f, .6f );
	Look( "timberd", "stucco", .45f ); Dr( F, Xp, 11.4f, 1.2f, FF, W, "wooden_door_01a", false, 96, tq ); foreach ( var (s, w) in new[] { (1.2f, 2.4f), (4.7f, 2.4f), (8.9f, 1.7f), (13.4f, 1.7f), (16.9f, 2.4f), (20.4f, 2.4f) } ) Win( F, Xp, s, FF + .35f, w, 2.3f, W, "trim", PAINTW, true, 3 );
	foreach ( float f in new[] { F2, F3 } ) for ( int i = 0; i < 4; i++ ) { Look( "timberd", "stucco", 0, true ); Win( F, Xp, i * 6 + 1.2f, f + .7f, 1.1f, 1.5f, W ); if ( f == F2 || i is 1 or 2 ) Dr( F, Xp, i * 6 + 3.85f, 1.1f, f, W, "wooden_door_01a", false, 93, tq ); else Win( F, Xp, i * 6 + 3.9f, f + .7f, 1.1f, 1.5f, W ); }
	Look( "timberd", "stucco", 0, true ); foreach ( float f in new[] { F2, F3 } ) { foreach ( float s in new[] { 2.4f, 10.4f, 6.5f } ) Win( R, Yp, s, f + .75f, 1, 1.4f, W ); foreach ( float s in new[] { 2.6f, 10.6f, 6.5f } ) Win( L, Ym, s, f + .75f, 1, 1.4f, W ); foreach ( float s in new[] { 2f, 5.2f, 8.8f, 17.8f, 20.8f } ) Win( K, Xm, s, f + .75f, 1.05f, 1.4f, W ); }
	Look( "timberd", "stucco", .4f ); foreach ( float s in new[] { 2.2f, 4.9f } ) Win( R, Yp, s, FF + .7f, 1.7f, 1.8f, W ); foreach ( float s in new[] { 7.4f, 10.1f } ) Win( L, Ym, s, FF + .7f, 1.7f, 1.8f, W ); Look( "timberd", "stucco" ); Win( K, Xm, 2.4f, FF + 1.4f, 1, .9f, W ); Win( K, Xm, 5.4f, FF + 1.4f, 1, .9f, W ); Win( K, Xm, 21.6f, FF + 1.1f, 1.4f, 1.1f, W ); Dr( K, Xm, 19, 1.1f, FF, W ); Dr( K, Xm, 8.7f, 1.1f, FF, W );
	Gap( v3( 8, 0 ), Yp, 3, 1.7f, FF, 2.6f, .1f ); Gap( v3( 16, HD ), Ym, 9.3f, 1.7f, FF, 2.6f, .1f ); Dr( v3( 0, 7.9f ), Xp, 5.4f, 1.06f, FF, .12f ); Dr( v3( 0, 7.9f ), Xp, 17.6f, 1.06f, FF, .12f );
	Shell( "stucco", STUC, HW, HD, EV ); Plinth( "sand", STUC, -.3f, .4f, (R, Yp, HD), (K, Xm, HW), (L, Ym, HD) );
	// low tiled roof cut round the tower
	float Rz( float y ) => EV + MathF.Min( y, HD - y ) * PT; Use( "clay" ); Roof( CLAY, new[] { v3( -.45f, -.55f, Rz( -.55f ) ), v3( TX, -.55f, Rz( -.55f ) ), v3( TX, 7, Rz( 7 ) ), v3( -.45f, 7, Rz( 7 ) ) }, Xp ); Roof( CLAY, new[] { v3( TX, TY, Rz( TY ) ), v3( HW + .45f, TY, Rz( TY ) ), v3( HW + .45f, 7, Rz( 7 ) ), v3( TX, 7, Rz( 7 ) ) }, Xp ); Roof( CLAY, new[] { v3( HW + .45f, HD + .55f, Rz( -.55f ) ), v3( -.45f, HD + .55f, Rz( -.55f ) ), v3( -.45f, 7, Rz( 7 ) ), v3( HW + .45f, 7, Rz( 7 ) ) }, Xp ); T( CLAY, v3( -.45f, 7, Rz( 7 ) + .03f ), v3( HW + .45f, 7, Rz( 7 ) + .03f ), .2f, .1f );
	Use( "stucco" ); Face( STUC, new[] { v3( 0, HD, EV ), v3( 0, 0, EV ), v3( 0, 7, Rz( 7 ) - .06f ) } ); Face( STUC, new[] { v3( HW, TY, EV ), v3( HW, HD, EV ), v3( HW, 7, Rz( 7 ) - .06f ), v3( HW, TY, Rz( TY ) - .06f ) } ); Tails( v3( .1f, 0, EV - .2f ), v3( TX - .2f, 0, EV - .2f ), v3( 0, -.5f, -.15f ), 1 ); Tails( v3( .1f, HD, EV - .2f ), v3( HW - .1f, HD, EV - .2f ), v3( 0, .5f, -.15f ), 1.2f );
	Mission( 9.3f, 4.6f, EV, 12.3f, 0, .35f, "stucco" ); Use( "turq" ); Face( STUC, Enumerable.Range( 0, 16 ).Select( i => v3( 9.3f + .5f * MathF.Cos( i * MathF.Tau / 16 ), -.012f, 11.1f + .5f * MathF.Sin( i * MathF.Tau / 16 ) ) ).ToArray() ); Use( "white" ); for ( int i = 0; i < 16; i++ ) { Vector3 Q( int j ) => v3( 9.3f + .54f * MathF.Cos( j * MathF.Tau / 16 ), -.03f, 11.1f + .54f * MathF.Sin( j * MathF.Tau / 16 ) ); T( PAINTW, Q( i ), Q( i + 1 ), .07f, .1f, false ); }
	// neon roof sign on a steel frame
	Use( "steel" ); foreach ( float x in new[] { 2.4f, 5.8f, 9.3f, 12.8f, 16.2f } ) { T( STEELP, v3( x, 1.3f, Rz( 1.3f ) - .1f ), v3( x, 1.3f, 14.0f ), .07f, .07f, false ); T( STEELP, v3( x, 3f, Rz( 3 ) - .1f ), v3( x, 1.3f, 13.2f ), .06f, .06f, false ); } foreach ( float z in new[] { 12.6f, 14f } ) T( STEELP, v3( 2.1f, 1.3f, z ), v3( 16.5f, 1.3f, z ), .06f, .08f ); Letters( "BREAKWATER HOTEL", v3( 9.3f, 1.2f, 13.3f ), Xp, 1.12f, "neonp", NEON, .085f ); Tube( "neonw", .04f, v3( 2.1f, 1.22f, 12.62f ), v3( 16.5f, 1.22f, 12.62f ) );
	// ---- ground floor: dining room, kitchen, lobby with the stair, lounge, washroom
	var wA = (9.2f, 12.6f, 13.52f, 13.8f); var wB = (9.76f, 11.3f, 13.4f, 12.5f);
	Rm( .2f, .2f, 7.9f, 7.9f, FF, C1, "cream", TILEC ); Rm( .2f, 8.02f, 7.9f, 13.8f, FF, C1, "white", TILEB, CEILM, 1.5f, WTILE ); Rm( 8, .2f, 16, 13.8f, FF, C1, "white", TILEC, CEILM, 0, null, wA ); Rm( 16.1f, .2f, 23.8f, 7.9f, FF, C1, "seaf", TILEC ); Rm( 16.1f, 8.02f, 23.8f, 13.8f, FF, C1, "white", TILEB, CEILM, 1.5f, WTILE );
	Flight( v3( 9.1f, 0, FF ), Xp, 12.62f, 13.78f, (F2 - FF) / 18, .26f, 18, false ); SlopeRail( v3( 9.1f, 12.58f, FF ), v3( 13.52f, 12.58f, F2 ) ); Flight( v3( 13.4f, 0, F2 ), Xm, 11.34f, 12.46f, .2f, .26f, 15, false ); foreach ( float y in new[] { 11.3f, 12.5f } ) SlopeRail( v3( 13.4f, y, F2 ), v3( 9.76f, y, F3 ) );
	// ---- bedroom floors
	foreach ( var (f, c, top) in new[] { (F2, C2, false), (F3, C3, true) } )
	{
		for ( int i = 0; i < 4; i++ ) Dr( v3( HW, 6.3f ), Xm, HW - (i * 6 + 3.7f), 1.06f, f, .1f ); Dr( v3( 0, 7.7f ), Xp, 5.6f, 1.06f, f, .1f ); Dr( v3( 0, 7.7f ), Xp, 17.4f, 1.06f, f, .1f ); ops.Add( (v3( 8, 7.66f, f - .02f ), v3( 16, 7.84f, c + .02f )) );
		string[] col = top ? new[] { "blue", "cream", "white", "paper" } : new[] { "paper", "blue", "cream", "blue" }; for ( int i = 0; i < 4; i++ ) Rm( i == 0 ? .2f : i * 6 + .05f, .2f, i == 3 ? 23.8f : i * 6 + 5.95f, 6.2f, f, c, col[i], FLOORK );
		Rm( .2f, 6.3f, 23.8f, 7.7f, f, c, "white", FLOORK ); Rm( .2f, 7.8f, 7.9f, 13.8f, f, c, "paper", FLOORK ); Rm( 16.1f, 7.8f, 23.8f, 13.8f, f, c, "white", TILEB, CEILM, 1.5f, WTILE ); Rm( 8, 7.8f, 16, 13.8f, f, c, "white", FLOORK, CEILM, 0, null, top ? null : wB, top ? wB : wA );
	}
	Use( "white" ); foreach ( var (w, lo, hi) in new[] { (wA, C1, F2), (wB, C2, F3) } ) { Skin( PLAST, v3( w.Item3, w.Item2, lo ), Xm, w.Item3 - w.Item1, hi ); Skin( PLAST, v3( w.Item1, w.Item4, lo ), Xp, w.Item3 - w.Item1, hi ); Skin( PLAST, v3( w.Item1, w.Item2, lo ), Yp, w.Item4 - w.Item2, hi ); Skin( PLAST, v3( w.Item3, w.Item4, lo ), Ym, w.Item4 - w.Item2, hi ); }
	Guard( v3( 9.16f, 12.6f, F2 ), v3( 9.16f, 13.78f, F2 ) ); Guard( v3( 9.2f, 12.56f, F2 ), v3( 13.5f, 12.56f, F2 ) ); Guard( v3( 13.44f, 11.26f, F3 ), v3( 13.44f, 12.54f, F3 ) ); Guard( v3( 9.8f, 11.26f, F3 ), v3( 13.44f, 11.26f, F3 ) ); Guard( v3( 9.8f, 12.54f, F3 ), v3( 13.44f, 12.54f, F3 ) );
	// ---- arcade along the walk, with the guests' terrace on top
	const float Y = -2.8f, AW = .42f, Z = F2 - .015f; float bay = HW / 7; ArcWall( v3( 0, Y ), Xp, HW, -.3f, Z, AW, "stucco", true, Enumerable.Range( 0, 7 ).Select( i => (i * bay + .3f, (i + 1) * bay - .3f, -.3f, 3.02f, 1.3f) ).ToArray() ); ArcWall( v3( 0, -.001f ), Ym, -Y - AW, -.3f, Z, AW, "stucco", false, (.35f, 2.05f, -.3f, 2.95f, .84f) ); ArcWall( v3( HW, Y + AW ), Yp, -Y - AW, -.3f, Z, AW, "stucco", false, (.35f, 2.05f, -.3f, 2.95f, .84f) );
	Use( "stucco" ); Deck( STUC, AW, Y + AW, HW - AW, 0, 3.3f, false ); Use( "terra" ); Deck( PAVER, 0, Y, HW, 0, Z + .004f, true ); Tails( v3( bay, 0, 3.2f ), v3( HW - bay, 0, 3.2f ), v3( 0, Y + AW, 0 ), bay ); Use( "white" ); foreach ( var (p, q) in new[] { (v3( -.06f, Y, Z - .1f ), v3( HW + .06f, Y, Z - .1f )), (v3( 0, Y, Z - .1f ), v3( 0, 0, Z - .1f )), (v3( HW, Y, Z - .1f ), v3( HW, 0, Z - .1f )) } ) T( PAINTW, p, q, .12f, .2f );
	foreach ( var (p, q) in new[] { (v3( .15f, Y + .15f, Z ), v3( HW - .15f, Y + .15f, Z )), (v3( .15f, Y + .15f, Z ), v3( .15f, 0, Z )), (v3( HW - .15f, Y + .15f, Z ), v3( HW - .15f, 0, Z )) } ) Guard( p, q, .21f, STEELP, "iron" ); foreach ( var (x, s) in new[] { (2.6f, "coral"), (14.4f, "turq"), (20.6f, "coral") } ) { Parasol( x, -1.55f, Z, s, "white" ); Lounger( x - .8f, -1.5f, Z, s ); Lounger( x + .8f, -1.5f, Z, s ); }
	Use( "globe" ); for ( int i = 0; i < 7; i++ ) Lathe( NEON, v3( (i + .5f) * bay, -1.2f, 2.78f ), new[] { (0f, 0f), (.12f, .08f), (.12f, .2f), (0f, .28f) }, 8, 1 ); Use( "iron" ); for ( int i = 0; i < 7; i++ ) T( STEELP, v3( (i + .5f) * bay, -1.2f, 3.04f ), v3( (i + .5f) * bay, -1.2f, 3.3f ), .02f, .02f, false );
	// ---- timber balcony on the top floor
	Use( "lanai" ); Box( WOOD, v3( 6.3f, -1.25f, F3 - .14f ), v3( 17.7f, -.002f, F3 - .015f ) ); Tails( v3( 6.5f, 0, F3 - .24f ), v3( 17.5f, 0, F3 - .24f ), v3( 0, -1.3f, 0 ), 1.37f ); foreach ( float x in new[] { 6.4f, 9.2f, 12, 14.8f, 17.6f } ) { Use( "lanai" ); B( WOOD, x - .06f, -1.22f, F3 - .02f, x + .06f, -1.1f, 8.86f ); } B( WOOD, 6.2f, -1.23f, 8.8f, 17.8f, -1.09f, 8.95f ); Guard( v3( 6.42f, -1.16f, F3 - .02f ), v3( 17.58f, -1.16f, F3 - .02f ), .2f, WOOD, "lanai" ); foreach ( float x in new[] { 6.42f, 17.58f } ) Guard( v3( x, -1.1f, F3 - .02f ), v3( x, -.03f, F3 - .02f ), .2f, WOOD, "lanai" ); Use( "clay" ); Roof( CLAY, new[] { v3( 6, -1.55f, 8.98f ), v3( 18, -1.55f, 8.98f ), v3( 18, -.01f, 9.32f ), v3( 6, -.01f, 9.32f ) }, Xp, .08f );
	// ---- corner tower: an open lookout above the roof
	const float TT = 14.6f, FL = 11.9f, tw = .3f; var two = new[] { (.6f, 2.35f, 12.35f, 14.1f, .86f), (3.05f, 4.8f, 12.35f, 14.1f, .86f) }; ArcWall( v3( TX, 0 ), Xp, TY, EV, TT, tw, "stucco", false, two ); ArcWall( v3( HW, 0 ), Yp, TY, EV, TT, tw, "stucco", false, two ); ArcWall( v3( HW, TY ), Xm, TY, EV, TT, tw, "stucco", false, two ); ArcWall( v3( TX, TY ), Ym, TY, EV - .3f, TT, tw, "stucco", false, two );
	Use( "terra" ); Deck( PAVER, TX + tw, tw, HW - tw, TY - tw, FL, true ); Use( "white" ); Deck( CEILM, TX + tw, tw, HW - tw, TY - tw, TT - .05f, false ); foreach ( var (a, t) in new[] { (v3( TX, 0 ), Xp), (v3( HW, 0 ), Yp), (v3( HW, TY ), Xm), (v3( TX, TY ), Ym) } ) foreach ( float z in new[] { 11.55f, TT - .22f } ) Bx( a, t, PAINTW, -.09f, TY + .09f, z, z + .16f, 0, .1f ); Hip( TX, HW, 0, TY, TT, .5f, .5f, "clay", CLAY ); Use( "iron" ); Rod( STEELP, v3( TX + 2.7f, 2.7f, TT + 1.3f ), v3( TX + 2.7f, 2.7f, TT + 2.7f ), .04f );
	foreach ( var (x, y) in new[] { (4f, 4f), (12f, 6f), (20f, 4f) } ) Glow( x, y, C1 - .5f, 10.5f, 1.4f ); foreach ( float z in new[] { C2, C3 } ) foreach ( float x in new[] { 6f, 18f } ) Glow( x, 7, z - .4f, 12.5f, 1.4f );
	HotelFit( FF, F2, F3 ); Done();
}
// ======== Lucky Gull: 20.2 x 19 m games arcade behind a stepped Art Deco front (enlarged 2026-12-29 by the casino agent). No machines: the server's own add-on brings them.
// Its 32 places, one for each machine of ArcadeWorks (arcade_plan.py), stand as empty objects under the scene root "Arcade Places" and in docs/ADDON_PLACES.md. Fittings are models of kit_arcade.py (nearly all share one glowing atlas) and kit_casino2.py; the lamps burn by day too, because living.cs takes models named arcade_ as "always".
void Arcade()
{
	if ( !Part( "Arcade", v3( -133, -929, YARD ), 0 ) ) return;
	const float AW = 20.2f, AD = 19, FF = .14f, C = 4.4f, TOP = 5.8f, W = .25f, H = 13.4f, H2 = 13.52f; var F = v3( 0, 0 ); var R = v3( AW, 0 ); var K = v3( AW, AD ); var L = v3( 0, AD ); var P = v3( 0, H ); Color tq = new( .2f, .6f, .6f ); const string ARC = "materials/ironvale_kit/kit_arcade_carpet.vmat", ATL = "materials/ironvale_kit/kit_glow_arcade_atlas.vmat"; matCache[ARC] = Material.Load( ARC ); matCache[ATL] = Material.Load( ATL ); repeat[ARC] = 3.2f;
	Style( "arcwall", .15f, .075f, .27f, true, 0, false ); Style( "arclid", .035f, .03f, .06f, true, 0, false ); Style( "arcglow", 1, 1, 1, false, 0, false );
	void Dye( int cell, params Vector3[] q ) { Use( "arcglow" ); var m = new Vector2( 924 + cell % 15 * 48, 1734 + cell / 15 * 48 ); Face( ATL, q, new[] { new Vector2( -9, 9 ), new Vector2( 9, 9 ), new Vector2( 9, -9 ), new Vector2( -9, -9 ) }.Select( v => (m + v) / 2048 ).ToArray() ); }	// one colour field of the atlas
	Look( "whitef", "coral" ); Dr( F, Xp, 5.9f, 1.25f, FF, W, "wooden_door_01a", false, 95, tq ); Dr( F, Xp, 7.85f, 1.25f, FF, W, "wooden_door_01a", true, 95, tq ); foreach ( float s in new[] { .65f, 2.95f, 10.05f, 12.35f } ) Win( F, Xp, s, FF + .4f, 2f, 2.5f, W, "trim", PAINTW, true, 2 );
	Dr( K, Xm, 14.1f, 1.15f, FF, W, "wooden_door_01b", true ); foreach ( float s in new[] { 1.3f, 5f, 9f } ) Dr( P, Xp, s, 1.06f, FF, .12f ); Gap( P, Xp, 14.4f, 2.4f, FF, 2.6f, .12f ); Shell( "coral", STUC, AW, AD, TOP ); Flat( "coral", STUC, AW, AD, TOP, 4.9f );
	float z0 = TOP + .012f; foreach ( var (a, b, z) in new[] { (1.6f, 13.4f, 6.5f), (3.1f, 11.9f, 7.2f), (4.6f, 10.4f, 8f) } ) { Use( "coral" ); Box( STUC, v3( a, 0, z0 ), v3( b, .4f, z ) ); Use( "white" ); Box( PAINTW, v3( a - .06f, -.07f, z - .08f ), v3( b + .06f, .46f, z + .04f ) ); z0 = z; }
	foreach ( float s in new[] { 0f, 5.2f, 9.4f, 14.6f, 19.8f } ) Bx( F, Xp, PAINTW, s, s + .4f, 0, s is 5.2f or 9.4f ? 7.2f : 5.8f, 0, .14f ); foreach ( float z in new[] { 4.55f, 4.8f, 5.05f } ) { foreach ( var (a, b) in new[] { (.4f, 5.2f), (9.8f, 14.6f), (15f, 19.8f) } ) Bx( F, Xp, PAINTW, a, b, z, z + .1f, 0, .07f ); Bx( R, Yp, PAINTW, 0, AD, z, z + .1f, 0, .05f ); Bx( L, Ym, PAINTW, 0, AD, z, z + .1f, 0, .05f ); }
	// front: fin sign, marquee over the doors with the gull on it, neon portal, lit window bays with displays behind the glass; the plain field right of x 15 is kept free for the Aether sign (middle x 17.6, z 2.24, 3.4 x 1.8 m)
	Kt( "sign_fin_neon", 7.5f, 0, 4f ); for ( int i = 0; i < 6; i++ ) Letters( "ARCADE"[i].ToString(), v3( 7.5f, -.575f, 8.98f - i * .82f ), Xp, .62f, "neony", NEON, .07f ); Kt( "marquee_arcade", 7.5f, 0, 3.35f ); Letters( "LUCKY GULL", v3( 7.5f, -2.125f, 3.675f ), Xp, .36f, "neonp", NEON, .045f );
	Kt( "arcade_bay_play", 2.8f, 0, 0 ); Kt( "arcade_bay_prizes", 12.2f, 0, 0 ); Kt( "arcade_portal", 7.5f, 0, 0 ); KitPut( "arcade_gull", Wd( v3( 5.35f, -1.25f, 3.995f ) ), turn, part, null, 1.2f ); foreach ( var (x, id) in new[] { (1.65f, "gull"), (3.95f, "star"), (11.05f, "star"), (13.35f, "gull") } ) Kt( "arcade_window_" + id, x, W + .02f, FF ); Mural( L, Ym, .6f, AD - .6f, .3f, 2.75f ); Mural( K, Xm, .6f, 13.7f, .3f, 3.1f ); Mural( R, Yp, .6f, AD - .6f, .3f, 2.75f ); Letters( "LUCKY GULL", v3( AW / 2, AD + .03f, 4.2f ), Xm, .95f, "inkw", PAINTW, .13f, null, .05f );
	// rooms: hall 19.7 x 13.2, behind it toilet, store with the back door, office, party room
	Room( W, W, AW - W, H, FF, C, "arcwall", PLAST, null, false, false ); Use( "white" ); Deck( ARC, W - .05f, W - .05f, AW - W + .05f, H + .05f, FF, true ); Use( "arclid" ); Deck( STUC, W, W, AW - W, H, C, false );
	foreach ( var (a, t, len) in new[] { (v3( W, H, FF ), Xp, AW - 2 * W), (v3( AW - W, W, FF ), Xm, AW - 2 * W), (v3( W, W, FF ), Yp, H - W), (v3( AW - W, H, FF ), Ym, H - W) } )
	{	// dark skirting, and three stripes of black-light paint that stop at the openings
		var n = v3( t.y, -t.x ); var hs = Holes( a, t ); Use( "dark" ); foreach ( var (p, q) in Cut( 0, len, hs.Where( h => h.z0 < FF + .1f ).Select( h => (h.s0 - .1f, h.s1 + .1f) ) ) ) Bx( a, t, PAINTW, p, q, FF, FF + .13f, 0, .02f );
		foreach ( var (cell, z, w) in new[] { (34, FF + 1.12f, .09f), (36, FF + 1.24f, .06f), (35, FF + 1.33f, .035f) } ) foreach ( var (p, q) in Cut( 0, len, hs.Where( h => h.z0 < z + w && h.z1 > z ).Select( h => (h.s0 - .12f, h.s1 + .12f) ) ) ) { Vector3 S( float s, float u ) => (a + t * s + n * .006f).WithZ( u ); Dye( cell, S( p, z ), S( q, z ), S( q, z + w ), S( p, z + w ) ); }
	}
	 Rm( W, H2, 3.4f, AD - W, FF, 3, "white", TILEB, CEILM, 1.6f, WTILE ); Rm( 3.52f, H2, 7.4f, AD - W, FF, 3, "white", CONC ); Rm( 7.52f, H2, 11.6f, AD - W, FF, 3, "cream", FLOORK, CEILM, 1f, PAINTW ); Rm( 11.72f, H2, AW - W, AD - W, FF, 3.2f, "lemon", FLOORK, CEILM, 1f, PAINTW );
	Use( "arclid" ); foreach ( float y in new[] { 3.4f, 6.6f, 9.8f } ) B( PAINTW, W, y - .1f, C - .24f, AW - W, y + .1f, C - .005f );
	// ---- places for the add-on: an inlay in the carpet with a brass socket at the back, and one empty object each
	// one place for each machine of ArcadeWorks, sizes and ways worked out by arcade_plan.py: name x y yaw width depth and the footprint x0 y0 x1 y1
	var spots = System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/arcade_plan.txt" ) ).Where( l => l.Length > 0 ).Select( l => { var c = l.Split( ' ' ); var n = c.Skip( 1 ).Select( q => float.Parse( q, System.Globalization.CultureInfo.InvariantCulture ) ).ToArray(); return (id: c[0], kind: c[0] == "scoreboard_wall" ? "board" : n[3] > 1 || n[4] > 1.2f ? "wide" : "cabinet", x: n[0], y: n[1], yaw: n[2], a: n[5], b: n[6], e: n[7], g: n[8]); } ).ToArray(); if ( spots.Length != 32 ) throw new Exception( "arcade_plan.txt: " + spots.Length );
	var home = Root( "Arcade Places" ); home.Tags.Remove( "world" ); var inv = System.Globalization.CultureInfo.InvariantCulture; var sheet = new System.Text.StringBuilder(); var nos = new Dictionary<string, int>();
	foreach ( var (id, kind, x, y, yaw, px0, py0, px1, py1) in spots )
	{
		int no = nos[kind] = nos.GetValueOrDefault( kind ) + 1; float hx = (px1 - px0) / 2, hy = (py1 - py0) / 2, cx = (px0 + px1) / 2, cy0 = (py0 + py1) / 2, r = yaw * MathF.PI / 180, sx = cx - MathF.Round( MathF.Cos( r ) ) * (hx - .14f), sy = cy0 - MathF.Round( MathF.Sin( r ) ) * (hy - .14f);
		void Fl( int cell, float a, float b, float e, float g, float z ) => Dye( cell, v3( a, b, FF + z ), v3( e, b, FF + z ), v3( e, g, FF + z ), v3( a, g, FF + z ) ); int rim = kind == "wide" ? 35 : 34; if ( kind != "board" ) { foreach ( int s in new[] { -1, 1 } ) { Fl( rim, cx - hx, cy0 + s * (hy - .02f) - .02f, cx + hx, cy0 + s * (hy - .02f) + .02f, .004f ); Fl( rim, cx + s * (hx - .02f) - .02f, cy0 - hy + .04f, cx + s * (hx - .02f) + .02f, cy0 + hy - .04f, .004f ); } Fl( 30, sx - .07f, sy - .07f, sx + .07f, sy + .07f, .012f ); }
		var g = new GameObject( true, $"addon_{kind}_{no:00}" ); g.Parent = home; var at = Wd( v3( x, y, kind == "board" ? FF + 2.25f : FF ) ); g.WorldPosition = at * U; g.WorldRotation = Rotation.FromYaw( yaw ); g.WorldScale = 1; g.Tags.Add( "addon_place" ); g.Tags.Add( kind ); g.Tags.Add( id ); g.NetworkMode = NetworkMode.Never; var q = g.WorldPosition;
		sheet.Append( string.Join( "\t", g.Name, kind, at.x.ToString( "0.000", inv ), at.y.ToString( "0.000", inv ), at.z.ToString( "0.000", inv ), q.x.ToString( "0.0", inv ), q.y.ToString( "0.0", inv ), q.z.ToString( "0.0", inv ), yaw.ToString( "0", inv ), "4.02", "no" ) + "\n" );
	}
	System.IO.File.WriteAllText( System.IO.Path.Combine( System.IO.Directory.GetParent( Project.Current.RootDirectory.FullName ).FullName, ".build", "places_arcade.tsv" ), sheet.ToString() );
	// ---- hall: neon under the dark ceiling, murals over the machine rows, lit columns at the ends of the islands, the gull under the PLAY sign
	string[] cn = { "waves", "burst", "zigzag" }; float[] cy = { 1.8f, 5f, 8.2f, 11.6f }; for ( int i = 0; i < 4; i++ ) for ( int k = 0; k < 3; k++ ) Kt( "arcade_ceiling_" + cn[(i + 2 * k) % 3], 3.53f + k * 6.57f, cy[i], C, 0, null, false ); Kt( "arcade_sign_play", 7.8f, 7.6f, C ); Kt( "arcade_plinth", 7.8f, 8.6f, FF ); Kt( "arcade_gull", 7.8f, 8.6f, FF + .7f, -25 ); Kt( "arcade_badge", 7.5f, 1.8f, FF + .003f, 0, null, false );
	Kt( "arcade_mural_bay", W + .005f, 3.5f, 2.5f, 90 ); Kt( "arcade_mural_town", W + .005f, 9.95f, 2.5f, 90 ); Kt( "arcade_mural_space", AW - W - .005f, 3.5f, 2.5f, 270 ); foreach ( var (x, y) in new[] { (4.6f, 2.5f), (4.6f, 6.76f), (9.42f, 8.92f), (16.73f, 8.92f) } ) Kt( "arcade_column", x, y, FF );
	// prize corner, tokens and change, high scores, tickets
	Kt( "arcade_prizes_left", 11.13f, H - .005f, FF ); Kt( "arcade_prizes_right", 12.98f, H - .005f, FF ); Kt( "arcade_counter_prizes", 11.88f, 11.6f, FF ); Kt( "arcade_sign_prizes", 12.05f, H - .005f, 3.02f ); Kt( "arcade_counter_tokens", 3.7f, 11.95f, FF ); Kt( "arcade_sign_tokens", 3.7f, H - .005f, 2.85f ); foreach ( float y in new[] { 11.35f, 12.15f } ) Kt( "arcade_machine_change", .54f, y, FF, 90 ); Kt( "arcade_board_score", 7.15f, H - .005f, .95f ); Kt( "arcade_machine_ticket", 8.5f, 13.12f, FF ); Kt( "arcade_machine_ticket", 19.66f, 8.35f, FF, 270 );
	Kt( "arcade_counter_snacks", 18.45f, 10.75f, FF, 270 ); Kt( "arcade_snack_wall", AW - W - .005f, 10.75f, FF, 270 ); Kt( "arcade_sign_snacks", AW - W - .005f, 10.75f, 3.3f, 270 ); foreach ( var (y, v) in new[] { (9.8f, "cream"), (10.75f, (string)null), (11.7f, "cream") } ) Kt( "stool_round", 17.7f, y, FF, 20, v ); Kt( "bin_square", 17.2f, 13.0f, FF, 0, "red" ); Kt( "bin_square", 7.5f, .62f, FF, 180 ); Kt( "plant_palm", 19.0f, 12.75f, FF );
	// seven coloured lamps, no shadows: pink and blue over the machines, warm at the counters
	foreach ( var (x, y, r, g, b, m) in new[] { (3.5f, 4.3f, 1.5f, .62f, 1.15f, 7.5f), (10f, 3.2f, .75f, .95f, 1.6f, 8f), (16.7f, 4f, 1.25f, .7f, 1.55f, 8f), (7.8f, 7.9f, 1.3f, 1.1f, 1.35f, 7f), (3.4f, 10.9f, 1.4f, 1.1f, .8f, 6.5f), (12.1f, 10.9f, 1.6f, 1.2f, .82f, 6.5f), (17.6f, 10.6f, 1.5f, 1.12f, .78f, 6.5f) } ) { Lamp( Wd( v3( x, y, C - .85f ) ), m, new Color( r, g, b ) * .7f, part ); lampCount++; }
	// ---- party room, office, store, toilet
	Kt( "booth_party", 14.0f, 17.0f, FF ); Kt( "booth_party", 17.7f, 17.0f, FF, 0, "turq" ); Kt( "arcade_mural_wave", 15.8f, AD - W - .005f, 1.5f ); Kt( "shelf_prizes", AW - W - .005f, 14.9f, FF, 270, "red" ); foreach ( float x in new[] { 14f, 17.7f } ) Kt( "light_saucer_s", x, 17f, 3.19f, 0, x < 15 ? "coral" : "turq", false ); Kt( "bin_square", 12.1f, 18.3f, FF, 0, "red" ); Glow( 15.8f, 16.4f, 2.6f, 8, 1.2f );
	Kt( "desk_steel_pedestal", 9.0f, 17.9f, FF, 0, "sand" ); Kt( "chair_office_task", 9.0f, 17.1f, FF, 180, "navy" ); Kt( "monitor_flat", 9.3f, 18.05f, FF + .74f, 0, "on" ); Kt( "desk_papers", 8.6f, 17.9f, FF + .74f ); Kt( "cabinet_file_four", 11.58f, 16.0f, FF, 270, "sand" ); Kt( "cabinet_steel_doors", 11.58f, 17.2f, FF, 270 ); Kt( "board_cork", 7.54f, 16.4f, FF + 1.6f, 90 );
	Kt( "rack_workshop", 3.54f, 15.6f, FF, 90 ); Kt( "rack_workshop", 3.54f, 17.2f, FF, 90, "red" ); Kt( "shelf_shop_bulk", 7.38f, 15.2f, FF, 270 ); Kt( "crate_slatted", 7.0f, 16.6f, FF, 80 ); Kt( "fridge_tall", 7.0f, 14.2f, FF, 270 ); foreach ( float x in new[] { .9f, 2.16f } ) { Kt( "toilet_close", x + .02f, AD - W - .005f, FF ); Kt( "cubicle_toilet", x + .02f, AD - W - .005f, FF, 0, "sand" ); } Kt( "basin_cabinet", W + .005f, 15.6f, FF, 90 ); Kt( "mirror_round", W + .005f, 15.6f, FF, 90, "oak" ); foreach ( var (x, y) in new[] { (1.8f, 15.6f), (5.5f, 16f), (9.6f, 16f) } ) Kt( "light_flush", x, y, 2.99f, 0, "white", false ); Glow( 5.4f, 15.8f, 2.5f, 8.5f, 1.05f );
	Done();
}
// ======== Swell Burgers, 10 x 11 m: a raked roof lifted towards the sea
void Chips()
{
	if ( !Part( "Burger Stand", v3( 22, -929, YARD ), 0 ) ) return;
	const float CW = 10, CD = 11, FF = .14f, C = 3.2f, EV = 3.5f, PT = .2f, W = WT; var F = v3( 0, 0 ); var R = v3( CW, 0 ); var K = v3( CW, CD ); var L = v3( 0, CD ); float Rz( float y ) => EV + (CD - y) * PT;
	Look( "whitef", "stucco" ); Dr( F, Xp, 4.4f, 1.2f, FF, W, "wooden_door_01a", false, 95, new Color( .75f, .2f, .15f ) ); Win( F, Xp, .7f, FF + .45f, 3.2f, 2.2f, W, "trim", PAINTW, true, 3 ); Win( F, Xp, 6.1f, FF + .45f, 3.2f, 2.2f, W, "trim", PAINTW, true, 3 ); Win( R, Yp, 1.2f, 1, 3.2f, 1.65f, W, "trim", PAINTW, true, 3 ); Win( L, Ym, 6.6f, 1, 3.2f, 1.65f, W, "trim", PAINTW, true, 3 ); Dr( K, Xm, 2, 1.1f, FF, W ); Win( K, Xm, 6, 1.5f, 1.4f, 1, W ); Dr( v3( 0, 6.9f ), Xp, 1, 1.06f, FF, .12f );
	Shell( "stucco", STUC, CW, CD, EV ); Use( "turq" ); Quad( STUC, v3( 0, 0, EV ), v3( CW, 0, EV ), v3( CW, 0, Rz( 0 ) - .2f ), v3( 0, 0, Rz( 0 ) - .2f ) ); Face( STUC, new[] { v3( CW, 0, EV ), v3( CW, CD, EV ), v3( CW, 0, Rz( 0 ) - .2f ) } ); Face( STUC, new[] { v3( 0, CD, EV ), v3( 0, 0, EV ), v3( 0, 0, Rz( 0 ) - .2f ) } ); Plinth( "coral", TILEW, -.3f, .56f, Sides( CW, CD ) );
	Use( "white" ); Roof( PLAST, new[] { v3( -1, -2.4f, Rz( -2.4f ) ), v3( CW + 1, -2.4f, Rz( -2.4f ) ), v3( CW + 1, CD + .7f, Rz( CD + .7f ) ), v3( -1, CD + .7f, Rz( CD + .7f ) ) }, Xp, .3f, PAINTW ); Use( "coral" ); T( PAINTW, v3( -1.03f, -2.43f, Rz( -2.4f ) - .15f ), v3( CW + 1.03f, -2.43f, Rz( -2.4f ) - .15f ), .06f, .36f ); foreach ( float x in new[] { -1.03f, CW + 1.03f } ) T( PAINTW, v3( x, -2.4f, Rz( -2.4f ) - .15f ), v3( x, CD + .7f, Rz( CD + .7f ) - .15f ), .06f, .36f );
	Use( "coral" ); foreach ( var (x, k) in new[] { (.3f, -1), (9.7f, 1) } ) { Rod( STEELP, v3( x, -1.2f, 0 ), v3( x + k * 1.1f, -2.1f, Rz( -2.1f ) - .3f ), .07f, 8 ); Rod( STEELP, v3( x, -1.2f, 0 ), v3( x - k * 1.6f, -2.1f, Rz( -2.1f ) - .3f ), .07f, 8 ); } Burst( v3( 1.6f, -.06f, 4.45f ), .55f, "neony" ); Burst( v3( 8.4f, -.06f, 4.45f ), .55f, "neony" ); Letters( "SHAKES", v3( 5, -.05f, 4.45f ), Xp, .62f, "neonw", NEON, .06f );
	float sz = Rz( -2.3f ); Use( "steel" ); foreach ( float z in new[] { .1f, 1.12f } ) T( STEELP, v3( .4f, -2.2f, sz + z ), v3( 9.6f, -2.2f, sz + z ), .05f, .05f ); foreach ( float x in new[] { .5f, 3.5f, 6.5f, 9.5f } ) { T( STEELP, v3( x, -2.2f, sz - .05f ), v3( x, -2.2f, sz + 1.12f ), .05f, .05f, false ); T( STEELP, v3( x, -1.3f, Rz( -1.3f ) - .02f ), v3( x, -2.2f, sz + 1 ), .04f, .04f, false ); } Letters( "SWELL BURGERS", v3( 5, -2.27f, sz + .62f ), Xp, .92f, "neonp", NEON, .08f );
	Use( "steel" ); Rod( GALV, v3( 4.4f, 9.6f, Rz( 9.6f ) - .1f ), v3( 4.4f, 9.6f, 5f ), .17f, 10 ); Lathe( GALV, v3( 4.4f, 9.6f, 5f ), new[] { (.17f, 0f), (.28f, .12f), (.05f, .32f) }, 10, .8f );
	Rm( W, W, CW - W, 6.9f, FF, C, "white", TILEC, CEILM, 1f, WTILE ); Rm( W, 7.02f, CW - W, CD - W, FF, C, "white", TILEB, CEILM, 1.6f, WTILE ); Strip( 3, 3, C - .02f, false ); Strip( 7, 3, C - .02f, false ); Glow( 5, 3.4f, C - .4f, 8, 1.4f, true ); Glow( 5, 9, C - .4f, 6, 1.1f, true ); ChipFit( FF ); Done();
}
// ======== Aloha Shave Ice, 8 x 9 m: sea-foam boards on lava rock, a lanai and a double-pitched roof
void Ices()
{
	if ( !Part( "Shave Ice", v3( 10, -929, YARD ), 0 ) ) return;
	const float W = WT, IW = 8, ID = 9, FF = .14f, C = 3.1f, EV = 3.55f; var F = v3( 0, 0 ); var R = v3( IW, 0 ); var K = v3( IW, ID ); var L = v3( 0, ID );
	Look( "whitef", "white", 0, false, true ); Dr( F, Xp, 3.4f, 1.2f, FF, W, "wooden_door_01a", false, 95, new Color( .85f, .45f, .35f ) ); Win( F, Xp, .6f, FF + .85f, 2.4f, 1.6f, W, "trim", PAINTW, true, 3 ); Win( F, Xp, 5f, FF + .85f, 2.4f, 1.6f, W, "trim", PAINTW, true, 3 ); Win( R, Yp, 1.6f, 1, 2, 1.5f, W, "trim", PAINTW, true, 3 ); Win( L, Ym, 5.4f, 1, 2, 1.5f, W, "trim", PAINTW, true, 3 ); Dr( K, Xm, 3.2f, 1.1f, FF, W, "wooden_door_01b", true ); Dr( v3( 0, 6.1f ), Xp, 6, 1.06f, FF, .12f );
	Use( "seaf" ); foreach ( var (a, t, l) in Sides( IW, ID ) ) Clap( PAINTW, a, t, .78f, EV - .02f, Full( l ), .2f ); foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (IW, 0, 1, -1), (0, ID, -1, 1), (IW, ID, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, .78f, EV ); Plinth( "lava", LAVA, -.3f, .8f, Sides( IW, ID ) ); HipD( -.05f, IW + .05f, -.05f, ID + .05f, EV, .72f, 1.75f, .85f, .3f, "shake", PAVER );
	foreach ( float x in new[] { -.55f, 2.7f, 5.3f, 8.55f } ) { Carved( x, -1.5f, .1f, 3.08f ); } Use( "white" ); B( PAINTW, -.8f, -1.58f, 3.06f, 8.8f, -1.42f, 3.2f ); Use( "lava" ); foreach ( float x in new[] { -.55f, 8.55f } ) Box( LAVA, v3( x - .3f, -1.75f, -.2f ), v3( x + .3f, -1.25f, .55f ) );
	Use( "white" ); B( PAINTW, 1.7f, -1.66f, 2.55f, 6.3f, -1.6f, 3.1f ); Letters( "ALOHA SHAVE ICE", v3( 4, -1.68f, 2.82f ), Xp, .38f, "inkt", PAINTW, .055f ); Use( "lanai" ); Bx( F, Xp, WOOD, .5f, 3.1f, .86f, .93f, 0, .42f ); Bx( F, Xp, WOOD, 4.9f, 7.5f, .86f, .93f, 0, .42f );
	// the giant paper cone of shave ice on the ridge
	Style( "cone", .97f, .96f, .92f, true, 40 ); Style( "ice1", .95f, .2f, .25f, true, 60 ); Style( "ice2", 1f, .8f, .2f, true, 60 ); Style( "ice3", .2f, .6f, .95f, true, 60 ); Use( "cone" ); Lathe( PLAST, v3( 4, 4.5f, 5.9f ), new[] { (.14f, 0f), (.8f, 1.75f), (.86f, 1.75f), (.86f, 1.82f) }, 16, .8f ); for ( int i = 0; i < 3; i++ ) { Use( "ice" + (i + 1) ); Lathe( PLAST, v3( 4, 4.5f, 7.7f ), new[] { (.84f, 0f), (.98f, .3f), (.9f, .7f), (.66f, 1.05f), (.34f, 1.27f), (0f, 1.35f) }, 6, 1, false, i / 3f, (i + 1) / 3f ); }
	Rm( W, W, IW - W, 6.1f, FF, C, "paper", TILEC, CEILM, 1f, PAINTW ); Rm( W, 6.22f, IW - W, ID - W, FF, C, "white", TILEB, CEILM, 1.4f, WTILE ); foreach ( float x in new[] { 2.4f, 5.6f } ) Hang( x, 2.6f, C ); Glow( 4, 4, C - .4f, 8.5f, 1.4f ); IceFit( FF ); Done();
}
// ======== Long Tide Surf, 9 x 11 m: boarded false front, roll-up shutter, open to the rafters
void Surf()
{
	if ( !Part( "Surf Shop", v3( 35, -929, YARD ), 0 ) ) return;
	const float SW = 9, SD = 11, FF = .14f, EV = 3.6f, PT = .36f, W = .16f, TOP = 5.7f; float rz = EV + 4.5f * PT; var F = v3( 0, 0 ); var R = v3( SW, 0 ); var K = v3( SW, SD ); var L = v3( 0, SD ); Func<float, float> top = s => EV - .02f + MathF.Min( s, SW - s ) * PT;
	Look( "whitef", "white", 0, false, true ); Dr( F, Xp, 3.9f, 1.2f, FF, W, "wooden_door_01a", false, 95, sun ); Win( F, Xp, .7f, FF + .6f, 2.6f, 2f, W, "trim", PAINTW, true, 3 ); Gap( F, Xp, 5.5f, 2.9f, FF, 2.7f, W ); foreach ( float s in new[] { 2f, 6.8f } ) { Win( R, Yp, s, 1.4f, 1.4f, 1.2f, W ); Win( L, Ym, s, 1.4f, 1.4f, 1.2f, W ); } Dr( K, Xm, 4, 1.15f, FF, W, "wooden_door_01b" ); Use( "slab" ); Bx( F, Xp, PALE, 5.5f, 8.4f, 0, FF - .002f, -.2f, 0 );
	foreach ( var (a, t, l, g) in new[] { (F, Xp, SW, 1), (K, Xm, SW, 2), (R, Yp, SD, 0), (L, Ym, SD, 0) } ) { Use( "turq" ); Boards( PAINTW, a, t, l, -.2f, g == 1 ? s => s is > 1.8f and < 7.2f ? TOP : TOP - .75f : g == 2 ? top : _ => EV, .3f ); } Gable( RIB, 0, SW, .2f, SD + .5f, EV, PT, .6f, "tin", .07f, WOOD ); Use( "floor" ); Deck( FLOORW, .02f, .02f, SW - .02f, SD - .02f, FF, true );
	Use( "white" ); foreach ( var (a, b, z) in new[] { (-.05f, 1.8f, TOP - .75f), (1.75f, 7.25f, TOP), (7.2f, 9.05f, TOP - .75f) } ) B( PAINTW, a, -.08f, z - .02f, b, .14f, z + .08f ); foreach ( float x in new[] { 1.8f, 7.2f } ) B( PAINTW, x - .05f, -.06f, TOP - .75f, x + .05f, .1f, TOP );
	Use( "chrome" ); T( GALV, v3( 5.45f, .02f + W + .2f, FF + 2.85f ), v3( 8.45f, W + .22f, FF + 2.85f ), .3f, .3f ); foreach ( float x in new[] { 5.47f, 8.37f } ) B( GALV, x, W, FF, x + .06f, W + .06f, FF + 2.7f ); for ( int i = 0; i < 3; i++ ) B( GALV, 5.53f, .06f, FF + 2.5f + i * .065f, 8.37f, .08f, FF + 2.56f + i * .065f );
	Use( "raw" ); foreach ( float y in new[] { .35f, 3.7f, 7.3f, 10.75f } ) { T( WOOD, v3( W, y, EV - .02f ), v3( SW - W, y, EV - .02f ), .12f, .2f ); foreach ( int k in new[] { -1, 1 } ) T( WOOD, v3( 4.5f + k * 4.4f, y, EV - .08f ), v3( 4.5f, y, rz - .22f ), .12f, .16f ); T( WOOD, v3( 4.5f, y, EV ), v3( 4.5f, y, rz - .28f ), .1f, .1f ); } foreach ( int k in new[] { -1, 1 } ) foreach ( float q in new[] { 1.4f, 3f } ) T( WOOD, v3( 4.5f + k * q, .3f, rz - q * PT - .13f ), v3( 4.5f + k * q, SD - .1f, rz - q * PT - .13f ), .08f, .1f );
	Letters( "LONG TIDE SURF", v3( 4.5f, -.05f, 4.55f ), Xp, .62f, "inkw", PAINTW, .1f, null, .04f ); Awning( .4f, 3.7f, 3.25f, 1.1f, "lemon", "white", 8 );
	// rental boards in a rack by the open shutter, one long board as a sign on the parapet
	LeanBack( Kt( "surfboard_quiver_three", 1.55f, -.52f, .14f, 0, "butter" ), 0, 9 ); Use( "lanai" ); B( WOOD, .2f, -.62f, .14f, 2.8f, -.52f, .26f ); B( WOOD, .2f, -.16f, 1.35f, 2.8f, -.1f, 1.45f );
	foreach ( float y in new[] { 3.7f, 7.3f } ) Hang( 4.5f, y, EV - .12f ); Glow( 4.5f, 5.5f, EV - .5f, 9.5f, 1.5f ); SurfFit( FF ); Done();
}
// ======== Fire station and lifeguard headquarters, 18 x 12 m, Mission style: two arched bays, crew room, tower
void Station()
{
	if ( !Part( "Rescue Station", v3( -110, -874, YARD ), 0 ) ) return;
	const float TW = 18, TD = 12, FF = .14f, C = 4.7f, C1 = 3, TOP = 5.9f, W = .3f; var F = v3( 0, 0 ); var R = v3( TW, 0 ); var K = v3( TW, TD ); var L = v3( 0, TD ); Look( "whitef", "stucco", 0, true );
	foreach ( float s in new[] { .9f, 6.1f } ) { Door( F, Xp, s, 4, FF, 3.9f, W, "trim", PAINTW, false ); ops[^1] = (ops[^1].lo.WithZ( -1 ), ops[^1].hi); } Dr( F, Xp, 14.1f, 1.2f, FF, W, "wooden_door_01a", true, 95, oxide ); Win( F, Xp, 11.8f, 1.1f, 1.6f, 1.4f, W ); Win( F, Xp, 15.8f, 1.1f, 1.4f, 1.4f, W ); foreach ( float s in new[] { 2f, 7.6f } ) Win( R, Yp, s, 1.1f, 1.5f, 1.4f, W ); Look( "whitef", "stucco", .5f ); foreach ( float s in new[] { 2f, 5.4f, 8.8f } ) Win( L, Ym, s, 2.2f, 1.6f, 1.5f, W, "trim", PAINTW, true, 3 ); foreach ( float s in new[] { 9f, 14f } ) Win( K, Xm, s, 2.2f, 1.6f, 1.5f, W, "trim", PAINTW, true, 3 ); Dr( K, Xm, 2.6f, 1.1f, FF, W );
	Dr( v3( 11.4f, 0 ), Ym, -5.2f, 1.06f, FF, .12f ); Dr( v3( 0, 6.4f ), Xp, 15.6f, 1.06f, FF, .12f ); Shell( "stucco", STUC, TW, TD, TOP ); Flat( "stucco", STUC, TW, TD, TOP, 5.1f ); foreach ( float s in new[] { .925f, 6.125f } ) Arcs( F, Xp, "stucco", STUC, s, s + 3.95f, FF + 3.875f, .5f, .036f, -.28f, 10 );
	Mission( 5.5f, 5.4f, TOP, 8.5f, -.001f, .34f, "stucco" ); Letters( "FIRE STATION 4", v3( 5.5f, -.03f, 5.5f ), Xp, .5f, "inkr", PAINTW, .085f, null, .05f ); Use( "redpaint" ); Face( STUC, Enumerable.Range( 0, 16 ).Select( i => v3( 5.5f + .52f * MathF.Cos( i * MathF.Tau / 16 ), -.014f, 7.3f + .52f * MathF.Sin( i * MathF.Tau / 16 ) ) ).ToArray() ); Use( "inkw" ); Bx( F, Xp, PAINTW, 5.4f, 5.6f, 6.95f, 7.65f, .015f, .03f ); Bx( F, Xp, PAINTW, 5.15f, 5.4f, 7.2f, 7.4f, .015f, .03f ); Bx( F, Xp, PAINTW, 5.6f, 5.85f, 7.2f, 7.4f, .015f, .03f );
	Use( "clay" ); Roof( CLAY, new[] { v3( 11.2f, -1.15f, 3.05f ), v3( 18.1f, -1.15f, 3.05f ), v3( 18.1f, -.01f, 3.5f ), v3( 11.2f, -.01f, 3.5f ) }, Xp, .1f ); Use( "lanai" ); foreach ( float x in new[] { 11.4f, 13.6f, 15.7f, 17.9f } ) T( WOOD, v3( x, 0, 2.45f ), v3( x, -1, 2.98f ), .09f, .1f ); Letters( "LIFEGUARD HEADQUARTERS", v3( 14.7f, -.03f, 4.1f ), Xp, .36f, "inkn", PAINTW, .055f, null, .04f );
	foreach ( float s in new[] { .9f, 6.1f } )
	{	// one-piece overhead door with a window row, hung at the head: stands open under the ceiling and swings down to shut
		float a = s + .04f, b = s + 3.96f; const float ya = .345f, yb = .39f, HZ = 3.99f; Lift( "Bay Door", v3( s + 2, ya, HZ ), ("redpaint", () => { foreach ( var (lo, hi) in new[] { (.155f, 1.1f), (1.115f, 2.06f), (3.02f, HZ - .01f) } ) B( PAINTW, a, ya, lo, b, yb, hi ); B( PAINTW, a, ya, 2.075f, b, yb, 2.2f ); B( PAINTW, a, ya, 2.88f, b, yb, 3.005f ); for ( int i = 0; i <= 4; i++ ) { float x = a + (b - a - .12f) * i / 4; B( PAINTW, x, ya, 2.2f, x + .12f, yb, 2.88f ); } }),
			("steel", () => { foreach ( float x in new[] { a + .1f, s + 2, b - .1f } ) B( GALV, x - .03f, yb, .2f, x + .03f, yb + .025f, HZ - .05f ); B( GALV, s + 1.8f, ya - .02f, .5f, s + 2.2f, ya, .54f ); }), ("glass", () => { for ( int i = 0; i < 4; i++ ) { float p = a + (b - a - .12f) * i / 4 + .12f, q = a + (b - a - .12f) * (i + 1) / 4, y = (ya + yb) / 2; Quad( GLASS, v3( p, y, 2.2f ), v3( q, y, 2.2f ), v3( q, y, 2.88f ), v3( p, y, 2.88f ) ); Quad( GLASS, v3( q, y + .003f, 2.2f ), v3( p, y + .003f, 2.2f ), v3( p, y + .003f, 2.88f ), v3( q, y + .003f, 2.88f ) ); } }) );
	}
	Rm( W, W, 11.4f, TD - W, FF, C, "white", CONC, CEILM, 1.6f, WTILE ); Rm( 11.52f, W, TW - W, 6.4f, FF, C1, "cream", TILEB ); Rm( 11.52f, 6.52f, TW - W, TD - W, FF, C1, "white", TILEB, CEILM, 1.6f, WTILE );
	// lookout tower
	var one = new[] { (.65f, 2.35f, 8.75f, 10.5f, .84f) }; foreach ( var (a, t) in new[] { (v3( 14.4f, 8.4f ), Xp), (v3( 17.4f, 8.4f ), Yp), (v3( 17.4f, 11.4f ), Xm), (v3( 14.4f, 11.4f ), Ym) } ) { ArcWall( a, t, 3, 5.05f, 11, .25f, "stucco", false, one ); Use( "white" ); Bx( a, t, PAINTW, -.07f, 3.07f, 8.2f, 8.34f, 0, .08f ); } Use( "terra" ); Deck( PAVER, 14.65f, 8.65f, 17.15f, 11.15f, 8.3f, true ); Use( "white" ); Deck( CEILM, 14.65f, 8.65f, 17.15f, 11.15f, 10.95f, false ); Hip( 14.4f, 17.4f, 8.4f, 11.4f, 11, .5f, .4f, "clay", CLAY );
	foreach ( float x in new[] { 2.9f, 8.1f } ) { Strip( x, 3.6f, C - .02f ); Strip( x, 8.6f, C - .02f ); } Glow( 5.6f, 3.4f, C - .5f, 9, 1.5f, true ); Glow( 5.6f, 9f, C - .5f, 8, 1.3f, true ); Glow( 14.6f, 6.2f, C1 - .4f, 8, 1.2f ); StationFit( FF ); Done();
}
// ======== City hall and library, 16 x 12 m, Mission Revival: clock and bell tower on the south-west corner, arcade towards the square
void TownHall()
{
	if ( !Part( "Town Hall", v3( -148, -874, YARD ), 0 ) ) return;
	const float TW = 16, TD = 12, FF = .14f, C1 = 3.6f, F2 = 3.9f, C2 = 7, F3 = 7.2f, C3 = 10, RF = 7.35f, TOP = 8.1f, TT = 11.4f, TS = 4.4f, W = WT, SX = 1.5f, SY = 10.1f, SZ = 9.8f; var F = v3( 0, 0 ); var R = v3( TW, 0 ); var K = v3( TW, TD ); var L = v3( 0, TD );
	Dr( F, Xp, 9.6f, 1.25f, FF, W, "wooden_door_01a", false, 95, new Color( .2f, .5f, .5f ) ); Look( "timberd", "stucco", .6f ); foreach ( float s in new[] { 5.6f, 7.2f, 12.1f, 13.9f } ) Win( F, Xp, s, FF + .7f, 1.2f, 2.2f, W ); Win( F, Xp, 1.5f, FF + .7f, 1.4f, 2.2f, W ); foreach ( float s in new[] { 2f, 5.4f, 8.6f } ) { Win( R, Yp, s, FF + .9f, 1.2f, 1.9f, W ); Win( L, Ym, s - .4f, FF + .9f, 1.2f, 1.9f, W ); } foreach ( float s in new[] { 9.6f, 12.4f } ) Win( K, Xm, s, FF + 1f, 1.2f, 1.7f, W );
	Look( "timberd", "stucco", 0, true ); foreach ( float s in new[] { 5.6f, 7.6f, 9.7f, 11.9f, 13.9f } ) Win( F, Xp, s, F2 + .7f, 1.2f, 1.7f, W ); Win( F, Xp, 1.6f, F2 + .7f, 1.2f, 1.7f, W ); foreach ( float s in new[] { 2f, 5.4f, 8.6f } ) Win( R, Yp, s, F2 + .7f, 1.2f, 1.7f, W ); foreach ( float s in new[] { 9.6f, 12.4f } ) Win( K, Xm, s, F2 + .7f, 1.2f, 1.7f, W ); Dr( K, Xm, .5f, 1.1f, FF, W ); Look( "timberd", "stucco" ); Win( L, Ym, TD - 2.9f, F3 + .8f, .8f, .9f, W, "trim", PAINTW, false );
	ops.Add( (v3( .2f, 4.15f, F3 - .01f ), v3( 1.3f, 4.45f, 9.55f )) ); Shell( "stucco", STUC, TW, TD, TOP ); Use( "stucco" ); Skin( STUC, v3( 0, 0, TOP ), Xp, TS, TT ); Skin( STUC, v3( TS, 0, RF ), Yp, TS, TT ); Skin( STUC, v3( TS, TS, RF ), Xm, TS, TT ); Skin( STUC, v3( 0, TS, TOP ), Ym, TS, TT ); Plinth( "sand", STUC, -.3f, .55f, Sides( TW, TD ) );
	// flat roof behind parapets; the stair to the clock runs in a tiled block behind the tower
	Use( "bitumen" ); Deck( "roof_bitumen_panels", .25f, .25f, TW - .25f, TD - .25f, RF, true, (0, 0, TS, TS), (0, TS, SX, SY) ); Use( "stucco" ); Skin( STUC, v3( TW - .25f, .25f, RF ), Xm, TW - .25f - TS, TOP ); Skin( STUC, v3( .25f, TD - .25f, RF ), Xp, TW - .5f, TOP ); Skin( STUC, v3( TW - .25f, TD - .25f, RF ), Ym, TD - .5f, TOP ); Skin( STUC, v3( .25f, SY, RF ), Yp, TD - .25f - SY, TOP ); Skin( STUC, v3( 0, SY, TOP ), Ym, SY - TS, SZ ); Skin( STUC, v3( SX, TS, RF ), Yp, SY - TS, SZ ); Skin( STUC, v3( SX, SY, RF ), Xm, SX, SZ ); Face( STUC, new[] { v3( SX, SY, SZ ), v3( 0, SY, SZ ), v3( SX / 2, SY, SZ + .27f ) } ); Gable( CLAY, 0, SX, TS + .01f, SY + .3f, SZ, .4f, .25f, "clay", .08f );
	Use( "white" ); Bx( F, Xp, PAINTW, TS, TW + .08f, TOP, TOP + .1f, -.33f, .1f ); Bx( R, Yp, PAINTW, .33f, TD - .33f, TOP, TOP + .1f, -.33f, .1f ); Bx( K, Xm, PAINTW, -.08f, TW + .08f, TOP, TOP + .1f, -.33f, .1f ); Bx( L, Ym, PAINTW, .33f, TD - SY, TOP, TOP + .1f, -.33f, .1f ); Mission( 10.2f, 4.4f, TOP + .1f, 10.5f, -.001f, .34f, "stucco" ); Letters( "SABLE BEACH CITY HALL", v3( 10.2f, -.03f, 7.4f ), Xp, .46f, "inkn", PAINTW, .075f, null, .05f ); Letters( "LIBRARY", v3( 14, -.03f, 3.5f ), Xp, .3f, "inkn", PAINTW, .05f, null, .04f );
	Use( "turq" ); Face( STUC, Enumerable.Range( 0, 16 ).Select( i => v3( 10.2f + .42f * MathF.Cos( i * MathF.Tau / 16 ), -.013f, 9.45f + .42f * MathF.Sin( i * MathF.Tau / 16 ) ) ).ToArray() );
	// tower: clock faces, open bell stage, tiled dome
	Use( "white" ); foreach ( var (a, t, l) in new[] { (v3( 0, 0 ), Xp, TS), (v3( TS, 0 ), Yp, TS), (v3( TS, TS ), Xm, TS), (v3( 0, TS ), Ym, TS) } ) Bx( a, t, PAINTW, -.12f, l + .12f, TT - .2f, TT, 0, .14f ); const float b0 = .3f, bl = 3.8f, BT = 14.2f; var bell = new[] { (.75f, 3.05f, TT + .55f, 13.8f, 1.13f) }; Use( "terra" ); Deck( PAVER, 0, 0, TS, TS, TT + .002f, true ); foreach ( var (a, t) in new[] { (v3( b0, b0 ), Xp), (v3( b0 + bl, b0 ), Yp), (v3( b0 + bl, b0 + bl ), Xm), (v3( b0, b0 + bl ), Ym) } ) { ArcWall( a, t, bl, TT, BT, .3f, "stucco", false, bell ); Use( "white" ); Bx( a, t, PAINTW, -.1f, bl + .1f, BT - .02f, BT + .14f, -.1f, .12f ); }
	Use( "white" ); Deck( CEILM, b0, b0, b0 + bl, b0 + bl, BT - .03f, false ); Style( "dome", 1, .5f, .32f, true, 60 ); Use( "dome" ); Lathe( PAVER, v3( 2.2f, 2.2f, BT + .1f ), new[] { (1.95f, 0f), (1.9f, .35f), (1.68f, .8f), (1.25f, 1.22f), (.7f, 1.5f), (.25f, 1.6f) }, 16, 3 ); Use( "white" ); Lathe( PAINTW, v3( 2.2f, 2.2f, BT + 1.65f ), new[] { (.3f, 0f), (.3f, .5f), (.4f, .55f), (0f, .95f) }, 8, 1 ); Use( "bronze" ); Lathe( GALV, v3( 2.2f, 2.2f, 12.35f ), new[] { (.5f, 0f), (.42f, .12f), (.3f, .45f), (.24f, .7f), (.1f, .82f), (.05f, 1f) }, 14, .8f ); Use( "lanai" ); T( WOOD, v3( b0, 2.2f, 13.4f ), v3( b0 + bl, 2.2f, 13.4f ), .14f, .16f );
	foreach ( var (a, t) in new[] { (v3( 0, 0 ), Xp), (v3( 0, TS ), Ym) } ) { var n = v3( t.y, -t.x ); Vector3 Q( float r, float ang, float d ) => a + t * (2.2f + r * MathF.Sin( ang )) + n * d + Vector3.Up * (10.05f + r * MathF.Cos( ang )); Use( "clockface" ); Face( PLAST, Enumerable.Range( 0, 24 ).Select( i => Q( .92f, -i * MathF.Tau / 24, .07f ) ).ToArray() ); Use( "black" ); for ( int i = 0; i < 24; i++ ) T( STEELP, Q( .96f, i * MathF.Tau / 24, .05f ), Q( .96f, (i + 1) * MathF.Tau / 24, .05f ), .1f, .1f, false ); for ( int i = 0; i < 12; i++ ) T( STEELP, Q( .74f, i * MathF.Tau / 12, .08f ), Q( .87f, i * MathF.Tau / 12, .08f ), .03f, .05f, false ); T( STEELP, Q( -.1f, 5.24f, .1f ), Q( .5f, 5.24f, .1f ), .03f, .07f ); T( STEELP, Q( -.14f, 1.05f, .12f ), Q( .74f, 1.05f, .12f ), .03f, .05f ); }
	// front portal and the arcade facing the square
	ArcWall( v3( 8.72f, -1.25f ), Xp, 3, -.3f, 3.25f, .3f, "stucco", true, (.5f, 2.5f, -.3f, 2.95f, .95f) ); Use( "clay" ); Roof( CLAY, new[] { v3( 8.5f, -1.5f, 3.3f ), v3( 11.94f, -1.5f, 3.3f ), v3( 11.94f, -.01f, 3.72f ), v3( 8.5f, -.01f, 3.72f ) }, Xp, .08f ); Use( "lanai" ); foreach ( float x in new[] { 8.86f, 11.58f } ) T( WOOD, v3( x, -.95f, 3.12f ), v3( x, 0, 3.12f ), .14f, .16f );
	ArcWall( v3( 18, 0 ), Yp, TD, -.3f, 3.25f, .35f, "stucco", true, Enumerable.Range( 0, 4 ).Select( i => (i * 3 + .3f, i * 3 + 2.7f, -.3f, 2.95f, 1.15f) ).ToArray() ); ArcWall( v3( 16.001f, 0 ), Xp, 1.65f, -.3f, 3.25f, .35f, "stucco", false, (.15f, 1.45f, -.3f, 2.8f, .64f) ); ArcWall( v3( 17.65f, TD ), Xm, 1.65f, -.3f, 3.25f, .35f, "stucco", false, (.2f, 1.5f, -.3f, 2.8f, .64f) ); Use( "clay" ); Roof( CLAY, new[] { v3( 18.4f, -.3f, 3.25f ), v3( 18.4f, TD + .3f, 3.25f ), v3( 16.01f, TD + .3f, 4.1f ), v3( 16.01f, -.3f, 4.1f ) }, Yp, .1f ); Use( "stucco" ); Face( STUC, new[] { v3( 16, 0, 3.24f ), v3( 17.9f, 0, 3.24f ), v3( 16, 0, 3.98f ) } ); Face( STUC, new[] { v3( 17.9f, TD, 3.24f ), v3( 16, TD, 3.24f ), v3( 16, TD, 3.98f ) } ); Use( "slab" ); Box( PALE, v3( 16.03f, -.02f, -.3f ), v3( 18, TD, .139f ) );
	// ground floor library, public stair on the back wall, upper hall
	var well = (9.2f, 10.7f, 13.38f, 11.8f); Rm( W, W, TW - W, TD - W, FF, C1, "cream", TILEC, CEILM, 0, null, well ); Flight( v3( 8.7f, 0, FF ), Xp, 10.72f, 11.78f, (F2 - FF) / 19, .26f, 19, false ); SlopeRail( v3( 8.7f, 10.68f, FF ), v3( 13.38f, 10.68f, F2 ) ); Use( "white" ); Skin( PLAST, v3( 13.38f, 10.7f, C1 ), Xm, 4.18f, F2 ); Skin( PLAST, v3( 9.2f, 10.7f, C1 ), Yp, 1.1f, F2 ); Skin( PLAST, v3( 13.38f, 11.8f, C1 ), Ym, 1.1f, F2 ); Skin( PLAST, v3( 9.2f, 11.8f, C1 ), Xp, 4.18f, F2 );
	Mural( K, Xm, 2.3f, 9.1f, .9f, 3.3f ); Letters( "SABLE BEACH", v3( 10.9f, TD + .03f, 5.2f ), Xm, .95f, "inkt", PAINTW, .13f, null, .05f ); ClockStair( F2, C2, F3, C3 ); Rm( 1.42f, W, TW - W, TD - W, F2, C2, "cream", FLOORK, CEILM, 1f, PAINTW, null, well ); Guard( v3( 9.16f, 10.66f, F2 ), v3( 13.38f, 10.66f, F2 ) ); Guard( v3( 9.16f, 10.66f, F2 ), v3( 9.16f, 11.78f, F2 ) );
	foreach ( float x in new[] { 5f, 11f } ) foreach ( float y in new[] { 3.5f, 8f } ) Hang( x, y, C1 ); foreach ( float x in new[] { 5f, 11.6f } ) Hang( x, 5.5f, C2 ); Glow( 4.6f, 6, C1 - .5f, 9, 1.4f ); Glow( 11.6f, 6, C1 - .5f, 9, 1.4f ); Glow( 8.6f, 6, C2 - .5f, 11, 1.6f ); HallFit( FF, F2 ); Done();
}
// The way up to the clock: a flight behind the upper hall's west wall, entered through a bookcase that stands shut.
void ClockStair( float z, float c, float z3, float c3 )
{
	const float Y0 = 8.6f, Y1 = 9.75f, H = 2.3f; ops.Add( (v3( 1.28f, Y0, z ), v3( 1.44f, Y1, z + H )) ); ops.Add( (v3( .2f, 4.15f, z3 - .01f ), v3( 1.3f, 4.45f, 9.55f )) );
	Use( "raw" ); Skin( WOOD, v3( 1.3f, 9.9f, z ), Ym, 5.5f, 9.6f ); Skin( WOOD, v3( .2f, 4.4f, z ), Yp, 5.5f, 9.6f ); Skin( WOOD, v3( .2f, 9.9f, z ), Xp, 1.1f, 9.6f ); Skin( WOOD, v3( 1.3f, 4.4f, z ), Xm, 1.1f, z3 ); Deck( WOOD, .2f, 4.2f, 1.3f, 7, 9.6f, false ); Deck( WOOD, .2f, 7, 1.3f, 9.9f, 8.6f, false ); Quad( WOOD, v3( .2f, 7, 8.6f ), v3( 1.3f, 7, 8.6f ), v3( 1.3f, 7, 9.6f ), v3( .2f, 7, 9.6f ) ); Use( "floor" ); Deck( FLOORK, .15f, 4.35f, 1.36f, 9.95f, z, true );
	Use( "raw" ); foreach ( var (y, up) in new[] { (Y0, true), (Y1, false) } ) { var f = new[] { v3( 1.3f, y, z ), v3( 1.42f, y, z ), v3( 1.42f, y, z + H ), v3( 1.3f, y, z + H ) }; Face( WOOD, up ? f.Reverse().ToArray() : f ); } Deck( WOOD, 1.3f, Y0, 1.42f, Y1, z + H, false ); Flight( v3( 0, 8.4f, z ), Ym, .22f, 1.28f, (z3 - z) / 17, .25f, 17, true );
	Rm( .2f, .2f, 4.2f, 4.2f, z3, c3, "raw", FLOORK, WOOD ); Use( "floor" ); Deck( FLOORK, .2f, 4.24f, 1.3f, 4.41f, z3, true ); Use( "raw" ); foreach ( var (a, t) in new[] { (v3( 1.3f, 4.2f, z3 ), Yp), (v3( .2f, 4.4f, z3 ), Ym) } ) Skin( WOOD, a, t == Yp ? Yp : Ym, .2f, 9.55f );
	void Shelves( bool books, int part )
	{
		if ( !books ) { foreach ( float y in new[] { Y0 + .01f, Y1 - .05f } ) B( DARK, 1.42f, y, z + .012f, 1.72f, y + .04f, z + H - .01f ); Box( DARK, v3( 1.42f, Y0 + .01f, z + .012f ), v3( 1.44f, Y1 - .01f, z + H - .01f ) ); for ( int i = 0; i <= 5; i++ ) B( DARK, 1.44f, Y0 + .05f, z + .012f + i * .45f, 1.72f, Y1 - .05f, z + .042f + i * .45f ); return; }
		var r = new Random( 77 ); for ( int i = 0; i < 5; i++ ) for ( float s = Y0 + .07f; s < Y1 - .18f; ) { float w = .05f + (float)r.NextDouble() * .07f; int k = r.Next( 3 ); float h = .22f + (float)r.NextDouble() * .1f; if ( k == part ) B( PLAST, 1.45f, s, z + .045f + i * .45f, 1.68f, s + w, z + .045f + i * .45f + h ); s += w + .01f; }
	}
	Leaf( "Bookcase", v3( 1.42f, Y1, z ), 0, 92, ("raw", () => Shelves( false, 0 )), ("books1", () => Shelves( true, 0 )), ("books2", () => Shelves( true, 1 )), ("books3", () => Shelves( true, 2 )) );
	// clockwork, and what somebody keeps up here
	Use( "bronze" ); foreach ( var (x, y, r) in new[] { (2.2f, .75f, .42f), (2.75f, .8f, .24f), (.75f, 2.2f, .3f) } ) Lathe( GALV, v3( x, y, z3 + 1.95f ), new[] { (0f, 0f), (r, 0f), (r, .05f), (0f, .05f) }, 18, .6f ); Rod( GALV, v3( 2.2f, .3f, z3 + 2.4f ), v3( 2.2f, 1.2f, z3 + 2.4f ), .03f, 8 ); Rod( GALV, v3( 2.2f, .75f, z3 ), v3( 2.2f, .75f, z3 + 2.5f ), .035f, 8 ); Use( "raw" ); foreach ( float x in new[] { 1.5f, 3.2f } ) B( DARK, x, .3f, z3, x + .1f, 1.2f, z3 + 1.9f ); B( DARK, 1.5f, .3f, z3 + 1.85f, 3.3f, 1.2f, z3 + 1.93f );
	Kt( "desk_timber_clerk", 3.7f, 2.9f, z3, 270, "dark" ); Pl( "lantern", 3.7f, 2.45f, z3 + .8f, 0, 1, false ); Kt( "chair_bentwood", 2.95f, 2.9f, z3, 82, "black" ); Kt( "crate_slatted", 3.7f, 1.6f, z3, 4, "grey" ); Use( "ochre" ); Box( PLAST, v3( 4.185f, 2.1f, z3 + 1.2f ), v3( 4.2f, 3.7f, z3 + 2f ) ); Sign( "KEEPER'S LOG\n14 NIGHTS NO LIGHT AT THE COVE\nTHEY LAND WHEN THE CLOCK STOPS", v3( 4.178f, 2.9f, z3 + 1.62f ), 180, .035f, new Color( .16f, .08f, .05f ) ); Glow( 2.4f, 2.6f, z3 + 2.2f, 4.5f, 1f );
}
// ======== Walk-in clinic, 12 x 10 m, low mid-century modern: floating flat roof, lava blade wall, wide glass
void Surgery()
{
	if ( !Part( "Surgery", v3( -87, -874, YARD ), 0 ) ) return;
	const float GW = 12, GD = 10, FF = .14f, C = 2.95f, EV = 3.25f, W = WT; var F = v3( 0, 0 ); var K = v3( GW, GD ); var R = v3( GW, 0 ); var L = v3( 0, GD ); Look( "whitef", "stucco" );
	Dr( F, Xp, 5.4f, 1.2f, FF, W, "wooden_door_01a", false, 95, new Color( .2f, .6f, .6f ) ); foreach ( float s in new[] { .8f, 7.6f } ) Win( F, Xp, s, .6f, 3.6f, 2.1f, W, "trim", PAINTW, true, 3 ); Win( R, Yp, 1.4f, 1, 2.4f, 1.6f, W, "trim", PAINTW, true, 3 ); Win( R, Yp, 6.2f, 1.7f, 2.4f, .8f, W, "trim", PAINTW, true, 3 ); Win( L, Ym, 1.8f, 1.7f, 2.4f, .8f, W, "trim", PAINTW, true, 3 ); Win( L, Ym, 6.6f, 1, 2.4f, 1.6f, W, "trim", PAINTW, true, 3 ); foreach ( float s in new[] { 1.6f, 9.2f } ) Win( K, Xm, s, 1.6f, 1.2f, .8f, W ); Dr( K, Xm, 5.4f, 1.1f, FF, W );
	Dr( v3( 0, 4.8f ), Xp, 1.7f, 1.06f, FF, .12f ); Dr( v3( 0, 4.8f ), Xp, 9.2f, 1.06f, FF, .12f ); Gap( v3( 0, 4.8f ), Xp, 5.3f, 1.4f, FF, 2.35f, .12f ); Dr( v3( 7, GD ), Ym, 1.2f, 1.06f, FF, .1f );
	Shell( "stucco", STUC, GW, GD, EV ); Use( "white" ); Box( PAINTW, v3( -1, -1.35f, EV - .02f ), v3( GW + 1, GD + .8f, EV + .3f ) ); Use( "bitumen" ); Deck( "roof_bitumen_panels", -.8f, -1.15f, GW + .8f, GD + .6f, EV + .305f, true ); Use( "lava" ); Box( LAVA, v3( 4.72f, -1.12f, -.3f ), v3( 5.06f, -.001f, 4.5f ) ); 
	Letters( "WALK-IN CLINIC", v3( 9, -1.25f, EV + .62f ), Xp, .56f, "inkt", PAINTW, .085f, null, .06f ); Use( "turq" ); foreach ( float x in new[] { 11.25f, 11.55f, 11.85f, 12.15f, 12.45f } ) B( PAINTW, x, -1.19f, .1f, x + .06f, -1.11f, EV - .02f );
	Rm( W, W, GW - W, 4.8f, FF, C, "white", TILEC ); Rm( W, 4.92f, 4.9f, GD - W, FF, C, "white", TILEB, CEILM, 1.2f, WTILE ); Rm( 5, 4.92f, 7, GD - W, FF, C, "white", TILEB ); Rm( 7.1f, 4.92f, GW - W, GD - W, FF, C, "blue", TILEB ); foreach ( var (x, y) in new[] { (3f, 2.6f), (9f, 2.6f), (2.6f, 7.4f), (9.4f, 7.4f) } ) Strip( x, y, C - .02f, false ); Glow( 6, 2.8f, C - .4f, 8.5f, 1.3f, true ); Glow( 6, 7.6f, C - .4f, 8, 1.2f, true ); SurgeryFit( FF ); Done();
}
// ======== Two-storey beach house, 7 x 9.5 m. kind 0 craftsman, 1 Spanish stucco, 2 Hawaiian plantation
void House2( string name, float x, float y0, int kind, string wall, Color paint )
{
	if ( !Part( name, v3( x, y0, YARD ), 0 ) ) return;
	const float HW = 7, HD = 9.5f, FF = .14f, C1 = 2.84f, F2 = 3.14f, C2 = 5.54f, EV = 5.8f, W = WT; float PT = .42f, rz = EV + 3.5f * PT; var F = v3( 0, 0 ); var R = v3( HW, 0 ); var K = v3( HW, HD ); var L = v3( 0, HD );
	if ( kind == 1 ) Look( "timberd", "stucco", .3f ); else Look( "whitef", "white", 0, false, true ); Dr( F, Xp, 5.64f, 1.06f, FF, W, "wooden_door_01a", true, 94, paint ); Win( F, Xp, 1.2f, FF + .6f, 2.6f, 1.6f, W, "trim", PAINTW, true, 3 ); if ( kind == 1 ) Look( "timberd", "stucco", 0, true ); Win( F, Xp, .9f, F2 + .72f, 1.1f, 1.35f, W ); Win( F, Xp, 4.8f, F2 + .72f, 1.1f, 1.35f, W ); Dr( K, Xm, 5.2f, 1.06f, FF, W, "wooden_door_01b", true ); Win( K, Xm, 2.6f, FF + 1.05f, 1.4f, 1.05f, W ); Win( K, Xm, 1.4f, F2 + .72f, 1.1f, 1.35f, W ); Win( K, Xm, 5.4f, F2 + 1.15f, .7f, .8f, W ); Win( L, Ym, 6, FF + .9f, 1.1f, 1.3f, W ); Win( L, Ym, 6.4f, F2 + .75f, 1, 1.3f, W ); Win( R, Yp, 7.4f, F2 + .75f, 1, 1.3f, W );
	Gap( v3( 0, 5 ), Xp, 1.6f, 1.5f, FF, 2.35f, .12f ); Dr( v3( HW, 6.32f ), Xm, 2.1f, 1.02f, F2, .12f, "wooden_door_01b", true, 95 ); Dr( v3( 2.45f, 0 ), Yp, 7, 1.02f, F2, .1f );
	if ( kind == 1 )
	{
		Shell( wall, STUC, HW, HD, EV ); RoofX( 0, HW, HD, EV, .3f, .5f, .35f, wall, STUC, "clay", CLAY ); Tails( v3( .2f, 0, EV - .2f ), v3( 6.8f, 0, EV - .2f ), v3( 0, -.45f, -.13f ), 1.1f ); ArcWall( v3( 4.95f, -1.15f ), Xp, 2.05f, -.3f, 2.75f, .25f, wall, true, (.4f, 1.75f, -.3f, 2.5f, .6f) ); Use( "clay" ); Roof( CLAY, new[] { v3( 4.75f, -1.35f, 2.78f ), v3( 7.2f, -1.35f, 2.78f ), v3( 7.2f, -.01f, 3.12f ), v3( 4.75f, -.01f, 3.12f ) }, Xp, .08f ); Use( "lanai" ); foreach ( float q in new[] { 5.08f, 6.87f } ) T( WOOD, v3( q, -.9f, 2.66f ), v3( q, 0, 2.66f ), .12f, .14f );
		foreach ( float s in new[] { .9f, 4.8f } ) { Use( "iron" ); foreach ( float z in new[] { F2 + .6f, F2 + 1.25f } ) { T( STEELP, v3( s - .1f, -.32f, z ), v3( s + 1.2f, -.32f, z ), .03f, .03f ); foreach ( float q in new[] { s - .1f, s + 1.2f } ) T( STEELP, v3( q, -.32f, z ), v3( q, 0, z ), .03f, .03f ); } for ( int i = 0; i <= 9; i++ ) T( STEELP, v3( s - .1f + i * .1444f, -.32f, F2 + .6f ), v3( s - .1f + i * .1444f, -.32f, F2 + 1.25f ), .015f, .015f, false ); }
	}
	else
	{
		Use( wall ); bool g = kind == 0; Clap( PAINTW, F, Xp, .5f, g ? rz - .1f : EV, g ? Gab( HW, EV, PT ) : Full( HW ), .24f ); Clap( PAINTW, K, Xm, .5f, g ? rz - .1f : EV, g ? Gab( HW, EV, PT ) : Full( HW ), .4f ); Clap( PAINTW, R, Yp, .5f, EV - .02f, Full( HD ), .4f ); Clap( PAINTW, L, Ym, .5f, EV - .02f, Full( HD ), .4f ); foreach ( var (cx, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (HW, 0, 1, -1), (0, HD, -1, 1), (HW, HD, 1, 1) } ) Corner( PAINTW, cx, y, sx, sy, .5f, EV ); Plinth( g ? "sand" : "lava", g ? STUC : LAVA, -.3f, .52f, Sides( HW, HD ) );
		if ( g ) { Gable( PAVER, 0, HW, -.8f, HD + .5f, EV, PT, .75f, "shake" ); Use( "white" ); foreach ( float q in new[] { .1f, 3.5f, 6.9f } ) { float z = EV - .22f + MathF.Min( q, HW - q ) * PT; T( PAINTW, v3( q, 0, z ), v3( q, -.72f, z ), .11f, .14f ); T( PAINTW, v3( q, 0, z - .6f ), v3( q, -.55f, z - .06f ), .07f, .08f ); } Bx( F, Xp, PAINTW, 3.1f, 3.9f, 6.15f, 6.75f, .03f, .07f ); }
		else HipD( -.03f, HW + .03f, -.03f, HD + .03f, EV + .02f, .62f, .95f, .8f, .28f, "tinroof", RIB );
		// porch across the front, over the inner half of the sidewalk
		Use( g ? "shake" : "tinroof" ); Roof( g ? PAVER : RIB, new[] { v3( -.15f, -1.45f, 2.74f ), v3( 7.15f, -1.45f, 2.74f ), v3( 7.15f, -.04f, 3.1f ), v3( -.15f, -.04f, 3.1f ) }, Xp, .08f ); Use( "white" ); B( PAINTW, -.05f, -1.3f, 2.5f, 7.05f, -1.16f, 2.68f ); foreach ( float q in new[] { .2f, 4.75f, 6.8f } ) if ( g ) { Use( "lava" ); Box( LAVA, v3( q - .2f, -1.43f, -.2f ), v3( q + .2f, -1.03f, .85f ) ); Use( "white" ); T( PAINTW, v3( q, -1.23f, .85f ), v3( q, -1.23f, 2.5f ), .2f, .2f ); } else Carved( q, -1.23f, .1f, 2.5f, .09f );
		Guard( v3( .4f, -1.23f, .1f ), v3( 4.55f, -1.23f, .1f ), .16f, PAINTW, "white" );
	}
	// linings: hall and stair on the east side, living room, kitchen; bedroom, landing room and bathroom above
	string c1 = kind == 0 ? "white" : "cream", c2 = kind == 0 ? "blue" : "white"; Sk( c1, PLAST, v3( 6.8f, W ), Xm, 6.6f, FF, C1 ); Sk( c1, PLAST, v3( W, W ), Yp, 9.1f, FF, C1 ); Sk( c1, PLAST, v3( W, HD - W ), Xp, 6.6f, FF, C1 ); Sk( c1, PLAST, v3( 6.8f, HD - W ), Ym, 9.1f, FF, C2, false ); Sk( c1, PLAST, v3( W, 5 ), Xp, 5.5f, FF, C1 ); Sk( c1, PLAST, v3( 5.7f, 5.12f ), Xm, 5.5f, FF, C1 ); Sk( c1, PLAST, v3( 5.7f, 6.2f ), Ym, 4f, FF, C1 ); Sk( c1, PLAST, v3( 5.8f, 2.2f ), Yp, 4f, FF, C1, false ); Sk( c1, PLAST, v3( 5.7f, 2.2f ), Xp, .1f, FF, C1, false ); Sk( c1, PLAST, v3( 6.8f, 6.22f ), Xm, 1.1f, FF, C1 );
	var well = (5.8f, 2.4f, 6.8f, 6.2f); Use( "floor" ); Deck( FLOORW, .05f, .05f, HW - .05f, 5.06f, FF, true ); Deck( TILEB, .05f, 5.06f, HW - .05f, HD - .05f, FF, true ); Use( "white" ); Deck( CEILM, W, W, HW - W, HD - W, C1, false, well ); Flight( v3( 0, 2.7f, FF ), Yp, 5.8f, 6.8f, .2f, .25f, 15, true ); Use( "raw" ); T( POLISH, v3( 6.74f, 2.7f, 1.2f ), v3( 6.74f, 6.1f, 3.92f ), .05f, .06f );
	Use( "floor" ); Deck( FLOORK, .05f, .05f, HW - .05f, HD - .05f, F2, true, well ); Use( "white" ); Skin( PLAST, v3( 6.8f, 2.4f, C1 ), Xm, 1, C2 ); Skin( PLAST, v3( 5.8f, 2.4f, C1 ), Yp, 3.8f, C2 ); Skin( PLAST, v3( 5.8f, 6.2f, FF ), Xp, 1, F2 ); Deck( CEILM, W, W, HW - W, HD - W, C2, false );
	Sk( c2, PLAST, v3( 6.8f, W ), Xm, 6.6f, F2, C2 ); Sk( c2, PLAST, v3( W, W ), Yp, 9.1f, F2, C2 ); Sk( "white", PLAST, v3( W, HD - W ), Xp, 6.6f, F2, C2 ); Sk( c2, PLAST, v3( 5.7f, 2.3f ), Xp, 1.1f, F2, C2 ); Sk( c2, PLAST, v3( 5.7f, 6.2f ), Ym, 3.9f, F2, C2 ); Sk( c2, PLAST, v3( W, 6.2f ), Xp, 5.5f, F2, C2 ); Sk( "white", PLAST, v3( 5.8f, 6.32f ), Xm, 5.6f, F2, C2 ); Sk( "white", PLAST, v3( 5.8f, 6.2f ), Yp, .12f, F2, C2, false ); Sk( "white", PLAST, v3( 2.45f, 6.32f ), Yp, 2.98f, F2, C2 ); Sk( "white", WTILE, v3( 2.35f, HD - W ), Ym, 2.98f, F2, C2 );
	Hang( 3, 2.7f, C1 ); Hang( 3.4f, 7.2f, C1 ); Hang( 3, 3.4f, C2 ); Glow( 3.4f, 4.6f, C1 - .35f, 7.5f, 1.2f ); Glow( 3.6f, 5.4f, C2 - .35f, 7.5f, 1.1f ); KitchenRun( 2.7f, HD - W, 2.6f, FF ); Kt( "toilet_close", W + .02f, 8.6f, F2, 90 ); Kt( "basin_pedestal", 1.1f, 6.36f, F2, 180 ); Ka( "sofa_loose:denim sofa_club:cream sofa_loose sofa_loose:slate", W + .52f, 2.6f, FF, 90, 60 ); Kt( "table_coffee_plank", W + 1.72f, 2.6f, FF, 90 ); Kt( "tv_trestle", 5.45f, 2.9f, FF, 270 ); Done();
}
// ======== Beach bungalow, 8 x 9.5 m: plantation style with a lanai, or a stucco craftsman with a low gable
void Bungalow( string name, float x, float y0, bool plantation, string wall, Color paint )
{
	if ( !Part( name, v3( x, y0, YARD ), 0 ) ) return;
	const float BW = 8, BD = 9.5f, FF = .14f, C = 2.9f, EV = 3.2f, W = WT, PT = .4f; var F = v3( 0, 0 ); var R = v3( BW, 0 ); var K = v3( BW, BD ); var L = v3( 0, BD ); if ( plantation ) Look( "whitef", "white", 0, false, true ); else Look( "whitef", "white", 0, true );
	Dr( F, Xp, 3.5f, 1.06f, FF, W, "wooden_door_01a", false, 95, paint ); Win( F, Xp, .8f, .85f, 1.9f, 1.55f, W, "trim", PAINTW, true, 3 ); Win( F, Xp, 5.4f, .85f, 1.7f, 1.55f, W ); Win( L, Ym, 2.2f, 1.1f, 1.2f, 1.2f, W ); Win( L, Ym, 6.4f, 1, 1.2f, 1.4f, W ); Win( R, Yp, 1.6f, 1, 1.2f, 1.4f, W ); Win( R, Yp, 5.4f, 1.6f, .6f, .7f, W ); Win( K, Xm, 1, 1, 1.2f, 1.3f, W ); Win( K, Xm, 4.9f, 1.15f, 1.2f, 1.05f, W ); Dr( K, Xm, 6.5f, 1.06f, FF, W );
	Gap( v3( 0, 5 ), Xp, 1.4f, 1.5f, FF, 2.35f, .12f ); foreach ( float y in new[] { 2.9f, 5.1f, 7.2f } ) Dr( v3( 5.02f, 0 ), Yp, y, 1.02f, FF, .12f, null );
	if ( plantation ) { Use( wall ); foreach ( var (a, t, l) in Sides( BW, BD ) ) Clap( PAINTW, a, t, .6f, EV - .02f, Full( l ), t == Xp ? .22f : .38f ); foreach ( var (cx, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (BW, 0, 1, -1), (0, BD, -1, 1), (BW, BD, 1, 1) } ) Corner( PAINTW, cx, y, sx, sy, .6f, EV ); Plinth( "lava", LAVA, -.3f, .62f, Sides( BW, BD ) ); HipD( -.03f, BW + .03f, -.03f, BD + .03f, EV + .02f, .62f, 1.6f, .8f, .36f, "tinroof", RIB ); foreach ( float q in new[] { -.4f, 2.95f, 5.1f, 8.4f } ) Carved( q, -1.35f, .1f, 2.72f, .095f ); Use( "white" ); B( PAINTW, -.6f, -1.42f, 2.7f, 8.6f, -1.28f, 2.84f ); }
	else { Shell( wall, STUC, BW, BD, EV ); Use( wall ); foreach ( var (y, k) in new[] { (0f, false), (BD, true) } ) { var f = new[] { v3( 0, y, EV ), v3( BW, y, EV ), v3( 4, y, EV + 4 * PT - .06f ) }; if ( k ) Array.Reverse( f ); Face( STUC, f ); } Gable( PAVER, 0, BW, -1.55f, BD + .5f, EV, PT, .75f, "shake" ); foreach ( float q in new[] { .1f, 2.9f, 5.2f, 7.9f } ) { Use( "sand" ); Box( STUC, v3( q - .24f, -1.55f, -.2f ), v3( q + .24f, -1.07f, .95f ) ); Use( "white" ); T( PAINTW, v3( q, -1.31f, .95f ), v3( q, -1.31f, EV - .12f ), .22f, .22f ); } Use( "white" ); B( PAINTW, -.2f, -1.4f, EV - .2f, 8.2f, -1.22f, EV - .02f ); Bx( F, Xp, PAINTW, 3.5f, 4.5f, EV + .5f, EV + 1.05f, .01f, .06f ); }
	Rm( W, W, 4.9f, 5, FF, C, "cream", FLOORW ); Rm( W, 5.12f, 4.9f, BD - W, FF, C, "white", TILEB ); Rm( 5.02f, W, BW - W, 4.5f, FF, C, "blue", FLOORK ); Rm( 5.02f, 4.62f, BW - W, 6.5f, FF, C, "white", TILEB, CEILM, 1.2f, WTILE ); Rm( 5.02f, 6.62f, BW - W, BD - W, FF, C, "paper", FLOORK );
	foreach ( var (px, y) in new[] { (2.5f, 2.6f), (2.5f, 7.2f), (6.4f, 2.4f), (6.4f, 8f) } ) Hang( px, y, C ); Glow( 2.6f, 4.4f, C - .4f, 7.5f, 1.2f ); Glow( 6.4f, 5.4f, C - .4f, 7, 1.1f ); KitchenRun( 2, BD - W, 2.05f, FF ); Kt( "toilet_close", BW - W - .02f, 5f, FF, 270 ); Kt( "basin_pedestal", 6.9f, 6.46f, FF ); Ka( "sofa_loose:rust sofa_club:cream sofa_loose:denim sofa_tuxedo:blush", W + .52f, 2.6f, FF, 90, 60 ); Kt( "table_coffee_plank", W + 1.72f, 2.6f, FF, 90 ); Kt( "tv_trestle", 4.65f, 2f, FF, 270 ); Done();
}


// ======== Furniture and fittings
void Table4( float x, float y, float z, bool four = true )
{	// one table and two chairs, a matching set for each house
	var (tb, tv, ch, cv, d) = part.Name switch { "Hotel" => ("table_restaurant_cloth", (string)null, "chair_bentwood", "honey", .84f), "Burger Stand" => ("table_restaurant_square", "red", "chair_stack_shell", "red", .66f), "Shave Ice" => ("table_cafe_round", "white", "chair_bistro", "sky", .64f), "Town Hall" => ("table_modern", "walnut", "chair_visitor_timber", "dark", 1.12f), _ => ("table_restaurant_square", null, "chair_stack_ply", "pale", .66f) };
	Kt( tb, x, y, z, 0, tv ); Kt( ch, x - d, y, z, 94, cv ); Kt( ch, x + d, y, z, 265, cv );
}
void HotelFit( float z, float z2, float z3 )
{
	Counter( v3( 13.7f, 9.4f ), Ym, 2.8f, .6f, 1.08f, "navy", POLISH, z, .9f ); Use( "raw" ); Bx( v3( 16, 9.4f ), Ym, DARK, 0, 2.4f, z + 1.2f, z + 2.2f, 0, .1f ); Use( "bronze" ); for ( int i = 0; i < 12; i++ ) Bx( v3( 16, 9.4f ), Ym, GALV, .2f + (i % 6) * .36f, .26f + (i % 6) * .36f, z + 1.35f + (i / 6) * .4f, z + 1.5f + (i / 6) * .4f, .1f, .12f ); Pl( "books_03", 14f, 8.2f, z + 1.08f, 90, 1, false );
	Rug( 10.6f, .9f, 13.2f, 6.4f, z ); Kt( "sofa_tuxedo", 8.5f, 1.7f, z, 90, "teal" ); Kt( "picture_sea", 8.03f, 6.6f, z, 90, null, false ); Kt( "armchair_tub", 15.2f, 1.4f, z, 250, "navy" );
	foreach ( var (x, y) in new[] { (2.1f, 1.7f), (5.6f, 1.7f), (2.1f, 5.6f) } ) Table4( x, y, z ); KitchenRun( .9f, 13.8f, 1.9f, z ); Kt( "fridge_tall", .54f, 9.2f, z, 90, "steel" ); Counter( v3( 2.6f, 10.4f ), Xp, 2.6f, .8f, .9f, "chrome", GALV, z, .65f );
	Kt( "sofa_tuxedo", 23.32f, 3.6f, z, 270, "white" ); Kt( "armchair_tub", 20.6f, 1.2f, z, 170, "white" ); Kt( "table_coffee_oval", 21.6f, 3.6f, z, 90, "white" ); Rug( 20.4f, 2.3f, 22.4f, 5f, z ); Kt( "picture_trio", 23.77f, 7.2f, z, 270, null, false ); Kt( "toilet_close", 23.77f, 9f, z, 270 ); Kt( "basin_pedestal", 23.77f, 11.4f, z, 270 );
	foreach ( float f in new[] { z2, z3 } ) { Kt( "toilet_close", 23.77f, 9f, f, 270 ); Kt( "basin_pedestal", 23.77f, 12.2f, f, 270 ); foreach ( float x in new[] { 3f, 12f, 21f } ) Hang( x, 7, f + 2.7f ); }
	// three made-up rooms: two on the first floor, one on the second
	foreach ( var (i, f, bed, bv, ns, wr, pic) in new[] { (1, z2, "bed_panel_double", "white_sage", "nightstand_drawers:white", "wardrobe_panel:white", "picture_sea"), (2, z2, "bed_upholstered_double", "oak_blue", "nightstand_round:walnut", "wardrobe_slab:walnut", "picture_trio"), (1, z3, "bed_panel_double", "walnut_rust", "nightstand_drawers:walnut", "wardrobe_panel:walnut", "picture_blocks") } ) { float x = i * 6; Kt( bed, x + 1.22f, 3f, f, 90, bv ); Ka( ns, x + .36f, 1.85f, f, 90 ); Ka( wr, x + 1.2f, 5.68f, f ); Kt( "chair_upholstered", x + 5.3f, 1.2f, f, 250 ); Kt( pic, x + .09f, 3f, f + (pic == "picture_blocks" ? .3f : .05f), 90, null, false ); }
}
void ChipFit( float z )
{
	Counter( v3( .9f, 4.6f ), Xp, 6.4f, .7f, 1.05f, "coral", "wood_trim_03", z, .8f ); Use( "chrome" ); B( GALV, 1.2f, 4.7f, z + 1.05f, 4.6f, 5.2f, z + 1.12f ); foreach ( float x in new[] { 1.25f, 4.5f } ) B( GALV, x, 5.1f, z + 1.1f, x + .05f, 5.15f, z + 1.6f ); B( GALV, 1.2f, 4.75f, z + 1.58f, 4.6f, 5.2f, z + 1.62f ); Kt( "cash_register", 6.4f, 4.95f, z + 1.05f, 180 );
	Use( "dark" ); Bx( v3( 0, 6.9f ), Xp, PAINTW, 3.2f, 7.4f, z + 1.75f, z + 2.75f, 0, .03f ); Sign( "SWELL BURGER 6.50   CHEESE 7.00\nFRIES 3.00   SHAKES 4.50", v3( 5.3f, 6.86f, z + 2.25f ), -90, .085f, new Color( .95f, .92f, .8f ) );
	foreach ( float x in new[] { 1.9f, 8.1f } ) Table4( x, 1.5f, z ); Use( "chrome" ); B( STEELP, 2.5f, 9.9f, z, 6.5f, 10.75f, z + .95f ); B( GALV, 2.48f, 9.86f, z + .95f, 6.52f, 10.78f, z + 1f ); B( GALV, 2.5f, 9.9f, z + 2.1f, 6.5f, 10.78f, z + 2.45f ); Use( "dark" ); foreach ( float x in new[] { 2.7f, 4f, 5.3f } ) Deck( GALV, x, 10f, x + 1f, 10.6f, z + 1.006f, true ); Kt( "fridge_tall", 9.46f, 8.2f, z, 270, "steel" ); Pl( "chestfreezer", 1.15f, 9.4f, z, 0 );
}
void IceFit( float z )
{
	Counter( v3( .9f, 4.1f ), Xp, 4.4f, .7f, 1.05f, "mint", "wood_trim_03", z, .73f ); Use( "chrome" ); B( GALV, 1.1f, 4.2f, z + 1.05f, 4.2f, 4.7f, z + 1.09f ); string[] tubs = { "pink", "lemon", "mint", "biscuit", "scoop", "h1", "cream" }; for ( int i = 0; i < 7; i++ ) { Use( tubs[i] ); Lathe( PLAST, v3( 1.36f + i * .43f, 4.45f, z + 1.07f ), new[] { (.17f, 0f), (.17f, .08f), (.1f, .13f), (0f, .15f) }, 10, .5f ); } Kt( "cash_register", 4.85f, 4.45f, z + 1.05f, 180, "white" );
	Use( "seablue" ); Bx( v3( 0, 6.1f ), Xp, PAINTW, 1.2f, 5.2f, z + 1.6f, z + 2.6f, 0, .03f ); Sign( "RAINBOW ICE 4.50   MANGO 4.00\nPAPAYA SMOOTHIE 6.00", v3( 3.2f, 6.06f, z + 2.1f ), -90, .11f, new Color( .96f, .94f, .86f ) ); foreach ( float x in new[] { 1.7f, 6.4f } ) Table4( x, 1.4f, z ); Pl( "chestfreezer", 1.45f, 8.2f, z, -90 ); Kt( "fridge_retro", .54f, 6.9f, z, 90, "cream" );
}
// standing board leaning on what is behind it (+y)
void Surfboard( float x, float y, float z, float len, string style, float lean ) => LeanBack( Ka( len >= 2.2f ? "surfboard_long_up surfboard_long_up:sky surfboard_long_up:coral surfboard_long_up:foam" : "surfboard_short_up:coral surfboard_fish_up:sky surfboard_short_up:foam surfboard_fish_up surfboard_short_up:white surfboard_fish_up:coral", x, y, z, 0, 8 ), 0, 9 );
void SurfFit( float z )
{
	LeanBack( Kt( "surfboard_quiver", 1.95f, 10.25f, z ), 0, 9 ); for ( int i = 0; i < 2; i++ ) Surfboard( 6.4f + i * .7f, 10.25f, z, 2.3f, "", .35f ); Use( "raw" ); B( WOOD, .3f, 10.05f, z, 3.6f, 10.15f, z + .12f ); B( WOOD, 5.9f, 10.05f, z, 7.6f, 10.15f, z + .12f );
	Counter( v3( 7.0f, 7.8f ), Ym, 2.6f, .6f, .95f, "surf", POLISH, z, .85f ); Kt( "cash_register", 7.3f, 6.2f, z + .95f, 270, "grey" ); Kt( "shelf_shop_gondola", 1.8f, 5.2f, z ); Kt( "shelf_shop_gondola", 3.02f, 5.2f, z, 0, "navy" );
	Use( "steel" ); foreach ( float x in new[] { 1.4f, 3f } ) Rod( GALV, v3( x, 2.6f, z ), v3( x, 2.6f, z + 1.6f ), .02f ); Rod( GALV, v3( 1.4f, 2.6f, z + 1.6f ), v3( 3f, 2.6f, z + 1.6f ), .02f ); for ( int i = 0; i < 4; i++ ) Kt( "wetsuit_hung", 1.65f + i * .37f, 2.6f, z - .08f, 90, i % 2 == 0 ? null : "navy" );
}
void StationFit( float z )
{
	// inshore lifeboat on its trailer in the west bay; the east bay is left clear
	Kt( "boat_trailer", 2.9f, 6.7f, z ); Kt( "boat_tender", 2.9f, 7.6f, z + .56f, 0, "red" );
	Kt( "workbench_steel", 6.2f, 11.3f, z, 0, "red" ); Kt( "locker_tall", 11.38f, 9.6f, z, 270, "red" ); foreach ( float y in new[] { 1.7f, 2.92f } ) Kt( "locker_open_duty", 11.38f, y, z, 270, "red" );
	Table4( 16.4f, 2.6f, z ); KitchenRun( 11.7f, 11.7f, 1.4f, z ); Kt( "toilet_close", 17.67f, 10.8f, z, 270 ); Kt( "basin_pedestal", 17.67f, 8f, z, 270 ); Kt( "sofa_loose", 12.04f, 1.7f, z, 90, "olive" );
}
void HallFit( float z, float z2 )
{
	foreach ( var (y, l) in new[] { (1.2f, 1.5f), (4f, 1.6f), (7.2f, 1.8f) } ) Case( v3( .2f, y ), Yp, l, z, 2.4f ); Case( v3( 15.8f, 5.2f ), Ym, 1.7f, z, 2.4f ); foreach ( float x in new[] { 2.8f, 5.2f } ) { Case( v3( x, 4 ), Yp, 4, z, 1.7f ); Case( v3( x, 8 ), Ym, 4, z, 1.7f ); }
	Counter( v3( 11.6f, 6.6f ), Xp, 2.8f, .6f, 1.05f, "turq", POLISH, z, .9f ); Table4( 7.7f, 2.4f, z ); Pl( "books_03", 7.6f, 2.5f, z + .74f, 20, 1, false ); Kt( "chair_office_task", 13, 8.1f, z, 8, "navy" ); Rug( 9.2f, .7f, 11.2f, 5.4f, z );
	// upper hall: cases along the west wall only, so the rest is clear
	foreach ( var (y, l) in new[] { (.4f, 1.9f), (2.5f, 1.9f), (4.6f, 1.9f), (6.6f, 1.9f) } ) Case( v3( 1.42f, y ), Yp, l, z2, 2.3f );
}
void SurgeryFit( float z )
{
	Counter( v3( 8.6f, 3.4f ), Xp, 2.6f, .6f, 1.05f, "sage", POLISH, z, .85f ); Kt( "chair_office_task", 9.9f, 4.45f, z, -10, "green" ); for ( int i = 0; i < 4; i++ ) Kt( "chair_visitor_timber", .62f, 1 + i * .75f, z, 90, "foam" ); Kt( "table_coffee_plank", 2.4f, 2f, z, 90, "blue" );
	Kt( "desk_writing", 3.6f, 9.2f, z, 0, "white" ); Kt( "chair_office_task", 3.6f, 8.4f, z, 172, "grey" ); Kt( "couch_exam", .62f, 8.72f, z, 0, "teak" ); Kt( "basin_cabinet", .24f, 5.6f, z, 90, "white" ); Kt( "cabinet_steel_doors", 11.25f, 9.78f, z, 0, "white" );
}
Hotel(); Arcade(); Chips(); Ices(); Surf(); Station(); TownHall(); Surgery();
House2( "Cottage 1", -176, -871.6f, 0, "lemonw", navy ); Bungalow( "Cottage 2", -166.8f, -871.7f, true, "seaf", new Color( .85f, .45f, .35f ) ); House2( "Cottage 3", -156.8f, -871.6f, 1, "stucco", teal ); House2( "Cottage 4", -53, -870.6f, 2, "skyb", new Color( .9f, .75f, .35f ) ); House2( "Cottage 5", -44, -870.6f, 0, "coral", new Color( .85f, .85f, .8f ) ); Bungalow( "Cottage 6", -35, -870.2f, false, "stucco", new Color( .2f, .55f, .55f ) );

// ======== Ocean Front Walk, x -198 to 74 without the middle, which harbour.cs builds (world x, y; z above YARD)
void Parasol( float x, float y, float z, string a, string b ) => Ka( "parasol_cafe parasol_cafe:sand parasol_cafe:navy", x, y, z, 11 );
void Lounger( float x, float y, float z, string cloth ) => Ka( "lounger_teak lounger_sling:stripe lounger_teak:sand lounger_sling:coral", x, y, z, 0, 6 );
void Planks( float x0, float y0, float x1, float y1, float z = .14f ) { int n = Math.Max( 1, (int)MathF.Round( (x1 - x0) / .3f ) ); for ( int i = 0; i < n; i++ ) { Use( rng.Next( 3 ) == 0 ? "board2" : "board1" ); float a = x0 + (x1 - x0) * i / n, b = x0 + (x1 - x0) * (i + 1) / n - .012f, u = R01() * 3, v = .13f + R01() * .2f; var c = new[] { v3( a, y0, z ), v3( b, y0, z ), v3( b, y1, z ), v3( a, y1, z ) }; Face( PAINTW, c, c.Select( p => new Vector2( p.y / 2.2f + u, v + (p.x - a) / 2.2f ) ).ToArray() ); } Use( "palet" ); Quad( WOOD, v3( x0, y0, z - .4f ), v3( x1, y0, z - .4f ), v3( x1, y0, z ), v3( x0, y0, z ) ); Quad( WOOD, v3( x1, y0, z - .4f ), v3( x1, y1, z - .4f ), v3( x1, y1, z ), v3( x1, y0, z ) ); Quad( WOOD, v3( x1, y1, z - .4f ), v3( x0, y1, z - .4f ), v3( x0, y1, z ), v3( x1, y1, z ) ); Quad( WOOD, v3( x0, y1, z - .4f ), v3( x0, y0, z - .4f ), v3( x0, y0, z ), v3( x0, y1, z ) ); }
if ( Part( "Promenade", v3( 0, 0, YARD ), 0 ) )
{
	void Run( float a, float b )
	{
		Use( "stucco" ); Box( STUC, v3( a, -941, -2.4f ), v3( b, -940.6f, .59f ) ); Use( "slab" ); Box( PALE, v3( a - .04f, -941.05f, .59f ), v3( b + .04f, -940.53f, .66f ) );
		Use( "lampw" ); int n = Math.Max( 1, (int)MathF.Round( (b - a) / 2.6f ) ); for ( int i = 0; i <= n; i++ ) { float x = Math.Clamp( a + (b - a) * i / n, a + .08f, b - .08f ); T( STEELP, v3( x, -940.93f, .64f ), v3( x, -940.93f, 1.1f ), .035f, .035f, false ); } T( STEELP, v3( a, -940.93f, 1.1f ), v3( b, -940.93f, 1.1f ), .05f, .05f );
	}
	void Down( float g )
	{	// wide steps: nine risers from the walk to the sand at z 12.5
			const float foot = 12.5f - YARD, go = .3f, r = (.14f - foot) / 9; Use( "stucco" ); Box( STUC, v3( g - 3.488f, -941, -3 ), v3( g + 3.488f, -940.612f, .09f ) ); for ( int k = 1; k < 9; k++ ) Box( STUC, v3( g - 3.5f, -941 - k * go, -3 ), v3( g + 3.5f, -941 - (k - 1) * go, .095f - k * r ) );
			Planks( g - 3.5f, -941.02f, g + 3.5f, -940.6f ); for ( int k = 1; k < 9; k++ ) { Use( rng.Next( 3 ) == 0 ? "board2" : "board1" ); foreach ( int q in new[] { 0, 1 } ) B( PAINTW, g - 3.5f + q * 3.505f, -941.02f - k * go, .095f - k * r, g - .005f + q * 3.505f, -941.03f - (k - 1) * go, .14f - k * r ); }
			Use( "stucco" ); foreach ( int k in new[] { -1, 1 } ) Box( STUC, v3( g + k * 3.7f - .2f, -943.4f, -3 ), v3( g + k * 3.7f + .2f, -941, .59f ) );
		Use( "lampw" ); T( STEELP, v3( g, -941, 1.05f ), v3( g, -943.4f, 1.05f + foot ), .05f, .05f ); foreach ( float q in new[] { 0f, 1.2f, 2.35f } ) T( STEELP, v3( g, -941 - q, .1f - q * .72f ), v3( g, -941 - q, 1.05f - q * .67f ), .045f, .045f, false );
	}
	void Slope( float x0, int k )
	{	// ramp against the sea face of the wall: landing at x0, then 10.5 m down to the sand
		float foot = 12.45f - YARD, a = x0 + k * 1.8f, b = a + k * 10.5f; const float y0 = -943.2f, y1 = -941.05f; Planks( MathF.Min( x0, a ), y0, MathF.Max( x0, a ), -940.6f ); Use( "stucco" ); float xi = x0 + k * .012f; Box( STUC, v3( MathF.Min( xi, a ), y0 + .012f, -2.4f ), v3( MathF.Max( xi, a ), -940.612f, .1f ) );
		void Fc( string m, params Vector3[] f ) { if ( k < 0 ) Array.Reverse( f ); Face( m, f ); } for ( int i = 0; i < 4; i++ ) { float p = a + (b - a) * i / 4, q = a + (b - a) * (i + 1) / 4, zp = .139f + (foot - .139f) * i / 4, zq = .139f + (foot - .139f) * (i + 1) / 4; for ( int n = 0; n < 9; n++ ) { Use( rng.Next( 3 ) == 0 ? "board2" : "board1" ); float u0 = p + (q - p) * n / 9, u1 = p + (q - p) * (n + 1) / 9 - k * .012f, w0 = zp + (zq - zp) * n / 9, w1 = zp + (zq - zp) * (n + 1) / 9, tu = R01() * 3, tv = .13f + R01() * .2f; var bf = new[] { v3( u0, y0, w0 ), v3( u1, y0, w1 ), v3( u1, y1, w1 ), v3( u0, y1, w0 ) }; var bt = new Vector2[] { new( tu, tv ), new( tu, tv + .13f ), new( tu + .98f, tv + .13f ), new( tu + .98f, tv ) }; if ( k < 0 ) { Array.Reverse( bf ); Array.Reverse( bt ); } Face( PAINTW, bf, bt ); } Use( "palet" ); Fc( WOOD, v3( p, y0, zp - .03f ), v3( q, y0, zq - .03f ), v3( q, y1, zq - .03f ), v3( p, y1, zp - .03f ) ); Use( "stucco" ); Fc( STUC, v3( p, y0, -2.4f ), v3( q, y0, -2.4f ), v3( q, y0, zq ), v3( p, y0, zp ) ); }
		Use( "lampw" ); foreach ( float z in new[] { .55f, 1f } ) { T( STEELP, v3( x0, y0 + .06f, .14f + z ), v3( a, y0 + .06f, .14f + z ), .05f, .05f ); T( STEELP, v3( a, y0 + .06f, .14f + z ), v3( b, y0 + .06f, foot + z ), .05f, .05f ); T( STEELP, v3( x0 + k * .05f, y0 + .06f, .14f + z ), v3( x0 + k * .05f, -941.05f, .14f + z ), .05f, .05f ); } for ( int i = 0; i <= 5; i++ ) { float p = a + (b - a) * i / 5, z = .14f + (foot - .14f) * i / 5; T( STEELP, v3( p, y0 + .06f, z - .1f ), v3( p, y0 + .06f, z + 1f ), .045f, .045f, false ); } T( STEELP, v3( x0 + k * .05f, y0 + .06f, .1f ), v3( x0 + k * .05f, y0 + .06f, 1.14f ), .045f, .045f, false );
	}
	foreach ( var (a, b) in new[] { (-190f, -179f), (-177.2f, -173.9f), (-166.1f, -143.5f), (-136.5f, -113f), (6f, 41.1f), (48.9f, 50f), (51.8f, 66.8f) } ) Run( a, b ); Down( -170 ); Down( 45 ); Slope( -177.2f, -1 ); Slope( 50, 1 );
	// one white boardwalk from the wall to the bike path; the board grid starts at x -198 and x 4 in steps of 0.30 m, so harbour.cs can carry it on at x -108 and x 4
	Planks( -198, -940.6f, -178.2f, -934.9f ); Planks( -178.2f, -940.6f, -108, -937.3f ); Planks( 4, -940.6f, 74, -937.3f );
	foreach ( var (x0, x1) in new[] { (-178.2f, -108f), (4f, 74f) } )
	{
		int n = (int)MathF.Round( (x1 - x0) / 5 ); Use( "bike" ); for ( int i = 0; i < n; i++ ) { float a = x0 + (x1 - x0) * i / n, b = x0 + (x1 - x0) * (i + 1) / n; Box( PALE, v3( a, -937.3f, -.3f ), v3( b - .006f, -934.9f, .14f ) ); }
		Use( "mark" ); foreach ( float y in new[] { -937.2f, -935.1f } ) Quad( PLAST, v3( x0 + .1f, y, .149f ), v3( x1 - .1f, y, .149f ), v3( x1 - .1f, y + .1f, .149f ), v3( x0 + .1f, y + .1f, .149f ) ); Use( "yel" ); for ( float x = x0 + 1; x < x1 - 1; x += 3 ) Quad( PLAST, v3( x, -936.15f, .149f ), v3( x + 1, -936.15f, .149f ), v3( x + 1, -936.06f, .149f ), v3( x, -936.06f, .149f ) );
		foreach ( float x in new[] { x0 + 6, x1 - 6 } ) foreach ( int k in new[] { -1, 1 } ) { float y = -936.1f + k * .55f; Letters( "BIKES", v3( x, y, .15f ), k > 0 ? Yp : Ym, .55f, "inkw", PLAST, .06f, k > 0 ? Xm : Xp, .008f ); }
	}
	// the pier opening, level with the walk, between two white posts with lamps
	Planks( -143.5f, -941, -136.5f, -940.6f ); Use( "stucco" ); Box( STUC, v3( -143.488f, -940.988f, -3 ), v3( -136.512f, -940.612f, .1f ) ); foreach ( float x in new[] { -143.8f, -136.2f } ) { Use( "stucco" ); Box( STUC, v3( x - .3f, -941.08f, -2.4f ), v3( x + .3f, -940.45f, 1.3f ) ); Use( "slab" ); Box( PALE, v3( x - .36f, -941.14f, 1.3f ), v3( x + .36f, -940.39f, 1.4f ) ); Use( "globe" ); Lathe( NEON, v3( x, -940.76f, 1.4f ), new[] { (.07f, 0f), (.2f, .12f), (.2f, .3f), (0f, .42f) }, 10, 1 ); }
	// terraces behind the bike path
	Slabs( -178.2f, -934.9f, -172, -929, .14f, 3 ); Slabs( -172, -934.9f, -147, -929, .14f, 2.8f ); Slabs( -147, -934.9f, -133, -929, .14f, 2.8f ); Slabs( -133, -934.9f, -108, -929, .14f, 2.8f ); Slabs( 4, -934.9f, 10, -929, .14f, 3 ); Planks( 10, -934.9f, 32.8f, -929 ); Slabs( 32.8f, -934.9f, 48, -929, .14f, 3 ); Field2( -145, -929, -135, -887, 3, new[] { -891.5f, -900f, -911f, -920f }.SelectMany( y => new[] { V2( -143.9f, y ), V2( -136.1f, y ) } ).ToArray() );
	// Beach Walk (west) and Tide Walk (east): two pale ways from the street to the sand, and the lane behind the shops
	Slabs( -177, -929, -174.2f, -886.9f, .14f, 2.8f ); Slabs( 5, -929, 7.8f, -886.9f, .14f, 2.8f ); Slabs( 7.8f, -917.9f, 46, -911.6f, .14f, 3.1f ); Slabs( 45.2f, -929, 48, -917.9f, .14f, 2.8f ); Slabs( 46, -917.9f, 48.8f, -887, .14f, 2.8f );
	foreach ( var (x, lit) in new[] { (-190f, false), (-162f, true), (-128f, true), (13f, true), (36f, true), (62f, false) } ) Globes( x, -937.85f, 0, 1, lit ); foreach ( float x in new[] { -195f, -186f, -155f, -149f, -131f, -122f, 18f, 27f, 57f, 70f } ) Bench( x, -938.05f, .14f, -90 ); foreach ( float x in new[] { -152f, -118f, 22.5f } ) Bin( x, -937.8f, .14f );
	Shower( -165f, -940.1f + .3f ); Shower( 40f, -939.8f ); BikeRack( -148.4f, -934f, 5 ); BikeRack( 34f, -934.2f, 5 ); Cruiser( -148f, -934f, "turq", true ); Cruiser( -146.4f, -934f, "coral", false ); Cruiser( 34.4f, -934.2f, "lemon", true ); Cruiser( 36.8f, -934.2f, "seaf", false );
	foreach ( var (x, y) in new[] { (14f, -932.6f), (18.4f, -932.6f), (24.2f, -933f), (29.6f, -933f), (-168f, -933.6f), (-151f, -933.6f) } ) Ka( "picnic_long picnic_round:turq picnic_long:grey picnic_round:sand", x, y, .14f, 0, 9 ); Parasol( -165.2f, -933.7f, .14f, "coral", "white" ); Parasol( -154.2f, -933.7f, .14f, "turq", "white" ); foreach ( var (x, s) in new[] { (-166f, "coral"), (-164.4f, "coral"), (-155f, "turq"), (-153.4f, "turq") } ) Lounger( x, -933.6f, .14f, s );
	Sail( "sail", v3( 11, -934.6f, 3.4f ), v3( 21, -934.6f, 2.9f ), v3( 21, -930.9f, 3.5f ), v3( 11, -930.9f, 3f ) ); Sail( "sail2", v3( -197, -940.3f, 3.1f ), v3( -191.5f, -940.3f, 3.5f ), v3( -191.5f, -935.3f, 3.1f ), v3( -197, -935.3f, 3.5f ) );
	// sand blown over the paving at the openings and against the wall
	foreach ( var (x, y, a, b) in new[] { (-170f, -940f, 3.2f, .7f), (-177.9f, -939.9f, 1.2f, .9f), (-140f, -939.8f, 3f, .8f), (-124f, -940.4f, 4f, .3f), (-158f, -940.4f, 5f, .25f), (45f, -940f, 3.1f, .7f), (50.8f, -939.8f, 1.1f, .9f), (70.8f, -939.8f, 3f, .9f), (30f, -940.4f, 6f, .25f), (12f, -940.4f, 4f, .25f), (-175.6f, -932f, 1.1f, 2f), (6.4f, -925f, .9f, 2.6f), (60f, -934.5f, 5f, .5f) } ) Drift( x, y, a, b ); Ropes( v3( -198, -940.7f ), v3( -190.2f, -940.7f ) ); Ropes( v3( -198, -940.6f ), v3( -198, -935f ) ); Done();
}


// ======== Ground pieces for the streets and yards (world x, y; z above YARD)
// Empty tree well: recessed sand inside a thin pale curb. The palms themselves are placed by the lead.
void Well( float x, float y ) { wells.Add( V2( x, y ) ); Use( "sandy" ); Deck( SAND, x - .58f, y - .58f, x + .58f, y + .58f, .08f, true ); Use( "kerbp" ); foreach ( int k in new[] { -1, 1 } ) { Box( PALE, v3( x + k * .555f - .04f, y - .595f, -.3f ), v3( x + k * .555f + .04f, y + .595f, .15f ) ); Box( PALE, v3( x - .515f, y + k * .555f - .04f, -.3f ), v3( x + .515f, y + k * .555f + .04f, .15f ) ); } }
float[] Breaks( float a, float b, IEnumerable<float> mids, float cell ) { var s = new SortedSet<float> { a, b }; foreach ( float c in mids.Distinct() ) { if ( c - .6f > a && c - .6f < b ) s.Add( c - .6f ); if ( c + .6f > a && c + .6f < b ) s.Add( c + .6f ); } var q = s.ToArray(); var r = new List<float>(); for ( int i = 0; i + 1 < q.Length; i++ ) { int n = Math.Max( 1, (int)MathF.Round( (q[i + 1] - q[i]) / cell ) ); for ( int k = 0; k < n; k++ ) r.Add( q[i] + (q[i + 1] - q[i]) * k / n ); } r.Add( b ); return r.ToArray(); }
// Pale paving with tree wells left out of it
void Field2( float x0, float y0, float x1, float y1, float cell, params Vector2[] w )
{
	var xs = Breaks( x0, x1, w.Select( p => p.x ), cell ); var ys = Breaks( y0, y1, w.Select( p => p.y ), cell ); for ( int i = 0; i + 1 < xs.Length; i++ ) for ( int j = 0; j + 1 < ys.Length; j++ ) { float mx = (xs[i] + xs[i + 1]) / 2, my = (ys[j] + ys[j + 1]) / 2; if ( w.Any( p => MathF.Abs( p.x - mx ) < .59f && MathF.Abs( p.y - my ) < .59f ) ) continue; Use( "slab" ); Box( PALE, v3( xs[i] + .006f, ys[j] + .006f, -.16f ), v3( xs[i + 1] - .006f, ys[j + 1] - .006f, .14f ) ); }
	foreach ( var p in w ) Well( p.x, p.y );
}
// Boards laid across a path that runs along x
void PlanksX( float x0, float y0, float x1, float y1, float z = .14f ) { int n = Math.Max( 1, (int)MathF.Round( (y1 - y0) / .3f ) ); for ( int i = 0; i < n; i++ ) { Use( rng.Next( 3 ) == 0 ? "board2" : "board1" ); float a = y0 + (y1 - y0) * i / n, b = y0 + (y1 - y0) * (i + 1) / n - .012f, u = R01() * 3, v = .13f + R01() * .2f; var c = new[] { v3( x0, a, z ), v3( x1, a, z ), v3( x1, b, z ), v3( x0, b, z ) }; Face( PAINTW, c, c.Select( p => new Vector2( p.x / 2.2f + u, v + (p.y - a) / 2.2f ) ).ToArray() ); } Use( "palet" ); foreach ( var (a, t, l) in new[] { (v3( x0, y0 ), Xp, x1 - x0), (v3( x1, y0 ), Yp, y1 - y0), (v3( x1, y1 ), Xm, x1 - x0), (v3( x0, y1 ), Ym, y1 - y0) } ) { var e = a + t * l; Quad( WOOD, a.WithZ( z - .3f ), e.WithZ( z - .3f ), e.WithZ( z ), a.WithZ( z ) ); } }
// Timber path across the dunes: boards on two rails, always laid across the walking direction
void Trail( float x0, float y0, float x1, float y1 ) { bool ax = x1 - x0 > y1 - y0; if ( ax ) { int n = Math.Max( 1, (int)MathF.Round( (x1 - x0) / .3f ) ); Planks( x0, y0, x1, y1 ); } else PlanksX( x0, y0, x1, y1 ); }
// Sand banked up from the ground to the edge of paving, ragged on the low side; (dx, dy) points away from the paving
void Apron( Vector3 a, Vector3 b, Vector3 away, float w = 1.3f ) { Use( "drift" ); float l = (b - a).Length; int n = Math.Max( 1, (int)(l / 1.1f) ); Vector3 P( int i, bool low ) { var p = Vector3.Lerp( a, b, (float)i / n ); return low ? (p + away * (w * (.6f + .6f * N1( p.x * .7f + p.y * 1.3f )))).WithZ( -.075f ) : p.WithZ( .128f ); } for ( int i = 0; i < n; i++ ) { var f = new[] { P( i, false ), P( i, true ), P( i + 1, true ), P( i + 1, false ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) Array.Reverse( f ); Face( SAND, f ); } }
void LowWall( Vector3 a, Vector3 b, float h = .55f, string style = "stucco", string m = STUC, float w = .24f ) { var lo = v3( MathF.Min( a.x, b.x ) - (a.x == b.x ? w / 2 : 0), MathF.Min( a.y, b.y ) - (a.y == b.y ? w / 2 : 0), -.35f ); var hi = v3( MathF.Max( a.x, b.x ) + (a.x == b.x ? w / 2 : 0), MathF.Max( a.y, b.y ) + (a.y == b.y ? w / 2 : 0), h ); Use( style ); Box( m, lo, hi ); if ( style == "stucco" ) { Use( "slab" ); Box( PALE, v3( lo.x - .04f, lo.y - .04f, h ), v3( hi.x + .04f, hi.y + .04f, h + .06f ) ); } }
void Bed( float x0, float y0, float x1, float y1, float gap = 1.1f, float r = .5f ) { bool ax = x1 - x0 > y1 - y0; float l = ax ? x1 - x0 : y1 - y0, c = ax ? (y0 + y1) / 2 : (x0 + x1) / 2, w = (ax ? y1 - y0 : x1 - x0) / 2; int n = Math.Max( 1, (int)(l / gap) ); for ( int i = 0; i < n; i++ ) { float s = (i + .5f) * l / n + Rr( -.2f, .2f ), o = Rr( -1, 1 ) * MathF.Max( 0, w - r * .7f ); Agave( ax ? x0 + s : c + o, ax ? c + o : y0 + s, -.02f, r * Rr( .7f, 1.15f ) ); } }
void Stones( float x, float y, params float[] r ) { float a = x * 1.7f; foreach ( float q in r ) { Use( "lava" ); Lathe( LAVA, v3( x + MathF.Cos( a ) * q * 1.5f, y + MathF.Sin( a ) * q * 1.5f, -.15f ), new[] { (q * .9f, 0f), (q, .25f * q + .1f), (q * .62f, .62f * q + .14f), (0f, .7f * q + .16f) }, 7, 1.4f ); a += 2.3f; } }
// Slatted beach chair at x, y looking along yaw degrees
void Adir( float x, float y, float yaw, string style, float z = .14f ) => Kt( "chair_adirondack", x, y, z, yaw + 90, style switch { "coral" => "coral", "turq" => "turq", "lemon" => "butter", "seablue" => "weathered", _ => null } );
void Cooler( float x, float y, string style, float z = .14f ) => Ka( "cooler_hard cooler_wheeled:foam cooler_hard:turq cooler_wheeled:coral cooler_hard:sky", x, y, z, x * 37 % 40 - 20, 40 );
void WetRail( float x0, float x1, float y ) { Use( "lampw" ); foreach ( float x in new[] { x0, x1 } ) Rod( GALV, v3( x, y, -.2f ), v3( x, y, 1.7f ), .025f ); Rod( GALV, v3( x0, y, 1.7f ), v3( x1, y, 1.7f ), .025f ); foreach ( int k in new[] { 0, 1 } ) Kt( "wetsuit_hung", x0 + (x1 - x0) * (.27f + k * .46f), y, 0, 0, k == 0 ? null : "navy" ); }
void FirePit( float x, float y ) => Kt( "fire_ring_stone", x, y, -.05f );
// For-lease board facing the street to the north
void Lease( int n, float x, float y ) { Use( "white" ); foreach ( int k in new[] { -1, 1 } ) T( PAINTW, v3( x + k * 1.05f, y, -.4f ), v3( x + k * 1.05f, y, 2.15f ), .1f, .1f ); B( PAINTW, x - 1.2f, y + .05f, .95f, x + 1.2f, y + .09f, 2.05f ); foreach ( int k in new[] { -1, 1 } ) { var t = k > 0 ? Xm : Xp; float d = y + (k > 0 ? .1f : .04f); if ( k < 0 ) continue; Letters( "LOT " + n, v3( x, d, 1.75f ), t, .4f, "inkn", PAINTW, .06f, null, .02f ); Letters( "FOR LEASE", v3( x, d, 1.25f ), t, .36f, "inkr", PAINTW, .055f, null, .02f ); } }
void StreetSign( float x, float y, string alongX, string alongY ) { Kt( "sign_street_pole", x, y, 0 ); void Blade( string s, bool ax, float z ) { foreach ( int k in new[] { -1, 1 } ) { var t = ax ? (k < 0 ? Xp : Xm) : (k > 0 ? Yp : Ym); var c = ax ? v3( x, y + k * .044f, z ) : v3( x + k * .044f, y, z ); Use( "signg" ); if ( ax ) B( PAINTW, x - .65f, y + k * .040f - .004f, z - .105f, x + .65f, y + k * .040f + .004f, z + .105f ); else B( PAINTW, x + k * .040f - .004f, y - .65f, z - .105f, x + k * .040f + .004f, y + .65f, z + .105f ); /* a plate on either side of the pole, so that it hides no letter */ Letters( s, c, t, .15f, "inkw", PAINTW, .024f, null, .008f ); } } if ( alongX != null ) Blade( alongX, true, 2.7f ); if ( alongY != null ) Blade( alongY, false, 2.46f ); }
Style( "thatch", .82f, .66f, .4f, false, 0 ); Style( "thatchin", .42f, .31f, .18f, false, 0, false ); Style( "lot", .66f, .66f, .64f, true, 0, false );
// Thatch on the slope a,b (eaves) to d,c (top), as in beach.cs
void Thatch( Vector3 a, Vector3 b, Vector3 c, Vector3 d, int courses, float strip = .45f )
{
	var n = Vector3.Cross( b - a, d - a ).Normal; if ( n.z < 0 ) n = -n; Use( "thatchin" ); var un = new[] { a, b, c, d }; if ( Vector3.Dot( Vector3.Cross( b - a, c - a ), n ) > 0 ) Array.Reverse( un ); Face( WOOD, un ); Vector3 P( float u, float v ) => Vector3.Lerp( Vector3.Lerp( a, b, u ), Vector3.Lerp( d, c, u ), v ); Use( "thatch" ); float run = ((d + c) / 2 - (a + b) / 2).Length;
	for ( int k = 0; k < courses; k++ ) { float v0 = (float)k / courses, v1 = MathF.Min( 1, (k + 1.25f) / courses ), wide = (P( 1, v0 ) - P( 0, v0 )).Length; int q = Math.Max( 1, (int)MathF.Round( wide / strip ) );
		for ( int i = 0; i < q; i++ ) { float u0 = (float)i / q, u1 = (i + 1f) / q, j0 = Rr( .03f, .2f ), j1 = Rr( .03f, .2f ), lift = Rr( .07f, .12f ), s0 = R01() * 2, g = .13f + R01() * .2f; var down = (P( u0, 0 ) - P( u0, 1 )).Normal; var p = new[] { P( u0, v0 ) + down * j0 + n * lift, P( u1, v0 ) + down * j1 + n * lift, P( u1, v1 ) + n * .015f, P( u0, v1 ) + n * .015f }; var t = new Vector2[] { new( s0, g ), new( s0, g + strip / 2.6f ), new( s0 + run / courses / 1.4f, g + strip / 2.6f ), new( s0 + run / courses / 1.4f, g ) }; if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), n ) < 0 ) { Array.Reverse( p ); Array.Reverse( t ); } Face( WOOD, p, t ); if ( k == 0 ) Face( WOOD, p.Reverse().ToArray(), t.Reverse().ToArray() ); } }
}
// Shade hut: four carved posts, plates, hipped thatch. h is the half size between the posts.
void Hut( float x, float y, float h )
{
	foreach ( int i in new[] { -1, 1 } ) foreach ( int j in new[] { -1, 1 } ) Carved( x + i * h, y + j * h, .1f, 2.5f, .1f ); Use( "lanai" ); foreach ( int k in new[] { -1, 1 } ) { T( WOOD, v3( x - h - .3f, y + k * h, 2.58f ), v3( x + h + .3f, y + k * h, 2.58f ), .12f, .16f ); T( WOOD, v3( x + k * h, y - h - .3f, 2.74f ), v3( x + k * h, y + h + .3f, 2.74f ), .12f, .16f ); }
	float e = h + .85f, t = .22f, z0 = 2.35f, z1 = 2.8f + h * .75f; var lo = new[] { v3( x - e, y - e, z0 ), v3( x + e, y - e, z0 ), v3( x + e, y + e, z0 ), v3( x - e, y + e, z0 ) }; var hi = new[] { v3( x - t, y - t, z1 ), v3( x + t, y - t, z1 ), v3( x + t, y + t, z1 ), v3( x - t, y + t, z1 ) }; for ( int i = 0; i < 4; i++ ) Thatch( lo[i], lo[(i + 1) % 4], hi[(i + 1) % 4], hi[i], 6 ); Use( "thatch" ); Lathe( WOOD, v3( x, y, z1 - .12f ), new[] { (.42f, 0f), (.3f, .22f), (.1f, .42f), (0f, .44f) }, 8, 1 );
}

// ======== Strand Street: pale sidewalks and kerbs that follow the road, tree wells, crossings, signs and lamps
if ( Part( "Strand Street", v3( 0, 0, YARD ), 0 ) )
{
	float Crown( float d ) => .1f - MathF.Min( 3.8f, d ) * .017f; float Kb( float x, int side ) => StrandY( x ) + side * 3.72f; float[] cross = { -175.6f, -140f, -73.5f, -54.5f, 6.4f, 38f };
	void Walk( float x0, float x1, int side, float outer, float[] w, params (float a, float b)[] red )
	{
		var mids = w.Where( q => q > x0 && q < x1 ).ToArray(); var cut = new SortedSet<float>( Breaks( x0, x1, mids, 2.6f ) ); foreach ( var (a, b) in red ) { if ( a > x0 && a < x1 ) cut.Add( a ); if ( b > x0 && b < x1 ) cut.Add( b ); } var c = cut.ToArray();
		for ( int i = 0; i + 1 < c.Length; i++ )
		{
			float a = c[i], b = c[i + 1]; if ( b - a < .03f ) continue; float m = (a + b) / 2, ya = Kb( a, side ), yb = Kb( b, side ); bool well = mids.Any( q => MathF.Abs( q - m ) < .59f ), rd = red.Any( r => m > r.a && m < r.b ); float g = well ? 1.36f : .16f; Vector3[] Fl( params Vector3[] p ) => side > 0 ? p : p.Reverse().ToArray();
			Use( "slab" ); Face( PALE, Fl( v3( a + .006f, ya + side * g, .14f ), v3( b - .006f, yb + side * g, .14f ), v3( b - .006f, outer, .14f ), v3( a + .006f, outer, .14f ) ) ); Face( PALE, Fl( v3( b, outer, -.5f ), v3( a, outer, -.5f ), v3( a, outer, .14f ), v3( b, outer, .14f ) ) );
			Use( rd ? "redkerb" : "kerbp" ); Face( PALE, Fl( v3( a, ya, .141f ), v3( b, yb, .141f ), v3( b, yb + side * .16f, .141f ), v3( a, ya + side * .16f, .141f ) ) ); Face( PALE, Fl( v3( a, ya, -.3f ), v3( b, yb, -.3f ), v3( b, yb, .141f ), v3( a, ya, .141f ) ) );
		}
		foreach ( var (x, k) in new[] { (x0, -1), (x1, 1) } ) { var q = new[] { v3( x, Kb( x, side ), -.5f ), v3( x, outer, -.5f ), v3( x, outer, .141f ), v3( x, Kb( x, side ), .141f ) }; if ( k * side < 0 ) Array.Reverse( q ); Use( "kerbp" ); Face( PALE, q ); }
		foreach ( float q in mids ) Well( q, Kb( q, side ) + side * .76f );
	}
	var south = new[] { -170.5f, -164.5f, -152.5f, -146.5f, -129f, -121.5f, -114f, -102f, -95.5f, -88.5f, -79f, -47f, -40f, -31f, -17f, -8f, 14f, 20f, 27f, 33f, 45f }; var none = Array.Empty<float>(); (float, float)[] Red( params float[] x ) => x.Select( q => (q - 3f, q + 3f) ).ToArray();
	Walk( -177.5f, -67, 1, -874, none, Red( -175.6f, -140, -73.5f ).Append( (-110f, -98.6f) ).ToArray() ); Walk( -58.8f, -21, 1, -874, none, Red( -54.5f ) ); Walk( -14.4f, 40.5f, 1, -874, none, Red( 6.4f, 38 ) ); Walk( -181.4f, -67.6f, -1, -887, south, Red( -175.6f, -140, -73.5f ) ); Walk( -59.6f, 48.8f, -1, -887, south, Red( -54.5f, 6.4f, 38 ) );
	Slabs( -70.4f, -904.6f, -68.2f, -887, .14f ); Slabs( -60.2f, -904.6f, -58f, -887, .14f );
	// junction with the Row: one asphalt surface over the crossing lines, crosswalks and stop lines on both legs
	float Zj( float x, float y ) => MathF.Max( MathF.Max( Crown( MathF.Abs( y - StrandY( x ) ) ), .124f - MathF.Abs( x - RowX( y ) ) * .017f ), .06f ) + .018f; { const float jx0 = -67.6f, jx1 = -58.6f, jy0 = -884.6f, jy1 = -876f; Use( "street" ); for ( int i = 0; i < 9; i++ ) for ( int j = 0; j < 9; j++ ) { float a = jx0 + (jx1 - jx0) * i / 9, b = jx0 + (jx1 - jx0) * (i + 1) / 9, c = jy0 + (jy1 - jy0) * j / 9, d = jy0 + (jy1 - jy0) * (j + 1) / 9; Quad( ASPH, v3( a, c, Zj( a, c ) ), v3( b, c, Zj( b, c ) ), v3( b, d, Zj( b, d ) ), v3( a, d, Zj( a, d ) ) ); } }
	foreach ( var (y0, y1, stop, k) in new[] { (-875.8f, -873.9f, -873f, -1), (-886.8f, -884.9f, -887.8f, 1) } ) { Use( "mark" ); float c = RowX( (y0 + y1) / 2 ); float Zr( float x ) => .124f - MathF.Abs( x - c ) * .017f + .034f; for ( int i = 0; i < 6; i++ ) { float a = c - 3.3f + i * 1.2f, b = a + .6f; Quad( PLAST, v3( a, y0, Zr( a ) ), v3( b, y0, Zr( b ) ), v3( b, y1, Zr( b ) ), v3( a, y1, Zr( a ) ) ); } float p = k > 0 ? c + .25f : c - 3.3f, q = k > 0 ? c + 3.3f : c - .25f; Quad( PLAST, v3( p, stop - .2f, Zr( p ) ), v3( q, stop - .2f, Zr( q ) ), v3( q, stop + .2f, Zr( q ) ), v3( p, stop + .2f, Zr( p ) ) ); }
	foreach ( float x in cross )
	{	// ladder crossing with yellow tactile pads on both kerbs
		Use( "mark" ); float c0 = StrandY( x - 1.4f ), c1 = StrandY( x + 1.4f ); for ( int i = 0; i < 6; i++ ) { float d0 = -3.3f + i * 1.2f, d1 = d0 + .6f, za = Crown( MathF.Abs( d0 ) ) + .03f, zb = Crown( MathF.Abs( d1 ) ) + .03f; Quad( PLAST, v3( x - 1.4f, c0 + d0, za ), v3( x + 1.4f, c1 + d0, za ), v3( x + 1.4f, c1 + d1, zb ), v3( x - 1.4f, c0 + d1, zb ) ); }
		Use( "yel" ); foreach ( int k in new[] { -1, 1 } ) { float a = Kb( x - 1.3f, k ) + k * .2f, b = Kb( x + 1.3f, k ) + k * .2f; var f = new[] { v3( x - 1.3f, a, .149f ), v3( x + 1.3f, b, .149f ), v3( x + 1.3f, b + k * .6f, .149f ), v3( x - 1.3f, a + k * .6f, .149f ) }; if ( k < 0 ) Array.Reverse( f ); Face( PLAST, f ); }
	}
	foreach ( var (x, lit) in new[] { (-158.5f, true), (-133f, false), (-108f, true), (-84f, false), (-51f, true), (-24.5f, false), (1.5f, true), (30f, false), (42f, true) } ) Globes( x, Kb( x, -1 ) - .6f, 1, 0, lit ); foreach ( float x in new[] { -119f, -90f, -35.5f, 18f } ) Globes( x, Kb( x, 1 ) + .5f, 1, 0, false );
	Pl( "sign_stop", -67.9f, -874.4f, .14f, 90 ); Pl( "sign_stop", -59f, -886.6f, .14f, -90 ); StreetSign( -68.4f, -884.4f, "STRAND ST", "HARBOR ROW" ); StreetSign( -144.6f, -884.6f, "STRAND ST", "PIER WALK" ); StreetSign( 10f, -884.8f, "STRAND ST", "TIDE WALK" ); StreetSign( -172.6f, -884.7f, "STRAND ST", "BEACH WALK" );
	foreach ( float x in new[] { -149.5f, -118f, -92f, 23.5f } ) Bench( x, -884.9f, .14f, 90 ); foreach ( float x in new[] { -116.2f, 25.2f } ) Bin( x, -884.7f, .14f );
	Kt( "hydrant_classic", -99.5f, Kb( -99.5f, 1 ) + .45f, .14f );
	foreach ( var (x, y, a, b) in new[] { (-179.5f, -886.2f, 1.6f, .6f), (-156f, -886.6f, 3.2f, .3f), (-124.5f, -886.6f, 3.4f, .3f), (-83f, -886.6f, 2.8f, .3f), (-36f, -886.6f, 3, .3f), (24f, -886.6f, 4.2f, .3f), (47f, -885.6f, 1.4f, .9f), (30f, -874.4f, 3, .3f) } ) Drift( x, y, a, b ); Done();
}
// ======== Civic row: cottage yards 1 to 3, city hall's back lane, the palm plaza, station and clinic yards
void Front( float x0, float x1, float h0, float h1, float yf, float porch, float d0, float d1, int kind )
{	// front yard between the sidewalk and the lanai: sand beds either side of the path, and the fence (0 pickets, 1 rope, 2 low stucco wall)
	float yp = yf - porch; Yard( x0, -873.995f, d0 - .006f, yp ); if ( x1 - d1 > .2f ) Yard( d1 + .006f, -873.995f, x1, yp ); Use( "slab" ); Box( PALE, v3( d0, -873.99f, -.3f ), v3( d1, yp, .139f ) ); if ( kind == 2 ) Slabs( h0, yp, h1, yf - .002f, .139f, 1.4f ); else Planks( h0, yp + .004f, h1, yf - .002f );
	foreach ( var (a, b) in new[] { (x0 + .1f, d0 - .12f), (d1 + .12f, x1 - .1f) } ) { if ( b - a < .5f ) continue; if ( kind == 0 ) Picket( v3( a, -873.75f, .1f ), v3( b, -873.75f, .1f ) ); else if ( kind == 1 ) Ropes( v3( a, -873.75f, .1f ), v3( b, -873.75f, .1f ), 1.8f ); else LowWall( v3( a, -873.75f ), v3( b, -873.75f ) ); }
}
if ( Part( "Civic Row Yards", v3( 0, 0, YARD ), 0 ) )
{
	Front( -178, -167.95f, -176, -169, -871.6f, 1.46f, -170.4f, -169.2f, 0 ); Front( -167.95f, -157.85f, -166.8f, -158.8f, -871.7f, 1.62f, -163.35f, -162.2f, 1 ); Front( -157.85f, -148.1f, -156.8f, -149.8f, -871.6f, 1.2f, -151.25f, -149.95f, 2 );
	foreach ( var (x, y, l, s) in new[] { (-171.7f, -871.98f, 2.1f, "coral"), (-171.05f, -871.98f, 1.95f, "whitewash"), (-163.75f, -872.08f, 2.1f, "lemon"), (-161.8f, -872.08f, 1.9f, "turq"), (-152.1f, -871.98f, 2.1f, "skyb") } ) Surfboard( x, y, .14f, l, s, .3f );
	Adir( -174.6f, -872.3f, -90, "turq" ); Adir( -173.3f, -872.3f, -90, "turq" ); Cooler( -172.4f, -872.1f, "coral" ); Adir( -165.6f, -872.5f, -90, "coral" ); Adir( -160.2f, -872.5f, -90, "coral" ); Cooler( -164.6f, -872.3f, "turq" ); Adir( -155.2f, -872.3f, -90, "whitewash" );
	Bed( -178, -873.5f, -171, -873.2f, 1.2f, .32f ); Bed( -167.4f, -873.6f, -163.8f, -873.35f, 1.1f, .36f ); Bed( -161.6f, -873.6f, -158.2f, -873.35f, 1.1f, .36f ); Bed( -157.4f, -873.4f, -151.8f, -872.9f, 1f, .38f );
	Slabs( -168.9f, -868.4f, -166.95f, -866.6f, .139f, 1 ); Shower( -167.9f, -867.5f ); Slabs( -158.7f, -869.8f, -156.9f, -866.8f, .139f, 1.5f ); WetRail( -158.7f, -157.0f, -870.6f ); Cruiser( -157.9f, -868.3f, "coral", true );
	Ropes( v3( -178, -873.7f, 0 ), v3( -178, -861.3f, 0 ), 2.4f );
	Slabs( -178, -862.19f, -129.9f, -860.89f, .14f, 2.4f );
	// lava-rock wall that holds the bank under the coast road, the length of the civic row
	LowWall( v3( -178.2f, -860.7f ), v3( -112.2f, -860.7f ), 1f, "lava", LAVA, .36f ); LowWall( v3( -112, -859.1f ), v3( -71, -859.1f ), .8f, "lava", LAVA, .36f ); LowWall( v3( -112.2f, -860.88f ), v3( -112.2f, -858.92f ), 1f, "lava", LAVA, .36f );
	// ---- Anchor Plaza: paving, six wells, a tiled fountain round the anchor
	var pw = new[] { V2( -127.6f, -871.4f ), V2( -121.2f, -862.6f ), V2( -114.8f, -871.4f ), V2( -127.6f, -862.6f ), V2( -114.8f, -862.6f ) }; Field2( -130, -874, -112.4f, -860.9f, 2.1f, pw );
	{
		var c = v3( -121.2f, -867.1f ); Use( "terra" ); Lathe( PAVER, c, new[] { (3.3f, .05f), (3.3f, .148f), (2.1f, .149f) }, 24, 3.25f ); Kt( "fountain_anchor", c.x, c.y, .06f ); Kt( "cart_ice_cream", -115.7f, -869.4f, .14f, 266, "foam" ); Use( "water" ); Lathe( PLAST, c, new[] { (1.79f, .53f), (0f, .53f) }, 24, 2 );
	}
	foreach ( var (a, b) in new[] { (-126.4f, -122.4f), (-120f, -116f) } ) LowWall( v3( a, -871.4f ), v3( b, -871.4f ), .46f, "stucco", STUC, .5f ); Letters( "ANCHOR", v3( -124.4f, -871.67f, .3f ), Xp, .24f, "inkn", PAINTW, .035f, null, .02f ); Letters( "PLAZA", v3( -118f, -871.67f, .3f ), Xp, .24f, "inkn", PAINTW, .035f, null, .02f );
	Globes( -124.4f, -862.6f, 1, 0, true ); Globes( -118f, -862.6f, 1, 0, false ); Bench( -128.9f, -867.1f, .14f, 0 ); Bench( -113.5f, -867.1f, .14f, 180 ); foreach ( var p in new[] { -127.6f, -114.8f } ) Bunting( v3( p, -870.7f, 4 ), v3( -121.2f, -867.1f, 3.7f ), .3f ); Use( "palet" ); foreach ( float x in new[] { -127.6f, -114.8f } ) T( WOOD, v3( x, -870.65f, 0 ), v3( x, -870.65f, 4.15f ), .1f, .1f );
	Bed( -112.2f, -873, -110.3f, -861.5f, 1.2f, .55f ); LowWall( v3( -112.25f, -873.6f ), v3( -112.25f, -861.1f ), .3f, "lava", LAVA, .3f );
	// ---- station yard and clinic
	Slabs( -91.8f, -874, -89.8f, -862, .14f, 2 ); Slabs( -96.4f, -862, -87, -860.4f, .14f, 2 ); Slabs( -89.8f, -864, -79.6f, -862.4f, .14f, 2 ); for ( int i = 0; i < 3; i++ ) { Use( i == 1 ? "whitewash" : "redpaint" ); T( PLAST, v3( -91.86f, -872.6f + i * 0, .8f + i * .55f ), v3( -91.86f, -869.6f, .8f + i * .55f ), .09f, .46f ); } Use( "lanai" ); foreach ( float y in new[] { -872f, -870.2f } ) for ( int i = 0; i < 3; i++ ) B( WOOD, -91.99f, y - .03f, .52f + i * .55f, -91.7f, y + .03f, .57f + i * .55f ); Bed( -89.4f, -873.3f, -87.4f, -864.6f, 1.2f, .5f ); foreach ( float y in new[] { -862.8f, -862f } ) Kt( "bin_wheelie", -92.6f, y, .14f, 92, y < -862.4f ? "grey" : null );
	Bed( -74.6f, -873.4f, -72.8f, -864, 1.2f, .55f ); LowWall( v3( -74.8f, -873.75f ), v3( -71.4f, -873.75f ), .4f, "lava", LAVA, .3f ); LowWall( v3( -71.4f, -873.9f ), v3( -71.4f, -859.1f ), .4f, "lava", LAVA, .3f ); Stones( -73.4f, -862.2f, .5f, .35f, .28f );
	Drift( -165, -873.9f, 1.4f, .25f ); Drift( -116, -873.6f, 2.4f, .3f ); Drift( -91, -868, .7f, 1.8f ); Done();
}
// ======== Cottage yards 4 to 6, the beach parking lot and the Saturday market court
if ( Part( "Cottage Yards and Parking", v3( 0, 0, YARD ), 0 ) )
{
	Front( -57.6f, -45.05f, -53, -46, -870.6f, 1.46f, -47.45f, -46.25f, 0 ); Front( -45.05f, -36.05f, -44, -37, -870.6f, 1.46f, -38.45f, -37.25f, 1 ); Front( -36.05f, -21.3f, -35, -27, -870.2f, 1.62f, -31.6f, -30.4f, 2 );
	foreach ( var (x, y, l, s) in new[] { (-48.6f, -870.98f, 2.1f, "lemon"), (-48f, -870.98f, 1.95f, "coral"), (-39.6f, -870.98f, 2.1f, "seaf"), (-31.95f, -870.58f, 2.0f, "turq"), (-29.95f, -870.58f, 2.15f, "coral") } ) Surfboard( x, y, .14f, l, s, .3f ); Adir( -51.6f, -871.3f, -90, "lemon" ); Adir( -50.2f, -871.3f, -90, "lemon" ); Cooler( -49.3f, -871.1f, "turq" ); Adir( -42.6f, -871.3f, -90, "whitewash" ); Adir( -41.2f, -871.3f, -90, "whitewash" ); Adir( -33.8f, -871, -90, "seablue" ); Cooler( -32.8f, -870.8f, "whitewash" ); Adir( -28.4f, -871, -90, "seablue" );
	Bed( -57.2f, -873.4f, -47.8f, -872.4f, 1.3f, .42f ); Bed( -44.7f, -873.4f, -38.8f, -872.4f, 1.3f, .4f ); Bed( -35.6f, -873.4f, -32, -872.2f, 1.2f, .45f ); Bed( -30f, -873.4f, -22, -872.2f, 1.4f, .45f );
	// west side of cottage 4: boards on a rack, the van's place left free; behind the houses one rope line and the back steps
	Kt( "rack_surfboard", -55.6f, -866.2f, .02f, 0, "white" ); LeanBack( Kt( "surfboard_quiver", -55.6f, -866.46f, .38f ), 0, 17.7f ); Cruiser( -45.5f, -867.6f, "turq", true ); Cruiser( -36.5f, -868f, "lemon", false );
	Slabs( -52.4f, -861.1f, -46, -859.7f, .14f, 1.6f ); Slabs( -43.4f, -861.1f, -37, -859.7f, .14f, 1.6f ); Slabs( -34.8f, -860.7f, -31, -859.3f, .14f, 1.6f ); Ropes( v3( -57.6f, -858.1f ), v3( -21.4f, -858.1f ), 2.6f ); Ropes( v3( -57.6f, -873.6f, .05f ), v3( -57.6f, -858.1f ), 2.6f ); Slabs( -45.95f, -863.4f, -44.05f, -859.7f, .139f, 1.2f ); Shower( -45.05f, -862.5f ); Slabs( -45.95f, -869f, -44.05f, -866.2f, .139f, 1 ); Slabs( -36.95f, -869.4f, -35.05f, -866.6f, .139f, 1 );
	FirePit( -24.2f, -865 ); foreach ( var (a, s) in new[] { (20f, "coral"), (140f, "turq"), (250f, "lemon") } ) { float r = a * MathF.PI / 180; Adir( -24.2f + 1.75f * MathF.Cos( r ), -865 + 1.75f * MathF.Sin( r ), a + 180, s, -.05f ); }
	// ---- parking: sun-bleached concrete, planted islands with palm wells, fifteen bays
	Pave( "lot", PALE, -20.6f, -874.4f, 13, -858.6f, .06f ); Use( "lot" ); Quad( PALE, v3( -21, -877.2f, .045f ), v3( -14.4f, -877.2f, .045f ), v3( -14.4f, -874.3f, .065f ), v3( -21, -874.3f, .065f ) );
	Use( "kerbp" ); foreach ( var (x0, y0, x1, y1) in new[] { (-20.8f, -858.6f, 13.2f, -858.4f), (13, -873.98f, 13.2f, -858.6f), (-20.8f, -874.4f, -20.6f, -858.6f) } ) Box( PALE, v3( x0, y0, -.5f ), v3( x1, y1, .19f ) );
	void Isle( float x0, float y0, float x1, float y1 ) { Use( "kerbp" ); foreach ( var (a, b, c, d) in new[] { (x0, y0, x1, y0 + .15f), (x0, y1 - .15f, x1, y1), (x0, y0 + .15f, x0 + .15f, y1 - .15f), (x1 - .15f, y0 + .15f, x1, y1 - .15f) } ) Box( PALE, v3( a, b, -.1f ), v3( c, d, .2f ) ); Use( "sandy" ); Deck( SAND, x0 + .15f, y0 + .15f, x1 - .15f, y1 - .15f, .17f, true ); }
	foreach ( float x in new[] { -18.6f, -3f, 10f } ) { Isle( x + .1f, -863.4f, x + 2.5f, -858.62f ); wells.Add( V2( x + 1.3f, -861.6f ) ); Agave( x + .8f, -859.5f, .17f, .42f ); Agave( x + 1.8f, -859.8f, .17f, .34f ); } foreach ( float x in new[] { -13.6f, -.6f, 10f } ) { Isle( x + .1f, -873.96f, x + 2.5f, -869.6f ); wells.Add( V2( x + 1.3f, -871.4f ) ); Agave( x + .8f, -873.2f, .17f, .36f ); Agave( x + 1.8f, -873f, .17f, .42f ); }
	Use( "mark" ); void Ln( float x0, float y0, float x1, float y1 ) => Quad( PLAST, v3( x0, y0, .072f ), v3( x1, y0, .072f ), v3( x1, y1, .072f ), v3( x0, y1, .072f ) ); foreach ( int i in new[] { 2, 3, 4, 5, 8, 9, 10 } ) { float x = -18.6f + i * 2.6f; Ln( x - .05f, -863.4f, x + .05f, -858.8f ); } foreach ( float x in new[] { -8.4f, -5.8f, -3.2f, 4.6f, 7.2f } ) Ln( x - .05f, -873.9f, x + .05f, -869.6f );
	Use( "yel" ); foreach ( var (y0, y1, x) in new[] { (-868.6f, -866.9f, 11f) } ) for ( int i = 0; i < 4; i++ ) Quad( PLAST, v3( 12.2f, y0 + i * 1.1f, .072f ), v3( 12.9f, y0 + i * 1.1f, .072f ), v3( 12.9f, y0 + i * 1.1f + .5f, .072f ), v3( 12.2f, y0 + i * 1.1f + .5f, .072f ) );
	void ParkCar( string id, float x, float y, float yaw, Color c, Vector3 size ) { var g = Pl( id, x, y, id == "vista_pickup" ? .026f : .065f, yaw, 1, false, c ); var k = g.Components.Create<BoxCollider>(); k.Static = true; k.Scale = size * U; k.Center = Vector3.Up * ((size.z / 2 + .14f) * U); }
	ParkCar( "vista_car", -12.1f, -861.2f, 90, new Color( .92f, .5f, .4f ), new( 4.8f, 1.8f, 1.1f ) ); ParkCar( "vista_car", 3.5f, -861.2f, 90, new Color( .8f, .85f, .88f ), new( 4.8f, 1.8f, 1.1f ) ); ParkCar( "vista_pickup", 8.7f, -861.1f, 90, new Color( .35f, .7f, .7f ), new( 5.4f, 2, 1.3f ) ); ParkCar( "vista_car", 5.9f, -871.8f, -90, new Color( .9f, .82f, .5f ), new( 4.8f, 1.8f, 1.1f ) );
	Use( "steel" ); foreach ( float x in new[] { -13.9f, -11.5f } ) Rod( GALV, v3( x, -873.7f, 0 ), v3( x, -873.7f, 2.7f ), .035f, 8 ); Use( "turq" ); B( PAINTW, -14.1f, -873.77f, 1.75f, -11.3f, -873.73f, 2.75f ); Letters( "BEACH", v3( -12.7f, -873.79f, 2.48f ), Xp, .34f, "inkw", PAINTW, .055f, null, .015f ); Letters( "PARKING", v3( -12.7f, -873.79f, 2.03f ), Xp, .34f, "inkw", PAINTW, .055f, null, .015f ); Globes( .9f, -862.9f, 1, 0, false );
	// ---- market court: shaded tables and a taco truck; the middle stays clear for stalls
	Field2( 13.2f, -873.98f, 40.5f, -858.9f, 2.6f, V2( 16.4f, -871.6f ), V2( 16.4f, -861.4f ), V2( 26.8f, -871.6f ), V2( 37.6f, -871.6f ), V2( 37.6f, -861.4f ) ); LowWall( v3( 13.4f, -858.75f ), v3( 40.5f, -858.75f ), .5f );
	{
		Kt( "truck_taco", 24.3f, -861.45f, .14f ); Letters( "SOL Y MAR TACOS", v3( 23.75f, -862.56f, 2.9f ), Xp, .21f, "inkr", PAINTW, .036f, null, .02f );
		Bin( 19.9f, -862.4f, .14f ); Kt( "cart_hot_dog", 14.9f, -867.6f, .14f, 270 );   // faces the parking lot
	}
	Sail( "sail", v3( 29.6f, -867.4f, 3.4f ), v3( 36.2f, -867.4f, 2.9f ), v3( 36.2f, -862.2f, 3.5f ), v3( 29.6f, -862.2f, 3f ) ); foreach ( var (x, y) in new[] { (31.2f, -864.8f), (34.6f, -864.8f) } ) Ka( "picnic_long picnic_round:turq picnic_long:grey picnic_round:sand", x, y, .14f, 0, 9 ); BikeRack( 18.4f, -872.6f, 5 ); Cruiser( 18.8f, -872.6f, "seaf", false ); Cruiser( 20.4f, -872.6f, "coral", true );
	Use( "bulb" ); foreach ( var (a, b) in new[] { (v3( 16.4f, -861.4f, 3.7f ), v3( 29.6f, -867.4f, 3.45f )), (v3( 16.4f, -870.9f, 3.7f ), v3( 29.6f, -867.4f, 3.45f )) } ) { for ( int i = 1; i < 12; i++ ) { float q = i / 12f; var p = Vector3.Lerp( a, b, q ) - Vector3.Up * (2f * q * (1 - q)); Use( "bulb" ); Lathe( NEON, p - Vector3.Up * .1f, new[] { (0f, 0f), (.045f, .04f), (0f, .1f) }, 5, 1 ); } Use( "rope" ); for ( int i = 0; i < 10; i++ ) { Vector3 R( float q ) => Vector3.Lerp( a, b, q ) - Vector3.Up * (2f * q * (1 - q)); T( RUBBER, R( i / 10f ), R( (i + 1) / 10f ), .015f, .015f, false ); } Use( "palet" ); T( WOOD, a.WithZ( 0 ) + v3( 0, a.y > -865 ? -.75f : 0, 0 ), a + v3( 0, a.y > -865 ? -.75f : 0, .1f ), .1f, .1f ); }
	Apron( v3( 40.5f, -873.9f ), v3( 40.5f, -858.7f ), Xp ); Bed( 41.5f, -872.4f, 46, -870.2f, 1.2f, .6f ); Stones( 45, -868, .6f, .45f, .3f ); Drift( 38, -873.6f, 2, .3f ); Drift( 15, -866, .7f, 2 ); Done();
}
// ======== South of the street, west half: dune garden, lots 1 and 2, the service alleys, Gull Alley, the court and the skate plaza
void Lot( int n, float x0, float x1, float y0, float sx )
{
	Ropes( v3( x0, -887.4f ), v3( x0, y0 ), 2.7f ); Ropes( v3( x0, y0 ), v3( x1, y0 ), 2.7f ); Ropes( v3( x1, y0 ), v3( x1, -887.4f ), 2.7f ); Apron( v3( x0, -887 ), v3( x1, -887 ), Ym ); Lease( n, sx, -889 ); Agave( sx - 1.7f, -889.1f, -.05f, .5f ); Agave( sx + 1.7f, -889.2f, -.05f, .42f );
}
if ( Part( "Lots West", v3( 0, 0, YARD ), 0 ) )
{
	Lot( 1, -171.8f, -146.4f, -909.8f, -169 ); Lot( 2, -133.4f, -111.6f, -905.4f, -130.6f );
	// dune garden: white boards from the end of the street to the overlook, a thatched rest half way
	Trail( -181.4f, -903.1f, -179.2f, -887.003f ); Planks( -190.7f, -908.4f, -179.2f, -903.1f ); Trail( -190.6f, -934.9f, -188.4f, -908.4f ); Hut( -184.8f, -905.75f, 2.1f ); Bench( -184.8f, -904.3f, .14f, -90 );
	Ropes( v3( -181.9f, -887.4f ), v3( -181.9f, -902.6f ), 2.6f ); Ropes( v3( -191.2f, -903.1f ), v3( -191.2f, -934.6f ), 2.6f ); Ropes( v3( -181.9f, -902.6f ), v3( -191.2f, -902.6f ), 2.4f ); Ropes( v3( -187.9f, -908.9f ), v3( -187.9f, -934.6f ), 2.6f );
	foreach ( var (x, y, r) in new[] { (-185.6f, -893f, .8f), (-184.4f, -894.2f, .6f), (-186.4f, -894.6f, .5f), (-194.2f, -911f, .8f), (-195.4f, -912.4f, .6f), (-183.4f, -915f, .8f), (-182f, -916.4f, .6f), (-184f, -917f, .5f), (-194f, -925f, .7f), (-182.4f, -927f, .7f), (-181f, -926f, .5f) } ) Agave( x, y, -.06f, r ); Stones( -185, -895.6f, .55f, .4f, .3f ); Stones( -195, -910, .5f, .32f ); Stones( -181.6f, -914.6f, .6f, .42f, .3f );
	Use( "lanai" ); T( WOOD, v3( -178.4f, -888.2f, -.3f ), v3( -178.4f, -888.2f, 1.5f ), .1f, .1f ); Use( "lanai" ); B( WOOD, -179f, -888.12f, .9f, -177.6f, -888.08f, 1.5f ); Letters( "DUNE", v3( -178.3f, -888.06f, 1.33f ), Xm, .2f, "inkw", PAINTW, .03f, null, .015f ); Letters( "GARDEN", v3( -178.3f, -888.06f, 1.06f ), Xm, .2f, "inkw", PAINTW, .03f, null, .015f );
	// Beach Walk edges, hotel side bed and the service alley behind the hotel
	Apron( v3( -177, -929 ), v3( -177, -887 ), Xm ); Apron( v3( -174.2f, -910 ), v3( -174.2f, -887 ), Xp, 1 ); Bed( -173.9f, -928, -171.4f, -916, 1.25f, .6f ); Slabs( -174.2f, -914.98f, -145, -911.4f, .14f, 3 ); foreach ( float x in new[] { -152.6f, -151.7f } ) Kt( "bin_wheelie", x, -914.3f, .14f, 180, x < -152 ? "green" : null ); LowWall( v3( -153.4f, -914.9f ), v3( -153.4f, -913.2f ), 1.25f ); LowWall( v3( -150.9f, -914.9f ), v3( -150.9f, -913.2f ), 1.25f ); Use( "steel" ); for ( int i = 0; i < 3; i++ ) { Box( GALV, v3( -161 + i * .55f, -914.98f, .9f ), v3( -160.6f + i * .55f, -914.78f, 1.4f ) ); Rod( GALV, v3( -160.8f + i * .55f, -914.88f, .1f ), v3( -160.8f + i * .55f, -914.88f, .9f ), .03f ); }
	Bed( -146.7f, -928, -145.3f, -916, 1.25f, .5f ); LowWall( v3( -145.1f, -928.6f ), v3( -145.1f, -915.6f ), .35f, "lava", LAVA, .3f );
	// alley behind the arcade, and Gull Alley from the street to the walk
	Slabs( -135, -913, -133.02f, -906.6f, .14f, 3 ); Slabs( -133.02f, -909.98f, -110.4f, -906.6f, .14f, 3 ); foreach ( float x in new[] { -120f, -119.1f } ) Kt( "bin_wheelie", x, -909.3f, .14f, 185, x > -119.5f ? "grey" : null ); Field2( -110.4f, -929, -108, -887, 2.6f ); Field2( -112.78f, -928.98f, -110.4f, -909.98f, 2.6f, V2( -111.05f, -927f ), V2( -111.05f, -915.2f ) );
	Apron( v3( -108, -929 ), v3( -108, -887 ), Xp ); Bed( -107.4f, -927, -105.6f, -917, 1.4f, .6f ); Stones( -106.4f, -915.6f, .5f, .35f );
	// ---- basketball court
	{
		const float x0 = -106, x1 = -91, y0 = -914.5f, y1 = -888.3f, a0 = -105, a1 = -92, b0 = -913.3f, b1 = -889.5f, Z = .1f, L = .106f; Use( "court2" ); Deck( PALE, x0, y0, x1, y1, Z, true, (a0, b0, a1, b1) ); Use( "court" ); Deck( PALE, a0, b0, a1, b1, Z, true ); Use( "slab" ); foreach ( var (a, b, c, d) in new[] { (x0 - .15f, y0 - .15f, x1 + .15f, y0), (x0 - .15f, y1, x1 + .15f, y1 + .15f), (x0 - .15f, y0, x0, y1), (x1, y0, x1 + .15f, y1) } ) Box( PALE, v3( a, b, -.3f ), v3( c, d, .11f ) );
		Use( "inkw" ); void Seg( Vector3 p, Vector3 q ) { var s = Vector3.Cross( Vector3.Up, (q - p).Normal ) * .035f; Quad( PLAST, p - s, q - s, q + s, p + s ); } void Ring( float cx, float cy, float r, float f, float t, int n ) { for ( int i = 0; i < n; i++ ) { float p = f + (t - f) * i / n, q = f + (t - f) * (i + 1) / n; Seg( v3( cx + r * MathF.Cos( p ), cy + r * MathF.Sin( p ), L ), v3( cx + r * MathF.Cos( q ), cy + r * MathF.Sin( q ), L ) ); } } const float cx = -98.5f, cy = (b0 + b1) / 2; Seg( v3( a0, b0, L ), v3( a1, b0, L ) ); Seg( v3( a0, b1, L ), v3( a1, b1, L ) ); Seg( v3( a0, b0, L ), v3( a0, b1, L ) ); Seg( v3( a1, b0, L ), v3( a1, b1, L ) ); Seg( v3( a0, cy, L ), v3( a1, cy, L ) ); Ring( cx, cy, 1.8f, 0, MathF.Tau, 24 );
		foreach ( int k in new[] { -1, 1 } )
		{
			float e = k < 0 ? b0 : b1; Use( "inkw" ); foreach ( int j in new[] { -1, 1 } ) Seg( v3( cx + j * 2.4f, e, L ), v3( cx + j * 2.4f, e - k * 5.8f, L ) ); Seg( v3( cx - 2.4f, e - k * 5.8f, L ), v3( cx + 2.4f, e - k * 5.8f, L ) ); if ( k < 0 ) Ring( cx, e + 1.5f, 6, 0, MathF.PI, 20 ); else Ring( cx, e - 1.5f, 6, MathF.PI, MathF.Tau, 20 );
			Kt( "game_hoop", cx, e, Z, k > 0 ? 0 : 180, "navy" );
		}
		foreach ( float y in new[] { -897f, -906f } ) Bench( -107f, y, -.05f, 0 );
	}
	// ---- skate plaza: two quarter pipes, a box with a rail and a ledge
	{
		const float x0 = -89, x1 = -72.2f, y0 = -904.4f, y1 = -888.6f; Pave( "slab", PALE, x0, y0, x1, y1, .1f );
		foreach ( int k in new[] { 1, -1 } )
		{
			float e = k > 0 ? x0 + .1f : x1 - .1f, H = 1.25f, r = 2.1f; float a0 = y0 + 2, a1 = y1 - 2; var pf = new List<(float x, float z)>(); float full = MathF.Acos( 1 - H / r ); for ( int i = 0; i <= 7; i++ ) { float g = full * (7 - i) / 7; pf.Add( (e + k * (.9f + r * MathF.Sin( full ) - r * MathF.Sin( g )), .1f + r * (1 - MathF.Cos( g ))) ); } pf.Insert( 0, (e, .1f + H) );
			Use( "ramp" ); void Fc( string m, params Vector3[] f ) { if ( k < 0 ) Array.Reverse( f ); Face( m, f ); } for ( int i = 0; i + 1 < pf.Count; i++ ) { var p = pf[i]; var q = pf[i + 1]; Fc( PALE, v3( p.x, a0, p.z ), v3( q.x, a0, q.z ), v3( q.x, a1, q.z ), v3( p.x, a1, p.z ) ); Fc( PALE, v3( p.x, a0, .05f ), v3( q.x, a0, .05f ), v3( q.x, a0, q.z ), v3( p.x, a0, p.z ) ); Fc( PALE, v3( q.x, a1, .05f ), v3( p.x, a1, .05f ), v3( p.x, a1, p.z ), v3( q.x, a1, q.z ) ); } Fc( PALE, v3( e, a1, -.2f ), v3( e, a0, -.2f ), v3( e, a0, .1f + H ), v3( e, a1, .1f + H ) ); Use( "steel" ); Rod( GALV, v3( e + k * .9f, a0, .1f + H + .01f ), v3( e + k * .9f, a1, .1f + H + .01f ), .035f, 8 );
			foreach ( float z in new[] { .6f, 1.05f } ) T( GALV, v3( e + k * .05f, a0, .1f + H + z ), v3( e + k * .05f, a1, .1f + H + z ), .04f, .04f ); for ( int i = 0; i <= 5; i++ ) { float y = a0 + (a1 - a0) * i / 5; T( GALV, v3( e + k * .05f, y, .1f + H ), v3( e + k * .05f, y, .1f + H + 1.05f ), .04f, .04f, false ); }
		}
		Use( "ramp" ); { const float cx = -80.6f, cy = -896.4f, h = .55f; var lo = new[] { v3( cx - 3, cy - 1.6f, .1f ), v3( cx + 3, cy - 1.6f, .1f ), v3( cx + 3, cy + 1.6f, .1f ), v3( cx - 3, cy + 1.6f, .1f ) }; var hi = new[] { v3( cx - 1.2f, cy - 1.6f, h ), v3( cx + 1.2f, cy - 1.6f, h ), v3( cx + 1.2f, cy + 1.6f, h ), v3( cx - 1.2f, cy + 1.6f, h ) }; for ( int i = 0; i < 4; i++ ) Quad( PALE, lo[i], lo[(i + 1) % 4], hi[(i + 1) % 4], hi[i] ); Quad( PALE, hi[0], hi[1], hi[2], hi[3] ); Use( "steel" ); Rod( GALV, v3( cx - 1.1f, cy, h + .38f ), v3( cx + 1.1f, cy, h + .38f ), .03f, 8 ); foreach ( int k in new[] { -1, 1 } ) Rod( GALV, v3( cx + k * .95f, cy, h - .02f ), v3( cx + k * .95f, cy, h + .38f ), .025f ); }
		Use( "turq" ); Box( PALE, v3( -83, -890.6f, .09f ), v3( -78, -890f, .52f ) ); Use( "steel" ); foreach ( float y in new[] { -890.6f, -890f } ) T( GALV, v3( -83, y, .52f ), v3( -78, y, .52f ), .04f, .04f ); Use( "coral" ); Box( PALE, v3( -82.4f, -903.6f, .09f ), v3( -78.6f, -903.1f, .46f ) );
		Letters( "STRAND SKATE", v3( -80.5f, -889.985f, .32f ), Xm, .24f, "inkw", PAINTW, .035f, null, .015f );
	}
	Kt( "lamp_globe_twin", -89.9f, -896.5f, -.06f, 90 ); Glow( -89.9f, -896.5f, 4.7f, 13, 1.6f );   // this one stands on the sand Bed( -72, -904, -70.7f, -888, 1.3f, .45f ); Apron( v3( -111.4f, -887 ), v3( -72, -887 ), Ym, 1.1f ); Drift( -99, -889.2f, 3, .5f, .107f ); Drift( -76, -904, 2.4f, .5f, .107f );
	// Pier Walk: benches between the palms
	foreach ( var (x, a) in new[] { (-144.2f, 0f), (-135.8f, 180f) } ) Bench( x, -905.6f, .14f, a ); Drift( -144, -899, .6f, 2 ); Drift( -136, -923, .6f, 2 ); Done();
}
// ======== South of the street, east half: lot 3, the lane behind the shops and Tide Park
if ( Part( "Lots East", v3( 0, 0, YARD ), 0 ) )
{
	Lot( 3, 8.4f, 45.4f, -911, 11.2f ); Apron( v3( 5, -929 ), v3( 5, -887 ), Xm, .8f ); Apron( v3( 48.8f, -917.9f ), v3( 48.8f, -890 ), Xp ); foreach ( float x in new[] { 30f, 30.9f } ) Kt( "bin_wheelie", x, -917.2f, .14f, 176, x < 30.5f ? "green" : null );
	Bed( 45.2f - .9f, -928, 45.1f, -918.6f, 1.2f, .32f ); Bed( 32.3f, -927.5f, 34.6f, -918.6f, 1.3f, .55f ); Bed( 18.4f, -927, 21.4f, -918.6f, 1.3f, .6f );
	// Tide Park: a pale path from the end of the street to the walk, a thatched picnic shelter, swings, open sand
	Slabs( 48.8f, -889.6f, 64.4f, -887.2f, .14f, 2.6f ); Slabs( 62, -934.9f, 64.4f, -889.6f, .14f, 2.6f ); Slabs( 59, -909.2f, 62, -906.8f, .14f, 2.6f ); Planks( 52, -911.5f, 59, -904.5f ); Hut( 55.5f, -908, 2.7f ); foreach ( float y in new[] { -906.5f, -909.5f } ) Ka( "picnic_long:grey picnic_long", 55.5f, y, .14f ); Bin( 58.5f, -910.8f, .14f );
	Kt( "grill_kettle", 60.6f, -905.65f, .14f, 180, "red" ); Slabs( 59.8f, -906.8f, 62, -905, .14f, 2 );
	{ Kt( "play_swing_steel", 69, -907, Ground( 69, -907 ) - YARD, 90, "turq" ); Use( "palet" ); foreach ( var (a, b) in new[] { (v3( 66.3f, -910.6f, 0 ), v3( 71.7f, -910.6f, 0 )), (v3( 66.3f, -903.4f, 0 ), v3( 71.7f, -903.4f, 0 )), (v3( 71.7f, -910.6f, 0 ), v3( 71.7f, -903.4f, 0 )) } ) Rod( WOOD, a, b, .16f, 8 ); }
	{	// carousel on a round slab beside the path, its ticket booth facing the path
		const float cx = 69.4f, cy = -916.2f; Use( "slab" ); Lathe( PALE, v3( cx, cy, -.5f ), new[] { (3.7f, 0f), (3.7f, .56f), (0f, .56f) }, 32, 3.2f ); Kt( "ride_carousel", cx, cy, .05f ); Slabs( 65.4f, -923.2f, 67.8f, -920.6f, .06f, 2.4f ); Kt( "booth_ticket", 66.6f, -921.9f, .06f, 270 ); Letters( "TICKETS", v3( 65.636f, -921.9f, 2.36f ), Ym, .11f, "inkn", PAINTW, .02f, null, .006f ); Glow( cx, cy, 3.1f, 8, 1.2f );
	}
	Bench( 65.2f, -899f, -.05f, 0 ); Bench( 61.2f, -921f, -.05f, 180 );
	Ropes( v3( 48.4f, -934.3f ), v3( 61.6f, -934.3f ), 2.6f ); Ropes( v3( 64.8f, -934.3f ), v3( 74, -934.3f ), 2.6f ); Ropes( v3( 74, -934.3f ), v3( 74, -888 ), 2.9f ); Ropes( v3( 65, -887.6f ), v3( 74, -887.6f ), 2.6f );
	foreach ( var (x, y, r) in new[] { (51f, -932f, .7f), (52.6f, -931f, .55f), (53.8f, -932.4f, .7f), (58.6f, -932f, .6f), (67f, -932f, .7f), (68.6f, -931.2f, .55f), (72f, -932.4f, .7f), (51f, -897f, .8f), (52.4f, -898.2f, .6f), (50.8f, -899f, .5f), (58.4f, -898f, .7f), (71.4f, -892f, .8f), (72.6f, -893.4f, .6f), (56f, -919f, .8f), (54.6f, -920f, .6f), (72.4f, -924.6f, .8f), (71.2f, -925.6f, .6f) } ) Agave( x, y, -.06f, r ); Stones( 52.2f, -900, .6f, .42f, .3f ); Stones( 57.2f, -920.6f, .55f, .35f ); Stones( 70, -893.4f, .6f, .4f, .3f );
	Apron( v3( 64.4f, -889.6f ), v3( 64.4f, -934.8f ), Xp ); Apron( v3( 62, -910.9f ), v3( 62, -934.8f ), Xm ); Apron( v3( 62, -904.9f ), v3( 62, -889.6f ), Xm ); Apron( v3( 48.8f, -889.6f ), v3( 61.9f, -889.6f ), Ym ); Drift( 63, -915, .8f, 2.6f ); Drift( 47.4f, -905, .8f, 2.4f ); Drift( 6.3f, -900, .8f, 2.2f ); Done();
}
Pools(); // the small meshes of neighbouring houses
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
string fitted = FitAll( "Harbour Town" );
return new { fitted, faceTotal, lampCount, doorCount, objects = root.GetAllObjects( true ).Count(), wells = string.Join( " ", wells.Select( w => $"({w.x:0.0},{w.y:0.0})" ) ), seconds = clock.Elapsed.TotalSeconds };
