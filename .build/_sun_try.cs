#line 1 "sun_try.cs"
var l = Editor.SceneEditorSession.Active.Scene.GetAllComponents<DirectionalLight>().First( d => d.GameObject.Name == "Sun" );
l.WorldRotation = Rotation.From( 47, 142, 0 ); l.LightColor = new Color( 1f, .93f, .82f ) * 1.6f; l.SkyColor = new Color( .50f, .54f, .58f );
return new { l.SkyColor, l.LightColor, l.WorldRotation };