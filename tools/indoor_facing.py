"""Writes the indoor models into tools/facing.json: {model: {"front": yaw of the front in the model's own frame, "kind": ..., "kit": bool}}.
World yaw of the front = object yaw + front. Kit models: 270 (front is -y). Engine models looked at in docs/shots/pl_i_f1..f10: all 0 (front is +x).
An engine model that shares its name with a kit model is written as "engine/<name>". Entries of others are never touched."""
import json, re
from pathlib import Path
from sb import ROOT
K = [  # first match wins
 ("lamp", r"^light_|^lamp_|^lantern|industrial_strip|industrial_light|studio_light|security_light|wall_light|fire_exit_light|desk_lamp"),
 ("rug", r"^rug_|^mat_"), ("curtain", r"^curtain_"),
 ("bed", r"^bed_(?!roll)|^bunk_cell|^couch_exam|^mattress|sleeping_bag|table_operating"),
 ("sofa", r"^sofa|upholstered_sofa"), ("armchair", r"^armchair|upholstered_armchair"),
 ("stool", r"^stool"), ("seat", r"^chair|_chair|chair$|chair_|^bench_(waiting|court|park|shoes|changing|steel|plank|log|timber|stone)|^pew|^seat_|booth_seat|old_bench|timber_park_bench|kickstool"),
 ("toilet", r"^toilet"), ("basin", r"^basin|^sink"), ("bath", r"^bathtub"),
 ("cooker", r"^cooker|^stove_(box|pot|cook)"), ("fridge", r"^fridge"), ("appliance", r"washing_machine|^machine_(washer|dryer|espresso)|microwave|toaster|chest_freezer"),
 ("tv", r"^tv"), ("screen", r"^monitor_(flat|tube|screen)|computer_monitor|^laptop|keyboard|computer_drive|telephone_desk"),
 ("till", r"cash_register"), ("desk", r"^desk(?!_papers)|wooden_desk|office_desk"),
 ("coffeetable", r"^table_coffee|coffeetable"), ("nightstand", r"^nightstand|^table_side|cabinet_bedside"),
 ("table", r"^table|^wooden_table|cafeteria_table"),
 ("cupboard", r"^wardrobe|^dresser|^bookcase|^case_books|^cabinet_(file|steel|a3|b|tools)|^locker|^shelf_(shop_(?!gondola|produce)|medical|linen)|^rack_(evidence|files|workshop|rifles|radio)|^boxes_deposit|modern_shelving|kitchen_shelving|panel_locker|^sink_scrub|^workbench|kitchen_work_counter|toolchest|parts_drawers|^board_tools|mirror_barber"),
 ("wallpiece", r"^picture|^mirror|extinguisher|clock|radiator|^whiteboard_(wall|blank)|^board_cork|electrical|consumer_unit|hand_dryer|soap_dispenser|towel_rail|signage|clip_sign|aircon|cctv|^panel_headwall|monitor_patient|guitar_wall|breathing_set|hose_reel|mailbox_wall|oar_wall|wetsuit"),
 ("door", r"door"), ("machine", r"^machine_|^lift_two|^panel_desk|^generator|xray|arcade|ticket_machine|tank_day|pump_"),
 ("plant", r"^plant_|flower|grass|shrub|tree|budleja|beech"),
]
FRONT = {"aircon": 90, "aircon_unit_large_wall": 90, "cctv": 270, "clip_sign_01": 90, "wall_light": 180, "security_light": 90, "old_bench": 270, "wheelbarrow": 180, "wheelie_bin": 90, "metal_wheely_bin_02": 90}  # the engine models that differ
def kind(m): return next((k for k, r in K if re.search(r, m)), "none")
if __name__ == "__main__":
    O = [json.loads(l) for l in open(ROOT / ".build" / "indoor_objs.jsonl", encoding="utf-8-sig")]; f = ROOT / "tools" / "facing.json"
    old = json.loads(f.read_text("utf-8-sig")) if f.exists() else {}; both = {o["m"] for o in O if o["kit"]} & {o["m"] for o in O if not o["kit"]}; n = 0
    for o in O:
        if not o["inn"]: continue
        key = ("engine/" if o["m"] in both and not o["kit"] else "") + o["m"]
        if key in old: continue
        k = kind(o["m"]); old[key] = {"front": 270 if o["kit"] else FRONT.get(o["m"], 0), "kind": k, "kit": o["kit"]}; n += 1
    f.write_text(json.dumps(old, indent=0, sort_keys=True), "utf-8"); print(n, "written,", len(old), "in all; same name in kit and engine:", both)
