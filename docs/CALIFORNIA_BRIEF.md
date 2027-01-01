# Sable Beach: California beach town with Hawaiian touches (shared brief)

The user wants "a true beach town", "California Beach town style or Hawaii style", with "a true looking beach". The town on this coast was built as an English harbour village (brick terraces, tarred net lofts, beach huts, slate roofs). It must now read at first glance as a Southern California beach town (Santa Monica, Venice, Huntington, Encinitas) with Hawaiian accents. Realistic, not cartoon. Fictional names only: no real brands, places or logos.

Read `docs/BUILD_GUIDE.md` and `tools/lib.cs` first; all hard rules there apply. Metres, X east, Y north, sea level 8.0, sea to the south.

## Look
- **Walls:** white, cream, sand and pale coral stucco; painted board bungalows in sea-foam, sky blue, butter yellow, coral. No red brick terraces, no grey stone, no tarred boards, no slate.
- **Roofs:** Spanish/Mission terracotta barrel tile (low pitch), flat roofs behind parapets with a stepped or curved Mission outline, low craftsman gables with deep eaves and exposed rafter tails. No tall chimneys, no steep black roofs.
- **Hawaiian accents, about one building in five:** broad double-pitched hip roofs, deep lanais, lava-rock bases and garden walls, thatch on bars and shade huts, carved timber posts, surf and hibiscus murals.
- **Details:** arches and arcades, dark timber balconies and lintels, wrought-iron lamps, roll-up shopfronts, striped awnings, neon-style signs (emissive tubes), surfboard racks, roof decks, outdoor showers, bike racks, low stucco walls or white pickets, gravel gardens.
- **Street:** wide pale concrete sidewalks, palms in tree wells, US signs, yellow centre lines, red kerbs, parking bays.
- **Palms:** agent "palms" makes and places them. Do not build your own. Leave tree wells and lawns clear.

## Layout
| Zone | Extent (x; y) | Level | Owner |
|---|---|---|---|
| West town: Harbour Row middle | -100..64; -941..-862 | YARD in the scripts, about 14 | `harbour.cs` |
| West town: hotel, arcade, shops, civic row, promenade, Strand Street | -205..74; -941..-862 | about 14 | `harbour2.cs` |
| Beach, pier, lighthouse | -260..300; south of -941 | sand | `beach.cs` |
| Marina yard, slipway, chandlery | 92..126; -1046..-850 | 12.3 | leave alone |
| East town "Surfside" (new, the old port site, empty flat ground) | 128..290; -941..-846 | 12.2 | `surfside.cs` |
| Grassy bluff | 290..345 | up to 26 | terrain only |
| Port Sable (moved) | 363..523 | 12.3 | done, leave alone |

Roads already built (carriageway half-width): Strand Street (3.6), Harbour Row road at x -62 (3.6), Palm Avenue x 175 from y -820 to -924 (4.6), Surfside Drive y -888 from x 175 to 286 (3.6), Marina road x 118..124. Sable Heights Drive passes the north edge at y -825 to -830; the port road leaves it at 235,-829 and runs along y -843 to -850 for x 275..400.

The beach is one long sweep from the lighthouse to x 300, waterline at about y -1000 (west -1046, east -1008). From the town edge (y -941, z about 12.4) it slopes gently to the sea. Read the ground with `Ground( x, y )`.

A continuous beachfront walk links everything: the promenade (y about -937, x -198..74, z 14.2), then the beach agent's path east to x 126, then Surfside's Ocean Front Walk (y -941..-932, x 128..290, z 12.3).

## One living place (the user's words: "Everything we do needs to blend in and look like a true living world, not just random crap thrown around")
This outranks any item list you were given: leave an item out rather than place it without a reason.
- **Every object has a reason and an owner.** Boards stand by the rental shop, towels lie with an umbrella and a bag, bikes are in the rack by a door, bins stand where people eat. Nothing is scattered by random numbers alone, and nothing stands alone in the open.
- **Everything is connected.** Every door has a path to a sidewalk, every sidewalk leads somewhere, every parking lot has an entrance and a walk to what it serves. No road, path or kerb simply stops.
- **Edges blend.** Sand drifts over the edge of paving, planting softens walls and lot lines, paving meets its neighbour at the same height. No hard squares of ground, and no bare lawn between buildings: make it a yard, patio, alley, planting bed or parking.
- **One town.** Shared sidewalk colour, kerb height, lamp type, sign family and a limited palette. Neighbours differ in detail, not in style. Look at what stands beside your area and match it.
- **Signs of life and age.** Light wear, sun-faded paint, sand on steps, menus, open shutters, lived-in porches, back-of-house bins and meters. Busy near the pier and shops, quieter towards the houses and the ends of the beach.
- **Composition.** Vary heights and gaps, keep views from the streets to the sea, and leave calm open sand.
- **Last check:** walk your area in eye-level renders, including its borders with the neighbouring areas, and ask of each thing "why is this here?". Remove what has no answer.

## More beachy (the user, after seeing renders: "The beach town needs to be more beachy")
The beach must be felt on every street, not only on the sand:
- **Sand comes into town.** The lead is turning the ground across the town and Surfside from olive grass into pale sand with patches of dune grass. Do not cover it with lawn. Let sand lie in thin drifts on sidewalk edges, steps, porches and alley corners.
- **Bright and sun-bleached.** White, sand and faded pastels first; weathered pale timber; turquoise, coral and yellow as accents. Dark asphalt, dark timber and grey concrete stay rare. Front yards are sand, shells, driftwood, rope-and-post fences and beach planting.
- **Buildings open to the sea.** Decks, lanais, roof terraces, wide folding openings, walk-up counters, shade sails and thatch on the sea side. The low white wall must not hide the sea from the walk; add wide openings and ramps down to the sand.
- **Beach life beside its place:** surfboards against a house wall, wetsuits on a rail, a rinse shower at each beach access, cruisers with board racks, a cooler on a porch, beach chairs on a deck.
- **From every street end you see sand, palms or water.** Boardwalk timber or pale concrete leads to the beach at each one.
- This does not cancel "One living place": same reasons, same groups, same open calm sand.

## One white boardwalk (the user: "the board walk is two different colors why? use the white color")
This replaces every earlier line about boards, slabs and mats on the walk.
- The whole beachfront walk is ONE boardwalk of white boards: from the promenade's west end (x -198) past Harbour Row, the shops, the beach link and the marina to the end of Surfside's Ocean Front Walk (x 290). Full width from the seat wall to the bike path (y -940.6 to -937.3 on the promenade), no slabs, gravel or grey paving in between, no change of colour, board width or direction at any seam between two scripts.
- Copy `Planks` from `harbour2.cs` with its styles `board1`, `board2` and `palet` and its material exactly. Boards lie across the walk, 0.30 m wide.
- The pier deck, dune boardwalk, beach mats, ramps and steps down to the sand use the same white boards.
- The bike path keeps one colour for its whole length too: sidewalk concrete tinted (.32, .66, .62) with the white edge lines, also across the beach link and the marina, never plain grey.
- Sand may drift over the edges, but the boards underneath stay white.
## Street standard (set by agent "strand", `harbour2.cs`; copy these exactly)
- **Sidewalk:** `materials/sbox/wall/concrete_painted_a.vmat`, repeat 3.25 m, tint (.93, .96, 1), in slabs of about 2.5 to 3 m with 12 mm open joints. Top at z 14.20 in the west town (level with ground floors); in Surfside at that area's own floor level.
- **Kerb:** 0.16 m wide, same material, tint (.8, .8, .8), top level with the sidewalk, 0.10 to 0.14 m above the road. Red kerb (.8, .12, .08) only at crossings, hydrants and the fire station.
- **Seat wall at the beach:** white stucco (`plasterbark`, tint (1, .97, .91)), 0.40 m thick, 0.45 m high, pale cap, plus one thin white steel rail at 0.95 m on the sea side for fall protection. It never hides the sea.
- **Ocean front strips (north from the wall at y -941):** walkers y -940.6 to -937.3 (white boards everywhere, see "One white boardwalk"), lamps and benches at y about -937.9 on the boards, bike path 2.4 m wide y -937.3 to -934.9, then terraces.
- **Bike path:** sidewalk concrete tinted (.32, .66, .62), 10 cm white edge lines, yellow dashes (.95, .7, .1) of 1 m every 3 m down the middle.
- **Lamp:** white standard 4.3 m high with two globes on a cross arm, merged geometry, no model. Function `Globes( x, y, dx, dy, lit )` in `harbour2.cs` ((dx, dy) is the arm direction). About 25 m apart, only every second one with a real light.
- **Signs:** street names are white capitals on green blades (.02, .3, .16) on a galvanised pole. Shop names are stroke letters (`Letters`, painted or neon tube), not TextRenderers. "LOT n / FOR LEASE" boards are white with navy letters.
- **Shared palette:** white stucco (1, .97, .91), sand (.86, .74, .56), coral (.95, .52, .43), turquoise (.2, .66, .66), sea-foam (.6, .84, .74), sky (.52, .74, .88), butter (.82, .74, .45), weathered timber pale, dark timber only as a thin accent. Terracotta barrel tile: `ClayRoof` in `harbour2.cs`, `floor_pavement_tile_a` tinted (1, .5, .32).
- **Yards:** sand, shells and beach planting behind rope-and-post fences or white pickets 0.95 m high. No bare lawn between buildings.
- **Leftover ground, who does what (strand's split):** agent "strand" fills x -205..-70 (whole depth), and x 4..74 from y -929 north to Strand Street. Agent "row" fills x -58..4, y -905..-887, and everything beside Harbour Row. The ocean front strips above continue unbroken across x -108..4 (row). East end: the walk is open to the sand at x 67..74, y -940.6 for the beach boardwalk. New ramps lie against the sea face of the wall at x -189..-177 and x 50..62.
## Rules for this job
1. Edit only the file(s) you own. Originals are in `backups/20261227_before_california/tools`.
2. The editor is shared with four other agents and another session. `sb.py` queues calls. Keep each editor run under 30 s; rebuild only the part you are working on (`.build/<name>_only.txt` in the harbour and beach scripts), then do one full run at the end and delete that txt file.
3. Never run `world.cs`, `roads.cs`, `nature.cs`, `ambience.cs`, `save.cs`, `bake.py`, never enter play mode, never touch x > 700 (another session is rebuilding the bay there).
4. **Performance matters:** this coast ran at 15 to 18 fps looking inland from the beach. End with no more objects and lamps than your script had before (new script: at most 450 objects, 14 lamps, 45k faces). Prefer merged geometry through `Flush` to separate props. No furniture where nobody can see it. Few TextRenderers.
5. Every building: a purpose, an enterable ground floor, doors that open (use the existing hinge helper), climbable stairs, no floating, clipping or z-fighting parts. Keep existing routes walkable: the pier (x -140), central steps (-62,-941), hotel door (-159,-929), town hall door (-137.8,-874), Strand Street (y -880).
6. Check your own work with real renders (`python eye.py`, `python shoot.py`; prefix names with your agent name) from eye height, from the beach looking inland, and inside. Look at them and fix what is wrong.
7. After your full run: `python sb.py cs find_broken_faces.cs`; fix any under your root.
8. Work quickly without skipping checks: run independent file work and read-only checks in parallel, split slow commands, and keep checking scripts to about a minute.
9. Do not start further agents.
10. Report: files, what exists, how it was checked, objects/lamps/faces before and after, and what is still wrong. Be honest about anything not checked.
