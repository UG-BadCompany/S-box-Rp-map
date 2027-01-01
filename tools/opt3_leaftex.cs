// Read only: writes the leaf picture of the oaks to .build/opt/oak_leaf.png, to choose brown and green places on it. python sb.py cs opt3_leaftex.cs
var m = Material.Load( "models/props/nature/weeds/oak_branches_3.vmat" ); var o = System.IO.Path.GetFullPath( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/opt" ) );
var t = m.GetTexture( "g_tColor" ) ?? throw new Exception( "no colour picture" ); var b = t.GetBitmap( 1 ); System.IO.File.WriteAllBytes( o + "/oak_leaf.png", b.ToPng() ); return $"{m.ShaderName} {t.Width} x {t.Height} -> {b.Width} x {b.Height}";
