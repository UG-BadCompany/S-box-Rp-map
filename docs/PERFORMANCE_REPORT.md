# Performance report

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
