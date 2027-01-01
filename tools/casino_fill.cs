// Tells the map which machine of the user's add-on "High Roller Casino" (Workshop 3866048902) belongs on which free place. Run after casino.cs and secrets_more.cs, master scene open:
//   python sb.py cs casino_fill.cs
// It reads the empty objects tagged addon_place and stores names, positions and directions in the component IronvaleAddons (Assets/scripts/ironvale_addons.csx) under the root "Add-on Places".
// The add-on's models have their front, the players' side, on +x, the same as the places.
var ses = Editor.SceneEditorSession.Active; var s = ses.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" || Game.IsPlaying ) throw new Exception( "open the master scene, not playing" );
using var scope = s.Push(); var type = TypeLibrary.GetType( "IronvaleAddons" ) ?? throw new Exception( "ironvale_addons.csx did not compile" );
string[] islands = { "slot_sevens", "slot_neon", "slot_fruit", "slot_pirate", "slot_pharaoh", "video_poker" };
string[] tables = { "roulette", "blackjack", "blackjack", "craps", "baccarat", "derby", "roulette", "plinko", "poker", "baccarat" };	// 01-08 in the hall, 09 and 10 in the high-roller room
string[] denTables = { "blackjack", "poker", "roulette" }, denSlots = { "slot_sevens", "slot_pirate", "slot_neon", "video_poker", "slot_pharaoh", "slot_fruit" };
string For( string name )
{
	int no = int.Parse( name[^2..] ) - 1; if ( name.StartsWith( "addon_den_table" ) ) return denTables[no]; if ( name.StartsWith( "addon_den_slot" ) ) return denSlots[no];
	if ( name.StartsWith( "addon_slot" ) ) { int island = no / 10, side = no % 10 / 5; return islands[(island + side * 2) % islands.Length]; }	// five equal machines side by side, another game on the other side of the island
	if ( name.StartsWith( "addon_table" ) ) return tables[no]; if ( name.StartsWith( "addon_wheel" ) ) return "bigsix"; if ( name.StartsWith( "addon_cashier" ) ) return "cashier"; return null;
}
var names = new List<string>(); var spots = new List<Vector3>(); var yaws = new List<float>(); int open = 0;
foreach ( var g in s.GetAllObjects( true ).Where( g => g.Tags.Has( "addon_place" ) && g.Name.StartsWith( "addon_" ) ).OrderBy( g => g.Name.StartsWith( "addon_cashier" ) ? 0 : g.Name.Contains( "den" ) ? 2 : 1 ).ThenBy( g => g.Name ) ) { var id = For( g.Name ); if ( id is null ) { open++; continue; } names.Add( id ); spots.Add( g.WorldPosition ); yaws.Add( g.WorldRotation.Angles().yaw ); }
if ( names.Count != 60 + 10 + 1 + 1 + 9 ) throw new Exception( names.Count + " places for the casino, expected 81" );
foreach ( var g in s.Children.Where( g => g.Name == "Add-on Places" ).ToArray() ) g.DestroyImmediate();
var root = new GameObject( true, "Add-on Places" ); root.NetworkMode = NetworkMode.Snapshot; var c = root.Components.Create( type, false ); void Set( string n, object v ) => c.GetType().GetProperty( n ).SetValue( c, v ); Set( "ItemNames", names ); Set( "ItemSpots", spots ); Set( "ItemYaws", yaws ); c.Enabled = true; ses.HasUnsavedChanges = true;
return new { filled = names.Count, stillOpen = open, kinds = names.GroupBy( n => n ).Select( n => n.Key + " " + n.Count() ).ToArray() };
