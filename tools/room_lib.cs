// Rooms seen from inside, stairs, doors and lamps for scripts with a root of their own: joined between lib.cs and the script (club.cs, fightclub.cs, gunstore.cs). Taken from the head of secrets_more.cs on 30 Dec 2026; see the notes there.
GameObject root = null; var only = Array.Empty<string>();
string CONCR = "materials/sbox/wall/concrete_rough_a.vmat", BLOCKW = "materials/sbox/wall/block_b.vmat", PLASTER = "materials/plaster/wall/plaster_bark.vmat", PANELLED = "materials/sbox/wall/plaster_panelled_01b.vmat", TILEB = "materials/sbox/floor/tile_b.vmat";
const string CONC = "floor_concrete_a", BOARDC = "concrete_ceiling", BRICKB = "wall_brick_b", BRICKO = "wall_brick_older_bottom_dirt", BRICKE = "wall_brick_e", STEEL = "metal_painted_c", TRIM = "concrete_trim_02", STONE = "stonebricktile01dirty", CARPET = "materials/wood/floor/wooden_floor_herringbone_a.vmat";
string RAW = "materials/trimsheets/wood/wood_trim_weathered_blend_01.vmat", PARQ = "materials/wood/floor/wooden_flooring_c.vmat";
await Mats( CONCR, BLOCKW, PLASTER, PANELLED, TILEB, CONC, BOARDC, BRICKB, BRICKO, BRICKE, STEEL, TRIM, STONE, CARPET, RAW, PARQ ); repeat[CONCR] = 3.2f; repeat[BRICKB] = repeat[BRICKO] = repeat[BRICKE] = 2.3f; repeat[STONE] = 2.4f;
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
// A lamp that shines downwards only: nothing above it is lit, whatever its reach. Hot lamps below streets must be of this kind.
void Beam( float x, float y, float z, float r, float outer, float cr, float cg, float cb, float k, Vector3? dir = null ) { var g = new GameObject( true, "Lamp" ) { Parent = part }; g.WorldPosition = v3( x, y, z ) * U; g.WorldRotation = Rotation.LookAt( dir ?? -ZP, YP ); var l = g.Components.Create<SpotLight>(); l.Radius = r * U; l.ConeOuter = outer; l.ConeInner = outer * .6f; l.LightColor = new Color( cr, cg, cb ) * k; l.Shadows = false; lampCount++; }
void Rail( Vector3 a, Vector3 b, float h ) { Use( "trim" ); var keep = faces; faces = bins["trim"]; Bar( styles["trim"].m, a + ZP * h, b + ZP * h, .045f, .045f ); int n = Math.Max( 1, (int)MathF.Round( (b - a).Length / 1.2f ) ); for ( int i = 0; i <= n; i++ ) { var p = a + (b - a) * i / n; Bar( styles["trim"].m, p, p + ZP * h, .035f, .035f ); } faces = keep; }
