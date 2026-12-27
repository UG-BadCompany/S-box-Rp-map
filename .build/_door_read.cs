#line 1 "door_read.cs"
var all = Game.ActiveScene.GetAllComponents<Sandbox.Mapping.Door>().OrderBy( x => x.GameObject.Id ).ToArray(); var d = all.First();
return $"host={Networking.IsHost} {d.GameObject.Root.Name}/{d.GameObject.Name} {d.State} yaw {d.WorldRotation.Yaw():0.0} | open or moving in total: {all.Count( x => x.State.ToString() != "Closed" )} | networked: {all.Count( x => x.GameObject.Network.Active )}/{all.Length}";
