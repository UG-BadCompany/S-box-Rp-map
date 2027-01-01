// Every lift of the map, running or closed, under its own root "Elevators". Run: python sb.py cs lib.cs lift_lib.cs lifts.cs   Then: lifts_fit.cs, lifts_check.cs
// The shafts and niches are opened in the area scripts (dt_medical, dt_hotel, dt_apartments, dt_finance, dt_halls, downtown). Floors are listed lowest first, and only floors a player can walk out on.
var root = Root( "Elevators" ); var made = new List<GameObject>(); var shut = new List<GameObject>(); Vector3 P( float x, float y ) => new( x, y, 0 );
float[] Even( float first, int n, float step, params float[] below ) => below.Concat( Enumerable.Range( 0, n ).Select( k => first + k * step ) ).ToArray(); string Count( int a, int b ) => string.Join( " ", Enumerable.Range( a, b - a + 1 ) );

// Ironvale General Hospital: ground floor, surgical wing, Hawthorn ward. The wards above are closed.
foreach ( var (id, x) in new[] { ("Hospital west", -449.6f), ("Hospital east", -447.4f) } ) made.Add( BuildLift( root, id, P( x, -137.7f ), 0, .2f, new[] { 43.206f, 47.801f, 52.001f }, "G 1 2", "hospital", "steel", "steel", "steel", "steel", 1.8f ) );
// The Ironvale Grand: lobby, guest floor 3, roof terrace. The floors between are closed, their stair doors are locked.
foreach ( var (id, x) in new[] { ("Hotel west", -198.15f), ("Hotel east", -195.65f) } ) made.Add( BuildLift( root, id, P( x, -211.4f ), 180, .2f, new[] { 43.2f, 50.202f, 80.35f }, "L 3 R", "hotel", "hotel", "hotel", "hotel", "hotel", 3.2f ) );
// Marlowe House: ten storeys of flats
made.Add( BuildLift( root, "Marlowe House", P( -350.15f, -311.17f ), 180, .14f, Even( 47.77f, 9, 3.15f, 43.17f ), Count( 1, 10 ), "marlowe", "flat", "steel", "steel", "steel", 2.5f ) );
// Office towers: one lift runs, the others are closed
var kessler = Even( 49.65f, 18, 3.8f, 43.15f ); made.Add( BuildLift( root, "Kessler Tower", P( -251.6f, -209.2f ), 180, .2f, kessler, Count( 1, 19 ), "kessler", "office", "bright", "dark", "dark", 5f ) );
foreach ( var (id, x) in new[] { ("Kessler Tower 1", -249.3f), ("Kessler Tower 3", -253.9f), ("Kessler Tower 4", -256.2f) } ) shut.Add( DeadLift( root, id, P( x, -209.2f ), 180, .2f, kessler, Count( 1, 19 ), "bright", "dark", "dark" ) );
var bank = Even( 51.95f, 12, 3.6f, 43.15f, 47.55f ); made.Add( BuildLift( root, "National Bank", P( -304f, -217.95f ), 0, .25f, bank, "G M " + Count( 3, 14 ), "bank", "hotel", "bronze", "hotel", "hotel", 4f ) ); shut.Add( DeadLift( root, "National Bank 2", P( -301.8f, -217.95f ), 0, .25f, bank, "G M " + Count( 3, 14 ), "bronze", "hotel", "hotel" ) );
var market = Even( 47.95f, 6, 3.5f, 43.15f ); made.Add( BuildLift( root, "Sixty Market", P( -298.2f, -264.95f ), 0, .25f, market, Count( 1, 7 ), "market", "office", "bright", "dark", "dark", 2.5f ) ); shut.Add( DeadLift( root, "Sixty Market 2", P( -295.8f, -264.95f ), 0, .25f, market, Count( 1, 7 ), "bright", "dark", "dark" ) );
// Canal House: two storeys, no shaft behind the door (the stair landing is there)
shut.Add( DeadLift( root, "Canal House", P( -257.85f, -117.28f ), 180, .13f, new[] { 43.2f, 47.7f }, "1 2", "bright", "dark", "dark" ) );
// Goods lifts of the three warehouses, shafts 3.5 x 4.2 m
float[] Store( int n ) => Even( 47.75f, n - 1, 4.2f, 43.2f );
made.Add( BuildLift( root, "Calloway House", P( -299.3f, -34.5f ), 180, .2f, Store( 5 ), Count( 1, 5 ), "goods_five", "green", "black", "steel", "steel", 1.2f, true, 1.75f ) );
made.Add( BuildLift( root, "Freight House", P( -293.9f, -55.9f ), -90, .2f, Store( 4 ), Count( 1, 4 ), "goods_four", "grey", "butter", "steel", "steel", 1.2f, true, 1.75f ) );
made.Add( BuildLift( root, "Union Store", P( -252.6f, -40.5f ), 0, .2f, Store( 3 ), Count( 1, 3 ), "goods_three", "green", "butter", "steel", "steel", 1.2f, true, 1.75f ) );
// Copperhead Mine: the cage hangs in the headframe and stays there, because the ladder is in the same open shaft and a moving cage would hit whoever climbs. The plate hangs from the west beam, over the way to the ladder.
{ var g = KitPut( "lift_sign_out", new Vector3( -845.325f, -922f, 64.425f ), -90, root, null, 1, null, false ); g.Name = "Mine cage sign"; }
foreach ( var r in root.Components.GetAll<ModelRenderer>( FindMode.EverythingInSelfAndDescendants ).ToArray() ) r.RenderType = ModelRenderer.ShadowRenderType.Off;   // indoors: nobody misses these shadows, and each one costs a draw call
return new { running = made.Count, closed = shut.Count, closedDoors = deadDoors, liftButtons, networkObjects = liftObjects, objects = root.GetAllObjects( true ).Count(), seconds = clock.Elapsed.TotalSeconds };
