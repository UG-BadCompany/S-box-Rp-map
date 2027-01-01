# Stutters on the first drive through the city (30 Dec 2026, files only)

Nothing here was tried in the game. **Measured** = from saved game captures and logs. **Calculated** = from the play scene of 10:12, the compiled models and the engine's own code. **Guess** = marked so.

## 1. Correction: the video memory was over budget because of the test
The report of 30 Dec, morning, named video memory as the likely cause. That was wrong for normal play.
- `stutter_run.py` added a second camera while the player's own camera apparently went on drawing (concluded from three full-size views in the snapshot). The engine keeps its drawing buffers per view.
- Measured, log of 10:35: all six "budget exceeded" messages come within about 4 s of the test's second camera taking a picture (`dim_*.png`).
- Measured, logs from 10:45 to 11:58 with the player's camera: no such message, including a tour of about 20 places at 10:46 to 10:52.
- Measured with one camera, without Sandbox (`update2_day.json`): 2.4 GB on Civic Avenue.
- So the runs `before*` and `old_first` (1 to 26 FPS) are not valid as player experience. The older run with one camera stays the reference: first pass 24 FPS, second 58 (slowest 1 %).
- Not known: the peak on the first drive with one camera in Sandbox.

## 2. What fills the engine's buffers
The engine keeps one record for every object x mesh part x **detail level**, near or far, seen or not (`borealis_resident_cull_cs.shader`: a mesh sits in the batch of each of its levels).

| Group (calculated) | Objects | Records | Share | Vertices of all copies |
|---|---|---|---|---|
| Painted plants | 92,604 | 469,142 | 73 % | 511.9 M |
| Own kit props | 13,580 | 111,099 | 17 % | 39.1 M |
| Engine props | 11,335 | 48,068 | 7 % | 35.8 M |
| Walls, roofs, roads | 7,017 | 15,314 | 2 % | 6.7 M |
| Letters | 906 | 1,216 | 0.2 % | 1.0 M |
| Far shells | 476 | 989 | 0.2 % | 2.6 M |
| **Sum** | 125,918 | 645,828 | | 597.0 M |

Largest: oak_tree_3 (17,977 copies, 8 records and 16,267 vertices each) = 143,816 records and 292 M vertices, half of everything. 5,249 of them are only 2 to 4 m high and stand in as bushes. Grass clumps: 114,102 records.

| Buffer | Measured (two cameras) | What sets its size | Check by calculation |
|---|---|---|---|
| Cull regions | 1,548 MB, 14 pieces, most of 128 MB | records x passes x views, rounded up to a power of two, several frames in flight | formula read, sum not recalculated |
| Visibility mask | 640 MB = 5 views x 128 MB | 1 bit per vertex of every copy, doubling, at most 128 MB | 597 M vertices: at the maximum |
| Resident plan | 403 MB = 12 x 33.4 MB | 56.5 bytes per record, per kind of pass | 34.8 MB |
| Transforms | 195 MB, 9 pieces of 8.07 MB | 64 bytes per object | 8.06 MB |
| Vertex and index pages | 440 MB | the models themselves, shared by all copies | - |
| Textures | 664 MB, 505 MB of them High Roller Casino | - | - |

Therefore shared far meshes, smaller vertex formats and the window sheets gain little: that part is small. The 1,014 window sheets are switched off by day. Collision meshes: not among the named video memory buffers.

## 3. What the main thread did in the first 10.6 s
Measured once (`prof_first.json`), while the map was still finishing its load and with two cameras for part of it:

| Work | Time |
|---|---|
| Waiting for the render thread (4 times) | 1,891 ms |
| **46 reflection probes taking their pictures** | **1,863 ms, up to 115 ms each** |
| Moving object data to the card (World Write) | 1,097 ms |
| Building the records' buckets | 588 ms |
| `IronvaleLeaves` setting up all trees again | 411 ms in one frame |

All 46 probes are underground (tunnels 23, mine 15, caves 8). Nobody in the city sees them, but every player pays for them after joining.

## 4. Three measures, best first

| | Measure | Gain | Risk | Effort |
|---|---|---|---|---|
| 1 | Probes sleep until the player is near. **Prepared.** | up to 1.9 s of main thread work gone from the first seconds (measured cost; the saving is not measured) | low: no scene change and no bake; without the script all stays as now. A short hitch (up to 115 ms) when entering a tunnel for the first time | small |
| 2 | Lighter painted oaks: own trees in the way of `kit_tree.py` (about 4,200 vertices, 5 records) and an own low bush (about 900 vertices, 4 records) | calculated: records 645,828 to 586,648 (-9 %), vertices 597 M to 363 M, mask 128 to 68 MB per view. Effect on stutters: guess, small to medium; helps cards with little memory | medium: the look of the forests, needs approval by picture | large: `kit_tree.py`, `kit_tree_install.py`, `nature.cs` (only the model by name, so that places stay), bake |
| 3 | Two detail levels instead of up to five for the 529 kit models that stand (almost) only in closed rooms | calculated: 66,974 to 29,113 records (-6 % of all) | low to medium: visible switching in large rooms | medium: `far_patch.py`, then `far_all.py` |

Guess: the rest of the first-pass stutter is the engine loading textures and preparing shaders as they come into view. The files do not show how large that part is, and a loading camera would be the wrong cure: a second camera is what overfilled the memory.

## 5. Prepared: measure 1
In `backups\20261230_stutter\`:
- `ironvale_water.csx`: replaces `ironvale_county/Assets/scripts/ironvale_water.csx`. The probes go to sleep at the start; one wakes when the player is within 15 m beside and 2.5 m above or below its room, one at a time, and stays awake. Switched off, it wakes them all. No new property.
- `stutter_run.py`: replaces `tools/stutter_run.py`; only one camera draws during the run.
- `count_records.py`: makes the table in section 2 again (run it with `PYTHONPATH` set to `tools`).
- `ironvale_water_before.csx.txt`: the live version.

Checked: compiles as C# against the engine's libraries with 0 errors; the names of all 46 probes match. Not checked: that the game accepts the script, that switching off at the start comes before the pictures are taken, and how entering a tunnel looks.

## 6. Measuring plan, one game slot of about 15 minutes
1. Set `PUB` in `item_test.py` to `20261230_release_update2` (its `back` still restores the first release).
2. Live scripts, new `stutter_run.py`: fresh start, `python stutter_run.py a1`, then `a1_second`. Close, start again: `a2`. Start each run at the same time after "has joined the game".
3. Copy the new `ironvale_water.csx` into the Workshop item's `scripts` folder, fresh start, `b1`, `b1_second`; again `b2`.
4. In `sbox.log`: no exception from IronvaleWater, no "budget exceeded".
5. `Asleep()` of the component: about 46 at the spawn, fewer in a tunnel. Look at a tunnel and a mine picture before and after.
6. `python item_test.py back`, then `check`.

Keep measure 1 if both b runs lose clearly less time (`lost_ms`, `over50`) than both a runs. If they are equal, the probes were not what players feel, and the next step is `profiler_capture` (10 s at most) during a one-camera run, before anybody rebuilds the forests.
