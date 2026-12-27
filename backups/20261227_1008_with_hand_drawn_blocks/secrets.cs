// Hidden Places: radar station, hill hamlet, airstrip, homestead, Eagle lodge, scrapyard and three small finds.
// Run from tools: python sb.py cs lib.cs secrets.cs      Metres, X east, Y north, Z up.
// ONLY = "" rebuilds everything; a comma list such as "radar,strip" rebuilds just those areas.
string ONLY = "";
const string ROUGH = "materials/sbox/wall/concrete_rough_a.vmat", SLAB = "floor_concrete_a", STUCCO = "plastere", PAINTED = "metal_painted_c", FLAKED = "metal_painted_c_rust", RUST = "materials/sbox/trimsheets/metal/rust_trim.vmat",
	WOOD = "materials/sbox/floor/wooden_flooring_c_dirty.vmat", GLASS = "materials/sbox/glass/glass_a.vmat", FROST = "glass_dotted_a", RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", GRAVEL = "floor_gravel_sand_a", ROCK = "cliff_rock_c", ROCK2 = "floor_rock_a",
	LIGHT = "materials/sbox/fx/light_100.vmat", BLOCKS = "materials/sbox/wall/block_c.vmat", TIMB = "wood_trim_02", WD = "wood_trim_weathered_blend_01", GLOSS = "materials/sbox/wall/concrete_painted_a.vmat", DIRT = "floor_dirt_a", GRASS = "floor_grass_a", SLATE = "roof_tile_a", CLOTH = "plasterbark", TAR = "materials/sbox/roof/roof_bitumen_panels.vmat";
await Mats( ROUGH, SLAB, STUCCO, PAINTED, FLAKED, RUST, WOOD, GLASS, FROST, RUBBER, GRAVEL, ROCK, ROCK2, LIGHT, BLOCKS, TIMB, WD, GLOSS, DIRT, GRASS, SLATE, CLOTH, TAR );
const string SB = "models/sbox/";
await Models( "scrap_ball scrap_block vista_car vista_pickup vista_van vista_truck vista_flatbed old_window wooden_door_01a wooden_door_01c metaldoor02a metaldoor03a metaldoor04a wooden_desk_01 cabinet_a3 cabinetb wardrobe01 dirt_mound_a dirt_mound_b weed_tree_large weed_tree_small water_drum_01 plywood_stack wooden_crate wooden_crate_01 wooden_crate_02 ladder pendant_light old_cooker old_bench tablerounda rake01 lantern tallgrass_a tallgrass_b budleja bulkhead_light woodaxe wheelbarrow toolchest ibc_water_tank skip dangersign01 electricalindustrialpanel1 electricalmeter pipe_stack debris_wood_01 fridge largesaucepan bench_table_01 oak_tree_3 summer_flowers_02 modern_shelving_a6 electricenclosureoldbasket shippingcontainer03 shippingcontainer05 butcher_desk_01"
	+ string.Concat( "home/bentwood_chair/bentwood_chair_damaged home/bentwood_chair/bentwood_chair home/metal_bed_frame_02/metal_bed_frame_02 home/single_mattress/single_mattress home/tv/tv home/wooden_table_01/wooden_table_01 home/wooden_table_02/wooden_table_02 home/wooden_table_03/wooden_table_03 home/metal_chair/metal_chair home/upholstered_armchair/upholstered_armchair home/sofa/sofa industrial/lockers/locker_group_01 industrial/industrial_strip_light/industrial_strip_light industrial/petrol_can/petrol_can_01 industrial/gas_cylinder_tall/gas_cylinder_tall office/office_chair/office_chair street/book_01/books_01 street/book_01/books_02 street/chain_link_fence_panel_01/chain_link_fence_panel_01 street/chain_link_fence_panel_03/chain_link_fence_panel_03 street/concrete_barrier/concrete_barrier street/street_signs/sign_no_entry vehicles/wheels/car_tyre/tyre vehicles/wheels/car_tyre/tyre_with_rim vehicles/car_seat/car_seat warehouse/oil_drums/oil_drum_a warehouse/wooden_pallet/pallet cemetery/watering_can/watering_can home/plastic_bucket/plastic_bucket_a_open home/clock_01/clock_01 bathroom/sink/sink_02 bathroom/toilet/toilet_01 kitchen/kitchen_shelving/kitchen_shelving_01 pickups/healthkit/healthkit home/picture_frame_01/picture_frame_01"
		.Split( ' ' ).Select( s => $" {SB}{s}.vmdl" ) ) );
string S( string n ) => modelCache.Keys.First( k => k.EndsWith( "/" + n + ".vmdl" ) );
repeat[ROUGH] = 3.2f; repeat[SLAB] = 3.2f; repeat[RUBBER] = 6; repeat[ROCK] = 4.5f; repeat[ROCK2] = 2.2f; repeat[WOOD] = 2.4f; repeat[RUST] = 3.2f; repeat[PAINTED] = 3.2f; repeat[FLAKED] = 3.2f; repeat[GRAVEL] = 3.4f; repeat[CLOTH] = 2.5f;
int lampCount = 0, doorCount = 0; bool Do( string k ) => ONLY == "" || ONLY.Split( ',' ).Contains( k );
var root = ONLY == "" ? null : scene.Children.FirstOrDefault( g => g.Name == "Hidden Places" ); root ??= Root( "Hidden Places" );
GameObject Area( string n ) { foreach ( var o in root.Children.Where( c => c.Name == n ).ToArray() ) o.DestroyImmediate(); var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); return g; }
Vector3 V( float x, float y, float z ) => new( x, y, z );
float Yw( float x, float y ) => MathF.Atan2( y, x ) * 57.29578f;

// ---- Finishes: every face goes into a named finish, then Commit() places the area and merges one mesh per finish.
var finish = new Dictionary<string, (Color c, bool solid, float smooth, bool shadow)>
{
	["plain"] = (Color.White, true, 0, true), ["concrete"] = (new( .72f, .72f, .68f ), true, 0, true), ["pale"] = (new( .90f, .88f, .82f ), true, 0, true), ["mint"] = (new( .72f, .80f, .70f ), true, 0, true), ["cream"] = (new( .90f, .83f, .68f ), true, 0, true),
	["olive"] = (new( .34f, .37f, .27f ), true, 0, true), ["grey"] = (new( .50f, .54f, .53f ), true, 0, true), ["steel"] = (new( .34f, .37f, .37f ), true, 0, true), ["dark"] = (new( .12f, .12f, .13f ), true, 0, true), ["red"] = (new( .60f, .19f, .13f ), true, 0, true), ["yellow"] = (new( .80f, .58f, .14f ), true, 0, true), ["blue"] = (new( .22f, .32f, .42f ), true, 0, true), ["orange"] = (new( .86f, .36f, .10f ), true, 40, true),
	["cladding"] = (new( .70f, .62f, .54f ), true, 0, false), ["roof"] = (new( .62f, .50f, .42f ), true, 0, false), ["roofgreen"] = (new( .40f, .50f, .42f ), true, 0, false), ["slate"] = (Color.White, true, 0, true),
	["timber"] = (new( .66f, .58f, .50f ), true, 0, true), ["old"] = (new( .62f, .59f, .55f ), true, 0, true), ["brown"] = (new( .52f, .40f, .31f ), true, 0, true), ["floor"] = (new( .80f, .72f, .64f ), true, 0, true), ["bark"] = (new( .40f, .33f, .28f ), true, 45, true), ["linen"] = (new( .86f, .82f, .72f ), true, 45, true),
	["ground"] = (new( .56f, .50f, .43f ), true, 40, false), ["soil"] = (new( .60f, .52f, .44f ), true, 40, false), ["turf"] = (new( .74f, .78f, .60f ), true, 45, true), ["mark"] = (new( .80f, .78f, .70f ), false, 0, false), ["stone"] = (new( 1.3f, 1.26f, 1.18f ), true, 0, true), ["mortar"] = (new( .66f, .64f, .60f ), true, 0, true),
	["caster"] = (Color.White, false, 0, true), ["glass"] = (Color.White, true, 0, false), ["wire"] = (new( .07f, .07f, .07f ), false, 0, false), ["round"] = (new( .62f, .62f, .58f ), true, 45, true), ["silver"] = (new( .82f, .84f, .84f ), true, 45, true), ["drum"] = (new( .52f, .20f, .13f ), true, 45, true), ["drumblue"] = (new( .24f, .34f, .42f ), true, 45, true), ["tyre"] = (new( .30f, .29f, .28f ), true, 50, true),
	["lit"] = (new( 1f, .93f, .8f ), false, 0, false), ["scope"] = (new( .10f, .55f, .22f ), false, 0, false), ["cell"] = (new( .07f, .10f, .20f ), true, 0, true), ["leafy"] = (new( .42f, .52f, .30f ), false, 0, true)
};
var bins = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
Vector3 origin = default, nestAt = default; float heading = 0, nestYaw = 0;
Vector3 N( Vector3 v ) => nestAt + Rotation.FromYaw( nestYaw ) * v;
Vector3 WF( Vector3 v ) => origin + Rotation.FromYaw( heading ) * v;
Vector3 W( Vector3 v ) => WF( N( v ) );
void Frame( Vector3 o, float yaw = 0 ) { origin = o; heading = yaw; nestAt = default; nestYaw = 0; }
// Build something in its own small frame inside the current one.
void At( Vector3 p, float yaw, Action build ) { var (a, y) = (nestAt, nestYaw); nestAt = N( p ); nestYaw = y + yaw; build(); (nestAt, nestYaw) = (a, y); }
void On( string f, Action build ) { var keep = faces.ToList(); faces.Clear(); build(); if ( !bins.TryGetValue( f, out var l ) ) bins[f] = l = new(); l.AddRange( faces.Select( q => (q.m, q.p.Select( N ).ToArray(), q.uv) ) ); faces.Clear(); faces.AddRange( keep ); }
void Commit( GameObject parent )
{
	foreach ( var (f, l) in bins ) for ( int k = 0; k < l.Count; k += 5000 )
	{
		cancellationToken.ThrowIfCancellationRequested();
		faces.AddRange( l.Skip( k ).Take( 5000 ).Select( q => (q.m, q.p.Select( WF ).ToArray(), q.uv) ) );
		var s = finish[f]; var mc = Flush( f, parent, s.solid, s.smooth, s.c, s.shadow ); if ( f == "caster" ) mc.RenderType = ModelRenderer.ShadowRenderType.ShadowsOnly;
	}
	bins.Clear();
}
GameObject Item( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Color? tint = null, bool solid = true, Rotation? local = null )
	=> Put( modelCache.ContainsKey( id ) ? id : S( id ), W( at ), 0, parent, scale, Rotation.FromYaw( heading + nestYaw ) * (local ?? Rotation.FromYaw( yaw )), solid, tint );
void Light( Vector3 at, float r, Color c, GameObject parent ) { Lamp( W( at ), r, c, parent ); lampCount++; }
void Label( string text, Vector3 at, float yaw, float height, Color c, GameObject parent, int weight = 700 )
{
	var go = new GameObject( true, "Lettering" ); go.Parent = parent; go.WorldPosition = W( at ) * U; go.WorldRotation = Rotation.FromYaw( heading + nestYaw + yaw + 180 );
	var t = go.Components.Create<TextRenderer>(); t.TextScope = new TextRendering.Scope( text, c, 96, "Roboto", weight ); t.Scale = height * U / 70f; t.FogStrength = 1;
}
void Blocker( Vector3 lo, Vector3 hi, GameObject parent, string name = "Collision" ) { var go = new GameObject( true, name ); go.Parent = parent; go.WorldPosition = W( (lo + hi) / 2 ) * U; go.WorldRotation = Rotation.FromYaw( heading + nestYaw ); go.Tags.Add( "world" ); var b = go.Components.Create<BoxCollider>(); b.Static = true; b.Scale = (hi - lo) * U; }

// ---- Shapes
// Surface of revolution about an axis; profile runs from the base outward and up, so faces look out.
void Lathe( string m, Vector3 b, Vector3 axis, (float r, float z)[] prof, int n, bool inside = false )
{
	axis = axis.Normal; var u = Vector3.Cross( axis, MathF.Abs( axis.z ) > .9f ? Vector3.Forward : Vector3.Up ).Normal; var w = Vector3.Cross( axis, u ); float rep = repeat.GetValueOrDefault( m, 3.2512f ), run = 0, big = prof.Max( q => q.r );
	Vector3 P( (float r, float z) q, int i ) { float t = i * MathF.Tau / n; return b + axis * q.z + (u * MathF.Cos( t ) + w * MathF.Sin( t )) * q.r; }
	for ( int k = 0; k + 1 < prof.Length; k++ )
	{
		var a = prof[k]; var c = prof[k + 1]; float next = run + MathF.Sqrt( (a.r - c.r) * (a.r - c.r) + (a.z - c.z) * (a.z - c.z) );
		for ( int i = 0; i < n; i++ )
		{
			float s0 = i * MathF.Tau / n * big / rep, s1 = (i + 1) * MathF.Tau / n * big / rep, t0 = -run / rep, t1 = -next / rep;
			var p = new List<Vector3> { P( a, i ) }; var uv = new List<Vector2> { new( s0, t0 ) };
			if ( a.r > .0005f ) { p.Add( P( a, i + 1 ) ); uv.Add( new( s1, t0 ) ); }
			p.Add( P( c, i + 1 ) ); uv.Add( new( s1, t1 ) ); if ( c.r > .0005f ) { p.Add( P( c, i ) ); uv.Add( new( s0, t1 ) ); }
			if ( inside ) { p.Reverse(); uv.Reverse(); } if ( m == TIMB ) uv = uv.Select( q => new Vector2( q.y, .64f + q.x * .9f ) ).ToList();
			Face( m, p.ToArray(), uv.ToArray() );
		}
		run = next;
	}
}
void Tube( string m, Vector3 a, Vector3 b, float r, int n = 8, bool caps = true ) { float l = (b - a).Length; Lathe( m, a, b - a, caps ? new[] { (0f, 0f), (r, 0f), (r, l), (0f, l) } : new[] { (r, 0f), (r, l) }, n ); }
void Drum( Vector3 b, Vector3 axis, float r = .29f, float h = .88f ) => Lathe( FLAKED, b, axis, new[] { (0f, .02f), (r - .02f, .02f), (r, 0f), (r, h * .32f), (r + .012f, h * .34f), (r, h * .36f), (r, h * .64f), (r + .012f, h * .66f), (r, h * .68f), (r, h), (r - .02f, h), (r - .02f, h - .02f), (0f, h - .02f) }, 18 );
void Tyre( Vector3 c, Vector3 axis, float r = .37f, float w = .23f )
	=> Lathe( RUBBER, c - axis.Normal * w / 2, axis, new[] { (r * .58f, w * .15f), (r * .66f, 0f), (r * .88f, 0f), (r * .97f, w * .08f), (r, w * .2f), (r, w * .8f), (r * .97f, w * .92f), (r * .88f, w), (r * .66f, w), (r * .58f, w * .85f), (r * .6f, w * .5f), (r * .58f, w * .15f) }, 22 );
// Straight wall. Travel a to b with the outside on the right; openings are (from, to, bottom, top) along it.
void Wall( Vector3 a, Vector3 b, float h, float t, string mo, string mi, string fo, string fi, params (float s0, float s1, float z0, float z1)[] gaps )
{
	var d = (b - a).WithZ( 0 ); float len = d.Length; d = d.Normal; var n = new Vector3( d.y, -d.x, 0 );
	Vector3 P( float s, float z, float back ) => a + d * s - n * back + Vector3.Up * z;
	var cuts = gaps.SelectMany( g => new[] { g.s0, g.s1 } ).Append( 0 ).Append( len ).Distinct().OrderBy( q => q ).ToArray();
	void Panel( float s0, float s1, float z0, float z1 ) { if ( z1 - z0 < .005f || s1 - s0 < .005f ) return; On( fo, () => Quad( mo, P( s0, z0, 0 ), P( s1, z0, 0 ), P( s1, z1, 0 ), P( s0, z1, 0 ) ) ); On( fi, () => Quad( mi, P( s1, z0, t ), P( s0, z0, t ), P( s0, z1, t ), P( s1, z1, t ) ) ); }
	for ( int k = 0; k + 1 < cuts.Length; k++ )
	{
		float s0 = cuts[k], s1 = cuts[k + 1], z = 0; foreach ( var g in gaps.Where( g => g.s0 <= s0 + .001f && g.s1 >= s1 - .001f ).OrderBy( g => g.z0 ) ) { Panel( s0, s1, z, g.z0 ); z = g.z1; }
		Panel( s0, s1, z, h );
	}
	On( fo, () =>
	{
		foreach ( var g in gaps )
		{
			Quad( mo, P( g.s0, g.z0, 0 ), P( g.s0, g.z0, t ), P( g.s0, g.z1, t ), P( g.s0, g.z1, 0 ) ); Quad( mo, P( g.s1, g.z0, t ), P( g.s1, g.z0, 0 ), P( g.s1, g.z1, 0 ), P( g.s1, g.z1, t ) );
			if ( g.z0 > .01f ) Quad( mo, P( g.s0, g.z0, 0 ), P( g.s1, g.z0, 0 ), P( g.s1, g.z0, t ), P( g.s0, g.z0, t ) ); Quad( mo, P( g.s0, g.z1, t ), P( g.s1, g.z1, t ), P( g.s1, g.z1, 0 ), P( g.s0, g.z1, 0 ) );
		}
		Quad( mo, P( 0, h, 0 ), P( len, h, 0 ), P( len, h, t ), P( 0, h, t ) );
	} );
}
// Real ribbed sheeting, visible from both sides. s runs right and v up as seen from outside.
void Ribbed( string m, Vector3 o, Vector3 s, Vector3 v, float s0, float s1, Func<float, float> lo, Func<float, float> hi, float pitch = .42f, float depth = .04f )
{
	var n = Vector3.Cross( s, v ).Normal; var at = new List<(float s, float d)>(); (float f, float d)[] shape = { (0, 0), (.38f, 0), (.5f, depth), (.86f, depth), (.98f, 0) };
	float D( float q ) { float f = q / pitch; f -= MathF.Floor( f ); for ( int i = 0; i < shape.Length; i++ ) { var a = shape[i]; var b = i + 1 < shape.Length ? shape[i + 1] : (1, 0); if ( f <= b.Item1 ) return a.d + (b.Item2 - a.d) * (f - a.f) / MathF.Max( .0001f, b.Item1 - a.f ); } return 0; }
	at.Add( (s0, D( s0 )) ); for ( int k = (int)MathF.Floor( s0 / pitch ); k * pitch < s1; k++ ) foreach ( var (f, d) in shape ) { float q = (k + f) * pitch; if ( q > s0 + .002f && q < s1 - .002f ) at.Add( (q, d) ); } at.Add( (s1, D( s1 )) );
	float rep = repeat.GetValueOrDefault( m, 3.2512f );
	// Ribs shadowing themselves shimmer at range, so a flat hidden sheet just behind casts the shadow instead.
	if ( m != FROST ) On( "caster", () => { Vector3 P( float q, float h ) => o + s * q + v * h - n * .04f; var p = new[] { P( s0, lo( s0 ) ), P( s1, lo( s1 ) ), P( s1, hi( s1 ) ), P( s0, hi( s0 ) ) }; var u0 = new Vector2[4]; Face( m, p, u0 ); Face( m, p.Reverse().ToArray(), u0 ); } );
	for ( int i = 0; i + 1 < at.Count; i++ )
	{
		var a = at[i]; var b = at[i + 1]; float la = lo( a.s ), lb = lo( b.s ), ha = hi( a.s ), hb = hi( b.s ); if ( ha - la < .01f && hb - lb < .01f ) continue;
		Vector3 P( (float s, float d) q, float h ) => o + s * q.s + v * h + n * q.d;
		var p = new[] { P( a, la ), P( b, lb ), P( b, hb ), P( a, ha ) }; var uv = new[] { new Vector2( a.s, -la ) / rep, new Vector2( b.s, -lb ) / rep, new Vector2( b.s, -hb ) / rep, new Vector2( a.s, -ha ) / rep };
		Face( m, p, uv ); Face( m, p.Reverse().ToArray(), uv.Reverse().ToArray() );
	}
}
// Sawn timber with the grain along the member.
void Beam( Vector3 a, Vector3 b, float w, float h )
{
	int k0 = faces.Count; Bar( TIMB, a, b, w, h ); float len = (b - a).Length / 3.2512f, per = MathF.Max( 1, (w + h) * 2 / 1.1f ), at = 0; float[] e = { w, h, w, h }; float shift = Hash( (int)(a.x * 13), (int)(a.y * 17 + a.z * 5) );
	for ( int i = 0; i < 4; i++ ) { float v0 = .64f + at / per / 3.2512f, v1 = .64f + (at + e[i]) / per / 3.2512f; at += e[i]; var f = faces[k0 + i]; faces[k0 + i] = (f.m, f.p, new[] { new Vector2( shift, v0 ), new( shift, v1 ), new( shift + len, v1 ), new( shift + len, v0 ) }.Reverse().ToArray()); }
	var d = (b - a).Normal; var r = Vector3.Cross( d, MathF.Abs( d.z ) > .95f ? Vector3.Forward : Vector3.Up ).Normal * w / 2; var u = Vector3.Cross( r, d ).Normal * h / 2; var uv = new Vector2[] { new( 0, .64f ), new( w / 3.25f, .64f ), new( w / 3.25f, .64f + h / 3.25f ), new( 0, .64f + h / 3.25f ) };
	Face( TIMB, new[] { a - r - u, a + r - u, a + r + u, a - r + u }, uv ); Face( TIMB, new[] { b + r - u, b - r - u, b - r + u, b + r + u }, uv );
}
void Cable( Vector3 a, Vector3 b, float sag, float r = .016f, int n = 10 )
{
	Vector3 P( int i ) { float t = i / (float)n; return a + (b - a) * t - Vector3.Up * sag * 4 * t * (1 - t); }
	for ( int i = 0; i < n; i++ ) Tube( PAINTED, P( i ), P( i + 1 ), r, 4, false );
}
void Ladder( Vector3 foot, Vector3 top, Vector3 face, float w = .46f )
{
	var side = Vector3.Cross( face, Vector3.Up ).Normal * w / 2; Bar( PAINTED, foot - side, top - side, .05f, .05f ); Bar( PAINTED, foot + side, top + side, .05f, .05f );
	int n = (int)((top - foot).Length / .3f); for ( int i = 1; i <= n; i++ ) { var p = foot + (top - foot) * (i / (n + .3f)); Tube( PAINTED, p - side, p + side, .016f, 6, false ); }
}
void LadderZone( Vector3 foot, float h, float yaw, GameObject parent )
{
	var go = new GameObject( true, "Ladder" ); go.Parent = parent; go.WorldPosition = W( foot + Vector3.Up * h / 2 ) * U; go.WorldRotation = Rotation.FromYaw( heading + yaw ); go.Tags.Add( "ladder" );
	var c = go.Components.Create<BoxCollider>(); c.IsTrigger = true; c.Scale = new Vector3( .35f, .7f, h ) * U; c.Static = true;
}
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
float Noise( float x, float y ) { int i = (int)MathF.Floor( x ), j = (int)MathF.Floor( y ); float u = x - i, w = y - j; u = u * u * (3 - 2 * u); w = w * w * (3 - 2 * w); return (Hash( i, j ) * (1 - u) + Hash( i + 1, j ) * u) * (1 - w) + (Hash( i, j + 1 ) * (1 - u) + Hash( i + 1, j + 1 ) * u) * w; }
float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }

// ---- More shapes
void Out( string m, Vector3 c, params Vector3[] p ) { var mid = p.Aggregate( Vector3.Zero, ( a, q ) => a + q ) / p.Length; Face( m, Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), mid - c ) < 0 ? p.Reverse().ToArray() : p ); }
// Convex section in (y,z), extruded along x, with ends.
void Prism( string m, float x0, float x1, params (float y, float z)[] s )
{
	var c = V( (x0 + x1) / 2, s.Average( q => q.y ), s.Average( q => q.z ) ); for ( int i = 0; i < s.Length; i++ ) { var a = s[i]; var b = s[(i + 1) % s.Length]; Out( m, c, V( x0, a.y, a.z ), V( x1, a.y, a.z ), V( x1, b.y, b.z ), V( x0, b.y, b.z ) ); }
	Out( m, c, s.Select( q => V( x0, q.y, q.z ) ).ToArray() ); Out( m, c, s.Select( q => V( x1, q.y, q.z ) ).ToArray() );
}
// Weathered sawn timber, grain along the member, kept inside the clean band of the trim sheet.
int plankSeed = 0;
void Plank( Vector3 a, Vector3 b, float w, float h, Vector3? up = null, bool caps = true, string m = WD )
{
	plankSeed++; var f = (b - a).Normal; var u0 = up ?? (MathF.Abs( f.z ) > .95f ? Vector3.Forward : Vector3.Up); var r = Vector3.Cross( f, u0 ).Normal * w / 2; var t = Vector3.Cross( Vector3.Cross( f, u0 ).Normal, f ).Normal * h / 2; float len = (b - a).Length / 3.2512f, u = Hash( plankSeed, 3 );
	void G( Vector3 a0, Vector3 b0, Vector3 b1, Vector3 a1, Vector3 n, int k )
	{
		float vw = MathF.Min( (a1 - a0).Length / 3.2512f, .4f ), v = .118f + Hash( plankSeed, k ) * (.4f - vw), l = (b0 - a0).Length / 3.2512f; var p = new[] { a0, b0, b1, a1 }; var uv = new Vector2[] { new( u, v ), new( u + l, v ), new( u + l, v + vw ), new( u, v + vw ) };
		if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), n ) < 0 ) { p = p.Reverse().ToArray(); uv = uv.Reverse().ToArray(); } Face( m, p, uv );
	}
	G( a - r + t, b - r + t, b + r + t, a + r + t, t, 5 ); G( a - r - t, b - r - t, b + r - t, a + r - t, -t, 6 ); G( a + r - t, b + r - t, b + r + t, a + r + t, r, 7 ); G( a - r - t, b - r - t, b - r + t, a - r + t, -r, 8 );
	if ( caps ) { G( a - r - t, a + r - t, a + r + t, a - r + t, -f, 9 ); G( b - r - t, b + r - t, b + r + t, b - r + t, f, 10 ); }
}
void Pole( Vector3 a, Vector3 b, float r, float r2 = -1, int n = 8 ) => Lathe( TIMB, a, b - a, new[] { (0f, 0f), (r, 0f), (r2 < 0 ? r : r2, (b - a).Length), (0f, (b - a).Length) }, n );
void Disc( string m, Vector3 c, Vector3 facing, float r, int n = 16 ) => Lathe( m, c, facing * -1, new[] { (0f, 0f), (r, 0f) }, n );
void Ring( string m, Vector3 c, Vector3 facing, float r0, float r1, int n = 24 ) => Lathe( m, c, facing * -1, new[] { (r0, 0f), (r1, 0f) }, n );
// Four walls, outside faces on the given rectangle. Openings are (from, to, bottom, top) in plan coordinates.
void Shell( float x0, float y0, float x1, float y1, float h, float t, string mo, string mi, string fo, string fi, (float, float, float, float)[] s = null, (float, float, float, float)[] e = null, (float, float, float, float)[] n = null, (float, float, float, float)[] w = null, float z = 0 )
{
	(float, float, float, float)[] Fwd( (float a, float b, float c, float d)[] g, float o ) => (g ?? new (float, float, float, float)[0]).Select( q => (q.a - o, q.b - o, q.c, q.d) ).ToArray(); (float, float, float, float)[] Rev( (float a, float b, float c, float d)[] g, float o ) => (g ?? new (float, float, float, float)[0]).Select( q => (o - q.b, o - q.a, q.c, q.d) ).ToArray();
	Wall( V( x0, y0, z ), V( x1, y0, z ), h, t, mo, mi, fo, fi, Fwd( s, x0 ) ); Wall( V( x1, y0, z ), V( x1, y1, z ), h, t, mo, mi, fo, fi, Fwd( e, y0 ) ); Wall( V( x1, y1, z ), V( x0, y1, z ), h, t, mo, mi, fo, fi, Rev( n, x1 ) ); Wall( V( x0, y1, z ), V( x0, y0, z ), h, t, mo, mi, fo, fi, Rev( w, y1 ) );
}
void PartX( float y, float x0, float x1, float h, float t, string m, string f, params (float a, float b, float, float)[] g ) => Wall( V( x0, y - t / 2, 0 ), V( x1, y - t / 2, 0 ), h, t, m, m, f, f, g.Select( q => (q.a - x0, q.b - x0, q.Item3, q.Item4) ).ToArray() );
void PartY( float x, float y0, float y1, float h, float t, string m, string f, params (float a, float b, float, float)[] g ) => Wall( V( x + t / 2, y0, 0 ), V( x + t / 2, y1, 0 ), h, t, m, m, f, f, g.Select( q => (q.a - y0, q.b - y0, q.Item3, q.Item4) ).ToArray() );
// Doors swing (same method as downtown.cs): placed open, they close by "open" degrees. open 0 = locked shut.
void Leaf( string id, Vector3 hinge, float closedYaw, float open, float k, Color? tint, GameObject g )
{
	var go = Item( id, hinge, closedYaw + open, g, k, tint ); if ( open == 0 ) return; foreach ( var c in go.Components.GetAll<ModelCollider>() ) c.Static = false;
	var d = go.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = -open; d.OpenAwayFromPlayer = false; d.AutoClose = false; doorCount++;
}
void DoorX( string id, float a, float b, float y, float z, float open, Color? tint, GameObject g, string frame = "steel", float depth = .2f )
{
	float h = 2.42f; On( frame, () => { foreach ( float x in new[] { a + .02f, b - .02f } ) Bar( PAINTED, V( x, y, z ), V( x, y, z + h ), depth, .05f ); Bar( PAINTED, V( a, y, z + h - .02f ), V( b, y, z + h - .02f ), depth, .05f ); } ); Leaf( id, V( a + .05f, y, z + .01f ), 90, open, (b - a - .1f) / 1.2192f, tint, g );
}
void DoorY( string id, float x, float a, float b, float z, float open, Color? tint, GameObject g, string frame = "steel", float depth = .2f )
{
	float h = 2.42f; On( frame, () => { foreach ( float y in new[] { a + .02f, b - .02f } ) Bar( PAINTED, V( x, y, z ), V( x, y, z + h ), .05f, depth ); Bar( PAINTED, V( x, a, z + h - .02f ), V( x, b, z + h - .02f ), depth, .05f ); } ); Leaf( id, V( x, b - .05f, z + .01f ), 0, open, (b - a - .1f) / 1.2192f, tint, g );
}
// Glazed or shuttered window; travel a to b with the outside on the right.
void Window( Vector3 a, Vector3 b, float z0, float z1, int cells, string fin = "steel", bool boarded = false, bool glazed = true, float set = .1f )
{
	var d = (b - a).Normal; var n = V( d.y, -d.x, 0 ); a -= n * set; b -= n * set; var up = Vector3.Up;
	On( fin, () => { Bar( PAINTED, a + up * (z0 + .03f), b + up * (z0 + .03f), .1f, .06f ); Bar( PAINTED, a + up * (z1 - .03f), b + up * (z1 - .03f), .1f, .06f ); for ( int i = 0; i <= cells; i++ ) { var p = a + d * .03f + (b - a - d * .06f) * (i / (float)cells); Bar( PAINTED, p + up * z0, p + up * z1, i == 0 || i == cells ? .06f : .04f, .08f ); } } );
	if ( boarded ) On( "old", () => { for ( float z = z0 + .1f; z < z1 - .05f; z += .235f ) { int k = (int)(z * 31); float t = (Hash( k, 4 ) - .5f) * .05f; Plank( a + n * (set + .03f) - d * .09f + up * (z + t), b + n * (set + .03f) + d * .11f + up * (z - t), .19f, .025f, n ); } } );
	if ( glazed ) On( "glass", () => { for ( int i = 0; i < cells; i++ ) { if ( boarded && i % 2 == 0 ) continue; var p = a + (b - a) * (i / (float)cells); var q = a + (b - a) * ((i + 1) / (float)cells); Quad( GLASS, p + up * z0, q + up * z0, q + up * z1, p + up * z1 ); Quad( GLASS, q + up * z0, p + up * z0, p + up * z1, q + up * z1 ); } } );
}
// Vertical boards on a stud frame; travel a to b with the outside on the right. gone = share of boards lost to age.
void Boarding( string fin, Vector3 a, Vector3 b, float z0, Func<float, float> top, float gone, (float s0, float s1, float z0, float z1)[] gaps, float bw = .19f )
{
	var d = (b - a).WithZ( 0 ); float len = d.Length; d = d.Normal; var n = V( d.y, -d.x, 0 ); var cuts = new SortedSet<float>( Enumerable.Range( 0, (int)MathF.Round( len / bw ) + 1 ).Select( i => i * len / MathF.Round( len / bw ) ) ); foreach ( var g in gaps ) { cuts.RemoveWhere( c => MathF.Abs( c - g.s0 ) < .05f || MathF.Abs( c - g.s1 ) < .05f ); cuts.Add( g.s0 ); cuts.Add( g.s1 ); } var at = cuts.ToArray();
	Vector3 P( float s, float z, float back ) => a + d * s - n * back + Vector3.Up * z; int seed = (int)(a.x * 7 + a.y * 13 + len * 3);
	On( fin, () =>
	{
		for ( int i = 0; i + 1 < at.Length; i++ )
		{
			float s0 = at[i], s1 = at[i + 1], mid = (s0 + s1) / 2, z = z0, t1 = MathF.Max( z0 + .1f, MathF.Min( top( s0 ), top( s1 ) ) ), r = Hash( i, seed ); bool lost = i > 1 && i < at.Length - 3 && r < gone;
			foreach ( var g in gaps.Where( g => mid > g.s0 && mid < g.s1 ).OrderBy( g => g.z0 ).Append( (0f, 0f, t1, t1) ) ) { float e = MathF.Min( g.Item3, t1 ); if ( e - z > .05f && !(lost && r < gone * .6f) ) { float cut = lost ? (e - z) * .5f : 0, j = Hash( i, seed + 4 ) * .008f; Plank( P( mid, z + cut, .012f - j ), P( mid, e, .012f - j ), s1 - s0 - .006f, .024f, n, lost ); } z = MathF.Max( z, g.Item4 ); }
		}
		foreach ( var g in gaps ) { foreach ( float s in new[] { g.s0 - .05f, g.s1 + .05f } ) Plank( P( s, g.z0 - .02f, -.012f ), P( s, g.z1 + .1f, -.012f ), .1f, .024f, n ); Plank( P( g.s0 - .1f, g.z1 + .05f, -.018f ), P( g.s1 + .1f, g.z1 + .05f, -.018f ), .1f, .03f, n ); if ( g.z0 > z0 + .2f ) Plank( P( g.s0 - .1f, g.z0 - .02f, -.03f ), P( g.s1 + .1f, g.z0 - .02f, -.03f ), .1f, .04f ); }
	} );
	On( "timber", () =>
	{
		int k = (int)MathF.Round( len / .95f ); for ( int i = 0; i <= k; i++ ) { float s = Math.Clamp( i * len / k, .06f, len - .06f ); if ( gaps.Any( g => s > g.s0 - .05f && s < g.s1 + .05f ) ) continue; Plank( P( s, z0, .075f ), P( s, top( s ) - .02f, .075f ), .1f, .1f, n, false ); }
		foreach ( var g in gaps ) { foreach ( float s in new[] { g.s0 - .05f, g.s1 + .05f } ) Plank( P( s, z0, .075f ), P( s, MathF.Min( top( s ), g.z1 + .1f ), .075f ), .1f, .1f, n, false ); Plank( P( g.s0 - .1f, g.z1 + .05f, .075f ), P( g.s1 + .1f, g.z1 + .05f, .075f ), .1f, .1f, null, false ); }
	} );
}
// Pitched roof with the ridge along x. kind: "tin" (ribbed sheet, some sheets may be lost) or "slate".
void Pitched( float L, float D, float eave, float pitch, float over, string kind, string fin, Func<int, int, bool> lost = null, float step = 1f )
{
	float hx = L / 2 + over, hy = D / 2 + over, cs = 1 / MathF.Sqrt( 1 + pitch * pitch ), run = hy / cs, zr = eave + D / 2 * pitch;
	foreach ( int side in new[] { -1, 1 } )
	{
		var o = V( 0, side * hy, eave - over * pitch ); var up = V( 0, -side, pitch ).Normal; var s = V( -side, 0, 0 ); var nn = Vector3.Cross( s, up ); int sheets = (int)MathF.Round( hx * 2 / .84f ); float sw = hx * 2 / sheets;
		On( "timber", () =>
		{
			int k = (int)MathF.Round( L / step ); for ( int i = 0; i <= k; i++ ) { float x = -L / 2 + .06f + i * (L - .12f) / k; Plank( V( x, side * (D / 2 + over * .8f), eave - over * .8f * pitch ) + nn * .0f, V( x, side * .02f, zr - .02f * pitch ), .07f, .13f, nn ); }
			for ( float q = .15f; q < run; q += 1.1f ) Plank( o + up * q + nn * .1f - s * (hx - .05f), o + up * q + nn * .1f + s * (hx - .05f), .1f, .05f, nn );
			foreach ( int e in new[] { -1, 1 } ) Plank( o + s * e * (hx - .02f) + nn * .02f, o + s * e * (hx - .02f) + up * run + nn * .02f, .03f, .24f, nn );
		} );
		if ( kind == "tin" ) On( fin, () => { for ( int i = 0; i < sheets; i++ ) { if ( lost?.Invoke( side, i ) == true ) continue; float slip = lost != null && Hash( i, side + 7 ) < .12f ? -.12f : 0; Ribbed( FLAKED, o + nn * .13f, s, up, -hx + i * sw, -hx + (i + 1) * sw + .02f, _ => slip, _ => run + slip + .03f, .42f, .03f ); } } );
		else On( fin, () =>
		{
			const float C = .4064f; for ( int i = 0; i * C < run; i++ )
			{
				float d0 = i * C, d1 = MathF.Min( run, d0 + C ), v0 = .117f + .125f * (8 - i % 8), v1 = v0 - .125f * (d1 - d0) / C, l0 = .165f, l1 = .165f - .03f * (d1 - d0) / C, ul = hx * 2 / 3.25f; Vector3 P( float d, float x, float l ) => o + up * d + s * x + nn * l;
				Face( SLATE, new[] { P( d0, -hx, l0 ), P( d0, hx, l0 ), P( d1, hx, l1 ), P( d1, -hx, l1 ) }, new Vector2[] { new( 0, v0 ), new( ul, v0 ), new( ul, v1 ), new( 0, v1 ) } ); Face( SLATE, new[] { P( d0, -hx, l0 - .035f ), P( d0, hx, l0 - .035f ), P( d0, hx, l0 ), P( d0, -hx, l0 ) }, new Vector2[] { new( 0, .05f ), new( ul, .05f ), new( ul, .06f ), new( 0, .06f ) } );
			}
			Quad( WOOD, o - s * hx + nn * .12f, o - s * hx + up * run + nn * .12f, o + s * hx + up * run + nn * .12f, o + s * hx + nn * .12f );
		} );
	}
	On( kind == "tin" ? fin : "dark", () => { foreach ( int e in new[] { -1, 1 } ) Plank( V( -hx, e * .13f, zr + .16f - .06f * pitch ), V( hx, e * .13f, zr + .16f - .06f * pitch ), .3f, .02f, V( 0, e * pitch, 1 ).Normal, true, kind == "tin" ? FLAKED : PAINTED ); } );
	On( "timber", () => { Plank( V( -hx + .05f, 0, zr - .03f ), V( hx - .05f, 0, zr - .03f ), .05f, .2f ); int k = Math.Max( 2, (int)MathF.Round( L / (step * 2) ) ); for ( int i = 1; i < k; i++ ) Plank( V( -L / 2 + i * L / k, -D / 2, eave - .02f ), V( -L / 2 + i * L / k, D / 2, eave - .02f ), .09f, .15f ); foreach ( int e in new[] { -1, 1 } ) Plank( V( -L / 2, e * (D / 2 - .075f), eave - .06f ), V( L / 2, e * (D / 2 - .075f), eave - .06f ), .11f, .1f ); } );
}
// Whole board building centred on the current frame, floor at z = f, ridge along x.
void Timber( float L, float D, float f, float eave, float pitch, string fin, float gone, string kind, string roofFin, Func<int, int, bool> lost, (float, float, float, float)[] s, (float, float, float, float)[] e, (float, float, float, float)[] n, (float, float, float, float)[] w, float over = .35f )
{
	float x = L / 2, y = D / 2; (float, float, float, float)[] Z = new (float, float, float, float)[0]; (float, float, float, float)[] Fwd( (float a, float b, float c, float d)[] g, float o ) => (g ?? Z).Select( q => (q.a + o, q.b + o, q.c, q.d) ).ToArray(); (float, float, float, float)[] Rev( (float a, float b, float c, float d)[] g, float o ) => (g ?? Z).Select( q => (o - q.b, o - q.a, q.c, q.d) ).ToArray(); float G( float q ) => eave + (y - MathF.Abs( q - y )) * pitch;
	On( "mortar", () => Box( ROCK2, V( -x - .06f, -y - .06f, -.6f ), V( x + .06f, y + .06f, f - .06f ) ) ); On( "floor", () => { int k = (int)MathF.Round( D / .2f ); for ( int i = 0; i < k; i++ ) Plank( V( -x, -y + (i + .5f) * D / k, f - .03f ), V( x, -y + (i + .5f) * D / k, f - .03f ), D / k - .006f, .06f ); } );
	Boarding( fin, V( -x, -y, 0 ), V( x, -y, 0 ), f - .12f, _ => eave, gone, Fwd( s, x ) ); Boarding( fin, V( x, -y, 0 ), V( x, y, 0 ), f - .12f, G, gone, Fwd( e, y ) ); Boarding( fin, V( x, y, 0 ), V( -x, y, 0 ), f - .12f, _ => eave, gone, Rev( n, x ) ); Boarding( fin, V( -x, y, 0 ), V( -x, -y, 0 ), f - .12f, G, gone, Rev( w, y ) );
	On( fin, () => { foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { Plank( V( a * (x + .015f), b * (y - .05f), f - .14f ), V( a * (x + .015f), b * (y - .05f), eave + .05f ), .13f, .03f, V( a, 0, 0 ) ); Plank( V( a * (x - .05f), b * (y + .015f), f - .14f ), V( a * (x - .05f), b * (y + .015f), eave + .0f ), .13f, .03f, V( 0, b, 0 ) ); } } );
	Pitched( L, D, eave, pitch, over, kind, roofFin, lost );
}
// Coursed rubble: individual bevelled stones. o = lower left seen from outside.
int stoneSeed = 0; float Rs( float a, float b ) => a + (b - a) * Hash( ++stoneSeed, 77 );
void Rubble( Vector3 o, Vector3 u, Vector3 n, float w, float h, float scale = 1 )
{
	var up = Vector3.Up; for ( float z = 0; z < h - .02f; )
	{
		float rh = MathF.Min( Rs( .2f, .38f ) * scale, h - z ); if ( h - z - rh < .12f ) rh = h - z;
		for ( float x = 0; x < w - .02f; )
		{
			float rw = MathF.Min( rh * Rs( 1.1f, 2.4f ), w - x ); if ( w - x - rw < .15f ) rw = w - x; float g = .012f, d = Rs( .03f, .08f ), c = d * .7f; Vector3 P( float a, float b, float t ) => o + u * a + up * b + n * t; float J() => Rs( -.012f, .012f ); string m = Rs( 0, 1 ) < .35f ? ROCK2 : ROCK;
			var A = new[] { P( x + g, z + g, -.01f ), P( x + rw - g, z + g, -.01f ), P( x + rw - g, z + rh - g, -.01f ), P( x + g, z + rh - g, -.01f ) }; var B = new[] { P( x + g + c + J(), z + g + c + J(), d ), P( x + rw - g - c + J(), z + g + c + J(), d ), P( x + rw - g - c + J(), z + rh - g - c + J(), d ), P( x + g + c + J(), z + rh - g - c + J(), d ) }; var ou = new Vector2( Rs( 0, 1 ), Rs( 0, 1 ) );
			void F( params Vector3[] p ) => Face( m, p, p.Select( v => ou + new Vector2( Vector3.Dot( v - o, u ), -(v - o).z + Vector3.Dot( v - o, n ) ) / 1.8f ).ToArray() ); F( B ); for ( int i = 0; i < 4; i++ ) F( A[i], A[(i + 1) % 4], B[(i + 1) % 4], B[i] ); x += rw;
		}
		z += rh;
	}
}
// Masonry wall faced with rubble, plastered inside; same travel rule as Wall.
void StoneWall( Vector3 a, Vector3 b, float h, float t, string mi, string fi, params (float s0, float s1, float z0, float z1)[] gaps )
{
	Wall( a, b, h, t, ROUGH, mi, "mortar", fi, gaps ); var d = (b - a).WithZ( 0 ); float len = d.Length; d = d.Normal; var n = V( d.y, -d.x, 0 ); var cuts = gaps.SelectMany( g => new[] { g.s0, g.s1 } ).Append( 0 ).Append( len ).Distinct().OrderBy( q => q ).ToArray();
	On( "stone", () => { for ( int k = 0; k + 1 < cuts.Length; k++ ) { float s0 = cuts[k], s1 = cuts[k + 1], z = 0; void R( float z0, float z1 ) { if ( z1 - z0 > .05f && s1 - s0 > .05f ) Rubble( a + d * s0 + Vector3.Up * z0, d, n, s1 - s0, z1 - z0 ); } foreach ( var g in gaps.Where( g => g.s0 <= s0 + .001f && g.s1 >= s1 - .001f ).OrderBy( g => g.z0 ) ) { R( z, g.z0 ); z = g.z1; } R( z, h ); } } );
	On( "stone", () => { foreach ( var g in gaps ) { Vector3 P( float s, float z, float q ) => a + d * s + n * q + Vector3.Up * z; Bar( ROCK2, P( g.s0 - .22f, g.z1 + .13f, -.02f ), P( g.s1 + .22f, g.z1 + .13f, -.02f ), .26f, .26f ); if ( g.z0 > .5f ) Bar( ROCK2, P( g.s0 - .12f, g.z0 - .05f, .02f ), P( g.s1 + .12f, g.z0 - .05f, .02f ), .26f, .1f ); } } );
}
void StoneShell( float x0, float y0, float x1, float y1, float h, float t, string mi, string fi, (float, float, float, float)[] s = null, (float, float, float, float)[] e = null, (float, float, float, float)[] n = null, (float, float, float, float)[] w = null )
{
	(float, float, float, float)[] Fwd( (float a, float b, float c, float d)[] g, float o ) => (g ?? new (float, float, float, float)[0]).Select( q => (q.a - o, q.b - o, q.c, q.d) ).ToArray(); (float, float, float, float)[] Rev( (float a, float b, float c, float d)[] g, float o ) => (g ?? new (float, float, float, float)[0]).Select( q => (o - q.b, o - q.a, q.c, q.d) ).ToArray();
	StoneWall( V( x0, y0, 0 ), V( x1, y0, 0 ), h, t, mi, fi, Fwd( s, x0 ) ); StoneWall( V( x1, y0, 0 ), V( x1, y1, 0 ), h, t, mi, fi, Fwd( e, y0 ) ); StoneWall( V( x1, y1, 0 ), V( x0, y1, 0 ), h, t, mi, fi, Rev( n, x1 ) ); StoneWall( V( x0, y1, 0 ), V( x0, y0, 0 ), h, t, mi, fi, Rev( w, y1 ) );
}
// Surface patch draped on the terrain; edge(x, y) is the distance inside the patch in local metres.
void Patch( string fin, string m, float x0, float x1, float y0, float y1, Func<float, float, float> edge, float lift = .05f, float c = 2f )
{
	float E( float x, float y ) => edge( x, y ) + (Noise( x / 5 + 31, y / 5 + 17 ) - .5f) * 2.4f + (Noise( x / 1.9f, y / 1.9f ) - .5f) * .8f; float Z( float x, float y ) { var w = W( V( x, y, 0 ) ); return Ground( w.x, w.y ) - origin.z - .14f + (.14f + lift) * Smooth( -1.2f, 1.2f, E( x, y ) ); }
	On( fin, () => { for ( float x = x0; x < x1; x += c ) for ( float y = y0; y < y1; y += c ) { if ( E( x, y ) < -2 && E( x + c, y ) < -2 && E( x, y + c ) < -2 && E( x + c, y + c ) < -2 ) continue; Quad( m, V( x, y, Z( x, y ) ), V( x + c, y, Z( x + c, y ) ), V( x + c, y + c, Z( x + c, y + c ) ), V( x, y + c, Z( x, y + c ) ) ); } } );
}
float GL( float x, float y ) { var w = W( V( x, y, 0 ) ); return Ground( w.x, w.y ) - origin.z; }
// Open-riser steel or timber flight; a = foot (floor level), dir = plan direction.
void Flight( string fin, bool steel, Vector3 a, Vector3 dir, int risers, float rise, float going, float width )
{
	var s = V( -dir.y, dir.x, 0 ); On( fin, () =>
	{
		for ( int i = 1; i < risers; i++ ) { var c = a + dir * ((i - .5f) * going) + Vector3.Up * (rise * i - .025f); if ( steel ) Bar( FLAKED, c - s * width / 2, c + s * width / 2, going + .02f, .05f ); else Plank( c - s * width / 2, c + s * width / 2, going + .03f, .05f ); }
		foreach ( int q in new[] { -1, 1 } ) { var p = a + s * q * (width / 2 + .03f); var e = p + dir * ((risers - 1) * going) + Vector3.Up * (rise * (risers - 1)); if ( steel ) Bar( FLAKED, p, e, .05f, .22f ); else Plank( p, e, .05f, .26f ); }
	} );
}
void Rail( string fin, bool steel, Vector3 a, Vector3 b, float h = 1.05f, float every = 1.6f )
{
	int n = Math.Max( 1, (int)MathF.Round( (b - a).Length / every ) ); var up = Vector3.Up; On( fin, () => { for ( int i = 0; i <= n; i++ ) { var p = a + (b - a) * (i / (float)n); if ( steel ) Tube( FLAKED, p, p + up * h, .022f, 6, false ); else Plank( p - up * .05f, p + up * h, .09f, .09f ); } foreach ( float z in new[] { h, h * .52f } ) if ( steel ) Tube( FLAKED, a + up * z, b + up * z, .022f, 6 ); else Plank( a + up * z, b + up * z, .05f, .1f ); } );
}
void Lantern( Vector3 at, GameObject g, float r = 6, float power = 1.1f ) { Item( "lantern", at, 25, g, 1, null, false ); Light( at + Vector3.Up * .45f, r, new Color( 1f, .70f, .40f ) * power, g ); }
void Hang( Vector3 ceiling, float drop, float r, Color c, GameObject g ) { On( "dark", () => Tube( PAINTED, ceiling, ceiling - Vector3.Up * drop, .008f, 4, false ) ); Item( "pendant_light", ceiling - Vector3.Up * drop, 0, g, 1.1f, null, false ); Light( ceiling - Vector3.Up * (drop + .4f), r, c, g ); }
void Wreck( string id, Vector3 at, float yaw, Color c, GameObject g, Rotation? tilt = null ) { Item( id, at, yaw, g, 1, c, true, Rotation.FromYaw( yaw ) * (tilt ?? Rotation.Identity) ); var b = modelCache[id].Bounds; At( at, yaw, () => Blocker( b.Mins / U * .94f, (b.Maxs / U * .94f).WithZ( b.Maxs.z / U * (id == "vista_car" ? .75f : .85f) ), g ) ); }
void Weeds( GameObject g, params (float x, float y)[] at ) { int i = 0; foreach ( var (x, y) in at ) Item( (i++ % 3) switch { 0 => "tallgrass_a", 1 => "tallgrass_b", _ => "budleja" }, V( x, y, GL( x, y ) ), Hash( i, 9 ) * 360, g, .7f + Hash( i, 2 ) * .4f, null, false ); }
void Drums( string fin, params (float x, float y, float z)[] at ) => On( fin, () => { foreach ( var (x, y, z) in at ) Drum( V( x, y, z ), Vector3.Up ); } );
var warm = new Color( 1f, .80f, .56f ); var cold = new Color( .84f, .94f, 1f );

// Chain-link fence along a line; skip(i) leaves a panel out. Panels are 6.6 m or shorter.
void ChainFence( Vector3 a, Vector3 b, GameObject g, Func<int, bool> skip = null )
{
	var d = (b - a).WithZ( 0 ); int n = Math.Max( 1, (int)MathF.Round( d.Length / 6.55f ) ); float step = d.Length / n, yaw = Yw( d.x, d.y ) - 90; d = d.Normal;
	for ( int i = 0; i < n; i++ ) { if ( skip?.Invoke( i ) == true ) continue; var p = a + d * (i + .5f) * step; float z = MathF.Min( GL( p.x - d.x * step * .45f, p.y - d.y * step * .45f ), GL( p.x + d.x * step * .45f, p.y + d.y * step * .45f ) ); var go = Item( "chain_link_fence_panel_03", V( p.x, p.y, z - .04f ), yaw, g ); go.WorldScale = new Vector3( 1, step / 6.596f, 1 ); }
}
void Console( float x, float y, float yaw, bool alive, GameObject g ) => At( V( x, y, .2f ), yaw, () =>
{
	On( "olive", () => { Prism( PAINTED, -.78f, .78f, (-.18f, 0), (.45f, 0), (.45f, .66f), (-.18f, .66f) ); Prism( PAINTED, -.8f, .8f, (-.46f, .68f), (.45f, .66f), (.45f, .80f), (-.14f, .82f), (-.46f, .76f) ); Prism( PAINTED, -.78f, .78f, (-.14f, .81f), (.45f, .8f), (.45f, 1.36f), (.14f, 1.36f) ); } );
	var nn = V( 0, -.889f, .458f ); Vector3 P( float px, float t ) => V( px, -.14f + .28f * t, .81f + .55f * t ) + nn * .004f;
	On( "dark", () => { Ring( PAINTED, P( -.3f, .52f ) + nn * .012f, nn, .17f, .215f ); for ( int i = 0; i < 9; i++ ) Tube( PAINTED, P( .08f + i % 3 * .1f, .25f + i / 3 * .22f ), P( .08f + i % 3 * .1f, .25f + i / 3 * .22f ) + nn * .03f, .018f, 7 ); for ( int i = 0; i < 12; i++ ) Box( PAINTED, V( -.66f + i * .075f, -.4f, .768f ), V( -.61f + i * .075f, -.34f, .80f ) ); } );
	On( alive ? "scope" : "dark", () => Disc( alive ? LIGHT : PAINTED, P( -.3f, .52f ) + nn * .008f, nn, .17f, 24 ) );
	On( "pale", () => { foreach ( float t in new[] { .3f, .72f } ) Ring( PAINTED, P( .55f, t ) + nn * .006f, nn, 0.001f, .07f, 14 ); } ); On( "red", () => { foreach ( float t in new[] { .3f, .72f } ) Bar( PAINTED, P( .55f, t ) + nn * .01f, P( .59f, t + .07f ) + nn * .01f, .006f, .006f ); } );
} );
void Rack( float x, float y, float yaw, bool alive ) => At( V( x, y, .2f ), yaw, () =>
{
	On( "grey", () => { Box( PAINTED, V( -.3f, -.28f, 0 ), V( .3f, .3f, 1.95f ) ); for ( int i = 0; i < 5; i++ ) Box( PAINTED, V( -.27f, -.31f, .12f + i * .36f ), V( .27f, -.28f, .45f + i * .36f ) ); } );
	On( "dark", () => { for ( int i = 0; i < 5; i++ ) { float z = .28f + i * .36f; Ring( PAINTED, V( -.15f, -.314f, z ), V( 0, -1, 0 ), .001f, .065f, 12 ); for ( int k = 0; k < 4; k++ ) Tube( PAINTED, V( -.02f + k * .07f, -.31f, z - .05f ), V( -.02f + k * .07f, -.335f, z - .05f ), .016f, 6 ); Box( PAINTED, V( -.03f, -.318f, z + .03f ), V( .22f, -.31f, z + .08f ) ); } } );
	if ( alive ) On( "scope", () => { for ( int k = 0; k < 3; k++ ) Disc( LIGHT, V( 0 + k * .07f, -.32f, 1.41f ), V( 0, -1, 0 ), .012f, 6 ); } );
} );

// ======================================================================= 1. North Pass radar station (795,1008), level 75.2
if ( Do( "radar" ) )
{
	var g = Area( "North Pass radar station" ); Frame( V( 795, 1008, 75.2f ) ); const float F = .2f, X0 = -6, X1 = 12, X2 = 26.5f, Y0 = 8, Y1 = 24, H = 3.9f, HH = 6.4f;
	// Yard: gravel from the gate round to the hall doors
	Patch( "ground", GRAVEL, -34, 38, -22, 32, ( x, y ) => MathF.Max( MathF.Max( MathF.Min( MathF.Min( x + 29, 32 - x ), MathF.Min( y + 6, 7.8f - y ) ), MathF.Min( MathF.Min( x - 25, 34 - x ), MathF.Min( y + 4, 23 - y ) ) ), 5.5f - MathF.Sqrt( (x - 4) * (x - 4) + (y + 12) * (y + 12) ) ), .05f );
	On( "concrete", () =>
	{
		Box( SLAB, V( X0 - .5f, Y0 - .5f, -.6f ), V( X2 + .3f, Y1 + .5f, F ) ); Prism( SLAB, X0 + 1.4f, X0 + 4.4f, (Y0 - .5f, F), (Y0 - .5f, -.4f), (Y0 - 2.2f, -.4f), (Y0 - 2.2f, .06f) );
		Quad( SLAB, V( X2 + .3f, 12.8f, F ), V( X2 + 3.6f, 12.8f, .06f ), V( X2 + 3.6f, 19.2f, .06f ), V( X2 + .3f, 19.2f, F ) ); Quad( SLAB, V( X2 + .3f, 12.8f, -.4f ), V( X2 + 3.6f, 12.8f, -.4f ), V( X2 + 3.6f, 12.8f, .06f ), V( X2 + .3f, 12.8f, F ) ); Quad( SLAB, V( X2 + 3.6f, 19.2f, -.4f ), V( X2 + .3f, 19.2f, -.4f ), V( X2 + .3f, 19.2f, F ), V( X2 + 3.6f, 19.2f, .06f ) );
	} );
	// Shells
	var none = new (float, float, float, float)[0];
	Wall( V( X0, Y0, 0 ), V( X1, Y0, 0 ), H, .35f, ROUGH, GLOSS, "concrete", "mint", (2.1f, 3.2f, F, F + 2.42f), (7.2f, 9.6f, 1.75f, 2.45f), (10.7f, 13.1f, 1.75f, 2.45f), (14.2f, 16.6f, 1.75f, 2.45f) );
	Wall( V( X1, Y1, 0 ), V( X0, Y1, 0 ), H, .35f, ROUGH, GLOSS, "concrete", "mint", (8f, 9.6f, 2.2f, 2.9f), (13.6f, 16.4f, 2.5f, 3.2f) );
	Wall( V( X0, Y1, 0 ), V( X0, Y0, 0 ), H, .35f, ROUGH, GLOSS, "concrete", "mint", (2.4f, 5f, F, 3f) );
	Shell( X1, Y0, X2, Y1, HH, .35f, ROUGH, GLOSS, "concrete", "pale", new[] { (14f, 18f, 4.4f, 5.4f), (20f, 24f, 4.4f, 5.4f) }, new[] { (13.4f, 18.6f, F, 4.6f) }, new[] { (14f, 18f, 4.4f, 5.4f), (20f, 24f, 4.4f, 5.4f) }, new[] { (15.05f, 16.15f, F, F + 2.42f) } );
	On( "concrete", () =>
	{   // roof slabs, copings, buttresses, blast porch
		Box( ROUGH, V( X0 - .3f, Y0 - .3f, H ), V( X1, Y1 + .3f, H + .35f ) ); foreach ( float y in new[] { Y0 - .3f, Y1 + .05f } ) Box( ROUGH, V( X0 - .3f, y, H + .35f ), V( X1, y + .25f, H + .6f ) ); Box( ROUGH, V( X0 - .3f, Y0 - .05f, H + .35f ), V( X0 - .05f, Y1 + .05f, H + .6f ) );
		Box( ROUGH, V( X1 - .3f, Y0 - .3f, HH ), V( X2 + .3f, Y1 + .3f, HH + .35f ) ); for ( int i = 0; i < 6; i++ ) { float x = X1 + .2f + i * 2.8f; foreach ( int s in new[] { -1, 1 } ) { float y = s < 0 ? Y0 - .28f : Y1; if ( i > 0 || s > 0 ) Box( ROUGH, V( x - .2f, y, -.3f ), V( x + .2f, y + .28f, HH - .5f ) ); } Box( ROUGH, V( x - .14f, Y0 + .35f, HH - .5f ), V( x + .14f, Y1 - .35f, HH ) ); }
		Box( ROUGH, V( X0 + 1.2f, Y0 - 2.3f, 2.85f ), V( X0 + 4.6f, Y0, 3.1f ) ); Box( ROUGH, V( X0 + 1.2f, Y0 - 2.3f, -.3f ), V( X0 + 1.5f, Y0, 2.85f ) ); Box( ROUGH, V( X0 + 6.8f, Y0 - .5f, 2.55f ), V( X1 - .9f, Y0, 2.72f ) );
		Box( ROUGH, V( X2 - .02f, 12.9f, 4.85f ), V( X2 + 1.3f, 19.1f, 5.05f ) ); Box( ROUGH, V( 2, 12, H + .35f ), V( 5, 15, H + 1.5f ) );
	} );
	On( "steel", () => { foreach ( float z in new[] { .65f, .95f, 1.25f } ) Bar( PAINTED, V( 2, 11.96f, H + z ), V( 5, 11.96f, H + z ), .05f, .2f ); foreach ( var (x, y, h) in new[] { (-4.5f, 22f, 5f), (8f, 21f, 7f), (10f, 12f, 4f) } ) { Tube( FLAKED, V( x, y, H + .3f ), V( x, y, H + h ), .03f, 6 ); Tube( FLAKED, V( x - .7f, y, H + h - .3f ), V( x + .7f, y, H + h - .3f ), .015f, 5 ); Tube( FLAKED, V( x - .45f, y, H + h - .8f ), V( x + .45f, y, H + h - .8f ), .015f, 5 ); } } );
	// Partitions: lobby, operations, corridor, generator, store, cypher room
	const string GR = "mint"; PartX( 14.6f, X0 + .35f, X1, H, .18f, GLOSS, GR, (-4.2f, -2.8f, F, 2.62f), (1f, 2.1f, F, 2.62f) ); PartX( 16.6f, X0 + .35f, X1, H, .18f, GLOSS, GR, (-4.2f, -3.1f, F, 2.62f), (2.2f, 3.3f, F, 2.62f), (8.4f, 9.5f, F, 2.62f) );
	PartY( -1, Y0 + .35f, 14.5f, H, .18f, GLOSS, GR, (10f, 12f, 1.3f, 2.3f) ); PartY( 0, 16.7f, Y1 - .35f, H, .18f, GLOSS, GR ); PartY( 6, 16.7f, Y1 - .35f, H, .18f, BLOCKS, GR, (21.6f, 22.7f, F, 1.62f) );
	DoorX( "metaldoor02a", -3.9f, -2.8f, Y0 + .17f, F, 100, new Color( .42f, .46f, .36f ), g ); DoorX( "metaldoor04a", 1, 2.1f, 14.6f, F, 95, new Color( .5f, .55f, .45f ), g ); DoorX( "metaldoor04a", -4.2f, -3.1f, 16.6f, F, 95, new Color( .5f, .55f, .45f ), g ); DoorX( "metaldoor04a", 2.2f, 3.3f, 16.6f, F, 95, new Color( .5f, .55f, .45f ), g ); DoorY( "metaldoor02a", X1 + .17f, 15.05f, 16.15f, F, 95, new Color( .42f, .46f, .36f ), g );
	DoorX( "metaldoor02a", 8.4f, 9.5f, 16.6f, F, 0, new Color( .42f, .24f, .20f ), g );
	On( "steel", () => { Bar( RUST, V( 8.2f, 16.46f, 1.25f ), V( 9.7f, 16.46f, 1.25f ), .06f, .12f ); foreach ( float x in new[] { 8.25f, 9.65f } ) Box( RUST, V( x - .07f, 16.42f, 1.1f ), V( x + .07f, 16.51f, 1.4f ) ); Box( PAINTED, V( 8.86f, 16.38f, 1.1f ), V( 9.04f, 16.46f, 1.32f ) ); } );
	Label( "CYPHER ROOM\nNO ADMITTANCE", V( 8.95f, 16.5f, 2.8f ), -90, .13f, new Color( .5f, .1f, .08f ), g ); Label( "OPERATIONS", V( 1.55f, 14.7f, 2.78f ), 90, .13f, new Color( .15f, .2f, .15f ), g ); Label( "NORTH PASS\nAIR WARNING STATION 7", V( -.2f, Y0 - .02f, 3.2f ), -90, .24f, new Color( .2f, .22f, .18f, .8f ), g );
	// Window bars, hall glazing, generator louvres and doors
	foreach ( float x in new[] { 1.2f, 4.7f, 8.2f } ) Window( V( x, Y0, 0 ), V( x + 2.4f, Y0, 0 ), 1.75f, 2.45f, 4 ); foreach ( float x in new[] { 14f, 20f } ) { Window( V( x, Y0, 0 ), V( x + 4, Y0, 0 ), 4.4f, 5.4f, 5 ); Window( V( x + 4, Y1, 0 ), V( x, Y1, 0 ), 4.4f, 5.4f, 5 ); } Window( V( 4, Y1, 0 ), V( 2.4f, Y1, 0 ), 2.2f, 2.9f, 3 );
	On( "steel", () => { for ( float z = 2.55f; z < 3.2f; z += .1f ) Bar( PAINTED, V( -4.4f, Y1 - .1f, z ), V( -1.6f, Y1 - .1f, z ), .14f, .02f ); } );
	void SteelLeaf( Vector3 at, float yaw, float w, float h ) => At( at, yaw, () => { On( "olive", () => { Box( FLAKED, V( 0, -.03f, 0 ), V( w, .03f, h ) ); foreach ( float z in new[] { .1f, h / 2, h - .1f } ) Box( PAINTED, V( 0, -.07f, z - .06f ), V( w, .07f, z + .06f ) ); foreach ( float x in new[] { .05f, w - .05f } ) Box( PAINTED, V( x - .05f, -.06f, 0 ), V( x + .05f, .06f, h ) ); Bar( PAINTED, V( .1f, -.05f, .15f ), V( w - .1f, -.05f, h / 2 ), .05f, .05f ); } ); On( "dark", () => Tube( PAINTED, V( w - .15f, -.12f, 1f ), V( w - .15f, -.12f, 1.4f ), .015f, 6 ) ); } );
	SteelLeaf( V( X2 + .08f, 13.4f, F + .03f ), -78, 2.58f, 4.35f ); SteelLeaf( V( X2 + .08f, 18.6f, F + .03f ), 84, 2.58f, 4.35f ); SteelLeaf( V( X0 - .05f, 21.6f, F + .02f ), 168, 1.28f, 2.75f ); SteelLeaf( V( X0 - .05f, 19f, F + .02f ), 250, 1.28f, 2.75f );
	// Operations: four plotting consoles, the plot board, a supervisor's desk left in a hurry
	for ( int i = 0; i < 4; i++ ) { Console( 3.6f + i * 1.95f, 11.7f, 0, i == 2, g ); if ( i != 1 ) Item( "office_chair", V( 3.5f + i * 1.95f, 10.75f, F ), i == 0 ? 60 : i == 2 ? 88 : 150, g ); }
	Item( "office_chair", V( 5.1f, 10.3f, F + .3f ), 0, g, 1, null, true, Rotation.From( 88, 30, 0 ) );
	On( "dark", () => Box( PAINTED, V( 3.9f, 14.42f, 1f ), V( 10.9f, 14.5f, 3.2f ) ) ); On( "pale", () => { foreach ( float r in new[] { .3f, .6f, .9f } ) Ring( PAINTED, V( 7.4f, 14.41f, 2.1f ), V( 0, -1, 0 ), r, r + .012f, 40 ); Bar( PAINTED, V( 6.3f, 14.412f, 2.1f ), V( 8.5f, 14.412f, 2.1f ), .004f, .01f ); Bar( PAINTED, V( 7.4f, 14.412f, 1.05f ), V( 7.4f, 14.412f, 3.15f ), .01f, .004f ); } );
	On( "red", () => { var tr = new[] { V( 5.2f, 14.41f, 3f ), V( 5.9f, 14.41f, 2.75f ), V( 6.5f, 14.41f, 2.55f ), V( 6.95f, 14.41f, 2.3f ), V( 7.25f, 14.41f, 2.16f ) }; for ( int i = 0; i < 5; i++ ) { Disc( PAINTED, tr[i], V( 0, -1, 0 ), .035f, 10 ); if ( i > 0 ) Bar( PAINTED, tr[i - 1], tr[i], .006f, .01f ); } } );
	Label( "TRACK 41  ·  NO REPLY", V( 9.6f, 14.405f, 2.85f ), -90, .13f, new Color( .9f, .88f, .8f ), g ); Label( "04:10   04:12   04:14", V( 4.9f, 14.405f, 2.2f ), -90, .1f, new Color( .85f, .83f, .75f ), g, 500 );
	Item( "wooden_desk_01", V( 9.6f, 8.95f, F ), 90, g ); Item( "bentwood_chair", V( 9.4f, 9.8f, F ), 60, g ); Item( "books_01", V( 9.2f, 9f, F + .9f ), 0, g, 1, null, false, Rotation.From( 0, 40, 90 ) ); Item( "clock_01", V( -.88f, 9.2f, 2.8f ), 0, g, .3f, null, false ); for ( int i = 0; i < 3; i++ ) Rack( 11.5f, 9.4f + i * .75f, -90, i == 1 );
	On( "dark", () => { Tube( PAINTED, V( 9.9f, 8.8f, F + .87f ), V( 9.9f, 8.8f, F + .97f ), .045f, 10 ); Box( PAINTED, V( 10.05f, 8.75f, F + .865f ), V( 10.3f, 8.95f, F + .95f ) ); } );
	// Lobby: guard's counter and bench
	On( "brown", () => { Box( WOOD, V( -1.65f, 9.8f, F ), V( -1.1f, 12.2f, 1.2f ) ); Box( WOOD, V( -1.75f, 9.7f, 1.2f ), V( -1.09f, 12.3f, 1.25f ) ); } ); Item( "old_bench", V( -5.25f, 11f, F ), 0, g ); Item( "books_02", V( -1.4f, 11.3f, 1.28f ), 0, g, 1, null, false, Rotation.From( 0, 70, 90 ) );
	// Generator room: diesel set on its bed, fuel day tank, exhaust through the wall, switchgear
	At( V( -2.9f, 20.9f, F ), 90, () =>
	{
		On( "concrete", () => Box( ROUGH, V( -1.7f, -.65f, 0 ), V( 1.9f, .65f, .25f ) ) ); On( "steel", () => { foreach ( int s in new[] { -1, 1 } ) Box( PAINTED, V( -1.6f, s * .4f - .06f, .25f ), V( 1.8f, s * .4f + .06f, .38f ) ); } );
		On( "olive", () => { Box( FLAKED, V( -.6f, -.36f, .4f ), V( .95f, .36f, 1.0f ) ); Box( FLAKED, V( -.55f, -.22f, 1f ), V( .9f, .22f, 1.32f ) ); for ( int i = 0; i < 4; i++ ) Box( FLAKED, V( -.5f + i * .36f, -.18f, 1.32f ), V( -.24f + i * .36f, .18f, 1.4f ) ); Box( FLAKED, V( 1.2f, -.5f, .4f ), V( 1.42f, .5f, 1.4f ) ); Tube( FLAKED, V( -.62f, 0, .78f ), V( -1.55f, 0, .78f ), .38f, 20 ); } );
		On( "dark", () => { for ( int i = 0; i < 12; i++ ) Box( PAINTED, V( 1.42f, -.44f + i * .075f, .5f ), V( 1.45f, -.41f + i * .075f, 1.32f ) ); Tube( PAINTED, V( 1f, 0, .8f ), V( 1.18f, 0, .8f ), .3f, 14 ); for ( int i = 0; i < 4; i++ ) Tube( PAINTED, V( -.37f + i * .36f, .22f, 1.2f ), V( -.37f + i * .36f, .42f, 1.2f ), .04f, 8 ); } );
		On( "drum", () => { Tube( RUST, V( -.45f, .43f, 1.2f ), V( .85f, .43f, 1.2f ), .065f, 10 ); Tube( RUST, V( -.4f, .43f, 1.2f ), V( -.4f, .43f, 3.2f ), .055f, 10 ); Tube( RUST, V( -.4f, .43f, 3.2f ), V( -.4f, 3.6f, 3.2f ), .055f, 10 ); } );
	} );
	On( "grey", () => { Tube( FLAKED, V( -5.2f, 23.1f, 1.5f ), V( -3.9f, 23.1f, 1.5f ), .4f, 18 ); foreach ( float x in new[] { -5f, -4.1f } ) Box( PAINTED, V( x - .04f, 22.75f, F ), V( x + .04f, 23.45f, 1.2f ) ); for ( int i = 0; i < 3; i++ ) { Box( PAINTED, V( -.55f, 17.2f + i * .85f, F ), V( -.1f, 18f + i * .85f, 2.1f ) ); } } ); On( "dark", () => { for ( int i = 0; i < 3; i++ ) { Ring( PAINTED, V( -.56f, 17.45f + i * .85f, 1.75f ), V( -1, 0, 0 ), .001f, .09f, 14 ); Ring( PAINTED, V( -.56f, 17.72f + i * .85f, 1.75f ), V( -1, 0, 0 ), .001f, .09f, 14 ); Bar( PAINTED, V( -.66f, 17.6f + i * .85f, 1.1f ), V( -.6f, 17.6f + i * .85f, 1.35f ), .03f, .05f ); } } );
	Drums( "drumblue", (-5.2f, 17.3f, F), (-5.1f, 18f, F) ); Item( "toolchest", V( -1f, 23.1f, F ), -90, g ); Item( "petrol_can_01", V( -4.6f, 17.2f, F ), 30, g );
	// Store: lockers pulled forward to hide a hole knocked through into the cypher room
	foreach ( float y in new[] { 20.75f, 22.27f } ) Item( "locker_group_01", V( 4.55f, y, F ), 180, g, 1, new Color( .55f, .60f, .52f ) ); Item( "wooden_crate", V( 4.6f, 23.05f, F ), 5, g ); Item( "wooden_crate", V( 4.65f, 23f, F + .82f ), 14, g, .8f ); Item( "metal_bed_frame_02", V( .75f, 22.3f, F ), 90, g ); Item( "single_mattress", V( .75f, 22.3f, F + .36f ), 90, g ); Item( "kitchen_shelving_01", V( .55f, 18.6f, F ), 0, g ); Item( "wooden_crate_02", V( .5f, 18.4f, F + .95f ), 0, g );
	On( "concrete", () => { for ( int i = 0; i < 11; i++ ) { float a = Hash( i, 1 ), b = Hash( i, 2 ), c = Hash( i, 3 ); At( V( 5.35f + a * .5f, 21.5f + b * 1.3f, F + (i > 7 ? .16f : 0) ), c * 90, () => Box( BLOCKS, V( -.19f, -.09f, 0 ), V( .02f + c * .2f, .1f, .17f ) ) ); } } ); On( "timber", () => Plank( V( 5.2f, 21.2f, F + .1f ), V( 5.65f, 20.55f, F + .9f ), .04f, .04f ) ); On( "steel", () => Box( RUST, V( 5.1f, 21.1f, F ), V( 5.32f, 21.32f, F + .12f ) ) );
	// Cypher room: burnt papers, open safe, and somebody's camp beside a receiver that is still switched on
	On( "drum", () => Lathe( FLAKED, V( 7.4f, 18f, F ), Vector3.Up, new[] { (0f, .02f), (.29f, 0f), (.29f, .88f), (.27f, .88f), (.27f, .6f), (0f, .62f) }, 18 ) ); On( "linen", () => { for ( int i = 0; i < 16; i++ ) At( V( 7.2f + Hash( i, 5 ) * 2f, 17.4f + Hash( i, 6 ) * 1.6f, F + .004f + i * .001f ), Hash( i, 7 ) * 180, () => Box( CLOTH, V( -.1f, -.14f, 0 ), V( .1f, .14f, .002f ) ) ); } );
	On( "grey", () => { Box( PAINTED, V( 11.1f, 17.2f, F ), V( 11.11f, 17.9f, F + 1.2f ) ); Box( PAINTED, V( 11.6f, 17.2f, F ), V( 11.95f, 17.9f, F + 1.2f ) ); Box( PAINTED, V( 11.1f, 17.15f, F ), V( 11.95f, 17.22f, F + 1.2f ) ); Box( PAINTED, V( 11.1f, 17.88f, F ), V( 11.95f, 17.95f, F + 1.2f ) ); Box( PAINTED, V( 11.1f, 17.15f, F + 1.2f ), V( 11.95f, 17.95f, F + 1.28f ) ); Box( PAINTED, V( 11.12f, 17.22f, F + .6f ), V( 11.6f, 17.88f, F + .63f ) ); } ); At( V( 11.1f, 17.95f, F ), 160, () => On( "grey", () => Box( PAINTED, V( 0, -.05f, 0 ), V( .8f, .05f, 1.25f ) ) ) );
	for ( int i = 0; i < 4; i++ ) Rack( 8.2f + i * .68f, 23.3f, 0, i == 2 ); Item( "wooden_table_01", V( 10.9f, 21.2f, F ), 0, g ); Item( "bentwood_chair", V( 10f, 21.3f, F ), 5, g ); Item( "single_mattress", V( 7.1f, 20f, F ), 92, g ); Item( "plastic_bucket_a_open", V( 6.6f, 18.7f, F ), 0, g ); Lantern( V( 10.95f, 21.4f, F + .94f ), g, 5.5f, 1f ); Item( "books_02", V( 10.8f, 21f, F + .97f ), 0, g, 1, null, false, Rotation.From( 0, 15, 90 ) );
	On( "linen", () => Box( CLOTH, V( 11.8f, 19.6f, 1.2f ), V( 11.83f, 21f, 2.3f ) ) ); Label( "TRACK 41 LANDED.\nHIGH BOWL, GRASS STRIP.\nWHO MOVED THE DRUMS?", V( 11.79f, 20.3f, 1.8f ), 180, .085f, new Color( .3f, .08f, .06f ), g, 500 );
	// Hall: empty for players. Strip lights only.
	foreach ( float x in new[] { 16f, 22.4f } ) foreach ( float y in new[] { 12f, 20f } ) Item( "industrial_strip_light", V( x, y, HH - .55f ), 0, g, 1.3f, null, false, Rotation.From( 180, 0, 0 ) ); foreach ( float x in new[] { 15.8f, 22.6f } ) Light( V( x, 16, 5f ), 13, cold * 1.5f, g );
	foreach ( var (x, y) in new[] { (3f, 9.8f), (8.5f, 12.6f), (-3.2f, 11.5f), (3f, 15.6f), (9f, 15.6f), (-3f, 19.4f), (2.6f, 20.2f) } ) Item( "industrial_strip_light", V( x, y, H - .02f ), 0, g, .9f, null, false, Rotation.From( 180, 0, 0 ) );
	Light( V( 5.5f, 11.4f, 3.2f ), 9, cold * 1.2f, g ); Light( V( -3.2f, 11.5f, 3.2f ), 6, warm * 1.1f, g ); Light( V( 5f, 15.6f, 3.2f ), 8, cold * .9f, g ); Light( V( -3f, 19.6f, 3.2f ), 7, warm * 1.1f, g ); Light( V( 2.6f, 20f, 3.2f ), 6, warm * .9f, g );
	Commit( g );
	// Search radar on a lattice tower with a walkable stair
	At( V( 4, -12, 0 ), 0, () =>
	{
		const float B = 2.65f, T = 12f; Vector3 C( int i, float z, float r = B ) => V( i is 0 or 3 ? -r : r, i < 2 ? -r : r, z );
		On( "concrete", () => { for ( int i = 0; i < 4; i++ ) { var p = C( i, 0 ); Box( ROUGH, p - V( .5f, .5f, .5f ), p + V( .5f, .5f, .3f ) ); } Box( SLAB, V( -2.6f, -2.6f, -.4f ), V( 2.6f, 2.6f, .08f ) ); } );
		On( "steel", () =>
		{
			for ( int i = 0; i < 4; i++ ) { Bar( FLAKED, C( i, .3f ), C( i, T ), .2f, .2f ); int j = (i + 1) % 4; for ( int k = 0; k < 4; k++ ) { float z0 = k == 0 ? .4f : k * 3f, z1 = (k + 1) * 3f; Bar( FLAKED, C( i, z1 - .12f ), C( j, z1 - .12f ), .1f, .14f ); if ( k == 0 && i is 0 or 3 && k == 0 ) continue; Bar( FLAKED, C( i, z0 ), C( j, z1 - .2f ), .06f, .06f ); Bar( FLAKED, C( j, z0 ), C( i, z1 - .2f ), .06f, .06f ); } }
			// deck: grated, open above the last flight
			Box( FLAKED, V( -1.5f, -3.2f, T - .08f ), V( 3.2f, 3.2f, T ) ); Box( FLAKED, V( -3.2f, -3.2f, T - .08f ), V( -1.5f, -1.6f, T ) ); Box( FLAKED, V( -3.2f, 1.7f, T - .08f ), V( -1.5f, 3.2f, T ) ); Box( FLAKED, V( -3.2f, -1.6f, T - .08f ), V( -2.72f, 1.7f, T ) );
			foreach ( float q in new[] { -3.1f, 0, 3.1f } ) { Bar( FLAKED, V( q == 0 ? -1.4f : -3.2f, q, T - .18f ), V( 3.2f, q, T - .18f ), .1f, .2f ); if ( q >= 0 ) Bar( FLAKED, V( q, -3.2f, T - .18f ), V( q, 3.2f, T - .18f ), .1f, .2f ); }
			foreach ( var (x, y, z) in new[] { (2.1f, -2.1f, 3f), (2.1f, 2.1f, 6f), (-2.1f, 2.1f, 9f) } ) { Box( FLAKED, V( x - .52f, y - .52f, z - .06f ), V( x + .52f, y + .52f, z ) ); Bar( FLAKED, V( x, y, z - .1f ), V( x * 1.26f, y * 1.26f, z - .1f ), .08f, .1f ); }
		} );
		float rise = 3f / 13, go = 3.2f / 12; Flight( "steel", true, V( -1.6f, -2.1f, .08f ), V( 1, 0, 0 ), 13, (3f - .08f) / 13, go, 1f ); Flight( "steel", true, V( 2.1f, -1.6f, 3 ), V( 0, 1, 0 ), 13, rise, go, 1f ); Flight( "steel", true, V( 1.6f, 2.1f, 6 ), V( -1, 0, 0 ), 13, rise, go, 1f ); Flight( "steel", true, V( -2.1f, 1.6f, 9 ), V( 0, -1, 0 ), 13, rise, go, 1f );
		Vector3 u = Vector3.Up; Rail( "steel", true, V( -1.6f, -1.54f, .1f ), V( 1.6f, -1.54f, 3f ), 1f ); Rail( "steel", true, V( 1.54f, -1.6f, 3 ), V( 1.54f, 1.6f, 6f ), 1f ); Rail( "steel", true, V( 1.6f, 1.54f, 6 ), V( -1.6f, 1.54f, 9f ), 1f ); Rail( "steel", true, V( -1.54f, 1.6f, 9 ), V( -1.54f, -1.5f, 12f ), 1f ); Rail( "steel", true, V( 2.62f, -2.6f, 3 ), V( 2.62f, 1.6f, 3 ), 1f ); Rail( "steel", true, V( 2.6f, 2.62f, 6 ), V( 1.6f, 2.62f, 6 ), 1f ); Rail( "steel", true, V( -2.62f, 2.6f, 9 ), V( -2.62f, 1.6f, 9 ), 1f ); Rail( "steel", true, V( -1.6f, 2.62f, 9 ), V( -2.6f, 2.62f, 9 ), 1f );
		for ( int i = 0; i < 4; i++ ) Rail( "steel", true, C( i, T, 3.12f ), C( (i + 1) % 4, T, 3.12f ), 1.1f ); Rail( "steel", true, V( -1.45f, -1.5f, T ), V( -1.45f, 1.75f, T ), 1.1f ); Rail( "steel", true, V( -1.45f, 1.75f, T ), V( -2.7f, 1.75f, T ), 1.1f );
		// pedestal, turning gear and the sail
		On( "olive", () => { Lathe( FLAKED, V( .9f, 0, T ), u, new[] { (.75f, 0f), (.75f, .12f), (.5f, .2f), (.42f, 1.5f), (.62f, 1.6f), (.62f, 1.9f), (0f, 1.9f) }, 20 ); } );
		At( V( .9f, 0, T + 3.6f ), 28, () =>
		{
			Vector3 P( float x, float z ) => V( x, -.35f - (x * x + z * z) / 13f + .9f, z ); float ZM( float x ) => 1.65f * MathF.Sqrt( MathF.Max( .12f, 1 - x * x / 24f ) );
			On( "olive", () => { Box( FLAKED, V( -.4f, -.4f, -1.72f ), V( .4f, .6f, -1.2f ) ); foreach ( int s in new[] { -1, 1 } ) { Bar( FLAKED, V( s * .35f, .5f, -1.3f ), P( s * 1.6f, .7f ), .09f, .09f ); Bar( FLAKED, V( s * .35f, .1f, -1.3f ), P( s * 1.6f, -.9f ), .09f, .09f ); Bar( FLAKED, V( s * .2f, .5f, -1.25f ), P( s * 4f, 0 ), .07f, .07f ); } Bar( FLAKED, V( 0, -.3f, -1.4f ), V( 0, -2.9f, -.35f ), .09f, .09f ); Box( FLAKED, V( -.22f, -3.05f, -.45f ), V( .22f, -2.75f, .1f ) ); } );
			On( "grey", () =>
			{
				for ( int i = -6; i <= 6; i++ ) { float x = i * .75f, zm = ZM( x ); for ( int k = 0; k < 4; k++ ) Bar( FLAKED, P( x, -zm + k * zm / 2 ), P( x, -zm + (k + 1) * zm / 2 ), .05f, .05f ); if ( i < 6 ) foreach ( int s in new[] { -1, 1 } ) Bar( FLAKED, P( x, s * zm ), P( x + .75f, s * ZM( x + .75f ) ), .07f, .07f ); }
				for ( float z = -1.5f; z <= 1.51f; z += .25f ) for ( int i = -6; i < 6; i++ ) { float x = i * .75f; if ( MathF.Abs( z ) > ZM( x ) || MathF.Abs( z ) > ZM( x + .75f ) ) continue; Bar( FLAKED, P( x, z ), P( x + .75f, z ), .015f, .05f ); }
			} );
		} );
	} );
	// Guard hut and barrier at the west gate, perimeter fence, the breach
	At( V( -24, 12.2f, 0 ), 0, () =>
	{
		On( "concrete", () => { Box( SLAB, V( -1.7f, -1.7f, -.4f ), V( 1.7f, 1.7f, .15f ) ); Box( ROUGH, V( -1.9f, -1.9f, 2.75f ), V( 1.9f, 1.9f, 2.92f ) ); } ); Shell( -1.5f, -1.5f, 1.5f, 1.5f, 2.75f, .18f, BLOCKS, GLOSS, "concrete", "mint", new[] { (-1f, 1f, 1.05f, 2.2f) }, new[] { (.2f, 1.3f, .15f, 2.57f) }, null, new[] { (-1f, 1f, 1.05f, 2.2f) } );
		Window( V( -1, -1.5f, 0 ), V( 1, -1.5f, 0 ), 1.05f, 2.2f, 2 ); Window( V( -1.5f, 1, 0 ), V( -1.5f, -1, 0 ), 1.05f, 2.2f, 2, "steel", true ); DoorY( "metaldoor03a", 1.41f, .2f, 1.3f, .15f, -100, new Color( .42f, .46f, .36f ), g ); On( "brown", () => Box( WOOD, V( -1.3f, -1.3f, .9f ), V( 1.1f, -.8f, .95f ) ) ); Item( "metal_chair", V( 0, -.35f, .15f ), -90, g ); Item( "books_01", V( .3f, -1f, .97f ), 0, g, 1, null, false, Rotation.From( 0, 80, 90 ) ); Light( V( 0, 0, 2.4f ), 4, warm * .9f, g );
	} );
	On( "concrete", () => { Box( ROUGH, V( -27.6f, 11.1f, -.3f ), V( -27.1f, 11.6f, 1f ) ); } ); On( "red", () => { for ( int i = 0; i < 5; i++ ) { var a = V( -27.35f, 11.35f, 1.05f ); var d = V( 0, -.52f, .85f ).Normal; if ( i % 2 == 0 ) Bar( PAINTED, a + d * i * 1.1f, a + d * (i + 1) * 1.1f, .09f, .1f ); } } ); On( "pale", () => { for ( int i = 1; i < 5; i += 2 ) { var a = V( -27.35f, 11.35f, 1.05f ); var d = V( 0, -.52f, .85f ).Normal; Bar( PAINTED, a + d * i * 1.1f, a + d * (i + 1) * 1.1f, .09f, .1f ); } } );
	ChainFence( V( -28, -22, 0 ), V( 34.5f, -22, 0 ), g, i => i is 7 ); ChainFence( V( 34.5f, -22, 0 ), V( 34.5f, 29, 0 ), g ); ChainFence( V( 34.5f, 29, 0 ), V( -28, 29, 0 ), g ); ChainFence( V( -28, 29, 0 ), V( -28, 11.8f, 0 ), g ); ChainFence( V( -28, 3.6f, 0 ), V( -28, -22, 0 ), g );
	Item( "chain_link_fence_panel_03", V( 21.5f, -21.2f, GL( 21.5f, -21.2f ) + .06f ), 90, g, 1, null, true, Rotation.FromYaw( 96 ) * Rotation.FromPitch( -86 ) ); Item( "concrete_barrier", V( -26, 1.8f, 0 ), 12, g ); Item( "concrete_barrier", V( -23, 2.6f, 0 ), -20, g ); Item( "sign_no_entry", V( -28.8f, 12.6f, -.05f ), 180, g );
	// A lorry came in through the fence, never through the gate, and stopped against the tower road
	Wreck( "vista_truck", V( 19.5f, -14.5f, .02f ), 104, new Color( .42f, .44f, .34f ), g ); Item( "wooden_crate", V( 18.6f, -18.3f, GL( 18.6f, -18.3f ) ), 30, g ); Item( "wooden_crate", V( 19.8f, -18.9f, GL( 19.8f, -18.9f ) ), -12, g ); Item( "wooden_crate", V( 17.4f, -19f, GL( 17.4f, -19f ) + .4f ), 0, g, 1, null, true, Rotation.From( 0, 50, 90 ) );
	Drums( "drumblue", (28.5f, 21.6f, .02f), (29.2f, 21.9f, .02f), (28.9f, 22.6f, .02f), (-7f, 17.6f, .02f) ); Weeds( g, (-7, 9), (-7.2f, 13), (0, 25), (5, 25.4f), (13, 25), (22, 25.2f), (27.3f, 9), (6, 7.2f), (10, 7.1f), (-25.9f, 14.5f), (30, -20), (-27, -10), (1, -9), (8.2f, -15), (33, 27) );
	Commit( g );
}
void Wheel( Vector3 c, Vector3 axis, float r )
{
	axis = axis.Normal; On( "old", () => { Lathe( TIMB, c - axis * .035f, axis, new[] { (r - .09f, 0f), (r, 0f), (r, .07f), (r - .09f, .07f), (r - .09f, 0f) }, 20 ); Lathe( TIMB, c - axis * .1f, axis, new[] { (0f, 0f), (.09f, 0f), (.09f, .2f), (0f, .2f) }, 10 ); var u = Vector3.Cross( axis, MathF.Abs( axis.z ) > .9f ? Vector3.Forward : Vector3.Up ).Normal; var w = Vector3.Cross( axis, u ); for ( int i = 0; i < 10; i++ ) { float t = i * MathF.Tau / 10; var d = u * MathF.Cos( t ) + w * MathF.Sin( t ); Plank( c + d * .07f, c + d * (r - .07f), .04f, .04f, axis, false ); } } );
}
void Stove( Vector3 at, float yaw, float flueTop, GameObject g ) => At( at, yaw, () => { On( "dark", () => { Box( FLAKED, V( -.3f, -.28f, .22f ), V( .3f, .28f, .78f ) ); Box( FLAKED, V( -.34f, -.32f, .78f ), V( .34f, .32f, .82f ) ); foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Bar( PAINTED, V( a * .25f, b * .23f, 0 ), V( a * .25f, b * .23f, .24f ), .05f, .05f ); Box( PAINTED, V( -.2f, -.3f, .36f ), V( .2f, -.28f, .64f ) ); Tube( PAINTED, V( 0, .1f, .8f ), V( 0, .1f, flueTop ), .075f, 12 ); Lathe( PAINTED, V( 0, .1f, flueTop + .05f ), Vector3.Up, new[] { (0f, 0f), (.16f, 0f), (0f, .12f) }, 12 ); } ); } );
void Panes( float a, float b, float y, float z0, float z1, bool south, bool boarded = false ) { if ( south ) Window( V( a, y, 0 ), V( b, y, 0 ), z0, z1, 2, "pale", boarded, true, .05f ); else Window( V( b, y, 0 ), V( a, y, 0 ), z0, z1, 2, "pale", boarded, true, .05f ); }
void PaneE( float x, float a, float b, float z0, float z1, bool east, bool boarded = false ) { if ( east ) Window( V( x, a, 0 ), V( x, b, 0 ), z0, z1, 2, "pale", boarded, true, .05f ); else Window( V( x, b, 0 ), V( x, a, 0 ), z0, z1, 2, "pale", boarded, true, .05f ); }
void StepTo( float a, float b, float y0, float y1, float h ) => On( "stone", () => Box( ROCK2, V( a, y0, -.3f ), V( b, y1, h ) ) );

// ======================================================================= 2. Tarn End, a hill hamlet emptied in one summer (-800,935), level 80.8
if ( Do( "hamlet" ) )
{
	var g = Area( "Tarn End hamlet" ); Vector3 C0 = V( -800, 935, 80.8f );
	// Sound house: still weathertight, and somebody has been sleeping here
	Frame( C0 + V( -5.5f, 9.5f, 0 ), 74 );
	{
		const float f = .35f; Timber( 8.4f, 5.6f, f, 3.05f, .82f, "brown", 0, "slate", "slate", null, new[] { (-.55f, .55f, f, f + 2.42f), (-3.2f, -2f, 1.2f, 2.45f), (2f, 3.2f, 1.2f, 2.45f) }, new[] { (-.6f, .6f, 1.2f, 2.45f) }, new[] { (-2.8f, -1.6f, 1.2f, 2.45f) }, null, .45f );
		Panes( -3.2f, -2f, -2.8f, 1.2f, 2.45f, true ); Panes( 2, 3.2f, -2.8f, 1.2f, 2.45f, true ); PaneE( 4.2f, -.6f, .6f, 1.2f, 2.45f, true ); Panes( -2.8f, -1.6f, 2.8f, 1.2f, 2.45f, false ); DoorX( "wooden_door_01c", -.55f, .55f, -2.76f, f, 100, new Color( .45f, .5f, .42f ), g, "timber", .12f );
		StepTo( -.9f, .9f, -3.5f, -2.86f, .18f ); Stove( V( 3.4f, 2.1f, f ), 0, 5.4f, g ); Item( "metal_bed_frame_02", V( -2.9f, 1.9f, f ), 0, g ); Item( "single_mattress", V( -2.9f, 1.9f, f + .36f ), 0, g ); On( "linen", () => Prism( CLOTH, -3.2f, -1.95f, (1.38f, f + .55f), (2.42f, f + .55f), (2.42f, f + .69f), (1.38f, f + .69f) ) );
		Item( "wooden_table_01", V( 1.2f, .6f, f ), 0, g ); Item( "bentwood_chair", V( .4f, .5f, f ), 0, g ); Item( "bentwood_chair", V( 1.3f, 1.5f, f ), -90, g ); Item( "cabinet_a3", V( -.2f, 2.45f, f ), -90, g ); Item( "largesaucepan", V( 3.4f, 2.05f, f + .83f ), 0, g ); Item( "wardrobe01", V( -3.7f, -1.4f, f ), 0, g, .85f ); Item( "books_01", V( 1.35f, .4f, f + .97f ), 0, g, 1, null, false, Rotation.From( 0, 20, 90 ) ); Lantern( V( 1.05f, .75f, f + .94f ), g, 6.5f, 1.3f ); Item( "woodaxe", V( 1.9f, -2.5f, f ), 0, g );
		On( "bark", () => { for ( int i = 0; i < 26; i++ ) { int r = i / 9; Pole( V( 4.75f, -2.4f + i % 9 * .17f + r % 2 * .08f, .1f + r * .15f ), V( 5.2f, -2.4f + i % 9 * .17f + r % 2 * .08f, .1f + r * .15f ), .075f, -1, 7 ); } } );
		Commit( g );
	}
	// General store with a false front
	Frame( C0 + V( -3f, 27.5f, 0 ), -17 );
	{
		const float f = .35f; (float, float, float, float)[] front = { (-.6f, .6f, f, f + 2.42f), (-2.6f, -1f, 1f, 2.6f), (1f, 2.6f, 1f, 2.6f) }; Timber( 8.6f, 6.2f, f, 3.1f, .6f, "old", .06f, "tin", "roof", ( s, i ) => s > 0 && i is 3, new[] { (-1, .2f, 1.3f, 2.4f) }, front, null, new[] { (-.55f, .55f, f, f + 2.42f) } );
		Boarding( "old", V( 4.62f, -3.35f, 0 ), V( 4.62f, 3.35f, 0 ), .2f, _ => 5.6f, 0, front.Select( q => (q.Item1 + 3.35f, q.Item2 + 3.35f, q.Item3, q.Item4) ).ToArray() ); On( "old", () => { Plank( V( 4.72f, -3.5f, 5.65f ), V( 4.72f, 3.5f, 5.65f ), .35f, .1f ); foreach ( int s in new[] { -1, 1 } ) Plank( V( 4.4f, s * 2f, 5.2f ), V( 2.6f, s * 2f, 4.15f ), .08f, .08f ); } );
		PaneE( 4.35f, -2.6f, -1f, 1, 2.6f, true, true ); PaneE( 4.35f, 1, 2.6f, 1, 2.6f, true ); Panes( -1, .2f, -3.1f, 1.3f, 2.4f, true ); DoorY( "wooden_door_01a", 4.26f, -.6f, .6f, f, 105, new Color( .5f, .47f, .4f ), g, "timber", .12f ); On( "timber", () => { foreach ( float y in new[] { -.57f, .57f } ) Bar( WOOD, V( -4.24f, y, f ), V( -4.24f, y, f + 2.42f ), .1f, .05f ); } );
		On( "old", () => { for ( int i = 0; i < 9; i++ ) Plank( V( 4.75f + i * .2f, -3.3f, f - .04f ), V( 4.75f + i * .2f, 3.3f, f - .04f ), .19f, .05f ); foreach ( float y in new[] { -3.1f, -1.1f, 1.1f, 3.1f } ) { Plank( V( 6.3f, y, -.3f ), V( 6.3f, y, 2.9f ), .11f, .11f ); Plank( V( 6.3f, y, 2.4f ), V( 5.8f, y, 2.95f ), .07f, .07f ); } Plank( V( 6.3f, -3.3f, 2.95f ), V( 6.3f, 3.3f, 2.95f ), .12f, .14f ); } );
		On( "roof", () => Ribbed( FLAKED, V( 6.6f, 0, 2.98f ), V( 0, 1, 0 ), V( -1.9f, 0, .5f ).Normal, -3.4f, 3.4f, _ => 0, _ => 1.95f ) ); StepTo( 6.4f, 7f, -.9f, .9f, .17f ); Label( "TARN END STORES", V( 4.66f, 0, 4.7f ), 0, .5f, new Color( .26f, .17f, .12f, .8f ), g, 900 );
		On( "linen", () => Box( CLOTH, V( 4.655f, -2.1f, 2.72f ), V( 4.665f, -1.4f, 3.05f ) ) ); On( "linen", () => Box( CLOTH, V( 4.66f, .68f, 1.35f ), V( 4.67f, .98f, 1.8f ) ) ); Label( "WELL IS BAD.\nLAST WAGON SUNDAY.\nTAKE ONLY WHAT\nYOU CAN CARRY.", V( 4.68f, .83f, 1.58f ), 0, .035f, new Color( .2f, .12f, .1f ), g );
		On( "brown", () => { Box( WOOD, V( -1.2f, 1.1f, f ), V( 3f, 1.7f, f + .95f ) ); Box( WOOD, V( -1.3f, 1f, f + .95f ), V( 3.1f, 1.8f, f + 1f ) ); foreach ( float z in new[] { .5f, 1f, 1.5f, 2f } ) Box( WOOD, V( -2.5f, 2.62f, f + z ), V( 3.2f, 2.95f, f + z + .035f ) ); foreach ( float x in new[] { -2.5f, .35f, 3.2f } ) Box( WOOD, V( x - .03f, 2.6f, f ), V( x + .03f, 2.95f, f + 2.1f ) ); } );
		Item( "wooden_crate_02", V( -2f, 2.78f, f + .54f ), 0, g ); Item( "wooden_crate_02", V( 1.2f, 2.78f, f + 1.04f ), 0, g ); Item( "wooden_crate", V( 3.4f, -2.4f, f ), 12, g ); Item( "wooden_crate_01", V( 2.2f, -2.6f, f ), 80, g ); Lantern( V( 2.4f, 1.4f, f + 1f ), g, 7, 1.1f ); Weeds( g, (4.4f, 3.7f), (0, -3.6f), (-4.8f, 1.5f), (6.9f, -2.4f) );
		Commit( g );
	}
	// Stable: wide doors, empty floor for players
	Frame( C0 + V( 18.5f, 6.5f, 0 ), 254 );
	{
		const float f = .12f; Timber( 11f, 7.4f, f, 3.7f, .55f, "old", .07f, "tin", "roof", ( s, i ) => s < 0 && i is 4 or 9, new[] { (-1.7f, 1.7f, f, 3.3f) }, new[] { (-.6f, .6f, 1.5f, 2.5f) }, new[] { (-4.4f, -3.4f, 1.4f, 2.2f), (3.4f, 4.4f, 1.4f, 2.2f) }, null );
		foreach ( int s in new[] { -1, 1 } ) At( V( s * 1.72f, -3.82f, f ), s < 0 ? 188 : -12, () => On( "old", () => { for ( int i = 0; i < 9; i++ ) Plank( V( .1f + i * .185f, 0, 0 ), V( .1f + i * .185f, 0, 3.1f ), .18f, .03f, V( 0, 1, 0 ) ); foreach ( float z in new[] { .35f, 2.7f } ) Plank( V( .02f, .04f, z ), V( 1.68f, .04f, z ), .05f, .16f ); Plank( V( .1f, .04f, .4f ), V( 1.6f, .04f, 2.65f ), .05f, .14f ); } ) );
		On( "soil", () => { Quad( DIRT, V( -2, -5.4f, .02f ), V( 2, -5.4f, .02f ), V( 1.8f, -3.7f, f ), V( -1.8f, -3.7f, f ) ); } ); On( "old", () => { Plank( V( -5.2f, 2.6f, .8f ), V( -5.2f, -1f, .8f ), .35f, .05f ); } ); Item( "rake01", V( -5.3f, -2.4f, .95f ), 0, g ); Lantern( V( 4.9f, 3.2f, f ), g, 8, 1.1f ); Weeds( g, (5.8f, 2), (-5.8f, -1), (3, -4.2f), (2, 4.1f) );
		Commit( g );
	}
	// Cottage given back to the weather
	Frame( C0 + V( 25f, 23.5f, 0 ), 256 );
	{
		const float f = .3f; Timber( 7.4f, 5.2f, f, 2.8f, .8f, "old", .34f, "tin", "roof", ( s, i ) => s < 0 ? i is 2 or 3 or 4 or 5 : i is 1 or 4 or 5 or 6, new[] { (-.55f, .55f, f, f + 2.42f), (1.6f, 2.7f, 1.1f, 2.2f) }, null, new[] { (-.6f, .6f, 1.1f, 2.2f) }, null );
		StepTo( -.8f, .8f, -3.2f, -2.66f, .15f ); On( "roof", () => { At( V( .8f, .5f, f + .12f ), 20, () => Ribbed( FLAKED, V( 0, 0, 0 ), V( 1, 0, 0 ), V( 0, .97f, .24f ), -.4f, .44f, _ => 0, _ => 2.4f ) ); At( V( -1.6f, -4f, .1f ), -34, () => Ribbed( FLAKED, V( 0, 0, 0 ), V( 1, 0, 0 ), V( 0, 1, .05f ), -.4f, .44f, _ => 0, _ => 2.5f ) ); } );
		Item( "weed_tree_small", V( -1.8f, .8f, f - .05f ), 40, g, 1.15f ); Item( "bentwood_chair_damaged", V( 2.4f, 1.6f, f ), 200, g ); Item( "debris_wood_01", V( 1.6f, -1f, f ), 30, g ); Item( "metal_bed_frame_02", V( -2.3f, -1.6f, f ), 4, g ); Weeds( g, (0, -3.6f), (-3, -3), (3.9f, 1), (-1, 1.6f), (2.8f, 3) ); On( "mortar", () => Box( BLOCKS, V( 3.72f, -.5f, -.4f ), V( 4.5f, .5f, 3.4f ) ) );
		Commit( g );
	}
	Frame( C0 );
	// Well, sealed with planks and a stone
	At( V( 2.6f, 19.4f, 0 ), 20, () =>
	{
		On( "stone", () => { for ( int i = 0; i < 12; i++ ) At( default, i * 30, () => Rubble( V( 1.06f, -.285f, -.1f ), V( 0, 1, 0 ), V( 1, 0, 0 ), .57f, .95f, .8f ) ); Lathe( ROCK2, V( 0, 0, .82f ), Vector3.Up, new[] { (1.12f, 0f), (1.14f, .08f), (.78f, .08f), (.76f, -.9f) }, 24 ); } ); On( "dark", () => Disc( PAINTED, V( 0, 0, .1f ), Vector3.Up, .8f ) );
		On( "old", () => { for ( int i = 0; i < 6; i++ ) if ( i != 4 ) Plank( V( -1.05f, -.62f + i * .24f, .93f ), V( 1.05f + Hash( i, 1 ) * .1f, -.6f + i * .24f, .93f ), .22f, .045f ); foreach ( int s in new[] { -1, 1 } ) { Plank( V( s * 1.25f, 0, -.4f ), V( s * 1.25f, 0, 2.35f ), .13f, .13f ); foreach ( int q in new[] { -1, 1 } ) Plank( V( s * 1.25f, q * .9f, 2.05f ), V( s * 1.25f, 0, 2.6f ), .07f, .09f ); } Pole( V( -1.45f, 0, 1.6f ), V( 1.45f, 0, 1.6f ), .09f ); Plank( V( 1.4f, 0, 1.6f ), V( 1.42f, 0, 1.15f ), .05f, .05f ); } );
		On( "roof", () => { foreach ( int q in new[] { -1, 1 } ) Ribbed( FLAKED, V( 0, q * 1.05f, 2.02f ), V( -q, 0, 0 ), V( 0, -q * 1.05f, .62f ).Normal, -1.6f, 1.6f, _ => 0, _ => 1.22f ); } ); On( "stone", () => Lathe( ROCK, V( .1f, 0, .93f ), Vector3.Up, new[] { (.24f, 0f), (.27f, .1f), (.15f, .22f), (0f, .24f) }, 7 ) );
	} );
	Label( "DO NOT DRINK", V( 3.8f, 18.35f, 1.35f ), 340, .12f, new Color( .5f, .1f, .07f ), g );
	// The last wagon never got away: a wheel is off and the load is still on it
	At( V( 7.6f, 30.5f, 0 ), 78, () =>
	{
		On( "old", () => { for ( int i = 0; i < 7; i++ ) Plank( V( -1.7f, -.62f + i * .205f, .92f - .06f * i ), V( 1.7f, -.62f + i * .205f, .92f - .06f * i ), .2f, .04f, V( 0, .28f, 1 ).Normal ); foreach ( int s in new[] { -1, 1 } ) for ( int k = 0; k < 2; k++ ) Plank( V( -1.7f, s * .72f, (s < 0 ? 1.1f : .68f) + k * .22f ), V( 1.7f, s * .72f, (s < 0 ? 1.1f : .68f) + k * .22f ), .04f, .2f ); Plank( V( 1.6f, -.1f, .72f ), V( 3.9f, .3f, .08f ), .1f, .1f ); foreach ( float x in new[] { -1.15f, 1.15f } ) Plank( V( x, -.95f, .72f ), V( x, .95f, .36f ), .1f, .1f ); } );
		Wheel( V( -1.15f, -.95f, .62f ), V( 0, 1, -.18f ), .62f ); Wheel( V( 1.15f, -.95f, .62f ), V( 0, 1, -.18f ), .62f ); Wheel( V( -1.15f, .98f, .5f ), V( 0, 1, -.2f ), .55f ); Wheel( V( 1.5f, 1.9f, .08f ), V( .05f, .06f, 1 ), .62f );
		Item( "cabinetb", V( -1.2f, -.15f, .84f ), 0, g, 1, null, true, Rotation.From( 0, 90, -16 ) ); Item( "bentwood_chair", V( -.3f, 0, .82f ), 0, g, 1, null, true, Rotation.From( 0, 30, -16 ) ); Item( "wooden_crate", V( .8f, -.1f, .82f ), 0, g, .8f, null, true, Rotation.From( 0, 10, -16 ) ); Item( "old_window", V( .3f, 1.2f, .02f ), 0, g, .6f, null, true, Rotation.From( 78, 60, 0 ) );
	} );
	// Graveyard: six from one summer, one of them still tended
	At( V( -27, 21, 0 ), 8, () =>
	{
		On( "old", () => { for ( int k = 0; k < 4; k++ ) At( default, k * 90, () => { float hx = k % 2 == 0 ? 6 : 4.5f, d = k % 2 == 0 ? 4.5f : 6; int n = (int)(hx * 2 / .24f); for ( int i = 0; i <= n; i++ ) { float x = -hx + i * hx * 2 / n; if ( k == 1 && MathF.Abs( x ) < .8f || Hash( i, k + 40 ) < .1f ) continue; Plank( V( x, -d, -.1f ), V( x + (Hash( i, k ) - .5f) * .06f, -d, .95f ), .08f, .02f, V( 0, 1, 0 ) ); } foreach ( float z in new[] { .3f, .75f } ) if ( k == 1 ) { Plank( V( -hx, -d + .03f, z ), V( -.8f, -d + .03f, z ), .04f, .07f ); Plank( V( .8f, -d + .03f, z ), V( hx, -d + .03f, z ), .04f, .07f ); } else Plank( V( -hx, -d + .03f, z ), V( hx, -d + .03f, z ), .04f, .07f ); } ); } );
		string[] names = { "A. TARN", "M. TARN", "OLD PERRIN", "J. COLE", "INFANT COLE", "R. HALE" };
		for ( int i = 0; i < 6; i++ )
		{
			float x = -4.2f + i % 3 * 3.2f, y = i < 3 ? 1.9f : -1.9f, tilt = (Hash( i, 50 ) - .5f) * .16f; On( i == 4 ? "soil" : "turf", () => Lathe( i == 4 ? DIRT : GRASS, V( x + .95f, y, -.1f ), Vector3.Up, new[] { (i == 4 ? .6f : .85f, 0f), (.5f, .24f), (0f, .3f) }, 12 ) );
			if ( i % 2 == 0 ) On( "old", () => { Plank( V( x, y, -.3f ), V( x + tilt, y + tilt * .5f, 1.05f ), .14f, .06f, V( 1, 0, 0 ) ); Plank( V( x + tilt * .7f + .04f, y - .36f, .74f ), V( x + tilt * .7f + .04f, y + .36f, .74f ), .05f, .2f ); } ); else On( "stone", () => At( V( x, y, 0 ), 90, () => Prism( ROCK2, -.3f, .3f, (-.07f, -.3f), (.07f, -.3f), (.07f + tilt * .3f, .8f), (-.05f + tilt * .3f, .86f) ) ) );
			if ( i is 0 or 3 or 5 ) Label( names[i] + "\n1951", V( x + tilt * .7f + (i % 2 == 0 ? .075f : .09f), y, i % 2 == 0 ? .74f : .55f ), 0, .07f, new Color( .14f, .12f, .1f ), g );
		}
		Item( "summer_flowers_02", V( 3f, 1.9f, .1f ), 0, g, .7f, null, false ); Item( "watering_can", V( 3.4f, 2.6f, 0 ), 40, g ); Weeds( g, (-5.2f, -3.4f), (-2, -3.7f), (4.8f, 3.6f), (0, 0), (-5.3f, 3) );
	} );
	// Orchard gone wild: the rows can still be read
	for ( int i = 0; i < 4; i++ ) for ( int j = 0; j < 3; j++ ) { if ( (i, j) is (2, 1) or (0, 2) ) continue; float x = 14 + i * 6.6f, y = -28 + j * 6.8f; Item( j == 1 ? "weed_tree_large" : "oak_tree_3", V( x + Hash( i, j ) * .8f, y + Hash( j, i ) * .8f, GL( x, y ) - .05f ), Hash( i, j + 9 ) * 360, g, .42f + Hash( i, j + 3 ) * .13f ); Item( "tallgrass_b", V( x + 1.4f, y + 1, GL( x + 1.4f, y + 1 ) ), i * 80, g, .8f, null, false ); }
	Item( "ladder", V( 14.9f, -20.6f, 0 ), 0, g, 1.3f, null, true, Rotation.From( -18, 40, 0 ) ); On( "old", () => Pole( V( 27.2f, -21.2f, -.1f ), V( 27.2f, -21.2f, .32f ), .17f, .16f, 10 ) ); Item( "wooden_crate_01", V( 15.9f, -20f, 0 ), 30, g );
	Weeds( g, (17, -24), (24, -30), (31, -16), (20, -14), (36, -26), (-14, 20), (-12, 6), (14, 36), (0, 38) );
	Commit( g );
}

// ======================================================================= 3. High Bowl airstrip (430,290), level 97.4
if ( Do( "strip" ) )
{
	var g = Area( "High Bowl airstrip" ); Frame( V( 430, 290, 97.4f ) );
	Patch( "turf", GRASS, -46, 48, -38, -18, ( x, y ) => MathF.Min( MathF.Min( x + 43.5f, 45 - x ), 7.2f - MathF.Abs( y + 28 ) ) + .8f, .04f ); Patch( "ground", GRAVEL, 10, 42, -22, 0, ( x, y ) => MathF.Min( MathF.Min( x - 15, 35 - x ), MathF.Min( y + 21, -1.4f - y ) ), .05f );
	On( "pale", () => { for ( int i = 0; i < 10; i++ ) foreach ( float y in new[] { -35.4f, -20.6f } ) { float x = -42 + i * 9.5f; if ( y > -21 && x > 13 && x < 36 || MathF.Abs( x + 17 ) < 4 ) continue; Lathe( GLOSS, V( x, y, GL( x, y ) - .08f ), Vector3.Up, new[] { (.34f, 0f), (.3f, .2f), (.12f, .3f), (0f, .31f) }, 7 ); } foreach ( float x in new[] { -41f, 42.5f } ) for ( int k = 0; k < 4; k++ ) Box( GLOSS, V( x - .9f, -32.5f + k * 2.6f, .02f ), V( x + .9f, -31.7f + k * 2.6f, .1f ) ); } );
	// Improvised flare path: cut-down cans, one tipped over
	for ( int i = 0; i < 9; i++ ) { float x = -36 + i * 9.5f; if ( MathF.Abs( x + 17 ) < 4 ) continue; On( "drum", () => Lathe( FLAKED, V( x, -33.6f, GL( x, -33.6f ) + .02f ), i == 6 ? V( 1, .3f, .1f ) : Vector3.Up, new[] { (0f, 0f), (.15f, 0f), (.15f, .3f), (.13f, .3f), (.13f, .06f), (0f, .06f) }, 10 ) ); }
	On( "dark", () => { foreach ( float o in new[] { -1.1f, 1.1f } ) for ( int i = 0; i < 14; i++ ) { Vector3 P( float t ) { float x = -6 + t * 29, y = -28 + o + MathF.Pow( MathF.Max( 0, t - .45f ) / .55f, 2 ) * 21; return V( x, y, GL( x, y ) + .075f ); } var a = P( i / 14f ); var b = P( (i + 1) / 14f ); if ( Hash( i, 61 ) < .15f ) continue; var s = Vector3.Cross( (b - a).Normal, Vector3.Up ) * .09f; Quad( RUBBER, a + s, b + s, b - s, a - s ); } } );
	// Arched hangar, 18 m wide and 14 m deep, open to the strip
	At( V( 25, 6, 0 ), 0, () =>
	{
		const float R = 9f, HT = 6.8f, Y0 = -7, Y1 = 7, F = .1f; const int NA = 18; Vector3 A( float t, float y, float o = 0 ) => V( MathF.Cos( t ) * (R + o), y, .3f + MathF.Sin( t ) * (HT + o) ); float Top( float x ) => .3f + HT * MathF.Sqrt( MathF.Max( 0, 1 - x * x / (R * R) ) );
		On( "concrete", () => { Box( SLAB, V( -9.4f, Y0 - .2f, -.5f ), V( 9.4f, Y1 + .3f, F ) ); Prism( SLAB, -7, 7, (Y0 - .2f, F), (Y0 - .2f, -.3f), (Y0 - 2.4f, -.3f), (Y0 - 2.4f, .03f) ); foreach ( int s in new[] { -1, 1 } ) Box( ROUGH, V( s * 9 - .22f, Y0, F ), V( s * 9 + .22f, Y1, .42f ) ); } );
		for ( int i = 0; i < NA; i++ )
		{
			float t0 = MathF.PI * i / NA, t1 = MathF.PI * (i + 1) / NA; var o = A( t0, 0 ); var v = A( t1, 0 ) - o; float l = v.Length; v = v.Normal;
			On( i % 5 == 2 ? "cladding" : "roof", () => { if ( i is 11 ) { Ribbed( FLAKED, o, V( 0, 1, 0 ), v, Y0 - .15f, 2.6f, _ => 0, _ => l + .02f, .5f, .05f ); Ribbed( FLAKED, o, V( 0, 1, 0 ), v, 4.2f, Y1 + .15f, _ => 0, _ => l + .02f, .5f, .05f ); } else Ribbed( FLAKED, o, V( 0, 1, 0 ), v, Y0 - .15f, Y1 + .15f, _ => 0, _ => l + .02f, .5f, .05f ); } );
			On( "steel", () => { for ( int k = 0; k <= 6; k++ ) Bar( FLAKED, A( t0, Y0 + .1f + k * 2.3f, -.12f ), A( t1, Y0 + .1f + k * 2.3f, -.12f ), .08f, .16f ); if ( i % 3 == 0 && i > 0 ) Bar( FLAKED, A( t0, Y0, -.05f ), A( t0, Y1, -.05f ), .07f, .07f ); } );
		}
		On( "cladding", () =>
		{
			Ribbed( FLAKED, V( 0, Y1, 0 ), V( -1, 0, 0 ), Vector3.Up, -8.95f, -2, _ => F, x => Top( x ) ); Ribbed( FLAKED, V( 0, Y1, 0 ), V( -1, 0, 0 ), Vector3.Up, 2, 8.95f, _ => F, x => Top( x ) ); Ribbed( FLAKED, V( 0, Y1, 0 ), V( -1, 0, 0 ), Vector3.Up, -2, 2, _ => F, _ => 2.2f ); Ribbed( FLAKED, V( 0, Y1, 0 ), V( -1, 0, 0 ), Vector3.Up, -2, 2, _ => 3.8f, x => Top( x ) );
			Ribbed( FLAKED, V( 0, Y0, 0 ), V( 1, 0, 0 ), Vector3.Up, -8.95f, -6.2f, _ => F, x => Top( x ) ); Ribbed( FLAKED, V( 0, Y0, 0 ), V( 1, 0, 0 ), Vector3.Up, 6.2f, 8.95f, _ => F, x => Top( x ) ); Ribbed( FLAKED, V( 0, Y0, 0 ), V( 1, 0, 0 ), Vector3.Up, -6.2f, 0, _ => 4.7f, x => Top( x ) ); Ribbed( FLAKED, V( 0, Y0, 0 ), V( 1, 0, 0 ), Vector3.Up, 0, 6.2f, _ => 4.7f, x => Top( x ) );
		} );
		Window( V( 2, Y1, 0 ), V( -2, Y1, 0 ), 2.2f, 3.8f, 5 ); On( "steel", () => { Bar( FLAKED, V( -8, Y0 - .02f, 4.75f ), V( 8, Y0 - .02f, 4.75f ), .2f, .2f ); Bar( FLAKED, V( -8.9f, Y0 - .25f, 4.9f ), V( 8.9f, Y0 - .25f, 4.9f ), .08f, .12f ); foreach ( int s in new[] { -1, 1 } ) { Bar( FLAKED, V( s * 6.2f, Y0 + .05f, F ), V( s * 6.2f, Y0 + .05f, 4.7f ), .16f, .2f ); foreach ( float x in new[] { 2.1f, 5f } ) Bar( FLAKED, V( s * x, Y1 - .1f, F ), V( s * x, Y1 - .1f, Top( x ) ), .12f, .12f ); } } );
		void Slide( Vector3 at, Rotation r, float w ) { On( "olive", () => { Vector3 Q( float x, float y, float z ) => at + r * V( x, y, z ); foreach ( float x in new[] { .05f, w / 2, w - .05f } ) Bar( FLAKED, Q( x, .06f, 0 ), Q( x, .06f, 4.6f ), .09f, .06f ); foreach ( float z in new[] { .06f, 2.3f, 4.54f } ) Bar( FLAKED, Q( 0, .06f, z ), Q( w, .06f, z ), .06f, .1f ); Ribbed( FLAKED, Q( 0, 0, 0 ), r * V( 1, 0, 0 ), r * Vector3.Up, 0, w, _ => 0, _ => 4.6f ); } ); }
		Slide( V( -8.9f, Y0 - .28f, F + .02f ), Rotation.Identity, 3.1f ); Slide( V( 5.8f, Y0 - .3f, F + .02f ), Rotation.Identity, 3.1f ); Label( "HIGH BOWL AERO CLUB", V( 0, Y0 - .1f, 5.75f ), -90, .62f, new Color( .85f, .80f, .66f, .75f ), g, 900 );
		foreach ( float x in new[] { -4f, 4f } ) Hang( V( x, 0, Top( x ) - .1f ), 1f, 11, warm * 1.4f, g ); Item( "butcher_desk_01", V( -7.4f, 5.9f, F ), 90, g ); Item( "toolchest", V( -6.1f, 6.3f, F ), -90, g ); Item( "tyre_with_rim", V( 7.7f, 6.2f, F + .33f ), 80, g ); Item( "ladder", V( -8.1f, 3f, F ), 0, g, 1.4f, null, true, Rotation.From( 12, 180, 0 ) );
	} );
	// Club hut, stayed against the wind, with two cups and a log that stops
	Frame( V( 430 + 41.2f, 290 + 1.5f, 97.4f ), -90 );
	{
		const float f = .32f; Timber( 5.4f, 3.8f, f, 2.75f, .42f, "blue", .04f, "tin", "roofgreen", null, new[] { (-1.9f, -.8f, f, f + 2.42f), (.4f, 1.9f, 1.2f, 2.2f) }, new[] { (-.7f, .7f, 1.2f, 2.2f) }, null, null, .3f ); Panes( .4f, 1.9f, -1.9f, 1.2f, 2.2f, true ); PaneE( 2.7f, -.7f, .7f, 1.2f, 2.2f, true, true ); DoorX( "wooden_door_01c", -1.9f, -.8f, -1.86f, f, 100, new Color( .55f, .3f, .22f ), g, "timber", .12f ); StepTo( -2, -.7f, -2.6f, -1.96f, .16f );
		Item( "wooden_table_02", V( 1.3f, .2f, f ), 90, g ); Item( "bentwood_chair", V( 1.1f, -.65f, f ), 90, g ); Item( "bentwood_chair_damaged", V( -.4f, 1.3f, f ), 30, g ); Item( "books_02", V( 1.5f, .1f, f + .96f ), 0, g, 1, null, false, Rotation.From( 0, 95, 90 ) ); Lantern( V( .9f, .35f, f + .94f ), g, 5, 1.1f ); Item( "upholstered_armchair", V( -2.05f, 1.15f, f ), -45, g );
		On( "linen", () => Box( CLOTH, V( -.6f, 1.78f, 1.35f ), V( .6f, 1.8f, 2.15f ) ) ); Label( "4:14  IN. NO LIGHTS, NO NAME.\nWE ROLLED HIS FUEL\nTO THE WEST TREES.", V( 0, 1.77f, 1.76f ), -90, .07f, new Color( .14f, .12f, .2f ), g, 500 );
		On( "wire", () => { foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { if ( b < 0 && a < 0 ) continue; Tube( PAINTED, V( a * 2.7f, b * 1.9f, 2.9f ), V( a * 3.9f, b * 3f, .02f ), .012f, 4, false ); } } ); Weeds( g, (2.9f, -2.4f), (-2.9f, 1), (0, 2.3f) ); Commit( g );
	}
	Frame( V( 430, 290, 97.4f ) );
	// Windsock, drums and hand pump, and the hidden cache in the west pocket
	On( "pale", () => { Tube( PAINTED, V( -33, -14, -.3f ), V( -33, -14, 6.2f ), .055f, 10 ); } ); On( "steel", () => { Lathe( PAINTED, V( -32.9f, -14, 6.1f ), V( 1, .25f, -.12f ), new[] { (.42f, 0f), (.44f, 0f), (.44f, .03f), (.42f, .03f) }, 16 ); Tube( PAINTED, V( -33, -14, 5.7f ), V( -32.85f, -13.96f, 5.7f ), .02f, 6 ); } );
	{ var p = V( -32.88f, -14, 6.08f ); var d = V( 1, .25f, -.12f ).Normal; for ( int i = 0; i < 5; i++ ) { float r0 = .42f - i * .055f, r1 = r0 - .055f; var a = p; var n = (d + Vector3.Down * i * .14f).Normal; On( i % 2 == 0 ? "orange" : "pale", () => { Lathe( CLOTH, a, n, new[] { (r0, 0f), (r1, .55f) }, 14 ); Lathe( CLOTH, a, n, new[] { (r0 - .01f, 0f), (r1 - .01f, .55f) }, 14, true ); } ); p += n * .54f; } }
	Drums( "drumblue", (38.2f, -14.4f, .02f), (38.9f, -14.1f, .02f), (38.5f, -13.6f, .02f) ); Drums( "drum", (39.4f, -13.4f, .02f) ); On( "drum", () => Drum( V( 36.6f, -15.4f, .31f ), V( 1, .4f, 0 ) ) ); On( "red", () => { Tube( PAINTED, V( 38.2f, -14.4f, .9f ), V( 38.2f, -14.4f, 1.35f ), .04f, 8 ); Tube( PAINTED, V( 38.2f, -14.4f, 1.3f ), V( 38.55f, -14.55f, 1.1f ), .025f, 7 ); } );
	At( V( -37, 28, 0 ), 25, () =>
	{
		for ( int i = 0; i < 9; i++ ) { int q = i; On( "drumblue", () => Drum( V( -1.2f + q % 3 * .64f, -.7f + q / 3 * .64f, .02f ), Vector3.Up ) ); } On( "olive", () => { Quad( CLOTH, V( -1.7f, -1.2f, .1f ), V( .6f, -1.1f, .93f ), V( .5f, .1f, .95f ), V( -1.75f, .1f, .5f ) ); Quad( CLOTH, V( -1.75f, .1f, .5f ), V( .5f, .1f, .95f ), V( .6f, -1.1f, .93f ), V( -1.7f, -1.2f, .1f ) ); } );
		Item( "wooden_crate", V( 1.6f, .4f, 0 ), 14, g ); Item( "wooden_crate", V( 1.55f, -.6f, 0 ), -8, g ); Item( "petrol_can_01", V( 1.6f, .4f, .82f ), 40, g ); Item( "lantern", V( 1.5f, -.6f, .82f ), 0, g, 1, null, false ); On( "bark", () => { for ( int i = 0; i < 8; i++ ) { float a = i * .785f; Pole( V( 3.9f + MathF.Cos( a ) * .1f, 1.6f + MathF.Sin( a ) * .1f, .22f ), V( 3.9f + MathF.Cos( a ) * .6f, 1.6f + MathF.Sin( a ) * .6f, .04f ), .05f, -1, 6 ); } } );
	} );
	Weeds( g, (15, 0), (35.5f, 4), (35, 12), (14.6f, 11), (-31, -13), (-40, 30), (-34, 31), (40, -12), (30, 14), (-29, 24) );
	Commit( g );
}
// NEXT-SITE
return new { faceTotal, lampCount, doorCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
