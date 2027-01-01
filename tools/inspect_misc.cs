// Read-only, whole map: door swings that hit something, doors standing in a wall, lamps inside solid things, texts that are covered, hang in the air or run past
// their board, plants and trees where they should not be, invisible collision. Writes .build/inspect_misc.txt. Parts from .build/inspect_parts.txt (door lamp text plant invis, skipN to go on after N).
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); string dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var parts = System.IO.File.ReadAllText( dir + "inspect_parts.txt" ).Split( ' ', '\r', '\n' ).ToHashSet(); var outp = new List<string>(); int skip = parts.FirstOrDefault( p => p.StartsWith( "skip" ) ) is string sk ? int.Parse( sk.Substring( 4 ) ) : 0, at0 = 0; var counts = new Dictionary<string, int>(); bool late = false;
string N( GameObject g ) => g is null ? "nothing" : $"{g.Root.Name}/{g.Parent?.Name}/{g.Name}"; string V( Vector3 v ) => $"{v.x / U:0.00},{v.y / U:0.00},{v.z / U:0.00}"; void Say( string kind, GameObject g, Vector3 at, string more ) { counts[kind] = counts.GetValueOrDefault( kind ) + 1; outp.Add( $"{kind}\t{g?.Root.Name}\t{N( g )}\t{V( at )}\t{more}" ); }
bool Tick() { cancellationToken.ThrowIfCancellationRequested(); if ( clock.Elapsed.TotalSeconds > 50 ) late = true; return late; }
if ( parts.Contains( "door" ) )
{
	var angle = (System.Reflection.PropertyInfo)null;
	foreach ( var g in s.GetAllObjects( true ) )
	{
		var d = g.Components.GetAll( FindMode.EverythingInSelf ).FirstOrDefault( c => c.GetType().Name == "Door" ); if ( d is null ) continue; if ( Tick() ) break; angle ??= d.GetType().GetProperty( "TargetAngle" ); float target = (float)angle.GetValue( d );
		var r = g.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelfAndDescendants ).FirstOrDefault(); BBox lb; if ( r?.Model is not null ) lb = r.Model.Bounds.Transform( g.WorldTransform.ToLocal( r.WorldTransform ) ); else { var m = g.Components.GetAll<MeshComponent>( FindMode.EverythingInSelfAndDescendants ).FirstOrDefault( q => q.Model is not null ); if ( m is null ) continue; lb = m.Model.Bounds.Transform( g.WorldTransform.ToLocal( m.WorldTransform ) ); }
		if ( lb.Size.z < 60 || lb.Size.z > 140 ) continue; bool alongX = lb.Size.x > lb.Size.y; float a = alongX ? lb.Mins.x : lb.Mins.y, b = alongX ? lb.Maxs.x : lb.Maxs.y; float free = MathF.Abs( a ) > MathF.Abs( b ) ? a : b; float len = MathF.Abs( free ); if ( len < 20 || len > 80 ) continue; float mid = alongX ? lb.Center.y : lb.Center.x;
		string first = null; float firstAng = 0; var axes = g.Components.Get<Collider>();
		for ( int k = 0; k <= 12; k++ )
		{
			float t = k / 12f; var rot = g.WorldRotation * Rotation.FromYaw( target * t ); var o = g.WorldPosition; Vector3 L( float along, float z ) => o + rot * (alongX ? new Vector3( along, mid, z ) : new Vector3( mid, along, z )) * g.WorldScale.x; string hit = null;
			foreach ( float z in new[] { 5f, 20, 38, 60, 76 } )
			{
				float sg = MathF.Sign( free ); var h = s.Trace.Ray( L( sg * 7, lb.Mins.z + z ), L( sg * (len - 2.5f), lb.Mins.z + z ) ).IgnoreGameObjectHierarchy( g ).Run(); if ( !h.Hit || h.GameObject is null ) continue; if ( h.GameObject.Components.GetAll().Any( c => c.GetType().Name == "Door" ) && k > 0 && k < 12 ) continue;
				hit = $"{N( h.GameObject )} at {V( h.HitPosition )} height {z * 2.54f:0} cm"; break;
			}
			if ( hit is not null ) { if ( k == 0 ) { Say( "DOOR stands in something", g, g.WorldPosition, hit ); first = null; break; } first = hit; firstAng = target * t; break; }
		}
		if ( first is not null ) Say( MathF.Abs( firstAng ) >= MathF.Abs( target ) * .95f ? "DOOR end position touches" : "DOOR swing blocked", g, g.WorldPosition, $"at {firstAng:0} of {target:0} deg by {first}" );
	}
}
if ( parts.Contains( "lamp" ) )
{
	var ball = new List<Vector3>(); for ( int i = 0; i < 40; i++ ) { float z = 1 - 2 * (i + .5f) / 40, q = MathF.Sqrt( 1 - z * z ), f = i * 2.399963f; ball.Add( new Vector3( q * MathF.Cos( f ), q * MathF.Sin( f ), z ) ); }
	foreach ( var l in s.GetAllComponents<PointLight>().Skip( skip ) )
	{
		if ( Tick() ) break; at0++; var p = l.WorldPosition; int close = 0, far = 0; var by = new Dictionary<string, int>(); foreach ( var d in ball ) { var h = s.Trace.Ray( p, p + d * 400 ).UseRenderMeshes( true, true ).Run(); if ( h.Hit && h.Distance < 5 ) { close++; string k = N( h.GameObject ); by[k] = by.GetValueOrDefault( k ) + 1; } else if ( !h.Hit || h.Distance > 40 ) far++; }
		if ( close >= 34 ) Say( "LAMP enclosed", l.GameObject, p, $"{close} of 40 rays stop within 13 cm: {string.Join( ", ", by.OrderByDescending( q => q.Value ).Take( 2 ).Select( q => q.Key + " " + q.Value ) )}" );
	}
}
if ( parts.Contains( "text" ) )
{
	foreach ( var t in s.GetAllComponents<TextRenderer>().Skip( skip ) )
	{
		if ( Tick() ) break; at0++; var g = t.GameObject; string str = t.TextScope.Text ?? ""; if ( str.Trim().Length == 0 ) { Say( "TEXT empty", g, g.WorldPosition, "" ); continue; }
		var size = t.TextScope.Measure() * t.Scale * g.WorldScale.x; var rot = g.WorldRotation; var front = rot.Backward; var side = rot.Left; var up = rot.Up; var p = g.WorldPosition; float w = size.x, h0 = size.y * .7f; float shift = t.HorizontalAlignment == TextRenderer.HAlignment.Left ? .5f : t.HorizontalAlignment == TextRenderer.HAlignment.Right ? -.5f : 0;
		int none = 0, cover = 0, n = 0; float gap = 0; string cov = "", back = ""; var res = new Dictionary<int, bool>();
		for ( int i = -3; i <= 3; i++ ) for ( int j = -1; j <= 1; j++ )
		{
			var q = p + side * (w * (i / 6f * .98f)) + side * (-shift * w) + up * (h0 * j * .42f); n++; var f = s.Trace.Ray( q + front * 12, q + front * .05f ).IgnoreGameObjectHierarchy( g ).UseRenderMeshes( true ).Run(); if ( f.Hit ) { cover++; cov = N( f.GameObject ); }
			var b = s.Trace.Ray( q + front * .2f, q - front * 5f ).IgnoreGameObjectHierarchy( g ).UseRenderMeshes( true ).Run(); if ( !b.Hit ) none++; else { gap = MathF.Max( gap, b.Distance - .2f ); back = N( b.GameObject ); }
		}
		string more = $"'{str.Replace( "\n", " / " )}' {w / U:0.00} x {size.y / U:0.00} m, yaw {rot.Yaw():0}"; if ( cover >= n / 3 ) Say( "TEXT covered", g, p, $"{more}, {cover} of {n} points behind {cov}" ); else if ( none == n ) Say( "TEXT in the air", g, p, more + ", nothing within 13 cm behind" ); else if ( none >= 3 ) Say( "TEXT past its board", g, p, $"{more}, {none} of {n} points without a board ({back})" ); else if ( gap > 1.6f ) Say( "TEXT far off its board", g, p, $"{more}, {gap * 2.54f:0.0} cm off {back}" );
	}
}
if ( parts.Contains( "plant" ) )
{
	var terrain = s.GetAllComponents<Terrain>().First().GameObject; var clutter = s.GetSystem<Sandbox.Clutter.ClutterGridSystem>().Storage; int done = 0;
	foreach ( string path in clutter.ModelPaths )
	{
		var m = Model.Load( path ); string name = System.IO.Path.GetFileNameWithoutExtension( path ); bool tree = m.Bounds.Size.z > 110; foreach ( var i in clutter.GetInstances( path ) )
		{
			if ( (++done & 1023) == 0 && Tick() ) break; var p = i.Position; float hgt = m.Bounds.Size.z * i.Scale; var d = s.Trace.Ray( p + Vector3.Up * 30, p - Vector3.Up * 60 ).Run();
			if ( !d.Hit ) { var d2 = s.Trace.Ray( p + Vector3.Up * 400, p - Vector3.Up * 400 ).Run(); Say( "PLANT off the ground", null, p, $"{name}: {(d2.Hit ? $"ground {(p.z - d2.EndPosition.z) / U:0.00} m below, {N( d2.GameObject )}" : "no ground")}" ); continue; }
			if ( d.EndPosition.z < p.z - 5 ) Say( "PLANT floats", null, p, $"{name}: {(p.z - d.EndPosition.z) / U:0.00} m above {N( d.GameObject )}" ); if ( d.GameObject != terrain && d.Component is MeshComponent ) Say( "PLANT on built ground", null, p, $"{name} on {N( d.GameObject )}" );
			if ( !tree ) continue; var u = s.Trace.Ray( p + Vector3.Up * 20, p + Vector3.Up * hgt * .8f ).Run(); if ( u.Hit && u.Component is MeshComponent or Terrain ) Say( "TREE through a roof", null, p, $"{name}: {N( u.GameObject )} {(u.EndPosition.z - p.z) / U:0.0} m up" );
			foreach ( var e in new[] { Vector3.Left, Vector3.Right, Vector3.Forward, Vector3.Backward } ) { var h = s.Trace.Ray( p + Vector3.Up * 60, p + Vector3.Up * 60 + e * 28 ).Run(); if ( h.Hit && h.Component is MeshComponent && MathF.Abs( h.Normal.z ) < .3f ) { Say( "TREE against a wall", null, p, $"{name}: {h.Distance / U:0.00} m from {N( h.GameObject )}" ); break; } }
		}
		if ( late ) break;
	}
	outp.Add( $"plants checked {done} of {clutter.TotalCount}" );
}
if ( parts.Contains( "invis" ) )
{
	foreach ( var c in s.GetAllComponents<BoxCollider>() )
	{	// does anything visible stand inside the box?
		if ( Tick() ) break; if ( c.IsTrigger ) { counts["trigger box"] = counts.GetValueOrDefault( "trigger box" ) + 1; continue; } var x = c.WorldTransform; int hit = 0, n = 0; var hs = c.Scale / 2; for ( int a = 0; a < 3; a++ ) for ( int i = -2; i <= 2; i++ ) for ( int j = -2; j <= 2; j++ ) { n++; Vector3 P( float t ) => a == 0 ? new Vector3( hs.x * t, hs.y * i * .4f, hs.z * j * .4f ) : a == 1 ? new Vector3( hs.x * i * .4f, hs.y * t, hs.z * j * .4f ) : new Vector3( hs.x * i * .4f, hs.y * j * .4f, hs.z * t ); if ( s.Trace.Ray( x.PointToWorld( c.Center + P( -1.02f ) ), x.PointToWorld( c.Center + P( 1.02f ) ) ).UseRenderMeshes( true ).UsePhysicsWorld( false ).Run().Hit ) hit++; }
		if ( hit < n / 8 ) Say( "INVISIBLE box", c.GameObject, x.PointToWorld( c.Center ), $"size {c.Scale.x / U:0.00} x {c.Scale.y / U:0.00} x {c.Scale.z / U:0.00} m, {hit} of {n} rays meet something visible" );
	}
}
System.IO.File.WriteAllLines( dir + $"inspect_misc_{string.Join( "_", parts.Where( p => p.Length > 0 ).OrderBy( p => p ) )}.txt", outp ); return new { counts, late, next = skip + at0, seconds = clock.Elapsed.TotalSeconds };
