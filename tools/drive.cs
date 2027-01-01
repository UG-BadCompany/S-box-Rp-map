// For the TractionWorks car add-on: compiles the ground types (make_surfaces.py) and lays invisible trigger areas at the map's fuel pumps (tag tw_gas) and in the car wash (tag tw_carwash).
// Without the add-on nothing happens. Own root "Drive Zones", safe to run again after any rebuild of the areas.   python sb.py cs lib.cs drive.cs
var assets = Project.Current.GetAssetsPath(); var bad = new List<string>();
foreach ( var f in System.IO.Directory.GetFiles( System.IO.Path.Combine( assets, "surfaces", "ironvale" ), "*.surface" ).Concat( new[] { "rock", "scree", "sand" }.Select( m => System.IO.Path.Combine( assets, "materials", "ironvale_terrain", $"ironvale_{m}.tmat" ) ) ) )
{ var a = Editor.AssetSystem.FindByPath( f ) ?? Editor.AssetSystem.RegisterFile( f ); if ( a is null || !a.IsCompiledAndUpToDate && !a.Compile( true ) ) bad.Add( f ); }
var root = Root( "Drive Zones" ); root.Tags.Remove( "world" );
var pumps = scene.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ) is "pump_fuel" or "pump_fuel_old" or "fuel_pump" ).Where( r => r.Model is not null && System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ) is "pump_fuel" or "pump_fuel_old" or "fuel_pump" ).ToList();
var report = new List<string>();
void Zone( string name, string tag, Vector3 at, Rotation turn, Vector3 size ) { var g = new GameObject( false, name ); g.Parent = root; g.WorldPosition = at; g.WorldRotation = turn; g.Tags.Add( tag ); var c = g.Components.Create<BoxCollider>(); c.IsTrigger = true; c.Static = true; c.Scale = size; g.Enabled = true; report.Add( $"{name} {at.x / U:0.0},{at.y / U:0.0},{at.z / U:0.0}" ); }
while ( pumps.Count > 0 )   // pumps of one island share one area: 2.5 m beyond the row, 3.8 m to both sides
{
	var group = new List<ModelRenderer> { pumps[0] }; pumps.RemoveAt( 0 ); for ( bool more = true; more; ) { more = false; foreach ( var p in pumps.ToArray() ) if ( group.Any( q => q.WorldPosition.Distance( p.WorldPosition ) < 5.5f * U ) ) { group.Add( p ); pumps.Remove( p ); more = true; } }
	var mid = group.Aggregate( Vector3.Zero, ( a, q ) => a + q.WorldPosition ) / group.Count; var far = group.OrderByDescending( q => q.WorldPosition.Distance( mid ) ).First().WorldPosition - mid;
	var row = far.Length > .3f * U ? Rotation.FromYaw( MathF.Atan2( far.y, far.x ) * 180 / MathF.PI ) : group[0].WorldRotation; Zone( "Fuel area", "tw_gas", mid + Vector3.Up * 1.3f * U, row, new Vector3( far.Length * 2 / U + 5, 7.6f, 3 ) * U );
}
foreach ( var r in scene.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && System.IO.Path.GetFileNameWithoutExtension( r.Model.ResourcePath ) == "carwash_brushes" ).ToArray() ) Zone( "Wash bay", "tw_carwash", r.WorldPosition + Vector3.Up * 1.4f * U, Rotation.Identity, new Vector3( 4.2f, 7f, 3 ) * U );
Editor.SceneEditorSession.Active.HasUnsavedChanges = true;
return new { bad, zones = report, surfaces = ResourceLibrary.GetAll<Surface>().Where( s => s.ResourceName.StartsWith( "tw_" ) ).Select( s => s.ResourcePath ).ToArray() };
