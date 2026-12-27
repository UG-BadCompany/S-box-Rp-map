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
// The engine draws nothing for a face with a repeated corner or crossing edges: a hole in the game, a red outline in the editor.
// Mend returns null for a sound face, otherwise the triangles or polygons to use instead. Crossed faces are given both sides.
List<(Vector3[] p, Vector2[] uv)> Mend( Vector3[] p, Vector2[] uv, bool force = false )
{
	var keep = Enumerable.Range( 0, p.Length ).Where( i => (p[i] - p[(i + p.Length - 1) % p.Length]).Length > .0008f ).ToList(); bool bad = force || keep.Count < p.Length;
	if ( keep.Count < 3 ) return new();
	var v = keep.Select( i => p[i] ).ToArray(); var t = keep.Select( i => uv[i] ).ToArray(); int n = v.Length;
	Vector3 T( int a, int b, int c ) => Vector3.Cross( v[b] - v[a], v[c] - v[a] );
	if ( n == 3 ) return bad ? new() { (v, t) } : null;
	var axis = Vector3.Zero; for ( int i = 0; i < n; i++ ) for ( int j = i + 1; j < n; j++ ) for ( int k = j + 1; k < n; k++ ) { var q = T( i, j, k ); if ( q.LengthSquared > axis.LengthSquared * 1.0001f ) axis = q; if ( n > 12 && k > j + 3 ) break; }
	if ( axis.Length < 1e-9f ) return bad ? new() : null;
	axis = axis.Normal; var ex = Vector3.Cross( axis, MathF.Abs( axis.z ) < .9f ? Vector3.Up : Vector3.Forward ).Normal; var ey = Vector3.Cross( axis, ex );
	var f = v.Select( q => new Vector2( Vector3.Dot( q - v[0], ex ), Vector3.Dot( q - v[0], ey ) ) ).ToArray();
	float Side( Vector2 a, Vector2 b, Vector2 c ) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
	bool crossed = false; for ( int i = 0; i < n && !crossed; i++ ) for ( int j = i + 2; j < n; j++ ) { if ( i == 0 && j == n - 1 ) continue; var (a, b, c, d) = (f[i], f[i + 1], f[j], f[(j + 1) % n]); if ( Side( a, b, c ) * Side( a, b, d ) < -1e-14f && Side( c, d, a ) * Side( c, d, b ) < -1e-14f ) { crossed = true; break; } }
	if ( !crossed && !bad ) return null;
	var outp = new List<(Vector3[], Vector2[])>(); void Add( params int[] k ) => outp.Add( (k.Select( i => v[i] ).ToArray(), k.Select( i => t[i] ).ToArray()) );
	if ( !crossed ) { if ( n != 4 ) { Add( Enumerable.Range( 0, n ).ToArray() ); return outp; } if ( Vector3.Dot( T( 0, 1, 2 ), T( 0, 2, 3 ) ) >= Vector3.Dot( T( 0, 1, 3 ), T( 1, 2, 3 ) ) ) { Add( 0, 1, 2 ); Add( 0, 2, 3 ); } else { Add( 0, 1, 3 ); Add( 1, 2, 3 ); } return outp; }
	var mid = f.Aggregate( Vector2.Zero, ( a, b ) => a + b ) / n; var o = Enumerable.Range( 0, n ).OrderBy( i => MathF.Atan2( f[i].y - mid.y, f[i].x - mid.x ) ).ToArray();
	for ( int i = 1; i + 1 < n; i++ ) { Add( o[0], o[i], o[i + 1] ); Add( o[0], o[i + 1], o[i] ); }
	return outp;
}
int faceTotal = 0;
MeshComponent Flush( string name, GameObject parent, bool solid = true, float smooth = 0, Color? tint = null, bool shadows = true )
{
	if ( faces.Count == 0 ) return null;
	var c = Vector3.Zero; foreach ( var f in faces ) c += f.p[0]; c /= faces.Count; c = new Vector3( MathF.Round( c.x ), MathF.Round( c.y ), MathF.Round( c.z ) );
	var go = new GameObject( false, name ); go.Parent = parent; go.WorldPosition = c * U; go.Tags.Add( "world" );
	var mesh = new PolygonMesh(); var weld = new Dictionary<(int, int, int), HalfEdgeMesh.VertexHandle>();
	foreach ( var (m, p, uv) in faces.SelectMany( q => Mend( q.p, q.uv ) is { } fixedUp ? fixedUp.Select( w => (q.m, w.p, w.uv) ) : new[] { q } ).ToArray() )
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

#line 1 "harbour.cs"
// Harbour Row: fishermen's terrace, tackle shop, pub, boat shed, net lofts, promenade and sea wall with steps to the beach. Run: python sb.py cs lib.cs harbour.cs
// The helpers down to the marker are a copy of those in village.cs. Every part is written in local metres (front faces -y, south) and moved by Part( origin ).
// YARD is the local zero: street +.04, paving and floors +.14 (so front doors have no lip under the door head).
const float YARD = 14.06f;
const string PAINTW = "wood_trim_painted", WOOD = "wood_trim_weathered_blend_01", DARK = "wood_trim_weathered_blend_02", POLISH = "materials/sbox/trimsheets/wood/wood_trim_polished.vmat", GLASS = "materials/sbox/glass/glass_a.vmat",
	SHINGLE = "roof_tile_a", RIB = "materials/sbox/metal/corrugated_wall_b_rust_blend.vmat", GALV = "metal_trim_galvanized", STEELP = "metal_trim_painted_01", CONC = "materials/sbox/wall/concrete_rough_a.vmat",
	PLAST = "plasterbark", CEILM = "materials/sbox/ceiling/ceiling_plaster_01.vmat", BRICK = "wall_brick_b", FLOORW = "woodenflooringa", FLOORK = "materials/sbox/floor/wooden_flooring_b.vmat", TILEB = "materials/sbox/floor/tile_a.vmat", TILEW = "materials/sbox/wall/tile_a.vmat",
	GRAVEL = "floor_gravel_sand_a", VERGE = "decal_trim_dirt_b", RUGM = "wallpaperpatternc", RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", STONE = "stone_brick_tile_01", ASPH = "floor_asphalt_b";
await Mats( PAINTW, WOOD, DARK, POLISH, GLASS, SHINGLE, RIB, GALV, STEELP, CONC, PLAST, CEILM, BRICK, FLOORW, FLOORK, TILEB, TILEW, GRAVEL, VERGE, RUGM, RUBBER, STONE, ASPH, "wood_trim_03" );
repeat[CONC] = 3.2f; repeat[FLOORW] = 2.6f; repeat[FLOORK] = 2.6f; repeat[GRAVEL] = 3; repeat[PLAST] = 1.5f; repeat[TILEW] = 2.4f; repeat[ASPH] = 4;
string Sb( string p ) => string.Join( ' ', p.Split( ' ' ).Select( q => "models/sbox/" + q + "/" + q[(q.LastIndexOf( '/' ) + 1)..] + ".vmdl" ) );
await Models( "old_cooker fridge wardrobe01 cabinet_a3 bed_frame_01 chestfreezer microwave coffeetablea bench_table_01 wooden_crate_01 wooden_crate_02 water_drum_01 wooden_door_01a wooden_door_01b wooden_door_01d lantern pendant_light toolchest street_lamp_short largesaucepan toaster cardboard_box blackbin wheelbarrow "
	+ Sb( "home/sofa home/upholstered_armchair home/tv home/wooden_chair home/wooden_table_02 home/wooden_table_03 home/wooden_table_01 home/picture_frame_01 home/picture_frame_02 home/bentwood_chair shop/cash_register shop/kickstool bathroom/toilet_a park/timber_park_bench industrial/wall_light" )
	+ " models/sbox/bathroom/sink/sink_01.vmdl models/sbox/kitchen/kitchen_shelving/kitchen_shelving_01.vmdl models/sbox/warehouse/oil_drums/oil_drum_a.vmdl models/sbox/warehouse/woodencrates/woodencrate_01.vmdl models/sbox/street/book_01/books_03.vmdl models/sbox/vehicles/wheels/car_tyre/tyre.vmdl models/sbox/warehouse/wooden_pallet/pallet.vmdl models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl models/sbox/kitchen/packaged_food/can_long.vmdl models/sbox/kitchen/cola_can/cola_can.vmdl cereal_closed" );
string M( string tail ) => modelCache.Keys.First( k => k == tail || k.EndsWith( "/" + tail + ".vmdl" ) );

// A one-line .build/harbour_only.txt rebuilds just the named parts (names separated by |) while iterating.
var onlyFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/harbour_only.txt" );
var only = System.IO.File.Exists( onlyFile ) ? System.IO.File.ReadAllText( onlyFile ).Trim().Split( '|', StringSplitOptions.RemoveEmptyEntries ) : Array.Empty<string>();
var root = only.Length > 0 ? scene.GetAllObjects( true ).First( g => g.Name == "Harbour Row" && g.Parent == scene ) : Root( "Harbour Row" );
var ops = new List<(Vector3 lo, Vector3 hi)>();
var rng = new Random( 905 ); float R01() => (float)rng.NextDouble(); float Rr( float a, float b ) => a + (b - a) * R01();
Vector3 org = default; float turn = 0; GameObject part = null; int lampCount = 0;
var bufs = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadow)>();
void Style( string key, float r, float g, float b, bool solid = true, float smooth = 0, bool shadow = true ) => styles[key] = (new Color( r, g, b ), solid, smooth, shadow);
void Use( string key ) { if ( !styles.ContainsKey( key ) ) throw new Exception( "style " + key ); if ( !bufs.TryGetValue( key, out var l ) ) bufs[key] = l = new(); faces = l; }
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


// Made bed: quilt with turned-down sheet and two pillows on a plain mattress whose head end is at c, running along dir.
void Bedding( Vector3 c, Vector3 dir, float len, float w, string style, string cloth = PLAST )
{
	var sd = new Vector3( -dir.y, dir.x, 0 ); void Slab( string st, string m, float a, float b, float hw, float z0, float z1, float r ) { Use( st ); var prof = new Vector2[] { new( -hw, z0 ), new( hw, z0 ), new( hw, z1 - r ), new( hw - r * .3f, z1 - r * .3f ), new( hw - r, z1 ), new( -hw + r, z1 ), new( -hw + r * .3f, z1 - r * .3f ), new( -hw, z1 - r ) }; Extrude( m, prof.Select( p => new Vector2( -p.x, p.y ) ).Reverse().ToArray(), c + dir * a, c + dir * b, Vector3.Up ); foreach ( var (q, flip) in new[] { (a, false), (b, true) } ) { var f = prof.Select( p => c + dir * q + sd * p.x + Vector3.Up * p.y ).ToArray(); if ( (Vector3.Dot( Vector3.Cross( f[1] - f[0], f[2] - f[0] ), dir ) > 0) != flip ) Array.Reverse( f ); Face( m, f ); } }
	Slab( style, cloth, len * .3f, len - .02f, w / 2 + .03f, -.2f, .05f, .07f ); Slab( "white", PLAST, len * .22f, len * .32f, w / 2 + .035f, -.18f, .062f, .07f ); Slab( "white", PLAST, .01f, len - .03f, w / 2, -.3f, .0f, .05f );
	Style( "pillow", .9f, .89f, .86f, false, 60 ); Use( "pillow" ); foreach ( float k in new[] { -.24f, .24f } ) { var o = c + dir * .24f + sd * (k * w) + Vector3.Up * .08f; Vector3 P( int i, int j ) { float a = i / 14f * MathF.Tau, b = (j / 6f - .5f) * MathF.PI, cb = MathF.Max( 0, MathF.Cos( b ) ); float Q( float v ) => MathF.Sign( v ) * MathF.Pow( MathF.Abs( v ), .55f ); return o + sd * (Q( MathF.Cos( a ) ) * MathF.Pow( cb, .5f ) * w * .21f) + dir * (Q( MathF.Sin( a ) ) * MathF.Pow( cb, .5f ) * .19f) + Vector3.Up * (MathF.Sin( b ) * .075f); }
		for ( int j = 0; j < 6; j++ ) for ( int i = 0; i < 14; i++ ) { var f = j == 0 ? new[] { P( i, 0 ), P( i + 1, 1 ), P( i, 1 ) } : j == 5 ? new[] { P( i, 5 ), P( i + 1, 5 ), P( i, 6 ) } : new[] { P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) }; Array.Reverse( f ); Face( PLAST, f ); } }
}
Style( "quilt", .42f, .5f, .62f ); Style( "quilt2", .6f, .34f, .28f );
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
			float u0 = i * 1.6f / 3, u1 = j * 1.6f / 3; void Edge( Vector3 p, Vector3 q, Vector3 r, Vector3 s ) { var f = new[] { p, q, r, s }; var uv = new Vector2[] { new( u0, .02f ), new( u1, .02f ), new( u1, .97f ), new( u0, .97f ) }; if ( Vector3.Cross( q - p, r - p ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
			Edge( P( i, b0 + fade ), P( j, b1 + fade ), P( j, b1 - .02f ), P( i, b0 - .02f ) ); Edge( P( i, a0 - fade ), P( j, a1 - fade ), P( j, a1 + .02f ), P( i, a0 + .02f ) );
		}
		foreach ( var (on, i, sg) in new[] { (capStart, 0, -1f), (capEnd, l.Count - 1, 1f) } ) if ( on ) { var e = new Vector3( dir[i].x, dir[i].y, 0 ) * (sg * fade); var p = P( i, c - h - .2f ); var q = P( i, c + h + .2f ); float w = h * 2 / 3; var f = new[] { p, q, q + e, p + e }; var uv = new Vector2[] { new( 0, .97f ), new( w, .97f ), new( w, .02f ), new( 0, .02f ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Use( "verge" ); Face( VERGE, f, uv ); Use( "way" ); }
	}
	Use( "way" ); if ( ruts ) { Band( .82f, .34f, .5f, seed ); Band( -.82f, .34f, .5f, seed + 9 ); } else Band( 0, half, 1.3f, seed );
}
// Board fence (rails) or post and wire along a line; gaps are left out by giving separate runs.
void Fence( bool rails, params Vector2[] pts )
{
	for ( int s = 0; s + 1 < pts.Length; s++ )
	{
		float len = (pts[s + 1] - pts[s]).Length; int n = Math.Max( 1, (int)MathF.Round( len / (rails ? 2.5f : 3.6f) ) ); var d = (pts[s + 1] - pts[s]).Normal; Vector3 P( int k ) { var q = Vector2.Lerp( pts[s], pts[s + 1], (float)k / n ); return Gp( q.x, q.y ); }
		for ( int k = 0; k <= n; k++ )
		{
			var a = P( k ); bool end = k == 0 || k == n; float w = rails ? .11f : end ? .15f : .085f, h = rails ? 1.32f : end ? 1.45f : 1.25f + Rr( -.04f, .04f ); Use( rails ? "fence" : "post" ); if ( k < n || s + 2 == pts.Length ) T( WOOD, a - Vector3.Up * .35f, a + new Vector3( Rr( -.02f, .02f ), Rr( -.02f, .02f ), h ), w, w );
			if ( k == n ) break; var b = P( k + 1 ); var side = new Vector3( -d.y, d.x, 0 ) * (rails ? .072f : .05f);
			if ( rails ) foreach ( float z in new[] { .38f, .78f, 1.18f } ) T( WOOD, a + side + Vector3.Up * z, b + side + Vector3.Up * (z + Rr( -.012f, .012f )), .032f, .14f );
			else { Use( "wire" ); foreach ( float z in new[] { .3f, .58f, .86f, 1.12f } ) { var m = (a + b) / 2 + side + Vector3.Up * (z - .02f); Extrude( GALV, new Vector2[] { new( -.006f, -.004f ), new( .006f, -.004f ), new( 0, .007f ) }, a + side + Vector3.Up * z, m, Vector3.Up ); Extrude( GALV, new Vector2[] { new( -.006f, -.004f ), new( .006f, -.004f ), new( 0, .007f ) }, m, b + side + Vector3.Up * z, Vector3.Up ); } if ( end ) { Use( "post" ); T( WOOD, a + Vector3.Up * .95f, Vector3.Lerp( a, b, .5f ) + Vector3.Up * .05f, .07f, .07f ); } }
		}
	}
}
// Five-bar field gate hung at a, leaf running along heading (degrees).
void Gate( Vector2 a, float heading, float w )
{
	float r = heading * MathF.PI / 180; var d = new Vector3( MathF.Cos( r ), MathF.Sin( r ), 0 ); var o = Gp( a.x, a.y, .12f ); Use( "fence" ); T( WOOD, o - Vector3.Up * .5f, o + Vector3.Up * 1.45f, .18f, .18f ); var q = o + d * .16f; foreach ( float z in new[] { .06f, .28f, .5f, .74f, 1.04f } ) T( WOOD, q + Vector3.Up * z, q + d * w + Vector3.Up * z, .035f, z > 1 ? .1f : .08f );
	foreach ( float k in new[] { 0f, w } ) T( WOOD, q + d * k, q + d * k + Vector3.Up * 1.1f, .07f, .07f ); T( WOOD, q + new Vector3( -d.y, d.x, 0 ) * .03f + Vector3.Up * .1f, q + d * w * .97f + new Vector3( -d.y, d.x, 0 ) * .03f + Vector3.Up * 1f, .03f, .08f ); Use( "steel" ); foreach ( float z in new[] { .2f, .95f } ) B( GALV, MathF.Min( o.x, q.x ) - .02f, MathF.Min( o.y, q.y ) - .02f, o.z + z, MathF.Max( o.x, q.x ) + .02f, MathF.Max( o.y, q.y ) + .02f, o.z + z + .05f );
}
// Worked ground: ridges and furrows that follow the terrain, with ragged headlands.
void Field( string style, string m, float x0, float x1, float y0, float y1, bool alongX, float row, float ridge )
{
	float L = alongX ? x1 - x0 : y1 - y0, S = alongX ? y1 - y0 : x1 - x0; int rows = (int)(S / row), seg = (int)MathF.Ceiling( L / 2.5f );
	Vector3 P( float a, float b, float up ) { float x = alongX ? x0 + a : x0 + b, y = alongX ? y0 + b : y0 + a; return Gp( x, y, up ); }
	Use( style ); for ( int k = 0; k < rows; k++ )
	{
		float s = -N1( k * .33f + x0 ) * 1.6f, e = L + N1( k * .41f + y0 ) * 1.6f, b0 = k * row;
		float At( int i ) => s + (e - s) * i / seg; float Up( int i, float h ) => i == 0 || i == seg ? -.06f : h;
		for ( int i = 0; i < seg; i++ ) foreach ( var (p, hp, q, hq) in new[] { (b0, .05f, b0 + row * .5f, .05f + ridge), (b0 + row * .5f, .05f + ridge, b0 + row, .05f) } )
			{ var f = new[] { P( At( i ), p, Up( i, hp ) ), P( At( i + 1 ), p, Up( i + 1, hp ) ), P( At( i + 1 ), q, Up( i + 1, hq ) ), P( At( i ), q, Up( i, hq ) ) }; if ( k == 0 && p == b0 ) { f[0].z -= .12f; f[1].z -= .12f; } if ( k == rows - 1 && p > b0 ) { f[2].z -= .12f; f[3].z -= .12f; } if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) Array.Reverse( f ); Face( m, f ); }
	}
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
void Goods( float x0, float x1, float y, float z0, float yaw, params float[] tiers ) { foreach ( float z in tiers ) for ( float x = x0 + .16f; x < x1 - .1f; x += Rr( .22f, .55f ) ) Pl( new[] { "can_long", "cereal_closed", "cola_can", "can_long" }[rng.Next( 4 )], x, y, z0 + z, yaw, 1, false ); }
void GableSkin( string m, float x0, float x1, float y, float z, float peak, bool facesPlusY ) { var g = new Vector3[] { new( x0, y, z ), new( x1, y, z ), new( x1, y, z + .1f ), new( (x0 + x1) / 2, y, peak ), new( x0, y, z + .1f ) }; Face( m, facesPlusY ? g.Reverse().ToArray() : g ); }

// ======================== end of the copied helpers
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
// ======== Terrace house, 5 x 8.5 m, two floors
void Cottage( string name, float x, string wall, bool boards, Color paint, string shut, float dz, bool furnish )
{
	if ( !Part( name, v3( x, -924.5f, YARD ), 0 ) ) return;
	const float HW = 5, HD = 8.5f, FF = .14f, C1 = 2.84f, F2 = 3.14f, C2 = 5.54f, W = WT; float EV = 5.75f + dz; var F = v3( 0, 0 ); var R = v3( HW, 0 ); var K = v3( HW, HD ); var L = v3( 0, HD );
	Door( F, Xp, 3.66f, 1.06f, FF, 2.32f, W, "trim", PAINTW, true, "wooden_door_01a", true, 94, paint ); Win( F, Xp, .8f, FF + .8f, 2f, 1.4f, W, "trim", PAINTW, true, 3 ); Win( F, Xp, .75f, F2 + .72f, 1.05f, 1.35f, W ); Win( F, Xp, 3.2f, F2 + .72f, 1.05f, 1.35f, W );
	Door( K, Xm, 3.35f, 1.06f, FF, 2.32f, W, "trim", PAINTW, false, "wooden_door_01b", true, 88 ); Win( K, Xm, 1.5f, FF + 1.05f, 1.2f, 1.05f, W ); Win( K, Xm, .8f, F2 + .72f, 1f, 1.35f, W ); Win( K, Xm, 3.6f, F2 + 1.15f, .6f, .8f, W );
	Door( v3( 0, 4.6f ), Xp, 1.2f, 1.3f, FF, 2.25f, .12f, "trim", PAINTW, false ); Door( v3( HW, 5.82f ), Xm, 1.46f, 1.02f, F2, 2.23f, .12f, "trim", PAINTW, false, "wooden_door_01b", true, 95 ); Door( v3( 2.35f, 0 ), Yp, 6.45f, 1.02f, F2, 2.23f, .1f, "trim", PAINTW, false, "wooden_door_01b", false, 92 );
	// outside
	Use( wall ); if ( boards ) { Clap( PAINTW, F, Xp, .5f, EV - .02f, Full( HW ) ); } else Skin( PLAST, F.WithZ( -.3f ), Xp, HW, EV ); Use( wall ); Skin( PLAST, K.WithZ( -.3f ), Xm, HW, EV ); Skin( PLAST, R.WithZ( -.3f ), Yp, HD, EV ); Skin( PLAST, L.WithZ( -.3f ), Ym, HD, EV );
	Plinth( "stone", STONE, -.3f, .52f, (F, Xp, HW), (K, Xm, HW) ); RoofX( .01f, HW - .01f, HD, EV, .85f, .3f, 0, wall, PLAST ); Chimney( .55f, 5.2f, EV, EV + 4.3f );
	Shutters( .75f, 1.05f, F2 + .72f, 1.35f, shut ); Shutters( 3.2f, 1.05f, F2 + .72f, 1.35f, shut ); Use( "steel" ); T( STEELP, v3( 4.93f, -.06f, .1f ), v3( 4.93f, -.06f, EV - .4f ), .08f, .08f ); Use( "trim" ); Bx( F, Xp, PAINTW, 3.45f, 4.93f, 2.62f, 2.7f, 0, .5f ); foreach ( float q in new[] { 3.6f, 4.75f } ) T( PAINTW, v3( q, -.02f, 2.25f ), v3( q, -.42f, 2.6f ), .05f, .06f ); // door hood
	Use( shut ); Bx( F, Xp, PAINTW, .7f, 2.9f, FF + .52f, FF + .72f, .1f, .32f );
	// ground floor linings
	string c1 = furnish ? "sage" : "white", c2 = "cream"; Sk( c1, PLAST, v3( HW - W, W ), Xm, HW - 2 * W, FF, C1 ); Sk( c1, PLAST, v3( W, W ), Yp, HD - 2 * W, FF, C1 ); Sk( c2, PLAST, v3( W, HD - W ), Xp, HW - 2 * W, FF, C1 ); Sk( c1, PLAST, v3( HW - W, HD - W ), Ym, HD - 2 * W, FF, C2, false );
	Sk( c1, PLAST, v3( W, 4.6f ), Xp, 3.5f, FF, C1 ); Sk( c2, PLAST, v3( 3.7f, 4.72f ), Xm, 3.5f, FF, C1 ); Sk( c1, PLAST, v3( 3.7f, 5.7f ), Ym, 3.5f, FF, C1 ); Sk( c1, PLAST, v3( 3.8f, 2.2f ), Yp, 3.5f, FF, C1, false ); Sk( c1, PLAST, v3( 3.7f, 2.2f ), Xp, .1f, FF, C1, false ); Sk( c2, PLAST, v3( 4.8f, 5.72f ), Xm, 1.1f, FF, C1 );
	var well = (3.8f, 1.95f, 4.8f, 5.7f); Use( "floor" ); Deck( FLOORW, .05f, .05f, HW - .05f, 4.66f, FF, true ); Deck( TILEB, .05f, 4.66f, HW - .05f, HD - .05f, FF, true ); Use( "white" ); Deck( CEILM, W, W, HW - W, HD - W, C1, false, well );
	Flight( v3( 0, 2.2f, FF ), Yp, 3.8f, 4.8f, .2f, .25f, 15, true ); Use( "raw" ); T( POLISH, v3( 4.74f, 2.2f, 1.2f ), v3( 4.74f, 5.6f, 3.92f ), .05f, .06f );
	// upper floor: front bedroom, landing, bathroom
	Use( "floor" ); Deck( FLOORK, .05f, .05f, HW - .05f, HD - .05f, F2, true, well ); Use( "white" ); Skin( PLAST, v3( 4.8f, 1.95f, C1 ), Xm, 1, C2 ); Skin( PLAST, v3( 3.8f, 1.95f, C1 ), Yp, 3.75f, C2 ); Skin( PLAST, v3( 3.8f, 5.7f, FF ), Xp, 1, F2 ); Deck( CEILM, W, W, HW - W, HD - W, C2, false );
	Sk( c2, PLAST, v3( HW - W, W ), Xm, HW - 2 * W, F2, C2 ); Sk( c2, PLAST, v3( W, W ), Yp, HD - 2 * W, F2, C2 ); Sk( "white", PLAST, v3( W, HD - W ), Xp, HW - 2 * W, F2, C2 ); Sk( c2, PLAST, v3( 3.7f, 1.85f ), Xp, 1.1f, F2, C2 ); Sk( c2, PLAST, v3( 3.7f, 5.7f ), Ym, 3.85f, F2, C2 ); Sk( c2, PLAST, v3( W, 5.7f ), Xp, 3.5f, F2, C2 );
	Sk( "white", PLAST, v3( 3.8f, 5.82f ), Xm, 3.6f, F2, C2 ); Sk( "white", PLAST, v3( 3.8f, 5.7f ), Yp, .12f, F2, C2, false ); Sk( "white", PLAST, v3( 2.35f, 5.82f ), Yp, 2.48f, F2, C2 ); Sk( "white", TILEW, v3( 2.25f, HD - W ), Ym, 2.48f, F2, C2 );
	Pl( "pendant_light", 1.9f, 2.6f, C1, 0, .8f, false ); Pl( "pendant_light", 2.4f, 6.6f, C1, 0, .8f, false ); Pl( "pendant_light", 2f, 3f, C2, 0, .8f, false ); Glow( 2.4f, 4f, C1 - .35f, 6.5f, 1.1f ); Glow( 2.9f, 5f, C2 - .35f, 6.5f, 1f );
	Inside( name, furnish, FF, F2 ); Done();
}
// ======== Bait and tackle shop, 8 x 9 m, gable to the street
void Shop()
{
	if ( !Part( "Tackle Shop", v3( -27.6f, -924.5f, YARD ), 0 ) ) return;
	const float SW = 8, SD = 9, FF = .14f, C1 = 3.2f, EV = 3.5f, PT = .8f, W = WT; float rz = EV + SW / 2 * PT; var F = v3( 0, 0 ); var R = v3( SW, 0 ); var K = v3( SW, SD ); var L = v3( 0, SD );
	Door( F, Xp, 3.4f, 1.2f, FF, 2.63f, W, "trim", PAINTW, true, "wooden_door_01a", false, 96, oxide ); Win( F, Xp, .7f, FF + .7f, 2.2f, 1.75f, W, "trim", PAINTW, true, 3 ); Win( F, Xp, 5.1f, FF + .7f, 2.2f, 1.75f, W, "trim", PAINTW, true, 3 ); Win( R, Yp, 3f, 1.4f, 1f, 1.2f, W ); Win( L, Ym, 5f, 1.4f, 1f, 1.2f, W ); Win( K, Xm, 1.2f, 1.5f, 1f, 1f, W ); Door( K, Xm, 5f, 1.1f, FF, 2.42f, W, "trim", PAINTW, false, "wooden_door_01b", false, 92 ); Door( v3( 0, 6.5f ), Xp, 1f, 1.1f, FF, 2.3f, .12f, "trim", PAINTW, false );
	Use( "shopw" ); Clap( PAINTW, F, Xp, .5f, rz - .1f, Gab( SW, EV, PT ) ); Clap( PAINTW, K, Xm, .5f, rz - .1f, Gab( SW, EV, PT ) ); Clap( PAINTW, R, Yp, .5f, EV - .02f, Full( SD ) ); Clap( PAINTW, L, Ym, .5f, EV - .02f, Full( SD ) ); foreach ( var (x, y, sx, sy) in new[] { (0f, 0f, -1f, -1f), (SW, 0, 1, -1), (0, SD, -1, 1), (SW, SD, 1, 1) } ) Corner( PAINTW, x, y, sx, sy, .5f, EV );
	Plinth( "stone", STONE, -.3f, .52f, (F, Xp, SW), (R, Yp, SD), (K, Xm, SW), (L, Ym, SD) ); Gable( SHINGLE, 0, SW, -.35f, SD + .35f, EV, PT, .35f, "slate" );
	Use( "navy" ); Bx( F, Xp, PAINTW, .9f, SW - .9f, 3.3f, 3.95f, .03f, .08f ); Sign( "HARBOUR ROW BAIT & TACKLE", v3( SW / 2, -.095f, 3.62f ), -90, .165f, new Color( .95f, .88f, .66f ) );
	Room( W, W, SW - W, 6.5f, FF, C1, "cream", PLAST, FLOORK ); Room( W, 6.62f, SW - W, SD - W, FF, C1, "white", PLAST, CONC );
	foreach ( float y in new[] { 2.2f, 4.6f } ) Strip( 4, y, C1 - .02f, false ); Glow( 4, 4.6f, C1 - .35f, 9, 1.4f ); ShopFit( FF ); Done();
}
// ======== The Lantern & Gull: pub and seafood kitchen, 16 x 10 m, two floors, terrace to the south and east
void Pub()
{
	if ( !Part( "Pub", v3( -16.5f, -923, YARD ), 0 ) ) return;
	const float PW = 16, PD = 10, FF = .14f, C1 = 3.24f, F2 = 3.54f, C2 = 6.04f, EV = 6.3f, PT = .7f, W = WT; var F = v3( 0, 0 ); var R = v3( PW, 0 ); var K = v3( PW, PD ); var L = v3( 0, PD );
	Door( F, Xp, 7.4f, 1.15f, FF, 2.52f, W, "trim", PAINTW, true, "wooden_door_01a", false, 98, navy ); foreach ( float s in new[] { .9f, 3.9f, 9.7f, 12.8f } ) Win( F, Xp, s, FF + .8f, 2.2f, 1.6f, W, "trim", PAINTW, true, 3 ); foreach ( float s in new[] { 2.7f, 5.3f, 7.5f, 9.9f, 13.3f } ) Win( F, Xp, s, F2 + .75f, 1.1f, 1.45f, W );
	Door( R, Yp, 5.2f, 1.2f, FF, 2.63f, W, "trim", PAINTW, true, "wooden_door_01a", false, 95, navy ); Win( R, Yp, 1.3f, FF + .8f, 2.4f, 1.6f, W, "trim", PAINTW, true, 3 ); foreach ( float s in new[] { 1.8f, 4.6f, 7f } ) Win( R, Yp, s, F2 + .75f, 1.2f, 1.45f, W ); Win( L, Ym, 4.4f, F2 + .85f, .9f, 1.2f, W, "trim", PAINTW, false );
	Door( K, Xm, 10.8f, 1.15f, FF, 2.52f, W, "trim", PAINTW, false, "wooden_door_01b", false, 95 ); Win( K, Xm, 13.2f, FF + 1.2f, 1.4f, 1f, W ); Win( K, Xm, 7.8f, FF + 1.6f, .7f, .7f, W ); foreach ( float s in new[] { 2f, 11.6f } ) Win( K, Xm, s, F2 + .75f, 1.1f, 1.45f, W );
	Door( v3( 0, 6.7f ), Xp, 5.35f, 1.1f, FF, 2.35f, .12f, "trim", PAINTW, false ); Door( v3( 0, 6.7f ), Xp, 7.3f, 1.05f, FF, 2.3f, .12f, "trim", PAINTW, false, "wooden_door_01b", true, 92 );
	Use( "pub" ); Skin( PLAST, F.WithZ( -.3f ), Xp, PW, EV ); Skin( PLAST, R.WithZ( -.3f ), Yp, PD, EV ); Skin( PLAST, K.WithZ( -.3f ), Xm, PW, EV ); Skin( PLAST, L.WithZ( -.3f ), Ym, PD, EV ); Plinth( "stone", STONE, -.3f, .7f, (F, Xp, PW), (R, Yp, PD), (K, Xm, PW), (L, Ym, PD) ); RoofX( 0, PW, PD, EV, PT, .4f, .35f, "pub", PLAST ); Chimney( 15.1f, 7.9f, EV, EV + 5.1f ); Chimney( 3f, 7f, EV, EV + 4.6f );
	Use( "navy" ); foreach ( var (a, t, l) in new[] { (F, Xp, PW), (R, Yp, PD) } ) { Bx( a, t, PAINTW, 0, l, 2.95f, 3.55f, 0, .07f ); foreach ( float s in new[] { 0f, l - .3f } ) Bx( a, t, PAINTW, s, s + .3f, 0, 2.95f, 0, .05f ); } Use( "trim" ); foreach ( var (a, t, l) in new[] { (F, Xp, PW), (R, Yp, PD) } ) { Bx( a, t, PAINTW, 0, l, 3.55f, 3.63f, 0, .16f ); Bx( a, t, PAINTW, 0, l, 2.88f, 2.95f, 0, .1f ); }
	Sign( "THE LANTERN & GULL", v3( 8, -.085f, 3.25f ), -90, .27f, new Color( .96f, .84f, .5f ) ); Sign( "CRAB  CHOWDER  ALE", v3( PW + .085f, 5, 3.25f ), 0, .25f, new Color( .96f, .84f, .5f ) );
	// inside, ground floor: bar room with the stair, kitchen, washroom
	string bw = "cream"; Sk( bw, PLAST, v3( PW - W, W ), Xm, PW - 2 * W, FF, C1 ); Sk( bw, PLAST, v3( W, W ), Yp, 6.5f, FF, C1 ); Sk( bw, PLAST, v3( PW - W, PD - W ), Ym, PD - 2 * W, FF, C1 ); Sk( bw, PLAST, v3( 9, PD - W ), Xp, 6.8f, FF, C1, false ); Sk( bw, PLAST, v3( W, 6.7f ), Xp, 8.8f, FF, C1 ); Sk( bw, PLAST, v3( 9, 9.8f ), Ym, .001f, FF, C1, false ); Sk( bw, PLAST, v3( 9, 6.7f ), Yp, 3.1f, FF, C1 );
	Sk( "white", TILEW, v3( 6.6f, 6.82f ), Xm, 6.4f, FF, C1 ); Sk( "white", TILEW, v3( W, 6.82f ), Yp, 2.98f, FF, C1 ); Sk( "white", TILEW, v3( W, PD - W ), Xp, 6.4f, FF, C1 ); Sk( "white", TILEW, v3( 6.6f, PD - W ), Ym, 2.98f, FF, C1 );
	Sk( "white", TILEW, v3( 8.9f, 6.82f ), Xm, 2.18f, FF, C1 ); Sk( "white", TILEW, v3( 6.72f, 6.82f ), Yp, 2.98f, FF, C1 ); Sk( "white", TILEW, v3( 6.72f, PD - W ), Xp, 2.18f, FF, C1 ); Sk( "white", TILEW, v3( 8.9f, PD - W ), Ym, 2.98f, FF, C1 );
	var well = (9.9f, 8.7f, 14.28f, 9.8f); Use( "floor" ); Deck( FLOORW, .05f, .05f, PW - .05f, 6.76f, FF, true ); Deck( FLOORW, 8.95f, 6.76f, PW - .05f, PD - .05f, FF, true ); Deck( TILEB, .05f, 6.76f, 8.95f, PD - .05f, FF, true ); Use( "white" ); Deck( CEILM, W, W, PW - W, PD - W, C1, false, well );
	Flight( v3( 10.12f, 0, FF ), Xp, 8.74f, 9.8f, .2f, .26f, 17, false ); Use( "raw" ); foreach ( float y in new[] { 8.72f } ) { T( WOOD, v3( 10.1f, y, FF + .05f ), v3( 14.28f, y, F2 - .15f ), .05f, .28f ); T( POLISH, v3( 10.2f, y, FF + 1.1f ), v3( 14.28f, y, F2 + .98f ), .05f, .07f ); for ( float x = 10.25f; x < 14.2f; x += .52f ) { float z = FF + (x - 10.1f) * .77f; T( WOOD, v3( x, y, z ), v3( x, y, z + 1.02f ), .045f, .045f, false ); } }
	Use( "raw" ); foreach ( float y in new[] { 1.8f, 3.4f, 5f } ) B( DARK, W, y - .1f, C1 - .2f, PW - W, y + .1f, C1 - .005f );
	// upper floor: clear function room; the west wall is a panelled partition
	Use( "floor" ); Deck( FLOORK, .05f, .05f, PW - .05f, PD - .05f, F2, true, well ); Use( "white" ); Skin( PLAST, v3( 9.9f, 8.7f, C1 ), Yp, 1.1f, F2 ); Skin( PLAST, v3( 14.28f, 9.8f, FF ), Ym, 1.1f, F2 ); Skin( PLAST, v3( 14.28f, 8.7f, C1 ), Xm, 4.38f, F2 ); Deck( CEILM, W, W, PW - W, PD - W, C2, false );
	Hideaway( F2, C2 ); Sk( "cream", PLAST, v3( PW - W, W ), Xm, PW - 2 * W, F2, C2 ); Sk( "cream", PLAST, v3( W, W ), Yp, PD - 2 * W, F2, C2 ); Sk( "cream", PLAST, v3( W, PD - W ), Xp, PW - 2 * W, FF + 3.4f, C2, false ); Sk( "cream", PLAST, v3( PW - W, PD - W ), Ym, PD - 2 * W, F2, C2 ); Sk( "cream", PLAST, v3( 9, PD - W ), Xp, 6.8f, C1, F2, false );
	Use( "raw" ); foreach ( var (a, b) in new[] { (v3( 9.86f, 8.66f, F2 ), v3( 14.28f, 8.66f, F2 )), (v3( 9.86f, 8.66f, F2 ), v3( 9.86f, 9.78f, F2 )) } ) { foreach ( float z in new[] { .12f, .98f } ) T( POLISH, a + Vector3.Up * z, b + Vector3.Up * z, .05f, .07f ); int n = (int)MathF.Ceiling( (b - a).Length / .16f ); for ( int i = 0; i <= n; i++ ) { var p = Vector3.Lerp( a, b, (float)i / n ); T( WOOD, p, p + Vector3.Up * .98f, .03f, .03f, false ); } }
	foreach ( float x in new[] { 3f, 8f, 13f } ) { Pl( "pendant_light", x, 2.6f, C1 - .2f, 0, 1, false ); Pl( "pendant_light", x, 4.6f, C2, 0, 1, false ); } Glow( 4.2f, 3.4f, C1 - .5f, 8.5f, 1.3f ); Glow( 12f, 4.4f, C1 - .5f, 8.5f, 1.3f ); Glow( 5f, 8.3f, C1 - .4f, 6f, 1.1f, true ); Glow( 9f, 5, C2 - .4f, 11, 1.5f );
	PubFit( FF ); Done();
}
// ======== Boat repair shed, 12 x 16 m, 6 x 4.2 m door opening to the south
void Shed()
{
	if ( !Part( "Boat Shed", v3( -90, -922, YARD ), 0 ) ) return;
	const float BW = 12, BD = 16, FF = .1f, EV = 5.2f, PT = .5f, W = .16f; float rz = EV + BW / 2 * PT; var F = v3( 0, 0 ); var R = v3( BW, 0 ); var K = v3( BW, BD ); var L = v3( 0, BD ); Func<float, float> top = s => EV - .02f + MathF.Min( s, BW - s ) * PT;
	Door( F, Xp, 3, 6, FF, 4.2f, W, "trim", PAINTW, true ); ops[^1] = (ops[^1].lo.WithZ( -1 ), ops[^1].hi); Door( R, Yp, 12.9f, 1.15f, FF, 2.52f, W, "trim", PAINTW, true, "wooden_door_01b", false, 92 ); foreach ( float s in new[] { 1.6f, 5f, 8.4f } ) { Win( R, Yp, s, 1.9f, 1.6f, 1.3f, W, "trim", PAINTW, true, 3 ); Win( L, Ym, s + 3, 1.9f, 1.6f, 1.3f, W, "trim", PAINTW, true, 3 ); } Win( K, Xm, 5, 2f, 2f, 1.4f, W, "trim", PAINTW, true, 3 );
	Style( "shed", .46f, .56f, .58f ); Use( "shed" ); Boards( PAINTW, F, Xp, BW, -.2f, top, .4f ); Use( "shed" ); Boards( PAINTW, K, Xm, BW, -.2f, top, .4f ); Use( "shed" ); Boards( PAINTW, R, Yp, BD, -.2f, _ => EV, .4f ); Use( "shed" ); Boards( PAINTW, L, Ym, BD, -.2f, _ => EV, .4f );
	Gable( RIB, 0, BW, -.4f, BD + .4f, EV, PT, .45f, "tin2", .07f, WOOD ); Use( "conc" ); Deck( CONC, .02f, .02f, BW - .02f, BD - .02f, FF, true ); Quad( CONC, v3( 3, -1.6f, .045f ), v3( 9, -1.6f, .045f ), v3( 9, .03f, FF ), v3( 3, .03f, FF ) );
	foreach ( int k in new[] { -1, 1 } )
	{
		float h = 6 + k * 2.96f, d = -k; void Bd( float a, float b, float y0, float y1, float lo, float hi ) => B( PAINTW, MathF.Min( h + d * a, h + d * b ), y0, lo, MathF.Max( h + d * a, h + d * b ), y1, hi );
		Leaf( "Shed Door", v3( h, -.13f, 0 ), k * 172, k * -172, ("green", () => { for ( int i = 0; i < 10; i++ ) Bd( i * .294f, i * .294f + .289f, -.13f, -.09f, .16f, 4.24f ); }), ("trim", () => { foreach ( var (p, q, lo, hi) in new[] { (0f, 2.93f, .16f, .34f), (0, 2.93f, 4.06f, 4.24f), (0, 2.93f, 2.1f, 2.26f), (0, .16f, .34f, 4.06f), (2.77f, 2.93f, .34f, 4.06f) } ) Bd( p, q, -.09f, -.065f, lo, hi ); }) );
	}
	Use( "raw" ); foreach ( float y in new[] { .3f, 4f, 8f, 12f, 15.7f } ) { T( WOOD, v3( W, y, EV - .05f ), v3( BW - W, y, EV - .05f ), .16f, .26f ); foreach ( int k in new[] { -1, 1 } ) { T( WOOD, v3( 6 + k * 5.85f, y, EV - .1f ), v3( 6, y, rz - .25f ), .14f, .2f ); B( WOOD, 6 + k * 5.88f - .08f, y - .08f, FF, 6 + k * 5.88f + .08f, y + .08f, EV ); T( WOOD, v3( 6 + k * 3, y, EV ), v3( 6 + k * 3, y, EV + 1.3f ), .1f, .1f ); } T( WOOD, v3( 6, y, EV ), v3( 6, y, rz - .3f ), .12f, .14f ); } foreach ( int k in new[] { -1, 1 } ) foreach ( float q in new[] { 1.5f, 3f, 4.5f } ) T( WOOD, v3( 6 + k * q, .1f, rz - q * PT - .14f ), v3( 6 + k * q, BD - .1f, rz - q * PT - .14f ), .1f, .1f );
	Use( "navy" ); Bx( F, Xp, PAINTW, 3.4f, 8.6f, 5.0f, 5.65f, .03f, .08f ); Sign( "ROW BOAT REPAIR", v3( 6, -.095f, 5.32f ), -90, .235f, new Color( .95f, .92f, .82f ) );
	foreach ( float y in new[] { 4f, 11.5f } ) { Strip( 3.5f, y, EV - .2f ); Strip( 8.5f, y, EV - .2f ); } Glow( 6, 8, EV - .8f, 14, 2f, true ); ShedFit( FF ); Done();
}
// ======== Net loft, 4.4 x 6.4 m, tarred boards, steep stair to a clear upper floor
void Loft( string name, float x, float dz )
{
	if ( !Part( name, v3( x, -924.5f, YARD ), 0 ) ) return;
	const float NW = 4.4f, ND = 6.4f, FF = .14f, C1 = 2.74f, F2 = 2.94f, W = .14f, PT = 1.05f; float EV = 5.3f + dz, rz = EV + NW / 2 * PT; var F = v3( 0, 0 ); var R = v3( NW, 0 ); var K = v3( NW, ND ); var L = v3( 0, ND ); Func<float, float> top = s => EV - .02f + MathF.Min( s, NW - s ) * PT;
	Door( F, Xp, 2.2f, 1.1f, FF, 2.42f, W, "trim", PAINTW, true, "wooden_door_01b", true, 92 ); Win( F, Xp, 1.5f, F2 + .75f, 1.4f, 1.5f, W ); Win( K, Xm, 1.6f, F2 + .8f, 1f, 1.2f, W ); Win( R, Yp, 4f, 1.2f, .9f, 1f, W );
	foreach ( var (a, t, l, g) in new[] { (F, Xp, NW, true), (K, Xm, NW, true), (R, Yp, ND, false), (L, Ym, ND, false) } ) { Use( "tar" ); Boards( WOOD, a, t, l, -.2f, g ? top : _ => EV, .26f ); } Gable( SHINGLE, 0, NW, -.3f, ND + .3f, EV, PT, .25f, "slate", .1f, WOOD );
	var well = (.1f, 1.2f, 1.2f, 5.12f); Use( "floor" ); Deck( CONC, .02f, .02f, NW - .02f, ND - .02f, FF, true ); Deck( FLOORW, .03f, .03f, NW - .03f, ND - .03f, F2, true, well ); Use( "raw" ); Deck( FLOORW, .03f, .03f, NW - .03f, ND - .03f, F2 - .05f, false, well ); for ( float y = .4f; y < ND; y += .75f ) { bool cut = y is > 1.1f and < 5.2f; B( WOOD, cut ? 1.2f : .05f, y - .05f, C1, NW - .05f, y + .05f, F2 - .05f ); }
	B( WOOD, 1.2f, 1.2f, C1, 1.26f, 5.12f, F2 + .02f ); B( WOOD, .05f, 5.12f, C1, 1.26f, 5.18f, F2 + .001f ); Flight( v3( 0, 1.76f, FF ), Yp, .12f, 1.18f, .2f, .26f, 14, true ); T( WOOD, v3( 1.2f, 1.76f, FF + .06f ), v3( 1.2f, 5.12f, F2 - .14f ), .05f, .26f );
	Use( "raw" ); foreach ( float z in new[] { .5f, .98f } ) { T( WOOD, v3( 1.26f, 1.15f, F2 + z ), v3( 1.26f, 5.1f, F2 + z ), .05f, .08f ); T( WOOD, v3( .05f, 1.15f, F2 + z ), v3( 1.26f, 1.15f, F2 + z ), .05f, .08f ); } foreach ( float y in new[] { 1.15f, 3.1f, 5.08f } ) T( WOOD, v3( 1.26f, y, F2 ), v3( 1.26f, y, F2 + 1.05f ), .07f, .07f );
	foreach ( float y in new[] { .3f, 3.2f, 6.1f } ) { T( WOOD, v3( .1f, y, EV ), v3( NW - .1f, y, EV ), .1f, .14f ); foreach ( int k in new[] { -1, 1 } ) T( WOOD, v3( 2.2f + k * 2.1f, y, EV ), v3( 2.2f, y, rz - .2f ), .1f, .14f ); } T( WOOD, v3( 2.2f, .3f, rz - .35f ), v3( 2.2f, -1f, rz - .35f ), .14f, .18f ); Use( "steel" ); Rod( GALV, v3( 2.2f, -.85f, rz - .42f ), v3( 2.2f, -.85f, rz - .75f ), .02f ); Lathe( GALV, v3( 2.2f, -.85f, rz - .9f ), new[] { (0f, 0f), (.09f, .04f), (.09f, .12f), (0f, .16f) }, 10, 1 );
	Glow( 2.6f, 3.6f, F2 + .5f, 7, 1.2f ); Pl( "lantern", 3.3f, 5.6f, FF, 20, 1, false ); Done();
}
// ---- Furniture and fittings
// Built leaf on a hinge, made in its shut position and then turned open; the parts under the hinge object move with it.
void Leaf( string name, Vector3 hinge, float stand, float target, params (string style, Action build)[] parts )
{
	var k = new GameObject( true, name ) { Parent = part }; k.Tags.Add( "world" ); k.WorldPosition = Wd( hinge ) * U;
	foreach ( var (st, build) in parts ) { var keep = faces; faces = new(); build(); faces = faces.Select( f => (f.m, f.p.Select( Wd ).ToArray(), f.uv) ).ToList(); var mc = Flush( name + " " + st, k, true, 0, styles[st].tint ); mc.Static = false; faces = keep; }
	k.WorldRotation = Rotation.FromYaw( stand ); Hinge( k, target );
}
void Rug( float x0, float y0, float x1, float y1, float z ) { Use( "rug" ); Deck( RUGM, x0, y0, x1, y1, z + .012f, true ); }
void Inside( string n, bool f, float z, float z2 )
{
	Counter( v3( 1.95f, 7.72f ), Xp, 2.08f, .58f, .9f, "counter", "wood_trim_03", z, .52f ); Pl( "old_cooker", 4.42f, 7.9f, z, -90 ); Pl( "toilet_a", .67f, 7.6f, z2, 0 ); Pl( "sink_01", 1f, 5.85f, z2, 90 );
	if ( !f ) return;
	Pl( "fridge", 4.42f, 6.35f, z, 180, .82f ); Pl( "wooden_table_01", 3f, 6.15f, z, 0, .62f ); Pl( "wooden_chair", 3f, 5.45f, z, 90 ); Pl( "wooden_chair", 3f, 6.85f, z, -90 ); Pl( "largesaucepan", 4.3f, 7.8f, z + .93f, 30, 1, false ); Pl( "toaster", 2.3f, 8.05f, z + .9f, -90, 1, false );
	Pl( "sofa", 3.1f, 3.45f, z, 180, .9f ); Pl( "wooden_table_03", .55f, 3.4f, z, 0 ); Pl( "tv", .55f, 3.4f, z + .56f, 0 ); Pl( "upholstered_armchair", .8f, 1.2f, z, 35 ); Pl( "picture_frame_01", 3.68f, 3.4f, 1.95f, 180, 1, false ); Pl( "picture_frame_02", 2.95f, 4.58f, 1.95f, -90, 1, false ); Rug( 1.05f, 2.3f, 2.6f, 4.2f, z );
	Pl( "bed_frame_01", 1.56f, 3f, z2, 0, .72f ); Bedding( v3( .44f, 3f, z2 + .6f ), Xp, 2.25f, 1.45f, "quilt" ); Pl( "wardrobe01", 1.3f, 5.24f, z2, -90, .9f ); Pl( "bentwood_chair", .65f, .75f, z2, 40 ); Rug( 2.2f, 1f, 3.5f, 2f, z2 ); Pl( "books_03", 3.95f, .5f, z2, 20, 1, false );
}
void Rack( float x0, float x1, float y, bool twin, float h, float z0 )
{
	Use( "raw" ); int n = (int)(h / .42f); foreach ( float x in new[] { x0, x1 - .04f } ) B( WOOD, x, y - .27f, z0, x + .04f, y + (twin ? .27f : .02f), z0 + h ); var zs = new List<float>(); for ( int i = 0; i < n; i++ ) { float z = .12f + i * .42f; zs.Add( z + .03f ); B( WOOD, x0, y - .27f, z0 + z, x1, y + (twin ? .27f : .02f), z0 + z + .03f ); }
	if ( twin ) B( WOOD, x0, y - .01f, z0 + .1f, x1, y + .01f, z0 + h );
	// tackle boxes and tins as merged blocks: far fewer objects than single props
	foreach ( float z in zs ) foreach ( int k in twin ? new[] { -1, 1 } : new[] { -1 } ) for ( float x = x0 + .1f; x < x1 - .25f; x += Rr( .17f, .27f ) ) { Use( new[] { "red", "navy", "green", "cream", "ochre" }[rng.Next( 5 )] ); float w = Rr( .1f, .18f ), t = Rr( .08f, .22f ); B( PAINTW, x, y + k * .14f - .07f, z0 + z, x + w, y + k * .14f + .07f, z0 + z + t ); if ( t > .11f ) { Use( rng.Next( 2 ) == 0 ? "cream" : "dark" ); Box( PLAST, v3( x + .015f, y + k * .14f + (k > 0 ? .07f : -.073f), z0 + z + t * .3f ), v3( x + w - .015f, y + k * .14f + (k > 0 ? .073f : -.07f), z0 + z + t * .75f ) ); } }
}
void ShopFit( float z )
{
	Counter( v3( 5.9f, 5.7f ), Ym, 3.2f, .65f, .95f, "navy", POLISH, z, .8f ); Pl( "cash_register", 6.22f, 3.2f, z + .95f, 180 ); Pl( "kickstool", 7.2f, 4.9f, z, 0 ); Rack( 1.6f, 3.8f, 3.5f, true, 1.45f, z ); Rack( 2.6f, 5.4f, 6.46f, false, 2.1f, z ); Pl( "chestfreezer", 6.6f, .68f, z, 90 );
	// rods in a wall rack, landing nets and floats above
	Use( "raw" ); foreach ( float h in new[] { .25f, 1.35f } ) B( POLISH, .2f, .95f, z + h, .34f, 2.75f, z + h + .05f ); for ( int i = 0; i < 9; i++ ) { float y = 1.05f + i * .2f; Use( i % 3 == 0 ? "red" : i % 3 == 1 ? "dark" : "navy" ); Rod( PAINTW, v3( .28f, y, z + .02f ), v3( .26f, y, z + 2.55f ), .011f, 5 ); Use( "raw" ); Rod( DARK, v3( .285f, y, z + .02f ), v3( .28f, y, z + .5f ), .02f, 6 ); }
	Style( "float", .72f, .22f, .1f, false, 40 ); Use( "float" ); for ( int i = 0; i < 5; i++ ) Lathe( PLAST, v3( 7.62f, 2f + i * .3f, z + 2.2f ), new[] { (0f, -.12f), (.09f, -.07f), (.12f, 0f), (.09f, .07f), (0f, .12f) }, 10, .5f ); Use( "raw" ); T( WOOD, v3( 7.62f, 1.7f, z + 2.36f ), v3( 7.62f, 3.5f, z + 2.36f ), .04f, .05f );
	Use( "dark" ); Bx( v3( 5.5f, 6.5f ), Xp, PAINTW, .15f, 1.95f, z + 1.35f, z + 2.15f, 0, .03f ); Sign( "LUGWORM  3.00\nMACKEREL STRIP  2.50\nLINE & HOOKS  4.00", v3( 6.55f, 6.455f, z + 1.75f ), -90, .06f, new Color( .9f, .87f, .74f ) );
	Pl( "kitchen_shelving_01", .65f, 7.9f, z, 0 ); Pl( "woodencrate_01", 6.9f, 8.1f, z, 4 ); Pl( "water_drum_01", 5.4f, 8.3f, z, 0 );
}
void PubFit( float z )
{
	Counter( v3( 1, 4.7f ), Xp, 4.6f, .6f, 1.08f, "navy", POLISH, z, .92f ); Pl( "cash_register", 4.9f, 5.05f, z + 1.08f, 90 ); Use( "chrome" ); Rod( GALV, v3( 1.05f, 4.58f, z + .2f ), v3( 5.55f, 4.58f, z + .2f ), .025f, 8 );
	for ( float x = 1.5f; x < 5.4f; x += .92f ) { Use( "raw" ); Lathe( POLISH, v3( x, 4.12f, z ), new[] { (.2f, 0f), (.19f, .03f), (.04f, .06f), (.035f, .68f), (.19f, .71f), (.2f, .76f), (0f, .77f) }, 12, .6f ); }
	Use( "raw" ); B( DARK, 1, 6.32f, z, 5.1f, 6.7f, z + .95f ); foreach ( float h in new[] { 1.35f, 1.75f } ) B( DARK, 1.1f, 6.48f, z + h, 5f, 6.7f, z + h + .03f ); Style( "bottle", .16f, .26f, .15f, false, 40 ); Style( "bottle2", .42f, .22f, .08f, false, 40 );
	foreach ( float h in new[] { .95f, 1.38f, 1.78f } ) for ( float x = 1.25f; x < 4.9f; x += Rr( .14f, .3f ) ) { Use( rng.Next( 2 ) == 0 ? "bottle" : "bottle2" ); Lathe( PAINTW, v3( x, 6.58f, z + h ), new[] { (.036f, 0f), (.036f, .17f), (.013f, .23f), (.013f, .29f), (0f, .29f) }, 6, .5f ); }
	Style( "pump", .1f, .1f, .1f ); foreach ( float x in new[] { 2.4f, 2.6f, 2.8f } ) { Use( "raw" ); Rod( POLISH, v3( x, 4.95f, z + 1.08f ), v3( x, 4.95f, z + 1.45f ), .022f, 6 ); }
	Use( "dark" ); Bx( v3( 7, 6.7f ), Xp, PAINTW, 1.55f, 1.95f, z + 1f, z + 2.1f, 0, .03f ); foreach ( var (x, y) in new[] { (2f, 1.5f), (5f, 1.5f), (11f, 1.6f), (13.9f, 1.6f), (11.6f, 4.9f) } ) { Pl( "wooden_table_02", x, y, z, 0, .8f ); Pl( "wooden_chair", x - 1.0f, y, z, 0 ); Pl( "wooden_chair", x + 1.0f, y, z, 180 ); }
	// hearth on the east wall, under the chimney
	Use( "brick" ); Box( BRICK, v3( 15.2f, 7.1f, z ), v3( 15.8f, 7.4f, 3.24f ) ); Box( BRICK, v3( 15.2f, 8.4f, z ), v3( 15.8f, 8.7f, 3.24f ) ); Box( BRICK, v3( 15.2f, 7.4f, z + 1.05f ), v3( 15.8f, 8.4f, 3.24f ) ); Box( BRICK, v3( 14.8f, 7f, z - .1f ), v3( 15.2f, 8.8f, z + .04f ) ); Use( "dark" ); Box( PAINTW, v3( 15.7f, 7.4f, z ), v3( 15.8f, 8.4f, z + 1.05f ) ); Use( "raw" ); B( POLISH, 15.05f, 6.98f, z + 1.25f, 15.8f, 8.82f, z + 1.33f ); foreach ( float q in new[] { 7.7f, 7.85f, 8.02f } ) Rod( DARK, v3( 15.35f, q, z + .1f ), v3( 15.6f, q + .1f, z + .12f ), .06f, 7 ); Pl( "lantern", 15.4f, 7.4f, z + 1.33f, 0, 1, false ); Pl( "upholstered_armchair", 14.5f, 6.95f, z, 60 );
	Pl( "picture_frame_01", .22f, 3.2f, 1.95f, 0, 1.3f, false ); Pl( "picture_frame_02", 8.98f + .04f, 7.6f, 1.95f, 0, 1.2f, false );
	Pl( "old_cooker", .6f, 7.5f, z, 0 ); Pl( "old_cooker", .6f, 8.35f, z, 0 ); Counter( v3( 1.35f, 9.2f ), Xp, 2.4f, .6f, .9f, "chrome", GALV, z, .6f ); Pl( "fridge", 6.2f, 9.35f, z, 180, .9f ); Pl( "chestfreezer", 2.6f, 7.25f, z, 90 ); Pl( "toilet_a", 8.43f, 9.2f, z, 180 ); Pl( "sink_01", 6.75f, 8.5f, z, 0 );
}
void ShedFit( float z )
{
	Use( "raw" ); B( WOOD, .8f, 15.05f, z + .86f, 4.6f, 15.75f, z + .93f ); foreach ( float x in new[] { .9f, 2.7f, 4.45f } ) foreach ( float y in new[] { 15.12f, 15.62f } ) B( WOOD, x, y, z, x + .09f, y + .09f, z + .86f ); B( WOOD, .9f, 15.1f, z + .3f, 4.5f, 15.7f, z + .33f ); Pl( "toolchest", 9.2f, 15.4f, z, -90 ); Pl( "oil_drum_a", 11.3f, 15.2f, z, 0 ); Pl( "woodencrate_01", 1.6f, 15.4f, z + .33f, 0, .6f, false );
}
// The end room: its door is one more panel of the partition, and it stands shut.
void Hideaway( float z, float top )
{
	const float Y0 = 6.7f, Y1 = 8.2f, H = 2.3f; ops.Add( (v3( 1.88f, Y0, z ), v3( 2.02f, Y1, z + H )) ); Use( "cream" ); Skin( PAINTW, v3( 2, .2f, z ), Yp, 9.6f, top ); Use( "raw" ); Skin( WOOD, v3( 1.9f, 9.8f, z ), Ym, 9.6f, top ); foreach ( var (y0, y1) in new[] { (Y0 - .001f, Y0), (Y1, Y1 + .001f) } ) Box( WOOD, v3( 1.9f, y0, z ), v3( 2, y1, z + H ) ); Box( WOOD, v3( 1.9f, Y0, z + H ), v3( 2, Y1, z + H + .001f ) );
	Use( "trim" ); for ( int i = 0; i <= 19; i++ ) { float y = .2f + i * .5f; bool cut = y > Y0 - .02f && y < Y1 + .02f; if ( cut && y > Y0 + .1f && y < Y1 - .1f ) { B( PAINTW, 2, y - .03f, z + H + .08f, 2.025f, y + .03f, top ); continue; } float a = MathF.Abs( y - Y0 ) < .02f ? y - .06f : MathF.Abs( y - Y1 ) < .02f ? y : y - .03f; B( PAINTW, 2, a, z, 2.025f, a + .06f, top ); }
	B( PAINTW, 2, .2f, z + H, 2.03f, 9.8f, z + H + .08f ); foreach ( var (a, b) in new[] { (.2f, Y0 - .06f), (Y1 + .06f, 9.8f) } ) { B( PAINTW, 2, a, z, 2.02f, b, z + .14f ); B( PAINTW, 2, a, z + .95f, 2.025f, b, z + 1.03f ); }
	Leaf( "Panel", v3( 1.93f, Y1 - .01f, z ), 0, -94, ("cream", () => { B( PAINTW, 1.93f, Y0 + .008f, z + .012f, 1.999f, Y1 - .008f, z + H - .008f ); }), ("trim", () => { foreach ( float q in new[] { .5f, 1f } ) B( PAINTW, 1.999f, Y0 + q - .03f, z + .012f, 2.025f, Y0 + q + .03f, z + H - .008f ); B( PAINTW, 1.999f, Y0 + .008f, z + .012f, 2.02f, Y1 - .008f, z + .14f ); B( PAINTW, 1.999f, Y0 + .008f, z + .95f, 2.025f, Y1 - .008f, z + 1.03f ); }) );
	Pl( "wooden_table_03", .65f, 3.4f, z, 0 ); Pl( "lantern", .6f, 3.2f, z + .55f, 0, 1, false ); Pl( "books_03", .65f, 3.65f, z + .55f, 15, 1, false ); Pl( "bentwood_chair", 1.35f, 3.4f, z, 180 ); foreach ( var (x, y, h) in new[] { (.75f, 1f, 0f), (.75f, 1.9f, 0f) } ) Pl( "woodencrate_01", x, y, z + h, 0, .8f ); Pl( "wooden_crate_01", 1.1f, 9.2f, z, 90 );
	Use( "ochre" ); Box( PLAST, v3( .2f, 2.35f, z + 1.15f ), v3( .215f, 4.05f, z + 2.05f ) ); Sign( "SMUGGLERS TRACK\nWEST ALONG BREAKER ROAD\nTHEN DOWN TO THE COVE\nSHOW NO LIGHT", v3( .222f, 3.2f, z + 1.6f ), 0, .05f, new Color( .16f, .08f, .05f ) ); Glow( 1.1f, 4f, z + 1.9f, 4, .8f );
}

Cottage( "Row House 1", -56, "h1", false, sun, "trim", 0, false ); Cottage( "Row House 2", -50.98f, "h2", true, oxide, "white", .35f, false ); Cottage( "Row House 3", -45.96f, "h3", false, teal, "navy", .1f, true ); Cottage( "Row House 4", -40.94f, "h4", true, navy, "white", .45f, false ); Cottage( "Row House 5", -35.92f, "h5", false, leafg, "green", .2f, false );
Shop(); Pub(); Shed(); Loft( "Net Loft West", -103.6f, .3f ); Loft( "Net Loft East", -97.6f, 0 );

// ======== Street, pavement, terrace, the hard where boats lie, promenade and sea wall (world x, y; z above YARD)
if ( Part( "Street", v3( 0, 0, YARD ), 0 ) )
{
	void Flat( string st, string m, float x0, float y0, float x1, float y1, float z, float cell = 8 ) { Use( st ); int nx = Math.Max( 1, (int)MathF.Ceiling( (x1 - x0) / cell ) ), ny = Math.Max( 1, (int)MathF.Ceiling( (y1 - y0) / cell ) ); for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) Deck( m, x0 + (x1 - x0) * i / nx, y0 + (y1 - y0) * j / ny, x0 + (x1 - x0) * (i + 1) / nx, y0 + (y1 - y0) * (j + 1) / ny, z, true ); }
	// carriageway: the spur from the road end, then the Row itself
	Use( "street" ); Quad( ASPH, v3( -69.6f, -927.2f, .04f ), v3( -61, -927.2f, .04f ), v3( -61.4f, -904.6f, .048f ), v3( -68.6f, -904.6f, .048f ) ); Flat( "street", ASPH, -108, -934, -18, -927.2f, .04f );
	Slabs( -106, -927.2f, -91, -924.5f, .14f ); Slabs( -61, -927.2f, -17, -924.5f, .14f ); Slabs( -30.85f, -924.5f, -27.7f, -915.6f, .14f ); Slabs( -19.5f, -924.5f, -16.6f, -913, .14f ); Slabs( -17, -931, 4, -923, .14f, 2.6f ); Slabs( .1f, -923, 4, -913, .14f, 2.6f ); Flat( "street", ASPH, -91, -927.2f, -77, -923.6f, .042f );
	// the hard, the promenade, its wall and the steps
	Flat( "stade", GRAVEL, -108, -937.4f, -18, -934, .03f, 9 ); Slabs( -18, -937.4f, 4, -931, .14f, 3 ); Slabs( -113, -940.6f, 6, -937.4f, .14f, 3 );
	float[] gaps = { -110, -62, 0 }; Use( "wallstone" ); var ws = new List<(float a, float b)>(); float at = -113.4f; foreach ( float g in gaps ) { ws.Add( (at, g - 1.5f) ); at = g + 1.5f; } ws.Add( (at, 6.4f) );
	foreach ( var (a, b) in ws ) { Box( STONE, v3( a, -941, -2.4f ), v3( b, -940.6f, .85f ) ); Use( "slab" ); Box( CONC, v3( a - .04f, -941.06f, .85f ), v3( b + .04f, -940.52f, .97f ) ); Use( "wallstone" ); }
	foreach ( float x in new[] { -113.4f, 6f } ) { Box( STONE, v3( x, -940.6f, -2.4f ), v3( x + .4f, -937.4f, .85f ) ); Use( "slab" ); Box( CONC, v3( x - .06f, -940.5f, .85f ), v3( x + .46f, -937.34f, .97f ) ); Use( "wallstone" ); }
	const float FOOT = 12.5f - YARD; const int SN = 9; const float SG = (943 - 941) / (float)(SN - 1), SR = (.14f - FOOT) / SN;   // nine risers of 0.19 m
	foreach ( float g in gaps ) { Use( "slab" ); Box( CONC, v3( g - 1.5f, -941, -3 ), v3( g + 1.5f, -940.58f, .14f ) ); for ( int k = 1; k < SN; k++ ) Box( CONC, v3( g - 1.5f, -941 - k * SG, -3 ), v3( g + 1.5f, -941 - (k - 1) * SG, .14f - k * SR ) ); Use( "wallstone" ); foreach ( int k in new[] { -1, 1 } ) Box( STONE, v3( g + k * 1.7f - .2f, -943, -3 ), v3( g + k * 1.7f + .2f, -941, .3f ) ); }
	StreetFit(); Done();
}
// ---- Boats, nets, pots and street furniture (z above YARD)
void Boat( float x, float y, float z, float yaw, float len, float beam, float h, string style, bool cabin )
{
	float ca = MathF.Cos( yaw * MathF.PI / 180 ), sa = MathF.Sin( yaw * MathF.PI / 180 ); const int N = 10; var x0y = v3( x, y, z ); Vector3 X( float a, float b, float c ) => v3( x + a * ca - b * sa, y + a * sa + b * ca, z + c );
	float Hb( float s ) => MathF.Max( .025f, beam / 2 * (s < .5f ? .8f + .2f * MathF.Sin( s * MathF.PI ) : MathF.Pow( MathF.Max( 0, MathF.Cos( (s - .5f) * MathF.PI ) ), .65f )) ); float Tp( float s ) => h * (1 + .35f * s * s); float Kl( float s ) => .3f * h * s * s * s;
	Vector3 P( int i, int j, int k, float inset ) { float s = (float)i / N, b = MathF.Max( .012f, Hb( s ) - inset ), t = Tp( s ), kl = Kl( s ) + inset; var (f, g) = j switch { 0 => (0f, kl), 1 => (.55f, kl + (t - kl) * .14f), 2 => (.88f, kl + (t - kl) * .5f), _ => (1f, t) }; return X( s * len, k * b * f, g ); }
	void F4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool flip ) { float l0 = (a - x0y).Length / 2.2f, l1 = (b - x0y).Length / 2.2f; var p = new[] { a, b, c, d }; var t = new Vector2[] { new( l0, .36f ), new( l1, .36f ), new( l1, .16f ), new( l0, .16f ) }; if ( flip ) { Array.Reverse( p ); Array.Reverse( t ); } Face( m, p, t ); }
	for ( int i = 0; i < N; i++ ) for ( int j = 0; j < 3; j++ ) foreach ( int k in new[] { -1, 1 } ) { Use( j == 0 ? "antifoul" : style ); F4( PAINTW, P( i, j, k, 0 ), P( i + 1, j, k, 0 ), P( i + 1, j + 1, k, 0 ), P( i, j + 1, k, 0 ), k > 0 ); Use( "raw" ); F4( WOOD, P( i, j, k, .04f ), P( i + 1, j, k, .04f ), P( i + 1, j + 1, k, .04f ), P( i, j + 1, k, .04f ), k < 0 ); }
	for ( int j = 0; j < 3; j++ ) { Use( style ); F4( PAINTW, P( 0, j, 1, 0 ), P( 0, j, -1, 0 ), P( 0, j + 1, -1, 0 ), P( 0, j + 1, 1, 0 ), false ); Use( "raw" ); F4( WOOD, X( .05f, 0, 0 ) + (P( 0, j, 1, .03f ) - X( 0, 0, 0 )), X( .05f, 0, 0 ) + (P( 0, j, -1, .03f ) - X( 0, 0, 0 )), X( .05f, 0, 0 ) + (P( 0, j + 1, -1, .03f ) - X( 0, 0, 0 )), X( .05f, 0, 0 ) + (P( 0, j + 1, 1, .03f ) - X( 0, 0, 0 )), true ); }
	Use( "trim" ); for ( int i = 0; i < N; i++ ) foreach ( int k in new[] { -1, 1 } ) T( PAINTW, P( i, 3, k, .01f ), P( i + 1, 3, k, .01f ), .08f, .06f, false ); T( PAINTW, P( 0, 3, -1, 0 ), P( 0, 3, 1, 0 ), .07f, .07f ); T( PAINTW, X( len, 0, Kl( 1 ) ), X( len + .05f, 0, Tp( 1 ) + .12f ), .07f, .09f ); Use( "raw" ); foreach ( float s in new[] { .18f, .42f, .68f } ) T( WOOD, X( s * len, -Hb( s ) * .9f, h * .72f ), X( s * len, Hb( s ) * .9f, h * .72f ), .26f, .04f );
	foreach ( float s in new[] { .2f, .66f } ) { float k0 = Kl( s ); foreach ( int k in new[] { -1, 1 } ) { T( DARK, X( s * len, k * beam * .55f, -.5f ), X( s * len, k * beam * .3f, h * .32f ), .1f, .1f ); } T( DARK, X( s * len, -beam * .5f, -.12f + k0 ), X( s * len, beam * .5f, -.12f + k0 ), .16f, .2f ); }
	if ( !cabin ) return; float c0 = .5f * len, c1 = .74f * len, w = beam * .3f, zt = h + 1.45f; Use( "white" ); foreach ( int k in new[] { -1, 1 } ) { T( PAINTW, X( c0, k * w, h * .45f ), X( c0, k * w, zt ), .07f, .07f ); T( PAINTW, X( c1, k * w, h * .45f ), X( c1, k * w, zt ), .07f, .07f ); T( PAINTW, X( c0, k * w, h * .8f ), X( c1, k * w, h * .8f ), .05f, h * .75f ); T( PAINTW, X( c0, k * w, zt - .08f ), X( c1, k * w, zt - .08f ), .05f, .18f ); } T( PAINTW, X( c1, -w, h * .8f ), X( c1, w, h * .8f ), .05f, h * .75f ); T( PAINTW, X( c1, -w, zt - .08f ), X( c1, w, zt - .08f ), .05f, .18f ); Use( style ); T( PAINTW, X( c0 - .2f, 0, zt + .04f ), X( c1 + .2f, 0, zt + .04f ), beam * .72f, .07f ); Use( "steel" ); Rod( GALV, X( c0 + .3f, 0, zt ), X( c0 + .3f, 0, zt + 1.6f ), .03f );
}
void Pot( float x, float y, float z, float yaw )
{	// lobster pot: slatted base, three hoops and netting ribs
	float ca = MathF.Cos( yaw * MathF.PI / 180 ), sa = MathF.Sin( yaw * MathF.PI / 180 ); Vector3 X( float a, float b, float c ) => v3( x + a * ca - b * sa, y + a * sa + b * ca, z + c ); Use( "raw" ); foreach ( float b in new[] { -.2f, 0, .2f } ) T( WOOD, X( -.36f, b, .03f ), X( .36f, b, .03f ), .09f, .04f, false );
	Use( "net" ); Vector3 A( float a, int i ) { float q = MathF.PI * i / 4; return X( a, .25f * MathF.Cos( q ), .05f + .36f * MathF.Sin( q ) ); } foreach ( float a in new[] { -.34f, 0, .34f } ) for ( int i = 0; i < 4; i++ ) T( WOOD, A( a, i ), A( a, i + 1 ), .03f, .03f, false ); for ( int i = 1; i < 4; i++ ) T( WOOD, A( -.34f, i ), A( .34f, i ), .025f, .025f, false );
}
void NetRack( float x0, float x1, float y )
{
	Use( "post" ); int n = (int)MathF.Round( (x1 - x0) / 2.4f ); for ( int i = 0; i <= n; i++ ) { float x = x0 + (x1 - x0) * i / n; T( WOOD, v3( x, y - .5f, -.3f ), v3( x, y, 1.9f ), .09f, .09f ); T( WOOD, v3( x, y + .5f, -.3f ), v3( x, y, 1.9f ), .09f, .09f ); } T( WOOD, v3( x0 - .3f, y, 1.92f ), v3( x1 + .3f, y, 1.92f ), .09f, .09f );
	Use( "net" ); for ( float x = x0; x < x1; x += .15f ) { float d = .5f + .35f * N1( x * .8f ), o = .1f + .08f * N1( x * 2 ); foreach ( int k in new[] { -1, 1 } ) T( WOOD, v3( x, y + k * .05f, 1.94f ), v3( x + .16f, y + k * o, 1.9f - d - .5f ), .009f, .009f, false ); } for ( int j = 1; j < 8; j++ ) foreach ( int k in new[] { -1, 1 } ) T( WOOD, v3( x0, y + k * (.05f + j * .02f), 1.92f - j * .15f ), v3( x1, y + k * (.05f + j * .02f), 1.92f - j * .15f ), .012f, .012f, false );
}
void StreetFit()
{
	Style( "antifoul", .34f, .1f, .08f ); Style( "net", .16f, .28f, .26f, false, 0, false );
	Boat( -54, -935.7f, .62f, 3, 7.2f, 2.5f, 1.15f, "navy", true ); Boat( -79, -935.7f, .55f, 178, 5.4f, 2f, .85f, "red", false ); Boat( -36, -935.8f, .55f, 4, 5f, 1.9f, .8f, "green", false ); Boat( -100, -935.7f, .6f, -2, 6.6f, 2.3f, 1.05f, "h2", true );
	NetRack( -77, -69.8f, -935.7f ); NetRack( -45.4f, -38.2f, -935.7f ); foreach ( var (x, y, z, a) in new[] { (-58.4f, -936.2f, .03f, 10f), (-57.5f, -936.3f, .03f, 0f), (-58f, -936.2f, .45f, 5f), (-58.3f, -935.2f, .03f, 95f), (-22.6f, -935.6f, .03f, 20f), (-21.7f, -935.4f, .03f, 8f), (-22.2f, -935.5f, .45f, 14f), (-88.2f, -936.2f, .03f, 0f), (-87.3f, -936.3f, .03f, 5f), (-88f, -935.2f, .03f, 80f) } ) Pot( x, y, z, a );
	foreach ( var (x, y, a) in new[] { (-68f, -935.6f, 4f), (-28.6f, -935.7f, 12f), (-103.5f, -935.7f, 0f), (-25.4f, -935.5f, 30f) } ) Pl( "pallet", x, y, .03f, a ); foreach ( var (x, y, a) in new[] { (-28.6f, -935.7f, 10f), (-103.5f, -935.7f, 5f) } ) Pl( "woodencrate_01", x, y, .18f, a ); Pl( "wheelbarrow", -90.8f, -935.7f, .03f, 40 ); Pl( "oil_drum_a", -77.3f, -919.5f, -.12f, 0 ); Pl( "tyre", -76.8f, -921.4f, -.1f, 0 );
	foreach ( float x in new[] { -98f, -74f, -44f, -20f } ) Pl( "street_lamp_short", x, -927f, .14f, -90 ); foreach ( float x in new[] { -86f, -35f, -6f } ) Pl( "street_lamp_short", x, -937.8f, .14f, 90 ); foreach ( float x in new[] { -92f, -76f, -52f, -40f, -26f, -14f } ) Pl( "timber_park_bench", x, -938f, .14f, -90 ); Pl( "blackbin", -48.5f, -937.9f, .14f, 0 ); Pl( "blackbin", -18.6f, -925.2f, .14f, 0 );
	foreach ( var (x, y) in new[] { (-14.4f, -928f), (-4.8f, -928f), (-1.4f, -935f), (-12f, -934.6f), (2.4f, -914.4f) } ) Pl( "bench_table_01", x, y, .14f, 0 ); Use( "post" ); for ( float x = -16.8f; x < 1f; x += 2.95f ) if ( x is < -9 or > -6 ) { T( WOOD, v3( x, -931.2f, 0 ), v3( x, -931.2f, 1f ), .14f, .14f ); } Use( "rope" ); foreach ( var (a, b) in new[] { (-16.8f, -13.85f), (-13.85f, -10.9f), (-5f, -2.05f), (-2.05f, .9f) } ) { for ( int i = 0; i < 6; i++ ) { Vector3 Q( int k ) { float q = k / 6f; return v3( a + (b - a) * q, -931.2f, .86f - .8f * q * (1 - q) ); } T( RUBBER, Q( i ), Q( i + 1 ), .03f, .03f, false ); } }
	// bollards that close the street end to cars, and an old capstan on the hard
	Use( "black" ); for ( float y = -933.3f; y < -927.5f; y += 1.45f ) Lathe( STEELP, v3( -17.7f, y, .04f ), new[] { (.13f, 0f), (.1f, .1f), (.09f, .75f), (.12f, .8f), (.1f, .9f), (0f, .93f) }, 10, .6f ); Lathe( STEELP, v3( -65.6f, -935.8f, .03f ), new[] { (.55f, 0f), (.5f, .12f), (.24f, .3f), (.2f, .8f), (.36f, 1f), (.36f, 1.12f), (0f, 1.16f) }, 14, .6f );
	// yards behind the houses: slab at floor level, stone walls with a gap to the back lane
	for ( int i = 0; i < 5; i++ ) { float x = -56 + i * 5.02f; Slabs( x + .1f, -916, x + 4.9f, -913.4f, .14f, 1.6f ); Use( "wallstone" ); Box( STONE, v3( x - .12f, -916.02f, -.5f ), v3( x + .12f, -910.4f, 1.25f ) ); Box( STONE, v3( x + 2.2f, -910.6f, -.5f ), v3( x + 4.9f, -910.4f, 1.25f ) ); Box( STONE, v3( x + .12f, -910.6f, -.5f ), v3( x + .7f, -910.4f, 1.25f ) ); } Use( "wallstone" ); Box( STONE, v3( -31.02f, -916.02f, -.5f ), v3( -30.78f, -910.4f, 1.25f ) );
	Slabs( -27.6f, -915.5f, -19.5f, -913, .14f ); Slabs( -16.5f, -913, 0, -910.8f, .14f ); Slabs( -78, -910.4f, -76.2f, -906.6f, .1f );
	foreach ( var (x, y) in new[] { (-19f, -917f), (-20.1f, -913.7f) } ) Pl( "water_drum_01", x, y, .14f, 0 ); foreach ( var (x, y) in new[] { (-8f, -911.4f), (-9f, -911.4f) } ) Pl( "blackbin", x, y, .14f, 0 ); Pl( "wall_light", -8.5f, -923.1f, 2.75f, -90 );
}
return new { faceTotal, lampCount, doorCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
