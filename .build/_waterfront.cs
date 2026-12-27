#line 1 "lib.cs"
// Shared builder library, joined in front of build scripts by `sb.py cs lib.cs <script>`.
// Metres in, inches out. Faces are wound counter-clockwise seen from outside.
const float U = 39.37008f;
var scene = Editor.SceneEditorSession.Active.Scene;
if ( scene.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "Open scenes/ironvale_county.scene first" );
using var sceneScope = scene.Push();
var clock = System.Diagnostics.Stopwatch.StartNew();
var matCache = new Dictionary<string, Material>(); var modelCache = new Dictionary<string, Model>();
async Task Mats( params string[] ids ) { foreach ( var id in ids ) { var m = id.Contains( '/' ) ? Material.Load( id ) : await Cloud.Load<Material>( "facepunch." + id ); if ( m is null || m.IsError ) throw new Exception( "material " + id ); matCache[id] = m; } }
async Task Models( string ids ) { foreach ( var id in ids.Split( new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries ) ) { var m = id.Contains( '/' ) ? Model.Load( id ) : await Cloud.Load<Model>( "facepunch." + id ); if ( m is null || m.IsError ) throw new Exception( "model " + id ); modelCache[id] = m; } }
GameObject Root( string name ) { foreach ( var g in scene.GetAllObjects( true ).Where( g => g.Name == name && g.Parent == scene ).ToArray() ) g.DestroyImmediate(); var go = new GameObject( true, name ); go.Tags.Add( "world" ); go.NetworkMode = NetworkMode.Never; return go; }

// texture repeat in metres per material; anything unlisted repeats every 3.25 m (128 units)
var repeat = new Dictionary<string, float>();
var faces = new List<(string m, Vector3[] p, Vector2[] uv)>();
void Face( string m, Vector3[] p, Vector2[] uv = null )
{
	if ( uv is null )
	{
		var n = Vector3.Cross( p[1] - p[0], p[2] - p[0] ); float r = repeat.GetValueOrDefault( m, 3.2512f );
		float ax = MathF.Abs( n.x ), ay = MathF.Abs( n.y ), az = MathF.Abs( n.z );
		uv = p.Select( v => az >= ax && az >= ay ? new Vector2( v.x, -v.y ) / r : ax >= ay ? new Vector2( v.y, -v.z ) / r : new Vector2( v.x, -v.z ) / r ).ToArray();
	}
	faces.Add( (m, p, uv) );
}
void Quad( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) => Face( m, new[] { a, b, c, d } );
void Box( string m, Vector3 lo, Vector3 hi )
{
	Vector3 V( int i ) => new( (i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z );
	Quad( m, V( 0 ), V( 2 ), V( 3 ), V( 1 ) ); Quad( m, V( 4 ), V( 5 ), V( 7 ), V( 6 ) ); Quad( m, V( 0 ), V( 1 ), V( 5 ), V( 4 ) );
	Quad( m, V( 3 ), V( 2 ), V( 6 ), V( 7 ) ); Quad( m, V( 2 ), V( 0 ), V( 4 ), V( 6 ) ); Quad( m, V( 1 ), V( 3 ), V( 7 ), V( 5 ) );
}
// Extrude a closed 2D section (counter-clockwise looking back along the member) from a to b.
void Extrude( string m, Vector2[] s, Vector3 a, Vector3 b, Vector3 up )
{
	var f = (b - a).Normal; var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal; float len = (b - a).Length, at = 0, rep = repeat.GetValueOrDefault( m, 1f );
	Vector3 P( Vector3 o, Vector2 q ) => o + r * q.x + w * q.y;
	for ( int i = 0; i < s.Length; i++ )
	{
		var q = s[i]; var n = s[(i + 1) % s.Length]; float e = (n - q).Length;
		Face( m, new[] { P( a, q ), P( a, n ), P( b, n ), P( b, q ) }.Reverse().ToArray(), new[] { new Vector2( at, 0 ), new Vector2( at + e, 0 ), new Vector2( at + e, len ), new Vector2( at, len ) }.Reverse().Select( v => v / rep ).ToArray() ); at += e;
	}
}
// Rolled I/H section made of its three plates.
void IBeam( string m, Vector3 a, Vector3 b, Vector3 up, float depth, float width, float web = .012f, float flange = .018f )
{
	float d = depth / 2, w = width / 2, t = web / 2;
	Extrude( m, new Vector2[] { new( -w, -d ), new( w, -d ), new( w, -d + flange ), new( t, -d + flange ), new( t, d - flange ), new( w, d - flange ), new( w, d ), new( -w, d ), new( -w, d - flange ), new( -t, d - flange ), new( -t, -d + flange ), new( -w, -d + flange ) }, a, b, up );
}
void Bar( string m, Vector3 a, Vector3 b, float w, float h ) => Extrude( m, new Vector2[] { new( -w / 2, -h / 2 ), new( w / 2, -h / 2 ), new( w / 2, h / 2 ), new( -w / 2, h / 2 ) }, a, b, MathF.Abs( (b - a).Normal.z ) > .95f ? Vector3.Forward : Vector3.Up );
int faceTotal = 0;
MeshComponent Flush( string name, GameObject parent, bool solid = true, float smooth = 0, Color? tint = null, bool shadows = true )
{
	if ( faces.Count == 0 ) return null;
	var c = Vector3.Zero; foreach ( var f in faces ) c += f.p[0]; c /= faces.Count; c = new Vector3( MathF.Round( c.x ), MathF.Round( c.y ), MathF.Round( c.z ) );
	var go = new GameObject( false, name ); go.Parent = parent; go.WorldPosition = c * U; go.Tags.Add( "world" );
	var mesh = new PolygonMesh(); var weld = new Dictionary<(int, int, int), HalfEdgeMesh.VertexHandle>();
	foreach ( var (m, p, uv) in faces )
	{
		HalfEdgeMesh.VertexHandle[] v;
		if ( smooth > 0 ) v = p.Select( q => { var l = (q - c) * U; var k = ((int)MathF.Round( l.x * 8 ), (int)MathF.Round( l.y * 8 ), (int)MathF.Round( l.z * 8 )); if ( !weld.TryGetValue( k, out var h ) ) weld[k] = h = mesh.AddVertex( l ); return h; } ).ToArray();
		else v = mesh.AddVertices( p.Select( q => (q - c) * U ).ToArray() );
		var face = mesh.AddFace( v ); if ( !face.IsValid ) face = mesh.AddFace( mesh.AddVertices( p.Select( q => (q - c) * U ).ToArray() ) );
		mesh.SetFaceMaterial( face, matCache[m] ); mesh.SetFaceTextureCoords( face, uv );
	}
	var mc = go.Components.Create<MeshComponent>(); mc.Static = true; mc.SmoothingAngle = smooth; mc.Color = tint ?? Color.White;
	mc.Collision = solid ? MeshComponent.CollisionType.Mesh : MeshComponent.CollisionType.None; if ( !shadows ) mc.RenderType = ModelRenderer.ShadowRenderType.Off;
	mc.Mesh = mesh; go.Enabled = true; faceTotal += faces.Count; faces.Clear(); return mc;
}
GameObject Put( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Rotation? rot = null, bool solid = true, Color? tint = null )
{
	var m = modelCache[id]; var go = new GameObject( false, id ); go.Parent = parent; go.WorldPosition = at * U; go.WorldRotation = rot ?? Rotation.FromYaw( yaw ); go.WorldScale = scale; go.Tags.Add( "world" );
	var r = go.Components.Create<ModelRenderer>(); r.Model = m; if ( tint is Color t ) r.Tint = t;
	if ( solid && (m.Physics?.Parts.Count ?? 0) > 0 ) { var c = go.Components.Create<ModelCollider>(); c.Model = m; c.Static = true; }
	go.Enabled = true; return go;
}
PointLight Lamp( Vector3 at, float metres, Color c, GameObject parent, bool shadows = false )
{
	var go = new GameObject( true, "Lamp" ); go.Parent = parent; go.WorldPosition = at * U; var l = go.Components.Create<PointLight>(); l.Radius = metres * U; l.LightColor = c; l.Shadows = shadows; return l;
}
var heights = System.IO.File.ReadAllBytes( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/height.f32" ) );
float Ground( float x, float y )
{
	float fx = Math.Clamp( (x + 1280) / 1.25f - .5f, 0, 2046 ), fy = Math.Clamp( (y + 1280) / 1.25f - .5f, 0, 2046 ); int i = (int)fx, j = (int)fy; float u = fx - i, w = fy - j;
	float A( int a, int b ) => BitConverter.ToSingle( heights, (b * 2048 + a) * 4 );
	return A( i, j ) * (1 - u) * (1 - w) + A( i + 1, j ) * u * (1 - w) + A( i, j + 1 ) * (1 - u) * w + A( i + 1, j + 1 ) * u * w;
}

#line 1 "waterfront.cs"
// Port Sable: quay, crane, transit shed, container yard, marina. Metres in. Run: python sb.py cs lib.cs waterfront.cs
const string STL = "metal_painted_c", RST = "metal_painted_c_rust", ASP = "floor_asphalt_b", CON = "floor_concrete_a", ROU = "materials/sbox/wall/concrete_rough_a.vmat", BRK = "wall_brick_e", COR = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", BLK = "materials/sbox/wall/block_a.vmat", GLS = "materials/sbox/glass/glass_a.vmat", WOD = "materials/sbox/floor/wooden_flooring_a.vmat", PNT = "materials/sbox/wall/concrete_painted_a.vmat", SLT = "roof_tile_a", RUB = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", TIL = "materials/sbox/floor/tile_a.vmat", CPO = "concrete_pol_01", PLA = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( STL, RST, ASP, CON, ROU, BRK, COR, BLK, GLS, WOD, PNT, SLT, RUB, TIL, PLA, CPO );
const string W_ = "models/sbox/warehouse/", S_ = "models/sbox/street/", I_ = "models/sbox/industrial/";
const string PAL = W_ + "wooden_pallet/pallet.vmdl", DRUM = W_ + "oil_drums/oil_drum_a.vmdl", CR1 = W_ + "woodencrates/woodencrate_01.vmdl", CR2 = W_ + "woodencrates/woodencrate_02.vmdl", BOXO = W_ + "shipping_container/shipping_container_open.vmdl", BARR = S_ + "concrete_barrier/concrete_barrier.vmdl", CONE = S_ + "traffic_cone/traffic_cone.vmdl", STRIP = I_ + "industrial_strip_light/industrial_strip_light.vmdl", HBAY = I_ + "industrial_light/industrial_light.vmdl", WALLL = I_ + "wall_light/wall_light.vmdl", CHAIR = "models/sbox/office/office_chair/office_chair.vmdl", MONI = "models/sbox/office/computer_monitor_01/computer_monitor_01.vmdl", LOCK = I_ + "lockers/locker_group_01.vmdl", EXT = I_ + "fire_extinguisher/fire_extinguisher.vmdl", SP5 = S_ + "street_signs/sign_speed_5.vmdl", STOP = S_ + "street_signs/sign_stop.vmdl", CART = W_ + "cardboard_carton_01/cardboard_carton_01.vmdl";
await Models( $"metal_fence_panel metal_fence_post {PAL} {DRUM} {CR1} {CR2} {BOXO} {BARR} {CONE} {STRIP} {HBAY} {WALLL} {CHAIR} {MONI} {LOCK} {EXT} {SP5} {STOP} {CART} skip pipe_stack square_metal_stack ibc_water_tank bulkbaga2 vista_truck vista_flatbed vista_pickup vista_van street_lamp_tall parking_barrier metaldoor02a office_desk warehousenoticesign dangersign01 signagekeepclear01 signageassemblypoint02 old_bench rock_scatter_01 rock_scatter_02 toolchest modern_shelving_a6 plywood_stack" );
for ( int i = 1; i <= 6; i++ ) await Models( $"{W_}shipping_container/shipping_container_0{i}.vmdl" );
repeat[ASP] = 4; repeat[ROU] = 3.2f; repeat[CON] = 3.25f; repeat[CPO] = 4; repeat[STL] = 2.5f; repeat[RST] = 2.5f; repeat[WOD] = 2.4f; repeat[RUB] = 1.5f;
const float D = 12.30f; var root = Root( "Port Sable" ); var rnd = new Random( 915 );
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
void Cyl( string m, Vector3 a, Vector3 b, float r, int n = 12 ) => Prism( m, Circ( r, n ), a, b );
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
// marina service road
Vector3 Mr( float x, float y ) => V( x, y, y > -858 ? 12.31f + (170 - x) / 50 * .09f : 12.40f - (-858 - y) / 105 * .1f );
In( "asph", () =>
{
	for ( float x = 170; x > 124.1f; x -= 4.6f ) Quad( ASP, Mr( x - 4.6f, -856 ), Mr( x, -856 ), Mr( x, -850 ), Mr( x - 4.6f, -850 ) );
	Quad( ASP, Mr( 118, -857.9f ), Mr( 124, -857.9f ), Mr( 124, -850 ), Mr( 118, -850 ) ); for ( float y = -857.9f; y > -962; y -= 10.51f ) Quad( ASP, Mr( 118, y - 10.51f ), Mr( 124, y - 10.51f ), Mr( 124, y ), Mr( 118, y ) );
	Quad( ASP, V( 94, -971, D ), V( 124, -971, D ), V( 124, -963, D ), V( 94, -963, D ) ); Quad( ASP, V( 114.4f, -963, D ), V( 118, -963, D ), V( 118, -948, D + .02f ), V( 114.4f, -948, D + .02f ) );
} );
In( "conc", () => { Box( ROU, V( 117.75f, -948, 11.4f ), V( 118, -849.75f, 12.46f ) ); Box( ROU, V( 124, -971, 11.4f ), V( 124.25f, -856.25f, 12.46f ) ); Box( ROU, V( 118, -850, 11.4f ), V( 169, -849.75f, 12.46f ) ); Box( ROU, V( 124.25f, -856.25f, 11.4f ), V( 168.2f, -856, 12.46f ) ); Box( ROU, V( 93.75f, -971, 10.5f ), V( 94, -962.75f, 12.42f ) ); Box( ROU, V( 94, -963, 10.5f ), V( 99.5f, -962.75f, 12.42f ) ); Box( ROU, V( 104.75f, -971.25f, 10.5f ), V( 124.25f, -971, 12.42f ) ); Box( ROU, V( 93.75f, -971.25f, 10.5f ), V( 97, -971, 12.42f ) ); } );
for ( float x = 166; x > 126; x -= 6 ) Line( "white~!", x, -853, x - 3, -853, .1f, 12.42f );
for ( int i = 0; i < 5; i++ ) Line( "white~!", 108 + i * 2.6f, -963.4f, 108 + i * 2.6f, -967.6f, .1f, D + .022f );
Out( "Marina road", gnd );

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
// rock armour at both quay returns
for ( int i = 0; i < 90; i++ ) { bool w = i % 2 == 0; float y = -989 - (float)rnd.NextDouble() * 26, x = w ? 133.2f - (float)rnd.NextDouble() * 5 : 198.8f + (float)rnd.NextDouble() * 6; Put( i % 3 == 0 ? "rock_scatter_02" : "rock_scatter_01", V( x, y, Ground( x, y ) + .1f ), rnd.Next( 360 ), quay, 5f + (float)rnd.NextDouble() * 4, Rotation.From( rnd.Next( 30 ) - 15, rnd.Next( 360 ), rnd.Next( 30 ) - 15 ) ); }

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
	void Roller( Vector3 o, Vector3 ux, float w, float h, float open )
	{
		var n = Vector3.Cross( ux, Vector3.Up );
		In( "grey", () => { foreach ( float u in new[] { 0f, w - .1f } ) OBox( STL, o + ux * u - n * .42f, ux * .1f, Vector3.Up * h, n * .1f ); OBox( STL, o - ux * .15f - n * .78f + Vector3.Up * (h - .02f), ux * (w + .3f), Vector3.Up * .5f, n * .44f ); } );
		In( "blue", () => { float z = h * open; OBox( STL, o + ux * .1f - n * .39f + Vector3.Up * z, ux * (w - .2f), Vector3.Up * .1f, n * .05f ); for ( z += .1f; z < h - .01f; z += .11f ) { Vector3 P( float u, float dz, float d ) => o + ux * u + Vector3.Up * (z + dz) - n * d; float e = MathF.Min( .11f, h - z ); foreach ( var (p, q, g, k) in new[] { (0f, e * .5f, .365f, .335f), (e * .5f, e, .335f, .365f) } ) { Quad( STL, P( .1f, p, g ), P( w - .1f, p, g ), P( w - .1f, q, k ), P( .1f, q, k ) ); Quad( STL, P( .1f, q, k + .01f ), P( w - .1f, q, k + .01f ), P( w - .1f, p, g + .01f ), P( .1f, p, g + .01f ) ); } } } );
	}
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
		Put( "office_desk", V( 134.2f, -963.6f, F + .012f ), 90, shed ); Put( MONI, V( 134.2f, -963.35f, F + .825f ), -90, shed ); Put( CHAIR, V( 134.3f, -964.7f, F + .012f ), 90, shed ); Put( LOCK, V( 137.9f, -962.62f, F + .012f ), -90, shed ); Put( "modern_shelving_a6", V( 141.6f, -965.2f, F + .012f ), 180, shed ); Put( EXT, V( 140.3f, -967.75f, F + 1f ), -90, shed ); Put( "warehousenoticesign", V( 133f, -967.63f, F + 1.75f ), -90, shed ); Put( "toolchest", V( 132.75f, -966.2f, F + .012f ), 0, shed );
		foreach ( float x in new[] { 135f, 139f } ) Lit( Put( STRIP, V( x, -965, z1 - .005f ), 0, shed, 1, Rotation.From( 0, 0, 180 ), false ) ); Lamp( V( 137, -965, z1 - .7f ), 7, new Color( 1f, .93f, .8f ) * 1.6f, shed );
	}
	for ( int i = 1; i < 8; i += 2 ) foreach ( int s in new[] { -1, 1 } ) { Lit( Put( HBAY, V( SX0 + i * 5, ym + s * 4, EV - .1f ), 0, shed, 1, null, false ) ); } for ( int i = 0; i < 4; i++ ) Lamp( V( SX0 + 5 + i * 10, ym, EV - 1.6f ), 17, new Color( 1f, .9f, .74f ) * 2.4f, shed );
	// goods left along the walls only: the middle stays clear
	foreach ( var (x, y, m, z) in new[] { (170.4f, -978.6f, PAL, 0f), (170.4f, -978.6f, CR1, .2f), (170.3f, -964f, PAL, 0f), (170.3f, -964f, PAL, .2f), (170.3f, -964f, PAL, .4f), (133.6f, -978.6f, CR2, 0f), (133.6f, -978.7f, CR1, 1.07f), (136f, -978.9f, CR1, 0f), (133.2f, -976.6f, DRUM, 0f), (133.2f, -975.7f, DRUM, 0f), (134f, -976.1f, DRUM, 0f) } ) Put( m, V( x, y, F + z ), rnd.Next( -6, 7 ), shed );
	Put( EXT, V( 167f, -962.42f, F + 1f ), -90, shed ); Put( "dangersign01", V( 171.6f, -967.4f, F + 1.8f ), 180, shed );
	foreach ( int b in nD ) { Lit( Put( WALLL, V( SX0 + b * 5, SY1 + .15f, F + 3.6f ), 90, shed, 1, null, false ) ); } foreach ( int b in sD ) Lit( Put( WALLL, V( SX0 + b * 5, SY0 - .15f, F + 3.6f ), -90, shed, 1, null, false ) );
	foreach ( int b in nD ) Text( (b / 2).ToString(), V( SX0 + b * 5 + 5.0f, SY1 + .16f, F + 3.0f ), 90, .8f, Color.White, shed );
	In( "blue", () => { Box( STL, V( 144.6f, SY0 - .22f, EV - 1.15f ), V( 155f, SY0 - .16f, EV - .45f ) ); Box( STL, V( SX1 + .15f, -973.6f, EV + .5f ), V( SX1 + .2f, -968.4f, EV + 1.7f ) ); } ); Out( "Shed signs", shed );
	Text( "PORT SABLE  TRANSIT SHED 1", V( 149.8f, SY0 - .24f, EV - .8f ), -90, .42f, Color.White, shed ); Text( "SHED 1", V( SX1 + .22f, -971, EV + 1.1f ), 0, .85f, Color.White, shed );
}

// ======================================================================= container yard
var yard = Grp( "Container Yard" ); int boxes = 0; {
	string Cn() => $"{W_}shipping_container/shipping_container_0{1 + rnd.Next( 6 )}.vmdl";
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
	void Fence( float x0, float y0, float x1, float y1 ) { var a = V( x0, y0, D + .13f ); var b = V( x1, y1, D + .13f ); float L = (b - a).Length; int n = (int)MathF.Round( L / 3.2512f ); var d = (b - a).Normal; float yaw = MathF.Atan2( d.y, d.x ) * 180 / MathF.PI, s = L / n; for ( int i = 0; i <= n; i++ ) { Put( "metal_fence_post", a + d * (s * i) - V( 0, 0, .06f ), yaw, per ); if ( i < n ) { var g = Put( "metal_fence_panel", a + d * (s * (i + .5f)) + V( 0, 0, .04f ), yaw, per ); g.WorldScale = new Vector3( s / 3.2512f, 1, 1 ); } } }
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
	Out( "Signs", per ); Text( "PORT OF SABLE", V( 186.7f, -859.47f, D + 2.55f ), 90, .82f, Color.White, per ); Text( "Quay 1   Shed 1   Container yard", V( 186.7f, -859.47f, D + 1.75f ), 90, .36f, Color.White, per ); Text( "All drivers report to gatehouse", V( 186.7f, -859.47f, D + 1.3f ), 90, .28f, new Color( 1f, .8f, .3f ), per );
	Text( "PLOT 4  TO LET", V( 156.8f, -897.77f, D + 2.05f ), 90, .5f, new Color( .1f, .15f, .2f ), per ); Text( "1,400 sq m hardstanding", V( 156.8f, -897.77f, D + 1.45f ), 90, .26f, new Color( .1f, .15f, .2f ), per );
	Put( SP5, V( 167.5f, -858.4f, D - .1f ), 90, per ); Put( STOP, V( 168.9f, -863.1f, D ), 90, per );
	foreach ( var (x, y, r) in new[] { (129.2f, -880f, 0f), (168.8f, -938.5f, 0f), (191.5f, -893f, 0f), (225.8f, -916f, 90f), (268.2f, -893f, 180f), (191f, -955f, 0f), (232f, -960f, 90f), (196.4f, -990f, 180f), (136f, -990f, 0f) } ) { Put( "street_lamp_tall", V( x, y, D ), r, per ); In( "conc", () => Box( ROU, V( x - .35f, y - .35f, D - .1f ), V( x + .35f, y + .35f, D + .22f ) ) ); }
	Out( "Lamp bases", per ); foreach ( var (x, y) in new[] { (195f, -893f), (190f, -990f), (142f, -990f), (172.6f, -938.5f) } ) Lamp( V( x, y, D + 10 ), 24, new Color( 1f, .82f, .58f ) * 1.5f, per );
	Put( "vista_van", V( 135.5f, -867.6f, D ), 90, per ); Put( "vista_pickup", V( 144.5f, -867.4f, D ), -90, per, 1, null, true, new Color( .55f, .6f, .65f ) ); foreach ( var g in per.Children.Where( g => g.Name.StartsWith( "vista_" ) ) ) Solid( g, V( -98, -36, 6 ), V( 98, 36, 66 ) );
	for ( int i = 0; i < 6; i++ ) Put( BARR, V( 131.5f + i * 2.6f, -939.6f, D ), 0, per ); foreach ( float x in new[] { 183.4f, 184f, 184.5f } ) Put( CONE, V( x, -967.8f, D ), 0, per );
}

// ======================================================================= marina: ramp, pier, pontoon, chandlery
var mar = Grp( "Marina" ); {
	float RZ( float y ) => 12.30f - (-971 - y) * .185f; const float rx0 = 97, rx1 = 104.5f;
	In( "conc", () => { Quad( ROU, V( rx0, -986, RZ( -986 ) ), V( rx1, -986, RZ( -986 ) ), V( rx1, -971, D ), V( rx0, -971, D ) ); foreach ( float x in new[] { rx0 - .3f, rx1 } ) { OBox( ROU, V( x, -1010, RZ( -1010 ) - 2.5f ), V( .3f, 0, 0 ), V( 0, 39, 39 * .185f ), V( 0, 0, 2.7f ) ); } } );
	In( "weed", () => { Quad( ROU, V( rx0, -1010, RZ( -1010 ) ), V( rx1, -1010, RZ( -1010 ) ), V( rx1, -991, RZ( -991 ) ), V( rx0, -991, RZ( -991 ) ) ); } ); In( "concd", () => { Quad( ROU, V( rx0, -991, RZ( -991 ) ), V( rx1, -991, RZ( -991 ) ), V( rx1, -986, RZ( -986 ) ), V( rx0, -986, RZ( -986 ) ) ); } );
	In( "joint~!", () => { for ( float y = -972; y > -1009; y -= .55f ) { var a = V( rx0 + .05f, y, RZ( y ) + .008f ); Quad( ROU, a, a + V( 7.4f, 0, 0 ), a + V( 7.4f, .05f, .0093f ), a + V( 0, .05f, .0093f ) ); } } );
	void Planks( float x0, float x1, float y0, float y1, float z, float w = .2f, bool along = false ) => In( "wood", () => { if ( !along ) for ( float y = y0; y < y1 - .02f; y += w ) { float d = (float)rnd.NextDouble() * .012f; Box( WOD, V( x0 - d, y + .006f, z - .05f ), V( x1 + d, y + w - .006f, z ) ); } else for ( float x = x0; x < x1 - .02f; x += w ) Box( WOD, V( x + .006f, y0, z - .05f ), V( x + w - .006f, y1, z ) ); } );
	float pz = 12.30f, px = 116; Planks( px - 1.4f, px + 1.4f, -1001, -971, pz );
	In( "tar", () => { foreach ( float x in new[] { px - 1.1f, px, px + 1.1f } ) Box( WOD, V( x - .08f, -1001, pz - .33f ), V( x + .08f, -971.3f, pz - .05f ) ); for ( float y = -976.5f; y > -1001.2f; y -= 4 ) { Box( WOD, V( px - 1.6f, y - .15f, pz - .63f ), V( px + 1.6f, y + .15f, pz - .33f ) ); foreach ( int s in new[] { -1, 1 } ) { float g = Ground( px + s * 1.25f, y ) - 1.5f; Cyl( WOD, V( px + s * 1.25f, y, g ), V( px + s * 1.25f, y, pz + (s > 0 ? .05f : .05f) - .1f ), .16f, 10 ); if ( y < -984 ) Rod( WOD, V( px + s * 1.42f, y, g + 1.7f ), V( px + s * 1.42f, y - 3.9f, pz - .7f ), .06f, .18f ); } if ( y < -984 ) Rod( WOD, V( px - 1.25f, y + .2f, Ground( px, y ) + .5f ), V( px + 1.25f, y + .2f, pz - .7f ), .06f, .18f ); } } );
	Rail( "grey", V( px - 1.35f, -973, pz ), V( px - 1.35f, -1000.9f, pz ) ); Rail( "grey", V( px + 1.35f, -973, pz ), V( px + 1.35f, -1000.9f, pz ) );
	// gangway down to the floating pontoon
	var ga = V( px, -1000.9f, pz ); var gb = V( px, -1017.5f, 8.72f ); var gd = (gb - ga); In( "grey", () => { foreach ( int s in new[] { -1, 1 } ) { var o = V( s * .75f, 0, 0 ); Rod( STL, ga + o + V( 0, 0, -.08f ), gb + o + V( 0, 0, .02f ), .08f, .16f ); Rod( STL, ga + o + V( 0, 0, 1.05f ), gb + o + V( 0, 0, 1.12f ), .06f ); for ( int k = 0; k <= 10; k++ ) { var q = ga + o + gd * (k / 10f); Rod( STL, q, q + V( 0, 0, 1.07f ), .05f ); if ( k < 10 ) Rod( STL, q, q + gd / 10 + V( 0, 0, 1.05f ), .035f ); } } OBox( STL, gb + V( -.72f, 0, -.02f ), V( 1.44f, 0, 0 ), -gd, V( 0, 0, .04f ) ); for ( int k = 1; k < 40; k++ ) { var q = ga + gd * (k / 40f) + V( -.68f, 0, .03f ); Box( STL, q, q + V( 1.36f, .04f, .015f ) ); } } );
	Planks( px - 1.3f, px + 1.3f, -1046, -1016, 8.68f ); foreach ( float y in new[] { -1024f, -1033f, -1042f } ) Planks( px - 9.3f, px - 1.32f, y - .6f, y + .6f, 8.66f, .2f, true );
	In( "tar", () => { foreach ( int s in new[] { -1, 1 } ) Box( WOD, V( px + s * 1.32f - .05f, -1046, 8.4f ), V( px + s * 1.32f + .05f, -1016, 8.7f ) ); foreach ( float y in new[] { -1024f, -1033f, -1042f } ) foreach ( int s in new[] { -1, 1 } ) Box( WOD, V( px - 9.3f, y + s * .62f - .04f, 8.4f ), V( px - 1.32f, y + s * .62f + .04f, 8.68f ) ); } );
	In( "concd", () => { for ( float y = -1044.6f; y < -1016; y += 3.4f ) Box( ROU, V( px - 1.15f, y - 1.3f, 7.4f ), V( px + 1.15f, y + 1.3f, 8.62f ) ); foreach ( float y in new[] { -1024f, -1033f, -1042f } ) foreach ( float x in new[] { px - 3f, px - 5.6f, px - 8.2f } ) Box( ROU, V( x - .9f, y - .5f, 7.5f ), V( x + .9f, y + .5f, 8.6f ) ); } );
	In( "pile", () => { foreach ( var (x, y) in new[] { (px + 1.75f, -1019f), (px + 1.75f, -1031f), (px + 1.75f, -1043f), (px - 9.7f, -1024f), (px - 9.7f, -1033f), (px - 9.7f, -1042f) } ) { Cyl( STL, V( x, y, -10 ), V( x, y, 11.6f ), .2f, 14 ); Lathe( STL, V( x, y, 11.6f ), new[] { (.24f, 0f), (0f, .32f) }, 14 ); Box( STL, V( x - .3f, y - .3f, 8.45f ), V( x + .3f, y + .3f, 8.6f ) ); } } );
	In( "dark", () => { foreach ( float y in new[] { -1021f, -1028.5f, -1037.5f, -1045f } ) foreach ( int s in new[] { -1, 1 } ) { var q = V( px + s * 1.12f, y, 8.68f ); Box( STL, q - V( .05f, .08f, 0 ), q + V( .05f, .08f, .07f ) ); Rod( STL, q + V( 0, -.17f, .09f ), q + V( 0, .17f, .09f ), .045f ); } } );
	In( "cream", () => { foreach ( float y in new[] { -1026.5f, -1035.5f } ) Box( STL, V( px + .85f, y - .12f, 8.68f ), V( px + 1.09f, y + .12f, 9.7f ) ); } ); Out( "Ramp and pontoon", mar );
	Ladder( "yel", V( px - 1.62f, -1044.2f, 6.6f ), 8.68f, V( -1, 0, 0 ), false, mar ); Out( "Pontoon ladder", mar );
	// chandlery: x 100..112, y -960..-952, entrance on the east (road) side
	{ float x0 = 100, x1 = 112, y0 = -960, y1 = -952, f = D + .15f, e = f + 3.1f, ym = -956, rs = 2.6f, t = .3f; float b = D - .5f, k = f - b;
		var sO = new[] { (1.2f, 3.4f, k + .8f, k + 2.3f), (4.9f, 7.1f, k + .8f, k + 2.3f), (8.6f, 10.8f, k + .8f, k + 2.3f) }; var eO = new[] { (.8f, 3f, k + .5f, k + 2.4f), (3.45f, 4.55f, k, k + 2.4f), (5f, 7.2f, k + .5f, k + 2.4f) }; var nO = new[] { (2f, 3.4f, k + 1f, k + 2.3f), (7.6f, 9f, k + 1f, k + 2.3f) };
		In( "raw", () => { Wall( BRK, PLA, new( x0, y0 ), new( x1, y0 ), b, e, t, sO, ROU ); Wall( BRK, PLA, new( x1, y0 ), new( x1, y1 ), b, e, t, eO, ROU ); Wall( BRK, PLA, new( x1, y1 ), new( x0, y1 ), b, e, t, nO, ROU ); Wall( BRK, PLA, new( x0, y1 ), new( x0, y0 ), b, e, t ); foreach ( var (x, xi, s) in new[] { (x1, x1 - t, 1), (x0, x0 + t, -1) } ) { var a = new[] { V( x, y0, e ), V( x, y1, e ), V( x, ym, e + rs ) }; var c = a.Select( q => q.WithX( xi ) ).Reverse().ToArray(); Face( BRK, s > 0 ? a : a.Reverse().ToArray() ); Face( PLA, s > 0 ? c : c.Reverse().ToArray() ); } foreach ( float x in new[] { x0, x1 - .4f } ) Box( BRK, V( x == x0 ? x + .8f : x - 1.2f, ym - .4f, e + 2.38f ), V( x == x0 ? x + 1.6f : x - .4f, ym + .4f, e + rs + 1f ) );
			Quad( WOD, V( x0 + t, y0 + t, f + .01f ), V( x1 - t, y0 + t, f + .01f ), V( x1 - t, y1 - t, f + .01f ), V( x0 + t, y1 - t, f + .01f ) ); } );
		In( "raw", () => { foreach ( int s in new[] { -1, 1 } ) { var up = V( 0, -s * 4, rs ).Normal; var ux = V( -s, 0, 0 ); var o = V( s < 0 ? x0 - .3f : x1 + .3f, ym + s * 4, e + .12f ) - up * .5f; Panel( SLT, WOD, o, ux, up, 12.6f, MathF.Sqrt( 16 + rs * rs ) + .52f, .12f ); } } );
		In( "green", () => { foreach ( int s in new[] { -1, 1 } ) { Box( STL, V( x0 - .3f, ym + s * 4.44f - .02f, e - .28f ), V( x1 + .3f, ym + s * 4.44f + .02f, e - .02f ) ); foreach ( float x in new[] { x0 - .3f, x1 + .3f } ) Rod( STL, V( x, ym + s * 4.45f, e - .16f ), V( x, ym, e + rs - .02f ), .04f, .24f ); } Box( STL, V( x1 + .02f, y0 + .5f, f + 2.62f ), V( x1 + .1f, y1 - .5f, f + 3.12f ) ); } );
		In( "tar", () => { for ( float x = x0 + 3; x < x1 - 1; x += 3 ) { Box( WOD, V( x - .08f, y0 + .2f, e - .02f ), V( x + .08f, y1 - .2f, e + .16f ) ); foreach ( int s in new[] { -1, 1 } ) Rod( WOD, V( x, ym + s * 3.9f, e + .05f ), V( x, ym, e + rs - .2f ), .1f, .16f ); Rod( WOD, V( x, ym, e + .1f ), V( x, ym, e + rs - .25f ), .12f ); } } );
		In( "conc", () => { Box( ROU, V( x0 - .1f, y0 - .1f, b ), V( x1 + .1f, y1 + .1f, f ) ); Box( ROU, V( x1 + .1f, y0 - .1f, b ), V( 114.4f, y1 + 4, D + .02f ) ); foreach ( var (a, c, d, g) in sO ) Box( ROU, V( x0 + a - .1f, y0 - .08f, b + d - .1f ), V( x0 + c + .1f, y0 + .1f, b + d ) ); foreach ( var (a, c, d, g) in sO ) Box( ROU, V( x0 + a - .2f, y0 - .03f, b + g ), V( x0 + c + .2f, y0 + .1f, b + g + .22f ) ); } );
		foreach ( var (a, c, d, g) in sO ) Window( V( x0 + a, y0, b + d ), V( 1, 0, 0 ), c - a, g - d, 3, 2, .1f, "cream" ); foreach ( var (a, c, d, g) in eO.Where( q => q.Item3 > k + .1f ) ) Window( V( x1, y0 + a, b + d ), V( 0, 1, 0 ), c - a, g - d, 3, 1, .1f, "cream" ); foreach ( var (a, c, d, g) in nO ) Window( V( x1 - a, y1, b + d ), V( -1, 0, 0 ), c - a, g - d, 2, 2, .1f, "cream" );
		In( "wood", () => { Box( WOD, V( 104.2f, -958f, f ), V( 104.9f, -954.2f, f + 1f ) ); Box( WOD, V( 104.1f, -958.1f, f + 1f ), V( 105f, -954.1f, f + 1.06f ) ); } ); Out( "Chandlery", mar );
		Text( "SABLE CHANDLERY", V( x1 + .12f, ym, f + 2.87f ), 0, .42f, new Color( .95f, .9f, .75f ), mar ); foreach ( float y in new[] { -953.2f, -957.4f } ) Put( "modern_shelving_a6", V( x0 + t + .02f, y - .9f, f + .01f ), 0, mar ); Put( "modern_shelving_a6", V( 107, y1 - t - .02f, f + .01f ), -90, mar ); Put( MONI, V( 104.55f, -955, f + 1.06f ), 180, mar, .8f ); foreach ( float x in new[] { 103f, 109f } ) Lit( Put( STRIP, V( x, ym, e - .025f ), 90, mar, 1, Rotation.From( 0, 90, 180 ), false ) ); Lamp( V( 106.5f, ym, e - .5f ), 8, new Color( 1f, .9f, .74f ) * 1.6f, mar );
		Put( "metaldoor02a", V( x1 - .1f, y0 + 3.47f, f + .02f ), 80, mar, .86f, null, true, new Color( .16f, .28f, .24f ) ); Put( "old_bench", V( 113.2f, -950.4f, D + .02f ), 0, mar ); }
	Put( "vista_pickup", V( 109.3f, -965.4f, D ), 90, mar, 1, null, true, new Color( .5f, .2f, .16f ) ); Solid( mar.Children.Last(), V( -98, -36, 6 ), V( 98, 36, 66 ) ); foreach ( var (x, y, r) in new[] { (125.4f, -903f, 180f), (106.4f, -969.8f, 180f) } ) { Put( "street_lamp_tall", V( x, y, 12.1f ), r, mar ); }
	In( "blue", () => { Box( STL, V( 105.5f, -971.9f, D + .9f ), V( 107.6f, -971.84f, D + 2f ) ); } ); In( "grey", () => { foreach ( float x in new[] { 105.8f, 107.3f } ) Rod( STL, V( x, -971.95f, D - 1 ), V( x, -971.95f, D + 1.9f ), .07f ); } ); Out( "Marina sign", mar ); Text( "PUBLIC SLIPWAY", V( 106.55f, -971.81f, D + 1.65f ), 90, .24f, Color.White, mar ); Text( "Keep clear", V( 106.55f, -971.81f, D + 1.25f ), 90, .22f, Color.White, mar );
}
// Swimming and buoyancy come from the "Sable Sound" WaterBody in roads.cs.
return new { faceTotal, boxes, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
