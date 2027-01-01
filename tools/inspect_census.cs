// Read-only census: component types over the whole map, per type count and example. Inspector agent.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
var d = new Dictionary<string,int>(); var ex = new Dictionary<string,string>(); long tris = 0; int off = 0;
foreach ( var g in s.GetAllObjects( false ) ) { if ( !g.Active ) off++; foreach ( var c in g.Components.GetAll( FindMode.EverythingInSelf ) ) { var n = c.GetType().Name; d[n] = d.GetValueOrDefault( n ) + 1; ex[n] = g.Root.Name + "/" + g.Parent?.Name + "/" + g.Name; if ( c is MeshComponent m && m.Model is not null ) tris += (m.Model.GetIndices()?.Length ?? 0) / 3; } }
return new { d, ex, tris, off };
