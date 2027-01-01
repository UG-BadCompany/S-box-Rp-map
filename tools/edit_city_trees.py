"""Street and plaza trees with a clear trunk (kit_tree.py) instead of oak_tree_3 and weed_tree_large over pavements, plazas, car parks and lanes. Positions stay as they are, no tree is dropped.
Gardens and parks keep oak_tree_3: Union Square, the hospital's quiet garden, the reading garden at the station, the shared garden behind Granite Terrace, Sable Heights, suburbs, village.
    python edit_city_trees.py          shows what would change
    python edit_city_trees.py write    copies each file to backups/20261230_fixlist first, then writes. A second run changes nothing."""
import shutil, sys
from pathlib import Path

T = Path(__file__).resolve().parent; B = T.parent / "backups" / "20261230_fixlist"; B.mkdir(parents=True, exist_ok=True)
K = lambda *n: " ".join(f"models/ironvale_kit/oak_tree_{q}.vmdl" for q in n); STREET, PLAZA = K("street_oval", "street_round", "street_vase", "street_slim"), K("plaza_round", "plaza_spread", "plaza_young")
OLD_TRUNK = lambda g, c, z, r: f'g.Tags.Add( "world" ); var {c} = g.Components.Create<CapsuleCollider>(); {c}.Start = Vector3.Zero; {c}.End = Vector3.Up * {z}; {c}.Radius = {r}; {c}.Static = true; }}'

EDITS = {
"dt_streets.cs": [
    ('await Models( $"oak_tree_3 weed_tree_large ', f'await Models( $"oak_tree_3 {STREET} '),
    ("float STREET = 7.9f / (modelCache[\"weed_tree_large\"].Bounds.Size.z / U);\t// street trees: its foliage starts at a quarter of the height, so 9.1 to 11.5 m tall leaves the walk free (oak_tree_3 has leaves from 16 % up)",
     'string[] STREET = { "oak_tree_street_oval", "oak_tree_street_round", "oak_tree_street_slim", "oak_tree_street_vase" };\t// kit_tree.py: no twig under 4.1 m from 0.8 m off the trunk on, at the smallest scale used here (0.94)'),
    ('var t = Put( "weed_tree_large", p - Vector3.Up * .04f, rng.Next( 360 ), treeRoot, scale * STREET, null, false ); var cap = t.Components.Create<CapsuleCollider>(); cap.Start = Vector3.Zero; cap.End = Vector3.Up * 60 / STREET; cap.Radius = 5 / STREET; cap.Static = true; trees++;',
     'KitPut( STREET[(int)MathF.Abs( p.x * .37f + p.y * .53f ) % 4], p - Vector3.Up * .04f, rng.Next( 360 ), treeRoot, null, .94f + (scale - 1.15f) * .4f ); trees++;')],
"downtown.cs": [
    ("street_lamp_short oak_tree_3 ", f"street_lamp_short {STREET} "),
    ('Put( "oak_tree_3", p - Vector3.Up * .04f, MathF.Abs( p.x * 37 + p.y * 53 ) % 360, root, (5.6f + MathF.Abs( p.x + p.y ) % 1f) / (modelCache["oak_tree_3"].Bounds.Size.z / U), null, false );',
     'KitPut( new[] { "oak_tree_street_oval", "oak_tree_street_round", "oak_tree_street_slim", "oak_tree_street_vase" }[(int)MathF.Abs( p.x * .37f + p.y * .53f ) % 4], p - Vector3.Up * .04f, MathF.Abs( p.x * 37 + p.y * 53 ) % 360, root, null, .94f + MathF.Abs( p.x + p.y ) % 1f * .1f );'),
    ('\tvar trunk = new GameObject( true, "Trunk" ); trunk.Parent = root; trunk.WorldPosition = p * U; trunk.Tags.Add( "world" ); var cap = trunk.Components.Create<CapsuleCollider>(); cap.Start = Vector3.Zero; cap.End = Vector3.Up * 70; cap.Radius = 6; cap.Static = true;\n', "")],
"dt_civic.cs": [
    ("summer_flowers_04 oak_tree_3", f"summer_flowers_04 {PLAZA}"),
    ('void Tree( float x, float y, float z, float k ) { Put( "oak_tree_3", V3( x, y, z ), x * 53 % 360, root, k, null, false ); var g = new GameObject( true, "Trunk" ); g.Parent = root; g.WorldPosition = V3( x, y, z ) * U; ' + OLD_TRUNK("g", "c", 90, 8),
     'void Tree( float x, float y, float z, float k ) => KitPut( k > .7f ? "oak_tree_plaza_spread" : (int)MathF.Abs( x ) % 2 == 0 ? "oak_tree_plaza_round" : "oak_tree_plaza_young", V3( x, y, z ), x * 53 % 360, root, null, .92f + MathF.Abs( x * .37f + y * .19f ) % 1 * .14f );   // clear trunk: people walk under them')],
"dt_finance.cs": [
    ("oak_tree_3 beech_bush_medium", f"{PLAZA} beech_bush_medium"),
    ('void Tree( float x, float y, float h, float s ) => Put( "oak_tree_3", T( x, y, h ), x * 53 % 360, root, s, null, true );',
     'void Tree( float x, float y, float h, float s ) => KitPut( s > .9f ? (int)MathF.Abs( x ) % 2 == 0 ? "oak_tree_plaza_round" : "oak_tree_plaza_spread" : s > .82f ? "oak_tree_plaza_round" : "oak_tree_plaza_young", T( x, y, h ), x * 53 % 360, root, null, .92f + MathF.Abs( x * .37f + y * .19f ) % 1 * .16f );   // clear trunk: people walk under them'),
    ('Put( "oak_tree_3", V3( x, -260.2f, z + .4f ), x * 40, root, .7f );', 'KitPut( "oak_tree_plaza_young", V3( x, -260.2f, z + .4f ), x * 40, root, null, x < -244 ? 1f : .94f );')],
"dt_halls.cs": [
    ("summer_flowers_01 oak_tree_3", f"summer_flowers_01 oak_tree_3 {K('plaza_round', 'plaza_spread')}"),
    ("Tree( x, y, 43.45f, .8f );", 'KitPut( y < -40 ? "oak_tree_plaza_round" : "oak_tree_plaza_spread", V3( x, y, 43.45f ), MathF.Abs( y * 37 ) % 360, root );')],
"dt_retail.cs": [
    ("picture_frame_01.vmdl oak_tree_3", f"picture_frame_01.vmdl {PLAZA}"),
    ('void Tree( float x, float y, float z, float s, string id = "oak_tree_3" )', "void Tree( float x, float y, float z, float s )   // clear trunk: people walk under them"),
    ('Put( id, V3( x, y, z - .05f ), x * 37 % 360, root, s, null, false ); var trunk = new GameObject( true, "Trunk" ); trunk.Parent = root; trunk.WorldPosition = V3( x, y, z ) * U; trunk.Tags.Add( "world" ); var cap = trunk.Components.Create<CapsuleCollider>(); cap.Start = Vector3.Zero; cap.End = Vector3.Up * 70; cap.Radius = 6; cap.Static = true;',
     'KitPut( s < .55f ? "oak_tree_plaza_young" : y > -240 ? "oak_tree_plaza_spread" : x < -410 ? "oak_tree_plaza_round" : "oak_tree_plaza_young", V3( x, y, z - .05f ), x * 37 % 360, root, null, s < .55f ? .93f : 1 );')],
"dt_police.cs": [
    ("metaldoor03a oak_tree_3 office_desk", f"metaldoor03a {K('plaza_young')} office_desk"),
    ('P( "oak_tree_3", 49.0f, 53, 42.95f, 40, .5f, null, false );', 'KitPut( "oak_tree_plaza_young", L( 49.0f, 53, 42.95f ), 40, root );')],
"dt_hotel.cs": [
    ("bench_table_01 oak_tree_3 ", f"bench_table_01 oak_tree_3 {STREET} "),
    ("Tree( x, -255.3f, 43.2f, .72f, x * 41 % 360 );", 'KitPut( (int)MathF.Abs( x ) % 3 == 0 ? "oak_tree_street_round" : (int)MathF.Abs( x ) % 3 == 1 ? "oak_tree_street_oval" : "oak_tree_street_slim", V3( MathF.Abs( x + 193.8f ) < .5f ? x + 1f : x, -255.3f, 43.2f ), x * 41 % 360, root, null, .94f );')],
"dt_apartments.cs": [
    ("summer_flowers_02 oak_tree_3 ", f"summer_flowers_02 oak_tree_3 {PLAZA} "),
    ("Tree( -505, -333, .75f ); Tree( -506.5f, -341, .6f ); Tree( -470, -331.5f, .8f );", 'Kt( "oak_tree_plaza_round", -505, -333, 43.05f, 40 ); Kt( "oak_tree_plaza_young", -506.5f, -341, 43.05f, 200 ); Kt( "oak_tree_plaza_spread", -470, -331.5f, 43.05f, 110 );'),
    ("Tree( -483, -374.5f, .7f ); Tree( -472, -364, .75f );", 'Kt( "oak_tree_plaza_young", -483, -374.5f, 43.05f, 70 ); Kt( "oak_tree_plaza_round", -472, -364, 43.05f, 250 );')],
"dt_medical.cs": [
    ("street_lamp_short oak_tree_3 ", f"street_lamp_short oak_tree_3 {STREET} {PLAZA} "),
    ("if ( MathF.Abs( x + 471 ) > 4 ) Tree( x, y + .75f, F );", 'if ( MathF.Abs( x + 471 ) > 4 ) KitPut( new[] { "oak_tree_street_slim", "oak_tree_street_oval", "oak_tree_street_round" }[(int)(MathF.Abs( x + y ) / 11.4f) % 3], V3( x < -506 ? -509.7f : x, y + .75f, F - .05f ), x * 37 % 360, root, null, .94f );'),
    ("(-514f, -211f) } ) Tree( x, y, 43.02f, .64f );", '(-514f, -211f) } ) KitPut( new[] { "oak_tree_plaza_round", "oak_tree_plaza_spread", "oak_tree_plaza_young" }[(int)MathF.Abs( x ) % 3], V3( x, y, 42.97f ), x * 37 % 360, root, null, .94f + MathF.Abs( x * .37f + y * .19f ) % 1 * .14f );'),
    ("Tree( x, -106.2f, F + .25f );", 'KitPut( x < -458 ? "oak_tree_street_slim" : "oak_tree_street_oval", V3( x, -106.2f, F + .2f ), x * 37 % 360, root, null, .94f );'),
    ("Tree( x, -76.5f, F + .3f, .5f );", 'KitPut( "oak_tree_plaza_young", V3( x, -76.5f, F + .25f ), x * 37 % 360, root, null, x < -450 ? 1f : .94f );'),
    ("Tree( -440.8f, y, 43.2f, .5f );", 'KitPut( "oak_tree_plaza_young", V3( -440.8f, y, 43.15f ), y * 37 % 360, root, null, .95f + MathF.Abs( y ) % 3 * .04f );')],
"heights.cs": [
    ("star_bin oak_tree_3 ", f"star_bin oak_tree_3 {K('street_round')} "),
    ("Tree( 1010.5f, -850, 68.3f, .85f, 30 );", 'KitPut( "oak_tree_street_round", V3( 1010.5f, -850, 68.3f ), 30, root );')],
}

if __name__ == "__main__":
    for f, edits in EDITS.items():
        p = T / f; raw = p.read_bytes(); nl = "\r\n" if b"\r\n" in raw else "\n"; t = raw.decode("utf-8"); new = t; note = []
        for old, to in edits:
            old, to = old.replace("\n", nl), to.replace("\n", nl)
            if to and to in new: note.append("done"); continue
            if not to and old not in new: note.append("done"); continue
            assert new.count(old) == 1, (f, new.count(old), old[:90]); new = new.replace(old, to); note.append("change")
        print(f, note)
        if new != t and "write" in sys.argv:
            c = B / f; c = c if not c.exists() else B / f"{p.stem}_before_trees.cs"
            if not c.exists(): shutil.copyfile(p, c)
            assert p.read_bytes() == raw; p.write_bytes(new.encode("utf-8"))
