#line 1 "door_toggle.cs"
var d = Game.ActiveScene.GetAllComponents<Sandbox.Mapping.Door>().OrderBy( x => x.GameObject.Id ).First(); d.Open( null ); return $"{d.GameObject.Name} opening";
