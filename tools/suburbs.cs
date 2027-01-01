// Fernhollow: a short residential street. Three enterable houses, one vacant lot, street furniture and gardens.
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
var root = Root( "Fernhollow" ); var rnd = new Random( 71 ); float R( float a, float b ) => a + (float)rnd.NextDouble() * (b - a);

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
void Light( float x, float y, float z, float metres, float power = 1 ) => Lamp( T( new Vector3( x, y, z ) ), metres, new Color( 1f, .86f, .68f ) * power, home );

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

// ================================================================ 1. Ranch, fully furnished
Open( "Ranch house 14", new Vector3( -826.5f, 576, 75 ), 0 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; sofa=sofa_loose:olive; arm=armchair_wing:linen; low=table_coffee_plank; table=table_farmhouse; chair=chair_ladder; pic=picture_hills:day picture_trio picture_hills:autumn; ward=wardrobe_panel; chest=dresser_tall dresser_tall:oak; shelf=bookcase_low; fridge=fridge_tall; cooker=cooker_enamel; basin=basin_pedestal; bed2=bed_panel_double; bed1=bed_iron_single; night=nightstand_drawers; nlamp=light_table_jug:navy; dlamp=lamp_table_task:green; bath=bathtub_panel; mirror=mirror_plain; tv=tv_lowboard:oak; desk=desk_writing:oak desk_frame; dchair=chair_spindle; flat=light_flush light_flush_drum light_schoolhouse; pend=light_drum light_basket; curt=curtain_pair curtain_pair:blue; curtl=curtain_tied; rug=rug_kilim:green rug_border:sand; porch=light_wall_lantern; bench=bench_plank:grey" );
{
	float f = FF, p = f + 2.72f, g = f - .2f, o = .6f, k = .42f, zt = p + .17f, ze = zt - k * o, yf = -2.75f;
	Hole( "W", true, 0, .2f, 6.4f, 9.4f, f + .65f, f + 2.1f, 3, 0, "grid", "curtA" ); Hole( "F", true, 0, .2f, 11, 12.1f, f, f + 2.12f, 1, 1, "wooden_door_01e", null, 100, new Color( .32f, .09f, .07f ) ); Hole( "W", true, 0, .2f, 1.5f, 3.5f, f + .8f, f + 2.1f, 2, 0, "grid", "curtB" );
	Hole( "G", true, -2.4f, -2.2f, 15.2f, 20, g, f + 2.05f ); Hole( "W", false, 0, .2f, 1.2f, 2.6f, f + 1.4f, f + 2.1f, 2 ); Hole( "W", false, 0, .2f, 5.2f, 6.3f, f + .8f, f + 2.1f, 1, 0, "grid", "curtB" );
	Hole( "W", true, 8.4f, 8.2f, 1.2f, 2.7f, f + .8f, f + 2.1f, 2, 0, "grid", "curtB" ); Hole( "W", true, 8.4f, 8.2f, 4.9f, 5.7f, f + 1.4f, f + 2.1f ); Hole( "S", true, 8.4f, 8.2f, 6.9f, 9.3f, f, f + 2.12f ); Hole( "W", true, 8.4f, 8.2f, 10.7f, 12.1f, f + 1.05f, f + 2.1f, 2 ); Hole( "F", true, 8.4f, 8.2f, 15.3f, 16.4f, f, f + 2.12f, 1, 0, "wooden_door_01a" );
	Hole( "W", false, 20.8f, 20.6f, 1, 2.2f, f + .9f, f + 2.1f ); Hole( "W", false, 20.8f, 20.6f, 6.4f, 7.4f, f + 1, f + 2.1f );
	Hole( "X", false, 5.26f, 5.26f, 3.66f, 4.76f, f, f + 2.6f ); Hole( "D", true, 3.66f, 3.54f, 3.9f, 5, f, f + 2.1f, 1, 1 ); Hole( "D", true, 4.76f, 4.88f, 2.6f, 3.7f, f, f + 2.1f, 1, 1 ); Hole( "D", true, 4.76f, 4.88f, 4.15f, 5.2f, f, f + 2.1f ); Hole( "D", false, 1.3f, 1.18f, 3.7f, 4.72f, f, f + 2.1f, 1, 0, "wooden_door_01d", null, 0 );
	Hole( "O", true, 4.76f, 4.88f, 7.4f, 10.4f, f, f + 2.25f ); Hole( "D", false, 14.3f, 14.6f, 5.9f, 7, f, f + 2.1f ); Hole( "D", true, 5.72f, 5.6f, 16.6f, 17.7f, f, f + 2.1f );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, 14.4f), (true, -2.4f, -1, 14.4f, 20.8f), (false, 14.4f, -1, -2.4f, 0f), (false, 0f, -1, 0f, 8.4f), (false, 20.8f, 1, -2.4f, 8.4f), (true, 8.4f, 1, 0f, 20.8f) } ) { Skin( "natural", BRICK_A, "flat", ax, c, n, a, b, 0, p ); In( "kerb", () => { foreach ( var (s0, s1) in ax && c == 0 ? new[] { (a, 10.4f), (12.7f, b) } : ax && c < 0 ? new[] { (a, 15.15f), (20.05f, b) } : ax ? new[] { (a, 6.8f), (9.6f, 15.1f), (16.6f, b) } : new[] { (a, b) } ) Wb( CC, ax, c, n, s0, s1, 0, .03f, .02f, f - .08f ); } ); }
	Skin( "cream", WD, "lap", true, -2.4f, -1, 14.4f, 20.8f, p, p + 1.344f, (14.4f, 20.8f, p, 1.344f) ); In( "white", () => { Bx( WD, 14.4f, 20.8f, -2.44f, -2.38f, p - .1f, p + .06f ); foreach ( float x in new[] { 17.3f, 17.9f } ) Bx( WD, x - .03f, x + .03f, -2.45f, -2.4f, p + .25f, p + .85f ); for ( int i = 0; i < 8; i++ ) Bx( WD, 17.33f, 17.87f, -2.445f, -2.4f, p + .27f + i * .073f, p + .31f + i * .073f ); } ); In( "black", () => Bx( PL, 17.3f, 17.9f, -2.428f, -2.4f, p + .25f, p + .85f ) );
	Room( 5.26f, .2f, 14.3f, 4.76f, f, 2.6f, "wWarm", "oak" ); Room( .2f, .2f, 5.14f, 3.54f, f, 2.6f, "wBlue", "carpet" ); Room( 1.3f, 3.66f, 5.26f, 4.76f, f, 2.6f, "wWarm", "oak" ); Room( .2f, 3.66f, 1.18f, 4.76f, f, 2.6f, "wWhite", "oak" ); Room( .2f, 4.88f, 3.94f, 8.2f, f, 2.6f, "wGreen", "carpetB" ); Room( 4.06f, 4.88f, 6.54f, 8.2f, f, 2.6f, "tile", "tile" );
	P( PIC1, 6.665f, 6.4f, f + 1.55f, 0, 1.1f, false ); Room( 6.66f, 4.88f, 14.3f, 8.2f, f, 2.6f, "wWarm", "tile" ); Room( 14.6f, 5.72f, 20.6f, 8.2f, f, 2.6f, "wWhite", "tile" ); Room( 14.6f, -2.2f, 20.6f, 5.6f, g, 2.8f, "wGrey", "conc" ); In( "walk", () => Bx( SLAB, 16.5f, 17.8f, 5.3f, 5.6f, g, g + .1f ) );
	Fit( true );
	// roof: hipped body, garage gable dying into the front slope
	Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, -o, -o, 14.4f, -o, 14.4f, 4.2f, 4.2f, 4.2f ); Slope( "roofA", ROOF, 0, 0, 0, 1, zt, k, 14.4f, 0, 20.8f, 0, 16.6f, 4.2f, 14.4f, 4.2f ); Slope( "roofA", ROOF, 0, 8.4f, 0, -1, zt, k, 20.8f + o, 8.4f + o, -o, 8.4f + o, 4.2f, 4.2f, 16.6f, 4.2f );
	Slope( "roofA", ROOF, 0, 0, 1, 0, zt, k, -o, 8.4f + o, -o, -o, 4.2f, 4.2f ); Slope( "roofA", ROOF, 20.8f, 0, -1, 0, zt, k, 20.8f + o, -o, 20.8f + o, 8.4f + o, 16.6f, 4.2f );
	Slope( "roofA", ROOF, 14.4f, 0, 1, 0, zt, k, 14.4f, yf, 17.6f, yf, 17.6f, 3.2f, 14.4f, 0 ); Slope( "roofA", ROOF, 14.4f, 0, 1, 0, zt, k, 14.4f - o, yf, 14.4f, yf, 14.4f, 0, 14.4f - o, 0 ); Slope( "roofA", ROOF, 20.8f, 0, -1, 0, zt, k, 17.6f, yf, 20.8f + o, yf, 20.8f + o, -o, 17.6f, 3.2f );
	Eave( true, 0, -1, -o, 14.4f - o, o, ze, -o, 14.4f, .25f, 10.1f ); Eave( false, 14.4f, -1, yf, -o, o, ze, -2.4f, -.02f ); Eave( false, 20.8f, 1, yf, 8.4f + o, o, ze, -2.4f, 8.4f, 5 ); Eave( true, 8.4f, 1, -o, 20.8f + o, o, ze, -o, 20.8f + o, .3f, 13.6f ); Eave( false, 0, -1, -o, 8.4f + o, o, ze, 0, 8.4f );
	Rake( new( 14.4f - o, yf, ze ), new( 17.6f, yf, zt + 1.344f ) ); Rake( new( 17.6f, yf, zt + 1.344f ), new( 20.8f + o, yf, ze ) );
	float zr = zt + k * 4.2f; Ridge( "roofA", new( 4.2f, 4.2f, zr ), new( 16.6f, 4.2f, zr ), k ); Ridge( "roofA", new( 17.6f, yf, zt + 1.344f ), new( 17.6f, 3.2f, zt + 1.344f ), k ); foreach ( var (a, b) in new[] { (new Vector3( -o, -o, ze ), new Vector3( 4.2f, 4.2f, zr )), (new Vector3( -o, 8.4f + o, ze ), new Vector3( 4.2f, 4.2f, zr )), (new Vector3( 20.8f + o, 8.4f + o, ze ), new Vector3( 16.6f, 4.2f, zr )), (new Vector3( 17.6f, 3.2f, zt + 1.344f ), new Vector3( 16.6f, 4.2f, zr )) } ) Ridge( "roofA", a, b, k * .7f );
	Chimney( BRICK_A, 6.0f, 6.7f, 5.2f, 5.9f, p + 1.2f, p + 2.7f ); foreach ( float x in new[] { 5.6f, 13.4f } ) In( "steel", () => Extrude( GALV, Enumerable.Range( 0, 8 ).Select( i => new Vector2( MathF.Cos( i * .7854f ), MathF.Sin( i * .7854f ) ) * .05f ).ToArray(), new( x, 6.6f, p + .7f ), new( x, 6.6f, p + 1.35f ), Vector3.Forward ) );
	// stoop, services
	In( "walk", () => Bx( SLAB, 10.4f, 12.7f, -1.5f, 0, 0, f ) ); Steps( 10.4f, 12.7f, -1.5f, f, LAWN ); Porch( 10.72f, 0, -90, f ); Porch( 14.9f, 8.4f, 90, f ); Steps( 15.1f, 16.6f, 9.2f, f, LAWN, 1 ); In( "walk", () => Bx( SLAB, 15.1f, 16.6f, 8.4f, 9.2f, 0, f ) );
	In( "walk", () => { Bx( SLAB, 6.2f, 12.6f, 8.4f, 12.4f, 0, .2f ); Bx( SLAB, 6.8f, 9.6f, 8.4f, 9, 0, f ); } ); Meter( 20.83f, 5.7f, 0, f ); Condenser( 19.4f, 9.4f, 90 );
	// living room
	RugAt( 6.1f, 8.3f, .75f, 3.1f, f ); K( taste["tv"], 5.52f, 1.9f, f, 0 );
	P( SOFA1, 8.75f, 1.9f, f, 180 ); P( ARMCH, 7.1f, 3.28f, f, -80 ); P( LOWT, 7.25f, 1.9f, f + .012f, 0, .85f ); P( "book_01", 7.2f, 1.7f, f + .51f, 25, 1, false ); P( "modern_shelving_a6", 11, 4.75f, f, -90 ); K( "plant_snake", 12.35f, 4.55f, f + .02f, 0 ); K( "lamp_floor_reading", 8.95f, 3.22f, f, 180 ); K( "coat_stand:oak", 12.75f, .5f, f, 90 ); K( "plant_fig", 9.95f, .65f, f, 40 ); K( "armchair_lounge:rust", 13.7f, 3.75f, f, 215 ); P( PIC1, 9.9f, .203f, f + 1.55f, 90, 1, false ); P( PIC1, 13.4f, 4.757f, f + 1.6f, -90, 1.1f, false ); P( PIC2, 5.262f, 2.75f, f + 1.6f, 0, 1, false ); P( PIC3, 11.5f, 4.55f, f + .855f, -90, .8f, false );
	K( "lamp_table_vase:terra", 12.15f, 4.56f, f + .85f, 0, 0, 0, false );
	K( taste["desk"], 13.98f, 1.85f, f, 180 ); K( taste["dchair"], 13.3f, 1.95f, f, 12 ); P( DLAMP, 14.02f, 2.25f, f + .752f, 160, 1, false ); P( PIC2, 14.297f, 1.8f, f + 1.6f, 180, 1.3f, false );
	Bulb( 7.4f, 2.3f, f + 2.6f ); Bulb( 11.9f, 2.4f, f + 2.6f ); Bulb( 3.2f, 4.2f, f + 2.6f, 3.2f, .7f );
	// kitchen and dining
	Units( "cabA", "top", true, 8.2f, -1, 9.75f, 12.4f, f, 11.4f ); Splash( true, 8.2f, -1, 9.75f, 14.3f, f, .15f ); Uppers( "cabA", true, 8.2f, -1, 9.75f, 10.5f, f ); Uppers( "cabA", true, 8.2f, -1, 12.3f, 14.25f, f ); P( "old_cooker", 12.83f, 7.8f, f, -90 ); P( "fridge", 13.8f, 7.85f, f, -90, .8f ); P( "microwave", 10.1f, 7.9f, f + .9f, -90 ); P( "toaster", 12.15f, 7.95f, f + .9f, 10 ); P( "chopping_board_01", 10.7f, 7.85f, f + .9f, 0, 1, false ); P( "fryingpan", 12.7f, 7.7f, f + 1.07f, 30, 1, false );
	P( TABLE, 7.68f, 6.35f, f, 90 ); foreach ( var (x, y, t) in new[] { (7.3f, 5.75f, 90f), (8.15f, 5.75f, 90f), (7.35f, 6.98f, -90f), (8.15f, 6.95f, -86f) } ) P( CHAIR, x, y, f, t, .92f ); Hang( 7.95f, 6.35f, f + 1.95f, f + 2.6f ); Light( 7.95f, 6.35f, f + 1.9f, 4.5f, .9f ); Bulb( 12, 6.4f, f + 2.6f, 4.5f );
	// bedrooms, bathroom
	Bed( false, .2f, 1, 1.9f, 1.55f, f ); Stand( false, .2f, 1, .72f, f ); Stand( false, .2f, 1, 3.08f, f ); P( "wardrobe01", 4.72f, 1.15f, f, 180 ); P( "cabinet_a3", 2.95f, 3.29f, f, -90 ); RugAt( 1.2f, 3.2f, .85f, 2.95f, f ); P( PIC2, 2.95f, 3.537f, f + 1.6f, -90, 1.4f, false ); Bulb( 2.7f, 1.9f, f + 2.6f );
	Bed( false, .2f, 1, 7.35f, 1, f ); Stand( false, .2f, 1, 6.6f, f ); K( taste["desk"], 3.62f, 7.1f, f, 180 ); P( OCHAIR, 2.95f, 7.1f, f, 20 ); P( DLAMP, 3.65f, 7.6f, f + .76f, 200, 1, false ); P( "book_01", 3.6f, 6.9f, f + .77f, 70, 1, false ); P( PIC3, 3.7f, 6.6f, f + .76f, 180, 1, false ); P( "cabinet_a3", 1.5f, 5.13f, f, 90 ); P( PIC1, 3.937f, 7.1f, f + 1.6f, 180, 1, false ); Bulb( 2, 6.5f, f + 2.6f, 4.5f );
	Bathroom( 5.3f, 7.74f, 0, 6, 6.55f, 180, 6.53f, 5.5f, 180, f ); P( RAIL, 4.065f, 6.6f, f + 1.15f, 0, 1, false ); Bulb( 5.3f, 6.4f, f + 2.6f, 3.5f );
	// utility and garage
	P( "washingmachine", 18.6f, 7.72f, f, -90 ); Units( "cabA", "top", true, 8.2f, -1, 16.75f, 18.15f, f ); Uppers( "cabA", true, 8.2f, -1, 16.75f, 18.95f, f ); Bulb( 17.5f, 6.9f, f + 2.6f, 4 ); P( "toolchest", 19.9f, 5.25f, g, -90 ); K( "rack_workshop", 14.61f, 3.4f, g, 0 ); K( "workbench_vice", 20.15f, 1.6f, g, 180 ); K( "bicycle_trail", 15.02f, -.9f, g, 90 ); P( "step_ladder_02", 19.9f, 4.1f, g, 90 ); P( "consumerunit", 14.6f, 1.2f, g + 1.6f, 0, 1.4f, false ); Bulb( 17.6f, .2f, g + 2.8f, 6 ); Bulb( 17.6f, 3.8f, g + 2.8f, 6 );
	// planting
	Bed2D( .2f, 9.9f, -1.0f, -.05f ); for ( int i = 0; i < 6; i++ ) Shrub( .9f + i * 1.75f, -.55f, .75f ); for ( int i = 0; i < 6; i++ ) Flowers( 1.7f + i * 1.6f, -.75f );
	// a lived-in outside: mat and pots at the doors, things on the patio, things that lean where they are used
	K( "mat_door", 11.55f, -.35f, f, -90, 0, 0, false ); K( "pot_round", 10.7f, -.35f, f, 0 ); K( "pot_tall:rust", 12.45f, -.35f, f, 0 ); K( "bicycle_cruiser:red", 13.95f, -1.15f, LAWN, 90 ); K( "mat_door:green", 8.1f, 8.62f, f, 90, 0, 0, false ); K( "grill_kettle", 6.9f, 11.6f, .2f, 60 ); K( "planter_trough", 11.4f, 8.72f, .2f, 90 ); K( "hose_reel", 13.5f, 8.4f, LAWN + .85f, 90, 0, 0, false ); K( "bird_bath", 2.6f, 13.2f, LAWN, 0 ); K( "yard_line_rotary", 17.6f, 14.8f, LAWN, 20 ); K( "coat_stand:white", 19.95f, 6.1f, f, 180 );
}
Close();

// ================================================================ 2. Two-storey colonial, empty for players
Open( "Colonial house 11", new Vector3( -804, 545.5f, 75 ), 180 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; cooker=cooker_enamel:cream; basin=basin_cabinet:navy; bath=bathtub_claw; mirror=mirror_arch; flat=light_flush light_flush_drum light_schoolhouse; porch=light_wall_lantern; pend=light_globe; gchair=chair_bistro:green" );
{
	float f = FF, f2 = f + 2.9f, p = f2 + 2.72f, g = f - .2f, o = .45f, k = .7f, zt = p + .17f, ze = zt - k * o, r = .35f;
	foreach ( float z in new[] { f, f2 } )
	{
		bool up = z > f; foreach ( float x in new[] { 1.4f, 7.7f } ) Hole( "W", true, 0, .2f, x, x + 1.3f, z + (up ? .8f : .6f), z + 2.1f, 1, 0, "grid" );
		Hole( "W", false, 0, .2f, 1.3f, 2.3f, z + .8f, z + 2.1f, 1, 0, "grid" ); Hole( "W", false, 0, .2f, 6.2f, 7.2f, z + (up ? 1.2f : .8f), z + 2.1f, 1, 0, "grid" ); if ( !up ) Hole( "W", true, 8.4f, 8.2f, 1.4f, 2.7f, z + .8f, z + 2.1f, 1, 0, "grid" );
	}
	Hole( "F", true, 0, .2f, 4.65f, 5.75f, f, f + 2.12f, 1, 1, "wooden_door_01b", null, 116, new Color( .1f, .16f, .26f ) ); Hole( "W", true, 0, .2f, 4.75f, 5.65f, f2 + .8f, f2 + 2.1f, 1, 0, "grid" ); Hole( "W", true, 8.4f, 8.2f, 5.1f, 5.7f, f + 1.4f, f + 2.1f ); Hole( "W", true, 8.4f, 8.2f, 8.5f, 9.8f, f + 1.05f, f + 2.1f, 2 ); Hole( "F", true, 8.4f, 8.2f, 6.7f, 7.8f, f, f + 2.12f, 1, 0, "wooden_door_01e" );
	Hole( "W", true, 8.4f, 8.2f, 1.7f, 2.5f, f2 + 1.2f, f2 + 2.1f ); Hole( "W", true, 8.4f, 8.2f, 4.7f, 5.7f, f2 + .8f, f2 + 2.1f, 1, 0, "grid" ); Hole( "W", true, 8.4f, 8.2f, 7.7f, 9.0f, f2 + .8f, f2 + 2.1f, 1, 0, "grid" ); Hole( "W", false, 10.4f, 10.2f, 1.1f, 2.1f, f2 + .8f, f2 + 2.1f, 1, 0, "grid" ); Hole( "W", false, 10.4f, 10.2f, 1.1f, 2.1f, f + .8f, f + 2.1f, 1, 0, "grid" );
	Hole( "O", false, 3.94f, 4.06f, 2, 3.6f, f, f + 2.2f ); Hole( "O", false, 6.34f, 6.46f, .4f, 1.5f, f, f + 2.1f ); Hole( "O", false, 6.34f, 6.46f, 5.84f, 6.89f, f, f + 2.1f ); Hole( "D", true, 6.9f, 7.02f, 4.2f, 5.25f, f, f + 2.1f ); Hole( "O", true, 3.94f, 4.06f, 7.4f, 8.6f, f, f + 2.1f ); Hole( "D", false, 10.2f, 10.4f, 4.7f, 5.8f, f, f + 2.1f, 1, 1, "wooden_door_01d" );
	Hole( "D", false, 4.06f, 3.94f, 3.7f, 4.75f, f2, f2 + 2.1f, 1, 1 ); Hole( "D", false, 4.06f, 3.94f, 6.4f, 7.45f, f2, f2 + 2.1f, 1, 0 ); Hole( "D", false, 6.34f, 6.46f, .5f, 1.55f, f2, f2 + 2.1f ); Hole( "D", false, 6.34f, 6.46f, 6.5f, 7.55f, f2, f2 + 2.1f, 1, 1 );
	Hole( "H", true, 3, 3.2f, 11.2f, 14.0f, g, f + 2.05f ); Hole( "W", false, 14.8f, 14.6f, 5, 6.2f, f + .9f, f + 2.1f, 1, 0, "grid" );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, 10.4f), (true, 8.4f, 1, 0f, 10.4f), (false, 0f, -1, 0f, 8.4f), (false, 10.4f, 1, 0f, 8.4f) } ) { Skin( "blue", WD, "lap", ax, c, n, a, b, f - .06f, p ); if ( ax || n < 0 ) In( "natural", () => { foreach ( var (s0, s1) in ax && n < 0 ? new[] { (a, 4.1f), (6.3f, b) } : ax ? new[] { (a, 6.5f), (8f, b) } : new[] { (a, b) } ) Wb( BRICK_B, ax, c, n, s0, s1, -.1f, -.004f, -.1f, f - .05f ); } ); In( "white", () => { if ( ax ) Wb( WD, ax, c, n, a, b, 0, .04f, p - .2f, p ); } ); }
	In( "natural", () => Wb( BRICK_B, false, 10.4f, 1, 0, 3, -.1f, -.004f, -.1f, f - .05f ) );
	foreach ( var (c, n) in new[] { (0f, -1), (10.4f, 1) } ) Skin( "blue", WD, "lap", false, c, n, 0, 8.4f, p, p + 2.94f, (0, 8.4f, p, 2.94f) ); foreach ( int x in new[] { 0, 1 } ) foreach ( int y in new[] { 0, 1 } ) if ( !(x == 1 && y == 1) ) Corner( x * 10.4f, y * 8.4f, x * 2 - 1, y * 2 - 1, f - .06f, p - .02f );
	// garage wing
	float gp = f + 2.72f, gt = gp + .17f, gk = .55f, ge = gt - gk * .4f, gr = gk * 2.7f; foreach ( var (ax, c, n, a, b) in new[] { (true, 3f, -1, 10.4f, 14.8f), (true, 8.4f, 1, 10.4f, 14.8f), (false, 14.8f, 1, 3f, 8.4f) } ) { Skin( "blue", WD, "lap", ax, c, n, a, b, f - .06f, gp ); In( "natural", () => { foreach ( var (s0, s1) in ax && n < 0 ? new[] { (a, 11.1f), (14.1f, b) } : new[] { (a, b) } ) Wb( BRICK_B, ax, c, n, s0, s1, -.1f, -.004f, -.1f, f - .05f ); } ); }
	Skin( "blue", WD, "lap", false, 14.8f, 1, 3, 8.4f, gp, gp + gr, (3, 8.4f, gp, gr) ); Corner( 14.8f, 3, 1, -1, f - .06f, gp - .02f ); Corner( 14.8f, 8.4f, 1, 1, f - .06f, gp - .02f );
	Slope( "roofB", ROOF, 0, 3, 0, 1, gt, gk, 10.4f, 2.6f, 14.8f + r, 2.6f, 14.8f + r, 5.7f, 10.4f, 5.7f ); Slope( "roofB", ROOF, 0, 8.4f, 0, -1, gt, gk, 14.8f + r, 8.8f, 10.4f, 8.8f, 10.4f, 5.7f, 14.8f + r, 5.7f ); Eave( true, 3, -1, 10.44f, 14.8f + r, .4f, ge, 10.4f, 14.8f + r, 14.6f ); Eave( true, 8.4f, 1, 10.44f, 14.8f + r, .4f, ge, 10.4f, 14.8f + r, 14.6f ); Rake( new( 14.8f + r, 2.6f, ge ), new( 14.8f + r, 5.7f, gt + gr ) ); Rake( new( 14.8f + r, 5.7f, gt + gr ), new( 14.8f + r, 8.8f, ge ) ); Ridge( "roofB", new( 10.4f, 5.7f, gt + gr ), new( 14.8f + r, 5.7f, gt + gr ), gk );
	// main roof
	Slope( "roofB", ROOF, 0, 0, 0, 1, zt, k, -r, -o, 10.4f + r, -o, 10.4f + r, 4.2f, -r, 4.2f ); Slope( "roofB", ROOF, 0, 8.4f, 0, -1, zt, k, 10.4f + r, 8.4f + o, -r, 8.4f + o, -r, 4.2f, 10.4f + r, 4.2f ); Eave( true, 0, -1, -r, 10.4f + r, o, ze, -r, 10.4f + r, .3f, 10.1f ); Eave( true, 8.4f, 1, -r, 10.4f + r, o, ze, -r, 10.4f + r, .3f ); foreach ( float x in new[] { -r, 10.4f + r } ) { Rake( new( x, -o, ze ), new( x, 4.2f, zt + 2.94f ) ); Rake( new( x, 4.2f, zt + 2.94f ), new( x, 8.4f + o, ze ) ); } Ridge( "roofB", new( -r, 4.2f, zt + 2.94f ), new( 10.4f + r, 4.2f, zt + 2.94f ), k );
	In( "natural", () => Bx( BRICK_B, -.62f, .0f, 3.3f, 5.1f, 0, f + 2.4f ) ); Chimney( BRICK_B, -.62f, .0f, 3.6f, 4.8f, f + 2.4f, p + 3.9f ); In( "kerb", () => Bx( CC, -.64f, 0, 3.27f, 5.13f, f + 2.4f, f + 2.47f ) );
	// shutters, portico
	foreach ( float z in new[] { f + .6f, f2 + .8f } ) foreach ( float x in new[] { 1.4f, 7.7f } ) foreach ( float s in new[] { x - .52f, x + 1.42f } ) { float h = (z < f2 ? f : f2) + 2.1f; In( "navy", () => { Bx( WD, s, s + .4f, -.05f, -.022f, z, h ); foreach ( var (a, b, c, d) in new[] { (s, s + .05f, z, h), (s + .35f, s + .4f, z, h), (s + .05f, s + .35f, z, z + .07f), (s + .05f, s + .35f, h - .07f, h), (s + .05f, s + .35f, (z + h) / 2 - .035f, (z + h) / 2 + .035f) } ) Bx( WD, a, b, -.068f, -.05f, c, d ); for ( float q = z + .1f; q < h - .1f; q += .055f ) if ( MathF.Abs( q - (z + h) / 2 ) > .06f ) Cap( PL, new( s + .05f, -.056f, q ), new( s + .35f, -.056f, q ), .02f, .03f ); } ); }
	In( "walk", () => Bx( SLAB, 4.1f, 6.3f, -1.5f, 0, 0, f ) ); Steps( 4.1f, 6.3f, -1.5f, f, LAWN ); float pt = f + 2.75f, pw = 1.35f, pk = .5f; foreach ( float x in new[] { 4.3f, 6.1f } ) In( "white", () => { Bx( WD, x - .09f, x + .09f, -1.4f, -1.22f, f, f + 2.35f ); Bx( WD, x - .13f, x + .13f, -1.44f, -1.18f, f, f + .12f ); Bx( WD, x - .13f, x + .13f, -1.44f, -1.18f, f + 2.25f, f + 2.35f ); Bx( WD, x - .08f, x + .08f, -1.2f, -.03f, f + 2.35f, f + 2.55f ); } ); In( "white", () => { Bx( WD, 4.16f, 6.24f, -1.44f, -1.2f, f + 2.35f, f + 2.56f ); Bx( WD, 4.38f, 6.02f, -1.2f, -.03f, f + 2.5f, f + 2.53f ); } );
	Skin( "white", PL, "flat", true, -1.4f, -1, 4.1f, 6.3f, f + 2.55f, f + 3.1f, (4.1f, 6.3f, f + 2.55f, .55f) ); Slope( "roofB", ROOF, 5.2f, 0, 1, 0, pt + pk * 1.1f, pk, 5.2f - pw, -1.65f, 5.2f, -1.65f, 5.2f, 0, 5.2f - pw, 0 ); Slope( "roofB", ROOF, 5.2f, 0, -1, 0, pt + pk * 1.1f, pk, 5.2f, -1.65f, 5.2f + pw, -1.65f, 5.2f + pw, 0, 5.2f, 0 ); foreach ( int q in new[] { -1, 1 } ) Rake( new( 5.2f + q * pw, -1.65f, pt + pk * (1.1f - pw) ), new( 5.2f, -1.65f, pt + pk * 1.1f ) );
	foreach ( int q in new[] { -1, 1 } ) In( "white", () => Bx( WD, 5.2f + q * pw, 5.2f + q * (pw - .02f), -1.65f, 0, pt + pk * (1.1f - pw) - .17f, pt + pk * (1.1f - pw) ) ); KitAny( "light_schoolhouse:black", T( new Vector3( 5.2f, -.75f, f + 2.5f ) ), yaw, home, 9, false ); Light( 5.2f, -.8f, f + 1.9f, 2.4f, .35f ); Porch( 6.45f, 8.4f, 90, f ); In( "walk", () => { Bx( SLAB, 6.5f, 8, 8.4f, 9.3f, 0, f ); Bx( SLAB, 1.4f, 8, 9.3f, 12.4f, 0, .2f ); } );
	// rooms
	Room( .2f, .2f, 3.94f, 8.2f, f, 2.6f, "wWhite", "oak" ); Room( 4.06f, .2f, 6.34f, 6.9f, f, 2.6f, "wWhite", "oak", null ); Room( 4.06f, 7.02f, 6.34f, 8.2f, f, 2.6f, "wGrey", "tile" ); Room( 6.46f, .2f, 10.2f, 3.94f, f, 2.6f, "wWhite", "oak" ); Room( 6.46f, 4.06f, 10.2f, 8.2f, f, 2.6f, "wWhite", "tile" ); Room( 10.426f, 3.2f, 14.6f, 8.2f, g, 2.8f, "wGrey", "conc" ); In( "walk", () => Bx( SLAB, 10.4f, 10.7f, 4.6f, 5.9f, g, g + .1f ) );
	Room( .2f, .2f, 3.94f, 4.9f, f2, 2.6f, "wWhite", "carpet" ); Room( .2f, 5.02f, 3.94f, 8.2f, f2, 2.6f, "wGrey", "tile" ); Room( 4.06f, .2f, 6.34f, 8.2f, f2, 2.6f, "wWhite", null ); Room( 6.46f, .2f, 10.2f, 4.1f, f2, 2.6f, "wWhite", "carpet" ); Room( 6.46f, 4.22f, 10.2f, 8.2f, f2, 2.6f, "wWhite", "carpet" );
	const float vx = 5.09f, v0 = 1.85f, v1 = 5.83f; In( "natural", () => { foreach ( var (a, b, c, d) in new[] { (4.06f, vx, .2f, 8.2f), (vx, 6.34f, .2f, v0), (vx, 6.34f, v1, 8.2f) } ) Quad( OAK, new( a, c, f2 ), new( b, c, f2 ), new( b, d, f2 ), new( a, d, f2 ) ); } );
	In( "ceiling", () => { foreach ( var (a, b, c, d) in new[] { (4.06f, vx, .2f, 6.9f), (vx, 6.34f, .2f, v0), (vx, 6.34f, v1, 6.9f) } ) Quad( PL, new( a, d, f + 2.6f ), new( b, d, f + 2.6f ), new( b, c, f + 2.6f ), new( a, c, f + 2.6f ) ); } );
	In( "white", () => { Bx( WD, vx, vx + .02f, v0, v1, f + 2.58f, f2 + .015f ); Bx( WD, vx, 6.34f, v0, v0 + .02f, f + 2.58f, f2 + .015f ); Bx( WD, vx, 6.34f, v1 - .02f, v1, f + 2.58f, f2 + .015f ); } ); In( "wWhite", () => Quad( PL, new( 6.338f, v1, f + 2.59f ), new( 6.338f, v0, f + 2.59f ), new( 6.338f, v0, f2 + .01f ), new( 6.338f, v1, f2 + .01f ) ) );
	// stair, 1.15 m clear between wall and newel: sixteen risers of 181 mm on 250 mm goings, closed below
	float rise = 2.9f / 16, go = .25f, y0 = 2.08f; In( "wWhite", () => { for ( int i = 0; i < 15; i++ ) Bx( PL, 5.09f, 6.34f, y0 + i * go, y0 + (i + 1) * go, f, f + (i + 1) * rise - .03f ); } ); In( "natural", () => { for ( int i = 0; i < 15; i++ ) Bx( OAK, 5.065f, 6.34f, y0 - .025f + i * go, y0 + (i + 1) * go, f + (i + 1) * rise - .03f, f + (i + 1) * rise ); } );
	In( "white", () =>
	{
		void Post( float x, float y, float z, float h ) { Bx( WD, x - .045f, x + .045f, y - .045f, y + .045f, z, z + h ); Bx( WD, x - .06f, x + .06f, y - .06f, y + .06f, z + h, z + h + .035f ); }
		Post( 5.13f, y0 - .02f, f, 1.1f ); for ( int i = 0; i < 15; i++ ) foreach ( float q in new[] { .065f, .19f } ) { float y = y0 + i * go + q, z = f + (i + 1) * rise; float hand = f + rise + .9f + (y - y0) / go * rise; if ( hand < f + 2.55f ) Bx( WD, 5.115f, 5.145f, y - .015f, y + .015f, z, hand ); }
		Post( vx + .04f, v0 + .03f, f2, 1.0f ); Post( vx + .04f, v1 - .03f, f2, 1.0f ); for ( float y = v0 + .13f; y < v1 - .08f; y += .12f ) Bx( WD, vx + .025f, vx + .055f, y - .015f, y + .015f, f2, f2 + .92f ); for ( float x = vx + .15f; x < 6.32f; x += .12f ) Bx( WD, x - .015f, x + .015f, v0 + .015f, v0 + .045f, f2, f2 + .92f );
	} );
	In( "natural", () => { float z0 = f + rise + .9f; Cap( DARKWD, new( 5.13f, y0, z0 ), new( 5.13f, y0 + 1.5f / rise * go, z0 + 1.5f ), .06f, .05f ); Cap( DARKWD, new( vx + .04f, v0, f2 + .94f ), new( vx + .04f, v1, f2 + .94f ), .06f, .05f ); Cap( DARKWD, new( vx + .04f, v0 + .03f, f2 + .94f ), new( 6.34f, v0 + .03f, f2 + .94f ), .06f, .05f ); } );
	Fit( false );
	// fitted items only: kitchen, bathrooms, fireplace
	Units( "cabB", "topB", true, 8.2f, -1, 8.0f, 10.2f, f, 9.15f ); Units( "cabB", "topB", false, 10.2f, -1, 6.0f, 6.75f, f ); P( "old_cooker", 9.8f, 7.13f, f, 180, .94f ); Splash( true, 8.2f, -1, 8.0f, 10.2f, f, .15f ); Splash( false, 10.2f, -1, 6, 8.2f, f ); Uppers( "cabB", false, 10.2f, -1, 6.0f, 7.8f, f ); Bulb( 8.3f, 6, f + 2.6f ); Bulb( 8.3f, 2, f + 2.6f ); Bulb( 2, 2.2f, f + 2.6f ); Bulb( 2, 6.2f, f + 2.6f ); Bulb( 4.7f, 1.4f, f + 2.6f, 5 ); Bulb( 4.65f, 5.6f, f + 2.6f, 3.5f, .7f );
	P( WC, 5.75f, 7.62f, f, 180 ); P( SINK, 5.24f, 8.19f, f, -90, .8f ); Bulb( 5.2f, 7.5f, f + 2.6f, 2.6f, .8f ); Bathroom( .72f, 6.4f, 90, 1.5f, 7.65f, -90, 2.9f, 8.18f, -90, f2 ); Bulb( 2, 6.4f, f2 + 2.6f, 4 ); Bulb( 2, 2.4f, f2 + 2.6f ); Bulb( 4.7f, 4.4f, f2 + 2.6f ); Bulb( 8.3f, 2, f2 + 2.6f ); Bulb( 8.3f, 6.2f, f2 + 2.6f ); Bulb( 12.4f, 5.4f, g + 2.8f, 6 );
	In( "white", () => { Bx( WD, .2f, .42f, 3.3f, 3.6f, f, f + 1.2f ); Bx( WD, .2f, .42f, 4.8f, 5.1f, f, f + 1.2f ); Bx( WD, .2f, .42f, 3.3f, 5.1f, f + .95f, f + 1.2f ); Bx( WD, .2f, .5f, 3.2f, 5.2f, f + 1.2f, f + 1.26f ); } ); In( "natural", () => { Bx( BRICK_B, .2f, .34f, 3.6f, 3.78f, f, f + .95f ); Bx( BRICK_B, .2f, .34f, 4.62f, 4.8f, f, f + .95f ); Bx( BRICK_B, .2f, .34f, 3.78f, 4.62f, f + .75f, f + .95f ); Bx( SLAB, .2f, .85f, 3.3f, 5.1f, f, f + .03f ); } ); In( "black", () => Bx( BRICK_B, .2f, .23f, 3.78f, 4.62f, f + .03f, f + .75f ) );
	Meter( 10.43f, 2.6f, 0, f ); Condenser( .9f, 9.3f, 90 ); P( "satellite_dish2", 9.6f, 8.44f, p - .5f, 90, 1, false ); Bed2D( .1f, 3.9f, -1, -.03f ); Bed2D( 6.5f, 10.2f, -1, -.03f ); foreach ( float x in new[] { .7f, 2.05f, 3.4f, 7.1f, 8.4f, 9.6f } ) { Shrub( x, -.55f, .7f ); Flowers( x + .6f, -.8f ); }
	// a lived-in outside: mat and pots at the doors, things on the patio, things that lean where they are used
	K( "mat_door:grey", 5.2f, -.4f, f, -90, 0, 0, false ); K( "planter_square:white", 4.35f, -.35f, f, 0 ); K( "planter_square:white", 6.08f, -.35f, f, 0 ); K( "table_garden_round:green", 3.7f, 10.9f, .2f, 0 ); K( "chair_bistro:green", 2.9f, 10.7f, .2f, 10 ); K( "bench_curved_stone", 5.2f, 16.8f, LAWN, -90 ); K( "bird_bath:sand", 5.2f, 15.4f, LAWN, 0 );
}
Close();

// ================================================================ 3. Cross-gabled cottage with a porch, lightly furnished
Open( "Porch house 18", new Vector3( -866, 574, 75 ), 0 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; sofa=sofa_tuxedo:blush; arm=armchair_tub:stone; low=table_coffee_oval:oak; table=table_pedestal:white; chair=chair_bentwood; pic=picture_blocks picture_sea; ward=wardrobe_cottage; fridge=fridge_retro; cooker=cooker_enamel:cream; basin=basin_cabinet; bed2=bed_iron_double:white_blue; night=nightstand_round:white; nlamp=lamp_table_column; bath=bathtub_claw:brass; mirror=mirror_round:oak; flat=light_flush light_flush_drum light_schoolhouse; curt=curtain_half:sage curtain_pair:white; curtl=curtain_tied:white; rug=rug_round:warm; porch=light_wall_lantern; bench=bench_plank:foam" );
{
	float f = FF, p = f + 2.72f, o = .4f, k = .6f, zt = p + .17f, ze = zt - k * o, r = .4f, W = 13, D = 10.4f;
	Hole( "W", true, 0, .2f, 1.3f, 4.3f, f + .6f, f + 2.1f, 3, 0, null, "curtA" ); Hole( "W", false, 0, .2f, 2, 3.3f, f + .8f, f + 2.1f, 1 ); Hole( "W", false, 0, .2f, 7.8f, 9, f + 1.05f, f + 2.1f ); Hole( "W", false, 5.6f, 5.4f, 1, 2.1f, f + .8f, f + 2.1f ); Hole( "F", true, 3.6f, 3.8f, 6.1f, 7.2f, f, f + 2.12f, 1, 1, "wooden_door_01a", null, 100, new Color( .55f, .33f, .1f ) ); Hole( "W", true, 3.6f, 3.8f, 9.2f, 11.2f, f + .8f, f + 2.1f, 2, 0, null, "curtB" );
	Hole( "W", false, W, W - .2f, 4.5f, 5.6f, f + .8f, f + 2.1f ); Hole( "W", false, W, W - .2f, 8.3f, 9.6f, f + .8f, f + 2.1f, 1, 0, null, "curtB" ); Hole( "F", true, D, D - .2f, 4.1f, 5.2f, f, f + 2.12f, 1, 1, "wooden_door_01e" ); Hole( "W", true, D, D - .2f, 1.3f, 2.8f, f + 1.05f, f + 2.1f, 2 ); Hole( "W", true, D, D - .2f, 6.4f, 7.1f, f + 1.4f, f + 2.1f ); Hole( "W", true, D, D - .2f, 9.9f, 11.6f, f + .8f, f + 2.1f, 2 );
	Hole( "O", true, 5.94f, 6.06f, 1.5f, 4.1f, f, f + 2.25f ); Hole( "O", false, 5.4f, 5.52f, 4.1f, 5.6f, f, f + 2.25f ); Hole( "X", false, 7.5f, 7.5f, 6.4f, 7.5f, f, f + 2.6f ); Hole( "D", true, 6.4f, 6.28f, 7.75f, 8.8f, f, f + 2.1f, 1, 0, "wooden_door_01b" ); Hole( "D", true, 7.5f, 7.62f, 5.7f, 6.75f, f, f + 2.1f, 1, 0, "wooden_door_01b" ); Hole( "D", true, 7.5f, 7.62f, 8.4f, 9.45f, f, f + 2.1f, 1, 0, "wooden_door_01b" ); Hole( "D", false, 11.4f, 11.52f, 6.43f, 7.47f, f, f + 2.1f, 1, 0, "wooden_door_01d", null, 0 );
	foreach ( var (ax, c, n, a, b) in new[] { (true, 0f, -1, 0f, 5.6f), (false, 5.6f, 1, 0f, 3.6f), (true, 3.6f, -1, 5.6f, W), (false, W, 1, 3.6f, D), (true, D, 1, 0f, W), (false, 0f, -1, 0f, D) } ) { Skin( "sage", PL, "batten", ax, c, n, a, b, f - .05f, p ); In( "natural", () => { foreach ( var (s0, s1) in ax && n > 0 ? new[] { (a, 3.9f), (5.4f, b) } : new[] { (a, b) } ) Wb( BRICK_B, ax, c, n, s0, s1, -.1f, .05f, -.1f, f - .06f ); } ); In( "white", () => { foreach ( var (s0, s1) in ax && c == 3.6f ? new[] { (a, 6f), (7.3f, b) } : ax && n > 0 ? new[] { (a, 4f), (5.3f, b) } : new[] { (a, b) } ) Wb( WD, ax, c, n, s0, s1, 0, .045f, f - .06f, f + .06f ); } ); }
	Skin( "cream", WD, "lap", true, 0, -1, 0, 5.6f, p, p + 1.68f, (0, 5.6f, p, 1.68f) ); foreach ( var (c, n) in new[] { (0f, -1), (W, 1) } ) { Skin( "cream", WD, "lap", false, c, n, 3.6f, D, p, p + 2.04f, (3.6f, D, p, 2.04f) ); In( "white", () => Wb( WD, false, c, n, 3.6f, D, 0, .045f, p - .08f, p + .06f ) ); } In( "white", () => { Bx( WD, 0, 5.6f, -.045f, 0, p - .08f, p + .06f ); Bx( WD, 2.76f, 2.84f, -r + .02f, -r + .08f, zt + .8f, zt + 1.55f ); Cap( PL, new( 1.55f, -r + .05f, zt + .82f ), new( 4.05f, -r + .05f, zt + .82f ), .06f, .1f ); } );
	foreach ( var (x, y, nx, ny) in new[] { (0f, 0f, -1, -1), (5.6f, 0f, 1, -1), (W, 3.6f, 1, -1), (W, D, 1, 1), (0f, D, -1, 1) } ) Corner( x, y, nx, ny, f - .05f, p - .02f );
	// roofs: main gable, front cross gable, low porch roof
	float zr = zt + 2.04f, zw = zt + 1.68f, pk = .13f, pe = zt - pk * 2.55f; Slope( "roofC", ROOF, 0, 3.6f, 0, 1, zt, k, -r, 3.6f - r, 2.8f, 6.4f, 2.8f, 7, -r, 7 ); Slope( "roofC", ROOF, 0, 3.6f, 0, 1, zt, k, 2.8f, 6.4f, 5.6f, 3.6f, 5.6f, 7, 2.8f, 7 ); Slope( "roofC", ROOF, 0, 3.6f, 0, 1, zt, k, 5.6f, 3.6f, W + r, 3.6f, W + r, 7, 5.6f, 7 ); Slope( "roofC", ROOF, 0, D, 0, -1, zt, k, W + r, D + o, -r, D + o, -r, 7, W + r, 7 );
	Slope( "roofC", ROOF, 0, 0, 1, 0, zt, k, -o, -r, 2.8f, -r, 2.8f, 6.4f, -o, 3.6f - o ); Slope( "roofC", ROOF, 5.6f, 0, -1, 0, zt, k, 2.8f, -r, 5.6f, -r, 5.6f, 3.6f, 2.8f, 6.4f ); Slope( "roofC", ROOF, 5.6f, 0, -1, 0, zt, k, 5.6f, -r, 5.6f + o, -r, 5.6f + o, 1.76f, 5.6f, 3.6f ); Slope( "roofB", FLATROOF, 0, 3.6f, 0, 1, zt, pk, 5.6f, 1.05f, W + r, 1.05f, W + r, 3.62f, 5.6f, 3.62f );
	Eave( false, 0, -1, -r, 3.6f - o, o, ze, 0, 3.6f - o, .3f ); Eave( false, 5.6f, 1, -r, .95f, o, ze, 0, 1.05f ); Eave( true, D, 1, -r, W + r, o, ze, -r, W + r, .3f, W - .4f ); Eave( true, 3.6f, -1, 5.7f, W + r, 2.55f, pe, 5.7f, 5.71f ); Ridge( "roofC", new( -r, 7, zr ), new( W + r, 7, zr ), k ); Ridge( "roofC", new( 2.8f, -r, zw ), new( 2.8f, 6.4f, zw ), k );
	Rake( new( -o, -r, ze ), new( 2.8f, -r, zw ) ); Rake( new( 2.8f, -r, zw ), new( 5.6f + o, -r, ze ) ); Rake( new( -r, 3.6f - r, ze ), new( -r, 7, zr ) ); Rake( new( -r, 7, zr ), new( -r, D + o, ze ) ); Rake( new( W + r, 3.6f, zt ), new( W + r, 7, zr ) ); Rake( new( W + r, 7, zr ), new( W + r, D + o, ze ) ); Rake( new( W + r, 1.05f, pe ), new( W + r, 3.6f, zt ) );
	// porch
	In( "natural", () => Bx( OAK, 5.6f, W, 1.3f, 3.6f, f - .06f, f ) ); In( "white", () => Bx( WD, 5.65f, W, 1.26f, 1.3f, .1f, f ) ); In( "natural", () => Bx( BRICK_B, W - .05f, W, 1.3f, 3.6f, 0, f - .06f ) ); float bt = pe + pk * .4f - .17f; In( "white", () =>
	{
		Bx( WD, 5.66f, W, 1.4f, 1.55f, bt - .2f, bt + .01f ); Bx( WD, W - .15f, W, 1.55f, 3.6f, bt - .2f, bt + .01f ); foreach ( float x in new[] { 5.78f, 7.75f, 10.35f, W - .075f } ) { Bx( WD, x - .065f, x + .065f, 1.41f, 1.54f, f, bt - .2f ); Bx( WD, x - .1f, x + .1f, 1.375f, 1.575f, f, f + .16f ); Bx( WD, x - .1f, x + .1f, 1.375f, 1.575f, bt - .3f, bt - .2f ); }
		foreach ( var (a, b) in new[] { (7.82f, 10.28f), (10.42f, W - .14f) } ) { Bx( WD, a, b, 1.45f, 1.5f, f + .82f, f + .88f ); Bx( WD, a, b, 1.455f, 1.495f, f + .07f, f + .12f ); for ( float x = a + .08f; x < b; x += .13f ) Bx( WD, x - .016f, x + .016f, 1.46f, 1.49f, f + .12f, f + .82f ); } Bx( WD, W - .1f, W - .05f, 1.55f, 3.58f, f + .82f, f + .88f ); Bx( WD, W - .095f, W - .055f, 1.55f, 3.58f, f + .07f, f + .12f ); for ( float y = 1.65f; y < 3.55f; y += .13f ) Bx( WD, W - .09f, W - .06f, y - .016f, y + .016f, f + .12f, f + .82f );
	} );
	Steps( 5.95f, 7.55f, 1.3f, f, LAWN ); K( "light_wall_globe:black", 5.85f, 3.55f, f + 1.95f, -90, 0, 0, false ); K( "light_wall_globe:black", 7.45f, 3.55f, f + 1.95f, -90, 0, 0, false ); Light( 6.7f, 2.9f, f + 1.9f, 3.5f, .8f ); P( "bench_plastic", 10.2f, 3.15f, f, -90, .85f ); Porch( 3.75f, D + .03f, 90, f ); In( "walk", () => Bx( SLAB, 3.9f, 5.4f, D, D + 1, 0, f ) ); Steps( 3.9f, 5.4f, D + 1, f, LAWN, 1 );
	// rooms
	Room( .2f, .2f, 5.4f, 5.94f, f, 2.6f, "wGreen", "oak" ); Room( .2f, 6.06f, 5.4f, D - .2f, f, 2.6f, "wWarm", "tile" ); Room( 5.52f, 3.8f, 7.5f, 7.5f, f, 2.6f, "wWarm", "oak" ); Room( 7.5f, 6.4f, 11.4f, 7.5f, f, 2.6f, "wWarm", "oak" ); Room( 7.62f, 3.8f, W - .2f, 6.28f, f, 2.6f, "wTerra", "carpet" ); Room( 11.52f, 6.4f, W - .2f, 7.5f, f, 2.6f, "wWhite", "oak" ); Room( 5.52f, 7.62f, 8.14f, D - .2f, f, 2.6f, "tile", "tile" ); Room( 8.26f, 7.62f, W - .2f, D - .2f, f, 2.6f, "wGrey", "carpetB" );
	Fit( false );
	P( SOFA2, .75f, 4.3f, f, 0 ); P( ARMCH, 3.7f, 1.0f, f, 140 ); P( LOWT, 1.95f, 4.3f, f, 0, .9f ); P( PIC1, .205f, 4.9f, f + 1.6f, 0, 1.1f, false ); RugAt( 1.1f, 3.3f, 3.0f, 5.4f, f ); Bulb( 2.8f, 3, f + 2.6f ); Bulb( 2.8f, 8, f + 2.6f ); Bulb( 6.5f, 5.4f, f + 2.6f, 4 ); Bulb( 9.5f, 6.95f, f + 2.6f, 3.5f, .7f ); Bulb( 10.2f, 5, f + 2.6f ); Bulb( 10.5f, 8.9f, f + 2.6f );
	Units( "cream", "top", true, D - .2f, -1, .2f, 3.4f, f, 2.05f ); Units( "cream", "top", false, .2f, 1, 7.45f, 9.55f, f ); P( "old_cooker", .6f, 7.05f, f, 0, .95f ); P( "fridge", 4.95f, 8.4f, f, 180, .8f ); Splash( true, D - .2f, -1, .2f, 3.6f, f, .15f ); Splash( false, .2f, 1, 6.65f, D - .2f, f, .15f ); Uppers( "cream", true, D - .2f, -1, 2.95f, 3.4f, f ); Uppers( "cream", false, .2f, 1, 6.65f, 7.6f, f );
	P( TABLE, 2.5f, 7.9f, f, 0 ); P( CHAIR, 1.95f, 7.9f, f, 0, .92f ); P( CHAIR, 3.1f, 8.0f, f, 172, .92f );
	Bed( false, W - .2f, -1, 5.0f, 1.5f, f ); P( "wardrobe01", 8.05f, 4.7f, f, 0, .95f ); for ( int i = 0; i < 4; i++ ) P( CARTON, 12.3f - (i % 2) * .85f, 9.75f - (i / 3) * .5f, f + .3f + (i == 2 ? .61f : 0), 5 * i, 1, true ); Bathroom( 6.85f, 9.74f, 0, 7.6f, 8.85f, 180, 5.53f, 8.95f, 0, f ); Bulb( 6.8f, 8.7f, f + 2.6f, 3.5f );
	Meter( W + .02f, 6.6f, 0, f ); Condenser( 11.6f, D + .9f, 90 ); Bed2D( .1f, 5.5f, -.95f, -.05f ); foreach ( float x in new[] { .7f, 2.1f, 3.5f, 4.9f } ) { Shrub( x, -.5f, .7f ); Flowers( x + .65f, -.75f ); } Bed2D( 7.8f, 12.9f, .5f, 1.24f ); foreach ( float x in new[] { 8.4f, 9.7f, 11.1f, 12.4f } ) { Shrub( x, .85f, .6f ); Flowers( x + .6f, .75f ); }
	// garden shed at the end of the drive
	float sx = 14.8f, sy = 13, sw = 2.6f, sd = 2.6f, sp = 2.2f; foreach ( var (ax, c, n, a, b) in new[] { (true, sy, -1, sx, sx + sw), (true, sy + sd, 1, sx, sx + sw), (false, sx, -1, sy, sy + sd), (false, sx + sw, 1, sy, sy + sd) } ) Skin( "red", WD, "lap", ax, c, n, a, b, .16f, sp ); foreach ( var (c, n) in new[] { (sy, -1), (sy + sd, 1) } ) Skin( "red", WD, "lap", true, c, n, sx, sx + sw, sp, sp + .78f, (sx, sx + sw, sp, .78f) ); foreach ( int x in new[] { 0, 1 } ) foreach ( int y in new[] { 0, 1 } ) Corner( sx + x * sw, sy + y * sd, x * 2 - 1, y * 2 - 1, .16f, sp );
	Slope( "roofC", ROOF, sx, 0, 1, 0, sp + .17f, .6f, sx - .2f, sy - .2f, sx + 1.3f, sy - .2f, sx + 1.3f, sy + sd + .2f, sx - .2f, sy + sd + .2f ); Slope( "roofC", ROOF, sx + sw, 0, -1, 0, sp + .17f, .6f, sx + 1.3f, sy - .2f, sx + sw + .2f, sy - .2f, sx + sw + .2f, sy + sd + .2f, sx + 1.3f, sy + sd + .2f ); foreach ( float y in new[] { sy - .2f, sy + sd + .2f } ) { Rake( new( sx - .2f, y, sp + .05f ), new( sx + 1.3f, y, sp + .95f ) ); Rake( new( sx + 1.3f, y, sp + .95f ), new( sx + sw + .2f, y, sp + .05f ) ); }
	Ridge( "roofC", new( sx + 1.3f, sy - .2f, sp + .95f ), new( sx + 1.3f, sy + sd + .2f, sp + .95f ), .6f ); In( "white", () => { foreach ( float x in new[] { sx + .5f, sx + 1.3f } ) { Bx( WD, x + .01f, x + .79f, sy - .05f, sy - .02f, .2f, 2.05f ); Bx( WD, x + .01f, x + .1f, sy - .07f, sy - .05f, .2f, 2.05f ); Bx( WD, x + .7f, x + .79f, sy - .07f, sy - .05f, .2f, 2.05f ); foreach ( float z in new[] { .2f, 1.05f, 1.95f } ) Bx( WD, x + .1f, x + .7f, sy - .07f, sy - .05f, z, z + .1f ); } } ); In( "kerb", () => Bx( CC, sx - .1f, sx + sw + .1f, sy - .5f, sy + sd + .1f, .02f, .16f ) );
	// a lived-in outside: mat and pots at the doors, things on the patio, things that lean where they are used
	K( "mat_door:red", 6.65f, 3.3f, f, -90, 0, 0, false ); K( "chair_adirondack:butter", 12.1f, 2.75f, f, 215 ); K( "table_side_teak", 11.45f, 3.2f, f, 0 ); K( "pot_belly:turq", 5.95f, 3.3f, f, 0 ); K( "planter_trough:white", 8.95f, 1.8f, f, 90 ); K( "coat_stand", 5.8f, 4.1f, f, 90 ); K( "plant_palm:woven", 4.95f, 5.62f, f, 0 ); K( "lamp_floor_tripod", .65f, 2.75f, f, 0 ); K( "bookcase_ladder:white", 5.18f, 2.75f, f, 180 ); K( "hose_reel:turq", 1.0f, D, LAWN + .85f, 90, 0, 0, false ); K( "yard_line_rotary:green", 9.4f, 16.4f, LAWN, 0 ); K( "kennel_dog", 11.6f, 13.9f, LAWN, -120 ); K( "bike_basket", 13.4f, 5.2f, LAWN, 90 );
}
Close();

// ================================================================ street, plots and gardens (world x and y)
Open( "Street and gardens", new Vector3( 0, 0, 75 ), 0 ); Taste( "wc=toilet_close; wash=basin_pedestal; dchair=chair_upholstered:grey; bench=bench_plank; table=table_garden_slat; gchair=chair_teak_dining" );
var roadDoc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) ).RootElement.EnumerateArray().ToList();
System.Text.Json.JsonElement Get( System.Text.Json.JsonElement e, string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
int fernAt = roadDoc.FindIndex( e => Get( e, "id" ).GetString() == "fern" ); var lane = Get( roadDoc[fernAt], "pts" ).EnumerateArray().Select( q => new Vector2( q[0].GetSingle(), q[1].GetSingle() ) ).OrderBy( q => q.x ).ToArray(); float lift = fernAt * .003f;
float Yc( float x ) { if ( x <= lane[0].x ) return lane[0].y + (lane[0].x - x) * -.0445f; for ( int i = 1; i < lane.Length; i++ ) if ( x <= lane[i].x ) return MathX.Lerp( lane[i - 1].y, lane[i].y, (x - lane[i - 1].x) / (lane[i].x - lane[i - 1].x) ); return lane[^1].y; }
const float E0 = -904, E1 = -778; var cuts = new[] { new[] { (-811.9f, -805.9f), (-851.9f, -847.9f) }, new[] { (-818.6f, -814.8f), (-846f, -841f) } };
{
	var yards = new[] { new[] { (-874.2f, -801.8f, 596.1f, 0f) }, new[] { (-826.2f, -797.8f, 524.4f, 0f), (-858.2f, -829.8f, 523.8f, 0f) } };
	// Lawns end where somebody stops mowing: at the back fence of a plot, otherwise in a wavy line not far from the pavement. yards: x from, x to, y of the edge, share of waviness.
	float Smo( float a, float b, float t ) { t = Math.Clamp( (t - a) / (b - a), 0, 1 ); return t * t * (3 - 2 * t); }
	float Far( int side, float x )
	{
		int s = side == 0 ? 1 : -1; float b = Yc( x ) + s * 6.9f, d = MathF.Min( x - E0, E1 - x ), wob = 1.2f * MathF.Sin( x * .43f + side * 2 ) + .7f * MathF.Sin( x * 1.07f + side ) + .4f * MathF.Sin( x * 2.3f ), dep = 1.8f + 9 * Smo( 0, 16, d ) + wob * Smo( 0, 6, d );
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
		// lawns, with the vacant lot left as graded earth
		for ( float x0 = E0; x0 < E1 - .01f; x0 += 1 )
		{
			float x = x0; bool lot = side == 1 && x >= -858 && x < -830; float ya = Yc( x ) + s * 6.9f, yb = Yc( x + 1 ) + s * 6.9f, fa = Far( side, x ), fb = Far( side, x + 1 ); int n = 5;
			In( lot ? "mulch" : "lawn", () => { for ( int j = 0; j < n; j++ ) { float t0 = j / (float)n, t1 = (j + 1f) / n; Up4( lot ? DIRT : GRASS, new( x, MathX.Lerp( ya, fa, t0 ), LAWN ), new( x + 1, MathX.Lerp( yb, fb, t0 ), LAWN ), new( x + 1, MathX.Lerp( yb, fb, t1 ), LAWN ), new( x, MathX.Lerp( ya, fa, t1 ), LAWN ) ); } } );
			In( "lawn", () => Up4( GRASS, new( x, fa, LAWN ), new( x + 1, fb, LAWN ), new( x + 1, fb + s * .6f, -.08f ), new( x, fa + s * .6f, -.08f ) ) );
		}
		In( "lawn", () => { foreach ( var (x, o) in new[] { (E0, -1.5f), (E1, 1.5f) } ) { float fe = Far( side, x ); Up4( GRASS, new( x, Yc( x ) + s * 4.17f, .14f ), new( x, fe, LAWN ), new( x + o, fe, -.08f ), new( x + o, Yc( x ) + s * 4.17f, -.08f ) ); } } );
	}
	// turning circle at the lane end
	var hub = new Vector3( -913, Yc( -913 ), lift + .035f ); In( "natural", () => { for ( int i = 0; i < 32; i++ ) { Vector3 Q( int j, float r, float z ) => new( hub.x + MathF.Cos( j * MathF.PI / 16 ) * r, hub.y + MathF.Sin( j * MathF.PI / 16 ) * r, z ); foreach ( var (r0, r1, z0, z1) in new[] { (.01f, 4f, hub.z + .03f, hub.z + .015f), (4f, 8.6f, hub.z + .015f, hub.z - .01f), (8.6f, 9.1f, hub.z - .01f, -.2f) } ) Up4( ASPH, Q( i, r0, z0 ), Q( i, r1, z1 ), Q( i + 1, r1, z1 ), Q( i + 1, r0, z0 ) ); } } );
	In( "kerb", () => { for ( int i = 0; i < 32; i++ ) { float am = (i + .5f) * MathF.PI / 16; if ( MathF.Cos( am ) > .8f ) continue; Vector3 Q( int j, float r, float z ) => new( hub.x + MathF.Cos( j * MathF.PI / 16 ) * r, hub.y + MathF.Sin( j * MathF.PI / 16 ) * r, z ); Quad( CC, Q( i, 8.6f, .15f ), Q( i, 8.6f, -.1f ), Q( i + 1, 8.6f, -.1f ), Q( i + 1, 8.6f, .15f ) ); Up4( CC, Q( i, 8.6f, .15f ), Q( i, 8.76f, .15f ), Q( i + 1, 8.76f, .15f ), Q( i + 1, 8.6f, .15f ) ); Quad( CC, Q( i, 8.76f, -.1f ), Q( i, 8.76f, .15f ), Q( i + 1, 8.76f, .15f ), Q( i + 1, 8.76f, -.1f ) ); } } );
	// drives and front paths
	void Ramp( string key, string m, float x0, float x1, float ya, float za, float yb, float zb, float joint )
	{
		if ( yb < ya ) (ya, yb, za, zb) = (yb, ya, zb, za); int n = Math.Max( 1, (int)MathF.Round( (yb - ya) / joint ) );
		for ( int i = 0; i < n; i++ ) { float a = ya + (yb - ya) * i / n + .006f, b = ya + (yb - ya) * (i + 1) / n - .006f, z0 = MathX.Lerp( za, zb, i / (float)n ), z1 = MathX.Lerp( za, zb, (i + 1f) / n ); In( key, () => { Quad( m, new( x0, a, z0 ), new( x1, a, z0 ), new( x1, b, z1 ), new( x0, b, z1 ) ); Quad( m, new( x0, b, .02f ), new( x0, a, .02f ), new( x0, a, z0 ), new( x0, b, z1 ) ); Quad( m, new( x1, a, .02f ), new( x1, b, .02f ), new( x1, b, z1 ), new( x1, a, z0 ) ); Quad( m, new( x0, a, .02f ), new( x1, a, .02f ), new( x1, a, z0 ), new( x0, a, z0 ) ); Quad( m, new( x1, b, .02f ), new( x0, b, .02f ), new( x0, b, z1 ), new( x1, b, z1 ) ); } ); }
	}
	float gz = FF - .2f; Ramp( "drive", SLAB, -811.7f, -806.1f, Yc( -809 ) + 6.95f, .15f, 573.9f, gz, 2.1f ); Ramp( "drive", SLAB, -851.7f, -848.1f, Yc( -850 ) + 6.95f, .15f, 586.6f, .15f, 2.4f ); Ramp( "drive", SLAB, -818.4f, -815f, Yc( -816.7f ) - 6.95f, .15f, 542.2f, gz, 2.1f );
	Ramp( "walk", SLAB, -815.7f, -814.2f, Yc( -815 ) + 6.92f, .15f, 574.2f, .15f, 1.5f ); Ramp( "walk", SLAB, -860f, -858.5f, Yc( -859 ) + 6.92f, .15f, 575, .15f, 1.5f ); Ramp( "walk", SLAB, -809.95f, -808.45f, Yc( -809 ) - 6.92f, .15f, 547.3f, .15f, 1.5f ); In( "walk", () => Bx( SLAB, -814.2f, -811.8f, 571.6f, 572.9f, .02f, .152f ) );
	// boundary fences and hedges
	foreach ( var (a, b, c, d) in new[] { (-874f, 596f, -802f, 596f), (-874f, 580f, -874f, 596f), (-838f, 580f, -838f, 596f), (-802f, 580f, -802f, 596f), (-874f, 580f, -866.1f, 580f), (-847.6f, 580f, -838f, 580f), (-838f, 580.5f, -826.6f, 580.5f), (-805.5f, 580f, -803.1f, 580f), (-826f, 524.5f, -798f, 524.5f), (-826f, 524.5f, -826f, 541f), (-798f, 524.5f, -798f, 541f), (-803.4f, 541f, -798f, 541f), (-826f, 541f, -818.9f, 541f) } ) { Fence( a, b, c, d, 1.75f, "fence" ); cancellationToken.ThrowIfCancellationRequested(); }
	foreach ( var (a, b) in new[] { (-874f, -860.2f), (-858.3f, -852.2f) } ) { float ya = Yc( a ) + 7.25f, yb = Yc( b ) + 7.25f; Fence( a, ya, b, yb, .95f, "white" ); } Fence( -874, Yc( -874 ) + 7.25f, -874, 580, .95f, "white" );
	foreach ( float y in new[] { 550.9f, 547.6f, 544.3f } ) P( "beech_hedge_40x128", -798.4f, y, LAWN, 0, 1, true, new Color( .9f, 1, .75f ) ); foreach ( float y in new[] { 569.5f, 572.8f, 576.1f } ) P( "beech_hedge_40x128", -837.6f, y, LAWN, 0, 1, true, new Color( .9f, 1, .75f ) );
	// street furniture
	foreach ( var (x, s) in new[] { (-790f, 1), (-834f, 1), (-880f, 1), (-812f, -1), (-864f, -1) } ) P( "street_lamp_short", x, Yc( x ) + s * 4.75f, .14f, s > 0 ? -90 : 90, .85f ); float[] tp = { -781, -823, -862, -901 }; foreach ( float x in tp ) P( "telegraph_pole", x, Yc( x ) - 7.6f, .1f, 90 );
	void Wire( Vector3 a, Vector3 b, float sag, int n = 8 ) => In( "wire", () => { Vector3 Q( int i ) { float t = i / (float)n; return Vector3.Lerp( a, b, t ) - Vector3.Up * sag * 4 * t * (1 - t); } for ( int i = 0; i < n; i++ ) Cap( PL, Q( i ), Q( i + 1 ), .014f, .014f ); } );
	for ( int i = 0; i + 1 < tp.Length; i++ ) foreach ( float d in new[] { -.24f, .24f } ) Wire( new( tp[i], Yc( tp[i] ) - 7.6f + d, 7.75f ), new( tp[i + 1], Yc( tp[i + 1] ) - 7.6f + d, 7.75f ), .8f ); Wire( new( -823, Yc( -823 ) - 7.6f, 7.7f ), new( -814.6f, 545.1f, 5.6f ), .25f ); Wire( new( -823, Yc( -823 ) - 7.6f, 7.7f ), new( -826.9f, 577, 3.0f ), .4f ); Wire( new( -862, Yc( -862 ) - 7.6f, 7.7f ), new( -866, 573.8f, 3.4f ), .4f );
	Mailbox( -812.9f, Yc( -812.9f ) + 4.65f, -90 ); Mailbox( -857.6f, Yc( -857.6f ) + 4.65f, -90 ); Mailbox( -813.6f, Yc( -813.6f ) - 4.65f, 90 ); P( DEAD, -783, Yc( -783 ) + 4.8f, .13f, 0, .9f );
	foreach ( var (x, y, t) in new[] { (-805.2f, 578.6f, -90f), (-805.2f, 577.8f, -86f), (-852.6f, 582.4f, -85f), (-819.5f, 543.6f, 94f), (-819.5f, 542.8f, 88f) } ) P( WBIN, x, y, .13f, t, .9f, true, x > -806 && y > 578 ? new Color( .5f, .6f, .75f ) : (Color?)null ); P( "vista_car", -850, 571.8f, .15f, 90 ); P( "vista_pickup", -807.6f, 570.4f, .19f, 90 );
	// back gardens
	P( "bench_table_01", -859, 590.5f, LAWN, 12 ); P( TABLE, -815.4f, 586.9f, .2f, 90 ); foreach ( var (x, y, t) in new[] { (-815.8f, 586.05f, 90f), (-814.9f, 586.1f, 84f), (-815.8f, 587.75f, -95f), (-814.7f, 588.0f, -78f) } ) P( PCHAIR, x, y, .2f, t ); P( "wheelbarrow", -834.8f, 594, LAWN, 20 );
	Bed2D( -837.6f, -827, 594.4f, 595.7f ); Bed2D( -873.6f, -862, 594.4f, 595.7f ); Bed2D( -825.6f, -812, 524.9f, 526f ); for ( int i = 0; i < 6; i++ ) { Shrub( -836.5f + i * 1.8f, 595, .85f ); Shrub( -872.5f + i * 1.9f, 595, .85f ); Shrub( -824.6f + i * 2.2f, 525.4f, .85f ); Flowers( -835.8f + i * 1.8f, 594.7f ); Flowers( -823.6f + i * 2.2f, 525.6f ); }
	 foreach ( var (id, x, y, s) in new[] { ("weed_tree_large", -821.5f, 570.6f, .75f), ("oak_tree_3", -868.5f, 569.8f, .7f), ("weed_tree_large", -801.8f, 549.2f, .7f), ("oak_tree_3", -832.5f, 589.5f, .6f), ("oak_tree_3", -869, 589.5f, .85f), ("oak_tree_3", -803.5f, 529.5f, .55f), ("oak_tree_3", -790.5f, 573, .95f), ("weed_tree_large", -786, 584, .9f), ("oak_tree_3", -787, 541, .65f), ("oak_tree_3", -870, 541, .9f), ("oak_tree_3", -880, 532, .8f), ("weed_tree_large", -890, 543, 1f), ("oak_tree_3", -889, 584, .8f), ("oak_tree_3", -897, 573, 1f), ("weed_tree_large", -881, 574, .85f) } ) P( id, x, y, Lz( x, y ) - .04f, R( 0, 360 ), s, true );
	Fringe();
	for ( int i = 0; i < 34; i++ ) { float x = R( -902, -879 ); bool n = i % 2 == 0; float y = n ? R( 572, 596 ) : R( 524, 545 ); P( new[] { "grass_clump_a", "grass_clump_b", "tallgrass_c", "weed_tree_small", "weed_tree_small" }[rnd.Next( 5 )], x, y, Lz( x, y ) - .02f, R( 0, 360 ), R( .6f, .95f ), false ); } for ( int i = 0; i < 14; i++ ) { float x = R( -796, -780 ); P( rnd.Next( 2 ) == 0 ? "grass_clump_a" : "weed_tree_small", x, i % 2 == 0 ? R( 578, 595 ) : R( 525, 538 ), -.02f, R( 0, 360 ), R( .5f, .8f ), false ); }
	// vacant plot: panel fence, open gateway, sign, materials along the west edge
	void Panels( float x0, float y0, float x1, float y1, int n ) { var a = new Vector2( x0, y0 ); var b = new Vector2( x1, y1 ); float len = (b - a).Length / n, t = MathF.Atan2( y1 - y0, x1 - x0 ) * 180 / MathF.PI; for ( int i = 0; i < n; i++ ) { var q = a + (b - a) * i / n; var g = P( "fence_panel_large", q.x, q.y, .19f, t, 1 ); g.WorldScale = new Vector3( len / 3.34f, 1, 1 ); P( "fencing_feet", q.x, q.y, LAWN, t, 1.3f ); } P( "fencing_feet", b.x, b.y, LAWN, t, 1.3f ); }
	Panels( -857.5f, 524.2f, -830.5f, 524.2f, 8 ); Panels( -857.5f, 524.2f, -857.5f, 552.6f, 9 ); Panels( -830.5f, 524.2f, -830.5f, 553f, 9 ); Panels( -857.5f, 552.6f, -846.2f, 552.9f, 3 ); Panels( -840.8f, 553, -830.5f, 553, 3 ); Panels( -846.2f, 552.9f, -847.3f, 549.8f, 1 );
	In( "natural", () => Up4( GRAV, new( -846, 550.6f, .132f ), new( -841, 550.6f, .132f ), new( -841, 553.5f, .145f ), new( -846, 553.4f, .145f ) ) );
	foreach ( var (id, x, y, t) in new[] { ("plywood_stack", -856.3f, 528.5f, 0f), (PALLET, -856.2f, 531.4f, 0f), ("bulkbaga2", -856.2f, 534.2f, 8f), ("bulkbaga2", -856.1f, 535.6f, -5f), ("pipe_stack", -856.5f, 539, 0f), (MIXER, -856.3f, 541.8f, 30f), ("wheelbarrow", -856.2f, 543.6f, 100f), (PALLET, -856.2f, 546.2f, 3f), (CONE, -846.6f, 554.2f, 0f), (CONE, -840.4f, 554.2f, 0f) } ) P( id, x, y, id == CONE ? .15f : LAWN, t, id == MIXER ? 1.5f : 1 );
	In( "natural", () => { for ( int l = 0; l < 6; l++ ) for ( int i = 0; i < 5; i++ ) for ( int j = 0; j < 4; j++ ) { bool q = l % 2 == 0; float x = -857.0f + (q ? i * .23f : j * .29f), y = 530.7f + (q ? j * .33f : i * .27f); Bx( BRICK_A, x, x + (q ? .215f : .27f), y, y + (q ? .315f : .25f), LAWN + .2f + l * .12f, LAWN + .315f + l * .12f ); } } );
	In( "fence", () => { for ( int l = 0; l < 4; l++ ) for ( int i = 0; i < 6; i++ ) Bx( FW, -857.0f + i * .19f, -856.84f + i * .19f, 545.0f, 548.2f, LAWN + .2f + l * .06f, LAWN + .25f + l * .06f ); } ); P( "constructionzonesign", -839, 553.08f, 1.35f, 90, 1.6f, false );
	In( "fence", () => { foreach ( float x in new[] { -837f, -834.2f } ) Bx( FW, x - .05f, x + .05f, 551.6f, 551.7f, 0, 4.05f ); } ); In( "sign", () => Bx( WD, -837.2f, -834f, 551.71f, 551.75f, 2.4f, 4.05f ) ); In( "navy", () => Bx( PL, -837.2f, -834f, 551.75f, 551.756f, 3.5f, 4.05f ) );
	void Words( string text, float x, float y, float z, float size, Color c, float turn ) { var g = new GameObject( true, "Lettering" ); g.Parent = home; g.WorldPosition = T( new Vector3( x, y, z ) ) * U; g.WorldRotation = Rotation.FromYaw( turn ); var t = g.Components.Create<TextRenderer>(); t.Text = text; t.FontSize = 64; t.Scale = size; t.Color = c; }
	Words( "FERNHOLLOW LOT 16", -835.6f, 551.765f, 3.77f, .2f, Color.White, -90 ); Words( "BUILDING PLOT  22 x 26 m", -835.6f, 551.765f, 3.2f, .15f, Color.Black, -90 ); Words( "Permit approved. Services at kerb.", -835.6f, 551.765f, 2.8f, .1f, Color.Black, -90 );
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
string fitted = FitAll( "Fernhollow" );
return new { fitted, faceTotal, doorCount, objects = root.GetAllObjects( true ).Count(), lamps = root.Components.GetAll<PointLight>( FindMode.EverythingInSelfAndDescendants ).Count(), seconds = clock.Elapsed.TotalSeconds };
