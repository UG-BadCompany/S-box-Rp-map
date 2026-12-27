#line 1 "probe2.cs"
const float U = 39.37008f; var scene = Editor.SceneEditorSession.Active.Scene; var rows = new List<string>();
for ( float y = -980; y >= -1030; y -= 5 ) { string r = $"y {y}: "; for ( float x = 30; x <= 100; x += 5 ) { var t = scene.Trace.Ray( new Vector3( x, y, 200 ) * U, new Vector3( x, y, -30 ) * U ).Run(); r += $"{t.EndPosition.z / U:0.0}{(t.GameObject?.Name == "Ironvale Terrain" ? "" : "[" + t.GameObject?.Name + "]")} "; } rows.Add( r ); }
var ends = new List<string>(); foreach ( float y in new[]{ -900f,-903f,-905f,-906f,-907f,-909f } ) foreach ( float x in new[]{ -69f,-67f,-65f,-62f,-60f } ) { var t = scene.Trace.Ray( new Vector3( x, y, 60 ) * U, new Vector3( x, y, 0 ) * U ).Run(); ends.Add( $"{x},{y}:{t.EndPosition.z / U:0.000} {t.GameObject?.Name}" ); }
var bb = new BBox( new Vector3( 30, -1030, 0 ) * U, new Vector3( 100, -960, 60 ) * U );
var near = scene.GetAllObjects( true ).Where( g => bb.Contains( g.WorldPosition ) ).GroupBy( g => { var p = g; while ( p.Parent != null && p.Parent != scene ) p = p.Parent; return p.Name + "/" + g.Name; } ).Select( g => g.Key + " " + g.Count() ).ToArray();
return new { rows, ends, near };
