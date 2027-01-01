# Performance report

## Fourth build, in the real game with the editor closed (2026-12-30, 04:10 to 04:21)
Method: `tools/true_test.py` (a server without graphics loads the project from disk, the real game joins it), then `tools/opt_measure.py`, 15 views, 1920 x 1080 window, one warm-up round, middle of three samples. Machine: i5-12500H, 32 GB RAM, RTX 4050 Laptop. One player connection, no vehicles; 11 test pawns stood in the elevators during the night round. The game's frame limit was 60 (`fps_max`), so real reserves show in the frame times.
"Before" is the build of 29 December in a second client WITH the editor on the same graphics card, so part of the gain in FPS comes from the closed editor. The draw calls do not depend on that.

| View | FPS before | FPS now | Draws before | Draws now | GPU ms now | CPU ms now | Video MB |
|---|---|---|---|---|---|---|---|
| Union Square | 58 | 60 | 13,329 | 6,767 | 5.7 | 3.6 | 2755 |
| Civic Avenue | 54 | 60 | 19,027 | 11,130 | 6.1 | 3.6 | 2312 |
| Foundry St bank | 34 | 60 | 21,562 | 8,613 | 6.0 | 2.8 | 2321 |
| Bank tower inside | 41 | 60 | 15,432 | 9,454 | 5.6 | 4.0 | 2214 |
| Town Beach | 39 | 60 | 25,539 | 8,890 | 5.7 | 4.9 | 2200 |
| Pier | 22 | 60 | 49,700 | 15,295 | 7.6 | 4.5 | 3246 |
| Sable Heights | 37 | 59 | 32,613 | 10,659 | 6.0 | 5.4 | 2954 |
| Birch Road | 56 | 60 | 3,791 | 2,993 | 5.3 | 3.8 | 3026 |
| Foundry yard | 60 | 60 | 9,820 | 7,972 | 5.6 | 3.7 | 2349 |
| Foundry Works | 37 | 60 | 30,818 | 9,657 | 5.7 | 3.7 | 2286 |
| Blackpine forest | 60 | 60 | 5,736 | 2,844 | 5.6 | 3.7 | 2217 |
| Lake cabins | 50 | 60 | 13,558 | 10,647 | 5.9 | 3.8 | 3194 |
| City overview | 58 | 60 | 12,378 | 4,305 | 5.5 | 3.8 | 3458 |
| Air 150 m over city | 60 | 60 (day) | 9,344 | 4,851 | 5.5 | 2.8 | 2321 |
| Air whole map | 15 | 60 (day) | 61,714 | 13,918 | 6.7 | 3.0 | 2299 |

"Now" is the night round (22:00), the last two rows are from the day round, because the game window was not in front then and the game limits itself to 30 in that case (`fps_max_inactive`). By day the seven views measured with the window in front, plus both air views, also reached 60; the others ran into that background limit with 8 to 12 ms of GPU time. NOT measured: other graphics cards, many players, vehicles, a mode with its own props.

Joining: the player had the map 175 s after the game was started (first start after a change; files come from the server). All 36,702 objects, 0 broken models. The freeze of 100 to 250 s when opening for players happens only in the editor; the server opens at once.

---
## First build
All figures are measured, not estimated. Machine: i5-12500H, 32 GB RAM, RTX 4050 Laptop. 2026-12-27.
Conditions: a second game client joined to a game hosted in the editor on the same machine, 1920 x 1080 window (1920 x 1032 drawn), daytime, two connections, no player pawns, props or vehicles. The editor was using the same graphics card, so a client alone should do better. Middle of three samples, warmed up.

| View | Live sign text (fps) | Printed signs (fps) |
|---|---|---|
| Union Square | 57 | 78 |
| Civic Avenue, full length | 52 | 67 |
| Foundry Street, bank | 66 | 83 |
| Apartments | 96 | 102 |
| Tower roof | 60 | 79 |
| City overview | 45 | 64 |
| Foundry yard | 74 | 78 |
| Port approach | 155 | 170 |

First visit to a street is slower for some seconds (38 fps on Civic Avenue) while shaders and textures load.

## Second build, with all new areas (2026-12-27, midday)
Same method, but the graphics card was at 81 to 87 C and slowing itself down, so treat these as pessimistic. Middle of three samples; the runs differ in what the editor was doing.

| View | fps | Client video memory |
|---|---|---|
| Union Square | 67 (44 in an earlier run with memory over budget) | 2.4 GB (3.2 to 4.0) |
| Civic Avenue | 59 (36 over budget) | 2.4 GB (2.7) |
| Foundry Street, bank | 30 | 3.9 GB |
| Foundry yard | 63 to 67 | 2.5 to 2.7 GB |
| City overview | 29 to 56 | 3.6 to 2.6 GB |
| Birch Road, Harlan village | 90 (at the cap) | 2.5 to 2.7 GB |
| Blackpine forest | 87 | 2.4 GB |
| Lake cabins | 36 | 3.6 GB |
| Sable Heights | 28 to 35 | 3.6 GB |
| Foundry Works | 28 to 31 | 3.6 to 3.9 GB |

The same Foundry Works view went from 32 ms to 22 ms when its memory fell back under the budget. The card has 6 GB; the editor alone held about 3 GB. Hiding all props beyond 150 m saved 1 to 6 ms. Map models are 174 MB in total, so most of the memory must be textures; that split was not measured.

Joining: 21,130 objects, 1,052 doors, 73,754 plants, 0 error models, 133 s from launch to loaded. A door opened on the host was seen open on the client.

## Third build, with the coast (2026-12-27, late afternoon)
Same method; card at 59 C at the start and 78 C at the end. Last of three samples.

| View | fps | Draws | Client video memory |
|---|---|---|---|
| Strand Street | 76 | 9,567 | 3.1 GB |
| Civic Avenue | 52 | 21,698 | 2.6 GB |
| Union Square | 46 | 13,920 | 3.0 GB |
| Sable Heights | 28 | 38,421 | 4.1 GB |
| Sable Cove | 25 | 18,307 | 3.9 GB |
| Foundry Works | 24 | 39,409 | 4.1 GB |
| Pier, looking inland | 18 | 63,874 | 4.6 GB |
| Town Beach, looking inland | 15 | 32,491 | 3.6 GB |

What the pier view draws, by a count of objects in front of the camera: 8,592 props over 600 m away and tiny on screen (15,915 materials), most of them inside buildings; then 3,265 large baked building parts over 600 m away.
- `r.sizecull 1` (a player's quality setting, default 0.25) halved the draws and took the pier from 16 to 20 fps. Memory stayed over budget.
- `r_managed_occlusion 1` gave no measurable change.
- Untried: showing interior props only when a player is near, and using fewer different textures.

Joining: 22,888 objects, 1,213 doors, 75,262 plants, 0 error models, 165 s from launch to loaded. Ten doors opened on the host were seen open on the client.

## Joining, first build
| | Editable master | Baked play scene |
|---|---|---|
| Snapshot before compression | 394 MB, refused by the engine | accepted |
| Objects received | 2 | 16,038 |
| Error models on the client | not applicable | 0 |
| Test client from launch to loaded map | never | 36 to 73 s, including starting the game |

One door opened on the host was seen open on the client.

## Tried and rejected
- Turning off shadows on 5,445 small and indoor props: no measurable change.
- Hiding 4,121 indoor props: no measurable change.
- Removing all 62,118 plants: half the draw calls, almost no frame-time change on Civic Avenue.

## Not measured
More than two players, player-built props, vehicles, contraptions, night, dedicated server, other hardware.
