// Dry Fork shooting range in the Badlands, off the Rattlesnake Loop: pistol bay 10 to 25 m, rifle lanes 50 to 100 m, long range 100 to 250 m against the hill.
//   python sb.py cs lib.cs range.cs          Own root "Gun Range", safe to run again. Run after nature.cs (it clears plants out of the lanes); no split_planes needed. Then range_check.cs. Pictures: range_look.py
// Everything is laid out in the range's own metres: u towards the targets (firing line at u 84), v to the LEFT of the shooters, z above the sea. Models: kit_range.py. Motion and hits: Assets/scripts/ironvale_range.csx.
// Below the firing line the ground falls 6 m into a bowl; behind the last target the hill rises 70 m. No road, trail or house lies behind it (checked 30 Dec 2026 on roads.json, 430 m).
const string ROUGH = "materials/sbox/wall/concrete_rough_a.vmat", STUCCO = "plastere", PAINTED = "metal_painted_c", FLAKED = "metal_painted_c_rust", WOOD = "materials/sbox/floor/wooden_flooring_c_dirty.vmat", GLASS = "materials/sbox/glass/glass_a.vmat", GRAVEL = "floor_gravel_sand_a", TIMB = "wood_trim_02", GLOSS = "materials/sbox/wall/concrete_painted_a.vmat", CEIL = "materials/sbox/ceiling/ceiling_tiles_a.vmat", SAND = "materials/ironvale_cove/cove_sand.vmat";
await Mats( ROUGH, STUCCO, PAINTED, FLAKED, WOOD, GLASS, GRAVEL, TIMB, GLOSS, CEIL, SAND ); await Models( "wooden_door_01a" ); repeat[ROUGH] = 3.2f; repeat[WOOD] = 2.4f; repeat[PAINTED] = 3.2f; repeat[FLAKED] = 3.2f; repeat[GRAVEL] = 3.4f; repeat[SAND] = 4f; repeat[CEIL] = 1.2f;
var type = TypeLibrary.GetType( "IronvaleRange" ) ?? throw new Exception( "ironvale_range.csx did not compile: run living_check.cs" );
const float A = 195, PZ = 66.0f, F = 66.12f, LINE = 84f; float ca = MathF.Cos( A * MathF.PI / 180 ), sa = MathF.Sin( A * MathF.PI / 180 );
Vector3 V( float u, float v, float z ) => new( u, v, z );
Vector3 W( Vector3 l ) => new( -830 + l.x * ca - l.y * sa, -540 + l.x * sa + l.y * ca, l.z );
float G( float u, float v ) { var w = W( V( u, v, 0 ) ); return Ground( w.x, w.y ); }
float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
float Noise( float x, float y ) { int i = (int)MathF.Floor( x ), j = (int)MathF.Floor( y ); float p = x - i, q = y - j; p = p * p * (3 - 2 * p); q = q * q * (3 - 2 * q); return (Hash( i, j ) * (1 - p) + Hash( i + 1, j ) * p) * (1 - q) + (Hash( i, j + 1 ) * (1 - p) + Hash( i + 1, j + 1 ) * p) * q; }
var root = Root( "Gun Range" ); GameObject here = root; GameObject Area( string n ) { var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); g.NetworkMode = NetworkMode.Never; here = g; return g; }
// ---- finishes, one mesh each
var finish = new Dictionary<string, (Color c, bool solid, float smooth, bool shadow)> { ["sand"] = (new( .93f, .88f, .80f ), true, 60, true), ["gravel"] = (new( .80f, .74f, .66f ), true, 40, false), ["concrete"] = (new( .80f, .76f, .69f ), true, 0, true), ["timber"] = (new( .66f, .56f, .46f ), true, 0, true), ["cream"] = (new( .90f, .83f, .68f ), true, 0, true), ["white"] = (new( .88f, .86f, .80f ), true, 0, true), ["green"] = (new( .22f, .34f, .27f ), true, 0, true), ["roof"] = (new( .58f, .56f, .52f ), true, 0, false), ["steel"] = (new( .34f, .37f, .37f ), true, 0, true), ["floor"] = (new( .80f, .74f, .66f ), true, 0, true), ["glass"] = (Color.White, true, 0, false), ["caster"] = (Color.White, false, 0, true) };
var bins = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>(); void Use( string k ) { if ( !finish.ContainsKey( k ) ) throw new Exception( k ); if ( !bins.TryGetValue( k, out var l ) ) bins[k] = l = new(); faces = l; }
void Commit( GameObject g ) { foreach ( var (k, l) in bins ) for ( int i = 0; i < l.Count; i += 4500 ) { faces = l.Skip( i ).Take( 4500 ).Select( q => (q.m, q.p.Select( W ).ToArray(), q.uv) ).ToList(); var s = finish[k]; var mc = Flush( k, g, s.solid, s.smooth, s.c, s.shadow ); if ( k == "caster" && mc is not null ) mc.RenderType = ModelRenderer.ShadowRenderType.ShadowsOnly; } bins.Clear(); faces = new(); }
// a kit piece; look: where its front points, 0 = to the targets, 180 = to the shooters, 90 = to +v
GameObject K( string id, float u, float v, float z, float look, string version = null, bool solid = true, float scale = 1 ) => KitPut( id, W( V( u, v, z ) ), A + look + 90, here, version, scale, null, solid );
Rotation Yaw( float look ) => Rotation.FromYaw( A + look + 90 );
void Beam( Vector3 a, Vector3 b, float w, float h ) => Bar( TIMB, a, b, w, h );
void Glow( float u, float v, float z, float r, Color c ) => Lamp( W( V( u, v, z ) ), r, c, here );

// ======================================================================= Earth: yard and firing line made up level, side banks, backstops, two shelves for the targets
float Out( float u, float v, (float u0, float u1, float v0, float v1) r ) => MathF.Sqrt( MathF.Pow( MathF.Max( 0, MathF.Max( r.u0 - u, u - r.u1 ) ), 2 ) + MathF.Pow( MathF.Max( 0, MathF.Max( r.v0 - v, v - r.v1 ) ), 2 ) );
var level = new[] { (r: (76.6f, 85.8f, -8f, 45.2f), z: PZ - .07f, fall: .20f), (r: (61.5f, 80f, 25.5f, 46f), z: PZ - .07f, fall: .16f), (r: (132.7f, 135.2f, 10.6f, 24.4f), z: 62.62f, fall: .55f), (r: (157.4f, 162f, 11.4f, 23f), z: 61.05f, fall: .5f), (r: (182.6f, 186.2f, 11.2f, 23.2f), z: 59.75f, fall: .5f) };	// each row high enough to be seen over the one before it
var banks = new[] { (r: (89f, 152f, -11.4f, -10.6f), h: 2.5f, w: 4.4f), (r: (90f, 190f, 7.3f, 8.1f), h: 2.3f, w: 3.3f), (r: (90f, 190f, 27.3f, 28.3f), h: 2.6f, w: 3.5f), (r: (90f, 116f, 47.8f, 48.6f), h: 3.0f, w: 4.0f), (r: (116f, 117.5f, 28f, 48f), h: 4.6f, w: 5.8f), (r: (192.5f, 194.5f, 8f, 28f), h: 5.2f, w: 7f) };
float Made( float u, float v )
{
	float z = -99; foreach ( var l in level ) z = MathF.Max( z, l.z - l.fall * Out( u, v, l.r ) ); float up = 0; foreach ( var b in banks ) { float d = Out( u, v, b.r ); if ( d < b.w ) up = MathF.Max( up, b.h * Smooth( 0, 1, 1 - d / b.w ) * (.93f + .14f * Noise( u * .45f, v * .45f )) ); }
	return MathF.Max( z, up > .02f ? G( u, v ) + up : -99 );
}
float Top( float u, float v ) => MathF.Max( G( u, v ), Made( u, v ) );
void Field( string style, string mat, float u0, float u1, float v0, float v1, float step, Func<float, float, float> f )
{	// a skin over the terrain wherever f lies above it; its edge dips under the ground
	int nu = (int)MathF.Round( (u1 - u0) / step ), nv = (int)MathF.Round( (v1 - v0) / step ); var p = new Vector3[nu + 1, nv + 1]; var on = new bool[nu + 1, nv + 1];
	for ( int i = 0; i <= nu; i++ ) for ( int j = 0; j <= nv; j++ ) { float u = u0 + i * step, v = v0 + j * step, z = f( u, v ), g = G( u, v ); on[i, j] = z > g + .02f; p[i, j] = V( u, v, on[i, j] ? z : g - .10f ); }
	Use( style ); for ( int i = 0; i < nu; i++ ) for ( int j = 0; j < nv; j++ ) if ( on[i, j] || on[i + 1, j] || on[i, j + 1] || on[i + 1, j + 1] ) { cancellationToken.ThrowIfCancellationRequested(); Face( mat, new[] { p[i, j], p[i + 1, j], p[i + 1, j + 1] } ); Face( mat, new[] { p[i, j], p[i + 1, j + 1], p[i, j + 1] } ); }
}
{
	var g = Area( "Earthworks" ); Field( "sand", SAND, 52, 126, -22, 62, 1, Made ); Commit( g ); Field( "sand", SAND, 126, 206, -18, 38, 1.25f, Made ); Commit( g );
	// car park and drive from the trail, worn gravel with an uneven edge; the foot path to the yard
	var way = new[] { V( 107.5f, 131.5f, 0 ), V( 101, 119, 0 ), V( 91, 106, 0 ), V( 81, 94, 0 ), V( 75, 84, 0 ) }; float Seg( Vector3 a, Vector3 b, float u, float v ) { var d = b - a; float t = Math.Clamp( ((u - a.x) * d.x + (v - a.y) * d.y) / d.LengthSquared, 0, 1 ); return new Vector2( u - a.x - d.x * t, v - a.y - d.y * t ).Length; }
	float Lot( float u, float v ) { float d = Out( u, v, (64f, 81f, 66f, 86f) ) - 1.4f; for ( int i = 0; i + 1 < way.Length; i++ ) d = MathF.Min( d, Seg( way[i], way[i + 1], u, v ) - 2.9f ); d = MathF.Min( d, Seg( V( 73.5f, 66, 0 ), V( 73.5f, 45, 0 ), u, v ) - 1.1f ); return d + (Noise( u * .8f, v * .8f ) - .5f) * .9f; }
	Field( "gravel", GRAVEL, 58, 114, 43, 136, 1, ( u, v ) => { if ( Lot( u, v ) > 0 ) return -99; float m = -99; for ( int a = -1; a <= 1; a++ ) for ( int b = -1; b <= 1; b++ ) m = MathF.Max( m, Top( u + a * .7f, v + b * .7f ) ); return m + .045f; } ); Commit( g );
}

// ======================================================================= Firing line: slab, open roof on timber posts, benches, lanes
{
	var g = Area( "Club firing line" ); const float U0 = 77.4f, U1 = 85.0f, V0 = -7.4f, V1 = 44.4f, HF = 2.95f, HB = 2.62f; float[] pv = { -6.9f, -.55f, 5.75f, 10.5f, 17.07f, 23.65f, 30.75f, 36.65f, 43.6f };
	float low = 99; for ( float v = V0; v <= V1; v += 1 ) foreach ( float u in new[] { U0, U1 } ) { low = MathF.Min( low, G( u, v ) ); if ( G( u, v ) > PZ - .1f ) throw new Exception( $"ground above the slab at {u} {v}" ); }
	Use( "concrete" ); Box( ROUGH, V( U0, V0, low - .4f ), V( U1, V1, PZ ) ); Use( "steel" ); Box( PAINTED, V( LINE + .55f, V0 + .1f, PZ ), V( LINE + .67f, V1 - .1f, PZ + .012f ) );
	float Z( float u ) => PZ + HB + (HF - HB) * (u - 78.2f) / (84.6f - 78.2f); Use( "timber" );
	foreach ( float v in pv ) foreach ( float u in new[] { 78.2f, 84.6f } ) { Beam( V( u, v, PZ - .02f ), V( u, v, Z( u ) ), .17f, .17f ); foreach ( int s in new[] { -1, 1 } ) if ( v + s * .7f > V0 && v + s * .7f < V1 ) Beam( V( u, v, Z( u ) - .72f ), V( u, v + s * .66f, Z( u ) - .04f ), .09f, .09f ); }
	foreach ( float u in new[] { 78.2f, 84.6f } ) Beam( V( u, V0 - .1f, Z( u ) + .11f ), V( u, V1 + .1f, Z( u ) + .11f ), .15f, .24f ); for ( float v = V0 + .1f; v <= V1; v += 1.29f ) Beam( V( 77.0f, v, Z( 77.0f ) + .32f ), V( 85.9f, v, Z( 85.9f ) + .32f ), .07f, .19f );
	for ( float u = 77.2f; u < 86; u += 1.2f ) Beam( V( u, V0 - .25f, Z( u ) + .45f ), V( u, V1 + .25f, Z( u ) + .45f ), .07f, .05f );
	Use( "steel" ); foreach ( float v in pv ) foreach ( float u in new[] { 78.2f, 84.6f } ) Box( PAINTED, V( u - .11f, v - .11f, PZ ), V( u + .11f, v + .11f, PZ + .16f ) );
	Ribbed( FLAKED, "roof", V( 76.8f, V1 + .3f, Z( 76.8f ) + .49f ), V( 0, -1, 0 ), V( 1, 0, (HF - HB) / 6.4f ), 0, V1 - V0 + .6f, 9.4f );
	Use( "green" ); Box( PAINTED, V( 86.16f, V0 - .3f, Z( 86.2f ) + .30f ), V( 86.20f, V1 + .3f, Z( 86.2f ) + .53f ) ); Box( PAINTED, V( 76.76f, V0 - .3f, Z( 76.8f ) + .30f ), V( 76.80f, V1 + .3f, Z( 76.8f ) + .53f ) );
	// pistol: shelf at 1.02 with a dark edge, partitions between the lanes
	Use( "timber" ); Box( WOOD, V( LINE - .15f, 31.0f, PZ + .96f ), V( LINE + .45f, 42.3f, PZ + 1.02f ) ); for ( int i = 0; i <= 6; i++ ) Beam( V( LINE + .15f, 30.95f + i * 1.9f, PZ ), V( LINE + .15f, 30.95f + i * 1.9f, PZ + .96f ), .09f, .09f ); Use( "green" ); Box( PAINTED, V( LINE + .45f, 31.0f, PZ + .90f ), V( LINE + .47f, 42.3f, PZ + 1.03f ) );
	Commit( g );
	for ( int i = 0; i <= 6; i++ ) K( "divider_lane", LINE - .35f, 30.95f + i * 1.9f, PZ, 180, "green" );
	for ( int i = 0; i < 6; i++ ) { K( $"sign_lane_{i + 1}", 84.49f, 31.9f + i * 1.9f, PZ + 2.55f, 180, null, false ); K( $"sign_lane_{i + 1}", 84.49f, 11.7f + i * 2.15f, PZ + 2.55f, 180, null, false ); }
	for ( int i = 0; i < 6; i++ ) { K( "bench_shooting", LINE - .55f, 11.7f + i * 2.15f, PZ, 180, i % 3 == 1 ? "pale" : null ); if ( i is 0 or 2 or 3 or 5 ) K( "rest_bags", LINE - .25f, 11.7f + i * 2.15f, PZ + .78f, 180, i == 3 ? "green" : null ); }
	for ( int i = 0; i < 4; i++ ) { K( "bench_shooting", LINE - .55f, -4.9f + i * 2.9f, PZ, 180, i == 2 ? "pale" : null ); K( "rest_bags", LINE - .25f, -4.9f + i * 2.9f, PZ + .78f, 180, i == 1 ? "green" : null ); }
	K( "sign_range_pistol", 78.2f, 36.65f - 2.95f, Z( 78.2f ) - .02f, 180 ); K( "sign_range_rifle", 78.2f, 20.3f, Z( 78.2f ) - .02f, 180 ); K( "sign_range_long", 78.2f, 2.6f, Z( 78.2f ) - .02f, 180 );
	K( "barrel_clearing", 78.9f, 26.9f, PZ, 0 ); K( "bench_waiting_timber", 78.75f, 8.1f, PZ, 0 ); K( "bench_waiting_timber", 78.75f, 25.1f, PZ, 0, "dark" ); K( "bin_basket", 78.8f, 29.4f, PZ, 0, "grey" ); K( "extinguisher_wall", 78.31f, 30.75f, PZ + .1f, 0 ); K( "sign_range_rules", 76.2f, 42.0f, PZ - .07f, 180 );
	foreach ( float v in new[] { -3.45f, 2.35f, 8.1f, 14.0f, 20.4f, 27.1f, 33.8f, 40.0f } ) { K( "light_tube_hung_s", 81.4f, v, Z( 81.4f ) + .23f, 90, "green", false ); Glow( 81.4f, v, Z( 81.4f ) - .35f, 7.5f, new Color( 1f, .93f, .80f ) * 1.1f ); }
}
// Real ribbed sheeting seen from both sides, with a flat sheet behind it for the shadow.
void Ribbed( string m, string style, Vector3 o, Vector3 s, Vector3 v, float s0, float s1, float len, float pitch = .42f, float depth = .035f )
{
	v = v.Normal; var n = Vector3.Cross( s, v ).Normal; if ( n.z < 0 ) n = -n; bool flip = Vector3.Cross( s, v ).z < 0; float rep = repeat.GetValueOrDefault( m, 3.2512f ); var at = new List<(float s, float d)>(); for ( int k = 0; k * pitch < s1 - s0; k++ ) foreach ( var (f, d) in new[] { (0f, 0f), (.38f, 0f), (.5f, depth), (.86f, depth), (.98f, 0f) } ) if ( s0 + (k + f) * pitch < s1 ) at.Add( (s0 + (k + f) * pitch, d) ); at.Add( (s1, 0) );
	Use( "caster" ); { Vector3 P( float q, float h ) => o + s * q + v * h - n * .03f; var p = new[] { P( s0, 0 ), P( s1, 0 ), P( s1, len ), P( s0, len ) }; Face( m, p, new Vector2[4] ); Face( m, p.Reverse().ToArray(), new Vector2[4] ); }
	Use( style ); for ( int i = 0; i + 1 < at.Count; i++ ) { var a = at[i]; var b = at[i + 1]; Vector3 P( (float s, float d) q, float h ) => o + s * q.s + v * h + n * q.d; var p = new[] { P( a, 0 ), P( b, 0 ), P( b, len ), P( a, len ) }; var uv = new[] { new Vector2( a.s, 0 ) / rep, new Vector2( b.s, 0 ) / rep, new Vector2( b.s, -len ) / rep, new Vector2( a.s, -len ) / rep }; Face( m, p, uv ); Face( m, p.Reverse().ToArray(), uv.Reverse().ToArray() ); }
}

// ======================================================================= Club house: one room with a counter and empty racks, a back room; every door opens and can be locked by a game mode
void Wall( Vector3 a, Vector3 b, float z0, float h, float t, string mo, string mi, string so, string si, params (float s0, float s1, float z0, float z1)[] gaps )
{	// travel a to b with the outside on the right; openings along it, heights above z0
	var d = (b - a).WithZ( 0 ); float len = d.Length; d = d.Normal; var n = new Vector3( d.y, -d.x, 0 ); Vector3 P( float s, float z, float back ) => (a + d * s - n * back).WithZ( z0 + z ); var cuts = gaps.SelectMany( g => new[] { g.s0, g.s1 } ).Append( 0 ).Append( len ).Distinct().OrderBy( q => q ).ToArray();
	void Panel( float s0, float s1, float z, float y ) { if ( y - z < .005f || s1 - s0 < .005f ) return; Use( so ); Quad( mo, P( s0, z, 0 ), P( s1, z, 0 ), P( s1, y, 0 ), P( s0, y, 0 ) ); Use( si ); Quad( mi, P( s1, z, t ), P( s0, z, t ), P( s0, y, t ), P( s1, y, t ) ); }
	for ( int k = 0; k + 1 < cuts.Length; k++ ) { float s0 = cuts[k], s1 = cuts[k + 1], z = 0; foreach ( var g in gaps.Where( g => g.s0 <= s0 + .001f && g.s1 >= s1 - .001f ).OrderBy( g => g.z0 ) ) { Panel( s0, s1, z, g.z0 ); z = g.z1; } Panel( s0, s1, z, h ); }
	Use( so ); foreach ( var g in gaps ) { Quad( mo, P( g.s0, g.z0, 0 ), P( g.s0, g.z0, t ), P( g.s0, g.z1, t ), P( g.s0, g.z1, 0 ) ); Quad( mo, P( g.s1, g.z0, t ), P( g.s1, g.z0, 0 ), P( g.s1, g.z1, 0 ), P( g.s1, g.z1, t ) ); if ( g.z0 > .01f ) Quad( mo, P( g.s0, g.z0, 0 ), P( g.s1, g.z0, 0 ), P( g.s1, g.z0, t ), P( g.s0, g.z0, t ) ); Quad( mo, P( g.s0, g.z1, t ), P( g.s1, g.z1, t ), P( g.s1, g.z1, 0 ), P( g.s0, g.z1, 0 ) ); }
	foreach ( var g in gaps )
	{	// casing outside and in; glass and a cross bar in the windows
		Use( "green" ); foreach ( float back in new[] { -.03f, t + .005f } ) { void Bx( float s0, float s1, float y0, float y1 ) { var p = P( s0, y0, back ); var q = P( s1, y1, back + .025f ); Box( PAINTED, new Vector3( MathF.Min( p.x, q.x ), MathF.Min( p.y, q.y ), p.z ), new Vector3( MathF.Max( p.x, q.x ), MathF.Max( p.y, q.y ), q.z ) ); } Bx( g.s0 - .09f, g.s0, MathF.Max( 0, g.z0 - .09f ), g.z1 + .09f ); Bx( g.s1, g.s1 + .09f, MathF.Max( 0, g.z0 - .09f ), g.z1 + .09f ); Bx( g.s0, g.s1, g.z1, g.z1 + .09f ); if ( g.z0 > .01f ) Bx( g.s0, g.s1, g.z0 - .09f, g.z0 ); }
		if ( g.z0 < .01f ) continue; Use( "white" ); var up = Vector3.Up; int c = Math.Max( 1, (int)MathF.Round( (g.s1 - g.s0) / 1.1f ) ); for ( int i = 0; i <= c; i++ ) { float s = g.s0 + .025f + (g.s1 - g.s0 - .05f) * i / c; Bar( PAINTED, P( s, g.z0, .09f ), P( s, g.z1, .09f ), .05f, .05f ); } Bar( PAINTED, P( g.s0, g.z0 + .025f, .09f ), P( g.s1, g.z0 + .025f, .09f ), .05f, .05f ); Bar( PAINTED, P( g.s0, g.z1 - .025f, .09f ), P( g.s1, g.z1 - .025f, .09f ), .05f, .05f );
		Use( "glass" ); Quad( GLASS, P( g.s0, g.z0, .088f ), P( g.s1, g.z0, .088f ), P( g.s1, g.z1, .088f ), P( g.s0, g.z1, .088f ) ); Quad( GLASS, P( g.s1, g.z0, .092f ), P( g.s0, g.z0, .092f ), P( g.s0, g.z1, .092f ), P( g.s1, g.z1, .092f ) );
	}
}
int doorCount = 0; void Leaf( Vector3 a, Vector3 b, float s0, float w, float t, bool atEnd, float swing, Color tint )
{	// door leaf standing open into the room; the engine's door component shuts it
	var d = (b - a).WithZ( 0 ).Normal; var n = new Vector3( d.y, -d.x, 0 ); var hinge = a + d * (atEnd ? s0 + w - .03f : s0 + .03f) - n * (t - .03f); var shut = atEnd ? -d : d; float r = swing * MathF.PI / 180; var dir = shut * MathF.Cos( r ) - n * MathF.Sin( r );
	float Turn( Vector3 q ) => A + MathF.Atan2( q.x, -q.y ) * 180 / MathF.PI; float close = Turn( shut ) - Turn( dir ); while ( close > 180 ) close -= 360; while ( close < -180 ) close += 360;
	var g = Put( "wooden_door_01a", W( hinge.WithZ( F + .01f ) ), Turn( dir ), here, (w - .06f) / 1.21f, null, true, tint ); foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; var m = g.Components.Create<Sandbox.Mapping.Door>(); m.TargetAngle = close; m.OpenAwayFromPlayer = false; m.AutoClose = false; doorCount++;
}
{
	var g = Area( "Range Club house" ); const float U0 = 62.6f, U1 = 70.4f, V0 = 27.6f, V1 = 40f, H = 2.75f, T = .2f, VP = 31.4f; float low = 99; for ( float u = U0; u <= U1; u += .6f ) for ( float v = V0; v <= V1; v += 1 ) { low = MathF.Min( low, G( u, v ) ); if ( G( u, v ) > F - .02f ) throw new Exception( $"ground above the floor of the club house {u} {v} {G( u, v )}" ); }
	Use( "concrete" ); Box( ROUGH, V( U0 - .05f, V0 - .05f, low - .4f ), V( U1 + .05f, V1 + .05f, F - .012f ) ); Box( ROUGH, V( U1 + .05f, V0 - .05f, low - .4f ), V( U1 + 2.1f, V1 + .05f, F - .03f ) ); Box( ROUGH, V( 65.2f, V1 + .05f, low - .4f ), V( 67.6f, V1 + 1.3f, F - .03f ) );
	Use( "floor" ); Quad( WOOD, V( U0 + .1f, V0 + .1f, F ), V( U1 - .1f, V0 + .1f, F ), V( U1 - .1f, V1 - .1f, F ), V( U0 + .1f, V1 - .1f, F ) );
	const float DH = 1.95f; float D = 1.05f; Vector3 a = V( U1, V0, 0 ), b = V( U1, V1, 0 ), c = V( U0, V1, 0 ), e = V( U0, V0, 0 );
	Wall( a, b, F, H, T, STUCCO, GLOSS, "cream", "white", (1.1f, 2.7f, .95f, 2.05f), (5.4f, 5.4f + D, 0, DH), (7.3f, 9.4f, .95f, 2.05f), (9.9f, 11.6f, .95f, 2.05f) ); Wall( b, c, F, H, T, STUCCO, GLOSS, "cream", "white", (1.0f, 2.4f, .95f, 2.05f), (3.55f, 3.55f + D, 0, DH) );
	Wall( c, e, F, H, T, STUCCO, GLOSS, "cream", "white", (9.6f, 10.8f, 1.45f, 2.05f) ); Wall( e, a, F, H, T, STUCCO, GLOSS, "cream", "white" ); var pa = V( U1 - T, VP, 0 ); var pb = V( U0 + T, VP, 0 ); Wall( pa, pb, F, H, .12f, GLOSS, GLOSS, "white", "white", (1.2f, 1.2f + D, 0, DH) );
	Use( "cream" ); Box( ROUGH, V( U0 + .01f, V0 + .01f, F + H + .02f ), V( U1 - .01f, V1 - .01f, F + H + .14f ) );	// loft floor: keeps the sun out
	Use( "white" ); Quad( CEIL, V( U0 + .1f, V1 - .1f, F + H ), V( U1 - .1f, V1 - .1f, F + H ), V( U1 - .1f, V0 + .1f, F + H ), V( U0 + .1f, V0 + .1f, F + H ) );
	Use( "green" ); foreach ( var (p, q) in new[] { (V( U1, V0, 0 ), V( U1, V0 + 5.3f, 0 )), (V( U1, V0 + 6.55f, 0 ), V( U1, V1, 0 )), (V( U1, V1, 0 ), V( 66.95f, V1, 0 )), (V( 65.7f, V1, 0 ), V( U0, V1, 0 )), (V( U0, V1, 0 ), V( U0, V0, 0 )), (V( U0, V0, 0 ), V( U1, V0, 0 )) } ) { var d = (q - p).Normal; var n = V( d.y, -d.x, 0 ) * .012f; Quad( PAINTED, (p + n).WithZ( F ), (q + n).WithZ( F ), (q + n).WithZ( F + .55f ), (p + n).WithZ( F + .55f ) ); }
	// roof: two pitches along v, the front one runs on over a porch
	float ur = (U0 + U1) / 2, zr = F + H + 1.35f, k = 1.35f / (U1 + .3f - ur); float R( float u ) => zr - MathF.Abs( u - ur ) * k; Use( "timber" );
	for ( float v = V0 - .35f; v <= V1 + .4f; v += 1.3f ) { Beam( V( ur, v, R( ur ) - .06f ), V( U1 + 2.2f, v, R( U1 + 2.2f ) - .06f ), .07f, .15f ); Beam( V( ur, v, R( ur ) - .06f ), V( U0 - .5f, v, R( U0 - .5f ) - .06f ), .07f, .15f ); }
	foreach ( float v in new[] { V0 + .1f, V0 + 4.1f, V0 + 8.2f, V1 - .1f } ) Beam( V( U1 + 1.9f, v, F - .04f ), V( U1 + 1.9f, v, R( U1 + 1.9f ) - .30f ), .15f, .15f ); Beam( V( U1 + 1.9f, V0 - .4f, R( U1 + 1.9f ) - .22f ), V( U1 + 1.9f, V1 + .4f, R( U1 + 1.9f ) - .22f ), .13f, .18f );
	Ribbed( FLAKED, "roof", V( U1 + 2.3f, V0 - .5f, R( U1 + 2.3f ) + .02f ), V( 0, 1, 0 ), V( -1, 0, k ), 0, V1 - V0 + 1, (U1 + 2.3f - ur) * MathF.Sqrt( 1 + k * k ) ); Ribbed( FLAKED, "roof", V( U0 - .6f, V1 + .5f, R( U0 - .6f ) + .02f ), V( 0, -1, 0 ), V( 1, 0, k ), 0, V1 - V0 + 1, (ur - U0 + .6f) * MathF.Sqrt( 1 + k * k ) );
	Use( "green" ); Bar( PAINTED, V( ur, V0 - .5f, zr + .05f ), V( ur, V1 + .5f, zr + .05f ), .34f, .05f );
	Use( "cream" ); foreach ( var (v, s) in new[] { (V0, -1), (V1, 1) } ) foreach ( float o in new[] { 0f, .2f } ) { float y = v - s * o; var p = new[] { V( U1, y, F + H ), V( U1, y, R( U1 ) - .02f ), V( ur, y, zr - .02f ), V( U0, y, R( U0 ) - .02f ), V( U0, y, F + H ) }; bool outw = o == 0; Face( STUCCO, (s > 0) == outw ? p : p.Reverse().ToArray() ); }
	foreach ( var (x, s) in new[] { (U1, 1), (U0, -1) } ) { var p = new[] { V( x, V0, F + H ), V( x, V1, F + H ), V( x, V1, R( x ) - .02f ), V( x, V0, R( x ) - .02f ) }; Face( STUCCO, s > 0 ? p : p.Reverse().ToArray() ); }
	Commit( g ); var green = new Color( .42f, .52f, .44f ); Leaf( a, b, 5.4f, D, T, true, 92, green ); Leaf( b, c, 3.55f, D, T, false, 92, green ); Leaf( pa, pb, 1.2f, D, .12f, false, 92, new Color( .8f, .78f, .72f ) );
	// fittings: counter, empty racks, two seats. The rest of the floor is free
	K( "counter_trade", 65.6f, 35.9f, F, 0 ); K( "cash_register", 65.6f, 38.0f, F + 1.02f, 180, "black" ); foreach ( float v in new[] { 33.7f, 36.0f, 38.3f } ) K( "rack_long_empty", U0 + T + .005f, v, F, 0, "pale" ); K( "bench_waiting_timber", 69.75f, 35.95f + 1.1f, F, 180 ); K( "board_cork", 64.2f, V1 - T - .005f, F + 1.5f, 270 );
	K( "workbench_steel", 64.4f, V0 + T + .42f, F, 90 ); K( "cabinet_steel_doors", U0 + T + .01f, 30.2f, F, 0, "green" ); K( "cabinet_steel_doors", U0 + T + .01f, 29.2f, F, 0, "green" ); K( "stool_round", 65.0f, V0 + 1.5f, F, 90, "black" );
	foreach ( float v in new[] { 33.6f, 37.8f } ) { K( "light_tube", 66.7f, v, F + H - .002f, 90, null, false ); Glow( 66.7f, v, F + H - .45f, 7, new Color( 1f, .92f, .78f ) * 1.15f ); } K( "light_tube", 66.7f, 29.5f, F + H - .002f, 90, null, false ); Glow( 66.7f, 29.5f, F + H - .45f, 5.5f, new Color( 1f, .92f, .78f ) );
	K( "sign_range_club", U1 + 2.36f, 33.8f, R( U1 + 1.9f ) + .38f, 0 ); K( "light_wall_swan", U1 + .02f, 32.1f, F + 2.45f, 0, null, false ); K( "light_wall_swan", U1 + .02f, 36.0f, F + 2.45f, 0, null, false ); Glow( U1 + .75f, 34.0f, F + 2.0f, 6, new Color( 1f, .86f, .64f ) ); K( "light_wall_swan", 66.35f, V1 + .02f, F + 2.45f, 90, null, false ); Glow( 66.35f, V1 + .8f, F + 2.0f, 5.5f, new Color( 1f, .86f, .64f ) );
	K( "bench_plank_rustic", U1 + .35f, 38.0f, F - .03f, 0, "grey" ); K( "bin_basket", U1 + 1.6f, 40.6f, PZ - .07f, 0, "grey" ); K( "water_tank_poly", 61.4f, 38.6f, Top( 61.4f, 38.6f ) - .02f, 180 );
}

// ======================================================================= Targets
var move = new List<(GameObject g, int kind, int bank)>(); Vector3 runnerEnd = default;
GameObject Mark( string id, float u, float v, float z, string version, int kind, int bank )
{	// an engine Prop, so that the hit of any weapon arrives; plenty of health, static
	var m = Model.Load( $"models/ironvale_kit/{id}.vmdl" ); if ( m is null || m.IsError ) throw new Exception( id ); var g = new GameObject( false, id ); g.Parent = here; g.WorldPosition = W( V( u, v, z ) ) * U; g.WorldRotation = Yaw( 180 ); g.Tags.Add( "world" ); g.Tags.Add( "range_target" );
	var p = g.Components.Create<Prop>(); p.IsStatic = true; p.Model = m; if ( version is not null ) p.MaterialGroup = version; p.Health = 1000000; g.Enabled = true; if ( kind >= 0 ) move.Add( (g, kind, bank) ); return g;
}
{
	var g = Area( "Targets" ); string Pick( int i ) => new[] { null, "coral", "butter" }[i % 3];
	void Popper( float u, float v, int bank, string ver ) { float z = Top( u, v ); K( "target_popper_base", u, v, z - .01f, 180 ); Mark( "target_popper", u, v, z + .06f, ver, 0, bank ); }
	void PopUp( float u, float v, int bank, string ver ) { float z = Top( u, v ); K( "target_lifter", u, v, z - .03f, 180, bank == 0 ? null : "grey" ); Mark( "target_silhouette", u + .05f, v, z + .27f, ver, 1, bank ); }
	void Paper( float u, float v, string ver ) => Mark( "target_paper", u, v, Top( u, v ) - .01f, ver, -1, 0 );
	// pistol, left to right as numbered from the right: paper at 10 and 15 m, plate rack at 15 with poppers behind it, figures from 15 to 25
	Paper( 94, 31.9f, null ); Paper( 99, 33.6f, "sand" ); Paper( 109, 32.4f, null );
	{ float z = Top( 99, 36.65f ); K( "rack_plates_steel", 99, 36.65f, z - .02f, 180 ); for ( int i = 0; i < 6; i++ ) Mark( "plate_round", 99, 36.65f + 1.25f - i * .5f, z + 1.10f, i % 2 == 0 ? null : "coral", 0, 0 ); }
	Popper( 109, 35.3f, 0, null ); Popper( 109, 36.7f, 0, "coral" ); Popper( 109, 38.1f, 0, null ); PopUp( 99, 40.2f, 0, "butter" ); PopUp( 104, 41.6f, 0, null ); PopUp( 104, 39.0f, 0, "coral" ); PopUp( 109, 40.6f, 0, "butter" );
	foreach ( var (m, u) in new[] { (10, 94f), (15, 99f), (25, 109f) } ) K( $"sign_dist_{m}", u, 43.9f, Top( u, 43.9f ) - .1f, 180 );
	// rifle: runner at 50 m, figures at 75, poppers at 100
	{
		const float z = 62.60f; for ( int i = 0; i < 4; i++ ) K( "rail_target", 134, 13.0f + i * 3f, z, 180 ); K( "rail_target_end", 134, 11.15f, z, 180 ); K( "rail_target_end", 134, 23.85f, z, 180 ); var r = Mark( "target_trolley", 134, 12.5f, z, "coral", 3, 1 ); runnerEnd = W( V( 134, 22.5f, z ) ) * U;
	}
	PopUp( 159, 13.2f, 1, null ); PopUp( 159, 17.1f, 1, "coral" ); PopUp( 159, 21.0f, 1, null ); PopUp( 160.5f, 15.2f, 1, "butter" ); for ( int i = 0; i < 4; i++ ) Popper( 184, 12.9f + i * 2.8f, 1, i % 2 == 0 ? null : "coral" );
	K( "sign_dist_50", 132, 25.1f, Top( 132, 25.1f ) - .1f, 180 ); K( "sign_dist_75", 159, 24.4f, Top( 159, 24.4f ) - .1f, 180 ); K( "sign_dist_100", 184, 24.4f, Top( 184, 24.4f ) - .1f, 180 );
	// long range: gongs at 100, 150, 200 and 250 m
	foreach ( var (id, frame, axis, u, v, ver) in new[] { ("gong_round", "gong_frame", 1.55f, 184f, -3.6f, null), ("gong_square", "gong_frame", 1.55f, 184f, .4f, "coral"), ("gong_square", "gong_frame", 1.55f, 234f, -1.5f, (string)null), ("gong_large", "gong_frame_large", 2.05f, 284f, .8f, "butter"), ("gong_large", "gong_frame_large", 2.05f, 334f, -1.2f, null) } )
	{
		float z = 99, hi = -99; foreach ( float a in new[] { -.65f, 0, .65f } ) foreach ( float b in new[] { -.75f, .75f } ) { z = MathF.Min( z, Top( u + a, v + b ) ); hi = MathF.Max( hi, Top( u + a, v + b ) ); } z = MathF.Max( z, hi - .35f ); K( frame, u, v, z, 180, "green" ); Mark( id, u, v, z + axis, ver, 2, 2 );
	}
	K( "sign_dist_100", 183, -6.6f, Top( 183, -6.6f ) - .1f, 180, "butter" ); foreach ( var (m, u) in new[] { (150, 233f), (200, 283f), (250, 332f) } ) K( $"sign_dist_{m}", u, 3.6f, Top( u, 3.6f ) - .1f, 180, "butter", true, 1.5f );
	// flags on the backstops, warnings on the outer banks
	K( "flag_beach", 116.5f, 30, Top( 116.5f, 30 ) - .1f, 180, "red" ); K( "flag_beach", 193.5f, 10, Top( 193.5f, 10 ) - .1f, 180, "red" ); K( "windsock_pole", 88.5f, 9.6f, Top( 88.5f, 9.6f ) - .05f, 90 );
	K( "sign_range_danger", 100, 54.2f, Top( 100, 54.2f ) - .03f, 90 ); K( "sign_range_danger", 116, 55.6f, Top( 116, 55.6f ) - .03f, 90 ); K( "sign_range_danger", 200, 22, Top( 200, 22 ) - .03f, 0 ); K( "sign_range_danger", 120, -17.2f, Top( 120, -17.2f ) - .03f, 270 );
}
// ======================================================================= Flood masts beside the lanes; the light itself is made by the script, because the map's lamps go out beyond 95 m
var floods = new List<Vector3>();
{
	var g = Area( "Range masts" ); foreach ( var (u, v, look) in new[] { (91f, 44.6f, -35f), (103.5f, 44.6f, -35f), (127f, 25.2f, -25f), (152f, 24.6f, -25f), (177f, 24.6f, -25f), (177f, 5.6f, -25f), (227f, 4.6f, -25f), (277f, 5.2f, -20f), (326f, 4.6f, -20f) } ) K( "mast_flood", u, v, Top( u, v ) - .05f, look );
	foreach ( var (u, v, h) in new[] { (93f, 36f, 4f), (104.5f, 37.5f, 4f), (130.5f, 17.5f, 4.5f), (155.5f, 17f, 4.5f), (180.5f, 17f, 4.5f), (180.5f, -1.6f, 4.5f), (230.5f, -1.5f, 4.5f), (280f, .8f, 5f), (330f, -1.2f, 5f) } ) floods.Add( W( V( u, v, Top( u, v ) + h ) ) * U );
}
// ======================================================================= Road side: sign, car park
{
	var g = Area( "Range parking" ); K( "sign_range_road", 99.5f, 128.5f, Top( 99.5f, 128.5f ) - .05f, 60, "green" ); for ( int i = 0; i < 6; i++ ) K( "log_kerb", 63.6f, 68f + i * 3.1f, Top( 63.6f, 68f + i * 3.1f ) + .02f, 90, i % 3 == 1 ? "grey" : null );
	foreach ( var (u, v) in new[] { (82.6f, 65.2f), (63.2f, 88.2f) } ) { K( "light_post_timber", u, v, Top( u, v ), u > 70 ? 200 : 340 ); var o = u > 70 ? V( -.5f, -.4f, 0 ) : V( .5f, -.3f, 0 ); Glow( u + o.x, v + o.y, Top( u, v ) + 2.9f, 9, new Color( 1f, .86f, .62f ) * 1.1f ); } K( "bin_bearproof", 82.0f, 63.6f, Top( 82, 63.6f ) - .02f, 180 );
}
// ======================================================================= Control posts and the brain
{
	var ctl = new GameObject( true, "Range Control" ); ctl.Parent = root; here = ctl; var keys = new List<GameObject>(); var acts = new List<int>();
	void Post( string id, float u, float v, params (int act, string version, string title, string say)[] b )
	{
		K( id, u, v, PZ, 180 ); int n = b.Length; for ( int i = 0; i < n; i++ )
		{	// the plate faces the shooters who stand behind the line; its own +x is on their right
			var q = K( "button_range", u, v, PZ, 180, b[i].version ); q.Name = "Key " + b[i].title; q.WorldPosition += q.WorldRotation * new Vector3( (i - (n - 1) / 2f) * .15f, -.048f, 1.085f ) * U; foreach ( var c in q.Components.GetAll<ModelCollider>() ) c.Static = false;
			var k = q.Components.Create<Sandbox.Mapping.Button>(); k.Mode = Sandbox.Mapping.Button.ButtonMode.Continuous; k.Move = true; k.MoveTarget = q; k.MoveDelta = new Vector3( 0, .008f * U, 0 ); k.AnimationTime = .08f; k.OnSound = ResourceLibrary.Get<SoundEvent>( "sounds/kenney/ui/ui.button.press.sound" ); k.TooltipTitle = k.TooltipTitleOff = b[i].title; k.TooltipDescription = k.TooltipDescriptionOff = b[i].say; k.TooltipIcon = k.TooltipIconOff = "track_changes"; keys.Add( q ); acts.Add( b[i].act );
		}
	}
	(int, string, string, string) up( int act ) => (act, null, "Steel up", "Stands the fallen steel up again"); Post( "post_range_pistol", 83.6f, 30.2f, up( 0 ), (1, "red", "Pop-ups", "Figures come up one after the other. Press again to stop") ); Post( "post_range_pistol", 83.6f, 43.0f, up( 0 ), (1, "red", "Pop-ups", "Figures come up one after the other. Press again to stop") );
	foreach ( float v in new[] { 9.9f, 24.5f } ) Post( "post_range_rifle", 83.6f, v, (2, "red", "Runner", "Starts and stops the running target at 50 m"), (3, "amber", "Speed", "Slow, brisk or fast"), (4, "red", "Pop-ups", "Figures at 75 m come up one after the other. Press again to stop"), up( 5 ) );
	var o = ctl.Components.Create( type, false ); void Set( string n, object v ) => o.GetType().GetProperty( n ).SetValue( o, v ); Set( "Targets", move.Select( m => m.g ).ToList() ); Set( "Kinds", move.Select( m => m.kind ).ToList() ); Set( "Banks", move.Select( m => m.bank ).ToList() ); Set( "Homes", move.Select( m => m.g.WorldPosition ).ToList() ); Set( "Turns", move.Select( m => m.g.WorldRotation ).ToList() );
	Set( "Keys", keys ); Set( "KeyActs", acts ); Set( "RunnerEnd", runnerEnd ); Set( "Line", W( V( LINE, 18, PZ + 1 ) ) * U ); Set( "Floods", floods ); o.Enabled = true; foreach ( var q in ctl.Children ) q.NetworkMode = NetworkMode.Snapshot; ctl.NetworkMode = NetworkMode.Object;
}
// Plants and loose rocks out of the lanes, the yard, the car park and the way
var clutter = scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); int before = clutter.Storage.TotalCount; foreach ( var (u0, u1, v0, v1) in new[] { (60f, 122f, -16f, 58f), (118f, 200f, -12f, 32f), (200f, 336f, -7f, 7f), (60f, 86f, 50f, 90f), (80f, 108f, 90f, 130f) } ) for ( float u = u0; u <= u1; u += 3 ) for ( float v = v0; v <= v1; v += 3 ) { cancellationToken.ThrowIfCancellationRequested(); clutter.Erase( W( V( u, v, Top( u, v ) ) ) * U, 2.4f * U ); } clutter.Flush();
Editor.SceneEditorSession.Active.HasUnsavedChanges = true;
return new { targets = move.Count, keys = 12, doorCount, faceTotal, plantsRemoved = before - clutter.Storage.TotalCount, floods = floods.Count, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
