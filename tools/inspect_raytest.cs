// Read-only: how fast are rays against render meshes, and do they hit meshes without collision? Inspector agent.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>();
var none = s.GetAllComponents<MeshComponent>().Where( m => m.Collision == MeshComponent.CollisionType.None && m.Model is not null ).Take( 400 ).ToArray(); int hitR = 0, hitP = 0, tried = 0; var clock = System.Diagnostics.Stopwatch.StartNew(); double tr = 0, tp = 0;
foreach ( var m in none )
{
	var v = m.Model.GetVertices(); var ix = m.Model.GetIndices(); if ( ix.Length < 3 ) continue; var x = m.WorldTransform; var a = x.PointToWorld( v[(int)ix[0]].Position ); var b = x.PointToWorld( v[(int)ix[1]].Position ); var c = x.PointToWorld( v[(int)ix[2]].Position );
	var n = Vector3.Cross( b - a, c - a ).Normal; var mid = (a + b + c) / 3; tried++;
	double t0 = clock.Elapsed.TotalMilliseconds; var h = s.Trace.Ray( mid + n * 1, mid - n * 1 ).UseRenderMeshes( true ).Run(); double t1 = clock.Elapsed.TotalMilliseconds; var h2 = s.Trace.Ray( mid + n * 1, mid - n * 1 ).UseRenderMeshes( true, true ).Run(); var h3 = s.Trace.Ray( mid + n * 1, mid - n * 1 ).Run(); double t2 = clock.Elapsed.TotalMilliseconds;
	if ( h.Component == m ) hitR++; if ( h2.Component == m ) hitP++; tr += t1 - t0; tp += t2 - t1; if ( rows.Count < 6 ) rows.Add( $"{m.GameObject.Root.Name}/{m.GameObject.Name}: render {h.Hit} {h.GameObject?.Name} {h.Component?.GetType().Name} normal {h.Normal}, back {h2.Component?.GetType().Name}, phys {h3.GameObject?.Name}" );
}
return new { tried, hitR, hitP, msRender = tr / tried, msOther = tp / tried, rows };
