// Hidden Places: radar station, hill hamlet, airstrip, homestead, Eagle lodge, scrapyard and three small finds.
// Run from tools: python sb.py cs lib.cs secrets.cs      Metres, X east, Y north, Z up.
// ONLY = "" rebuilds everything; a comma list such as "radar,strip" rebuilds just those areas.
string ONLY = "";
const string ROUGH = "materials/sbox/wall/concrete_rough_a.vmat", SLAB = "floor_concrete_a", STUCCO = "plastere", PAINTED = "metal_painted_c", FLAKED = "metal_painted_c_rust", RUST = "materials/sbox/trimsheets/metal/rust_trim.vmat",
	WOOD = "materials/sbox/floor/wooden_flooring_c_dirty.vmat", GLASS = "materials/sbox/glass/glass_a.vmat", FROST = "glass_dotted_a", RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", GRAVEL = "floor_gravel_sand_a", LITTER = "materials/ironvale_palms/bed_litter.vmat", ROCK = "cliff_rock_c", ROCK2 = "floor_rock_a",
	LIGHT = "materials/sbox/fx/light_100.vmat", BLOCKS = "materials/sbox/wall/block_c.vmat", TIMB = "wood_trim_02", WD = "wood_trim_weathered_blend_01", GLOSS = "materials/sbox/wall/concrete_painted_a.vmat", DIRT = "floor_dirt_a", GRASS = "floor_grass_a", SLATE = "roof_tile_a", CLOTH = "plasterbark", TAR = "materials/sbox/roof/roof_bitumen_panels.vmat";
await Mats( LITTER, ROUGH, SLAB, STUCCO, PAINTED, FLAKED, RUST, WOOD, GLASS, FROST, RUBBER, GRAVEL, ROCK, ROCK2, LIGHT, BLOCKS, TIMB, WD, GLOSS, DIRT, GRASS, SLATE, CLOTH, TAR );
const string SB = "models/sbox/";
await Models( "scrap_ball scrap_block models/ironvale_kit/wreck_saloon.vmdl models/ironvale_kit/wreck_saloon_crushed.vmdl models/ironvale_kit/wreck_saloon_shell.vmdl models/ironvale_kit/wreck_estate.vmdl models/ironvale_kit/wreck_hatch.vmdl models/ironvale_kit/wreck_hatch_shell.vmdl models/ironvale_kit/wreck_van.vmdl models/ironvale_kit/wreck_pickup.vmdl models/ironvale_kit/car_saloon_unplated.vmdl models/ironvale_kit/truck_tipper.vmdl models/ironvale_kit/trailer_low.vmdl old_window wooden_door_01a wooden_door_01c metaldoor02a metaldoor03a metaldoor04a wooden_desk_01 cabinet_a3 cabinetb wardrobe01 dirt_mound_a dirt_mound_b weed_tree_large weed_tree_small water_drum_01 plywood_stack wooden_crate wooden_crate_01 wooden_crate_02 pendant_light old_cooker old_bench tablerounda rake01 lantern tallgrass_a tallgrass_b budleja bulkhead_light woodaxe toolchest ibc_water_tank skip dangersign01 electricalindustrialpanel1 electricalmeter pipe_stack debris_wood_01 fridge largesaucepan bench_table_01 oak_tree_3 summer_flowers_02 modern_shelving_a6 electricenclosureoldbasket butcher_desk_01"
	+ string.Concat( "home/wooden_chair/wooden_chair home/bentwood_chair/bentwood_chair_damaged home/bentwood_chair/bentwood_chair home/metal_bed_frame_02/metal_bed_frame_02 home/single_mattress/single_mattress home/tv/tv home/wooden_table_01/wooden_table_01 home/wooden_table_02/wooden_table_02 home/wooden_table_03/wooden_table_03 home/metal_chair/metal_chair home/upholstered_armchair/upholstered_armchair home/sofa/sofa industrial/lockers/locker_group_01 industrial/industrial_strip_light/industrial_strip_light industrial/petrol_can/petrol_can_01 industrial/gas_cylinder_tall/gas_cylinder_tall office/office_chair/office_chair street/book_01/books_01 street/book_01/books_02 street/chain_link_fence_panel_01/chain_link_fence_panel_01 street/chain_link_fence_panel_03/chain_link_fence_panel_03 street/concrete_barrier/concrete_barrier street/street_signs/sign_no_entry vehicles/wheels/car_tyre/tyre vehicles/wheels/car_tyre/tyre_with_rim vehicles/car_seat/car_seat warehouse/oil_drums/oil_drum_a warehouse/wooden_pallet/pallet warehouse/shipping_container/shipping_container_open cemetery/watering_can/watering_can home/plastic_bucket/plastic_bucket_a_open home/clock_01/clock_01 bathroom/sink/sink_02 bathroom/toilet/toilet_01 kitchen/kitchen_shelving/kitchen_shelving_01 pickups/healthkit/healthkit home/picture_frame_01/picture_frame_01"
		.Split( ' ' ).Select( s => $" {SB}{s}.vmdl" ) ) );
string S( string n ) => modelCache.Keys.First( k => k.EndsWith( "/" + n + ".vmdl" ) );
repeat[ROUGH] = 3.2f; repeat[SLAB] = 3.2f; repeat[RUBBER] = 6; repeat[ROCK] = 4.5f; repeat[ROCK2] = 2.2f; repeat[WOOD] = 2.4f; repeat[RUST] = 3.2f; repeat[PAINTED] = 3.2f; repeat[FLAKED] = 3.2f; repeat[GRAVEL] = 3.4f; repeat[CLOTH] = 2.5f;
int lampCount = 0, doorCount = 0; bool Do( string k ) => ONLY == "" || ONLY.Split( ',' ).Contains( k );
var root = ONLY == "" ? null : scene.Children.FirstOrDefault( g => g.Name == "Hidden Places" ); root ??= Root( "Hidden Places" );
GameObject here = null; string onNow = "";
GameObject Area( string n ) { foreach ( var o in root.Children.Where( c => c.Name == n ).ToArray() ) o.DestroyImmediate(); var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); here = g; return g; }
Vector3 V( float x, float y, float z ) => new( x, y, z );
float Yw( float x, float y ) => MathF.Atan2( y, x ) * 57.29578f;

// ---- Finishes: every face goes into a named finish, then Commit() places the area and merges one mesh per finish.
var finish = new Dictionary<string, (Color c, bool solid, float smooth, bool shadow)>
{
	["plain"] = (Color.White, true, 0, true), ["concrete"] = (new( .72f, .72f, .68f ), true, 0, true), ["pale"] = (new( .90f, .88f, .82f ), true, 0, true), ["mint"] = (new( .72f, .80f, .70f ), true, 0, true), ["cream"] = (new( .90f, .83f, .68f ), true, 0, true),
	["olive"] = (new( .34f, .37f, .27f ), true, 0, true), ["grey"] = (new( .50f, .54f, .53f ), true, 0, true), ["steel"] = (new( .34f, .37f, .37f ), true, 0, true), ["dark"] = (new( .12f, .12f, .13f ), true, 0, true), ["red"] = (new( .60f, .19f, .13f ), true, 0, true), ["yellow"] = (new( .80f, .58f, .14f ), true, 0, true), ["blue"] = (new( .22f, .32f, .42f ), true, 0, true), ["orange"] = (new( .86f, .36f, .10f ), true, 40, true),
	["cladding"] = (new( .70f, .62f, .54f ), true, 0, false), ["curtain"] = (new( .42f, .30f, .24f ), false, 0, true), ["roof"] = (new( .56f, .37f, .27f ), true, 0, false), ["roofgreen"] = (new( .40f, .50f, .42f ), true, 0, false), ["slate"] = (Color.White, true, 0, true),
	["timber"] = (new( .66f, .58f, .50f ), true, 0, true), ["old"] = (new( .62f, .59f, .55f ), true, 0, true), ["brown"] = (new( .52f, .40f, .31f ), true, 0, true), ["floor"] = (new( .80f, .72f, .64f ), true, 0, true), ["bark"] = (new( .40f, .33f, .28f ), true, 45, true), ["linen"] = (new( .86f, .82f, .72f ), true, 45, true),
	["litter"] = (new( .70f, .92f, 1.2f ), false, 0, false), ["litterT"] = (new( .47f, .68f, .36f ), false, 0, false), ["ground"] = (new( .56f, .50f, .43f ), true, 40, false), ["soil"] = (new( .60f, .52f, .44f ), true, 40, false), ["turf"] = (new( .60f, .60f, .40f ), true, 45, true), ["mark"] = (new( .80f, .78f, .70f ), false, 0, false), ["stone"] = (new( 1.3f, 1.26f, 1.18f ), true, 0, true), ["mortar"] = (new( .66f, .64f, .60f ), true, 0, true),
	["caster"] = (Color.White, false, 0, true), ["glass"] = (Color.White, true, 0, false), ["wire"] = (new( .07f, .07f, .07f ), false, 0, false), ["skid"] = (new( .30f, .32f, .36f ), false, 0, false), ["worn"] = (new( .98f, 1f, .92f ), false, 0, false), ["round"] = (new( .62f, .62f, .58f ), true, 45, true), ["silver"] = (new( .82f, .84f, .84f ), true, 45, true), ["drum"] = (new( .52f, .20f, .13f ), true, 45, true), ["drumblue"] = (new( .24f, .34f, .42f ), true, 45, true), ["tyre"] = (new( .30f, .29f, .28f ), true, 50, true),
	["lit"] = (new( 1f, .93f, .8f ), false, 0, false), ["scope"] = (new( .10f, .55f, .22f ), false, 0, false), ["cell"] = (new( .07f, .10f, .20f ), true, 0, true), ["leafy"] = (new( .42f, .52f, .30f ), false, 0, true)
};
var bins = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
var groundPlates = new List<(Func<float, float, float> edge, float cut, Func<float, float, float> z)>(); var rimJobs = new List<Action>(); var rimStops = new List<(float x0, float x1, float y0, float y1)>();   // see Patch
Vector3 origin = default, nestAt = default; float heading = 0, nestYaw = 0;
Vector3 N( Vector3 v ) => nestAt + Rotation.FromYaw( nestYaw ) * v;
Vector3 WF( Vector3 v ) => origin + Rotation.FromYaw( heading ) * v;
Vector3 W( Vector3 v ) => WF( N( v ) );
void Frame( Vector3 o, float yaw = 0 ) { origin = o; heading = yaw; nestAt = default; nestYaw = 0; }
// Build something in its own small frame inside the current one.
int onDepth = 0;
void At( Vector3 p, float yaw, Action build ) { if ( onDepth > 0 ) { int k = faces.Count; build(); var r = Rotation.FromYaw( yaw ); for ( ; k < faces.Count; k++ ) faces[k] = (faces[k].m, faces[k].p.Select( q => p + r * q ).ToArray(), faces[k].uv); return; } var (a, y) = (nestAt, nestYaw); nestAt = N( p ); nestYaw = y + yaw; build(); (nestAt, nestYaw) = (a, y); }
void On( string f, Action build ) { onNow = f; var keep = faces.ToList(); faces.Clear(); onDepth++; build(); onDepth--; if ( !bins.TryGetValue( f, out var l ) ) bins[f] = l = new(); l.AddRange( faces.Select( q => (q.m, q.p.Select( N ).ToArray(), q.uv) ) ); faces.Clear(); faces.AddRange( keep ); }
void Commit( GameObject parent )
{
	foreach ( var job in rimJobs ) job(); rimJobs.Clear(); groundPlates.Clear(); rimStops.Clear();
	foreach ( var (f, l) in bins ) for ( int k = 0; k < l.Count; k += 5000 )
	{
		cancellationToken.ThrowIfCancellationRequested();
		faces.AddRange( l.Skip( k ).Take( 5000 ).Select( q => (q.m, q.p.Select( WF ).ToArray(), q.uv) ) );
		var s = finish[f]; var mc = Flush( f, parent, s.solid, s.smooth, s.c, s.shadow ); if ( f == "caster" ) mc.RenderType = ModelRenderer.ShadowRenderType.ShadowsOnly;
	}
	bins.Clear();
}
GameObject Item( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Color? tint = null, bool solid = true, Rotation? local = null )
	=> Put( modelCache.ContainsKey( id ) ? id : S( id ), W( id is "upholstered_armchair" ? at - V( 0, 0, .039f ) : at ), 0, parent, scale, Rotation.FromYaw( heading + nestYaw ) * (local ?? Rotation.FromYaw( yaw )), solid, tint );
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
// kit models in the current frame; their front looks along -y at yaw 0. The first version of a model is its default and is written without a name
GameObject Kit( string choices, Vector3 at, float yaw = 0, float near = 12, bool solid = true ) => KitAny( choices, W( at ), heading + nestYaw + yaw, here, near, solid );
GameObject KitT( string id, Vector3 at, Rotation turn, string version = null, float scale = 1 ) => KitPut( id, W( at ), 0, here, version, scale, Rotation.FromYaw( heading + nestYaw ) * turn );
Rotation Along( Vector3 axis ) => Rotation.LookAt( MathF.Abs( axis.Normal.z ) > .9f ? Vector3.Forward : Vector3.Up, axis );   // model whose +z runs along axis
void Drum( Vector3 b, Vector3 axis )
{	// oil drums: the finish of the surrounding On() picks the colour, blue or plain
	bool blue = onNow == "drumblue"; if ( axis.Normal.z > .95f ) Kit( blue ? "drum_steel:sky drum_steel:navy drum_dented:sky" : "drum_steel drum_dented drum_steel:red drum_steel:green", b, Hash( (int)(b.x * 7), (int)(b.y * 7) ) * 360, 6 ); else KitT( "drum_dented", b, Along( axis ), blue ? "sky" : null );
}
void Tyre( Vector3 c, Vector3 axis, float r = .37f, float w = .23f ) => KitT( "tyre_old", c - axis.Normal * (.105f * r / .345f), Along( axis ) * Rotation.FromYaw( Hash( (int)(c.x * 9), (int)(c.z * 9) ) * 360 ), Hash( (int)(c.y * 9), 4 ) < .4f ? "dusty" : null, r / .345f );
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
// Pole ladder leaning from foot to top.
void LeanLadder( Vector3 foot, Vector3 top ) { var s = Vector3.Cross( (top - foot).WithZ( 0 ).Normal, Vector3.Up ).Normal; On( "old", () => { foreach ( int q in new[] { -1, 1 } ) Plank( foot + s * q * .24f, top + s * q * .19f, .045f, .07f ); int n = (int)((top - foot).Length / .3f); for ( int i = 1; i < n; i++ ) { var p = foot + (top - foot) * (i / (float)n); float w = .24f - .05f * i / n; Pole( p - s * w, p + s * w, .018f, -1, 6 ); } } ); }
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
	var go = Item( id, hinge, closedYaw + open, g, k, tint ); go.WorldScale = new Vector3( .87f, k, .87f ); if ( open == 0 ) return; foreach ( var c in go.Components.GetAll<ModelCollider>() ) c.Static = false;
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
// Ground surfaces draped on the terrain. Each Patch notes its shape here; Commit then lays the rims, clear of every plate of the area. rimStops: rectangles (frame metres) of solid floors where loose grit ends.
void Patch( string fin, string m, float x0, float x1, float y0, float y1, Func<float, float, float> edge, float lift = .05f, float c = 1.25f )
{
	float E( float x, float y ) => edge( x, y ) + (Noise( x / 5 + 31, y / 5 + 17 ) - .5f) * 2.4f + (Noise( x / 1.9f, y / 1.9f ) - .5f) * .8f; float Z( float x, float y, float e ) { var w = W( V( x, y, 0 ) ); float top = Ground( w.x, w.y ), low = top; foreach ( var (a, b) in new[] { (.7f, 0f), (-.7f, 0f), (0f, .7f), (0f, -.7f), (.9f, .9f), (-.9f, .9f), (.9f, -.9f), (-.9f, -.9f) } ) { float q = Ground( w.x + a, w.y + b ); top = MathF.Max( top, q ); low = MathF.Min( low, q ); } return low - origin.z - .14f + (top - low + .14f + lift) * Smooth( -1.2f, 1.2f, e ); }
	int nx = (int)MathF.Ceiling( (x1 - x0) / c - .001f ), ny = (int)MathF.Ceiling( (y1 - y0) / c - .001f ); var es = new float[nx + 1, ny + 1]; var zs = new float[nx + 1, ny + 1];
	for ( int i = 0; i <= nx; i++ ) for ( int j = 0; j <= ny; j++ ) { es[i, j] = E( x0 + i * c, y0 + j * c ); zs[i, j] = Z( x0 + i * c, y0 + j * c, es[i, j] ); }
	bool Laid( int i, int j ) => i >= 0 && j >= 0 && i < nx && j < ny && !(es[i, j] < -2 && es[i + 1, j] < -2 && es[i, j + 1] < -2 && es[i + 1, j + 1] < -2);
	On( fin, () => { for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) { if ( !Laid( i, j ) ) continue; float x = x0 + i * c, y = y0 + j * c; Quad( m, V( x, y, zs[i, j] ), V( x + c, y, zs[i + 1, j] ), V( x + c, y + c, zs[i + 1, j + 1] ), V( x, y + c, zs[i, j + 1] ) ); } } );
	// height of the drawn plate, whichever way its squares are split
	float Plate( float x, float y )
	{
		int i = (int)MathF.Floor( (x - x0) / c ), j = (int)MathF.Floor( (y - y0) / c ); if ( !Laid( i, j ) ) return -99; float u = (x - x0) / c - i, v = (y - y0) / c - j, p = zs[i, j], q = zs[i + 1, j], r = zs[i + 1, j + 1], s = zs[i, j + 1];
		return MathF.Max( v <= u ? p + (q - p) * u + (r - q) * v : p + (r - s) * u + (s - p) * v, u + v <= 1 ? p + (q - p) * u + (s - p) * v : r + (s - r) * (1 - u) + (q - r) * (1 - v) );
	}
	float cut = -1.2f; while ( cut < 1.2f && (.14f + lift) * Smooth( -1.2f, 1.2f, cut ) < .14f ) cut += .02f;   // here the plate comes out of the ground
	int me = groundPlates.Count; groundPlates.Add( (E, cut, Plate) );
	// the rim fades out in loose grit on both sides of that line
	rimJobs.Add( () => { foreach ( var line in Contours( x0 - 1, x1 + 1, y0 - 1, y1 + 1, E, cut ) ) Ribbon( fin == "turf" ? "litterT" : "litter", line, true, new[] { (1.5f, 0f), (.8f, .36f), (.25f, .74f), (-.1f, .86f), (-.5f, .7f), (-1f, .34f), (-1.6f, 0f) }, ( x, y ) => GroundTop( x, y, .6f ) + .035f + me * .008f,
		( x, y ) => rimStops.Any( q => x > q.x0 && x < q.x1 && y > q.y0 && y < q.y1 ) || groundPlates.Skip( me + 1 ).Any( q => q.edge( x, y ) > q.cut + 1 ) ); } );
}
// Highest of the ground (looked at up to "reach" around, because the drawn terrain is coarser than the measured one) and the plates laid so far, in frame metres.
float GroundTop( float x, float y, float reach )
{
	var w = W( V( x, y, 0 ) ); float top = Ground( w.x, w.y ); if ( reach > 0 ) foreach ( var (a, b) in new[] { (reach, 0f), (-reach, 0f), (0f, reach), (0f, -reach) } ) top = MathF.Max( top, Ground( w.x + a, w.y + b ) );
	top -= origin.z; foreach ( var q in groundPlates ) top = MathF.Max( top, q.z( x, y ) ); return top;
}
// Closed lines where f passes "level", the higher side on the left, evenly spaced and rounded off.
List<List<Vector2>> Contours( float x0, float x1, float y0, float y1, Func<float, float, float> f, float level )
{
	const float s = .5f; int nx = (int)MathF.Ceiling( (x1 - x0) / s ), ny = (int)MathF.Ceiling( (y1 - y0) / s ); var e = new float[nx + 1, ny + 1]; for ( int i = 0; i <= nx; i++ ) for ( int j = 0; j <= ny; j++ ) e[i, j] = f( x0 + i * s, y0 + j * s ) - level;
	var next = new Dictionary<(int i, int j, int d), (int i, int j, int d)>(); var found = new List<List<Vector2>>();
	for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ )
	{
		var q = new[] { e[i, j], e[i + 1, j], e[i + 1, j + 1], e[i, j + 1] }; var side = new (int i, int j, int d)[] { (i, j, 0), (i + 1, j, 1), (i, j + 1, 0), (i, j, 1) };
		for ( int a = 0; a < 4; a++ ) if ( q[a] > 0 && q[(a + 1) % 4] <= 0 ) for ( int b = 1; b < 4; b++ ) { int g = (a + b) % 4; if ( q[g] <= 0 && q[(g + 1) % 4] > 0 ) { next[side[a]] = side[g]; break; } }
	}
	Vector2 At2( (int i, int j, int d) k ) { float a = e[k.i, k.j], b = k.d == 0 ? e[k.i + 1, k.j] : e[k.i, k.j + 1], t = a / (a - b); return new Vector2( x0 + (k.i + (k.d == 0 ? t : 0)) * s, y0 + (k.j + (k.d == 1 ? t : 0)) * s ); }
	while ( next.Count > 0 )
	{
		cancellationToken.ThrowIfCancellationRequested(); var k = next.Keys.First(); var raw = new List<Vector2>(); while ( next.Remove( k, out var to ) ) { raw.Add( At2( k ) ); k = to; }
		float len = 0; for ( int i = 0; i < raw.Count; i++ ) len += (raw[(i + 1) % raw.Count] - raw[i]).Length; if ( len < 3 ) continue;
		int n = Math.Max( 8, (int)MathF.Round( len / .7f ) ); var l = new List<Vector2>(); float at = 0; int m = 0; for ( int i = 0; i < n; i++ ) { float want = len * i / n; while ( m < raw.Count - 1 && at + (raw[m + 1] - raw[m]).Length < want ) { at += (raw[m + 1] - raw[m]).Length; m++; } var d = raw[(m + 1) % raw.Count] - raw[m]; l.Add( raw[m] + d * Math.Clamp( (want - at) / MathF.Max( .0001f, d.Length ), 0, 1 ) ); }
		for ( int pass = 0; pass < 3; pass++ ) { var c = l.ToArray(); for ( int i = 0; i < n; i++ ) l[i] = (c[(i + n - 1) % n] + c[i] * 2 + c[(i + 1) % n]) / 4; } found.Add( l );
	}
	return found;
}
// Strip of loose grit or worn earth along a line. rows run from its right to its left side: (metres to the right, density 0 to 1). The texture follows the line, so that nothing is stretched into stripes.
void Ribbon( string fin, List<Vector2> l, bool closed, (float o, float v)[] rows, Func<float, float, float> z, Func<float, float, bool> skip )
{
	int n = l.Count, last = closed ? n : n - 1; var run = new float[last + 1]; for ( int i = 1; i <= last; i++ ) run[i] = run[i - 1] + (l[i % n] - l[i - 1]).Length; if ( run[last] < .1f ) return; float per = closed ? MathF.Max( 1, MathF.Round( run[last] / 2 ) ) / run[last] : .5f;
	var p = new Vector3[last + 1, rows.Length]; var t = new Vector2[last + 1, rows.Length];
	for ( int i = 0; i <= last; i++ )
	{
		var a = l[closed ? (i + n - 1) % n : Math.Max( i - 1, 0 )]; var b = l[closed ? (i + 1) % n : Math.Min( i + 1, n - 1 )]; var d = (b - a).Normal;
		for ( int r = 0; r < rows.Length; r++ ) { var q = l[i % n] + new Vector2( d.y, -d.x ) * rows[r].o; p[i, r] = V( q.x, q.y, z( q.x, q.y ) ); t[i, r] = new Vector2( run[i] * per, .04f + .9f * Math.Clamp( rows[r].v * (.88f + .24f * Noise( q.x / 5 + 60, q.y / 5 + 60 )), 0, 1 ) ); }
	}
	On( fin, () => { for ( int i = 0; i < last; i++ ) for ( int r = 0; r + 1 < rows.Length; r++ )
	{
		var c = new[] { (i, r), (i + 1, r), (i + 1, r + 1), (i, r + 1) };
		foreach ( var k in new[] { new[] { 0, 1, 2 }, new[] { 0, 2, 3 } } ) { var g = k.Select( q => p[c[q].Item1, c[q].Item2] ).ToArray(); if ( Vector3.Cross( g[1] - g[0], g[2] - g[0] ).z < .002f ) continue; var mid = (g[0] + g[1] + g[2]) / 3; if ( skip( mid.x, mid.y ) ) continue; Face( LITTER, g, k.Select( q => t[c[q].Item1, c[q].Item2] ).ToArray() ); }   // inside a tight bend the strip folds over: left out
	} } );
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
string hung = "light_caged light_dome:red";
void Hang( Vector3 ceiling, float drop, float r, Color c, GameObject g ) { HangAny( hung, W( ceiling ), drop + .45f, here, heading + nestYaw ); Light( ceiling - Vector3.Up * (drop + .4f), r, c, g ); }
// Vehicles of kit_wrecks.py, kit_cars.py and kit_plant.py, solid themselves. yaw: where the nose points. wrecks_set.cs, run after this script, puts them on the ground (tag "wreck") or on the car below ("wreckstack"). faded_sand is the default look.
void Wreck( string id, Vector3 at, float yaw, string version, GameObject g, Rotation? tilt = null, string tag = "wreck" ) { var o = KitPut( id, W( at ), 0, g, version == "faded_sand" ? null : version, 1, Rotation.FromYaw( heading + nestYaw + yaw ) * (tilt ?? Rotation.Identity) * Rotation.FromYaw( 90 ) ); o.Tags.Add( "parked" ); o.Tags.Add( tag ); }
void Weeds( GameObject g, params (float x, float y)[] at ) { int i = 0; foreach ( var (x, y) in at ) Item( (i++ % 3) switch { 0 => "tallgrass_a", 1 => "tallgrass_b", _ => "budleja" }, V( x, y, GL( x, y ) ), Hash( i, 9 ) * 360, g, .7f + Hash( i, 2 ) * .4f, null, false ); }
void Drums( string fin, params (float x, float y, float z)[] at ) => On( fin, () => { foreach ( var (x, y, z) in at ) Drum( V( x, y, z ), Vector3.Up ); } );
var warm = new Color( 1f, .80f, .56f ); var cold = new Color( .84f, .94f, 1f );

// Chain-link fence along a line; skip(i) leaves a panel out. Panels are 6.6 m or shorter.
void ChainFence( Vector3 a, Vector3 b, GameObject g, Func<int, bool> skip = null )
{
	var d = (b - a).WithZ( 0 ); int n = Math.Max( 1, (int)MathF.Round( d.Length / 6.55f ) ); float step = d.Length / n, yaw = Yw( d.x, d.y ) - 90; d = d.Normal;
	for ( int i = 0; i < n; i++ ) { if ( skip?.Invoke( i ) == true ) continue; var p = a + d * (i + .5f) * step; float z = MathF.Min( GL( p.x - d.x * step * .45f, p.y - d.y * step * .45f ), GL( p.x + d.x * step * .45f, p.y + d.y * step * .45f ) ); var go = Item( "chain_link_fence_panel_03", V( p.x, p.y, z - .04f ), yaw, g ); go.WorldScale = new Vector3( 1, step / 6.596f, 1 ); }
}
void Console( float x, float y, float yaw, bool alive, GameObject g ) => Kit( "panel_desk:olive", V( x, y, .2f ), yaw, .1f );
void Rack( float x, float y, float yaw, bool alive ) { Kit( "rack_radio", V( x, y, .2f ), yaw, .1f ); if ( alive ) At( V( x, y, .2f ), yaw, () => On( "scope", () => { for ( int k = 0; k < 3; k++ ) Disc( LIGHT, V( 0 + k * .07f, -.312f, 1.45f ), V( 0, -1, 0 ), .012f, 6 ); } ) ); }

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
	DoorX( "metaldoor02a", -3.9f, -2.8f, Y0 + .17f, F, 100, new Color( .42f, .46f, .36f ), g ); DoorX( "metaldoor04a", 1, 2.1f, 14.6f, F, -95, new Color( .5f, .55f, .45f ), g ); DoorX( "metaldoor04a", -4.2f, -3.1f, 16.6f, F, 95, new Color( .5f, .55f, .45f ), g ); DoorX( "metaldoor04a", 2.2f, 3.3f, 16.6f, F, 95, new Color( .5f, .55f, .45f ), g ); DoorY( "metaldoor02a", X1 + .3f, 15.05f, 16.15f, F, 174, new Color( .42f, .46f, .36f ), g );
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
	Item( "wooden_desk_01", V( 9.6f, 8.95f, F ), 90, g ); Item( "bentwood_chair", V( 9.4f, 9.8f, F ), -95, g ); Item( "books_01", V( 9.2f, 9f, F + .9f ), 0, g, 1, null, false, Rotation.From( 0, 40, 90 ) ); KitPut( "clock_facade", W( V( -.88f, 9.2f, 2.8f ) ), heading + nestYaw + 90, here, null, .3f ); for ( int i = 0; i < 3; i++ ) Rack( 11.5f, 9.4f + i * .75f, -90, i == 1 );
	On( "dark", () => { Tube( PAINTED, V( 9.9f, 8.8f, F + .87f ), V( 9.9f, 8.8f, F + .97f ), .045f, 10 ); Box( PAINTED, V( 10.05f, 8.75f, F + .865f ), V( 10.3f, 8.95f, F + .95f ) ); } );
	// Lobby: guard's counter and bench
	On( "brown", () => { Box( WOOD, V( -1.65f, 9.8f, F ), V( -1.1f, 12.2f, 1.2f ) ); Box( WOOD, V( -1.75f, 9.7f, 1.2f ), V( -1.09f, 12.3f, 1.25f ) ); } ); Item( "old_bench", V( -5.25f, 11f, F ), 0, g ); Item( "books_02", V( -1.4f, 11.3f, 1.28f ), 0, g, 1, null, false, Rotation.From( 0, 70, 90 ) );
	// Generator room: diesel set on its bed, fuel day tank, exhaust through the wall, switchgear
	On( "concrete", () => Box( ROUGH, V( -3.6f, 19.6f, F ), V( -2.2f, 22.4f, F + .22f ) ) ); Kit( "generator_diesel", V( -2.9f, 21.0f, F + .22f ), 90 );
	On( "drum", () => { Tube( RUST, V( -2.9f, 20.44f, F + 1.66f ), V( -2.9f, 20.44f, 3.2f ), .05f, 10 ); Tube( RUST, V( -2.9f, 20.44f, 3.2f ), V( -6.5f, 20.44f, 3.2f ), .05f, 10 ); } );
	Kit( "tank_day:olive", V( -4.6f, 23.1f, F ), 0 ); for ( int i = 0; i < 3; i++ ) Kit( "panel_locker:olive", V( -.42f, 17.6f + i * .85f, F ), -90, .1f );
	Drums( "drumblue", (-5.3f, 17.05f, F), (-4.65f, 17.02f, F) ); Item( "toolchest", V( -1f, 23.1f, F ), -90, g ); Item( "petrol_can_01", V( -5.4f, 17.6f, F ), 30, g );
	// Store: lockers pulled forward to hide a hole knocked through into the cypher room
	foreach ( float y in new[] { 20.75f, 22.27f } ) Item( "locker_group_01", V( 4.55f, y, F ), 180, g, 1, new Color( .55f, .60f, .52f ) ); Kit( "crate_box:olive", V( 4.6f, 23.05f, F ), 95 ); Kit( "crate_slat:olive", V( 4.65f, 23f, F + .62f ), 104 ); Kit( "bed_camp", V( .75f, 22.3f, F ), 0 ); Item( "kitchen_shelving_01", V( .55f, 18.6f, F ), 0, g ); Item( "wooden_crate_02", V( .5f, 18.4f, F + .95f ), 0, g );
	On( "concrete", () => { for ( int i = 0; i < 11; i++ ) { float a = Hash( i, 1 ), b = Hash( i, 2 ), c = Hash( i, 3 ); At( V( 5.35f + a * .5f, 21.5f + b * 1.3f, F + (i > 7 ? .16f : 0) ), c * 90, () => Box( BLOCKS, V( -.19f, -.09f, 0 ), V( .02f + c * .2f, .1f, .17f ) ) ); } } ); On( "timber", () => Plank( V( 5.84f, 19.7f, F ), V( 5.88f, 19.3f, F + .9f ), .04f, .04f ) ); On( "steel", () => Box( RUST, V( 5.1f, 21.1f, F ), V( 5.32f, 21.32f, F + .12f ) ) );
	// Cypher room: burnt papers, open safe, and somebody's camp beside a receiver that is still switched on
	Kit( "drum_fire", V( 7.4f, 18f, F ), 40 ); On( "linen", () => { for ( int i = 0; i < 16; i++ ) At( V( 7.2f + Hash( i, 5 ) * 2f, 17.4f + Hash( i, 6 ) * 1.6f, F + .004f + i * .001f ), Hash( i, 7 ) * 180, () => Box( CLOTH, V( -.1f, -.14f, 0 ), V( .1f, .14f, .002f ) ) ); } );
	Kit( "safe_open", V( 11.55f, 17.55f, F ), -90 );
	for ( int i = 0; i < 4; i++ ) Rack( 8.2f + i * .68f, 23.3f, 0, i == 2 ); Item( "wooden_table_01", V( 10.9f, 21.2f, F ), 0, g ); Item( "bentwood_chair", V( 10f, 21.3f, F ), 5, g ); Kit( "sleeping_bag", V( 7.1f, 20f, F ), 4 ); Kit( "rucksack_canvas", V( 6.5f, 21.3f, F ), 40 ); Kit( "bucket_tin", V( 6.6f, 18.7f, F ), 20 ); Kit( "radio_set", V( 11.0f, 21.05f, F + .94f ), -90 ); Lantern( V( 10.95f, 21.4f, F + .94f ), g, 5.5f, 1f ); Item( "books_02", V( 10.8f, 21f, F + .97f ), 0, g, 1, null, false, Rotation.From( 0, 15, 90 ) );
	On( "linen", () => Box( CLOTH, V( 11.8f, 19.6f, 1.2f ), V( 11.83f, 21f, 2.3f ) ) ); Label( "TRACK 41 LANDED.\nHIGH BOWL, GRASS STRIP.\nWHO MOVED THE DRUMS?", V( 11.79f, 20.3f, 1.8f ), 180, .085f, new Color( .3f, .08f, .06f ), g, 500 );
	// Hall: empty for players. Strip lights only.
	foreach ( float x in new[] { 16f, 22.4f } ) foreach ( float y in new[] { 12f, 20f } ) HangAny( "light_tube_hung:green", W( V( x, y, HH ) ), .9f, here, heading ); foreach ( float x in new[] { 15.8f, 22.6f } ) Light( V( x, 16, 5f ), 13, cold * 1.5f, g );
	foreach ( var (x, y) in new[] { (3f, 9.8f), (8.5f, 12.6f), (-3.2f, 11.5f), (3f, 15.6f), (9f, 15.6f), (-3f, 19.4f), (2.6f, 20.2f) } ) KitPut( "light_tube", W( V( x, y, H ) ), heading, here, "green", 1, null, false );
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
		On( "olive", () => { Lathe( FLAKED, V( .9f, 0, T ), u, new[] { (.75f, 0f), (.75f, .12f), (.5f, .2f), (.42f, 2.3f), (.62f, 2.4f), (.62f, 2.7f), (0f, 2.7f) }, 20 ); } );
		Kit( "radar_sail", V( .9f, 0, T + 4.4f ), 28 );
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
	Wreck( "truck_tipper", V( 19.55f, -15.2f, .02f ), 104, "green", g ); Kit( "crate_box:olive", V( 18.0f, -18.5f, GL( 18.0f, -18.5f ) ), 30 ); Kit( "crate_box:grey", V( 17.4f, -17.0f, GL( 17.4f, -17.0f ) ), -12 );   // the crates fell off its left side Kit( "crate_broken:olive", V( 17.2f, -19f, GL( 17.2f, -19f ) ), 50 );
	Drums( "drumblue", (28.5f, 21.6f, .02f), (29.2f, 21.9f, .02f), (28.9f, 22.6f, .02f), (-7f, 17.6f, .02f) ); Weeds( g, (-7, 9), (-7.2f, 13), (0, 25), (5, 25.4f), (13, 25), (22, 25.2f), (27.3f, 9), (6, 7.2f), (10, 7.1f), (-25.9f, 14.5f), (30, -20), (-27, -10), (1, -9), (8.2f, -15), (33, 27) );
	Commit( g );
}

string stove = "stove_box:rust";
void Stove( Vector3 at, float yaw, float flueTop, GameObject g ) { Kit( stove, at, yaw ); var p = at + Rotation.FromYaw( yaw ) * V( 0, .04f, 0 ); for ( float z = flueTop - 1; ; z -= 1 ) { Kit( "stove_pipe:rust", p.WithZ( z ), 0, 0, false ); if ( z <= at.z + .9f ) break; } Kit( "stove_pipe_cap:rust", p.WithZ( flueTop - .02f ), 0, 0, false ); }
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
		const float f = .35f; Timber( 8.4f, 5.6f, f, 3.05f, .82f, "brown", 0, "slate", "slate", null, new[] { (-.7f, .7f, f, f + 2.42f), (-3.2f, -2f, 1.2f, 2.45f), (2f, 3.2f, 1.2f, 2.45f) }, new[] { (-.6f, .6f, 1.2f, 2.45f) }, new[] { (-2.8f, -1.6f, 1.2f, 2.45f) }, null, .45f );
		Panes( -3.2f, -2f, -2.8f, 1.2f, 2.45f, true ); Panes( 2, 3.2f, -2.8f, 1.2f, 2.45f, true ); PaneE( 4.2f, -.6f, .6f, 1.2f, 2.45f, true ); Panes( -2.8f, -1.6f, 2.8f, 1.2f, 2.45f, false ); DoorX( "wooden_door_01c", -.7f, .7f, -2.76f, f, 100, new Color( .45f, .5f, .42f ), g, "timber", .12f );
		StepTo( -.9f, .9f, -3.5f, -2.86f, .18f ); Stove( V( 3.4f, 2.1f, f ), 0, 5.4f, g ); Kit( "bed_plank:wool", V( -2.9f, 1.95f, f ), 90 );
		Item( "wooden_table_01", V( 1.2f, .6f, f ), 0, g ); Item( "bentwood_chair", V( .4f, .5f, f ), 0, g ); Item( "bentwood_chair", V( 1.3f, 1.5f, f ), -90, g ); Item( "cabinet_a3", V( -.2f, 2.45f, f ), -90, g ); Item( "largesaucepan", V( 3.4f, 2.05f, f + .83f ), 0, g ); Item( "wardrobe01", V( -3.7f, -1.4f, f ), 0, g, .85f ); Item( "books_01", V( 1.35f, .4f, f + .97f ), 0, g, 1, null, false, Rotation.From( 0, 20, 90 ) ); Lantern( V( 1.05f, .75f, f + .94f ), g, 6.5f, 1.3f ); Kit( "axe_felling:old", V( 1.4f, -2.45f, f ), 180 );
		Kit( "logpile_long:grey", V( 4.75f, -1.6f, .05f ), 90 );
		Commit( g );
	}
	// General store with a false front
	Frame( C0 + V( -3f, 27.5f, 0 ), -17 );
	{
		const float f = .35f; (float, float, float, float)[] front = { (-.6f, .6f, f, f + 2.42f), (-2.6f, -1f, 1f, 2.6f), (1f, 2.6f, 1f, 2.6f) }; Timber( 8.6f, 6.2f, f, 3.1f, .6f, "old", .06f, "tin", "roof", ( s, i ) => s > 0 && i is 3, new[] { (-1f, .2f, 1.3f, 2.4f) }, front, null, new[] { (-.55f, .55f, f, f + 2.42f) } );
		Boarding( "old", V( 4.62f, -3.35f, 0 ), V( 4.62f, 3.35f, 0 ), .2f, _ => 5.6f, 0, front.Select( q => (q.Item1 + 3.35f, q.Item2 + 3.35f, q.Item3, q.Item4) ).ToArray() ); On( "old", () => { Plank( V( 4.72f, -3.5f, 5.65f ), V( 4.72f, 3.5f, 5.65f ), .35f, .1f ); foreach ( int s in new[] { -1, 1 } ) Plank( V( 4.4f, s * 2f, 5.2f ), V( 2.6f, s * 2f, 4.15f ), .08f, .08f ); } );
		PaneE( 4.35f, -2.6f, -1f, 1, 2.6f, true, true ); PaneE( 4.35f, 1, 2.6f, 1, 2.6f, true ); Panes( -1, .2f, -3.1f, 1.3f, 2.4f, true ); DoorY( "wooden_door_01a", 4.26f, -.6f, .6f, f, 105, new Color( .5f, .47f, .4f ), g, "timber", .12f ); On( "timber", () => { foreach ( float y in new[] { -.57f, .57f } ) Bar( WOOD, V( -4.24f, y, f ), V( -4.24f, y, f + 2.42f ), .1f, .05f ); } );
		On( "old", () => { for ( int i = 0; i < 9; i++ ) Plank( V( 4.75f + i * .2f, -3.3f, f - .04f ), V( 4.75f + i * .2f, 3.3f, f - .04f ), .19f, .05f ); foreach ( float y in new[] { -3.1f, -1.1f, 1.1f, 3.1f } ) { Plank( V( 6.3f, y, -.3f ), V( 6.3f, y, 2.9f ), .11f, .11f ); Plank( V( 6.3f, y, 2.4f ), V( 5.8f, y, 2.95f ), .07f, .07f ); } Plank( V( 6.3f, -3.3f, 2.95f ), V( 6.3f, 3.3f, 2.95f ), .12f, .14f ); } );
		On( "roof", () => Ribbed( FLAKED, V( 6.6f, 0, 2.98f ), V( 0, 1, 0 ), V( -1.9f, 0, .5f ).Normal, -3.4f, 3.4f, _ => 0, _ => 1.95f ) ); StepTo( 6.4f, 7f, -.9f, .9f, .17f ); Label( "TARN END STORES", V( 4.66f, 0, 4.7f ), 0, .5f, new Color( .26f, .17f, .12f, .8f ), g, 900 );
		On( "linen", () => Box( CLOTH, V( 4.655f, -2.1f, 2.72f ), V( 4.665f, -1.4f, 3.05f ) ) ); On( "linen", () => Box( CLOTH, V( 4.66f, .68f, 1.35f ), V( 4.67f, .98f, 1.8f ) ) ); Label( "WELL IS BAD.\nLAST WAGON SUNDAY.\nTAKE ONLY WHAT\nYOU CAN CARRY.", V( 4.68f, .83f, 1.58f ), 0, .02f, new Color( .2f, .12f, .1f ), g );
		On( "brown", () => { Box( WOOD, V( -1.2f, 1.1f, f ), V( 3f, 1.7f, f + .95f ) ); Box( WOOD, V( -1.3f, 1f, f + .95f ), V( 3.1f, 1.8f, f + 1f ) ); foreach ( float z in new[] { .5f, 1f, 1.5f, 2f } ) Box( WOOD, V( -2.5f, 2.62f, f + z ), V( 3.2f, 2.95f, f + z + .035f ) ); foreach ( float x in new[] { -2.5f, .35f, 3.2f } ) Box( WOOD, V( x - .03f, 2.6f, f ), V( x + .03f, 2.95f, f + 2.1f ) ); } );
		Kit( "crate_slat:grey", V( -2f, 2.78f, f + .54f ), 0 ); Kit( "shelf_tins:grey", V( 1.6f, 2.97f, f + 1.06f ), 0 ); Kit( "crate_open:grey", V( 3.4f, -2.4f, f ), 100 ); Kit( "sack_grain", V( 2.3f, -2.55f, f ), 10 ); Kit( "sack_open:sand", V( 1.8f, -2.5f, f ), 60 ); Kit( "barrel_half:grey", V( -3.6f, 2.4f, f ), 0 ); Kit( "barrel_oak:grey", V( 6.0f, 2.7f, f - .02f ), 30 ); Kit( "scale_balance", V( .2f, 1.4f, f + 1f ), 180 ); Lantern( V( 2.4f, 1.4f, f + 1f ), g, 7, 1.1f ); Weeds( g, (4.4f, 3.7f), (0, -3.6f), (-4.8f, 1.5f), (6.9f, -2.4f) );
		Commit( g );
	}
	// Stable: wide doors, empty floor for players
	Frame( C0 + V( 18.5f, 6.5f, 0 ), 254 );
	{
		const float f = .12f; Timber( 11f, 7.4f, f, 3.7f, .55f, "old", .07f, "tin", "roof", ( s, i ) => s < 0 && i is 4 or 9, new[] { (-1.7f, 1.7f, f, 3.3f) }, new[] { (-.6f, .6f, 1.5f, 2.5f) }, new[] { (-4.4f, -3.4f, 1.4f, 2.2f), (3.4f, 4.4f, 1.4f, 2.2f) }, null );
		foreach ( int s in new[] { -1, 1 } ) At( V( s * 1.72f, -3.82f, f ), s < 0 ? 188 : -12, () => On( "old", () => { for ( int i = 0; i < 9; i++ ) Plank( V( .1f + i * .185f, 0, 0 ), V( .1f + i * .185f, 0, 3.1f ), .18f, .03f, V( 0, 1, 0 ) ); foreach ( float z in new[] { .35f, 2.7f } ) Plank( V( .02f, .04f, z ), V( 1.68f, .04f, z ), .05f, .16f ); Plank( V( .1f, .04f, .4f ), V( 1.6f, .04f, 2.65f ), .05f, .14f ); } ) );
		On( "soil", () => { Quad( DIRT, V( -2, -5.4f, .02f ), V( 2, -5.4f, .02f ), V( 1.8f, -3.7f, f ), V( -1.8f, -3.7f, f ) ); } ); On( "old", () => { Plank( V( -5.2f, 2.6f, .8f ), V( -5.2f, -1f, .8f ), .35f, .05f ); } ); Item( "rake01", V( -5.3f, -2.4f, .95f ), 0, g ); Kit( "hay_loose:pale", V( -4.4f, 2.5f, f - .02f ), 30 ); Kit( "hay_bale:pale", V( -4.6f, .9f, f ), 82 ); Kit( "trough_feed", V( 4.95f, .4f, f ), 90 ); Kit( "milk_can:rust", V( 4.9f, -1.9f, f ), 0 ); Kit( "milk_can:rust", V( 4.75f, -2.4f, f ), 70, .1f ); Kit( "wheel_wagon", V( -2.6f, 3.32f, f ), 0 ); Lantern( V( 4.9f, 3.2f, f ), g, 8, 1.1f ); Weeds( g, (5.8f, 2), (-5.8f, -1), (3, -4.2f), (2, 4.1f) );
		Commit( g );
	}
	// Cottage given back to the weather
	Frame( C0 + V( 25f, 23.5f, 0 ), 256 );
	{
		const float f = .3f; Timber( 7.4f, 5.2f, f, 2.8f, .8f, "old", .34f, "tin", "roof", ( s, i ) => s < 0 ? i is 2 or 3 or 4 or 5 : i is 1 or 4 or 5 or 6, new[] { (-.7f, .7f, f, f + 2.42f), (1.6f, 2.7f, 1.1f, 2.2f) }, null, new[] { (-.6f, .6f, 1.1f, 2.2f) }, null );
		StepTo( -.8f, .8f, -3.2f, -2.66f, .15f ); On( "roof", () => { At( V( .8f, .5f, f + .12f ), 20, () => Ribbed( FLAKED, V( 0, 0, 0 ), V( 1, 0, 0 ), V( 0, .97f, .24f ), -.4f, .44f, _ => 0, _ => 2.4f ) ); At( V( -1.6f, -4f, .1f ), -34, () => Ribbed( FLAKED, V( 0, 0, 0 ), V( 1, 0, 0 ), V( 0, 1, .05f ), -.4f, .44f, _ => 0, _ => 2.5f ) ); } );
		Item( "weed_tree_small", V( -1.8f, .8f, f - .05f ), 40, g, 1.15f ); Item( "bentwood_chair_damaged", V( 2.4f, 1.6f, f ), 200, g ); Item( "debris_wood_01", V( 1.6f, -1f, f ), 30, g ); Item( "metal_bed_frame_02", V( -2.3f, -1.6f, f ), 4, g ); Kit( "crate_broken:dark", V( .3f, 1.8f, f ), 60 ); Weeds( g, (0, -3.6f), (-3, -3), (3.9f, 1), (-1, 1.6f), (2.8f, 3) ); On( "mortar", () => Box( BLOCKS, V( 3.72f, -.5f, -.4f ), V( 4.5f, .5f, 3.4f ) ) );
		Commit( g );
	}
	Frame( C0 );
	// Well, sealed with planks and a stone
	Kit( "well_covered", V( 2.6f, 19.4f, 0 ), 20 ); Kit( "bucket_wood:grey", V( 4.1f, 19.2f, 0 ), 40 );
	{ float z = GL( 3.9f, 18.3f ); Kit( "signpost_name:grey", V( 3.9f, 18.3f, z ), 70 ); var n = Rotation.FromYaw( 340 ).Forward; var t = V( -n.y, n.x, 0 ); Label( "DO NOT DRINK", V( 3.9f, 18.3f, z + 1.08f ) + n * .099f + t * .05f, 340, .055f, new Color( .78f, .22f, .14f ), g ); }
	// The last wagon never got away: a wheel is off and the load is still on it
	At( V( 7.6f, 30.5f, 0 ), 78, () =>
	{
		Kit( "wagon_broken", V( 0, 0, 0 ), 0 );
		Item( "cabinetb", V( -1.2f, -.05f, .75f ), 0, g, 1, null, true, Rotation.From( 0, 90, 0 ) ); Item( "bentwood_chair", V( -.3f, 0, .76f ), 0, g, 1, null, true, Rotation.From( 0, 30, -9 ) ); KitT( "chest_plank", V( .8f, -.05f, .75f ), Rotation.From( 0, 10, 0 ), "grey" ); Item( "old_window", V( .3f, 1.2f, .02f ), 0, g, .6f, null, true, Rotation.From( 78, 60, 0 ) );
	} );
	// Graveyard: six from one summer, one of them still tended
	At( V( -27, 21, 0 ), 8, () =>
	{
		On( "old", () => { for ( int k = 0; k < 4; k++ ) At( default, k * 90, () => { float hx = k % 2 == 0 ? 6 : 4.5f, d = k % 2 == 0 ? 4.5f : 6; int n = (int)(hx * 2 / .24f); for ( int i = 0; i <= n; i++ ) { float x = -hx + i * hx * 2 / n; if ( k == 1 && MathF.Abs( x ) < .8f || Hash( i, k + 40 ) < .1f ) continue; Plank( V( x, -d, -.1f ), V( x + (Hash( i, k ) - .5f) * .06f, -d, .95f ), .08f, .02f, V( 0, 1, 0 ) ); } foreach ( float z in new[] { .3f, .75f } ) if ( k == 1 ) { Plank( V( -hx, -d + .03f, z ), V( -.8f, -d + .03f, z ), .04f, .07f ); Plank( V( .8f, -d + .03f, z ), V( hx, -d + .03f, z ), .04f, .07f ); } else Plank( V( -hx, -d + .03f, z ), V( hx, -d + .03f, z ), .04f, .07f ); } ); } );
		string[] names = { "A. TARN", "M. TARN", "OLD PERRIN", "J. COLE", "INFANT COLE", "R. HALE" };
		for ( int i = 0; i < 6; i++ )
		{
			float x = -4.2f + i % 3 * 3.2f, y = i < 3 ? 1.9f : -1.9f, tilt = (Hash( i, 50 ) - .5f) * .16f; On( i == 4 ? "soil" : "turf", () => Lathe( i == 4 ? DIRT : GRASS, V( x + .95f, y, -.1f ), Vector3.Up, new[] { (i == 4 ? .6f : .85f, 0f), (.5f, .24f), (0f, .3f) }, 12 ) );
			Kit( new[] { "grave_cross_wood", "gravestone_shoulder", "grave_cross_wood:dark", "gravestone_round", "grave_cross_wood:white", "gravestone_round:pale" }[i], V( x, y, 0 ), 90 + tilt * 40, .1f );
			if ( i is 0 or 3 or 5 ) Label( names[i] + "\n1951", V( i % 2 == 0 ? x + .052f : x + .056f, y, i % 2 == 0 ? .72f : .58f ), 0, .07f, new Color( .14f, .12f, .1f ), g );
		}
		Item( "summer_flowers_02", V( 3f, 1.9f, .1f ), 0, g, .7f, null, false ); Item( "watering_can", V( 3.4f, 2.6f, 0 ), 40, g ); Kit( "gravestone_broken:dark", V( -5.0f, -2.6f, 0 ), 100 ); Weeds( g, (-5.2f, -3.4f), (-2, -3.7f), (4.8f, 3.6f), (0, 0), (-5.3f, 3) );
	} );
	// Orchard gone wild: the rows can still be read
	for ( int i = 0; i < 4; i++ ) for ( int j = 0; j < 3; j++ ) { if ( (i, j) is (2, 1) or (0, 2) ) continue; float x = 14 + i * 6.6f, y = -28 + j * 6.8f; Item( j == 1 ? "weed_tree_large" : "oak_tree_3", V( x + Hash( i, j ) * .8f, y + Hash( j, i ) * .8f, GL( x, y ) - .05f ), Hash( i, j + 9 ) * 360, g, .42f + Hash( i, j + 3 ) * .13f ); Item( "tallgrass_b", V( x + 1.4f, y + 1, GL( x + 1.4f, y + 1 ) ), i * 80, g, .8f, null, false ); }
	Kit( "ladder_timber", V( 15.08f, -20.67f, GL( 15.08f, -20.67f ) ), 131.6f ); Kit( "stool_stump:grey", V( 27.2f, -21.2f, GL( 27.2f, -21.2f ) - .05f ), 0 ); Kit( "crate_slat:grey", V( 16.6f, -20f, GL( 16.6f, -20f ) ), 30 );
	Weeds( g, (17, -24), (24, -30), (31, -16), (20, -14), (36, -26), (-14, 20), (-12, 6), (14, 36), (0, 38) );
	Commit( g );
}

// ======================================================================= 3. High Bowl airstrip (430,290), level 97.4
if ( Do( "strip" ) )
{
	var g = Area( "High Bowl airstrip" ); Frame( V( 430, 290, 97.4f ) );
	// the turf runs on under the gravel of the hangar yard, so that their two rims do not lie on each other
	Patch( "turf", GRASS, -46, 48, -38, -14, ( x, y ) => MathF.Max( MathF.Min( MathF.Min( x + 43.5f, 45 - x ), 7.2f - MathF.Abs( y + 28 ) ) + .8f, MathF.Min( MathF.Min( x - 17.5f, 32.5f - x ), MathF.Min( y + 28, -17.6f - y ) ) ), .04f ); Patch( "ground", GRAVEL, 10, 42, -24, 0, ( x, y ) => MathF.Min( MathF.Min( x - 15, 35 - x ), MathF.Min( y + 22.2f, -1.4f - y ) ), .065f );
	rimStops.Add( (18, 32, -3.5f, -1.2f) ); rimStops.Add( (15.5f, 34.5f, -1.2f, 13.4f) );   // apron and floor of the hangar
	// two lines worn thin by wheels, patchy, along the middle of the strip
	foreach ( float o in new[] { -1.3f, 1.3f } ) Ribbon( "worn", Enumerable.Range( 0, 83 ).Select( i => new Vector2( -40 + i, -28 + o + (Noise( i / 7f, 50 ) - .5f) * 1.1f ) ).ToList(), false, new[] { (1.1f, 0f), (.55f, .35f), (0f, .7f), (-.55f, .35f), (-1.1f, 0f) }, ( x, y ) => GroundTop( x, y, 0 ) + .02f, ( x, y ) => false );
	On( "pale", () => { for ( int i = 0; i < 10; i++ ) foreach ( float y in new[] { -35.4f, -20.6f } ) { float x = -42 + i * 9.5f; if ( y > -21 && x > 13 && x < 36 || MathF.Abs( x + 17 ) < 4 ) continue; Lathe( GLOSS, V( x, y, GL( x, y ) - .08f ), Vector3.Up, new[] { (.34f, 0f), (.3f, .2f), (.12f, .3f), (0f, .31f) }, 7 ); } foreach ( float x in new[] { -41f, 42.5f } ) for ( int k = 0; k < 4; k++ ) Box( GLOSS, V( x - .9f, -32.5f + k * 2.6f, .02f ), V( x + .9f, -31.7f + k * 2.6f, .1f ) ); } );
	// Improvised flare path: cut-down cans, one tipped over
	for ( int i = 0; i < 9; i++ ) { float x = -36 + i * 9.5f; if ( MathF.Abs( x + 17 ) < 4 ) continue; if ( i == 6 ) KitT( "bucket_tin", V( x, -33.6f, GL( x, -33.6f ) + .15f ), Along( V( 1, .3f, .1f ) ), "rust" ); else Kit( "bucket_tin:rust", V( x, -33.6f, GL( x, -33.6f ) + .01f ), i * 50, .1f ); }
	foreach ( float o in new[] { -1.1f, 1.1f } ) foreach ( var (from, to) in new[] { (0f, .22f), (.3f, .56f), (.62f, 1f) } ) Ribbon( "skid", Enumerable.Range( 0, 13 ).Select( i => { float t = from + (to - from) * i / 12; return new Vector2( -6 + t * 29, -28 + o + MathF.Pow( MathF.Max( 0, t - .45f ) / .55f, 2 ) * 21 ); } ).ToList(), false, new[] { (.2f, 0f), (.05f, .7f), (-.05f, .7f), (-.2f, 0f) }, ( x, y ) => GroundTop( x, y, 0 ) + .028f, ( x, y ) => false );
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
		foreach ( float x in new[] { -4f, 4f } ) Hang( V( x, 0, Top( x ) - .1f ), 1f, 11, warm * 1.4f, g ); Kit( "workbench_timber:grey", V( -5.6f, 6.35f, F ), 0 ); Item( "toolchest", V( -4.2f, 6.3f, F ), -90, g ); Kit( "engine_block:sky", V( -3.0f, 6.2f, F ), 10 ); Kit( "jerry_can:sky", V( 6.6f, 6.4f, F ), 20 ); Item( "tyre_with_rim", V( 7.7f, 6.2f, F + .33f ), 80, g ); Kit( "ladder_timber:bark", V( -7.03f, 3f, F ), 90 );
	} );
	Commit( g );
	// Club hut, stayed against the wind, with two cups and a log that stops
	Frame( V( 430 + 41.2f, 290 + 1.5f, 97.4f ), -90 );
	{
		const float f = .32f; Timber( 5.4f, 3.8f, f, 2.75f, .42f, "blue", .04f, "tin", "roofgreen", null, new[] { (-1.9f, -.8f, f, f + 2.42f), (.4f, 1.9f, 1.2f, 2.2f) }, new[] { (-.7f, .7f, 1.2f, 2.2f) }, null, null, .3f ); Panes( .4f, 1.9f, -1.9f, 1.2f, 2.2f, true ); PaneE( 2.7f, -.7f, .7f, 1.2f, 2.2f, true, true ); DoorX( "wooden_door_01c", -1.9f, -.8f, -1.86f, f, 100, new Color( .55f, .3f, .22f ), g, "timber", .12f ); StepTo( -2, -.7f, -2.6f, -1.96f, .16f );
		Item( "wooden_table_02", V( 1.3f, .2f, f ), 90, g ); Item( "bentwood_chair", V( 1.1f, -.65f, f ), 90, g ); Item( "bentwood_chair_damaged", V( -.4f, 1.3f, f ), 30, g ); Item( "books_02", V( 1.5f, .1f, f + .96f ), 0, g, 1, null, false, Rotation.From( 0, 95, 90 ) ); Lantern( V( .9f, .35f, f + .94f ), g, 5, 1.1f ); Kit( "armchair_club:cream", V( -2.0f, 1.1f, f ), 45 ); Kit( "radio_old", V( 2.2f, .3f, f + .94f ), -90 ); Kit( "mugs_enamel", V( 1.2f, -.1f, f + .94f ), 20 );
		On( "linen", () => Box( CLOTH, V( -.78f, 1.75f, 1.35f ), V( .78f, 1.765f, 2.15f ) ) ); Label( "4:14  IN. NO LIGHTS, NO NAME.\nWE ROLLED HIS FUEL\nTO THE WEST TREES.", V( 0, 1.74f, 1.76f ), -90, .065f, new Color( .14f, .12f, .2f ), g, 500 );
		On( "wire", () => { foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { if ( b < 0 && a < 0 ) continue; Tube( PAINTED, V( a * 2.7f, b * 1.9f, 2.9f ), V( a * 3.9f, b * 3f, .02f ), .012f, 4, false ); } } ); Weeds( g, (2.9f, -2.4f), (-2.9f, 1), (0, 2.3f) ); Commit( g );
	}
	Frame( V( 430, 290, 97.4f ) );
	// Windsock, drums and hand pump, and the hidden cache in the west pocket
	Kit( "windsock_pole", V( -33, -14, GL( -33, -14 ) ), 14 );
	Drums( "drumblue", (38.2f, -14.4f, .02f), (38.9f, -14.1f, .02f), (38.5f, -13.6f, .02f) ); Drums( "drum", (39.4f, -13.4f, .02f) ); On( "drum", () => Drum( V( 36.6f, -15.4f, .31f ), V( 1, .4f, 0 ) ) ); On( "red", () => { Tube( PAINTED, V( 38.2f, -14.4f, .9f ), V( 38.2f, -14.4f, 1.35f ), .04f, 8 ); Tube( PAINTED, V( 38.2f, -14.4f, 1.3f ), V( 38.55f, -14.55f, 1.1f ), .025f, 7 ); } );
	At( V( -37, 28, 0 ), 25, () =>
	{
		for ( int i = 0; i < 9; i++ ) { int q = i; On( "drumblue", () => Drum( V( -1.2f + q % 3 * .64f, -.7f + q / 3 * .64f, .02f ), Vector3.Up ) ); } On( "olive", () => { void T( Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { Quad( CLOTH, a, b, c, d ); Quad( CLOTH, d, c, b, a ); } T( V( -1.56f, -1.06f, .92f ), V( .44f, -1.06f, .92f ), V( .4f, .1f, .95f ), V( -1.56f, .25f, .93f ) ); T( V( -1.7f, -1.4f, .12f ), V( .55f, -1.35f, .3f ), V( .44f, -1.06f, .92f ), V( -1.56f, -1.06f, .92f ) ); T( V( -1.85f, .3f, .2f ), V( -1.7f, -1.4f, .12f ), V( -1.56f, -1.06f, .92f ), V( -1.56f, .25f, .93f ) ); } );
		Kit( "crate_box:olive", V( 1.6f, .4f, 0 ), 14 ); Kit( "crate_box:grey", V( 1.55f, -.6f, 0 ), -8 ); Kit( "jerry_can", V( 1.6f, .4f, .62f ), 40 ); Item( "lantern", V( 1.5f, -.6f, .62f ), 0, g, 1, null, false ); Kit( "fire_ring", V( 3.9f, 1.6f, GL( 3.9f, 1.6f ) ), 0 ); Kit( "stool_stump:grey", V( 4.9f, 1.3f, GL( 4.9f, 1.3f ) - .04f ), 0 );
	} );
	Weeds( g, (15, 0), (35.5f, 4), (35, 12), (14.6f, 11), (-31, -13), (-40, 30), (-34, 31), (40, -12), (30, 14), (-29, 24) );
	Commit( g );
}
﻿
// ======================================================================= 4. Off-grid homestead in the sinkhole bowl (-513,862), level 67.8
if ( Do( "home" ) )
{
	var g = Area( "Sinkhole homestead" ); Vector3 C0 = V( -513, 862, 67.8f ); Frame( C0 + V( -10, 13, 0 ) ); const float F = .12f, HI = 2.75f, HX = 6.9f;
	// Earth-sheltered house: stone front to the south, turf over everything else. Local y 0 is the front.
	float Mound( float x, float y ) { float dx = MathF.Max( 0, MathF.Abs( x ) - HX ), dy = MathF.Max( 0, y - (MathF.Abs( x + 3.6f ) < 2.6f ? 9.6f : 7.4f) ), d = MathF.Sqrt( dx * dx + dy * dy ); return -.12f + 3.5f * (1 - Smooth( 0, 6.5f, d )) + (Noise( x / 2, y / 2 ) - .5f) * .16f * MathF.Min( 1, y ); }
	On( "turf", () => { float[] ys = Enumerable.Range( 0, 18 ).Select( i => .3f + i * .95f ).ToArray(); for ( int i = 0; i < 28; i++ ) for ( int j = 0; j + 1 < ys.Length; j++ ) { float x0 = -14 + i, x1 = x0 + 1; Quad( GRASS, V( x0, ys[j], Mound( x0, ys[j] ) ), V( x1, ys[j], Mound( x1, ys[j] ) ), V( x1, ys[j + 1], Mound( x1, ys[j + 1] ) ), V( x0, ys[j + 1], Mound( x0, ys[j + 1] ) ) ); } } );
	for ( int i = 0; i < 16; i++ ) { float mx = -11 + Hash( i, 31 ) * 22, my = 1.2f + Hash( i, 32 ) * 12; Item( i % 4 == 0 ? "budleja" : i % 2 == 0 ? "tallgrass_a" : "tallgrass_b", V( mx, my, Mound( mx, my ) - .03f ), i * 47, g, .5f + Hash( i, 33 ) * .35f, null, false ); }
	StoneWall( V( -HX, 0, 0 ), V( HX, 0, 0 ), 3.55f, .4f, STUCCO, "pale", (1.4f, 5.2f, .55f, 2.45f), (6.35f, 7.45f, F, F + 2.42f), (8.6f, 12.4f, .55f, 2.45f) ); On( "stone", () => Bar( ROCK2, V( -HX - .05f, .15f, 3.6f ), V( HX + .05f, .15f, 3.6f ), .5f, .12f ) );
	foreach ( int s in new[] { -1, 1 } ) for ( int k = 0; k < 5; k++ ) { float a = HX + k * 1.15f, b = a + 1.15f, h = Mound( a + .2f, .3f ) + .22f; if ( h < .25f ) break; if ( s > 0 ) StoneWall( V( a, 0, 0 ), V( b, 0, 0 ), h, .4f, ROUGH, "mortar" ); else StoneWall( V( -b, 0, 0 ), V( -a, 0, 0 ), h, .4f, ROUGH, "mortar" ); float e = Mound( b + .2f, .3f ) + .22f; On( "mortar", () => { if ( s > 0 ) Quad( ROUGH, V( b, 0, 0 ), V( b, .4f, 0 ), V( b, .4f, h ), V( b, 0, h ) ); else Quad( ROUGH, V( -b, .4f, 0 ), V( -b, 0, 0 ), V( -b, 0, h ), V( -b, .4f, h ) ); } ); }
	void Inv( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) => Quad( m, d, c, b, a );
	On( "pale", () =>
	{   // side and back walls seen from inside, with an opening behind the pantry curtain
		Inv( STUCCO, V( -6.5f, 6.7f, 0 ), V( -6.5f, .4f, 0 ), V( -6.5f, .4f, HI ), V( -6.5f, 6.7f, HI ) ); Inv( STUCCO, V( 6.5f, .4f, 0 ), V( 6.5f, 6.7f, 0 ), V( 6.5f, 6.7f, HI ), V( 6.5f, .4f, HI ) );
		Inv( STUCCO, V( 6.5f, 6.7f, 0 ), V( -3.1f, 6.7f, 0 ), V( -3.1f, 6.7f, HI ), V( 6.5f, 6.7f, HI ) ); Inv( STUCCO, V( -4.1f, 6.7f, 0 ), V( -6.5f, 6.7f, 0 ), V( -6.5f, 6.7f, HI ), V( -4.1f, 6.7f, HI ) ); Inv( STUCCO, V( -3.1f, 6.7f, 2.1f ), V( -4.1f, 6.7f, 2.1f ), V( -4.1f, 6.7f, HI ), V( -3.1f, 6.7f, HI ) );
	} );
	On( "concrete", () =>
	{
		Box( SLAB, V( -6.6f, .02f, -.4f ), V( 6.6f, 9.4f, F ) ); Inv( BLOCKS, V( -5.4f, 9.2f, 0 ), V( -5.4f, 6.95f, 0 ), V( -5.4f, 6.95f, 2.3f ), V( -5.4f, 9.2f, 2.3f ) ); Inv( BLOCKS, V( -1.8f, 6.95f, 0 ), V( -1.8f, 9.2f, 0 ), V( -1.8f, 9.2f, 2.3f ), V( -1.8f, 6.95f, 2.3f ) ); Inv( BLOCKS, V( -1.8f, 9.2f, 0 ), V( -5.4f, 9.2f, 0 ), V( -5.4f, 9.2f, 2.3f ), V( -1.8f, 9.2f, 2.3f ) );
		Inv( BLOCKS, V( -5.4f, 6.95f, 0 ), V( -4.1f, 6.95f, 0 ), V( -4.1f, 6.95f, 2.3f ), V( -5.4f, 6.95f, 2.3f ) ); Inv( BLOCKS, V( -3.1f, 6.95f, 0 ), V( -1.8f, 6.95f, 0 ), V( -1.8f, 6.95f, 2.3f ), V( -3.1f, 6.95f, 2.3f ) ); Inv( BLOCKS, V( -4.1f, 6.95f, 2.1f ), V( -3.1f, 6.95f, 2.1f ), V( -3.1f, 6.95f, 2.3f ), V( -4.1f, 6.95f, 2.3f ) ); Quad( ROUGH, V( -5.4f, 9.2f, 2.3f ), V( -1.8f, 9.2f, 2.3f ), V( -1.8f, 6.95f, 2.3f ), V( -5.4f, 6.95f, 2.3f ) );
		Quad( ROUGH, V( -4.1f, 6.7f, 0 ), V( -4.1f, 6.95f, 0 ), V( -4.1f, 6.95f, 2.1f ), V( -4.1f, 6.7f, 2.1f ) ); Quad( ROUGH, V( -3.1f, 6.95f, 0 ), V( -3.1f, 6.7f, 0 ), V( -3.1f, 6.7f, 2.1f ), V( -3.1f, 6.95f, 2.1f ) ); Quad( ROUGH, V( -4.1f, 6.95f, 2.1f ), V( -3.1f, 6.95f, 2.1f ), V( -3.1f, 6.7f, 2.1f ), V( -4.1f, 6.7f, 2.1f ) );
		Prism( SLAB, -7.4f, 7.4f, (.02f, .1f), (.02f, -.3f), (-2.6f, -.3f), (-2.6f, .04f) );
	} );
	On( "floor", () => { Quad( WOOD, V( -6.5f, 6.7f, HI ), V( 6.5f, 6.7f, HI ), V( 6.5f, .4f, HI ), V( -6.5f, .4f, HI ) ); for ( int i = 0; i < 31; i++ ) Plank( V( -6.5f, .5f + i * .2f, F + .01f ), V( 6.5f, .5f + i * .2f, F + .01f ), .195f, .03f, null, false ); } ); On( "timber", () => { for ( int i = 0; i < 9; i++ ) Pole( V( -6 + i * 1.5f, .3f, HI - .12f ), V( -6 + i * 1.5f, 6.75f, HI - .12f ), .12f, -1, 9 ); } );
	Boarding( "brown", V( 2.6f, .45f, 0 ), V( 2.6f, 6.65f, 0 ), F, _ => HI - .02f, 0, new[] { (3.4f, 4.5f, F, F + 2.2f) } );
	Window( V( -5.5f, 0, 0 ), V( -1.7f, 0, 0 ), .55f, 2.45f, 4, "pale", false, true, .2f ); Window( V( 1.7f, 0, 0 ), V( 5.5f, 0, 0 ), .55f, 2.45f, 4, "pale", false, true, .2f ); DoorX( "wooden_door_01c", -.55f, .55f, .2f, F, 100, new Color( .30f, .42f, .44f ), g, "timber", .3f );
	Stove( V( -5.8f, 3.4f, F ), 90, 4.6f, g ); Item( "wooden_table_02", V( -2.2f, 2.2f, F ), 90, g ); foreach ( var (x, y, a) in new[] { (-2.8f, 1.4f, 90f), (-1.6f, 3f, -90f) } ) Item( "bentwood_chair", V( x, y, F ), a, g ); Item( "upholstered_armchair", V( -5.2f, 1.5f, F ), 30, g ); Item( "kitchen_shelving_01", V( -5.3f, 6.2f, F ), 90, g ); Item( "cabinetb", V( -.6f, 6.4f, F ), -90, g ); Item( "old_cooker", V( .5f, 6.25f, F ), -90, g ); Item( "sink_02", V( 1.65f, 6.66f, F ), -90, g ); Item( "largesaucepan", V( .5f, 6.2f, F + 1.07f ), 0, g );
	On( "pale", () => { foreach ( var (x, y) in new[] { (-2.8f, 1.95f), (-1.6f, 2.45f) } ) Lathe( GLOSS, V( x, y, F + .945f ), Vector3.Up, new[] { (0f, 0f), (.07f, 0f), (.12f, .015f), (.11f, .018f), (0f, .008f) }, 16 ); } ); Lantern( V( -2.2f, 2.2f, F + .94f ), g, 6.5f, 1.2f );
	Kit( "bed_log_single:green", V( 5.2f, 5.85f, F ), -90 ); Item( "wardrobe01", V( 6.05f, 2.2f, F ), 180, g, .9f ); Item( "wooden_desk_01", V( 4f, .85f, F ), 90, g ); Item( "bentwood_chair", V( 4, 1.6f, F ), -90, g ); Light( V( 4.4f, 3.4f, 2.3f ), 5.5f, warm * 1.1f, g );
	On( "linen", () => Box( CLOTH, V( 3.5f, .7f, F + .87f ), V( 4.5f, 1.05f, F + .875f ) ) ); On( "linen", () => Box( CLOTH, V( 2.72f, 1.2f, 1.2f ), V( 2.735f, 2.6f, 2f ) ) ); Label( "DAY 412. LIGHTS IN THE\nNORTH PASS AGAIN.\nWALKING UP TO SEE.\nBACK BY SUPPER.", V( 2.745f, 1.9f, 1.6f ), 0, .085f, new Color( .12f, .12f, .2f ), g, 500 );
	// Behind the curtain: tins, a radio and a map of every place in this file
	On( "curtain", () => { for ( int i = 0; i < 10; i++ ) { float a = -4.15f + i * .11f, d = i % 2 * .05f, e = (i + 1) % 2 * .05f; Quad( CLOTH, V( a, 6.62f - d, F + .04f ), V( a + .11f, 6.62f - e, F + .04f ), V( a + .11f, 6.62f - e, 2.15f ), V( a, 6.62f - d, 2.15f ) ); Quad( CLOTH, V( a + .11f, 6.62f - e, F + .04f ), V( a, 6.62f - d, F + .04f ), V( a, 6.62f - d, 2.15f ), V( a + .11f, 6.62f - e, 2.15f ) ); } } ); On( "dark", () => Tube( PAINTED, V( -4.3f, 6.6f, 2.17f ), V( -2.9f, 6.6f, 2.17f ), .012f, 6 ) );
	On( "timber", () => { foreach ( float z in new[] { .5f, 1f, 1.5f } ) Plank( V( -5.2f, 7.0f, F + z ), V( -5.2f, 9.15f, F + z ), .34f, .04f ); Plank( V( -1.95f - .15f, 7.2f, F + .8f ), V( -2.1f, 9.1f, F + .8f ), .55f, .05f ); foreach ( float y in new[] { 7.3f, 9f } ) Plank( V( -2.3f, y, F ), V( -2.3f, y, F + .78f ), .07f, .07f ); } ); On( "round", () => { for ( int i = 0; i < 30; i++ ) if ( Hash( i, 71 ) > .25f ) Tube( PAINTED, V( -5.2f + i % 2 * .13f - .05f, 7.15f + i % 10 * .2f, F + .52f + i / 10 * .5f ), V( -5.2f + i % 2 * .13f - .05f, 7.15f + i % 10 * .2f, F + .66f + i / 10 * .5f ), .05f, 9 ); } );
	Kit( "radio_set", V( -2.12f, 7.8f, F + .825f ), -90 ); Lantern( V( -2.15f, 8.6f, F + .825f ), g, 4, 1f );
	On( "linen", () => Box( CLOTH, V( -4.6f, 9.17f, .95f ), V( -2.6f, 9.19f, 2.15f ) ) ); On( "brown", () => { foreach ( var (x, y) in new[] { (795f, 1008f), (-800f, 935f), (430f, 290f), (1045f, 380f), (960f, -165f), (-130f, -575f), (0f, 0f) } ) Disc( PAINTED, V( -3.6f + x * .00072f, 9.165f, 1.5f + y * .00046f ), V( 0, -1, 0 ), x == 0 ? .012f : .03f, 10 ); } );
	Label( "RADAR   TARN END   HIGH BOWL   EAGLE   KESSLER\nTHEY ALL FACE THE SAME VALLEY", V( -3.6f, 9.16f, 1.13f ), -90, .042f, new Color( .3f, .08f, .06f ), g, 500 );
	Commit( g ); Frame( C0 );
	// Yard: greenhouse, panels, tanks, wind pump, garden, and a truck with cold tyres
	Patch( "ground", GRAVEL, -20, 30, -20, 14, ( x, y ) => MathF.Max( MathF.Min( MathF.Min( x + 15, 12 - x ), MathF.Min( y + 2, 11.5f - y ) ), MathF.Min( MathF.Min( x - 2, 24 - x ), MathF.Min( y + 14, 1 - y ) ) ), .04f );
	At( V( 12.5f, 14.5f, 0 ), 0, () =>
	{
		const float L = 3.6f, D = 1.9f, E = 1.9f, T = 3f; Wall( V( -L, -D, 0 ), V( L, -D, 0 ), .5f, .18f, BLOCKS, BLOCKS, "mortar", "mortar" ); Wall( V( L, -D, 0 ), V( L, D, 0 ), .5f, .18f, BLOCKS, BLOCKS, "mortar", "mortar" ); Wall( V( L, D, 0 ), V( -L, D, 0 ), .5f, .18f, BLOCKS, BLOCKS, "mortar", "mortar" ); Wall( V( -L, D, 0 ), V( -L, .56f, 0 ), .5f, .18f, BLOCKS, BLOCKS, "mortar", "mortar" ); Wall( V( -L, -.56f, 0 ), V( -L, -D, 0 ), .5f, .18f, BLOCKS, BLOCKS, "mortar", "mortar" );
		On( "pale", () => { for ( int i = 0; i <= 6; i++ ) { float x = -L + .05f + i * (L * 2 - .1f) / 6; foreach ( int s in new[] { -1, 1 } ) { Bar( PAINTED, V( x, s * D * .97f, .5f ), V( x, s * D * .97f, E ), .05f, .05f ); Bar( PAINTED, V( x, s * D * .97f, E ), V( x, 0, T ), .05f, .05f ); } } foreach ( int s in new[] { -1, 1 } ) { foreach ( float z in new[] { .53f, 1.2f, E } ) Bar( PAINTED, V( -L, s * D * .97f, z ), V( L, s * D * .97f, z ), .05f, .05f ); Bar( PAINTED, V( -L, s * D * .5f, (E + T) / 2 ), V( L, s * D * .5f, (E + T) / 2 ), .04f, .04f ); Bar( PAINTED, V( -L + .03f, s * .57f, 0 ), V( -L + .03f, s * .57f, 2.6f ), .05f, .05f ); } Bar( PAINTED, V( -L, 0, T ), V( L, 0, T ), .06f, .08f ); } );
		On( "glass", () => { void G2( Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { Quad( GLASS, a, b, c, d ); Quad( GLASS, d, c, b, a ); } float w = (L * 2 - .1f) / 6; for ( int i = 0; i < 6; i++ ) foreach ( int s in new[] { -1, 1 } ) { float a = -L + .05f + i * w, b = a + w, y = s * D * .97f; if ( (i, s) is (4, 1) ) continue; G2( V( a, y, .55f ), V( b, y, .55f ), V( b, y, E ), V( a, y, E ) ); if ( (i, s) is not (2, -1) ) G2( V( a, y, E ), V( b, y, E ), V( b, 0, T ), V( a, 0, T ) ); } G2( V( L - .03f, -D * .97f, .5f ), V( L - .03f, D * .97f, .5f ), V( L - .03f, D * .97f, E ), V( L - .03f, -D * .97f, E ) ); } );
		foreach ( int s in new[] { -1, 1 } ) { On( "old", () => { Plank( V( -3.3f, s * .62f, .2f ), V( 3.3f, s * .62f, .2f ), .05f, .5f ); } ); On( "soil", () => Quad( DIRT, V( -3.3f, MathF.Min( s * .64f, s * 1.7f ), .4f ), V( 3.3f, MathF.Min( s * .64f, s * 1.7f ), .4f ), V( 3.3f, MathF.Max( s * .64f, s * 1.7f ), .4f ), V( -3.3f, MathF.Max( s * .64f, s * 1.7f ), .4f ) ) ); for ( int i = 0; i < 5; i++ ) Item( i % 2 == 0 ? "budleja" : "tallgrass_a", V( -2.7f + i * 1.35f, s * 1.2f, .38f ), i * 70, g, .55f + Hash( i, s + 8 ) * .25f, null, false ); } Item( "watering_can", V( 3f, .1f, .02f ), 100, g );
	} );
	Kit( "solar_rack", V( 9, 24, 0 ), 0 ); Kit( "solar_rack:rust", V( 14.6f, 24, 0 ), 0 );
	Kit( "tank_corrugated:steel", V( 23, 11, 0 ), 200 ); Item( "ibc_water_tank", V( 20.6f, 10.4f, .02f ), 0, g ); Item( "ibc_water_tank", V( 20.6f, 11.6f, .02f ), 4, g ); On( "steel", () => { Tube( PAINTED, V( 21.7f, 11, .4f ), V( 16f, 13.2f, .12f ), .03f, 7 ); } );
	// wind generator, stopped
	Kit( "wind_generator", V( 25.5f, 22, 0 ), -45 );
	On( "soil", () => { for ( int r = 0; r < 5; r++ ) Prism( DIRT, 14, 22, (5.2f + r * .95f, -.1f), (5.9f + r * .95f, -.1f), (5.65f + r * .95f, .2f), (5.45f + r * .95f, .2f) ); } ); for ( int i = 0; i < 9; i++ ) Item( i % 3 == 0 ? "tallgrass_b" : "budleja", V( 14.6f + i % 5 * 1.6f, 5.55f + i % 4 * .95f, .15f ), i * 50, g, .4f, null, false ); Kit( "wheelbarrow_garden:rust", V( 12.6f, 7.2f, .02f ), 30 ); Item( "rake01", V( 13.5f, 9.6f, .78f ), 0, g, 1, null, true, Rotation.From( 0, 0, 12 ) );
	Wreck( "wreck_pickup", V( 6.4f, -7.4f, .02f ), 24, "faded_moss", g ); Kit( "axe_stump", V( -17.4f, 10.7f, GL( -17.4f, 10.7f ) ), 0 ); Kit( "logpile_heap", V( -16.2f, 11.8f, GL( -16.2f, 11.8f ) ), 40 ); Kit( "logpile_long", V( -18.2f, 13.2f, GL( -18.2f, 13.2f ) ), 8 ); Kit( "satellite_dish:grey", V( -19.5f, 7.5f, GL( -19.5f, 7.5f ) ), 40 );
	Weeds( g, (7, 16), (8, 20), (18, 16), (21.5f, 13), (27, 8), (-27, 16), (-22, 24), (28, -2) ); Commit( g );
	// Workshop
	Frame( C0 + V( 21, -14, 0 ), 90 );
	{
		const float f = .12f; Timber( 9f, 6.6f, f, 3.2f, .5f, "brown", .02f, "tin", "roofgreen", null, new[] { (-3.6f, -2.5f, 1.2f, 2.2f) }, null, new[] { (-1.6f, 1.6f, f, 2.95f), (2.6f, 3.8f, 1.2f, 2.2f) }, new[] { (-.6f, .6f, 1.2f, 2.2f) } ); Panes( -3.6f, -2.5f, -3.3f, 1.2f, 2.2f, true ); Panes( 2.6f, 3.8f, 3.3f, 1.2f, 2.2f, false ); PaneE( -4.5f, -.6f, .6f, 1.2f, 2.2f, false );
		On( "soil", () => { Quad( DIRT, V( 2, 5f, .02f ), V( -2, 5f, .02f ), V( -1.8f, 3.3f, f ), V( 1.8f, 3.3f, f ) ); } ); Kit( "workbench_timber:pale", V( 4.05f, -1.5f, f ), -90 ); Kit( "board_tools_shadow:green", V( 4.29f, -1.87f, 1.4f ), -90 ); /* on the studs, not behind them, clear of the window */ Kit( "generator_portable:red", V( -3.9f, -2.6f, f ), 30 ); Kit( "cable_reel", V( -3.8f, 2.7f, f ), 40 ); Item( "toolchest", V( 4f, .3f, f ), 180, g ); Item( "modern_shelving_a6", V( -4.3f, 1.2f, f ), 0, g ); Hang( V( 0, 0, 3.1f ), .5f, 8.5f, warm * 1.3f, g ); Commit( g );
	}
}

// ======================================================================= 5. Eagle basin: stone hunting lodge and a small observatory (1045,380), level 108.5
if ( Do( "lodge" ) )
{
	var g = Area( "Eagle lodge and observatory" ); Vector3 C0 = V( 1045, 380, 108.5f ); const float F = .3f, H = 2.95f; Frame( C0 + V( -8, -14.5f, 0 ) );
	{
		StoneShell( -4.8f, -3.2f, 4.8f, 3.2f, H, .42f, STUCCO, "pale", new[] { (-3.2f, -1.8f, 1.15f, 2.3f), (1.8f, 3.2f, 1.15f, 2.3f) }, new[] { (-.7f, .7f, 1.15f, 2.3f) }, new[] { (-.6f, .6f, F, F + 2.44f), (-3.4f, -2f, 1.15f, 2.3f), (2f, 3.4f, 1.15f, 2.3f) } );
		float Gb( float s ) => H + (3.2f - MathF.Abs( s - 3.2f )) * .85f; Boarding( "brown", V( 4.76f, -3.2f, 0 ), V( 4.76f, 3.2f, 0 ), H, Gb, 0, new (float, float, float, float)[0] ); Boarding( "brown", V( -4.76f, 3.2f, 0 ), V( -4.76f, -3.2f, 0 ), H, Gb, 0, new (float, float, float, float)[0] ); Pitched( 9.6f, 6.4f, H, .85f, .5f, "slate", "slate" );
		On( "floor", () => { for ( int i = 0; i < 28; i++ ) Plank( V( -4.4f, -2.7f + i * .2f, F - .03f ), V( 4.4f, -2.7f + i * .2f, F - .03f ), .194f, .06f ); } );
		foreach ( var (a, b) in new[] { (-3.2f, -1.8f), (1.8f, 3.2f) } ) Window( V( a, -3.2f, 0 ), V( b, -3.2f, 0 ), 1.15f, 2.3f, 2, "brown", false, true, .18f ); foreach ( var (a, b) in new[] { (-3.4f, -2f), (2f, 3.4f) } ) Window( V( b, 3.2f, 0 ), V( a, 3.2f, 0 ), 1.15f, 2.3f, 2, "brown", false, true, .18f ); Window( V( 4.8f, -.7f, 0 ), V( 4.8f, .7f, 0 ), 1.15f, 2.3f, 2, "brown", false, true, .18f );
		DoorX( "wooden_door_01a", -.6f, .6f, 3f, F, -100, new Color( .42f, .29f, .2f ), g, "timber", .3f ); StepTo( -.9f, .9f, 3.24f, 3.95f, .15f );
		// hearth and chimney on the west gable
		void Stack( float x0, float y0, float x1, float y1, float z0, float z1 ) { On( "mortar", () => Box( ROUGH, V( x0, y0, z0 ), V( x1, y1, z1 ) ) ); On( "stone", () => { Rubble( V( x0, y0, z0 ), V( 1, 0, 0 ), V( 0, -1, 0 ), x1 - x0, z1 - z0 ); Rubble( V( x1, y0, z0 ), V( 0, 1, 0 ), V( 1, 0, 0 ), y1 - y0, z1 - z0 ); Rubble( V( x1, y1, z0 ), V( -1, 0, 0 ), V( 0, 1, 0 ), x1 - x0, z1 - z0 ); Rubble( V( x0, y1, z0 ), V( 0, -1, 0 ), V( -1, 0, 0 ), y1 - y0, z1 - z0 ); } ); }
		Stack( -5.7f, -.8f, -4.86f, .8f, -.3f, 3f ); Stack( -5.6f, -.5f, -4.9f, .5f, 3f, 6.7f ); Stack( -4.4f, -1.1f, -3.75f, -.6f, F, F + 1.05f ); Stack( -4.4f, .6f, -3.75f, 1.1f, F, F + 1.05f ); Stack( -4.4f, -1.1f, -3.75f, 1.1f, F + 1.05f, H + .1f );
		On( "dark", () => { Box( ROUGH, V( -4.4f, -.6f, F ), V( -4.36f, .6f, F + 1.05f ) ); Box( ROCK2, V( -4.36f, -1.05f, F ), V( -3.3f, 1.05f, F + .05f ) ); } ); On( "bark", () => { for ( int i = 0; i < 4; i++ ) Pole( V( -4.15f + i % 3 * .13f, -.35f, F + .12f + i / 3 * .11f ), V( -4.12f + i % 3 * .12f, .35f, F + .12f + i / 3 * .11f ), .06f, -1, 7 ); } ); On( "timber", () => Plank( V( -3.68f, -1.2f, F + 1.2f ), V( -3.68f, 1.2f, F + 1.2f ), .3f, .1f ) ); Light( V( -3.6f, 0, F + .6f ), 5, new Color( 1f, .5f, .2f ) * 1.4f, g );
		// four places, four coats' pegs, one card game nobody finished
		Item( "wooden_table_02", V( -.6f, -1.1f, F ), 90, g ); foreach ( var (x, y, a) in new[] { (-1.2f, -1.95f, 180f), (.1f, -1.95f, 170f), (-1.2f, -.2f, 0f) } ) Kit( "chair_log:dark", V( x, y, F ), a, .1f ); KitT( "chair_log", V( .9f, .55f, F + .40f ), Rotation.From( 0, 200, 88 ), "dark" );
		On( "linen", () => { for ( int i = 0; i < 14; i++ ) At( V( -1.25f + Hash( i, 21 ) * 1.3f, -1.4f + Hash( i, 22 ) * .6f, F + .942f + i * .0007f ), Hash( i, 23 ) * 180, () => Box( GLOSS, V( -.03f, -.045f, 0 ), V( .03f, .045f, .0006f ) ) ); } ); Lantern( V( -.6f, -1.1f, F + .94f ), g, 6.5f, 1.3f );
		Kit( "bed_bunk:green", V( 3.3f, -2.2f, F ), -90 ); Kit( "bed_bunk:navy", V( 3.3f, 2.2f, F ), -90 ); Kit( "logpile_short:dark", V( -4.1f, 1.65f, F ), 90 ); Item( "cabinet_a3", V( 4.15f, 0, F ), 180, g ); On( "timber", () => { Plank( V( 1.75f, 2.74f, 1.95f ), V( .75f, 2.74f, 1.95f ), .03f, .12f ); foreach ( float z in new[] { 1.5f, 1.8f } ) Plank( V( -1.7f, 2.72f, z ), V( -.8f, 2.72f, z ), .08f, .05f ); } ); On( "dark", () => { for ( int i = 0; i < 4; i++ ) Tube( PAINTED, V( .87f + i * .25f, 2.73f, 1.95f ), V( .87f + i * .25f, 2.62f, 1.98f ), .012f, 6 ); } );
		Label( "GUEST BOOK\n4 IN, 3 OUT", V( -1.25f, 2.7f, 2.12f ), -90, .07f, new Color( .16f, .1f, .06f ), g ); Weeds( g, (-5.8f, 2.4f), (5.4f, -3.4f), (3, -3.9f), (-2, -3.8f) ); Commit( g );
	}
	// Observatory: twelve-sided stone drum, slit dome, refractor on a pier
	Frame( C0 + V( -5.5f, 18.5f, 0 ) );
	{
		const float R = 3.1f, HD = 2.75f, RD = 3.32f; float seg = R * MathF.Tan( MathF.PI / 12 ) * 2;
		On( "concrete", () => { Lathe( SLAB, V( 0, 0, -.4f ), Vector3.Up, new[] { (R + .2f, 0f), (R + .2f, .4f + .15f), (0f, .4f + .15f) }, 24 ); Lathe( ROUGH, V( 0, 0, HD ), Vector3.Up, new[] { (R - .3f, 0f), (R + .22f, 0f), (R + .22f, .16f), (R - .3f, .16f), (R - .3f, 0f) }, 24 ); Lathe( ROUGH, V( 0, 0, .1f ), Vector3.Up, new[] { (.45f, 0f), (.32f, 1.3f), (0f, 1.3f) }, 12 ); } );
		for ( int i = 0; i < 12; i++ ) At( default, i * 30, () => { if ( i == 9 ) StoneWall( V( R, -seg / 2, 0 ), V( R, seg / 2, 0 ), HD, .3f, GLOSS, "pale", (seg / 2 - .56f, seg / 2 + .56f, .15f, 2.57f) ); else if ( i is 0 or 6 ) StoneWall( V( R, -seg / 2, 0 ), V( R, seg / 2, 0 ), HD, .3f, GLOSS, "pale", (seg / 2 - .3f, seg / 2 + .3f, 1.3f, 2.1f) ); else StoneWall( V( R, -seg / 2, 0 ), V( R, seg / 2, 0 ), HD, .3f, GLOSS, "pale" ); } );
		DoorX( "wooden_door_01a", -.55f, .55f, -R + .15f, .15f, 95, new Color( .24f, .32f, .36f ), g, "timber", .3f );
		At( V( 0, 0, HD + .16f ), 215, () =>
		{
			const int NT = 40, NP = 9; Vector3 P( float t, float p, float r ) => V( MathF.Cos( t ) * MathF.Cos( p ) * r, MathF.Sin( t ) * MathF.Cos( p ) * r, .25f + MathF.Sin( p ) * r ); bool Open( Vector3 c ) => MathF.Abs( c.y ) < .55f && c.x > -.7f && c.z > .55f;
			On( "silver", () =>
			{
				Lathe( PAINTED, default, Vector3.Up, new[] { (RD, 0f), (RD, .26f) }, NT ); Lathe( PAINTED, default, Vector3.Up, new[] { (RD - .05f, 0f), (RD - .05f, .26f) }, NT, true );
				for ( int i = 0; i < NT; i++ ) for ( int j = 0; j < NP; j++ ) { float t0 = i * MathF.Tau / NT, t1 = (i + 1) * MathF.Tau / NT, p0 = j * MathF.PI / 2 / NP, p1 = (j + 1) * MathF.PI / 2 / NP; if ( Open( P( (t0 + t1) / 2, (p0 + p1) / 2, RD ) ) ) continue; foreach ( float r in new[] { RD, RD - .05f } ) { var q = j == NP - 1 ? new[] { P( t0, p0, r ), P( t1, p0, r ), P( 0, p1, r ) } : new[] { P( t0, p0, r ), P( t1, p0, r ), P( t1, p1, r ), P( t0, p1, r ) }; Face( PAINTED, r < RD ? q.Reverse().ToArray() : q ); } }
			} );
			On( "steel", () => { foreach ( int s in new[] { -1, 1 } ) { Vector3 S0( float p ) { float y = s * .62f, r = MathF.Sqrt( (RD + .05f) * (RD + .05f) - y * y ); return V( MathF.Cos( p ) * r, y, .25f + MathF.Sin( p ) * r ); } for ( int k = 0; k < 14; k++ ) Bar( PAINTED, S0( .08f + k * .125f ), S0( .08f + (k + 1) * .125f ), .1f, .14f ); } } );
		} );
		Kit( "telescope_refractor", V( 0, 0, 1.4f ), 215 );
		On( "timber", () => { Plank( V( 1.5f, 2.2f, .95f ), V( 2.55f, .95f, .95f ), .5f, .04f ); foreach ( var (x, y) in new[] { (1.55f, 2.05f), (2.4f, 1.05f) } ) Plank( V( x, y, .15f ), V( x, y, .93f ), .07f, .07f ); } ); Item( "office_chair", V( 1.35f, .9f, .15f ), 220, g ); Item( "books_02", V( 1.95f, 1.62f, .99f ), 0, g, 1, null, false, Rotation.From( 0, 40, 90 ) ); Item( "lantern", V( 2.3f, 1.25f, .97f ), 0, g, 1, null, false ); Light( V( 1.7f, 1.2f, 2f ), 5, new Color( 1f, .32f, .22f ) * 1.3f, g );
		At( default, 150, () => { On( "linen", () => Box( CLOTH, V( 2.74f, -.6f, 1.3f ), V( 2.75f, .6f, 2f ) ) ); Label( "NOT A STAR. IT DIPS BEHIND\nHIGH BOWL AT 4:14\nEVERY CLEAR NIGHT.", V( 2.73f, 0, 1.66f ), 180, .06f, new Color( .12f, .1f, .16f ), g, 500 ); } );
		StepTo( -.8f, .8f, -R - .7f, -R - .2f, .08f ); Weeds( g, (-3.6f, -1), (3.7f, 1), (1, 3.7f) ); Commit( g );
	}
	// Level plot for players, pegged out and never built on
	Frame( C0 ); foreach ( var (x, y) in new[] { (7f, -24f), (30f, -24f), (30f, 14f), (7f, 14f) } ) { On( "old", () => Plank( V( x, y, -.3f ), V( x, y, .7f ), .06f, .06f ) ); On( "orange", () => Bar( PAINTED, V( x, y, .55f ), V( x, y, .68f ), .064f, .064f ) ); }
	On( "old", () => { foreach ( float y in new[] { 8.2f, 9.6f } ) Plank( V( 5.6f, y, -.4f ), V( 5.6f, y, 1.7f ), .1f, .1f ); foreach ( float z in new[] { 1.1f, 1.35f, 1.6f } ) Plank( V( 5.52f, 8.05f, z ), V( 5.52f, 9.75f, z ), .24f, .03f, V( 1, 0, 0 ) ); } ); Label( "EAGLE BASIN\nPLOT 9 · UNSOLD", V( 5.49f, 8.9f, 1.36f ), 180, .15f, new Color( .9f, .85f, .7f ), g ); Kit( "fire_ring:dark", V( 1, -6, GL( 1, -6 ) ), 0 ); Kit( "bench_log_whole:grey", V( 1.2f, -7.9f, GL( 1.2f, -7.9f ) ), 184 ); Item( "old_bench", V( -.9f, -6, 0 ), 0, g ); Weeds( g, (-14, -20), (-13, -4), (5, -22), (2, 14), (-1, 24), (31, 16) );
	Commit( g );
}

// ======================================================================= 6. Kessler Salvage, on the bench above the quarry (960,-165), level 64.8
if ( Do( "scrap" ) )
{
	var g = Area( "Kessler Salvage" ); Vector3 C0 = V( 960, -165, 64.8f ); Frame( C0 );
	// Player yard stays clear: local x -10..40, y -26..10
	Patch( "ground", GRAVEL, -72, 72, -34, 34, ( x, y ) => MathF.Max( MathF.Min( MathF.Min( x + 28, 66 - x ), MathF.Min( y + 31, 30 - y ) ), MathF.Min( MathF.Min( x + 67, 5 - x ), MathF.Min( y + 5, 8.5f - y ) ) ), .11f, 2.5f ); Commit( g ); Frame( C0 + V( 0, 0, .06f ) );   // the drawn terrain mesh is coarser than its collision, so 5 cm of gravel is not enough here
	ChainFence( V( -68, -33, 0 ), V( 68, -33, 0 ), g ); ChainFence( V( 68, -33, 0 ), V( 68, 30, 0 ), g ); ChainFence( V( -68, 30, 0 ), V( -68, 6.4f, 0 ), g ); ChainFence( V( -68, -7.2f, 0 ), V( -68, -33, 0 ), g );
	On( "old", () => { foreach ( float y in new[] { 6.2f, -7f } ) Pole( V( -68, y, -.5f ), V( -68, y, 5.6f ), .16f, .13f, 10 ); } ); On( "red", () => Box( FLAKED, V( -68.12f, -7.4f, 4.3f ), V( -68.02f, 6.6f, 5.5f ) ) ); Label( "KESSLER SALVAGE", V( -68.14f, -.4f, 5.05f ), 180, .72f, new Color( .92f, .86f, .7f ), g, 900 ); Label( "CARS CRUSHED WHILE YOU WAIT", V( -68.14f, -.4f, 4.5f ), 180, .26f, new Color( .92f, .86f, .7f, .8f ), g );
	// Weighbridge and office
	On( "steel", () => { Box( FLAKED, V( -55, -1.2f, -.1f ), V( -44, 2.4f, .11f ) ); } ); On( "yellow", () => { foreach ( float y in new[] { -1.3f, 2.5f } ) Box( FLAKED, V( -55, y - .08f, -.1f ), V( -44, y + .08f, .22f ) ); } );
	At( V( -49, 12.5f, 0 ), 0, () =>
	{
		const float F = .3f, H = 2.95f; On( "concrete", () => Box( SLAB, V( -5.2f, -3.2f, -.4f ), V( 5.2f, 3.2f, F ) ) );
		Shell( -5, -3, 5, 3, H, .22f, BLOCKS, GLOSS, "cream", "pale", new[] { (-3.6f, -.6f, 1.1f, 2.4f), (.2f, 1.3f, F, F + 2.42f), (2.2f, 4f, 1.1f, 2.4f) }, new[] { (-1f, 1f, 1.1f, 2.3f) }, new[] { (3f, 4f, 1.6f, 2.3f) }, new[] { (-1.4f, .6f, 1.1f, 2.4f) } );
		Window( V( -3.6f, -3, 0 ), V( -.6f, -3, 0 ), 1.1f, 2.4f, 3 ); Window( V( 2.2f, -3, 0 ), V( 4, -3, 0 ), 1.1f, 2.4f, 2 ); Window( V( 5, -1, 0 ), V( 5, 1, 0 ), 1.1f, 2.3f, 2, "steel", true ); Window( V( -5, .6f, 0 ), V( -5, -1.4f, 0 ), 1.1f, 2.4f, 2 ); Window( V( 4, 3, 0 ), V( 3, 3, 0 ), 1.6f, 2.3f, 1 );
		float Gb( float s ) => H + (3 - MathF.Abs( s - 3 )) * .4f; Boarding( "old", V( 4.95f, -3, 0 ), V( 4.95f, 3, 0 ), H, Gb, 0, new (float, float, float, float)[0] ); Boarding( "old", V( -4.95f, 3, 0 ), V( -4.95f, -3, 0 ), H, Gb, 0, new (float, float, float, float)[0] ); Pitched( 10, 6, H, .4f, .5f, "tin", "roof" );
		DoorX( "metaldoor03a", .2f, 1.3f, -2.88f, F, 105, new Color( .62f, .3f, .2f ), g ); StepTo( 0, 1.5f, -3.9f, -3.2f, .15f ); On( "brown", () => { Box( WOOD, V( -4.2f, -1.4f, F ), V( -1f, -.9f, F + 1.02f ) ); Box( WOOD, V( -4.3f, -1.5f, F + 1.02f ), V( -.9f, -.8f, F + 1.06f ) ); } );
		Item( "wooden_desk_01", V( -2.6f, 1.6f, F ), -90, g ); Item( "office_chair", V( -2.5f, .7f, F ), 90, g ); Item( "cabinet_a3", V( -4.6f, 2f, F ), 0, g ); Item( "cabinetb", V( -.2f, 2.5f, F ), -90, g ); Kit( "sofa_loose:rust", V( 3f, 2.2f, F ), 0 ); Item( "tv", V( 4.4f, -1.9f, F + .8f ), 150, g ); Item( "cabinet_a3", V( 4.45f, -1.9f, F ), 180, g ); KitPut( "clock_facade", W( V( -4.76f, 1.7f, 2.4f ) ), heading + nestYaw + 90, here, null, .32f ); Item( "car_seat", V( 1.9f, .5f, F ), 230, g );
		On( "linen", () => Box( CLOTH, V( -3.4f, 2.76f, 1.4f ), V( -1.8f, 2.775f, 2.2f ) ) ); Label( "BLUE SEDAN, NO PLATES.\nMAN PAID CASH TO WATCH IT GO.\nWE CRUSHED THE OTHER ONE.", V( -2.6f, 2.755f, 1.8f ), -90, .075f, new Color( .14f, .12f, .18f ), g, 500 );
		Hang( V( -2.4f, .2f, H + .3f ), .5f, 7, warm * 1.2f, g ); Hang( V( 2.6f, .2f, H + .3f ), .5f, 6, warm, g );
	} );
	// Stacks of crushed cars under the gantry, three rows with a slot behind them
	for ( int r = 0; r < 2; r++ ) for ( int c = 0; c < 11; c++ ) { int top = 1 + (int)(Hash( c, r + 90 ) * 3.6f); if ( c is 5 or 6 ) continue; for ( int k = 0; k < top; k++ ) { float h = Hash( c * 5 + k, r + 60 ); Item( "scrap_block", V( -8 + c * 3.1f + (h - .5f) * .25f, 18.4f + r * 2.7f + (Hash( k, c + 70 ) - .5f) * .2f, -.19f + k * .955f ), (h > .5f ? 180 : 0) + (h - .5f) * 7, g, 1, Color.Lerp( Color.White, ((c + k * 2 + r) % 4) switch { 0 => new Color( .75f, .42f, .32f ), 1 => new Color( .5f, .62f, .72f ), 2 => new Color( .85f, .8f, .65f ), _ => new Color( .6f, .6f, .58f ) }, .55f ) ); } }
	// Gantry crane on rails, still holding the last car
	{
		const float YA = 14.2f, YB = 26.4f, Z = 9.2f, X = 9.4f; On( "steel", () => { foreach ( float y in new[] { YA, YB } ) { Box( RUST, V( -14, y - .04f, 0 ), V( 32, y + .04f, .16f ) ); for ( float x = -14; x < 32; x += 1.5f ) Box( ROUGH, V( x, y - .5f, -.1f ), V( x + .24f, y + .5f, .09f ) ); } } );
		On( "yellow", () =>
		{
			foreach ( float y in new[] { YA, YB } ) { foreach ( int s in new[] { -1, 1 } ) Bar( FLAKED, V( X + s * 2.4f, y, .55f ), V( X + s * .8f, y, Z ), .28f, .28f ); Bar( FLAKED, V( X - 2.7f, y, .55f ), V( X + 2.7f, y, .55f ), .3f, .34f ); Bar( FLAKED, V( X - 1.75f, y, 4.2f ), V( X + 1.75f, y, 4.2f ), .16f, .2f ); }
			foreach ( int s in new[] { -1, 1 } ) { IBeam( FLAKED, V( X + s * .8f, YA - 1.6f, Z + .3f ), V( X + s * .8f, YB + 1.6f, Z + .3f ), Vector3.Up, .7f, .3f ); } for ( float y = YA - 1.4f; y < YB + 1.6f; y += 1.9f ) Bar( FLAKED, V( X - .8f, y, Z + .3f ), V( X + .8f, y, Z + .3f ), .1f, .16f );
			Box( FLAKED, V( X - 1f, 19, Z + .68f ), V( X + 1f, 21, Z + 1.35f ) ); Box( FLAKED, V( X - 2.4f, YA - 1.35f, Z - 2.5f ), V( X - .9f, YA - .2f, Z - .35f ) );
		} );
		On( "glass", () => Quad( GLASS, V( X - 2.3f, YA - 1.36f, Z - 1.6f ), V( X - 1f, YA - 1.36f, Z - 1.6f ), V( X - 1f, YA - 1.36f, Z - .6f ), V( X - 2.3f, YA - 1.36f, Z - .6f ) ) ); On( "dark", () => { foreach ( float y in new[] { YA, YB } ) foreach ( float x in new[] { X - 2.1f, X - 1.3f, X + 1.3f, X + 2.1f } ) Tube( PAINTED, V( x, y - .09f, .36f ), V( x, y + .09f, .36f ), .22f, 14 ); foreach ( float x in new[] { X - .3f, X + .3f } ) Tube( PAINTED, V( x, 20, 6f ), V( x, 20, Z + .7f ), .018f, 5, false ); Box( PAINTED, V( X - .4f, 19.8f, 5.6f ), V( X + .4f, 20.2f, 6.05f ) ); Tube( PAINTED, V( X, 20, 5.35f ), V( X, 20, 5.6f ), .06f, 8 ); foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Tube( PAINTED, V( X, 20, 5.38f ), V( X, 20, 3.05f ) + Rotation.From( 5, 12, -4 ) * V( a > 0 ? .15f : -.82f, b * .55f, 1.15f ), .014f, 4, false ); } );
		Wreck( "wreck_saloon_shell", V( X, 20, 3.05f ), 0, "faded_red", g, Rotation.From( 5, 12, -4 ), "wreckhung" );   // its slings are tied to the edges of the roof
	}
	// Baling press
	Kit( "press_baling", V( 44, 18, .0f ), 0 ); On( "concrete", () => Box( ROUGH, V( 40, 16, -.3f ), V( 48.4f, 20, .02f ) ) ); Item( "scrap_block", V( 42.2f, 18, .1f ), 0, g );
	// Cars waiting their turn, tyres sorted by the fence, engines and drums
	foreach ( var (id, x, y, a, v) in new[] { ("wreck_saloon_crushed", 57f, 14f, 88f, "moss"), ("wreck_van", 60.6f, 13.6f, 92f, "grey"), ("wreck_estate", 57f, 8f, 94f, "sky"), ("wreck_pickup", 60.6f, 7.4f, 86f, "sand"), ("wreck_saloon_crushed", 57.1f, -8f, 90f, "sand"), ("wreck_hatch", 60.6f, -8.2f, 270f, "red"), ("wreck_van", 57f, -14f, 91f, "sky"), ("wreck_saloon", 60.8f, -14.4f, 87f, "grey") } ) Wreck( id, V( x, y, .02f ), a, "faded_" + v, g );
	Wreck( "wreck_hatch_shell", V( 57.1f, 14f, 1.13f ), 82, "faded_red", g, Rotation.From( 1.5f, 0, 2 ), "wreckstack" ); Wreck( "wreck_saloon_shell", V( 57, -8.1f, 1.13f ), 97, "faded_sky", g, Rotation.From( -1, 0, -2 ), "wreckstack" ); Wreck( "trailer_low", V( -23.9f, 23.96f, .02f ), 8, "dark", g );
	On( "tyre", () => { for ( int s = 0; s < 6; s++ ) for ( int i = 0; i < 6 - s % 3; i++ ) Tyre( V( 64.8f + s % 2 * .85f + Hash( i, s ) * .08f, -28f + s / 2 * .95f + Hash( i, s + 5 ) * .08f, .16f + i * .235f ), Vector3.Up ); for ( int i = 0; i < 4; i++ ) Tyre( V( 63.6f, -29.3f + i * 1.1f, .38f ), V( 1, .1f, .25f ) ); } ); Drums( "drum", (49.6f, 19.6f, .02f), (50.2f, 19.2f, .02f), (50.1f, 20f, .02f) ); Drums( "drumblue", (-42.6f, 13.6f, .02f), (-42.5f, 14.4f, .02f) ); Item( "skip", V( -25.5f, 17f, .02f ), 82, g ); Kit( "engine_block", V( 51.6f, 21.4f, .02f ), 30 ); Kit( "engine_block:rust", V( 50.4f, 21.9f, .02f ), -20 ); Kit( "car_parts", V( 53.0f, 19.2f, .02f ), 60 ); Kit( "car_parts:red", V( -37.6f, 21.4f, .02f ), 200 ); Kit( "wheel_truck", V( 63.0f, -24.6f, .02f ), 0 ); Kit( "wheel_truck:dusty", V( 62.6f, -23.2f, .02f ), 60 ); Kit( "car_door:sky", V( -54.3f, 11.0f, .02f ), -90 ); Kit( "pallet_stack:grey", V( -41.4f, 11.4f, .02f ), 10 ); Kit( "cable_reel", V( -39.6f, 12.2f, .02f ), 40 ); Item( "scrap_ball", V( -30f, 25, .02f ), 0, g ); Item( "scrap_ball", V( -33.5f, 24.5f, .02f ), 80, g );
	// The box nobody opens: behind the stacks, doors facing the cliff, a whole car inside
	Item( "shipping_container_open", V( 23.5f, 28.4f, .02f ), 180, g ); At( V( 23.6f, 28.4f, .17f ), 0, () => { Wreck( "car_saloon_unplated", V( .3f, 0, 0 ), 0, null, g ); Light( V( -2.4f, .5f, 2f ), 4.5f, new Color( .8f, .9f, 1f ), g ); } ); Label( "HOLD. DO NOT PRESS.", V( 21.6f, 27.1f, 1.9f ), -90, .16f, new Color( .8f, .75f, .6f ), g );
	foreach ( var (x, y, a) in new[] { (-14f, 11.5f, 300f), (50f, -29f, 120f) } ) { Kit( "mast_flood:rust", V( x, y, 0 ), 0 ); On( "lit", () => { foreach ( float o in new[] { -.5f, .5f } ) Box( LIGHT, V( x + o - .14f, y - .15f, 7.238f ), V( x + o + .14f, y + .08f, 7.25f ) ); } ); Light( V( x, y - .2f, 6.9f ), 20, warm * 1.8f, g ); }
	Weeds( g, (-55, 10), (-43, 16.5f), (-60, 20), (-36, 28), (12, 28.6f), (36, 28), (46, 26), (66, 22), (-64, -20), (-40, -30), (4, -31.6f), (30, -31.8f), (54, -31), (-56, -14) );
	Commit( g );
}

// ======================================================================= 7. Three small finds beside the trails
if ( Do( "finds" ) )
{
	var g = Area( "Trail finds" );
	// a) Eagle Trail (933,438): a cairn whose top stone points at the box buried six metres away
	Frame( V( 933, 438, Ground( 933, 438 ) ) ); KitPut( "cairn_tall", W( V( 0, 0, GL( 0, 0 ) - .06f ) ), 145, here, null, 1.4f );   // its long top stone points at the box
	{
		var d = Rotation.FromYaw( 55 ) * Vector3.Forward; float bx = d.x * 6, by = d.y * 6, bz = GL( bx, by ); On( "soil", () => { Lathe( DIRT, V( bx + .95f, by + .5f, GL( bx + .95f, by + .5f ) - .12f ), Vector3.Up, new[] { (.75f, 0f), (.5f, .26f), (.2f, .36f), (0f, .37f) }, 11 ); Lathe( DIRT, V( bx, by, bz - .1f ), Vector3.Up, new[] { (.85f, 0f), (.62f, .2f), (.42f, .22f), (.4f, .11f), (0f, .11f) }, 14 ); } );
		At( V( bx, by, bz + .02f ), 30, () => { Kit( "box_buried", V( 0, 0, .02f ), 0 ); Item( "healthkit", V( .17f, 0, .085f ), 10, g ); Label( "PAID. FORGET THE NUMBER.", V( -.13f, -.02f, .085f ), 0, .02f, new Color( .1f, .1f, .2f ), g );
		{ var note = g.Children.Last( q => q.Name == "Lettering" ); var up = scene.Trace.Ray( note.WorldPosition + Vector3.Up * .2f * U, note.WorldPosition - Vector3.Up * .2f * U ).IgnoreGameObjectHierarchy( note ).UseRenderMeshes( true ).Run(); if ( up.Hit && !up.StartedSolid ) note.WorldPosition = up.EndPosition + Vector3.Up * .15f; note.WorldRotation = Rotation.LookAt( Vector3.Down, Rotation.FromYaw( heading + nestYaw ).Forward ); }   // it lies on the papers
	} );
		On( "old", () => { Plank( V( bx + 1f, by + .4f, GL( bx + 1, by + .4f ) + .1f ), V( bx + 1.25f, by + .85f, GL( bx + 1, by + .4f ) + 1.25f ), .035f, .035f ); } ); On( "dark", () => At( V( bx + 1f, by + .4f, GL( bx + 1, by + .4f ) + .06f ), 30, () => Box( PAINTED, V( -.1f, -.015f, -.1f ), V( .1f, .015f, .22f ) ) ) );
	}
	Commit( g );
	// b) North Pass Trail (717,946): a watcher's platform in the trees above the radar station
	{
		float z0 = Ground( 717, 946 ); Frame( V( 717, 946, z0 ), 38 ); const float Z = 3.12f, R = 1.9f; On( "bark", () => { foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { float z = GL( a * 1.7f, b * 1.7f ); Pole( V( a * 1.7f, b * 1.7f, z - .5f ), V( a * 1.6f, b * 1.6f, 5.35f ), .13f, .1f, 9 ); } } );
		On( "old", () => { for ( int i = 0; i < 20; i++ ) Plank( V( -R, -R + .1f + i * .2f, Z - .03f ), V( R, -R + .1f + i * .2f, Z - .03f ), .19f, .05f ); foreach ( int s in new[] { -1, 1 } ) { Plank( V( s * 1.6f, -R, Z - .15f ), V( s * 1.6f, R, Z - .15f ), .09f, .18f ); Plank( V( s * 1.68f, -1.62f, GL( s * 1.68f, -1.62f ) + .4f ), V( s * 1.64f, 1.62f, Z - .3f ), .05f, .12f ); } for ( int i = 0; i < 5; i++ ) { Plank( V( 1.7f, -1.7f, Z + .14f + i * .19f ), V( 1.7f, 1.7f, Z + .14f + i * .19f ), .03f, .16f ); foreach ( int s in new[] { -1, 1 } ) Plank( V( -1.7f, s * 1.7f, Z + .14f + i * .19f ), V( 1.7f, s * 1.7f, Z + .14f + i * .19f ), .03f, .16f ); } Plank( V( 1.72f, -1.75f, Z + 1.08f ), V( 1.72f, 1.75f, Z + 1.08f ), .2f, .04f ); Plank( V( -.1f, 1.3f, Z + .42f ), V( 1.5f, 1.3f, Z + .42f ), .35f, .05f ); foreach ( float x in new[] { .1f, 1.3f } ) Plank( V( x, 1.3f, Z ), V( x, 1.3f, Z + .4f ), .28f, .06f ); } );
		On( "olive", () => { Ribbed( FLAKED, V( -2.1f, 0, 5.62f ), V( 0, -1, 0 ), V( 1, 0, -.1f ).Normal, -2.1f, 2.1f, _ => 0, _ => 4.3f ); } );
		float foot = GL( -5.1f, 0 ); int n = Math.Max( 8, (int)MathF.Ceiling( (Z - foot) / .24f ) ); float go = 3.2f / (n - 1); Flight( "old", false, V( -1.9f - 3.2f, 0, foot ), V( 1, 0, 0 ), n, (Z - foot) / n, go, 1.45f ); foreach ( int s in new[] { -1, 1 } ) Rail( "old", false, V( -5f, s * .82f, foot + .2f ), V( -1.95f, s * .82f, Z ), .95f, 1.5f );
		Kit( "telescope_tripod", V( 1.2f, -.6f, Z ), 90 ); Kit( "sleeping_bag:navy", V( -1.0f, -1.1f, Z ), 88 ); Kit( "rucksack", V( -1.45f, .4f, Z ), 80 );
		Item( "books_01", V( .6f, 1.3f, Z + .47f ), 0, g, 1, null, false, Rotation.From( 0, 30, 90 ) ); Item( "lantern", V( -1.3f, 1.4f, Z ), 0, g, 1, null, false ); On( "linen", () => Box( CLOTH, V( 1.655f, .3f, Z + .4f ), V( 1.665f, 1.2f, Z + .95f ) ) ); Label( "NIGHT 31: LORRY IN,\nNOT THROUGH THE GATE.\nNOBODY GOT OUT.", V( 1.65f, .75f, Z + .69f ), 180, .055f, new Color( .12f, .1f, .16f ), g, 500 ); Commit( g );
	}
	// c) Hollow Trail (-888,859): the logging camp the hamlet's timber came from
	{
		float z0 = Ground( -888, 859 ); Frame( V( -888, 859, z0 ), 62 ); float G0( float x, float y ) => GL( x, y );
		At( V( 0, 2.6f, 0 ), 0, () =>
		{
			On( "bark", () => { foreach ( float x in new[] { -2.6f, 0f, 2.6f } ) { Pole( V( x, -1.3f, -.6f ), V( x, -1.3f, 2.5f ), .1f, .08f ); Pole( V( x, 1.4f, -.6f ), V( x, 1.4f, 1.45f ), .1f, .08f ); Pole( V( x, -1.7f, 2.62f ), V( x, 1.8f, 1.38f ), .07f ); } Pole( V( -2.9f, -1.3f, 2.5f ), V( 2.9f, -1.3f, 2.5f ), .08f ); Pole( V( -2.9f, 1.4f, 1.5f ), V( 2.9f, 1.4f, 1.5f ), .08f ); } ); On( "roof", () => Ribbed( FLAKED, V( 0, -1.8f, 2.76f ), V( -1, 0, 0 ), V( 0, 3.7f, -1.32f ).Normal, -3f, 2.1f, _ => 0, _ => 3.9f ) );
			On( "old", () => { for ( int i = 0; i < 30; i++ ) if ( Hash( i, 81 ) > .12f ) Plank( V( -2.7f + i * .186f, 1.5f, -.3f ), V( -2.7f + i * .186f, 1.5f, 1.45f ), .175f, .025f, V( 0, 1, 0 ) ); for ( int i = 0; i < 4; i++ ) Plank( V( -2.4f, .35f + i * .27f, .42f ), V( -.3f, .35f + i * .27f, .42f ), .25f, .04f ); foreach ( float x in new[] { -2.2f, -.5f } ) Plank( V( x, .25f, .38f ), V( x, 1.3f, .38f ), .08f, .08f ); foreach ( float x in new[] { -2.2f, -.5f } ) foreach ( float y in new[] { .3f, 1.25f } ) Plank( V( x, y, -.3f ), V( x, y, .38f ), .08f, .08f ); } ); Kit( "sleeping_bag:sand", V( -1.35f, .78f, .44f ), 90 ); Kit( "crate_box:grey", V( 1.2f, .8f, 0 ), 8 ); Item( "lantern", V( 1.2f, .8f, .62f ), 0, g, 1, null, false ); Kit( "jerry_can:rust", V( 2f, .7f, 0 ), 40 ); Kit( "axe_felling:red", V( 2.2f, 1.22f, 0 ), 0 );
		} );
		Kit( "log_deck:grey", V( -4.4f, -4.35f, (GL( -7, -4.4f ) + GL( -2, -4.4f )) / 2 - .06f ), 0 ); foreach ( var (x, y) in new[] { (4.5f, -3f), (6.6f, .4f), (5.8f, 4.6f), (-5.4f, 3.4f), (-7f, .2f), (2.9f, -6f) } ) Kit( "stump_felled stump_felled:grey stump_felled:dark", V( x, y, G0( x, y ) - .02f ), x * 70 );
		Kit( "fire_ring", V( 1.8f, -2, G0( 1.8f, -2 ) ), 20 ); Kit( "cook_tripod:grey", V( 1.8f, -2, G0( 1.8f, -2 ) ), 0 ); Kit( "bench_log_split:grey", V( 3.2f, -.9f, G0( 3.2f, -.9f ) ), 140 ); Item( "woodaxe", V( 4.5f, -3f, G0( 4.5f, -3 ) + .69f ), 20, g );
		On( "old", () => { float z = G0( -1.2f, -8 ); Plank( V( -3f, -7.7f, z + .3f ), V( .6f, -7.7f, z + .3f ), .12f, .2f ); Plank( V( -3f, -8.6f, z + .3f ), V( .6f, -8.6f, z + .3f ), .12f, .2f ); for ( int i = 0; i < 4; i++ ) Plank( V( -2.6f + i, -8.8f, z + .45f ), V( -2.6f + i, -7.5f, z + .45f ), .16f, .06f ); } ); On( "linen", () => Box( CLOTH, V( .7f, 4.07f, 1.0f ), V( 1.5f, 4.085f, 1.38f ) ) ); Label( "MILL WON'T TAKE IT.\nSAWDUST IS IN THE WELL.\nTELL PERRIN.", V( 1.1f, 4.06f, 1.2f ), -90, .042f, new Color( .2f, .12f, .08f ), g, 500 );
		Weeds( g, (-4, 6), (4, 6.5f), (-8, -2), (7.5f, -4), (0, -5.2f) ); Commit( g );
	}
}
// NEXT-SITE
// ---- Settle: the last step of this script. From every sign, wall piece, ceiling lamp and standing piece it traces to the surface that carries it and sets it there,
// 1 to 2 cm in front of a wall, tight under a ceiling, on the ground. Moves are small; what finds nothing to hold on to is listed in the result. Same block in every script of this half.
List<string> Settle( GameObject under, bool dry = false, string leave = "" )
{
	var said = new List<string>(); var skipIds = leave.Split( '|', StringSplitOptions.RemoveEmptyEntries ).ToHashSet(); var lampsHere = under.GetComponentsInChildren<PointLight>( true ).ToArray(); int nText = 0, nWall = 0, nCeil = 0, nFoot = 0;
	string At( Vector3 v ) => $"{v.x / U:0.00},{v.y / U:0.00},{v.z / U:0.00}";
	SceneTraceResult Ray( Vector3 a, Vector3 b, GameObject self ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( self ).UseRenderMeshes( true ).Run();
	const string wallIds = " extinguisher_wall fire_extinguisher hand_dryer consumer_unit fire_exit_light electrical_meter electrical_industrial_panel_1 electrical_industrial_panel_2 clock_01 clock_facade trap_jaw rope_hank light_wall_swan light_wall_lantern light_wall_half light_wall_globe light_wall_picture light_wall_ship lantern_box lantern_barn lantern_cylinder whiteboard_wall whiteboard_blank board_cork board_cork_wide aircon_unit_large_wall ";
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
return new { settled, faceTotal, lampCount, doorCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
