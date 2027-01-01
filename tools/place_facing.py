"""Adds the outdoor models to tools/facing.json, keeps what is there. front = world direction the front points to at yaw 0 (degrees, 0 east, 90 north); world front = yaw + front.
Engine models were looked at from four sides: docs/shots/pl_o_front*.png."""
import json, pathlib, re
R = pathlib.Path(__file__).resolve().parents[1]; F = R / "tools" / "facing.json"
E = {0: dict(seat="timber_park_bench bentwood_chair wooden_chair upholstered_armchair upholstered_sofa sofa", vehicle="vista_car vista_pickup vista_van vista_truck vista_flatbed",
             sign="sign_stop sign_dead_end sign_speed_5 sign_speed_20 sign_no_entry signage_danger_01 signage_danger_02 signage_danger_03 signage_danger_04 signage_constructionzone_01 signage_cctv_01 signage_keepclear_01 signage_warehousenotice signage_noparking_03 signage_assemblypoint_02 signage_nosmoking_01",
             lamp_arm="street_lamp_short street_lamp_tall", wall_piece="electrical_meter consumer_unit electrical_industrial_panel_1 electrical_industrial_panel_2 electrical_lever",
             machine="street_cabinet_medium street_cabinet_large street_cabinet_old postbox electric_enclosure_old_basket toolchest satellite_dish", counter="cabinet_a3 cabinet_b",
             container="shipping_container_01 shipping_container_02 shipping_container_03 shipping_container_04 shipping_container_05 shipping_container_06 shipping_container_open", bin="grit_bin"),
     90: dict(bin="wheelie_bin metal_wheely_bin metal_wheely_bin_02 metal_wheely_bin_03 metal_wheely_bin_04 blackbin", machine="telephone_box_no_door", wall_piece="aircon aircon_unit_medium_wall aircon_unit_large_wall security_light"),
     180: dict(wall_piece="wall_light", tool="wheelbarrow"), 270: dict(bin="sky_wheely_bin_01", seat="old_bench", wall_piece="cctv")}
NONE = "bench_table_01 park_bin street_bin star_bin skip bike_rack cement_mixer ibc_water_tank water_drum_01 oil_drum_a"
RULE = [("lamp_arm", r"^lamp_street_|^light_post_timber"), ("none", r"^(bollard|planter|pot_(round|belly|tall)|parasol|drum_|barrel|tyre_old|tyre_stack|fire_ring|firebowl|firepit|fire_circle|fountain_(town|round|anchor)|table_|crate|pallet|lamp_|light_post|light_path|light_pier|cone_|rock|boulder|bird_bath|tree_grate|stool_|bucket|play_(roundabout|sandpit|dome|balance|seesaw)|flag|tank_corr|stump|cairn|picnic|hay_|crop_|cable|wrack|driftwood|sandcastle|cylinder|jerry|milk|parking_meter|bench_(stone_block|timber_block|timber_heavy|log_whole|log_split|plank_rustic)|game_table|volley|pump_fuel)"),
        ("seat", r"^(bench_|chair_|lounger|sofa|armchair|daybed|swing_porch|pew|driftwood_seat)"), ("vehicle", r"^(bicycle|bike|boat|kayak|canoe|truck_|van_|trailer_)"),
        ("sign", r"^sign|^bus_stop_flag|^notice_board|^map_board|^post_number|^headstone|^gravestone"), ("wall_piece", r"^(light_wall|lantern_(box|barn|cyl)|mailbox_wall|hose_reel|extinguisher_wall|trap_jaw|oar_wall|rope_hank|shelf_|board_|locker|cabinet_(file|steel)|rack_(work|evid|files|rifle)|clock_facade|fountain_wall|awning_bracket|.*_leaning$)"),
        ("machine", r"^(phone|postbox|newsbox|cabinet_|parking_paystation|bin_|mailbox|bus_shelter|booth|arcade|generator|panel|machine|workbench|grill|stove|tank_|transformer|press|cart_|stall_|stand_|rack_|hydrant|fountain_drink|fuel_pump|locker|compressor|welder)")]
old = json.loads(F.read_text("utf-8-sig")) if F.exists() else {}
new = {}
for fr, kinds in E.items():
    for kind, names in kinds.items():
        for n in names.split(): new[n] = {"front": fr, "kind": kind}
for n in NONE.split(): new[n] = {"front": None, "kind": "none"}
for l in open(R / ".build" / "place_objects.jsonl", encoding="utf-8-sig"):
    o = json.loads(l)
    if o["kit"] and o["open"] >= 3 and o["m"] not in new:
        k = next((k for k, r in RULE if re.search(r, o["m"])), "other"); new[o["m"]] = {"front": 180 if o["m"] in ("van_camper",) else 90 if re.match(r"canoe_out|kayak|boat_dory", o["m"]) else 270, "kind": k}
(R / ".build" / "place_facing.json").write_text(json.dumps(new), "utf-8")
for n, v in new.items():
    if n in old and v["front"] is not None and old[n].get("front") is not None and (old[n]["front"] - v["front"]) % 360: print("DIFFERENT", n, old[n], v)
    old.setdefault(n, v)
F.write_text("{\n" + ",\n".join(f"{json.dumps(n)}: {json.dumps(old[n])}" for n in sorted(old)) + "\n}\n", "utf-8"); print(len(new), "mine,", len(old), "in all")
