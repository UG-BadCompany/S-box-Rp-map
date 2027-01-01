// Takes the pictures of a few engine materials (facepunch org) out as PNG, for shaders/ironvale_cave.shader. python sb.py cs lib.cs cave_pictures.cs
await Mats( "cliff_rock_a", "cliff_rock_b", "floor_gravel_sand_a", "floor_gravel_b", "floor_dirt_b" ); var dir = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "materials", "ironvale_caves" ); var o = new List<string>();
foreach ( var (id, name) in new[] { ("cliff_rock_a", "rock_a"), ("cliff_rock_b", "rock_b"), ("floor_gravel_sand_a", "gravel_a"), ("floor_dirt_b", "dirt_b") } )
{
	var m = matCache[id]; foreach ( var (slot, part) in new[] { ("g_tColor", "color"), ("g_tNormal", "normal"), ("g_tRma", "rma"), ("g_tRMA", "rma2") } )
	{
		var t = m.GetTexture( slot ); if ( t is null || t.IsError || t.Width < 64 ) { o.Add( $"{id} {slot}: none" ); continue; } t.MarkUsed( 4096 ); await System.Threading.Tasks.Task.Delay( 300 ); var px = t.GetPixels(); o.Add( $"{id} {slot}: {t.Width}x{t.Height} {t.ImageFormat} shader {m.ShaderName} mid {px[px.Length / 2 + 77]}" );
		using var b = new Bitmap( t.Width, t.Height ); b.SetPixels( px.Select( c => (Color)c ).ToArray() ); System.IO.File.WriteAllBytes( System.IO.Path.Combine( System.IO.Path.GetDirectoryName( dir ), "..", "..", "..", ".build", $"cave_{name}_{part}.png" ), b.ToPng() );
	}
}
return o;
