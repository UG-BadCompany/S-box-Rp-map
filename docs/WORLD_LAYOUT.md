# World layout

2560 x 2560 m, one terrain, 2048 x 2048 samples (1.25 m), height range -24 to 316 m. Metres, X east, Y north, origin at the map centre. Constants live in `tools/world.cs`.

```
 N   Fernhollow (suburbs) | Harlan Flats (rural) | Corrow Highlands, lake
     ------------------ main dividing ridge ------------------
     Badlands rim | Ironvale (downtown) | Foundry (industrial) | Kessler Quarry
     Dry Fork     |  ---------------- southern ridge ---------------
 S   Badlands ------ Port Sable (waterfront) ------ Sable Sound (open sea)
```

| Region | Centre | Floor level | Purpose |
|---|---|---|---|
| Downtown Ironvale | -330, -180 | 42 | Civic and commercial centre |
| Foundry industrial | 440, -150 | 36 | Warehouses, main BuildRP halls |
| Port Sable waterfront | 120, -850 | 12 | Docks, freight |
| Fernhollow suburbs | -760, 560 | 74 | Homes, vacant lots |
| Harlan Flats rural | 80, 800 | 96 | Farms, large private plots |
| Corrow Highlands | 850, 700 | 140 (lake 124) | Forest, lake, cabins |
| Kessler Quarry | 985, -345 | 66 down to 22 | Largest build floor |
| Badlands | -880, -700 | 58 | Desert yards, off-road |

Sea level is 8 m. The north, east and west edges rise into mountains; the south is open sea.

## Roads
| Route | From, to | Notes |
|---|---|---|
| Route 9 North | Downtown, Fernhollow | 4 lanes, long mountain tunnel |
| Route 9 East | Downtown, Foundry | 4 lanes, ridge tunnel |
| Kessler Haul Road | Foundry, quarry rim | 2 lanes, tunnel, steepest grade on the map (10.4%) |
| Freight Way | Foundry, Port Sable | 2 lanes, tunnel |
| Orchard Road | Fernhollow, Harlan Flats | 2 lanes, tunnel |
| Corrow Pass | Harlan Flats, lake | 2-lane mountain road |
| Dry Fork Road | Downtown, Badlands | 2 lanes, tunnel |
| Breaker Road | Port Sable, Badlands | 2-lane coast road |
| Foundry Street, Civic Avenue, Fernhollow Lane, Foundry Gate | local | |

Together they form a loop through Downtown, Foundry, Port Sable and the Badlands, with a northern spur through Fernhollow, Harlan Flats and the lake.

## Not designed in detail yet
Route onto the quarry floor, the walkable underground network (sewer, service tunnels, bunker), rail, and the interiors of the waterfront, rural, highland, quarry and badlands regions.
