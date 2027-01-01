# Optimization plan (2026-12-29)

Made from files, outside the editor. **Counted** = read from the play scene of 18:36 and the compiled models and textures. **Estimated** = calculated with the renderer's own rules (`tools/opt_views.py`), without occlusion. Nothing here is a measured frame rate; the only measured ones are in `PERFORMANCE_REPORT.md`.

## 1. Two findings that change the picture

1. **The empty last level of the kit models does not work.** Seen in the engine on 29 Dec, 20:30 (private scene, `far_see.cs`, pictures in `.build/opt/see`): `case_books_tall` should vanish at 184 m in that test and was still drawn at 200 and 260 m; forced to its last level at 10 m it still shows its third one. Reason: the renderer clamps to the last level that holds a mesh (`gpu_driven_cull.slangh`, `MeshLod()`). It concerns 707 kit models and 9,459 objects of the 18:36 scene.
   **What works, seen in the same test:** a last level whose mesh lies in a hidden group: nothing is drawn, even when forced at 5 m. And a shell with an empty first level: nothing at 5, 100 and 225 m, there at 250 m (calculated: 240 m).
   **The distance factor was wrong, also in the first version of this plan:** metres = switch value / **1.72** at 1920 px width and 80 degrees, not / 3.4. `kit_far.py` therefore reaches twice as far as it says. All far scripts now use 1.72.
2. **Texture memory is almost only engine and Facepunch pictures.** 1,293 textures, 2,136 MB if all are loaded whole; our own are 16 MB of that. They are also 1,469 MB as files, so nearly the whole download.

What answers the user's wishes without scripts: the game's quality preset already changes our detail levels. **Low** halves every switch distance, doubles the size cull and caps textures at 1024; a 4K screen sees every level twice as far (`core/cfg/quality_profiles.json`). So the same levels give weak PCs less and strong PCs more.

"Hiding objects does not free video memory" is probably wrong for textures: the engine gives fine texture detail back when no drawn object asks for it (`Borealis.Backend.xml`, TextureStreamer). Not measured.

## 2. Where the cost is (counted)

Part = one object x one material: what must be culled and drawn. The engine joins equal parts, so parts are not the DrawCalls number.

| Kind | Objects | Parts | Triangles, nearest level | Parts at the farthest level |
|---|---|---|---|---|
| Kit props | 9,782 | 25,051 | 16.2 M | 23,943 |
| Engine props | 6,885 | 11,697 | 10.4 M | 10,149 |
| Structure (walls, roofs, floors) | 5,980 | 9,508 | 3.7 M | 9,508 |
| Plants placed as objects | 5,197 | 7,680 | 9.4 M | 6,122 |
| Sign letters | 838 | 838 | 0.7 M | 838 |
| Roads | 726 | 754 | 0.2 M | 754 |
| All | 29,408 | 55,528 | 40.6 M | 51,314 |

Not counted: terrain and about 75,000 clutter plants.

- Districts with most parts: Apartments 6,061; Downtown Streets 4,832; Halls 2,836; Medical 2,142; Birch Road 2,139; Harlan Flats 2,074; Alder Court 2,010. All districts: `python opt_count.py tables`.
- **Closed rooms hold 6,397 kit props (16,751 parts) and 3,112 engine props (5,996 parts)**: 41 % of all parts (measured by rays, glass counts as closed). 364 kit models stand only or almost only indoors.
- Lamps: 1,364 point and 4 spot lights, none with shadow, 1,053 lit by day. The engine has no distance fade for lights; from the pier 819 are in view, 743 of them over 250 m away. The 46 reflection probes are drawn once, not every frame.
- Sun shadow: 43,683 parts cast one, 15,013 of them props in closed rooms.
- Most triangles: `oak_tree_3` 4.3 M (569 uses), `beech_hedge_40x128` 2.3 M (432), `toilet_a` 0.76 M (84 x 9,006), `light_deep_s` 0.66 M, strip light 0.66 M, `lantern` 0.65 M, `shipping_container_06/04/03` 1.55 M together. Full lists of 30: `opt_count.py tables`, `opt_textures.py`.

## 3. What to run

One command does all of it: `python far_all.py`, after `bake.py` is finished. It reads the play scene and kit as they are then. Tested so far: the phases scan, open and build with all shells through the crash test (`far_all.py dry`, 7.1 minutes), and that `far_compile.cs` and `far_scene.cs` start. Not run: kit, patch, compile, check, scene, because they write into Assets or the play scene.

| # | Step | Time | Beside it |
|---|---|---|---|
| 1 | All area scripts, repairs, `split_planes.cs`; delete nothing yet | - | - |
| 2 | Copy `Assets/models/ironvale_kit`, `ironvale_living` and `ironvale` to `backups`; write `.build/hold.txt`; `SB_FIRST=1` | 2 min | - |
| 3 | `python bake.py` (runs seat_props, fountains, living and the save itself) | about 27 min last time | nothing in the editor |
| 4 | Optional: `python opt_measure.py run <client pid> before day` | about 5 min | nothing else on the card |
| 5 | `python far_all.py`: scan | 0.6 min | |
| | open: which rooms are closed | 1 min | |
| | build: shells in two Blenders, join, crash test | 5.6 min | **the kit patch and its compile run beside it**, 1,130 models, about 2 to 3 min |
| | patch: joined meshes, last levels, shell files | 1 min | |
| | compile: 460 shells, 6,700 baked parts | about 15 to 22 min (the last bakes did 350 to 400 a minute) | texture lists, reports: anything without the editor |
| | check: reads every compiled model back; stops before the scene if one is wrong | 0.5 min | |
| | scene: shells in, groups set, saved, compiled | 2 min | |
| 6 | `lifts_check.cs` in the play scene: 11 running, 6 closed, 0 faults | 1 min | |
| 7 | Look at one street, one tower and the air view while moving through 120 to 300 m; `opt_measure.py run <pid> after day` and `night`, `compare` | 15 min | |

From the end of `bake.py` to the ready play scene: about 26 to 33 minutes (measured 7.1, the rest calculated).

**If it stops:** each phase prints a line at least every 20 s (Blender shows the cell number) and stops with a message after 8 minutes without progress. Go on with `python far_all.py from <phase>`. Do not host the play scene between "patch" and the end of "scene": there, far buildings are missing. If it cannot be finished tonight: `python far_all.py off`.
**Every later bake** needs `far_all.py` again (`bake.py` makes a new play scene); then most models are unchanged and compile no second time.

What it does:

### A. Kit props really vanish
`far_patch.py kit write`. Last level = hidden group. Indoor pieces (80 % of their uses in closed rooms) from 45, 60 or 75 m by size, others from the distances `kit_far.py` meant (75 to 520 m). Where a piece goes early, its middle levels come earlier too (at 27 m or more). All models of the root "Elevators" and all `lift_*` are left alone.
Estimated: parts -21 %, triangles -10 %. Undo: `far_patch.py kit undo` (originals in `.build/opt/originals`).
New kit models made later: `kit_core.py` keeps its old ending for now. When everybody is finished, replace the three lines from `from kit_far import LINE, far` to `if gone: ...` at the end of `make()` with:
```python
    from far_patch import kit as end_level, reach   # last level: hidden group, because the renderer ignores an empty level
    pts = [q[0] for l in lods[0].tris.values() for t in l for q in t]; text = end_level(text, reach(name, max(max(q[i] for q in pts) - min(q[i] for q in pts) for i in range(3)) / U))
```
Until then `far_all.py` patches whatever is new. `kit_far.py write` must not be run any more.

### B. One mesh per material in baked models
906 models of the 18:36 bake; their parts fall from 3,636 to 2,145, also close by. Same triangles and area per material in 64 of 64 samples. Undo: delete these models and bake again.

### C. Far shells, the "zones" of the user's idea, without a script
From about 190 m (124 m at least) the buildings of a 40 m cell are replaced by one simple closed shell, and the real parts draw nothing.

| 18:36 scene | Real parts | Shell | Farther shell (from 480 m or more) |
|---|---|---|---|
| Triangles | 3,041,677 | 695,366 | 323,480 |
| Parts | about 10,000 | 674 | 403 |

- How it is made: only surfaces that see the outside stay (rays; what lies under the ground is left out), small trim goes, flat neighbours are joined, glass becomes dark and opaque, large walls get a dark back, all colours lie in one 256 px picture. One material for the whole map.
- Which level: distance to the **middle** of the object. Shell from D = 2 x (radius + 60 m): nearest wall at least 120 m away, 60 m in the Low preset. 4K: twice as far.
- No gaps: a real part goes only at D + its own distance from the shell's middle + 2 m. The shell lies 4 cm inside, so the real wall wins while both are drawn.
- Popping: a hard switch; the engine cross-fades only special materials. Must be judged by eye.
- Collision stays complete: it belongs to the real parts; shells have none.
- Doors are in the shell in closed position. The root "Elevators" is never merged, put into a shell or hidden. Models that are also used underground, in a lift or as a very large part are never hidden.
- Props, plants, letters and lit windows stay their own objects.
- `far_scene.cs` also sets the mesh groups of the saved renderers back to the default; with the old "all groups" the one hidden triangle would be drawn.

Estimated for A + C, 21 views: **parts -50 %, triangles -45 %**; Low preset -56 % and -53 %; 4K -36 % and -32 %. Whole map from high up: parts 11,322 to 4,294, triangles 4.1 to 1.5 M. City overview 14,429 to 5,685. Civic Avenue 15,830 to 7,716. Birch Road and Harlan village gain 3 to 7 % in parts. **Too optimistic in triangles:** today the engine simplifies single-level models itself while drawing.

### D. Later
- Textures (section 4): independent, and perhaps the most important on this 6 GB card: the only large effect ever measured here was memory over the budget (32 ms against 22 ms at Foundry Works).
- `toilet_a` (9,006 triangles, 84 uses) to `toilet_close`; `fire_extinguisher` (67 uses) to `extinguisher_wall`.
- Shadows of props in closed rooms: 15,013 of 43,683 shadow parts; an earlier try gave no measurable change.
- Zone script (`tools/far_zone.cs`, text only, never run) for engine props indoors: about 6 points more. It switches the drawn object, not the component, so nothing is saved, sent or copied to somebody who joins late. Lamps beyond 95 m are already switched off by the day and night script.

## 4. Textures: what to change

MB = loaded whole; the engine may hold less, so these are upper limits.

| Change | MB | Looks worse? |
|---|---|---|
| Replace 12 engine props by kit ones: `trolley` 26.7 (3 uses), `office_desk` 24.7 (5), `dentist_chair` 20 (3), `tv` 17.8 (19), `wheelbarrow` 17.3 (4), `street_cabinet_old` 13.3 (1), `wooden_crate` 13.3 (4), `plastic_chair` 13.3 (3), `star_bin` 11.3 (4), `fire_extinguisher` 11.3 (67), `tyre_with_rim` 10.7 (5), `street_cabinet_large` 6 (2) | 186 | Other shape; judge each |
| All 70 engine props used 5 times or less (includes most of the above) | 408 | Some have no kit twin |
| 35 building materials on 400 triangles or less by a similar one already in use, e.g. `decal_asphalt_patch_a` 13.3 (8 triangles), `floor_drain_a` 13.3, `floor_old_asphalt` 10.7, `tile_a` 10.7, `wooden_floor_chevron_a` 8.7, `concrete_ceiling` 8.7, `floor_rough_asphalt` 8.7 | 217 | Different pattern in a few rooms |
| Same picture under two names (33 pairs, e.g. `glass_a` in two folders) | 24.5 | No |
| 2048 to 1024 everywhere (what the Low preset does) | 1,081 | Yes, walls and floors close by. Not as a general step |

The first and third row together free about 400 MB and make the download smaller. Resizing a single engine picture needs our own copy of picture and material; replacing is simpler. Lists: `opt_textures.py`, `opt_rare.py`. On disk but unused by the scene: 8,929 own compiled models (223 MB) and 253 textures (231 MB, but the terrain's are among them: do not delete by this list). They are not in the upload, which follows references.

## 5. What was tested

- In the engine: the four detail level cases of section 1, by counting pixels.
- All 481 shells of the rehearsal and 225 patched models went through `test_letters.crashes()`: no crash. Weak proof: a model I spoiled on purpose did not crash either.
- Undo of the baked parts gives the original text back, 40 of 40.
- Shells of five cells (bank tower, apartments, Harbour Town, Sable Heights, Works East) rendered on the processor next to the real cell, from 60 m beyond the edge. Found and fixed: roofs of loose tiles vanished, windows showed the sky. Not looked at: the others, and no real shell in the game.

## 6. Measuring

1. Play scene hosted, second client joined with `-joinlocal ... -mcp`; 1920 x 1080, frame limit and vertical sync off, same preset, editor minimised, card below 75 C.
2. `python opt_measure.py run <client pid> warm` (thrown away), then `python opt_measure.py run <client pid> base day` and `... base night`. 15 views: streets, inside the bank tower, beach, suburb, works, woods, air, whole map.
3. The same with the host's pid (`base_host`).
4. After each step the same with a new label (`step1` ...), then `python opt_measure.py compare base step1`.
5. Read `limit` first: if the graphics card limits, triangles, memory and lamps count; if the processor limits, parts do. If the gain is under 0.3 ms, undo the step.
6. Once each with the Low and the High preset. Also note join time, and open a door from both sides.
`opt_measure.py` has not been run yet; its night mode calls the day and night script's `Preview`.

## 7. Not proved
- Every frame rate, and how much memory is freed by drawing less.
- How visible the switch at about 190 m is, and shells at night (their windows stay dark; the separate lit panes should cover that).
- Whether more levels cost processor time: the engine makes one batch per model, level and material.
- The counts are for the 18:36 scene; the works extension, casino, hidden rooms and elevators are not in it. The rule for 'Elevators' could not be tried yet, because that root is not in the present play scene: read 'elevator models left alone' in the log, it must not be 0.
