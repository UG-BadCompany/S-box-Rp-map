// Biggest height step per 10 cm along five wheel lines where Sable Bay Road leaves the Drive. Read-only, master scene.
var s = Editor.SceneEditorSession.Active.Scene; const float U = 39.37008f; var rows = new List<string>();
foreach ( float off in new[] { -2.6f, -1.3f, 0, 1.3f, 2.6f } )
{
	float last = float.NaN, max = 0; string at = "";
	for ( float y = -841; y > -872; y -= .1f )
	{
		float x = 800.6f + off + (y < -850 ? (-850 - y) * .05f : 0); var h = s.Trace.Ray( new Vector3( x, y, 75 ) * U, new Vector3( x, y, 50 ) * U ).Run(); float z = h.EndPosition.z / U;
		if ( !float.IsNaN( last ) && MathF.Abs( z - last ) > max ) { max = MathF.Abs( z - last ); at = $"{x:0.0},{y:0.0} on {h.GameObject?.Name}"; }
		last = z;
	}
	rows.Add( $"line {off:0.0}: {max * 100:0.0} cm at {at}" );
}
return rows;
