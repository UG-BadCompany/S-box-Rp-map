#line 1 "cam.cs"
// Test client only: gives it a camera at the view in .build/cam.txt ("x,y,z/pitch,yaw,roll", inches).
var s = Game.ActiveScene; var go = s.Children.FirstOrDefault( g => g.Name == "Test Camera" ); if ( go is null ) { go = new GameObject( true, "Test Camera" ); go.NetworkMode = NetworkMode.Never; var c = go.Components.Create<CameraComponent>(); c.IsMainCamera = true; c.FieldOfView = 80; c.ZFar = 120000; }
var v = System.IO.File.ReadAllText( @"C:\Users\thoma\Desktop\buildrp map\.build\cam.txt" ).Trim().Split( '/' ); go.WorldPosition = Vector3.Parse( v[0] ); go.WorldRotation = Angles.Parse( v[1] ).ToRotation(); return "ok";
