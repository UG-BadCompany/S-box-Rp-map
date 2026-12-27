#line 1 "probe3.cs"
const float U = 39.37008f; var scene = Editor.SceneEditorSession.Active.Scene; var rows = new List<string>();
(float, string) Z( float x, float y ) { var t = scene.Trace.Ray( new Vector3( x, y, 90 ) * U, new Vector3( x, y, -30 ) * U ).Run(); return (t.EndPosition.z / U, t.GameObject?.Name ?? "-"); }
for ( float y = -846; y >= -952; y -= y > -890 ? 4 : 8 ) { string r = $"y {y}: "; foreach ( float x in new[] { -205f, -195f, -187f, -180f, -170f, -155f, -140f, -125f, -115f, -90f, -62f, -30f, 0f, 15f, 30f, 45f, 56f, 62f, 66f, 70f } ) { var (z, n) = Z( x, y ); r += $"{z:0.00}{(n == "Ironvale Terrain" ? "" : n.StartsWith( "strand" ) ? "s" : n.StartsWith( "row" ) ? "r" : n.StartsWith( "coast" ) ? "c" : "*")} "; } rows.Add( r ); }
var bb = new BBox( new Vector3( -212, -1000, 0 ) * U, new Vector3( 75, -845, 60 ) * U );
var near = scene.GetAllObjects( true ).Where( g => bb.Contains( g.WorldPosition ) ).GroupBy( g => { var p = g; while ( p.Parent != null && p.Parent != scene ) p = p.Parent; return p.Name; } ).Select( g => g.Key + " " + g.Count() + " e.g. " + string.Join( ",", g.Select( q => q.Name ).Distinct().Take( 5 ) ) ).ToArray();
var cross = new List<string>(); foreach ( float y in new[] { -872f, -874f, -875f, -876.2f, -877f, -880f, -883f, -883.8f, -885f, -886f, -888f } ) { var (z, n) = Z( -100, y ); var (z2, n2) = Z( -62, y ); var (z3, n3) = Z( -30, y ); cross.Add( $"{y}: {z:0.000} {n} | {z2:0.000} {n2} | {z3:0.000} {n3}" ); }
return new { rows, near, cross, roots = scene.Children.Select( g => g.Name ).ToArray(), playing = Game.IsPlaying };
