#line 1 "probe1.cs"
const float U = 39.37008f; var scene = Editor.SceneEditorSession.Active.Scene; var rows = new List<string>();
foreach ( float x in new[]{ -130f,-90f,-70f,-52f,-20f } ) { string r = $"x {x}: "; foreach ( float y in new[]{ -905f,-945f,-975f,-1000f,-1030f,-1060f,-1090f,-1110f } ) { var t = scene.Trace.Ray( new Vector3( x, y, 300 ) * U, new Vector3( x, y, -30 ) * U ).Run(); r += $"{y}:{t.EndPosition.z / U:0.0}({t.GameObject?.Name}) "; } rows.Add( r ); }
var bb = new BBox( new Vector3( -150, -1000, 0 ) * U, new Vector3( 10, -865, 60 ) * U );
var near = scene.GetAllObjects( true ).Where( g => bb.Contains( g.WorldPosition ) ).GroupBy( g => { var p = g; while ( p.Parent != null && p.Parent != scene ) p = p.Parent; return p.Name; } ).Select( g => g.Key + " " + g.Count() ).ToArray();
return new { rows, near, roots = scene.Children.Select( g => g.Name ).ToArray(), playing = Game.IsPlaying };
