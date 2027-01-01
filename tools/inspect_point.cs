// Read-only: what fills a player hull at given points? Inspector agent.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>();
foreach ( var (n, x, y, z) in new[] { ("fire wash", -446.5f, -56f, 47.35f), ("fire hall", -446.5f, -53.6f, 47.35f), ("12 market a", -502.6f, -307f, 50.85f), ("12 market b", -502.6f, -305f, 50.85f), ("no4 a", -20.9f, 866f, 98.05f), ("no4 b", -20.9f, 868.2f, 98.05f), ("no4 c", -19.9f, 867.1f, 98.05f), ("no4 d", -22f, 867.1f, 98.05f), ("farm wc", 58.8f, 744.2f, 97.75f), ("container", 545.5f, -209f, 37.8f) } )
{
	var p = new Vector3( x, y, z ) * U; var got = new List<string>(); foreach ( float w in new[] { 4f, 12f, 15.9f } ) { var h = s.Trace.Box( new BBox( new Vector3( -w, -w, 1 ), new Vector3( w, w, 72 ) ), p, p + Vector3.Up * .1f ).Run(); got.Add( $"w{w}: {(h.Hit ? h.GameObject?.Root.Name + "/" + h.GameObject?.Parent?.Name + "/" + h.GameObject?.Name + " " + h.StartedSolid : "free")}" ); }
	var side = new List<string>(); foreach ( var (k, d) in new[] { ("+x", new Vector3( 1, 0, 0 )), ("-x", new Vector3( -1, 0, 0 )), ("+y", new Vector3( 0, 1, 0 )), ("-y", new Vector3( 0, -1, 0 )), ("down", Vector3.Down) } ) { var h = s.Trace.Ray( p + Vector3.Up * 40, p + Vector3.Up * 40 + d * 200 ).Run(); side.Add( $"{k} {h.Distance / U:0.00} {h.GameObject?.Name}" ); }
	rows.Add( n + ": " + string.Join( "; ", got ) + " | " + string.Join( ", ", side ) );
}
return rows;
