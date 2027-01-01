# Map fix list (user, from 30 Dec 2026, 14:30)

The user reports many issues with the published map and sends screenshots. Collect first, then fix together, one upload. GitHub is on hold.

1. ALL TEXT must be custom signs, not bare text. Go through every text on the map (shop names, door plates, street and direction signs, notices) and replace it with real sign models.
2. MANY LIGHT ISSUES (details and screenshots to come). Check every area by day and at night in the real game: rooms too dark or too bright, light through walls, lamps without light, light without a lamp, flicker, lamps switching while walking.

Pictures: docs/shots/user_fix_1230/NUMBER. The user's words are the measure; "that's just some of the issues, there is a lot".

## Caves and mine
3. ALL caves: stretched, smeared, patchy textures with hard edges between rock, gravel and sand (7, 8, 18, 20, 21). Even texture size, real blending between materials.
4. Mine: blue-green copper ore stands as square tiles on the rock (19). Real veins with soft blending instead.
5. Mine: rails do not connect, pieces end, cross or are offset in height (13, 14, 17). One continuous track with proper bends and switches.
6. Mine: random "spray tool" (18) = our rock drill standing in the open with a loose hose. Remove it.
7. Mine texts "DANGER BAD GROUND", "STOPE - BY-PASS / LOWER LEVEL / DAYLIGHT" (15, 16): bare letters wider than the boards. Real signs, see 1.
8. Cave entrances do not join the ground, gaps with sky or water behind (6, 9, 11). Close them, let rock and terrain run into each other.
9. Cave mouth at the beach: posts cut by patches of floor, hard sand and gravel plates (20, 21).
10. Stairway to and from the sea cave (11, 12): long steep block steps down the cliff, looks bad. Rebuild naturally (the user said before: no cliff stairs to beaches).
11. Water in or at a cave: visible straight seam and lighter triangle in the water (10).

## Buildings
12. Farmhouse: front roof slope missing, one sees into the rooms from above (5). Look for the same fault on ALL houses.
13. ALL elevators: surface missing at the sides of the doors, looking out one sees through slits (2).
14. Theater: the control stand does not work for him and looks horrible. Replace it by a control panel on the wall. Find out WHY it did not work.
15. Curtains in the buildings look bad: better models, everywhere.

## Light
16. The night club's coloured light shines up through the ground and paints the hall's outside wall pink and blue (3). Check every underground lamp for that.
See also 2.

## Roads and world
17. A guard rail blocks a dirt road that joins the main road (4). Open it; look for the same everywhere.
18. EDGE OF THE WORLD: one can fall off the side of the map. Barrier all round, over land and sea, also for vehicles and for flying low.
To 14, the user: NOTHING AT ALL happens when he presses the buttons. Our tests called the script directly (Ask) and never pressed the real button with E, so the way from the key to the script is unproven. Check with a real key press in Sandbox: does the engine's Button take the press (IsOn), does Feel() see it (hall box, camera distance 160, angle .9, AutoReset .3 s against the checks), as host and as a joined player, with a tool in the hand.

36. (user, 30 Dec evening) LAKE: at one corner of Corrow Lake the water cuts through the land. Check the whole shore; also the cavern pool.
37. Badlands backdrop must match the real Badlands; skybox must blend with the main world by day and night; islands and far ranges in a real 3D skybox, first island real and reachable (done in edge.cs, to be checked in the game).
38. Same update also gets: arcade machines (Workshop 3866894407), night club, fight club, gun store, gun range, day/night commands, Ferris wheel spot.
