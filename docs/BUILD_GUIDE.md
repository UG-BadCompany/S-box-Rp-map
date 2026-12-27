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
Trees: `oak_tree_3`, `weed_tree_large`, `weed_tree_small`, pine shrubs. Never `tree_oak_*`. Avoid many live text objects.

## Saving assets
`lib.cs` installs every asset you name through `Mats` and `Models` into the project. Never use `Cloud.Load` on its own: such assets become error models after a restart.

## Acceptance
Judge your own renders from eye height (1.7 m), from a distance and inside. Reject and fix floating, clipping or z-fighting parts, stretched or wrongly scaled textures, blank walls, wrong-facing models, unlit interiors, and anything that looks like a plain box. Openings: doors at least 1.0 x 2.1 m clear, and stairs a player can climb.
Report honestly: files, what exists, what you checked and how, and what is still wrong.
