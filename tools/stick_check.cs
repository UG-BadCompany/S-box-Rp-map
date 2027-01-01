// Long thin pieces (beams, posts, pipes, steps, rails) whose end comes out on the far side of a wall, roof or floor by 3 to 40 cm. Read-only.
// Run: python sb.py cs lib.cs stick_check.cs     Writes .build/stick.txt, grouped by piece and by what it goes through; go on by itself from .build/stick_at.txt until "done".
// Many hits are carpentry as it should be (rafter tails, posts through a deck): look at a picture of each group before calling it a fault.
clock.Restart(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var list = scene.GetAllComponents<MeshComponent>().Where( m => m.Mesh is not null && m.GameObject.Root.Name is not ("Road Network" or "Tunnels" or "Caves" or "Palms") ).ToArray(); var terrain = scene.Children.First( g => g.Name == "Ironvale Terrain" );
int at = System.IO.File.Exists( dir + "stick_at.txt" ) ? int.Parse( System.IO.File.ReadAllText( dir + "stick_at.txt" ) ) : 0; if ( at == 0 ) System.IO.File.WriteAllText( dir + "stick.txt", "" ); var hits = new Dictionary<string, (int n, float worst, Vector3 at)>(); int members = 0;
string Who( GameObject g ) => g.Root.Name + "/" + (g.Parent is GameObject q && q != g.Root ? q.Name + "/" : "") + g.Name;
for ( ; at < list.Length && clock.Elapsed.TotalSeconds < 30; at++ )
{
	var m = list[at]; var wt = m.WorldTransform; cancellationToken.ThrowIfCancellationRequested();
	foreach ( var f in m.Mesh.FaceHandles )
	{
		var p = m.Mesh.GetFaceVertexPositions( f, wt ).ToArray(); if ( p.Length != 4 ) continue; float l0 = (p[1] - p[0]).Length, l1 = (p[2] - p[1]).Length; float lng = MathF.Max( l0, l1 ) / U, wid = MathF.Min( l0, l1 ) / U; if ( lng < .6f || wid > .35f || lng < wid * 5 || wid < .02f ) continue; members++;
		var a = l0 > l1 ? (p[0] + p[3]) / 2 : (p[0] + p[1]) / 2; var b = l0 > l1 ? (p[1] + p[2]) / 2 : (p[2] + p[3]) / 2; var n = Vector3.Cross( p[1] - p[0], p[2] - p[0] ).Normal * .3f; a += n; b += n;
		foreach ( var (s, e) in new[] { (a, b), (b, a) } )
		{
			// from the end inwards: free air for 3 to 40 cm, then the back of something, and from inside the same thing is met as well
			var d = (s - e).Normal; var back = scene.Trace.Ray( s, s - d * .45f * U ).IgnoreGameObject( m.GameObject ).Run(); if ( !back.Hit || back.StartedSolid || back.Distance < .03f * U || back.GameObject == terrain || back.Component is not MeshComponent || MathF.Abs( Vector3.Dot( back.Normal, d ) ) < .5f ) continue;
			var fore = scene.Trace.Ray( e, s ).IgnoreGameObject( m.GameObject ).Run(); if ( !fore.Hit || fore.StartedSolid || fore.Component is not MeshComponent ) continue;
			var tip = scene.Trace.Ray( s, s + d * .15f * U ).IgnoreGameObject( m.GameObject ).Run(); if ( tip.Hit ) continue;   // the end stops against something: not sticking out
			var key = Who( m.GameObject ) + "  through  " + Who( back.GameObject ); var o = hits.GetValueOrDefault( key ); float w = back.Distance / U; hits[key] = (o.n + 1, MathF.Max( o.worst, w ), w > o.worst ? s / U : o.at);
		}
	}
}
System.IO.File.AppendAllLines( dir + "stick.txt", hits.OrderByDescending( h => h.Value.n ).Select( h => $"{h.Value.n} | {h.Value.worst * 100:0} cm | {h.Value.at.x:0.0},{h.Value.at.y:0.0},{h.Value.at.z:0.0} | {h.Key}" ) );
bool done = at >= list.Length; System.IO.File.WriteAllText( dir + "stick_at.txt", done ? "0" : at.ToString() ); return new { done, at, of = list.Length, members, groups = hits.Count, seconds = clock.Elapsed.TotalSeconds };
