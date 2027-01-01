// Read-only: writes every object with its parts to .build/inspect_objects.jsonl (metres) for the offline checks in inspect_table.py.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "master scene is not open" );
const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); int n = 0;
using var w = new System.IO.StreamWriter( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/inspect_objects.jsonl" ) );
float R( float v ) => float.IsFinite( v ) ? MathF.Round( v, 3 ) : 0;
float[] V( Vector3 v ) => new[] { R( v.x / U ), R( v.y / U ), R( v.z / U ) };
float[] BB( BBox b ) => new[] { R( b.Mins.x / U ), R( b.Mins.y / U ), R( b.Mins.z / U ), R( b.Maxs.x / U ), R( b.Maxs.y / U ), R( b.Maxs.z / U ) };
foreach ( var g in s.GetAllObjects( false ) )
{
	if ( g == s ) continue; if ( (++n & 255) == 0 ) cancellationToken.ThrowIfCancellationRequested();
	var path = new List<string>(); for ( var q = g; q is not null && q != s; q = q.Parent ) path.Insert( 0, q.Name );
	var a = g.WorldRotation; var d = new Dictionary<string, object> { ["i"] = n, ["path"] = string.Join( "/", path ), ["root"] = path[0], ["n"] = g.Name, ["p"] = V( g.WorldPosition ), ["r"] = new[] { R( a.Pitch() ), R( a.Yaw() ), R( a.Roll() ) }, ["s"] = R( g.WorldScale.x ), ["kids"] = g.Children.Count };
	foreach ( var c in g.Components.GetAll( FindMode.EverythingInSelf ) )
	{
		switch ( c )
		{
			case MeshComponent m: d["mesh"] = new { b = BB( m.Model is null ? new BBox() : m.Model.Bounds.Transform( g.WorldTransform ) ), col = m.Collision.ToString(), f = m.Mesh?.FaceHandles.Count() ?? 0, mats = m.Mesh is null ? null : m.Model?.Materials.Select( x => System.IO.Path.GetFileNameWithoutExtension( x.ResourcePath ?? "?" ) ).Distinct().ToArray(), tint = m.Color.Hex }; break;
			case ModelRenderer r: d["model"] = new { m = r.Model?.ResourcePath, b = r.Model is null ? null : BB( r.Model.Bounds.Transform( g.WorldTransform ) ), group = r.MaterialGroup, tint = r.Tint.Hex, phys = r.Model?.Physics?.Parts.Count ?? 0 }; break;
			case PointLight l: d["light"] = new { r = R( l.Radius / U ), c = new[] { R( l.LightColor.r ), R( l.LightColor.g ), R( l.LightColor.b ) }, sh = l.Shadows }; break;
			case SpotLight l: d["light"] = new { r = R( l.Radius / U ), c = new[] { R( l.LightColor.r ), R( l.LightColor.g ), R( l.LightColor.b ) }, sh = l.Shadows, spot = true }; break;
			case TextRenderer t: d["text"] = new { t = t.TextScope.Text, sc = R( t.Scale ), fs = R( t.TextScope.FontSize ), font = t.TextScope.FontName, w = t.TextScope.FontWeight, c = t.TextScope.TextColor.Hex, h = t.HorizontalAlignment.ToString(), b = t.Billboard.ToString() }; break;
			case SoundscapeTrigger t: d["sound"] = new { sc = t.Soundscape?.ResourcePath, ty = t.Type.ToString(), r = R( t.Radius / U ), box = V( t.BoxSize ) }; break;
			case ModelCollider k: d["mcol"] = new { m = k.Model?.ResourcePath, st = k.Static, trig = k.IsTrigger }; break;
			case BoxCollider k: d["bcol"] = new { c = V( k.Center ), s = V( k.Scale ), trig = k.IsTrigger }; break;
			case CapsuleCollider k: d["ccol"] = new { a = V( k.Start ), b = V( k.End ), r = R( k.Radius / U ) }; break;
			case SphereCollider k: d["scol"] = new { c = V( k.Center ), r = R( k.Radius / U ) }; break;
			default:
				if ( c.GetType().Name == "Door" ) d["door"] = (float)c.GetType().GetProperty( "TargetAngle" ).GetValue( c ) is var ta ? new { a = R( ta ) } : null;
				else { if ( !d.ContainsKey( "other" ) ) d["other"] = new List<string>(); ((List<string>)d["other"]).Add( c.GetType().Name ); }
				break;
		}
	}
	w.WriteLine( Json.Serialize( d ).Replace( "\r", "" ).Replace( "\n", " " ) );
}
return new { n, seconds = clock.Elapsed.TotalSeconds };
