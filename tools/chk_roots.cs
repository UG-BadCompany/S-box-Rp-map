var ses = Editor.SceneEditorSession.Active; var scene = ses.Scene; const float U=39.37008f;
var o=new List<string>(); o.Add(scene.Source?.ResourcePath+" playing "+Game.IsPlaying);
foreach(var g in scene.Children){ int n=g.GetAllObjects(true).Count(); o.Add($"{g.Name}{(g.Enabled?"":" OFF")} {n}"); }
foreach(var w in scene.GetAllComponents<WaterBody>()) o.Add($"WATER {w.GameObject.Root.Name}/{w.GameObject.Name} {w.WorldPosition/U} size {w.Size/U} ocean {w.Ocean}");
foreach(var t in scene.GetAllComponents<Terrain>()) o.Add($"TERRAIN {t.GameObject.Name} {t.WorldPosition/U} {t.TerrainSize/U} coll {t.EnableCollision}");
return string.Join("\n",o);
