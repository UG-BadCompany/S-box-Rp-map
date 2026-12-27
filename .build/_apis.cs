#line 1 "apis.cs"
var fl = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
var o = new List<string>();
foreach ( var t in new[] { typeof( PolygonMesh ), typeof( MeshComponent ), typeof( ModelRenderer ) } ) o.Add( t.Name + ": " + string.Join( " ; ", t.GetMembers( fl ).Where( m => m.Name.Contains( "Face" ) && m.Name.StartsWith( "Get" ) || m.Name.Contains( "Bounds" ) || m.Name.Contains( "Handles" ) || m.Name.Contains( "VertexPosition" ) ).Select( m => m.ToString() ) ) );
var sc = Editor.SceneEditorSession.Active.Scene;
o.Add( string.Join( ", ", sc.Children.Select( c => c.Name + ":" + c.GetAllObjects( true ).Count() ) ) );
o.Add( "clutter " + sc.GetSystem<Sandbox.Clutter.ClutterGridSystem>().Storage.TotalCount );
return o;
