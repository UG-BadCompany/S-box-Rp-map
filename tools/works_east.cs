// Works East: trade estate on Works Road. Six rentable workshop units, a barrel-roofed warehouse, repair garage,
// filling point, parking and a fenced yard. Run from tools: python sb.py cs lib.cs works_east.cs
const string MP = "metal_painted_c", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", FLOOR = "concrete_pol_01", CONC = "floor_concrete_a", ROUGH = "materials/sbox/wall/concrete_rough_a.vmat", ASPH = "floor_asphalt_b", WORN = "floor_old_asphalt", GLASS = "materials/sbox/glass/glass_a.vmat", GLOW = "materials/sbox/fx/light_100.vmat", WOOD = "chipboard_a", CMU = "wall_brick_paint_02", PLASTER = "materials/sbox/ceiling/ceiling_plaster_01.vmat";
await Mats( MP, RIB, FLOOR, CONC, ROUGH, ASPH, WORN, GLASS, GLOW, WOOD, CMU, PLASTER, "decal_tire_mark_a", "decal_stain_a", "decal_asphalt_crack_line" );
repeat[ASPH] = 4; repeat[WORN] = 4; repeat[MP] = 2.4f; repeat[WOOD] = 1.6f; repeat[ROUGH] = 3.2f; repeat[FLOOR] = 4.1f; repeat[PLASTER] = 4;
string K( string g ) => "models/sbox/" + g + ".vmdl";
string DRUM = K( "warehouse/oil_drums/oil_drum_a" ), PALLET = K( "warehouse/wooden_pallet/pallet" ), CRATE1 = K( "warehouse/woodencrates/woodencrate_01" ), HIBAY = K( "industrial/industrial_light/industrial_light" ), EXT = K( "industrial/fire_extinguisher/fire_extinguisher" ), CHAIR = K( "office/office_chair/office_chair" ), MON = K( "office/computer_monitor_01/computer_monitor_01" ), GASB = K( "industrial/gas_cylinder_tall/gas_cylinder_tall" ), CO3 = K( "warehouse/shipping_container/shipping_container_06" );
await Models( "electricalindustrialpanel2 toolchest office_desk skip street_lamp_short metal_fence_panel grass_weeds_01 " + string.Join( ' ', DRUM, PALLET, CRATE1, HIBAY, EXT, CHAIR, MON, GASB, CO3 ) );
var root = Root( "Works East" ); GameObject Kid( string n ) { var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); return g; }
var gUnits = Kid( "Trade units" ); var gWare = Kid( "Arch warehouse" ); var gGar = Kid( "Repair garage" ); var gFuel = Kid( "Filling point" ); var gYard = Kid( "Yards" ); var gDoors = Kid( "Doors" );
var rnd = new Random( 23 ); float R( float a, float b ) => a + (float)rnd.NextDouble() * (b - a); Color C( float r, float g, float b ) => new Color( r, g, b );
var batch = new Dictionary<string, (GameObject p, Color t, bool solid, bool shadow, float smooth, List<(string m, Vector3[] p, Vector2[] uv)> f)>();
void Def( string k, GameObject p, Color t, bool solid = true, bool shadow = true, float smooth = 0 ) => batch[k] = (p, t, solid, shadow, smooth, new());
void In( string k, Action build ) { var keep = faces.ToList(); faces.Clear(); build(); batch[k].f.AddRange( faces ); faces.Clear(); faces.AddRange( keep ); }
Color[] accent = { C( .10f, .30f, .52f ), C( .72f, .30f, .06f ), C( .14f, .38f, .22f ) };
Def( "Blockwork", gUnits, C( .92f, .92f, .92f ) ); Def( "Dark cladding", gUnits, C( .20f, .23f, .26f ) ); Def( "Light cladding", gWare, C( .78f, .80f, .80f ) ); Def( "Roof", gUnits, C( .52f, .55f, .57f ) ); Def( "Lining", gUnits, C( .88f, .89f, .88f ), false, false ); Def( "Partitions", gUnits, C( .97f, .97f, .95f ) ); Def( "Floors", gUnits, C( .93f, .93f, .93f ) ); Def( "Steel", gUnits, C( .62f, .65f, .67f ) ); Def( "Dark trim", gUnits, C( .13f, .15f, .17f ) ); Def( "Steel windows", gUnits, C( .15f, .17f, .19f ), false ); Def( "Stone dressings", gUnits, C( .9f, .9f, .9f ) ); Def( "Glazing", gUnits, Color.White, true, false ); Def( "Glow", gUnits, C( 1f, .96f, .88f ), false, false ); Def( "Joints", gUnits, C( .2f, .2f, .2f ), false, false ); Def( "White ware", gUnits, C( .96f, .96f, .95f ), true, true, 40 );
for ( int k = 0; k < 3; k++ ) Def( "Accent " + k, gUnits, accent[k] );
Def( "Arch steel", gWare, C( .16f, .34f, .50f ) );
Def( "Garage white", gGar, C( .90f, .91f, .91f ) ); Def( "Garage red", gGar, C( .62f, .09f, .06f ) ); Def( "Lift yellow", gGar, C( .93f, .66f, .06f ), true, true, 40 ); Def( "Rubber", gGar, C( .07f, .07f, .08f ), true, true, 40 ); Def( "Machine grey", gGar, C( .50f, .52f, .53f ), true, true, 40 ); Def( "Bench tops", gGar, C( .55f, .47f, .38f ) );
Def( "Canopy", gFuel, C( .93f, .93f, .92f ) ); Def( "Fuel green", gFuel, C( .08f, .36f, .24f ), true, true, 40 );
Def( "Asphalt", gYard, Color.White ); Def( "Concrete", gYard, C( .94f, .94f, .93f ) ); Def( "Concrete dark", gYard, C( .80f, .80f, .80f ) ); Def( "Worn asphalt", gYard, C( .50f, .50f, .52f ), false, false ); Def( "Kerbs", gYard, C( .85f, .85f, .83f ) ); Def( "White lines", gYard, C( .86f, .86f, .82f ), false, false ); Def( "Yellow lines", gYard, C( .88f, .64f, .10f ), false, false ); Def( "Fence posts", gYard, C( .55f, .58f, .60f ) ); Def( "Sign board", gYard, C( .13f, .17f, .22f ) ); Def( "Bollards", gYard, C( .93f, .66f, .06f ), true, true, 40 ); Def( "Bollard bands", gYard, C( .06f, .06f, .07f ), false, true, 40 ); Def( "Wear", gYard, Color.White, false, false );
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
	[DRUM] = ("drum_steel:navy drum_plastic drum_steel", 0, 0), [CRATE1] = ("crate_packing:grey crate_slatted:grey crate_packing", 0, 0), [PALLET] = ("pallet_timber:grey pallet_timber", 0, 0), [EXT] = ("extinguisher_wall", .06f, -.8f), ["toolchest"] = ("cabinet_tools cabinet_tools:grey", 0, 0), [CHAIR] = ("chair_office_task:grey chair_stack_ply", 0, 0), [GASB] = ("cylinder_gas:red cylinder_gas:sky", 0, 0),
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
void Slab( string m, float x0, float y0, float x1, float y1, float z, float cell = 12 ) { for ( float x = x0; x < x1 - .01f; x += cell ) for ( float y = y0; y < y1 - .01f; y += cell ) { float X = MathF.Min( x + cell, x1 ), Y = MathF.Min( y + cell, y1 ); Quad( m, new( x, y, z ), new( X, y, z ), new( X, Y, z ), new( x, Y, z ) ); } if ( m == ASPH ) { float o = z - .35f; Quad( m, new( x0, y0, o ), new( x1, y0, o ), new( x1, y0, z ), new( x0, y0, z ) ); Quad( m, new( x1, y0, o ), new( x1, y1, o ), new( x1, y1, z ), new( x1, y0, z ) ); Quad( m, new( x1, y1, o ), new( x0, y1, o ), new( x0, y1, z ), new( x1, y1, z ) ); Quad( m, new( x0, y1, o ), new( x0, y0, o ), new( x0, y0, z ), new( x0, y1, z ) ); } }   // sides down into the ground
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
void HighBay( float x, float y, float z, GameObject parent, float lamp = 0 ) { HangAny( "light_finned light_finned:butter", new( x, y, z + .05f ), .95f, parent ); if ( lamp > 0 ) Lamp( new( x, y, z - 1.4f ), lamp, new Color( 1f, .94f, .84f ) * 3f, parent ); }
int doorCount = 0;
void Hinge( GameObject g, float close ) { var d = g.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = close; d.OpenAwayFromPlayer = false; d.AutoClose = false; doorCount++; }
// Build a moving part from faces authored in place, with its origin at the given point. Tagged so checks can look past doors.
GameObject Moving( string name, Vector3 origin, Color tint, Action build )
{
	var keep = faces.ToList(); faces.Clear(); build(); var k = new GameObject( true, name ); k.Parent = gDoors; var m = Flush( "Leaf", k, true, 0, tint ); faces.AddRange( keep ); m.Static = false; var at = m.GameObject.WorldPosition; k.WorldPosition = origin * U; m.GameObject.WorldPosition = at; k.Tags.Add( "door" ); m.GameObject.Tags.Add( "door" ); return k;
}
// Hinged leaf filling s0..s1 of a wall frame; swings to the inside.
void Leaf( (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float s0, float s1, float d, float h, Color tint, bool glazed, bool startOpen = false )
{
	var dir = Vector3.Cross( -f.n, Vector3.Up ); bool fwd = Vector3.Dot( dir, f.a ) > 0; float w = s1 - s0 - .03f, at = fwd ? s0 + .015f : s1 - .015f; float S( float q ) => at + (fwd ? q : -q); void B( string m, float a, float b, float d0, float d1, float z0, float z1 ) => WB( m, f, MathF.Min( S( a ), S( b ) ), MathF.Max( S( a ), S( b ) ), d + d0, d + d1, z0, z1 );
	var k = Moving( "Door", W( f, at, d, 0 ), tint, () => { if ( glazed ) { B( MP, 0, .11f, -.022f, .022f, .012f, h ); B( MP, w - .11f, w, -.022f, .022f, .012f, h ); B( MP, .11f, w - .11f, -.022f, .022f, h - .12f, h ); B( MP, .11f, w - .11f, -.022f, .022f, .012f, .95f ); B( GLASS, .11f, w - .11f, -.004f, .004f, .95f, h - .12f ); } else { B( MP, 0, w, -.022f, .022f, .012f, h ); B( MP, .12f, w - .12f, -.028f, .028f, .25f, .95f ); B( MP, .12f, w - .12f, -.028f, .028f, 1.1f, h - .15f ); } B( MP, w - .16f, w - .13f, -.07f, .07f, 1.0f, 1.13f ); } );
	if ( startOpen ) { k.WorldRotation = Rotation.FromYaw( 95 ); Hinge( k, -95 ); } else Hinge( k, 95 );
	In( "Dark trim", () => { foreach ( float q in new[] { s0, s1 } ) WB( MP, f, q - .05f, q + .0f + (q == s0 ? 0 : .05f), d - .07f, d + .07f, 0, h + .05f ); WB( MP, f, s0 - .05f, s1 + .05f, d - .07f, d + .07f, h, h + .06f ); } );
}
// Two-stage shutter: the lower half travels the full height, the upper half follows. Press either; they are linked.
void Roller( (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float s0, float s1, float h, bool open, Color tint )
{
	Sandbox.Mapping.Door lower = null; for ( int half = 0; half < 2; half++ )
	{
		float hh = h / 2, z0 = half == 0 ? .01f : hh - .04f, z1 = half == 0 ? hh : h + .06f, d = half == 0 ? -.46f : -.36f, up = half == 0 ? h : hh, lift = open ? up : 0; var k = Moving( half == 0 ? "Shutter lower" : "Shutter upper", W( f, (s0 + s1) / 2, d, z0 + lift ), tint, () =>
		{
			int n = (int)MathF.Round( (z1 - z0) / .2f ); float q = (z1 - z0) / n; foreach ( int sg in new[] { 1, -1 } ) for ( int i = 0; i < n; i++ ) { float[] dz = { 0, q * .2f, q * .8f, q }, dd = { .012f, .03f, .03f, .012f }; for ( int j = 0; j < 3; j++ ) { var v = new[] { W( f, s0 - .06f, d + sg * dd[j], z0 + lift + i * q + dz[j] ), W( f, s1 + .06f, d + sg * dd[j], z0 + lift + i * q + dz[j] ), W( f, s1 + .06f, d + sg * dd[j + 1], z0 + lift + i * q + dz[j + 1] ), W( f, s0 - .06f, d + sg * dd[j + 1], z0 + lift + i * q + dz[j + 1] ) }; if ( Vector3.Dot( Vector3.Cross( v[1] - v[0], v[2] - v[0] ), f.n * sg ) < 0 ) Array.Reverse( v ); Face( MP, v ); } }
			WB( MP, f, s0 - .06f, s1 + .06f, d - .035f, d + .035f, z0 + lift - .005f, z0 + lift + .07f ); if ( half == 0 ) WB( MP, f, (s0 + s1) / 2 - .2f, (s0 + s1) / 2 + .2f, d - .08f, d + .08f, z0 + lift + .8f, z0 + lift + .84f );
		} );
		var door = k.Components.Create<Sandbox.Mapping.Door>(); door.Mode = Sandbox.Mapping.Door.DoorMode.Sliding; door.SlideOffset = Vector3.Up * (open ? -up : up) * U; door.Speed = half == 0 ? 70 : 35; door.AutoClose = false; door.OpenAwayFromPlayer = false; doorCount++; if ( half == 0 ) lower = door; else { door.IsUsable = false; lower.LinkedDoor = door; }
	}
	In( "Concrete", () => WB( CONC, f, s0 - .2f, s1 + .2f, 0, .45f, -.3f, -.006f ) );
	In( "Dark trim", () => { foreach ( int q in new[] { 0, 1 } ) { float a = q == 0 ? s0 - .16f : s1 + .06f; WB( MP, f, a, a + .10f, -.52f, -.28f, 0, h * 1.5f + .1f ); } } ); In( "Bollards", () => { foreach ( float q in new[] { s0, s1 } ) WB( MP, f, q - .09f, q + .09f, .0f, .05f, .02f, 1.2f ); } );
}
void Desk( Vector3 at, float yaw, GameObject p )
{	// each unit has its own tenant and its own furniture
	var r = Rotation.FromYaw( yaw ); var d = Kt( "desk_steel_pedestal desk_timber_clerk desk_steel_pedestal:green desk_open_modern:dark desk_timber_clerk:grey desk_steel_pedestal:sand", at, yaw, p, 40 ); float t = d.Name == "desk_timber_clerk" ? .761f : .741f;
	Kt( "chair_office_task chair_office_task:green chair_stack_ply chair_office_task:red", at + r.Forward * .74f + r.Left * .1f, yaw + 165, p, 25 ); Kt( "monitor_flat monitor_tube monitor_tube:grey laptop", at + r.Left * .22f + Vector3.Up * t, yaw + 8, p, 15, false ); Kt( "desk_papers desk_papers:grey telephone_desk:grey telephone_desk", at - r.Left * .38f + Vector3.Up * t, yaw - 6, p, 15, false );
}

// =====================================================================  SIX TRADE UNITS (x 466..526, a 3 m service bay at the east end)
const float UX0 = 466, UX1 = 529, UY0 = -312, UY1 = -298, ZF = 6.35f, ZB = 5.65f; const int UN = 6; var uf = Frames( UX0, UY0, UX1, UY1 );
float URoof( float d ) => ZF + (ZB - ZF) * d / 14f;   // d = depth from the front
In( "Floors", () => { Slab( FLOOR, UX0, UY0, UX1, UY1, F, 10 ); } );
{
	var f = uf[0]; var hole = new List<(float, float, float, float)>(); for ( int k = 0; k < UN; k++ ) { float s = k * 10; hole.Add( (s + .7f, s + 5.1f, 0, 4f) ); hole.Add( (s + 5.95f, s + 7.05f, 0, 2.2f) ); hole.Add( (s + 7.4f, s + 9.5f, .9f, 2.3f) ); }
	In( "Blockwork", () => { Pierced( CMU, f, 63, -.25f, 0, -.3f, 4.3f, hole.ToArray() ); Pierced( CMU, uf[1], 63, -.25f, 0, -.3f, ZB - .05f, Enumerable.Range( 0, UN ).Select( k => (k * 10 + 3f, k * 10 + 7f, 3.6f, 4.7f) ).ToArray() ); foreach ( int w in new[] { 2, 3 } ) WB( CMU, uf[w], .25f, 13.75f, -.25f, 0, -.3f, ZB - .05f ); } );
	In( "Dark cladding", () => { WB( RIB, f, -.06f, 63.06f, -.12f, .07f, 4.3f, 7.05f ); foreach ( int w in new[] { 2, 3 } ) { var g = uf[w]; Loft( RIB, new[] { W( g, 0, 0, 2.4f ), W( g, 14, 0, 2.4f ), W( g, 14, 0, 6.9f ), W( g, 0, 0, ZB + .1f ) }, new[] { W( g, 0, .06f, 2.4f ), W( g, 14, .06f, 2.4f ), W( g, 14, .06f, 6.9f ), W( g, 0, .06f, ZB + .1f ) } ); } Pierced( RIB, uf[1], 63, 0, .05f, 2.4f, ZB + .05f, Enumerable.Range( 0, UN ).Select( k => (k * 10 + 2.9f, k * 10 + 7.1f, 3.5f, 4.8f) ).ToArray() ); } );
	In( "Dark trim", () => { WB( MP, f, -.15f, 63.15f, -.30f, .16f, 7.05f, 7.15f ); WB( MP, f, 0, 63, .0f, .1f, 4.24f, 4.36f ); foreach ( int w in new[] { 1, 2, 3 } ) WB( MP, uf[w], 0, w == 1 ? 63 : 14, 0, .08f, 2.34f, 2.42f ); WB( MP, uf[1], -.1f, 63.1f, .02f, .22f, ZB - .06f, ZB + .1f ); for ( int k = 0; k <= UN; k++ ) Tube( MP, .05f, 8, W( uf[1], MathF.Min( k * 10 + .2f, 62.8f ), .14f, ZB - .05f ), W( uf[1], MathF.Min( k * 10 + .2f, 62.8f ), .14f, 0 ) ); for ( int i = 0; i < 9; i++ ) Stick( MP, W( f, 60.6f, .06f, 1.2f + i * .2f ), W( f, 62.4f, .06f, 1.2f + i * .2f ), .14f, .03f ); WB( MP, f, 60.5f, 62.5f, .0f, .03f, 1.1f, 3.0f ); } );
	In( "Lining", () => { WB( RIB, f, 0, 63, -.2f, -.13f, 4.3f, 6.3f ); } );
	// party walls up to the roof slope
	for ( int k = 1; k <= UN; k++ ) { float x = k * 10; Vector3[] T( float s ) => new[] { W( f, s, -.25f, 0 ), W( f, s, -13.75f, 0 ), W( f, s, -13.75f, URoof( 13.75f ) - .04f ), W( f, s, -.25f, URoof( .25f ) - .04f ) }; if ( k < UN ) In( "Blockwork", () => Loft( CMU, T( x - .1f ), T( x + .1f ) ) ); else In( "Blockwork", () => { WB( CMU, f, x - .1f, x + .1f, -7.2f, -.25f, 0, 5.3f ); WB( CMU, f, x - .1f, x + .1f, -13.75f, -8.3f, 0, 5.3f ); WB( CMU, f, x - .1f, x + .1f, -8.3f, -7.2f, 2.15f, 5.3f ); WB( CMU, f, x - .1f, x + .1f, -13.75f, -.25f, 5.3f, 5.58f ); } ); }
	for ( int k = 0; k < 7; k++ )
	{
		float a = k * 10, b = k == 6 ? 63 : a + 10; Vector3 V( float s, float d, float dz ) => W( f, s, -d, URoof( d ) + dz ); Vector2[] uv = { new( a / 3.25f, 0 ), new( b / 3.25f, 0 ), new( b / 3.25f, 4.35f ), new( a / 3.25f, 4.35f ) }; In( "Roof", () => Face( RIB, new[] { V( a, .1f, .1f ), V( a, 14.15f, .1f ), V( b, 14.15f, .1f ), V( b, .1f, .1f ) }, new[] { uv[0], uv[3], uv[2], uv[1] } ) ); In( "Lining", () => Face( RIB, new[] { V( a, .1f, .02f ), V( b, .1f, .02f ), V( b, 14.1f, .02f ), V( a, 14.1f, .02f ) }, uv ) ); if ( k == 6 ) continue;
		In( "Steel", () => { foreach ( float s in new[] { a + 3.35f, a + 6.65f } ) IBeam( MP, V( s, .25f, -.24f ), V( s, 13.8f, -.24f ), Vector3.Up, .30f, .15f, .01f, .014f ); foreach ( float d in new[] { 2.2f, 4.6f, 7f, 9.4f, 11.8f } ) Stick( MP, V( a + .1f, d, -.06f ), V( b - .1f, d, -.06f ), .06f, .10f ); } );
		In( "Glow", () => { foreach ( float s in new[] { a + 1.6f, a + 8.2f } ) Face( GLOW, new[] { V( s - .45f, 5f, .012f ), V( s + .45f, 5f, .012f ), V( s + .45f, 11.5f, .012f ), V( s - .45f, 11.5f, .012f ) } ); } ); In( "Canopy", () => { foreach ( float s in new[] { a + 1.6f, a + 8.2f } ) Face( MP, new[] { V( s - .5f, 4.95f, .13f ), V( s - .5f, 11.55f, .13f ), V( s + .5f, 11.55f, .13f ), V( s + .5f, 4.95f, .13f ) } ); } );
	}
	for ( int k = 0; k < UN; k++ )
	{
		float s = k * 10; SteelWindow( f, s + 7.4f, s + 9.5f, .9f, 2.3f, 1.05f, false ); SteelWindow( uf[1], s + 3f, s + 7f, 3.6f, 4.7f, 1.0f, false ); string ac = "Accent " + k % 3; In( ac, () => { WB( MP, f, s + .42f, s + .7f, 0, .22f, 0, 4.24f ); WB( MP, f, s + 5.1f, s + 5.38f, 0, .22f, 0, 4.24f ); WB( MP, f, s + .42f, s + 5.38f, 0, .22f, 4.0f, 4.24f ); WB( MP, f, s + 5.7f, s + 9.75f, 0, 1.15f, 2.62f, 2.76f ); WB( MP, f, s + 5.38f, s + 9.98f, .07f, .10f, 5.0f, 6.2f ); } );
		In( "Dark trim", () => { WB( MP, f, s + 7.3f, s + 9.6f, 0, .1f, .84f, .9f ); foreach ( float q in new[] { s + 5.8f, s + 9.65f } ) Stick( MP, W( f, q, .02f, 3.4f ), W( f, q, 1.1f, 2.76f ), .03f, .03f ); } ); In( "Concrete", () => WB( CONC, f, s + 5.6f, s + 9.8f, 0, 1.3f, -.3f, -.012f ) );
	}
}

// =====================================================================  ARCH-ROOFED WAREHOUSE (24 x 30 m)
const float AX0 = 541, AX1 = 565, AY0 = -303, AY1 = -273, AE = 7.3f, AR = 2.7f; var af = Frames( AX0, AY0, AX1, AY1 ); float Arc( float x ) { float q = (x - 553) / 12f; return AE + AR * (1 - q * q); }
{
	var hN = new (float, float, float, float)[] { (9.4f, 14.6f, 0, 4.6f), (2f, 3.1f, 0, 2.2f), (3.6f, 8f, 5.1f, 6.7f), (16f, 20.4f, 5.1f, 6.7f) }; var hW = new (float, float, float, float)[] { (12f, 17.2f, 0, 4.6f), (2f, 7f, 5.1f, 6.7f), (23f, 28f, 5.1f, 6.7f) }; var hE = new (float, float, float, float)[] { (2f, 7f, 5.1f, 6.7f), (9f, 14f, 5.1f, 6.7f), (16f, 21f, 5.1f, 6.7f), (23f, 28f, 5.1f, 6.7f) }; var hS = new (float, float, float, float)[] { (3.6f, 8f, 5.1f, 6.7f), (16f, 20.4f, 5.1f, 6.7f) }; var all4 = new[] { hN, hS, hE, hW };
	In( "Floors", () => Slab( FLOOR, AX0, AY0, AX1, AY1, F, 8 ) );
	for ( int w = 0; w < 4; w++ )
	{
		var f = af[w]; float L = w < 2 ? 24 : 30; var h = all4[w]; In( "Blockwork", () => Pierced( CMU, f, L, -.22f, .04f, -.3f, 1.4f, h.Where( q => q.Item3 < 1 ).Select( q => (q.Item1, q.Item2, 0f, 1.4f) ).ToArray() ) ); In( "Light cladding", () => Pierced( RIB, f, L, -.14f, 0, 1.4f, AE + .02f, h.Where( q => q.Item4 > 1.4f ).Select( q => (q.Item1, q.Item2, MathF.Max( 1.4f, q.Item3 ), q.Item4) ).ToArray() ) );
		foreach ( var q in h.Where( q => q.Item3 > 3 ) ) SteelWindow( f, q.Item1, q.Item2, q.Item3, q.Item4, 1.1f, false ); In( "Arch steel", () => { WB( MP, f, 0, L, 0, .06f, 4.78f, 4.98f ); foreach ( float s in new[] { 0, L } ) WB( MP, f, s - .1f, s + .1f, -.02f, .08f, 1.4f, AE ); foreach ( var q in h.Where( q => q.Item3 < 1 && q.Item2 - q.Item1 > 2 ) ) { WB( MP, f, q.Item1 - .25f, q.Item1, -.26f, .16f, 0, 4.78f ); WB( MP, f, q.Item2, q.Item2 + .25f, -.26f, .16f, 0, 4.78f ); WB( MP, f, q.Item1 - .25f, q.Item2 + .25f, -.26f, .16f, 4.6f, 4.85f ); } } ); In( "Dark trim", () => Pierced( MP, f, L, .04f, .09f, 1.36f, 1.46f, h.Where( q => q.Item3 < 1 ).Select( q => (q.Item1 - .25f, q.Item2 + .25f, 1.36f, 1.46f) ).ToArray() ) );
	}
	foreach ( float y in new[] { AY0, AY1 } ) { Vector3[] T( float yy ) => Enumerable.Range( 0, 13 ).Select( i => new Vector3( AX0 + i * 2, yy, F + Arc( AX0 + i * 2 ) ) ).ToArray(); float o = y == AY1 ? -.14f : .14f; In( "Light cladding", () => Loft( RIB, T( y ), T( y + o ) ) ); }
	for ( int i = 0; i < 16; i++ ) { float x0 = AX0 - .25f + i * 24.5f / 16, x1 = x0 + 24.5f / 16; for ( int j = 0; j < 3; j++ ) { float y0 = AY0 - .3f + j * 10.2f, y1 = y0 + 10.2f; Vector3 V( float x, float y, float dz ) => new( x, y, F + Arc( x ) + dz ); Vector2 T( float x, float y ) => new( y / 3.25f, x / 3.25f ); In( "Roof", () => Face( RIB, new[] { V( x0, y0, .14f ), V( x1, y0, .14f ), V( x1, y1, .14f ), V( x0, y1, .14f ) }, new[] { T( x0, y0 ), T( x1, y0 ), T( x1, y1 ), T( x0, y1 ) } ) ); In( "Lining", () => Face( RIB, new[] { V( x0, y1, .06f ), V( x1, y1, .06f ), V( x1, y0, .06f ), V( x0, y0, .06f ) }, new[] { T( x0, y1 ), T( x1, y1 ), T( x1, y0 ), T( x0, y0 ) } ) ); if ( i == 0 ) In( "Roof", () => Quad( RIB, V( x0, y1, .06f ), V( x0, y0, .06f ), V( x0, y0, .14f ), V( x0, y1, .14f ) ) ); if ( i == 15 ) In( "Roof", () => Quad( RIB, V( x1, y0, .06f ), V( x1, y1, .06f ), V( x1, y1, .14f ), V( x1, y0, .14f ) ) ); } In( "Dark trim", () => { foreach ( float y in new[] { AY0 - .31f, AY1 + .31f } ) Stick( MP, new( x0, y, F + Arc( x0 ) + .06f ), new( x1, y, F + Arc( x1 ) + .06f ), .06f, .3f ); } ); }
	for ( int j = 0; j < 6; j++ ) { float y = AY0 + .45f + j * 5.82f; In( "Arch steel", () => { foreach ( float x in new[] { AX0 + .4f, AX1 - .4f } ) { IBeam( MP, new( x, y, F ), new( x, y, F + Arc( x ) - .1f ), Vector3.Forward, .36f, .20f ); Box( MP, new( x - .25f, y - .18f, F ), new( x + .25f, y + .18f, F + .03f ) ); } for ( int i = 0; i < 12; i++ ) { float a = AX0 + .4f + i * 23.2f / 12, b = a + 23.2f / 12; Stick( MP, new( a, y, F + Arc( a ) - .12f ), new( b, y, F + Arc( b ) - .12f ), .16f, .22f ); if ( i % 2 == 0 && i > 0 ) Stick( MP, new( a, y, F + AE + .02f ), new( a, y, F + Arc( a ) - .15f ), .04f, .04f ); } Tube( MP, .035f, 8, new( AX0 + .4f, y, F + AE ), new( AX1 - .4f, y, F + AE ) ); } ); }
	In( "Steel", () => { for ( int i = 1; i < 12; i++ ) { float x = AX0 + i * 2; Stick( MP, new( x, AY0 + .1f, F + Arc( x ) - .02f ), new( x, AY1 - .1f, F + Arc( x ) - .02f ), .06f, .12f ); } } ); In( "Joints", () => { for ( int i = 1; i < 4; i++ ) Slab( MP, AX0 + i * 6 - .006f, AY0 + .2f, AX0 + i * 6 + .006f, AY1 - .2f, F + .004f, 40 ); for ( int i = 1; i < 5; i++ ) Slab( MP, AX0 + .2f, AY0 + i * 6 - .006f, AX1 - .2f, AY0 + i * 6 + .006f, F + .004f, 40 ); } );
	In( "Concrete", () => WB( CONC, af[0], 1.5f, 3.6f, 0.04f, 1.4f, -.3f, -.012f ) );
}

// =====================================================================  REPAIR GARAGE (18 x 14 m, opens to the south forecourt)
const float RX0 = 489, RX1 = 507, RY0 = -211, RY1 = -197, RH = 5.8f; var rf = Frames( RX0, RY0, RX1, RY1 );
{
	var f = rf[1]; var h = new (float, float, float, float)[] { (1f, 5.2f, 0, 3.8f), (6f, 10.2f, 0, 3.8f), (11.3f, 12.4f, 0, 2.2f), (12.9f, 17.3f, .6f, 2.7f) }; In( "Floors", () => Slab( FLOOR, RX0, RY0, RX1, RY1, F, 9 ) );
	In( "Garage white", () => { Pierced( CMU, f, 18, -.25f, 0, -.3f, 4.2f, h ); Pierced( CMU, rf[0], 18, -.25f, 0, -.3f, RH + .5f, (2f, 6f, 3.4f, 4.6f), (8f, 12f, 3.4f, 4.6f) ); WB( CMU, rf[2], .25f, 13.75f, -.25f, 0, -.3f, RH + .5f ); Pierced( CMU, rf[3], 13.75f, -.25f, 0, -.3f, RH + .5f, (3f, 5f, 3.4f, 4.6f), (8f, 10f, 3.4f, 4.6f) ); WB( RIB, f, 0, 18, -.2f, .05f, 4.2f, RH + .5f ); } );
	SteelWindow( rf[0], 2, 6, 3.4f, 4.6f, 1f, false ); SteelWindow( rf[0], 8, 12, 3.4f, 4.6f, 1f, false ); SteelWindow( rf[3], 3, 5, 3.4f, 4.6f, 1f, false ); SteelWindow( rf[3], 8, 10, 3.4f, 4.6f, 1f, false ); SteelWindow( f, 12.9f, 17.3f, .6f, 2.7f, 1.1f, false );
	In( "Garage red", () => { WB( MP, f, -.1f, 18.1f, .05f, .24f, 4.15f, 4.55f ); foreach ( int w in new[] { 2, 3 } ) WB( MP, rf[w], 0, 14, 0, .05f, 4.15f, 4.55f ); WB( MP, f, 11f, 17.6f, 0, 1.3f, 2.95f, 3.1f ); foreach ( float s in new[] { 1f, 5.2f, 6f, 10.2f } ) WB( MP, f, s - .1f, s + .1f, 0, .06f, 1.2f, 4.15f ); } ); In( "Dark trim", () => { for ( int w = 0; w < 4; w++ ) WB( MP, rf[w], -.06f, (w < 2 ? 18 : 14) + .06f, -.32f, .08f, RH + .5f, RH + .6f ); } );
	In( "Roof", () => Slab( CONC, RX0 + .2f, RY0 + .2f, RX1 - .2f, RY1 - .2f, F + RH + .14f, 6 ) ); In( "Lining", () => { for ( int i = 0; i < 3; i++ ) Quad( RIB, new( RX0 + i * 6, RY1, F + RH ), new( RX0 + i * 6 + 6, RY1, F + RH ), new( RX0 + i * 6 + 6, RY0, F + RH ), new( RX0 + i * 6, RY0, F + RH ) ); } ); In( "Steel", () => { for ( int i = 1; i < 4; i++ ) IBeam( MP, new( RX0 + .2f, RY0 + i * 3.6f, F + RH - .14f ), new( RX1 - .2f, RY0 + i * 3.6f, F + RH - .14f ), Vector3.Up, .28f, .15f ); } );
	In( "Concrete", () => WB( CONC, f, 11, 17.6f, 0, 1.5f, -.3f, -.012f ) );
}

// =====================================================================  FILLING POINT
{
	In( "Canopy", () => { Cham( MP, 466.5f, -226.6f, F + 5.0f, 481.5f, -215.4f, F + 5.75f, .08f ); foreach ( float x in new[] { 470f, 478f } ) { Box( MP, new( x - .16f, -221.16f, F - .3f ), new( x + .16f, -220.84f, F + 5.05f ) ); } } ); In( "Fuel green", () => { Box( MP, new( 466.44f, -226.66f, F + 5.2f ), new( 481.56f, -215.34f, F + 5.42f ) ); } );
	In( "Kerbs", () => { foreach ( float x in new[] { 470f, 478f } ) Cham( ROUGH, x - .65f, -223.6f, G - .1f, x + .65f, -218.4f, G + .17f, .05f ); } );
	foreach ( float x in new[] { 470f, 478f } ) foreach ( float y in new[] { -222.4f, -219.6f } ) KitPut( "pump_fuel", new( x, y, G + .17f ), 90, gFuel, "navy" );
	foreach ( float x in new[] { 470f, 478f } ) foreach ( float y in new[] { -224.1f, -217.9f } ) Bollard( new( x, y, G - .05f ) );
	foreach ( float x in new[] { 468.2f, 474f, 479.8f } ) foreach ( float y in new[] { -223.5f, -218.5f } ) KitPut( "light_panel", new( x, y, F + 5f ), 0, gFuel, null, 1, null, false );
	// tank farm covers and vent pipes behind
	In( "Concrete dark", () => Slab( CONC, 464, -213.6f, 482, -208.4f, G + .012f, 9 ) ); In( "Dark trim", () => { foreach ( float x in new[] { 467f, 473f, 479f } ) Tube( MP, .45f, 18, new( x, -211, G - .1f ), new( x, -211, G + .03f ) ); } ); In( "Steel", () => { foreach ( float x in new[] { 482.6f, 482.9f, 483.2f } ) { Tube( MP, .03f, 8, new( x, -209, G ), new( x, -209, G + 3.6f ) ); Tube( MP, .05f, 8, new( x, -209, G + 3.6f ), new( x, -209, G + 3.7f ) ); } } );
}

// =====================================================================  GROUND, ROADS IN, PARKING
In( "Asphalt", () =>
{
	Slab( ASPH, 461, -297.9f, 568.5f, -248, G ); Slab( ASPH, 529.1f, -312.5f, 540.9f, -297.9f, G ); Slab( ASPH, 540.9f, -306, 568.5f, -297.9f, G ); foreach ( var (a, b) in new[] { (468f, 478f), (527f, 537f) } ) Slab( ASPH, a, -248, b, -239.55f, G );                            // south court and its two ways in
	Slab( ASPH, 461, -227.6f, 511, -211.05f, G ); foreach ( var (a, b) in new[] { (463f, 472f), (499f, 509f) } ) Slab( ASPH, a, -230.45f, b, -227.6f, G );                                                                                                       // garage forecourt
	Slab( ASPH, 559.7f, -246, 569, -224.5f, G );                                                                                                                                                                                                                // turning head at the road end
} );
void Bays( float x0, float y0, float x1, float y1, int nx, int ny ) { float dx = (x1 - x0) / nx, dy = (y1 - y0) / ny; for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) In( rnd.Next( 3 ) == 0 ? "Concrete dark" : "Concrete", () => Slab( CONC, x0 + i * dx, y0 + j * dy, x0 + (i + 1) * dx, y0 + (j + 1) * dy, G + .008f, 40 ) ); In( "Joints", () => { for ( int i = 0; i <= nx; i++ ) Slab( MP, x0 + i * dx - .02f, y0, x0 + i * dx + .02f, y1, G + .0115f, 80 ); for ( int j = 0; j <= ny; j++ ) Slab( MP, x0, y0 + j * dy - .02f, x1, y0 + j * dy + .02f, G + .0115f, 120 ); } ); }
Bays( 466, -297.95f, 529, -289.5f, 12, 2 ); Bays( 546, -272.9f, 560, -264f, 3, 2 ); Bays( 532.5f, -295, 540.9f, -283, 2, 3 ); Bays( 489, -218, 507, -211.05f, 4, 2 ); Bays( 464.5f, -227.4f, 483.5f, -214f, 4, 3 );
In( "Worn asphalt", () => { Slab( WORN, 480, -283, 520, -274, G + .006f ); Slab( WORN, 539, -262, 566, -250, G + .006f ); } );
void Kb( float ax, float ay, float bx, float by ) => In( "Kerbs", () => { bool h = bx - ax > by - ay; Box( ROUGH, new( ax - (h ? 0 : .075f), ay - (h ? .075f : 0), G - .35f ), new( bx + (h ? 0 : .075f), by + (h ? .075f : 0), G + .11f ) ); } );
foreach ( var (a, b) in new[] { (461f, 468f), (478f, 527f), (537f, 568.5f) } ) Kb( a, -248, b, -248 ); foreach ( float x in new[] { 468f, 478f, 527f, 537f } ) Kb( x, -248, x, -239.8f ); Kb( 461, -297.9f, 461, -248 ); Kb( 568.5f, -306, 568.5f, -248 ); foreach ( var (a, b) in new[] { (461f, 463f), (472f, 499f), (509f, 511f) } ) Kb( a, -227.6f, b, -227.6f ); foreach ( float x in new[] { 463f, 472f, 499f, 509f } ) Kb( x, -230.2f, x, -227.6f ); Kb( 461, -227.6f, 461, -208 ); Kb( 511, -227.6f, 511, -211 );
void Mark( string g, float ax, float ay, float bx, float by, float w = .1f ) => In( g, () => { var a = new Vector3( ax, ay, G + .016f ); var b = new Vector3( bx, by, G + .016f ); var d = (b - a).Normal; var n = new Vector3( -d.y, d.x, 0 ) * w / 2; Quad( MP, a - n, b - n, b + n, a + n ); } );
for ( int k = 0; k <= 17; k++ ) Mark( "White lines", 480 + k * 2.65f, -248.2f, 480 + k * 2.65f, -253.2f ); Mark( "White lines", 480, -253.2f, 480 + 17 * 2.65f, -253.2f );
for ( int k = 0; k < UN; k++ ) { float a = UX0 + k * 10 + .7f, b = a + 4.4f; foreach ( float x in new[] { a, b } ) Mark( "Yellow lines", x, -297.6f, x, -291f, .12f ); Mark( "Yellow lines", a, -291f, b, -291f, .12f ); }
foreach ( float y in new[] { -266f, -285.5f } ) for ( float x = 482; x < 526; x += 5 ) if ( y > -270 ) Mark( "White lines", x, y, x + 2.4f, y, .12f );
for ( float y = -244; y < -226; y += 2.2f ) Bollard( new( 568.4f, y, G - .05f ) );

// =====================================================================  FENCED PLAYER YARD (x 516..565.6, y -228.9..-196.4)
const float P2 = 3.2512f; float fx0 = 516, fy1 = -196.4f, fx1 = fx0 + 15 * P2, fy0 = fy1 - 10 * P2;
void Fence( float ax, float ay, float bx, float by, float yaw, int skip0 = -1, int skip1 = -1 ) { bool h = bx - ax > by - ay; float L = h ? bx - ax : by - ay; int n = (int)MathF.Round( L / P2 ); for ( int k = 0; k <= n; k++ ) { float x = ax + (h ? k * P2 : 0), y = ay + (h ? 0 : k * P2); if ( k <= skip0 || k > skip1 || skip0 < 0 ) In( "Fence posts", () => Box( MP, new( x - .045f, y - .045f, G - .4f ), new( x + .045f, y + .045f, G + 2.32f ) ) ); if ( k < n && !(skip0 >= 0 && k >= skip0 && k <= skip1) ) Put( "metal_fence_panel", new( x + (h ? P2 / 2 : 0), y + (h ? 0 : P2 / 2), G - .1f ), yaw, gYard ); } }
Fence( fx0, fy0, fx1, fy0, 0, 2, 4 ); Fence( fx0, fy1, fx1, fy1, 180 ); Fence( fx0, fy0, fx0, fy1, -90 ); Fence( fx1, fy0, fx1, fy1, 90 );
In( "Asphalt", () => { Slab( ASPH, fx0 + .1f, fy0 - .0f, fx1 - .1f, fy1 - .1f, G ); Slab( ASPH, fx0 + 2 * P2 - .5f, -230.45f, fx0 + 5 * P2 + .5f, fy0, G ); } ); Bays( fx0 + 3, fy0 + 4.5f, fx1 - 3, fy1 - 2.5f, 8, 5 );
{   // working sliding gate, 9.6 m, parked open to the east
	float a = fx0 + 2 * P2 + .06f, L = 3 * P2 - .12f, y = fy0 + .22f; var k = Moving( "Yard gate", new( a + L * 1.5f, y, G + .1f ), C( .18f, .22f, .26f ), () => { float x0 = a + L; foreach ( float z in new[] { .16f, 2.1f } ) Box( MP, new( x0, y - .04f, G + z - .05f ), new( x0 + L, y + .04f, G + z + .05f ) ); for ( float x = x0 + .1f; x < x0 + L; x += .2f ) Box( MP, new( x - .015f, y - .015f, G + .16f ), new( x + .015f, y + .015f, G + 2.25f ) ); foreach ( float x in new[] { x0 + .04f, x0 + L / 2, x0 + L - .04f } ) Box( MP, new( x - .04f, y - .04f, G + .1f ), new( x + .04f, y + .04f, G + 2.15f ) ); } );
	var d = k.Components.Create<Sandbox.Mapping.Door>(); d.Mode = Sandbox.Mapping.Door.DoorMode.Sliding; d.SlideOffset = new Vector3( -L, 0, 0 ) * U; d.Speed = 90; d.AutoClose = false; d.OpenAwayFromPlayer = false; doorCount++;
	In( "Dark trim", () => Box( MP, new( a, y - .04f, G - .05f ), new( a + 2 * L, y + .04f, G + .014f ) ) );
}

// =====================================================================  UNIT FIT-OUT: office, toilet, services, doors
(Vector3 o, Vector3 a, Vector3 n, float yaw) Side( (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float s, bool east ) => (W( f, s, 0, 0 ), -f.n, east ? f.a : -f.a, 0);   // cross wall: its s runs inward from the front
(Vector3 o, Vector3 a, Vector3 n, float yaw) Cross( (Vector3 o, Vector3 a, Vector3 n, float yaw) f, float depth, bool inward ) => (W( f, 0, -depth, 0 ), f.a, inward ? -f.n : f.n, 0);
void Basin( Vector3 at, float yaw ) => KitPut( "basin_pedestal", at + Rotation.FromYaw( yaw ).Left * .18f, yaw, gUnits );
void Toilet( Vector3 at, float yaw ) => KitPut( "toilet_close", at + Rotation.FromYaw( yaw ).Left * .42f, yaw, gUnits );
float YawIn( Vector3 n ) => MathF.Atan2( n.y, n.x ) * 180 / MathF.PI;
bool[] rolled = { true, false, true, true, false, true };
for ( int k = 0; k < UN; k++ )
{
	var f = uf[0]; float s = k * 10; var tint = accent[k % 3]; Roller( f, s + .7f, s + 5.1f, 4f, rolled[k], C( .60f, .63f, .65f ) ); Leaf( f, s + 5.95f, s + 7.05f, -.12f, 2.2f, tint, true );
	var back = Cross( f, 3.55f, true ); var side = Side( f, s + 5.5f, false ); var wcSide = Side( f, s + 7.95f, false ); var wcBack = Cross( f, 5.55f, true );
	In( "Partitions", () => { Pierced( PLASTER, side, 3.6f, -.05f, .05f, 0, 2.7f ); Pierced( PLASTER, (back.o + f.a * (s + 5.45f), back.a, back.n, 0), k == UN - 1 ? 4.45f : 4.45f, -.05f, .05f, 0, 2.7f, (.75f, 1.8f, 0, 2.15f) ); Pierced( PLASTER, (wcSide.o - f.n * 3.6f, wcSide.a, wcSide.n, 0), 2.0f, -.05f, .05f, 0, 2.7f, (.45f, 1.5f, 0, 2.15f) ); WB( PLASTER, wcBack, s + 7.9f, s + 9.9f, -.05f, .05f, 0, 2.7f ); } );
	In( "Lining", () => { var c0 = W( f, s + 5.55f, -.25f, 2.55f ); var c1 = W( f, s + 9.9f, -3.5f, 2.55f ); Quad( PLASTER, new( c0.x, c0.y, c0.z ), new( c1.x, c0.y, c0.z ), new( c1.x, c1.y, c0.z ), new( c0.x, c1.y, c0.z ) ); var d0 = W( f, s + 8f, -3.6f, 2.55f ); var d1 = W( f, s + 9.9f, -5.5f, 2.55f ); Quad( PLASTER, new( d0.x, d0.y, d0.z ), new( d1.x, d0.y, d0.z ), new( d1.x, d1.y, d0.z ), new( d0.x, d1.y, d0.z ) ); } ); KitPut( "light_panel", W( f, s + 7.7f, -1.9f, 2.55f ), 0, gUnits, null, 1, null, false ); KitPut( "light_flush", W( f, s + 8.95f, -4.6f, 2.55f ), 0, gUnits, null, 1, null, false );
	In( "Bench tops", () => { WB( WOOD, f, s + 5.4f, s + 9.9f, -3.62f, -.25f, 2.6f, 2.74f ); WB( WOOD, f, s + 7.88f, s + 9.9f, -5.62f, -3.62f, 2.6f, 2.74f ); } );
	Leaf( (back.o + f.a * (s + 5.45f), back.a, back.n, 0), .75f, 1.8f, 0, 2.15f, C( .72f, .74f, .75f ), false ); Leaf( (wcSide.o - f.n * 3.6f, wcSide.a, wcSide.n, 0), .45f, 1.5f, 0, 2.15f, C( .72f, .74f, .75f ), false );
	Basin( W( f, s + 8.35f, -5.25f, 0 ), 180 ); Toilet( W( f, s + 9.35f, -5.05f, 0 ), 180 ); Desk( W( f, s + 9.35f, -1.6f, .004f ), 180, gUnits );
	Put( "electricalindustrialpanel2", W( f, s + .1f + (k == 0 ? .15f : 0), -6.2f, 1.5f ), 0, gUnits ); In( "Steel", () => Tube( MP, .02f, 6, W( f, s + .16f + (k == 0 ? .15f : 0), -6.2f, 1.9f ), W( f, s + .16f + (k == 0 ? .15f : 0), -6.2f, 5.6f ) ) ); Sub( EXT, W( f, s + 5.75f, -3.8f, .8f ), -90, gUnits );
	HighBay( W( f, s + 5f, -9, 0 ).x, W( f, 0, -9, 0 ).y, F + URoof( 9 ) - .08f, gUnits ); Lamp( W( f, s + 5f, -8.0f, 4.2f ), 9.5f, new Color( 1f, .95f, .86f ) * 2.2f, gUnits );
	var wall = W( f, s + (k == 0 ? .28f : .12f), -9.6f, 0 ); var far = W( f, s + 3.2f, -13.7f, 0 ); if ( k != UN - 1 ) switch ( k % 3 )
	{
		case 0: Kt( "rack_workshop rack_workshop:grey", wall, YawIn( f.a ), gUnits ); Kt( "workbench_tools", far + f.n * .38f, YawIn( f.n ), gUnits ); break;
		case 1: Kt( "cabinet_steel_doors:green cabinet_steel_doors", wall, YawIn( f.a ), gUnits ); Kt( "sack_truck trolley_platform:red", far + f.n * .8f, YawIn( f.n ) + 25, gUnits ); break;
		default: Kt( "workbench_vice:grey", wall + f.a * .40f, YawIn( f.a ), gUnits ); Kt( "crate_packing crate_slatted", far + f.n * .6f, YawIn( f.n ) + 8, gUnits ); break;
	}
	In( "Sign board", () => WB( MP, f, s + .5f, s + 1.9f, .07f, .11f, 4.95f, 6.25f ) ); Text( $"{k + 1}", W( f, s + 1.2f, .125f, 5.6f ), 90, 1.0f, C( .95f, .95f, .93f ), gUnits );
}
// the secret: a service bay that is not one. Unit 6's tool board slides aside on a rail.
{
	var f = uf[0]; float x = 60; var pw = Side( f, x - .1f, false ); var k = Moving( "Tool board", W( pw, 7.75f, .06f, 0 ), C( .42f, .40f, .37f ), () =>
	{
		WB( WOOD, pw, 7.05f, 8.45f, .02f, .07f, .03f, 2.3f ); foreach ( float z in new[] { .5f, 1.1f, 1.7f } ) WB( MP, pw, 7.12f, 8.38f, .07f, .26f, z, z + .03f );
		foreach ( var (s, z, w, h) in new[] { (7.2f, .53f, .3f, .24f), (7.6f, .53f, .22f, .32f), (7.95f, .53f, .36f, .2f), (7.18f, 1.13f, .4f, .18f), (7.7f, 1.13f, .25f, .28f), (8.05f, 1.13f, .22f, .22f), (7.25f, 1.73f, .3f, .16f), (7.8f, 1.73f, .45f, .22f) } ) WB( MP, pw, s, s + w, .09f, .24f, z, z + h );
	} ); var d = k.Components.Create<Sandbox.Mapping.Door>(); d.Mode = Sandbox.Mapping.Door.DoorMode.Sliding; d.SlideOffset = -f.n * 1.45f * U; d.Speed = 45; d.AutoClose = false; d.OpenAwayFromPlayer = false; doorCount++;
	In( "Steel", () => WB( MP, pw, 7.0f, 10.0f, .02f, .05f, 2.31f, 2.34f ) ); In( "Dark trim", () => { Slab( MP, W( f, x - .4f, 0, 0 ).x, W( f, 0, -9.7f, 0 ).y, W( f, x - .36f, 0, 0 ).x, W( f, 0, -7.4f, 0 ).y, F + .005f, 6 ); } );   // rail, and the scrape it leaves on the floor
	In( "Bench tops", () => { WB( WOOD, f, 60.25f, 60.95f, -13.6f, -9.6f, .86f, .92f ); } ); In( "Steel", () => { foreach ( float q in new[] { -13.5f, -11.6f, -9.7f } ) foreach ( float a in new[] { 60.3f, 60.9f } ) WB( MP, f, a - .03f, a + .03f, q - .03f, q + .03f, 0, .86f ); } );
	In( "Lift yellow", () => { for ( int i = 0; i < 9; i++ ) { float q = -13.3f + i % 5 * .3f; WB( MP, f, 60.42f, 60.62f, q, q + .12f, .92f + i / 5 * .045f, .963f + i / 5 * .045f ); } } );   // a stack of cast bars that the foundry never missed
	In( "Rubber", () => { WB( MP, f, 60.35f, 60.75f, -10.9f, -10.5f, .92f, 1.2f ); Tube( MP, .008f, 6, W( f, 60.5f, -10.6f, 1.2f ), W( f, 60.5f, -10.6f, 1.75f ) ); } ); Sub( CRATE1, W( f, 62.1f, -12.9f, 0 ), 8, gUnits ); Sub( CHAIR, W( f, 61.5f, -11.2f, 0 ), 200, gUnits ); Sub( DRUM, W( f, 62.3f, -2.0f, 0 ), 0, gUnits );
	In( "Accent 1", () => { for ( int r = 0; r < 3; r++ ) WB( MP, f, 62.70f, 62.74f, -9.4f + r * 1.1f, -8.6f + r * 1.1f, 1.3f, 1.85f ); } ); Lamp( W( f, 61.6f, -9.5f, 2.6f ), 6, new Color( 1f, .55f, .30f ) * 1.6f, gUnits ); In( "Glow", () => Quad( GLOW, W( f, 61.5f, -9.4f, 2.7f ), W( f, 61.7f, -9.4f, 2.7f ), W( f, 61.7f, -9.6f, 2.7f ), W( f, 61.5f, -9.6f, 2.7f ) ) ); In( "Lining", () => { var a = W( f, 60.1f, -.25f, 2.75f ); var b = W( f, 62.75f, -13.75f, 2.75f ); Quad( RIB, new( a.x, a.y, a.z ), new( b.x, a.y, a.z ), new( b.x, b.y, a.z ), new( a.x, b.y, a.z ) ); } );
}

// =====================================================================  WAREHOUSE DOORS AND LIGHTS
Roller( af[0], 9.4f, 14.6f, 4.6f, true, C( .30f, .42f, .52f ) ); Roller( af[3], 12f, 17.2f, 4.6f, false, C( .30f, .42f, .52f ) ); Leaf( af[0], 2f, 3.1f, -.1f, 2.2f, C( .16f, .34f, .50f ), true );
foreach ( float y in new[] { -297.2f, -285.5f, -276.5f } ) foreach ( float x in new[] { 547f, 559f } ) { HighBay( x, y, F + Arc( x ) - .25f, gWare ); if ( y != -285.5f ) Lamp( new( x, y, F + 6.6f ), 15, new Color( 1f, .95f, .86f ) * 2.4f, gWare ); }
Put( "electricalindustrialpanel2", W( af[0], 4.4f, -.24f, 1.5f ), -90, gWare ); Sub( EXT, W( af[0], 3.7f, -.3f, .8f ), -90, gWare ); In( "Sign board", () => WB( MP, af[0], 5.6f, 18.4f, .02f, .10f, 7.35f, 8.65f ) ); foreach ( var (x, y, id, w) in new[] { (562.6f, -300.6f, "crate_packing", 0f), (561.4f, -300.9f, "crate_packing:grey", 8f), (562.7f, -299.2f, "cable_drum", 90f), (543.3f, -301.2f, "trolley_platform", 80f) } ) Kt( id, new( x, y, F ), w, gWare ); Text( "WORKS EAST STORAGE", W( af[0], 12, .115f, 7.98f ), 90, .95f, C( .95f, .95f, .93f ), gWare );

// =====================================================================  GARAGE FIT-OUT
{
	var f = rf[1]; Roller( f, 1, 5.2f, 3.8f, true, C( .86f, .87f, .87f ) ); Roller( f, 6, 10.2f, 3.8f, true, C( .86f, .87f, .87f ) ); Leaf( f, 11.3f, 12.4f, -.12f, 2.2f, C( .62f, .09f, .06f ), true );
	var rs = Side( f, 10.9f, false ); var rb = Cross( f, 5.05f, true ); In( "Partitions", () => { Pierced( PLASTER, rs, 5.1f, -.05f, .05f, 0, 2.95f, (2f, 4f, 1f, 2.2f) ); Pierced( PLASTER, (rb.o + f.a * 10.85f, rb.a, rb.n, 0), 6.9f, -.05f, .05f, 0, 2.95f, (.6f, 1.65f, 0, 2.15f) ); } ); In( "Glazing", () => Pane( W( rs, 2, 0, 1 ), W( rs, 4, 0, 1 ), W( rs, 4, 0, 2.2f ), W( rs, 2, 0, 2.2f ) ) ); In( "Lining", () => { var a = W( f, 10.95f, -.25f, 2.8f ); var b = W( f, 17.75f, -5f, 2.8f ); Quad( PLASTER, new( a.x, b.y, a.z ), new( b.x, b.y, a.z ), new( b.x, a.y, a.z ), new( a.x, a.y, a.z ) ); } ); In( "Bench tops", () => WB( WOOD, f, 10.8f, 17.75f, -5.12f, -.25f, 2.86f, 2.99f ) ); Leaf( (rb.o + f.a * 10.85f, rb.a, rb.n, 0), .6f, 1.65f, 0, 2.15f, C( .72f, .74f, .75f ), false );
	Desk( W( f, 15.6f, -2.9f, .004f ), -90, gGar ); In( "Garage red", () => { WB( MP, f, 13.2f, 17.2f, -4.0f, -3.45f, 0, 1.02f ); } ); In( "Bench tops", () => WB( WOOD, f, 13.1f, 17.3f, -4.1f, -3.35f, 1.02f, 1.07f ) ); KitPut( "light_panel", W( f, 14.2f, -2.2f, 2.8f ), 0, gGar, null, 1, null, false ); Kt( "cash_register:grey", W( f, 14.2f, -3.7f, 1.07f ), YawIn( -f.n ), gGar );
	// two-post lift with a car up, second bay left clear
	KitPut( "lift_two_post", W( f, 3.1f, -7f, 0 ), 90, gGar, "butter" );
	KitPut( "car_saloon", W( f, 3.1f, -7f, 1.64f ), 180, gGar, "stone", 1, null, false ); { var go = new GameObject( true, "Lifted car collision" ); go.Parent = gGar; go.WorldPosition = W( f, 3.1f, -7f, 2.45f ) * U; go.Tags.Add( "world" ); var b = go.Components.Create<BoxCollider>(); b.Scale = new Vector3( 1.7f, 4.7f, 1.25f ) * U; b.Static = true; }
	foreach ( var (q, id) in new[] { (4.1f, "workbench_vice"), (6.1f, "workbench_tools:red"), (8.1f, "workbench_vice:pale"), (9.9f, "cabinet_tools:navy") } ) Kt( id, W( f, q, id.StartsWith( "cab" ) ? -13.45f : -13.33f, 0 ), YawIn( f.n ), gGar );
	foreach ( var (s, d) in new[] { (16.9f, 13.0f), (16.1f, 13.1f), (17.0f, 12.2f) } ) KitPut( "tyre_stack", W( f, s, -d, 0 ), s * 90, gGar ); Kt( "compressor_air", W( f, 13.8f, -13.2f, 0 ), YawIn( f.n ), gGar );
	Sub( "toolchest", W( f, .75f, -11.2f, 0 ), 0, gGar ); Sub( GASB, W( f, .6f, -9.6f, 0 ), 0, gGar ); foreach ( float s in new[] { 11.4f, 12.1f } ) Sub( DRUM, W( f, s, -13.2f, 0 ), 0, gGar ); Sub( EXT, W( f, 5.6f, -.55f, .8f ), 90, gGar ); In( "Yellow lines", () => { foreach ( float s in new[] { 6.2f, 10.0f } ) { var a = W( f, s, -11.5f, .006f ); var b = W( f, s + .1f, -1f, .006f ); Slab( MP, a.x, b.y, b.x, a.y, F + .006f, 20 ); } } );
	foreach ( float s in new[] { 3.1f, 8.1f } ) Lamp( W( f, s, s < 5 ? -3.0f : -8f, 4.9f ), 10, new Color( 1f, .96f, .9f ) * 2.2f, gGar ); foreach ( var (s, d) in new[] { (5.6f, 4f), (5.6f, 10f), (8.1f, 7f), (13.5f, 9.5f) } ) { var c = W( f, s, -d, RH - .32f ); KitPut( "light_tube", c + Vector3.Up * .32f, 0, gGar, "grey", 1, null, false ); }
	Text( "WORKS ROAD GARAGE", W( f, 7.2f, .065f, 5.35f ), -90, 1.0f, C( .62f, .09f, .06f ), gGar );
}
Lamp( new( 474, -221, F + 4.4f ), 9, new Color( 1f, .97f, .9f ) * 1.8f, gFuel );

// =====================================================================  VEHICLES, SIGNS, DRESSING
foreach ( var (k, id, look) in new[] { (1, "car", 90f), (3, "van", -90f), (6, "car", 90f), (10, "pickup", -90f), (14, "car", 90f) } ) Car( id, 481.33f + k * 2.65f, -250.8f, G, look, gYard );
foreach ( var (x, y, yaw) in new[] { (505f, -247.2f, -90f), (549f, -247.2f, -90f), (486.5f, -229f, 90f), (462f, -290f, 0f) } ) Put( "street_lamp_short", new( x, y, G - .16f ), yaw, gYard ); Lamp( new( 505, -250.2f, G + 6.8f ), 14, new Color( 1f, .84f, .60f ) * 1.2f, gYard );
Put( "skip", new( 535, -309f, G ), 90, gYard ); for ( int h = 0; h < 5; h++ ) Sub( PALLET, new( 531.2f, -300.2f, G + h * .146f ), 90 + R( -3, 3 ), gYard, .85f ); Sub( CRATE1, new( 531.2f, -302.6f, G ), 4, gYard ); Put( CO3, new( 562f, -198.8f, G + .01f ), 0, gYard );
foreach ( float x in new[] { UX0 - .6f, UX1 + .6f } ) Bollard( new( x, UY1 + .7f, G - .05f ) ); foreach ( var (x, y) in new[] { (AX0 - .7f, AY1 + .7f), (AX1 + .7f, AY1 + .7f), (RX0 - .7f, RY0 - .7f), (RX1 + .7f, RY0 - .7f) } ) Bollard( new( x, y, G - .05f ) );
// estate board and fuel totem
In( "Sign board", () => { Box( MP, new( 480.2f, -242.6f, G + .7f ), new( 484.6f, -242.5f, G + 3.0f ) ); foreach ( float x in new[] { 480.4f, 484.4f } ) Box( MP, new( x - .06f, -242.72f, G - .4f ), new( x + .06f, -242.6f, G + 3.05f ) ); Cham( MP, 462.0f, -229.6f, G - .1f, 462.5f, -228.0f, G + 5.0f, .03f ); } );
Text( "WORKS EAST TRADE ESTATE", new( 482.4f, -242.48f, G + 2.5f ), 90, .34f, C( .95f, .95f, .93f ), gYard ); Text( "Units 1 to 6, storage and yard to let", new( 482.4f, -242.48f, G + 1.7f ), 90, .24f, C( .95f, .72f, .2f ), gYard, 500 ); In( "Fuel green", () => Cham( MP, 461.95f, -229.65f, G + 3.6f, 462.55f, -227.95f, G + 5.05f, .03f ) ); Text( "FUEL", new( 462.57f, -228.8f, G + 4.35f ), 0, .62f, C( .95f, .95f, .93f ), gFuel );
// grass strips, fence lines, building backs
for ( int k = 0; k < 24; k++ ) { var (x, y) = (k % 3) switch { 0 => (R( 487, 526 ), R( -246.5f, -241.5f )), 1 => (R( 467, 528 ), -313.2f), _ => (R( 517, 564 ), -195.9f) }; Put( "grass_weeds_01", new( x, y, 36.48f ), R( 0, 360 ), gYard, R( .7f, 1.2f ), null, false ); }
In( "Wear", () =>
{
	float z = G + .0215f; void D( string m, float x, float y, float w, float l, float yaw ) { z += .00012f; Flat( m, new( x, y, z ), w, l, yaw ); }
	for ( int k = 0; k < 14; k++ ) { float s = R( 2.4f, 5 ); D( "decal_asphalt_crack_line", R( 465, 562 ), R( -286, -256 ), s, s, R( 0, 360 ) ); } foreach ( var (a, b, n) in new[] { (469f, -293f, 4), (489f, -293f, 5), (499f, -293f, 4), (519f, -293f, 4), (553f, -268f, 6), (474f, -221f, 7), (494f, -214.5f, 6), (505f, -251f, 6) } ) for ( int k = 0; k < n; k++ ) { float s = R( .6f, 2.2f ); D( "decal_stain_a", a + R( -2.5f, 2.5f ), b + R( -2, 2 ), s, s, R( 0, 360 ) ); }
	foreach ( var (x, y, l, yaw) in new[] { (473f, -246f, 10f, 90f), (532f, -246f, 10f, 90f), (500f, -286f, 14f, 3f), (553f, -266f, 8f, 90f), (468.9f, -293.5f, 6f, 90f), (498.9f, -293.5f, 6f, 90f), (527f, -226f, 8f, 90f) } ) { var side = Rotation.FromYaw( yaw ).Left * .9f; foreach ( int s in new[] { -1, 1 } ) for ( int q = 0; q < 2; q++ ) D( "decal_tire_mark_a", x + side.x * s + q * .06f, y + side.y * s + q * .06f, .34f, l, yaw ); }
	z = F + .006f; foreach ( var (x, y, s) in new[] { (492.2f, -204f, 1.8f), (497f, -202f, 1.6f), (474f, -306f, 1.5f), (553f, -290f, 2.2f) } ) D( "decal_stain_a", x, y, s, s, s * 90 );
} );

// ---- emit
int meshes = 0;
foreach ( var (k, b) in batch ) { cancellationToken.ThrowIfCancellationRequested(); foreach ( var g in b.f.GroupBy( q => (b.f.Count > 600 && q.p[0].x > 535 ? 1 : 0, b.f.Count > 200 && q.p[0].y > -236 ? 1 : 0) ) ) foreach ( var part in g.Chunk( 5000 ) ) { faces.Clear(); faces.AddRange( part ); Flush( k, b.p, b.solid, b.smooth, b.t, b.shadow ); meshes++; } }
// ---- Settle: the last step of this script. From every sign, wall piece, ceiling lamp and standing piece it traces to the surface that carries it and sets it there,
// 1 to 2 cm in front of a wall, tight under a ceiling, on the ground. Moves are small; what finds nothing to hold on to is listed in the result. Same block in every script of this half.
List<string> Settle( GameObject under, bool dry = false, string leave = "" )
{
	var said = new List<string>(); var skipIds = leave.Split( '|', StringSplitOptions.RemoveEmptyEntries ).ToHashSet(); var lampsHere = under.GetComponentsInChildren<PointLight>( true ).ToArray(); int nText = 0, nWall = 0, nCeil = 0, nFoot = 0;
	string At( Vector3 v ) => $"{v.x / U:0.00},{v.y / U:0.00},{v.z / U:0.00}";
	SceneTraceResult Ray( Vector3 a, Vector3 b, GameObject self ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( self ).UseRenderMeshes( true ).Run();
	const string wallIds = " extinguisher_wall hand_dryer consumer_unit fire_exit_light electrical_meter electrical_industrial_panel_1 electrical_industrial_panel_2 clock_01 clock_facade trap_jaw rope_hank board_tools_shadow light_wall_swan light_wall_lantern light_wall_half light_wall_globe light_wall_picture light_wall_ship lantern_box lantern_barn lantern_cylinder whiteboard_wall whiteboard_blank board_cork board_cork_wide aircon_unit_large_wall ";
	var hungAs = new Dictionary<string, string> { ["light_tube"] = "light_tube_hung", ["light_schoolhouse"] = "light_globe", ["light_flush"] = "light_dome", ["light_flush_drum"] = "light_drum" };
	const string footIds = " satellite_dish bollard_guard bollard_steel timber_park_bench street_bin picnic_long picnic_round shower_teak lamp_globe_twin ";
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
		string Stuck( float turn ) { var q = start * Rotation.FromYaw( turn ); Vector3 L( float a, float z ) => g.WorldPosition + q * ((alongX ? new Vector3( a, off, z ) : new Vector3( off, a, z )) * g.WorldScale); foreach ( float z in new[] { 5f, 20, 38, 60, 76 } ) { var h = scene.Trace.Ray( L( MathF.Sign( free ) * 14, lb.Mins.z + z ), L( MathF.Sign( free ) * (len - 1f), lb.Mins.z + z ) ).IgnoreGameObjectHierarchy( g ).Run(); if ( h.Hit ) return h.GameObject?.Name ?? "?"; } return null; }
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
return new { settled, faceTotal, meshes, objects = root.GetAllObjects( true ).Count(), lamps = root.GetComponentsInChildren<PointLight>().Count(), doorCount, texts = root.GetComponentsInChildren<TextRenderer>().Count(), top = string.Join( ", ", batch.OrderByDescending( q => q.Value.f.Count ).Take( 8 ).Select( q => $"{q.Key} {q.Value.f.Count}" ) ), seconds = clock.Elapsed.TotalSeconds };
