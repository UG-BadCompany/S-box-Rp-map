// Every material in use, on models and on editable meshes: mean colour, metalness and occlusion as the shader gets them. Read-only. Run: python sb.py cs lib.cs black_materials.cs
// Writes .build/materials.txt: path | shader | colour | tint | metal | rough | ao | uses. Pure black in the game is a mean colour near 0 or an ambient occlusion near 0.
var use = new Dictionary<Material, (int n, string where)>(); void Add( Material m, GameObject g ) { if ( m is null ) return; var o = use.GetValueOrDefault( m ); use[m] = (o.n + 1, o.where ?? $"{g.Root.Name}/{g.Name} {g.WorldPosition.x / U:0.0},{g.WorldPosition.y / U:0.0},{g.WorldPosition.z / U:0.0}"); }
var models = new Dictionary<Model, Material[]>();
foreach ( var r in scene.GetAllComponents<ModelRenderer>() ) { if ( r.Model is null ) continue; if ( !models.TryGetValue( r.Model, out var l ) ) models[r.Model] = l = r.Model.Materials.Distinct().ToArray(); foreach ( var m in l ) Add( m, r.GameObject ); if ( r.MaterialOverride is not null ) Add( r.MaterialOverride, r.GameObject ); }
foreach ( var c in scene.GetAllComponents<MeshComponent>() ) if ( c.Mesh is not null ) foreach ( var m in c.Mesh.FaceHandles.Select( f => c.Mesh.GetFaceMaterial( f ) ).Distinct() ) { if ( m is null ) { Add( Material.Load( "materials/default.vmat" ), c.GameObject ); continue; } Add( m, c.GameObject ); }
string[] keys = { "g_tColor", "g_tMetalness", "g_tRma", "g_tPacked", "g_tAmbientOcclusion", "g_tAo", "g_tRoughness", "g_tNormal", "g_tSelfIllumMask" };
string Mean( Material m, string k )
{
	var t = m.GetTexture( k ); if ( t is null ) return null; if ( t.IsError ) return k + "=ERROR"; int mip = Math.Max( 0, t.Mips - 3 ); try { var p = t.GetPixels( mip ); if ( p is null || p.Length == 0 ) return k + "=?"; return $"{k}={p.Average( q => q.r ):0},{p.Average( q => q.g ):0},{p.Average( q => q.b ):0},{p.Average( q => q.a ):0}"; } catch ( Exception e ) { return k + "=" + e.Message; }
}
var lines = new List<string>(); foreach ( var (m, u) in use ) { cancellationToken.ThrowIfCancellationRequested(); lines.Add( $"{m.ResourcePath ?? m.Name} | {m.ShaderName} | {string.Join( " ", keys.Select( k => Mean( m, k ) ).Where( q => q is not null ) )} | {u.n} | {u.where}" ); if ( clock.Elapsed.TotalSeconds > 50 ) { lines.Add( "STOPPED EARLY" ); break; } }
System.IO.File.WriteAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/materials.txt" ), lines.OrderBy( q => q ) );
return new { materials = use.Count, models = models.Count, seconds = clock.Elapsed.TotalSeconds, containers = lines.Where( l => l.Contains( "shipping_container" ) ).ToArray() };
