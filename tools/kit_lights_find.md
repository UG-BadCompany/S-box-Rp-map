# Which light goes where (kit-light, 2026-12-29)

How to use this list
- Change only the body of the function named; keep its arguments and every `Lamp`, `Light`, `Glow`, `LampAt`, `Li`. Line numbers are from 2026-12-29 and drift: search for the name.
- `HangAny( "light_x light_y:navy", ceiling, drop, parent, yaw )` for things that hang: `ceiling` is the point on the ceiling, `drop` the height down to the lowest point of the shade. `KitPut( id, at, yaw, parent, version, scale, null, false )` for the rest. The first version in the guide's table is the default and must not be named.
- Wall lights: the back is on y 0 and they look to -y. For a wall whose outward direction is n: `yaw = atan2( n.y, n.x ) in degrees + 90`. The old engine sconce and wall_light looked to +x, so their yaw + 90.
- Remove the old cord, rod and bulb faces with the shade: they belong to the model.
- Rooms with one set of furniture get one lamp shape. The mix changes from building to building.
- Working coordinates: suburbs, village, rural, lake, highlands, mine, badlands, secrets have a local frame. `KitPut` and `HangAny` take world metres and world yaw, so go through the script's own transform (T, Wd, W ...) and add its angle.

Done by kit-light: **heights.cs, dt_hotel.cs, dt_civic.cs**.

## Homes
| Script | Function or place | Today | Replace by |
|---|---|---|---|
| suburbs 186, suburbs2 187, suburbs3 190 | `Bulb( x, y, z )` | 16-sided disc at the ceiling, everywhere the same | `KitAny( "light_flush light_flush:white light_flush_drum light_flush_drum:cream light_schoolhouse:white" )` at the ceiling z; schoolhouse only if the ceiling is 2.6 or higher. suburbs brass and linen, suburbs2 white and cream, suburbs3 bronze, black and navy |
| suburbs 268, suburbs2 269, suburbs3 272 | `Porch( x, y, turn, z )` | engine sconce at .62 | `light_wall_lantern` (suburbs black, suburbs2 white, suburbs3 green) at z + 2.1, yaw turn + 90 plus the house angle |
| suburbs 334, suburbs2 439 | dining `pendant_light` + black box as cord | engine pendant | `HangAny( "light_drum light_basket" )`, suburbs2 `light_cluster:black` |
| suburbs2 444 | two pendants over the counter | engine pendant | `HangAny( "light_cone:sage" )` twice |
| suburbs 374 | porch pendant | engine pendant | `light_schoolhouse:black` |
| suburbs 420 | two sconces at the steps | engine sconce | `light_wall_globe:black` twice |
| suburbs3 544 | pendant made with `Soft` boxes | faces | `HangAny( "light_drum:navy" )` |
| suburbs* | style `lamp`, bedside and floor lamps | faces | `light_table_jug`, `light_table_drum`, `light_floor_bell`, `light_floor_tripod` |
| dt_apartments 256 | `CL( x, y, zc, ... )` | 8-sided tube at the ceiling | flats: `KitAny( "light_flush:steel light_flush_drum:grey light_schoolhouse:black light_flush:bronze" )`; stairs and halls `light_flush:white` |
| dt_apartments 363 | outside lamp by the door | cone of faces | `light_wall_swan:black` |
| dt_apartments 436, 556 | strip light + emit box below | engine strip upside down | `light_tube_hung:grey` through HangAny, drop .45; remove the box |
| dt_apartments 485, 591 | squares in the canopy | faces | `light_downlight` at 1.6 |
| dt_apartments 662, 677, 725 | boxes in the car park | faces | `light_tube:grey`, on the wall `light_wall_ship:grey` |
| dt_apartments 704 | roof deck lamp column | faces | `light_post_twin` at .72 |

## Village, farms, lake, highlands
| Script | Function or place | Today | Replace by |
|---|---|---|---|
| village 322 | `Strip( x, y, z, alongY )` | engine strip | `light_tube` (shop white, garage green), yaw 90 more when along y |
| village 372, 489 | pendant with a galvanised rod | engine pendant | church or hall 372: `light_ring_small`; barn 489: `light_dome:red` by HangAny from EV |
| village 403, 443 | flats above the shops | engine pendant at .9 | `light_flush_drum light_schoolhouse:green` by KitAny (low rooms) |
| village 400 | `wall_light` at the door | engine | `light_wall_swan:navy`; other shop fronts the other colours |
| rural 312, 407, 651 | `wall_light` | engine | farm door `light_wall_lantern:bronze`, barn doors `light_wall_swan`, shop `light_wall_swan:white` |
| rural 333 | room pendants, z is the ceiling | engine, all alike | upstairs `light_flush_drum`, kitchen `light_dome:white`, table `light_basket:brown` |
| rural 406 | barn pendants on rods | engine at 1.5 | `HangAny( "light_dome light_caged" )`, drop 1 to 1.6 |
| rural 554, 650, 667 | strips | engine | `light_tube_hung:green` in the shed, `light_tube` in the shop |
| lake 195 | `Pendant( x, y, ztop, drop, radius, power )` | rod of faces + engine pendant, 21 times | `HangAny( choice, W( x, y, ztop ), drop + .34, part )`; choice per cabin: `light_basket light_dome:navy light_caged:copper light_wagon:grey light_float`. Where ztop is under 2.8: `light_flush:bronze`. Workshop 568: `light_dome` only |
| highlands 195 | same `Pendant` | same | Heron cabin: `light_wagon` over the hall (drop over 2), `light_ring_small` in the loft; others `light_basket:brown light_drum light_caged` |
| lake 196, highlands 196 | `Sconce( ... )` | engine sconce | lake `light_wall_lantern:green`, highlands `light_wall_lantern:bronze`, boat house `light_wall_ship`; yaw + 90 |
| lake 275, highlands 389 | `LampPost( x, y, yaw, power )` | log, two beams, engine pendant | `KitPut( "light_post_timber", ground point, yaw + 180 )`: the arm of the model goes to -y, the old one to +y. lake green, highlands `black` |

`lantern` (hand lamp on tables and hooks) is a good engine model and stays.

## Downtown
| Script | Function or place | Today | Replace by |
|---|---|---|---|
| dt_halls, downtown, dt_medical, dt_police, dt_retail | `Troffer( x, y, z, ... )` | two boxes | dt_police `light_louvre`, dt_medical `light_panel`, downtown `light_panel:steel`, dt_retail `light_panel:black` or `light_track` in the shops, dt_halls `light_louvre:white` |
| dt_medical 321 | narrow panel | faces | `light_louvre:white` |
| dt_medical 372, 548, 551, 703 | bars in soffits | faces | `light_louvre` or `light_tube` |
| dt_medical 437 | seven glowing tubes in the foyer | faces | `HangAny( "light_cluster light_globe:white" )` |
| dt_medical 472, 494 | operating and examination lamps | faces | medical equipment, kit-work |
| dt_medical 689 | high bay + emit disc | engine + faces | `light_finned:grey` |
| dt_finance 182 | `Lights( ... w, h, skip )` | boxes in a grid | `light_panel` for the offices, `light_downlight` for w under .6 |
| dt_finance 323 | big dish lamps in the hall | faces | `light_ring_grand:bronze` or `light_bowl` at 1.6 |
| dt_finance 175, 441, 522 | stair and canopy lights | faces | `light_wall_ship:grey`, `light_downlight:black` |
| dt_halls 296 | `WallLamp( f, a, z, yaw )` | engine wall_light | bus depot `light_wall_ship:grey`, boiler house `light_wall_swan`, station `light_wall_globe:black`; yaw + 90, distance 0 from the wall instead of .16 |
| dt_halls 297 | `HiBay( x, y, z )` | 115 engine high bays | `HangAny` per hall (`bld`): market `light_deep:grey`, boiler house `light_deep`, depot `light_finned:butter`, event hall `light_deep:red`. Drop .95. Two stand inside a duct near -213, -356: move them |
| dt_halls 298 | `Strip` | engine | `light_tube:grey` |
| dt_halls 485, 712 | ring lights, `Globe( x, y, z, top )` | faces | station hall: `HangAny( "light_ring:bronze" )`, waiting room `light_globe light_bowl` |
| dt_halls 767 | globe posts | faces | `light_post_globes:black` |
| dt_halls 431, 745 | squares in canopies | faces | `light_downlight` at 1.6, fuel canopy `light_panel` |
| dt_police 373, 488 | bars, hung bars | faces | `light_louvre`, `light_tube_hung` by HangAny |
| dt_police 475 | yard mast head | faces | `light_post_twin:grey` |
| dt_retail 473 | bar above the barber mirrors | faces | `light_wall_picture:black` |
| dt_retail 674, downtown 293 | diner and cafe pendants + cord + bulb | engine + faces | dt_retail `light_saucer:turq`, downtown `light_cone light_globe:copper` |
| downtown 661 | warehouse pendants at 2.2 | engine + faces | `HangAny( "light_deep:grey" )` |
| downtown 412, 531, 607, dt_retail 339, dt_police 311 | small squares under canopies | faces | `light_downlight` at 1.4 |
| dt_streets 408, downtown 782 and others | `street_lamp_short`, 234 of them | engine street lamp | keep on main roads; squares and old streets `light_post_lantern` or `light_post_globes` |

`fire_exit_light` and `security_light` are engine models that fit and stay. Neon, signs, screens, red mast lights and cove lights are not fixtures and stay.

## Works, mine, tunnels, hidden places
| Script | Function or place | Today | Replace by |
|---|---|---|---|
| industrial 287, industrial2 102, works_east 85 | high bay + glowing ring of faces | engine + faces | `HangAny`, drop .95: industrial `light_deep`, industrial2 `light_deep:grey light_deep:red`, works_east `light_finned light_finned:butter`; drop the ring |
| industrial 335 | strips in the office | engine | `light_louvre:white` |
| industrial, industrial2 | `WALLLIGHT` | engine | `light_wall_swan:black`, `light_wall_ship:grey` |
| works_east 177, 222, 253, 263 | glowing quads | faces | offices `light_panel`, units `light_tube:grey` |
| quarry 324, 544 | strips | engine | `light_tube:grey` |
| mine 343 | `MineLamp( hook, hang, ... )` | engine pendant + faceted bulb + flex, 37 times | `KitAny( "light_mine_cage light_mine_cage:steel light_mine_bulb light_mine_well:grey" )` at `hook` (their own drop is .34 to .44); hang over 1: `HangAny( "light_dome:black", hook, hang + .3 )`. Buildings at the top `light_dome:white` |
| underground 189 | tube light with glowing bar | faces | `light_tube:grey` |
| underground 192 | `Bulkhead( at, n, r, k, warm )` | engine + quad | walls `light_wall_ship:grey` or `:red`; ceilings `light_mine_cage` |
| underground 642 | wall arms | faces | `light_wall_swan:black` |
| roads 81 | 468 strips in the road tunnels | engine | keep: seen only when driving, and roads.cs is the lead's |
| badlands 262 | hangar pendants at 1.9 | engine + tube | `HangAny( "light_deep:grey" )` from z 8.92 |
| badlands 497, 507 | roadhouse and shop pendants | engine + tube | bar `light_caged:butter`, room `light_wagon` |
| badlands 272, 511 | `bulkhead_light` | engine | `light_wall_ship:red` |
| secrets 314 | `Hang( ceiling, drop, r, c, g )` | tube + engine pendant | `HangAny( "light_caged light_dome:red light_mine_bulb" )`; note that `light_mine_bulb` has one size, use KitPut for it |
| secrets 407, 408 | strips turned over | engine | `light_tube_hung`, `light_tube:green` |
| secrets 759 | two boxes on the mast | faces | `light_post_twin` head is too large; keep until a flood head exists |
| caves | `lantern`, foxfire | engine, faces | stays |
