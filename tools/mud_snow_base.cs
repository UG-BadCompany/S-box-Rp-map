// Keeps the terrain as world.cs left it (heights and painted ground) in .build/mudsnow_base_*, the start of every run of mud_snow_plan.py. Runs only on a terrain without our two materials. python sb.py cs mud_snow_base.cs
var scene = Editor.SceneEditorSession.Active.Scene; if ( scene.Source?.ResourcePath != "scenes/ironvale_county.scene" ) throw new Exception( "open the master" );
var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/" ); var st = scene.GetAllComponents<Terrain>().First( t => t.GameObject.Name == "Ironvale Terrain" ).Storage;
var used = new int[32]; foreach ( var c in st.ControlMap ) { var m = new CompactTerrainMaterial( c ); used[m.BaseTextureId]++; if ( m.BlendFactor > 0 ) used[m.OverlayTextureId]++; }
if ( used.Skip( 11 ).Any( n => n > 0 ) ) return "already painted by mud_snow.cs: base kept as it was";
var a = new byte[st.HeightMap.Length * 2]; Buffer.BlockCopy( st.HeightMap, 0, a, 0, a.Length ); System.IO.File.WriteAllBytes( dir + "mudsnow_base_height.u16", a );
var b = new byte[st.ControlMap.Length * 4]; Buffer.BlockCopy( st.ControlMap, 0, b, 0, b.Length ); System.IO.File.WriteAllBytes( dir + "mudsnow_base_control.u32", b );
System.IO.File.Copy( dir + "height.f32", dir + "mudsnow_base_height.f32", true ); System.IO.File.Copy( dir + "roads.json", dir + "mudsnow_base_roads.json", true );
uint P( byte x, byte o, byte f, bool h ) => new CompactTerrainMaterial { BaseTextureId = x, OverlayTextureId = o, BlendFactor = f, IsHole = h }.Packed;
return new { used, size = st.HeightMap.Length, res = st.Resolution, mats = st.Materials.Select( m => m?.ResourceName ), bits = new[] { P( 1, 0, 0, false ), P( 31, 0, 0, false ), P( 32, 0, 0, false ), P( 0, 1, 0, false ), P( 0, 31, 0, false ), P( 0, 0, 1, false ), P( 0, 0, 0, true ) }, instance = typeof( Sandbox.Clutter.ClutterGridSystem.ClutterStorage.Instance ).GetMembers().Select( m => m.ToString() ) };
