# Placement faults

Things that stand in the wrong place or face the wrong way. Indoors and Outdoors are kept by two inspectors; repairers set the status.

## Indoors

Kept by the indoor inspector. S = seriousness: 1 absurd or blocking, 2 clearly wrong, 3 small. Positions and yaw as written in the scripts, world metres. Yaw = object yaw; kit models face yaw - 90, most engine models face yaw + 0 (`tools/facing.json`). Pictures: `docs/shots/pl_i_*.png`. Measured with `tools/indoor_export.cs`, `indoor_rules.py`; looked at with `indoor_tour.py`.

### Police headquarters (dt_police.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I1 | 2 | -354.05,-58.10,43.98; -354.05,-60.90,43.98 | Downtown Police/monitor_screen, keyboard_desk (front desk) | The raised ledge of the counter runs through the middle of both screens | Make the ledge narrower: first depth -.62f becomes -.22f, so it ends 12 cm behind the screens | dt_police.cs:394 (second OB of `dk`); same at 397 for MON | pl_i_police_15, ray: wood at z 44.30 | fixed, render rv_pol1 |
| I2 | 2 | -363.80,-54.40,44.00; -363.80,-52.00,44.00 | Downtown Police/monitor_screen (booking counter) | Same: ledge through both screens | Ledge depth -.6f becomes -.22f | dt_police.cs:417 (`bc`, wood) | pl_i_police_10, ray: wood at z 44.35 | fixed: ledge ends 12 cm behind the screens, ray from the screen to the front panel 0.25 m free |
| I3 | 2 | -377.70,-74.00,47.60 and -377.60,-69.80,48.41 | sofa_tuxedo and tv on cabinet_a3, break room | Sofa and television stand side by side on one wall and both look west: nobody can watch from the sofa | Sofa to -380.90,-69.80 yaw 90 (faces the set); the table group of -381.40,-70.40 (table and three chairs) goes to -379.20,-74.20 | dt_police.cs:440 | pl_i_police_29 | fixed, render rw_break |
| I4 | 2 | -414.80,-62.65,45.30 | tv on rack_evidence, property store | Television stands on the top shelf inside the archive boxes of the rack | Remove it, or put it on the floor at -410.60,-62.60,43.20 yaw -90 beside the racks | dt_police.cs:528, `P( TV, -22.8f ...` | pl_i_police_36 | fixed: removed |
| I5 | 3 | -379.10,-71.45,44.01 | tv on cabinet_a3, briefing room | Stands behind the audience: all 18 chairs look west, away from it | Tv and cabinet to -391.40,-73.20 yaw 0, beside the badge at the front | dt_police.cs:410 | pl_i_police_1, pl_i_police_20 | fixed, render rw_brief |
| I6 | 3 | -389.40,-68.75,43.95; -380.60,-68.75,43.95 | telephone_desk on both interview tables | A telephone within a suspect's reach in the interview rooms | Take `K( "telephone_desk:grey" ...)` out of the loop, or use `desk_papers` | dt_police.cs:412 | pl_i_police_18 | fixed: removed |
| I7 | 3 | -349.00,-74.00; -346.40,-74.00; -343.80,-74.00, z 44.27 | monitor_screen on the records counter | Screens at standing height with ordinary desk chairs behind them, no keyboards | Chairs become `stool_back` (same places and yaw) and add `keyboard_desk` 0.22 m south of each screen, yaw 0 | dt_police.cs:404 | pl_i_police_25 | fixed, render rw_rec |
| I8 | 3 | -350.60,-79.63,43.20 and -348.60,-79.63,43.20 | rack_files, rack_evidence | Tall racks stand across the south window of the records room | rack_files to -351.86,-75.65 yaw 90 on the west wall; leave rack_evidence out | dt_police.cs:404, `Shelf` loop | pl_i_police_11 | fixed, render rw_rec |

Good: cells, armoury, lockers, desks and their chairs, filing cabinets, waiting benches. Not counted: pillows on the bar side of nine cell bunks, which is usual.

### Hospital and fire house (dt_medical.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I9 | 1 | -442.95,-53.30,43.20 and -442.95,-53.30,47.30 | toilet_a, fire house washrooms on both floors | Turned round: the cistern faces the room, the bowl is 16 cm from the wall, nobody can sit on it | Yaw 180, position stays (cistern then 7 cm off the wall) | dt_medical.cs:650, `WC ... 0` becomes 180 | pl_i_ma_5, pl_i_medical_43, rays | fixed, render rv_wc, ray: 3 m free in front |
| I10 | 1 | -476.50,-15.60,43.15 | toilet_a, washroom at the north end | Same: bowl 21 cm from the wall, cistern to the room | -476.38,-15.60 yaw 180 | dt_medical.cs:693 | pl_i_ma_4, rays | fixed, ray: 2.8 m free in front |
| I11 | 2 | -443.70,-151.80,43.20 | chair_office_task, office behind reception | Chair has its back to its desk (160 degrees off) | Yaw 100 | dt_medical.cs, office at -442.76,-151.9 | pl_i_ma_7 | fixed: yaw 100 |
| I12 | 3 | -476.60,-138.20,43.35 | picture_trio, ground floor store | Pictures hang behind the medicine shelves, two thirds hidden | Leave them out in store rooms | dt_medical.cs:312, wall picture helper | pl_i_medical_4, ray: shelf 0 cm in front | fixed: left out |
| I13 | 3 | -449.85,-67.00,47.30 | tv_lowboard, fire house day room | The set stands in the middle of the room with its back to the dining table | Keep the sofa; put the set against the wall it can reach, or stand a `bookcase_low` back to back with it at -449.38,-67.00 yaw 90 | dt_medical.cs:653 | pl_i_ma_8 | fixed: bookcase_low behind it, render rv_day |

### City hall and courthouse (dt_civic.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I19 | 2 | -407.23,-199.13,43.75 | office_chair, desk and monitor of the court clerk | The desk stands so close to the judge's bench that the chair is pushed into its panels (0.37 m) | Desk and monitor 0.45 m north: desk -407.23,-197.90, monitor -407.23,-197.88, chair -407.23,-198.68, yaws as now | dt_civic.cs:256, call at -407.23,-198.35 | pl_i_ia_1, rays: 0.37 and 0.28 m into oak | fixed: chair 0.64 m from the panels (rays) |
| I15 | 3 | -354.30,-130.70,51.00 | picture_frame_03 between two cabinet_b | The standing frame bridges the gap between the two chests of drawers | x -354.60,-131.00 (on top of the left one), yaw 180 | dt_civic.cs:518 | pl_i_civic_6 | fixed: stands on the left chest, gap 0.1 cm (ray) |
| I16 | 3 | -402.60,-173.37,43.75 | pew_timber, last row | The back is 13 cm inside the oak panel | y -173.52 | dt_civic.cs:262 | ray 0.13 m | fixed: 13 cm in front of the panel (rays) |

### Hotel, theatre and square (dt_hotel.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I20 | 1 | -211.47,-208.50; -201.07,-208.50; -196.68,-208.50, z 50.20 | toilet_a in the three suites | Turned round: cistern to the room, bowl 7 cm from the wall | x + 0.03, yaw 0. The script already says 0: run dt_hotel.cs again | dt_hotel.cs:567 | pl_i_ma_3, rays | fixed: yaw 0, cistern 3 cm from the wall (rays) |
| I21 | 2 | -211.47,-208.50,50.20 and -210.20,-208.60,50.21 | toilet_a and bathtub_01, suite 301 | The toilet stands 14 cm inside the end of the tub | Tub x -210.03 | dt_hotel.cs:579 | pl_i_ma_3, overlap 0.14 m | fixed: tub at x -210.03, 13 cm between them (rays) |
| I22 | 2 | -204.00,-215.80,50.16 | upholstered_armchair, corner suite | Stands 17 cm inside the bed and 35 cm from the wall it looks at | -203.60,-216.60 only if free, otherwise leave it out | dt_hotel.cs, suite block after line 579 | overlap 0.17 m, pl_i_ma_1 | fixed: armchair left out |
| I23 | 3 | -198.60,-205.90 and -191.40,-205.90,43.22 | coffeetable_a before the lobby sofas | The table stands end-on to the sofa, 18 cm from it | Yaw 90, y -205.75 | dt_hotel.cs, lobby seating | pl_i_ia_7 | fixed: yaw 90, y -205.75 (measured) |
| I24 | 3 | -207.00,-231.40 and -207.00,-230.40,43.20 | fridge (2), hotel kitchen | Stand 66 cm off the wall | x -206.40 | dt_hotel.cs, kitchen | pl_i_ib_7, ray 0.66 m | fixed: 6 cm from the wall (rays) |

### Banks and offices (dt_finance.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I25 | 3 | -315.35,-214.29; -210.67; -207.04; -203.42, z 43.15 | chair_office_task, four tellers' places | The counter with the screens is made for standing (1.2 m), the chairs are ordinary low ones: the sitter looks at the panel | `stool_back` in their places, front to the counter (yaw 100) | dt_finance.cs:206 and teller line after 345 | pl_i_ia_2 | fixed: stool_back |
| I26 | 3 | -308.40,-224.40,43.15 | fridge, staff room | Stands free, 1.16 m off the wall behind it | x -309.52 | dt_finance.cs:367 | ray 1.16 m | fixed: at the wall, ray 0.5 m from its middle |
| I27 | 3 | -315.50,-203.00,45.00 | end of the teller hall, dark and light wall face | Ragged torn edge where two wall faces cross (flicker) | Move the dark face 1 cm forward | dt_finance.cs, teller hall walls | pl_i_ia_2, right of the far chair | no fault: the edge is the round vault door standing open, seen against the granite wall behind it; render sc_v2 |

### Shops (dt_retail.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I18 | 3 | -354.75,-245.40 and -354.75,-244.40,43.18; -518.16,-269.15 and -519.22,-269.15,43.17 | fridge (2), shelf_shop_bulk (2) | Tall pieces stand across the edge of a window | Along the wall to the next blank stretch, or a low piece instead | dt_retail.cs | rays: wall behind the foot, glass behind the top | fixed: a low freezer in place of the two fridges; the hardware shelves end before the window |

### Library, station and convention centre (dt_halls.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I28 | 2 | -165.40,-303.60,43.20 | ticket_machine, convention lobby | Its back is 17 cm inside the wall | x -165.57 | dt_halls.cs:495, `CE - .4f` becomes `CE - .57f` | ray 0.17 m | fixed: x -165.57, back at the wall |
| I29 | 3 | -183.30,-309.60,43.20 | chair_office_task at the information desk | Low chair behind a counter for standing | `stool_back`, same place and yaw | dt_halls.cs | pl_i_ia_4 | fixed: stool_back, render rx_info |

### Corner block of downtown (downtown.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I30 | 2 | -241.95,-143.50,43.18 | modern_shelving_wall_a1 | The shelf runs through the wall of the booth: half of it hangs outside in the garage | y -144.50 (one metre south, all inside) | downtown.cs | pl_i_ib_6, ray 0.90 m | fixed: y -144.67, 2 cm inside the booth wall (ray) |

### Downtown apartments (dt_apartments.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I31 | 1 | -497.30,-302.65,51.63 | lamp_table_task, study of 12 Market | The desk lamp floats in the air beside the desk | -497.35,-302.85,51.52 | dt_apartments.cs, desk fitting (table at line 53) | pl_i_ia_6, ray: 0.86 m above the floor | fixed: stands on the desk (gap 0) |
| I32 | 2 | -497.35,-303.45,51.63; -497.62,-303.40,51.64; -476.60,-308.90,52.93; -317.40,-324.90,44.17 | computer_monitor_01 (3), computer_keyboard | Float 8 to 12 cm above their desks: the new desks are lower than the old ones | z 51.52, 51.52, 52.82, 44.09 (floor + 0.74) | dt_apartments.cs, desk fitting and site office | pl_i_ia_6, rays | fixed: dt_apartments.cs sets screens, keyboards and table lamps down on what is below them; gap 0 on all four |
| I33 | 2 | -311.75,-324.30,43.35 | locker_group_01, site office at Foundry Point | Comes out through the cabin wall, one locker stands outside | y -324.55 | dt_apartments.cs, site office (LOCKERS) | pl_i_ib_0, ray 0.23 m | fixed: 2 cm inside the wall (rays) |
| I34 | 2 | -345.10,-308.55,57.22 | fridge_retro, Marlowe House flat on this floor | Stands inside the kitchen units, the worktop runs through it | Leave out 0.65 m of the units there, or put it at the end of the row | dt_apartments.cs, kitchen fitting | ray: worktop at z 58.13 inside the fridge, 0.37 m | fixed: kitchen row 0.65 m shorter in the furnished flat, picture rq_marl |
| I35 | 3 | -405.22,-377.20,46.27 | tv_trestle, Granite Terrace 1 | Stands 0.9 m off the wall in the way to the door | x -406.08 | dt_apartments.cs | pl_i_ib_4 | fixed: 3 cm from the wall (rays) |
| I36 | 3 | -463.90,-320.65 and -473.00,-320.72, z 52.07 | fridge_tall and wardrobe_slab, Tannery Lofts | Stand across the edge of a window | Along the wall to the brick beside it | dt_apartments.cs | rays: glass behind the upper half | fixed: both stand between the windows, pictures rq_loft, rq_loft2 |

The fire extinguishers here (44 on the stair landings) are right: the bottle is at the wall, the hose hangs free.

### Harbour Town (harbour2.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I37 | 3 | -175.28,-869.00; -166.08,-869.10; -156.08,-869.00; -52.28,-868.00; -43.28,-868.00; -34.28,-867.60, z 14.20 | sofa in cottages 1 to 6 | A sofa is the only thing in the living room: no table, lamp or television, the houses look unfinished | Add per house `table_coffee_plank` 1.2 m in front (x + 1.2, yaw 90) and `tv_trestle` on the opposite wall facing the sofa | harbour2.cs:724, 736 and the same calls | pl_i_if_3 | fixed: coffee table and television opposite the sofa in all six (rays on two) |
| I38 | 3 | -86.38,-866.45,14.20 | couch_exam, surgery | Head end 1.2 m off the wall, blocks the middle of the room | y -865.28 | harbour2.cs:792 | pl_i_ie_6, ray 1.20 m | fixed: head end 5 cm from the wall (ray) |

### Harbour Row (harbour.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I39 | 3 | -15.90,-915.50,14.20 | cooker, pub kitchen | The chest freezer stands 47 cm in front of the oven door | Freezer 0.5 m further along the wall | harbour.cs:663, `chestfreezer` | pl_i_ie_5, ray 0.47 m | fixed: freezer 0.5 m further along |

### Surfside (surfside.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I63 | 3 | 190.65,-862.90 and 191.75,-862.90,12.52 | shelf_shop_packets, shelf_shop_tins, Low Tide Gas | Wall shelves stand free in the shop, their bare backs to the customers | One `shelf_shop_gondola` at 191.20,-862.90 yaw 0 instead of the two, or a second pair back to back (y -862.88, yaw 180) | surfside.cs, gas shop | measured only: nothing behind for 4.7 m and more | fixed: gondola, render sd_gas |
| I64 | 3 | 186.07,-861.90,12.52 | fridge_retro, Low Tide Gas | Stands across the edge of a window | Along the wall to the blank part | surfside.cs, gas shop | rays: glass behind the upper half | fixed: moved to y -864.0, not in a picture |
| I65 | 3 | 228.92,-908.90,12.31 | shelf_linen_door, motel linen room | Stands 2.2 m off the wall behind it | Back on the nearest wall | surfside.cs, `Linen Shelves` | measured only: ray 2.18 m | no fault: this shelf hangs on the swinging leaf named Linen Shelves, the way into a secret; it stays |

### Sable Heights (heights.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I66 | 3 | 994.60,-886.60,74.60 | wooden_desk_01, upstairs room of the Casa | A desk without a chair is all there is in this corner | `chair_office_manager` at 995.45,-886.60 yaw -90 (looks at the desk) | heights.cs, Casa upper floor | pl_i_ih_7 | fixed: chair_office_manager added |

### Alder Court homes (suburbs2.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I40 | 2 | -884.88,674.62,75.45 | wardrobe_panel, bedroom of Bungalow 26 | Its doors are 17 cm from the side of the bed: they cannot open and nobody gets past | Bed -885.30,673.40 to y 672.55 if the south wall allows, otherwise the wardrobe to the foot of the bed at -887.35,674.62 yaw 0 | suburbs2.cs, bungalow fitting (table at line 406) | ray 0.17 m | fixed: bed moved 0.85 m south, 2.6 m free in front of the wardrobe (ray) |
| I41 | 2 | -847.40,672.60,75.45 | desk_pedestal, study of Alder House 20 | Drawers and knee hole look at the wall, the chair and screen are at its back | Yaw -90, everything on it stays | suburbs2.cs, house 20 study | pl_i_ic_0 | fixed: yaw -90 |
| I42 | 3 | -884.58,677.75,75.45 | toilet_close, Bungalow 26 | Stands 38 cm off the wall behind it | x -884.22 | suburbs2.cs, bungalow bath | pl_i_ic_1, ray 0.38 m | fixed: 2 cm from the wall (ray) |
| I43 | 3 | -834.23,634.90,75.45; -814.69,638.08,75.45; -822.78,677.20,75.45 | toilet_close, basin_cabinet, basin_pedestal | The open bathroom door stands 20 to 25 cm in front of them | Hang the door the other way (hinge on the far side) | suburbs2.cs, bathroom doors | pl_i_ic_4, pl_i_ic_5, pl_i_id_0 | fixed: 1.16, 1.61 and 1.57 m free in front of them (rays); in house 22 the door kept its hinge |

### Fernhollow homes (suburbs.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I44 | 2 | -821.24,579.20,75.45 | picture_trio, Ranch house 14 | The third picture sticks out past the corner into the hall | y 578.75 | suburbs.cs, ranch living room | pl_i_if_0, ray: 0.19 m gap behind one side | fixed: y 578.75, lies on the wall (ray) |
| I45 | 3 | -819.40,578.98,75.45 | armchair_wing, Ranch house 14 | Coffee table 13 cm in front of it | 0.3 m back: y 579.28 | suburbs.cs, ranch living room | ray 0.13 m | fixed: y 579.28 |
| I46 | 3 | -806.90,537.32,78.35 | basin_cabinet, Colonial house 11 upstairs | Open door stands 23 cm in front of it | Hang the door the other way | suburbs.cs | ray 0.23 m | fixed: 1.28 m free in front (ray) |

### Birch Road homes (suburbs3.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I47 | 1 | -838.70,472.88,75.45 | picture_sea, Bungalow 6 | The picture hangs in the open bathroom doorway, on nothing | y stays, x -836.95 or leave it out | suburbs3.cs, bungalow hall pictures | pl_i_ic_7, rays: no wall behind 3 of 5 points | fixed: picture left out, the next one hangs 6 m away on a wall |
| I48 | 2 | -808.20,435.88 and -806.70,436.30, z 75.20 | toilet_close and desk_steel_pedestal, back room of the corner shop | The toilet stands open in the office, 0.4 m beside the desk | Toilet and basin out, or a cubicle wall 1.0 m wide between them | suburbs3.cs:567 and the shop's back room | pl_i_id_5 | fixed: toilet and basin left out |
| I49 | 2 | -806.70,436.30,75.20 | desk_steel_pedestal, corner shop | Drawers look at the wall, chair and screen are at the back | Yaw 180 | suburbs3.cs, shop office | pl_i_id_5, ray 0.12 m | fixed: yaw 180 |
| I67 | 3 | -841.70,470.91,75.45 | sofa_club and tv_old, Bungalow 6 | The television stands beside the sofa and looks past it (65 degrees off the seat) | Television opposite the sofa: -841.70,468.30 yaw 180 | suburbs3.cs, bungalow living room | pl_i_ih_0 | fixed: opposite the sofa, 2.5 m free in front (ray) |

### Harlan village and farms (village.cs, rural.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I50 | 2 | 105.90,757.03; 107.10,757.18; 108.90,757.15, z 97.30 | fridge, chest_freezer, wooden_desk_01, feed store | Stand 33 and 22 cm inside each other, and the desk 30 cm inside the side wall | Fridges x 103.30, 104.15, 105.00; freezer x 106.50; desk x 108.58 | rural.cs, feed store | pl_i_if_1, overlaps | fixed: fridges and freezer as listed; desk at x 109.15 instead of 108.58, which lay in the partition (it is 1.9 m long); plan and flood checked |
| I51 | 2 | 57.16,743.85,97.60 | washing_machine, farmhouse | Back 11 cm inside the wall trim | x 57.28 | rural.cs, farmhouse washroom | ray 0.11 m | fixed: 3 cm from the wall (ray) |
| I52 | 3 | 62.52,742.45,100.60 | bed_iron_double, farmhouse | Head 1.2 m off the wall, in the middle of the room | x 63.70 | rural.cs, farmhouse upstairs | pl_i_if_2, ray 1.22 m | fixed: head 4 cm from the wall (ray) |
| I53 | 3 | -14.52,867.75,98.00; 18.60,847.30,97.68; 29.50,891.20,97.65 | wardrobe_panel, kitchen_shelving_01 (2) | Tall pieces across the edge of a window | Along the wall to the blank part | village.cs | rays: glass behind the upper half | fixed: wardrobe y 867.50, store shelf x 19.20, hall shelf x 31.03, on solid wall beside the windows (rays) |

### Lake cabins, lodge and highlands (lake.cs, highlands.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I54 | 2 | 862.32,847.70,132.95 | picture_frame_02, Birchwater Cabin | Hangs half over the frame of the bedroom door | Scale 0.8 and y 847.45 (the wall between the doors is 0.66 m) | lake.cs, Birchwater | pl_i_ig_6, ray: 2 of 4 corners without wall | fixed, render sa_i54 |

`chair_ladderback` in the fire lookout, bed and stove in Copperhead Mine were measured and are fine.

### Salvage yard, radar station and homesteads (secrets.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I55 | 2 | -521.20,881.65,67.92 | sink_02, homestead kitchen | Hangs in the room without a wall behind it, its side 29 cm inside the log wall | -521.35,881.66 yaw -90, back on the north wall beside the cooker | secrets.cs:603, `180` becomes `-90` | pl_i_ie_0, rays: 4.7 m free behind | fixed, render se_oven |
| I56 | 2 | 804.40,1017.80,75.40 | bentwood_chair at the desk, radar station | Turned away from the desk (150 degrees off) | Yaw -95 | secrets.cs:389 (yaw 60) | measured against the desk at 804.60,1016.95 | fixed, render sa_i56 |
| I57 | 3 | 908.40,-150.90,65.16 | wooden_desk_01, salvage office | Chair at the back of the desk, drawers on the other side | Desk yaw -90 | secrets.cs:703 | measured: chair -151.8, drawers to +y | fixed, render sa_i57 |

### Underground (underground.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I59 | 3 | -187.60,-134.20,36.00 and 222.50,-94.80,29.50 | wooden_desk_01 (2), service lobby and pump room | Drawers 7 and 12 cm from the wall, the chair sits at the back of the desk | Yaw -90 | underground.cs:313 and 548 | pl_i_ig_5, rays | fixed; lobby seen (sa_i59), pump room same change |
| I60 | 3 | 225.60,-94.25,29.50 | locker_group_01, pump room | One locker stands inside the concrete pillar | x 225.25 | underground.cs:548 | pl_i_ig_3, ray 0.33 m | fixed, render sa_i60 |

### Kessler Quarry (quarry.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I61 | 2 | 1053.35,-296.30,22.95 | fridge, site office | Its door looks at the end of the worktop, 5 cm away: it cannot be opened | Yaw -90, y -296.20 (back on the north wall) | quarry.cs:531, `180` becomes `-90` | pl_i_ig_0, ray 0.05 m | fixed, render sa_i61 |
| I62 | 3 | 896.98,-344.70; -342.86; -340.60; -338.76, z 22.42 | workbench_steel (4) | Stand 45 cm off the wall with the tool boards | x0 + .55 instead of x0 + .98; parts_drawers and tins with them | quarry.cs:483 | pl_i_ig_1, ray 0.45 m | fixed, render sa_i62; the tool boards stand on the ribs of the wall now, render sd_board |

### Port Sable (waterfront.cs)

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I68 | 2 | 402.00,-962.42,14.40 | fire_extinguisher, Transit Shed 1 | The bottle is 19 cm inside the brick wall | y -962.22 | waterfront.cs, Transit Shed 1 | ray 0.19 m | fixed at y -962.45 and yaw 90, against the wall (ray); -962.22 lies inside the wall. The second bottle in the office at 375.3,-967.7 stood in the wall as well and is turned too |
| I69 | 3 | 372.90,-962.62,13.41 | locker_group_01, Transit Shed 1 | Lockers stand across the edge of a window | Along the wall to the blank part | waterfront.cs, Transit Shed 1 | rays: glass behind the upper half | fixed: x 371.85, on solid wall between the windows, picture rt_lock |

### Eye tour, evening of 29 December

| No | S | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|
| I70 | 2 | about 350 places | Downtown Streets/oak_tree_3 | Leaves begin at 16 % of the height: every street tree hung over the pavement below 2.3 m (median 1.26 m) | High clear trunk; 2.3 m over pavements, 4.3 m over lanes | dt_streets.cs | pl_i_o6a, pl_i_o6b | partly fixed: weed_tree_large with a high crown; twigs at the trunk still 1.4 to 1.7 m, over lanes lowest 2.0 to 3.4 m. The trees of the other downtown scripts are unchanged (about 115) |
| I71 | 2 | police garage | Downtown Police/tyres | Stood on edge without support | Lying flat in stacks | dt_police.cs | picture | fixed |
| I72 | 3 | bungalow | Surfside/bathroom door | Casing poked into the living room | Door 14 cm along | surfside.cs | picture | fixed |
| I73 | 3 | motel reception, passages | Surfside/pot and passage | Empty pot; passage gaps at the ends | Plant; gaps closed | surfside.cs | picture | fixed |
| I74 | 2 | 240.9,-906.2,13 to 16 and the other room corners | Surfside/room corners | Bright hairline of daylight in the corner of the walls | Closed corner | surfside.cs, Rm | pl_r_2824_0, pl_i_m1 | fixed in all rooms made with Rm; one corner looked at afterwards |
| I75 | 2 | several | Hidden Places/tools and ladders | Leaned on nothing or stood inside studs | Against a wall | secrets.cs, badlands.cs, mine.cs, lake.cs, caves.cs | indoor_lean.cs | fixed: 1 of 23 leaning things is left with a gap of 7 cm (axe at -890.34,862.74) |
| I76 | 3 | quarry office | Kessler Quarry/survey_stakes | 13 cm inside the wall | y0 + .35 | quarry.cs | indoor_lean.cs | fixed |
| I77 | 2 | -451,-135, upper floors | Downtown Medical/core partition | Slit of 0.3 m to the open air over the full height | Closed | dt_medical.cs | pl_i_z4, indoor_slit.cs | fixed |
| I78 | 2 | public washrooms | Downtown Medical/mirrors | Slabs of tread plate instead of mirrors | mirror_plain over each basin | dt_medical.cs | pl_i_mir | fixed |
| I79 | 2 | -298.2,-263.9 and three more | towers and hotel/lift cabs | The cab can be seen in a void behind the lift wall, only from inside that void | nothing | none | indoor_star.cs, both ways | no fault: closed voids, no door leads there |
| I80 | 2 | -309.8,-225.6 | Downtown Finance/bank staff room | West wall missing: black back of the deposit boxes in view | Plaster wall | dt_finance.cs | pl_r_1215_1, pl_i_m3 | fixed |
| I81 | 3 | -299.3,-36.2; -292.2,-55.9; -252.6,-38.8; -448.5,-136.7 | Downtown Halls and Medical/lift pits | Grass under the open goods cages | Concrete pit floor | dt_halls.cs, dt_medical.cs | pl_r_1454_0, pl_i_z3 | fixed; Calloway House looked at (pl_i_e1), the other two warehouses not |
| I82 | 2 | -164.4,-227 and -141.4,-227 | Hotel and Square/auditorium | Bare ground beside the stage behind the steps | Carpet | dt_hotel.cs | pl_r_1742_0, pl_i_z1 | fixed |
| I83 | 2 | stage of the Majestic | Hotel and Square/stage | Trees seen through the open scenery dock beside the screen | Black backdrop, legs, borders | dt_hotel.cs, kit_stage.py | pl_i_s1 to s8, indoor_stage.cs | fixed: no ray from any seat into the open air; after the last shift only 84 of 216 eye points were tested again |
| I84 | 2 | -199.6,-199.1 and -190.4,-199.1 | Hotel and Square/planters | Stood in the middle of the two outer lobby doors | Beside the doors, x -201.6 and -188.4 | dt_hotel.cs | ho3, pl_i_s6 | fixed |
| I85 | 2 | hotel washrooms and guest bathrooms | Hotel and Square/mirrors | Metal slabs instead of mirrors | mirror_plain over each basin | dt_hotel.cs | pl_r_1797_0, pl_i_h1 | fixed; one guest bathroom looked at (pl_i_e2) |
| I86 | 2 | courthouse washrooms | Downtown Civic/mirrors | Metal slabs instead of mirrors | mirror_plain over each basin | dt_civic.cs | pl_i_h3, pl_i_h4 | fixed |
| I87 | 1 | -306..-293,-123.5..-112.5,43.0 | Downtown District/Canal Court | Two doors led into a room of 146 m2 with a grass floor and a missing wall | Floor, wall, light | downtown.cs | pl_r_2874_0, pl_i_c1, pl_i_c2 | fixed |
| I88 | 2 | 58..64,747.4,100.3 | Harlan Flats/farmhouse stairwell | Gap of 30 cm under the upper wall: view into the rooms below | Closed | rural.cs | pl_r_2520_0, pl_i_f1 | fixed |
| I89 | 3 | -52.30, -47.28, -42.26, -37.24, -32.22, y -918.80 | Harbour Row/Row Houses | Slit of 2 cm beside a wall corner, between rooms | Closed corner | harbour.cs | indoor_slits, pl_r_2427_0, pl_i_h2 | fixed: wall made 2 cm longer in all five houses, one looked at |
| I90 | 3 | -402.94, -400.43, -391.94, -389.43, y -301.68, z 49 to 53 | Downtown Apartments/22 and 24 Market | Slit of 3 cm to the open air beside the windows | Closed | dt_apartments.cs | indoor_slits | fixed: the bay wall is 25 cm thick now, as the window frames need; pictures rv_bay, rv_bay2 |
| I91 | 3 | 22 Market, bays | Downtown Apartments/bay openings | Jamb of the opening in raw red brick inside a plastered room | Plaster | dt_apartments.cs | pl_r_900_0, pl_r_905_0 | fixed: the opening and the window edges in the bays are lined in plaster (22 and 24 Market; 26 has no bay); pictures rv_bay, rv_near |
| I92 | 3 | -98.21,-873.70 | Harbour Town/Rescue Station | Slit of 1.3 cm | Closed | harbour2.cs | indoor_slits | not found any more: rays from four places at three heights, lining and window reveal meet |
| I93 | 3 | cottages, hotel | Harbour Town/bathroom tiles | The dark top edge of the tile picture runs as a rusty band across the middle of the wall | Another tile or height | harbour2.cs | pl_r_2471_0, pl_r_2497_0 | fixed: floortilec, repeat 1.2, in all rooms of harbour2.cs with wall tiles; pictures ru_tile1, ru_tile3 |
| I94 | 3 | 157.50,-869.5; -861.5; -853.5; 185.70,-865.30 | Surfside/shop row and gas station | Slits of 1 to 2 mm to the open air | Closed | surfside.cs | indoor_slits | open: not measured again after the corner repair |
| I95 | 3 | about 190 basins | homes, mostly apartments | No mirror over the basin | Mirror | several | count over the export | open, for the next version |

## Outdoors

<!-- outdoors: begin (written by tools/place_write.py) -->
Seriousness: 1 absurd or blocking, 2 clearly wrong, 3 small. Positions x, y in metres. Yaw is the object's own yaw; the front of each model is in `tools/facing.json` (kit: -y at yaw 0). 'Pieces' counts every object with that fault. Pictures: `docs/shots/`.

### Downtown streets and squares

| No | S | Pieces | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|---|
| O1 | 1 | 7 | -336.2,-65.3; -477.6,-240.9; -161.3,-185.7; -323.4,-14.5; -435.6,-348.1; -222.4,-40.7; -479.3,-95.6 | Downtown Streets/Junction models/sign_plate_large with 'SPEED LIMIT 25' | All speed limit signs show the driver on their side their blank back; the text can only be read from the opposite lane, looking back | Turn each by 180 degrees, plate and text; positions and yaws in `.build/place_dt_speed.txt` | dt_streets.cs:433, `var toward = Left( k.d )` must be `-Left( k.d )` | sheet pl_o_sheet_f (f4), pl_o_a6; angle to the driver 170 to 180 deg, 7 of 7 | fixed: all 6 plates turned, yaws as listed (measured), picture ro_speed |
| O2 | 3 | 1 | -323.45,-14.45 | same, on the corner of Depot Street | This one also stands 0.4 m inside the carriageway line of Route 9 | At -323.0,-12.0 or leave it out | dt_streets.cs:431, point (-324,-15) | road distance -0.4 m | fixed: plate left out |
| O3 | 1 | 17 | -424.35,-302.16; -240.41,-295.65; -142.27,-95.65 and more | Downtown Streets/Junction models/sign_stop | 17 of the stop signs have a street tree 1.6 to 4.2 m in front of the plate: a driver sees the sign only at the last moment, or not at all | No street tree within 9 m before a stop sign: move or drop the listed tree, list `.build/place_dt_stopsigns.txt` | dt_streets.cs:309 and 422: for each entry of `stops` add (s, 9) on the approach side to `noTree[c]` | pl_o_f1, f2, f3, f6 (driver's eye at 14 m); trees measured | fixed: trees keep 8.5 m away from stop signs along the kerb; measured: nearest tree to any of the 25 signs 5.6 m, all others over 11 m |
| O4 | 2 | 5 | -336.1,-153.95; -336.1,-52.71; -265.97,-188.73; -323.9,-226.33 | Downtown Streets/Furniture/bus_stop_flag, bus shelters | Street tree 3.7 to 7 m before the stop flag, crown over the flag and in front of the shelter; the driver and the waiting people do not see each other | Keep trees 9 m away before a shelter; list `.build/place_dt_busstops.txt` | dt_streets.cs:401, widen `occ[c].Add( (s, 5.6f) )` for trees only through `noTree` | pl_o_f5, pl_o_b2 | fixed: trees keep 11 m away from shelters; measured: nearest tree to any flag 10.1 m |
| O5 | 2 | 45 | -338.08,-13.09; -424.38,-68.17; -378.99,-200.66; -336.22,-113.58 and more | Downtown Streets/Lamps | 45 of 234 street lamps stand 1.4 to 2.2 m from the trunk of a street tree: arm and lamp head stick in the crown | At least 4 m between lamp and trunk; move the tree, not the lamp, along the kerb. List `.build/place_dt_lamps_in_trees.txt` | dt_streets.cs:402: after placing a lamp add (s, 3) to `noTree[c]`; it is read by the tree loop in line 422 | pl_o_e8, pl_o_b1; distances measured, all lamps | fixed: measured, no lamp closer than 4.2 m to a trunk |
| O6 | 3 | 1 | -222,-140; -324,-215; -395,3 | Downtown Streets/Trees/oak_tree_3 | Lowest branches of the street trees hang at 1.4 to 1.8 m over the walk: the player walks with the head through leaves and branches | Street trees at 1.3 times the size, so that the crown starts above 2.3 m, or 0.6 m closer to the kerb | dt_streets.cs:369 `Tree`, scale .85 to 1.25 | pl_o_b1, b2, e7 | changed: street trees 1.15 to 1.45 instead of 0.85 to 1.25 in size; height of the lowest branches not measured again |
| O7 | 2 | 18 | -211,-242,47.8; -516.1,-317.5,46.3; -371.4,-264,47.4 and more | security_light on back walls | Flood light mounted sideways: its bracket points along the wall, the box sits half in the bricks and the lamp shines along the wall | Subtract 90 from the yaw (front of this model is +y, not +x); exact yaws in `.build/place_dt_lights.txt` | dt_hotel.cs:408, 517, 656, 774, 775, 797; dt_apartments.cs `SEC`; dt_retail.cs:330, 657; downtown.cs has them right | pl_o_a1, a5, pl_o_front9 | fixed (measured by the inspector, scene of 18:15) |
| O8 | 2 | 4 | -518,-317.5,46.4; -418,-317.5; -342.6,-362.5; -369,-264,45.6 | aircon_unit_medium_wall, aircon_unit_large_wall | Air conditioner hangs edge-on, half inside the wall; the fans blow along the bricks. No bracket under it | Subtract 90 from the yaw, fans away from the wall; exact yaws in `.build/place_dt_aircon.txt` | dt_apartments.cs `ACW`; dt_retail.cs:330 | pl_o_a3, a5, pl_o_front5 | fixed (measured by the inspector, scene of 18:15) |
| O9 | 3 | 47 | -288.1,-152.9; -304.2,-155.4; -489,-320.7 and more | metal_wheely_bin*, wheelie_bin at walls | Bins stand with a short side to the wall: the lid opens along the wall | Turn by 90 so that the hinge side is at the wall (front is +y); exact yaws in `.build/place_dt_bins.txt` | downtown.cs:778; dt_apartments.cs:813, 832; dt_halls.cs:511, 653, 763; dt_hotel.cs:811; dt_police.cs:488, 539; dt_retail.cs:523, 699 | pl_o_c4, pl_o_front3 | fixed (measured by the inspector, scene of 18:15) |
| O10 | 2 | 13 | -314,-242; -288,-235.6; -286.1,-217.2; -246,-260.2 (13 in all) | Downtown Finance/tree_oak_small_a | Trees of the forbidden kind: dark blue-grey crowns that look dead beside the green oaks across the street | `oak_tree_3`, same positions | dt_finance.cs:554 and 564 | pl_o_d1, d2 beside b8 | fixed: oak_tree_3, render rv_tree |
| O11 | 2 | 1 | -141.4,-139.6 | Downtown Hotel and Square/postbox | A red British pillar box in Union Square, while every other letter box in town is the American kit type | `postbox_round`, same place, yaw -90 (front to the west path) | dt_hotel.cs, `street/postbox` | pl_o_front4; the other 14 are kit | fixed: kit postbox_round, not looked at again |
| O12 | 3 | 1 | -336.29,-21.96 | Downtown Streets/Furniture/cabinet_utility_double | Cabinet stands 1.0 m over the kerb line of Route 9 at the corner | 0.9 m further west | dt_streets.cs:419 | road distance -1.0 m; not looked at | no fault: the cabinet stands on the pavement behind the curved kerb, picture ro_cab |

### Beach town

| No | S | Pieces | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|---|
| O13 | 3 | 2 | -120.0,-912.3; -119.1,-912.3 | Harbour Town/bin_wheelie (Arcade) | Fronts 0.33 m from the arcade wall, wheels to the yard: the lids cannot be opened | Yaw 185, same places | harbour2.cs:997, yaw 5 to 185 | pl_o_j2 | fixed (measured by the inspector, scene of 18:15) |
| O14 | 2 | 1 | -20.4,-915.0 | Harbour Row/bin_wheelie (Tackle Shop) | Front 0.11 m from the shop wall | Yaw 181 | harbour.cs:714 `Bin`: add 180 where the wall lies to the south | measured, no picture yet | fixed: yaw -179, wheels 8 cm from the wall (ray) |
| O15 | 3 | 1 | -45.05,-862.5 | Harbour Town/shower_post_timber | Rinse shower with its pan stands in front of the door of Cottage 5 (door at -43.23,-861.27) | 2.5 m west, at -47.6,-862.5, yaw 180 | harbour2.cs, `Shower` call for the cottage | pl_o_k3 | no fault: it stands in the side yard, the door stays free |
| O16 | 3 | 1 | -44.4,-928.4 | Harbour Row/lounger_low_pair | The two loungers look at a palm trunk 0.4 m in front of their feet, not at the sea | 1.6 m east or west of the palm, yaw 0 | harbour.cs:534 | pl_o_k6 | fixed (measured by the inspector, scene of 18:15) |
| O17 | 3 | 1 | 240.7,-879.25 | Surfside/chair_adirondack with agave | Agave stands in front of the porch, its leaves reach into the chair | Move the agave to 240.6,-881.1 | surfside.cs:573 or 677 `Agave` | pl_o_l2; the dory is fine (pl_o_k7) | fixed (surfside agave moved; the dory had no fault) |
| O18 | 3 | 2 | 180.5,-910.0; -1.7,-862.9 | light_post_globes, lamp_globe_twin | Street lamp 1.1 and 1.3 m from a palm, globes in the fronds | 180.5,-912.8 and 0.9,-862.9 | surfside.cs; harbour2.cs | pl_o_l3: the lamp stands exactly behind the palm trunk | fixed (measured by the inspector, scene of 18:15) |
| O42 | 2 | 1 | 167.0,-883.6 | Surfside/sign_stop (exit of the beach parking) | Stands on the left of the exit lane; the driver finds it on the wrong side | On the right edge of the exit lane, about 167.0,-892, yaw 180; measure the lane edge first | surfside.cs:780 | pl_o_l4: the lane arrow is to the right of the sign | fixed: 167.0,-892.2, yaw 180 |
| O44 | 3 | 1 | 211.4,-932.2 | Surfside/shower_teak (Surf School) | Rinse shower stands alone in the middle of the walk, 1.6 m in front of the school and in the walking line | Against the school's side wall, or beside the ramp to the sand at 178.2,-943.4 | surfside.cs, Taco Stand and Surf School | pl_o_o7 | fixed, render sb_o44 |

### Sable Heights and bay

| No | S | Pieces | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|---|
| O19 | 2 | 4 | 958.6,-826.0; 970.6; 982.6; 994.6 (z 71.75) | Sable Heights/security_light, back of the parade | Mounted sideways, half in the wall, as downtown | Yaw 0 instead of 90; list `.build/place_sable_lights.txt` | heights.cs:583, `Put( SECL, At( n, 3.4f, 0, F + 3.3f ), 90` to 0 | pl_o_j3 (right edge), same model and call as pl_o_a1 | fixed: yaw 0, wall behind it (rays) |
| O20 | 2 | 2 | 965.0,-824.8; 985.0,-824.8 | Sable Heights/metal_wheely_bin_02 | Short side to the wall; the one at 965 stands against the open leaf of the loading door | 963.4,-824.8 and 985.0,-824.8, both yaw 0 (front to the lane) | heights.cs:585 | pl_o_j3 | fixed: picture rq_parade |

### Suburbs

| No | S | Pieces | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|---|
| O21 | 3 | 10 | -822.5,680.1; -815.95,680.1; -841.5,678.8; -807.1,585.4 and more | aircon beside the houses | Condensers stand with a short side to the house, fan along the wall | Fan away from the house; exact yaws in `.build/place_suburb_aircon.txt` | suburbs.cs:280, suburbs2.cs:281, suburbs3.cs:284: `turn - 90` | pl_o_l5, l6 | fixed: all ten, the last one turned to -90 (measured) |
| O22 | 3 | 9 | -820.0,474.0; -838.4,675.6; -852.6,582.4; -827.2,440.4 and more | wheelie_bin at house walls | Bins stand sideways or with the front to the wall | Handle and wheels to the wall (front is +y); exact yaws in `.build/place_suburb_bins.txt` | suburbs*.cs, `P( WBIN, ... )`: subtract 90 from the yaw | pl_o_m3 | fixed: yaws as listed (rays) |
| O23 | 2 | 1 | -810.2,446.6 | Birch Road/telephone_box_no_door | A British telephone box with the sign of a real company, on a lawn 4 m from the street, its opening to the side (west); every other phone on the map is the kit type | `phone_booth`, at -809.4,449.2, yaw 180 (open to the walk) | suburbs3.cs:724 | pl_o_j4, pl_o_front4 | fixed: kit phone_booth, picture ro_phone |
| O24 | 3 | 1 | -808.3,449.6 | Birch Road/newsbox_pedestal | Newspaper box shows its back to the walk and faces the shop lawn | Yaw 180 | suburbs3.cs:724, -90 to 90 | pl_o_j4 | no fault: the walk runs between the box and the shop, the box faces it |
| O25 | 2 | 1 | -871.1,640.75 | Alder Court/bicycle_trail in rack_hoops (park) | The bicycle stands across the rack, frame through all three hoops | At -870.65,640.75, yaw 0 (wheel between the hoops) | suburbs2.cs:614, 180 to -90 in that call | pl_o_j5 | fixed (measured by the inspector, scene of 18:15) |
| O26 | 2 | 1 | -817.9,479.8 | Birch Road/chair_bistro:white | Garden chair touches its table with the back and looks at the fence | Yaw 0 (looks at the table at -817.9,479.2) | suburbs3.cs, garden of Semis 2 and 4 | pl_o_k2 | fixed: yaw 0, looks at the table (measured) |
| O27 | 3 | 3 | -805.9,634.0; -806.1,632.6; -884.9,670.5 | chair_rope_round (No 22), chair_log (No 26) | Both garden chairs look at the kitchen wall 1.1 m away with their backs to the garden; the log chair looks at the end of the bench 0.2 m away | The two chairs yaw 30 and 330 (to the garden, slightly to each other); log chair yaw 0 | suburbs2.cs:485 and the terrace of No 22 | pl_o_l6; log chair measured only | fixed: log chair yaw 0 (measured), garden chairs before |

### Village and farms

| No | S | Pieces | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|---|
| O28 | 3 | 1 | 7.7,868.0 | Harlan Village/bench_park_cast:old (Diner) | Bench stands inside a beech bush | Drop the bush at 8.2,867.8 | village.cs:513 and the bush row beside the diner | pl_o_j7 | no fault: the bush stands beside the bench |
| O29 | 3 | 2 | 21.0,847.3; 18.4,869.0 | Harlan Village/wheely_bin_vista | One bin has its front 0.07 m from the store wall, the other its side to the diner | Yaw -90 and yaw 90 less than now (front is +y) | village.cs:514 | pl_o_m4 | no fault: this bin model has its front at -y, it stands right |
| O30 | 3 | 1 | 93.6,764.4 | Harlan Flats/bin_hooded (feed store pumps) | Mouth of the bin against the canopy post | Yaw 180 | rural.cs, fuel canopy | pl_o_l7 | no fault: the bin has two mouths and stands free |
| O31 | 3 | 1 | 93.76,759.9 | Harlan Flats/fire_extinguisher (pumps) | Stands in the air beside the pump post | On the post, 93.6,759.75 | rural.cs:588 | 40 % overlap; no wall within 0.6 m | no fault: it hangs on the canopy post, pl_o_n1 |

### Works and port

| No | S | Pieces | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|---|
| O32 | 1 | 2 | 445.3,-83.6; 433.6,-85.2 | Industrial District/sign_stop and sign_speed_5 (yard gate) | The two signs are exchanged: a driver leaving the yard finds STOP on the left side, a driver entering finds the limit on the left | sign_stop at 434.7,-83.6, yaw 90; sign_speed_5 at 445.3,-85.2, yaw -90 | industrial.cs, `STOP` and `S5` at the gate | pl_o_m6, m7 | fixed, render rx_gate |
| O33 | 2 | 6 | 334.3,-34.6; 366.8,-4.7; 383.3,-19.6; 308.5,-214.5; 367.0,-214.5; 373.8,-201.2 | security_light on the halls | Mounted sideways on the wall, as downtown | Subtract 90; exact yaws in `.build/place_works_lights.txt` | industrial.cs:416, industrial2.cs:263: `walls[w].yaw - 90`, `hf[w].yaw - 90` | same model as pl_o_a1; wall at the lamp's left side | fixed: yaws measured, wall 0.4 m behind the middle |
| O34 | 1 | 2 | 377.0,-980.15; 392.0,-980.15 (z 17.0) | Port Sable/wall_light (Transit Shed 1) | Lamps are fixed back to front: the glass is pressed against the wall, the housing shows | Yaw 90 instead of -90 on the south side; on the north side -90 instead of 90 (front is -x) | waterfront.cs:383, `WALLL` | pl_o_front9; glass 0.0 m from the wall | fixed: picture rp2_shed |
| O35 | 3 | 2 | 346.6,-35.2; 347.5,-35.2; 385.4,-8.9 | Industrial District/wheelie_bin, metal_wheely_bin | Sideways to the wall | Exact yaws in `.build/place_works_bins.txt` | industrial.cs, `WHEELIE`; :556 | measured, no picture yet | fixed: yaws -178, 180 and -90 |
| O43 | 1 | 1 | 259.5,-832.0 | Road Network/sign_stop (fork of Dock Approach and Sable Heights Drive) | Stands on the asphalt in the middle of the fork, 0.7 m inside Sable Heights Drive | On the sand of the island, about 261.5,-834.0, same yaw | roads.cs (lead) | pl_o_m2; road distance -0.7 m; new place estimated from the picture | fixed: 261.5,-834.0, picture rt_stop |

### Lake and highlands

| No | S | Pieces | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|---|
| O36 | 2 | 1 | 941.9,585.0 | Corrow Highlands/oars_leaning (Osprey Cabin) | Oars lean away from the wall into the air | At 941.9,585.25, yaw 180 | highlands.cs:451, last argument 0 to 180, y 0.27 further out | pl_o_k1 | fixed, render rx_oars |
| O37 | 2 | 1 | 916.55,844.35 | Corrow Lake Cabins/rod_leaning (Stonefly Lodge) | Fishing rod leans away from the wall | Yaw 0 | lake.cs:502, turn 0 to 180 | wall 0.30 m on the front side, nothing behind | fixed: yaw 0, wall behind it |
| O38 | 2 | 1 | 947.05,679.35 | Corrow Highlands/rod_leaning (jetty) | Fishing rod leans on nothing | Lay it against the rail or crate: 180 degrees round and 0.2 m nearer to the crate | highlands.cs:515 | pl_o_l1: the rod stands upright on the deck and touches nothing | fixed: a standing rod_rack in its place, render rx_rack |
| O39 | 3 | 1 | 716.2,654.8 | Corrow Lake Cabins/tools_leaning (Ranger Station) | Pick, shovel and bar lean on nothing | Against the plinth of the station, back to the wall | lake.cs:414, turn -90 | pl_o_k5 | no fault: the tools lean on the stone plinth of the station, render rx_tools |

### Desert, mine and quarry

| No | S | Pieces | Position | Object | What is wrong | What is right | Script | Proof | Status |
|---|---|---|---|---|---|---|---|---|---|
| O40 | 2 | 2 | 1053.98,-299.25 | Kessler Quarry/aircon (Site office) | Unit hangs with the fan pressed against the wall | Yaw -90 | quarry.cs:502 and 535, 90 to -90 | wall 0.04 m at the fan side, pl_o_front5 | fixed, render rx_air |
| O41 | 2 | 1 | 1061.6,-336.8 | Kessler Quarry/sign_speed_20 | Stands 1.0 m inside the ramp and on the driver's left | At 1073.1,-340.1, yaw -60 | quarry.cs, `S20` | side and distance computed from the road line | fixed, render rx_sign |

<!-- outdoors: end -->

## Next version

Written by the indoor inspector on 29 December, 22:30. Row numbers refer to the tables under Indoors.

### Still to repair (indoors)

- About 190 basins in homes, mostly Downtown Apartments, have no mirror (I95). `mirror_plain` "white" at floor height over the basin fits; best as one additive script.
- Street trees (I70): the crowns of `weed_tree_large` in Downtown Streets still have twigs at the trunk from 1.4 to 1.7 m. About 115 trees of the other downtown scripts are the old kind with leaves far below 2.3 m: medical 32, hotel 29, finance 13, apartments 9, civic 8, halls 6, retail 5, district 5, police 1.
- Slits of 1 to 2 mm to the open air at Palm Avenue Shops (157.50, y -869.5, -861.5, -853.5) and Low Tide Gas (185.70,-865.30) (I94): measure again, the corner repair may have closed them.
- Majestic: from the outermost front corner of the hall the brown brick side wall of the stage shows between the black legs. No outside and no dock is visible. A black tint on that wall would finish it.
- Ashcombe, upper floor (896,-786): bath, toilet and basin stand on wooden boards at the end of a large open room, without a partition.
- Fernhollow, bedroom at -822,580: the chest of drawers covers part of the window.
- Transit Shed 1 (402,-979): a pallet with a crate stands across the yellow line of the walkway.

### Looked at, by building

"Seen" = at least one picture taken from inside and looked at. "Through an equal room" = same place on another floor, same size and same main props; the room itself was not looked at. The room list is from 21:20 on that day.

| Building or area | Rooms | Seen | Seen through an equal room | Never seen |
|---|---|---|---|---|
| Alder Court | 41 | 41 | 0 | 0 |
| Badlands | 2 | 2 | 0 | 0 |
| Beach Campground | 4 | 4 | 0 | 0 |
| Birch Road | 44 | 44 | 0 | 0 |
| Caves | 16 | 16 | 0 | 0 |
| Copperhead Mine | 29 | 29 | 0 | 0 |
| Corrow Highlands | 4 | 4 | 0 | 0 |
| Corrow Lake Cabins | 10 | 10 | 0 | 0 |
| Downtown Apartments | 358 | 198 | 160 | 0 |
| Downtown Civic | 16 | 16 | 0 | 0 |
| Downtown District | 19 | 19 | 0 | 0 |
| Downtown Finance | 97 | 32 | 65 | 0 |
| Downtown Halls | 38 | 32 | 6 | 0 |
| Downtown Hotel and Square | 34 | 34 | 0 | 0 |
| Downtown Medical | 31 | 29 | 2 | 0 |
| Downtown Police | 33 | 33 | 0 | 0 |
| Downtown Retail | 30 | 29 | 1 | 0 |
| Fernhollow | 21 | 21 | 0 | 0 |
| Foundry Works | 4 | 4 | 0 | 0 |
| Harbour Row | 28 | 26 | 2 | 0 |
| Harbour Town | 46 | 46 | 0 | 0 |
| Harlan Flats | 19 | 19 | 0 | 0 |
| Harlan Village | 18 | 18 | 0 | 0 |
| Hidden Places | 25 | 25 | 0 | 0 |
| Industrial District | 1 | 1 | 0 | 0 |
| Kessler Quarry | 5 | 5 | 0 | 0 |
| Port Sable | 8 | 8 | 0 | 0 |
| Sable Cove | 3 | 3 | 0 | 0 |
| Sable Heights | 29 | 27 | 2 | 0 |
| Surfside | 45 | 43 | 2 | 0 |
| Terrain | 4 | 4 | 0 | 0 |
| Town Beach | 14 | 11 | 3 | 0 |
| Underground Network | 20 | 20 | 0 | 0 |
| Works East | 9 | 9 | 0 | 0 |
| **All** | 1105 | 862 | 243 | 0 |

Limits of this list:
- 223 furnished rooms were looked at from one side only; in small rooms and stairs the picture is often mostly wall or door.
- One more room, a closed ward of the hospital (-457,-147, z 59 to 61), is not on the list. Its pictures were taken while the hospital was being rebuilt, so it was not seen.
- The list holds only spaces with a door, a lamp or furniture of their own: 1,105 of 2986 roofed spaces the scan found. The rest (voids, roof spaces, ledges, empty spaces) was not looked at one by one.
- Not on the list, so not toured: the casino, the 23 tunnel spaces, the works extension. The secret rooms of "Hidden Rooms" were seen only where a view happened to stand in one.
- Rooms repaired after their picture were looked at again only where the row under Indoors names a new picture.
- Lift landings looked at from the front: hospital 1, hotel lobby, Kessler Tower 3, National Bank 8, Sixty Market 1. The doors sit cleanly in the wall. Not looked at from the front: Marlowe House, Canal House, the goods lifts, the mine, and the other floors.
