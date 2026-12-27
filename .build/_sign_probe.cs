#line 1 "sign_probe.cs"
// Play scene, unsaved: live text (above) and a printed quad facing -X (below), with the same transform.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_play.scene" ) throw new Exception( "play scene" ); using var scope = s.Push();
foreach ( var g in s.Children.Where( g => g.Name == "PROBE" ).ToArray() ) g.DestroyImmediate(); var o = new Vector3( -13000, -13000, 1800 );
var a = new GameObject( true, "PROBE" ); a.WorldPosition = o + Vector3.Up * 40; var t = a.Components.Create<TextRenderer>(); t.Text = "LIVE TEXT"; t.FontSize = 64; t.Scale = .5f; t.Color = Color.Red;
var b = new GameObject( true, "PROBE" ); b.WorldPosition = o; var mesh = new PolygonMesh(); float w = 60, h = 15;
// Sheet 0, "PUMP CHAMBER 1": pixels x 195..875, y 1680..1750
var f = mesh.AddFace( mesh.AddVertices( new[] { new Vector3( -.05f, w, -h ), new Vector3( -.05f, -w, -h ), new Vector3( -.05f, -w, h ), new Vector3( -.05f, w, h ) } ) );
mesh.SetFaceMaterial( f, Material.Load( "materials/ironvale_signs/signs_0.vmat" ) ); float u0 = 190 / 2048f, u1 = 880 / 2048f, v0 = 1675 / 2048f, v1 = 1755 / 2048f;
mesh.SetFaceTextureCoords( f, new[] { new Vector2( u0, v1 ), new Vector2( u1, v1 ), new Vector2( u1, v0 ), new Vector2( u0, v0 ) } ); b.Components.Create<MeshComponent>().Mesh = mesh; return "ok";
