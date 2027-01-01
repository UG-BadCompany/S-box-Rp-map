// Roads, tunnels, portals, guardrails, water, sun and sky. Needs world.cs to have run (reads .build/roads.json).
const string ASPHALT = "floor_asphalt_b", PAINT = "materials/sbox/wall/concrete_painted_a.vmat", CONC = "materials/sbox/wall/concrete_rough_a.vmat", TILE = "materials/sbox/wall/tile_a.vmat", STEEL = "metal_trim_galvanized", WATER = "materials/water/water_dark.vmat";
const string GRAVEL = "floor_gravel_a", SANDY = "floor_gravel_sand_a", LITTER = "materials/ironvale_palms/bed_litter.vmat", STOP = "models/sbox/street/street_signs/sign_stop.vmdl"; await Mats( LITTER, GRAVEL, SANDY, ASPHALT, PAINT, CONC, TILE, STEEL, WATER, "materials/sbox/trimsheets/metal/metal_trim_galvanized.vmat" );
await Models( "models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl street_lamp_tall telegraph_pole " + STOP );
repeat[ASPHALT] = 4; repeat[WATER] = 14; repeat[CONC] = 3.2f;
var doc = System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/roads.json" ) ) );
var roads = doc.RootElement.EnumerateArray().Select( e =>
{
	System.Text.Json.JsonElement G( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value;
	return (id: G( "id" ).GetString(), half: G( "half" ).GetSingle(), pts: G( "pts" ).EnumerateArray().Select( a => { var v = a.EnumerateArray().Select( x => x.GetSingle() ).ToArray(); return (p: new Vector3( v[0], v[1], v[2] ), t: new Vector2( v[3], v[4] ), tun: v[5] > .5f); } ).ToArray());
} ).ToArray();
var root = Root( "Road Network" ); var tunnels = Root( "Tunnels" ); int rails = 0, lamps = 0, bores = 0;
var whites = new List<(string, Vector3[], Vector2[])>(); var yellows = new List<(string, Vector3[], Vector2[])>(); var steel = new List<(string, Vector3[], Vector2[])>();
void Into( List<(string, Vector3[], Vector2[])> list, Action build ) { var keep = faces.ToList(); faces.Clear(); build(); list.AddRange( faces ); faces.Clear(); faces.AddRange( keep ); }
void Drain( List<(string, Vector3[], Vector2[])> list, string name, GameObject parent, bool solid, Color tint, float smooth = 0 ) { faces.AddRange( list ); list.Clear(); Flush( name, parent, solid, smooth, tint, name == "Guardrail" ); }
// ---- Where roads meet. Every road keeps its own line and level; near a joint the surfaces are fitted to each other, so that no edge stands proud of the other road.
// Fit() gives the height: roads whose ends meet share one averaged surface, a side road runs into the surface of the road it joins, and the lower one dips out of sight under the other.
float Smooth( float a, float b, float x ) { x = Math.Clamp( (x - a) / (b - a), 0, 1 ); return x * x * (3 - 2 * x); }
const float CROWN = .07f; var lifts = new float[roads.Length]; { int q = 0; for ( int i = 0; i < roads.Length; i++ ) if ( !roads[i].id.StartsWith( "t_" ) ) lifts[i] = .003f * q++; }
int Id( string id ) { int i = Array.FindIndex( roads, r => r.id == id ); return i >= 0 ? i : throw new Exception( "road " + id ); }
foreach ( var id in new[] { "r9n", "r9e", "orchard", "pass", "freight", "dry", "coast", "main" } ) { int i = Id( id ); var last = roads[i].pts[^1]; roads[i].pts = roads[i].pts.Append( (last.p + new Vector3( last.t.x, last.t.y, 0 ) * (id == "pass" ? .4f : 1.7f), last.t, false) ).ToArray(); }   // points come every 2 m, so these stopped short of the joint
var stars = new (Vector2 at, int[] r)[] { (new( -760, 560 ), new[] { "r9n", "orchard", "alder", "birch", "fern" }.Select( Id ).ToArray()), (new( 440, -150 ), new[] { "r9e", "haul", "freight", "gate" }.Select( Id ).ToArray()), (new( 170, -820 ), new[] { "freight", "coast", "heights", "palm" }.Select( Id ).ToArray()), (new( -880, -700 ), new[] { "dry", "coast", "mesa" }.Select( Id ).ToArray()), (new( 80, 800 ), new[] { "orchard", "pass", "farm" }.Select( Id ).ToArray()), (new( 850, 625 ), new[] { "pass", "lodge" }.Select( Id ).ToArray()) };
// side road, road it joins, metres over which it adapts, how: 0 runs into it, 1 only ever rises to its edge (town crossings with painted markings close by), 2 sinks to it inside the crossing, 3 gravel run out over the end of the asphalt
var sides = new (string a, string b, float reach, int how)[] { ("row", "coast", 8, 0), ("strand", "coast", 8, 0), ("village", "orchard", 8, 0), ("dock", "heights", 5, 0), ("crest", "heights", 6, 0), ("surf", "palm", 6, 0), ("works", "freight", 5, 0), ("ramp", "haul", 5, 3), ("r9n", "civic", 9, 0), ("r9e", "main", 8, 0), ("dry", "main", 4, 0), ("r9n", "depot", 1.2f, 1), ("dry", "mill", 1.2f, 1), ("main", "civic", 1.2f, 1), ("canal", "civic", 1.2f, 1), ("market", "civic", 1.2f, 1), ("civic", "granite", 0, 2) }.Select( q => (a: Id( q.a ), b: Id( q.b ), q.reach, q.how) ).ToArray();
// surface height of a road at any point (outside it: the height of its nearest edge) and the distance to its carriageway, negative inside
(float z, float d) Level( int r, float x, float y )
{
	var p = roads[r].pts; float half = roads[r].half, best = 1e9f, z = 0, d = 0; int n = p.Length;
	for ( int k = 0; k + 1 < n; k++ )
	{
		float ax = p[k].p.x, ay = p[k].p.y, ex = p[k + 1].p.x - ax, ey = p[k + 1].p.y - ay, len = MathF.Sqrt( ex * ex + ey * ey ); if ( len < 1e-4f ) continue; float u = ((x - ax) * ex + (y - ay) * ey) / len, c = Math.Clamp( u, 0, len ), qx = ax + ex * c / len - x, qy = ay + ey * c / len - y, m = qx * qx + qy * qy; if ( m >= best ) continue; best = m;
		float beyond = k == 0 && u < 0 ? -u : k == n - 2 && u > len ? u - len : 0, off = beyond > 0 ? MathF.Abs( (x - ax) * ey - (y - ay) * ex ) / len : MathF.Sqrt( m );
		z = p[k].p.z + (p[k + 1].p.z - p[k].p.z) * c / len + CROWN * MathF.Max( 0, 1 - off / half );
		d = beyond > 0 ? (off > half ? MathF.Sqrt( beyond * beyond + (off - half) * (off - half) ) : beyond) : MathF.Max( off - half, -MathF.Min( k * 2 + u, (n - 2 - k) * 2 + len - u ) );
	}
	return (z + lifts[r], d);
}
float Fit( int r, float x, float y, float z )
{
	float sink = 0; void Under( float d ) { if ( d < 0 ) sink = MathF.Max( sink, .035f * Smooth( 0, .6f, -d ) ); }
	foreach ( var s in stars ) if ( s.r.Contains( r ) && (s.at - new Vector2( x, y )).Length < 45 )
	{
		float sum = z, w = 1; foreach ( int o in s.r ) { if ( o == r ) continue; var (zo, d) = Level( o, x, y ); float v = 1 - Smooth( 0, 6, d ); sum += zo * v; w += v; if ( roads[o].half > roads[r].half || roads[o].half == roads[r].half && o < r ) Under( d ); } z = sum / w;
	}
	foreach ( var s in sides ) if ( s.a == r )
	{
		var (zo, d) = Level( s.b, x, y ); if ( d > s.reach ) continue; float v = s.reach > 0 ? 1 - Smooth( 0, s.reach, d ) : 0;
		if ( s.how == 2 ) { z += (zo + .004f - z) * Smooth( 0, 4, -d ); continue; }
		float to = z + (zo - z) * v; z = s.how == 1 ? MathF.Max( z, to ) : to; if ( s.how == 3 ) z += .012f * v; else Under( d );
	}
	return z - sink;
}
bool Town( int r ) => roads[r].id is "main" or "civic" or "canal" or "market" or "depot" or "granite" or "mill" or "capitol" or "union" or "exchange";
var linked = Enumerable.Range( 0, roads.Length ).Select( r => stars.Where( s => s.r.Contains( r ) ).SelectMany( s => s.r ).Concat( sides.Where( s => s.a == r ).Select( s => s.b ) ).Concat( sides.Where( s => s.b == r ).Select( s => s.a ) ).Concat( roads[r].id == "cove" ? new[] { Id( "heights" ) } : roads[r].id == "heights" ? new[] { Id( "cove" ) } : Array.Empty<int>() ).Where( o => o != r ).Distinct().ToArray() ).ToArray();
// mouths of the dirt trails on paved roads: no edge line and no guardrail across them, and a dirt apron from the asphalt down to the track
var mouths = new List<(int trail, int road, int k, int dir)>(); for ( int r = 0; r < roads.Length; r++ ) if ( roads[r].id.StartsWith( "t_" ) ) foreach ( int dir in new[] { 1, -1 } )
{
	if ( roads[r].id == "t_light" ) continue;   // the campground entrance has its own mouth, see below
	int k = dir > 0 ? 0 : roads[r].pts.Length - 1; var p = roads[r].pts[k].p; int to = -1; float best = 4; for ( int o = 0; o < roads.Length; o++ ) if ( !roads[o].id.StartsWith( "t_" ) && !Town( o ) ) { float d = Level( o, p.x, p.y ).d; if ( d < best ) { best = d; to = o; } } if ( to < 0 ) continue;
	for ( int n = 0; n < 12 && Level( to, roads[r].pts[k].p.x, roads[r].pts[k].p.y ).d < .3f; n++ ) k += dir; mouths.Add( (r, to, k, dir) );
}
bool AtMouth( int r, Vector3 p, float more ) => mouths.Any( m => m.road == r && Enumerable.Range( -2, 5 ).Any( i => (roads[m.trail].pts[Math.Clamp( m.k + m.dir * i, 0, roads[m.trail].pts.Length - 1 )].p - p).WithZ( 0 ).Length < roads[m.trail].half + more ) );
// Rounded corners. Between two neighbouring arms of a junction the asphalt widens in a curve, the edge lines follow it round, and the arms that give way get a stop line.
(Vector3 p, Vector2 t) Along( int r, int i, float f )   // point and direction between two road points, on a smooth curve through them
{
	var a = roads[r].pts[i]; var b = roads[r].pts[i + 1]; float len = (b.p - a.p).WithZ( 0 ).Length, f2 = f * f, f3 = f2 * f; var ta = new Vector3( a.t.x, a.t.y, 0 ) * len; var tb = new Vector3( b.t.x, b.t.y, 0 ) * len;
	var q = a.p * (2 * f3 - 3 * f2 + 1) + ta * (f3 - 2 * f2 + f) + b.p * (3 * f2 - 2 * f3) + tb * (f3 - f2); return (q.WithZ( a.p.z + (b.p.z - a.p.z) * f ), Vector2.Lerp( a.t, b.t, f ).Normal);
}
float Top( int r, float x, float y ) => Fit( r, x, y, Level( r, x, y ).z );
Vector3 EdgeAt( int r, float k, float off ) { var p = roads[r].pts; k = Math.Clamp( k, 0, p.Length - 1.001f ); int i = (int)k; var (c, t) = Along( r, i, k - i ); var q = c + new Vector3( -t.y, t.x, 0 ) * off; float z = q.z + lifts[r] + CROWN * MathF.Max( 0, 1 - MathF.Abs( off ) / roads[r].half ); return q.WithZ( Fit( r, q.x, q.y, z ) ); }
float Index( int r, Vector2 at ) { var p = roads[r].pts; float best = 1e9f, k = 0; for ( int i = 0; i + 1 < p.Length; i++ ) { var a = new Vector2( p[i].p.x, p[i].p.y ); var e = new Vector2( p[i + 1].p.x, p[i + 1].p.y ) - a; float u = Math.Clamp( Vector2.Dot( at - a, e ) / MathF.Max( e.LengthSquared, 1e-6f ), 0, 1 ), d = (a + e * u - at).Length; if ( d < best ) { best = d; k = i + u; } } return k; }
var bends = new List<(int ra, float ka, int da, float sa, int rb, float kb, int db, float sb, float radius, bool fill)>();
var noEdge = new List<(int r, int side, float k0, float k1)>(); var noCentre = new List<(int r, float k0, float k1)>(); var stops = new List<(int r, float k, int dir)>();
void Joint( Vector2 at, float radius, string through, string stop, params int[] rs )   // through: roads whose centre line carries on; stop: roads that give way
{
	var arms = new List<(int r, float k, int dir, float ang)>(); var thru = through.Split( ' ', StringSplitOptions.RemoveEmptyEntries ).Select( Id ).ToArray(); var give = stop.Split( ' ', StringSplitOptions.RemoveEmptyEntries ).Select( Id ).ToArray();
	foreach ( int r in rs ) { float k = Index( r, at ); foreach ( int dir in new[] { 1, -1 } ) { float far = k + dir * 5; if ( far < 0 || far > roads[r].pts.Length - 1 ) continue; var q = EdgeAt( r, far, 0 ); arms.Add( (r, k, dir, MathF.Atan2( q.y - at.y, q.x - at.x )) ); } }
	arms = arms.OrderBy( q => q.ang ).ToList(); var clear = new float[arms.Count];
	for ( int i = 0; i < arms.Count; i++ )
	{
		int ib = (i + 1) % arms.Count; var A = arms[i]; var B = arms[ib]; float gap = B.ang - A.ang; if ( gap <= 0 ) gap += MathF.Tau; if ( A.r == B.r || gap > 4.4f ) continue; bool fill = gap < 2.85f; float rad = !fill ? 4 : gap < .6f ? 1.5f : (roads[A.r].id, roads[B.r].id) is ("fern", "birch") or ("birch", "fern") ? 9 : radius, sa = -1, sb = -1;
		if ( fill ) for ( float s = 0; s < 44; s += .1f ) { var p = EdgeAt( A.r, A.k + A.dir * s / 2, A.dir * roads[A.r].half ); if ( Level( B.r, p.x, p.y ).d < 0 ) sa = s; p = EdgeAt( B.r, B.k + B.dir * s / 2, -B.dir * roads[B.r].half ); if ( Level( A.r, p.x, p.y ).d < 0 ) sb = s; } else sa = sb = 1;
		if ( sa < 0 || sb < 0 || sa > 40 || sb > 40 ) continue; if ( radius == 0 ) { if ( fill ) { clear[i] = MathF.Max( clear[i], sa + 1 ); clear[ib] = MathF.Max( clear[ib], sb + 1 ); } continue; }   // an area script has laid square kerbs here
		bends.Add( (A.r, A.k, A.dir, sa, B.r, B.k, B.dir, sb, rad, fill) ); float Back( int r, float k, int dir ) => (dir > 0 ? k : roads[r].pts.Length - 1 - k) < 1.7f ? k - dir * 3 : k; noEdge.Add( (A.r, A.dir, Back( A.r, A.k, A.dir ), A.k + A.dir * (sa + rad) / 2) ); noEdge.Add( (B.r, -B.dir, Back( B.r, B.k, B.dir ), B.k + B.dir * (sb + rad) / 2) ); if ( fill ) { clear[i] = MathF.Max( clear[i], sa + rad * .55f ); clear[ib] = MathF.Max( clear[ib], sb + rad * .55f ); }
	}
	for ( int i = 0; i < arms.Count; i++ ) { var A = arms[i]; if ( thru.Contains( A.r ) ) continue; noCentre.Add( (A.r, A.k - A.dir * 2, A.k + A.dir * clear[i] / 2) ); if ( give.Contains( A.r ) ) stops.Add( (A.r, A.k + A.dir * clear[i] / 2, A.dir) ); }
}
(Vector3[] inner, Vector3[] arc, Vector3 c) Curve( (int ra, float ka, int da, float sa, int rb, float kb, int db, float sb, float radius, bool fill) q )
{
	Vector3 Ea( float s ) => EdgeAt( q.ra, q.ka + q.da * s / 2, q.da * (roads[q.ra].half - .06f) ); Vector3 Eb( float s ) => EdgeAt( q.rb, q.kb + q.db * s / 2, -q.db * (roads[q.rb].half - .06f) );
	const int M = 12; var inner = new Vector3[M + 1]; var arc = new Vector3[M + 1]; var pa = Ea( q.sa + q.radius ); var pb = Eb( q.sb + q.radius ); var c = q.fill ? Ea( q.sa ) : (Ea( q.sa ) + Eb( q.sb )) / 2;
	if ( !q.fill ) { var u = (Ea( q.sa ) - pa).WithZ( 0 ).Normal; var w = (Eb( q.sb ) - pb).WithZ( 0 ).Normal; float x = u.x * w.y - u.y * w.x; if ( MathF.Abs( x ) > .08f ) { var d = pb - pa; float g = (d.x * w.y - d.y * w.x) / x; if ( g > 0 && g < 14 ) c = (pa + u * g).WithZ( (pa.z + pb.z) / 2 ); } }
	for ( int j = 0; j <= M; j++ ) { float t = j / (float)M; inner[j] = (t <= .5f ? Ea( q.sa + q.radius * (1 - 2 * t) ) : Eb( q.sb + q.radius * (2 * t - 1) )) - Vector3.Up * .003f; arc[j] = pa * ((1 - t) * (1 - t)) + c * (2 * t * (1 - t)) + pb * (t * t) - Vector3.Up * .003f; }
	return (inner, arc, c);
}
void Upward( string m, params Vector3[] f ) { if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) Array.Reverse( f ); Face( m, f ); }
void Bend( (int ra, float ka, int da, float sa, int rb, float kb, int db, float sb, float radius, bool fill) q )
{
	var (inner, arc, c) = Curve( q );
	if ( !q.fill )
	{	// outer side of a bend: close the notch between the two square ends
		var mid = (EdgeAt( q.ra, q.ka, 0 ) + EdgeAt( q.rb, q.kb, 0 )) / 2; int m0 = arc.Length - 1; Vector3 In( int j ) { var v = Vector3.Lerp( arc[j], mid, .45f ); return v.WithZ( MathF.Max( Top( q.ra, v.x, v.y ), Top( q.rb, v.x, v.y ) ) - .02f ); } Vector3 Skirt( Vector3 v ) => v + (v - mid).WithZ( 0 ).Normal * .5f - Vector3.Up * .32f;
		for ( int j = 0; j < m0; j++ ) { Upward( ASPHALT, In( j ), arc[j], arc[j + 1] ); Upward( ASPHALT, In( j ), arc[j + 1], In( j + 1 ) ); Upward( ASPHALT, arc[j], arc[j + 1], Skirt( arc[j + 1] ) ); Upward( ASPHALT, arc[j], Skirt( arc[j + 1] ), Skirt( arc[j] ) ); } return;
	}
	 string m = roads[q.ra].id == "ramp" || roads[q.rb].id == "ramp" ? GRAVEL : ASPHALT; int n = arc.Length - 1; Vector3 Out( Vector3 v ) => v + (v - c).WithZ( 0 ).Normal * .5f - Vector3.Up * .32f;
	for ( int j = 0; j < n; j++ ) { Upward( m, inner[j], arc[j], arc[j + 1] ); Upward( m, inner[j], arc[j + 1], inner[j + 1] ); if ( (arc[j] - c).Length > .1f && (arc[j + 1] - c).Length > .1f ) { Upward( m, arc[j], arc[j + 1], Out( arc[j + 1] ) ); Upward( m, arc[j], Out( arc[j + 1] ), Out( arc[j] ) ); } }
}
void BendPaint()
{
	foreach ( var q in bends )
	{
		if ( roads[q.ra].id == "ramp" || roads[q.rb].id == "ramp" ) continue; var (inner, arc, c) = Curve( q ); int n = arc.Length - 1; var mid = (EdgeAt( q.ra, q.ka, 0 ) + EdgeAt( q.rb, q.kb, 0 )) / 2;
		Vector3 In( int j, float o ) { var d = (arc[Math.Min( j + 1, n )] - arc[Math.Max( j - 1, 0 )]).WithZ( 0 ).Normal; var s = new Vector3( -d.y, d.x, 0 ); if ( Vector3.Dot( s, (mid - arc[j]).WithZ( 0 ) ) < 0 ) s = -s; var v = arc[j] + s * o; float len = (inner[j] - arc[j]).WithZ( 0 ).Length, z = len > .5f ? arc[j].z + (inner[j].z - arc[j].z) * MathF.Min( 1, o / len ) : arc[j].z; foreach ( int r in linked[q.ra].Append( q.ra ).Append( q.rb ) ) if ( !Town( r ) && Level( r, v.x, v.y ).d < .02f ) z = MathF.Max( z, Top( r, v.x, v.y ) ); return v.WithZ( z + .018f ); }
		for ( int j = 0; j < n; j++ ) Upward( PAINT, In( j, .24f ), In( j, .36f ), In( j + 1, .36f ), In( j + 1, .24f ) );
	}
	foreach ( var (r, k, dir) in stops )
	{
		float half = roads[r].half; for ( int i = 0; i < 6; i++ ) { float o0 = .32f + (half - .85f) * i / 6, o1 = .32f + (half - .85f) * (i + 1) / 6; Vector3 Q( float s, float o ) => EdgeAt( r, k + dir * s / 2, dir * o ) + Vector3.Up * .018f; Upward( PAINT, Q( .1f, o0 ), Q( .1f, o1 ), Q( .55f, o1 ), Q( .55f, o0 ) ); }
	}
	Flush( "Junction lines", root, false, 0, new Color( .92f, .92f, .88f ), false );
}
Joint( new( -760, 560 ), 5, "", "alder birch fern", stars[0].r ); Joint( new( 440, -150 ), 6, "", "freight gate", stars[1].r ); Joint( new( 170, -820 ), 5, "", "freight palm", stars[2].r ); Joint( new( -880, -700 ), 5, "", "mesa", stars[3].r ); Joint( new( 80, 800 ), 4, "", "farm", stars[4].r ); Joint( new( 850, 625 ), 4, "pass lodge", "", stars[5].r );
Joint( new( -60, -849 ), 5.5f, "coast", "row", Id( "row" ), Id( "coast" ) ); Joint( new( -187, -847 ), 5.5f, "coast", "strand", Id( "strand" ), Id( "coast" ) ); Joint( new( 56, -841 ), 5.5f, "coast", "strand", Id( "strand" ), Id( "coast" ) ); Joint( new( 0, 796 ), 5, "orchard", "village", Id( "village" ), Id( "orchard" ) ); Joint( new( 446, -235 ), 4.5f, "freight", "works", Id( "works" ), Id( "freight" ) );
Joint( new( 235, -829 ), 3, "heights", "dock", Id( "dock" ), Id( "heights" ) ); Joint( new( 813.7f, -299.8f ), 4, "", "", Id( "ramp" ), Id( "haul" ) );
{ int r = Id( "haul" ); float end = roads[r].pts.Length - 1; noCentre.Add( (r, end - 6.5f, end + 1) ); foreach ( int q in new[] { -1, 1 } ) noEdge.Add( (r, q, end - 5.5f, end + 1) ); noEdge.Add( (r, 1, end - 9.5f, end + 1) ); noEdge.Add( (Id( "strand" ), -1, 11.6f, 17.2f) ); int c = Id( "cove" ); noCentre.Add( (c, -1, 6.4f) ); noEdge.Add( (c, 1, -1, 6.2f) ); noEdge.Add( (c, -1, -1, 6.2f) ); stops.Add( (c, 6.45f, 1) ); }   // cove: cove.cs lays the flared joint as far as y -861.5
Joint( new( 940, -850 ), 0, "heights", "crest", Id( "crest" ), Id( "heights" ) ); Joint( new( 175, -888 ), 0, "palm", "", Id( "surf" ), Id( "palm" ) );
// may road r paint a line here (at point p, index k of its line)? The road that carries on keeps its centre line and its far edge line past a side road.
bool Paint( int r, Vector3 p, float k, float off, bool centre )
{
	if ( centre && noCentre.Any( q => q.r == r && k > MathF.Min( q.k0, q.k1 ) && k < MathF.Max( q.k0, q.k1 ) ) ) return false; if ( !centre && noEdge.Any( q => q.r == r && q.side * off > 0 && k > MathF.Min( q.k0, q.k1 ) - .01f && k < MathF.Max( q.k0, q.k1 ) ) ) return false;
	foreach ( int o in linked[r] )
	{
		if ( Town( r ) || Town( o ) ) continue; if ( centre && sides.Any( s => s.a == o && s.b == r ) || roads[r].id == "pass" && roads[o].id == "lodge" ) continue; bool cove = roads[o].id == "cove"; if ( centre && cove || roads[r].id == "cove" ) continue;
		if ( Level( o, p.x, p.y ).d < (cove ? 4.4f : .1f) ) return false;
	}
	return centre || !AtMouth( r, p, .2f );
}
for ( int ri = 0; ri < roads.Length; ri++ )
{
	var road = roads[ri]; if ( road.id.StartsWith( "t_" ) ) continue; // trails are worn into the terrain itself
	var l = road.pts; float half = road.half; bool town = Town( ri ); float lift = lifts[ri];
	Vector3 At( int k, float off, float up = 0 ) { var s = l[k]; return new Vector3( s.p.x - s.t.y * off, s.p.y + s.t.x * off, s.p.z + lift + up ); }
	bool Goes( int a, int b ) => (roads[a].id, roads[b].id) is ("r9n", "civic") or ("civic", "r9n") or ("r9e", "main") or ("main", "r9e") or ("dry", "main") or ("main", "dry");   // one road, two names
	bool Crossing( int k ) => roads.Where( ( o, i ) => i != ri && !o.id.StartsWith( "t_" ) && (town || Town( i )) && !Goes( ri, i ) ).Any( o => o.pts.Any( q => (q.p - l[k].p).WithZ( 0 ).Length < half + o.half + 1 ) );
	bool Junction( int k ) => roads.Where( ( o, i ) => i != ri && !o.id.StartsWith( "t_" ) && (town || Town( i )) ).Any( o => o.pts.Any( q => (q.p - l[k].p).WithZ( 0 ).Length < half + o.half + 1 ) );
	var junction = Enumerable.Range( 0, l.Length ).Select( Junction ).ToArray(); var crossing = Enumerable.Range( 0, l.Length ).Select( Crossing ).ToArray(); int me = ri;
	bool Near( int k ) => linked[me].Any( o => Level( o, l[k].p.x, l[k].p.y ).d < half + 2.6f + (stars.Any( s => s.r.Contains( me ) && s.r.Contains( o ) ) ? 6 : sides.Where( s => s.a == me && s.b == o ).Select( s => s.reach ).DefaultIfEmpty( 1 ).Max()) ); var near = Enumerable.Range( 0, l.Length ).Select( Near ).ToArray();
	float Rise( float off ) => CROWN * MathF.Max( 0, 1 - MathF.Abs( off ) / half );
	for ( int k = 0; k + 1 < l.Length; k++ )
	{
		int e = k + 1; bool fine = near[k] || near[e] || noEdge.Any( q => q.r == me && e >= MathF.Min( q.k0, q.k1 ) - 1 && k <= MathF.Max( q.k0, q.k1 ) + 1 ) || noCentre.Any( q => q.r == me && e >= MathF.Min( q.k0, q.k1 ) - 1 && k <= MathF.Max( q.k0, q.k1 ) + 1 ) || mouths.Any( m => m.road == me && (roads[m.trail].pts[m.k].p - l[k].p).WithZ( 0 ).Length < half + 7 ); int parts = fine ? 4 : 1, cells = fine ? 4 : 1;
		for ( int q = 0; q < parts; q++ )
		{
			float f0 = q / (float)parts, f1 = (q + 1f) / parts, v0 = (k + f0) * 2 / 4f, v1 = (k + f1) * 2 / 4f;
			Vector3 S( float f, float off, float up ) { Vector3 p; if ( fine ) { var (c, d) = Along( me, k, f ); p = c + new Vector3( -d.y, d.x, 0 ) * off + Vector3.Up * lift; } else p = Vector3.Lerp( At( k, off ), At( e, off ), f ); float z = p.z + Rise( off ); return p.WithZ( (fine ? Fit( me, p.x, p.y, z ) : z) + up - (road.id == "row" && p.y < -875 && p.y > -885 ? .009f : 0) ); }   // Strand Street (harbour2.cs) lays its own surface over this crossing
			void Lane( float a, float b, float da = 0, float db = 0 ) => Face( road.id == "ramp" ? GRAVEL : ASPHALT, new[] { S( f0, b, db ), S( f0, a, da ), S( f1, a, da ), S( f1, b, db ) }, new[] { new Vector2( b / 4, v0 ), new Vector2( a / 4, v0 ), new Vector2( a / 4, v1 ), new Vector2( b / 4, v1 ) } );
			for ( int c = -cells; c < cells; c++ ) Lane( half * c / cells, half * (c + 1) / cells );
			if ( !l[k].tun || !l[e].tun )
			{	// the skirt hangs from the edge itself, whatever height the joint gives it
				foreach ( int s in new[] { -1, 1 } ) { Vector3 A( float f ) => S( f, s * half, 0 ); Vector3 B( float f ) { var p = S( f, s * (half + .5f), 0 ); return p.WithZ( A( f ).z - .32f ); } var g = new[] { A( f0 ), A( f1 ), B( f1 ), B( f0 ) }; var uv = new[] { new Vector2( s * half / 4, v0 ), new Vector2( s * half / 4, v1 ), new Vector2( s * (half + .5f) / 4, v1 ), new Vector2( s * (half + .5f) / 4, v0 ) }; if ( s < 0 ) { Array.Reverse( g ); Array.Reverse( uv ); } Face( road.id == "ramp" ? GRAVEL : ASPHALT, g, uv ); }
			}
			if ( crossing[k] ) continue;
			void Strip( float a, float b, bool centre, List<(string, Vector3[], Vector2[])> to ) { if ( road.id == "ramp" ) return; if ( fine && !Paint( me, S( (f0 + f1) / 2, (a + b) / 2, 0 ), k + (f0 + f1) / 2, (a + b) / 2, centre ) ) return; float u = fine ? .017f : .012f; Into( to, () => Quad( PAINT, S( f0, b, u ), S( f0, a, u ), S( f1, a, u ), S( f1, b, u ) ) ); } // haul ramp: loose surface, no paint
			if ( !junction[k] ) { Strip( half - .42f, half - .3f, false, whites ); Strip( -half + .3f, -half + .42f, false, whites ); }
			Strip( .1f, .21f, true, yellows ); Strip( -.21f, -.1f, true, yellows );
			if ( half > 7 && k % 6 < 2 ) { Strip( half / 2 - .06f, half / 2 + .06f, true, whites ); Strip( -half / 2 - .06f, -half / 2 + .06f, true, whites ); }
		}
		if ( !junction[k] )
		{
				if ( !l[k].tun && !town ) foreach ( int s in new[] { -1, 1 } )
				{
					float side = half + 1.1f; var probe = At( k, s * (half + 8) );
					if ( Ground( probe.x, probe.y ) > l[k].p.z - 2.4f ) continue;
					bool blocked = false; foreach ( var post in new[] { At( k, s * side ), At( e, s * side ) } ) blocked |= AtMouth( me, post, 1.6f ) || linked[me].Any( o => Level( o, post.x, post.y ).d < 5 ); if ( blocked ) continue;
					rails++;
					Into( steel, () =>
					{
						var a = At( k, s * side, .62f ); var b = At( e, s * side, .62f ); if ( s > 0 ) (a, b) = (b, a);
						Extrude( STEEL, new Vector2[] { new( 0, -.155f ), new( .025f, -.155f ), new( .075f, -.09f ), new( .02f, 0 ), new( .075f, .09f ), new( .025f, .155f ), new( 0, .155f ), new( .05f, .09f ), new( 0, 0 ), new( .05f, -.09f ) }, a, b, Vector3.Up );
						if ( k % 2 == 0 ) { var g = At( k, s * (side + .1f) ); Box( STEEL, g + new Vector3( -.05f, -.05f, -.7f ), g + new Vector3( .05f, .05f, .8f ) ); }
					} );
				}
		}
		if ( (k + 1) % 32 == 0 || e == l.Length - 1 )
		{
			cancellationToken.ThrowIfCancellationRequested();
			Flush( $"{road.id} surface", root, true, 30 ); Drain( whites, "Edge lines", root, false, new Color( .92f, .92f, .88f ) );
			Drain( yellows, "Centre line", root, false, new Color( .95f, .68f, .12f ) ); Drain( steel, "Guardrail", root, true, Color.White );
		}
	}
	foreach ( var (k, dir) in new[] { (0, -1), (l.Length - 1, 1) } ) if ( !near[k] && !l[k].tun && !town )
	{	// end slope: a road that stops on open ground must not show its underside
		var on = new Vector3( l[k].t.x, l[k].t.y, 0 ) * dir * .5f; Vector3 E( int i ) => i is 0 or 4 ? At( k, (i - 2) / 2f * (half + .5f), -.32f ) : At( k, (i - 2) * half, Rise( (i - 2) * half ) ); Vector3 D( int i ) => i is 0 or 4 ? E( i ) : E( i ) + on - Vector3.Up * .32f;
		for ( int i = 0; i < 4; i++ ) { if ( i > 0 ) Upward( road.id == "ramp" ? GRAVEL : ASPHALT, D( i ), E( i ), D( i + 1 ) ); if ( i < 3 ) Upward( road.id == "ramp" ? GRAVEL : ASPHALT, E( i ), E( i + 1 ), D( i + 1 ) ); } Flush( $"{road.id} end", root, true, 30 );
	}
	// Bores
	for ( int k = 0; k < l.Length; )
	{
		if ( !l[k].tun ) { k++; continue; }
		int end = k; while ( end + 1 < l.Length && l[end + 1].tun ) end++;
		bores++; float hw = half + 1, wall = 4.3f, top = 6.9f;
		var prof = new List<(Vector2 q, float along)>(); float run = 0; Vector2 last = new( hw, -.3f );
		void Add( float x, float z ) { var q = new Vector2( x, z ); run += (q - last).Length; last = q; prof.Add( (q, run) ); }
		Add( hw, -.3f ); Add( hw, 2.6f ); Add( hw, wall ); for ( int a = 1; a < 14; a++ ) { float t = a / 14f * MathF.PI; Add( hw * MathF.Cos( t ), wall + (top - wall) * MathF.Sin( t ) ); } Add( -hw, wall ); Add( -hw, 2.6f ); Add( -hw, -.3f );
		Vector3 Pt( int i, Vector2 q ) { float push = i == k ? -.6f : i == end ? .6f : 0; return At( i, -q.x, q.y ) + new Vector3( l[i].t.x, l[i].t.y, 0 ) * push; }
		for ( int i = k; i < end; i++ )
		{
			int n = i + 1;
			for ( int a = 0; a + 1 < prof.Count; a++ )
			{
				bool low = a == 0 || a == prof.Count - 2; var p = prof[a]; var q = prof[a + 1];
				Face( low ? TILE : CONC, new[] { Pt( i, p.q ), Pt( n, p.q ), Pt( n, q.q ), Pt( i, q.q ) }.Reverse().ToArray(), new[] { new Vector2( i * 2, -p.along ), new Vector2( n * 2, -p.along ), new Vector2( n * 2, -q.along ), new Vector2( i * 2, -q.along ) }.Reverse().Select( v => v / (low ? 2.6f : 3.2f) ).ToArray() );
			}
			foreach ( int s in new[] { -1, 1 } )
			{   // raised walkway and its kerb face
				Vector3 K( int j, float off, float up ) => At( j, s * off, up ); var A = new[] { K( i, half - .02f, .2f ), K( n, half - .02f, .2f ), K( n, hw, .2f ), K( i, hw, .2f ) }; Face( CONC, s > 0 ? A : A.Reverse().ToArray() );
				var B = new[] { K( i, half - .02f, -.05f ), K( n, half - .02f, -.05f ), K( n, half - .02f, .2f ), K( i, half - .02f, .2f ) }; Face( CONC, s > 0 ? B : B.Reverse().ToArray() );
			}
			Into( steel, () => Bar( STEEL, At( i, hw - .28f, 3.75f ), At( n, hw - .28f, 3.75f ), .42f, .07f ) );
			if ( (i - k) % 4 == 2 ) foreach ( int s in new[] { -1, 1 } ) { var at = At( i, s * hw * .55f, wall + (top - wall) * .835f - .06f ); Put( "models/sbox/industrial/industrial_strip_light/industrial_strip_light.vmdl", at, 0, tunnels, 1, Rotation.LookAt( new Vector3( l[i].t.x, l[i].t.y, 0 ) ), false ); }
			if ( (i - k) % 10 == 4 ) { Lamp( At( i, 0, 5.4f ), 17, new Color( 1f, .87f, .68f ) * 2.2f, tunnels ); lamps++; }
			if ( (i - k) % 40 == 39 || n == end ) { Flush( $"{road.id} lining", tunnels, true, 40 ); Drain( steel, "Cable tray", tunnels, false, Color.White ); }
		}
		foreach ( var (i, sign) in new[] { (k, 1), (end, -1) } )
		{
			if ( i == 0 || i == l.Length - 1 ) continue;
			var f = new Vector3( l[i].t.x, l[i].t.y, 0 ) * sign; var r = new Vector3( f.y, -f.x, 0 ); var o = l[i].p; float W = hw + 9, T = 11.2f, thick = 1.7f;
			Vector3 P( float x, float z, float d ) => o + r * x + Vector3.Up * z + f * d;
			void Front( float x0, float z0, float x1, float z1, float x2, float z2, float x3, float z3 ) => Face( CONC, new[] { P( x0, z0, -.62f ), P( x1, z1, -.62f ), P( x2, z2, -.62f ), P( x3, z3, -.62f ) }, new[] { new Vector2( x0, -z0 ) / 3.2f, new Vector2( x1, -z1 ) / 3.2f, new Vector2( x2, -z2 ) / 3.2f, new Vector2( x3, -z3 ) / 3.2f } );
			Front( hw, -1, W, -1, W, T, hw, T ); Front( -W, -1, -hw, -1, -hw, T, -W, T );
			for ( int a = 2; a + 3 < prof.Count; a++ ) { var p = prof[a].q; var q = prof[a + 1].q; Front( q.x, q.y, p.x, p.y, p.x, T, q.x, T ); }
			void Block( float x0, float x1, float z0, float z1, float d0, float d1 ) { Vector3 V( int b ) => P( (b & 1) == 0 ? x0 : x1, (b & 4) == 0 ? z0 : z1, (b & 2) == 0 ? d0 : d1 ); void Q( int a, int b, int c, int d ) => Quad( CONC, V( a ), V( b ), V( c ), V( d ) ); Q( 0, 1, 5, 4 ); Q( 3, 2, 6, 7 ); Q( 2, 0, 4, 6 ); Q( 1, 3, 7, 5 ); Q( 4, 5, 7, 6 ); Q( 0, 2, 3, 1 ); }
			Block( -W - .3f, W + .3f, T, T + .55f, -.95f, thick );                                                    // coping
			foreach ( int s in new[] { -1, 1 } ) { Block( s * W - .35f, s * W + .35f, -1, T, -.85f, thick ); Block( s * (hw + .75f) - .4f, s * (hw + .75f) + .4f, -1, T, -.9f, -.5f ); }   // pilasters
			Quad( CONC, P( -hw - 3, T, .4f ), P( hw + 3, T, .4f ), P( hw + 3, 15.5f, 5.2f ), P( -hw - 3, 15.5f, 5.2f ) );                                                                  // cover slab behind the headwall
			Block( -W, W, 8.2f, 8.5f, -.78f, -.5f );                                                                 // string course
			Block( -hw - 2.4f, hw + 2.4f, -.8f, -.2f, -4, 3.4f );                                                   // threshold slab
			Flush( $"{road.id} portal", tunnels, true );
		}
		k = end + 1;
	}
}
int corners = 0; foreach ( var c in bends ) { Bend( c ); corners++; }
Flush( "Corner surface", root, true, 30 ); BendPaint();
{	// Kessler: the asphalt of the haul road does not stop at a line. Gravel from the ramp lies over its last metres in a ragged tongue, and trucks carry dirt further along the wheel tracks.
	int r = Id( "haul" ); float end = roads[r].pts.Length - 1, half = roads[r].half; float Wave( float v ) => MathF.Sin( v * 2.1f ) * .5f + MathF.Sin( v * 4.7f + 1.3f ) * .3f + MathF.Sin( v * 9.1f + .4f ) * .2f;
	const int A = 24, B = 14; Vector3 V( int i, int j ) { float off = -half + 2 * half * i / A, reach = 7.6f + Wave( off ) * 1.9f - MathF.Abs( off ) * .22f, v = j / (float)B; var e = EdgeAt( r, end - v * reach / 2, off ); return e.WithZ( MathF.Max( e.z + .026f - .036f * MathF.Pow( v, 5 ), Ground( e.x, e.y ) + (j < B ? .03f : 0) ) ); }
	for ( int i = 0; i < A; i++ ) for ( int j = 0; j < B; j++ ) { Upward( GRAVEL, V( i, j ), V( i + 1, j ), V( i + 1, j + 1 ) ); Upward( GRAVEL, V( i, j ), V( i + 1, j + 1 ), V( i, j + 1 ) ); } Flush( "Gravel over the asphalt", root, false, 30, null, false );
	Vector3 Rim( int i, float d ) { float off = -half + 2 * half * i / A, reach = 7.6f + Wave( off ) * 1.9f - MathF.Abs( off ) * .22f; return EdgeAt( r, end - (reach + d) / 2, off ) + Vector3.Up * .03f; } for ( int i = 0; i < A; i++ ) foreach ( var (d0, d1, v0, v1) in new[] { (-1.1f, -.3f, .2f, .98f), (-.3f, 1.3f, .98f, .06f) } ) { float u0 = i * 2 * half / A / 2, u1 = (i + 1) * 2 * half / A / 2; Face( LITTER, new[] { Rim( i, d0 ), Rim( i + 1, d0 ), Rim( i + 1, d1 ), Rim( i, d1 ) }.Reverse().ToArray(), new Vector2[] { new( u0, v0 ), new( u1, v0 ), new( u1, v1 ), new( u0, v1 ) }.Reverse().ToArray() ); }
	foreach ( float at in new[] { -3.7f, -1.7f, 1.7f, 3.7f } ) for ( float s = 5.5f; s < 25 + Wave( at ) * 4; s += .7f )
	{
		float W( float q ) => (.3f + Wave( q * .7f + at ) * .14f) * Math.Clamp( (27 - q) / 14, 0, 1 ); Vector3 Q( float q, int k ) => EdgeAt( r, end - q / 2, at + Wave( q * .23f + at ) * .14f + k * W( q ) * 1.15f ) + Vector3.Up * .012f; float Dn( float q ) => .82f * Math.Clamp( (27 - q) / 16, .12f, 1 ) * Smooth( 4, 7, q );   // dust and grit, thin and see-through: densest in the middle of the track, nothing at its sides
		foreach ( int k in new[] { -1, 1 } ) { var f = new[] { Q( s, 0 ), Q( s + .7f, 0 ), Q( s + .7f, k ), Q( s, k ) }; var uv = new Vector2[] { new( s / 2 + at, Dn( s ) ), new( (s + .7f) / 2 + at, Dn( s + .7f ) ), new( (s + .7f) / 2 + at, .04f ), new( s / 2 + at, .04f ) }; if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) { Array.Reverse( f ); Array.Reverse( uv ); } Face( LITTER, f, uv ); }
	}
	Flush( "Dirt from the trucks", root, false, 0, new Color( .50f, .68f, .86f ), false );
}
{	// Campground entrance on the bend of Strand Street: the sand road widens with two corner radii and meets the asphalt edge (camp.cs lays the road up to x -196.6)
	int r = Id( "strand" ); const float K0 = 11.6f, K1 = 17.2f; float half = roads[r].half; const int NU = 18, NV = 14; Vector2 B2( Vector2 a, Vector2 c, Vector2 e, float v ) => a * ((1 - v) * (1 - v)) + c * (2 * v * (1 - v)) + e * (v * v); var el = EdgeAt( r, K0, -half + .06f ); var er = EdgeAt( r, K1, -half + .06f );
	Vector3 V( int i, int j, float down = 0, float wide = 0 )
	{
		float u = i / (float)NU, v = j / (float)NV; var a = B2( new( -199.4f, -878.2f ), new( -190.6f, -877.4f ), new( el.x, el.y ), v ); var b = B2( new( -200f, -882.9f ), new( -187.4f, -883.4f ), new( er.x, er.y ), v ); var e = EdgeAt( r, K0 + (K1 - K0) * u, -half + .06f ); var p = a + (b - a) * u + (new Vector2( e.x, e.y ) - new Vector2( el.x, el.y ) - (new Vector2( er.x, er.y ) - new Vector2( el.x, el.y )) * u) * (v * v); if ( wide > 0 ) p += (a - b).Normal * (i == 0 ? wide : -wide);
		float g = Ground( p.x, p.y ); return new Vector3( p.x, p.y, down > 0 ? g - down : j == NV ? e.z - .003f : MathF.Max( g + .06f, g + .06f + (e.z - .003f - g - .06f) * Smooth( .1f, 1, v ) ) );
	}
	for ( int j = 0; j < NV; j++ ) { for ( int i = 0; i < NU; i++ ) { Upward( SANDY, V( i, j ), V( i + 1, j ), V( i + 1, j + 1 ) ); Upward( SANDY, V( i, j ), V( i + 1, j + 1 ), V( i, j + 1 ) ); } foreach ( int i in new[] { 0, NU } ) Upward( SANDY, V( i, j ), V( i, j + 1 ), V( i, j + 1, .05f, .7f ), V( i, j, .05f, .7f ) ); }
	Flush( "Campground mouth", root, true, 30, new Color( 1, .91f, .76f ), false );
}
{	// head of the Pit Ramp: gravel runs down to the ground instead of ending in a lip
	int r = Id( "ramp" ); float half = roads[r].half; var back = -new Vector3( roads[r].pts[0].t.x, roads[r].pts[0].t.y, 0 ); Vector3 V( int i, int j ) { var e = EdgeAt( r, 0, -half - .5f + (2 * half + 1) * i / 12f ); if ( i is 0 or 12 ) e.z -= .1f; var q = e + back * (j * .6f); float g = Ground( q.x, q.y ); return j == 0 ? e : q.WithZ( j == 5 ? g - .06f : MathF.Max( g + .02f, e.z + (g - e.z) * Smooth( 0, 5, j ) ) ); }
	for ( int i = 0; i < 12; i++ ) for ( int j = 0; j < 5; j++ ) { Upward( GRAVEL, V( i, j ), V( i + 1, j ), V( i + 1, j + 1 ) ); Upward( GRAVEL, V( i, j ), V( i + 1, j + 1 ), V( i, j + 1 ) ); } Flush( "Ramp head", root, true, 30, null, false );
	// edge lines round the flared joint that cove.cs lays between Sable Heights Drive and Sable Bay Road
	foreach ( int s in new[] { 0, 1 } ) { float xa = s == 0 ? 793.6f : 806.8f, ya = -842.35f - (xa - 800) * .19f - 4.35f, xb = s == 0 ? 797.75f : 804.35f, d = s == 0 ? 1 : -1; Vector3 Q( int j, float o ) { float v = j / 14f; float x = MathX.Lerp( xa, xb, MathF.Pow( v, .55f ) ) + d * o, y = MathX.Lerp( ya, -861.5f, v ); return new Vector3( x, y, scene.Trace.Ray( new Vector3( x, y, 66 ) * U, new Vector3( x, y, 55 ) * U ).Run().EndPosition.z / U + .02f ); } for ( int j = 0; j < 14; j++ ) Upward( PAINT, Q( j, .24f ), Q( j, .36f ), Q( j + 1, .36f ), Q( j + 1, .24f ) ); }
	Flush( "Junction lines", root, false, 0, new Color( .92f, .92f, .88f ), false );
}
// Stop signs beside the stop lines, unless an area script already put one there
int signs = 0; { var there = scene.GetAllObjects( true ).Where( g => g.Name.Contains( "sign_stop" ) && g.Root != root ).Select( g => g.WorldPosition / U ).ToArray(); foreach ( var (r, k, dir) in stops ) { var q = EdgeAt( r, k + dir * .3f, dir * (roads[r].half + 1.35f) ); if ( (q - new Vector3( 259.5f, -832, q.z )).Length < 1.5f ) q = new Vector3( 261.5f, -834, q.z ); /* fork of Dock Approach: on the sand island, not on the asphalt */ if ( there.Any( w => (w - q).WithZ( 0 ).Length < 9 ) ) continue; var a = EdgeAt( r, k, 0 ); var b = EdgeAt( r, k + dir, 0 ); Put( STOP, new Vector3( q.x, q.y, Ground( q.x, q.y ) - .04f ), MathF.Atan2( b.y - a.y, b.x - a.x ) * 57.29578f, root ); signs++; } }
// Trail mouths
int aprons = 0;
foreach ( var m in mouths )
{
	if ( roads[m.trail].id is "t_hollow" ) continue;   // Alder Court lays its own
	var p = roads[m.trail].pts[m.k].p; float k0 = Index( m.road, new Vector2( p.x, p.y ) ); var mid = EdgeAt( m.road, k0, 0 ); var nx = EdgeAt( m.road, k0 + .2f, 0 ) - mid; bool sandy = roads[m.trail].id == "t_forest"; int s = (p.x - mid.x) * -nx.y + (p.y - mid.y) * nx.x > 0 ? 1 : -1; float half = roads[m.road].half, W = roads[m.trail].half + 1.5f; const int NU = 14, NV = 8;
	Vector3 V( int i, int j )
	{
		float u = -W + 2 * W * i / NU, round = MathF.Abs( u ) / W, reach = (3.6f + MathF.Sin( i * .8f + p.x ) * .35f) * (1 - .55f * round * round * round * round), v = j / (float)NV; bool rim = i == 0 || i == NU || j == NV; var e = EdgeAt( m.road, k0 + u / 2, s * (half - .06f) ); var q = EdgeAt( m.road, k0 + u / 2, s * (half + reach) ); float x = e.x + (q.x - e.x) * v, y = e.y + (q.y - e.y) * v, g = Ground( x, y );
		return new Vector3( x, y, rim ? (j == 0 ? e.z - .08f : g - .05f) : j == 0 ? e.z - .003f : MathF.Max( g + .025f, e.z + (g + .03f - e.z) * Smooth( 0, 1, v ) ) );
	}
	for ( int i = 0; i < NU; i++ ) for ( int j = 0; j < NV; j++ ) { void Up( params Vector3[] f ) { if ( Vector3.Cross( f[1] - f[0], f[2] - f[0] ).z < 0 ) Array.Reverse( f ); Face( sandy ? SANDY : GRAVEL, f ); } Up( V( i, j ), V( i + 1, j ), V( i + 1, j + 1 ) ); Up( V( i, j ), V( i + 1, j + 1 ), V( i, j + 1 ) ); }
	Flush( $"{roads[m.trail].id} mouth", root, true, 30, sandy ? new Color( 1, .91f, .76f ) : new Color( .95f, .95f, .95f ), false ); aprons++;
}
var env = Root( "Environment" );
foreach ( var g in scene.GetAllObjects( true ).Where( g => g.Parent == scene && g.Name is "Directional Light" or "Point Light" ).ToArray() ) g.DestroyImmediate();
// Engine water: draws the surface and gives swimming, buoyancy, waves and underwater fog.
WaterBody Water( string name, Vector3 centre, bool ocean, Vector2 size, float depth, float wave, float length )
{
	var w = new GameObject( false, name ); w.Parent = env; w.WorldPosition = centre * U; w.NetworkMode = NetworkMode.Never;
	var body = w.Components.Create<WaterBody>(); body.Ocean = ocean; body.Size = size * U; body.Depth = depth * U;
	body.Waves = wave > 0; body.WaveHeight = wave * U; body.WaveLength = length * U; body.WaveDirection = 70; body.Material = Material.Load( "materials/water/dark.water.vmat" );
	w.Enabled = true; return body;
}
Water( "Sable Sound", new Vector3( 0, -1100, 8 ), true, new Vector2( 2560, 2560 ), 40, .16f, 14 );
Water( "Corrow Lake", new Vector3( 919, 740, 124 ), false, new Vector2( 262, 184 ), 14, .04f, 6 );
var sun = new GameObject( true, "Sun" ); sun.Parent = env; sun.WorldRotation = Rotation.From( 47, 142, 0 );
var dl = sun.Components.Create<DirectionalLight>(); dl.LightColor = new Color( 1f, .93f, .82f ) * 1.6f; dl.SkyColor = new Color( .50f, .54f, .58f ); dl.Shadows = true; dl.ContactShadows = true;
var sky = new GameObject( true, "Sky" ); sky.Parent = env; var sb2 = sky.Components.Create<SkyBox2D>(); sb2.SkyMaterial = Material.Load( "materials/skybox/skybox_day_01.vmat" ); sb2.SkyIndirectLighting = true;
var fog = sky.Components.Create<GradientFog>(); fog.Color = new Color( .62f, .71f, .8f, .8f ); fog.StartDistance = 14000; fog.EndDistance = 210000; fog.Height = 14000; fog.FalloffExponent = 1.6f;
return new { faceTotal, rails, lamps, bores, corners, aprons, signs, seconds = clock.Elapsed.TotalSeconds };
