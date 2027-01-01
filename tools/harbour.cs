// Harbour Row: five beach houses, Sandbar surf and bait, Ember Reef grill, Row Boardworks, two studios, the ocean front x -108..4, plaza, lane, parking, park and lot 4. Run: python sb.py cs lib.cs harbour.cs
// The helpers down to the marker are a copy of those in village.cs. Every part is written in local metres (front faces -y, south) and moved by Part( origin ).
// YARD is the local zero: street +.04, paving and floors +.14 (so front doors have no lip under the door head).
const float YARD = 14.06f;
const string PAINTW = "wood_trim_painted", WOOD = "wood_trim_weathered_blend_01", DARK = "wood_trim_weathered_blend_02", POLISH = "materials/sbox/trimsheets/wood/wood_trim_polished.vmat", GLASS = "materials/sbox/glass/glass_a.vmat",
	SHINGLE = "roof_tile_a", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", GALV = "metal_trim_galvanized", STEELP = "metal_trim_painted_01", CONC = "materials/sbox/wall/concrete_rough_a.vmat",
	PLAST = "plasterbark", CEILM = "materials/sbox/ceiling/ceiling_plaster_01.vmat", BRICK = "wall_brick_b", FLOORW = "woodenflooringa", FLOORK = "materials/sbox/floor/wooden_flooring_b.vmat", TILEB = "materials/sbox/floor/tile_a.vmat", TILEW = "materials/sbox/wall/tile_a.vmat",
	GRAVEL = "floor_gravel_sand_a", VERGE = "decal_trim_dirt_b", RUGM = "wallpaperpatternc", RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", STONE = "stone_brick_tile_01", ASPH = "floor_asphalt_b";
const string STUC = "plasterbark", CLAY = "clay", PAVER = "floor_pavement_tile_a", LAVA = "cliff_rock_a", NEON = "materials/sbox/fx/light_100.vmat", PALE = "materials/sbox/wall/concrete_painted_a.vmat", SAND = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( PAINTW, WOOD, DARK, POLISH, GLASS, SHINGLE, RIB, GALV, STEELP, CONC, PLAST, CEILM, BRICK, FLOORW, FLOORK, TILEB, TILEW, GRAVEL, VERGE, RUGM, RUBBER, STONE, ASPH, "wood_trim_03" );
repeat[CONC] = 3.2f; repeat[FLOORW] = 2.6f; repeat[FLOORK] = 2.6f; repeat[GRAVEL] = 3; repeat[PLAST] = 1.5f; repeat[TILEW] = 2.4f; repeat[ASPH] = 4;
string Sb( string p ) => string.Join( ' ', p.Split( ' ' ).Select( q => "models/sbox/" + q + "/" + q[(q.LastIndexOf( '/' ) + 1)..] + ".vmdl" ) );
await Models( "old_cooker fridge wardrobe01 cabinet_a3 bed_frame_01 chestfreezer microwave coffeetablea bench_table_01 wooden_crate_01 wooden_crate_02 water_drum_01 wooden_door_01a wooden_door_01b wooden_door_01d lantern pendant_light toolchest street_lamp_short largesaucepan toaster cardboard_box blackbin wheelbarrow "
	+ Sb( "home/sofa home/upholstered_armchair home/tv home/wooden_chair home/wooden_table_02 home/wooden_table_03 home/wooden_table_01 home/picture_frame_01 home/picture_frame_02 home/bentwood_chair shop/cash_register shop/kickstool bathroom/toilet_a park/timber_park_bench industrial/wall_light" )
	+ " models/sbox/bathroom/sink/sink_01.vmdl models/sbox/kitchen/kitchen_shelving/kitchen_shelving_01.vmdl models/sbox/warehouse/oil_drums/oil_drum_a.vmdl models/sbox/warehouse/woodencrates/woodencrate_01.vmdl models/sbox/street/book_01/books_03.vmdl models/sbox/vehicles/wheels/car_tyre/tyre.vmdl models/sbox/warehouse/wooden_pallet/pallet.vmdl models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl models/sbox/kitchen/packaged_food/can_long.vmdl models/sbox/kitchen/cola_can/cola_can.vmdl cereal_closed" );
string M( string tail ) => modelCache.Keys.First( k => k == tail || k.EndsWith( "/" + tail + ".vmdl" ) );

// A one-line .build/harbour_only.txt rebuilds just the named parts (names separated by |) while iterating.
var onlyFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/harbour_only.txt" );
var only = System.IO.File.Exists( onlyFile ) ? System.IO.File.ReadAllText( onlyFile ).Trim().Split( '|', StringSplitOptions.RemoveEmptyEntries ) : Array.Empty<string>();
var root = only.Length > 0 ? scene.GetAllObjects( true ).First( g => g.Name == "Harbour Row" && g.Parent == scene ) : Root( "Harbour Row" );
var ops = new List<(Vector3 lo, Vector3 hi)>();
var rng = new Random( 905 ); float R01() => (float)rng.NextDouble(); float Rr( float a, float b ) => a + (b - a) * R01();
Vector3 org = default; float turn = 0; GameObject part = null; int lampCount = 0;
var bufs = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadow)>();
void Style( string key, float r, float g, float b, bool solid = true, float smooth = 0, bool shadow = true ) => styles[key] = (new Color( r, g, b ), solid, smooth, shadow);
var same = new Dictionary<string, string> { ["trim"] = "white", ["whitef"] = "white", ["picket"] = "white", ["whitewash"] = "white", ["raw"] = "palet", ["lemon"] = "lemonw", ["steel"] = "chrome", ["shake"] = "shake", ["conc"] = "stone" };   // fewer objects: these look alike
void Use( string key ) { key = same.GetValueOrDefault( key, key ); if ( !styles.ContainsKey( key ) ) throw new Exception( "style " + key ); if ( !bufs.TryGetValue( key, out var l ) ) bufs[key] = l = new(); faces = l; }
Vector3 Wd( Vector3 l ) { float a = turn * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return new Vector3( org.x + l.x * c - l.y * s, org.y + l.x * s + l.y * c, org.z + l.z ); }
bool Part( string name, Vector3 origin, float yaw )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( only.Length > 0 && !only.Contains( name ) ) return false;
	foreach ( var g in root.Children.Where( g => g.Name == name ).ToArray() ) g.DestroyImmediate();
	part = new GameObject( true, name ) { Parent = root }; part.Tags.Add( "world" ); org = origin; turn = yaw; bufs.Clear(); ops.Clear(); return true;
}
var pool = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
// Set the finished building aside in world metres, so that the next one of the same part can use its own origin
void Stash() { foreach ( var (key, list) in bufs ) { if ( !pool.TryGetValue( key, out var l ) ) pool[key] = l = new(); l.AddRange( list.Select( f => (f.m, f.p.Select( Wd ).ToArray(), f.uv) ) ); } bufs.Clear(); ops.Clear(); }
void Done()
{
	Stash(); foreach ( var (key, list) in pool.ToArray() )
	{
		var s = styles[key]; for ( int i = 0; i < list.Count; i += 4500 ) { faces = list.Skip( i ).Take( 4500 ).ToList(); Flush( part.Name + " " + key, part, s.solid, s.smooth, s.tint, s.shadow ); }
	}
	pool.Clear();
}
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
// Casement window set back in the wall; Look( ... ) sets the style for the windows that follow (as in harbour2.cs)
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
void Strip( float x, float y, float z, bool alongY = true ) => KitPut( "light_tube", Wd( new Vector3( x, y, z ) ), (alongY ? 90 : 0) + turn, part );
// Panelled counter: front on the line a,t with the body behind it
void Counter( Vector3 a, Vector3 t, float len, float depth, float h, string style, string top, float z, float unit = .6f )
{
	Use( style ); Bx( a, t, PAINTW, 0, len, z + .1f, z + h - .04f, -depth, 0 ); int c = Math.Max( 1, (int)MathF.Round( len / unit ) ); for ( int i = 0; i < c; i++ ) { float p = len * i / c + .02f, q = len * (i + 1) / c - .02f; Bx( a, t, PAINTW, p, q, z + .14f, z + .2f, 0, .02f ); Bx( a, t, PAINTW, p, q, z + h - .13f, z + h - .07f, 0, .02f ); Bx( a, t, PAINTW, p, p + .06f, z + .2f, z + h - .13f, 0, .02f ); Bx( a, t, PAINTW, q - .06f, q, z + .2f, z + h - .13f, 0, .02f ); } Use( "dark" ); Bx( a, t, PAINTW, .02f, len - .02f, z, z + .1f, -depth + .02f, -.05f ); Use( "raw" ); Bx( a, t, top, -.03f, len + .03f, z + h - .04f, z + h, -depth - .02f, .05f );
}
void Goods( float x0, float x1, float y, float z0, float yaw, params float[] tiers ) { foreach ( float z in tiers ) for ( float x = x0 + .16f; x < x1 - .1f; x += Rr( .22f, .55f ) ) Pl( new[] { "can_long", "cereal_closed", "cola_can", "can_long" }[rng.Next( 4 )], x, y, z0 + z, yaw, 1, false ); }
void GableSkin( string m, float x0, float x1, float y, float z, float peak, bool facesPlusY ) { var g = new Vector3[] { new( x0, y, z ), new( x1, y, z ), new( x1, y, z + .1f ), new( (x0 + x1) / 2, y, peak ), new( x0, y, z + .1f ) }; Face( m, facesPlusY ? g.Reverse().ToArray() : g ); }

// ======================== end of the copied helpers
const float WT = .2f;
Style( "rope", .5f, .42f, .3f, false, 0, false ); Style( "black", .07f, .07f, .075f, true, 40 ); Style( "street", .8f, .8f, .82f, true, 0, false ); Style( "slab", .8f, .79f, .75f, true, 0, false ); Style( "stade", .9f, .86f, .78f, true, 0, false ); Style( "tar", .12f, .115f, .11f ); Style( "tin2", .5f, .56f, .6f ); Style( "wallstone", .72f, .7f, .66f );
Style( "h1", .62f, .3f, .24f ); Style( "h2", .3f, .5f, .62f ); Style( "h3", .8f, .68f, .32f ); Style( "h4", .36f, .54f, .42f ); Style( "h5", .8f, .55f, .52f ); Style( "pub", .86f, .84f, .77f ); Style( "shopw", .22f, .42f, .5f );
Color navy = new( .12f, .18f, .3f ), oxide = new( .45f, .14f, .1f ), teal = new( .1f, .34f, .36f ), sun = new( .75f, .52f, .14f ), leafg = new( .14f, .3f, .2f );
void Slabs( float x0, float y0, float x1, float y1, float z, float cell = 2 ) { Use( "slab" ); int nx = Math.Max( 1, (int)MathF.Round( (x1 - x0) / cell ) ), ny = Math.Max( 1, (int)MathF.Round( (y1 - y0) / cell ) ); for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) Box( PALE, v3( x0 + (x1 - x0) * i / nx + .006f, y0 + (y1 - y0) * j / ny + .006f, z - .3f ), v3( x0 + (x1 - x0) * (i + 1) / nx - .006f, y0 + (y1 - y0) * (j + 1) / ny - .006f, z ) ); }
Vector3 v3( float x, float y, float z = 0 ) => new( x, y, z );
// ======================== California helpers, copied from harbour2.cs
await Mats( "roof_bitumen_panels", PAVER, LAVA, NEON, PALE ); await Models( "vista_car vista_pickup" ); repeat[LAVA] = 2.4f; repeat[PAVER] = 3.25f; repeat[PALE] = 3.25f;
Style( "hotelw", .84f, .83f, .78f ); Style( "seablue", .2f, .4f, .52f ); Style( "pink", .82f, .55f, .55f, true, 0, false ); Style( "mint", .52f, .74f, .64f, true, 0, false ); Style( "surf", .16f, .46f, .48f ); Style( "lemon", .82f, .74f, .45f, true, 0, false ); Style( "whitewash", .88f, .88f, .85f ); Style( "tileblue", .2f, .36f, .55f ); Style( "setts", .82f, .78f, .72f, true, 0, false ); Style( "mark", .92f, .92f, .88f, false, 0, false ); Style( "rock", .5f, .47f, .42f, true, 35 ); Style( "stonew", .84f, .8f, .72f ); Style( "bitumen", .7f, .7f, .7f ); Style( "flagr", .75f, .12f, .1f, false, 0, false ); Style( "flagy", .9f, .7f, .15f, false, 0, false ); Style( "flagb", .12f, .32f, .6f, false, 0, false ); Style( "clockface", .92f, .9f, .82f, true, 0, false ); Style( "redpaint", .55f, .07f, .05f ); Style( "books1", .4f, .1f, .08f ); Style( "books2", .1f, .22f, .32f ); Style( "books3", .5f, .42f, .25f ); Style( "biscuit", .72f, .48f, .24f, true, 40 ); Style( "scoop", .9f, .78f, .72f, true, 50 ); Style( "bluelamp", .2f, .4f, .95f, false, 40, false );
float Lh( float w ) => 2.272f * (w - .06f) + .065f;   // opening height that clears a leaf of this width when shut
void Dr( Vector3 a, Vector3 t, float s, float w, float z, float wall, string leaf = "wooden_door_01b", bool end = false, float swing = 93, Color? tint = null, bool head = false ) { Door( a, t, s, w, z, Lh( w ), wall, "trim", PAINTW, head, leaf, end, swing, tint ); if ( wall > .15f ) { Use( "slab" ); Bx( a, t, PALE, s, s + w, z - .12f, z - .004f, -wall - .02f, -.001f ); } }
void Gap( Vector3 a, Vector3 t, float s, float w, float z, float h, float wall ) => Door( a, t, s, w, z, h, wall, "trim", PAINTW, false );
void Rm( float x0, float y0, float x1, float y1, float z0, float z1, string style, string floor, string ceil = CEILM, float wains = 0, string wmat = null, (float, float, float, float)? wellUp = null, (float, float, float, float)? wellDown = null, string fstyle = "floor" )
{
	Room( x0, y0, x1, y1, z0, z1, style, PLAST, null, true, false, wains, wmat ); const float e = .05f;
	Use( style ); foreach ( float cx in new[] { x0, x1 } ) foreach ( float cy in new[] { y0, y1 } ) B( PLAST, cx - .02f, cy - .02f, z0 + .16f, cx + .02f, cy + .02f, z1 );   // closes the hairline of daylight in the corners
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
void Flat( string style, string m, float w, float d, float top, float roof )
{
	Use( "bitumen" ); Deck( "roof_bitumen_panels", .25f, .25f, w - .25f, d - .25f, roof, true ); Use( style ); foreach ( var (a, t, l) in new[] { (v3( .25f, d - .25f, roof ), Xp, w - .5f), (v3( w - .25f, .25f, roof ), Xm, w - .5f), (v3( .25f, .25f, roof ), Yp, d - .5f), (v3( w - .25f, d - .25f, roof ), Ym, d - .5f) } ) Skin( m, a, t, l, top );
	Use( "white" ); foreach ( var (a, t, l) in Sides( w, d ) ) Bx( a, t, PAINTW, -.08f, l + .08f, top, top + .1f, -.33f, .1f );
}
void Awning( float x0, float x1, float z, float depth, string a, string b, int n )
{
	for ( int i = 0; i < n; i++ ) { float p = x0 + (x1 - x0) * i / n, q = x0 + (x1 - x0) * (i + 1) / n; Use( i % 2 == 0 ? a : b ); var f = new[] { v3( p, -depth, z - .5f ), v3( q, -depth, z - .5f ), v3( q, -.05f, z ), v3( p, -.05f, z ) }; Face( PLAST, f ); Face( PLAST, f.Select( v => v - Vector3.Up * .012f ).Reverse().ToArray() ); var g = new[] { v3( p, -depth, z - .7f ), v3( q, -depth, z - .7f ), v3( q, -depth, z - .5f ), v3( p, -depth, z - .5f ) }; Face( PLAST, g ); Face( PLAST, g.Select( v => v + v3( 0, .01f ) ).Reverse().ToArray() ); }
	Use( "steel" ); foreach ( float x in new[] { x0, x1 } ) Rod( GALV, v3( x, -.05f, z - .6f ), v3( x, -depth, z - .52f ), .015f );
}
void Guard( Vector3 a, Vector3 b, float gap = .17f, string m = WOOD, string st = "raw" ) { Use( st ); foreach ( float z in new[] { .1f, .98f } ) T( m, a + Vector3.Up * z, b + Vector3.Up * z, .05f, .07f ); int n = Math.Max( 1, (int)MathF.Ceiling( (b - a).Length / gap ) ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( m, p, p + Vector3.Up * .98f, i % 8 == 0 || i == n ? .06f : .03f, i % 8 == 0 || i == n ? .06f : .03f, false ); } }
void SlopeRail( Vector3 a, Vector3 b ) { Use( "raw" ); T( WOOD, a + Vector3.Up * .02f, b + Vector3.Up * .02f, .05f, .28f ); T( POLISH, a + Vector3.Up * 1.02f, b + Vector3.Up * 1.02f, .05f, .07f ); int n = (int)((b - a).Length / .55f); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( WOOD, p, p + Vector3.Up * 1f, .04f, .04f, false ); } }
var roadPts = new Dictionary<string, Vector2[]>(); { var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ).TrimStart( '\uFEFF' ) ); foreach ( var r in doc.RootElement.EnumerateArray() ) { var o = r.EnumerateObject().ToDictionary( p => p.Name.ToLowerInvariant(), p => p.Value ); if ( o["id"].GetString() is "strand" or "row" ) roadPts[o["id"].GetString()] = o["pts"].EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).ToArray(); } }
float RowX( float y ) { var p = roadPts["row"]; for ( int i = 0; i + 1 < p.Length; i++ ) if ( p[i].y >= y && p[i + 1].y <= y ) return p[i].x + (p[i + 1].x - p[i].x) * (p[i].y - y) / MathF.Max( .01f, p[i].y - p[i + 1].y ); return -65; }
Style( "clay", 1, .5f, .32f, true, 55 ); Style( "eave", .62f, .5f, .38f, true, 0, false ); Style( "timberd", .3f, .19f, .12f ); Style( "whitef", .8f, .8f, .78f, true, 0, false );
Style( "stucco", 1, .97f, .91f ); Style( "sand", .86f, .74f, .56f ); Style( "coral", .95f, .52f, .43f ); Style( "turq", .2f, .66f, .66f ); Style( "seaf", .6f, .84f, .74f ); Style( "skyb", .52f, .74f, .88f ); Style( "shake", .95f, .8f, .64f ); Style( "tinroof", .5f, .74f, .66f ); Style( "lava", 1, .95f, .9f ); Style( "lanai", .72f, .5f, .32f ); Style( "terra", .95f, .55f, .38f, true, 0, false ); Style( "board1", .8f, .69f, .54f, true, 0, false ); Style( "board2", .72f, .61f, .47f, true, 0, false ); Style( "palet", 1, .95f, .86f );
Style( "neonw", 1, .92f, .75f, false, 0, false ); Style( "neonp", 1, .2f, .4f, false, 0, false ); Style( "neont", .1f, .9f, .8f, false, 0, false ); Style( "neony", 1, .7f, .12f, false, 0, false ); Style( "globe", 1, .93f, .8f, false, 60, false ); Style( "screen", .12f, .35f, .6f, false, 0, false );
Style( "inkn", .1f, .16f, .28f, false, 0, false ); Style( "inkw", .95f, .94f, .9f, false, 0, false ); Style( "inkr", .7f, .08f, .06f, false, 0, false ); Style( "inkt", .04f, .4f, .42f, false, 0, false ); Style( "signg", .02f, .3f, .16f );
Style( "lemonw", .95f, .84f, .5f ); Style( "iron", .05f, .05f, .055f ); Style( "lampw", .9f, .92f, .9f, true, 40 ); Style( "water", .35f, .8f, .9f, false, 0, false ); Style( "poolb", .2f, .62f, .75f, false, 0, false ); Style( "bike", .32f, .66f, .62f, true, 0, false ); Style( "yel", .95f, .7f, .1f, false, 0, false ); Style( "redkerb", .8f, .12f, .08f ); Style( "kerbp", .8f, .8f, .8f ); Style( "court", .16f, .46f, .56f, true, 0, false ); Style( "court2", .86f, .5f, .34f, true, 0, false ); Style( "ramp", 1, .9f, .74f, true, 40 ); Style( "bulb", 1f, .85f, .5f, false, 40, false ); Style( "picket", .92f, .92f, .88f ); Style( "slab", .93f, .96f, 1, true, 0, false ); Style( "sandy", .92f, .83f, .68f, true, 0, false ); Style( "drift", .92f, .83f, .68f, false, 0, false ); Style( "agave", .34f, .52f, .4f, false, 0, false ); Style( "sail", .97f, .95f, .88f, false, 0 ); Style( "sail2", .25f, .7f, .7f, false, 0 );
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
		for ( int k = 0; k < 4; k++ ) { float a = s0 + (i + prof[k].Item1) * w, b = s0 + (i + prof[k + 1].Item1) * w; if ( MathF.Max( sp[k].b - sp[k].a, sp[k + 1].b - sp[k + 1].a ) < .01f ) continue; Vector2 V( float s, float t ) => new( u0 + (s - s0 - i * w) / 5.6f, v0 + t / 5.6f ); Face( PAVER, new[] { P( a, sp[k].b, prof[k].Item2 ), P( b, sp[k + 1].b, prof[k + 1].Item2 ), P( b, sp[k + 1].a, prof[k + 1].Item2 ), P( a, sp[k].a, prof[k].Item2 ) }, new[] { V( a, sp[k].b ), V( b, sp[k + 1].b ), V( b, sp[k + 1].a ), V( a, sp[k].a ) } ); }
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
var font = new Dictionary<char, string> { ['A'] = "0,0 0,3 1,4 2,3 2,0;0,1.8 2,1.8", ['B'] = "0,0 0,4 1.5,4 2,3.5 2,2.6 1.5,2.1 0,2.1;1.5,2.1 2,1.6 2,.5 1.5,0 0,0", ['C'] = "2,.7 1.4,0 .6,0 0,.7 0,3.3 .6,4 1.4,4 2,3.3", ['D'] = "0,0 0,4 1.3,4 2,3.2 2,.8 1.3,0 0,0", ['E'] = "2,0 0,0 0,4 2,4;0,2 1.6,2", ['F'] = "0,0 0,4 2,4;0,2 1.6,2", ['G'] = "2,3.3 1.4,4 .6,4 0,3.3 0,.7 .6,0 1.4,0 2,.7 2,1.8 1.1,1.8", ['H'] = "0,0 0,4;2,0 2,4;0,2 2,2", ['I'] = "1,0 1,4", ['K'] = "0,0 0,4;2,4 0,1.8;.7,2.5 2,0", ['L'] = "0,4 0,0 2,0", ['M'] = "0,0 0,4 1,2 2,4 2,0", ['N'] = "0,0 0,4 2,0 2,4", ['O'] = "0,.7 0,3.3 .6,4 1.4,4 2,3.3 2,.7 1.4,0 .6,0 0,.7", ['P'] = "0,0 0,4 1.5,4 2,3.4 2,2.4 1.5,1.9 0,1.9", ['Q'] = "0,.7 0,3.3 .6,4 1.4,4 2,3.3 2,.7 1.4,0 .6,0 0,.7;1.2,1 2,0", ['R'] = "0,0 0,4 1.5,4 2,3.4 2,2.4 1.5,1.9 0,1.9;1,1.9 2,0", ['S'] = "0,.6 .6,0 1.4,0 2,.6 2,1.5 1.5,2 .5,2 0,2.5 0,3.4 .6,4 1.4,4 2,3.4", ['T'] = "1,0 1,4;0,4 2,4", ['U'] = "0,4 0,.7 .6,0 1.4,0 2,.7 2,4", ['V'] = "0,4 1,0 2,4", ['W'] = "0,4 .4,0 1,2.6 1.6,0 2,4", ['Y'] = "0,4 1,2 2,4;1,2 1,0", ['1'] = ".4,3.2 1,4 1,0", ['2'] = "0,3.3 .6,4 1.4,4 2,3.3 2,2.6 0,0 2,0", ['3'] = "0,3.4 .6,4 1.4,4 2,3.4 2,2.6 1.4,2 .8,2;1.4,2 2,1.4 2,.6 1.4,0 .6,0 0,.6", ['4'] = "1.5,0 1.5,4 0,1.3 2,1.3", ['-'] = ".4,2 1.6,2" };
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
// ======== Our own models (docs/KIT_GUIDE.md): objects are models, never faces; only buildings, paving, fences, stairs, counters and signs are built. Coordinates are local to the part.
GameObject Kt( string id, float x, float y, float z, float yaw = 0, string version = null ) => KitPut( id, Wd( v3( x, y, z ) ), yaw + turn, part, version );
GameObject Kl( string choices, float x, float y, float z, float yaw = 0, float near = 9 ) => KitAny( choices, Wd( v3( x, y, z ) ), yaw + turn, part, near );
// back is the angle by which it leans away from its front
GameObject Lean( string choices, Vector3 at, float yaw, float back ) { var g = KitAny( choices, Wd( at ), yaw + turn, part ); var q = Rotation.FromYaw( yaw + turn ); float a = back * MathF.PI / 180; g.WorldRotation = Rotation.LookAt( q.Forward, Vector3.Up * MathF.Cos( a ) + q.Left * MathF.Sin( a ) ); return g; }
const string SEATS = "bench_park_cast:white bench_plank:foam bench_timber_block:white bench_plank bench_park_cast", BINS = "bin_slatted:white bin_square:white bin_hooded:navy bin_slatted";
void Globes( float x, float y, float dx, float dy, bool lit, float h = 4.3f ) { Kt( "light_post_globes", x, y, .14f, MathF.Abs( dy ) > .5f ? 90 : 0, "white" ); if ( lit ) Glow( x, y, 4.1f, 13, 1.6f ); }
// Sand yard with a flush edge; a thin sand drift with a ragged outline; an agave rosette
void Yard( float x0, float y0, float x1, float y1 ) { Use( "sandy" ); Deck( SAND, x0, y0, x1, y1, .1f, true ); Use( "slab" ); foreach ( var (a, b, c, d) in new[] { (x0, y0, x1, y0 + .12f), (x0, y1 - .12f, x1, y1), (x0, y0 + .12f, x0 + .12f, y1 - .12f), (x1 - .12f, y0 + .12f, x1, y1 - .12f) } ) Box( PALE, v3( a, b, -.3f ), v3( c, d, .125f ) ); }
void Drift( float x, float y, float rx, float ry, float z = .147f ) { Use( "drift" ); float s = x * 3.1f + y; Vector3 E( int i ) { i %= 22; return v3( x + rx * (.55f + .45f * N1( s + i * .9f )) * MathF.Cos( i * MathF.Tau / 22 ), y + ry * (.55f + .45f * N1( s + i * 1.1f + 9 )) * MathF.Sin( i * MathF.Tau / 22 ), z ); } for ( int i = 0; i < 22; i++ ) Face( SAND, new[] { E( i ), E( i + 1 ), v3( x, y, z + .035f ) } ); }
void Agave( float x, float y, float z, float r ) { Use( "agave" ); float a0 = R01() * 6; for ( int ring = 0; ring < 2; ring++ ) for ( int i = 0; i < 8; i++ ) { float a = a0 + (i + ring * .5f) * MathF.Tau / 8, l = r * (ring == 0 ? 1 : .7f), up = ring == 0 ? .5f : 1.1f; var d = v3( MathF.Cos( a ), MathF.Sin( a ) ); var s = v3( -d.y, d.x ) * (r * .13f); var c = v3( x, y, z ); var m = c + d * (l * .5f) + Vector3.Up * (l * up * .55f); var e = c + d * l + Vector3.Up * (l * up * .8f); foreach ( var f in new[] { new[] { c - s, m - s, m + s, c + s }, new[] { m - s, e, m + s } } ) { Face( PLAST, f ); Face( PLAST, f.Reverse().ToArray() ); } } }
// Shade sail: four corners on posts, stretched to a sagging middle
void Sail( string style, params Vector3[] c ) { Use( "lampw" ); foreach ( var p in c ) if ( p.z < 3.6f ) Rod( STEELP, p.WithZ( 0 ), p + Vector3.Up * .1f, .05f, 8 ); Vector3 P( int i, int j ) { float u = i / 4f, v = j / 4f; return Vector3.Lerp( Vector3.Lerp( c[0], c[1], u ), Vector3.Lerp( c[3], c[2], u ), v ) - Vector3.Up * (.35f * MathF.Sin( u * MathF.PI ) * MathF.Sin( v * MathF.PI )); } Use( style ); for ( int i = 0; i < 4; i++ ) for ( int j = 0; j < 4; j++ ) { var f = new[] { P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) }; Face( PLAST, f ); Face( PLAST, f.Select( q => q - Vector3.Up * .01f ).Reverse().ToArray() ); } }
// Beach shower: post, two heads, valve, slatted tray
void Shower( float x, float y ) => Kt( "shower_post_twin", x, y, .14f, 90, x < -30 ? "white" : "turq" );

// Beach cruiser parked along y, front wheel to +y
void Cruiser( float x, float y, float yaw = 180 ) => Kl( "bicycle_cruiser bike_basket:white bicycle_cruiser:foam bike_basket bicycle_cruiser:butter", x, y, .14f, yaw, 30 );
// Board standing against a wall: at its foot, back (degrees) is where the wall lies, gap how far away
void Board( float x, float y, float z, float len, string style, float back, float gap ) { string c = style switch { "lemon" => "", "coral" => ":coral", "skyb" => ":sky", "whitewash" => ":white", _ => ":foam" }; bool big = len > 2.3f; string id = big ? "surfboard_long_up" : (int)MathF.Round( len * 10 + x * 3 + y * 5 ) % 2 == 0 ? "surfboard_short_up" : "surfboard_fish_up"; Lean( id + c, v3( x, y, z ), back - 90, MathF.Asin( MathF.Min( .3f, (gap - .09f) / (big ? 2.75f : 1.85f) ) ) * 180 / MathF.PI ); }
void Surfboard( float x, float y, float z, float len, string style, float lean ) => Board( x, y, z, len, style, 90, lean + .08f );
void Parasol( float x, float y, float z, string version ) => Kt( "parasol_rib", x, y, z + .2f, 10, version );
void Lounger( float x, float y, float z, string id, string version = null ) => Kt( id, x, y, z, 0, version );
// White boards across the walk: material, width and tints as in harbour2.cs
void Planks( float x0, float y0, float x1, float y1, float z = .14f ) { int n = Math.Max( 1, (int)MathF.Round( (x1 - x0) / .3f ) ); for ( int i = 0; i < n; i++ ) { Use( rng.Next( 3 ) == 0 ? "board2" : "board1" ); float a = x0 + (x1 - x0) * i / n, b = x0 + (x1 - x0) * (i + 1) / n - .012f, u = R01() * 3, v = .13f + R01() * .2f; var c = new[] { v3( a, y0, z ), v3( b, y0, z ), v3( b, y1, z ), v3( a, y1, z ) }; Face( PAINTW, c, c.Select( p => new Vector2( p.y / 2.2f + u, v + (p.x - a) / 2.2f ) ).ToArray() ); } Use( "palet" ); Quad( WOOD, v3( x0, y0, z - .4f ), v3( x1, y0, z - .4f ), v3( x1, y0, z ), v3( x0, y0, z ) ); Quad( WOOD, v3( x1, y0, z - .4f ), v3( x1, y1, z - .4f ), v3( x1, y1, z ), v3( x1, y0, z ) ); Quad( WOOD, v3( x1, y1, z - .4f ), v3( x0, y1, z - .4f ), v3( x0, y1, z ), v3( x1, y1, z ) ); Quad( WOOD, v3( x0, y1, z - .4f ), v3( x0, y0, z - .4f ), v3( x0, y0, z ), v3( x0, y1, z ) ); }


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
// Small ceiling lamp as merged geometry (no object of its own)
void Pendant( float x, float y, float z ) => Kl( "light_basket_s light_saucer_s:turq light_globe_s:white light_saucer_s light_basket_s:white light_saucer_s:coral light_float_s", x, y, z, 0, 6 );
// Projecting bay window: s0..s1 along the front wall, cut through to the room behind
void Bay( float s0, float s1, float z0, float z1, float d, float wall, string frame )
{
	Open( v3( 0, 0 ), Xp, s0, s1, z0, z1, wall, .01f ); Use( frame ); Box( PAINTW, v3( s0 - .05f, -d, z0 - .16f ), v3( s1 + .05f, 0, z0 ) ); Box( PAINTW, v3( s0 - .05f, -d, z1 ), v3( s1 + .05f, 0, z1 + .1f ) ); foreach ( float x in new[] { s0, s1 - .09f } ) { B( PAINTW, x, -d, z0, x + .09f, -d + .09f, z1 ); B( PAINTW, x, -.05f, z0, x + .09f, .02f, z1 ); }
	foreach ( float q in new[] { 1f, 2f } ) { float x = s0 + (s1 - s0) * q / 3; B( PAINTW, x - .03f, -d, z0, x + .03f, -d + .06f, z1 ); } B( PAINTW, s0, -d, z0, s1, -d + .07f, z0 + .06f ); B( PAINTW, s0, -d, z1 - .06f, s1, -d + .07f, z1 ); Pane( v3( 0, 0 ), Xp, s0 + .09f, s1 - .09f, z0 + .06f, z1 - .06f, d - .035f ); Pane( v3( s0 + .045f, 0 ), Ym, .05f, d - .09f, z0, z1, 0 ); Pane( v3( s1 - .045f, -d ), Yp, .09f, d - .05f, z0, z1, 0 );
	Use( "white" ); foreach ( var (x, t) in new[] { (s0, 1f), (s1, -1f) } ) { var f = new[] { v3( x, .01f, z0 ), v3( x, wall, z0 ), v3( x, wall, z1 ), v3( x, .01f, z1 ) }; if ( t > 0 ) Array.Reverse( f ); Face( PLAST, f ); } Quad( PLAST, v3( s0, 0, z0 + .001f ), v3( s1, 0, z0 + .001f ), v3( s1, wall, z0 + .001f ), v3( s0, wall, z0 + .001f ) ); Quad( PLAST, v3( s0, wall, z1 - .001f ), v3( s1, wall, z1 - .001f ), v3( s1, 0, z1 - .001f ), v3( s0, 0, z1 - .001f ) );
}
// White railing with thin uprights
void Rail( Vector3 a, Vector3 b, float gap = .2f ) => Guard( a, b, gap, PAINTW, "white" );
// ======== The Row: five attached beach houses, 5 x 8.5 m each, two floors; numbers 1 and 4 have a roof deck with its own stair from the back yard
void RowHouse( int i )
{
	const float HW = 5, HD = 8.5f, FF = .14f, C1 = 2.84f, F2 = 3.14f, C2 = 5.54f, W = WT, RD = 5.74f; org = v3( -56 + i * 5.02f, -924.5f, YARD ); turn = 0; var F = v3( 0, 0 ); var R = v3( HW, 0 ); var K = v3( HW, HD ); var L = v3( 0, HD ); bool boards = i is 1 or 3, deck = i is 0 or 3, furnish = i == 2; string wall = new[] { "stucco", "lemonw", "coral", "seaf", "sandw" }[i]; float EV = new[] { 6.72f, 5.75f, 6.05f, 5.95f, 6.3f }[i]; var paint = new[] { new Color( .2f, .6f, .6f ), new Color( .3f, .5f, .62f ), new Color( .9f, .84f, .7f ), new Color( .9f, .5f, .38f ), new Color( .2f, .55f, .55f ) }[i];
	// openings
	if ( boards ) Look( "whitef", "white", 0, false, true ); else if ( i == 0 ) Look( "whitef", "stucco", 0, true ); else Look( "timberd", wall, .3f );
	Dr( F, Xp, 3.66f, 1.06f, FF, W, "wooden_door_01a", true, 94, paint ); if ( i == 0 ) Win( F, Xp, .7f, FF + .12f, 2.4f, 2.15f, W, "trim", PAINTW, true, 3 ); else Win( F, Xp, .8f, FF + .7f, 2f, 1.5f, W, "trim", PAINTW, true, 3 ); if ( i == 2 ) Look( "timberd", wall, 0, true );
	if ( i == 2 ) Bay( .7f, 2.5f, F2 + .5f, F2 + 2.05f, .6f, W, "white" ); else if ( i == 0 ) Win( F, Xp, .7f, F2 + .6f, 1.9f, 1.5f, W, "trim", PAINTW, true, 3 ); else Win( F, Xp, .75f, F2 + .72f, 1.15f, 1.35f, W ); if ( i == 3 ) Dr( F, Xp, 2.55f, 1.06f, F2, W, "wooden_door_01a", false, 93, paint ); else Win( F, Xp, 3.2f, F2 + .72f, 1.05f, 1.35f, W );
	Look( "whitef", boards ? "white" : wall, 0, !boards, boards ); Dr( K, Xm, 3.35f, 1.06f, FF, W, "wooden_door_01b", true, 88 ); Win( K, Xm, 1.5f, FF + 1.05f, 1.2f, 1.05f, W ); if ( !deck ) Win( K, Xm, .8f, F2 + .72f, 1f, 1.35f, W ); Win( K, Xm, 3.6f, F2 + 1.1f, .6f, .8f, W );
	if ( i == 0 ) { Win( L, Ym, HD - 2.9f, FF + .9f, 1.3f, 1.25f, W ); Win( L, Ym, HD - 7.5f, FF + 1.1f, 1.2f, 1.05f, W ); Win( L, Ym, HD - 4.2f, F2 + .75f, 1.3f, 1.3f, W ); Win( L, Ym, HD - 7.2f, F2 + 1.2f, .7f, .8f, W ); } if ( i == 4 ) { Win( R, Yp, .55f, FF + .9f, 1.1f, 1.25f, W ); Win( R, Yp, 6, FF + 1.1f, 1.1f, 1.05f, W ); Win( R, Yp, .55f, F2 + .75f, 1.1f, 1.3f, W ); Win( R, Yp, 6.5f, F2 + .75f, 1, 1.3f, W ); }
	Gap( v3( 0, 4.6f ), Xp, 1.2f, 1.3f, FF, 2.25f, .12f ); Dr( v3( HW, 5.82f ), Xm, 1.46f, 1.02f, F2, .12f, "wooden_door_01b", true, 95 ); Dr( v3( 2.35f, 0 ), Yp, 6.45f, 1.02f, F2, .1f, "wooden_door_01b", false, 92 ); if ( deck ) ops.Add( (v3( .2f, HD - .4f, RD ), v3( 1.4f, HD + .12f, 9 )) );
	// walls and roof
	Use( wall ); if ( boards ) { Clap( PAINTW, F, Xp, .5f, i == 1 ? EV + 2.5f * .42f - .08f : EV - .02f, i == 1 ? Gab( HW, EV, .42f ) : Full( HW ), .22f ); Clap( PAINTW, K, Xm, .5f, i == 1 ? EV + 2.5f * .42f - .08f : EV - .02f, i == 1 ? Gab( HW, EV, .42f ) : Full( HW ), .4f ); } else { Skin( STUC, F.WithZ( -.3f ), Xp, HW, EV ); Skin( STUC, K.WithZ( -.3f ), Xm, HW, EV ); } Use( wall ); Skin( STUC, R.WithZ( -.3f ), Yp, HD, EV ); Skin( STUC, L.WithZ( -.3f ), Ym, HD, EV );
	if ( boards ) { Plinth( "sand", STUC, -.3f, .52f, (F, Xp, HW), (K, Xm, HW) ); foreach ( var (y, sy) in new[] { (0f, -1), (HD, 1) } ) foreach ( float x in new[] { .005f, 4.875f } ) { Use( "trim" ); B( PAINTW, x, sy < 0 ? -.045f : y, .5f, x + .12f, sy < 0 ? 0 : y + .045f, EV ); } }
	if ( deck )
	{
		Planks( .2f, .2f, HW - .2f, HD - .2f, RD ); Use( "palet" ); B( WOOD, .2f, .2f, RD - .05f, HW - .2f, HD - .2f, RD - .03f ); B( WOOD, .2f, HD - .22f, RD - .1f, 1.4f, HD + .04f, RD - .002f ); Use( "white" ); foreach ( float x in new[] { .1f, 1.38f } ) B( PAINTW, x, HD - .23f, RD, x + .1f, HD + .01f, EV ); Use( wall ); foreach ( var (a, t, l) in new[] { (v3( .2f, HD - .2f, RD ), Xp, 4.6f), (v3( 4.8f, .2f, RD ), Xm, 4.6f), (v3( .2f, .2f, RD ), Yp, 8.1f), (v3( 4.8f, HD - .2f, RD ), Ym, 8.1f) } ) Skin( STUC, a, t, l, EV );
		Use( "white" ); foreach ( var (a, t, l) in Sides( HW, HD ) ) { if ( t == Xm ) Bx( a, t, PAINTW, 0, 3.6f, EV, EV + .07f, -.24f, .04f ); else Bx( a, t, PAINTW, t == Xp ? -.0f : 0, l, EV, EV + .07f, -.24f, t == Xp ? .05f : .005f ); }
		if ( i == 3 ) { Rail( v3( .1f, .1f, EV - .1f ), v3( 4.9f, .1f, EV - .1f ) ); Rail( v3( .1f, .1f, EV - .1f ), v3( .1f, 8.4f, EV - .1f ) ); Rail( v3( 4.9f, .1f, EV - .1f ), v3( 4.9f, 8.4f, EV - .1f ) ); Rail( v3( 1.5f, 8.4f, EV - .1f ), v3( 4.9f, 8.4f, EV - .1f ) ); }
		// stair from the back yard: up along the east side, a landing, then along the back wall to the deck
		Flight( v3( 0, 13, FF ), Ym, 3.84f, 4.88f, .2f, .225f, 16, true ); Use( "palet" ); B( WOOD, 3.78f, 8.56f, 3.22f, 4.9f, 9.65f, 3.34f ); Flight( v3( 3.8f, 0, 3.34f ), Xm, 8.58f, 9.6f, .2f, .225f, 12, false ); Use( "palet" ); B( WOOD, .06f, 8.52f, RD - .12f, 1.36f, 9.65f, RD ); foreach ( var (x, y, z) in new[] { (3.86f, 9.58f, 3.24f), (4.82f, 8.64f, 3.24f), (4.82f, 9.58f, 3.24f), (.14f, 9.57f, RD - .1f), (2.05f, 9.57f, 4.7f) } ) B( WOOD, x - .06f, y - .06f, -.2f, x + .06f, y + .06f, z );
		foreach ( float x in new[] { 3.82f, 4.9f } ) Incline( v3( x, 13, FF ), v3( x, 9.625f, 3.34f ) ); foreach ( float y in new[] { 8.56f, 9.62f } ) Incline( v3( 3.8f, y, 3.34f ), v3( 1.325f, y, RD ) ); Rail( v3( 4.88f, 8.6f, 3.34f ), v3( 4.88f, 9.62f, 3.34f ) ); Rail( v3( .1f, 9.62f, RD ), v3( 1.34f, 9.62f, RD ) ); Rail( v3( .1f, 8.55f, RD ), v3( .1f, 9.62f, RD ) );
		// shade and seats up there
		if ( i == 0 ) { Kt( "parasol_cafe", 3.4f, 2.5f, RD, 0, "sand" ); Lounger( 2.55f, 2.2f, RD, "lounger_teak", "silver" ); Lounger( 4.2f, 2.2f, RD, "lounger_teak", "silver" ); Kt( "towel_roll", 4.2f, 1.6f, RD + .36f, 10, "waves" ); }
		else { foreach ( float x in new[] { .7f, 4.3f } ) foreach ( float y in new[] { .8f, 4.2f } ) { Use( "palet" ); B( WOOD, x - .06f, y - .06f, RD, x + .06f, y + .06f, 8.05f ); } Use( "palet" ); foreach ( float y in new[] { .8f, 4.2f } ) B( WOOD, .4f, y - .05f, 8.05f, 4.6f, y + .05f, 8.2f ); for ( float y = .55f; y < 4.6f; y += .28f ) B( WOOD, .5f, y - .04f, 8.2f, 4.5f, y + .04f, 8.28f ); Kt( "chair_adirondack", 1.6f, 2.2f, RD, 12, "turq" ); Kt( "chair_adirondack", 3.3f, 2.2f, RD, -14, "coral" ); Kt( "stool_stump", 2.45f, 2.1f, RD, 30, "grey" ); }
	}
	else if ( i == 1 ) { const float PT = .42f; float rz = EV + 2.5f * PT; Use( "shake" ); Roof( PAVER, new[] { v3( 0, HD + .4f, EV ), v3( 0, -.75f, EV ), v3( 2.5f, -.75f, rz ), v3( 2.5f, HD + .4f, rz ) }, Yp, .12f ); Roof( PAVER, new[] { v3( HW, -.75f, EV ), v3( HW, HD + .4f, EV ), v3( 2.5f, HD + .4f, rz ), v3( 2.5f, -.75f, rz ) }, Yp, .12f ); Use( "trim" ); foreach ( float y in new[] { -.74f, HD + .39f } ) foreach ( int k in new[] { -1, 1 } ) T( PAINTW, v3( 2.5f + k * 2.5f, y, EV - .1f ), v3( 2.5f, y, rz - .1f ), .04f, .2f ); Use( "timberd" ); foreach ( float q in new[] { .12f, 2.5f, 4.88f } ) { float z = EV - .2f + MathF.Min( q, HW - q ) * PT; T( DARK, v3( q, 0, z ), v3( q, -.7f, z ), .1f, .13f ); } }
	else if ( i == 2 ) { RoofX( .01f, HW - .01f, HD, EV, .3f, .5f, 0, wall, STUC, "clay", CLAY ); Tails( v3( .2f, 0, EV - .2f ), v3( 4.8f, 0, EV - .2f ), v3( 0, -.45f, -.13f ), .92f ); Use( "clay" ); Roof( CLAY, new[] { v3( .55f, -.85f, F2 + 2.17f ), v3( 2.65f, -.85f, F2 + 2.17f ), v3( 2.65f, -.01f, F2 + 2.4f ), v3( .55f, -.01f, F2 + 2.4f ) }, Xp, .07f ); Tails( v3( .85f, 0, F2 + .26f ), v3( 2.35f, 0, F2 + .26f ), v3( 0, -.55f, 0 ), 1.5f ); }
	else { Flat( wall, STUC, HW, HD, EV, C2 + .22f ); Mission( 2.5f, 2.5f, EV, 7.75f, -.06f, .3f, wall ); Use( "turq" ); Face( STUC, Enumerable.Range( 0, 14 ).Select( q => v3( 2.5f + .3f * MathF.Cos( q * MathF.Tau / 14 ), -.072f, 6.95f + .3f * MathF.Sin( q * MathF.Tau / 14 ) ) ).ToArray() ); }
	// lanais and porches
	if ( i == 0 ) { Use( "palet" ); foreach ( float x in new[] { .25f, 4.75f } ) B( WOOD, x - .07f, -2.35f, -.2f, x + .07f, -2.21f, 2.7f ); B( WOOD, .05f, -2.36f, 2.7f, 4.95f, -2.2f, 2.88f ); for ( float x = .2f; x < 4.9f; x += .46f ) B( WOOD, x - .035f, -2.6f, 2.88f, x + .035f, -.002f, 3f ); Planks( .1f, -2.5f, 3.4f, -.002f, .145f ); Lounger( 1.2f, -1.4f, .145f, "lounger_sling" ); Kt( "chair_beach_sling", 2.5f, -1.3f, .145f, -10, "navy" ); }
	if ( i == 1 ) { Use( "shake" ); Roof( PAVER, new[] { v3( .02f, -2f, 2.68f ), v3( 4.98f, -2f, 2.68f ), v3( 4.98f, -.04f, 3.12f ), v3( .02f, -.04f, 3.12f ) }, Xp, .08f ); Use( "white" ); B( PAINTW, .06f, -1.9f, 2.46f, 4.94f, -1.76f, 2.62f ); foreach ( float x in new[] { .16f, 3.3f, 4.84f } ) { Use( "sand" ); Box( STUC, v3( x - .16f, -1.99f, -.2f ), v3( x + .16f, -1.67f, .85f ) ); Use( "white" ); T( PAINTW, v3( x, -1.83f, .85f ), v3( x, -1.83f, 2.46f ), .16f, .16f ); } Planks( .02f, -1.95f, 3.44f, -.05f, .145f ); Rail( v3( .32f, -1.83f, .145f ), v3( 3.14f, -1.83f, .145f ) ); }
	if ( i == 2 ) { ArcWall( v3( 3.15f, -1.2f ), Xp, 1.8f, -.3f, 2.75f, .25f, wall, true, (.28f, 1.52f, -.3f, 2.45f, .55f) ); Use( "clay" ); Roof( CLAY, new[] { v3( 3f, -1.4f, 2.78f ), v3( 4.99f, -1.4f, 2.78f ), v3( 4.99f, -.01f, 3.1f ), v3( 3f, -.01f, 3.1f ) }, Xp, .07f ); Use( "timberd" ); foreach ( float x in new[] { 3.25f, 4.85f } ) T( DARK, v3( x, -.95f, 2.65f ), v3( x, 0, 2.65f ), .1f, .14f ); }
	if ( i == 3 ) { Use( "white" ); Box( PAINTW, v3( .04f, -1.7f, F2 - .2f ), v3( 4.96f, -.04f, F2 - .02f ) ); Lay( .06f, -1.68f, 4.94f, -.05f, F2 - .014f ); foreach ( float x in new[] { .18f, 3.2f, 4.82f } ) T( PAINTW, v3( x, -1.55f, -.2f ), v3( x, -1.55f, F2 - .2f ), .14f, .14f ); Rail( v3( .12f, -1.6f, F2 - .02f ), v3( 4.88f, -1.6f, F2 - .02f ) ); foreach ( float x in new[] { .12f, 4.88f } ) Rail( v3( x, -1.55f, F2 - .02f ), v3( x, -.06f, F2 - .02f ) ); }
	if ( i == 4 ) { Awning( .55f, 3.05f, 2.78f, 1.0f, "turq", "white", 7 ); ArcWall( v3( 3.2f, -.9f ), Xp, 1.76f, -.3f, 2.95f, .25f, wall, true, (.26f, 1.5f, -.3f, 2.5f, .6f) ); Use( wall ); Box( STUC, v3( 3.2f, -.66f, 2.6f ), v3( 4.96f, -.001f, 2.95f ) ); }
	// linings, stair and rooms
	string c1 = furnish ? "sage" : "white", c2 = "cream"; Sk( c1, PLAST, v3( HW - W, W ), Xm, HW - 2 * W, FF, C1 ); Sk( c1, PLAST, v3( W, W ), Yp, HD - 2 * W, FF, C1 ); Sk( c2, PLAST, v3( W, HD - W ), Xp, HW - 2 * W, FF, C1 ); Sk( c1, PLAST, v3( HW - W, HD - W ), Ym, HD - 2 * W, FF, C2, false );
	Sk( c1, PLAST, v3( W, 4.6f ), Xp, 3.5f, FF, C1 ); Sk( c2, PLAST, v3( 3.7f, 4.72f ), Xm, 3.5f, FF, C1 ); Sk( c1, PLAST, v3( 3.7f, 5.72f ), Ym, 3.52f, FF, C1 ); Sk( c1, PLAST, v3( 3.8f, 2.2f ), Yp, 3.5f, FF, C1, false ); Sk( c1, PLAST, v3( 3.7f, 2.2f ), Xp, .1f, FF, C1, false ); Sk( c2, PLAST, v3( 4.8f, 5.72f ), Xm, 1.1f, FF, C1 );
	var well = (3.8f, 1.95f, 4.8f, 5.7f); Use( "floor" ); Deck( FLOORW, .05f, .05f, HW - .05f, 4.66f, FF, true ); Deck( TILEB, .05f, 4.66f, HW - .05f, HD - .05f, FF, true ); Use( "white" ); Deck( CEILM, W, W, HW - W, HD - W, C1, false, well );
	Flight( v3( 0, 2.2f, FF ), Yp, 3.8f, 4.8f, .2f, .25f, 15, true ); Use( "raw" ); T( POLISH, v3( 4.74f, 2.2f, 1.2f ), v3( 4.74f, 5.6f, 3.92f ), .05f, .06f );
	Use( "floor" ); Deck( FLOORK, .05f, .05f, HW - .05f, HD - .05f, F2, true, well ); Use( "white" ); Skin( PLAST, v3( 4.8f, 1.95f, C1 ), Xm, 1, C2 ); Skin( PLAST, v3( 3.8f, 1.95f, C1 ), Yp, 3.75f, C2 ); Skin( PLAST, v3( 3.8f, 5.7f, FF ), Xp, 1, F2 ); Deck( CEILM, W, W, HW - W, HD - W, C2, false );
	Sk( c2, PLAST, v3( HW - W, W ), Xm, HW - 2 * W, F2, C2 ); Sk( c2, PLAST, v3( W, W ), Yp, HD - 2 * W, F2, C2 ); Sk( "white", PLAST, v3( W, HD - W ), Xp, HW - 2 * W, F2, C2 ); Sk( c2, PLAST, v3( 3.7f, 1.85f ), Xp, 1.1f, F2, C2 ); Sk( c2, PLAST, v3( 3.7f, 5.7f ), Ym, 3.85f, F2, C2 ); Sk( c2, PLAST, v3( W, 5.7f ), Xp, 3.5f, F2, C2 );
	Sk( "white", PLAST, v3( 3.8f, 5.82f ), Xm, 3.6f, F2, C2 ); Sk( "white", PLAST, v3( 3.8f, 5.7f ), Yp, .12f, F2, C2, false ); Sk( "white", PLAST, v3( 2.35f, 5.82f ), Yp, 2.48f, F2, C2 ); Sk( "white", TILEW, v3( 2.25f, HD - W ), Ym, 2.48f, F2, C2 );
	Pendant( 1.9f, 2.6f, C1 ); Pendant( 2.4f, 6.6f, C1 ); Pendant( 2f, 3f, C2 ); Pendant( 3.5f, 7f, C2 ); Glow( 2.4f, 4f, C1 - .35f, 6.5f, 1.1f ); Glow( 2.9f, 5f, C2 - .35f, 6.5f, 1f ); Inside( "", furnish, FF, F2 ); Stash();
}
// Closed string and handrail along an outdoor flight
void Incline( Vector3 a, Vector3 b ) { Use( "palet" ); T( WOOD, a - Vector3.Up * .02f, b - Vector3.Up * .02f, .05f, .3f ); Use( "white" ); T( PAINTW, a + Vector3.Up * 1.02f, b + Vector3.Up * 1.02f, .05f, .07f ); int n = (int)((b - a).Length / .5f); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( PAINTW, p, p + Vector3.Up * 1f, .035f, .035f, false ); } }
void Houses()
{
	if ( !Part( "Row Houses", v3( 0, 0, YARD ), 0 ) ) return; for ( int i = 0; i < 5; i++ ) RowHouse( i );
	// yard pieces that stand against the walls (world metres)
	org = v3( 0, 0, YARD ); string[] st = { "lemon", "coral", "skyb", "whitewash", "turq" }; for ( int i = 0; i < 3; i++ ) BoardAt( -56.42f, -921.2f + i * .7f, .1f, 2.1f + (i % 2) * .25f, st[i], Xp, .32f ); Use( "palet" ); B( WOOD, -56.55f, -921.6f, .1f, -56.45f, -919.4f, .22f ); for ( int i = 0; i < 2; i++ ) BoardAt( -30.5f, -921f - i * .75f, .14f, 2.2f, st[i + 3], Xm, .3f );
	Cruiser( -39.8f, -928.2f ); Lounger( -49.7f, -925.7f, .145f, "lounger_sling", "stripe" ); Kt( "lounger_low_pair", -42.7f, -928.4f, .1f, 0, "coral" ); Kt( "towel_hung", -51.9f, -931.3f, .15f, 0, "waves" ); foreach ( var (x, y, r) in new[] { (-55.2f, -930.2f, .6f), (-50.2f, -929.8f, .5f), (-45.4f, -930.3f, .55f), (-43.4f, -925.4f, .45f), (-40.2f, -930.4f, .5f), (-35.2f, -929.8f, .7f), (-33.6f, -930.4f, .5f), (-34.2f, -925.6f, .5f), (-56.4f, -923f, .4f), (-56.4f, -917f, .45f) } ) Agave( x, y, .1f, r );
	// wetsuits on a rail by the back stair of number 1, an outdoor rinse shower on the west wall
	Use( "lampw" ); Rod( STEELP, v3( -56.12f, -918.4f, .1f ), v3( -56.12f, -918.4f, 2.3f ), .03f, 8 ); T( STEELP, v3( -56.12f, -918.4f, 2.28f ), v3( -56.62f, -918.4f, 2.28f ), .03f, .03f ); Kt( "wetsuit_hung", -56.45f, -918.4f, .59f ); Done();
}
// ======== Sandbar: surf and bait shop, 8 x 9 m, sky-blue boards under a deep craftsman gable
void Shop()
{
	if ( !Part( "Tackle Shop", v3( -27.6f, -924.5f, YARD ), 0 ) ) return;
	const float SW = 8, SD = 9, FF = .14f, C1 = 3.2f, EV = 3.5f, PT = .42f, W = WT; float rz = EV + SW / 2 * PT; var F = v3( 0, 0 ); var R = v3( SW, 0 ); var K = v3( SW, SD ); var L = v3( 0, SD ); Look( "whitef", "white", 0, false, true );
	Dr( F, Xp, 3.4f, 1.2f, FF, W, "wooden_door_01a", false, 96, new Color( .95f, .52f, .4f ) ); Win( F, Xp, .7f, FF + .6f, 2.2f, 1.85f, W, "trim", PAINTW, true, 3 ); Win( F, Xp, 5.1f, FF + .85f, 2.2f, 1.6f, W, "trim", PAINTW, true, 3 ); Win( R, Yp, 4.6f, 1.2f, 1.2f, 1.3f, W ); Win( L, Ym, 5.2f, 1.2f, 1.2f, 1.3f, W ); Win( K, Xm, 1.2f, 1.5f, 1f, 1f, W ); Dr( K, Xm, 5f, 1.1f, FF, W, "wooden_door_01b", false, 92 ); Gap( v3( 0, 6.5f ), Xp, 1f, 1.1f, FF, 2.3f, .12f );
	Use( "skyb" ); Clap( PAINTW, F, Xp, .5f, rz - .1f, Gab( SW, EV, PT ), .22f ); Clap( PAINTW, K, Xm, .5f, rz - .1f, Gab( SW, EV, PT ), .3f ); Clap( PAINTW, R, Yp, .5f, EV - .02f, Full( SD ), .3f ); Clap( PAINTW, L, Ym, .5f, EV - .02f, Full( SD ), .3f ); foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (SW, 0, 1, -1), (0, SD, -1, 1), (SW, SD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, .5f, EV );
	Plinth( "sand", STUC, -.3f, .52f, Sides( SW, SD ) ); Gable( PAVER, 0, SW, -1.5f, SD + .5f, EV, PT, .6f, "shake" ); Use( "white" ); foreach ( float q in new[] { .12f, 2.6f, 5.4f, 7.88f } ) { float z = EV - .24f + MathF.Min( q, SW - q ) * PT; T( PAINTW, v3( q, 0, z ), v3( q, -1.42f, z ), .12f, .16f ); if ( q is < 1 or > 7 ) T( PAINTW, v3( q, 0, z - .9f ), v3( q, -1.1f, z - .08f ), .08f, .09f ); }
	Letters( "SANDBAR", v3( SW / 2, -.06f, 3.42f ), Xp, .52f, "coralink", PAINTW, .09f, null, .05f ); Letters( "SURF AND BAIT", v3( SW / 2, -.06f, 2.92f ), Xp, .26f, "inkn", PAINTW, .042f, null, .04f );   // low enough to be read under the deep eaves
	// walk-up bait hatch with a counter, boards for hire beside the door
	Use( "lanai" ); Bx( F, Xp, WOOD, 5f, 7.4f, .92f, .98f, 0, .42f ); foreach ( float q in new[] { 5.3f, 7.1f } ) T( WOOD, v3( q, 0, .6f ), v3( q, -.36f, .92f ), .06f, .07f ); string[] st = { "lemon", "coral", "whitewash", "seaf" }; for ( int i = 0; i < 4; i++ ) Surfboard( .5f + i * .62f, -.5f, .14f, 2f + (i % 2) * .22f, st[i], .3f ); Use( "lanai" ); B( WOOD, .15f, -.6f, .14f, 2.7f, -.5f, .26f );
	Room( W, W, SW - W, 6.5f, FF, C1, "cream", PLAST, FLOORK ); Room( W, 6.62f, SW - W, SD - W, FF, C1, "white", PLAST, CONC );
	foreach ( float y in new[] { 2.2f, 4.6f } ) Strip( 4, y, C1 - .02f, false ); Glow( 4, 4.6f, C1 - .35f, 9, 1.4f ); ShopFit( FF ); Done();
}
// ======== Ember Reef: beach grill and tavern, 16 x 10 m. Open front, lanai, terrace on the lanai roof, Hawaiian double-pitched roof; a hidden room upstairs
void Pub()
{
	if ( !Part( "Pub", v3( -16.5f, -923, YARD ), 0 ) ) return;
	const float PW = 16, PD = 10, FF = .14f, C1 = 3.24f, F2 = 3.54f, C2 = 6.04f, EV = 6.3f, W = WT, LD = 3.3f; var F = v3( 0, 0 ); var R = v3( PW, 0 ); var K = v3( PW, PD ); var L = v3( 0, PD ); var red = new Color( .95f, .5f, .38f );
	Look( "whitef", "white", 0, false, true ); Dr( F, Xp, 7.4f, 1.15f, FF, W, "wooden_door_01a", false, 98, red ); Gap( F, Xp, .8f, 5.9f, FF, 2.75f, W ); Gap( F, Xp, 9.3f, 5.9f, FF, 2.75f, W ); Use( "slab" ); foreach ( float s in new[] { .8f, 9.3f } ) Bx( F, Xp, PALE, s, s + 5.9f, 0, FF - .003f, -W, -.001f );
	foreach ( float s in new[] { 2.5f, 13f } ) Win( F, Xp, s, F2 + .75f, 1.3f, 1.45f, W ); Dr( F, Xp, 5.6f, 1.15f, F2, W, "wooden_door_01a", false, 95, red ); Dr( F, Xp, 9.6f, 1.15f, F2, W, "wooden_door_01a", true, 95, red ); Win( F, Xp, 7.1f, F2 + .75f, 1.8f, 1.45f, W, "trim", PAINTW, true, 3 );
	Dr( R, Yp, 5.2f, 1.2f, FF, W, "wooden_door_01a", false, 95, red ); Win( R, Yp, 1.3f, FF + .8f, 2.4f, 1.6f, W, "trim", PAINTW, true, 3 ); foreach ( float s in new[] { 1.8f, 4.6f, 7f } ) Win( R, Yp, s, F2 + .75f, 1.2f, 1.45f, W ); Win( L, Ym, 4.4f, F2 + .85f, .9f, 1.2f, W, "trim", PAINTW, false );
	Dr( K, Xm, 10.8f, 1.15f, FF, W, "wooden_door_01b", false, 95 ); Win( K, Xm, 13.2f, FF + 1.2f, 1.4f, 1f, W ); Win( K, Xm, 7.8f, FF + 1.6f, .7f, .7f, W ); foreach ( float s in new[] { 2f, 6.8f, 11.6f } ) Win( K, Xm, s, F2 + .75f, 1.1f, 1.45f, W );
	Gap( v3( 0, 6.7f ), Xp, 5.35f, 1.1f, FF, 2.35f, .12f ); Dr( v3( 0, 6.7f ), Xp, 7.3f, 1.05f, FF, .12f, "wooden_door_01b", true, 92 );
	// stucco below, white boards above, lava base
	Use( "stucco" ); foreach ( var (a, t, l) in Sides( PW, PD ) ) Skin( STUC, a.WithZ( -.3f ), t, l, 3.4f ); Use( "whitewash" ); foreach ( var (a, t, l) in Sides( PW, PD ) ) Clap( PAINTW, a, t, 3.4f, EV - .02f, Full( l ), .24f ); foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (PW, 0, 1, -1), (0, PD, -1, 1), (PW, PD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, 3.4f, EV ); Plinth( "lava", LAVA, -.3f, .8f, Sides( PW, PD ) ); Use( "white" ); foreach ( var (a, t, l) in new[] { (R, Yp, PD), (K, Xm, PW), (L, Ym, PD) } ) Bx( a, t, PAINTW, -.06f, l + .06f, 3.32f, 3.48f, 0, .07f );
	HipD( -.03f, PW + .03f, -.03f, PD + .03f, EV + .02f, .55f, 1.3f, .9f, .32f, "shake", PAVER ); Mural( L, Ym, .5f, PD - .5f, .82f, 3.2f ); Mural( K, Xm, .5f, 7.2f, .82f, 3.2f );
	// folded glass panels stacked at the ends of both openings
	foreach ( var (s, k) in new[] { (.88f, 1), (6.62f, -1), (9.38f, 1), (15.12f, -1) } ) for ( int i = 0; i < 2; i++ ) { float x = s + k * i * .09f; Use( "whitef" ); foreach ( var (y0, y1, z0, z1) in new[] { (.25f, .32f, .18f, 2.8f), (1.03f, 1.1f, .18f, 2.8f), (.32f, 1.03f, .18f, .3f), (.32f, 1.03f, 2.7f, 2.8f) } ) B( PAINTW, x - .02f, y0, z0, x + .02f, y1, z1 ); Pane( v3( x, 0 ), Yp, .32f, 1.03f, .3f, 2.7f, 0 ); }
	// lanai with the roof terrace on it
	const float TZ = F2 - .02f; Use( "white" ); Box( PAINTW, v3( -.1f, -LD, TZ - .24f ), v3( PW + .1f, -.05f, TZ - .06f ) ); Lay( -.1f, -LD, PW + .1f, -.05f, TZ ); Use( "palet" ); foreach ( var (a, b) in new[] { (v3( -.1f, -LD, TZ - .03f ), v3( PW + .1f, -LD, TZ - .03f )), (v3( -.1f, -LD, TZ - .03f ), v3( -.1f, -.05f, TZ - .03f )), (v3( PW + .1f, -LD, TZ - .03f ), v3( PW + .1f, -.05f, TZ - .03f )) } ) T( PAINTW, a, b, .06f, .055f );
	foreach ( float x in new[] { .15f, 4f, 7.1f, 8.9f, 12f, 15.85f } ) { Carved( x, -LD + .25f, .85f, TZ - .24f, .1f ); Use( "lava" ); Box( LAVA, v3( x - .26f, -LD - .01f, -.2f ), v3( x + .26f, -LD + .51f, .85f ) ); } Tails( v3( .6f, -.05f, TZ - .3f ), v3( PW - .6f, -.05f, TZ - .3f ), v3( 0, -LD + .1f, 0 ), 1.48f );
	Rail( v3( 0, -LD + .1f, TZ ), v3( PW, -LD + .1f, TZ ), .22f ); foreach ( float x in new[] { 0f, PW } ) Rail( v3( x, -LD + .15f, TZ ), v3( x, -.08f, TZ ), .22f ); foreach ( float x in new[] { 2f, 5.5f, 8f, 10.5f, 14f } ) Kt( "light_float_s", x, -1.6f, TZ - .24f );
	foreach ( var (x, s) in new[] { (2.6f, "sand"), (13.4f, "navy") } ) { Lounger( x - .5f, -1.7f, TZ, "lounger_teak", s ); Lounger( x + .5f, -1.7f, TZ, "lounger_teak", s ); }
	// neon name on the lanai edge, painted name on the side towards Tide Walk
	Use( "turq" ); B( PAINTW, 4.1f, -LD - .1f, TZ + .1f, 11.9f, -LD - .02f, TZ + 1.02f ); Letters( "EMBER REEF", v3( 8, -LD - .13f, TZ + .67f ), Xp, .56f, "neonw", NEON, .075f ); Letters( "GRILL AND TAVERN", v3( 8, -LD - .11f, TZ + .24f ), Xp, .19f, "inkw", PAINTW, .032f, null, .02f ); Letters( "EMBER REEF GRILL", v3( PW + .06f, 5f, 3.08f ), Yp, .3f, "inkt", PAINTW, .045f, null, .03f );
	// inside, ground floor: bar room with the stair, kitchen, washroom
	string bw = "cream"; Sk( bw, PLAST, v3( PW - W, W ), Xm, PW - 2 * W, FF, C1 ); Sk( bw, PLAST, v3( W, W ), Yp, 6.5f, FF, C1 ); Sk( bw, PLAST, v3( PW - W, PD - W ), Ym, PD - 2 * W, FF, C1 ); Sk( bw, PLAST, v3( 9, PD - W ), Xp, 6.8f, FF, C1, false ); Sk( bw, PLAST, v3( W, 6.7f ), Xp, 8.8f, FF, C1 ); Sk( bw, PLAST, v3( 9, 6.7f ), Yp, 3.1f, FF, C1 );
	Sk( "white", TILEW, v3( 6.6f, 6.82f ), Xm, 6.4f, FF, C1 ); Sk( "white", TILEW, v3( W, 6.82f ), Yp, 2.98f, FF, C1 ); Sk( "white", TILEW, v3( W, PD - W ), Xp, 6.4f, FF, C1 ); Sk( "white", TILEW, v3( 6.6f, PD - W ), Ym, 2.98f, FF, C1 );
	Sk( "white", TILEW, v3( 8.9f, 6.82f ), Xm, 2.18f, FF, C1 ); Sk( "white", TILEW, v3( 6.72f, 6.82f ), Yp, 2.98f, FF, C1 ); Sk( "white", TILEW, v3( 6.72f, PD - W ), Xp, 2.18f, FF, C1 ); Sk( "white", TILEW, v3( 8.9f, PD - W ), Ym, 2.98f, FF, C1 );
	var well = (9.9f, 8.7f, 14.28f, 9.8f); Use( "floor" ); Deck( FLOORW, .05f, .05f, PW - .05f, 6.76f, FF, true ); Deck( FLOORW, 8.95f, 6.76f, PW - .05f, PD - .05f, FF, true ); Deck( TILEB, .05f, 6.76f, 8.95f, PD - .05f, FF, true ); Use( "white" ); Deck( CEILM, W, W, PW - W, PD - W, C1, false, well );
	Flight( v3( 10.12f, 0, FF ), Xp, 8.74f, 9.8f, .2f, .26f, 17, false ); Use( "raw" ); foreach ( float y in new[] { 8.72f } ) { T( WOOD, v3( 10.1f, y, FF + .05f ), v3( 14.28f, y, F2 - .15f ), .05f, .28f ); T( POLISH, v3( 10.2f, y, FF + 1.1f ), v3( 14.28f, y, F2 + .98f ), .05f, .07f ); for ( float x = 10.25f; x < 14.2f; x += .52f ) { float z = FF + (x - 10.1f) * .77f; T( WOOD, v3( x, y, z ), v3( x, y, z + 1.02f ), .045f, .045f, false ); } }
	Use( "raw" ); foreach ( float y in new[] { 1.8f, 3.4f, 5f } ) B( WOOD, W, y - .1f, C1 - .2f, PW - W, y + .1f, C1 - .005f );
	// upper floor: clear function room; the west wall is a panelled partition
	Use( "floor" ); Deck( FLOORK, .05f, .05f, PW - .05f, PD - .05f, F2, true, well ); Use( "white" ); Skin( PLAST, v3( 9.9f, 8.7f, C1 ), Yp, 1.1f, F2 ); Skin( PLAST, v3( 14.28f, 9.8f, FF ), Ym, 1.1f, F2 ); Skin( PLAST, v3( 14.28f, 8.7f, C1 ), Xm, 4.38f, F2 ); Deck( CEILM, W, W, PW - W, PD - W, C2, false );
	Hideaway( F2, C2 ); Sk( "cream", PLAST, v3( PW - W, W ), Xm, PW - 2 * W, F2, C2 ); Sk( "cream", PLAST, v3( W, W ), Yp, PD - 2 * W, F2, C2 ); Sk( "cream", PLAST, v3( W, PD - W ), Xp, PW - 2 * W, FF + 3.4f, C2, false ); Sk( "cream", PLAST, v3( PW - W, PD - W ), Ym, PD - 2 * W, F2, C2 ); Sk( "cream", PLAST, v3( 9, PD - W ), Xp, 6.8f, C1, F2, false );
	Use( "raw" ); foreach ( var (a, b) in new[] { (v3( 9.86f, 8.66f, F2 ), v3( 14.28f, 8.66f, F2 )), (v3( 9.86f, 8.66f, F2 ), v3( 9.86f, 9.78f, F2 )) } ) { foreach ( float z in new[] { .12f, .98f } ) T( POLISH, a + Vector3.Up * z, b + Vector3.Up * z, .05f, .07f ); int n = (int)MathF.Ceiling( (b - a).Length / .16f ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( WOOD, p, p + Vector3.Up * .98f, .03f, .03f, false ); } }
	foreach ( float x in new[] { 3f, 8f, 13f } ) { Kt( "light_rattan_s", x, 2.6f, C1 ); Kt( "light_rattan_m", x, 4.6f, C2, 0, "white" ); } Glow( 8f, 3.6f, C1 - .5f, 11.5f, 1.7f ); Glow( 5f, 8.3f, C1 - .4f, 6f, 1.1f, true ); Glow( 9f, 5, C2 - .4f, 11, 1.5f );
	PubFit( FF ); Done();
}
// ======== Row Boardworks: surfboard shaping and boat workshop, 12 x 16 m, 6 x 4.2 m door opening to the south
void Shed()
{
	if ( !Part( "Boat Shed", v3( -90, -922, YARD ), 0 ) ) return;
	const float BW = 12, BD = 16, FF = .14f, EV = 5.2f, PT = .4f, W = .16f; float rz = EV + BW / 2 * PT; var F = v3( 0, 0 ); var R = v3( BW, 0 ); var K = v3( BW, BD ); var L = v3( 0, BD ); Func<float, float> top = s => EV - .02f + MathF.Min( s, BW - s ) * PT; Look( "whitef", "white", 0, false, true );
	Door( F, Xp, 3, 6, FF, 4.2f, W, "trim", PAINTW, true ); ops[^1] = (ops[^1].lo.WithZ( -1 ), ops[^1].hi); Dr( R, Yp, 12.9f, 1.15f, FF, W, "wooden_door_01b", false, 92, null, true ); foreach ( float s in new[] { 1.6f, 5f, 8.4f } ) { Win( R, Yp, s, 1.9f, 1.8f, 1.4f, W, "trim", PAINTW, true, 3 ); Win( L, Ym, s + 3, 1.9f, 1.8f, 1.4f, W, "trim", PAINTW, true, 3 ); } foreach ( float s in new[] { 2.2f, 7.8f } ) Win( K, Xm, s, 2f, 2f, 1.4f, W, "trim", PAINTW, true, 3 );
	foreach ( var (a, t, l, g) in new[] { (F, Xp, BW, true), (K, Xm, BW, true), (R, Yp, BD, false), (L, Ym, BD, false) } ) { Use( "shedw" ); Boards( PAINTW, a, t, l, -.2f, g ? top : _ => EV, .4f ); } foreach ( var (a, t, l) in new[] { (R, Yp, BD), (L, Ym, BD), (K, Xm, BW) } ) { Use( "turq" ); foreach ( var (p, q) in Cut( 0, l, Holes( a, t ).Where( h => h.z0 < .8f ).Select( h => (h.s0 - .1f, h.s1 + .1f) ) ) ) Bx( a, t, PAINTW, p, q, -.1f, .8f, .02f, .05f ); }
	Gable( RIB, 0, BW, -.7f, BD + .5f, EV, PT, .6f, "tin", .07f, WOOD ); Use( "conc" ); Deck( CONC, .02f, .02f, BW - .02f, BD - .02f, FF, true ); Use( "slab" ); Quad( PALE, v3( 3, -.02f, FF - .001f ), v3( 9, -.02f, FF - .001f ), v3( 9, .03f, FF - .001f ), v3( 3, .03f, FF - .001f ) );
	foreach ( int k in new[] { -1, 1 } )
	{
		float h = 6 + k * 2.96f, d = -k; void Bd( float a, float b, float y0, float y1, float lo, float hi ) => B( PAINTW, MathF.Min( h + d * a, h + d * b ), y0, lo, MathF.Max( h + d * a, h + d * b ), y1, hi );
		Leaf( "Shed Door", v3( h, -.13f, 0 ), k * 172, k * -172, ("turq", () => { for ( int i = 0; i < 10; i++ ) Bd( i * .294f, i * .294f + .289f, -.13f, -.09f, .19f, 4.26f ); }), ("white", () => { foreach ( var (p, q, lo, hi) in new[] { (0f, 2.93f, .19f, .37f), (0, 2.93f, 4.08f, 4.26f), (0, 2.93f, 2.1f, 2.26f), (0, .16f, .37f, 4.08f), (2.77f, 2.93f, .37f, 4.08f) } ) Bd( p, q, -.09f, -.065f, lo, hi ); }) );
	}
	Use( "raw" ); foreach ( float y in new[] { .3f, 4f, 8f, 12f, 15.7f } ) { T( WOOD, v3( W, y, EV - .05f ), v3( BW - W, y, EV - .05f ), .16f, .26f ); foreach ( int k in new[] { -1, 1 } ) { T( WOOD, v3( 6 + k * 5.85f, y, EV - .1f ), v3( 6, y, rz - .25f ), .14f, .2f ); B( WOOD, 6 + k * 5.88f - .08f, y - .08f, FF, 6 + k * 5.88f + .08f, y + .08f, EV ); T( WOOD, v3( 6 + k * 3, y, EV ), v3( 6 + k * 3, y, EV + 1f ), .1f, .1f ); } T( WOOD, v3( 6, y, EV ), v3( 6, y, rz - .3f ), .12f, .14f ); } foreach ( int k in new[] { -1, 1 } ) foreach ( float q in new[] { 1.5f, 3f, 4.5f } ) T( WOOD, v3( 6 + k * q, .1f, rz - q * PT - .14f ), v3( 6 + k * q, BD - .1f, rz - q * PT - .14f ), .1f, .1f );
	Letters( "ROW BOARDWORKS", v3( 6, -.06f, 5.72f ), Xp, .66f, "inkt", PAINTW, .11f, null, .05f ); Letters( "BOARDS SHAPED - HULLS MENDED", v3( 6, -.06f, 5.02f ), Xp, .3f, "inkn", PAINTW, .045f, null, .04f );
	// the shop's long board hung over the door
	foreach ( float y in new[] { 4f, 11.5f } ) { Strip( 3.5f, y, EV - .2f ); Strip( 8.5f, y, EV - .2f ); } Glow( 6, 8, EV - .8f, 14, 2f, true ); ShedFit( FF ); Done();
}
// ======== Beach studio, 4.4 x 6.4 m: one room below, one above with its own outside stair and a balcony to the sea. kind 0 low gable, 1 flat roof
void Studio( int kind )
{
	const float NW = 4.4f, ND = 6.4f, FF = .14f, C1 = 2.74f, F2 = 3.04f, W = .16f, PT = .42f; org = v3( kind == 0 ? -103.6f : -97.6f, -924.5f, YARD ); turn = 0; string wall = kind == 0 ? "skyb" : "lemonw"; float EV = kind == 0 ? 5.7f : 6.0f, C2 = 5.45f, rz = EV + NW / 2 * PT; int sd = kind == 0 ? -1 : 1; var F = v3( 0, 0 ); var R = v3( NW, 0 ); var K = v3( NW, ND ); var L = v3( 0, ND ); var paint = kind == 0 ? new Color( .95f, .5f, .38f ) : new Color( .2f, .6f, .6f ); Look( "whitef", "white", 0, false, true );
	Dr( F, Xp, 2.2f, 1.06f, FF, W, "wooden_door_01a", true, 92, paint ); Win( F, Xp, .5f, FF + .75f, 1.3f, 1.4f, W ); Dr( F, Xp, 2.2f, 1.06f, F2, W, "wooden_door_01a", true, 92, paint ); Win( F, Xp, .5f, F2 + .7f, 1.3f, 1.35f, W ); Win( K, Xm, 1.4f, FF + .95f, 1.5f, 1.2f, W ); Win( K, Xm, 1.4f, F2 + .75f, 1.5f, 1.25f, W );
	// side with the stair: the upper door; other side: windows
	if ( sd < 0 ) { Dr( L, Ym, ND - 5.2f, 1.06f, F2, W, "wooden_door_01b", true, 92, paint ); Win( R, Yp, 2.4f, FF + .9f, 1.2f, 1.2f, W ); Win( R, Yp, 2.4f, F2 + .75f, 1.2f, 1.25f, W ); Win( L, Ym, .5f, FF + 1.1f, .8f, .9f, W ); } else { Dr( R, Yp, 4.14f, 1.06f, F2, W, "wooden_door_01b", false, 92, paint ); Win( L, Ym, 2.6f, FF + .9f, 1.2f, 1.2f, W ); Win( L, Ym, 2.6f, F2 + .75f, 1.2f, 1.25f, W ); Win( R, Yp, 5.4f, FF + 1.1f, .7f, .9f, W ); }
	Use( wall ); foreach ( var (a, t, l) in Sides( NW, ND ) ) Clap( PAINTW, a, t, .45f, kind == 0 && t.y == 0 ? rz - .08f : EV - .02f, kind == 0 && t.y == 0 ? Gab( NW, EV, PT ) : Full( l ), .22f ); foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (NW, 0, 1, -1), (0, ND, -1, 1), (NW, ND, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, .45f, EV, .11f ); Plinth( "sand", STUC, -.3f, .47f, Sides( NW, ND ) );
	if ( kind == 0 ) Gable( PAVER, 0, NW, -1.3f, ND + .4f, EV, PT, .4f, "shake", .1f ); else { Flat( wall, STUC, NW, ND, EV, C2 + .2f ); Use( "white" ); foreach ( var (a, t, l) in Sides( NW, ND ) ) Bx( a, t, PAINTW, -.1f, l + .1f, EV - .22f, EV - .05f, 0, .1f ); }
	Rm( W, W, NW - W, ND - W, FF, C1, "white", FLOORW ); Rm( W, W, NW - W, ND - W, F2, C2, "cream", FLOORK ); Pendant( 2.2f, 3.2f, C1 ); Pendant( 2.2f, 3.2f, C2 ); KitchenCorner( kind, FF ); Glow( 2.2f, 3.2f, 2.3f, 7f, 1.3f );
	// balcony on posts, sheltering the lower door
	Use( "white" ); Box( PAINTW, v3( .0f, -1.35f, F2 - .2f ), v3( NW, -.05f, F2 - .03f ) ); Lay( .02f, -1.33f, NW - .02f, -.05f, F2 - .02f ); foreach ( float x in new[] { .1f, NW - .1f } ) T( PAINTW, v3( x, -1.24f, -.2f ), v3( x, -1.24f, F2 - .2f ), .12f, .12f ); Rail( v3( .05f, -1.28f, F2 - .02f ), v3( NW - .05f, -1.28f, F2 - .02f ) ); foreach ( float x in new[] { .06f, NW - .06f } ) Rail( v3( x, -1.24f, F2 - .02f ), v3( x, -.06f, F2 - .02f ) );
	// outside stair climbing north along the side wall to a landing at the upper door
	float w0 = sd < 0 ? -1.12f : NW + .07f, w1 = sd < 0 ? -.07f : NW + 1.12f, go = .25f, y0 = .35f; int n = 15; float rise = (F2 - FF) / n, y1 = y0 + go * (n - 1); Flight( v3( 0, y0, FF ), Yp, w0, w1, rise, go, n, true ); Use( "palet" ); B( WOOD, w0, y1 - .02f, F2 - .13f, w1, 5.35f, F2 - .005f ); foreach ( var (x, y) in new[] { (w0 + .07f, y1 + .05f), (w1 - .07f, y1 + .05f), (w0 + .07f, 5.27f), (w1 - .07f, 5.27f) } ) B( WOOD, x - .06f, y - .06f, -.2f, x + .06f, y + .06f, F2 - .1f );
	float ox = sd < 0 ? w0 + .03f : w1 - .03f; Incline( v3( ox, y0, FF ), v3( ox, y1, F2 ) ); Rail( v3( ox, y1, F2 ), v3( ox, 5.32f, F2 ) ); Rail( v3( w0 + .04f, 5.32f, F2 ), v3( w1 - .04f, 5.32f, F2 ) ); Letters( kind == 0 ? "STUDIO 1" : "STUDIO 2", v3( 1.15f, -.06f, 2.62f ), Xp, .2f, "inkn", PAINTW, .035f, null, .03f ); Stash();
}
void KitchenCorner( int kind, float z ) { Counter( v3( .95f, 5.66f ), Xp, 1.9f, .56f, .9f, "counter", "wood_trim_03", z, .6f ); }
void Studios()
{
	if ( !Part( "Beach Studios", v3( 0, 0, YARD ), 0 ) ) return; Studio( 0 ); Studio( 1 ); org = v3( 0, 0, YARD ); BoardAt( -97.81f, -921.2f, .14f, 2.2f, "coral", Xp, .13f ); BoardAt( -97.81f, -920.4f, .14f, 2.4f, "whitewash", Xp, .13f ); BoardAt( -98.85f, -919.2f, .14f, 2.2f, "turq", Xm, .28f ); Done();
}
Style( "sandw", .93f, .84f, .68f ); Style( "coralink", .85f, .28f, .2f, false, 0, false ); Style( "shedw", .9f, .92f, .88f );
// ---- Furniture and fittings
// Built leaf on a hinge, made in its shut position and then turned open; the parts under the hinge object move with it.
void Leaf( string name, Vector3 hinge, float stand, float target, params (string style, Action build)[] parts )
{
	var k = new GameObject( true, name ) { Parent = part }; k.Tags.Add( "world" ); k.WorldPosition = Wd( hinge ) * U;
	foreach ( var (st, build) in parts ) { var keep = faces; faces = new(); build(); faces = faces.Select( f => (f.m, f.p.Select( Wd ).ToArray(), f.uv) ).ToList(); var mc = Flush( name + " " + st, k, true, 0, styles[st].tint ); mc.Static = false; faces = keep; }
	k.WorldRotation = Rotation.FromYaw( stand ); Hinge( k, target );
}

void Inside( string n, bool f, float z, float z2 )
{
	Counter( v3( 1.95f, 7.72f ), Xp, 2.08f, .58f, .9f, "counter", "wood_trim_03", z, .52f ); Pl( "old_cooker", 4.42f, 7.9f, z, -90 ); Pl( "toilet_a", .67f, 7.6f, z2, 0 ); Pl( "sink_01", 1f, 5.85f, z2, 90 );
	if ( !f ) return;
	Pl( "fridge", 4.42f, 6.35f, z, 180, .82f ); Kt( "table_cafe_cast", 3f, 6.15f, z ); Kt( "chair_bistro", 3f, 5.42f, z, 176, "white" ); Kt( "chair_bistro", 3.04f, 6.9f, z, 5, "white" ); Pl( "largesaucepan", 4.3f, 7.8f, z + .93f, 30, 1, false ); Pl( "toaster", 2.3f, 8.05f, z + .9f, -90, 1, false );
	Kt( "sofa_loose", 3.18f, 3.52f, z, -90, "denim" ); Kt( "tv_old", .52f, 3.4f, z, 90, "mint" ); Kt( "armchair_tub", .85f, 1.2f, z, 125, "white" ); Pl( "picture_frame_01", 3.68f, 3.4f, 1.95f, 180, 1, false ); Pl( "picture_frame_02", 2.95f, 4.58f, 1.95f, -90, 1, false ); Kt( "rug_kilim", 1.85f, 3.35f, z + .003f, 90, "blue" );
	Kt( "bed_iron_double", 1.28f, 3f, z2, 90, "white_blue" ); Kt( "nightstand_drawers", .46f, 1.9f, z2, 90, "white" ); Kt( "light_table_jug", .46f, 1.9f, z2 + .55f ); Pl( "wardrobe01", 1.3f, 5.24f, z2, -90, .9f ); Pl( "bentwood_chair", .65f, .75f, z2, 40 ); Kt( "rug_round", 3.0f, 1.3f, z2 + .003f ); Pl( "books_03", 3.95f, .5f, z2, 20, 1, false );
}
void ShopFit( float z )
{
	Counter( v3( 5.9f, 5.7f ), Ym, 3.2f, .65f, .95f, "navy", POLISH, z, .8f ); Pl( "cash_register", 6.22f, 3.2f, z + .95f, 180 ); Pl( "kickstool", 7.2f, 4.9f, z, 0 ); Kt( "shelf_shop_gondola", 2.1f, 3.5f, z, 0, "navy" ); Kt( "shelf_shop_gondola", 3.31f, 3.5f, z ); Kt( "shelf_shop_packets", 2.96f, 6.49f, z, 0, "navy" ); Kt( "shelf_shop_tins", 3.98f, 6.49f, z ); Kt( "shelf_shop_bulk", 5.0f, 6.49f, z, 0, "white" ); Pl( "chestfreezer", 6.6f, .68f, z, 90 );
	// rods in a wall rack, landing nets and floats above
	Kt( "rack_rods", .21f, 1.85f, z, 90 );
	Kt( "floats_string", 7.79f, 2.6f, z + 2.45f, -90 );
	Use( "dark" ); Bx( v3( 5.5f, 6.5f ), Xp, PAINTW, .15f, 1.95f, z + 1.35f, z + 2.15f, 0, .03f ); Sign( "LUGWORM  3.00\nMACKEREL STRIP  2.50\nLINE & HOOKS  4.00", v3( 6.55f, 6.455f, z + 1.75f ), -90, .06f, new Color( .9f, .87f, .74f ) );
	Pl( "kitchen_shelving_01", .65f, 7.9f, z, 0 ); Pl( "woodencrate_01", 6.9f, 8.1f, z, 4 ); Pl( "water_drum_01", 5.4f, 8.3f, z, 0 );
}
void PubFit( float z )
{
	Counter( v3( 1, 4.7f ), Xp, 4.6f, .6f, 1.08f, "navy", POLISH, z, .92f ); Pl( "cash_register", 4.9f, 5.05f, z + 1.08f, 90 ); Use( "chrome" ); Rod( GALV, v3( 1.05f, 4.58f, z + .2f ), v3( 5.55f, 4.58f, z + .2f ), .025f, 8 );
	for ( float x = 1.5f; x < 5.4f; x += .92f ) Kt( "stool_bar_dished", x + Rr( -.05f, .05f ), 4.12f + Rr( -.06f, .05f ), z, x * 60 );
	Use( "raw" ); B( DARK, 1, 6.32f, z, 5.1f, 6.7f, z + .95f ); foreach ( float h in new[] { 1.35f, 1.75f } ) B( DARK, 1.1f, 6.48f, z + h, 5f, 6.7f, z + h + .03f );
	foreach ( float h in new[] { .95f, 1.38f, 1.78f } ) foreach ( float x in new[] { 2.05f, 3.95f } ) Kt( (int)(x * 10 + h * 100) % 2 == 0 ? "bottles_row" : "bottles_bar_row", x, 6.58f, z + h );
	Kt( "taps_beer", 2.6f, 4.88f, z + 1.08f );
	Use( "dark" ); Bx( v3( 7, 6.7f ), Xp, PAINTW, 1.55f, 1.95f, z + 1f, z + 2.1f, 0, .03f ); foreach ( var (x, y) in new[] { (2f, 2.4f), (4.9f, 2.4f), (11f, 1.6f), (13.9f, 1.6f), (11.4f, 4.4f) } ) { Kt( "table_cafe_cast", x, y, z, 0, "teak" ); Kt( "chair_bistro", x - .78f, y + .04f, z, 90 + Rr( -9, 9 ), x > 9 ? "sky" : null ); Kt( "chair_bistro", x + .8f, y - .05f, z, -90 + Rr( -9, 9 ), x > 9 ? "sky" : null ); }
		Pl( "picture_frame_01", .22f, 3.2f, 1.95f, 0, 1.3f, false ); Pl( "picture_frame_02", 8.98f + .04f, 7.6f, 1.95f, 0, 1.2f, false );
	Pl( "old_cooker", .6f, 7.5f, z, 0 ); Pl( "old_cooker", .6f, 8.35f, z, 0 ); Counter( v3( 1.35f, 9.2f ), Xp, 2.4f, .6f, .9f, "chrome", GALV, z, .6f ); Pl( "fridge", 6.2f, 9.35f, z, 180, .9f ); Pl( "chestfreezer", 3.1f, 7.25f, z, 90 ); Pl( "toilet_a", 8.43f, 9.2f, z, 180 ); Pl( "sink_01", 6.75f, 8.5f, z, 0 );
}
void ShedFit( float z )
{
	Kt( "workbench_plank", 2.7f, 15.4f, z ); Pl( "toolchest", 9.2f, 15.4f, z, -90 ); Pl( "oil_drum_a", 11.3f, 15.2f, z, 0 );
		// shaping stand with a blank on it, finished boards along the back wall; the rest of the floor stays clear
		Kt( "stand_shaping", 2.25f, 12f, z ); string[] st = { "lemon", "coral", "turq", "whitewash", "skyb" }; for ( int i = 0; i < 5; i++ ) Surfboard( 4.9f + i * .62f, 15.38f, z, 2.1f + (i % 3) * .2f, st[i], .3f );
}
// The end room: its door is one more panel of the partition, and it stands shut.
void Hideaway( float z, float top )
{
	const float Y0 = 6.7f, Y1 = 8.2f, H = 2.3f; ops.Add( (v3( 1.88f, Y0, z ), v3( 2.02f, Y1, z + H )) ); Use( "cream" ); Skin( PAINTW, v3( 2, .2f, z ), Yp, 9.6f, top ); Use( "raw" ); Skin( WOOD, v3( 1.9f, 9.8f, z ), Ym, 9.6f, top ); foreach ( var (y0, y1) in new[] { (Y0 - .001f, Y0), (Y1, Y1 + .001f) } ) Box( WOOD, v3( 1.9f, y0, z ), v3( 2, y1, z + H ) ); Box( WOOD, v3( 1.9f, Y0, z + H ), v3( 2, Y1, z + H + .001f ) );
	Use( "trim" ); for ( int i = 0; i <= 19; i++ ) { float y = .2f + i * .5f; bool cut = y > Y0 - .02f && y < Y1 + .02f; if ( cut && y > Y0 + .1f && y < Y1 - .1f ) { B( PAINTW, 2, y - .03f, z + H + .08f, 2.025f, y + .03f, top ); continue; } float a = MathF.Abs( y - Y0 ) < .02f ? y - .06f : MathF.Abs( y - Y1 ) < .02f ? y : y - .03f; B( PAINTW, 2, a, z, 2.025f, a + .06f, top ); }
	B( PAINTW, 2, .2f, z + H, 2.03f, 9.8f, z + H + .08f ); foreach ( var (a, b) in new[] { (.2f, Y0 - .06f), (Y1 + .06f, 9.8f) } ) { B( PAINTW, 2, a, z, 2.02f, b, z + .14f ); B( PAINTW, 2, a, z + .95f, 2.025f, b, z + 1.03f ); }
	Leaf( "Panel", v3( 1.93f, Y1 - .01f, z ), 0, -94, ("cream", () => { B( PAINTW, 1.93f, Y0 + .008f, z + .012f, 1.999f, Y1 - .008f, z + H - .008f ); }), ("trim", () => { foreach ( float q in new[] { .5f, 1f } ) B( PAINTW, 1.999f, Y0 + q - .03f, z + .012f, 2.025f, Y0 + q + .03f, z + H - .008f ); B( PAINTW, 1.999f, Y0 + .008f, z + .012f, 2.02f, Y1 - .008f, z + .14f ); B( PAINTW, 1.999f, Y0 + .008f, z + .95f, 2.025f, Y1 - .008f, z + 1.03f ); }) );
	Pl( "wooden_table_03", .65f, 3.4f, z, 0 ); Pl( "lantern", .6f, 3.2f, z + .55f, 0, 1, false ); Pl( "books_03", .65f, 3.65f, z + .55f, 15, 1, false ); Pl( "bentwood_chair", 1.35f, 3.4f, z, 180 ); foreach ( var (x, y, h) in new[] { (.75f, 1f, 0f), (.75f, 1.9f, 0f) } ) Pl( "woodencrate_01", x, y, z + h, 0, .8f ); Pl( "wooden_crate_01", 1.1f, 9.2f, z, 90 );
	Use( "ochre" ); Box( PLAST, v3( .2f, 2.35f, z + 1.15f ), v3( .215f, 4.05f, z + 2.05f ) ); Sign( "SMUGGLERS TRACK\nWEST ALONG BREAKER ROAD\nTHEN DOWN TO THE COVE\nSHOW NO LIGHT", v3( .222f, 3.2f, z + 1.6f ), 0, .05f, new Color( .16f, .08f, .05f ) );
}

Houses(); Shop(); Pub(); Shed(); Studios();

// ---- Boats and yard pieces (z above YARD)
Style( "leafbin", .2f, .42f, .26f );
// ======== Ocean front, x -113 to 4 (wall to x 6): one run with harbour2.cs on both sides (world x, y; z above YARD)
void Lay( float x0, float y0, float x1, float y1, float z ) { int n = Math.Max( 1, (int)MathF.Round( (x1 - x0) / .3f ) ); for ( int i = 0; i < n; i++ ) { Use( rng.Next( 3 ) == 0 ? "board2" : "board1" ); float a = x0 + (x1 - x0) * i / n, b = x0 + (x1 - x0) * (i + 1) / n - .012f, u = R01() * 3, v = .13f + R01() * .2f; var c = new[] { v3( a, y0, z ), v3( b, y0, z ), v3( b, y1, z ), v3( a, y1, z ) }; Face( PAINTW, c, c.Select( p => new Vector2( p.y / 2.2f + u, v + (p.x - a) / 2.2f ) ).ToArray() ); } }
if ( Part( "Ocean Front", v3( 0, 0, YARD ), 0 ) )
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
	foreach ( var (a, b) in new[] { (-113f, -103.9f), (-96.1f, -65.9f), (-58.1f, -3.9f), (3.9f, 6f) } ) Run( a, b ); foreach ( float g in new[] { -100f, -62f, 0f } ) { Down( g ); Use( "board1" ); B( PAINTW, g - 3.5f, -941.045f, -.055f, g + 3.5f, -941.021f, .139f ); }
	const float X0 = -108, X1 = 4; Planks( X0, -940.6f, X1, -937.3f );
	{ int n = (int)MathF.Round( (X1 - X0) / 5 ); Use( "bike" ); for ( int i = 0; i < n; i++ ) { float a = X0 + (X1 - X0) * i / n, b = X0 + (X1 - X0) * (i + 1) / n; Box( PALE, v3( a, -937.3f, -.3f ), v3( b - .006f, -934.9f, .14f ) ); } }
	Use( "mark" ); foreach ( float y in new[] { -937.2f, -935.1f } ) for ( float x = X0 - .1f; x < X1; x += 11.22f ) Quad( PLAST, v3( x, y, .149f ), v3( x + 11.22f, y, .149f ), v3( x + 11.22f, y + .1f, .149f ), v3( x, y + .1f, .149f ) ); Use( "yel" ); for ( float x = X0; x < 3.5f; x += 3 ) Quad( PLAST, v3( x, -936.15f, .149f ), v3( x + 1, -936.15f, .149f ), v3( x + 1, -936.06f, .149f ), v3( x, -936.06f, .149f ) );
	foreach ( float x in new[] { -84f, -28f } ) foreach ( int k in new[] { -1, 1 } ) { Letters( "BIKES", v3( x + k * 1.6f, -936.1f, .15f ), k > 0 ? Yp : Ym, .46f, "inkw", PLAST, .055f, k > 0 ? Xm : Xp, .008f ); }
	foreach ( var (x, lit) in new[] { (-106f, false), (-84f, true), (-56f, false), (-29.5f, true), (-10f, false) } ) Globes( x, -937.85f, 0, 1, lit );
	foreach ( float x in new[] { -91.5f, -78f, -50.5f, -40f, -15f } ) Kl( SEATS, x, -938.05f, .14f, 0, 30 ); foreach ( float x in new[] { -70f, -7f } ) Kl( BINS, x, -937.8f, .14f, 0, 90 );
	Shower( -67.6f, -939.8f ); Shower( 5f - 10.4f, -939.8f );
	foreach ( var (x, y, a, b) in new[] { (-100f, -940f, 3.2f, .6f), (-62f, -940f, 3.1f, .7f), (0f, -940f, 3f, .6f), (-86f, -940.4f, 5f, .25f), (-44f, -940.4f, 6f, .25f), (-22f, -940.4f, 4f, .25f), (-109f, -940.4f, 3f, .25f) } ) Drift( x, y, a, b ); Done();
}
// ======== Paving, yards, lane, parking and park (world x, y; z above YARD)
void Well( float x, float y, float r = .75f ) { Use( "sandy" ); Deck( SAND, x - r, y - r, x + r, y + r, .165f, true ); Use( "slab" ); foreach ( var (a, b, c, d) in new[] { (x - r - .1f, y - r - .1f, x + r + .1f, y - r), (x - r - .1f, y + r, x + r + .1f, y + r + .1f), (x - r - .1f, y - r, x - r, y + r), (x + r, y - r, x + r + .1f, y + r) } ) Box( PALE, v3( a, b, .05f ), v3( c, d, .2f ) ); }
void Bin( float x, float y, string style, float turn = 0 ) => Kt( "bin_wheelie", x, y, .13f, turn + rng.Next( -7, 8 ), style == "leafbin" ? "green" : style == "turq" ? "grey" : null );
// Surfboard leaning towards the direction into, z above YARD
void BoardAt( float x, float y, float z, float len, string style, Vector3 into, float lean = .3f ) => Board( x, y, z, len, style, MathF.Atan2( into.y, into.x ) * 180 / MathF.PI, lean + .04f );
if ( Part( "Street", v3( 0, 0, YARD ), 0 ) )
{
	// the end of Harbour Row: asphalt with kerbs to y -912, a ramp up to the plaza, sidewalks on both sides
	float Cx( float y ) => y > -904 ? RowX( y ) : -64.85f + (y + 904) * .07f; float Rz( float d ) => .114f - MathF.Abs( d ) * .017f; Use( "street" );
	foreach ( var (ya, yb, flat) in new[] { (-904.4f, -907.6f, false), (-907.6f, -910.8f, false), (-910.8f, -912.2f, true) } ) foreach ( var (a, b) in new[] { (-3.7f, -1.8f), (-1.8f, 0f), (0f, 1.8f), (1.8f, 3.7f) } ) Quad( ASPH, v3( Cx( yb ) + a, yb, flat ? .139f : Rz( a ) ), v3( Cx( yb ) + b, yb, flat ? .139f : Rz( b ) ), v3( Cx( ya ) + b, ya, Rz( b ) ), v3( Cx( ya ) + a, ya, Rz( a ) ) );
	var ys = new List<float> { -887, -889.5f, -892, -894.5f, -897, -899.5f, -902, -904.6f, -905.6f, -907.6f, -909.6f, -912.2f }; for ( int i = 0; i + 1 < ys.Count; i++ ) foreach ( int k in new[] { -1, 1 } )
	{
		float ya = ys[i], yb = ys[i + 1]; bool mine = yb < -904.7f, lane = k > 0 && mine && yb > -909.7f && ya < -905.5f; float o = k > 0 ? (mine ? -58f : -60.19f) : (mine ? -70.4f : -68.21f), ea = Cx( ya ) + k * 3.6f, eb = Cx( yb ) + k * 3.6f; if ( !mine ) { ea = k > 0 ? MathF.Min( ea, o - .2f ) : MathF.Max( ea, o + .2f ); eb = k > 0 ? MathF.Min( eb, o - .2f ) : MathF.Max( eb, o + .2f ); }
		void Up( string st, string m, params Vector3[] f ) { Use( st ); Face( m, k > 0 ? f : f.Reverse().ToArray() ); } float zk = lane ? .075f : .141f, w = k * (lane ? .9f : .16f);
		Up( lane ? "slab" : "kerbp", PALE, v3( eb, yb, zk ), v3( eb + w, yb, .141f ), v3( ea + w, ya, .141f ), v3( ea, ya, zk ) ); Up( "kerbp", PALE, v3( ea, ya, zk ), v3( ea, ya, -.3f ), v3( eb, yb, -.3f ), v3( eb, yb, zk ) ); Up( "slab", PALE, v3( eb + w, yb, .14f ), v3( o, yb, .14f ), v3( o, ya, .14f ), v3( ea + w, ya, .14f ) ); if ( mine ) Up( "slab", PALE, v3( o, yb, .14f ), v3( o, yb, -.3f ), v3( o, ya, -.3f ), v3( o, ya, .14f ) );
	}
	// pale front walk, plaza at the road end, workshop yard, passages, lane
	Slabs( -108, -934.9f, -70.4f, -931.5f, .14f, 2.9f ); Slabs( -70.4f, -934.9f, -57, -912.2f, .14f, 2.9f ); Slabs( -57, -934.9f, 4, -931.5f, .14f, 2.9f ); Slabs( -92, -931.5f, -70.4f, -922, .14f, 3 ); Slabs( -92, -922, -90.03f, -914.7f, .14f, 2.4f ); Slabs( -90.8f, -905.96f, -70.4f, -904.45f, .14f, 2.4f ); Slabs( -77.97f, -910, -70.4f, -907.4f, .14f, 2.5f );
	Slabs( -30.85f, -931.5f, -27.7f, -909.6f, .14f, 2.8f ); Slabs( -30.85f, -905.6f, -27.7f, -887, .14f, 2.8f ); Slabs( -27.7f, -931.5f, -16.5f, -924.5f, .14f, 2.8f ); Slabs( -19.57f, -924.5f, -16.53f, -909.6f, .14f, 2.8f ); Slabs( -27.7f, -915.47f, -19.57f, -909.6f, .14f, 2.8f ); Slabs( -16.53f, -912.97f, 5, -909.6f, .14f, 2.8f ); Slabs( -.47f, -923, 5, -912.97f, .14f, 2.8f ); Planks( -16.5f, -931.5f, 4, -923 ); Slabs( -58, -909.6f, 5, -905.6f, .13f, 4 );
	Yard( -108, -931.5f, -92, -914.7f ); Yard( -77.97f, -922, -70.4f, -910 ); Yard( -57, -931.5f, -30.85f, -924.4f ); Yard( -57, -916.05f, -30.85f, -909.6f ); Use( "sandy" ); Deck( SAND, -77.97f, -907.4f, -70.4f, -905.9f, .1f, true ); Deck( SAND, -57, -924.4f, -55.9f, -916.05f, .1f, true );
	// white bollards keep cars off the walk; street name; lamps
	for ( float x = -69.65f; x < -57.4f; x += 1.7f ) Kt( "bollard_cast", x, -933.6f, .13f, 0, "white" ); for ( int i = 0; i < 4; i++ ) Kt( "bollard_cast", -71.2f - i * 6.2f, -933.6f, .13f, 0, "white" );
	Globes( -70f, -913.4f, 1, 0, false ); Globes( -57.8f, -913.4f, 1, 0, false ); Globes( -27.3f, -904.7f, 0, 1, false ); Use( "steel" ); Rod( GALV, v3( -58.6f, -911.2f, .1f ), v3( -58.6f, -911.2f, 3.2f ), .035f, 8 ); Use( "signg" ); B( PAINTW, -59.6f, -911.215f, 2.75f, -57.6f, -911.185f, 3.05f ); Letters( "HARBOR ROW", v3( -58.6f, -911.22f, 2.9f ), Xp, .17f, "inkw", PAINTW, .026f, null, .006f ); Letters( "HARBOR ROW", v3( -58.6f, -911.18f, 2.9f ), Xm, .17f, "inkw", PAINTW, .026f, null, .006f );
	foreach ( var (x, y) in new[] { (-105.5f, -933f), (-93.5f, -933f), (-68.8f, -920f), (-58.4f, -920f), (-68.8f, -928f), (-58.4f, -928f), (-52f, -933f), (-42f, -933f), (-32f, -933f), (-18.2f, -929.6f) } ) Well( x, y, .58f );
	foreach ( var (x, y) in new[] { (-67.6f, -924f), (-59.6f, -924f) } ) { Use( "stucco" ); Box( STUC, v3( x - .3f, y - 1.9f, .1f ), v3( x + .3f, y + 1.9f, .52f ) ); Use( "palet" ); foreach ( float q in new[] { -.2f, 0, .2f } ) B( WOOD, x + q - .085f, y - 1.95f, .52f, x + q + .085f, y + 1.95f, .57f ); }
	GroundFit(); Done();
}
void Car( string id, float x, float y, float yaw, Color c, Vector3 size, float z = .12f ) { Pl( id, x, y, z - (id == "vista_pickup" ? .039f : 0), yaw, 1, false, c ); var g = new GameObject( true, "Vehicle collision" ) { Parent = part }; g.Tags.Add( "world" ); g.WorldPosition = Wd( v3( x, y, size.z / 2 + .2f ) ) * U; g.WorldRotation = Rotation.FromYaw( yaw ); var k = g.Components.Create<BoxCollider>(); k.Static = true; k.Scale = size * U; }
void GroundFit()
{
	Style( "antifoul", .34f, .1f, .08f );
	// studio yard: slab paths to the doors and through to the ball court behind, rope fence
	Slabs( -101.6f, -931.5f, -100, -924.5f, .14f, 2.4f ); Slabs( -95.6f, -931.5f, -94, -924.5f, .14f, 2.4f ); Slabs( -98.9f, -924.5f, -97.8f, -916.2f, .14f, 2.4f ); Slabs( -101.4f, -916.2f, -95.3f, -914.7f, .14f, 2.4f ); Slabs( -104.8f, -925.9f, -92, -924.55f, .138f, 2.5f ); Ropes( v3( -107.7f, -931.3f ), v3( -101.9f, -931.3f ) ); Ropes( v3( -99.7f, -931.3f ), v3( -95.9f, -931.3f ) );
	foreach ( var (x, y, r) in new[] { (-104.6f, -930.2f, .55f), (-97.3f, -929.4f, .55f), (-93.2f, -929.9f, .5f), (-94, -917.2f, .5f), (-102.8f, -916.6f, .5f) } ) Agave( x, y, .1f, r );
	// workshop side yard: finished boards drying in a rack by the side door, a hull on stands in the work yard
	Kt( "rack_boards_drying", -74.9f, -919.65f, .1f );
	Kt( "boat_dory_cradle", -74.4f, -927.6f, .14f, -90 ); Ropes( v3( -77.6f, -921.7f ), v3( -70.6f, -921.7f ) ); Ropes( v3( -70.6f, -921.7f ), v3( -70.6f, -910.3f ) ); foreach ( var (x, y, r) in new[] { (-71.8f, -912f, .65f), (-76.6f, -911.4f, .55f), (-74f, -906.6f, .4f) } ) Agave( x, y, .1f, r );
	// beach parking: pale gravel, sleepers between the bays, reached from the lane
	Use( "stade" ); for ( int i = 0; i < 4; i++ ) Deck( GRAVEL, -57.9f + i * 6.75f, -905.6f, -57.9f + (i + 1) * 6.75f, -887, .115f, true ); Use( "palet" ); for ( int i = 0; i <= 9; i++ ) B( WOOD, -55.4f + i * 2.65f - .07f, -892.9f, .06f, -55.4f + i * 2.65f + .07f, -888.5f, .15f ); for ( int i = 0; i < 9; i++ ) B( WOOD, -54.9f + i * 2.65f, -888.75f, .1f, -53.25f + i * 2.65f, -888.55f, .27f ); for ( int i = 0; i <= 7; i++ ) B( WOOD, -50.1f + i * 2.65f - .07f, -904.4f, .06f, -50.1f + i * 2.65f + .07f, -900, .15f ); for ( int i = 0; i < 7; i++ ) B( WOOD, -49.6f + i * 2.65f, -904.45f, .1f, -47.95f + i * 2.65f, -904.25f, .27f );
	Ropes( v3( -57.7f, -887.4f ), v3( -31.1f, -887.4f ), 2.66f ); Ropes( v3( -57.7f, -887.4f ), v3( -57.7f, -905.3f ), 2.6f ); Ropes( v3( -51, -905.3f ), v3( -31.1f, -905.3f ), 2.5f ); Ropes( v3( -31.1f, -903.4f ), v3( -31.1f, -898.4f ), 2.5f ); Ropes( v3( -31.1f, -894.6f ), v3( -31.1f, -887.4f ), 2.4f );
	var size = v3( 1.8f, 4.8f, 1.1f ); size = v3( 4.8f, 1.8f, 1.1f ); Car( "vista_car", -51.4f, -890.9f, 90, new Color( .75f, .5f, .35f ), size ); Car( "vista_pickup", -40.8f, -891, 90, new Color( .3f, .58f, .6f ), v3( 5.4f, 2, 1.3f ) ); Car( "vista_car", -35.5f, -890.9f, 90, new Color( .8f, .78f, .7f ), size ); Car( "vista_car", -40.8f, -902.1f, -90, new Color( .4f, .55f, .66f ), size );
	Use( "steel" ); Rod( GALV, v3( -51.4f, -905.1f, 0 ), v3( -51.4f, -905.1f, 2.5f ), .03f ); Use( "signg" ); B( PAINTW, -52.15f, -905.16f, 1.95f, -50.65f, -905.13f, 2.5f ); Letters( "BEACH", v3( -51.4f, -905.17f, 2.34f ), Xp, .17f, "inkw", PAINTW, .026f, null, .006f ); Letters( "PARKING", v3( -51.4f, -905.17f, 2.1f ), Xp, .17f, "inkw", PAINTW, .026f, null, .006f );
	// pocket park: picnic tables under a sail, an old dory in the sand to play in
	Yard( -27.7f, -905.6f, -13, -887 ); Slabs( -27.7f, -899.2f, -19.2f, -893.4f, .14f, 2.9f ); foreach ( var (x, y) in new[] { (-25f, -896.3f), (-21.4f, -896.3f) } ) Kl( "picnic_long picnic_round picnic_long:green", x, y, .14f, 0, 12 ); Sail( "sail2", v3( -27.4f, -899, 3.4f ), v3( -19.4f, -899, 2.9f ), v3( -19.4f, -893.6f, 3.5f ), v3( -27.4f, -893.6f, 3 ) ); Kt( "boat_dory", -16.3f, -901.5f, .03f, -66, "coral" ); Kl( SEATS, -24.2f, -902.2f, .1f, 90 ); Kl( BINS, -27.2f, -892.8f, .1f );
	Ropes( v3( -27.4f, -887.4f ), v3( -13.2f, -887.4f ) ); Ropes( v3( -27.4f, -905.3f ), v3( -13.2f, -905.3f ) ); foreach ( var (x, y, r) in new[] { (-26.4f, -890f, .7f), (-24.6f, -888.8f, .5f), (-15f, -889.4f, .75f), (-26.2f, -903.8f, .6f), (-14.4f, -897.4f, .5f) } ) Agave( x, y, .1f, r );
	// lot 4: clear build ground, open to the sidewalk
	Use( "sandy" ); Deck( SAND, -13, -905.6f, 5, -887, .1f, true ); Picket( v3( -12.8f, -888 ), v3( -12.8f, -905.3f ) ); Picket( v3( -12.8f, -905.3f ), v3( 4.7f, -905.3f ) ); Picket( v3( 4.7f, -905.3f ), v3( 4.7f, -888 ) ); Use( "picket" ); foreach ( float x in new[] { -12.1f, -9.7f } ) B( PAINTW, x - .05f, -888.4f, 0, x + .05f, -888.3f, 2.2f ); B( PAINTW, -12.2f, -888.3f, 1.05f, -9.6f, -888.25f, 2.15f ); Letters( "LOT 4", v3( -10.9f, -888.24f, 1.82f ), Xm, .4f, "inkn", PAINTW, .06f, null, .01f ); Letters( "FOR LEASE", v3( -10.9f, -888.24f, 1.32f ), Xm, .3f, "inkn", PAINTW, .045f, null, .01f );
	// front yards of the five houses, each with its own fence; path from every door to the walk
	for ( int i = 0; i < 5; i++ )
	{
		float x = -56 + i * 5.02f; Slabs( x + 3.45f, -931.5f, x + 4.85f, -924.5f, .14f, 1.8f ); var a = v3( x + .05f, -931.3f ); var b = v3( x + 3.3f, -931.3f ); if ( i is 1 or 3 ) { Picket( a, b ); Picket( v3( x - .02f, -931.3f ), v3( x - .02f, -926.8f ) ); Picket( v3( x + 5.0f, -931.3f ), v3( x + 5.0f, -926.8f ) ); } else if ( i == 4 ) { Use( "stucco" ); Box( STUC, v3( x + .12f, -931.42f, -.2f ), v3( x + 3.3f, -931.2f, .75f ) ); Use( "slab" ); Box( PALE, v3( x + .08f, -931.46f, .75f ), v3( x + 3.34f, -931.16f, .81f ) ); } else Ropes( a, b, 1.6f );
		// back yard: patio slab, side fences, gate gap to the lane, bins
		Slabs( x + .2f, -916, x + 4.8f, -913.6f, .14f, 2.3f ); Slabs( x + .6f, -913.6f, x + 1.7f, -909.6f, .14f, 2 ); Picket( v3( x - .02f, -915.9f ), v3( x - .02f, -909.8f ) ); Picket( v3( x + 1.9f, -909.8f ), v3( x + 5, -909.8f ) ); Bin( x + .3f, -910.2f, i % 2 == 0 ? "seablue" : "turq" );
	}
	Picket( v3( -30.92f, -915.9f ), v3( -30.92f, -909.8f ) ); Ropes( v3( -56.8f, -931.3f ), v3( -56.8f, -912.4f ), 2.7f );
	Drift( -30.6f, -926, .7f, 2.4f ); Drift( -69.9f, -930, .8f, 2f ); Drift( -57.4f, -916, .8f, 2.6f ); Drift( -108 + 3, -932, 2.4f, .5f ); Drift( -45, -932, 5, .5f ); Drift( -28.2f, -890, .7f, 2 );
	// grill deck and shop front
	foreach ( var (x, id, st) in new[] { (-14.6f, "picnic_long", null), (-11.1f, "picnic_round", "turq"), (-2.4f, "picnic_long", "butter") } ) { Kt( id, x, -929.3f, .14f ); Parasol( x, -929.3f, .14f, st ); }
	Ropes( v3( -16.3f, -931.3f ), v3( -7.4f, -931.3f ) ); Ropes( v3( -4.4f, -931.3f ), v3( 3.8f, -931.3f ) ); Kt( "rack_hoops", -25.6f, -930, .14f, 0 ); Cruiser( -26.38f, -929.95f ); Cruiser( -25.32f, -930.05f, 0 );
	// back of the grill and the shop: bins behind a screen
	Use( "palet" ); for ( float x = -9.6f; x < -5.4f; x += .16f ) B( WOOD, x, -910f, .1f, x + .13f, -909.95f, 1.6f ); foreach ( float z in new[] { .4f, 1.3f } ) B( WOOD, -9.6f, -909.95f, z, -5.4f, -909.9f, z + .1f ); for ( int i = 0; i < 4; i++ ) Bin( -9.1f + i * .95f, -910.6f, i < 2 ? "seablue" : "leafbin" ); Bin( -20.4f, -915, "seablue", 180 );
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
string fitted = FitAll( "Harbour Row" );
return new { fitted, faceTotal, lampCount, doorCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
