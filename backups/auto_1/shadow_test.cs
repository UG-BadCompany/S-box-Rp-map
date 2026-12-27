// Experiment on the test client only: small props and anything under a roof stop casting sun shadows.
var s = Game.ActiveScene; int small = 0, indoor = 0, kept = 0;
foreach ( var r in s.GetAllComponents<ModelRenderer>().Where( r => r.RenderType != ModelRenderer.ShadowRenderType.Off && r.Model is not null ).ToArray() )
{
	var b = r.Bounds; float size = MathF.Max( b.Size.x, MathF.Max( b.Size.y, b.Size.z ) );
	if ( size < 55 ) { r.RenderType = ModelRenderer.ShadowRenderType.Off; small++; continue; }
	if ( r.Model.ResourcePath.StartsWith( "models/ironvale/" ) || size > 260 ) { kept++; continue; }
	var top = b.Center.WithZ( b.Maxs.z + 2 ); if ( s.Trace.Ray( top, top + Vector3.Up * 500 ).Run().Hit ) { r.RenderType = ModelRenderer.ShadowRenderType.Off; indoor++; } else kept++;
}
return new { small, indoor, kept };
