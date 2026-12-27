// Experiment on the test client only. .build/hide.txt: "lamps" disables point lights, "plants" clears the client's own copy of the vegetation, "report" counts.
var s = Game.ActiveScene; var mode = System.IO.File.ReadAllText( @"C:\Users\thoma\Desktop\buildrp map\.build\hide.txt" ).Trim(); var sys = s.GetSystem<Sandbox.Clutter.ClutterGridSystem>();
if ( mode == "lamps" ) foreach ( var l in s.GetAllComponents<PointLight>().ToArray() ) l.Enabled = false;
if ( mode == "plants" ) { sys.ClearAllPainted(); sys.Flush(); }
return new { plants = sys.Storage.TotalCount, lamps = s.GetAllComponents<PointLight>().Count(), byModel = sys.Storage.ModelPaths.Select( p => $"{p.Split( '/' ).Last()} {sys.Storage.GetInstances( p ).Count()}" ).ToArray() };
