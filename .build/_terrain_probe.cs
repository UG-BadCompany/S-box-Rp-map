#line 1 "terrain_probe.cs"
var s = Editor.SceneEditorSession.Active.Scene;
foreach ( var g in s.Children.Where( g => g.Name == "Ironvale Terrain" && g.Components.Count == 0 ).ToArray() ) g.DestroyImmediate();
var tr = s.GetAllComponents<Terrain>().First(); var clutter = s.GetSystem<Sandbox.Clutter.ClutterGridSystem>();
var sky = s.GetAllComponents<SkyBox2D>().First();
var r = new { instances = clutter?.Storage?.TotalCount, mats = tr.Storage.Materials.Select( m => m?.ResourcePath + " " + (m?.BCRTexture?.Width ?? 0) ).ToArray(), sky.SkyIndirectLighting, sky.SkyMaterial?.ResourcePath, shadow = tr.RenderType.ToString() };
tr.RenderType = ModelRenderer.ShadowRenderType.Off; return r;