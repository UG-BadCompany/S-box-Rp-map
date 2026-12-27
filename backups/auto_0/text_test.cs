// Experiment on the test client only. .build/hide.txt: "report" or "text" (disables every sign text).
var s = Game.ActiveScene; var mode = System.IO.File.ReadAllText( @"C:\Users\thoma\Desktop\buildrp map\.build\hide.txt" ).Trim(); var t = s.GetAllComponents<TextRenderer>().ToArray();
if ( mode == "text" ) foreach ( var x in t ) x.Enabled = false;
return new { texts = t.Length, perRoot = t.GroupBy( x => x.GameObject.Root.Name ).Select( g => $"{g.Key} {g.Count()}" ).ToArray(), otherTypes = s.GetAllComponents<Component>().GroupBy( c => c.GetType().Name ).OrderByDescending( g => g.Count() ).Take( 14 ).Select( g => $"{g.Key} {g.Count()}" ).ToArray() };
