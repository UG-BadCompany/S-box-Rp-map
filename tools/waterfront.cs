// Port Sable: quay, crane, transit shed, container yard, rock armour and coast path (x 353..545); and the Sable Marina in the beach town (x 95..128). Metres in. Run: python sb.py cs lib.cs waterfront.cs
const string STL = "metal_painted_c", RST = "metal_painted_c_rust", ASP = "floor_asphalt_b", CON = "floor_concrete_a", ROU = "materials/sbox/wall/concrete_rough_a.vmat", BRK = "wall_brick_e", COR = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", BLK = "materials/sbox/wall/block_a.vmat", GLS = "materials/sbox/glass/glass_a.vmat", WOD = "materials/sbox/floor/wooden_flooring_a.vmat", PNT = "materials/sbox/wall/concrete_painted_a.vmat", SLT = "roof_tile_a", RUB = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", TIL = "materials/sbox/floor/tile_a.vmat", CPO = "concrete_pol_01", PLA = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( STL, RST, ASP, CON, ROU, BRK, COR, BLK, GLS, WOD, PNT, SLT, RUB, TIL, PLA, CPO );
const string W_ = "models/sbox/warehouse/", S_ = "models/sbox/street/", I_ = "models/sbox/industrial/";
const string PAL = W_ + "wooden_pallet/pallet.vmdl", DRUM = W_ + "oil_drums/oil_drum_a.vmdl", CR1 = W_ + "woodencrates/woodencrate_01.vmdl", CR2 = W_ + "woodencrates/woodencrate_02.vmdl", BOXO = W_ + "shipping_container/shipping_container_open.vmdl", BARR = S_ + "concrete_barrier/concrete_barrier.vmdl", CONE = S_ + "traffic_cone/traffic_cone.vmdl", STRIP = I_ + "industrial_strip_light/industrial_strip_light.vmdl", HBAY = I_ + "industrial_light/industrial_light.vmdl", WALLL = I_ + "wall_light/wall_light.vmdl", CHAIR = "models/sbox/office/office_chair/office_chair.vmdl", MONI = "models/sbox/office/computer_monitor_01/computer_monitor_01.vmdl", LOCK = I_ + "lockers/locker_group_01.vmdl", EXT = I_ + "fire_extinguisher/fire_extinguisher.vmdl", SP5 = S_ + "street_signs/sign_speed_5.vmdl", STOP = S_ + "street_signs/sign_stop.vmdl", CART = W_ + "cardboard_carton_01/cardboard_carton_01.vmdl";
await Models( $"metal_fence_panel {PAL} {DRUM} {CR1} {CR2} {BOXO} {BARR} {CONE} {STRIP} {HBAY} {WALLL} {CHAIR} {MONI} {LOCK} {EXT} {SP5} {STOP} {CART} skip pipe_stack square_metal_stack ibc_water_tank bulkbaga2 vista_truck vista_flatbed vista_pickup vista_van street_lamp_tall parking_barrier metaldoor02a office_desk warehousenoticesign dangersign01 signagekeepclear01 signageassemblypoint02 old_bench rock_scatter_01 rock_scatter_02 toolchest modern_shelving_a6 plywood_stack" );
foreach ( int i in new[] { 3, 4, 6 } ) await Models( $"{W_}shipping_container/shipping_container_0{i}.vmdl" );
repeat[ASP] = 4; repeat[ROU] = 3.2f; repeat[CON] = 3.25f; repeat[CPO] = 4; repeat[STL] = 2.5f; repeat[RST] = 2.5f; repeat[WOD] = 2.4f; repeat[RUB] = 1.5f;
const float D = 12.30f; const float SHIFT = 235; /* the port moved east on 2026-12-27; coordinates below are the old ones, the marina stays put */ var root = Root( "Port Sable" ); var rnd = new Random( 915 );
GameObject Grp( string n ) { var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); return g; }

// ---- colour buckets: name -> tint. '~' = no collision, '!' = no shadow either
var tint = new Dictionary<string, Color> {
	["raw"] = Color.White, ["conc"] = new( .86f, .85f, .82f ), ["concd"] = new( .62f, .61f, .58f ), ["slab"] = new( .66f, .645f, .61f ), ["slabd"] = new( .5f, .49f, .465f ), ["asph"] = new( .82f, .82f, .83f ), ["asph2"] = new( .6f, .6f, .62f ), ["asph3"] = new( 1f, .98f, .95f ),
	["blue"] = new( .13f, .27f, .36f ), ["grey"] = new( .42f, .44f, .45f ), ["dark"] = new( .09f, .1f, .11f ), ["cream"] = new( .82f, .79f, .7f ), ["green"] = new( .13f, .25f, .19f ), ["yel"] = new( .86f, .57f, .07f ), ["red"] = new( .5f, .1f, .07f ),
	["pile"] = new( .36f, .29f, .235f ), ["pile2"] = new( .22f, .21f, .165f ), ["weed"] = new( .17f, .2f, .12f ), ["wood"] = new( 1f, 1f, .97f ), ["tar"] = new( .55f, .52f, .48f ), ["roof"] = new( .5f, .53f, .54f ), ["white~!"] = new( .9f, .9f, .86f ), ["yellow~!"] = new( .92f, .64f, .1f ), ["joint~!"] = new( .2f, .2f, .2f ), ["glass!"] = Color.White, ["rope~"] = new( .07f, .07f, .07f ), ["rubber"] = new( .13f, .13f, .13f ) };
var bk = new Dictionary<string, List<(string, Vector3[], Vector2[])>>();
void In( string key, Action a ) { var keep = faces.ToList(); faces.Clear(); a(); if ( !bk.TryGetValue( key, out var l ) ) bk[key] = l = new(); l.AddRange( faces ); faces.Clear(); faces.AddRange( keep ); }
void Out( string name, GameObject parent, Func<Vector3, Vector3> xf = null )
{
	cancellationToken.ThrowIfCancellationRequested();
	foreach ( var (k, l) in bk ) { faces.Clear(); foreach ( var (m, p, uv) in l ) faces.Add( (m, xf is null ? p : p.Select( xf ).ToArray(), uv) ); Flush( name + " " + k.Trim( '~', '!' ), parent, !k.Contains( '~' ), 40, tint[k], !k.Contains( '!' ) ); }
	bk.Clear(); faces.Clear();
}
// ---- shapes
Vector3 V( float x, float y, float z ) => new( x, y, z );
Vector2[] Rect( float w, float h ) => new Vector2[] { new( -w / 2, -h / 2 ), new( w / 2, -h / 2 ), new( w / 2, h / 2 ), new( -w / 2, h / 2 ) };
Vector2[] Circ( float r, int n ) => Enumerable.Range( 0, n ).Select( i => new Vector2( MathF.Cos( i * MathF.Tau / n ), MathF.Sin( i * MathF.Tau / n ) ) * r ).ToArray();
void Prism( string m, Vector2[] s, Vector3 a, Vector3 b, Vector3? upv = null )
{
	var f = (b - a).Normal; var up = upv ?? (MathF.Abs( f.z ) > .95f ? Vector3.Forward : Vector3.Up); Extrude( m, s, a, b, up );
	var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal; float rep = repeat.GetValueOrDefault( m, 1f ); var uv = s.Select( q => q / rep ).ToArray();
	Face( m, s.Select( q => a + r * q.x + w * q.y ).ToArray(), uv ); Face( m, s.Reverse().Select( q => b + r * q.x + w * q.y ).ToArray(), uv.Reverse().ToArray() );
}
void Rod( string m, Vector3 a, Vector3 b, float w, float h = 0 ) => Prism( m, Rect( w, h == 0 ? w : h ), a, b );
void Cyl( string m, Vector3 a, Vector3 b, float r, int n = 12 )
{
	int first = faces.Count; Prism( m, Circ( r, n ), a, b ); if ( m != "wood_trim_weathered_blend_01" ) return;   // timber: the grain follows the post instead of running round it
	var w = (b - a).Normal; var s = MathF.Abs( w.z ) > .9f ? Vector3.Forward : Vector3.Cross( w, Vector3.Up ).Normal; var t = Vector3.Cross( w, s ); float rep = repeat.GetValueOrDefault( m, 3.2512f );
	for ( int i = first; i < faces.Count; i++ )
	{
		var f = faces[i]; var nn = Vector3.Cross( f.p[1] - f.p[0], f.p[2] - f.p[0] ).Normal; if ( MathF.Abs( Vector3.Dot( nn, w ) ) > .7f ) continue;
		var side = MathF.Abs( Vector3.Dot( nn, s ) ) > MathF.Abs( Vector3.Dot( nn, t ) ) ? t : s; faces[i] = (f.m, f.p, f.p.Select( v => new Vector2( Vector3.Dot( v, w ), Vector3.Dot( v, side ) ) / rep ).ToArray());
	}
}
void Lathe( string m, Vector3 c, (float r, float z)[] pr, int n = 16 )
{
	Vector3 P( int i, int k ) => c + V( MathF.Cos( k * MathF.Tau / n ) * pr[i].r, MathF.Sin( k * MathF.Tau / n ) * pr[i].r, pr[i].z ); float at = 0, rep = repeat.GetValueOrDefault( m, 1f );
	for ( int i = 0; i + 1 < pr.Length; i++ )
	{
		float e = at + new Vector2( pr[i + 1].r - pr[i].r, pr[i + 1].z - pr[i].z ).Length, R = MathF.Max( pr[i].r, pr[i + 1].r );
		for ( int k = 0; k < n; k++ ) { float u0 = k * MathF.Tau / n * R / rep, u1 = (k + 1) * MathF.Tau / n * R / rep; var p = new List<Vector3> { P( i, k ) }; var uv = new List<Vector2> { new( u0, -at / rep ) }; if ( pr[i].r > .001f ) { p.Add( P( i, k + 1 ) ); uv.Add( new( u1, -at / rep ) ); } if ( pr[i + 1].r > .001f ) { p.Add( P( i + 1, k + 1 ) ); uv.Add( new( u1, -e / rep ) ); } p.Add( P( i + 1, k ) ); uv.Add( new( u0, -e / rep ) ); Face( m, p.ToArray(), uv.ToArray() ); }
		at = e;
	}
}
void OBox( string m, Vector3 o, Vector3 x, Vector3 y, Vector3 z )
{
	Vector3 C( int i ) => o + x * (i & 1) + y * (i >> 1 & 1) + z * (i >> 2 & 1);
	Quad( m, C( 0 ), C( 2 ), C( 3 ), C( 1 ) ); Quad( m, C( 4 ), C( 5 ), C( 7 ), C( 6 ) ); Quad( m, C( 0 ), C( 1 ), C( 5 ), C( 4 ) ); Quad( m, C( 3 ), C( 2 ), C( 6 ), C( 7 ) ); Quad( m, C( 2 ), C( 0 ), C( 4 ), C( 6 ) ); Quad( m, C( 1 ), C( 3 ), C( 7 ), C( 5 ) );
}
void Taper( string m, Vector3 a, float ax, float ay, Vector3 b, float bx, float by )
{
	Vector3 P( Vector3 c, float x, float y, int k ) => c + V( (k is 0 or 3 ? -x : x) / 2, (k < 2 ? -y : y) / 2, 0 );
	for ( int k = 0; k < 4; k++ ) Quad( m, P( a, ax, ay, k ), P( a, ax, ay, (k + 1) % 4 ), P( b, bx, by, (k + 1) % 4 ), P( b, bx, by, k ) );
	Quad( m, P( b, bx, by, 0 ), P( b, bx, by, 1 ), P( b, bx, by, 2 ), P( b, bx, by, 3 ) ); Quad( m, P( a, ax, ay, 3 ), P( a, ax, ay, 2 ), P( a, ax, ay, 1 ), P( a, ax, ay, 0 ) );
}
// Sheet of thickness t with holes (u0,u1,v0,v1). Front normal is ux x uy; mi = back material, mr = reveal material.
void Panel( string mo, string mi, Vector3 o, Vector3 ux, Vector3 uy, float w, float h, float t = 0, (float a, float b, float c, float d)[] op = null, string mr = null )
{
	op ??= Array.Empty<(float, float, float, float)>(); var n = Vector3.Cross( ux, uy );
	var us = op.SelectMany( q => new[] { q.a, q.b } ).Append( 0 ).Append( w ).Where( q => q >= 0 && q <= w ).Distinct().OrderBy( q => q ).ToArray(); var vs = op.SelectMany( q => new[] { q.c, q.d } ).Append( 0 ).Append( h ).Where( q => q >= 0 && q <= h ).Distinct().OrderBy( q => q ).ToArray();
	Vector3 P( float u, float v, float k ) => o + ux * u + uy * v - n * (t * k);
	for ( int i = 0; i + 1 < us.Length; i++ ) for ( int j = 0; j + 1 < vs.Length; j++ )
	{
		float a = us[i], b = us[i + 1], c = vs[j], d = vs[j + 1], mu = (a + b) / 2, mv = (c + d) / 2; if ( op.Any( q => mu > q.a && mu < q.b && mv > q.c && mv < q.d ) ) continue;
		if ( mo != null ) Quad( mo, P( a, c, 0 ), P( b, c, 0 ), P( b, d, 0 ), P( a, d, 0 ) ); if ( mi != null ) Quad( mi, P( a, d, 1 ), P( b, d, 1 ), P( b, c, 1 ), P( a, c, 1 ) );
	}
	if ( mr != null ) foreach ( var (a, b, c, d) in op )
	{
		Quad( mr, P( a, c, 0 ), P( b, c, 0 ), P( b, c, 1 ), P( a, c, 1 ) ); Quad( mr, P( a, d, 1 ), P( b, d, 1 ), P( b, d, 0 ), P( a, d, 0 ) );
		Quad( mr, P( a, c, 0 ), P( a, c, 1 ), P( a, d, 1 ), P( a, d, 0 ) ); Quad( mr, P( b, d, 0 ), P( b, d, 1 ), P( b, c, 1 ), P( b, c, 0 ) );
	}
}
Vector3 Dir( Vector2 a, Vector2 b ) { var d = (b - a).Normal; return V( d.x, d.y, 0 ); }
void Wall( string mo, string mi, Vector2 a, Vector2 b, float z0, float z1, float t, (float, float, float, float)[] op = null, string mr = null ) => Panel( mo, mi, V( a.x, a.y, z0 ), Dir( a, b ), Vector3.Up, (b - a).Length, z1 - z0, t, op, mr ?? mo );
// Steel window filling an opening: o = lower left on the wall face, set back by rec
void Window( Vector3 o, Vector3 ux, float w, float h, int nx, int ny, float rec = .14f, string col = "dark" )
{
	var n = Vector3.Cross( ux, Vector3.Up ); o -= n * rec; float f = .06f, g = .032f;
	In( col, () =>
	{
		OBox( STL, o - n * .03f, ux * w, Vector3.Up * f, n * .07f ); OBox( STL, o - n * .03f + Vector3.Up * (h - f), ux * w, Vector3.Up * f, n * .07f ); OBox( STL, o - n * .03f + Vector3.Up * f, ux * f, Vector3.Up * (h - 2 * f), n * .07f ); OBox( STL, o - n * .03f + Vector3.Up * f + ux * (w - f), ux * f, Vector3.Up * (h - 2 * f), n * .07f );
		for ( int i = 1; i < nx; i++ ) OBox( STL, o - n * .015f + ux * (w * i / nx - g / 2) + Vector3.Up * f, ux * g, Vector3.Up * (h - 2 * f), n * .035f ); for ( int i = 1; i < ny; i++ ) OBox( STL, o - n * .013f + ux * f + Vector3.Up * (h * i / ny - g / 2), ux * (w - 2 * f), Vector3.Up * g, n * .031f );
	} );
	In( "glass!", () => { var p = o + n * .002f; Quad( GLS, p, p + ux * w, p + ux * w + Vector3.Up * h, p + Vector3.Up * h ); Quad( GLS, p + Vector3.Up * h, p + ux * w + Vector3.Up * h, p + ux * w, p ); } );
}
void Rail( string col, params Vector3[] p )
{
	In( col, () => { for ( int i = 0; i + 1 < p.Length; i++ ) { var a = p[i]; var b = p[i + 1]; int n = Math.Max( 1, (int)MathF.Round( (b - a).Length / 1.3f ) ); for ( int k = i == 0 ? 0 : 1; k <= n; k++ ) { var q = Vector3.Lerp( a, b, k / (float)n ); Rod( STL, q, q + V( 0, 0, 1.08f ), .048f ); } foreach ( float z in new[] { .55f, 1.08f } ) Rod( STL, a + V( 0, 0, z ), b + V( 0, 0, z ), .045f ); Rod( STL, a + V( 0, 0, .08f ), b + V( 0, 0, .08f ), .012f, .14f ); } } );
}
// Vertical ladder; n points from the ladder towards the climber
void Ladder( string col, Vector3 foot, float top, Vector3 n, bool cage, GameObject parent )
{
	var r = Vector3.Cross( Vector3.Up, n ); float h = top - foot.z, up = h + 1.05f;
	In( col, () =>
	{
		foreach ( int s in new[] { -1, 1 } ) Rod( STL, foot + r * (s * .24f), foot + r * (s * .24f) + V( 0, 0, up ), .05f, .02f );
		for ( float z = .25f; z < h + .02f; z += .3f ) Rod( STL, foot + V( 0, 0, z ) - r * .24f, foot + V( 0, 0, z ) + r * .24f, .028f );
		for ( float z = .8f; z < h; z += 2.4f ) foreach ( int s in new[] { -1, 1 } ) Rod( STL, foot + V( 0, 0, z ) + r * (s * .24f), foot + V( 0, 0, z ) + r * (s * .24f) - n * .22f, .04f );
		if ( !cage ) return;
		Vector3 H( int k ) { float a = MathF.PI * k / 6; return r * (-MathF.Cos( a ) * .38f) + n * (MathF.Sin( a ) * .72f); }
		for ( float z = 2.4f; z < up; z += .9f ) for ( int k = 0; k < 6; k++ ) Rod( STL, foot + H( k ) + V( 0, 0, z ), foot + H( k + 1 ) + V( 0, 0, z ), .012f, .05f );
		for ( int k = 1; k < 6; k++ ) Rod( STL, foot + H( k ) + V( 0, 0, 2.4f ), foot + H( k ) + V( 0, 0, up ), .03f, .012f );
	} );
	var g = new GameObject( true, "Ladder climb" ); g.Parent = parent; g.WorldPosition = (foot + n * .15f + V( 0, 0, h / 2 + .3f )) * U; g.WorldRotation = Rotation.LookAt( -n ); g.Tags.Add( "ladder" ); var c = g.Components.Create<BoxCollider>(); c.Scale = V( .5f, .6f, h + .6f ) * U; c.IsTrigger = true; c.Static = true;
}
void Text( string s, Vector3 at, float yaw, float height, Color c, GameObject parent )
{
	var g = new GameObject( true, "Sign text" ); g.Parent = parent; g.WorldPosition = at * U; g.WorldRotation = Rotation.FromYaw( yaw + 180 ); var t = g.Components.Create<TextRenderer>(); t.Text = s; t.FontSize = 128; t.FontFamily = "Roboto"; t.FontWeight = 800; t.Scale = height * U / 100f; t.Color = c; t.HorizontalAlignment = TextRenderer.HAlignment.Center; t.VerticalAlignment = TextRenderer.VAlignment.Center;
}
void Lit( GameObject g ) { var r = g.Components.Get<ModelRenderer>(); if ( r.Model.MaterialGroupCount > 1 ) r.MaterialGroup = r.Model.GetMaterialGroupName( 1 ); }
void Slab( string col, string m, float x0, float y0, float x1, float y1, float z = D, (float, float, float, float)[] op = null ) => In( col, () => Panel( m, null, V( x0, y0, z ), V( 1, 0, 0 ), V( 0, 1, 0 ), x1 - x0, y1 - y0, 0, op ) );
void Line( string col, float x0, float y0, float x1, float y1, float w = .12f, float z = D + .022f ) { var a = V( x0, y0, z ); var b = V( x1, y1, z ); var s = Vector3.Cross( Vector3.Up, (b - a).Normal ) * (w / 2); In( col, () => Quad( PNT, a - s, b - s, b + s, a + s ) ); }
void Solid( GameObject g, Vector3 lo, Vector3 hi ) { var c = g.Components.Create<BoxCollider>(); c.Center = (lo + hi) / 2; c.Scale = hi - lo; c.Static = true; }

void Roller( Vector3 o, Vector3 ux, float w, float h, float open, string col = "blue" )
{
	var n = Vector3.Cross( ux, Vector3.Up );
	In( "grey", () => { foreach ( float u in new[] { 0f, w - .1f } ) OBox( STL, o + ux * u - n * .42f, ux * .1f, Vector3.Up * h, n * .1f ); OBox( STL, o - ux * .15f - n * .78f + Vector3.Up * (h - .02f), ux * (w + .3f), Vector3.Up * .5f, n * .44f ); } );
	In( col, () => { float z = h * open; OBox( STL, o + ux * .1f - n * .39f + Vector3.Up * z, ux * (w - .2f), Vector3.Up * .1f, n * .05f ); for ( z += .1f; z < h - .01f; z += .11f ) { Vector3 P( float u, float dz, float d ) => o + ux * u + Vector3.Up * (z + dz) - n * d; float e = MathF.Min( .11f, h - z ); foreach ( var (p, q, g, k) in new[] { (0f, e * .5f, .365f, .335f), (e * .5f, e, .335f, .365f) } ) { Quad( STL, P( .1f, p, g ), P( w - .1f, p, g ), P( w - .1f, q, k ), P( .1f, q, k ) ); Quad( STL, P( .1f, q, k + .01f ), P( w - .1f, q, k + .01f ), P( w - .1f, p, g + .01f ), P( .1f, p, g + .01f ) ); } } } );
}
// ======================================================================= ground, roads, markings
var gnd = Grp( "Ground" );
const float QX0 = 134, QX1 = 198, QY = -1015.35f;
(float x0, float y0, float x1, float y1) plot = (130, -936, 167.5f, -898);
(float, float, float, float) Hole( float x0, float y0, float x1, float y1 ) => (x0 - 128, x1 - 128, y0 + 988, y1 + 988);
Slab( "asph", ASP, 128, -988, 288, -862, D, new[] { Hole( plot.x0, plot.y0, plot.x1, plot.y1 ), Hole( 132, -980, 172, -962 ), Hole( 199, -988, 288, -984 ), Hole( 194, -914.5f, 222.5f, -869 ), Hole( 229, -914.5f, 265, -869 ) } );
Slab( "asph", ASP, 168.5f, -862, 181.5f, -857.2f );
Slab( "slab", CPO, 194, -914.5f, 222.5f, -869 ); Slab( "slab", CPO, 229, -914.5f, 265, -869 );
for ( float x = 201.1f; x < 222; x += 7.1f ) Line( "joint~!", x, -914.5f, x, -869, .03f, D + .012f ); for ( float x = 238; x < 265; x += 9 ) Line( "joint~!", x, -914.5f, x, -869, .03f, D + .012f );
foreach ( float y in new[] { -876.6f, -884.2f, -891.8f, -899.4f, -907f } ) { Line( "joint~!", 194, y, 222.5f, y, .03f, D + .012f ); Line( "joint~!", 229, y, 265, y, .03f, D + .012f ); }
// repairs and trench reinstatements in the asphalt
foreach ( var (x, y, w, h, c) in new[] { (171f, -893f, 3.2f, 9f, "asph2"), (183f, -930f, 5f, 3.1f, "asph2"), (205f, -921f, 26f, 1.1f, "asph2"), (176.5f, -951f, 1.0f, 24f, "asph2"), (225f, -946f, 4f, 6f, "asph3"), (140f, -884f, 8f, 1.2f, "asph2"), (244f, -962f, 7f, 4f, "asph2"), (190f, -975f, 3f, 5f, "asph3"), (146f, -950f, 5f, 2.4f, "asph3") } ) { Slab( c, ASP, x, y, x + w, y + h, D + .005f ); Line( "joint~!", x, y, x + w, y, .05f, D + .016f ); Line( "joint~!", x, y + h, x + w, y + h, .05f, D + .016f ); }
// player hardstanding: jointed concrete, flush with the yard
Slab( "slab", CPO, plot.x0, plot.y0, plot.x1, plot.y1 );
for ( float x = plot.x0 + 7.5f; x < plot.x1; x += 7.5f ) Line( "joint~!", x, plot.y0, x, plot.y1, .03f, D + .012f ); for ( float y = plot.y0 + 7.6f; y < plot.y1; y += 7.6f ) Line( "joint~!", plot.x0, y, plot.x1, y, .03f, D + .012f );
foreach ( var (a, b, c, d) in new[] { (130.3f, -935.7f, 167.2f, -935.7f), (130.3f, -898.3f, 167.2f, -898.3f), (130.3f, -935.7f, 130.3f, -898.3f), (167.2f, -935.7f, 167.2f, -923f), (167.2f, -911f, 167.2f, -898.3f) } ) Line( "yellow~!", a, b, c, d, .15f );
// perimeter kerb
In( "conc", () => { void K( float x0, float y0, float x1, float y1 ) => Box( ROU, V( x0, y0, 10.6f ), V( x1, y1, D + .13f ) ); K( 127.75f, -988, 128, -861.75f ); K( 128, -862, 168.5f, -861.75f ); K( 181.5f, -862, 288.25f, -861.75f ); K( 288, -984.25f, 288.25f, -862 ); K( 199, -984.25f, 288, -984 ); K( 168.25f, -861.75f, 168.5f, -857.2f ); K( 181.5f, -861.75f, 181.75f, -857.2f ); } );
// lanes
foreach ( float x in new[] { 170.2f, 179.8f } ) { Line( "white~!", x, -864, x, x < 175 ? -897f : -868f ); }
Line( "white~!", 170.2f, -937, 170.2f, -945 ); for ( float y = -866; y > -944; y -= 6 ) Line( "white~!", 175, y, 175, y - 3 );
foreach ( float y in new[] { -885.5f, -898.2f } ) { for ( float x = 196; x < 262; x += 5 ) if ( x is < 221 or > 229 ) Line( "yellow~!", x, y, x + 2.6f, y, .16f, D + .024f ); }
for ( int i = 0; i < 9; i++ ) Line( "yellow~!", 170.5f + i * 1.05f, -869.4f, 171.4f + i * 1.05f, -867.4f, .22f );
Line( "white~!", 170.4f, -864.6f, 174.9f, -864.6f, .35f );
for ( int i = 0; i < 9; i++ ) Line( "white~!", 131 + i * 3, -870.2f, 131 + i * 3, -864.8f, .1f );
foreach ( float x in new[] { 144.5f, 154.5f, 164.5f } ) foreach ( int s in new[] { -1, 1 } ) Line( "yellow~!", x + s * 1.9f, -958.2f, x + s * 1.9f, -943, .2f );
Line( "yellow~!", 134.9f, -1000.6f, 197.1f, -1000.6f, .15f );
Out( "Yard surface", gnd );

// ======================================================================= quay
var quay = Grp( "Quay" );
var deck = new (string c, float y0, float y1)[] { ("slab", -1013.6f, -1013.2f), ("slabd", -1013.2f, -1012f), ("slab", -1012f, -1003.2f), ("slabd", -1003.2f, -1002f), ("slab", -1002f, -988f) };
foreach ( var (c, y0, y1) in deck ) Slab( c, CPO, QX0 + .9f, y0, QX1 - .9f, y1 );
In( "conc", () => { Box( ROU, V( QX0, QY, D - 1.6f ), V( QX1, -1013.6f, D ) ); Box( ROU, V( QX0, -1013.6f, D - 1.6f ), V( QX0 + .9f, -988, D ) ); Box( ROU, V( QX1 - .9f, -1013.6f, D - 1.6f ), V( QX1, -988, D ) ); Box( ROU, V( QX1 - .9f, -988, 11f ), V( 199.25f, -983.75f, D ) ); } );
for ( float x = QX0 + 8; x < QX1 - 2; x += 8 ) Line( "joint~!", x, QY, x, -988, .035f, D + .012f ); foreach ( float y in new[] { -995f, -1007.6f } ) Line( "joint~!", QX0 + .9f, y, QX1 - .9f, y, .035f, D + .012f );
void Sheet2( Vector2 a, Vector2 b )
{
	var d = Dir( a, b ); var n = Vector3.Cross( d, Vector3.Up ); float L = (b - a).Length; int N = (int)MathF.Round( L / 1.4f ); float s = L / N / 1.4f; var pts = new List<Vector2>();
	for ( int i = 0; i < N; i++ ) { float o = i * 1.4f * s; pts.Add( new( o, 0 ) ); pts.Add( new( o + .42f * s, 0 ) ); pts.Add( new( o + .7f * s, -.36f ) ); pts.Add( new( o + 1.12f * s, -.36f ) ); } pts.Add( new( L, 0 ) );
	foreach ( var (c, z0, z1) in new[] { ("weed", -4f, 9.1f), ("pile2", 9.1f, 9.5f), ("pile", 9.5f, D - 1.5f) } ) In( c, () => { float at = 0; for ( int i = 0; i + 1 < pts.Count; i++ ) { Vector3 P( Vector2 q, float z ) => V( a.x, a.y, z ) + d * q.x + n * q.y; float e = at + (pts[i + 1] - pts[i]).Length; Face( RST, new[] { P( pts[i], z0 ), P( pts[i + 1], z0 ), P( pts[i + 1], z1 ), P( pts[i], z1 ) }, new[] { new Vector2( at, -z0 ), new Vector2( e, -z0 ), new Vector2( e, -z1 ), new Vector2( at, -z1 ) }.Select( q => q / 2.5f ).ToArray() ); at = e; } } );
}
Sheet2( new( QX0 + .25f, -1014.95f ), new( QX1 - .25f, -1014.95f ) ); Sheet2( new( QX1 - .3f, -1014.95f ), new( QX1 - .3f, -986 ) ); Sheet2( new( QX0 + .3f, -986 ), new( QX0 + .3f, -1014.95f ) );
In( "pile", () => { Box( STL, V( QX0 + .2f, -1015.12f, 9.5f ), V( QX1 - .2f, -1014.94f, 9.75f ) ); for ( float x = QX0 + 2.1f; x < QX1; x += 2.8f ) Lathe2( x ); void Lathe2( float x ) { Box( STL, V( x - .14f, -1015.2f, 9.48f ), V( x + .14f, -1015.12f, 9.77f ) ); Cyl( STL, V( x, -1015.2f, 9.62f ), V( x, -1015.27f, 9.62f ), .055f, 6 ); } } );
Out( "Quay wall", quay );
// crane rails and end stops
In( "grey", () => { foreach ( float y in new[] { -1012.6f, -1002.6f } ) { Box( STL, V( 136, y - .17f, D - .02f ), V( 196, y + .17f, D + .014f ) ); Box( STL, V( 136, y - .035f, D ), V( 196, y + .035f, D + .07f ) ); for ( float x = 136.6f; x < 196; x += 1.2f ) foreach ( int s in new[] { -1, 1 } ) Box( STL, V( x - .06f, y + s * .1f - .04f, D ), V( x + .06f, y + s * .1f + .04f, D + .04f ) ); } } );
In( "yel", () => { foreach ( float y in new[] { -1012.6f, -1002.6f } ) foreach ( var (x, s) in new[] { (136.2f, 1), (195.8f, -1) } ) { Box( STL, V( x - .25f, y - .2f, D ), V( x + .25f, y + .2f, D + .75f ) ); Rod( STL, V( x - s * .9f, y, D ), V( x - s * .2f, y, D + .6f ), .16f ); Cyl( RUB, V( x + s * .25f, y, D + .55f ), V( x + s * .48f, y, D + .55f ), .12f ); } } );
// bull rail, bollards, fenders, ladders
float[] boll = { 137.5f, 147.5f, 157.5f, 167.5f, 177.5f, 187.5f, 194.8f }, lad = { 142.4f, 168.9f, 192f };
{
	var cuts = boll.Select( x => (x - .55f, x + .55f) ).Concat( lad.Select( x => (x - .4f, x + .4f) ) ).OrderBy( q => q.Item1 ).ToList(); float at = QX0;
	foreach ( var (a, b) in cuts.Append( (QX1, QX1) ) ) { float lo = at, hi = a; if ( hi - lo > .3f ) for ( int k = 0; k < (int)MathF.Ceiling( (hi - lo) / 1.0f ); k++ ) { float n = MathF.Ceiling( (hi - lo) / 1.0f ), x0 = lo + (hi - lo) * k / n, x1 = lo + (hi - lo) * (k + 1) / n; In( k % 2 == 0 ? "yel" : "dark", () => Box( STL, V( x0, QY + .02f, D ), V( x1, QY + .24f, D + .2f ) ) ); } at = b; }
}
In( "dark", () => { foreach ( float x in boll ) { Box( STL, V( x - .42f, -1014.95f, D ), V( x + .42f, -1014.1f, D + .05f ) ); Lathe( STL, V( x, -1014.52f, D + .05f ), new[] { (.34f, 0f), (.27f, .06f), (.2f, .16f), (.19f, .36f), (.26f, .47f), (.33f, .5f), (.35f, .57f), (.3f, .64f), (0f, .68f) }, 16 ); foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Cyl( STL, V( x + a * .34f, -1014.52f + b * .34f, D + .05f ), V( x + a * .34f, -1014.52f + b * .34f, D + .09f ), .04f, 6 ); } } );
for ( float x = 139.6f; x < 197; x += 6.4f )
{
	if ( lad.Any( l => MathF.Abs( l - x ) < 1.3f ) ) x += .9f; float X = x;
	In( "rubber", () => { foreach ( float z in new[] { 9.2f, 11.3f } ) Lathe3( z ); void Lathe3( float z ) => Prism( RUB, Circ( .34f, 14 ), V( X, -1014.9f, z ), V( X, -1016f, z ) ); for ( int k = 0; k < 4; k++ ) Box( STL, V( X - .78f, -1016.34f, 8.55f + k * .86f ), V( X + .78f, -1016.24f, 9.36f + k * .86f ) ); } );
	In( "dark", () => { Box( STL, V( X - .85f, -1016.24f, 8.5f ), V( X + .85f, -1016f, 12.02f ) ); foreach ( int s in new[] { -1, 1 } ) { Rod( STL, V( X + s * .7f, -1016.05f, 11.95f ), V( X + s * 1.15f, -1015.3f, 12.1f ), .05f ); Rod( STL, V( X + s * .7f, -1016.05f, 8.7f ), V( X + s * .7f, -1015.05f, 9.6f ), .05f ); } } );
}
foreach ( float x in lad ) { Ladder( "yel", V( x, -1015.62f, 6.6f ), D, V( 0, -1, 0 ), false, quay ); In( "yel", () => { foreach ( int s in new[] { -1, 1 } ) { Rod( STL, V( x + s * .24f, -1015.62f, D + 1.05f ), V( x + s * .24f, -1014.7f, D + 1.05f ), .04f ); Rod( STL, V( x + s * .24f, -1014.7f, D + 1.05f ), V( x + s * .24f, -1014.7f, D ), .04f ); } } ); }
// outfalls, lifebuoy posts, dolphin piles at both ends
In( "dark", () => { foreach ( float x in new[] { 152.2f, 183.2f } ) { Cyl( STL, V( x, -1014.8f, 10.35f ), V( x, -1015.75f, 10.35f ), .3f, 14 ); OBox( STL, V( x - .34f, -1015.8f, 9.98f ), V( .68f, 0, 0 ), V( 0, -.05f, 0 ), V( 0, -.16f, .74f ) ); } foreach ( float x in new[] { 132.6f, 199.4f } ) { Cyl( RST, V( x, -1016.2f, -4 ), V( x, -1016.2f, 13.2f ), .42f, 16 ); Cyl( STL, V( x, -1016.2f, 13.2f ), V( x, -1016.2f, 13.26f ), .5f, 16 ); } } );
In( "red", () => { foreach ( float x in new[] { 145f, 182.6f } ) { Rod( STL, V( x, -1013.9f, D ), V( x, -1013.9f, D + 1.75f ), .08f ); Box( STL, V( x - .4f, -1013.84f, D + .85f ), V( x + .4f, -1013.8f, D + 1.7f ) ); for ( int k = 0; k < 14; k++ ) { Vector3 Q( int j ) => V( x + MathF.Cos( j * MathF.Tau / 14 ) * .28f, -1013.72f, D + 1.28f + MathF.Sin( j * MathF.Tau / 14 ) * .28f ); Rod( STL, Q( k ), Q( k + 1 ), .1f ); } } } );
In( "dark", () => { Quad( STL, V( 135.5f, -998.85f, D + .006f ), V( 196.5f, -998.85f, D + .006f ), V( 196.5f, -998.45f, D + .006f ), V( 135.5f, -998.45f, D + .006f ) ); } );
In( "grey", () => { foreach ( float y in new[] { -998.9f, -998.45f } ) Box( STL, V( 135.5f, y, D - .02f ), V( 196.5f, y + .05f, D + .014f ) ); for ( float x = 135.6f; x < 196.5f; x += .16f ) Quad( STL, V( x, -998.85f, D + .013f ), V( x + .07f, -998.85f, D + .013f ), V( x + .07f, -998.45f, D + .013f ), V( x, -998.45f, D + .013f ) ); } );
Rail( "yel", V( QX0 + .45f, -988.5f, D ), V( QX0 + .45f, -1013.4f, D ) ); Rail( "yel", V( QX1 - .45f, -984.4f, D ), V( QX1 - .45f, -1013.4f, D ) );
Out( "Quay fittings", quay );
// ======================================================================= crane
var crane = Grp( "Quay crane No.2" ); { Vector3 C = V( 163, -1007.6f, D );
	Vector3 Leg( int sx, int sy, float z ) { float t = (z - 1.85f) / 7.75f; return V( sx * (4.2f - 1.8f * t), sy * (5 - 2.6f * t), z ); }
	foreach ( int sy in new[] { -1, 1 } )
	{
		float y = sy * 5;
		In( "blue", () => { Box( STL, V( -5.1f, y - .3f, 1.2f ), V( 5.1f, y + .3f, 1.85f ) ); for ( float x = -4; x <= 4; x += 1 ) if ( MathF.Abs( MathF.Abs( x ) - 4 ) > .1f ) Box( STL, V( x - .012f, y - .36f, 1.2f ), V( x + .012f, y + .36f, 1.85f ) ); } );
		foreach ( int sx in new[] { -1, 1 } )
		{
			float x = sx * 4.1f;
			In( "blue", () => { Taper( STL, Leg( sx, sy, 1.85f ), .95f, .62f, Leg( sx, sy, 9.6f ), 1.15f, 1.0f ); foreach ( float z in new[] { 4f, 6.6f, 8.4f } ) Taper( STL, Leg( sx, sy, z - .03f ), 1.16f, .95f, Leg( sx, sy, z + .03f ), 1.16f, .96f ); } );
			In( "yel", () => { foreach ( int s in new[] { -1, 1 } ) Box( STL, V( x - 1.35f, y + s * .2f - .03f, .28f ), V( x + 1.35f, y + s * .2f + .03f, .92f ) ); Taper( STL, V( x, y, .8f ), 1.5f, .34f, V( x, y, 1.2f ), .8f, .5f ); Box( STL, V( x + sx * 1.35f - .05f, y - .3f, .34f ), V( x + sx * 1.35f + .05f, y + .3f, .86f ) ); } );
			In( "dark", () => { foreach ( int s in new[] { -1, 1 } ) { Cyl( STL, V( x + s * .72f, y - .13f, .4f ), V( x + s * .72f, y + .13f, .4f ), .33f, 18 ); Cyl( STL, V( x + s * .72f, y - .3f, .4f ), V( x + s * .72f, y + .3f, .4f ), .09f, 10 ); } Cyl( RUB, V( x + sx * 1.4f, y, .6f ), V( x + sx * 1.62f, y, .6f ), .13f, 12 ); Cyl( STL, V( x - .2f, y + sy * .3f, .75f ), V( x - .2f, y + sy * .95f, .75f ), .16f, 12 ); Box( STL, V( x - .42f, y + sy * .28f - .12f, .5f ), V( x + .02f, y + sy * .28f + .12f, 1f ) ); } );
		}
		In( "blue", () =>
		{
			Rod( STL, Leg( -1, sy, 6.6f ), Leg( 1, sy, 6.6f ), .42f, .5f ); Rod( STL, Leg( sy, -1, 6.6f ), Leg( sy, 1, 6.6f ), .42f, .5f );
			var top = V( 0, Leg( 1, sy, 6.6f ).y, 6.4f ); foreach ( int sx in new[] { -1, 1 } ) { Cyl( STL, Leg( sx, sy, 2.1f ), top, .1f, 10 ); Cyl( STL, Leg( sx, sy, 6.8f ), V( 0, sy * 2.5f, 9.7f ), .085f, 10 ); Cyl( STL, Leg( sy, sx, 6.8f ), V( sy * 2.5f, 0, 9.7f ), .085f, 10 ); }
			Box( STL, top - V( .4f, .02f, .35f ), top + V( .4f, .02f, .2f ) );
		} );
	}
	In( "blue", () => { foreach ( int s in new[] { -1, 1 } ) { IBeam( STL, V( -3.2f, s * 2.4f, 10.05f ), V( 3.2f, s * 2.4f, 10.05f ), Vector3.Up, .9f, .5f, .03f, .04f ); IBeam( STL, V( s * 2.4f, -3.2f, 10.05f ), V( s * 2.4f, 3.2f, 10.05f ), Vector3.Up, .88f, .5f, .03f, .04f ); IBeam( STL, V( -2.4f, s * 1.1f, 10.05f ), V( 2.4f, s * 1.1f, 10.05f ), Vector3.Up, .84f, .4f, .03f, .04f ); } Lathe( STL, V( 0, 0, 9.7f ), new[] { (0f, 0f), (1.55f, 0f), (1.55f, 1.9f), (1.9f, 1.92f), (1.9f, 2.06f), (0f, 2.06f) }, 28 ); } );
	In( "grey", () => { Box( STL, V( -3.7f, -3.7f, 10.5f ), V( 3.7f, 3.7f, 10.56f ) ); Lathe( STL, V( 0, 0, 11.76f ), new[] { (0f, 0f), (2.05f, 0f), (2.05f, .13f), (0f, .13f) }, 40 ); for ( int k = 0; k < 40; k++ ) { float a = k * MathF.Tau / 40; Cyl( STL, V( MathF.Cos( a ) * 1.74f, MathF.Sin( a ) * 1.74f, 11.56f ), V( MathF.Cos( a ) * 1.74f, MathF.Sin( a ) * 1.74f, 11.62f ), .035f, 6 ); } } );
	Rail( "yel", V( -3.62f, .45f, 10.56f ), V( -3.62f, 3.62f, 10.56f ), V( 3.62f, 3.62f, 10.56f ), V( 3.62f, -3.62f, 10.56f ), V( -3.62f, -3.62f, 10.56f ), V( -3.62f, -.45f, 10.56f ) );
	var keep = bk; bk = new(); // ladder climb volume needs world coordinates, so build it there
	Ladder( "yel", C + V( -3.78f, 0, .35f ), C.z + 10.56f, V( -1, 0, 0 ), true, crane ); Out( "Crane ladder", crane ); bk = keep;
	In( "blue", () => { Rod( STL, Leg( -1, -1, 6.6f ).WithY( -.3f ), V( -3.75f, -.3f, 6.6f ), .08f ); Rod( STL, Leg( -1, 1, 6.6f ).WithY( .3f ), V( -3.75f, .3f, 6.6f ), .08f ); } );
	In( "dark", () => { Box( STL, V( 4.6f, -5.75f, 1.9f ), V( 5.0f, -5.3f, 3.0f ) ); Cyl( STL, V( 2.2f, 5.75f, 1.55f ), V( 2.2f, 6.05f, 1.55f ), .8f, 24 ); Cyl( RUB, V( 2.2f, 5.8f, 1.55f ), V( 2.2f, 6f, 1.55f ), .84f, 24 ); } );
	Out( "Crane portal", crane, p => p + C );
	// ---- slewing part, built facing +x, then turned towards the water
	float slew = -52 * MathF.PI / 180, cs = MathF.Cos( slew ), sn = MathF.Sin( slew ); Vector3 Turn( Vector3 p ) => C + V( p.x * cs - p.y * sn, p.x * sn + p.y * cs, p.z );
	In( "blue", () => { foreach ( int s in new[] { -1, 1 } ) { IBeam( STL, V( -7.2f, s * 1.5f, 12.13f ), V( 3.4f, s * 1.5f, 12.13f ), Vector3.Up, .46f, .32f, .02f, .03f ); IBeam( STL, V( -6.6f, s * 2.62f, 12.2f ), V( 3.3f, s * 2.62f, 12.2f ), Vector3.Up, .3f, .14f ); } for ( float x = -6.5f; x < 3.4f; x += 1.4f ) IBeam( STL, V( x, -2.6f, 12.22f ), V( x, 2.6f, 12.22f ), Vector3.Up, .24f, .14f ); Lathe( STL, V( 0, 0, 11.89f ), new[] { (0f, 0f), (1.8f, 0f), (1.7f, .22f), (0f, .22f) }, 28 ); } );
	In( "grey", () => { Box( STL, V( -6.7f, -2.7f, 12.36f ), V( 3.4f, 2.7f, 12.41f ) ); } );
	In( "cream", () => { // machinery house
		float x0 = -6.1f, x1 = .5f, y0 = -1.55f, y1 = 1.55f, z0 = 12.41f, z1 = 15.1f; Panel( COR, null, V( x0, y0, z0 ), V( 1, 0, 0 ), Vector3.Up, x1 - x0, z1 - z0 ); Panel( COR, null, V( x1, y1, z0 ), V( -1, 0, 0 ), Vector3.Up, x1 - x0, z1 - z0 ); Panel( COR, null, V( x1, y0, z0 ), V( 0, 1, 0 ), Vector3.Up, 3.1f, z1 - z0 ); Panel( COR, null, V( x0, y1, z0 ), V( 0, -1, 0 ), Vector3.Up, 3.1f, z1 - z0 );
		Face( COR, new[] { V( x1, y0, z1 ), V( x1, y1, z1 ), V( x1, 0, z1 + .55f ) } ); Face( COR, new[] { V( x0, y1, z1 ), V( x0, y0, z1 ), V( x0, 0, z1 + .55f ) } ); } );
	In( "roof", () => { foreach ( int s in new[] { -1, 1 } ) { var e = V( -6.35f, s * 1.8f, 15.03f ); OBox( COR, s < 0 ? e : e + V( 7.1f, 0, 0 ), V( s < 0 ? 7.1f : -7.1f, 0, 0 ), V( 0, -s * 1.8f, .64f ), V( 0, 0, .06f ) ); } Rod( STL, V( -6.35f, 0, 15.72f ), V( .75f, 0, 15.72f ), .3f, .06f ); } );
	In( "dark", () => { foreach ( int s in new[] { -1, 1 } ) { for ( int k = 0; k < 7; k++ ) { var o = V( -4.6f, s * 1.56f, 13.2f + k * .15f ); OBox( STL, s < 0 ? o + V( 0, -.09f, 0 ) : o + V( 1.4f, .09f, 0 ), V( s < 0 ? 1.4f : -1.4f, 0, 0 ), V( 0, -s * .09f, .1f ), V( 0, 0, .015f ) ); } } Box( STL, V( -2.2f, 1.55f, 12.45f ), V( -1.3f, 1.6f, 14.5f ) ); Cyl( STL, V( -3, -.7f, 15.3f ), V( -3, -.7f, 16.5f ), .12f, 12 ); } );
	In( "concd", () => { Box( ROU, V( -7.9f, -2.3f, 11.75f ), V( -6.72f, 2.3f, 13.6f ) ); } ); for ( int k = 0; k < 8; k++ ) { int K = k; In( k % 2 == 0 ? "yel" : "dark", () => Box( STL, V( -7.93f, -2.3f + K * .575f, 13.3f ), V( -7.9f, -2.3f + (K + 1) * .575f, 13.6f ) ) ); }
	Rail( "yel", V( 3.3f, 1.2f, 12.41f ), V( 3.3f, 2.62f, 12.41f ), V( -.2f, 2.62f, 12.41f ) ); Rail( "yel", V( -1f, 2.62f, 12.41f ), V( -6.6f, 2.62f, 12.41f ), V( -6.6f, -2.62f, 12.41f ), V( .9f, -2.62f, 12.41f ) ); Rail( "yel", V( 3.3f, -1.2f, 12.41f ), V( 3.3f, -2.3f, 12.41f ) );
	In( "yel", () => { foreach ( int s in new[] { -1, 1 } ) Rod( STL, V( -.6f + s * .24f, 2.75f, 10.56f ), V( -.6f + s * .24f, 2.75f, 13.4f ), .05f, .02f ); for ( float z = 10.8f; z < 12.4f; z += .3f ) Rod( STL, V( -.84f, 2.75f, z ), V( -.36f, 2.75f, z ), .028f ); } );
	// cab on the right-hand side, glazed on three sides and through the floor edge
	{ float x0 = 1.1f, x1 = 3.1f, y0 = -4.15f, y1 = -2.72f, z0 = 12.3f, zs = 13.15f, z1 = 14.65f, L = .35f;
		In( "cream", () => { Box( STL, V( x0 - .05f, y0 - .05f, z0 - .1f ), V( x1 + .05f, y1, z0 ) ); Box( STL, V( x0, y0, z0 ), V( x1, y0 + .05f, zs ) ); Box( STL, V( x1 - .05f, y0, z0 ), V( x1, y1, zs - .35f ) ); Box( STL, V( x0, y0, z0 ), V( x0 + .05f, y1, z1 ) ); Box( STL, V( x0 - .12f, y0 - .15f, z1 ), V( x1 + L + .25f, y1 + .1f, z1 + .1f ) ); Box( STL, V( x0 + .3f, y0 + .3f, z1 + .1f ), V( x0 + 1.1f, y1 - .4f, z1 + .4f ) ); } );
		In( "dark", () => { foreach ( float y in new[] { y0 + .03f, y1 - .03f } ) { Rod( STL, V( x1, y, zs - .35f ), V( x1 + L, y, z1 ), .07f ); Rod( STL, V( 2.1f, y, zs ), V( 2.1f, y, z1 ), .06f ); } Rod( STL, V( x1 + .06f, y0, zs - .02f ), V( x1 + .06f, y1, zs - .02f ), .05f ); Box( STL, V( 2.45f, y0 + .2f, z0 ), V( 2.9f, y1 - .2f, z0 + .75f ) ); Box( STL, V( 1.45f, -3.75f, z0 ), V( 1.95f, -3.15f, z0 + .45f ) ); Box( STL, V( 1.4f, -3.75f, z0 + .45f ), V( 1.52f, -3.15f, z0 + 1.2f ) ); } );
		In( "glass!", () => { Quad( GLS, V( x0, y0 + .02f, zs ), V( x1 + .11f, y0 + .02f, zs ), V( x1 + L, y0 + .02f, z1 ), V( x0, y0 + .02f, z1 ) ); Quad( GLS, V( x1, y0, zs - .35f ), V( x1, y1, zs - .35f ), V( x1 + L, y1, z1 ), V( x1 + L, y0, z1 ) ); Quad( GLS, V( x1 + .11f, y1 - .02f, zs ), V( x0 + .9f, y1 - .02f, zs ), V( x0 + .9f, y1 - .02f, z1 ), V( x1 + L, y1 - .02f, z1 ) ); } );
		In( "blue", () => { foreach ( float x in new[] { x0 + .2f, x1 - .3f } ) Rod( STL, V( x, y0 + .1f, z0 - .16f ), V( x, -1.5f, z0 - .16f ), .14f, .14f ); } ); }
	// A-frame
	var apex = new[] { V( -.9f, -.75f, 22.6f ), V( -.9f, .75f, 22.6f ) };
	In( "blue", () =>
	{
		for ( int i = 0; i < 2; i++ ) { float y = i == 0 ? -2.05f : 2.05f; var f = V( 2.1f, y, 12.4f ); var b = V( -5.9f, y, 12.4f ); var a = apex[i]; Prism( STL, Rect( .36f, .3f ), f, a ); Prism( STL, Rect( .26f, .26f ), b, a ); foreach ( float t in new[] { .3f, .6f } ) { Rod( STL, Vector3.Lerp( f, a, t ), Vector3.Lerp( b, a, t ), .13f ); } Rod( STL, Vector3.Lerp( b, a, .3f ), Vector3.Lerp( f, a, .6f ), .1f ); Box( STL, f - V( .35f, .22f, .02f ), f + V( .35f, .22f, .06f ) ); Box( STL, b - V( .35f, .22f, .02f ), b + V( .35f, .22f, .06f ) ); }
		foreach ( float t in new[] { .3f, .6f, .85f } ) { Vector3 F( int s ) => Vector3.Lerp( V( 2.1f, s * 2.05f, 12.4f ), apex[s < 0 ? 0 : 1], t ); Vector3 B( int s ) => Vector3.Lerp( V( -5.9f, s * 2.05f, 12.4f ), apex[s < 0 ? 0 : 1], t ); Rod( STL, F( -1 ), F( 1 ), .14f ); Rod( STL, B( -1 ), B( 1 ), .12f ); if ( t < .8f ) { Rod( STL, B( -1 ), Vector3.Lerp( V( -5.9f, 2.05f, 12.4f ), apex[1], t + .28f ), .08f ); } }
		Box( STL, V( -1.25f, -.95f, 22.45f ), V( -.55f, .95f, 22.6f ) );
	} );
	In( "dark", () => { Cyl( STL, V( -.9f, -.95f, 22.95f ), V( -.9f, .95f, 22.95f ), .09f ); for ( int k = 0; k < 5; k++ ) { float y = -.7f + k * .35f; Cyl( STL, V( -.9f, y - .06f, 22.95f ), V( -.9f, y + .06f, 22.95f ), .42f, 20 ); } Cyl( STL, V( 3.2f, -1f, 12.85f ), V( 3.2f, 1f, 12.85f ), .12f ); } );
	In( "blue", () => { foreach ( int s in new[] { -1, 1 } ) { foreach ( int e in new[] { -1, 1 } ) Box( STL, V( 2.85f, s * .85f + e * .14f - .03f, 12.3f ), V( 3.55f, s * .85f + e * .14f + .03f, 13.1f ) ); Rod( STL, V( -.9f, s * .9f, 22.55f ), V( -.9f, s * .9f, 23.1f ), .3f, .06f ); } } );
	// lattice jib
	float th = 49 * MathF.PI / 180; var piv = V( 3.2f, 0, 12.85f ); var ju = V( MathF.Cos( th ), 0, MathF.Sin( th ) ); var jw = V( -MathF.Sin( th ), 0, MathF.Cos( th ) ); const float JL = 31;
	(float hy, float hw) Sec( float s ) => s < 5.5f ? (.85f, MathX.Lerp( .08f, .8f, s / 5.5f )) : s < 21 ? (.85f, .8f) : (MathX.Lerp( .85f, .34f, (s - 21) / 10 ), MathX.Lerp( .8f, .3f, (s - 21) / 10 ));
	Vector3 J( float s, int a, int b ) { var (hy, hw) = Sec( s ); return piv + ju * s + V( 0, a * hy, 0 ) + jw * (b * hw); }
	In( "blue", () =>
	{
		foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) { float[] st = { 0, 5.5f, 13, 21, JL }; for ( int i = 0; i < 4; i++ ) Cyl( STL, J( st[i], a, b ), J( st[i + 1], a, b ), .085f, 8 ); }
		int N = 20; for ( int i = 0; i < N; i++ )
		{
			float s = JL * i / N, e = JL * (i + 1) / N; bool odd = i % 2 == 1;
			foreach ( int a in new[] { -1, 1 } ) { if ( i > 0 ) { Rod( STL, J( s, a, -1 ), J( s, a, 1 ), .065f ); Rod( STL, J( s, -1, a ), J( s, 1, a ), .065f ); } Rod( STL, J( s, a, odd ? 1 : -1 ), J( e, a, odd ? -1 : 1 ), .06f ); Rod( STL, J( s, odd ? 1 : -1, a ), J( e, odd ? -1 : 1, a ), .06f ); }
		}
		foreach ( int a in new[] { -1, 1 } ) { var c = piv + ju * (JL + .2f) + V( 0, a * .38f, 0 ); OBox( STL, c - ju * .7f - jw * .45f - V( 0, .02f, 0 ), ju * 1.5f, jw * .9f, V( 0, -.04f, 0 ) ); }
	} );
	var tip = piv + ju * (JL + .5f); In( "dark", () => { foreach ( int a in new[] { -1, 1 } ) Cyl( STL, tip + V( 0, a * .16f - .06f, 0 ), tip + V( 0, a * .16f + .06f, 0 ), .42f, 20 ); Cyl( STL, tip - V( 0, .42f, 0 ), tip + V( 0, .42f, 0 ), .07f ); } );
	float hook = 8.4f; In( "rope~", () =>
	{
		foreach ( float y in new[] { -.62f, -.35f, .35f, .62f } ) Rod( STL, V( -.9f, y, 23.35f ), piv + ju * 28.5f + jw * .5f + V( 0, y * .6f, 0 ), .04f );
		foreach ( int a in new[] { -1, 1 } ) { Rod( STL, V( -.9f, a * .16f, 23.37f ), tip + jw * .42f + V( 0, a * .16f, 0 ), .035f ); Rod( STL, tip + V( .42f, a * .16f, 0 ), V( tip.x + .42f, a * .16f, hook + 1f ), .035f ); Rod( STL, V( -.9f, a * .3f, 23.1f ), V( -3.4f, a * .3f, 15.5f ), .035f ); }
	} );
	float hx = tip.x + .42f; In( "yel", () => { foreach ( int a in new[] { -1, 1 } ) Box( STL, V( hx - .4f, a * .26f - .03f, hook + .1f ), V( hx + .4f, a * .26f + .03f, hook + 1.15f ) ); Box( STL, V( hx - .3f, -.24f, hook ), V( hx + .3f, .24f, hook + .25f ) ); } );
	In( "dark", () => { Cyl( STL, V( hx, -.22f, hook + .72f ), V( hx, .22f, hook + .72f ), .33f, 18 ); Cyl( STL, V( hx, 0, hook ), V( hx, 0, hook - .3f ), .08f ); Vector3 K( int k ) { float a = MathF.PI * (.5f - k * .19f); return V( hx + MathF.Cos( a ) * .22f, 0, hook - .52f + MathF.Sin( a ) * .22f ); } for ( int k = 0; k < 7; k++ ) Rod( STL, K( k ), K( k + 1 ), .11f, .1f ); } );
	Out( "Crane jib", crane, Turn );
	foreach ( int s in new[] { -1, 1 } ) Text( "SABLE No.2", Turn( V( -1.6f, s * 1.66f, 14.75f ) ), -52 + (s < 0 ? -90 : 90), .42f, new Color( .1f, .16f, .2f ), crane );
	Text( "SWL 12t", C + V( 0, 5.33f, 1.52f ), 90, .4f, Color.White, crane ); Text( "SWL 12t", C + V( 0, -5.33f, 1.52f ), -90, .4f, Color.White, crane );
}

// ======================================================================= transit shed (x 132..172, y -980..-962)
var shed = Grp( "Transit Shed 1" ); const float F = D + 1.1f, EV = F + 6, SX0 = 132, SX1 = 172, SY0 = -980, SY1 = -962, RISE = 4.2f; {
	int[] sD = { 2, 5 }, nD = { 2, 4, 6 }; const float T = .34f;
	(float, float, float, float) Op( int bay, bool door, float len = 0 ) { float c = bay * 5 + 2.5f; return door ? (c - 1.8f, c + 1.8f, 1.4f, 5.4f) : (c - 1.1f, c + 1.1f, 3.3f, 5.9f); }
	var sOp = Enumerable.Range( 0, 8 ).Select( b => Op( b, sD.Contains( b ) ) ).ToArray(); var nOp = Enumerable.Range( 0, 8 ).Select( b => Op( 7 - b, nD.Contains( 7 - b ) ) ).Select( o => o ).ToArray();
	nOp = Enumerable.Range( 0, 8 ).Select( b => { float c = 40 - (b * 5 + 2.5f); return nD.Contains( b ) ? (c - 1.8f, c + 1.8f, 1.4f, 5.4f) : (c - 1.1f, c + 1.1f, b < 2 ? 2.4f : 3.3f, b < 2 ? 4.0f : 5.9f); } ).ToArray();
	float z0 = D - .3f, H = EV - z0; var eOp = new[] { (6.6f, 11.4f, 1.4f, 6.3f), (2.2f, 4.2f, 3.3f, 5.9f), (13.8f, 15.8f, 3.3f, 5.9f) }; var wOp = new[] { (8.4f, 9.6f, 1.4f, 3.6f), (3f, 5.2f, 2.4f, 4f), (12.6f, 14.8f, 3.3f, 5.9f) }; // 1.4 = floor level above the wall base
	In( "raw", () =>
	{
		Wall( BRK, BRK, new( SX0, SY0 ), new( SX1, SY0 ), z0, EV, T, sOp ); Wall( BRK, BRK, new( SX1, SY1 ), new( SX0, SY1 ), z0, EV, T, nOp ); Wall( BRK, BRK, new( SX1, SY0 ), new( SX1, SY1 ), z0, EV, T, eOp ); Wall( BRK, BRK, new( SX0, SY1 ), new( SX0, SY0 ), z0, EV, T, wOp );
		foreach ( var (x, xi) in new[] { (SX1, SX1 - T), (SX0, SX0 + T) } ) { var a = new[] { V( x, SY0, EV ), V( x, SY1, EV ), V( x, (SY0 + SY1) / 2, EV + RISE + .1f ) }; var b = a.Select( p => p.WithX( xi ) ).Reverse().ToArray(); Face( BRK, x > 150 ? a : a.Reverse().ToArray() ); Face( BRK, x > 150 ? b : b.Reverse().ToArray() ); }
		for ( int i = 0; i <= 8; i++ ) { float x = SX0 + i * 5, w = i is 0 or 8 ? .5f : .3f; foreach ( var (y, s) in new[] { (SY0, -1), (SY1, 1) } ) { Box( BRK, V( x - w, MathF.Min( y, y + s * .14f ), z0 ), V( x + w, MathF.Max( y, y + s * .14f ), EV - .4f ) ); if ( i is > 0 and < 8 ) { float yi = y - s * T; Box( BRK, V( x - .3f, MathF.Min( yi, yi - s * .22f ), F ), V( x + .3f, MathF.Max( yi, yi - s * .22f ), EV - .15f ) ); } } }
		foreach ( var (y, s) in new[] { (SY0, -1), (SY1, 1) } ) for ( int k = 0; k < 3; k++ ) Box( BRK, V( SX0 - .02f, MathF.Min( y, y + s * (.06f + k * .05f) ), EV - .4f + k * .13f ), V( SX1 + .02f, MathF.Max( y, y + s * (.06f + k * .05f) ), EV - .27f + k * .13f ) );
		foreach ( var (x, s) in new[] { (SX0, -1), (SX1, 1) } ) foreach ( float y in new[] { SY0 + .35f, -975.5f, -966.5f, SY1 - .35f } ) Box( BRK, V( MathF.Min( x, x + s * .14f ), y - .35f, z0 ), V( MathF.Max( x, x + s * .14f ), y + .35f, EV - .1f ) );
	} );
	In( "conc", () =>
	{
		void Belt( float zb, float zt, float o, (float, float)[] cs2, (float, float)[] cn, (float, float)[] ce, (float, float)[] cw )
		{
			void Seg( float a, float b, (float, float)[] cut, Action<float, float> d ) { float at = a; foreach ( var (p, q) in cut.OrderBy( c => c.Item1 ).Append( (b, b) ) ) { if ( p - at > .05f ) d( at, p ); at = q; } }
			Seg( SX0 - o, SX1 + o, cs2, ( a, b ) => Box( ROU, V( a, SY0 - o, zb ), V( b, SY0, zt ) ) ); Seg( SX0 - o, SX1 + o, cn, ( a, b ) => Box( ROU, V( a, SY1, zb ), V( b, SY1 + o, zt ) ) ); Seg( SY0, SY1, ce, ( a, b ) => Box( ROU, V( SX1, a, zb ), V( SX1 + o, b, zt ) ) ); Seg( SY0, SY1, cw, ( a, b ) => Box( ROU, V( SX0 - o, a, zb ), V( SX0, b, zt ) ) );
		}
		Belt( D - .4f, F, .2f, Array.Empty<(float, float)>(), Array.Empty<(float, float)>(), Array.Empty<(float, float)>(), Array.Empty<(float, float)>() );
		// lintels and sills
		void Trim( Vector3 o, Vector3 ux, (float a, float b, float c, float d)[] op ) { var n = Vector3.Cross( ux, Vector3.Up ); foreach ( var (a, b, c, d) in op ) { OBox( ROU, o + ux * (a - .25f) + Vector3.Up * d - n * .1f, ux * (b - a + .5f), Vector3.Up * .28f, n * .16f ); if ( c > 1.5f ) OBox( ROU, o + ux * (a - .1f) + Vector3.Up * (c - .12f) - n * .12f, ux * (b - a + .2f), Vector3.Up * .12f, n * .2f ); } }
		Trim( V( SX0, SY0, z0 ), V( 1, 0, 0 ), sOp ); Trim( V( SX1, SY1, z0 ), V( -1, 0, 0 ), nOp ); Trim( V( SX1, SY0, z0 ), V( 0, 1, 0 ), eOp ); Trim( V( SX0, SY1, z0 ), V( 0, -1, 0 ), wOp );
		// docks, steps, vehicle ramp
		Box( ROU, V( 137, SY1 + .14f, D - .4f ), V( 169, -958.6f, F ) ); Box( ROU, V( 138, -982.6f, D - .4f ), V( 164, SY0 - .14f, F ) );
		for ( int k = 0; k < 6; k++ ) { float t = F - (k + 1) * .157f; Box( ROU, V( 169 + k * .3f, -961.8f, D - .3f ), V( 169.3f + k * .3f, -960.2f, t ) ); Box( ROU, V( 137.7f - k * .3f, -982.6f, D - .3f ), V( 138 - k * .3f, -981f, t ) ); Box( ROU, V( SX0 - 1.5f - k * .3f, -971.9f, D - .3f ), V( SX0 - 1.2f - k * .3f, -970.1f, t ) ); }
		Box( ROU, V( SX0 - 1.2f, -971.9f, D - .3f ), V( SX0 - .2f, -970.1f, F ) );
		float rx = SX1 + 10.5f; foreach ( float y in new[] { -974.05f, -968.35f } ) { float y0 = y, y1 = y + .4f; Quad( ROU, V( SX1 + .2f, y0, F + .12f ), V( rx, y0, D + .12f ), V( rx, y1, D + .12f ), V( SX1 + .2f, y1, F + .12f ) ); Face( ROU, new[] { V( SX1 + .2f, y0, D - .2f ), V( rx, y0, D - .2f ), V( rx, y0, D + .12f ), V( SX1 + .2f, y0, F + .12f ) } ); Face( ROU, new[] { V( SX1 + .2f, y1, F + .12f ), V( rx, y1, D + .12f ), V( rx, y1, D - .2f ), V( SX1 + .2f, y1, D - .2f ) } ); Quad( ROU, V( rx, y0, D - .2f ), V( rx, y1, D - .2f ), V( rx, y1, D + .12f ), V( rx, y0, D + .12f ) ); }
		Quad( CON, V( SX1 - .05f, -973.65f, F + .003f ), V( rx, -973.65f, D + .004f ), V( rx, -968.35f, D + .004f ), V( SX1 - .05f, -968.35f, F + .003f ) );
	} );
	In( "slab", () => Box( CPO, V( SX0 + .05f, SY0 + .05f, D - .2f ), V( SX1 - .05f, SY1 - .05f, F ) ) );
	for ( float x = SX0 + 5; x < SX1; x += 5 ) Line( "joint~!", x, SY0 + .4f, x, SY1 - .4f, .025f, F + .012f ); Line( "joint~!", SX0 + .4f, -971, SX1 - .4f, -971, .025f, F + .012f );
	foreach ( float y in new[] { -978.2f, -969.2f } ) if ( y < -970 ) Line( "yellow~!", 133, y, 171, y, .15f, F + .02f ); Line( "yellow~!", 142.6f, -963.9f, 171, -963.9f, .15f, F + .02f );
	foreach ( var (x0, x1, y) in new[] { (137f, 169f, -958.68f), (138f, 164f, -982.52f) } ) { Line( "yellow~!", x0, y, x1, y, .15f, F + .022f ); }
	Out( "Shed walls", shed );
	// windows
	foreach ( var (a, b, c, d) in sOp.Where( o => o.Item3 > 1.5f ) ) Window( V( SX0 + a, SY0, z0 + c ), V( 1, 0, 0 ), b - a, d - c, 4, 5, .14f, "green" ); foreach ( var (a, b, c, d) in nOp.Where( o => o.Item3 > 1.5f ) ) Window( V( SX1 - a, SY1, z0 + c ), V( -1, 0, 0 ), b - a, d - c, 4, d - c < 2 ? 3 : 5, .14f, "green" );
	foreach ( var (a, b, c, d) in eOp.Where( o => o.Item3 > 1.5f ) ) Window( V( SX1, SY0 + a, z0 + c ), V( 0, 1, 0 ), b - a, d - c, 4, 5, .14f, "green" ); foreach ( var (a, b, c, d) in wOp.Where( o => o.Item3 > 1.5f ) ) Window( V( SX0, SY1 - a, z0 + c ), V( 0, -1, 0 ), b - a, d - c, 4, d - c < 2 ? 3 : 5, .14f, "green" );
	Out( "Shed windows", shed );
	// roof: sheets with rooflight strips on alternate bays, purlins, trusses
	float half = (SY1 - SY0) / 2, slope = MathF.Sqrt( half * half + RISE * RISE ), ym = (SY0 + SY1) / 2; var holes = new[] { 1, 3, 5, 7 }.Select( b => (b * 5 - 5 + 1.75f + .4f, b * 5 - 5 + 3.25f + .4f, 2.6f, 8.2f) ).ToArray();
	foreach ( int s in new[] { -1, 1 } )
	{
		var up = V( 0, -s * half, RISE ).Normal; var ux = V( -s, 0, 0 ); var n = Vector3.Cross( ux, up ); var o = V( s < 0 ? SX0 - .4f : SX1 + .4f, s < 0 ? SY0 : SY1, EV + .3f ) - up * .55f; float W2 = SX1 - SX0 + .8f, SL = slope + .55f;
		In( "roof", () => { Panel( COR, COR, o, ux, up, W2, SL, .06f, holes, STL ); OBox( STL, o - n * .06f - up * .01f, ux * W2, up * .012f, n * .062f ); } );
		In( "glass!", () => { foreach ( var (a, b, c, d) in holes ) { Vector3 P( float u, float v ) => o + ux * u + up * v - n * .02f; Quad( GLS, P( a, c ), P( b, c ), P( b, d ), P( a, d ) ); Quad( GLS, P( a, d ), P( b, d ), P( b, c ), P( a, c ) ); } } );
		In( "grey", () => { foreach ( var (a, b, c, d) in holes ) for ( float v = c; v <= d + .01f; v += (d - c) / 4 ) { var p = o + ux * a + up * v - n * .05f; OBox( STL, p, ux * (b - a), up * .05f, n * .06f ); } } );
		In( "cream", () => { for ( int k = 0; k < 6; k++ ) { var a = V( SX0 + .1f, s < 0 ? SY0 : SY1, EV + .3f ) + up * (.45f + k * (slope - .7f) / 5) - n * (s < 0 ? .16f : .16f); IBeam( STL, a, a.WithX( SX1 - .1f ), n, .18f, .1f, .012f, .014f ); } } );
		// gutter and downpipes
		In( "dark", () => { float y = (s < 0 ? SY0 : SY1) + s * .56f, z = EV - .02f; Vector3 G( float x, float a ) => V( x, y + MathF.Cos( a ) * .1f, z + MathF.Sin( a ) * .1f ); for ( int k = 0; k < 6; k++ ) { float a0 = MathF.PI + k * MathF.PI / 6, a1 = a0 + MathF.PI / 6; Quad( STL, G( SX0 - .4f, a0 ), G( SX0 - .4f, a1 ), G( SX1 + .4f, a1 ), G( SX1 + .4f, a0 ) ); Quad( STL, G( SX1 + .4f, a0 ), G( SX1 + .4f, a1 ), G( SX0 - .4f, a1 ), G( SX0 - .4f, a0 ) ); } foreach ( float x in new[] { SX0 + .75f, SX0 + 20.6f, SX1 - .75f } ) { float yw = (s < 0 ? SY0 : SY1) + s * .24f; Cyl( STL, V( x, y, z - .08f ), V( x, yw, z - .55f ), .05f, 10 ); Cyl( STL, V( x, yw, z - .5f ), V( x, yw, (x is > 137 and < 169 ? F : D) + .05f ), .05f, 10 ); } } );
	}
	In( "roof", () => { foreach ( int s in new[] { -1, 1 } ) { var a = V( SX0 - .42f, ym, EV + .3f + RISE + .05f ); var up = V( 0, s * .4f, -.4f * RISE / half ); if ( s < 0 ) Quad( STL, a + up, a + up + V( 40.84f, 0, 0 ), a + V( 40.84f, 0, 0 ), a ); else Quad( STL, a, a + V( 40.84f, 0, 0 ), a + up + V( 40.84f, 0, 0 ), a + up ); } } );
	In( "conc", () => { foreach ( float x in new[] { SX0, SX1 } ) foreach ( int s in new[] { -1, 1 } ) { var a = V( x, ym + s * (half + .3f), EV + .16f ); var b = V( x, ym, EV + RISE + .46f ); Prism( ROU, Rect( .46f, .14f ), a + V( 0, 0, .12f ), b + V( 0, 0, .0f ) ); } } );
	In( "cream", () =>
	{
		for ( int i = 1; i < 8; i++ )
		{
			float x = SX0 + i * 5, zb = EV - .02f, y0 = SY0 + T, y1 = SY1 - T, hs = (y1 - y0) / 2; var ap = V( x, ym, zb + RISE - .02f );
			Rod( STL, V( x, y0, zb ), V( x, y1, zb ), .13f, .1f );
			foreach ( int s in new[] { -1, 1 } )
			{
				var e = V( x, ym + s * hs, zb + .05f ); Rod( STL, e, ap, .13f, .14f ); Vector3 Tp( float t ) => Vector3.Lerp( e, ap, t ); Vector3 Bt( float t ) => V( x, ym + s * hs * (1 - t), zb );
				Rod( STL, Tp( .33f ), Bt( .33f ), .07f ); Rod( STL, Bt( .33f ), Tp( .66f ), .08f ); Rod( STL, Tp( .66f ), Bt( .66f ), .07f ); Rod( STL, Bt( .66f ), ap, .08f );
				foreach ( var q in new[] { Bt( .33f ), Bt( .66f ), Tp( .33f ), Tp( .66f ) } ) Box( STL, q - V( .012f, .2f, .13f ), q + V( .012f, .2f, .13f ) ); Box( STL, V( x - .2f, MathF.Min( e.y, e.y - s * .24f ), zb - .13f ), V( x + .2f, MathF.Max( e.y, e.y - s * .24f ), zb - .05f ) );
			}
			Rod( STL, V( x, ym, zb ), ap, .07f ); Box( STL, ap - V( .015f, .3f, .3f ), ap + V( .015f, .3f, .02f ) );
		}
		foreach ( var (a, b) in new[] { (1, 2), (6, 7) } ) foreach ( int s in new[] { -1, 1 } ) { Vector3 Q( int i, float t ) => V( SX0 + i * 5, ym + s * 8.6f * (1 - t), EV + .06f + RISE * t ); Rod( STL, Q( a, 0 ), Q( b, .5f ), .04f ); Rod( STL, Q( b, 0 ), Q( a, .5f ), .04f ); }
		foreach ( float y in new[] { ym - 2.9f, ym + 2.9f } ) Rod( STL, V( SX0 + T, y, EV - .02f ), V( SX1 - T, y, EV - .02f ), .08f );
	} );
	Out( "Shed roof", shed );
	// doors. Sliding leaves on the quay side, roller shutters on the truck side, big shutter on the ramp
	void Leaf( float x, float y, int s )
	{ In( "green", () => { float w = 3.9f, h = 4.15f, z = F + .03f; Box( COR, V( x, y - .03f, z ), V( x + w, y + .03f, z + h ) ); foreach ( float yy in new[] { y - .055f, y + .055f } ) { void B( Vector3 a, Vector3 b ) => Rod( STL, a, b, .05f, .14f ); B( V( x, yy, z + .07f ), V( x + w, yy, z + .07f ) ); B( V( x, yy, z + h - .07f ), V( x + w, yy, z + h - .07f ) ); B( V( x, yy, z + h / 2 ), V( x + w, yy, z + h / 2 ) ); foreach ( float u in new[] { .07f, w - .07f } ) Rod( STL, V( x + u, yy, z ), V( x + u, yy, z + h ), .05f, .14f ); Rod( STL, V( x + .1f, yy, z + .1f ), V( x + w - .1f, yy, z + h / 2 ), .04f, .1f ); } } ); In( "dark", () => { foreach ( float u in new[] { .6f, 3.3f } ) { Box( STL, V( x + u - .05f, y - .02f, F + 4.15f ), V( x + u + .05f, y + .02f, F + 4.42f ) ); Cyl( STL, V( x + u, y - .05f, F + 4.42f ), V( x + u, y + .05f, F + 4.42f ), .08f ); } Box( STL, V( x + (s > 0 ? .25f : 3.55f), y - .13f, F + 1.0f ), V( x + (s > 0 ? .3f : 3.6f), y - .06f, F + 1.4f ) ); } ); }
	foreach ( int b in sD ) { float c = SX0 + b * 5 + 2.5f, y = SY0 - .34f; bool open = b == 5; In( "dark", () => { Box( STL, V( c - 2.1f, y - .05f, F + 4.42f ), V( c + 6.2f, y + .05f, F + 4.56f ) ); for ( float x = c - 1.9f; x < c + 6.2f; x += 1.6f ) Box( STL, V( x - .04f, y, F + 4.5f ), V( x + .04f, SY0, F + 4.62f ) ); } ); Leaf( open ? c + 2.05f : c - 1.0f + .6f, y, 1 ); }
	foreach ( int b in nD ) Roller( V( SX0 + b * 5 + 4.3f, SY1, F ), V( -1, 0, 0 ), 3.6f, 4f, b == 4 ? .02f : b == 2 ? .82f : .9f ); Roller( V( SX1, SY0 + 6.6f, F ), V( 0, 1, 0 ), 4.8f, 4.9f, .9f );
	// dock bumpers, levellers, canopy
	In( "rubber", () => { foreach ( int b in nD ) foreach ( int s in new[] { -1, 1 } ) { float x = SX0 + b * 5 + 2.5f + s * 1.35f; Box( RUB, V( x - .13f, -958.6f, F - .55f ), V( x + .13f, -958.44f, F - .05f ) ); } } );
	In( "grey", () => { foreach ( int b in nD ) { float x = SX0 + b * 5 + 2.5f; Box( STL, V( x - 1.05f, -960.9f, F - .02f ), V( x + 1.05f, -958.56f, F + .015f ) ); } Box( STL, V( 137, -958.6f, F - .12f ), V( 169, -958.57f, F + .002f ) ); } );
	In( "roof", () => { OBox( COR, V( 136.4f, SY1, F + 5.0f ), V( 33.2f, 0, 0 ), V( 0, 3.9f, -.35f ), V( 0, 0, .05f ) ); } );
	In( "cream", () => { for ( int i = 1; i <= 7; i++ ) { float x = SX0 + i * 5; IBeam( STL, V( x, SY1, F + 4.86f ), V( x, SY1 + 3.75f, F + 4.52f ), Vector3.Up, .2f, .12f ); Cyl( STL, V( x, SY1 + .1f, EV - .5f ), V( x, SY1 + 3.4f, F + 4.65f ), .035f, 8 ); } foreach ( float y in new[] { 1.2f, 2.5f, 3.72f } ) Rod( STL, V( 136.4f, SY1 + y, F + 4.96f - y * .09f ), V( 169.6f, SY1 + y, F + 4.96f - y * .09f ), .08f, .1f ); Box( STL, V( 136.4f, SY1 + 3.88f, F + 4.42f ), V( 169.6f, SY1 + 3.93f, F + 4.78f ) ); } );
	Rail( "yel", V( 169 - .06f, -960.15f, F ), V( 168.94f, -958.7f, F ), V( 167.2f, -958.7f, F ) ); Rail( "yel", V( 137.06f, SY1 + .3f, F ), V( 137.06f, -958.7f, F ), V( 142.2f, -958.7f, F ) ); Rail( "yel", V( 163.94f, SY0 - .5f, F ), V( 163.94f, -982.5f, F ), V( 161.6f, -982.5f, F ) ); Rail( "yel", V( SX0 - 1.15f, -971.85f, F ), V( SX0 - .25f, -971.85f, F ) ); Rail( "yel", V( SX0 - 1.15f, -970.15f, F ), V( SX0 - .25f, -970.15f, F ) );
	Out( "Shed doors and dock", shed );
	// office, north-west corner
	{ float x1 = 141.8f, y0 = -967.6f, z1 = F + 2.9f;
		In( "raw", () => { Wall( BLK, PLA, new( SX0 + T, y0 ), new( x1, y0 ), F, z1, .15f, new[] { (6.4f, 7.5f, 0f, 2.2f), (1.4f, 5f, 1f, 2.2f) }, BLK ); Wall( BLK, PLA, new( x1, y0 ), new( x1, SY1 - T ), F, z1, .15f, new[] { (1.4f, 3.8f, 1f, 2.2f) }, BLK ); Quad( TIL, V( SX0 + T, y0 + .15f, F + .012f ), V( x1 - .15f, y0 + .15f, F + .012f ), V( x1 - .15f, SY1 - T, F + .012f ), V( SX0 + T, SY1 - T, F + .012f ) ); } );
		In( "cream", () => { Box( PNT, V( SX0 + T, y0 - .1f, z1 ), V( x1 + .1f, SY1 - T, z1 + .14f ) ); Box( STL, V( SX0 + T + 6.36f, y0 - .02f, F ), V( SX0 + T + 6.42f, y0 + .17f, F + 2.22f ) ); Box( STL, V( SX0 + T + 7.48f, y0 - .02f, F ), V( SX0 + T + 7.54f, y0 + .17f, F + 2.22f ) ); Box( STL, V( SX0 + T + 6.36f, y0 - .02f, F + 2.18f ), V( SX0 + T + 7.54f, y0 + .17f, F + 2.26f ) ); } );
		Window( V( SX0 + T + 1.4f, y0, F + 1 ), V( 1, 0, 0 ), 3.6f, 1.2f, 3, 1, .06f, "grey" ); Window( V( x1, y0 + 1.4f, F + 1 ), V( 0, 1, 0 ), 2.4f, 1.2f, 2, 1, .06f, "grey" ); Out( "Shed office", shed );
		Put( "metaldoor02a", V( SX0 + T + 6.42f, y0 + .18f, F + .02f ), 180 + 80, shed, .8f, null, true, new Color( .3f, .4f, .45f ) );
		Put( "office_desk", V( 134.2f, -963.6f, F + .012f ), 90, shed ); Put( MONI, V( 134.2f, -963.35f, F + .825f ), -90, shed ); Put( CHAIR, V( 134.3f, -964.7f, F + .012f ), 90, shed ); Put( LOCK, V( 136.85f, -962.62f, F + .012f ), -90, shed ); Put( "modern_shelving_a6", V( 141.6f, -965.2f, F + .012f ), 180, shed ); Put( EXT, V( 140.3f, -967.71f, F + 1f ), 90, shed ); Put( "warehousenoticesign", V( 133f, -967.63f, F + 1.75f ), -90, shed ); Put( "toolchest", V( 132.75f, -966.2f, F + .012f ), 0, shed );
		foreach ( float x in new[] { 135f, 139f } ) Lit( Put( STRIP, V( x, -965, z1 - .005f ), 0, shed, 1, Rotation.From( 0, 0, 180 ), false ) ); Lamp( V( 137, -965, z1 - .7f ), 7, new Color( 1f, .93f, .8f ) * 1.6f, shed );
	}
	for ( int i = 1; i < 8; i += 2 ) foreach ( int s in new[] { -1, 1 } ) { Lit( Put( HBAY, V( SX0 + i * 5, ym + s * 4, EV - .1f ), 0, shed, 1, null, false ) ); } for ( int i = 0; i < 3; i++ ) Lamp( V( SX0 + 6.7f + i * 13.3f, ym, EV - 1.6f ), 19, new Color( 1f, .9f, .74f ) * 2.4f, shed );
	// goods left along the walls only: the middle stays clear
	foreach ( var (x, y, m, z) in new[] { (170.4f, -977f, PAL, 0f), (170.4f, -977f, CR1, .2f), (170.3f, -964f, PAL, 0f), (170.3f, -964f, PAL, .2f), (170.3f, -964f, PAL, .4f), (133.6f, -977.4f, CR2, 0f), (133.6f, -977.4f, CR1, 1.07f), (135.7f, -977.4f, CR1, 0f), (133.2f, -976.1f, DRUM, 0f), (133.2f, -975.2f, DRUM, 0f), (134f, -975.6f, DRUM, 0f) } ) Put( m, V( x, y, F + z ), rnd.Next( -6, 7 ), shed );
	Put( EXT, V( 167f, -962.45f, F + 1f ), 90, shed ); Put( "dangersign01", V( 171.6f, -967.4f, F + 1.8f ), 180, shed );
	foreach ( int b in nD ) { Lit( Put( WALLL, V( SX0 + b * 5, SY1 + .15f, F + 3.6f ), -90, shed, 1, null, false ) ); } foreach ( int b in sD ) Lit( Put( WALLL, V( SX0 + b * 5, SY0 - .15f, F + 3.6f ), 90, shed, 1, null, false ) );
	foreach ( int b in nD ) Text( (b / 2).ToString(), V( SX0 + b * 5 + 5.0f, SY1 + .16f, F + 3.0f ), 90, .8f, Color.White, shed );
	In( "blue", () => { Box( STL, V( 144.6f, SY0 - .22f, EV - 1.15f ), V( 155f, SY0 - .16f, EV - .45f ) ); Box( STL, V( SX1 + .15f, -973.6f, EV + .5f ), V( SX1 + .2f, -968.4f, EV + 1.7f ) ); } ); Out( "Shed signs", shed );
	Text( "PORT SABLE  TRANSIT SHED 1", V( 149.8f, SY0 - .24f, EV - .8f ), -90, .42f, Color.White, shed ); Text( "SHED 1", V( SX1 + .22f, -971, EV + 1.1f ), 0, .85f, Color.White, shed );
}

// ======================================================================= container yard
var yard = Grp( "Container Yard" ); int boxes = 0; {
	string Cn() => $"{W_}shipping_container/shipping_container_0{new[] { 3, 4, 6, 3, 4, 6 }[rnd.Next( 6 )]}.vmdl";
	void Stack( float cx, float cy, int n ) { for ( int k = 0; k < n; k++ ) { float g = .84f + (float)rnd.NextDouble() * .16f; Put( Cn(), V( cx + (float)(rnd.NextDouble() - .5) * .1f, cy + (float)(rnd.NextDouble() - .5) * .06f, D + .005f + k * 2.85f ), (rnd.Next( 2 ) * 180) + (float)(rnd.NextDouble() - .5) * .6f, yard, 1, null, true, new Color( g, g, g ) ); boxes++; } }
	int[,] A = { { 2, 3, 1 }, { 3, 3, 2 }, { 2, 2, 2 }, { 1, 2, 0 } }, B = { { 1, 0, 2 }, { 2, 2, 3 }, { 3, 2, 1 }, { 1, 1, 0 } }, E = { { 3, 2, 3, 1 }, { 2, 3, 2, 0 }, { 3, 1, 2, 2 }, { 0, 2, 1, 1 } }, G = { { 1, 2, 0, 2 }, { 0, 2, 1, 3 }, { 2, 1, 3, 2 }, { 1, 0, 2, 1 } };
	void Block( int[,] h, float x0, float y0, float dx ) { for ( int r = 0; r < 4; r++ ) for ( int c = 0; c < h.GetLength( 1 ); c++ ) Stack( x0 + c * dx, y0 - r * 2.62f, h[r, c] ); }
	Block( A, 200.3f, -871.8f, 7.9f ); Block( B, 200.3f, -903.4f, 7.9f ); Block( E, 234.5f, -871.8f, 7.9f ); Block( G, 234.5f, -903.4f, 7.9f );
	Stack( 277, -870, 2 ); Stack( 277, -873, 1 ); Put( BOXO, V( 277, -880, D + .005f ), 180, yard ); Put( PAL, V( 276.6f, -880.2f, D + .2f ), 4, yard ); Put( CART, V( 276.6f, -880.2f, D + .72f ), 8, yard );
	foreach ( var (t, x, y) in new[] { ("A", 194.8f, -876f), ("B", 194.8f, -907f), ("C", 229.8f, -876f), ("D", 229.8f, -907f) } ) { In( "grey", () => { Rod( STL, V( x, y, D ), V( x, y, D + 3.2f ), .09f ); } ); In( "yel", () => { Box( STL, V( x - .03f, y - .45f, D + 2.3f ), V( x + .03f, y + .45f, D + 3.2f ) ); } ); Text( t, V( x - .05f, y, D + 2.75f ), 180, .7f, new Color( .05f, .05f, .05f ), yard ); }
	// HGV waiting on the lane, trailer on the dock
	void Truck( float x, float y, float yaw, bool box ) { var r = Rotation.FromYaw( yaw ); var g = Put( "vista_truck", V( x, y, D + .02f ), yaw, yard ); Solid( g, V( -98, -46, 4 ), V( 98, 46, 118 ) ); Trailer( V( x, y, 0 ) - (r.Forward * 1.1f), yaw, box ); }
	void Trailer( Vector3 k, float yaw, bool box ) { var r = Rotation.FromYaw( yaw ); var g = Put( "vista_flatbed", V( k.x, k.y, D + .05f ), yaw, yard ); Solid( g, V( -369, -48, 28 ), V( 10, 48, 41 ) ); if ( box ) Put( Cn(), V( k.x, k.y, D + 1.1f ) - r.Forward * 5.6f, yaw, yard ); }
	Truck( 226, -893f, 180, true ); Trailer( V( 164.5f, -949.2f, 0 ), 90, false ); Truck( 144.5f, -949.2f, 90, true ); void Legs( Vector3 k ) => In( "dark", () => { foreach ( int s in new[] { -1, 1 } ) { Box( STL, V( k.x + s * .75f - .06f, k.y - 2.1f, D ), V( k.x + s * .75f + .06f, k.y - 1.98f, D + .8f ) ); Box( STL, V( k.x + s * .75f - .16f, k.y - 2.2f, D ), V( k.x + s * .75f + .16f, k.y - 1.88f, D + .03f ) ); } Rod( STL, V( k.x - .75f, k.y - 2.04f, D + .45f ), V( k.x + .75f, k.y - 2.04f, D + .45f ), .05f ); } ); Legs( V( 164.5f, -949.2f, 0 ) );
	// trailer park
	for ( int i = 0; i <= 12; i++ ) Line( "white~!", 236 + i * 3.6f, -939.5f, 236 + i * 3.6f, -926, .12f ); Line( "white~!", 236, -939.5f, 279.2f, -939.5f ); foreach ( var (i, b) in new[] { (0, true), (1, false), (4, true), (5, true), (9, false) } ) { var k = V( 237.8f + i * 3.6f, -927.6f, 0 ); Trailer( k, 90, b ); Legs( k ); }
	Out( "Yard markers", yard );
}

// ======================================================================= laydown, fuel tank, pipework
var lay = Grp( "Laydown and services" ); {
	foreach ( var (x, y, r) in new[] { (206f, -979f, 0f), (206.3f, -974.6f, 3f), (132.4f, -944f, 90f) } ) Put( "skip", V( x, y, D ), r, lay );
	for ( int i = 0; i < 5; i++ ) Put( "pipe_stack", V( 214f + i * .75f, -979, D ), 0, lay ); for ( int i = 0; i < 4; i++ ) Put( "square_metal_stack", V( 220 + i * .6f, -979, D ), 0, lay );
	for ( int i = 0; i < 3; i++ ) for ( int k = 0; k < 5 - i; k++ ) Put( PAL, V( 226.5f + i * 2.1f, -980.6f, D + k * .2f ), rnd.Next( -5, 6 ), lay );
	for ( int i = 0; i < 4; i++ ) { Put( "ibc_water_tank", V( 234.5f + i % 2 * 1.5f, -980.8f + i / 2 * 1.4f, D ), rnd.Next( -4, 5 ), lay ); Put( "bulkbaga2", V( 240 + i * 1.6f, -980.6f, D ), rnd.Next( 360 ), lay ); }
	for ( int i = 0; i < 9; i++ ) Put( DRUM, V( 248.5f + i % 3 * .82f, -981 + i / 3 * .82f, D ), rnd.Next( 360 ), lay ); Put( "plywood_stack", V( 223.6f, -978.6f, D ), 0, lay );
	// bunded fuel tank
	var c = V( 274, -968, D ); In( "conc", () => { Box( ROU, V( 267, -975, D - .1f ), V( 281, -974.75f, D + .95f ) ); Box( ROU, V( 267, -961.25f, D - .1f ), V( 281, -961, D + .95f ) ); Box( ROU, V( 267, -974.75f, D - .1f ), V( 267.25f, -961.25f, D + .95f ) ); Box( ROU, V( 280.75f, -974.75f, D - .1f ), V( 281, -961.25f, D + .95f ) ); Lathe( ROU, c, new[] { (4.6f, 0f), (4.6f, .3f), (0f, .3f) }, 32 ); } );
	In( "cream", () => { Lathe( STL, c + V( 0, 0, .3f ), new[] { (4f, 0f), (4f, 2.2f), (4.03f, 2.2f), (4.03f, 2.26f), (4f, 2.26f), (4f, 4.4f), (4.03f, 4.4f), (4.03f, 4.46f), (4f, 4.46f), (4f, 6.6f), (4.12f, 6.6f), (4.12f, 6.72f), (4f, 6.72f), (0f, 7.4f) }, 40 ); } );
	Ladder( "yel", c + V( -4.25f, 0, .3f ), c.z + 7.0f, V( -1, 0, 0 ), true, lay ); var rl = Enumerable.Range( 0, 17 ).Select( k => { float a = MathF.PI + .16f + k * (MathF.Tau - .32f) / 16; return c + V( MathF.Cos( a ) * 3.85f, MathF.Sin( a ) * 3.85f, 7.02f ); } ).ToArray(); Rail( "yel", rl );
	// fuel and water main on sleepers, tank to quay, with valves and hydrant risers
	In( "grey", () => { foreach ( var (dy, r, z) in new[] { (0f, .11f, .3f), (.42f, .08f, .27f) } ) { Cyl( STL, V( 200.2f, -983.2f + dy, D + z ), V( 274, -983.2f + dy, D + z ), r, 12 ); for ( float x = 206; x < 274; x += 6 ) Cyl( STL, V( x - .03f, -983.2f + dy, D + z ), V( x + .03f, -983.2f + dy, D + z ), r + .06f, 12 ); } Cyl( STL, V( 274, -983.2f, D + .3f ), V( 274, -971.9f, D + .3f ), .11f, 12 ); Cyl( STL, V( 200.2f, -983.2f, D + .3f ), V( 200.2f, -983.2f, D + 1.2f ), .11f, 12 ); Cyl( STL, V( 200.2f, -983.2f, D + 1.2f ), V( 196.9f, -983.2f, D + 1.2f ), .11f, 12 ); Cyl( STL, V( 200.2f, -982.78f, D + .27f ), V( 200.2f, -982.78f, D + .9f ), .08f, 12 ); } );
	In( "conc", () => { for ( float x = 203; x < 274; x += 4 ) Box( ROU, V( x - .12f, -983.6f, D ), V( x + .12f, -982.5f, D + .19f ) ); } );
	In( "red", () => { foreach ( float x in new[] { 212.5f, 246.5f, 271f } ) { Box( STL, V( x - .16f, -983.35f, D + .15f ), V( x + .16f, -983.05f, D + .55f ) ); Cyl( STL, V( x, -983.2f, D + .55f ), V( x, -983.2f, D + .85f ), .025f, 8 ); for ( int k = 0; k < 10; k++ ) { Vector3 Q( int j ) => V( x + MathF.Cos( j * MathF.Tau / 10 ) * .19f, -983.2f + MathF.Sin( j * MathF.Tau / 10 ) * .19f, D + .85f ); Rod( STL, Q( k ), Q( k + 1 ), .035f ); } Rod( STL, V( x - .19f, -983.2f, D + .85f ), V( x + .19f, -983.2f, D + .85f ), .025f ); } } );
	Put( "dangersign01", V( 266.96f, -968, D + .6f ), 180, lay ); Out( "Services", lay );
}

// ======================================================================= fence, gate, lighting, signs
var per = Grp( "Perimeter" ); {
	// Steel palisade: real pale geometry, so it stays see-through at any distance (the chain-link alpha mips turn solid)
	void Fence( float x0, float y0, float x1, float y1 ) { var a = V( x0, y0, D + .13f ); var b = V( x1, y1, D + .13f ); float L = (b - a).Length; int n = (int)MathF.Round( L / 3.2512f ); var d = (b - a).Normal; float yaw = MathF.Atan2( d.y, d.x ) * 180 / MathF.PI, s = L / n; for ( int i = 0; i <= n; i++ ) { { var p = a + d * (s * i); In( "grey", () => { Box( STL, p - V( .045f, .045f, .2f ), p + V( .045f, .045f, 2.5f ) ); } ); } if ( i < n ) { var g = Put( "metal_fence_panel", a + d * (s * (i + .5f)) + V( 0, 0, .04f ), yaw, per ); g.WorldScale = new Vector3( s / 3.2512f, 1, 1 ); } } }
	Fence( 127.88f, -861.9f, 168.3f, -861.9f ); Fence( 181.7f, -861.9f, 288.1f, -861.9f ); Fence( 288.1f, -861.9f, 288.1f, -984.1f ); Fence( 288.1f, -984.1f, 199.4f, -984.1f ); Fence( 127.88f, -987.9f, 127.88f, -861.9f ); Fence( 127.88f, -987.9f, 134.2f, -987.9f );
	// gate piers, tracked sliding gate standing open, barriers, gatehouse
	In( "conc", () => { foreach ( float x in new[] { 168.2f, 181.8f } ) { Box( BRK, V( x - .4f, -862.3f, D - .3f ), V( x + .4f, -861.5f, D + 2.9f ) ); Box( ROU, V( x - .5f, -862.4f, D + 2.9f ), V( x + .5f, -861.4f, D + 3.05f ) ); } } );
	In( "blue", () => { float y = -862.75f, z = D + .12f; foreach ( float h in new[] { 0f, 2.3f } ) Rod( STL, V( 182.6f, y, z + h + .04f ), V( 195.6f, y, z + h + .04f ), .09f ); for ( float x = 182.64f; x < 195.7f; x += .144f ) Rod( STL, V( x, y, z + .04f ), V( x, y, z + 2.3f ), .03f ); foreach ( float x in new[] { 182.64f, 186.9f, 191.2f, 195.56f } ) Rod( STL, V( x, y, z ), V( x, y, z + 2.34f ), .09f ); Rod( STL, V( 182.7f, y, z + .1f ), V( 195.5f, y, z + 2.2f ), .05f ); Box( STL, V( 168.6f, y - .05f, D ), V( 195.8f, y + .05f, D + .02f ) ); } );
	Out( "Gate", per );
	foreach ( var (x, y, s) in new[] { (169.4f, -864.1f, 1), (180.7f, -865.4f, -1) } ) { In( "yel", () => { Box( STL, V( x - .19f, y - .17f, D ), V( x + .19f, y + .17f, D + 1.05f ) ); Box( STL, V( x - .23f, y - .21f, D + 1.05f ), V( x + .23f, y + .21f, D + 1.1f ) ); } ); var o = V( x + s * .05f, y - .26f, D + .9f ); var d = V( s * .14f, 0, .99f ).Normal; for ( int k = 0; k < 8; k++ ) { int K = k; In( k % 2 == 0 ? "cream" : "red", () => Rod( STL, o + d * (K * .55f - .3f), o + d * ((K + 1) * .55f - .3f), .05f, .1f ) ); } In( "dark", () => { Cyl( STL, o + V( 0, -.05f, 0 ), o + V( 0, .12f, 0 ), .13f ); Box( STL, o - d * .75f - V( .16f, .06f, .14f ), o - d * .75f + V( .16f, .06f, .2f ) ); } ); }
	{ float x0 = 163.6f, x1 = 167.6f, y0 = -870, y1 = -865.6f, z1 = D + 2.9f; var sOp = new[] { (.6f, 3.4f, 1f, 2.3f) }; var eOp = new[] { (.5f, 2.5f, 1f, 2.3f), (3f, 4.05f, .15f, 2.35f) };
		In( "raw", () => { Wall( BRK, PLA, new( x0, y0 ), new( x1, y0 ), D, z1, .24f, sOp ); Wall( BRK, PLA, new( x1, y0 ), new( x1, y1 ), D, z1, .24f, eOp ); Wall( BRK, PLA, new( x1, y1 ), new( x0, y1 ), D, z1, .24f, sOp ); Wall( BRK, PLA, new( x0, y1 ), new( x0, y0 ), D, z1, .24f ); } );
		In( "conc", () => { Box( CON, V( x0 + .05f, y0 + .05f, D ), V( x1 - .02f, y1 - .05f, D + .15f ) ); Box( ROU, V( x0 - .35f, y0 - .35f, z1 ), V( x1 + .5f, y1 + .35f, z1 + .24f ) ); } ); In( "dark", () => Box( STL, V( x0 - .38f, y0 - .38f, z1 + .14f ), V( x1 + .53f, y1 + .38f, z1 + .27f ) ) );
		Window( V( x0 + .6f, y0, D + 1 ), V( 1, 0, 0 ), 2.8f, 1.3f, 2, 1 ); Window( V( x1, y0 + .5f, D + 1 ), V( 0, 1, 0 ), 2f, 1.3f, 2, 1 ); Window( V( x1 - .6f, y1, D + 1 ), V( -1, 0, 0 ), 2.8f, 1.3f, 2, 1 ); In( "wood", () => Box( WOD, V( x1 - .95f, y0 + .3f, D + .95f ), V( x1 - .28f, y0 + 2.6f, D + 1f ) ) ); Out( "Gatehouse", per );
		Put( CHAIR, V( x1 - 1.4f, y0 + 1.5f, D + .15f ), 0, per ); Put( MONI, V( x1 - .6f, y0 + .8f, D + 1f ), 180, per, .8f ); Lit( Put( STRIP, V( 165.6f, -867.8f, z1 - .005f ), 90, per, 1, Rotation.From( 0, 90, 180 ), false ) ); Lamp( V( 165.6f, -867.8f, D + 2.3f ), 5, new Color( 1f, .93f, .8f ) * 1.3f, per ); }
	// main sign at the approach
	In( "blue", () => { Box( STL, V( 183, -859.6f, D + 1f ), V( 190.4f, -859.5f, D + 3.2f ) ); } ); In( "grey", () => { foreach ( float x in new[] { 183.7f, 189.7f } ) IBeam( STL, V( x, -859.75f, D - .5f ), V( x, -859.75f, D + 3.1f ), Vector3.Right, .16f, .14f ); } );
	In( "cream", () => { Box( STL, V( 154.8f, -897.85f, D + .9f ), V( 158.8f, -897.8f, D + 2.5f ) ); } ); In( "grey", () => { foreach ( float x in new[] { 155.2f, 158.4f } ) Rod( STL, V( x, -897.95f, D ), V( x, -897.95f, D + 2.45f ), .08f ); } );
	Out( "Signs", per ); Text( "PORT OF SABLE", V( 186.7f, -859.47f, D + 2.55f ), 90, .66f, Color.White, per ); Text( "Quay 1   Shed 1   Container yard", V( 186.7f, -859.47f, D + 1.75f ), 90, .36f, Color.White, per ); Text( "All drivers report to gatehouse", V( 186.7f, -859.47f, D + 1.3f ), 90, .28f, new Color( 1f, .8f, .3f ), per );
	Text( "PLOT 4  TO LET", V( 156.8f, -897.77f, D + 2.05f ), 90, .5f, new Color( .1f, .15f, .2f ), per ); Text( "1,400 sq m hardstanding", V( 156.8f, -897.77f, D + 1.45f ), 90, .26f, new Color( .1f, .15f, .2f ), per );
	Put( SP5, V( 167.5f, -858.4f, D - .1f ), 90, per ); Put( STOP, V( 168.9f, -863.1f, D ), 90, per );
	foreach ( var (x, y, r) in new[] { (129.2f, -880f, 0f), (168.8f, -938.5f, 0f), (192.4f, -883.4f, 0f), (225.8f, -916f, 90f), (268.2f, -893f, 180f), (191f, -955f, 0f), (232f, -960f, 90f), (196.4f, -990f, 180f), (136f, -990f, 0f) } ) { Put( "street_lamp_tall", V( x, y, D ), r, per ); In( "conc", () => Box( ROU, V( x - .35f, y - .35f, D - .1f ), V( x + .35f, y + .35f, D + .22f ) ) ); }
	Out( "Lamp bases", per ); foreach ( var (x, y) in new[] { (195.4f, -883.4f), (190f, -990f), (142f, -990f), (172.6f, -938.5f) } ) Lamp( V( x, y, D + 10 ), 24, new Color( 1f, .82f, .58f ) * 1.5f, per );
	Put( "vista_van", V( 135.5f, -867.6f, D - .039f ), 90, per ); Put( "vista_pickup", V( 144.5f, -867.4f, D - .039f ), -90, per, 1, null, true, new Color( .55f, .6f, .65f ) ); foreach ( var g in per.Children.Where( g => g.Name.StartsWith( "vista_" ) ) ) Solid( g, V( -98, -36, 6 ), V( 98, 36, 66 ) );
	for ( int i = 0; i < 6; i++ ) Put( BARR, V( 131.5f + i * 2.6f, -939.6f, D ), 0, per ); foreach ( float x in new[] { 183.4f, 184f, 184.5f } ) Put( CONE, V( x, -967.8f, D ), 0, per );
}

// ======================================================================= marina: a small town marina in the middle of the beach town (world metres, not shifted)
// Tints shared with the town: the boardwalk colours are read from harbour2.cs, so that both scripts always lay the same boards.
{ var town = System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/harbour2.cs" ) ); var fall = new Dictionary<string, Color> { ["board1"] = new( .8f, .69f, .54f ), ["board2"] = new( .72f, .61f, .47f ), ["palet"] = new( 1, .95f, .86f ) };
	foreach ( var (k, c) in fall ) { var q = System.Text.RegularExpressions.Regex.Match( town, "Style\\( \"" + k + "\", ([\\d.]+)f?, ([\\d.]+)f?, ([\\d.]+)f?" ); float N( int i ) => float.Parse( q.Groups[i].Value, System.Globalization.CultureInfo.InvariantCulture ); tint[k] = q.Success ? new Color( N( 1 ), N( 2 ), N( 3 ) ) : c; } }
foreach ( var (k, r, g, b) in new[] { ("mwhite", .93f, .93f, .9f), ("sfoam", .6f, .84f, .74f), ("coral", .95f, .52f, .43f), ("turq", .2f, .66f, .66f), ("sky", .52f, .74f, .88f), ("butter", .82f, .74f, .45f), ("clay", 1f, .5f, .32f), ("groove~!", .5f, .5f, .48f), ("mroad", .74f, .8f, .88f), ("walk", .93f, .96f, 1f), ("edge", .8f, .8f, .8f), ("steelw", .86f, .88f, .88f), ("canvas", .16f, .42f, .55f), ("tan", .78f, .7f, .56f), ("navy~!", .08f, .14f, .27f), ("ink~!", .95f, .95f, .92f), ("sand~!", .92f, .83f, .68f), ("yline~!", .95f, .7f, .1f), ("globe~!", 1f, .93f, .8f), ("mrope~", .5f, .42f, .3f), ("black", .06f, .06f, .065f), ("path", .8f, .72f, .58f), ("rock", 1.6f, 1.5f, 1.4f), ("signg", .02f, .3f, .16f), ("sail", .97f, .95f, .88f), ("inner", .95f, .91f, .82f) } ) tint[k] = new Color( r, g, b );
const string PW = "wood_trim_painted", WW = "wood_trim_weathered_blend_01", NEON = "materials/sbox/fx/light_100.vmat", CLF = "cliff_rock_a", GRV = "floor_gravel_sand_a", GEL = "plasterbark", PAV = "floor_pavement_tile_a"; const string PLM = "models/ironvale_palms/";
await Mats( PAV, GEL, PW, WW, NEON, CLF, GRV ); await Models( $"wooden_door_01b wooden_desk_01 {PLM}naupaka.vmdl {PLM}dune_grass.vmdl {PLM}agave.vmdl pine_bush_low_a pine_bush_regular_a budleja" ); repeat[CLF] = 2.4f; repeat[GRV] = 3; repeat[GEL] = 1.5f;
float Rn( float a = 0, float b = 1 ) => a + (b - a) * (float)rnd.NextDouble();
// Timber with the grain along its length, on the trim sheets
void Tb( string m, Vector3 a, Vector3 b, float w, float h, bool caps = true )
{
	var f = (b - a).Normal; var up = MathF.Abs( f.z ) > .95f ? Vector3.Forward : Vector3.Up; var r = Vector3.Cross( f, up ).Normal; var u = Vector3.Cross( r, f ).Normal; float len = (b - a).Length / 2.2f, u0 = Rn(); Vector3 P( Vector3 o, float x, float y ) => o + r * (x * w / 2) + u * (y * h / 2);
	void S( float x0, float y0, float x1, float y1, float e ) { float k = MathF.Min( .4545f, .3f / e ), v = .12f + Rn() * MathF.Max( 0, .34f - e * k ); Face( m, new[] { P( b, x0, y0 ), P( b, x1, y1 ), P( a, x1, y1 ), P( a, x0, y0 ) }, new[] { new Vector2( u0 + len, v ), new Vector2( u0 + len, v + e * k ), new Vector2( u0, v + e * k ), new Vector2( u0, v ) } ); }
	S( -1, -1, 1, -1, w ); S( 1, -1, 1, 1, h ); S( 1, 1, -1, 1, w ); S( -1, 1, -1, -1, h ); if ( !caps ) return; var c = new[] { new Vector2( .1f, .2f ), new Vector2( .15f, .2f ), new Vector2( .15f, .25f ), new Vector2( .1f, .25f ) };
	Face( m, new[] { P( a, -1, -1 ), P( a, 1, -1 ), P( a, 1, 1 ), P( a, -1, 1 ) }, c ); Face( m, new[] { P( b, -1, 1 ), P( b, 1, 1 ), P( b, 1, -1 ), P( b, -1, -1 ) }, c );
}
// White boards, the same as on the town's boardwalk. alongX: the boards run along x and are laid side by side in y.
void Lay( float x0, float x1, float y0, float y1, float z, bool alongX, float w = .3f, float skirt = .3f )
{
	float a0 = alongX ? y0 : x0, a1 = alongX ? y1 : x1, e0 = alongX ? x0 : y0, e1 = alongX ? x1 : y1; int n = Math.Max( 1, (int)MathF.Round( (a1 - a0) / w ) );
	for ( int i = 0; i < n; i++ ) { float a = a0 + (a1 - a0) * i / n, b = a0 + (a1 - a0) * (i + 1) / n - .012f, u = Rn( 0, 3 ), v = .13f + Rn( 0, .2f ); Vector3 P( float s, float e ) => alongX ? V( e, s, z ) : V( s, e, z ); var p = alongX ? new[] { P( a, e0 ), P( a, e1 ), P( b, e1 ), P( b, e0 ) } : new[] { P( a, e0 ), P( b, e0 ), P( b, e1 ), P( a, e1 ) }; var t = p.Select( q => new Vector2( (alongX ? q.x : q.y) / 2.2f + u, v + ((alongX ? q.y : q.x) - a) / 2.2f ) ).ToArray(); In( rnd.Next( 3 ) == 0 ? "board2" : "board1", () => Face( PW, p, t ) ); }
	In( "palet", () => { float g = z - .012f; foreach ( float y in new[] { y0 + .02f, y1 - .02f } ) Tb( WW, V( x0, y, z - skirt / 2 - .006f ), V( x1, y, z - skirt / 2 - .006f ), .04f, skirt - .012f ); foreach ( float x in new[] { x0 + .02f, x1 - .02f } ) Tb( WW, V( x, y0 + .04f, z - skirt / 2 - .006f ), V( x, y1 - .04f, z - skirt / 2 - .006f ), .04f, skirt - .012f ); } );
}
// Painted lapped boards on a wall face from a to b with openings (u0, u1, v0, v1) and an optional gable of height apex
void Clad( string st, Vector2 a, Vector2 b, float z0, float z1, (float a, float b, float c, float d)[] op = null, float apex = 0 )
{
	op ??= Array.Empty<(float, float, float, float)>(); var ux = Dir( a, b ); var n = Vector3.Cross( ux, Vector3.Up ); float L = (b - a).Length, top = z1 + apex; float E( float z ) => z <= z1 || apex <= 0 ? 0 : MathF.Min( L / 2 - .004f, (z - z1) / apex * L / 2 ); int rows = (int)MathF.Ceiling( (top - z0) / .2f );
	In( st, () => { for ( int r = 0; r < rows; r++ )
	{
		float lo0 = z0 + r * .2f, hi0 = MathF.Min( top, lo0 + .2f ), u0 = Rn( 0, 5 ), v0 = .13f + Rn( 0, .22f ); var zs = new SortedSet<float> { lo0, hi0 }; if ( z1 > lo0 + .01f && z1 < hi0 - .01f ) zs.Add( z1 ); foreach ( var q in op ) foreach ( float z in new[] { z0 + q.c, z0 + q.d } ) if ( z > lo0 + .004f && z < hi0 - .004f ) zs.Add( z ); var za = zs.ToArray();
		for ( int i = 0; i + 1 < za.Length; i++ )
		{
			float lo = za[i], hi = za[i + 1], mid = (lo + hi) / 2, at = E( lo ), end = L - E( lo ); float O( float z ) => .03f - .025f * (z - lo0) / .2f; var cut = op.Where( q => mid > z0 + q.c && mid < z0 + q.d ).OrderBy( q => q.a ).Select( q => (q.a, q.b) ).Append( (end, end) );
			foreach ( var (p, q) in cut ) { float s0 = at, s1 = p; at = q; if ( s1 - s0 < .01f ) continue; float t0 = MathF.Max( s0, E( hi ) ), t1 = MathF.Min( s1, L - E( hi ) ); if ( t1 - t0 < .004f ) { float m = (t0 + t1) / 2; t0 = m - .003f; t1 = m + .003f; } Vector3 P( float s, float z ) => V( a.x, a.y, z ) + ux * s + n * O( z ); Vector2 T( float s, float z ) => new( u0 + s / 2.2f, v0 + (hi0 - z) / 2.2f ); Face( PW, new[] { P( s0, lo ), P( s1, lo ), P( t1, hi ), P( t0, hi ) }, new[] { T( s0, lo ), T( s1, lo ), T( t1, hi ), T( t0, hi ) } ); if ( i == 0 ) Face( PW, new[] { P( s0, lo ) - n * .025f, P( s1, lo ) - n * .025f, P( s1, lo ), P( s0, lo ) }, new[] { T( s0, lo ), T( s1, lo ), T( s1, lo + .02f ), T( s0, lo + .02f ) } ); }
		}
	} } );
}
// Clad wall with a plain inner face, reveals and corner boards
void Side( string st, Vector2 a, Vector2 b, float z0, float h, (float a, float b, float c, float d)[] op = null, float apex = 0, float t = .2f, bool trim = true )
{
	Clad( st, a, b, z0, z0 + h, op, apex ); var ux = Dir( a, b ); var n = Vector3.Cross( ux, Vector3.Up ); float L = (b - a).Length; var o = V( a.x, a.y, z0 ); In( "inner", () => { Panel( null, GEL, o, ux, Vector3.Up, L, h, t, op, GEL ); if ( apex > 0 ) Face( GEL, new[] { o + ux * L + Vector3.Up * h - n * t, o + Vector3.Up * h - n * t, o + ux * (L / 2) + Vector3.Up * (h + apex) - n * t } ); } );
	void Bd( float s, float w, float z, float hh, float d ) => OBox( GEL, o + ux * s + n * d + Vector3.Up * z, ux * w, -n * (d + .01f), Vector3.Up * hh );
	if ( trim ) In( "mwhite", () => { Bd( -.03f, .15f, 0, h, .045f ); Bd( L - .12f, .15f, 0, h, .045f ); if ( op != null ) foreach ( var (p, q, c, d) in op ) { Bd( p - .1f, q - p + .2f, d, .12f, .05f ); Bd( p - .1f, .1f, c, d - c, .045f ); Bd( q, .1f, c, d - c, .045f ); if ( c > .1f ) Bd( p - .14f, q - p + .28f, c - .07f, .07f, .09f ); } } );
}
void Glaze( Vector2 a, Vector2 b, float z0, params (float a, float b, float c, float d)[] op ) { foreach ( var (p, q, c, d) in op ) Window( V( a.x, a.y, z0 + c ) + Dir( a, b ) * p, Dir( a, b ), q - p, d - c, Math.Max( 1, (int)MathF.Round( (q - p) / .95f ) ), 1, .1f, "mwhite" ); }
// Engine door, standing open; hinged at the start of the opening, swinging inwards
void Leafed( Vector3 a, Vector3 t, float s0, float w, float wall, Color c, GameObject par, float swing = 92 )
{
	var n = V( t.y, -t.x, 0 ); var hinge = a + t * (s0 + .03f) - n * (wall - .03f); float g = swing * MathF.PI / 180; var dir = t * MathF.Cos( g ) - n * MathF.Sin( g ); float open = MathF.Atan2( dir.x, -dir.y ) * 180 / MathF.PI, close = MathF.Atan2( t.x, -t.y ) * 180 / MathF.PI - open; while ( close > 180 ) close -= 360; while ( close < -180 ) close += 360;
	var d = Put( "wooden_door_01b", hinge + V( 0, 0, .01f ), open, par, (w - .06f) / 1.21f, null, true, c ); foreach ( var k in d.Components.GetAll<ModelCollider>() ) k.Static = false; var e = d.Components.Create<Sandbox.Mapping.Door>(); e.TargetAngle = close; e.OpenAwayFromPlayer = false; e.AutoClose = false;
}
// Stroke letters, the town's sign style
var glyph = new Dictionary<char, string> { ['A'] = "0,0 1,4 2,0;.35,1.4 1.65,1.4", ['B'] = "0,0 0,4 1.5,4 2,3.5 2,2.6 1.5,2.1 0,2.1;1.5,2.1 2,1.6 2,.5 1.5,0 0,0", ['C'] = "2,.7 1.4,0 .6,0 0,.7 0,3.3 .6,4 1.4,4 2,3.3", ['D'] = "0,0 0,4 1.3,4 2,3.2 2,.8 1.3,0 0,0", ['E'] = "2,0 0,0 0,4 2,4;0,2 1.6,2", ['F'] = "0,0 0,4 2,4;0,2 1.6,2", ['G'] = "2,3.3 1.4,4 .6,4 0,3.3 0,.7 .6,0 1.4,0 2,.7 2,1.8 1.1,1.8", ['H'] = "0,0 0,4;2,0 2,4;0,2 2,2", ['I'] = "1,0 1,4", ['K'] = "0,0 0,4;2,4 0,1.8;.7,2.5 2,0", ['L'] = "0,4 0,0 2,0", ['M'] = "0,0 0,4 1,2 2,4 2,0", ['N'] = "0,0 0,4 2,0 2,4", ['O'] = "0,.7 0,3.3 .6,4 1.4,4 2,3.3 2,.7 1.4,0 .6,0 0,.7", ['P'] = "0,0 0,4 1.5,4 2,3.4 2,2.4 1.5,1.9 0,1.9", ['R'] = "0,0 0,4 1.5,4 2,3.4 2,2.4 1.5,1.9 0,1.9;1,1.9 2,0", ['S'] = "0,.6 .6,0 1.4,0 2,.6 2,1.5 1.5,2 .5,2 0,2.5 0,3.4 .6,4 1.4,4 2,3.4", ['T'] = "1,0 1,4;0,4 2,4", ['U'] = "0,4 0,.7 .6,0 1.4,0 2,.7 2,4", ['W'] = "0,4 .4,0 1,2.6 1.6,0 2,4", ['V'] = "0,4 1,0 2,4", ['Y'] = "0,4 1,2 2,4;1,2 1,0", ['^'] = "1,0 1,4;.2,2.8 1,4 1.8,2.8", ['>'] = "0,2 2,2;1,3 2,2 1,1", ['-'] = ".4,2 1.6,2", ['<'] = "2,2 0,2;1,3 0,2 1,1" };
void Words( string text, Vector3 c, Vector3 t, float h, string st, float w = 0 )
{
	if ( w == 0 ) w = h * .13f; float Adv( char k ) => k is 'I' ? .4f : k == ' ' ? .45f : .74f; float len = text.Sum( Adv ) - .22f, at = -len / 2; var ci = System.Globalization.CultureInfo.InvariantCulture;
	In( st, () => { foreach ( char k in text ) { if ( glyph.TryGetValue( k, out var g ) ) foreach ( var line in g.Split( ';' ) ) { float off = k == 'I' ? -.17f : 0; var p = line.Split( ' ' ).Select( q => q.Split( ',' ).Select( z => float.Parse( z, ci ) ).ToArray() ).Select( q => c + t * ((at + off + q[0] * .26f) * h) + Vector3.Up * ((q[1] / 4 - .5f) * h) ).ToArray(); for ( int i = 0; i + 1 < p.Length; i++ ) { var d = (p[i + 1] - p[i]).Normal * (w * .4f); Rod( GEL, p[i] - d, p[i + 1] + d, w ); } } at += Adv( k ); } } );
}
// Build in local metres, then turn by yaw, tilt by pitch and move to o
void At( Vector3 o, float yaw, float pitch, Action build )
{
	var keep = bk; bk = new(); build(); var mine = bk; bk = keep; float a = yaw * MathF.PI / 180, b = pitch * MathF.PI / 180, ca = MathF.Cos( a ), sa = MathF.Sin( a ), cb = MathF.Cos( b ), sb = MathF.Sin( b ); Vector3 X( Vector3 p ) { float x = p.x * cb - p.z * sb, z = p.x * sb + p.z * cb; return o + V( x * ca - p.y * sa, x * sa + p.y * ca, z ); }
	foreach ( var (k, l) in mine ) { if ( !bk.TryGetValue( k, out var to ) ) bk[k] = to = new(); to.AddRange( l.Select( q => (q.Item1, q.Item2.Select( X ).ToArray(), q.Item3) ) ); }
}
// Terracotta barrel tile over a planar roof polygon (the town's ClayRoof from harbour2.cs, without its boarding)
void Clay( Vector3 eave, params Vector3[] top ) => In( "clay", () =>
{
	var nrm = Vector3.Cross( top[1] - top[0], top[2] - top[0] ).Normal; var down = Vector3.Cross( nrm, eave ).Normal; if ( down.z > 0 ) down = -down; if ( Vector3.Dot( Vector3.Cross( eave, -down ), nrm ) < 0 ) eave = -eave;
	var o = top[0]; var q = top.Select( p => new Vector2( Vector3.Dot( p - o, eave ), Vector3.Dot( p - o, down ) ) ).ToArray(); float s0 = q.Min( p => p.x ), s1 = q.Max( p => p.x ), low = q.Max( p => p.y ); int n = Math.Max( 1, (int)MathF.Round( (s1 - s0) / .3f ) ); float w = (s1 - s0) / n;
	(float a, float b) Span( float s ) { float a = 1e9f, b = -1e9f; for ( int i = 0; i < q.Length; i++ ) { var p = q[i]; var g = q[(i + 1) % q.Length]; if ( MathF.Min( p.x, g.x ) > s + .0005f || MathF.Max( p.x, g.x ) < s - .0005f ) continue; if ( MathF.Abs( p.x - g.x ) < .001f ) { a = MathF.Min( a, MathF.Min( p.y, g.y ) ); b = MathF.Max( b, MathF.Max( p.y, g.y ) ); continue; } float y = p.y + (g.y - p.y) * Math.Clamp( (s - p.x) / (g.x - p.x), 0, 1 ); a = MathF.Min( a, y ); b = MathF.Max( b, y ); } return (a, b); }
	Vector3 P( float s, float d, float h ) => o + eave * s + down * d + nrm * h; var prof = new[] { (0f, .012f), (.2f, .075f), (.5f, .105f), (.8f, .075f), (1f, .012f) };
	for ( int i = 0; i < n; i++ )
	{
		float u0 = Rn(), v0 = Rn() * .02f; var sp = prof.Select( p => Span( Math.Clamp( s0 + (i + p.Item1) * w, s0 + .001f, s1 - .001f ) ) ).ToArray();
		for ( int k = 0; k < 4; k++ ) { float a = s0 + (i + prof[k].Item1) * w, b = s0 + (i + prof[k + 1].Item1) * w; if ( MathF.Max( sp[k].b - sp[k].a, sp[k + 1].b - sp[k + 1].a ) < .01f ) continue; Vector2 T( float s, float d ) => new( u0 + (s - s0 - i * w) / 5.6f, v0 + d / 5.6f ); var c = new List<(Vector3 p, Vector2 t)> { (P( a, sp[k].b, prof[k].Item2 ), T( a, sp[k].b )), (P( b, sp[k + 1].b, prof[k + 1].Item2 ), T( b, sp[k + 1].b )) }; if ( sp[k + 1].b - sp[k + 1].a > .012f ) c.Add( (P( b, sp[k + 1].a, prof[k + 1].Item2 ), T( b, sp[k + 1].a )) ); if ( sp[k].b - sp[k].a > .012f ) c.Add( (P( a, sp[k].a, prof[k].Item2 ), T( a, sp[k].a )) ); if ( c.Count > 2 ) Face( PAV, c.Select( q => q.p ).ToArray(), c.Select( q => q.t ).ToArray() ); }
		if ( sp[2].b > low - .01f && sp[0].b > low - .01f && sp[4].b > low - .01f ) Face( PAV, new[] { P( s0 + i * w, low, -.02f ), P( s0 + (i + 1) * w, low, -.02f ), P( s0 + (i + .8f) * w, low, .075f ), P( s0 + (i + .5f) * w, low, .105f ), P( s0 + (i + .2f) * w, low, .075f ) } );
	}
} );
void HipClay( float cx, float cy, float z, float hx, float hy, float rise ) { Vector3 a = V( cx - hx, cy - hy, z ), b = V( cx + hx, cy - hy, z ), c = V( cx + hx, cy + hy, z ), d = V( cx - hx, cy + hy, z ), top = V( cx, cy, z + rise ); In( "mwhite", () => { Quad( GEL, d, c, b, a ); foreach ( var (p, q) in new[] { (a, b), (b, c), (c, d), (d, a) } ) Quad( GEL, p, q, q + V( 0, 0, .1f ), p + V( 0, 0, .1f ) ); } ); var u = V( 0, 0, .1f ); Clay( V( 1, 0, 0 ), a + u, b + u, top + u ); Clay( V( 0, 1, 0 ), b + u, c + u, top + u ); Clay( V( 1, 0, 0 ), c + u, d + u, top + u ); Clay( V( 0, 1, 0 ), d + u, a + u, top + u ); In( "clay", () => { foreach ( var p in new[] { a, b, c, d } ) Cyl( PAV, p + u + V( 0, 0, .06f ), top + u + V( 0, 0, .06f ), .1f, 7 ); } ); }
// Kit boat or cradle: o is the keel at the stern, yaw the heading of the bow, pitch lifts the bow; aft is how far the stern lies behind the model's origin.
GameObject Moor( string id, string ver, Vector3 o, float yaw, float aft, GameObject par, float pitch = 0 )
{
	float a = yaw * MathF.PI / 180, b = pitch * MathF.PI / 180; var f = V( MathF.Cos( a ) * MathF.Cos( b ), MathF.Sin( a ) * MathF.Cos( b ), MathF.Sin( b ) ); var u = V( -MathF.Cos( a ) * MathF.Sin( b ), -MathF.Sin( a ) * MathF.Sin( b ), MathF.Cos( b ) );
	return KitPut( id, o + f * aft, 0, par, ver, 1, Rotation.LookAt( Vector3.Cross( -f, u ), u ) );
}
void Sag( string st, Vector3 a, Vector3 b, float drop, float w = .035f ) => In( st, () => { for ( int k = 0; k < 5; k++ ) { Vector3 R( float u ) => Vector3.Lerp( a, b, u ) - Vector3.Up * (4 * drop * u * (1 - u)); Rod( GEL, R( k / 5f ), R( (k + 1) / 5f ), w ); } } );
void Ropes( params Vector2[] p ) { for ( int i = 0; i + 1 < p.Length; i++ ) { int n = Math.Max( 1, (int)MathF.Round( (p[i + 1] - p[i]).Length / 2.2f ) ); for ( int k = 0; k <= n; k++ ) { Vector3 G( float u ) { var q = Vector2.Lerp( p[i], p[i + 1], u ); return V( q.x, q.y, Ground( q.x, q.y ) ); } var g = G( k / (float)n ); if ( k > 0 || i == 0 ) In( "palet", () => Cyl( WW, g - V( 0, 0, .4f ), g + V( 0, 0, .85f ), .065f, 7 ) ); if ( k < n ) Sag( "mrope~", g + V( 0, 0, .74f ), G( (k + 1f) / n ) + V( 0, 0, .74f ), .18f ); } } }
void Drift( float x, float y, float rx, float ry, float z ) => In( "sand~!", () => { Vector3 E( int i ) { i %= 20; float s = MathF.Sin( x * 3 + i * 2.4f ) * .16f + MathF.Sin( y + i * 1.3f ) * .12f, a = i * MathF.Tau / 20; return V( x + rx * (.75f + s) * MathF.Cos( a ), y + ry * (.75f + s) * MathF.Sin( a ), z ); } for ( int i = 0; i < 20; i++ ) Face( PNT, new[] { E( i ), E( i + 1 ), V( x, y, z + .03f ) } ); } );
void Boulder( Vector3 c, float r ) { float sd = Rn( 0, 99 ), sq = Rn( .55f, .8f ), tw = Rn( 0, 6 ); Vector3 P( int i, int j ) { float a = tw + i / 7f * MathF.Tau, b = (j / 4f - .5f) * MathF.PI, k = j is 0 or 4 ? 1 : j == 1 ? 1.35f : .78f + .3f * (.5f + .5f * MathF.Sin( sd + i % 7 * 4.1f + j * 7.7f )); return c + V( r * k * MathF.Cos( a ) * MathF.Cos( b ), r * .85f * k * MathF.Sin( a ) * MathF.Cos( b ), r * sq * k * MathF.Sin( b ) ); } In( "rock", () => { for ( int j = 1; j < 4; j++ ) for ( int i = 0; i < 7; i++ ) Face( CLF, j == 3 ? new[] { P( i, 3 ), P( i + 1, 3 ), P( i, 4 ) } : new[] { P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) } ); } ); }
void Plant( string id, float x, float y, GameObject par, float s = 1 ) => Put( id.StartsWith( "p:" ) ? PLM + id[2..] + ".vmdl" : id, V( x, y, Ground( x, y ) - .04f ), rnd.Next( 360 ), par, s * Rn( .85f, 1.15f ), null, false );
void Text2( string board, string st, string ink, Vector3 c, Vector3 t, float h, float w, float bh ) { var n = Vector3.Cross( t, Vector3.Up ); In( st, () => OBox( GEL, c - t * (w / 2) - Vector3.Up * (bh / 2), t * w, -n * .05f, Vector3.Up * bh ) ); Words( board, c + n * .012f, t, h, ink ); }

// ---- street, sidewalk and launching yard: pale concrete, one level (12.30), every edge flush with the sand
var marRoad = Grp( "Marina road" ); const float WS = -940.6f, WN = -934.9f; // the town's boardwalk and bike path cross between these lines (built by beach.cs, top 12.475 on the road, 12.30 at x 128)
void Globes( float x, float y, float z, float dx, float dy ) => KitPut( "lamp_globe_twin", V( x, y, z - .02f ), MathF.Abs( dy ) > .5f ? 90 : 0, marRoad );
float Zw( float x ) => x <= 115.25f ? 12.32f : x < 117.7f ? 12.32f + .155f * (x - 115.25f) / 2.45f : x <= 124.3f ? 12.475f : 12.475f - .175f * MathF.Min( 1, (x - 124.3f) / 3.7f );
void Pad( string st, float x0, float y0, float x1, float y1, float cell, float gap = .006f ) => In( st, () => { int nx = Math.Max( 1, (int)MathF.Round( (x1 - x0) / cell ) ), ny = Math.Max( 1, (int)MathF.Round( (y1 - y0) / cell ) ); for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) Box( PNT, V( x0 + (x1 - x0) * i / nx + gap, y0 + (y1 - y0) * j / ny + gap, 11.8f ), V( x0 + (x1 - x0) * (i + 1) / nx - gap, y0 + (y1 - y0) * (j + 1) / ny - gap, D ) ); } );
void Joinw( string st, float x0, float x1, float y, int d, float run ) => In( st, () => { var cut = new[] { x0, 115.25f, 117.7f, 124.3f, x1 }.Where( q => q >= x0 && q <= x1 ).Distinct().OrderBy( q => q ).ToArray(); for ( int i = 0; i + 1 < cut.Length; i++ ) { float a = cut[i], b = cut[i + 1], e = y + d * run; var A = V( a, y, Zw( a ) + .01f ); var B = V( b, y, Zw( b ) + .01f ); var C = V( b, e, D + .001f ); var E = V( a, e, D + .001f ); Quad( PNT, d > 0 ? A : E, d > 0 ? B : C, d > 0 ? C : B, d > 0 ? E : A ); foreach ( var (p, q, f) in new[] { (A, E, -1), (B, C, 1) } ) { var g = new[] { p.WithZ( 11.9f ), q.WithZ( 11.9f ), q, p }; Face( PNT, (d > 0) == (f > 0) ? g : g.Reverse().ToArray() ); } } } );
In( "mroad", () =>
{
	// junction with the coast road (Surfside's shops stand where the old link to Palm Avenue ran, so the marina has its own mouth on the coast road)
	float Edge( float x ) => -833.36f + (x - 120.8f) * .19f; float Fl( float y ) { float k = Math.Clamp( (y + 841) / 7.6f, 0, 1 ); return 4.2f * k * k; } (Vector3 a, Vector3 b) Row( float u ) { float y0 = -850 + u * 16.6f, xa = 118 - Fl( y0 ), xb = 124 + Fl( y0 ); Vector3 C( float x ) { float y = -850 + u * (Edge( x ) + 850); return V( x, y, D + .352f * u ); } return (C( xa ), C( xb )); }
	for ( int k = 0; k < 14; k++ ) { var (a0, b0) = Row( k / 14f ); var (a1, b1) = Row( (k + 1) / 14f ); Quad( PNT, a0, b0, b1, a1 ); Quad( PNT, a1.WithZ( 11.9f ), a0.WithZ( 11.9f ), a0, a1 ); Quad( PNT, b0.WithZ( 11.9f ), b1.WithZ( 11.9f ), b1, b0 ); }
	Quad( PNT, V( 118, -856, D ), V( 124, -856, D ), V( 124, -850, D ), V( 118, -850, D ) );
	for ( float y = -856; y > WN + 2.4f; y -= 6 ) Quad( PNT, V( 118, MathF.Max( WN + 2.3f, y - 6 ), D ), V( 124, MathF.Max( WN + 2.3f, y - 6 ), D ), V( 124, y, D ), V( 118, y, D ) ); Quad( PNT, V( 118, -957.5f, D ), V( 124, -957.5f, D ), V( 124, WS - 2.3f, D ), V( 118, WS - 2.3f, D ) );
	Panel( PNT, null, V( 96, -971, D ), V( 1, 0, 0 ), V( 0, 1, 0 ), 28.16f, 13.5f, 0, new[] { (0f, 4.6f, 8f, 13.5f) } );
	foreach ( var (x0, y0, x1, y1) in new[] { (96f, -971.2f, 128f, -971f), (95.8f, -971.2f, 96f, -963f), (95.8f, -963f, 100.6f, -962.8f), (100.4f, -962.8f, 100.6f, -957.5f) } ) Box( PNT, V( x0, y0, 10.8f ), V( x1, y1, D ) );
} );
Joinw( "mroad", 117.84f, 124.16f, WN, 1, 2.3f ); Joinw( "mroad", 117.84f, 124.16f, WS, -1, 2.3f ); Joinw( "walk", 124.16f, 128, WN, 1, 2 ); Joinw( "walk", 124.16f, 128, WS, -1, 2 );
In( "edge", () => { Box( PNT, V( 117.84f, WN + 2.3f, 11.8f ), V( 118, -856, D + .002f ) ); Box( PNT, V( 124, -932.6f, 11.8f ), V( 124.16f, -856, D + .002f ) ); Box( PNT, V( 124, -957.5f, 11.8f ), V( 124.16f, WS - 2.3f, D + .002f ) ); Box( PNT, V( 117.84f, -856, 11.8f ), V( 118, -850, D + .002f ) ); Box( PNT, V( 124, -856, 11.8f ), V( 124.16f, -850, D + .002f ) );  } );
var wells = new[] { -862f, -876, -890, -904, -918, -950 }; float at0 = -850.6f; foreach ( float y in wells.Append( 0 ) ) { if ( y == -950 ) { Pad( "walk", 124.16f, WN + 2, 128, at0, 1.92f ); at0 = WS - 2; } float e = y == 0 ? -971 : y + .7f; Pad( "walk", 124.16f, e, 128, at0, 1.92f ); if ( y == 0 ) break; Pad( "walk", 124.16f, y - .7f, 126.1f, y + .7f, 1.94f ); Pad( "walk", 127.5f, y - .7f, 128, y + .7f, 1.4f ); In( "edge", () => { foreach ( int k in new[] { -1, 1 } ) { Box( PNT, V( 126.1f, y + k * .65f - .05f, 11.9f ), V( 127.5f, y + k * .65f + .05f, D + .004f ) ); Box( PNT, V( 126.8f + k * .65f - .05f, y - .6f, 11.9f ), V( 126.8f + k * .65f + .05f, y + .6f, D + .004f ) ); } } ); at0 = y - .7f; }
for ( float y = -858; y > -931; y -= 6 ) Line( "yline~!", 121, y, 121, y - 3, .11f, D + .008f ); Line( "yline~!", 121, -849, 121, -853, .11f, D + .008f ); for ( float y = -837.5f; y > -848; y -= 6 ) { float Z( float q ) => D + .352f * (q + 850) / 16.6f + .012f; float yb = y - 3; In( "yline~!", () => Quad( PNT, V( 120.945f, yb, Z( yb ) ), V( 121.055f, yb, Z( yb ) ), V( 121.055f, y, Z( y ) ), V( 120.945f, y, Z( y ) ) ) ); } { float z = D + .352f * 14.2f / 16.6f + .014f; In( "ink~!", () => Quad( PNT, V( 121.3f, -836, z - .006f ), V( 123.9f, -836, z - .006f ), V( 123.9f, -835.65f, z + .002f ), V( 121.3f, -835.65f, z + .002f ) ) ); }foreach ( float y in new[] { -932f, -943.5f } ) Line( "ink~!", y > -940 ? 118.3f : 121.2f, y, y > -940 ? 120.8f : 123.7f, y, .3f, D + .008f );
foreach ( float y in new[] { -860f, -872, -884, -896, -908, -920, -930, -949 } ) Line( "joint~!", 118, y, 124, y, .02f, D + .005f ); foreach ( float x in new[] { 106f, 112, 118, 124 } ) Line( "joint~!", x, -971, x, -957.5f, .02f, D + .005f ); Line( "joint~!", 100.6f, -964.2f, 124, -964.2f, .02f, D + .005f );
Pad( "walk", 128, -855.95f, 129.5f, -850.6f, 1.8f );   // closes the corner to Surfside's strip, which starts at y -856
// blades of arrows leading a reversing trailer to the slipway
foreach ( float x in new[] { 97.6f, 103.9f } ) Line( "yline~!", x, -971, x, -965.5f, .12f, D + .008f );
foreach ( var (x, y) in new[] { (126.9f, -869f), (126.9f, -897f), (126.9f, -925f), (126.9f, -960f) } ) Globes( x, y, D, 0, 1 );
// trailer and car bays
Pad( "mroad", 106.4f, -902, 117.84f, -886, 4, 0 ); for ( int i = 0; i <= 4; i++ ) Line( "ink~!", 106.8f, -886.1f - i * 3.95f, 117.6f, -886.1f - i * 3.95f, .1f, D + .01f );
Drift( 107, -888.4f, 1.6f, 1.2f, D + .008f ); Drift( 107.3f, -900.2f, 1.4f, 1.6f, D + .008f ); Drift( 124.3f, -953, .5f, 2.6f, D + .008f ); Drift( 96.6f, -964.5f, 1.6f, 1.2f, D + .008f ); Drift( 118.3f, -879f, .5f, 3f, D + .009f ); Drift( 122, -970.6f, 2.8f, .5f, D + .009f );
Put( STOP, V( 125.3f, -837.4f, Ground( 125.3f, -837.4f ) - .05f ), -90, marRoad );
In( "palet", () => { foreach ( float x in new[] { 111.3f, 114.3f } ) Cyl( WW, V( x, -838.6f, 11.6f ), V( x, -838.6f, 14.9f ), .08f, 8 ); } ); Text2( "SABLE MARINA", "mwhite", "navy~!", V( 112.8f, -838.46f, 14.45f ), V( -1, 0, 0 ), .38f, 4.1f, .62f ); Text2( "BOAT RAMP - BEACH", "turq", "ink~!", V( 112.8f, -838.46f, 13.9f ), V( -1, 0, 0 ), .22f, 4.1f, .38f );
// asphalt over the coast road's white edge line where the marina road opens onto it (the line itself is drawn by roads.cs)
tint["road~!"] = Color.White; { Vector3 C( float x, float off ) { float y = -828.989f + (x - 120.816f) * .1909f; var p = V( x + .1876f * off, y - .9822f * off, 0 ); var h = scene.Trace.Ray( p.WithZ( 14 ) * U, p.WithZ( 11.5f ) * U ).Run(); return p.WithZ( (h.Hit ? h.EndPosition.z / U : 12.645f) + .02f ); } In( "road~!", () => { for ( int i = 0; i < 8; i++ ) { float a = 113f + i * 1.8f, b = a + 1.8f; Quad( ASP, C( a, 4.14f ), C( b, 4.14f ), C( b, 3.94f ), C( a, 3.94f ) ); } } ); }
Out( "Marina paving", marRoad );

// ---- boat house (big door towards the slipway) and marine store with a deck and a roof terrace
var bh = Grp( "Boat house and marine store" ); const float BF = 12.55f; { float x0 = 101, xm = 108.5f, x1 = 115.5f, y0 = -957.5f, y1 = -947.5f, eh = 3.4f, ap = 1.9f, zt = BF + 3.2f; Vector2 P2( float x, float y ) => new( x, y );
	In( "edge", () => { Box( PNT, V( x0 + .02f, y0 + .02f, 11.7f ), V( x1 - .02f, y1 - .02f, BF - .012f ) ); Quad( PNT, V( 102.2f, -959.4f, D + .002f ), V( 107.3f, -959.4f, D + .002f ), V( 107.3f, y0 + .02f, BF ), V( 102.2f, y0 + .02f, BF ) ); foreach ( var (x, k) in new[] { (102.2f, 0), (107.3f, 1) } ) { var t = new[] { V( x, -959.4f, D ), V( x, y0 + .02f, D ), V( x, y0 + .02f, BF ) }; Face( PNT, k == 0 ? t.Reverse().ToArray() : t ); } } );
	var big = new[] { (1.4f, 6.1f, 0f, 3f) }; var wW = new[] { (2f, 3.6f, 1f, 2.2f), (6.2f, 7.8f, 1f, 2.2f) }; var wN = new[] { (3f, 4.6f, 1f, 2.2f) }; Side( "mwhite", P2( x0, y0 ), P2( xm, y0 ), BF, eh, big, ap ); Side( "mwhite", P2( xm, y1 ), P2( x0, y1 ), BF, eh, wN, ap ); Side( "mwhite", P2( x0, y1 ), P2( x0, y0 ), BF, eh, wW ); Glaze( P2( x0, y1 ), P2( x0, y0 ), BF, wW ); Glaze( P2( xm, y1 ), P2( x0, y1 ), BF, wN );
	In( "inner", () => Panel( GEL, GEL, V( xm, y0 + .2f, BF ), V( 0, 1, 0 ), Vector3.Up, 9.6f, eh, .2f, new[] { (5.8f, 7f, 0f, 2.3f) }, GEL ) ); In( "conc", () => Quad( ROU, V( x0 + .2f, y0 + .2f, BF ), V( xm - .2f, y0 + .2f, BF ), V( xm - .2f, y1 - .2f, BF ), V( x0 + .2f, y1 - .2f, BF ) ) );
	Roller( V( 102.4f, y0, BF ), V( 1, 0, 0 ), 4.7f, 3f, .92f, "turq" );
	// roof: shingles on white boards, exposed rafter tails
	float hw = (xm - x0) / 2, cx = (x0 + xm) / 2, rz = BF + eh + ap + .16f; foreach ( int s in new[] { -1, 1 } ) { var up = V( -s * hw, 0, ap ).Normal; var ux = V( 0, s, 0 ); var n = Vector3.Cross( ux, up ); float ov = s < 0 ? .6f : .1f, SL = MathF.Sqrt( hw * hw + ap * ap ) + ov; var o = V( cx + s * hw, s < 0 ? y1 + .4f : y0 - .6f, BF + eh + .16f ) - up * ov; Clay( ux, o - n * .05f, o + ux * 11f - n * .05f, o + ux * 11f + up * SL - n * .05f, o + up * SL - n * .05f ); In( "mwhite", () => { OBox( GEL, o - n * .15f + ux * .03f, ux * 10.94f, up * SL, n * .1f ); if ( s < 0 ) for ( float y = y0; y <= y1 + .1f; y += .909f ) Rod( GEL, V( x0 + .1f, y, BF + eh - .02f ), V( x0 - .5f, y, BF + eh - .32f ), .07f, .12f ); } ); }
	In( "clay", () => Cyl( PAV, V( cx, y0 - .62f, rz + .02f ), V( cx, y1 + .42f, rz + .02f ), .13f, 8 ) ); In( "tan", () => { for ( float y = y0 + 2.5f; y < y1 - 1; y += 2.5f ) { Rod( PNT, V( x0 + .2f, y, BF + eh - .1f ), V( xm - .2f, y, BF + eh - .1f ), .1f, .18f ); Rod( PNT, V( cx, y, BF + eh ), V( cx, y, BF + eh + ap - .1f ), .1f ); } } );
	Words( "BOAT HOUSE", V( cx, y0 - .06f, BF + eh + .42f ), V( 1, 0, 0 ), .42f, "navy~!" );
	// store
	var sS = new[] { (1f, 5.9f, .75f, 2.35f) }; var sE = new[] { (1f, 3.9f, .5f, 2.35f), (4.6f, 5.7f, 0f, 2.33f), (6.4f, 9.2f, .5f, 2.35f) }; Side( "sfoam", P2( xm, y0 ), P2( x1, y0 ), BF, 3.2f, sS ); Side( "sfoam", P2( x1, y0 ), P2( x1, y1 ), BF, 3.2f, sE ); Side( "sfoam", P2( x1, y1 ), P2( xm, y1 ), BF, 3.2f ); Glaze( P2( xm, y0 ), P2( x1, y0 ), BF, sS ); Glaze( P2( x1, y0 ), P2( x1, y1 ), BF, sE[0], sE[2] );
	In( "inner", () => Box( GEL, V( xm + .01f, y0 + .1f, BF + 2.95f ), V( x1 - .1f, y1 - .1f, zt - .02f ) ) ); In( "tan", () => Quad( WOD, V( xm, y0 + .2f, BF ), V( x1 - .2f, y0 + .2f, BF ), V( x1 - .2f, y1 - .2f, BF ), V( xm, y1 - .2f, BF ) ) );
	Lay( xm + .05f, x1 + .06f, y0 - .06f, y1 + .06f, zt + .05f, true, .3f, .3f ); Rail( "mwhite", V( 110.2f, y1 - .02f, zt + .05f ), V( x1 - .04f, y1 - .02f, zt + .05f ), V( x1 - .04f, y0 + .04f, zt + .05f ), V( xm + .2f, y0 + .04f, zt + .05f ), V( xm + .2f, y1 - .1f, zt + .05f ) );
	Text2( "SABLE MARINA", "mwhite", "navy~!", V( x1 + .07f, -952.5f, zt + .62f ), V( 0, 1, 0 ), .55f, 5.9f, .85f ); Text2( "MARINE STORE", "turq", "ink~!", V( x1 + .08f, -952.35f, BF + 2.76f ), V( 0, 1, 0 ), .24f, 3f, .36f );
	// outside stair along the north wall
	In( "mwhite", () => { float r = (zt + .05f - D) / 20; for ( int k = 0; k < 19; k++ ) Box( GEL, V( 115.8f - (k + 1) * .3f, -947.38f, 11.9f ), V( 115.8f - k * .3f, -946.2f, D + (k + 1) * r ) ); Box( GEL, V( 108.62f, -947.38f, 11.9f ), V( 110.1f, -946.2f, zt + .05f ) ); } );
	{ var a = V( 115.7f, -946.24f, D + .17f ); var b = V( 110.1f, -946.24f, zt + .05f ); In( "mwhite", () => { for ( int k = 0; k <= 5; k++ ) { var p = Vector3.Lerp( a, b, k / 5f ); Rod( STL, p, p + V( 0, 0, 1.08f ), .048f ); } foreach ( float h in new[] { .55f, 1.08f } ) Rod( STL, a + V( 0, 0, h ), b + V( 0, 0, h ), .045f ); } ); Rail( "mwhite", b, V( 108.68f, -946.24f, zt + .05f ), V( 108.68f, -947.35f, zt + .05f ) ); }
	// deck on the street side under a slatted pergola
	Lay( x1 + .03f, 117.8f, y0, y1, BF, true, .3f, .55f ); In( "mwhite", () => { foreach ( float y in new[] { y0 + .1f, y0 + 3.3f, y1 - 3.3f, y1 - .1f } ) { Tb( PW, V( 117.6f, y, BF - .3f ), V( 117.6f, y, BF + 2.62f ), .14f, .14f ); Tb( PW, V( x1, y, BF + 2.98f ), V( 118f, y, BF + 2.82f ), .07f, .18f ); } Tb( PW, V( 117.6f, y0 - .2f, BF + 2.7f ), V( 117.6f, y1 + .2f, BF + 2.7f ), .1f, .16f ); for ( float y = y0 + .45f; y < y1; y += .42f ) Tb( PW, V( x1, y, BF + 3.09f ), V( 118f, y, BF + 2.93f ), .04f, .06f, false ); } );
	In( "edge", () => { Box( PNT, V( 115.9f, -947.5f, 11.8f ), V( 117.84f, WS - 2, D ) ); } ); Joinw( "edge", 115.9f, 117.84f, WS, -1, 2 );
	// inside the store: counter, shelves; benches and tables on the deck and terrace
	In( "turq", () => Box( PNT, V( 111f, -950.6f, BF ), V( 113.8f, -950f, BF + .98f ) ) ); In( "tan", () => { Box( WOD, V( 110.9f, -950.7f, BF + .98f ), V( 113.9f, -949.95f, BF + 1.04f ) ); } ); Put( MONI, V( 111.5f, -950.3f, BF + 1.04f ), 90, bh, .8f ); // stocked shelves along the north wall: tins, boxes, coiled line, folded covers
	{ int q = 0; foreach ( var (id, ver) in new[] { ("shelf_shop_tins", (string)null), ("shelf_shop_packets", "navy"), ("shelf_shop_bulk", "white"), ("shelf_shop_tins", "red"), ("shelf_shop_bottles", "foam") } ) KitPut( id, V( 109.8f + 1.04f * q++, y1 - .21f, BF ), 0, bh, ver ); }
	foreach ( float z in new[] { .385f, .985f, 1.585f } ) for ( float x = 109.4f; x < 114.4f; ) { float w = Rn( .16f, .36f ); Rn( .14f, .34f ); if ( Rn() > .2f && (x < 110.8f || x > 111.12f) && (x < 112.6f || x > 112.96f) ) rnd.Next( 6 ); x += w + Rn( .03f, .1f ); }   // draws the same random numbers as before, so that rocks and plants further on keep their places
	for ( int k = 0; k < 3; k++ ) KitPut( "rope_coil", V( 108.53f, -955.7f + k * .75f, BF + 1.7f ), 0, bh, k == 1 ? "navy" : k == 2 ? "white" : null, 1, Rotation.LookAt( V( 0, 1, 0 ), V( 1, 0, 0 ) ), false );
	In( "coral", () => { for ( int k = 0; k < 4; k++ ) { var c = V( 108.62f, -957 + .3f, BF + 1.4f ); Box( GEL, V( 113f + k * .5f, y0 + .24f, BF + .2f ), V( 113.32f + k * .5f, y0 + .36f, BF + .68f ) ); } } );
	void Table( float x, float y, float z, bool shade ) { KitAny( "picnic_long:grey picnic_long picnic_round:sand", V( x, y, z ), 0, bh ); if ( shade ) KitAny( "parasol_cafe:navy parasol_cafe parasol_cafe:sand", V( x, y, z ), 15, bh ); }
	Table( 113.4f, -949.8f, zt + .05f, true ); Table( 113.4f, -953f, zt + .05f, true ); Table( 110.6f, -955.6f, zt + .05f, false ); foreach ( float y in new[] { -956.3f, -949.3f } ) KitPut( "bench_timber_block", V( 115.83f, y, BF ), 90, bh, y < -950 ? "white" : "grey" );
	// inside the boat house: a dinghy being rubbed down on its trolley, a bench, oars; the rest is free floor
	KitPut( "boat_cradle", V( 102.2f, -951.7f, BF ), 0, bh ); Moor( "boat_rowing_clinker", "varnished", V( 102.2f, -953.6f, BF + .21f ), 90, 1.87f, bh ); KitPut( "workbench_vice", V( 106.6f, -948.15f, BF + .005f ), 0, bh, "grey" ); KitPut( "oars_leaning", V( 107.83f, -955.6f, BF + .01f ), 270, bh );
	Out( "Boat house", bh ); Leafed( V( x1, y0, BF ), V( 0, 1, 0 ), 4.6f, 1.1f, .2f, new Color( .95f, .52f, .43f ), bh );
	Lit( Put( STRIP, V( cx, -952.5f, BF + eh - .22f ), 90, bh, 1, Rotation.From( 0, 90, 180 ), false ) ); foreach ( float x in new[] { 110.4f, 113.6f } ) Lit( Put( STRIP, V( x, -952.8f, BF + 2.945f ), 90, bh, 1, Rotation.From( 0, 90, 180 ), false ) ); Lamp( V( cx, -952.5f, BF + 2.9f ), 9, new Color( 1f, .92f, .78f ) * 1.6f, bh ); Lamp( V( 112, -953, BF + 2.5f ), 8, new Color( 1f, .92f, .78f ) * 1.5f, bh );
}

// ---- boat storage: two-tier racks, a lifting hoist that takes boats off their trailers, trailer parking; kayak rental on the walk
var by = Grp( "Boat yard" ); {
	Pad( "mroad", 106.4f, -929.6f, 117.84f, -906, 3.9f, .004f ); string[] covv = { null, "coral", "turq", "sky", "green" }, rowv = { null, "varnished", "faded" };
	In( "steelw", () => { for ( int i = 0; i <= 6; i++ ) { float y = -929.1f + i * 2.35f; foreach ( float x in new[] { 107.3f, 110.7f } ) { Rod( STL, V( x, y, D ), V( x, y, D + 3.9f ), .12f ); Box( STL, V( x - .14f, y - .14f, D ), V( x + .14f, y + .14f, D + .02f ) ); } foreach ( float z in new[] { .5f, 2.35f, 3.84f } ) Rod( STL, V( 107.3f, y, D + z ), V( 110.7f, y, D + z ), .08f, .12f ); } foreach ( float x in new[] { 107.7f, 110.3f } ) foreach ( float z in new[] { .62f, 2.47f } ) Rod( STL, V( x, -929.1f, D + z ), V( x, -915f, D + z ), .1f, .1f ); } );
	for ( int t = 0; t < 2; t++ ) for ( int i = 0; i < 6; i++ ) { if ( (t, i) is (0, 1) or (0, 4) or (1, 3) or (1, 5) ) continue; var o = V( 106.75f, -927.92f + i * 2.35f, D + .67f + t * 1.85f ); if ( (i + t) % 3 == 0 ) Moor( "boat_rowing_clinker", rowv[(i + 2 * t) % 3], o + V( .3f, 0, 0 ), 0, 1.87f, by ); else Moor( "boat_covered", covv[(i * 2 + t) % 5], o, 0, 2.3f, by ); }
	// hoist: two portal frames on wheels, slings under the boat, its road trailer waiting below
	KitPut( "boat_hoist", V( 111.4f, -910.5f, D ), 90, by );
	Moor( "boat_skiff", null, V( 108.9f, -910.5f, D + 1.75f ), 0, 2.5f, by );
	KitPut( "boat_trailer", V( 110.9f, -910.5f, D + .01f ), 90, by );
	// sign, rope fence round the back
	In( "palet", () => { foreach ( float y in new[] { -907.4f, -904.6f } ) Cyl( WW, V( 117.3f, y, D - .5f ), V( 117.3f, y, D + 2.9f ), .07f, 8 ); } ); Text2( "BOAT STORAGE", "mwhite", "navy~!", V( 117.42f, -906, D + 2.6f ), V( 0, 1, 0 ), .25f, 2.7f, .42f ); Text2( "TRAILER PARKING", "turq", "ink~!", V( 117.42f, -906, D + 2.15f ), V( 0, 1, 0 ), .19f, 2.7f, .36f );
	Ropes( new Vector2( 117, -930 ), new Vector2( 105.9f, -930 ), new Vector2( 105.9f, -885.5f ), new Vector2( 116.8f, -885.5f ) );
	// a pickup with its boat trailer in the bays
	Put( "vista_pickup", V( 109.7f, -892, D - .039f ), 180, by, 1, null, true, new Color( .75f, .85f, .85f ) ); Solid( by.Children.Last(), V( -98, -36, 6 ), V( 98, 36, 66 ) ); KitPut( "boat_trailer", V( 115.35f, -892, D + .01f ), 270, by, "white" ); Moor( "boat_covered", "coral", V( 117.65f, -892, D + .57f ), 180, 2.3f, by );
	// kayak rental: a hut with a counter towards the walk, a rack of kayaks, paddles, a tap to rinse them
	Pad( "walk", 105.2f, -933.9f, 111, -930.4f, 2.3f ); Joinw( "walk", 105.2f, 111, WN, 1, 1.005f ); Pad( "walk", 111, WN + 2.3f, 117.84f, -930.4f, 2.3f ); Joinw( "walk", 111, 117.84f, WN, 1, 2.305f ); { float x0 = 107, x1 = 110.4f, y0 = -933.3f, y1 = -930.7f, f = D + .03f; Vector2 P2( float x, float y ) => new( x, y ); var c = new[] { (.4f, 3f, 1f, 2.1f) }; var d = new[] { (.7f, 1.75f, 0f, 2.29f) }; Side( "butter", P2( x0, y0 ), P2( x1, y0 ), f, 2.6f, c, 0, .12f ); Side( "butter", P2( x1, y0 ), P2( x1, y1 ), f, 2.6f, null, 0, .12f ); Side( "butter", P2( x1, y1 ), P2( x0, y1 ), f, 2.6f, null, 0, .12f ); Side( "butter", P2( x0, y1 ), P2( x0, y0 ), f, 2.6f, d, 0, .12f );
		In( "tan", () => { Quad( WOD, V( x0, y0, f ), V( x1, y0, f ), V( x1, y1, f ), V( x0, y1, f ) ); Box( WOD, V( x0 + .3f, y0 - .32f, f + .97f ), V( x0 + 3.1f, y0 + .45f, f + 1.02f ) ); foreach ( float x in new[] { x0 + .5f, x0 + 2.9f } ) Rod( WOD, V( x, y0 - .02f, f + .6f ), V( x, y0 - .28f, f + .96f ), .05f ); } ); HipClay( (x0 + x1) / 2, (y0 + y1) / 2, f + 2.6f, 2.25f, 1.9f, .95f ); In( "mwhite", () => { Rod( GEL, V( x0 + .3f, y0 - .02f, f + 2.13f ), V( x0 + .3f, y0 - .75f, f + 2.25f ), .04f ); Rod( GEL, V( x0 + 3.1f, y0 - .02f, f + 2.13f ), V( x0 + 3.1f, y0 - .75f, f + 2.25f ), .04f ); } ); In( "coral", () => OBox( GEL, V( x0 + .3f, y0 - .8f, f + 2.24f ), V( 2.8f, 0, 0 ), V( 0, .79f, -.12f ), V( 0, 0, .03f ) ) ); Text2( "KAYAK RENTAL", "mwhite", "navy~!", V( (x0 + x1) / 2, y0 - .09f, f + 2.42f ), V( 1, 0, 0 ), .22f, 2.6f, .3f );
		KitPut( "boat_kayak_rack", V( 113.6f, -931.45f, D ), 0, by );
		foreach ( var (y, ver) in new[] { (-932.7f, "red"), (-932.1f, "green") } ) KitPut( "oars_leaning", V( 110.9f, y, D ), 90, by, ver ); Out( "Boat yard", by ); Leafed( V( x0, y1, f ), V( 0, -1, 0 ), .7f, 1.05f, .12f, new Color( .2f, .66f, .66f ), by ); }
}

// ---- slipway (lies on the sand, so the beach stays open to walkers), pier, pontoon, harbourmaster, moored boats
var mar = Grp( "Marina" ); {
	const float rx0 = 97, rx1 = 104.5f; var rz = new List<float> { D }; for ( float y = -972; y >= -1010; y -= 1 ) { float h = -9; for ( float x = rx0 - .3f; x <= rx1 + .31f; x += .81f ) for ( float e = -.25f; e <= .26f; e += .25f ) h = MathF.Max( h, Ground( x, y + e ) ); rz.Add( MathF.Min( rz[^1], h + .06f ) ); }
	for ( int i = 0; i + 1 < rz.Count; i++ ) { float ya = -971 - i, yb = ya - 1, za = rz[i], zb = rz[i + 1]; In( ya > -994 ? "mroad" : ya > -998 ? "tan" : "weed", () => { Quad( ya > -998 ? PNT : ROU, V( rx0, yb, zb ), V( rx1, yb, zb ), V( rx1, ya, za ), V( rx0, ya, za ) ); } ); In( "edge", () => { foreach ( float x in new[] { rx0 - .25f, rx1 } ) Prism( PNT, Rect( .25f, 1f ), V( x + .125f, ya, za - .47f ), V( x + .125f, yb, zb - .47f ) ); } ); In( "groove~!", () => { foreach ( float u in new[] { .25f, .75f } ) { float y = ya - u, z = za + (zb - za) * u + .006f; Quad( ROU, V( rx0 + .1f, y - .05f, z ), V( rx1 - .1f, y - .05f, z ), V( rx1 - .1f, y, z + .05f * (za - zb) ), V( rx0 + .1f, y, z + .05f * (za - zb) ) ); } } ); }
	float pz = D, px = 116; Lay( px - 1.4f, px + 1.4f, -1001, -971.2f, pz, true );
	In( "palet", () => { foreach ( float x in new[] { px - 1.1f, px, px + 1.1f } ) Tb( WW, V( x, -1001, pz - .19f ), V( x, -971.3f, pz - .19f ), .16f, .28f ); for ( float y = -976.5f; y > -1001.2f; y -= 4 ) { Tb( WW, V( px - 1.6f, y, pz - .48f ), V( px + 1.6f, y, pz - .48f ), .3f, .3f ); foreach ( int s in new[] { -1, 1 } ) { float g = Ground( px + s * 1.25f, y ) - 1.5f; Cyl( WW, V( px + s * 1.25f, y, g ), V( px + s * 1.25f, y, pz - .05f ), .16f, 10 ); if ( y < -984 && y > -1000 ) Tb( WW, V( px + s * 1.42f, y, g + 1.7f ), V( px + s * 1.42f, y - 3.9f, pz - .7f ), .06f, .18f ); } if ( y < -984 ) Tb( WW, V( px - 1.25f, y + .2f, Ground( px, y ) + .5f ), V( px + 1.25f, y + .2f, pz - .7f ), .06f, .18f ); } } );
	Rail( "mwhite", V( px - 1.35f, -973, pz ), V( px - 1.35f, -1000.9f, pz ) ); Rail( "mwhite", V( px + 1.35f, -973, pz ), V( px + 1.35f, -1000.9f, pz ) );
	var ga = V( px, -1000.9f, pz ); var gb = V( px, -1017.5f, 8.72f ); var gd = (gb - ga); In( "steelw", () => { foreach ( int s in new[] { -1, 1 } ) { var o = V( s * .75f, 0, 0 ); Rod( STL, ga + o + V( 0, 0, -.08f ), gb + o + V( 0, 0, .02f ), .08f, .16f ); Rod( STL, ga + o + V( 0, 0, 1.05f ), gb + o + V( 0, 0, 1.12f ), .06f ); for ( int k = 0; k <= 10; k++ ) { var q = ga + o + gd * (k / 10f); Rod( STL, q, q + V( 0, 0, 1.07f ), .05f ); if ( k < 10 ) Rod( STL, q, q + gd / 10 + V( 0, 0, 1.05f ), .035f ); } } OBox( STL, gb + V( -.72f, 0, -.02f ), V( 1.44f, 0, 0 ), -gd, V( 0, 0, .04f ) ); for ( int k = 1; k < 40; k++ ) { var q = ga + gd * (k / 40f) + V( -.68f, 0, .03f ); Box( STL, q, q + V( 1.36f, .04f, .015f ) ); } } );
	Lay( px - 1.3f, px + 1.3f, -1046, -1016, 8.68f, true ); foreach ( float y in new[] { -1024f, -1033f, -1042f } ) Lay( px - 9.3f, px - 1.31f, y - .6f, y + .6f, 8.68f, false );
	In( "concd", () => { for ( float y = -1044.6f; y < -1016; y += 3.4f ) Box( ROU, V( px - 1.15f, y - 1.3f, 7.4f ), V( px + 1.15f, y + 1.3f, 8.6f ) ); foreach ( float y in new[] { -1024f, -1033f, -1042f } ) foreach ( float x in new[] { px - 3f, px - 5.6f, px - 8.2f } ) Box( ROU, V( x - .9f, y - .5f, 7.5f ), V( x + .9f, y + .5f, 8.6f ) ); } );
	In( "steelw", () => { foreach ( var (x, y) in new[] { (px + 1.55f, -1019f), (px + 1.55f, -1031f), (px + 1.55f, -1043f), (px - 9.55f, -1024f), (px - 9.55f, -1033f), (px - 9.55f, -1042f) } ) { Cyl( STL, V( x, y, -2 ), V( x, y, 11.6f ), .2f, 14 ); Lathe( STL, V( x, y, 11.6f ), new[] { (.24f, 0f), (0f, .32f) }, 14 ); } } );
	void Cleat( float x, float y, bool alongX ) => In( "dark", () => { var q = V( x, y, 8.68f ); Box( STL, q - V( .05f, .05f, 0 ), q + V( .05f, .05f, .07f ) ); var d = alongX ? V( .17f, 0, 0 ) : V( 0, .17f, 0 ); Rod( STL, q - d + V( 0, 0, .09f ), q + d + V( 0, 0, .09f ), .045f ); } );
	In( "mwhite", () => { foreach ( float y in new[] { -1026.5f, -1035.5f } ) Box( GEL, V( px + .85f, y - .12f, 8.68f ), V( px + 1.09f, y + .12f, 9.7f ) ); } ); In( "sky", () => { foreach ( float y in new[] { -1026.5f, -1035.5f } ) Box( GEL, V( px + .82f, y - .15f, 9.7f ), V( px + 1.12f, y + .15f, 9.8f ) ); } );
	// berths: x of the stern, y of the centre line, kit boat and version, hull length, beam, height, draught, stern behind origin, y of the finger edge
	foreach ( var (bx, yy, id, ver, len, w, h, dr, aft, fy) in new[] { (113.6f, -1026f, "boat_skiff", (string)null, 5f, 2f, .83f, .24f, 2.5f, -1024.6f), (114f, -1030.8f, "boat_sloop", null, 7.4f, 2.5f, 1.17f, .42f, 3.7f, -1032.4f), (113.4f, -1034.7f, "boat_dinghy_sail", "coral", 4.2f, 1.6f, .58f, .16f, 2.1f, -1033.6f), (113.2f, -1040.4f, "boat_tender", "white", 2.9f, 1.6f, .5f, .14f, 1.4f, -1041.4f) } )
	{
		float sg = MathF.Sign( fy - yy ); Moor( id, ver, V( bx, yy, 8 - dr ), 180, aft, mar ); float top = 8 - dr + h;
		foreach ( var (s, o) in new[] { (.08f, .9f), (.8f, -.8f) } ) { float x = bx - len * s; Cleat( x + o, fy + sg * .16f, true ); float hb = s < .5f ? w / 2 * .88f : w / 2 * .62f; Sag( "mrope~", V( x, yy + sg * hb, top + .06f + (s > .5f ? .15f * h : 0) ), V( x + o, fy + sg * .16f, 8.78f ), .05f, .03f ); } if ( id != "boat_tender" ) foreach ( float s in new[] { .25f, .5f } ) KitPut( "fender_long", V( bx - len * s, yy + sg * (w / 2 + .09f), top + .02f ), 0, mar, id == "boat_sloop" ? "navy" : null, .62f, null, false );
	}
	// day cruiser north of the first finger, jet skis south of the last, two pedal boats for hire along the main pontoon
	Moor( "boat_cruiser", "sand", V( 113.5f, -1021.7f, 7.52f ), 180, 3.85f, mar ); foreach ( var (x, xc) in new[] { (112.8f, 113.7f), (108f, 107.3f) } ) { Cleat( xc, -1023.56f, true ); Sag( "mrope~", V( x, -1022.75f, 8.82f ), V( xc, -1023.56f, 8.78f ), .05f, .03f ); } foreach ( float x in new[] { 112.2f, 109.4f } ) KitPut( "fender_long", V( x, -1023.2f, 8.75f ), 0, mar, "navy", .62f, null, false );
	Moor( "boat_jetski", null, V( 113.9f, -1043.4f, 7.73f ), 180, 1.48f, mar ); Moor( "boat_jetski", "turq", V( 110.4f, -1043.45f, 7.73f ), 180, 1.48f, mar ); foreach ( float x in new[] { 111.3f, 107.9f } ) { Cleat( x, -1042.44f, true ); Sag( "mrope~", V( x, -1043.3f, 8.32f ), V( x, -1042.44f, 8.78f ), .04f, .025f ); }
	Moor( "boat_pedal", "coral", V( 118.4f, -1029.2f, 7.8f ), 90, 1.4f, mar ); Moor( "boat_pedal", null, V( 118.4f, -1025.4f, 7.8f ), 90, 1.4f, mar ); foreach ( float y in new[] { -1026.7f, -1022.9f } ) { Cleat( px + 1.12f, y, false ); Sag( "mrope~", V( 117.9f, y + .1f, 8.42f ), V( px + 1.12f, y, 8.78f ), .03f, .025f ); }
	Moor( "boat_fishing", null, V( 119.3f, -1041.5f, 7.3f ), 90, 4.3f, mar ); foreach ( var (y0, y1, x) in new[] { (-1040.7f, -1039.2f, 118.1f), (-1033.9f, -1035.3f, 118.5f) } ) { Cleat( px + 1.12f, y1, false ); Sag( "mrope~", V( x, y0, 9 ), V( px + 1.12f, y1, 8.78f ), .06f, .035f ); } KitPut( "rope_coil", V( px + .9f, -1038f, 8.69f ), 40, mar ); KitPut( "lifebuoy_post", V( px - 1f, -1029f, 8.69f ), 90, mar );
	Out( "Slipway and pontoon", mar ); Ladder( "yel", V( px - .4f, -1046.1f, 6.6f ), 8.68f, V( 0, -1, 0 ), false, mar ); Out( "Pontoon ladder", mar );
	// harbourmaster's hut on its own deck between slipway and pier
	{ float x0 = 108.4f, x1 = 112.4f, y0 = -977.4f, y1 = -973.2f, f = D + .025f; Vector2 P2( float x, float y ) => new( x, y ); Lay( 107.2f, 113.6f, -978.6f, -971.2f, D, true, .3f, .34f ); In( "palet", () => { foreach ( float x in new[] { 107.5f, 110.4f, 113.3f } ) foreach ( float y in new[] { -978.3f, -975f } ) Cyl( WW, V( x, y, Ground( x, y ) - .8f ), V( x, y, D - .05f ), .13f, 8 ); } );
		var s = new[] { (.45f, 3.55f, .9f, 2.1f) }; var e = new[] { (.5f, 3.7f, .9f, 2.1f) }; var d = new[] { (1.3f, 2.4f, 0f, 2.33f) }; Side( "sfoam", P2( x0, y0 ), P2( x1, y0 ), f, 2.65f, s, 0, .14f ); Side( "sfoam", P2( x1, y0 ), P2( x1, y1 ), f, 2.65f, e, 0, .14f ); Side( "sfoam", P2( x1, y1 ), P2( x0, y1 ), f, 2.65f, d, 0, .14f ); Side( "sfoam", P2( x0, y1 ), P2( x0, y0 ), f, 2.65f, e, 0, .14f ); Glaze( P2( x0, y0 ), P2( x1, y0 ), f, s ); Glaze( P2( x1, y0 ), P2( x1, y1 ), f, e ); Glaze( P2( x0, y1 ), P2( x0, y0 ), f, e );
		In( "tan", () => Quad( WOD, V( x0, y0, f ), V( x1, y0, f ), V( x1, y1, f ), V( x0, y1, f ) ) ); HipClay( 110.4f, -975.3f, f + 2.65f, 2.65f, 2.75f, 1.2f ); Text2( "HARBORMASTER", "mwhite", "navy~!", V( 110.4f, y1 + .09f, f + 2.52f ), V( -1, 0, 0 ), .2f, 2.5f, .26f );
		Rail( "mwhite", V( 107.25f, -972.4f, D ), V( 107.25f, -978.5f, D ), V( 113.55f, -978.5f, D ), V( 113.55f, -972.4f, D ) ); In( "mwhite", () => { Cyl( STL, V( 113.1f, -978f, D ), V( 113.1f, -978f, D + 7.6f ), .05f, 8 ); Rod( STL, V( 112.2f, -978f, D + 5.6f ), V( 114f, -978f, D + 5.6f ), .04f ); } ); In( "coral", () => { Vector3 W( int i, float z ) => V( 113.12f + i * .3f, -978f + MathF.Sin( i * 1.25f ) * .09f, D + z ); for ( int i = 0; i < 5; i++ ) { var q = new[] { W( i, 6.6f ), W( i + 1, 6.6f ), W( i + 1, 7.5f ), W( i, 7.5f ) }; Face( GEL, q ); Face( GEL, q.Reverse().ToArray() ); } } );
		KitPut( "desk_writing", V( 110.4f, y0 + .55f, f ), 180, mar, "white" ); KitPut( "chair_visitor_timber", V( 110.4f, y0 + 1.35f, f ), 6, mar, "foam" ); Out( "Harbormaster", mar ); Leafed( V( x1, y1, f ), V( -1, 0, 0 ), 1.3f, 1.1f, .14f, new Color( .95f, .52f, .43f ), mar ); }
	// dinghy park on the sand beside the pier, inside a rope fence
	Ropes( new Vector2( 118.4f, -972.4f ), new Vector2( 118.4f, -979.6f ), new Vector2( 127, -979.6f ), new Vector2( 127, -972.4f ) ); int no = 0; foreach ( var (x, id, ver, aft, cv) in new[] { (119.6f, "boat_dinghy_sail", "sky", 2.1f, (string)null), (121.7f, "boat_rowing_clinker", "faded", 1.87f, "teak"), (123.8f, "boat_dinghy_sail", "butter", 2.1f, "pale"), (125.9f, "boat_covered", "green", 2.3f, null) } ) { float ya = -978.6f, za = Ground( x, ya ), zb = Ground( x, ya + 3 ); no++; float pt = MathF.Atan2( zb - za, 3 ) * 180 / MathF.PI; Moor( "boat_cradle", cv, V( x, ya, za + .02f ), 90, 2f, mar, pt ); Moor( id, ver, V( x, ya, za + .24f ), 90, aft, mar, pt ); }
	// slipway sign and rinse tap at the yard edge
	In( "steelw", () => { foreach ( float x in new[] { 105.1f, 106.7f } ) Rod( STL, V( x, -971.6f, D - 1 ), V( x, -971.6f, D + 2.3f ), .07f ); Cyl( STL, V( 95.4f, -965.4f, D - .3f ), V( 95.4f, -965.4f, D + 1.1f ), .05f, 8 ); Rod( STL, V( 95.4f, -965.4f, D + 1f ), V( 95.65f, -965.4f, D + .94f ), .04f ); } ); Text2( "PUBLIC SLIPWAY", "turq", "ink~!", V( 105.9f, -971.54f, D + 2.05f ), V( -1, 0, 0 ), .19f, 2.4f, .42f ); Text2( "KEEP CLEAR", "mwhite", "navy~!", V( 105.9f, -971.54f, D + 1.65f ), V( -1, 0, 0 ), .16f, 2.4f, .32f );
	Out( "Dinghy park and signs", mar );
	foreach ( var (id, x, y, s) in new[] { ("p:naupaka", 126f, -849f, .9f), ("p:dune_grass", 128.4f, -849.3f, 1f), ("p:naupaka", 103f, -944.6f, 1f), ("p:naupaka", 106.4f, -945f, .9f), ("p:dune_grass", 104.8f, -943.6f, 1.1f), ("p:agave", 109f, -944f, .9f), ("p:dune_grass", 110.6f, -943.2f, 1f), ("p:naupaka", 113f, -944.4f, .9f), ("p:dune_grass", 114.7f, -943.4f, .9f), ("p:naupaka", 99.6f, -950.4f, 1f), ("p:dune_grass", 99.2f, -954.4f, 1.1f), ("p:dune_grass", 98.4f, -960.6f, 1f), ("p:agave", 99.4f, -958.6f, .8f), ("p:dune_grass", 94.6f, -973.6f, 1f), ("p:dune_grass", 106f, -975.4f, .9f), ("p:naupaka", 116.6f, -882.6f, .9f), ("p:agave", 115.6f, -879.4f, .9f), ("p:dune_grass", 113.8f, -881.8f, 1.1f), ("p:naupaka", 114.6f, -870.6f, 1f), ("p:dune_grass", 116.7f, -867.8f, 1.1f), ("p:dune_grass", 112.6f, -868.6f, 1f), ("p:agave", 116.4f, -860f, 1f), ("p:naupaka", 114.4f, -857.6f, 1.1f), ("p:dune_grass", 116.6f, -855.4f, 1f), ("p:naupaka", 104.4f, -890f, 1f), ("p:dune_grass", 104.6f, -899.4f, 1f), ("p:naupaka", 104.4f, -912f, 1.1f), ("p:dune_grass", 104.2f, -924f, 1f) } ) Plant( id, x, y, mar, s );
}

// ======================================================================= edges of the port: rock armour, planting, footpath to Surfside (world metres)
var edges = Grp( "Port edges" ); {
	// one rock revetment from the quay to the eastern hill, and a short one between quay and bluff
	int k = 0; void Armour( float x0, float x1 ) { for ( float x = x0; x < x1; x += 1.3f ) { foreach ( var (y, r) in new[] { (-993.2f, .62f), (-996.4f, .95f), (-999.6f, 1.1f), (-1002.8f, 1.15f), (-1006f, 1.15f) } ) { float X = x + Rn( -.5f, .5f ), Y = y + Rn( -1.9f, 1.9f ), R = r * (Rn() < .2f ? Rn( 1.2f, 1.6f ) : Rn( .5f, 1.1f )); if ( x1 < 400 ) X = MathF.Min( X, 368.5f - R * 1.4f ); else X = MathF.Max( X, 433.6f + R * 1.4f ); Boulder( V( X, Y, Ground( X, Y ) + R * .05f ), R ); } if ( ++k % 24 == 0 ) Out( "Rock armour", edges ); } Out( "Rock armour", edges ); }
	Armour( 434.8f, 545 ); Armour( 353, 367.6f );
	// worn gravel footpath from the port road round the foot of the bluff to the end of Surfside's dune boardwalk (about 305, -939)
	var way = new Vector2[] { new( 352.4f, -853.4f ), new( 354, -866 ), new( 356.4f, -888 ), new( 356.6f, -912 ), new( 355, -932 ), new( 349, -946 ), new( 338, -951 ), new( 322, -950 ), new( 313, -946.2f ), new( 307.4f, -941.6f ), new( 305f, -938.9f ) }; var c = new List<Vector2>();
	for ( int i = 0; i + 1 < way.Length; i++ ) { Vector2 a = way[Math.Max( 0, i - 1 )], b = way[i], d = way[i + 1], e = way[Math.Min( way.Length - 1, i + 2 )]; int q = Math.Max( 1, (int)MathF.Round( (d - b).Length / 1.5f ) ); for ( int j = 0; j < q; j++ ) { float t = (float)j / q; c.Add( (b * 2 + (d - a) * t + (a * 2 - b * 5 + d * 4 - e) * t * t + (b * 3 - a - d * 3 + e) * t * t * t) * .5f ); } } c.Add( way[^1] );
	Vector2 Nr( int i ) { var d = (c[Math.Min( c.Count - 1, i + 1 )] - c[Math.Max( 0, i - 1 )]).Normal; return new( -d.y, d.x ); } Vector3 Pt( int i, float o, float up ) { var p = c[i] + Nr( i ) * o; float g = Ground( p.x, p.y ); foreach ( float s in new[] { -.6f, .6f } ) { var q = c[i] + Nr( i ) * o + new Vector2( Nr( i ).y, -Nr( i ).x ) * s; if ( up > 0 ) g = MathF.Max( g, Ground( q.x, q.y ) ); } return V( p.x, p.y, g + up ); } float Hw( int i, int s ) => s * (.85f + .22f * MathF.Sin( i * .9f + s * 2 ));
	In( "path", () => { for ( int i = 0; i + 1 < c.Count; i++ ) { var o0 = new[] { Pt( i, Hw( i, -1 ) - .35f, -.1f ), Pt( i, Hw( i, -1 ), .035f ), Pt( i, 0, .05f ), Pt( i, Hw( i, 1 ), .035f ), Pt( i, Hw( i, 1 ) + .35f, -.1f ) }; int n = i + 1; var o1 = new[] { Pt( n, Hw( n, -1 ) - .35f, -.1f ), Pt( n, Hw( n, -1 ), .035f ), Pt( n, 0, .05f ), Pt( n, Hw( n, 1 ), .035f ), Pt( n, Hw( n, 1 ) + .35f, -.1f ) }; for ( int j = 0; j < 4; j++ ) Quad( GRV, o0[j], o1[j], o1[j + 1], o0[j + 1] ); } } );
	In( "palet", () => { foreach ( int i in new[] { 14, 32, 46, 60, 74 } ) if ( i < c.Count ) { var p = Pt( i, 1.7f, 0 ); Tb( WW, p - V( 0, 0, .5f ), p + V( 0, 0, 1f ), .13f, .13f ); } } ); In( "yline~!", () => { foreach ( int i in new[] { 14, 32, 46, 60, 74 } ) if ( i < c.Count ) { var p = Pt( i, 1.7f, 0 ); Box( PNT, p + V( -.07f, -.07f, .78f ), p + V( .07f, .07f, .88f ) ); } } );
	void Finger( float x, float y, float yaw, string a, string b ) { float g = Ground( x, y ), r = yaw * MathF.PI / 180; var t = V( MathF.Cos( r ), MathF.Sin( r ), 0 ); var n = Vector3.Cross( t, Vector3.Up ); In( "palet", () => Tb( WW, V( x, y, g - .6f ), V( x, y, g + 2.6f ), .13f, .13f ) ); int j = 0; foreach ( var s in new[] { a, b } ) { float z = g + 2.38f - j++ * .34f, w = s.Length * .135f + .15f; Text2( s, "signg", "ink~!", V( x, y, z ) + n * .13f, t, .17f, w, .28f ); In( "signg", () => OBox( PNT, V( x, y, z - .14f ) - t * (w / 2) - n * .08f, t * w, -n * .04f, V( 0, 0, .28f ) ) ); Words( s.Replace( '<', '#' ).Replace( '>', '<' ).Replace( '#', '>' ), V( x, y, z ) - n * .135f, -t, .17f, "ink~!" ); } }
	Finger( 350.6f, -854.6f, 0, "COAST PATH", "SURFSIDE" ); Finger( 307f, -937.8f, 90, "COAST PATH", "PORT SABLE" );
	Out( "Footpath", edges );
	// apron that closes the gap between the slanting end of the road and the yard; sand and stone over the foot of the fence
	In( "asph", () => Face( ASP, new[] { V( 409.9f, -857.25f, 12.282f ), V( 416.5f, -857.25f, 12.282f ), V( 416.5f, -854.6f, 12.282f ), V( 414.6f, -851.9f, 12.282f ), V( 411.25f, -848f, 12.282f ), V( 410.6f, -849f, 12.282f ) } ) ); In( "conc", () => { Rod( ROU, V( 416.6f, -857.2f, 12.18f ), V( 416.6f, -854.55f, 12.18f ), .25f, .5f ); Rod( ROU, V( 416.6f, -854.55f, 12.179f ), V( 414.7f, -851.85f, 12.179f ), .25f, .5f ); Rod( ROU, V( 414.7f, -851.85f, 12.178f ), V( 411.4f, -848f, 11.98f ), .25f, .5f ); } ); Out( "Gate apron", edges );
	for ( float x = 372; x < 520; x += 6.5f ) { if ( x is > 398 and < 429 ) continue; Boulder( V( x + Rn( -1, 1 ), -860.4f + Rn( -.2f, .4f ), Ground( x, -860.4f ) + .1f ), Rn( .3f, .6f ) ); } for ( float y = -868; y > -985; y -= 7 ) { Boulder( V( 361.3f + Rn( -.5f, .2f ), y, Ground( 361, y ) + .1f ), Rn( .3f, .7f ) ); Boulder( V( 524.8f + Rn( 0, .8f ), y - 3, Ground( 525, y - 3 ) + .1f ), Rn( .4f, .9f ) ); } Out( "Boundary stones", edges );
	foreach ( var (id, x, y, s) in new[] { ("pine_bush_low_a", 377f, -859.4f, 1f), ("p:naupaka", 384f, -859.6f, 1f), ("p:naupaka", 391.4f, -859.3f, 1f), ("p:dune_grass", 397f, -858.8f, 1.1f), ("p:dune_grass", 419.6f, -857.4f, 1f), ("p:agave", 427.4f, -858.2f, 1f), ("p:naupaka", 431f, -859.5f, 1f), ("pine_bush_low_a", 440f, -859.3f, 1f), ("pine_bush_regular_a", 452f, -859f, 1f), ("p:naupaka", 463f, -859.4f, 1f), ("pine_bush_low_a", 476f, -859.2f, 1f), ("pine_bush_regular_a", 491f, -859.3f, 1f), ("p:dune_grass", 351f, -857f, 1f), ("p:naupaka", 359.8f, -872f, 1f), ("p:naupaka", 360f, -893f, 1f), ("pine_bush_low_a", 359.9f, -906f, 1f), ("p:naupaka", 360f, -926f, 1f), ("pine_bush_regular_a", 359.6f, -943f, 1f), ("p:naupaka", 359.4f, -960f, 1f), ("p:dune_grass", 358f, -975f, 1f), ("p:dune_grass", 342f, -953.6f, 1f), ("p:naupaka", 326f, -953f, 1f), ("p:dune_grass", 309f, -948.6f, 1f), ("p:dune_grass", 298.5f, -942f, 1f), ("pine_bush_low_a", 528f, -884f, 1f), ("pine_bush_regular_a", 528.6f, -921f, 1f), ("p:naupaka", 527.4f, -957f, 1f), ("p:naupaka", 470f, -989f, 1f), ("p:naupaka", 496f, -988.6f, 1f), ("p:dune_grass", 445f, -988.4f, 1f) } ) Plant( id, x, y, edges, s );
}
// Swimming and buoyancy come from the "Sable Sound" WaterBody in roads.cs.
foreach ( var g in root.Children.Where( g => g.Name is not ("Marina" or "Marina road" or "Boat house and marine store" or "Boat yard" or "Port edges") ).ToArray() ) g.WorldPosition += new Vector3( SHIFT * U, 0, 0 );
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
string fitted = FitAll( "Port Sable" );
return new { fitted, faceTotal, boxes, objects = root.GetAllObjects( true ).Count(), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
