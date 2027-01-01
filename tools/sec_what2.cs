// Read only: does the paving of fill_gaps.cs lie over any opening of the hidden places.
var o = new List<string>(); foreach ( var (n, b) in new[] { ("den stair", new BBox( new Vector3( 962.5f, -831.76f, 63 ), new Vector3( 963.6f, -827.5f, 71 ) )), ("club stair", new BBox( new Vector3( -498.7f, -259.4f, 37 ), new Vector3( -497.5f, -255.5f, 46 ) )), ("plant hut stair", new BBox( new Vector3( -501.98f, -279.9f, 37 ), new Vector3( -498.08f, -278.8f, 46 ) )) } )
{
	int hits = 0; foreach ( var m in scene.GetAllComponents<MeshComponent>().Where( m => m.GameObject.Root.Name == "Gap Fill" && m.Mesh is not null ) ) foreach ( var f in m.Mesh.FaceHandles ) { var q = BBox.FromPoints( m.Mesh.GetFaceVertexPositions( f, m.WorldTransform ).Select( v => v / U ) ); if ( q.Overlaps( b ) ) hits++; }
	var c = b.Center; var t = scene.Trace.Ray( new Vector3( c.x, c.y, b.Maxs.z - 1.2f ) * U, new Vector3( c.x, c.y, b.Mins.z ) * U ).Run(); o.Add( $"{n}: {hits} Gap Fill faces; straight down the middle hits {t.GameObject?.Root.Name}/{t.GameObject?.Name} at z {t.HitPosition.z / U:0.00}" );
}
return o;
