// Mirrors over the wash basins that have none, under their own root "Basin Mirrors". Run from tools: python sb.py cs lib.cs mirrors.cs
// Run it again after any area script that moves or adds a basin: it looks at the basins that stand in the scene now and rebuilds only its own root.
// Dry run (places nothing, only counts and lists): write "dry" into .build/mirrors_mode.txt; remove the file for the real run. "without Works East|Sable Cove" leaves those areas out. Report: .build/mirrors.json.
// A mirror is only hung where rays over its whole area meet one flat piece of wall (a window, a frame, a shelf, a pipe or the end of the wall fails), where no other
// model stands in its space, and where no door leaf passes through it between shut and open. Otherwise a narrower one is tried, then the place is listed.
// Models: kit_mirrors.py, kit_home.py. No collision, no lamp, glossy material only.
string dirB = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ), modeFile = dirB + "mirrors_mode.txt"; var mode = System.IO.File.Exists( modeFile ) ? System.IO.File.ReadAllText( modeFile ).Trim() : ""; bool dry = mode == "dry"; var without = mode.StartsWith( "without " ) ? mode[8..].Split( '|' ) : Array.Empty<string>(); const string ROOTNAME = "Basin Mirrors";

// ---- what suits where: the first text that is found in "area/place" decides. Two lists: wanted, then the narrow ones that are tried when nothing of the first fits.
var styles = new (string where, string want)[]
{
	( "Cooper Court", "mirror_clip mirror_cabinet mirror_shelf mirror_plain:white mirror_clip:white mirror_cabinet:grey mirror_round" ),
	( "Mill Terrace", "mirror_cabinet mirror_plain:dark mirror_shelf:oak mirror_round:oak mirror_clip:brass" ),
	( "Granite Terrace", "mirror_shelf mirror_plain mirror_cabinet:oak mirror_round mirror_plain:white mirror_clip" ),
	( "walk-up", "mirror_clip mirror_plain:white mirror_cabinet:grey mirror_shelf mirror_clip:brass mirror_round:oak" ),
	( "Downtown Apartments", "mirror_plain mirror_shelf:walnut mirror_cabinet mirror_round:brass mirror_plain:dark mirror_cabinet:oak" ),   // Marlowe House and the corner houses
	( "Alder Court", "mirror_plain:white mirror_shelf mirror_round:brass mirror_cabinet" ), ( "Birch Road", "mirror_shelf:oak mirror_round:oak mirror_plain:dark" ), ( "Fernhollow", "mirror_plain mirror_cabinet:oak mirror_shelf:walnut" ),
	( "Harbour Town/Hotel", "mirror_shelf:walnut mirror_round:brass" ), ( "Harbour Town/Surgery", "mirror_cabinet" ), ( "Harbour Town/Rescue", "mirror_clip" ), ( "Harbour Town", "mirror_round:oak mirror_shelf mirror_plain:white mirror_cabinet mirror_shelf:oak" ),
	( "Harbour Row/Pub", "mirror_plain:dark" ), ( "Harbour Row", "mirror_shelf:oak mirror_plain:white mirror_cabinet mirror_round" ),
	( "Harlan Flats", "mirror_villa:oak" ), ( "Harlan Village", "mirror_plain mirror_shelf:oak" ),   // the farmhouse has a tin plate as a mirror: the deep frame covers it
	( "Corrow", "mirror_plain:dark mirror_round:oak" ), ( "Sable Cove", "mirror_round:brass" ), ( "Sable Heights", "mirror_villa:black mirror_arch" ),
	( "Works East", "mirror_clip mirror_clip:white" ), ( "", "mirror_plain:white mirror_clip" )   // washrooms of public buildings
};
const string NARROW = "mirror_cabinet_slim mirror_slim mirror_cabinet_slim:oak mirror_slim:black mirror_cabinet_slim:grey mirror_slim:oak";
// ---- basins that stay without one, with the reason
string Skip( string path, string id, Vector3 p )
{
	if ( path.StartsWith( "Downtown Police" ) && id == "sink_03" ) return "police cell: no glass there";
	if ( path.StartsWith( "Downtown Civic" ) ) return "has a dark glass panel (dt_civic.cs)";
	if ( path.Contains( "Convention Center" ) ) return "has a glass panel (dt_halls.cs)";
	if ( path.StartsWith( "Downtown Hotel" ) && p.x < -217 && p.x > -218.5f && p.y < -232 && p.y > -235 ) return "kitchen sink of the grill";
	if ( path.Contains( "Sinkhole homestead" ) ) return "kitchen sink between cooker and cupboard";
	if ( path.StartsWith( "Downtown Medical" ) && ((p - new Vector3( -450.88f, -152.4f, p.z )).Length < .3f || (p - new Vector3( -462.1f, -137.3f, p.z )).Length < .3f) ) return "treatment room: hand wash place, soap dispenser above";
	return null;
}

string PathOf( GameObject g ) { var l = new List<string>(); for ( var q = g; q is not null && q != scene; q = q.Parent ) l.Insert( 0, q.Name ); return string.Join( "/", l ); }
string Id( Model m ) => System.IO.Path.GetFileNameWithoutExtension( m?.ResourcePath ?? "" );
var old = scene.Children.Where( g => g.Name == ROOTNAME ).ToArray(); if ( !dry ) foreach ( var g in old ) g.DestroyImmediate();
var renderers = scene.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null ).ToArray();
var basins = renderers.Where( r => Id( r.Model ) is "basin_pedestal" or "basin_cabinet" or "sink_01" or "sink_02" or "sink_03" ).OrderBy( r => PathOf( r.GameObject ) ).ThenBy( r => r.WorldPosition.z ).ThenBy( r => r.WorldPosition.x ).ThenBy( r => r.WorldPosition.y ).ToArray();
var have = renderers.Where( r => Id( r.Model ).StartsWith( "mirror_" ) || Id( r.Model ) == "bar_club_back" ).Select( r => r.WorldPosition / U ).ToArray(); var doors = scene.GetAllComponents<Sandbox.Mapping.Door>().ToArray();
if ( basins.Length < 200 ) throw new Exception( $"only {basins.Length} basins in the scene: an area is missing, nothing done" );
Model Kit( string id ) { var m = Model.Load( $"models/ironvale_kit/{id}.vmdl" ); if ( m is null || m.IsError ) throw new Exception( $"model {id} is missing: kit_mirrors_install.py and compile_kit.cs first" ); return m; }
foreach ( var id in styles.SelectMany( s => s.want.Split( ' ' ) ).Concat( NARROW.Split( ' ' ) ).Select( s => s.Split( ':' )[0] ).Distinct() ) Kit( id );   // stops before anything is built

// Does this mirror fit? wall = point on the floor line of the wall behind the middle of the basin, o = direction into the room. Returns null when it fits, else the reason.
string Fits( Model m, string id, GameObject basin, GameObject[] leaves, Vector3 back, Vector3 o, ModelRenderer[] close, out Vector3 at )
{
	var right = Vector3.Cross( Vector3.Up, o ).Normal; var b = m.Bounds; float w = b.Size.x / U, z0 = b.Mins.z / U, z1 = b.Maxs.z / U, deep = -b.Mins.y / U; at = back; bool cover = id == "mirror_villa"; float near = 9, far = -9; const float OUT = .45f, LONG = 1.0f;
	SceneTraceResult Ray( float a, float z ) { var s = (back + right * a + Vector3.Up * z + o * OUT) * U; var t = scene.Trace.Ray( s, s - o * LONG * U ).IgnoreGameObjectHierarchy( basin ).UseRenderMeshes( true ); foreach ( var l in leaves ) t = t.IgnoreGameObjectHierarchy( l ); return t.Run(); }
	for ( int i = 0; i <= 14; i++ ) for ( int j = 0; j <= 20; j++ )
	{
		bool inner = i is > 0 and < 14 && j is > 0 and < 20; if ( inner && (i % 3 > 0 || j % 3 > 0) ) continue; float a = (i / 14f - .5f) * (w + .03f), z = z0 - .015f + (z1 - z0 + .03f) * j / 20; var h = Ray( a, z ); string what = h.GameObject?.Name ?? "?";
		if ( !h.Hit ) return $"no wall at {a:0.00}, height {z:0.00}"; if ( h.Component is not MeshComponent ) return $"{what} in front of the wall at height {z:0.00}"; if ( Vector3.Dot( h.Normal, o ) < .995f ) return $"{what} is not a flat wall at height {z:0.00}";
		float d = OUT - h.Distance / U;  if ( cover && inner ) { if ( d > near + .026f || d < near - .008f ) return $"{what} stands {(d - near) * 1000:0} mm off the wall at height {z:0.00}"; continue; }
		if ( what.ToLower().Contains( "glass" ) || what.ToLower().Contains( "window" ) || what.ToLower().Contains( "curt" ) ) return $"{what} at height {z:0.00}"; near = MathF.Min( near, d ); far = MathF.Max( far, d ); if ( far - near > .008f ) return $"wall not in one plane ({(far - near) * 1000:0} mm, {what} at height {z:0.00}): window, trim or ledge";
	}
	at = back + o * (far + .002f); var hang = at;
	// other models in its space, by their boxes: small things slip between the rays
	var mid = (hang + Vector3.Up * (z0 + z1) / 2) * U; foreach ( var r in close )
	{
		if ( !r.IsValid() || r.GameObject == basin || leaves.Any( l => r.GameObject == l || r.GameObject.Parent == l ) || (r.WorldPosition - mid).Length > 3 * U ) continue; var rb = r.Model.Bounds; if ( rb.Size.Length > 3.2f * U ) continue; var x = r.WorldTransform;
		for ( int i = 0; i <= 6; i++ ) for ( int j = 0; j <= 8; j++ ) for ( int k = 0; k < 3; k++ ) { var q = x.PointToLocal( (hang + right * (i / 6f - .5f) * w + Vector3.Up * (z0 + (z1 - z0) * j / 8) + o * (.004f + deep * k / 2)) * U ); if ( q.x > rb.Mins.x && q.x < rb.Maxs.x && q.y > rb.Mins.y && q.y < rb.Maxs.y && q.z > rb.Mins.z && q.z < rb.Maxs.z ) return $"{Id( r.Model )} takes the place"; }
	}
	// door leaves on their whole way
	foreach ( var g in leaves )
	{
		var door = g.Components.Get<Sandbox.Mapping.Door>( FindMode.EverythingInSelf ); var r = g.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelfAndDescendants ).FirstOrDefault( q => q.Model is not null ); if ( door is null || r is null ) continue; var lb = r.Model.Bounds.Transform( g.WorldTransform.ToLocal( r.WorldTransform ) );
		for ( int n = 0; n <= 20; n++ )
		{
			var turn = g.WorldRotation * Rotation.FromYaw( door.TargetAngle * n / 20 );
			for ( int i = 0; i <= 12; i++ ) for ( int e = 0; e < 2; e++ ) for ( int f = 0; f < 2; f++ )
			{
				bool alongX = lb.Size.x > lb.Size.y; float t = i / 12f; var l = new Vector3( alongX ? MathX.Lerp( lb.Mins.x, lb.Maxs.x, t ) : e == 0 ? lb.Mins.x : lb.Maxs.x, alongX ? (e == 0 ? lb.Mins.y : lb.Maxs.y) : MathX.Lerp( lb.Mins.y, lb.Maxs.y, t ), 0 ); var q = (g.WorldPosition + turn * (l * g.WorldScale)) / U - hang; float lz = (g.WorldPosition.z + lb.Maxs.z * g.WorldScale.z) / U - hang.z;
				if ( lz > z0 && MathF.Abs( Vector3.Dot( q, right ) ) < w / 2 + .02f && Vector3.Dot( q, o ) < deep + .015f && Vector3.Dot( q, o ) > -.05f ) return "door leaf passes there";
			}
		}
	}
	return null;
}

var root = dry ? null : Root( ROOTNAME ); var places = new Dictionary<string, GameObject>(); var rows = new List<object>(); var count = new Dictionary<string, int>(); var skipped = new Dictionary<string, int>(); var failed = new List<string>(); var narrow = new List<string>(); int had = 0, made = 0;
foreach ( var r in basins )
{
	cancellationToken.ThrowIfCancellationRequested(); var g = r.GameObject; var p = g.WorldPosition / U; var path = PathOf( g ); var id = Id( r.Model );
	if ( have.Any( m => (m.WithZ( 0 ) - p.WithZ( 0 )).Length < .8f && MathF.Abs( m.z - p.z ) < 1.8f ) ) { had++; continue; }
	if ( without.Contains( path.Split( '/' )[0] ) ) { skipped["left out by the mode file"] = skipped.GetValueOrDefault( "left out by the mode file" ) + 1; continue; }
	if ( Skip( path, id, p ) is string why ) { skipped[why] = skipped.GetValueOrDefault( why ) + 1; continue; }
	var o = (id.StartsWith( "basin" ) ? g.WorldRotation * new Vector3( 0, -1, 0 ) : g.WorldRotation.Forward).WithZ( 0 ).Normal; var leaves = doors.Where( d => (d.WorldPosition / U - p).Length < 2.6f ).Select( d => d.GameObject ).ToArray();
	var close = renderers.Where( q => q.IsValid() && (q.WorldPosition / U - p).Length < 4 && q.Model.Bounds.Size.Length < 3.2f * U ).ToArray(); var want = styles.First( s => path.Contains( s.where ) ).want.Split( ' ' ); string best = null; var at = p; string reason = null;
	// same picking rule as KitAny: not what already hangs near, otherwise by place
	float Cost( string c, int i ) { var q = c.Split( ':' ); var ver = q.Length > 1 ? q[1] : "default"; return kitSeen.Where( k => k.id == q[0] && (k.at - p).Length < 12 ).Sum( k => (k.version == ver ? 3f : 1f) * (1.2f - (k.at - p).Length / 12) ) + ((Math.Abs( (int)MathF.Round( p.x * 4 ) * 31 + (int)MathF.Round( p.y * 4 ) * 17 + (int)MathF.Round( p.z * 4 ) * 7 ) + i * 37) % 101) / 400f; }
	foreach ( var list in new[] { want, NARROW.Split( ' ' ) } )
	{
		foreach ( var c in list.Select( ( e, i ) => (name: e, cost: Cost( e, i )) ).OrderBy( q => q.cost ).Select( q => q.name ).ToArray() ) { var name = c.Split( ':' )[0]; var no = Fits( Kit( name ), name, g, leaves, p, o, close, out var spot ); if ( no is null ) { best = c; at = spot; break; } reason ??= $"{name}: {no}"; }
		if ( best is not null ) { if ( list != want ) narrow.Add( $"{path} {p.x:0.0},{p.y:0.0},{p.z:0.0}: {best}, because {reason}" ); break; }
	}
	if ( best is null ) { failed.Add( $"{path} {p.x:0.00},{p.y:0.00},{p.z:0.00}: {reason}" ); continue; }
	var v = best.Split( ':' ); float yaw = Rotation.LookAt( o ).Yaw() + 90; made++; count[best] = count.GetValueOrDefault( best ) + 1; rows.Add( new { m = best, p = new[] { at.x, at.y, at.z }, o = new[] { o.x, o.y }, path } );
	if ( dry ) { kitSeen.Add( (v[0], v.Length > 1 ? v[1] : "default", at) ); continue; }
	var area = path.Split( '/' )[0]; if ( !places.TryGetValue( area, out var parent ) ) { places[area] = parent = new GameObject( true, area ); parent.Parent = root; parent.Tags.Add( "world" ); }
	KitPut( v[0], at, yaw, parent, v.Length > 1 ? v[1] : null, 1, null, false );
}
System.IO.File.WriteAllText( dirB + "mirrors.json", System.Text.Json.JsonSerializer.Serialize( new { dry, rows, narrow, failed } ) );
return new { dry, basins = basins.Length, had, made, skipped, failed, narrow, count, seconds = clock.Elapsed.TotalSeconds };
