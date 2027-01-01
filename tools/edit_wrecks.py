"""Hidden Places: the 15 old background vehicles become kit cars: rusted wrecks (kit_wrecks.py), a tipper, a low trailer and the blue saloon without plates.
    python edit_wrecks.py          shows what would change
    python edit_wrecks.py write    copies secrets.cs to the backup folder first, then writes. A second run changes nothing."""
import shutil, sys
from pathlib import Path

T = Path(__file__).resolve().parent; B = T.parent / "backups" / "20261230_fixlist"; K = lambda s: " ".join(f"models/ironvale_kit/{n}.vmdl" for n in s.split())
ALL = K("wreck_saloon wreck_saloon_crushed wreck_saloon_shell wreck_estate wreck_hatch wreck_hatch_shell wreck_van wreck_pickup car_saloon_unplated truck_tipper trailer_low")
EDITS = [
    ("scrap_ball scrap_block vista_car vista_pickup vista_van vista_truck vista_flatbed old_window", f"scrap_ball scrap_block {ALL} old_window"),
    ('id is "upholstered_armchair" or "vista_van" or "vista_pickup" ?', 'id is "upholstered_armchair" ?'),
    ('void Wreck( string id, Vector3 at, float yaw, Color c, GameObject g, Rotation? tilt = null ) { Item( id, at, yaw, g, 1, c, true, Rotation.FromYaw( yaw ) * (tilt ?? Rotation.Identity) ); var b = modelCache[id].Bounds; At( at, yaw, () => Blocker( b.Mins / U * .94f, (b.Maxs / U * .94f).WithZ( b.Maxs.z / U * (id == "vista_car" ? .75f : .85f) ), g ) ); }',
     '// Vehicles of kit_wrecks.py, kit_cars.py and kit_plant.py, solid themselves. yaw: where the nose points. wrecks_set.cs, run after this script, puts them on the ground (tag "wreck") or on the car below ("wreckstack"). faded_sand is the default look.\n'
     'void Wreck( string id, Vector3 at, float yaw, string version, GameObject g, Rotation? tilt = null, string tag = "wreck" ) { var o = KitPut( id, W( at ), 0, g, version == "faded_sand" ? null : version, 1, Rotation.FromYaw( heading + nestYaw + yaw ) * (tilt ?? Rotation.Identity) * Rotation.FromYaw( 90 ) ); o.Tags.Add( "parked" ); o.Tags.Add( tag ); }'),
    ('Wreck( "vista_truck", V( 19.5f, -14.5f, .02f ), 104, new Color( .42f, .44f, .34f ), g ); Kit( "crate_box:olive", V( 18.6f, -18.3f, GL( 18.6f, -18.3f ) ), 30 ); Kit( "crate_box:grey", V( 19.8f, -18.9f, GL( 19.8f, -18.9f ) ), -12 );',
     'Wreck( "truck_tipper", V( 19.55f, -15.2f, .02f ), 104, "green", g ); Kit( "crate_box:olive", V( 18.0f, -18.5f, GL( 18.0f, -18.5f ) ), 30 ); Kit( "crate_box:grey", V( 17.4f, -17.0f, GL( 17.4f, -17.0f ) ), -12 );   // the crates fell off its left side'),
    ('Wreck( "vista_pickup", V( 6.4f, -7.4f, .02f ), 24, new Color( .50f, .42f, .34f ), g );', 'Wreck( "wreck_pickup", V( 6.4f, -7.4f, .02f ), 24, "faded_moss", g );'),
    ("Tube( PAINTED, V( X, 20, 5.38f ), V( X + a * 1.1f, 20 + b * .8f, 4.3f ), .014f, 4, false );", "Tube( PAINTED, V( X, 20, 5.38f ), V( X, 20, 3.05f ) + Rotation.From( 5, 12, -4 ) * V( a > 0 ? .15f : -.82f, b * .55f, 1.15f ), .014f, 4, false );"),
    ('Item( "vista_car", V( X, 20, 2.95f ), 12, g, 1, new Color( .52f, .34f, .26f ), true, Rotation.From( 5, 12, -4 ) );', 'Wreck( "wreck_saloon_shell", V( X, 20, 3.05f ), 0, "faded_red", g, Rotation.From( 5, 12, -4 ), "wreckhung" );   // its slings are tied to the edges of the roof'),
    ('var wait = new[] { ("vista_car", 57f, 14f, 88f), ("vista_van", 60.6f, 13.6f, 92f), ("vista_car", 57f, 8f, 94f), ("vista_pickup", 60.6f, 7.4f, 86f), ("vista_car", 57.1f, -8f, 90f), ("vista_car", 60.6f, -8.2f, 270f), ("vista_van", 57f, -14f, 91f), ("vista_car", 60.8f, -14.4f, 87f) }; int w = 0; foreach ( var (id, x, y, a) in wait ) { Wreck( id, V( x, y, .02f ), a, (w % 4) switch { 0 => new Color( .55f, .38f, .3f ), 1 => new Color( .62f, .62f, .56f ), 2 => new Color( .36f, .44f, .5f ), _ => new Color( .5f, .47f, .33f ) }, g ); w++; }',
     'foreach ( var (id, x, y, a, v) in new[] { ("wreck_saloon_crushed", 57f, 14f, 88f, "moss"), ("wreck_van", 60.6f, 13.6f, 92f, "grey"), ("wreck_estate", 57f, 8f, 94f, "sky"), ("wreck_pickup", 60.6f, 7.4f, 86f, "sand"), ("wreck_saloon_crushed", 57.1f, -8f, 90f, "sand"), ("wreck_hatch", 60.6f, -8.2f, 270f, "red"), ("wreck_van", 57f, -14f, 91f, "sky"), ("wreck_saloon", 60.8f, -14.4f, 87f, "grey") } ) Wreck( id, V( x, y, .02f ), a, "faded_" + v, g );'),
    ('Wreck( "vista_car", V( 57.1f, 14f, 1.2f ), 82, new Color( .6f, .5f, .42f ), g, Rotation.From( 3, 0, 4 ) ); Wreck( "vista_car", V( 57, -8.1f, 1.2f ), 97, new Color( .45f, .5f, .46f ), g, Rotation.From( -2, 0, -4 ) ); Wreck( "vista_flatbed", V( -20, 24.5f, .02f ), 8, new Color( .5f, .42f, .36f ), g );',
     'Wreck( "wreck_hatch_shell", V( 57.1f, 14f, 1.13f ), 82, "faded_red", g, Rotation.From( 1.5f, 0, 2 ), "wreckstack" ); Wreck( "wreck_saloon_shell", V( 57, -8.1f, 1.13f ), 97, "faded_sky", g, Rotation.From( -1, 0, -2 ), "wreckstack" ); Wreck( "trailer_low", V( -23.9f, 23.96f, .02f ), 8, "dark", g );'),
    ('Item( "vista_car", V( .3f, 0, 0 ), 0, g, 1, new Color( .30f, .45f, .70f ), false ); Blocker( V( -2f, -.75f, 0 ), V( 2.6f, .75f, 1.1f ), g );', 'Wreck( "car_saloon_unplated", V( .3f, 0, 0 ), 0, null, g );'),
]

if __name__ == "__main__":
    p = T / "secrets.cs"; raw = p.read_bytes(); nl = "\r\n" if b"\r\n" in raw else "\n"; t = raw.decode("utf-8"); new = t; note = []
    for old, to in EDITS:
        old, to = old.replace("\n", nl), to.replace("\n", nl)
        if to in new: note.append("done"); continue
        assert new.count(old) == 1, (new.count(old), old[:100]); new = new.replace(old, to); note.append("change")
    print(note, "vista left:", new.count("vista_"))
    if new != t and "write" in sys.argv:
        c = B / "secrets_before_wrecks.cs"
        if not c.exists(): shutil.copyfile(p, c)
        assert p.read_bytes() == raw; p.write_bytes(new.encode("utf-8"))
