# Independent check, 30 Dec 2026, about 20:15 to 21:05

Looked at: the open master scene in the editor, while other helpers were building. Not the baked play scene, not play mode. Metres, X east, Y north. Pictures: `docs/shots/NAME.png`. "Sure" = seen in a picture and measured; "likely" = only one of the two; "open" = needs a test in the game.
Left out on purpose (later round): buildings and roofs, elevators, curtains, guard rails, signs, lamps, theater, night club, fight club, gun store, gun range, arcade.

## Faults, worst first

1. **The sea does not match the skybox sea.** All along the south, from every place higher than about 20 m and from the island top. A lighter band with straight edges lies between the real water and the skybox water, and a grey box of haze with a hard upper edge stands on the horizon. From the water itself near the south wall (300,-3120) a hard change of tone is close by. This is the user's "skybox water doesn't match"; still there at the last look, about 21:00. Sure. `chk_z_isl`, `chk_z_air`, `chk_e_se`, `chk_m_air2`, `chk_i_wall`. `edge.cs` (Open Sea, water_far.vmat, GradientFog of the sky scene). From the beach at eye height it is good (`chk_e_beach`).
2. **Night: the skybox stays in daylight.** At 22:00 and 23:00 in the preview the land is dark, but sky, far islands and ranges are bright day. The skybox follows the hour only through `IronvaleSky.OnUpdate`, which does not run in the editor, so this may be the preview only. Open: must be looked at in the game before anyone calls it finished. `chk_n_beach_23`, `chk_nt_cave_22`, `chk_nt_mesa_22`. `edge.cs`, `ironvale_sky.csx`.
3. **Mine, upper exit (-761,-984,80): one sees through the portal.** Sky above the lintel and a slit with daylight beside the right post. The outer rock cap is a separate piece that does not meet the tunnel skin; 14 rays of 0.4 degree pass through. Sure. `chk_z_upexit`, `chk_mineupout`. `mine.cs`.
4. **Mine siding: a timber post stands in the middle of the track** at -686.0,-977.9,57.6 (8 cm from the centre line), and at -683.9,-978.5 the rock leaves only 23 cm. Sure by measurement, no close picture. `mine.cs`.
5. **Rock texture in mine and caves is still smeared.** Around the curve of walls and roof the pattern is pulled into swirls, close up it is blurred. Points 3 (caves) and 7/8 of the user's pictures are better (no hard tiles any more) but not solved. Sure for the look; whether finer texture levels load in the game is open. `chk_haul`, `chk_track1`, `chk_nt_mine_22`, `chk_coveout`. `mine.cs`, `caves.cs`, cave shader.
6. **Cave mouths look like grey lumps stuck on a tan cliff.** No gaps, but another colour and texture with a sharp border: sea cave (-378,-1050), both Blackpine mouths (-166,-673 and -203,-702), hermit's den (454,540), mine upper exit. At the sea cave the sand ends in straight edges on both sides (about -367,-1054 and -386,-1052). Loose flat boulders stick out of the den's front and one stands on end above the lower Blackpine mouth (-203,-699). Sure. `chk_covesea`, `chk_h_den`, `chk_h_spike`, `chk_g_pine2`. `caves.cs`.
7. **Sable Bay Road junction (797 to 806, -845 to -856): the edge of the asphalt hangs in the air.** The dark side of the road slab is open to view, about 0.3 m on the west side and more than 1 m at 806,-851. Sure. `chk_g_cove`. `cove.cs` (flare), ground from `world.cs`.
8. **Badlands west rim: a strip of green grass** lies behind the sand on the rim, seen looking west from -1255,-700 and -1240,-700. The desert country only starts again beyond it. Sure that it is there; whether the strip belongs to `world.cs` or `edge.cs` was not determined. `chk_z_bad`, `chk_e_bw`, `chk_m_bad2`.
9. **Splinter of cave rock sticks out of the ground beside the end of the Cove Footpath** at -368.7,-1054.4,10.2, about 0.5 m high, visible from the west only (one-sided). Sure. `chk_h_cliff`. `caves.cs` (Cove rock -27 -76).
10. **Flicker has to be repaired again:** 772 patches of 6 m with two surfaces less than 2.1 mm apart (259 Downtown Streets, 121 roads, 98 Downtown Civic), after the area scripts of today. The stricter test counts 30 parallel and 71 crossing places. Sure by measurement, not seen moving. `split_planes.cs` as the last step. Lists `.build/surface_fight.txt`, `.build/flicker_flat.txt`.
11. **Mesa Yard: the ground comes through the yard surface**, up to 15 cm, along x -930, y -811 to -798, and up to 10 cm along y -815.5. In the picture the yard simply ends in a wavy border there. Sure by measurement, mild to look at. `chk_g_mesa`. `badlands.cs`.
12. **Narrow places for the mine carts** (half a cart is 0.50 m): post at -741.3,-945.8 (0.33 m), posts at -820.1,-933.9 / -741.7,-974.3 / -832.0,-927.5 / -840.2,-923.9 / -800.5,-947.8 / -721.9,-980.4 (0.43 to 0.48 m). Sure by measurement. `chk_track1`. `mine.cs`.
13. **Mine main entrance: sand pokes through the tunnel floor** up to 33 cm at -810,-937, and 1.1 m through the rock cap at -747.5,-981,86. Likely. `.build/surface_poke.txt`. `mine.cs`, `holes_mine.json`.
14. **Kessler primary crusher: rock comes through the stone floor** up to 29 cm at 887,-308 and 886,-303. Likely (the picture `chk_g_crusher` looks acceptable). `quarry.cs`.
15. **Kessler Bench Trail ends at a chain-link fence without a gate** (1028,-164); the last 6 m of the trail lie behind it. Sure. `chk_g_fence`. `secrets.cs` or the route t_north in `world.cs`.
16. **A thin light line across the sea** at about y -1500, from the island and from 60 m up; probably the middle of the water sheet (-1510). Likely. `chk_i_topn`, `chk_w_dash3`. `edge.cs`.
17. **Land outside the north and east walls looks like camouflage:** large blotches of two greens. Seen from the high rims only. Sure. `chk_m_air3`, `chk_m_west`. `edge.cs`.
18. **Strand Street, crossing just ahead of -64,-880 (looking east): the double yellow line has a kink** where two lines overlap. Sure, small. `chk_r_strand_50`. `roads.cs` / `surfside.cs`.
19. **A trail post stands in the lane of Smugglers Track** at -308.4,-881.3. Likely. `camp.cs`.
20. **Sea bed: a ledge of up to 1.5 m** along y -1280 where the two grounds meet; only divers see it. Measured. `edge.cs`.
21. **A bush at the hidden cave exit** (-363.6,-924.9,35.2) hangs about 0.3 m above the rock. Likely. `caves.cs`.
22. **Hermit's den and caves: 90 broken tiny faces** in Dripstone and Foxfire (0.00 m2 each). Measured, not visible. `caves.cs`.

For the helpers at work, seen by the way: the mine still has bare letters (DANGER BAD GROUND at -718,-949, COPPERHEAD MINE 1908 at -812,-935); in the road tunnels the lamp bodies look dark blue although their light burns (`chk_r_haul_50`); many roofs have one texture repeat of 2.2 x 139 m (`.build/texture_stretch.txt`: Barn, Volunteer Hall, Farmhouse, Pier Pavilion and others), look at them close up.

## Found in order
- Walls: 15,144 rays outwards all round, from 20 m below zero to 1,490 m up: none gets out; nothing passes under them. Above 1,500 m they are open. Ground under all 264,131 points tested inside the walls.
- Corrow Lake: the ground closes round the whole water sheet (no rim point below 124 m, one single pool); 12 views all round show a clean shore. Cavern pool: no open rim either.
- Cove Footpath and Smugglers Track: a player-size box walks both ways without a stop. No steps any more.
- Rock skin of caves and mine: 763,200 rays from the passages find no hole except in the collapsed drift behind the barrier, which has no floor (-713,-949.5); not visible from the barrier (`chk_drift`).
- Passages: all cave routes and the main mine routes can be walked. The box stops at timber on the centre line of east drift (-657,-968), bypass on the way back (-706,-939), and at "crack" (-634.8,-966.6); there may be room beside it. Magazine drive, old heading, prospect and south prospect are shut by doors, planks or rubble, as it seems on purpose. "Cove from the sea" climbs 50 to 61 degrees at -382.8,-1050.8, so a swimmer may not get out of the water on that line.
- Carts and buffers stand on the rails. Terrain resource, collision and height file agree. 92,110 painted plants: none above the ground, none nearer than 1.8 m to a road edge, none found in a building.

## Not checked
- Nothing in play mode or in the baked scene: walking is a box trace, not the player controller; no car, no boat, no swimming, no second client.
- Skybox at night in the real game (see 2).
- See-through faces of buildings from outside: `see_through.py` needs data of a fresh bake; its lists are from this morning. Interiors only by chance.
- Doors: `.build/chk_doors.txt` lists 312 of 1,357 doors with a blocked or floorless side, but the test also counts furniture, open leaves, balconies and shutters. Six groups looked at in pictures showed no real fault; the rest is not sorted.
- Floating objects: 388 candidates in `.build/chk_float.txt`; six looked at, no fault among them. `stick.txt` (1,654 groups) not judged.
- 40 road and trail stops planned, 38 seen; night only at 9 places.
- Trees planted as models (streets, plazas): `tree_clear_check.cs` was not run.

Own scripts, all read-only: `tools/chk_*.cs`, `chk_*.py`.
