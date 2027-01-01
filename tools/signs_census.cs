// Census of every live text for signs_make.py: wording, place, and all surfaces close to it in the text's own frame (u = reading direction, v = up, d = depth behind the text).
// Reads only. Run: python sb.py cs signs_census.cs (repeat while "partial"); .build/signs/census_part.txt holds the next number.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" || Game.IsPlaying ) throw new Exception( "open the master scene, not playing" );
using var scope = s.Push(); var clock = System.Diagnostics.Stopwatch.StartNew(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/signs" ); System.IO.Directory.CreateDirectory( dir );
// Texts already turned into signs are switched off and carry the tag "signed"; they are read again, so that a second run starts from the same state.
var all = s.GetAllObjects( false ).SelectMany( g => g.Components.GetAll<TextRenderer>( FindMode.EverythingInSelf ) ).Where( t => (t.Enabled || t.GameObject.Tags.Has( "signed" )) && !string.IsNullOrWhiteSpace( t.Text ) && t.WorldScale.x > 0 )
	.OrderBy( t => (int)MathF.Floor( t.WorldPosition.x / 1600 ) ).ThenBy( t => (int)MathF.Floor( t.WorldPosition.y / 1600 ) ).ThenBy( t => t.GameObject.Id ).ToArray();
var part = System.IO.Path.Combine( dir, "census_part.txt" ); int from = System.IO.File.Exists( part ) ? int.Parse( System.IO.File.ReadAllText( part ) ) : 0; var outFile = System.IO.Path.Combine( dir, "census.jsonl" ); if ( from == 0 ) System.IO.File.WriteAllText( outFile, "" );
bool Own( GameObject g ) { for ( var o = g; o is not null && o is not Scene; o = o.Parent ) if ( o.Name == "Signs" && o.Parent == s || o.Tags.Has( "sign_made" ) ) return true; return false; }
float R( float v ) => MathF.Round( v, 2 ); float[] N( Vector3 v ) => new[] { v.x, v.y, v.z };
var things = new List<(BBox b, Component c)>(); foreach ( var m in s.GetAllComponents<MeshComponent>() ) if ( m.Mesh is not null && m.Model is not null && !Own( m.GameObject ) ) things.Add( (m.Model.Bounds.Transform( m.WorldTransform ), m) );
foreach ( var m in s.GetAllComponents<ModelRenderer>() ) if ( m.Model is not null && !Own( m.GameObject ) && m.Model.Bounds.Size.Length < 4000 ) things.Add( (m.Model.Bounds.Transform( m.WorldTransform ), m) );
var grid = new Dictionary<(int, int), List<int>>(); for ( int n = 0; n < things.Count; n++ ) { var b = things[n].b; for ( int x = (int)MathF.Floor( b.Mins.x / 800 ); x <= b.Maxs.x / 800; x++ ) for ( int y = (int)MathF.Floor( b.Mins.y / 800 ); y <= b.Maxs.y / 800; y++ ) { if ( !grid.TryGetValue( (x, y), out var l ) ) grid[(x, y)] = l = new(); l.Add( n ); } }
var cache = new Dictionary<int, List<(BBox b, Vector3[] p, string m)>>();
List<(BBox b, Vector3[] p, string m)> Polys( int n )
{
	if ( cache.TryGetValue( n, out var got ) ) return got; var l = new List<(BBox, Vector3[], string)>(); var c = things[n].c;
	if ( c is MeshComponent mc ) { foreach ( var f in mc.Mesh.FaceHandles ) { var p = mc.Mesh.GetFaceVertexPositions( f, mc.WorldTransform ).ToArray(); if ( p.Length > 2 ) l.Add( (BBox.FromPoints( p ), p, mc.Mesh.GetFaceMaterial( f )?.ResourcePath) ); } }
	else if ( c is ModelRenderer mr ) { var tx = mr.WorldTransform; var v = mr.Model.GetVertices(); var q = mr.Model.GetIndices(); if ( q.Length < 90000 ) for ( int k = 0; k + 2 < q.Length; k += 3 ) { var p = new[] { tx.PointToWorld( v[(int)q[k]].Position ), tx.PointToWorld( v[(int)q[k + 1]].Position ), tx.PointToWorld( v[(int)q[k + 2]].Position ) }; l.Add( (BBox.FromPoints( p ), p, "model") ); } }
	return cache[n] = l;
}
var lines = new List<string>(); int i = from;
for ( ; i < all.Length && clock.Elapsed.TotalSeconds < 20; i++ )
{
	cancellationToken.ThrowIfCancellationRequested(); var t = all[i]; var g = t.GameObject; var sc = t.TextScope; var tx = t.WorldTransform; float k = t.Scale * t.FontSize * t.WorldScale.x;
	sc.FontSize = 64; sc.TextColor = Color.White; var box = sc.Measure(); float w = box.x * k / 64, h = box.y * k / 64;
	var right = tx.Rotation.Right; var up = tx.Rotation.Up; var front = tx.Rotation.Backward; var at = t.WorldPosition; float W = w * .75f + 24, H = h * .9f + 24;
	var corner = new List<Vector3>(); foreach ( var a in new[] { -W, W } ) foreach ( var b in new[] { -H, H } ) foreach ( var d in new[] { -14f, 14f } ) corner.Add( at + right * a + up * b - front * d ); var reach = BBox.FromPoints( corner );
	var near = new HashSet<int>(); for ( int x = (int)MathF.Floor( reach.Mins.x / 800 ); x <= reach.Maxs.x / 800; x++ ) for ( int y = (int)MathF.Floor( reach.Mins.y / 800 ); y <= reach.Maxs.y / 800; y++ ) if ( grid.TryGetValue( (x, y), out var l ) ) foreach ( int n in l ) if ( things[n].b.Overlaps( reach ) ) near.Add( n );
	var from_ = new List<object>(); var polys = new List<object>();
	foreach ( int n in near.OrderBy( q => q ) )
	{
		var hits = new Dictionary<string, List<float[]>>();
		foreach ( var (b, p, m) in Polys( n ) )
		{
			if ( !b.Overlaps( reach ) ) continue; var q = p.Select( v => { var o = v - at; return new Vector3( Vector3.Dot( o, right ), Vector3.Dot( o, up ), -Vector3.Dot( o, front ) ); } ).ToArray();
			if ( q.All( v => v.x < -W ) || q.All( v => v.x > W ) || q.All( v => v.y < -H ) || q.All( v => v.y > H ) || q.All( v => v.z < -14 ) || q.All( v => v.z > 14 ) ) continue;
			if ( !hits.TryGetValue( m ?? "", out var l ) ) hits[m ?? ""] = l = new(); l.Add( q.SelectMany( v => new[] { R( v.x ), R( v.y ), R( v.z ) } ).ToArray() );
		}
		var c = things[n].c; if ( hits.Count > 0 ) polys.Add( new { name = c.GameObject.Name, model = (c as ModelRenderer)?.Model?.Name, tint = c is MeshComponent mc ? N( new Vector3( mc.Color.r, mc.Color.g, mc.Color.b ) ) : null, mats = hits } );
	}
	var rr = s.Trace.Ray( at + front * 1f, at + front * 400 ).IgnoreGameObjectHierarchy( g ).Run(); float room = rr.Hit ? R( rr.Distance ) : 400;
	var roof = s.Trace.Ray( at + front * 24, at + front * 24 + Vector3.Up * 4000 ).Run(); float cover = roof.Hit ? R( roof.Distance ) : 9999; string door = null; for ( var o = g; o is not null && o is not Scene; o = o.Parent ) if ( o.Components.GetAll( FindMode.EverythingInSelf ).Any( c => c.GetType().Name.Contains( "Door" ) ) ) { door = o.Id.ToString(); break; }
	var path = new List<string>(); for ( var o = g; o is not null && o is not Scene; o = o.Parent ) path.Insert( 0, o.Name ); var col = t.Color;
	lines.Add( System.Text.Json.JsonSerializer.Serialize( new { id = g.Id, text = t.Text, root = g.Root.Name, path = string.Join( "/", path ), at = N( at ), right = N( right ), up = N( up ), front = N( front ), w, h, font = t.TextScope.FontName, weight = t.TextScope.FontWeight, size = k, color = new[] { col.r, col.g, col.b }, gw = W, gh = H, polys, room, cover, door, on = g.Active, signed = g.Tags.Has( "signed" ), hal = t.HorizontalAlignment.ToString(), val = t.VerticalAlignment.ToString(), bb = t.Billboard.ToString() } ) );
}
System.IO.File.AppendAllLines( outFile, lines ); if ( i < all.Length ) System.IO.File.WriteAllText( part, i.ToString() ); else System.IO.File.Delete( part );
return new { partial = i < all.Length, done = i, of = all.Length, things = things.Count, seconds = clock.Elapsed.TotalSeconds };
