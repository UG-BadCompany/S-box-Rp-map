// Sable Beach (root "Town Beach"): amusement pier, lighthouse, tiki bar, lifeguard towers, bike path and shore along one sweep from the headland to x 300. Run from tools: python sb.py cs lib.cs beach.cs
// The helpers down to the marker are a copy of those in harbour.cs. Parts are written in local metres and moved by Part( origin, yaw ); T and B are timbers with the grain along their length.
const string PAINTW = "wood_trim_painted", WOOD = "wood_trim_weathered_blend_01", DARK = "wood_trim_weathered_blend_02", POLISH = "materials/sbox/trimsheets/wood/wood_trim_polished.vmat", GLASS = "materials/sbox/glass/glass_a.vmat",
	SHINGLE = "roof_tile_a", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", GALV = "metal_trim_galvanized", STEELP = "metal_trim_painted_01", CONC = "materials/sbox/wall/concrete_painted_a.vmat",
	PLAST = "plasterbark", CEILM = "materials/sbox/ceiling/ceiling_plaster_01.vmat", BRICK = "wall_brick_b", FLOORW = "woodenflooringa", FLOORK = "materials/sbox/floor/wooden_flooring_b.vmat", TILEB = "materials/sbox/floor/tile_a.vmat", TILEW = "materials/sbox/wall/tile_a.vmat",
	GRAVEL = "floor_gravel_sand_a", VERGE = "decal_trim_dirt_b", RUGM = "wallpaperpatternc", RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", STONE = "stone_brick_tile_01", ASPH = "floor_asphalt_b";
await Mats( PAINTW, WOOD, DARK, POLISH, GLASS, SHINGLE, RIB, GALV, STEELP, CONC, PLAST, CEILM, BRICK, FLOORW, FLOORK, TILEB, TILEW, GRAVEL, VERGE, RUGM, RUBBER, STONE, ASPH, "wood_trim_03", "materials/sbox/fx/light_100.vmat", "cliff_rock_c" );
repeat[CONC] = 3.25f; repeat[FLOORW] = 2.6f; repeat[FLOORK] = 2.6f; repeat[GRAVEL] = 3; repeat[PLAST] = 1.5f; repeat[TILEW] = 2.4f; repeat[ASPH] = 4;
string Sb( string p ) => string.Join( ' ', p.Split( ' ' ).Select( q => "models/sbox/" + q + "/" + q[(q.LastIndexOf( '/' ) + 1)..] + ".vmdl" ) );
await Models( "vista_pickup wooden_crate_02 wooden_door_01a wooden_door_01b lantern pendant_light blackbin " + Sb( "home/wooden_table_03 home/bentwood_chair park/timber_park_bench bathroom/toilet_a" ) + " models/sbox/warehouse/woodencrates/woodencrate_01.vmdl" );
string M( string tail ) => modelCache.Keys.First( k => k == tail || k.EndsWith( "/" + tail + ".vmdl" ) );

// A one-line .build/beach_only.txt rebuilds just the named parts (separated by |) while iterating.
var onlyFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/beach_only.txt" );
var only = System.IO.File.Exists( onlyFile ) ? System.IO.File.ReadAllText( onlyFile ).Trim().Split( '|', StringSplitOptions.RemoveEmptyEntries ) : Array.Empty<string>();
var root = only.Length > 0 ? scene.GetAllObjects( true ).First( g => g.Name == "Town Beach" && g.Parent == scene ) : Root( "Town Beach" );
var ops = new List<(Vector3 lo, Vector3 hi)>();
var rng = new Random( 905 ); float R01() => (float)rng.NextDouble(); float Rr( float a, float b ) => a + (b - a) * R01();
Vector3 org = default; float turn = 0; GameObject part = null; int lampCount = 0;
var bufs = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadow)>();
void Style( string key, float r, float g, float b, bool solid = true, float smooth = 0, bool shadow = true ) => styles[key] = (new Color( r, g, b ), solid, smooth, shadow);
// Near-identical paints share one mesh, which keeps the object count down.
var alias = new Dictionary<string, string> { ["trim"] = "white", ["paint"] = "canvasW", ["floor"] = "raw", ["planks"] = "board1", ["slab"] = "path" };
// In these parts the plain white cloth goes into the white mesh, which saves an object each.
bool OneWhite() => part.Name.StartsWith( "Pier " ) || part.Name is "Restrooms" or "Surf Rental" or "Sunbathers West";
void Use( string key ) { key = alias.GetValueOrDefault( key, key ); if ( key == "canvasW" && OneWhite() ) key = "white"; if ( part.Name.StartsWith( "Pier Kiosk" ) || part.Name is "Pier Ring Toss" or "Pier Corn Dogs" ) key = key switch { "canvasR" => "coral", "steel" => "white", _ => key }; if ( part.Name.StartsWith( "Lifeguard Tower" ) ) key = key switch { "raw" => "white", "navy" => "hB", _ => key }; if ( part.Name == "Pier" ) key = key switch { "wheel" => "white", "g2" => "wframe", _ => key }; if ( part.Name == "Sunbathers West" && key == "post" ) key = "white"; if ( part.Name == "Pier Pavilion" && key == "canvasR" ) key = "coral"; if ( !styles.ContainsKey( key ) ) throw new Exception( "style " + key ); if ( !bufs.TryGetValue( key, out var l ) ) bufs[key] = l = new(); faces = l; }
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
			float u0 = i * 1.6f / 3, u1 = j * 1.6f / 3; void Edge( Vector3 p, Vector3 q, Vector3 r, Vector3 s ) { var f = new[] { p, q, r, s }.Select( v => v + Vector3.Up * .006f ).ToArray(); var uv = new Vector2[] { new( u0, .02f ), new( u1, .02f ), new( u1, .97f ), new( u0, .97f ) }; if ( Vector3.Cross( q - p, r - p ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
			Edge( P( i, b0 + fade ), P( j, b1 + fade ), P( j, b1 - .02f ), P( i, b0 - .02f ) ); Edge( P( i, a0 - fade ), P( j, a1 - fade ), P( j, a1 + .02f ), P( i, a0 + .02f ) );
		}
		foreach ( var (on, i, sg) in new[] { (capStart, 0, -1f), (capEnd, l.Count - 1, 1f) } ) if ( on ) { var e = new Vector3( dir[i].x, dir[i].y, 0 ) * (sg * fade); var p = P( i, c - h - .2f ); var q = P( i, c + h + .2f ); float w = h * 2 / 3; var f = new[] { p, q, q + e, p + e }.Select( v => v + Vector3.Up * .006f ).ToArray(); var uv = new Vector2[] { new( 0, .97f ), new( w, .97f ), new( w, .02f ), new( 0, .02f ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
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
// raised lines from eaves to ridge on both slopes of a gable roof: barrel tiles close together, metal seams far apart
void Rolls( string style, float a0, float a1, float half, float mid, float eave, float pitch, float over, float gap, float size, bool ridgeX )
{
	Use( style ); int n = (int)MathF.Round( (a1 - a0) / gap ); for ( int i = 0; i <= n; i++ ) foreach ( int k in new[] { -1, 1 } ) { float s = a0 + (a1 - a0) * i / n, e = mid + k * (half + over), z0 = eave - over * pitch + size * .3f, z1 = eave + half * pitch + size * .3f; T( PLAST, ridgeX ? v3( s, e, z0 ) : v3( e, s, z0 ), ridgeX ? v3( s, mid, z1 ) : v3( mid, s, z1 ), size, size, false ); }
}
void Awning( Vector3 a, Vector3 t, float s0, float w, float z ) { var n = v3( t.y, -t.x ); int c = Math.Max( 3, (int)(w / .24f) | 1 ); for ( int i = 0; i < c; i++ ) { Use( i % 2 == 0 ? "canvasR" : "canvasW" ); var p = a + t * (s0 + w * i / c); var q = a + t * (s0 + w * (i + 1) / c); foreach ( int k in new[] { -1, 1 } ) { var o = Vector3.Up * (k * .004f); F( PLAST, Vector3.Up * k + n * (.4f * k), p + n * .05f + Vector3.Up * z + o, q + n * .05f + Vector3.Up * z + o, q + n * .95f + Vector3.Up * (z - .5f) + o, p + n * .95f + Vector3.Up * (z - .5f) + o ); F( PLAST, n * k, p + n * (.95f + k * .003f) + Vector3.Up * (z - .5f), q + n * (.95f + k * .003f) + Vector3.Up * (z - .5f), q + n * (.95f + k * .003f) + Vector3.Up * (z - .68f), p + n * (.95f + k * .003f) + Vector3.Up * (z - .68f) ); } } }
// ======== Our own models (docs/KIT_GUIDE.md). Objects are models here, never faces; only buildings, decks, railings, ramps, signs and ground are built.
GameObject Kl( string choices, float x, float y, float z, float yaw = 0, float near = 9 ) => KitAny( choices, Wd( v3( x, y, z ) ), yaw + turn, part, near );
Vector3 Slope( float x, float y ) => Vector3.Cross( v3( 1.4f, 0, Ground( x + .7f, y ) - Ground( x - .7f, y ) ), v3( 0, 1.4f, Ground( x, y + .7f ) - Ground( x, y - .7f ) ) ).Normal;
// Set down on the sand at world x, y, lying with the slope. A model's front is -y, so yaw 0 looks out to sea.
GameObject Sand( string choices, float x, float y, float yaw = 0, float up = .012f, float near = 9 ) { var g = KitAny( choices, v3( x, y, Ground( x, y ) + up ), yaw, part, near ); var n = Slope( x, y ); var f = Rotation.FromYaw( yaw ).Forward; g.WorldRotation = Rotation.LookAt( f - n * Vector3.Dot( f, n ), n ); return g; }
// Upright in the sand (poles, posts)
GameObject Pole( string choices, float x, float y, float yaw = 0, float up = 0, float near = 9 ) => KitAny( choices, v3( x, y, Ground( x, y ) + up ), yaw, part, near );
// Leaning back from its front by so many degrees (boards on racks and walls); at in local metres
GameObject Lean( string choices, Vector3 at, float yaw, float back ) { var g = KitAny( choices, Wd( at ), yaw + turn, part ); var q = Rotation.FromYaw( yaw + turn ); float a = back * MathF.PI / 180; g.WorldRotation = Rotation.LookAt( q.Forward, Vector3.Up * MathF.Cos( a ) + q.Left * MathF.Sin( a ) ); return g; }
const string TOWELS = "towel_flat towel_flat:border towel_flat:waves towel_flat:sun towel_flat:palm towel_flat:border_coral towel_flat:border_navy towel_rumpled towel_rumpled:waves towel_rumpled:sun towel_rumpled:palm towel_rumpled:border_coral",
	SHADES = "parasol_rib parasol_tilt parasol_rib:turq parasol_tilt:foam parasol_rib:butter parasol_tilt:coral parasol_rib:navy parasol_tilt:sky parasol_rib:green", BINS = "bin_slatted:white bin_square:white bin_hooded:navy bin_slatted:grey bin_square", SEATS = "bench_plank:foam bench_park_cast:white bench_plank bench_park_cast bench_plank:grey",
	RINSES = "shower_post_steel shower_post_timber shower_post_steel:turq shower_post_timber:white shower_post_steel:white shower_post_timber:teak";
void Bench( float x, float y, float z, float yaw ) => Kl( SEATS, x, y, z, yaw + 90, 14 ); // yaw is the way the sitter looks
void Bin( float x, float y, float z ) => Kl( BINS, x, y, z, 0, 40 );
// ======== 1. Pier. x is measured from the centre line, y and z are world values
// The town's lamp: white standard with two globes on a cross arm (same as Globes in harbour2.cs), standing at z
void Globes( float x, float y, float z, float dx, float dy, bool lit ) { KitPut( "light_post_globes", Wd( v3( x, y, z ) ), (MathF.Abs( dy ) > .5f ? 90 : 0) + turn, part, "white" ); if ( lit ) Glow( x, y, z + 4f, 15, 1.6f ); }
if ( Part( "Pier", v3( -140, 0, 0 ), 0 ) )
{
{
	const float N0 = -940.95f, N1y = -1084; Planks( "planks", -2.96f, 2.96f, N1y, N0, DK ); Use( "pile" ); foreach ( int k in new[] { -1, 1 } ) for ( float y = N0; y > N1y + 1; y -= 11.0038f ) T( WOOD, v3( k * 3, y, DK - .15f ), v3( k * 3, y - 11.0038f, DK - .15f ), .08f, .3f, false );
	for ( int k = 0; k < 23; k++ )
	{
		float y = -945 - k * 6; foreach ( float x in new[] { -2.6f, 0, 2.6f } ) Pile( x, y, DK - .62f ); Use( "pile" ); T( WOOD, v3( -2.95f, y, DK - .47f ), v3( 2.95f, y, DK - .47f ), .3f, .3f );
		float lo = MathF.Max( G( 0, y ) + .7f, 7.6f ), hi = DK - .75f; if ( hi - lo > 2.2f ) { Brace( v3( -2.6f, y + .2f, lo ), v3( 2.6f, y + .2f, hi ) ); Brace( v3( -2.6f, y - .2f, hi ), v3( 2.6f, y - .2f, lo ) ); }
		if ( k % 3 == 1 && k < 22 && hi - lo > 2.2f ) foreach ( int s in new[] { -1, 1 } ) Brace( v3( s * 2.8f, y, hi ), v3( s * 2.8f, y - 6, lo ) );
	}
	Use( "pile" ); foreach ( float x in new[] { -2.4f, -.85f, .85f, 2.4f } ) for ( float y = N0; y > N1y + 1; y -= 11.0038f ) T( WOOD, v3( x, y, DK - .19f ), v3( x, y - 11.0038f, DK - .19f ), .14f, .26f, false );
	foreach ( int k in new[] { -1, 1 } )
	{
		Railing( v3( k * 2.92f, -941.4f, DK ), v3( k * 2.92f, -1006, DK ) ); Railing( v3( k * 2.92f, -1014, DK ), v3( k * 2.92f, -1042, DK ) ); Railing( v3( k * 2.92f, -1050, DK ), v3( k * 2.92f, -1084, DK ) );
		// stall bays: tickets and shave ice first, the game and corn dogs nearer the wheel
		foreach ( float q in new[] { -1010f, -1046f } )
		{
		float a = k < 0 ? -6 : 3.04f, b = k < 0 ? -3.04f : 6; Planks( "planks", a, b, q - 4f, q + 4f, DK ); foreach ( float y in new[] { q - 3.7f, q, q + 3.7f } ) { Pile( k * 5.7f, y, DK - .62f ); Use( "pile" ); T( WOOD, v3( a, y, DK - .47f ), v3( b, y, DK - .47f ), .26f, .3f ); Brace( v3( k * 5.7f, y, 10 ), v3( k * 2.8f, y, 13.3f ) ); }
		Use( "pile" ); foreach ( float x in new[] { 4f, 5.2f, 6f } ) T( WOOD, v3( k * x, q - 4f, DK - .19f ), v3( k * x, q + 4f, DK - .19f ), .1f, .26f ); foreach ( float y in new[] { q - 4f, q + 4f } ) T( WOOD, v3( a, y, DK - .15f ), v3( b, y, DK - .15f ), .08f, .29f );
		Railing( v3( k * 2.92f, q + 3.94f, DK ), v3( k * 5.94f, q + 3.94f, DK ), false ); Railing( v3( k * 5.94f, q + 3.94f, DK ), v3( k * 5.94f, q - 3.94f, DK ) ); Railing( v3( k * 5.94f, q - 3.94f, DK ), v3( k * 2.92f, q - 3.94f, DK ), false );
		}
	}
	int li = 0; foreach ( float y in new[] { -953f, -977f, -1001f, -1025f, -1054f, -1076f } ) { Globes( li % 2 == 0 ? -2.62f : 2.62f, y, DK, 0, 1, li is 0 or 2 or 3 or 5 ); li++; }
	foreach ( var (y, k) in new[] { (-963.5f, 1), (-969f, -1), (-988.5f, 1), (-1021f, -1), (-1066f, -1) } ) Bench( k * 2.5f, y, DK, k > 0 ? 180 : 0 ); Bin( 2.45f, -958f, DK ); Bin( -2.45f, -1016f, DK ); Bin( 2.45f, -1051.5f, DK );
	// neon name arch at the landward end, 4 m clear
	const float AY = -943f, AH = 4.6f; float Crown( float x ) => DK + 5.45f + 1.5f * (1 - x * x / AH / AH); foreach ( int k in new[] { -1, 1 } ) { Use( "wframe" ); T( STEELP, v3( k * 2.76f, AY, DK - .3f ), v3( k * 2.76f, AY, DK + 5.3f ), .26f, .26f ); T( STEELP, v3( k * 2.7f, AY, DK + 2.7f ), v3( k * 1.5f, AY, DK + 4.02f ), .1f, .14f ); T( STEELP, v3( k * 2.82f, AY, DK + 2.7f ), v3( k * 4.1f, AY, DK + 4.02f ), .1f, .14f ); }
	Use( "navy" ); for ( int i = 0; i < 16; i++ ) { float a = -AH + i * AH / 8, b = a + AH / 8, z = DK + 4; foreach ( int d in new[] { -1, 1 } ) F( PLAST, v3( 0, d ), v3( a, AY + d * .16f, z ), v3( b, AY + d * .16f, z ), v3( b, AY + d * .16f, Crown( b ) ), v3( a, AY + d * .16f, Crown( a ) ) ); F( PLAST, Vector3.Up, v3( a, AY - .16f, Crown( a ) ), v3( b, AY - .16f, Crown( b ) ), v3( b, AY + .16f, Crown( b ) ), v3( a, AY + .16f, Crown( a ) ) ); F( PLAST, Vector3.Down, v3( a, AY - .16f, z ), v3( b, AY - .16f, z ), v3( b, AY + .16f, z ), v3( a, AY + .16f, z ) ); } foreach ( int k in new[] { -1, 1 } ) F( PLAST, v3( k, 0 ), v3( k * AH, AY - .16f, DK + 4 ), v3( k * AH, AY + .16f, DK + 4 ), v3( k * AH, AY + .16f, Crown( AH ) ), v3( k * AH, AY - .16f, Crown( AH ) ) );
	foreach ( int d in new[] { -1, 1 } )
	{
		float y = AY + d * .2f; var t = d > 0 ? Xm : Xp; Letters( "neonW", EMIT, "SABLE BEACH", v3( 0, y, DK + 5.58f ), t, .7f, .055f, true ); Letters( "neonR", EMIT, "PIER", v3( 0, y, DK + 4.6f ), t, .74f, .06f, true );
		Use( "neonC" ); for ( int i = 0; i < 16; i++ ) { float a = -4.45f + i * 8.9f / 16, b = a + 8.9f / 16; T( EMIT, v3( a, y, Crown( a ) - .12f ), v3( b, y, Crown( b ) - .12f ), .05f, .05f, false ); } T( EMIT, v3( -4.45f, y, DK + 4.12f ), v3( 4.45f, y, DK + 4.12f ), .05f, .05f, false ); foreach ( int k in new[] { -1, 1 } ) { T( EMIT, v3( k * 4.45f, y, DK + 4.12f ), v3( k * 4.45f, y, Crown( 4.45f ) - .12f ), .05f, .05f, false ); Use( "neonY" ); foreach ( float z in new[] { 4.45f, 4.6f, 4.75f } ) T( EMIT, v3( k * 1.45f, y, DK + z ), v3( k * (4.05f - (z - 4.45f) * 2), y, DK + z ), .04f, .04f, false ); Use( "neonC" ); }
	}
}
// ---- pier head
{
	const float Y0 = -1110, Y1 = -1084; foreach ( var (a, b) in new[] { (-12.96f, 0f), (0f, 12.96f) } ) Planks( "planks", a, b, Y0 + .04f, Y1 - .02f, DK );
	Use( "pile" ); foreach ( float x in new[] { -13f, 13f } ) T( WOOD, v3( x, Y0, DK - .15f ), v3( x, Y1, DK - .15f ), .08f, .3f ); T( WOOD, v3( -13, Y0, DK - .15f ), v3( 13, Y0, DK - .15f ), .08f, .29f ); foreach ( int k in new[] { -1, 1 } ) T( WOOD, v3( k * 3.04f, Y1, DK - .15f ), v3( k * 13, Y1, DK - .15f ), .08f, .29f ); for ( int i = 0; i <= 10; i++ ) T( WOOD, v3( -12.5f + i * 2.5f, Y0, DK - .19f ), v3( -12.5f + i * 2.5f, Y1, DK - .19f ), .14f, .26f );
	float[] px = { -12.4f, -6.2f, 0, 6.2f, 12.4f }, py = { -1085, -1091, -1097, -1103, -1109 };
	foreach ( float y in py ) { foreach ( float x in px ) Pile( x, y, DK - .62f, .34f ); Use( "pile" ); T( WOOD, v3( -12.9f, y, DK - .47f ), v3( 12.9f, y, DK - .47f ), .32f, .3f ); for ( int i = 0; i < 4; i++ ) { Brace( v3( px[i], y + .22f, 8.6f ), v3( px[i + 1], y + .22f, 13.3f ) ); Brace( v3( px[i], y - .22f, 13.3f ), v3( px[i + 1], y - .22f, 8.6f ) ); } }
	foreach ( float x in new[] { -12.4f, 12.4f } ) for ( int i = 0; i < 4; i++ ) if ( x < 0 || i == 0 ) { Brace( v3( x + .22f, py[i], 8.6f ), v3( x + .22f, py[i + 1], 13.3f ) ); Brace( v3( x - .22f, py[i], 13.3f ), v3( x - .22f, py[i + 1], 8.6f ) ); }
	Railing( v3( -2.92f, Y1 - .06f, DK ), v3( -12.94f, Y1 - .06f, DK ), false ); Railing( v3( -12.94f, Y1 - .06f, DK ), v3( -12.94f, -1092, DK ) ); Railing( v3( -12.94f, -1104, DK ), v3( -12.94f, Y0 + .06f, DK ) ); /* open to the wheel wing between */ Railing( v3( -12.94f, Y0 + .06f, DK ), v3( 12.94f, Y0 + .06f, DK ), false ); Railing( v3( 12.94f, Y0 + .06f, DK ), v3( 12.94f, -1086.05f, DK ) ); Railing( v3( 2.92f, Y1 - .06f, DK ), v3( 12.94f, Y1 - .06f, DK ) );
	Globes( -12.5f, -1086.5f, DK, 0, 1, false ); Globes( 12.5f, -1108, DK, 0, 1, false ); foreach ( float x in new[] { -10f, -4.5f, 4.5f, 10f } ) Bench( x, -1109.3f, DK, 90 ); Bench( -12.3f, -1089.4f, DK, 0 ); Bin( 5.2f, -1084.7f, DK );
}
// ---- Ferris wheel on a wing of the pier head, on the same piles, beams, boards and railings: radius 9.3 m to the gondola pins, rim about 21 m above the deck
{
	const float X0 = -36, X1 = -13.04f, Y0 = -1104, Y1 = -1092, CX = -24.5f, CY = -1098; Planks( "planks", X0 + .04f, X1, Y0 + .04f, Y1 - .04f, DK ); Use( "pile" ); foreach ( float y in new[] { Y0, Y1 } ) T( WOOD, v3( X0, y, DK - .15f ), v3( X1, y, DK - .15f ), .08f, .3f ); T( WOOD, v3( X0, Y0, DK - .15f ), v3( X0, Y1, DK - .15f ), .08f, .29f ); for ( int i = 0; i <= 9; i++ ) T( WOOD, v3( X0 + .5f + i * 2.4f, Y0, DK - .19f ), v3( X0 + .5f + i * 2.4f, Y1, DK - .19f ), .14f, .26f, false );
	float[] px = { -35.4f, -29.9f, -24.5f, -19.1f, -14.2f }, py = { -1103.4f, -1098, -1092.6f }; foreach ( float y in py ) { foreach ( float x in px ) Pile( x, y, DK - .62f, .36f ); Use( "pile" ); T( WOOD, v3( X0 + .1f, y, DK - .47f ), v3( X1, y, DK - .47f ), .32f, .3f ); for ( int i = 0; i < 4; i++ ) { Brace( v3( px[i], y + .22f, 8.6f ), v3( px[i + 1], y + .22f, 13.3f ) ); Brace( v3( px[i], y - .22f, 13.3f ), v3( px[i + 1], y - .22f, 8.6f ) ); } } foreach ( float x in px ) for ( int i = 0; i < 2; i++ ) Brace( v3( x + .24f, py[i], i == 0 ? 8.6f : 13.3f ), v3( x + .24f, py[i + 1], i == 0 ? 13.3f : 8.6f ) );
	Railing( v3( X1, Y1 - .06f, DK ), v3( X0 + .06f, Y1 - .06f, DK ) ); Railing( v3( X0 + .06f, Y1 - .06f, DK ), v3( X0 + .06f, Y0 + .06f, DK ) ); Railing( v3( X0 + .06f, Y0 + .06f, DK ), v3( X1, Y0 + .06f, DK ) );
	// fence round the ride with the way in at the boarding stage
	Railing( v3( X0 + .1f, -1094.8f, DK ), v3( -26, -1094.8f, DK ), true, 1 ); Railing( v3( -23, -1094.8f, DK ), v3( -14, -1094.8f, DK ), true, 1 ); Railing( v3( -14, -1094.8f, DK ), v3( -14, Y0 + .1f, DK ), false, 1 );
	Planks( "planks", -26, -23, -1096.85f, -1094.9f, DK + .5f ); Use( "pile" ); foreach ( float y in new[] { -1096.8f, -1094.95f } ) T( WOOD, v3( -26, y, DK + .22f ), v3( -23, y, DK + .22f ), .06f, .44f ); foreach ( float x in new[] { -25.97f, -23.03f } ) T( WOOD, v3( x, -1096.8f, DK + .22f ), v3( x, -1094.95f, DK + .22f ), .06f, .44f ); Use( "planks" ); B( PAINTW, -25.6f, -1094.9f, DK, -23.4f, -1094.6f, DK + .34f ); B( PAINTW, -25.6f, -1094.6f, DK, -23.4f, -1094.3f, DK + .17f );
			// the wheel: one model, 9.3 m radius to the gondola pins
		KitPut( "ferris_wheel", v3( -140 + CX, CY, DK ), 0, part );
// operator's booth beside the stage
	Use( "g2" ); Box( PLAST, v3( -22.7f, -1096.7f, DK ), v3( -21.4f, -1096.62f, DK + 1 ) ); Box( PLAST, v3( -22.7f, -1095.4f, DK ), v3( -21.4f, -1095.32f, DK + 1 ) ); Box( PLAST, v3( -22.7f, -1096.62f, DK ), v3( -22.62f, -1095.4f, DK + 1 ) ); Use( "wheel" ); foreach ( float x in new[] { -22.66f, -21.44f } ) foreach ( float y in new[] { -1096.66f, -1095.36f } ) T( STEELP, v3( x, y, DK ), v3( x, y, DK + 2.3f ), .07f, .07f, false ); Box( PLAST, v3( -22.6f, -1096.6f, DK + .98f ), v3( -22.2f, -1095.42f, DK + 1.03f ) ); Use( "g1" ); Lathe( PLAST, v3( -22.05f, -1096.01f, DK + 2.3f ), new[] { (0f, 0f), (1.15f, 0f), (1.15f, .06f), (0f, .55f) }, 4, 1.5f, false, .125f, 1.125f );
}
Done();
}
if ( Part( "Landing Stage", v3( -140, 0, 0 ), 0 ) )
{
	const float L = 8.6f; Planks( "planks", 13.04f, 14.6f, -1086, -1084.1f, DK ); Use( "pile" ); T( WOOD, v3( 14.6f, -1086, DK - .15f ), v3( 14.6f, -1084.05f, DK - .15f ), .08f, .3f ); T( WOOD, v3( 13.04f, -1084.05f, DK - .15f ), v3( 14.6f, -1084.05f, DK - .15f ), .08f, .29f ); T( WOOD, v3( 13.04f, -1085.9f, DK - .19f ), v3( 14.6f, -1085.9f, DK - .19f ), .1f, .26f );
	var mid = Down( v3( 13.82f, -1086, DK ), Ym, 1.44f, 14, .2f, .28f ); Planks( "planks", 13.06f, 14.58f, mid.y - 1.25f, mid.y, mid.z ); var foot = Down( v3( 13.82f, mid.y - 1.25f, mid.z ), Ym, 1.44f, 14, .2f, .28f ); foreach ( float y in new[] { mid.y - .1f, mid.y - 1.15f } ) { Use( "pile" ); T( WOOD, v3( 13.06f, y, mid.z - .17f ), v3( 14.58f, y, mid.z - .17f ), .1f, .22f ); Pile( 14.45f, y, mid.z - .05f, .2f ); Pile( 13.2f, y, mid.z - .05f, .2f ); } Pile( 14.45f, -1084.3f, DK - .06f, .2f );
	foreach ( float x in new[] { 13.06f, 14.56f } ) { Railing( v3( x, -1086, DK ), v3( x, mid.y, mid.z ) ); Railing( v3( x, mid.y, mid.z ), v3( x, mid.y - 1.25f, mid.z ), false ); Railing( v3( x, mid.y - 1.25f, mid.z ), v3( x, foot.y, L ) ); } Railing( v3( 14.56f, -1084.1f, DK ), v3( 14.56f, -1086, DK ) ); Railing( v3( 12.94f, -1084.1f, DK ), v3( 14.56f, -1084.1f, DK ), false );
	float s0 = foot.y; Planks( "planks", 13.04f, 19, -1107, s0, L ); Use( "pile" ); foreach ( float y in new[] { s0, -1107f } ) T( WOOD, v3( 13, y, L - .16f ), v3( 19.04f, y, L - .16f ), .08f, .3f ); foreach ( float x in new[] { 13f, 19f } ) T( WOOD, v3( x, -1107, L - .16f ), v3( x, s0, L - .16f ), .08f, .29f ); foreach ( float x in new[] { 14.5f, 16f, 17.5f } ) T( WOOD, v3( x, -1107, L - .16f ), v3( x, s0, L - .16f ), .1f, .22f );
	foreach ( float y in new[] { -1095f, -1101f, -1106.7f } ) { Pile( 13.35f, y, L - .1f ); Pile( 16, y, L - .1f ); Pile( 19.2f, y, L + 1.15f, .26f ); Use( "wet" ); T( WOOD, v3( 13.1f, y, L - .36f ), v3( 19, y, L - .36f ), .16f, .2f ); } foreach ( float y in new[] { -1098f, -1104f } ) Pile( 19.2f, y, L + .7f, .22f );
	// swimmers' ladder on the south end
	Use( "steel" ); foreach ( float q in new[] { -.24f, .24f } ) { Rod( GALV, v3( 16 + q, -1107.12f, 6.4f ), v3( 16 + q, -1107.12f, L + .95f ), .022f ); Rod( GALV, v3( 16 + q, -1107.12f, L + .95f ), v3( 16 + q, -1106.75f, L ), .022f ); } for ( float z = 6.6f; z < L; z += .28f ) Rod( GALV, v3( 15.76f, -1107.12f, z ), v3( 16.24f, -1107.12f, z ), .017f ); ClimbVolume( v3( 16, -1107.2f, 7.9f ), v3( .5f, .35f, 3 ) );
	Glow( 13.4f, -1098, L + 2.6f, 9, 1.1f ); Pl( "lantern", 13.3f, -1096, L, 0, 1, false );
	// row of old sailcloth hung to dry under the platform edge
	for ( int k = 0; k < 5; k++ ) { float y0 = -1097.58f - k * .97f; Use( k == 2 ? "tarpsoft" : "tarp" ); for ( int i = 0; i < 5; i++ ) { Vector3 P( int j, float z ) => v3( 12.93f + .04f * MathF.Sin( (j + k * 5) * 1.9f ), y0 - j * .19f, z ); foreach ( int n in new[] { -1, 1 } ) F( PLAST, v3( n, 0, 0 ), P( i, L + .08f ) + v3( n * .004f, 0 ), P( i + 1, L + .08f ) + v3( n * .004f, 0 ), P( i + 1, L + 2.9f ) + v3( n * .004f, 0 ), P( i, L + 2.9f ) + v3( n * .004f, 0 ) ); } } Use( "pile" ); T( WOOD, v3( 12.93f, -1103, L + 2.93f ), v3( 12.93f, -1097, L + 2.93f ), .09f, .09f );
	Done();
}
// ======== The lodge under the pier head: behind the middle sailcloth, up ten steps between the piles
if ( Part( "Under the Pier", v3( -140, 0, 0 ), 0 ) )
{
	const float FL = 10.6f, X0 = .5f, X1 = 5.5f, YA = -1102.4f, YB = -1097.6f, TOP = 13.1f; for ( int k = 1; k <= 9; k++ ) { float x = 13 - k * .28f; Use( "oldplank" ); B( WOOD, x - .02f, -1100.6f, 8.6f + k * .2f - .05f, x + .28f, -1099.4f, 8.6f + k * .2f ); B( WOOD, x + .26f, -1100.6f, 8.6f + (k - 1) * .2f, x + .28f, -1099.4f, 8.6f + k * .2f - .05f ); }
	Use( "oldplank" ); B( WOOD, 10.46f, -1100.6f, FL - .2f, 10.48f, -1099.4f, FL - .05f ); Planks( "oldplank", X1, 10.48f, -1100.6f, -1099.4f, FL, .24f, false ); Use( "pile" ); foreach ( int q in new[] { -1, 1 } ) { float y = -1100 + q * .63f; T( WOOD, v3( 13, y, 8.42f ), v3( 10.3f, y, 10.4f ), .06f, .26f ); T( WOOD, v3( 10.4f, y, FL - .16f ), v3( X1, y, FL - .16f ), .06f, .22f ); foreach ( float x in new[] { 10.2f, 7.8f } ) T( WOOD, v3( x, y, FL - .25f ), v3( x, y, 13.9f ), .09f, .09f ); Use( "rope" ); T( RUBBER, v3( 10.2f, y, FL + .95f ), v3( X1, y, FL + .95f ), .035f, .035f, false ); Use( "pile" ); }
	Open( v3( X1, YA ), Yp, 1.85f, 2.95f, FL, FL + 2.1f, .1f ); foreach ( var (a, t, l) in new[] { (v3( X0, YA ), Xp, 5f), (v3( X1, YA ), Yp, 4.8f), (v3( X1, YB ), Xm, 5f), (v3( X0, YB ), Ym, 4.8f) } ) { Use( "tar" ); Boards( WOOD, a, t, l, FL - .1f, _ => TOP, .24f ); }
	Planks( "oldplank", X0, X1, YA, YB, FL ); Use( "raw" ); B( WOOD, X0, YA, TOP, X1, YB, TOP + .06f ); foreach ( float x in new[] { X0 + .1f, X1 - .1f } ) foreach ( float y in new[] { YA + .1f, YB - .1f } ) T( WOOD, v3( x, y, FL - .35f ), v3( x, y, 13.9f ), .16f, .16f ); foreach ( float y in new[] { YA + .1f, YB - .1f } ) T( WOOD, v3( 0, y, FL - .2f ), v3( 6.2f, y, FL - .2f ), .14f, .26f );
	Pl( "wooden_table_03", 1.1f, -1098.3f, FL, 0 ); Pl( "lantern", 1.1f, -1098.3f, FL + .56f, 20, 1, false ); Pl( "woodencrate_01", 1.1f, -1101.7f, FL, 4, .8f ); Pl( "wooden_crate_02", 2.3f, -1101.8f, FL, 90 ); Pl( "bentwood_chair", 2f, -1098.5f, FL, 180 ); Use( "ochre" ); B( PLAST, X0 + .045f, -1100.8f, FL + 1.1f, X0 + .06f, -1099.2f, FL + 1.95f ); Sign( "THREE FLASHES FROM THE LIGHT\nBRING THE BOAT UNDER\nPAY NOBODY ON THE PROMENADE", v3( X0 + .066f, -1100, FL + 1.55f ), 0, .038f, new Color( .16f, .08f, .05f ) ); Glow( 2.6f, -1100, FL + 1.9f, 5, .9f ); Done();
}
// Empty hall for players: 15.6 x 17.6 m inside, 5.2 m openings at both ends, 2.8 m at the sides. Nothing stands on the floor.
if ( Part( "Pier Pavilion", v3( -148, -1107, DK ), 0 ) )
{
	const float PW = 16, PD = 18, EV = 5.3f, PT = .5f, W = WT; var A = v3( 0, 0 ); var R = v3( PW, 0 ); var K = v3( PW, PD ); var L = v3( 0, PD ); float rz = EV + PW / 2 * PT;
	foreach ( var (a, t) in new[] { (A, Xp), (K, Xm) } ) { Door( a, t, 5.4f, 5.2f, 0, 3.7f, W, "trim", PAINTW, true ); Win( a, t, 1.5f, .95f, 2.4f, 2.5f, W, "trim", PAINTW, true, 3 ); Win( a, t, 12.1f, .95f, 2.4f, 2.5f, W, "trim", PAINTW, true, 3 ); } foreach ( var (a, t) in new[] { (R, Yp), (L, Ym) } ) { Door( a, t, 7.6f, 2.8f, 0, 3, W, "trim", PAINTW, true ); foreach ( float s in new[] { 1.1f, 4.3f, 11.4f, 14.6f } ) Win( a, t, s, .95f, 2.3f, 2.5f, W, "trim", PAINTW, true, 3 ); }
	Style( "pavwall", .66f, .86f, .8f ); foreach ( var (a, t, l, g) in new[] { (A, Xp, PW, true), (K, Xm, PW, true), (R, Yp, PD, false), (L, Ym, PD, false) } ) { Use( "pavwall" ); Clap( PAINTW, a, t, .02f, g ? rz - .15f : EV - .02f, g ? Gab( PW, EV, PT ) : Full( PD ), .26f ); } foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (PW, 0, 1, -1), (0, PD, -1, 1), (PW, PD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, 0, EV, .2f );
	Use( "cream" ); Skin( PLAST, v3( W, PD - W ), Xp, PW - 2 * W, EV ); Skin( PLAST, v3( PW - W, W ), Xm, PW - 2 * W, EV ); Skin( PLAST, v3( W, W ), Yp, PD - 2 * W, EV ); Skin( PLAST, v3( PW - W, PD - W ), Ym, PD - 2 * W, EV ); GableSkin( PLAST, W, PW - W, W, EV, rz - .2f, true ); GableSkin( PLAST, W, PW - W, PD - W, EV, rz - .2f, false );
	Gable( PLAST, 0, PW, -.7f, PD + .7f, EV + .05f, PT, .7f, "coral", .14f ); Use( "trim" ); foreach ( float y in new[] { 3.6f, 7.2f, 10.8f, 14.4f } ) { T( PAINTW, v3( W, y, EV - .13f ), v3( PW - W, y, EV - .13f ), .14f, .26f ); T( PAINTW, v3( 8, y, EV ), v3( 8, y, rz - .25f ), .14f, .14f ); foreach ( int k in new[] { -1, 1 } ) { T( PAINTW, v3( 8 + k * 7.8f, y, EV + .02f ), v3( 8, y, rz - .2f ), .12f, .2f ); T( PAINTW, v3( 8, y, EV + .1f ), v3( 8 + k * 3.9f, y, EV + 1.8f ), .1f, .12f ); } }
	// louvred lantern on the ridge
	Use( "trim" ); foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) T( PAINTW, v3( 8 + a * 1.1f, 9 + b * 1.1f, rz - .9f ), v3( 8 + a * 1.1f, 9 + b * 1.1f, rz + 1.6f ), .16f, .16f ); foreach ( int a in new[] { -1, 1 } ) { for ( float z = rz - .6f; z < rz + 1.5f; z += .2f ) { T( PAINTW, v3( 8 + a * 1.1f, 7.95f, z ), v3( 8 + a * 1.1f, 10.05f, z ), .14f, .05f, false ); T( PAINTW, v3( 6.95f, 9 + a * 1.1f, z ), v3( 9.05f, 9 + a * 1.1f, z ), .14f, .05f, false ); } } Use( "dark" ); Box( PAINTW, v3( 7, 8, rz - .8f ), v3( 9, 10, rz + 1.55f ) ); Use( "coral" ); Lathe( PLAST, v3( 8, 9, rz + 1.6f ), new[] { (0f, 0f), (1.95f, 0f), (1.95f, .1f), (.12f, 1.5f), (.1f, 1.9f), (0f, 2f) }, 4, 3.25f, false, .125f, 1.125f );
	Rolls( "coral", -.65f, PD + .65f, PW / 2, 8, EV + .05f, PT, .7f, .62f, .07f, false ); foreach ( var (a, t) in new[] { (A, Xp), (K, Xm) } ) foreach ( float s in new[] { 1.35f, 11.95f } ) Awning( a, t, s, 2.7f, 3.95f ); foreach ( var (a, t) in new[] { (R, Yp), (L, Ym) } ) foreach ( float s in new[] { .95f, 4.15f, 11.25f, 14.45f } ) Awning( a, t, s, 2.6f, 3.95f );
	foreach ( var (a, t) in new[] { (A, Xp), (K, Xm) } ) { var n = v3( t.y, -t.x ); var c = a + t * 8; Use( "navy" ); Bx( a, t, PAINTW, 5.1f, 10.9f, 4.12f, 4.86f, .03f, .1f ); Letters( "neonW", EMIT, "SABLE BEACH", c + n * .15f + Vector3.Up * 4.49f, t, .46f, .04f, true ); Letters( "neonR", EMIT, "PAVILION", c + n * .16f + Vector3.Up * 6.15f, t, 1.05f, .08f, true ); Use( "neonC" ); foreach ( float z in new[] { 5.32f, 6.98f } ) { float h = z < 6 ? 3.6f : 2.9f; T( EMIT, c - t * h + n * .16f + Vector3.Up * z, c + t * h + n * .16f + Vector3.Up * z, .06f, .06f, false ); } }
	Style( "hallfloor", .95f, .85f, .72f ); Use( "hallfloor" ); Deck( WOOD, .2f, .2f, PW - .2f, PD - .2f, .008f, true ); Planks( "hallfloor", .2f, PW - .2f, .2f, PD - .2f, .012f, .3f, false );
	foreach ( float y in new[] { 3.6f, 14.4f } ) KitPut( "light_rattan_l", Wd( v3( 8, y, EV - .25f ) ), y * 9, part, "white", 1.3f ); Glow( 8, 5, 4.4f, 13, 1.7f ); Glow( 8, 13, 4.4f, 13, 1.7f ); Done();
}
void Kiosk( string name, Vector3 at, float yaw, string wall, string text, Action inside )
{
	if ( !Part( name, at, yaw ) ) return; const float KW = 4, KD = 2.4f, FF = .02f, C1 = 2.55f, EV = 2.7f, W = .12f; var A = v3( 0, 0 ); var R = v3( KW, 0 ); var K = v3( KW, KD ); var L = v3( 0, KD );
	Door( L, Ym, .6f, 1.1f, 0, 2.42f, W, "trim", PAINTW, false, "wooden_door_01b", false, 95 ); Open( A, Xp, .6f, 3.4f, 1.02f, 2.3f, W ); Lining( A, Xp, "trim", PAINTW, .6f, 3.4f, 1.02f, 2.3f, W, true ); Casing( A, Xp, "trim", PAINTW, .6f, 3.4f, 1.02f, 2.3f, 0, .035f, .1f, false );
	Use( wall ); foreach ( var (a, t, l) in new[] { (A, Xp, KW), (R, Yp, KD), (K, Xm, KW), (L, Ym, KD) } ) Clap( PAINTW, a, t, .02f, EV - .02f, Full( l ), .2f ); foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (KW, 0, 1, -1), (0, KD, -1, 1), (KW, KD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, 0, EV - .1f, .1f );
	Room( W, W, KW - W, KD - W, FF, C1, "white", PLAST, FLOORW ); RoofX( 0, KW, KD, EV, .7f, .3f, .2f, wall, PAINTW, "coral", PLAST ); Use( "raw" ); Bx( A, Xp, POLISH, .5f, 3.5f, 1.02f, 1.07f, -.4f, .3f ); foreach ( var (s, st) in new[] { (0, "canvasW"), (1, "canvasR"), (2, "canvasW"), (3, "canvasR"), (4, "canvasW"), (5, "canvasR"), (6, "canvasW") } ) { Use( st ); float a = .5f + s * 3f / 7, b = a + 3f / 7; foreach ( int n in new[] { -1, 1 } ) F( PLAST, v3( 0, 0, n ), v3( a, -.04f, 2.52f + n * .004f ), v3( b, -.04f, 2.52f + n * .004f ), v3( b, -.95f, 2.18f + n * .004f ), v3( a, -.95f, 2.18f + n * .004f ) ); }
	Use( "navy" ); B( PAINTW, 1.1f, -.5f, 2.66f, 2.9f, -.44f, 3.04f ); foreach ( float x in new[] { 1.3f, 2.7f } ) B( PAINTW, x - .03f, -.45f, 2.7f, x + .03f, -.2f, 2.76f ); Letters( "paint", PLAST, text, v3( 2, -.512f, 2.85f ), Xp, .17f, .028f ); Kl( "light_saucer_s light_saucer_s:turq light_saucer_s:coral light_saucer_s:butter", 2, 1.2f, C1, 0, 60 ); Glow( 2, 1.2f, 1.9f, 4.5f, 1f ); inside(); Done();
}
// Inside a stall x runs along the counter (0.5 to 3.5, top 1.07) and y from the hatch (0) to the back wall (2.28); the door is on the left.
void Card( float x0, float x1, float z0, float z1, params string[] rows ) { Use( "navy" ); B( PAINTW, x0, 2.24f, z0, x1, 2.275f, z1 ); for ( int i = 0; i < rows.Length; i++ ) Letters( "paint", PLAST, rows[i], v3( (x0 + x1) / 2, 2.232f, z1 - (z1 - z0) * (i + .5f) / rows.Length ), Xp, .13f, .02f ); }
Kiosk( "Pier Kiosk West", v3( -143.35f, -1012, DK ), 90, "hE", "SHAVE ICE", () =>
	{	// ice shaver, paper cones and syrups
		KitPut( "stall_ice", Wd( default ), turn, part ); Card( 1.8f, 3.8f, 1.78f, 2.4f, "LIME  CHERRY", "MANGO  COCO" );
} );
Kiosk( "Pier Kiosk East", v3( -136.65f, -1008, DK ), -90, "hF", "RIDE TICKETS", () =>
	{	// ticket rolls, cash drawer, a stool for the clerk; prices behind
		KitPut( "stall_tickets", Wd( default ), turn, part ); Card( 1.7f, 3.7f, 1.35f, 2.35f, "PIER WHEEL", "ADULTS  3", "KIDS  1", "RING TOSS  2" );
} );
Kiosk( "Pier Ring Toss", v3( -143.35f, -1048, DK ), 90, "g3", "RING TOSS", () =>
	{	// bottles to aim at on a stepped stand, prizes on the shelves, rings on the counter
		KitPut( "stall_toss", Wd( default ), turn, part );
} );
Kiosk( "Pier Corn Dogs", v3( -136.65f, -1044, DK ), -90, "hD", "CORN DOGS", () =>
	{	// fryer and drinks machine against the back wall, a tray under the hatch
		KitPut( "stall_dogs", Wd( default ), turn, part ); Card( 1.75f, 3.8f, 1.72f, 2.4f, "CORN DOG  3", "FRIES  2", "SODA  1" );
} );

// ======== 2. Lighthouse on the headland, z above the levelled top
const float TOPZ = 51.4f, LF = 18.6f;
if ( Part( "Lighthouse", v3( -238, -1042, TOPZ ), 0 ) )
{
	const int NF = 32; const float RI = 2.15f; float An( int i ) => (180 + (i - .5f) * 360f / NF) * MathF.PI / 180; Vector3 P( float a, float r, float z ) => v3( r * MathF.Cos( a ), r * MathF.Sin( a ), z ); float Ro( float z ) => 3.35f - .9f * z / LF; int Md( int i ) => ((i % NF) + NF) % NF;
	// openings: facet range and heights
	var holes = new[] { (-1, 1, 0f, 2.35f), (8, 8, 4.4f, 5.6f), (16, 16, 8.4f, 9.6f), (24, 24, 12.4f, 13.6f), (0, 0, 15.6f, 16.6f) }; bool Hole( int i, float z ) => holes.Any( h => Enumerable.Range( h.Item1, h.Item2 - h.Item1 + 1 ).Any( q => Md( q ) == Md( i ) ) && z > h.Item3 && z < h.Item4 );
	var zs = new SortedSet<float> { -.6f, 0, 7, 11.6f, LF - .2f }; foreach ( var h in holes ) { zs.Add( h.Item3 ); zs.Add( h.Item4 ); } var zz = zs.ToArray();
	for ( int j = 0; j + 1 < zz.Length; j++ ) for ( int i = 0; i < NF; i++ )
	{
		float a = An( i ), b = An( i + 1 ), z0 = zz[j], z1 = zz[j + 1], zm = (z0 + z1) / 2, m = (a + b) / 2; var o = P( m, 1, 0 ); if ( Hole( i, zm ) ) { foreach ( var (e, d) in new[] { (a, -1), (b, 1) } ) if ( !Hole( i + d, zm ) ) { Use( "white" ); F( PLAST, P( m, 1, 0 ) - P( e, 1, 0 ), P( e, RI, z0 ), P( e, Ro( z0 ), z0 ), P( e, Ro( z1 ), z1 ), P( e, RI, z1 ) ); } foreach ( var (z, zn, d) in new[] { (z0, z0 - .01f, 1), (z1, z1 + .01f, -1) } ) if ( !Hole( i, zn ) ) { Use( z == 0 ? "conc" : "white" ); F( z == 0 ? CONC : PLAST, v3( 0, 0, d ), P( a, RI, z ), P( a, Ro( z ), z ), P( b, Ro( z ), z ), P( b, RI, z ) ); } if ( z0 > 3 ) { Use( "glass" ); float r = Ro( zm ) - .25f; foreach ( int d in new[] { -1, 1 } ) F( GLASS, o * d, P( a, r + d * .003f, z0 ), P( b, r + d * .003f, z0 ), P( b, r + d * .003f, z1 ), P( a, r + d * .003f, z1 ) ); } continue; }
		Use( "lhwhite" ); F( PLAST, o, P( a, Ro( z0 ), z0 ), P( b, Ro( z0 ), z0 ), P( b, Ro( z1 ), z1 ), P( a, Ro( z1 ), z1 ) ); if ( z1 > 0 ) { Use( "white" ); F( PLAST, -o, P( a, RI, z0 ), P( b, RI, z0 ), P( b, RI, z1 ), P( a, RI, z1 ) ); }
	}
	// sand-coloured foot either side of the door, and the ground floor
	Style( "lhstone", .86f, .74f, .56f, true, 30 ); Use( "lhstone" ); for ( int i = 2; i < NF - 1; i++ ) { float a = An( i ), b = An( i + 1 ); var o = P( (a + b) / 2, 1, 0 ); F( PLAST, o, P( a, 3.6f, -.6f ), P( b, 3.6f, -.6f ), P( b, 3.52f, .75f ), P( a, 3.52f, .75f ) ); F( PLAST, Vector3.Up, P( a, 3.52f, .75f ), P( b, 3.52f, .75f ), P( b, 3.25f, .85f ), P( a, 3.25f, .85f ) ); } foreach ( int i in new[] { 2, NF - 1 } ) { float a = An( i ); F( PLAST, P( An( 0 ) + MathF.PI / NF, 1, 0 ), P( a, 3.25f, -.1f ), P( a, 3.6f, -.1f ), P( a, 3.52f, .75f ), P( a, 3.25f, .85f ) ); }
	Use( "conc" ); F( CONC, Vector3.Up, Enumerable.Range( 0, NF ).Select( i => P( An( i ), RI + .02f, 0 ) ).ToArray() ); Box( CONC, v3( -4.9f, -1.1f, -.4f ), v3( -3.3f, 1.1f, 0 ) );
	// winding stair: 100 risers of 0.186 m round a newel, anticlockwise from beside the door
	const float A0 = 230, STEP = 20, RISE = LF / 100; float Rad( float d ) => d * MathF.PI / 180; Use( "lhstone" ); Lathe( PLAST, v3( 0, 0, 0 ), new[] { (.2f, 0f), (.2f, LF + .2f), (.42f, LF + .35f), (.42f, LF + .85f), (.5f, LF + .9f), (0f, LF + .9f) }, 12, 1.5f );
	Use( "conc" ); for ( int k = 1; k < 100; k++ )
	{
		float a = Rad( A0 + (k - 1) * STEP - 1.5f ), b = Rad( A0 + k * STEP ), m = (a + b) / 2, z = k * RISE, u = z - .2f; Vector3[] Fan( float h ) => new[] { P( a, .18f, h ), P( a, 2.17f, h ), P( m, 2.17f, h ), P( b, 2.17f, h ), P( b, .18f, h ) }; F( CONC, Vector3.Up, Fan( z ) ); F( CONC, Vector3.Down, Fan( u ) ); var n = v3( -MathF.Sin( a ), MathF.Cos( a ) ); F( CONC, -n, P( a, .18f, u ), P( a, 2.17f, u ), P( a, 2.17f, z ), P( a, .18f, z ) ); var n2 = v3( -MathF.Sin( b ), MathF.Cos( b ) ); F( CONC, n2, P( b, .18f, u ), P( b, 2.17f, u ), P( b, 2.17f, z ), P( b, .18f, z ) );
	}
	// lantern floor: the landing lies between 70 and 150 degrees, the rest is the stair well
	for ( int i = 0; i < 8; i++ ) { float a = Rad( 70 + i * 10 ), b = Rad( 80 + i * 10 ); foreach ( var (z, d) in new[] { (LF, 1), (LF - .14f, -1) } ) F( CONC, v3( 0, 0, d ), P( a, .18f, z ), P( a, 2.17f, z ), P( b, 2.17f, z ), P( b, .18f, z ) ); } foreach ( var (q, d) in new[] { (70f, -1), (150f, 1) } ) { float a = Rad( q ); F( CONC, v3( -MathF.Sin( a ), MathF.Cos( a ) ) * d, P( a, .18f, LF - .2f ), P( a, 2.17f, LF - .2f ), P( a, 2.17f, LF ), P( a, .18f, LF ) ); }
	Use( "black" ); { float a = Rad( 148 ); foreach ( float h in new[] { .5f, 1.05f } ) T( STEELP, P( a, .25f, LF + h ), P( a, 2.1f, LF + h ), .045f, .045f ); foreach ( float r in new[] { .55f, 1f, 1.45f, 1.95f } ) T( STEELP, P( a, r, LF ), P( a, r, LF + 1.05f ), .03f, .03f ); }
	// gallery on brackets, rail, glazed lantern and dome; the way out is at 112 degrees (facets -7 to -5)
	const float GR = 3.95f; bool Exit( int i ) => Md( i ) >= NF - 7 && Md( i ) <= NF - 5; for ( int i = 0; i < NF; i++ )
	{
		float a = An( i ), b = An( i + 1 ), m = (a + b) / 2; var o = P( m, 1, 0 ); Use( "conc" ); F( CONC, Vector3.Up, P( a, RI, LF ), P( a, GR, LF ), P( b, GR, LF ), P( b, RI, LF ) ); F( CONC, Vector3.Down, P( a, RI, LF - .2f ), P( a, GR, LF - .2f ), P( b, GR, LF - .2f ), P( b, RI, LF - .2f ) ); F( CONC, o, P( a, GR, LF - .2f ), P( b, GR, LF - .2f ), P( b, GR, LF ), P( a, GR, LF ) ); F( CONC, -o, P( a, RI, LF - .2f ), P( b, RI, LF - .2f ), P( b, RI, LF ), P( a, RI, LF ) );
		Use( "lhwhite" ); F( PLAST, o - Vector3.Up, P( a, Ro( LF - 1.1f ), LF - 1.1f ), P( b, Ro( LF - 1.1f ), LF - 1.1f ), P( b, 3.5f, LF - .2f ), P( a, 3.5f, LF - .2f ) );
		Use( "black" ); T( STEELP, P( a, GR - .08f, LF ), P( a, GR - .08f, LF + 1.1f ), .035f, .035f, false ); foreach ( float h in new[] { .4f, .75f, 1.12f } ) T( STEELP, P( a, GR - .08f, LF + h ), P( b, GR - .08f, LF + h ), h > 1 ? .06f : .03f, .035f, false );
		if ( !Exit( i ) ) { Use( "lhred" ); foreach ( var (r, d) in new[] { (RI + .2f, 1), (RI, -1) } ) F( PAINTW, o * d, P( a, r, LF ), P( b, r, LF ), P( b, r, LF + .35f ), P( a, r, LF + .35f ) ); F( PAINTW, Vector3.Up, P( a, RI, LF + .35f ), P( a, RI + .2f, LF + .35f ), P( b, RI + .2f, LF + .35f ), P( b, RI, LF + .35f ) ); foreach ( var (e, w) in new[] { (a, i - 1), (b, i + 1) } ) if ( Exit( w ) ) F( PAINTW, P( w > i ? b + .1f : a - .1f, 1, 0 ) - P( m, 1, 0 ), P( e, RI, LF ), P( e, RI + .2f, LF ), P( e, RI + .2f, LF + .35f ), P( e, RI, LF + .35f ) );
			Use( "glass" ); foreach ( int d in new[] { -1, 1 } ) F( GLASS, o * d, P( a, RI + .1f + d * .003f, LF + .35f ), P( b, RI + .1f + d * .003f, LF + .35f ), P( b, RI + .1f + d * .003f, LF + 2.45f ), P( a, RI + .1f + d * .003f, LF + 2.45f ) ); }
		Use( "black" ); if ( Md( i ) % 2 == 0 && !(Exit( i ) && Exit( i - 1 )) || Exit( i ) != Exit( i - 1 ) ) T( STEELP, P( a, RI + .1f, LF ), P( a, RI + .1f, LF + 2.45f ), .06f, .06f, false ); if ( !Exit( i ) ) T( STEELP, P( a, RI + .1f, LF + 1.4f ), P( b, RI + .1f, LF + 1.4f ), .04f, .04f, false );
	}
	Use( "lhred" ); Lathe( STEELP, v3( 0, 0, LF ), new[] { (0f, 2.45f), (2.6f, 2.45f), (2.6f, 2.62f), (2.35f, 2.75f), (1.75f, 3.4f), (.9f, 3.9f), (.28f, 4.08f), (.28f, 4.4f), (.12f, 4.5f), (.05f, 5.4f), (0f, 5.4f) }, 24, 1.5f );
	Use( "glass" ); Lathe( GLASS, v3( 0, 0, LF + .9f ), new[] { (.4f, 0f), (.5f, .25f), (.42f, .4f), (.54f, .6f), (.42f, .8f), (.5f, .95f), (.4f, 1.2f) }, 16, 1 ); Use( "emit" ); Lathe( EMIT, v3( 0, 0, LF + 1.1f ), new[] { (0f, 0f), (.24f, .08f), (.24f, .72f), (0f, .8f) }, 12, 1 ); Use( "black" ); Lathe( STEELP, v3( 0, 0, LF + 2.1f ), new[] { (0f, 0f), (.46f, 0f), (.3f, .15f), (.06f, .2f), (.06f, .4f) }, 12, 1 );
	Lamp( Wd( v3( 0, 0, LF + 1.5f ) ), 60, new Color( 1f, .9f, .66f ) * 6, part ); lampCount++; foreach ( var (z, q) in new[] { (2.6f, 60f), (8.2f, 200f), (13.8f, 340f) } ) Glow( 1.7f * MathF.Cos( Rad( q ) ), 1.7f * MathF.Sin( Rad( q ) ), z, 7, 1.3f );
	// door on the outer face, standing open against the wall
	foreach ( int k in new[] { -1, 1 } ) { Use( "trim" ); B( PAINTW, -3.42f, k * .79f - .24f, 0, -3.2f, k * .79f + .24f, 2.35f ); } Use( "trim" ); B( PAINTW, -3.44f, -1.03f, 2.27f, -3.2f, 1.03f, 2.42f );
	Leaf( "Lighthouse Door", v3( -3.46f, -.56f, 0 ), 100, -100, ("lhred", () => { for ( int i = 0; i < 5; i++ ) B( PAINTW, -3.5f, -.555f + i * .223f, .02f, -3.455f, -.555f + i * .223f + .219f, 2.26f ); }), ("black", () => { foreach ( float z in new[] { .35f, 1.85f } ) B( STEELP, -3.515f, -.53f, z, -3.5f, .4f, z + .07f ); }) );
	Sign( "BREAKER POINT LIGHT", v3( -3.42f, 0, 2.62f ), 180, .09f, new Color( .12f, .1f, .09f ) ); Done();
}
if ( Part( "Keeper's Cottage", v3( -249, -1043.1f, TOPZ ), 180 ) )
{
	Style( "lhstone", .86f, .74f, .56f, true, 30 ); const float KW = 9, KD = 6.2f, FF = .14f, C1 = 2.74f, EV = 2.95f, W = WT; var A = v3( 0, 0 ); var R = v3( KW, 0 ); var K = v3( KW, KD ); var L = v3( 0, KD );
	Door( A, Xp, 3.9f, 1.1f, FF, 2.42f, W, "trim", PAINTW, true, "wooden_door_01a", true, 94, oxide ); Win( A, Xp, 1.4f, .95f, 1.2f, 1.35f, W ); Win( A, Xp, 6.7f, .95f, 1.1f, 1.35f, W ); Win( K, Xm, 1.3f, .95f, 1.1f, 1.35f, W ); Win( K, Xm, 5.6f, .95f, 1.4f, 1.35f, W, "trim", PAINTW, true, 3 ); Win( L, Ym, 2.6f, .95f, 1.2f, 1.35f, W ); Win( R, Yp, 2.5f, .95f, 1.1f, 1.35f, W ); Door( v3( 5.62f, 0 ), Yp, 3.6f, 1.1f, FF, 2.35f, .12f, "trim", PAINTW, false, "wooden_door_01b", true, 95 );
	Use( "lhwhite" ); foreach ( var (a, t, l) in new[] { (A, Xp, KW), (R, Yp, KD), (K, Xm, KW), (L, Ym, KD) } ) Skin( PLAST, a.WithZ( -.6f ), t, l, EV ); Plinth( "lhstone", PLAST, -.6f, .5f, (A, Xp, KW), (R, Yp, KD), (K, Xm, KW), (L, Ym, KD) ); RoofX( 0, KW, KD, EV, .5f, .45f, .3f, "lhwhite", PLAST, "terra", PLAST ); Rolls( "terra", -.26f, KW + .26f, KD / 2, KD / 2, EV, .5f, .45f, .26f, .13f, true );
	Room( W, W, 5.5f, KD - W, FF, C1, "cream", PLAST, FLOORW ); Room( 5.62f, W, KW - W, KD - W, FF, C1, "cream", PLAST, FLOORW ); // bungalow porch and shutters
	Slabs( 2.4f, -1.75f, 6.6f, 0, .1f, 1.4f ); Shutters( 1.4f, 1.2f, .95f, 1.35f, "wframe" ); Shutters( 6.7f, 1.1f, .95f, 1.35f, "wframe" ); Use( "terra" ); Roof( PLAST, new Vector3[] { v3( 2.3f, -1.85f, 2.42f ), v3( 6.7f, -1.85f, 2.42f ), v3( 6.7f, 0, 2.72f ), v3( 2.3f, 0, 2.72f ) }, Xp, .1f ); for ( int i = 0; i <= 17; i++ ) T( PLAST, v3( 2.36f + i * .252f, -1.86f, 2.45f ), v3( 2.36f + i * .252f, -.02f, 2.75f ), .12f, .1f, false ); Use( "trim" ); foreach ( float x in new[] { 2.55f, 6.45f } ) T( PAINTW, v3( x, -1.6f, .02f ), v3( x, -1.6f, 2.36f ), .14f, .14f ); T( PAINTW, v3( 2.4f, -1.6f, 2.3f ), v3( 6.6f, -1.6f, 2.3f ), .1f, .14f ); KitPut( "light_float_s", Wd( v3( 2.8f, 3, C1 ) ), 0, part ); KitPut( "light_basket_s", Wd( v3( 7.2f, 3, C1 ) ), 0, part, "white" ); Glow( 2.8f, 3, 2.2f, 6.5f, 1.2f ); Glow( 7.2f, 3, 2.2f, 5.5f, 1f ); Done();
}
var stepNote = "";
if ( Part( "Headland Grounds", default, 0 ) )
{
	void Low( params Vector2[] p ) { for ( int s = 0; s + 1 < p.Length; s++ ) { int n = Math.Max( 1, (int)MathF.Round( (p[s + 1] - p[s]).Length / 2.4f ) ); for ( int k = 0; k < n; k++ ) { var a = Gp( Vector2.Lerp( p[s], p[s + 1], (float)k / n ).x, Vector2.Lerp( p[s], p[s + 1], (float)k / n ).y ); var q = Vector2.Lerp( p[s], p[s + 1], (k + 1f) / n ); var b = Gp( q.x, q.y ); var e = (b - a).WithZ( 0 ).Normal * .03f; Use( "lhwhite" ); Bar( PLAST, a - e + Vector3.Up * .2f, b + e + Vector3.Up * .2f, .4f, 1.2f ); Use( "slab" ); Bar( CONC, a - e + Vector3.Up * .84f, b + e + Vector3.Up * .84f, .5f, .09f ); } } }
	repeat[STONE] = 3.2512f; Low( V2( -250.2f, -1039.5f ), V2( -254, -1038.6f ), V2( -259.6f, -1038.4f ), V2( -260.8f, -1044 ), V2( -260.4f, -1050.4f ), V2( -252, -1051.3f ), V2( -243, -1051.4f ), V2( -234.6f, -1050 ), V2( -231.6f, -1044 ), V2( -231.4f, -1035 ), V2( -233.6f, -1027 ), V2( -238.8f, -1025.8f ), V2( -239.6f, -1031 ), V2( -242.2f, -1037.6f ), V2( -245.8f, -1039.5f ) );
	// steps from the end of the track to the top: 37 risers of 0.19 m
	const int NS = 37; const float YS = -1030.35f, GO = .235f; float zs = Ground( -248, YS + .6f ) + .02f, zr = (TOPZ + .02f - zs) / NS; float worst = -9; for ( int k = 1; k <= NS; k++ ) { float a = YS - (k - 1) * GO, b = k == NS ? a - 1.2f : a - GO, z = zs + k * zr; for ( float x = -248.9f; x <= -247.1f; x += .3f ) foreach ( float y in new[] { a, b } ) if ( k < NS ) worst = MathF.Max( worst, Ground( x, y ) - z ); Use( "slab" ); Box( CONC, v3( -248.8f, b, z - 1.6f ), v3( -247.2f, a, z ) ); } stepNote = $"headland steps rise {zr:0.000}, ground above a tread by at most {worst:0.00}";
	Use( "black" ); foreach ( float x in new[] { -248.88f, -247.12f } ) { var a = v3( x, YS, zs + zr ); var b = v3( x, YS - (NS - 1) * GO, TOPZ + .02f ); T( STEELP, a + Vector3.Up * .95f, b + Vector3.Up * .95f, .05f, .05f ); for ( int i = 0; i <= 6; i++ ) { var p = Vector3.Lerp( a, b, i / 6f ); T( STEELP, p - Vector3.Up * .4f, p + Vector3.Up * .95f, .045f, .045f, false ); } }
	// one parking bay at the end of the track, path across the top
	foreach ( var (p, q) in new[] { (V2( -249.2f, -1027.2f ), V2( -250.6f, -1030.3f )), (V2( -251.6f, -1026.1f ), V2( -255.4f, -1024.6f )), (V2( -252.9f, -1029.9f ), V2( -256.6f, -1028.4f )) } ) { Use( "post" ); T( WOOD, Gp( p.x, p.y, .1f ), Gp( q.x, q.y, .1f ), .2f, .24f ); } Use( "way" ); Way( .8f, .05f, false, true, true, V2( -248, -1041.2f ), V2( -246.3f, -1042.2f ), V2( -243.4f, -1042.1f ) ); Use( "way" ); Way( .8f, .05f, false, false, true, V2( -248, -1041.2f ), V2( -250.6f, -1041.6f ), V2( -253.4f, -1041.7f ) );
	{ var a = Gp( -246.6f, -1029.6f ); Use( "post" ); T( WOOD, a - Vector3.Up * .5f, a + Vector3.Up * 1.9f, .1f, .1f ); Use( "navy" ); B( PAINTW, a.x - .07f, a.y - .45f, a.z + 1.25f, a.x - .045f, a.y + .45f, a.z + 1.85f ); Sign( "P  1 CAR\nLIGHTHOUSE\nUP THE STEPS", v3( a.x - .076f, a.y, a.z + 1.55f ), 180, .055f, new Color( .93f, .92f, .86f ) ); }
	Bench( -234.4f, -1034.5f, Ground( -234.4f, -1034.5f ), 0 ); Done();
}

// ======== 4. The Sandbar on a low deck, west of the eastern steps
if ( Part( "Bar Deck", v3( 26, -957, 12.45f ), 0 ) )
{
	Planks( "planks", 0, 12, 0, 8, 0 ); Use( "pile" ); foreach ( float y in new[] { -.02f, 8.02f } ) T( WOOD, v3( 0, y, -.17f ), v3( 12, y, -.17f ), .06f, .33f ); foreach ( float x in new[] { -.02f, 12.02f } ) T( WOOD, v3( x, 0, -.17f ), v3( x, 8, -.17f ), .06f, .32f ); for ( int i = 0; i <= 4; i++ ) { T( WOOD, v3( i * 2.9f + .2f, 0, -.16f ), v3( i * 2.9f + .2f, 8, -.16f ), .1f, .2f ); foreach ( float y in new[] { .2f, 4, 7.8f } ) T( WOOD, v3( i * 2.9f + .2f, y, G( i * 2.9f + .2f, y ) - .5f ), v3( i * 2.9f + .2f, y, -.06f ), .16f, .16f, false ); }
	Use( "planks" ); float d = -G( 8.6f, -.5f ); int n = Math.Max( 2, (int)MathF.Ceiling( d / .19f ) ); for ( int k = 1; k < n; k++ ) { B( PAINTW, 7.5f, -.05f - k * .32f, -k * d / n - .06f, 9.7f, -.04f - (k - 1) * .32f, -k * d / n ); B( PAINTW, 7.55f, -.07f - (k - 1) * .32f, -k * d / n, 9.65f, -.05f - (k - 1) * .32f, -(k - 1) * d / n - .06f ); } Use( "pile" ); foreach ( float x in new[] { 7.46f, 9.74f } ) T( WOOD, v3( x, 0, -.18f ), v3( x, -n * .32f, -d - .08f ), .06f, .2f );
	foreach ( int q in new[] { 0, 1 } ) { float tx = q == 0 ? 6.75f : 10.45f; KitPut( "tiki_post", Wd( v3( tx, -.75f, G( tx, -.75f ) ) ), q == 0 ? 6 : -8, part, q == 0 ? null : "pale" ); }
	Done();
}
// The Sandbar: open tiki bar on the same deck under a broad double-pitched thatched roof. Same local metres as the deck.
if ( Part( "Beach Bar", v3( 26, -957, 12.45f ), 0 ) )
{
	foreach ( float x in new[] { 1.5f, 6, 10.5f } ) foreach ( float y in new[] { 1.5f, 6.5f } ) { Use( "tiki" ); Lathe( PLAST, v3( x, y, 0 ), new[] { (.17f, 0f), (.17f, .3f), (.12f, .36f), (.12f, 1.5f), (.165f, 1.6f), (.165f, 1.95f), (.12f, 2.05f), (.12f, 3.5f) }, 8, 1 ); } Use( "raw" ); foreach ( float y in new[] { 1.5f, 6.5f } ) T( DARK, v3( 1.2f, y, 3.42f ), v3( 10.8f, y, 3.42f ), .14f, .2f ); foreach ( float x in new[] { 1.5f, 6, 10.5f } ) T( DARK, v3( x, 1.2f, 3.4f ), v3( x, 6.8f, 3.4f ), .12f, .18f ); T( DARK, v3( 4, 4, 5.75f ), v3( 8, 4, 5.75f ), .1f, .18f ); foreach ( float x in new[] { 4.2f, 6, 7.8f } ) T( DARK, v3( x, 4, 3.4f ), v3( x, 4, 5.7f ), .1f, .1f );
	Vector3[] Rect( float x0, float y0, float x1, float y1, float z ) => new[] { v3( x0, y0, z ), v3( x1, y0, z ), v3( x1, y1, z ), v3( x0, y1, z ) }; var e = Rect( -.4f, -.4f, 12.4f, 8.4f, 2.72f ); var m = Rect( 1.3f, 1.3f, 10.7f, 6.7f, 3.6f ); var r = Rect( 3.9f, 3.95f, 8.1f, 4.05f, 5.9f ); for ( int i = 0; i < 4; i++ ) { int j = (i + 1) % 4; Thatch( e[i], e[j], m[j], m[i], 2 ); Thatch( m[i], m[j], r[j], r[i], 4 ); } Use( "thatch" ); T( WOOD, v3( 3.6f, 4, 5.98f ), v3( 8.4f, 4, 5.98f ), .45f, .2f );
	// bamboo counter on three sides with the way in for staff at the east end, back bar with shelves
	void Cane( Vector3 a, Vector3 b ) { int n = (int)((b - a).Length / .15f); Use( "bamboo" ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); Rod( PLAST, p, p + Vector3.Up * 1.02f, .072f, 5 ); } Use( "raw" ); T( DARK, a + Vector3.Up * .52f, b + Vector3.Up * .52f, .12f, 1f ); }
	Cane( v3( 2.45f, 2.55f ), v3( 9.55f, 2.55f ) ); Cane( v3( 2.45f, 2.7f ), v3( 2.45f, 6.25f ) ); Cane( v3( 9.55f, 2.7f ), v3( 9.55f, 5.1f ) ); Use( "raw" ); B( POLISH, 2.2f, 2.3f, 1.04f, 9.8f, 2.95f, 1.1f ); B( POLISH, 2.2f, 2.95f, 1.04f, 2.85f, 6.3f, 1.1f ); B( POLISH, 9.15f, 2.95f, 1.04f, 9.8f, 5.15f, 1.1f ); B( WOOD, 2.35f, 6.3f, 0, 9.65f, 6.38f, 2.5f ); B( POLISH, 3, 5.8f, .86f, 8.9f, 6.3f, .92f ); foreach ( float x in new[] { 3.1f, 6, 8.8f } ) B( WOOD, x - .04f, 5.85f, 0, x + .04f, 6.25f, .86f ); foreach ( float z in new[] { 1.4f, 1.85f } ) B( WOOD, 3.2f, 6.08f, z, 8.7f, 6.3f, z + .035f ); foreach ( float z in new[] { 1.435f, 1.885f } ) foreach ( float x in new[] { 4.6f, 7.2f } ) KitPut( "bottles_row", Wd( v3( x, 6.19f, z ) ), (int)(x * 10 + z * 7) % 2 * 180, part );
			foreach ( var (id, x, y, a) in new[] { ("stool_bar_trio", 4f, 1.95f, 0f), ("stool_bar_trio", 7f, 1.95f, 180f), ("stool_bar_trio", 1.85f, 4.6f, 90f) } ) KitPut( id, Wd( v3( x, y, 0 ) ), a, part );
	Use( "tiki" ); B( DARK, 3.7f, -.62f, 2.72f, 8.3f, -.55f, 3.36f ); foreach ( float x in new[] { 4.2f, 7.8f } ) T( DARK, v3( x, -.58f, 2.8f ), v3( x, 1.5f, 3.35f ), .07f, .07f ); Letters( "neonY", EMIT, "THE SANDBAR", v3( 6, -.65f, 3.04f ), Xp, .42f, .035f, true );
	foreach ( float y in new[] { 1.4f, 6.6f } ) KitPut( "light_festoon_long", Wd( v3( 6, y, 3.36f ) ), 0, part, "amber" ); Glow( 6, 3.4f, 2.7f, 9, 1.4f ); Done();
}
// Rental rack between the bar and the eastern steps, open to the boardwalk
if ( Part( "Surf Rental", v3( 49.5f, -953.4f, Ground( 52.5f, -953.4f ) ), 0 ) )
{
		foreach ( float x in new[] { 1.65f, 4.97f } ) KitPut( "rack_surfboard", Wd( v3( x, 0, 0 ) ), 0, part ); Lean( "surfboard_quiver", v3( 1.65f, -.26f, .36f ), 0, 17.7f ); Lean( "surfboard_quiver_three", v3( 4.97f, -.26f, .36f ), 0, 17.7f ); // four and three boards: one is out on hire
	Use( "post" ); foreach ( float x in new[] { 1.6f, 5f } ) T( WOOD, v3( x, .5f, -.6f ), v3( x, .5f, 3.62f ), .1f, .1f ); Use( "navy" ); B( PAINTW, 1.4f, .36f, 3.06f, 5.2f, .445f, 3.56f ); Letters( "paint", PLAST, "SURF RENTAL", v3( 3.3f, .455f, 3.31f ), Xm, .3f, .045f ); Letters( "paint", PLAST, "SURF RENTAL", v3( 3.3f, .35f, 3.31f ), Xp, .3f, .045f );
	{ float x = 57.9f, y = -954.2f; Sand( "kayak:coral", x, y, 9, -.03f ); } Done();
}
// ======== 5. Boardwalk from the bar past the eastern steps to the bike path
if ( Part( "Dune Boardwalk", default, 0 ) )
{
	void Walk( float half, float start, float finish, bool ropes, params Vector2[] pts )
	{
		var c = new List<Vector2>(); for ( int k = 0; k + 1 < pts.Length; k++ ) { Vector2 a = pts[Math.Max( 0, k - 1 )], b = pts[k], d = pts[k + 1], e = pts[Math.Min( pts.Length - 1, k + 2 )]; for ( int i = 0; i < 12; i++ ) { float t = i / 12f; c.Add( (b * 2 + (d - a) * t + (a * 2 - b * 5 + d * 4 - e) * t * t + (b * 3 - a - d * 3 + e) * t * t * t) * .5f ); } } c.Add( pts[^1] );
		float total = 0; for ( int i = 0; i + 1 < c.Count; i++ ) total += (c[i + 1] - c[i]).Length; int n = (int)(total / .3f); float w = total / n; Vector2 At( float s ) { for ( int i = 0; i + 1 < c.Count; i++ ) { float l = (c[i + 1] - c[i]).Length; if ( s <= l || i + 2 == c.Count ) return Vector2.Lerp( c[i], c[i + 1], MathF.Min( 1, s / l ) ); s -= l; } return c[^1]; }
		var p = Enumerable.Range( 0, n ).Select( i => At( (i + .5f) * w ) ).ToArray(); var dir = Enumerable.Range( 0, n ).Select( i => (p[Math.Min( n - 1, i + 1 )] - p[Math.Max( 0, i - 1 )]).Normal ).ToArray(); var z = p.Select( ( q, i ) => new[] { -1f, -.5f, 0, .5f, 1f }.Max( o => Ground( q.x - dir[i].y * half * o, q.y + dir[i].x * half * o ) ) + .1f ).ToArray();
		for ( int pass = 0; pass < 6; pass++ ) { var y = (float[])z.Clone(); for ( int i = 1; i + 1 < n; i++ ) z[i] = MathF.Max( y[i], (y[i - 1] + y[i] + y[i + 1]) / 3 ); } for ( int i = 0; i < n; i++ ) { if ( start > 0 ) z[i] = MathF.Max( z[i], start - i * .03f ); if ( finish > 0 ) z[i] = MathF.Max( z[i], finish - (n - 1 - i) * .045f ); if ( start == 0 && i < 2 ) z[i] -= .05f * (2 - i) - .01f; if ( finish == 0 && i > n - 3 ) z[i] -= .05f * (i - n + 3) - .01f; }
		for ( int i = 0; i < n; i++ )
		{	Use( Tone() ); // each board leans with the slope, so that the way stays smooth
			float za = i == 0 ? z[0] : (z[i - 1] + z[i]) / 2, zb = i == n - 1 ? z[i] : (z[i] + z[i + 1]) / 2, h = half + Rr( -.02f, .02f ), u0 = R01(), v0 = .13f + R01() * .22f; var f = v3( dir[i].x, dir[i].y ); var s = v3( -f.y, f.x ); var o = v3( p[i].x, p[i].y ); float g = w / 2 - .006f; Vector3 E( int a, int b, float t ) => o + f * (a * g) + s * (b * h) + Vector3.Up * ((a < 0 ? za : zb) - t);
			Vector2 C( Vector3 q ) => new( u0 + Vector3.Dot( q - o, s ) / 2.2f, v0 + (Vector3.Dot( q - o, f ) + (za - q.z) * .5f) / 2.2f ); void Q( Vector3 nn, params Vector3[] q ) { if ( Vector3.Dot( Vector3.Cross( q[1] - q[0], q[2] - q[0] ), nn ) < 0 ) Array.Reverse( q ); Face( PAINTW, q, q.Select( C ).ToArray() ); }
			Q( Vector3.Up, E( -1, -1, 0 ), E( 1, -1, 0 ), E( 1, 1, 0 ), E( -1, 1, 0 ) ); Q( Vector3.Down, E( -1, -1, .05f ), E( 1, -1, .05f ), E( 1, 1, .05f ), E( -1, 1, .05f ) ); foreach ( int k in new[] { -1, 1 } ) { Q( f * k, E( k, -1, 0 ), E( k, 1, 0 ), E( k, 1, .05f ), E( k, -1, .05f ) ); Q( s * k, E( -1, k, 0 ), E( 1, k, 0 ), E( 1, k, .05f ), E( -1, k, .05f ) ); }
		}
		for ( int i = 0; i + 4 < n; i += 5 ) { int j = Math.Min( n - 1, i + 5 ); foreach ( int k in new[] { -1, 1 } ) { Use( "pile" ); var a = v3( p[i].x - dir[i].y * k * (half - .15f), p[i].y + dir[i].x * k * (half - .15f), z[i] - .12f ); var b = v3( p[j].x - dir[j].y * k * (half - .15f), p[j].y + dir[j].x * k * (half - .15f), z[j] - .12f ); T( WOOD, a, b, .09f, .14f, false ); } }
		for ( int i = 0; i < n; i += 5 ) foreach ( int k in new[] { -1, 1 } ) { float X = p[i].x - dir[i].y * k * (half - .15f), Y = p[i].y + dir[i].x * k * (half - .15f), g = Ground( X, Y ); if ( z[i] - g < .3f ) continue; Use( "pile" ); T( WOOD, v3( X, Y, g - .5f ), v3( X, Y, z[i] - .1f ), .12f, .12f, false ); }
		if ( ropes ) for ( int i = 0; i < n; i += 10 ) if ( p[i].x is > 67 and < 97 ) foreach ( int k in new[] { -1, 1 } ) { Vector3 E( int j ) => v3( p[j].x - dir[j].y * k * (half + .12f), p[j].y + dir[j].x * k * (half + .12f), z[j] ); if ( k > 0 && p[i].x < 71.5f ) continue; var a = E( i ); Use( "post" ); T( WOOD, a - Vector3.Up * .7f, a + Vector3.Up * (.85f + Rr( -.04f, .04f )), .1f, .1f ); int m = i + 10; if ( m >= n || p[m].x >= 97 ) continue; var b = E( m ); Use( "rope" ); for ( int j = 0; j < 4; j++ ) { Vector3 Q( int g ) { float u = g / 4f; return Vector3.Lerp( a, b, u ) + Vector3.Up * (.74f - .5f * u * (1 - u)); } T( RUBBER, Q( j ), Q( j + 1 ), .035f, .035f, false ); } }
	}
	Walk( 1f, 12.45f, 14.2f, false, V2( 38.05f, -951.2f ), V2( 45, -948.4f ), V2( 56, -947.6f ), V2( 65, -946.6f ), V2( 70, -943.9f ), V2( 70.4f, -940.62f ) ); Done();
}
// Timber mats rolled out on the sand from every opening in the wall, with a rinse shower and a barrel at the head of each.
void Mat( float half, params Vector2[] pts )
{
	var l = Resample( pts, .3f ); for ( int i = 0; i + 1 < l.Count; i++ )
	{
		Use( Tone() );
		var f = (l[i + 1] - l[i]).Normal; var s = new Vector2( -f.y, f.x ); var a = l[i] + f * .006f; var b = l[i] + f * .288f; float sink = .05f - .02f * N1( i * .3f + pts[0].x ), h = half + Rr( -.03f, .03f ), u0 = R01(), v0 = .13f + R01() * .22f;
		Vector3 E( Vector2 p, float o ) { var q = p + s * o; var m = p + s * (o * .5f); return v3( q.x, q.y, MathF.Max( Ground( q.x, q.y ), Ground( m.x, m.y ) - .02f ) + sink ); } var p0 = E( a, -h ); var p1 = E( b, -h ); var p2 = E( b, h ); var p3 = E( a, h ); var d = Vector3.Up * .09f; float len = h * 2 / 2.2f;
		void Q( Vector3 n, Vector3 a0, Vector3 a1, Vector3 a2, Vector3 a3, float w ) { var p = new[] { a0, a1, a2, a3 }; var t = new Vector2[] { new( u0, v0 ), new( u0, v0 + w ), new( u0 + len, v0 + w ), new( u0 + len, v0 ) }; if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), n ) < 0 ) { Array.Reverse( p ); Array.Reverse( t ); } Face( PAINTW, p, t ); } var fw = v3( f.x, f.y ); Q( Vector3.Up, p0, p1, p2, p3, .13f ); Q( -fw, p0, p0 - d, p3 - d, p3, .04f ); Q( fw, p1, p1 - d, p2 - d, p2, .04f );
	}
}
void Rinse( float x, float y ) => Pole( RINSES, x, y, 0, .03f, 200 );
void Barrel( float x, float y ) => Pole( BINS, x, y, 0, 0, 60 );
if ( Part( "Beach Access West", default, 0 ) ) { Mat( .9f, V2( -170, -943.1f ), V2( -169.2f, -958 ), V2( -165.6f, -979.6f ) ); Mat( 1.2f, V2( -62, -943.1f ), V2( -61.6f, -962 ), V2( -60, -978 ) ); Mat( .9f, V2( -61.2f, -966.5f ), V2( -53, -972.2f ), V2( -44.4f, -973.8f ) ); Rinse( -172.8f, -945 ); Barrel( -167.2f, -944.6f ); Barrel( -65.2f, -944.5f ); Mat( 1.1f, V2( -100, -943.4f ), V2( -100, -950 ) ); Rinse( -94.8f, -944.8f ); Barrel( -104.9f, -944.6f ); Mat( 1.1f, V2( 0, -943.4f ), V2( .4f, -955.6f ) ); Rinse( 5, -944.8f ); Barrel( -4.9f, -944.6f ); Done(); }
if ( Part( "Beach Access East", default, 0 ) ) { Mat( 1.1f, V2( 45.2f, -949.6f ), V2( 46.2f, -960 ), V2( 46, -975 ) ); Mat( .9f, V2( 45, -943.1f ), V2( 45.1f, -947.4f ) ); Mat( 1.2f, V2( 175, -941.2f ), V2( 175, -958 ), V2( 174, -971 ) ); Mat( .9f, V2( 174.6f, -961.5f ), V2( 168, -966.6f ), V2( 163.3f, -968.9f ) ); Mat( .9f, V2( 262, -941.4f ), V2( 262.4f, -958 ), V2( 262, -973 ) ); Rinse( 48, -945 ); Rinse( 178.2f, -943.4f ); Rinse( 265, -943.6f ); Barrel( 42.6f, -944.6f ); Barrel( 172.3f, -943 ); Barrel( 259.4f, -943.2f ); Done(); }
// The one white boardwalk goes on from the promenade's east end (x 74, z 14.2) down to the marina road, across it at kerb height, and on to Ocean Front Walk (x 128, z 12.3):
// the same strips as in town, white boards y -940.6 to -937.3 and the green bike path to -934.9.
if ( Part( "Beach Bike Path", default, 0 ) )
{
	const float XZ = 12.475f; var xs = new List<float>(); for ( int i = 0; i <= 15; i++ ) xs.Add( 74 + i * 2.75f ); xs.Add( 117.7f ); xs.Add( 124.3f ); xs.Add( 128 );
	var zs = xs.Select( x => x <= 74 ? 14.2f : x >= 128 ? 12.3f : x > 117.6f ? XZ : Ground( x, -938 ) + .12f ).ToArray();
	float Zf( float x ) { for ( int i = 0; i + 1 < xs.Count; i++ ) if ( x <= xs[i + 1] ) return zs[i] + (zs[i + 1] - zs[i]) * Math.Clamp( (x - xs[i]) / (xs[i + 1] - xs[i]), 0, 1 ); return zs[^1]; }
	// boards as in harbour2.cs: 0.30 m, across the walk, 12 mm joints, with a closed edge on both sides
	int n = (int)MathF.Round( 54 / .3f ); for ( int i = 0; i < n; i++ ) { Use( Tone() ); float a = 74 + i * .3f, b = a + .3f - .012f, u = R01() * 3, v = .13f + R01() * .2f; var c = new[] { v3( a, -940.6f, Zf( a ) ), v3( b, -940.6f, Zf( b ) ), v3( b, -937.3f, Zf( b ) ), v3( a, -937.3f, Zf( a ) ) }; Face( PAINTW, c, c.Select( p => new Vector2( p.y / 2.2f + u, v + (p.x - a) / 2.2f ) ).ToArray() ); }
	void Side( string st, string m, float y, int d, float deep ) { Use( st ); for ( int i = 0; i + 1 < xs.Count; i++ ) F( m, v3( 0, d ), v3( xs[i], y, zs[i] - deep ), v3( xs[i + 1], y, zs[i + 1] - deep ), v3( xs[i + 1], y, zs[i + 1] ), v3( xs[i], y, zs[i] ) ); } Side( "palet", WOOD, -940.6f, -1, .45f ); Side( "bike", CONC, -934.9f, 1, .45f );
	Use( "palet" ); F( WOOD, Xp, v3( 128, -940.6f, 11.9f ), v3( 128, -937.3f, 11.9f ), v3( 128, -937.3f, 12.3f ), v3( 128, -940.6f, 12.3f ) );
	Use( "bike" ); for ( int i = 0; i + 1 < xs.Count; i++ ) { float a = xs[i], b = xs[i + 1] - .006f; F( CONC, Vector3.Up, v3( a, -937.3f, Zf( a ) ), v3( b, -937.3f, Zf( b ) ), v3( b, -934.9f, Zf( b ) ), v3( a, -934.9f, Zf( a ) ) ); } F( CONC, Xp, v3( 128, -937.3f, 11.9f ), v3( 128, -934.9f, 11.9f ), v3( 128, -934.9f, 12.3f ), v3( 128, -937.3f, 12.3f ) );
	void Mark( string st, float x0, float x1, float y0, float y1 ) { Use( st ); const float up = .009f; var cuts = new[] { x0 }.Concat( xs.Where( q => q > x0 + .01f && q < x1 - .01f ) ).Append( x1 ).ToArray(); for ( int i = 0; i + 1 < cuts.Length; i++ ) F( PLAST, Vector3.Up, v3( cuts[i], y0, Zf( cuts[i] ) + up ), v3( cuts[i + 1], y0, Zf( cuts[i + 1] ) + up ), v3( cuts[i + 1], y1, Zf( cuts[i + 1] ) + up ), v3( cuts[i], y1, Zf( cuts[i] ) + up ) ); }
	foreach ( float y in new[] { -937.2f, -935.1f } ) Mark( "paint", 74, 128, y, y + .1f ); for ( float x = 75; x < 127; x += 3 ) Mark( "bikey", x, x + 1, -936.15f, -936.06f );
	// sand lying over the edges
	void Drift( float x, float y, float rx, float ry ) { Use( "sandy" ); float s = x * 3.1f + y; Vector3 E( int i ) { i %= 18; float a = i * MathF.Tau / 18, X = x + rx * (.55f + .45f * N1( s + i * .9f )) * MathF.Cos( a ), Y = y + ry * (.55f + .45f * N1( s + i * 1.1f + 9 )) * MathF.Sin( a ); return v3( X, Y, Zf( X ) + .012f ); } for ( int i = 0; i < 18; i++ ) F( CONC, Vector3.Up, E( i ), E( i + 1 ), v3( x, y, Zf( x ) + .035f ) ); }
	foreach ( var (x, y, a, b) in new[] { (76.5f, -940.35f, 2.2f, .25f), (84f, -940.3f, 3.4f, .3f), (95.5f, -940.25f, 3f, .35f), (106f, -940.3f, 4f, .3f), (81f, -935.15f, 3f, .25f), (91f, -935.12f, 2.4f, .22f), (102f, -935.15f, 4f, .25f), (112.5f, -935.1f, 2.6f, .2f), (126f, -940.3f, 1.2f, .3f) } ) Drift( x, y, a, b );
	foreach ( float x in new[] { 87f, 112f } ) Globes( x, -937.85f, Zf( x ), 0, 1, false );
	void Guide( float x, float y, Vector3 t, params string[] rows ) { var a = Gp( x, y ); var n = v3( t.y, -t.x ); Use( "palet" ); T( WOOD, a - Vector3.Up * .6f, a + Vector3.Up * 2.75f, .1f, .1f ); float w = rows.Max( q => LetterRun( q, .17f ) ) / 2 + .12f, top = 2.72f; foreach ( var q in rows ) { Use( "green" ); var o = a + n * .07f + Vector3.Up * (top - .15f); T( PLAST, o - t * w, o + t * w, .03f, .3f ); Letters( "paint", PLAST, q, o + n * .02f, t, .17f, .026f ); top -= .32f; } }
	Guide( 75.2f, -942.3f, Ym, "^ SURFSIDE", "^ MARINA" ); Guide( 115.4f, -942.3f, Yp, "^ BEACH PIER", "^ SANDBAR" ); Done();
}
// ======== 6. Four lifeguard towers, facing the sea: hut on stilts, deck all round, long ramp behind that meets the mat from the nearest access
void Tower( int no, float x, float y, float yaw )
{
	if ( !Part( $"Lifeguard Tower {no}", v3( x, y, Ground( x, y ) ), yaw ) ) return; const float H = 2, DX = 2.2f, DY0 = -2.25f, DY1 = 2.1f, HX = 1.35f, HY0 = -1.1f, HY1 = 1.4f, W = .06f; float Rz( float q ) => H + 2.62f - .08f * q; Planks( "planks", -DX, DX, DY0, DY1, H );
	Use( "trim" ); foreach ( float px in new[] { -1.95f, 0, 1.95f } ) foreach ( float py in new[] { -1.95f, 1.8f } ) T( PAINTW, v3( px, py, G( px, py ) - .8f ), v3( px, py, H - .05f ), .17f, .17f, false ); foreach ( float py in new[] { DY0, DY1 } ) T( PAINTW, v3( -DX, py, H - .14f ), v3( DX, py, H - .14f ), .06f, .24f ); foreach ( int k in new[] { -1, 1 } ) { T( PAINTW, v3( k * DX, DY0, H - .14f ), v3( k * DX, DY1, H - .14f ), .06f, .23f ); T( PAINTW, v3( k * 2.05f, -1.95f, .25f ), v3( k * 2.05f, 1.8f, H - .3f ), .06f, .13f ); T( PAINTW, v3( k * 1.95f, -2.05f, .25f ), v3( 0, -2.05f, H - .3f ), .06f, .13f ); }
	var A = v3( -HX, HY0 ); var R = v3( HX, HY0 ); var K = v3( HX, HY1 ); var L = v3( -HX, HY1 ); const float HL = 2.7f, SL = HY1 - HY0; var wins = new[] { (A, Xp, .25f, 2.45f), (R, Yp, .35f, 2.15f), (L, Ym, .35f, 2.15f) }; foreach ( var (a, t, s0, s1) in wins ) Open( a, t, s0, s1, H + 1, H + 2, W ); Open( K, Xm, .85f, 1.85f, H, H + 2.12f, W );
	Use( "lgblue" ); Boards( PAINTW, A, Xp, HL, H, _ => Rz( HY0 ), .3f, false ); Use( "lgblue" ); Boards( PAINTW, K, Xm, HL, H, _ => Rz( HY1 ), .3f, false ); Use( "lgblue" ); Boards( PAINTW, R, Yp, SL, H, s => Rz( HY0 + s ), .3f, false ); Use( "lgblue" ); Boards( PAINTW, L, Ym, SL, H, s => Rz( HY1 - s ), .3f, false );
	foreach ( var (px, py, sx, sy) in new[] { (-HX, HY0, -1f, -1f), (HX, HY0, 1f, -1f), (-HX, HY1, -1f, 1f), (HX, HY1, 1f, 1f) } ) Corner( PAINTW, px, py, sx, sy, H, Rz( py ), .1f ); foreach ( var (a, t, s0, s1) in wins ) { Casing( a, t, "trim", PAINTW, s0, s1, H + 1, H + 2, 0, .035f, .08f, false ); Bx( a, t, PAINTW, s0 - .1f, s1 + .1f, H + .95f, H + 1, -.12f, .12f ); var n = v3( t.y, -t.x ); var c = a + t * ((s0 + s1) / 2); Use( "hB" ); T( PAINTW, c + n * .05f + Vector3.Up * (H + 2.1f), c + n * .85f + Vector3.Up * (H + 1.98f), s1 - s0 + .1f, .04f ); Use( "trim" ); foreach ( float s in new[] { s0 + .05f, s1 - .05f } ) T( PAINTW, a + t * s + n * .04f + Vector3.Up * (H + 1.4f), a + t * s + n * .75f + Vector3.Up * (H + 1.97f), .03f, .03f, false ); Letters( "navy", PLAST, no.ToString(), c + n * .045f + Vector3.Up * (H + .5f), t, .62f, .11f ); } Casing( K, Xm, "trim", PAINTW, .85f, 1.85f, H, H + 2.12f, 0, .035f, .08f, false );
	Use( "hB" ); Roof( PAINTW, Up3( v3( -2.05f, -2.05f, Rz( -2.05f ) + .1f ), v3( 2.05f, -2.05f, Rz( -2.05f ) + .1f ), v3( 2.05f, 2.05f, Rz( 2.05f ) + .1f ), v3( -2.05f, 2.05f, Rz( 2.05f ) + .1f ) ), Xp, .1f ); Use( "trim" ); B( PAINTW, -1.5f, -1.98f, Rz( -2 ) + .1f, 1.5f, -1.92f, Rz( -2 ) + .62f ); Letters( "navy", PLAST, "LIFEGUARD", v3( 0, -1.99f, Rz( -2 ) + .36f ), Xp, .32f, .06f ); Use( "raw" ); B( WOOD, -1.2f, HY0 + .15f, H + .62f, 1.2f, HY0 + .55f, H + .67f ); foreach ( float px in new[] { -1.1f, 1.1f } ) B( WOOD, px - .04f, HY0 + .2f, H, px + .04f, HY0 + .5f, H + .62f );
	Railing( v3( -DX + .06f, DY0 + .06f, H ), v3( DX - .06f, DY0 + .06f, H ), true, 1 ); foreach ( int k in new[] { -1, 1 } ) { Railing( v3( k * (DX - .06f), DY0 + .06f, H ), v3( k * (DX - .06f), DY1 - .06f, H ), false, 1 ); Railing( v3( k * (DX - .06f), DY1 - .06f, H ), v3( k * .68f, DY1 - .06f, H ), true, 1 ); }
	const float RL = 6.8f; float g = G( 0, DY1 + RL ) + .03f; Use( "planks" ); for ( int i = 0; i < 5; i++ ) T( PAINTW, v3( -.5f + i * .25f, DY1, H - .025f ), v3( -.5f + i * .25f, DY1 + RL, g - .025f ), .24f, .05f ); for ( int i = 1; i < 14; i++ ) { float q = i / 14f; T( PAINTW, v3( -.6f, DY1 + RL * q, H + (g - H) * q + .01f ), v3( .6f, DY1 + RL * q, H + (g - H) * q + .01f ), .05f, .025f ); } Use( "trim" ); foreach ( int k in new[] { -1, 1 } ) { T( PAINTW, v3( k * .66f, DY1, H - .12f ), v3( k * .66f, DY1 + RL, g - .12f ), .06f, .24f ); T( PAINTW, v3( k * .62f, DY1 + 3.2f, G( k * .62f, DY1 + 3.2f ) - .5f ), v3( k * .62f, DY1 + 3.2f, H + (g - H) * .47f - .1f ), .12f, .12f, false ); Railing( v3( k * .68f, DY1, H ), v3( k * .68f, DY1 + RL, g ), true, .95f ); }
	KitPut( "flag_beach", Wd( v3( 1.75f, 1.75f, Rz( 1.75f ) + .55f ) ), 23, part, "yellow" ); if ( no is 1 or 4 ) KitPut( "rescue_can", Wd( v3( DX, -.7f, H - .15f ) ), 90 + turn, part, no == 4 ? "butter" : null ); else if ( no == 3 ) KitPut( "ring_buoy", Wd( v3( -DX, -.7f, H - .15f ) ), -90 + turn, part ); else Lean( "rescue_board", v3( -DX - .62f, -.6f, G( -DX - .62f, -.6f ) - .05f ), -90, 11 ); Done();
}
Tower( 1, -165, -989, -4 ); Tower( 2, -44, -983, 3 ); Tower( 3, 163, -978, -2 ); Tower( 4, 262, -982, 4 );
// ======== Restrooms and outdoor showers beside the central steps
if ( Part( "Restrooms", v3( -54.5f, -949, 12.44f ), 0 ) )
{
	const float RW = 9, RD = 5.2f, FF = .02f, C1 = 2.6f, EV = 2.95f, W = .2f; var A = v3( 0, 0 ); var R = v3( RW, 0 ); var K = v3( RW, RD ); var L = v3( 0, RD ); Use( "path" ); Box( CONC, v3( -5.55f, -1.9f, -.7f ), v3( RW + .6f, 0, 0 ) ); Box( CONC, v3( -5.55f, 0, -.7f ), v3( 0, 5.8f, 0 ) );
	for ( int i = 0; i < 15; i++ ) { float a = -5.55f + i * 1.01f, b = a + 1.01f; Vector3 E( float s, int q ) { float y = -2.7f - N1( q * .7f ) * .6f; return v3( s, y, G( s, y ) - .1f ); } F( CONC, Vector3.Up, v3( a, -1.9f, 0 ), v3( b, -1.9f, 0 ), E( b, i + 1 ), E( a, i ) ); } // apron runs out under the sand
	Door( A, Xp, .7f, 1.1f, 0, 2.25f, W, "trim", PAINTW, false, "wooden_door_01b", false, 95, teal ); Door( A, Xp, 7.2f, 1.1f, 0, 2.25f, W, "trim", PAINTW, false, "wooden_door_01b", true, 95, teal ); Win( K, Xm, 1.2f, 1.75f, 1.6f, .6f, W ); Win( K, Xm, 6.2f, 1.75f, 1.6f, .6f, W );
	foreach ( var (a, t, l) in new[] { (A, Xp, RW), (R, Yp, RD), (K, Xm, RW), (L, Ym, RD) } ) { Use( "white" ); Skin( CEILM, a.WithZ( -.7f ), t, l, EV ); } Use( "path" ); Box( CONC, v3( -.5f, -1.1f, EV ), v3( RW + .5f, RD + .3f, EV + .2f ) ); foreach ( float x in new[] { .1f, 4.5f, 8.9f } ) Box( CONC, v3( x - .1f, -1f, 0 ), v3( x + .1f, -.8f, EV ) );
	// surf mural between the doors
	void Wave( string st, float d, float z0, float amp, float f, float ph ) { Use( st ); for ( int i = 0; i < 12; i++ ) { float a = 2.3f + i * .367f, b = a + .367f; float Z( float s ) => z0 + amp * MathF.Sin( s * f + ph ); F( PLAST, Ym, v3( a, -d, .3f ), v3( b, -d, .3f ), v3( b, -d, Z( b ) ), v3( a, -d, Z( a ) ) ); } } Use( "coral" ); F( PLAST, Ym, v3( 2.3f, -.008f, .3f ), v3( 6.704f, -.008f, .3f ), v3( 6.704f, -.008f, 2.35f ), v3( 2.3f, -.008f, 2.35f ) ); Use( "canvasY" ); F( PLAST, Ym, Enumerable.Range( 0, 16 ).Select( i => v3( 5.3f + .52f * MathF.Cos( i * MathF.Tau / 16 ), -.014f, 1.45f + .52f * MathF.Sin( i * MathF.Tau / 16 ) ) ).ToArray() ); Wave( "canvasG", .02f, 1.25f, .22f, 2.1f, .4f ); Wave( "canvasW", .026f, 1f, .2f, 2.6f, 2.2f ); Wave( "canvasB", .032f, .9f, .2f, 2.6f, 2.1f );
	Letters( "navy", PLAST, "WOMEN", v3( 1.25f, -.012f, 2.62f ), Xp, .24f, .04f ); Letters( "navy", PLAST, "MEN", v3( 7.75f, -.012f, 2.62f ), Xp, .24f, .04f );
	foreach ( int q in new[] { 0, 1 } )
	{
		float a = q == 0 ? W : 4.56f, b = q == 0 ? 4.44f : RW - W, i0 = q == 0 ? a : b, sg = q == 0 ? 1 : -1; Room( a, W, b, RD - W, FF, C1, "white", TILEW, TILEB, false ); float X( float d ) => i0 + sg * d; void Bz( string m, float d0, float y0, float z0, float d1, float y1, float z1 ) => Box( m, v3( MathF.Min( X( d0 ), X( d1 ) ), y0, z0 ), v3( MathF.Max( X( d0 ), X( d1 ) ), y1, z1 ) );
		Use( "lgblue" ); foreach ( float d in new[] { 1.4f, 2.8f } ) Bz( PLAST, d - .02f, 3.45f, .17f, d + .02f, RD - W, 1.95f ); foreach ( float d in new[] { .02f, 1.42f } ) Bz( PLAST, d, 3.41f, .17f, d + .42f, 3.45f, 1.95f ); foreach ( float d in new[] { .7f, 2.1f } ) Pl( "toilet_a", X( d ), RD - W - .54f, FF, -90 );
		Use( "path" ); Bz( CONC, 3.75f, .7f, .72f, 4.24f, 3.1f, .88f ); Use( "steel" ); Bz( CEILM, 4.215f, .9f, 1.2f, 4.235f, 2.9f, 1.95f ); foreach ( float y in new[] { 1.2f, 1.9f, 2.6f } ) { Rod( GALV, v3( X( 4.12f ), y, .88f ), v3( X( 4.12f ), y, 1.08f ), .016f ); Rod( GALV, v3( X( 4.12f ), y, 1.08f ), v3( X( 3.95f ), y, 1.05f ), .014f ); } Use( "lit" ); Bz( EMIT, 1.4f, 1.9f, C1 - .05f, 2.8f, 2.05f, C1 - .005f ); Glow( X( 2.1f ), 2, C1 - .4f, 6, 1.1f, true );
	}
	foreach ( float x in new[] { -3.9f, -1.7f } ) KitPut( "shower_post_twin", Wd( v3( x, 3.4f, 0 ) ), 0, part );
	KitPut( "wheelchair_beach", Wd( v3( -4.9f, .9f, 0 ) ), 20, part ); // lent out here, beside the way down
	Done();
}
// ======== 7. Sport and sunbathing: courts beside the bar, families in small groups near the ways down, long calm sand between and at both ends
if ( Part( "Volleyball Courts", v3( 2, -966, 0 ), 90 ) )
{
	foreach ( float o in new[] { -14f, 0, 14f } )
	{
		KitPut( "volleyball_net", Wd( v3( 0, o, G( 0, o ) ) ), turn + 90, part, o == 0 ? "navy" : null );
			void Tape( Vector2 a, Vector2 b ) { int n = (int)MathF.Round( (b - a).Length / 1.25f ); var s = new Vector2( -(b - a).Normal.y, (b - a).Normal.x ) * .035f; for ( int i = 0; i < n; i++ ) { var p = Vector2.Lerp( a, b, (float)i / n ); var q = Vector2.Lerp( a, b, (i + 1f) / n ); Vector3 E( Vector2 v ) => v3( v.x, v.y, G( v.x, v.y ) + .06f ); Use( "line" ); F( PLAST, Vector3.Up, E( p - s ), E( q - s ), E( q + s ), E( p + s ) ); } } foreach ( int k in new[] { -1, 1 } ) { Tape( V2( -8, o + k * 4 ), V2( 8, o + k * 4 ) ); Tape( V2( k * 8, o - 4 ), V2( k * 8, o + 4 ) ); }
	}
	Done();
}
// Groups that belong together. x, y is the umbrella; everybody looks out to sea (south), things lie in the shade behind them. v turns the group's colours and pieces.
float J( float d ) => Rr( -d, d );
// two people: a pair of towels, tote, cool box, hat
void Couple( float x, float y, int v ) { Pole( SHADES, x, y, Rr( 0, 40 ) - 20, 0, 24 ); Sand( v % 2 == 0 ? "towel_pair towel_pair:palm_coral" : "towel_pair:stripes_navy towel_pair:waves_stripes", x + J( .2f ), y - 2.15f, J( 9 ), .012f, 60 ); Sand( "spread_couple spread_couple:sky spread_couple:turq", x + J( .15f ), y - .72f, J( 10 ), .012f, 60 ); }
// parents in low chairs, a towel for the children, open cool box and toys, a sandcastle towards the water
void Family( float x, float y, int v ) { Pole( SHADES, x, y, Rr( 0, 40 ) - 20, 0, 24 ); Sand( "chair_low_pair chair_low_pair:navy chair_low_pair:stripe chair_low_pair:butter", x - .75f, y - 1.55f, J( 7 ), .012f, 60 ); Sand( TOWELS, x + 1.35f, y - 2.1f, J( 12 ), .012f, 30 ); Sand( "spread_family spread_family:coral spread_family:sand", x + 1.0f, y - .4f, J( 8 ), .012f, 60 ); if ( v < 2 ) Sand( "sandcastle sandcastle:turq sandcastle:butter", x + .3f + J( .4f ), y - 4.3f, J( 30 ), .012f, 60 ); }
// one with a book on a lounger, a towel over sand beside it
void Reader( float x, float y, int v ) { Pole( v % 2 == 0 ? "parasol_tilt parasol_tilt:foam parasol_tilt:sky" : "parasol_rib:navy parasol_rib:green parasol_rib:butter", x, y, 0, 0, 24 ); Sand( v % 2 == 0 ? "lounger_low lounger_low:butter lounger_low:coral" : "lounger_sling:stripe lounger_sling lounger_sling:coral", x - .65f, y - 2f, J( 6 ), .012f, 60 ); Sand( v % 2 == 0 ? TOWELS : "towel_bunched:sun towel_bunched towel_bunched:palm towel_bunched:border_navy", x + .75f, y - 1.95f, J( 14 ), .012f, 30 ); Sand( "spread_reader spread_reader:white spread_reader:brown", x + .1f, y - .62f, J( 12 ), .012f, 60 ); }
// a few friends: chairs of different kinds round their radio
void Friends( float x, float y, int v ) { Pole( SHADES, x, y, Rr( 0, 40 ) - 20, 0, 24 ); Sand( "lounger_low_pair lounger_low_pair:coral lounger_low_pair:navy", x - 1.05f, y - 1.95f, J( 5 ), .012f, 60 ); Sand( "chair_beach_sling chair_beach_sling:navy chair_beach_sling:butter chair_low:green", x + .95f, y - 1.7f, -14 + J( 5 ), .012f, 60 ); Sand( "spread_surfer:green spread_surfer spread_surfer:coral", x + .3f, y - .62f, J( 10 ), .012f, 60 ); }
void Stuck( string board, float x, float y, float yaw, float back ) => Lean( board, v3( x, y, Ground( x, y ) - .34f ), yaw, back );
// surfers between two sessions: towels, duffel and radio, boards standing in the sand and one laid down
void Surfers( float x, float y, int v ) { Sand( TOWELS, x - .62f, y - 2.2f, J( 9 ), .012f, 30 ); Sand( "towel_bunched:waves towel_bunched:border towel_bunched:border_coral", x + .55f, y - 1.75f, J( 60 ), .012f, 60 ); Sand( "spread_surfer spread_surfer:coral spread_surfer:green", x, y - .55f, J( 10 ), .012f, 60 ); Stuck( v == 0 ? "surfboard_long_up:foam" : "surfboard_long_up:white", x - 1.1f, y + .1f, -12, 4 ); Stuck( v == 0 ? "surfboard_short_up:coral" : "surfboard_fish_up", x + .95f, y + .2f, 14, 6 ); if ( v == 1 ) Sand( "surfboard_short:sky", x + 1.85f, y - 1.9f, 9 ); }
if ( Part( "Sunbathers West", default, 0 ) )
{
		Family( -125.5f, -976.5f, 0 ); Couple( -119.2f, -980.4f, 0 ); Reader( -112.8f, -977.2f, 0 ); // beside the pier
		Couple( -74.2f, -979.8f, 1 ); Surfers( -67.6f, -983.6f, 0 ); Family( -54.4f, -982.4f, 1 ); // foot of the central mat
	{ var a = Gp( -131.6f, -1004.4f ); Use( "trim" ); T( PAINTW, a - Vector3.Up * .6f, a + Vector3.Up * 2, .1f, .1f ); B( PAINTW, a.x - .55f, a.y + .03f, a.z + 1.25f, a.x + .55f, a.y + .055f, a.z + 2f ); Use( "canvasR" ); F( PLAST, Yp, v3( a.x - .55f, a.y + .062f, a.z + 1.74f ), v3( a.x + .55f, a.y + .062f, a.z + 1.74f ), v3( a.x + .55f, a.y + .062f, a.z + 2f ), v3( a.x - .55f, a.y + .062f, a.z + 2f ) ); Letters( "paint", PLAST, "WARNING", v3( a.x, a.y + .07f, a.z + 1.87f ), Xm, .15f, .026f ); Sign( "NO SWIMMING OR SURFING\nWITHIN 100 FEET OF PIER", v3( a.x, a.y + .062f, a.z + 1.5f ), 90, .055f, new Color( .1f, .1f, .12f ) ); }
	{ var a = Gp( -65.6f, -946.4f ); Use( "post" ); foreach ( int k in new[] { -1, 1 } ) T( WOOD, a + v3( k * .75f, 0, -.6f ), a + v3( k * .75f, 0, 2.15f ), .1f, .1f ); Use( "navy" ); B( PAINTW, a.x - .9f, a.y + .05f, a.z + 1, a.x + .9f, a.y + .09f, a.z + 2.1f ); Letters( "paint", PLAST, "SABLE BEACH", a + v3( 0, .1f, 1.92f ), Xm, .17f, .028f ); Sign( "BEACH HOURS 6 AM TO 10 PM\nFIRES IN FIRE RINGS ONLY\nNO GLASS     NO VEHICLES\nSWIM NEAR A LIFEGUARD", a + v3( 0, .1f, 1.42f ), 90, .055f, new Color( .96f, .95f, .9f ) ); } Done();
}
if ( Part( "Sunbathers Bar", default, 0 ) ) { Friends( .4f, -978.4f, 0 ); Couple( 30.6f, -974.6f, 0 ); Reader( 37.6f, -977.4f, 1 ); Done(); } // watching the courts, below the bar
if ( Part( "Sunbathers East", default, 0 ) )
{
	Family( 171.4f, -975.6f, 2 ); Reader( 179.2f, -973.8f, 0 ); Friends( 185.6f, -977.8f, 1 ); // foot of the Palm Avenue mat
	// surfers beside the flags of the surf zone, boards standing by their towels
			Surfers( 252.2f, -977.2f, 1 ); Pole( "flag_beach", 236, -992.8f, 23 ); Pole( "flag_beach", 255.4f, -993.2f, 23, 0, 0 ); Done();
}
if ( Part( "Fire Pits", default, 0 ) )
{
	foreach ( var (x, y) in new[] { (54.6f, -966.4f), (61.4f, -970), (66.8f, -963.6f), (187.6f, -961.4f) } ) // the evening corner beyond the bar, one ring by the palapas
	{
				Sand( x is > 60 and < 63 || x > 100 ? "fire_circle_stone" : x < 60 ? "fire_circle" : "fire_circle:sand", x, y, x * 37 % 90, 0 );
	}
Done();
}
// thatched shade with a round table and stump seats, all one model
void Palapa( float x, float y ) => Pole( "parasol_palapa_table parasol_palapa_table:weathered parasol_palapa_table:golden", x, y, x * 53 % 360, -.03f, 12 );
if ( Part( "Palapas", default, 0 ) ) { Palapa( 28.6f, -963.6f ); Palapa( 34.8f, -962.6f ); Palapa( 41, -964 ); // the bar's own tables, then those by Palm Avenue
 Palapa( 182.6f, -965.4f ); Palapa( 189.2f, -967.6f ); Palapa( 195.4f, -964.8f ); Done(); }
// outrigger canoe drawn up on chocks beside the rental rack, float to the west
if ( Part( "Outrigger Canoe", v3( 61.4f, -954.6f, 0 ), 0 ) ) { KitPut( "canoe_outrigger", Gp( 61.4f, -954.6f, -.03f ), 7, part ); Done(); }
// parked behind tower 2, clear of its ramp
if ( Part( "Lifeguard Pickup", v3( -38.6f, -976, Ground( -38.6f, -976 ) ), 78 ) )
{
	Pl( "vista_pickup", 0, 0, -.03f, 0 ); var g = new GameObject( true, "Pickup body" ) { Parent = part }; g.WorldPosition = Wd( v3( 0, 0, .85f ) ) * U; g.WorldRotation = Rotation.FromYaw( turn ); g.Tags.Add( "world" ); var b = g.Components.Create<BoxCollider>(); b.Scale = v3( 5.3f, 1.85f, 1.3f ) * U; b.Static = true;
	Use( "wheel" ); foreach ( float x in new[] { -2.4f, -.75f } ) { foreach ( int k in new[] { -1, 1 } ) T( STEELP, v3( x, k * .8f, .9f ), v3( x, k * .8f, 1.98f ), .05f, .05f, false ); T( STEELP, v3( x, -.85f, 1.98f ), v3( x, .85f, 1.98f ), .05f, .05f ); } foreach ( int k in new[] { -1, 1 } ) T( STEELP, v3( -2.55f, k * .8f, 1.98f ), v3( .6f, k * .8f, 1.98f ), .05f, .05f ); foreach ( var (x, y) in new[] { (-1.12f, .34f), (-1.2f, -.34f) } ) KitPut( "surfboard_long", Wd( v3( x, y, 1.99f ) ), turn - 90, part ); Done();
}
// ======== 9. Shore: rocks at the foot of the headland, rock pools, driftwood and weed
void Rock( Vector3 c, float r )
{
	const int nu = 9, nv = 5; var j = Enumerable.Range( 0, nu * (nv + 1) ).Select( _ => Rr( .78f, 1.14f ) ).ToArray(); float ph = Rr( 0, 6 ), sx = Rr( .85f, 1.35f ), sz = Rr( .55f, .85f ), tilt = Rr( -.3f, .3f ), cs = MathF.Cos( ph ), sn = MathF.Sin( ph );
	Vector3 V( int i, int k ) { float u = i % nu * MathF.Tau / nu, v = -MathF.PI / 2 + k * MathF.PI / nv, q = k is 0 or nv ? .95f : j[k * nu + i % nu], x = MathF.Cos( v ) * MathF.Cos( u ) * sx * q, y = MathF.Cos( v ) * MathF.Sin( u ) * q; return c + v3( x * cs - y * sn, x * sn + y * cs, MathF.Sin( v ) * sz * q + x * tilt ) * r; }
	Use( "rock" ); for ( int k = 0; k < nv; k++ ) for ( int i = 0; i < nu; i++ ) { var p = k == 0 ? new[] { V( 0, 0 ), V( i + 1, 1 ), V( i, 1 ) } : k == nv - 1 ? new[] { V( i, k ), V( i + 1, k ), V( 0, nv ) } : new[] { V( i, k ), V( i + 1, k ), V( i + 1, k + 1 ), V( i, k + 1 ) }; Face( ROCK, p, p.Select( q => new Vector2( q.x + q.z * .6f, q.y + q.z * .8f ) / 1.9f ).ToArray() ); }
}
if ( Part( "Shore Rocks", default, 0 ) )
{
	int placed = 0; for ( int tries = 0; tries < 4000 && placed < 78; tries++ )
	{
		float x = Rr( -232, -172 ), y = Rr( -1101, -1006 ), g = Ground( x, y ); if ( g is < 4.5f or > 13.5f ) continue; float steep = MathF.Max( MathF.Abs( Ground( x - 3, y ) - g ), MathF.Abs( Ground( x, y + 3 ) - g ) ); float near = Math.Clamp( steep / 3, .08f, 1 ) * (.35f + N1( x * .21f + y * .13f )); if ( x > -181 && R01() > .12f || R01() > near ) continue;
		float r = .28f + 1.75f * MathF.Pow( R01(), 2.4f ); Rock( v3( x, y, g + r * Rr( -.05f, .25f ) ), r ); placed++; if ( r > 1 ) for ( int k = 0; k < 2; k++ ) { float a = Rr( 0, 6.28f ), d = r * Rr( 1.1f, 1.7f ), q = r * Rr( .2f, .4f ), X = x + d * MathF.Cos( a ), Y = y + d * MathF.Sin( a ); Rock( v3( X, Y, Ground( X, Y ) + q * .1f ), q ); }
	}
	// three pools: a ragged ring of stones holding still water
	foreach ( var (x, y, r) in new[] { (-184.2f, -1036.5f, 1.5f), (-187.1f, -1029.2f, 1.1f), (-182.3f, -1043.4f, .9f) } )
	{
		float z = Enumerable.Range( 0, 12 ).Average( i => Ground( x + r * MathF.Cos( i * .524f ), y + r * MathF.Sin( i * .524f ) ) ) + .06f; int n = (int)(r * 9); for ( int i = 0; i < n; i++ ) { float a = i * MathF.Tau / n + Rr( -.15f, .15f ), d = r * Rr( .95f, 1.15f ), q = Rr( .22f, .46f ); float X = x + d * MathF.Cos( a ), Y = y + d * MathF.Sin( a ); Rock( v3( X, Y, (Ground( X, Y ) + z) / 2 + .02f ), q ); }
		Use( "pool" ); F( GLASS, Vector3.Up, Enumerable.Range( 0, 14 ).Select( i => v3( x + r * MathF.Cos( i * MathF.Tau / 14 ), y + r * MathF.Sin( i * MathF.Tau / 14 ), z ) ).ToArray() ); for ( int i = 0; i < 5; i++ ) Weed( x + Rr( -r, r ) * .6f, y + Rr( -r, r ) * .6f, .4f, 0 );
	}
	Done();
}
// a tangle of weed: crossing ribbons that taper to points, mostly lying along the tide line
void Weed( float x, float y, float size, float deg )
{
	Use( "weed" ); int n = 5 + rng.Next( 4 ); for ( int i = 0; i < n; i++ )
	{
		float q = (deg + Rr( -38, 38 )) * MathF.PI / 180, l = size * Rr( .5f, 1.1f ), w = Rr( .035f, .09f ), bend = Rr( -.2f, .2f ) * l, ox = x + Rr( -.4f, .4f ) * size, oy = y + Rr( -.16f, .16f ) * size, up = .03f + i * .004f; Vector3 E( float a, float b ) { float u = a * l, v = b + bend * a * a; float X = ox + u * MathF.Cos( q ) - v * MathF.Sin( q ), Y = oy + u * MathF.Sin( q ) + v * MathF.Cos( q ); return Gp( X, Y, up ); }
		F( PLAST, Vector3.Up, E( -1, 0 ), E( -.35f, -w ), E( -.35f, w ) ); F( PLAST, Vector3.Up, E( -.35f, -w ), E( .4f, -w * .8f ), E( .4f, w * .8f ), E( -.35f, w ) ); F( PLAST, Vector3.Up, E( .4f, -w * .8f ), E( 1, 0 ), E( .4f, w * .8f ) );
	}
}
if ( Part( "Strandline", default, 0 ) )
{
	// the tide leaves its line where the sand stands about 0.6 m above the sea; a thinner, older line lies higher
	float Edge( float x, float level ) { for ( float y = -960; y > -1075; y -= .4f ) if ( Ground( x, y ) < level ) return y; return -1075; }
	foreach ( var (level, chance, size) in new[] { (8.62f, .62f, .62f), (9.25f, .2f, .42f) } ) for ( float x = -181; x < 287; x += Rr( .8f, 2.2f ) * (x > 61 ? 1.9f : 1.15f) ) { if ( x is > 89 and < 121 ) continue; float drift = N1( x * .09f + level ); if ( R01() > chance * (.35f + drift * 1.2f) ) continue; float y = Edge( x, level + .18f * (N1( x * .23f ) - .5f) ), slope = MathF.Atan2( Edge( x + 2, level ) - Edge( x - 2, level ), 4 ) * 57.3f; Weed( x, y, size * Rr( .5f, 1.5f ), slope + Rr( -14, 14 ) ); }
		int dw = 0; foreach ( var (x, lv, deg) in new[] { (-176.4f, 9.1f, 24f), (-159.2f, 8.9f, -38f), (-92.1f, 8.95f, -12f), (-187.2f, 9.8f, -63f) } )
		Sand( new[] { "driftwood_log", "driftwood_fork:pale", "driftwood_root", "driftwood_log:pale", "driftwood_fork", "driftwood_log" }[dw++ % 6], x, Edge( x, lv ), deg, .02f );
Done();
}

return new { faceTotal, lampCount, doorCount, stepNote, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
