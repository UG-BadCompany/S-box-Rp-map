# Ironvale County: build guide for every contributor

The brief is `prompted.txt`. It is an EvoCity-inspired BuildRP map: realistic, separated regions, no cartoon look, no box buildings, no placeholders.

## How the map is built
- Scene: `scenes/ironvale_county.scene`, open in a live s&box editor shared by everybody.
- Each area is one C# build script in `tools/`, run from the `tools` folder: `python sb.py cs lib.cs <script>.cs`
- `lib.cs` (read it first) is joined in front and supplies `Mats`, `Models`, `Root`, `Face/Quad/Box/Extrude/IBeam/Bar`, `Flush`, `Put`, `Lamp`, `Ground`.
- **Metres in**, X east, Y north, Z up. `lib.cs` converts to inches. `Face` winding: counter-clockwise seen from outside.
- Every script starts by calling `Root("<its own name>")`, which deletes and recreates only that object. Re-running is safe.
- `python shoot.py name=x,y,z/pitch,yaw,roll` saves a real render to `docs/shots/name.png`. **Camera position is in inches** (metres x 39.37). Yaw 0 looks east, 90 north; positive pitch looks down. Then Read the PNG.
- `sb.py` serialises editor calls between agents. Never call `sbox-cli` directly.

## Hard rules
1. Edit only your own files. Never edit `lib.cs`, `sb.py`, `world.cs`, `roads.cs` or another agent's script; report what you need instead.
2. Never touch objects outside your own `Root`. Never save, close or switch the scene, enter play mode, or restart the editor. The lead saves.
3. Assets: only engine content (`addons/content/Assets`, local paths like `models/sbox/...`, `materials/sbox/...`) and the `facepunch.` cloud org (names in `docs/facepunch_catalog.json`; pass the bare name to `Mats`/`Models`). No community packages: many are ripped from commercial games. No web downloads.
4. No `*_dev` models: they are untextured grey placeholders. `vista_*` models are low-detail background shells with no collision, usable for distant dressing and parked vehicles only.
5. Check every API against `<engine>/bin/managed/Sandbox.Engine.xml`. Never guess.
6. Keep each script run under about 30 s. Honour `cancellationToken` in long loops.
7. Point lights: few, no shadows, sensible radius. Merge static geometry through `Flush` in groups of up to about 5000 faces, grouped spatially.

## Known facts
- `corrugated_wall_a_128`: 128x128 in panel (3.2512 m), spans local Y -64..64, Z 0..128, thickness along X 0..3. Sizes of 122 checked models: `docs/kit_bounds.json`.
- Asphalt `floor_asphalt_b` repeats at 4 m. Rough concrete `materials/sbox/wall/concrete_rough_a.vmat` at 3.2 m. Tint a `MeshComponent` through `Flush(tint:)`.
- Untested model orientation is the most common mistake. Render it and look.

## Level sites (terrain already flat here)
| Area | Centre x,y | Half size | Level z | Access |
|---|---|---|---|---|
| Industrial | 392, -44 | 84 x 46 | 36.5 | Foundry Gate road meets the south edge at 440, -88 (half-width 4.6) |
| Downtown block | -277, -135 | 42 x 36 | 43.0 | Foundry Street on the south, kerb line about y -176; Civic Avenue on the west, kerb line x -324.4 |
| Fernhollow | -850, 560 | 75 x 40 | 75.0 | Fernhollow Lane runs along y about 560 from x -760 to -918 (half-width 3.6) |
| Port Sable | 210, -915 | 80 x 70 | 12.2 | Dock Approach arrives from the north at 175, -858 (half-width 4.6). South of y -985 the ground falls into the sea (water 8.0, bed about -14) |
| Kessler pit floor | 985, -345 | 50 x 45 (flat to roughly radius 80) | 22.2 | Pit Ramp spirals down and lands at the east side, 1067, -341 (half-width 5.0) |
| Harlan farm | 70, 730 | 70 x 42 | 97.0 | Farm drive arrives from the north at 84, 766 (half-width 3.2); Orchard Road is along y about 800 |
| Mesa yard (Badlands) | -900, -770 | 65 x 45 | 59.5 | Mesa Yard Road arrives from the north at -900, -737 (half-width 4.0) |
| Corrow lakeside (Highlands) | 915, 600 | 45 x 24 | 143.5 | Lodge Road arrives from the west at 880, 605 (half-width 3.6); lake (level 124) lies to the north |
| Underground, city entrance | -195, -135 | 14 x 14 | 43.0 | Just north-east of Foundry Street |
| Underground, Foundry entrance | 262, -105 | 38 x 26 | 36.5 | North of Route 9 East |

Growth sites (flat, same rules): Alder Court -850,655 (75 x 38, z 75, street along y about 655); Birch Road -850,455 (75 x 38, z 75, street along y about 455); Works west 345,-235 (75 x 60, z 36.5) and Works east 515,-255 (55 x 60, z 36.5), both served by Works Road along y -235 from x 280 to 560; Harlan village -10,880 (70 x 40, z 97.5), Chapel Road runs north along x 0 from Orchard Road to y 908; Harbour Row -70,-905 (75 x 36, z 14.0), road from the coast road south to -65,-906.

## Downtown: sixteen blocks, all at z 43.0
Avenues (north-south, centre lines): Mill x -530, Capitol x -430, Civic x -330 (half-width 5.6), Union x -228, Exchange x -130.
Streets (east-west): Depot y 10, Canal y -90, Foundry (curves: y -222 at x -430, -190 at -330, -180 at -228 and -120; half-width 5.6), Market y -290, Granite y -390. All others are half-width 5.0. Exact points: `.build/roads.json`.

Blocks are named column+row: columns C1 (x -525..-435), C2 (-425..-335.6), C3 (-324.4..-233), C4 (-223..-135); rows R1 (y -85..5), R2 (Foundry..-95), R3 (-285..Foundry), R4 (-385..-295). Those are carriageway edges.
**The outer 4.5 m of every block is pavement and belongs to the streetscape agent (`dt_streets.cs`).** Pavement top is z 43.15. Building faces go on or behind that line, ground floors at 43.15 to 43.25, entrances level with the pavement.
Block C3R2 is the finished reference for quality. `downtown.cs` and `waterfront.cs` contain proven helpers for windows, shopfronts, doors, stairs, mouldings, trusses and signs: copy what you need into your own script instead of starting from nothing. Doors in `downtown.cs` open and close; use the same method.
Every building needs a purpose, a readable silhouette and at least an enterable ground floor. Give players **large, empty, lit indoor build spaces** with vehicle or wide-door access wherever the building type allows, and state their bounds. Upper floors that cannot be entered must show believable rooms or blinds, never a void.
Budget per block: about 45k faces, 500 objects and 14 lamps (no shadows). Merge static geometry with `Flush`, by floor or facade, so that hidden parts can be culled.

## Second wave: rich district, wilderness, secrets
Paved: Sable Heights Drive runs from Port Sable east along the coast up to the cliff plateau and ends at 1003,-850; Crest Lane goes north from 940,-850 to 928,-766.
Off-road trails are worn into the terrain itself (no road mesh; ids start with `t_` in `.build/roads.json`, half-width about 2.4 m, up to 17 % grade): Hollow Trail, Sinkhole Track, Old Ridge Trail (Foundry to Harlan over the mountains), Lakeshore Track, North Pass Trail, Eagle Trail, Blackpine Road (downtown to the coast through the forest), Copperhead Mine Road, Rattlesnake Loop, Smugglers Track, Kessler Bench Trail.

| Site | Centre x,y | Half size | Level z | Reached by |
|---|---|---|---|---|
| Sable Heights | 940, -840 | 95 x 85 | 68.0 | Sable Heights Drive, Crest Lane |
| Hollow (valley north of the suburbs) | -800, 935 | 42 x 34 | 80.8 | Hollow Trail |
| Sinkhole bowl | -513, 862 | 34 x 28 | 67.8 | Sinkhole Track |
| High bowl on the ridge | 430, 290 | 42 x 34 | 97.4 | Old Ridge Trail |
| North Pass valley behind the lake | 795, 1008 | 40 x 26 | 75.2 | North Pass Trail |
| Kessler bench | 960, -165 | 70 x 32 | 64.8 | Kessler Bench Trail |
| Eagle basin | 1045, 380 | 30 x 25 | 108.5 | Eagle Trail |
| Blackpine clearing | -130, -575 | 38 x 28 | 74.7 | Blackpine Road |

**Terrain openings:** agents told that they may dig use their own `tools/holes_<name>.json` (same format as `holes.json`), then run `python sb.py cs world.cs` once or twice, never more than needed. Heights do not change. Nobody edits another agent's holes file.
**Two scenes:** always work in `scenes/ironvale_county.scene`. `ironvale_play.scene` is generated by the lead: never open or edit it.
**Sharing the editor:** save your script after every step, get structures standing before detailing, and use few renders. The usage allowance is shared and limited.
Trees: `oak_tree_3`, `weed_tree_large`, `weed_tree_small`, pine shrubs. Beside lanes and in car parks `oak_tree_street_*`, on pavements and plazas `oak_tree_plaza_*` (KitPut, tools/kit_tree.py: clear trunk). Never `tree_oak_*`. Avoid many live text objects.

## Saving assets
`lib.cs` installs every asset you name through `Mats` and `Models` into the project. Never use `Cloud.Load` on its own: such assets become error models after a restart.

## Acceptance
Judge your own renders from eye height (1.7 m), from a distance and inside. Reject and fix floating, clipping or z-fighting parts, stretched or wrongly scaled textures, blank walls, wrong-facing models, unlit interiors, and anything that looks like a plain box. Openings: doors at least 1.0 x 2.1 m clear, and stairs a player can climb.
Report honestly: files, what exists, what you checked and how, and what is still wrong.

## Objects are models
Furniture, lights, boats, bikes, playground pieces, fountains and all other objects are custom models, never geometry made from faces. Rules, tools and the list are in `docs/KIT_GUIDE.md`; place them with `KitPut` and `KitAny` from `lib.cs`.

## Repairs: fit pieces, split planes, rebuild order

- **FitAll** (`tools/fitall.txt`) is a block in front of the last `return` of the area scripts. After building it sets ceiling lights on the ceiling (longer cord version if needed), wall pieces and extinguishers on the wall, turns open door leaves out of furniture by up to 36 degrees and removes twin plants. Change `fitall.txt`, then `python edit_repairs_a.py fitall` renews the block in the scripts listed there; never edit the copies.
- After a run of `dt_streets.cs`, `downtown.cs`, `heights.cs` or another downtown script: `python sb.py cs lib.cs fill_gaps.cs`.
- **split_planes.cs** moves the smaller of two faces in one plane 4 mm out, over the whole map, against flicker. It is always the last step, because a re-run of an area script undoes it there. It works in portions: repeat until it reports the end. Then `find_broken_faces.cs`.
- Which way a model looks: kit models face -y (yaw = direction + 90), most engine models +x. `security_light`, `aircon_unit_*_wall` and the wheeled bins face +y.
- `fire_extinguisher` has its back at +x of the model.

## Mountains (2026-12-29)
After building something new in the hills run `mountain_keep.cs` (with lib.cs), then `world.cs` (without), `cliffs.cs` and `nature.cs` (with). `world.cs` stops if `tools/mountain_keep.bin` is missing. Check with `site_check.py` and look at the portals.

## Models and the editor (2026-12-29)
- A single mesh of about 2,400 triangles and more can kill the model compiler and the editor with it: test new generated models with `test_letters.py` first, never delete files in Assets while the editor is open.
- Pictures only through `shoot.py` / `eye.py` (paced): many views in a row overfill the video memory and the device is lost.

## Hidden rooms and openings in the ground (2026-12-29)
- **Half-cell rule for `tools/holes_*.json`:** a cell whose centre c lies in the rectangle (centres at ...0.625 + n x 1.25) opens the ground from c to c + 1.25 m in x and in y, not around c. Work out the edges on that grid, cover all of it with floor, and check with `sec_holes.cs` (plan of ground, open, built).
- **Openings in finished buildings:** list the box in `tools/secret_cuts.json`. The block SecretCuts (`secret_cuts.txt`, put into area scripts by `edit_secret_cuts.py`) cuts it on every run; `python sb.py cs lib.cs sec_apply.cs` does it on the open scene. Close every edge with own geometry.
- **Height over a stair:** a player who climbs needs 1.83 m + the rise over 0.81 m + one riser above the step edges, and a level foot of 0.65 m before a low lintel. Floors on both sides of a low door must be level to 5 mm, otherwise the step-up hits the lintel.
- `secrets_more.cs` builds the root "Hidden Rooms"; walk tests: `sec_walk.cs` with `.build/sec_routes.json`.

## Elevators (2026-12-29)
- Everything stands under the root "Elevators": `python sb.py cs lib.cs lift_lib.cs lifts.cs`. Models: `kit_lift.py`, then `kit_lift_install.py` (tests each model, then copies it into Assets), then `compile_kit.cs`. The area scripts only leave the shaft open (`shafts` in dt_hotel and dt_finance) or a niche for a closed door.
- A new lift is one `BuildLift` line, a closed one a `DeadLift` line: same leaves, frame, panel and display, dark, with the OUT OF SERVICE plate. Never paint a lift door from faces.
- How it runs: each button is an engine button (Sandbox.Mapping.Button); its event OnTurnedOn holds a script stored inside the scene (no .csx file). The host runs it from the first press until the last request is served, in the fixed step; cab and leaves are network objects. At rest none of our code runs.
- Such event scripts can wait only with `await legacyEvent.Delay( seconds )` ("legacy": true), know no `this`, and cannot wait inside foreach. A callback set on `OnComponentFixedUpdate` lives only as long as the script that set it is still waiting.
- After a change: `lifts_fit.cs` (does it fit, can a player walk in), `lifts_check.cs` (buttons and references; also on the play scene after each bake), `lifts_bench.cs` and `lifts_bench_b.cs` with lib.cs and lift_lib.cs (rides in a private scene).

## Parked cars (2026-12-29)
Area scripts may still put down the engine's `vista_*` background vehicles. `python sb.py cs lib.cs swap_cars.cs` turns them all into kit cars (`kit_cars.py`) in place, under a second: run it after the LAST area script and before `split_planes.cs`, and again after any later area script. It checks all its models first and changes nothing if one is missing. Then `swap_cars_check.cs` tells whether a car shuts a way. Hidden Places have wrecks of their own (`kit_wrecks.py`, set by `wrecks_set.cs` after `secrets.cs`).

## After every bake: far shells and night windows (2026-12-30)
Order: `bake.py`, then `far_all.py` (`.build/hold.txt` must exist, nobody else in the editor), then `water_play.cs`, `save_play.cs`, `compile_play.cs`, `lifts_check.cs`.
- `far_all.py` phases: scan open build kit patch compile check scene **windows**. After a stop: `python far_all.py from <phase>`. All details: `docs/OPTIMIZATION_PLAN.md`.
- **windows** (`far_windows.py`) hangs glowing panes and soft light pools before the far shells, because the shells cover the real lit windows. It reads the glass in the MASTER (opens it if needed, changes nothing), makes one model per 40 m cell and time group in Blender, puts them under the root "Far Windows" in the play scene and joins them to the end of the lists of IronvaleDayNight. Alone and repeatable: `python far_windows.py`; out again: `python far_windows.py off`.
- They show from exactly the distance of the cell's shell and only at night. Look and hours are those of the same window close by, read from the play scene file: a painted room takes the look and circuit of its near pane (none: dark), a real room the tint, brightness and circuit of the lamps behind the glass. Colours: `ROOMS`, `GLASS`, `POOL` in `far_windows.py`; most sheets allowed: `BUDGET` in `far_windows_make.py`. Numbers without the editor: `python far_windows.py try`.
- `python far_windows.py make early install` lets windows start at 100 m, because real lamps end at 95 m and shells begin at 134 m or more; not yet looked at in the game.
- After `living.cs` in the master everything from the bake on must run again: the windows are joined to its lists.
- Pictures of the play scene at an hour without play mode: `python far_windows_look.py 21 name=x,y,z/pitch,yaw`. A changed picture under an old file name keeps showing the old one in the open editor: give it a new name.

## Mirrors over wash basins (2026-12-30)
`python sb.py cs lib.cs mirrors.cs` hangs a mirror over every basin that has none, under the root "Basin Mirrors" (it touches no other root). Run it after the last area script, again after any later one that moves a basin; no split_planes needed for it, it has no faces. It measures the wall with rays, keeps clear of windows, shelves, lamps and door leaves, and lists the places it leaves out. `.build/mirrors_mode.txt` with `dry` = only count. Which models hang where: the table `styles` in the script. Check: `mirrors_check.cs`, pictures: `mirrors_look.py`. Models: `kit_mirrors.py`, then `kit_mirrors_install.py`, then `compile_kit.cs`.

## Green oaks (2026-12-30)
The engine's oak leaf material shines white against the sun. `python sb.py cs leaf_light.cs` puts one object "Leaf Light" into the open scene; its component (Assets/scripts/ironvale_leaves.csx) makes the leaves matt on every player's computer. The editor itself goes on showing white leaves. Script components know no `Application`: test their methods in the editor. A .vmat cannot use a compiled .vtex as input.

## Lamps and shadows (2026-12-30, evening)
- **After the last area script:** `python lamps_all.py living` = `lamp_add.cs` (rooms with a glowing lamp but no light get a small one, root "Room Lamps"), `lamp_leaks.cs` (rays from every lamp: own room, other rooms, outside), `lamp_table.py` (plan), `lamp_fix.cs` (radius fitted to the room; tag `lamp_fitted`, old values in `.build/lamp_fix_old.txt`, `lamp_fix_mode.txt` with `undo` puts them back), `living.cs`, `living_saved.cs`. Numbers per room: `lamp_rooms.cs`.
- Lamps under the ground burn only for eyes below it or at a way down (`LightRoof`, `WayMins`): that keeps them from painting the street. Room lamps have their own limit (24 within 34 m); all others 64 as before. Spot lights are in the lists too.
- **ShadowBias of the sun stays 0 in the scene.** The day script sets it on each computer: .008 and more outdoors (no saw-tooth patches on hills), -.003 under a roof (no sunlight along the ceiling). A fixed value cannot do both.
- **Cinema panel:** keys are engine buttons in mode Continuous; the script reads `PlayerController.Pressed`. A key's collision must stand in front of the panel's: `cinema_check.cs` (master and play scene, 0 wrong). Test in the game: `cinema_press.cs`, steps in its head.
