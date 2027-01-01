// Gun shop in the corner house 3 Granite Street (block C2R4, dt_apartments.cs, case "let"): counters, wall racks and cases, all empty, and a back room. Run from tools: python sb.py cs lib.cs room_lib.cs gunstore.cs
// Shop 12.4 x 11.8 m, x -352.8..-340.45, y -380.15..-368.4, floor 43.17. The signs over the windows belong to dt_apartments.cs. The doors to the back room and to the yard are the building's own door objects and can be locked.
root = Root( "Gun Store" ); part = null; part = new GameObject( true, "Granite Arms" ) { Parent = root }; part.Tags.Add( "world" ); const float F = 43.17f;
float Wall( float x, float y, float z, Vector3 d ) { var t = scene.Trace.Ray( v3( x, y, z ) * U, (v3( x, y, z ) + d * 9) * U ).WithoutTags( "trigger" ).IgnoreGameObjectHierarchy( root ).Run(); if ( !t.Hit ) throw new Exception( "no wall" ); return Vector3.Dot( t.HitPosition / U, d ); }
float north = Wall( -345, -372, F + 1.9f, YP ), west = -Wall( -350, -375, F + 1.9f, -XP ), back = Wall( -350.5f, -365, F + 1.9f, YP ), east = Wall( -345, -366f, F + .4f, XP );
float west2 = -Wall( -350.5f, -364.5f, F + 1.9f, -XP ); float dl = -Wall( -349.7f, north + .05f, F + 1f, -XP ), dr = Wall( -349.7f, north + .05f, F + 1f, XP ), dt = Wall( -349.7f, north + .05f, F + 1f, ZP );   // the doorway to the back room
// look of a sporting shop: dark boards on the floor (5 mm over the old tiles), dark wainscot 1.1 m high, warm paint above; painted concrete floor in the back room
Style( "oak", PARQ, .34f, .23f, .16f ); Style( "upright", PARQ, .30f, .20f, .14f ); Style( "cap", PARQ, .20f, .13f, .09f ); Style( "paint", PLASTER, .50f, .43f, .32f ); Style( "backfloor", CONC, .42f, .42f, .40f ); const float FT = F + .005f, WZ = F + 1.1f, CZ = F + 3.88f;
foreach ( var (x0, y0, x1, y1) in new[] { (west, -379.27f, east, north), (west, -380.2f, -347.95f, -379.27f), (-345.35f, -380.2f, east, -379.27f), (dl, north, dr, north + .15f) } ) Pane( "oak", ( u, v ) => v3( u, v, FT ), x0, x1, y0, y1, ZP ); Pane( "backfloor", ( u, v ) => v3( u, v, FT ), west2, east, north + .15f, back, ZP );
void Wains( float x0, float y0, float x1, float y1 ) { Use( "upright" ); B( x0, y0, F, x1, y1, WZ ); Use( "cap" ); bool ns = x1 - x0 > y1 - y0; float o = .012f; B( ns ? x0 : x0 - o, ns ? y0 - o : y0, WZ, ns ? x1 : x1 + o, ns ? y1 + o : y1, WZ + .045f ); }
Wains( west, north - .035f, dl - .1f, north ); Wains( dr + .1f, north - .035f, east, north ); Use( "upright" ); foreach ( var (a, b) in new[] { (dl - .1f, dl), (dr, dr + .1f) } ) B( a, north - .045f, F, b, north, dt ); Use( "cap" ); B( dl - .1f, north - .045f, dt, dr + .1f, north, dt + .11f );   // casing
Wains( west, -380.15f, west + .035f, north - .035f ); Wains( east - .035f, -373.2f, east, north - .035f );
Pane( "paint", ( u, v ) => v3( u, north - .006f, v ), west, east, WZ, CZ, -YP, (dl - .05f, dr + .05f, F, dt + .05f) ); Pane( "paint", ( u, v ) => v3( west + .006f, u, v ), -380.15f, north, WZ, CZ, XP ); Pane( "paint", ( u, v ) => v3( east - .006f, u, v ), -373.2f, north, WZ, CZ, -XP, (-371.62f, -368.78f, F + 1.58f, F + 3.02f) ); Pane( "paint", ( u, v ) => v3( east - .006f, u, v ), -380.15f, -373.2f, F + 3.95f - .72f, CZ, -XP );
north -= .04f; west += .04f;   // everything on the walls hangs in front of the wainscot
// counter line in front of the north wall, open at its east end
for ( int i = 0; i < 6; i++ ) { float x = west + .82f + i * 1.6f; K( i is 2 or 5 ? "counter_shop_plain" : "case_glass_empty", x, -370.75f, F, 0 ); } K( "cash_register:black", west + .82f + 3.2f, -370.7f, F + 1.02f, 180, false ); K( "cash_register:black", west + .82f + 8f, -370.7f, F + 1.02f, 180, false );
foreach ( float x in new[] { -347.3f, -345.2f, -343.1f } ) K( "rack_long_empty", x, north - .005f, F, 0 );
foreach ( float y in new[] { -373.6f, -375.7f } ) K( "rack_short_empty", west + .005f, y, F, 90 ); K( "rack_long_empty", west + .005f, -377.8f, F, 90 );
K( "extinguisher_wall", -341.2f, north - .005f, F, 0 ); Note( "ALL PIECES ARE SHOWN UNLOADED\nASK BEFORE YOU TOUCH", -341.25f, north - .012f, F + 1.75f, -YP, .052f, new Color( .1f, .07f, .05f ) );
// back room: bench, steel cupboard, one rack; floor free
K( "workbench_steel:grey", -343.2f, back - .45f, F, 0 ); K( "cabinet_steel_doors:green", east - .01f, -364.4f, F, -90 ); K( "cabinet_steel_doors:green", east - .01f, -365.35f, F, -90 ); K( "rack_long_empty:grey", -347.2f, north + .20f, F, 180 );
Lamp( v3( -347.1f, -365.5f, F + 3.1f ), 7.5f, new Color( 1, .84f, .62f ) * .8f, part );
Done(); return new { west2, dl, dr, dt, north, west, back, east, notes };
