// Fight club in The Undertow: ring, stands, odds board, betting window and lamps. Run from tools: python sb.py cs lib.cs room_lib.cs fightclub.cs   (any time after secrets_more.cs, which builds the rooms)
root = Root( "Fight Club" ); part = null; part = new GameObject( true, "The Undertow ring" ) { Parent = root }; part.Tags.Add( "world" ); const float F = 38, RX = -485.1f, RY = -275.9f;
K( "ring_fight", RX, RY, F, 0 ); K( "ring_ropes", RX, RY, F, 0 );
foreach ( float x in new[] { -487.5f, -485.1f, -482.7f } ) K( "bleacher_timber", x, -281.52f, F, 180 ); foreach ( float y in new[] { -278.6f, -276.2f } ) K( "bleacher_timber", -477.7f, y, F, -90 );
K( "table_restaurant_long:dark", -480.6f, -272.6f, F, 90 ); K( "bell_ring", -480.6f, -272.2f, F + .75f, 90 ); foreach ( float y in new[] { -273f, -272.2f } ) K( "chair_stack_shell:grey", -479.9f, y, F, 90 );   // time keeper
K( "board_odds", -474.51f, -272.95f, F + 1.75f, -90, false ); K( "grille_bets", -474.4f, -268.5f, F + 1.02f, -90 ); Note( "BETS", -474.515f, -268.5f, F + 2.45f, -XP, .26f, new Color( .95f, .75f, .4f ) ); Note( "HOUSE RULES\nTWO GO IN   ONE GIVES UP\nNO GRUDGES ON THE STAIRS", -494.485f, -276.9f, F + 2.85f, XP, .085f, new Color( .9f, .82f, .65f ) );
foreach ( float x in new[] { -1.35f, 1.35f } ) foreach ( float y in new[] { -1.55f, 1.35f } ) KitPut( "light_deep_s", v3( RX + x, RY + y, F + 3.8f ), 0, part, null, 1, null, false );
// lamps that look down: nothing shines up through the car park
foreach ( var (x, y) in new[] { (-1.35f, -1.55f), (1.35f, 1.35f) } ) Beam( RX + x, RY + y, F + 2.9f, 8, 78, 1, .9f, .72f, 4.5f );
Beam( -491.8f, -273.8f, F + 3.4f, 7, 84, 1, .45f, .28f, 3.5f ); Beam( -485.1f, -281.2f, F + 3.4f, 7, 84, 1, .5f, .32f, 3f ); Beam( -477.2f, -277.4f, F + 3.4f, 7, 84, 1, .5f, .32f, 3.5f ); Beam( -476.4f, -269.6f, F + 3.4f, 7, 84, 1, .7f, .45f, 4f );
Beam( -498.1f, -263.6f, F + 2.4f, 6, 84, 1, .4f, .25f, 3f ); Beam( -497f, -268.4f, F + 2.7f, 6, 84, 1, .62f, .4f, 3f ); Beam( -472f, -268.9f, F + 2.5f, 6, 84, 1, .86f, .7f, 3.5f ); Beam( -472f, -273.2f, F + 2.5f, 6, 84, 1, .86f, .7f, 3.5f );   // checkpoint, lobby, betting office, toilets
Done(); return new { lampCount, notes };
