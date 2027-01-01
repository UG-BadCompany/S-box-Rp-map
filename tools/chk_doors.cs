// Read-only. Every working door: can a player stand on both sides? And two measurements: road edge at the Sable Bay junction, sky gap at the mine's upper exit.
var scene = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var o = new List<string>(); string S( Vector3 v ) => $"{v.x / U:0.0},{v.y / U:0.0},{v.z / U:0.0}"; int n = 0;
var box = new BBox( new Vector3( -14, -14, 0 ), new Vector3( 14, 14, 68 ) );
foreach ( var d in scene.GetAllComponents<Sandbox.Mapping.Door>() )
{
	if ( d.GameObject.Root.Name is "Elevators" ) continue; var b = d.GameObject.GetBounds(); if ( b.Size.z < 50 ) continue; n++; var c = b.Center; bool slim = b.Size.x < b.Size.y; var nrm = slim ? Vector3.Forward : Vector3.Left; float w = MathF.Min( b.Size.x, b.Size.y ), len = MathF.Max( b.Size.x, b.Size.y ); if ( w > len * .7f ) continue;   // stands open or askew
	var bad = new List<string>(); foreach ( var s in new[] { 1, -1 } )
	{
		string why = null; foreach ( var far in new[] { 24f, 30f, 38f } ) { var p = c + nrm * s * (w / 2 + far); var f = scene.Trace.Ray( p, p.WithZ( b.Mins.z - 120 ) ).WithoutTags( "trigger", "player" ).IgnoreGameObjectHierarchy( d.GameObject ).Run(); if ( f.StartedSolid ) { why = "shut by " + f.GameObject?.Root.Name + "/" + f.GameObject?.Name; continue; } if ( !f.Hit || f.HitPosition.z < b.Mins.z - 26 ) { why = $"no floor ({(f.Hit ? (b.Mins.z - f.HitPosition.z) / U : 9):0.0} m down)"; continue; } var h = scene.Trace.Box( box, f.HitPosition + Vector3.Up * 18, f.HitPosition + Vector3.Up * 2 ).WithoutTags( "trigger", "player" ).IgnoreGameObjectHierarchy( d.GameObject ).Run(); if ( h.StartedSolid ) { why = "shut by " + h.GameObject?.Root.Name + "/" + h.GameObject?.Name; continue; } why = null; break; }
		if ( why is not null ) bad.Add( (s > 0 ? "+" : "-") + (slim ? "x " : "y ") + why );
	}
	if ( bad.Count > 0 ) o.Add( $"DOOR {d.GameObject.Root.Name}/{d.GameObject.Name} {S( c )}: {string.Join( " | ", bad )}" );
}
o.Insert( 0, $"{n} doors, {o.Count} with a blocked or floorless side" );
for ( float x = 790; x <= 806; x += 1 ) { string l = $"x {x}: "; for ( float y = -845; y >= -858; y -= 1 ) { var t = scene.Trace.Ray( new Vector3( x, y, 75 ) * U, new Vector3( x, y, 40 ) * U ).Run(); l += (t.GameObject?.Name == "Ironvale Terrain" ? "t" : "R") + $"{t.HitPosition.z / U:0.0} "; } o.Add( l ); }
{ var e = new Vector3( -768, -984, 81.5f ) * U; int open = 0; for ( float yaw = -12; yaw < 22; yaw += .4f ) for ( float pitch = -12; pitch < 8; pitch += .4f ) { var dd = Rotation.From( pitch, yaw, 0 ).Forward; var t = scene.Trace.Ray( e, e + dd * 9000 ).Run(); bool closedAround = MathF.Abs( yaw - 5 ) < 14 && pitch > -7.5f; if ( !t.Hit || t.Distance > 1400 ) { if ( closedAround ) open++; } } o.Add( $"upper mine exit: {open} rays of 0.4 degree pass through or past the rock round the portal without touching anything" ); }
return string.Join( "\n", o );
