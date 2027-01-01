// Replaces the engine's wall tile (its picture has a rusty band) by the clean white tile on every built wall, at 1.2 m per picture.
// Run: python sb.py cs lib.cs swap_tiles.cs, after the last area script and before split_planes.cs. Safe to run twice.
const string OLD = "materials/sbox/wall/tile_a.vmat"; await Mats( "floortilec" ); var clean = matCache["floortilec"];
var perRoot = new SortedDictionary<string, int>(); var scales = new SortedDictionary<string, int>(); int walls = 0, odd = 0; string where = null;
foreach ( var c in scene.GetAllComponents<MeshComponent>().ToArray() )
{
	cancellationToken.ThrowIfCancellationRequested(); if ( c.Mesh is null || c.GameObject.Root.Name == "Block" ) continue; var mesh = c.Mesh; bool any = false;
	foreach ( var f in mesh.FaceHandles.ToArray() )
	{
		if ( mesh.GetFaceMaterial( f )?.ResourcePath != OLD ) continue;
		var p = mesh.GetFaceVertexPositions( f, Transform.Zero ).ToArray(); var uv = mesh.GetFaceTextureCoords( f ).ToArray(); float metres = 0, pictures = 0;
		for ( int i = 0; i < p.Length; i++ ) { int k = (i + 1) % p.Length; metres += (p[k] - p[i]).Length / U; pictures += (uv[k] - uv[i]).Length; }
		if ( pictures < .0001f ) { odd++; continue; }
		float now = metres / pictures, by = now / 1.2f; mesh.SetFaceMaterial( f, clean ); mesh.SetFaceTextureCoords( f, uv.Select( q => q * by ).ToArray() );
		var key = now.ToString( "0.0" ); scales[key] = scales.GetValueOrDefault( key ) + 1; any = true; walls++;
		perRoot[c.GameObject.Root.Name] = perRoot.GetValueOrDefault( c.GameObject.Root.Name ) + 1;
		if ( c.GameObject.Root.Name == "Downtown Hotel and Square" ) { var w = c.WorldTransform.PointToWorld( (p[0] + p[2]) / 2 ) / U; where ??= $"{w.x:0.0},{w.y:0.0},{w.z:0.0}"; }
	}
	if ( any ) { c.Mesh = mesh; c.RebuildMesh(); }
}
return new { walls, withoutPicture = odd, perRoot, oldRepeatMetres = scales, oneInTheHotel = where, seconds = clock.Elapsed.TotalSeconds };
