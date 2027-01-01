// Looks at detail levels in a private scene (never shown, never saved): python sb.py cs far_see.cs   One picture per distance, 1920 x 1080, 80 degrees; counts the pixels of each model.
// Column 1 kit model as it is now, 2 last level with a dot, 3 last level empty (hidden group), 4 far shell. Distance is to the middle of the model.
var o = new List<string>(); var sc = new Scene(); sc.Name = "far see"; const float U = 39.37008f; var outDir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/opt/see" ); System.IO.Directory.CreateDirectory( outDir );
const System.Reflection.BindingFlags ANY = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic; float[] Sw( Model m ) => (float[])typeof( Model ).GetMethod( "GetLodSwitchDistances", ANY ).Invoke( m, null ); object Dr( Model m, int l ) => typeof( Model ).GetMethod( "GetLodDrawCallCount", ANY ).Invoke( m, new object[] { l } );
var names = new[] { "models/ironvale_kit/case_books_tall.vmdl", "models/ironvale_opt_test/opt_test_dot.vmdl", "models/ironvale_opt_test/opt_test_hidden.vmdl", "models/ironvale_opt_test/opt_test_shell.vmdl" };
try
{
	CameraComponent cam; var r = new List<ModelRenderer>();
	using ( sc.Push() )
	{
		var c = new GameObject( true, "cam" ); cam = c.Components.Create<CameraComponent>(); cam.FieldOfView = 80; cam.ZFar = 60000; cam.BackgroundColor = Color.Magenta; cam.EnablePostProcessing = false;
		var sun = new GameObject( true, "sun" ); sun.WorldRotation = Rotation.From( 40, 20, 0 ); var dl = sun.Components.Create<DirectionalLight>(); dl.LightColor = Color.White; dl.Shadows = false;
		foreach ( var n in names ) { var m = Model.Load( n ); if ( m is null || m.IsError ) throw new Exception( "missing " + n ); var g = new GameObject( true, n ); var q = g.Components.Create<ModelRenderer>(); q.Model = m; r.Add( q ); o.Add( $"{System.IO.Path.GetFileNameWithoutExtension( n )}: switch {string.Join( "/", Sw( m ) )}, groups {q.BodyGroups}, draws per level {string.Join( "/", Enumerable.Range( 0, Sw( m ).Length ).Select( l => Dr( m, l ) ) )}" ); }
	}
	var plan = System.IO.File.ReadAllText( outDir + "/plan.txt" ).Trim().Split( (char)32 ).Select( q => q.Split( (char)44 ) ).ToArray();	// each view: metres,picture width,forced level (-1 none)
	foreach ( var v in plan )
	{
		cancellationToken.ThrowIfCancellationRequested(); float d = float.Parse( v[0], System.Globalization.CultureInfo.InvariantCulture ); int W = int.Parse( v[1] ), H = W * 9 / 16, force = int.Parse( v[2] ); foreach ( var q in r ) q.LodOverride = force < 0 ? null : force;
		for ( int i = 0; i < 4; i++ ) { var dir = new Vector3( 1, (1.5f - i) * .25f, 0 ).Normal; r[i].WorldRotation = i == 3 ? Rotation.FromYaw( 240 ) : Rotation.Identity; r[i].WorldPosition = dir * d * U - r[i].WorldRotation * r[i].Model.Bounds.Center; }
		using ( sc.Push() ) sc.GameTick( .02 ); var bmp = new Bitmap( W, H ); for ( int k = 0; k < 3; k++ ) { cam.RenderToBitmap( bmp ); await System.Threading.Tasks.Task.Delay( 60 ); }
		var px = bmp.GetPixels(); var bg = px[5]; var n = new int[4]; for ( int y = 0; y < H; y++ ) for ( int x = 0; x < W; x++ ) { var p = px[y * W + x]; if ( MathF.Abs( p.r - bg.r ) + MathF.Abs( p.g - bg.g ) + MathF.Abs( p.b - bg.b ) > .03f ) n[Math.Clamp( (int)((x - W * .2021f) / (W * .149f)), 0, 3 )]++; }
		o.Add( $"{d} m, {W} px, level {force}: pixels {string.Join( " | ", n )}" ); System.IO.File.WriteAllBytes( $"{outDir}/see_{d}_{W}_{force}.png", bmp.ToPng() ); bmp.Dispose();
	}
}
catch ( Exception e ) { o.Add( "" + e ); }
finally { sc.Destroy(); }
return string.Join( "\n", o );