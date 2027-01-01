"""One-time edit (29 Dec 2026): the machines and wagons of industrial2.cs that were built from faces become models of kit_plant.py."""
import re, shutil
from pathlib import Path

p = Path(__file__).with_name("industrial2.cs"); shutil.copyfile(p, p.parents[1] / ".build" / "industrial2_before_plant.cs")
L = p.read_text("utf-8-sig").split("\n")


def find(s, start=0):
    for i in range(start, len(L)):
        if s in L[i]: return i
    raise SystemExit("not found: " + s)


def block(head, note):
    """First and last line of the Machine( ... ) block whose comment holds `note`."""
    n = find(note); a = n
    while not L[a].startswith(head): a -= 1
    b = n
    while L[b].strip() != "} );": b += 1
    return a, b


def swap(note, new, keep=()):
    a, b = block("Machine(", note); kept = [q for q in L[a + 1:b] if any(k in q for k in keep)]
    L[a:b + 1] = new + ([L[a], "{"] + kept + ["} );"] if kept else [])


swap("cupola: shaft on legs", ['KitPut( "furnace_cupola", new( 300.4f, -278.4f, F ), 0, gMac );   // deck, rails and ladder stay geometry: players climb them'], ("Box( TREAD, new( -1.9f", "foreach ( float h in new[] { 5.2f, 5.75f } )"))
swap("electric arc furnace on its rockers", ['KitPut( "furnace_arc", new( 302.2f, -261.6f, F ), 0, gMac );'])
swap("teeming ladle on the north crane", ['KitPut( "ladle_teeming", new( 312.5f, -261.8f, F ), 0, gMac );'])
swap("four-column hydraulic forging press", ['KitPut( "press_forging", new( 327.2f, -277.6f, F ), 0, gMac ); KitPut( "truck_billet", new( 323.5f, -277.55f, F ), 0, gMac );',
     'In( "Safety yellow", () => { foreach ( float x in new[] { -2.2f, -1.1f, 0, 1.1f, 2.2f } ) Stick( MP, new( 327.2f + x, -280f, F ), new( 327.2f + x, -280f, F + 1.1f ), .05f, .05f ); foreach ( float z in new[] { .6f, 1.1f } ) Stick( MP, new( 325f, -280f, F + z ), new( 329.4f, -280f, F + z ), .05f, .05f ); } );'])
swap("reheating furnace: firebrick box", ['KitPut( "furnace_reheat", new( 328.2f, -259.2f, F ), 0, gMac ); KitPut( "table_roller", new( 334.2f, -259.2f, F ), 0, gMac );'])
i = find("foreach ( float y in new[] { -271.6f, -264.4f } ) Machine("); j = i
while L[j].strip() != "} );": j += 1
L[i:j + 1] = ['foreach ( float y in new[] { -271.6f, -264.4f } )', '{', '\tKitPut( "boiler_shell", new( 289.6f, y, F ), 0, gFac );',
              '\tIn( "Black iron", () => Tube( MP, .4f, 12, new( 292.2f, y, F + 3.25f ), new( 292.2f, y, F + 4.6f ), new( 282f, y, F + 4.6f ) ) ); In( "Machine grey", () => Tube( MP, .11f, 8, new( 289.6f, y + .1f, F + 3.4f ), new( 289.6f, y + 1.9f, F + 3.4f ), new( 295.8f, y + 1.9f, F + 3.4f ) ) );', '}']
i = find("void Wagon( float x, bool stakes )"); j = find("Wagon( 312, false );", i); tail = L[j].split("Wagon( 342.0f, false );")[1]
L[i:j + 1] = ['KitPut( "wagon_flat", new( 312, RY, RT ), 0, gRail ); KitPut( "wagon_stakes", new( 327.1f, RY, RT ), 0, gRail ); KitPut( "wagon_flat", new( 342.2f, RY, RT ), 0, gRail, "rust" ); KitPut( "wagon_hopper", new( 369f, RY, RT ), 0, gRail ); KitPut( "wagon_tank", new( 382.2f, RY, RT ), 0, gRail );' + tail]
p.write_text("\n".join(L), "utf-8"); print("lines", len(L), "Machine left:", sum("Machine(" in q for q in L))
