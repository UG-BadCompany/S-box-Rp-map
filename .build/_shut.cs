#line 1 "shut.cs"
// Turns every Harbour Row door by its own target angle (shut, or open for the panel) so that the other state can be looked at. Rebuilding undoes it.
var scene = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>();
var root = scene.GetAllObjects( true ).First( g => g.Name == "Harbour Row" && g.Parent == scene );
foreach ( var d in root.GetAllObjects( true ).SelectMany( g => g.Components.GetAll<Sandbox.Mapping.Door>( FindMode.EverythingInSelf ) ).ToArray() )
{
	var g = d.GameObject; g.WorldRotation = g.WorldRotation * Rotation.FromYaw( d.TargetAngle ); var b = g.GetBounds();
	rows.Add( $"{g.Parent.Name}/{g.Name} {b.Mins.x / U:0.00}..{b.Maxs.x / U:0.00}, {b.Mins.y / U:0.00}..{b.Maxs.y / U:0.00}, z {b.Mins.z / U:0.00}..{b.Maxs.z / U:0.00}" );
}
return rows.ToArray();
