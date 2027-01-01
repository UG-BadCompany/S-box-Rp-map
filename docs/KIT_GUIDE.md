# Ironvale kit: our own models

The user wants hand-built furniture and props (chairs, tables, lamps, bins ...) replaced by custom models all over the map, "but don't over use the same models".

## The rule (user, 2026-12-28)
"anything that should be a model lets make into a model. don't just make something via S&box editor using blocks". So: **an object is a model; only buildings, roads, paving, walls, stairs, railings and ground are geometry.** Furniture, lights, boats, bikes, boards, playground pieces, fountains, rides, carts, bins, planters, signs with shape, tools and machines are never built from faces again. If a model is missing, ask for it or make it, and put it in the table below.

Who makes what: kit-beach (beach furniture, surfboards), kit-street (street, garden, bikes), kit-home (homes, hotels), kit-work (offices, shops, police, hospital, workshops), kit-bay (Sable Bay), kit-light (all lights), kit-fun (playgrounds, fountains, Ferris wheel, boats, carts, arcade).

## Making models

- Models are written as Python that runs inside Blender: `python blender_run.py kit_NAME.py [model ...]` from `tools/`. Never start Blender in any other way. Several runs at the same time are fine.
- Everything comes from `tools/kit_core.py`: read it first, then `tools/kit_chairs.py`, the reference for quality. Do not change `kit_core.py`; if a tool is missing, add your own helper at the top of your file and tell the lead.
- Then `python sb.py cs compile_kit.cs`. New files need up to a minute, because the editor compiles them in the background: "stillOld" above 0 means run it again a little later. An error model right after writing is normal.
- Look at every model from close up: write names into `.build/kit_show.txt`, run `python sb.py cs lib.cs kit_show.cs`, and use `eye.py` in the hall (floor z 36.62, x 303..372, y -212..-179). Only one display exists, so another agent may replace it: write, show and render in ONE command. Clear it when you finish ("clear").
- Names: `chair_...`, `table_...`, `sofa_...`; lower case, no numbers for variety, but telling words (`bench_plank`, `bench_cast_iron`).

## Quality
- Real sizes and real construction: legs that carry, joints, thickness, screws near the eye, feet on z 0. Rounded edges. Cloth and cushions sag. Nothing floats or cuts through itself.
- The front faces -y, centred on x 0, y 0. Wall pieces have their back on y 0 plane +0.0 and stand at real height (state it in the docstring).
- Budget: 800 to 3,500 triangles near, about 40 % and 15 % at the two farther levels (use `k.d`: leave out screws, thin rails and inner parts), at most 4 material slots, box collision only.
- Materials from the shared palette in `kit_core.py`. No new textures without asking the lead: video memory is tight. No real brands or logos. No copied designs with a known maker.

## Variety
- Each kind of thing that is used in more than one place needs at least three different shapes, and each shape three to five colour versions that suit different districts. Fewer triangles are no excuse for fewer shapes.
- In map scripts use `KitAny( "chair_a chair_a:turq chair_b:navy ...", at, yaw, parent )`: it avoids the same model and colour nearby. Use `KitPut( id, at, yaw, parent, version )` where a matching set is right (one cafe, one office, one dining table).
- Give every district its own mix: the beach town bright and sun-bleached; Sable Heights and its bay teak, white and sand; downtown dark metal and leather; farms, camp and cabins raw wood and faded paint; works and port scuffed steel. A shape may appear in two districts, but not as the main piece of both.
- Turn and shift loose pieces a little. A pulled-out chair says more than a straight row.

## Replacing
- Find the function in the area script that builds the piece from faces, and change its body to `KitPut` or `KitAny` (keep its name and arguments), so that every use changes at once. Check height, direction and collision, then remove what is no longer used.
- Built-in parts stay geometry: counters, bars, fitted kitchens, railings, stairs.
- Engine models already in use (`Put( "wooden_chair" ...)`) stay unless they look wrong beside the new ones.
- Lamp models carry no light: keep the script's `Lamp` where it was.

## Whole map, area by area (the user: "don't forget about the rest of the map as well")
An area is done when nothing that is an object is built from faces, its models vary, and the lead has looked at it at eye level.

| Area | Scripts | Furniture and props | Lights | Blending of its edges |
|---|---|---|---|---|
| Beach town | harbour, harbour2, surfside, beach, waterfront, camp | kit-beach for beach.cs; the rest after their builders finish | kit-light | forest to beach done |
| Sable Heights and bay | heights, cove | kit-home, kit-street, kit-bay | kit-light | bay done |
| Suburbs | suburbs, suburbs2, suburbs3 | kit-home, kit-street | kit-light | open |
| Village and farms | village, rural | kit-home, kit-street | kit-light | open |
| Downtown homes, hotel | dt_apartments, dt_hotel | kit-home | kit-light | open |
| Downtown public, shops | dt_police, dt_medical, dt_civic, dt_finance, dt_retail, dt_halls | kit-work | kit-light | open |
| Downtown streets | dt_streets, downtown | open (street models exist after kit-street) | kit-light | open |
| Works | industrial, industrial2, works_east | kit-work | kit-light | open |
| Lake and highlands | lake, highlands | kit-wild, kit-fun for boats | kit-light | open |
| Desert, mine, caves, quarry, tunnels, hidden places | badlands, mine, caves, quarry, underground, secrets | kit-wild | kit-light | open |

## List
Filled in by each agent: model, size, versions, meant for.

| Model | Size (m) | Versions | For |
|---|---|---|---|
| chair_adirondack | 0.78 x 1.04 x 0.92 | white, turq, coral, butter, weathered | porches, beach decks |
| chair_beach_sling | 0.62 x 0.84 x 0.77 | stripe, coral, navy, butter | sand, terraces |
| chair_bistro | 0.41 x 0.49 x 0.90 | teak, white, sky, green | cafes, balconies |
| **Lights (kit-light)** | hang at z 0 = ceiling, body below | | Hanging families exist as `_s`, `_m`, `_l` (total drop in m). In scripts: `HangAny( "light_dome:green light_cone:brass", ceilingPoint, drop, parent, yaw )` in lib.cs picks the size nearest to `drop`; `KitPut( "light_dome_m", ... )` for exact sets. The lamp itself stays in the script. Never a cord or rod of your own. The FIRST version listed is the default: write the model without a colon for it (naming it is an error) |
| light_dome_s/m/l | 0.42 wide, drop .55/.95/1.6 | green, navy, white, red, black | barns, garages, kitchens, village shops |
| light_caged_s/m/l | 0.30 wide, drop .55/.95/1.6 | black, butter, white, copper | workshops, sheds, boat houses |
| light_deep_s/m/l | 0.46 wide, drop .95/1.5/2.5 | green, grey, white, red | old high halls, works |
| light_finned_s/m/l | 0.38 wide, drop .95/1.5/2.5 | black, grey, butter | modern halls, depots |
| light_tube_hung_s/m/l | 1.30 x 0.24, drop .45/.9/1.6, tubes along x | white, grey, green | workshops, stores, garages |
| light_globe_s/m/l | 0.26 wide, drop .55/.95/1.6 | brass, black, white, copper | homes, cafes, corridors |
| light_drum_s/m/l | 0.46 wide, drop .55/.95/1.6 | linen, cream, navy, coral | dining, living and bed rooms, hotels |
| light_basket_s/m/l | 0.44 wide, drop .55/.95/1.6 | natural, white, brown | homes, cabins, beach houses |
| light_cone_s/m/l | 0.15 wide, drop .55/.95/1.6 | brass, copper, black, sage | over counters, bars, islands (rows) |
| light_cluster_s/m/l | 0.42 wide, drop .55/.95/1.6 | brass, black, amber | modern dining, stairs |
| light_saucer_s/m/l | 0.34 wide, drop .55/.95/1.6 | white, turq, coral, butter, sky | cafes, beach kitchens, diners |
| light_rattan_s/m/l | 0.56 wide, drop .55/.95/1.6 | natural, white, brown | beach bars, terraces, villas |
| light_float_s/m/l | 0.30 wide, drop .55/.95/1.6 | sea, clear, amber | harbour, boat rooms, beach cafes |
| light_ring_small_s/m/l, light_ring_s/m/l | 0.90 and 1.45 wide, drop .95/1.5/2.4 | iron, brass, bronze | candle rings: halls, chapels, lodges |
| light_ring_grand_m/l | 2.45 wide, drop 1.9/3.2 | iron, brass, bronze | one per great hall |
| light_arms_small_s/m/l, light_arms_s/m/l | 0.85 and 1.30 wide, drop .95/1.5/2.4 | brass, bronze, amber | branched: dining rooms, offices of rank |
| light_arms_grand_m/l | 2.25 wide, drop 2.3/3.4 | brass, bronze, amber | lobby, theatre |
| light_bowl_s/m/l | 0.50 wide, drop .75/1.2/2.0 | brass, bronze, steel | corridors, stairs, courts |
| light_linear_s/m/l | 1.40 long (x), drop .6/1.0/1.7 | black, brass, white | modern dining, meeting rooms |
| light_wagon_s/m/l | 1.15 wide, drop 1.05/1.6/2.6 | dark, grey, teak | lodges, saloon, ranch |
| light_flush | 0.34 wide, 0.11 deep, at ceiling | brass, white, bronze, steel | low rooms, halls, baths |
| light_flush_drum | 0.40 wide, 0.15 deep | linen, cream, navy, grey | bedrooms |
| light_schoolhouse | 0.28 wide, 0.34 deep | brass, black, white, green | kitchens, porches, old offices |
| light_downlight | 0.11 wide, 6 mm | white, brass, black | rows in modern ceilings |
| light_panel | 1.20 (x) x 0.60, 14 mm | white, steel, black | offices, clinics, shops |
| light_louvre | 1.20 (x) x 0.30, 0.07 deep | steel, white, warm | older offices, police |
| light_tube | 1.30 (x) x 0.24, 0.11 deep | white, grey, green | stores, garages, cellars |
| light_track | 1.30 (x), 0.15 deep, three spots | black, white, brass | galleries, boutiques, lofts |
| light_dome_x, light_globe_x, light_basket_x, light_cone_x, light_ring_x | as above, drop 3.8 (ring 4.4) | as above | tables and bars under high ceilings; HangAny finds them |
| light_lantern_hung_s/m/l | 0.40 wide, drop 1.2/2.2/4.0 | black, bronze, white, green | porticos, porches, gateways |
| light_ring_rotunda | 2.45 wide, drop 24.9 | iron, brass, bronze | county hall dome only |
| light_post_twin | 6.45 high, heads 0.9 out along x | black, grey, green | car parks, yards |
| light_wall_swan | origin at wall plate, reaches 0.58, shade 0.155 below | green, navy, white, red, black | shop fronts, barn doors, signs |
| light_wall_lantern | origin at bracket, body to 0.30 below, reaches 0.23 | black, bronze, white, green | porches, inns, villas |
| light_wall_half | 0.30 x 0.12 x 0.20, origin in the middle | linen, cream, bronze | hotel and home walls |
| light_wall_globe | reaches 0.26, ball 0.02 to 0.21 above origin | brass, black, white, bronze | bathrooms, corridors, theatre |
| light_wall_picture | 0.40 wide, reaches 0.22 | brass, bronze, black | above pictures and signs |
| light_wall_ship | 0.17 x 0.10 x 0.29, origin in the middle | brass, grey, white, red | harbour, boats, cellars, tunnels |
| light_mine_cage, light_mine_bulb, light_mine_well | 0.34, 0.42, 0.44 below the hook | grey red steel butter; green white black; bronze grey black | mine, tunnels, cellars |
| light_festoon_short, light_festoon, light_festoon_long | 1.8, 3.0, 6.0 long (x), centred, ends z 0, sag .10/.18/.42 | warm, sea, amber | terraces, markets, camps |
| light_post_lantern | 3.45 high, foot z 0 | black, green, bronze | squares, old streets, parks |
| light_post_globes, light_post_globes_five | 3.7 and 3.4 high | bronze, green, white, black | promenades, civic places |
| light_post_timber | 3.30 high, 0.6 more in the ground, arm to -y | green, black, red | cabins, camps, farm yards |
| light_pier | 0.30 wide, 0.62 high, foot z 0 | black, bronze, white, green | gate piers, garden walls |
| light_table_drum, light_table_jug, light_table_reading | 0.50, 0.46, 0.38 high | walnut white brass sea; cream navy sage coral; green amber white | bedside, desks, sideboards |
| light_floor_tripod, light_floor_bell, light_floor_reading | 1.55, 1.62, 1.40 high | teak dark white; walnut white black; brass black green | living rooms, lobbies |
| **Rustic (kit-wild)** | x y z, front faces -y, foot z 0 unless noted | the FIRST version is the default: write the model without a colon | cabins, camps, farms, mine, desert, hidden places |
| chair_log | 0.72 x 0.76 x 1.00 | first unnamed; bark, grey, dark | Armchair of peeled poles with a plank seat. |
| chair_ladderback | 0.47 x 0.48 x 1.06 | first unnamed; dark, green, red, white | Turned ladder-back chair with a woven seat. |
| stool_stump | 0.48 x 0.50 x 0.45 | first unnamed; pine, grey, dark | Seat sawn from a trunk, with root flare and a drying crack. |
| stool_milking | 0.32 x 0.34 x 0.34 | first unnamed; red, grey | stool milking |
| bench_log_split | 1.70 x 0.47 x 0.48 | first unnamed; pine, grey, dark | Half a trunk, flat side up, on four splayed pole legs. |
| bench_log_whole | 1.80 x 0.50 x 0.49 | first unnamed; pine, grey, dark | A trunk by the fire, worn flat on top, chocked with two short pieces. |
| bench_plank_rustic | 1.50 x 0.34 x 0.47 | first unnamed; grey, green, barn | Thick plank bench with board ends and a wedged stretcher. |
| table_plank_trestle | 1.81 x 0.81 x 0.78 | first unnamed; pale, grey, blue, green | Plank table on two X trestles. |
| table_cabin | 1.15 x 0.75 x 0.76 | first unnamed; pale, grey, blue, green | Four square legs, aprons, a drawer and a top worn at the front edge. |
| table_slab | 0.91 x 0.90 x 0.52 | first unnamed; pine, grey, dark | Slice of a big trunk, bark left on, on three pole legs. |
| table_cable_drum | 0.95 x 0.95 x 0.71 | first unnamed; pale | Empty cable drum set on its side: every site has one. |
| bed_log_single | 1.14 x 2.24 x 1.08 | first unnamed; green, navy, wool, stripe | Single bed of peeled logs, head at +y. |
| bed_log_double | 1.67 x 2.24 x 1.08 | first unnamed; green, navy, wool, stripe | bed log double |
| bed_plank | 0.87 x 1.99 x 0.65 | first unnamed; green, navy, wool, stripe | Plank bunk on short log posts with a straw tick and a rough blanket, head at +y. |
| bed_bunk | 1.06 x 2.12 x 1.75 | first unnamed; green, navy, wool, stripe | Two-storey bunk in sawn timber with a ladder on the front side (-x end free), head at +y. 1.75 m high. |
| bed_camp | 0.76 x 1.98 x 0.51 | first unnamed; navy, sand | Folding canvas cot on X legs, pillow and a blanket, head at +y. |
| bedroll | 0.58 x 0.24 x 0.24 | first unnamed; navy, red, turq, sand | Rolled mat with a bag inside, two straps. Lies along x. |
| sleeping_bag | 0.80 x 2.02 x 0.19 | first unnamed; navy, red, turq, sand | Mummy bag laid out, hood at +y, zip half open. |
| rucksack | 0.46 x 0.34 x 0.68 | first unnamed; navy, red, turq, sand | Framed walking pack standing against nothing: lid, two side pockets, mat on top. |
| rucksack_canvas | 0.40 x 0.41 x 0.44 | first unnamed; sand, grey | Old canvas pack slumped on the ground: drawn neck, leather straps, a mug tied on. |
| tent_ridge | 3.18 x 4.78 x 1.57 | first unnamed; olive, white, coral, sky | Two-man canvas ridge tent, 2.1 x 2.6 m, 1.45 high, flaps tied back, groundsheet and guys. |
| tent_dome | 2.44 x 3.26 x 1.43 | first unnamed; coral, butter, navy, turq | Dome tent for three, 2.3 x 2.2 m, 1.35 high: crossed poles, fly with a porch, open door. |
| tent_wall | 5.18 x 3.97 x 2.44 | first unnamed; sand, olive | Canvas wall tent on a pole frame, 3.0 x 3.6 m, walls 1.35, ridge 2.35, door flaps tied back. Tall enough to walk in. |
| chair_camp | 0.65 x 0.63 x 0.90 | first unnamed; navy, red, turq, sand | Folding camp chair: crossed tubes, sling seat, cup pocket. |
| stool_camp | 0.39 x 0.38 x 0.45 | first unnamed; olive, red | Three-legged folding stool with a leather or canvas seat. |
| table_camp | 0.86 x 0.54 x 0.68 | first unnamed; teak, green | Folding table: slatted top on crossed legs. |
| camp_cooler | 0.71 x 0.38 x 0.40 | first unnamed; sky, green, white | Hard cool box: lid, bail handles, drain plug, latches. |
| camp_cooler_steel | 0.54 x 0.34 x 0.46 | first unnamed; red, sky | Older picnic chest in painted steel with a single bail. |
| pot_stew | 0.27 x 0.27 x 0.24 | first unnamed; white, red, green, steel | Enamel stew pot with lid, handle laid down. |
| kettle_camp | 0.29 x 0.19 x 0.29 | first unnamed; white, red, green, steel | Enamel coffee pot with spout, hinged lid and wire handle. |
| mugs_enamel | 0.29 x 0.12 x 0.09 | first unnamed; white, red, green, steel | Two enamel mugs, one of them on its side. |
| cook_set | 0.62 x 0.34 x 0.22 | first unnamed; white, red, green, steel | A meal in progress on a tray board: skillet, pot, kettle, mug, plates and a spoon. |
| pot_dutch | 0.31 x 0.31 x 0.34 | first unnamed; rust, black | Cast iron camp oven on three feet, handle up. |
| pan_skillet | 0.28 x 0.44 x 0.06 | first unnamed; rust, black | pan skillet |
| cook_tripod | 1.51 x 1.32 x 1.72 | first unnamed; honey, grey | Three poles over a fire with a chain and a hanging pot, 1.6 m high, feet on a 0.85 m circle. |
| logpile_short | 1.02 x 0.48 x 0.67 | first unnamed; pine, grey, dark | Split firewood 1.0 m wide, 0.42 deep, 0.60 high, cut ends to the front. |
| logpile_long | 2.16 x 0.48 x 1.03 | first unnamed; pine, grey, dark | Firewood between two stakes, 2.0 m wide, 0.42 deep, 0.90 high. |
| logpile_heap | 1.54 x 1.31 x 0.44 | first unnamed; pine, grey, dark | Split logs tipped in a heap, 1.5 m across. |
| axe_stump | 0.80 x 0.95 x 1.12 | first unnamed; red, old | Chopping block with an axe struck into it and a few chips. |
| axe_felling | 0.04 x 0.24 x 0.84 | first unnamed; red, old | Axe leaning back against a wall at y +0.20, head down. |
| pickaxe | 0.60 x 0.91 x 0.04 | first unnamed; red, old | Pickaxe dropped flat on the ground. |
| shovel_leaning | 0.25 x 0.30 x 1.22 | first unnamed; red, old | Round shovel leaning back against a wall at y +0.24. |
| tools_leaning | 0.71 x 0.58 x 1.29 | first unnamed; red, old | Pick, square shovel and pinch bar leaning on a wall at y +0.24. 0.8 m wide. |
| crate_slat | 0.50 x 0.37 x 0.29 | first unnamed; teak, grey, dark, olive | Open slatted crate for bottles or fruit, 0.50 x 0.36 x 0.30. |
| crate_box | 0.84 x 0.65 x 0.61 | first unnamed; teak, grey, dark, olive | Framed shipping crate, 0.80 x 0.60 x 0.60, lid nailed down. |
| crate_open | 0.74 x 0.62 x 0.78 | first unnamed; teak, grey, dark, olive | Crate with its lid pushed aside and packing straw showing, 0.70 x 0.50 x 0.45. |
| crate_broken | 1.22 x 1.07 x 0.48 | first unnamed; teak, grey, dark, olive | Smashed crate: boards off, one side down, planks lying round it. |
| barrel_oak | 0.61 x 0.63 x 0.90 | first unnamed; dark, grey, pale | Oak cask, 0.90 high, 0.62 across the belly. |
| barrel_half | 0.61 x 0.61 x 0.42 | first unnamed; dark, grey, pale | Cask sawn in half as a tub, filled with earth. |
| barrel_broken | 1.56 x 1.17 x 0.91 | first unnamed; dark, grey, pale | Cask fallen in on itself: staves missing, a hoop slipped to the ground. |
| drum_steel | 0.60 x 0.60 x 0.88 | first unnamed; sky, red, green, yellow, navy | 200 l steel drum, 0.88 high. |
| drum_dented | 0.61 x 0.60 x 0.88 | first unnamed; sky, red, green, yellow, navy | Steel drum with two deep dents. |
| drum_fire | 0.60 x 0.60 x 0.90 | first unnamed; iron | Open drum used as a brazier: burnt rim, air holes, charred wood inside. |
| sack_grain | 0.44 x 0.36 x 0.66 | first unnamed; white, sand, brown | Full sack standing up, neck tied. |
| sack_pile | 1.27 x 1.27 x 0.60 | first unnamed; white, sand, brown | Six sacks stacked crosswise. |
| sack_open | 0.45 x 0.46 x 0.51 | first unnamed; white, sand, brown | Sack with its neck rolled down, grain and a tin scoop. |
| hay_bale | 1.03 x 0.65 x 0.43 | first unnamed; pale | Small square bale with two strings, 0.92 x 0.46 x 0.38. |
| hay_round | 1.44 x 1.26 x 1.22 | first unnamed; pale | Round bale on its side, 1.25 across, 1.2 long (x). |
| hay_loose | 1.67 x 1.43 x 0.65 | first unnamed; pale | Heap of forked hay, 1.6 m across. |
| trough_feed | 1.65 x 0.51 x 0.57 | first unnamed; teak, barn | V-shaped plank feed trough on X ends, 1.6 m. |
| trough_tin | 1.78 x 0.69 x 0.57 | first unnamed; rust, green | Round-ended galvanised stock tank, 1.7 x 0.65 x 0.55, water inside. |
| milk_can | 0.38 x 0.33 x 0.72 | first unnamed; rust, sky, red | Ten-gallon churn with lid and two handles, 0.72 high. |
| bucket_tin | 0.31 x 0.31 x 0.28 | first unnamed; rust, navy, red | Galvanised pail, handle down. |
| bucket_wood | 0.31 x 0.29 x 0.41 | first unnamed; dark, grey, pale | Coopered pail with a rope-thin bail, handle up. |
| minecart_empty | 1.66 x 1.00 x 1.02 | first unnamed; olive, grey | minecart empty |
| minecart_full | 1.66 x 1.00 x 1.16 | first unnamed; olive, grey | Tub heaped with broken ore. |
| minecart_tipped | 1.66 x 1.84 x 0.99 | first unnamed; olive, grey | Tub lying on its side with the load spilt towards -y. |
| pit_prop | 0.52 x 0.20 x 2.40 | first unnamed; pine, grey, dark | Round prop 2.4 m with foot board, head lid and two driven wedges; scale it to the roof. |
| prop_stack | 2.57 x 0.85 x 0.48 | first unnamed; pine, grey, dark | Pit props lying ready: seven poles between two stakes, 2.4 m long (x). |
| rock_drill | 0.80 x 2.22 x 1.21 | first unnamed; red, grey | Air drill on its telescopic leg, hose on the ground. |
| dynamite_crate | 0.84 x 0.68 x 0.29 | first unnamed; grey, pale | Plain powder box, lid off beside it, paper sticks in rows and a coil of fuse. |
| blasting_box | 0.40 x 0.54 x 0.45 | first unnamed; dark, red | Plunger exploder with two terminals and wire. |
| ore_heap | 1.85 x 1.83 x 0.71 | first unnamed; dark | Broken ore, 1.6 m across, 0.55 high. |
| ore_heap_wide | 3.66 x 2.37 x 1.07 | first unnamed; dark | Long tip of broken ore, 3.4 x 2.2 m, 0.85 high. |
| rail_buffer | 1.15 x 1.21 x 0.92 | first unnamed; red, grey | Timber stop across a 0.60 m track, face to -y, 1.0 high. |
| valve_wheel | 0.96 x 0.41 x 0.90 | first unnamed; green, rust, sky | Hand wheel on a flanged gate valve in a pipe stub, pipe along x at z 0.35, wheel up, 0.95 high. |
| panel_wall | 0.90 x 0.35 x 1.62 | first unnamed; foam, olive, sand | Wall switchboard: steel cabinet with gauges, lamps, knife switch and conduit. Back on y 0, bottom at 0, 0.90 x 0.24 x 1.30; hang it at 0.6 m. |
| panel_desk | 1.50 x 0.71 x 1.12 | first unnamed; foam, olive, sand | Sloped control desk, 1.5 x 0.75 x 1.15: gauges on the upstand, buttons and levers on the slope. Operator stands at -y. |
| panel_locker | 0.80 x 0.62 x 2.00 | first unnamed; foam, olive, sand | Free-standing switch cubicle, 0.80 x 0.60 x 2.0, one door with vents, handle, meters and warning plate. |
| generator_diesel | 2.30 x 0.78 x 1.47 | first unnamed; yellow, red, sky | Skid-mounted set, 2.3 (x) x 0.9 x 1.45: engine, radiator, alternator, exhaust with silencer, control box. |
| generator_portable | 0.65 x 0.46 x 0.49 | first unnamed; yellow, red, sky | Petrol generator in a tube frame, 0.62 x 0.46 x 0.48. |
| water_tank_steel | 1.24 x 1.39 x 2.39 | first unnamed; rust, green | Riveted steel tank on a timber stand, 1.2 across, 2.35 high with stand, tap to -y. |
| water_tank_poly | 1.44 x 1.57 x 1.61 | first unnamed; sand, black, white | Ribbed plastic water tank, 1.45 across, 1.6 high. |
| jerry_can | 0.35 x 0.18 x 0.49 | first unnamed; red, sky, rust | 20 l can with three handles and pressed cross ribs. |
| satellite_dish | 1.82 x 1.25 x 2.34 | first unnamed; grey, sand | Ground dish 1.8 m across on a post, looking to -y and up 38 degrees. |
| radio_old | 0.46 x 0.23 x 0.31 | first unnamed; teak, cream | Wooden table wireless with cloth front, dial and two knobs, 0.46 x 0.22 x 0.31. |
| radio_set | 0.60 x 0.41 x 0.43 | first unnamed; grey | Field receiver: steel case, dials, switches, headphones and a hand microphone, 0.56 x 0.34 x 0.32. |
| workbench_timber | 1.70 x 0.77 x 1.08 | first unnamed; grey, pale | Heavy joiner's bench, 1.7 x 0.65 x 0.88: vice at the left front, shelf below with a box, tools on top. |
| workbench_steel | 1.80 x 0.77 x 1.09 | first unnamed; grey, red, sky | Workshop bench on angle legs, 1.8 x 0.70 x 0.90 with a drawer unit, a bench vice and a back rail. |
| chest_plank | 0.94 x 0.54 x 0.56 | first unnamed; dark, grey, green | Travelling chest with a rounded lid, iron bands and rope handles, 0.85 x 0.50 x 0.56. |
| chest_iron | 0.80 x 0.51 x 0.43 | first unnamed; olive, dark | Flat-lidded strongbox with straps, studs and a padlock, 0.72 x 0.45 x 0.42. |
| stove_box | 0.55 x 0.74 x 0.96 | first unnamed; green, rust, white | Cast box stove, 0.52 x 0.70 x 0.82, door to -y. Flue collar at y +0.04, top 1.00: put stove_pipe on it. |
| stove_potbelly | 0.55 x 0.60 x 1.05 | first unnamed; green, rust, white | Round potbelly stove, 0.56 across, 0.92 high, door to -y. Flue collar at y +0.04, top 1.09. |
| stove_cook | 0.97 x 0.66 x 1.35 | first unnamed; green, rust, white | Wood range, 0.95 x 0.62 x 0.86 with splashback shelf to 1.35: oven right, fire left. Flue collar at y +0.20, x -0.30, top 1.05. |
| stove_pipe | 0.15 x 0.15 x 1.00 | first unnamed; rust, steel | One metre of flue pipe with a rolled joint; stack them, 0.15 across, axis on the origin. |
| stove_pipe_cap | 0.30 x 0.30 x 0.45 | first unnamed; rust, steel | Flue end for outdoors: 0.45 m of pipe with a cone hat, axis on the origin. |
| fire_ring | 1.37 x 1.37 x 0.45 | first unnamed; dark | Camp fire place: twelve stones, ash and half-burnt logs, 1.35 m across. |
| canoe_stand | 4.46 x 1.00 x 1.05 | first unnamed; red, teak, sand | Open canoe, 4.4 m along x, lying keel up on two trestles; ribs and seats inside. |
| oars_leaning | 0.33 x 0.47 x 2.26 | first unnamed; red, green, bare | Pair of oars leaning on a wall at y +0.45, blades up, 2.3 m. |
| oar_wall | 1.81 x 0.09 x 1.42 | first unnamed; red, green, bare | Two crossed oars as a wall piece, 1.9 wide, 1.4 high about the origin (its middle); back on y 0. |
| rod_leaning | 0.12 x 0.34 x 2.08 | first unnamed; honey, green | Fishing rod leaning on a wall at y +0.30, 2.1 m. |
| rod_rack | 0.90 x 0.38 x 2.36 | first unnamed; honey, green | Free-standing rack with five rods, 0.9 wide, 0.95 high without the rods. |
| landing_net | 0.41 x 0.23 x 1.24 | first unnamed; honey, green | Landing net hung or leaning at y +0.16, hoop up, 1.25 m. |
| tackle_box | 0.42 x 0.36 x 0.38 | first unnamed; red, grey | Metal tackle box standing open: two trays, floats and lures. |
| rope_coil_old | 0.63 x 0.51 x 0.12 | first unnamed; white, navy, grey | Coiled mooring rope, 0.5 m across, end trailing. |
| rope_hank | 0.19 x 0.12 x 0.55 | first unnamed; white, navy, grey | Rope hank hung on a peg: back on y 0, peg at the origin, 0.55 m down. |
| fish_trap | 0.96 x 0.41 x 0.47 | first unnamed; grey, brown | Wicker fish trap, a tapering basket on its side along x, 0.95 m. |
| trap_jaw | 0.60 x 0.06 x 0.63 | first unnamed; iron | Old spring trap hung closed on a wall: back on y 0, chain from the origin, 0.62 down. Rusted shut, for show. |
| trap_cage | 0.86 x 0.31 x 0.57 | first unnamed; rust, green | Live-catch cage of wire with a drop door, 0.85 x 0.30 x 0.32. |
| bird_box | 0.19 x 0.22 x 0.34 | first unnamed; grey, red, sky | Nest box for a trunk or post: back on y 0, bottom at z 0, 0.17 x 0.20 x 0.34. |
| survey_tripod | 0.97 x 0.85 x 1.58 | first unnamed; green | Theodolite on its tripod, 1.55 high, yellow body looking to -y. |
| survey_stakes | 0.50 x 0.41 x 1.80 | first unnamed; navy, coral | Four ranging poles and pegs with ribbon, tied together and leaning at y +0.25. |
| signpost_arms | 1.08 x 0.73 x 2.86 | first unnamed; grey, green, barn | Trail post 2.3 high with three pointed arms (0.75 x 0.16) at z 2.05, 1.84, 1.63, turned 0, 200 and 75 degrees; front face at y -0.076. |
| signpost_board | 1.50 x 0.61 x 2.55 | first unnamed; grey, green, barn | Board on two posts under a small shingled roof, 1.3 wide, board 1.05 x 0.60 centred at z 1.45, face at y -0.055. |
| signpost_stake | 0.36 x 0.36 x 1.55 | first unnamed; grey, green, barn | Low trail marker: split post 1.15 high with a slanted face at z 0.95 (0.14 x 0.22) and a painted blaze. |
| grave_cross_wood | 0.52 x 0.43 x 1.25 | first unnamed; dark, white | Plain wooden cross with a heap of stones at its foot, 1.0 high. |
| cairn_small | 0.50 x 0.48 x 0.59 | first unnamed; dark | Seven flat stones on each other, 0.62 high. |
| cairn_tall | 1.03 x 1.02 x 1.30 | first unnamed; dark | Dry-laid cone of field stones, 1.25 high, with a pointer stone on top. |
| bin_bearproof | 0.86 x 0.69 x 1.18 | first unnamed; sand, rust, grey | Heavy steel litter bin with a hooded, latched lid, 0.72 x 0.70 x 1.15; opens to -y. |
| pallet_wood | 1.20 x 0.81 x 0.14 | first unnamed; grey, teak, dark | Four-way pallet, 1.2 x 0.8 x 0.144. |
| pallet_broken | 1.29 x 1.22 x 0.22 | first unnamed; grey, teak, dark | Pallet with two boards gone and one hanging loose. |
| pallet_stack | 1.26 x 0.90 x 0.73 | first unnamed; grey, teak, dark | Five pallets stacked, a little out of line, 0.73 high. |
| cable_reel | 0.66 x 1.23 x 0.95 | first unnamed; pale, teak | Timber cable reel standing on its rims, 0.95 across, cable wound on it, axle along x, 0.62 wide. |
| cable_drum_steel | 0.69 x 0.66 x 0.58 | first unnamed; red, grey | Small steel hose or cable drum in a floor frame, 0.60 x 0.50 x 0.62, crank on the right. |
| tyre_old | 0.69 x 0.69 x 0.21 | first unnamed; dusty | Worn tyre lying flat, 0.69 across. |
| tyre_leaning | 0.69 x 0.33 x 0.71 | first unnamed; dusty | Tyre leaning back against something at y +0.20. |
| tyre_stack | 0.73 x 0.73 x 0.84 | first unnamed; dusty | Four tyres stacked, 0.84 high. |
| wheel_truck | 1.01 x 1.01 x 0.28 | first unnamed; dusty | Lorry wheel lying down: big tyre with a dished steel rim, 1.0 across. |
| engine_block | 0.83 x 0.62 x 0.70 | first unnamed; rust, sky | Engine out of its car on a timber cradle, 0.75 (x) x 0.55 x 0.80. |
| car_door | 1.00 x 0.32 x 1.01 | first unnamed; sky, red, butter | Rusty car door leaning back at y +0.30, window frame empty, 1.0 x 1.05. |
| car_parts | 1.70 x 0.95 x 0.65 | first unnamed; sky, red, butter | Heap of car scrap: bumper, wheel rim, exhaust, radiator, spring and a wing panel, 1.8 m across. |
| shelf_tins | 1.00 x 0.22 x 0.64 | first unnamed; grey, dark | Plank shelf with tins, jars and a sack: back on y 0, 1.0 x 0.24, two boards at z 0 and 0.36; hang it at 1.2 m. |
| tent_bell | 5.77 x 5.70 x 2.71 | first unnamed; sand, turq, olive | Round canvas tent, 4 m across, wall 0.75, 2.65 high, door to -y with its flaps tied back, centre pole, groundsheet. |
| trailer_camper | 5.29 x 2.44 x 2.49 | first unnamed; coral, butter | Small round-backed travel trailer, 4.3 m body along x, hitch to -x, door and shade side -y, 2.4 high. |
| van_camper | 4.37 x 2.04 x 2.09 | first unnamed; sky, green, red | Rounded camper van, 4.3 m along x, nose to -x, sliding door on -y, roof rack, 2.0 high. |
| awning_camp | 3.54 x 2.19 x 2.31 | first unnamed; coral, navy | Striped shade on two poles, 3.0 wide (x): fixed edge on y 0 at z 0, falls 0.16 to y -1.3; poles 2.1 long below the outer edge. |
| post_number | 0.32 x 0.25 x 1.66 | first unnamed; dark | Site post 1.15 high with a flat plate 0.30 x 0.30 on both sides at z 0.88; faces at y -0.120 and +0.120. |
| map_board | 3.00 x 0.85 x 3.10 | first unnamed; dark | Frame for a map: posts at x -/+1.12, panel 2.06 x 1.57 centred at z 1.485 with its face at y -0.030, shingled roof at 2.45. |
| signpost_name | 0.76 x 0.16 x 1.78 | first unnamed; grey, green | Path post 1.28 high with one name board: 0.74 x 0.17 centred at x 0.05, z 1.08, face at y -0.094. |
| lumber_stack | 1.10 x 3.38 x 0.37 | first unnamed; teak, grey | Sawn boards on two bearers, 3.2 m long (y), 1.0 wide, 0.35 high, ends not quite in line. |
| sawhorse_plank | 2.61 x 1.00 x 0.82 | first unnamed; teak | Two sawhorses with a plank and a hand saw on them, 2.6 m long (x), 0.80 high. |
| ladder_timber | 0.55 x 1.01 x 3.29 | first unnamed; teak, bark | Pole ladder 3.4 m, leaning back: feet at y 0, top at y +0.95, z 3.25. |
| flagpole_yard | 1.66 x 0.31 x 8.15 | first unnamed; navy, coral | Painted pole 7.6 m with a plain two-tone flag hanging in light wind towards +x. |
| pump_end_suction | 2.53 x 1.00 x 1.16 | first unnamed; green, sky, rust | End-suction pump on a plinth, 2.4 long (x): motor at -x, suction flange at x +1.30, z 0.72, discharge flange up at x 0.90, z 1.14. |
| transformer_yard | 2.40 x 1.98 x 2.81 | first unnamed; green, sand | Oil transformer, 2.4 (x) x 2.0 x 2.75: tank, radiator fins on both long sides, conservator, three bushings at x -0.7, 0, 0.7, y -0.25, tops at z 2.67. |
| water_tank_stave | 3.28 x 3.24 x 6.50 | first unnamed; grey, barn | Stave tank on a braced timber stand, 3.2 across the roof, 5.9 high, legs 2.1 apart: seven hoops, cone roof, outlet pipe, ladder on -x. |
| fire_finder | 0.84 x 0.84 x 1.19 | first unnamed; green | Lookout's fire finder: map disc with a sighting bar on a post, 0.84 across, 1.20 high. |
| winder_mine | 4.45 x 4.28 x 2.46 | first unnamed; iron | Winding engine in one: rope drum (axis y, centre x 0, z 1.35, 2.2 across, 2.0 wide), brake ring, spur wheel, bearings, pinion and motor at x -2.65, three hand levers. 4.6 x 3.8 x 2.5. |
| sheave_wheel | 2.04 x 1.04 x 2.04 | first unnamed; iron | Headframe rope wheel, 2.04 across, axle along y through the origin, with two bearing blocks reaching 0.60 down. |
| cage_mine | 1.60 x 1.80 x 3.02 | first unnamed; iron | Man-riding cage, 1.4 x 1.6 x 2.25 with a chain bridle to z 2.95; open to -x and +x. |
| tippler_mine | 2.35 x 1.20 x 2.06 | first unnamed; iron | Rotary tipping frame for one tub: two hoops 2.06 across (axis y, 1.0 apart), centre at z 0.75, joined by angles, on a sleeper base with rollers; the track runs along y. |
| furnace_assay | 1.02 x 1.14 x 1.30 | first unnamed; stone | Small brick muffle furnace with iron doors, 0.95 x 1.05 x 1.05, door to -y, flue stub at the back centre, top 1.30. |
| scale_balance | 0.58 x 0.21 x 0.42 | first unnamed; teak | Brass assay balance on a wooden foot, 0.52 wide, 0.44 high. |
| ingots_gold | 0.74 x 0.84 x 0.30 | one | Thirty bars in two rows on a short pallet, 0.75 x 0.85 x 0.32. |
| gearbox_stand | 2.76 x 1.15 x 1.49 | first unnamed; rust, yellow | Crusher gearbox out for repair, on two trestles: 2.75 long (x), 1.1 deep, 1.45 high. |
| board_tools_shadow | 2.40 x 0.07 x 1.25 | first unnamed; green, white | Shadow board with hand tools, 2.4 wide, 1.25 high, back on y 0, bottom at z 0; hang it at 1.35 m. |
| rack_radio | 0.60 x 0.63 x 1.95 | first unnamed; grey, foam | Valve receiver rack, 0.60 x 0.62 x 1.95, five drawers with dials and knobs to -y. |
| safe_open | 1.26 x 1.53 x 1.28 | first unnamed; black, grey | Office safe standing open and empty but for papers, 0.85 x 0.70 x 1.28; door hinged on the left, turned out towards -y. |
| wheel_wagon | 1.15 x 0.40 x 1.14 | first unnamed; dark, barn | Spoked wagon wheel leaning back at y +0.30, 1.16 across. |
| wagon_broken | 5.73 x 3.58 x 1.39 | first unnamed; dark, barn | Farm wagon that lost a wheel: bed 3.4 (x) x 1.4 tilting to -y, pole on the ground at +x, the fourth wheel lying at (1.5, -1.9). 1.6 high. |
| well_covered | 3.24 x 2.32 x 3.09 | first unnamed; dark | Stone well, 2.3 across, kerb 0.90 high, half closed with boards and a stone, windlass under a shingle roof 2.65 high. |
| windsock_pole | 2.81 x 0.86 x 6.78 | first unnamed; red | Pole 6.2 m with a striped sock blowing towards +x, half filled. |
| solar_rack | 4.36 x 2.53 x 2.97 | first unnamed; rust | Eight panels in two rows on a steel frame, 4.5 wide (x), tilted 37 degrees to -y, 0.55 to 2.7 high. |
| wind_generator | 7.32 x 7.18 x 10.55 | first unnamed; rust | Small wind turbine on a guyed mast, hub at 9.5 m, three blades 1.35 m facing -y, guys out to 4.2 m. |
| telescope_refractor | 2.38 x 1.43 x 2.84 | first unnamed; green | Observatory refractor on its pier: tube 3.9 m, aimed to +x and 38 degrees up, axis at (0, 0.42, 1.32); pier foot at z -0.70. |
| telescope_tripod | 0.66 x 0.66 x 1.32 | first unnamed; white, brass | Field glass on a tripod, 1.32 high, looking to -y. |
| radar_sail | 9.05 x 3.74 x 3.66 | first unnamed; rust | Search radar aerial, 9 m wide, 3.3 high, curved mesh facing -y on its turntable; origin on the turning axis 1.7 above the pedestal, feed horn at y -2.9. |
| press_baling | 8.10 x 4.01 x 2.10 | first unnamed; red | Car baling press, 8.0 (x) x 3.2 x 2.1: open trough, ram, two cylinders, power pack on +y. |
| mast_flood | 1.40 x 0.36 x 7.92 | first unnamed; rust | Yard flood mast 7.6 m with two lamp heads at x -0.5 and +0.5, z 7.25, glass down and to -y. |
| log_deck | 5.96 x 3.30 x 2.17 | first unnamed; pine, grey, dark | Felled trunks in a pile, 5.8 long (x), 3.1 wide, 1.75 high, held by four stakes. |
| stump_felled | 1.01 x 1.03 x 1.06 | first unnamed; pine, grey, dark | Big stump with roots, saw cut, hinge splinters and moss-dark bark, 0.95 across, 0.75 high. |
| log_kerb | 2.21 x 0.27 x 0.30 | first unnamed; pine, grey, dark | Half sunk parking log, 2.2 long (x), pinned with two iron bars. |
| box_buried | 0.76 x 0.59 x 0.77 | first unnamed; rust | Ammunition-type tin in a dug hole, lid open: papers, a cloth and a tin inside. 0.70 x 0.42, rim 0.20 above the ground, lid to z 0.60. |
| post_lantern_rough | 0.14 x 0.49 x 2.31 | first unnamed; grey, dark | Weathered post 2.0 high with an arm to -y, its hook at y -0.36, z 1.88; 0.3 more in the ground. |
| gravestone_round | 0.68 x 0.26 x 0.96 | first unnamed; dark, pale | Headstone with a round top, 0.55 x 0.90; face at y -0.05. |
| gravestone_shoulder | 0.48 x 0.15 x 0.92 | first unnamed; dark, pale | Slate with shoulders, sunk and leaning back a little, 0.50 x 0.78. |
| gravestone_cross | 0.62 x 0.46 x 1.28 | first unnamed; dark, pale | Stone cross on two steps, 0.62 wide, 1.25 high. |
| gravestone_broken | 0.73 x 0.92 x 0.60 | first unnamed; dark, pale | Snapped headstone: jagged stump, the top lying in front. |
| tank_pressure | 1.73 x 1.82 x 3.24 | first unnamed; sky, rust, olive, steel | Upright pressure vessel on legs and skirt, 1.7 across, 3.05 high, manhole and gauge to -y. |
| tank_propane | 3.20 x 1.13 x 1.64 | first unnamed; sky, rust, olive, steel | Gas tank 3.2 long (x), 1.0 across, on two concrete saddles, dome with valves on top. |
| tank_day | 1.40 x 0.87 x 1.86 | first unnamed; sky, rust, olive, steel | Wall-side fuel tank on two trestles, 1.4 long (x), 0.8 across, 1.85 high, sight glass and tap to -y. |
| tank_fuel_bunded | 7.19 x 2.34 x 3.98 | first unnamed; sky, rust, olive, steel | Bulk diesel tank, 6.8 long (x), 2.3 across, centre at z 1.65 on two saddles; manhole, vent and outlet at x +2.7. |
| tank_corrugated | 3.10 x 3.12 x 3.00 | first unnamed; sky, rust, olive, steel | Rainwater tank in ribbed sheet, 2.76 across, 2.75 high, conical lid, tap to -y, on a slab 0.25. |

| **Sable Bay (kit-bay)** | | first version = no name in scripts | Teak, linen, stone, rope. Rocks, driftwood, wrack, fences and boats reach below z 0: sink or tilt them into the ground (see `Sand`, `Fence` in cove.cs) |
| lounger_teak | 0.80 x 1.98 x 0.91, feet to -y | white, sand, silver, navy | pools, private beach |
| table_side_teak | 0.47 x 0.46 x 0.44 (carafe to 0.66) | teak, silver, dark | beside loungers, terraces |
| daybed_woven | 2.13 x 1.71 x 0.85 | natural, white, grey | cabanas, pool decks |
| chair_rope_round | 0.95 x 0.91 x 0.79 | sand, white, navy, foam | terraces, sand, balconies |
| sofa_teak_low, table_teak_low | 2.07 x 0.84 x 0.81; 1.20 x 0.68 x 0.33 | white silver sand; teak silver dark | terraces of villas and hotels |
| chair_teak_dining | 0.58 x 0.61 x 0.88 | white, silver, navy, sand | outdoor dining |
| table_teak_dining, table_teak_round | 1.60 x 0.92 x 0.75; 0.95 round x 0.74 | teak, silver, dark | outdoor dining |
| bench_timber_heavy | 1.80 x 0.40 x 0.45 | teak, silver, pale | paths, porches |
| bench_curved_stone | arc 2.97 x 0.89 x 0.44, fire 2.15 m in front | teak, silver | round a fire or fountain |
| parasol_square_timber | 2.95 square, 2.86 high, edge 2.12 | white, sand, navy | terraces, sand |
| cabana_linen | 3.4 x 3.8 x 2.72, floor z 0.16, empty | white, painted, sand | private beach, hotel pools |
| firebowl_stone | 1.24 round x 0.50 | pale, dark | terraces, beach |
| basket_towels, lantern_teak, light_path_teak | 0.61 x 0.43 x 0.56; 0.25 x 0.25 x 0.50; 0.68 high | white navy foam; teak silver white; teak silver dark | pools, decks, garden paths |
| shower_teak | 1.05 x 1.14 x 2.35 | white, silver, navy | beach access, pools |
| bike_basket | 0.64 x 1.81 x 1.04, front to -y | cream, sage, navy, white | villas, bay |
| boat_cabin_cruiser | 9.2 x 2.95, waterline z 0.52 | navy, white, green | jetties, marina |
| boat_launch_varnished | 6.57 x 2.10, waterline z 0.36 | mahogany, navy, white | jetties, boat houses |
| boat_rowing_clinker | 3.82 x 1.44, waterline z 0.20 | white, varnished, faded | jetties, sand, lake |
| boat_wreck, chest_gold | 5.6 x 2.0; 0.78 x 0.52 | grey dark; dark | the secret in the dunes |
| post_mooring, lifebuoy_post, locker_deck_teak | 0.98 high; 1.75 high; 1.50 x 0.74 x 0.58 | grey dark; red white coral; teak silver white | jetties, harbour |
| driftwood_log, driftwood_fork, driftwood_root | 3.9, 2.8, 1.5 long | grey, pale | tide lines |
| rock_beach_flat, rock_beach_tall, rock_beach_group | 2.4, 1.7, 2.5 wide | grey | half buried on shores and slopes |
| wrack_long, wrack_thin, wrack_heap | 4.2, 5.0, 2.2 long, 0.08 high | brown, dry | tide lines, not solid |
| fence_dune, fence_dune_worn | bay of 2.40 along x, 1.0 high | grey, teak | dune edges |
| sign_timber_wide, sign_timber_post, sign_crossing_timber, sign_map_timber | boards 2.60 x 1.30, 0.78 x 0.48, 0.60 square, 1.60 x 1.15 | navy, silver, green (map: navy, silver) | bay signs; lettering stays in the script |
| bottles_bar_row | 1.20 x 0.12 x 0.33 | mixed, dark | bar shelves |
| towel_flat, towel_rumpled, towel_bunched, towel_hung, towel_roll | 0.92 x 1.75; 1.0 x 1.3; 0.9 x 0.9 x 0.27; over a rail 0.8 m high; 0.42 | stripes, border, waves, sun, palm, border_coral, border_navy | sand, decks, rails |
| towel_pair | 2.2 x 1.8 | sun_border, stripes_navy, palm_coral, waves_stripes | couples on the sand |
| parasol_rib, parasol_tilt, parasol_folded, parasol_bag | 2.7 x 2.35; 2.3 x 2.2; 2.36 high; 1.35 long; poles reach z -0.45 | coral turq butter navy green; white foam coral sky; white turq coral navy; navy coral foam | sand |
| parasol_palapa, parasol_palapa_table (with table and four stumps) | 3.8 across, 3.4 high, post to z -0.6 | straw, weathered, golden | beach bars, picnic sand |
| lounger_sling, lounger_low, lounger_low_pair | 0.66 x 1.88; 0.66 x 1.68; 1.6 x 1.8 | white stripe coral navy; foam coral navy butter | sand, yards, decks |
| chair_low, chair_low_pair | 0.64 x 0.75 x 0.78; 1.75 wide | coral, navy, stripe, green, butter | sand |
| table_cafe_cast, stool_bar_cane, stool_bar_trio, stool_bar_dished, stool_folding | 0.72 x 0.74; 0.75 high; 2.4 wide; 0.76 high; 0.42 high | 4; natural dark pale; same; teak turq white coral; stripe coral navy green | cafes, bars, sand |
| cooler_hard, cooler_hard_open, cooler_wheeled, cooler_soft | 0.64 x 0.39 x 0.41; 0.74 high; 0.85 high; 0.48 x 0.29 x 0.40 | red sky turq sand; same; navy coral foam; sky navy coral green | beach, porches |
| bag_tote, bag_straw, bag_duffel | 0.50, 0.48, 0.54 wide | white stripe navy butter; natural white brown; navy coral green sand | beach, changing rooms |
| flipflops, hat_straw, sunglasses, suncream, paperback, bottle_water, beach_ball, bucket_spade, snorkel_set, radio_portable, frisbee | real size, 190 to 1,340 triangles | 3 or 4 each | beside towels, on tables |
| spread_couple, spread_family, spread_surfer, spread_reader | 1.2 x 0.9, several things in one object, reached from -y | red sky turq; sky coral sand; navy green coral; natural white brown | beside towels |
| surfboard_long, _short, _fish; the same with _up | 2.75, 1.88, 1.70; lying on the deck; _up stands on its tail, deck to -y | butter, white, sky, foam, coral | beach, shops, walls |
| rack_surfboard, surfboard_quiver, surfboard_quiver_three | 3.3 x 1.0 x 1.8; four or three boards 0.72 m apart, at y -0.26, z 0.36, leaning back 17.7 degrees | grey teak white; butter sky; sky butter | rentals |
| bodyboard, rescue_board | 0.53 x 1.06; 0.64 x 3.1 standing | turq coral navy butter; butter white | beach, towers |
| rack_boards_drying, stand_shaping, rack_rods, floats_string, taps_beer, bottles_row | 2.9 x 1.6 x 1.8; 2.75 long; 1.9 x 2.5 (wall); 1.7 (wall); 0.46; 1.6 | mixed sea; one; one; one; white grey; one | workshop, bait shop, bars |
| volleyball_net, flag_beach | 12.7 wide, top 2.43, posts to z -0.8; 2.7 high, to z -0.6 | butter navy; surf yellow red green | courts, surf zone, towers |
| rescue_can, ring_buoy | on a wall or rail: back y 0, middle z 0.75 | red butter; coral white | towers, jetties |
| wheelchair_beach | 0.90 x 1.42 x 1.06 | turq, coral | beach access |
| fire_ring_concrete, fire_ring_stone, fire_circle, fire_circle_stone | 1.6 across; 1.7; with driftwood seats 5.0 across | grey sand; sand grey | evening corners |
| driftwood_seat, bench_driftwood, sandcastle | 1.85 long; 1.73 long; 1.4 x 1.1 x 0.68 | grey pale; grey pale; coral turq butter | sand |
| canoe_outrigger, kayak, boat_dory, boat_dory_cradle | 2.8 x 8.4 x 1.24; 0.76 x 3.1; 1.64 x 5.1 x 1.0; on trestles 1.72 high; bow to +y | red turq butter; butter coral turq; turq white coral | sand, yards |
| shower_post_steel, shower_post_timber, shower_post_twin | on a pan 1.84 across, 2.4 high; twin without pan, heads along y | steel white turq; grey teak white; steel white turq | beach access |
| stall_ice, stall_tickets, stall_toss, stall_dogs | fittings of the pier stalls, origin at the stall's corner | one each | pier only |
| tiki_post, bin_wheelie, wetsuit_hung | 0.74 x 2.0; 0.60 x 0.76 x 1.03; hook top at z 1.70 | dark pale; navy green grey; black navy | beach bar, back yards, rails |
| ferris_wheel | 20.7 x 5.8 x 21.2, axle along y at z 11.8 | one | the pier |
| play_swing_steel | 3.6 x 2.0 x 2.4 | sky, red, green, turq | playgrounds |
| play_swing_nest | 3.0 x 2.1 x 2.4 | red, navy, green, sand | playgrounds, parks |
| play_slide_tower | 1.6 x 5.2 x 3.4 (slide to -y, steps behind) | primary, coast, forest, night | playgrounds |
| play_slide_steel | 1.0 x 4.8 x 2.6 (slide to -y) | red, sky, green | older playgrounds |
| play_seesaw | 0.6 x 3.4 x 1.3 | red, sky, green, butter | playgrounds |
| play_rider_seahorse, play_rider_tug | 0.5 x 0.9 x 1.0 | coral, turq, butter, green, red | playgrounds |
| play_dome | 3.0 x 3.2 x 1.6 | primary, coast, forest | playgrounds |
| play_roundabout | 2.2 x 2.2 x 0.9 | primary, coast, forest | playgrounds |
| play_sandpit | 3.4 x 3.4 x 0.4 | red, turq, green | playgrounds |
| play_balance | 1.5 x 4.4 x 0.4 | red, turq, green | playgrounds, trails |
| play_monkey_bars | 1.2 x 3.4 x 2.3 | sky, red, green, turq | playgrounds |
| fountain_town | 11.9 across x 5.1; rim 0.80; water z 0.60 r 5.20, z 2.22 r 2.36, z 3.62 r 1.18 | lime, grey, white, terra | Union Square |
| fountain_round | 3.4 across x 1.25; rim 0.46; water z 0.38 r 1.34 | dark, lime, white | modern squares |
| fountain_wall | 1.2 x 0.7 x 2.0, back on y 0; rim 0.62; water z 0.55 half circle r 0.46 round y -0.12 | lime, white, grey | courtyards |
| fountain_anchor | 4.6 across x 3.9; rim 0.60; water z 0.47 r 1.78 | white, navy, coral | Anchor Plaza |
| fountain_drink_pillar | 0.5 across x 1.0 | green, black, navy, turq | parks |
| fountain_drink_steps | 1.0 x 0.4 x 1.2 | grey, sky, sand, coral | promenade, schools |
| ferris_frame, ferris_rotor, ferris_gondola | frame 11.6 x 7.2 x 12.3, hub at 11.8; rotor 18.8 across, origin at the hub; gondola origin at its pin, 16 at r 9.3 | white, turq / white, turq / coral, butter, turq, sky | three-part wheel that can turn (the pier uses ferris_wheel) |
| ride_carousel | 6.8 across x 4.9 | coral, navy, turq | pier, fairs |
| boat_skiff | 2.1 x 5.5 x 1.7; afloat 0.24 | turq, navy, coral, sand, green | marina, bay, lake |
| boat_fishing | 3.3 x 8.7 x 5.0; afloat 0.70 | navy, red, green, sky | harbour, marina |
| boat_dinghy_sail | 1.6 x 4.5 x 6.1; afloat 0.16 | white, coral, sky, butter | marina, lake |
| boat_sloop | 2.5 x 7.5 x 10.8, fin 0.9 below z 0; afloat 0.42 | navy, turq, green, coral | marina, bay |
| boat_cruiser | 2.9 x 8.3 x 2.6; afloat 0.48 | navy, sand, black, turq | marina, bay |
| boat_tender | 1.7 x 3.5 x 1.0; afloat 0.14 | grey, white, red, navy | rescue, marina |
| boat_kayak | 0.6 x 3.7 x 0.5; afloat 0.11 | coral, butter, turq, green, red | lake, rental |
| boat_kayak_rack | 3.7 x 0.9 x 1.7, along x | coral, turq, green | rental, lake |
| boat_pedal | 1.5 x 2.9 x 1.8; afloat 0.20 | turq, coral, butter, sky | lake, beach |
| boat_jetski | 1.2 x 3.1 x 1.1; afloat 0.27 | red, turq, butter, navy | marina, bay |
| boat_covered | 1.9 x 4.7 x 1.2 | navy, coral, turq, sky, green | racks, trailers, yards |
| boat_trailer | 1.9 x 5.6 x 1.0; keel rests at 0.56, transom at y 2.3 | grey, white, navy | under boats up to 5.5 m |
| boat_cradle | 1.7 x 2.4 x 0.6; keel rests at 0.22 | grey, teak, pale | under boats ashore |
| boat_hoist | 4.0 x 4.6 x 4.1; keel hangs at 1.75 | sky, butter, white | boat yards |
| fender_long | 0.2 x 1.05, line top at z 0 | white, navy, coral | moored boats |
| rope_coil | 0.7 x 0.8 x 0.2 | sand, white, navy | jetties |
| cart_ice_cream | 1.9 x 1.9 x 2.4 | coral, foam, sky, butter | squares, beach |
| cart_hot_dog | 2.1 x 1.1 x 2.3 | red, coral, navy, green | downtown, squares |
| truck_taco | 6.5 x 3.4 x 3.1; hatch to -y, name set by the map | coral, turq, butter, navy | market, car parks |
| arcade_upright | 0.7 x 0.75 x 1.85 | navy, red, turq, butter, white | arcade, bars |
| arcade_racer | 0.75 x 1.65 x 1.75 | red, navy, turq, white | arcade |
| arcade_prize | 0.9 x 1.0 x 1.9 | coral, navy, turq | arcade, pier |
| arcade_ball_lane | 1.0 x 3.6 x 2.1 | navy, red, turq | arcade |
| table_pool | 2.6 x 1.45 x 0.9, along x | green, navy, red, turq | bars |
| game_table_tennis | 2.7 x 1.6 x 0.9, along x | navy, turq, green, dark | parks |
| game_hoop | 1.8 x 2.4 x 4.0; court to -y, ring at y -1.29, post at y 0.70 | grey, navy, turq, black | courts |
| booth_ticket | 1.8 x 1.8 x 2.9 | coral, turq, navy, red | pier, fairs, car parks |
| booth_photo | 1.75 x 0.8 x 2.0 | navy, coral, turq | pier, station |
| stand_ring_toss | 2.0 x 0.7 x 1.3 | turq, red, navy | fairs |
| stand_prizes | 2.0 x 0.3 x 0.4 | bright, soft, dark | shelves, stalls |
| **Street, garden, cafe, market, farm (kit-street)** | front -y, foot z 0 unless noted | FIRST version = default: write the model without a colon | details and mounting heights in the docstrings of tools/kit_street.py |
| bench_park_cast | 1.60 x 0.63 x 0.88 | town (default), green, white, old | Park bench, 1.60 wide: cast iron ends with scrolled arms, timber slats. For: parks, squares, porches |
| bench_plank | 1.50 x 0.60 x 0.87 | raw (default), grey, dark, red, foam | Farm bench, 1.50 wide: thick planks, sawn legs, one wide back board. For: parks, squares, porches |
| bench_curved | 2.21 x 0.72 x 0.77 | teak (default), pale, dark | Modern curved bench, chord 2.0: five long bent slats and a low back on steel blades. The hollow side is the front. For: parks, squares, porches |
| bench_stone_block | 1.70 x 0.46 x 0.45 | concrete (default), sand, dark | Backless bench, 1.70 wide: a dressed stone slab on two blocks. For: parks, squares, porches |
| bench_timber_block | 1.80 x 0.50 x 0.45 | teak (default), grey, dark, white | Backless bench, 1.80 wide: squared beams on two steel hoops. For: parks, squares, porches |
| bin_slatted | 0.52 x 0.52 x 0.87 | teak (default), grey, green, white | Round litter bin with timber staves, 0.93 high. For: streets, paths |
| bin_hooded | 0.45 x 0.45 x 1.10 | green (default), black, navy, grey | Steel post-mounted litter bin with a domed hood and two mouths, 1.10 high. For: streets, paths |
| bin_square | 0.45 x 0.45 x 1.05 | black (default), teak, white, red | Square litter bin with a pitched lid and a front mouth, 1.05 high. For: streets, paths |
| bin_basket | 0.44 x 0.49 x 1.00 | green (default), grey, black | Open wire basket on a post, 0.95 high, for paths and picnic places. For: streets, paths |
| pot_round | 0.42 x 0.42 x 0.38 | clay (default), pale, white, blue | Round clay pot with a thick rim, 0.42 across, 0.38 high; soil at 0.33. For: doorways, terraces |
| pot_belly | 0.63 x 0.52 x 0.61 | clay (default), sand, turq, dark | Bellied garden jar with bands and two lugs, 0.52 across, 0.60 high; soil at 0.53. For: doorways, terraces |
| pot_tall | 0.38 x 0.38 x 0.75 | dark (default), concrete, white, rust | Tall tapered modern planter, 0.38 square, 0.75 high; soil at 0.69. For: doorways, terraces |
| planter_square | 0.61 x 0.61 x 0.67 | raw (default), white, grey, green | Square timber planter with corner posts and ball caps, 0.62 square, 0.62 high; soil at 0.52. For: squares, terraces |
| planter_trough | 1.25 x 0.39 x 0.45 | raw (default), grey, white, dark, rust | Long planter box on feet, 1.20 x 0.36, 0.44 high; soil at 0.38. For: squares, terraces |
| planter_bowl | 1.20 x 1.20 x 0.55 | concrete (default), sand, dark | Wide cast concrete bowl for squares, 1.20 across, 0.55 high; soil at 0.47. For: squares, terraces |
| bollard_cast | 0.24 x 0.24 x 1.00 | black (default), green, white, grey | Classic cast bollard with rings and a ball, 1.00 high. For: streets, gates |
| bollard_steel | 0.18 x 0.18 x 0.95 | grey (default), black, steel, butter | Plain steel post with a sloped cap and a pale band, 0.95 high. For: streets, gates |
| bollard_timber | 0.16 x 0.16 x 0.90 | raw (default), grey, dark, white | Square timber post with a chamfered head and a steel strap, 0.90 high. For: streets, gates |
| bollard_stone | 0.33 x 0.33 x 0.75 | concrete (default), sand, dark | Stout concrete bollard with a rounded head, 0.75 high. For: streets, gates |
| rack_hoops | 1.60 x 0.80 x 0.78 | steel (default), black, green | Three steel hoops on a floor rail for six bicycles, 1.60 wide. For: cycle parking |
| rack_wave | 1.95 x 0.15 x 0.90 | steel (default), turq, black | One bent tube in waves for five bicycles, 1.80 wide. For: cycle parking |
| rack_ring | 0.41 x 0.16 x 0.92 | black (default), steel, navy | City post with a ring for two bicycles, 0.92 high. For: cycle parking |
| bicycle_cruiser | 0.68 x 1.80 x 1.02 | turq (default), red, butter, foam | Beach and town cruiser with swept bars, guards and a wire basket; 1.78 long, 1.05 high. For: beside racks and houses |
| bicycle_trail | 0.71 x 1.77 x 0.97 | red (default), green, grey, coral | Trail bicycle: sloping top tube, fat tyres, flat bars; 1.77 long, 1.02 high. For: beside racks and houses |
| bicycle_road | 0.45 x 1.67 x 0.98 | navy (default), white, black, sky | Slim road bicycle with dropped bars; 1.68 long, 1.00 high. For: beside racks and houses |
| lamp_globe_twin | 1.44 x 0.37 x 4.50 | white (default), black, green | Town lamp, 4.45 high: turned post, cross arm along x with two globes at 0.55 (globe centres at z 4.37). For: streets, squares, paths |
| lamp_classic | 0.78 x 0.48 x 4.15 | black (default), green, grey | Downtown lamp, 4.15 high: fluted post, one lantern with a finial (light centre at z 3.72). For: streets, squares, paths |
| lamp_bollard | 0.17 x 0.17 x 0.80 | black (default), grey, brass | Garden path light, 0.80 high (light centre at z 0.66). For: streets, squares, paths |
| lantern_box | 0.20 x 0.27 x 0.36 | black (default), white, brass, green | Square coach lantern on a wall plate; back on y 0, plate centred at z 0 (hang it at 1.9 to 2.1). Light centre at y -0.17, z -0.02. For: house and shop walls |
| lantern_barn | 0.35 x 0.59 x 0.34 | green (default), black, red, steel | Gooseneck barn light; back on y 0, plate centred at z 0 (hang it at 2.4 to 2.8). Shade mouth at y -0.42, z 0.02. For: house and shop walls |
| lantern_cylinder | 0.10 x 0.15 x 0.26 | black (default), steel, white | Modern up-and-down wall light; back on y 0, centred at z 0 (hang it at 1.9 to 2.2). Light at y -0.10. For: house and shop walls |
| mailbox_arched | 0.19 x 0.52 x 1.32 | black (default), white, green, steel, sky | Kerbside mailbox with a round top on a braced timber post, 1.30 high. For: homes |
| mailbox_square | 0.23 x 0.46 x 1.31 | grey (default), teak, white, navy | Modern kerbside mailbox: flat steel box on a slim post with a newspaper tray, 1.27 high. For: homes |
| mailbox_gable | 0.27 x 0.44 x 1.34 | red (default), foam, sand, blue | Home-made kerbside mailbox shaped like a small house, on a turned post, 1.38 high. For: homes |
| mailbox_wall | 0.39 x 0.14 x 0.38 | black (default), white, green, red | House mailbox for a wall: back on y 0, bottom at z 0 (hang it at 1.15); 0.36 wide, 0.30 high, with a newspaper hook. For: homes |
| mailbox_bank | 1.00 x 0.45 x 1.56 | grey (default), sand, green | Twelve apartment letter boxes with a parcel door on two legs, 0.95 x 0.42, 1.55 high. For: homes |
| newsbox_pedestal | 0.50 x 0.46 x 1.30 | red (default), sky, butter, green | Newspaper box on a pedestal with a sloped face, 0.50 wide, 1.25 high. For: pavements |
| newsbox_rack | 0.44 x 0.40 x 1.02 | navy (default), coral, white | Low free-paper box with a rounded top and an open shelf, 0.44 wide, 1.02 high. For: pavements |
| picnic_long | 1.80 x 1.50 x 0.76 | raw (default), grey, dark, green | Picnic bench, 1.80 long x 1.50: A-frame legs, five top boards, fixed seats. For: gardens, parks |
| picnic_round | 1.44 x 1.44 x 0.76 | green (default), turq, sand | Round steel picnic table, 1.05 across the top, four fixed round seats on arms; 1.90 across, 0.76 high. For: gardens, parks |
| swing_porch | 1.45 x 0.71 x 2.10 | white (default), raw, dark, green | Porch swing for two, 1.45 wide, hung on ropes from a ceiling 2.45 above the floor; seat at 0.44. For: gardens, porches, farms |
| table_garden_slat | 1.60 x 0.85 x 0.74 | teak (default), grey, white, dark | Long garden table with a slatted top, 1.60 x 0.85 x 0.74. For: gardens |
| table_garden_round | 0.91 x 0.91 x 0.73 | white (default), black, green | Round garden table of pierced steel, 0.90 across, 0.73 high, with a hole for a parasol. For: gardens |
| grill_kettle | 0.71 x 0.62 x 0.97 | black (default), red, navy | Kettle barbecue on three legs with wheels, 0.60 across, 1.02 high. For: gardens, terraces |
| grill_gas | 1.32 x 0.60 x 1.13 | black (default), steel, red | Gas barbecue with a rolled hood, side shelves and a cupboard, 1.32 wide, 1.14 high. For: gardens, terraces |
| wheelbarrow_garden | 0.67 x 1.59 x 0.64 | green (default), red, steel, rust | Builder's and gardener's barrow, 1.45 long, wheel towards -y, 0.62 wide, 0.64 high. For: gardens, porches, farms |
| hose_reel | 0.49 x 0.30 x 0.80 | green (default), grey, turq | Garden hose on a wall reel: back on y 0, centre of the drum at z 0 (hang it at 0.95); 0.50 across, the hose end hangs 0.55 down. For: gardens, porches, farms |
| bird_bath | 0.56 x 0.56 x 0.80 | concrete (default), sand, dark | Stone bird bath on a turned foot, 0.56 across, 0.80 high, with water. For: gardens, porches, farms |
| mat_door | 0.75 x 0.45 x 0.02 | coir (default), grey, red, green | Coir door mat with a dark border and bands, 0.75 x 0.45, 0.018 thick. For: gardens, porches, farms |
| awning_bracket | 0.05 x 0.80 x 0.66 | black (default), white, green | Wrought bracket under a canopy or awning: back on y 0, top bar at z 0, reaching 0.80 out and 0.62 down. For: gardens, porches, farms |
| sign_street_pole | 1.30 x 1.30 x 2.95 | green (default), navy, white | Pole for two street names, 2.95 high: blade along x at z 2.70 (1.30 x 0.21), blade along y at z 2.46. The names are set by the map script. For: streets |
| notice_board | 1.56 x 0.65 x 2.10 | raw (default), white, dark | Village notice board under a small shingled roof, 1.45 wide, 2.10 high, with pinned papers. For: gardens, porches, farms |
| firepit_bowl | 0.92 x 0.88 x 0.43 | rust (default), black, steel | Steel fire bowl on three legs with ash and charred logs, 0.85 across, 0.42 high. For: gardens, porches, farms |
| signal_head | 0.56 x 0.44 x 1.32 | red (default), amber, green | Three-light signal head with back plate and visors, 0.56 x 1.32. Hung from its top: z 0 is the top of the housing, body down to -1.08; lights face -y. For: streets |
| signal_walk | 0.42 x 0.39 x 2.03 | stop (default: orange hand), walk (white figure), off | Pedestrian signal on a pole side with its push button below; back on y 0, housing centred at z 0, button at z -1.7. Mounting height 2.8. For: streets |
| screen_cinema | 9.05 x 0.19 x 9.2 (frame 5.32 high) | one | Flown cinema screen, picture 8.53 x 4.80; placed and moved by tools/living.cs. For: theatre |
| panel_cinema, button_cinema | 0.62 x 0.42 x 1.18; 0.062 across | one; green (default), red, amber, white | Cinema control post and its push buttons. For: theatre |
| signal_pole | 0.44 x 0.43 x 6.50 | grey (default), black, green | Column for signals, 6.50 high, with base plate and access door. For: streets |
| signal_arm | 5.96 x 0.16 x 0.47 | grey (default), black, green | Mast arm along +x from the column axis: 6.00 long, rising 0.35, tapered. Scale x only for other lengths. For: streets |
| sign_mast_blade | 2.10 x 0.13 x 0.62 | green (default), navy | Street name board for a mast arm, 2.10 x 0.38, hung by two straps: z 0 is the arm, the board's middle at z -0.36. Both faces are blank for lettering at y -0.022 and +0.022. For: streets |
| sign_plate_large | 0.60 x 0.07 x 2.76 | white (default), butter | Traffic plate 0.60 x 0.75 on a perforated post: middle at z 2.35, blank face at y -0.040, total height 2.78. For: streets |
| sign_plate_small | 0.32 x 0.08 x 2.50 | red (default), green | Parking plate 0.32 x 0.46 on a round post: middle at z 2.20, blank face at y -0.044, total height 2.50. For: streets |
| parking_meter_single | 0.17 x 0.15 x 1.42 | grey (default), navy, green | Single parking meter, 1.42 high. For: kerbs |
| parking_meter_twin | 0.42 x 0.15 x 1.44 | grey (default), black, navy | Two parking meters on one post, 0.42 wide, 1.44 high. For: kerbs |
| parking_paystation | 0.40 x 0.32 x 1.72 | navy (default), grey, green | Pay station for a parking row, 0.34 x 0.28, 1.72 high. For: kerbs |
| hydrant_classic | 0.43 x 0.37 x 0.72 | red (default), butter, white | Stout fire hydrant, 0.73 high, pumper outlet to -y. For: kerbs |
| hydrant_slim | 0.43 x 0.37 x 0.82 | red (default), butter, green | Taller, slimmer fire hydrant, 0.83 high. For: kerbs |
| postbox_round | 0.54 x 0.60 x 1.32 | navy (default), green, red | Round-topped letter collection box, 0.58 wide, 1.32 high. For: pavements |
| postbox_square | 0.54 x 0.52 x 1.28 | navy (default), grey, red | Square parcel and letter box with a sloped hood, 0.52 wide, 1.28 high. For: pavements |
| phone_booth | 0.94 x 0.95 x 2.34 | grey (default), red, green | Glazed telephone booth with an open front, 0.92 square, 2.28 high. For: pavements, stations |
| phone_pedestal | 0.60 x 0.57 x 2.06 | navy (default), grey, black | Open telephone on a post with a rounded acoustic hood, 0.60 wide, 2.05 high. For: pavements, stations |
| cabinet_utility_double | 1.24 x 0.49 x 1.35 | green (default), grey, sand | Two-door telephone and signal cabinet, 1.20 x 0.45, 1.35 high. For: pavements, yards |
| cabinet_utility_slim | 0.48 x 0.29 x 1.10 | grey (default), green, black | Slim electricity pillar, 0.46 x 0.26, 1.10 high. For: pavements, yards |
| cabinet_transformer | 1.24 x 1.04 x 0.92 | green (default), grey, sand | Low padmount transformer box, 1.10 x 0.90, 0.92 high, with a sloped lid. For: pavements, yards |
| bus_shelter_flat | 4.16 x 1.54 x 2.48 | black (default), grey, green | Bus shelter with a flat roof and glass on three sides, 4.10 x 1.45, 2.48 high; back at y +0.70, open to -y. Blank route board inside at the right, face at y 0.655, z 1.45. For: bus stops |
| bus_shelter_arched | 3.66 x 1.60 x 2.68 | green (default), navy, black | Bus shelter with a barrel roof on curved ribs and a half-high back wall, 3.60 x 1.50, 2.66 high; back at y +0.70. Board as in the flat one, at x 1.25. For: bus stops |
| bus_stop_flag | 0.61 x 0.14 x 2.80 | navy (default), red, green | Bus stop pole with a flag to +x and a timetable case, 2.80 high. Flag 0.42 x 0.50, middle at x 0.25, z 2.48, faces y -0.014 and +0.014. For: bus stops |
| tree_grate_bars | 1.24 x 1.24 x 0.04 | black (default), rust, grey | Cast grate for a street tree, 1.24 square with a 0.42 opening; 0.03 thick, laid on the pavement. For: street trees |
| tree_grate_round | 1.26 x 1.26 x 1.36 | black (default), green, grey | Round cast grate for a street tree, 1.24 across with a 0.44 opening and an upright guard, 1.35 high. For: street trees |
| lamp_street_arm | 0.52 x 2.53 x 7.45 | black (default), green, grey | Old-style street light, 7.45 high: fluted base, scrolled arm, bell shade 2.05 out towards -y (light centre at z 6.75). For: streets, squares, paths |
| lamp_street_slim | 0.34 x 2.51 x 7.25 | grey (default), black, steel | Modern street light, 7.30 high: tapered post, straight arm, flat head 2.10 out towards -y (light centre at z 7.12). For: streets, squares, paths |
| table_cafe_round | 0.68 x 0.68 x 0.74 | stone (default), dark, white, teak | Round cafe table on a cast foot, 0.68 across, 0.74 high. For: cafes |
| table_cafe_square | 0.65 x 0.64 x 0.74 | teak (default), dark, green, white | Square slatted cafe table with folding legs, 0.65, 0.74 high. For: cafes |
| parasol_cafe | 2.60 x 2.60 x 2.57 | red (default), green, sand, navy | Round cafe parasol with a valance on a cast base, 2.60 across, 2.55 high (free height 1.98). For: cafes |
| stall_market | 2.56 x 1.88 x 2.55 | sea (default), coral, navy, green | Market stall with a striped pitched cloth, 2.40 x 1.60, 2.55 high; counter at 0.86, goods side towards -y. For: markets, squares |
| stall_steps | 1.90 x 1.04 x 0.94 | orchard (default), citrus, greens | Greengrocer's stepped rack with nine crates of fruit, 1.90 x 1.10, 1.02 high, falling towards -y. For: markets, squares |
| stall_cart | 1.82 x 1.04 x 2.14 | red (default), raw, green | Vendor's hand cart with two spoked wheels, shelf and small awning, 1.75 long (x), 0.95 deep, 2.15 high. For: markets, squares |
| trough_steel | 1.82 x 0.72 x 0.58 | steel (default), grey, rust | Round-ended galvanised stock tank, 1.80 x 0.70, 0.60 high, with water. For: farm yards, paddocks |
| trough_timber | 1.90 x 0.61 x 0.60 | grey (default), raw, dark | V-shaped plank feed trough on crossed legs, 1.90 long, 0.62 high. For: farm yards, paddocks |
| trough_stone | 1.40 x 0.62 x 0.52 | concrete (default), sand, dark | Hewn stone trough with water, 1.40 x 0.62, 0.52 high. For: farm yards, paddocks |
| hay_bale_square | 1.02 x 0.51 x 0.39 | fresh (default), old | Tied straw bale, 0.95 x 0.48 x 0.38. For: fields, barns |
| hay_bale_stack | 1.97 x 1.05 x 1.15 | fresh (default), old | Seven straw bales stacked crosswise, 1.95 x 1.05, 1.15 high. For: fields, barns |
| hay_bale_round | 1.23 x 1.41 x 1.41 | fresh (default), old | Round bale lying on its side, 1.40 across, 1.22 wide (axis along x). For: fields, barns |
| gate_field_timber | 3.29 x 0.10 x 1.22 | grey (default), raw, white | Five-bar timber field gate, 3.20 wide from the hinge at x 0 to +x, 1.15 high, foot 0.08 above the ground. Scale x for other widths; the posts are separate. For: field entrances |
| gate_field_steel | 3.35 x 0.06 x 1.09 | steel (default), red, green | Tube farm gate with mesh in the lower half, 3.20 wide from the hinge at x 0 to +x, 1.15 high. Scale x for other widths. For: field entrances |
| milk_churn | 0.42 x 0.34 x 0.74 | steel (default), grey, rust, white | Dairy churn with lid and two handles, 0.36 across, 0.74 high. For: gardens, porches, farms |
| fuel_pump | 0.95 x 0.54 x 1.98 | green (default), red, butter | Old roadside fuel pump, 0.76 wide, 0.52 deep, 1.98 high; dials on both long faces (blank price window at z 1.46, y -0.262), nozzle at the right end. For: gardens, porches, farms |
| tank_fuel_farm | 2.96 x 1.80 x 2.95 | red (default), white, rust | Farm fuel tank on a steel cradle, 2.90 long (x), 1.24 across, 2.95 high, with hose and nozzle at +x. For: gardens, porches, farms |
| disc_harrow | 3.46 x 3.65 x 0.74 | green (default), red, butter | Trailed disc harrow, 3.55 wide (x), 3.70 long with the drawbar towards -y, 0.80 high. For: gardens, porches, farms |
| hay_wagon | 6.82 x 2.19 x 2.18 | coral (default), green, red | Flat hay wagon with end racks, deck 5.0 x 2.2 at 0.98 (x is the length, drawbar towards +x), 2.25 high. Bales are separate. For: fields, barns |
| workbench_plank | 3.60 x 0.87 x 1.07 | raw (default), grey, dark | Heavy plank workbench with vice and lower shelf, 3.60 x 0.72, 0.92 high. For: gardens, porches, farms |
| signboard_farm | 3.46 x 0.24 x 5.26 | green (default), red, white | Roadside board on two posts, 3.30 wide, 3.50 high; blank painted field 3.10 x 1.46, middle at z 2.45, faces at y -0.042 and +0.042. For: streets |
| signboard_trail | 2.50 x 0.42 x 2.78 | raw (default), green, teak | Trail head board of three routed planks on round posts, 2.20 wide, 2.10 high; lettering faces at y -0.052, plank middles at z 1.15, 1.43, 1.71. For: streets |
| signboard_church | 1.94 x 0.20 x 2.65 | white (default), dark, green | Notice sign on two turned posts under a small gable, 1.90 wide, 2.25 high; blank field 1.60 x 0.90, middle at z 1.45, face at y -0.034. For: streets |
| headstone_round | 0.86 x 0.34 x 0.96 | grey (default), sand, dark | Round-topped headstone on a base, 0.62 wide, 0.92 high, inscription side -y. For: churchyards |
| headstone_square | 0.96 x 0.34 x 0.62 | grey (default), dark, sand | Low square headstone with a sloped face, 0.70 wide, 0.58 high. For: churchyards |
| headstone_cross | 0.62 x 0.42 x 1.27 | grey (default), sand, dark | Stone cross on a stepped base, 0.60 wide, 1.25 high. For: churchyards |
| bean_canes | 5.80 x 0.98 x 2.08 | raw (default), pale | Row of crossed bean canes with a top pole, 5.80 long (x), 1.95 high; no plants. For: gardens, porches, farms |
| pew_timber | 3.50 x 0.61 x 0.98 | dark (default), teak, white | Chapel pew, 3.50 wide, 0.52 deep, 0.98 high; the sitter looks towards -y, seat at 0.46. For: gardens, porches, farms |
| altar_table | 2.10 x 0.77 x 1.36 | dark (default), teak | Chapel table with a linen runner and two candlesticks, 2.10 x 0.75, 0.98 high (candles to 1.36). For: gardens, porches, farms |
| bell_church | 1.04 x 1.04 x 1.05 | brass (default), iron | Cast bell with its yoke, 1.04 across, hung from z 0 (underside of the beam) down to -1.05. For: gardens, porches, farms |
| cups_row | 2.05 x 0.11 x 0.09 | white (default), navy, coral | Thirteen cups in a loose row for a shelf, 2.05 long (x), 0.09 high. For: gardens, porches, farms |
| pastry_tray | 1.60 x 0.34 x 0.08 | plain (default) | Tray of buns and rolls for a counter case, 1.60 x 0.34, 0.09 high. For: gardens, porches, farms |
| sign_route_board | 3.00 x 0.24 x 4.50 | green (default), navy | Route sign on two square posts, 3.00 wide, 4.15 high; blank board 3.00 x 1.60, middle at z 3.30, face at y -0.014. For: streets |
| windpump_head | 2.90 x 3.18 x 2.90 | red (default), white | Wheel, gearbox and tail of a farm windpump. Origin on the tower top (z 0), wheel 2.90 across with its hub 0.25 above and 0.55 in front (-y), tail 2.5 behind. For: gardens, porches, farms |
| water_tower_timber | 3.00 x 2.90 x 5.85 | grey (default), dark | Timber stave tank with hoops and a tin cone lid on a braced stand, 3.0 square stand, 5.65 high. For: gardens, porches, farms |
| **Homes and hotels (kit-home)** | fronts face -y | first version = default, write it without a colon | |
| sofa_loose | 2.12 x 0.94 x 0.91 | oat, slate, olive, denim, rust | living rooms, lounges |
| sofa_tuxedo | 1.98 x 0.85 x 0.82 | stone, teal, white, charcoal, blush | living rooms, lounges |
| sofa_club | 1.88 x 0.90 x 0.89 | tan, oxblood, black, cream | living rooms, lounges |
| armchair_club | 0.98 x 0.90 x 0.89 | tan, oxblood, black, cream | living rooms, bedrooms, lobbies |
| sofa_corner | 2.72 x 1.65 x 0.85 | sand, grey, white, navy | living rooms, lounges |
| armchair_wing | 0.82 x 0.82 x 1.18 | green, wine, linen, blue | living rooms, bedrooms, lobbies |
| armchair_lounge | 0.76 x 0.80 x 0.92 | mustard, grey, teal, rust | living rooms, bedrooms, lobbies |
| armchair_tub | 0.80 x 0.74 x 0.74 | blush, stone, navy, white | living rooms, bedrooms, lobbies |
| table_farmhouse | 1.90 x 0.88 x 0.75 | oak, dark, sage, raw | dining |
| table_pedestal | 1.10 x 1.10 x 0.75 | walnut, white, navy, black | dining |
| table_modern | 1.70 x 0.88 x 0.75 | oak, white, walnut, black | dining |
| table_banquet | 4.40 x 1.20 x 0.75 | walnut, teak, white | mansions |
| table_coffee_plank | 1.16 x 0.60 x 0.40 | oak, dark, blue, grey | in front of sofas |
| table_coffee_oval | 1.12 x 0.62 x 0.47 | walnut, oak, white | in front of sofas |
| table_coffee_frame | 0.90 x 0.90 x 0.45 | marble, brass, oak, stone | in front of sofas |
| table_side_tripod | 0.46 x 0.46 x 0.56 | walnut, oak, white, black | beside sofas and beds |
| table_side_shelf | 0.50 x 0.48 x 0.55 | oak, dark, green | beside sofas and beds |
| table_side_drum | 0.44 x 0.44 x 0.52 | natural, white, brown | beside sofas and beds |
| chair_ladder | 0.46 x 0.48 x 1.02 | oak, white, dark, green, red | dining, desks |
| chair_upholstered | 0.50 x 0.58 x 1.00 | linen, teal, grey, wine, tan | dining, desks |
| chair_spindle | 0.46 x 0.49 x 0.98 | oak, black, white, walnut, butter | dining, desks |
| chair_bentwood | 0.44 x 0.49 x 0.95 | walnut, black, honey, white | dining, desks |
| bed_panel_double | 1.64 x 2.16 x 1.18 | oak_blue, walnut_rust, white_sage, dark_plain | bedrooms, hotels; head at +y |
| bed_upholstered_double | 1.64 x 2.15 x 1.20 | dark_grey, oak_blue, dark_plain, oak_sage | bedrooms, hotels; head at +y |
| bed_iron_double | 1.58 x 2.12 x 1.19 | black_rust, white_blue, grey_plain, green_sage | bedrooms, hotels; head at +y |
| bed_divan_double | 1.54 x 2.08 x 1.02 | oak_sage, white_blue, dark_rust | bedrooms, hotels; head at +y |
| bed_panel_single | 1.08 x 2.16 x 1.18 | white_blue, oak_rust, sky_plain, dark_sage | bedrooms, hotels; head at +y |
| bed_iron_single | 1.06 x 2.12 x 1.19 | white_rust, black_blue, red_plain | bedrooms, hotels; head at +y |
| bed_divan_single | 1.08 x 2.08 x 1.02 | oak_blue, white_sage, dark_grey | bedrooms, hotels; head at +y |
| bed_upholstered_king | 1.94 x 2.15 x 1.20 | dark_plain, oak_grey, walnut_sage, dark_blue | bedrooms, hotels; head at +y |
| bed_sleigh_king | 1.94 x 2.42 x 1.20 | walnut_plain, white_blue, dark_rust | bedrooms, hotels; head at +y |
| bed_slat_king | 1.96 x 2.21 x 1.07 | oak_plain, walnut_grey, dark_sage | bedrooms, hotels; head at +y |
| nightstand_drawers | 0.48 x 0.46 x 0.55 | oak, white, walnut, sage | beside beds |
| nightstand_open | 0.48 x 0.40 x 0.55 | walnut, oak, dark | beside beds |
| nightstand_round | 0.44 x 0.45 x 0.55 | navy, white, walnut | beside beds |
| wardrobe_panel | 1.16 x 0.61 x 1.99 | oak, walnut, white, navy | bedrooms, back at +y |
| wardrobe_slab | 1.50 x 0.62 x 2.10 | white, walnut, grey | bedrooms, back at +y |
| wardrobe_cottage | 1.04 x 0.59 x 1.96 | sage, blue, raw, butter | bedrooms, back at +y |
| dresser_wide | 1.32 x 0.52 x 0.82 | oak, white, walnut, navy | bedrooms, halls, back at +y |
| dresser_tall | 0.84 x 0.50 x 1.15 | white, oak, sage, dark | bedrooms, halls, back at +y |
| dresser_legs | 1.40 x 0.46 x 0.74 | walnut, oak, teak | bedrooms, halls, back at +y |
| bookcase_wide | 0.96 x 0.32 x 1.90 | walnut, white, oak, dark | living rooms, studies, back at +y |
| bookcase_ladder | 0.74 x 0.45 x 1.85 | oak, walnut, white | living rooms, studies, back at +y |
| bookcase_low | 1.24 x 0.36 x 0.85 | oak, white, sage | living rooms, studies, back at +y |
| desk_writing | 1.24 x 0.62 x 0.75 | walnut, white, oak | studies, bedrooms, back at +y |
| desk_pedestal | 1.54 x 0.80 x 0.77 | walnut, dark, oak | studies, bedrooms, back at +y |
| desk_frame | 1.30 x 0.60 x 0.74 | oak, walnut, white | studies, bedrooms, back at +y |
| lamp_floor_tripod | 0.52 x 0.54 x 1.55 | oak, walnut, grey | living rooms |
| lamp_floor_arc | 0.34 x 1.28 x 1.95 | black, brass, chrome | living rooms |
| lamp_floor_reading | 0.42 x 0.42 x 1.43 | brass, black, white | living rooms |
| lamp_table_vase | 0.32 x 0.32 x 0.50 | blue, white, terra, sage | nightstands, desks |
| lamp_table_column | 0.26 x 0.26 x 0.52 | brass, dark, white | nightstands, desks |
| lamp_table_task | 0.18 x 0.33 x 0.46 | black, red, green | nightstands, desks |
| lamp_pendant_dome | 0.38 x 0.38 x 0.74 | black, white, green, copper | origin at the floor, ceiling plate at 2.60: older than light_*, use those |
| lamp_pendant_drum | 0.46 x 0.46 x 0.65 | linen, grey, navy | origin at the floor, ceiling plate at 2.60: older than light_*, use those |
| lamp_pendant_woven | 0.42 x 0.42 x 0.75 | natural, white, brown | origin at the floor, ceiling plate at 2.60: older than light_*, use those |
| lamp_chandelier | 0.92 x 0.92 x 0.88 | brass, black, chrome | origin at the floor, ceiling plate at 2.60: use light_arms_* |
| rug_kilim | 2.44 x 1.57 x 0.01 | red, blue, green, grey | floors, no collision |
| rug_round | 1.80 x 1.80 x 0.01 | oat, blue, warm | floors, no collision |
| rug_border | 3.00 x 2.10 x 0.01 | wine, grey, sand, navy | floors, no collision |
| rug_runner | 0.76 x 2.52 x 0.01 | rust, blue, sage | floors, no collision |
| curtain_pair | 2.14 x 0.13 x 1.66 | linen, blue, sage, white, rust | origin at hem, back on the wall; rod at 1.62 (tied 2.42), 1.6 m window; scale to the window |
| curtain_half | 2.14 x 0.12 x 1.66 | linen, blue, sage, white, rust | origin at hem, back on the wall; rod at 1.62 (tied 2.42), 1.6 m window; scale to the window |
| curtain_tied | 2.18 x 0.15 x 2.45 | linen, wine, teal, white | origin at hem, back on the wall; rod at 1.62 (tied 2.42), 1.6 m window; scale to the window |
| picture_hills | 1.00 x 0.03 x 0.70 | dusk, day, autumn, mist | origin at the floor, back on the wall, middle at 1.60 |
| picture_blocks | 0.70 x 0.04 x 0.94 | warm, cool, mono, clay | origin at the floor, back on the wall, middle at 1.60 |
| picture_trio | 1.10 x 0.02 x 0.45 | green, ink, soft | origin at the floor, back on the wall, middle at 1.60 |
| picture_sea | 1.40 x 0.03 x 0.56 | noon, evening, grey | origin at the floor, back on the wall, middle at 1.60 |
| mirror_arch | 0.62 x 0.03 x 1.05 | brass, black, white | origin at the floor, back on the wall, middle at 1.60 |
| mirror_round | 0.70 x 0.03 x 0.71 | black, oak, brass | origin at the floor, back on the wall, middle at 1.60 |
| mirror_plain | 0.60 x 0.03 x 0.84 | oak, white, dark | origin at the floor, back on the wall, middle at 1.60 |
| mirror_clip | 0.46 x 0.02 x 0.64 | steel, brass, white | bare pane on clips, 1.25 to 1.89: cheap flats, workshops (kit_mirrors) |
| mirror_slim | 0.36 x 0.02 x 0.76 | white, oak, black | 1.20 to 1.96: tight corners (kit_mirrors) |
| mirror_shelf | 0.54 x 0.12 x 0.71 | white, oak, walnut | pane with a narrow shelf, 1.19 to 1.90 (kit_mirrors) |
| mirror_cabinet | 0.56 x 0.15 x 0.64 | white, oak, grey | two doors, 1.24 to 1.88 (kit_mirrors) |
| mirror_cabinet_slim | 0.38 x 0.15 x 0.60 | white, oak, grey | one door, 1.24 to 1.84 (kit_mirrors) |
| mirror_villa | 0.76 x 0.04 x 0.94 | brass, black, walnut, steel, oak | deep frame, 1.22 to 2.16: villas; covers a flat plate on the wall (kit_mirrors) |
| tv_lowboard | 1.84 x 0.47 x 1.23 | walnut, oak, white | living rooms, back at +y |
| tv_trestle | 1.32 x 0.44 x 1.15 | oak, white, dark | living rooms, back at +y |
| tv_old | 0.72 x 0.64 x 1.18 | walnut, oak, mint | living rooms, back at +y |
| stool_saddle | 0.42 x 0.32 x 0.69 | oak, walnut, teak | kitchens, counters, seat 0.66 |
| stool_round | 0.40 x 0.38 x 0.69 | red, black, cream, tan | kitchens, counters, seat 0.66 |
| stool_back | 0.42 x 0.44 x 0.92 | grey, linen, teal | kitchens, counters, seat 0.66 |
| cooker_enamel | 0.74 x 0.64 x 1.02 | white, cream, black | kitchens, back at +y |
| cooker_range | 0.92 x 0.64 x 0.95 | steel, green, cream, navy | kitchens, back at +y |
| fridge_retro | 0.62 x 0.67 x 1.59 | mint, cream, red, white | kitchens, back at +y |
| fridge_tall | 0.66 x 0.66 x 1.85 | white, steel, black | kitchens, back at +y |
| bathtub_claw | 1.75 x 0.76 x 0.73 | white, brass, navy | bathrooms, tap at +x |
| bathtub_panel | 1.82 x 0.84 x 0.73 | white, oak, sage, grey | bathrooms, tap at +x |
| basin_pedestal | 0.58 x 0.45 x 1.00 | white, brass, cream | bathrooms, origin on the wall |
| basin_cabinet | 0.72 x 0.50 x 1.02 | oak, white, navy | bathrooms, origin on the wall |
| toilet_close | 0.40 x 0.66 x 0.79 | white, oak, dark | bathrooms, origin on the wall |
| plant_fig | 0.86 x 0.80 x 1.59 | terra, white, slate | homes, hotels, offices |
| plant_palm | 1.49 x 1.48 x 1.13 | white, blue, woven | homes, hotels, offices |
| plant_snake | 0.44 x 0.43 x 0.89 | sage, slate, white | homes, hotels, offices |
| plant_fern | 0.62 x 0.61 x 0.42 | terra, white, blue | homes, hotels, offices |
| coat_stand | 0.50 x 0.55 x 1.75 | walnut, oak, white | halls |
| bench_shoes | 0.96 x 0.36 x 0.50 | oak, white, walnut | halls, not at the foot of a stair |
| yard_line_long | 5.06 x 1.09 x 2.35 | grey, green, white | gardens; posts go 0.3 into the ground |
| yard_line_rotary | 1.79 x 1.72 x 2.25 | grey, green | gardens; posts go 0.3 into the ground |
| yard_scarecrow | 1.55 x 0.50 x 2.18 | check, blue | fields, allotments |
| yard_goal | 3.06 x 1.16 x 2.03 | white, red | greens, mouth to -y |
| yard_compost | 2.14 x 1.08 x 1.10 | grey, brown | gardens, allotments |
| bench_potting | 1.31 x 0.54 x 1.11 | grey, teak, white | greenhouses, sheds, back at +y |
| kennel_dog | 0.98 x 1.28 x 0.88 | red, blue, raw | gardens |
| crop_cabbage | 1.55 x 0.58 x 0.26 | green, blue, red | vegetable beds: 1.6 m of a row along x, no collision except beans |
| crop_lettuce | 1.53 x 0.32 x 0.19 | green, red, dark | vegetable beds: 1.6 m of a row along x, no collision except beans |
| crop_carrot | 1.81 x 0.47 x 0.29 | green, pale | vegetable beds: 1.6 m of a row along x, no collision except beans |
| crop_beans | 1.74 x 0.92 x 2.25 | green, dark | vegetable beds: 1.6 m of a row along x, no collision except beans |

<!-- kit-work -->

**Offices, shops, hospital, police, halls and workshops (kit-work).** Look at them with `python kit_work_look.py name "model:version:yaw ..."`; `python kit_names_check.py script ...` checks names and versions in a script without the editor.

| Model | Size (m) | Versions | For |
|---|---|---|---|
| laptop | 0.34 x 0.31 x 0.23 | grey (default), black, on | desk tops |
| trolley_ward | 0.82 x 0.49 x 0.93 | turq (default), white, foam | workshops, yards, public buildings |
| trolley_drawers | 0.71 x 0.52 x 1.07 | red (default), sky, butter | workshops, yards, public buildings |
| wheelchair | 0.64 x 0.93 x 0.94 | black (default), red, navy | workshops, yards, public buildings |
| stool_bar_padded | 0.41 x 0.41 x 0.78 | red (default), black, turq, green | bars, diners |
| desk_steel_pedestal | 1.50 x 0.75 x 0.74 | grey (default), green, sand, navy | offices; the sitter is at the front |
| desk_executive | 1.80 x 0.90 x 0.77 | dark (default), teak, black, brown | offices; the sitter is at the front |
| desk_open_modern | 1.60 x 0.80 x 0.74 | white (default), teak, pale, dark | offices; the sitter is at the front |
| desk_timber_clerk | 1.30 x 0.71 x 0.82 | teak (default), dark, grey, green | offices; the sitter is at the front |
| chair_office_task | 0.64 x 0.60 x 1.03 | black (default), navy, green, red, grey | offices, waiting |
| chair_office_manager | 0.71 x 0.68 x 1.26 | black (default), red, green, navy | offices, waiting |
| chair_visitor_cantilever | 0.58 x 0.56 x 0.89 | black (default), navy, green, sand | offices, waiting |
| chair_visitor_timber | 0.60 x 0.61 x 0.90 | teak (default), dark, pale, brown, foam | offices, waiting |
| chair_stack_shell | 0.50 x 0.51 x 0.82 | navy (default), red, grey, sand, turq | halls, briefing, canteens |
| chair_stack_ply | 0.47 x 0.53 x 0.83 | teak (default), pale, dark, green | halls, briefing, canteens |
| chair_restaurant_hoop | 0.42 x 0.47 x 0.89 | dark (default), teak, black, green | restaurants, diners |
| bench_waiting_beam | 1.78 x 0.62 x 0.85 | turq (default), black, navy, sand | waiting rooms, stations |
| bench_waiting_padded | 1.50 x 0.50 x 0.50 | navy (default), foam, red, black | waiting rooms, stations |
| bench_waiting_timber | 1.50 x 0.56 x 0.94 | teak (default), dark, pale, green | waiting rooms, stations |
| bench_changing | 1.50 x 0.36 x 0.45 | teak (default), grey, pale | changing rooms |
| cabinet_file_four | 0.46 x 0.64 x 1.32 | grey (default), green, sand, black, navy | offices; back on y 0 |
| cabinet_file_lateral | 0.91 x 0.48 x 1.01 | white (default), grey, sand, teak | offices; back on y 0 |
| cabinet_steel_doors | 0.90 x 0.48 x 1.80 | grey (default), green, sand, white | offices, stores; back on y 0 |
| locker_tall | 0.90 x 0.49 x 1.95 | grey (default), red, green, white | police, fire, works; back on y 0 |
| locker_two_tier | 0.90 x 0.49 x 1.80 | sand (default), grey, turq, butter | police, fire, works; back on y 0 |
| locker_open_duty | 1.20 x 0.52 x 1.90 | navy (default), teak, red | police, fire, works; back on y 0 |
| shelf_shop_packets | 1.00 x 0.42 x 2.10 | default, green, navy | shops; back on y 0 |
| shelf_shop_tins | 1.00 x 0.42 x 2.10 | default, red, green | shops; back on y 0 |
| shelf_shop_bottles | 1.00 x 0.42 x 2.10 | default, foam, black | shops; back on y 0 |
| shelf_shop_bulk | 1.00 x 0.42 x 2.10 | default, grey, white | shops; back on y 0 |
| shelf_shop_gondola | 1.20 x 0.86 x 1.50 | red (default), green, navy | shop floors, both sides |
| shelf_shop_produce | 1.38 x 0.81 x 1.12 | teak (default), pale, green | grocers |
| case_books_tall | 1.00 x 0.33 x 2.40 | default, teak, pale, white | libraries, bookshops, offices; back on y 0 |
| case_books_mixed | 1.00 x 0.33 x 2.40 | default, teak, pale, white | libraries, bookshops, offices; back on y 0 |
| case_books_low | 1.00 x 0.33 x 1.50 | default, teak, pale, white | libraries, bookshops, offices; back on y 0 |
| shelf_medical_packs | 0.95 x 0.40 x 1.99 | default, grey | hospital, pharmacy; back on y 0 |
| shelf_medical_linen | 0.95 x 0.40 x 1.99 | default, grey | hospital, pharmacy; back on y 0 |
| shelf_medical_bins | 0.95 x 0.40 x 1.99 | default, green, red | hospital, pharmacy; back on y 0 |
| rack_evidence | 1.90 x 0.48 x 2.29 | card (default), grey, white | archives, stores, workshops; back on y 0 |
| rack_files | 1.90 x 0.42 x 2.10 | black (default), navy, green | archives, stores, workshops; back on y 0 |
| rack_workshop | 1.50 x 0.50 x 1.90 | navy (default), grey, red | archives, stores, workshops; back on y 0 |
| stock_tins | 0.76 x 0.28 x 0.26 | default, green, navy | on fixed counters and shelves |
| stock_bottles | 0.79 x 0.22 x 0.28 | default, green, navy | on fixed counters and shelves |
| stock_packets | 0.72 x 0.28 x 0.30 | default, green, navy | on fixed counters and shelves |
| cash_register | 0.40 x 0.46 x 0.39 | sand (default), grey, black, white | shop counters |
| monitor_flat | 0.60 x 0.48 x 0.46 | off (default), on, white | desk tops |
| monitor_tube | 0.44 x 0.61 x 0.48 | sand (default), grey, green | desk tops |
| telephone_desk | 0.20 x 0.23 x 0.13 | black (default), sand, red, grey | desk tops |
| lamp_desk_arm | 0.18 x 0.30 x 0.45 | black (default), red, green, white | desk tops, no light of its own |
| lamp_desk_bank | 0.26 x 0.19 x 0.34 | green (default), red, white | desk tops, no light of its own |
| whiteboard_wall | 1.80 x 0.09 x 1.21 | grey (default), teak, green | hangs at real height, back on y 0 |
| whiteboard_stand | 1.30 x 0.56 x 1.85 | grey (default), black, cork | offices |
| bed_hospital | 1.01 x 2.15 x 1.05 | turq (default), sky, foam, sand | hospital; the foot is the front |
| bed_gurney | 0.65 x 2.02 x 1.07 | black (default), red, green | hospital; the foot is the front |
| couch_exam | 0.66 x 1.98 x 0.98 | turq (default), teak, navy | clinics; the foot is the front |
| drip_stand | 0.52 x 0.50 x 1.92 | grey (default), white | workshops, yards, public buildings |
| curtain_ward | 2.00 x 0.11 x 2.05 | foam (default), sky, sand, turq | hospital bays; 2.33 high, along x |
| curtain_ward_short | 1.00 x 0.13 x 2.05 | foam (default), sky, sand, turq | hospital bays; 2.33 high, along x |
| bunk_cell | 0.80 x 2.06 x 0.62 | grey (default), green, sand | cells; head at +y, wall at +x |
| bunk_cell_double | 0.80 x 2.06 x 1.85 | grey (default), green, sand | cells; head at +y, wall at +x |
| workbench_vice | 2.00 x 0.84 x 1.05 | teak (default), grey, pale | workshops, yards, public buildings |
| workbench_tools | 1.60 x 0.79 x 1.75 | navy (default), green, red | workshops, yards, public buildings |
| cabinet_tools | 0.76 x 0.48 x 1.10 | red (default), navy, green, grey | workshops |
| drum_plastic | 0.57 x 0.57 x 0.91 | navy (default), white, black | workshops, yards, public buildings |
| pallet_timber | 1.20 x 1.00 x 0.15 | pale (default), grey, teak | workshops, yards, public buildings |
| crate_packing | 0.90 x 0.74 x 0.70 | pale (default), grey, teak, green | workshops, yards, public buildings |
| crate_slatted | 0.62 x 0.48 x 0.40 | pale (default), grey, teak | workshops, yards, public buildings |
| sack_truck | 0.51 x 0.48 x 1.20 | red (default), green, grey | workshops, yards, public buildings |
| trolley_platform | 0.70 x 1.17 x 0.95 | teak (default), grey, red | workshops, yards, public buildings |
| cable_drum | 0.67 x 1.00 x 1.00 | pale (default), grey, green | workshops, yards, public buildings |
| stool_bar_timber | 0.35 x 0.35 x 0.75 | teak (default), dark, black, green | bars, diners |
| stool_bar_pressed | 0.42 x 0.42 x 0.97 | black (default), grey, red, navy | bars, diners |
| table_restaurant_square | 0.76 x 0.76 x 0.75 | teak (default), white, dark, red | restaurants, canteens |
| table_restaurant_cloth | 1.06 x 1.06 x 0.76 | white (default), red, navy, sand | restaurants, canteens |
| table_restaurant_long | 1.60 x 0.80 x 0.75 | teak (default), pale, dark, white | restaurants, canteens |
| booth_seat | 1.22 x 0.66 x 1.15 | red (default), green, navy, sand | diners |
| bench_court | 1.54 x 0.58 x 1.01 | teak (default), dark, pale | courts, chambers, chapels |
| lectern_timber | 0.62 x 0.49 x 1.36 | dark (default), teak, pale | halls; the audience is at the front |
| lectern_steel | 0.55 x 0.45 x 1.13 | black (default), grey, white | halls; the audience is at the front |
| flag_stand | 0.42 x 0.37 x 2.46 | red (default), green, navy, turq | offices, courts |
| extinguisher_wall | 0.22 x 0.21 x 0.90 | red (default), grey | hangs at real height, back on y 0 |
| extinguisher_stand | 0.50 x 0.30 x 1.15 | red (default) | workshops, yards, public buildings |
| bollard_guard | 0.24 x 0.24 x 1.05 | butter (default), grey, white, black | workshops, yards, public buildings |
| cone_traffic | 0.36 x 0.36 x 0.72 | coral (default), red, green | workshops, yards, public buildings |
| monitor_screen | 0.56 x 0.18 x 0.46 | off (default), on, white | desk tops |
| keyboard_desk | 0.54 x 0.15 x 0.04 | black (default), white, sand | desk tops |
| bench_steel_wall | 1.50 x 0.45 x 0.78 | grey (default), green, sand | cells, booking; back on y 0 |
| rack_rifles | 1.90 x 0.34 x 1.95 | grey (default), green | armoury; back on y 0 |
| board_cork | 1.56 x 0.04 x 1.06 | default, black, navy, green | pin boards, middle at z 0, back on y 0 |
| board_cork_wide | 2.86 x 0.04 x 1.31 | default, black, navy, green | pin boards, middle at z 0, back on y 0 |
| table_meeting | 2.20 x 1.20 x 0.74 | dark (default), white, teak | meeting rooms, joins end to end |
| table_operating | 0.95 x 2.04 x 1.26 | turq (default), white | operating rooms; the foot is the front |
| lamp_theatre | 0.82 x 0.82 x 1.51 | default, foam | operating rooms; z 0 is the ceiling |
| lamp_theatre_small | 0.71 x 0.65 x 1.26 | default, foam | operating rooms; z 0 is the ceiling |
| machine_anaesthesia | 1.01 x 0.71 x 1.66 | white (default), sky | operating rooms |
| xray_set | 3.40 x 0.74 x 3.50 | white (default) | workshops, yards, public buildings |
| panel_headwall | 2.10 x 0.12 x 0.27 | default, sky, sand | hospital, hangs at real height |
| panel_headwall_narrow | 0.84 x 0.12 x 0.27 | default, sky, sand | hospital, hangs at real height |
| monitor_patient | 0.40 x 0.24 x 0.33 | white (default), grey | hospital; hangs with lower edge at z 0 |
| cabinet_bedside | 0.44 x 0.46 x 0.95 | turq (default), pale, sand | hospital |
| cylinder_gas | 0.23 x 0.23 x 1.42 | white (default), green, red, sky | workshops, yards, public buildings |
| sink_scrub | 2.00 x 0.52 x 1.05 | grey (default), white | operating rooms, back on y 0 |
| breathing_set | 0.43 x 0.29 x 1.08 | butter (default), red | fire house, back on y 0, hook at 1.75 |
| whiteboard_blank | 1.80 x 0.09 x 1.21 | grey (default), teak | as whiteboard_wall, without writing |
| desk_papers | 0.56 x 0.42 x 0.15 | black (default), grey, teak, navy | offices; the sitter is at the front |
| bench_waiting_beam_four | 2.36 x 0.62 x 0.85 | turq (default), black, navy, sand | waiting rooms, stations |
| locker_row | 1.50 x 0.49 x 1.95 | grey (default), red, green, white | police, fire, works; back on y 0 |
| locker_row_two | 1.50 x 0.49 x 1.80 | sand (default), grey, turq, butter | police, fire, works; back on y 0 |
| flag_pole | 2.37 x 0.44 x 9.23 | navy (default), red, green, turq | squares; flag flies to +x |
| lift_two_post | 2.43 x 3.84 x 3.54 | red (default), navy, butter | workshops, yards, public buildings |
| guitar_wall | 0.38 x 0.13 x 1.02 | teak (default), pale, black, red | workshops, yards, public buildings |
| pump_fuel | 1.26 x 0.60 x 1.72 | red (default), turq, navy | filling stations |
| pump_fuel_old | 0.74 x 0.48 x 2.04 | red (default), turq, butter | filling stations |
| machine_espresso | 0.78 x 0.57 x 0.53 | red (default), turq, black | cafes, on counters |
| machine_washer | 0.70 x 0.81 x 1.12 | default, sand, grey | laundries |
| machine_dryer | 0.75 x 0.81 x 1.95 | default, sand, grey | laundries |
| rail_wetsuit | 1.80 x 0.60 x 1.74 | black (default), navy | workshops, yards, public buildings |
| shelf_linen | 1.20 x 0.42 x 1.90 | default, white, teak | laundry, hotel; back on y 0 |
| shelf_linen_door | 1.30 x 0.32 x 2.30 | default, white, teak | laundry, hotel; back on y 0 |
| clothes_line | 3.96 x 1.20 x 1.95 | white (default), grey, green | workshops, yards, public buildings |
| stanchion_rope | 2.07 x 0.35 x 1.02 | red (default), navy, green | workshops, yards, public buildings |
| boxes_deposit | 1.40 x 0.31 x 2.50 | grey (default), sand | bank vault, back on y 0 |
| desk_bank_writing | 1.80 x 0.70 x 1.30 | black (default), green, sand | offices; the sitter is at the front |
| gate_speed | 1.31 x 0.55 x 1.00 | grey (default), white | workshops, yards, public buildings |
| board_tools | 1.84 x 0.12 x 1.74 | teak (default), white | hardware shops, back on y 0 |
| mirror_barber | 1.24 x 0.40 x 1.67 | dark (default), teak, black | workshops, yards, public buildings |
| clock_street | 0.78 x 0.78 x 5.32 | black (default), green, navy | squares |
| table_books_display | 1.40 x 1.00 x 1.10 | dark (default), teak, pale | bookshops |
| table_reading | 3.50 x 1.10 x 0.78 | teak (default), dark, pale | libraries |
| speaker_stack | 0.96 x 0.72 x 2.10 | black (default), red | workshops, yards, public buildings |
| desk_music | 2.00 x 0.76 x 1.05 | black (default), white | offices; the sitter is at the front |
| rack_tyres | 3.19 x 0.65 x 2.55 | grey (default), red, navy | archives, stores, workshops; back on y 0 |
| carwash_brushes | 4.74 x 0.96 x 3.95 | red (default), navy, green | car wash |
| machine_lathe | 2.77 x 0.80 x 1.91 | green (default), grey, sky | workshops; the operator is at the front |
| machine_drill | 0.54 x 0.97 x 2.03 | green (default), grey, sky | workshops; the operator is at the front |
| machine_bandsaw | 1.11 x 0.96 x 2.19 | green (default), grey, sky | workshops; the operator is at the front |
| trestle_steel | 1.06 x 0.56 x 0.78 | grey (default), red, navy, butter | workshops, yards, public buildings |
| table_welding | 2.11 x 1.31 x 0.96 | grey (default), black | workshops |
| welder_set | 0.63 x 1.17 x 0.95 | navy (default), red, butter | workshops, yards, public buildings |
| screen_welding | 2.44 x 0.50 x 2.07 | red (default), green, butter | workshops, yards, public buildings |
| compressor_air | 1.36 x 0.56 x 1.11 | red (default), navy, green | workshops, yards, public buildings |

<!-- /kit-work -->

<!-- kit-plant -->

**Works, plant, building site (kit-plant).** Made by `kit_plant.py` into `.build/kit_plant/`; `kit_plant_install.py` crash-tests every file and copies the sound ones. Lorries, trailers and cars look to -y. Cars: `kit_cars.py`; `kit_cars_view.py` shows one without the editor.

| Model | Size (m) | Versions | What it is |
|---|---|---|---|
| truck_mixer | 2.92 x 8.63 x 3.68 | first unnamed; red, sky | Concrete mixer lorry, 8.7 m along y, nose to -y, 2.5 wide, 3.75 high: drum, hopper, chute to the rear. |
| truck_tipper | 2.92 x 7.74 x 3.09 | first unnamed; green, white | Tipper lorry, 7.6 m along y, nose to -y, 2.5 wide, 3.1 high; ribbed steel body with a tailgate, empty. |
| truck_tractor | 2.97 x 5.70 x 3.72 | first unnamed; red, white | Tractor unit for semitrailers, 5.7 m along y, nose to -y, 2.45 wide, 3.75 high with its wind deflector; fifth wheel at y 1.55, z 1.18. |
| trailer_low | 2.50 x 9.63 x 1.09 | first unnamed; dark | Flat trailer with a low deck for loads that stand at z 0.99: 9.6 m along y, 2.55 wide, small wheels, no stakes, on its landing legs. |
| trailer_curtain | 2.54 x 9.65 x 3.97 | first unnamed; green, sand, red | Curtain-sided semitrailer on its landing legs, 9.6 m along y, 2.55 wide, 3.95 high, kingpin end at -y, doors at +y. |
| trailer_flat | 2.50 x 9.63 x 2.50 | first unnamed; steel | Flat semitrailer with a headboard and stakes on its landing legs, 9.6 m along y, 2.55 wide, deck at z 1.36. |
| trailer_container | 2.50 x 9.63 x 1.39 | first unnamed; green | Container semitrailer without stakes or headboard on its landing legs, 9.6 m along y, 2.55 wide, deck at z 1.36, twist locks 6.06 m apart. |
| forklift | 1.24 x 3.12 x 2.16 | first unnamed; red, green | Counterbalance forklift, 1.15 wide, 3.0 m along y with its forks to -y, 2.15 high. |
| silo_cement | 3.93 x 3.20 x 12.88 | first unnamed; grey, sand, rust | Cement silo, 3.0 across, 12.9 high on four braced legs, filling pipe, caged ladder on +x, filter on top; clear 3.4 m below the cone. |
| plant_batch | 4.80 x 4.80 x 10.41 | first unnamed; sand | Batching tower of a concrete plant, 4.8 x 4.8 m, 10.6 high. A lorry drives through along y: 3.5 clear between the legs, 4.25 high below the discharge chute. |
| conveyor_belt | 2.16 x 15.39 x 8.96 | first unnamed; yellow | Inclined belt conveyor, 15 m along y: loading end at (y -7.5, z 0.9), head at (y +7.5, z 8.4), 1.3 wide, two legs. |
| hopper_feed | 8.46 x 2.60 x 3.06 | first unnamed | Three aggregate feed hoppers over a collecting belt, 7.6 m along x, 2.6 deep, 3.0 high; loaded from +y, belt runs out at -x. |
| heap_aggregate | 5.61 x 5.30 x 2.25 | first unnamed; gravel, dark, earth | Tipped heap of sand or stone against a rear wall, 5.6 wide (x), 5.0 deep, 2.3 high at the back (+y), running out to -y. |
| clarifier_tank | 11.10 x 11.00 x 3.42 | first unnamed | Settling tank of the water works, 11 m across, wall 2.0 high, water at 1.72, scraper bridge along x with walkway at z 2.35 and rails, drive in the middle. |
| cooling_tower_cell | 4.83 x 4.40 x 6.30 | first unnamed; foam | Induced-draught cooling tower cell, 4.2 x 4.2 m, 6.3 high: louvres on two sides, fan ring, basin. |
| truckwash_gantry | 5.90 x 2.10 x 5.32 | first unnamed; red | Lorry wash portal: 5.8 wide (x), 5.35 high; brushes parked at the sides leave 3.3 x 4.45 m clear. A vehicle passes along y. |
| weigh_terminal | 0.56 x 0.40 x 2.35 | first unnamed; grey | Weighbridge terminal at lorry window height, 2.35 high on a post, screen to -y. |
| pallet_bricks | 1.20 x 1.00 x 1.00 | first unnamed; sand, dark | Strapped pack of bricks on a pallet, 1.2 x 1.0 x 1.05, one course begun. |
| pallet_blocks | 1.20 x 1.00 x 1.12 | first unnamed; dark | Hollow concrete blocks on a pallet, 1.2 x 1.0 x 1.12, top layer half used. |
| pallet_bags | 1.20 x 1.00 x 0.74 | first unnamed; sand, sky | Cement or plaster bags in five layers on a pallet, 1.2 x 1.0 x 0.78, the last layer open. |
| rack_timber | 4.60 x 1.45 x 3.40 | first unnamed; green | Cantilever rack with sawn timber, 4.4 m along x, 1.45 deep, 3.4 high, loaded from -y. |
| rack_pipes | 4.43 x 1.45 x 3.40 | first unnamed; green | Cantilever rack with steel tube, plastic pipe and angle, 4.4 m along x, 1.45 deep, 3.4 high, loaded from -y. |
| pipes_sewer | 2.84 x 2.40 x 1.68 | first unnamed; dark | Concrete drain pipes in a wedged pyramid, 2.45 m along y, 2.7 wide, 1.65 high, open ends. |
| furnace_arc | 8.28 x 6.69 x 5.10 | first unnamed | Electric arc furnace on its rockers, body 4.1 across, spout to +x, slag door to -y, electrode masts at x -2.6, 5.1 high. |
| furnace_cupola | 3.97 x 5.52 x 18.20 | first unnamed | Cupola: shaft on legs 2.4 across with wind belt, tap spout to +x, blower to -y, stack 1.7 across up to z 18.2 (through the roof). No deck: that is built by the map. |
| ladle_teeming | 2.36 x 2.74 x 2.75 | first unnamed | Teeming ladle in its bail, full of metal: ladle z 1.1 to 2.5, 2.0 across, bail beam at z 3.55. Hangs from the crane hook. |
| press_forging | 5.70 x 2.54 x 5.15 | first unnamed | Four-column forging press, 3.4 x 2.4 x 5.15, a hot billet on the anvil, operator side -y; power pack at x 2.6..4.0 with its pipes. |
| truck_billet | 4.02 x 1.80 x 2.15 | first unnamed | Small charging truck with a pair of tongs, 1.4 x 1.8 m, its beam reaching to x +2.4. |
| furnace_reheat | 7.60 x 3.90 x 12.60 | first unnamed | Brick reheating furnace 4.9 x 3.6 x 3.2 in a steel cage, door to +x with a hot billet, burners at -y, flue from (-1.6, 0) up to z 12.6. |
| table_roller | 6.80 x 1.56 x 1.12 | first unnamed | Roller table 6.8 m along x (x 2.6 to 9.4 of the reheating furnace), rollers at z 0.74, two cold billets. |
| boiler_shell | 7.20 x 2.66 x 3.99 | first unnamed; navy | Shell boiler, 6.9 m along x, 2.7 across, axis at z 1.75, firing doors to -x, steam valve on top (wheel at z 4.0), gauges; feet on z 0. |
| wagon_flat | 14.74 x 2.60 x 1.31 | first unnamed; rust | Bogie flat wagon, 13.8 m over the headstocks, deck of planks at z 1.26. |
| wagon_stakes | 14.74 x 2.61 x 2.14 | first unnamed | The flat wagon with six pairs of stakes to z 2.1. |
| wagon_tank | 13.14 x 2.63 x 3.99 | first unnamed; sand, steel | Bogie tank wagon, 12.2 m over the headstocks, 3.85 high, 2.6 across, dome with walkway and ladder. |
| wagon_hopper | 11.94 x 2.82 x 3.44 | first unnamed; grey | Bogie hopper wagon for scrap, coke and sand, 11 m over the headstocks, 3.4 high, half full. |
| crane_tower | 46.07 x 5.20 x 40.63 | first unnamed; red | Tower crane: mast 1.6 m square on a 5.2 m concrete base, 33 m to the slewing ring, jib 34 m to +x, counter-jib 12 m to -x, load of bars on the hook at x 20, z 21. |
| hoist_goods | 4.40 x 1.90 x 14.23 | first unnamed; red | Goods hoist: lattice mast 14.2 m with a platform cage at z 0.15, 3.0 wide (x), 1.9 deep; stands at -y in front of a building edge at y +1.1. |
| scaffold_bay | 2.60 x 1.45 x 4.70 | first unnamed; rust | One scaffold bay for a wall at y 0: 2.4 m along x (0 to 2.4), standing 0.2 to 1.4 in front (-y), one lift of 3.6 m with boards at the top, rails above them. Set bays side by side and on each other. |
| cabin_site | 6.17 x 2.62 x 2.68 | first unnamed; navy, foam | Closed site cabin, 6.1 m along x, 2.5 deep, 2.7 high, stackable; door and barred window to -y, on z 0. |
| props_formwork | 2.40 x 2.40 x 3.34 | first unnamed; rust | Falsework bay for a slab soffit 3.34 above the floor: 2.4 x 2.4 m, four steel props, two timber beams and joists under a plywood sheet. |
| bridge_pipe | 2.44 x 12.98 x 6.94 | first unnamed; rust | Pipe bridge over a lorry lane: 11.4 m along y, two trestles at y -5 and +5, clear height 5.4 m, two pipes that rise out of the ground at +y and leave level at -y (z 3.05). |
| island_fuel | 1.44 x 6.06 x 0.48 | first unnamed | Kerbed fuel island, 1.4 wide (x), 6.0 along y, 0.17 high, steel nosing at the ends. |
| deck_weighbridge | 3.80 x 16.00 x 0.44 | first unnamed | Weighbridge flush with the yard: chequered deck 3.0 x 15 m along y, z 0 to 0.035, painted guide rails 0.16 high. |
| gate_site | 4.36 x 0.07 x 2.15 | first unnamed; navy | Leaf of a site or yard gate, 4.3 m from the hinge at x 0 to +x, 2.15 high, mesh of bars with a brace and a foot wheel. |
| signboard_works | 5.06 x 0.19 x 3.40 | first unnamed; green | Works direction board: field 5.0 x 1.9 between z 0.8 and 2.7, face at y -0.04, two steel posts, 0.6 in the ground. |
| signboard_yard | 3.40 x 0.20 x 3.61 | first unnamed; green, iron | Smaller yard board: field 3.4 x 1.9 between z 0.8 and 2.7, face at y -0.04, round posts with caps and a coloured head strip. |
| walkway_tanks | 3.80 x 1.00 x 3.62 | first unnamed | Steel link between two settling tanks: 3.8 m along x, 1.0 wide, walking level z 2.35, rails on both sides with an opening of 1.4 m in the middle of the +y side for a stair. |
| post_festoon | 0.26 x 0.26 x 3.55 | first unnamed; grey | Timber pole for strings of lamps, 3.15 above and 0.4 in the ground, with a hook and a stay block. |
| transformer_power | 10.50 x 5.20 x 5.24 | first unnamed; sand | Main transformer on its bunded base 6.4 x 5.2 m: tank 3.4 x 1.7, two radiator banks, conservator to z 4.0, bushings, three leads that end at x 7.3, z 5.02, y -1.35, 0, 1.35. |
| busbar_portal | 0.80 x 19.20 x 6.44 | first unnamed | Lattice portal of the substation, 18.8 m along y: three masts at y -9.2, 0, 9.2 and a girder at z 5.75 to 6.2. |
| isolator_set | 6.80 x 3.40 x 5.84 | first unnamed | Three-phase isolator bay, phases at y -1.35, 0, 1.35: posts with insulators to z 3.6, droppers, bars from x -3.4 to 3.4 at z 5.02, hung from portals at x -3.2 and 3.2. |
| mast_lightning | 0.70 x 0.70 x 11.13 | first unnamed | Lightning mast, 11 m, stepped tube on a concrete foot. |
| crane_overhead | 3.40 x 13.13 x 2.61 | first unnamed; green | Bridge crane with its hook at z 5.0. |
| crane_overhead_low | 3.40 x 13.13 x 4.01 | first unnamed; green | The same bridge crane with its hook at z 3.6, where the ladle hangs. |
| gantry_yard | 5.60 x 22.60 x 8.72 | first unnamed; green | Travelling gantry of the steel yard, legs 19.6 m apart along y, 8.7 m high, spreader beam at z 3.65; wheels stand on rails at z 0. |
| stock_beams | 10.13 x 2.26 x 1.35 | first unnamed; grey | Rolled beams, 10.2 m along x, three layers (6, 5, 4) on bearers, 1.36 high. |
| stock_beams_wagon | 11.24 x 1.92 x 0.80 | first unnamed; grey | Load for the stake wagon: beams 11.2 m along x, two layers, no bearers. |
| stock_beams_lorry | 8.42 x 2.10 x 0.40 | first unnamed; grey | Load for a flat trailer: four beams 8.4 m along x, one layer, no bearers. |
| stock_plates | 5.58 x 3.00 x 0.46 | first unnamed; grey | Nine heavy steel plates, 5.4 x 2.8 m, a little out of line, on bearers, 0.47 high. |
| stock_tubes | 9.60 x 3.60 x 1.37 | first unnamed; grey | Steel tubes 9.6 m along x, 0.44 across, three layers (7, 6, 5) between chocks, 1.4 high, open ends. |
| stock_castings | 7.50 x 2.19 x 0.55 | first unnamed; grey | Three rough gear blanks from the foundry, lying in a row, 7.4 m along x, up to 2.1 across. |
| stock_rails | 11.00 x 1.40 x 0.29 | first unnamed; grey | Five old rails 11 m along x on three sleepers. |
| scrap_offcuts | 5.15 x 3.97 x 0.78 | first unnamed | Heap of offcuts, bars and flats, 4.4 x 3.6 m, 1.1 high. |
| flask_column | 2.18 x 8.49 x 0.95 | first unnamed; hot | Three moulding boxes in a row on the foundry floor, 1.9 x 1.2 m each, at y 0, 3.6 and 7.2; sand on top, the last two just poured in the version hot. |
| fence_palisade | 3.30 x 0.10 x 3.25 | first unnamed; rust, green | Bay of a palisade fence, 3.2512 m along x (-1.6256 to 1.6256), 2.35 high, 14 pointed pales, two rails, its post at the -x end, 0.9 in the ground; scale x for other lengths. Add post_fence at the end of a run. |
| post_fence | 0.11 x 0.11 x 3.27 | first unnamed | Closing post of a palisade run, 2.35 high, cap, 0.9 in the ground. |
| counter_servery | 3.60 x 1.08 x 1.41 | first unnamed; sand | Canteen servery, 3.5 m along x, panelled front to -y, top at z 1.02, steel tray rail in front, glass sneeze guard. |
| counter_trade | 5.60 x 0.84 x 1.02 | first unnamed; grey | Trade counter, 5.5 m along x, panelled front to -y, top at z 1.02, with a rail of leaflets and a parcel shelf below. |
| board_menu | 1.86 x 0.10 x 1.15 | first unnamed; green | Menu board for a wall: 1.8 x 1.1 m, back on y 0, middle at z 0, dark field with its face at y -0.034 for lettering, chalk ledge. |
| hooks_coat | 1.65 x 0.29 x 0.92 | first unnamed; brown | Coat hooks of the works: board 1.6 m with eight hooks at z 1.72, back on y 0; a jacket, two safety vests, a helmet and a bag hang on it. |
| blind_slats | 2.62 x 0.06 x 0.96 | first unnamed; sand | Slatted blind for a window 2.6 wide, back on y 0, head at z 0, drawn down 0.95 m with half-open slats and two cords. |
| car_saloon | 2.17 x 4.55 x 1.22 | first unnamed; navy, claret, graphite, stone, bottle, white | Four-door saloon, 4.55 m along y with its nose to -y, 1.76 wide, 1.42 high. |
| car_estate | 1.97 x 4.62 x 1.25 | first unnamed; stone, graphite, bottle, silver, claret | Estate car, 4.62 m along y with its nose to -y, 1.76 wide, 1.47 high, roof rails, long side windows. |
| car_hatch | 1.64 x 3.82 x 1.21 | first unnamed; brick, slate, ochre, black, olive | Three-door hatchback, 3.82 m along y with its nose to -y, 1.64 wide, 1.41 high, short tail, steel wheels. |
| car_pickup | 1.86 x 5.25 x 1.54 | first unnamed; brick, olive, stone, black, white | Pickup, 5.25 m along y with its nose to -y, 1.86 wide, 1.74 high, open bed with its floor at z 0.70. |
| car_van | 1.92 x 4.98 x 1.88 | first unnamed; navy, silver, ochre, graphite | Panel van, 4.98 m along y with its nose to -y, 1.92 wide, 2.08 high, closed load space, steel wheels. |
| oak_tree_street_oval, _round, _vase, _slim | 9.9 to 11.4 high, crown 2.6 to 3.5 from the trunk | one | Street trees (kit_tree.py): nothing under 4.35 m from 0.8 m off the trunk on. Scale 0.94 to 1.06. For: beside lanes, car parks |
| oak_tree_plaza_round, _spread, _young | 6.5 to 8.0 high, crown 2.1 to 3.8 from the trunk | one | Plaza trees: nothing under 2.7 m. Scale 0.92 to 1.08. For: pavements, plazas, planters |
| wreck_saloon, _saloon_crushed, _saloon_shell, wreck_estate, wreck_hatch, _hatch_shell, wreck_van, wreck_pickup | like the car_ models | faded_sand (default), faded_sky, faded_moss, faded_red, faded_grey | Rusted cars without plates, flat tyres; _shell without wheels, _crushed with the roof pressed in (kit_wrecks.py). For: scrapyard, hidden places |
| car_saloon_unplated | like car_saloon | blue (default) | The blue saloon in the container |

<!-- /kit-plant -->

<!-- kit-casino -->

**Casino and arcade fittings (kit_casino.py, kit_casino2.py).** Written to `.build/kit_casino` first; `python kit_casino_install.py` tests them in the stand-alone compiler and copies only sound ones to Assets. Look at them with `python casino_look.py "model model:version" [top.py views]`. The first version is the default.

| Model | Size (m) | Versions | For |
|---|---|---|---|
| canopy_street_deco, canopy_valet_deco | 5.8 x 2.33 x 0.6 (stays to 1.75); 11.6 x 9.3 x 4.28 with two columns | bronze black red; bronze black | entrances; blank fronts for lettering |
| sign_blade_neon, sign_panel_neon, sign_fin_neon, marquee_arcade | 0.4 x 1.75 x 9.7; 6.4 x 0.1 x 1.0; 1.5 x 0.55 x 6.0; 6.6 x 2.1 x 0.65 | red bronze black; same; turq coral; turq coral | neon signs with blank faces |
| case_poster_lit, window_show_drapes, window_tall_fan | 1.48 x 0.22 x 2.5; 2.3 x 0.17 x 3.1; 1.8 x 3.1 | red navy green; red navy sand; bronze white | fronts; back on y 0 |
| entrance_glazed, entrance_leaf | frame 3.1 x 3.3; leaf 1.04 x 2.44, hinge at the origin | bronze white | double glass doors |
| awning_striped, canopy_dock_steel, door_roller_up, duct_roof | 3.6 x 1.2; 5.0 x 1.6; opening 4.0 x 2.95; 4.8 x 0.7 x 1.05 | stripe coral navy; bronze grey; grey green; steel grey | shops, yards, flat roofs |
| column_round_, column_fluted_, column_square_ + lobby or hall | 4.15 and 4.62 high | lime dark red | halls |
| rail_panel_ring, rail_stair_house, rail_stair_roof, rail_stair_yard, fence_steel_bay, gate_yard_leaf | 1.5 long; run 3.64, 5.46, 4.59; bay 2.0 x 1.86; leaf 3.7 | black bronze; fence also green grey | stairs, roofs, yards; scale x for length |
| bar_counter_fluted, bar_back_lit | modules of 1.60 (x) | walnut green teak | bars |
| stage_lounge, rail_coats, counter_hatch_stone, window_cashier, desk_cashier, door_vault, wall_monitors | 5.4 x 3.7 with curtain; 3.4; 3.2 x 0.72; 1.3 x 1.29; 1.6 x 0.6; passage 1.1 x 2.05; 5.1 x 1.55 | two or three each | clubs, banks, theatres, security rooms |
| light_chandelier_rings, light_gaming_long, light_gaming_dish, light_gaming_trio | 1.9 across, drop 1.75; drop 1.70 | brass chrome; black green red | lobbies; over tables |
| stool_bar_barrel, booth_party, cubicle_toilet, table_prep_steel | seat 0.69; 2.36 x 1.56; 1.25 x 1.5 x 2.08; 2.2 x 0.8 | 4; 3; 3; 2 | bars, party rooms, public toilets, kitchens |
| panel_neon_wave, _star, _rings; desk_change_arcade; counter_prizes; shelf_prizes; counter_snacks | 1.8 x 1.5; 1.7 x 1.1 x 2.45; 2.4; 2.4 x 2.33; 2.6 | three each | games arcade, no games |

| painting_gilt | 1.56 x 0.06 x 1.18, origin at the floor, middle at 1.72 | city coast fans lake | elegant rooms (kit_casino3.py) |
| door_polished_leaf, door_polished_frame, door_polished_frame_double | leaf 1.25 x 2.74, hinge at the origin; openings 1.42 and 2.64 x 2.845 | mahogany ebony | elegant public doors; function `Polished` in casino.cs places and hinges them |
| window_show_velvet | 2.3 x 0.22 x 3.1 | red navy | closed show windows |
| board_name_cashier, board_name_coats | 2.1 and 2.7 x 0.46 | mahogany | raised letters |

window_show_drapes and the material kit_casino_wall_paint are no longer used.

NOT used, never place them (the user wants every playable machine from the server's own add-on): slot_twin, slot_curve, slot_lever, table_blackjack, table_roulette, table_poker, rack_chips, wheel_money, stool_gaming, stool_slot, table_air_hockey.

| **The Meridian (kit_casino4.py)**: ceiling_, chandelier_, column_, wallpanel_, portal_, cage_, sign_, stage_, statue_, floor_, bar_, window_, stand_, bin_ and stanchion_meridian_... | sizes in the docstrings | gold (chandeliers also silver) | the casino only: one shared sheet kit_meridian_sheet.png, three materials (lit, glow, gold); tools/kit_casino4_view.py shows them without the editor |
<!-- /kit-casino -->

<!-- kit-brand -->

**Aether Networks signs (kit_brand.py).** Everything about them, the logo and the places: `docs/BRAND.md`. Fronts face -y; the first version is the default.

| Model | Size (m) | Versions | For |
|---|---|---|---|
| billboard_twin, billboard_twin_lit, billboard_mono, billboard_mono_lit | 11.9 wide, 8.0 and 9.2 high | grey, dark, green, rust | carry a 12 x 4 board |
| billboard_steel, billboard_timber, billboard_roof | 5.9 x 5.8; 6.0 x 5.0; 8.9 x 4.2 high | posts as above; timber grey, dark, teak | carry 6 x 3 boards; roof 9 x 3 |
| board_aether_left, _url, _line, _roof_left, _roof_line, _small_left, _small_url | 12 x 4, 9 x 3, 6 x 3 | dark, light, ember, each _worn; dark_city, ember_city | on the carriers |
| sign_welcome_stone, sign_welcome_timber, sign_welcome_steel | 5.3 x 2.0; 4.6 x 3.1; 6.2 x 3.9 | sand grey; dark brown; ember dark | entrance roads |
| poster_shelter, poster_shelter_wide | 0.87 x 1.60; 1.56 x 0.85 | dark light ember dark_worn; ember dark light | bus shelters |
| banner_lamp, poster_notice, poster_column | 0.62 x 1.95; 0.42 x 0.60; 1.6 x 3.45 | dark light ember; light_worn dark_worn ember; green black | lamp posts, notice boards, squares |
| panel_container, lightbox_wide, lightbox_tall, totem_light | 4.8 x 1.6; 2.4 x 0.8; 0.9 x 1.35; 1.2 x 2.55 | dark_worn light_worn ember_worn; the rest one | containers, walls, pavements |
| plate_plinth, plate_wall | 1.15 x 1.15; 0.8 x 0.46 | sand grey; bronze black | arrival place, walls |

<!-- /kit-brand -->

<!-- kit-arcade -->

**Lucky Gull arcade (kit_arcade.py, 30 Dec 2026).** One version each. Nearly all share one glowing atlas (kit_glow_arcade_atlas, pictures from arcade_art.html), so most cost one draw. Order after a change: `arcade_art.py` (pictures), `blender_run.py kit_arcade.py textures`, `kit_arcade_install.py`, `compile_kit.cs`, `harbour2.cs`. Look without the engine: `blender_run.py kit_arcade.py preview:NAME model ...` gives .build/arcade_art/preview_NAME.png. Names with arcade_ burn day and night in living.cs, and so do lamps within 2.5 m of them.

| Model | Size (m) | For |
|---|---|---|
| arcade_ceiling_waves, _burst, _zigzag | 6.0 x 2.6, z 0 = ceiling, 0.13 deep | neon fields |
| arcade_column | 0.46 x 0.46 x 4.26 | lit column |
| arcade_mural_bay, _space, _wave, _town | 6.30 x 1.58, back on y 0 | black-light murals |
| arcade_sign_play, _prizes, _tokens, _snacks; arcade_board_score | 2.9, 3.75, 2.25, 2.75 wide; 1.96 x 2.20 | lit signs (play hangs from z 0), high scores |
| arcade_prizes_left, _right; arcade_counter_prizes | 1.85 x 0.44 x 2.63; 3.04 x 0.69 x 1.05 | prize wall and case |
| arcade_counter_tokens, arcade_counter_snacks, arcade_snack_wall | 1.88 x 0.68; 2.88 x 0.74; 2.64 wide | token desk, snack bar, shelves with menu |
| arcade_machine_change, arcade_machine_ticket | 0.77 x 0.57 x 1.95 | fittings, not games |
| arcade_gull, arcade_plinth, arcade_badge | 1.72 high; 1.10 round x 0.70; 2.20 round | mascot, its plinth, carpet inlay |
| arcade_bay_play, _prizes; arcade_portal; arcade_window_gull, _star | 4.62 wide; 3.76 x 3.18; 1.92 x 0.45 | front: lit window bays, neon portal, window displays |

<!-- kit-club -->

**Night club, fight club, gun shop (kit_club.py).** Written to `.build/kit_club`; `python kit_club_install.py` tests each file and copies the sound ones. Fronts face -y, the first version is the default. Placed by club.cs, fightclub.cs, gunstore.cs. All racks and cases are empty on purpose.

| Model | Size (m) | Versions | For |
|---|---|---|---|
| neon_fuse, neon_fuse_wall | 1.0 x 0.40; 3.0 x 1.20, back on y 0, middle at z 0 | pink, aqua | the name of the club FUSE, only there |
| ball_mirror | 0.56 across, 0.95 down from z 0 = ceiling | silver, gold | dance floors |
| post_queue, ring_queue | 1.02 high; wall ring, hang it at 0.925 | yellow, grey | the far end of stanchion_rope, 1.9 m from its post: a rope never ends in the air |
| rail_coats_bare | 3.40 x 0.50 x 1.80 | steel, black | coat checks, empty hangers |
| ring_fight, ring_ropes | platform 6.2 x 6.2 x 0.60 (steps to y -3.7 and +3.7); posts and ropes on the same origin, gates at the steps | worn, navy; worn, bright | fight club |
| bleacher_timber | 2.40 x 1.50, seats at 0.42 and 0.84 | grey, teak, dark | stands, joins end to end |
| board_odds | 2.52 x 1.32, back on y 0, middle at z 0, slate face at y -0.030 | black, green | blank board with chalk lines |
| grille_bets | opening 2.20 x 1.15 in a wall 0.20 thick, z 0 = counter | black, grey | betting and cash windows |
| bell_ring | 0.30 x 0.16 x 0.34 | brass, steel | timekeeper's table |
| rack_long_empty, rack_short_empty | 2.00 wide, z 0.55 to 2.15, 0.24 and 0.20 deep, back on y 0 | dark, pale, grey | empty wall racks |
| case_glass_empty, counter_shop_plain | 1.60 x 0.60 x 1.02, join end to end | dark, grey, teak | shop counters |

<!-- /kit-club -->

**Dry Fork shooting range (kit_range.py, 30 Dec 2026).** Fronts face the shooter (-y); moving pieces have their origin on their axle. Placed by range.cs, moved by ironvale_range.csx. Heights and versions: docstrings of kit_range.py.
| target_silhouette, target_popper, plate_round, gong_round, gong_square, gong_large, target_trolley | figure 1.05 high, popper 1.05, plate 0.22, gongs 0.6 to 1.04 on a bar | white (default) coral butter (sand) | moving targets, placed as engine Props |
| target_lifter, target_popper_base, rack_plates_steel, gong_frame, gong_frame_large, rail_target, rail_target_end, target_paper | their stands; paper 1.75 high | grey or green | range |
| bench_shooting, rest_bags, divider_lane, barrel_clearing, post_range_pistol, post_range_rifle, button_range | firing line | see script | range |
| sign_range_road, _club, _rules, _danger, _pistol, _rifle, _long; sign_dist_10 .. _250; sign_lane_1 .. _6 | boards with cut letters | white butter green | range |

**The islands (kit_island.py, placed by islands.cs).** Whole buildings are models here, so that they vanish with distance; reach in metres in `REACH` at the top of the script. Never run `kit_far.py write` over them: it does not know these distances.

| Model | Size (m) | Versions | For |
|---|---|---|---|
| lighthouse_tower, lighthouse_stair (one turn, 3.6 high, stack five), lighthouse_head, lighthouse_lens, lighthouse_beam | 7.4 across, 18 to the gallery, 24.6 to the vane; one origin and yaw for all, door at -y | coral navy; iron; black green; off lit; warm | Merrow Light |
| cottage_keeper | 8.7 x 6.5 x 5.1, floor z 0, base 1.8 deep, door at x -1.2 | white | keeper's cottage |
| bunker_station, rack_receivers, mast_station | 11.0 x 6.0 x 2.95; 1.30 x 0.40 x 2.25; 17 high, guys to 6 m | grey; grey; rust | signal station |
| wreck_hull + wreck_frame (same origin) | 18 x 5.5, floor z 0.15, way in at -y | grey; dark | wreck on a flat beach |
| rock_den | 12 x 11 x 4.6, chamber 5.6 x 2.7, mouth at -y | default, pale | hide-out; the ground is its floor |
| jetty_long, jetty_rough | bays of 4.0 x 2.4 and 2.5 x 1.5 along y, deck top z 0, piles to -7 and -6 | grey | landing stages |
| shelter_sail, step_stone | 3.9 x 3.3 x 2.4, open to -y; 1.7 x 0.48, top z 0 | white; grey | camp; doorsteps |
| sign_merrow, sign_merrow_light, sign_station, sign_station_log, sign_den | boards with cut letters | one each | islands |