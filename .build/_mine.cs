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

#line 1 "mine.cs"
// Copperhead Mine: surface works, haulage tunnel, two working levels, stope, flooded cavern, upper exit, player chamber.
// Run: python sb.py cs lib.cs mine.cs       Writes tools/holes_mine.json (terrain openings); world.cs applies it.
// The workings are one signed distance field turned into a single watertight rock skin, so junctions cannot leak.
const string ROUGH = "materials/sbox/wall/concrete_rough_a.vmat", SLAB = "floor_concrete_a", STUCCO = "plastere", PAINTED = "metal_painted_c", FLAKED = "metal_painted_c_rust", RUST = "materials/sbox/trimsheets/metal/rust_trim.vmat",
	WOOD = "materials/sbox/floor/wooden_flooring_c_dirty.vmat", CHECK = "materials/sbox/floor/tile_c.vmat", TILES = "materials/sbox/wall/tile_a.vmat", CEIL = "materials/sbox/ceiling/ceiling_tiles_a.vmat", GLASS = "materials/sbox/glass/glass_a.vmat", FROST = "glass_dotted_a",
	RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", GRAVEL = "floor_gravel_sand_a", TAR = "materials/sbox/roof/roof_bitumen_panels.vmat", ROCK = "cliff_rock_b", LIGHT = "materials/sbox/fx/light_100.vmat", BLOCKS = "materials/sbox/wall/block_c.vmat", OLDTAR = "floor_damaged_asphalt", TIMB = "wood_trim_02", GLOSS = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( ROUGH, SLAB, STUCCO, PAINTED, FLAKED, RUST, WOOD, CHECK, TILES, CEIL, GLASS, FROST, RUBBER, GRAVEL, TAR, ROCK, LIGHT, BLOCKS, OLDTAR, TIMB, GLOSS );
await Models( @"lantern pendant_light wooden_crate old_bench metaldoor02a metaldoor03a wooden_door_01a electricalindustrialpanel1 weapon_crate butcher_desk_01 modern_shelving_a6 cabinetb old_window" );
repeat[ROUGH] = 3.2f; repeat[SLAB] = 3.2f; repeat[CHECK] = 2.4f; repeat[RUBBER] = 6; repeat[OLDTAR] = 6; repeat[ROCK] = 5.5f; repeat[WOOD] = 2.4f; repeat[RUST] = 3.2f; repeat[PAINTED] = 3.2f; repeat[FLAKED] = 3.2f; repeat[GRAVEL] = 3.4f;
var root = Root( "Copperhead Mine" ); int lampCount = 0;
GameObject Area( string n ) { var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); return g; }
Vector3 V( float x, float y, float z ) => new( x, y, z );

// ---- Finishes: every face goes into a named finish, then Commit() places the area and merges one mesh per finish.
var finish = new Dictionary<string, (Color c, bool solid, float smooth, bool shadow)>
{
	["plain"] = (Color.White, true, 0, true), ["concrete"] = (new( .86f, .82f, .75f ), true, 0, true), ["cream"] = (new( .93f, .86f, .70f ), true, 0, true), ["teal"] = (new( .30f, .50f, .48f ), true, 0, true),
	["red"] = (new( .62f, .20f, .14f ), true, 0, true), ["cladding"] = (new( .74f, .71f, .63f ), true, 0, false), ["roof"] = (new( .66f, .60f, .53f ), true, 0, false), ["steel"] = (new( .34f, .37f, .37f ), true, 0, true),
	["dark"] = (new( .13f, .13f, .14f ), true, 0, true), ["timber"] = (new( .66f, .58f, .50f ), true, 0, true), ["white"] = (new( .90f, .88f, .82f ), true, 0, true), ["ground"] = (new( .56f, .47f, .39f ), true, 40, false), ["lot"] = (new( .60f, .57f, .53f ), true, 40, false), ["caster"] = (Color.White, false, 0, true),
	["glass"] = (Color.White, true, 0, false), ["wire"] = (new( .07f, .07f, .07f ), false, 0, false), ["tyre"] = (new( .30f, .29f, .28f ), true, 50, true), ["round"] = (new( .70f, .66f, .58f ), true, 45, true), ["drum"] = (new( .52f, .20f, .13f ), true, 45, true),
	["drumblue"] = (new( .24f, .34f, .42f ), true, 45, true), ["rock"] = (new( .92f, .84f, .74f ), true, 55, true), ["mark"] = (new( .30f, .28f, .26f ), false, 0, false), ["lit"] = (new( 1f, .93f, .8f ), false, 0, false), ["yellow"] = (new( .80f, .58f, .14f ), true, 0, true)
};
var bins = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
void On( string f, Action build ) { var keep = faces.ToList(); faces.Clear(); build(); if ( !bins.TryGetValue( f, out var l ) ) bins[f] = l = new(); l.AddRange( faces ); faces.Clear(); faces.AddRange( keep ); }
Vector3 origin = default; float heading = 0;
Vector3 W( Vector3 v ) => origin + Rotation.FromYaw( heading ) * v;
void Frame( Vector3 o, float yaw = 0 ) { origin = o; heading = yaw; }
void Commit( GameObject parent )
{
	foreach ( var (f, l) in bins ) for ( int k = 0; k < l.Count; k += 5000 )
	{
		cancellationToken.ThrowIfCancellationRequested();
		faces.AddRange( l.Skip( k ).Take( 5000 ).Select( q => (q.m, q.p.Select( W ).ToArray(), q.uv) ) );
		var s = finish[f]; var mc = Flush( f, parent, s.solid, s.smooth, s.c, s.shadow ); if ( f == "caster" ) mc.RenderType = ModelRenderer.ShadowRenderType.ShadowsOnly;
	}
	bins.Clear();
}
GameObject Item( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Color? tint = null, bool solid = true, Rotation? local = null )
	=> Put( id, W( at ), 0, parent, scale, Rotation.FromYaw( heading ) * (local ?? Rotation.FromYaw( yaw )), solid, tint );
void Light( Vector3 at, float r, Color c, GameObject parent ) { Lamp( W( at ), r, c, parent ); lampCount++; }
void Label( string text, Vector3 at, float yaw, float height, Color c, GameObject parent, int weight = 700 )
{
	var go = new GameObject( true, "Lettering" ); go.Parent = parent; go.WorldPosition = W( at ) * U; go.WorldRotation = Rotation.FromYaw( heading + yaw + 180 );
	var t = go.Components.Create<TextRenderer>(); t.TextScope = new TextRendering.Scope( text, c, 96, "Roboto", weight ); t.Scale = height * U / 70f; t.FogStrength = 1;
}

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


// ======================================================================= Layout. Main level 66, shaft level 57.5, upper exit 79.4.
const float L1 = 66f, L2 = 57.5f, UP = 79.45f;
float G0( float x, float y ) => Ground( x, y );
var drives = new List<(string id, float w, float h, Vector3[] p)>();
Vector3[] Curve( params Vector3[] c )
{
	var o = new List<Vector3>(); for ( int k = 0; k + 1 < c.Length; k++ ) { var a = c[Math.Max( 0, k - 1 )]; var b = c[k]; var d = c[k + 1]; var e = c[Math.Min( c.Length - 1, k + 2 )]; int n = Math.Max( 1, (int)MathF.Round( (d - b).Length ) ); for ( int q = 0; q < n; q++ ) { float t = q / (float)n; var m = ((d - a) * .5f); var m2 = ((e - b) * .5f); float t2 = t * t, t3 = t2 * t; var v = b * (2 * t3 - 3 * t2 + 1) + m * (t3 - 2 * t2 + t) + d * (-2 * t3 + 3 * t2) + m2 * (t3 - t2); v.z = b.z + (d.z - b.z) * t; o.Add( v ); } } o.Add( c[^1] ); return o.ToArray();
}
void Drive( string id, float w, float h, params Vector3[] c ) => drives.Add( (id, w, h, Curve( c )) );
float zf = G0( -813, -935 ) + .1f;
Drive( "haulage", 5.4f, 4.0f, V( -815, -935, zf ), V( -809, -935, zf + .05f ), V( -790, -936, L1 ), V( -768, -941, L1 ), V( -745, -944, L1 ) );
Drive( "haulage inner", 3.7f, 3.2f, V( -745, -944, L1 ), V( -723, -948, L1 ) );
Drive( "base drive", 5.2f, 4.0f, V( -770, -940.5f, L1 ), V( -771, -955, L1 ) );
Drive( "rest drive", 2.2f, 2.6f, V( -757, -942.5f, L1 ), V( -757, -931, L1 ) );
Drive( "magazine drive", 2.6f, 2.6f, V( -738, -945, L1 ), V( -738.4f, -937, L1 ), V( -733, -931.5f, L1 ) );
Drive( "old heading", 2.6f, 2.7f, V( -747, -944, L1 ), V( -749.5f, -951, L1 ), V( -747, -957, L1 ) );
Drive( "collapsed drift", 3.2f, 3.0f, V( -723, -948.5f, L1 ), V( -702, -950.5f, L1 ) );
Drive( "bypass", 2.6f, 2.8f, V( -723, -947, L1 ), V( -719.5f, -937.5f, L1 ), V( -710, -935.5f, L1 ), V( -704.5f, -942, L1 ), V( -703, -950, L1 ) );
Drive( "incline", 3.2f, 2.9f, V( -724, -949, L1 ), V( -723, -964, L1 - 2.4f ), V( -709, -973, L1 - 5.4f ), V( -692, -977, L2 ) );
Drive( "shaft level", 3.0f, 2.8f, V( -843, -922, L2 ), V( -822, -932, L2 ), V( -795, -951, L2 ), V( -765, -973, L2 ), V( -736, -974, L2 ), V( -712, -983, L2 ), V( -692, -977, L2 ) );
Drive( "stope bottom", 3.2f, 2.9f, V( -692, -977, L2 ), V( -688, -962, L2 ) );
Drive( "east drift", 3.0f, 2.8f, V( -692, -977, L2 ), V( -672, -976, L2 ), V( -660, -971, L2 ), V( -656, -965, L2 ) );
Drive( "north return", 3.0f, 2.8f, V( -653, -957, L2 ), V( -656, -943, L2 ), V( -668, -943.5f, L2 ), V( -680, -951, L2 ) );
Drive( "prospect", 2.8f, 2.5f, V( -738, -974, L2 ), V( -742, -963, L2 ), V( -737, -954, L2 ) );
Drive( "south prospect", 2.3f, 2.5f, V( -672, -976, L2 ), V( -669, -988, L2 ) );
Drive( "upper incline", 2.7f, 2.8f, V( -738, -945, L1 ), V( -733, -961, L1 + 4.8f ), V( -737, -975, L1 + 9.2f ), V( -747, -982, UP - .15f ), V( -753, -983, UP ), V( -761, -983.2f, UP ) );
Drive( "crack", 2.0f, 2.5f, V( -647, -966, L2 - .6f ), V( -642.5f, -969.5f, L2 - .2f ), V( -637, -969, L2 ), V( -633, -964, L2 ) );
var halls = new List<(string id, Vector3 c, float a, float b, float h, float n, float dish)> {
	("player base", V( -771, -961, L1 ), 11.6f, 10.2f, 6.4f, 5, 0), ("junction", V( -771.5f, -942.5f, L1 ), 5.6f, 4.4f, 4.3f, 2.6f, 0), ("ledge", V( -698.5f, -950.5f, L1 ), 5.8f, 4.8f, 4.3f, 3, 0), ("siding", V( -680.6f, -979f, L2 ), 2.7f, 1.9f, 2.8f, 3, 0), ("rest room", V( -757, -929.5f, L1 ), 4.8f, 3.5f, 3.1f, 4, 0), ("magazine", V( -732.5f, -930.5f, L1 ), 3f, 2.6f, 2.7f, 4, 0), ("station", V( -723, -948, L1 ), 5.4f, 4.8f, 4.4f, 3, 0),
	("stope", V( -688, -954, L2 ), 14.4f, 10.4f, 12.6f, 2.8f, 0), ("flooded cavern", V( -652, -961.5f, L2 ), 10f, 7.6f, 6f, 2.4f, 1.7f), ("vault", V( -631, -961, L2 ), 4.8f, 4.2f, 4.4f, 2.6f, 0) };
var plugs = new[] { (V( -711.5f, -949.7f, 0 ), 2.7f, L1), (V( -647.2f, -963.2f, 0 ), 1.35f, L2) };   // collapse; pillar in front of the vault passage
var mounds = new[] { (c: V( -798, -935, 63.5f ), r: V( 13.6f, 9.2f, 13f )), (c: V( -747.5f, -982.8f, 77.5f ), r: V( 10f, 7f, 9f )) };
const float SX = -843, SY = -922, SH = 1.55f;   // shaft

float N3( float x, float y, float z )
{
	int i = (int)MathF.Floor( x ), j = (int)MathF.Floor( y ), k = (int)MathF.Floor( z ); float u = x - i, v = y - j, w = z - k; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); w = w * w * (3 - 2 * w); int s = k * 7919;
	float A( int a, int b, int c ) => Hash( i + a + s + c * 7919, j + b - (k + c) * 104729 ); float L( float a, float b, float t ) => a + (b - a) * t;
	return L( L( L( A( 0, 0, 0 ), A( 1, 0, 0 ), u ), L( A( 0, 1, 0 ), A( 1, 1, 0 ), u ), v ), L( L( A( 0, 0, 1 ), A( 1, 0, 1 ), u ), L( A( 0, 1, 1 ), A( 1, 1, 1 ), u ), v ), w );
}
float Mound( Vector3 p ) { float best = 1e9f; foreach ( var (c, r) in mounds ) { var q = p - c; float k = MathF.Pow( MathF.Pow( MathF.Abs( q.x / r.x ), 2.6f ) + MathF.Pow( MathF.Abs( q.y / r.y ), 2.6f ) + MathF.Pow( MathF.Abs( q.z / r.z ), 2.6f ), 1 / 2.6f ); best = MathF.Min( best, (k - 1) * MathF.Min( r.x, r.y ) ); } return best > 6 ? best : best - (N3( p.x * .28f, p.y * .28f, p.z * .45f ) - .35f) * 2.4f - (N3( p.x * .8f, p.y * .8f, p.z * 1.3f ) - .5f) * .9f; }

// ---- Signed distance field of everything dug out, sampled at 0.64 m.
const float CS = .64f, OX = -851, OY = -997, OZ = 53; const int GX = 357, GY = 141, GZ = 52;
var sd = new float[GX * GY * GZ]; Array.Fill( sd, 9f ); var above = new float[GX * GY * GZ]; int Id( int i, int j, int k ) => (k * GY + j) * GX + i;
void Splat( Vector3 lo, Vector3 hi, Func<Vector3, (float d, float zr)> f )
{
	int i0 = Math.Max( 0, (int)((lo.x - OX) / CS) ), i1 = Math.Min( GX - 1, (int)((hi.x - OX) / CS) + 1 ), j0 = Math.Max( 0, (int)((lo.y - OY) / CS) ), j1 = Math.Min( GY - 1, (int)((hi.y - OY) / CS) + 1 ), k0 = Math.Max( 0, (int)((lo.z - OZ) / CS) ), k1 = Math.Min( GZ - 1, (int)((hi.z - OZ) / CS) + 1 );
	for ( int k = k0; k <= k1; k++ ) for ( int j = j0; j <= j1; j++ ) for ( int i = i0; i <= i1; i++ ) { var (d, zr) = f( V( OX + i * CS, OY + j * CS, OZ + k * CS ) ); int o = Id( i, j, k ); if ( d < sd[o] ) { sd[o] = d; above[o] = zr; } }
}
await Task.Run( () =>
{
	foreach ( var (id, w, h, p) in drives ) for ( int q = 0; q + 1 < p.Length; q++ )
	{
		var a = p[q]; var b = p[q + 1]; var e = (b - a).WithZ( 0 ); float l2 = e.LengthSquared, hw = w / 2, m = hw + 2.2f, zs = h * .42f;
		Splat( V( MathF.Min( a.x, b.x ) - m, MathF.Min( a.y, b.y ) - m, MathF.Min( a.z, b.z ) - 1.6f ), V( MathF.Max( a.x, b.x ) + m, MathF.Max( a.y, b.y ) + m, MathF.Max( a.z, b.z ) + h + 1.8f ), v =>
		{
			float t = Math.Clamp( ((v.x - a.x) * e.x + (v.y - a.y) * e.y) / l2, 0, 1 ), dx = a.x + e.x * t - v.x, dy = a.y + e.y * t - v.y, s = MathF.Sqrt( dx * dx + dy * dy ), zr = v.z - (a.z + (b.z - a.z) * t), d = s - hw;
			if ( zr > zs ) { float u = (zr - zs) / (h - zs); d = (MathF.Pow( MathF.Pow( s / hw, 2.6f ) + MathF.Pow( u, 2.6f ), 1 / 2.6f ) - 1) * MathF.Min( hw, h - zs ); } return (MathF.Max( d, -zr ), zr);
		} );
	}
	foreach ( var (id, c, a, b, h, n, dish) in halls ) Splat( c - V( a + 2, b + 2, 3.6f ), c + V( a + 2, b + 2, h + 2 ), v =>
	{
		float r = MathF.Pow( MathF.Pow( MathF.Abs( v.x - c.x ) / a, n ) + MathF.Pow( MathF.Abs( v.y - c.y ) / b, n ), 1 / n ), zr = v.z - c.z + dish * Smooth( 1.02f, .55f, r ), roof = h * (1 - .32f * MathF.Pow( r, 3 ));
		return (MathF.Max( MathF.Max( (r - 1) * MathF.Min( a, b ), (v.z - c.z - roof) * .9f ), -zr ), zr);
	} );
	Splat( V( SX - 3, SY - 3, L2 - 1 ), V( SX + 3, SY + 3, 68 ), v => (MathF.Max( MathF.Max( MathF.Abs( v.x - SX ), MathF.Abs( v.y - SY ) ) - SH, L2 - v.z ), v.z - L2) );
	for ( int k = 0; k < GZ; k++ ) for ( int j = 0; j < GY; j++ ) for ( int i = 0; i < GX; i++ )
	{
		int o = Id( i, j, k ); if ( sd[o] > 2.4f ) continue; var v = V( OX + i * CS, OY + j * CS, OZ + k * CS );
		foreach ( var (c, r, z) in plugs ) if ( MathF.Abs( v.z - z ) < 8 ) { float q = MathF.Sqrt( (v.x - c.x) * (v.x - c.x) + (v.y - c.y) * (v.y - c.y) ); sd[o] = MathF.Max( sd[o], r + (N3( v.x * .7f, v.y * .7f, v.z * .7f ) - .5f) * 1.1f - q ); }
		// Three scales of break: slabs, blocks, chips. Mostly outwards, so clearances survive; floors stay walkable.
		bool shaft = MathF.Abs( v.x - SX ) < 2.6f && MathF.Abs( v.y - SY ) < 2.6f && above[o] > 3; float rough = shaft ? .15f : Smooth( .15f, 1.3f, above[o] ), n1 = N3( v.x * .31f, v.y * .31f, v.z * .42f ), n2 = N3( v.x * .85f + 9, v.y * .85f, v.z * 1.15f ), n3 = 1 - MathF.Abs( N3( v.x * .52f, v.y * .52f + 31, v.z * .9f ) * 2 - 1 );
		sd[o] -= rough * ((n1 - .22f) * 1.0f + (n2 - .4f) * .5f + (n3 - .5f) * .35f) + (1 - rough) * (n2 - .5f) * .12f;
	}
} );
float At( Vector3 v )
{
	float x = Math.Clamp( (v.x - OX) / CS, 0, GX - 1.01f ), y = Math.Clamp( (v.y - OY) / CS, 0, GY - 1.01f ), z = Math.Clamp( (v.z - OZ) / CS, 0, GZ - 1.01f ); int i = (int)x, j = (int)y, k = (int)z; x -= i; y -= j; z -= k;
	float R( int b, int c ) => sd[Id( i, j + b, k + c )] * (1 - x) + sd[Id( i + 1, j + b, k + c )] * x; return (R( 0, 0 ) * (1 - y) + R( 1, 0 ) * y) * (1 - z) + (R( 0, 1 ) * (1 - y) + R( 1, 1 ) * y) * z;
}
// Surface nets: one welded, watertight skin over the whole field.
List<(Vector3[] p, Vector3 n)> Net( Func<int, int, int, float> f, float ox, float oy, float oz, int nx, int ny, int nz )
{
	var vert = new Dictionary<int, Vector3>(); var res = new List<(Vector3[], Vector3)>(); int K( int i, int j, int k ) => (k * ny + j) * nx + i;
	for ( int k = 0; k + 1 < nz; k++ ) for ( int j = 0; j + 1 < ny; j++ ) for ( int i = 0; i + 1 < nx; i++ )
	{
		var c = new float[8]; int m = 0; for ( int b = 0; b < 8; b++ ) { c[b] = f( i + (b & 1), j + ((b >> 1) & 1), k + (b >> 2) ); if ( c[b] < 0 ) m |= 1 << b; } if ( m is 0 or 255 ) continue;
		var s = Vector3.Zero; int n = 0; for ( int b = 0; b < 8; b++ ) for ( int a = 0; a < 3; a++ ) { int e = b | (1 << a); if ( e == b || (c[b] < 0) == (c[e] < 0) ) continue; float t = c[b] / (c[b] - c[e]); var p = V( b & 1, (b >> 1) & 1, b >> 2 ); if ( a == 0 ) p.x += t; else if ( a == 1 ) p.y += t; else p.z += t; s += p; n++; }
		s /= n; s = V( Math.Clamp( s.x, .05f, .95f ), Math.Clamp( s.y, .05f, .95f ), Math.Clamp( s.z, .05f, .95f ) ); vert[K( i, j, k )] = V( ox + (i + s.x) * CS, oy + (j + s.y) * CS, oz + (k + s.z) * CS );
	}
	for ( int k = 1; k + 1 < nz; k++ ) for ( int j = 1; j + 1 < ny; j++ ) for ( int i = 1; i + 1 < nx; i++ )
	{
		bool a = f( i, j, k ) < 0; for ( int ax = 0; ax < 3; ax++ )
		{
			bool b = f( i + (ax == 0 ? 1 : 0), j + (ax == 1 ? 1 : 0), k + (ax == 2 ? 1 : 0) ) < 0; if ( a == b ) continue;
			var ks = ax == 0 ? new[] { K( i, j - 1, k - 1 ), K( i, j, k - 1 ), K( i, j, k ), K( i, j - 1, k ) } : ax == 1 ? new[] { K( i - 1, j, k - 1 ), K( i - 1, j, k ), K( i, j, k ), K( i, j, k - 1 ) } : new[] { K( i - 1, j - 1, k ), K( i, j - 1, k ), K( i, j, k ), K( i - 1, j, k ) };
			if ( ks.Any( q => !vert.ContainsKey( q ) ) ) continue; var p = ks.Select( q => vert[q] ).ToArray(); if ( a ) p = p.Reverse().ToArray();   // default order faces +axis
			res.Add( (p, Vector3.Cross( p[2] - p[0], p[3] - p[1] ).Normal) );
		}
	}
	return res;
}

// ---- Terrain openings, written for world.cs: every ground cell that would cut through the workings.
{
	var cells = new List<object>(); const float C = 1.25f; int n0 = 0;
	for ( float x = MathF.Floor( (-852 + 1280) / C ) * C - 1280 + C / 2; x < -735; x += C ) for ( float y = MathF.Floor( (-997 + 1280) / C ) * C - 1280 + C / 2; y < -912; y += C )
	{
		float best = 9; for ( int a = -1; a <= 1; a++ ) for ( int b = -1; b <= 1; b++ ) { float px = x + a * .55f, py = y + b * .55f; best = MathF.Min( best, At( V( px, py, Ground( px, py ) ) ) ); }
		bool shaft = MathF.Abs( x - SX ) < 3 && MathF.Abs( y - SY ) < 3; if ( best > (shaft ? 0 : .45f) ) continue; if ( !shaft && Mound( V( x, y, Ground( x, y ) ) ) > -.35f ) continue;
		cells.Add( new { x, y, hx = .5f, hy = .5f } ); n0++;
	}
	System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/holes_mine.json" ), Json.Serialize( cells ) );
}
System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/mine_paths.json" ), Json.Serialize( drives.Select( d => new { d.id, walk = d.id != "collapsed drift", p = d.p.Select( q => new[] { q.x, q.y, q.z } ) } ).Concat( halls.Select( c => new { c.id, walk = false, p = new[] { new[] { c.c.x, c.c.y, c.c.z } }.AsEnumerable() } ) ) ) );
// ---- Rock
var issues = new List<string>(); int rockFaces = 0;
{
	finish["rockwall"] = (new( .80f, .69f, .58f ), true, 38, true); finish["rockfloor"] = (new( .55f, .47f, .39f ), true, 38, true); finish["vein"] = (new( .52f, .65f, .56f ), true, 38, true); finish["copper"] = (new( .86f, .62f, .47f ), true, 38, true); finish["mound"] = (new( .92f, .84f, .74f ), true, 45, true);
	var g = Area( "Workings" ); Frame( default ); var chunks = new Dictionary<(string, int, int, int), List<(string, Vector3[], Vector2[])>>();
	void Emit( string f, string m, Vector3[] p, Vector3 mid ) { faces.Clear(); float Flat( int o ) => Vector3.Dot( Vector3.Cross( p[(o + 1) % 4] - p[o], p[(o + 2) % 4] - p[o] ).Normal, Vector3.Cross( p[(o + 2) % 4] - p[o], p[(o + 3) % 4] - p[o] ).Normal ); float d0 = Flat( 0 ), d1 = Flat( 1 );
		// Bent quads are split along the better diagonal, or the triangulator can leave a gap.
		if ( MathF.Min( d0, d1 ) < .9f ) { int o = d0 >= d1 ? 0 : 1; Face( m, new[] { p[o], p[o + 1], p[(o + 2) % 4] } ); Face( m, new[] { p[o], p[(o + 2) % 4], p[(o + 3) % 4] } ); } else Face( m, p );
		var key = (f, (int)MathF.Floor( mid.x / 26 ), (int)MathF.Floor( mid.y / 26 ), mid.z < 63.4f ? 0 : 1); if ( !chunks.TryGetValue( key, out var l ) ) chunks[key] = l = new(); l.AddRange( faces ); faces.Clear(); rockFaces++; }
	var vn = V( .45f, .3f, .84f ).Normal; var vc = V( -688, -954, 63.2f );
	string Kind( Vector3 q, Vector3 n )
	{
		bool stope = MathF.Abs( q.x + 688 ) < 17 && MathF.Abs( q.y + 954 ) < 13, vault = q.x > -637.5f && q.y > -968; float w = N3( q.x * .5f, q.y * .5f, q.z * .5f ) - .5f;
		if ( stope || vault ) { float d = MathF.Abs( Vector3.Dot( q - (vault ? V( -631, -961, 59.6f ) : vc), vn ) + w * 2.2f ), t = .5f + N3( q.x * .3f + 50, q.y * .3f, q.z * .3f ) * (vault ? 1.1f : .75f); if ( n.z < .75f && d < t ) return N3( q.x * 1.7f, q.y * 1.7f, q.z * 1.7f ) > .72f ? "copper" : "vein"; }
		return n.z > .72f && At( q + V( 0, 0, 1.4f ) ) < .1f ? "rockfloor" : "rockwall";
	}
	foreach ( var (p, n) in Net( ( i, j, k ) => sd[Id( i, j, k )], OX, OY, OZ, GX, GY, GZ ) )
	{
		var mid = (p[0] + p[1] + p[2] + p[3]) / 4; float cover = Ground( mid.x, mid.y ) - mid.z;
		if ( cover < .05f && Mound( mid ) > .35f ) continue;
		var f = Kind( mid, n ); Emit( f, f == "rockfloor" ? GRAVEL : ROCK, p, mid );
	}
	// No spur rock may stand in a doorway, not even a sliver at floor level: players trip on it.
	bool InMouth( Vector3 q ) => q.x > -816 && q.x < -805 && MathF.Abs( q.y + 935 ) < 2.45f && q.z > zf - .5f && q.z < zf + 3.3f || q.x > -762 && q.x < -752 && MathF.Abs( q.y + 983.1f ) < 1.15f && q.z > UP - .5f && q.z < UP + 2.3f;
	foreach ( var (c, r) in mounds )
	{
		float ox = c.x - r.x - 3, oy = c.y - r.y - 3, oz = c.z - r.z - 3; int nx = (int)((r.x * 2 + 6) / CS), ny = (int)((r.y * 2 + 6) / CS), nz = (int)((r.z * 2 + 6) / CS); var m = new float[nx * ny * nz]; for ( int k = 0; k < nz; k++ ) for ( int j = 0; j < ny; j++ ) for ( int i = 0; i < nx; i++ ) m[(k * ny + j) * nx + i] = -Mound( V( ox + i * CS, oy + j * CS, oz + k * CS ) );
		foreach ( var (p, n) in Net( ( i, j, k ) => m[(k * ny + j) * nx + i], ox, oy, oz, nx, ny, nz ) ) { var mid = (p[0] + p[1] + p[2] + p[3]) / 4; if ( Ground( mid.x, mid.y ) - mid.z > 1.6f || At( mid ) < -.1f || p.Any( InMouth ) ) continue; Emit( "mound", ROCK, p, mid ); }
	}
	foreach ( var (k, l) in chunks ) { cancellationToken.ThrowIfCancellationRequested(); faces.AddRange( l ); var s = finish[k.Item1]; Flush( $"Rock {k.Item1} {k.Item2},{k.Item3},{k.Item4}", g, true, s.smooth, s.c, true ); }
	foreach ( var (id, w, h, p) in drives ) foreach ( var q in p ) if ( Mound( q + V( 0, 0, h ) ) > -.3f && G0( q.x, q.y ) - q.z - h < 1.8f && q.x > -812 && q.x < -745 | q.x > -745 ) issues.Add( $"{id} {q.x:0},{q.y:0} cover {G0( q.x, q.y ) - q.z - h:0.0}" );
	foreach ( var (id, c, a, b, h, n, dish) in halls ) for ( int i = -1; i <= 1; i++ ) for ( int j = -1; j <= 1; j++ ) if ( G0( c.x + i * a, c.y + j * b ) - c.z - h < 1.8f ) issues.Add( $"{id} cover {G0( c.x + i * a, c.y + j * b ) - c.z - h:0.0}" );
}

// ======================================================================= Fittings
finish["cart"] = (new( .42f, .34f, .29f ), true, 0, true); finish["ore"] = (new( .46f, .62f, .50f ), true, 45, true); finish["gold"] = (new( 1f, .74f, .28f ), true, 0, true); finish["rubble"] = (new( .78f, .68f, .58f ), true, 45, true); finish["waste"] = (new( .66f, .56f, .47f ), true, 45, true); finish["track"] = (new( .55f, .48f, .42f ), false, 0, false); finish["water"] = (new( .35f, .45f, .40f ), false, 0, false); finish["old"] = (new( .52f, .45f, .39f ), true, 0, true); finish["tin"] = (new( .60f, .52f, .45f ), true, 0, false);
const string WATER = GLASS; repeat[WATER] = 9; string BOOM = "models/sbox/construction/dynamite/dynamite.vmdl", LOCK = "models/sbox/industrial/lockers/locker_group_01.vmdl", TABLE = "models/sbox/home/wooden_table_01/wooden_table_01.vmdl", CHAIR = "models/sbox/home/wooden_chair/wooden_chair.vmdl", MATT = "models/sbox/home/single_mattress/single_mattress.vmdl"; await Models( string.Join( " ", BOOM, LOCK, TABLE, CHAIR, MATT ) );
Vector3[] Line( string id ) => drives.First( d => d.id == id ).p; (float w, float h) Size( string id ) { var d = drives.First( q => q.id == id ); return (d.w, d.h); }
Vector3 Dir( Vector3[] p, int i ) => (p[Math.Min( p.Length - 1, i + 1 )] - p[Math.Max( 0, i - 1 )]).WithZ( 0 ).Normal; Vector3 Side( Vector3 t ) => V( -t.y, t.x, 0 );   // Side points left of travel
bool InHall( Vector3 q, float grow = .98f ) => halls.Any( h => MathF.Abs( q.z - h.c.z ) < 3 && MathF.Pow( MathF.Abs( (q.x - h.c.x) / h.a ), 2.6f ) + MathF.Pow( MathF.Abs( (q.y - h.c.y) / h.b ), 2.6f ) < grow );
void Sets( string id, int every, int from = 1, int stop = 1, bool boards = true )
{
	var p = Line( id ); var (w, h) = Size( id ); float drop = h > 3 ? .55f : .34f, sz = h > 3 ? .26f : .2f; Vector3? prev = null;
	for ( int i = from; i < p.Length - stop; i += every )
	{
		var q = p[i]; var t = Dir( p, i ); var s = Side( t ); if ( InHall( q ) || At( q + s * (w / 2 + 1.15f) + V( 0, 0, 1.2f ) ) < -.2f || At( q - s * (w / 2 + 1.15f) + V( 0, 0, 1.2f ) ) < -.2f ) { prev = null; continue; }
		float r = Hash( i, (int)(w * 10) + id.Length ), top = h - drop; var cap = q + V( 0, 0, top ); On( "old", () =>
		{
			foreach ( int k in new[] { -1, 1 } ) Beam( q + s * k * (w / 2 - .24f) + t * (r - .5f) * .16f - V( 0, 0, .3f ), q + s * k * (w / 2 - .34f) + V( 0, 0, top - sz / 2 + .01f ), sz, sz );
			Beam( cap - s * (w / 2 + .25f) + V( 0, 0, (r - .5f) * .08f ), cap + s * (w / 2 + .25f) - V( 0, 0, (r - .5f) * .08f ), sz, sz );
			if ( boards && prev is Vector3 b ) for ( int l = 0; l < 4; l++ ) if ( Hash( i + l, id.Length ) > .25f ) { float o = (l - 1.5f) * (w * .19f); Beam( b + s * o + V( 0, 0, sz / 2 + .03f ), cap + s * (o + .04f) + V( 0, 0, sz / 2 + .03f ), .24f, .045f ); }
		} ); prev = cap;
	}
}
void Track( Vector3[] p, int from, int to, float off, float lift = .13f )
{
	to = Math.Min( to, p.Length - 1 ); for ( int i = from; i < to; i++ )
	{
		var t = Dir( p, i ); var u = Dir( p, i + 1 ); var a = p[i] + Side( t ) * off; var b = p[i + 1] + Side( u ) * off; On( "track", () => { foreach ( float g in new[] { -.3f, .3f } ) Bar( RUST, a + Side( t ) * g + V( 0, 0, lift ), b + Side( u ) * g + V( 0, 0, lift ), .05f, .075f ); var m = a + (b - a) * .35f; var s = Side( t ); Beam( m - s * .52f + V( 0, 0, lift - .08f ), m + s * .52f + V( 0, 0, lift - .08f ), .15f, .09f ); } );
	}
}
void Boulder( Vector3 c, float r, string f = "rubble", string m = ROCK )
{
	const int A = 9, B = 5; float sd0 = c.x * 3.1f + c.y; Vector3 P( int i, int j ) { float a = (i % A) * MathF.Tau / A, b = -MathF.PI / 2 + j * MathF.PI / B; var d = V( MathF.Cos( a ) * MathF.Cos( b ), MathF.Sin( a ) * MathF.Cos( b ), MathF.Sin( b ) * .78f ); return c + d * r * (.72f + N3( d.x * 1.6f + sd0, d.y * 1.6f, d.z * 1.6f ) * .62f); }
	On( f, () => { for ( int j = 0; j < B; j++ ) for ( int i = 0; i < A; i++ ) { if ( j == 0 ) Face( m, new[] { P( i, 0 ), P( i + 1, 1 ), P( i, 1 ) } ); else if ( j == B - 1 ) Face( m, new[] { P( i, j ), P( i + 1, j ), P( i, B ) } ); else Face( m, new[] { P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) } ); } } );
}
void Heap( float cx, float cy, float rx, float ry, float h, Func<float, float, float> gz, string f, string m, float cell )
{
	int nx = (int)(rx * 2.4f / cell), ny = (int)(ry * 2.4f / cell); Vector3 P( int i, int j ) { float x = (i / (float)nx - .5f) * 2.4f * rx, y = (j / (float)ny - .5f) * 2.4f * ry, r = MathF.Sqrt( x * x / rx / rx + y * y / ry / ry ), n = (Noise( (cx + x) * .9f / cell, (cy + y) * .9f / cell ) - .5f) * h * .22f + (Noise( (cx + x) * .3f / cell, (cy + y) * .3f / cell ) - .5f) * h * .3f, k = 1 - r; float z = k > 0 ? h * MathF.Min( .86f, k * 1.08f ) + n * MathF.Min( 1, k * 3 ) : k * h * .8f; return V( cx + x, cy + y, gz( cx + x, cy + y ) + z - .12f ); }
	On( f, () => { for ( int i = 0; i < nx; i++ ) for ( int j = 0; j < ny; j++ ) { var a = P( i, j ); var b = P( i + 1, j ); var c = P( i + 1, j + 1 ); var d = P( i, j + 1 ); if ( MathF.Max( MathF.Max( a.z - gz( a.x, a.y ), b.z - gz( b.x, b.y ) ), MathF.Max( c.z - gz( c.x, c.y ), d.z - gz( d.x, d.y ) ) ) < -.35f ) continue; Quad( m, a, b, c, d ); } } );
}
// Side-tipping tub on a riveted frame, 1.6 m long.
void Cart( Vector3 at, float yaw, bool full, float roll = 0 )
{
	var r = Rotation.FromYaw( yaw ); Vector3 C( float x, float y, float z ) => at + r * V( x, y, z ); var axis = r * V( 1, 0, 0 ); Vector3 H( float x, float y, float z ) => roll == 0 ? C( x, y, z ) : C( 0, 0, .5f ) + Rotation.FromAxis( axis, roll ) * (r * V( x, y, z - .5f ));
	On( "cart", () =>
	{
		(float x, float y, float z)[] o = { (.62f, .22f, .42f), (.72f, .44f, .72f), (.76f, .5f, 1.2f) }; float[] inn = { .03f, .035f, .035f };
		Vector3 K( int l, int k, float d ) { var (x, y, z) = o[l]; x -= d; y -= d; return H( k is 0 or 3 ? -x : x, k < 2 ? -y : y, z + (l == 0 ? d : 0) ); }
		for ( int l = 0; l < 2; l++ ) for ( int k = 0; k < 4; k++ ) { int n = (k + 1) % 4; Quad( RUST, K( l, k, 0 ), K( l, n, 0 ), K( l + 1, n, 0 ), K( l + 1, k, 0 ) ); Quad( RUST, K( l, n, .03f ), K( l, k, .03f ), K( l + 1, k, .03f ), K( l + 1, n, .03f ) ); }
		Quad( RUST, K( 0, 3, 0 ), K( 0, 2, 0 ), K( 0, 1, 0 ), K( 0, 0, 0 ) ); Quad( RUST, K( 0, 0, .03f ), K( 0, 1, .03f ), K( 0, 2, .03f ), K( 0, 3, .03f ) );
		for ( int k = 0; k < 4; k++ ) Bar( RUST, K( 2, k, .015f ), K( 2, (k + 1) % 4, .015f ), .07f, .05f );
		foreach ( float x in new[] { -.4f, 0, .4f } ) foreach ( int s in new[] { -1, 1 } ) { Bar( RUST, H( x, s * .25f, .43f ), H( x, s * .455f, .72f ), .05f, .025f ); Bar( RUST, H( x, s * .455f, .72f ), H( x, s * .515f, 1.17f ), .05f, .025f ); }
		foreach ( int s in new[] { -1, 1 } ) { Bar( RUST, C( -.86f, s * .2f, .33f ), C( .86f, s * .2f, .33f ), .07f, .11f ); Bar( RUST, C( s * .86f, -.3f, .34f ), C( s * .86f, .3f, .34f ), .07f, .15f ); Tube( RUST, C( s * .88f, 0, .33f ), C( s * 1.02f, 0, .33f ), .06f, 8 ); Bar( RUST, C( s * .55f, 0, .3f ), C( s * .55f, 0, .55f ), .3f, .08f ); }
		foreach ( float x in new[] { -.42f, .42f } ) { Tube( RUST, C( x, -.4f, .2f ), C( x, .4f, .2f ), .03f, 6 ); foreach ( int s in new[] { -1, 1 } ) Lathe( RUST, C( x, s * .27f, .2f ), r * V( 0, s, 0 ), new[] { (0f, -.02f), (.2f, -.02f), (.2f, .01f), (.17f, .02f), (.17f, .075f), (.13f, .08f), (.1f, .04f), (.05f, .04f), (.05f, .1f), (0f, .1f) }, 12 ); }
	} );
	if ( full ) On( "ore", () => { const int A = 6, B = 4; Vector3 P( int i, int j ) { float u = i / (float)A * 2 - 1, v = j / (float)B * 2 - 1; return H( u * .7f, v * .44f, 1.02f + (1 - u * u) * (1 - v * v) * .3f + Hash( i + (int)at.x, j * 7 + (int)at.y ) * .1f ); } for ( int i = 0; i < A; i++ ) for ( int j = 0; j < B; j++ ) Quad( ROCK, P( i, j ), P( i + 1, j ), P( i + 1, j + 1 ), P( i, j + 1 ) ); } );
}
void MineLamp( Vector3 hook, float hang, float r, float k, GameObject g, Color? tone = null )
{   // enamel shade on a flex, with a bright bulb
	var b = hook - V( 0, 0, hang ); Item( "pendant_light", b, 0, g, .85f, null, false ); On( "wire", () => Tube( PAINTED, b - V( 0, 0, .02f ), hook, .008f, 4, false ) ); On( "lit", () => Lathe( LIGHT, b - V( 0, 0, .27f ), Vector3.Up, new[] { (0f, 0f), (.035f, .02f), (.045f, .06f), (.02f, .11f), (0f, .12f) }, 8 ) ); if ( r > 0 ) Light( b - V( 0, 0, .55f ), r, (tone ?? new Color( 1f, .72f, .42f )) * k, g );
}
void DriveLamp( string id, int i, float r, float k, GameObject g, float off = 0 ) { var p = Line( id ); var (w, h) = Size( id ); MineLamp( p[i] + Side( Dir( p, i ) ) * off + V( 0, 0, h - (h > 3 ? .68f : .5f) ), .06f, r, k, g ); }
void Flex( string id, int from, int to, float off, float down )
{   // lighting cable looped from cap to cap
	var p = Line( id ); var h = Size( id ).h; to = Math.Min( to, p.Length - 1 ); for ( int i = from; i + 3 <= to; i += 3 ) { var a = p[i] + Side( Dir( p, i ) ) * off + V( 0, 0, h - down ); var b = p[i + 3] + Side( Dir( p, i + 3 ) ) * off + V( 0, 0, h - down ); On( "wire", () => Cable( a, b, .16f, .014f, 4 ) ); }
}
void Room( string n, GameObject g, Vector3 lo, Vector3 hi, string dsp )
{   // reflections, ambient and reverb local to one part of the mine: without these, the open sky lights the rock
	var c = (lo + hi) / 2; var e0 = new GameObject( false, "Ambient " + n ); e0.Parent = g; var at = halls.Where( h => h.id == n ).Select( h => h.c + V( 0, 0, 2 ) ).FirstOrDefault( c ); if ( At( at ) > -.5f ) at = drives.SelectMany( d => d.p ).Select( q => q + V( 0, 0, 1.5f ) ).Where( q => q.x > lo.x && q.x < hi.x && q.y > lo.y && q.y < hi.y && q.z > lo.z && q.z < hi.z ).OrderBy( q => (q - c).Length ).First();
	e0.WorldPosition = at * U; var e = e0.Components.Create<EnvmapProbe>(); e.Mode = EnvmapProbe.EnvmapProbeMode.Realtime; e.UpdateStrategy = EnvmapProbe.CubemapDynamicUpdate.OnEnabled; e.Resolution = EnvmapProbe.CubemapResolution.Small; e.Bounds = new BBox( (lo - at) * U, (hi - at) * U ); e.Priority = 2; e.Feathering = .04f; e.ZNear = 4; e0.Enabled = true;
	var v = new GameObject( true, "Reverb " + n ); v.Parent = g; v.WorldPosition = c * U; var d = v.Components.Create<DspVolume>(); var hf = (hi - lo) * U / 2; d.SceneVolume = new Sandbox.Volumes.SceneVolume { Type = Sandbox.Volumes.SceneVolume.VolumeTypes.Box, Box = new BBox( -hf, hf ) }; d.Dsp = dsp;
}
void Guard( Vector3 a, Vector3 b, float h = 1.05f ) => On( "old", () => { float len = (b - a).Length; int n = Math.Max( 1, (int)MathF.Round( len / 1.8f ) ); for ( int i = 0; i <= n; i++ ) { var p = a + (b - a) * (i / (float)n); Beam( p - V( 0, 0, .1f ), p + V( 0, 0, h + .06f ), .1f, .1f ); } foreach ( float z in new[] { h, h * .55f } ) Beam( a + V( 0, 0, z ), b + V( 0, 0, z ), .06f, .11f ); } );
var none = new Color( 0, 0, 0 );

// ======================================================================= Main level
{
	var g = Area( "Main level" ); Frame( default );
	Sets( "haulage", 3, 4 ); Sets( "haulage inner", 3, 2 ); Sets( "base drive", 3, 3, 3 ); Sets( "rest drive", 2, 3 ); Sets( "magazine drive", 2, 3 ); Sets( "old heading", 3, 3 ); Sets( "collapsed drift", 2, 4, 3 ); Sets( "bypass", 2, 5, 5 ); Sets( "upper incline", 3, 4, 9 );
	var hl = Line( "haulage" ); var hi = Line( "haulage inner" ); Track( hl, 1, 400, -1.05f ); Track( hi.Prepend( hl[^2] ).ToArray(), 1, 400, -1.15f ); Track( Line( "collapsed drift" ), 1, 9, -.6f ); Flex( "haulage", 4, 72, 1.7f, .75f ); Flex( "haulage inner", 1, 22, 1.2f, .75f ); Flex( "bypass", 2, 26, .8f, .55f ); Flex( "upper incline", 3, 34, .85f, .55f );
	On( "steel", () => { for ( int i = 4; i + 2 < hl.Length; i += 2 ) { var a = hl[i] + Side( Dir( hl, i ) ) * 2.08f + V( 0, 0, 2.55f ); var b = hl[i + 2] + Side( Dir( hl, i + 2 ) ) * 2.08f + V( 0, 0, 2.55f ); if ( At( b + Side( Dir( hl, i + 2 ) ) * 1.6f ) < -.2f || At( a + Side( Dir( hl, i ) ) * 1.6f ) < -.2f ) continue; Tube( FLAKED, a, b, .075f, 8, false ); if ( i % 6 == 4 ) Lathe( FLAKED, a, b - a, new[] { (.075f, 0f), (.12f, 0f), (.12f, .07f), (.075f, .07f) }, 8 ); } } );
	Cart( hl[55] + Side( Dir( hl, 55 ) ) * -1.05f + V( 0, 0, -.05f ), 178, true ); Cart( hl[57] + Side( Dir( hl, 57 ) ) * -1.05f + V( 0, 0, -.05f ), 178, false ); Cart( (hi[15] + hi[16]) / 2 + Side( Dir( hi, 15 ) ) * -1.15f + V( 0, 0, -.05f ), 170, true );
	foreach ( int i in new[] { 8, 23, 37, 53, 67 } ) DriveLamp( "haulage", i, 15, 1.5f, g ); DriveLamp( "haulage inner", 11, 12, 1.2f, g );
	// Station: where every way meets
	MineLamp( V( -723, -948, L1 + 4.35f ), 1.1f, 15, 1.8f, g ); Item( "wooden_crate", V( -719.6f, -951.2f, L1 ), 20, g ); Item( "wooden_crate", V( -720.6f, -951.6f, L1 ), -8, g, .85f ); Item( "old_bench", V( -726.4f, -950.8f, L1 ), 35, g ); On( "drum", () => Drum( V( -720.2f, -944.6f, L1 ), Vector3.Up ) );
	On( "old", () => { Beam( V( -727.4f, -944.9f, L1 - .3f ), V( -727.4f, -944.9f, L1 + 2.35f ), .14f, .14f ); foreach ( float z in new[] { 1.45f, 1.75f, 2.05f } ) Beam( V( -727.95f, -945.2f, L1 + z ), V( -726.85f, -944.6f, L1 + z ), .04f, .24f ); } ); Label( "STOPE - BY-PASS  >\nLOWER LEVEL  >\n<  DAYLIGHT", V( -727.36f, -945.06f, L1 + 1.75f ), -61, .13f, new Color( .92f, .87f, .72f ), g );
	// Collapse: boulders both sides of the plug, broken sets sticking out
	for ( int i = 0; i < 26; i++ ) { bool west = i % 2 == 0; float r = .25f + Hash( i, 3 ) * .55f, x = west ? -714.6f - Hash( i, 5 ) * 1.6f : -708.4f + Hash( i, 5 ) * 1.5f, y = -949.6f + (Hash( i, 8 ) - .5f) * 2.9f; Boulder( V( x, y, L1 + r * .4f + (MathF.Abs( x + 711.5f ) < 3.6f ? Hash( i, 11 ) * 1.1f : 0) ), r ); }
	On( "old", () => { Beam( V( -716.9f, -950.8f, L1 + .1f ), V( -714.1f, -949.2f, L1 + 1.9f ), .24f, .24f ); Beam( V( -716, -948.4f, L1 + .2f ), V( -713.9f, -949.9f, L1 + 2.3f ), .22f, .22f ); Beam( V( -706.3f, -951.2f, L1 + .15f ), V( -709, -949.4f, L1 + 1.7f ), .24f, .24f ); foreach ( float z in new[] { .75f, 1.25f } ) Beam( V( -717.6f, -951f, L1 + z ), V( -717.6f, -947.9f, L1 + z + .12f ), .05f, .2f ); } ); Label( "DANGER\nBAD GROUND", V( -717.65f, -949.5f, L1 + 1.31f ), 180, .1f, new Color( .75f, .12f, .08f ), g );
	DriveLamp( "bypass", 8, 11, 1.1f, g ); DriveLamp( "bypass", 21, 11, 1.1f, g ); DriveLamp( "old heading", 8, 0, 0, g ); Boulder( V( -746.4f, -956.6f, L1 + .1f ), .7f ); Boulder( V( -748, -957.3f, L1 ), .45f );
	// Rest room
	MineLamp( V( -757, -929.6f, L1 + 3.05f ), .7f, 9, 1.4f, g ); Item( LOCK, V( -760.6f, -929.6f, L1 ), 0, g ); Item( TABLE, V( -756.4f, -928.9f, L1 ), 0, g ); Item( CHAIR, V( -755.2f, -928.8f, L1 ), 175, g ); Item( CHAIR, V( -757.8f, -929.3f, L1 ), 20, g ); Item( "old_bench", V( -756.6f, -926.9f, L1 ), 0, g ); Item( MATT, V( -753.7f, -930.4f, L1 + .32f ), 90, g ); On( "old", () => { foreach ( float x in new[] { -754.15f, -753.7f, -753.25f } ) Beam( V( x, -931.4f, L1 + .27f ), V( x, -929.4f, L1 + .27f ), .4f, .06f ); foreach ( float y in new[] { -931.2f, -929.6f } ) Beam( V( -754.2f, y, L1 + .1f ), V( -753.2f, y, L1 + .1f ), .1f, .28f ); } );
	On( "dark", () => { Lathe( FLAKED, V( -759.9f, -927.6f, L1 ), Vector3.Up, new[] { (0f, .12f), (.26f, .12f), (.3f, .2f), (.3f, .85f), (.24f, .93f), (.08f, .95f), (.08f, 2.7f) }, 14 ); foreach ( int k in new[] { 0, 1, 2 } ) { float a = k * 2.09f; Bar( RUST, V( -759.9f + MathF.Cos( a ) * .2f, -927.6f + MathF.Sin( a ) * .2f, L1 ), V( -759.9f + MathF.Cos( a ) * .2f, -927.6f + MathF.Sin( a ) * .2f, L1 + .15f ), .04f, .04f ); } } ); Item( "lantern", V( -756.7f, -928.7f, L1 + .78f ), 0, g );
	// Powder magazine
	MineLamp( V( -733, -930.8f, L1 + 2.6f ), .35f, 7, 1.1f, g ); On( "old", () => { foreach ( float z in new[] { .5f, 1.05f, 1.6f } ) Beam( V( -734.7f, -928.75f, L1 + z ), V( -730.6f, -928.75f, L1 + z ), .5f, .05f ); foreach ( float x in new[] { -734.6f, -732.7f, -730.8f } ) Beam( V( x, -928.6f, L1 - .1f ), V( x, -928.6f, L1 + 1.75f ), .1f, .1f ); } ); for ( int i = 0; i < 9; i++ ) Item( BOOM, V( -734.2f + i % 3 * 1.35f + Hash( i, 2 ) * .3f, -928.75f, L1 + .53f + i / 3 * .55f ), Hash( i, 5 ) * 40 - 20, g ); Item( "wooden_crate", V( -730.7f, -931.4f, L1 ), 10, g ); Item( "wooden_crate", V( -730.8f, -932.2f, L1 ), -15, g, .8f );
	{ var md = Line( "magazine drive" ); int k = 6; var q = md[k]; var t = Dir( md, k ); float yaw = MathF.Atan2( t.y, t.x ) * 57.29578f; Item( "metaldoor02a", q - Side( t ) * -.62f + V( 0, 0, .02f ), yaw + 78, g, .74f, new Color( .55f, .18f, .13f ) ); Label( "EXPLOSIVES\nNO LAMPS", q + Side( t ) * .1f + V( 0, 0, 2.03f ) - t * .16f, yaw + 180, .11f, new Color( .85f, .16f, .1f ), g ); }
	// Player chamber: level screed, nothing else on the floor
	On( "concrete", () => Box( ROUGH, V( -780.5f, -969.2f, L1 - .3f ), V( -761.5f, -952.8f, L1 + .09f ) ) ); foreach ( var (x, y) in new[] { (-775.5f, -957f), (-766.5f, -957f), (-771f, -965.5f) } ) MineLamp( V( x, y, L1 + 6.3f ), 1.3f, 16, 1.9f, g, new Color( 1f, .82f, .58f ) );
	Item( "electricalindustrialpanel1", V( -768.1f, -950.4f, L1 + 1.5f ), 180, g );
	// Upper way out
	DriveLamp( "upper incline", 9, 10, 1.0f, g ); DriveLamp( "upper incline", 22, 10, 1.0f, g ); DriveLamp( "upper incline", 34, 9, .9f, g );
	On( "old", () => { foreach ( int s in new[] { -1, 1 } ) Beam( V( -757.6f, -983.1f + s * 1.22f, UP - .5f ), V( -757.6f, -983.1f + s * 1.12f, UP + 2.35f ), .26f, .26f ); Beam( V( -757.6f, -985, UP + 2.46f ), V( -757.6f, -981.2f, UP + 2.46f ), .28f, .28f ); } );
	Commit( g );
	Room( "haulage", g, V( -811, -949, 65 ), V( -728.6f, -938, 70.8f ), "tunnel.large" ); Room( "player base", g, V( -783.5f, -972, 65 ), V( -758.5f, -949.2f, 73.4f ), "chamber.large" ); Room( "rest room", g, V( -762.5f, -937.8f, 65.2f ), V( -751.4f, -925, 69.8f ), "chamber.small" ); Room( "magazine", g, V( -740.5f, -937.8f, 65.2f ), V( -728.8f, -927, 69.6f ), "chamber.small" ); Room( "station", g, V( -728.5f, -953.5f, 65 ), V( -716, -942.5f, 71 ), "chamber.medium" ); Room( "bypass", g, V( -722.5f, -942.4f, 65 ), V( -702.9f, -932.8f, 70 ), "tunnel.small" ); Room( "upper incline", g, V( -757, -985.5f, 66.4f ), V( -731, -949.3f, 83.4f ), "tunnel.medium" );
}
// ======================================================================= Stope and lower level
{
	var g = Area( "Stope and lower level" ); Frame( default );
	Sets( "incline", 3, 7, 3 ); Sets( "shaft level", 3, 5, 4 ); Sets( "stope bottom", 3, 4, 4 ); Sets( "east drift", 3, 4, 6 ); Sets( "north return", 3, 5, 6 ); Sets( "prospect", 3, 3 ); Sets( "south prospect", 3, 3 );
	var sl = Line( "shaft level" ); Track( sl, 3, 400, -.62f ); Track( Line( "stope bottom" ), 0, 11, 0 ); Track( Line( "east drift" ), 1, 28, .62f ); foreach ( var (id, a, b) in new[] { ("incline", 6, 50), ("shaft level", 3, 170), ("north return", 3, 30) } ) Flex( id, a, b, .95f, .55f );
	// Carts stand on spurs, clear of the way through: one in the stope, one in a siding off the east drift.
	Track( Curve( V( -689, -965.8f, L2 ), V( -689.2f, -963.2f, L2 ), V( -690.4f, -960.6f, L2 ), V( -690.8f, -958, L2 ) ), 0, 400, 0 ); Cart( V( -690.45f, -960.2f, L2 - .05f ), 100, true );
	Track( Curve( V( -685.4f, -976.9f, L2 ), V( -683.2f, -978.2f, L2 ), V( -680.6f, -979.2f, L2 ), V( -678.6f, -979.3f, L2 ) ), 0, 400, 0 ); Cart( V( -680.3f, -979.25f, L2 - .05f ), -4, true );
	foreach ( int i in new[] { 14, 34, 56, 80, 104, 128 } ) if ( i < sl.Length ) DriveLamp( "shaft level", i, 13, 1.15f, g ); DriveLamp( "incline", 12, 12, 1.1f, g ); DriveLamp( "incline", 34, 12, 1.1f, g ); DriveLamp( "east drift", 14, 12, 1.1f, g ); DriveLamp( "north return", 17, 12, 1.1f, g );
	// Ledge where the main level breaks into the stope, and the stair down
	const float px0 = -703f, px1 = -697f, py0 = -953.6f, py1 = -947.6f; On( "old", () =>
	{
		for ( float y = py0 + .14f; y < py1; y += .285f ) Beam( V( px0, y, L1 - .02f ), V( px1 + Hash( (int)(y * 9), 1 ) * .12f, y, L1 - .02f ), .27f, .07f ); foreach ( float x in new[] { px0 + .4f, -700, px1 - .2f } ) { Beam( V( x, py0 - .1f, L1 - .2f ), V( x, py1 + .1f, L1 - .2f ), .22f, .28f ); foreach ( float y in new[] { py0 + .25f, -950.6f, py1 - .25f } ) if ( At( V( x, y, L1 - 2 ) ) < 0 ) { Beam( V( x, y, L2 - .3f ), V( x, y, L1 - .33f ), .24f, .24f ); } } Beam( V( px1 - .2f, py0 + .25f, L2 + .4f ), V( px1 - .2f, -950.6f, L1 - .5f ), .14f, .14f ); Beam( V( px1 - .2f, -950.6f, L2 + .4f ), V( px1 - .2f, py0 + .25f, L1 - .5f ), .14f, .14f );
		const int N = 42; float rise = (L1 - L2) / N, runx = .275f, ya = -949.3f, yb = -947.9f; for ( int k = 1; k < N; k++ ) { float x = px1 + (k - 1) * runx + .1f, z = L1 - k * rise; Box( TIMB, V( x, ya, z - .06f ), V( x + .3f, yb, z ) ); }
		foreach ( float y in new[] { ya - .04f, yb + .04f } ) { Beam( V( px1 - .1f, y, L1 - .22f ), V( px1 + N * runx, y, L2 - .16f ), .08f, .34f ); Beam( V( px1, y, L1 + .95f ), V( px1 + N * runx - .2f, y, L2 + 1.1f ), .07f, .1f ); for ( int k = 0; k <= 6; k++ ) { float x = px1 + .1f + k * N * runx / 6.2f, z = L1 - (x - px1) / runx * rise; Beam( V( x, y, k is 2 or 4 ? L2 - .2f : z - .2f ), V( x, y, z + 1 ), .1f, .1f ); } }
	} );
	Guard( V( px1 - .05f, py0 + .1f, L1 ), V( px1 - .05f, -949.4f, L1 ) ); Guard( V( px0 + .6f, py0 + .05f, L1 ), V( px1 - .1f, py0 + .05f, L1 ) ); Guard( V( -701.4f, py1 - .05f, L1 ), V( px1, py1 - .05f, L1 ) );
	// Tall stulls holding the back, broken ore, flood lamps
	 On( "old", () => { foreach ( var (x, y, lx, ly) in new[] { (-681f, -960.2f, .5f, 1.1f), (-694.5f, -960.6f, -.6f, .9f), (-678.6f, -948.6f, .7f, -.6f), (-697.4f, -957.6f, -.4f, .5f) } ) { float top = L2 + 12.4f; for ( float z = L2 + 5; z < top; z += .25f ) if ( At( V( x + lx * (z - L2) / 12, y + ly * (z - L2) / 12, z ) ) > 0 ) { top = z + .15f; break; } float k = (top - L2) / 12; var a = V( x, y, L2 - .3f ); var b = V( x + lx * k, y + ly * k, top ); Lathe( TIMB, a, b - a, new[] { (.27f, 0f), (.22f, (b - a).Length) }, 9 ); Beam( b - V( .7f, 0, .12f ), b + V( .7f, 0, -.12f ), .45f, .16f ); } } );
	float Flat( float x, float y ) => L2; Heap( -683.5f, -957.4f, 3.8f, 2.9f, 1.7f, Flat, "ore", ROCK, .75f ); Heap( -696, -954, 3f, 2.6f, 1.1f, Flat, "rubble", ROCK, .7f ); for ( int i = 0; i < 12; i++ ) Boulder( V( -699 + Hash( i, 21 ) * 23, i % 2 == 0 ? -961.8f + Hash( i, 22 ) * 1.2f : -946.4f + Hash( i, 22 ) * .8f, L2 + .1f ), .3f + Hash( i, 23 ) * .5f, i % 3 == 0 ? "ore" : "rubble" );
	foreach ( var (x, y, h) in new[] { (-693f, -953f, 4.6f), (-682f, -955f, 5f), (-687f, -949f, 7f) } ) MineLamp( V( x, y, L2 + 12 ), h, 19, 2.0f, g, new Color( 1f, .84f, .62f ) ); MineLamp( V( -700.5f, -950.6f, L1 + 3.1f ), .55f, 9, 1.0f, g );
	// Flooded cavern
	On( "water", () => { for ( float x = -664; x < -640; x += 3 ) for ( float y = -972; y < -951; y += 3 ) Quad( WATER, V( x, y, L2 - .38f ), V( x + 3, y, L2 - .38f ), V( x + 3, y + 3, L2 - .38f ), V( x, y + 3, L2 - .38f ) ); } );
	{
		var a = V( -656.6f, -968.4f, L2 + .22f ); var b = V( -653.2f, -954.4f, L2 + .22f ); var d = (b - a).Normal; var s = Side( d ); float len = (b - a).Length; On( "old", () => { for ( float t = 0; t < len; t += .27f ) { var c = a + d * t; Beam( c - s * (.82f + Hash( (int)(t * 9), 3 ) * .08f), c + s * .84f, .24f, .06f ); } foreach ( int k in new[] { -1, 1 } ) Beam( a + s * k * .62f - V( 0, 0, .13f ), b + s * k * .62f - V( 0, 0, .13f ), .12f, .2f ); for ( float t = .6f; t < len; t += 2.55f ) foreach ( int k in new[] { -1, 1 } ) { bool gap = k < 0 && t > 5 && t < 9; Beam( a + d * t + s * k * .82f - V( 0, 0, 2.2f ), a + d * t + s * k * .82f + V( 0, 0, 1f ), .13f, .13f ); } } );
		On( "wire", () => { for ( float t = .6f; t + 2.55f < len; t += 2.55f ) foreach ( int k in new[] { -1, 1 } ) { if ( k < 0 && t > 5 && t < 7 ) continue; Cable( a + d * t + s * k * .82f + V( 0, 0, .92f ), a + d * (t + 2.55f) + s * k * .82f + V( 0, 0, .92f ), .14f, .018f, 6 ); } } );
		On( "old", () => { for ( int k = 0; k < 3; k++ ) { var c = a + d * 7f - s * (1.05f + k * .32f) - V( 0, 0, .25f + k * .3f ); Beam( c - d * .5f, c + d * .5f, .3f, .06f ); } foreach ( int q in new[] { -1, 1 } ) Beam( a + d * (7f + q * .48f) - s * .85f - V( 0, 0, .1f ), a + d * (7f + q * .48f) - s * 1.95f - V( 0, 0, 1.15f ), .05f, .2f ); } );
	}
	MineLamp( V( -655.6f, -964.6f, L2 + 5.6f ), 2.4f, 13, 1.4f, g ); MineLamp( V( -653.6f, -956.4f, L2 + 5.0f ), 2f, 0, 0, g ); foreach ( var (x, y, r) in new[] { (-658.6f, -958.6f, .8f), (-648.6f, -957.2f, 1f), (-650.6f, -967.4f, .7f), (-645.3f, -960.9f, .9f) } ) Boulder( V( x, y, L2 - .9f ), r );
	foreach ( var q in new[] { V( -736.6f, -954.5f, L2 ), V( -737.8f, -955.3f, L2 ), V( -668.8f, -987.2f, L2 ), V( -670, -986.6f, L2 ) } ) Boulder( q, .55f );
	// The vault: found by wading behind the rock pillar on the east side of the pool
	{
		var c = V( -631, -961, L2 ); foreach ( var (x, y, z) in new[] { (-629.2f, -958.9f, .56f), (-628.8f, -962.6f, .56f) } ) Item( "lantern", V( x, y, L2 + z ), 0, g ); Light( V( -630.2f, -960.6f, L2 + 1.9f ), 9, new Color( 1f, .74f, .4f ) * 1.6f, g ); foreach ( var (x, y, w) in new[] { (-629.1f, -958.8f, 25f), (-628.7f, -962.7f, -70f), (-630.3f, -958.3f, 5f) } ) Item( "weapon_crate", V( x, y, L2 ), w, g );
		On( "gold", () => { void Ingot( Vector3 p, float yaw ) { var f = Rotation.FromYaw( yaw ); Extrude( PAINTED, new Vector2[] { new( -.05f, 0 ), new( .05f, 0 ), new( .035f, .055f ), new( -.035f, .055f ) }, p - f * V( .13f, 0, 0 ), p + f * V( .13f, 0, 0 ), Vector3.Up ); foreach ( int q in new[] { -1, 1 } ) { var e = p + f * V( q * .13f, 0, 0 ); var l = f * V( 0, 1, 0 ); var o = new[] { e - l * .05f, e + l * .05f, e + l * .035f + V( 0, 0, .055f ), e - l * .035f + V( 0, 0, .055f ) }; Face( PAINTED, q > 0 ? o : o.Reverse().ToArray() ); } } for ( int l = 0; l < 4; l++ ) for ( int i = 0; i < 5 - l; i++ ) for ( int r = 0; r < 2; r++ ) Ingot( V( -628.2f - r * .3f, -960.9f + (i + l * .5f) * .12f, L2 + .07f + l * .058f ), 0 ); } ); On( "old", () => Beam( V( -628.9f, -960.65f, L2 + .02f ), V( -627.7f, -960.65f, L2 + .02f ), .75f, .09f ) );
		Heap( -633, -958.6f, 1.5f, 1.2f, .7f, Flat, "ore", ROCK, .4f ); Item( CHAIR, V( -631.6f, -963.6f, L2 ), 60, g ); On( "old", () => { Beam( V( -631.6f, -957.95f, L2 + 1.6f ), V( -629.6f, -957.75f, L2 + 1.6f ), .05f, .5f ); Beam( V( -630.6f, -957.8f, L2 - .2f ), V( -630.6f, -957.8f, L2 + 1.4f ), .1f, .1f ); } ); Label( "STRUCK IT, SPRING OF '11.\nTELL NOBODY.   J. H.", V( -630.58f, -957.92f, L2 + 1.6f ), -84.3f, .12f, new Color( .93f, .86f, .7f ), g );
	}
	Commit( g );
	Room( "stope", g, V( -704, -966.5f, 56.6f ), V( -672.5f, -941.8f, 72 ), "chamber.large" ); Room( "flooded cavern", g, V( -664.5f, -972, 55 ), V( -640.5f, -952, 65 ), "chamber.large" ); Room( "vault", g, V( -640.4f, -972, 56.5f ), V( -624, -955, 63 ), "chamber.medium" ); Room( "north return", g, V( -672.4f, -951.9f, 56.6f ), V( -651, -939, 62 ), "tunnel.medium" ); Room( "south drifts", g, V( -716, -991, 56.4f ), V( -664.6f, -966.6f, 64.8f ), "tunnel.medium" ); Room( "shaft level east", g, V( -770, -988, 56.4f ), V( -716.1f, -951, 62 ), "tunnel.medium" ); Room( "shaft level west", g, V( -838, -978, 56.4f ), V( -770.1f, -923, 62 ), "tunnel.medium" ); Room( "incline", g, V( -727, -972, 61.4f ), V( -704.1f, -953.6f, 69.4f ), "tunnel.small" );
}
finish["ramp"] = (new( .37f, .31f, .26f ), true, 40, false);
// ======================================================================= Surface works
{
	var g = Area( "Surface works" ); Frame( default ); float Top( float x, float y, float rx, float ry ) { float m = -99; for ( int i = -3; i <= 3; i++ ) for ( int j = -3; j <= 3; j++ ) m = MathF.Max( m, Ground( x + rx * i / 3, y + ry * j / 3 ) ); return m; }
	// Main portal: heavy frame, crib walls holding the spoil, name board
	const float PX = -813.2f; On( "old", () =>
	{
		foreach ( int s in new[] { -1, 1 } ) { foreach ( float x in new[] { PX, PX + 1.5f } ) Beam( V( x, -935 + s * 2.72f, zf - .7f ), V( x, -935 + s * 2.5f, zf + 3.6f ), .36f, .36f ); for ( float z = .15f; z < 3.4f; z += .33f ) Beam( V( PX - .05f, -935 + s * 2.85f, zf + z ), V( PX + .3f + z * .1f, -935 + s * (5.4f - z * .35f), zf + z ), .28f, .3f ); }
		foreach ( float x in new[] { PX, PX + 1.5f } ) Beam( V( x, -938.4f, zf + 3.78f ), V( x, -931.6f, zf + 3.78f ), .4f, .38f ); for ( float y = -938.1f; y < -931.8f; y += .3f ) Beam( V( PX - .35f, y, zf + 4.0f ), V( PX + 2.2f, y + .03f, zf + 4.05f ), .28f, .07f ); foreach ( int k in new[] { 0, 1 } ) Beam( V( PX - .24f, -937.1f, zf + 3.62f + k * .33f ), V( PX - .24f, -932.9f, zf + 3.62f + k * .33f ), .06f, .32f );
	} ); Label( "COPPERHEAD MINE  1908", V( PX - .29f, -935, zf + 3.79f ), 180, .34f, new Color( .93f, .87f, .70f ), g, 800 );
	MineLamp( V( PX - .1f, -935, zf + 3.6f ), .12f, 9, 1.2f, g );
	On( "ramp", () => { const float x0 = -820.5f, x1 = -809.6f; float Z( float x, float y ) { float k = (x - x0) / (x1 - x0), e = MathF.Abs( y + 934.9f ) / 2.5f, g0 = Ground( x, y ); return x > -812.4f ? zf + .13f : MathF.Max( g0 - .06f + .12f * MathF.Min( 1, k * 4 ) * (e < .95f ? 1 : 0), Ground( x0, y ) + (zf + .13f - Ground( x0, y )) * MathF.Min( 1, k * 1.34f ) - (e > .95f ? .35f : .04f) ); } for ( float x = x0; x < x1 - .1f; x += 1.0f ) for ( int j = 0; j < 6; j++ ) { float y = -937.4f + j * 5f / 6, X = MathF.Min( x + 1, x1 ), Y = y + 5f / 6; Quad( GRAVEL, V( x, y, Z( x, y ) ), V( X, y, Z( X, y ) ), V( X, Y, Z( X, Y ) ), V( x, Y, Z( x, Y ) ) ); } } );   // approach ramp over the portal sill
	// The mine road stops below a bank: a graded ramp carries it up to the yard
	On( "ramp", () =>
	{
		const float ya = -893, yb = -920; float[] off = { -5.2f, -2.9f, -1.4f, 0, 1.4f, 2.9f, 5.2f }; float z0 = Ground( -816.6f, ya ), z1 = Top( -815.5f, -920, 2.5f, 1 ) + .06f; float Mid( float y ) => -816.8f + 1.3f * Smooth( ya, yb, y );
		Vector3 P( float y, int j ) { float x = Mid( y ) + off[j], t = Math.Clamp( (ya - y) / (ya - yb), 0, 1 ), g0 = Ground( x, y ), z = z0 + (z1 - z0) * (t * .8f + .2f * t * t * (3 - 2 * t)) - .05f * MathF.Abs( off[j] ) / 2.9f - (t < .04f || t > .97f ? .1f : 0); return j is 0 or 6 ? V( x, y, MathF.Min( g0, z ) - .25f ) : V( x, y, MathF.Max( z, g0 + (t < .04f || t > .97f ? -.1f : .04f) ) ); }
		for ( float y = ya; y > yb + .1f; y -= 1 ) for ( int j = 0; j < 6; j++ ) Quad( GRAVEL, P( y - 1, j ), P( y - 1, j + 1 ), P( y, j + 1 ), P( y, j ) );
	} );
	// Bank of broken rock up to the sill of the upper exit
	On( "ramp", () =>
	{
		const float xa = -765, xb = -756.4f; float[] off = { -2.7f, -1.3f, 0, 1.3f, 2.7f }; float z0 = Ground( xa, -983.1f );
		Vector3 P( float x, int j ) { float y = -983.1f + off[j] * (x > -758.2f && j is 0 or 4 ? .5f : 1), g0 = Ground( x, y ), t = Math.Clamp( (x - xa) / (xb - .9f - xa), 0, 1 ), z = z0 - .1f + (UP + .16f - z0) * t; if ( x > -758.2f ) return V( x, y, UP + .06f ); return j is 0 or 4 ? V( x, y, MathF.Min( z, g0 ) - .2f ) : V( x, y, MathF.Max( z, t < .06f ? -99 : g0 + .03f ) ); }
		for ( float x = xa; x < xb - .1f; x += .86f ) for ( int j = 0; j < 4; j++ ) Quad( GRAVEL, P( x, j ), P( x + .86f, j ), P( x + .86f, j + 1 ), P( x, j + 1 ) );
	} );
	// Tramway: out of the portal, over a trestle to the tippler above the ore bin
	var tram = Curve( V( -812, -936.05f, zf + .05f ), V( -819, -936, zf + .1f ), V( -827, -931.5f, zf + .1f ), V( -831.5f, -922, zf + .1f ), V( -833.4f, -911, zf + .1f ), V( -833.6f, -901.6f, zf + .1f ) ); Track( tram, 0, 400, 0, .12f );
	for ( int i = 2; i < tram.Length; i++ )
	{
		var p = tram[i]; var d = Dir( tram, i ); var s = Side( d ); float gz = Ground( p.x, p.y ), h = p.z - gz; if ( h < .2f ) continue; if ( i + 1 < tram.Length ) { var q = tram[i + 1]; var s2 = Side( Dir( tram, i + 1 ) ); On( "old", () => { foreach ( int k in new[] { -1, 1 } ) Beam( p + s * k * .42f - V( 0, 0, .13f ), q + s2 * k * .42f - V( 0, 0, .13f ), .2f, .26f ); if ( h > 1.2f ) for ( int b = 0; b < 3; b++ ) { var c = p + (q - p) * (b / 3f + .1f) + s * .95f; Beam( c - s * .28f + V( 0, 0, .03f ), c + s * .3f + V( 0, 0, .03f ), .27f, .05f ); } } ); }
		if ( i % 3 != 0 ) continue; On( "old", () =>
		{
			Beam( p - s * 1.15f - V( 0, 0, .38f ), p + s * 1.3f - V( 0, 0, .38f ), .26f, .24f ); float spread = h * .2f; foreach ( int k in new[] { -1, 1 } ) { var f = p + s * k * (.6f + spread); f.z = Ground( f.x, f.y ) - .4f; Beam( f, p + s * k * .55f - V( 0, 0, .5f ), .24f, .24f ); }
			if ( h > 1.8f ) { var a = p - s * (.6f + spread * .9f); a.z = gz + .3f; var b = p + s * (.6f + spread * .9f); b.z = gz + .3f; Beam( a + d * .14f, p + s * .55f + d * .14f - V( 0, 0, .75f ), .06f, .2f ); Beam( b - d * .14f, p - s * .55f - d * .14f - V( 0, 0, .75f ), .06f, .2f ); }
		} );
	}
	for ( int i = 12; i + 3 < tram.Length; i += 3 ) Guard( tram[i] + Side( Dir( tram, i ) ) * 1.2f, tram[i + 3] + Side( Dir( tram, i + 3 ) ) * 1.2f );
	Cart( tram[12] - V( 0, 0, .02f ), 150, true ); { int e = tram.Length - 2; Cart( tram[e - 1], 92, true ); On( "steel", () => { var c = tram[e + 1] + V( 0, .5f, 0 ); foreach ( int k in new[] { -1, 1 } ) { Lathe( RUST, c + V( k * .5f, -.7f, .75f ), V( 0, 1, 0 ), new[] { (.95f, 0f), (1.03f, 0f), (1.03f, .09f), (.95f, .09f), (.95f, 0f) }, 20 ); Bar( RUST, c + V( k * .5f, -.65f, -.15f ), c + V( k * .5f, .5f, -.15f ), .1f, .12f ); } } ); }
	// Ore bin on legs; a truck can stand beneath
	{
		const float bx = -833.6f, by = -897.7f, r = 2.5f; float gz = Top( bx, by, 2.6f, 2.6f ), lo = gz + 3.0f, hi = MathF.Max( zf - .15f, lo + 2.2f ); On( "old", () =>
		{
			foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Beam( V( bx + a * r, by + b * r, gz - .8f ), V( bx + a * r, by + b * r, hi + .15f ), .34f, .34f ); foreach ( float z in new[] { lo - .15f, hi - .1f } ) foreach ( int a in new[] { -1, 1 } ) { Beam( V( bx - r - .3f, by + a * (r + .22f), z ), V( bx + r + .3f, by + a * (r + .22f), z ), .2f, .28f ); Beam( V( bx + a * (r + .22f), by - r - .3f, z - .02f ), V( bx + a * (r + .22f), by + r + .3f, z - .02f ), .2f, .28f ); }
			for ( float z = lo; z < hi - .1f; z += .29f ) foreach ( int a in new[] { -1, 1 } ) { Beam( V( bx - r, by + a * r, z + .14f ), V( bx + r, by + a * r, z + .14f ), .07f, .28f ); Beam( V( bx + a * r, by - r, z + .14f ), V( bx + a * r, by + r, z + .14f ), .07f, .28f ); }
			for ( float y = -r + .15f; y < r; y += .3f ) Beam( V( bx - r, by + y, lo + .9f ), V( bx + r * .6f, by + y, lo + .02f ), .29f, .06f ); foreach ( int a in new[] { -1, 1 } ) { Beam( V( bx - r, by + a * r, gz + .3f ), V( bx - .4f, by + a * r, lo - .4f ), .14f, .2f ); Beam( V( bx + a * r, by - r, gz + .4f ), V( bx + a * r, by - .8f, lo - .4f ), .14f, .2f ); }
		} );
		On( "cart", () => { var a = V( bx + r - .1f, by, lo + .35f ); var b = a + V( 1.5f, 0, -1.0f ); foreach ( int k in new[] { -1, 1 } ) Bar( RUST, a + V( 0, k * .5f, .2f ), b + V( 0, k * .42f, .2f ), .04f, .45f ); Bar( RUST, a, b, .95f, .04f ); Bar( RUST, a + V( .15f, 0, 0 ), a + V( .15f, 0, 1.1f ), .9f, .05f ); } ); Heap( bx, by, 2.0f, 2.0f, 1.0f, ( x, y ) => hi - 1.0f, "ore", ROCK, .55f );
	}
	// Shaft collar, ladderway and headframe
	float cz = Top( SX, SY, 3.3f, 3.3f ) + .14f; const float O = 1.32f; On( "concrete", () => { foreach ( int k in new[] { -1, 1 } ) { Box( ROUGH, V( SX - 3.4f, k > 0 ? SY + O : SY - 3.4f, cz - 1.6f ), V( SX + 3.4f, k > 0 ? SY + 3.4f : SY - O, cz ) ); Box( ROUGH, V( k > 0 ? SX + O : SX - 3.4f, SY - O, cz - 1.6f ), V( k > 0 ? SX + 3.4f : SX - O, SY + O, cz ) ); } } );
	On( "old", () => { for ( float z = L2 + 2.95f; z < cz - 1.4f; z += 1.25f ) foreach ( int k in new[] { -1, 1 } ) { Beam( V( SX - 1.5f, SY + k * 1.38f, z ), V( SX + 1.5f, SY + k * 1.38f, z ), .2f, .2f ); Beam( V( SX + k * 1.38f, SY - 1.5f, z - .2f ), V( SX + k * 1.38f, SY + 1.5f, z - .2f ), .2f, .2f ); } foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Beam( V( SX + a * 1.4f, SY + b * 1.4f, L2 - .3f ), V( SX + a * 1.4f, SY + b * 1.4f, cz - .1f ), .18f, .18f ); } );
	On( "steel", () => Ladder( V( SX - 1.12f, SY, L2 + .05f ), V( SX - 1.12f, SY, cz + 1.15f ), V( 1, 0, 0 ) ) ); LadderZone( V( SX - .95f, SY, L2 ), cz - L2 + 1.0f, 180, g );
	foreach ( var (a, b) in new[] { (V( SX - 1.6f, SY - 1.6f, cz ), V( SX + 1.6f, SY - 1.6f, cz )), (V( SX + 1.6f, SY - 1.6f, cz ), V( SX + 1.6f, SY + 1.6f, cz )), (V( SX - 1.6f, SY + 1.6f, cz ), V( SX + 1.6f, SY + 1.6f, cz )), (V( SX - 1.6f, SY - 1.6f, cz ), V( SX - 1.6f, SY - .5f, cz )), (V( SX - 1.6f, SY + .5f, cz ), V( SX - 1.6f, SY + 1.6f, cz )) } ) Guard( a, b );
	const float HT = 11.5f; Vector3 Leg( int a, int b, float t ) => V( SX + a * (2.7f - 1.5f * t), SY + b * (2.7f - 1.5f * t), cz + HT * t ); var sheave = V( SX - .9f, SY, cz + HT + 1.15f ); On( "old", () =>
	{
		foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Beam( Leg( a, b, 0 ) - V( 0, 0, .1f ), Leg( a, b, 1 ), .36f, .36f );
		for ( int l = 0; l < 4; l++ ) { float t0 = l / 4f, t1 = (l + 1) / 4f; foreach ( int s in new[] { -1, 1 } ) { Beam( Leg( -1, s, t1 ), Leg( 1, s, t1 ), .24f, .26f ); Beam( Leg( s, -1, t1 ), Leg( s, 1, t1 ), .24f, .26f ); if ( l == 0 ) continue; Beam( Leg( -1, s, t0 ), Leg( 1, s, t1 ), .1f, .2f ); Beam( Leg( 1, s, t0 ) + V( 0, .1f, 0 ), Leg( -1, s, t1 ) + V( 0, .1f, 0 ), .1f, .2f ); Beam( Leg( s, -1, t0 ), Leg( s, 1, t1 ), .1f, .2f ); Beam( Leg( s, 1, t0 ) + V( .1f, 0, 0 ), Leg( s, -1, t1 ) + V( .1f, 0, 0 ), .1f, .2f ); } }
		foreach ( int s in new[] { -1, 1 } ) { var f = V( SX - 9.2f, SY + s * 2.6f, 0 ); f.z = Ground( f.x, f.y ) - .5f; Beam( f, V( SX - 1.1f, SY + s * 1.15f, cz + HT ), .34f, .36f ); } { var a = V( SX - 6.3f, SY - 2.1f, 0 ); a.z = cz + 4.4f; Beam( a, a + V( 0, 4.2f, 0 ), .2f, .22f ); }
		for ( float y = -1.7f; y < 1.75f; y += .28f ) Beam( V( SX - 1.9f, SY + y, cz + HT + .2f ), V( SX + 1.9f, SY + y, cz + HT + .2f ), .26f, .06f ); foreach ( int s in new[] { -1, 1 } ) { Beam( V( SX - 1.7f, SY + s * .42f, cz + HT + .4f ), V( SX + 1.0f, SY + s * .42f, cz + HT + .4f ), .24f, .34f ); }
	} );
	Guard( V( SX - 1.85f, SY - 1.7f, cz + HT + .2f ), V( SX + 1.85f, SY - 1.7f, cz + HT + .2f ) ); Guard( V( SX - 1.85f, SY + 1.7f, cz + HT + .2f ), V( SX + 1.85f, SY + 1.7f, cz + HT + .2f ) ); Guard( V( SX + 1.85f, SY - 1.7f, cz + HT + .2f ), V( SX + 1.85f, SY + 1.7f, cz + HT + .2f ) );
	On( "cart", () =>
	{   // sheave wheel, axle and blocks
		Lathe( RUST, sheave - V( 0, .07f, 0 ), V( 0, 1, 0 ), new[] { (.86f, 0f), (1.02f, 0f), (.95f, .05f), (.95f, .09f), (1.02f, .14f), (.86f, .14f), (.86f, 0f) }, 26 ); Tube( RUST, sheave - V( 0, .5f, 0 ), sheave + V( 0, .5f, 0 ), .07f, 10 ); Tube( RUST, sheave - V( 0, .13f, 0 ), sheave + V( 0, .13f, 0 ), .16f, 12 ); for ( int k = 0; k < 8; k++ ) { float a = k * MathF.PI / 4; var o = V( MathF.Cos( a ), 0, MathF.Sin( a ) ); Bar( RUST, sheave + o * .12f, sheave + o * .88f, .05f, .07f ); } foreach ( int s in new[] { -1, 1 } ) Box( RUST, sheave + V( -.22f, s * .42f - .11f, -.6f ), sheave + V( .22f, s * .42f + .11f, .12f ) );
		// cage hanging above the collar
		float z0 = cz + 3.3f; foreach ( int a in new[] { -1, 1 } ) foreach ( int b in new[] { -1, 1 } ) Bar( RUST, V( SX + .1f + a * .7f, SY + b * .8f, z0 ), V( SX + .1f + a * .7f, SY + b * .8f, z0 + 2.2f ), .07f, .07f ); foreach ( float z in new[] { z0, z0 + 1.05f, z0 + 2.2f } ) foreach ( int a in new[] { -1, 1 } ) { Bar( RUST, V( SX - .6f, SY + a * .8f, z ), V( SX + .8f, SY + a * .8f, z ), .07f, .08f ); Bar( RUST, V( SX + .1f + a * .7f, SY - .8f, z ), V( SX + .1f + a * .7f, SY + .8f, z ), .07f, .08f ); }
		Box( RUST, V( SX - .6f, SY - .8f, z0 - .03f ), V( SX + .8f, SY + .8f, z0 + .03f ) ); Ribbed( FLAKED, V( SX + .1f, SY, z0 + 2.24f ), V( 1, 0, 0 ), V( 0, 1, 0 ), -.8f, .8f, _ => -.9f, _ => .9f, .2f, .03f ); Bar( RUST, V( SX + .05f, SY - .8f, z0 + 2.2f ), V( SX + .05f, SY, z0 + 2.9f ), .05f, .05f ); Bar( RUST, V( SX + .05f, SY + .8f, z0 + 2.2f ), V( SX + .05f, SY, z0 + 2.9f ), .05f, .05f );
	} );
	On( "wire", () => Tube( PAINTED, V( SX + .05f, SY, cz + 6.15f ), sheave + V( .95f, 0, 0 ), .022f, 6, false ) );
	Commit( g );

	// Two small buildings share one maker: posts, ribbed iron or boards, gable roof with rafters, door and windows.
	void Shed( string name, Vector3 at, float yaw, float hx, float hy, float eave, bool boards, (float s0, float s1, float z0, float z1)[] south, (float s0, float s1, float z0, float z1)[] north, (float s0, float s1, float z0, float z1)[] east, (float s0, float s1, float z0, float z1)[] west, Action<GameObject> fit )
	{
		var a = Area( name ); Frame( at, yaw ); float lo = 9; for ( int i = -2; i <= 2; i++ ) for ( int j = -2; j <= 2; j++ ) { var q = W( V( hx * i / 2, hy * j / 2, 0 ) ); lo = MathF.Min( lo, Ground( q.x, q.y ) - at.z ); }
		On( "concrete", () => Box( ROUGH, V( -hx - .12f, -hy - .12f, lo - .5f ), V( hx + .12f, hy + .12f, 0 ) ) ); On( "old", () => { for ( float y = -hy + .1f; y < hy - .05f; y += .3f ) Beam( V( -hx + .05f, y + .05f, .02f ), V( hx - .05f, y + .05f, .02f ), .29f, .05f ); } );
		float rise = hy * .55f; void Side4( Vector3 o, Vector3 s, float half, bool gable, (float s0, float s1, float z0, float z1)[] gaps )
		{
			var n = Vector3.Cross( s, Vector3.Up ); float H( float q ) => gable ? eave + (hy - MathF.Abs( q )) / hy * rise : eave; var cuts = gaps.SelectMany( e => new[] { e.s0, e.s1 } ).Append( -half ).Append( half ).Append( 0 ).Distinct().OrderBy( q => q ).ToArray();
			for ( int k = 0; k + 1 < cuts.Length; k++ )
			{
				float c0 = cuts[k], c1 = cuts[k + 1]; var hit = gaps.Where( e => e.s0 <= c0 + .001f && e.s1 >= c1 - .001f ).ToArray(); void Fill( float z0, Func<float, float> z1 )
				{
					if ( !boards ) { On( "tin", () => Ribbed( FLAKED, o, s, Vector3.Up, c0, c1, _ => z0, z1, .16f, .025f ) ); return; }
					On( "old", () => { for ( float q = c0; q < c1 - .01f; q += .24f ) { float e = MathF.Min( q + .235f, c1 ), h = z1( (q + e) / 2 ); if ( h - z0 > .05f ) Beam( o + s * (q + e) / 2 + V( 0, 0, z0 ), o + s * (q + e) / 2 + V( 0, 0, h ), MathF.Abs( s.x ) > .5f ? .04f : e - q, MathF.Abs( s.x ) > .5f ? e - q : .04f ); } } );
				}
				if ( hit.Length == 0 ) Fill( 0, H ); else { var e = hit[0]; if ( e.z0 > .05f ) Fill( 0, _ => e.z0 ); Fill( e.z1, H ); }
			}
			foreach ( var e in gaps )
			{
				On( "old", () => { foreach ( float q in new[] { e.s0, e.s1 } ) Beam( o + s * q + V( 0, 0, e.z0 ), o + s * q + V( 0, 0, e.z1 + .06f ), .14f, .14f ); Beam( o + s * (e.s0 - .08f) + V( 0, 0, e.z1 ), o + s * (e.s1 + .08f) + V( 0, 0, e.z1 ), .14f, .13f ); if ( e.z0 > .3f ) { Beam( o + s * (e.s0 - .1f) + V( 0, 0, e.z0 ), o + s * (e.s1 + .1f) + V( 0, 0, e.z0 ), .2f, .08f ); Beam( o + s * (e.s0 + e.s1) / 2 + V( 0, 0, e.z0 ), o + s * (e.s0 + e.s1) / 2 + V( 0, 0, e.z1 ), .05f, .05f ); Beam( o + s * e.s0 + V( 0, 0, (e.z0 + e.z1) / 2 ), o + s * e.s1 + V( 0, 0, (e.z0 + e.z1) / 2 ), .05f, .05f ); } } );
				if ( e.z0 > .3f ) On( "glass", () => { var p = new[] { o + s * e.s0 + V( 0, 0, e.z0 ), o + s * e.s1 + V( 0, 0, e.z0 ), o + s * e.s1 + V( 0, 0, e.z1 ), o + s * e.s0 + V( 0, 0, e.z1 ) }; Face( GLASS, p ); Face( GLASS, p.Reverse().ToArray() ); } );
			}
			On( "old", () => { int m = (int)MathF.Ceiling( half * 2 / 1.9f ); for ( int i = 0; i <= m; i++ ) { float q = -half + .1f + (half * 2 - .2f) * i / m; if ( gaps.Any( e => q > e.s0 - .02f && q < e.s1 + .02f ) ) continue; Beam( o + s * q - n * .1f, o + s * q - n * .1f + V( 0, 0, H( q ) - .05f ), .12f, .12f ); } if ( gaps.All( e => e.z0 > .3f ) ) Beam( o - s * half - n * .1f + V( 0, 0, .75f ), o + s * half - n * .1f + V( 0, 0, .75f ), .08f, .1f ); } );
		}
		Side4( V( 0, -hy, 0 ), V( 1, 0, 0 ), hx, false, south ); Side4( V( 0, hy, 0 ), V( -1, 0, 0 ), hx, false, north ); Side4( V( hx, 0, 0 ), V( 0, 1, 0 ), hy, true, east ); Side4( V( -hx, 0, 0 ), V( 0, -1, 0 ), hy, true, west );
		foreach ( int k in new[] { -1, 1 } ) { var v = V( 0, -k * hy, rise ).Normal; float len = MathF.Sqrt( hy * hy + rise * rise ) + .45f; var o = V( 0, k * hy, eave ) - v * .45f + V( 0, 0, .1f ); On( "tin", () => Ribbed( FLAKED, o, V( -k, 0, 0 ), v, -hx - .4f, hx + .4f, _ => 0, _ => len + .02f, .2f, .03f ) ); On( "old", () => { int m = (int)(hx * 2 / 1.3f); for ( int i = 0; i <= m; i++ ) { float x = -hx + hx * 2 * i / m; Beam( V( x, k * hy, eave ), V( x, 0, eave + rise ), .09f, .14f ); if ( k > 0 ) Beam( V( x, -hy, eave + .02f ), V( x, hy, eave + .02f ), .08f, .13f ); } } ); }
		On( "cart", () => Bar( RUST, V( -hx - .42f, 0, eave + rise + .15f ), V( hx + .42f, 0, eave + rise + .15f ), .42f, .05f ) ); fit( a ); Commit( a );
	}
	void Steps( Vector3 top, Vector3 outw, float w )
	{   // timber steps from a door sill down to the ground, in the current frame
		var side = V( -outw.y, outw.x, 0 ) * w / 2; On( "old", () => { for ( int k = 0; k < 9; k++ ) { var c = top + outw * (.16f + k * .3f) - V( 0, 0, (k + 1) * .19f ); var q = W( c ); if ( Ground( q.x, q.y ) > q.z - .02f ) break; Beam( c - side, c + side, .32f, .06f ); foreach ( int e in new[] { -1, 1 } ) Beam( c + side * e * .9f - V( 0, 0, .03f ), c + side * e * .9f - V( 0, 0, 1.6f ), .1f, .1f ); } } );
	}
	float wz = Top( -861, -922, 4.4f, 3.4f ) + .12f; Shed( "Winding house", V( -861, -922, wz ), 0, 4.3f, 3.3f, 3.5f, false, new[] { (-2.4f, -1f, 1.3f, 2.4f), (1f, 2.4f, 1.3f, 2.4f) }, new[] { (-3.2f, -2f, 0f, 2.3f), (.6f, 2f, 1.3f, 2.4f) }, new[] { (-.7f, .7f, 1.9f, 3.1f) }, new[] { (-.7f, .7f, 1.3f, 2.4f) }, a =>
	{
		var d = V( .4f, 0, 1.35f ); On( "cart", () =>
		{   // drum, flanges, brake band, gear, bearings
			Lathe( RUST, d - V( 0, 1f, 0 ), V( 0, 1, 0 ), new[] { (0f, 0f), (1.1f, 0f), (1.1f, .07f), (.78f, .08f), (.78f, 1.92f), (1.1f, 1.93f), (1.1f, 2f), (0f, 2f) }, 28 ); Tube( RUST, d - V( 0, 1.7f, 0 ), d + V( 0, 1.9f, 0 ), .09f, 12 ); Lathe( RUST, d + V( 0, 1.3f, 0 ), V( 0, 1, 0 ), new[] { (.8f, 0f), (.98f, 0f), (.98f, .16f), (.8f, .16f), (.8f, 0f) }, 28 ); for ( int k = 0; k < 6; k++ ) { float q = k * MathF.PI / 3; var o = V( MathF.Cos( q ), 0, MathF.Sin( q ) ); Bar( RUST, d + V( 0, 1.38f, 0 ), d + V( 0, 1.38f, 0 ) + o * .84f, .08f, .1f ); }
			for ( int k = 0; k < 28; k++ ) { float q = k * MathF.Tau / 28; var o = V( MathF.Cos( q ), 0, MathF.Sin( q ) ); Bar( RUST, d + V( 0, 1.3f, 0 ) + o * 1.0f, d + V( 0, 1.46f, 0 ) + o * 1.0f, .07f, .07f ); } foreach ( float y in new[] { -1.45f, 1.75f } ) { Box( RUST, V( d.x - .24f, y - .14f, 0 ), V( d.x + .24f, y + .14f, 1.1f ) ); Box( RUST, V( d.x - .17f, y - .14f, 1.1f ), V( d.x + .17f, y + .14f, 1.56f ) ); }
			Tube( RUST, V( -.85f, 1.2f, 1.0f ), V( -.85f, 1.6f, 1.0f ), .24f, 16 ); Tube( RUST, V( -.85f, .5f, 1.0f ), V( -.85f, 1.9f, 1.0f ), .05f, 8 ); foreach ( float y in new[] { .6f, 1.85f } ) Box( RUST, V( -1f, y - .08f, 0 ), V( -.7f, y + .08f, 1.05f ) ); foreach ( int k in new[] { 0, 1, 2 } ) { Bar( RUST, V( -1.2f, -2.2f + k * .25f, .1f ), V( -1.42f - k * .06f, -2.2f + k * .25f, 1.35f ), .05f, .03f ); }
		} );
		On( "wire", () => { for ( int k = 0; k < 16; k++ ) Lathe( PAINTED, d + V( 0, -.8f + k * .065f, 0 ), V( 0, 1, 0 ), new[] { (.79f, 0f), (.82f, .032f), (.79f, .064f) }, 20 ); } );
		On( "teal", () => { Tube( FLAKED, V( -2.9f, .9f, .95f ), V( -1.6f, .9f, .95f ), .42f, 18 ); Box( FLAKED, V( -2.8f, .55f, .1f ), V( -1.7f, 1.25f, .6f ) ); Tube( FLAKED, V( -1.6f, .9f, .95f ), V( -.85f, .9f, .97f ), .06f, 8 ); Box( FLAKED, V( -2.5f, .75f, 1.3f ), V( -2f, 1.05f, 1.6f ) ); } );
		Item( "electricalindustrialpanel1", V( -3.98f, -2.1f, 1.6f ), 0, a ); Item( CHAIR, V( -2.2f, -2.1f, .05f ), 5, a ); Item( "wooden_crate", V( 3.5f, 2.6f, .05f ), 10, a ); On( "drum", () => Drum( V( 3.6f, -2.7f, .05f ), Vector3.Up ) ); MineLamp( V( -1.2f, 0, 3.45f ), .35f, 9, 1.4f, a ); Item( "metaldoor02a", V( 3.16f, 3.4f, .03f ), 172, a, .8f, new Color( .45f, .5f, .46f ) );
		Steps( V( 2.6f, 3.4f, .05f ), V( 0, 1, 0 ), 1.4f ); Label( "No. 1 WINDER", V( 2.6f, 3.36f, 2.95f ), 90, .24f, new Color( .9f, .86f, .74f ), a );
	} );
	{ Frame( default ); var a = V( -861 + .4f - .2f, -922, wz + 1.35f + .8f ); On( "wire", () => Cable( a, sheave + V( -.4f, 0, .87f ), .25f, .022f, 8 ) ); Commit( g ); }
	float oz = Top( -797.5f, -903, 2.9f, 2.4f ) + .12f; Shed( "Assay office", V( -797.5f, -903, oz ), 0, 2.8f, 2.3f, 2.75f, true, new[] { (-1f, .4f, 1f, 2.1f) }, new[] { (-.8f, .8f, 1f, 2.1f) }, new[] { (-.6f, .6f, 1f, 2.1f) }, new[] { (-.55f, .6f, 0f, 2.2f) }, a =>
	{
		On( "old", () => { Beam( V( -1.6f, -1.85f, .86f ), V( 2.6f, -1.85f, .86f ), .75f, .07f ); foreach ( float x in new[] { -1.5f, .5f, 2.5f } ) foreach ( float y in new[] { -2.1f, -1.6f } ) Beam( V( x, y, 0 ), V( x, y, .84f ), .08f, .08f ); foreach ( float z in new[] { 1.25f, 1.7f } ) Beam( V( 1.1f, 2.05f, z ), V( 2.6f, 2.05f, z ), .3f, .04f ); foreach ( int s in new[] { -1, 1 } ) Beam( V( -4.1f, s * 2f, -.9f ), V( -4.1f, s * 2f, 2.25f ), .13f, .13f ); Beam( V( -4.1f, -2.2f, 2.3f ), V( -4.1f, 2.2f, 2.3f ), .13f, .15f ); for ( float y = -2.1f; y < 2.15f; y += .28f ) Beam( V( -4.3f, y, -.06f ), V( -2.85f, y, -.06f ), .27f, .06f ); } );
		On( "tin", () => Ribbed( FLAKED, V( -4.55f, 0, 2.38f ), V( 0, -1, 0 ), V( 1.7f, 0, .3f ).Normal, -2.4f, 2.4f, _ => 0, _ => 1.75f, .2f, .03f ) );
		On( "gold", () => { Lathe( PAINTED, V( .2f, -1.85f, .9f ), Vector3.Up, new[] { (0f, 0f), (.09f, 0f), (.08f, .02f), (.015f, .03f), (.012f, .34f), (0f, .35f) }, 12 ); Bar( PAINTED, V( -.02f, -1.85f, 1.22f ), V( .42f, -1.85f, 1.23f ), .012f, .02f ); foreach ( float x in new[] { -.02f, .42f } ) Lathe( PAINTED, V( x, -1.85f, .98f ), Vector3.Up, new[] { (0f, 0f), (.05f, .01f), (.075f, .035f), (.07f, .035f), (.045f, .015f), (0f, .008f) }, 12 ); } );
		On( "cart", () => { Box( ROUGH, V( 1.7f, .6f, 0 ), V( 2.6f, 1.6f, .95f ) ); Tube( RUST, V( 2.2f, 1.1f, .95f ), V( 2.2f, 1.1f, 4.9f ), .1f, 10 ); Box( RUST, V( 1.66f, .85f, .35f ), V( 1.7f, 1.35f, .75f ) ); } ); for ( int i = 0; i < 9; i++ ) Boulder( i < 5 ? V( -1.2f + i * .28f, -1.95f, .95f ) : V( 1.3f + (i - 5) * .32f, 2.05f, 1.78f ), .08f, i % 2 == 0 ? "ore" : "rubble" );
		Steps( V( -4.44f, 0, -.03f ), V( -1, 0, 0 ), 1.6f ); Item( "cabinetb", V( -2.45f, 1.9f, .05f ), -90, a ); Item( CHAIR, V( .1f, -.9f, .05f ), 85, a ); MineLamp( V( 0, 0, 2.7f ), .3f, 7, 1.3f, a ); Item( "wooden_door_01a", V( -2.78f, .5f, .05f ), 100, a, .8f, new Color( .5f, .45f, .38f ) ); Label( "ASSAY OFFICE", V( -4.6f, 0, 2.62f ), 180, .26f, new Color( .93f, .88f, .74f ), a ); On( "old", () => { foreach ( float z in new[] { 2.5f, 2.72f } ) Beam( V( -4.55f, -1.3f, z ), V( -4.55f, 1.3f, z ), .04f, .22f ); } );
	} );
	// Spoil and yard gear
	var y0 = Area( "Spoil and yard" ); Frame( default ); Heap( -848, -943, 11.5f, 9.5f, 5.4f, Ground, "waste", GRAVEL, 1.2f ); Heap( -829.5f, -952, 9.5f, 8.5f, 4.6f, Ground, "waste", GRAVEL, 1.2f ); Heap( -866, -939, 7.5f, 7f, 3f, Ground, "waste", GRAVEL, 1.1f );
	for ( int i = 0; i < 22; i++ ) { float a = Hash( i, 41 ) * MathF.Tau, r = .92f + Hash( i, 42 ) * .25f; var (cx, cy, rx, ry) = i % 2 == 0 ? (-848f, -943f, 11.5f, 9.5f) : (-829.5f, -952f, 9.5f, 8.5f); float x = cx + MathF.Cos( a ) * rx * r, y = cy + MathF.Sin( a ) * ry * r, s = .25f + Hash( i, 43 ) * .5f; Boulder( V( x, y, Ground( x, y ) + s * .2f ), s ); }
	Vector3 Gp( float x, float y, float up = 0 ) => V( x, y, Ground( x, y ) + up ); On( "old", () => { for ( int l = 0; l < 3; l++ ) for ( int i = 0; i < 6 - l; i++ ) { var c = Gp( -805, -913.5f, .14f + l * .25f ) + V( 0, (i + l * .5f) * .27f, 0 ); Beam( c - V( 2.1f, 0, 0 ), c + V( 2.1f, 0, 0 ), .24f, .24f ); } } ); On( "cart", () => { for ( int i = 0; i < 5; i++ ) Bar( RUST, Gp( -808.5f, -921.5f + i * .13f, .1f ), Gp( -803.5f, -921.4f + i * .13f, .1f ), .06f, .09f ); } );
	On( "drum", () => { Drum( Gp( -855.2f, -917.5f ), Vector3.Up ); Drum( Gp( -855.9f, -917.2f ), Vector3.Up ); } ); Item( "wooden_crate", Gp( -855.4f, -918.6f ), 14, y0 ); Cart( Gp( -838.5f, -933.4f, -.02f ), 35, false );
	Commit( y0 );
}
return new { faceTotal, rockFaces, lampCount, issues = issues.Take( 25 ), objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
