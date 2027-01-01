// Foundry Works (Works Road, west): sawtooth steel foundry, a very large clear hall, rail siding and substation.
// Run from tools: python sb.py cs lib.cs industrial2.cs
const string MP = "metal_painted_c", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", BRICK = "wall_brick_new", BROWN = "wall_brick_c", FLOOR = "concrete_pol_01", CONC = "floor_concrete_a", ROUGH = "materials/sbox/wall/concrete_rough_a.vmat", ASPH = "floor_asphalt_b", WORN = "floor_old_asphalt", ROUGHA = "floor_rough_asphalt", GLASS = "materials/sbox/glass/glass_a.vmat", GLOW = "materials/sbox/fx/light_100.vmat", WOOD = "chipboard_a", STONE = "floor_gravel_b", SOIL = "floor_dirt_a", BITU = "roof_bitumen_panels", TREAD = "steel_diamond_plate_blend_a", CMU = "wall_brick_paint_02";
await Mats( MP, RIB, BRICK, BROWN, FLOOR, CONC, ROUGH, ASPH, WORN, ROUGHA, GLASS, GLOW, WOOD, STONE, SOIL, BITU, TREAD, CMU, "decal_tire_mark_a", "decal_stain_a", "decal_liquid_a", "decal_asphalt_crack_line", "decal_sewer_plate_a" );
repeat[ASPH] = 4; repeat[WORN] = 4; repeat[ROUGHA] = 4; repeat[MP] = 2.4f; repeat[WOOD] = 1.6f; repeat[ROUGH] = 3.2f; repeat[FLOOR] = 4.1f; repeat[STONE] = 3; repeat[SOIL] = 2.5f; repeat[TREAD] = 1.6f;
string K( string g ) => "models/sbox/" + g + ".vmdl";
string PALLET = K( "warehouse/wooden_pallet/pallet" ), DRUM = K( "warehouse/oil_drums/oil_drum_a" ), CRATE1 = K( "warehouse/woodencrates/woodencrate_01" ), CRATE2 = K( "warehouse/woodencrates/woodencrate_02" ), HIBAY = K( "industrial/industrial_light/industrial_light" ), EXT = K( "industrial/fire_extinguisher/fire_extinguisher" ), WALLLIGHT = K( "industrial/wall_light/wall_light" ), COWL = K( "industrial/roof_vents/roof_vent_4" ), S5 = K( "street/street_signs/sign_speed_5" ), CO3 = K( "warehouse/shipping_container/shipping_container_06" ), CO4 = K( "warehouse/shipping_container/shipping_container_04" ), GASB = K( "industrial/gas_cylinder_tall/gas_cylinder_tall" ), DOORFR = K( "doors/doorframes/doorframe_metal_single" ), CHAIR = K( "office/office_chair/office_chair" ), MON = K( "office/computer_monitor_01/computer_monitor_01" ), SEC = K( "street/security_light/security_light" ), CABL = K( "street/street_cabinets/street_cabinet_large" );
await Models( "corrugated_wall_a_128 corrugated_windowframe_a_128 metaldoor02a metaldoor03a electricalindustrialpanel1 electricalindustrialpanel2 street_lamp_short street_cabinet_medium skip toolchest office_desk scrap_ball scrap_block wheelbarrow dangersign01 signagedanger04 fireexitsign fire_exit_light tall_weed_1 grass_weeds_01 metal_fence_panel " + string.Join( ' ', PALLET, DRUM, CRATE1, CRATE2, HIBAY, EXT, WALLLIGHT, COWL, S5, CO3, CO4, GASB, DOORFR, CHAIR, MON, SEC, CABL ) );
var root = Root( "Foundry Works" ); GameObject Kid( string n ) { var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); return g; }
var gFac = Kid( "Foundry building" ); var gMac = Kid( "Foundry machinery" ); var gHall = Kid( "Erecting hall" ); var gRail = Kid( "Rail siding" ); var gSub = Kid( "Substation" ); var gYard = Kid( "Yard" );
var rnd = new Random( 77 ); float R( float a, float b ) => a + (float)rnd.NextDouble() * (b - a); Color C( float r, float g, float b ) => new Color( r, g, b );
var batch = new Dictionary<string, (GameObject p, Color t, bool solid, bool shadow, float smooth, List<(string m, Vector3[] p, Vector2[] uv)> f)>();
void Def( string k, GameObject p, Color t, bool solid = true, bool shadow = true, float smooth = 0 ) => batch[k] = (p, t, solid, shadow, smooth, new());
void In( string k, Action build ) { var keep = faces.ToList(); faces.Clear(); build(); batch[k].f.AddRange( faces ); faces.Clear(); faces.AddRange( keep ); }
Def( "Brickwork", gFac, C( .86f, .66f, .60f ) ); Def( "Plinth brick", gFac, C( 1f, 1f, 1f ) ); Def( "Stone dressings", gFac, C( 1.25f, 1.24f, 1.22f ) ); Def( "Foundry steel", gFac, C( .30f, .38f, .36f ) ); Def( "Steel windows", gFac, C( .16f, .24f, .21f ), false ); Def( "Glazing", gFac, Color.White, true, false ); Def( "Sawtooth roof", gFac, C( .44f, .46f, .47f ) ); Def( "Sawtooth lining", gFac, C( .66f, .67f, .65f ), false, false ); Def( "Dark trim", gFac, C( .13f, .15f, .16f ) ); Def( "Foundry floor", gFac, C( .74f, .73f, .72f ) ); Def( "Foundry sand", gMac, C( .42f, .39f, .36f ), false, false ); Def( "Flat roofs", gFac, C( .8f, .8f, .8f ) ); Def( "Shutters", gFac, C( .40f, .47f, .46f ) );
Def( "Safety yellow", gMac, C( .93f, .66f, .06f ) ); Def( "Floor marks", gMac, C( .90f, .68f, .10f ), false, false ); Def( "Machine green", gMac, C( .30f, .42f, .36f ), true, true, 40 ); Def( "Machine cream", gMac, C( .82f, .80f, .72f ), true, true, 40 ); Def( "Machine grey", gMac, C( .46f, .48f, .49f ), true, true, 40 ); Def( "Bright steel", gMac, C( .80f, .81f, .83f ), true, true, 40 ); Def( "Black iron", gMac, C( .15f, .145f, .14f ), true, true, 40 ); Def( "Black rubber", gMac, C( .07f, .07f, .08f ) ); Def( "Rusty castings", gMac, C( .42f, .25f, .17f ), true, true, 40 ); Def( "Red pipework", gMac, C( .62f, .08f, .06f ), false, true, 40 ); Def( "Bench tops", gMac, C( .82f, .70f, .55f ) ); Def( "Firebrick", gMac, C( .95f, .80f, .62f ) ); Def( "Molten", gMac, new Color( 1f, .30f, .04f ), false, false );
Def( "Hall steel", gHall, C( .58f, .24f, .15f ) ); Def( "Hall purlins", gHall, C( .72f, .74f, .76f ), false ); Def( "Hall plinth", gHall, C( .80f, .80f, .80f ) ); Def( "Hall trim", gHall, C( .14f, .19f, .16f ) ); Def( "Hall roof", gHall, C( .40f, .46f, .43f ) ); Def( "Hall lining", gHall, C( .82f, .83f, .82f ), false, false ); Def( "Hall gables", gHall, C( .80f, .76f, .64f ) ); Def( "Hall floor", gHall, C( .94f, .94f, .94f ) ); Def( "Hall joints", gHall, C( .2f, .2f, .2f ), false, false ); Def( "Hall doors", gHall, C( .24f, .38f, .32f ) ); Def( "Hall marks", gHall, C( .90f, .68f, .10f ), false, false ); Def( "Glow", gHall, C( 1f, .95f, .86f ), false, false );
Def( "Ballast", gRail, C( .62f, .60f, .58f ) ); Def( "Sleepers", gRail, C( .20f, .20f, .21f ), false ); Def( "Rails", gRail, C( .42f, .33f, .28f ), false ); Def( "Platform", gRail, C( .90f, .89f, .86f ) ); Def( "Platform lines", gRail, C( .88f, .88f, .84f ), false, false ); Def( "Canopy steel", gRail, C( .16f, .30f, .27f ) ); Def( "Wagon steel", gRail, C( .33f, .20f, .15f ), true, true, 40 ); Def( "Wagon deck", gRail, C( .34f, .33f, .33f ) ); Def( "Wheels", gRail, C( .26f, .24f, .23f ), true, true, 40 ); Def( "Signal red", gRail, C( .62f, .07f, .05f ) );
Def( "Galvanised", gSub, C( .70f, .73f, .75f ), true, true, 40 ); Def( "Transformer grey", gSub, C( .44f, .50f, .50f ), true, true, 40 ); Def( "Porcelain", gSub, C( .34f, .17f, .11f ), false, true, 40 ); Def( "Copper", gSub, C( .58f, .60f, .62f ), false, true, 40 ); Def( "Sub concrete", gSub, C( .86f, .86f, .84f ) ); Def( "Sub gravel", gSub, C( .78f, .77f, .75f ) );
Def( "Asphalt", gYard, Color.White ); Def( "Concrete", gYard, C( .94f, .94f, .93f ) ); Def( "Concrete dark", gYard, C( .80f, .80f, .80f ) ); Def( "Worn asphalt", gYard, C( .50f, .50f, .52f ), false, false ); Def( "Dark patches", gYard, C( .95f, .95f, .97f ), false, false ); Def( "White lines", gYard, C( .86f, .86f, .82f ), false, false ); Def( "Yellow lines", gYard, C( .88f, .64f, .10f ), false, false ); Def( "Yard steel", gYard, C( .18f, .24f, .28f ) ); Def( "Fence posts", gYard, C( .55f, .58f, .60f ) ); Def( "Sign board", gYard, C( .10f, .20f, .18f ) ); Def( "Stock steel", gYard, C( .38f, .32f, .29f ) ); Def( "Bollards", gYard, C( .93f, .66f, .06f ), true, true, 40 ); Def( "Bollard bands", gYard, C( .06f, .06f, .07f ), false, true, 40 ); Def( "Wear", gYard, Color.White, false, false );
// ---- shape helpers
void Prism( string m, Vector2[] s, Vector3 a, Vector3 b, Vector3 up )
{
	Extrude( m, s, a, b, up ); var f = (b - a).Normal; var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal;
	Face( m, s.Select( q => a + r * q.x + w * q.y ).ToArray() ); Face( m, s.Reverse().Select( q => b + r * q.x + w * q.y ).ToArray() );
}
Vector2[] Ring( float rad, int n = 12 ) => Enumerable.Range( 0, n ).Select( i => new Vector2( MathF.Cos( i * MathF.Tau / n ), MathF.Sin( i * MathF.Tau / n ) ) * rad ).ToArray();
void Tube( string m, float rad, int n, params Vector3[] p )
{
	var path = new List<Vector3> { p[0] };   // corners become short swept bends
	for ( int i = 1; i + 1 < p.Length; i++ ) { float d = MathF.Min( rad * 3, MathF.Min( (p[i] - p[i - 1]).Length, (p[i + 1] - p[i]).Length ) * .45f ); Vector3 a = p[i] + (p[i - 1] - p[i]).Normal * d, b = p[i] + (p[i + 1] - p[i]).Normal * d; int q = rad > .08f ? 5 : 2; for ( int k = 0; k <= q; k++ ) { float u = k / (float)q; path.Add( Vector3.Lerp( Vector3.Lerp( a, p[i], u ), Vector3.Lerp( p[i], b, u ), u ) ); } }
	path.Add( p[^1] ); for ( int i = 0; i + 1 < path.Count; i++ ) { var d = (path[i + 1] - path[i]).Normal; Prism( m, Ring( rad, n ), path[i] - d * (i > 0 ? rad * .15f : 0), path[i + 1] + d * (i + 2 < path.Count ? rad * .15f : 0), MathF.Abs( d.z ) > .9f ? Vector3.Forward : Vector3.Up ); }
}
void Stick( string m, Vector3 a, Vector3 b, float w, float h ) => Prism( m, new Vector2[] { new( -w / 2, -h / 2 ), new( w / 2, -h / 2 ), new( w / 2, h / 2 ), new( -w / 2, h / 2 ) }, a, b, MathF.Abs( (b - a).Normal.z ) > .95f ? Vector3.Forward : Vector3.Up );
void Plate( string m, Vector3[] poly, Vector3 t ) { Face( m, poly.Select( v => v + t / 2 ).ToArray() ); Face( m, poly.Reverse().Select( v => v - t / 2 ).ToArray() ); }
// Convex solid between two matching rings; faces are oriented away from its centre.
void Loft( string m, Vector3[] a, Vector3[] b ) { var c = Vector3.Zero; foreach ( var v in a.Concat( b ) ) c += v; c /= a.Length + b.Length; void O( params Vector3[] f ) { var mid = f.Aggregate( Vector3.Zero, ( s, v ) => s + v ) / f.Length; if ( Vector3.Dot( Vector3.Cross( f[1] - f[0], f[2] - f[0] ), mid - c ) < 0 ) Array.Reverse( f ); Face( m, f ); } O( a.ToArray() ); O( b.ToArray() ); for ( int i = 0; i < a.Length; i++ ) { int j = (i + 1) % a.Length; O( a[i], a[j], b[j], b[i] ); } }
Vector3[] RectZ( float x0, float y0, float x1, float y1, float z ) => new Vector3[] { new( x0, y0, z ), new( x1, y0, z ), new( x1, y1, z ), new( x0, y1, z ) };
// Box with every edge chamfered: reads as a casting or folded cabinet, not a block.
void Cham( string m, float x0, float y0, float z0, float x1, float y1, float z1, float b )
{
	float[] lo = { x0, y0, z0 }, hi = { x1, y1, z1 }; var c = new Vector3( x0 + x1, y0 + y1, z0 + z1 ) / 2; Vector3 V( int axis, int[] s ) { var q = new float[3]; for ( int i = 0; i < 3; i++ ) q[i] = s[i] > 0 ? hi[i] - (i == axis ? 0 : b) : lo[i] + (i == axis ? 0 : b); return new( q[0], q[1], q[2] ); }
	void O( params Vector3[] f ) { var mid = f.Aggregate( Vector3.Zero, ( s, v ) => s + v ) / f.Length; if ( Vector3.Dot( Vector3.Cross( f[1] - f[0], f[2] - f[0] ), mid - c ) < 0 ) Array.Reverse( f ); Face( m, f ); }
	int[] S( int a, int sa, int q, int sq, int r, int sr ) { var s = new int[3]; s[a] = sa; s[q] = sq; s[r] = sr; return s; }
	for ( int a = 0; a < 3; a++ ) { int q = (a + 1) % 3, r = (a + 2) % 3; foreach ( int sa in new[] { -1, 1 } ) { O( V( a, S( a, sa, q, -1, r, -1 ) ), V( a, S( a, sa, q, 1, r, -1 ) ), V( a, S( a, sa, q, 1, r, 1 ) ), V( a, S( a, sa, q, -1, r, 1 ) ) ); foreach ( int sq in new[] { -1, 1 } ) O( V( a, S( a, sa, q, sq, r, -1 ) ), V( a, S( a, sa, q, sq, r, 1 ) ), V( q, S( a, sa, q, sq, r, 1 ) ), V( q, S( a, sa, q, sq, r, -1 ) ) ); } }
	foreach ( int sx in new[] { -1, 1 } ) foreach ( int sy in new[] { -1, 1 } ) foreach ( int sz in new[] { -1, 1 } ) { var s = new[] { sx, sy, sz }; O( V( 0, s ), V( 1, s ), V( 2, s ) ); }
}
// Spoked handwheel about any axis
void Wheel( string m, Vector3 c, Vector3 axis, float rad, float bar = .012f, int spokes = 3 ) { var u = Vector3.Cross( axis, MathF.Abs( axis.z ) > .9f ? Vector3.Forward : Vector3.Up ).Normal; var v = Vector3.Cross( axis, u ).Normal; Vector3 Q( float a, float k ) => c + (u * MathF.Cos( a ) + v * MathF.Sin( a )) * k; for ( int i = 0; i < 18; i++ ) Tube( m, bar, 6, Q( i * MathF.Tau / 18 - .02f, rad ), Q( (i + 1) * MathF.Tau / 18 + .02f, rad ) ); for ( int i = 0; i < spokes; i++ ) Tube( m, bar * .8f, 6, c, Q( i * MathF.Tau / spokes + .5f, rad ) ); Tube( m, bar * 2.2f, 10, c - axis * bar * 2, c + axis * bar * 2 ); }
// ---------- Ironvale's own models (docs/KIT_GUIDE.md). yaw is the way a piece looks; wall pieces stand with their back at the point ----------
GameObject Kt( string choices, Vector3 at, float yaw, GameObject parent, float near = 6, bool solid = true ) => KitAny( choices, at, yaw + 90, parent, near, solid );
var kit = new Dictionary<string, (string c, float back, float up)>
{
	[DRUM] = ("drum_steel drum_steel:green drum_steel:navy", 0, 0), [CRATE2] = ("crate_packing:grey", 0, 0), [PALLET] = ("pallet_timber:grey pallet_timber:teak", 0, 0), [EXT] = ("extinguisher_wall", .1f, -.8f), ["toolchest"] = ("cabinet_tools:green", 0, 0), [CHAIR] = ("chair_stack_ply:dark chair_office_task", 0, 0), [GASB] = ("cylinder_gas cylinder_gas:green", 0, 0), [MON] = ("monitor_tube:green monitor_tube", 0, 0), ["office_desk"] = ("desk_timber_clerk:grey desk_steel_pedestal", 0, 0),
};
GameObject Sub( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Rotation? rot = null, bool solid = true, Color? tint = null )
{
	var q = kit[id]; return KitAny( q.c, at - Rotation.FromYaw( yaw ).Forward * q.back + Vector3.Up * q.up, yaw + 90, parent, 4, solid );
}
void Bollard( Vector3 at ) => KitPut( "bollard_guard", at + Vector3.Up * .05f, 0, root );
// Parked cars are kit models (kit_cars.py); yaw is the way the nose looks.
GameObject Car( string id, float x, float y, float z, float yaw, GameObject parent ) => KitAny( id.EndsWith( "van" ) ? "car_van car_van:navy car_van:graphite car_van:ochre" : id.EndsWith( "pickup" ) ? "car_pickup car_pickup:brick car_pickup:olive car_pickup:stone car_pickup:black" : "car_saloon car_saloon:claret car_estate car_saloon:stone car_hatch car_estate:graphite car_saloon:white car_hatch:brick car_saloon:bottle", new( x, y, z ), yaw + 90, parent, 14 );
// Author a machine around the origin (operator side -Y), then set it down with a heading.
void Machine( Vector3 at, float yaw, Action build ) { var n0 = batch.ToDictionary( q => q.Key, q => q.Value.f.Count ); build(); var rot = Rotation.FromYaw( yaw ); foreach ( var (k, b) in batch ) for ( int i = n0[k]; i < b.f.Count; i++ ) { var f = b.f[i]; b.f[i] = (f.m, f.p.Select( q => at + rot * q ).ToArray(), f.uv); } }
void Slab( string m, float x0, float y0, float x1, float y1, float z, float cell = 12 ) { for ( float x = x0; x < x1 - .01f; x += cell ) for ( float y = y0; y < y1 - .01f; y += cell ) { float X = MathF.Min( x + cell, x1 ), Y = MathF.Min( y + cell, y1 ); Quad( m, new( x, y, z ), new( X, y, z ), new( X, Y, z ), new( x, Y, z ) ); } }
void Flat( string m, Vector3 c, float w, float l, float yaw ) { var r = Rotation.FromYaw( yaw ); Vector3 a = r.Forward * l / 2, b = r.Left * w / 2; Face( m, new[] { c - a - b, c + a - b, c + a + b, c - a + b }, new Vector2[] { new( 0, 1 ), new( 0, 0 ), new( 1, 0 ), new( 1, 1 ) } ); }
void Text( string s, Vector3 at, float yaw, float metresHigh, Color c, GameObject parent, int weight = 700 )
{
	var go = new GameObject( true, "Sign text" ); go.Parent = parent; go.WorldPosition = at * U; go.WorldRotation = Rotation.FromYaw( yaw + 180 ); var t = go.Components.Create<TextRenderer>();
	t.TextScope = new TextRendering.Scope( s, c, 128, "Roboto", weight ); t.Scale = metresHigh * U / 128f;
}
// ---- wall frames: origin, along, outward, outward yaw
const float P = 3.2512f, F = 36.62f, G = 36.57f;
Vector3 W( (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float s, float d, float z ) => f.o + f.a * s + f.n * d + Vector3.Up * z;
void WB( string m, (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float s0, float s1, float d0, float d1, float z0, float z1 ) { var a = W( f, s0, d0, z0 ); var b = W( f, s1, d1, z1 ); Box( m, Vector3.Min( a, b ), Vector3.Max( a, b ) ); }
(Vector3 o, Vector3 a, Vector3 n, float yaw)[] Frames( float x0, float y0, float x1, float y1 ) => new[] { (new Vector3( x0, y1, F ), new Vector3( 1, 0, 0 ), new Vector3( 0, 1, 0 ), 90f), (new Vector3( x0, y0, F ), new Vector3( 1, 0, 0 ), new Vector3( 0, -1, 0 ), -90f), (new Vector3( x1, y0, F ), new Vector3( 0, 1, 0 ), new Vector3( 1, 0, 0 ), 0f), (new Vector3( x0, y0, F ), new Vector3( 0, 1, 0 ), new Vector3( -1, 0, 0 ), 180f) };
// Solid wall pierced by rectangular openings (s0, s1, z0, z1)
void Pierced( string m, (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float L, float d0, float d1, float zb, float zt, params (float a, float b, float lo, float hi)[] holes )
{
	var cuts = holes.SelectMany( h => new[] { h.a, h.b } ).Concat( new[] { 0f, L } ).Distinct().OrderBy( q => q ).ToArray();
	for ( int i = 0; i + 1 < cuts.Length; i++ ) { float at = zb, mid = (cuts[i] + cuts[i + 1]) / 2; foreach ( var h in holes.Where( h => h.a < mid && h.b > mid ).OrderBy( h => h.lo ) ) { float sill = h.lo == 0 ? -.02f : h.lo; if ( sill > at + .01f ) WB( m, f, cuts[i], cuts[i + 1], d0, d1, at, sill ); at = h.hi; } if ( at < zt - .01f ) WB( m, f, cuts[i], cuts[i + 1], d0, d1, at, zt ); }
}
void Pane( Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { var uv = new Vector2[] { new( .3f, .6f ), new( .7f, .6f ), new( .7f, .3f ), new( .3f, .3f ) }; var n = Vector3.Cross( b - a, d - a ).Normal * .008f; Face( GLASS, new[] { a + n, b + n, c + n, d + n }, uv ); Face( GLASS, new[] { d - n, c - n, b - n, a - n }, uv ); }
// Multi-pane steel window with stone sill and lintel
void SteelWindow( (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float a, float b, float z0, float z1, float cell = .72f, bool stone = true )
{
	In( "Glazing", () => Pane( W( f, a, -.16f, z0 ), W( f, b, -.16f, z0 ), W( f, b, -.16f, z1 ), W( f, a, -.16f, z1 ) ) );
	In( "Steel windows", () => { int nx = Math.Max( 2, (int)MathF.Round( (b - a) / cell ) ), nz = Math.Max( 2, (int)MathF.Round( (z1 - z0) / cell ) ); for ( int i = 0; i <= nx; i++ ) { bool fat = i % 3 == 0 || i == nx; float s = a + (b - a) * i / nx; Stick( MP, W( f, s, -.16f, z0 ), W( f, s, -.16f, z1 ), fat ? .07f : .03f, fat ? .07f : .03f ); } for ( int i = 0; i <= nz; i++ ) { bool fat = i % 3 == 0 || i == nz; float z = z0 + (z1 - z0) * i / nz; Stick( MP, W( f, a, -.16f, z ), W( f, b, -.16f, z ), fat ? .07f : .03f, fat ? .07f : .03f ); } } );
	if ( stone ) In( "Stone dressings", () => { WB( ROUGH, f, a - .2f, b + .2f, -.22f, .14f, z0 - .18f, z0 ); WB( ROUGH, f, a - .3f, b + .3f, -.02f, .07f, z1, z1 + .42f ); } );
}
void SteelDoor( (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float s, bool open, GameObject parent, string trim, Color tint )
{
	var r = Rotation.FromYaw( f.yaw ); Put( DOORFR, W( f, s, -.1f, 0 ), f.yaw, parent, 1, null, true, C( .20f, .25f, .23f ) ); Put( "metaldoor02a", W( f, s, -.1f, .01f ) + r.Left * .59f, f.yaw + (open ? -98 : 0), parent, 1, null, true, tint );
	In( trim, () => { WB( MP, f, s - 1.05f, s + 1.05f, .02f, 1.0f, 3.2f, 3.26f ); WB( MP, f, s - 1.05f, s + 1.05f, .94f, 1.0f, 3.1f, 3.26f ); foreach ( float q in new[] { s - .98f, s + .98f } ) Stick( MP, W( f, q, .03f, 3.75f ), W( f, q, .95f, 3.25f ), .035f, .035f ); } );
	In( "Concrete", () => WB( CONC, f, s - 1f, s + 1f, 0, 1.5f, -.3f, -.012f ) ); KitPut( "light_wall_ship", W( f, s - 1.2f, .42f, 2.4f ), f.yaw + 90, parent, "grey", 1, null, false ); if ( parent != gYard ) Put( "fire_exit_light", W( f, s, -.6f, 3.05f ), f.yaw + 90, parent );   /* the gatehouse ceiling is lower */ Sub( EXT, W( f, s - 1.15f, -.55f, .8f ), f.yaw + 180, parent );
}
// Roller shutter with guides, hood, slatted curtain, bollards
void Shutter( (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float a, float b, float h, bool open, string label, GameObject parent, string steel )
{
	In( steel, () => { foreach ( float q in new[] { a, b } ) WB( MP, f, q - .12f, q + .12f, -.42f, .06f, -.3f, h ); WB( MP, f, a, b, -.42f, .04f, h - .2f, h ); } );
	In( "Shutters", () =>
	{
		for ( float z = open ? h - .5f : .12f; z < h - .1f; z += .15f ) foreach ( int sg in new[] { 1, -1 } ) { var o = f.n * sg; Vector3 A = W( f, a + .12f, -.02f, z ), B = W( f, b - .12f, -.02f, z ); Vector3[] l = { A + o * .02f, A + o * .036f + Vector3.Up * .035f, A + o * .036f + Vector3.Up * .115f, A + o * .02f + Vector3.Up * .15f }; for ( int k = 0; k < 3; k++ ) { var q = new[] { l[k], l[k] + (B - A), l[k + 1] + (B - A), l[k + 1] }; if ( Vector3.Dot( Vector3.Cross( q[1] - q[0], q[2] - q[0] ), o ) < 0 ) Array.Reverse( q ); Face( MP, q ); } }
		foreach ( float q in new[] { a, b } ) WB( MP, f, q - .14f, q + .14f, .05f, .17f, 0, h + .1f ); var sec = new Vector2[] { new( 0, 0 ), new( .55f, 0 ), new( .55f, .36f ), new( .32f, .66f ), new( 0, .66f ) }; var h0 = W( f, a - .3f, .06f, h - .05f ); var h1 = W( f, b + .3f, .06f, h - .05f ); if ( Vector3.Dot( Vector3.Cross( (h1 - h0).Normal, Vector3.Up ), f.n ) < 0 ) (h0, h1) = (h1, h0); Prism( MP, sec, h0, h1, Vector3.Up );
	} );
	In( "Dark trim", () => WB( MP, f, a + .1f, b - .1f, -.07f, .06f, open ? h - .52f : 0, open ? h - .40f : .13f ) ); In( "Safety yellow", () => { foreach ( float q in new[] { a, b } ) WB( MP, f, q - .15f, q + .15f, .045f, .18f, .03f, 1.25f ); } );
	foreach ( float q in new[] { a - .6f, b + .6f } ) Bollard( W( f, q, 1f, -.06f ) ); Text( label, W( f, (a + b) / 2, .635f, h + .14f ), f.yaw, .5f, C( .95f, .95f, .92f ), parent );
}
void HighBay( float x, float y, float z, GameObject parent, float lamp = 0 ) { HangAny( "light_deep:grey light_deep:red", new( x, y, z + .05f ), .95f, parent ); if ( lamp > 0 ) Lamp( new( x, y, z - 1.4f ), lamp, new Color( 1f, .94f, .84f ) * 3f, parent ); }

// =====================================================================  FOUNDRY SHELL
const float FX0 = 296, BW = 8.4f, FY0 = -284, FY1 = -254, V = 9, RISE = 3.4f, FM = -269; const int NB = 9; float FX1 = FX0 + NB * BW; var ff = Frames( FX0, FY0, FX1, FY1 );
In( "Foundry floor", () => Slab( FLOOR, FX0, FY0, FX1, FY1, F, 8.4f ) );
{
	var hn = new List<(float, float, float, float)>(); var hs = new List<(float, float, float, float)>();
	for ( int k = 0; k < NB; k++ )
	{
		float s = k * BW; void Win( int w, List<(float, float, float, float)> h, float z0 ) { h.Add( (s + 1.4f, s + 7f, z0, 6.9f) ); SteelWindow( ff[w], s + 1.4f, s + 7f, z0, 6.9f ); }
		void Dr( int w, List<(float, float, float, float)> h, bool open ) { h.Add( (s + 3.489f, s + 4.911f, 0, 2.845f) ); Win( w, h, 4.3f ); SteelDoor( ff[w], s + 4.2f, open, gFac, "Dark trim", C( .20f, .33f, .30f ) ); }
		void Sh( int w, List<(float, float, float, float)> h, bool open, string l ) { h.Add( (s + 1.3f, s + 7.1f, 0, 5.4f) ); Shutter( ff[w], s + 1.3f, s + 7.1f, 5.4f, open, l, gFac, "Foundry steel" ); }
		if ( k is 1 or 5 ) Dr( 0, hn, true ); else if ( k is 3 or 6 ) Sh( 0, hn, k == 6, k == 3 ? "1" : "2" ); else Win( 0, hn, 1.6f );
		if ( k is 2 or 7 ) Dr( 1, hs, k == 7 ); else if ( k == 5 ) Sh( 1, hs, true, "3" ); else Win( 1, hs, 1.6f );
	}
	var he = new (float, float, float, float)[] { (2f, 8f, 1.6f, 6.9f), (12f, 18f, 1.6f, 6.9f), (21f, 27f, 0f, 5.6f) }; SteelWindow( ff[2], 2, 8, 1.6f, 6.9f ); SteelWindow( ff[2], 12, 18, 1.6f, 6.9f ); Shutter( ff[2], 21, 27, 5.6f, true, "4", gFac, "Foundry steel" );
	var hw = new (float, float, float, float)[] { (1.4f, 6.4f, 1.6f, 6.9f), (16.289f, 17.711f, 0f, 2.845f) }; SteelWindow( ff[3], 1.4f, 6.4f, 1.6f, 6.9f );
	In( "Brickwork", () => { Pierced( BRICK, ff[0], FX1 - FX0, -.4f, 0, -.3f, V, hn.ToArray() ); Pierced( BRICK, ff[1], FX1 - FX0, -.4f, 0, -.3f, V, hs.ToArray() ); Pierced( BRICK, ff[2], 30, -.4f, 0, -.3f, V, he ); Pierced( BRICK, ff[3], 30, -.4f, 0, -.3f, V, hw ); } );
	for ( int w = 0; w < 4; w++ )
	{
		var f = ff[w]; float L = w < 2 ? FX1 - FX0 : 30; var hl = w == 0 ? hn.ToArray() : w == 1 ? hs.ToArray() : w == 2 ? he : hw; int np = w < 2 ? NB : 3; float step = L / np;
		for ( int k = 0; k <= np; k++ ) { float s = k * step; if ( w == 3 && k is 1 or 2 ) if ( w == 3 ) continue; In( "Brickwork", () => WB( BRICK, f, s - .45f, s + .45f, 0, .30f, -.3f, 8.1f ) ); In( "Stone dressings", () => { WB( ROUGH, f, s - .52f, s + .52f, 0, .37f, 8.1f, 8.28f ); WB( ROUGH, f, s - .52f, s + .52f, 0, .37f, 1.0f, 1.14f ); } ); In( "Plinth brick", () => WB( BROWN, f, s - .5f, s + .5f, 0, .35f, -.3f, 1.0f ) ); }
		In( "Plinth brick", () => Pierced( BROWN, f, L, 0, .10f, -.3f, 1.0f, hl.Where( h => h.Item3 < .5f ).Select( h => (h.Item1 - .15f, h.Item2 + .15f, -.3f, 1.0f) ).ToArray() ) ); In( "Stone dressings", () => { Pierced( ROUGH, f, L, 0, .15f, 1.0f, 1.1f, hl.Where( h => h.Item3 < .5f ).Select( h => (h.Item1 - .15f, h.Item2 + .15f, 1.0f, 1.1f) ).ToArray() ); WB( ROUGH, f, 0, L, 0, .12f, 7.6f, 7.82f ); if ( w == 3 ) WB( ROUGH, f, -.1f, L + .1f, -.5f, .14f, V, V + .16f ); } );
		In( "Brickwork", () => { for ( float s = .3f; s < L - .2f; s += .45f ) WB( BRICK, f, s, s + .22f, 0, .10f, 7.4f, 7.6f ); } );   // dentil course
	}
	// sawtooth parapets on the two long walls
	for ( int w = 0; w < 2; w++ ) for ( int k = 0; k < NB; k++ ) { var f = ff[w]; float s0 = k * BW, s1 = s0 + BW; Vector3[] T( float d ) => new[] { W( f, s0, d, V ), W( f, s1, d, V ), W( f, s1, d, V + RISE ) }; In( "Brickwork", () => Loft( BRICK, T( 0 ), T( -.4f ) ) ); In( "Stone dressings", () => { Stick( ROUGH, W( f, s0 - .05f, -.2f, V + .08f ), W( f, s1 + .05f, -.2f, V + RISE + .12f ), .56f, .18f ); WB( ROUGH, f, s1 - .1f, s1 + .12f, -.46f, .06f, V, V + RISE + .16f ); } ); if ( k % 2 == 1 ) In( "Dark trim", () => { WB( MP, f, s0 + 5.7f, s0 + 6.9f, .01f, .06f, V + .5f, V + 1.6f ); for ( int q = 0; q < 8; q++ ) Stick( MP, W( f, s0 + 5.7f, .09f, V + .56f + q * .135f ), W( f, s0 + 6.9f, .09f, V + .56f + q * .135f ), .10f, .02f ); } ); }
}
// roof slopes, glazed risers, valley lattice girders, rafters
for ( int k = 0; k < NB; k++ )
{
	float xa = FX0 + k * BW, xb = xa + BW; float len = MathF.Sqrt( BW * BW + RISE * RISE );
	for ( int j = 0; j < 6; j++ ) { float ya = FY0 + .4f + j * 29.2f / 6, yb = ya + 29.2f / 6; Vector2[] uv = { new( ya / P, 0 ), new( ya / P, len / P ), new( yb / P, len / P ), new( yb / P, 0 ) }; In( "Sawtooth roof", () => Face( RIB, new Vector3[] { new( xa, ya, F + V + .12f ), new( xb, ya, F + V + RISE + .12f ), new( xb, yb, F + V + RISE + .12f ), new( xa, yb, F + V + .12f ) }, uv ) ); In( "Sawtooth lining", () => Face( RIB, new Vector3[] { new( xa, yb, F + V + .04f ), new( xb, yb, F + V + RISE + .04f ), new( xb, ya, F + V + RISE + .04f ), new( xa, ya, F + V + .04f ) }, uv.Reverse().ToArray() ) ); In( "Glazing", () => Pane( new( xb - .1f, ya, F + V + .5f ), new( xb - .1f, yb, F + V + .5f ), new( xb - .1f, yb, F + V + RISE - .1f ), new( xb - .1f, ya, F + V + RISE - .1f ) ) ); }
	In( "Steel windows", () => { for ( int j = 0; j <= 39; j++ ) { float y = FY0 + .4f + j * 29.2f / 39; bool fat = j % 3 == 0; Stick( MP, new( xb - .1f, y, F + V + .4f ), new( xb - .1f, y, F + V + RISE ), fat ? .07f : .035f, fat ? .08f : .04f ); } foreach ( float z in new[] { .5f, 1.45f, 2.4f, 3.3f } ) Stick( MP, new( xb - .1f, FY0 + .4f, F + V + z ), new( xb - .1f, FY1 - .4f, F + V + z ), .06f, .06f ); } );
	In( "Dark trim", () => { Box( MP, new( xb - .24f, FY0 + .4f, F + V - .05f ), new( xb + (k == NB - 1 ? .04f : .16f), FY1 - .4f, F + V + .48f ) ); Box( MP, new( xb - .3f, FY0 + .3f, F + V + RISE + .02f ), new( xb + .14f, FY1 - .3f, F + V + RISE + .2f ) ); } );
	In( "Foundry steel", () => { for ( int j = 0; j < 7; j++ ) { float y = FY0 + .8f + j * 28.4f / 6; IBeam( MP, new( xa + .1f, y, F + V - .14f ), new( xb - .25f, y, F + V + RISE - .18f ), Vector3.Up, .26f, .13f, .01f, .014f ); Stick( MP, new( xb - .28f, y, F + V - .2f ), new( xb - .28f, y, F + V + RISE - .1f ), .12f, .12f ); } foreach ( float t in new[] { .2f, .45f, .7f, .93f } ) Stick( MP, new( xa + BW * t, FY0 + .4f, F + V + RISE * t - .03f ), new( xa + BW * t, FY1 - .4f, F + V + RISE * t - .03f ), .07f, .11f ); } );
}
for ( int k = 0; k <= NB; k++ )
{
	float x = FX0 + k * BW + (k == 0 ? .7f : k == NB ? -.7f : 0); In( "Foundry steel", () =>
	{
		foreach ( float y in new[] { FY0 + .75f, FM, FY1 - .75f } ) { IBeam( MP, new( x, y, F ), new( x, y, F + V - .1f ), Vector3.Forward, .42f, .30f, .014f, .022f ); Box( MP, new( x - .3f, y - .3f, F ), new( x + .3f, y + .3f, F + .03f ) ); foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Box( MP, new( x + a * .25f - .02f, y + b * .25f - .02f, F + .03f ), new( x + a * .25f + .02f, y + b * .25f + .02f, F + .08f ) ); }
		foreach ( float z in new[] { V - .16f, V - 1.5f } ) Stick( MP, new( x, FY0 + .5f, F + z ), new( x, FY1 - .5f, F + z ), .20f, .14f ); for ( int j = 0; j < 12; j++ ) { float a = FY0 + .75f + j * 28.5f / 12, b = a + 28.5f / 12; Stick( MP, new( x, a, F + V - .2f ), new( x, a, F + V - 1.5f ), .09f, .09f ); bool up = j % 6 < 3; Stick( MP, new( x, a, F + (up ? V - 1.45f : V - .2f) ), new( x, b, F + (up ? V - .2f : V - 1.45f) ), .08f, .08f ); }
	} );
}
In( "Safety yellow", () => { foreach ( float y in new[] { FY0 + .75f, FM, FY1 - .75f } ) for ( int k = 1; k < NB; k++ ) { float x = FX0 + k * BW; foreach ( int s in new[] { -1, 1 } ) Box( MP, new( x + s * .22f - .006f, y - .16f, F + .1f ), new( x + s * .22f + .006f, y + .16f, F + 1.3f ) ); } } );
for ( int k = 0; k < NB; k++ ) foreach ( float y in new[] { -276.6f, -261.4f } ) HighBay( FX0 + (k + .35f) * BW, y, F + V + .35f * RISE - .2f, gFac, k % 3 == 1 ? 17 : 0 );
foreach ( var (k, y) in new[] { (1, -278f), (2, -260f), (4, -274f), (6, -262f), (7, -278f) } ) Put( COWL, new( FX0 + (k + .5f) * BW, y, F + V + RISE / 2 + .1f ), 0, gFac, 1.7f );
In( "Dark trim", () => WB( MP, ff[0], 4.5f * BW - 6.6f, 4.5f * BW + 6.6f, .33f, .42f, 7.9f, 9.1f ) ); Text( "IRONVALE STEEL FOUNDRY", W( ff[0], 4.5f * BW, .435f, 8.5f ), 90, .98f, C( .90f, .88f, .80f ), gFac ); Text( "FOUNDRY WORKS", W( ff[2], 15, .03f, 8.42f ), 0, .95f, C( .90f, .88f, .80f ), gFac );
In( "Dark trim", () => { for ( int w = 0; w < 2; w++ ) for ( int k = 1; k < NB; k++ ) { float s = k * BW + .62f; Tube( MP, .06f, 8, W( ff[w], s, .16f, 8.9f ), W( ff[w], s, .16f, .25f ), W( ff[w], s, .36f, .1f ) ); WB( MP, ff[w], s - .18f, s + .18f, .02f, .32f, 8.6f, 9.0f ); } } );

// ---- boiler house and chimney
const float BX0 = 283, BY0 = -276, BY1 = -258, BH = 6.4f;
{
	var bf = Frames( BX0, BY0, FX0, BY1 ); (float, float, float, float)[] wn = { (1.5f, 4.1f, 1.4f, 5f), (5.3f, 7.9f, 1.4f, 5f), (9.1f, 11.7f, 1.4f, 5f) }, ww = { (1.5f, 4.3f, 1.4f, 5f), (8.289f, 9.711f, 0f, 2.845f), (13.7f, 16.5f, 1.4f, 5f) };
	In( "Brickwork", () => { Pierced( BRICK, bf[0], 13, -.35f, 0, -.3f, BH + .7f, wn ); Pierced( BRICK, bf[1], 13, -.35f, 0, -.3f, BH + .7f, wn ); Pierced( BRICK, bf[3], 18, -.35f, 0, -.3f, BH + .7f, ww ); } ); foreach ( var h in wn ) { SteelWindow( bf[0], h.Item1, h.Item2, h.Item3, h.Item4, .65f ); SteelWindow( bf[1], h.Item1, h.Item2, h.Item3, h.Item4, .65f ); } SteelWindow( bf[3], 1.5f, 4.3f, 1.4f, 5, .7f ); SteelWindow( bf[3], 13.7f, 16.5f, 1.4f, 5, .7f ); SteelDoor( bf[3], 9, true, gFac, "Dark trim", C( .20f, .33f, .30f ) );
	In( "Stone dressings", () => { foreach ( int w in new[] { 0, 1, 3 } ) { float L = w == 3 ? 18 : 13; WB( ROUGH, bf[w], -.08f, L + (w == 3 ? .08f : 0), -.42f, .08f, BH + .7f, BH + .85f ); WB( ROUGH, bf[w], 0, L, 0, .08f, 5.7f, 5.9f ); } } ); In( "Plinth brick", () => { WB( BROWN, bf[0], 0, 13, 0, .08f, -.3f, .8f ); WB( BROWN, bf[1], 0, 13, 0, .08f, -.3f, .8f ); WB( BROWN, bf[3], 0, 8.1f, 0, .08f, -.3f, .8f ); WB( BROWN, bf[3], 9.9f, 18, 0, .08f, -.3f, .8f ); } );
	In( "Flat roofs", () => Slab( BITU, BX0 + .3f, BY0 + .3f, FX0, BY1 - .3f, F + BH + .2f, 6 ) ); In( "Sawtooth lining", () => { for ( float x = BX0; x < FX0; x += 6.5f ) Quad( RIB, new( x, BY1, F + BH ), new( MathF.Min( FX0, x + 6.5f ), BY1, F + BH ), new( MathF.Min( FX0, x + 6.5f ), BY0, F + BH ), new( x, BY0, F + BH ) ); } ); In( "Foundry steel", () => { for ( int k = 0; k < 6; k++ ) IBeam( MP, new( BX0 + .3f, BY0 + 1.5f + k * 3, F + BH - .2f ), new( FX0 - .3f, BY0 + 1.5f + k * 3, F + BH - .2f ), Vector3.Up, .36f, .17f ); } );
	In( "Foundry floor", () => Slab( FLOOR, BX0, BY0, FX0, BY1, F, 8 ) ); In( "Steel windows", () => { for ( int s = -1; s <= 1; s += 2 ) for ( int k = 0; k <= 10; k++ ) Stick( MP, new( 289.5f + s * 1.6f, -273 + k * 1.2f, F + BH + .2f ), new( 289.5f + s * 1.6f, -273 + k * 1.2f, F + BH + 1.7f ), .06f, .06f ); } ); In( "Glazing", () => { foreach ( int s in new[] { -1, 1 } ) Pane( new( 289.5f + s * 1.6f, -273, F + BH + .3f ), new( 289.5f + s * 1.6f, -261, F + BH + .3f ), new( 289.5f + s * 1.6f, -261, F + BH + 1.7f ), new( 289.5f + s * 1.6f, -273, F + BH + 1.7f ) ); } ); In( "Sawtooth roof", () => Prism( RIB, new Vector2[] { new( -1.95f, 1.7f ), new( 1.95f, 1.7f ), new( 0, 2.4f ) }, new( 289.5f, -273.3f, F + BH ), new( 289.5f, -260.7f, F + BH ), Vector3.Up ) ); In( "Dark trim", () => { foreach ( float y in new[] { -273.05f, -260.95f } ) Box( MP, new( 287.9f, y - .05f, F + BH + .2f ), new( 291.1f, y + .05f, F + BH + 1.75f ) ); } );
	// tapered brick stack
	float cx = 278.2f, cy = -268; In( "Brickwork", () => { Box( BRICK, new( cx - 2.1f, cy - 2.1f, F - .3f ), new( cx + 2.1f, cy + 2.1f, F + 4.6f ) ); for ( int k = 0; k < 11; k++ ) for ( int i = 0; i < 20; i++ ) { float z0 = 4.6f + k * 2.4f, z1 = z0 + 2.4f, r0 = 1.72f - .055f * k, r1 = r0 - .055f, a = i * MathF.Tau / 20, b = a + MathF.Tau / 20; Vector3 Q( float t, float r, float z ) => new( cx + MathF.Cos( t ) * r, cy + MathF.Sin( t ) * r, F + z ); Face( BRICK, new[] { Q( a, r0, z0 ), Q( b, r0, z0 ), Q( b, r1, z1 ), Q( a, r1, z1 ) }, new Vector2[] { new( i * .15f, -z0 / P ), new( (i + 1) * .15f, -z0 / P ), new( (i + 1) * .15f, -z1 / P ), new( i * .15f, -z1 / P ) } ); } } );
	In( "Stone dressings", () => { Box( ROUGH, new( cx - 2.25f, cy - 2.25f, F + 4.6f ), new( cx + 2.25f, cy + 2.25f, F + 4.85f ) ); foreach ( var (z, r, h) in new[] { (29.2f, 1.30f, .35f), (30.0f, 1.38f, .3f), (30.8f, 1.46f, .45f) } ) Tube( ROUGH, r, 20, new( cx, cy, F + z ), new( cx, cy, F + z + h ) ); Tube( ROUGH, 1.2f, 20, new( cx, cy, F + 29 ), new( cx, cy, F + 31 ) ); } ); In( "Dark trim", () => { for ( int k = 1; k < 10; k++ ) Tube( MP, 1.755f - .055f * k, 20, new( cx, cy, F + 4.55f + k * 2.4f ), new( cx, cy, F + 4.68f + k * 2.4f ) ); Tube( MP, .02f, 6, new( cx + 1.3f, cy, F + 30 ), new( cx + 1.3f, cy, F + 33f ) ); foreach ( float d in new[] { -.2f, .2f } ) Stick( MP, new( cx + d, cy - 1.95f, F + 4.8f ), new( cx + d, cy - 1.36f, F + 31 ), .04f, .04f ); for ( int k = 0; k < 70; k++ ) { float t = k / 70f; Stick( MP, new( cx - .2f, cy - 1.95f + .59f * t, F + 4.9f + 26 * t ), new( cx + .2f, cy - 1.95f + .59f * t, F + 4.9f + 26 * t ), .02f, .02f ); } } );
}

// =====================================================================  YARD SURFACES AND FENCE
const float HX0 = 302, HY0 = -214.2f, PL = 1.05f; const int HN = 22, HD = 11; float HX1 = HX0 + HN * P, HY1 = HY0 + HD * P;
In( "Asphalt", () => { Slab( ASPH, 271.2f, -230.42f, 418.8f, HY0 - .1f, G ); Slab( ASPH, HX1 + .1f, HY0 - .1f, 418.8f, -176.4f, G ); Slab( ASPH, 297.4f, HY0 - .1f, HX0 - .1f, -176.4f, G ); Slab( ASPH, HX0 - .1f, HY1 + .1f, HX1 + .1f, -176.4f, G ); Slab( ASPH, 271.2f, -253.9f, 418.8f, -239.58f, G ); Slab( ASPH, FX1, -286.9f, 418.8f, -253.9f, G ); Slab( ASPH, 271.2f, -287.05f, FX1, FY0, G ); Slab( ASPH, 271.2f, FY0, 283, -253.9f, G ); Slab( ASPH, 283, FY0, FX0, -276, G ); Slab( ASPH, 283, -258, FX0, -253.9f, G ); Slab( ASPH, 271.2f, -239.6f, 280.05f, -230.4f, G ); } );
void Bays( float x0, float y0, float x1, float y1, int nx, int ny ) { float dx = (x1 - x0) / nx, dy = (y1 - y0) / ny; for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) In( rnd.Next( 3 ) == 0 ? "Concrete dark" : "Concrete", () => Slab( CONC, x0 + i * dx, y0 + j * dy, x0 + (i + 1) * dx, y0 + (j + 1) * dy, G + .008f, 40 ) ); In( "Hall joints", () => { for ( int i = 0; i <= nx; i++ ) Slab( MP, x0 + i * dx - .02f, y0, x0 + i * dx + .02f, y1, G + .0115f, 80 ); for ( int j = 0; j <= ny; j++ ) Slab( MP, x0, y0 + j * dy - .02f, x1, y0 + j * dy + .02f, G + .0115f, 120 ); } ); }
Bays( 302, -222.8f, 373.5f, HY0 - .14f, 16, 2 ); Bays( 318, -253.8f, 371.4f, -246.2f, 12, 2 ); Bays( 372f, -267f, 380.4f, -253.9f, 2, 3 ); Bays( 380.6f, -283f, 414.6f, -261.2f, 7, 4 );
In( "Worn asphalt", () => { Slab( WORN, 376, -212, 408, -196, G + .006f ); Slab( WORN, 283, -253f, 312, -243f, G + .006f ); Slab( WORN, 384, -252, 414, -244, G + .006f ); Slab( WORN, 299, -286.8f, 340, -284.6f, G + .006f ); } );
In( "Dark patches", () => { foreach ( var (a, b, c, d) in new[] { (330f, -228.6f, 338f, -225.4f), (356f, -244.6f, 361f, -241.2f), (380f, -218f, 386f, -214f), (290f, -226f, 295f, -219f), (402f, -243.6f, 408f, -240.8f), (274f, -250f, 280f, -246f), (390f, -204f, 398f, -200.5f) } ) Slab( ROUGHA, a, b, c, d, G + .010f ); } );
void Mark( string g, float ax, float ay, float bx, float by, float w = .1f ) => In( g, () => { var a = new Vector3( ax, ay, G + .016f ); var b = new Vector3( bx, by, G + .016f ); var d = (b - a).Normal; var n = new Vector3( -d.y, d.x, 0 ) * w / 2; Quad( MP, a - n, b - n, b + n, a + n ); } );
for ( int k = 0; k <= 14; k++ ) Mark( "White lines", 379 + k * 2.6f, -182.2f, 379 + k * 2.6f, -177.2f );
foreach ( var (a, b) in new[] { (315f, 328f), (347.5f, 360.5f) } ) { foreach ( float y in new[] { -223.2f, -228.4f } ) Mark( "Yellow lines", a, y, b, y, .12f ); for ( float x = a; x < b; x += 1.7f ) Mark( "Yellow lines", x, -228.4f, MathF.Min( x + 5.2f, b ), -228.4f + MathF.Min( 5.2f, b - x ), .16f ); }
void Fence( float x0, float y0, float x1, float y1, float outward, GameObject p, params int[] skip )
{   // palisade run of whole 3.25 m kit panels on modelled posts
	bool h = MathF.Abs( x1 - x0 ) > MathF.Abs( y1 - y0 ); float L = h ? x1 - x0 : y1 - y0; int n = (int)MathF.Round( L / P ); for ( int k = 0; k <= n; k++ ) { bool a = skip.Contains( k ), b = skip.Contains( k - 1 ); float px = x0 + (h ? k * L / n : 0), py = y0 + (h ? 0 : k * L / n); if ( !(a && b) ) In( "Fence posts", () => { Box( MP, new( px - .045f, py - .045f, G - .4f ), new( px + .045f, py + .045f, G + 2.32f ) ); } ); if ( k < n && !a ) Put( "metal_fence_panel", new( x0 + (h ? (k + .5f) * L / n : 0), y0 + (h ? 0 : (k + .5f) * L / n), G - .1f ), outward + 90, p ); }
}
{   // perimeter, with the gate gap at Works Road
	float a = 270.2f, b = a + 46 * P - .3f, c = -295.6f, d = c + 37 * P; Fence( a, c, b, c, -90, gYard ); Fence( a, d, b, d, 90, gYard ); Fence( a, c, a, d, 180, gYard ); Fence( b, c, b, -241.4f, 0, gYard ); Fence( b, -228.6f, b, d, 0, gYard );
	for ( int k = 0; k < 30; k++ ) { bool side = k % 3 == 0; Put( k % 4 == 0 ? "tall_weed_1" : "grass_weeds_01", new( side ? 270.7f : R( 272, 416 ), side ? R( -293, -178 ) : k % 2 == 0 ? -295.1f : d - .3f, 36.5f ), side ? 0 : 90, gYard, R( .7f, 1.2f ), null, false ); }
}
{   // gatehouse, sliding gates, estate board
	var gh = Frames( 409.6f, -228.6f, 414.4f, -225.2f ); In( "Brickwork", () => { Pierced( BRICK, gh[1], 4.8f, -.25f, 0, -.3f, 3f, (.6f, 2.6f, 1f, 2.4f) ); Pierced( BRICK, gh[2], 3.4f, -.25f, 0, -.3f, 3f, (.6f, 2.8f, 1f, 2.4f) ); Pierced( BRICK, gh[3], 3.4f, -.25f, 0, -.3f, 3f, (1f, 2.422f, 0, 2.845f) ); WB( BRICK, gh[0], 0, 4.8f, -.25f, 0, -.3f, 3 ); } ); SteelWindow( gh[1], .6f, 2.6f, 1, 2.4f, .7f ); SteelWindow( gh[2], .6f, 2.8f, 1, 2.4f, .7f ); SteelDoor( gh[3], 1.711f, true, gYard, "Dark trim", C( .2f, .33f, .3f ) ); In( "Stone dressings", () => { Box( ROUGH, new( 409.2f, -229f, F + 3 ), new( 414.8f, -224.8f, F + 3.25f ) ); Slab( CONC, 409.6f, -228.6f, 414.4f, -225.2f, F, 6 ); } ); Sub( "office_desk", new( 412.6f, -227.7f, F ), 90, gYard ); Sub( CHAIR, new( 412.4f, -226.7f, F ), -80, gYard ); Sub( MON, new( 412.9f, -227.8f, F + .761f ), 90, gYard ); Lamp( new( 412, -226.9f, F + 2.5f ), 5, new Color( 1f, .93f, .8f ), gYard );
	In( "Yard steel", () => { foreach ( float y in new[] { -241.3f, -228.7f } ) Box( MP, new( 419.1f, y - .12f, G - .4f ), new( 419.4f, y + .12f, G + 2.8f ) ); foreach ( var (a, b) in new[] { (-248.2f, -241.6f), (-228.4f, -221.8f) } ) { float x = 418.85f; foreach ( float z in new[] { .18f, 2.3f } ) Stick( MP, new( x, a, G + z ), new( x, b, G + z ), .08f, .1f ); for ( float y = a; y <= b + .01f; y += .14f ) Stick( MP, new( x, y, G + .2f ), new( x, y, G + 2.42f ), .022f, .022f ); foreach ( float y in new[] { a, (a + b) / 2, b } ) Stick( MP, new( x, y, G + .05f ), new( x, y, G + 2.35f ), .08f, .08f ); } foreach ( float y in new[] { -226.6f, -223.4f } ) Box( MP, new( 421.6f, y - .05f, G - .4f ), new( 421.7f, y + .05f, G + 3.0f ) ); } );
	In( "Sign board", () => Box( MP, new( 421.7f, -227.2f, G + .9f ), new( 421.8f, -222.8f, G + 3.0f ) ) ); Text( "FOUNDRY WORKS", new( 421.82f, -225, G + 2.5f ), 0, .42f, C( .95f, .95f, .92f ), gYard ); Text( "Erecting Hall to let, 68 x 33 m", new( 421.82f, -225, G + 1.7f ), 0, .25f, C( .93f, .70f, .16f ), gYard, 500 ); Put( S5, new( 420.4f, -229.4f, G - .2f ), 0, gYard );
}

// =====================================================================  ERECTING HALL
float HC = (HY0 + HY1) / 2, HS = (HY1 - HY0) / 2, HH = PL + 3 * P, T2 = PL + P, T3 = PL + 2 * P; const float MON2 = 4.6f; float Hz( float y ) => F + HH + .06f + (HS - MathF.Abs( y - HC )) * .10f; var hf = Frames( HX0, HY0, HX1, HY1 );
string[][] map = {   // north, south, east, west; three tiers each, listed bottom up
	new[] { "pwpdpwppwppwppwpdppwpp", "pppppppppppppppppppppp", "wpwpwpwpwpwpwpwpwpwpwp" }, new[] { "wpppOOOOppdwppCCCCppwp", "ppppOOOOppwppwCCCCpppp", "pwpwpwpwpwpwpwpwpwpwpw" }, new[] { "wppSSpdppwp", "ppppppppppp", "pwpwpwpwpwp" }, new[] { "ppwppdppwpp", "ppppppppppp", "pwpwpwpwpwp" } };
Color[][] tone = { new[] { C( .24f, .35f, .29f ), C( .255f, .37f, .305f ), C( .23f, .335f, .28f ) }, new[] { C( .24f, .35f, .29f ), C( .25f, .36f, .30f ), C( .235f, .34f, .285f ) }, new[] { C( .84f, .80f, .68f ), C( .81f, .77f, .655f ), C( .86f, .82f, .70f ) } };
void HallWindow( Vector3 at, float yaw )
{
	var r = Rotation.FromYaw( yaw ); Vector3 L( float y, float z ) => at + r.Left * y + Vector3.Up * z; In( "Glazing", () => Pane( L( -.7f, .92f ), L( .7f, .92f ), L( .7f, 2.83f ), L( -.7f, 2.83f ) ) );
	In( "Hall trim", () => { foreach ( float y in new[] { -.7f, 0, .7f } ) Stick( MP, L( y, .9f ), L( y, 2.85f ), y == 0 ? .05f : .09f, y == 0 ? .05f : .16f ); foreach ( float z in new[] { .92f, 1.55f, 2.2f, 2.83f } ) Stick( MP, L( -.72f, z ), L( .72f, z ), z is 1.55f or 2.2f ? .05f : .16f, z is 1.55f or 2.2f ? .045f : .08f ); Stick( MP, L( -.8f, .87f ) + r.Forward * .1f, L( .8f, .87f ) + r.Forward * .1f, .16f, .035f ); } );
}
for ( int w = 0; w < 4; w++ )
{
	cancellationToken.ThrowIfCancellationRequested(); var f = hf[w]; int n = map[w][0].Length;
	for ( int t = 0; t < 3; t++ ) for ( int i = 0; i < n; i++ )
	{
		char c = map[w][t][i]; float s0 = i * P, s1 = s0 + P, s = s0 + P / 2, zb = PL + t * P;
		if ( c is 'p' or 'w' ) { Put( c == 'w' ? "corrugated_windowframe_a_128" : "corrugated_wall_a_128", W( f, s, 0, zb ), f.yaw, gHall, 1, null, true, tone[t][rnd.Next( 3 )] ); if ( c == 'w' ) HallWindow( W( f, s, .03f, zb ), f.yaw ); In( "Hall purlins", () => { if ( c == 'p' ) WB( MP, f, s0, s1, -.2f, -.02f, zb + 1.6f, zb + 1.67f ); WB( MP, f, s0, s1, -.2f, -.02f, zb + 3.17f, zb + 3.24f ); } ); if ( t == 0 ) { In( "Hall plinth", () => WB( BRICK, f, s0, s1, -.2f, .12f, -.3f, PL - .03f ) ); In( "Hall trim", () => WB( MP, f, s0, s1, 0, .18f, PL - .03f, PL + .02f ) ); } }
		if ( c == 'd' ) { In( "Hall plinth", () => Pierced( BRICK, (W( f, s0, 0, 0 ), f.a, f.n, f.yaw), P, -.2f, .12f, -.3f, T2 - .04f, (P / 2 - .711f, P / 2 + .711f, 0, 2.845f) ) ); SteelDoor( f, s, w == 1, gHall, "Hall trim", w == 1 ? C( .72f, .55f, .16f ) : C( .5f, .56f, .52f ) ); if ( w != 1 ) Put( "fireexitsign", W( f, s, .13f, 2.95f ), f.yaw, gHall ); }
		if ( c == 'S' && map[w][t][i - 1] != 'S' ) Shutter( f, s0 + .12f, s0 + 2 * P - .12f, T2, false, "C", gHall, "Hall steel" );
	}
	In( "Hall trim", () => { float L = n * P; WB( MP, f, 0, L, .07f, .12f, T3 - .06f, T3 + .08f ); foreach ( float q in new[] { 0, L } ) WB( MP, f, q - .14f, q + .14f, .02f, .14f, PL - .02f, HH + .05f ); if ( w > 1 ) WB( MP, f, 0, L, .05f, .12f, HH - .06f, HH + .06f ); } );
}
In( "Hall gables", () => { foreach ( float x in new[] { HX0, HX1 } ) for ( int k = 0; k < 22; k++ ) { float a = HY0 + k * P / 2, b = a + P / 2, zb = F + HH - .02f; int s = x == HX0 ? -1 : 1; foreach ( int side in new[] { 1, -1 } ) { float d = side > 0 ? .05f : .02f; var q = new Vector3[] { new( x + s * d, a, zb ), new( x + s * d, b, zb ), new( x + s * d, b, Hz( b ) ), new( x + s * d, a, Hz( a ) ) }; if ( s * side < 0 ) Array.Reverse( q ); Face( RIB, q ); } } } );
// two 13 m sliding door sets: one parked open, one shut
foreach ( var (i0, open, label) in new[] { (4, true, "A"), (14, false, "B") } )
{
	var f = hf[1]; float s0 = i0 * P, L = 4 * P, top = T3; In( "Hall steel", () => { foreach ( float q in new[] { s0, s0 + L } ) WB( MP, f, q - .16f, q + .16f, -.45f, .05f, -.3f, top ); foreach ( float z in new[] { top + .12f, top + 1.35f } ) Stick( MP, W( f, s0 - .1f, -.42f, z ), W( f, s0 + L + .1f, -.42f, z ), .2f, .18f ); for ( int k = 0; k < 8; k++ ) { float a = s0 + k * L / 8, b = a + L / 8; Stick( MP, W( f, a, -.42f, k % 2 == 0 ? top + .12f : top + 1.35f ), W( f, b, -.42f, k % 2 == 0 ? top + 1.35f : top + .12f ), .1f, .1f ); } } );
	In( "Hall trim", () => { WB( MP, f, s0 - 2 * P - .2f, s0 + L + 2 * P + .2f, .10f, .62f, top + .10f, top + .38f ); WB( MP, f, s0 - 2 * P - .2f, s0 + L + 2 * P + .2f, .60f, .66f, top - .14f, top + .38f ); } ); In( "Dark trim", () => WB( MP, f, s0 - 2 * P, s0 + L + 2 * P, .30f, .36f, -.06f, -.018f ) );
	for ( int d = 0; d < 2; d++ )
	{
		float a = open ? (d == 0 ? s0 - 2 * P + .05f : s0 + L + .1f) : s0 + d * 2 * P + .02f, b = a + 2 * P - .12f; In( "Hall doors", () => { foreach ( float dd in new[] { .27f, .39f } ) { var q = new[] { W( f, a, dd, .05f ), W( f, b, dd, .05f ), W( f, b, dd, top + .05f ), W( f, a, dd, top + .05f ) }; if ( dd < .3f ) Array.Reverse( q ); Face( RIB, q ); } foreach ( float q in new[] { a + .06f, (a + b) / 2, b - .06f } ) WB( MP, f, q - .07f, q + .07f, .24f, .43f, .03f, top + .08f ); foreach ( float z in new[] { .1f, 2.5f, 5f, top - .05f } ) WB( MP, f, a, b, .24f, .43f, z - .07f, z + .07f ); for ( int k = 0; k < 2; k++ ) { float m0 = k == 0 ? a : (a + b) / 2, m1 = k == 0 ? (a + b) / 2 : b; Stick( MP, W( f, m0, .42f, k == 0 ? .1f : 2.5f ), W( f, m1, .42f, k == 0 ? 2.5f : .1f ), .05f, .09f ); } } ); In( "Safety yellow", () => WB( MP, f, d == 0 ? b - .12f : a, d == 0 ? b : a + .12f, .435f, .45f, .1f, 2.4f ) );
	}
	Text( label, W( f, s0 + L / 2, .665f, top + .12f ), f.yaw, .46f, C( .95f, .95f, .92f ), gHall ); foreach ( float q in new[] { s0 - .5f, s0 + L + .5f } ) Bollard( W( f, q, 1.6f, -.06f ) );
}
// trusses, columns, raised glazed monitor
for ( int k = 0; k <= 11; k++ )
{
	float x = HX0 + k * 2 * P + (k == 0 ? .4f : k == 11 ? -.4f : 0); bool gapS = k is 3 or 8; In( "Hall steel", () =>
	{
		foreach ( int s in new[] { -1, 1 } ) { float y = HC + s * (HS - .5f); bool cut = s < 0 && gapS; IBeam( MP, new( x, y, cut ? F + T3 + .1f : F ), new( x, y, F + 10.4f ), Vector3.Left, .55f, .26f, .014f, .022f ); if ( !cut ) { Box( MP, new( x - .22f, y - .36f, F ), new( x + .22f, y + .36f, F + .03f ) ); foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Box( MP, new( x + a * .17f - .02f, y + b * .31f - .02f, F + .03f ), new( x + a * .17f + .02f, y + b * .31f + .02f, F + .08f ) ); } Stick( MP, new( x, y, Hz( y ) - .3f ), new( x, HC, Hz( HC ) - .3f ), .22f, .16f ); }
		Stick( MP, new( x, HY0 + .5f, F + 9.45f ), new( x, HY1 - .5f, F + 9.45f ), .22f, .15f ); int n = 12; for ( int j = 0; j < n; j++ ) { float a = HY0 + .5f + j * (2 * HS - 1) / n, b = a + (2 * HS - 1) / n; Stick( MP, new( x, a, F + 9.45f ), new( x, a, Hz( a ) - .3f ), .09f, .09f ); if ( j < n / 2 ) Stick( MP, new( x, a, Hz( a ) - .32f ), new( x, b, F + 9.47f ), .1f, .1f ); else Stick( MP, new( x, a, F + 9.47f ), new( x, b, Hz( b ) - .32f ), .1f, .1f ); }
		if ( k > 0 && k < 11 ) foreach ( int s in new[] { -1, 1 } ) { float y = HC + s * MON2; Stick( MP, new( x, y, Hz( y ) - .3f ), new( x, y, Hz( y ) + 1.95f ), .16f, .16f ); Stick( MP, new( x, y, Hz( y ) + 1.9f ), new( x, HC, Hz( MON2 + HC ) + 2.32f ), .14f, .16f ); }
	} );
}
In( "Hall steel", () =>
{
	foreach ( var (x, js) in new[] { (HX0 + .4f, new[] { 2, 4, 7, 9 }), (HX1 - .4f, new[] { 1, 3, 5, 8, 10 }) } ) foreach ( int j in js ) { float y = HY0 + j * P; IBeam( MP, new( x, y, F ), new( x, y, F + 9.4f ), Vector3.Forward, .28f, .16f ); }
	foreach ( int k in new[] { 0, 10 } ) { float a = HX0 + k * 2 * P + .5f, b = a + 2 * P - .9f; foreach ( float y in new[] { HY0 + .5f, HY1 - .5f } ) { Stick( MP, new( a, y, F + 1 ), new( b, y, F + 9.3f ), .08f, .08f ); Stick( MP, new( a, y, F + 9.3f ), new( b, y, F + 1 ), .08f, .012f ); } for ( int q = 0; q < 4; q++ ) { float ya = HY0 + .6f + q * 8.6f; Stick( MP, new( a, ya, F + 9.5f ), new( b, ya + 8.6f, F + 9.5f ), .07f, .07f ); Stick( MP, new( b, ya, F + 9.52f ), new( a, ya + 8.6f, F + 9.52f ), .07f, .012f ); } }
} );
In( "Hall purlins", () => { foreach ( int s in new[] { -1, 1 } ) { for ( int j = 0; j < 9; j++ ) { float y = HC + s * (MON2 + .15f + j * 1.6f); Stick( MP, new( HX0 + .1f, y, Hz( y ) - .12f ), new( HX1 - .1f, y, Hz( y ) - .12f ), .07f, .18f ); } foreach ( float d in new[] { .3f, 2.4f, 4.4f } ) Stick( MP, new( HX0 + 2 * P, HC + s * d, Hz( HC + MON2 ) + 2.40f - d * .1f ), new( HX1 - 2 * P, HC + s * d, Hz( HC + MON2 ) + 2.40f - d * .1f ), .06f, .14f ); } } );
{
	float mx0 = HX0 + 2 * P, mx1 = HX1 - 2 * P, zm = Hz( HC + MON2 ); void Sheet( float xa, float xb, int s, float d0, float d1, Func<float, float> z )
	{
		int n = (int)MathF.Round( (xb - xa) / .47f ); float q = (xb - xa) / n; float[] px = { 0, q * .6f, q * .7f, q * .88f, q }, pz = { 0, 0, .04f, .04f, 0 }; var up = new List<Vector3[]>(); for ( int i = 0; i < n; i++ ) for ( int j = 0; j < 4; j++ ) { float x0 = xa + i * q + px[j], x1 = xa + i * q + px[j + 1], ya = HC + s * d1, yb = HC + s * d0; var g = new Vector3[] { new( x0, ya, z( d1 ) + pz[j] ), new( x1, ya, z( d1 ) + pz[j + 1] ), new( x1, yb, z( d0 ) + pz[j + 1] ), new( x0, yb, z( d0 ) + pz[j] ) }; if ( s > 0 ) Array.Reverse( g ); up.Add( g ); }
		In( "Hall roof", () => { foreach ( var g in up ) { Face( MP, g ); var (e0, e1) = s > 0 ? (g[3], g[2]) : (g[0], g[1]); var dn = Vector3.Up * .012f; if ( s > 0 ) Quad( MP, e1 - dn, e0 - dn, e0, e1 ); else Quad( MP, e0 - dn, e1 - dn, e1, e0 ); } } );   /* with the edge at the eaves */ In( "Hall lining", () => { foreach ( var g in up ) Face( MP, g.Reverse().Select( v => v - Vector3.Up * .012f ).ToArray() ); } );
	}
	foreach ( int s in new[] { -1, 1 } ) { float Slope( float d ) => F + HH + .06f + (HS - d) * .10f; Sheet( HX0 - .15f, HX1 + .15f, s, MON2 - .1f, HS + .3f, Slope ); Sheet( HX0 - .15f, mx0, s, 0, MON2 - .1f, Slope ); Sheet( mx1, HX1 + .15f, s, 0, MON2 - .1f, Slope ); Sheet( mx0 - .3f, mx1 + .3f, s, 0, MON2 + .45f, d => zm + 2.5f - d * .1f ); }
	foreach ( int s in new[] { -1, 1 } ) { float y = HC + s * MON2; In( "Glazing", () => { for ( int k = 0; k < 9; k++ ) { float a = mx0 + k * 2 * P, b = a + 2 * P; Pane( new( a, y, zm + .3f ), new( b, y, zm + .3f ), new( b, y, zm + 1.9f ), new( a, y, zm + 1.9f ) ); } } ); In( "Hall trim", () => { Box( MP, new( mx0, y - .07f, zm - .15f ), new( mx1, y + .07f, zm + .32f ) ); Box( MP, new( mx0, y - .07f, zm + 1.86f ), new( mx1, y + .07f, zm + 2.0f ) ); for ( int k = 0; k <= 72; k++ ) { float x = mx0 + k * (mx1 - mx0) / 72; Stick( MP, new( x, y, zm + .3f ), new( x, y, zm + 1.9f ), k % 4 == 0 ? .08f : .035f, k % 4 == 0 ? .08f : .04f ); } Stick( MP, new( mx0, y, zm + 1.1f ), new( mx1, y, zm + 1.1f ), .04f, .04f ); } ); }
	In( "Hall gables", () => { foreach ( var (x, s) in new[] { (mx0, -1), (mx1, 1) } ) foreach ( int side in new[] { 1, -1 } ) for ( int h = 0; h < 2; h++ ) { float d0 = h == 0 ? -MON2 : 0, d1 = h == 0 ? 0 : MON2; float dx = side * s * .02f; var q = new Vector3[] { new( x + dx, HC + d0, zm - .1f ), new( x + dx, HC + d1, zm - .1f ), new( x + dx, HC + d1, zm + 2.48f - MathF.Abs( d1 ) * .1f ), new( x + dx, HC + d0, zm + 2.48f - MathF.Abs( d0 ) * .1f ) }; if ( side * s < 0 ) Array.Reverse( q ); Face( RIB, q ); } } );
	In( "Hall trim", () => { Stick( MP, new( mx0 - .35f, HC, zm + 2.55f ), new( mx1 + .35f, HC, zm + 2.55f ), .5f, .05f ); foreach ( float x in new[] { HX0 - .09f, HX1 + .09f } ) foreach ( int s in new[] { -1, 1 } ) Stick( MP, new( x, HC + s * (HS + .32f), Hz( HY0 ) - .13f ), new( x, HC, Hz( HC ) - .08f ), .11f, .36f ); } );
	foreach ( int s in new[] { -1, 1 } ) { float y = HC + s * (HS + .38f), z = Hz( HY0 ) - .13f; In( "Hall trim", () => { Extrude( MP, new Vector2[] { new( -.13f, -.1f ), new( .13f, -.1f ), new( .13f, .09f ), new( .11f, .09f ), new( .11f, -.08f ), new( -.11f, -.08f ), new( -.11f, .09f ), new( -.13f, .09f ) }, new( HX0 - .2f, y, z ), new( HX1 + .2f, y, z ), Vector3.Up ); foreach ( int i in s < 0 ? new[] { 0, 11, 13, 22 } : new[] { 0, 4, 8, 12, 15, 18, 22 } ) { float x = HX0 + Math.Clamp( i * P, .5f, HN * P - .5f ), wy = HC + s * (HS + .2f); Tube( MP, .06f, 8, new( x, wy, z - .1f ), new( x, wy, F + .25f ), new( x, wy + s * .22f, F + .1f ) ); } } ); }
}
In( "Hall floor", () => Slab( FLOOR, HX0 - .1f, HY0 - .12f, HX1 + .1f, HY1 + .12f, F, 8.2f ) ); In( "Hall joints", () => { for ( int k = 1; k < 11; k++ ) Slab( MP, HX0 + k * 2 * P - .006f, HY0 + .1f, HX0 + k * 2 * P + .006f, HY1 - .1f, F + .003f, 40 ); for ( int j = 1; j < 6; j++ ) Slab( MP, HX0 + .2f, HY0 + j * 5.96f - .006f, HX1 - .2f, HY0 + j * 5.96f + .006f, F + .003f, 80 ); } );
In( "Hall marks", () => { foreach ( var (a, b, c, d) in new[] { (HX0 + 1.1f, HY0 + 1.1f, HX1 - 1.1f, HY0 + 1.2f), (HX0 + 1.1f, HY1 - 1.2f, HX1 - 1.1f, HY1 - 1.1f), (HX0 + 1.1f, HY0 + 1.1f, HX0 + 1.2f, HY1 - 1.1f), (HX1 - 1.2f, HY0 + 1.1f, HX1 - 1.1f, HY1 - 1.1f) } ) Slab( MP, a, b, c, d, F + .012f, 80 ); } );
for ( int k = 0; k < 11; k++ ) foreach ( float d in new[] { -11.5f, 11.5f } ) { HighBay( HX0 + (k * 2 + 1) * P, HC + d, Hz( HC + d ) - .15f, gHall, k % 3 == 1 ? 21 : 0 );  }
In( "Red pipework", () => Tube( MP, .07f, 10, new( HX0 + .8f, HY1 - .35f, F + .1f ), new( HX0 + .8f, HY1 - .35f, F + 9.0f ), new( HX1 - .8f, HY1 - .35f, F + 9.0f ) ) );
for ( int k = 0; k < 4; k++ ) Put( k % 2 == 0 ? "electricalindustrialpanel1" : "electricalindustrialpanel2", new( HX1 - .22f, HY1 - 4.2f - k * .5f, F + 1.5f ), 180, gHall ); In( "Hall purlins", () => { for ( int k = 0; k < 4; k++ ) Tube( MP, .022f, 6, new( HX1 - .28f, HY1 - 4.2f - k * .5f, F + 1.9f ), new( HX1 - .28f, HY1 - 4.2f - k * .5f, F + 4.2f ) ); } );
In( "Sign board", () => WB( MP, hf[1], 8.6f * P, 13.4f * P, .12f, .2f, T3 + .8f, T3 + 2.4f ) ); Text( "IRONVALE ERECTING HALL", W( hf[1], 11 * P, .215f, T3 + 1.6f ), -90, .85f, C( .95f, .95f, .92f ), gHall );
foreach ( var (w, s) in new[] { (1, 2f * P), (1, 20f * P), (2, 4 * P) } ) Put( SEC, W( hf[w], s, .3f, 8.6f ), hf[w].yaw - 90, gHall, 1.5f );

// =====================================================================  RAIL SIDING
const float RY = -292.35f, RT = G + .36f; float rx0 = 273.5f, rx1 = 416.5f;
In( "Ballast", () => { for ( float x = rx0 - 1; x < rx1 + 1; x += 12 ) { float b = MathF.Min( x + 12, rx1 + 1 ); Loft( STONE, new Vector3[] { new( x, RY - 2.1f, G - .2f ), new( x, RY + 1.45f, G - .2f ), new( x, RY + 1.4f, G + .19f ), new( x, RY - 1.55f, G + .19f ) }, new Vector3[] { new( b, RY - 2.1f, G - .2f ), new( b, RY + 1.45f, G - .2f ), new( b, RY + 1.4f, G + .19f ), new( b, RY - 1.55f, G + .19f ) } ); } } );
In( "Sleepers", () => { for ( float x = rx0; x < rx1; x += .72f ) Box( WOOD, new( x - .125f, RY - 1.25f, G + .08f ), new( x + .125f, RY + 1.25f, G + .215f ) ); } );
var railSec = new Vector2[] { new( -.07f, 0 ), new( .07f, 0 ), new( .07f, .012f ), new( .01f, .03f ), new( .01f, .11f ), new( .035f, .12f ), new( .035f, .15f ), new( -.035f, .15f ), new( -.035f, .12f ), new( -.01f, .11f ), new( -.01f, .03f ), new( -.07f, .012f ) };
In( "Rails", () => { foreach ( float d in new[] { -.7525f, .7525f } ) Extrude( MP, railSec, new( rx0, RY + d, G + .21f ), new( rx1, RY + d, G + .21f ), Vector3.Up ); } );
In( "Bright steel", () => { foreach ( float d in new[] { -.7525f, .7525f } ) Slab( MP, rx0 + 6, RY + d - .025f, rx1 - 6, RY + d + .025f, G + .3625f, 40 ); } );
foreach ( var (x, s) in new[] { (rx0 + 1.6f, 1), (rx1 - 1.6f, -1) } )
{   // rail-built buffer stops
	In( "Rails", () => { foreach ( float d in new[] { -.7525f, .7525f } ) { Stick( MP, new( x, RY + d, RT - .1f ), new( x, RY + d, RT + 1.25f ), .12f, .14f ); Stick( MP, new( x - s * 1.5f, RY + d, RT - .1f ), new( x, RY + d, RT + 1.05f ), .1f, .12f ); Stick( MP, new( x + s * .9f, RY + d, RT ), new( x, RY + d, RT + .6f ), .1f, .1f ); } } ); In( "Signal red", () => Cham( MP, x - .13f + s * .1f, RY - 1.35f, RT + .85f, x + .13f + s * .1f, RY + 1.35f, RT + 1.22f, .02f ) ); In( "Platform lines", () => { foreach ( float d in new[] { -.48f, .48f } ) Box( MP, new( x + s * .235f - .006f, RY + d - .2f, RT + .87f ), new( x + s * .235f + .006f, RY + d + .2f, RT + 1.20f ) ); } ); In( "Wheels", () => { foreach ( float d in new[] { -.87f, .87f } ) { Tube( MP, .09f, 10, new( x + s * .2f, RY + d, RT + 1.03f ), new( x + s * .5f, RY + d, RT + 1.03f ) ); Tube( MP, .22f, 14, new( x + s * .5f, RY + d, RT + 1.03f ), new( x + s * .54f, RY + d, RT + 1.03f ) ); } } );
}
KitPut( "wagon_flat", new( 312, RY, RT ), 0, gRail ); KitPut( "wagon_stakes", new( 327.1f, RY, RT ), 0, gRail ); KitPut( "wagon_flat", new( 342.2f, RY, RT ), 0, gRail, "rust" ); KitPut( "wagon_hopper", new( 369f, RY, RT ), 0, gRail ); KitPut( "wagon_tank", new( 382.2f, RY, RT ), 0, gRail ); Put( CO3, new( 308.3f, RY, RT + 1.26f ), 0, gRail ); Put( CO4, new( 342.6f, RY, RT + 1.26f ), 0, gRail );
KitPut( "stock_beams_wagon", new( 327.1f, RY, RT + 1.27f ), 0, gRail );
{   // goods platform: ramp, steps, canopy
	const float pa = 298, pb = 356, py0 = RY + 1.62f, py1 = -287.1f; float pz = G + 1.42f;
	In( "Platform", () => { Box( ROUGH, new( pa, py0 + .12f, G - .3f ), new( pb, py1, pz - .12f ) ); for ( float x = pa; x < pb - .1f; x += 2.9f ) Box( CONC, new( x, py0, pz - .12f ), new( x + 2.88f, py1 + .06f, pz ) ); Loft( CONC, new Vector3[] { new( pb, py0 + .12f, G - .1f ), new( pb, py1, G - .1f ), new( pb, py1, pz ), new( pb, py0 + .12f, pz ) }, new Vector3[] { new( pb + 11.5f, py0 + .12f, G - .1f ), new( pb + 11.5f, py1, G - .1f ), new( pb + 11.5f, py1, G + .015f ), new( pb + 11.5f, py0 + .12f, G + .015f ) } ); for ( int k = 0; k < 8; k++ ) Box( CONC, new( pa - .3f * (8 - k), py0 + .6f, G - .2f ), new( pa - .3f * (7 - k), py1, G + (k + 1) * (1.42f / 9f) ) ); } );
	In( "Platform lines", () => Slab( MP, pa, py0 + .55f, pb, py0 + .65f, pz + .008f, 60 ) );
	In( "Canopy steel", () =>
	{
		for ( int k = 0; k <= 5; k++ ) { float x = 311 + k * 6.4f, y = -288.3f; Tube( MP, .11f, 12, new( x, y, pz ), new( x, y, pz + 3.9f ) ); Tube( MP, .2f, 12, new( x, y, pz ), new( x, y, pz + .25f ) ); Stick( MP, new( x, y + 1.5f, pz + 4.0f ), new( x, y - 2.6f, pz + 3.75f ), .1f, .18f ); Stick( MP, new( x, y, pz + 2.8f ), new( x, y - 1.7f, pz + 3.72f ), .07f, .09f ); Stick( MP, new( x, y, pz + 3.0f ), new( x, y + 1.1f, pz + 3.9f ), .07f, .09f ); }
		foreach ( var (y, z) in new[] { (-286.9f, 4.08f), (-288.3f, 3.98f), (-289.6f, 3.90f), (-290.8f, 3.83f) } ) Stick( MP, new( 309.8f, y, pz + z - .05f ), new( 344.2f, y, pz + z - .05f ), .08f, .12f );
		for ( int i = 0; i < 115; i++ ) { float x = 309.8f + i * .3f; Box( MP, new( x, -290.95f, pz + 3.42f - i % 2 * .07f ), new( x + .27f, -290.92f, pz + 3.86f ) ); }
		foreach ( float x in new[] { 302.4f, 305.6f, 348.4f, 351.6f } ) Stick( MP, new( x, -287.3f, pz ), new( x, -287.3f, pz + 2.4f ), .07f, .07f );
	} );
	In( "Sawtooth roof", () => { for ( int i = 0; i < 5; i++ ) { float x = 309.7f + i * 6.9f; Vector3[] q = { new( x, -290.95f, pz + 3.93f ), new( x + 6.9f, -290.95f, pz + 3.93f ), new( x + 6.9f, -286.7f, pz + 4.20f ), new( x, -286.7f, pz + 4.20f ) }; Face( RIB, q ); Face( RIB, q.Reverse().Select( v => v - Vector3.Up * .02f ).ToArray() ); } } );
	In( "Sign board", () => { foreach ( float x in new[] { 304f, 350f } ) Box( MP, new( x - 1.8f, -287.32f, pz + 1.7f ), new( x + 1.8f, -287.26f, pz + 2.35f ) ); } ); Text( "FOUNDRY WORKS", new( 304, -287.34f, pz + 2.02f ), -90, .42f, C( .95f, .95f, .92f ), gRail ); Text( "FOUNDRY WORKS", new( 350, -287.34f, pz + 2.02f ), -90, .42f, C( .95f, .95f, .92f ), gRail );
	foreach ( var (x, y, id) in new[] { (314.5f, -288.0f, CRATE2), (316.6f, -288.2f, CRATE1), (333.6f, -288.1f, CRATE1), (340f, -288.2f, CRATE2) } ) Put( id, new( x, y, pz ), R( -8, 8 ), gRail ); foreach ( float x in new[] { 324.6f, 325.5f } ) Sub( DRUM, new( x, -287.8f, pz ), 0, gRail ); Put( "wheelbarrow", new( 329.5f, -288.6f, pz ), 20, gRail ); Lamp( new( 327, -288.8f, pz + 3.3f ), 12, new Color( 1f, .86f, .62f ) * 1.6f, gRail );
	KitPut( "stock_rails", new( 406, -289.2f, G ), 0, gRail );
}

// =====================================================================  SUBSTATION
const float SX0 = 273.2f, SX1 = 297.2f, SY0 = -211.5f, SY1 = -178.2f; In( "Sub gravel", () => { Slab( STONE, SX0, SY0, SX1 + .2f, SY1 + 1.8f, G - .01f, 6 ); } ); In( "Asphalt", () => { Slab( ASPH, 271.2f, HY0 - .1f, SX0, -176.4f, G ); Slab( ASPH, SX0, HY0 - .1f, 297.4f, SY0, G ); } );
foreach ( float y in new[] { -204.2f, -194.4f } ) { KitPut( "transformer_power", new( 280.2f, y, G ), 0, gSub, y < -200 ? null : "sand" ); KitPut( "isolator_set", new( 290.8f, y, G ), 0, gSub ); }
foreach ( float x in new[] { 287.6f, 294f } ) KitPut( "busbar_portal", new( x, -199.3f, G ), 0, gSub ); KitPut( "mast_lightning", new( 295.8f, -210f, G ), 0, gSub ); In( "Sub concrete", () => Box( ROUGH, new( 276.6f, -199.5f, G - .3f ), new( 284f, -199.1f, G + 4.2f ) ) );
{   // relay room, trench covers, inner palisade, warning signs
	var rr = Frames( 274.4f, -188.4f, 280.4f, -183.6f ); In( "Sub concrete", () => { Pierced( CMU, rr[1], 6, -.2f, 0, -.3f, 3.2f, (3.6f, 5.022f, 0, 2.845f) ); Pierced( CMU, rr[2], 4.8f, -.2f, 0, -.3f, 3.2f, (1.6f, 3.2f, 1.5f, 2.4f) ); WB( CMU, rr[0], 0, 6, -.2f, 0, -.3f, 3.2f ); WB( CMU, rr[3], 0, 4.8f, -.2f, 0, -.3f, 3.2f ); Box( CONC, new( 274.1f, -188.7f, F + 3.2f ), new( 280.7f, -183.3f, F + 3.4f ) ); Slab( CONC, 274.4f, -188.4f, 280.4f, -183.6f, F, 8 ); for ( float x = 281; x < 293; x += .82f ) Box( CONC, new( x, -188.2f, G - .1f ), new( x + .8f, -187.4f, G + .05f ) ); } ); SteelWindow( rr[2], 1.6f, 3.2f, 1.5f, 2.4f, .5f, false ); SteelDoor( rr[1], 4.311f, false, gSub, "Dark trim", C( .35f, .45f, .42f ) ); Put( CABL, new( 283.5f, -184.4f, G ), -90, gSub ); Put( "street_cabinet_medium", new( 285f, -184.4f, G ), -90, gSub );
	float x1 = SX0 + .2f + 7 * P, y1 = SY0 + 10 * P; void Pales( float ax, float ay, float bx, float by, float look ) { bool h = bx - ax > by - ay; float L = h ? bx - ax : by - ay; int n = (int)MathF.Round( L / P ); float st = L / n; for ( int k = 0; k < n; k++ ) KitPut( "fence_palisade", new( ax + (h ? (k + .5f) * st : 0), ay + (h ? 0 : (k + .5f) * st), G ), look + 90, gSub ).WorldScale = new Vector3( st / P, 1, 1 ); }
	Pales( SX0 + .2f, SY0, SX0 + 9.9f, SY0, -90 ); Pales( SX0 + 13.2f, SY0, x1, SY0, -90 ); Pales( x1, SY0, x1, -177.2f, 0 ); Pales( SX0 + 13.2f, SY0 + .05f, SX0 + 13.2f, SY0 + 3.2f, 180 ); foreach ( var (x, y) in new[] { (SX0 + 9.9f, SY0), (SX0 + 13.2f, SY0), (x1, -177.2f) } ) KitPut( "post_fence", new( x, y, G ), 0, gSub );
	Put( "dangersign01", new( 279.6f, SY0 - .06f, G + 1.4f ), -90, gSub, 1.8f ); Put( "signagedanger04", new( 291.5f, SY0 - .06f, G + 1.4f ), -90, gSub, 1.8f ); Put( "dangersign01", new( x1 + .06f, -196, G + 1.4f ), 0, gSub, 1.8f );
}

// =====================================================================  FOUNDRY PLANT (west five bays)
In( "Foundry steel", () => { foreach ( float y in new[] { FY0 + 1.45f, FM - .72f, FM + .72f, FY1 - 1.45f } ) { IBeam( MP, new( FX0 + .8f, y, F + 5.65f ), new( FX1 - .8f, y, F + 5.65f ), Vector3.Up, .50f, .22f ); for ( int k = 1; k < NB; k++ ) { float x = FX0 + k * BW; Box( MP, new( x - .1f, y - .5f, F + 5.18f ), new( x + .1f, y + .5f, F + 5.40f ) ); } foreach ( float x in new[] { 305.5f, FX1 - 1.2f } ) Box( MP, new( x - .1f, y - .12f, F + 5.9f ), new( x + .1f, y + .12f, F + 6.35f ) ); } } );
KitPut( "crane_overhead_low", new( 312.5f, -261.865f, F ), 0, gMac ); KitPut( "crane_overhead", new( 342.5f, -276.135f, F ), 0, gMac );
Vector3[] RingZ( float r, float z, int n = 22 ) => Ring( r, n ).Select( q => new Vector3( q.x, q.y, z ) ).ToArray();
KitPut( "furnace_cupola", new( 300.4f, -278.4f, F ), 0, gMac );   // deck, rails and ladder stay geometry: players climb them
Machine( new( 300.4f, -278.4f, F ), 0, () =>
{
	In( "Foundry steel", () => { Box( TREAD, new( -1.9f, 1.3f, 4.55f ), new( 2.1f, 3.3f, 4.65f ) ); foreach ( float x in new[] { -1.8f, 2f } ) foreach ( float y in new[] { 1.4f, 3.2f } ) Stick( MP, new( x, y, 0 ), new( x, y, 4.55f ), .14f, .14f ); } );
	In( "Safety yellow", () => { foreach ( float h in new[] { 5.2f, 5.75f } ) { Stick( MP, new( -1.85f, 3.25f, h ), new( 2.05f, 3.25f, h ), .045f, .045f ); Stick( MP, new( -1.85f, 1.4f, h ), new( -1.85f, 3.25f, h ), .045f, .045f ); } foreach ( var (x, y) in new[] { (-1.85f, 1.4f), (-1.85f, 3.25f), (.1f, 3.25f), (2.05f, 3.25f), (2.05f, 2.5f) } ) Stick( MP, new( x, y, 4.65f ), new( x, y, 5.77f ), .045f, .045f ); foreach ( float y in new[] { 1.55f, 2.05f } ) Tube( MP, .025f, 8, new( 2.2f, y, 0 ), new( 2.2f, y, 5.75f ) ); for ( float z = .3f; z < 4.7f; z += .3f ) Tube( MP, .014f, 6, new( 2.2f, 1.55f, z ), new( 2.2f, 2.05f, z ) ); } );
} );
KitPut( "furnace_arc", new( 302.2f, -261.6f, F ), 0, gMac );
KitPut( "ladle_teeming", new( 312.5f, -261.865f, F ), 0, gMac );
Lamp( new( 312.5f, -261.8f, F + 3.4f ), 6, new Color( 1f, .42f, .12f ) * 3f, gMac );
// moulding floor: flasks set in black sand, several just poured
In( "Foundry sand", () => Slab( SOIL, 307.6f, -282.6f, 321.4f, -271.2f, F + .012f, 6 ) );
for ( int i = 0; i < 5; i++ ) KitPut( "flask_column", new( 309.2f + i * 2.6f, -281f, F ), 0, gMac, i < 2 ? "hot" : null );
KitPut( "press_forging", new( 327.2f, -277.6f, F ), 0, gMac ); KitPut( "truck_billet", new( 323.5f, -277.55f, F ), 0, gMac );
In( "Safety yellow", () => { foreach ( float x in new[] { -2.2f, -1.1f, 0, 1.1f, 2.2f } ) Stick( MP, new( 327.2f + x, -280f, F ), new( 327.2f + x, -280f, F + 1.1f ), .05f, .05f ); foreach ( float z in new[] { .6f, 1.1f } ) Stick( MP, new( 325f, -280f, F + z ), new( 329.4f, -280f, F + z ), .05f, .05f ); } );
KitPut( "furnace_reheat", new( 328.2f, -259.2f, F ), 0, gMac ); KitPut( "table_roller", new( 334.2f, -259.2f, F ), 0, gMac );
Lamp( new( 331.8f, -259.2f, F + 1.9f ), 5, new Color( 1f, .40f, .10f ) * 2.4f, gMac );
// machine shop along the north wall: centre lathe, pillar drill, bandsaw
KitPut( "machine_lathe", new( 317.6f, -256.1f, F ), 0, gMac ); KitPut( "machine_drill", new( 320.8f, -255.8f, F ), 0, gMac ); KitPut( "machine_bandsaw", new( 323.2f, -255.8f, F ), 0, gMac );
{   // control room
	var cr = Frames( 333.6f, -283.4f, 337.8f, -279.2f ); In( "Sub concrete", () => { Pierced( CMU, cr[0], 4.2f, -.2f, 0, 0, 2.9f, (.8f, 3.4f, 1.0f, 2.3f) ); Pierced( CMU, cr[2], 4.2f, -.2f, 0, 0, 2.9f, (1.6f, 3.022f, 0, 2.845f) ); WB( CMU, cr[3], 0, 4.2f, -.2f, 0, 0, 2.9f ); } ); SteelWindow( cr[0], .8f, 3.4f, 1.0f, 2.3f, .9f, false ); In( "Dark trim", () => Box( MP, new( 333.4f, -283.4f, F + 2.9f ), new( 338, -279.0f, F + 3.02f ) ) ); Put( DOORFR, W( cr[2], 2.311f, -.1f, 0 ), 0, gMac, 1, null, true, C( .2f, .25f, .23f ) ); Put( "metaldoor03a", W( cr[2], 2.311f, -.1f, .01f ) + new Vector3( 0, .59f, 0 ), -95, gMac, 1, null, true, C( .3f, .42f, .38f ) ); Sub( "office_desk", new( 335.3f, -279.95f, F ), -90, gMac ); Sub( CHAIR, new( 335.2f, -281.0f, F ), 100, gMac ); Sub( MON, new( 335.7f, -279.8f, F + .761f ), -95, gMac ); Lamp( new( 335.7f, -281.3f, F + 2.3f ), 5, new Color( 1f, .95f, .85f ), gMac ); for ( int k = 0; k < 3; k++ ) Put( k % 2 == 0 ? "electricalindustrialpanel1" : "electricalindustrialpanel2", new( 333.58f, -282.6f + k * .95f, F + 1.5f ), 180, gMac );
}
foreach ( var (x, y) in new[] { (315.2f, -270.0f), (316.1f, -270.0f), (315.6f, -270.8f) } ) Sub( DRUM, new( x, y, F ), R( 0, 360 ), gMac ); Sub( "toolchest", new( 325.2f, -255.2f, F ), -90, gMac ); Sub( GASB, new( 326.4f, -255.2f, F ), 0, gMac ); Sub( GASB, new( 326.9f, -255.2f, F ), 0, gMac );
// guard rail between plant and the clear floor, with gaps for the aisles
In( "Safety yellow", () => { foreach ( var (a, b) in new[] { (-282.6f, -276.6f), (-271.6f, -266.4f), (-261.4f, -255.4f) } ) { for ( int i = 0; i < 4; i++ ) { float y = a + i * (b - a) / 3; Stick( MP, new( 339.2f, y, F ), new( 339.2f, y, F + 1.1f ), .07f, .07f ); } foreach ( float z in new[] { .55f, 1.05f } ) Stick( MP, new( 339.2f, a, F + z ), new( 339.2f, b, F + z ), .06f, .12f ); } } );
In( "Floor marks", () => { void L( float a, float b, float c, float d ) => Slab( MP, a, b, c, d, F + .012f, 30 ); L( 305.6f, -271.05f, 339, -270.95f ); L( 305.6f, -266.6f, 339, -266.5f ); L( 340.2f, -282.4f, 340.3f, -255.6f ); L( 340.2f, -255.7f, 370.4f, -255.6f ); L( 340.2f, -282.4f, 370.4f, -282.3f ); L( 370.3f, -282.4f, 370.4f, -264.5f ); } );
In( "Red pipework", () => { foreach ( float y in new[] { FY0 + .62f, FY1 - .62f } ) Tube( MP, .06f, 8, new( FX0 + 1, y, F + 7.2f ), new( FX1 - 1, y, F + 7.2f ) ); } );
// boilers, steam main, flues to the stack
foreach ( float y in new[] { -271.6f, -264.4f } )
{
	KitPut( "boiler_shell", new( 289.6f, y, F ), 0, gFac );
	In( "Black iron", () => Tube( MP, .4f, 12, new( 292.2f, y, F + 3.25f ), new( 292.2f, y, F + 4.6f ), new( 282f, y, F + 4.6f ) ) ); In( "Machine grey", () => Tube( MP, .11f, 8, new( 289.6f, y + .1f, F + 3.4f ), new( 289.6f, y + 1.9f, F + 3.4f ), new( 295.8f, y + 1.9f, F + 3.4f ) ) );
}
Lamp( new( 289.6f, -268, F + 5.4f ), 11, new Color( 1f, .92f, .78f ) * 2.4f, gFac );
In( "Black iron", () => { Tube( MP, .55f, 18, new( 282.6f, -271.6f, F + 4.6f ), new( 281.2f, -271.6f, F + 4.6f ), new( 281.2f, -268.9f, F + 3.4f ), new( 280.0f, -268.9f, F + 3.4f ) ); Tube( MP, .55f, 18, new( 282.6f, -264.4f, F + 4.6f ), new( 281.2f, -264.4f, F + 4.6f ), new( 281.2f, -267.1f, F + 3.4f ), new( 280f, -267.1f, F + 3.4f ) ); } );

// =====================================================================  YARD CONTENT
foreach ( var (k, id, look) in new[] { (0, "car", 90f), (1, "van", -90f), (4, "pickup", 90f), (6, "car", -90f), (11, "pickup", 90f) } ) Car( id, 380.3f + k * 2.6f, -179.7f, G, look, gYard );
{ string[] col = { CO4, CO3, CO4, CO3, CO4 }; for ( int k = 0; k < 5; k++ ) { Put( col[k], new( 411.8f, -211 + k * 3.2f, G ), 180 + R( -.5f, .5f ), gYard ); if ( k is 1 or 2 ) Put( col[(k + 2) % 5], new( 411.8f, -211 + k * 3.2f, G + 2.853f ), 180, gYard ); } }
KitPut( "trailer_flat", new( 392f, -221.5f, G ), 90, gYard ); KitPut( "stock_beams_lorry", new( 392f, -221.5f, G + 1.36f ), 0, gYard, "grey" ); KitPut( "truck_tractor", new( 397.55f, -221.5f, G ), 90, gYard, "red" );
// steel stockyard under a travelling gantry crane
KitPut( "gantry_yard", new( 398, -272.2f, G ), 0, gYard ); In( "Rails", () => { foreach ( float y in new[] { -282f, -262.4f } ) Box( MP, new( 381, y - .04f, G - .05f ), new( 414.4f, y + .04f, G + .035f ) ); } );
for ( int r = 0; r < 3; r++ ) KitPut( "stock_beams", new( 388.5f, -278.7f + r * 5.6f, G ), 0, gYard, r == 1 ? "grey" : null ); KitPut( "stock_plates", new( 405.7f, -279f, G ), 0, gYard ); KitPut( "stock_tubes", new( 407.4f, -273.4f, G ), 0, gYard, "grey" ); KitPut( "stock_castings", new( 407.2f, -266.4f, G ), 0, gYard );
// scrap bunkers
In( "Concrete dark", () => { for ( int k = 0; k < 4; k++ ) Box( ROUGH, new( 384 + k * 7.4f, -258.6f, G - .2f ), new( 384.35f + k * 7.4f, -252.4f, G + 2.2f ) ); Box( ROUGH, new( 384, -258.95f, G - .2f ), new( 406.55f, -258.6f, G + 2.2f ) ); } ); foreach ( var (x, y, s, id) in new[] { (386.6f, -256.6f, 1.0f, "scrap_block"), (388.9f, -256.2f, 1.1f, "scrap_block"), (387.6f, -254.2f, .9f, "scrap_block"), (394.6f, -256.6f, .95f, "scrap_ball"), (396.8f, -255.4f, .7f, "scrap_ball") } ) Put( id, new( x, y, G - modelCache[id].Bounds.Mins.z * s / U - .08f ), R( 0, 360 ), gYard, s );
KitPut( "scrap_offcuts", new( 402.4f, -255.9f, G ), 0, gYard );
Put( "skip", new( 376.6f, -280f, G ), 90, gYard ); for ( int h = 0; h < 4; h++ ) Sub( PALLET, new( 299.2f, -252.6f, G + h * .146f ), 90 + R( -3, 3 ), gYard, .85f ); foreach ( var (x, y) in new[] { (313.4f, -252.9f), (314.2f, -252.8f) } ) Sub( DRUM, new( x, y, G ), R( 0, 360 ), gYard ); Sub( CRATE2, new( 340.6f, -252.8f, G ), 0, gYard );
foreach ( var (x, y, yaw) in new[] { (299.5f, -224f, 0f), (376.6f, -226f, 180f), (376.8f, -249f, 180f), (416.8f, -192f, 180f), (416.6f, -259f, 180f) } ) Put( "street_lamp_short", new( x, y, G ), yaw, gYard );
In( "Wear", () =>
{
	float z = G + .0135f; void D( string m, float x, float y, float w, float l, float yaw ) { z += .00012f; Flat( m, new( x, y, z ), w, l, yaw ); }
	for ( int k = 0; k < 26; k++ ) { float s = R( 2.4f, 5 ); D( "decal_asphalt_crack_line", R( 276, 414 ), k % 2 == 0 ? R( -228, -224.5f ) : R( -245, -242.5f ), s, s, R( 0, 360 ) ); } foreach ( var (a, b, n) in new[] { (321f, -219f, 8), (354f, -219f, 6), (328f, -250f, 8), (352f, -250f, 8), (376f, -260f, 4), (394f, -221f, 5), (398f, -270f, 9) } ) for ( int k = 0; k < n; k++ ) { float s = R( .6f, 2.4f ); D( k % 3 == 0 ? "decal_liquid_a" : "decal_stain_a", a + R( -5, 5 ), b + R( -2, 2 ), s, s, R( 0, 360 ) ); }
	foreach ( var (x, y, l, yaw) in new[] { (321f, -220f, 14f, 90f), (324f, -219f, 12f, 80f), (349f, -248f, 9f, 90f), (376f, -260f, 7f, 0f), (345f, -226.5f, 14f, 4f), (300f, -248f, 12f, 2f) } ) { var side = Rotation.FromYaw( yaw ).Left * .95f; foreach ( int s in new[] { -1, 1 } ) for ( int q = 0; q < 2; q++ ) D( "decal_tire_mark_a", x + side.x * s + q * .06f, y + side.y * s + q * .06f, .36f, l, yaw ); } foreach ( var (x, y) in new[] { (310f, -227f), (366f, -243f), (384f, -190f), (289f, -248f) } ) D( "decal_sewer_plate_a", x, y, .82f, .82f, 0 );
	z = F + .006f; foreach ( var (x, y, s) in new[] { (311f, -264f, 3f), (327f, -274f, 2.6f), (334f, -262f, 2.2f), (352f, -262f, 2.4f), (360f, -277f, 2f), (320f, -205f, 2.4f), (347f, -190f, 2f) } ) D( "decal_stain_a", x, y, s, s, s * 90 ); foreach ( var (x, y, l, yaw) in new[] { (321f, -206f, 12f, 88f), (324f, -199f, 12f, 70f), (349f, -260f, 9f, 90f) } ) foreach ( float o in new[] { -.95f, .95f } ) { var q = Rotation.FromYaw( yaw ).Left * o; D( "decal_tire_mark_a", x + q.x, y + q.y, .36f, l, yaw ); }
} );

// ---- emit
int meshes = 0;
foreach ( var (k, b) in batch ) { cancellationToken.ThrowIfCancellationRequested(); float cell = b.f.Count > 2500 ? 40 : 160; foreach ( var g in b.f.GroupBy( q => ((int)MathF.Floor( (q.p[0].x - 270) / cell ), (int)MathF.Floor( (q.p[0].y + 295) / 60 )) ) ) foreach ( var part in g.Chunk( 5000 ) ) { faces.Clear(); faces.AddRange( part ); Flush( k, b.p, b.solid, b.smooth, b.t, b.shadow ); meshes++; } }
// ---- Settle: the last step of this script. From every sign, wall piece, ceiling lamp and standing piece it traces to the surface that carries it and sets it there,
// 1 to 2 cm in front of a wall, tight under a ceiling, on the ground. Moves are small; what finds nothing to hold on to is listed in the result. Same block in every script of this half.
List<string> Settle( GameObject under, bool dry = false, string leave = "" )
{
	var said = new List<string>(); var skipIds = leave.Split( '|', StringSplitOptions.RemoveEmptyEntries ).ToHashSet(); var lampsHere = under.GetComponentsInChildren<PointLight>( true ).ToArray(); int nText = 0, nWall = 0, nCeil = 0, nFoot = 0;
	string At( Vector3 v ) => $"{v.x / U:0.00},{v.y / U:0.00},{v.z / U:0.00}";
	SceneTraceResult Ray( Vector3 a, Vector3 b, GameObject self ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( self ).UseRenderMeshes( true ).Run();
	const string wallIds = " extinguisher_wall hand_dryer consumer_unit fire_exit_light electrical_meter electrical_industrial_panel_1 electrical_industrial_panel_2 clock_01 clock_facade trap_jaw rope_hank board_tools_shadow light_wall_swan light_wall_lantern light_wall_half light_wall_globe light_wall_picture light_wall_ship lantern_box lantern_barn lantern_cylinder whiteboard_wall whiteboard_blank board_cork board_cork_wide aircon_unit_large_wall ";
	var hungAs = new Dictionary<string, string> { ["light_tube"] = "light_tube_hung", ["light_schoolhouse"] = "light_globe", ["light_flush"] = "light_dome", ["light_flush_drum"] = "light_drum" };
	const string footIds = " satellite_dish bollard_guard bollard_steel timber_park_bench street_bin picnic_long picnic_round shower_teak lamp_globe_twin budleja lantern ";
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
	foreach ( var r in under.GetComponentsInChildren<ModelRenderer>( true ).Where( q => q.Model is not null && q.GetType() == typeof( ModelRenderer ) ).ToArray() )
	{
		cancellationToken.ThrowIfCancellationRequested(); var g = r.GameObject; string path = r.Model.ResourcePath ?? r.Model.Name ?? ""; string id = System.IO.Path.GetFileNameWithoutExtension( path ); bool kit = path.Contains( "ironvale_kit" ); if ( skipIds.Contains( id ) ) continue; var b = r.Model.Bounds; var x = g.WorldTransform; var c = x.PointToWorld( b.Center );
		if ( wallIds.Contains( " " + id + " " ) )
		{
			float hx = b.Size.x / 2, hy = b.Size.y / 2; var ways = kit ? new[] { (d: Vector3.Left, h: hy) } : hx < hy * .7f ? new[] { (d: Vector3.Forward, h: hx), (d: Vector3.Backward, h: hx) } : hy < hx * .7f ? new[] { (d: Vector3.Left, h: hy), (d: Vector3.Right, h: hy) } : new[] { (d: Vector3.Forward, h: hx), (d: Vector3.Backward, h: hx), (d: Vector3.Left, h: hy), (d: Vector3.Right, h: hy) };
			float best = 99; var go = Vector3.Zero; foreach ( var (d, h) in ways ) { var w = g.WorldRotation * d; foreach ( float k in new[] { -.3f, 0, .3f } ) { var o = c + g.WorldRotation.Up * b.Size.z * k * g.WorldScale.x; var q = Ray( o, o + w * (h * g.WorldScale.x + (kit ? .9f : .45f) * U), g ); if ( q.Hit && !q.StartedSolid ) { float gap = q.Distance / U - h * g.WorldScale.x / U; if ( gap < best ) { best = gap; go = w; } } } }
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
		else if ( footIds.Contains( " " + id + " " ) )
		{
			float gap = 99; foreach ( var (sx, sy) in new[] { (0f, 0f), (.35f, .35f), (-.35f, .35f), (.35f, -.35f), (-.35f, -.35f) } ) { var a = x.PointToWorld( new Vector3( b.Center.x + b.Size.x * sx, b.Center.y + b.Size.y * sy, b.Mins.z ) ) + Vector3.Up * .1f * U; var q = Ray( a, a - Vector3.Up * 1.1f * U, g ); if ( q.Hit && !q.StartedSolid ) gap = MathF.Min( gap, q.Distance / U - .1f ); }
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
return new { settled, faceTotal, meshes, objects = root.GetAllObjects( true ).Count(), lamps = root.GetComponentsInChildren<PointLight>().Count(), top = string.Join( ", ", batch.OrderByDescending( q => q.Value.f.Count ).Take( 8 ).Select( q => $"{q.Key} {q.Value.f.Count}" ) ), seconds = clock.Elapsed.TotalSeconds };
