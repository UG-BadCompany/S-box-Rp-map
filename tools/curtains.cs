// Hangs the curtains of kit_curtains.py in place of every older one, under the root "Curtains". Run after the last area script: python sb.py cs lib.cs curtains.cs      Safe to run again.
// The older curtains (curtain_pair, _half, _tied, _ward, _ward_short and the folded sheets in the guest rooms of the Ironvale Grand) only mark the places: they are read, noted in .build/curtain_places.txt
// and taken away. After a new run of an area script its marks are there again; then the notes of that area are replaced by them.
var file = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/curtain_places.txt" ); var inv = System.Globalization.CultureInfo.InvariantCulture; var bad = new List<string>(); string F( float v ) => v.ToString( "0.000", inv );
foreach ( var id in "open_s open_m open_l drawn_s drawn_m drawn_l open_s_rail open_m_rail drawn_s_rail drawn_m_rail long_m long_l long_x longdrawn_m longdrawn_l cubicle cubicle_short".Split( ' ' ) ) { var m = Model.Load( $"models/ironvale_kit/curtain_{id}.vmdl" ); if ( m is null || m.IsError || m.Bounds.Size.Length < 20 ) bad.Add( id ); else modelCache["curtain_" + id] = m; }
if ( bad.Count > 0 ) return "NOTHING CHANGED, models missing (wait for the content build, then again): " + string.Join( " ", bad );
// place: area, kind, colour, hem in the middle of the window on the wall, yaw, width of the rod, height of the rod over the hem
var places = System.IO.File.Exists( file ) ? System.IO.File.ReadAllLines( file ).Select( l => l.Split( '\t' ) ).Select( c => (area: c[0], kind: c[1], look: c[2], at: new Vector3( float.Parse( c[3], inv ), float.Parse( c[4], inv ), float.Parse( c[5], inv ) ), yaw: float.Parse( c[6], inv ), W: float.Parse( c[7], inv ), H: float.Parse( c[8], inv )) ).ToList() : new();
var found = new List<(string area, string kind, string look, Vector3 at, float yaw, float W, float H)>(); var marks = new List<GameObject>();
foreach ( var r in scene.GetAllComponents<ModelRenderer>().Where( r => r.GameObject.Root.Name != "Curtains" ) )
{
	var id = System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? "" ); if ( id is not ("curtain_pair" or "curtain_half" or "curtain_tied" or "curtain_ward" or "curtain_ward_short") ) continue; var s = r.WorldScale; bool tied = id == "curtain_tied"; var look = string.IsNullOrEmpty( r.MaterialGroup ) || r.MaterialGroup == "default" ? "linen" : r.MaterialGroup;
	found.Add( (r.GameObject.Root.Name, id switch { "curtain_pair" => "open", "curtain_half" => "drawn", "curtain_tied" => "long", "curtain_ward" => "cubicle", _ => "cubicle_short" }, look, r.WorldPosition / U, r.WorldRotation.Yaw(), (tied ? 2.08f : 2.04f) * s.x, (tied ? 2.42f : 1.62f) * s.z) ); marks.Add( r.GameObject );
}
// guest rooms: every pole is a flat box of six faces at 52.98 .. 53.02, the sheets hang from 50.30 to 52.98
int sheets = 0; const float FLOOR = 50.202f, POLE = 52.982f; string Mat( MeshComponent mc, HalfEdgeMesh.FaceHandle f ) => mc.Mesh.GetFaceMaterial( f )?.ResourceName ?? "";
foreach ( var mc in scene.GetAllComponents<MeshComponent>().Where( m => m.GameObject.Root.Name == "Downtown Hotel and Square" && m.GameObject.Parent?.Name == "Guest floor" && m.GameObject.Name is "burg" or "gold" ).Where( m => m.GameObject.Root.Name == "Downtown Hotel and Square" ).ToArray() )
{
	var old = new List<HalfEdgeMesh.FaceHandle>(); var poles = new List<BBox>();
	foreach ( var f in mc.Mesh.FaceHandles )
	{
		var p = mc.Mesh.GetFaceVertexPositions( f, mc.WorldTransform ).Select( v => v / U ).ToArray(); float lo = p.Min( v => v.z ), hi = p.Max( v => v.z );
		if ( Mat( mc, f ) == "foam_a" && MathF.Abs( lo - FLOOR - .1f ) < .02f && MathF.Abs( hi - POLE ) < .02f ) old.Add( f );
		else if ( mc.GameObject.Name == "gold" && lo > POLE - .01f && hi < POLE + .05f ) { old.Add( f ); var b = BBox.FromPoints( p ); int i = poles.FindIndex( q => q.Grow( .05f ).Overlaps( b ) ); if ( i < 0 ) poles.Add( b ); else poles[i] = poles[i].AddBBox( b ); }
	}
	foreach ( var b in poles )
	{
		var c = b.Center; bool alongX = b.Size.x > b.Size.y; var n = alongX ? new Vector3( 0, 1, 0 ) : new Vector3( 1, 0, 0 ); float Wall( Vector3 d ) { var t = scene.Trace.Ray( (c + Vector3.Down * .4f + d * .12f + (alongX ? Vector3.Forward : Vector3.Left) * (MathF.Max( b.Size.x, b.Size.y ) / 2 - .02f)) * U, (c + Vector3.Down * .4f + d * .9f + (alongX ? Vector3.Forward : Vector3.Left) * (MathF.Max( b.Size.x, b.Size.y ) / 2 - .02f)) * U ).Run(); return t.Hit ? t.Distance / U : 9; }
		// the pole hangs .05 to .09 in front of its wall: the wall is where the pole is not, so look from .35 on the room side back to it
		Vector3? side = null; foreach ( int s in new[] { -1, 1 } ) { var from = c + n * s * -.35f + Vector3.Down * .4f + (alongX ? Vector3.Forward : Vector3.Left) * (MathF.Max( b.Size.x, b.Size.y ) / 2 - .02f); var t = scene.Trace.Ray( from * U, (from + n * s * .6f) * U ).Run(); if ( t.Hit && !t.StartedSolid && MathF.Abs( t.Distance / U - .42f ) < .05f ) side = n * s; }
		if ( side is not Vector3 w ) { bad.Add( $"no wall behind the pole at {c:0.0}" ); continue; } var at = c + w * .07f; found.Add( ("Downtown Hotel and Square", "long", "wine", at.WithZ( FLOOR + .012f ), MathF.Atan2( w.y, w.x ) * 57.29578f - 90, MathF.Max( b.Size.x, b.Size.y ), POLE - FLOOR) );
	}
	if ( old.Count > 0 && bad.Count == 0 ) { var mesh = mc.Mesh; mesh.RemoveFaces( old ); mc.Mesh = mesh; mc.RebuildMesh(); sheets += old.Count; }
}
if ( bad.Count > 0 ) return "stopped: " + string.Join( "; ", bad );
var again = found.Select( q => q.area ).ToHashSet(); places.RemoveAll( q => again.Contains( q.area ) ); places.AddRange( found ); foreach ( var g in marks ) g.DestroyImmediate();
System.IO.File.WriteAllLines( file, places.Select( q => string.Join( '\t', q.area, q.kind, q.look, F( q.at.x ), F( q.at.y ), F( q.at.z ), F( q.yaw ), F( q.W ), F( q.H ) ) ) );

var root = Root( "Curtains" ); var groups = new Dictionary<string, GameObject>(); var used = new Dictionary<string, int>(); var notes = new List<string>(); float worst = 1; int lifted = 0, forward = 0;
var size = new Dictionary<string, float> { ["s"] = 1.60f, ["m"] = 2.10f, ["l"] = 3.00f, ["x"] = 4.20f }; string[] cloths = { "linen", "white", "sage", "denim", "rust", "sand", "stripe", "navy" };
foreach ( var q in places )
{
	if ( !groups.TryGetValue( q.area, out var home ) ) { groups[q.area] = home = new GameObject( true, q.area ) { Parent = root }; home.Tags.Add( "world" ); home.NetworkMode = NetworkMode.Never; }
	void Hang( string id, string look, Vector3 at, Vector3 scale ) { if ( look == (id.StartsWith( "curtain_cubicle" ) ? "mint" : id.EndsWith( "_rail" ) ? "white" : "linen") ) look = null; /* the first colour of a model is its default */ var g = KitPut( id, at, q.yaw, home, look, 1, null, false ); look ??= "default"; g.WorldScale = scale; used[id + ":" + look] = used.GetValueOrDefault( id + ":" + look ) + 1; foreach ( float s in new[] { scale.x, scale.z } ) worst = MathF.Max( worst, MathF.Max( s, 1 / s ) ); }
	// one flat or one hospital bay keeps one look
	int seed = Math.Abs( ((int)MathF.Floor( q.at.x / 8 ) * 7919 + (int)MathF.Floor( q.at.y / 9 ) * 104729 + (int)MathF.Floor( q.at.z / 3 ) * 1299709) % 9973 );
	if ( q.kind.StartsWith( "cubicle" ) ) { Hang( "curtain_" + q.kind, new[] { "mint", "sky", "sand" }[seed % 3], q.at, 1 ); continue; }
	bool flat = q.area == "Downtown Apartments", rail = flat && seed / 8 % 2 == 0 && q.W < 2.5f; string look = flat ? cloths[seed % 8] : q.look switch { "blue" => "denim", _ => q.look };
	string kind = q.kind; float low = 0; var turn = Rotation.FromYaw( q.yaw ); float part = MathF.Min( .55f, q.W * .3f );
	// furniture may stand against the wall under a window: then the cloth ends above it
	string what = null; float deep = 1; bool Clear( float z0 ) { foreach ( int s in new[] { -1, 1 } ) { float h = q.H - .08f - z0; var b = new BBox( new Vector3( -part / 2, -.046f * deep, -h / 2 ) * U, new Vector3( part / 2, .046f * deep, h / 2 ) * U ); var c = q.at + turn * new Vector3( s * (q.W / 2 - part / 2), -.10f * deep, z0 + h / 2 ); var t = scene.Trace.Box( b, c * U, (c + Vector3.Up * .001f) * U ).Rotated( turn ).IgnoreGameObjectHierarchy( root ).Run(); if ( t.Hit || t.StartedSolid ) { what = $"{t.GameObject?.Root.Name}/{t.GameObject?.Parent?.Name}/{t.GameObject?.Name}"; return false; } } return true; }
	// a window board or a deep skirting: longer brackets carry the cloth in front of it
	while ( !Clear( .06f ) && deep < 2f ) deep += .15f; if ( what is not null && Clear( .06f ) ) { forward++; } else if ( deep > 1 ) deep = 1;
	if ( !Clear( .06f ) ) { var first = what; float z = .1f; while ( z < q.H - 1.05f && !Clear( z ) ) z += .05f; if ( z >= q.H - 1.05f ) notes.Add( $"{q.area} {q.kind} at {q.at:0.0}: {what} stands in the cloth" ); else { low = z + .02f; lifted++; notes.Add( $"{q.area} {q.kind} at {q.at:0.0}: hem {low:0.00} higher because of {first}" ); if ( kind == "long" ) kind = "open"; } }
	float H = q.H - low; bool tall = H > 2.1f; string family = tall ? kind == "drawn" ? "longdrawn" : "long" : kind == "long" ? "open" : kind; var fits = (family is "long" ? new[] { "m", "l", "x" } : family is "longdrawn" ? new[] { "m", "l" } : rail ? new[] { "s", "m" } : new[] { "s", "m", "l" }); var best = fits.OrderBy( k => MathF.Abs( MathF.Log( q.W / size[k] ) ) ).First();
	if ( !tall && look is "wine" or "teal" && !tall ) look = look == "wine" ? "rust" : "sage";
	Hang( $"curtain_{family}_{best}{(rail && !tall ? "_rail" : "")}", look, q.at + Vector3.Up * low, new Vector3( q.W / size[best], deep, H / (tall ? 2.44f : 1.78f) ) );
}
foreach ( var r in root.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelfAndDescendants ).ToArray() ) r.RenderType = ModelRenderer.ShadowRenderType.Off;
return new { hung = places.Count, newMarks = found.Count, sheetsTakenAway = sheets, forward, lifted, mostStretch = worst, byArea = places.GroupBy( q => q.area ).Select( g => $"{g.Key} {g.Count()}" ), used = used.OrderBy( u => u.Key ).Select( u => $"{u.Key} {u.Value}" ), notes, seconds = clock.Elapsed.TotalSeconds };
