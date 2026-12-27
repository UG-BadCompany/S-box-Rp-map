#line 1 "tmat.cs"
var t = typeof( TerrainMaterial ); var m = await Cloud.Load<TerrainMaterial>( "facepunch.terrain_gravel_a" );
return new { props = t.GetProperties().Select( p => { object v = null; try { v = p.GetValue( m ); } catch { } return p.PropertyType.Name + " " + p.Name + " = " + v; } ).ToArray(), path = m.ResourcePath, ext = t.GetCustomAttributes( true ).Select( a => a.ToString() + " " + string.Join( ",", a.GetType().GetProperties().Where( p => p.Name is "Extension" or "Name" ).Select( p => p.GetValue( a ) ) ) ).ToArray() };
