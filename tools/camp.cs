// Beach Campground (root "Beach Campground"): the state-beach campground between the forest and Sable Beach. Run from tools: python sb.py cs lib.cs camp.cs
// The helpers down to the marker are a copy of those in harbour.cs. Parts are written in local metres and moved by Part( origin, yaw ); T and B are timbers with the grain along their length.
const string PAINTW = "wood_trim_painted", WOOD = "wood_trim_weathered_blend_01", DARK = "wood_trim_weathered_blend_02", POLISH = "materials/sbox/trimsheets/wood/wood_trim_polished.vmat", GLASS = "materials/sbox/glass/glass_a.vmat",
	SHINGLE = "roof_tile_a", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", GALV = "metal_trim_galvanized", STEELP = "metal_trim_painted_01", CONC = "materials/sbox/wall/concrete_painted_a.vmat",
	PLAST = "plasterbark", CEILM = "materials/sbox/ceiling/ceiling_plaster_01.vmat", BRICK = "wall_brick_b", FLOORW = "woodenflooringa", FLOORK = "materials/sbox/floor/wooden_flooring_b.vmat", TILEB = "materials/sbox/floor/tile_a.vmat", TILEW = "materials/sbox/wall/tile_a.vmat",
	GRAVEL = "floor_gravel_sand_a", VERGE = "decal_trim_dirt_b", RUGM = "wallpaperpatternc", RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", STONE = "stone_brick_tile_01", ASPH = "floor_asphalt_b";
await Mats( PAINTW, WOOD, DARK, POLISH, GLASS, SHINGLE, RIB, GALV, STEELP, CONC, PLAST, CEILM, BRICK, FLOORW, FLOORK, TILEB, TILEW, GRAVEL, VERGE, RUGM, RUBBER, STONE, ASPH, "wood_trim_03", "materials/sbox/fx/light_100.vmat", "cliff_rock_c" );
repeat[CONC] = 3.25f; repeat[FLOORW] = 2.6f; repeat[FLOORK] = 2.6f; repeat[GRAVEL] = 3; repeat[PLAST] = 1.5f; repeat[TILEW] = 2.4f; repeat[ASPH] = 4;
string Sb( string p ) => string.Join( ' ', p.Split( ' ' ).Select( q => "models/sbox/" + q + "/" + q[(q.LastIndexOf( '/' ) + 1)..] + ".vmdl" ) );
await Models( "vista_pickup wooden_crate_02 wooden_door_01a wooden_door_01b lantern pendant_light blackbin " + Sb( "home/wooden_table_03 home/bentwood_chair home/wooden_chair park/timber_park_bench bathroom/toilet_a" ) + " models/sbox/warehouse/woodencrates/woodencrate_01.vmdl" );
string M( string tail ) => modelCache.Keys.First( k => k == tail || k.EndsWith( "/" + tail + ".vmdl" ) );

// A one-line .build/camp_only.txt rebuilds just the named parts (separated by |) while iterating.
var onlyFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/camp_only.txt" );
var only = System.IO.File.Exists( onlyFile ) ? System.IO.File.ReadAllText( onlyFile ).Trim().Split( '|', StringSplitOptions.RemoveEmptyEntries ) : Array.Empty<string>();
var root = only.Length > 0 ? scene.GetAllObjects( true ).First( g => g.Name == "Beach Campground" && g.Parent == scene ) : Root( "Beach Campground" );
var ops = new List<(Vector3 lo, Vector3 hi)>();
var rng = new Random( 1111 ); float R01() => (float)rng.NextDouble(); float Rr( float a, float b ) => a + (b - a) * R01();
Vector3 org = default; float turn = 0; GameObject part = null; int lampCount = 0;
var bufs = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadow)>();
void Style( string key, float r, float g, float b, bool solid = true, float smooth = 0, bool shadow = true ) => styles[key] = (new Color( r, g, b ), solid, smooth, shadow);
// Near-identical paints share one mesh, which keeps the object count down.
var alias = new Dictionary<string, string> { ["trim"] = "white", ["paint"] = "canvasW", ["floor"] = "raw", ["planks"] = "board1", ["slab"] = "path" };
void Use( string key ) { key = alias.GetValueOrDefault( key, key ); if ( !styles.ContainsKey( key ) ) throw new Exception( "style " + key ); if ( !bufs.TryGetValue( key, out var l ) ) bufs[key] = l = new(); faces = l; }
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
			float u0 = i * 1.6f / 3, u1 = j * 1.6f / 3; void Edge( Vector3 p, Vector3 q, Vector3 r, Vector3 s ) { var f = new[] { p, q, r, s }; var uv = new Vector2[] { new( u0, .02f ), new( u1, .02f ), new( u1, .97f ), new( u0, .97f ) }; if ( Vector3.Cross( q - p, r - p ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
			Edge( P( i, b0 + fade ), P( j, b1 + fade ), P( j, b1 - .02f ), P( i, b0 - .02f ) ); Edge( P( i, a0 - fade ), P( j, a1 - fade ), P( j, a1 + .02f ), P( i, a0 + .02f ) );
		}
		foreach ( var (on, i, sg) in new[] { (capStart, 0, -1f), (capEnd, l.Count - 1, 1f) } ) if ( on ) { var e = new Vector3( dir[i].x, dir[i].y, 0 ) * (sg * fade); var p = P( i, c - h - .2f ); var q = P( i, c + h + .2f ); float w = h * 2 / 3; var f = new[] { p, q, q + e, p + e }; var uv = new Vector2[] { new( 0, .97f ), new( w, .97f ), new( w, .02f ), new( 0, .02f ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
	}
	Use( "way" ); if ( ruts ) { Band( .82f, .34f, .5f, seed ); Band( -.82f, .34f, .5f, seed + 9 ); } else Band( 0, half, 1.3f, seed );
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
void GableSkin( string m, float x0, float x1, float y, float z, float peak, bool facesPlusY ) { var g = new Vector3[] { new( x0, y, z ), new( x1, y, z ), new( x1, y, z + .1f ), new( (x0 + x1) / 2, y, peak ), new( x0, y, z + .1f ) }; Face( m, facesPlusY ? g.Reverse().ToArray() : g ); }
const float WT = .2f;
Style( "rope", .5f, .42f, .3f, false, 0, false ); Style( "black", .07f, .07f, .075f, true, 40 ); Style( "street", .8f, .8f, .82f, true, 0, false ); Style( "slab", .8f, .79f, .75f, true, 0, false ); Style( "stade", .9f, .86f, .78f, true, 0, false ); Style( "tar", .12f, .115f, .11f ); Style( "tin2", .5f, .56f, .6f ); Style( "wallstone", .72f, .7f, .66f );
Style( "h1", .62f, .3f, .24f ); Style( "h2", .3f, .5f, .62f ); Style( "h3", .8f, .68f, .32f ); Style( "h4", .36f, .54f, .42f ); Style( "h5", .8f, .55f, .52f ); Style( "pub", .86f, .84f, .77f ); Style( "shopw", .22f, .42f, .5f );
Color navy = new( .12f, .18f, .3f ), oxide = new( .45f, .14f, .1f ), teal = new( .1f, .34f, .36f ), sun = new( .75f, .52f, .14f ), leafg = new( .14f, .3f, .2f );
void Slabs( float x0, float y0, float x1, float y1, float z, float cell = 2 ) { Use( "slab" ); int nx = Math.Max( 1, (int)MathF.Round( (x1 - x0) / cell ) ), ny = Math.Max( 1, (int)MathF.Round( (y1 - y0) / cell ) ); for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) Box( CONC, v3( x0 + (x1 - x0) * i / nx + .006f, y0 + (y1 - y0) * j / ny + .006f, z - .3f ), v3( x0 + (x1 - x0) * (i + 1) / nx - .006f, y0 + (y1 - y0) * (j + 1) / ny - .006f, z ) ); }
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
void Rug( float x0, float y0, float x1, float y1, float z ) { Use( "rug" ); Deck( RUGM, x0, y0, x1, y1, z + .012f, true ); }
void Boat( float x, float y, float z, float yaw, float len, float beam, float h, string style, bool cabin )
{
	float ca = MathF.Cos( yaw * MathF.PI / 180 ), sa = MathF.Sin( yaw * MathF.PI / 180 ); const int N = 10; var x0y = v3( x, y, z ); Vector3 X( float a, float b, float c ) => v3( x + a * ca - b * sa, y + a * sa + b * ca, z + c );
	float Hb( float s ) => MathF.Max( .025f, beam / 2 * (s < .5f ? .8f + .2f * MathF.Sin( s * MathF.PI ) : MathF.Pow( MathF.Max( 0, MathF.Cos( (s - .5f) * MathF.PI ) ), .65f )) ); float Tp( float s ) => h * (1 + .35f * s * s); float Kl( float s ) => .3f * h * s * s * s;
	Vector3 P( int i, int j, int k, float inset ) { float s = (float)i / N, b = MathF.Max( .012f, Hb( s ) - inset ), t = Tp( s ), kl = Kl( s ) + inset; var (f, g) = j switch { 0 => (0f, kl), 1 => (.55f, kl + (t - kl) * .14f), 2 => (.88f, kl + (t - kl) * .5f), _ => (1f, t) }; return X( s * len, k * b * f, g ); }
	void F4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool flip ) { float l0 = (a - x0y).Length / 2.2f, l1 = (b - x0y).Length / 2.2f; var p = new[] { a, b, c, d }; var t = new Vector2[] { new( l0, .36f ), new( l1, .36f ), new( l1, .16f ), new( l0, .16f ) }; if ( flip ) { Array.Reverse( p ); Array.Reverse( t ); } Face( m, p, t ); }
	for ( int i = 0; i < N; i++ ) for ( int j = 0; j < 3; j++ ) foreach ( int k in new[] { -1, 1 } ) { Use( j == 0 ? "antifoul" : style ); F4( PAINTW, P( i, j, k, 0 ), P( i + 1, j, k, 0 ), P( i + 1, j + 1, k, 0 ), P( i, j + 1, k, 0 ), k > 0 ); Use( "raw" ); F4( WOOD, P( i, j, k, .04f ), P( i + 1, j, k, .04f ), P( i + 1, j + 1, k, .04f ), P( i, j + 1, k, .04f ), k < 0 ); }
	for ( int j = 0; j < 3; j++ ) { Use( style ); F4( PAINTW, P( 0, j, 1, 0 ), P( 0, j, -1, 0 ), P( 0, j + 1, -1, 0 ), P( 0, j + 1, 1, 0 ), false ); Use( "raw" ); F4( WOOD, X( .05f, 0, 0 ) + (P( 0, j, 1, .03f ) - X( 0, 0, 0 )), X( .05f, 0, 0 ) + (P( 0, j, -1, .03f ) - X( 0, 0, 0 )), X( .05f, 0, 0 ) + (P( 0, j + 1, -1, .03f ) - X( 0, 0, 0 )), X( .05f, 0, 0 ) + (P( 0, j + 1, 1, .03f ) - X( 0, 0, 0 )), true ); }
	Use( "trim" ); for ( int i = 0; i < N; i++ ) foreach ( int k in new[] { -1, 1 } ) T( PAINTW, P( i, 3, k, .01f ), P( i + 1, 3, k, .01f ), .08f, .06f, false ); T( PAINTW, P( 0, 3, -1, 0 ), P( 0, 3, 1, 0 ), .07f, .07f ); T( PAINTW, X( len, 0, Kl( 1 ) ), X( len + .05f, 0, Tp( 1 ) + .12f ), .07f, .09f ); Use( "raw" ); foreach ( float s in new[] { .18f, .42f, .68f } ) T( WOOD, X( s * len, -Hb( s ) * .9f, h * .72f ), X( s * len, Hb( s ) * .9f, h * .72f ), .26f, .04f );
	foreach ( float s in new[] { .2f, .66f } ) { float k0 = Kl( s ); foreach ( int k in new[] { -1, 1 } ) { T( DARK, X( s * len, k * beam * .55f, -.5f ), X( s * len, k * beam * .3f, h * .32f ), .1f, .1f ); } T( DARK, X( s * len, -beam * .5f, -.12f + k0 ), X( s * len, beam * .5f, -.12f + k0 ), .16f, .2f ); }
	if ( !cabin ) return; float c0 = .5f * len, c1 = .74f * len, w = beam * .3f, zt = h + 1.45f; Use( "white" ); foreach ( int k in new[] { -1, 1 } ) { T( PAINTW, X( c0, k * w, h * .45f ), X( c0, k * w, zt ), .07f, .07f ); T( PAINTW, X( c1, k * w, h * .45f ), X( c1, k * w, zt ), .07f, .07f ); T( PAINTW, X( c0, k * w, h * .8f ), X( c1, k * w, h * .8f ), .05f, h * .75f ); T( PAINTW, X( c0, k * w, zt - .08f ), X( c1, k * w, zt - .08f ), .05f, .18f ); } T( PAINTW, X( c1, -w, h * .8f ), X( c1, w, h * .8f ), .05f, h * .75f ); T( PAINTW, X( c1, -w, zt - .08f ), X( c1, w, zt - .08f ), .05f, .18f ); Use( style ); T( PAINTW, X( c0 - .2f, 0, zt + .04f ), X( c1 + .2f, 0, zt + .04f ), beam * .72f, .07f ); Use( "steel" ); Rod( GALV, X( c0 + .3f, 0, zt ), X( c0 + .3f, 0, zt + 1.6f ), .03f );
}

// ======================== end of the copied helpers
const float DK = 14.2f, SEA = 8f; const string EMIT = "materials/sbox/fx/light_100.vmat", ROCK = "cliff_rock_c"; var warm = new Color( 1f, .84f, .62f );
Style( "planks", .8f, .69f, .54f ); Style( "pile", .62f, .56f, .5f ); Style( "wet", .3f, .32f, .27f ); Style( "seagreen", .42f, .62f, .57f ); Style( "lhwhite", .92f, .91f, .87f, true, 30 ); Style( "lhred", .6f, .16f, .12f, true, 30 ); Style( "emit", 1, .9f, .68f, false, 0, false ); Style( "rock", .95f, .93f, .9f, true, 50 ); Style( "drift", .66f, .7f, .7f, true, 40 ); Style( "weed", .13f, .12f, .05f, false, 0, false ); Style( "pool", .55f, .75f, .75f, false, 0, false ); Style( "canvasR", .72f, .2f, .15f, false, 0 ); Style( "canvasB", .2f, .42f, .6f, false, 0 ); Style( "canvasY", .85f, .66f, .22f, false, 0 ); Style( "canvasW", .92f, .9f, .84f, false, 0 ); Style( "canvasG", .3f, .55f, .42f, false, 0 ); Style( "tarp", .15f, .14f, .115f ); Style( "tarpsoft", .15f, .14f, .115f, false, 0 ); Style( "antifoul", .34f, .1f, .08f ); Style( "net", .16f, .28f, .26f, false, 0, false ); Style( "line", .85f, .2f, .14f, false, 0, false );
Style( "hA", .72f, .24f, .18f ); Style( "hB", .2f, .46f, .62f ); Style( "hC", .88f, .7f, .28f ); Style( "hD", .36f, .58f, .44f ); Style( "hE", .86f, .54f, .5f ); Style( "hF", .5f, .68f, .76f );
float G( float x, float y ) { var w = Wd( v3( x, y ) ); return Ground( w.x, w.y ) - org.z; }
// a face turned to look along n, whatever the order of its corners
void F( string m, Vector3 n, params Vector3[] p ) { if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), n ) < 0 ) Array.Reverse( p ); Face( m, p ); }
// Separate boards with real gaps: top, underside and the two long sides. Boards run along x (or y).
void Planks( string style, float x0, float x1, float y0, float y1, float z, float w = .3f, bool alongX = true )
{
	bool white = style == "planks"; string m = white ? PAINTW : WOOD; if ( white ) style = "board1"; Use( style ); float len = alongX ? y1 - y0 : x1 - x0; int n = Math.Max( 1, (int)MathF.Round( len / w ) ); w = len / n;
	for ( int i = 0; i < n; i++ )
	{
		if ( white ) Use( Tone() ); float a = (alongX ? y0 : x0) + i * w + .006f, b = a + w - .012f, e0 = alongX ? x0 : y0, e1 = alongX ? x1 : y1, u0 = R01(), u1 = u0 + (e1 - e0) / 2.2f, v0 = .13f + R01() * (.38f - w / 2.2f), v1 = v0 + w / 2.2f; Vector3 P( float e, float s, float h ) => alongX ? v3( e, s, h ) : v3( s, e, h );
		foreach ( var (s0, h0, s1, h1, up) in new[] { (a, z, b, z, true), (b, z - .05f, a, z - .05f, false), (a, z - .05f, a, z, true), (b, z, b, z - .05f, true) } )
		{ var f = new[] { P( e0, s0, h0 ), P( e1, s0, h0 ), P( e1, s1, h1 ), P( e0, s1, h1 ) }; var t = new Vector2[] { new( u0, v0 ), new( u1, v0 ), new( u1, v1 ), new( u0, v1 ) }; if ( !alongX ) { Array.Reverse( f ); Array.Reverse( t ); } Face( m, f, t ); }
	}
}
// two tints of white board on the long walks, one on small pieces
string Tone() => part.Name is "Pier" or "Pier Pavilion" or "Beach Bike Path" && rng.Next( 3 ) == 0 ? "board2" : "board1";
// White pier railing with crossed bracing. a and b are on the walking surface; sloping runs get plain rails.
void Railing( Vector3 a, Vector3 b, bool ends = true, float h = 1.1f )
{
	Use( "trim" ); float len = (b - a).WithZ( 0 ).Length; int n = Math.Max( 1, (int)MathF.Round( len / 2 ) ); var up = Vector3.Up; bool flat = MathF.Abs( b.z - a.z ) < .02f; var side = Vector3.Cross( (b - a).WithZ( 0 ).Normal, up ) * .014f;
	T( PAINTW, a + up * h, b + up * h, .12f, .06f ); T( PAINTW, a + up * (h - .14f), b + up * (h - .14f), .05f, .06f, false ); T( PAINTW, a + up * .16f, b + up * .16f, .05f, .07f, false ); if ( !flat ) T( PAINTW, a + up * .55f, b + up * .55f, .05f, .07f, false );
	for ( int i = ends ? 0 : 1; i <= (ends ? n : n - 1); i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( PAINTW, p - up * .25f, p + up * (h - .03f), .1f, .1f, false ); }
	if ( flat ) for ( int i = 0; i < n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); var q = Vector3.Lerp( a, b, (i + 1f) / n ); T( PAINTW, p + side + up * .2f, q + side + up * (h - .18f), .025f, .045f, false ); T( PAINTW, p - side + up * (h - .18f), q - side + up * .2f, .025f, .045f, false ); }
}
// Squared pile driven into the bed; the part that the tide reaches is dark
void Pile( float x, float y, float top, float w = .3f )
{
	float g = G( x, y ) - 1.2f, tide = SEA + .9f - org.z; if ( g < tide && top > tide ) { Use( "wet" ); T( WOOD, v3( x, y, g ), v3( x, y, tide ), w + .02f, w + .02f ); Use( "pile" ); T( WOOD, v3( x, y, tide ), v3( x, y, top ), w, w ); } else { Use( top <= tide ? "wet" : "pile" ); T( WOOD, v3( x, y, g ), v3( x, y, top ), w, w ); }
}
void Brace( Vector3 a, Vector3 b ) { Use( "pile" ); T( WOOD, a, b, .1f, .2f ); }
void ClimbVolume( Vector3 c, Vector3 size ) { var g = new GameObject( true, "Ladder climb volume" ) { Parent = part }; g.WorldPosition = Wd( c ) * U; g.WorldRotation = Rotation.FromYaw( turn ); g.Tags.Add( "ladder" ); var b = g.Components.Create<BoxCollider>(); b.Scale = size * U; b.IsTrigger = true; b.Static = true; }
// Straight timber stair going down from the edge at 'top' along dir; returns the level edge at its foot
Vector3 Down( Vector3 top, Vector3 dir, float width, int risers, float rise, float go, string style = "planks" )
{
	var s = new Vector3( -dir.y, dir.x, 0 ); for ( int k = 1; k <= risers; k++ )
	{
		var e = top + dir * ((k - 1) * go) - Vector3.Up * (rise * (k - 1)); Use( style ); T( PAINTW, e - s * (width / 2) - Vector3.Up * (rise / 2 + .03f) - dir * .015f, e + s * (width / 2) - Vector3.Up * (rise / 2 + .03f) - dir * .015f, .03f, rise - .04f );
		if ( k < risers ) { var c = top + dir * ((k - .5f) * go - .015f) - Vector3.Up * (rise * k + .025f); T( PAINTW, c - s * (width / 2), c + s * (width / 2), go + .03f, .05f ); }
	}
	var end = top + dir * ((risers - 1) * go) - Vector3.Up * (rise * risers); Use( "pile" ); foreach ( int q in new[] { -1, 1 } ) T( WOOD, top + s * (q * (width / 2 + .03f)) - Vector3.Up * .2f, end + s * (q * (width / 2 + .03f)) + Vector3.Up * (rise - .2f), .06f, .3f ); return end;
}
// ---- California additions: painted or tube lettering, thatch, surfboards, tiled and seamed roofs
Style( "neonW", 1, .95f, .85f, false, 0, false ); Style( "neonR", 1, .16f, .1f, false, 0, false ); Style( "neonC", .2f, .9f, 1, false, 0, false ); Style( "neonY", 1, .72f, .2f, false, 0, false ); Style( "wheel", .9f, .9f, .87f ); Style( "wframe", .3f, .62f, .66f ); Style( "g1", .8f, .22f, .16f ); Style( "g2", .2f, .5f, .7f ); Style( "g3", .9f, .7f, .24f ); Style( "g4", .34f, .66f, .54f );
Style( "coral", .84f, .36f, .27f ); Style( "terra", .74f, .36f, .22f ); Style( "lgblue", .6f, .8f, .88f ); Style( "path", .93f, .96f, 1, true, 0, false ); Style( "bike", .32f, .66f, .62f, true, 0, false ); Style( "bikey", .95f, .7f, .1f, false, 0, false ); Style( "sandy", .92f, .83f, .68f, false, 0, false ); Style( "asph", 1, 1, 1, true, 0, false ); Style( "lampw", .9f, .92f, .9f, true, 40 ); Style( "globe", 1, .93f, .8f, false, 60, false ); Style( "board1", .8f, .69f, .54f, true, 0, false ); Style( "board2", .72f, .61f, .47f, true, 0, false ); Style( "palet", 1, .95f, .86f ); Style( "oldplank", .8f, .77f, .72f ); Style( "mat", .95f, .9f, .82f, true, 0, false ); Style( "paint", 1, 1, 1, false, 0, false ); Style( "thatch", .82f, .66f, .4f, false, 0 ); Style( "thatchin", .42f, .31f, .18f, false, 0, false ); Style( "bamboo", .8f, .64f, .36f, true, 40 ); Style( "tiki", .36f, .2f, .11f, true, 30 ); Style( "barrel", .16f, .42f, .62f, true, 40 ); Style( "booth", .72f, .14f, .1f );
var glyphs = new Dictionary<char, string> { ['A'] = "00 04 26 44 40|02 42", ['B'] = "00 06 36 45 44 33 03|33 42 41 30 00", ['C'] = "45 36 16 05 01 10 30 41", ['D'] = "00 06 26 44 42 20 00", ['E'] = "46 06 00 40|03 33", ['F'] = "46 06 00|03 33", ['G'] = "45 36 16 05 01 10 30 41 43 23", ['H'] = "06 00|46 40|03 43", ['I'] = "06 00", ['K'] = "06 00|46 03 40", ['L'] = "06 00 40", ['M'] = "00 06 23 46 40", ['N'] = "00 06 40 46", ['O'] = "10 01 05 16 36 45 41 30 10", ['P'] = "00 06 36 45 44 33 03", ['R'] = "00 06 36 45 44 33 03|23 40", ['S'] = "45 36 16 05 04 13 33 42 41 30 10 01", ['T'] = "06 46|26 20", ['U'] = "06 01 10 30 41 46", ['V'] = "06 20 46", ['W'] = "06 10 23 30 46", ['Y'] = "06 23 46|23 20", ['1'] = "15 26 20", ['2'] = "05 16 36 45 44 00 40", ['3'] = "05 16 36 45 44 33 42 41 30 10 01", ['4'] = "30 36 02 42", ['^'] = "20 26|04 26 44" };
float LetterRun( string s, float h ) => (s.Sum( q => q == ' ' ? 2.6f : q == 'I' ? 1.6f : 5.6f ) - 1.6f) * h / 6 * .9f;
// Lettering centred on c, reading along t (outward side as for walls): painted flat strokes, or square tubes of width w.
void Letters( string style, string m, string s, Vector3 c, Vector3 t, float h, float w, bool tube = false )
{
	float u = h / 6, k = u * .9f, x = -LetterRun( s, h ) / 2; var n = v3( t.y, -t.x ); Use( style ); Vector3 P( Vector2 v ) => c + t * v.x + Vector3.Up * v.y;
	foreach ( char q in s )
	{
		if ( glyphs.TryGetValue( q, out var g ) ) foreach ( var line in g.Split( '|' ) )
		{
			var p = line.Split( ' ' ).Select( e => new Vector2( x + (e[0] - '0') * k, (e[1] - '0' - 3) * u ) ).ToArray();
			for ( int i = 0; i + 1 < p.Length; i++ ) { var d = (p[i + 1] - p[i]).Normal; var a = p[i] - d * w * .4f; var b = p[i + 1] + d * w * .4f; var o = new Vector2( -d.y, d.x ) * w / 2; if ( tube ) T( m, P( a ), P( b ), w, w, false ); else F( m, n, P( a - o ), P( b - o ), P( b + o ), P( a + o ) ); }
		}
		x += (q == ' ' ? 2.6f : q == 'I' ? 1.6f : 5.6f) * k;
	}
}
void Drum( string m, Vector3 a, Vector3 b, float r, int sides ) { Rod( m, a, b, r, sides ); var f = (b - a).Normal; var s = Vector3.Cross( f, MathF.Abs( f.z ) > .9f ? Vector3.Forward : Vector3.Up ).Normal; var t = Vector3.Cross( s, f ); foreach ( var (o, n) in new[] { (a, -f), (b, f) } ) F( m, n, Enumerable.Range( 0, sides ).Select( i => o + (s * MathF.Cos( i * MathF.Tau / sides ) + t * MathF.Sin( i * MathF.Tau / sides )) * r ).ToArray() ); }
// Thatch on the slope a,b (eaves) to d,c (top): overlapping bundles with ragged ends; the plain underside is a face of its own.
void Thatch( Vector3 a, Vector3 b, Vector3 c, Vector3 d, int courses, float strip = .4f )
{
	var n = Vector3.Cross( b - a, d - a ).Normal; if ( n.z < 0 ) n = -n; Use( "thatchin" ); F( WOOD, -n, a, b, c, d ); Vector3 P( float u, float v ) => Vector3.Lerp( Vector3.Lerp( a, b, u ), Vector3.Lerp( d, c, u ), v ); Use( "thatch" ); float run = ((d + c) / 2 - (a + b) / 2).Length;
	for ( int k = 0; k < courses; k++ )
	{
		float v0 = (float)k / courses, v1 = MathF.Min( 1, (k + 1.25f) / courses ), wide = (P( 1, v0 ) - P( 0, v0 )).Length; int q = Math.Max( 1, (int)MathF.Round( wide / strip ) );
		for ( int i = 0; i < q; i++ )
		{
			float u0 = (float)i / q, u1 = (i + 1f) / q, j0 = Rr( .03f, .2f ), j1 = Rr( .03f, .2f ), lift = Rr( .07f, .12f ), s0 = R01() * 2, g = .13f + R01() * .2f; var down = (P( u0, 0 ) - P( u0, 1 )).Normal; var p = new[] { P( u0, v0 ) + down * j0 + n * lift, P( u1, v0 ) + down * j1 + n * lift, P( u1, v1 ) + n * .015f, P( u0, v1 ) + n * .015f };
			var t = new Vector2[] { new( s0, g ), new( s0, g + strip / 2.6f ), new( s0 + run / courses / 1.4f, g + strip / 2.6f ), new( s0 + run / courses / 1.4f, g ) }; if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), n ) < 0 ) { Array.Reverse( p ); Array.Reverse( t ); } Face( WOOD, p, t ); if ( k == 0 ) Face( WOOD, p.Reverse().ToArray(), t.Reverse().ToArray() );
		}
	}
}
void Board( Vector3 foot, Vector3 up, Vector3 front, float len, string col, string stripe, float wide = .28f )
{
	up = up.Normal; var s = Vector3.Cross( up, front ).Normal; var f = Vector3.Cross( s, up ).Normal; const int N = 8; float Hw( int i ) => MathF.Max( .02f, wide * MathF.Pow( MathF.Max( 0, MathF.Sin( MathF.PI * (.1f + .9f * i / N) ) ), .55f ) ); Vector3 P( int i, int k, float d ) => foot + up * (len * i / N) + s * (k * Hw( i )) + f * d;
	Use( col ); foreach ( int d in new[] { -1, 1 } ) F( PLAST, f * d, Enumerable.Range( 0, N + 1 ).Select( i => P( i, 1, d * .03f ) ).Concat( Enumerable.Range( 0, N + 1 ).Reverse().Select( i => P( i, -1, d * .03f ) ) ).ToArray() );
	foreach ( int k in new[] { -1, 1 } ) for ( int i = 0; i < N; i++ ) F( PLAST, s * k, P( i, k, -.03f ), P( i + 1, k, -.03f ), P( i + 1, k, .03f ), P( i, k, .03f ) ); F( PLAST, -up, P( 0, -1, -.03f ), P( 0, 1, -.03f ), P( 0, 1, .03f ), P( 0, -1, .03f ) );
	Use( stripe ); foreach ( int d in new[] { -1, 1 } ) F( PLAST, f * d, foot + s * .045f + f * (d * .038f), foot + up * (len * .96f) + s * .03f + f * (d * .038f), foot + up * (len * .96f) - s * .03f + f * (d * .038f), foot - s * .045f + f * (d * .038f) );
}
// raised lines from eaves to ridge on both slopes of a gable roof: barrel tiles close together, metal seams far apart
void Rolls( string style, float a0, float a1, float half, float mid, float eave, float pitch, float over, float gap, float size, bool ridgeX )
{
	Use( style ); int n = (int)MathF.Round( (a1 - a0) / gap ); for ( int i = 0; i <= n; i++ ) foreach ( int k in new[] { -1, 1 } ) { float s = a0 + (a1 - a0) * i / n, e = mid + k * (half + over), z0 = eave - over * pitch + size * .3f, z1 = eave + half * pitch + size * .3f; T( PLAST, ridgeX ? v3( s, e, z0 ) : v3( e, s, z0 ), ridgeX ? v3( s, mid, z1 ) : v3( mid, s, z1 ), size, size, false ); }
}
void Awning( Vector3 a, Vector3 t, float s0, float w, float z ) { var n = v3( t.y, -t.x ); int c = Math.Max( 3, (int)(w / .24f) | 1 ); for ( int i = 0; i < c; i++ ) { Use( i % 2 == 0 ? "canvasR" : "canvasW" ); var p = a + t * (s0 + w * i / c); var q = a + t * (s0 + w * (i + 1) / c); foreach ( int k in new[] { -1, 1 } ) { var o = Vector3.Up * (k * .004f); F( PLAST, Vector3.Up * k + n * (.4f * k), p + n * .05f + Vector3.Up * z + o, q + n * .05f + Vector3.Up * z + o, q + n * .95f + Vector3.Up * (z - .5f) + o, p + n * .95f + Vector3.Up * (z - .5f) + o ); F( PLAST, n * k, p + n * (.95f + k * .003f) + Vector3.Up * (z - .5f), q + n * (.95f + k * .003f) + Vector3.Up * (z - .5f), q + n * (.95f + k * .003f) + Vector3.Up * (z - .68f), p + n * (.95f + k * .003f) + Vector3.Up * (z - .68f) ); } } }
// ======== 1. Pier. x is measured from the centre line, y and z are world values
// The town's lamp: white standard with two globes on a cross arm (same as Globes in harbour2.cs), standing at z
void Globes( float x, float y, float z, float dx, float dy, bool lit ) { const float h = 4.3f; Use( "lampw" ); Lathe( STEELP, v3( x, y, z - .04f ), new[] { (.17f, 0f), (.17f, .34f), (.085f, .54f), (.055f, h) }, 8, .8f ); T( STEELP, v3( x - dx * .55f, y - dy * .55f, z + h - .15f ), v3( x + dx * .55f, y + dy * .55f, z + h - .15f ), .05f, .06f ); Use( "globe" ); foreach ( int k in new[] { -1, 1 } ) Lathe( EMIT, v3( x + k * dx * .55f, y + k * dy * .55f, z + h - .1f ), new[] { (.06f, 0f), (.17f, .1f), (.17f, .24f), (0f, .36f) }, 10, 1 ); if ( lit ) Glow( x, y, z + h + .6f, 15, 1.6f ); }
// ======================== end of the helpers copied from beach.cs; the campground starts here
Style( "brush", .3f, .3f, .17f ); Style( "quilt", .42f, .5f, .62f ); Style( "quilt2", .6f, .34f, .28f ); Style( "rope", .66f, .55f, .38f, false, 0, false ); Style( "bark", .4f, .31f, .23f, true, 40 ); Style( "barkwall", .56f, .45f, .35f, true, 0, false ); Style( "washwall", .7f, .62f, .52f, true, 0, false ); Style( "shake", .62f, .52f, .42f ); Style( "brown", .27f, .16f, .09f ); Style( "cut", .92f, .83f, .62f, false, 0, false ); Style( "stonework", .95f, .86f, .74f );
Style( "sandroad", 1, .91f, .76f, true, 0, false ); Style( "edge", 1, .92f, .78f, false, 0, false ); Style( "canvasT", .84f, .76f, .58f, true, 0 ); Style( "canvasO", .82f, .42f, .2f, true, 0 ); Style( "canvasS", .36f, .6f, .62f, true, 0 ); Style( "shellW", .95f, .93f, .86f, true, 40 ); Style( "shellT", .24f, .62f, .62f, true, 40 ); Style( "shellY", .88f, .66f, .28f, true, 40 );
Style( "curtain", .82f, .72f, .56f, false, 0, false ); Style( "mapbg", .9f, .85f, .7f, false, 0, false ); Style( "mapsea", .3f, .58f, .68f, false, 0, false ); Style( "mapgreen", .5f, .58f, .36f, false, 0, false ); Style( "plank2", .74f, .68f, .58f ); Style( "planks", .6f, .54f, .46f );
foreach ( var (k, v) in new[] { ('0', "10 01 05 16 36 45 41 30 10"), ('5', "46 06 03 33 42 41 30 10 01"), ('6', "45 36 16 05 01 10 30 41 42 33 03"), ('7', "06 46 10"), ('8', "13 04 05 16 36 45 44 33 13|13 02 01 10 30 41 42 33"), ('9', "01 10 30 41 45 36 16 05 04 13 43"), ('<', "43 03 25|03 21"), ('>', "03 43 25|43 21"), ('J', "46 41 30 10 01"), ('X', "00 46|06 40"), ('Z', "06 46 00 40"), ('-', "13 33") } ) glyphs[k] = v;
Color teal2 = new( .16f, .42f, .42f );

// A turned frame standing at o: x runs along heading deg, y to its left (or right when mirrored), z up.
Func<float, float, float, Vector3> Fr( Vector3 o, float deg, int mirror = 1 ) { float a = deg * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return ( x, y, z ) => { y *= mirror; return new Vector3( o.x + x * c - y * s, o.y + x * s + y * c, o.z + z ); }; }
Vector2 Fl( Vector3 v ) => new( v.x, v.y );
// box in a turned frame, laid along the frame's x
void Tb( Func<float, float, float, Vector3> f, string m, float x0, float y0, float z0, float x1, float y1, float z1 ) => T( m, f( x0, (y0 + y1) / 2, (z0 + z1) / 2 ), f( x1, (y0 + y1) / 2, (z0 + z1) / 2 ), y1 - y0, z1 - z0 );
List<Vector2> Curve( Vector2[] p, bool closed = false, float step = 1.5f )
{
	var c = new List<Vector2>(); int n = p.Length; Vector2 At( int i ) => closed ? p[((i % n) + n) % n] : p[Math.Clamp( i, 0, n - 1 )];
	for ( int k = 0; k < (closed ? n : n - 1); k++ ) { Vector2 a = At( k - 1 ), b = At( k ), d = At( k + 1 ), e = At( k + 2 ); int q = Math.Max( 1, (int)MathF.Round( (d - b).Length / step ) ); for ( int i = 0; i < q; i++ ) { float t = (float)i / q; c.Add( (b * 2 + (d - a) * t + (a * 2 - b * 5 + d * 4 - e) * t * t + (b * 3 - a - d * 3 + e) * t * t * t) * .5f ); } } c.Add( closed ? p[0] : p[^1] ); return c;
}
// Sand road or footpath draped on the ground, with uneven edges that fade out.
void Lane( float half, float lift, float fade, List<Vector2> l, bool closed = false, float wander = .35f )
{
	int n = l.Count; Vector2 Dir( int i ) => closed && (i == 0 || i == n - 1) ? (l[1] - l[n - 2]).Normal : (l[Math.Min( n - 1, i + 1 )] - l[Math.Max( 0, i - 1 )]).Normal; Vector3 P( int i, float o ) { var d = Dir( i ); var q = l[i] + new Vector2( -d.y, d.x ) * o; return Gp( q.x, q.y, lift ); }
	float seed = l[0].x * .7f + l[0].y; float Hw( int i, int k ) => half + (N1( (closed && i == n - 1 ? 0 : i) * .55f + seed + k * 37 ) - .3f) * wander; int cols = half > 1.2f ? 4 : 2; float run = 0;
	for ( int i = 0; i + 1 < n; i++ )
	{
		int j = i + 1; float len = (l[j] - l[i]).Length; Use( "sandroad" );
		for ( int k = 0; k < cols; k++ ) { float At( int q, float u ) => -Hw( q, -1 ) + (Hw( q, 1 ) + Hw( q, -1 )) * u; float a = (float)k / cols, b = (k + 1f) / cols; F( GRAVEL, Vector3.Up, P( i, At( i, a ) ), P( j, At( j, a ) ), P( j, At( j, b ) ), P( i, At( i, b ) ) ); }
		Use( "edge" ); float u0 = run / 3, u1 = (run + len) / 3; foreach ( int k in new[] { -1, 1 } ) { var f = new[] { P( i, k * (Hw( i, k ) + fade) ), P( j, k * (Hw( j, k ) + fade) ), P( j, k * (Hw( j, k ) - .004f) ), P( i, k * (Hw( i, k ) - .004f) ) }.Select( v => v + Vector3.Up * .006f ).ToArray(); var uv = new Vector2[] { new( u0, .02f ), new( u1, .02f ), new( u1, .97f ), new( u0, .97f ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Face( VERGE, f, uv ); }
		run += len;
	}
	if ( !closed ) foreach ( var (i, sg) in new[] { (0, -1f), (n - 1, 1f) } ) { var d = Dir( i ); Vector3 E( float o, float e ) { var q = l[i] + new Vector2( -d.y, d.x ) * o + d * (sg * e); return Gp( q.x, q.y, lift ); } float a = -Hw( i, -1 ), b = Hw( i, 1 ), w = (b - a) / 3; var f = new[] { E( a, -.02f ), E( b, -.02f ), E( b, fade ), E( a, fade ) }.Select( v => v + Vector3.Up * .006f ).ToArray(); var uv = new Vector2[] { new( 0, .97f ), new( w, .97f ), new( w, .02f ), new( 0, .02f ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "edge" ); Face( VERGE, f, uv ); }
}
// Worn sandy clearing with a ragged, fading rim
void Patch( Func<float, float, float, Vector3> f, float rx, float ry, float lift, float fade = .9f )
{
	const int S = 22, R = 3; var o = f( 0, 0, 0 ); float seed = o.x + o.y * 1.7f; float K( int i ) => .88f + .2f * N1( (i % S) * .8f + seed ); Vector3 P( int i, float r, float add ) { float a = i * MathF.Tau / S, k = K( i ) * r; var q = f( (rx * k + add) * MathF.Cos( a ), (ry * k + add) * MathF.Sin( a ), 0 ); return Gp( q.x, q.y, lift ); }
	for ( int i = 0; i < S; i++ )
	{
		Use( "sandroad" ); for ( int r = 0; r < R; r++ ) { float a = (float)r / R, b = (r + 1f) / R; if ( r == 0 ) F( GRAVEL, Vector3.Up, P( i, 0, 0 ), P( i, b, 0 ), P( i + 1, b, 0 ) ); else F( GRAVEL, Vector3.Up, P( i, a, 0 ), P( i, b, 0 ), P( i + 1, b, 0 ), P( i + 1, a, 0 ) ); }
		Use( "edge" ); var q = new[] { P( i, 1, fade ), P( i + 1, 1, fade ), P( i + 1, 1, -.004f ), P( i, 1, -.004f ) }.Select( v => v + Vector3.Up * .006f ).ToArray(); var uv = new Vector2[] { new( i * .4f, .02f ), new( i * .4f + .4f, .02f ), new( i * .4f + .4f, .97f ), new( i * .4f, .97f ) }; if ( Vector3.Cross( q[1] - q[0], q[2] - q[0] ).z < 0 ) { Array.Reverse( q ); Array.Reverse( uv ); } Face( VERGE, q, uv );
	}
}
void Log( Vector3 a, Vector3 b, float r0, float r1, string style = "bark" )
{
	var f = (b - a).Normal; var r = Vector3.Cross( f, MathF.Abs( f.z ) > .9f ? Vector3.Forward : Vector3.Up ).Normal; var t = Vector3.Cross( r, f ).Normal; const int n = 7; float len = (b - a).Length / 2.2f, v0 = .14f + R01() * .1f, u0 = R01(); Vector3 D( int i ) => r * MathF.Cos( i % n * MathF.Tau / n ) + t * MathF.Sin( i % n * MathF.Tau / n ); Use( style );
	for ( int i = 0; i < n; i++ ) { var p = new[] { a + D( i ) * r0, a + D( i + 1 ) * r0, b + D( i + 1 ) * r1, b + D( i ) * r1 }; float va = v0 + i * .03f, vb = va + .03f; var c = new Vector2[] { new( u0, va ), new( u0, vb ), new( u0 + len, vb ), new( u0 + len, va ) }; if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), D( i ) + D( i + 1 ) ) < 0 ) { Array.Reverse( p ); Array.Reverse( c ); } Face( WOOD, p, c ); }
	Use( style == "bark" ? "cut" : style ); F( WOOD, -f, Enumerable.Range( 0, n ).Select( i => a + D( i ) * r0 ).ToArray() ); F( WOOD, f, Enumerable.Range( 0, n ).Select( i => b + D( i ) * r1 ).ToArray() );
}
void Rope( Vector3 a, Vector3 b, float sag = .12f ) { Use( "rope" ); for ( int j = 0; j < 4; j++ ) { Vector3 Q( int g ) { float u = g / 4f; return Vector3.Lerp( a, b, u ) - Vector3.Up * (sag * 4 * u * (1 - u)); } T( PLAST, Q( j ), Q( j + 1 ), .035f, .035f, false ); } }
void RopePosts( List<Vector2> l, float side, float gap, string style = "post", float h = .92f )
{
	Vector3? last = null; float run = gap; for ( int i = 0; i < l.Count; i++ ) { if ( i > 0 ) run += (l[i] - l[i - 1]).Length; if ( run < gap && i < l.Count - 1 ) continue; if ( run < gap * .45f ) break; run = 0; var d = (l[Math.Min( l.Count - 1, i + 1 )] - l[Math.Max( 0, i - 1 )]).Normal; var a = Gp( l[i].x - d.y * side, l[i].y + d.x * side ); Use( style ); T( WOOD, a - Vector3.Up * .6f, a + Vector3.Up * (h + Rr( -.03f, .03f )), .11f, .11f ); if ( last is Vector3 q ) Rope( q + Vector3.Up * (h - .12f), a + Vector3.Up * (h - .12f) ); last = a; }
}
// Trail steps that take the ground as it comes: a new tread begins wherever the ground has climbed one riser. Points run from the low end to the high end.
void TrailSteps( float half, bool boards, Vector2[] pts, float rise = .16f )
{
	var l = Curve( pts, false, .06f ); int n = l.Count; Vector2 D( int i ) => (l[Math.Min( n - 1, i + 4 )] - l[Math.Max( 0, i - 4 )]).Normal; float H( int i ) { var d = D( i ); float h = -99; for ( float o = -1; o <= 1.01f; o += .5f ) { var p = l[i] + new Vector2( -d.y, d.x ) * (o * half); h = MathF.Max( h, Ground( p.x, p.y ) ); } return h; }
	int s = 0; float top = H( 0 ) + rise; int treads = 0; for ( int i = 1; i < n; i++ )
	{
		if ( i < n - 1 && (H( i ) < top - .015f || (l[i] - l[s]).Length < .26f) ) continue; if ( i == n - 1 ) top = MathF.Min( top, H( i ) + .05f ); var a = l[s]; var b = l[i]; var da = D( s ); var db = D( i ); Vector3 E( Vector2 p, Vector2 d, float o, float z ) => v3( p.x - d.y * o, p.y + d.x * o, z ); treads++;
		if ( boards ) { int c = Math.Max( 1, (int)MathF.Round( (b - a).Length / .22f ) ); Use( "plank2" ); for ( int q = 0; q < c; q++ ) { float u = (q + .5f) / c; var m = Vector2.Lerp( a, b, u ); var d = Vector2.Lerp( da, db, u ).Normal; T( WOOD, E( m, d, -half, top - .025f ), E( m, d, half, top - .025f ), (b - a).Length / c - .008f, .05f ); } T( WOOD, E( a, da, -half + .02f, top - .13f ), E( a, da, half - .02f, top - .13f ), .03f, .16f, false ); }
		else { Use( "sandroad" ); F( GRAVEL, Vector3.Up, E( a, da, -half, top ), E( b, db, -half, top ), E( b, db, half, top ), E( a, da, half, top ) ); Use( "pile" ); T( WOOD, E( a, da, -half - .06f, top - .1f ), E( a, da, half + .06f, top - .1f ), .15f, .22f ); }
		Use( boards ? "planks" : "pile" ); foreach ( int k in new[] { -1, 1 } ) T( WOOD, E( a, da, k * (half + .02f), top - .25f ), E( b, db, k * (half + .02f), top - .25f ), .06f, .46f );
		if ( i == n - 1 ) { Use( boards ? "planks" : "pile" ); T( WOOD, E( b, db, -half - .05f, top - .27f ), E( b, db, half + .05f, top - .27f ), .06f, .42f ); }
		s = i; top += rise;
	}
	RopePosts( l, half + .16f, 2.4f, boards ? "plank2" : "post" ); RopePosts( l, -half - .16f, 2.4f, boards ? "plank2" : "post" );
}
// Raised boards over the dunes, from beach.cs, with rope on both sides
void DuneWalk( float half, Vector2[] pts )
{
	var c = Curve( pts, false, .3f ); int n = c.Count - 1; var p = Enumerable.Range( 0, n ).Select( i => (c[i] + c[i + 1]) / 2 ).ToArray(); var dir = Enumerable.Range( 0, n ).Select( i => (p[Math.Min( n - 1, i + 1 )] - p[Math.Max( 0, i - 1 )]).Normal ).ToArray(); var z = p.Select( ( q, i ) => new[] { -1f, -.5f, 0, .5f, 1f }.Max( o => Ground( q.x - dir[i].y * half * o, q.y + dir[i].x * half * o ) ) + .1f ).ToArray();
	for ( int pass = 0; pass < 6; pass++ ) { var y = (float[])z.Clone(); for ( int i = 1; i + 1 < n; i++ ) z[i] = MathF.Max( y[i], (y[i - 1] + y[i] + y[i + 1]) / 3 ); } z[0] -= .06f; z[n - 1] -= .06f;
	for ( int i = 0; i < n; i++ )
	{
		float w = (c[i + 1] - c[i]).Length, za = i == 0 ? z[0] : (z[i - 1] + z[i]) / 2, zb = i == n - 1 ? z[i] : (z[i] + z[i + 1]) / 2, h = half + Rr( -.02f, .02f ), u0 = R01(), v0 = .13f + R01() * .22f, g = w / 2 - .006f; Use( "plank2" ); var f = v3( dir[i].x, dir[i].y ); var s = v3( -f.y, f.x ); var o = v3( p[i].x, p[i].y ); Vector3 E( int a, int b, float t ) => o + f * (a * g) + s * (b * h) + Vector3.Up * ((a < 0 ? za : zb) - t);
		Vector2 C( Vector3 q ) => new( u0 + Vector3.Dot( q - o, s ) / 2.2f, v0 + (Vector3.Dot( q - o, f ) + (za - q.z) * .5f) / 2.2f ); void Q( Vector3 nn, params Vector3[] q ) { if ( Vector3.Dot( Vector3.Cross( q[1] - q[0], q[2] - q[0] ), nn ) < 0 ) Array.Reverse( q ); Face( WOOD, q, q.Select( C ).ToArray() ); }
		Q( Vector3.Up, E( -1, -1, 0 ), E( 1, -1, 0 ), E( 1, 1, 0 ), E( -1, 1, 0 ) ); foreach ( int k in new[] { -1, 1 } ) { Q( f * k, E( k, -1, 0 ), E( k, 1, 0 ), E( k, 1, .05f ), E( k, -1, .05f ) ); Q( s * k, E( -1, k, 0 ), E( 1, k, 0 ), E( 1, k, .05f ), E( -1, k, .05f ) ); }
	}
	for ( int i = 0; i + 4 < n; i += 5 ) { int j = Math.Min( n - 1, i + 5 ); foreach ( int k in new[] { -1, 1 } ) { Use( "pile" ); var a = v3( p[i].x - dir[i].y * k * (half - .1f), p[i].y + dir[i].x * k * (half - .1f), z[i] - .14f ); var b = v3( p[j].x - dir[j].y * k * (half - .1f), p[j].y + dir[j].x * k * (half - .1f), z[j] - .14f ); T( WOOD, a, b, .09f, .18f, false ); } }
	RopePosts( c, half + .14f, 3, "plank2" ); RopePosts( c, -half - .14f, 3, "plank2" );
}
// Split cedar shakes: raised, overlapping courses from the eaves a,b up to the top d,c
void Shakes( Vector3 a, Vector3 b, Vector3 c, Vector3 d )
{
	var n = Vector3.Cross( b - a, d - a ).Normal; if ( n.z < 0 ) n = -n; float run = ((d + c) / 2 - (a + b) / 2).Length, len = (b - a).Length; int rows = (int)MathF.Ceiling( run / .36f ), cols = Math.Max( 1, (int)MathF.Round( len / 1.3f ) ); Vector3 P( float u, float v, float h ) => Vector3.Lerp( Vector3.Lerp( a, b, u ), Vector3.Lerp( d, c, u ), v ) + n * h; Use( "shake" ); var down = (a - d).Normal;
	for ( int k = 0; k < rows; k++ ) for ( int i = 0; i < cols; i++ )
	{
		float v0 = (float)k / rows, v1 = MathF.Min( 1, (k + 1.12f) / rows ), sh = k % 2 * .5f / cols, u0 = i == 0 ? 0 : (float)i / cols + sh, u1 = i == cols - 1 ? 1 : (i + 1f) / cols + sh, s = R01() * 3, g = .13f + R01() * .2f, L = (u1 - u0) * len / 2.2f, h = .035f + R01() * .008f; Vector2[] C( float w ) => new Vector2[] { new( s, g ), new( s + L, g ), new( s + L, g + w ), new( s, g + w ) };
		void Q( Vector3 nn, Vector3[] p, Vector2[] t ) { if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), nn ) < 0 ) { Array.Reverse( p ); Array.Reverse( t ); } Face( WOOD, p, t ); }
		Q( n, new[] { P( u0, v0, h ), P( u1, v0, h ), P( u1, v1, .008f ), P( u0, v1, .008f ) }, C( .16f ) ); Q( down, new[] { P( u0, v0, .002f ), P( u1, v0, .002f ), P( u1, v0, h ), P( u0, v0, h ) }, C( .02f ) );
	}
}
void ShakeRoof( float w, float D, float eave, float pitch, float over, float ends, string gable )
{
	RoofX( 0, w, D, eave, pitch, over, ends, gable, WOOD, "shake" ); float rz = eave + D / 2 * pitch, e = eave - over * pitch; Shakes( v3( -ends, -over, e ), v3( w + ends, -over, e ), v3( w + ends, D / 2, rz ), v3( -ends, D / 2, rz ) ); Shakes( v3( w + ends, D + over, e ), v3( -ends, D + over, e ), v3( -ends, D / 2, rz ), v3( w + ends, D / 2, rz ) ); Use( "shake" ); T( WOOD, v3( -ends, D / 2, rz + .05f ), v3( w + ends, D / 2, rz + .05f ), .3f, .07f );
}
void Mat( float half, params Vector2[] pts )
{
	var l = Resample( pts, .3f ); Use( "mat" ); for ( int i = 0; i + 1 < l.Count; i++ )
	{
		var f = (l[i + 1] - l[i]).Normal; var s = new Vector2( -f.y, f.x ); var a = l[i] + f * .006f; var b = l[i] + f * .288f; float sink = .045f - .1f * Math.Clamp( (N1( i * .11f + pts[0].x ) - .66f) * 5, 0, 1 ), h = half + Rr( -.03f, .03f ), u0 = R01(), v0 = .13f + R01() * .22f;
		Vector3 E( Vector2 p, float o ) { var q = p + s * o; var m = p + s * (o * .5f); return v3( q.x, q.y, MathF.Max( Ground( q.x, q.y ), Ground( m.x, m.y ) - .02f ) + sink ); } var p0 = E( a, -h ); var p1 = E( b, -h ); var p2 = E( b, h ); var p3 = E( a, h ); var d = Vector3.Up * .09f; float len = h * 2 / 2.2f;
		void Q( Vector3 n, Vector3 a0, Vector3 a1, Vector3 a2, Vector3 a3, float w ) { var p = new[] { a0, a1, a2, a3 }; var t = new Vector2[] { new( u0, v0 ), new( u0, v0 + w ), new( u0 + len, v0 + w ), new( u0 + len, v0 ) }; if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), n ) < 0 ) { Array.Reverse( p ); Array.Reverse( t ); } Face( WOOD, p, t ); } var fw = v3( f.x, f.y ); Q( Vector3.Up, p0, p1, p2, p3, .13f ); Q( -fw, p0, p0 - d, p3 - d, p3, .04f ); Q( fw, p1, p1 - d, p2 - d, p2, .04f );
	}
}
// Finger post: brown boards with cut cream letters, read from the side that t faces; back repeats the text with the arrows turned
void Finger( float x, float y, Vector3 t, float h, bool both, params string[] rows )
{
	var a = Gp( x, y ); var n = v3( t.y, -t.x ); Use( "post" ); T( WOOD, a - Vector3.Up * .6f, a + Vector3.Up * h, .13f, .13f ); float w = rows.Max( q => LetterRun( q, .15f ) ) / 2 + .1f, top = h - .06f;
	foreach ( var q in rows ) { var o = a + Vector3.Up * (top - .13f); foreach ( int k in both ? new[] { 1, -1 } : new[] { 1 } ) { Use( "brown" ); T( WOOD, o + n * (k * .085f) - t * w, o + n * (k * .085f) + t * w, .035f, .25f ); var s = k > 0 ? q : new string( q.Select( e => e == '<' ? '>' : e == '>' ? '<' : e ).ToArray() ); Letters( "cut", PLAST, s, o + n * (k * .106f), t * k, .15f, .024f ); } top -= .28f; }
}
// Kit models placed in the part's own frame; their front looks along -y at yaw 0
GameObject Kl( string choices, float x, float y, float z, float yaw ) => KitAny( choices, Wd( v3( x, y, z ) ), yaw + turn, part );
void Tap( float x, float y, float yaw ) => KitAny( "fountain_drink_steps:sand fountain_drink_pillar:black fountain_drink_pillar", Gp( x, y, .01f ), yaw, part, 60 );
void LanternPost( float x, float y, float power ) { KitPut( "light_post_timber", Gp( x, y ), 90, part, "black" ); if ( power > 0 ) Glow( x + .5f, y, Ground( x, y ) + 1.7f, 9, power ); }

// ---- 1. Ground: one-way sand loop, entrance, parking for day visitors, footpaths
var loopPts = new[] { V2( -226, -884 ), V2( -233, -879.6f ), V2( -245, -878.5f ), V2( -262, -878.5f ), V2( -275, -880.5f ), V2( -283, -887 ), V2( -285, -896 ), V2( -281, -904.6f ), V2( -271, -909.6f ), V2( -257, -911 ), V2( -243, -911 ), V2( -231.6f, -907 ), V2( -226, -899 ), V2( -224.6f, -891 ) };
var sites = new (int no, float x, float y, float deg, int mir)[] { (1, -240, -871.8f, 90, 1), (2, -254.5f, -871.8f, 90, -1), (3, -268.5f, -872.4f, 95, 1), (4, -288.6f, -881.8f, 140, -1), (5, -291.9f, -897.2f, 183, 1), (6, -286.2f, -909.8f, 225, -1), (7, -271.4f, -916.7f, 262, 1), (8, -257, -917.9f, 270, -1), (9, -243, -917.8f, 270, 1), (10, -278.2f, -895.8f, 0, 1) };
Vector3 LODGE = v3( -233, -898, 13.78f ), WASH = v3( -262, -896, 12.86f );
if ( Part( "Loop Road", default, 0 ) )
{
	Lane( 1.85f, .059f, 1.1f, Curve( loopPts, true ), true ); Lane( 2.3f, .07f, 1.2f, Curve( new[] { V2( -196.6f, -881.4f ), V2( -203, -879.6f ), V2( -212, -878.9f ), V2( -219, -880.4f ), V2( -224.9f, -884.4f ) } ) );
	foreach ( var s in sites ) Patch( Fr( Gp( s.x, s.y ), s.deg, s.mir ), 5.3f, 4.3f, .037f );
	Patch( Fr( Gp( -219.4f, -894.6f ), 90 ), 7.4f, 4, .037f ); for ( int i = 0; i < 4; i++ ) { float y = -899.4f + i * 3.2f; Log( Gp( -216.6f, y - 1.1f, .1f ), Gp( -216.6f, y + 1.1f, .1f ), .15f, .14f ); } Lane( 1.7f, .048f, .8f, Curve( new[] { V2( -214.4f, -880.4f ), V2( -217.4f, -884.6f ), V2( -218.8f, -890 ) } ) ); // day parking, nose to the logs
	foreach ( var p in new[] { new[] { V2( -227, -892 ), V2( -229.6f, -892 ) }, new[] { V2( -239, -902.8f ), V2( -243, -902.2f ), V2( -249, -899.6f ), V2( -254.5f, -898.6f ) }, new[] { V2( -262, -898.8f ), V2( -267, -898 ), V2( -273.4f, -896.4f ) }, new[] { V2( -264.4f, -898.2f ), V2( -265.2f, -893 ), V2( -264, -887 ), V2( -262, -880.6f ) }, new[] { V2( -258, -898.8f ), V2( -258.6f, -904 ), V2( -258, -909 ) },
		new[] { V2( -232.4f, -909 ), V2( -231.6f, -911.4f ), V2( -230.6f, -913.4f ) }, new[] { V2( -286.6f, -890.6f ), V2( -291, -889.5f ), V2( -296, -888 ), V2( -300, -885.8f ) }, new[] { V2( -217, -887.4f ), V2( -211, -887.6f ), V2( -205, -888.4f ), V2( -201.6f, -889 ) } } ) Lane( .62f, .026f, .55f, Curve( p, false, 1.2f ), false, .25f );
	Done();
}
// The mouth on Strand Street is built by roads.cs.
// ---- 2. Ways out: steps over the ridge to Lighthouse Track, boards through the dunes to the sand, mats to the promenade, steps to Smugglers Track
if ( Part( "Trails", default, 0 ) )
{
	TrailSteps( .85f, false, new[] { V2( -230.6f, -913.4f ), V2( -229.2f, -918 ), V2( -226.3f, -925.6f ) } );
	TrailSteps( .95f, true, new[] { V2( -217.8f, -938.4f ), V2( -218.8f, -934.4f ), V2( -222.6f, -929 ) } );
	TrailSteps( .75f, false, new[] { V2( -300, -885.8f ), V2( -304, -883.2f ), V2( -307.8f, -880.6f ) } );
	DuneWalk( 1, new[] { V2( -217.7f, -938.7f ), V2( -217, -946 ), V2( -213.6f, -956 ), V2( -206, -966.6f ), V2( -198.4f, -975 ) } ); Mat( .95f, V2( -198.2f, -975.3f ), V2( -194.6f, -980 ), V2( -192, -986 ) );
	Mat( .9f, V2( -198.6f, -889.6f ), V2( -197.2f, -896 ), V2( -197.6f, -908 ), V2( -198.6f, -918 ), V2( -197.6f, -927 ), V2( -195.6f, -934.75f ) );
	Finger( -233.4f, -910.8f, v3( -.97f, .2f ), 2.1f, false, "^ BEACH", "^ HEADLAND" ); Finger( -203.6f, -886.8f, v3( -.98f, .1f ), 2.1f, true, "CAMP >", "< TOWN" ); Finger( -288, -888, v3( .3f, .95f ), 2, false, "^ SMUGGLERS", "TRACK" );
	Finger( -200.8f, -975.1f, v3( .6f, .8f ), 2, false, "^ CAMP" ); Done();
}
// ---- 3. Trailhead on the crest: lookout over the beach with bench and trail board
if ( Part( "Trailhead Lookout", v3( -226.9f, -933.6f, 18.36f ), 50 ) )
{
	const float PW = 4.4f, PD = 2.7f; float yy = .25f; Planks( "plank2", -PW / 2, PW / 2, -PD, yy, 0, .2f ); foreach ( float x in new[] { -PW / 2 + .12f, 0, PW / 2 - .12f } ) { foreach ( float y in new[] { -PD + .15f, -.5f } ) Pile( x, y, -.2f, .18f ); Use( "pile" ); B( WOOD, x - .05f, -PD, -.22f, x + .05f, yy, -.05f ); }
	Use( "plank2" ); foreach ( float x in new[] { -PW / 2 + .06f, PW / 2 - .06f } ) foreach ( float y in new[] { -PD + .06f, -PD / 2, -.1f } ) T( WOOD, v3( x, y, -.2f ), v3( x, y, 1.05f ), .1f, .1f ); T( WOOD, v3( 0, -PD + .06f, -.2f ), v3( 0, -PD + .06f, 1.05f ), .1f, .1f );
	foreach ( float z in new[] { .5f, 1.02f } ) { T( WOOD, v3( -PW / 2, -PD + .06f, z ), v3( PW / 2, -PD + .06f, z ), .07f, .09f ); foreach ( float x in new[] { -PW / 2 + .06f, PW / 2 - .06f } ) T( WOOD, v3( x, -PD, z ), v3( x, -.05f, z ), .07f, .09f ); }
	Kl( "bench_timber_heavy:silver", 0, -1.8f, 0, 0 ); Done();
}
if ( Part( "Trailhead Board", default, 0 ) )
{	// stands beside the crossing, facing the way up from the camp
	var t = v3( .64f, .77f ); var n = v3( t.y, -t.x ); t = -t; n = -n; var a = Gp( -229.6f, -930.2f + 3.2f ); foreach ( int k in new[] { -1, 1 } ) Log( Gp( a.x + t.x * k * 1.15f, a.y + t.y * k * 1.15f, -.6f ), v3( a.x + t.x * k * 1.15f, a.y + t.y * k * 1.15f, a.z + 2.3f ), .1f, .09f ); Use( "brown" ); var o = a + Vector3.Up * 1.55f; T( WOOD, o - t * 1.3f, o + t * 1.3f, .06f, 1.15f ); Use( "shake" ); T( WOOD, a + Vector3.Up * 2.34f - t * 1.5f, a + Vector3.Up * 2.34f + t * 1.5f, .5f, .07f );
	foreach ( var (k, rows) in new[] { (1, new[] { "TRAILHEAD", "HEADLAND AND LIGHT >", "^ BEACH", "< TOWN" }), (-1, new[] { "TRAILHEAD", "< HEADLAND AND LIGHT", "^ CAMP AND SMUGGLERS", "TOWN >" }) } ) for ( int i = 0; i < 4; i++ ) Letters( "cut", PLAST, rows[i], o + n * (k * .034f) + Vector3.Up * (.38f - i * .26f), t * k, i == 0 ? .19f : .125f, i == 0 ? .03f : .02f ); Done();
}
// ---- 4. Entrance: carved sign in a stone bed, road signs
if ( Part( "Entrance", default, 0 ) )
{
	var n = v3( .94f, .34f ); var t = v3( -.34f, .94f ); var a = Gp( -205.4f, -872.6f ); Use( "stonework" ); T( ROCK, a - t * 2.7f + Vector3.Up * .1f, a + t * 2.7f + Vector3.Up * .1f, .95f, .9f ); foreach ( int k in new[] { -1, 1 } ) { var p = a + t * (k * 2.25f); Log( p - Vector3.Up * .3f, p + Vector3.Up * 2.75f, .17f, .14f ); } Log( a + t * -2.85f + Vector3.Up * 2.62f, a + t * 2.85f + Vector3.Up * 2.62f, .13f, .12f );
	Use( "barkwall" ); foreach ( var (z, h) in new[] { (.86f, .3f), (1.17f, .3f), (1.48f, .3f), (1.95f, .62f) } ) { var o = a + Vector3.Up * z; T( WOOD, o - t * 2.05f, o + t * 2.05f, .09f, h ); } foreach ( int k in new[] { 1, -1 } ) { var s = t * k; var f = a + n * (k * .052f); Letters( "cut", PLAST, "SABLE DUNES", f + Vector3.Up * 1.95f, s, .4f, .062f ); Letters( "cut", PLAST, "STATE BEACH", f + Vector3.Up * 1.48f, s, .22f, .04f ); Letters( "cut", PLAST, "CAMPGROUND", f + Vector3.Up * 1.17f, s, .22f, .04f ); }
	Finger( -209.4f, -875.8f, v3( -.05f, 1 ), 1.7f, false, "SITES 1 TO 11 >", "< DAY USE", "5 MPH" ); Finger( -228.6f, -879.4f, v3( -.5f, .87f ), 1.6f, false, "ONE WAY >" ); Finger( -222.2f, -886.6f, v3( 1, -.1f ), 1.7f, false, "EXIT >" );
	// brown sign on Breaker Road, before the turn into town
	var b = v3( -176.5f, -839.9f, 17.55f ); foreach ( int k in new[] { -1, 1 } ) { Use( "post" ); T( WOOD, Gp( b.x, b.y + k * .9f, -.7f ), b + v3( 0, k * .9f, 2.35f ), .12f, .12f ); } Use( "brown" ); T( PLAST, b + v3( .08f, -1.2f, 1.75f ), b + v3( .08f, 1.2f, 1.75f ), .04f, 1.05f ); Letters( "cut", PLAST, "SABLE DUNES", b + v3( .105f, 0, 2.02f ), Yp, .22f, .034f ); Letters( "cut", PLAST, "< CAMPGROUND", b + v3( .105f, 0, 1.55f ), Yp, .19f, .03f ); Done();
}
// ---- 5. Ranger kiosk; its window is on the driver's side
if ( Part( "Ranger Kiosk", v3( -210.4f, -882.1f, 14.14f ), 180 ) )
{
	const float KW = 3, KD = 2.8f, W = .14f, EV = 2.62f, C1 = 2.5f; var A = v3( 0, 0 ); var R = v3( KW, 0 ); var K = v3( KW, KD ); var L = v3( 0, KD ); Use( "stonework" ); Box( ROCK, v3( -.1f, -.1f, -.5f ), v3( KW + .1f, KD + .1f, -.02f ) );
	Open( A, Xp, .5f, 2.5f, 1.02f, 2.05f, W ); Lining( A, Xp, "trim", PAINTW, .5f, 2.5f, 1.02f, 2.05f, W, true ); Casing( A, Xp, "trim", PAINTW, .5f, 2.5f, 1.02f, 2.05f, 0, .04f, .09f, true ); Use( "raw" ); B( WOOD, .4f, -.32f, .97f, 2.6f, .3f, 1.015f ); Door( K, Xm, .35f, 1.1f, 0, 2.2f, W, "trim", PAINTW, true, "wooden_door_01b", false, 95, teal2 ); Win( R, Yp, .8f, 1, 1.1f, .95f, W ); Win( L, Ym, .8f, 1, 1.1f, .95f, W );
	foreach ( var (a, t, l) in new[] { (A, Xp, KW), (R, Yp, KD), (K, Xm, KW), (L, Ym, KD) } ) { Use( "barkwall" ); Boards( WOOD, a, t, l, -.02f, _ => EV - .06f, .25f ); } foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (KW, 0, 1, -1), (0, KD, -1, 1), (KW, KD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, 0, EV - .05f, .1f );
	Room( W, W, KW - W, KD - W, 0, C1, "paper", WOOD, FLOORW ); ShakeRoof( KW, KD, EV, .5f, .55f, .4f, "barkwall" ); Use( "brown" ); B( WOOD, .55f, -.62f, 2.42f, 2.45f, -.56f, 2.74f ); Letters( "cut", PLAST, "RANGER", v3( 1.5f, -.626f, 2.58f ), Xp, .2f, .034f );
	Counter( v3( KW - W - .04f, .85f ), Xm, 2.64f, .5f, .92f, "sage", WOOD, 0 ); Pl( "wooden_chair", .75f, 1.35f, 0, 60 ); Use( "raw" ); B( WOOD, W, 1.1f, 1.5f, W + .03f, 2.2f, 1.95f ); Use( "steel" ); for ( int i = 0; i < 10; i++ ) if ( i != 3 ) B( GALV, W + .03f, 1.2f + i % 5 * .2f, 1.8f - i / 5 * .2f, W + .05f, 1.24f + i % 5 * .2f, 1.88f - i / 5 * .2f );
	Kl( "light_flush:bronze", 1.5f, 1.5f, C1, 0 ); Glow( 1.5f, 1.5f, C1 - .5f, 6, 1.2f ); Done();
}
// ---- 6. Dunes Lodge: one open hall of about 11.6 x 9.6 m for players, porch to the road, deck to the sea side
if ( Part( "Dunes Lodge", LODGE, 90 ) )
{
	const float LW = 12, LD = 10, W = .2f, EV = 3.55f, C1 = 3.35f; var A = v3( 0, 0 ); var R = v3( LW, 0 ); var K = v3( LW, LD ); var L = v3( 0, LD ); Use( "stonework" ); Box( ROCK, v3( -.06f, -.06f, -1.9f ), v3( LW + .06f, LD + .06f, -.03f ) );
	void Pair( Vector3 a, Vector3 t, float s0 ) { const float w = 2.2f, h = 2.25f; Open( a, t, s0, s0 + w, 0, h, W ); Lining( a, t, "trim", PAINTW, s0, s0 + w, 0, h, W, false ); Casing( a, t, "trim", PAINTW, s0, s0 + w, 0, h, 0, .035f, .1f, true ); Casing( a, t, "trim", PAINTW, s0, s0 + w, 0, h, -W - .025f, -W, .1f, false ); var n = v3( t.y, -t.x ); foreach ( bool e in new[] { false, true } ) { var hinge = a + t * (e ? s0 + w - .03f : s0 + .03f) - n * (W - .03f); var shut = e ? -t : t; float g = 95 * MathF.PI / 180; var dir = shut * MathF.Cos( g ) - n * MathF.Sin( g ); float open = MathF.Atan2( dir.x, -dir.y ) * 180 / MathF.PI; Hinge( Pl( "wooden_door_01b", hinge.x, hinge.y, .01f, open, 1.06f / 1.21f, true, teal2 ), MathF.Atan2( shut.x, -shut.y ) * 180 / MathF.PI - open ); } }
	Pair( A, Xp, 4.9f ); Pair( L, Ym, 5.4f ); foreach ( float s in new[] { 1.2f, 8.8f } ) Win( A, Xp, s, .85f, 2, 1.45f, W, "trim", PAINTW, true, 3 ); foreach ( float s in new[] { 1.4f, 8f } ) { Win( L, Ym, s, .85f, 1.3f, 1.45f, W ); } foreach ( float s in new[] { 1.6f, 6.4f } ) Win( R, Yp, s, .85f, 1.6f, 1.45f, W ); foreach ( float s in new[] { 1.4f, 8.8f } ) Win( K, Xm, s, .85f, 1.8f, 1.45f, W );
	foreach ( var (a, t, l) in new[] { (A, Xp, LW), (R, Yp, LD), (K, Xm, LW), (L, Ym, LD) } ) { Use( "barkwall" ); Boards( WOOD, a, t, l, -.05f, _ => EV - .06f, .3f ); } foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (LW, 0, 1, -1), (0, LD, -1, 1), (LW, LD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, -.03f, EV - .05f, .15f );
	Room( W, W, LW - W, LD - W, 0, C1, "paper", PLAST, FLOORW ); Use( "pile" ); foreach ( float x in new[] { 2.4f, 4.8f, 7.2f, 9.6f } ) B( WOOD, x - .1f, W, C1 - .26f, x + .1f, LD - W, C1 - .01f ); ShakeRoof( LW, LD, EV, .42f, .55f, .5f, "barkwall" );
	// stone hearth and chimney on the forest side
	Use( "stonework" ); float hb = LD - W, hf = hb - .65f; Box( ROCK, v3( 5, hf, 0 ), v3( 5.45f, hb, 1.25f ) ); Box( ROCK, v3( 6.55f, hf, 0 ), v3( 7, hb, 1.25f ) ); Box( ROCK, v3( 5, hf, 1.25f ), v3( 7, hb, C1 - .01f ) ); Box( ROCK, v3( 4.8f, hf - .5f, 0 ), v3( 7.2f, hf, .09f ) ); Box( ROCK, v3( 5.1f, LD + .02f, -1.9f ), v3( 6.9f, LD + .85f, 4.2f ) ); Box( ROCK, v3( 5.4f, LD + .06f, 4.2f ), v3( 6.6f, LD + .8f, 6.5f ) ); Box( ROCK, v3( 5.3f, LD - .02f, 6.5f ), v3( 6.7f, LD + .9f, 6.68f ) ); Use( "dark" ); Box( ROCK, v3( 5.45f, hb - .06f, 0 ), v3( 6.55f, hb - .01f, 1.25f ) ); Use( "pile" ); B( WOOD, 4.75f, hf - .16f, 1.3f, 7.25f, hf + .02f, 1.45f );
	Log( v3( 5.65f, hb - .3f, .1f ), v3( 6.35f, hb - .26f, .1f ), .08f, .07f ); Log( v3( 5.7f, hb - .42f, .1f ), v3( 6.3f, hb - .45f, .1f ), .07f, .07f );
	// porch and side deck
	const float PD = 2.7f, SD = 3.4f; Planks( "plank2", -SD, LW + .3f, -PD, -.03f, -.01f, .2f ); Planks( "plank2", -SD, -.05f, -.02f, LD, -.01f, .2f, false ); Use( "pile" ); B( WOOD, -SD, -PD - .04f, -.3f, LW + .3f, -PD + .02f, -.02f ); B( WOOD, -SD - .04f, -PD, -.3f, -SD + .02f, LD, -.02f ); B( WOOD, LW + .26f, -PD, -.3f, LW + .32f, -.03f, -.02f ); B( WOOD, -SD, LD - .04f, -.3f, 0, LD + .02f, -.02f );
	foreach ( float x in new[] { -SD + .15f, 0, 4, 8, 12.1f } ) Pile( x, -PD + .15f, -.06f, .2f ); foreach ( float y in new[] { 1.5f, 5.6f, 9.8f } ) Pile( -SD + .15f, y, -.06f, .2f );
	foreach ( float x in new[] { -.1f, 4, 8, 12.1f } ) Log( v3( x, -PD + .15f, -.02f ), v3( x, -PD + .15f, 2.6f ), .11f, .1f ); Use( "pile" ); B( WOOD, -.4f, -PD + .06f, 2.58f, 12.4f, -PD + .24f, 2.76f ); Use( "shake" ); Shakes( v3( -.5f, -PD - .3f, 2.82f ), v3( 12.5f, -PD - .3f, 2.82f ), v3( 12.5f, -.03f, 3.2f ), v3( -.5f, -.03f, 3.2f ) ); Roof( SHINGLE, Up3( v3( -.5f, -PD - .3f, 2.82f ), v3( 12.5f, -PD - .3f, 2.82f ), v3( 12.5f, -.03f, 3.2f ), v3( -.5f, -.03f, 3.2f ) ), Xp, .08f, WOOD, WOOD );
	void Rail( Vector3 a, Vector3 b ) { Use( "plank2" ); int c = Math.Max( 1, (int)MathF.Round( (b - a).Length / 1.8f ) ); for ( int i = 0; i <= c; i++ ) { var p = Vector3.Lerp( a, b, (float)i / c ); T( WOOD, p - Vector3.Up * .2f, p + Vector3.Up * 1f, .09f, .09f ); } T( WOOD, a + Vector3.Up * 1.03f, b + Vector3.Up * 1.03f, .14f, .05f ); foreach ( float z in new[] { .3f, .65f } ) Rope( a + Vector3.Up * z, b + Vector3.Up * z, .03f ); }
	Rail( v3( -SD + .1f, -PD + .1f ), v3( 4.4f, -PD + .1f ) ); Rail( v3( 7.6f, -PD + .1f ), v3( 12.2f, -PD + .1f ) ); Rail( v3( 12.2f, -PD + .1f ), v3( 12.2f, -.1f ) ); Rail( v3( -SD + .1f, -PD + .1f ), v3( -SD + .1f, 5 ) ); Rail( v3( -SD + .1f, 7 ), v3( -SD + .1f, LD - .05f ) ); Rail( v3( -SD + .1f, LD - .05f ), v3( -.1f, LD - .05f ) );
	float g1 = G( 6, -PD - .5f ), g2 = G( -SD - 1f, 6 ); int r1 = Math.Max( 2, (int)MathF.Ceiling( -g1 / .17f ) ), r2 = Math.Max( 2, (int)MathF.Ceiling( -g2 / .17f ) ); Down( v3( 6, -PD, -.01f ), Ym, 2.8f, r1, -g1 / r1, .34f, "plank2" ); Down( v3( -SD, 6, -.01f ), Xm, 1.8f, r2, -g2 / r2, .32f, "plank2" );
	Use( "brown" ); B( WOOD, 3.6f, -PD - .37f, 2.86f, 8.4f, -PD - .3f, 3.34f ); foreach ( float x in new[] { 4.2f, 7.8f } ) B( WOOD, x - .04f, -PD - .3f, 2.8f, x + .04f, -PD + .1f, 2.92f ); Letters( "cut", PLAST, "DUNES LODGE", v3( 6, -PD - .378f, 3.1f ), Xp, .3f, .048f );
	Kl( "bench_plank:grey", 2.2f, -.62f, 0, 3 ); Kl( "chair_adirondack:weathered", 9.2f, -1.1f, 0, 14 ); Kl( "chair_adirondack:turq", 10.6f, -1f, 0, -17 ); Kl( "bin_square:white", 7.9f, -.35f, 0, 0 ); // under the window, looking at the road
	{ float g = G( LW + .5f, 1.9f ) + .02f; Kl( "logpile_long:grey", LW + .46f, 1.9f, g, 90 ); Kl( "logpile_short:dark", LW + .46f, 3.5f, G( LW + .5f, 3.5f ) + .02f, 88 ); Kl( "axe_stump:old", LW + 1.7f, 3.2f, G( LW + 1.7f, 3.2f ) + .01f, 30 ); }
	foreach ( float x in new[] { 3.6f, 8.4f } ) { KitPut( "light_wagon_s", Wd( v3( x, 5, C1 ) ), 20 + turn, part ); Glow( x, 5, C1 - .5f, 10, 1.5f ); } Kl( "lantern_barn:black", 6, -.036f, 2.66f, 0 ); Glow( 5.4f, -1.4f, 2.3f, 7, 1 ); Done();
}
// ---- 7. Wash house: women, men, sinks, and rinse showers with pale screens on the side of the beach path
if ( Part( "Wash House", WASH, 0 ) )
{
	const float RW = 8.4f, RD = 5, FF = .02f, C1 = 2.6f, EV = 2.8f, W = .2f; var A = v3( 0, 0 ); var R = v3( RW, 0 ); var K = v3( RW, RD ); var L = v3( 0, RD ); Use( "path" ); Box( CONC, v3( -.6f, -1.9f, -.6f ), v3( RW + 3.4f, 0, 0 ) ); Box( CONC, v3( RW, 0, -.6f ), v3( RW + 3.4f, 3.6f, 0 ) ); for ( int i = 0; i < 12; i++ ) { float a = -.6f + i * 1.0334f, b = a + 1.0334f; Vector3 E( float s, int q ) { float y = -2.9f - N1( q * .7f ) * .5f; return v3( s, y, G( s, y ) - .06f ); } F( CONC, Vector3.Up, v3( a, -1.9f, 0 ), v3( b, -1.9f, 0 ), E( b, i + 1 ), E( a, i ) ); }
	Use( "stonework" ); Box( ROCK, v3( -.05f, -.05f, -.6f ), v3( RW + .05f, RD + .05f, -.005f ) ); Door( A, Xp, .7f, 1.1f, 0, 2.25f, W, "trim", PAINTW, false, "wooden_door_01b", false, 95, teal2 ); Door( A, Xp, RW - 1.8f, 1.1f, 0, 2.25f, W, "trim", PAINTW, false, "wooden_door_01b", true, 95, teal2 ); Win( K, Xm, 1.2f, 1.75f, 1.6f, .6f, W ); Win( K, Xm, RW - 2.8f, 1.75f, 1.6f, .6f, W );
	foreach ( var (a, t, l) in new[] { (A, Xp, RW), (R, Yp, RD), (K, Xm, RW), (L, Ym, RD) } ) { Use( "washwall" ); Boards( WOOD, a, t, l, .0f, _ => EV - .06f, .28f ); } foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (RW, 0, 1, -1), (0, RD, -1, 1), (RW, RD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, 0, EV - .05f, .13f ); ShakeRoof( RW, RD, EV, .4f, .6f, .4f, "washwall" );
	Use( "brown" ); foreach ( var (x, s) in new[] { (2.64f, "WOMEN"), (RW - 2.64f, "MEN") } ) { Use( "brown" ); B( WOOD, x - .58f, -.11f, 1.6f, x + .58f, -.05f, 1.92f ); Letters( "cut", PLAST, s, v3( x, -.116f, 1.76f ), Xp, .2f, .034f ); }
	foreach ( int q in new[] { 0, 1 } )
	{
		float a = q == 0 ? W : RW / 2 + .06f, b = q == 0 ? RW / 2 - .06f : RW - W, i0 = q == 0 ? a : b, sg = q == 0 ? 1 : -1; Room( a, W, b, RD - W, FF, C1, "white", TILEW, TILEB, false ); float X( float d ) => i0 + sg * d; void Bz( string m, float d0, float y0, float z0, float d1, float y1, float z1 ) => Box( m, v3( MathF.Min( X( d0 ), X( d1 ) ), y0, z0 ), v3( MathF.Max( X( d0 ), X( d1 ) ), y1, z1 ) );
		Use( "sage" ); foreach ( float d in new[] { 1.4f, 2.8f } ) Bz( PLAST, d - .02f, 3.25f, .17f, d + .02f, RD - W, 1.95f ); foreach ( float d in new[] { .02f, 1.42f } ) Bz( PLAST, d, 3.21f, .17f, d + .3f, 3.25f, 1.95f ); foreach ( float d in new[] { .7f, 2.1f } ) Pl( "toilet_a", X( d ), RD - W - .54f, FF, -90 );
		Use( "path" ); Bz( CONC, 3.42f, .7f, .72f, 3.93f, 2.9f, .88f ); Use( "steel" ); Bz( CEILM, 3.905f, .9f, 1.2f, 3.925f, 2.7f, 1.95f ); foreach ( float y in new[] { 1.2f, 1.8f, 2.4f } ) { Rod( GALV, v3( X( 3.82f ), y, .88f ), v3( X( 3.82f ), y, 1.08f ), .016f ); Rod( GALV, v3( X( 3.82f ), y, 1.08f ), v3( X( 3.65f ), y, 1.05f ), .014f ); } KitPut( "light_tube", Wd( v3( X( 1.9f ), 1.98f, C1 ) ), turn, part ); Glow( X( 1.9f ), 2, C1 - .4f, 6, 1.1f, true );
	}
	KitPut( "shower_teak", Wd( v3( RW + .95f, 2.75f, 0 ) ), turn, part, "silver" ); KitPut( "shower_teak", Wd( v3( RW + 2.35f, 2.75f, 0 ) ), turn, part, "silver" ); Kl( "bin_hooded:grey", RW / 2, -.35f, 0, 0 );
	Use( "plank2" ); for ( int i = 0; i < 7; i++ ) { B( WOOD, RW + .1f, 3.44f, .25f + i * .25f, RW + 3.3f, 3.47f, .47f + i * .25f ); B( WOOD, RW + 3.27f, 1.2f, .25f + i * .25f, RW + 3.3f, 3.44f, .47f + i * .25f ); } foreach ( var (x, y) in new[] { (RW + .15f, 3.52f), (RW + 1.7f, 3.52f), (RW + 3.36f, 3.5f), (RW + 3.36f, 1.25f) } ) T( WOOD, v3( x, y, -.5f ), v3( x, y, 2.05f ), .1f, .1f ); Done();
}
// ---- 8. What the sites share: map board, bins, taps, lanterns on the way to the wash house
if ( Part( "Services", default, 0 ) )
{
	Tap( -266.6f, -883.4f, 180 ); Tap( -263.4f, -907.2f, 0 ); Tap( -248.4f, -907.6f, 0 ); LanternPost( -266.6f, -894.4f, .9f ); LanternPost( -247.4f, -897.6f, .9f );
	// slatted store for the bins at the way out, where everybody passes
	var f = Fr( Gp( -219.6f, -874.6f ), 0 ); Use( "washwall" ); for ( int i = 0; i < 6; i++ ) { float z = .1f + i * .22f; Tb( f, WOOD, -1.7f, 1f, z, 1.7f, 1.04f, z + .18f ); foreach ( float x in new[] { -1.7f, 1.66f } ) T( WOOD, f( x + .02f, -.35f, z + .09f ), f( x + .02f, 1f, z + .09f ), .04f, .18f ); } foreach ( var (x, y) in new[] { (-1.7f, 1.05f), (1.7f, 1.05f), (-1.7f, -.35f), (1.7f, -.35f), (0f, 1.05f) } ) T( WOOD, f( x, y, -.5f ), f( x, y, 1.5f ), .1f, .1f ); foreach ( var (x, c) in new[] { (-1f, "white"), (0f, "green"), (1f, "grey") } ) KitPut( "bin_slatted", f( x, .45f, .01f ), 0, part, c ); // one colour for each kind of waste
	KitPut( "rack_hoops", Gp( -229.1f, -896 ), 90, part, "green" ); KitPut( "bicycle_cruiser", Gp( -229.1f, -896.4f ), 88, part, "foam" ); KitPut( "bicycle_trail", Gp( -229.2f, -895.4f ), 93, part, "coral" ); // riders have gone into the lodge
	KitPut( "notice_board", Gp( -243.6f, -904.4f ), 172, part, "dark" ); KitPut( "bin_basket", Gp( -216.4f, -888.4f ), 90, part, "grey" ); KitPut( "driftwood_root", Gp( -195.7f, -984.6f ), 35, part );
	// map: north is up, drawn from the real positions
	var n = v3( .83f, .56f ); var t = v3( -.56f, .83f ); var a = Gp( -230.2f, -884.1f ); KitPut( "map_board", a, Toward( n ), part );
	const float S = 1.84f / 124; Vector3 Mp( float x, float y, float d ) => a + n * d + t * ((x + 246) * S) + Vector3.Up * (1.42f + (y + 914) * S); void Mq( string st, float d, params Vector2[] p ) { Use( st ); F( PLAST, n, p.Select( q => Mp( q.x, q.y, d ) ).ToArray() ); } void Ml( string st, float d, float w, List<Vector2> l ) { for ( int i = 0; i + 1 < l.Count; i++ ) { var e = (l[i + 1] - l[i]).Normal; var s = new Vector2( -e.y, e.x ) * w; Mq( st, d, l[i] - s, l[i + 1] - s, l[i + 1] + s, l[i] + s ); } }
	Mq( "mapbg", .034f, V2( -308, -960 ), V2( -184, -960 ), V2( -184, -866 ), V2( -308, -866 ) ); Mq( "mapsea", .037f, V2( -250, -960 ), V2( -184, -960 ), V2( -184, -950 ), V2( -215, -954 ) ); Mq( "mapgreen", .037f, V2( -308, -960 ), V2( -298, -960 ), V2( -296, -930 ), V2( -299, -900 ), V2( -297, -866 ), V2( -308, -866 ) );
	Ml( "brown", .04f, .9f, Curve( loopPts, true, 4 ) ); Ml( "brown", .04f, 1.1f, new() { V2( -188, -868 ), V2( -196, -882 ), V2( -207, -903 ), V2( -222, -925 ), V2( -237, -940 ), V2( -257, -953 ) } ); Ml( "coral", .043f, .45f, new() { V2( -232, -909 ), V2( -226, -926 ), V2( -218, -938 ), V2( -212, -953 ) } ); Ml( "coral", .043f, .45f, new() { V2( -217, -887 ), V2( -199, -889 ), V2( -199, -934 ) } ); Ml( "brown", .04f, .7f, new() { V2( -196, -882 ), V2( -212, -879 ), V2( -226, -884 ) } );
	foreach ( var s in sites ) Letters( "navy", PLAST, s.no.ToString(), Mp( s.x, s.y, .046f ), t, .062f, .011f ); Mq( "coral", .044f, V2( -243, -898 ), V2( -233, -898 ), V2( -233, -886 ), V2( -243, -886 ) ); Mq( "canvasB", .044f, V2( -262, -896 ), V2( -253, -896 ), V2( -253, -891 ), V2( -262, -891 ) ); Letters( "cut", PLAST, "YOU ARE CAMPING BY THE SEA", a + n * .034f + Vector3.Up * 2.2f, t, .07f, .011f ); Letters( "navy", PLAST, "11 CLOSED", Mp( -289, -951, .046f ), t, .05f, .009f ); Letters( "navy", PLAST, "TOWN", Mp( -191, -905, .046f ), t, .055f, .01f ); Done();
}
// ---- 9. Sites: worn clearing, table, fire ring, numbered post and a log edge; half of them are taken
void Table( Func<float, float, float, Vector3> f, float x, float y, string kind ) { var o = f( x, y, 0 ); var d = f( 1, 0, 0 ) - f( 0, 0, 0 ); KitAny( kind, Gp( o.x, o.y, .035f ), MathF.Atan2( d.y, d.x ) * 57.29578f + Rr( -5, 5 ), part, 32 ); }
void Ring( Func<float, float, float, Vector3> f, float x, float y ) { var o = f( x, y, 0 ); KitAny( "firepit_bowl firepit_bowl:black firebowl_stone firepit_bowl:steel firebowl_stone:dark", Gp( o.x, o.y, .035f ), Rr( 0, 360 ), part, 32 ); }
// a seat at (x, y) turned to look at the point (tx, ty) of the same frame
void Seat( Func<float, float, float, Vector3> f, float x, float y, float tx, float ty, string kind ) { var o = f( x, y, 0 ); var d = f( tx, ty, 0 ) - o; KitAny( kind, Gp( o.x, o.y, .035f ), MathF.Atan2( d.y, d.x ) * 57.29578f + 90 + Rr( -8, 8 ), part, 24 ); }
// yaw that turns the front of a kit model (its -y) along d
float Toward( Vector3 d ) => MathF.Atan2( d.y, d.x ) * 57.29578f + 90;
void NumberPost( Func<float, float, float, Vector3> f, float x, float y, string no ) { var o = f( x, y, 0 ); o = Gp( o.x, o.y ); var n = (f( -1, 0, 0 ) - f( 0, 0, 0 )).Normal; KitPut( "post_number", o, Toward( n ), part ); foreach ( int k in new[] { 1, -1 } ) { var t = v3( -n.y, n.x ) * k; Letters( "cut", PLAST, no, o + n * (k * .124f) + Vector3.Up * .88f, t, .19f, .034f ); } }
void Bedroll( Func<float, float, float, Vector3> f, float x, float y, string version ) => KitPut( "sleeping_bag", f( x, y, .02f ), Toward( f( -1, 0, 0 ) - f( 0, 0, 0 ) ), part, version );
// tents open towards -x of the site, like the way in
void Tent( string kind, Func<float, float, float, Vector3> f, string version, float scale = 1, float swing = 0 ) => KitPut( kind, f( 0, 0, 0 ), Toward( f( -1, 0, 0 ) - f( 0, 0, 0 ) ) + swing, part, version, scale );
void Ice( Func<float, float, float, Vector3> f, float x, float y, string kind ) { var g = f( x, y, 0 ); KitAny( kind, Gp( g.x, g.y, .03f ), Toward( f( 0, -1, 0 ) - f( 0, 0, 0 ) ) + 12, part ); }
foreach ( var group in new[] { ("Sites North", new[] { 1, 2, 3 }), ("Sites West", new[] { 4, 5, 6, 10 }), ("Sites South", new[] { 7, 8, 9 }) } )
{
	if ( !Part( group.Item1, default, 0 ) ) continue;
	foreach ( int no in group.Item2 )
	{
		var s = sites[no - 1]; var f = Fr( Gp( s.x, s.y, .03f ), s.deg, s.mir ); bool used = no is 1 or 3 or 5 or 6 or 8; Table( f, -1.4f, -2.2f, "picnic_long:grey picnic_round:sand picnic_long:dark picnic_long:green" ); Ring( f, 1.7f, -2 ); NumberPost( f, -3.7f, -3.5f, no.ToString() );
		foreach ( var (a, b) in new[] { (-52f, -12f), (8f, 50f) } ) { Vector3 E( float d ) { var q = f( 5.35f * MathF.Cos( d * MathF.PI / 180 ), 4.4f * MathF.Sin( d * MathF.PI / 180 ), 0 ); return Gp( q.x, q.y, .06f ); } Log( E( a ), E( b ), .15f, .13f ); } // half sunk logs hold the level ground at the back
		const string STUMPS = "stool_stump:grey stool_stump:dark", LOGS = "bench_log_whole:grey bench_log_split:dark bench_log_split:grey bench_log_whole:dark"; void Sit( float x, float y, string kind ) => Seat( f, x, y, 1.7f, -2, kind );
		if ( !used ) Sit( 3.1f, -2, LOGS ); else if ( no == 1 ) { Sit( 3, -1.8f, "chair_adirondack:weathered" ); Sit( 2.2f, -3.3f, "chair_adirondack:butter" ); var g = f( -.1f, -3.7f, 0 ); KitPut( "grill_kettle", Gp( g.x, g.y, .035f ), s.deg + 180, part, "red" ); } else if ( no == 8 ) { Sit( 3, -2.1f, "chair_beach_sling:coral" ); Sit( 2.3f, -3.3f, "chair_beach_sling:navy" ); var g = f( -.1f, -3.7f, 0 ); KitPut( "grill_kettle", Gp( g.x, g.y, .035f ), s.deg + 180, part, "navy" ); }
		else if ( no == 3 ) { Sit( 3.1f, -1.8f, "chair_log:bark" ); Sit( 2.3f, -3.3f, "chair_log:grey" ); } else if ( no == 5 ) { Sit( 3.1f, -2, LOGS ); Sit( 1.7f, -3.4f, STUMPS ); var g = f( -.4f, 4, 0 ); KitPut( "bicycle_trail", Gp( g.x, g.y, .03f ), 60, part, "green" ); } else { Sit( 2.9f, -2.5f, STUMPS ); Sit( 2.4f, -.8f, STUMPS ); Sit( 1.5f, -3.4f, STUMPS ); }
		float gz( float x, float y ) { var q = f( x, y, 0 ); return Ground( q.x, q.y ); } Func<float, float, float, Vector3> At( float x, float y, float turnBy, float lift = .03f ) { var q = f( x, y, 0 ); return Fr( Gp( q.x, q.y, lift ), s.deg + turnBy, s.mir ); }
		if ( no == 1 )
		{	// the host's trailer, nose to the road, awning over the living side
			var q = At( .5f, 2f, 0, 0 ); q = Fr( v3( q( 0, 0, 0 ).x, q( 0, 0, 0 ).y, MathF.Max( gz( -1, 2 ), gz( 2, 2 ) ) + .02f ), s.deg, s.mir ); var door = Toward( q( 0, -1, 0 ) - q( 0, 0, 0 ) ); KitPut( "trailer_camper", q( 0, 0, 0 ), door, part, null ); KitPut( "awning_camp", q( .05f, -1f, 2.2f ), door, part, "navy" ); Finger( f( -4f, 3.6f, 0 ).x, f( -4f, 3.6f, 0 ).y, v3( 1, 0 ), 1.5f, false, "CAMP HOST" ); Ice( f, -2.9f, -1.9f, "camp_cooler_steel:red" ); KitPut( "light_festoon_short", q( .05f, -2.18f, 2 ), s.deg, part, "amber" ); Glow( q( 0, -1.8f, 1.8f ).x, q( 0, -1.8f, 1.8f ).y, q( 0, -1.8f, 1.8f ).z, 6, .8f );
		}
		if ( no == 3 ) { var q = At( 1, 1.9f, 0 ); Tent( "tent_bell", q, "turq" ); Bedroll( q, .3f, -.9f, "red" ); Bedroll( q, .3f, .9f, "navy" ); { var g = q( 1.35f, .1f, .02f ); KitPut( "rucksack", g, 70, part, "red" ); } Ice( f, -2.8f, -2f, "camp_cooler:sky" ); }
		if ( no == 5 ) { Tent( "tent_dome", At( 1.4f, 1.9f, 0 ), "butter", 1.2f ); Tent( "tent_dome", At( -1.5f, 2.7f, 30 ), "coral", .95f, 14 ); { var g = f( -.3f, 1.2f, 0 ); KitPut( "rucksack", Gp( g.x, g.y, .03f ), 40, part, "turq" ); } }
		if ( no == 6 ) { var q = At( 1.2f, 1.7f, 0 ); Tent( "tent_ridge", q, "coral", 1.22f ); Bedroll( q, .2f, -.52f, null ); Bedroll( q, .2f, .52f, "sand" ); { var g = f( -1.3f, .5f, 0 ); KitPut( "rucksack_canvas", Gp( g.x, g.y, .03f ), 65, part ); } Ice( f, -2.8f, -1.9f, "camp_cooler:green camp_cooler_steel" ); }
		if ( no == 8 )
		{	// surfers' camper van with striped shade, boards against its side
			var q = At( .3f, 2f, 0, 0 ); q = Fr( v3( q( 0, 0, 0 ).x, q( 0, 0, 0 ).y, MathF.Max( gz( -1.4f, 2 ), gz( 1.7f, 2 ) ) + .02f ), s.deg, s.mir ); var door = Toward( q( 0, -1, 0 ) - q( 0, 0, 0 ) ); KitPut( "van_camper", q( 0, 0, 0 ), door, part, null ); KitPut( "awning_camp", q( .3f, -.9f, 1.95f ), door, part, "coral" );
			KitPut( "surfboard_long", q( .1f, .25f, 2.095f ), Toward( q( 1, 0, 0 ) - q( 0, 0, 0 ) ), part, "sky" ); { var b = q( 2.42f, .1f, 0 ); KitPut( "surfboard_fish_up", Gp( b.x, b.y, .02f ), Toward( q( 1, 0, 0 ) - q( 0, 0, 0 ) ), part, "coral" ); }   // the long board on the roof rack, the short one against the back Ice( f, -2.9f, -2f, "camp_cooler:white" );
		}
	}
	Done();
}
// ---- 10. Site 11, not on the loop
if ( Part( "Site Eleven", default, 0 ) )
{
	var o = Gp( -297.6f, -934.4f ); var f = Fr( o, 235 ); float Gz( float x, float y ) { var p = f( x, y, 0 ); return Ground( p.x, p.y ) - o.z; }
	foreach ( int k in new[] { -1, 1 } ) { Log( f( 0, k * 1.55f, Gz( 0, k * 1.55f ) - .4f ), f( 0, k * 1.55f, 1.5f ), .08f, .07f ); Log( f( 0, k * 1.55f, 1.48f ), f( .28f, k * 1.62f, 1.76f ), .05f, .04f ); } Log( f( 0, -1.95f, 1.56f ), f( 0, 1.95f, 1.56f ), .08f, .07f ); for ( int i = 0; i < 15; i++ ) { float y = -1.75f + i * .25f + Rr( -.03f, .03f ), x = -2.1f + Rr( -.15f, .1f ); Use( "brush" ); T( WOOD, f( .1f, y, 1.66f + Rr( -.03f, .04f ) ), f( x, y + Rr( -.06f, .06f ), Gz( x, y ) - .1f ), .27f, .05f ); }
	var b = Fr( f( -.9f, 0, Gz( -.9f, 0 ) ), 325 ); Bedroll( b, -.1f, 0, null ); var c = f( -.45f, 1.2f, 0 ); KitPut( "crate_slat", c.WithZ( Gz( -.45f, 1.2f ) + o.z ), 200, part, "grey" ); { var p = f( 1.7f, 0, 0 ); KitPut( "firebowl_stone", Gp( p.x, p.y ), 0, part, "dark" ); } Seat( f, 2.8f, .5f, 1.7f, 0, "stool_stump:dark" ); NumberPost( f, .8f, -2.1f, "11" ); var l = f( .02f, .95f, 1.06f ); Pl( "lantern", l.x, l.y, l.z, 0, 1, false ); Glow( l.x, l.y, l.z + .1f, 5, .9f );
	var t = (f( 0, 1, 0 ) - f( 0, 0, 0 )).Normal; var n = v3( t.y, -t.x ); if ( Vector3.Dot( n, f( 1, 0, 0 ) - f( 0, 0, 0 ) ) < 0 ) { t = -t; n = -n; } var w = f( -.45f, -.9f, .8f ); Use( "brown" ); T( WOOD, w - t * .62f, w + t * .62f, .03f, .3f ); Letters( "cut", PLAST, "ELEVEN STAYS", w + n * .018f + Vector3.Up * .07f, t, .085f, .014f ); Letters( "cut", PLAST, "OFF THE MAP", w + n * .018f - Vector3.Up * .07f, t, .085f, .014f ); Done();
}
int objects = 0; void Count( GameObject g ) { objects++; foreach ( var k in g.Children ) Count( k ); } Count( root );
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
string fitted = FitAll( "Beach Campground" );
return new { fitted, objects, faces = faceTotal, lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), doors = doorCount, seconds = clock.Elapsed.TotalSeconds, parts = root.Children.Select( p => { int c = 0; void Q( GameObject g ) { c++; foreach ( var k in g.Children ) Q( k ); } Q( p ); return $"{p.Name}: {c}"; } ).ToArray() };
