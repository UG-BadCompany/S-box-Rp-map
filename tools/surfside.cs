// Surfside, the younger half of Sable Beach: Ocean Front Walk, motel, taco stand, surf school, cafe, market hall, Palm Avenue shops and gas station,
// Surfside Drive with bungalows and lots, beach parking, skate plaza, dune garden. Run: python sb.py cs lib.cs surfside.cs
// The helpers down to "own helpers" are copied from harbour2.cs. Two local zeros: BZ (walk, floors at 12.30) and SZ (streets, floors at 12.52); paving and floors lie at +.14 in both.
const string PAINTW = "wood_trim_painted", WOOD = "wood_trim_weathered_blend_01", DARK = "wood_trim_weathered_blend_02", POLISH = "materials/sbox/trimsheets/wood/wood_trim_polished.vmat", GLASS = "materials/sbox/glass/glass_a.vmat",
	SHINGLE = "roof_tile_a", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", GALV = "metal_trim_galvanized", STEELP = "metal_trim_painted_01", CONC = "materials/sbox/wall/concrete_rough_a.vmat",
	PLAST = "plasterbark", CEILM = "materials/sbox/ceiling/ceiling_plaster_01.vmat", FLOORW = "woodenflooringa", FLOORK = "materials/sbox/floor/wooden_flooring_b.vmat", TILEB = "materials/sbox/floor/tile_a.vmat", TILEW = "materials/sbox/wall/tile_a.vmat", TILEC = "floor_pavement_tile_a",
	RUGM = "wallpaperpatternc", RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", ASPH = "floor_asphalt_b", BITU = "roof_bitumen_panels";
const string STUC = "plasterbark", CLAY = "clay", PAVER = "floor_pavement_tile_a", LAVA = "cliff_rock_a", NEON = "materials/sbox/fx/light_100.vmat", PALE = "materials/sbox/wall/concrete_painted_a.vmat", SAND = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( PAINTW, WOOD, DARK, POLISH, GLASS, SHINGLE, RIB, GALV, STEELP, CONC, PLAST, CEILM, FLOORW, FLOORK, TILEB, TILEW, RUGM, RUBBER, ASPH, BITU, PAVER, LAVA, NEON, PALE, "wood_trim_03" );
repeat[CONC] = 3.2f; repeat[FLOORW] = 2.6f; repeat[FLOORK] = 2.6f; repeat[PLAST] = 1.5f; repeat[TILEW] = 2.4f; repeat[ASPH] = 4; repeat[LAVA] = 2.4f; repeat[PAVER] = 3.25f; repeat[PALE] = 3.25f;
string Sb( string p ) => string.Join( ' ', p.Split( ' ' ).Select( q => "models/sbox/" + q + "/" + q[(q.LastIndexOf( '/' ) + 1)..] + ".vmdl" ) );
await Models( "old_cooker fridge wardrobe01 bed_frame_01 chestfreezer wooden_door_01a wooden_door_01b pendant_light toolchest blackbin lantern wooden_desk_01 vista_car vista_pickup "
	+ Sb( "home/sofa home/wooden_chair home/wooden_table_02 home/wooden_table_03 shop/cash_register bathroom/toilet_a park/timber_park_bench" )
	+ " bench_table_01 models/sbox/bathroom/sink/sink_01.vmdl models/sbox/street/street_signs/sign_stop.vmdl models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl" );
string M( string tail ) => modelCache.Keys.First( k => k == tail || k.EndsWith( "/" + tail + ".vmdl" ) );

// A one-line .build/surfside_only.txt rebuilds just the named parts (names separated by |) while iterating.
var onlyFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/surfside_only.txt" );
var only = System.IO.File.Exists( onlyFile ) ? System.IO.File.ReadAllText( onlyFile ).Trim().Split( '|', StringSplitOptions.RemoveEmptyEntries ) : Array.Empty<string>();
var root = only.Length > 0 ? scene.GetAllObjects( true ).First( g => g.Name == "Surfside" && g.Parent == scene ) : Root( "Surfside" );
var ops = new List<(Vector3 lo, Vector3 hi)>();
var rng = new Random( 288 ); float R01() => (float)rng.NextDouble(); float Rr( float a, float b ) => a + (b - a) * R01();
Vector3 org = default; float turn = 0; GameObject part = null; int lampCount = 0;
var bufs = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>(); var world = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadow)>();
void Style( string key, float r, float g, float b, bool solid = true, float smooth = 0, bool shadow = true ) => styles[key] = (new Color( r, g, b ), solid, smooth, shadow);
// Near-equal paints share one mesh: fewer objects to draw.
var alias = new Dictionary<string, string> { ["trim"] = "white", ["whitef"] = "white", ["whitewash"] = "white", ["pump"] = "white", ["picket"] = "white", ["clockface"] = "white", ["cream"] = "paper", ["flagr"] = "coral", ["flagy"] = "lemonw", ["flagb"] = "navy", ["lemon"] = "lemonw", ["ochre"] = "lemonw", ["pink"] = "coral", ["rug"] = "coral", ["quilt2"] = "coral", ["mint"] = "seaf", ["quilt"] = "skyb", ["blue"] = "skyb", ["tileblue"] = "navy", ["seablue"] = "navy", ["steel"] = "lampw", ["chrome"] = "lampw", ["rope"] = "raw", ["cable"] = "dark", ["black"] = "dark", ["tyre"] = "dark", ["glowp"] = "neonw", ["bulb"] = "neonw", ["mark"] = "inkw", ["timberd"] = "raw", ["palet"] = "raw", ["terra"] = "clay", ["redkerb"] = "inkr2", ["ramp"] = "paper" };
void Use( string key ) { if ( alias.TryGetValue( key, out var same ) ) key = same; if ( !styles.ContainsKey( key ) ) throw new Exception( "style " + key ); if ( !bufs.TryGetValue( key, out var l ) ) bufs[key] = l = new(); faces = l; }
Vector3 Wd( Vector3 l ) { float a = turn * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return new Vector3( org.x + l.x * c - l.y * s, org.y + l.x * s + l.y * c, org.z + l.z ); }
bool Part( string name, Vector3 origin, float yaw = 0 )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( only.Length > 0 && !only.Contains( name ) ) return false;
	foreach ( var g in root.Children.Where( g => g.Name == name ).ToArray() ) g.DestroyImmediate();
	part = new GameObject( true, name ) { Parent = root }; part.Tags.Add( "world" ); org = origin; turn = yaw; bufs.Clear(); world.Clear(); ops.Clear(); return true;
}
// Move the local frame inside a part, so that several houses share their meshes (one object per paint, not per house).
void Sub( Vector3 origin, float yaw = 0 )
{
	foreach ( var (key, list) in bufs ) { if ( !world.TryGetValue( key, out var w ) ) world[key] = w = new(); w.AddRange( list.Select( f => (f.m, f.p.Select( Wd ).ToArray(), f.uv) ) ); }
	bufs.Clear(); ops.Clear(); org = origin; turn = yaw;
}
void Done()
{
	Sub( default ); foreach ( var (key, list) in world.ToArray() ) { var s = styles[key]; for ( int i = 0; i < list.Count; i += 4500 ) { faces = list.Skip( i ).Take( 4500 ).ToList(); Flush( part.Name + " " + key, part, s.solid, s.smooth, s.tint, s.shadow ); } }
	world.Clear();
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
	Use( trim ); Bn( a, t, m, s0, s0 + .025f, z0, z1, -wall, .02f ); Bn( a, t, m, s1 - .025f, s1, z0, z1, -wall, .02f ); Bn( a, t, m, s0, s1, z1 - .025f, z1, -wall, .02f ); if ( sill ) Bn( a, t, m, s0, s1, z0, z0 + .025f, -wall, .02f );
}
void Casing( Vector3 a, Vector3 t, string trim, string m, float s0, float s1, float z0, float z1, float d0, float d1, float w, bool head )
{
	Use( trim ); Bn( a, t, m, s0 - w, s0, z0, z1 + w, d0, d1 ); Bn( a, t, m, s1, s1 + w, z0, z1 + w, d0, d1 ); Bn( a, t, m, s0, s1, z1, z1 + w, d0, d1 ); if ( head ) Bn( a, t, m, s0 - w - .04f, s1 + w + .04f, z1 + w, z1 + w + .035f, d0, d1 + .035f );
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
	float wi = wall + .004f; // the reveal passes the room lining by 4 mm: two edges that only meet leave a hairline of daylight
	Quad( PLAST, P( s0, z0, .001f ), P( s0, z0, -wi ), P( s0, z1, -wi ), P( s0, z1, .001f ) ); Quad( PLAST, P( s1, z0, -wi ), P( s1, z0, .001f ), P( s1, z1, .001f ), P( s1, z1, -wi ) ); Quad( PLAST, P( s0, z0, .001f ), P( s1, z0, .001f ), P( s1, z0, -wi ), P( s0, z0, -wi ) ); Quad( PLAST, P( s1, z1, .001f ), P( s0, z1, .001f ), P( s0, z1, -wi ), P( s1, z1, -wi ) );
	Use( wf ); Bn( a, t, m, s0, s0 + e, z0, z1, d0, d1 ); Bn( a, t, m, s1 - e, s1, z0, z1, d0, d1 ); Bn( a, t, m, s0 + e, s1 - e, z0, z0 + e, d0, d1 ); Bn( a, t, m, s0 + e, s1 - e, z1 - e, z1, d0, d1 ); int c = w < 1 ? 1 : Math.Min( cols, 3 ); for ( int i = 1; i < c; i++ ) { float x = s0 + w * i / c; Bn( a, t, m, x - .03f, x + .03f, z0 + e, z1 - e, d0, d1 ); } if ( h > 1.6f ) { float z = z0 + h * .7f; Bn( a, t, m, s0 + e, s1 - e, z - .02f, z + .02f, d0 + .01f, d1 - .01f ); }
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
		if ( !skirt ) continue; var hs = Holes( a, t ); Use( "trim" ); foreach ( var (p, q) in Cut( 0, len, hs.Where( h => h.z0 < z0 + .1f && h.z1 > z0 + .1f ).Select( h => (h.s0 - .1f, h.s1 + .1f) ) ) ) Skt( a, t, p, q, z0 );
		if ( wainscot > 0 ) foreach ( var (p, q) in Cut( 0, len, hs.Where( h => h.z0 < z0 + wainscot && h.z1 > z0 + wainscot ).Select( h => (h.s0 - .08f, h.s1 + .08f) ) ) ) Bx( a, t, PAINTW, p, q, z0 + wainscot - .02f, z0 + wainscot + .03f, 0, .03f );
	}
	if ( floor != null ) { Use( "floor" ); Deck( floor, x0 - .13f, y0 - .13f, x1 + .13f, y1 + .13f, z0, true ); }
	if ( lid ) { Use( "white" ); Deck( CEILM, x0, y0, x1, y1, z1, false ); }
}
Style( "trim", .64f, .64f, .61f ); Style( "white", .86f, .86f, .82f ); Style( "siding", .56f, .56f, .52f, true, 0, false ); Style( "glass", 1, 1, 1, true, 0, false ); Style( "raw", 1, 1, 1 ); Style( "floor", 1, 1, 1 ); Style( "roof", .8f, .8f, .8f ); Style( "tin", .72f, .73f, .74f ); Style( "brick", .9f, .85f, .82f );
Style( "cream", .82f, .77f, .64f ); Style( "sage", .6f, .66f, .56f ); Style( "blue", .6f, .68f, .74f ); Style( "paper", .95f, .92f, .86f ); Style( "deck", .62f, .62f, .6f ); Style( "red", .46f, .115f, .085f ); Style( "conc", .85f, .84f, .8f ); Style( "steel", .8f, .8f, .8f ); Style( "round", .85f, .86f, .87f, true, 40 ); Style( "ground", 1, 1, 1, true, 30, false );
Style( "dark", .06f, .06f, .06f ); Style( "lit", 1, .93f, .8f, false, 0, false ); Style( "green", .16f, .3f, .2f ); Style( "tank", .82f, .8f, .74f, true, 40 ); Style( "rust", .6f, .5f, .45f, true, 40 ); Style( "wire", .5f, .5f, .5f, false, 0, false ); Style( "straw", .95f, .8f, .42f, false, 0, false ); Style( "crop", .75f, .95f, .5f, false, 0, false ); Style( "counter", .5f, .58f, .55f ); Style( "storewall", .62f, .55f, .36f, true, 0, false ); Style( "kerb", .95f, .8f, .3f ); Style( "cable", .08f, .08f, .08f, false, 0, false ); Style( "rug", .62f, .3f, .24f ); Style( "tyre", .16f, .16f, .16f, true, 40 );
var Xp = new Vector3( 1, 0, 0 ); var Xm = new Vector3( -1, 0, 0 ); var Yp = new Vector3( 0, 1, 0 ); var Ym = new Vector3( 0, -1, 0 );


Style( "quilt", .42f, .5f, .62f ); Style( "quilt2", .6f, .34f, .28f );
float N1( float v ) { float f = MathF.Floor( v ); float H( float q ) { float s = MathF.Sin( q * 127.1f ) * 43758.55f; return s - MathF.Floor( s ); } float u = v - f; u = u * u * (3 - 2 * u); return H( f ) * (1 - u) + H( f + 1 ) * u; }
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
const float WT = .2f;
Style( "rope", .5f, .42f, .3f, false, 0, false ); Style( "black", .07f, .07f, .075f, true, 40 ); Style( "street", .8f, .8f, .82f, true, 0, false ); Style( "stade", .9f, .86f, .78f, true, 0, false ); Style( "tar", .12f, .115f, .11f ); Style( "tin2", .5f, .56f, .6f ); Style( "wallstone", .72f, .7f, .66f );
Style( "h1", .62f, .3f, .24f ); Style( "h2", .3f, .5f, .62f ); Style( "h3", .8f, .68f, .32f ); Style( "h4", .36f, .54f, .42f ); Style( "h5", .8f, .55f, .52f ); Style( "pub", .86f, .84f, .77f ); Style( "shopw", .22f, .42f, .5f );
Color navy = new( .12f, .18f, .3f ), oxide = new( .45f, .14f, .1f ), teal = new( .1f, .34f, .36f ), sun = new( .75f, .52f, .14f ), leafg = new( .14f, .3f, .2f );
Vector3 v3( float x, float y, float z = 0 ) => new( x, y, z );

// One wall face: starts at a, runs along t (left to right as seen from the side it faces), z0..z1; openings already cut are left out. Optional skirting and cornice.
void Sk( string style, string m, Vector3 a, Vector3 t, float len, float z0, float z1, bool skirt = true )
{
	a = a.WithZ( z0 ); Use( style ); Skin( m, a, t, len, z1 ); if ( !skirt ) return; Use( "trim" );
	foreach ( var (p, q) in Cut( 0, len, Holes( a, t ).Where( h => h.z0 < z0 + .1f && h.z1 > z0 + .1f ).Select( h => (h.s0 - .1f, h.s1 + .1f) ) ) ) Skt( a, t, p, q, z0 );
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
void Rack( float x0, float x1, float y, bool twin, float h, float z0 )
{	// shop shelving: double-sided units in the room, single ones with their back to a wall
	float w = twin ? 1.2f : 1f; int n = Math.Max( 1, (int)((x1 - x0 + .1f) / w) ); string c = twin ? "shelf_shop_gondola shelf_shop_gondola:green shelf_shop_gondola:navy" : "shelf_shop_packets:navy shelf_shop_bulk:white shelf_shop_bottles:foam shelf_shop_tins"; for ( int i = 0; i < n; i++ ) Kt( c, x0 + (x1 - x0) * (i + .5f) / n, y, z0, 0, 5 );
}
Style( "hotelw", .84f, .83f, .78f ); Style( "seablue", .2f, .4f, .52f ); Style( "pink", .82f, .55f, .55f, true, 0, false ); Style( "mint", .52f, .74f, .64f, true, 0, false ); Style( "surf", .16f, .46f, .48f ); Style( "lemon", .82f, .74f, .45f, true, 0, false ); Style( "whitewash", .88f, .88f, .85f ); Style( "tileblue", .2f, .36f, .55f ); Style( "setts", .82f, .78f, .72f, true, 0, false ); Style( "mark", .92f, .92f, .88f, false, 0, false ); Style( "rock", .5f, .47f, .42f, true, 35 ); Style( "stonew", .84f, .8f, .72f ); Style( "bitumen", .7f, .7f, .7f ); Style( "flagr", .75f, .12f, .1f, false, 0, false ); Style( "flagy", .9f, .7f, .15f, false, 0, false ); Style( "flagb", .12f, .32f, .6f, false, 0, false ); Style( "clockface", .92f, .9f, .82f, true, 0, false ); Style( "redpaint", .55f, .07f, .05f ); Style( "books1", .4f, .1f, .08f ); Style( "books2", .1f, .22f, .32f ); Style( "books3", .5f, .42f, .25f ); Style( "biscuit", .72f, .48f, .24f, true, 40 ); Style( "scoop", .9f, .78f, .72f, true, 50 ); Style( "bluelamp", .2f, .4f, .95f, false, 40, false );
Color white = new( .85f, .85f, .82f ), plum = new( .3f, .14f, .24f );
float Lh( float w ) => 2.272f * (w - .06f) + .065f;   // opening height that clears a leaf of this width when shut
void Dr( Vector3 a, Vector3 t, float s, float w, float z, float wall, string leaf = "wooden_door_01b", bool end = false, float swing = 93, Color? tint = null, bool head = false ) { Door( a, t, s, w, z, Lh( w ), wall, "trim", PAINTW, head, leaf, end, swing, tint ); if ( wall > .15f ) { Use( "slab" ); Bx( a, t, PALE, s, s + w, z - .12f, z - .004f, -wall - .02f, -.001f ); } }
void Gap( Vector3 a, Vector3 t, float s, float w, float z, float h, float wall ) => Door( a, t, s, w, z, h, wall, "trim", PAINTW, false );
// Room with floor and ceiling reaching to the middle of a thin partition, so that neighbours meet without overlapping
void Rm( float x0, float y0, float x1, float y1, float z0, float z1, string style, string floor, string ceil = CEILM, float wains = 0, string wmat = null, (float, float, float, float)? wellUp = null, (float, float, float, float)? wellDown = null, string fstyle = "floor" )
{
	Room( x0, y0, x1, y1, z0, z1, style, PLAST, null, true, false, wains, wmat ); const float e = .05f;
	Use( style ); foreach ( float cx in new[] { x0, x1 } ) foreach ( float cy in new[] { y0, y1 } ) B( PLAST, cx - .02f, cy - .02f, z0 + .1f, cx + .02f, cy + .02f, z1 );   // closes the hairline of daylight in the corners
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
var font = new Dictionary<char, string> { ['A'] = "0,0 0,3 1,4 2,3 2,0;0,1.8 2,1.8", ['B'] = "0,0 0,4 1.5,4 2,3.5 2,2.6 1.5,2.1 0,2.1;1.5,2.1 2,1.6 2,.5 1.5,0 0,0", ['C'] = "2,.7 1.4,0 .6,0 0,.7 0,3.3 .6,4 1.4,4 2,3.3", ['D'] = "0,0 0,4 1.3,4 2,3.2 2,.8 1.3,0 0,0", ['E'] = "2,0 0,0 0,4 2,4;0,2 1.6,2", ['F'] = "0,0 0,4 2,4;0,2 1.6,2", ['G'] = "2,3.3 1.4,4 .6,4 0,3.3 0,.7 .6,0 1.4,0 2,.7 2,1.8 1.1,1.8", ['H'] = "0,0 0,4;2,0 2,4;0,2 2,2", ['I'] = "1,0 1,4", ['K'] = "0,0 0,4;2,4 0,1.8;.7,2.5 2,0", ['L'] = "0,4 0,0 2,0", ['M'] = "0,0 0,4 1,2 2,4 2,0", ['N'] = "0,0 0,4 2,0 2,4", ['O'] = "0,.7 0,3.3 .6,4 1.4,4 2,3.3 2,.7 1.4,0 .6,0 0,.7", ['P'] = "0,0 0,4 1.5,4 2,3.4 2,2.4 1.5,1.9 0,1.9", ['Q'] = "0,.7 0,3.3 .6,4 1.4,4 2,3.3 2,.7 1.4,0 .6,0 0,.7;1.2,1 2,0", ['R'] = "0,0 0,4 1.5,4 2,3.4 2,2.4 1.5,1.9 0,1.9;1,1.9 2,0", ['S'] = "0,.6 .6,0 1.4,0 2,.6 2,1.5 1.5,2 .5,2 0,2.5 0,3.4 .6,4 1.4,4 2,3.4", ['T'] = "1,0 1,4;0,4 2,4", ['U'] = "0,4 0,.7 .6,0 1.4,0 2,.7 2,4", ['V'] = "0,4 1,0 2,4", ['W'] = "0,4 .4,0 1,2.6 1.6,0 2,4", ['Y'] = "0,4 1,2 2,4;1,2 1,0", ['1'] = ".4,3.2 1,4 1,0", ['2'] = "0,3.3 .6,4 1.4,4 2,3.3 2,2.6 0,0 2,0", ['3'] = "0,3.4 .6,4 1.4,4 2,3.4 2,2.6 1.4,2 .8,2;1.4,2 2,1.4 2,.6 1.4,0 .6,0 0,.6", ['4'] = "1.5,0 1.5,4 0,1.3 2,1.3", ['-'] = ".4,2 1.6,2" };
void Letters( string text, Vector3 c, Vector3 t, float h, string style, string m, float w, Vector3? upv = null, float deep = 0 )
{
	var up = upv ?? Vector3.Up; float Adv( char k ) => k is 'I' or '1' ? .4f : k == ' ' ? .45f : .74f; float len = text.Sum( Adv ) - .22f, at = -len / 2; Use( style ); var ci = System.Globalization.CultureInfo.InvariantCulture;
	foreach ( char k in text ) { string g = ""; if ( k != ' ' && !font.TryGetValue( k, out g ) ) throw new Exception( $"sign '{text}': no letter '{k}'" ); if ( k != ' ' ) foreach ( var line in g.Split( ';' ) ) { float off = k is 'I' or '1' ? -.17f : 0; var p = line.Split( ' ' ).Select( q => q.Split( ',' ).Select( z => float.Parse( z, ci ) ).ToArray() ).Select( q => c + t * ((at + off + q[0] * .26f) * h) + up * ((q[1] / 4 - .5f) * h) ).ToArray(); for ( int i = 0; i + 1 < p.Length; i++ ) { var d = (p[i + 1] - p[i]).Normal * (w * .4f); Stroke( style, m, p[i] - d, p[i + 1] + d, w, deep, Vector3.Cross( t, up ) ); } } at += Adv( k ); }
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
// Rope slung between short round posts
// Sand yard with a flush edge; a thin sand drift with a ragged outline; an agave rosette
void Yard( float x0, float y0, float x1, float y1 ) { Use( "sandy" ); Deck( SAND, x0, y0, x1, y1, .1f, true ); Use( "slab" ); foreach ( var (a, b, c, d) in new[] { (x0, y0, x1, y0 + .12f), (x0, y1 - .12f, x1, y1), (x0, y0 + .12f, x0 + .12f, y1 - .12f), (x1 - .12f, y0 + .12f, x1, y1 - .12f) } ) Box( PALE, v3( a, b, -.3f ), v3( c, d, .125f ) ); }
void Drift( float x, float y, float rx, float ry, float z = .147f ) { Use( "drift" ); float s = x * 3.1f + y; Vector3 E( int i ) { i %= 22; return v3( x + rx * (.55f + .45f * N1( s + i * .9f )) * MathF.Cos( i * MathF.Tau / 22 ), y + ry * (.55f + .45f * N1( s + i * 1.1f + 9 )) * MathF.Sin( i * MathF.Tau / 22 ), z ); } for ( int i = 0; i < 22; i++ ) Face( SAND, new[] { E( i ), E( i + 1 ), v3( x, y, z + .035f ) } ); }
// Shade sail: four corners on posts, stretched to a sagging middle
void Sail( string style, params Vector3[] c ) { Use( "lampw" ); foreach ( var p in c ) if ( p.z < 3.6f ) Rod( STEELP, p.WithZ( 0 ), p + Vector3.Up * .1f, .05f, 8 ); Vector3 P( int i, int j ) { float u = i / 4f, v = j / 4f; return Vector3.Lerp( Vector3.Lerp( c[0], c[1], u ), Vector3.Lerp( c[3], c[2], u ), v ) - Vector3.Up * (.35f * MathF.Sin( u * MathF.PI ) * MathF.Sin( v * MathF.PI )); } Use( style ); for ( int i = 0; i < 4; i++ ) for ( int j = 0; j < 4; j++ ) { var f = new[] { P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) }; Face( PLAST, f ); Face( PLAST, f.Select( q => q - Vector3.Up * .01f ).Reverse().ToArray() ); } }
void Surfboard( float x, float y, float z, float len, string style, float lean )
{	// standing on its tail, deck to the front, leaning on the wall behind it (+y)
	var (id, own) = len > 2.25f ? ("surfboard_long_up", 2.75f) : len > 2.12f || len < 1.5f ? ("surfboard_short_up", 1.88f) : ("surfboard_fish_up", 1.70f); string v = style switch { "skyb" or "turq" => "sky", "mint" => "foam", "coral" or "pink" => "coral", "whitewash" or "white" => "white", _ => null };
	KitPut( id, Wd( new Vector3( x, y, z ) ), turn, part, v, len < 1.5f ? len / own : 1, Rotation.From( 0, turn, len < 1.5f ? 0 : -MathF.Max( 8, MathF.Atan2( lean, len ) * 180 / MathF.PI ) ), len > 1.5f );
}
void Planks( float x0, float y0, float x1, float y1, float z = .14f ) { int n = Math.Max( 1, (int)MathF.Round( (x1 - x0) / .3f ) ); for ( int i = 0; i < n; i++ ) { Use( rng.Next( 3 ) == 0 ? "board2" : "board1" ); float a = x0 + (x1 - x0) * i / n, b = x0 + (x1 - x0) * (i + 1) / n - .012f, u = R01() * 3, v = .13f + R01() * .2f; var c = new[] { v3( a, y0, z ), v3( b, y0, z ), v3( b, y1, z ), v3( a, y1, z ) }; Face( PAINTW, c, c.Select( p => new Vector2( p.y / 2.2f + u, v + (p.x - a) / 2.2f ) ).ToArray() ); } Use( "palet" ); Quad( WOOD, v3( x0, y0, z - .4f ), v3( x1, y0, z - .4f ), v3( x1, y0, z ), v3( x0, y0, z ) ); Quad( WOOD, v3( x1, y0, z - .4f ), v3( x1, y1, z - .4f ), v3( x1, y1, z ), v3( x1, y0, z ) ); Quad( WOOD, v3( x1, y1, z - .4f ), v3( x0, y1, z - .4f ), v3( x0, y1, z ), v3( x1, y1, z ) ); Quad( WOOD, v3( x0, y1, z - .4f ), v3( x0, y0, z - .4f ), v3( x0, y0, z ), v3( x0, y1, z ) ); }

// ======================== objects: models of the Ironvale kit (docs/KIT_GUIDE.md), local coordinates. Kit pieces face -y at yaw 0; wall pieces have their back on y 0.
GameObject Kt( string choices, float x, float y, float z, float yaw = 0, float near = 9, bool solid = true ) => KitAny( choices, Wd( new Vector3( x, y, z ) ), yaw + turn, part, near, solid );
void Globes( float x, float y, float dx, float dy, bool lit, float h = 4.3f ) { KitPut( "light_post_globes", Wd( new Vector3( x, y, .14f ) ), (MathF.Abs( dy ) > .5f ? 90 : 0) + turn, part, "white" ); if ( lit ) Glow( x, y, h + .6f, 13, 1.6f ); }
void Cruiser( float x, float y, float z = .14f ) => Kt( "bicycle_cruiser bicycle_cruiser:red bicycle_cruiser:butter bicycle_cruiser:foam bicycle_road bicycle_trail", x, y, z, Rr( -4, 4 ) );
void Lounger( float x, float y, float z ) => Kt( "lounger_teak lounger_teak:sand lounger_teak:navy", x, y, z, Rr( -5, 5 ) );
void Parasol( float x, float y, float z, string version ) => KitPut( "parasol_square_timber", Wd( new Vector3( x, y, z ) ), turn, part, version );
void Shower( float x, float y, float yaw = 0, float z = .14f ) => Kt( "shower_teak shower_teak:silver shower_teak:navy", x, y, z, yaw );
void Picnic( float x, float y, float z ) => Kt( "picnic_long picnic_round:turq picnic_long:grey picnic_round:sand picnic_round", x, y, z, Rr( -6, 6 ) );
void Bench( float x, float y, float z, float yaw ) => Kt( "bench_park_cast:white bench_plank:foam bench_plank bench_park_cast bench_plank:grey bench_timber_block:white", x, y, z, yaw );
void Bin( float x, float y, float z ) => Kt( "bin_slatted:white bin_square:teak bin_hooded:navy bin_slatted bin_square:white", x, y, z );
void Bed( float x, float y, float z, float yaw ) => Kt( "bed_iron_double:white_blue bed_panel_double:white_sage bed_divan_double:white_blue bed_panel_double", x, y, z, yaw, 14 );
void Sofa( float x, float y, float z, float yaw ) => Kt( "sofa_loose:denim sofa_tuxedo:teal sofa_loose sofa_tuxedo:white", x, y, z, yaw, 20 );
void Table4( float x, float y, float z, string chair ) { Kt( "table_pedestal:white table_pedestal table_garden_round", x, y, z ); foreach ( int k in new[] { -1, 1 } ) KitPut( "chair_bistro", Wd( new Vector3( x + k * .78f, y + k * .06f, z ) ), k * -90 + turn + Rr( -14, 14 ), part, chair ); }
void KitchenRun( float x, float y, float len, float z ) { Counter( v3( x, y - .58f ), Xp, len, .58f, .9f, "counter", "wood_trim_03", z, .56f ); Kt( "cooker_enamel cooker_enamel:cream cooker_enamel:black", x + len + .34f, y - .34f, z ); }
var agaveM = Model.Load( "models/ironvale_palms/agave.vmdl" ); if ( agaveM is null || agaveM.IsError ) throw new Exception( "model agave" ); modelCache["agave"] = agaveM;
void Agave( float x, float y, float z, float r ) => Put( "agave", Wd( new Vector3( x, y, z ) ), Rr( 0, 360 ), part, r / .55f, null, false );
// Ceiling lights by kind of room; the few real Lamps stay where the parts set them.
string lights = "light_flush light_flush_drum"; void Panel( float x, float y, float z ) { if ( lights == "" ) return; bool hung = lights.Contains( "rattan" ) || lights.Contains( "dome" ); if ( hung ) HangAny( lights, Wd( new Vector3( x, y, z - .002f ) ), .5f, part, 0 ); else Kt( lights, x, y, z - .002f, 90, 9, false ); }
const string SHOPL = "light_louvre light_louvre:white light_panel", HOMEL = "light_rattan light_basket light_dome:white light_rattan:white light_basket:white", ROOML = "light_flush light_flush_drum light_flush:white light_flush_drum:navy light_schoolhouse:white";
// ======================== own helpers
const float BZ = 12.16f, SZ = 12.38f, UP = SZ - BZ; Color tq = new( .2f, .6f, .6f ), corald = new( .85f, .45f, .35f ), butterd = new( .9f, .75f, .35f ), whited = new( .85f, .85f, .82f ), navyd = new( .12f, .18f, .3f );
font['5'] = "2,4 .2,4 .1,2.2 1.3,2.5 2,1.8 2,.7 1.4,0 .5,0 0,.6"; font['6'] = "1.8,4 .8,3.4 0,1.8 0,.7 .6,0 1.4,0 2,.7 2,1.5 1.4,2.1 .6,2.1 0,1.4"; font['7'] = "0,4 2,4 .7,0"; font['8'] = "1,2.1 .2,2.8 .2,3.5 .7,4 1.3,4 1.8,3.5 1.8,2.8 1,2.1 0,1.4 0,.6 .6,0 1.4,0 2,.6 2,1.4 1,2.1"; font['9'] = "0,.3 1.2,.6 2,2.2 2,3.3 1.4,4 .6,4 0,3.3 0,2.6 .6,2 1.4,2 2,2.6"; font['0'] = font['O']; font['J'] = "0,.8 .5,0 1.3,0 2,.7 2,4"; font['X'] = "0,0 2,4;0,4 2,0"; font['Z'] = "0,4 2,4 0,0 2,0";
Style( "inkr2", .8f, .12f, .08f ); Style( "skate", .8f, .79f, .76f, true, 0, false ); Style( "glowp", 1, .96f, .86f, false, 0, false ); Style( "pump", .92f, .92f, .88f ); Style( "asph", .82f, .82f, .84f, true, 0, false );
var palmPts = Array.Empty<Vector2>(); { var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ).TrimStart( '\uFEFF' ) ); foreach ( var r in doc.RootElement.EnumerateArray() ) { var o = r.EnumerateObject().ToDictionary( p => p.Name.ToLowerInvariant(), p => p.Value ); if ( o["id"].GetString() == "palm" ) palmPts = o["pts"].EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).ToArray(); } }
float PalmX( float y ) { for ( int i = 0; i + 1 < palmPts.Length; i++ ) if ( palmPts[i].y >= y && palmPts[i + 1].y <= y ) return palmPts[i].x + (palmPts[i + 1].x - palmPts[i].x) * (palmPts[i].y - y) / MathF.Max( .01f, palmPts[i].y - palmPts[i + 1].y ); return 175; }
// ---- leaner versions of three helpers and of frames and skirting
void Bn( Vector3 a, Vector3 t, string m, float s0, float s1, float z0, float z1, float d0, float d1 )
{
	var n = new Vector3( t.y, -t.x, 0 ); var p = a + t * s0 + n * d0; var q = a + t * s1 + n * d1; float x0 = MathF.Min( p.x, q.x ), x1 = MathF.Max( p.x, q.x ), y0 = MathF.Min( p.y, q.y ), y1 = MathF.Max( p.y, q.y ), X = x1 - x0, Y = y1 - y0, Z = z1 - z0, cx = (x0 + x1) / 2, cy = (y0 + y1) / 2, cz = (z0 + z1) / 2;
	if ( X >= Y && X >= Z ) T( m, new( x0, cy, cz ), new( x1, cy, cz ), Y, Z, false ); else if ( Y >= Z ) T( m, new( cx, y0, cz ), new( cx, y1, cz ), X, Z, false ); else T( m, new( cx, cy, z0 ), new( cx, cy, z1 ), Y, X, false );
}
void Skt( Vector3 a, Vector3 t, float p, float q, float z ) { var n = new Vector3( t.y, -t.x, 0 ) * .02f; Vector3 u = (a + t * p + n).WithZ( z ), v = (a + t * q + n).WithZ( z ), h = Vector3.Up * .14f; Quad( PAINTW, u, v, v + h, u + h ); Quad( PAINTW, u + h, v + h, v + h - n, u + h - n ); }
void Stroke( string style, string m, Vector3 p, Vector3 q, float w, float deep, Vector3 n ) { if ( !style.StartsWith( "ink" ) || deep >= .05f ) { T( m, p, q, w, deep > 0 ? deep : w, false ); return; } var s = Vector3.Cross( n, (q - p).Normal ) * (w / 2); var o = n * (deep > 0 ? deep / 2 : w / 2); Quad( m, p - s + o, q - s + o, q + s + o, p + s + o ); }
void Picket( Vector3 a, Vector3 b ) { Use( "picket" ); var t = (b - a).Normal; var n = v3( t.y, -t.x ); int c = Math.Max( 1, (int)((b - a).Length / .24f) ); foreach ( float z in new[] { .28f, .7f } ) T( PAINTW, a + Vector3.Up * z, b + Vector3.Up * z, .035f, .07f, false ); for ( int i = 0; i <= c; i++ ) { var p = Vector3.Lerp( a, b, (float)i / c ); foreach ( int k in new[] { -1, 1 } ) { var o = p + n * (k * .024f); var s = t * (k * .055f); Quad( PAINTW, o - s - Vector3.Up * .05f, o + s - Vector3.Up * .05f, o + s + Vector3.Up * .95f, o - s + Vector3.Up * .95f ); var w = n * (k * .024f); Quad( PAINTW, o + s - Vector3.Up * .05f, o + s - w * 2 - Vector3.Up * .05f, o + s - w * 2 + Vector3.Up * .95f, o + s + Vector3.Up * .95f ); if ( k > 0 ) Quad( PAINTW, o - s + Vector3.Up * .95f, o + s + Vector3.Up * .95f, o + s - w * 2 + Vector3.Up * .95f, o - s - w * 2 + Vector3.Up * .95f ); }   /* edges and top, or one looks through between the two faces */ } }
void Ropes( Vector3 a, Vector3 b, float step = 2.2f ) { int n = Math.Max( 1, (int)MathF.Round( (b - a).Length / (step * 1.2f) ) ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); Use( "palet" ); T( WOOD, p - Vector3.Up * .4f, p + Vector3.Up * .85f, .12f, .12f ); if ( i == n ) break; var q = Vector3.Lerp( a, b, (i + 1f) / n ); Use( "rope" ); for ( int k = 0; k < 3; k++ ) { Vector3 R( float u ) => Vector3.Lerp( p, q, u ) + Vector3.Up * (.74f - .8f * u * (1 - u)); T( RUBBER, R( k / 3f ), R( (k + 1) / 3f ), .035f, .035f, false ); } } }
// Prism under any four top corners (counter-clockwise from above)
void Pr( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float depth, int sides = 15 ) { var v = Vector3.Up * depth; Quad( m, a, b, c, d ); int k = 0; foreach ( var (p, q) in new[] { (a, b), (b, c), (c, d), (d, a) } ) if ( (sides >> k++ & 1) != 0 ) Quad( m, p - v, q - v, q, p ); }
// Sidewalk slabs with open joints; the top may slope from za to zb along y (or x)
void Pav( float x0, float y0, float x1, float y1, float za = .14f, float? zb = null, bool alongX = false, float cell = 2.8f, string style = "slab", float depth = .5f )
{
	Use( style ); float ze = zb ?? za; int nx = Math.Max( 1, (int)MathF.Round( (x1 - x0) / cell ) ), ny = Math.Max( 1, (int)MathF.Round( (y1 - y0) / cell ) ); const float j = .006f;
	for ( int i = 0; i < nx; i++ ) for ( int k = 0; k < ny; k++ ) { float a = x0 + (x1 - x0) * i / nx + j, b = x0 + (x1 - x0) * (i + 1) / nx - j, c = y0 + (y1 - y0) * k / ny + j, d = y0 + (y1 - y0) * (k + 1) / ny - j; float Z( float x, float y ) => za + (ze - za) * (alongX ? (x - x0) / (x1 - x0) : (y - y0) / (y1 - y0)); Pr( PALE, v3( a, c, Z( a, c ) ), v3( b, c, Z( b, c ) ), v3( b, d, Z( b, d ) ), v3( a, d, Z( a, d ) ), depth, (k == 0 ? 1 : 0) | (i == nx - 1 ? 2 : 0) | (k == ny - 1 ? 4 : 0) | (i == 0 ? 8 : 0) ); }
}
void Ln( float x0, float y0, float x1, float y1, float z, string style = "mark" ) { Use( style ); Quad( PLAST, v3( x0, y0, z ), v3( x1, y0, z ), v3( x1, y1, z ), v3( x0, y1, z ) ); }
var wells = new List<string>(); void Well( float x, float y, float z, float r = .7f ) { Use( "kerbp" ); foreach ( var (a, b, c, d) in new[] { (-r, -r, r, -r + .12f), (-r, r - .12f, r, r), (-r, -r + .12f, -r + .12f, r - .12f), (r - .12f, -r + .12f, r, r - .12f) } ) Box( PALE, v3( x + a, y + b, z - .1f ), v3( x + c, y + d, z + .09f ) ); Use( "sandy" ); Deck( SAND, x - r + .1f, y - r + .1f, x + r - .1f, y + r - .1f, z + .05f, true ); var w = Wd( v3( x, y, z + .05f ) ); wells.Add( $"{w.x:0.0},{w.y:0.0},{w.z:0.00}" ); }
void SandYard( float x0, float y0, float x1, float y1, float z = .06f ) { Use( "sandy" ); Deck( SAND, x0, y0, x1, y1, z, true ); Use( "slab" ); foreach ( var (a, b, c, d) in new[] { (x0, y0, x1, y0 + .12f), (x0, y1 - .12f, x1, y1), (x0, y0 + .12f, x0 + .12f, y1 - .12f), (x1 - .12f, y0 + .12f, x1, y1 - .12f) } ) Box( PALE, v3( a, b, z - .45f ), v3( c, d, z + .025f ) ); }
void Lease( float x, float y, Vector3 t, string top ) { var n = v3( t.y, -t.x ); Use( "white" ); foreach ( int k in new[] { -1, 1 } ) { var p = v3( x, y ) + t * (k * 1.05f); T( PAINTW, p.WithZ( -.3f ), p.WithZ( 2.2f ), .1f, .1f ); } var c = v3( x, y, 1.62f ); T( PAINTW, c - t * 1.1f + n * .08f, c + t * 1.1f + n * .08f, .05f, 1.05f ); Letters( top, c + n * .112f + Vector3.Up * .22f, t, MathF.Min( .34f, 2.5f / top.Length ), "inkn", PAINTW, MathF.Min( .05f, .37f / top.Length ), null, .008f ); Letters( "FOR LEASE", c + n * .112f - Vector3.Up * .24f, t, .27f, "inkn", PAINTW, .042f, null, .008f ); }
void Num( int n, Vector3 a, Vector3 t, float s, float z ) { var o = v3( t.y, -t.x ); Letters( n.ToString(), a + t * s + o * .02f + Vector3.Up * z, t, .2f, "inkn", PAINTW, .032f, null, .02f ); }
void Parked( string id, float x, float y, float z, float yaw, Color c, Vector3 size ) { Pl( id, x, y, z - (id == "vista_car" ? 0 : .039f), yaw, 1, false, c ); var g = new GameObject( true, "Vehicle collision" ) { Parent = part }; g.Tags.Add( "world" ); g.WorldPosition = Wd( v3( x, y, z + size.z / 2 + .12f ) ) * U; g.WorldRotation = Rotation.FromYaw( yaw + turn ); var k = g.Components.Create<BoxCollider>(); k.Static = true; k.Scale = size * U; }
// Partition of a small washroom in a room corner: wall along x at y0 (x0..x1) and along y at x1 with an open doorway
void Bath( float x0, float x1, float y0, float y1, float z, float c, bool openLow, bool fit, bool flip = false ) { Use( "white" ); float xw = flip ? x0 : x1; Box( PLAST, v3( x0, y0 - .08f, z ), v3( x1, y0, c ) ); float a = openLow ? y0 : y1 - .9f; if ( openLow ) Box( PLAST, v3( xw - .04f, y0 + .9f, z ), v3( xw + .04f, y1, c ) ); else Box( PLAST, v3( xw - .04f, y0, z ), v3( xw + .04f, y1 - .9f, c ) ); Box( PLAST, v3( xw - .04f, a, z + 2.15f ), v3( xw + .04f, a + .9f, c ) ); if ( !fit ) return; float s = flip ? -1 : 1, b = flip ? x1 : x0; Kt( "toilet_close toilet_close:oak", b + s * .01f, y1 - .55f, z, flip ? -90 : 90 ); }

// ======== Ocean Front Walk: one white boardwalk, bike path, seat wall with wide openings, terraces, plaza at the end of Palm Avenue
if ( Part( "Ocean Front Walk", v3( 0, 0, BZ ) ) )
{
	var gaps = new[] { (128f, 131.4f), (149.5f, 155.5f), (169f, 181f), (186f, 198.4f), (207f, 212f), (233f, 245f), (258f, 266f), (284f, 290f) }; float at = 128;
	void Run( float a, float b )
	{
		Use( "stucco" ); Box( STUC, v3( a, -941, -.6f ), v3( b, -940.6f, .59f ) ); Use( "slab" ); Box( PALE, v3( a - .04f, -941.05f, .59f ), v3( b + .04f, -940.53f, .66f ) );
		Use( "lampw" ); int n = Math.Max( 1, (int)MathF.Round( (b - a) / 2.6f ) ); for ( int i = 0; i <= n; i++ ) { float x = Math.Clamp( a + (b - a) * i / n, a + .08f, b - .08f ); T( STEELP, v3( x, -940.93f, .64f ), v3( x, -940.93f, 1.1f ), .035f, .035f, false ); } T( STEELP, v3( a, -940.93f, 1.1f ), v3( b, -940.93f, 1.1f ), .05f, .05f );
	}
	foreach ( var (a, b) in gaps )
	{
		if ( a > at ) Run( at, a ); at = b; int n = (int)MathF.Round( (b - a) / .3f );
		for ( int i = 0; i < n; i++ ) { float p = a + (b - a) * i / n, q = a + (b - a) * (i + 1) / n - .012f, u = R01() * 3, v = .13f + R01() * .2f, xm = (p + q) / 2, z = Math.Clamp( Ground( xm, -942.1f ) - BZ + .07f, -.2f, .11f ); Use( rng.Next( 3 ) == 0 ? "board2" : "board1" ); var f = new[] { v3( p, -942.1f, z ), v3( q, -942.1f, z ), v3( q, -940.6f, .14f ), v3( p, -940.6f, .14f ) }; Face( PAINTW, f, f.Select( w => new Vector2( w.y / 2.2f + u, v + (w.x - p) / 2.2f ) ).ToArray() ); Quad( PAINTW, f[0].WithZ( -.5f ), f[1].WithZ( -.5f ), f[1], f[0] ); }
		Use( "palet" ); foreach ( var (x, k) in new[] { (a, 1), (b, -1) } ) { var f = new[] { v3( x, -942.1f, -.5f ), v3( x, -940.6f, -.5f ), v3( x, -940.6f, .138f ), v3( x, -942.1f, Math.Clamp( Ground( x, -942.1f ) - BZ + .03f, -.2f, .1f ) ) }; if ( k > 0 ) Array.Reverse( f ); Face( WOOD, f ); }
	}
	Planks( 128, -940.6f, 290, -937.3f );
	{
		int n = 32; Use( "bike" ); for ( int i = 0; i < n; i++ ) { float a = 128 + 162f * i / n, b = 128 + 162f * (i + 1) / n; Box( PALE, v3( a, -937.3f, -.4f ), v3( b - .006f, -934.9f, .14f ) ); }
		Ln( 128, -937.2f, 289.9f, -937.1f, .149f ); Ln( 128, -935.1f, 289.9f, -935, .149f ); for ( float x = 129; x < 288.6f; x += 3 ) Ln( x, -936.15f, x + 1, -936.05f, .149f, "yel" );
		foreach ( float x in new[] { 134f, 200f, 284f } ) foreach ( int k in new[] { -1, 1 } ) Letters( "BIKES", v3( x + k * 1.2f, -936.1f + k * .56f, .15f ), k > 0 ? Yp : Ym, .28f, "inkw", PLAST, .04f, k > 0 ? Xm : Xp, .008f );
	}
	// terraces north of the bike path; the cafe deck is part of the boards
	Pav( 128, -934.9f, 155, -931, .14f, null, false, 3 ); Planks( 155, -934.9f, 167, -930 ); Pav( 167, -934.9f, 184, -928, .14f, null, false, 2.8f ); Pav( 184, -934.9f, 222, -930, .14f, null, false, 2.8f ); Pav( 222, -934.9f, 265, -930, .14f, null, false, 3 ); Pav( 265, -934.9f, 290, -932, .14f, null, false, 3 );
	Pav( 167, -928, 183, -924.5f, .14f, .14f + UP, false, 2.8f ); // Palm Avenue plaza, sloping down to the walk
	for ( int i = 0; i < 6; i++ ) KitPut( "bollard_timber", Wd( v3( 171.25f + i * 1.5f, -925.3f, .29f ) ), 0, part, "white" ); Well( 169.4f, -931, .14f, .8f ); Well( 180.6f, -931, .14f, .8f ); Well( 200.5f, -932.8f, .14f ); Well( 218, -932.8f, .14f ); Well( 255, -932.8f, .14f ); Well( 145.6f, -933.9f, .14f ); Well( 134.4f, -933.9f, .14f ); Well( 272, -933.4f, .14f );
	// walk strip along the marina, alley from the car park to the sand, access from Surfside Drive
	Pav( 127.6f, -931, 129.5f, -851, .14f, null, false, 2.7f ); Pav( 150, -931, 155, -907.1f, .14f, .255f, false, 2.6f ); Pav( 129.5f, -909, 150, -907.1f, .14f, .255f, false, 2.6f ); Pav( 260, -930, 264, -914, .14f, null, false, 2.7f ); Pav( 260, -914, 264, -894.1f, .14f, .14f + UP, false, 2.7f );
	foreach ( var (x, lit) in new[] { (138f, false), (163f, false), (188f, true), (213f, false), (238f, true), (263f, false), (287f, false) } ) Globes( x, -937.85f, 0, 1, lit );
	foreach ( float x in new[] { 142f, 160f, 172.4f, 177.6f, 203f, 229f, 250f, 270f, 280f } ) Bench( x, -938.05f, .14f, 0 ); foreach ( float x in new[] { 156.6f, 191f, 240.5f } ) Bin( x, -937.8f, .14f );
	Kt( "rack_hoops:green", 154, -932.8f, .14f ); Cruiser( 153.7f, -932.8f ); Cruiser( 154.5f, -932.7f ); Shower( 214.72f, -924.8f, 90 );
	foreach ( var (x, y, a, b) in new[] { (130f, -940f, 1.4f, .6f), (175f, -939.9f, 4.6f, .8f), (192f, -940f, 5f, .6f), (209.5f, -939.9f, 2.2f, .7f), (239f, -940f, 5f, .6f), (262f, -939.9f, 3.2f, .8f), (287f, -939.6f, 2.6f, 1.1f), (276f, -940.4f, 5f, .3f), (170f, -929f, 1.4f, .8f), (262f, -927f, 1.7f, 2f), (151f, -924f, .9f, 3f), (285f, -933.4f, 3.6f, 1f) } ) Drift( x, y, a, b );
	// east end: a white-board lookout corner, then a mat over the sand towards the bluff
	Planks( 283, -932, 290, -926 ); Ropes( v3( 290, -934.6f ), v3( 290, -926 ) ); Ropes( v3( 290, -926 ), v3( 283, -926 ) ); Bench( 288.9f, -929.6f, .14f, 270 ); Bench( 286, -926.8f, .14f, 0 );
	for ( int i = 0; i < 52; i++ ) { float x = 290.02f + i * .3f, s = MathF.Sin( i * .08f ) * 1.1f, h = .9f, z0 = Ground( x, -937.5f + s - h ) - BZ, z1 = Ground( x, -937.5f + s + h ) - BZ, zz = MathF.Max( z0, z1 ) + .05f; if ( i < 5 ) zz = MathF.Max( zz, .13f - i * .03f ); Use( i % 3 == 0 ? "board2" : "board1" ); Pr( PAINTW, v3( x, -937.5f + s - h, zz ), v3( x + .285f, -937.5f + s - h, zz ), v3( x + .285f, -937.5f + s + h, zz ), v3( x, -937.5f + s + h, zz ), .3f, 5 ); }
	Done();
}

// ======== Streets: Palm Avenue and Surfside Drive sidewalks, turning circle, gateway, signs
if ( Part( "Streets", v3( 0, 0, SZ ) ) )
{
	float Zs( float y ) => y <= -853 ? .14f : .14f + (y + 853) * .009f;
	void Side( int k, float ya, float yb, Func<float, float> outer, params (float a, float b)[] drives )
	{
		int n = Math.Max( 1, (int)MathF.Round( (yb - ya) / 2.6f ) ); for ( int i = 0; i < n; i++ )
		{
			float a = ya + (yb - ya) * i / n, b = ya + (yb - ya) * (i + 1) / n, xa = PalmX( a ) + k * 4.68f, xb = PalmX( b ) + k * 4.68f, m = (a + b) / 2; void Q( string st, float pa, float pb, float qa, float qb, float j, float dz = 0 ) { Use( st ); var f = new[] { v3( pa, a + j, Zs( a ) + dz ), v3( qa, a + j, Zs( a ) + dz ), v3( qb, b - j, Zs( b ) + dz ), v3( pb, b - j, Zs( b ) + dz ) }; if ( pa > qa ) f = new[] { f[1], f[0], f[3], f[2] }; Pr( PALE, f[0], f[1], f[2], f[3], .55f ); }
			Q( "kerbp", xa, xb, xa + k * .16f, xb + k * .16f, 0 ); Q( "slab", xa + k * .166f, xb + k * .166f, outer( a ), outer( b ), .006f );
		}
		foreach ( var (a, b) in drives ) { float x = PalmX( (a + b) / 2 ) + k * 4.68f; Use( "kerbp" ); var f = k > 0 ? new[] { v3( x - .5f, a, .035f ), v3( x, a, .141f ), v3( x, b, .141f ), v3( x - .5f, b, .035f ) } : new[] { v3( x, a, .141f ), v3( x + .5f, a, .035f ), v3( x + .5f, b, .035f ), v3( x, b, .141f ) }; Pr( PALE, f[0], f[1], f[2], f[3], .2f ); }
	}
	Func<float, float> west = y => y < -853 ? 167.3f : PalmX( y ) - 7.2f, east = y => y < -853 ? 182.5f : PalmX( y ) + 8 - (y + 853) * .07f;
	Side( -1, -924.5f, -891.5f, west ); Side( -1, -884.5f, -834, west ); Side( 1, -924.5f, -891.7f, east ); Side( 1, -884.3f, -834, east, (-880.9f, -876.9f) );
	Use( "kerbp" ); Box( PALE, v3( 170.3f, -924.66f, -.3f ), v3( 179.7f, -924.5f, .141f ) ); // the road ends at the plaza
	foreach ( int k in new[] { -1, 1 } ) { float xi = PalmX( -834 ) + k * 4.68f, xo = k < 0 ? west( -834 ) : east( -834 ), zt = Zs( -834 ); Use( "slab" ); Pr( PALE, v3( MathF.Min( xi, xo ), -834, zt ), v3( MathF.Max( xi, xo ), -834, zt ), v3( MathF.Max( xi, xo ), -832.2f, zt - .2f ), v3( MathF.Min( xi, xo ), -832.2f, zt - .2f ), .5f ); }
	// Surfside Drive
	void Row( float x0, float x1, int k, params (float a, float b)[] drives )
	{	// the sidewalk dips to the road at every driveway
		float y0 = -888 + k * 3.68f, lo = k > 0 ? y0 + .166f : -894.1f, hi = k > 0 ? -881.9f : y0 - .166f; const float D = .05f; foreach ( var (a, b) in Cut( x0, x1, drives ) ) Pav( a, lo, b, hi, .14f, null, false, 2.5f, "slab", .55f ); foreach ( var (a, b) in drives ) Pav( a, lo, b, hi, k > 0 ? D : .14f, k > 0 ? .14f : D, false, 2.5f, "slab", .55f );
		Use( "kerbp" ); foreach ( var (a, b) in Cut( x0 - 2.8f, x1, drives ) ) Box( PALE, v3( a, MathF.Min( y0, y0 + k * .16f ), -.4f ), v3( b, MathF.Max( y0, y0 + k * .16f ), .14f ) ); foreach ( var (a, b) in drives ) Box( PALE, v3( a, MathF.Min( y0, y0 + k * .16f ), -.4f ), v3( b, MathF.Max( y0, y0 + k * .16f ), D ) );
	}
	Row( 182.5f, 272.2f, 1, (193.5f, 201.5f), (213.7f, 217.1f), (225.4f, 230.4f), (247.9f, 251.3f), (259.4f, 264.4f) ); Row( 182.5f, 272.2f, -1, (183.8f, 187.2f), (196, 199.4f), (208.2f, 211.6f), (236, 243) );
	// turning circle: one skin over the end of the road
	{
		const float cx = 281, cy = -888; float Z( float x, float y ) { float r = MathF.Sqrt( (x - cx) * (x - cx) + (y - cy) * (y - cy) ), d = MathF.Abs( y - cy ); return MathF.Max( .1f - r * .008f, x < 285.6f ? .097f - MathF.Min( 3.6f, d ) * .0185f : 0 ) + .014f; } Use( "asph" ); float[] rr = { 0, 2, 4, 6, 8.02f }; const int N = 32;
		Vector3 P( int i, int r ) { float a = i * MathF.Tau / N, x = cx + rr[r] * MathF.Cos( a ), y = cy + rr[r] * MathF.Sin( a ); return v3( x, y, Z( x, y ) ); } for ( int r = 0; r < 4; r++ ) for ( int i = 0; i < N; i++ ) Face( ASPH, r == 0 ? new[] { P( i, 0 ), P( i, 1 ), P( i + 1, 1 ) } : new[] { P( i, r ), P( i, r + 1 ), P( i + 1, r + 1 ), P( i + 1, r ) } );
		const float a0 = 207.6f, a1 = 512.4f; const int S = 22; for ( int i = 0; i < S; i++ ) { float p = (a0 + (a1 - a0) * i / S) * MathF.PI / 180, q = (a0 + (a1 - a0) * (i + 1) / S - .06f) * MathF.PI / 180; Vector3 C( float a, float r ) => v3( cx + r * MathF.Cos( a ), cy + r * MathF.Sin( a ), .14f ); Use( "kerbp" ); Pr( PALE, C( p, 7.98f ), C( p, 8.14f ), C( q, 8.14f ), C( q, 7.98f ), .55f ); Use( "slab" ); Pr( PALE, C( p, 8.15f ), C( p, 10.4f ), C( q, 10.4f ), C( q, 8.15f ), .55f ); }
	}
	foreach ( int k in new[] { -1, 1 } ) { Vector3 a = v3( 272.19f, -888 + k * 3.68f, .14f ), c = v3( 273.95f, -888 + k * 3.68f, .14f ), d = v3( 271.79f, -888 + k * 4.82f, .14f ), g = v3( 272.19f, -888 + k * 4.82f, .14f ); Use( "slab" ); if ( k > 0 ) Pr( PALE, a, c, g, d.WithX( 272.18f ), .5f ); else Pr( PALE, d.WithX( 272.18f ), g, c, a, .5f ); } // the wedge between straight sidewalk and circle
	// crossings with red kerbs, stop lines, stop sign
	for ( int i = 0; i < 7; i++ ) { float d = -4 + i * 1.2f; Ln( 175 + d, -896.2f, 175 + d + .6f, -893.4f, .105f - MathF.Min( MathF.Abs( d ), MathF.Abs( d + .6f ) ) * .0145f ); } for ( int i = 0; i < 6; i++ ) { float d = -3.3f + i * 1.2f; Ln( 188.6f, -888 + d, 191.4f, -888 + d + .6f, .108f - MathF.Min( MathF.Abs( d ), MathF.Abs( d + .6f ) ) * .018f ); } Ln( 181.2f, -887.8f, 181.6f, -884.6f, .1f );
	Use( "redkerb" ); foreach ( float x in new[] { 170.31f, 179.52f } ) Box( PALE, v3( x, -897.4f, 0 ), v3( x + .17f, -892.4f, .146f ) ); foreach ( float y in new[] { -884.33f, -891.85f } ) Box( PALE, v3( 187.6f, y, 0 ), v3( 192.4f, y + .17f, .146f ) ); Pl( "sign_stop", 180, -883.95f, .14f, 0 );
	void Blade( float x, float y, (string a, string b, float h) ew, (string a, string b, float h) ns )
	{	// the kit pole at 1.25: one name left and one right of the clamp, on both sides of each blade
		const float K = 1.25f; KitPut( "sign_street_pole", Wd( v3( x, y, .14f ) ), 0, part, "default", K ); foreach ( var (w, t, z) in new[] { (ew, Xp, 2.68f), (ns, Yp, 2.46f) } ) foreach ( int k in new[] { -1, 1 } ) { var n = v3( t.y, -t.x ) * (k * .008f); Letters( w.a, v3( x, y, .14f + z * K ) - t * (k * .3f) + n, t * k, w.h, "inkw", PAINTW, w.h * .15f, null, .002f ); Letters( w.b, v3( x, y, .14f + z * K ) + t * (k * .3f) + n, t * k, w.h, "inkw", PAINTW, w.h * .15f, null, .002f ); }
	}
	Blade( 180.4f, -892.6f, ("SURFSIDE", "DRIVE", .08f), ("PALM", "AVENUE", .105f) ); Blade( 169.6f, -923.6f, ("OCEAN", "FRONT WALK", .064f), ("PALM", "AVENUE", .105f) );
	// lamps and tree wells on the kerb side of the sidewalks
	foreach ( var (x, y) in new[] { (169.5f, -866f), (180.5f, -858f), (169.5f, -904f), (180.5f, -912.8f) } ) Globes( x, y, 1, 0, false ); foreach ( float x in new[] { 204f, 246f } ) Globes( x, -884, 0, 1, false ); Globes( 224, -892.2f, 0, 1, false ); // tall palms and their wells along both kerbs are set by palms.cs
	// gateway: two lava-based stucco pylons with tiled caps, a timber beam and the name of the town
	{
		const float gy = -851; float c = PalmX( gy ); foreach ( int k in new[] { -1, 1 } ) { float x = c + k * 6.55f; Use( "lava" ); Box( LAVA, v3( x - .55f, gy - .55f, -.4f ), v3( x + .55f, gy + .55f, 1.2f ) ); Use( "stucco" ); Box( STUC, v3( x - .42f, gy - .42f, 1.2f ), v3( x + .42f, gy + .42f, 7.6f ) ); Use( "white" ); Box( PAINTW, v3( x - .5f, gy - .5f, 1.2f ), v3( x + .5f, gy + .5f, 1.32f ) ); Box( PAINTW, v3( x - .5f, gy - .5f, 7.45f ), v3( x + .5f, gy + .5f, 7.6f ) ); Hip( x - .45f, x + .45f, gy - .45f, gy + .45f, 7.65f, .7f, .25f, "clay", CLAY ); }
		Use( "lanai" ); foreach ( float z in new[] { 5.45f, 7.05f } ) foreach ( int k in new[] { -1, 1 } ) B( WOOD, c - 6.2f, gy + k * .2f - .07f, z, c + 6.2f, gy + k * .2f + .07f, z + .2f ); for ( int i = 0; i < 5; i++ ) B( WOOD, c - 5.6f + i * 2.8f - .05f, gy - .13f, 5.6f, c - 5.6f + i * 2.8f + .05f, gy + .13f, 7.1f );
		Use( "turq" ); Box( PLAST, v3( c - 5.4f, gy - .1f, 5.72f ), v3( c + 5.4f, gy + .1f, 6.98f ) ); foreach ( int k in new[] { -1, 1 } ) { Letters( "SABLE BEACH", v3( c, gy + k * .16f, 6.35f ), k < 0 ? Xp : Xm, .86f, "inkw", PAINTW, .13f, null, .1f ); foreach ( float z in new[] { 5.79f, 6.91f } ) Tube( "neony", .035f, v3( c - 5.3f, gy + k * .14f, z ), v3( c + 5.3f, gy + k * .14f, z ) ); }
	}
	foreach ( var (x, y, a, b) in new[] { (168f, -915f, .5f, 3f), (182f, -901f, .4f, 3f), (281f, -897.8f, 3f, .6f), (290.4f, -886f, .7f, 3f) } ) Drift( x, y, a, b );
	Done();
}

// ======== Beach parking (entrance from Palm Avenue opposite Surfside Drive), patio behind the cafe
if ( Part( "Beach Parking", v3( 0, 0, SZ ) ) )
{
	const float A = .035f; Use( "asph" ); for ( int i = 0; i < 6; i++ ) for ( int j = 0; j < 5; j++ ) Deck( ASPH, 130 + i * 6f, -907 + j * 5.6f, 136 + i * 6f, -901.4f + j * 5.6f, A, true ); Pr( ASPH, v3( 166, -891.5f, A ), v3( 170.45f, -891.5f, A + .003f ), v3( 170.45f, -884.5f, A + .003f ), v3( 166, -884.5f, A ), .4f );
	Use( "sandy" ); foreach ( var (x0, y0, x1, y1, z) in new[] { (166.2f, -907.2f, 167.3f, -891.7f, .1f), (166.2f, -884.3f, 167.3f, -878.8f, .1f), (129.5f, -907.2f, 129.8f, -851.6f, -.07f) } ) Deck( SAND, x0, y0, x1, y1, z, true ); // no trench between the kerbs
	Use( "kerbp" ); foreach ( var (x0, y0, x1, y1) in new[] { (129.8f, -879, 166.2f, -878.8f), (129.8f, -907, 130, -881.6f), (129.8f, -879.6f, 130, -879), (166, -907, 166.2f, -891.5f), (166, -884.5f, 166.2f, -879), (155.2f, -907.2f, 166.2f, -907), (166.2f, -884.5f, 167.3f, -884.3f), (166.2f, -891.7f, 167.3f, -891.5f), (130, -907.2f, 136.6f, -907), (143.4f, -907.2f, 149.8f, -907) } ) Box( PALE, v3( x0, y0, -.4f ), v3( x1, y1, .14f ) );
	Use( "slab" ); Pr( PALE, v3( 128.7f, -881.6f, .14f - UP + .003f ), v3( 130.02f, -881.6f, A + .002f ), v3( 130.02f, -879.6f, A + .002f ), v3( 128.7f, -879.6f, .14f - UP + .003f ), .4f ); // ramp from the marina walk
	foreach ( var (y0, y1, x0, n) in new[] { (-906.9f, -902f, 143.5f, 2), (-906.9f, -902f, 155.3f, 3), (-884f, -879.1f, 131.6f, 12), (-895.5f, -890.6f, 137f, 9), (-900.4f, -895.5f, 137f, 9) } ) for ( int i = 0; i <= n; i++ ) Ln( x0 + i * 2.7f - .05f, y0, x0 + i * 2.7f + .05f, y1, A + .02f ); Ln( 137, -895.55f, 161.3f, -895.45f, A + .021f );
	foreach ( float x in new[] { 134.8f, 163.3f } ) { Use( "kerbp" ); Box( PALE, v3( x - 1.4f, -899, -.3f ), v3( x + 1.4f, -892, .14f ) ); Use( "sandy" ); Deck( SAND, x - 1.2f, -898.8f, x + 1.2f, -892.2f, .15f, true ); Well( x, -895.5f, .14f, .6f ); foreach ( float y in new[] { -897.8f, -893.2f } ) Agave( x, y, .15f, .55f ); }
	for ( int i = 0; i < 5; i++ ) Ln( 150.2f + i, -902, 150.7f + i, -900.6f, A + .02f ); foreach ( var (x, y, k) in new[] { (168.6f, -889.8f, 1), (168.6f, -886.2f, -1) } ) { Use( "mark" ); T( PLAST, v3( x - .7f, y, A + .02f ), v3( x + .7f, y, A + .02f ), .12f, .008f ); foreach ( int s in new[] { -1, 1 } ) T( PLAST, v3( x - k * .7f, y, A + .02f ), v3( x - k * .3f, y + s * .3f, A + .02f ), .12f, .008f ); }
	Use( "white" ); foreach ( float x in new[] { 165.4f, 166.9f } ) T( PAINTW, v3( x + .3f, -892.4f, -.2f ), v3( x + .3f, -892.4f, 2.7f ), .1f, .1f ); Use( "seablue" ); B( PAINTW, 165.5f, -892.36f, 1.5f, 167.4f, -892.3f, 2.65f ); foreach ( var (s, z, h) in new[] { ("PUBLIC", 2.4f, .22f), ("BEACH", 2.1f, .22f), ("PARKING", 1.78f, .22f) } ) Letters( s, v3( 166.45f, -892.285f, z ), Xm, h, "inkw", PAINTW, .036f, null, .01f );
	Parked( "vista_car", 147.7f + 2.7f, -881.7f, A + .02f, 90, new Color( .3f, .6f, .62f ), new( 4.8f, 1.8f, 1.1f ) ); Parked( "vista_pickup", 141.05f, -893.1f, A + .02f, -90, new Color( .82f, .72f, .45f ), new( 5.4f, 2, 1.3f ) ); Parked( "vista_car", 157.3f, -893.2f, A + .02f, -90, new Color( .8f, .78f, .74f ), new( 4.8f, 1.8f, 1.1f ) );
	// patio between the lot, the sidewalk and the cafe: tables under a sail
	Pav( 155, -917.8f, 167.3f, -907.2f, .04f, null, false, 2.7f ); Pav( 155, -920, 167.3f, -917.8f, .14f - UP, .04f, false, 2.4f ); Sail( "sail", v3( 156.4f, -916.8f, 3.4f ), v3( 165.6f, -916.8f, 2.9f ), v3( 165.6f, -909.4f, 3.5f ), v3( 156.4f, -909.4f, 3 ) ); foreach ( var (x, y) in new[] { (158.4f, -914.6f), (163f, -914.6f), (160.7f, -911.2f) } ) Picnic( x, y, .04f ); Kt( "rack_wave:turq", 164.4f, -908.2f, .04f ); Bin( 156, -908.2f, .04f );
	Done();
}

// ======== Market hall for players: 19.4 x 21.4 m clear, wide doors to the walk and to the car park
void Hall()
{
	if ( !Part( "Market Hall", v3( 130, -931, BZ ) ) ) return;
	lights = "light_tube light_tube:grey light_louvre"; const float HW = 20, HD = 22, FF = .14f, C = 5.2f, TOP = 6.5f, W = .3f; var F = v3( 0, 0 ); var R = v3( HW, 0 ); var K = v3( HW, HD ); var L = v3( 0, HD ); Look( "whitef", "stucco" );
	Dr( F, Xp, 1.2f, 1.2f, FF, W, "wooden_door_01a", false, 95, tq ); Dr( F, Xp, 17.6f, 1.2f, FF, W, "wooden_door_01a", true, 95, tq ); Gap( F, Xp, 7.5f, 5, FF, 3.7f, W ); Win( F, Xp, 3.4f, FF + .5f, 3.2f, 2.5f, W, "trim", PAINTW, true, 3 ); Win( F, Xp, 13.4f, FF + .5f, 3.2f, 2.5f, W, "trim", PAINTW, true, 3 );
	foreach ( float s in new[] { 1.6f, 6.8f, 12f, 17.2f } ) { Win( R, Yp, s, 2.9f, 3, 1.5f, W, "trim", PAINTW, true, 3 ); Win( L, Ym, s, 3.1f, 3, 1.4f, W, "trim", PAINTW, true, 3 ); } Gap( K, Xm, 7.7f, 4.6f, FF, 3.8f, W ); Dr( K, Xm, 3.4f, 1.15f, FF, W );
	Shell( "stucco", STUC, HW, HD, TOP ); Flat( "stucco", STUC, HW, HD, TOP, 5.6f ); Mission( 10, 6.2f, TOP + .1f, 9.2f, -.001f, .34f, "stucco" ); Plinth( "turq", STUC, -.3f, .5f, (F, Xp, HW), (R, Yp, HD), (K, Xm, HW), (L, Ym, HD) ); Mural( L, Ym, .8f, HD - .8f, .52f, 2.95f );
	Letters( "MARKET HALL", v3( 10, -.05f, 5.65f ), Xp, .85f, "inkt", PAINTW, .13f, null, .08f ); Use( "turq" ); Face( STUC, Enumerable.Range( 0, 16 ).Select( i => v3( 10 + .5f * MathF.Cos( i * MathF.Tau / 16 ), -.014f, 8 + .5f * MathF.Sin( i * MathF.Tau / 16 ) ) ).ToArray() ); Awning( .8f, 6.9f, 4.3f, 1.4f, "turq", "white", 10 ); Awning( 13.1f, 19.2f, 4.3f, 1.4f, "turq", "white", 10 );
	Rm( W, W, HW - W, HD - W, FF, C, "white", CONC ); Use( "raw" ); foreach ( float y in new[] { 4.4f, 8.8f, 13.2f, 17.6f } ) B( WOOD, W, y - .13f, C - .36f, HW - W, y + .13f, C - .004f ); foreach ( float x in new[] { 5f, 15f } ) foreach ( float y in new[] { 2.2f, 11, 19.8f } ) Panel( x, y, C ); Glow( 10, 6, C - .8f, 14, 1.6f, true ); Glow( 10, 16, C - .8f, 14, 1.6f, true );
	Use( "chrome" ); foreach ( var (x0, x1, y) in new[] { (7.4f, 12.6f, W + .2f), (7.6f, 12.4f, HD - W - .2f) } ) B( STEELP, x0, y - .16f, FF + 3.86f, x1, y + .16f, FF + 4.18f ); Lease( 6.2f, -1.2f, Xp, "MARKET HALL" ); Done();
}
// ======== Corner cafe, 12 x 10 m, folding front onto a deck
void Cafe()
{
	if ( !Part( "Pelican Cafe", v3( 155, -930, BZ ) ) ) return;
	lights = "light_dome:navy light_rattan light_basket"; const float CW = 12, CD = 10, FF = .14f, C = 3.1f, TOP = 4.5f, W = WT; var F = v3( 0, 0 ); var R = v3( CW, 0 ); var K = v3( CW, CD ); var L = v3( 0, CD ); Look( "timberd", "coral", .35f );
	Gap( F, Xp, .9f, 5, FF, 2.7f, W ); Dr( F, Xp, 6.9f, 1.2f, FF, W, "wooden_door_01a", false, 95, tq ); Win( F, Xp, 8.9f, FF + .5f, 2.3f, 2, W, "trim", PAINTW, true, 3 ); Dr( R, Yp, .5f, 1.2f, FF, W, "wooden_door_01a", true, 95, tq ); Win( R, Yp, 2.6f, 1.05f, 2.6f, 1.5f, W, "trim", PAINTW, true, 3 ); Win( L, Ym, 5, .95f, 2.4f, 1.6f, W, "trim", PAINTW, true, 3 ); Win( K, Xm, 2, 1.5f, 1.4f, 1, W ); Dr( K, Xm, 8.6f, 1.1f, FF, W ); Dr( v3( 0, 6.6f ), Xp, 9.6f, 1.06f, FF, .12f );
	Shell( "coral", STUC, CW, CD, TOP ); Flat( "coral", STUC, CW, CD, TOP, 3.6f ); Plinth( "white", STUC, -.3f, .6f, Sides( CW, CD ) ); Use( "clay" ); Roof( CLAY, new[] { v3( -.2f, -1.15f, 3.05f ), v3( 13.15f, -1.15f, 3.05f ), v3( 12, 0, 3.5f ), v3( -.2f, 0, 3.5f ) }, Xp, .08f ); Roof( CLAY, new[] { v3( 13.15f, -1.15f, 3.05f ), v3( 13.15f, 7, 3.05f ), v3( 12, 7, 3.5f ), v3( 12, 0, 3.5f ) }, Yp, .08f ); Tails( v3( .3f, 0, 3.33f ), v3( 11.7f, 0, 3.33f ), v3( 0, -1, -.38f ), 1.4f );
	Letters( "PELICAN CAFE", v3( 6, -.04f, 4.02f ), Xp, .6f, "neonw", NEON, .06f ); Letters( "CAFE", v3( 12.05f, 3.2f, 4.02f ), Yp, .6f, "neonw", NEON, .06f );
	Rm( W, W, CW - W, 6.6f, FF, C, "cream", TILEC, CEILM, 1f, PAINTW ); Rm( W, 6.72f, CW - W, CD - W, FF, C, "white", TILEB, CEILM, 1.6f, TILEW ); foreach ( var (x, y) in new[] { (3.4f, 2.2f), (8.8f, 2.2f), (6, 8.2f) } ) Panel( x, y, C ); Glow( 6.4f, 4.6f, C - .4f, 9.5f, 1.4f );
	Counter( v3( 2.2f, 4.9f ), Xp, 5.2f, .7f, 1.05f, "turq", POLISH, FF, .78f ); Kt( "cash_register cash_register:white cash_register:grey", 6.8f, 4.55f + .7f, FF + 1.05f, 180, 30, false ); Kt( "machine_espresso:turq", 3.5f, 5.27f, FF + 1.05f, 180, 9, false ); Kt( "stock_bottles:navy", 5.2f, 5.3f, FF + 1.05f, 0, 9, false ); Use( "dark" ); Bx( v3( 0, 6.6f ), Xp, PAINTW, 3, 8, FF + 1.7f, FF + 2.6f, 0, .03f ); Letters( "ESPRESSO 3   MANGO TOAST 6", v3( 5.5f, 6.55f, FF + 2.15f ), Xp, .2f, "inkw", PAINTW, .025f, null, .01f ); Table4( 10.2f, 3.2f, FF, "sky" ); Table4( 1.9f, 1.9f, FF, "sky" ); KitchenRun( 4.4f, CD - W, 2.6f, FF ); Kt( "fridge_tall:steel", .57f, 7.5f, FF, 90 );
	foreach ( float x in new[] { 2f, 6f, 10f } ) { Picnic( x, -2.9f, FF ); if ( x != 6 ) Parasol( x + 1.8f, -3.1f, FF, "sand" ); } Ropes( v3( .1f, -4.7f ), v3( 4.4f, -4.7f ), 2.1f ); Ropes( v3( 7.4f, -4.7f ), v3( 11.8f, -4.7f ), 2.1f ); Drift( 11, -4.2f, .9f, .5f ); Done();
}
// ======== Taco stand on lava rock with a lanai, and the surf school
void TacoSurf()
{
	if ( !Part( "Taco Stand and Surf School", v3( 184, -930, BZ ) ) ) return; lights = SHOPL; const float FF = .14f, W = WT, C = 2.95f, EV = 3.25f;
	{
		const float TW = 8, TD = 7; var F = v3( 0, 0 ); var R = v3( TW, 0 ); var K = v3( TW, TD ); var L = v3( 0, TD ); Look( "whitef", "white", 0, false, true ); Gap( F, Xp, 1.3f, 5.4f, 1.14f, 1.45f, W ); Dr( R, Yp, 4.4f, 1.1f, FF, W, "wooden_door_01a", true, 95, corald ); Win( L, Ym, 2.6f, 1.2f, 1.6f, 1.2f, W ); Win( K, Xm, 3, 1.5f, 1.6f, .9f, W );
		Use( "lemonw" ); foreach ( var (a, t, l) in Sides( TW, TD ) ) Clap( PAINTW, a, t, .76f, EV - .02f, Full( l ), .22f ); foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (TW, 0, 1, -1), (0, TD, -1, 1), (TW, TD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, .76f, EV ); Plinth( "lava", LAVA, -.3f, .78f, Sides( TW, TD ) ); HipD( -.04f, TW + .04f, -.04f, TD + .04f, EV, .6f, 1.7f, .8f, .3f, "tinroof", RIB );
		foreach ( float x in new[] { -.5f, 8.5f } ) Carved( x, -1.45f, .1f, 2.8f ); foreach ( float x in new[] { 2.5f, 5.5f } ) Carved( x, -1.45f, .1f, 2.8f, .09f ); Use( "white" ); B( PAINTW, -.75f, -1.53f, 2.78f, 8.75f, -1.37f, 2.92f ); B( PAINTW, 1.9f, -1.66f, 2.28f, 6.1f, -1.6f, 2.8f ); Letters( "FISH TACOS", v3( 4, -1.68f, 2.54f ), Xp, .38f, "inkr", PAINTW, .065f ); Use( "lanai" ); Bx( F, Xp, POLISH, 1.2f, 6.8f, 1.1f, 1.16f, -.42f, .4f );
		Rm( W, W, TW - W, TD - W, FF, C, "white", TILEB, CEILM, 1.2f, TILEW ); Panel( 4, 3.4f, C ); Use( "chrome" ); B( STEELP, 1, 5.9f, FF, 5.4f, TD - W, FF + .92f ); B( STEELP, .98f, 5.86f, FF + .92f, 5.42f, TD - W, FF + .97f ); B( STEELP, 1, 5.9f, FF + 2, 4, TD - W, FF + 2.35f ); Use( "dark" ); Deck( STEELP, 1.2f, 6, 2.6f, 6.6f, FF + .976f, true ); Deck( STEELP, 2.8f, 6, 3.8f, 6.6f, FF + .976f, true ); Kt( "fridge_tall fridge_tall:steel", .57f, 2, FF, 90 ); Kt( "cash_register cash_register:white cash_register:grey", 6.2f, .45f, 1.16f, 180, 30, false );
		Use( "seablue" ); B( PAINTW, 7.95f, -1.75f, .9f, 9.05f, -1.7f, 2.3f ); foreach ( var (s, z) in new[] { ("TACOS 4", 2.05f), ("BURRITO 7", 1.72f), ("POKE 9", 1.39f), ("GUAVA 3", 1.08f) } ) Letters( s, v3( 8.5f, -1.755f, z ), Xp, .15f, "inkw", PAINTW, .022f, null, .008f );
		// seating beside it, under a sail
		foreach ( var (x, y) in new[] { (11.4f, .4f), (15.6f, .4f), (11.4f, 4), (15.6f, 4) } ) Picnic( x, y, FF ); Sail( "sail2", v3( 9.6f, -1.2f, 3.2f ), v3( 17.6f, -1.2f, 3.6f ), v3( 17.6f, 5.8f, 3.1f ), v3( 9.6f, 5.8f, 3.6f ) ); Bunting( v3( 8.7f, -1.5f, 2.9f ), v3( 9.6f, -1.2f, 3.2f ), .05f ); Bin( 9.4f, 6.3f, FF );
	}
	Pav( -1.5f, 0, -.001f, 7, .14f, null, false, 2 ); Pav( 8, 0, 20, 7, .14f, null, false, 2.8f ); Pav( -.5f, 7, 20, 13, .14f, null, false, 2.9f ); Pav( 20, 11, 38, 17.5f, .14f, null, false, 3 ); Pav( 30, 0, 38, 11, .14f, null, false, 2.7f ); Pav( 4, 13, 20, 17.5f, .14f, null, false, 2.8f ); Pav( -1.5f, 13, 4, 17.5f, .14f + UP, .14f, true, 2.4f );
	Sub( v3( 204, -930, BZ ) );
	{
		const float SW = 10, SD = 11, PT = .42f; var F = v3( 0, 0 ); var R = v3( SW, 0 ); var K = v3( SW, SD ); var L = v3( 0, SD ); float rz = EV + SW / 2 * PT; Look( "whitef", "white", 0, false, true ); Gap( F, Xp, 3.4f, 3.6f, FF, 2.7f, W ); Dr( F, Xp, 1, 1.2f, FF, W, "wooden_door_01a", false, 95, butterd ); Win( F, Xp, 7.7f, .95f, 1.6f, 1.6f, W ); foreach ( float s in new[] { 2.2f, 6.6f } ) { Win( R, Yp, s, 1.3f, 1.8f, 1.2f, W ); Win( L, Ym, s, 1.3f, 1.8f, 1.2f, W ); } Dr( K, Xm, 4.4f, 1.15f, FF, W ); Dr( v3( 0, 7.8f ), Xp, 7.6f, 1.06f, FF, .12f, "wooden_door_01b", true );
		Use( "skyb" ); Clap( PAINTW, F, Xp, .5f, rz - .1f, Gab( SW, EV, PT ), .22f ); Clap( PAINTW, K, Xm, .5f, rz - .1f, Gab( SW, EV, PT ), .4f ); Clap( PAINTW, R, Yp, .5f, EV - .02f, Full( SD ), .38f ); Clap( PAINTW, L, Ym, .5f, EV - .02f, Full( SD ), .38f ); foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (SW, 0, 1, -1), (0, SD, -1, 1), (SW, SD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, .5f, EV ); Plinth( "sand", STUC, -.3f, .52f, Sides( SW, SD ) ); Gable( PAVER, 0, SW, -.9f, SD + .5f, EV, PT, .7f, "shake" );
		Use( "white" ); B( PAINTW, 1.6f, -.14f, 3.22f, 8.4f, -.06f, 3.92f ); Letters( "SURF SCHOOL", v3( 5, -.17f, 3.57f ), Xp, .5f, "inkt", PAINTW, .08f ); Surfboard( 5, -.2f, 3.98f, .95f, "coral", 0 );
		Rm( W, W, SW - W, 7.8f, FF, C, "paper", FLOORW ); Rm( W, 7.92f, SW - W, SD - W, FF, C, "white", TILEB ); Panel( 3, 4, C ); Panel( 7, 4, C ); Panel( 5, 9.4f, C ); Glow( -2, 5, C - .3f, 13, 1.5f ); // one lamp serves stand, seating and school
		string[] st = { "lemon", "coral", "whitewash", "skyb", "pink", "mint", "turq" }; for ( int i = 0; i < 6; i++ ) Surfboard( .7f + i * .62f, 7.2f, FF, 2.1f + (i % 3) * .2f, st[i], .35f ); Use( "raw" ); B( WOOD, .3f, 7.05f, FF, 4.3f, 7.15f, FF + .12f ); Counter( v3( 8.2f, 6.4f ), Ym, 2.6f, .6f, .95f, "turq", POLISH, FF, .85f ); Kt( "cash_register cash_register:white cash_register:grey", 8.5f, 4.8f, FF + .95f, 270, 30, false );
		Kt( "rail_wetsuit rail_wetsuit:navy", 2, 5.0f, FF, Rr( -5, 5 ) );
		// school yard on the east side: rental rack and foam boards on trestles
		KitPut( "rack_surfboard", Wd( new Vector3( 13.85f, 4, .14f ) ), 90 + turn, part ); KitPut( "surfboard_quiver", Wd( new Vector3( 13.85f, 4, .14f ) ), 90 + turn, part, "sky" );
		Use( "white" ); B( PAINTW, 12.9f, 8.6f, 0, 13, 8.7f, 1.9f ); B( PAINTW, 14.7f, 8.6f, 0, 14.8f, 8.7f, 1.9f ); B( PAINTW, 12.9f, 8.6f, 1.2f, 14.8f, 8.66f, 1.85f ); Letters( "LESSONS 9 AM", v3( 13.85f, 8.585f, 1.52f ), Xp, .19f, "inkn", PAINTW, .029f, null, .01f );
	}
	Done();
}
// ======== Sandpiper Motel, 34 x 24 m round a court open to the sea, two floors
void Motel()
{
	if ( !Part( "Sandpiper Motel", v3( 222, -930, BZ ) ) ) return; lights = ROOML;
	const float FF = .14f, C1 = 2.86f, F2 = 3.14f, C2 = 5.72f, RF = 5.95f, TOP = 6.6f, W = WT; var A1 = v3( 7, 0 ); var A2 = v3( 27, 17 ); var A3 = v3( 7, 17 ); var N = v3( 34, 24 ); var walls = new (Vector3 a, Vector3 t, float l)[] { (v3( 0, 0 ), Xp, 7), (A1, Yp, 17), (A3, Xp, 20), (A2, Ym, 17), (v3( 27, 0 ), Xp, 7), (v3( 34, 0 ), Yp, 24), (N, Xm, 34), (v3( 0, 24 ), Ym, 24) };
	string dl = "wooden_door_01a"; Look( "whitef", "stucco" );
	foreach ( float f in new[] { FF, F2 } )
	{
		foreach ( var (a, e) in new[] { (A1, false), (A2, true) } ) foreach ( float s in e ? new[] { 1.1f, 9.7f } : new[] { 1.2f, 9.8f } ) { Dr( a, e ? Ym : Yp, s, 1.02f, f, W, dl, e, 93, tq ); Win( a, e ? Ym : Yp, s + 1.7f, f + .8f, 2, 1.45f, W ); }
		Win( v3( 0, 0 ), Xp, 1.6f, f + .5f, 3.8f, 1.85f, W, "trim", PAINTW, true, 3 ); Win( v3( 27, 0 ), Xp, 1.6f, f + .5f, 3.8f, 1.85f, W, "trim", PAINTW, true, 3 ); foreach ( float s in new[] { 3.4f, 12 } ) { Win( v3( 34, 0 ), Yp, s, f + 1.2f, 1.2f, .9f, W ); Win( v3( 0, 24 ), Ym, 24 - s - 1.2f, f + 1.2f, 1.2f, .9f, W ); }
	}
	Dr( A3, Xp, 2.7f, 1.02f, FF, W, dl, false, 93, tq ); Win( A3, Xp, 4.6f, FF + .8f, 2.4f, 1.45f, W ); Gap( A3, Xp, 8.22f, 3.56f, FF, 2.6f, W ); Dr( A3, Xp, 12.5f, 1.02f, FF, W, dl, false, 93, tq ); Win( A3, Xp, 14.6f, FF + .8f, 2.4f, 1.45f, W ); foreach ( float s in new[] { 2.7f, 12.5f } ) { Dr( A3, Xp, s, 1.02f, F2, W, dl, false, 93, tq ); Win( A3, Xp, s + 2.3f, F2 + .8f, 2.6f, 1.45f, W ); }
	Dr( N, Xm, 2.9f, 1.1f, FF, W, dl, false, 95, corald ); Win( N, Xm, .7f, FF + .7f, 1.7f, 1.6f, W ); Win( N, Xm, 4.5f, FF + .7f, 1.9f, 1.6f, W ); Gap( N, Xm, 15.22f, 3.56f, FF, 2.6f, W ); Dr( N, Xm, 29.4f, 1.1f, FF, W ); Win( N, Xm, 31.6f, FF + 1.2f, 1.4f, .9f, W ); foreach ( float s in new[] { 9.6f, 21.4f } ) Win( N, Xm, s, FF + 1.3f, 1.4f, .8f, W ); foreach ( float s in new[] { 2.4f, 9.4f, 21.4f, 29.6f } ) Win( N, Xm, s, F2 + .9f, 1.8f, 1.2f, W );
	Gap( v3( 7.05f, 17 ), Yp, 2.6f, 1.4f, F2, 2.35f, .1f ); Gap( v3( 27.05f, 17 ), Yp, 2.6f, 1.4f, F2, 2.35f, .1f ); ops.Add( (v3( 6.93f, 20.6f, FF ), v3( 7.07f, 21.6f, FF + 2.15f )) ); // the last one is not on the plans
	Use( "stucco" ); foreach ( var (a, t, l) in walls ) Skin( STUC, a.WithZ( -.3f ), t, l, RF ); foreach ( var (x0, y0, x1, y1) in new[] { (0f, 0f, 7f, .25f), (6.75f, .25f, 7, 17.25f), (7, 17, 27, 17.25f), (27, .25f, 27.25f, 17.25f), (27, 0, 34, .25f), (33.75f, .25f, 34, 23.75f), (0, 23.75f, 34, 24), (0, .25f, .25f, 23.75f) } ) { Use( "stucco" ); Box( STUC, v3( x0, y0, RF ), v3( x1, y1, TOP ) ); Use( "white" ); Box( PALE, v3( x0 - .05f, y0 - .05f, TOP ), v3( x1 + .05f, y1 + .05f, TOP + .09f ) ); }
	Use( "bitumen" ); Deck( BITU, 0, 0, 7, 24, RF, true ); Deck( BITU, 27, 0, 34, 24, RF, true ); Deck( BITU, 7, 17, 27, 24, RF, true ); Plinth( "coral", STUC, -.3f, .55f, walls ); Use( "coral" ); foreach ( var (a, t, l) in new[] { walls[0], walls[4], walls[5], walls[6], walls[7] } ) foreach ( float z in new[] { 2.92f, 5.86f } ) Bx( a, t, PAINTW, -.04f, l + .04f, z, z + .14f, 0, .05f );
	Use( "clay" ); Roof( CLAY, new[] { v3( 8.85f, -.3f, 5.42f ), v3( 8.85f, 15.15f, 5.42f ), v3( 7, 17, 5.98f ), v3( 7, -.3f, 5.98f ) }, Yp, .09f ); Roof( CLAY, new[] { v3( 8.85f, 15.15f, 5.42f ), v3( 25.15f, 15.15f, 5.42f ), v3( 27, 17, 5.98f ), v3( 7, 17, 5.98f ) }, Xp, .09f ); Roof( CLAY, new[] { v3( 25.15f, 15.15f, 5.42f ), v3( 25.15f, -.3f, 5.42f ), v3( 27, -.3f, 5.98f ), v3( 27, 17, 5.98f ) }, Yp, .09f );
	// gallery, posts, rails and the two open stairs
	Use( "lanai" ); foreach ( var (x0, y0, x1, y1) in new[] { (7.001f, 0f, 8.5f, 15.5f), (7.001f, 15.5f, 26.999f, 16.999f), (25.5f, 0, 26.999f, 15.5f), (8.5f, 8.1f, 9.75f, 9.35f), (24.25f, 8.1f, 25.5f, 9.35f) } ) Box( WOOD, v3( x0, y0, F2 - .17f ), v3( x1, y1, F2 ) );
	Use( "white" ); foreach ( float x in new[] { 8.44f, 25.56f } ) foreach ( float y in new[] { .1f, 3.4f, 9.4f, 15.44f } ) B( PAINTW, x - .06f, y - .06f, -.1f, x + .06f, y + .06f, 5.42f ); foreach ( float x in new[] { 14.9f, 19.1f } ) B( PAINTW, x - .06f, 15.38f, -.1f, x + .06f, 15.5f, 5.42f ); foreach ( float x in new[] { 9.7f, 24.3f } ) foreach ( float y in new[] { 8.16f, 9.29f } ) B( PAINTW, x - .05f, y - .05f, -.1f, x + .05f, y + .05f, F2 - .17f );
	float gz = F2; void Gd( float x0, float y0, float x1, float y1 ) => Guard( v3( x0, y0, gz ), v3( x1, y1, gz ), .33f, STEELP, "lampw" ); Gd( 7.05f, .06f, 8.44f, .06f ); Gd( 8.44f, .1f, 8.44f, 8.1f ); Gd( 8.44f, 9.35f, 8.44f, 15.44f ); Gd( 8.44f, 15.44f, 25.56f, 15.44f ); Gd( 25.56f, 15.44f, 25.56f, 9.35f ); Gd( 25.56f, 8.1f, 25.56f, .1f ); Gd( 25.56f, .06f, 26.95f, .06f ); Gd( 9.7f, 8.16f, 9.7f, 9.3f ); Gd( 8.5f, 9.3f, 9.7f, 9.3f ); Gd( 24.3f, 8.16f, 24.3f, 9.3f ); Gd( 25.5f, 9.3f, 24.3f, 9.3f );
	foreach ( var (x0, x1) in new[] { (8.62f, 9.7f), (24.3f, 25.38f) } ) { Flight( v3( 0, 3.62f, FF ), Yp, x0, x1, 3f / 17, .28f, 17, true ); foreach ( float x in new[] { x0 - .03f, x1 + .03f } ) SlopeRail( v3( x, 3.62f, FF ), v3( x, 8.1f, F2 - .17f ) ); }
	// rooms
	foreach ( var (f, c) in new[] { (FF, C1), (F2, C2) } )
	{
		foreach ( var (x0, x1, fl) in new[] { (.2f, 6.8f, false), (27.2f, 33.8f, true) } ) for ( int i = 0; i < 2; i++ ) { float y0 = i == 0 ? .2f : 8.6f, y1 = i == 0 ? 8.5f : 16.95f; Rm( x0, y0, x1, y1, f, c, i == 0 ? "paper" : "seaf", FLOORK ); bool fit = i == 0 && (f == FF) != fl; Bath( fl ? x1 - 2 : x0, fl ? x1 : x0 + 2, y1 - 2.3f, y1, f, c, true, fit, fl ); Panel( (x0 + x1) / 2, (y0 + y1) / 2 - .6f, c ); if ( !fit ) continue; int d = fl ? 180 : 0; float s = fl ? -1 : 1, b = fl ? x1 : x0; Bed( b + s * 1.12f, 2.5f, f, d == 0 ? 90 : -90 ); Kt( "nightstand_open nightstand_drawers:white nightstand_round", b + s * .3f, 1.25f, f, d == 0 ? 90 : -90 ); Kt( "wardrobe_cottage:blue wardrobe_cottage wardrobe_panel wardrobe_cottage:butter", b + s * 5.2f, y1 - .32f, f ); }
	}
	Rm( .2f, 17.05f, 6.95f, 23.8f, FF, C1, "white", TILEB ); Rm( 7.05f, 17.2f, 9.1f, 23.8f, FF, C1, "ochre", FLOORW ); Rm( 9.2f, 17.2f, 15.1f, 23.8f, FF, C1, "cream", FLOORK ); Rm( 18.9f, 17.2f, 26.95f, 23.8f, FF, C1, "cream", FLOORK ); Rm( 27.05f, 17.05f, 33.8f, 23.8f, FF, C1, "seaf", TILEC ); Bath( 9.2f, 11.2f, 21.5f, 23.8f, FF, C1, true, false ); Bath( 24.95f, 26.95f, 21.5f, 23.8f, FF, C1, true, false, true );
	Use( "stucco" ); Skin( STUC, v3( 15.2f, 17, FF ), Yp, 7, C1 ); Skin( STUC, v3( 18.8f, 24, FF ), Ym, 7, C1 ); Use( "white" ); Deck( CEILM, 15.2f, 17, 18.8f, 24, C1, false ); Pav( 15.2f, 17, 18.8f, 24, .14f, null, false, 2.4f );
	Rm( .2f, 17.05f, 6.95f, 23.8f, F2, C2, "white", FLOORK ); Rm( 7.05f, 17.2f, 16.95f, 23.8f, F2, C2, "cream", FLOORK ); Rm( 17.05f, 17.2f, 26.95f, 23.8f, F2, C2, "cream", FLOORK ); Rm( 27.05f, 17.05f, 33.8f, 23.8f, F2, C2, "white", FLOORK ); Bath( .2f, 2.2f, 21.5f, 23.8f, F2, C2, true, false ); Bath( 31.8f, 33.8f, 21.5f, 23.8f, F2, C2, true, false, true ); foreach ( float x in new[] { 3.6f, 12, 22, 30.4f } ) { Panel( x, 19.6f, C2 ); if ( x != 12 ) Panel( x, 19.6f, C1 ); } Panel( 12.4f, 19.4f, C1 ); Panel( 17, 20.5f, C1 );
	Glow( 5, 12, 3, 17, 1.7f ); Glow( 29, 12, 3, 17, 1.7f );
	int no = 1; foreach ( float z in new[] { FF, F2 } ) { foreach ( float s in new[] { 2.45f, 11.05f } ) Num( no++, A1, Yp, s, z + 1.7f ); foreach ( float s in new[] { 3.95f, 13.75f } ) Num( no++, A3, Xp, s, z + 1.7f ); foreach ( float s in new[] { .85f, 9.45f } ) Num( no++, A2, Ym, s, z + 1.7f ); }
	// office, laundry
	Counter( v3( 28.2f, 20 ), Xp, 3.4f, .6f, 1.05f, "coral", POLISH, FF, .85f ); Kt( "cash_register cash_register:white cash_register:grey", 31, 20.3f, FF + 1.05f, 180, 30, false ); Sofa( 33.25f, 21.7f, FF, -90 ); Kt( "pot_belly:turq plant_fig:white", 33.3f, 17.4f, FF ); Letters( "OFFICE", v3( 30.55f, 24.04f, FF + 2.55f ), Xm, .24f, "inkt", PAINTW, .04f, null, .03f );
	for ( int i = 0; i < 3; i++ ) Kt( "machine_washer:sand machine_washer", .62f, 17.85f + i * .8f, FF, 90, 1 ); Kt( "machine_dryer:sand", .64f, 20.35f, FF, 90 ); Kt( "table_restaurant_long:pale", 3.9f, 17.5f, FF ); Kt( "basket_towels", 3.5f, 17.45f, FF + .751f, 20, 9, false );
	{ // linen shelves that swing
		Leaf( "Linen Shelves", v3( 6.92f, 21.75f, FF ), 0, -95 ); { var swing = part.Children.Last( c => c.Name == "Linen Shelves" ); var sh = KitPut( "shelf_linen_door", Wd( new Vector3( 6.92f, 21.1f, FF + .012f ) ), -90 + turn, swing ); foreach ( var c in sh.Components.GetAll<ModelCollider>() ) c.Static = false; }   // the model hangs on the leaf and swings with it
		 Use( "raw" ); foreach ( var (y, up) in new[] { (20.6f, true), (21.6f, false) } ) { var f = new[] { v3( 6.95f, y, FF ), v3( 7.05f, y, FF ), v3( 7.05f, y, FF + 2.15f ), v3( 6.95f, y, FF + 2.15f ) }; Face( WOOD, up ? f.Reverse().ToArray() : f ); } Deck( WOOD, 6.95f, 20.6f, 7.05f, 21.6f, FF + 2.15f, false );
		Kt( "bed_iron_single:black_blue", 8.52f, 22.7f, FF ); Kt( "desk_writing:oak", 8.75f, 18.7f, FF, -90 ); Kt( "chair_bentwood", 8.2f, 18.6f, FF, 100 ); Pl( "lantern", 8.75f, 18.3f, FF + .75f, 0, 1, false ); Letters( "13", v3( 9.08f, 20.4f, FF + 1.75f ), Ym, .4f, "inkr", PAINTW, .05f, null, .02f ); Use( "clockface" ); Box( PLAST, v3( 9.085f, 17.9f, FF + 1.1f ), v3( 9.098f, 19.5f, FF + 2 ) ); Letters( "WAIT FOR", v3( 9.075f, 18.7f, FF + 1.78f ), Ym, .14f, "inkn", PAINTW, .018f, null, .01f ); Letters( "THREE LIGHTS", v3( 9.075f, 18.7f, FF + 1.55f ), Ym, .14f, "inkn", PAINTW, .018f, null, .01f ); Letters( "AT THE COVE", v3( 9.075f, 18.7f, FF + 1.32f ), Ym, .14f, "inkn", PAINTW, .018f, null, .01f );
	}
	// court: sand garden, plunge pool with a raised rim, loungers
	Pav( 7, -.001f, 27, 3.4f, .14f, null, false, 2.8f ); Pav( 7, 3.4f, 10.4f, 17, .14f, null, false, 2.8f ); Pav( 23.6f, 3.4f, 27, 17, .14f, null, false, 2.8f ); Pav( 10.4f, 13, 23.6f, 17, .14f, null, false, 2.8f ); SandYard( 10.4f, 3.4f, 23.6f, 13, .1f );
	Use( "stucco" ); foreach ( var (x0, y0, x1, y1) in new[] { (12.6f, 6f, 21.4f, 6.39f), (12.6f, 10.21f, 21.4f, 10.6f), (12.6f, 6.39f, 12.99f, 10.21f), (21.01f, 6.39f, 21.4f, 10.21f) } ) { Use( "stucco" ); Box( STUC, v3( x0, y0, -.2f ), v3( x1, y1, .62f ) ); Use( "terra" ); Box( PAVER, v3( x0 - .05f, y0 - .05f, .62f ), v3( x1 + .05f, y1 + .05f, .69f ) ); } Use( "tileblue" ); Deck( TILEW, 13, 6.4f, 21, 10.2f, .15f, true ); foreach ( var (a, t, l) in new[] { (v3( 13, 10.2f, .15f ), Xp, 8f), (v3( 21, 6.4f, .15f ), Xm, 8f), (v3( 13, 6.4f, .15f ), Yp, 3.8f), (v3( 21, 10.2f, .15f ), Ym, 3.8f) } ) Skin( TILEW, a, t, l, .6f ); Use( "water" ); Deck( GLASS, 13, 6.4f, 21, 10.2f, .53f, true );
	foreach ( float x in new[] { 13.5f, 15.5f, 18.5f, 20.5f } ) Lounger( x, 4.75f, .1f ); Parasol( 14.5f, 4.8f, .1f, "sand" ); Parasol( 19.5f, 4.8f, .1f, "sand" ); Well( 11.7f, 11.8f, .1f ); Well( 22.3f, 11.8f, .1f ); foreach ( var (x, y) in new[] { (17f, 12f), (11.4f, 4.6f), (22.6f, 4.6f) } ) Agave( x, y, .1f, .6f );
	Use( "white" ); Box( PAINTW, v3( 13.2f, 15.1f, 5.52f ), v3( 20.8f, 15.16f, 6.72f ) ); Letters( "SANDPIPER", v3( 17, 15.05f, 6.12f ), Xp, .95f, "neonp", NEON, .08f ); Use( "steel" ); foreach ( float x in new[] { 14.4f, 17, 19.6f } ) T( STEELP, v3( x, 15.2f, 5.4f ), v3( x, 15.2f, 6.7f ), .05f, .05f, false ); Letters( "MOTEL", v3( 3.5f, -.05f, 6.25f ), Xp, .5f, "neont", NEON, .055f ); Letters( "MOTEL", v3( 30.5f, -.05f, 6.25f ), Xp, .5f, "neont", NEON, .055f );
	Letters( "SANDPIPER MOTEL", v3( 17, 24.04f, 4.65f ), Xm, .72f, "inkt", PAINTW, .11f, null, .06f );
	// car court towards Surfside Drive and the road sign
	Sub( v3( 222, -906, SZ ) ); Pav( 0, 0, 34, 1.5f, .14f - UP, null, false, 2.6f ); Use( "asph" ); Pr( ASPH, v3( .2f, 1.5f, -.02f ), v3( 33.8f, 1.5f, -.02f ), v3( 33.8f, 11.6f, .1f ), v3( .2f, 11.6f, .1f ), .5f ); Use( "kerbp" ); foreach ( var (x0, x1) in new[] { (0f, 14f), (21, 34) } ) Box( PALE, v3( x0, 11.6f, -.3f ), v3( x1, 11.9f, .14f ) ); Pav( 14, 11.6f, 21, 11.9f, .1f, .14f, false, 3.5f ); Use( "kerbp" ); foreach ( float x in new[] { 0f, 33.8f } ) Box( PALE, v3( x, 1.5f, -.4f ), v3( x + .2f, 11.6f, .2f ) );
	Use( "mark" ); for ( int i = 0; i <= 12; i++ ) { if ( i is 5 or 6 or 7 ) continue; float x = 1 + i * 2.66f; Quad( PLAST, v3( x - .05f, 1.7f, .004f ), v3( x + .05f, 1.7f, .004f ), v3( x + .05f, 6.4f, .06f ), v3( x - .05f, 6.4f, .06f ) ); }
	Parked( "vista_car", 26.3f, 4, .02f, -90, new Color( .7f, .36f, .3f ), new( 4.8f, 1.8f, 1.1f ) ); Use( "turq" ); Box( STUC, v3( 12.4f, 10.5f, -.2f ), v3( 13, 11.5f, 6 ) ); for ( int i = 0; i < 5; i++ ) foreach ( var (y, t) in new[] { (10.45f, Xp), (11.55f, Xm) } ) Letters( "MOTEL"[i].ToString(), v3( 12.7f, y, 5.5f - i * .62f ), t, .48f, "neony", NEON, .05f ); Lease( 24.5f, 10.6f, Xm, "ROOMS" ); Done();
}
Hall(); Cafe(); TacoSurf(); Motel();

// ======== Palm Avenue shops, 24 x 10 m, front to the east: three shops, three flats above, reached from a gallery over the yard
void Shops()
{
	if ( !Part( "Palm Avenue Shops", v3( 167.3f, -877, SZ ), 90 ) ) return; lights = SHOPL;
	const float SW = 24, SD = 10, FF = .14f, C1 = 3.2f, F2 = 3.5f, C2 = 6.1f, RF = 6.35f, TOP = 7.1f, W = WT; var F = v3( 0, 0 ); var R = v3( SW, 0 ); var K = v3( SW, SD ); var L = v3( 0, SD ); string[] sk = { "stucco", "coral", "seaf" }; Color[] dc = { tq, butterd, corald };
	for ( int i = 0; i < 3; i++ )
	{
		float s = i * 8, r = 24 - s; Look( "whitef", sk[i] ); Win( F, Xp, s + .6f, FF + .45f, 3.4f, 2.2f, W, "trim", PAINTW, true, 3 ); Dr( F, Xp, s + 4.5f, 1.2f, FF, W, "wooden_door_01a", false, 95, dc[i] ); Win( F, Xp, s + 6.2f, FF + .45f, 1.3f, 2.2f, W ); Look( "whitef", sk[i], 0, true ); Win( F, Xp, s + 1, F2 + .75f, 1.6f, 1.4f, W ); Win( F, Xp, s + 5.4f, F2 + .75f, 1.6f, 1.4f, W );
		Look( "whitef", sk[i] ); Dr( K, Xm, r - 2.4f, 1.1f, FF, W ); Dr( K, Xm, r - 5.4f, 1.06f, F2, W, "wooden_door_01a", false, 93, dc[i] ); Win( K, Xm, r - 7.5f, F2 + .9f, 1.3f, 1.2f, W ); Win( K, Xm, r - 6.6f, FF + 1.3f, 1.4f, .9f, W ); Gap( v3( 0, 5.6f ), Xp, s + 2.6f, 1.2f, F2, 2.3f, .12f );
	}
	Look( "whitef", "stucco" ); foreach ( float s in new[] { 2f, 6.6f } ) { Win( R, Yp, s, F2 + .75f, 1.3f, 1.4f, W ); Win( L, Ym, s, F2 + .75f, 1.3f, 1.4f, W ); }
	for ( int i = 0; i < 3; i++ ) { Use( sk[i] ); Skin( STUC, v3( i * 8, 0, -.3f ), Xp, 8, TOP ); } Use( "stucco" ); Skin( STUC, R.WithZ( -.3f ), Yp, SD, TOP ); Skin( STUC, K.WithZ( -.3f ), Xm, SW, TOP ); Skin( STUC, L.WithZ( -.3f ), Ym, SD, TOP ); Flat( "stucco", STUC, SW, SD, TOP, RF ); Plinth( "lava", LAVA, -.3f, .5f, (R, Yp, SD), (L, Ym, SD) );
	Mission( 12, 3.9f, TOP + .1f, 9.4f, -.001f, .34f, "coral" ); Use( "stucco" ); Box( STUC, v3( 1.4f, 0, TOP + .1f ), v3( 6.6f, .34f, TOP + .8f ) ); Use( "white" ); Box( PAINTW, v3( 1.3f, -.06f, TOP + .8f ), v3( 6.7f, .4f, TOP + .92f ) ); Use( "clay" ); Roof( CLAY, new[] { v3( 16.1f, -.75f, 6.45f ), v3( 24.2f, -.75f, 6.45f ), v3( 24.2f, -.01f, 6.95f ), v3( 16.1f, -.01f, 6.95f ) }, Xp, .08f );
	Awning( .4f, 5.9f, 3.3f, 1.2f, "turq", "white", 10 ); Awning( 8.4f, 15.6f, 3.3f, 1.2f, "lemon", "white", 12 ); Awning( 16.4f, 23.6f, 3.3f, 1.2f, "coral", "white", 12 ); Letters( "BIKE SHOP", v3( 4, -.04f, 3.62f ), Xp, .42f, "inkt", PAINTW, .07f, null, .05f ); Letters( "ISLAND GROCERY", v3( 12, -.04f, 3.62f ), Xp, .42f, "inkw", PAINTW, .07f, null, .05f ); Letters( "SHOP FOR LEASE", v3( 20, -.04f, 3.62f ), Xp, .36f, "inkn", PAINTW, .055f, null, .05f );
	// balcony of the middle flat
	Use( "timberd" ); Box( WOOD, v3( 9.4f, -.95f, F2 + .5f ), v3( 14.8f, -.002f, F2 + .58f ) ); foreach ( float x in new[] { 9.6f, 12.1f, 14.6f } ) T( DARK, v3( x, 0, F2 + .1f ), v3( x, -.9f, F2 + .46f ), .09f, .1f ); for ( int i = 0; i < 3; i++ ) { KitPut( "planter_trough", Wd( v3( 10.4f + i * 1.7f, -.5f, F2 + .58f ) ), turn, part, i == 1 ? "white" : "default" ); }
	for ( int i = 0; i < 3; i++ ) { float a = i == 0 ? .2f : i * 8 + .05f, b = i == 2 ? 23.8f : i * 8 + 7.95f; Rm( a, .2f, b, 9.8f, FF, C1, i == 0 ? "white" : i == 1 ? "cream" : "paper", i == 0 ? CONC : TILEB ); Rm( a, .2f, b, 5.6f, F2, C2, i == 1 ? "seaf" : "paper", FLOORK ); Rm( a, 5.72f, b, 9.8f, F2, C2, "white", FLOORK ); Panel( i * 8 + 4, 3, C1 ); Panel( i * 8 + 4, 7, C1 ); lights = ROOML; Panel( i * 8 + 4, 3, C2 ); Panel( i * 8 + 4, 7.8f, C2 ); lights = SHOPL; }
	Glow( 6, 5, 3.3f, 13, 1.6f ); Glow( 18, 5, 3.3f, 13, 1.6f );
	// gallery and stair at the back
	Use( "lanai" ); Box( WOOD, v3( 0, 10.001f, F2 - .17f ), v3( 24, 11.4f, F2 ) ); Box( WOOD, v3( 7.05f, 11.4f, F2 - .17f ), v3( 8.4f, 12.7f, F2 ) ); Use( "white" ); foreach ( float x in new[] { .1f, 4.6f, 9.2f, 14, 19, 23.9f } ) { B( PAINTW, x - .06f, 11.28f, -.4f, x + .06f, 11.4f, 6.1f ); } foreach ( float y in new[] { 11.46f, 12.64f } ) B( PAINTW, 8.3f, y - .05f, -.4f, 8.4f, y + .05f, F2 - .17f ); Use( "tinroof" ); Roof( RIB, new[] { v3( 24.2f, 11.8f, 6.12f ), v3( -.2f, 11.8f, 6.12f ), v3( -.2f, 10.01f, 6.45f ), v3( 24.2f, 10.01f, 6.45f ) }, Xp, .07f );
	float gz = F2; void Gd( float x0, float y0, float x1, float y1 ) => Guard( v3( x0, y0, gz ), v3( x1, y1, gz ), .33f, STEELP, "lampw" ); Gd( .06f, 11.34f, 7.05f, 11.34f ); Gd( 8.4f, 11.34f, 23.94f, 11.34f ); Gd( .06f, 10.05f, .06f, 11.34f ); Gd( 23.94f, 10.05f, 23.94f, 11.34f ); Gd( 8.36f, 11.4f, 8.36f, 12.64f ); Gd( 7.1f, 12.64f, 8.36f, 12.64f ); Flight( v3( 2.01f, 0, .04f ), Xp, 11.48f, 12.6f, (F2 - .04f) / 19, .28f, 19, false ); foreach ( float y in new[] { 11.45f, 12.63f } ) SlopeRail( v3( 2.01f, y, .04f ), v3( 7.05f, y, F2 - .17f ) );
	// bike shop: cruisers, bench; grocery: shelves, fridge, counter; one flat lived in
	Cruiser( 1.3f, 2.4f ); Cruiser( 2.2f, 2.5f ); Cruiser( 3.1f, 2.4f ); Counter( v3( 2, 6.4f ), Xp, 2.8f, .6f, .95f, "navy", POLISH, FF, .9f ); Kt( "cabinet_tools cabinet_tools:navy", .7f, 8.6f, FF, 90, 60 ); Kt( "cash_register cash_register:white cash_register:grey", 4.2f, 6.7f, FF + .95f, 180, 30, false ); Rack( 9.4f, 11.8f, 4.4f, true, 1.5f, FF ); Rack( 9.4f, 11.8f, 7, true, 1.5f, FF ); Kt( "fridge_retro:red", 15.58f, 6.2f, FF, -90 ); Pl( "chestfreezer", 15.2f, 8.4f, FF, 180 ); Counter( v3( 14.6f, 4.6f ), Ym, 2.2f, .6f, 1, "coral", "wood_trim_03", FF, .75f ); Kt( "cash_register cash_register:white cash_register:grey", 14.9f, 3.3f, FF + 1, 270, 30, false );
	Sofa( 8.55f, 3, F2, 90 ); Kt( "table_coffee_plank:grey", 9.9f, 3, F2, 90 ); Table4( 13.6f, 1.6f, F2, "default" ); KitchenRun( 9.2f, 9.8f, 2, F2 ); Done();
	
}
// ======== Low Tide gas station on the corner of Palm Avenue and Surfside Drive
void Gas()
{
	if ( !Part( "Low Tide Gas", v3( 185.5f, -865.5f, SZ ) ) ) return; lights = SHOPL; const float GW = 13, GD = 7.5f, FF = .14f, C = 3, TOP = 4.1f, W = WT; var F = v3( 0, 0 ); var R = v3( GW, 0 ); var K = v3( GW, GD ); var L = v3( 0, GD ); Look( "whitef", "stucco" );
	Dr( F, Xp, 2.2f, 1.2f, FF, W, "wooden_door_01a", false, 95, tq ); Win( F, Xp, .4f, FF + .45f, 1.4f, 2.1f, W ); Win( F, Xp, 3.8f, FF + .45f, 3.2f, 2.1f, W, "trim", PAINTW, true, 3 ); Gap( F, Xp, 8.5f, 3.6f, FF, 2.75f, W ); Win( L, Ym, 3, 1.1f, 2.4f, 1.4f, W, "trim", PAINTW, true, 3 ); Win( R, Yp, 3, 1.6f, 2, .9f, W ); Dr( K, Xm, 7.4f, 1.1f, FF, W ); Dr( v3( 7.66f, 0 ), Yp, 4.6f, 1.06f, FF, .12f );
	Shell( "stucco", STUC, GW, GD, TOP ); Flat( "stucco", STUC, GW, GD, TOP, 3.4f ); foreach ( var (st, z) in new[] { ("turq", 3.35f), ("coral", 3.6f) } ) { Use( st ); foreach ( var (a, t, l) in Sides( GW, GD ) ) Bx( a, t, PAINTW, -.03f, l + .03f, z, z + .16f, 0, .03f ); } Plinth( "turq", TILEW, -.3f, .55f, Sides( GW, GD ) ); Letters( "SNACKS   ICE   BAIT", v3( 4.2f, -.05f, 3.05f ), Xp, .28f, "inkt", PAINTW, .045f, null, .03f ); Letters( "GARAGE", v3( 10.3f, -.05f, 3.15f ), Xp, .28f, "inkt", PAINTW, .045f, null, .03f );
	Rm( W, W, 7.54f, GD - W, FF, C, "white", TILEB ); Rm( 7.66f, W, GW - W, GD - W, FF, C, "white", CONC ); Panel( 3.6f, 3.6f, C ); Panel( 10.3f, 3.6f, C ); Glow( 6, -3, 4.1f, 13, 1.6f, true ); Counter( v3( .9f, 5.4f ), Xp, 3, .6f, 1.05f, "turq", POLISH, FF, .8f ); Kt( "cash_register cash_register:white cash_register:grey", 3.3f, 5.7f, FF + 1.05f, 180, 30, false ); Rack( 4.6f, 6.8f, 2.6f, true, 1.5f, FF ); Kt( "fridge_retro:cream fridge_retro:white", .57f, 1.5f, FF, 90 ); Kt( "cabinet_tools cabinet_tools:navy", 12.3f, 6, FF, 270, 60 );
	// canopy, two pump islands
	const float cz = 4.9f; Use( "white" ); Box( PAINTW, v3( 1, -11.6f, cz ), v3( 13, -3.6f, cz + .55f ) ); Use( "bitumen" ); Deck( BITU, 1.1f, -11.5f, 12.9f, -3.7f, cz + .555f, true ); foreach ( var (st, z) in new[] { ("turq", cz + .1f), ("coral", cz + .32f) } ) { Use( st ); foreach ( var (a, t, l) in new[] { (v3( 1, -11.6f ), Xp, 12f), (v3( 13, -11.6f ), Yp, 8f), (v3( 13, -3.6f ), Xm, 12f), (v3( 1, -3.6f ), Ym, 8f) } ) Bx( a, t, PAINTW, 0, l, z, z + .14f, 0, .03f ); } Letters( "LOW TIDE GAS", v3( 7, -11.66f, cz + .95f ), Xp, .62f, "neonp", NEON, .065f ); foreach ( float x in new[] { 2.3f, 7f, 11.7f } ) Panel( x, -7.6f, cz );
	foreach ( float x in new[] { 4f, 9f } ) { Use( "kerbp" ); Box( PALE, v3( x - .55f, -9.8f, 0 ), v3( x + .55f, -5.4f, .28f ) ); Use( "lampw" ); foreach ( float y in new[] { -9.3f, -5.9f } ) Rod( STEELP, v3( x, y, .2f ), v3( x, y, cz ), .11f, 10 ); KitPut( "pump_fuel_old", Wd( new Vector3( x, -7.6f, .28f ) ), (x < 5 ? -90 : 90) + turn, part, x < 5 ? null : "turq" ); }
	// forecourt of pale concrete, price sign on the corner, planting towards the main road
	Sub( v3( 0, 0, SZ ) ); Pav( 182.5f, -881.9f, 204.4f, -865.5f, .14f, null, false, 4.1f, "slab", .55f ); Pav( 182.5f, -865.5f, 185.5f, -856.5f, .14f, null, false, 3 ); Pav( 198.5f, -865.5f, 204.4f, -856.5f, .14f, null, false, 3 ); Pav( 185.5f, -858, 198.5f, -856.5f, .14f, null, false, 2.6f );
	Use( "lava" ); Box( LAVA, v3( 183, -881.4f, -.1f ), v3( 184.6f, -880.2f, .8f ) ); Use( "white" ); Box( PAINTW, v3( 183.6f, -881.2f, .8f ), v3( 184, -880.4f, 5.2f ) ); Use( "turq" ); Box( PAINTW, v3( 182.9f, -881.26f, 3.2f ), v3( 184.7f, -880.34f, 5.1f ) ); foreach ( var (y, t) in new[] { (-881.28f, Xp), (-880.32f, Xm) } ) { Letters( "GAS", v3( 183.8f, y, 4.7f ), t, .5f, "inkw", PAINTW, .075f, null, .03f ); Letters( "REG 3 49", v3( 183.8f, y, 4.05f ), t, .24f, "inkw", PAINTW, .036f, null, .03f ); Letters( "PLUS 3 79", v3( 183.8f, y, 3.6f ), t, .24f, "inkw", PAINTW, .036f, null, .03f ); } Bin( 193.2f, -866, .14f ); Done();
}
Shops(); Gas();

// ======== Bungalows, 8 x 9.5 m. kind 0 plantation with a lanai, 1 stucco craftsman with a low gable, 2 Spanish with an arched porch. The driveway and carport lie at local x 8.8..12.
void Bungalow( Vector3 at, float yaw, int kind, string wall, Color paint, bool lived )
{
	Sub( at, yaw ); lights = HOMEL; const float BW = 8, BD = 9.5f, FF = .14f, C = 2.9f, EV = 3.2f, W = WT, PT = .4f; var F = v3( 0, 0 ); var R = v3( BW, 0 ); var K = v3( BW, BD ); var L = v3( 0, BD ); if ( kind == 0 ) Look( "whitef", "white", 0, false, true ); else Look( kind == 1 ? "whitef" : "timberd", "white", 0, true );
	Dr( F, Xp, 3.5f, 1.06f, FF, W, "wooden_door_01a", false, 95, paint ); Win( F, Xp, .8f, .85f, 1.9f, 1.55f, W, "trim", PAINTW, true, 3 ); Win( F, Xp, 5.4f, .85f, 1.7f, 1.55f, W ); Win( L, Ym, 2.2f, 1.1f, 1.2f, 1.2f, W ); Win( L, Ym, 6.4f, 1, 1.2f, 1.4f, W ); Win( R, Yp, 1.6f, 1, 1.2f, 1.4f, W ); Win( R, Yp, 5.4f, 1.6f, .6f, .7f, W ); Win( K, Xm, 1, 1, 1.2f, 1.3f, W ); Win( K, Xm, 4.9f, 1.15f, 1.2f, 1.05f, W ); Dr( K, Xm, 6.5f, 1.06f, FF, W ); Gap( v3( 0, 5 ), Xp, 1.4f, 1.5f, FF, 2.35f, .12f ); foreach ( float y in new[] { 2.9f, 5.24f, 7.2f } ) Dr( v3( 5.02f, 0 ), Yp, y, 1.02f, FF, .12f, null );
	if ( kind == 0 ) { Use( wall ); foreach ( var (a, t, l) in Sides( BW, BD ) ) Clap( PAINTW, a, t, .6f, EV - .02f, Full( l ), t == Xp ? .28f : .45f ); foreach ( var (cx, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (BW, 0, 1, -1), (0, BD, -1, 1), (BW, BD, 1, 1) } ) Corner( PAINTW, cx, y, sx, sy, .6f, EV ); Plinth( "lava", LAVA, -.3f, .62f, Sides( BW, BD ) ); HipD( -.03f, BW + .03f, -.03f, BD + .03f, EV + .02f, .62f, 1.6f, .7f, .36f, "tinroof", RIB ); foreach ( float q in new[] { -.4f, 2.95f, 5.1f, 8.4f } ) Carved( q, -1.35f, .1f, 2.72f, .095f ); Use( "white" ); B( PAINTW, -.6f, -1.42f, 2.7f, 8.6f, -1.28f, 2.84f ); }
	else if ( kind == 1 ) { Shell( wall, STUC, BW, BD, EV ); Use( wall ); foreach ( var (y, k) in new[] { (0f, false), (BD, true) } ) { var f = new[] { v3( 0, y, EV ), v3( BW, y, EV ), v3( 4, y, EV + 4 * PT - .06f ) }; if ( k ) Array.Reverse( f ); Face( STUC, f ); } Gable( PAVER, 0, BW, -1.55f, BD + .5f, EV, PT, .7f, "shake" ); foreach ( float q in new[] { .1f, 2.9f, 5.2f, 7.9f } ) { Use( "sand" ); Box( STUC, v3( q - .24f, -1.55f, -.2f ), v3( q + .24f, -1.07f, .95f ) ); Use( "white" ); T( PAINTW, v3( q, -1.31f, .95f ), v3( q, -1.31f, EV - .12f ), .22f, .22f ); } Use( "white" ); B( PAINTW, -.2f, -1.4f, EV - .2f, 8.2f, -1.22f, EV - .02f ); }
	else { Shell( wall, STUC, BW, BD, EV ); RoofX( 0, BW, BD, EV, .32f, .45f, .3f, wall, STUC, "clay", CLAY ); ArcWall( v3( .2f, -1.6f ), Xp, 7.6f, -.3f, 2.9f, .28f, wall, true, (.4f, 2.4f, .7f, 2.45f, .7f), (2.9f, 4.7f, -.3f, 2.5f, .8f), (5.2f, 7.2f, .7f, 2.45f, .7f) ); Use( "clay" ); Roof( CLAY, new[] { v3( 0, -1.8f, 2.76f ), v3( 8, -1.8f, 2.76f ), v3( 8, -.01f, 3.12f ), v3( 0, -.01f, 3.12f ) }, Xp, .08f ); Use( "lanai" ); foreach ( float q in new[] { .3f, 7.7f } ) T( WOOD, v3( q, -1.4f, 2.68f ), v3( q, 0, 2.68f ), .12f, .14f ); }
	Rm( W, W, 4.9f, 5, FF, C, "cream", FLOORW ); Rm( W, 5.12f, 4.9f, BD - W, FF, C, "white", TILEB ); Rm( 5.02f, W, BW - W, 4.5f, FF, C, "blue", FLOORK ); Rm( 5.02f, 4.62f, BW - W, 6.5f, FF, C, "white", TILEB, CEILM, 1.2f, TILEW ); Rm( 5.02f, 6.62f, BW - W, BD - W, FF, C, "paper", FLOORK ); foreach ( var (px, y) in new[] { (2.5f, 2.6f), (2.5f, 7f), (6.4f, 2.4f) } ) Panel( px, y, C );
	KitchenRun( 2, BD - W, 2.05f, FF ); Kt( "toilet_close toilet_close:oak toilet_close:dark", 7.79f, 5, FF, -90 ); Kt( "basin_cabinet:white basin_pedestal basin_cabinet", 7.1f, 6.49f, FF ); Kt( "mirror_round:oak mirror_plain:white mirror_arch:white", 7.1f, 6.49f, FF ); if ( lived ) { Sofa( .68f, 2.6f, FF, 90 ); Kt( "table_coffee_plank:blue table_coffee_plank", 2, 2.6f, FF, 90 ); Bed( 6.68f, 1.5f, FF, -90 ); }
	// lanai floor, path, driveway, carport on posts, board against the wall
	Planks( -.5f, -1.75f, 8.5f, -.001f, .138f ); Pav( 3.3f, -3.4f, 4.8f, -1.76f, .14f, null, false, 1.5f ); foreach ( float x in new[] { 9f, 10.7f } ) Pav( x, -3.4f, x + 1, 7, .12f, null, false, 2.6f ); Use( "white" ); foreach ( float x in new[] { 8.85f, 11.75f } ) foreach ( float y in new[] { 1.5f, 6.8f } ) B( PAINTW, x - .06f, y - .06f, -.3f, x + .06f, y + .06f, 2.5f ); foreach ( float x in new[] { 8.85f, 11.75f } ) B( PAINTW, x - .06f, 1, 2.5f, x + .06f, 7.3f, 2.68f ); for ( int i = 0; i < 6; i++ ) B( PAINTW, 8.75f, 1.2f + i * 1.16f, 2.68f, 11.85f, 1.28f + i * 1.16f, 2.8f ); Use( kind == 0 ? "tinroof" : "bitumen" ); Box( kind == 0 ? RIB : BITU, v3( 8.75f, .95f, 2.8f ), v3( 11.85f, 7.35f, 2.88f ) );
	Surfboard( kind == 1 ? 2.3f + 5.2f : 7.6f, -.42f, FF, 2.15f, kind == 0 ? "coral" : kind == 1 ? "lemon" : "turq", .34f ); Shower( 9.2f, 8.6f, 90, .06f ); Kt( "mailbox_gable:foam mailbox_arched:sky mailbox_square:white mailbox_gable:sand mailbox_arched:white", 5.2f, -3.05f, .06f ); Kt( "chair_adirondack:turq chair_adirondack:coral chair_adirondack chair_rope_round:white chair_adirondack:butter", 1.5f, -.85f, FF, Rr( -16, 16 ) );
}
void Yards( float x0, float x1, float yf, float yb ) { float lo = MathF.Min( yf, yb ), hi = MathF.Max( yf, yb ); SandYard( x0, lo, x1, hi ); }
if ( Part( "Bungalows South", v3( 0, 0, SZ ) ) )
{
	// front to the street (north): yaw 180, local x runs west
	var hs = new[] { (195.9f, 2, "stucco", tq, false), (208.1f, 0, "seaf", corald, true), (220.3f, 1, "lemonw", navyd, false) }; foreach ( var (x, k, w, c, l) in hs ) Bungalow( v3( x, -897.6f, SZ ), 180, k, w, c, l ); Sub( v3( 0, 0, SZ ) );
	Yards( 183.7f, 220.6f, -894.1f, -911.6f ); Use( "sandy" ); foreach ( float x in new[] { 196, 208.2f } ) { Picket( v3( x, -911.3f, .06f ), v3( x, -907.3f, .06f ) ); } foreach ( var (a, b) in new[] { (187.3f, 190.9f), (192.8f, 195.8f), (199.5f, 203.1f), (205f, 208f), (211.7f, 215.3f), (217.2f, 220.4f) } ) Picket( v3( a, -894.35f, .06f ), v3( b, -894.35f, .06f ) ); foreach ( var (a, b) in new[] { (183.9f, 194.1f), (195.7f, 206.3f), (207.9f, 218.5f) } ) Picket( v3( a, -911.45f, .06f ), v3( b, -911.45f, .06f ) );
	Glow( 200.5f, -902.4f, 2.6f, 16, 1.6f ); foreach ( var (x, y) in new[] { (189.4f, -896f), (201.8f, -896.2f), (214f, -896f), (186f, -909.6f), (206f, -909.8f), (218.6f, -909.4f) } ) Agave( x, y, .06f, Rr( .45f, .75f ) );
	// clothes line in the middle yard
	Kt( "clothes_line:green", 201, -909.7f, -.02f );
	Done();
}
if ( Part( "Bungalows North", v3( 0, 0, SZ ) ) )
{
	foreach ( var (x, k, w, c, l) in new[] { (205f, 1, "coral", whited, false), (239.2f, 0, "skyb", butterd, true) } ) Bungalow( v3( x, -878.4f, SZ ), 0, k, w, c, l ); Sub( v3( 0, 0, SZ ) ); Yards( 204.5f, 217.3f, -881.9f, -863 ); Yards( 238.7f, 251.5f, -881.9f, -863 );
	foreach ( var (a, b) in new[] { (204.7f, 208f), (210.2f, 213.7f), (238.9f, 242.2f), (244.4f, 247.9f) } ) Picket( v3( a, -881.65f, .06f ), v3( b, -881.65f, .06f ) ); foreach ( var (a, b) in new[] { (204.7f, 217.1f), (238.9f, 251.3f) } ) Picket( v3( a, -863.2f, .06f ), v3( b, -863.2f, .06f ) ); Picket( v3( 204.7f, -881.6f, .06f ), v3( 204.7f, -863.3f, .06f ) );
	Glow( 209, -873, 2.6f, 9, 1.4f ); Glow( 243.2f, -873, 2.6f, 9, 1.4f ); foreach ( var (x, y) in new[] { (206.4f, -880.2f), (212.4f, -880.2f), (240.6f, -881.1f), (246.6f, -880.2f), (206f, -865f), (249.8f, -865f) } ) Agave( x, y, .06f, Rr( .45f, .75f ) ); Picnic( 210, -865.6f, .06f ); Picnic( 244, -865.6f, .06f ); Parked( "vista_pickup", 249.5f, -874.6f, .13f, 90, new Color( .3f, .5f, .56f ), new( 5.4f, 2, 1.3f ) );
	// two lots: flat sand, rope fence on three sides, open to the sidewalk, driveway over the kerb
	int no = 1; foreach ( var (x0, x1, y1) in new[] { (217.4f, 238.6f, -859.8f), (251.6f, 272.2f, -861f) } ) { SandYard( x0, -881.9f, x1, y1 ); Ropes( v3( x0 + .1f, -881.5f, .06f ), v3( x0 + .1f, y1 + .1f, .06f ), 2.4f ); Ropes( v3( x0 + .1f, y1 + .1f, .06f ), v3( x1 - .1f, y1 + .1f, .06f ), 2.4f ); Ropes( v3( x1 - .1f, y1 + .1f, .06f ), v3( x1 - .1f, no == 1 ? -881.5f : -879, .06f ), 2.4f ); Lease( x0 + 2, -881.2f, Xp, "LOT " + no ); no++; }
	Done();
}

// ======== Skate plaza by the marina, service yard behind the shops, dune garden between the turning circle and the walk
if ( Part( "Yards and Gardens", v3( 0, 0, SZ ) ) )
{
	const float Z = .04f; Pav( 129.8f, -878.8f, 149.4f, -851.6f, Z, null, false, 4.9f, "skate" );
	void Quarter( float x0, float x1, float y, int k, float h )
	{	// ramp rising along k*y from y; platform behind
		const int N = 7; const float R = 2.6f; float run = MathF.Sqrt( 2 * R * h - h * h ); (float d, float z) Q( int i ) { float d = run * i / N; return (d, R - MathF.Sqrt( R * R - d * d )); } void Fc( string m, params Vector3[] f ) { if ( k < 0 ) Array.Reverse( f ); Face( m, f ); }
		for ( int i = 0; i < N; i++ ) { var a = Q( i ); var b = Q( i + 1 ); float ya = y + k * a.d, yb = y + k * b.d; Use( "ramp" ); Fc( PLAST, v3( x0, ya, Z + a.z + .012f ), v3( x1, ya, Z + a.z + .012f ), v3( x1, yb, Z + b.z + .012f ), v3( x0, yb, Z + b.z + .012f ) ); Use( "turq" ); Fc( PLAST, v3( x1, ya, Z - .1f ), v3( x1, yb, Z - .1f ), v3( x1, yb, Z + b.z + .012f ), v3( x1, ya, Z + a.z + .012f ) ); Fc( PLAST, v3( x0, yb, Z - .1f ), v3( x0, ya, Z - .1f ), v3( x0, ya, Z + a.z + .012f ), v3( x0, yb, Z + b.z + .012f ) ); }
		float y1 = y + k * run, y2 = y1 + k * 1.3f; Use( "turq" ); Box( PLAST, v3( x0, MathF.Min( y1, y2 ), Z - .1f ), v3( x1, MathF.Max( y1, y2 ), Z + h ) ); Use( "chrome" ); Rod( STEELP, v3( x0, y1, Z + h ), v3( x1, y1, Z + h ), .035f, 8 ); float yr = y2 - k * .06f; Guard( v3( x0 + .05f, yr, Z + h ), v3( x1 - .05f, yr, Z + h ), .5f, STEELP, "lampw" );
	}
	Quarter( 131.4f, 146.6f, -856.4f, 1, 1.35f ); Quarter( 131.4f, 139.4f, -873.8f, -1, 1.1f );
	Use( "ramp" ); { const float x0 = 134.6f, x1 = 138.2f, y0 = -867.6f, y1 = -866, y2 = -863.8f, y3 = -862.2f, h = .62f; Quad( PLAST, v3( x0, y0, Z ), v3( x1, y0, Z ), v3( x1, y1, Z + h ), v3( x0, y1, Z + h ) ); Quad( PLAST, v3( x0, y1, Z + h ), v3( x1, y1, Z + h ), v3( x1, y2, Z + h ), v3( x0, y2, Z + h ) ); Quad( PLAST, v3( x0, y2, Z + h ), v3( x1, y2, Z + h ), v3( x1, y3, Z ), v3( x0, y3, Z ) ); Use( "coral" ); Face( PLAST, new[] { v3( x1, y0, Z ), v3( x1, y3, Z ), v3( x1, y2, Z + h ), v3( x1, y1, Z + h ) } ); Face( PLAST, new[] { v3( x0, y3, Z ), v3( x0, y0, Z ), v3( x0, y1, Z + h ), v3( x0, y2, Z + h ) } ); }
	Use( "chrome" ); Rod( STEELP, v3( 142.4f, -868.4f, Z + .42f ), v3( 142.4f, -861.8f, Z + .42f ), .035f, 8 ); foreach ( float y in new[] { -868f, -865.1f, -862.2f } ) Rod( STEELP, v3( 142.4f, y, Z - .1f ), v3( 142.4f, y, Z + .42f ), .03f, 6 ); Use( "stucco" ); Box( STUC, v3( 145.4f, -870.6f, Z - .1f ), v3( 146.1f, -861, Z + .45f ) ); Use( "chrome" ); B( STEELP, 145.36f, -870.64f, Z + .4f, 145.42f, -860.96f, Z + .46f );
	Use( "stucco" ); Box( STUC, v3( 129.8f, -851.6f, -.2f ), v3( 149.4f, -851.3f, 1.5f ) ); Mural( v3( 129.8f, -851.6f ), Xp, .2f, 19.4f, .06f, 1.48f ); Bench( 148.6f, -866, Z, 270 ); Bench( 148.6f, -861, Z, 270 ); Bin( 148.6f, -863.5f, Z ); foreach ( float y in new[] { -873f, -857.6f } ) Well( 148.2f, y, Z, .7f ); Ropes( v3( 129.65f, -878.4f, -.1f ), v3( 129.65f, -866, -.1f ), 2.4f ); Ropes( v3( 129.65f, -862, -.1f ), v3( 129.65f, -852, -.1f ), 2.4f );
	// service yard: bins behind a board screen, meters, crates of the grocery; a lane to the car park
	Pav( 149.4f, -878.8f, 157.3f, -851.6f, Z, null, false, 2.7f ); Pav( 157.3f, -878.8f, 167.3f, -877, Z, null, false, 2.5f ); Pav( 157.3f, -853, 167.3f, -851.4f, Z, null, false, 2.5f ); Use( "palet" ); foreach ( var (x0, y0, x1, y1) in new[] { (149.7f, -854.6f, 153.2f, -854.5f), (149.6f, -854.6f, 149.7f, -851.8f) } ) B( WOOD, x0, y0, 0, x1, y1, 1.5f ); foreach ( float x in new[] { 150.6f, 151.6f, 152.6f } ) Pl( "blackbin", x, -852.8f, Z, 0 ); Use( "steel" ); foreach ( float y in new[] { -872f, -871.4f, -870.8f } ) Box( STEELP, v3( 157.05f, y, 1.2f ), v3( 157.3f, y + .4f, 1.75f ) );
	Pl( "sign_stop", 167, -892.2f, .14f, 180 );
	// dune garden: pale path with ropes, sand and agaves; a bench looking at the sea
	{ var p = new[] { v3( 281, -898.2f, .14f ), v3( 279.4f, -902.6f, .1f ), v3( 277, -907.4f, 0 ), v3( 277.4f, -912.6f, -.08f ), v3( 280.6f, -917.4f, -.08f ), v3( 281, -922.6f, -.08f ), v3( 278.6f, -927.4f, -.08f ), v3( 277.6f, -932, -.08f ) }; Vector3 D( int i ) { var d = (p[Math.Min( p.Length - 1, i + 1 )] - p[Math.Max( 0, i - 1 )]).WithZ( 0 ).Normal; return v3( d.y, -d.x ) * -.95f; }
		for ( int i = 0; i + 1 < p.Length; i++ ) { Vector3 a = p[i], b = p[i + 1], l = D( i ), m = D( i + 1 ); if ( i == p.Length - 2 ) m = v3( .95f, 0 ); if ( i == 0 ) l = v3( .95f, 0 ); for ( int j = 0; j < 2; j++ ) { Vector3 c = Vector3.Lerp( a, b, j / 2f ), e = Vector3.Lerp( a, b, (j + .985f) / 2 ), q = Vector3.Lerp( l, m, j / 2f ), r = Vector3.Lerp( l, m, (j + .985f) / 2 ); Use( "slab" ); Pr( PALE, e - r, e + r, c + q, c - q, .4f ); } if ( i is > 0 and < 6 ) { Ropes( (a + l * 1.35f).WithZ( -.18f ), (b + m * 1.35f).WithZ( -.18f ), 2.6f ); if ( i is not 3 ) Ropes( (a - l * 1.35f).WithZ( -.18f ), (b - m * 1.35f).WithZ( -.18f ), 2.6f ); } } }
	foreach ( var (x, y, r) in new[] { (273f, -903f, .8f), (284.6f, -908f, .9f), (274.2f, -917f, .7f), (285.6f, -921f, .7f), (272.6f, -925.6f, .8f), (268.4f, -912f, .6f), (267.4f, -899.4f, .7f), (288f, -902.6f, .6f), (257.6f, -902f, .6f), (258.2f, -920f, .6f), (186f, -853f, .7f), (201f, -853.6f, .8f), (164f, -849.6f, .6f) } ) Agave( x, y, Ground( x, y ) - SZ, r );
	Use( "stucco" ); Box( STUC, v3( 283.2f, -913.6f, -.4f ), v3( 283.7f, -910.4f, .28f ) ); Use( "palet" ); Box( WOOD, v3( 283.1f, -913.7f, .28f ), v3( 283.8f, -910.3f, .36f ) );
	// rope fence behind the lots and the gas station, towards the main road; and beside the motel
	Ropes( v3( 184, -855, -.18f ), v3( 204, -855, -.18f ), 2.5f ); Ropes( v3( 264.5f, -930, -.2f ), v3( 264.5f, -899, -.18f ), 2.6f ); Pav( 256, -930, 260, -906, .14f - UP, null, false, 3.4f ); SandYard( 256.2f, -906, 260, -894.3f, .04f );
	Done();
}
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
string opened = SecretCuts( "Surfside" );

// ---- Settle: the last step of this script. From every sign, wall piece, ceiling lamp and standing piece it traces to the surface that carries it and sets it there,
// 1 to 2 cm in front of a wall, tight under a ceiling, on the ground. Moves are small; what finds nothing to hold on to is listed in the result. Same block in every script of this half.
List<string> Settle( GameObject under, bool dry = false, string leave = "" )
{
	var said = new List<string>(); var skipIds = leave.Split( '|', StringSplitOptions.RemoveEmptyEntries ).ToHashSet(); var lampsHere = under.GetComponentsInChildren<PointLight>( true ).ToArray(); int nText = 0, nWall = 0, nCeil = 0, nFoot = 0;
	string At( Vector3 v ) => $"{v.x / U:0.00},{v.y / U:0.00},{v.z / U:0.00}";
	SceneTraceResult Ray( Vector3 a, Vector3 b, GameObject self ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( self ).UseRenderMeshes( true ).Run();
	const string wallIds = " extinguisher_wall fire_extinguisher hand_dryer consumer_unit fire_exit_light electrical_meter electrical_industrial_panel_1 electrical_industrial_panel_2 clock_01 clock_facade trap_jaw rope_hank board_tools_shadow light_wall_swan light_wall_lantern light_wall_half light_wall_globe light_wall_picture light_wall_ship lantern_box lantern_barn lantern_cylinder whiteboard_wall whiteboard_blank board_cork board_cork_wide aircon_unit_large_wall ";
	var hungAs = new Dictionary<string, string> { ["light_tube"] = "light_tube_hung", ["light_schoolhouse"] = "light_globe", ["light_flush"] = "light_dome", ["light_flush_drum"] = "light_drum" };
	const string footIds = " satellite_dish bollard_guard bollard_steel timber_park_bench street_bin picnic_long picnic_round shower_teak lamp_globe_twin budleja lantern large_saucepan cook_set chair_log drum_steel drum_dented pallet_stack cable_reel car_door logpile_long rake_01 cardboard_carton_01 wooden_crate_02 sheet_stack scrap_block agave crate_slat tractor_wheel ";
	foreach ( var t in under.GetComponentsInChildren<TextRenderer>( true ).ToArray() )
	{
		cancellationToken.ThrowIfCancellationRequested(); var g = t.GameObject; string s = t.TextScope.Text ?? ""; if ( s.Trim().Length == 0 || skipIds.Contains( s ) ) continue; var front = g.WorldRotation.Backward; if ( MathF.Abs( front.z ) > .5f ) continue;
		var size = t.TextScope.Measure() * t.Scale * g.WorldScale.x; if ( size.x < .1f ) { said.Add( $"no size '{s}' {At( g.WorldPosition )}" ); continue; } var side = g.WorldRotation.Left; var up = g.WorldRotation.Up; float mid = t.HorizontalAlignment == TextRenderer.HAlignment.Left ? -.5f : t.HorizontalAlignment == TextRenderer.HAlignment.Right ? .5f : 0;
		(int hit, int cover, float top) Look( Vector3 o )
		{
			int hit = 0, cover = 0; float top = -99;
			for ( int i = -3; i <= 3; i++ ) for ( int j = -1; j <= 1; j++ ) { var q = o + side * size.x * (i / 6.12f + mid) + up * size.y * .294f * j; var r = Ray( q + front * .32f * U, q - front * .32f * U, g ); if ( !r.Hit || r.StartedSolid ) continue; hit++; float d = .32f - r.Distance / U; if ( d > .001f ) cover++; top = MathF.Max( top, d ); }
			return (hit, cover, top);
		}
		var p = g.WorldPosition; var a = Look( p ); if ( a.hit < 9 ) { said.Add( $"air '{s.Replace( "\n", " / " )}' {At( p )} yaw {g.WorldRotation.Yaw():0} hits {a.hit}" ); continue; }
		if ( a.cover == 0 && a.top > -.0225f || a.cover is > 0 and < 5 ) continue; var to = p;
		if ( a.cover is >= 5 and <= 8 ) foreach ( float k in new[] { .03f, -.03f, .06f, -.06f, .1f, -.1f, .14f, -.14f, .18f, -.18f } ) { var b = Look( p + up * k * U ); if ( b.hit > 14 && b.cover == 0 ) { to = p + up * k * U; a = b; break; } }
		to += front * (a.top + .012f) * U; nText++; said.Add( $"text '{s.Replace( "\n", " / " )}' {At( p )} cover {a.cover} top {a.top:0.000} -> {At( to )}" ); if ( !dry ) g.WorldPosition = to;
	}
	foreach ( var r in under.GetComponentsInChildren<ModelRenderer>( true ).Where( q => q.Model is not null && q.GetType() == typeof( ModelRenderer ) ).OrderBy( q => q.WorldPosition.z ).ToArray() )
	{
		cancellationToken.ThrowIfCancellationRequested(); var g = r.GameObject; string path = r.Model.ResourcePath ?? r.Model.Name ?? ""; string id = System.IO.Path.GetFileNameWithoutExtension( path ); bool kit = path.Contains( "ironvale_kit" ); if ( skipIds.Contains( id ) ) continue; var b = r.Model.Bounds; var x = g.WorldTransform; var c = x.PointToWorld( b.Center );
		if ( wallIds.Contains( " " + id + " " ) )
		{
			float hx = b.Size.x / 2, hy = b.Size.y / 2; var ways = kit ? new[] { (d: Vector3.Left, h: hy) } : hx < hy * .7f && id != "fire_extinguisher" ? new[] { (d: Vector3.Forward, h: hx), (d: Vector3.Backward, h: hx) } : hy < hx * .7f && id != "fire_extinguisher" ? new[] { (d: Vector3.Left, h: hy), (d: Vector3.Right, h: hy) } : new[] { (d: Vector3.Forward, h: hx), (d: Vector3.Backward, h: hx), (d: Vector3.Left, h: hy), (d: Vector3.Right, h: hy) };
			float best = 99; var go = Vector3.Zero; foreach ( var (d, h) in ways ) { var w = g.WorldRotation * d; var across = Vector3.Cross( Vector3.Up, w ).Normal * MathF.Max( 0, (MathF.Abs( d.x ) > .5f ? hy : hx) - .1f * U ) * g.WorldScale.x; foreach ( var (k, s) in new[] { (-.3f, 0f), (0f, 0f), (.3f, 0f), (0f, .9f), (0f, -.9f), (0f, .5f), (0f, -.5f), (.3f, .25f), (.3f, -.25f) } ) { var o = c + g.WorldRotation.Up * b.Size.z * k * g.WorldScale.x + across * s; var q = Ray( o, o + w * (h * g.WorldScale.x + (kit ? .9f : .45f) * U), g ); if ( q.Hit && !q.StartedSolid ) { float gap = q.Distance / U - h * g.WorldScale.x / U; if ( gap < best ) { best = gap; go = w; } } } }
			if ( best > 90 && id == "fire_exit_light" && Ray( c, c + Vector3.Up * 1.2f * U, g ) is { Hit: true, StartedSolid: false } roof ) { float gap = roof.Distance / U - b.Size.z / 2 / U; if ( gap > .02f ) { nCeil++; said.Add( $"exit sign {At( c )} to the ceiling, {gap:0.00} up" ); if ( !dry ) g.WorldPosition += Vector3.Up * (gap - .003f) * U; } }
			else if ( best > 90 ) said.Add( $"no wall {id} {At( c )} yaw {g.WorldRotation.Yaw():0}" ); else if ( best > .02f ) { nWall++; said.Add( $"wall {id} {At( c )} gap {best:0.000}" ); if ( !dry ) g.WorldPosition += go * (best - .004f) * U; }
		}
		else if ( id.StartsWith( "light_" ) && !g.Name.StartsWith( "wired" ) && b.Maxs.z < 3 && b.Mins.z < -.1f && !id.Contains( "festoon" ) && !id.Contains( "wall" ) )
		{
			var o = g.WorldPosition; float near = 99, on = 99; foreach ( var (dx, dy) in new[] { (0f, 0f), (.05f, 0f), (-.05f, 0f), (0f, .05f), (0f, -.05f) } ) { var a = o + new Vector3( dx, dy, -.04f ) * U; var q = Ray( a, a + Vector3.Up * 14 * U, g ); if ( !q.Hit || q.StartedSolid ) continue; float gap = q.Distance / U - .04f; near = MathF.Min( near, gap ); if ( dx == 0 && dy == 0 ) on = gap; }
			if ( near < .025f ) continue; if ( on > 4 || on > 1.5f && id is ("light_panel" or "light_louvre" or "light_downlight") ) { said.Add( $"no ceiling {id} {At( o )}{(on < 90 ? $" within 4 m ({on:0.0})" : "")}" ); continue; }
			float drop = -b.Mins.z / U; string to = id; float low = drop; if ( on > .6f && hungAs.TryGetValue( id, out var other ) ) id = other + "_s"; int cut = id.LastIndexOf( '_' ); if ( cut > 0 && id.Substring( cut ) is "_s" or "_m" or "_l" or "_x" ) foreach ( var k in new[] { "_s", "_m", "_l", "_x" } ) { var p = $"models/ironvale_kit/{id.Substring( 0, cut )}{k}.vmdl"; if ( Editor.AssetSystem.FindByPath( p ) is null ) continue; var m = Model.Load( p ); if ( m is null || m.IsError ) continue; float d = -m.Bounds.Mins.z / U; if ( MathF.Abs( d - drop - on ) < MathF.Abs( low - drop - on ) - .01f ) { low = d; to = id.Substring( 0, cut ) + k; } }
			float shift = on - low + drop; nCeil++; said.Add( $"ceiling {id} {At( o )} gap {on:0.00} -> {to}, body {(shift >= 0 ? "+" : "")}{shift:0.00}" ); if ( dry ) continue;
			var bottom = o + Vector3.Up * b.Mins.z; foreach ( var l in lampsHere ) { var v = l.WorldPosition - bottom; if ( v.WithZ( 0 ).Length < .3f * U && v.z > -.7f * U && v.z < (drop + .1f) * U ) l.WorldPosition += Vector3.Up * shift * U; }
			if ( !path.EndsWith( to + ".vmdl" ) ) { string mg = r.MaterialGroup; r.Model = Model.Load( $"models/ironvale_kit/{to}.vmdl" ); r.MaterialGroup = Enumerable.Range( 0, r.Model.MaterialGroupCount ).Any( i => r.Model.GetMaterialGroupName( i ) == mg ) ? mg : r.Model.GetMaterialGroupName( 0 ); if ( g.Components.Get<ModelCollider>() is { } mc ) mc.Model = r.Model; } g.WorldPosition = o + Vector3.Up * on * U;
		}
		else if ( footIds.Contains( " " + id + " " ) && g.WorldRotation.Up.z > .97f )
		{
			float gap = 99; foreach ( var (sx, sy) in new[] { (0f, 0f), (.35f, .35f), (-.35f, .35f), (.35f, -.35f), (-.35f, -.35f) } ) { var a = x.PointToWorld( new Vector3( b.Center.x + b.Size.x * sx, b.Center.y + b.Size.y * sy, b.Mins.z ) ) + Vector3.Up * .1f * U; var q = Ray( a, a - Vector3.Up * (id == "scrap_block" ? 2.1f : 1.1f) * U, g ); if ( q.Hit && !q.StartedSolid ) gap = MathF.Min( gap, q.Distance / U - .1f ); }
			if ( gap > 90 ) said.Add( $"no ground {id} {At( c )}" ); else if ( gap > .012f ) { nFoot++; said.Add( $"foot {id} {At( c )} gap {gap:0.000}" ); if ( !dry ) g.WorldPosition -= Vector3.Up * gap * U; }
		}
	}
	// an open door leaf that stands in a wall, a rail or furniture is turned back until it is free (hidden, sliding and cell doors stay as they are)
	foreach ( var d in under.GetComponentsInChildren<Sandbox.Mapping.Door>( true ).ToArray() )
	{
		var g = d.GameObject; string n = g.Name + " " + g.Parent?.Name; if ( n.Contains( "board" ) || n.Contains( "plywood" ) || n.Contains( "Dock" ) || n.Contains( "Cell" ) || n.Contains( "hidden" ) || MathF.Abs( d.TargetAngle ) < 40 ) continue; var r = g.GetComponentsInChildren<ModelRenderer>( true ).FirstOrDefault(); if ( r?.Model is null ) continue;
		var lb = r.Model.Bounds.Transform( g.WorldTransform.ToLocal( r.WorldTransform ) ); bool alongX = lb.Size.x > lb.Size.y; float lo = alongX ? lb.Mins.x : lb.Mins.y, hi = alongX ? lb.Maxs.x : lb.Maxs.y, free = MathF.Abs( lo ) > MathF.Abs( hi ) ? lo : hi, len = MathF.Abs( free ), off = alongX ? lb.Center.y : lb.Center.x; if ( len < 24 || len > 60 || lb.Size.z < 60 ) continue; var start = g.WorldRotation;
		string Stuck( float turn ) { var q = start * Rotation.FromYaw( turn ); Vector3 L( float a, float z ) => g.WorldPosition + q * ((alongX ? new Vector3( a, off, z ) : new Vector3( off, a, z )) * g.WorldScale); foreach ( float z in new[] { 5f, 20, 38, 60, 76 } ) { var h = scene.Trace.Ray( L( MathF.Sign( free ) * 8, lb.Mins.z + z ), L( MathF.Sign( free ) * (len - 1f), lb.Mins.z + z ) ).IgnoreGameObjectHierarchy( g ).Run(); if ( h.Hit ) return h.GameObject?.Name ?? "?"; } return null; }
		if ( Stuck( 0 ) is not string by ) continue; string done = "not freed"; for ( float turn = 3; turn <= 36; turn += 3 ) { float a = turn * MathF.Sign( d.TargetAngle ); if ( Stuck( a ) is not null ) continue; done = $"turned {a:0} of {d.TargetAngle:0}"; if ( !dry ) { g.WorldRotation = start * Rotation.FromYaw( a ); d.TargetAngle -= a; } break; }
		said.Add( $"door {g.Name} {At( g.WorldPosition )} stood in {by}: {done}" );
	}
	// two of the same plant grown into each other: the second goes
	var plants = new Dictionary<string, List<Vector3>>(); int twins = 0;
	foreach ( var r in under.GetComponentsInChildren<ModelRenderer>( true ).Where( q => q.Model is not null && q.GetType() == typeof( ModelRenderer ) ).ToArray() )
	{
		string id = System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ?? "" ); if ( !(id.StartsWith( "grass_" ) || id.StartsWith( "tall" ) || id.StartsWith( "beech_bush" ) || id.StartsWith( "budleja" ) || id.StartsWith( "summer_flowers" )) ) continue;
		if ( !plants.TryGetValue( id, out var own ) ) plants[id] = own = new(); if ( own.Any( q => (q - r.WorldPosition).Length < .45f * U ) ) { twins++; if ( !dry ) r.GameObject.DestroyImmediate(); } else own.Add( r.WorldPosition );
	}
	said.Insert( 0, $"Settle: {nText} signs, {nWall} wall pieces, {nCeil} ceiling lamps, {nFoot} standing pieces, {twins} twin plants{(dry ? " would be" : "")} set; {clock.Elapsed.TotalSeconds:0.0} s" ); return said;
}
var settled = Settle( root, false, "" );
return new { opened, settled, faceTotal, lampCount, doorCount, objects = root.GetAllObjects( true ).Count(), byPart = root.Children.Select( c => $"{c.Name} {c.GetAllObjects( true ).Count()}" ).ToArray(), wells, seconds = clock.Elapsed.TotalSeconds };
