// Why is a face black? Read-only. Lists every model whose name holds one of the words: materials, textures (size, loaded, error), lighting, tint. Run: python sb.py cs lib.cs black_check.cs
var words = new[] { "container", "crag", "boulder", "cliff", "rock_block" }; var rows = new List<object>(); var seenModels = new HashSet<string>();
foreach ( var r in scene.GetAllComponents<ModelRenderer>() )
{
	var name = r.Model?.ResourcePath ?? r.Model?.Name ?? ""; if ( !words.Any( w => name.Contains( w ) ) || !seenModels.Add( name ) ) continue;
	var mats = r.Model.Materials.Select( m => { string T( string k ) { var t = m.GetTexture( k ); return t is null ? "-" : $"{t.Width}x{t.Height} mips {t.Mips} loaded {t.IsLoaded} error {t.IsError} {t.ResourcePath}"; } return new { m.ResourcePath, m.ShaderName, error = m.IsError, color = T( "g_tColor" ), colour2 = T( "g_tColorA" ), normal = T( "g_tNormal" ), rma = T( "g_tRma" ) }; } ).ToArray();
	var same = scene.GetAllComponents<ModelRenderer>().Where( q => q.Model == r.Model ).ToArray();
	rows.Add( new { name, count = same.Length, tint = r.Tint.ToString(), groups = r.Model.MaterialGroupCount, at = same.Take( 6 ).Select( q => $"{q.GameObject.Root.Name}/{q.GameObject.Name} {q.WorldPosition.x / U:0.0},{q.WorldPosition.y / U:0.0},{q.WorldPosition.z / U:0.0} yaw {q.WorldRotation.Yaw():0}" ).ToArray(), mats } );
}
return rows;
