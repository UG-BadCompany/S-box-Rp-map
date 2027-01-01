// Hidden Rooms: fifteen secret places inside, behind and below buildings of every district (list: docs/SECRETS_SPOILERS.md). Run from tools: python sb.py cs lib.cs secrets_more.cs
// Rooms stand in their own root. Openings in the buildings come from tools/secret_cuts.json (block SecretCuts in the area scripts, or sec_apply.cs on the open scene), openings in the ground from
// tools/holes_secrets.json (world.cs). Every leaf is a Sandbox.Mapping.Door, built shut. Walls, floors and stairs are geometry, everything else kit models (own ones: kit_secret.py).
// .build/sec_only.txt may name parts to build alone, separated by ;
string CONCR = "materials/sbox/wall/concrete_rough_a.vmat", BLOCKW = "materials/sbox/wall/block_b.vmat", PLASTER = "materials/plaster/wall/plaster_bark.vmat", PANELLED = "materials/sbox/wall/plaster_panelled_01b.vmat", TILEB = "materials/sbox/floor/tile_b.vmat";
const string CONC = "floor_concrete_a", BOARDC = "concrete_ceiling", BRICKB = "wall_brick_b", BRICKO = "wall_brick_older_bottom_dirt", BRICKE = "wall_brick_e", STEEL = "metal_painted_c", TRIM = "concrete_trim_02", STONE = "stonebricktile01dirty", CARPET = "materials/wood/floor/wooden_floor_herringbone_a.vmat";
string RAW = "materials/trimsheets/wood/wood_trim_weathered_blend_01.vmat", PARQ = "materials/wood/floor/wooden_flooring_c.vmat";
await Mats( CONCR, BLOCKW, PLASTER, PANELLED, TILEB, CONC, BOARDC, BRICKB, BRICKO, BRICKE, STEEL, TRIM, STONE, CARPET, RAW, PARQ ); repeat[CONCR] = 3.2f; repeat[BRICKB] = repeat[BRICKO] = repeat[BRICKE] = 2.3f; repeat[STONE] = 2.4f;
var onlyFile = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/sec_only.txt" ); var only = System.IO.File.Exists( onlyFile ) ? System.IO.File.ReadAllText( onlyFile ).Split( ';', StringSplitOptions.RemoveEmptyEntries ).Select( q => q.Trim() ).Where( q => q != "" ).ToArray() : Array.Empty<string>();
var root = only.Length > 0 ? scene.Children.FirstOrDefault( g => g.Name == "Hidden Rooms" ) ?? Root( "Hidden Rooms" ) : Root( "Hidden Rooms" );
var styles = new Dictionary<string, (string m, Color c)>(); void Style( string n, string m, float r, float g, float b ) => styles[n] = (m, new Color( r, g, b ));
Style( "conc", CONCR, 1, 1, 1 ); Style( "floorc", CONC, .8f, .79f, .77f ); Style( "ceilc", BOARDC, .8f, .8f, .8f ); Style( "block", BLOCKW, .82f, .82f, .78f ); Style( "blackwall", PLASTER, .13f, .11f, .15f ); Style( "blackfloor", TILEB, .22f, .2f, .24f ); Style( "blackceil", BOARDC, .2f, .2f, .22f ); Style( "brickw", BRICKB, .6f, .52f, .48f ); Style( "brickold", BRICKO, 1, 1, 1 ); Style( "bricku", BRICKE, 1, 1, 1 ); Style( "white", PLASTER, .9f, .9f, .86f );
Style( "steps", TRIM, .8f, .8f, .78f ); Style( "upright", PARQ, 1, .86f, .7f ); Style( "steel", STEEL, .3f, .32f, .34f ); Style( "trim", STEEL, .16f, .15f, .15f ); Style( "wood", RAW, .6f, .45f, .34f ); Style( "woodd", RAW, .34f, .24f, .18f ); Style( "raw", RAW, 1, 1, 1 ); Style( "boards", PARQ, .7f, .6f, .5f ); Style( "panel", PLASTER, .34f, .19f, .15f ); Style( "green", PLASTER, .2f, .32f, .26f ); Style( "wine", PLASTER, .4f, .12f, .13f ); Style( "carpet", CARPET, .55f, .36f, .27f ); Style( "stone", STONE, 1, 1, 1 ); Style( "tilew", TILEB, .9f, .92f, .92f );
var lay = new Dictionary<string, (float k, float at)>();   // style of a sampled wall: texture units a metre, and offset in height
GameObject part = null; var bins = new Dictionary<string, List<(string, Vector3[], Vector2[])>>(); string st = "conc"; int doorCount = 0, lampCount = 0; var notes = new List<string>();
Vector3 v3( float x, float y, float z ) => new( x, y, z ); Vector3 XP = new( 1, 0, 0 ), YP = new( 0, 1, 0 ), ZP = new( 0, 0, 1 ); void Use( string s ) { st = s; if ( !bins.ContainsKey( s ) ) bins[s] = new(); }
void Fq( Vector3 see, params Vector3[] p ) { if ( Vector3.Dot( Vector3.Cross( p[1] - p[0], p[2] - p[0] ), see ) < 0 ) p = p.Reverse().ToArray(); var keep = faces; faces = bins[st]; Lay( p ); faces = keep; }
void Lay( Vector3[] p ) { var n = Vector3.Cross( p[1] - p[0], p[2] - p[0] ).Normal; if ( st == "upright" && MathF.Abs( n.z ) < .5f ) { Face( styles[st].m, p, p.Select( v => new Vector2( v.z, MathF.Abs( n.x ) > MathF.Abs( n.y ) ? v.y : v.x ) / 2.6f ).ToArray() ); return; } if ( lay.TryGetValue( st, out var l ) && MathF.Abs( n.z ) < .5f ) Face( styles[st].m, p, p.Select( v => new Vector2( (MathF.Abs( n.x ) > MathF.Abs( n.y ) ? v.y : v.x) * MathF.Abs( l.k ), v.z * l.k + l.at ) ).ToArray() ); else Face( styles[st].m, p ); }
void B( float x0, float y0, float z0, float x1, float y1, float z1 ) { if ( lay.ContainsKey( st ) || st == "upright" ) { if ( x0 > x1 ) (x0, x1) = (x1, x0); if ( y0 > y1 ) (y0, y1) = (y1, y0); Fq( -ZP, new( x0, y0, z0 ), new( x1, y0, z0 ), new( x1, y1, z0 ), new( x0, y1, z0 ) ); Fq( ZP, new( x0, y0, z1 ), new( x1, y0, z1 ), new( x1, y1, z1 ), new( x0, y1, z1 ) ); foreach ( var (y, s) in new[] { (y0, -YP), (y1, YP) } ) Fq( s, new( x0, y, z0 ), new( x1, y, z0 ), new( x1, y, z1 ), new( x0, y, z1 ) ); foreach ( var (x, s) in new[] { (x0, -XP), (x1, XP) } ) Fq( s, new( x, y0, z0 ), new( x, y1, z0 ), new( x, y1, z1 ), new( x, y0, z1 ) ); return; } var keep = faces; faces = bins[st]; Box( styles[st].m, v3( MathF.Min( x0, x1 ), MathF.Min( y0, y1 ), z0 ), v3( MathF.Max( x0, x1 ), MathF.Max( y0, y1 ), z1 ) ); faces = keep; }
bool Part( string n ) { if ( only.Length > 0 && !only.Contains( n ) ) return false; cancellationToken.ThrowIfCancellationRequested(); foreach ( var g in root.Children.Where( g => g.Name == n ).ToArray() ) g.DestroyImmediate(); part = new GameObject( true, n ) { Parent = root }; part.Tags.Add( "world" ); bins.Clear(); return true; }
void Done() { foreach ( var (k, f) in bins ) { if ( f.Count == 0 ) continue; faces.AddRange( f ); Flush( part.Name + " " + k, part, true, 0, styles[k].c ); } bins.Clear(); }
// The look of the wall or floor that a ray meets: its material and tint become style n.
void Like( string n, Vector3 from, Vector3 dir, string otherwise )
{
	styles[n] = styles[otherwise]; var t = scene.Trace.Ray( from * U, (from + dir * 14) * U ).WithoutTags( "trigger" ).IgnoreGameObjectHierarchy( root ).Run(); var mc = t.Hit ? t.GameObject?.Components.Get<MeshComponent>() : null; if ( mc?.Mesh is null ) { notes.Add( $"{part?.Name} {n}: no wall there ({t.GameObject?.Name})" ); return; }
	Material best = null; float off = 1e9f; lay.Remove( n ); foreach ( var f in mc.Mesh.FaceHandles ) { var p = mc.Mesh.GetFaceVertexPositions( f, mc.WorldTransform ).ToArray(); if ( p.Length < 3 ) continue; var q = Vector3.Cross( p[1] - p[0], p[2] - p[0] ).Normal; if ( MathF.Abs( Vector3.Dot( q, t.HitPosition - p[0] ) ) > .4f || Vector3.Dot( q, t.Normal ) < .9f ) continue; float d = (BBox.FromPoints( p ).ClosestPoint( t.HitPosition ) - t.HitPosition).Length; if ( d >= off ) continue; off = d; best = mc.Mesh.GetFaceMaterial( f ); lay.Remove( n ); var uv = mc.Mesh.GetFaceTextureCoords( f ).ToArray(); if ( MathF.Abs( q.z ) < .5f && uv.Length == p.Length ) for ( int i = 0; i < p.Length; i++ ) { int j = (i + 1) % p.Length; float dz = (p[j].z - p[i].z) / U; if ( MathF.Abs( dz ) < .05f || (p[j] - p[i]).WithZ( 0 ).Length > 1 ) continue; float k = (uv[j].y - uv[i].y) / dz; if ( MathF.Abs( k ) > .02f && MathF.Abs( k ) < 20 ) { lay[n] = (k, uv[i].y - p[i].z / U * k); break; } } }
	if ( best is null ) { notes.Add( $"{part?.Name} {n}: no material" ); return; } matCache[best.ResourcePath] = best; styles[n] = (best.ResourcePath, mc.Color);
}
// Rectangle in the plane m(u, v) seen from `see`, with one optional hole.
void Pane( string s, Func<float, float, Vector3> m, float u0, float u1, float v0, float v1, Vector3 see, (float a, float b, float c, float d)? hole = null )
{
	if ( s is null || u1 - u0 < .001f || v1 - v0 < .001f ) return; Use( s ); void Q( float a, float b, float c, float d ) { if ( b - a > .001f && d - c > .001f ) Fq( see, m( a, c ), m( b, c ), m( b, d ), m( a, d ) ); }
	if ( hole is not { } h ) { Q( u0, u1, v0, v1 ); return; } float a0 = MathF.Max( h.a, u0 ), b0 = MathF.Min( h.b, u1 ), c0 = MathF.Max( h.c, v0 ), d0 = MathF.Min( h.d, v1 ); Q( u0, a0, v0, v1 ); Q( b0, u1, v0, v1 ); Q( a0, b0, v0, c0 ); Q( a0, b0, d0, v1 );
}
// Room seen from inside. Holes: side, from, to (world x or y), bottom, top. One hole a side.
void Rm( float x0, float y0, float x1, float y1, float z0, float z1, string w, string f, string c, params (char s, float a, float b, float lo, float hi)[] holes )
{
	(float, float, float, float)? H( char s ) { foreach ( var h in holes ) if ( h.s == s ) return (h.a, h.b, h.lo, h.hi); return null; }
	Pane( w, ( u, v ) => v3( u, y1, v ), x0, x1, z0, z1, -YP, H( 'N' ) ); Pane( w, ( u, v ) => v3( u, y0, v ), x0, x1, z0, z1, YP, H( 'S' ) ); Pane( w, ( u, v ) => v3( x1, u, v ), y0, y1, z0, z1, -XP, H( 'E' ) ); Pane( w, ( u, v ) => v3( x0, u, v ), y0, y1, z0, z1, XP, H( 'W' ) );
	Pane( f, ( u, v ) => v3( u, v, z0 ), x0, x1, y0, y1, ZP ); Pane( c, ( u, v ) => v3( u, v, z1 ), x0, x1, y0, y1, -ZP );
}
// Free outer faces of a closed block; sides e.g. "NW"; top gives it a lid.
void Shell( float x0, float y0, float x1, float y1, float z0, float z1, string s, string sides, string top = null, (float, float, float, float)? hole = null, char holeSide = ' ' )
{
	foreach ( char k in sides ) { var h = k == holeSide ? hole : null; if ( k == 'N' ) Pane( s, ( u, v ) => v3( u, y1, v ), x0, x1, z0, z1, YP, h ); if ( k == 'S' ) Pane( s, ( u, v ) => v3( u, y0, v ), x0, x1, z0, z1, -YP, h ); if ( k == 'E' ) Pane( s, ( u, v ) => v3( x1, u, v ), y0, y1, z0, z1, XP, h ); if ( k == 'W' ) Pane( s, ( u, v ) => v3( x0, u, v ), y0, y1, z0, z1, -XP, h ); }
	Pane( top, ( u, v ) => v3( u, v, z1 ), x0, x1, y0, y1, ZP );
}
// Lining of an opening through a wall between two planes c0 and c1. axis 'x': the wall runs along x (planes are y). floor null: the floor is there already.
void Jamb( string s, char axis, float a, float b, float c0, float c1, float z0, float z1, string floor = null )
{
	Vector3 P( float u, float c, float z ) => axis == 'x' ? v3( u, c, z ) : v3( c, u, z ); var along = axis == 'x' ? XP : YP; if ( c0 > c1 ) (c0, c1) = (c1, c0);
	Pane( s, ( u, v ) => P( a, u, v ), c0, c1, z0, z1, along ); Pane( s, ( u, v ) => P( b, u, v ), c0, c1, z0, z1, -along ); Pane( s, ( u, v ) => P( v, u, z1 ), c0, c1, a, b, -ZP ); Pane( floor, ( u, v ) => P( v, u, z0 ), c0, c1, a, b, ZP );
}
// Enclosed stair. o = corner at the top edge (first riser), a = way down, b = across; zt top floor, zb bottom floor, n risers, d tread, w width, foot = distance from o to the wall of the lower room.
// The top part stands in a closed block: from ln before the first riser to lc behind it, hb high; below the floor the ceiling slopes with the steps (cl above their edges). hole: opening in the
// block's side at t = 0 ('0') or t = w ('w'). lid false: a floor hatch, lc long; the shaft's ceiling then lies `down` below the top. The player's box needs 1.83 m + 0.81 m of slope + one riser.
void Stair( Vector3 o, Vector3 a, Vector3 b, float zt, float zb, int n, float d, float w, float foot, float ln, float lc, float hb, float cl, string wall, string ceil, string step, char side = ' ', (float a, float b, float lo, float hi)? hole = null, string landing = null, bool lid = true, float open = 2.4f, float down = .2f )
{
	float h = (zt - zb) / n, end = (n - 1) * d; Vector3 P( float s, float t, float z ) => v3( o.x, o.y, 0 ) + a * s + b * t + ZP * z;
	for ( int k = 1; k <= n; k++ ) { float top = zt - (k - 1) * h, s = (k - 1) * d; Pane( step, ( u, v ) => P( s, u, v ), 0, w, top - h, top, a ); if ( k < n ) Pane( step, ( u, v ) => P( v, u, top - h ), 0, w, s, s + d, ZP ); }
	Pane( "floorc", ( u, v ) => P( v, u, zb ), 0, w, end, foot, ZP ); float C( float s ) => zt - MathF.Min( s, end ) * h / d + cl; float low = lid ? C( end ) : zt - down;
	foreach ( var (t, see, k) in new[] { (0f, b, '0'), (w, -b, 'w') } ) { Pane( wall, ( u, v ) => P( u, t, v ), 0, lc, zb - .05f, zt, see ); Pane( wall, ( u, v ) => P( u, t, v ), lc, foot, zb - .05f, lid ? C( lc ) : low, see ); /* never above the ground outside */ if ( lid ) Pane( wall, ( u, v ) => P( u, t, v ), -ln, lc, zt, zt + hb, see, side == k ? hole : null ); }
	if ( lid ) { Pane( wall, ( u, v ) => P( -ln, u, v ), 0, w, zt, zt + hb, a ); Pane( wall, ( u, v ) => P( lc, u, v ), 0, w, C( lc ), zt + hb, -a ); Pane( ceil, ( u, v ) => P( v, u, zt + hb ), 0, w, -ln, lc, -ZP ); Use( ceil ); Fq( -ZP, P( lc, 0, C( lc ) ), P( lc, w, C( lc ) ), P( end, w, C( end ) ), P( end, 0, C( end ) ) ); Pane( ceil, ( u, v ) => P( v, u, low ), 0, w, end, foot, -ZP ); }
	else { Pane( wall, ( u, v ) => P( lc, u, v ), 0, w, low, zt, -a ); Pane( ceil, ( u, v ) => P( v, u, low ), 0, w, lc, foot, -ZP ); }
	Pane( wall, ( u, v ) => P( foot, u, v ), 0, w, zb + open, low, -a ); Pane( landing, ( u, v ) => P( v, u, zt ), 0, w, -ln, 0, ZP ); if ( low < zb + open ) notes.Add( part.Name + ": low stair foot" );
}
// ---- things
GameObject K( string choice, float x, float y, float z, float yaw, bool solid = true, float scale = 1, Rotation? rot = null, GameObject to = null ) { var c = choice.Split( ':' ); return KitPut( c[0], v3( x, y, z ), yaw, to ?? part, c.Length > 1 ? c[1] : null, scale, rot, solid ); }
void Glim( float x, float y, float z, float r, float cr, float cg, float cb, float k ) { Lamp( v3( x, y, z ), r, new Color( cr, cg, cb ) * k, part ); lampCount++; }
void Note( string t, float x, float y, float z, Vector3 n, float cap, Color c ) { var g = new GameObject( true, "Text" ) { Parent = part }; g.WorldPosition = v3( x, y, z ) * U; g.WorldRotation = Rotation.LookAt( -n, ZP ); var r = g.Components.Create<TextRenderer>(); r.Text = t; r.FontSize = 64; r.FontWeight = 600; r.Scale = cap * .843f; r.Color = c; }
void Place( string name, string kind, float x, float y, float z, float yaw ) { var g = new GameObject( true, name ) { Parent = part }; g.WorldPosition = v3( x, y, z ) * U; g.WorldRotation = Rotation.FromYaw( yaw ); g.Tags.Add( "addon_place" ); g.Tags.Add( kind ); }   // empty, +x is the front
// A leaf is an object of its own: everything built by `make` (world metres, shut) and every kit piece put `to` it moves with it.
GameObject Leaf( string name, Vector3 at, Action<GameObject> make )
{
	var k = new GameObject( true, name ) { Parent = part }; k.Tags.Add( "world" ); k.WorldPosition = at * U; var keep = bins; bins = new(); make( k );
	foreach ( var (s, f) in bins ) { if ( f.Count == 0 ) continue; faces.AddRange( f ); var mc = Flush( name + " " + s, k, true, 0, styles[s].c ); mc.Static = false; } bins = keep;
	foreach ( var c in k.Components.GetAll<ModelCollider>( FindMode.EnabledInSelfAndDescendants ) ) c.Static = false; doorCount++; return k;
}
void Slide( string name, Vector3 at, Vector3 way, Action<GameObject> make, float speed = 40 ) { var d = Leaf( name, at, make ).Components.Create<Sandbox.Mapping.Door>(); d.Mode = Sandbox.Mapping.Door.DoorMode.Sliding; d.SlideOffset = way * U; d.Speed = speed; d.AutoClose = false; d.OpenAwayFromPlayer = false; }
void Swing( string name, Vector3 hinge, float turn, Action<GameObject> make ) { var d = Leaf( name, hinge, make ).Components.Create<Sandbox.Mapping.Door>(); d.TargetAngle = turn; d.AutoClose = false; d.OpenAwayFromPlayer = false; }
void Hatch( string name, Vector3 hinge, Vector3 line, float turn, Action<GameObject> make ) { var k = Leaf( name, hinge, make ); var pv = new GameObject( true, name + " pivot" ) { Parent = part }; pv.WorldPosition = k.WorldPosition; pv.WorldRotation = Rotation.LookAt( MathF.Abs( line.x ) > .5f ? YP : XP, line ); var d = k.Components.Create<Sandbox.Mapping.Door>(); d.Pivot = pv; d.TargetAngle = turn; d.Speed = 70; d.AutoClose = false; d.OpenAwayFromPlayer = false; }

// ============================================================ 1. The Undertow: once a night club, now a fight club below the Market Street launderette. Ring, stands, betting window and hall lamps: fightclub.cs, root "Fight Club"
if ( Part( "The Undertow" ) )
{
	const float F = 38, T = 43.17f; Like( "loft", v3( -500, -258, 44.6f ), XP, "white" );
	// way in: a pair of dryers in front of a stair that takes a slice of the empty shop next door
	Stair( v3( -498.7f, -255.5f, 0 ), -YP, XP, T, F, 27, .255f, 1.2f, 7.28f, 1.1f, 3.9f, 3.96f, 2.65f, "block", "ceilc", "steps", 'w', (-1.05f, -.1f, T, T + 1.9f), "floorc" );
	Shell( -498.82f, -259.52f, -497.34f, -254.28f, T, T + 3.98f, "loft", "NSW" ); Jamb( "block", 'y', -255.4f, -254.45f, -497.5f, -496.65f, T, T + 1.9f ); Pane( "floorc", ( u, v ) => v3( u, v, T ), -497.5f, -496.6f, -255.4f, -254.45f, ZP );
	Slide( "Dryers", v3( -496.3f, -254.89f, T ), YP * 1.3f, g => { foreach ( float y in new[] { -254.51f, -255.27f } ) K( "machine_dryer", -496.22f, y, T, 90, true, 1, null, g ); Use( "steel" ); B( -496.632f, -255.63f, T + .01f, -496.61f, -254.15f, T + 1.94f ); } ); K( "machine_dryer:sand", -496.22f, -256.03f, T, 90 );
	Use( "trim" ); foreach ( float x in new[] { -496.5f, -495.95f } ) B( x, -254.1f, T + .001f, x + .02f, -252.8f, T + .003f );   // the scrape on the tiles
	// checkpoint: steel door, and a slot at eye height beside it
	Rm( -499.4f, -265.6f, -496.6f, -262.78f, F, F + 2.6f, "block", "floorc", "ceilc", ('N', -498.7f, -497.5f, F, F + 2.4f), ('S', -498.55f, -496.95f, F, F + 2.1f) );
	Pane( "block", ( u, v ) => v3( u, -265.6f, v ), -497.6f, -496.95f, F, F + 2.1f, YP, (-497.4f, -497.05f, F + 1.55f, F + 1.68f) ); Pane( "blackwall", ( u, v ) => v3( u, -265.8f, v ), -497.6f, -496.95f, F, F + 2.1f, -YP, (-497.4f, -497.05f, F + 1.55f, F + 1.68f) ); Jamb( "steel", 'x', -497.4f, -497.05f, -265.8f, -265.6f, F + 1.55f, F + 1.68f, "steel" ); Jamb( "steel", 'x', -498.55f, -497.6f, -265.8f, -265.6f, F, F + 2.1f, "floorc" );
	Slide( "Eye slot", v3( -497.225f, -265.805f, F + 1.615f ), XP * .42f, g => K( "slot_eye", -497.225f, -265.803f, F + 1.615f, 0, true, 1, null, g ), 30 ); Swing( "Club door", v3( -498.535f, -265.75f, F ), -95, g => K( "door_bunker:black", -498.535f, -265.75f, F + .012f, 0, true, 1, null, g ) ); Note( "MEMBERS KNOCK TWICE", -497.225f, -265.585f, F + 1.9f, YP, .05f, new Color( .8f, .75f, .6f ) );
	// lobby and coat room
	Rm( -499.4f, -271, -494.7f, -265.8f, F, F + 2.9f, "blackwall", "blackfloor", "blackceil", ('N', -498.55f, -496.95f, F, F + 2.1f), ('E', -269.6f, -268, F, F + 2.4f) ); K( "bar_club", -497.5f, -267.95f, F, 90 ); for ( int i = 0; i < 4; i++ ) K( i % 2 == 0 ? "coat_stand" : "coat_stand:oak", -499.0f, -267.3f - i * 1.0f, F, 70 + i * 25 ); K( "stool_bar_padded:black", -498.3f, -268, F, 90 ); K( "bench_waiting_padded:red", -495.1f, -266.9f, F, -90 ); K( "coat_stand", -495.1f, -270.6f, F, 0 );
	// the hall
	Rm( -494.5f, -282.3f, -474.5f, -266.5f, F, F + 3.8f, "blackwall", "blackfloor", "blackceil", ('W', -279.9f, -268, F, F + 2.4f), ('E', -282.3f, -266.5f, F, F + 3.8f) ); Pane( "blackwall", ( u, v ) => v3( -494.5f, u, v ), -278.8f, -269.6f, F, F + 2.4f, XP ); foreach ( var (a, b, h) in new[] { (-282.3f, -273f, (-275.9f, -274.95f, F, F + 2.1f)), (-273f, -269.8f, (-270.95f, -270f, F, F + 2.1f)), (-269.8f, -266.5f, (-269.6f, -267.4f, F + 1.02f, F + 2.17f)) } ) Pane( "blackwall", ( u, v ) => v3( -474.5f, u, v ), a, b, F, F + 3.8f, -XP, h );   /* toilets, office, betting window */ Jamb( "trim", 'y', -269.6f, -268, -494.7f, -494.5f, F, F + 2.4f, "blackfloor" );
	foreach ( float x in new[] { -490.6f, -479.6f } ) foreach ( float y in new[] { -269.85f, -276.2f } ) { Use( "blackwall" ); B( x - .2f, y - .2f, F, x + .2f, y + .2f, F + 3.8f ); K( x < -485 ? "neon_tube:aqua" : "neon_tube", x + (x < -485 ? .2f : -.2f), y, F + .4f, x < -485 ? 90 : -90, false ); }
	Use( "blackceil" ); foreach ( float y in new[] { -269.85f, -276.2f } ) B( -494.5f, y - .15f, F + 3.45f, -474.5f, y + .15f, F + 3.8f ); 
	foreach ( float y in new[] { -282.1f, -278.75f, -275.4f, -272.05f, -268.7f } ) if ( y > -282.2f && y + 3 < -266 ) K( "neon_tube", -474.52f, y, F + 3.2f, 0, false, 1, Rotation.LookAt( ZP, YP ) );
	// bar
	for ( int i = 0; i < 4; i++ ) { K( "bar_club", -487 + i * 2, -268.1f, F, 0 ); K( "bar_club_back", -487 + i * 2, -266.52f, F, 0 ); } K( "taps_beer", -484, -268.05f, F + 1.1f, 180, false ); K( "cash_register:black", -481.2f, -268, F + 1.1f, 180, false ); for ( int i = 0; i < 7; i++ ) K( "stool_bar_padded:black", -487.4f + i * 1.13f, -268.85f, F, 180 + i * 17 % 40 - 20 );
		// tables along the west wall
	foreach ( float y in new[] { -272.4f, -275.2f } ) { K( "booth_seat", -493.7f, y + .95f, F, 0 ); K( "booth_seat", -493.7f, y - .95f, F, 180 ); K( "table_restaurant_square:dark", -493.7f, y, F, 0 ); }
	
	foreach ( var (x, y) in new[] { (-493f, -267.13f) } ) { K( "booth_seat", x - .95f, y, F, 90 ); K( "booth_seat", x + .95f, y, F, -90 ); K( "table_restaurant_square:dark", x, y, F, 0 ); }
	K( "portal_curtain:night", -494.5f, -279.35f, F, 90, false ); K( "portal_curtain_wide:night", -494.5f, -268.8f, F, 90, false ); K( "neon_wave", -485.2f, -282.3f, F + 2.45f, 180, false ); K( "neon_glass", -494.5f, -273.8f, F + 2.25f, 90, false ); K( "poster_record", -491.6f, -282.3f, F + 1.75f, 180, false ); K( "poster_sun:turq", -479.7f, -282.3f, F + 1.75f, 180, false ); K( "poster_bars", -494.5f, -277.4f, F + 1.75f, 90, false );
	// office and toilets behind the east wall
	foreach ( var (a, b) in new[] { (-275.9f, -274.95f), (-270.95f, -270) } ) Jamb( "trim", 'y', a, b, -474.5f, -474.3f, F, F + 2.1f, "blackfloor" );
	Rm( -474.3f, -271.3f, -469.8f, -266.5f, F, F + 2.7f, "wine", "boards", "blackceil", ('W', -271.3f, -266.5f, F, F + 2.7f) ); foreach ( var (a, b, h) in new[] { (-271.3f, -269.8f, (-270.95f, -270f, F, F + 2.1f)), (-269.8f, -266.5f, (-269.6f, -267.4f, F + 1.02f, F + 2.17f)) } ) Pane( "wine", ( u, v ) => v3( -474.3f, u, v ), a, b, F, F + 2.7f, XP, h ); Jamb( "trim", 'y', -269.6f, -267.4f, -474.5f, -474.3f, F + 1.02f, F + 2.17f, "trim" ); Rm( -474.3f, -276.5f, -469.8f, -271.5f, F, F + 2.7f, "tilew", "blackfloor", "ceilc", ('W', -275.9f, -274.95f, F, F + 2.1f) );
	foreach ( var (n, y) in new[] { ("Office door", -270.94f), ("Toilet door", -275.89f) } ) Swing( n, v3( -474.32f, y, F ), -92, g => K( n[0] == 'O' ? "door_bunker" : "door_bunker:grey", -474.32f, y, F + .012f, 90, true, 1, null, g ) );
	Note( "PRIVATE", -474.52f, -270.47f, F + 2.42f, -XP, .2f, new Color( .9f, .7f, .4f ) ); Note( "WASHROOMS", -474.52f, -275.42f, F + 2.42f, -XP, .24f, new Color( .9f, .7f, .4f ) );
	K( "desk_executive", -471.1f, -268.3f, F, 0 ); K( "chair_office_manager", -471f, -267.4f, F, 170 ); K( "safe_open", -470.35f, -270.6f, F, -90 ); K( "cabinet_file_lateral:grey", -473.7f, -266.52f, F, 0 ); K( "picture_blocks:cool", -469.81f, -268.6f, F, -90, false );
	Use( "steel" ); B( -471.35f, -276.5f, F + .15f, -471.32f, -274.4f, F + 2 ); B( -472.55f, -276.5f, F + .15f, -472.52f, -274.4f, F + 2 ); foreach ( float x in new[] { -470.6f, -471.95f } ) K( "toilet_close", x, -276.48f, F, 180 ); foreach ( float x in new[] { -470.9f, -472.3f } ) { K( "basin_cabinet:white", x, -271.52f, F, 0 ); K( "mirror_plain", x, -271.51f, F, 0, false ); }
	// second way out: up to a plant hut on the car park
	const float G = 43.2f; Stair( v3( -501.98f, -279.9f, 0 ), XP, YP, G, F, 27, .255f, 1.1f, 7.28f, 1.1f, 3.9f, 2.35f, 2.65f, "block", "ceilc", "steps", 'w', (-1.05f, -.1f, G, G + 2.08f), "floorc" ); Jamb( "trim", 'y', -279.9f, -278.8f, -494.7f, -494.5f, F, F + 2.4f, "blackfloor" );
	Shell( -503.28f, -280.05f, -497.88f, -278.6f, 42.9f, G + 2.45f, "brickw", "NSEW", null, (-503.03f, -502.08f, G, G + 2.08f), 'N' ); Jamb( "steel", 'x', -503.03f, -502.08f, -278.8f, -278.6f, G, G + 2.08f, "floorc" ); Use( "steps" ); B( -503.43f, -280.18f, G + 2.45f, -497.73f, -278.45f, G + 2.6f ); B( -503.2f, -278.6f, 42.95f, -501.9f, -278.2f, G - .004f );
	Swing( "Plant hut door", v3( -502.095f, -278.7f, G ), -95, g => K( "door_bunker", -502.095f, -278.7f, G + .012f, 180, true, 1, null, g ) ); K( "louvre_wall", -499.9f, -278.6f, G + 1.1f, 180, false ); Note( "PUMP ROOM 3\nNO ENTRY", -501.35f, -278.59f, G + 1.6f, YP, .07f, new Color( .75f, .12f, .08f ) );
	K( "light_wall_ship:red", -497.52f, -262.2f, F + 2.0f, -90, false ); Glim( -498.1f, -262.6f, F + 2.0f, 3, 1, .25f, .16f, 1.8f ); Glim( -484, -268.9f, F + 2.2f, 2.8f, 1, .6f, .3f, 2.2f );   /* no lamp of the hall may reach above the car park, 43.1: the rest look down, in fightclub.cs */ Done();
}
// ============================================================ 2. Below the Harlan general store: the grow room
if ( Part( "Below the general store" ) )
{
	const float T = 97.68f, F = 93.6f, G = 97.75f; Like( "store", v3( 24, 850, 98.5f ), -XP, "brickw" ); Like( "storein", v3( 19.4f, 855.2f, 99.6f ), XP, "white" );
	Stair( v3( 21.9f, 856.1f, 0 ), -YP, XP, T, F, 19, .2f, 1.1f, 5.72f, 1.1f, 2.97f, 2.3f, 2.92f, "block", "ceilc", "steps", '0', (-1f, -.05f, T, T + 1.95f), "floorc" ); Jamb( "storein", 'y', 856.15f, 857.1f, 20.1f, 21.9f, T, T + 1.95f ); Pane( "floorc", ( u, v ) => v3( u, v, T ), 20, 21.9f, 856.15f, 857.1f, ZP );
	Shell( 20.38f, 852.28f, 23.16f, 857.35f, 97.3f, T + 2.45f, "store", "NSE" ); Use( "steps" ); B( 20.4f, 852.16f, T + 2.45f, 23.29f, 857.48f, T + 2.56f ); Note( "COLD STORE", 23.17f, 853.6f, T + 1.7f, XP, .1f, new Color( .9f, .9f, .85f ) ); K( "louvre_wall:grey", 23.16f, 855.4f, T + 1.1f, 90, false );
	Slide( "Linen shelf", v3( 20.09f, 856.53f, T ), YP * -1.15f, g => { K( "shelf_linen_door", 20.06f, 856.53f, T, -90, true, 1, null, g ); Use( "raw" ); B( 20.065f, 855.9f, T + .01f, 20.085f, 857.16f, T + 2.25f ); } );
	// packing room with the cash corner
	Rm( 20.9f, 844.6f, 27, 850.38f, F, F + 2.5f, "white", "floorc", "ceilc", ('N', 21.9f, 23f, F, F + 2.4f), ('E', 846.4f, 847.7f, F, F + 2.1f) ); foreach ( float x in new[] { 23.6f, 25.3f } ) K( "table_restaurant_long:pale", x, 845.15f, F, 180 ); K( "scale_balance", 23.3f, 845.1f, F + .75f, 180, false ); K( "bottles_row", 25.2f, 844.95f, F + .75f, 180, false ); K( "crate_slatted", 24.3f, 845.2f, F + .75f, 12, false ); K( "stool_round:black", 23.7f, 846, F, 0 ); K( "stool_round:black", 25.3f, 846.1f, F, 25 );
	K( "crate_packing", 26.4f, 849.8f, F, 5 ); K( "crate_packing:teak", 25.4f, 849.85f, F, -4 ); K( "sack_truck:green", 24.5f, 850, F, 0 ); K( "bag_duffel", 26.4f, 848.6f, F, 80 ); K( "desk_steel_pedestal:green", 21.4f, 846.2f, F, 90 ); K( "cash_register:black", 21.4f, 845.9f, F + .74f, 90, false ); K( "chest_iron", 21.4f, 844.95f, F, 90 ); K( "chair_stack_shell:grey", 22.3f, 846.3f, F, -85 ); Jamb( "white", 'y', 846.4f, 847.7f, 27, 27.2f, F, F + 2.1f, "floorc" );
	// grow room
	Rm( 27.2f, 843.2f, 35, 850.4f, F, F + 2.5f, "white", "floorc", "ceilc", ('W', 846.4f, 847.7f, F, F + 2.1f), ('N', 29.45f, 30.55f, F, F + 2.4f) );
	foreach ( float y in new[] { 843.55f, 845.55f, 849.2f } ) for ( int i = 0; i < 4; i++ ) { float x = 28.6f + i * 1.52f; if ( y > 848 && x < 31.5f ) continue; if ( x < 34.1f ) { bool odd = i % 2 == 1; K( odd ? "rack_grow:white" : "rack_grow", x, y, F, 0 ); K( odd ? "leafy_row_low" : "leafy_row_tall", x, y, F + .414f, 0, false ); K( odd ? "leafy_row_tall:pale" : "leafy_row_low:pale", x, y, F + 1.294f, 180, false ); } }
	foreach ( float x in new[] { 24.5f, 26.4f } ) K( "line_drying", x, 847.4f, F + 2.5f, 0, false ); for ( int i = 0; i < 4; i++ ) K( "duct_round:white", 28.25f + i * 2, 847.9f, F + 2.5f, 0, false ); K( "compressor_air:green", 34.6f, 847, F, -90 ); K( "drum_plastic", 27.6f, 850, F, 0 ); K( "drum_plastic:white", 27.6f, 849.3f, F, 0 );
	// escape: steep steps to a cellar hatch on the lawn
	Stair( v3( 29.45f, 854.3f, 0 ), -YP, XP, G, F, 17, .175f, 1.1f, 3.9f, 0, 2.42f, 0, 0, "block", "ceilc", "steps", ' ', null, null, false, 2.4f, .35f ); foreach ( var (x0, y0, x1, y1) in new[] { (29.2f, 851.3f, 29.45f, 855), (30.55f, 851.3f, 30.8f, 855), (29.45f, 854.3f, 30.55f, 855), (29.45f, 851.3f, 30.55f, 851.88f) } ) { Use( "conc" ); B( x0, y0, 97.35f, x1, y1, G ); }
	Hatch( "Cellar hatch", v3( 29.35f, 853.09f, G ), YP, -100, g => K( "hatch_cellar", 29.35f, 853.09f, G + .004f, 0, true, 1, null, g ) );
	Glim( 23.6f, 847.4f, F + 1.7f, 6.5f, 1, .85f, .65f, 1.8f ); Glim( 31, 847.2f, F + 1.9f, 7.5f, 1, .5f, .9f, 2.4f ); Glim( 22.45f, 853.4f, F + 3.2f, 5, 1, .8f, .6f, 1.4f ); Done();
}
// ============================================================ 3. The Mirror Room: card room below the Sable Heights parade
if ( Part( "The Mirror Room" ) )
{
	const float T = 68.45f, F = 63.85f; Like( "shop", v3( 965, -829, 69.6f ), -XP, "white" );
	Stair( v3( 962.5f, -827.5f, 0 ), -YP, XP, T, F, 24, .255f, 1.1f, 6.5f, 1.1f, 4.26f, 3.93f, 2.65f, "panel", "blackceil", "steps", 'w', (-1.0f, -.05f, T, T + 2.05f), "carpet" ); Shell( 962.35f, -831.9f, 963.72f, -826.35f, T, 72.4f, "shop", "SE", null, (-827.45f, -826.5f, T, T + 2.05f), 'E' ); Jamb( "panel", 'y', -827.45f, -826.5f, 963.6f, 963.72f, T, T + 2.05f, "carpet" );
	// three equal fitting mirrors; the first one is a door
	Swing( "Fitting mirror", v3( 963.74f, -826.40f, T ), 87, g => K( "mirror_fitting", 963.723f, -826.985f, T + .01f, 90, true, 1, null, g ) ); foreach ( float y in new[] { -828.6f, -830.2f } ) K( "mirror_fitting", 963.722f, y, T + .01f, 90 ); K( "bench_shoes:white", 964.05f, -829.4f, T, 90 );
	Rm( 961.75f, -841.75f, 976, -834, F, F + 2.85f, "green", "carpet", "blackceil", ('N', 962.5f, 963.6f, F, F + 2.4f) ); Use( "woodd" ); foreach ( var (x0, y0, x1, y1) in new[] { (961.75f, -841.75f, 961.78f, -834.02f), (975.97f, -841.75f, 976, -834.02f), (961.78f, -841.75f, 975.97f, -841.72f), (963.74f, -834.03f, 975.97f, -834) } ) B( x0, y0, F, x1, y1, F + 1.05f );
	// free places for the add-on's tables and machines (docs/ADDON_PLACES.md): nothing of ours stands there
	for ( int i = 0; i < 3; i++ ) { float x = 964.5f + i * 4; Place( $"addon_den_table_0{i + 1}", "table", x, -839, F, 90 ); K( "light_linear_s:brass", x, -839, F + 2.85f, 0, false ); } for ( int i = 0; i < 6; i++ ) Place( $"addon_den_slot_0{i + 1}", "slot", 964.6f + i * .95f, -834.5f, F, -90 );
	K( "sofa_club:oxblood", 975.45f, -838.8f, F, -90 ); K( "table_side_drum:brown", 975.6f, -840.3f, F, 0 ); K( "bar_club:amber", 974.4f, -835.5f, F, 0 ); K( "bar_club_back:amber", 974.4f, -834.04f, F, 0 ); foreach ( float x in new[] { 973.9f, 974.9f } ) K( "stool_bar_padded:green", x, -836.22f, F, 180 );
	// dressed while it waits for the add-on; the free places keep their metre all round
	K( "portal_curtain", 963.05f, -834, F, 0, false ); for ( int i = 0; i < 3; i++ ) K( i == 1 ? "rug_border:navy" : "rug_border", 964.5f + i * 4, -839, F + .002f, 0, false ); foreach ( float x in new[] { 965.8f, 968.4f } ) K( "rug_runner", x, -835.45f, F + .002f, 90, false );
	foreach ( var (x, y, w) in new[] { (963.1f, -841.72f, 180f), (974.6f, -841.72f, 180), (961.78f, -839, 90), (975.97f, -837.2f, -90) } ) K( "curtain_tied:wine", x, y, F, w, false ); foreach ( var (x, y, w) in new[] { (964.6f, -841.72f, 180f), (972.9f, -841.72f, 180), (961.78f, -837.4f, 90), (961.78f, -840.6f, 90), (975.97f, -840.6f, -90), (970.35f, -834.03f, 0) } ) K( "light_wall_half:bronze", x, y, F + 1.85f, w, false );
	K( "picture_sea:evening", 975.97f, -839.25f, F, -90, false ); K( "picture_hills", 961.78f, -836.2f, F, 90, false ); K( "picture_trio", 971.5f, -841.72f, F, 180, false ); foreach ( var (x, y, w) in new[] { (970.35f, -834.55f, 0f), (975.4f, -836.5f, -90), (975.4f, -841.2f, -90) } ) K( "chair_upholstered:wine", x, y, F, w );
	K( "safe_open:grey", 971.4f, -834.45f, F, 0 ); K( "picture_blocks", 966.4f, -841.71f, F, 180, false ); Note( "HOUSE RULES\nNO NAMES   NO CREDIT\nTHE MIRROR CLOSES AT FOUR", 969, -841.71f, F + 1.95f, YP, .07f, new Color( .9f, .75f, .45f ) ); Glim( 968, -837.6f, F + 2.2f, 11, 1, .74f, .46f, 2.4f ); Done();
}
// ============================================================ 4. Police headquarters: the evidence that was never booked in
if ( Part( "Sealed evidence room" ) )
{	// first floor of the headquarters, the inner corner of the empty west hall
	const float F = 47.6f, C = 50.6f; Like( "hq", v3( -379, -57, 48.4f ), -YP, "white" ); Shell( -386.9f, -62.4f, -380, -58.6f, F, C, "hq", "NE", null, (-384, -383.05f, F, F + 2.05f), 'N' ); Jamb( "hq", 'x', -384, -383.05f, -58.72f, -58.6f, F, F + 2.05f );
	Pane( "hq", ( u, v ) => v3( u, -58.72f, v ), -386.9f, -380.12f, F, C, -YP, (-384, -383.05f, F, F + 2.05f) ); Pane( "hq", ( u, v ) => v3( -380.12f, u, v ), -62.4f, -58.72f, F, C, -XP );
	Slide( "Archive rack", v3( -383.52f, -58.4f, F ), XP * 1.5f, g => { K( "rack_evidence:grey", -383.52f, -58.57f, F, 180, true, 1, null, g ); Use( "steel" ); B( -384.45f, -58.595f, F + .01f, -382.59f, -58.575f, F + 2.2f ); } ); foreach ( float y in new[] { -61.3f, -59.65f } ) K( y < -60 ? "rack_evidence:grey" : "cabinet_steel_doors", -379.98f, y, F, 90 ); Use( "trim" ); B( -382.5f, -58.13f, F + .001f, -381.1f, -58.1f, F + .003f );
	K( "rack_files", -380.14f, -60.8f, F, -90 ); K( "cabinet_file_four:sand", -386.88f, -59.6f, F, 90 ); K( "cabinet_file_four:sand", -386.88f, -60.1f, F, 90 ); K( "board_cork_wide", -383.7f, -62.385f, F + 1.6f, 180, false ); K( "desk_steel_pedestal:green", -383.7f, -61.7f, F, 180 ); K( "chair_visitor_timber", -383.6f, -60.9f, F, 170 ); K( "crate_packing", -386.3f, -61.9f, F, 4 ); K( "light_tube:grey", -383.5f, -60.4f, C, 0, false );
	Note( "HARBOUR FIRE 1987\nCLOSED BY ORDER - NOT TO LEAVE THIS ROOM", -383.7f, -62.385f, F + 2.44f, YP, .06f, new Color( .55f, .08f, .06f ) ); Glim( -383.5f, -60.4f, C - .6f, 7, 1, .92f, .78f, 2 ); Done();
}
// ============================================================ 5. City library: the reading room behind the shutters
if ( Part( "Shuttered reading room" ) )
{
	const float F = 43.2f, C = 47.4f, X0 = -186.6f, Y1 = -28.4f; Like( "lib", v3( -190, -26, 44.6f ), YP, "white" );
	Shell( X0, -33.5f, -180.5f, Y1, F, C, "lib", "NW", null, (-184.12f, -183.28f, F, F + 2.1f), 'N' ); Jamb( "lib", 'x', -184.12f, -183.28f, Y1 - .12f, Y1, F, F + 2.1f ); Pane( "panel", ( u, v ) => v3( X0 + .12f, u, v ), -33.5f, Y1 - .12f, F, C, XP ); Pane( "panel", ( u, v ) => v3( u, Y1 - .12f, v ), X0 + .12f, -180.5f, F, C, -YP, (-184.12f, -183.28f, F, F + 2.1f) );
	Use( "woodd" ); B( X0 + .1f, -33.5f, 44.3f, -180.5f, -33.44f, C ); B( -180.56f, -33.44f, 44.3f, -180.5f, Y1 - .12f, C );   // closed shutters over the windows, seen from the street as well
	foreach ( var (x, id) in new[] { (-185.77f, "case_books_tall:teak"), (-184.73f, "case_books_mixed:teak"), (-181.02f, "case_books_tall:teak") } ) K( id, x, Y1 + .002f, F, 180 );
	Slide( "Bookcase", v3( -183.7f, Y1 + .2f, F ), XP * .98f, g => { K( "case_books_mixed", -183.7f, Y1 + .014f, F, 180, true, 1, null, g ); Use( "woodd" ); B( -184.21f, Y1 + .002f, F + .01f, -183.19f, Y1 + .012f, F + 2.38f ); } ); Use( "trim" ); foreach ( float y in new[] { .06f, .29f } ) B( -183.1f, Y1 + y, F + .001f, -182.2f, Y1 + y + .02f, F + .003f );   // the scrape it leaves
	K( "table_reading", -183.4f, -31.9f, F, 0 ); foreach ( float x in new[] { -184.3f, -182.6f } ) K( "chair_bentwood", x, -31.0f, F, 5 ); K( "lamp_desk_bank", -183.4f, -31.9f, F + .78f, 0, false ); K( "armchair_wing", -181.2f, -29.4f, F, -40 ); K( "case_books_low", -186.46f, -31, F, 90 ); K( "desk_papers", -184.2f, -31.8f, F + .78f, 10, false ); K( "telescope_tripod:brass", -181.1f, -33, F, 180 );
	Note( "BOOKS THE COUNTY ASKED US TO LOSE\nREAD THEM. PUT THEM BACK.", -183.5f, Y1 - .13f, F + 2.5f, -YP, .07f, new Color( .85f, .72f, .45f ) ); Glim( -183.4f, -31.2f, F + 2.6f, 6.5f, 1, .8f, .55f, 2 ); Done();
}
// ============================================================ 6. Grand Hotel: the bandleader's bar behind the ballroom panelling
if ( Part( "Behind the ballroom" ) )
{
	const float X0 = -205.5f, X1 = -201.8f, Y0 = -230.7f, Y1 = -226.1f; var fl = scene.Trace.Ray( v3( -200, -230, 44.4f ) * U, v3( -200, -230, 42 ) * U ).IgnoreGameObjectHierarchy( root ).Run(); var ww = scene.Trace.Ray( v3( -200, -235, 45.4f ) * U, v3( -210, -235, 45.4f ) * U ).IgnoreGameObjectHierarchy( root ).Run(); float zf = fl.HitPosition.z / U, wx = ww.HitPosition.x / U; notes.Add( $"ballroom floor {zf:0.000}, west wall {wx:0.000} {ww.GameObject?.Name}" );
	// the block runs up to the ceiling with the ballroom's own wainscot, wallpaper, cornice and corner pilasters
	const float WZ = 44.7f, TOP = 49.4f; float C = zf + 2.7f; Like( "ball", v3( -200, -235, 46 ), -XP, "white" ); Like( "ballb", v3( -200, -235, 44 ), -XP, "white" ); Like( "ballp", v3( -200, -233.4f, 46 ), -XP, "white" ); Like( "ballg", v3( -200, -233.4f, 48.6f ), -XP, "white" ); var way = (-228.875f, -227.925f, zf, zf + 2.1f);
	Shell( wx, Y0, X1, Y1, zf, WZ, "ballb", "NSE", null, way, 'E' ); Shell( wx, Y0, X1, Y1, WZ, TOP, "ball", "NSE", null, way, 'E' ); Use( "ballg" ); B( wx, Y0 - .05f, 48.78f, X1 + .05f, Y1 + .05f, 48.88f ); Use( "ballp" ); B( wx, Y0 - .13f, 49.06f, X1 + .13f, Y1 + .13f, TOP );
	foreach ( var (x0, y0, x1, y1) in new[] { (X1 - .5f, Y0 - .1f, X1 + .1f, Y0 + .3f), (X1 - .5f, Y1 - .3f, X1 + .1f, Y1 + .1f) } ) { Use( "ballp" ); B( x0, y0, zf, x1, y1, 48.4f ); Use( "ballg" ); B( x0 - .03f, y0 - .03f, zf, x1 + .03f, y1 + .03f, zf + .28f ); B( x0 - .05f, y0 - .05f, 48.4f, x1 + .05f, y1 + .05f, 48.78f ); }
	Rm( X0, Y0 + .12f, X1 - .12f, Y1 - .12f, zf + .005f, C, "wine", "carpet", "blackceil", ('E', -228.875f, -227.925f, zf, zf + 2.1f) ); Jamb( "wine", 'y', -228.875f, -227.925f, X1 - .12f, X1, zf + .005f, zf + 2.1f, "carpet" );
	void Panel( float y, GameObject g, string pic ) { Use( "ballb" ); B( X1 + .002f, y - .62f, zf + .015f, X1 + .04f, y + .62f, WZ ); Use( "ball" ); B( X1 + .002f, y - .62f, WZ, X1 + .04f, y + .62f, zf + 2.4f ); K( pic, X1 + .045f, y, zf - .05f, 90, false, 1, null, g ); }
	Swing( "Ballroom panel", v3( X1 + .02f, -229.025f, zf ), -96, g => Panel( -228.4f, g, "picture_hills:autumn" ) ); Panel( -227.05f, part, "picture_hills:mist" ); Panel( -229.75f, part, "picture_hills" );
	K( "bar_club:amber", X0 + 1.15f, -227.75f, zf, 0 ); K( "bar_club_back:amber", X0 + 1.15f, Y1 - .13f, zf, 0 ); foreach ( float x in new[] { .8f, 1.6f } ) K( "stool_bar_padded", X0 + x, -228.5f, zf, 180 ); K( "sofa_tuxedo:charcoal", X0 + 1.2f, Y0 + .58f, zf, 180 ); K( "table_side_drum:brown", X0 + 2.6f, Y0 + .45f, zf, 0 ); K( "radio_old", X0 + 2.6f, Y0 + .45f, zf + .52f, 180, false ); K( "guitar_wall", X1 - .13f, -229.9f, zf + .9f, -90, false );
	Note( "THE DRY YEARS 1920 - 1933\nLAST CALL IS WHEN THE BAND STOPS", X0 + .01f, -229.3f, zf + 1.9f, XP, .06f, new Color( .9f, .72f, .4f ) ); K( "light_globe_s", X0 + 2f, -229f, C, 0, false ); Glim( X0 + 2f, -229f, C - .7f, 6, 1, .68f, .4f, 1.9f ); Done();
}
// ============================================================ 7. Birch Road 2 and 4: two wardrobes, one wall
if ( Part( "Wardrobe passage" ) )
{
	const float F = 78.35f; Jamb( "raw", 'y', 471.92f, 472.76f, -813.6f, -813.4f, F, F + 1.86f ); Like( "no2", v3( -815, 473.2f, 79.9f ), XP, "white" ); Like( "no4", v3( -812, 473.2f, 79.9f ), -XP, "white" ); Pane( "no2", ( u, v ) => v3( -813.6f, u, v ), 471.92f, 472.76f, F + 1.86f, F + 1.92f, -XP ); Pane( "no4", ( u, v ) => v3( -813.4f, u, v ), 471.92f, 472.76f, F + 1.86f, F + 1.92f, XP );   // lowered to the height of the wardrobes' backs
	 Pane( "boards", ( u, v ) => v3( u, v, F ), -813.65f, -813.35f, 471.92f, 472.76f, ZP );
	Slide( "Wardrobe No 2", v3( -813.92f, 472.36f, F ), YP * .9f, g => { K( "wardrobe_cottage", -813.905f, 472.36f, F, -90, true, 1, null, g ); Use( "raw" ); B( -813.61f, 471.9f, F + .02f, -813.602f, 472.78f, F + 1.855f ); } ); Slide( "Wardrobe No 4", v3( -813.08f, 472.36f, F ), YP * .9f, g => { K( "wardrobe_cottage:raw", -813.095f, 472.36f, F, 90, true, 1, null, g ); Use( "raw" ); B( -813.398f, 471.9f, F + .02f, -813.39f, 472.78f, F + 1.855f ); } );
	Note( "M. + J.  1964", -813.5f, 471.935f, F + 1.5f, YP, .025f, new Color( .3f, .16f, .1f ) ); Done();
}
// ============================================================ 8. Alder House 20: the panic room at the back of the garage
if ( Part( "Panic room" ) )
{
	const float F = 75.25f, C = 78.05f; Like( "gar", v3( -843, 674, 76.5f ), YP, "white" ); Shell( -844.32f, 675.13f, -839.4f, 677.9f, F, C, "gar", "SW", null, (-842.3f, -841.35f, F, F + 1.86f), 'S' ); Jamb( "steel", 'x', -842.3f, -841.35f, 675.13f, 675.25f, F, F + 1.86f );
	Pane( "gar", ( u, v ) => v3( -844.2f, u, v ), 675.25f, 677.9f, F, C, XP ); Pane( "gar", ( u, v ) => v3( u, 675.25f, v ), -844.2f, -839.4f, F, C, YP, (-842.3f, -841.35f, F, F + 1.86f) );
	Slide( "Garage rack", v3( -841.82f, 674.9f, F ), XP * 1.3f, g => { K( "rack_workshop:grey", -841.82f, 675.1f, F, 0, true, 1, null, g ); Use( "steel" ); B( -842.55f, 675.105f, F + .01f, -841.09f, 675.12f, F + 1.88f ); } ); K( "bed_camp:navy", -843.75f, 676.7f, F, 0 ); K( "desk_steel_pedestal", -841.9f, 677.5f, F, 180 ); K( "monitor_flat:on", -841.7f, 677.6f, F + .74f, 0, false ); K( "radio_set", -842.35f, 677.55f, F + .74f, 0, false ); K( "camp_cooler_steel", -839.8f, 675.7f, F, -90 ); K( "light_tube:grey", -841.8f, 676.6f, C, 0, false );
	Note( "IF THE GATE CAMERA GOES DARK\nCLOSE THE RACK. COUNT TO SIXTY.", -841.8f, 677.89f, F + 1.7f, -YP, .05f, new Color( .15f, .15f, .17f ) ); Glim( -841.8f, 676.4f, C - .6f, 5.5f, .9f, .95f, 1, 1.8f ); Done();
}
// ============================================================ 9. Ashcombe House: the collector's room
if ( Part( "Collector's room" ) )
{
	const float F = 69, C = 72.8f; Like( "ashw", v3( 878, -790, 70.2f ), XP, "panel" ); Shell( 879.5f, -797.2f, 883.42f, -790.2f, F, C, "ashw", "NSW", null, (881.05f, 882, F, F + 2.1f), 'S' ); Jamb( "panel", 'x', 881.05f, 882, -797.2f, -797.08f, F, F + 2.1f );
	Rm( 879.62f, -797.08f, 883.4f, -790.32f, F + .005f, C - .5f, "panel", "carpet", "blackceil", ('S', 881.05f, 882, F, F + 2.1f) ); void Pan( float x, GameObject g, string pic ) { Use( "ashw" ); B( x - .56f, -797.24f, F + .012f, x + .56f, -797.202f, F + 2.45f ); K( pic, x, -797.245f, F, 0, false, 1, null, g ); }
	Swing( "Panel", v3( 882.09f, -797.22f, F ), 94, g => Pan( 881.53f, g, "picture_blocks" ) ); Pan( 880.2f, part, "picture_blocks:clay" );
	K( "chest_gold", 880.1f, -790.8f, F, 0 ); K( "ingots_gold", 881.3f, -790.85f, F, 0 ); K( "picture_hills:day", 883.38f, -793, F, -90, false ); K( "picture_trio:ink", 883.38f, -794.6f, F, -90, false ); K( "picture_blocks:mono", 879.63f, -794.4f, F, 90, false ); K( "armchair_wing:wine", 882.7f, -791.1f, F, -45 ); K( "telescope_tripod:brass", 880.1f, -796.4f, F, 60 ); K( "bookcase_low", 883.2f, -796.2f, F, -90 ); K( "light_wall_picture", 883.38f, -793, F + 2.1f, -90, false );
	Note( "MISSING SINCE THE HARBOUR FIRE", 879.63f, -792.6f, F + 1.6f, XP, .05f, new Color( .85f, .7f, .4f ) ); Glim( 881.5f, -793.6f, F + 2.5f, 7, 1, .78f, .5f, 2 ); Done();
}
// ============================================================ 10. Low Tide gas station: the smugglers' cellar under the forecourt
if ( Part( "Low Tide cellar" ) )
{
	const float T = 12.52f, F = 8.9f; Like( "gas", v3( 196, -862, 13.6f ), YP, "white" );
	Stair( v3( 197.15f, -861.4f, 0 ), -YP, XP, T, F, 17, .22f, 1.1f, 4.94f, 1.05f, 3.37f, 2.84f, 2.84f, "block", "ceilc", "steps", '0', (-1f, -.05f, T, T + 1.88f), "floorc" ); Shell( 197.03f, -865.28f, 198.3f, -860.23f, T, 15.38f, "gas", "WNS", null, (-861.35f, -860.4f, T, T + 1.88f), 'W' ); Jamb( "gas", 'y', -861.35f, -860.4f, 197.03f, 197.15f, T, T + 1.88f, "floorc" ); Pane( "white", ( u, v ) => v3( 198.3f, u, v ), -863.2f, -860.23f, 14, 15.2f, XP );
	Use( "steps" ); B( 194.1f, -865.64f, T - .3f, 198.45f, -865.27f, T - .002f );   // sill of the service bay: between its floor and the forecourt lay bare ground, partly opened now
	Slide( "Parts rack", v3( 196.8f, -860.96f, T ), YP * -1.45f, g => { K( "rack_workshop:red", 197.0f, -860.96f, T, -90, true, 1, null, g ); Use( "steel" ); B( 197.005f, -861.69f, T + .01f, 197.022f, -860.25f, T + 1.89f ); } ); Use( "trim" ); B( 196.55f, -863, T + .001f, 196.57f, -861.7f, T + .003f );
	Rm( 191.4f, -873, 198.4f, -866.34f, F, F + 2.45f, "brickold", "floorc", "ceilc", ('N', 197.15f, 198.25f, F, F + 2.4f) ); foreach ( var (x, y, w) in new[] { (192f, -866.9f, 5f), (192.95f, -866.9f, -6f), (192, -867.8f, 90f) } ) K( "crate_box:grey", x, y, F, w ); K( "crate_open", 192.1f, -869.2f, F, 90 ); K( "barrel_oak:dark", 192.1f, -872.5f, F, 0 ); K( "barrel_oak", 192.8f, -872.6f, F, 40 ); K( "barrel_oak:grey", 193.5f, -872.5f, F, 80 ); K( "table_plank_trestle:grey", 196.5f, -872.3f, F, 0 ); K( "lantern_teak", 196.1f, -872.3f, F + .78f, 0, false ); K( "bench_plank_rustic:grey", 196.5f, -871.4f, F, 180 ); K( "oars_leaning:red", 198.0f, -868.5f, F, -90 ); K( "rope_coil_old", 197.7f, -870, F, 0 ); K( "jerry_can:sky", 194.2f, -866.7f, F, 0 ); K( "jerry_can", 194.6f, -866.7f, F, 12 );
	Note( "TWO LAMPS ON THE PIER - LAND IT\nONE LAMP - STAY OUT", 195, -872.98f, F + 1.7f, YP, .07f, new Color( .85f, .8f, .65f ) ); Glim( 195.4f, -869.6f, F + 1.9f, 8, 1, .7f, .4f, 2 ); Done();
}
// ============================================================ 11. Harlan chapel: the crypt under the altar
if ( Part( "Chapel crypt" ) )
{
	const float T = 98.36f, F = 94.9f; Stair( v3( -31.6f, 887.7f, 0 ), -YP, XP, T, F, 14, .175f, 1.1f, 3.08f, 0, 2.42f, 0, 0, "stone", "stone", "stone", ' ', null, null, false );
	Slide( "Altar", v3( -31.05f, 886.5f, T ), YP * -2.62f, g => { K( "hatch_boards:dark", -31.05f, 886.5f, T + .004f, 90, true, 1, null, g ); K( "altar_table", -31.05f, 886.5f, T + .04f, 90, true, 1, null, g ); }, 34 );
	Rm( -34, 878.4f, -28.4f, 884.62f, F, F + 2.45f, "stone", "stone", "conc", ('N', -31.6f, -30.5f, F, F + 2.4f) ); K( "tomb_slab", -33.3f, 880.4f, F, 0 ); K( "tomb_slab:sand", -29.1f, 880.4f, F, 0 ); K( "chest_plank:dark", -31.2f, 878.8f, F, 180 ); K( "bench_plank_rustic:barn", -33.6f, 883.4f, F, 90 ); K( "lantern_teak", -33.3f, 879.8f, F + .78f, 0, false ); K( "bookcase_low", -28.6f, 883.4f, F, -90 );
	Note( "THEY HID HERE IN THE WINTER OF 1863\nELEVEN CAME. ELEVEN WALKED ON.", -31.2f, 878.42f, F + 1.75f, YP, .06f, new Color( .2f, .19f, .18f ) ); Glim( -31.2f, 881.6f, F + 1.9f, 7, 1, .7f, .4f, 1.9f ); Done();
}
// ============================================================ 12. Harlan barn: the still under the straw
if ( Part( "Still cellar" ) )
{
	const float T = 97.06f, F = 93.9f; Stair( v3( 101, 735.1f, 0 ), XP, YP, T, F, 13, .175f, 1.05f, 2.86f, 0, 2.42f, 0, 0, "conc", "ceilc", "raw", ' ', null, null, false );
	Slide( "Straw", v3( 102.2f, 735.62f, T ), YP * -1.4f, g => { K( "hatch_boards:grey", 102.2f, 735.62f, T + .004f, 0, true, 1, null, g ); K( "hay_bale_stack:old", 102.0f, 735.62f, T + .04f, 0, true, 1, null, g ); K( "hay_loose", 103.15f, 735.6f, T + .04f, 30, false, .5f, null, g ); } );
	Rm( 103.86f, 732.4f, 110, 737.4f, F, F + 2.5f, "conc", "floorc", "raw", ('W', 735.1f, 736.15f, F, F + 2.4f) ); K( "tank_pressure:rust", 109.2f, 736.4f, F, -90, true, .7f ); K( "furnace_assay", 109.3f, 734.4f, F, -90 ); K( "barrel_oak:pale", 105, 732.85f, F, 0 ); K( "barrel_oak", 105.7f, 732.8f, F, 60 ); K( "barrel_half", 108, 733, F, 0 ); K( "workbench_timber:grey", 107.4f, 737, F, 0 ); K( "bottles_row", 107.4f, 736.9f, F + .88f, 0, false ); K( "sack_grain", 104.4f, 737.1f, F, 0 ); K( "sack_open", 105, 737, F, 10 ); K( "stool_milking", 107.2f, 736.1f, F, 0 ); K( "light_caged_s", 107, 734.8f, F + 2.5f, 0, false );
	Note( "GRANDPA'S RECIPE IS BURNT\nTHE POT STILL WORKS", 107, 732.42f, F + 1.7f, YP, .07f, new Color( .8f, .78f, .7f ) ); Glim( 107, 734.8f, F + 1.8f, 7, 1, .75f, .45f, 2 ); Done();
}
// ============================================================ 13. Kingfisher boathouse: the ranger's listening post
if ( Part( "Listening post" ) )
{
	const float F = 128.05f, C = 130.5f; Shell( 1035, 695.77f, 1038.02f, 699.72f, F, C, "upright", "WNE", "upright", (697.2f, 698.15f, F, F + 1.86f), 'W' ); Jamb( "upright", 'y', 697.2f, 698.15f, 1035, 1035.12f, F, F + 1.86f ); Rm( 1035.12f, 695.78f, 1037.9f, 699.6f, F + .005f, C - .1f, "upright", "boards", "upright", ('W', 697.2f, 698.15f, F, F + 1.86f) );
	Slide( "Life jacket locker", v3( 1034.7f, 697.68f, F ), YP * 1.1f, g => { K( "locker_open_duty:teak", 1034.97f, 697.68f, F, -90, true, 1, null, g ); Use( "wood" ); B( 1034.972f, 697.09f, F + .01f, 1034.99f, 698.27f, F + 1.88f ); } ); K( "panel_desk:olive", 1037.5f, 698.6f, F, -90 ); K( "table_cabin:grey", 1036.5f, 696.2f, F, 180 ); K( "radio_set", 1036.4f, 696.2f, F + .76f, 180, false ); K( "stool_stump", 1036.5f, 697, F, 0 );
	Note( "CHANNEL 9 - EVERY NIGHT AT 02:10\nWHO ANSWERS THEM?", 1036.5f, 695.79f, F + 1.75f, YP, .05f, new Color( .2f, .15f, .1f ) ); Glim( 1036.4f, 697.7f, C - .7f, 5, 1, .75f, .5f, 1.7f ); Done();
}
// ============================================================ 14. Mesa hangar: the room behind the lockers
if ( Part( "Contract office" ) )
{
	const float F = 59.65f, C = 61.95f; Like( "han", v3( -948, -770, 60.8f ), YP, "steel" ); Shell( -950.6f, -771.1f, -943.4f, -765.98f, F, C + .1f, "han", "WSE", "han", (-947.5f, -946.55f, F, F + 1.9f), 'S' ); Jamb( "steel", 'x', -947.5f, -946.55f, -771.1f, -770.98f, F, F + 1.9f ); Rm( -950.48f, -770.98f, -943.52f, -766.3f, F + .005f, C, "han", "floorc", "han", ('S', -947.5f, -946.55f, F, F + 1.9f) );
	Slide( "Locker row", v3( -947.02f, -771.35f, F ), XP * 1.4f, g => { K( "locker_row:green", -947.02f, -771.14f, F, 0, true, 1, null, g ); Use( "steel" ); B( -947.75f, -771.13f, F + .01f, -946.29f, -771.112f, F + 1.92f ); } ); K( "locker_row:green", -949.4f, -771.14f, F, 0 );
	K( "table_meeting", -947.2f, -768.2f, F, 0 ); foreach ( var (x, y, w) in new[] { (-947.8f, -769.2f, 180f), (-946.5f, -769.2f, 188f), (-947.1f, -767.2f, 0f) } ) K( "chair_stack_shell:grey", x, y, F, w ); K( "crate_box:olive", -950, -766.9f, F, 0 ); K( "crate_box:olive", -949.1f, -766.85f, F, 4 ); K( "chest_iron:olive", -950, -766.9f, F + .61f, 8 ); K( "rack_radio", -943.9f, -767, F, -90 ); K( "board_cork_wide:green", -943.54f, -769.2f, F + 1.5f, -90, false ); K( "light_tube:grey", -947, -768.4f, C, 0, false );
	Note( "FLIGHT 9 NEVER LANDED HERE\nSIGN NOTHING", -943.6f, -769.2f, F + 1.85f, -XP, .06f, new Color( .6f, .08f, .05f ) ); Glim( -947, -768.4f, C - .5f, 7, 1, .9f, .75f, 1.9f ); Done();
}
// ============================================================ 15. The walled-up platform beside the 1912 culvert
if ( Part( "Canal Street platform" ) )
{
	const float F = 33.07f, C = 37.2f, X0 = -47, X1 = -31, Y0 = -121.4f, Y1 = -111.2f, E = -118;
	const float SP = 34.62f; Like( "culv", v3( -37.2f, -108, 33.8f ), -YP, "brickold" ); Like( "culvu", v3( -37.2f, -108, 34.85f ), -YP, "bricku" );
	Jamb( "brickold", 'x', -36.6f, -35.55f, Y1, -109.62f, F, F + 1.9f, "stone" ); foreach ( var (a, b) in new[] { (-36.72f, -36.6f), (-35.55f, -35.43f) } ) { Use( "culv" ); B( a, -109.66f, F - .15f, b, -109.5f, SP ); Use( "culvu" ); B( a, -109.66f, SP, b, -109.47f, F + 2.02f ); } Use( "culvu" ); B( -36.72f, -109.66f, F + 1.9f, -35.43f, -109.36f, F + 2.03f ); Use( "stone" ); B( -36.74f, -109.8f, F - .2f, -35.41f, -109.28f, F );
	Swing( "Loose brickwork", v3( -35.565f, -109.63f, F ), 96, g => { Use( "culv" ); B( -36.595f, -109.63f, F + .006f, -35.565f, -109.505f, SP ); Use( "culvu" ); B( -36.595f, -109.63f, SP, -35.565f, -109.49f, F + 1.893f ); } );
	Pane( "brickold", ( u, v ) => v3( u, Y1, v ), X0, X1, F, C, -YP, (-36.6f, -35.55f, F, F + 1.9f) ); foreach ( var (x, n) in new[] { (X0, XP), (X1, -XP) } ) { Pane( "bricku", ( u, v ) => v3( x, u, v ), Y0, Y1, F, C, n ); Pane( "brickold", ( u, v ) => v3( x, u, v ), Y0, E, F - 1.1f, F, n ); } Pane( "brickold", ( u, v ) => v3( u, Y0, v ), X0, X1, F - 1.1f, C, YP ); Pane( "ceilc", ( u, v ) => v3( u, v, C ), X0, X1, Y0, Y1, -ZP );
	Pane( "stone", ( u, v ) => v3( u, v, F ), X0, X1, E, Y1, ZP ); Pane( "steps", ( u, v ) => v3( u, E, v ), X0, X1, F - 1.1f, F, -YP ); Pane( "floorc", ( u, v ) => v3( u, v, F - 1.1f ), X0, X1, Y0, E, ZP ); Pane( "white", ( u, v ) => v3( u, v, F + .004f ), X0, X1, E, E + .3f, ZP ); Use( "steps" ); for ( int i = 1; i < 5; i++ ) B( X0, E - .3f * (5 - i), F - 1.1f, X0 + 1.1f, E - .3f * (4 - i), F - 1.1f + i * .22f );
	for ( int i = 0; i < 3; i++ ) K( "track_rail", -43.4f + i * 4, -119.85f, F - 1.1f, 0 ); foreach ( float x in new[] { -43f, -39, -35 } ) { Use( "steps" ); B( x - .2f, -117.2f, F, x + .2f, -116.8f, C ); B( x - .3f, -117.3f, C - .35f, x + .3f, -116.7f, C ); }
	Use( "white" ); B( X0 + 3, Y0 + .005f, F + 1.0f, X1 - 3, Y0 + .03f, F + 2.0f ); Note( "CANAL STREET", -39, Y0 + .04f, F + 1.5f, YP, .5f, new Color( .08f, .16f, .3f ) ); foreach ( float x in new[] { -44.5f, -40.6f } ) K( "bench_waiting_timber:dark", x, Y1 - .4f, F, 0 ); K( "phone_booth:green", X1 - .6f, -112.2f, F, -90 ); K( "newsbox_pedestal", -33.4f, Y1 - .35f, F, 0 ); K( "rucksack_canvas", -45.5f, -112.3f, F, 40 ); foreach ( float x in new[] { -41f, -37 } ) K( "light_globe_m", x, -114.6f, C, 0, false );
	Note( "LAST TRAIN 9 NOVEMBER 1931\nTHE COUNTY BRICKED THE DOOR WITH THE LAMPS STILL ON", -42.6f, Y1 - .012f, F + 1.75f, -YP, .07f, new Color( .12f, .1f, .09f ) ); Glim( -39, -115, C - .9f, 12, 1, .82f, .6f, 2.4f ); Done();
}
return new { faceTotal, doorCount, lampCount, objects = root.GetAllObjects( true ).Count(), notes, byPart = root.Children.Select( c => $"{c.Name} {c.GetAllObjects( true ).Count()}" ).ToArray(), seconds = clock.Elapsed.TotalSeconds };
