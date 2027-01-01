// Badlands: Dry Fork service station, Mesa Yard hangar and build yard, water tower, power line, trail and adit.
// Run: python sb.py cs lib.cs badlands.cs       Player yard, kept clear: x -927..-842, y -810..-755, level 59.55 m.
const string ROUGH = "materials/sbox/wall/concrete_rough_a.vmat", SLAB = "floor_concrete_a", STUCCO = "plastere", PAINTED = "metal_painted_c", FLAKED = "metal_painted_c_rust", RUST = "materials/sbox/trimsheets/metal/rust_trim.vmat",
	WOOD = "materials/sbox/floor/wooden_flooring_c_dirty.vmat", CHECK = "materials/sbox/floor/tile_c.vmat", TILES = "materials/sbox/wall/tile_a.vmat", CEIL = "materials/sbox/ceiling/ceiling_tiles_a.vmat", GLASS = "materials/sbox/glass/glass_a.vmat", FROST = "glass_dotted_a",
	RUBBER = "materials/sbox/trimsheets/rubber/rubber_trim_01.vmat", GRAVEL = "floor_gravel_sand_a", LITTER = "materials/ironvale_palms/bed_litter.vmat", TAR = "materials/sbox/roof/roof_bitumen_panels.vmat", ROCK = "cliff_rock_c", LIGHT = "materials/sbox/fx/light_100.vmat", BLOCKS = "materials/sbox/wall/block_c.vmat", OLDTAR = "floor_damaged_asphalt", TIMB = "wood_trim_02", GLOSS = "materials/sbox/wall/concrete_painted_a.vmat";
await Mats( LITTER, ROUGH, SLAB, STUCCO, PAINTED, FLAKED, RUST, WOOD, CHECK, TILES, CEIL, GLASS, FROST, RUBBER, GRAVEL, TAR, ROCK, LIGHT, BLOCKS, OLDTAR, TIMB, GLOSS );
await Models( @"telegraph_pole models/sbox/warehouse/shipping_container/shipping_container_03.vmdl models/sbox/warehouse/shipping_container/shipping_container_04.vmdl models/sbox/warehouse/shipping_container/shipping_container_06.vmdl skip scrap_block pipe_stack square_metal_stack2 ibc_water_tank wooden_crate metaldoor02a metaldoor03a wooden_door_01a
	bench_table_01 butcher_desk_01 cabinetb old_cooker fridge chestfreezer microwave toolchest modern_shelving_a6 ceilingfana pendant_light bulkhead_light electricenclosureoldbasket electricalindustrialpanel1 electricalindustrialpanel2 electricalmeter
	streetcabinetold aircon_unit_large_64x64_a aircon dangersign01 cardboard_box metal_fence_panel metal_fence_post debris_wood_01 dirt_mound_a dirt_mound_b telephone_box_no_door old_window plywood_stack tallgrass_a tallgrass_b budleja rock_scatter_pile_01 rock_scatter_pile_05" );
repeat[ROUGH] = 3.2f; repeat[SLAB] = 3.2f; repeat[CHECK] = 2.4f; repeat[RUBBER] = 6; repeat[OLDTAR] = 6; repeat[ROCK] = 4.5f; repeat[WOOD] = 2.4f; repeat[RUST] = 3.2f; repeat[PAINTED] = 3.2f; repeat[FLAKED] = 3.2f; repeat[GRAVEL] = 3.4f;
var root = Root( "Badlands" ); int lampCount = 0;
GameObject here = null; string onNow = "";
GameObject Area( string n ) { var g = new GameObject( true, n ); g.Parent = root; g.Tags.Add( "world" ); here = g; return g; }
Vector3 V( float x, float y, float z ) => new( x, y, z );

// ---- Finishes: every face goes into a named finish, then Commit() places the area and merges one mesh per finish.
var finish = new Dictionary<string, (Color c, bool solid, float smooth, bool shadow)>
{
	["plain"] = (Color.White, true, 0, true), ["concrete"] = (new( .86f, .82f, .75f ), true, 0, true), ["cream"] = (new( .93f, .86f, .70f ), true, 0, true), ["teal"] = (new( .30f, .50f, .48f ), true, 0, true),
	["red"] = (new( .62f, .20f, .14f ), true, 0, true), ["cladding"] = (new( .74f, .71f, .63f ), true, 0, false), ["roof"] = (new( .66f, .60f, .53f ), true, 0, false), ["steel"] = (new( .34f, .37f, .37f ), true, 0, true),
	["dark"] = (new( .13f, .13f, .14f ), true, 0, true), ["timber"] = (new( .66f, .58f, .50f ), true, 0, true), ["white"] = (new( .90f, .88f, .82f ), true, 0, true), ["litter"] = (new( .62f, .80f, .98f ), false, 0, false), ["ground"] = (new( .56f, .47f, .39f ), true, 40, false), ["lot"] = (new( .60f, .57f, .53f ), true, 40, false), ["caster"] = (Color.White, false, 0, true),
	["glass"] = (Color.White, true, 0, false), ["wire"] = (new( .07f, .07f, .07f ), false, 0, false), ["tyre"] = (new( .30f, .29f, .28f ), true, 50, true), ["round"] = (new( .70f, .66f, .58f ), true, 45, true), ["drum"] = (new( .52f, .20f, .13f ), true, 45, true),
	["drumblue"] = (new( .24f, .34f, .42f ), true, 45, true), ["rock"] = (new( .92f, .84f, .74f ), true, 55, true), ["mark"] = (new( .30f, .28f, .26f ), false, 0, false), ["lit"] = (new( 1f, .93f, .8f ), false, 0, false), ["yellow"] = (new( .80f, .58f, .14f ), true, 0, true)
};
var bins = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
void On( string f, Action build ) { onNow = f; var keep = faces.ToList(); faces.Clear(); build(); if ( !bins.TryGetValue( f, out var l ) ) bins[f] = l = new(); l.AddRange( faces ); faces.Clear(); faces.AddRange( keep ); }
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
GameObject Item( string id, Vector3 at, float yaw, GameObject parent, float scale = 1, Color? tint = null, bool solid = true, Rotation? local = null )
	=> Put( id, W( at ), 0, parent, scale, Rotation.FromYaw( heading ) * (local ?? Rotation.FromYaw( yaw )), solid, tint );
void Light( Vector3 at, float r, Color c, GameObject parent ) { Lamp( W( at ), r, c, parent ); lampCount++; }
void Label( string text, Vector3 at, float yaw, float height, Color c, GameObject parent, int weight = 700 )
{
	var go = new GameObject( true, "Lettering" ); go.Parent = parent; go.WorldPosition = W( at ) * U; go.WorldRotation = Rotation.FromYaw( heading + yaw + 180 );
	var t = go.Components.Create<TextRenderer>(); t.TextScope = new TextRendering.Scope( text, c, 96, "Roboto", weight ); t.Scale = height * U / 70f; t.FogStrength = 1;
}

// Scrub and loose stones along the feet of a building and the edges of a path, so that nothing meets the ground in a hard line. A spot is left out when anything is
// built there already (steps, decks, doors, tanks), found with a trace; places are world metres.
var tuft = new Random( 77 ); float Tf( float a, float b ) => a + (b - a) * (float)tuft.NextDouble(); int tufts = 0;
void Tuft( float x, float y, GameObject g, string kinds, bool free = false )
{
	float z = Ground( x, y ); if ( !free && scene.Trace.Sphere( .3f * U, new Vector3( x, y, z + .5f ) * U, new Vector3( x, y, z + 1.5f ) * U ).RunAll().Any( t => t.GameObject?.Components.Get<Terrain>( true ) is null ) ) return;
	var k = kinds.Split( ' ' ); var id = k[tuft.Next( k.Length )]; bool rock = id.StartsWith( "rock" ); Put( id, new Vector3( x, y, z - (rock ? .05f : .03f) ), Tf( 0, 360 ), g, rock ? Tf( .5f, .95f ) : id == "budleja" ? Tf( .4f, .7f ) : Tf( .5f, .85f ), null, false ); tufts++;
}
void Feet( Vector3 c, float yaw, float hx, float hy, GameObject g, string kinds, float every = 1.6f )
{	// round a rectangle hx, hy about c; closer together at the corners than along the walls
	var r = Rotation.FromYaw( yaw ); float len = 4 * (hx + hy); for ( float s = Tf( 0, every ); s < len; s += every * Tf( .55f, 1.5f ) )
	{
		float q = s, o = Tf( .42f, .85f ); var p = q < 2 * hx ? new Vector3( -hx + q, -hy - o, 0 ) : (q -= 2 * hx) < 2 * hy ? new Vector3( hx + o, -hy + q, 0 ) : (q -= 2 * hy) < 2 * hx ? new Vector3( hx - q, hy + o, 0 ) : new Vector3( -hx - o, hy - (q - 2 * hx), 0 );
		var w = c + r * p; Tuft( w.x, w.y, g, kinds );
	}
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
// kit models in the current frame; their front looks along -y at yaw 0. The first version of a model is its default and is written without a name
GameObject Kit( string choices, Vector3 at, float yaw = 0, float near = 12, bool solid = true ) => KitAny( choices, W( at ), heading + yaw, here, near, solid );
GameObject KitT( string id, Vector3 at, Rotation turn, string version = null, float scale = 1 ) => KitPut( id, W( at ), 0, here, version, scale, Rotation.FromYaw( heading ) * turn );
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
void LadderZone( Vector3 foot, float h, float yaw, GameObject parent )
{
	var go = new GameObject( true, "Ladder" ); go.Parent = parent; go.WorldPosition = W( foot + Vector3.Up * h / 2 ) * U; go.WorldRotation = Rotation.FromYaw( heading + yaw ); go.Tags.Add( "ladder" );
	var c = go.Components.Create<BoxCollider>(); c.IsTrigger = true; c.Scale = new Vector3( .35f, .7f, h ) * U; c.Static = true;
}
float Hash( int x, int y ) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffffff) / 16777215f; } }
float Noise( float x, float y ) { int i = (int)MathF.Floor( x ), j = (int)MathF.Floor( y ); float u = x - i, w = y - j; u = u * u * (3 - 2 * u); w = w * w * (3 - 2 * w); return (Hash( i, j ) * (1 - u) + Hash( i + 1, j ) * u) * (1 - w) + (Hash( i, j + 1 ) * (1 - u) + Hash( i + 1, j + 1 ) * u) * w; }
float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }

var roadDoc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) );
Vector3[] Road( string id ) => roadDoc.RootElement.EnumerateArray().First( e => e.GetProperty( "id" ).GetString() == id ).GetProperty( "pts" ).EnumerateArray().Select( a => { var q = a.EnumerateArray().Select( x => x.GetSingle() ).ToArray(); return V( q[0], q[1], q[2] ); } ).ToArray();
var dry = Road( "dry" ); var coast = Road( "coast" );

// ======================================================================= Hangar: 36 m span, 26 m deep, doors east.
{
	var g = Area( "Mesa Yard hangar" ); Frame( V( -949, -784, 59.5f ) );
	const float EAVE = 9.4f, PITCH = .2f, F = .15f; float Hr( float y ) => EAVE + (18 - MathF.Abs( y )) * PITCH;
	On( "concrete", () =>
	{
		Box( SLAB, V( -13.35f, -18.35f, -.5f ), V( 14.1f, 18.35f, F ) );
		var a = V( 14.1f, -13, F ); Quad( SLAB, a, V( 21, -13, .06f ), V( 21, 13, .06f ), V( 14.1f, 13, F ) ); Quad( SLAB, V( 14.1f, -13, -.3f ), V( 21, -13, -.3f ), V( 21, -13, .06f ), a ); Quad( SLAB, V( 21, 13, -.3f ), V( 14.1f, 13, -.3f ), V( 14.1f, 13, F ), V( 21, 13, .06f ) ); Quad( SLAB, V( 21, -13, -.3f ), V( 21, 13, -.3f ), V( 21, 13, .06f ), V( 21, -13, .06f ) );
	} );
	On( "mark", () => { foreach ( float x in new[] { -7.65f, -2.55f, 2.55f, 7.65f, 12.75f } ) Quad( ROUGH, V( x, -17.8f, F + .004f ), V( x + .018f, -17.8f, F + .004f ), V( x + .018f, 17.8f, F + .004f ), V( x, 17.8f, F + .004f ) ); foreach ( float y in new[] { -12f, -6, 0, 6, 12 } ) Quad( ROUGH, V( -12.8f, y, F + .003f ), V( 14, y, F + .003f ), V( 14, y + .018f, F + .003f ), V( -12.8f, y + .018f, F + .003f ) ); } );
	// Plinth walls; personnel door in the north wall near the front.
	const float DX0 = 9.2f, DX1 = 10.3f;
	Wall( V( -13, -18, 0 ), V( 13, -18, 0 ), 1.05f, .24f, BLOCKS, BLOCKS, "concrete", "concrete" );
	Wall( V( 13, 18, 0 ), V( DX1, 18, 0 ), 1.05f, .24f, BLOCKS, BLOCKS, "concrete", "concrete" ); Wall( V( DX0, 18, 0 ), V( -13, 18, 0 ), 1.05f, .24f, BLOCKS, BLOCKS, "concrete", "concrete" );
	Wall( V( -13, 18, 0 ), V( -13, -18, 0 ), 1.05f, .24f, BLOCKS, BLOCKS, "concrete", "concrete" );
	Wall( V( 13, -18, 0 ), V( 13, -11.9f, 0 ), 1.05f, .24f, BLOCKS, BLOCKS, "concrete", "concrete" ); Wall( V( 13, 11.9f, 0 ), V( 13, 18, 0 ), 1.05f, .24f, BLOCKS, BLOCKS, "concrete", "concrete" );
	// Cladding, with a ribbon of steel sash windows in the three middle bays.
	const float WL = 7.55f, W0 = 2.5f, W1 = 4.1f;
	On( "cladding", () =>
	{
		foreach ( int side in new[] { -1, 1 } )
		{
			var o = V( 0, side * 18.02f, 0 ); var s = V( -side, 0, 0 ); Func<float, float> c( float q ) => _ => q; float x0 = -13, x1 = 13;
			void Run( float a, float b, float z0, float z1 ) => Ribbed( FLAKED, o, s, Vector3.Up, side > 0 ? -b : a, side > 0 ? -a : b, c( z0 ), c( z1 ) );
			Run( x0, -WL, 1.0f, EAVE ); Run( -WL, WL, 1.0f, W0 ); Run( -WL, WL, W1, EAVE );
			if ( side > 0 ) { Run( WL, DX0, 1.0f, EAVE ); Run( DX0, DX1, 2.47f, EAVE ); Run( DX1, x1, 1.0f, EAVE ); } else Run( WL, x1, 1.0f, EAVE );
		}
		Ribbed( FLAKED, V( -13.02f, 0, 0 ), V( 0, -1, 0 ), Vector3.Up, -18, 18, _ => 1.0f, y => Hr( y ) );
		Ribbed( FLAKED, V( 13.02f, 0, 0 ), V( 0, 1, 0 ), Vector3.Up, -18, -11.9f, _ => 1.0f, y => Hr( y ) ); Ribbed( FLAKED, V( 13.02f, 0, 0 ), V( 0, 1, 0 ), Vector3.Up, 11.9f, 18, _ => 1.0f, y => Hr( y ) );
		Ribbed( FLAKED, V( 13.02f, 0, 0 ), V( 0, 1, 0 ), Vector3.Up, -11.9f, 0, _ => 8.2f, y => Hr( y ) ); Ribbed( FLAKED, V( 13.02f, 0, 0 ), V( 0, 1, 0 ), Vector3.Up, 0, 11.9f, _ => 8.2f, y => Hr( y ) );
	} );
	// Roof sheeting with one translucent strip per bay.
	float slope = MathF.Sqrt( 1 + PITCH * PITCH ), run = 18.4f * slope;
	foreach ( int side in new[] { -1, 1 } )
	{
		var o = V( 0, side * 18.4f, EAVE - .4f * PITCH + .03f ); var up = V( 0, -side, PITCH ).Normal; var s = V( -side, 0, 0 ); Func<float, float> k( float q ) => _ => q; float at = -13.3f;
		foreach ( float b in new[] { -10.2f, -5.1f, 0, 5.1f, 10.2f } )
		{
			float a0 = b - .56f, a1 = b + .56f; On( "roof", () => { Ribbed( FLAKED, o, s, up, at, a0, k( 0 ), k( run ) ); Ribbed( FLAKED, o, s, up, a0, a1, k( 0 ), k( 4.2f ) ); Ribbed( FLAKED, o, s, up, a0, a1, k( 14.2f ), k( run ) ); } );
			On( "glass", () => Ribbed( FROST, o, s, up, a0, a1, k( 4.1f ), k( 14.3f ) ) ); at = a1;
		}
		On( "roof", () => { Ribbed( FLAKED, o, s, up, at, 13.3f, k( 0 ), k( run ) ); } );
	}
	On( "teal", () =>
	{
		foreach ( int side in new[] { -1, 1 } )
		{
			foreach ( float x in new[] { -13.18f, 13.18f } ) Bar( PAINTED, V( x, side * 18.45f, Hr( 18.45f ) + .02f ), V( x, 0, Hr( 0 ) + .02f ), .3f, .22f );   // barge flashing
			Bar( PAINTED, V( -13.3f, side * .22f, Hr( 0 ) + .06f ), V( 13.3f, side * .22f, Hr( 0 ) + .06f ), .5f, .05f );                                      // ridge cap
			Extrude( PAINTED, new Vector2[] { new( -.09f, -.08f ), new( .09f, -.08f ), new( .09f, .08f ), new( .07f, .08f ), new( .07f, -.06f ), new( -.07f, -.06f ), new( -.07f, .08f ), new( -.09f, .08f ) }, V( -13.3f, side * 18.52f, 9.2f ), V( 13.3f, side * 18.52f, 9.2f ), Vector3.Up );
			foreach ( float x in new[] { -12.7f, 12.55f } ) { Tube( PAINTED, V( x, side * 18.52f, 9.14f ), V( x, side * 18.16f, 8.7f ), .05f ); Tube( PAINTED, V( x, side * 18.16f, .3f ), V( x, side * 18.16f, 8.72f ), .05f ); Tube( PAINTED, V( x, side * 18.16f, .32f ), V( x, side * 18.42f, .1f ), .05f ); }
			foreach ( float x in new[] { -13.03f, 13.03f } ) Box( PAINTED, V( x - .07f, side * 18.02f - .07f, 1.0f ), V( x + .07f, side * 18.02f + .07f, EAVE - .02f ) );
		}
		Box( PAINTED, V( 13.04f, -18.1f, 8.24f ), V( 13.78f, 18.1f, 8.3f ) ); Box( PAINTED, V( 13.72f, -18.1f, 7.98f ), V( 13.78f, 18.1f, 8.3f ) );   // weather hood over the door tracks
	} );
	// Frame
	On( "steel", () =>
	{
		for ( int i = 0; i < 6; i++ )
		{
			float x = -12.7f + 5.08f * i;
			foreach ( int s in new[] { -1, 1 } )
			{
				Box( PAINTED, V( x - .25f, s * 17.58f - .25f, F ), V( x + .25f, s * 17.58f + .25f, F + .03f ) ); IBeam( PAINTED, V( x, s * 17.6f, F + .02f ), V( x, s * 17.6f, 9.2f ), V( 0, 1, 0 ), .34f, .22f );
				Bar( PAINTED, V( x, s * 17.7f, 9.22f ), V( x, 0, 12.74f ), .18f, .18f ); Bar( PAINTED, V( x, s * 17.45f, 7.5f ), V( x, s * 15.95f, 8.95f ), .12f, .12f );
				for ( int k = 0; k < 6; k++ )
				{
					float a = s * 2.93f * (6 - k), b = s * 2.93f * (5 - k); float T( float y ) => 12.74f - MathF.Abs( y ) * .1989f;
					if ( k > 0 ) Bar( PAINTED, V( x, a, 8.98f ), V( x, a, T( a ) ), .09f, .09f ); Bar( PAINTED, V( x, k == 0 ? s * 17.2f : a, k == 0 ? 9.2f : T( a ) ), V( x, b, 8.98f ), .08f, .08f );
					if ( k > 0 ) Box( PAINTED, V( x - .055f, a - .2f, 8.88f ), V( x + .055f, a + .2f, 9.2f ) );   // gusset
				}
			}
			Bar( PAINTED, V( x, 0, 8.98f ), V( x, 0, 12.74f ), .09f, .09f ); Bar( PAINTED, V( x, -17.5f, 8.97f ), V( x, 17.5f, 8.97f ), .16f, .14f );
		}
		Vector2[] cee = { new( -.035f, -.09f ), new( .035f, -.09f ), new( .035f, -.07f ), new( -.015f, -.07f ), new( -.015f, .07f ), new( .035f, .07f ), new( .035f, .09f ), new( -.035f, .09f ) };
		foreach ( int s in new[] { -1, 1 } )
		{
			for ( float y = .35f; y < 18; y += 1.72f ) Extrude( PAINTED, cee, V( -13, s * y, Hr( y ) - .1f ), V( 13, s * y, Hr( y ) - .1f ), Vector3.Up );
			foreach ( float z in new[] { 2.42f, 4.18f, 6f, 7.8f, 9.2f } ) Bar( PAINTED, V( -13, s * 17.9f, z ), V( 13, s * 17.9f, z ), .12f, .1f );
			foreach ( float x in new[] { -12.7f, 7.62f } ) { Tube( PAINTED, V( x, s * 17.55f, 1.2f ), V( x + 5.08f, s * 17.55f, 8.8f ), .016f, 5, false ); Tube( PAINTED, V( x + 5.08f, s * 17.55f, 4.4f ), V( x, s * 17.55f, 8.8f ), .016f, 5, false ); }
		}
		foreach ( float x in new[] { -12.7f, 7.62f } ) for ( int k = -2; k < 2; k++ ) { float a = k * 8.8f, b = a + 8.8f; Tube( PAINTED, V( x, a, Hr( a ) - .32f ), V( x + 5.08f, b, Hr( b ) - .32f ), .014f, 5, false ); Tube( PAINTED, V( x + 5.08f, a, Hr( a ) - .32f ), V( x, b, Hr( b ) - .32f ), .014f, 5, false ); }
		foreach ( float y in new[] { -12f, -6, 0, 6, 12 } ) IBeam( PAINTED, V( -12.75f, y, F ), V( -12.75f, y, 8.9f ), V( 1, 0, 0 ), .24f, .16f );
		foreach ( float z in new[] { 2.4f, 4.4f, 6.4f, 8.2f } ) Bar( PAINTED, V( -12.94f, -18, z ), V( -12.94f, 18, z ), .1f, .1f );
		foreach ( int s in new[] { -1, 1 } ) { IBeam( PAINTED, V( 12.75f, s * 11.9f, F ), V( 12.75f, s * 11.9f, 8.9f ), V( 1, 0, 0 ), .3f, .2f ); foreach ( float z in new[] { 2.4f, 4.4f, 6.4f } ) Bar( PAINTED, V( 12.94f, s * 11.9f, z ), V( 12.94f, s * 18, z ), .1f, .1f ); }
		IBeam( PAINTED, V( 12.88f, -18, 8.4f ), V( 12.88f, 18, 8.4f ), Vector3.Up, .4f, .2f );
		foreach ( float x in new[] { 13.24f, 13.52f } ) { Box( PAINTED, V( x - .04f, -18.05f, 8.1f ), V( x + .04f, 18.05f, 8.2f ) ); Box( RUST, V( x - .02f, -18.05f, F ), V( x + .02f, 18.05f, F + .012f ) ); }
	} );
	// Four sliding leaves, parked open: 21 m clear.
	void Leaf( float x, float y0 )
	{
		float y1 = y0 + 6.1f, z0 = F + .06f, z1 = 8.02f;
		On( "cladding", () => Ribbed( FLAKED, V( x + .05f, 0, 0 ), V( 0, 1, 0 ), Vector3.Up, y0 + .04f, y1 - .04f, _ => z0 + .05f, _ => z1 - .04f, .42f, .035f ) );
		On( "teal", () =>
		{
			foreach ( float y in new[] { y0 + .05f, (y0 + y1) / 2, y1 - .05f } ) Bar( PAINTED, V( x, y, z0 ), V( x, y, z1 ), .1f, .09f ); foreach ( float z in new[] { z0 + .05f, 2.8f, 5.4f, z1 - .05f } ) Bar( PAINTED, V( x, y0, z ), V( x, y1, z ), .088f, .1f );
			Bar( PAINTED, V( x, y0 + .1f, z0 + .1f ), V( x, (y0 + y1) / 2, 2.8f ), .05f, .05f ); Bar( PAINTED, V( x, y1 - .1f, z0 + .1f ), V( x, (y0 + y1) / 2, 2.8f ), .05f, .05f );
		} );
		On( "dark", () => { foreach ( float y in new[] { y0 + .7f, y1 - .7f } ) { Tube( PAINTED, V( x - .03f, y, F + .09f ), V( x + .03f, y, F + .09f ), .085f, 12 ); Box( PAINTED, V( x - .02f, y - .06f, 8f ), V( x + .02f, y + .06f, 8.12f ) ); } Bar( PAINTED, V( x + .13f, y0 + .3f, 1.1f ), V( x + .13f, y0 + .3f, 1.5f ), .03f, .03f ); } );
	}
	Leaf( 13.24f, 11.95f ); Leaf( 13.52f, 10.5f ); Leaf( 13.24f, -18.05f ); Leaf( 13.52f, -16.9f );
	// Window ribbons: painted steel bars, some panes replaced by sheet.
	foreach ( int s in new[] { -1, 1 } )
	{
		float y = s * 18.02f; int n = 15; float step = WL * 2 / n;
		On( "steel", () => { for ( int i = 0; i <= n; i++ ) Bar( PAINTED, V( -WL + i * step, y, W0 ), V( -WL + i * step, y, W1 ), i % 5 == 0 ? .12f : .04f, .09f ); foreach ( float z in new[] { W0 + .03f, (W0 + W1) / 2, W1 - .03f } ) Bar( PAINTED, V( -WL, y, z ), V( WL, y, z ), .09f, z > W0 + .1f && z < W1 - .1f ? .035f : .08f ); Bar( PAINTED, V( -WL, y + s * .08f, W0 - .03f ), V( WL, y + s * .08f, W0 - .03f ), .2f, .03f ); } );
		for ( int i = 0; i < n; i++ ) for ( int j = 0; j < 2; j++ )
		{
			float r = Hash( i * 3 + s, j * 7 + 5 ), x0 = -WL + i * step, z0 = W0 + j * .8f; if ( r < .06f ) continue;
			On( r < .16f ? "cladding" : "glass", () => { var m = r < .16f ? FLAKED : GLASS; Quad( m, V( x0, y, z0 ), V( x0 + step, y, z0 ), V( x0 + step, y, z0 + .8f ), V( x0, y, z0 + .8f ) ); Quad( m, V( x0 + step, y, z0 ), V( x0, y, z0 ), V( x0, y, z0 + .8f ), V( x0 + step, y, z0 + .8f ) ); } );
		}
	}
	// Personnel door, standing open.
	On( "teal", () => { foreach ( float x in new[] { DX0, DX1 } ) Box( PAINTED, V( x - .04f, 17.74f, F ), V( x + .04f, 18.1f, 2.5f ) ); Box( PAINTED, V( DX0 - .04f, 17.74f, 2.42f ), V( DX1 + .04f, 18.1f, 2.5f ) ); } );
	Item( "metaldoor02a", V( DX0 + .06f, 18.1f, F ), 185, g, .83f, new Color( .55f, .72f, .70f ) );
	// Ridge turbines and wall louvre
	On( "round", () => { foreach ( float x in new[] { -7.6f, 0, 7.6f } ) Lathe( PAINTED, V( x, 0, 12.95f ), Vector3.Up, new[] { (.3f, 0f), (.3f, .35f), (.48f, .5f), (.55f, .75f), (.48f, 1f), (.2f, 1.14f), (0f, 1.16f) }, 16 ); } );
	On( "steel", () => { Box( PAINTED, V( -13.12f, -1.1f, 10f ), V( -13.03f, 1.1f, 11.6f ) ); for ( float z = 10.1f; z < 11.5f; z += .17f ) Bar( PAINTED, V( -13.17f, -1f, z ), V( -13.17f, 1f, z ), .12f, .03f ); } );
	// Lights
	foreach ( float x in new[] { -7.62f, 2.54f } ) foreach ( float y in new[] { -8.8f, 0f, 8.8f } ) { HangAny( "light_deep:grey light_deep", W( V( x, y, 8.92f ) ), .95f, here ); }
	foreach ( float x in new[] { -6.5f, 4f } ) foreach ( float y in new[] { -8.8f, 8.8f } ) Light( V( x, y, 7.2f ), 17, new Color( 1f, .88f, .70f ) * 1.5f, g );
	// Workshop strip along the back wall: everything else stays clear for players.
	Kit( "workbench_steel:grey", V( -12.25f, 8.35f, F ), 90 ); Kit( "board_tools_shadow", V( -12.72f, 8.35f, F + 1.15f ), 90 ); Item( "toolchest", V( -12.2f, 10.7f, F ), 0, g ); Item( "modern_shelving_a6", V( -12.55f, 3.2f, F ), 0, g ); Kit( "crate_box", V( -12, -3.1f, F ), 97 ); Kit( "crate_box:teak", V( -12.05f, -4.15f, F ), 86 ); Kit( "crate_open", V( -12.02f, -3.5f, F + .62f ), 70 ); Kit( "engine_block:rust", V( -11.9f, -1.6f, F ), 80 ); Kit( "generator_portable:yellow", V( -12.1f, 1.3f, F ), 85 );
	Kit( "jerry_can", V( -12.2f, 5.6f, F ), 80 ); Kit( "jerry_can:red", V( -12.15f, 6.0f, F ), 95 ); Item( "pipe_stack", V( -11.9f, 13.9f, F ), 0, g );
	On( "drum", () => { Drum( V( -12.1f, -8.6f, F ), Vector3.Up ); Drum( V( -12.05f, -9.3f, F ), Vector3.Up ); } ); On( "drumblue", () => { Drum( V( -11.45f, -8.9f, F ), Vector3.Up ); Drum( V( -12.1f, -10f, F ), Vector3.Up ); } );
	On( "tyre", () => { for ( int i = 0; i < 4; i++ ) Tyre( V( -12 + Hash( i, 2 ) * .06f, -14 + Hash( i, 9 ) * .06f, F + .12f + i * .235f ), Vector3.Up, .5f ); Tyre( V( -12.32f, -15.2f, F + .5f ), V( 1, 0, .28f ), .52f, .25f ); } );
	Item( "electricalindustrialpanel1", V( 7.2f, 17.72f, 1.75f ), -90, g ); Item( "electricalindustrialpanel2", V( 6.3f, 17.72f, 1.75f ), -90, g );
	On( "steel", () => { Tube( PAINTED, V( 7.2f, 17.68f, 2.1f ), V( 7.2f, 17.68f, 8.9f ), .025f, 6, false ); Tube( PAINTED, V( 6.3f, 17.68f, 2.1f ), V( 6.3f, 17.68f, 2.9f ), .02f, 6, false ); Tube( PAINTED, V( 6.3f, 17.68f, 2.9f ), V( 7.2f, 17.68f, 2.9f ), .02f, 6, false ); } );
	Label( "DRY FORK FLYING SERVICE", V( 13.12f, 0, 10.05f ), 0, 1.0f, new Color( .20f, .27f, .27f, .85f ), g, 800 ); Label( "CROP DUSTING  ·  SURVEY  ·  REPAIRS", V( 13.12f, 0, 9.0f ), 0, .42f, new Color( .25f, .28f, .27f, .7f ), g );
	KitPut( "light_wall_swan", W( V( 13.1f, 11.2f, 8.75f ) ), heading + 90, here, null, 1, null, false );
	Commit( g );
}

// ======================================================================= Yard surface, fence and gate
{
	var g = Area( "Mesa Yard" ); Frame( V( 0, 0, 59.5f ) );
	Action rim = null; On( "ground", () =>
	{
		const float c = 2f; float X0 = -937, X1 = -834, Y0 = -818, Y1 = -734;
		float Edge( float x, float y )
		{   // positive inside the graded area: main yard plus the drive in from the road
			float a = MathF.Min( MathF.Min( x + 928.2f, -836.5f - x ), MathF.Min( y + 815, -750 - y ) ), b = MathF.Min( MathF.Min( x + 905.5f, -894.5f - x ), MathF.Min( y + 760, -736.4f - y ) );
			return MathF.Max( a, b ) + (Noise( x / 5, y / 5 ) - .5f) * 2.2f + (Noise( x / 1.9f, y / 1.9f ) - .5f) * .8f;
		}
		float Z( float x, float y ) { float e = Edge( x, y ), z = .05f + (Noise( x / 6 + 9, y / 6 ) - .5f) * .03f; if ( y > -742 ) z = MathF.Max( z, .06f ); return e > 1.2f ? z : -.12f + (z + .12f) * Smooth( -1.2f, 1.2f, e ); }
		for ( float x = X0; x < X1; x += c ) for ( float y = Y0; y < Y1; y += c )
		{
			if ( Edge( x, y ) < -2.5f && Edge( x + c, y ) < -2.5f && Edge( x, y + c ) < -2.5f && Edge( x + c, y + c ) < -2.5f ) continue;
			Quad( GRAVEL, V( x, y, Z( x, y ) ), V( x + c, y, Z( x + c, y ) ), V( x + c, y + c, Z( x + c, y + c ) ), V( x, y + c, Z( x, y + c ) ) );
		}
		// height of the drawn plate, whichever way its squares are split
		float Plate( float x, float y )
		{
			float i = X0 + MathF.Floor( (x - X0) / c ) * c, j = Y0 + MathF.Floor( (y - Y0) / c ) * c, u = (x - i) / c, v = (y - j) / c, p = Z( i, j ), q = Z( i + c, j ), r = Z( i + c, j + c ), s = Z( i, j + c );
			return MathF.Max( v <= u ? p + (q - p) * u + (r - q) * v : p + (r - s) * u + (s - p) * v, u + v <= 1 ? p + (q - p) * u + (s - p) * v : r + (s - r) * (1 - u) + (q - r) * (1 - v) );
		}
		// the rim fades out in loose grit on both sides of the line where the gravel comes out of the ground; none on the hangar's ramp
		rim = () => { foreach ( var edge in Contours( X0 - 1, X1 + 1, Y0 - 1, Y1 + 1, Edge, .3f ) ) Ribbon( "litter", edge, true, new[] { (1.5f, 0f), (.8f, .36f), (.25f, .74f), (-.1f, .86f), (-.5f, .7f), (-1f, .34f), (-1.6f, 0f) }, ( x, y ) => { var w = W( V( x, y, 0 ) ); return MathF.Max( Plate( x, y ), Ground( w.x, w.y ) - 59.5f ) + .035f; }, ( x, y ) => x < -927.9f && MathF.Abs( y + 784 ) < 13.1f ); };
	} );
	rim();
	// Ranch wire on timber posts, steel corner assemblies, tube gates standing open.
	var line = new[] { V( -895, -750.5f, 0 ), V( -836, -750.5f, 0 ), V( -836, -816, 0 ), V( -964.4f, -816, 0 ), V( -964.4f, -750.5f, 0 ), V( -905, -750.5f, 0 ) };
	for ( int k = 0; k + 1 < line.Length; k++ )
	{
		var a = line[k]; var b = line[k + 1]; float len = (b - a).Length; int n = (int)MathF.Round( len / 3.2f ); var dir = (b - a).Normal; var pts = new List<Vector3>();
		for ( int i = 0; i <= n; i++ )
		{
			var p = a + (b - a) * (i / (float)n); float lean = (Hash( i, k + 3 ) - .5f) * .09f; bool end = i == 0 || i == n; p.z = Ground( p.x, p.y ) - 59.5f; var top = p + V( lean, (Hash( i, k + 8 ) - .5f) * .09f, end ? 1.62f : 1.36f + Hash( i, k ) * .1f );
			if ( i > 0 || k == 0 ) On( end ? "steel" : "timber", () => { if ( end ) Tube( FLAKED, p - Vector3.Up * .4f, top, .055f, 10 ); else Lathe( TIMB, p - Vector3.Up * .4f, top - p + Vector3.Up * .4f, new[] { (.062f, 0f), (.056f, (top - p).z + .37f), (.03f, (top - p).z + .4f), (0f, (top - p).z + .4f) }, 7 ); } );
			pts.Add( p );
		}
		On( "steel", () => { foreach ( var (p, s) in new[] { (pts[0], 1f), (pts[^1], -1f) } ) { Tube( FLAKED, p + Vector3.Up * 1.25f, p + dir * s * 2.1f + Vector3.Up * .06f, .03f, 7 ); } } );
		On( "wire", () => { for ( int i = 0; i < n; i++ ) foreach ( float z in new[] { .32f, .62f, .92f, 1.22f } ) Tube( PAINTED, pts[i] + Vector3.Up * z, pts[i + 1] + Vector3.Up * (z + (Hash( i, (int)(z * 9) ) - .5f) * .03f), .0045f, 3, false ); } );
		// One tall thin blocker per run so vehicles and players meet a solid fence
		var mid = W( (pts[0] + pts[^1]) / 2 + Vector3.Up * .65f ); var go = new GameObject( true, "Fence collision" ); go.Parent = g; go.Tags.Add( "world" ); go.WorldPosition = mid * U; go.WorldRotation = Rotation.LookAt( dir ); var bc = go.Components.Create<BoxCollider>(); bc.Static = true; bc.Scale = V( len, .06f, 1.3f ) * U;
	}
	foreach ( var (hinge, ang) in new[] { (V( -895, -750.5f, .02f ), -6f), (V( -905, -750.5f, .02f ), -173f) } )
	{
		var d = Rotation.FromYaw( ang ) * Vector3.Forward; var up = Vector3.Up; On( "steel", () =>
		{
			Tube( FLAKED, hinge - up * .3f, hinge + up * 1.9f, .075f, 12 );
			var a = hinge + d * .12f; var b = hinge + d * 4.75f; foreach ( float z in new[] { .22f, .52f, .82f, 1.12f, 1.42f } ) Tube( PAINTED, a + up * z, b + up * z, .024f, 8 ); foreach ( float t in new[] { 0f, .5f, 1f } ) { var p = a + (b - a) * t; Tube( PAINTED, p + up * .2f, p + up * 1.44f, .026f, 8 ); }
			Tube( PAINTED, a + up * 1.42f, (a + b) / 2 + up * .22f, .018f, 6 ); Tube( PAINTED, b + up * 1.42f, (a + b) / 2 + up * .22f, .018f, 6 );
		} );
	}
	// Yard board beside the gate
	On( "timber", () => { foreach ( float x in new[] { -909.4f, -906.8f } ) Beam( V( x, -749.7f, -.4f ), V( x, -749.7f, 2.5f ), .12f, .12f ); } ); On( "white", () => Box( FLAKED, V( -909.6f, -749.64f, 1.25f ), V( -906.6f, -749.6f, 2.45f ) ) );
	Label( "MESA YARD", V( -908.1f, -749.585f, 2.12f ), 90, .34f, new Color( .12f, .16f, .17f ), g, 800 ); Label( "OPEN LOTS  ·  HEAVY FABRICATION\nREPORT TO HANGAR", V( -908.1f, -749.585f, 1.62f ), 90, .15f, new Color( .2f, .2f, .2f ), g );
	// Store corner south of the hangar: containers, steel, drums and tyres.
	Item( "models/sbox/warehouse/shipping_container/shipping_container_04.vmdl", V( -957, -806.4f, .02f ), 0, g ); Item( "models/sbox/warehouse/shipping_container/shipping_container_03.vmdl", V( -949, -806.7f, .02f ), 180, g ); Item( "models/sbox/warehouse/shipping_container/shipping_container_06.vmdl", V( -956.4f, -810.4f, .02f ), 2, g ); Item( "models/sbox/warehouse/shipping_container/shipping_container_03.vmdl", V( -957.1f, -806.5f, 2.87f ), 1, g ); Item( "skip", V( -941.5f, -811.5f, .02f ), 78, g ); Item( "scrap_block", V( -937.4f, -812.6f, -.1f ), 25, g );
	Item( "pipe_stack", V( -944.2f, -805.6f, .02f ), 90, g, 1.6f ); Item( "square_metal_stack2", V( -944.4f, -807f, .02f ), 88, g, 1.6f ); Item( "ibc_water_tank", V( -938.5f, -805f, .02f ), 5, g ); Item( "ibc_water_tank", V( -937.1f, -805.1f, .02f ), -3, g );
	On( "drum", () => { foreach ( var (x, y) in new[] { (-934.8f, -804.6f), (-934.1f, -804.9f), (-934.5f, -805.4f) } ) Drum( V( x, y, .02f ), Vector3.Up ); Drum( V( -933.2f, -806.6f, .3f ), V( .5f, 1, 0 ) ); } ); On( "drumblue", () => { Drum( V( -933.5f, -804.4f, .02f ), Vector3.Up ); Drum( V( -935.4f, -805.1f, .02f ), Vector3.Up ); } );
	On( "tyre", () => { for ( int s = 0; s < 3; s++ ) for ( int i = 0; i < 5 - s; i++ ) Tyre( V( -932.5f - s * 1.15f + Hash( i, s ) * .08f, -812.4f + Hash( i, s + 5 ) * .1f, .16f + i * .25f ), Vector3.Up, .52f, .25f ); Tyre( V( -931.4f, -811.3f, .15f ), Vector3.Up, .5f ); } );
	Commit( g );
}

// ======================================================================= Water tower
{
	var g = Area( "Water tower" ); Frame( V( -957.2f, -757.6f, 59.5f ), 8 ); const float H = 12.5f, B = 2.9f, T = 1.9f; float K( float z ) => B + (T - B) * z / H;
	Vector3 Leg( int i, float z ) { float k = K( z ); return V( i is 0 or 3 ? k : -k, i < 2 ? k : -k, z ); }
	On( "concrete", () => { for ( int i = 0; i < 4; i++ ) { var p = Leg( i, 0 ); Box( ROUGH, V( p.x - .5f, p.y - .5f, -.5f ), V( p.x + .5f, p.y + .5f, .3f ) ); } Box( ROUGH, V( -.6f, -.6f, -.4f ), V( .6f, .6f, .2f ) ); } );
	On( "steel", () =>
	{
		float[] lv = { .3f, 4.3f, 8.3f, H };
		for ( int i = 0; i < 4; i++ )
		{
			int j = (i + 1) % 4; var c = Leg( i, .3f ); Box( FLAKED, c - V( .22f, .22f, 0 ), c + V( .22f, .22f, .03f ) ); Tube( FLAKED, Leg( i, .3f ), Leg( i, H ), .11f, 10 );
			for ( int k = 0; k < 3; k++ ) { Tube( FLAKED, Leg( i, lv[k] + .15f ), Leg( j, lv[k + 1] - .12f ), .016f, 5, false ); Tube( FLAKED, Leg( j, lv[k] + .15f ), Leg( i, lv[k + 1] - .12f ), .016f, 5, false ); Bar( FLAKED, Leg( i, lv[k + 1] ), Leg( j, lv[k + 1] ), .1f, .14f ); }
		}
		Tube( FLAKED, V( 0, 0, .1f ), V( 0, 0, H - .4f ), .13f, 10, false );   // riser
		// Balcony ring, brackets and rail
		const int n = 20; Vector3 C( int i, float r, float z ) { float a = i * MathF.Tau / n; return V( MathF.Cos( a ) * r, MathF.Sin( a ) * r, z ); }
		for ( int i = 0; i < n; i++ )
		{
			Quad( FLAKED, C( i, 2.6f, H + .16f ), C( i, 3.55f, H + .16f ), C( i + 1, 3.55f, H + .16f ), C( i + 1, 2.6f, H + .16f ) ); Quad( FLAKED, C( i + 1, 2.6f, H + .1f ), C( i + 1, 3.55f, H + .1f ), C( i, 3.55f, H + .1f ), C( i, 2.6f, H + .1f ) ); Quad( FLAKED, C( i, 3.55f, H + .06f ), C( i + 1, 3.55f, H + .06f ), C( i + 1, 3.55f, H + .26f ), C( i, 3.55f, H + .26f ) );
			if ( i is 14 ) continue; Tube( FLAKED, C( i, 3.5f, H + .1f ), C( i, 3.5f, H + 1.2f ), .02f, 6 ); foreach ( float z in new[] { .65f, 1.2f } ) if ( i != 13 || true ) Tube( FLAKED, C( i, 3.5f, H + z ), C( i + 1, 3.5f, H + z ), .02f, 6, false );
			if ( i % 2 == 0 ) Bar( FLAKED, C( i, 2.5f, H - .5f ), C( i, 3.4f, H + .06f ), .06f, .06f );
		}
		Tube( FLAKED, C( 15, 3.5f, H + .1f ), C( 15, 3.5f, H + 1.2f ), .02f, 6 );
		for ( int i = 0; i < 4; i++ ) Bar( FLAKED, Leg( i, H ), Leg( (i + 1) % 4, H ), .16f, .3f );
		float la = 14.5f * MathF.Tau / n; var ld = V( MathF.Cos( la ), MathF.Sin( la ), 0 ); Ladder( ld * 3.75f, ld * 3.75f + Vector3.Up * (H + 1.25f), ld * -1 );
		foreach ( float z in new[] { 4.3f, 8.3f } ) Bar( FLAKED, ld * (K( z ) + .02f) + Vector3.Up * z, ld * 3.72f + Vector3.Up * z, .05f, .05f );
	} );
	On( "round", () =>
	{
		Lathe( FLAKED, V( 0, 0, H ), Vector3.Up, new[] { (0f, -.75f), (.9f, -.62f), (1.75f, -.3f), (2.4f, .1f), (2.62f, .35f), (2.62f, 1.5f), (2.65f, 1.52f), (2.65f, 1.58f), (2.62f, 1.6f), (2.62f, 3f), (2.65f, 3.02f), (2.65f, 3.08f), (2.62f, 3.1f), (2.62f, 4.5f), (2.86f, 4.5f), (2.86f, 4.58f), (.5f, 5.55f), (.5f, 5.75f), (0f, 5.82f) }, 28 );
	} );
	float lad = 14.5f * 18; LadderZone( (Rotation.FromYaw( lad ) * V( 3.98f, 0, 0 )), H + 1.3f, lad + 180, g );
	for ( int i = 0; i < 4; i++ ) { float t = -12 + i * 19f + (i == 0 ? -2 : 0); Label( "MESA"[i].ToString(), Rotation.FromYaw( t ) * V( 2.66f, 0, H + 2.3f ), t, 1.0f, new Color( .2f, .3f, .32f, .85f ), g, 800 ); }   // lettered round the curve
	Commit( g );
}

// ======================================================================= Electrical compound west of the gate
{
	var g = Area( "Mesa substation" ); Frame( V( -921, -741.5f, 59.5f ) );
	On( "concrete", () => { Box( ROUGH, V( -5.2f, -3.6f, -.4f ), V( 5.2f, 3.6f, .1f ) ); Box( ROUGH, V( -1.5f, -1.1f, .1f ), V( 1.5f, 1.1f, .3f ) ); } ); Kit( "transformer_yard:sand", V( 0, 0, .0f ), 0 );
	for ( int i = 0; i < 3; i++ ) { float x = -3.25f + i * 3.25f; Item( "metal_fence_panel", V( x, -3.45f, .08f ), 180, g ); if ( i != 1 ) Item( "metal_fence_panel", V( x, 3.45f, .08f ), 0, g ); }
	foreach ( int s in new[] { -1, 1 } ) for ( int i = 0; i < 2; i++ ) Item( "metal_fence_panel", V( s * 4.88f, -1.66f + i * 3.32f, .08f ), s > 0 ? -90 : 90, g );
	Item( "metal_fence_panel", V( -1.62f, 5.05f, .08f ), 92, g );   // gate leaf standing open
	foreach ( var (x, y) in new[] { (-4.88f, -3.45f), (-1.63f, -3.45f), (1.63f, -3.45f), (4.88f, -3.45f), (-4.88f, 3.45f), (-1.63f, 3.45f), (1.63f, 3.45f), (4.88f, 3.45f), (-4.88f, 0), (4.88f, 0) } ) Item( "metal_fence_post", V( x, y, .06f ), 0, g );
	On( "steel", () =>
	{
		
		// Dead-end gantry
		foreach ( float x in new[] { -3.4f, 3.4f } ) { IBeam( FLAKED, V( x, -2.4f, .1f ), V( x, -2.4f, 6.4f ), V( 0, 1, 0 ), .2f, .2f ); Bar( FLAKED, V( x, -2.4f, 5.4f ), V( x * .75f, -2.4f, 6.3f ), .07f, .07f ); } IBeam( FLAKED, V( -3.9f, -2.4f, 6.4f ), V( 3.9f, -2.4f, 6.4f ), Vector3.Up, .22f, .16f );
	} );
	On( "drum", () => { foreach ( float x in new[] { -.7f, 0f, .7f } ) { Lathe( PAINTED, V( x * 2.4f, -2.4f, 6.29f ), Vector3.Down, new[] { (0f, 0f), (.05f, .02f), (.1f, .07f), (.04f, .11f), (.1f, .17f), (.04f, .21f), (.09f, .27f), (0f, .32f) }, 10 ); } } );
	On( "wire", () => { foreach ( float x in new[] { -.7f, 0f, .7f } ) Cable( V( x * 2.4f, -2.4f, 5.97f ), V( x, -.25f, 2.66f ), .12f, .012f, 6 ); } );
	Item( "streetcabinetold", V( 3.6f, 1.2f, .1f ), 180, g ); Item( "electricenclosureoldbasket", V( -4.0f, .6f, .75f ), 0, g ); On( "steel", () => { foreach ( float y in new[] { .35f, .85f } ) Box( FLAKED, V( -4.16f, y - .03f, .1f ), V( -4.08f, y + .03f, 1.35f ) ); } );
	Item( "dangersign01", V( 3.2f, 3.56f, 1.5f ), 90, g ); Item( "dangersign01", V( 4.97f, 1.6f, 1.5f ), 0, g );
	Commit( g );
}

// ======================================================================= Dry Fork station, square to Breaker Road
{
	var g = Area( "Dry Fork station" ); Frame( V( -866.3f, -735, 59.5f ), -19 ); const float F = .15f, HW = 3.35f, TOP = 4.25f, X = 8.5f, Y = 4.5f;
	// Forecourt follows the road edge, then levels out in front of the building.
	Vector3 Local( Vector3 w ) => Rotation.FromYaw( -heading ) * (w - origin); var edge = coast.Select( Local ).ToArray();
	(float d, float z) Near( float x, float y )
	{
		float best = 1e9f, z = 0; for ( int i = 0; i + 1 < edge.Length; i++ ) { if ( MathF.Abs( edge[i].x - x ) > 40 || MathF.Abs( edge[i].y - y ) > 45 ) continue; var a = edge[i]; var d = (edge[i + 1] - a).WithZ( 0 ); float t = Math.Clamp( ((x - a.x) * d.x + (y - a.y) * d.y) / d.LengthSquared, 0, 1 ); float q = MathF.Sqrt( MathF.Pow( a.x + d.x * t - x, 2 ) + MathF.Pow( a.y + d.y * t - y, 2 ) ); if ( q < best ) { best = q; z = a.z + (edge[i + 1].z - a.z) * t; } }
		return (best, z);
	}
	On( "lot", () =>
	{
		const int NX = 32, NY = 24; var p = new Vector3[NX + 1, NY + 1]; var low = new float[NX + 1, NY + 1];
		for ( int i = 0; i <= NX; i++ )
		{
			float x = -15 + i, y1 = 27; while ( y1 > 14 && Near( x, y1 ).d < 4.38f || y1 > 26.9f && Near( x, y1 ).d < 6 ) y1 -= .05f;
			for ( int j = 0; j <= NY; j++ )
			{
				float y = -6 + (y1 + 6) * j / NY; var (d, rz) = Near( x, y ); rz -= .012f; float z = rz + (.09f - rz) * Smooth( -2, 9, d - 4.38f ), g0 = -9; if ( j == NY ) z = rz;
				for ( int a = -2; a <= 2; a++ ) for ( int b = -2; b <= 2; b++ ) { var w = W( V( x + a * .55f, y + b * .55f, 0 ) ); g0 = MathF.Max( g0, Ground( w.x, w.y ) - 59.5f ); }
				low[i, j] = j == NY ? rz : j >= NY - 1 ? MathF.Min( g0 + .05f, rz + .16f ) : g0 + .06f; p[i, j] = V( x, y, MathF.Max( z, low[i, j] ) );
			}
		}
		for ( int k = 0; k < 14; k++ ) for ( int i = 0; i <= NX; i++ ) for ( int j = 0; j < NY; j++ ) { int l = Math.Max( 0, i - 1 ), q = Math.Min( NX, i + 1 ), t = Math.Max( 0, j - 1 ); p[i, j].z = MathF.Max( low[i, j], (p[l, j].z + p[q, j].z + p[i, t].z + p[i, j + 1].z) / 4 ); }
		foreach ( int i in new[] { 0, NX } ) for ( int j = 0; j < NY; j++ ) { var w = W( p[i, j] ); p[i, j].z = MathF.Min( p[i, j].z, Ground( w.x, w.y ) - 59.5f - .06f ); }   // sides run out into the dirt
		for ( int i = 0; i < NX; i++ ) for ( int j = 0; j < NY; j++ ) Quad( OLDTAR, p[i, j], p[i + 1, j], p[i + 1, j + 1], p[i, j + 1] );
		void Skirt( Vector3 a, Vector3 b ) => Quad( OLDTAR, a - Vector3.Up * .7f, b - Vector3.Up * .7f, b, a );
		for ( int i = 0; i < NX; i++ ) Skirt( p[i, 0], p[i + 1, 0] ); for ( int j = 0; j < NY; j++ ) { Skirt( p[NX, j], p[NX, j + 1] ); Skirt( p[0, j + 1], p[0, j] ); }
	} );
	On( "concrete", () =>
	{
		Box( ROUGH, V( -X - .1f, -Y - .1f, -.5f ), V( X + .1f, Y + .1f, F - .02f ) ); Box( ROUGH, V( -X - .1f, Y, -.4f ), V( 2.4f, Y + 1.3f, F ) );   // footing and front step
	} );
	// Floors and ceilings
	On( "plain", () => { Quad( CHECK, V( -X, -Y, F ), V( 2, -Y, F ), V( 2, Y, F ), V( -X, Y, F ) ); Quad( SLAB, V( 2, -Y, F ), V( X, -Y, F ), V( X, Y, F ), V( 2, Y, F ) ); } );
	On( "white", () =>
	{   // suspended ceiling with a few tiles down
		for ( int i = 0; i < 17; i++ ) for ( int j = 0; j < 14; j++ ) { if ( (i, j) is (3, 8) or (4, 8) or (12, 4) or (9, 11) ) continue; float x = -X + .2f + i * .6f, y = -Y + .2f + j * .61f; float x1 = MathF.Min( x + .6f, 1.9f ), y1 = MathF.Min( y + .61f, Y - .2f ); if ( x1 - x < .02f ) continue; Face( CEIL, new[] { V( x, y1, 3.0f ), V( x1, y1, 3.0f ), V( x1, y, 3.0f ), V( x, y, 3.0f ) }, new[] { new Vector2( 0, 1 ), new( .5f, 1 ), new( .5f, .5f ), new( 0, .5f ) } ); }
	} );
	On( "steel", () => { for ( int i = 0; i <= 17; i++ ) Bar( PAINTED, V( MathF.Min( -X + .2f + i * .6f, 1.9f ), -Y + .2f, 3.0f ), V( MathF.Min( -X + .2f + i * .6f, 1.9f ), Y - .2f, 3.0f ), .025f, .02f ); for ( int j = 0; j <= 14; j++ ) Bar( PAINTED, V( -X + .2f, -Y + .2f + j * .61f, 3.0f ), V( 1.9f, -Y + .2f + j * .61f, 3.0f ), .025f, .019f ); for ( float x = -7.6f; x < X; x += 1.2f ) Bar( PAINTED, V( x, -Y + .2f, 3.5f ), V( x, Y - .2f, 3.5f ), .08f, .22f ); } );
	On( "plain", () => { Quad( ROUGH, V( -X, Y, 3.62f ), V( X, Y, 3.62f ), V( X, -Y, 3.62f ), V( -X, -Y, 3.62f ) ); Quad( TAR, V( -X, -Y, 3.72f ), V( X, -Y, 3.72f ), V( X, Y, 3.84f ), V( -X, Y, 3.84f ) ); } );
	// Shell. Front travels from +x to -x because the outside is on the right.
	Wall( V( X, Y, 0 ), V( -X, Y, 0 ), TOP, .22f, STUCCO, GLOSS, "cream", "white", (1.0f, 5.7f, F, 3.2f), (7.0f, 9.7f, .85f, 2.65f), (10.1f, 11.5f, F, 2.45f), (11.8f, 14.2f, .85f, 2.65f), (14.4f, 16.7f, .85f, 2.65f) );
	Wall( V( -X, Y, 0 ), V( -X, -Y, 0 ), TOP, .22f, STUCCO, GLOSS, "cream", "white", (.5f, 3.4f, .85f, 2.65f), (6.6f, 7.4f, 1.6f, 2.4f) );
	Wall( V( -X, -Y, 0 ), V( X, -Y, 0 ), TOP, .22f, STUCCO, GLOSS, "cream", "white", (1.6f, 2.6f, 1.5f, 2.4f), (7.4f, 8.5f, F, 2.4f), (12.4f, 15.6f, 1.7f, 2.6f) );
	Wall( V( X, -Y, 0 ), V( X, Y, 0 ), TOP, .22f, STUCCO, GLOSS, "cream", "white", (3f, 6f, 1.7f, 2.6f) );
	// Partitions: bay wall with a door, kitchen wall with a servery and a door.
	Wall( V( 2, -Y + .2f, 0 ), V( 2, Y - .2f, 0 ), 3.6f, .14f, GLOSS, GLOSS, "white", "white", (4.6f, 5.7f, F, 2.3f) );
	Wall( V( -X + .2f, -1.5f, 0 ), V( 1.9f, -1.5f, 0 ), 3.0f, .14f, TILES, GLOSS, "white", "white", (2.6f, 5.0f, 1.2f, 2.1f), (7.4f, 8.5f, F, 2.3f) );
	On( "teal", () =>
	{   // Painted dado, coping and the sign fascia over the cafe
		void Band( Vector3 a, Vector3 b, float z0, float z1, float o ) { var d = (b - a).Normal; var n = V( d.y, -d.x, 0 ) * o; Quad( PAINTED, a + n + Vector3.Up * z0, b + n + Vector3.Up * z0, b + n + Vector3.Up * z1, a + n + Vector3.Up * z1 ); }
		foreach ( var (a, b) in new[] { (X, X - 1.0f), (2.8f, 1.5f), (1.5f, -1.2f), (-1.2f, -1.6f), (-3f, -X) } ) Band( V( a, Y, 0 ), V( b, Y, 0 ), .1f, .8f, .012f );
		Band( V( -X, Y, 0 ), V( -X, -Y, 0 ), .1f, .8f, .012f ); Band( V( X, -Y, 0 ), V( X, Y, 0 ), .1f, .8f, .012f ); Band( V( -X, -Y, 0 ), V( -1.1f, -Y, 0 ), .1f, .8f, .012f ); Band( V( 0, -Y, 0 ), V( X, -Y, 0 ), .1f, .8f, .012f );
		Box( PAINTED, V( -X - .06f, Y - .26f, TOP ), V( X + .06f, Y + .06f, TOP + .06f ) ); Box( PAINTED, V( -X - .06f, -Y - .06f, TOP ), V( X + .06f, -Y + .26f, TOP + .06f ) ); Box( PAINTED, V( -X - .06f, -Y + .26f, TOP ), V( -X + .26f, Y - .26f, TOP + .06f ) ); Box( PAINTED, V( X - .26f, -Y + .26f, TOP ), V( X + .06f, Y - .26f, TOP + .06f ) );
	} );
	// Window frames and glazing; two openings are boarded up.
	void Window( Vector3 a, Vector3 b, float z0, float z1, int cells, bool boarded )
	{
		var d = (b - a).Normal; var n = V( d.y, -d.x, 0 ); a -= n * .1f; b -= n * .1f; var up = Vector3.Up;
		On( "white", () => { Bar( PAINTED, a + up * z0, b + up * z0, .12f, .08f ); Bar( PAINTED, a + up * z1, b + up * z1, .1f, .08f ); for ( int i = 0; i <= cells; i++ ) { var p = a + (b - a) * (i / (float)cells); Bar( PAINTED, p + up * z0, p + up * z1, i == 0 || i == cells ? .1f : .05f, .09f ); } Bar( ROUGH, a + n * .12f + up * (z0 - .03f) - d * .08f, b + n * .12f + up * (z0 - .03f) + d * .08f, .2f, .06f ); } );
		if ( boarded ) On( "timber", () => { for ( float z = z0 + .1f; z < z1 - .05f; z += .235f ) { int k = (int)(z * 31); float t = (Hash( k, 4 ) - .5f) * .05f; Beam( a + n * .13f - d * (.05f + Hash( k, 1 ) * .12f) + up * (z + t), b + n * .13f + d * (.05f + Hash( k, 2 ) * .12f) + up * (z - t), .025f, .19f ); } } );
		On( "glass", () => { Quad( GLASS, a + up * z0, b + up * z0, b + up * z1, a + up * z1 ); Quad( GLASS, b + up * z0, a + up * z0, a + up * z1, b + up * z1 ); } );
	}
	Window( V( 1.5f, Y, 0 ), V( -1.2f, Y, 0 ), .85f, 2.65f, 2, false ); Window( V( -3.3f, Y, 0 ), V( -5.7f, Y, 0 ), .85f, 2.65f, 2, false ); Window( V( -5.9f, Y, 0 ), V( -8.2f, Y, 0 ), .85f, 2.65f, 2, true );
	Window( V( -X, Y - .5f, 0 ), V( -X, Y - 3.4f, 0 ), .85f, 2.65f, 3, false ); Window( V( -X, -2.1f, 0 ), V( -X, -2.9f, 0 ), 1.6f, 2.4f, 1, true );
	Window( V( -6.9f, -Y, 0 ), V( -5.9f, -Y, 0 ), 1.5f, 2.4f, 1, false ); Window( V( 3.9f, -Y, 0 ), V( 7.1f, -Y, 0 ), 1.7f, 2.6f, 4, false ); Window( V( X, -1.5f, 0 ), V( X, 1.5f, 0 ), 1.7f, 2.6f, 4, false );
	// Doors: glazed cafe door ajar, kitchen door, bay door rolled up.
	On( "teal", () => { foreach ( float x in new[] { -1.64f, -2.96f } ) Box( PAINTED, V( x - .04f, Y - .16f, F ), V( x + .04f, Y - .04f, 2.45f ) ); Box( PAINTED, V( -3f, Y - .16f, 2.37f ), V( -1.6f, Y - .04f, 2.45f ) ); } );
	Item( "wooden_door_01a", V( -2.9f, Y - .2f, F ), 8, g, .83f, new Color( .45f, .62f, .58f ) ); Item( "metaldoor03a", V( -1.05f, -Y + .1f, F ), -160, g, .82f, new Color( .8f, .78f, .7f ) );
	On( "cladding", () => { Tube( FLAKED, V( 2.95f, Y - .42f, 3.05f ), V( 7.35f, Y - .42f, 3.05f ), .2f, 14 ); for ( float z = 2.62f; z < 3.1f; z += .1f ) Bar( FLAKED, V( 2.86f, Y - .24f, z ), V( 7.44f, Y - .24f, z ), .03f, .092f ); } );
	On( "steel", () => { foreach ( float x in new[] { 2.8f, 7.5f } ) Box( PAINTED, V( x - .05f, Y - .32f, F ), V( x + .05f, Y - .2f, 3.2f ) ); Box( PAINTED, V( 2.86f, Y - .27f, 2.54f ), V( 7.44f, Y - .21f, 2.6f ) ); } );
	// Canopy over the pump island
	On( "steel", () =>
	{
		foreach ( float x in new[] { -3.2f, 3.2f } ) { Tube( FLAKED, V( x, 13, .1f ), V( x, 13, 4.4f ), .1f, 14 ); Box( FLAKED, V( x - .2f, 12.8f, .28f ), V( x + .2f, 13.2f, .31f ) ); IBeam( FLAKED, V( x, 4.3f, 4.5f ), V( x, 16.8f, 4.5f ), Vector3.Up, .26f, .14f ); }
		for ( float y = 5.2f; y < 17; y += 1.6f ) Bar( FLAKED, V( -6, y, 4.7f ), V( 6, y, 4.7f ), .07f, .14f );
	} );
	On( "roof", () => { Ribbed( FLAKED, V( 0, 4.4f, 4.82f ), V( 1, 0, 0 ), V( 0, 1, 0 ), -6.05f, 6.05f, _ => 0, _ => 12.6f ); } );
	On( "cream", () => { Box( PAINTED, V( -6.15f, 16.95f, 4.42f ), V( 6.15f, 17.05f, 5.05f ) ); foreach ( int s in new[] { -1, 1 } ) Box( PAINTED, V( s * 6.1f - .05f, 4.56f, 4.42f ), V( s * 6.1f + .05f, 16.95f, 5.05f ) ); } );
	On( "red", () => { Box( PAINTED, V( -6.17f, 17.05f, 4.42f ), V( 6.17f, 17.075f, 4.6f ) ); foreach ( int s in new[] { -1, 1 } ) Box( PAINTED, V( s * 6.16f - .012f, 4.56f, 4.42f ), V( s * 6.16f + .012f, 17.05f, 4.6f ) ); } );
	On( "concrete", () => { Box( ROUGH, V( -4.2f, 12.4f, -.4f ), V( 4.2f, 13.6f, .28f ) ); } );
	On( "yellow", () => { foreach ( float x in new[] { -4.6f, 4.6f } ) Lathe( FLAKED, V( x, 13, -.3f ), Vector3.Up, new[] { (.085f, 0f), (.085f, 1.3f), (.05f, 1.37f), (0f, 1.39f) }, 12 ); } );
	void Pump( float x )
	{
		Kit( x < 0 ? "fuel_pump:red" : "fuel_pump:butter", V( x, 13, .28f ), 180, 1 ); foreach ( int s in new[] { -1, 1 } ) Label( x < 0 ? "REGULAR" : "DIESEL", V( x, 13 + s * .28f, 2.08f ), s * 90, .105f, new Color( .93f, .88f, .76f ), g );
	}
	Pump( -1.6f ); Pump( 1.6f );
	// Cafe: counter, stools, booths under the windows.
	On( "teal", () => { Box( TILES, V( -7.2f, .35f, F ), V( .2f, .75f, 1.0f ) ); } ); On( "timber", () => { Box( WOOD, V( -7.35f, .2f, 1.0f ), V( .3f, 1.0f, 1.06f ) ); foreach ( float z in new[] { 2.3f } ) Box( WOOD, V( -8.1f, -1.48f, z ), V( .2f, -1.22f, z + .04f ) ); } );
	for ( int i = 0; i < 6; i++ ) Kit( "stool_bar_padded", V( -6.8f + i * 1.25f, 1.45f, F ), 0, .1f );   // one row, one kind
	foreach ( float x in new[] { -7.05f, -4.4f } )
	{
		foreach ( int s in new[] { -1, 1 } ) Kit( "booth_seat", V( x + s * .95f, 3.6f, F ), s > 0 ? -90 : 90, .1f ); On( "timber", () => Box( WOOD, V( x - .36f, 3.0f, F + .71f ), V( x + .36f, 4.2f, F + .75f ) ) ); On( "steel", () => Tube( PAINTED, V( x, 3.6f, F ), V( x, 3.6f, F + .71f ), .04f, 8 ) );
	}
	Item( "ceilingfana", V( -5f, 2.1f, 2.98f ), 20, g, .75f, null, false ); foreach ( float x in new[] { -6.2f, -3.2f, -.4f } ) { HangAny( "light_saucer:turq", W( V( x, .7f, 3f ) ), .95f, here, heading ); }
	On( "dark", () => { Box( PAINTED, V( -5.75f, -1.42f, 2.4f ), V( -2.75f, -1.34f, 2.92f ) ); Box( PAINTED, V( -.9f, .36f, 1.06f ), V( -.45f, .72f, 1.3f ) ); } ); Label( "EGGS & HASH 1.95   PIE .85   COFFEE .40", V( -4.25f, -1.33f, 2.66f ), 90, .115f, new Color( .85f, .83f, .75f ), g, 500 );
	Item( "microwave", V( -7.6f, -1.15f, 1.02f ), 90, g ); On( "steel", () => Box( PAINTED, V( -8.2f, -1.45f, F ), V( -6.1f, -.85f, 1.02f ) ) );
	// Kitchen
	Item( "old_cooker", V( -5.4f, -3.85f, F ), 90, g ); Item( "fridge", V( -7.75f, -3.8f, F ), 90, g ); Item( "chestfreezer", V( -3.6f, -3.75f, F ), 90, g ); Item( "cabinetb", V( 1.5f, -4f, F ), 90, g ); Item( "cardboard_box", V( .8f, -3.9f, F ), 14, g, .8f );
	// Workshop bay
	Item( "toolchest", V( 7.85f, -2.8f, F ), 180, g ); Kit( "workbench_steel:red", V( 5.5f, -3.95f, F ), 180 ); Kit( "engine_block:sky", V( 7.6f, -4.0f, F ), 170 ); Item( "modern_shelving_a6", V( 8.25f, 2.4f, F ), 180, g ); On( "drum", () => { Drum( V( 2.55f, -3.9f, F ), Vector3.Up ); } ); On( "drumblue", () => Drum( V( 3.2f, -3.95f, F ), Vector3.Up ) );
	On( "tyre", () => { for ( int i = 0; i < 3; i++ ) Tyre( V( 7.8f, .1f + Hash( i, 4 ) * .06f, F + .12f + i * .23f ), Vector3.Up ); foreach ( float x in new[] { 3.3f, 4.1f, 4.9f } ) Tyre( V( x, -4.05f, 2.95f ), V( 1, 0, 0 ), .34f, .2f ); } );
	On( "steel", () => { foreach ( float y in new[] { -4.2f, -3.85f } ) Tube( PAINTED, V( 2.9f, y, 2.64f ), V( 5.4f, y, 2.64f ), .02f, 6 ); foreach ( float x in new[] { 2.9f, 5.4f } ) Bar( PAINTED, V( x, -4.3f, 2.62f ), V( x, -3.8f, 2.62f ), .03f, .04f ); foreach ( float x in new[] { 4.35f, 5.95f } ) Box( RUST, V( x - .05f, -2.5f, F ), V( x + .05f, 3.4f, F + .02f ) ); } );
	On( "timber", () => { for ( int i = 0; i < 25; i++ ) if ( i != 9 ) Box( WOOD, V( 4.42f, -2.5f + i * .236f, F ), V( 5.88f, -2.28f + i * .236f, F + .03f ) ); } );   // boarded inspection pit
	HangAny( "light_caged:butter", W( V( 5.2f, 0, 3.6f ) ), .55f, here );
	Light( V( -4.6f, 2.0f, 2.5f ), 8, new Color( 1f, .82f, .58f ) * .9f, g ); Light( V( -3.5f, -3f, 2.6f ), 6, new Color( 1f, .86f, .66f ) * .7f, g ); Light( V( 5.2f, 0, 2.8f ), 8, new Color( 1f, .86f, .66f ) * .9f, g );
	// Roof plant, services and yard clutter with a reason to be there
	Item( "aircon_unit_large_64x64_a", V( -2, -1.8f, 3.76f ), 90, g, .8f ); On( "steel", () => { Tube( PAINTED, V( -5.4f, -3.6f, 3.7f ), V( -5.4f, -3.6f, 5.1f ), .11f, 10 ); Lathe( PAINTED, V( -5.4f, -3.6f, 5.15f ), Vector3.Up, new[] { (0f, 0f), (.2f, 0f), (0f, .14f) }, 12 ); foreach ( float x in new[] { -8.3f, 8.3f } ) { Tube( PAINTED, V( x, -4.57f, .2f ), V( x, -4.57f, 3.6f ), .04f, 8 ); Box( PAINTED, V( x - .12f, -4.72f, 3.6f ), V( x + .12f, -4.5f, 3.82f ) ); } Tube( PAINTED, V( 8.56f, -3.4f, 1.9f ), V( 8.56f, -3.4f, 5.4f ), .03f, 8 ); } );
	Item( "electricalmeter", V( 8.51f, -3.4f, 1.7f ), 0, g, 1.3f ); KitPut( "light_wall_swan", W( V( -2.3f, Y + .02f, 2.9f ) ), heading + 180, here, "red", 1, null, false ); Kit( "phone_booth:red", V( -10.2f, 3.6f, .07f ), 180 ); Kit( "picnic_round", V( -11.6f, -.8f, .07f ), 20 ); Kit( "car_parts:sky", V( 10.6f, -3.6f, .07f ), 100 ); Kit( "car_door:butter", V( 8.8f, 1.6f, .07f ), 90 ); Item( "dirt_mound_b", V( 7.6f, 5.4f, .05f ), 40, g, .8f, new Color( .62f, .54f, .48f ) ); Item( "dirt_mound_b", V( -8.4f, -5.2f, .04f ), 10, g, .8f, new Color( .62f, .54f, .48f ) );
	On( "drum", () => { Drum( V( 9.1f, -2.2f, .07f ), Vector3.Up ); Drum( V( 9.15f, -1.5f, .07f ), Vector3.Up ); } ); On( "tyre", () => { for ( int i = 0; i < 4; i++ ) Tyre( V( 9.25f, -.5f + Hash( i, 1 ) * .08f, .19f + i * .23f ), Vector3.Up ); Tyre( V( 8.82f, .6f, .42f ), V( 1, 0, .3f ) ); } );
	// Propane tank and condenser behind the kitchen
	Kit( "tank_propane", V( 3.8f, -6.55f, .02f ), 180 );
	On( "steel", () => { Tube( PAINTED, V( 3.7f, -5.93f, .1f ), V( 3.4f, -4.52f, .4f ), .015f, 6 ); foreach ( float x in new[] { -4.62f, -3.98f } ) Bar( PAINTED, V( x, -4.5f, 2.35f ), V( x, -4.92f, 2.35f ), .04f, .05f ); } );
	Item( "aircon", V( -4.3f, -4.74f, 2.38f ), 180, g ); Item( "electricenclosureoldbasket", V( .95f, -4.6f, 1.1f ), -90, g, .9f );
	// Lettering on the building and the tall road sign
	On( "red", () => { Box( PAINTED, V( -7.6f, Y - .12f, TOP + .06f ), V( .8f, Y + .02f, TOP + 1.15f ) ); } ); On( "steel", () => { foreach ( float x in new[] { -6.8f, -3.4f, 0f } ) Bar( PAINTED, V( x, Y - .16f, TOP + 1f ), V( x, Y - 1.2f, 3.85f ), .05f, .05f ); } );
	Label( "DRY FORK CAFE", V( -3.4f, Y + .035f, TOP + .6f ), 90, .78f, new Color( .93f, .87f, .72f ), g, 900 ); Label( "GARAGE", V( 5.15f, Y + .02f, 3.68f ), 90, .42f, new Color( .30f, .42f, .40f, .9f ), g, 800 );
	{
		float sx = -13.6f, sy = 17.5f, gz = Ground( W( V( sx, sy, 0 ) ).x, W( V( sx, sy, 0 ) ).y ) - 59.5f; const float Z = 7.4f;
		On( "concrete", () => Box( ROUGH, V( sx - 1.9f, sy - .5f, gz - .6f ), V( sx + 1.9f, sy + .5f, gz + .22f ) ) );
		On( "steel", () => { foreach ( int s in new[] { -1, 1 } ) { Tube( FLAKED, V( sx + s * 1.35f, sy, gz ), V( sx + s * 1.35f, sy, Z + 4.2f ), .11f, 12 ); Box( FLAKED, V( sx + s * 1.35f - .2f, sy - .2f, gz + .22f ), V( sx + s * 1.35f + .2f, sy + .2f, gz + .25f ) ); } foreach ( float z in new[] { 3.4f, 5.2f } ) Bar( FLAKED, V( sx - 1.35f, sy, z ), V( sx + 1.35f, sy, z ), .08f, .1f ); } );
		On( "cream", () => { Box( FLAKED, V( sx - 2.6f, sy - .24f, Z ), V( sx + 2.6f, sy + .24f, Z + 2.5f ) ); } ); On( "red", () => { Box( PAINTED, V( sx - 2.75f, sy - .28f, Z + 2.5f ), V( sx + 2.75f, sy + .28f, Z + 2.62f ) ); Box( PAINTED, V( sx - 2.75f, sy - .28f, Z - .12f ), V( sx + 2.75f, sy + .28f, Z ) ); Box( FLAKED, V( sx - 1.9f, sy - .2f, Z + 2.62f ), V( sx + 1.9f, sy + .2f, Z + 3.9f ) ); } );
		On( "white", () => { Box( FLAKED, V( sx - 1.15f, sy - .1f, 3.6f ), V( sx + 1.15f, sy + .1f, 5f ) ); } );
		foreach ( int s in new[] { -1, 1 } )
		{
			// The sign faces along the road, so both directions of traffic can read it.
			Label( "FUEL", V( sx, sy + s * .21f, Z + 3.25f ), s * 90, 1.0f, new Color( .95f, .89f, .74f ), g, 900 ); Label( "DRY FORK", V( sx, sy + s * .25f, Z + 1.62f ), s * 90, .7f, new Color( .55f, .15f, .10f ), g, 900 ); Label( "CAFE  ·  GARAGE", V( sx, sy + s * .25f, Z + .6f ), s * 90, .4f, new Color( .22f, .36f, .35f ), g, 800 );
			Label( "REG    1 1  9\nDSL    1   4", V( sx, sy + s * .11f, 4.3f ), s * 90, .25f, new Color( .12f, .12f, .12f ), g, 700 );
		}
	}
	Commit( g );
}

// ======================================================================= Power line: Dry Fork Road to the substation, with branches to the station and hangar
{
	var g = Area( "Power line" ); Frame( default );
	var poles = new List<Vector3>(); int near = Enumerable.Range( 0, dry.Length ).OrderBy( i => (dry[i] - V( -862, -668, 60 )).Length ).First();
	for ( int k = near; k > 6 && poles.Count < 7; k -= 21 ) { var t = (dry[k] - dry[k - 1]).WithZ( 0 ).Normal; var p = dry[k] + V( t.y, -t.x, 0 ) * 12.5f; if ( MathF.Sqrt( MathF.Pow( p.x + 880, 2 ) + MathF.Pow( p.y + 700, 2 ) ) > 300 ) break; poles.Insert( 0, V( p.x, p.y, Ground( p.x, p.y ) ) ); }
	foreach ( var (x, y) in new[] { (-899f, -701f), (-909.5f, -733f) } ) poles.Add( V( x, y, Ground( x, y ) ) );
	(Vector3 l, Vector3 c, Vector3 r) Pole( Vector3 p, Vector3 dir )
	{
		dir = dir.WithZ( 0 ).Normal; var s = V( -dir.y, dir.x, 0 ); float yaw = MathF.Atan2( dir.y, dir.x ) * 57.29578f; var go = Put( "telegraph_pole", p - Vector3.Up * .35f, yaw, g, 1.12f ); float z = 8.15f; var a = p + Vector3.Up * z + dir * .17f;
		On( "timber", () => Beam( a - s * 1.15f, a + s * 1.15f, .1f, .13f ) ); On( "steel", () => { foreach ( int q in new[] { -1, 1 } ) Bar( FLAKED, a + s * q * .7f, a - Vector3.Up * .65f + dir * -.02f, .03f, .04f ); } );
		foreach ( float o in new[] { -1.05f, 0, 1.05f } ) On( "drum", () => Lathe( PAINTED, a + s * o + Vector3.Up * .06f, Vector3.Up, new[] { (.02f, 0f), (.02f, .06f), (.065f, .07f), (.05f, .12f), (.065f, .14f), (.04f, .2f), (0f, .22f) }, 9 ) );
		var top = a + Vector3.Up * .27f; return (top - s * 1.05f, top, top + s * 1.05f);
	}
	(Vector3 l, Vector3 c, Vector3 r)? last = null; var tops = new List<(Vector3 l, Vector3 c, Vector3 r)>();
	for ( int i = 0; i < poles.Count; i++ )
	{
		var d = i == 0 ? poles[1] - poles[0] : i == poles.Count - 1 ? poles[i] - poles[i - 1] : (poles[i + 1] - poles[i]).WithZ( 0 ).Normal + (poles[i] - poles[i - 1]).WithZ( 0 ).Normal;
		var t = Pole( poles[i], d ); if ( last is (Vector3, Vector3, Vector3) q ) { float sag = (poles[i] - poles[i - 1]).Length * .022f; On( "wire", () => { Cable( q.l, t.l, sag ); Cable( q.c, t.c, sag * 1.08f ); Cable( q.r, t.r, sag * .96f ); } ); } last = t; tops.Add( t );
	}
	var end = tops[^1]; On( "wire", () => { Cable( end.l, V( -919.3f, -743.9f, 65.47f ), .3f ); Cable( end.c, V( -921, -743.9f, 65.47f ), .3f ); Cable( end.r, V( -922.7f, -743.9f, 65.47f ), .3f ); } );
	// Stub pole feeding the hangar and pump
	var stub = V( -934.5f, -752.5f, 59.5f ); var st = Pole( stub, V( -1, -.6f, 0 ) ); On( "wire", () => { foreach ( float o in new[] { -1.7f, 1.7f } ) Cable( V( -921 + o, -743.9f, 65.6f ), o < 0 ? st.r : st.l, .3f ); Cable( st.c, V( -942, -765.9f, 67.6f ), .4f ); Cable( st.r, V( -955.4f, -756f, 62.6f ), .7f ); } );
	var stp = Rotation.FromYaw( -19 ) * V( 8.56f, -3.4f, 5.35f ) + V( -866.3f, -735, 59.5f ); var mid = V( -884.5f, -738, Ground( -884.5f, -738 ) ); var m = Pole( mid, V( 1, .1f, 0 ) ); On( "wire", () => { Cable( tops[^2].l, m.l, .8f ); Cable( tops[^2].r, m.r, .8f ); Cable( m.c, stp, .7f ); } );
	Commit( g );
}

foreach ( var (p, a, hx, hy) in new[] { (new Vector3( -949, -784, 0 ), 0f, 13.4f, 18.4f), (new Vector3( -866.3f, -735, 0 ), -19f, 8.7f, 4.7f), (new Vector3( -921, -741.5f, 0 ), 0f, 5.3f, 3.7f) } ) Feet( p, a, hx, hy, root, "budleja rock_scatter_pile_01 rock_scatter_pile_05 tallgrass_b", 2.4f );
// ---- Settle: the last step of this script. From every sign, wall piece, ceiling lamp and standing piece it traces to the surface that carries it and sets it there,
// 1 to 2 cm in front of a wall, tight under a ceiling, on the ground. Moves are small; what finds nothing to hold on to is listed in the result. Same block in every script of this half.
List<string> Settle( GameObject under, bool dry = false, string leave = "" )
{
	var said = new List<string>(); var skipIds = leave.Split( '|', StringSplitOptions.RemoveEmptyEntries ).ToHashSet(); var lampsHere = under.GetComponentsInChildren<PointLight>( true ).ToArray(); int nText = 0, nWall = 0, nCeil = 0, nFoot = 0;
	string At( Vector3 v ) => $"{v.x / U:0.00},{v.y / U:0.00},{v.z / U:0.00}";
	SceneTraceResult Ray( Vector3 a, Vector3 b, GameObject self ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( self ).UseRenderMeshes( true ).Run();
	const string wallIds = " extinguisher_wall fire_extinguisher hand_dryer consumer_unit fire_exit_light electrical_meter electrical_industrial_panel_1 electrical_industrial_panel_2 clock_01 clock_facade trap_jaw rope_hank board_tools_shadow light_wall_swan light_wall_lantern light_wall_half light_wall_globe light_wall_picture light_wall_ship lantern_box lantern_barn lantern_cylinder whiteboard_wall whiteboard_blank board_cork board_cork_wide aircon_unit_large_wall ";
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
return new { settled, tufts, faceTotal, lampCount, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
