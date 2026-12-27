#line 1 "lib.cs"
// Shared builder library, joined in front of build scripts by `sb.py cs lib.cs <script>`.
// Metres in, inches out. Faces are wound counter-clockwise seen from outside.
const float U = 39.37008f;
var scene = Editor.SceneEditorSession.Active.Scene;
if ( scene.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "Open scenes/ironvale_county.scene first" );
using var sceneScope = scene.Push();
var clock = System.Diagnostics.Stopwatch.StartNew();
var matCache = new Dictionary<string, Material>(); var modelCache = new Dictionary<string, Model>();
// Install into the project (not just this session), so the saved scene keeps working after a restart.
async Task<T> Installed<T>( string id ) where T : Resource { await Editor.AssetSystem.InstallAsync( "facepunch." + id ); return await Cloud.Load<T>( "facepunch." + id ); }
async Task Mats( params string[] ids ) { foreach ( var id in ids ) { var m = id.Contains( '/' ) ? Material.Load( id ) : await Installed<Material>( id ); if ( m is null || m.IsError ) throw new Exception( "material " + id ); matCache[id] = m; } }
async Task Models( string ids ) { foreach ( var id in ids.Split( new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries ) ) { var m = id.Contains( '/' ) ? Model.Load( id ) : await Installed<Model>( id ); if ( m is null || m.IsError ) throw new Exception( "model " + id ); modelCache[id] = m; } }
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

#line 1 "dt_medical.cs"
// Downtown Medical: blocks C1R2 (Ironvale General Hospital) and C1R1 (Fire Station No. 1, Depot Street bus garage).
// Frames: a runs right along a facade seen from outside, d is outward, z is up. Fc() frames start at the world origin, so a = +-x or +-y.
const string S = "models/sbox/", MS = "materials/sbox/";
const string STONE = MS + "wall/block_c.vmat", WALK = "conc_pol_pnt_01", PLAIN = "floor_painted_asphalt", TRIM = PLAIN, METAL = "metal_painted_c", BRICK_A = "wall_brick_d", BRICK_B = "wall_brick_e", BRICK_OLD = "wall_brick_b",
	PLASTER = "metal_painted_c", GLASS = MS + "glass/glass_a.vmat", FROST = "glass_opaque_a", DARKGLASS = "glass_a", BITUMEN = "roof_bitumen_panels", ASPH = "floor_asphalt_b", PAVER = "pavement_tile_01", CONCR = "concrete_pol_01",
	WOOD = MS + "trimsheets/wood/wood_trim_polished.vmat", BOARDS = "woodenflooringc", CHECK = MS + "floor/tile_b.vmat", WHITETILE = "floortilec", WALLTILE = "floortilec", CEIL = MS + "ceiling/ceiling_tiles_a.vmat",
	EMIT = MS + "fx/light_100.vmat", GRAVEL = "floor_gravel_a", DIRT = "floor_dirt_a", SMOOTH = MS + "ceiling/ceiling_plaster_01.vmat", ROOFM = "roof_metal_panels_a1_hs";
await Mats( STONE, WALK, PLAIN, METAL, BRICK_A, BRICK_B, BRICK_OLD, PLASTER, GLASS, FROST, DARKGLASS, BITUMEN, ASPH, PAVER, CONCR, WOOD, BOARDS, CHECK, WHITETILE, WALLTILE, CEIL, EMIT, GRAVEL, DIRT, SMOOTH, ROOFM );
const string EXT = S + "industrial/fire_extinguisher/fire_extinguisher.vmdl", MCHAIR = S + "home/metal_chair/metal_chair.vmdl", OCHAIR = S + "office/office_chair/office_chair.vmdl", SINK = S + "bathroom/sink/sink_02.vmdl", WC = S + "bathroom/toilet_a/toilet_a.vmdl", LOCKO = S + "industrial/lockers/locker_group_01.vmdl", LOCKC = S + "industrial/lockers/locker_group_02.vmdl",
	SHELF = S + "kitchen/kitchen_shelving/kitchen_shelving_01.vmdl", RACK = S + "kitchen/kitchen_shelving/kitchen_shelving_02.vmdl", KCOUNT = S + "kitchen/kitchen_work_counter_04/kitchen_work_counter_04.vmdl", GASB = S + "industrial/gas_cylinder/gas_cylinder_01a.vmdl", BEDF = S + "home/metal_bed_frame_02/metal_bed_frame_02.vmdl", MATT = S + "home/single_mattress/single_mattress.vmdl", KIT = S + "pickups/healthkit/healthkit.vmdl",
	SOAP = S + "bathroom/bathroomprops/soap_dispenser/soap_dispenser.vmdl", DRYER = S + "bathroom/bathroomprops/hand_dryer/hand_dryer.vmdl", BOLL = S + "street/parking_bollard/parking_bollard.vmdl", SOFA = S + "home/sofa/sofa.vmdl", TV = S + "home/tv/tv.vmdl", CART1 = S + "warehouse/cardboard_carton_01/cardboard_carton_01.vmdl", GRIT = S + "street/grit_bin/grit_bin.vmdl", HIBAY = S + "industrial/industrial_light/industrial_light.vmdl",
	CLOCK = S + "home/clock_01/clock_01.vmdl", DRUM = S + "warehouse/oil_drums/oil_drum_a.vmdl", PALLET = S + "warehouse/wooden_pallet/pallet.vmdl", CONE = S + "street/traffic_cone/traffic_cone.vmdl", STOPS = S + "street/street_signs/sign_stop.vmdl", CAFT = S + "home/cafeteria_table/cafeteria_table.vmdl", BENCH = S + "park/timber_park_bench/timber_park_bench.vmdl", ARMCH = S + "home/upholstered_armchair/upholstered_armchair.vmdl", RAD = S + "home/radiator/radiator.vmdl", HCYL = S + "industrial/gas_cylinder_tall/gas_cylinder_tall.vmdl";
await Models( $@"{EXT} {MCHAIR} {OCHAIR} {SINK} {WC} {LOCKO} {LOCKC} {SHELF} {RACK} {KCOUNT} {GASB} {BEDF} {MATT} {KIT} {SOAP} {DRYER} {BOLL} {SOFA} {TV} {CART1} {GRIT} {HIBAY} {CLOCK} {DRUM} {PALLET} {CONE} {STOPS} {CAFT} {BENCH} {ARMCH} {RAD} {HCYL} fire_exit_light fire_alarm_bell fridge old_cooker microwave
 vista_car vista_van vista_pickup street_lamp_short oak_tree_3 aircon_unit_large_128x64_a aircon_unit_large_64x64_a {S}industrial/roof_vents/roof_vent_1.vmdl {S}industrial/roof_vents/roof_vent_2.vmdl {S}industrial/roof_vents/roof_vent_4.vmdl satellite_dish2 toolchest electricalindustrialpanel1 consumerunit street_bin metalwheelybin02 metalwheelybin04 parking_barrier beech_hedge_40x128 tyre_stack".Replace( " tyre_stack", "" ) );
repeat[ASPH] = 4; repeat[CEIL] = 1.22f; repeat[CONCR] = 3.2f; repeat[WHITETILE] = 1.2f; repeat[CHECK] = 2.6f; repeat[WOOD] = 2; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2;
var root = Root( "Downtown Medical" );
var styles = new Dictionary<string, (Color c, float smooth, bool solid)>
{
	["base"] = (Color.White, 0, true), ["blind"] = (new Color( .70f, .70f, .66f ), 0, false), ["void"] = (new Color( .02f, .022f, .025f ), 0, false), ["stone"] = (new Color( .80f, .75f, .66f ), 0, true), ["greystone"] = (new Color( .62f, .61f, .58f ), 0, true), ["conc"] = (new Color( .72f, .71f, .68f ), 0, true), ["darkconc"] = (new Color( .5f, .49f, .47f ), 0, true),
	["cream"] = (new Color( .80f, .76f, .66f ), 0, true), ["black"] = (new Color( .045f, .045f, .05f ), 0, true), ["bronze"] = (new Color( .16f, .12f, .09f ), 0, true), ["alu"] = (new Color( .74f, .75f, .77f ), 0, true), ["dgrey"] = (new Color( .16f, .17f, .18f ), 0, true),
	["white"] = (new Color( .86f, .86f, .84f ), 0, true), ["wall"] = (new Color( 1f, .97f, .89f ), 0, true), ["sage"] = (new Color( .52f, .66f, .62f ), 0, true), ["teal"] = (new Color( .05f, .24f, .27f ), 0, true), ["tealmid"] = (new Color( .16f, .42f, .44f ), 0, true), ["render"] = (new Color( .90f, .89f, .85f ), 0, true), ["podium"] = (new Color( .70f, .60f, .48f ), 0, true),
	["oxide"] = (new Color( .30f, .07f, .045f ), 0, true), ["yellow"] = (new Color( .85f, .55f, .06f ), 0, true), ["soot"] = (new Color( .55f, .5f, .47f ), 0, true), ["firered"] = (new Color( .50f, .035f, .025f ), 0, true), ["depgreen"] = (new Color( .07f, .17f, .13f ), 0, true), ["buff"] = (new Color( .84f, .74f, .58f ), 0, true),
	["glass"] = (Color.White, 0, true), ["pipe"] = (new Color( .42f, .43f, .43f ), 40, true), ["darkpipe"] = (new Color( .07f, .075f, .08f ), 40, true), ["redpipe"] = (new Color( .55f, .05f, .03f ), 40, true), ["whitepipe"] = (new Color( .8f, .8f, .8f ), 40, true), ["brass"] = (new Color( .75f, .52f, .18f ), 40, true),
	["emit"] = (new Color( 1f, .97f, .92f ), 0, false), ["red"] = (new Color( 1f, .07f, .03f ), 0, false), ["greenlit"] = (new Color( .1f, 1f, .35f ), 0, false), ["screen"] = (new Color( .03f, .10f, .17f ), 0, false), ["paint"] = (new Color( .92f, .92f, .88f ), 0, false), ["ypaint"] = (new Color( .85f, .58f, .08f ), 0, false), ["rpaint"] = (new Color( .62f, .06f, .04f ), 0, false), ["bpaint"] = (new Color( .08f, .22f, .5f ), 0, false),
	["walk"] = (new Color( .60f, .59f, .56f ), 0, true), ["kerb"] = (new Color( .70f, .69f, .66f ), 0, true), ["linen"] = (new Color( .85f, .87f, .88f ), 0, true), ["blanket"] = (new Color( .28f, .47f, .55f ), 0, true), ["curtain"] = (new Color( .45f, .62f, .62f ), 0, false), ["hose"] = (new Color( .62f, .55f, .40f ), 0, false), ["steel"] = (new Color( .58f, .61f, .64f ), 0, true), ["floor"] = (new Color( .74f, .76f, .74f ), 0, true), ["asphalt"] = (Color.White, 0, true),
};

var buckets = new Dictionary<string, List<(string, Vector3[], Vector2[])>>(); string bld = "A";
void B( string style ) { var k = bld + "|" + style; if ( !buckets.TryGetValue( k, out var l ) ) buckets[k] = l = new(); faces = l; }

(Vector3 o, Vector3 u, Vector3 n) Fr( float x, float y, float nx, float ny ) => (new Vector3( x, y, 0 ), new Vector3( -ny, nx, 0 ), new Vector3( nx, ny, 0 ));
Vector3 At( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z ) => f.o + f.u * a + f.n * d + Vector3.Up * z;
Vector3 V3( float x, float y, float z ) => new( x, y, z );
void FQ( (Vector3 o, Vector3 u, Vector3 n) f, string m, params Vector3[] q )
{	// q holds (a, d, z); texture is projected in the frame so angled walls keep their scale
	float r = repeat.GetValueOrDefault( m, 3.2512f ), ou = Vector3.Dot( f.o, f.u ), on = Vector3.Dot( f.o, f.n ); var k = Vector3.Cross( q[1] - q[0], q[2] - q[0] ); float x = MathF.Abs( k.x ), y = MathF.Abs( k.y ), z = MathF.Abs( k.z );
	Face( m, q.Select( p => At( f, p.x, p.y, p.z ) ).ToArray(), q.Select( p => z >= x && z >= y ? new Vector2( p.x + ou, p.y + on ) / r : y >= x ? new Vector2( p.x + ou, -p.z ) / r : new Vector2( p.y + on, -p.z ) / r ).ToArray() );
}
void OB( (Vector3 o, Vector3 u, Vector3 n) f, string m, float a0, float a1, float d0, float d1, float z0, float z1 )
{
	if ( a1 - a0 < .001f || d1 - d0 < .001f || z1 - z0 < .001f ) return;
	FQ( f, m, V3( a0, d1, z0 ), V3( a1, d1, z0 ), V3( a1, d1, z1 ), V3( a0, d1, z1 ) ); FQ( f, m, V3( a1, d0, z0 ), V3( a0, d0, z0 ), V3( a0, d0, z1 ), V3( a1, d0, z1 ) );
	FQ( f, m, V3( a1, d1, z0 ), V3( a1, d0, z0 ), V3( a1, d0, z1 ), V3( a1, d1, z1 ) ); FQ( f, m, V3( a0, d0, z0 ), V3( a0, d1, z0 ), V3( a0, d1, z1 ), V3( a0, d0, z1 ) );
	FQ( f, m, V3( a0, d1, z1 ), V3( a1, d1, z1 ), V3( a1, d0, z1 ), V3( a0, d0, z1 ) ); FQ( f, m, V3( a0, d0, z0 ), V3( a1, d0, z0 ), V3( a1, d1, z0 ), V3( a0, d1, z0 ) );
}
void Wall( (Vector3 o, Vector3 u, Vector3 n) f, float A0, float L, float z0, float z1, float t, string mo, string mi, string outStyle, string inStyle, params (float a0, float a1, float z0, float z1)[] ops )
{
	var As = ops.SelectMany( o => new[] { o.a0, o.a1 } ).Append( A0 ).Append( L ).Distinct().OrderBy( v => v ).ToArray(); var Zs = ops.SelectMany( o => new[] { o.z0, o.z1 } ).Append( z0 ).Append( z1 ).Distinct().Where( v => v >= z0 && v <= z1 ).OrderBy( v => v ).ToArray();
	for ( int j = 0; j + 1 < Zs.Length; j++ )
	{
		float lo = Zs[j], hi = Zs[j + 1], mid = (lo + hi) / 2, start = float.NaN;
		for ( int i = 0; i < As.Length; i++ )
		{
			bool solid = i + 1 < As.Length && !ops.Any( o => (As[i] + As[i + 1]) / 2 > o.a0 && (As[i] + As[i + 1]) / 2 < o.a1 && mid > o.z0 && mid < o.z1 );
			if ( solid && float.IsNaN( start ) ) start = As[i];
			if ( !solid && !float.IsNaN( start ) )
			{
				float e = As[i]; if ( mo != null ) { B( outStyle ); FQ( f, mo, V3( start, 0, lo ), V3( e, 0, lo ), V3( e, 0, hi ), V3( start, 0, hi ) ); }
				if ( mi != null ) { B( inStyle ); FQ( f, mi, V3( e, -t, lo ), V3( start, -t, lo ), V3( start, -t, hi ), V3( e, -t, hi ) ); }
				start = float.NaN;
			}
		}
	}
	B( outStyle ); var rm = mo ?? mi;
	foreach ( var o in ops )
	{
		void Reveal( string r, float p, float q )
		{
			FQ( f, r, V3( o.a0, p, o.z0 - .004f ), V3( o.a1, p, o.z0 - .004f ), V3( o.a1, q, o.z0 - .004f ), V3( o.a0, q, o.z0 - .004f ) ); FQ( f, r, V3( o.a0, q, o.z1 ), V3( o.a1, q, o.z1 ), V3( o.a1, p, o.z1 ), V3( o.a0, p, o.z1 ) );
			FQ( f, r, V3( o.a0, p, o.z0 ), V3( o.a0, q, o.z0 ), V3( o.a0, q, o.z1 ), V3( o.a0, p, o.z1 ) ); FQ( f, r, V3( o.a1, q, o.z0 ), V3( o.a1, p, o.z0 ), V3( o.a1, p, o.z1 ), V3( o.a1, q, o.z1 ) );
		}
		bool split = mo != null && mi != null && t > .25f; B( outStyle ); Reveal( rm, 0, split ? -.2f : -t ); if ( split ) { B( inStyle ); Reveal( mi, -.2f, -t ); }
	}
}
// Mitred moulding: profile is (outward, z) from the bottom, round the outside, to the top. Outward is on the right of the path.
void Sweep( string m, Vector2[] prof, Vector2[] path, bool closed = false )
{
	int n = path.Length; Vector2 Nor( int i ) { var e = (path[(i + 1) % n] - path[i % n]).Normal; return new Vector2( e.y, -e.x ); }
	var mit = Enumerable.Range( 0, n ).Select( i => { bool a = closed || i > 0, b = closed || i < n - 1; var n0 = a ? Nor( (i + n - 1) % n ) : Nor( i ); var n1 = b ? Nor( i ) : n0; return (n0 + n1) / (1 + Vector2.Dot( n0, n1 )); } ).ToArray();
	Vector3 P( int i, Vector2 q ) { var p = path[i % n] + mit[i % n] * q.x; return new Vector3( p.x, p.y, q.y ); }
	float r = repeat.GetValueOrDefault( m, 3.2512f ), along = 0;
	for ( int i = 0; i < (closed ? n : n - 1); i++ )
	{
		float len = (path[(i + 1) % n] - path[i]).Length, v = 0;
		for ( int j = 0; j + 1 < prof.Length; j++ ) { float h = (prof[j + 1] - prof[j]).Length; Face( m, new[] { P( i, prof[j] ), P( i + 1, prof[j] ), P( i + 1, prof[j + 1] ), P( i, prof[j + 1] ) }, new[] { new Vector2( along, -v ) / r, new Vector2( along + len, -v ) / r, new Vector2( along + len, -v - h ) / r, new Vector2( along, -v - h ) / r } ); v += h; }
		along += len;
	}
	if ( !closed ) foreach ( int i in new[] { 0, n - 1 } ) for ( int j = 1; j + 1 < prof.Length; j++ ) { var c = P( i, new Vector2( 0, prof[0].y ) ); if ( j == prof.Length - 1 ) break; var tri = new[] { c, P( i, prof[j] ), P( i, prof[j + 1] ) }; if ( Vector3.Cross( tri[1] - tri[0], tri[2] - tri[0] ).Length < .0004f ) continue; Face( m, i == 0 ? tri : tri.Reverse().ToArray() ); }
}
void Tube( string m, Vector3 a, Vector3 b, float r0, float r1 = -1, int seg = 10, bool caps = true )
{
	if ( r1 < 0 ) r1 = r0; var f = (b - a).Normal; var up = MathF.Abs( f.z ) > .9f ? Vector3.Forward : Vector3.Up; var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal; float len = (b - a).Length, rep = repeat.GetValueOrDefault( m, 3.25f );
	Vector3 P( Vector3 o, float rad, int i ) { float t = i * MathF.Tau / seg; return o + (r * MathF.Cos( t ) + w * MathF.Sin( t )) * rad; }
	float circ = MathF.Tau * MathF.Max( r0, r1 );
	for ( int i = 0; i < seg; i++ ) { float u0 = circ * i / seg / rep, u1 = circ * (i + 1) / seg / rep; if ( r1 > .001f && r0 > .001f ) Face( m, new[] { P( a, r0, i + 1 ), P( a, r0, i ), P( b, r1, i ), P( b, r1, i + 1 ) }, new Vector2[] { new( u1, 0 ), new( u0, 0 ), new( u0, -len / rep ), new( u1, -len / rep ) } ); else if ( r0 > .001f ) Face( m, new[] { P( a, r0, i + 1 ), P( a, r0, i ), b }, new Vector2[] { new( u1, 0 ), new( u0, 0 ), new( u0, -len / rep ) } ); }
	if ( !caps ) return;
	if ( r1 > .001f ) Face( m, Enumerable.Range( 0, seg ).Select( i => P( b, r1, seg - i ) ).ToArray() ); if ( r0 > .001f ) Face( m, Enumerable.Range( 0, seg ).Select( i => P( a, r0, i ) ).ToArray() );
}
void Lathe( string m, Vector3 c, int seg, params (float r, float z)[] p ) { for ( int i = 0; i + 1 < p.Length; i++ ) if ( MathF.Abs( p[i + 1].z - p[i].z ) > .0005f ) Tube( m, c + Vector3.Up * p[i].z, c + Vector3.Up * p[i + 1].z, p[i].r, p[i + 1].r, seg, false ); if ( p[^1].r > .001f ) Tube( m, c + Vector3.Up * (p[^1].z - .0006f), c + Vector3.Up * p[^1].z, p[^1].r, p[^1].r, seg, true ); }
GameObject textRoot = new GameObject( true, "Signs" ); textRoot.Parent = root; int texts = 0;
void Text( string s, Vector3 at, Vector3 outward, float cap, Color c, string font = "Poppins", int weight = 700 )
{
	var g = new GameObject( true, "Sign " + s ); g.Parent = textRoot; g.WorldPosition = at * U; g.WorldRotation = Rotation.LookAt( -outward, Vector3.Up ); var t = g.Components.Create<TextRenderer>();
	var sc = t.TextScope; sc.Text = s; sc.FontName = font; sc.FontWeight = weight; sc.FontSize = 128; sc.TextColor = c; t.TextScope = sc; t.Scale = cap * U / (.7f * 128); texts++;
}
var doors = new GameObject( true, "Doors" ); doors.Parent = root; int doorCount = 0;
void Hinge( GameObject g, float close ) { var d = g.Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = close; d.OpenAwayFromPlayer = false; d.AutoClose = false; doorCount++; }
// Model door and frame in a 1.42 x 2.845 opening. Leaf stands at `open` degrees; using it swings it shut (closed doors are 0).
void DoorAt( float x, float y, float z, float yaw, string leaf, string frame, float open, Color? tint = null )
{
	Put( frame, V3( x, y, z ), yaw, doors, 1, null, true, tint ); var side = Rotation.FromYaw( yaw ).Left; var g = Put( leaf, V3( x, y, z ) + side * .607f, yaw + open, doors, 1, null, true, tint );
	foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; Hinge( g, open == 0 ? 95 : -open );
}
var glazedLeaves = new List<(string style, Vector3 hinge, Vector3 dir, float w, float h, float open)>();

// ---------- windows and shopfronts ----------
void Win( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string frame, string glass, int panes = 1, bool sash = true, float set = .16f )
{
	const float w = .055f; float d1 = -set, d0 = -set - .09f, mid = z0 + (z1 - z0) * .5f; B( frame );
	OB( f, PLAIN, a0, a0 + w, d0, d1, z0, z1 ); OB( f, PLAIN, a1 - w, a1, d0, d1, z0, z1 ); OB( f, PLAIN, a0 + w, a1 - w, d0, d1, z1 - w, z1 ); OB( f, PLAIN, a0 + w, a1 - w, d0, d1 + .02f, z0, z0 + w * 1.3f );
	int bays = panes; float bw = (a1 - a0 - 2 * w) / bays;
	if ( glass == DARKGLASS )
	{	// roller blinds at different heights, and a dark lining so the pane never opens onto a void
		var c = At( f, a0, 0, z0 ); int h = (int)(MathF.Abs( c.x * 7.3f + c.y * 13.7f + c.z * 5.1f ) * 10) % 10; float[] drop = { 0, .3f, 0, .55f, .4f, 0, .92f, .25f, .62f, 0 };
		if ( drop[h] > 0 && sash ) { B( "blind" ); float zb = z1 - w - (z1 - z0 - 2 * w) * drop[h]; OB( f, PLAIN, a0 + w, a1 - w, d1 - .0235f, d1 - .0215f, MathF.Max( zb, mid + .03f ), z1 - w ); if ( zb < mid ) OB( f, PLAIN, a0 + w, a1 - w, d1 - .068f, d1 - .066f, zb, mid - .05f ); }
		B( "void" ); FQ( f, PLAIN, V3( a0, d0 - .06f, z0 ), V3( a1, d0 - .06f, z0 ), V3( a1, d0 - .06f, z1 ), V3( a0, d0 - .06f, z1 ) );
	}
	for ( int i = 0; i < bays; i++ )
	{
		float l = a0 + w + bw * i, r = l + bw; if ( i > 0 ) { B( frame ); OB( f, PLAIN, l - .035f, l + .035f, d0, d1 + .01f, z0 + w, z1 - w ); }
		if ( sash )
		{	// two sashes, the lower one behind the upper
			B( frame ); OB( f, PLAIN, l, r, d0 + .045f, d1 - .005f, mid - .025f, mid + .03f ); OB( f, PLAIN, l, r, d0, d1 - .05f, mid - .055f, mid - .025f );
			foreach ( var (s0, s1, lo, hi, b) in new[] { (l, r, mid, z1 - w, d1 - .045f), (l, r, z0 + w, mid, d1 - .09f) } ) { OB( f, PLAIN, s0, s0 + .035f, b, b + .04f, lo, hi ); OB( f, PLAIN, s1 - .035f, s1, b, b + .04f, lo, hi ); }
			B( "glass" ); OB( f, glass, l + .03f, r - .03f, d1 - .03f, d1 - .024f, mid, z1 - w ); OB( f, glass, l + .03f, r - .03f, d1 - .075f, d1 - .069f, z0 + w, mid );
		}
		else { B( "glass" ); OB( f, glass, l, r, d1 - .05f, d1 - .044f, z0 + w, z1 - w ); }
	}
}
void SillLintel( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, string style, string mat, float head = .26f, float ext = .12f, bool key = false )
{
	B( style ); OB( f, mat, a0 - ext, a1 + ext, -.16f, .075f, z0 - .11f, z0 ); OB( f, mat, a0 - ext + .03f, a1 + ext - .03f, -.02f, .04f, z0 - .16f, z0 - .11f );
	OB( f, mat, a0 - ext, a1 + ext, -.02f, .03f, z1, z1 + head ); if ( key ) { float c = (a0 + a1) / 2; OB( f, mat, c - .1f, c + .1f, -.02f, .075f, z1 - .03f, z1 + head + .06f ); }
}
// Glazed screen between two points on plan: stall riser, posts, transom lights.
void Screen( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float d, float z0, float z1, float stall, float transom, int n, string st, string stallMat, string stallStyle )
{
	const float p = .035f; if ( stall > 0 ) { B( stallStyle ); OB( f, stallMat, a0, a1, d - .09f, d + .05f, z0, z0 + stall ); B( st ); OB( f, PLAIN, a0, a1, d - .1f, d + .09f, z0 + stall, z0 + stall + .05f ); }
	B( st ); float b = z0 + (stall > 0 ? stall + .05f : 0); OB( f, PLAIN, a0, a1, d - p, d + p, z1 - .07f, z1 ); if ( transom > 0 ) OB( f, PLAIN, a0, a1, d - p, d + p, transom - .03f, transom + .03f ); if ( stall <= 0 ) OB( f, PLAIN, a0, a1, d - p, d + p, z0, z0 + .09f );
	for ( int i = 0; i <= n; i++ ) { float a = a0 + (a1 - a0) * i / n; OB( f, PLAIN, MathF.Max( a - p, a0 ), MathF.Min( a + p, a1 ), d - p - .012f, d + p + .012f, b, z1 ); }
	B( "glass" ); OB( f, GLASS, a0, a1, d - .004f, d + .004f, b, z1 );
}
// Shopfront inside an opening a0..a1; the entrance da0..da1 sits `rec` behind the glass line.
void Shop( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z0, float z1, float da0, float da1, float rec, float stall, string st, string stallMat, string stallStyle, float ceil, float open )
{
	const float d = -.18f; float tr = z0 + 2.5f, b = d - rec; int N( float w ) => Math.Max( 1, (int)MathF.Round( w / 1.75f ) );
	if ( da0 - a0 > .15f ) Screen( f, a0, da0, d, z0, z1, stall, tr, N( da0 - a0 ), st, stallMat, stallStyle ); if ( a1 - da1 > .15f ) Screen( f, da1, a1, d, z0, z1, stall, tr, N( a1 - da1 ), st, stallMat, stallStyle );
	if ( rec > 0 )
	{
		var l = (At( f, da0, d, 0 ), f.n * -1, f.u); var r = (At( f, da1, b, 0 ), f.n, f.u * -1);   // returns face into the lobby
		Screen( l, 0, rec, 0, z0, z1, stall, tr, 1, st, stallMat, stallStyle ); Screen( r, 0, rec, 0, z0, z1, stall, tr, 1, st, stallMat, stallStyle );
		B( "white" ); OB( f, PLASTER, da0 - .03f, da1 + .03f, b - .05f, -.28f, z1, ceil );
	}
	// entrance: leaf 1.05 m clear, optional second leaf or sidelights, transom above
	float w = da1 - da0; int leaves = w > 2.35f ? 2 : 1; float lw = 1.06f, m0 = da0 + (w - lw * leaves) / 2, m1 = m0 + lw * leaves; B( st );
	OB( f, PLAIN, da0, da1, b - .05f, b + .05f, tr - .04f, tr + .04f ); OB( f, PLAIN, da0, da1, b - .04f, b + .04f, z1 - .07f, z1 ); OB( f, PLAIN, m0 - .06f, m0, b - .05f, b + .05f, z0, z1 ); OB( f, PLAIN, m1, m1 + .06f, b - .05f, b + .05f, z0, z1 );
	B( "glass" ); OB( f, GLASS, da0, da1, b - .004f, b + .004f, tr + .04f, z1 - .07f );
	if ( m0 - .06f - da0 > .12f ) { Screen( f, da0, m0 - .06f, b, z0, tr, stall, 0, 1, st, stallMat, stallStyle ); Screen( f, m1 + .06f, da1, b, z0, tr, stall, 0, 1, st, stallMat, stallStyle ); } else { B( st ); OB( f, PLAIN, da0, m0 - .06f, b - .05f, b + .05f, z0, tr ); OB( f, PLAIN, m1 + .06f, da1, b - .05f, b + .05f, z0, tr ); }
	glazedLeaves.Add( (st, At( f, m0 + .01f, b, z0 + .012f ), f.u, lw - .02f, tr - .04f - z0 - .025f, open) ); if ( leaves == 2 ) glazedLeaves.Add( (st, At( f, m1 - .01f, b, z0 + .012f ), f.u * -1, lw - .02f, tr - .04f - z0 - .025f, -open) );
}
void Rail( Vector3 a, Vector3 b, float h = 1.05f, float gap = .13f, bool mid = false )
{
	Bar( METAL, a + Vector3.Up * h, b + Vector3.Up * h, .045f, .045f ); Bar( METAL, a + Vector3.Up * .1f, b + Vector3.Up * .1f, .03f, .012f ); if ( mid ) Bar( METAL, a + Vector3.Up * h * .55f, b + Vector3.Up * h * .55f, .035f, .012f );
	int n = Math.Max( 1, (int)((b - a).Length / gap) ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, i / (float)n ); bool post = i == 0 || i == n; Bar( METAL, p, p + Vector3.Up * h, post ? .04f : .014f, post ? .04f : .014f ); }
}
void Board( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z, float w, float h, string st, Color ink, params (string s, float dz, float cap)[] lines )
{
	B( st ); OB( f, PLAIN, a - w / 2, a + w / 2, d - .02f, d, z - h / 2, z + h / 2 ); B( "black" ); foreach ( int s in new[] { -1, 1 } ) OB( f, METAL, a + s * w * .4f - .004f, a + s * w * .4f + .004f, d - .014f, d - .006f, z + h / 2, z + h / 2 + .35f ); foreach ( var (s, dz, cap) in lines ) Text( s, At( f, a, d + .008f, z + dz ), f.n, cap, ink );
}
// Solid straight flight climbing along -d of the frame.
void Flight( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, int risers, float rise, float tread, string mat, string style )
{
	B( style ); float slope = rise / tread;
	for ( int i = 0; i < risers; i++ )
	{
		float d0 = -i * tread, d1 = d0 - tread, zi = z + i * rise, zt = zi + rise; FQ( f, mat, V3( a0, d0, zi ), V3( a1, d0, zi ), V3( a1, d0, zt ), V3( a0, d0, zt ) ); if ( i == risers - 1 ) break;
		float b0 = z - d0 * slope - .17f, b1 = b0 + rise; FQ( f, mat, V3( a0, d0, zt ), V3( a1, d0, zt ), V3( a1, d1, zt ), V3( a0, d1, zt ) ); FQ( f, mat, V3( a0, d1, b1 ), V3( a1, d1, b1 ), V3( a1, d0, b0 ), V3( a0, d0, b0 ) );
		FQ( f, mat, V3( a1, d0, b0 ), V3( a1, d1, b1 ), V3( a1, d1, zt ), V3( a1, d0, zt ) ); FQ( f, mat, V3( a0, d1, b1 ), V3( a0, d0, b0 ), V3( a0, d0, zt ), V3( a0, d1, zt ) );
		B( "black" ); OB( f, METAL, a0 + .04f, a1 - .04f, d0 - .05f, d0 + .012f, zt - .025f, zt + .004f ); B( style );
	}
}
void Top( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, V3( x0, y0, z ), V3( x1, y0, z ), V3( x1, y1, z ), V3( x0, y1, z ) );
void Under( string m, float x0, float x1, float y0, float y1, float z ) => Quad( m, V3( x0, y1, z ), V3( x1, y1, z ), V3( x1, y0, z ), V3( x0, y0, z ) );
void Holed( Action<float, float, float, float> q, float x0, float x1, float y0, float y1, float hx0, float hx1, float hy0, float hy1 ) { if ( hy0 > y0 ) q( x0, x1, y0, hy0 ); if ( y1 > hy1 ) q( x0, x1, hy1, y1 ); if ( hx0 > x0 ) q( x0, hx0, hy0, hy1 ); if ( x1 > hx1 ) q( hx1, x1, hy0, hy1 ); }
void Skirt( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, string st = "white" ) { B( st ); OB( f, PLAIN, a0, a1, 0, .018f, z, z + .13f ); }
void Troffer( float x, float y, float z, bool lamp, float radius = 6.5f, float power = 1.3f )
{
	B( "alu" ); var f = Fr( x, y, 0, -1 ); OB( f, PLAIN, -.62f, .62f, -.32f, .32f, z - .03f, z ); B( "emit" ); OB( f, EMIT, -.57f, .57f, -.27f, .27f, z - .034f, z - .028f ); if ( lamp ) { }
}
void Downpipe( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z0, float z1, string st = "pipe" )
{
	B( st ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .09f, z1 ), .05f ); Tube( METAL, At( f, a, .09f, z0 + .12f ), At( f, a, .26f, z0 + .03f ), .05f ); for ( float z = z0 + 1.2f; z < z1; z += 2.4f ) { Tube( METAL, At( f, a, .09f, z ), At( f, a, .09f, z + .07f ), .062f ); OB( f, METAL, a - .08f, a + .08f, 0, .03f, z, z + .07f ); }
	OB( f, METAL, a - .17f, a + .17f, .0f, .24f, z1, z1 + .28f );
}
void Coping( Vector2[] path, float z, string st, string mat, float t = .35f, float over = .06f, bool closed = false ) { B( st ); Sweep( mat, new Vector2[] { new( -t - over, z ), new( over, z ), new( over, z + .09f ), new( -t / 2, z + .13f ), new( -t - over, z + .09f ), new( -t - over, z ) }, path, closed ); }
// ---------- additions for this district ----------
(Vector3 o, Vector3 u, Vector3 n) Fc( char s, float c ) => s switch { 'S' => (V3( 0, c, 0 ), V3( 1, 0, 0 ), V3( 0, -1, 0 )), 'E' => (V3( c, 0, 0 ), V3( 0, 1, 0 ), V3( 1, 0, 0 )), 'N' => (V3( 0, c, 0 ), V3( -1, 0, 0 ), V3( 0, 1, 0 )), _ => (V3( c, 0, 0 ), V3( 0, -1, 0 ), V3( -1, 0, 0 )) };
(Vector3 o, Vector3 u, Vector3 n) Fu( float x, float y, float yaw ) { float r = yaw * MathF.PI / 180, ux = MathF.Cos( r ), uy = MathF.Sin( r ); return (V3( x, y, 0 ), V3( ux, uy, 0 ), V3( uy, -ux, 0 )); }
bool Neg( char s ) => s is 'N' or 'W';
(float a0, float a1, float z0, float z1) Op( char s, float w0, float w1, float z0, float z1 ) => Neg( s ) ? (-w1, -w0, z0, z1) : (w0, w1, z0, z1);
// External wall by world coordinates; openings are given in world coordinates too.
void Ext( char s, float c, float w0, float w1, float z0, float z1, float t, string mo, string mi, string so, string si, IEnumerable<(float a0, float a1, float z0, float z1)> ops = null )
{
	var o = Op( s, w0, w1, z0, z1 ); Wall( Fc( s, c ), o.a0, o.a1, z0, z1, t, mo, mi, so, si, (ops ?? Array.Empty<(float, float, float, float)>()).Select( q => Op( s, q.a0, q.a1, q.z0, q.z1 ) ).ToArray() );
}
// Modern aluminium window: frame, mullions, glass, outside sill. blind 0 none, 1 roller part down, 2 mostly down.
void MWin( char s, float c, float w0, float w1, float z0, float z1, int panes, string frame = "dgrey", string glass = null, int blind = 0, float set = .12f, float trans = 0, bool sill = true )
{
	var f = Fc( s, c ); var q = Op( s, w0, w1, z0, z1 ); float a0 = q.a0, a1 = q.a1; const float w = .05f; float d1 = -set, d0 = -set - .08f; B( frame );
	OB( f, PLAIN, a0, a0 + w, d0, d1, z0, z1 ); OB( f, PLAIN, a1 - w, a1, d0, d1, z0, z1 ); OB( f, PLAIN, a0 + w, a1 - w, d0, d1, z1 - w, z1 ); OB( f, PLAIN, a0 + w, a1 - w, d0, d1, z0, z0 + w );
	for ( int i = 1; i < panes; i++ ) { float a = a0 + (a1 - a0) * i / panes; OB( f, PLAIN, a - .025f, a + .025f, d0, d1, z0 + w, z1 - w ); } if ( trans > 0 ) OB( f, PLAIN, a0 + w, a1 - w, d0, d1, z0 + trans - .025f, z0 + trans + .025f );
	if ( sill ) OB( f, PLAIN, a0 - .03f, a1 + .03f, -set, .05f, z0 - .04f, z0 ); B( "glass" ); float g = (d0 + d1) / 2; OB( f, glass ?? GLASS, a0 + w, a1 - w, g - .004f, g + .004f, z0 + w, z1 - w );
	if ( blind > 0 ) { B( "blind" ); float drop = (z1 - z0) * (blind == 1 ? .35f : .8f); OB( f, PLAIN, a0 + w, a1 - w, d0 - .09f, d0 - .02f, z1 - drop, z1 - w ); }
}
var leaves = new List<(string style, Vector3 hinge, Vector3 dir, float w, float h, float open, int kind)>();
// Internal partition. alongX: runs east-west at y = c (d points south); otherwise north-south at x = c (d points east). kind 0 glazed, 1 vision panel, 2 plain, 9 clear opening.
void Part( bool alongX, float c, float s0, float s1, float z0, float z1, string stOut, string stIn, (float c, float w, float open, int kind)[] drs = null, string dado = null, (float, float, float, float)[] extra = null, string mat = null, string mat2 = null )
{
	var f = Fc( alongX ? 'S' : 'E', alongX ? c - .1f : c + .1f ); drs ??= new (float c, float w, float open, int kind)[0]; float H( int k ) => k == 9 ? 2.6f : 2.35f;
	var ops = drs.Select( d => (d.c - d.w / 2 - .05f, d.c + d.w / 2 + .05f, z0, z0 + H( d.kind ) + .05f) ).Concat( extra ?? Array.Empty<(float, float, float, float)>() ).ToArray(); Wall( f, s0, s1, z0, z1, .2f, mat ?? PLASTER, mat2 ?? mat ?? PLASTER, stOut, stIn, ops );
	foreach ( var d in drs )
	{
		float a0 = d.c - d.w / 2 - .05f, a1 = d.c + d.w / 2 + .05f, h = H( d.kind ); B( d.kind == 9 ? "alu" : "dgrey" );
		OB( f, PLAIN, a0 - .05f, a0 + .05f, -.225f, .025f, z0, z0 + h + .1f ); OB( f, PLAIN, a1 - .05f, a1 + .05f, -.225f, .025f, z0, z0 + h + .1f ); OB( f, PLAIN, a0 + .05f, a1 - .05f, -.225f, .025f, z0 + h, z0 + h + .1f );
		if ( d.kind != 9 ) Leaves( f, d.c, -.1f, z0, d.w, h, d.open, d.kind );
	}
	var cuts = drs.Select( d => (a: d.c - d.w / 2 - .1f, b: d.c + d.w / 2 + .1f) ).Concat( (extra ?? Array.Empty<(float, float, float, float)>()).Where( e => e.Item3 < z0 + .9f ).Select( e => (a: e.Item1, b: e.Item2) ) ).OrderBy( q => q.a ).ToList(); float at = s0; cuts.Add( (s1, s1) );
	foreach ( var (a, b) in cuts ) { if ( a - at > .1f ) foreach ( var (x0, x1) in new[] { (0f, .015f), (-.215f, -.2f) } ) { B( dado ?? "dgrey" ); OB( f, PLAIN, at, a, x0, x1, z0, z0 + (dado is null ? .11f : 1.05f) ); if ( dado != null ) { B( "base" ); OB( f, WOOD, at, a, x0 > -.01f ? 0 : -.25f, x0 > -.01f ? .05f : -.2f, z0 + .86f, z0 + 1.0f ); } } at = b; }
}
void Leaves( (Vector3 o, Vector3 u, Vector3 n) f, float c, float d, float z, float w, float h, float open, int kind, string st = null )
{
	st ??= kind == 0 ? "dgrey" : "tealmid"; if ( w > 1.45f ) { leaves.Add( (st, At( f, c - w / 2, d, z + .012f ), f.u, w / 2 - .005f, h - .02f, open, kind) ); leaves.Add( (st, At( f, c + w / 2, d, z + .012f ), f.u * -1, w / 2 - .005f, h - .02f, -open, kind) ); }
	else leaves.Add( (st, At( f, c - w / 2, d, z + .012f ), f.u, w - .005f, h - .02f, open, kind) );
}
// Chamfered block, for seats, mattresses and cushions.
void Pad( (Vector3 o, Vector3 u, Vector3 n) f, string m, float a0, float a1, float d0, float d1, float z0, float z1, float b = .03f )
{
	float zb = z1 - b; FQ( f, m, V3( a0, d1, z0 ), V3( a1, d1, z0 ), V3( a1, d1, zb ), V3( a0, d1, zb ) ); FQ( f, m, V3( a1, d0, z0 ), V3( a0, d0, z0 ), V3( a0, d0, zb ), V3( a1, d0, zb ) ); FQ( f, m, V3( a1, d1, z0 ), V3( a1, d0, z0 ), V3( a1, d0, zb ), V3( a1, d1, zb ) ); FQ( f, m, V3( a0, d0, z0 ), V3( a0, d1, z0 ), V3( a0, d1, zb ), V3( a0, d0, zb ) );
	FQ( f, m, V3( a0, d1, zb ), V3( a1, d1, zb ), V3( a1 - b, d1 - b, z1 ), V3( a0 + b, d1 - b, z1 ) ); FQ( f, m, V3( a1, d0, zb ), V3( a0, d0, zb ), V3( a0 + b, d0 + b, z1 ), V3( a1 - b, d0 + b, z1 ) ); FQ( f, m, V3( a1, d1, zb ), V3( a1, d0, zb ), V3( a1 - b, d0 + b, z1 ), V3( a1 - b, d1 - b, z1 ) ); FQ( f, m, V3( a0, d0, zb ), V3( a0, d1, zb ), V3( a0 + b, d1 - b, z1 ), V3( a0 + b, d0 + b, z1 ) );
	FQ( f, m, V3( a0 + b, d1 - b, z1 ), V3( a1 - b, d1 - b, z1 ), V3( a1 - b, d0 + b, z1 ), V3( a0 + b, d0 + b, z1 ) ); FQ( f, m, V3( a0, d0, z0 ), V3( a1, d0, z0 ), V3( a1, d1, z0 ), V3( a0, d1, z0 ) );
}
void Prism( (Vector3 o, Vector3 u, Vector3 n) f, string m, float d0, float d1, params (float a, float z)[] p )
{	// side profile in (a, z), counter-clockwise seen from +d
	Face( m, p.Select( q => At( f, q.a, d1, q.z ) ).ToArray() ); Face( m, p.Reverse().Select( q => At( f, q.a, d0, q.z ) ).ToArray() );
	for ( int i = 0; i < p.Length; i++ ) { var q = p[i]; var r = p[(i + 1) % p.Length]; Face( m, new[] { At( f, q.a, d1, q.z ), At( f, q.a, d0, q.z ), At( f, r.a, d0, r.z ), At( f, r.a, d1, r.z ) } ); }
}
// Hospital bed: head at (x, y), feet 2.1 m along yaw.
void Bed( float x, float y, float z, float yaw, bool blanket = true )
{
	var f = Fu( x, y, yaw ); B( "steel" ); OB( f, METAL, .1f, 2.0f, -.36f, .36f, z + .27f, z + .33f ); foreach ( float a in new[] { .55f, 1.5f } ) OB( f, METAL, a, a + .16f, -.2f, .2f, z + .33f, z + .5f ); foreach ( float a in new[] { .2f, 1.85f } ) foreach ( float d in new[] { -.3f, .27f } ) OB( f, METAL, a, a + .04f, d, d + .03f, z + .1f, z + .27f );
	B( "black" ); foreach ( float a in new[] { .16f, 1.81f } ) foreach ( float d in new[] { -.31f, .27f } ) OB( f, PLAIN, a, a + .12f, d, d + .04f, z, z + .12f ); B( "white" ); OB( f, PLAIN, .04f, 2.08f, -.45f, .45f, z + .5f, z + .55f ); OB( f, PLAIN, -.03f, .02f, -.46f, .46f, z + .35f, z + 1.05f ); OB( f, PLAIN, 2.1f, 2.15f, -.46f, .46f, z + .35f, z + .88f );
	B( "linen" ); Pad( f, PLAIN, .78f, 2.08f, -.43f, .43f, z + .55f, z + .69f ); Prism( f, PLAIN, -.43f, .43f, (.8f, z + .55f), (.8f, z + .69f), (.14f, z + 1.03f), (.08f, z + .91f) ); Prism( f, PLAIN, -.27f, .27f, (.5f, z + .84f), (.5f, z + .89f), (.38f, z + 1.01f), (.2f, z + 1.09f), (.14f, z + 1.03f) );
	if ( blanket ) { B( "blanket" ); Pad( f, PLAIN, 1.0f, 2.1f, -.46f, .46f, z + .52f, z + .725f, .04f ); B( "linen" ); OB( f, PLAIN, .92f, 1.05f, -.462f, .462f, z + .56f, z + .732f ); }
	B( "steel" ); foreach ( float d in new[] { -.5f, .48f } ) { OB( f, METAL, .85f, 1.5f, d, d + .02f, z + .86f, z + .89f ); OB( f, METAL, .85f, 1.5f, d, d + .02f, z + .72f, z + .74f ); foreach ( float a in new[] { .85f, 1.16f, 1.48f } ) OB( f, METAL, a, a + .02f, d, d + .02f, z + .52f, z + .86f ); }
}
void Curtain( Vector3 a, Vector3 b, float z0, float z1, string st = "curtain" )
{
	B( st ); var e = b - a; float len = e.Length; e = e.Normal; var n = V3( -e.y, e.x, 0 ); int k = Math.Max( 3, (int)(len / .075f) ); Vector3 P( int i, float z ) => (a + e * (len * i / k) + n * (MathF.Sin( i * 1.9f ) * .045f)).WithZ( z );
	for ( int i = 0; i < k; i++ ) { Quad( PLAIN, P( i, z0 ), P( i + 1, z0 ), P( i + 1, z1 ), P( i, z1 ) ); Quad( PLAIN, P( i + 1, z0 ), P( i, z0 ), P( i, z1 ), P( i + 1, z1 ) ); }
}
void Rod( string st, Vector3 a, Vector3 b, float r, int seg = 6 ) { B( st ); Tube( METAL, a, b, r, -1, seg ); }
void Iv( float x, float y, float z ) { var p = V3( x, y, z ); B( "steel" ); foreach ( float t in new[] { 0f, 60, 120 } ) { var q = Rotation.FromYaw( t ).Forward * .26f; Bar( METAL, p + q + Vector3.Up * .07f, p - q + Vector3.Up * .07f, .03f, .03f ); } Tube( METAL, p + Vector3.Up * .07f, p + Vector3.Up * 1.95f, .013f, -1, 6 ); Bar( METAL, p + V3( -.12f, 0, 1.94f ), p + V3( .12f, 0, 1.94f ), .012f, .012f ); B( "linen" ); OB( Fr( x, y, 0, -1 ), PLAIN, .06f, .17f, -.02f, .02f, z + 1.6f, z + 1.9f ); }
void Trolley( float x, float y, float z, float yaw, bool kit = true )
{
	var f = Fu( x, y, yaw ); B( "steel" ); foreach ( float h in new[] { .22f, .88f } ) OB( f, METAL, -.38f, .38f, -.23f, .23f, z + h, z + h + .025f ); foreach ( float a in new[] { -.38f, .355f } ) foreach ( float d in new[] { -.23f, .205f } ) OB( f, METAL, a, a + .025f, d, d + .025f, z + .06f, z + .96f );
	if ( kit ) { B( "white" ); OB( f, PLAIN, -.3f, -.05f, -.14f, .1f, z + .905f, z + .96f ); Lathe( PLAIN, At( f, .16f, .05f, z + .905f ), 8, (.05f, 0), (.09f, .05f) ); B( "tealmid" ); OB( f, PLAIN, -.28f, .22f, -.16f, .16f, z + .245f, z + .4f ); }
}
// Flat screen on a stand, keyboard in front. Faces along yaw.
void Pc( float x, float y, float z, float yaw ) { var f = Fu( x, y, yaw + 90 ); B( "black" ); OB( f, PLAIN, -.28f, .28f, -.02f, .015f, z + .12f, z + .47f ); OB( f, PLAIN, -.03f, .03f, -.05f, -.02f, z, z + .3f ); OB( f, PLAIN, -.12f, .12f, -.1f, .08f, z, z + .012f ); OB( f, PLAIN, -.22f, .22f, .2f, .34f, z, z + .02f ); B( "screen" ); FQ( f, EMIT, V3( -.265f, .017f, z + .14f ), V3( .265f, .017f, z + .14f ), V3( .265f, .017f, z + .455f ), V3( -.265f, .017f, z + .455f ) ); }
void Monitor( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z )
{	// patient monitor on a wall bracket
	B( "white" ); OB( f, PLAIN, a - .2f, a + .2f, d + .1f, d + .2f, z, z + .32f ); OB( f, PLAIN, a - .03f, a + .03f, d, d + .1f, z + .1f, z + .2f ); B( "black" ); OB( f, PLAIN, a - .17f, a + .17f, d + .2f, d + .205f, z + .06f, z + .29f );
	B( "greenlit" ); for ( int i = 0; i < 9; i++ ) { float p = a - .15f + i * .022f, h0 = z + .23f + (i == 4 ? .04f : i == 5 ? -.03f : 0), h1 = z + .23f + (i == 3 ? .04f : i == 4 ? -.03f : 0); FQ( f, EMIT, V3( p, d + .207f, h0 - .004f ), V3( p + .022f, d + .207f, h1 - .004f ), V3( p + .022f, d + .207f, h1 + .004f ), V3( p, d + .207f, h0 + .004f ) ); } B( "screen" ); OB( f, EMIT, a + .07f, a + .14f, d + .205f, d + .207f, z + .1f, z + .25f ); FQ( f, EMIT, V3( a - .15f, d + .207f, z + .12f ), V3( a + .04f, d + .207f, z + .12f ), V3( a + .04f, d + .207f, z + .126f ), V3( a - .15f, d + .207f, z + .126f ) );
}
void Cyl( float x, float y, float z ) { B( "whitepipe" ); Lathe( METAL, V3( x, y, z ), 12, (.1f, 0), (.11f, .03f), (.11f, 1.0f) ); B( "darkpipe" ); Lathe( METAL, V3( x, y, z + 1.0f ), 12, (.11f, 0), (.09f, .08f), (.035f, .15f), (.03f, .24f) ); }
void HeadWall( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z, bool mon = true, float hw = 1.05f )
{
	float hl = MathF.Min( .5f, hw - .05f ); B( "white" ); OB( f, PLAIN, a - hw, a + hw, d, d + .07f, z + 1.35f, z + 1.6f ); B( "tealmid" ); OB( f, PLAIN, a - hw, a + hw, d + .07f, d + .076f, z + 1.36f, z + 1.4f ); B( "emit" ); OB( f, EMIT, a - hl, a + hl, d + .02f, d + .06f, z + 1.6f, z + 1.62f ); B( "dgrey" ); if ( hw < 1 ) for ( int i = 0; i < 4; i++ ) OB( f, PLAIN, a - .28f + i * .15f, a - .2f + i * .15f, d + .07f, d + .078f, z + 1.45f, z + 1.53f ); else for ( int i = 0; i < 6; i++ ) OB( f, PLAIN, a - .9f + i * .15f, a - .82f + i * .15f, d + .07f, d + .078f, z + 1.45f, z + 1.53f ); if ( mon ) Monitor( f, a + .75f, d + .02f, z + 1.68f );
}
void Seats( float x, float y, float z, float yaw, int n )
{	// beam seating, sitters face along yaw
	var f = Fu( x, y, yaw + 90 ); float w = .58f, l = n * w; B( "steel" ); OB( f, METAL, -l / 2, l / 2, -.04f, .04f, z + .3f, z + .36f ); foreach ( float a in new[] { -l / 2 + .25f, l / 2 - .3f } ) { OB( f, METAL, a, a + .05f, -.02f, .02f, z + .04f, z + .3f ); OB( f, METAL, a, a + .05f, -.28f, .3f, z, z + .04f ); }
	B( "tealmid" ); for ( int i = 0; i < n; i++ ) { float a = -l / 2 + i * w + .03f; Pad( f, PLAIN, a, a + w - .06f, -.22f, .27f, z + .39f, z + .46f ); Prism( (f.o, f.n * -1, f.u), PLAIN, a, a + w - .06f, (.2f, z + .46f), (.26f, z + .46f), (.36f, z + .9f), (.3f, z + .9f) ); }
}
void Shelves( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, int levels, int seed, float depth = .4f, float h = 2.1f )
{	// boxed stock on white shelving, back at d = 0
	B( "white" ); foreach ( float a in new[] { a0, a1 - .03f } ) OB( f, PLAIN, a, a + .03f, 0, depth, z, z + h ); OB( f, PLAIN, a0, a1, 0, .015f, z, z + h ); var rnd = new Random( seed ); string[] cs = { "linen", "blanket", "white", "tealmid", "buff", "sage" };
	for ( int i = 0; i < levels; i++ ) { float q = z + .1f + i * (h - .1f) / levels; B( "white" ); OB( f, PLAIN, a0 + .03f, a1 - .03f, .015f, depth, q, q + .025f ); for ( float a = a0 + .06f; a < a1 - .25f; ) { float w = .1f + rnd.NextSingle() * .18f, t = .1f + rnd.NextSingle() * ((h - .1f) / levels - .2f); if ( rnd.NextSingle() > .18f ) { B( cs[rnd.Next( cs.Length )] ); OB( f, PLAIN, a, a + w - .015f, .06f, depth - .03f - rnd.NextSingle() * .05f, q + .025f, q + .025f + t ); } a += w; } }
}
void Lift( (Vector3 o, Vector3 u, Vector3 n) f, float a, float z, string floor )
{
	B( "steel" ); OB( f, METAL, a - .66f, a - .55f, 0, .05f, z, z + 2.35f ); OB( f, METAL, a + .55f, a + .66f, 0, .05f, z, z + 2.35f ); OB( f, METAL, a - .66f, a + .66f, 0, .05f, z + 2.15f, z + 2.3f ); B( "alu" ); OB( f, METAL, a - .55f, a - .004f, 0, .015f, z, z + 2.15f ); OB( f, METAL, a + .004f, a + .55f, 0, .015f, z, z + 2.15f ); B( "black" ); OB( f, PLAIN, a - .16f, a + .16f, 0, .05f, z + 2.4f, z + 2.58f ); OB( f, PLAIN, a + .8f, a + .88f, 0, .02f, z + 1f, z + 1.2f ); B( "emit" ); OB( f, EMIT, a + .825f, a + .855f, .02f, .025f, z + 1.11f, z + 1.14f ); Text( floor, At( f, a, .056f, z + 2.49f ), f.n, .1f, new Color( 1f, .35f, .1f ) );
}
// Two-part vertical-lift sectional door. Lower half climbs one door height, upper half climbs half of it; both park above the opening.
var lifts = new List<(string st, (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, float h, bool open, string label)>();
void LiftDoor( (Vector3 o, Vector3 u, Vector3 n) f, float a0, float a1, float z, float h, bool open, string st, string label = null )
{
	B( "dgrey" ); foreach ( float a in new[] { a0 - .2f, a1 + .06f } ) { OB( f, METAL, a, a + .14f, -.62f, -.36f, z, z + h * 1.5f + .1f ); } OB( f, METAL, a0 - .2f, a1 + .2f, -.7f, -.36f, z + h * 1.5f + .1f, z + h * 1.5f + .28f ); B( "pipe" ); Tube( METAL, At( f, a0, -.53f, z + h * 1.5f + .4f ), At( f, a1, -.53f, z + h * 1.5f + .4f ), .05f, -1, 8 ); lifts.Add( (st, f, a0 - .05f, a1 + .05f, z, h, open, label) );
}
void Stair( float xi0, float xi1, float ys, float yn, float z, float zt, float w, float hand = 1.0f )
{	// dog-leg between x xi0..xi1: up north on the west side, back south on the east
	int n = (int)MathF.Round( (zt - z) / .163f ); if ( n % 2 == 1 ) n++; int half = n / 2; float r = (zt - z) / n; const float tr = .28f; float run = (half - 1) * tr, zl = z + half * r;
	Flight( Fr( xi0, ys, 0, -1 ), 0, w, z, half, r, tr, CONCR, "conc" ); Flight( Fr( xi1, ys + run, 0, 1 ), 0, w, zl, half, r, tr, CONCR, "conc" ); B( "conc" ); OB( Fr( xi0, yn, 0, -1 ), CONCR, 0, xi1 - xi0, 0, yn - ys - run, zl - .2f, zl - .001f );
	B( "black" ); Rail( V3( xi0 + w + .04f, ys, z + r * .5f ), V3( xi0 + w + .04f, ys + run, zl - r * .5f ), hand, .28f ); Rail( V3( xi1 - w - .04f, ys + run, zl + r * .5f ), V3( xi1 - w - .04f, ys, z + n * r - r * .5f ), hand, .28f );
	Tube( METAL, V3( xi0 + .07f, ys, z + .95f + r ), V3( xi0 + .07f, ys + run, zl + .95f ), .02f, -1, 8 );
}
void Pic( char s, float c, float w, float z, float wd, float ht, string st )
{	// framed print: three bands in one colour family
	var f = Fc( s, c ); float a = Neg( s ) ? -w : w; B( "dgrey" ); OB( f, PLAIN, a - wd / 2 - .04f, a + wd / 2 + .04f, 0, .03f, z - ht / 2 - .04f, z + ht / 2 + .04f ); B( "linen" ); OB( f, PLAIN, a - wd / 2, a + wd / 2, .03f, .034f, z - ht / 2, z + ht / 2 ); B( st ); OB( f, PLAIN, a - wd / 2 + .06f, a + wd / 2 - .06f, .034f, .037f, z - ht / 2 + .06f, z ); B( "blanket" ); OB( f, PLAIN, a - wd / 2 + .06f, a + wd / 2 - .06f, .034f, .037f, z + .02f, z + ht / 2 - .06f );
}
void Trof( float x, float y, float z, bool longY = false ) { B( "alu" ); var f = longY ? Fr( x, y, 1, 0 ) : Fr( x, y, 0, -1 ); OB( f, PLAIN, -.62f, .62f, -.17f, .17f, z - .03f, z ); B( "emit" ); FQ( f, EMIT, V3( -.58f, -.13f, z - .032f ), V3( .58f, -.13f, z - .032f ), V3( .58f, .13f, z - .032f ), V3( -.58f, .13f, z - .032f ) ); }
void Glow( float x, float y, float z, float r, float p, Color? c = null ) => Lamp( V3( x, y, z ), r, (c ?? new Color( 1f, .96f, .88f )) * p, root );
void Tree( float x, float y, float z, float s = .58f ) { Put( "oak_tree_3", V3( x, y, z - .05f ), x * 37 % 360, root, s, null, false ); var t = new GameObject( true, "Trunk" ); t.Parent = root; t.WorldPosition = V3( x, y, z ) * U; t.Tags.Add( "world" ); var c = t.Components.Create<CapsuleCollider>(); c.Start = Vector3.Zero; c.End = Vector3.Up * 70; c.Radius = 6; c.Static = true; }
void Kerb( float x0, float x1, float y0, float y1, float z = 43.2f, string top = null, string st = "walk" ) { B( "kerb" ); foreach ( var (a, b, c, d) in new[] { (x0, x1, y0, y0 + .15f), (x0, x1, y1 - .15f, y1), (x0, x0 + .15f, y0 + .15f, y1 - .15f), (x1 - .15f, x1, y0 + .15f, y1 - .15f) } ) Box( WALK, V3( a, c, 42.9f ), V3( b, d, z ) ); if ( top != null ) { B( st ); Top( top, x0 + .15f, x1 - .15f, y0 + .15f, y1 - .15f, z - .005f ); } }
void Stripe( float x0, float x1, float y0, float y1, float z, string st = "paint" ) { B( st ); Top( PLAIN, x0, x1, y0, y1, z ); }

// ================= C1R2: Ironvale General Hospital, x -494..-442, y -160..-126 =================
{
	const float F = 43.2f, L2 = 47.8f, L3 = 52f, R = 67.2f, CT = 71.4f, C = 46.7f, C2 = 51.5f, X0 = -494, X1 = -442, Y0 = -160, Y1 = -126, TX0 = -490, TX1 = -451, TY0 = -148, TY1 = -130, XE = -441.7f, CY0 = -144, CY1 = -135, T = .35f; float[] lv = { F, L2, L3, 55.8f, 59.6f, 63.4f, R };
	var ink = new Color( .06f, .1f, .12f ); var pale = new Color( .95f, .96f, .95f ); (float, float, float, float) Q( float a, float b, float c, float d ) => (a, b, c, d); (float c, float w, float open, int kind) Do( float c, float w, float open, int kind ) => (c, w, open, kind);
	// ----- podium walls and windows
	bld = "HX"; float g0 = F + .35f, g1 = F + 3.2f, u0 = 48.7f, u1 = 50.95f;
	var sW = new[] { -493.1f, -489.2f, -485.3f }; var sE = new[] { -460.3f, -455.8f, -451.3f, -446.8f }; var nL2 = Enumerable.Range( 0, 12 ).Select( k => -492.8f + 4.2f * k ).ToArray(); var wL2 = Enumerable.Range( 0, 7 ).Select( k => -158.9f + 4.2f * k ).ToArray(); var eL2 = new[] { (-159f, -155.2f), (-154.2f, -150.4f), (-149.4f, -145.6f), (-133.9f, -130.9f), (-130f, -127f) };
	Ext( 'S', Y0, X0, -481.4f, 42.7f, 47.65f, T, STONE, PLASTER, "podium", "wall", sW.Select( x => Q( x, x + 3.2f, g0, g1 ) ) ); Ext( 'S', Y0, X0, -481.4f, 47.65f, 53.1f, T, PLASTER, PLASTER, "render", "wall", sW.Select( x => Q( x, x + 3.2f, u0, u1 ) ) );
	Ext( 'S', Y0, -460.6f, X1, 42.7f, 47.65f, T, STONE, PLASTER, "podium", "wall", new[] { Q( -460.3f, -456.7f, g0, g1 ), Q( -455.8f, -452.2f, g0, g1 ), Q( -450.4f, -447.7f, F + 1, g1 ), Q( -446.8f, -443.2f, F + 1, g1 ) } ); Ext( 'S', Y0, -460.6f, X1, 47.65f, 53.1f, T, PLASTER, PLASTER, "render", "wall", sE.Select( x => Q( x, x + 3.6f, u0, u1 ) ) );
	Ext( 'S', Y0, -481.4f, -460.6f, 42.7f, 53.1f, T, METAL, PLASTER, "teal", "wall", new[] { Q( -480.8f, -461.2f, F, 51.3f ) } );
	var nG = new List<(float, float, float, float)> { Q( -459.7f, -453.3f, F, F + 3.3f ), Q( -449.6f, -444f, F + 2, F + 3.2f ), Q( -492.4f, -487.6f, F + 2.7f, F + 3.25f ), Q( -485.4f, -480.6f, F + 2.7f, F + 3.25f ) }; foreach ( float x in new[] { -476.4f, -473.2f, -470f, -466.8f, -463.6f } ) nG.Add( Q( x - 1.1f, x + 1.1f, F + 2.15f, F + 3.2f ) );
	Ext( 'N', Y1, X0, X1, 42.7f, 47.65f, T, STONE, PLASTER, "podium", "wall", nG ); Ext( 'N', Y1, X0, X1, 47.65f, 53.1f, T, PLASTER, PLASTER, "render", "wall", nL2.Select( x => Q( x, x + 3.2f, u0, u1 ) ) );
	Ext( 'W', X0, Y0, Y1, 42.7f, 47.65f, T, STONE, PLASTER, "podium", "wall", new[] { Q( -158.6f, -155.2f, g0, g1 ), Q( -154f, -150.6f, g0, g1 ), Q( -146.6f, -145.2f, F + 2, F + 2.9f ), Q( -144.2f, -142.8f, F + 2, F + 2.9f ), Q( -140.5f, -139.3f, F, F + 2.4f ) } ); Ext( 'W', X0, Y0, Y1, 47.65f, 53.1f, T, PLASTER, PLASTER, "render", "wall", wL2.Select( y => Q( y, y + 3.2f, u0, u1 ) ) );
	foreach ( var (a, b) in new[] { (Y0, CY0), (CY1, Y1) } ) { bool so = a == Y0; Ext( 'E', X1, a, b, 42.7f, 47.65f, T, STONE, PLASTER, "podium", "wall", so ? new[] { Q( -158.6f, -155.8f, F + 1, g1 ), Q( -154.6f, -151.8f, F + 1, g1 ) } : new[] { Q( -133.6f, -128f, F + 2, F + 3.2f ) } ); Ext( 'E', X1, a, b, 47.65f, 53.1f, T, PLASTER, PLASTER, "render", "wall", eL2.Where( q => (q.Item1 < -140) == so ).Select( q => Q( q.Item1, q.Item2, u0, u1 ) ) ); }
	foreach ( float x in sW ) { MWin( 'S', Y0, x, x + 3.2f, g0, g1, 2, "dgrey", null, 0, .14f, 2.2f ); MWin( 'S', Y0, x, x + 3.2f, u0, u1, 3 ); } foreach ( float x in sE ) MWin( 'S', Y0, x, x + 3.6f, u0, u1, 3 );
	foreach ( var (a, b, z) in new[] { (-460.3f, -456.7f, g0), (-455.8f, -452.2f, g0), (-450.4f, -447.7f, F + 1), (-446.8f, -443.2f, F + 1) } ) MWin( 'S', Y0, a, b, z, g1, 2, "dgrey", null, z > g0 ? 1 : 0, .14f, z > g0 ? 0 : 2.2f );
	foreach ( float x in nL2 ) MWin( 'N', Y1, x, x + 3.2f, u0, u1, 3 ); foreach ( var (a, b, z0, z1) in nG.Skip( 1 ) ) MWin( 'N', Y1, a, b, z0, z1, b - a > 3 ? 4 : 2, "dgrey", FROST ); foreach ( float y in wL2 ) MWin( 'W', X0, y, y + 3.2f, u0, u1, 3 );
	foreach ( var (a, b) in eL2 ) MWin( 'E', X1, a, b, u0, u1, 3 ); MWin( 'E', X1, -158.6f, -155.8f, F + 1, g1, 2, "dgrey", null, 1 ); MWin( 'E', X1, -154.6f, -151.8f, F + 1, g1, 2, "dgrey", null, 1 ); MWin( 'E', X1, -133.6f, -128f, F + 2, F + 3.2f, 4, "dgrey", FROST ); foreach ( float y in new[] { -158.6f, -154f } ) MWin( 'W', X0, y, y + 3.4f, g0, g1, 2, "dgrey", null, 0, .14f, 2.2f ); foreach ( float y in new[] { -146.6f, -144.2f } ) MWin( 'W', X0, y, y + 1.4f, F + 2, F + 2.9f, 1, "dgrey", FROST );
	// horizontal brows, plinth, joint lines and parapet
	var ring = new Vector2[] { new( X0, Y1 ), new( X0, Y0 ), new( -481.4f, Y0 ) }; var ring2 = new Vector2[] { new( -460.6f, Y0 ), new( X1, Y0 ), new( X1, CY0 ) }; var ring3 = new Vector2[] { new( X1, CY1 ), new( X1, Y1 ), new( X0, Y1 ) };
	foreach ( var p in new[] { ring, ring2, ring3 } )
	{
		B( "dgrey" ); Sweep( METAL, new Vector2[] { new( 0, 47.5f ), new( .22f, 47.5f ), new( .22f, 47.66f ), new( 0, 47.72f ) }, p ); Sweep( METAL, new Vector2[] { new( 0, 51.05f ), new( .4f, 51.07f ), new( .4f, 51.16f ), new( 0, 51.22f ) }, p ); Coping( p, 53.1f, "alu", METAL, T, .06f ); B( "darkconc" ); Sweep( CONCR, new Vector2[] { new( 0, 42.7f ), new( .05f, 42.7f ), new( .05f, F + .22f ), new( 0, F + .25f ) }, p );
	}
	B( "dgrey" ); foreach ( var (s, c, a, b, st) in new[] { ('S', Y0, X0, -481.6f, 3.9f), ('S', Y0, -460.55f, X1, 4.5f), ('W', X0, Y0, Y1, 4.2f), ('E', X1, Y0, CY0, 4.8f) } ) { var f = Fc( s, c ); for ( float w = a + (s == 'S' && a > -470 ? .02f : .7f); w < b; w += st ) { var o = Op( s, w - .02f, w + .02f, 47.72f, 51.05f ); if ( s == 'S' && (w < X0 + .5f) ) continue; OB( f, METAL, o.a0, o.a1, 0, .06f, 47.72f, 51.05f ); } }
	// lobby curtain wall, sliding entrance and vestibule
	{
		var f = Fc( 'S', Y0 ); B( "dgrey" ); for ( int i = 0; i <= 8; i++ ) { float a = -480.8f + 2.45f * i; bool cut = i == 4; OB( f, METAL, MathF.Max( a - .04f, -480.8f ), MathF.Min( a + .04f, -461.2f ), -.26f, .06f, cut ? F + 2.7f : F, 51.3f ); }
		foreach ( float z in new[] { F + 2.7f, 47.6f, 49.4f } ) OB( f, METAL, -480.8f, -461.2f, -.22f, .02f, z - .04f, z + .04f ); OB( f, METAL, -480.8f, -473.45f, -.22f, .02f, F, F + .1f ); OB( f, METAL, -468.55f, -461.2f, -.22f, .02f, F, F + .1f ); B( "glass" ); OB( f, GLASS, -480.8f, -473.45f, -.11f, -.1f, F + .1f, F + 2.7f ); OB( f, GLASS, -468.55f, -461.2f, -.11f, -.1f, F + .1f, F + 2.7f ); OB( f, GLASS, -480.8f, -461.2f, -.11f, -.1f, F + 2.7f, 51.3f );
		var g = Fc( 'S', -157 ); B( "dgrey" ); foreach ( float a in new[] { -473.45f, -468.55f } ) { OB( g, METAL, a - .04f, a + .04f, -.05f, .05f, F, F + 2.78f ); OB( Fc( 'E', a ), METAL, Y0 + .3f, -157, -.03f, .03f, F, F + .1f ); } OB( g, METAL, -473.5f, -468.5f, -.05f, 2.75f, F + 2.7f, F + 2.82f ); B( "glass" ); foreach ( float a in new[] { -473.45f, -468.55f } ) OB( Fc( 'E', a ), GLASS, Y0 + .25f, -157.05f, -.005f, .005f, F + .1f, F + 2.7f );
		foreach ( var h in new[] { f, g } ) foreach ( var (a, b) in new[] { (-473.4f, -472.2f), (-469.8f, -468.6f) } ) { float d = h == f ? -.17f : 0; B( "alu" ); OB( h, METAL, a, a + .05f, d - .02f, d + .02f, F + .01f, F + 2.68f ); OB( h, METAL, b - .05f, b, d - .02f, d + .02f, F + .01f, F + 2.68f ); OB( h, METAL, a + .05f, b - .05f, d - .02f, d + .02f, F + .01f, F + .1f ); OB( h, METAL, a + .05f, b - .05f, d - .02f, d + .02f, F + 2.6f, F + 2.68f ); B( "glass" ); OB( h, GLASS, a + .05f, b - .05f, d - .004f, d + .004f, F + .1f, F + 2.6f ); }
		B( "black" ); Top( PLAIN, -473.4f, -468.6f, Y0 + .1f, -157.1f, F + .006f );
	}
	// ----- ward tower
	bld = "HT"; const float M = 3.9f; for ( int k = 2; k < 6; k++ )
	{
		float z = lv[k], zt = lv[k + 1], wz = z + .9f, wt = z + 2.8f; bool real = k == 2; string mi = real ? PLASTER : null; var south = new List<(float, float, float, float)>(); var north = south.ToList();
		for ( int i = 0; i < 10; i++ ) { float x = TX0 + M * i; if ( real && i == 4 ) { south.Add( Q( x + .6f, x + 1.8f, z, z + 2.4f ) ); south.Add( Q( x + 2.1f, x + 3.45f, wz, wt ) ); } else south.Add( Q( x + .45f, x + 3.45f, wz, wt ) ); north.Add( Q( x + .45f, x + 3.45f, wz, wt ) ); }
		var west = new[] { Q( -146.5f, -143.7f, wz, wt ), Q( -140.6f, -138.8f, z + .25f, wt ), Q( -135.8f, -133f, wz, wt ) }; Ext( 'S', TY0, TX0, TX1, z, zt, T, PLASTER, mi, "render", "wall", south ); Ext( 'N', TY1, TX0, TX1, z, zt, T, PLASTER, mi, "render", "wall", north ); Ext( 'W', TX0, TY0, TY1, z, zt, T, PLASTER, mi, "render", "wall", west ); Ext( 'E', TX1, TY0, CY0, z, zt, T, PLASTER, mi, "render", "wall" ); Ext( 'E', TX1, CY1, TY1, z, zt, T, PLASTER, mi, "render", "wall" );
		int h = 0; foreach ( var (s, c, l) in new[] { ('S', TY0, south), ('N', TY1, north), ('W', TX0, west.ToList()) } ) foreach ( var (a, b, z0, z1) in l ) { if ( z0 == z ) continue; h++; MWin( s, c, a, b, z0, z1, b - a > 2 ? 2 : 1, "dgrey", null, (h * 7 + k * 5) % 4 is 1 ? 1 : (h * 7 + k * 5) % 11 == 3 ? 2 : 0 ); B( "teal" ); var o = Op( s, a, b, z0, z1 ); if ( !(real && s == 'S') ) OB( Fc( s, c ), METAL, o.a0, o.a1, -.02f, .035f, z0 - .78f, z0 - .1f ); }
		if ( !real )
		{	// shallow furnished-looking rooms behind the glass on the closed wards
			foreach ( var (s, c, d) in new[] { ('S', TY0, 3.4f), ('N', TY1, 3.4f) } )
			{
				var f = Fc( s, c ); var o = Op( s, TX0 + .3f, TX1 - .3f, 0, 0 ); B( "wall" ); FQ( f, PLASTER, V3( o.a0, -d, z ), V3( o.a1, -d, z ), V3( o.a1, -d, z + 3 ), V3( o.a0, -d, z + 3 ) ); B( "floor" ); FQ( f, PLAIN, V3( o.a0, -T, z + .02f ), V3( o.a1, -T, z + .02f ), V3( o.a1, -d, z + .02f ), V3( o.a0, -d, z + .02f ) ); B( "white" ); FQ( f, PLASTER, V3( o.a0, -d, z + 3 ), V3( o.a1, -d, z + 3 ), V3( o.a1, -T, z + 3 ), V3( o.a0, -T, z + 3 ) );
				for ( int i = 0; i <= 5; i++ ) { var w = Op( s, TX0 + 7.8f * i - .06f, TX0 + 7.8f * i + .06f, 0, 0 ); B( "wall" ); if ( i > 0 && i < 5 ) OB( f, PLASTER, w.a0, w.a1, -d, -.3f, z + .02f, z + 3 ); if ( i == 5 ) break; float m = (w.a0 + w.a1) / 2 + (Neg( s ) ? -3.9f : 3.9f); if ( (i * 3 + k) % 4 != 0 ) { B( "emit" ); FQ( f, EMIT, V3( m - .6f, -2.3f, z + 2.99f ), V3( m + .6f, -2.3f, z + 2.99f ), V3( m + .6f, -2f, z + 2.99f ), V3( m - .6f, -2f, z + 2.99f ) ); } if ( (i + k) % 2 == 0 ) Curtain( At( f, m, -1f, 0 ), At( f, m, -3.1f, 0 ), z + .3f, z + 2.4f ); B( "tealmid" ); OB( f, PLAIN, m - 3.8f, m + 3.8f, -d, -d + .03f, z + 1.2f, z + 1.45f ); B( "linen" ); foreach ( float e in new[] { -2f, 1.6f } ) OB( f, PLAIN, m + e - .45f, m + e + .45f, -3.3f, -1.4f, z + .55f, z + .85f ); }
			}
			B( "wall" ); FQ( Fc( 'W', TX0 + 2 ), PLASTER, V3( 144.6f, 0, z ), V3( 147.7f, 0, z ), V3( 147.7f, 0, z + 3 ), V3( 144.6f, 0, z + 3 ) ); FQ( Fc( 'W', TX0 + 3 ), PLASTER, V3( 133.4f, 0, z ), V3( 144.6f, 0, z ), V3( 144.6f, 0, z + 3 ), V3( 133.4f, 0, z + 3 ) ); B( "white" ); Under( PLASTER, TX0 + .3f, TX0 + 3, -144.6f, -133.4f, z + 3 ); B( "floor" ); Top( PLAIN, TX0 + .3f, TX0 + 3, -144.6f, -133.4f, z + .02f );
		}
	}
	B( "render" ); foreach ( var (s, c) in new[] { ('S', TY0), ('N', TY1) } ) { var f = Fc( s, c ); for ( int i = 0; i <= 10; i++ ) { float x = TX0 + M * i; if ( i == 0 ) x += .12f; if ( i == 10 ) x -= .12f; var o = Op( s, x - .11f, x + .11f, 0, 0 ); B( i % 2 == 0 ? "white" : "dgrey" ); OB( f, PLAIN, o.a0, o.a1, 0, i % 2 == 0 ? .42f : .24f, L3 + (s == 'S' && i is 4 or 5 ? 2.95f : .02f), R + (i % 2 == 0 ? 1.05f : .2f) ); } }
	var tow = new Vector2[] { new( TX1, TY1 ), new( TX0, TY1 ), new( TX0, TY0 ), new( TX1, TY0 ) }; B( "white" ); for ( int k = 3; k <= 6; k++ ) Sweep( PLAIN, new Vector2[] { new( 0, lv[k] - .28f ), new( .16f, lv[k] - .28f ), new( .16f, lv[k] - .02f ), new( 0, lv[k] + .02f ) }, tow );
	Ext( 'S', TY0, TX0, TX1, R, R + .9f, T, PLASTER, PLASTER, "render", "render" ); Ext( 'N', TY1, TX0, TX1, R, R + .9f, T, PLASTER, PLASTER, "render", "render" ); Ext( 'W', TX0, TY0, TY1, R, R + .9f, T, PLASTER, PLASTER, "render", "render" ); Ext( 'E', TX1, TY0, CY0, R, R + .9f, T, PLASTER, PLASTER, "render", "render" ); Ext( 'E', TX1, CY1, TY1, R, R + .9f, T, PLASTER, PLASTER, "render", "render" ); Coping( tow, R + .9f, "alu", METAL, T, .05f );
	B( "base" ); Top( BITUMEN, TX0 + .3f, TX1 + .1f, TY0 + .3f, TY1 - .3f, R );
	// ----- core tower: stairs, lifts, glazed slot to Capitol Avenue
	bld = "HC"; float cz = 52.0f; var slot = lv.Skip( 1 ).Select( ( q, i ) => Q( -138f, -135.7f, i == 0 ? F + 1f : lv[i] + .5f, q - .1f + (i == 5 ? 0 : 0) ) ).ToArray(); slot[^1] = Q( -138f, -135.7f, lv[5] + .5f, 70.6f );
	Ext( 'E', XE, CY0, CY1, 42.7f, CT, T, METAL, PLASTER, "teal", "wall", slot ); foreach ( var (a, b, z0, z1) in slot ) MWin( 'E', XE, a, b, z0, z1, 2, "alu", null, 0, .1f, (z1 - z0) / 2, false );
	Ext( 'S', CY0, TX1, XE, 42.7f, cz, T, PLASTER, PLASTER, "wall", "wall" ); Ext( 'S', CY0, TX1, XE, cz, CT, T, METAL, PLASTER, "teal", "wall" ); Ext( 'N', CY1, TX1, XE, 42.7f, cz, T, PLASTER, PLASTER, "wall", "wall" ); Ext( 'N', CY1, TX1, XE, cz, CT, T, METAL, PLASTER, "teal", "wall" );
	foreach ( var (s, c, a, b) in new[] { ('S', CY0, TX1, XE), ('N', CY1, TX1, XE), ('E', XE, CY0, CY1), ('W', TX1, CY0, CY1) } ) { B( "dgrey" ); var f = Fc( s, c ); for ( float z = s == 'E' ? 45.1f : s == 'W' ? 70.1f : 53.4f; z < CT - .3f; z += 1.9f ) { var o = Op( s, a, s == 'E' ? -138.1f : b, 0, 0 ); OB( f, METAL, o.a0, o.a1, 0, .012f, z, z + .03f ); } for ( float w = a + 1.5f; w < b - .5f; w += 1.5f ) { if ( s == 'E' && w > -138.2f ) break; var o = Op( s, w - .012f, w + .012f, 0, 0 ); OB( f, METAL, o.a0, o.a1, 0, .012f, s == 'E' ? F : s == 'W' ? R + 2.6f : 53.1f, CT ); } }
	Coping( new Vector2[] { new( TX1, CY0 ), new( XE, CY0 ), new( XE, CY1 ), new( TX1, CY1 ) }, CT, "alu", METAL, T, .07f, true ); B( "base" ); Top( BITUMEN, TX1 + .1f, XE - .1f, CY0 + .1f, CY1 - .1f, CT - .3f ); B( "white" ); Under( SMOOTH, TX1 + .1f, XE - .1f, CY0 + .1f, CY1 - .1f, CT - .5f );
	const float xs0 = -445.9f, xs1 = -442.05f, ys = -141.4f, yn = -135.35f; string[] ln = { "G", "1", "2", "3", "4", "5", "R" };
	for ( int k = 0; k < 7; k++ )
	{
		float z = lv[k], zt = k < 6 ? lv[k + 1] - .02f : CT - .5f; bool open = k < 3 || k == 6; if ( k > 0 ) { B( "conc" ); Under( SMOOTH, -446.1f, xs1 + .1f, CY0 + .3f, ys, z - .25f ); FQ( Fc( 'N', ys ), CONCR, V3( -xs1, 0, z - .25f ), V3( 446.1f, 0, z - .25f ), V3( 446.1f, 0, z ), V3( -xs1, 0, z ) ); }
		B( "floor" ); Top( CONCR, -446.1f, xs1 + .1f, CY0 + .3f, ys, z ); if ( k == 0 ) Top( CONCR, -446.1f, xs1 + .1f, ys, yn + .1f, z ); if ( k < 6 ) Stair( xs0, xs1, ys, yn, z, lv[k + 1], 1.72f );
		Part( false, -446, CY0 + .3f, CY1 - .3f, z, zt, "wall", "wall", open ? new[] { Do( -142.6f, 1.1f, 92, 1 ) } : null ); Text( ln[k], V3( -445.885f, -141.2f, z + 1.9f ), V3( 1, 0, 0 ), .5f, new Color( .05f, .24f, .27f ) );
		if ( !open ) { var f = Fc( 'E', -445.9f ); B( "dgrey" ); OB( f, PLAIN, -143.25f, -141.95f, 0, .03f, z, z + 2.35f ); B( "tealmid" ); OB( f, PLAIN, -143.15f, -142.05f, .03f, .045f, z + .01f, z + 2.35f ); B( "steel" ); OB( f, METAL, -143.05f, -142.95f, .045f, .09f, z + .95f, z + 1.25f ); Text( "WARD CLOSED", V3( -445.84f, -142.6f, z + 1.7f ), V3( 1, 0, 0 ), .07f, pale ); Text( "STAFF ONLY", V3( -445.84f, -142.6f, z + 1.55f ), V3( 1, 0, 0 ), .07f, pale ); continue; }
		float ce = k == 0 ? C : k == 6 ? R + 2.9f : z + 3.1f; B( "floor" ); Top( WHITETILE, -451.1f, -446.1f, CY0 + .3f, -137.8f, z + .001f ); B( "base" ); Under( CEIL, -450.9f, -446.1f, CY0 + .3f, -137.8f, ce ); Trof( -448.6f, -140.8f, ce );
		Part( true, -137.8f, -450.9f, -446.1f, z, zt, "sage", "wall" ); var lf = Fc( 'S', -137.9f ); if ( k < 6 ) { Lift( lf, -449.6f, z, ln[k] ); Lift( lf, -447.4f, z, ln[k] ); }
		if ( k == 6 ) { Wall( Fc( 'E', -450.8f ), CY0, CY1, R, CT, .2f, PLASTER, METAL, "wall", "teal", new[] { (-141.55f, -140.35f, R, R + 2.3f) } ); Leaves( Fc( 'E', -450.8f ), -140.95f, -.1f, R, 1.1f, 2.35f, 95, 1 ); B( "black" ); Rail( V3( xs0, ys + .04f, R ), V3( xs0 + 1.76f, ys + .04f, R ) ); }
		else Part( false, -450.9f, CY0 + (k == 0 ? 0 : .3f), CY1 - (k == 0 ? 0 : .3f), z, zt, "wall", "wall", new[] { k == 0 ? Do( -139.9f, 2.6f, 0, 9 ) : Do( -139.9f, 1.8f, 95, 1 ) }, null );
	}
	for ( int k = 3; k < 6; k++ ) { B( "wall" ); } Put( EXT, V3( -450.68f, -141.5f, F + .8f ), 0, root );
	string[] dir = { "WARDS 3 - 5          LEVELS 3 - 5", "HAWTHORN WARD    LEVEL 2", "SURGICAL WING       LEVEL 1", "EMERGENCY               G" }; var df = Fc( 'E', -450.8f ); B( "teal" ); OB( df, PLAIN, -143.5f, -141.7f, 0, .03f, F + 1.2f, F + 2.2f ); for ( int i = 0; i < 4; i++ ) Text( dir[i], At( df, -142.6f, .036f, F + 2.0f - i * .21f ), df.n, .06f, pale );
	// signs on the core
	foreach ( var (s, c, a) in new[] { ('S', CY0, -446.3f), ('E', XE, -141f), ('W', TX1, -142.2f) } ) { if ( s == 'W' ) continue; var f = Fc( s, c ); B( "emit" ); OB( f, EMIT, a - .45f, a + .45f, .06f, .1f, 67.9f, 70.6f ); OB( f, EMIT, a - 1.35f, a - .45f, .06f, .1f, 68.8f, 69.7f ); OB( f, EMIT, a + .45f, a + 1.35f, .06f, .1f, 68.8f, 69.7f ); B( "dgrey" ); OB( f, METAL, a - .5f, a + .5f, 0, .06f, 67.85f, 70.65f ); OB( f, METAL, a - 1.4f, a + 1.4f, 0, .06f, 68.75f, 69.75f ); Text( "IRONVALE", At( f, a, .04f, 66.7f ), f.n, .62f, pale ); Text( "GENERAL", At( f, a, .04f, 65.75f ), f.n, .62f, pale ); }
	cancellationToken.ThrowIfCancellationRequested();

	// ----- floors, ceilings, slabs
	bld = "HG"; (float a, float b, float c, float d)[] rects = { (X0 + .3f, -481, Y0 + .3f, Y1 - .3f), (-481, -461, -149, Y1 - .3f), (-461, -451, Y0 + .3f, Y1 - .3f), (-451, X1 - .3f, Y0 + .3f, CY0 + .1f), (-451, X1 - .3f, CY1 - .1f, Y1 - .3f) };
	B( "floor" ); Top( WHITETILE, -481, -461, Y0 + .02f, -141.5f, F ); Top( WHITETILE, X0 + .02f, -451, -141.5f, -138.3f, F ); Top( WHITETILE, -461, X1 + .3f, -150, -147.6f, F ); B( "white" ); Top( WHITETILE, X0 + .3f, -481, -147.5f, -141.5f, F ); B( "base" ); Top( CHECK, X0 + .3f, -481, Y0 + .3f, -147.5f, F ); B( "floor" ); Top( WHITETILE, -461, X1 + .3f, Y0 + .3f, -150, F ); Top( WHITETILE, -461, X1 + .3f, -147.6f, -141.5f, F ); Top( WHITETILE, X0 + .3f, X1 - .3f, -138.3f, Y1 - .02f, F );
	B( "base" ); foreach ( var (a, b, c, d) in rects ) Under( CEIL, a, b, c, d, C ); bld = "H2"; B( "conc" ); foreach ( var (a, b, c, d) in rects ) Top( CONCR, a, b, c, d, L2 ); B( "white" ); foreach ( var (a, b, c, d) in rects.Append( (-481.4f, -460.6f, Y0 + .3f, -149f) ) ) Under( SMOOTH, a, b, c, d, C2 );
	B( "white" ); FQ( Fc( 'S', -149 ), PLASTER, V3( -481, 0, C ), V3( -461, 0, C ), V3( -461, 0, L2 + .12f ), V3( -481, 0, L2 + .12f ) ); FQ( Fc( 'E', -481 ), PLASTER, V3( Y0 + .3f, 0, C ), V3( -149, 0, C ), V3( -149, 0, L2 + .12f ), V3( Y0 + .3f, 0, L2 + .12f ) ); FQ( Fc( 'W', -461 ), PLASTER, V3( 149, 0, C ), V3( 159.7f, 0, C ), V3( 159.7f, 0, L2 + .12f ), V3( 149, 0, L2 + .12f ) );
	foreach ( var (s, c, a, b) in new[] { ('S', -149f, -481.1f, -460.9f), ('E', -481f, Y0 + .35f, -149f), ('W', -461f, Y0 + .35f, -149f) } ) { var f = Fc( s, c ); var o = Op( s, a, b, 0, 0 ); B( "white" ); OB( f, PLASTER, o.a0, o.a1, -.12f, .001f, L2, L2 + .12f ); B( "steel" ); OB( f, METAL, o.a0, o.a1, -.09f, -.03f, L2 + 1.08f, L2 + 1.13f ); for ( float w = o.a0 + .05f; w < o.a1; w += 1.68f ) OB( f, METAL, w - .02f, w + .02f, -.08f, -.04f, L2 + .12f, L2 + 1.08f ); B( "glass" ); OB( f, GLASS, o.a0, o.a1, -.065f, -.055f, L2 + .15f, L2 + 1.06f ); }
	// surgical wing on level 1: open shell
	foreach ( float x in new[] { -490f, -482.2f, -474.4f, -466.6f, -458.8f } ) foreach ( float y in new[] { -148.4f, -130.4f } ) { if ( x == -458.8f && y < -140 ) continue; var f = Fr( x, y, 0, -1 ); B( "wall" ); OB( f, PLASTER, -.22f, .22f, -.22f, .22f, L2, C2 ); B( "yellow" ); OB( f, PLAIN, -.225f, .225f, -.225f, .225f, L2 + .05f, L2 + .35f ); }
	for ( float x = -488; x < -452; x += 7.6f ) foreach ( float y in new[] { -143.5f, -139f, -134.5f, -129f } ) Trof( x, y, C2 ); foreach ( float y in new[] { -157f, -152.5f } ) { Trof( -487.5f, y, C2 ); Trof( -455, y, C2 ); Trof( -447, y, C2 ); } Trof( -447, -130.5f, C2 );
	B( "pipe" ); Tube( METAL, V3( -493, -146f, 51.2f ), V3( -452, -146f, 51.2f ), .06f, -1, 8 ); Tube( METAL, V3( -493, -145.6f, 51.25f ), V3( -452, -145.6f, 51.25f ), .035f, -1, 8 ); B( "alu" ); OB( Fc( 'S', -132.4f ), METAL, -492, -453, -.3f, .3f, 50.95f, 51.35f ); for ( float x = -490; x < -454; x += 4 ) OB( Fc( 'S', -132.4f ), METAL, x, x + .06f, -.33f, .33f, 50.92f, 51.5f );
	var h2 = Fc( 'W', -451 ); B( "white" ); OB( h2, PLAIN, 141.6f, 143.4f, .02f, .04f, L2 + 1.2f, L2 + 2.1f ); Text( "SURGICAL WING", At( h2, 142.5f, .046f, L2 + 1.85f ), h2.n, .11f, ink ); Text( "SHELL SPACE TO LET", At( h2, 142.5f, .046f, L2 + 1.6f ), h2.n, .08f, new Color( .6f, .08f, .05f ) ); Text( "950 SQ M  LEVEL 1", At( h2, 142.5f, .046f, L2 + 1.4f ), h2.n, .07f, ink ); Put( "consumerunit", V3( -451.02f, -136.5f, L2 + 1.5f ), 180, root ); Put( EXT, V3( -451.14f, -137.4f, L2 + .8f ), 180, root );
	Glow( -483, -138, 50.6f, 19, 2.8f ); Glow( -460, -139, 50.6f, 19, 2.8f );

	// ----- ground floor partitions
	bld = "HG"; float z9 = L2 - .02f; string dd = "sage";
	Part( false, -481, Y0 + .3f, -141.4f, F, z9, "wall", "wall", new[] { Do( -154.5f, 2.6f, 0, 9 ) }, dd, new[] { Q( -152.4f, -149.6f, F + .9f, F + 2.6f ) } ); MWin( 'E', -480.9f, -152.4f, -149.6f, F + .9f, F + 2.6f, 2, "dgrey", null, 0, .05f, 0, false );
	Part( true, -147.5f, X0 + .3f, -481.1f, F, z9, "wall", "wall" ); Part( false, -487.5f, -147.4f, -141.6f, F, z9, "white", "white", null, null, null, WALLTILE ); Part( true, -141.5f, X0 + .3f, -481.1f, F, z9, "white", "wall", new[] { Do( -489.6f, 1.05f, -88, 1 ), Do( -485.4f, 1.05f, -88, 1 ) }, null, null, WALLTILE, PLASTER );
	Part( false, -461, Y0 + .3f, -141.4f, F, z9, "wall", "wall", new[] { Do( -148.8f, 2.0f, 0, 9 ) }, dd, new[] { Q( -158f, -152f, F + 1.05f, F + 2.6f ) } ); Part( true, -150, -460.9f, X1 - .3f, F, z9, "wall", "wall", new[] { Do( -453.2f, 1.1f, -92, 2 ), Do( -448.8f, 1.1f, -92, 1 ) }, dd ); Part( true, -147.6f, -460.9f, X1 - .3f, F, z9, "wall", "wall", new[] { Do( -455, 1.3f, 92, 1 ), Do( -446.6f, 1.1f, 0, 2 ) }, dd );
	Part( true, -141.5f, -461.1f, -450.8f, F, z9, "wall", "wall", null, dd ); Part( false, -451, Y0 + .3f, -150.1f, F, z9, "wall", "wall" ); Part( false, -451, -147.5f, CY0, F, z9, "wall", "wall" );
	Part( true, -138.3f, X0 + .3f, -450.8f, F, z9, "wall", "wall", new[] { Do( -481f, 1.9f, 92, 1 ), Do( -470, 2.2f, 0, 9 ), Do( -456.5f, 2.6f, 0, 9 ) }, dd ); Part( false, -478, -138.2f, Y1 - .3f, F, z9, "wall", "white", null, null, null, PLASTER, WALLTILE );
	Part( true, -134, X0 + .3f, -478.1f, F, z9, "white", "white", new[] { Do( -486, 1.9f, 92, 1 ) }, null, new[] { Q( -492f, -489.4f, F + 1.1f, F + 2.2f ) }, WALLTILE ); MWin( 'S', -134.1f, -492f, -489.4f, F + 1.1f, F + 2.2f, 2, "steel", null, 0, .05f, 0, false ); Part( false, -462, -138.2f, Y1 - .3f, F, z9, "wall", "wall", new[] { Do( -134.5f, 3f, 0, 9 ) }, dd );
	Part( false, -451, CY1, Y1 - .3f, F, z9, "wall", "wall", new[] { Do( -131.4f, 2f, -92, 1 ) }, dd );
	B( "wall" ); foreach ( float y in new[] { X0 } ) { FQ( Fc( 'E', X0 + T + .003f ), WALLTILE, V3( -147.4f, 0, F ), V3( -141.6f, 0, F ), V3( -141.6f, 0, F + 1.95f ), V3( -147.4f, 0, F + 1.95f ) ); FQ( Fc( 'E', X0 + T + .003f ), WALLTILE, V3( -138.2f, 0, F ), V3( Y1 + -.35f, 0, F ), V3( Y1 - .35f, 0, C ), V3( -138.2f, 0, C ) ); FQ( Fc( 'S', Y1 - T - .003f ), WALLTILE, V3( X0 + T, 0, F ), V3( -478.1f, 0, F ), V3( -478.1f, 0, F + 2.65f ), V3( X0 + T, 0, F + 2.65f ) ); }

	// ----- lobby
	foreach ( float x in new[] { -474.4f, -466.6f } ) { B( "whitepipe" ); Tube( PLASTER, V3( x, -148.4f, F ), V3( x, -148.4f, C ), .28f, -1, 20, false ); B( "steel" ); Tube( METAL, V3( x, -148.4f, F ), V3( x, -148.4f, F + .15f ), .29f, -1, 20, false ); }
	Part( true, -143.4f, -475.6f, -465.4f, F, F + 2.75f, "teal", "teal", null, null, null, PLAIN ); B( "alu" ); OB( Fc( 'S', -143.3f ), METAL, -475.65f, -465.35f, -.05f, .25f, F + 2.75f, F + 2.8f ); foreach ( float x in new[] { -475.5f, -465.5f } ) Rod( "steel", V3( x, -143.4f, F + 2.8f ), V3( x, -143.4f, C ), .02f );
	var rf = Fc( 'S', -143.5f ); Text( "RECEPTION", At( rf, -470.5f, .02f, F + 2.35f ), rf.n, .3f, pale ); Text( "IRONVALE GENERAL HOSPITAL", At( rf, -470.5f, .02f, F + 1.85f ), rf.n, .1f, pale );
	var rd = Fc( 'S', -146.9f ); B( "white" ); OB( rd, PLAIN, -474.6f, -466.4f, -.12f, 0, F + .1f, F + 1.08f ); OB( Fc( 'W', -474.6f ), PLAIN, 145.4f, 146.9f, -.12f, 0, F + .1f, F + 1.08f ); OB( Fc( 'E', -466.4f ), PLAIN, -146.9f, -145.4f, -.12f, 0, F + .1f, F + 1.08f ); B( "tealmid" ); OB( rd, PLAIN, -474.4f, -466.6f, 0, .02f, F + .3f, F + .75f ); B( "dgrey" ); OB( rd, PLAIN, -474.5f, -466.5f, -.1f, -.03f, F, F + .1f ); B( "base" ); OB( rd, WOOD, -474.7f, -466.3f, -.32f, .1f, F + 1.08f, F + 1.13f ); OB( rd, WOOD, -474.5f, -466.5f, -.85f, -.12f, F + .72f, F + .76f ); B( "white" ); foreach ( float a in new[] { -473f, -470.5f, -468f } ) OB( rd, PLAIN, a - .2f, a + .2f, -.8f, -.14f, F, F + .72f );
	foreach ( float x in new[] { -472f, -469f } ) { Pc( x, -146.4f, F + .76f, 90 ); Put( OCHAIR, V3( x + .1f, -145.4f, F ), -95 + x % 3 * 12, root ); }
	foreach ( var (x, y, w, n) in new[] { (-479.9f, -156.6f, 0f, 4), (-477.6f, -156.6f, 180f, 4), (-464.2f, -156.6f, 0f, 4), (-479.9f, -147.2f, 0f, 4), (-462.1f, -146f, 180f, 4) } ) Seats( x, y, F, w, n );
	foreach ( var (x, y) in new[] { (-475.6f, -158.6f), (-466.4f, -158.6f), (-479.9f, -150.9f) } ) { B( "dgrey" ); Lathe( PLAIN, V3( x, y, F ), 14, (.24f, 0), (.32f, .55f), (.3f, .55f) ); B( "base" ); Tube( DIRT, V3( x, y, F + .45f ), V3( x, y, F + .5f ), .29f, -1, 14 ); Put( "beech_hedge_40x128", V3( x, y, F + .42f ), 0, root, .2f, null, false ); }
	B( "emit" ); foreach ( var (x, y, l) in new[] { (-478.5f, -154.5f, 1.9f), (-476.2f, -152.2f, 1.5f), (-473.8f, -155.5f, 2.2f), (-471f, -152.8f, 1.7f), (-468.4f, -155.2f, 2.1f), (-465.8f, -152.4f, 1.6f), (-463.4f, -154.9f, 1.9f) } ) { B( "emit" ); Tube( EMIT, V3( x, y, 49.6f - l / 2 ), V3( x, y, 49.6f + l / 2 ), .045f, -1, 10 ); Rod( "dgrey", V3( x, y, 49.6f + l / 2 ), V3( x, y, C2 ), .008f, 6 ); }
	Glow( -471, -154, 48.6f, 15, 2.8f ); Glow( -471, -143.2f, 45f, 14, 1.6f ); foreach ( float x in new[] { -478f, -471f, -464f } ) { Trof( x, -146.2f, C ); } for ( float x = -491; x < -451; x += 4 ) Trof( x, -139.9f, C );
	var hs = Fc( 'S', -149.05f ); foreach ( var (x, lines) in new[] { (-478f, new[] { "< CANTEEN", "< TOILETS" }), (-464f, new[] { "PHARMACY >", "CLINICS >" }), (-471f, new[] { "LIFTS AND STAIRS >", "EMERGENCY  ^" }) } ) { B( "teal" ); OB( hs, PLAIN, x - 1.3f, x + 1.3f, 0, .04f, C + .15f, C + .95f ); for ( int i = 0; i < 2; i++ ) Text( lines[i], At( hs, x, .046f, C + .73f - i * .35f ), hs.n, .16f, pale ); }
	Put( CLOCK, V3( -480.88f, -157.6f, F + 2.6f ), 0, root, .3f );
	foreach ( var (s, c, w, z, wd, st) in new[] { ('E', -480.9f, -157.2f, F + 1.75f, 1.1f, "tealmid"), ('E', -480.9f, -146.4f, F + 1.75f, 1.5f, "sage"), ('W', -461.1f, -144.2f, F + 1.75f, 1.5f, "buff"), ('S', -147.6f, -458.6f, F + 1.75f, 1.4f, "sage"), ('E', -450.9f, -154.6f, F + 1.75f, 1.2f, "tealmid"), ('S', -150.1f, -445.6f, F + 1.75f, 1.0f, "buff"), ('N', -138.2f, -453f, F + 1.75f, 1.5f, "tealmid"), ('N', -138.2f, -476.6f, F + 1.75f, 1.0f, "sage"), ('S', -138.4f, -475.5f, F + 1.75f, 1.4f, "buff"), ('S', -138.4f, -464f, F + 1.75f, 1.4f, "sage"), ('E', TX0 + T, -142.3f, L3 + 1.7f, 1.0f, "sage"), ('W', -474.5f, -144.5f, L3 + 1.7f, 1.5f, "tealmid"), ('W', -474.5f, -134.5f, L3 + 1.7f, 1.5f, "buff"), ('S', -138.5f, -466.2f, L3 + 1.7f, 1.4f, "tealmid"), ('N', -140.9f, -458.8f, L3 + 1.7f, 1.4f, "sage"), ('E', -458.7f, -144.6f, L3 + 1.7f, 1.1f, "buff") } ) Pic( s, c, w, z, wd, .85f, st );
	// ----- pharmacy and clinics
	var pf = Fc( 'W', -461.1f ); B( "base" ); OB( Fc( 'W', -461 ), WOOD, 152f, 158f, -.45f, .35f, F + 1.0f, F + 1.05f ); B( "teal" ); OB( pf, PLAIN, 151.6f, 158.4f, 0, .06f, F + 2.7f, F + 3.25f ); Text( "PHARMACY", At( pf, 155, .066f, F + 2.98f ), pf.n, .3f, pale ); B( "steel" ); foreach ( float a in new[] { 153.95f, 156f } ) OB( Fc( 'W', -461 ), METAL, a, a + .04f, -.02f, .02f, F + 1.05f, F + 2.6f ); B( "glass" ); OB( Fc( 'W', -461 ), GLASS, 153.99f, 156, -.005f, .005f, F + 1.3f, F + 2.6f );
	Pc( -460.5f, -156.8f, F + 1.05f, 0 ); Pc( -460.5f, -153.2f, F + 1.05f, 0 ); var ps = Fc( 'W', -451.1f ); for ( int i = 0; i < 4; i++ ) Shelves( ps, 151f + i * 1.75f, 152.7f + i * 1.75f, F, 6, 11 + i ); for ( int i = 0; i < 2; i++ ) { Shelves( Fc( 'E', -456.2f ), -157.8f + i * 2f, -155.85f + i * 2f, F, 6, 31 + i ); Shelves( Fc( 'W', -456.25f ), 153.85f + i * 2f, 155.8f + i * 2f, F, 6, 41 + i ); } foreach ( float y in new[] { -157f, -153f } ) { Trof( -458.6f, y, C ); Trof( -453.6f, y, C ); } Put( "fridge", V3( -459.9f, -150.8f, F ), -90, root );
	{	// consulting room, imaging, plant store
		Put( MCHAIR, V3( -445.6f, -153.2f, F ), 140, root ); Put( OCHAIR, V3( -443.7f, -151.8f, F ), 200, root ); var f = Fc( 'W', X1 - T ); B( "white" ); OB( f, PLAIN, 151, 152.8f, 0, .75f, F + .7f, F + .74f ); OB( f, PLAIN, 151, 151.4f, .05f, .7f, F, F + .7f ); OB( f, PLAIN, 152.75f, 152.8f, .05f, .7f, F, F + .7f ); Pc( -442.8f, -151.9f, F + .74f, 180 ); Bed( -450.2f, -158.4f, F, 0, false ); Curtain( V3( -450.8f, -157.1f, 0 ), V3( -449, -157.1f, 0 ), F + .4f, F + 2.35f ); Rod( "steel", V3( -450.9f, -157.1f, F + 2.28f ), V3( -447.4f, -157.1f, F + 2.28f ), .015f ); Rod( "steel", V3( -447.4f, -157.1f, F + 2.28f ), V3( -447.4f, -157.1f, C ), .012f );
		Put( SINK, V3( -450.88f, -152.4f, F ), 0, root ); Trolley( -449.8f, -154.6f, F, 90 ); Trof( -446.7f, -155.5f, C ); Trof( -446.7f, -152.2f, C ); Text( "CONSULTING 1", V3( -448.8f, -149.88f, F + 2.5f ), V3( 0, 1, 0 ), .09f, ink ); Text( "IMAGING", V3( -455, -147.72f, F + 2.5f ), V3( 0, -1, 0 ), .1f, ink ); Text( "PLANT", V3( -446.6f, -147.72f, F + 2.5f ), V3( 0, -1, 0 ), .09f, ink ); Glow( -453, -151.5f, 45f, 13, 1.5f );
		// ceiling-hung x-ray set over a couch, with a lead-glass control booth
		var c = Fu( -459.2f, -143.4f, 0 ); B( "white" ); Pad( c, PLAIN, 0, 2.2f, -.35f, .35f, F + .72f, F + .82f ); OB( c, PLAIN, .7f, 1.5f, -.25f, .25f, F, F + .72f ); B( "steel" ); OB( c, METAL, 1f, 1.14f, -.07f, .07f, F + 2.0f, C ); OB( c, METAL, -.6f, 2.9f, -.3f, -.24f, C - .08f, C ); OB( c, METAL, -.6f, 2.9f, .24f, .3f, C - .08f, C ); B( "white" ); OB( c, PLAIN, .85f, 1.3f, -.2f, .2f, F + 1.75f, F + 2.05f ); B( "dgrey" ); OB( c, PLAIN, .95f, 1.2f, -.12f, .12f, F + 1.62f, F + 1.75f );
		Part( false, -453.4f, -144.4f, -141.6f, F, F + 2.2f, "wall", "wall", null, null, new[] { Q( -143.8f, -142.3f, F + 1.1f, F + 2f ) } ); B( "glass" ); OB( Fc( 'E', -453.4f ), GLASS, -143.8f, -142.3f, -.01f, .01f, F + 1.1f, F + 2f ); B( "white" ); OB( Fc( 'S', -141.6f ), PLAIN, -453.2f, -451.2f, 0, .6f, F + .72f, F + .76f ); Pc( -452.3f, -141.95f, F + .76f, -90 ); Put( OCHAIR, V3( -452.3f, -143.1f, F ), 80, root ); Trof( -457.5f, -144.8f, C ); Trof( -452.6f, -145.6f, C );
		Trof( -455, -148.8f, C ); Trof( -447, -148.8f, C ); Put( "electricalindustrialpanel1", V3( -442.36f, -146f, F + 1.5f ), 180, root ); Put( "consumerunit", V3( -442.36f, -145f, F + 1.6f ), 180, root );
	}
	// ----- canteen
	{
		var f = Fc( 'S', -147.6f ); B( "tealmid" ); OB( f, PLAIN, -492.6f, -484.6f, 2.2f, 2.9f, F + .1f, F + .9f ); B( "dgrey" ); OB( f, PLAIN, -492.5f, -484.7f, 2.35f, 2.85f, F, F + .1f ); B( "steel" ); OB( f, METAL, -492.65f, -484.55f, 2.15f, 2.95f, F + .9f, F + .94f ); foreach ( float d in new[] { 3.05f, 3.15f, 3.25f } ) Tube( METAL, At( f, -492.6f, d, F + .86f ), At( f, -484.6f, d, F + .86f ), .015f, -1, 6 ); foreach ( float a in new[] { -491.5f, -489.4f, -487.3f } ) { B( "black" ); OB( f, METAL, a - .8f, a + .8f, 2.3f, 2.75f, F + .941f, F + .945f ); B( "steel" ); foreach ( float s in new[] { -.8f, .78f } ) OB( f, METAL, a + s, a + s + .02f, 2.5f, 2.53f, F + .94f, F + 1.4f ); B( "glass" ); OB( f, GLASS, a - .8f, a + .82f, 2.5f, 2.9f, F + 1.4f, F + 1.408f ); }
		B( "white" ); OB( f, PLAIN, -492.8f, -482.2f, .02f, .6f, F, F + .88f ); B( "steel" ); OB( f, METAL, -492.85f, -482.15f, .01f, .64f, F + .88f, F + .92f ); Put( "microwave", V3( -491.8f, -147.95f, F + .92f ), -90, root ); Put( "old_cooker", V3( -488.4f, -148.7f, F ), -90, root ); B( "alu" ); OB( f, METAL, -489.3f, -487.5f, .01f, .8f, F + 2f, F + 2.35f ); OB( f, METAL, -488.8f, -488f, .01f, .45f, F + 2.35f, C ); B( "teal" ); OB( f, PLAIN, -486.8f, -482.6f, .01f, .05f, F + 1.5f, F + 2.7f ); foreach ( var (s, i) in new[] { ("CANTEEN", 0), ("SOUP AND ROLL  4.25", 1), ("HOT PLATE  7.50", 2), ("COFFEE  2.00", 3) } ) Text( s, At( f, -484.7f, .056f, F + 2.45f - i * .26f ), f.n, i == 0 ? .16f : .1f, pale );
		int t = 0; foreach ( var (x, y) in new[] { (-491.6f, -157.6f), (-487.6f, -157.6f), (-483.6f, -157.6f), (-490f, -153.8f), (-486.2f, -153.8f) } ) { B( "steel" ); Tube( METAL, V3( x, y, F + .02f ), V3( x, y, F + .72f ), .04f, -1, 10 ); Lathe( METAL, V3( x, y, F ), 14, (.32f, 0), (.3f, .025f), (.04f, .04f) ); B( "white" ); Pad( Fr( x, y, 0, -1 ), PLAIN, -.5f, .5f, -.5f, .5f, F + .72f, F + .755f, .012f ); foreach ( int k in t++ % 2 == 0 ? new[] { 0, 90, 180 } : new[] { 45, 180, 270 } ) { var q = Rotation.FromYaw( k ).Forward; Put( MCHAIR, V3( x, y, F ) + q * .72f, k + 180 + (k + t * 13) % 21 - 10, root ); } }
		foreach ( float x in new[] { -491f, -487.5f, -484f } ) foreach ( float y in new[] { -157f, -152.6f } ) Trof( x, y, C ); Glow( -487.5f, -151.5f, 45f, 13, 1.5f ); B( "dgrey" ); foreach ( var (x, y) in new[] { (-482.2f, -148.4f) } ) OB( Fr( x, y, 0, -1 ), PLAIN, -.01f, .01f, -.01f, .01f, F, F + .02f );
	}
	// ----- toilets
	foreach ( var (x0, x1) in new[] { (X0 + T, -487.6f), (-487.4f, -481.1f) } )
	{
		var f = Fc( 'N', -147.4f ); for ( int i = 0; i < 3; i++ ) { float w = 1.25f, xa = x0 + .05f + i * w; B( "tealmid" ); OB( Fc( 'E', xa + w ), PLAIN, -147.4f, -145.8f, -.015f, .015f, F + .15f, F + 2.05f ); OB( Fc( 'N', -145.8f ), PLAIN, -(xa + w), -(xa + w - .22f), -.015f, .015f, F + .15f, F + 2.05f ); OB( Fc( 'N', -145.8f ), PLAIN, -(xa + .15f), -xa, -.015f, .015f, F + .15f, F + 2.05f ); var o = V3( xa + .16f, -145.8f, 0 ); var u = Rotation.FromYaw( -72 - i * 6 ).Forward; OB( (o, u, V3( u.y, -u.x, 0 )), PLAIN, 0, .86f, -.012f, .012f, F + .15f, F + 2.05f ); Put( WC, V3( xa + w / 2, -146.9f, F ), 90, root ); }
		var g = Fc( 'S', -141.6f ); float xm = x1 - 1.6f; for ( int i = 0; i < 2; i++ ) Put( SINK, V3( x1, -145.0f + i * 1.2f, F ), 180, root ); B( "glass" ); OB( Fc( 'W', x1 ), DARKGLASS, 143.2f, 145.6f, .005f, .015f, F + 1.15f, F + 2.0f ); B( "steel" ); OB( Fc( 'W', x1 ), METAL, 143.2f, 145.6f, 0, .006f, F + 1.15f, F + 2.0f ); Put( DRYER, V3( x1, -142.6f, F + 1.2f ), 180, root ); Trof( (x0 + x1) / 2, -143.6f, C );
	}
	Text( "MEN", V3( -489.6f, -141.38f, F + 2.5f ), V3( 0, 1, 0 ), .1f, ink ); Text( "WOMEN", V3( -485.4f, -141.38f, F + 2.5f ), V3( 0, 1, 0 ), .1f, ink ); Leaves( Fc( 'W', X0 ), 139.9f, -.17f, F, 1.1f, 2.35f, 0, 2, "dgrey" ); Put( "fire_exit_light", V3( X0 + .55f, -139.9f, F + 2.55f ), 0, root ); 
	cancellationToken.ThrowIfCancellationRequested();

	// ----- operating theatre and prep
	{
		float cx = -486, cy = -130; var f = Fu( cx - 1.05f, cy, 0 ); B( "steel" ); OB( f, METAL, .75f, 1.35f, -.28f, .28f, F, F + .12f ); OB( f, METAL, .92f, 1.18f, -.13f, .13f, F + .12f, F + .74f ); OB( f, METAL, 0, 2.05f, -.27f, .27f, F + .74f, F + .8f ); B( "black" ); Pad( f, PLAIN, .02f, .5f, -.24f, .24f, F + .8f, F + .9f ); Pad( f, PLAIN, .52f, 1.35f, -.27f, .27f, F + .8f, F + .9f ); Pad( f, PLAIN, 1.37f, 2.05f, -.25f, .25f, F + .8f, F + .9f ); B( "tealmid" ); OB( f, PLAIN, .8f, 2.0f, -.3f, .3f, F + .88f, F + .915f );
		foreach ( var (dx, dy, r) in new[] { (-.6f, .45f, .42f), (.65f, -.4f, .33f) } ) { var h = V3( cx + dx, cy + dy, F + 2.15f ); B( "white" ); Lathe( PLAIN, h, 22, (r, 0), (r, .06f), (r * .55f, .16f), (.05f, .19f) ); B( "emit" ); for ( int i = 0; i < 7; i++ ) { float a = i * MathF.Tau / 6; var p = i == 6 ? h : h + V3( MathF.Cos( a ), MathF.Sin( a ), 0 ) * r * .62f; Tube( EMIT, p - Vector3.Up * .012f, p, r * .22f, -1, 10 ); } B( "steel" ); Tube( METAL, h + Vector3.Up * .19f, h + Vector3.Up * .5f, .03f, -1, 8 ); Tube( METAL, h + Vector3.Up * .5f, V3( cx, cy, F + 2.95f ), .035f, -1, 8 ); } B( "white" ); Tube( PLAIN, V3( cx, cy, F + 2.9f ), V3( cx, cy, C ), .09f, -1, 12 );
		var an = Fr( cx - 2.0f, cy + .9f, 1, 0 ); B( "white" ); OB( an, PLAIN, -.32f, .32f, -.3f, .3f, F + .1f, F + 1.0f ); OB( an, PLAIN, -.28f, .28f, -.3f, .0f, F + 1.0f, F + 1.5f ); B( "steel" ); for ( int i = 0; i < 3; i++ ) OB( an, METAL, -.26f, .26f, .3f, .31f, F + .2f + i * .26f, F + .42f + i * .26f ); B( "black" ); OB( an, PLAIN, -.24f, .24f, .0f, .01f, F + 1.08f, F + 1.42f ); OB( an, PLAIN, -.3f, .3f, -.28f, .28f, F, F + .1f ); Monitor( (an.o, an.u, an.n), 0, -.25f, F + 1.52f ); foreach ( float a in new[] { -.46f, .46f } ) { var gp = At( an, a, -.15f, F ); Cyl( gp.x, gp.y, F ); }
		Trolley( cx + .4f, cy - 1.4f, F, 0 ); Trolley( cx + 1.9f, cy + .6f, F, 90 ); Trolley( cx - 5.5f, -127.2f, F, 0 ); Iv( cx + 1.5f, cy + 1.3f, F ); var nw = Fc( 'S', Y1 - T - .01f ); for ( int i = 0; i < 3; i++ ) Shelves( nw, -484.3f + i * 1.95f, -482.4f + i * 1.95f, F, 5, 61 + i, .4f, 1.9f ); B( "white" ); OB( nw, PLAIN, -491.6f, -488.2f, .0f, .06f, F + 1.2f, F + 2.4f ); B( "screen" ); OB( nw, EMIT, -491.4f, -490f, .06f, .065f, F + 1.35f, F + 2.15f ); OB( nw, EMIT, -489.8f, -488.4f, .06f, .065f, F + 1.35f, F + 2.15f );
		foreach ( float y in new[] { -132.4f, -127.8f } ) foreach ( float x in new[] { -490.5f, -486f, -481.5f } ) Trof( x, y, C ); Glow( cx, cy + .4f, F + 1.95f, 11, 1.6f, new Color( .95f, .98f, 1f ) );
		var s = Fc( 'S', -134.1f ); B( "steel" ); OB( s, METAL, -484.2f, -480.2f, 0, .5f, F + .8f, F + .84f ); OB( s, METAL, -484.2f, -480.2f, .46f, .5f, F + .84f, F + .98f ); OB( s, METAL, -484.2f, -480.2f, 0, .02f, F + .84f, F + 1.3f ); OB( s, METAL, -484.2f, -484.16f, 0, .5f, F + .84f, F + 1.2f ); OB( s, METAL, -480.24f, -480.2f, 0, .5f, F + .84f, F + 1.2f ); foreach ( float a in new[] { -483.5f, -482.2f, -480.9f } ) { Tube( METAL, At( s, a, .02f, F + 1.18f ), At( s, a, .24f, F + 1.22f ), .014f, -1, 6 ); Put( SOAP, At( s, a + .4f, 0, F + 1.5f ), -90, root ); }
		Put( LOCKC, V3( -493.38f, -137.4f, F ), 0, root ); Put( LOCKC, V3( -493.38f, -135.8f, F ), 0, root ); Seats( -490.6f, -137.7f, F, 90, 4 ); foreach ( float x in new[] { -490f, -484f, -479.8f } ) Trof( x, -136.1f, C ); Text( "THEATRE 1", V3( -486, -134.12f, F + 2.55f ), V3( 0, -1, 0 ), .14f, ink ); Text( "SURGERY  STAFF ONLY", V3( -481, -138.42f, F + 2.55f ), V3( 0, -1, 0 ), .11f, ink );
	}
	// ----- emergency department
	{
		var nw = Fc( 'S', Y1 - T ); int i = 0; foreach ( float x in new[] { -476.4f, -473.2f, -470f, -466.8f, -463.6f } )
		{
			HeadWall( nw, x, 0, F ); if ( i != 3 ) Bed( x, Y1 - T - .15f, F, -90, i % 2 == 0 ); if ( i % 2 == 0 ) Iv( x - .8f, -127.2f, F ); else Put( MCHAIR, V3( x - .95f, -127.4f, F ), -60, root ); Text( $"{i + 1}", At( nw, x - .8f, .01f, F + 1.9f ), nw.n, .22f, new Color( .05f, .24f, .27f ) );
			if ( i < 4 ) { Rod( "steel", V3( x + 1.6f, Y1 - T, F + 2.35f ), V3( x + 1.6f, -130f, F + 2.35f ), .014f ); Curtain( V3( x + 1.6f, Y1 - T - .1f, 0 ), V3( x + 1.6f, i % 2 == 0 ? -129.8f : -128f, 0 ), F + .35f, F + 2.33f ); } if ( i is 0 or 3 ) Curtain( V3( x - 1.5f, -130f, 0 ), V3( x - (i == 0 ? .5f : .9f), -130f, 0 ), F + .35f, F + 2.33f ); i++;
		}
		Rod( "steel", V3( -477.9f, -130, F + 2.35f ), V3( -462.1f, -130, F + 2.35f ), .014f ); foreach ( float x in new[] { -474.8f, -471.6f, -468.4f, -465.2f } ) Rod( "steel", V3( x, -130, F + 2.35f ), V3( x, -130, C ), .01f );
		var d = Fc( 'S', -134f ); B( "white" ); OB( d, PLAIN, -473.6f, -467.4f, -.1f, 0, F + .1f, F + 1.05f ); OB( Fc( 'N', -132.2f ), PLAIN, 467.4f, 473.6f, -.1f, 0, F + .1f, F + 1.05f ); OB( Fc( 'W', -473.6f ), PLAIN, 132.2f, 134f, -.1f, 0, F + .1f, F + 1.05f ); B( "tealmid" ); OB( d, PLAIN, -473.5f, -467.5f, 0, .015f, F + .35f, F + .7f ); OB( Fc( 'N', -132.2f ), PLAIN, 467.5f, 473.5f, 0, .015f, F + .35f, F + .7f ); B( "base" ); OB( d, WOOD, -473.7f, -467.3f, -.35f, .08f, F + 1.05f, F + 1.1f ); OB( Fc( 'N', -132.2f ), WOOD, 467.3f, 473.7f, -.35f, .08f, F + 1.05f, F + 1.1f ); OB( d, WOOD, -473.4f, -467.6f, -.65f, -.1f, F + .72f, F + .75f );
		foreach ( float x in new[] { -472f, -469.4f } ) { Pc( x, -133.55f, F + .75f, 90 ); Put( OCHAIR, V3( x, -132.75f, F ), -80, root ); } var sw = Fc( 'N', -138.2f ); for ( int k = 0; k < 3; k++ ) Shelves( sw, 471.9f + k * 1.95f, 473.8f + k * 1.95f, F, 5, 71 + k, .4f, 1.9f ); Trolley( -467.2f, -137.6f, F, 0 ); Trolley( -465.6f, -137.6f, F, 0 ); Put( SINK, V3( -462.1f, -137.3f, F ), 180, root ); Put( SOAP, V3( -462.1f, -137.7f, F + 1.4f ), 180, root );
		foreach ( float x in new[] { -475f, -470f, -465f } ) foreach ( float y in new[] { -136.2f, -132f, -128.2f } ) Trof( x, y, C ); Glow( -470, -132, 45f, 13, 1.6f );
		// arrival lobby and triage
		var f = Fc( 'N', Y1 ); B( "dgrey" ); foreach ( float a in new[] { 453.3f, 455.1f, 457.86f, 459.66f } ) OB( f, METAL, a, a + .06f, -.24f, -.08f, F, F + 3.3f ); OB( f, METAL, 453.3f, 459.7f, -.24f, -.08f, F + 2.55f, F + 2.65f ); OB( f, METAL, 453.3f, 459.7f, -.24f, -.08f, F + 3.24f, F + 3.3f ); B( "glass" ); OB( f, GLASS, 453.36f, 459.66f, -.165f, -.155f, F + 2.65f, F + 3.24f ); OB( f, GLASS, 453.36f, 455.1f, -.165f, -.155f, F, F + 2.55f ); OB( f, GLASS, 457.9f, 459.66f, -.165f, -.155f, F, F + 2.55f ); B( "alu" ); foreach ( var (a, b) in new[] { (453.6f, 455.05f), (457.95f, 459.4f) } ) { OB( f, METAL, a, a + .05f, -.29f, -.25f, F + .01f, F + 2.5f ); OB( f, METAL, b - .05f, b, -.29f, -.25f, F + .01f, F + 2.5f ); OB( f, METAL, a, b, -.29f, -.25f, F + .9f, F + 1.0f ); }
		Seats( -461.3f, -129.2f, F, 0, 4 ); Seats( -452.0f, -128.0f, F, 180, 3 ); Seats( -452.0f, -136.4f, F, 180, 3 ); var td = Fc( 'E', -459.2f ); B( "teal" ); OB( td, PLAIN, -137.9f, -136.6f, -2f, 0, F, F + 1.05f ); B( "base" ); OB( td, WOOD, -137.95f, -136.55f, -2.05f, .05f, F + 1.05f, F + 1.1f ); Pc( -460.4f, -137.3f, F + 1.1f, -90 ); Text( "TRIAGE", V3( -460.4f, -136.58f, F + .7f ), V3( 0, 1, 0 ), .2f, pale ); foreach ( float y in new[] { -135.5f, -130.5f } ) foreach ( float x in new[] { -458.5f, -454.5f } ) Trof( x, y, C ); Text( "EMERGENCY  TREATMENT", V3( -461.88f, -134.5f, F + 2.95f ), V3( 1, 0, 0 ), .16f, ink ); Text( "LIFTS  WARDS  MAIN ENTRANCE", V3( -456.5f, -138.18f, F + 2.95f ), V3( 0, 1, 0 ), .13f, ink ); Text( "RESUSCITATION", V3( -451.12f, -131.4f, F + 2.55f ), V3( -1, 0, 0 ), .12f, ink ); B( "bpaint" ); Top( PLAIN, -457.6f, -457.45f, -138.2f, -126.4f, F + .015f );
		// resuscitation room
		var rw = Fc( 'S', CY1 - 0 ); var ew = Fc( 'W', X1 - T ); HeadWall( ew, 131f, 0, F ); Bed( X1 - T - .15f, -131f, F, 180 ); Iv( -443.4f, -129.6f, F ); Trolley( -446, -127.1f, F, 0 ); Trolley( -444.2f, -127.1f, F, 0 ); var rn = Fc( 'N', CY1 ); for ( int k = 0; k < 3; k++ ) Shelves( rn, 444f + k * 1.95f, 445.9f + k * 1.95f, F, 5, 81 + k, .4f, 1.9f ); foreach ( float y in new[] { -133f, -129f } ) Trof( -446.5f, y, C ); foreach ( float y in new[] { -134.6f, -134.25f } ) Cyl( -443f, y, F ); Glow( -452.7f, -131.5f, 45f, 12, 1.5f ); { var h = V3( -444.4f, -131, F + 2.4f ); B( "white" ); Lathe( PLAIN, h, 18, (.36f, 0), (.36f, .06f), (.05f, .17f) ); B( "emit" ); Tube( EMIT, h - Vector3.Up * .012f, h, .28f, -1, 16 ); Rod( "steel", h + Vector3.Up * .17f, h.WithZ( C ), .03f, 8 ); }
	}
	cancellationToken.ThrowIfCancellationRequested();

	// ----- Hawthorn Ward, level 2
	bld = "H3";
	{
		const float z = L3, ce = 55f; float zt = lv[3] - .02f; B( "floor" ); Top( WHITETILE, TX0 + .3f, TX1 + .05f, TY0 + .02f, TY1 - .3f, z ); B( "base" ); Under( CEIL, TX0 + .3f, TX1 + .05f, TY0 + .3f, TY1 - .3f, ce );
		Part( true, -141, TX0 + .3f, -474.4f, z, zt, "wall", "wall", new[] { Do( -481f, 2.4f, 0, 9 ) }, dd, new[] { Q( -488.8f, -483.4f, z + 1.05f, z + 2.5f ) } ); B( "steel" ); foreach ( float x in new[] { -488.8f, -486.1f, -483.44f } ) OB( Fc( 'S', -141 ), METAL, x, x + .04f, -.05f, .05f, z + 1.05f, z + 2.5f ); B( "glass" ); OB( Fc( 'S', -141 ), GLASS, -488.8f, -483.4f, -.005f, .005f, z + 1.05f, z + 2.5f );
		Part( true, -141, -466.6f, TX1 + .1f, z, zt, "wall", "wall", new[] { Do( -462.7f, 1.4f, -92, 1 ), Do( -454.9f, 1.4f, -92, 1 ) }, dd ); Part( true, -138.4f, TX0 + .3f, TX1 + .1f, z, zt, "wall", "wall", new[] { Do( -481f, 2.4f, 0, 9 ), Do( -471, 1.1f, 92, 2 ), Do( -458.8f, 1.8f, 92, 1 ) }, dd );
		foreach ( float x in new[] { -474.4f, -466.6f, -458.8f } ) Part( false, x, TY0 + .3f, -141.1f, z, zt, "wall", "wall" ); foreach ( float x in new[] { -474.4f, -466.6f } ) Part( false, x, -138.3f, TY1 - .3f, z, zt, "wall", "wall" );
		var sw = Fc( 'N', TY0 + T ); var nw = Fc( 'S', TY1 - T ); int i = 0; foreach ( float x in new[] { -486.1f, -482.2f, -478.3f } )
		{
			// heads between the windows, on the wall itself
			float hx = x; if ( i != 2 ) Bed( hx, TY0 + T + .15f, z, 90, i != 3 ); HeadWall( sw, -hx, 0, z, false, .42f ); if ( i != 1 ) Bed( hx, TY1 - T - .15f, z, -90 ); HeadWall( nw, hx, 0, z, false, .42f ); Monitor( sw, -hx - .1f, .02f, z + 1.75f ); Monitor( nw, hx - .1f, .02f, z + 1.75f ); if ( i % 2 == 0 ) { Iv( hx - .85f, TY0 + 1.2f, z ); Put( ARMCH, V3( hx + 1.1f, TY1 - 2.4f, z ), -90, root ); } else { Put( MCHAIR, V3( hx - 1f, TY0 + 1.6f, z ), 30, root ); Iv( hx + .85f, TY1 - 1.2f, z ); }
			foreach ( var (y, s) in new[] { (TY0 + T + .35f, 1), (TY1 - T - .35f, -1) } ) { B( "white" ); var c = Fr( hx + .95f, y, 0, -1 ); OB( c, PLAIN, -.22f, .22f, -.22f, .22f, z + .08f, z + .75f ); B( "tealmid" ); OB( c, PLAIN, -.2f, .2f, s > 0 ? -.235f : .22f, s > 0 ? -.22f : .235f, z + .45f, z + .7f ); B( "linen" ); Lathe( PLAIN, V3( hx + .95f, y, z + .75f ), 8, (.035f, 0), (.04f, .12f) ); }
			if ( i < 3 ) foreach ( var (y0, y1) in new[] { (TY0 + T + .05f, TY0 + 3.1f), (TY1 - T - .05f, TY1 - 3.1f) } ) { Rod( "steel", V3( x + 1.95f, y0, z + 2.35f ), V3( x + 1.95f, y1, z + 2.35f ), .014f ); Rod( "steel", V3( x + 1.95f, y1, z + 2.35f ), V3( x + 1.95f, y1, ce ), .01f ); Curtain( V3( x + 1.95f, y0, 0 ), V3( x + 1.95f, i == 1 ? y1 : Mix2( y0, y1, .45f ), 0 ), z + .35f, z + 2.33f ); }
			foreach ( float y in new[] { -145.6f, -142.6f, -136.4f, -132.4f } ) Trof( x, y, ce ); i++;
		}
		float Mix2( float a, float b, float t ) => a + (b - a) * t;
		// nurses' station, open to the corridor, with the terrace door behind
		var d = Fc( 'N', -141.1f ); B( "white" ); OB( d, PLAIN, 467.2f, 472.2f, -.1f, 0, z + .1f, z + 1.05f ); B( "tealmid" ); OB( d, PLAIN, 467.3f, 472.1f, 0, .015f, z + .35f, z + .7f ); B( "base" ); OB( d, WOOD, 467.1f, 472.3f, -.32f, .08f, z + 1.05f, z + 1.1f ); OB( d, WOOD, 467.3f, 472.1f, -.7f, -.1f, z + .72f, z + .75f ); Pc( -470.9f, -141.6f, z + .75f, -90 ); Pc( -468.4f, -141.6f, z + .75f, -90 ); Put( OCHAIR, V3( -470.8f, -142.6f, z ), 80, root ); Put( OCHAIR, V3( -468.2f, -142.8f, z ), 110, root ); Shelves( Fc( 'W', -466.7f ), 143.6f, 145.5f, z, 5, 91 ); Shelves( Fc( 'W', -466.7f ), 145.5f, 147.4f, z, 5, 92 ); Trof( -470.5f, -144.6f, ce ); Text( "NURSES' STATION", At( Fc( 'N', -147.6f ), 468.3f, .02f, z + 2.92f ), V3( 0, 1, 0 ), .001f, ink );
		B( "teal" ); OB( d, PLAIN, 467.2f, 472.2f, -.06f, 0, z + 2.55f, z + 2.95f ); Text( "NURSES' STATION", At( d, 469.7f, .008f, z + 2.75f ), d.n, .18f, pale ); Leaves( Fc( 'S', TY0 ), -473.2f, -.17f, z, 1.1f, 2.35f, -92, 0 ); Text( "ROOF TERRACE", At( Fc( 'N', TY0 + T ), 473.2f, .01f, z + 2.55f ), V3( 0, 1, 0 ), .1f, ink );
		// private rooms
		foreach ( var (x, n) in new[] { (-466.6f, "ROOM 5"), (-458.8f, "ROOM 6") } ) { var w = Fc( 'W', x + (x < -460 ? 7.7f : 7.45f) ); float xw = w.o.x; HeadWall( w, 145f, 0, z ); Bed( xw - .15f, -145f, z, 180 ); Put( ARMCH, V3( x + 1.4f, -146.4f, z ), 40, root ); Put( SINK, V3( x + .1f, -142.6f, z ), 0, root ); Iv( xw - .7f, -143.7f, z ); Trof( x + 3.9f, -145.6f, ce ); Trof( x + 3.9f, -142.6f, ce ); Text( n, V3( x + 3.9f, -140.88f, z + 2.5f ), V3( 0, 1, 0 ), .11f, ink ); }
		// linen store and a cleared bay for players
		for ( int k = 0; k < 3; k++ ) Shelves( Fc( 'E', -474.3f ), -137.4f + k * 2f, -135.5f + k * 2f, z, 5, 101 + k ); for ( int k = 0; k < 3; k++ ) Shelves( Fc( 'W', -466.7f ), 131f + k * 2f, 132.9f + k * 2f, z, 5, 111 + k ); Trolley( -470.5f, -131, z, 0, false ); Trof( -470.5f, -134.4f, ce ); foreach ( float x in new[] { -463f, -458.8f, -454.6f } ) foreach ( float y in new[] { -136f, -132.4f } ) Trof( x, y, ce ); Text( "LINEN", V3( -471, -138.52f, z + 2.5f ), V3( 0, -1, 0 ), .1f, ink ); Text( "WARD BAY C", V3( -458.8f, -138.52f, z + 2.5f ), V3( 0, -1, 0 ), .11f, ink );
		for ( float x = -487; x < -451; x += 4.6f ) Trof( x, -139.7f, ce ); Put( EXT, V3( -474.6f, -138.66f, z + .8f ), -90, root ); Put( "fire_exit_light", V3( -451.3f, -139.9f, z + 2.55f ), 180, root ); Glow( -483, -139.7f, 53.7f, 14, 1.6f ); Glow( -463, -139.7f, 53.7f, 15, 1.6f ); Text( "HAWTHORN WARD", V3( -450.78f, -139.9f, z + 2.6f ), V3( 1, 0, 0 ), .13f, ink );
	}
	Glow( -444, -138.5f, 48.6f, 11, 1.7f ); Glow( -444, -138.5f, 60f, 12, 1.7f );

	// ----- roofs: terrace, plant, helideck
	bld = "HR"; B( "base" ); Top( GRAVEL, X0 + .3f, -481.2f, Y0 + .3f, TY0, L3 - .01f ); Top( GRAVEL, -460.8f, X1 - .3f, Y0 + .3f, CY0, L3 - .01f ); Top( PAVER, -481.2f, -460.8f, Y0 + .3f, TY0 + .02f, L3 - .005f ); Top( BITUMEN, X0 + .3f, TX0 + .02f, TY0, Y1 - .3f, L3 - .01f ); Top( BITUMEN, TX0, X1 - .3f, TY1 - .02f, Y1 - .3f, L3 - .01f ); Top( BITUMEN, TX1 - .02f, X1 - .3f, CY1 - .02f, TY1, L3 - .01f ); Top( BITUMEN, TX1 - .02f, X1 - .3f, TY0 - .02f, CY0 + .02f, L3 - .005f );
	foreach ( float x in new[] { -481.2f, -460.8f } ) { B( "greystone" ); OB( Fc( 'E', x ), STONE, Y0 + .35f, TY0 - .02f, -.2f, .2f, L3 - .05f, L3 + .55f ); B( "base" ); for ( float y = -158.6f; y < -149; y += 3.2f ) Put( "beech_hedge_40x128", V3( x, y, L3 + .45f ), 0, root, .32f, null, false ); }
	foreach ( float x in new[] { -477.5f, -464.5f } ) { Put( BENCH, V3( x, -148.9f, L3 ), -90, root ); } foreach ( float x in new[] { -476f, -466f } ) { var f = Fr( x, -154.4f, 0, -1 ); B( "alu" ); OB( f, METAL, -1.9f, 1.9f, -1.2f, 1.2f, L3 - .02f, L3 + .42f ); B( "glass" ); FQ( f, DARKGLASS, V3( -1.9f, 1.2f, L3 + .43f ), V3( 1.9f, 1.2f, L3 + .43f ), V3( 1.9f, 0, L3 + .85f ), V3( -1.9f, 0, L3 + .85f ) ); FQ( f, DARKGLASS, V3( -1.9f, 0, L3 + .85f ), V3( 1.9f, 0, L3 + .85f ), V3( 1.9f, -1.2f, L3 + .43f ), V3( -1.9f, -1.2f, L3 + .43f ) ); B( "alu" ); FQ( f, METAL, V3( 1.9f, 1.2f, L3 + .42f ), V3( 1.9f, -1.2f, L3 + .42f ), V3( 1.9f, 0, L3 + .85f ) ); FQ( f, METAL, V3( -1.9f, -1.2f, L3 + .42f ), V3( -1.9f, 1.2f, L3 + .42f ), V3( -1.9f, 0, L3 + .85f ) ); for ( float a = -1.9f; a < 2; a += .95f ) foreach ( int s in new[] { -1, 1 } ) Bar( METAL, At( f, a, s * 1.2f, L3 + .44f ), At( f, a, 0, L3 + .87f ), .05f, .04f ); }
	Put( "aircon_unit_large_128x64_a", V3( -487.5f, -153.5f, L3 ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -484f, -153.5f, L3 ), 0, root ); Put( "aircon_unit_large_128x64_a", V3( -454f, -153.5f, L3 ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -447f, -153.5f, L3 ), 90, root ); foreach ( var (n, x, y) in new[] { (1, -491f, -157f), (2, -490.6f, -150f), (4, -458f, -157.4f), (2, -445f, -157.6f), (1, -447f, -131f), (4, -445f, -128f) } ) Put( S + $"industrial/roof_vents/roof_vent_{n}.vmdl", V3( x, y, L3 ), 0, root ); foreach ( var (x, y) in new[] { (-453.4f, -146f), (-453f, -132.3f) } ) Put( S + "industrial/roof_vents/roof_vent_2.vmdl", V3( x, y, R ), 0, root );
	{
		float cx = -475.6f, cy = -139, z = R + 1.15f, r = 8.6f; Vector3 O( float rad, int i, float h ) { float a = (i + .5f) * MathF.PI / 4; return V3( cx + rad * MathF.Cos( a ), cy + rad * MathF.Sin( a ), h ); }
		B( "darkconc" ); Face( CONCR, Enumerable.Range( 0, 8 ).Select( i => O( r, i, z ) ).ToArray() ); Face( CONCR, Enumerable.Range( 0, 8 ).Select( i => O( r, 7 - i, z - .25f ) ).ToArray() ); B( "white" ); for ( int i = 0; i < 8; i++ ) Quad( PLAIN, O( r, i, z - .25f ), O( r, i + 1, z - .25f ), O( r, i + 1, z ), O( r, i, z ) );
		B( "dgrey" ); foreach ( float x in new[] { -6f, 0, 6f } ) foreach ( float y in new[] { -5.5f, 0, 5.5f } ) { if ( MathF.Abs( x ) + MathF.Abs( y ) > 11.4f ) continue; OB( Fr( cx + x, cy + y, 0, -1 ), METAL, -.1f, .1f, -.1f, .1f, R, z - .5f ); } foreach ( float y in new[] { -5.5f, 0, 5.5f } ) IBeam( METAL, V3( cx - 7, cy + y, z - .39f ), V3( cx + 7, cy + y, z - .39f ), Vector3.Up, .28f, .2f );
		void RingBand( float r0, float r1, string st, int n ) { B( st ); for ( int i = 0; i < n; i++ ) { float a = i * MathF.Tau / n, b = (i + 1) * MathF.Tau / n; Vector3 P( float q, float t ) => V3( cx + q * MathF.Cos( t ), cy + q * MathF.Sin( t ), z + .012f ); Quad( PLAIN, P( r0, a ), P( r1, a ), P( r1, b ), P( r0, b ) ); } } RingBand( 6.2f, 6.6f, "ypaint", 48 ); B( "paint" ); for ( int i = 0; i < 8; i++ ) Quad( PLAIN, O( 8.0f, i, z + .012f ), O( 8.3f, i, z + .012f ), O( 8.3f, i + 1, z + .012f ), O( 8.0f, i + 1, z + .012f ) );
		B( "paint" ); foreach ( int s in new[] { -1, 1 } ) Top( PLAIN, cx - 2, cx + 2, cy + s * 1.35f - .3f, cy + s * 1.35f + .3f, z + .014f ); Top( PLAIN, cx - .3f, cx + .3f, cy - 1.05f, cy + 1.05f, z + .014f );
		for ( int i = 0; i < 8; i++ ) { var a = O( r + .02f, i, z - .2f ); var b = O( r + .02f, i + 1, z - .2f ); bool ramp = i == 7; var p = O( r - .25f, i, z ); B( "steel" ); Lathe( METAL, p, 8, (.09f, 0), (.07f, .1f) ); B( "greenlit" ); Lathe( EMIT, p + Vector3.Up * .1f, 8, (.06f, 0), (.03f, .06f) ); if ( ramp ) continue; var o = ((a + b) / 2 - V3( cx, cy, z - .2f )).Normal * 1.1f; B( "dgrey" ); int n = 7; for ( int k = 0; k <= n; k++ ) { var q = Vector3.Lerp( a, b, k / (float)n ); Bar( METAL, q, q + o + Vector3.Up * .15f, .04f, .04f ); } for ( int k = 1; k <= 4; k++ ) Bar( METAL, a + (o + Vector3.Up * .15f) * (k / 4f), b + (o + Vector3.Up * .15f) * (k / 4f), .02f, .02f ); }
		// ramp from the roof lobby door
		float xa = -453.6f, xb = cx + r * MathF.Cos( MathF.PI / 8 ); var rp = Fc( 'S', -140.95f ); B( "conc" ); Prism( rp, CONCR, -1.1f, 1.1f, (xb, R), (xa, R), (xb, z) ); B( "black" ); foreach ( float d in new[] { -1.05f, 1.05f } ) Rail( At( rp, xb + .1f, d, z ), At( rp, xa, d, R + .02f ), 1.0f, .5f, true ); Text( "HELIPAD", V3( -451.03f, -142.6f, R + 1.9f ), V3( -1, 0, 0 ), .25f, pale ); Text( "AUTHORISED STAFF", V3( -451.03f, -142.6f, R + 1.55f ), V3( -1, 0, 0 ), .1f, pale );
		var ws = V3( -443.2f, -136.2f, CT - .3f ); Rod( "whitepipe", ws, ws + Vector3.Up * 4.2f, .04f, 8 ); B( "ypaint" ); Tube( PLAIN, ws + Vector3.Up * 4f, ws + V3( -1.5f, .9f, 3.75f ), .24f, .1f, 12, false ); Tube( PLAIN, ws + V3( -1.5f, .9f, 3.75f ), ws + Vector3.Up * 4f, .098f, .238f, 12, false ); B( "red" ); Lathe( EMIT, ws + Vector3.Up * 4.2f, 8, (.06f, 0), (.03f, .1f) ); Put( "satellite_dish2", V3( -449, -136.6f, CT + .4f ), 200, root ); Put( "aircon_unit_large_64x64_a", V3( -447.5f, -140.5f, CT - .3f ), 0, root );
	}
	cancellationToken.ThrowIfCancellationRequested();

	// ----- canopies
	bld = "HX";
	{
		var f = Fc( 'S', Y0 ); B( "white" ); OB( f, PLAIN, -480f, -462f, .05f, 10.8f, 47.62f, 47.7f ); B( "alu" ); OB( f, METAL, -480.05f, -461.95f, 10.8f, 10.86f, 47.3f, 48.15f ); OB( f, METAL, -480.06f, -480f, .05f, 10.86f, 47.3f, 48.15f ); OB( f, METAL, -462f, -461.94f, .05f, 10.86f, 47.3f, 48.15f ); OB( f, METAL, -480f, -462f, 10.7f, 10.8f, 47.7f, 48.1f ); B( "base" ); OB( f, WOOD, -480f, -462f, .05f, 10.8f, 47.3f, 47.34f ); OB( f, BITUMEN, -480f, -462f, .05f, 10.7f, 47.9f, 47.95f );
		Text( "IRONVALE GENERAL HOSPITAL", At( f, -471, 10.9f, 47.73f ), f.n, .5f, new Color( .04f, .2f, .23f ) ); foreach ( float x in new[] { -478f, -464f } ) foreach ( float d in new[] { 3.0f, 10.2f } ) { B( "whitepipe" ); Tube( METAL, At( f, x, d, F - .1f ), At( f, x, d, 47.3f ), .16f, -1, 18, false ); B( "dgrey" ); Tube( METAL, At( f, x, d, F - .05f ), At( f, x, d, F + .3f ), .175f, -1, 18, false ); }
		B( "emit" ); for ( float x = -477; x < -462; x += 4 ) foreach ( float d in new[] { 2f, 5.5f, 9f } ) OB( f, EMIT, x - .5f, x + .5f, d - .07f, d + .07f, 47.292f, 47.3f ); 
		// ambulance bay
		var n = Fc( 'N', Y1 ); B( "white" ); OB( n, PLAIN, 449.5f, 465.5f, .05f, 9.4f, 47.35f, 47.45f ); B( "firered" ); OB( n, METAL, 449.45f, 465.55f, 9.4f, 9.46f, 47.15f, 48.05f ); OB( n, METAL, 449.44f, 449.5f, .05f, 9.46f, 47.15f, 48.05f ); OB( n, METAL, 465.5f, 465.56f, .05f, 9.46f, 47.15f, 48.05f ); B( "white" ); OB( n, PLAIN, 449.5f, 465.5f, .05f, 9.4f, 47.15f, 47.2f ); B( "base" ); OB( n, BITUMEN, 449.5f, 465.5f, .05f, 9.35f, 47.8f, 47.85f ); Text( "EMERGENCY", At( n, 457.5f, 9.48f, 47.6f ), n.n, .55f, Color.White ); Text( "AMBULANCES ONLY", At( n, 463, .02f, 46.95f ), n.n, .001f, Color.White ); foreach ( float a in new[] { 450.6f, 464.4f } ) { B( "whitepipe" ); Tube( METAL, At( n, a, 8.7f, F - .2f ), At( n, a, 8.7f, 47.15f ), .16f, -1, 18, false ); B( "yellow" ); Tube( PLAIN, At( n, a, 8.7f, F - .2f ), At( n, a, 8.7f, F + 1.1f ), .18f, -1, 18, true ); }
		B( "emit" ); foreach ( float a in new[] { 452.5f, 457.5f, 462.5f } ) foreach ( float d in new[] { 3f, 6.5f } ) OB( n, EMIT, a - .6f, a + .6f, d - .08f, d + .08f, 47.142f, 47.15f ); Glow( -457.5f, -120.5f, 46.2f, 10, 1.4f ); foreach ( float x in new[] { -460.6f, -452.4f } ) Put( BOLL, V3( x, -124f, F ), 0, root );
		// rear and west wall services
		B( "dgrey" ); var w = Fc( 'W', X0 ); OB( w, METAL, 128.5f, 134f, 0, .06f, F + .6f, F + 3.1f ); B( "alu" ); for ( float z = F + .7f; z < F + 3; z += .14f ) OB( w, METAL, 128.6f, 133.9f, .06f, .1f, z, z + .05f ); Put( "electricalindustrialpanel1", V3( X0, -136.6f, F + 1.5f ), 180, root ); Downpipe( w, 127f, 43.1f, 52.4f, "dgrey" ); Downpipe( w, 148.6f, 43.1f, 52.4f, "dgrey" ); Downpipe( n, 493.4f, 43.1f, 52.4f, "dgrey" ); Downpipe( n, 443f, 43.1f, 52.4f, "dgrey" );
	}
}
cancellationToken.ThrowIfCancellationRequested();

// ----- hospital grounds
{
	bld = "HS"; const float g = 43.12f, F = 43.2f; var ink = new Color( .06f, .1f, .12f ); var pale = new Color( .95f, .96f, .95f );
	B( "asphalt" ); Top( ASPH, -520.5f, -439.5f, -206, -163.5f, g ); Top( ASPH, -520.5f, -494, -163.5f, -112, g ); Top( ASPH, -476, -439.5f, -126, -99.5f, g ); Top( ASPH, -441.9f, -439.5f, -163.5f, -126, g );
	Kerb( -503.8f, -439.6f, -163.5f, -159.98f, F, WALK ); Kerb( -441.98f, -439.5f, -159.9f, -126.1f, F, WALK ); Kerb( -494.1f, -441.9f, -126.02f, -123.6f, F, WALK ); Kerb( -496.4f, -493.98f, -159.98f, -126, F, WALK );
	// parking: rows, planted medians, crossing to the door
	const float xa = -511, w = 2.55f; int car = 0; string[] cars = { "vista_car", "vista_pickup", "vista_van", "vista_car", "vista_car" }; var tints = new[] { new Color( .55f, .56f, .58f ), new Color( .35f, .06f, .05f ), new Color( .1f, .16f, .27f ), new Color( .85f, .85f, .83f ), new Color( .12f, .13f, .14f ), new Color( .42f, .4f, .33f ) };
	foreach ( var (y0, y1, face) in new[] { (-175f, -170f, -90f), (-181.5f, -176.5f, 90f), (-193f, -188f, -90f), (-199.5f, -194.5f, 90f) } )
		for ( int i = 0; i <= 24; i++ )
		{
			float x = xa + i * w; bool gap = y1 == -170 && x > -479.5f && x < -462.5f; if ( gap ) continue; Stripe( x - .05f, x + .05f, y0, y1, g + .02f ); if ( i == 24 ) break; bool dis = y1 == -170 && x is > -487.5f and < -479f or > -462.6f and < -454f && y1 == -170;
			if ( dis ) { Stripe( x + .5f, x + w - .5f, y0 + 1.4f, y0 + 3.4f, g + .02f, "bpaint" ); Text( "P", V3( x + w / 2, (y0 + y1) / 2 - .1f, g + .02f ), Vector3.Up, .001f, Color.White ); }
			else if ( (i * 7 + (int)(-y0) * 3) % 13 is 1 or 6 or 9 ) { var c = cars[car % 5]; Put( c, V3( x + w / 2, (y0 + y1) / 2, g ), face + (car % 7 == 0 ? 180 : 0), root, 1, null, true, tints[car % 6] ); var b = new GameObject( true, "Car block" ); b.Parent = root; b.WorldPosition = V3( x + w / 2, (y0 + y1) / 2, g + .75f ) * U; b.WorldRotation = Rotation.FromYaw( face ); b.Tags.Add( "world" ); var bc = b.Components.Create<BoxCollider>(); bc.Scale = V3( 4.7f, 1.8f, 1.4f ) * U; bc.Static = true; car++; }
		}
	foreach ( float y in new[] { -176.5f, -194.5f } ) { Kerb( xa - .1f, xa + 24 * w + .1f, y, y + 1.5f, F, "floor_dirt_a", "base" ); for ( float x = xa + 4; x < -451; x += 11.4f ) if ( MathF.Abs( x + 471 ) > 4 ) Tree( x, y + .75f, F ); for ( float x = xa + 7; x < -452; x += 11.4f ) if ( MathF.Abs( x + 471 ) > 2.5f ) Put( "beech_hedge_40x128", V3( x, y + .75f, F - .05f ), 90, root, .3f, null, false ); }
	Kerb( -479.4f, -462.6f, -175, -170f, F, WALK ); foreach ( float x in new[] { -475f, -467f } ) { Kerb( x - 1.6f, x + 1.6f, -174.2f, -171.9f, F + .35f, DIRT, "base" ); Put( "beech_hedge_40x128", V3( x, -173, F + .3f ), 90, root, .3f, null, false ); } Put( BENCH, V3( -471, -172.6f, F ), 90, root );
	for ( float x = -472.8f; x < -469.3f; x += .9f ) Stripe( x, x + .5f, -169.9f, -163.6f, g + .022f ); B( "ypaint" ); Top( PLAIN, -478, -473.6f, -164f, -163.85f, g + .022f ); Text( "DROP OFF ONLY", V3( -475.6f, -165.2f, g + .02f ), Vector3.Up, .001f, Color.White );
	void Arrow( float x, float y, float yaw ) { var f = Fu( x, y, yaw ); B( "paint" ); FQ( f, PLAIN, V3( -1.2f, .08f, g + .022f ), V3( .3f, .08f, g + .022f ), V3( .3f, -.08f, g + .022f ), V3( -1.2f, -.08f, g + .022f ) ); FQ( f, PLAIN, V3( .3f, .35f, g + .022f ), V3( 1.2f, 0, g + .022f ), V3( .3f, -.35f, g + .022f ) ); }
	foreach ( var (x, y, a) in new[] { (-456f, -165.3f, 180f), (-486f, -165.3f, 180f), (-500f, -184.8f, 0f), (-460f, -184.8f, 0f), (-516f, -176f, -90f), (-444f, -192f, 90f), (-470f, -202.8f, 180f), (-473f, -108f, -90f), (-444f, -108f, 90f) } ) Arrow( x, y, a );
	foreach ( var (x, y, yw) in new[] { (-505f, -175.75f, 90f), (-471f, -193.75f, 90f), (-452.5f, -175.75f, -90f), (-506f, -193.75f, -90f) } ) Put( "street_lamp_short", V3( x, y, F ), yw, root );
	// Foundry Street frontage: lawn edge, hospital sign
	Kerb( -520.4f, -439.6f, -206.2f, -206f, F ); { var f = Fr( -447.5f, -209.6f, .3f, -.954f ); f = (f.o, f.u.Normal, f.n.Normal); B( "greystone" ); OB( f, STONE, -4.2f, 4.2f, -.35f, .35f, 42.8f, 43.75f ); B( "teal" ); OB( f, METAL, -3.9f, 3.9f, -.2f, .2f, 43.75f, 46.0f ); B( "alu" ); OB( f, METAL, -3.95f, 3.95f, -.23f, .23f, 46.0f, 46.08f ); foreach ( int s in new[] { 1, -1 } ) { (Vector3 o, Vector3 u, Vector3 n) h = s > 0 ? f : (f.o, f.u * -1, f.n * -1); Text( "IRONVALE GENERAL HOSPITAL", At( h, .3f, .21f, 45.5f ), h.n, .3f, pale ); Text( "MAIN ENTRANCE AND PARKING", At( h, .3f, .21f, 44.95f ), h.n, .2f, pale ); Text( "EMERGENCY  VIA CANAL STREET", At( h, .3f, .21f, 44.4f ), h.n, .2f, new Color( 1f, .45f, .35f ) ); B( "emit" ); OB( h, EMIT, -3.62f, -3.42f, .2f, .22f, 45.2f, 45.8f ); OB( h, EMIT, -3.82f, -3.22f, .2f, .22f, 45.4f, 45.6f ); } }
	foreach ( var (x, y) in new[] { (-456f, -211f), (-466f, -213.5f), (-476f, -216f), (-487f, -217.5f), (-498f, -220f), (-509f, -223f), (-470f, -209f), (-492f, -210f), (-514f, -211f) } ) Tree( x, y, 43.02f, .64f );
	// ambulance court
	Kerb( -466, -450, -112.5f, -100.2f, F, WALK ); foreach ( float x in new[] { -462.5f, -453.5f } ) { Kerb( x - 1.4f, x + 1.4f, -108f, -104.5f, F + .3f, DIRT, "base" ); Tree( x, -106.2f, F + .25f ); } { var f = Fr( -458, -101.2f, 0, 1 ); B( "firered" ); OB( f, METAL, -2.6f, 2.6f, -.18f, .18f, 43.9f, 45.4f ); B( "dgrey" ); foreach ( float a in new[] { -2.2f, 2.05f } ) OB( f, METAL, a, a + .15f, -.12f, .12f, 43.1f, 43.9f ); foreach ( int s in new[] { 1, -1 } ) { (Vector3 o, Vector3 u, Vector3 n) h = s > 0 ? f : (f.o, f.u * -1, f.n * -1); Text( "EMERGENCY", At( h, 0, .19f, 44.95f ), h.n, .5f, Color.White ); Text( "AMBULANCES ONLY PAST THIS POINT", At( h, 0, .19f, 44.3f ), h.n, .15f, Color.White ); } }
	B( "rpaint" ); foreach ( float x in new[] { -463.8f, -455.4f } ) { for ( int i = 0; i < 2; i++ ) Top( PLAIN, x, x + 7.4f, -122.9f + i * 3.1f, -122.75f + i * 3.1f, g + .022f ); } Stripe( -476f, -475.85f, -126, -100, g + .022f ); foreach ( float y in new[] { -121f, -116f, -111f, -106f } ) Put( BOLL, V3( -476.4f, y, 43.0f ), 0, root );
	// west service yard: oxygen store, generator, bins, staff parking
	Kerb( -519.6f, -511.6f, -132, -121, F + .05f, CONCR, "conc" ); B( "whitepipe" ); foreach ( float y in new[] { -124f, -128.6f } ) { var p = V3( -515.6f, y, F + .05f ); Lathe( PLAIN, p + Vector3.Up * .7f, 20, (.3f, 0), (.95f, .35f), (1.05f, .7f), (1.05f, 4.6f), (.95f, 4.95f), (.3f, 5.3f), (.02f, 5.32f) ); B( "dgrey" ); foreach ( float t in new[] { 45f, 135, 225, 315 } ) { var q = Rotation.FromYaw( t ).Forward * .85f; Bar( METAL, p + q, p + q + Vector3.Up * 1.3f, .1f, .1f ); } B( "whitepipe" ); Text( "OXYGEN", p + V3( 0, 0, 3.6f ) + V3( 1.07f, 0, 0 ), V3( 1, 0, 0 ), .3f, new Color( .05f, .2f, .5f ) ); } B( "pipe" ); Tube( METAL, V3( -514.4f, -126.3f, 43.8f ), V3( -512.4f, -126.3f, 43.8f ), .05f, -1, 8 ); B( "black" ); foreach ( var (a, b) in new[] { (V3( -519.4f, -131.8f, F + .05f ), V3( -511.8f, -131.8f, F + .05f )), (V3( -511.8f, -131.8f, F + .05f ), V3( -511.8f, -127.6f, F + .05f )), (V3( -511.8f, -125.4f, F + .05f ), V3( -511.8f, -121.2f, F + .05f )), (V3( -511.8f, -121.2f, F + .05f ), V3( -519.4f, -121.2f, F + .05f )), (V3( -519.4f, -121.2f, F + .05f ), V3( -519.4f, -131.8f, F + .05f )) } ) Rail( a, b, 2.1f, .16f, true );
	{ var f = Fc( 'W', -497.5f ); Kerb( -501.4f, -497, -137.5f, -129.5f, F, CONCR, "conc" ); B( "sage" ); OB( f, METAL, 130.2f, 136.8f, 0, 2.6f, F, F + 2.5f ); B( "dgrey" ); OB( f, METAL, 130.1f, 136.9f, -.05f, 2.65f, F + 2.5f, F + 2.6f ); for ( int i = 0; i < 4; i++ ) { OB( f, METAL, 130.5f + i * 1.6f, 131.8f + i * 1.6f, 2.6f, 2.62f, F + .3f, F + 2.2f ); B( "alu" ); for ( float z = F + .4f; z < F + 2.1f; z += .15f ) OB( f, METAL, 130.55f + i * 1.6f, 131.75f + i * 1.6f, 2.62f, 2.65f, z, z + .06f ); B( "dgrey" ); } Tube( METAL, V3( -499, -131.5f, F + 2.6f ), V3( -499, -131.5f, F + 3.6f ), .12f, -1, 12 ); Text( "STANDBY GENERATOR", At( f, 133.5f, 2.66f, F + 2.36f ), f.n, .1f, ink ); }
	Put( "metalwheelybin02", V3( -497.6f, -143.8f, g ), 180, root ); Put( "metalwheelybin04", V3( -497.6f, -145.9f, g ), 184, root ); Put( "metalwheelybin02", V3( -497.6f, -148f, g ), 178, root ); for ( int i = 0; i <= 7; i++ ) { Stripe( -520.2f, -515.2f, -160.05f + i * 2.55f, -159.95f + i * 2.55f, g + .02f ); if ( i is 1 or 3 or 6 ) { Put( "vista_car", V3( -517.6f, -161.3f + i * 2.55f + 2.55f, g ), i == 3 ? 180 : 0, root, 1, null, true, tints[(i + 2) % 6] ); } }
	 Put( "street_lamp_short", V3( -503, -118f, g ), 180, root );
	// quiet garden on the Canal Street corner
	Kerb( -512, -479, -106.4f, -104.4f, F, PAVER, "base" ); Kerb( -497f, -494.6f, -112.2f, -106.5f, F, PAVER, "base" ); foreach ( float x in new[] { -508f, -499f, -488f } ) Put( BENCH, V3( x, -103.7f, F - .15f ), -90, root ); foreach ( var (x, y) in new[] { (-516f, -108f), (-504f, -101.5f), (-492f, -101.5f), (-481f, -101.5f), (-486f, -110f), (-480.5f, -117f), (-489.5f, -118f), (-504f, -109.3f) } ) Tree( x, y, 43.02f, .62f ); Put( "street_bin", V3( -496f, -103.9f, F - .15f ), -90, root );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= C1R1: Fire Station No. 1, hall x -478..-456, house x -456..-442, y -70..-52 =================
{
	const float F = 43.2f, L2 = 47.3f, R = 50.9f, Y0 = -70, Y1 = -52, T = .35f, DHB = 4.3f; var ink = new Color( .1f, .08f, .06f ); var pale = new Color( .95f, .93f, .86f ); var gold = new Color( .93f, .78f, .42f );
	(float, float, float, float) Q( float a, float b, float c, float d ) => (a, b, c, d); (float c, float w, float open, int kind) Do( float c, float w, float open, int kind ) => (c, w, open, kind);
	float[] bay = { -475.1f, -469.7f, -464.3f, -458.9f }; var dops = bay.Select( x => Q( x - 2.15f, x + 2.15f, F, F + DHB ) ).ToArray();
	bld = "FX"; Ext( 'S', Y0, -478, -456, 42.7f, R + 1f, T, BRICK_A, BRICK_OLD, "base", "cream", dops ); Ext( 'N', Y1, -478, -456, 42.7f, R + 1f, T, BRICK_A, BRICK_OLD, "base", "cream", dops ); var hw = new[] { Q( -68.6f, -65.4f, 48f, 50.1f ), Q( -64.4f, -61.2f, 48f, 50.1f ), Q( -60.2f, -57f, 48f, 50.1f ) }; Ext( 'W', -478, Y0, Y1, 42.7f, R + 1f, T, BRICK_A, BRICK_OLD, "base", "cream", hw.Append( Q( -54.65f, -53.35f, F, F + 2.4f ) ) ); foreach ( var (a, b, z0, z1) in hw ) { MWin( 'W', -478, a, b, z0, z1, 4, "cream", null, 0, .12f, 1.05f ); SillLintel( Fc( 'W', -478 ), -b, -a, z0, z1, "stone", TRIM, .2f, .1f ); }
	var gs = new[] { Q( -454.9f, -451.7f, F + .9f, F + 2.95f ), Q( -449f, -447.7f, F + .9f, F + 2.95f ), Q( -447f, -445.2f, F, F + 2.95f ), Q( -444.5f, -443.2f, F + .9f, F + 2.95f ) }; var us = new[] { -453.9f, -450.9f, -447.9f, -444.3f }.Select( x => Q( x - .75f, x + .75f, 48.2f, 50.1f ) ).ToArray(); var es = new[] { Q( -68.3f, -65.7f, F + .9f, F + 2.95f ), Q( -57.8f, -56.5f, 45.7f, 47.9f ), Q( -63.1f, -61.8f, F + .9f, F + 2.95f ), Q( -63.1f, -61.8f, 48.2f, 50.1f ), Q( -54.6f, -53.4f, F + 1.7f, F + 2.7f ), Q( -68.8f, -67.3f, 48.2f, 50.1f ), Q( -66.5f, -65f, 48.2f, 50.1f ), Q( -54.7f, -53.3f, 48.8f, 50.1f ) }; var ns = new[] { Q( -455.1f, -452.7f, F + 1f, F + 2.95f ), Q( -451.3f, -448.9f, F + 1f, F + 2.95f ), Q( -454.4f, -452.9f, 48.2f, 50.1f ), Q( -451.9f, -450.4f, 48.2f, 50.1f ), Q( -448.4f, -447.2f, 48.8f, 50.1f ) };
	Ext( 'S', Y0, -456, -442, 42.7f, R + 1f, T, BRICK_A, PLASTER, "base", "wall", gs.Concat( us ) ); Ext( 'E', -442, Y0, Y1, 42.7f, R + 1f, T, BRICK_A, PLASTER, "base", "wall", es ); Ext( 'N', Y1, -456, -442, 42.7f, R + 1f, T, BRICK_A, PLASTER, "base", "wall", ns );
	foreach ( var (s, c, l) in new[] { ('S', Y0, gs.Concat( us )), ('E', -442f, es.AsEnumerable()), ('N', Y1, ns.AsEnumerable()) } ) foreach ( var (a, b, z0, z1) in l ) { if ( z0 == F ) continue; bool small = b - a < 1.25f || (z0 > 48.5f); MWin( s, c, a, b, z0, z1, b - a > 2 ? 3 : 2, "cream", small ? FROST : null, 0, .14f, (z1 - z0) * .62f, false ); var o = Op( s, a, b, z0, z1 ); SillLintel( Fc( s, c ), o.a0, o.a1, z0, z1, "stone", TRIM, .24f, .1f, z0 > 48 ); }
	// stone dressings: plinth, bay surrounds, frieze, cornice, stepped centre
	var line = new Vector2[] { new( -478, Y1 ), new( -478, Y0 ), new( -442, Y0 ), new( -442, Y1 ), new( -478, Y1 ) }; B( "stone" ); Sweep( TRIM, new Vector2[] { new( 0, 47.95f ), new( .07f, 47.98f ), new( .07f, 48.08f ), new( 0, 48.12f ) }, new Vector2[] { new( -456, Y0 ), new( -442, Y0 ), new( -442, Y1 ), new( -456, Y1 ) } ); Sweep( TRIM, new Vector2[] { new( 0, R - .15f ), new( .12f, R - .12f ), new( .12f, R + .05f ), new( .34f, R + .12f ), new( .34f, R + .22f ), new( .42f, R + .36f ), new( 0, R + .42f ) }, line ); Coping( line, R + 1f, "stone", TRIM, T );
	var so = Fc( 'S', Y0 ); var no = Fc( 'N', Y1 ); B( "stone" ); foreach ( var f in new[] { so, no } ) { int s = f.u.x > 0 ? 1 : -1; float lo = MathF.Min( s * -478f, s * -456f ), hi = lo + 22; OB( f, TRIM, lo, hi, 0, .06f, F + DHB + .02f, F + DHB + .32f ); foreach ( float x in bay ) { float a = s * x; OB( f, TRIM, a - .2f, a + .2f, .06f, .13f, F + DHB, F + DHB + .42f ); } for ( int i = 0; i < 5; i++ ) { float a = lo + .15f + i * 5.4f - (i == 0 ? .05f : 0), b0 = i == 0 ? lo : lo + .2f + i * 5.4f - .5f, b1 = i == 4 ? hi : i == 0 ? lo + .65f : b0 + 1.0f; OB( f, STONE, b0 + .02f, b1 - .02f, 0, .1f, 42.8f, F + 1.1f ); OB( f, TRIM, b0, b1, 0, .13f, F + 1.1f, F + 1.18f ); } }
	OB( so, TRIM, -477.6f, -456.4f, 0, .05f, 48.55f, 49.75f ); OB( so, TRIM, -477.7f, -456.3f, 0, .1f, 49.75f, 49.85f ); OB( so, TRIM, -477.7f, -456.3f, 0, .1f, 48.45f, 48.55f ); Text( "IRONVALE FIRE DEPARTMENT", At( so, -467, .06f, 49.12f ), so.n, .72f, new Color( .28f, .05f, .03f ), "Georgia" );
	Wall( so, -472.5f, -461.5f, R + 1f, 53.6f, T, BRICK_A, BRICK_A, "base", "base" ); foreach ( float x in new[] { -472.5f, -461.5f } ) { var e = x < -470 ? Fc( 'W', x ) : Fc( 'E', x ); B( "base" ); var o = Op( x < -470 ? 'W' : 'E', Y0, Y0 + T, 0, 0 ); FQ( e, BRICK_A, V3( o.a0, 0, R + 1f ), V3( o.a1, 0, R + 1f ), V3( o.a1, 0, 53.6f ), V3( o.a0, 0, 53.6f ) ); } B( "stone" ); OB( so, TRIM, -472.6f, -461.4f, -T - .06f, .08f, 53.6f, 53.75f ); OB( so, TRIM, -470.4f, -463.6f, 0, .06f, 52.35f, 53.25f ); Text( "STATION  No. 1", At( so, -467, .07f, 52.85f ), so.n, .42f, new Color( .28f, .05f, .03f ), "Georgia" ); Text( "1936", At( so, -467, .07f, 52.42f ), so.n, .2f, ink, "Georgia" );
	for ( int i = 0; i < 4; i++ ) { Text( $"{i + 1}", At( so, bay[i], .135f, F + DHB + .21f ), so.n, .22f, ink, "Georgia" ); LiftDoor( so, bay[i] - 2.15f, bay[i] + 2.15f, F, DHB, i is 1 or 2, "firered" ); LiftDoor( no, -bay[i] - 2.15f, -bay[i] + 2.15f, F, DHB, i is 1 or 2, "firered" ); }
	foreach ( float x in new[] { -472.4f, -467f, -461.6f } ) foreach ( var f in new[] { so, no } ) { float a = f.u.x > 0 ? x : -x; B( "brass" ); Tube( METAL, At( f, a, .05f, 46.55f ), At( f, a, .32f, 46.7f ), .02f, -1, 8 ); Lathe( METAL, At( f, a, .32f, 46.55f ), 12, (.17f, 0), (.06f, .13f), (.03f, .2f) ); B( "red" ); Lathe( EMIT, At( f, a, .32f, 46.45f ), 10, (.04f, 0), (.09f, .05f), (.06f, .11f) ); }
	foreach ( float x in bay ) foreach ( float s in new[] { -2.45f, 2.45f } ) foreach ( float y in new[] { Y0 - .55f, Y1 + .55f } ) { B( "yellow" ); Tube( PLAIN, V3( x + s, y, F - .2f ), V3( x + s, y, F + 1f ), .07f, -1, 12 ); }
	// public door with stone hood
	B( "stone" ); foreach ( float a in new[] { -447.35f, -445.2f } ) OB( so, TRIM, a, a + .35f, 0, .22f, F - .3f, F + 3.0f ); OB( so, TRIM, -447.5f, -444.7f, 0, .5f, F + 3.0f, F + 3.2f ); OB( so, TRIM, -447.4f, -444.8f, 0, .3f, F + 3.2f, F + 3.45f ); B( "dgrey" ); OB( so, PLAIN, -447f, -445.2f, -.24f, -.12f, F + 2.37f, F + 2.45f ); B( "glass" ); OB( so, GLASS, -447f, -445.2f, -.185f, -.175f, F + 2.45f, F + 2.95f ); Leaves( so, -446.1f, -.18f, F, 1.78f, 2.35f, 95, 0, "firered" ); B( "conc" ); OB( so, CONCR, -447.4f, -444.8f, 0, .5f, F - .2f, F - .005f );
	// hose drying tower
	{
		const float a = -482, b = -478, c = -56, H = 60; foreach ( var (s, p, w0, w1, z0) in new[] { ('W', a, c, Y1, 42.7f), ('S', c, a, b, 42.7f), ('N', Y1, a, b, 42.7f), ('E', b, c, Y1, R + .9f) } )
		{
			float m = (w0 + w1) / 2; var ops = new List<(float, float, float, float)> { Q( m - 1.05f, m - .15f, 56.6f, 59f ), Q( m + .15f, m + 1.05f, 56.6f, 59f ) }; if ( s != 'E' ) foreach ( float z in new[] { 46f, 49.5f, 53f } ) ops.Add( Q( m - .3f, m + .3f, z, z + 1.5f ) ); Ext( s, p, w0, w1, z0, H, T, BRICK_A, BRICK_OLD, "base", "cream", ops ); var f = Fc( s, p );
			foreach ( var (q0, q1, z, zt) in ops ) { var o = Op( s, q0, q1, z, zt ); if ( z > 56 ) { B( "cream" ); for ( float h = z + .05f; h < zt - .1f; h += .17f ) FQ( f, PLAIN, V3( o.a0, -.08f, h ), V3( o.a1, -.08f, h ), V3( o.a1, -.24f, h + .16f ), V3( o.a0, -.24f, h + .16f ) ); } else MWin( s, p, q0, q1, z, zt, 1, "cream", FROST, 0, .14f, 0, false ); B( "stone" ); OB( f, TRIM, o.a0 - .08f, o.a1 + .08f, -.1f, .06f, z - .1f, z ); OB( f, TRIM, o.a0 - .08f, o.a1 + .08f, -.02f, .04f, zt, zt + .2f ); }
			B( "base" ); foreach ( var e in new[] { Op( s, w0, w0 + .5f, 0, 0 ), Op( s, w1 - .5f, w1, 0, 0 ) } ) OB( f, BRICK_A, e.a0, e.a1, 0, .1f, MathF.Max( z0, 42.7f ), 59.4f );
		}
		var tp = new Vector2[] { new( a, c ), new( b, c ), new( b, Y1 ), new( a, Y1 ) }; B( "stone" ); Sweep( TRIM, new Vector2[] { new( 0, 56.1f ), new( .14f, 56.13f ), new( .14f, 56.3f ), new( 0, 56.35f ) }, tp, true ); Sweep( TRIM, new Vector2[] { new( 0, 59.3f ), new( .16f, 59.35f ), new( .16f, 59.6f ), new( .4f, 59.75f ), new( .4f, 60f ), new( 0, 60.05f ) }, tp, true ); B( "tealmid" ); var tip = V3( -480, -54, 62.2f ); var e4 = new[] { V3( a - .4f, c - .4f, 60f ), V3( b + .4f, c - .4f, 60f ), V3( b + .4f, Y1 + .4f, 60f ), V3( a - .4f, Y1 + .4f, 60f ) }; for ( int i = 0; i < 4; i++ ) Face( ROOFM, new[] { e4[i], e4[(i + 1) % 4], tip } ); Rod( "darkpipe", tip - Vector3.Up * .1f, tip + Vector3.Up * 2.2f, .035f, 8 ); B( "white" ); Under( PLASTER, a + .3f, b - .3f, c + .3f, Y1 - .3f, 59.7f );
		B( "conc" ); Top( CONCR, a + .3f, b, c + .3f, Y1 - .3f, F ); foreach ( var (x, y) in new[] { (-481f, -54.9f), (-480.6f, -54.6f), (-480.2f, -54.9f), (-481f, -53.2f), (-480.6f, -53.4f), (-480.2f, -53.1f) } ) { B( "hose" ); OB( Fr( x, y, 0, -1 ), PLAIN, -.06f, .06f, -.02f, .02f, F + 1.0f + (x * -7 % 1), 58.4f ); Rod( "brass", V3( x, y, F + .85f + (x * -7 % 1) ), V3( x, y, F + 1.0f + (x * -7 % 1) ), .035f, 8 ); } B( "darkpipe" ); foreach ( float y in new[] { -54.7f, -53.4f } ) Tube( METAL, V3( a + .3f, y, 58.4f ), V3( b - .3f, y, 58.4f ), .04f, -1, 8 ); foreach ( float y in new[] { -54.2f, -53.8f } ) Bar( METAL, V3( a + .5f, y, F ), V3( a + .5f, y, 58.3f ), .04f, .015f ); for ( float z = F + .3f; z < 58.2f; z += .3f ) Tube( METAL, V3( a + .5f, -54.2f, z ), V3( a + .5f, -53.8f, z ), .012f, -1, 5, false );
	}
	// roofs
	B( "base" ); Top( BITUMEN, -477.7f, -442.3f, Y0 + .3f, Y1 - .3f, R ); Put( "aircon_unit_large_64x64_a", V3( -452f, -56f, R ), 0, root ); Put( "aircon_unit_large_64x64_a", V3( -449f, -56f, R ), 0, root ); foreach ( var (n, x, y) in new[] { (1, -472f, -61f), (1, -462f, -61f), (4, -446f, -66f), (2, -453f, -64f) } ) Put( S + $"industrial/roof_vents/roof_vent_{n}.vmdl", V3( x, y, R ), 0, root );
	foreach ( float x in new[] { -472.4f, -461.6f } ) { var f = Fr( x, -61, 0, -1 ); B( "alu" ); OB( f, METAL, -.8f, .8f, -2.5f, 2.5f, R, R + .35f ); B( "glass" ); FQ( f, DARKGLASS, V3( -.8f, 2.5f, R + .36f ), V3( 0, 2.5f, R + .7f ), V3( 0, -2.5f, R + .7f ), V3( -.8f, -2.5f, R + .36f ) ); FQ( f, DARKGLASS, V3( 0, 2.5f, R + .7f ), V3( .8f, 2.5f, R + .36f ), V3( .8f, -2.5f, R + .36f ), V3( 0, -2.5f, R + .7f ) ); B( "alu" ); FQ( f, METAL, V3( -.8f, 2.5f, R + .35f ), V3( .8f, 2.5f, R + .35f ), V3( 0, 2.5f, R + .7f ) ); FQ( f, METAL, V3( .8f, -2.5f, R + .35f ), V3( -.8f, -2.5f, R + .35f ), V3( 0, -2.5f, R + .7f ) ); }

	// ----- appliance hall
	bld = "FI"; B( "conc" ); Top( CONCR, -478.02f, -456, Y0 + .02f, Y1 - .02f, F ); B( "white" ); Under( SMOOTH, -477.7f, -456, Y0 + .3f, Y1 - .3f, R - .3f ); B( "firered" ); foreach ( float x in new[] { -472.4f, -467f, -461.6f } ) IBeam( METAL, V3( x, Y0 + T, R - .58f ), V3( x, Y1 - T, R - .58f ), Vector3.Up, .56f, .24f );
	for ( int i = 0; i < 4; i++ ) { foreach ( float y in new[] { -66f, -61f, -56f } ) { B( "alu" ); var f = Fr( bay[i], y, 1, 0 ); OB( f, PLAIN, -1.2f, 1.2f, -.12f, .12f, R - .75f, R - .68f ); foreach ( float a in new[] { -1f, 1f } ) OB( f, METAL, a - .01f, a + .01f, -.01f, .01f, R - .68f, R - .3f ); B( "emit" ); OB( f, EMIT, -1.15f, 1.15f, -.09f, .09f, R - .765f, R - .75f ); } }
	for ( int i = 0; i < 3; i++ ) { float x = -472.4f + i * 5.4f; Stripe( x - .06f, x + .06f, -69, -53, F + .02f, "ypaint" ); B( "dgrey" ); } foreach ( float x in bay ) { B( "dgrey" ); Top( METAL, x - .15f, x + .15f, -67.5f, -54.5f, F + .006f ); }
	for ( int i = 0; i < 8; i++ ) { float y = -68.9f + i * 1.54f; if ( y > -57.5f ) break; Put( LOCKO, V3( -477.38f, y, F ), 0, root ); for ( int k = 0; k < 4; k++ ) { if ( (i * 3 + k) % 5 == 4 ) continue; float yy = y + k * .38f; B( k % 3 == 1 ? "firered" : "yellow" ); Lathe( PLAIN, V3( -477.36f, yy, F + 1.85f ), 12, (.17f, 0), (.17f, .015f), (.125f, .03f), (.115f, .1f), (.07f, .155f), (.02f, .17f) ); B( "bronze" ); OB( Fr( -477.36f, yy, 1, 0 ), PLAIN, -.13f, .13f, -.08f, .08f, F + .75f, F + 1.45f ); B( "yellow" ); OB( Fr( -477.36f, yy, 1, 0 ), PLAIN, -.132f, .132f, .08f, .084f, F + .9f, F + .96f ); B( "black" ); foreach ( float e in new[] { -.09f, .03f } ) OB( Fr( -477.36f, yy, 1, 0 ), PLAIN, e, e + .07f, -.1f, .12f, F + .12f, F + .4f ); } }
	Put( "toolchest", V3( -456.6f, -57.6f, F ), 180, root ); Put( EXT, V3( -456.25f, -64.4f, F + .8f ), 180, root ); { var rk = Fc( 'W', -456.1f ); B( "steel" ); foreach ( float a in new[] { 58.6f, 59.95f } ) foreach ( float d in new[] { .05f, .5f } ) OB( rk, METAL, a, a + .04f, d, d + .04f, F, F + 1.9f ); for ( int k = 0; k < 3; k++ ) { B( "steel" ); OB( rk, METAL, 58.6f, 59.99f, .05f, .54f, F + .25f + k * .62f, F + .28f + k * .62f ); for ( int j = 0; j < 4; j++ ) { var p = At( rk, 58.8f + j * .33f, .3f, F + .5f + k * .62f ); B( "hose" ); Tube( PLAIN, p - rk.u * .045f, p + rk.u * .045f, .22f, -1, 16 ); B( "brass" ); Tube( METAL, p - rk.u * .05f, p + rk.u * .05f, .05f, -1, 8 ); } } }
	// sliding pole from the bunk room platform
	B( "dgrey" ); OB( Fr( -457.1f, -55.4f, 0, -1 ), METAL, -1f, 1.05f, -1f, 1f, L2 - .2f, L2 ); B( "black" ); Rail( V3( -458.05f, -56.35f, L2 ), V3( -456.1f, -56.35f, L2 ), 1.05f, .14f, true ); Rail( V3( -458.05f, -54.45f, L2 ), V3( -456.1f, -54.45f, L2 ), 1.05f, .14f, true ); Rail( V3( -458.05f, -56.35f, L2 ), V3( -458.05f, -55.85f, L2 ), 1.05f, .14f, true ); Rail( V3( -458.05f, -54.95f, L2 ), V3( -458.05f, -54.45f, L2 ), 1.05f, .14f, true ); foreach ( float y in new[] { -56.3f, -54.5f } ) Bar( METAL, V3( -457.9f, y, L2 - .15f ), V3( -456.1f, y, L2 - 1.6f ), .08f, .08f ); Rod( "brass", V3( -458.6f, -55.4f, F ), V3( -458.6f, -55.4f, R - .3f ), .04f, 12 ); B( "black" ); Lathe( PLAIN, V3( -458.6f, -55.4f, F ), 20, (.6f, 0), (.6f, .06f), (.5f, .1f), (.05f, .1f) );
	Glow( -472, -61, 49.4f, 13, 2.2f ); Glow( -462, -61, 49.4f, 13, 2.2f );
	// ----- house partitions
	const float C1 = 46.6f, C2 = 50.4f; string dg = "firered"; B( "base" ); Top( CHECK, -456, -442.3f, Y0 + .02f, Y1 - .3f, F ); (float, float, float, float)[] up = { (-456f, -446f, Y0 + .3f, Y1 - .3f), (-446f, -442.3f, Y0 + .3f, -61.7f), (-446f, -442.3f, -56.1f, Y1 - .3f) }; foreach ( var (a, b, c, d) in up ) { B( "base" ); Top( BOARDS, a, b, c, d, L2 ); Under( CEIL, a, b, c, d, C1 ); } Under( CEIL, -456, -442.3f, Y0 + .3f, Y1 - .3f, C2 ); B( "conc" ); FQ( Fc( 'N', -61.7f ), CONCR, V3( 442.3f, 0, C1 ), V3( 446.1f, 0, C1 ), V3( 446.1f, 0, L2 ), V3( 442.3f, 0, L2 ) );
	foreach ( var (z, zt, g) in new[] { (F, L2 - .02f, true), (L2, R - .02f, false) } )
	{
		Part( false, -456, Y0 + .3f, Y1 - .3f, z, zt, "wall", "cream", g ? new[] { Do( -61f, 1.9f, 92, 1 ), Do( -53.6f, 1.1f, 92, 1 ) } : new[] { Do( -55.4f, 1.1f, -92, 1 ) }, null, g ? new[] { Q( -69f, -65.6f, F + 1f, F + 2.5f ) } : null, PLASTER, BRICK_OLD );
		Part( false, -446, -63.9f, Y1 - .3f, z, zt, "wall", "wall", new[] { Do( -62.85f, 1.2f, 0, 9 ), Do( -54.2f, 1.1f, 94, 2 ) } ); Part( true, -56, -445.9f, -442.3f, z, zt, "wall", "wall" ); Part( true, -64, -455.9f, -442.3f, z, zt, "wall", "wall", new[] { g ? Do( -447.8f, 1.9f, 0, 9 ) : Do( -447.8f, 1.1f, 92, 1 ) } );
		if ( g ) { Part( false, -449.5f, Y0 + .3f, -64.1f, z, zt, "wall", "wall", new[] { Do( -65.2f, 1.0f, 92, 1 ) }, null, new[] { Q( -69.2f, -66.6f, F + 1f, F + 2.5f ) } ); Part( false, -449.5f, -63.9f, -58.1f, z, zt, "wall", "wall", new[] { Do( -61f, 1.1f, 92, 1 ) } ); Part( true, -58, -455.9f, -446.1f, z, zt, "wall", "wall", new[] { Do( -447.8f, 1.1f, 92, 1 ) } ); }
		else { Part( false, -449.5f, -63.9f, Y1 - .3f, z, zt, "wall", "wall", new[] { Do( -62.55f, 1.2f, 94, 1 ) } ); Part( true, -58, -449.4f, -446.1f, z, zt, "wall", "wall", new[] { Do( -447.8f, 1.0f, 92, 2 ) } ); }
	}
	MWin( 'E', -455.9f, -69f, -65.6f, F + 1, F + 2.5f, 3, "firered", null, 0, .06f, 0, false ); MWin( 'E', -449.4f, -69.2f, -66.6f, F + 1, F + 2.5f, 2, "firered", null, 0, .06f, 0, false );
	Stair( -445.9f, -442.35f, -61.7f, -56.1f, F, L2, 1.65f ); B( "black" ); Rail( V3( -445.85f, -61.66f, L2 ), V3( -444.2f, -61.66f, L2 ) );
	// watch room, lobby
	{
		var f = Fc( 'E', -455.88f ); B( "base" ); OB( f, WOOD, -69.4f, -65.3f, 0, .75f, F + .74f, F + .79f ); B( "cream" ); foreach ( float a in new[] { -69.3f, -67.4f, -65.8f } ) OB( f, PLAIN, a, a + .4f, .05f, .7f, F, F + .74f ); Pc( -455.5f, -68.4f, F + .79f, 0 ); Pc( -455.5f, -67.2f, F + .79f, 0 ); B( "firered" ); OB( f, METAL, -66.5f, -65.9f, .1f, .4f, F + .79f, F + .95f ); Rod( "darkpipe", V3( -455.6f, -66.2f, F + .95f ), V3( -455.4f, -66.2f, F + 1.25f ), .01f ); Put( OCHAIR, V3( -454.4f, -67.6f, F ), 180, root ); var w = Fc( 'S', -64.1f ); B( "base" ); OB( w, WOOD, -455.2f, -450.8f, 0, .04f, F + 1.05f, F + 2.45f ); B( "white" ); OB( w, PLAIN, -455.1f, -453.1f, .04f, .05f, F + 1.15f, F + 2.35f ); foreach ( var (x, z) in new[] { (-452.6f, 1.9f), (-452.0f, 1.3f), (-451.5f, 1.85f) } ) OB( w, PLAIN, x, x + .4f, .04f, .046f, F + z, F + z + .5f ); B( "bpaint" ); for ( int i = 0; i < 4; i++ ) OB( w, PLAIN, -454.9f + i * .45f, -454.88f + i * .45f, .05f, .052f, F + 1.2f, F + 2.4f ); for ( int i = 0; i < 3; i++ ) OB( w, PLAIN, -455f, -453.2f, .05f, .052f, F + 1.4f + i * .33f, F + 1.42f + i * .33f ); Text( "DISTRICT MAP", V3( -454.1f, -64.16f, F + 2.28f ), V3( 0, -1, 0 ), .06f, ink );
		Trof( -452.7f, -67f, C1 ); Trof( -445.9f, -67f, C1 ); Trof( -447.8f, -61.5f, C1 ); Text( "WATCH ROOM", V3( -449.38f, -65.2f, F + 2.5f ), V3( 1, 0, 0 ), .09f, ink ); Seats( -442.8f, -66.6f, F, 180, 3 ); B( "base" ); OB( Fc( 'S', -64.1f ), WOOD, -446.2f, -443f, 0, .05f, F + 1.2f, F + 2.2f ); Text( "COMPANY ONE", V3( -444.6f, -64.16f, F + 1.95f ), V3( 0, -1, 0 ), .16f, gold, "Georgia" ); Text( "SERVING IRONVALE SINCE 1936", V3( -444.6f, -64.16f, F + 1.55f ), V3( 0, -1, 0 ), .08f, gold, "Georgia" ); Glow( -449.5f, -66.8f, 46f, 9, 1.7f );
	}
	// gear room
	{ for ( int i = 0; i < 3; i++ ) Put( LOCKC, V3( -455.1f + i * 1.54f, -58.42f, F ), -90, root ); foreach ( float x in new[] { -452.7f } ) { B( "base" ); OB( Fr( x, -59.75f, 0, -1 ), WOOD, -1.1f, 1.1f, -.18f, .18f, F + .42f, F + .47f ); B( "black" ); foreach ( float a in new[] { -.9f, .85f } ) OB( Fr( x, -59.75f, 0, -1 ), METAL, a, a + .05f, -.15f, .15f, F, F + .42f ); } var w = Fc( 'N', -63.9f ); for ( int i = 0; i < 6; i++ ) { float a = 450.4f + i * .85f; Rod( "steel", At( w, a, 0, F + 1.75f ), At( w, a, .16f, F + 1.75f ), .012f ); B( "yellow" ); Tube( METAL, At( w, a, .16f, F + .75f ), At( w, a, .16f, F + 1.45f ), .085f, -1, 12 ); B( "black" ); Tube( METAL, At( w, a, .16f, F + 1.45f ), At( w, a, .16f, F + 1.6f ), .03f, -1, 8 ); Bar( METAL, At( w, a - .1f, .08f, F + .8f ), At( w, a - .1f, .08f, F + 1.7f ), .04f, .015f ); } Trof( -452.7f, -61f, C1 ); Glow( -451, -60.6f, 46f, 8, 1.4f ); Text( "BREATHING APPARATUS", V3( -452.6f, -63.88f, F + 2.4f ), V3( 0, 1, 0 ), .1f, ink ); }
	// kitchen and mess, washrooms
	{ var w = Fc( 'S', Y1 - T ); B( "firered" ); OB( w, PLAIN, -455.4f, -449.2f, .02f, .6f, F + .1f, F + .86f ); B( "dgrey" ); OB( w, PLAIN, -455.4f, -449.2f, .02f, .54f, F, F + .1f ); for ( int i = 0; i < 9; i++ ) OB( w, METAL, -455.1f + i * .68f, -454.9f + i * .68f, .6f, .625f, F + .74f, F + .76f ); B( "steel" ); OB( w, METAL, -455.45f, -449.15f, .01f, .64f, F + .86f, F + .9f ); B( "black" ); OB( w, METAL, -452.7f, -452f, .12f, .5f, F + .901f, F + .905f ); Tube( METAL, At( w, -452.35f, .1f, F + .9f ), At( w, -452.35f, .1f, F + 1.15f ), .015f, -1, 6 ); Tube( METAL, At( w, -452.35f, .1f, F + 1.15f ), At( w, -452.35f, .28f, F + 1.12f ), .015f, -1, 6 ); Put( "old_cooker", V3( -448.7f, Y1 - T - .42f, F ), -90, root ); Put( "fridge", V3( -447.7f, Y1 - T - .42f, F ), -90, root ); Put( "microwave", V3( -449.9f, Y1 - T - .3f, F + .9f ), -90, root ); Put( CAFT, V3( -452.2f, -55.6f, F ), 90, root ); foreach ( var (x, y) in new[] { (-453.4f, -56.4f), (-452.2f, -56.45f), (-451f, -56.4f), (-453.2f, -54.75f), (-452f, -54.8f), (-450.9f, -54.75f) } ) Put( MCHAIR, V3( x, y, F ), y < -55.6f ? 90 : -90, root ); Trof( -453.5f, -55f, C1 ); Trof( -449.3f, -55f, C1 ); Glow( -450f, -54.8f, 46f, 9, 1.6f ); foreach ( float z in new[] { F, L2 } ) { Put( WC, V3( -442.95f, -53.3f, z ), 0, root ); Put( SINK, V3( -444.6f, -55.9f, z ), 90, root ); Trof( -444.3f, -54.2f, z == F ? C1 : C2 ); } B( "white" ); }
	// bunk room, day room, upstairs wash room
	{ for ( int i = 0; i < 5; i++ ) { float y = -61.1f + i * 1.95f; if ( i == 3 ) y += .0f; if ( i != 3 ) { Put( BEDF, V3( -450.75f, y, L2 ), 0, root, .92f ); Put( MATT, V3( -450.75f, y, L2 + .34f ), 0, root, .95f, null, false ); B( "blanket" ); Pad( Fr( -450.75f, y, 0, -1 ), PLAIN, -.95f, .45f, -.51f, .51f, L2 + .5f, L2 + .6f, .03f ); B( "linen" ); Pad( Fr( -450.75f, y, 0, -1 ), PLAIN, .5f, .9f, -.3f, .3f, L2 + .54f, L2 + .68f, .05f ); } } Put( LOCKC, V3( -455.62f, -63.6f, L2 ), 0, root ); Put( LOCKC, V3( -455.62f, -62f, L2 ), 0, root ); Put( LOCKC, V3( -455.62f, -60.4f, L2 ), 0, root ); Put( LOCKC, V3( -455.62f, -58.8f, L2 ), 0, root ); Trof( -452.8f, -61f, C2 ); Trof( -452.8f, -55f, C2 ); Glow( -452.6f, -58.4f, 48.9f, 11, 1.2f );
		Put( SOFA, V3( -454.9f, -67f, L2 ), 0, root ); Put( ARMCH, V3( -453.2f, -69f, L2 ), 70, root ); B( "base" ); OB( Fr( -452.9f, -67f, 0, -1 ), WOOD, -.35f, .35f, -.6f, .6f, L2 + .38f, L2 + .43f ); OB( Fr( -449.9f, -67f, 0, -1 ), WOOD, -.25f, .25f, -.7f, .7f, L2 + .5f, L2 + .55f ); B( "black" ); foreach ( float y in new[] { -67.55f, -66.45f } ) { OB( Fr( -452.9f, y, 0, -1 ), METAL, -.3f, .3f, -.02f, .02f, L2, L2 + .38f ); OB( Fr( -449.9f, y, 0, -1 ), METAL, -.2f, .2f, -.02f, .02f, L2, L2 + .5f ); } Put( TV, V3( -449.9f, -67f, L2 + .55f ), 180, root ); Put( CAFT, V3( -445.5f, -67.2f, L2 ), 0, root ); foreach ( var (x, y) in new[] { (-446.4f, -68.2f), (-446.4f, -66.4f), (-444.6f, -67.8f), (-444.6f, -66.2f) } ) Put( MCHAIR, V3( x, y, L2 ), x < -445.5f ? 0 : 180, root ); Trof( -452.9f, -67f, C2 ); Trof( -445.6f, -67f, C2 ); Glow( -449, -67, 48.9f, 10, 1.2f ); Trof( -447.8f, -61, C2 ); Trof( -447.8f, -55, C2 ); for ( int i = 0; i < 2; i++ ) Put( SINK, V3( -449.4f, -54.3f + i * 1.0f, L2 ), 0, root ); Text( "BUNK ROOM", V3( -449.38f, -62.6f, L2 + 2.5f ), V3( 1, 0, 0 ), .09f, ink ); Text( "DAY ROOM", V3( -447.8f, -63.88f, L2 + 2.5f ), V3( 0, 1, 0 ), .09f, ink ); }
	Pic( 'E', -455.9f, -65.6f, L2 + 1.7f, 1.4f, .9f, "firered" ); Pic( 'E', -455.9f, -68.2f, L2 + 1.7f, .9f, .9f, "oxide" ); Pic( 'S', -64.1f, -452.2f, L2 + 1.7f, 1.6f, .9f, "firered" ); Pic( 'S', -64.1f, -444.6f, L2 + 1.7f, 1.2f, .9f, "buff" ); Pic( 'S', -56.1f, -444.1f, L2 + 1.6f, .7f, .9f, "oxide" );
	// apron, forecourt garden, rear yard
	bld = "SY"; B( "darkconc" ); Top( CONCR, -478.4f, -455.6f, -80.5f, Y0 + .05f, F - .05f ); foreach ( float x in new[] { -478.2f, -455.9f } ) Stripe( x, x + .15f, -80.4f, -70.6f, F - .03f, "ypaint" ); for ( float x = -477f; x < -457; x += 2.4f ) { B( "ypaint" ); Quad( PLAIN, V3( x, -80.2f, F - .03f ), V3( x + .2f, -80.2f, F - .03f ), V3( x + 1.6f, -78.4f, F - .03f ), V3( x + 1.4f, -78.4f, F - .03f ) ); }
	Kerb( -455.6f, -439.5f, -80.5f, Y0 + .02f, F, PAVER, "base" ); foreach ( float x in new[] { -452.8f, -442f } ) { Kerb( x - 1.6f, x + 1.6f, -78.5f, -74.5f, F + .35f, DIRT, "base" ); Tree( x, -76.5f, F + .3f, .5f ); } Rod( "whitepipe", V3( -449.6f, -73.5f, F ), V3( -449.6f, -73.5f, F + 8.5f ), .05f, 10 ); B( "brass" ); Lathe( METAL, V3( -449.6f, -73.5f, F + 8.5f ), 10, (.05f, 0), (.1f, .08f), (.05f, .17f) ); B( "conc" ); Lathe( CONCR, V3( -449.6f, -73.5f, F ), 16, (.5f, 0), (.5f, .25f), (.06f, .3f) ); { var fl = Fr( -449.55f, -73.5f, 0, -1 ); for ( int i = 0; i < 8; i++ ) { float a = i * .28f, d0 = MathF.Sin( i * .9f ) * .08f, d1 = MathF.Sin( (i + 1) * .9f ) * .08f; foreach ( int s in new[] { 0, 1 } ) for ( int k = 0; k < 3; k++ ) { B( k == 1 ? "linen" : "bpaint" ); float z = F + 6.9f + k * .5f; var q = new[] { V3( a, d0, z ), V3( a + .28f, d1, z ), V3( a + .28f, d1, z + .5f ), V3( a, d0, z + .5f ) }; FQ( fl, PLAIN, s == 0 ? q : q.Reverse().ToArray() ); } } } Put( BENCH, V3( -448f, -71f, F ), -90, root );
	Kerb( -441.98f, -439.5f, Y0 + .02f, Y1, F, WALK ); B( "asphalt" ); Top( ASPH, -484, -439.5f, Y1, -39.2f, 43.12f ); B( "darkconc" ); Top( CONCR, -478.4f, -455.6f, Y1 - .05f, -47f, 43.16f ); Glow( -467, -50f, 47f, 9, .9f );
}
cancellationToken.ThrowIfCancellationRequested();

// ================= C1R1: Depot Street bus garage, x -517..-483, y -34..-7 =================
{
	const float F = 43.15f, X0 = -517, X1 = -483, Y0 = -34, Y1 = -7, T = .35f, E = 49.6f, CX = -500, DH2 = 5f; float Z( float x ) => E + 5 * (1 - (x - CX) * (x - CX) / 289f); (float, float, float, float) Q( float a, float b, float c, float d ) => (a, b, c, d); (float c, float w, float open, int kind) Do( float c, float w, float open, int kind ) => (c, w, open, kind); var pale = new Color( .93f, .9f, .8f ); var ink = new Color( .06f, .07f, .06f );
	bld = "DX"; float[] nd = { -510.5f, -500f, -489.5f }, sd = { -508f, -492f }; float[] wy = { -31.3f, -25.9f, -20.5f, -15.1f, -9.7f };
	Ext( 'N', Y1, X0, X1, 42.7f, 53.2f, T, BRICK_B, BRICK_OLD, "base", "cream", nd.Select( x => Q( x - 2.6f, x + 2.6f, F, F + DH2 ) ).Concat( new[] { Q( -506.65f, -503.85f, F + 1.2f, F + 4.4f ), Q( -496.15f, -493.35f, F + 1.2f, F + 4.4f ) } ) ); Ext( 'S', Y0, X0, X1, 42.7f, 53.2f, T, BRICK_B, BRICK_OLD, "base", "cream", sd.Select( x => Q( x - 2.6f, x + 2.6f, F, F + DH2 ) ).Append( Q( -500.6f, -499.4f, F, F + 2.4f ) ).Concat( new[] { Q( -503.6f, -501.4f, F + 1.4f, F + 4f ), Q( -498.6f, -496.4f, F + 1.4f, F + 4f ) } ) );
	foreach ( var (s, c) in new[] { ('N', Y1), ('S', Y0) } ) { Ext( s, c, -511, -489, 53.2f, 54.75f, T, BRICK_B, BRICK_OLD, "base", "soot" ); Ext( s, c, -506, -494, 54.75f, 55.8f, T, BRICK_B, BRICK_OLD, "base", "soot" ); var f = Fc( s, c ); B( "stone" ); foreach ( var (a, b, z) in new[] { (X0, -511f, 53.2f), (-489f, X1, 53.2f), (-511f, -506f, 54.75f), (-494f, -489f, 54.75f), (-506f, -494f, 55.8f) } ) { var o = Op( s, a, b, 0, 0 ); OB( f, TRIM, o.a0 - .07f, o.a1 + .07f, -T - .06f, .1f, z, z + .14f ); } foreach ( var (x, z0, z1) in new[] { (-511f, 53.2f, 54.75f), (-506f, 54.75f, 55.8f), (-494f, 54.75f, 55.8f), (-489f, 53.2f, 54.75f) } ) { B( "base" ); bool w = x < CX; var e = w ? Fc( 'W', x ) : Fc( 'E', x ); float ya = s == 'N' ? c - T : c, yb = ya + T; var o = Op( w ? 'W' : 'E', ya, yb, 0, 0 ); FQ( e, BRICK_B, V3( o.a0, 0, z0 ), V3( o.a1, 0, z0 ), V3( o.a1, 0, z1 ), V3( o.a0, 0, z1 ) ); }
		foreach ( float x in new[] { X0 + .4f, -505.25f - (s == 'S' ? .1f : 1.9f), -505.25f + (s == 'S' ? .1f : 1.9f), -494.75f - (s == 'S' ? .1f : 1.9f), -494.75f + (s == 'S' ? .1f : 1.9f), X1 - .4f } ) { if ( s == 'S' && MathF.Abs( x - CX ) < 8 ) continue; var o = Op( s, x - .35f, x + .35f, 0, 0 ); B( "base" ); float pt = s == 'N' && MathF.Abs( x - CX ) < 10 ? 48.95f : 52.4f; OB( f, BRICK_B, o.a0, o.a1, 0, .16f, 42.7f, pt ); B( "stone" ); OB( f, TRIM, o.a0 - .05f, o.a1 + .05f, 0, .22f, pt, pt + .2f ); OB( f, TRIM, o.a0 - .04f, o.a1 + .04f, 0, .21f, 42.7f, F + .5f ); } }
	var n = Fc( 'N', Y1 ); var so = Fc( 'S', Y0 ); B( "stone" ); foreach ( float x in nd ) { OB( n, TRIM, -x - 2.8f, -x + 2.8f, -.02f, .1f, F + DH2, F + DH2 + .4f ); } foreach ( float x in sd ) OB( so, TRIM, x - 2.8f, x + 2.8f, -.02f, .1f, F + DH2, F + DH2 + .4f ); foreach ( float x in new[] { -505.25f, -494.75f } ) { MWin( 'N', Y1, x - 1.4f, x + 1.4f, F + 1.2f, F + 4.4f, 4, "depgreen", null, 0, .14f, 2f, false ); SillLintel( n, -x - 1.4f, -x + 1.4f, F + 1.2f, F + 4.4f, "stone", TRIM, .3f ); } foreach ( float x in new[] { -502.5f, -497.5f } ) { MWin( 'S', Y0, x - 1.1f, x + 1.1f, F + 1.4f, F + 4f, 3, "depgreen", null, 0, .14f, 1.7f, false ); SillLintel( so, x - 1.1f, x + 1.1f, F + 1.4f, F + 4f, "stone", TRIM, .25f ); }
	OB( n, TRIM, 490, 510, 0, .07f, 49.5f, 50.9f ); OB( n, TRIM, 489.8f, 510.2f, 0, .13f, 50.9f, 51.02f ); OB( n, TRIM, 489.8f, 510.2f, 0, .13f, 49.38f, 49.5f ); Text( "IRONVALE TRANSIT", At( n, 500, .08f, 50.2f ), n.n, .85f, new Color( .06f, .16f, .12f ), "Georgia" ); Text( "DEPOT STREET GARAGE", At( n, 500, .02f, 52.05f ), n.n, .5f, pale, "Georgia" ); Put( CLOCK, At( n, 500, .0f, 54.1f ), 90, root, 1.05f ); for ( int i = 0; i < 3; i++ ) { LiftDoor( n, -nd[i] - 2.6f, -nd[i] + 2.6f, F, DH2, i != 0, "depgreen" ); B( "stone" ); Text( $"{3 - i}", At( n, -nd[i], .11f, F + DH2 + .2f ), n.n, .26f, ink, "Georgia" ); } LiftDoor( so, sd[0] - 2.6f, sd[0] + 2.6f, F, DH2, true, "depgreen" ); LiftDoor( so, sd[1] - 2.6f, sd[1] + 2.6f, F, DH2, false, "depgreen" ); Leaves( so, CX, -.17f, F, 1.1f, 2.35f, 95, 2, "depgreen" );
	foreach ( float x in nd ) foreach ( float s in new[] { -2.95f, 2.95f } ) { B( "yellow" ); Tube( PLAIN, V3( x + s, Y1 + .6f, F - .2f ), V3( x + s, Y1 + .6f, F + 1.05f ), .08f, -1, 12 ); }
	foreach ( var s in new[] { 'W', 'E' } ) { float c = s == 'W' ? X0 : X1; var ops = wy.Select( y => Q( y - 1.7f, y + 1.7f, 47.1f, 49.1f ) ).ToList(); if ( s == 'E' ) { ops.Add( Q( -22.5f, -21.3f, F, F + 2.4f ) ); ops.Add( Q( -27.9f, -24.3f, F + 1.05f, F + 2.5f ) ); ops.Add( Q( -19.7f, -18.5f, F, F + 2.4f ) ); } Ext( s, c, Y0, Y1, 42.7f, E + .3f, T, BRICK_B, BRICK_OLD, "base", "cream", ops ); var f = Fc( s, c ); foreach ( float y in wy ) { MWin( s, c, y - 1.7f, y + 1.7f, 47.1f, 49.1f, 5, "depgreen", null, 0, .14f, 1f, false ); var o = Op( s, y - 1.7f, y + 1.7f, 0, 0 ); SillLintel( f, o.a0, o.a1, 47.1f, 49.1f, "stone", TRIM, .2f ); } foreach ( float y in new[] { -28.6f, -23.2f, -17.8f, -12.4f } ) { var o = Op( s, y - .3f, y + .3f, 0, 0 ); B( "base" ); OB( f, BRICK_B, o.a0, o.a1, 0, .3f, s == 'W' ? 42.7f : 46.95f, 49.3f ); B( "cream" ); OB( f, BRICK_OLD, o.a0, o.a1, -T - .25f, -T, F, E + .1f ); } B( "darkpipe" ); var g0 = Op( s, Y0, Y1, 0, 0 ); OB( f, METAL, g0.a0, g0.a1, -.05f, .22f, E + .28f, E + .42f ); Downpipe( f, g0.a0 + .5f, s == 'W' ? 43.1f : 46.9f, 49.4f, "darkpipe" ); Downpipe( f, g0.a1 - .5f, s == 'W' ? 43.1f : 46.9f, 49.4f, "darkpipe" ); }
	// vaulted roof with two glazed strips
	for ( int i = 0; i < 20; i++ )
	{
		float a = X0 + i * 1.7f, b = a + 1.7f; bool lit = i is 5 or 6 or 13 or 14; foreach ( var (y0, y1, gl) in lit ? new[] { (Y0 + T, -31f, false), (-31f, -10f, true), (-10f, Y1 - T, false) } : new[] { (Y0 + T, Y1 - T, false) } )
		{ if ( gl ) { B( "glass" ); Quad( DARKGLASS, V3( a, y0, Z( a ) + .05f ), V3( b, y0, Z( b ) + .05f ), V3( b, y1, Z( b ) + .05f ), V3( a, y1, Z( a ) + .05f ) ); Quad( DARKGLASS, V3( a, y1, Z( a ) + .045f ), V3( b, y1, Z( b ) + .045f ), V3( b, y0, Z( b ) + .045f ), V3( a, y0, Z( a ) + .045f ) ); B( "depgreen" ); for ( float y = y0; y <= y1 + .01f; y += 1.05f ) Bar( METAL, V3( a, y, Z( a ) + .05f ), V3( b, y, Z( b ) + .05f ), .05f, .07f ); foreach ( float x in i is 5 or 13 ? new[] { a, b } : new[] { b } ) Bar( METAL, V3( x, y0, Z( x ) + .06f ), V3( x, y1, Z( x ) + .06f ), .09f, .12f ); }
			else { B( "greystone" ); Quad( ROOFM, V3( a, y0, Z( a ) + .1f ), V3( b, y0, Z( b ) + .1f ), V3( b, y1, Z( b ) + .1f ), V3( a, y1, Z( a ) + .1f ) ); B( "buff" ); Quad( BOARDS, V3( a, y1, Z( a ) ), V3( b, y1, Z( b ) ), V3( b, y0, Z( b ) ), V3( a, y0, Z( a ) ) ); } }
	}
	foreach ( float y in new[] { -28.6f, -23.2f, -17.8f, -12.4f } )
	{
		B( "depgreen" ); const float zb = 49.85f; float xl = X0 + .5f, xr = X1 - .5f; IBeam( METAL, V3( xl, y, zb ), V3( xr, y, zb ), Vector3.Up, .22f, .2f ); int m = 14; float w = (xr - xl) / m; Vector3 T_( int i ) { float x = xl + i * w; return V3( x, y, MathF.Max( Z( x ) - .16f, zb ) ); } for ( int i = 0; i < m; i++ ) { Bar( METAL, T_( i ), T_( i + 1 ), .18f, .2f ); if ( i > 0 ) Bar( METAL, V3( xl + i * w, y, zb ), T_( i ), .09f, .09f ); if ( i > 0 && i < m - 1 ) Bar( METAL, i < m / 2 ? V3( xl + (i + 1) * w, y, zb ) : V3( xl + i * w, y, zb ), i < m / 2 ? T_( i ) : T_( i + 1 ), .07f, .07f ); }
		B( "emit" ); foreach ( float x in new[] { -510f, -500f, -490f } ) { Put( HIBAY, V3( x, y, 49.7f ), 0, root, 1, null, false ); Lathe( EMIT, V3( x, y, 48.82f ), 12, (.12f, 0), (.14f, .06f), (.05f, .12f) ); }
	}
	B( "depgreen" ); for ( float x = X0 + 3.4f; x < X1 - 1; x += 3.4f ) Bar( METAL, V3( x, Y0 + T, Z( x ) - .05f ), V3( x, Y1 - T, Z( x ) - .05f ), .08f, .1f );
	B( "conc" ); Top( CONCR, X0 + .02f, X1 - .02f, Y0 + .02f, Y1 - .02f, F ); foreach ( float x in new[] { -505.25f, -494.75f } ) { Stripe( x - .06f, x + .06f, -30, -9.5f, F + .02f, "ypaint" ); } foreach ( float x in nd ) { B( "dgrey" ); Top( METAL, x - 2.4f, x + 2.4f, -9.1f, -8.8f, F + .006f ); }
	foreach ( var (x, y) in new[] { (-508.5f, -26f), (-508.5f, -14f), (-491.5f, -26f), (-491.5f, -14f) } ) Glow( x, y, 48f, 13, 1.9f ); Put( EXT, V3( X0 + T + .12f, -13.4f, F + .8f ), 0, root ); Put( "electricalindustrialpanel1", V3( X0 + T, -29.6f, F + 1.5f ), 0, root ); B( "white" ); OB( Fc( 'S', Y1 - T ), PLAIN, -506.4f, -504.1f, 0, .03f, 47.8f, 48.7f ); Text( "GARAGE HALL TO LET", V3( -505.25f, Y1 - T - .04f, 48.4f ), V3( 0, -1, 0 ), .16f, new Color( .6f, .07f, .04f ) ); Text( "33 x 26 M  FIVE VEHICLE DOORS", V3( -505.25f, Y1 - T - .04f, 48.1f ), V3( 0, -1, 0 ), .1f, ink );
	// dispatch office annex on the east side
	{
		const float a = X1, b = -475.5f, c = -30, d = -14, H = 46.6f; Ext( 'S', c, a, b, 42.7f, H + .3f, T, BRICK_B, PLASTER, "base", "wall", new[] { Q( -481.6f, -477.2f, F + .9f, F + 2.6f ) } ); Ext( 'N', d, a, b, 42.7f, H + .3f, T, BRICK_B, PLASTER, "base", "wall", new[] { Q( -481.6f, -480f, F + 1.2f, F + 2.6f ) } ); Ext( 'E', b, c, d, 42.7f, H + .3f, T, BRICK_B, PLASTER, "base", "wall", new[] { Q( -29f, -25.6f, F + .9f, F + 2.6f ), Q( -23.8f, -22.6f, F, F + 2.4f ), Q( -20f, -18f, F + 1.2f, F + 2.6f ), Q( -16.4f, -15.4f, F + 1.7f, F + 2.6f ) } );
		foreach ( var (s, p, w0, w1, z0, m) in new[] { ('S', c, -481.6f, -477.2f, F + .9f, 4), ('N', d, -481.6f, -480f, F + 1.2f, 2), ('E', b, -29f, -25.6f, F + .9f, 3), ('E', b, -20f, -18f, F + 1.2f, 2), ('E', b, -16.4f, -15.4f, F + 1.7f, 1) } ) { MWin( s, p, w0, w1, z0, F + 2.6f, m, "depgreen", m == 1 ? FROST : null, 0, .14f, 0, false ); var o = Op( s, w0, w1, 0, 0 ); SillLintel( Fc( s, p ), o.a0, o.a1, z0, F + 2.6f, "stone", TRIM, .22f ); } Coping( new Vector2[] { new( a, c ), new( b, c ), new( b, d ), new( a, d ) }, H + .3f, "stone", TRIM, T ); B( "base" ); Top( BITUMEN, a, b - .3f, c + .3f, d - .3f, H + .1f ); Under( CEIL, a, b - .3f, c + .3f, d - .3f, 46.2f ); Top( BOARDS, a, b - .3f, c + .3f, d - .3f, F + .002f );
		Leaves( Fc( 'E', b ), -23.2f, -.17f, F, 1.1f, 2.35f, 95, 1, "depgreen" ); Leaves( Fc( 'E', a ), -21.9f, -.17f, F, 1.1f, 2.35f, 95, 1, "depgreen" ); Leaves( Fc( 'E', a ), -19.1f, -.17f, F, 1.1f, 2.35f, 95, 1, "depgreen" ); MWin( 'E', a, -27.9f, -24.3f, F + 1.05f, F + 2.5f, 3, "depgreen", null, 0, .14f, 0, false ); Part( true, -21, a + .02f, b - .3f, F, 46.3f, "wall", "wall", new[] { Do( -477, 1.0f, 92, 1 ) } ); Part( true, -17, -479.2f, b - .3f, F, 46.3f, "wall", "wall", new[] { Do( -478.3f, 1.0f, 92, 2 ) } ); Part( false, -479.2f, -16.9f, d - .3f, F, 46.3f, "wall", "wall" );
		var ds = Fc( 'E', a ); B( "base" ); OB( ds, WOOD, -29.4f, -25.6f, .05f, .8f, F + .74f, F + .79f ); B( "depgreen" ); foreach ( float y in new[] { -29.3f, -27.6f, -26f } ) OB( ds, PLAIN, y, y + .35f, .1f, .75f, F, F + .74f ); Pc( a + .4f, -28.3f, F + .79f, 0 ); Pc( a + .4f, -26.7f, F + .79f, 0 ); Put( OCHAIR, V3( a + 1.5f, -28f, F ), 175, root ); Put( OCHAIR, V3( a + 1.5f, -26.5f, F ), 190, root ); Seats( -476.2f, -27.4f, F, 180, 3 ); for ( int i = 0; i < 2; i++ ) Put( LOCKC, V3( -482.3f + i * 1.54f, -14.65f, F ), -90, root ); Put( CAFT, V3( -478.2f, -18.9f, F ), 90, root, .8f ); foreach ( float x in new[] { -479f, -477.6f } ) Put( MCHAIR, V3( x, -18.2f, F ), -90, root ); Put( WC, V3( -476.5f, -15.6f, F ), 0, root ); Put( SINK, V3( -479.1f, -15.4f, F ), 0, root ); foreach ( var (x, y) in new[] { (-479.3f, -27.5f), (-479.3f, -23f), (-479.5f, -19.2f), (-477.4f, -15.6f) } ) Trof( x, y, 46.2f ); Glow( -479.2f, -22f, 45.6f, 10, 1.7f ); var ew = Fc( 'E', b ); B( "depgreen" ); OB( ew, METAL, -25f, -21.4f, 0, 1.3f, F + 2.75f, F + 2.9f ); Text( "DISPATCH", At( ew, -23.2f, .03f, F + 3.2f ), ew.n, .24f, pale, "Georgia" );
	}
	// forecourt, bus stands with shelter
	bld = "SY"; const float g = 43.12f; B( "darkconc" ); Top( CONCR, X0 - .5f, -483, Y1 - .05f, .5f, F - .01f ); B( "asphalt" ); Top( ASPH, -483, -439.5f, d2(), .5f, g ); float d2() => -39.2f; Top( ASPH, -520.5f, -484f, -80.5f, Y0 + .05f, g ); Top( ASPH, -484f, -475.4f, -39.2f, Y0 + .05f, g - .003f ); Top( GRAVEL, -520.5f, X0 + .02f, Y0, .5f, g );
	Kerb( -466, -446, -21.5f, -17.5f, F + .05f, PAVER, "base" ); { var f = Fr( -456, -19.5f, 0, -1 ); B( "depgreen" ); foreach ( float a in new[] { -8f, -2.7f, 2.7f, 8f } ) { Tube( METAL, At( f, a, -.9f, F ), At( f, a, -.9f, F + 3.1f ), .07f, -1, 12 ); Bar( METAL, At( f, a, -1.2f, F + 3.1f ), At( f, a, 1.5f, F + 3.25f ), .1f, .14f ); } OB( f, METAL, -9.2f, 9.2f, 1.45f, 1.55f, F + 3.1f, F + 3.5f ); OB( f, METAL, -9.2f, 9.2f, -1.45f, -1.35f, F + 3f, F + 3.4f ); OB( f, METAL, -9.2f, -9.1f, -1.4f, 1.5f, F + 3.05f, F + 3.45f ); OB( f, METAL, 9.1f, 9.2f, -1.4f, 1.5f, F + 3.05f, F + 3.45f ); B( "alu" ); FQ( f, ROOFM, V3( -9.2f, 1.5f, F + 3.42f ), V3( 9.2f, 1.5f, F + 3.42f ), V3( 9.2f, -1.4f, F + 3.32f ), V3( -9.2f, -1.4f, F + 3.32f ) ); B( "white" ); FQ( f, PLAIN, V3( -9.2f, -1.4f, F + 3.2f ), V3( 9.2f, -1.4f, F + 3.2f ), V3( 9.2f, 1.5f, F + 3.3f ), V3( -9.2f, 1.5f, F + 3.3f ) ); B( "emit" ); for ( float a = -6; a < 7; a += 4 ) OB( f, EMIT, a - .6f, a + .6f, -.1f, .05f, F + 3.2f, F + 3.23f ); B( "glass" ); foreach ( var (p, q) in new[] { (-8f, -2.7f), (2.7f, 8f) } ) OB( f, GLASS, p + .1f, q - .1f, -.905f, -.895f, F + .5f, F + 2.5f ); Text( "DEPOT STREET  BAY A", At( f, -4.5f, 1.56f, F + 3.3f ), f.n, .2f, pale, "Georgia" ); Text( "BAY B  CITY AND COAST", At( f, 4.5f, 1.56f, F + 3.3f ), f.n, .2f, pale, "Georgia" ); foreach ( float a in new[] { -5.4f, 5.4f } ) { var p = At( f, a, -.45f, 0 ); Seats( p.x, p.y, F + .05f, -90, 5 ); } B( "white" ); OB( f, PLAIN, -.6f, .6f, -.95f, -.88f, F + 1f, F + 2.4f ); Text( "TIMETABLE", At( f, 0, -.87f, F + 2.15f ), f.n, .09f, ink ); for ( int i = 0; i < 6; i++ ) Text( new[] { "1  CIVIC AVENUE", "2  FERNHOLLOW", "4  PORT SABLE", "5  HARLAN FLATS", "7  FOUNDRY GATE", "9  CORROW LAKE" }[i], At( f, 0, -.87f, F + 1.95f - i * .15f ), f.n, .06f, ink ); }
	foreach ( var (y, l) in new[] { (-24.8f, "BUS"), (-14.2f, "BUS") } ) { B( "ypaint" ); foreach ( float dy in new[] { -1.5f, 1.5f } ) Top( PLAIN, -465, -447, y + dy - .06f, y + dy + .06f, g + .02f ); foreach ( float x in new[] { -465f, -456f, -447.1f } ) Top( PLAIN, x, x + .12f, y - 1.5f, y + 1.5f, g + .02f ); } Kerb( -442, -439.5f, -21, .4f, 43.25f, DIRT, "base" ); foreach ( float y in new[] { -17f, -9f, -2f } ) Tree( -440.8f, y, 43.2f, .5f ); foreach ( var (x, y, w) in new[] { (-470f, -37.5f, 90f), (-451f, -37.5f, 90f), (-486.5f, -60f, 180f), (-519f, -46f, 0f) } ) Put( "street_lamp_short", V3( x, y, g ), w, root );
	// works yard behind the garage: fences, aggregate bays, open plot
	B( "black" ); foreach ( var (a, b) in new[] { (V3( -520.3f, -80.2f, g ), V3( -484.2f, -80.2f, g )), (V3( -484.2f, -80.2f, g ), V3( -484.2f, -52, g )), (V3( -520.3f, -80.2f, g ), V3( -520.3f, -64, g )), (V3( -520.3f, -55.5f, g ), V3( -520.3f, -34, g )), (V3( -475f, -39.2f, g ), V3( -440f, -39.2f, g )) } ) Rail( a, b, 2.1f, .19f, true );
	for ( int i = 0; i < 4; i++ ) { float x = -519.4f + i * 4.2f; B( "conc" ); OB( Fc( 'E', x + .2f ), MS + "wall/block_c.vmat", -79.6f, -74.4f, -.4f, 0, g, g + 1.7f ); if ( i == 3 ) break; OB( Fc( 'S', -79.6f ), MS + "wall/block_c.vmat", x + .2f, x + 3.8f, -.4f, 0, g, g + 1.7f ); string mat = i == 0 ? GRAVEL : i == 1 ? DIRT : WALK; B( i == 2 ? "linen" : "base" ); var c0 = V3( x + 2f, -78.6f, g + 1.35f ); for ( int k = 0; k < 9; k++ ) { float a0 = MathF.PI * k / 9, a1 = MathF.PI * (k + 1) / 9; Vector3 P( float a, float r, float z ) => V3( x + 2f + MathF.Cos( a ) * MathF.Min( r, 1.8f ), -78.9f + MathF.Sin( a ) * r * 1.5f, g + z ); Quad( mat, P( a0, 2.4f, 0 ), P( a1, 2.4f, 0 ), P( a1, 1.1f, 1.0f ), P( a0, 1.1f, 1.0f ) ); Face( mat, new[] { P( a0, 1.1f, 1.0f ), P( a1, 1.1f, 1.0f ), c0 } ); } }
	Kerb( -504, -487.5f, -77.5f, -61.5f, 43.17f, CONCR, "conc" ); foreach ( var (x, y) in new[] { (-504f, -77.5f), (-487.5f, -77.5f), (-504f, -61.5f), (-487.5f, -61.5f) } ) { B( "yellow" ); Tube( PLAIN, V3( x, y, 43 ), V3( x, y, 44.1f ), .06f, -1, 10 ); } Put( GRIT, V3( -518.8f, -52f, g ), 0, root ); Put( GRIT, V3( -518.8f, -50.6f, g ), 4, root ); foreach ( var (x, y) in new[] { (-485.4f, -36.6f), (-486.1f, -36.4f), (-485.6f, -37.4f) } ) Put( DRUM, V3( x, y, g ), x * 50, root ); Put( PALLET, V3( -487.8f, -36.2f, g ), 5, root ); Put( PALLET, V3( -487.8f, -36.2f, g + .21f ), 9, root ); Put( "vista_pickup", V3( -517.2f, -41f, g ), 0, root, 1, null, true, new Color( .75f, .5f, .1f ) ); Put( "vista_van", V3( -517.2f, -44.2f, g ), 0, root, 1, null, true, new Color( .8f, .8f, .78f ) ); foreach ( float y in new[] { -41f, -44.2f } ) { var bo = new GameObject( true, "Car block" ); bo.Parent = root; bo.WorldPosition = V3( -517.2f, y, g + .85f ) * U; bo.Tags.Add( "world" ); var bc = bo.Components.Create<BoxCollider>(); bc.Scale = V3( 5, 1.9f, 1.6f ) * U; bc.Static = true; }
}
cancellationToken.ThrowIfCancellationRequested();


// ---------- hinged leaves and lifting doors, each its own moving object ----------
foreach ( var (st, hinge, dir, w, h, open, kind) in leaves )
{
	faces = new(); var k = new GameObject( true, "Door leaf" ); k.Parent = doors; var f = (hinge.WithZ( 0 ), dir, Vector3.Cross( dir, Vector3.Up )); float z = hinge.z; Color hw = styles["alu"].c;
	if ( kind == 0 ) { OB( f, PLAIN, 0, .09f, -.022f, .022f, z, z + h ); OB( f, PLAIN, w - .09f, w, -.022f, .022f, z, z + h ); OB( f, PLAIN, .09f, w - .09f, -.022f, .022f, z + h - .09f, z + h ); OB( f, PLAIN, .09f, w - .09f, -.022f, .022f, z, z + .22f ); }
	else if ( kind == 1 ) { float v0 = w - .38f, v1 = w - .16f; OB( f, PLAIN, 0, v0, -.022f, .022f, z, z + h ); OB( f, PLAIN, v1, w, -.022f, .022f, z, z + h ); OB( f, PLAIN, v0, v1, -.022f, .022f, z, z + 1.05f ); OB( f, PLAIN, v0, v1, -.022f, .022f, z + 1.95f, z + h ); }
	else OB( f, PLAIN, 0, w, -.022f, .022f, z, z + h );
	var parts = new List<MeshComponent> { Flush( "Leaf", k, true, 0, styles[st].c ) };
	OB( f, METAL, w - .12f, w - .09f, -.07f, .07f, z + .9f, z + 1.2f ); if ( kind > 0 ) OB( f, METAL, .04f, w - .04f, -.025f, .025f, z + .02f, z + .28f ); parts.Add( Flush( "Leaf metal", k, true, 0, hw ) );
	if ( kind == 0 ) OB( f, GLASS, .09f, w - .09f, -.004f, .004f, z + .22f, z + h - .09f ); if ( kind == 1 ) OB( f, GLASS, w - .38f, w - .16f, -.004f, .004f, z + 1.05f, z + 1.95f ); if ( kind < 2 ) parts.Add( Flush( "Leaf glass", k, true ) );
	var at = parts.Select( p => p.GameObject.WorldPosition ).ToArray(); k.WorldPosition = hinge * U; for ( int i = 0; i < parts.Count; i++ ) { parts[i].Static = false; parts[i].GameObject.WorldPosition = at[i]; } k.WorldRotation = Rotation.FromYaw( open ); Hinge( k, open == 0 ? 90 : -open );
}
foreach ( var (st, f, a0, a1, z, h, open, label) in lifts )
{
	Sandbox.Mapping.Door lower = null;
	for ( int half = 0; half < 2; half++ )
	{
		faces = new(); float hh = h / 2, z0 = z + (half == 0 ? .01f : hh - .03f), z1 = z + (half == 0 ? hh : h + .06f), d = half == 0 ? -.55f : -.44f, up = half == 0 ? h : hh; var k = new GameObject( true, half == 0 ? "Bay door lower" : "Bay door upper" ); k.Parent = doors; int rows = 2, cols = Math.Max( 3, (int)MathF.Round( (a1 - a0) / 1.1f ) ); float rh = (z1 - z0) / rows, cw = (a1 - a0) / cols; var glassy = new List<(float, float, float, float)>();
		for ( int r = 0; r < rows; r++ ) { float b0 = z0 + r * rh, b1 = b0 + rh - .012f; bool lit = half == 0 ? r == 1 : r == 0; if ( !lit ) { OB( f, METAL, a0, a1, d - .025f, d + .025f, b0, b1 ); for ( int c = 0; c < cols; c++ ) OB( f, METAL, a0 + c * cw + .1f, a0 + (c + 1) * cw - .1f, d + .025f, d + .04f, b0 + .14f, b1 - .14f ); } else { OB( f, METAL, a0, a1, d - .025f, d + .025f, b0, b0 + .16f ); OB( f, METAL, a0, a1, d - .025f, d + .025f, b1 - .16f, b1 ); for ( int c = 0; c <= cols; c++ ) { float a = a0 + c * cw; OB( f, METAL, MathF.Max( a - .07f, a0 ), MathF.Min( a + .07f, a1 ), d - .025f, d + .025f, b0 + .16f, b1 - .16f ); } for ( int c = 0; c < cols; c++ ) glassy.Add( (a0 + c * cw + .07f, a0 + (c + 1) * cw - .07f, b0 + .16f, b1 - .16f) ); } }
		var parts = new List<MeshComponent> { Flush( "Panels", k, true, 0, styles[st].c ) }; foreach ( var (g0, g1, g2, g3) in glassy ) OB( f, GLASS, g0, g1, d - .004f, d + .004f, g2, g3 ); parts.Add( Flush( "Glazing", k, true ) );
		OB( f, PLAIN, a0, a1, d - .03f, d + .03f, z0 - .005f, z0 + .035f ); if ( half == 0 ) { OB( f, METAL, (a0 + a1) / 2 - .15f, (a0 + a1) / 2 + .15f, d - .07f, d - .03f, z0 + .75f, z0 + .79f ); OB( f, METAL, (a0 + a1) / 2 - .15f, (a0 + a1) / 2 + .15f, d + .03f, d + .07f, z0 + .75f, z0 + .79f ); } parts.Add( Flush( "Seal", k, true, 0, styles["black"].c ) );
		foreach ( var p in parts ) { p.Static = false; if ( open ) p.GameObject.WorldPosition += Vector3.Up * up * U; } var pos = parts.Select( p => p.GameObject.WorldPosition ).ToArray(); k.WorldPosition = At( f, (a0 + a1) / 2, d, z0 + (open ? up : 0) ) * U; for ( int i = 0; i < parts.Count; i++ ) parts[i].GameObject.WorldPosition = pos[i];
		var door = k.Components.Create<Sandbox.Mapping.Door>(); door.Mode = Sandbox.Mapping.Door.DoorMode.Sliding; door.SlideOffset = Vector3.Up * (open ? -up : up) * U; door.Speed = half == 0 ? 70 : 35; door.AutoClose = false; door.OpenAwayFromPlayer = false; doorCount++; if ( half == 0 ) lower = door; else { door.IsUsable = false; lower.LinkedDoor = door; }
	}
}
var counts = new Dictionary<string, int>(); var parents = new Dictionary<string, GameObject>(); var names = new Dictionary<string, string> { ["HX"] = "Hospital podium", ["HT"] = "Hospital tower", ["HC"] = "Hospital core", ["HG"] = "Hospital ground floor", ["H2"] = "Hospital level 1 shell", ["H3"] = "Hospital Hawthorn Ward", ["HR"] = "Hospital roofs", ["HS"] = "Hospital grounds", ["FX"] = "Fire station shell", ["FI"] = "Fire station interior", ["DX"] = "Bus garage", ["SY"] = "Works yard" };
foreach ( var (key, list) in buckets )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( list.Count == 0 ) continue; var part = key.Split( '|' ); var s = styles[part[1]]; counts[part[0]] = counts.GetValueOrDefault( part[0] ) + list.Count; if ( !parents.TryGetValue( part[0], out var pg ) ) { pg = new GameObject( true, names[part[0]] ); pg.Parent = root; parents[part[0]] = pg; }
	for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).ToList(); Flush( part[1], pg, s.solid, s.smooth, s.c, part[1] is not ("glass" or "emit" or "screen" or "greenlit" or "paint" or "ypaint" or "rpaint" or "bpaint" or "red" or "blind") ); }
}
var all = root.GetAllObjects( true ).ToArray(); int South( Func<GameObject, bool> q ) => all.Count( g => q( g ) && g.WorldPosition.y / U < -90 );
return new { faceTotal, counts, texts, doorCount, objects = all.Length, objHospital = South( g => true ), lamps = all.Count( g => g.Components.Get<PointLight>() != null ), lampsHospital = South( g => g.Components.Get<PointLight>() != null ), tree = modelCache["oak_tree_3"].Bounds.Size / U, seconds = clock.Elapsed.TotalSeconds };
