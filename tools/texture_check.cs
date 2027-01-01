// Texture faults on every editable mesh. Read-only. Run: python sb.py cs lib.cs texture_check.cs     Writes .build/texture_*.txt
// none   = face without a material, or with an engine default or error material
// scale  = one repeat of the texture is more than 3 times larger or smaller than the usual size of that material in the map
// stretch= the texture is pulled more than 3 times longer one way than the other
// flat   = the texture does not spread over the face at all (streaks)
// grain  = long thin wooden pieces whose texture runs across although the same material runs along on most others
clock.Restart(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var rowsT = new List<(string mat, string who, Vector3 at, float area, float lenU, float lenV, int grain)>(); var none = new Dictionary<string, (int n, float area, Vector3 at)>(); bool cut = false; long all = 0;
foreach ( var m in scene.GetAllComponents<MeshComponent>() )
{
	if ( m.Mesh is null ) continue; cancellationToken.ThrowIfCancellationRequested(); if ( clock.Elapsed.TotalSeconds > 48 ) { cut = true; break; } var root = m.GameObject.Root.Name; var who = root + "/" + (m.GameObject.Parent is GameObject q && q.Name != root ? q.Name + "/" : "") + m.GameObject.Name; var wt = m.WorldTransform;
	foreach ( var f in m.Mesh.FaceHandles )
	{
		var p = m.Mesh.GetFaceVertexPositions( f, wt ).ToArray(); if ( p.Length < 3 ) continue; for ( int i = 0; i < p.Length; i++ ) p[i] /= U; var nn = Vector3.Zero; for ( int i = 1; i + 1 < p.Length; i++ ) nn += Vector3.Cross( p[i] - p[0], p[i + 1] - p[0] ); float area = nn.Length / 2; if ( area < .03f ) continue; all++; var n = nn.Normal; var mid = p.Aggregate( Vector3.Zero, ( a, b ) => a + b ) / p.Length;
		var mat = m.Mesh.GetFaceMaterial( f ); var name = mat?.ResourcePath ?? "none"; if ( mat is null || mat.IsError || name.Contains( "materials/default" ) || name.Contains( "dev/" ) || name.Contains( "error" ) ) { var o = none.GetValueOrDefault( who + " | " + name ); none[who + " | " + name] = (o.n + 1, o.area + area, o.n == 0 ? mid : o.at); continue; }
		var uv = m.Mesh.GetFaceTextureCoords( f ); if ( uv is null || uv.Length < 3 ) continue;
		// the two world directions belonging to u and v, from the corner with the largest triangle
		int k = 0; float best = 0; for ( int i = 0; i < p.Length; i++ ) { float t = Vector3.Cross( p[(i + 1) % p.Length] - p[i], p[(i + p.Length - 1) % p.Length] - p[i] ).Length; if ( t > best ) { best = t; k = i; } }
		var e1 = p[(k + 1) % p.Length] - p[k]; var e2 = p[(k + p.Length - 1) % p.Length] - p[k]; var d1 = uv[(k + 1) % p.Length] - uv[k]; var d2 = uv[(k + p.Length - 1) % p.Length] - uv[k]; float det = d1.x * d2.y - d1.y * d2.x;
		if ( MathF.Abs( det ) < 1e-7f ) { rowsT.Add( (name, who, mid, area, 0, 0, 0) ); continue; }
		var tu = (e1 * d2.y - e2 * d1.y) / det; var tv = (e2 * d1.x - e1 * d2.x) / det;   // metres of wall per whole texture along u and v
		int grain = 0; if ( name.Contains( "wood" ) || name.Contains( "timber" ) || name.Contains( "plank" ) ) { var lng = Vector3.Zero; float len = 0; for ( int i = 0; i < p.Length; i++ ) { var e = p[(i + 1) % p.Length] - p[i]; if ( e.Length > len ) { len = e.Length; lng = e.Normal; } } if ( len * len > area * 6 && len > .5f ) grain = MathF.Abs( Vector3.Dot( tu.Normal, lng ) ) > .8f ? 1 : MathF.Abs( Vector3.Dot( tv.Normal, lng ) ) > .8f ? 2 : 0; }
		rowsT.Add( (name, who, mid, area, tu.Length, tv.Length, grain) );
	}
}
var usual = new Dictionary<string, float>(); var way = new Dictionary<string, int>(); foreach ( var g in rowsT.GroupBy( r => r.mat ) ) { var s = g.Where( r => r.lenU > 0 ).Select( r => (l: MathF.Sqrt( r.lenU * r.lenV ), r.area) ).OrderBy( r => r.l ).ToArray(); if ( s.Length == 0 ) continue; float half = s.Sum( r => r.area ) / 2, run = 0; foreach ( var r in s ) { run += r.area; if ( run >= half ) { usual[g.Key] = r.l; break; } } way[g.Key] = g.Count( r => r.grain == 1 ) >= g.Count( r => r.grain == 2 ) ? 1 : 2; }
string[] Report( string file, IEnumerable<(string mat, string who, Vector3 at, float area, float lenU, float lenV, int grain)> l )
{
	var o = l.GroupBy( r => r.who + " | " + r.mat ).Select( g => (g.Key, n: g.Count(), area: g.Sum( r => r.area ), big: g.OrderByDescending( r => r.area ).First()) ).OrderByDescending( g => g.area ).Select( g => $"{g.Key} | {g.n} faces {g.area:0.0} m2 | {g.big.at.x:0.0},{g.big.at.y:0.0},{g.big.at.z:0.0} | one repeat {g.big.lenU:0.00} x {g.big.lenV:0.00} m, usual {usual.GetValueOrDefault( g.big.mat ):0.00}" ).ToArray(); System.IO.File.WriteAllLines( dir + "texture_" + file + ".txt", o ); return o;
}
System.IO.File.WriteAllLines( dir + "texture_none.txt", none.OrderByDescending( q => q.Value.area ).Select( q => $"{q.Key} | {q.Value.n} faces {q.Value.area:0.0} m2 | {q.Value.at.x:0.0},{q.Value.at.y:0.0},{q.Value.at.z:0.0}" ) );
var flat = Report( "flat", rowsT.Where( r => r.lenU == 0 ) ); var good = rowsT.Where( r => r.lenU > 0 ).ToArray(); var scale = Report( "scale", good.Where( r => { float l = MathF.Sqrt( r.lenU * r.lenV ) / usual[r.mat]; return l > 3 || l < 1 / 3f; } ) ); var stretch = Report( "stretch", good.Where( r => MathF.Max( r.lenU / r.lenV, r.lenV / r.lenU ) > 3 ) ); var grainL = Report( "grain", good.Where( r => r.grain > 0 && r.grain != way[r.mat] ) );
return new { cut, faces = all, none = none.Count, flat = flat.Length, scale = scale.Length, stretch = stretch.Length, grain = grainL.Length, seconds = clock.Elapsed.TotalSeconds };
