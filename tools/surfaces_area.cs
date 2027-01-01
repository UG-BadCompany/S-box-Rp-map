// For surfaces_area.py: drawn area of every group of master meshes that went into one baked model (square metres). Read-only. Run: python sb.py cs surfaces_area.cs
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "open the master" ); var clock = System.Diagnostics.Stopwatch.StartNew(); var top = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, ".." );
var byId = s.GetAllObjects( false ).ToDictionary( g => g.Id ); using var w = new System.IO.StreamWriter( top + "/.build/surfaces_area.txt" ); int models = 0, gone = 0; var inv = System.Globalization.CultureInfo.InvariantCulture;
foreach ( var f in System.IO.Directory.GetFiles( top + "/.build/bake", "*.json" ) ) foreach ( var e in System.Text.Json.JsonDocument.Parse( System.IO.File.ReadAllText( f ) ).RootElement.EnumerateArray() )
{
	System.Text.Json.JsonElement P( string k ) => e.EnumerateObject().First( q => q.Name.Equals( k, StringComparison.OrdinalIgnoreCase ) ).Value; cancellationToken.ThrowIfCancellationRequested(); var parts = P( "objects" ).EnumerateArray().Select( x => byId.GetValueOrDefault( x.GetGuid() )?.Components.Get<MeshComponent>( FindMode.EverythingInSelf ) ).ToArray(); if ( parts.Any( p => p?.Model is null ) ) { gone++; continue; }
	double area = 0; foreach ( var mc in parts ) { var v = mc.Model.GetVertices(); var ix = mc.Model.GetIndices(); var k = mc.WorldScale; for ( int t = 0; t + 2 < ix.Length; t += 3 ) { var a = v[ix[t]].Position * k; area += Vector3.Cross( v[ix[t + 1]].Position * k - a, v[ix[t + 2]].Position * k - a ).Length / 2; } }
	w.WriteLine( P( "model" ).GetString() + " " + (area / 1550.0031).ToString( "0.000", inv ) ); models++;
}
return new { models, rebuiltSinceTheBake = gone, seconds = clock.Elapsed.TotalSeconds };
