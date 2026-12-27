# Status (2026-12-27)

| Area | Script | State |
|---|---|---|
| Terrain, roads, tunnels, water, sun | world.cs, roads.cs | Done |
| Plants, Blackpine forest | nature.cs | Done; re-run after any new area |
| Area sounds | ambience.cs | Zones tested; not listened to |
| Downtown (16 blocks) | downtown.cs, dt_*.cs | Accepted |
| Port Sable, Kessler Quarry, Underground | waterfront.cs, quarry.cs, underground.cs | Accepted |
| Badlands, Corrow Highlands, Foundry yard | badlands.cs, highlands.cs, industrial.cs | Accepted on renders |
| Foundry Works | industrial2.cs | Accepted |
| Fernhollow, Alder Court, Birch Road | suburbs.cs, suburbs2.cs, suburbs3.cs | Accepted; test Alder Court's raised patio-door tracks |
| Harlan Flats and village | rural.cs, village.cs | Accepted |
| Lake cabins, Sable Heights, hidden places | lake.cs, heights.cs, secrets.cs | Accepted |
| Copperhead Mine | mine.cs | Being fixed: portal and two carts stop a real walker |
| Caves | caves.cs | Being fixed: swimmers catch on a ledge at the cove mouth |
| Works East, Harbour Row | works_east.cs, harbour.cs | Being built |

Broken surfaces (red outlines in the editor's Mapping tool): run `python sb.py cs find_broken_faces.cs` before every bake. Repair with `mend_scene.cs`, then `fill_gaps.cs` last (both after lib.cs). Root "Gap Fill" belongs to the latter.

The three hand-drawn "Block" objects were deleted on 2026-12-27 at the user's request; a copy is in `backups/20261227_1008_with_hand_drawn_blocks`.

## Next
1. When the four running jobs finish: review, `nature.cs`, `ambience.cs`, save, `python bake.py`.
2. `walk_routes.py`, then `walk_test.cs` in play mode (30 of 34 routes passed on 2026-12-27; the other four are listed above).
3. Video memory (see PERFORMANCE_REPORT.md), measured on a cool card without the editor if possible.
4. Look at the lights at night. The sun is fixed at daytime.

## Not tested
Driving a vehicle, ladders, reverb and sounds by ear, more than two players, player-built props, dedicated server.

## Commands (from tools/)
Save `python sb.py cs save.cs`; cameras in metres `python eye.py name=x,y,yaw`; did finished sites move after a terrain change `python site_check.py`; audit `python audit_table.py`.
