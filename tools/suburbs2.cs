// Alder Court: six more enterable homes (two townhouses, a large house with a pool, bungalow, mid-century, gambrel) and a pocket park.
// The helper section is the one from suburbs.cs; only the root name and the lamp rule differ.
// Each house is drawn in its own frame (x along the street, y into the plot, z = 0 at pad level) and moved into place by Close().
const string WD = "materials/sbox/trimsheets/plastic/plastic_trim_clean_blend.vmat", FW = "materials/sbox/trimsheets/wood/plywood_trim_painted.vmat", PK = "materials/sbox/trimsheets/wood/wood_trim_painted.vmat", PL = "plasterbark", LIT = "materials/sbox/fx/light_100.vmat", OAK = "materials/sbox/floor/wooden_flooring_c.vmat", DARKWD = "materials/sbox/trimsheets/wood/wood_trim_polished.vmat",
	TL = "floortilec", ROOF = "roof_tile_a", FLATROOF = "materials/sbox/roof/roof_bitumen_panels.vmat", BRICK_A = "wall_brick_d", BRICK_B = "wall_brick_new", CC = "materials/sbox/ceiling/ceiling_plaster_01.vmat", SLAB = "concrete_aggregate", GRASS = "floor_grass_a",
	DIRT = "floor_dirt_a", GRAV = "floor_gravel_a", ASPH = "floor_asphalt_b", GL = "materials/sbox/glass/glass_a.vmat", GALV = "metal_trim_galvanized", PAVE = "floor_concrete_a";
const string HM = "models/sbox/home/", BT = "models/sbox/bathroom/", ST = "models/sbox/street/", OFF = "models/sbox/office/";
const string SOFA1 = HM + "sofa/sofa.vmdl", SOFA2 = HM + "upholstered_sofa/upholstered_sofa.vmdl", ARMCH = HM + "upholstered_armchair/upholstered_armchair.vmdl", CHAIR = HM + "wooden_chair/wooden_chair_a.vmdl", TABLE = HM + "wooden_table_02/wooden_table_02.vmdl", LOWT = HM + "wooden_table_03/wooden_table_03.vmdl",
	PIC1 = HM + "picture_frame_01/picture_frame_01.vmdl", PIC2 = HM + "picture_frame_02/picture_frame_02.vmdl", PIC3 = HM + "picture_frame_03/picture_frame_03.vmdl", PCHAIR = HM + "plastic_chair/plastic_chair.vmdl", WC = BT + "toilet_a/toilet_a.vmdl", SINK = BT + "sink/sink_01.vmdl", RAIL = BT + "bathroomprops/towel_rail/towel_rail.vmdl",
	DLAMP = OFF + "desk_lamp/desk_lamp.vmdl", OCHAIR = OFF + "office_chair/office_chair.vmdl", WBIN = ST + "wheelie_bin/wheelie_bin.vmdl", MIXER = "models/sbox/construction/cement_mixer/cement_mixer.vmdl", PALLET = "models/sbox/warehouse/wooden_pallet/pallet.vmdl", CONE = ST + "traffic_cone/traffic_cone.vmdl", DEAD = ST + "street_signs/sign_dead_end.vmdl", CARTON = "models/sbox/warehouse/cardboard_carton_01/cardboard_carton_01.vmdl";
await Mats( LIT, WD, FW, PK, PL, OAK, DARKWD, TL, ROOF, FLATROOF, BRICK_A, BRICK_B, CC, SLAB, GRASS, DIRT, GRAV, ASPH, GL, GALV, PAVE );
await Models( string.Join( " ", SOFA1, SOFA2, ARMCH, CHAIR, TABLE, LOWT, PIC1, PIC2, PIC3, PCHAIR, WC, SINK, RAIL, DLAMP, OCHAIR, WBIN, MIXER, PALLET, CONE, DEAD, CARTON ) );
await Models( "beech_hedge_40x32 weed_tree_small weed_tree_large wooden_door_01a wooden_door_01b wooden_door_01c wooden_door_01d wooden_door_01e wardrobe01 fridge old_cooker washingmachine microwave toaster cabinet_a3 modern_shelving_a6 modern_shelving_wall_b1 aircon electricalmeter consumerunit pendant_light sconce_wall_light switch double_socket_back_wall_socket satellite_dish2 bench_table_01 bench_plastic constructionzonesign beech_hedge_40x128 beech_bush_regular_small beech_bush_small beech_shrub_wide_small summer_flowers_01 summer_flowers_02 summer_flowers_03 grass_clump_a grass_clump_b tallgrass_c oak_tree_3 street_lamp_short telegraph_pole fence_panel_large fencing_feet plywood_stack pipe_stack bulkbaga2 brick_group_01 vista_car vista_pickup toolchest books_x largesaucepan fryingpan chopping_board_01 storage_box_01 step_ladder_02 paint_can book_01 rake01".Replace( "books_x ", "" ) );
repeat[ROOF] = 1.9f; repeat[FLATROOF] = 2.4f; repeat[BRICK_A] = 2.5f; repeat[BRICK_B] = 2.5f; repeat[CC] = 2.6f; repeat[TL] = 1.7f; repeat[GRASS] = 3.6f; repeat[SLAB] = 2.2f; repeat[PL] = 1.1f; repeat[GALV] = 1.5f; repeat[OAK] = 2.6f; repeat[ASPH] = 4; repeat[PAVE] = 3;
var root = Root( "Alder Court" ); var rnd = new Random( 23 ); float R( float a, float b ) => a + (float)rnd.NextDouble() * (b - a);

// ---- buckets: faces sharing a tint and collision setting become one mesh
var styles = new Dictionary<string, (Color tint, bool solid, float smooth, bool shadows)>(); var buckets = new Dictionary<string, List<(string m, Vector3[] p, Vector2[] uv)>>();
void Style( string k, float r, float g, float b, bool solid = true, float smooth = 0, bool shadows = true ) => styles[k] = (new Color( r, g, b ), solid, smooth, shadows);
void In( string k, Action build ) { int i = faces.Count; build(); if ( !buckets.TryGetValue( k, out var l ) ) buckets[k] = l = new(); l.AddRange( faces.GetRange( i, faces.Count - i ).Select( f => k == "walk" && f.m == SLAB ? (CC, f.p, f.uv) : f ) ); faces.RemoveRange( i, faces.Count - i ); }
var ops = new List<(string kind, bool ax, float c0, float c1, float s0, float s1, float z0, float z1, int units, int hinge, string leaf, string drape, float swing, Color? paint)>();
int fitFrom = 0; Vector3 org = default; float yaw = 0; GameObject home = root;
Vector3 T( Vector3 v ) { float a = yaw * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); return org + new Vector3( v.x * c - v.y * s, v.x * s + v.y * c, v.z ); }
void Open( string name, Vector3 at, float turn ) { org = at; yaw = turn; ops.Clear(); fitFrom = 0; home = new GameObject( true, name ); home.Parent = root; home.Tags.Add( "world" ); }
void Close()
{
	foreach ( var (k, l) in buckets.Where( b => b.Value.Count > 0 ).ToArray() )
	{
		cancellationToken.ThrowIfCancellationRequested(); var s = styles[k];
		for ( int i = 0; i < l.Count; i += 4500 ) { foreach ( var f in l.Skip( i ).Take( 4500 ) ) faces.Add( (f.m, f.p.Select( T ).ToArray(), f.uv) ); Flush( k, home, s.solid, s.smooth, s.tint, s.shadows ); }
	}
	buckets.Clear();
}
// ---- furniture and fittings from the Ironvale kit (docs/KIT_GUIDE.md). Every house has its own taste; P() takes the old names and places the piece of that taste.
var taste = new Dictionary<string, string>();
void Taste( string s ) { taste.Clear(); foreach ( var q in s.Split( ';', StringSplitOptions.RemoveEmptyEntries ) ) { int i = q.IndexOf( '=' ); taste[q[..i].Trim()] = q[(i + 1)..].Trim(); } }
float Dir( bool ax, int n ) => ax ? 90 * n : n > 0 ? 0 : 180;
// turn 0 looks along +x, as with the engine pieces; fwd and side shift the piece along and across its own direction
GameObject K( string any, float x, float y, float z, float turn, float fwd = 0, float side = 0, bool solid = true ) { float a = (turn + yaw) * MathF.PI / 180, c = MathF.Cos( a ), s = MathF.Sin( a ); var at = T( new Vector3( x, y, z ) ) + new Vector3( c * fwd - s * side, s * fwd + c * side, 0 ); var g = KitAny( any, at, turn + yaw + 90, home, 30, solid ); if ( any.StartsWith( "pot_" ) || any.StartsWith( "planter_" ) ) { bool trough = any.StartsWith( "planter_trough" ), bowl = any.StartsWith( "planter_bowl" ); float top = any.StartsWith( "pot_round" ) ? .33f : any.StartsWith( "pot_tall" ) ? .70f : any.StartsWith( "pot_belly" ) ? .55f : any.StartsWith( "planter_square" ) ? .61f : bowl ? .49f : .39f; for ( int i = 0; i < (trough || bowl ? 3 : 1); i++ ) { float off = (i - 1) * .36f; var o = trough ? g.WorldRotation.Forward * off : bowl ? Rotation.FromYaw( i * 120 ).Forward * .27f : Vector3.Zero; var f = Put( new[] { "summer_flowers_01", "summer_flowers_02", "summer_flowers_03" }[Math.Abs( (int)(at.x * 7 + at.y * 3) + i ) % 3], at + Vector3.Up * top + o, i * 80 + at.x * 31 % 360, home, 1, null, false ); var fs = f.Components.Get<ModelRenderer>().Model.Bounds.Size / U; f.WorldScale = (bowl ? .55f : trough ? .42f : .5f) / MathF.Max( fs.x, fs.y ); } } return g; }
GameObject Stretch( GameObject g, float x, float y, float z ) { g.WorldScale = new Vector3( x, y, z ); return g; }
GameObject Kit( string id, float x, float y, float z, float turn, float scale )
{
	if ( id == SOFA1 || id == SOFA2 ) return K( taste["sofa"], x, y, z, turn, .04f );
	if ( id == ARMCH ) return K( taste["arm"], x, y, z, turn );
	if ( id == CHAIR ) return K( taste["chair"], x, y, z, turn + R( -7, 7 ) );
	if ( id == OCHAIR ) return K( taste["dchair"], x, y, z, turn );
	if ( id == TABLE ) return K( taste["table"], x, y, z, turn );
	if ( id == LOWT ) return K( taste["low"], x, y, z, turn );
	if ( id == PIC1 || id == PIC2 ) return K( taste["pic"], x, y, z - 1.6f, turn, 0, 0, false );
	if ( id == WC ) return K( taste["wc"], x, y, z, turn, -.52f );
	if ( id == SINK ) return K( taste["wash"], x, y, z, turn );
	if ( id == DLAMP ) return K( taste["dlamp"], x, y, z, turn, 0, 0, false );
	if ( id == PCHAIR ) return K( taste.GetValueOrDefault( "gchair", "chair_bistro chair_bistro:white chair_adirondack chair_adirondack:turq" ), x, y, z, turn );
	return id switch
	{
		"wardrobe01" => K( taste["ward"], x, y, z, turn, -.07f ),
		"fridge" => K( taste["fridge"], x, y, z, turn ),
		"old_cooker" => K( taste["cooker"], x, y, z, turn, -.07f ),
		"cabinet_a3" => K( taste["chest"], x, y, z, turn, .06f ),
		"modern_shelving_a6" => K( taste["shelf"], x, y, z, turn, .18f, .925f ),
		"bench_plastic" => K( taste["bench"], x, y, z, turn, .1f ),
		"sconce_wall_light" => K( taste["porch"], x, y, z, turn, 0, 0, false ),
		"bench_table_01" => K( "picnic_long picnic_round picnic_long:grey", x, y, z, turn - 90 ),
		"wheelbarrow" => K( "wheelbarrow_garden wheelbarrow_garden:rust wheelbarrow_garden:steel", x, y, z, turn ),
		_ => null
	};
}
void Hang( float x, float y, float low, float ceil ) => HangAny( taste["pend"], T( new Vector3( x, y, ceil ) ), ceil - low, home, yaw, 30 );
void Curtain( bool ax, float c, int n, float a, float b, float z0, float z1 ) { float lo = MathF.Min( z0 - .12f, z1 - 1.3f ), h = z1 + .14f - lo; bool full = h > 1.95f; var q = Wp( ax, c, n, (a + b) / 2, .017f, lo ); Stretch( K( full ? taste["curtl"] : taste["curt"], q.x, q.y, q.z, Dir( ax, n ), 0, 0, false ), (b - a + .5f) / (full ? 2.08f : 2.04f), 1, h / (full ? 2.42f : 1.62f) ); }
void RugAt( float x0, float x1, float y0, float y1, float z ) { bool ax = x1 - x0 >= y1 - y0; float l = MathF.Max( x1 - x0, y1 - y0 ), w = MathF.Min( x1 - x0, y1 - y0 ); var g = K( taste["rug"], (x0 + x1) / 2, (y0 + y1) / 2, z, ax ? -90 : 0, 0, 0, false ); var s = g.Components.Get<ModelRenderer>().Model.Bounds.Size / U; Stretch( g, Math.Clamp( l / s.x, .8f, 1.25f ), Math.Clamp( (s.x == s.y ? l : w) / s.y, .8f, 1.25f ), 1 ); }
GameObject P( string id, float x, float y, float z, float turn, float scale = 1, bool solid = true, Color? tint = null, Rotation? rot = null ) => Kit( id, x, y, z, turn, scale ) ?? Put( id, T( new Vector3( x, y, id.StartsWith( "vista_" ) ? z - .039f : z ) ), turn + yaw, home, scale, rot is Rotation q ? Rotation.FromYaw( yaw ) * q : null, solid, tint );
void Light( float x, float y, float z, float metres, float power = 1 ) { }   // fittings only here; real lamps come from Glow

int doorCount = 0; string trim = "white"; Style( "white", 1, 1, 1 ); Style( "cream", .93f, .88f, .76f ); Style( "blue", .56f, .66f, .74f ); Style( "sage", .62f, .69f, .55f ); Style( "navy", .13f, .17f, .24f ); Style( "red", .42f, .11f, .09f ); Style( "natural", 1, 1, 1 ); Style( "lamp", 1, 1, 1, false, 0, false ); Style( "handle", .8f, .82f, .84f, false ); Style( "lip", .16f, .17f, .19f, false );
Style( "roofA", .95f, .82f, .72f ); Style( "roofB", .62f, .64f, .7f ); Style( "roofC", 1f, .72f, .55f ); Style( "glass", 1, 1, 1, true, 0, false ); Style( "ceiling", 1, 1, .98f );
Style( "wWarm", .98f, .93f, .82f ); Style( "wGrey", .84f, .87f, .9f ); Style( "wGreen", .78f, .86f, .75f ); Style( "wWhite", 1, 1, .97f ); Style( "wBlue", .68f, .8f, .92f ); Style( "wTerra", .93f, .76f, .62f );
Style( "carpet", .66f, .6f, .52f ); Style( "carpetB", .5f, .56f, .62f ); Style( "steel", .8f, .82f, .84f ); Style( "black", .06f, .06f, .07f ); Style( "cabA", .86f, .88f, .84f ); Style( "cabB", .3f, .4f, .44f ); Style( "top", .42f, .4f, .4f ); Style( "topB", .95f, .94f, .92f );
Style( "softW", 1, 1, 1, true, 70 ); Style( "softB", .3f, .42f, .58f, true, 70 ); Style( "softR", .62f, .27f, .2f, true, 70 ); Style( "softG", .42f, .52f, .38f, true, 70 ); Style( "curtA", .72f, .63f, .48f, false, 50 ); Style( "curtB", .4f, .5f, .58f, false, 50 ); Style( "rug", .5f, .2f, .16f ); Style( "rugB", .3f, .36f, .42f );
Style( "lawn", .82f, .98f, .55f ); Style( "fence", .82f, .72f, .62f ); Style( "tyre", .1f, .1f, .1f, false ); Style( "mail", .18f, .2f, .22f, true, 45 ); Style( "wire", .05f, .05f, .05f, false, 0, false ); Style( "mulch", .62f, .45f, .35f ); Style( "drive", 1.0f, .97f, .92f ); Style( "walk", .93f, .91f, .86f ); Style( "kerb", .7f, .68f, .64f ); Style( "sign", 1, 1, 1 );

// ---- drawing helpers
void Cap( string m, Vector3 a, Vector3 b, float w, float h )
{   // square bar with closed ends
	Bar( m, a, b, w, h ); var f = (b - a).Normal; var r = Vector3.Cross( f, MathF.Abs( f.z ) > .95f ? Vector3.Forward : Vector3.Up ).Normal; var u = Vector3.Cross( r, f ).Normal; r *= w / 2; u *= h / 2;
	Quad( m, a - r - u, a + r - u, a + r + u, a - r + u ); Quad( m, b - r + u, b + r + u, b + r - u, b - r - u );
}
void WUv( int from ) { for ( int i = from; i < faces.Count; i++ ) { var (m, p, _) = faces[i]; var a = p[1] - p[0]; var b = p[^1] - p[0]; if ( b.Length > a.Length ) (a, b) = (b, a); a = a.Normal; b = b.Normal; float o = R( 0, 3 ), v = R( .13f, .3f ); faces[i] = (m, p, p.Select( q => new Vector2( (Vector3.Dot( q - p[0], a ) + o) / 3.2512f, Math.Min( .5f, v + MathF.Abs( Vector3.Dot( q - p[0], b ) ) / 3.2512f ) ) ).ToArray()); } }
void Bx( string m, float x0, float x1, float y0, float y1, float z0, float z1 ) { int i = faces.Count; Box( m, new Vector3( MathF.Min( x0, x1 ), MathF.Min( y0, y1 ), z0 ), new Vector3( MathF.Max( x0, x1 ), MathF.Max( y0, y1 ), z1 ) ); if ( m is WD or DARKWD or FW ) WUv( i ); }
// Box against a wall plane: s runs along the wall, d out of it. ax = wall runs along x, c = plane coordinate, n = direction of d.
void Wb( string m, bool ax, float c, int n, float s0, float s1, float d0, float d1, float z0, float z1 ) { if ( ax ) Bx( m, s0, s1, c + n * d0, c + n * d1, z0, z1 ); else Bx( m, c + n * d0, c + n * d1, s0, s1, z0, z1 ); }
Vector3 Wp( bool ax, float c, int n, float s, float d, float z ) => ax ? new Vector3( s, c + n * d, z ) : new Vector3( c + n * d, s, z );
// Upholstery: box with softened top and vertical edges, smoothed.
void Soft( float x0, float x1, float y0, float y1, float z0, float z1, float r )
{
	Vector2[] Ring( float i ) { float a = x0 + i, b = x1 - i, c = y0 + i, d = y1 - i, k = r * .7f; return new Vector2[] { new( a + k, c ), new( b - k, c ), new( b, c + k ), new( b, d - k ), new( b - k, d ), new( a + k, d ), new( a, d - k ), new( a, c + k ) }; }
	var lv = new[] { (Ring( r * .3f ), z0), (Ring( 0 ), z0 + r * .5f), (Ring( 0 ), z1 - r), (Ring( r * .3f ), z1 - r * .3f), (Ring( r ), z1) };
	for ( int l = 0; l + 1 < lv.Length; l++ ) for ( int i = 0; i < 8; i++ ) { int j = (i + 1) % 8; var (a, za) = lv[l]; var (b, zb) = lv[l + 1]; Quad( PL, new Vector3( a[i], za ), new Vector3( a[j], za ), new Vector3( b[j], zb ), new Vector3( b[i], zb ) ); }
	Face( PL, lv[^1].Item1.Select( q => new Vector3( q, z1 ) ).ToArray() );
}

// ---- openings and walls
void Hole( string kind, bool ax, float c0, float c1, float s0, float s1, float z0, float z1, int units = 1, int hinge = 0, string leaf = "wooden_door_01c", string drape = null, float swing = 88, Color? paint = null ) => ops.Add( (kind, ax, c0, c1, s0, s1, z0, z1 + (kind is "D" or "F" or "O" or "S" ? .03f : 0), units, hinge, leaf, drape, swing, paint) );
// One wall surface with its openings cut out. n = direction the surface faces. tri = gable (left, right, base, rise).
void Skin( string bucket, string m, string mode, bool ax, float c, int n, float s0, float s1, float z0, float z1, (float a, float b, float z, float rise)? tri = null )
{
	var cut = ops.Where( o => o.ax == ax && c >= MathF.Min( o.c0, o.c1 ) - .03f && c <= MathF.Max( o.c0, o.c1 ) + .03f && o.s1 > s0 && o.s0 < s1 ).OrderBy( o => o.s0 ).ToArray();
	float Lo( float z ) => tri is { } t ? MathF.Max( s0, t.a + (t.b - t.a) / 2 * Math.Clamp( (z - t.z) / t.rise, 0, 1 ) ) : s0; float Hi( float z ) => tri is { } t ? MathF.Min( s1, t.b - (t.b - t.a) / 2 * Math.Clamp( (z - t.z) / t.rise, 0, 1 ) ) : s1;
	float Top( float s ) => tri is { } t ? MathF.Min( z1, t.z + t.rise * (1 - MathF.Abs( s - (t.a + t.b) / 2 ) / ((t.b - t.a) / 2)) ) : z1;
	const float H = .165f; bool lap = mode == "lap"; var zs = new List<float> { z0, z1 }; foreach ( var o in cut ) { zs.Add( o.z0 ); zs.Add( o.z1 ); }
	if ( lap ) for ( float z = z0 + H; z < z1 - .02f; z += H ) zs.Add( z );
	var zz = zs.Where( z => z >= z0 - .001f && z <= z1 + .001f ).OrderBy( z => z ).ToList(); for ( int i = zz.Count - 1; i > 0; i-- ) if ( zz[i] - zz[i - 1] < .002f ) zz.RemoveAt( i );
	bool fwd = ax == n < 0;
	void Put4( Vector3 a, Vector3 b, Vector3 d, Vector3 e, Vector2[] uv ) { var p = new List<Vector3> { a, b, d, e }; var u = uv?.ToList(); if ( (d - e).Length < .004f ) { p.RemoveAt( 3 ); u?.RemoveAt( 3 ); } if ( !fwd ) { p.Reverse(); u?.Reverse(); } Face( m, p.ToArray(), u?.ToArray() ); }
	if ( lap ) { var sh = styles[bucket]; styles[bucket + "~"] = (new Color( sh.tint.r * .5f, sh.tint.g * .5f, sh.tint.b * .52f ), false, 0, false); } if ( lap ) Skin( "lip", PL, "flat", ax, c - n * .008f, n, s0, s1, z0, z1, tri );
	In( bucket, () =>
	{
		for ( int i = 0; i + 1 < zz.Count; i++ )
		{
			float a = zz[i], b = zz[i + 1]; int row = (int)MathF.Floor( (a - z0 + .001f) / H ); float zc = z0 + row * H; bool butt = lap && a - zc < .003f; float Off( float z ) => lap ? .022f - .016f * Math.Clamp( (z - zc) / H, 0, 1 ) : 0; float jitter = (row * 7 % 11) * .37f, band = .14f + row * 5 % 7 * .045f;
			float la = Lo( a ), lb = Lo( b );
			void Piece( float ra, float rb )
			{
				if ( ra - la < .003f ) return;
				Vector2 Uv( float s, float z ) => new( (s + jitter) / 3.2512f, band + (zc + H - z) / 3.2512f );
				float low = butt && i > 0 ? a - .008f : a; Put4( Wp( ax, c, n, la, Off( a ), low ), Wp( ax, c, n, ra, Off( a ), low ), Wp( ax, c, n, rb, Off( b ), b ), Wp( ax, c, n, lb, Off( b ), b ), lap ? new[] { Uv( la, a ), Uv( ra, a ), Uv( rb, b ), Uv( lb, b ) } : null );
				if ( butt && i > 0 ) In( bucket + "~", () => Put4( Wp( ax, c, n, la, .0232f, low ), Wp( ax, c, n, ra, .0232f, low ), Wp( ax, c, n, ra, .0225f, low + .011f ), Wp( ax, c, n, la, .0225f, low + .011f ), null ) );
			}
			foreach ( var o in cut ) if ( o.z0 <= a + .003f && o.z1 >= b - .003f ) { Piece( MathF.Min( o.s0, Hi( a ) ), MathF.Min( o.s0, Hi( b ) ) ); la = MathF.Max( la, o.s1 ); lb = MathF.Max( lb, o.s1 ); }
			Piece( Hi( a ), Hi( b ) );
		}
		if ( mode == "batten" ) for ( float s = s0 + .2f; s < s1 - .05f; s += .4f )
		{
			float z = z0, end = Top( s ) - .02f; foreach ( var o in cut.Where( o => s > o.s0 - .12f && s < o.s1 + .12f ).OrderBy( o => o.z0 ) ) { if ( o.z0 - .05f > z + .05f ) Wb( WD, ax, c, n, s - .025f, s + .025f, 0, .02f, z, MathF.Min( end, o.z0 - .05f ) ); z = o.z1 + .12f; }
			if ( end > z + .05f ) Wb( WD, ax, c, n, s - .025f, s + .025f, 0, .02f, z, end );
		}
	} );
}
// Frames, sashes, glass, trim and leaves for every opening.
void Fit( bool brick, float inset = 0 )
{
	foreach ( var o in ops.Skip( fitFrom ).ToArray() )
	{
		if ( o.kind == "X" ) continue;
		float D = MathF.Abs( o.c1 - o.c0 ); int n = o.c1 > o.c0 ? 1 : -1; float a = o.s0, b = o.s1, z0 = o.z0, z1 = o.z1; bool ext = o.kind is "W" or "F" or "S" or "G" or "H";
		void B( string m, float s0, float s1, float d0, float d1, float y0, float y1 ) => Wb( m, o.ax, o.c0, n, s0, s1, d0, d1, y0, y1 );
		void Glass( float s0, float s1, float d, float y0, float y1 ) { int i = faces.Count; B( GL, s0, s1, d, d + .008f, y0, y1 ); for ( ; i < faces.Count; i++ ) faces[i] = (faces[i].m, faces[i].p, new Vector2[] { new( .3f, .3f ), new( .7f, .3f ), new( .7f, .7f ), new( .3f, .7f ) }); }
		void Sash( float s0, float s1, float d, float y0, float y1, float w = .045f, int grid = 0 )
		{
			In( trim, () => { B( WD, s0, s0 + w, d, d + .035f, y0, y1 ); B( WD, s1 - w, s1, d, d + .035f, y0, y1 ); B( WD, s0 + w, s1 - w, d, d + .035f, y0, y0 + w * 1.3f ); B( WD, s0 + w, s1 - w, d, d + .035f, y1 - w, y1 );
				for ( int g = 1; g < grid; g++ ) { float s = s0 + (s1 - s0) * g / grid; B( WD, s - .009f, s + .009f, d + .006f, d + .03f, y0 + w, y1 - w ); } if ( grid > 0 ) B( WD, s0 + w, s1 - w, d + .006f, d + .03f, (y0 + y1) / 2 - .009f, (y0 + y1) / 2 + .009f ); } );
			In( "glass", () => Glass( s0 + w, s1 - w, d + .014f, y0 + w, y1 - w ) );
		}
		In( trim, () =>
		{   // lining, then casing on each face
			B( WD, a, a + .02f, -.002f, D + .002f, z0, z1 ); B( WD, b - .02f, b, -.002f, D + .002f, z0, z1 ); B( WD, a, b, -.002f, D + .002f, z1 - .02f, z1 );
			if ( o.kind == "W" ) { B( WD, a, b, .02f, D + .045f, z0 - .005f, z0 + .02f ); B( WD, a - .1f, b + .1f, D, D + .045f, z0 - .02f, z0 + .02f ); B( WD, a - .07f, b + .07f, D, D + .015f, z0 - .1f, z0 - .02f ); }
			float foot = o.kind == "W" ? z0 : z0; float cw = .075f;
			if ( o.kind is not "G" and not "H" ) { B( WD, a - cw, a + .006f, D - .002f, D + .016f, foot, z1 + cw ); B( WD, b - .006f, b + cw, D - .002f, D + .016f, foot, z1 + cw ); B( WD, a, b, D - .002f, D + .016f, z1 - .006f, z1 + cw ); }
			if ( ext )
			{
				float w = brick ? .055f : .1f, pr = brick ? -.02f : -.036f; B( WD, a - w, a, pr, .02f, foot - (o.kind == "W" ? .0f : .1f), z1 + w ); B( WD, b, b + w, pr, .02f, foot - (o.kind == "W" ? .0f : .1f), z1 + w ); B( WD, a, b, pr, .02f, z1, z1 + w );
				if ( !brick ) B( WD, a - w - .03f, b + w + .03f, -.06f, 0, z1 + w, z1 + w + .03f );
			}
			else { B( WD, a - cw, a + .006f, -.016f, .002f, foot, z1 + cw ); B( WD, b - .006f, b + cw, -.016f, .002f, foot, z1 + cw ); B( WD, a, b, -.016f, .002f, z1 - .006f, z1 + cw ); }
		} );
		if ( o.kind == "W" )
		{
			if ( brick ) In( "kerb", () => B( CC, a - .08f, b + .08f, -.055f, .06f, z0 - .09f, z0 ) ); else In( trim, () => B( WD, a - .13f, b + .13f, -.075f, .04f, z0 - .05f, z0 ) );
			if ( brick ) In( "steel", () => B( CC, a - .12f, b + .12f, -.012f, .02f, z1 + .055f, z1 + .2f ) );
			float w = (b - a - .04f) / o.units, y0 = z0 + .02f, y1 = z1 - .02f, mid = (y0 + y1) / 2;
			for ( int u = 0; u < o.units; u++ )
			{
				float s0 = a + .02f + u * w, s1 = s0 + w; if ( u > 0 ) In( trim, () => B( WD, s0 - .03f, s0 + .03f, .03f, .13f, y0, y1 ) );
				if ( o.leaf == "fixed" || y1 - y0 < .8f ) Sash( s0, s1, .07f, y0, y1 ); else { Sash( s0, s1, .055f, mid - .02f, y1, .045f, o.leaf == "grid" ? 3 : 0 ); Sash( s0, s1, .092f, y0, mid + .025f, .045f, o.leaf == "grid" ? 3 : 0 ); }
			}
			if ( o.drape is not null ) Curtain( o.ax, o.c0 + n * D, n, a, b, z0, z1 );
		}
		if ( o.kind is "D" or "F" or "O" or "S" ) In( "natural", () => B( o.kind is "F" or "S" ? CC : OAK, a, b, 0, D, z0 - .05f, z0 ) );
		if ( o.kind is "D" or "F" )
		{   // leaf hung on its jamb, standing open into the c1 side unless swing is 0
			// (using it swings it shut); the handle rides on the leaf
			float hs = o.swing == 0 ? (o.hinge == 0 ? a + .025f : b - .025f) : o.hinge == 0 ? a - .035f : b + .035f, dir = o.hinge == 0 ? 1 : -1, wide = o.swing == 0 ? b - a - .05f : b - a + .01f; float d = o.swing == 0 ? D - .03f : D + .042f;
			Vector3 Along( float deg ) => Wp( o.ax, 0, n, dir * MathF.Cos( deg * MathF.PI / 180 ), MathF.Sin( deg * MathF.PI / 180 ), 0 ); float Turn( float deg ) { var q = Along( deg ); return MathF.Atan2( q.y, q.x ) * 180 / MathF.PI + 90; }
			var u = Along( o.swing ); var at = Wp( o.ax, o.c0, n, hs, d, z0 + .014f ); var g = P( o.leaf, at.x, at.y, at.z, Turn( o.swing ), 1, true, o.kind == "F" ? o.paint : null ); g.WorldScale = new Vector3( 1, wide / 1.2f, (z1 - z0 - .045f) / 2.743f );
			foreach ( var c in g.Components.GetAll<ModelCollider>() ) c.Static = false; float rest = o.swing == 0 ? Turn( 95 ) - Turn( 0 ) : Turn( 0 ) - Turn( o.swing ); while ( rest > 180 ) rest -= 360; while ( rest < -180 ) rest += 360; var hinge = g.Components.Create<Sandbox.Mapping.Door>(); hinge.TargetAngle = rest; hinge.OpenAwayFromPlayer = false; hinge.AutoClose = false; doorCount++;
			var k = at + u * (wide - .08f) + Vector3.Up * .98f; var side = new Vector3( -u.y, u.x, 0 ); Cap( GALV, k - side * .075f, k + side * .075f, .02f, .02f ); foreach ( int q in new[] { -1, 1 } ) Cap( GALV, k + side * .072f * q, k + side * .072f * q - u * .11f, .018f, .022f );
			for ( int f = 0; f < faces.Count; f++ ) faces[f] = (faces[f].m, faces[f].p.Select( T ).ToArray(), faces[f].uv); var knob = Flush( "handle", g, false, 0, styles["handle"].tint ).GameObject; knob.WorldRotation = Rotation.Identity; knob.WorldScale = 1;
		}
		if ( o.kind == "S" ) { float m = (a + b) / 2; In( "steel", () => B( GALV, a, b, .03f, .15f, z0 + .012f, z0 + .03f ) ); Sash( a + .02f, m + .03f, .05f, z0 + .03f, z1 - .02f, .06f ); Sash( a + .1f, m + .1f, .1f, z0 + .03f, z1 - .02f, .06f ); }
		if ( o.kind == "G" )
		{   // closed sectional door: five panels with raised fields, the top one glazed
			float h = (z1 - z0 - .02f) / 4; int cols = Math.Max( 2, (int)MathF.Round( (b - a) / 1.2f ) ); float w = (b - a - .04f) / cols;
			for ( int r = 0; r < 4; r++ ) { float y = z0 + r * h; In( trim, () => B( WD, a + .02f, b - .02f, .1f, .14f, y + .004f, y + h - .004f ) );
				for ( int c = 0; c < cols; c++ ) { float s = a + .02f + c * w; if ( r < 3 ) In( trim, () => { B( WD, s + .09f, s + w - .09f, .088f, .1f, y + .08f, y + h - .08f ); B( WD, s + .13f, s + w - .13f, .08f, .088f, y + .12f, y + h - .12f ); } ); else { In( trim, () => { B( WD, s + .09f, s + w - .09f, .082f, .1f, y + .07f, y + .1f ); B( WD, s + .09f, s + w - .09f, .082f, .1f, y + h - .1f, y + h - .07f ); B( WD, s + .09f, s + .12f, .082f, .1f, y + .1f, y + h - .1f ); B( WD, s + w - .12f, s + w - .09f, .082f, .1f, y + .1f, y + h - .1f ); } ); In( "black", () => B( GL, s + .12f, s + w - .12f, .09f, .1f, y + .1f, y + h - .1f ) ); } } }
			In( "black", () => { B( PL, a + .02f, b - .02f, .1f, .15f, z0 - .01f, z0 + .006f ); B( PL, (a + b) / 2 - .09f, (a + b) / 2 + .09f, .05f, .08f, z0 + h * .5f, z0 + h * .5f + .02f ); } );
		}
		if ( o.kind == "H" )
		{   // raised door parked on its ceiling tracks
			float y = z1 + .16f, len = z1 - z0; In( trim, () => { for ( int r = 0; r < 4; r++ ) B( WD, a + .02f, b - .02f, D + .35f + r * len / 4, D + .34f + (r + 1) * len / 4, y, y + .04f ); } );
			In( "steel", () => { foreach ( float s in new[] { a - .03f, b + .03f } ) { B( GALV, s - .025f, s + .025f, D + .03f, D + .07f, z0, z1 ); B( GALV, s - .025f, s + .025f, D + .3f, D + .5f + len, y + .04f, y + .08f ); Cap( GALV, Wp( o.ax, o.c0, n, s, D + .05f, z1 ), Wp( o.ax, o.c0, n, s, D + .32f, y + .06f ), .05f, .04f ); } } );
		}
	}
	fitFrom = ops.Count;
}
// Inside faces of one room: walls with openings, skirting, floor and ceiling.
void Room( float x0, float y0, float x1, float y1, float z, float h, string wall, string floor, string ceil = "ceiling" )
{
	string wm = wall == "tile" ? TL : PL, wk = wall == "tile" ? "natural" : wall;
	foreach ( var (ax, c, n, s0, s1) in new[] { (true, y0, 1, x0, x1), (true, y1, -1, x0, x1), (false, x0, 1, y0, y1), (false, x1, -1, y0, y1) } )
	{
		Skin( wk, wm, "flat", ax, c, n, s0, s1, z, z + h ); float s = s0;
		void Skirt( float e ) { if ( e - s > .1f && floor != "conc" && wall != "tile" ) In( "white", () => { Wb( WD, ax, c, n, s, e, 0, .013f, z, z + .1f ); } ); }
		foreach ( var o in ops.Where( o => o.ax == ax && c >= MathF.Min( o.c0, o.c1 ) - .03f && c <= MathF.Max( o.c0, o.c1 ) + .03f && o.z0 < z + .1f && o.z1 > z + .2f && o.s1 > s0 && o.s0 < s1 ).OrderBy( o => o.s0 ) ) { Skirt( o.s0 - .075f ); s = o.s1 + (o.kind == "X" ? 0 : .075f); }
		Skirt( s1 );
	}
	if ( floor != null ) In( floor is "carpet" or "carpetB" ? floor : "natural", () => Quad( floor == "tile" ? TL : floor == "conc" ? CC : floor == "oak" ? OAK : PL, new( x0, y0, z ), new( x1, y0, z ), new( x1, y1, z ), new( x0, y1, z ) ) );
	if ( ceil != null ) In( ceil, () => Quad( PL, new( x0, y1, z + h ), new( x1, y1, z + h ), new( x1, y0, z + h ), new( x0, y0, z + h ) ) );
}
void Bulb( float x, float y, float z, float metres = 5.5f, float power = 1.1f ) { KitAny( taste["flat"], T( new Vector3( x, y, z ) ), yaw, home, 30, false ); Light( x, y, z - .35f, metres, power ); }

// ---- roofs
void Slope( string bucket, string m, float px, float py, float ux, float uy, float z0, float pitch, params float[] xy )
{
	var up = new Vector2( ux, uy ); float k = MathF.Sqrt( 1 + pitch * pitch ), r = repeat.GetValueOrDefault( m, 3.25f ); var pts = Enumerable.Range( 0, xy.Length / 2 ).Select( i => new Vector2( xy[i * 2], xy[i * 2 + 1] ) ).ToArray();
	float area = 0; for ( int i = 0; i < pts.Length; i++ ) { var a = pts[i]; var b = pts[(i + 1) % pts.Length]; area += a.x * b.y - b.x * a.y; } if ( area < 0 ) Array.Reverse( pts );
	float Dist( Vector2 q ) => (q.x - px) * ux + (q.y - py) * uy; var top = pts.Select( q => new Vector3( q.x, q.y, z0 + pitch * Dist( q ) ) ).ToArray();
	In( bucket, () => Face( m, top, pts.Select( q => new Vector2( (q.x * uy - q.y * ux) / r, -Dist( q ) * k / r ) ).ToArray() ) );
	In( trim, () => Face( PL, top.Select( q => q - Vector3.Up * .17f ).Reverse().ToArray() ) );
}
// Fascia, soffit and gutter along one eave. c = wall plane, n = outward.
void Eave( bool ax, float c, int n, float s0, float s1, float ov, float ze, float soff0 = 99, float soff1 = 99, params float[] spouts )
{
	if ( soff0 == 99 ) soff0 = s0; if ( soff1 == 99 ) soff1 = s1; float ground = .1f;
	In( trim, () => { Wb( WD, ax, c, n, s0, s1, ov - .025f, ov, ze - .19f, ze - .004f ); Wb( PL, ax, c, n, soff0, soff1, 0, ov - .02f, ze - .19f, ze - .175f ); } );
	In( trim, () =>
	{
		var a = Wp( ax, c, n, s0, ov, ze - .125f ); var b = Wp( ax, c, n, s1, ov, ze - .125f ); var f = (b - a).Normal; var outward = Wp( ax, 0, n, 0, 1, 0 ); if ( Vector3.Dot( Vector3.Cross( f, Vector3.Up ), outward ) < 0 ) (a, b) = (b, a);
		Extrude( PL, new Vector2[] { new( 0, 0 ), new( .085f, 0 ), new( .1f, .05f ), new( .12f, .1f ), new( .111f, .1f ), new( .091f, .05f ), new( .078f, .009f ), new( .008f, .009f ), new( .008f, .1f ), new( 0, .1f ) }, a, b, Vector3.Up );
		foreach ( float s in new[] { s0, s1 } ) Wb( PL, ax, c, n, s - .004f, s + .004f, ov, ov + .1f, ze - .125f, ze - .03f );
		foreach ( float s in spouts ) { var t = Wp( ax, c, n, s, ov + .05f, ze - .12f ); var w = Wp( ax, c, n, s, .07f, ze - .42f ); Cap( PL, t, w, .07f, .06f ); var g = w.WithZ( ground + .16f ); Cap( PL, w + Vector3.Up * .03f, g, .07f, .06f ); Cap( PL, g, g + outward * .32f - Vector3.Up * .1f, .07f, .06f ); foreach ( float z in new[] { ground + .6f, (w.z + ground) / 2 + .2f, w.z - .25f } ) Wb( PL, ax, c, n, s - .06f, s + .06f, 0, .11f, z, z + .025f ); }
	} );
}
void Rake( Vector3 a, Vector3 b ) => In( trim, () => Cap( PL, a - Vector3.Up * .1f, b - Vector3.Up * .1f, .03f, .2f ) );
void Ridge( string bucket, Vector3 a, Vector3 b, float pitch ) => In( bucket, () => { float w = .14f, d = w * pitch; Extrude( ROOF, new Vector2[] { new( -w, -d ), new( 0, -.02f ), new( w, -d ), new( w, -d + .025f ), new( 0, .025f ), new( -w, -d + .025f ) }, a, b, Vector3.Up ); } );
void Corner( float x, float y, int nx, int ny, float z0, float z1 ) => In( trim, () => { Bx( WD, x + nx * .034f, x - nx * .09f, y + ny * .034f, y, z0, z1 ); Bx( WD, x + nx * .034f, x, y, y - ny * .09f, z0, z1 ); } );
void Chimney( string m, float x0, float x1, float y0, float y1, float z0, float z1 )
{
	In( "natural", () => { Bx( m, x0, x1, y0, y1, z0, z1 ); Bx( m, x0 - .05f, x1 + .05f, y0 - .05f, y1 + .05f, z1, z1 + .09f ); Bx( m, x0 - .09f, x1 + .09f, y0 - .09f, y1 + .09f, z1 + .09f, z1 + .18f ); Bx( CC, x0 - .06f, x1 + .06f, y0 - .06f, y1 + .06f, z1 + .18f, z1 + .24f ); } );
	In( "red", () => { foreach ( float t in new[] { .3f, .7f } ) { float x = x0 + (x1 - x0) * (x1 - x0 > y1 - y0 ? t : .5f), y = y0 + (y1 - y0) * (x1 - x0 > y1 - y0 ? .5f : t); Extrude( CC, Enumerable.Range( 0, 10 ).Select( i => new Vector2( MathF.Cos( i * .6283f ), MathF.Sin( i * .6283f ) ) * .11f ).ToArray(), new( x, y, z1 + .2f ), new( x, y, z1 + .6f ), Vector3.Forward ); Bx( PL, x - .09f, x + .09f, y - .09f, y + .09f, z1 + .5f, z1 + .58f ); } } );
}

// ---- fitted joinery and furniture
void Doors( string k, bool ax, float c, int n, float s0, float s1, float d, float z0, float z1, bool drawer = false )
{
	int q = Math.Max( 1, (int)MathF.Round( (s1 - s0) / .48f ) ); float w = (s1 - s0) / q;
	for ( int i = 0; i < q; i++ )
	{
		float a = s0 + i * w + .004f, b = a + w - .008f; var parts = drawer ? new[] { (z0, z1 - .17f), (z1 - .165f, z1) } : new[] { (z0, z1) };
		foreach ( var (y0, y1) in parts ) { In( k, () => { Wb( WD, ax, c, n, a, b, d, d + .012f, y0, y1 ); if ( y1 - y0 > .25f ) { Wb( WD, ax, c, n, a, a + .06f, d + .012f, d + .02f, y0, y1 ); Wb( WD, ax, c, n, b - .06f, b, d + .012f, d + .02f, y0, y1 ); Wb( WD, ax, c, n, a + .06f, b - .06f, d + .012f, d + .02f, y0, y0 + .06f ); Wb( WD, ax, c, n, a + .06f, b - .06f, d + .012f, d + .02f, y1 - .06f, y1 ); } } );
			In( "steel", () => { if ( y1 - y0 < .25f ) Wb( GALV, ax, c, n, (a + b) / 2 - .06f, (a + b) / 2 + .06f, d + .035f, d + .045f, (y0 + y1) / 2 - .006f, (y0 + y1) / 2 + .006f ); else { float s = i % 2 == 0 ? b - .035f : a + .025f, y = z0 > 1.2f + 0 && !drawer ? y0 + .06f : y1 - .2f; Wb( GALV, ax, c, n, s, s + .01f, d + .035f, d + .045f, y, y + .13f ); } } ); }
	}
}
void Units( string k, string top, bool ax, float c, int n, float s0, float s1, float z, float sink = -99 )
{
	In( k, () => { Wb( WD, ax, c, n, s0, s1, 0, .57f, z + .1f, z + .86f ); } ); In( "black", () => Wb( PL, ax, c, n, s0, s1, 0, .51f, z, z + .1f ) ); Doors( k, ax, c, n, s0, s1, .57f, z + .11f, z + .85f, true );
	In( top, () => { if ( sink < -90 ) Wb( SLAB, ax, c, n, s0, s1, 0, .63f, z + .86f, z + .9f ); else { Wb( SLAB, ax, c, n, s0, sink - .28f, 0, .63f, z + .86f, z + .9f ); Wb( SLAB, ax, c, n, sink + .28f, s1, 0, .63f, z + .86f, z + .9f ); Wb( SLAB, ax, c, n, sink - .28f, sink + .28f, 0, .13f, z + .86f, z + .9f ); Wb( SLAB, ax, c, n, sink - .28f, sink + .28f, .53f, .63f, z + .86f, z + .9f ); } } );
	if ( sink > -90 ) In( "steel", () =>
	{
		Wb( GALV, ax, c, n, sink - .27f, sink + .27f, .14f, .52f, z + .861f, z + .866f ); foreach ( var (a, b, e, f) in new[] { (-.29f, .29f, .115f, .14f), (-.29f, .29f, .52f, .545f), (-.29f, -.265f, .14f, .52f), (.265f, .29f, .14f, .52f) } ) Wb( GALV, ax, c, n, sink + a, sink + b, e, f, z + .862f, z + .908f );
		var p = Wp( ax, c, n, sink, .07f, z + .9f ); var o = Wp( ax, 0, n, 0, 1, 0 ); Cap( GALV, p, p + Vector3.Up * .24f, .028f, .028f ); Cap( GALV, p + Vector3.Up * .24f, p + Vector3.Up * .29f + o * .08f, .024f, .024f ); Cap( GALV, p + Vector3.Up * .29f + o * .07f, p + Vector3.Up * .27f + o * .2f, .024f, .024f ); Cap( GALV, p + Vector3.Up * .28f + o * .195f, p + Vector3.Up * .22f + o * .2f, .024f, .024f );
	} );
}
void Uppers( string k, bool ax, float c, int n, float s0, float s1, float z ) { In( k, () => { Wb( WD, ax, c, n, s0, s1, 0, .31f, z + 1.42f, z + 2.14f ); Wb( WD, ax, c, n, s0 - .02f, s1 + .02f, 0, .35f, z + 2.14f, z + 2.19f ); } ); Doors( k, ax, c, n, s0, s1, .31f, z + 1.43f, z + 2.13f ); }
void Splash( bool ax, float c, int n, float s0, float s1, float z, float h = .5f ) => In( "natural", () => Wb( TL, ax, c, n, s0, s1, 0, .009f, z + .9f, z + .9f + h ) );
void Bed( bool ax, float c, int n, float s, float w, float z ) { var p = Wp( ax, c, n, s, w > 1.7f ? 1.16f : 1.10f, z ); K( taste[w > 1.7f ? "bed3" : w > 1.2f ? "bed2" : "bed1"], p.x, p.y, p.z, Dir( ax, n ) ); }
void Stand( bool ax, float c, int n, float s, float z, bool lamp = true ) { var p = Wp( ax, c, n, s, .23f, z ); K( taste["night"], p.x, p.y, p.z, Dir( ax, n ) ); if ( lamp ) K( taste["nlamp"], p.x, p.y, z + .55f, Dir( ax, n ), 0, 0, false ); }
void Tub( float x, float y, float turn, float z ) { var g = K( taste["bath"], x, y, z, MathF.Abs( MathF.Cos( turn * .01745f ) ) > .5f ? 90 : 180 ); if ( taste["bath"].StartsWith( "bathtub_panel" ) ) Stretch( g, 1.066f, 1.07f, 1 ); }
void Bathroom( float bx, float by, float bturn, float wx, float wy, float wturn, float sx, float sy, float sturn, float z ) { Tub( bx, by, bturn, z ); P( WC, wx, wy, z, wturn ); K( taste["basin"], sx, sy, z, sturn ); K( taste["mirror"], sx, sy, z, sturn, .004f, 0, false ); Light( (bx + sx) / 2, (by + sy) / 2, z + 2.1f, 1.5f, .3f ); }
void Steps( float x0, float x1, float y, float top, float ground, int n = -1 ) { int q = (int)MathF.Ceiling( (top - ground) / .175f ); float r = (top - ground) / q; In( "walk", () => { for ( int i = 1; i < q; i++ ) Bx( SLAB, x0, x1, y + n * (q - i) * .3f, y, ground - .1f, ground + i * r ); } ); }
void Meter( float x, float y, float turn, float z ) { P( "electricalmeter", x, y, z + 1.45f, turn, 1.2f ); P( "consumerunit", x, y, z + .95f, turn, 1.1f ); float t = turn * MathF.PI / 180; var o = new Vector3( MathF.Cos( t ), MathF.Sin( t ), 0 ) * .05f; In( "steel", () => { Cap( GALV, new Vector3( x, y, .1f ) + o, new Vector3( x, y, z + .8f ) + o, .05f, .05f ); Cap( GALV, new Vector3( x, y, z + 1.6f ) + o, new Vector3( x, y, z + 2.35f ) + o, .04f, .04f ); } ); }
void Condenser( float x, float y, float turn ) { In( "kerb", () => Bx( CC, x - .55f, x + .55f, y - .4f, y + .4f, .05f, .2f ) ); P( "aircon", x, y, .2f, turn - 90, 1.2f ); }
void Porch( float x, float y, float turn, float z ) { P( "sconce_wall_light", x, y, z + 2.1f, turn, .62f, false ); float t = turn * MathF.PI / 180; Light( x + MathF.Cos( t ) * .4f, y + MathF.Sin( t ) * .4f, z + 1.9f, 3.2f, .7f ); }
void Fence( float x0, float y0, float x1, float y1, float h, string bucket, float z = .1f )
{   // posts, rails and dog-eared boards; the picket form (h < 1.2) leaves gaps
	var a = new Vector3( x0, y0, z ); var d = new Vector3( x1 - x0, y1 - y0, 0 ); float len = d.Length; d /= len; var side = new Vector3( -d.y, d.x, 0 ); bool low = h < 1.2f; int bays = Math.Max( 1, (int)MathF.Round( len / 2.4f ) ); float bay = len / bays, pitch = low ? .15f : .146f; string m = low ? PK : FW;
	In( bucket, () =>
	{
		void Slab( float s0, float s1, float o0, float o1, float zz0, float zz1 ) { int i = faces.Count; var v = new[] { a + d * s0 + side * o0, a + d * s1 + side * o0, a + d * s1 + side * o1, a + d * s0 + side * o1 }; Vector3 U1( int k, float q ) => v[k] + Vector3.Up * q; for ( int k = 0; k < 4; k++ ) { int j = (k + 1) % 4; Quad( m, U1( k, zz0 ), U1( j, zz0 ), U1( j, zz1 ), U1( k, zz1 ) ); } Quad( m, U1( 0, zz1 ), U1( 1, zz1 ), U1( 2, zz1 ), U1( 3, zz1 ) ); WUv( i ); }
		for ( int i = 0; i <= bays; i++ ) { Slab( i * bay - .05f, i * bay + .05f, -.05f, .05f, -.2f, h + .06f ); Slab( i * bay - .065f, i * bay + .065f, -.065f, .065f, h + .06f, h + .09f ); }
		foreach ( float r in low ? new[] { .2f, h - .22f } : new[] { .25f, h * .52f, h - .3f } ) Slab( 0, len, .02f, .06f, r, r + .085f );
		for ( float s = .06f; s + .09f < len; s += pitch )
		{
			float w = low ? .085f : .138f, t = h + R( -.012f, .012f ), b = R( .04f, .06f ); int i = faces.Count; float o0 = -.002f, o1 = .02f; Vector3 V( float q, float o, float zq ) => a + d * (s + q) + side * o + Vector3.Up * zq;
			var f = low ? new[] { V( 0, o0, b ), V( w, o0, b ), V( w, o0, t - .05f ), V( w / 2, o0, t ), V( 0, o0, t - .05f ) } : new[] { V( 0, o0, b ), V( w, o0, b ), V( w, o0, t - .03f ), V( w - .03f, o0, t ), V( .03f, o0, t ), V( 0, o0, t - .03f ) };
			var k = f.Select( q => q + side * (o1 - o0) ).Reverse().ToArray(); float ub = R( 0, 1 ), vb = R( .13f, .4f ); Vector2[] Uv( Vector3[] ps ) => ps.Select( q => new Vector2( ub + q.z / 3.25f, vb + Vector3.Dot( q - a - d * s, d ) / 3.25f ) ).ToArray(); Face( m, f, Uv( f ) ); Face( m, k, Uv( k ) );
			for ( int e = 1; e < f.Length; e++ ) { var p = f[e]; var q = f[(e + 1) % f.Length]; var g = new[] { q, p, p + side * (o1 - o0), q + side * (o1 - o0) }; Face( m, g, Uv( g ) ); }
		}
	} );
}
void Mailbox( float x, float y, float turn ) => KitAny( "mailbox_arched mailbox_gable mailbox_square mailbox_arched:green mailbox_gable:sand mailbox_square:navy mailbox_arched:sky mailbox_gable:foam mailbox_square:white", T( new Vector3( x, y, .145f ) ), yaw + turn + 90, home, 70 );
void Bed2D( float x0, float x1, float y0, float y1 ) => In( "mulch", () => { Bx( DIRT, x0, x1, y0, y1, .05f, .17f ); } );
void Shrub( float x, float y, float s = 1 ) { if ( rnd.Next( 3 ) > 0 ) P( "beech_hedge_40x32", x, y, .12f, R( 0, 360 ), s * R( .6f, .85f ), false ); else P( "weed_tree_small", x, y, .12f, R( 0, 360 ), s * R( .4f, .55f ), false ); }
void Flowers( float x, float y ) => P( new[] { "summer_flowers_01", "summer_flowers_02", "summer_flowers_03" }[rnd.Next( 3 )], x, y, .16f, R( 0, 360 ), R( .7f, 1f ), false );

const float FF = .45f, LAWN = .12f;


// ---- extra pieces for this street
Style( "ochre", .74f, .62f, .42f ); Style( "stucco", 1, .95f, .86f ); Style( "bronze", .17f, .15f, .14f ); Style( "mustard", .74f, .6f, .36f ); Style( "forest", .24f, .36f, .28f ); Style( "cedar", .8f, .52f, .34f ); Style( "slate", .5f, .56f, .6f );
Style( "roofD", .7f, .75f, .72f ); Style( "roofE", 1f, .62f, .46f ); Style( "pool", .42f, .85f, .95f ); Style( "water", .55f, .9f, 1, false, 0, false ); Style( "stone", .86f, .82f, .74f ); Style( "wSand", .95f, .88f, .76f ); Style( "cabW", .97f, .97f, .95f ); Style( "marble", 1, 1, 1 );
const string PG = "models/sbox/playground/", MON = OFF + "computer_monitor_01/computer_monitor_01.vmdl", KEYB = OFF + "computer_keyboard/computer_keyboard.vmdl", BENCH = "models/sbox/park/timber_park_bench/timber_park_bench.vmdl", PBIN = "models/sbox/park/park_bin/park_bin.vmdl";
await Models( string.Join( " ", MON, KEYB, "vista_van" ) );
// The lamp budget is small, so fittings are drawn everywhere and a few real lamps are placed by hand; they carry no shadows and light neighbouring rooms too.
void Glow( float x, float y, float z, float metres, float power = 1.3f ) => Lamp( T( new Vector3( x, y, z ) ), metres, new Color( 1f, .88f, .72f ) * power, home );
void Sheet( string k, string m, bool up, float z, float X0, float X1, float Y0, float Y1, float hx0, float hx1, float hy0, float hy1 ) => In( k, () => { foreach ( var (a, b, c, d) in new[] { (X0, hx0, Y0, Y1), (hx1, X1, Y0, Y1), (hx0, hx1, Y0, hy0), (hx0, hx1, hy1, Y1) } ) if ( b - a > .01f && d - c > .01f ) { if ( up ) Quad( m, new( a, c, z ), new( b, c, z ), new( b, d, z ), new( a, d, z ) ); else Quad( m, new( a, d, z ), new( b, d, z ), new( b, c, z ), new( a, c, z ) ); } } );
// Straight closed-riser stair climbing +y. open: side with the balustrade (-1 = x0, +1 = x1); the other side is a bare wall.
// x0 to x1 is 1.27 m in every house: 1.16 m stay clear between wall and newel (the player is .81 wide). Never less.
void Stair( float x0, float x1, float ys, float f, float f2, float fc, int n, float go, int open, string wall = "wWhite" )
{
	float rise = (f2 - f) / n, xr = open > 0 ? x1 - .045f : x0 + .045f, h0 = f + rise + .9f;
	In( wall, () => { for ( int i = 0; i < n - 1; i++ ) Bx( PL, x0 + .001f, x1 - .001f, ys + i * go, ys + (i + 1) * go, f, f + (i + 1) * rise - .03f ); } );
	In( "natural", () => { for ( int i = 0; i < n - 1; i++ ) Bx( OAK, open < 0 ? x0 - .025f : x0, open > 0 ? x1 + .025f : x1, ys - .025f + i * go, ys + (i + 1) * go, f + (i + 1) * rise - .03f, f + (i + 1) * rise ); } );
	float top = fc - .1f - h0; In( "white", () => { Bx( WD, xr - .045f, xr + .045f, ys - .065f, ys + .025f, f, f + 1.1f ); Bx( WD, xr - .06f, xr + .06f, ys - .08f, ys + .04f, f + 1.1f, f + 1.135f ); for ( int i = 0; i < n - 1; i++ ) foreach ( float q in new[] { .065f, .19f } ) { float y = ys + i * go + q, hand = h0 + (y - ys) / go * rise; if ( hand < h0 + top ) Bx( WD, xr - .015f, xr + .015f, y - .015f, y + .015f, f + (i + 1) * rise, hand ); } } );
	In( "natural", () => { Cap( DARKWD, new( xr, ys, h0 ), new( xr, ys + top / rise * go, h0 + top ), .06f, .05f ); } );
}
// Trim and guard rails round the stair opening in the floor above.
void Well( float x0, float x1, float v0, float v1, float fc, float f2, int open, string wall = "wWhite" )
{
	float xo = open > 0 ? x1 : x0, xc = open > 0 ? x1 - .045f : x0 + .045f, xw = open > 0 ? x0 + .002f : x1 - .002f; In( "white", () =>
	{
		Bx( WD, open > 0 ? xo - .02f : xo, open > 0 ? xo : xo + .02f, v0, v1, fc - .02f, f2 + .015f ); Bx( WD, x0, x1, v0, v0 + .02f, fc - .02f, f2 + .015f ); Bx( WD, x0, x1, v1 - .02f, v1, fc - .02f, f2 + .015f );
		foreach ( float y in new[] { v0 + .03f, v1 - .03f } ) { Bx( WD, xc - .045f, xc + .045f, y - .045f, y + .045f, f2, f2 + 1 ); Bx( WD, xc - .06f, xc + .06f, y - .06f, y + .06f, f2 + 1, f2 + 1.035f ); }
		for ( float y = v0 + .13f; y < v1 - .08f; y += .12f ) Bx( WD, xc - .015f, xc + .015f, y - .015f, y + .015f, f2, f2 + .92f ); for ( float x = x0 + .1f; x < x1 - .06f; x += .12f ) Bx( WD, x - .015f, x + .015f, v0 + .015f, v0 + .045f, f2, f2 + .92f );
	} );
	In( "natural", () => { Cap( DARKWD, new( xc, v0, f2 + .94f ), new( xc, v1, f2 + .94f ), .06f, .05f ); Cap( DARKWD, new( x0, v0 + .03f, f2 + .94f ), new( x1, v0 + .03f, f2 + .94f ), .06f, .05f ); } );
	In( wall, () => { var a = new Vector3( xw, v1, fc - .01f ); var b = new Vector3( xw, v0, fc - .01f ); var up = Vector3.Up * (f2 - fc + .02f); if ( open > 0 ) Quad( PL, b, a, a + up, b + up ); else Quad( PL, a, b, b + up, a + up ); } );
}
// Hipped roof; ridge along the longer side.
void Hip( string key, float x0, float x1, float y0, float y1, float p, float k, float o, params float[] spouts )
{
	float zt = p + .17f, ze = zt - k * o, h = (y1 - y0) / 2, ym = (y0 + y1) / 2, zr = zt + k * h; Vector3 A = new( x0 + h, ym, zr ), B = new( x1 - h, ym, zr );
	Slope( key, ROOF, 0, y0, 0, 1, zt, k, x0 - o, y0 - o, x1 + o, y0 - o, B.x, ym, A.x, ym ); Slope( key, ROOF, 0, y1, 0, -1, zt, k, x1 + o, y1 + o, x0 - o, y1 + o, A.x, ym, B.x, ym ); Slope( key, ROOF, x0, 0, 1, 0, zt, k, x0 - o, y1 + o, x0 - o, y0 - o, A.x, ym ); Slope( key, ROOF, x1, 0, -1, 0, zt, k, x1 + o, y0 - o, x1 + o, y1 + o, B.x, ym );
	Eave( true, y0, -1, x0 - o, x1 + o, o, ze, x0 - o, x1 + o, spouts ); Eave( true, y1, 1, x0 - o, x1 + o, o, ze, x0 - o, x1 + o, spouts ); Eave( false, x0, -1, y0 - o, y1 + o, o, ze, y0, y1 ); Eave( false, x1, 1, y0 - o, y1 + o, o, ze, y0, y1 );
	Ridge( key, A, B, k ); foreach ( var (q, t) in new[] { (new Vector3( x0 - o, y0 - o, ze ), A), (new Vector3( x1 + o, y0 - o, ze ), B), (new Vector3( x0 - o, y1 + o, ze ), A), (new Vector3( x1 + o, y1 + o, ze ), B) } ) Ridge( key, q, t, k * .7f );
}
// Hipped at one end (side: -1 = x0, +1 = x1) and butting a taller wall at the other.
void HalfHip( string key, float x0, float x1, float y0, float y1, float p, float k, float o, int side, float spout )
{
	float zt = p + .17f, ze = zt - k * o, h = (y1 - y0) / 2, ym = (y0 + y1) / 2, xe = side < 0 ? x0 : x1, xw = side < 0 ? x1 : x0, xo = xe + side * o, xr = xe - side * h, zr = zt + k * h; Slope( key, ROOF, 0, y0, 0, 1, zt, k, xo, y0 - o, xw, y0 - o, xw, ym, xr, ym ); Slope( key, ROOF, 0, y1, 0, -1, zt, k, xo, y1 + o, xw, y1 + o, xw, ym, xr, ym ); Slope( key, ROOF, xe, 0, -side, 0, zt, k, xo, y0 - o, xo, y1 + o, xr, ym );
	float l = MathF.Min( xo, xw + side * .03f ), r = MathF.Max( xo, xw + side * .03f ); Eave( true, y0, -1, l, r, o, ze, l, r, spout ); Eave( true, y1, 1, l, r, o, ze, l, r, spout ); Eave( false, xe, side, y0 - o, y1 + o, o, ze, y0, y1 ); Ridge( key, new( xr, ym, zr ), new( xw, ym, zr ), k ); Ridge( key, new( xo, y0 - o, ze ), new( xr, ym, zr ), k * .7f ); Ridge( key, new( xo, y1 + o, ze ), new( xr, ym, zr ), k * .7f );
}
// Bracketed hood over a door in a wall facing -y.
void Hood( float xc, float y, float z, float w, bool gable, string roof )
{
	float d = .95f; if ( gable ) { float k = .7f; Slope( roof, ROOF, xc, 0, 1, 0, z + k * w / 2, k, xc - w / 2, y - d, xc, y - d, xc, y, xc - w / 2, y ); Slope( roof, ROOF, xc, 0, -1, 0, z + k * w / 2, k, xc, y - d, xc + w / 2, y - d, xc + w / 2, y, xc, y ); foreach ( int q in new[] { -1, 1 } ) Rake( new( xc + q * w / 2, y - d, z ), new( xc, y - d, z + k * w / 2 ) ); }
	else { Slope( roof, ROOF, 0, y - d, 0, 1, z - .02f, .35f, xc - w / 2, y - d, xc + w / 2, y - d, xc + w / 2, y, xc - w / 2, y ); In( trim, () => Bx( WD, xc - w / 2, xc + w / 2, y - d - .02f, y - d, z - .19f, z - .03f ) ); foreach ( int q in new[] { -1, 1 } ) Rake( new( xc + q * w / 2, y - d, z - .02f ), new( xc + q * w / 2, y, z + .31f ) ); }
	foreach ( int q in new[] { -1, 1 } ) In( trim, () => { float x = xc + q * (w / 2 - .12f); Bx( WD, x - .04f, x + .04f, y - .08f, y, z - .85f, z - .15f ); Bx( WD, x - .04f, x + .04f, y - d + .06f, y, z - .24f, z - .15f ); Cap( PL, new( x, y - .05f, z - .8f ), new( x, y - d + .15f, z - .22f ), .07f, .07f ); } );
}
void Plinth( string m, bool ax, float c, int n, float a, float b, float top, float d = -.004f ) => In( m == CC ? "kerb" : "natural", () => Wb( m, ax, c, n, a, b, -.1f, d, -.1f, top ) );
void Tv( bool ax, float c, int n, float s, float z ) { var p = Wp( ax, c, n, s, .25f, z ); K( taste["tv"], p.x, p.y, p.z, Dir( ax, n ) ); }

// ================================================================ 1. Townhouses: brick unit furnished, siding unit empty
Open( "Townhouses 21 and 23", new Vector3( -823, 669, 75 ), 0 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; sofa=sofa_loose:slate; arm=armchair_lounge:grey; low=table_coffee_frame:oak; table=table_pedestal:navy; chair=chair_spindle:black; pic=picture_blocks:cool picture_trio:ink; ward=wardrobe_slab; chest=dresser_legs:oak; fridge=fridge_tall:steel; cooker=cooker_enamel:black; basin=basin_pedestal; bed2=bed_upholstered_double; bed1=bed_divan_single:dark_grey; night=nightstand_open:oak; nlamp=lamp_table_vase:white; bath=bathtub_panel:grey; mirror=mirror_round; tv=tv_trestle; flat=light_flush:white light_flush_drum:cream light_schoolhouse:white; curt=curtain_pair:blue curtain_half; curtl=curtain_tied:teal; rug=rug_kilim:grey; porch=light_wall_lantern:white" );
{
	float f = FF, fc = f + 2.6f, f2 = f + 2.9f, p = f2 + 2.72f, W = 13.2f, D = 10, m = 6.6f, o = .45f, r = .35f, k = .6f, zt = p + .17f, ze = zt - k * o;
	for ( int u = 0; u < 2; u++ )
	{
		float b = u == 0 ? .2f : 6.75f; string dr = u == 0 ? "curtA" : null, st = u == 0 ? "grid" : null;
		Hole( "F", true, 0, .2f, b + 1, b + 2.1f, f, f + 2.12f, 1, 1, u == 0 ? "wooden_door_01e" : "wooden_door_01c", null, 106, u == 0 ? new Color( .1f, .22f, .16f ) : new Color( .5f, .16f, .1f ) ); Hole( "W", true, 0, .2f, b + 3.2f, b + 5.4f, f + .6f, f + 2.1f, 2, 0, st, dr ); Hole( "W", true, 0, .2f, b + 3.3f, b + 5.3f, f2 + .8f, f2 + 2.1f, 2, 0, st, dr ); Hole( "W", true, 0, .2f, b + .65f, b + 1.55f, f2 + .8f, f2 + 2.1f, 1, 0, st );
		Hole( "S", true, D, D - .2f, b + 3, b + 5.4f, f, f + 2.12f ); Hole( "W", true, D, D - .2f, b + .7f, b + 1.4f, f + 1.4f, f + 2.1f ); Hole( "W", true, D, D - .2f, b + 3.2f, b + 5.2f, f2 + .8f, f2 + 2.1f, 2, 0, st, dr ); Hole( "W", true, D, D - .2f, b + 1.2f, b + 1.9f, f2 + 1.4f, f2 + 2.1f );
		if ( u == 1 ) { Hole( "W", false, W, W - .2f, 1.8f, 3.1f, f + .8f, f + 2.1f ); Hole( "W", false, W, W - .2f, 7.4f, 8.6f, f + 1.05f, f + 2.1f ); Hole( "W", false, W, W - .2f, 1.8f, 3.1f, f2 + .8f, f2 + 2.1f ); Hole( "W", false, W, W - .2f, 7, 8.2f, f2 + .8f, f2 + 2.1f ); } else Hole( "W", false, 0, .2f, 6.4f, 7, f2 + .8f, f2 + 2.1f, 1, 0, st );
		Hole( "O", false, b + 2.45f, b + 2.57f, 2.5f, 4.1f, f, f + 2.2f ); Hole( "O", false, b + 2.45f, b + 2.57f, 6.08f, 7.13f, f, f + 2.1f ); Hole( "D", true, 7.2f, 7.32f, b + 1.05f, b + 2.1f, f, f + 2.1f, 1, 1 ); Hole( "O", true, 5, 5.12f, b + 3.8f, b + 5.4f, f, f + 2.2f );
		Hole( "D", false, b + 2.45f, b + 2.57f, 3.3f, 4.35f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, b + 2.45f, b + 2.57f, 6.05f, 7.1f, f2, f2 + 2.1f ); Hole( "D", true, 7.2f, 7.32f, b + 1.05f, b + 2.1f, f2, f2 + 2.1f, 1, 1 );
		Fit( u == 0 );
		string w1 = u == 0 ? "wSand" : "wWhite", w2 = u == 0 ? "wGrey" : "wWhite", w3 = u == 0 ? "wGreen" : "wWhite";
		Room( b, .2f, b + 2.45f, 7.2f, f, 2.6f, w1, "oak", null ); Room( b + 2.57f, .2f, b + 6.25f, 5, f, 2.6f, w1, "oak" ); Room( b + 2.57f, 5.12f, b + 6.25f, 9.8f, f, 2.6f, w1, "tile" ); Room( b, 7.32f, b + 2.45f, 9.8f, f, 2.6f, "wWhite", "tile" );
		Room( b, .2f, b + 2.45f, 7.2f, f2, 2.6f, w1, null ); Room( b + 2.57f, .2f, b + 6.25f, 4.6f, f2, 2.6f, w2, "carpet" ); Room( b + 2.57f, 4.72f, b + 6.25f, 9.8f, f2, 2.6f, w3, "carpetB" ); Room( b, 7.32f, b + 2.45f, 9.8f, f2, 2.6f, "tile", "tile" );
		Stair( b, b + 1.27f, 2.3f, f, f2, fc, 16, .25f, 1, w1 ); Well( b, b + 1.27f, 2.05f, 6.05f, fc, f2, 1, w1 ); Sheet( "ceiling", PL, false, fc, b, b + 2.45f, .2f, 7.2f, b, b + 1.27f, 2.05f, 6.05f ); Sheet( "natural", OAK, true, f2, b, b + 2.45f, .2f, 7.2f, b, b + 1.27f, 2.05f, 6.05f );
		// fitted kitchen and bathrooms in both
		string cab = u == 0 ? "cabB" : "cabW", tp = u == 0 ? "topB" : "top"; float R1 = b + 6.25f; Units( cab, tp, false, R1, -1, 5.14f, 6.4f, f ); P( "old_cooker", R1 - .4f, 6.82f, f, 180 ); Units( cab, tp, false, R1, -1, 7.24f, 9.0f, f, 8 ); P( "fridge", R1 - .36f, 9.4f, f, 180, .8f ); Splash( false, R1, -1, 5.14f, 9.0f, f, u == 0 ? .5f : .15f ); Uppers( cab, false, R1, -1, 5.14f, u == 0 ? 9f : 7.2f, f );
		P( WC, b + .8f, 9.25f, f, -90 ); P( SINK, b + .02f, 8.2f, f, 0, .8f ); Bathroom( b + 1.1f, 9.34f, 0, b + .54f, 7.72f, 0, b + .01f, 8.48f, 0, f2 );
		Bulb( b + 1.65f, 1.2f, fc ); Bulb( b + 1.9f, 6.5f, fc ); Bulb( b + 4.3f, 2.6f, fc ); Bulb( b + 4.3f, 7.4f, fc ); Bulb( b + 1.1f, 8.6f, fc ); Bulb( b + 1.9f, 4.4f, f2 + 2.6f ); Bulb( b + 4.3f, 2.4f, f2 + 2.6f ); Bulb( b + 4.3f, 7.2f, f2 + 2.6f ); Bulb( b + 1.1f, 8.4f, f2 + 2.6f );
		Glow( b + 3.6f, 3, fc - .4f, 7 ); Glow( b + 3.4f, 7.4f, fc - .4f, 6 ); if ( u == 0 ) { Glow( 6.6f, 2.9f, f2 + 2.2f, 8.5f, 1.5f ); Glow( 6.6f, 7.4f, f2 + 2.2f, 8.5f, 1.5f ); }
		// entrance step, hood, services, back terrace
		In( "walk", () => Bx( SLAB, b + .7f, b + 2.4f, -1.1f, 0, 0, f ) ); Steps( b + .7f, b + 2.4f, -1.1f, f, LAWN ); Hood( b + 1.55f, 0, f + 2.62f, 1.9f, u == 0, "roofA" ); Porch( b + .72f, 0, -90, f ); In( "walk", () => { Bx( SLAB, b + 2.8f, b + 5.6f, D, D + .7f, 0, f ); Bx( SLAB, b + .8f, b + 6, D + .3f, D + 3.6f, 0, .2f ); } ); Porch( b + 2.7f, D, 90, f ); Condenser( b + .3f, D + 1.1f, u == 0 ? 90 : 0 );
	}
	P( SOFA2, 4.7f, 3.95f, f, -90 ); P( LOWT, 4.7f, 2.75f, f, 90, .8f ); Tv( true, .2f, 1, 4.5f, f ); P( PIC1, 2.775f, 1.6f, f + 1.6f, 0, 1.2f, false ); RugAt( 3.4f, 6, 1.9f, 3.4f, f );
	P( TABLE, 3.85f, 8.1f, f, 0 ); P( CHAIR, 3.25f, 8.1f, f, 0, .92f ); P( CHAIR, 4.45f, 8.1f, f, 180, .92f ); P( "microwave", 6.15f, 5.7f, f + .9f, 180 ); P( "toaster", 6.2f, 7.5f, f + .9f, 90 );
	Bed( false, 6.45f, -1, 1.7f, 1.55f, f2 ); Stand( false, 6.45f, -1, .62f, f2 ); Stand( false, 6.45f, -1, 2.8f, f2 ); P( "wardrobe01", 5.4f, 4.2f, f2, -90 ); Bed( false, 6.45f, -1, 7.3f, 1, f2 ); Stand( false, 6.45f, -1, 8.15f, f2 ); P( "cabinet_a3", 3.05f, 8.6f, f2, 0 ); P( PIC2, 2.775f, 8.6f, f2 + 1.6f, 0, 1.3f, false );
	// walls: brick unit, siding unit
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, m), (true, D, 1, 0f, m), (false, 0f, -1, 0f, D) } ) { Skin( "natural", BRICK_B, "flat", ax, c, n, a, b, 0, p ); In( "kerb", () => Wb( CC, ax, c, n, a, b, 0, .03f, f2 - .28f, f2 - .1f ) ); } Skin( "natural", BRICK_B, "flat", false, 0, -1, 0, D, p, p + 3, (0, D, p, 3) );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, m, W), (true, D, 1, m, W), (false, W, 1, 0f, D) } ) { Skin( "ochre", WD, "lap", ax, c, n, a, b, f - .06f, p ); foreach ( var (s0, s1) in ax ? n < 0 ? new[] { (m, 7.45f), (9.15f, W) } : new[] { (m, 9.5f), (12.4f, W) } : new[] { (a, b) } ) Plinth( BRICK_B, ax, c, n, s0, s1, f - .05f ); In( "white", () => Wb( WD, ax, c, n, a, b, 0, .04f, f2 - .3f, f2 - .08f ) ); } Skin( "ochre", WD, "lap", false, W, 1, 0, D, p, p + 3, (0, D, p, 3) );
	Corner( W, 0, 1, -1, f - .06f, p ); Corner( W, D, 1, 1, f - .06f, p ); In( "white", () => { Bx( WD, m - .07f, m + .07f, -.045f, 0, f - .06f, p ); Bx( WD, m - .07f, m + .07f, D, D + .045f, f - .06f, p ); } );
	float gl = 9.3f, gr = 12.8f, gm = 11.05f, gh = 1.75f, q0 = -.45f; Skin( "ochre", WD, "lap", true, 0, -1, gl, gr, p, p + k * gh, (gl, gr, p, k * gh) ); In( "white", () => Bx( WD, gl, gr, -.045f, 0, p - .1f, p + .05f ) );
	Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, -r, -o, gl, -o, gl, 5, -r, 5 ); Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, gl, 0, gm, gh, gm, 5, gl, 5 ); Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, gm, gh, gr, 0, gr, 5, gm, 5 ); Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, gr, -o, W + r, -o, W + r, 5, gr, 5 ); Slope( "roofA", ROOF, 0, D, 0, -1, zt, k, W + r, D + o, -r, D + o, -r, 5, W + r, 5 );
	Slope( "roofA", ROOF, gl, 0, 1, 0, zt, k, gl, q0, gm, q0, gm, gh, gl, 0 ); Slope( "roofA", ROOF, gl, 0, 1, 0, zt, k, gl - .3f, q0, gl, q0, gl, 0, gl - .3f, -.3f ); Slope( "roofA", ROOF, gr, 0, -1, 0, zt, k, gm, q0, gr, q0, gr, 0, gm, gh ); Slope( "roofA", ROOF, gr, 0, -1, 0, zt, k, gr, q0, gr + .3f, q0, gr + .3f, -.3f, gr, 0 );
	Rake( new( gl - .3f, q0, zt - k * .3f ), new( gm, q0, zt + k * gh ) ); Rake( new( gm, q0, zt + k * gh ), new( gr + .3f, q0, zt - k * .3f ) ); Ridge( "roofA", new( gm, q0, zt + k * gh ), new( gm, gh, zt + k * gh ), k ); Eave( true, 0, -1, -r, gl - .3f, o, ze, -r, gl, .25f, 6.35f ); Eave( true, 0, -1, gr + .3f, W + r, o, ze, gr, W + r ); Eave( true, D, 1, -r, W + r, o, ze, -r, W + r, .25f, W - .25f );
	foreach ( float x in new[] { -r, W + r } ) { Rake( new( x, -o, ze ), new( x, 5, zt + 3 ) ); Rake( new( x, 5, zt + 3 ), new( x, D + o, ze ) ); } Ridge( "roofA", new( -r, 5, zt + 3 ), new( W + r, 5, zt + 3 ), k ); Chimney( BRICK_B, 6.1f, 7.1f, 4.6f, 5.4f, p + 2.2f, p + 4.1f );
	Meter( -.03f, 2.2f, 180, f ); Meter( W + .03f, 5.2f, 0, f ); Bed2D( 2.9f, 6.4f, -.9f, -.05f ); Bed2D( 9.5f, 13, -.9f, -.05f ); foreach ( float x in new[] { 3.4f, 4.7f, 5.9f, 10, 11.3f, 12.5f } ) { Shrub( x, -.5f, .7f ); Flowers( x + .6f, -.7f ); } Fence( m, D + .3f, m, 21.8f, 1.75f, "fence" );
	// a lived-in outside: mat and pots at the doors, things on the patio, things that lean where they are used
	K( "mat_door", 1.75f, -.35f, f, -90, 0, 0, false ); K( "pot_round:blue", 1.02f, -.85f, f, 0 ); K( "mat_door:red", 8.3f, -.35f, f, -90, 0, 0, false ); K( "plant_snake:white", 3.1f, .6f, f, 0 ); K( "lamp_floor_tripod", 6.1f, 4.6f, f, 200 ); K( "table_garden_round", 3.6f, 12.2f, .2f, 0 ); K( "chair_bistro", 3.0f, 11.9f, .2f, 25 ); K( "chair_bistro", 4.2f, 12.6f, .2f, 210 ); K( "grill_gas", 5.6f, 11.3f, .2f, 180 ); K( "bicycle_road:sky", -.34f, 5.4f, LAWN, 90 ); K( "yard_line_rotary", 3.4f, 17.2f, LAWN, 30 ); K( "planter_trough:dark", 11.4f, 13.2f, .2f, 90 );
}
Close();

// ================================================================ 2. Large house with pool, furnished
Open( "Alder House 20", new Vector3( -866, 670, 75 ), 0 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; sofa=sofa_tuxedo:charcoal; arm=armchair_wing:blue; low=table_coffee_frame; table=table_modern:walnut; chair=chair_upholstered; dchair=chair_upholstered:tan; pic=picture_sea:evening picture_blocks:clay picture_hills:mist; ward=wardrobe_panel:navy wardrobe_panel:white; chest=dresser_wide:navy dresser_wide:walnut; shelf=bookcase_wide; fridge=fridge_tall:steel; cooker=cooker_enamel:black; wash=basin_pedestal:brass; basin=basin_cabinet:navy; bed3=bed_sleigh_king; bed2=bed_upholstered_double:oak_blue bed_panel_double:white_sage; night=nightstand_round:walnut nightstand_round; nlamp=light_table_drum:brass light_table_drum; dlamp=lamp_table_task; bath=bathtub_claw:brass bathtub_claw; mirror=mirror_arch; tv=tv_lowboard; desk=desk_pedestal; flat=light_flush:white light_flush_drum:cream light_schoolhouse:white; pend=light_cone light_arms_small; curt=curtain_pair:white curtain_half:white; curtl=curtain_tied; rug=rug_border:navy rug_border; porch=light_wall_lantern:white; bench=bench_plank:dark" );
{
	trim = "bronze"; float f = FF, fc = f + 2.9f, f2 = f + 3.2f, c2 = f2 + 2.7f, p = c2 + .12f, wp = f + 3.32f, gp = f + 2.72f, g = f - .2f;
	foreach ( float s in new[] { 8.2f, 16.7f } ) { Hole( "W", true, 0, .2f, s, s + 2.1f, f + .3f, f + 2.4f, 2, 0, "grid", "curtA" ); Hole( "W", true, 0, .2f, s, s + 2.1f, f2 + .5f, f2 + 2.2f, 2, 0, "grid", "curtB" ); }
	Hole( "F", true, 0, .2f, 12.9f, 14.1f, f, f + 2.2f, 1, 0, "wooden_door_01e", null, 92, new Color( .16f, .1f, .07f ) ); Hole( "W", true, 0, .2f, 12.3f, 12.68f, f + .1f, f + 2.23f, 1, 0, "fixed" ); Hole( "W", true, 0, .2f, 14.32f, 14.7f, f + .1f, f + 2.23f, 1, 0, "fixed" ); Hole( "W", true, 0, .2f, 12.4f, 14.6f, f2 + .3f, f2 + 2.2f, 2, 0, "grid" );
	Hole( "W", true, 1.5f, 1.7f, 1.6f, 5.4f, f + .4f, f + 2.6f, 4, 0, "grid", "curtA" ); Hole( "W", false, 0, .2f, 2.4f, 3.6f, f + .4f, f + 2.6f, 1, 0, "grid" ); Hole( "W", false, 0, .2f, 7.4f, 8.6f, f + .4f, f + 2.6f, 1, 0, "grid" ); Hole( "S", true, 9.5f, 9.3f, 1.8f, 5.2f, f, f + 2.3f );
	Hole( "W", true, 10, 9.8f, 8.1f, 10.3f, f + .5f, f + 2.4f, 2, 0, "grid" ); Hole( "S", true, 10, 9.8f, 12, 15, f, f + 2.3f ); Hole( "W", true, 10, 9.8f, 17.3f, 19.1f, f + 1.05f, f + 2.3f, 2 ); Hole( "W", true, 10, 9.8f, 8.6f, 9.8f, f2 + 1.2f, f2 + 2.2f, 1, 0, "grid" ); Hole( "W", true, 10, 9.8f, 13, 14, f2 + 1.2f, f2 + 2.2f ); Hole( "W", true, 10, 9.8f, 16.8f, 18.8f, f2 + .5f, f2 + 2.2f, 2, 0, "grid", "curtB" );
	Hole( "H", true, .6f, .8f, 20.9f, 25.7f, g, f + 2.05f ); Hole( "W", false, 26.8f, 26.6f, 3.4f, 4.8f, f + .9f, f + 2.1f );
	Hole( "O", false, 11.4f, 11.28f, 1.5f, 3.1f, f, f + 2.4f ); Hole( "O", false, 11.4f, 11.28f, 4.28f, 5.4f, f, f + 2.2f ); Hole( "D", false, 9.12f, 9, 4.3f, 5.35f, f, f + 2.1f ); Hole( "O", true, 5.6f, 5.72f, 9.5f, 10.8f, f, f + 2.2f ); Hole( "O", false, 7.2f, 7, 6.4f, 8.8f, f, f + 2.4f ); Hole( "O", false, 11.28f, 11.4f, 8.2f, 9.5f, f, f + 2.3f ); Hole( "O", true, 7.8f, 7.92f, 11.9f, 14.2f, f, f + 2.4f );
	Hole( "D", false, 15.6f, 15.72f, .55f, 1.65f, f, f + 2.1f ); Hole( "O", false, 15.6f, 15.72f, 8.2f, 9.5f, f, f + 2.3f ); Hole( "D", false, 19.8f, 20, 4.85f, 5.95f, f, f + 2.1f );
	Hole( "D", false, 11.4f, 11.28f, 1.2f, 2.3f, f2, f2 + 2.1f ); Hole( "D", true, 6, 6.12f, 9.9f, 11, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, 15.6f, 15.72f, .6f, 1.7f, f2, f2 + 2.1f ); Hole( "D", false, 15.6f, 15.72f, 6.7f, 7.75f, f2, f2 + 2.1f ); Hole( "D", true, 7.8f, 7.92f, 11.6f, 12.7f, f2, f2 + 2.1f );
	Fit( false );
	Room( 11.4f, .2f, 15.6f, 7.8f, f, 2.9f, "wSand", "oak", null ); Room( 7.2f, .2f, 11.28f, 4, f, 2.9f, "wTerra", "oak" ); Room( 7.2f, 4.12f, 9, 5.6f, f, 2.9f, "tile", "tile" ); Room( 9.12f, 4.12f, 11.28f, 5.6f, f, 2.9f, "wSand", "oak" ); Room( 7.2f, 5.72f, 11.28f, 9.8f, f, 2.9f, "wSand", "oak" ); Room( 15.72f, .2f, 19.8f, 4.6f, f, 2.9f, "wGreen", "carpet" ); Room( 15.72f, 4.72f, 19.8f, 9.8f, f, 2.9f, "wWhite", "tile" ); Room( 11.4f, 7.92f, 15.6f, 9.8f, f, 2.9f, "wSand", "oak" );
	Room( .2f, 1.7f, 6.98f, 9.3f, f, 3.2f, "wSand", "oak" ); Room( 20.02f, .8f, 26.6f, 7.9f, g, 2.8f, "wGrey", "conc" ); In( "walk", () => Bx( SLAB, 20, 20.3f, 4.75f, 6.05f, g, g + .1f ) );
	Room( 11.4f, .2f, 15.6f, 7.8f, f2, 2.7f, "wSand", null ); Room( 7.2f, .2f, 11.28f, 6, f2, 2.7f, "wBlue", "carpet" ); Room( 7.2f, 6.12f, 11.28f, 9.8f, f2, 2.7f, "tile", "tile" ); Room( 15.72f, .2f, 19.8f, 4.6f, f2, 2.7f, "wTerra", "carpet" ); Room( 15.72f, 4.72f, 19.8f, 9.8f, f2, 2.7f, "wGreen", "carpetB" ); Room( 11.4f, 7.92f, 15.6f, 9.8f, f2, 2.7f, "tile", "tile" );
	Stair( 14.33f, 15.6f, 2.4f, f, f2, fc, 18, .25f, -1, "wSand" ); Well( 14.33f, 15.6f, 2.15f, 6.65f, fc, f2, -1, "wSand" ); Sheet( "ceiling", PL, false, fc, 11.4f, 15.6f, .2f, 7.8f, 14.33f, 15.6f, 2.15f, 6.65f ); Sheet( "natural", OAK, true, f2, 11.4f, 15.6f, .2f, 7.8f, 14.33f, 15.6f, 2.15f, 6.65f );
	// render walls on a stone base, with string course and quoins
	void Wall( bool ax, float c, int n, float a, float b, float top, params (float, float)[] gaps ) { Skin( "stucco", PL, "flat", ax, c, n, a, b, 0, top ); In( "stone", () => { float s = a; foreach ( var (g0, g1) in gaps.Append( (b, b) ) ) { if ( g0 > s ) { Wb( CC, ax, c, n, s, g0, 0, .05f, -.05f, f - .06f ); Wb( CC, ax, c, n, s, g0, 0, .07f, f - .06f, f + .02f ); } s = g1; } } ); }
	Wall( true, 0, -1, 7, 20, p, (12, 15) ); Wall( true, 10, 1, 7, 20, p, (11.9f, 15.1f) ); Wall( false, 7, -1, 0, 10, p, (1.5f, 9.5f) ); Wall( false, 20, 1, 0, 10, p, (.6f, 8.1f) ); Wall( true, 1.5f, -1, 0, 7, wp ); Wall( true, 9.5f, 1, 0, 7, wp, (1.7f, 5.3f) ); Wall( false, 0, -1, 1.5f, 9.5f, wp ); Wall( true, .6f, -1, 20, 26.8f, gp, (20.85f, 25.75f) ); Wall( true, 8.1f, 1, 20, 26.8f, gp ); Wall( false, 26.8f, 1, .6f, 8.1f, gp );
	In( "stone", () => { foreach ( var (c, n) in new[] { (0f, -1), (10f, 1) } ) { Wb( CC, true, c, n, 7, 20, 0, .05f, f2 - .32f, f2 - .14f ); Wb( CC, true, c, n, 7, 20, 0, .08f, f2 - .14f, f2 - .08f ); } void Quoin( float x, float y, int nx, int ny, float top ) { for ( int i = 0; f + .06f + i * .32f + .3f < top - .35f; i++ ) { float z = f + .06f + i * .32f; if ( z < f2 - .05f && z + .3f > f2 - .34f ) continue; float a = i % 2 == 0 ? .46f : .3f, b = i % 2 == 0 ? .3f : .46f; Bx( CC, x + nx * .035f, x - nx * a, y + ny * .035f, y, z, z + .29f ); Bx( CC, x + nx * .035f, x, y, y - ny * b, z, z + .29f ); } } foreach ( float x in new[] { 7f, 20f } ) foreach ( float y in new[] { 0f, 10f } ) Quoin( x, y, x < 10 ? -1 : 1, y < 5 ? -1 : 1, p ); Quoin( 0, 1.5f, -1, -1, wp ); Quoin( 0, 9.5f, -1, 1, wp ); Quoin( 26.8f, .6f, 1, -1, gp ); Quoin( 26.8f, 8.1f, 1, 1, gp ); } );
	Hip( "roofD", 7, 20, 0, 10, p, .45f, .6f, 7.55f, 19.45f ); HalfHip( "roofD", 0, 7, 1.5f, 9.5f, wp, .45f, .5f, -1, .6f ); HalfHip( "roofD", 20, 26.8f, .6f, 8.1f, gp, .45f, .5f, 1, 26.2f ); Chimney( BRICK_A, 3.0f, 4.0f, 5.0f, 5.9f, wp + 1.2f, p + 1.6f );
	// columned entrance with a balcony over
	In( "walk", () => Bx( SLAB, 11.7f, 15.3f, -2.4f, 0, 0, f ) ); Steps( 11.7f, 15.3f, -2.4f, f, LAWN ); float pz = f + 2.95f; In( "stone", () =>
	{
		foreach ( float x in new[] { 11.95f, 12.75f, 14.25f, 15.05f } ) { Extrude( CC, Enumerable.Range( 0, 14 ).Select( i => new Vector2( MathF.Cos( i * .4488f ), MathF.Sin( i * .4488f ) ) * .14f ).ToArray(), new( x, -2.15f, f + .12f ), new( x, -2.15f, pz - .42f ), Vector3.Forward ); Bx( CC, x - .19f, x + .19f, -2.34f, -1.96f, f, f + .12f ); Bx( CC, x - .19f, x + .19f, -2.34f, -1.96f, pz - .44f, pz - .34f ); }
		Bx( CC, 11.7f, 15.3f, -2.36f, -1.94f, pz - .34f, pz - .1f ); foreach ( float x in new[] { 11.7f, 15.06f } ) Bx( CC, x, x + .24f, -1.94f, 0, pz - .34f, pz - .1f ); Bx( CC, 11.55f, 15.45f, -2.5f, -.001f, pz - .1f, pz + .03f ); foreach ( float x in new[] { 11.65f, 13.4f, 15.15f } ) Bx( CC, x, x + .2f, -2.45f, -2.25f, pz + .03f, pz + 1.0f );
	} );
	In( "bronze", () => { void Rail( float x0, float y0, float x1, float y1 ) { float l = MathF.Abs( x1 - x0 ) + MathF.Abs( y1 - y0 ); Bx( WD, x0 - .02f, x1 + .02f, y0 - .02f, y1 + .02f, pz + .9f, pz + .95f ); Bx( WD, x0 - .015f, x1 + .015f, y0 - .015f, y1 + .015f, pz + .12f, pz + .15f ); for ( float s = .1f; s < l; s += .12f ) { float x = x0 + (x1 > x0 ? s : 0), y = y0 + (y1 > y0 ? s : 0); Bx( WD, x - .008f, x + .008f, y - .008f, y + .008f, pz + .15f, pz + .9f ); } } Rail( 11.85f, -2.35f, 13.4f, -2.35f ); Rail( 13.6f, -2.35f, 15.15f, -2.35f ); Rail( 11.75f, -2.25f, 11.75f, -.05f ); Rail( 15.25f, -2.25f, 15.25f, -.05f ); } );
	In( "white", () => Bx( WD, 11.95f, 15.05f, -1.94f, 0, pz - .2f, pz - .17f ) ); Porch( 12.05f, 0, -90, f ); Porch( 20.45f, .6f, -90, f ); Porch( 26.2f, .6f, -90, f ); Porch( 11.6f, 10, 90, f ); Porch( 5.6f, 9.5f, 90, f );
	// terrace, raised pool deck and pool (the ground here is solid, so the pool stands in a raised terrace)
	In( "walk", () => Bx( SLAB, 0, 20, 9.5f, 13.4f, 0, f - .02f ) ); Steps( 0, 20, 13.4f, f - .02f, LAWN, 1 ); float dk = 1.3f, bx0 = 6, bx1 = 17, by0 = 15.2f, by1 = 18.6f; In( "stone", () => { Bx( CC, 4.2f, 18.8f, 14.2f, 14.35f, 0, dk - .06f ); Bx( CC, 4.2f, 18.8f, 20.6f, 20.75f, 0, dk - .06f ); Bx( CC, 4.2f, 4.35f, 14.35f, 20.6f, 0, dk - .06f ); Bx( CC, 18.65f, 18.8f, 14.35f, 20.6f, 0, dk - .06f ); } );
	In( "walk", () => { Bx( SLAB, 4.15f, 18.85f, 14.15f, by0, dk - .08f, dk ); Bx( SLAB, 4.15f, 18.85f, by1, 20.8f, dk - .08f, dk ); Bx( SLAB, 4.15f, bx0, by0, by1, dk - .08f, dk ); Bx( SLAB, bx1, 18.85f, by0, by1, dk - .08f, dk ); for ( int i = 0; i < 5; i++ ) Bx( SLAB, 2.55f + i * .32f, 4.2f, 15.6f, 17.6f, 0, LAWN + (i + 1) * (dk - LAWN) / 6 ); } );
	In( "pool", () => { float b = .15f, t = dk - .08f; Quad( TL, new( bx0, by0, b ), new( bx1, by0, b ), new( bx1, by1, b ), new( bx0, by1, b ) ); Quad( TL, new( bx1, by0, b ), new( bx0, by0, b ), new( bx0, by0, t ), new( bx1, by0, t ) ); Quad( TL, new( bx0, by1, b ), new( bx1, by1, b ), new( bx1, by1, t ), new( bx0, by1, t ) ); Quad( TL, new( bx0, by0, b ), new( bx0, by1, b ), new( bx0, by1, t ), new( bx0, by0, t ) ); Quad( TL, new( bx1, by1, b ), new( bx1, by0, b ), new( bx1, by0, t ), new( bx1, by1, t ) ); for ( int i = 0; i < 3; i++ ) Bx( TL, bx0, bx0 + .9f - i * .3f, by0, by0 + 1.6f, .15f + i * .26f, .41f + i * .26f ); } );
	In( "water", () => { for ( int i = 0; i < 11; i++ ) for ( int j = 0; j < 2; j++ ) { float x = bx0 + i, y = by0 + j * 1.7f; faces.Add( (GL, new Vector3[] { new( x, y, dk - .14f ), new( x + 1, y, dk - .14f ), new( x + 1, y + 1.7f, dk - .14f ), new( x, y + 1.7f, dk - .14f ) }, new Vector2[] { new( .35f, .35f ), new( .65f, .35f ), new( .65f, .65f ), new( .35f, .65f ) }) ); } } );
	In( "steel", () => { foreach ( float y in new[] { 17.2f, 17.7f } ) { Vector3 V( float x, float z ) => new( x, y, z ); Cap( GALV, V( bx1 + .4f, dk ), V( bx1 + .4f, dk + .75f ), .045f, .045f ); Cap( GALV, V( bx1 + .4f, dk + .75f ), V( bx1 - .1f, dk + .75f ), .045f, .045f ); Cap( GALV, V( bx1 - .1f, dk + .77f ), V( bx1 - .1f, .4f ), .045f, .045f ); } foreach ( float z in new[] { .45f, .75f, 1.05f } ) Bx( GALV, bx1 - .16f, bx1 - .06f, 17.2f, 17.7f, z, z + .03f ); } );
	void Rails( float x0, float y0, float x1, float y1 ) { float l = MathF.Abs( x1 - x0 ) + MathF.Abs( y1 - y0 ); int n = (int)MathF.Ceiling( l / 1.8f ); In( "bronze", () => { for ( int i = 0; i <= n; i++ ) { float t = i / (float)n, x = x0 + (x1 - x0) * t, y = y0 + (y1 - y0) * t; Bx( WD, x - .025f, x + .025f, y - .025f, y + .025f, dk, dk + 1.05f ); } Bx( WD, x0 - .03f, x1 + .03f, y0 - .03f, y1 + .03f, dk + 1.05f, dk + 1.1f ); } ); In( "glass", () => { int i = faces.Count; Bx( GL, x0, x1 + .008f, y0, y1 + .008f, dk + .06f, dk + 1.0f ); for ( ; i < faces.Count; i++ ) faces[i] = (GL, faces[i].p, new Vector2[] { new( .3f, .3f ), new( .7f, .3f ), new( .7f, .7f ), new( .3f, .7f ) }); } ); }
	Rails( 4.3f, 14.28f, 18.7f, 14.28f ); Rails( 4.3f, 20.68f, 18.7f, 20.68f ); Rails( 18.7f, 14.28f, 18.7f, 20.68f ); Rails( 4.28f, 17.7f, 4.28f, 20.68f ); Rails( 4.28f, 14.28f, 4.28f, 15.5f );
	foreach ( float x in new[] { 7.5f, 9, 13.2f, 14.7f } ) K( "lounger_teak:navy", x + .3f, 19.65f, dk, -90 + R( -3, 3 ) ); K( "parasol_square_timber:sand", 11.1f, 19.75f, dk, 0 ); K( "table_side_teak", 8.65f, 19.9f, dk, 0 ); K( "table_side_teak", 14.35f, 19.9f, dk, 0 ); K( "basket_towels:navy", 17.8f, 19.9f, dk, 180 );
	K( "table_teak_dining", 13.5f, 11.9f, f - .02f, 90 ); foreach ( var (x, y, t) in new[] { (13.05f, 11.15f, 90f), (13.95f, 11.15f, 90f), (13.05f, 12.65f, -90f), (13.95f, 12.7f, -84f), (12.35f, 11.9f, 0f) } ) K( "chair_teak_dining:sand", x, y, f - .02f, t ); P( "bench_plastic", 8.6f, 10.7f, f - .02f, 90, .85f );
	// great room
	In( "stone", () => { Bx( CC, .2f, .62f, 4.6f, 5.05f, f, f + 1.3f ); Bx( CC, .2f, .62f, 6.05f, 6.5f, f, f + 1.3f ); Bx( CC, .2f, .62f, 5.05f, 6.05f, f + .85f, f + 1.3f ); Bx( CC, .2f, .72f, 4.5f, 6.6f, f + 1.3f, f + 1.38f ); Bx( CC, .2f, .5f, 4.85f, 6.25f, f + 1.38f, f + 3.2f ); Bx( CC, .2f, 1.1f, 4.5f, 6.6f, f, f + .05f ); } ); In( "black", () => Bx( BRICK_B, .2f, .24f, 5.05f, 6.05f, f + .05f, f + .85f ) ); P( PIC1, .51f, 5.55f, f + 2.2f, 0, 1.5f, false );
	P( SOFA2, 3.3f, 3.0f, f, 90 ); P( SOFA2, 4.95f, 5.3f, f, 180 ); P( LOWT, 3.1f, 5.3f, f + .012f, 0 ); RugAt( 1.6f, 4.9f, 3.6f, 7, f ); P( PIC2, 6.975f, 4.2f, f + 1.65f, 180, 1.6f, false ); Bulb( 3.5f, 3.6f, f + 3.2f ); Bulb( 3.5f, 7.4f, f + 3.2f );
	// dining, study, family room, cloakroom
	P( TABLE, 9.2f, 2.1f, f, 90 ); foreach ( var (x, y, t) in new[] { (8.6f, 1.35f, 90f), (9.8f, 1.35f, 90f), (8.6f, 2.9f, -90f), (9.8f, 2.9f, -90f) } ) P( CHAIR, x, y, f, t, .92f ); HangAny( "light_cluster:black", T( new Vector3( 9.2f, 2.1f, fc ) ), .95f, home, yaw ); P( PIC1, 9.2f, 3.995f, f + 1.7f, -90, 1.2f, false );
	K( taste["desk"], 18.6f, 2.6f, f, 180 ); P( OCHAIR, 17.7f, 2.6f, f, 0 ); P( MON, 18.75f, 2.6f, f + .755f, 180, 1, false ); P( KEYB, 18.35f, 2.6f, f + .76f, 180, 1, false ); P( DLAMP, 18.7f, 3.2f, f + .755f, 200, 1, false ); P( "modern_shelving_a6", 16.6f, 4.58f, f, -90, 1.1f ); Bulb( 17.8f, 2.4f, fc );
	Tv( true, 5.72f, 1, 8.35f, f ); P( SOFA1, 8.5f, 8.9f, f, -90 ); P( WC, 7.75f, 5.0f, f, 0 ); P( SINK, 7.7f, 4.13f, f, 90, .8f ); Bulb( 8.1f, 4.9f, fc ); Bulb( 10.2f, 4.9f, fc ); Bulb( 9.2f, 7.8f, fc ); Bulb( 12.9f, 1.4f, fc ); Bulb( 12.8f, 5.4f, fc ); Bulb( 13.5f, 8.9f, fc );
	// kitchen with island
	Units( "cabW", "marble", true, 9.8f, -1, 17, 19.8f, f, 18.2f ); Units( "cabW", "marble", false, 19.8f, -1, 6.1f, 7.2f, f ); P( "old_cooker", 19.4f, 7.62f, f, 180 ); Units( "cabW", "marble", false, 19.8f, -1, 8.04f, 9.2f, f ); Splash( true, 9.8f, -1, 17, 19.8f, f, .15f ); Splash( false, 19.8f, -1, 6.1f, 9.8f, f ); Uppers( "cabW", false, 19.8f, -1, 6.1f, 9.2f, f ); P( "fridge", 16.15f, 5.2f, f, 0, .84f ); P( "microwave", 19.45f, 6.6f, f + .9f, 180 ); P( "toaster", 19.5f, 8.5f, f + .9f, 90 );
	In( "navy", () => Bx( WD, 17.1f, 17.9f, 6.75f, 8.15f, f + .1f, f + .86f ) ); In( "black", () => Bx( PL, 17.16f, 17.84f, 6.8f, 8.1f, f, f + .1f ) ); In( "marble", () => Bx( SLAB, 16.9f, 17.98f, 6.65f, 8.25f, f + .86f, f + .91f ) ); Doors( "navy", false, 17.9f, 1, 6.77f, 8.13f, 0, f + .12f, f + .85f, true ); P( "chopping_board_01", 17.4f, 7.4f, f + .91f, 80, 1, false ); foreach ( float y in new[] { 7f, 7.9f } ) { HangAny( "light_cone:sage", T( new Vector3( 17.45f, y, fc ) ), 1f, home, yaw ); K( "stool_back:linen", 16.62f, y + .05f, f, 0 ); }
	// upstairs
	Bed( false, 7.2f, 1, 3.4f, 1.8f, f2 ); Stand( false, 7.2f, 1, 2.2f, f2 ); Stand( false, 7.2f, 1, 4.6f, f2 ); P( "cabinet_a3", 10.95f, 4.2f, f2, 180 ); P( "wardrobe01", 8.2f, 5.6f, f2, -90 ); P( ARMCH, 7.95f, .95f, f2, 60, .95f ); RugAt( 8.2f, 10.3f, 2.1f, 4.7f, f2 ); Bulb( 9.3f, 3, c2 ); Bathroom( 7.68f, 8.4f, 90, 9.5f, 9.27f, -90, 11.27f, 8.4f, 180, f2 ); Bulb( 9.3f, 8, c2 );
	Bed( false, 19.8f, -1, 3.4f, 1.4f, f2 ); Stand( false, 19.8f, -1, 2.35f, f2 ); P( "wardrobe01", 16.86f, 4.2f, f2, -90 ); Bulb( 17.8f, 2.4f, c2 ); Bed( false, 19.8f, -1, 6.4f, 1.4f, f2 ); Stand( false, 19.8f, -1, 7.5f, f2 ); P( "cabinet_a3", 16, 5.4f, f2, 0 ); Bulb( 17.8f, 7.4f, c2 ); Bathroom( 14.6f, 9.33f, 0, 13.2f, 9.27f, -90, 14.6f, 7.93f, 90, f2 ); Bulb( 13.4f, 8.8f, c2 ); Bulb( 12.7f, 3, c2 ); Bulb( 12.7f, 6.4f, c2 );
	Bulb( 23.4f, 4.4f, g + 2.8f ); P( "toolchest", 26.2f, 6.9f, g, 180 ); Meter( 26.83f, 6.4f, 0, f ); Condenser( 24.5f, 8.8f, 90 ); Condenser( 22.9f, 8.8f, 90 );
	Glow( 3.6f, 5.6f, f + 2.7f, 8, 1.6f ); Glow( 9.6f, 3.6f, fc - .5f, 8, 1.4f ); Glow( 13, 5.6f, fc - .4f, 8, 1.4f ); Glow( 17.6f, 6.2f, fc - .5f, 8, 1.5f ); Glow( 23.3f, 4.4f, g + 2.4f, 8, 1.4f ); Glow( 9.6f, 5, c2 - .4f, 9, 1.5f ); Glow( 17.4f, 5, c2 - .4f, 9, 1.5f );
	Bed2D( .1f, 6.9f, .3f, 1.42f ); Bed2D( 7.2f, 11.5f, -1.1f, -.08f ); Bed2D( 15.5f, 19.8f, -1.1f, -.08f ); foreach ( float x in new[] { .8f, 2.2f, 3.6f, 5, 6.3f } ) { Shrub( x, .85f, .8f ); Flowers( x + .6f, .6f ); } foreach ( float x in new[] { 7.8f, 9.2f, 10.6f, 16.2f, 17.6f, 19 } ) { Shrub( x, -.6f, .8f ); Flowers( x + .6f, -.85f ); } trim = "white";
	// a lived-in outside: mat and pots at the doors, things on the patio, things that lean where they are used
	K( "mat_door:grey", 13.5f, -.45f, f, -90, 0, 0, false ); K( "planter_square:grey", 12.45f, -.5f, f, 0 ); K( "planter_square:grey", 14.55f, -.5f, f, 0 ); K( "grill_gas:steel", 16.5f, 10.5f, f - .02f, 90 ); K( "planter_bowl", 1.0f, 12.6f, f - .02f, 0 ); K( "planter_bowl", 19.2f, 12.6f, f - .02f, 0 ); K( "plant_fig:slate", 6.4f, 2.35f, f, 0 ); K( "plant_palm:blue", 6.3f, 8.65f, f, 0 ); K( "bookcase_wide:dark", 6.79f, 5.6f, f, 180 ); K( "lamp_floor_reading", 1.15f, 3.1f, f, 0 ); K( "coat_stand", 11.8f, .65f, f, 90 ); K( "mirror_arch", 11.402f, 3.7f, f, 0, .002f, 0, false ); K( "dresser_legs", 11.72f, 6.7f, f, 0 ); K( "lamp_table_vase:sage", 11.7f, 6.3f, f + .74f, 0, 0, 0, false ); K( "bicycle_road", 20.4f, 1.9f, g, 90 ); K( "bicycle_cruiser:foam", 26.15f, 2.0f, g, -90 );
}
Close();

// ================================================================ 3. Craftsman bungalow, lightly furnished
Open( "Bungalow 26", new Vector3( -893, 669, 75 ), 0 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; sofa=sofa_club; low=table_coffee_plank:blue; pic=picture_hills:autumn; fridge=fridge_retro:cream; cooker=cooker_enamel; basin=basin_pedestal:cream; bed2=bed_divan_double; bath=bathtub_panel:oak; mirror=mirror_plain:dark; flat=light_flush:white light_flush_drum:cream light_schoolhouse:white; curt=curtain_half:rust; curtl=curtain_tied:wine; rug=rug_border; porch=light_wall_lantern:white; bench=bench_plank:red" );
{
	trim = "cream"; float f = FF, p = f + 2.72f, k = .42f, o = .7f, zt = p + .17f, ze = zt - k * o, W = 9, y0 = 2.4f, D = 12.4f, zr = zt + k * 4.5f, r = .55f;
	Hole( "F", true, y0, y0 + .2f, 3.7f, 4.8f, f, f + 2.12f, 1, 1, "wooden_door_01e", null, 90, new Color( .5f, .2f, .1f ) ); Hole( "W", true, y0, y0 + .2f, .9f, 2.9f, f + .7f, f + 2.1f, 2, 0, "grid", "curtA" ); Hole( "W", true, y0, y0 + .2f, 5.9f, 8, f + .7f, f + 2.1f, 2, 0, "grid", "curtA" ); Hole( "W", false, 0, .2f, 4.4f, 6.2f, f + .8f, f + 2.1f, 2, 0, "grid" ); Hole( "W", false, 0, .2f, 8.8f, 10, f + 1.05f, f + 2.1f, 1, 0, "grid" ); Hole( "W", true, D, D - .2f, 2, 3.4f, f + 1.05f, f + 2.1f, 2 ); Hole( "F", true, D, D - .2f, 3.95f, 5.0f, f, f + 2.12f, 1, 1, "wooden_door_01a" ); Hole( "W", true, D, D - .2f, 6.2f, 7.8f, f + .8f, f + 2.1f, 2, 0, "grid" ); Hole( "W", false, W, W - .2f, 3.8f, 5, f + .8f, f + 2.1f, 1, 0, "grid" ); Hole( "W", false, W, W - .2f, 8, 8.7f, f + 1.4f, f + 2.1f );
	Hole( "O", false, 5.2f, 5.32f, 6.14f, 7.2f, f, f + 2.1f ); Hole( "O", true, 7.22f, 7.34f, 1.4f, 3.4f, f, f + 2.2f ); Hole( "D", true, 6.12f, 6, 5.6f, 6.65f, f, f + 2.1f, 1, 0, "wooden_door_01a" ); Hole( "D", true, 7.22f, 7.34f, 5.6f, 6.65f, f, f + 2.1f, 1, 0, "wooden_door_01a" ); Hole( "D", false, 5.2f, 5.32f, 9.5f, 10.55f, f, f + 2.1f, 1, 0, "wooden_door_01a" ); Fit( false );
	Room( .2f, y0 + .2f, 5.2f, 7.22f, f, 2.6f, "wGreen", "oak" ); Room( .2f, 7.34f, 5.2f, D - .2f, f, 2.6f, "wWarm", "tile" ); Room( 5.32f, y0 + .2f, W - .2f, 6, f, 2.6f, "wWarm", "carpet" ); Room( 5.32f, 6.12f, W - .2f, 7.22f, f, 2.6f, "wGreen", "oak" ); Room( 5.32f, 7.34f, W - .2f, 9.2f, f, 2.6f, "tile", "tile" ); Room( 5.32f, 9.32f, W - .2f, D - .2f, f, 2.6f, "wBlue", "carpetB" );
	foreach ( var (ax, c, n, a, b) in new[] { (true, y0, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, y0, D), (false, W, 1, y0, D) } ) { Skin( "forest", WD, "lap", ax, c, n, a, b, f - .06f, p ); foreach ( var (s0, s1) in ax && n > 0 ? new[] { (a, 3.6f), (5.4f, b) } : new[] { (a, b) } ) Plinth( BRICK_A, ax, c, n, s0, s1, f - .05f, .02f ); } foreach ( var (c, n) in new[] { (y0, -1), (D, 1) } ) { Skin( "mustard", PL, "batten", true, c, n, 0, W, p, p + k * 4.5f, (0, W, p, k * 4.5f) ); In( trim, () => Wb( WD, true, c, n, 0, W, 0, .05f, p - .1f, p + .08f ) ); } foreach ( float x in new[] { 0f, W } ) foreach ( float y in new[] { y0, D } ) Corner( x, y, x < 1 ? -1 : 1, y < 5 ? -1 : 1, f - .06f, p - .1f );
	Slope( "roofC", ROOF, 0, 0, 1, 0, zt, k, -o, y0 - r, 4.5f, y0 - r, 4.5f, D + r, -o, D + r ); Slope( "roofC", ROOF, W, 0, -1, 0, zt, k, 4.5f, y0 - r, W + o, y0 - r, W + o, D + r, 4.5f, D + r ); Eave( false, 0, -1, y0 - r, D + r, o, ze, y0 - r, D + r, y0 + .3f, D - .3f ); Eave( false, W, 1, y0 - r, D + r, o, ze, y0 - r, D + r, D - .3f ); foreach ( float y in new[] { y0 - r, D + r } ) { Rake( new( -o, y, ze ), new( 4.5f, y, zr ) ); Rake( new( 4.5f, y, zr ), new( W + o, y, ze ) ); } Ridge( "roofC", new( 4.5f, y0 - r, zr ), new( 4.5f, D + r, zr ), k );
	foreach ( float y in new[] { y0, D } ) foreach ( float x in new[] { .2f, 2.4f, 4.5f, 6.6f, 8.8f } ) { float z = zt - .2f + k * (4.5f - MathF.Abs( x - 4.5f )); int n = y < 5 ? -1 : 1; In( trim, () => { Bx( WD, x - .05f, x + .05f, y, y + n * (r - .04f), z - .16f, z - .03f ); Cap( PL, new( x, y + n * .03f, z - .5f ), new( x, y + n * .42f, z - .12f ), .08f, .08f ); } ); }
	// porch: lower offset gable on tapered posts and brick piers
	float px0 = 2.7f, px1 = 9, pm = 5.85f, ph = 3.15f, pp = f + 2.42f, pt = pp + .17f, pz = pt + k * ph; In( "walk", () => Bx( SLAB, px0, px1, 0, y0, .28f, f ) ); In( "natural", () => { Bx( BRICK_A, px0 + .05f, px1 - .05f, .05f, y0, 0, .28f ); foreach ( float x in new[] { px0 + .3f, 5.0f, px1 - .3f } ) Bx( BRICK_A, x - .28f, x + .28f, .02f, .58f, 0, f + .85f ); Bx( BRICK_A, 5.28f, px1 - .58f, .2f, .4f, f, f + .7f ); } ); In( "kerb", () => { foreach ( float x in new[] { px0 + .3f, 5.0f, px1 - .3f } ) Bx( CC, x - .33f, x + .33f, -.03f, .63f, f + .85f, f + .92f ); Bx( CC, 5.28f, px1 - .58f, .16f, .44f, f + .7f, f + .76f ); } );
	In( trim, () => { foreach ( float x in new[] { px0 + .3f, 5.0f, px1 - .3f } ) { Vector3 V( int i, float q, float z ) => new( x + (i is 0 or 3 ? -q : q), .3f + (i < 2 ? -q : q), z ); int s = faces.Count; for ( int i = 0; i < 4; i++ ) { int j = (i + 1) % 4; Quad( WD, V( i, .21f, f + .92f ), V( j, .21f, f + .92f ), V( j, .13f, pp - .3f ), V( i, .13f, pp - .3f ) ); } WUv( s ); Bx( WD, x - .18f, x + .18f, .12f, .48f, pp - .3f, pp - .22f ); } Bx( WD, px0, px1, .18f, .42f, pp - .22f, pp + .02f ); foreach ( float x in new[] { px0, px1 - .2f } ) Bx( WD, x, x + .2f, .42f, y0, pp - .22f, pp + .02f ); Bx( PL, px0 + .2f, px1 - .2f, .42f, y0, pp - .1f, pp - .08f ); } );
	Skin( "mustard", PL, "batten", true, .2f, -1, px0, px1, pp, pp + k * ph, (px0, px1, pp, k * ph) ); Slope( "roofC", ROOF, px0, 0, 1, 0, pt, k, px0 - .45f, -.35f, pm, -.35f, pm, y0, px0 - .45f, y0 ); Slope( "roofC", ROOF, px1, 0, -1, 0, pt, k, pm, -.35f, px1 + .45f, -.35f, px1 + .45f, y0, pm, y0 ); float pe = pt - k * .45f; Eave( false, px0, -1, -.35f, y0 - .02f, .45f, pe, -.35f, y0 - .02f, .45f ); Eave( false, px1, 1, -.35f, y0 - .6f, .45f, pe, -.35f, y0 - .02f, .6f ); Rake( new( px0 - .45f, -.35f, pe ), new( pm, -.35f, pz ) ); Rake( new( pm, -.35f, pz ), new( px1 + .45f, -.35f, pe ) ); Ridge( "roofC", new( pm, -.35f, pz ), new( pm, y0, pz ), k );
	Steps( 3.35f, 4.7f, 0, f, LAWN ); Porch( 3.4f, y0, -90, f ); P( "bench_plastic", 6.9f, 2.0f, f, -90, .85f ); In( "walk", () => Bx( SLAB, 3.8f, 5.2f, D, D + 1, 0, f ) ); Steps( 3.8f, 5.2f, D + 1, f, LAWN, 1 ); Porch( 5.25f, D, 90, f ); Chimney( BRICK_A, -.55f, 0, 6.6f, 7.7f, 0, zr + .3f );
	P( SOFA1, .7f, 5.3f, f, 0 ); P( LOWT, 1.95f, 5.3f, f + .012f, 0, .9f ); RugAt( 1.2f, 3.1f, 4.1f, 6.5f, f ); P( PIC2, .205f, 3.6f, f + 1.6f, 0, 1.3f, false ); Bulb( 2.7f, 4.8f, f + 2.6f ); Bulb( 2.7f, 9.7f, f + 2.6f ); Bulb( 7, 4.3f, f + 2.6f ); Bulb( 7, 6.65f, f + 2.6f ); Bulb( 7, 8.3f, f + 2.6f ); Bulb( 7, 10.7f, f + 2.6f ); Glow( 4.4f, 5.4f, f + 2.2f, 8, 1.5f ); Glow( 4.4f, 9.9f, f + 2.2f, 8, 1.5f );
	Units( "sage", "top", true, D - .2f, -1, .2f, 3.7f, f, 2.7f ); Units( "sage", "top", false, .2f, 1, 8.7f, 11.57f, f ); P( "old_cooker", .6f, 8.28f, f, 0 ); Splash( true, D - .2f, -1, .2f, 3.7f, f, .15f ); Splash( false, .2f, 1, 7.9f, D - .2f, f, .15f ); Uppers( "sage", false, .2f, 1, 7.85f, 8.65f, f ); Uppers( "sage", false, .2f, 1, 10.15f, 11.8f, f ); P( "fridge", 4.85f, 8.0f, f, 180, .8f );
	Bed( false, W - .2f, -1, 3.55f, 1.4f, f ); Bathroom( 7.8f, 7.82f, 0, 8.26f, 8.75f, 180, 5.95f, 9.19f, -90, f ); Meter( -.03f, 11.4f, 180, f ); Condenser( 7.4f, D + .8f, 90 ); Bed2D( .1f, 2.6f, 1.4f, y0 - .05f ); foreach ( float x in new[] { .6f, 1.4f, 2.2f } ) { Shrub( x, 1.9f, .7f ); Flowers( x + .3f, 1.6f ); } trim = "white";
	// a lived-in outside: mat and pots at the doors, things on the patio, things that lean where they are used
	K( "mat_door:green", 4.25f, y0 - .35f, f, -90, 0, 0, false ); K( "pot_belly:dark", 5.15f, 1.95f, f, 0 ); K( "chair_log", 8.1f, 1.5f, f, -90 ); K( "bookcase_ladder", .42f, 6.8f, f, 0 ); K( "lamp_floor_tripod:walnut", .6f, 3.75f, f, 0 ); K( "armchair_club", 3.1f, 3.35f, f, 125 ); K( "bench_shoes:walnut", 5.0f, 4.6f, f, 180 ); K( "table_pedestal:black", 2.6f, 9.6f, f, 0 ); foreach ( var (x, y, t) in new[] { (1.95f, 9.6f, 0f), (3.25f, 9.65f, 178f) } ) K( "chair_ladder:red", x, y, f, t ); K( "wardrobe_panel:walnut", 8.12f, 5.62f, f, -90 ); K( "table_garden_slat:grey", 3.2f, 16.6f, LAWN, 90 ); foreach ( var (x, y, t) in new[] { (2.75f, 15.9f, 90f), (3.6f, 15.95f, 95f), (3.2f, 17.35f, -90f) } ) K( "chair_ladderback:green", x, y, LAWN, t ); K( "yard_line_long:green", 3.6f, 20.4f, LAWN, 90 ); K( "yard_compost", 7.6f, 20.9f, LAWN, -90 ); K( "hose_reel", 8.6f, D, LAWN + .85f, 90, 0, 0, false );
}
Close();

// ================================================================ 4. Mid-century house with a rising roof and carport, empty
Open( "Mid-century house 22", new Vector3( -805, 643, 75 ), 180 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; cooker=cooker_enamel:black; basin=basin_cabinet; bath=bathtub_panel:oak; mirror=mirror_round:brass; flat=light_flush:white light_flush_drum:cream light_schoolhouse:white; porch=light_wall_globe:black; gchair=chair_rope_round" );
{
	trim = "bronze"; float f = FF, p = f + 2.72f, k = .15f, W = 15, D = 7.4f, zt = p + .17f; float Zw( float y ) => p + k * (D - y);
	Hole( "W", true, 0, .2f, .7f, 5.1f, f + .1f, f + 2.7f, 4, 0, "fixed" ); Hole( "F", true, 0, .2f, 5.8f, 6.9f, f, f + 2.12f, 1, 1, "wooden_door_01c", null, 90, new Color( .75f, .38f, .08f ) ); Hole( "W", true, 0, .2f, 8.4f, 10.4f, f + 1.2f, f + 2.3f, 2, 0, "fixed" ); Hole( "W", true, 0, .2f, 12.2f, 14.2f, f + 1.2f, f + 2.3f, 2, 0, "fixed" ); Hole( "W", false, 0, .2f, 1.2f, 3.6f, f + .1f, f + 2.5f, 2, 0, "fixed" ); Hole( "S", true, D, D - .2f, 1.2f, 3.8f, f, f + 2.12f );
	Hole( "F", true, D, D - .2f, 5.3f, 6.35f, f, f + 2.12f, 1, 0, "wooden_door_01c" ); Hole( "W", true, D, D - .2f, 8, 9, f + 1.4f, f + 2.1f ); Hole( "W", true, D, D - .2f, 11, 13.4f, f + .8f, f + 2.1f, 2, 0, "fixed" );
	Hole( "O", true, 4.4f, 4.52f, 2.2f, 4.2f, f, f + 2.25f ); Hole( "O", false, 7.2f, 7.32f, 3.24f, 4.3f, f, f + 2.25f ); Hole( "D", false, 4.6f, 4.72f, 5.1f, 6.15f, f, f + 2.1f ); Hole( "D", true, 3.22f, 3.1f, 9.9f, 10.95f, f, f + 2.1f, 1, 1 ); Hole( "D", true, 3.22f, 3.1f, 11.8f, 12.85f, f, f + 2.1f ); Hole( "D", true, 4.32f, 4.44f, 7.6f, 8.65f, f, f + 2.1f ); Hole( "D", true, 4.32f, 4.44f, 10.1f, 11.15f, f, f + 2.1f ); Fit( false );
	Room( .2f, .2f, 7.2f, 4.4f, f, 3, "wWhite", "oak" ); Room( .2f, 4.52f, 4.6f, D - .2f, f, 2.6f, "wWhite", "tile" ); Room( 4.72f, 4.52f, 7.2f, D - .2f, f, 2.6f, "wWhite", "tile" ); Room( 7.32f, 3.22f, W - .2f, 4.32f, f, 2.6f, "wWhite", "oak" ); Room( 7.32f, .2f, 11.2f, 3.1f, f, 2.6f, "wWhite", "carpet" ); Room( 11.32f, .2f, W - .2f, 3.1f, f, 2.6f, "wWhite", "carpet" ); Room( 7.32f, 4.44f, 9.7f, D - .2f, f, 2.6f, "tile", "tile" ); Room( 9.82f, 4.44f, W - .2f, D - .2f, f, 2.6f, "wWhite", "carpet" );
	// cedar boarding, a brick flank, walls rising to the street
	Skin( "cedar", FW, "lap", true, 0, -1, 0, 7.6f, f - .06f, Zw( 0 ) ); Skin( "natural", BRICK_B, "flat", true, 0, -1, 7.6f, W, 0, Zw( 0 ) ); Skin( "cedar", FW, "lap", true, D, 1, 0, W, f - .06f, p ); foreach ( var (c, n) in new[] { (0f, -1), (W, 1) } ) { string bk = n < 0 ? "cedar" : "natural", mt = n < 0 ? FW : BRICK_B; Skin( bk, mt, n < 0 ? "lap" : "flat", false, c, n, 0, D, n < 0 ? f - .06f : 0, p ); In( bk, () => { var q = new[] { new Vector3( c, 0, p ), new Vector3( c, D, p ), new Vector3( c, 0, Zw( 0 ) ) }; int i = faces.Count; Face( mt, n > 0 ? q : q.Reverse().ToArray() ); if ( n < 0 ) WUv( i ); } ); }
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, 5.2f), (true, 0f, -1, 7.4f, 7.6f), (true, D, 1, 0f, 1f), (true, D, 1, 4.0f, 5.1f), (true, D, 1, 6.6f, W), (false, 0f, -1, 0f, D) } ) Plinth( CC, ax, c, n, a, b, f - .05f );
	float o = 1.1f, rk = .7f; Slope( "roofD", FLATROOF, 0, D, 0, -1, zt, k, -rk, -o, W + rk, -o, W + rk, D + .6f, -rk, D + .6f ); In( trim, () => { float zf = zt + k * (D + o), zb = zt - k * .6f; Bx( WD, -rk - .02f, W + rk + .02f, -o - .03f, -o, zf - .24f, zf + .02f ); foreach ( float x in new[] { -rk, W + rk } ) Cap( PL, new( x, -o, zf - .11f ), new( x, D + .6f, zb - .11f ), .04f, .25f ); } ); Eave( true, D, 1, -rk, W + rk, .6f, zt - k * .6f, -.01f, 0, .4f, W - .4f );
	In( "cedar", () => { for ( float x = .3f; x < W; x += 1.8f ) Cap( FW, new( x, -o + .05f, Zw( -o ) - .08f ), new( x, .1f, Zw( .1f ) - .08f ), .09f, .16f ); } ); Chimney( BRICK_B, 6.5f, 7.6f, 1.6f, 2.4f, f + 3.05f, zt + 2.2f );
	// carport with store room
	float cx = 19.2f, cz = f + 2.35f; In( "bronze", () => { foreach ( float y in new[] { .9f, 3.6f } ) Bx( WD, cx - .16f, cx - .04f, y, y + .12f, .1f, cz ); Bx( WD, W, cx + .1f, .4f, .46f, cz, cz + .3f ); Bx( WD, W, cx + .1f, D + .1f, D + .16f, cz, cz + .3f ); Bx( WD, cx + .1f, cx + .16f, .4f, D + .16f, cz, cz + .3f ); } ); In( "white", () => Bx( PL, W, cx + .1f, .46f, D + .1f, cz + .02f, cz + .05f ) ); In( "roofB", () => Bx( FLATROOF, W, cx + .1f, .46f, D + .1f, cz + .05f, cz + .27f ) ); In( "cedar", () => { for ( float y = 1; y < D; y += 1.1f ) Bx( FW, W, cx + .1f, y, y + .08f, cz - .12f, cz + .02f ); } );
	In( "walk", () => Bx( SLAB, W + .05f, cx, .4f, D, 0, .22f ) ); Hole( "D", true, 5.4f, 5.6f, 16.4f, 17.5f, .22f, 2.33f, 1, 0, "wooden_door_01c", null, 0 ); Fit( false ); Skin( "cedar", FW, "lap", true, 5.4f, -1, W, cx, .22f, cz ); Skin( "cedar", FW, "lap", false, cx, 1, 5.4f, D, .1f, cz ); Skin( "cedar", FW, "lap", true, D, 1, W, cx, .1f, cz ); Room( W + .02f, 5.6f, cx - .1f, D - .1f, .225f, 2.4f, "wGrey", "conc" ); Bulb( 17, 6.4f, 2.625f );
	In( "walk", () => Bx( SLAB, 5.3f, 7.4f, -1.8f, 0, 0, f ) ); Steps( 5.3f, 7.4f, -1.8f, f, LAWN ); Porch( 7.15f, 0, -90, f ); In( "walk", () => { Bx( SLAB, .6f, 5, D, D + 3.6f, 0, .24f ); Bx( SLAB, 1, 4, D, D + .7f, 0, f ); Bx( SLAB, 5.1f, 6.6f, D, D + .9f, 0, f ); } ); Steps( 5.1f, 6.6f, D + .9f, f, LAWN, 1 );
	Units( "cedar", "topB", false, .2f, 1, 4.6f, 7.2f, f, 5.9f ); Units( "cedar", "topB", true, 4.52f, 1, .85f, 1.7f, f ); P( "old_cooker", 4.2f, 6.75f, f, 180 ); Splash( false, .2f, 1, 4.52f, 7.2f, f ); Uppers( "cedar", false, .2f, 1, 4.6f, 7.2f, f ); P( "washingmachine", 6.73f, 6.6f, f, 180 ); Bathroom( 8.6f, 6.72f, 0, 9.15f, 5.75f, 180, 9.69f, 4.92f, 180, f );
	Bulb( 2.6f, 2.2f, f + 3 ); Bulb( 5.9f, 2.4f, f + 3 ); Bulb( 2.4f, 5.9f, f + 2.6f ); Bulb( 5.9f, 5.7f, f + 2.6f ); Bulb( 11, 3.77f, f + 2.6f ); Bulb( 9.2f, 1.6f, f + 2.6f ); Bulb( 13, 1.6f, f + 2.6f ); Bulb( 8.5f, 5.6f, f + 2.6f ); Bulb( 12.4f, 5.8f, f + 2.6f ); Glow( 3.2f, 3.6f, f + 2.4f, 8, 1.5f ); Glow( 9.3f, 3.77f, f + 2.3f, 8, 1.5f ); Glow( 14, 3.9f, f + 2.3f, 7, 1.4f );
	Meter( W + .02f, 3.2f, 0, f ); Condenser( 9.6f, D + .8f, 90 ); Bed2D( .1f, 5.1f, -1.2f, -.08f ); Bed2D( 7.8f, 14.8f, -1, -.05f ); foreach ( float x in new[] { .7f, 2, 3.3f, 4.6f, 8.4f, 10, 11.6f, 13.2f, 14.4f } ) { if ( x < 6 ) P( "grass_clump_b", x, -.7f, .14f, R( 0, 360 ), .45f, false ); else Shrub( x, -.55f, .7f ); Flowers( x + .5f, -.75f ); } trim = "white";
	// a lived-in outside: mat and pots at the doors, things on the patio, things that lean where they are used
	K( "mat_door", 6.35f, -.4f, f, -90, 0, 0, false ); K( "pot_tall", 5.6f, -.45f, f, 0 ); K( "firepit_bowl", 2.6f, 14.4f, LAWN, 0 ); foreach ( var (x, y, t) in new[] { (1.1f, 14.5f, 0f), (3.0f, 15.9f, -105f), (4.1f, 14.1f, 172f) } ) K( "chair_adirondack:turq", x, y, LAWN, t ); K( "bicycle_road:black", 18.55f, 4.4f, .22f, 90 ); K( "bench_potting:teak", 15.35f, 6.6f, .225f, 0 );
}
Close();

// ================================================================ 5. Dutch colonial with a gambrel roof, empty
Open( "Gambrel house 24", new Vector3( -834, 642.5f, 75 ), 180 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; cooker=cooker_enamel:cream; basin=basin_pedestal; bath=bathtub_panel:sage; mirror=mirror_plain:white; flat=light_flush:white light_flush_drum:cream light_schoolhouse:white; porch=light_wall_lantern:white" );
{
	float f = FF, fc = f + 2.6f, f2 = f + 2.9f, p = f + 2.72f, W = 9.6f, D = 8.4f, kn = 1.3f, k1 = 2.1f, k2 = .45f, r = .3f, zt = p + .17f, zk = zt + k1 * kn, zr = zk + k2 * 2.9f, d0 = 2.3f, d1 = 6.3f, dy = .5f, dz = f2 + 2.5f + .12f, dk = .2f, u2 = f2 + 2.45f;
	Hole( "F", true, 0, .2f, 1.3f, 2.4f, f, f + 2.12f, 1, 1, "wooden_door_01b", null, 102, new Color( .12f, .12f, .13f ) ); Hole( "W", true, 0, .2f, 3.2f, 5, f + .7f, f + 2.1f, 2, 0, "grid" ); Hole( "W", true, 0, .2f, 6.8f, 8.6f, f + .7f, f + 2.1f, 2, 0, "grid" ); Hole( "W", false, W, W - .2f, 5.7f, 6.8f, f + 1.05f, f + 2.1f, 1, 0, "grid" ); Hole( "W", false, W, W - .2f, 3.4f, 5, f2 + .6f, f2 + 2, 2, 0, "grid" ); Hole( "W", false, 0, .2f, 4.6f, 5.6f, f2 + .8f, f2 + 2, 1, 0, "grid" ); Hole( "W", false, 0, .2f, 7.3f, 7.9f, f + 1.4f, f + 2.1f );
	Hole( "S", true, D, D - .2f, 3.1f, 5.5f, f, f + 2.12f ); Hole( "W", true, D, D - .2f, 6.8f, 8.2f, f + 1.05f, f + 2.1f, 2, 0, "grid" ); Hole( "W", true, dy, dy + .2f, 2.9f, 5.7f, f2 + 1.05f, f2 + 2.1f, 3, 0, "grid" ); Hole( "W", true, D - dy, D - dy - .2f, 3.6f, 5, f2 + 1.1f, f2 + 2.1f, 2, 0, "grid" );
	Hole( "O", false, 2.65f, 2.77f, 2.4f, 4, f, f + 2.2f ); Hole( "O", false, 2.65f, 2.77f, 5.75f, 6.8f, f, f + 2.1f ); Hole( "D", true, 6.88f, 7, 1.2f, 2.25f, f, f + 2.1f, 1, 1 ); Hole( "O", true, 4.4f, 4.52f, 6.4f, 8f, f, f + 2.2f );
	Hole( "O", false, 2.4f, 2.52f, 3.95f, 5.01f, f2, f2 + 2.1f ); Hole( "D", true, 3.93f, 3.81f, 4.9f, 5.95f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", true, 5.03f, 5.15f, 4.9f, 5.95f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, 6.08f, 6.2f, 3.95f, 5.01f, f2, f2 + 2.1f ); Fit( false );
	Room( .2f, .2f, 2.65f, 6.88f, f, 2.6f, "wWhite", "oak", null ); Room( .2f, 7, 2.65f, 8.2f, f, 2.6f, "wGrey", "tile" ); Room( 2.77f, .2f, 9.4f, 4.4f, f, 2.6f, "wWhite", "oak" ); Room( 2.77f, 4.52f, 9.4f, 8.2f, f, 2.6f, "wWhite", "tile" );
	Room( .2f, 1.45f, 2.4f, 6.95f, f2, 2.45f, "wWhite", null ); Room( 2.52f, .7f, 6.08f, 3.81f, f2, 2.45f, "wWhite", "carpet" ); Room( 2.52f, 3.93f, 6.08f, 5.03f, f2, 2.45f, "wWhite", "oak" ); Room( 2.52f, 5.15f, 6.08f, 7.7f, f2, 2.45f, "tile", "tile" ); Room( 6.2f, 1.45f, 9.4f, 6.95f, f2, 2.45f, "wWhite", "carpet" );
	Stair( .2f, 1.47f, 2.0f, f, f2, fc, 16, .25f, 1 ); Well( .2f, 1.47f, 1.75f, 5.75f, fc, f2, 1 ); Sheet( "ceiling", PL, false, fc, .2f, 2.65f, .2f, 6.88f, .2f, 1.47f, 1.75f, 5.75f ); Sheet( "natural", OAK, true, f2, .2f, 2.4f, 1.45f, 6.95f, .2f, 1.47f, 1.75f, 5.75f );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, W), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D), (false, W, 1, 0f, D) } ) Skin( "natural", BRICK_A, "flat", ax, c, n, a, b, 0, p );
	foreach ( var (c, n) in new[] { (0f, -1), (W, 1) } ) { Skin( "slate", WD, "lap", false, c, n, 0, D, p, p + k1 * kn, (0, D, p, k1 * D / 2) ); Skin( "slate", WD, "lap", false, c, n, kn, D - kn, p + k1 * kn, p + k1 * kn + k2 * 2.9f, (kn, D - kn, p + k1 * kn, k2 * 2.9f) ); In( "white", () => Wb( WD, false, c, n, 0, D, 0, .05f, p - .12f, p + .06f ) ); }
	foreach ( int s in new[] { 0, 1 } )
	{   // steep and shallow slopes with a long shed dormer, front and back
		float Y( float y ) => s == 0 ? y : D - y; int up = s == 0 ? 1 : -1, n = -up; Slope( "roofE", ROOF, 0, Y( 0 ), 0, up, zt, k1, -r, Y( -.12f ), d0, Y( -.12f ), d0, Y( kn ), -r, Y( kn ) ); Slope( "roofE", ROOF, 0, Y( 0 ), 0, up, zt, k1, d1, Y( -.12f ), W + r, Y( -.12f ), W + r, Y( kn ), d1, Y( kn ) ); Slope( "roofE", ROOF, 0, Y( 0 ), 0, up, zt, k1, d0, Y( -.12f ), d1, Y( -.12f ), d1, Y( dy ), d0, Y( dy ) ); Slope( "roofE", ROOF, 0, Y( kn ), 0, up, zk, k2, -r, Y( kn ), d0, Y( kn ), d0, Y( 4.2f ), -r, Y( 4.2f ) ); Slope( "roofE", ROOF, 0, Y( kn ), 0, up, zk, k2, d1, Y( kn ), W + r, Y( kn ), W + r, Y( 4.2f ), d1, Y( 4.2f ) );
		float zd = dz + .17f, meet = (zd - dk * dy - zk + k2 * kn) / (k2 - dk); Slope( "roofE", ROOF, 0, Y( dy ), 0, up, zd, dk, d0 - .25f, Y( dy - .35f ), d1 + .25f, Y( dy - .35f ), d1 + .25f, Y( meet ), d0 - .25f, Y( meet ) ); Slope( "roofE", ROOF, 0, Y( kn ), 0, up, zk, k2, d0, Y( meet ), d1, Y( meet ), d1, Y( 4.2f ), d0, Y( 4.2f ) ); Eave( true, Y( dy ), n, d0 - .25f, d1 + .25f, .35f, zd - dk * .35f, d0 - .25f, d1 + .25f ); foreach ( float x in new[] { d0 - .25f, d1 + .25f } ) Rake( new( x, Y( dy - .35f ), zd - dk * .35f ), new( x, Y( meet ), zd + dk * (meet - dy) ) );
		Skin( "slate", WD, "lap", true, Y( dy ), n, d0, d1, zt + k1 * dy - .05f, dz ); foreach ( var (x, q) in new[] { (d0, -1), (d1, 1) } ) In( "slate", () => { var v = new Vector3[] { new( x, Y( dy ), zt + k1 * dy - .1f ), new( x, Y( kn ), zk - .1f ), new( x, Y( meet ), zk + k2 * (meet - kn) - .1f ), new( x, Y( dy ), dz + .02f ) }; int i = faces.Count; bool flip = (q > 0) != (s == 0); Face( WD, flip ? v.Reverse().ToArray() : v ); WUv( i ); } ); Corner( d0, Y( dy ), -1, n, zt + k1 * dy, dz ); Corner( d1, Y( dy ), 1, n, zt + k1 * dy, dz );
		Eave( true, Y( 0 ), n, -r, W + r, .14f, zt - k1 * .12f, -r, W + r, .25f, W - .25f ); foreach ( float x in new[] { -r, W + r } ) { Rake( new( x, Y( -.12f ), zt - k1 * .12f ), new( x, Y( kn ), zk ) ); Rake( new( x, Y( kn ), zk ), new( x, Y( 4.2f ), zr ) ); }
	}
	Ridge( "roofE", new( -r, 4.2f, zr ), new( W + r, 4.2f, zr ), k2 ); Chimney( BRICK_A, W, W + .62f, 2.0f, 2.9f, 0, zr + .7f );
	In( "walk", () => Bx( SLAB, .8f, 2.75f, -1.3f, 0, 0, f ) ); Steps( .8f, 2.75f, -1.3f, f, LAWN ); Hood( 1.85f, 0, f + 2.55f, 2, true, "roofE" ); Porch( .97f, 0, -90, f ); In( "walk", () => { Bx( SLAB, 2.9f, 5.7f, D, D + .7f, 0, f ); Bx( SLAB, 1.4f, 7.4f, D + .3f, D + 3.8f, 0, .2f ); } ); Porch( 2.85f, D, 90, f );
	Units( "cabA", "top", true, 8.2f, -1, 6.4f, 9.4f, f, 7.5f ); Units( "cabA", "top", false, 9.4f, -1, 5.55f, 7.55f, f ); P( "old_cooker", 9.0f, 5.1f, f, 180 ); Splash( true, 8.2f, -1, 6.4f, 9.4f, f, .15f ); Splash( false, 9.4f, -1, 4.7f, 8.2f, f, .15f ); Uppers( "cabA", false, 9.4f, -1, 6.95f, 7.85f, f ); P( WC, .75f, 7.6f, f, 0 ); P( SINK, 2.34f, 8.19f, f, -90, .75f ); Bathroom( 3.0f, 6.68f, 90, 3.95f, 7.16f, -90, 5.4f, 7.69f, -90, f2 );
	Bulb( 1.8f, 1.1f, fc ); Bulb( 1.8f, 6.3f, fc ); Bulb( 4.4f, 2.4f, fc ); Bulb( 7.6f, 2.4f, fc ); Bulb( 6, 6.4f, fc ); Bulb( 1.3f, 7.6f, fc ); Bulb( 1.8f, 4.5f, u2 ); Bulb( 4.3f, 2.3f, u2 ); Bulb( 4.3f, 4.5f, u2 ); Bulb( 4.4f, 6.2f, u2 ); Bulb( 7.8f, 4.2f, u2 ); Glow( 4.2f, 3.4f, fc - .4f, 8, 1.5f ); Glow( 5.4f, 6.2f, fc - .4f, 7, 1.4f ); Glow( 4.3f, 4.5f, u2 - .4f, 8, 1.5f );
	Meter( -.03f, 3, 180, f ); Condenser( 8.6f, D + .8f, 90 ); Bed2D( 3.05f, 9.4f, -1, -.05f ); foreach ( float x in new[] { 3.4f, 4.8f, 6.2f, 7.6f, 9 } ) { Shrub( x, -.55f, .75f ); Flowers( x + .6f, -.8f ); }
	// a lived-in outside: mat and pots at the doors, things on the patio, things that lean where they are used
	K( "mat_door:red", 1.85f, -.4f, f, -90, 0, 0, false ); K( "pot_belly", 1.1f, -.95f, f, 0 ); K( "table_garden_slat:white", 4.4f, 10.6f, .2f, 90 ); foreach ( var (x, y, t) in new[] { (3.95f, 9.9f, 90f), (4.9f, 9.85f, 86f), (4.4f, 11.35f, -92f) } ) K( "chair_bistro:white", x, y, .2f, t ); K( "planter_trough:rust", 6.7f, 11.9f, .2f, 90 ); K( "kennel_dog:blue", 8.0f, 14.2f, LAWN, 200 );
}
Close();

// ================================================================ street, plots, gardens and the pocket park (world x and y)
Open( "Street and gardens", new Vector3( 0, 0, 75 ), 0 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; gchair=chair_rope_round" );
var roadDoc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ).RootElement.EnumerateArray().ToList();
System.Text.Json.JsonElement Get( System.Text.Json.JsonElement e, string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
int at0 = roadDoc.FindIndex( e => Get( e, "id" ).GetString() == "alder" ); var lane = Get( roadDoc[at0], "pts" ).EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).Where( q => q.x < -780 ).OrderBy( q => q.x ).ToArray(); float lift = at0 * .003f;
float Yc( float x ) { if ( x <= lane[0].x ) return lane[0].y; for ( int i = 1; i < lane.Length; i++ ) if ( x <= lane[i].x ) return MathX.Lerp( lane[i - 1].y, lane[i].y, (x - lane[i - 1].x) / (lane[i].x - lane[i - 1].x) ); return lane[^1].y; }
const float E0 = -904, E1 = -798; var cuts = new[] { new[] { (-827.6f, -824.2f), (-808.6f, -805.2f), (-845.3f, -840.1f), (-882.4f, -878.8f) }, new[] { (-824.3f, -820.1f), (-848f, -844.8f) } };
{
	var yards = new[] { new[] { (-903.4f, -798.6f, 691.1f, 0f) }, new[] { (-858.2f, -799.8f, 619.5f, 0f), (-890.6f, -867.6f, 623.4f, .5f) } };
	// Lawns end where somebody stops mowing: at the back fence of a plot, otherwise in a wavy line not far from the pavement. yards: x from, x to, y of the edge, share of waviness.
	float Smo( float a, float b, float t ) { t = Math.Clamp( (t - a) / (b - a), 0, 1 ); return t * t * (3 - 2 * t); }
	float Far( int side, float x )
	{
		int s = side == 0 ? 1 : -1; float b = Yc( x ) + s * 6.9f, d = MathF.Min( x - E0, E1 - x ), wob = 1.2f * MathF.Sin( x * .43f + side * 2 ) + .7f * MathF.Sin( x * 1.07f + side ) + .4f * MathF.Sin( x * 2.3f ), dep = 1.8f + 12 * Smo( 0, 16, d ) + wob * Smo( 0, 6, d );
		foreach ( var (xa, xb, y, w) in yards[side] ) { float k = 1 - Smo( 0, 3.5f, MathF.Max( xa - x, x - xb ) ); dep = MathF.Max( dep, MathX.Lerp( dep, (y - b) * s + wob * w, k ) ); } return b + s * dep;
	}
	// ground to stand on: the mown lawn or the wild earth below it
	float Lz( float x, float y ) { int side = y > Yc( x ) ? 0 : 1, s = side == 0 ? 1 : -1; return x > E0 && x < E1 && (Far( side, x ) - y) * s > 0 ? LAWN : 0; }
	void Rough( float x, float y, bool tall ) { if ( MathF.Abs( y - Yc( x ) ) < 8.2f ) return; float t = R( 0, 1 ); var (id, a, b) = t < (tall ? .12f : .4f) ? ("grass_clump_a", .45f, .85f) : t < (tall ? .3f : .72f) ? ("grass_clump_b", .4f, .8f) : t < (tall ? .62f : .9f) ? ("tallgrass_c", .45f, .85f) : t < (tall ? .84f : .97f) ? ("weed_tree_small", .35f, .75f) : (tall ? "beech_bush_regular_small" : "beech_bush_small", .5f, .9f); P( id, x, y, Lz( x, y ) - .03f, R( 0, 360 ), R( a, b ), false ); }
	void Fringe()
	{
		for ( int side = 0; side < 2; side++ )
		{
			int s = side == 0 ? 1 : -1; float last = Far( side, E0 ); for ( float x = E0 - .5f; x < E1 + .6f; x += 1.15f ) { float y = Far( side, Math.Clamp( x, E0, E1 ) ); if ( R( 0, 1 ) < .86f ) Rough( x + R( -.4f, .4f ), y + s * R( -.5f, 1.3f ), false ); for ( float q = 1.2f; q < MathF.Abs( y - last ); q += 1.3f ) Rough( x - R( 0, 1.1f ), last + MathF.Sign( y - last ) * q, q % 2.6f < 1.3f ); last = y; }
			for ( float x = E0 - 3; x < E1 + 3; x += 3.1f ) if ( R( 0, 1 ) < .75f ) Rough( x + R( -1.2f, 1.2f ), Far( side, Math.Clamp( x, E0, E1 ) ) + s * R( 2f, 7f ), true );
			foreach ( var (x, o) in new[] { (E0, -1), (E1, 1) } ) for ( float d = 8.3f; d < MathF.Abs( Far( side, x ) - Yc( x ) ); d += 1.1f ) Rough( x + o * R( .1f, 1.6f ), Yc( x ) + s * d, d > 14 );
		}
	}
	Vector3 V( float x, int s, float o, float z ) => new( x, Yc( x ) + s * o, z );
	void Up4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d ) { if ( Vector3.Cross( b - a, d - a ).z < 0 ) Quad( m, d, c, b, a ); else Quad( m, a, b, c, d ); }
	void Side4( string m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float ny ) { if ( Vector3.Cross( b - a, d - a ).y * ny < 0 ) Quad( m, d, c, b, a ); else Quad( m, a, b, c, d ); }
	foreach ( int side in new[] { 0, 1 } )
	{
		int s = side == 0 ? 1 : -1; float Drop( float x ) { float k = 1; foreach ( var (a, b) in cuts[side] ) k = MathF.Min( k, Math.Clamp( MathF.Max( a - x, x - b ) / .7f, 0, 1 ) ); return k; }
		var xs = new List<float>(); for ( float x = E0; x <= E1 + .01f; x += 2 ) xs.Add( x ); foreach ( var (a, b) in cuts[side] ) xs.AddRange( new[] { a - .7f, a, b, b + .7f } ); xs = xs.OrderBy( x => x ).ToList(); for ( int i = xs.Count - 1; i > 0; i-- ) if ( xs[i] - xs[i - 1] < .05f ) xs.RemoveAt( i );
		for ( int i = 0; i + 1 < xs.Count; i++ )
		{
			float a = xs[i], b = xs[i + 1], ka = .035f + .115f * Drop( a ), kb = .035f + .115f * Drop( b ), g = lift + .004f; bool dr = Drop( (a + b) / 2 ) < .01f;
			In( "kerb", () => { Up4( CC, V( a, s, 3.55f, g ), V( b, s, 3.55f, g ), V( b, s, 4.0f, g + .006f ), V( a, s, 4.0f, g + .006f ) ); Side4( CC, V( a, s, 4.0f, -.1f ), V( b, s, 4.0f, -.1f ), V( b, s, 4.02f, kb ), V( a, s, 4.02f, ka ), -s ); Up4( CC, V( a, s, 4.02f, ka ), V( b, s, 4.02f, kb ), V( b, s, 4.17f, kb ), V( a, s, 4.17f, ka ) ); } );
			In( dr ? "drive" : "lawn", () => Up4( dr ? SLAB : GRASS, V( a, s, 4.17f, ka - .004f ), V( b, s, 4.17f, kb - .004f ), V( b, s, 5.35f, .146f ), V( a, s, 5.35f, .146f ) ) );
			In( "walk", () => { Up4( SLAB, V( a, s, 5.35f, .15f ), V( b, s, 5.35f, .15f ), V( b, s, 6.9f, .15f ), V( a, s, 6.9f, .15f ) ); Side4( SLAB, V( a, s, 6.9f, .05f ), V( b, s, 6.9f, .05f ), V( b, s, 6.9f, .15f ), V( a, s, 6.9f, .15f ), s ); } );
		}
		In( "tyre", () => { for ( float x = E0 + 1.5f; x < E1; x += 1.55f ) Up4( PL, V( x, s, 5.36f, .154f ), V( x + .014f, s, 5.36f, .154f ), V( x + .014f, s, 6.89f, .154f ), V( x, s, 6.89f, .154f ) ); } );
		for ( float x0 = E0; x0 < E1 - .01f; x0 += 1 )
		{
			float x = x0, ya = Yc( x ) + s * 6.9f, yb = Yc( x + 1 ) + s * 6.9f, fa = Far( side, x ), fb = Far( side, x + 1 ); In( "lawn", () => { for ( int j = 0; j < 5; j++ ) { float t0 = j / 5f, t1 = (j + 1f) / 5; Up4( GRASS, new( x, MathX.Lerp( ya, fa, t0 ), LAWN ), new( x + 1, MathX.Lerp( yb, fb, t0 ), LAWN ), new( x + 1, MathX.Lerp( yb, fb, t1 ), LAWN ), new( x, MathX.Lerp( ya, fa, t1 ), LAWN ) ); } Up4( GRASS, new( x, fa, LAWN ), new( x + 1, fb, LAWN ), new( x + 1, fb + s * .6f, -.08f ), new( x, fa + s * .6f, -.08f ) ); } );
		}
		In( "lawn", () => { foreach ( var (x, o) in new[] { (E0, -1.5f), (E1, 1.5f) } ) { float fe = Far( side, x ); Up4( GRASS, new( x, Yc( x ) + s * 4.17f, .14f ), new( x, fe, LAWN ), new( x + o, fe, -.08f ), new( x + o, Yc( x ) + s * 4.17f, -.08f ) ); } } );
	}
	// turning circle; the kerb is open to the north-west and west where Hollow Trail starts
	var hub = new Vector3( -911, Yc( -911 ), lift + .035f ); Vector3 Hq( int j, float r, float z ) => new( hub.x + MathF.Cos( j * MathF.PI / 16 ) * r, hub.y + MathF.Sin( j * MathF.PI / 16 ) * r, z );
	In( "natural", () => { for ( int i = 0; i < 32; i++ ) foreach ( var (r0, r1, z0, z1) in new[] { (.01f, 4f, hub.z + .03f, hub.z + .015f), (4f, 8.6f, hub.z + .015f, hub.z - .01f), (8.6f, 9.1f, hub.z - .01f, -.2f) } ) Up4( ASPH, Hq( i, r0, z0 ), Hq( i, r1, z1 ), Hq( i + 1, r1, z1 ), Hq( i + 1, r0, z0 ) ); } );
	In( "kerb", () => { for ( int i = 0; i < 32; i++ ) { float am = (i + .5f) * MathF.PI / 16; if ( MathF.Cos( am ) > .8f || (am > 1.95f && am < 3.42f) ) continue; Quad( CC, Hq( i, 8.6f, .15f ), Hq( i, 8.6f, -.1f ), Hq( i + 1, 8.6f, -.1f ), Hq( i + 1, 8.6f, .15f ) ); Up4( CC, Hq( i, 8.6f, .15f ), Hq( i, 8.76f, .15f ), Hq( i + 1, 8.76f, .15f ), Hq( i + 1, 8.6f, .15f ) ); Quad( CC, Hq( i, 8.76f, -.1f ), Hq( i, 8.76f, .15f ), Hq( i + 1, 8.76f, .15f ), Hq( i + 1, 8.76f, -.1f ) ); } } );
	In( "fence", () => { foreach ( float y in new[] { 663.8f, 665.0f } ) Bx( FW, -916.86f, -916.74f, y - .06f, y + .06f, -.2f, 1.5f ); Bx( FW, -916.74f, -916.69f, 663.6f, 665.2f, .95f, 1.42f ); } );
	{ var g = new GameObject( true, "Trail sign" ); g.Parent = home; g.WorldPosition = T( new Vector3( -916.68f, 664.4f, 1.19f ) ) * U; g.WorldRotation = Rotation.FromYaw( 180 ); var t = g.Components.Create<TextRenderer>(); t.Text = "HOLLOW TRAIL"; t.FontSize = 64; t.Scale = .11f; t.Color = new Color( .95f, .9f, .75f ); }
	void Ramp( string key, float x0, float x1, float ya, float za, float yb, float zb, float joint )
	{
		if ( yb < ya ) (ya, yb, za, zb) = (yb, ya, zb, za); int n = Math.Max( 1, (int)MathF.Round( (yb - ya) / joint ) );
		for ( int i = 0; i < n; i++ ) { float a = ya + (yb - ya) * i / n + .006f, b = ya + (yb - ya) * (i + 1) / n - .006f, z0 = MathX.Lerp( za, zb, i / (float)n ), z1 = MathX.Lerp( za, zb, (i + 1f) / n ); In( key, () => { Quad( SLAB, new( x0, a, z0 ), new( x1, a, z0 ), new( x1, b, z1 ), new( x0, b, z1 ) ); Quad( SLAB, new( x0, b, .02f ), new( x0, a, .02f ), new( x0, a, z0 ), new( x0, b, z1 ) ); Quad( SLAB, new( x1, a, .02f ), new( x1, b, .02f ), new( x1, b, z1 ), new( x1, a, z0 ) ); Quad( SLAB, new( x0, a, .02f ), new( x1, a, .02f ), new( x1, a, z0 ), new( x0, a, z0 ) ); Quad( SLAB, new( x1, b, .02f ), new( x0, b, .02f ), new( x0, b, z1 ), new( x1, b, z1 ) ); } ); }
	}
	float gz = FF - .2f; float N( float x ) => Yc( x ) + 6.93f; float S( float x ) => Yc( x ) - 6.93f;
	Ramp( "drive", -827.5f, -824.3f, N( -826 ), .15f, 673.5f, .15f, 2.2f ); Ramp( "drive", -808.5f, -805.3f, N( -807 ), .15f, 673.5f, .15f, 2.2f ); Ramp( "drive", -845.2f, -840.2f, N( -843 ), .15f, 670.8f, gz, 2.3f ); Ramp( "drive", -882.3f, -878.9f, N( -881 ), .15f, 684, .15f, 2.4f ); Ramp( "drive", -824.2f, -820.2f, S( -822 ), .15f, 642.6f, .22f, 2.1f ); Ramp( "drive", -847.9f, -844.9f, S( -846.4f ), .15f, 633, .15f, 2.4f );
	Ramp( "walk", -822.1f, -820.6f, N( -821 ), .15f, 667.6f, .15f, 1.5f ); Ramp( "walk", -815.55f, -814.05f, N( -815 ), .15f, 667.6f, .15f, 1.5f ); Ramp( "walk", -853.6f, -851.4f, N( -852 ), .15f, 667.3f, .15f, 1.5f ); Ramp( "walk", -889.6f, -888.3f, N( -889 ), .15f, 668.7f, .15f, 1.5f ); Ramp( "walk", -812.1f, -810.6f, S( -811 ), .15f, 645.1f, .15f, 1.5f ); Ramp( "walk", -836.6f, -835.1f, S( -835.5f ), .15f, 644.1f, .15f, 1.5f );
	foreach ( var (a, b, c, d) in new[] { (-903f, 691f, -799f, 691f), (-903f, 676f, -903f, 691f), (-873f, 676f, -873f, 691f), (-829.5f, 676f, -829.5f, 691f), (-799f, 676f, -799f, 691f), (-903f, 676f, -893.7f, 676f), (-829.5f, 676f, -823.1f, 676f), (-809.7f, 676f, -799f, 676f), (-873f, 678.5f, -866.6f, 678.5f), (-838.6f, 677f, -829.5f, 677f), (-858f, 619.6f, -800f, 619.6f), (-800f, 619.6f, -800f, 637f), (-829.5f, 619.6f, -829.5f, 637f), (-858f, 619.6f, -858f, 637f), (-805f, 637f, -800f, 637f), (-829.5f, 637f, -824.3f, 637f), (-834f, 637f, -829.5f, 637f), (-858f, 637f, -848.2f, 637f) } ) { Fence( a, b, c, d, 1.75f, "fence" ); cancellationToken.ThrowIfCancellationRequested(); }
	foreach ( var (a, b) in new[] { (-869.5f, -854.6f), (-850.4f, -846.4f) } ) for ( float x = a + 1.6f; x < b; x += 3.35f ) P( "beech_hedge_40x128", x, N( x ) + .9f, LAWN, 90 ); foreach ( float y in new[] { 645.5f, 642.2f, 638.9f } ) P( "beech_hedge_40x128", -829.8f, y, LAWN, 0 );
	foreach ( var (x, s) in new[] { (-819f, 1), (-857f, 1), (-895f, 1), (-838f, -1), (-876f, -1) } ) P( "street_lamp_short", x, Yc( x ) + s * 4.75f, .14f, s > 0 ? -90 : 90, .85f ); float[] tp = { -802, -841, -870, -902 }; foreach ( float x in tp ) P( "telegraph_pole", x, Yc( x ) - 7.6f, .1f, 90 );
	void Wire( Vector3 a, Vector3 b, float sag, int n = 8 ) => In( "wire", () => { Vector3 Q( int i ) { float t = i / (float)n; return Vector3.Lerp( a, b, t ) - Vector3.Up * sag * 4 * t * (1 - t); } for ( int i = 0; i < n; i++ ) Cap( PL, Q( i ), Q( i + 1 ), .014f, .014f ); } ); for ( int i = 0; i + 1 < tp.Length; i++ ) foreach ( float d in new[] { -.24f, .24f } ) Wire( new( tp[i], Yc( tp[i] ) - 7.6f + d, 7.75f ), new( tp[i + 1], Yc( tp[i + 1] ) - 7.6f + d, 7.75f ), .8f );
	foreach ( var (x, y) in new[] { (-820.2f, 1), (-816f, 1), (-850.6f, 1), (-887.8f, 1), (-810.2f, -1), (-836.8f, -1) } ) Mailbox( x, Yc( x ) + y * 4.65f, y > 0 ? -90 : 90 ); P( DEAD, -800, Yc( -800 ) + 4.9f, .13f, 0, .9f );
	foreach ( var (x, y, t) in new[] { (-828.3f, 674.8f, 0f), (-804.4f, 674.8f, 180f), (-838.4f, 675.6f, -90f), (-883f, 682f, 180f), (-848.7f, 635.5f, 0f), (-825f, 641.5f, 180f) } ) P( WBIN, x, y, .13f, t, .9f ); P( "vista_car", -825.9f, 668.6f, .15f, 90 ); P( "vista_van", -880.6f, 672, .15f, 90 ); P( "vista_pickup", -842.6f, 667.3f, .17f, 90 );
	// pocket park
	{ float pz = LAWN + .03f; K( "play_roundabout:forest", -872, 629.2f, pz, 0 ); K( "play_sandpit:green", -886.4f, 628, pz, 0 ); K( "play_seesaw:green", -878.4f, 636.6f, pz, 0 ); K( "play_swing_steel:green", -879.4f, 628.6f, pz, 90 ); K( "play_slide_steel:green", -885.6f, 635.4f, pz, 0 ); K( "play_rider_tug:green", -871, 634.4f, pz, 200 ); K( "play_rider_seahorse:turq", -871.2f, 636.8f, pz, 170 ); foreach ( var (x, y, t) in new[] { (-867.6f, 632f, 180f), (-880f, 640.4f, -90f) } ) K( "bench_park_cast:green", x, y, LAWN, t ); K( "bin_slatted:green", -876.5f, 640.6f, LAWN, -90 ); K( "rack_hoops:green", -870.9f, 640.7f, LAWN, -90 ); K( "bicycle_trail:coral", -870.65f, 640.75f, LAWN, -90 ); K( "fountain_drink_pillar", -877.4f, 640.7f, LAWN, -90 ); P( "bench_table_01", -895, 638, Lz( -895, 638 ), 20 ); }
	Ramp( "walk", -875, -873, S( -874 ), .15f, 639, .15f, 1.5f ); In( "mulch", () => Bx( DIRT, -889.5f, -869, 625, 639, .02f, LAWN + .025f ) ); In( "fence", () => { foreach ( var (a, b, c, d) in new[] { (-889.6f, -868.9f, 624.9f, 625.05f), (-889.6f, -875.1f, 638.95f, 639.1f), (-872.9f, -868.9f, 638.95f, 639.1f), (-889.6f, -889.45f, 625.05f, 638.95f), (-869.05f, -868.9f, 625.05f, 638.95f) } ) Bx( FW, a, b, c, d, 0, .24f ); } );
	foreach ( var (a, b) in new[] { (-900f, -875.3f), (-872.7f, -858.3f) } ) Fence( a, S( a ) - .4f, b, S( b ) - .4f, .95f, "white" );
	foreach ( var (id, x, y, s) in new[] { ("oak_tree_3", -897f, 671f, .8f), ("oak_tree_3", -870f, 667.5f, .6f), ("weed_tree_large", -835.5f, 668.5f, .8f), ("weed_tree_large", -801.5f, 667.5f, .8f), ("oak_tree_3", -876f, 688f, .8f), ("oak_tree_3", -832.5f, 686f, .75f), ("weed_tree_large", -802.5f, 686f, .9f), ("weed_tree_large", -801.8f, 646f, .7f), ("oak_tree_3", -812f, 624f, .8f), ("oak_tree_3", -853f, 625f, .85f), ("weed_tree_large", -852.5f, 645f, .8f), ("oak_tree_3", -864f, 624f, .95f), ("oak_tree_3", -897f, 624f, 1f), ("oak_tree_3", -893f, 643.5f, .8f), ("weed_tree_large", -861f, 643f, .8f) } ) P( id, x, y, Lz( x, y ) - .04f, R( 0, 360 ), s );
	Fringe();
	Bed2D( -871.5f, -864, 689.4f, 690.7f ); Bed2D( -828.5f, -817.5f, 689.4f, 690.7f ); Bed2D( -815.5f, -800, 689.4f, 690.7f ); Bed2D( -828.5f, -802, 620, 621.2f ); Bed2D( -857, -832, 620, 621.2f ); foreach ( var (a, b, y) in new[] { (-871f, -865f, 690f), (-828f, -818f, 690f), (-815f, -801f, 690f), (-828f, -803f, 620.6f), (-856f, -833f, 620.6f) } ) for ( float x = a; x < b; x += 2.1f ) { Shrub( x, y, .85f ); Flowers( x + 1, y + .1f ); }
	P( "bench_table_01", -812, 686, LAWN, 10 ); foreach ( var (x, y) in new[] { (-806.1f, 632.6f), (-805.9f, 634f) } ) { R( 0, 360 ); P( PCHAIR, x, y, .24f, y > 633 ? 30 : 330 ); }
}
Close();

// ---- FitAll (the same text in every area script): sets hanging lights on the ceiling above them, wall pieces on the wall behind them, and turns open door leaves clear of
// what they stand in. It measures with rays, so it works for every place in the script. Lamps (the light itself) stay where they are. Returns what it did.
string FitAll( string faRoot )
{
	int faLights = 0, faWall = 0, faDoors = 0; var faTop = scene.Children.FirstOrDefault( g => g.Name == faRoot ); if ( faTop is null ) return "no root " + faRoot;
	SceneTraceResult FaRay( Vector3 a, Vector3 b, GameObject not ) => scene.Trace.Ray( a, b ).IgnoreGameObjectHierarchy( not ).UseRenderMeshes( true ).Run();
	Model FaKit( string id ) { var path = $"models/ironvale_kit/{id}.vmdl"; if ( Editor.AssetSystem.FindByPath( path ) is null ) return null; var m = Model.Load( path ); return m is null || m.IsError ? null : m; }
	var faHung = new Dictionary<string, string> { ["light_tube"] = "light_tube_hung", ["light_schoolhouse"] = "light_globe", ["light_flush"] = "light_dome", ["light_flush_drum"] = "light_drum" };
	string[] faNot = { "light_wall", "light_post", "light_table", "light_floor", "light_pier", "light_path", "light_festoon", "light_downlight" }, faOnWall = { "light_wall", "lantern_box", "lantern_barn", "lantern_cylinder", "extinguisher_wall", "mailbox_wall", "hose_reel", "clock_facade" }, faBackX = { "hand_dryer", "consumer_unit", "electrical_meter", "electrical_industrial_panel" };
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
		bool onWall = kit && faOnWall.Any( id.StartsWith ), backX = !kit && faBackX.Any( id.StartsWith ), bottle = !kit && id == "fire_extinguisher"; if ( !onWall && !backX && !bottle ) continue;
		var back = onWall ? g.WorldRotation.Left : bottle ? g.WorldRotation.Forward : g.WorldRotation.Backward; var mid = p + Vector3.Up * r.Model.Bounds.Center.z * g.WorldScale.z - back * 1.5f; var w = FaRay( mid, mid + back * 16, g ); if ( !w.Hit || MathF.Abs( w.Normal.z ) > .5f ) continue; float off = w.Distance - 1.5f - (bottle ? r.Model.Bounds.Maxs.x * g.WorldScale.x : 0); if ( off < .8f ) continue;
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
string fitted = FitAll( "Alder Court" );
return new { fitted, faceTotal, doorCount, objects = root.GetAllObjects( true ).Count(), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
