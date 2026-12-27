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

#line 1 "dts_final.cs"
// Downtown streetscape: kerbs, pavements, crossings, signals, signs, furniture and the city edge.
// Needs .build/roads.json. Everything between carriageway edge and building line on all sixteen blocks, plus the outer side of the perimeter streets.
const string S = "models/sbox/", MS = "materials/sbox/", ST = S + "street/street_signs/";
const string WALK = "conc_pol_pnt_01", PAVER = "pavement_tile_01", PLAIN = "floor_painted_asphalt", ASPH = "floor_asphalt_b", METAL = "metal_painted_c", TACTILE = "pavement_tactile_trim_a";
const string DIRT = "floor_dirt_a", GLASS = MS + "glass/glass_a.vmat", EMIT = MS + "fx/light_100.vmat", BRICK = "wall_brick_d", CRACK = "decal_asphalt_crack_line", PATCHD = "decal_asphalt_patch_a";
await Mats( WALK, PAVER, PLAIN, ASPH, METAL, TACTILE, DIRT, GLASS, EMIT, BRICK, CRACK, PATCHD );
const string BENCH = S + "park/timber_park_bench/timber_park_bench.vmdl", CABL = S + "street/street_cabinets/street_cabinet_large.vmdl", STOP = ST + "sign_stop.vmdl", GRIT = S + "street/grit_bin/grit_bin.vmdl";
await Models( $"street_lamp_short oak_tree_3 street_bin street_cabinet_medium street_cabinet_small pavement_sewer_element_a bike_rack beech_bush_regular_small beech_hedge_40x128 {BENCH} {CABL} {STOP} {GRIT}" );
repeat[ASPH] = 4; repeat[WALK] = 3; repeat[PLAIN] = 2; repeat[METAL] = 2;
var root = Root( "Downtown Streets" );
Vector3 V3( float x, float y, float z ) => new( x, y, z );
Vector2 V2( Vector3 v ) => new( v.x, v.y );

// ---------- drop kerbs for vehicles: a point near the kerb and half the clear width (add new entrances here) ----------
var entrances = new List<(float x, float y, float half)>
{
	(-361.5f, 5, 3.5f), (-396.5f, -85, 3.2f),	// police: Depot Street and Canal Street
	(-425, -145, 3.5f),	// courthouse service yard
	(-324.4f, -252, 4), (-233, -252, 4),	// finance block service lane, both ends
	(-473, -95, 3.5f), (-445.5f, -95, 3.5f), (-435, -166.8f, 3.5f), (-435, -203, 3.5f), (-525, -203, 3.5f), (-525, -140.5f, 3.5f),	// hospital
	(-467, -85, 11), (-435, -45.6f, 4), (-435, -26.5f, 4), (-525, -59.5f, 4), (-500, 5, 13.5f), (-472, 5, 4),	// fire station, bus garage
	(-435, -266, 3), (-487.75f, -285, 3), (-487.75f, -242, 3), (-472, -238, 2.5f), (-462, -285, 2.2f), (-525, -272.4f, 2.8f), (-410.5f, -285, 3.8f), (-346, -285, 4),	// market hall and arcade
	(-276, -85, 4.6f), (-276, 5, 4.6f), (-324.4f, -42.5f, 3), (-233, -24, 3.8f),	// Calloway Yard gates, alley and car yard
	(-206.3f, -85, 10.6f), (-163, -85, 3), (-135, -71, 3.3f), (-135, -56.2f, 3), (-135, -17, 6), (-173.5f, 5, 6.3f), (-153, 5, 4),	// tyre garage bays, car park, car wash exit, filling station
	(-435, -354, 4), (-435, -325, 3.5f), (-425, -327.5f, 3.4f), (-335.6f, -328.5f, 3.4f), (-525, -324, 3.5f), (-480, -295, 2.2f), (-369, -295, 2.2f), (-358, -385, 2), (-505.5f, -385, 2.6f),	// apartment yards and alleys
	(-324.4f, -331.75f, 3.9f), (-296.3f, -295, 3.8f), (-256.3f, -385, 3.9f),	// parkade, construction site gates
	(-233, -134.2f, 8.2f), (-276, -95, 3.3f),	// Union Motor Works bays, Canal Street market hall
	(-213, -185.5f, 3), (-177, -185, 3), (-169, -185, 3), (-161.2f, -285, 4), (-223, -258.5f, 3.5f), (-135, -258.5f, 3.5f),	// hotel drive, alley, car park
	(-200.4f, -385, 5), (-166, -385, 6), (-135, -338.5f, 13.6f),	// convention centre yard and hall doors
};

// ---------- grouped geometry: "area|style" ----------
var styles = new Dictionary<string, (Color c, float smooth, bool solid, bool shadow)>
{
	["paver"] = (Color.White, 0, true, false), ["walk"] = (new Color( .60f, .59f, .56f ), 0, true, false), ["walkdark"] = (new Color( .47f, .465f, .45f ), 0, true, false), ["kerb"] = (new Color( .70f, .69f, .66f ), 0, true, false),
	["joint"] = (new Color( .30f, .29f, .27f ), 0, false, false), ["slab"] = (new Color( .52f, .515f, .50f ), 0, false, false), ["gutter"] = (new Color( .50f, .49f, .47f ), 0, false, false), ["asphalt"] = (Color.White, 0, true, false),
	["tactile"] = (new Color( .85f, .60f, .16f ), 0, true, false),
	["paint"] = (new Color( .90f, .90f, .86f ), 0, false, false), ["tar"] = (new Color( .09f, .09f, .095f ), 0, false, false), ["patch"] = (new Color( .70f, .70f, .72f ), 0, false, false), ["iron"] = (new Color( .16f, .16f, .165f ), 0, false, false),
	["pipe"] = (new Color( .42f, .43f, .43f ), 40, true, true), ["darkpipe"] = (new Color( .07f, .075f, .08f ), 40, true, true), ["redpipe"] = (new Color( .55f, .05f, .03f ), 40, true, true), ["blue"] = (new Color( .035f, .09f, .24f ), 40, true, true), ["black"] = (new Color( .045f, .045f, .05f ), 0, true, true),
	["alu"] = (new Color( .75f, .76f, .78f ), 0, true, true), ["white"] = (new Color( .86f, .85f, .82f ), 0, true, true), ["signgreen"] = (new Color( 0, .22f, .11f ), 0, true, true), ["red"] = (new Color( 1f, .07f, .03f ), 0, false, false), ["green"] = (new Color( .08f, 1f, .45f ), 0, false, false), ["amber"] = (new Color( 1f, .55f, .05f ), 0, false, false),
	["dirt"] = (Color.White, 0, false, false), ["glass"] = (Color.White, 0, true, false), ["wall"] = (new Color( .80f, .76f, .72f ), 0, true, true), ["coping"] = (new Color( .62f, .61f, .58f ), 0, true, true), ["rail"] = (new Color( .10f, .115f, .11f ), 0, true, true), ["decal"] = (Color.White, 0, false, false),
};
var buckets = new Dictionary<string, List<(string, Vector3[], Vector2[])>>(); string area = "P";
void B( string style ) { var k = area + "|" + style; if ( !buckets.TryGetValue( k, out var l ) ) buckets[k] = l = new(); faces = l; }
void Up( string mat, params Vector3[] p )
{	// a face that always looks up; drops degenerate corners
	var q = new List<Vector3>(); foreach ( var v in p ) if ( q.Count == 0 || (q[^1] - v).Length > .004f ) q.Add( v ); if ( q.Count > 1 && (q[0] - q[^1]).Length <= .004f ) q.RemoveAt( q.Count - 1 ); if ( q.Count < 3 ) return;
	var n = Vector3.Zero; for ( int i = 1; i + 1 < q.Count; i++ ) n += Vector3.Cross( q[i] - q[0], q[i + 1] - q[0] ); if ( MathF.Abs( n.z ) < 1e-5f ) return; if ( n.z < 0 ) q.Reverse(); Face( mat, q.ToArray() );
}

// ---------- road data ----------
var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) );
var roads = new Dictionary<string, (float half, float lift, Vector3[] p, Vector2[] t)>(); int order = 0;
foreach ( var e in doc.RootElement.EnumerateArray() )
{
	System.Text.Json.JsonElement G( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
	var a = G( "pts" ).EnumerateArray().Select( v => v.EnumerateArray().Select( x => x.GetSingle() ).ToArray() ).ToArray(); bool trail = G( "id" ).GetString().StartsWith( "t_" ); float lift = trail ? 0 : .003f * order++;	// as in roads.cs, which does not draw trails
	roads[G( "id" ).GetString()] = (G( "half" ).GetSingle(), lift, a.Select( v => V3( v[0], v[1], v[2] + lift ) ).ToArray(), a.Select( v => new Vector2( v[3], v[4] ) ).ToArray());
}
// Blackpine Road is a dirt track worn into the terrain: "throat" is the short paved mouth that joins it to Granite Street
{
	var f = roads["t_forest"]; var q = f.p.Take( 11 ).ToArray(); float G4( Vector3 v, Vector2 d ) { float g = -99; for ( float o = -2.8f; o <= 2.81f; o += .7f ) for ( float a = -1; a <= 1.01f; a += .5f ) g = MathF.Max( g, Ground( v.x - d.y * o + d.x * a, v.y + d.x * o + d.y * a ) ); return g; }
	for ( int i = 0; i < q.Length; i++ ) q[i].z = i < 2 ? 43.03f : i == 2 ? 43.045f : i == 10 ? Ground( q[i].x, q[i].y ) - .09f : MathF.Max( 43.045f, G4( q[i], f.t[i] ) + .02f ); for ( int i = 3; i < 9; i++ ) q[i].z = MathF.Max( q[i].z, MathF.Max( q[i - 1].z, q[i + 1].z ) - .09f );
	roads["throat"] = (2.6f, 0, q, f.t.Take( 11 ).ToArray());
}
string[] townIds = { "depot", "canal", "main", "dry", "r9e", "market", "granite", "mill", "capitol", "r9n", "civic", "union", "exchange", "throat" };
float RoadZ( float x, float y )
{	// top of the drawn carriageway at a point, or NaN off the road
	float best = float.NaN;
	foreach ( var id in townIds )
	{
		var r = roads[id]; int i0 = 0, i1 = r.p.Length - 2; if ( id is "dry" or "r9e" or "r9n" ) i1 = 60;
		if ( id is "depot" or "canal" or "market" or "granite" ) { if ( MathF.Abs( y - r.p[0].y ) > r.half + .01f ) continue; i0 = Math.Clamp( (int)((x - r.p[0].x) / 2) - 1, 0, i1 ); i1 = Math.Min( i1, i0 + 3 ); }
		if ( id is "mill" or "capitol" or "union" or "exchange" or "civic" ) { if ( MathF.Abs( x - r.p[0].x ) > r.half + .01f ) continue; i0 = Math.Clamp( (int)((r.p[0].y - y) / 2) - 2, 0, i1 ); i1 = Math.Min( i1, i0 + 4 ); }
		for ( int i = i0; i <= i1; i++ )
		{
			var a = r.p[i]; var b = r.p[i + 1]; var d = V2( b - a ); float l = d.Length; if ( l < .001f ) continue; d /= l; var q = new Vector2( x - a.x, y - a.y ); float u = Vector2.Dot( q, d ); float g = id is "main" or "dry" or "r9e" or "r9n" or "throat" ? .4f : .02f; if ( u < -g || u > l + g ) continue; u = Math.Clamp( u, 0, l );
			float o = MathF.Abs( q.x * d.y - q.y * d.x ); if ( o > r.half + .01f ) continue; float z = a.z + (b.z - a.z) * u / l + (id == "throat" ? 0 : .07f) * (1 - o / r.half); if ( float.IsNaN( best ) || z > best ) best = z;
		}
	}
	return best;
}
float RoadOr( Vector3 p, float other ) { float z = RoadZ( p.x, p.y ); return float.IsNaN( z ) ? other : z; }

// ---------- composite centre lines, west to east and north to south ----------
var L = new Dictionary<string, List<(Vector2 p, float h)>>();
List<(Vector2, float)> Straight( string id, bool horizontal ) { var r = roads[id]; var a = V2( r.p[0] ); var b = V2( r.p[^1] ); var d = (b - a).Normal * 12; return new() { (a - d, r.half), (b + d, r.half) }; }
foreach ( var id in new[] { "depot", "canal", "market", "granite" } ) L[id] = Straight( id, true ); foreach ( var id in new[] { "mill", "capitol", "union", "exchange" } ) L[id] = Straight( id, false );
float Mix( float a, float b, float t ) => a + (b - a) * Math.Clamp( t, 0, 1 );
L["foundry"] = roads["dry"].p.Skip( 1 ).Take( 34 ).Reverse().Select( p => (V2( p ), 4.4f) ).Concat( roads["main"].p.Select( p => (V2( p ), Mix( 4.4f, 5.6f, (p.x + 500) / 12 )) ) ).Concat( roads["r9e"].p.Skip( 1 ).Take( 27 ).Select( p => (V2( p ), Mix( 5.6f, 7.4f, (p.x + 120) / 14 )) ) ).ToList();
{ var c = roads["civic"].p; L["civic"] = roads["r9n"].p.Skip( 1 ).Take( 34 ).Reverse().Select( p => (V2( p ), Mix( 5.6f, 7.4f, (p.y + 20) / 11 )) ).Concat( new[] { (V2( c[0] ), 5.6f), (V2( c[^1] ) - new Vector2( 0, 12 ), 5.6f) } ).ToList(); }
{ var q = roads["throat"].p; var d = V2( q[0] - q[1] ).Normal; L["throat"] = q.Select( v => (V2( v ), 2.6f) ).Prepend( (V2( q[0] ) + d * 6, 2.6f) ).ToList(); }
string[] Vs = { "mill", "capitol", "civic", "union", "exchange" }, Hs = { "depot", "canal", "foundry", "market", "granite" };
Vector2 Left( Vector2 d ) => new( -d.y, d.x );
// polyline parallel to a centre line, `extra` beyond the carriageway edge, on the left of the travel direction
Vector2[] Edge( string id, bool back, float extra )
{
	var l = L[id].ToList(); if ( back ) l.Reverse(); int n = l.Count;
	return Enumerable.Range( 0, n ).Select( i => l[i].p + Left( (l[Math.Min( i + 1, n - 1 )].p - l[Math.Max( i - 1, 0 )].p).Normal ) * (l[i].h + extra) ).ToArray();
}
(Vector2 p, float s) Cross( Vector2[] a, Vector2[] b )
{
	float s = 0;
	for ( int i = 0; i + 1 < a.Length; i++ )
	{
		var r = a[i + 1] - a[i]; for ( int j = 0; j + 1 < b.Length; j++ ) { var q = b[j + 1] - b[j]; float den = r.x * q.y - r.y * q.x; if ( MathF.Abs( den ) < 1e-6f ) continue; var w = b[j] - a[i]; float t = (w.x * q.y - w.y * q.x) / den, u = (w.x * r.y - w.y * r.x) / den; if ( t >= -.0001f && t <= 1.0001f && u >= -.0001f && u <= 1.0001f ) return (a[i] + r * t, s + r.Length * t); }
		s += r.Length;
	}
	throw new Exception( "lines do not meet" );
}
(Vector2 p, float s) Near( Vector2[] a, Vector2 c )
{
	float s = 0, bs = 0, bd = 1e9f; Vector2 bp = default;
	for ( int i = 0; i + 1 < a.Length; i++ ) { var r = a[i + 1] - a[i]; float l = r.Length, t = Math.Clamp( Vector2.Dot( c - a[i], r ) / (l * l), 0, 1 ); var p = a[i] + r * t; float d = (c - p).Length; if ( d < bd ) { bd = d; bp = p; bs = s + l * t; } s += l; }
	return (bp, bs);
}
Vector2 AtS( Vector2[] a, float s ) { for ( int i = 0; i + 1 < a.Length; i++ ) { float l = (a[i + 1] - a[i]).Length; if ( s <= l || i + 2 == a.Length ) return a[i] + (a[i + 1] - a[i]) * (s / l); s -= l; } return a[^1]; }

// ---------- junctions and their crossings ----------
Vector2[] Centre( string id ) => L[id].Select( q => q.p ).ToArray();
float HalfAt( string id, float s ) { var l = L[id]; for ( int i = 0; i + 1 < l.Count; i++ ) { float d = (l[i + 1].p - l[i].p).Length; if ( s <= d ) return l[i].h + (l[i + 1].h - l[i].h) * s / d; s -= d; } return l[^1].h; }
var arms = new List<(string road, string cross, float s, int dir, float half, bool signal, bool ready, int v, int h)>();	// s at the junction centre, dir +1 or -1 away from it along the road
for ( int v = 0; v < 5; v++ ) for ( int h = 0; h < 5; h++ )
{
	if ( (v is 0 or 4) && (h is 0 or 4) ) continue;	// plain bends at the four outer corners
	var a = Cross( Centre( Vs[v] ), Centre( Hs[h] ) ); var b = Cross( Centre( Hs[h] ), Centre( Vs[v] ) ); bool sig = v == 2 || h == 2, cf = v == 2 && h == 2; float hv = HalfAt( Vs[v], a.s ), hh = HalfAt( Hs[h], b.s );
	if ( h > 0 || v == 2 ) arms.Add( (Vs[v], Hs[h], a.s, -1, hh, sig, cf, v, h) ); if ( h < 4 ) arms.Add( (Vs[v], Hs[h], a.s, 1, hh, sig, false, v, h) );
	if ( v > 0 || h == 2 ) arms.Add( (Hs[h], Vs[v], b.s, -1, hv, sig, false, v, h) ); if ( v < 4 || h == 2 ) arms.Add( (Hs[h], Vs[v], b.s, 1, hv, sig, cf, v, h) );
}
// crossing centre beyond the edge of the road being joined; two sit closer in because the pavement of downtown.cs starts there
float XC( string road, string cross, int dir ) => road == "civic" && cross == "canal" && dir > 0 || road == "foundry" && cross == "union" && dir < 0 ? 1.8f : 4.1f;
(Vector2 p, Vector2 d) OnRoad( string id, float s, int dir ) { var c = Centre( id ); var p = AtS( c, s ); var q = (AtS( c, s + .5f ) - AtS( c, s - .5f )).Normal * dir; return (p, q); }
var ramps = new List<(Vector2 p, float half, bool car)>();
foreach ( var e in entrances ) ramps.Add( (new Vector2( e.x, e.y ), e.half, true) );
foreach ( var a in arms ) { float s = a.s + a.dir * (a.half + XC( a.road, a.cross, a.dir )); var (p, d) = OnRoad( a.road, s, a.dir ); if ( a.ready ) p = a.road == "civic" ? new Vector2( -330, -174.9f ) : AtS( Centre( "foundry" ), Near( Centre( "foundry" ), new Vector2( -316.6f, -189 ) ).s ); float h = HalfAt( a.road, s ); foreach ( int k in new[] { -1, 1 } ) ramps.Add( (p + Left( d ) * k * (h + .1f), 1.2f, false) ); }

// ---------- kerb and pavement along a chain of road sides ----------
float Top = 43.15f;
// outside the city square the roads climb away, and the pavement goes with them
float TopAt( string c, Vector2 k, float ez ) { if ( c.Length != 2 ) return Top; float o = MathF.Max( MathF.Max( -531.5f - k.x, k.x + 128.5f ), MathF.Max( k.y - 11.5f, -398.5f - k.y ) ); return Top + (ez + .13f - Top) * Math.Clamp( o / 3.4f, 0, 1 ); }
 var kerbs = new Dictionary<string, List<(Vector3 k, Vector2 d, Vector2 b, float ez)>>(); var occ = new Dictionary<string, List<(float s, float half)>>(); var sidesOf = new List<(string chain, string road, bool back, float s0, float s1)>();
void Chain( string name, (string id, bool back)[] sides, bool closed, float width, Func<int, float> radius, Vector2? from = null, Vector2? to = null, float[] rings = null, Func<Vector2, float, float> lift = null )
{
	area = name; int n = sides.Length; var A = sides.Select( q => Edge( q.id, q.back, 0 ) ).ToArray(); var W = sides.Select( q => Edge( q.id, q.back, width ) ).ToArray();
	var raw = new List<(Vector2 k, Vector2 d, Vector2 b, float ez)>(); var corner = new (float s0, float s1, List<(Vector2, Vector2, Vector2, float)> arc, Vector2 c)[n]; float EZ( Vector2 k, Vector2 d ) { foreach ( float o in new[] { .06f, .35f, .9f } ) { var q = k - d * o; float z = RoadZ( q.x, q.y ); if ( !float.IsNaN( z ) ) return z; } return 43.03f; }
	for ( int i = 0; i < (closed ? n : n - 1); i++ )
	{
		int j = (i + 1) % n; float R = radius( i ); var da = (A[i][^1] - A[i][0]).Normal; var db = (A[j][^1] - A[j][0]).Normal; bool left = da.x * db.y - da.y * db.x > 0; float sg = left ? 1 : -1;
		var cen = Cross( Edge( sides[i].id, sides[i].back, R * sg ), Edge( sides[j].id, sides[j].back, R * sg ) ).p; var ta = Near( A[i], cen ); var tb = Near( A[j], cen ); var C = Cross( W[i], W[j] ).p; float r0 = (ta.p - cen).Length, r1 = (tb.p - cen).Length;
		float Ang( Vector2 v ) => MathF.Atan2( v.y, v.x ); float a0 = Ang( ta.p - cen ), a1 = Ang( tb.p - cen ), am = Ang( left ? C - cen : C - cen ); void Wrap( ref float a, float re ) { while ( (a - re) * sg < 0 ) a += MathF.Tau * sg; while ( (a - re) * sg > MathF.Tau ) a -= MathF.Tau * sg; } Wrap( ref a1, a0 );
		if ( R <= width ) am = (a0 + a1) / 2; else Wrap( ref am, a0 ); if ( !left || (am - a0) * sg > (a1 - a0) * sg ) am = (a0 + a1) / 2;
		var arc = new List<(Vector2, Vector2, Vector2, float)>(); var na = (ta.p - cen).Normal; float ea = EZ( ta.p, -na * sg ), eb = EZ( tb.p, -(tb.p - cen).Normal * sg ); const int m = 10;
		for ( int q = 0; q <= m; q++ )
		{
			float t = q / (float)m, an = q <= m / 2 ? a0 + (am - a0) * q / (m / 2) : am + (a1 - am) * (q - m / 2) / (m / 2); var u = new Vector2( MathF.Cos( an ), MathF.Sin( an ) ); var k = cen + u * (r0 + (r1 - r0) * t); var d = -u * sg; Vector2 b;
			if ( !left ) b = cen + u * (r0 + (r1 - r0) * t + width); else if ( R <= width || q == m / 2 ) b = C; else { var other = q < m / 2 ? W[i] : W[j]; try { b = Cross( new[] { k, cen + (cen - k) * .5f }, other ).p; } catch { b = C; } }
			arc.Add( (k, d, b, ea + (eb - ea) * t) );
		}
		corner[i] = (ta.s, tb.s, arc, C);
		// carriageway under the rounded corner
		B( "asphalt" ); var pts = arc.Select( q => V3( q.Item1.x, q.Item1.y, q.Item4 - .002f ) ).ToList();
		if ( left ) { var o = Cross( Edge( sides[i].id, sides[i].back, -.5f ), Edge( sides[j].id, sides[j].back, -.5f ) ).p; var tip = V3( o.x, o.y, MathF.Min( ea, eb ) - .014f ); float tz = RoadZ( o.x, o.y ); if ( !float.IsNaN( tz ) ) tip.z = MathF.Min( tz, MathF.Max( ea, eb ) + .02f ) - .012f; Vector3 F( int q, float u ) { var v = Vector3.Lerp( tip, pts[q] + V3( arc[q].Item2.x, arc[q].Item2.y, 0 ) * .1f, u ); if ( MathF.Abs( ea - eb ) > .1f || name is "SE" or "SW" ) v.z = MathF.Max( v.z, MathF.Min( v.z + .3f, Ground( v.x, v.y ) + .03f ) ); return v; }
			for ( int q = 0; q < m; q++ ) { Up( ASPH, tip, F( q, .5f ), F( q + 1, .5f ) ); Up( ASPH, F( q, .5f ), F( q, 1 ), F( q + 1, 1 ), F( q + 1, .5f ) ); } }
		else { var tip = V3( cen.x, cen.y, MathF.Max( ea, eb ) + .069f ); for ( int q = 0; q < m; q++ ) Up( ASPH, tip, pts[q], pts[q + 1] ); }
	}
	var span = new List<(int a, int b)>();
	for ( int i = 0; i < n; i++ )
	{
		int first = raw.Count; float s0 = i > 0 ? corner[i - 1].s1 : closed ? corner[n - 1].s1 : from is Vector2 f ? Near( A[i], f ).s : 0, total = 0; for ( int q = 0; q + 1 < A[i].Length; q++ ) total += (A[i][q + 1] - A[i][q]).Length; float s1 = i < n - 1 || closed ? corner[i].s0 : to is Vector2 g ? Near( A[i], g ).s : total;
		var ss = new List<float> { s0, s1 }; float run = 0; for ( int q = 0; q + 1 < A[i].Length; q++ ) { if ( run > s0 + .05f && run < s1 - .05f ) ss.Add( run ); run += (A[i][q + 1] - A[i][q]).Length; }
		if ( s1 - s0 > 6 ) { ss.Add( s0 + 1.2f ); ss.Add( s1 - 1.2f ); } ss.Sort();
		foreach ( float s in ss )
		{
			var k = AtS( A[i], s ); var d = Left( (AtS( A[i], s + .2f ) - AtS( A[i], s - .2f )).Normal ); var b = Near( W[i], k ).p; if ( (b - k).Length > width + .5f ) b = k + d * width;
			if ( (i > 0 || closed) ) { var c0 = corner[(i + n - 1) % n].c; var t = new Vector2( d.y, -d.x ); if ( (s - s0) < 3 && radius( (i + n - 1) % n ) <= width && Vector2.Dot( b - c0, t ) < 0 ) b = c0; }
			if ( (i < n - 1 || closed) ) { var c1 = corner[i].c; var t = new Vector2( d.y, -d.x ); if ( (s1 - s) < 3 && radius( i ) <= width && Vector2.Dot( b - c1, t ) > 0 ) b = c1; }
			raw.Add( (k, d, b, EZ( k, d )) );
		}
		span.Add( (first, raw.Count - 1) ); if ( i < n - 1 || closed ) raw.AddRange( corner[i].arc.Skip( 1 ).Take( 9 ) );
	}
	if ( closed ) raw.Add( raw[0] );
	// arc length along the kerb, then extra stations for the slab grid and the ramps
	var at = new float[raw.Count]; for ( int i = 1; i < raw.Count; i++ ) at[i] = at[i - 1] + (raw[i].k - raw[i - 1].k).Length; float len = at[^1];
	for ( int i = 0; i < n; i++ ) sidesOf.Add( (name, sides[i].id, sides[i].back, at[span[i].a], at[span[i].b]) );
	(Vector2 k, Vector2 d, Vector2 b, float ez) Ev( float s ) { int i = Array.BinarySearch( at, s ); if ( i < 0 ) i = ~i - 1; i = Math.Clamp( i, 0, raw.Count - 2 ); float t = at[i + 1] - at[i] < 1e-4f ? 0 : Math.Clamp( (s - at[i]) / (at[i + 1] - at[i]), 0, 1 ); var p = raw[i]; var q = raw[i + 1]; return (p.k + (q.k - p.k) * t, (p.d + (q.d - p.d) * t).Normal, p.b + (q.b - p.b) * t, p.ez + (q.ez - p.ez) * t); }
	var my = new List<(float s, float half, bool car)>(); foreach ( var r in ramps ) { float bd = 2.6f, bs = 0; for ( int i = 0; i + 1 < raw.Count; i++ ) { var e = raw[i + 1].k - raw[i].k; float l = e.Length; if ( l < 1e-4f ) continue; float t = Math.Clamp( Vector2.Dot( r.p - raw[i].k, e ) / (l * l), 0, 1 ), dd = (raw[i].k + e * t - r.p).Length; if ( dd < bd ) { bd = dd; bs = at[i] + l * t; } } if ( bd < 2.6f ) my.Add( (bs, r.half, r.car) ); } occ[name] = my.Select( r => (r.s, r.half + (r.car ? 1.5f : 1f)) ).ToList();
	float Drop( float s ) { float d = 0; foreach ( var r in my ) { float o = MathF.Abs( s - r.s ); if ( closed ) o = MathF.Min( o, len - o ); d = MathF.Max( d, Math.Clamp( 1 - (o - r.half) / .9f, 0, 1 ) ); } return d; }
	(bool on, bool car) Flat( float s ) { foreach ( var r in my ) { float o = MathF.Abs( s - r.s ); if ( closed ) o = MathF.Min( o, len - o ); if ( o < r.half ) return (true, r.car); } return (false, false); }
	var stations = new List<float>( at ); for ( float s = 6; s < len; s += 6 ) stations.Add( s ); foreach ( var r in my ) foreach ( float o in new[] { -r.half - .9f, -r.half, r.half, r.half + .9f } ) { float s = r.s + o; if ( closed ) s = (s + len) % len; if ( s > 0 && s < len ) stations.Add( s ); }
	stations.Sort(); var ord = new List<float>(); if ( name.Length == 2 ) { stations = stations.Concat( Enumerable.Range( 0, (int)(len / 2) ).Select( i => i * 2f ).Where( s => TopAt( name, Ev( s ).k, 0 ) != Top ) ).OrderBy( s => s ).ToList(); } foreach ( float s in stations ) if ( ord.Count == 0 || s - ord[^1] > .02f ) ord.Add( s );
	rings ??= new[] { .16f, 1.15f };
	Vector3 Pt( float s, int ring ) { var e = Ev( s ); float z0 = TopAt( name, e.k, e.ez ); float r = ring < 0 ? 0 : rings[Math.Min( ring, rings.Length - 1 )]; if ( ring >= rings.Length ) return V3( e.b.x, e.b.y, (name.Length == 2 ? MathF.Max( z0, MathF.Min( z0 + .6f, Ground( e.b.x, e.b.y ) + .05f ) ) : z0) + (lift?.Invoke( e.k, width ) ?? 0) ); var p = e.k + e.d * r; float up = z0 + (lift?.Invoke( e.k, r ) ?? 0); if ( ring > 0 && name.Length == 2 ) up = MathF.Max( up, MathF.Min( up + .6f, Ground( p.x, p.y ) + .05f ) ); if ( ring < 1 ) up = Mix( MathF.Min( up, e.ez + .17f ), e.ez + .02f + r * .05f, Drop( s ) ); return V3( p.x, p.y, up ); }
	bool core = name is "C2R1" or "C2R2" or "C2R3" or "C3R1" or "C3R2" or "C3R3" or "C4R2" or "C4R3" or "C2R4" or "C3R4"; var rnd = new Random( name.GetHashCode() & 0 + name[1] * 31 + name[^1] );
	for ( int i = 0; i + 1 < ord.Count; i++ )
	{
		float a = ord[i], b = ord[i + 1], mid = (a + b) / 2; var ea = Ev( a ); var eb = Ev( b ); var (flat, car) = Flat( mid ); var ka = Pt( a, -1 ); var kb = Pt( b, -1 );
		B( "kerb" ); Quad( WALK, V3( ka.x, ka.y, ea.ez - .15f ), V3( kb.x, kb.y, eb.ez - .15f ), kb, ka ); Up( WALK, ka, kb, Pt( b, 0 ), Pt( a, 0 ) );
		B( flat && !car ? "tactile" : core && !flat ? "paver" : "walkdark" ); Up( core && !flat ? PAVER : WALK, Pt( a, 0 ), Pt( b, 0 ), Pt( b, 1 ), Pt( a, 1 ) );
		B( flat && car ? "walkdark" : "walk" ); for ( int r = 1; r < rings.Length; r++ ) Up( WALK, Pt( a, r ), Pt( b, r ), Pt( b, r + 1 ), Pt( a, r + 1 ) );
		var ba = Pt( a, 9 ); var bb = Pt( b, 9 ); if ( (ba - bb).Length > .02f ) { B( "walk" ); Quad( WALK, bb - Vector3.Up * .35f, ba - Vector3.Up * .35f, ba, bb ); }
		// gutter pan
		B( "gutter" ); Vector3 Gu( (Vector2 k, Vector2 d, Vector2 b, float ez) e, float r ) { var p = e.k - e.d * r; float z = RoadZ( p.x, p.y ); return V3( p.x, p.y, (float.IsNaN( z ) ? e.ez : MathF.Max( z, e.ez )) + .008f ); } Up( WALK, Gu( ea, -.01f ), Gu( eb, -.01f ), Gu( eb, .28f ), Gu( ea, .28f ) );
		// joint lines along the pavement
		B( "joint" ); int last = rings.Length - 1; void Line( Vector3 p, Vector3 q ) { var e = q - p; if ( e.Length < .1f ) return; var sd = new Vector3( -e.y, e.x, 0 ).Normal * .007f; var up = Vector3.Up * .005f; Up( PLAIN, p - sd + up, q - sd + up, q + sd + up, p + sd + up ); }
		Vector3 Across( float s, float t ) => Vector3.Lerp( Pt( s, last ), Pt( s, 9 ), t ); if ( !core ) Line( Pt( a, 1 ), Pt( b, 1 ) ); if ( rings.Length == 2 ) Line( Across( a, .5f ), Across( b, .5f ) );
	}
	// cross joints every 1.5 m, kerb stones every 1.8 m, a few relaid slabs
	{
		int last = rings.Length - 1; for ( float s = .75f; s < len - .1f; s += 1.5f )
		{
			var p = Pt( s, last ); var q = Pt( s, 9 ); var e = q - p; if ( e.Length < .4f ) continue; var up = Vector3.Up * .005f; B( "joint" ); void J( Vector3 g, Vector3 h ) { var c = h - g; var sd = new Vector3( -c.y, c.x, 0 ).Normal * .007f; Up( PLAIN, g - sd + up, h - sd + up, h + sd + up, g + sd + up ); } J( p, q ); if ( last == 2 ) J( Pt( s, 1 ), p );
			if ( rnd.NextDouble() < .07 && s + 1.5f < len && (V2( Pt( s + 1.5f, 9 ) - q )).Length > 1.2f && last == 1 ) { var p1 = Pt( s + 1.5f, last ); var q1 = Pt( s + 1.5f, 9 ); bool inner = rnd.NextDouble() < .5; float t0 = inner ? 0 : .5f, t1 = inner ? .5f : 1; var lf = Vector3.Up * .0025f; B( "slab" ); Up( WALK, Vector3.Lerp( p, q, t0 ) + lf, Vector3.Lerp( p1, q1, t0 ) + lf, Vector3.Lerp( p1, q1, t1 ) + lf, Vector3.Lerp( p, q, t1 ) + lf ); }
		}
		for ( float s = .3f; s < len - .05f; s += 1.8f ) { if ( Drop( s ) > 0 ) continue; var p = Pt( s, -1 ); var q = Pt( s, 0 ); var ev = Ev( s ); var sd = new Vector3( -ev.d.y, ev.d.x, 0 ) * .005f; var up = Vector3.Up * .003f; var o = V3( ev.d.x, ev.d.y, 0 ) * -.003f; B( "joint" ); Up( PLAIN, p - sd + up + o, q - sd + up, q + sd + up, p + sd + up + o ); var lo = p.WithZ( ev.ez ); Quad( PLAIN, lo - sd * -1 + o, lo - sd + o, p - sd + up + o, p + sd + up + o ); }
	}
	if ( !closed && name != "C3R2" ) foreach ( float s in new[] { 0f, len } )
	{
		B( "walk" ); for ( int g = -1; g < rings.Length; g++ ) { var p = Pt( s, g ); var q = Pt( s, g + 1 ); if ( s > 0 ) (p, q) = (q, p); Quad( WALK, q - Vector3.Up * .5f, p - Vector3.Up * .5f, p, q ); }
	}
	var list = new List<(Vector3, Vector2, Vector2, float)>(); for ( float s = 0; s < len; s += .5f ) { var e = Ev( s ); list.Add( (V3( e.k.x, e.k.y, Pt( s, -1 ).z ), e.d, e.b, e.ez) ); } kerbs[name] = list;
}
for ( int c = 0; c < 4; c++ ) for ( int r = 0; r < 4; r++ )
{
	cancellationToken.ThrowIfCancellationRequested();
	var sides = new[] { (Hs[r + 1], false), (Vs[c + 1], true), (Hs[r], true), (Vs[c], false) };
	if ( c == 2 && r == 1 )
	{	// downtown.cs owns the Foundry side to x -236.6 and the Civic side from y -99 to the corner: start and stop there, and ease its levels into 43.15
		// (the narrow pavement of downtown.cs from x -263.6 to -236.6 is covered 6 mm above its top)
		var seam = scene.Trace.Ray( V3( -324.3f, -101, 44 ) * U, V3( -324.3f, -101, 42.5f ) * U ).Run(); float sl = seam.Hit ? Math.Clamp( seam.EndPosition.z / U + .003f - Top, 0, .12f ) : .087f;
		float Ease( Vector2 k, float d ) { float a = Math.Clamp( 1 - (k.x + 236.6f) / 2.4f, 0, 1 ) * (k.y < -150 ? 1 : 0), b = Math.Clamp( 1 - (k.y + 99) / 3f, 0, 1 ) * (k.x < -320 ? 1 : 0); return a * (d >= 4 ? 0 : .03f + .0154f * d) + b * (d >= 4 ? 0 : sl - sl / 2.84f * MathF.Min( d, 2.84f )); }
		Chain( "C3R2", sides, false, 4.5f, i => i == 2 ? 4f : 5f, new Vector2( -263.38f, -178 ), new Vector2( -324.4f, -99 ), new[] { .16f, 1.15f, 2.6f }, Ease );
	}
	else Chain( $"C{c + 1}R{r + 1}", sides, true, 4.5f, i => 5f );
}
{	// fill behind the narrow pavements of downtown.cs up to the building line
	area = "C3R2"; B( "walk" );
	{	// ease the step where the alley crossover of downtown.cs meets the raised pavement
		Vector2 X( float x, float o ) => Cross( Edge( "foundry", false, o ), new[] { new Vector2( x, -200 ), new Vector2( x, -160 ) } ).p; float[] xs = { -266.2f, -265.6f, -265f, -264.4f, -263.9f, -263.36f }, os = { 0, .16f, .65f, 1.15f, 1.9f, 2.6f, 3.6f, 4.45f };
		float Hi( float o ) => o < .01f ? kerbs["C3R2"][0].k.z : Top + (o <= 2.6f ? .03f + .0154f * o : .07f * (4.5f - o) / 1.9f);
		Vector3 W( int i, int j ) { var q = X( xs[i], os[j] ); q.y = MathF.Min( q.y, -174.02f ); var h = scene.Trace.Ray( V3( q.x, q.y + (j == 0 ? .03f : 0), 43.8f ) * U, V3( q.x, q.y + (j == 0 ? .03f : 0), 42.5f ) * U ).Run(); float g = h.Hit ? h.EndPosition.z / U : 43.04f, u = i / (xs.Length - 1f), hi = Hi( os[j] ); return V3( q.x, q.y, i == xs.Length - 1 ? hi : MathF.Max( Mix( MathF.Min( g, hi ), hi, u ), MathF.Min( g, 43.3f ) ) + .004f ); }
		for ( int i = 0; i + 1 < xs.Length; i++ ) for ( int j = 0; j + 1 < os.Length; j++ ) Up( WALK, W( i, j ), W( i + 1, j ), W( i + 1, j + 1 ), W( i, j + 1 ) );
		B( "kerb" ); for ( int i = 0; i + 1 < xs.Length; i++ ) { var a = W( i, 0 ); var b = W( i + 1, 0 ); Quad( WALK, a.WithZ( 42.85f ), b.WithZ( 42.85f ), b, a ); } B( "walk" );
	}
	for ( float y = -147.8f; y < -99.1f; y += 6.1f ) Up( WALK, V3( -320.9f, y, 43.13f ), V3( -319.9f, y, 43.15f ), V3( -319.9f, y + 6.1f, 43.15f ), V3( -320.9f, y + 6.1f, 43.13f ) );
}
Chain( "NW", new[] { ("foundry", true), ("mill", true), ("depot", false), ("civic", true) }.Select( ( q, i ) => i == 0 ? ("foundry", false) : q ).ToArray(), false, 3f, i => 5f, new Vector2( -566, -276 ), new Vector2( -346, 44 ) );
Chain( "NE", new[] { ("civic", false), ("depot", false), ("exchange", false), ("foundry", false) }, false, 3f, i => 5f, new Vector2( -332, 44 ), new Vector2( -92, -176 ) );
Chain( "SE", new[] { ("foundry", true), ("exchange", false), ("granite", true), ("throat", false) }, false, 3f, i => i == 2 ? 4f : 5f, new Vector2( -92, -192 ), new Vector2( -321, -406.5f ) );
Chain( "SW", new[] { ("throat", true), ("granite", true), ("mill", true), ("foundry", true) }, false, 3f, i => i == 0 ? 4f : 5f, new Vector2( -326, -408 ), new Vector2( -564, -286 ) );
{	// paved mouth of Blackpine Road, running out into the dirt
	area = "SE"; B( "asphalt" ); var q = roads["throat"].p; var d = roads["throat"].t; Vector3 G( int i, float o ) => V3( q[i].x - d[i].y * o, q[i].y + d[i].x * o, q[i].z ); for ( int i = 1; i + 1 < q.Length; i++ ) foreach ( var (a, b) in new[] { (-2.6f, 0f), (0f, 2.6f) } ) Up( ASPH, G( i, a ), G( i, b ), G( i + 1, b ), G( i + 1, a ) );
}

cancellationToken.ThrowIfCancellationRequested();

// ---------- helpers from downtown.cs ----------
(Vector3 o, Vector3 u, Vector3 n) Fr( float x, float y, float nx, float ny ) => (new Vector3( x, y, 0 ), new Vector3( -ny, nx, 0 ), new Vector3( nx, ny, 0 ));
Vector3 At( (Vector3 o, Vector3 u, Vector3 n) f, float a, float d, float z ) => f.o + f.u * a + f.n * d + Vector3.Up * z;
void FQ( (Vector3 o, Vector3 u, Vector3 n) f, string m, params Vector3[] q )
{
	float r = repeat.GetValueOrDefault( m, 3.2512f ), ou = Vector3.Dot( f.o, f.u ), on = Vector3.Dot( f.o, f.n ); var k = Vector3.Cross( q[1] - q[0], q[2] - q[0] ); float x = MathF.Abs( k.x ), y = MathF.Abs( k.y ), z = MathF.Abs( k.z );
	Face( m, q.Select( p => At( f, p.x, p.y, p.z ) ).ToArray(), q.Select( p => z >= x && z >= y ? new Vector2( p.x + ou, p.y + on ) / r : y >= x ? new Vector2( p.x + ou, -p.z ) / r : new Vector2( p.y + on, -p.z ) / r ).ToArray() );
}
void OB( (Vector3 o, Vector3 u, Vector3 n) f, string m, float a0, float a1, float d0, float d1, float z0, float z1, bool bottom = true )
{
	FQ( f, m, V3( a0, d1, z0 ), V3( a1, d1, z0 ), V3( a1, d1, z1 ), V3( a0, d1, z1 ) ); FQ( f, m, V3( a1, d0, z0 ), V3( a0, d0, z0 ), V3( a0, d0, z1 ), V3( a1, d0, z1 ) );
	FQ( f, m, V3( a1, d1, z0 ), V3( a1, d0, z0 ), V3( a1, d0, z1 ), V3( a1, d1, z1 ) ); FQ( f, m, V3( a0, d0, z0 ), V3( a0, d1, z0 ), V3( a0, d1, z1 ), V3( a0, d0, z1 ) );
	FQ( f, m, V3( a0, d1, z1 ), V3( a1, d1, z1 ), V3( a1, d0, z1 ), V3( a0, d0, z1 ) ); if ( bottom ) FQ( f, m, V3( a0, d0, z0 ), V3( a1, d0, z0 ), V3( a1, d1, z0 ), V3( a0, d1, z0 ) );
}
void Tube( string m, Vector3 a, Vector3 b, float r0, float r1 = -1, int seg = 10, bool caps = true )
{
	if ( r1 < 0 ) r1 = r0; var f = (b - a).Normal; var up = MathF.Abs( f.z ) > .9f ? Vector3.Forward : Vector3.Up; var r = Vector3.Cross( f, up ).Normal; var w = Vector3.Cross( r, f ).Normal; float len = (b - a).Length, rep = repeat.GetValueOrDefault( m, 3.25f );
	Vector3 P( Vector3 o, float rad, int i ) { float t = i * MathF.Tau / seg; return o + (r * MathF.Cos( t ) + w * MathF.Sin( t )) * rad; }
	float circ = MathF.Tau * MathF.Max( r0, r1 );
	for ( int i = 0; i < seg; i++ ) { float u0 = circ * i / seg / rep, u1 = circ * (i + 1) / seg / rep; Face( m, new[] { P( a, r0, i + 1 ), P( a, r0, i ), P( b, r1, i ), P( b, r1, i + 1 ) }, new Vector2[] { new( u1, 0 ), new( u0, 0 ), new( u0, -len / rep ), new( u1, -len / rep ) } ); }
	if ( caps ) Face( m, Enumerable.Range( 0, seg ).Select( i => P( b, r1, seg - i ) ).ToArray() );
}
void Lathe( string m, Vector3 c, int seg, params (float r, float z)[] p ) { for ( int i = 0; i + 1 < p.Length; i++ ) Tube( m, c + Vector3.Up * p[i].z, c + Vector3.Up * p[i + 1].z, p[i].r, p[i + 1].r, seg, i + 2 == p.Length ); }
GameObject textRoot = new GameObject( true, "Lettering" ); textRoot.Parent = root; int texts = 0;
void Text( string s, Vector3 at, Vector3 outward, float cap, Color c, int weight = 600 )
{
	var g = new GameObject( true, "Sign " + s ); g.Parent = textRoot; g.WorldPosition = at * U; g.WorldRotation = Rotation.LookAt( -outward, Vector3.Up ); var t = g.Components.Create<TextRenderer>();
	var sc = t.TextScope; sc.Text = s; sc.FontName = "Poppins"; sc.FontWeight = weight; sc.FontSize = 96; sc.TextColor = c; t.TextScope = sc; t.Scale = cap * U / (.7f * 96); texts++;
}
var names = new Dictionary<string, string> { ["mill"] = "Mill Ave", ["capitol"] = "Capitol Ave", ["civic"] = "Civic Ave", ["union"] = "Union Ave", ["exchange"] = "Exchange Ave", ["depot"] = "Depot St", ["canal"] = "Canal St", ["foundry"] = "Foundry St", ["market"] = "Market St", ["granite"] = "Granite St" };
GameObject Group( string n ) { var g = new GameObject( true, n ); g.Parent = root; return g; }
var ink = new Color( .05f, .05f, .05f ); Vector3 D3( Vector2 v ) => new( v.x, v.y, 0 );

// ---------- road paint ----------
Vector3 Road( Vector2 p, float up ) { float z = RoadZ( p.x, p.y ); return V3( p.x, p.y, (float.IsNaN( z ) ? 43.07f : z) + up ); }
void Mark( Vector2 p, Vector2 d, string m, float up, params (float o, float a)[] q ) { var l = Left( d ); Up( m, q.Select( v => Road( p + d * v.a + l * v.o, up ) ).ToArray() ); }
void Bar2( Vector2 p, Vector2 d, float o0, float o1, float a0, float a1 ) => Mark( p, d, PLAIN, .021f, (o0, a0), (o1, a0), (o1, a1), (o0, a1) );
var stops = new List<(Vector2 p, Vector2 face)>();
foreach ( var a in arms )
{
	area = $"J{a.v / 2}{a.h / 2}"; if ( a.ready ) continue; float xc = XC( a.road, a.cross, a.dir ); var (c, d) = OnRoad( a.road, a.s + a.dir * (a.half + xc), a.dir ); float h = HalfAt( a.road, a.s + a.dir * (a.half + xc) ) - .34f;
	bool edgeRoad = a.road is "mill" or "exchange" or "depot" or "granite", ends = (a.cross is "mill" or "exchange" or "depot" or "granite") && !(a.v == 2 && a.h == 0) && a.h != 2, free = edgeRoad && !a.signal; if ( free && a.dir > 0 ) continue; B( "paint" );
	if ( a.signal || free ) for ( int k = 0; k < 5; k++ ) foreach ( int s in new[] { -1, 1 } ) { float o = .32f + k * 1.0f; if ( o + .5f < h + .1f ) Bar2( c, d, s * o, s * (o + .5f), -1.4f, 1.4f ); }
	else foreach ( int s in new[] { -1, 1 } ) foreach ( float x in new[] { -1.35f, 1.35f } ) Bar2( c, d, 0, s * h, x - .15f, x + .15f );
	if ( free ) continue;
	Bar2( c, d, .3f, h, 2.5f, 2.95f );
	if ( xc > 3 )
	{	// lane arrow, pointing into the junction; T junctions get a left-and-right arrow
		var (p, d2) = OnRoad( a.road, a.s + a.dir * (a.half + xc + 7.5f), a.dir ); var q = p + Left( d2 ) * (HalfAt( a.road, a.s ) * .5f); d2 = -d2; const float e = .021f;
		if ( !ends ) { Mark( q, d2, PLAIN, e, (-.08f, -1.6f), (.08f, -1.6f), (.08f, .7f), (-.08f, .7f) ); Mark( q, d2, PLAIN, e, (-.32f, .7f), (.32f, .7f), (0, 1.7f) ); }
		else Mark( q, d2, PLAIN, e, (-.08f, -1.6f), (.08f, -1.6f), (.08f, .42f), (-.08f, .42f) );
		foreach ( int s in ends ? new[] { -1, 1 } : new[] { a.v % 2 == 0 ? -1 : 1 } ) { Mark( q, d2, PLAIN, e, (s * .08f, -.2f), (s * .55f, .22f), (s * .55f, .42f), (s * .08f, 0) ); Mark( q, d2, PLAIN, e, (s * .55f, -.02f), (s * .55f, .66f), (s * 1.05f, .32f) ); }
	}
	if ( !a.signal ) stops.Add( (c + d * 3.1f + Left( d ) * (h + 1f), d) );
}

// ---------- kerb lookup and free space ----------
(Vector3 k, Vector2 d, Vector2 b, float ez) K( string c, float s ) { var l = kerbs[c]; float L0 = l.Count * .5f; s = ((s % L0) + L0) % L0; int i = Math.Min( (int)(s * 2), l.Count - 1 ), j = Math.Min( i + 1, l.Count - 1 ); float t = s * 2 - i; var p = l[i]; var q = l[j]; return (p.k + (q.k - p.k) * t, (p.d + (q.d - p.d) * t).Normal, p.b + (q.b - p.b) * t, p.ez); }
Vector3 In( string c, float s, float inset ) { var k = K( c, s ); return V3( k.k.x + k.d.x * inset, k.k.y + k.d.y * inset, TopAt( c, V2( k.k ), k.ez ) + (c == "C3R2" && k.k.y < -170 && k.k.x < -236 ? .05f : 0) ); }
bool Clear( string c, float s, float half ) => !occ[c].Any( o => MathF.Abs( o.s - s ) < o.half + half );
bool Take( string c, ref float s, float half, float lo, float hi, float roam = 2.5f ) { for ( float o = 0; o <= roam; o += .25f ) foreach ( int g in new[] { 1, -1 } ) { float x = s + o * g; if ( x - half >= lo && x + half <= hi && Clear( c, x, half ) ) { occ[c].Add( (x, half) ); s = x; return true; } } return false; }
(string c, float s, float dist) Nearest( Vector2 p ) { string bc = ""; float bs = 0, bd = 1e9f; foreach ( var (c, l) in kerbs ) for ( int i = 0; i < l.Count; i++ ) { float d = (V2( l[i].k ) - p).Length; if ( d < bd ) { bd = d; bc = c; bs = i * .5f; } } return (bc, bs, bd); }
float Yaw( Vector2 v ) => MathF.Atan2( v.y, v.x ) * 57.29578f;
{ var l = kerbs["C3R2"]; for ( int i = 0; i < l.Count; i++ ) if ( l[i].k.x < -236 && l[i].k.y < -170 ) occ["C3R2"].Add( (i * .5f, .4f) ); }	// already furnished by downtown.cs

// doors that other blocks have already hung near the pavement stay clear; trees also keep off large lettering
var noTree = kerbs.Keys.ToDictionary( k => k, k => new List<(float s, float half)>() ); int doorsSeen = 0;
void Avoid( Vector3 at, float half, bool all ) { var p = V2( at ); foreach ( var (c, l) in kerbs ) { int b = -1; float bd = 9; for ( int i = 0; i < l.Count; i++ ) { float d = (V2( l[i].k ) - p).Length; if ( d < bd && Vector2.Dot( p - V2( l[i].k ), l[i].d ) > 3 ) { bd = d; b = i; } } if ( b >= 0 ) { if ( all ) { occ[c].Add( (b * .5f, half) ); doorsSeen++; } else noTree[c].Add( (b * .5f, half) ); } } }
foreach ( var d in scene.GetAllComponents<Sandbox.Mapping.Door>() ) { var at = d.WorldPosition / U; if ( d.GameObject.Root != root && at.z > 42.8f && at.z < 45.5f && at.x > -530 && at.x < -128 && at.y > -392 && at.y < 12 ) Avoid( at, 1f, true ); }
foreach ( var x in scene.GetAllComponents<TextRenderer>() ) { var at = x.WorldPosition / U; if ( x.GameObject.Root != root && x.Scale * .7f * x.TextScope.FontSize / U > .34f && at.z > 43.4f && at.z < 51 && at.x > -530 && at.x < -128 && at.y > -392 && at.y < 12 ) Avoid( at, Math.Clamp( x.TextScope.Text.Length * x.Scale * .7f * x.TextScope.FontSize / U * .32f, 1.2f, 4.5f ), false ); }

for ( int i = 0; i < 8; i++ ) Avoid( V3( -392.8f + i * 5.4f, -280.5f, 43 ), 1.6f, true );	// Market Street lock-ups

// ---------- signals ----------
int signals = 0; var sigObjects = Group( "Junction models" );
void Head( Vector3 top, Vector3 face, int lit )
{
	var f = (V3( top.x, top.y, 0 ) + face * .1f, V3( -face.y, face.x, 0 ), face); B( "black" ); OB( f, METAL, -.17f, .17f, -.1f, .1f, top.z - 1.08f, top.z ); OB( f, METAL, -.28f, .28f, -.115f, -.1f, top.z - 1.2f, top.z + .12f ); var r = V3( -face.y, face.x, 0 );
	for ( int i = 0; i < 3; i++ ) { var c = V3( top.x, top.y, top.z - .19f - i * .35f ) + face * .2f; B( i != lit ? "darkpipe" : i == 0 ? "red" : i == 1 ? "amber" : "green" ); Face( i == lit ? EMIT : METAL, Enumerable.Range( 0, 12 ).Select( j => c + (r * MathF.Cos( j * MathF.Tau / 12 ) + Vector3.Up * MathF.Sin( j * MathF.Tau / 12 )) * .125f + face * .02f ).ToArray() ); B( "darkpipe" ); for ( int j = 0; j < 6; j++ ) { float t0 = MathF.PI * (-.1f + 1.2f * j / 6), t1 = MathF.PI * (-.1f + 1.2f * (j + 1) / 6); Vector3 Q( float t, float d ) => c + (r * MathF.Cos( t ) + Vector3.Up * MathF.Sin( t )) * .15f + face * d; Face( METAL, new[] { Q( t0, 0 ), Q( t1, 0 ), Q( t1, .22f ), Q( t0, .22f ) } ); Face( METAL, new[] { Q( t0, .22f ), Q( t1, .22f ), Q( t1, 0 ), Q( t0, 0 ) } ); } }
}
void Blade( Vector3 c, Vector3 face, string s, float cap = .15f, bool both = true )
{
	float w = s.Length * cap * .47f + .12f; var f = (c.WithZ( 0 ), V3( -face.y, face.x, 0 ), face); B( "signgreen" ); OB( f, PLAIN, -w, w, -.012f, .012f, c.z - cap * 1.05f, c.z + cap * 1.05f ); Text( s, c + face * .028f + Vector3.Up * .005f, face, cap, Color.White ); if ( both ) Text( s, c - face * .028f + Vector3.Up * .005f, -face, cap, Color.White );
}
for ( int v = 0; v < 5; v++ ) for ( int h = 0; h < 5; h++ )
{
	if ( (v is 0 or 4) && (h is 0 or 4) ) continue; var here = arms.Where( a => a.v == v && a.h == h ).ToArray(); area = $"J{v / 2}{h / 2}"; bool sig = here[0].signal; var J = Cross( Centre( Vs[v] ), Centre( Hs[h] ) ).p;
	if ( sig ) foreach ( var a in here )
	{
		bool cf = v == 2 && h == 2; var (_, outd) = OnRoad( a.road, a.s + a.dir * (a.half + 5), a.dir ); var go = -outd; var right = new Vector2( go.y, -go.x ); float hv = HalfAt( a.road, a.s + a.dir * (a.half + 5) ); bool ns = MathF.Abs( go.y ) > .7f;
		if ( cf && (ns ? go.y > 0 : go.x > 0) ) continue;	// both of these are on the pole that downtown.cs already has
		var want = J + go * (a.half + 1.5f) + right * (hv + 1.5f); var (c, s, dist) = Nearest( want ); if ( c == "C3R2" && dist > 6 ) continue; var pole = In( c, s, 1.05f ); occ[c].Add( (s, .9f) ); signals++;
		var face = D3( -go ); B( "pipe" ); Lathe( METAL, pole, 12, (.2f, 0), (.2f, .06f), (.13f, .08f), (.1f, 6.4f), (.03f, 6.5f) ); float lat = Vector2.Dot( V2( pole ) - J, right ), len = lat - .5f; var dir = D3( -right ); var o = pole + Vector3.Up * 5.75f; Tube( METAL, o, o + dir * len + Vector3.Up * .35f, .075f, .04f, 10 );
		foreach ( float t in new[] { len - .35f, MathF.Max( len - 3.2f, 1.2f ) } ) Head( o + dir * t + Vector3.Up * (.35f * t / len - .15f), face, cf ? 0 : ns ? 2 : 0 );
		var sg = o + dir * 2.1f + Vector3.Up * .1f + face * .09f; B( "pipe" ); var fs = (sg.WithZ( 0 ), V3( -face.y, face.x, 0 ), face); foreach ( float x in new[] { -.55f, .55f } ) OB( fs, METAL, x - .02f, x + .02f, -.04f, -.012f, sg.z - .55f, sg.z + .04f ); Blade( sg - Vector3.Up * .36f, face, names[a.cross], .17f );
		foreach ( var pf in new[] { face, dir } ) { var f = (pole.WithZ( 0 ) + pf * .2f, V3( -pf.y, pf.x, 0 ), pf); B( "black" ); OB( f, METAL, -.22f, .22f, -.1f, .1f, 45.7f, 46.14f ); OB( f, METAL, -.07f, .07f, -.12f, .03f, 44.1f, 44.32f ); bool walk = ns == (pf == face) && !cf; B( walk ? "white" : "red" ); OB( f, EMIT, -.05f, .05f, .1f, .105f, 45.82f, 46.04f, false ); foreach ( float x in new[] { -.11f, .09f } ) OB( f, EMIT, x, x + .025f, .1f, .105f, 45.86f, 46.06f, false ); }
	}
	else
	{	// a name post on one corner, both blades readable from both sides
		var q = new Vector2( v == 0 ? 1 : -1, h == 4 ? 1 : v == 4 ? 1 : -1 ); if ( h == 0 ) q.y = -1; var (c, s, _) = Nearest( J + new Vector2( q.x * 6.5f, q.y * 6.5f ) ); var p = In( c, s, .8f ); occ[c].Add( (s, .6f) ); B( "pipe" ); Tube( METAL, p, p + Vector3.Up * 3.35f, .035f, -1, 8 );
		Blade( p + Vector3.Up * 3.02f, V3( 0, -1, 0 ), names[Hs[h]] ); Blade( p + Vector3.Up * 3.36f, V3( -1, 0, 0 ), names[Vs[v]] );
	}
}
foreach ( var (p, face) in stops ) { var (c, s, _) = Nearest( p ); foreach ( var e in ramps.Where( q => q.car ) ) { var (c2, s2, d2) = Nearest( e.p ); if ( c2 == c && d2 < 2 && MathF.Abs( s - s2 ) < e.half + .7f ) s = s2 + MathF.Sign( s - s2 ) * (e.half + .7f); } occ[c].Add( (s, .5f) ); Put( STOP, In( c, s, .65f ), Yaw( face ), sigObjects ); }

{	// stop sign and names where Blackpine Road comes out
	var (c, s, _) = Nearest( new Vector2( -321.8f, -402.4f ) ); var d = roads["throat"].t[6]; var p = In( c, s, .6f ); area = c; occ[c].Add( (s, .6f) ); Put( STOP, p, Yaw( d ), sigObjects ); B( "pipe" ); Tube( METAL, p + Vector3.Up * 2.6f, p + Vector3.Up * 3.45f, .03f, -1, 8 ); Blade( p + Vector3.Up * 3.02f, D3( d ), "Granite St" ); Blade( p + Vector3.Up * 3.36f, D3( Left( d ) ), "Blackpine Rd" );
}

// ---------- furniture ----------
var rng = new Random( 41 ); float TREE = 6.6f / (modelCache["oak_tree_3"].Bounds.Size.z / U);	// scale 1 is a tree 6.6 m tall
 var furniture = Group( "Furniture" ); var lampRoot = Group( "Lamps" ); var treeRoot = Group( "Trees" ); int lampCount = 0, trees = 0, meters = 0, shelters = 0; var lampAt = new List<Vector3>();
bool Bay( string chain, string road ) => road == "capitol" && chain[1] == '1' || road == "union" && chain[1] == '4' || road == "canal" && chain[^1] == '2' || road == "market" && chain[^1] == '3';
var shelterSides = new HashSet<string> { "C2R1 civic", "C3R3 civic", "C1R2 foundry", "C3R3 foundry", "C2R3 foundry", "C2R2 civic", "C4R4 market", "C1R4 market", "C2R1 canal", "C4R1 canal" };
void Tree( Vector3 p, Vector2 d, float scale )
{
	var f = Fr( p.x, p.y, -d.x, -d.y ); float z = p.z; B( "dirt" ); FQ( f, DIRT, V3( -.58f, .5f, z + .01f ), V3( .58f, .5f, z + .01f ), V3( .58f, -.5f, z + .01f ), V3( -.58f, -.5f, z + .01f ) );
	B( "iron" ); void Fl( float a0, float a1, float d0, float d1 ) => FQ( f, METAL, V3( a0, d1, z + .018f ), V3( a1, d1, z + .018f ), V3( a1, d0, z + .018f ), V3( a0, d0, z + .018f ) ); Fl( -.62f, .62f, .47f, .54f ); Fl( -.62f, .62f, -.54f, -.47f ); Fl( -.62f, -.55f, -.47f, .47f ); Fl( .55f, .62f, -.47f, .47f );
	for ( int i = 0; i < 9; i++ ) { float a = -.48f + i * .12f; if ( MathF.Abs( a ) > .2f ) Fl( a - .03f, a + .03f, -.47f, .47f ); else { Fl( a - .03f, a + .03f, .2f, .47f ); Fl( a - .03f, a + .03f, -.47f, -.2f ); } }
	var t = Put( "oak_tree_3", p - Vector3.Up * .04f, rng.Next( 360 ), treeRoot, scale * TREE, null, false ); var cap = t.Components.Create<CapsuleCollider>(); cap.Start = Vector3.Zero; cap.End = Vector3.Up * 60 / TREE; cap.Radius = 5 / TREE; cap.Static = true; trees++;
}
void Meter( Vector3 p, Vector2 d )
{
	var n = D3( d ); var u = D3( Left( d ) ); B( "darkpipe" ); Tube( METAL, p, p + Vector3.Up * 1.05f, .03f, -1, 6, false ); Lathe( METAL, p, 8, (.07f, 0), (.03f, .04f) );
	foreach ( int s in new[] { -1, 1 } ) { B( "darkpipe" ); var c = p + u * s * .11f + Vector3.Up * 1.02f; Lathe( METAL, c, 8, (.05f, 0), (.085f, .1f), (.09f, .26f), (.03f, .42f) ); var f = Fr( c.x, c.y, d.x, d.y ); B( "alu" ); FQ( f, METAL, V3( -.045f, .092f, c.z + .13f ), V3( .045f, .092f, c.z + .13f ), V3( .045f, .092f, c.z + .23f ), V3( -.045f, .092f, c.z + .23f ) ); }
	B( "darkpipe" ); Bar( METAL, p - u * .12f + Vector3.Up * 1.02f, p + u * .12f + Vector3.Up * 1.02f, .05f, .05f ); meters++;
}
void Hydrant( Vector3 hy, Vector2 d )
{
	B( "redpipe" ); Lathe( METAL, hy, 12, (.15f, 0), (.15f, .05f), (.105f, .06f), (.105f, .5f), (.135f, .51f), (.135f, .56f), (.105f, .66f), (.05f, .72f), (.03f, .73f), (.03f, .78f) ); foreach ( var e in new[] { Left( d ), -Left( d ), -d } ) { var o = hy + Vector3.Up * .4f; var v = D3( e ); Tube( METAL, o + v * .08f, o + v * .16f, .055f, -1, 10 ); Tube( METAL, o + v * .16f, o + v * .19f, .065f, -1, 10 ); }
}
void Mailbox( Vector3 p, Vector2 d )
{	// round-topped collection box, opening to the pavement
	var f = Fr( p.x, p.y, d.x, d.y ); B( "blue" ); foreach ( float a in new[] { -.24f, .24f } ) foreach ( float e in new[] { -.24f, .24f } ) OB( f, METAL, a - .03f, a + .03f, e - .03f, e + .03f, p.z, p.z + .16f, false ); const int n = 8; var sec = new List<Vector2> { new( -.29f, .15f ), new( .29f, .15f ) }; for ( int i = 0; i <= n; i++ ) { float t = MathF.PI * i / n; sec.Add( new( .29f * MathF.Cos( t ), .98f + .29f * MathF.Sin( t ) ) ); }
	for ( int i = 0; i < sec.Count; i++ ) { var q = sec[i]; var r = sec[(i + 1) % sec.Count]; FQ( f, METAL, V3( .27f, q.x, p.z + q.y ), V3( .27f, r.x, p.z + r.y ), V3( -.27f, r.x, p.z + r.y ), V3( -.27f, q.x, p.z + q.y ) ); } FQ( f, METAL, sec.Select( q => V3( .27f, q.x, p.z + q.y ) ).Reverse().ToArray() ); FQ( f, METAL, sec.Select( q => V3( -.27f, q.x, p.z + q.y ) ).ToArray() );
	B( "alu" ); OB( f, METAL, -.17f, .17f, .285f, .32f, p.z + .93f, p.z + .97f ); Text( "MAIL", p + D3( d ) * .296f + Vector3.Up * .6f, D3( d ), .1f, Color.White, 700 );
}
void Shelter( string c, float s, string road )
{
	var k = K( c, s ); var p = In( c, s, 0 ); var f = Fr( p.x, p.y, -k.d.x, -k.d.y ); float z = p.z; B( "darkpipe" ); foreach ( float a in new[] { -1.95f, 0, 1.95f } ) OB( f, METAL, a - .035f, a + .035f, -2.03f, -1.96f, z, z + 2.35f, false ); foreach ( float a in new[] { -1.95f, 1.95f } ) OB( f, METAL, a - .035f, a + .035f, -.92f, -.85f, z, z + 2.35f, false );
	OB( f, METAL, -2.1f, 2.1f, -2.15f, -.7f, z + 2.35f, z + 2.45f ); OB( f, METAL, -1.95f, 1.95f, -2.02f, -1.97f, z + .22f, z + .28f ); OB( f, METAL, -1.93f, -1.89f, -1.96f, -.9f, z + .22f, z + .28f ); B( "alu" ); OB( f, METAL, -1.3f, 1.3f, -1.9f, -1.52f, z + .44f, z + .49f ); foreach ( float a in new[] { -1f, 1f } ) OB( f, METAL, a - .03f, a + .03f, -1.75f, -1.68f, z, z + .44f, false ); OB( f, METAL, -2.12f, 2.12f, -.7f, -.68f, z + 2.3f, z + 2.5f );
	B( "glass" ); foreach ( var (a0, a1) in new[] { (-1.91f, -.04f), (.04f, 1.91f) } ) OB( f, GLASS, a0, a1, -2f, -1.99f, z + .28f, z + 2.3f ); OB( f, GLASS, -1.95f, -1.94f, -1.95f, -.93f, z + .28f, z + 2.3f );
	B( "white" ); OB( f, PLAIN, 1.05f, 1.75f, -1.985f, -1.97f, z + .95f, z + 1.95f ); var n = f.n; Text( "CITY BUS", At( f, 0, -.672f, z + 2.4f ), n, .11f, ink, 700 ); Text( "ROUTE 4", At( f, 1.4f, -1.965f, z + 1.75f ), n, .07f, ink, 700 ); Text( "Downtown Loop", At( f, 1.4f, -1.965f, z + 1.6f ), n, .045f, ink ); Text( names[road], At( f, 1.4f, -1.965f, z + 1.48f ), n, .045f, ink );
	// flag pole and a painted stop box on the road
	var fp = At( f, 3.1f, -.5f, z ); B( "pipe" ); Tube( METAL, fp, fp + Vector3.Up * 2.8f, .03f, -1, 8 ); var g = (fp.WithZ( 0 ) + f.u * .24f, f.n, -f.u); B( "blue" ); OB( g, METAL, -.2f, .2f, -.01f, .01f, z + 2.25f, z + 2.75f ); foreach ( int e in new[] { -1, 1 } ) Text( "BUS", At( g, 0, e * .02f, z + 2.5f ), g.Item3 * e, .1f, Color.White, 700 ); shelters++;
}
foreach ( var q in new Vector2[] { new( -321, 24 ), new( -104, -186 ), new( -545, -254 ) } ) { var (c, s, _) = Nearest( q ); occ[c].Add( (s, 7) ); }	// keep the view of the route signs open
foreach ( var (c, road, back, s0, s1) in sidesOf )
{
	cancellationToken.ThrowIfCancellationRequested(); bool outer = c.Length == 2; area = c; float len = s1 - s0; if ( len < 8 || c.Length == 4 && c[..2] == "??" ) continue; string id = $"{c} {road}";
	bool core = !outer && (c[1] is '2' or '3' || c is "C4R2" or "C4R3"), bays = !outer && Bay( c, road );
	if ( shelterSides.Contains( id ) ) { float s = s0 + len * .3f; if ( Take( c, ref s, 3.6f, s0 + 3, s1 - 3, 9 ) ) Shelter( c, s, road ); }
	int n = Math.Max( 1, (int)MathF.Round( len / (outer ? 34 : 27) ) ); for ( int i = 0; i < n; i++ ) { float s = s0 + (i + .5f) * len / n; int keep = occ[c].Count; occ[c].AddRange( noTree[c] ); bool ok = Take( c, ref s, .35f, s0, s1, 7 ); var mine = occ[c].Last(); occ[c].RemoveRange( keep, occ[c].Count - keep ); if ( ok ) occ[c].Add( mine ); if ( !ok && !Take( c, ref s, .35f, s0, s1 ) ) continue; var k = K( c, s ); var p = In( c, s, .62f ); Put( "street_lamp_short", p, Yaw( -k.d ), lampRoot ); lampAt.Add( p - D3( k.d ) * 2.2f + Vector3.Up * 7.05f ); lampCount++; }
	if ( bays )
	{
		B( "paint" ); int m = (int)((len - 21) / 6.3f); float off = s0 + (len - m * 6.3f) / 2; bool prev = false;
		for ( int i = 0; i <= m; i++ )
		{
			float s = off + i * 6.3f; bool open = i < m && !occ[c].Any( o => o.half > 1.9f && MathF.Abs( o.s - s - 3.15f ) < o.half + 2.8f ); if ( open || prev ) { var k = K( c, s ); var kk = V2( k.k ); area = c; B( "paint" ); var d = -k.d; Mark( kk, d, PLAIN, .02f, (-.05f, .45f), (.05f, .45f), (.05f, 2.2f), (-.05f, 2.2f) ); Mark( kk, d, PLAIN, .02f, (-.4f, 2.12f), (.4f, 2.12f), (.4f, 2.22f), (-.4f, 2.22f) ); }
			if ( (open || prev) && (i % 2 == 1 || !open || !prev) ) { float x = s; if ( Take( c, ref x, .25f, s0, s1, 1.5f ) ) Meter( In( c, x, .42f ), K( c, x ).d ); } prev = open;
		}
	}
	float r = (float)rng.NextDouble();
	if ( !outer && !back && road is "depot" or "canal" or "foundry" or "market" or "granite" && !outer && !back ) { float s = s0 + 4.5f; if ( Take( c, ref s, .7f, s0, s1, 6 ) ) Hydrant( In( c, s, .7f ), K( c, s ).d ); }
	if ( core ) for ( float t = s0 + 9 + r * 6; t < s1 - 6; t += 27 )
	{
		float s = t; if ( !Take( c, ref s, 1.9f, s0 + 2, s1 - 2, 4 ) ) continue; var k = K( c, s ); Put( BENCH, In( c, s - .5f, .85f ), Yaw( k.d ), furniture ); Put( "street_bin", In( c, s + 1.2f, .75f ), Yaw( k.d ), furniture );
	}
	else if ( !outer ) { float s = s0 + len * (.25f + .5f * r); if ( Take( c, ref s, .6f, s0, s1, 4 ) ) Put( "street_bin", In( c, s, .75f ), Yaw( K( c, s ).d ), furniture ); }
	if ( !outer && r < .42f ) { float s = s0 + len * .72f; if ( Take( c, ref s, .8f, s0, s1, 4 ) ) Put( r < .16f ? CABL : r < .3f ? "street_cabinet_medium" : "street_cabinet_small", In( c, s, .65f ), Yaw( K( c, s ).d ), furniture ); }
	if ( !outer && r > .72f ) { float s = s0 + len * .4f; if ( Take( c, ref s, .8f, s0, s1, 4 ) ) Mailbox( In( c, s, .7f ), K( c, s ).d ); }
	if ( core && r is > .45f and < .7f ) { float s = s0 + len * .6f; if ( Take( c, ref s, 1.4f, s0, s1, 4 ) ) foreach ( float x in new[] { -.7f, .7f } ) Put( "bike_rack", In( c, s + x, .75f ), Yaw( Left( K( c, s ).d ) ) + 90, furniture ); }
	if ( !outer ) { float gap = core ? 13f : 21; for ( float t = s0 + 4; t < s1 - 3; t += gap ) { float s = t; int keep = occ[c].Count; occ[c].AddRange( noTree[c] ); bool ok = Take( c, ref s, 1f, s0 + 1, s1 - 1, 5 ); if ( ok ) occ[c].RemoveRange( keep, noTree[c].Count ); else occ[c].RemoveRange( keep, occ[c].Count - keep ); if ( ok ) Tree( In( c, s, 1f ), K( c, s ).d, .85f + .4f * (float)rng.NextDouble() ); } }
	// a gully in the gutter at the downhill corner
	foreach ( float s in new[] { s0 + 1.2f } ) { var k = K( c, s ); var p = V2( k.k ) - k.d * .015f; if ( c == "C3R2" && k.k.y < -170 ) continue; Put( "pavement_sewer_element_a", Road( p, .004f ) - Vector3.Up * .085f, Yaw( k.d ), furniture, 1, null, false ); }
}
// speed limit plates on the main streets
void Plate( Vector3 p, Vector3 face, float w, float h, float z, (string s, float dz, float cap, Color c)[] lines, string st = "white" ) { B( "pipe" ); Tube( METAL, p, p + Vector3.Up * (z + h / 2 + .05f), .03f, -1, 8 ); var f = (p.WithZ( 0 ) + face * .035f, V3( -face.y, face.x, 0 ), face); B( st ); OB( f, PLAIN, -w / 2, w / 2, 0, .006f, p.z + z - h / 2, p.z + z + h / 2 ); foreach ( var (s, dz, cap, c) in lines ) Text( s, p + face * .046f + Vector3.Up * (z + dz), face, cap, c, 700 ); }
foreach ( var (x, y) in new[] { (-324f, -330f), (-336f, -60f), (-480f, -240f), (-160f, -185f), (-324f, -15f), (-435f, -350f), (-223f, -40f), (-480f, -95f) } )
{
	var (c, s, _) = Nearest( new Vector2( x, y ) ); if ( !Take( c, ref s, .3f, s - 6, s + 6, 5 ) ) continue; area = c; var k = K( c, s ); var toward = Left( k.d ); // traffic keeps the kerb on its right, so it drives with the pavement normal on its left turned about
	Plate( In( c, s, .6f ), D3( toward ), .6f, .75f, 2.35f, new[] { ("SPEED", .26f, .08f, ink), ("LIMIT", .13f, .08f, ink), ("25", -.12f, .24f, ink) } );
}
// lights: spread as evenly as possible over the lamps, no shadows
int lights = 0; { var used = new List<Vector3>(); var src = lampAt.ToList(); used.Add( V3( -311, -178, 50 ) ); while ( used.Count < 55 && src.Count > 0 ) { var b = src.OrderByDescending( p => used.Min( q => (p - q).Length ) * (p.x > -440 && p.x < -210 && p.y > -300 && p.y < -80 ? 1.35f : 1) ).First(); src.Remove( b ); used.Add( b ); Lamp( b, 14, new Color( 1f, .82f, .60f ) * 1.6f, lampRoot ); lights++; } }

// ---------- road wear: patches, sealed cracks, manholes ----------
area = "Wear"; bool Busy( Vector2 p, float r ) { foreach ( var a in arms ) { var j = AtS( Centre( a.road ), a.s ); if ( MathF.Abs( p.x - j.x ) < 16 + r && MathF.Abs( p.y - j.y ) < 16 + r ) return true; } return false; }
var lines = L.Keys.Where( k => k != "throat" ).ToArray(); var spots = new List<(Vector2 p, float r)>();
(Vector2 p, Vector2 d, float h)? Spot( float r, bool wheel ) { for ( int t = 0; t < 30; t++ ) { var id = lines[rng.Next( lines.Length )]; var c = Centre( id ); float s = 12 + (float)rng.NextDouble() * 400; float h = HalfAt( id, s ); var (p, d) = OnRoad( id, s, 1 ); float o = (wheel ? h * .5f : 1f + (float)rng.NextDouble() * (h - 2.8f)) * (rng.Next( 2 ) * 2 - 1); p += Left( d ) * o; if ( p.x < -533 || p.x > -127 || p.y > 13 || p.y < -393 || Busy( p, r ) || spots.Any( q => (q.p - p).Length < q.r + r ) ) continue; spots.Add( (p, r) ); return (p, d, h); } return null; }
for ( int i = 0; i < 54; i++ ) if ( Spot( 2.6f, false ) is var (p, d, h) )
{
	float w = .45f + .35f * (float)rng.NextDouble(), l = .8f + 1.9f * (float)rng.NextDouble(); B( "patch" ); Mark( p, d, ASPH, .006f, (-w, -l), (w, -l), (w, l), (-w, l) ); B( "tar" ); const float e = .035f; foreach ( int s in new[] { -1, 1 } ) { Mark( p, d, PLAIN, .0085f, (s * w - e, -l), (s * w + e, -l), (s * w + e, l), (s * w - e, l) ); Mark( p, d, PLAIN, .0085f, (-w, s * l - e), (w, s * l - e), (w, s * l + e), (-w, s * l + e) ); }
}
for ( int i = 0; i < 90; i++ ) if ( Spot( 1.8f, false ) is var (p, d, h) )
{
	B( "tar" ); float ang = (float)rng.NextDouble() * 6.28f; if ( i % 2 == 0 ) ang = Yaw( d ) / 57.3f; for ( int k = 0; k < 7; k++ ) { ang += ((float)rng.NextDouble() - .5f) * .9f; var v = new Vector2( MathF.Cos( ang ), MathF.Sin( ang ) ); float l = .25f + .3f * (float)rng.NextDouble(), w = .012f + .014f * (float)rng.NextDouble(); var far = p + v * (l + .6f); if ( float.IsNaN( RoadZ( far.x, far.y ) ) ) break; Mark( p, v, PLAIN, .0075f, (-w, 0), (w, 0), (w * .9f, l), (-w * .9f, l) ); p += v * l; }
}
for ( int i = 0; i < 44; i++ ) if ( Spot( .8f, true ) is var (p, d, h) )
{
	var c = Road( p, 0 ); Vector3[] Disc( float r, float up ) => Enumerable.Range( 0, 16 ).Select( j => Road( p + new Vector2( MathF.Cos( j * MathF.Tau / 16 ), MathF.Sin( j * MathF.Tau / 16 ) ) * r, up ) ).ToArray(); B( "tar" ); Up( PLAIN, Disc( .43f, .006f ) ); B( "iron" ); Up( METAL, Disc( .35f, .009f ) ); B( "tar" ); foreach ( float o in new[] { -.18f, -.06f, .06f, .18f } ) Mark( p, d, PLAIN, .011f, (o - .012f, -.24f), (o + .012f, -.24f), (o + .012f, .24f), (o - .012f, .24f) );
}

// ---------- the edge of the city ----------
var edge = Group( "City edge" ); int edgeTrees = 0;
foreach ( var (c, road, back, s0, s1) in sidesOf.Where( q => q.chain.Length == 2 ) )
{
	area = "E" + c; bool wall = road is "depot" or "granite"; float len = s1 - s0; int n = Math.Max( 1, (int)MathF.Round( len / (wall ? 6f : 2f) ) );
	(Vector2 p, Vector2 d) E( float s, float o ) { s = Math.Clamp( s, 0, kerbs[c].Count * .5f - .5f ); var k = K( c, s ); return (k.b + k.d * o, k.d); }
	float Dz( float s ) { s = Math.Clamp( s, 0, kerbs[c].Count * .5f - .5f ); var k = K( c, s ); float z = TopAt( c, V2( k.k ), k.ez ); return MathF.Max( z, MathF.Min( z + .6f, Ground( k.b.x, k.b.y ) + .05f ) ) - Top; }
	void Seg( float a, float b, float o0, float o1, float z0, float z1, string m, bool under = false )
	{
		var p = E( a, o0 ).p; var q = E( b, o0 ).p; var r = E( b, o1 ).p; var t = E( a, o1 ).p; float da = Dz( a ), db = Dz( b ); Vector3 G( Vector2 v, float z ) => V3( v.x, v.y, z + (v == p || v == t ? da : db) ); float ln = (q - p).Length, rep = repeat.GetValueOrDefault( m, 3.2512f ); Vector2 T( float u, float z ) => new Vector2( a + u * ln, -z ) / rep;
		// front looks at the road; travel has the pavement on its left, so the road side is seen from the right
		Face( m, new[] { G( p, z0 ), G( q, z0 ), G( q, z1 ), G( p, z1 ) }, new[] { T( 0, z0 ), T( 1, z0 ), T( 1, z1 ), T( 0, z1 ) } ); Face( m, new[] { G( r, z0 ), G( t, z0 ), G( t, z1 ), G( r, z1 ) }, new[] { T( 1, z0 ), T( 0, z0 ), T( 0, z1 ), T( 1, z1 ) } ); Up( m, G( p, z1 ), G( q, z1 ), G( r, z1 ), G( t, z1 ) ); if ( under ) { var u = new[] { G( p, z0 ), G( t, z0 ), G( r, z0 ), G( q, z0 ) }; Face( m, u ); }
	}
	void Pier( float s, float w, float z1, string m, string st, bool cap ) { var (p, d) = E( s, .17f ); float dz = Dz( s ); z1 += dz; var f = Fr( p.x, p.y, -d.x, -d.y ); B( st ); OB( f, m, -w, w, -w, w, 42.4f + dz, z1, false ); if ( cap ) { B( "coping" ); OB( f, WALK, -w - .05f, w + .05f, -w - .05f, w + .05f, z1, z1 + .09f ); } }
	for ( int i = 0; i < n; i++ )
	{
		float a = s0 + len * i / n, b = s0 + len * (i + 1) / n; if ( wall ) { B( "wall" ); Seg( a, b, .02f, .32f, 42.4f, 43.85f, BRICK ); B( "coping" ); Seg( a, b, -.03f, .37f, 43.85f, 43.94f, WALK, true ); Pier( a, .24f, 44.12f, BRICK, "wall", true ); }
		else { B( "coping" ); Seg( a, b, .02f, .32f, 42.4f, 43.32f, WALK ); B( "rail" ); foreach ( float z in new[] { .32f, .62f, .92f } ) Seg( a, b, .15f, .19f, 43.32f + z - .02f, 43.32f + z + .02f, METAL, true ); Pier( a, .03f, 44.28f, METAL, "rail", false ); }
	}
	Pier( s1, wall ? .24f : .06f, wall ? 44.12f : 44.36f, wall ? BRICK : METAL, wall ? "wall" : "rail", wall );
	// the outer bends of the wall follow the kerb arc to the next side
	int me = sidesOf.FindIndex( q => q.chain == c && q.s0 == s0 ); if ( me + 1 < sidesOf.Count && sidesOf[me + 1].chain == c ) { float e = sidesOf[me + 1].s0; int m = 5; for ( int i = 0; i < m; i++ ) { float a = s1 + (e - s1) * i / m, b = s1 + (e - s1) * (i + 1) / m; B( "coping" ); Seg( a, b, .02f, .32f, 42.4f, 43.32f, WALK ); B( "rail" ); foreach ( float z in new[] { .32f, .62f, .92f } ) Seg( a, b, .15f, .19f, 43.32f + z - .02f, 43.32f + z + .02f, METAL, true ); Pier( a, .03f, 44.28f, METAL, "rail", false ); } }
	for ( float s = s0 + 3; s < s1 - 2; s += 11f + 8 * (float)rng.NextDouble() )
	{
		float o = 2.2f + 3.6f * (float)rng.NextDouble(); var (p, d) = E( s, o ); bool big = rng.Next( 3 ) == 0; float g = Ground( p.x, p.y ); if ( kerbs.Any( q => q.Value.Any( k => (V2( k.k ) - p).Length < 4 ) ) || roads["t_forest"].p.Take( 30 ).Any( k => (V2( k ) - p).Length < 6.5f ) ) continue;
		var hit = scene.Trace.Sphere( 1.2f * U, V3( p.x, p.y, g + 9 ) * U, V3( p.x, p.y, g + 1.6f ) * U ).Run(); if ( hit.Hit ) continue; Put( "oak_tree_3", V3( p.x, p.y, g - .05f ), rng.Next( 360 ), edge, TREE * (big ? 1.7f : 1.2f) * (.85f + .3f * (float)rng.NextDouble()) ); edgeTrees++;
	}
	if ( !wall && len > 40 ) for ( float s = s0 + 2; s < s1 - 2; s += 3.7f ) { if ( (int)((s - s0) / 26) % 2 == 1 ) continue; var (p, d) = E( s, 1.05f ); Put( "beech_hedge_40x128", V3( p.x, p.y, Ground( p.x, p.y ) ), Yaw( -d ), edge ); }
}
// route signs on the three ways out, facing traffic that leaves the city
foreach ( var (x, y, a, b, c1) in new[] { (-321f, 24f, "9 NORTH", "Fernhollow", "Harlan Farms"), (-104f, -186f, "9 EAST", "Foundry Works", "Port Sable"), (-545f, -254f, "DRY FORK RD", "Badlands", "Mesa Yard") } )
{
	var (c, s, _) = Nearest( new Vector2( x, y ) ); var k = K( c, s ); area = "E" + c; var p = In( c, s, 1.6f ); var face = D3( -new Vector2( k.d.y, -k.d.x ) * -1 ); face = y > 0 ? V3( 0, -1, 0 ) : x > -200 ? V3( -1, 0, 0 ) : V3( .88f, .47f, 0 ); var f = (p.WithZ( 0 ), V3( -face.y, face.x, 0 ), face); B( "pipe" ); foreach ( float o in new[] { -1f, 1f } ) OB( f, METAL, o - .05f, o + .05f, -.12f, -.02f, p.z, p.z + 4.1f, false );
	B( "white" ); OB( f, PLAIN, -1.5f, 1.5f, -.02f, 0, p.z + 2.5f, p.z + 4.1f ); B( "signgreen" ); OB( f, PLAIN, -1.46f, 1.46f, 0, .008f, p.z + 2.54f, p.z + 4.06f ); var q = p + face * .02f; Text( a, q + Vector3.Up * 3.76f, face, .24f, Color.White, 700 ); Text( b, q + Vector3.Up * 3.27f, face, .2f, Color.White ); Text( c1, q + Vector3.Up * 2.85f, face, .2f, Color.White );
}

// ---------- output ----------
var counts = new Dictionary<string, int>(); var parents = new Dictionary<string, GameObject>();
foreach ( var (key, list) in buckets )
{
	cancellationToken.ThrowIfCancellationRequested(); var part = key.Split( '|' ); var s = styles[part[1]]; counts[part[1]] = counts.GetValueOrDefault( part[1] ) + list.Count; if ( !parents.TryGetValue( part[0], out var g ) ) { parents[part[0]] = g = new GameObject( true, part[0] ); g.Parent = root; }
	for ( int i = 0; i < list.Count; i += 4000 ) { faces = list.Skip( i ).Take( 4000 ).ToList(); Flush( part[1], g, s.solid, s.smooth, s.c, s.shadow ); }
}

var bad = new List<string>(); int kerbTests = 0, carTests = 0, walkTests = 0; float maxStep = 0;
SceneTraceResult BoxT( Vector3 size, Vector3 a, Vector3 b ) => scene.Trace.Box( size * U, a * U, b * U ).Run();
foreach ( var e in entrances ) { var (c, s, d) = Nearest( new Vector2( e.x, e.y ) ); if ( d > 1.5f ) bad.Add( $"entrance {e.x},{e.y} off kerb {d:0.0}" ); }
foreach ( var (c, l) in kerbs ) for ( int i = 0; i < l.Count; i += 2 )
{
	var k = l[i]; float Z( float o ) { var h = scene.Trace.Ray( V3( k.k.x + k.d.x * o, k.k.y + k.d.y * o, k.k.z + .7f ) * U, V3( k.k.x + k.d.x * o, k.k.y + k.d.y * o, k.k.z - 1.2f ) * U ).Run(); return h.Hit ? h.EndPosition.z / U : -99; } kerbTests++; float a = Z( -.4f ), b = Z( .1f ), m = Z( 2.2f ); maxStep = MathF.Max( maxStep, b - a ); if ( b - a > .3f || a < 0 || b < 0 || MathF.Abs( m - b ) > .3f ) bad.Add( $"kerb {c} {k.k.x:0.0},{k.k.y:0.0} road {a:0.00} kerb {b:0.00} mid {m:0.00}" );
}
void Lane( string id, float s0, float s1 ) { foreach ( int sd in new[] { -1, 1 } ) for ( float s = s0; s < s1; s += 4 ) { var (p, d) = OnRoad( id, s, 1 ); var (q, d2) = OnRoad( id, s + 4, 1 ); p += Left( d ) * sd * HalfAt( id, s ) * .5f; q += Left( d2 ) * sd * HalfAt( id, s + 4 ) * .5f; float za = RoadZ( p.x, p.y ), zb = RoadZ( q.x, q.y ); if ( float.IsNaN( za ) || float.IsNaN( zb ) ) continue; carTests++; var h = BoxT( new Vector3( 1.9f, 1.9f, 1.3f ), V3( p.x, p.y, za + .9f ), V3( q.x, q.y, zb + .9f ) ); if ( h.Hit ) bad.Add( $"car {id} {p.x:0},{p.y:0} hits {h.GameObject?.Root?.Name}/{h.GameObject?.Name}" ); } }
foreach ( var id in lines ) { var cl = Centre( id ); float tot = 0; for ( int i = 0; i + 1 < cl.Length; i++ ) tot += (cl[i + 1] - cl[i]).Length; Lane( id, 10, tot - 14 ); }
// wheel-height profile: largest change per 0.25 m along the levelled Dry Fork crossing and the way into Blackpine Road
float Gz( Vector2 p, float z ) { var h = scene.Trace.Ray( V3( p.x, p.y, z + 1 ) * U, V3( p.x, p.y, z - 1.5f ) * U ).Run(); return h.Hit ? h.EndPosition.z / U : -99; }
void Path( string n, Vector2[] pts )
{
	foreach ( float o in new[] { -.8f, 0, .8f } ) { float last = float.NaN, worst = 0; Vector2 at = default; float z = 43.1f; for ( int i = 0; i + 1 < pts.Length; i++ ) { var v = pts[i + 1] - pts[i]; float l = v.Length; v /= l; for ( float a = 0; a < l; a += .25f ) { var p = pts[i] + v * a + Left( v ) * o; z = Gz( p, float.IsNaN( last ) ? z : last ); if ( !float.IsNaN( last ) && MathF.Abs( z - last ) > worst ) { worst = MathF.Abs( z - last ); at = p; } last = z; } } bad.Add( $"path {n} wheel {o}: largest change in 0.25 m = {worst * 100:0.0} cm at {at.x:0.0},{at.y:0.0}" ); }
	float zz = 43.1f; for ( int i = 0; i + 1 < pts.Length; i++ ) { var v = pts[i + 1] - pts[i]; float l = v.Length; for ( float a = 0; a < l; a += .5f ) { var p = pts[i] + v * (a / l); var q = pts[i] + v * MathF.Min( 1, (a + .5f) / l ); float z0 = Gz( p, zz ), z1 = Gz( q, z0 ); zz = z0; carTests++; var h = BoxT( new Vector3( 1.45f, 1.45f, 1.3f ), V3( p.x, p.y, z0 + 1 ), V3( q.x, q.y, z1 + 1 ) ); if ( h.Hit ) bad.Add( $"path {n} blocked {p.x:0.0},{p.y:0.0} by {h.GameObject?.Root?.Name}/{h.GameObject?.Name}" ); } }
}
var fo = roads["t_forest"].p.Select( V2 ).ToArray();
Path( "Blackpine from the east", new[] { new Vector2( -345, -392.5f ), new( -335, -392.5f ), new( -331.5f, -393 ), new( -329, -395 ) }.Concat( fo.Skip( 3 ).Take( 27 ) ).ToArray() );
Path( "Blackpine from the west", new[] { new Vector2( -308, -388 ), new( -320, -388 ), new( -325.5f, -389.3f ), new( -328, -392 ) }.Concat( fo.Skip( 2 ).Take( 28 ) ).ToArray() );
Path( "Blackpine from Civic", new[] { new Vector2( -332.8f, -370 ), new( -332.8f, -385 ), new( -331, -390 ) }.Concat( fo.Skip( 2 ).Take( 28 ) ).ToArray() );
Path( "Mill over Dry Fork, west lane", new[] { new Vector2( -532.5f, -240 ), new( -532.5f, -280 ) } ); Path( "Mill over Dry Fork, east lane", new[] { new Vector2( -527.5f, -240 ), new( -527.5f, -280 ) } );
Path( "Dry Fork over Mill", L["foundry"].Where( q => q.p.x > -560 && q.p.x < -500 ).Select( q => q.p ).ToArray() );
// player hull 32x32x72 with 18 unit steps
void Walk( string n, Vector2 a, Vector2 b ) { var hull = new Vector3( 32, 32, 72 ); var v = b - a; float l = v.Length; v /= l; var h0 = scene.Trace.Box( hull, V3( a.x, a.y, 45.2f ) * U, V3( a.x, a.y, 42 ) * U ).Run(); var pos = h0.EndPosition + Vector3.Up * .05f; float up = 0; for ( float s = 0; s < l; s += .1f ) { walkTests++; var mv = V3( v.x, v.y, 0 ) * .1f * U; var h = scene.Trace.Box( hull, pos, pos + mv ).Run(); float z = pos.z; if ( !h.Hit ) pos += mv; else { var lift2 = scene.Trace.Box( hull, pos, pos + Vector3.Up * 18 ).Run(); var h2 = scene.Trace.Box( hull, lift2.EndPosition, lift2.EndPosition + mv ).Run(); if ( h2.Hit ) { bad.Add( $"walk {n} stuck at {pos.x / U:0.0},{pos.y / U:0.0} on {h2.GameObject?.Root?.Name}/{h2.GameObject?.Name}" ); return; } pos = h2.EndPosition; } var dn = scene.Trace.Box( hull, pos, pos - Vector3.Up * 24 ).Run(); pos = dn.EndPosition + Vector3.Up * .05f; up = MathF.Max( up, MathF.Abs( pos.z - z ) / U ); } bad.Add( $"walk {n}: ok, largest single step {up * 100:0.0} cm" ); }
foreach ( float o in new[] { .7f, 1.5f, 2.3f, 3.2f, 3.9f } ) { var e = Edge( "foundry", false, o ); Vector2 X( float x ) => Cross( e, new[] { new Vector2( x, -200 ), new Vector2( x, -160 ) } ).p; for ( int g = 0; g < 2; g++ ) Walk( $"alley inset {o} {(g == 0 ? "east" : "west")}", X( g == 0 ? -269.2f : -259.4f ), X( g == 0 ? -259.4f : -269.2f ) ); }
foreach ( float x in new[] { -323.2f, -321.7f } ) { Walk( $"Civic {x} south", new( x, -96.5f ), new( x, -103 ) ); Walk( $"Civic {x} north", new( x, -103 ), new( x, -96.5f ) ); }
foreach ( var e in entrances.Where( q => q.x > -322 && q.y > -86 && q.y < 6 || q.y < -300 && q.x > -225 || q.x > -325 && q.y > -86 ) ) { var (c, s, _) = Nearest( new Vector2( e.x, e.y ) ); for ( float g = -e.half + 1.1f; g <= e.half - 1; g += 2 ) { var k = K( c, s + g ); Vector3 P( float o, float z ) => V3( k.k.x + k.d.x * o, k.k.y + k.d.y * o, z ); carTests++; float st = Gz( V2( P( .1f, 0 ) ), 43.1f ) - Gz( V2( P( -.35f, 0 ) ), 43.1f ); if ( st > .06f ) bad.Add( $"halls entrance {e.x},{e.y} at {g:0.0}: kerb {st * 100:0.0} cm" ); var h = BoxT( new Vector3( 1.45f, 1.45f, 1.3f ), P( -2.5f, 44.1f ), P( 4.2f, 44.1f ) ); if ( h.Hit ) bad.Add( $"halls entrance {e.x},{e.y} at {g:0.0} blocked by {h.GameObject?.Root?.Name}/{h.GameObject?.Parent?.Name}/{h.GameObject?.Name}" ); } }
foreach ( float x in new[] { -214.7f, -209.1f, -203.5f, -197.9f } ) { carTests++; var h = BoxT( new Vector3( 1.9f, 1.9f, 1.3f ), V3( x, -88, 44.15f ), V3( x, -82, 44.15f ) ); bad.Add( $"garage bay x {x}: street and pavement {(h.Hit ? "blocked by " + h.GameObject?.Root?.Name + "/" + h.GameObject?.Name : "clear")}" ); }
return new { bad, kerbTests, maxStep, carTests, walkTests, faceTotal, tree = modelCache["oak_tree_3"].Bounds.Size / U, doorsSeen, objects = scene.GetAllObjects( true ).Count( g => g.Root == root ), ramps = ramps.Count, texts, lampCount, lights, trees, meters, shelters, signals, seconds = clock.Elapsed.TotalSeconds };