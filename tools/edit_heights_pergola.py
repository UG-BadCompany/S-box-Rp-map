"""One-off record (29 Dec 2026): the lookout tower on the Sable Heights promenade is gone (user: "remove that ugly tower", "or change it to something way better").
Its place on the belvedere terrace is now an open teak pergola on stone columns, 3.4 m high, with a lounge round a fire bowl facing the bay."""
import shutil
from pathlib import Path

T = Path(__file__).resolve().parent; p = T / "heights.cs"; t = p.read_text("utf-8")
assert t.count("// tower: four turns of stairs up to an open lantern above the treetops") == 1
shutil.copyfile(p, T.parent / "backups" / "heights_before_pergola.cs")
hole = 'Holed( ( a, b, c, d ) => Top( FLAG, a, b, c, d, TZ ), X0, X1, YS, YN + .02f, 946.3f, 949.7f, -923.4f, -918.2f );'
assert t.count(hole) == 1
t = t.replace(hole, "Top( FLAG, X0, X1, YS, YN + .02f, TZ );")
a = t.index("	// tower: four turns of stairs up to an open lantern above the treetops"); b = t.index("	LampAt( 948, -914, 71.6f, 9, 1.3f );")
new = """	// pergola: ten stone columns, teak beams and slats, open on all sides; the lounge under it looks south over the bay
	bld = "Pergola"; const float gx0 = 940.6f, gx1 = 955.4f, gy0 = -923.7f, gy1 = -916.3f, HZ = TZ + 2.85f;
	for ( int i = 0; i < 5; i++ ) foreach ( float y in new[] { gy0, gy1 } ) { float x = gx0 + (gx1 - gx0) * i / 4; B( "lime" ); Bx( PLASTER, x - .26f, x + .26f, y - .26f, y + .26f, TZ, TZ + .3f ); Bx( PLASTER, x - .22f, x + .22f, y - .22f, y + .22f, HZ - .1f, HZ ); B( "limer" ); Lathe( PLASTER, V3( x, y, TZ + .3f ), 16, (.2f, 0), (.16f, .08f), (.145f, 2.2f), (.2f, 2.36f), (.2f, 2.45f) ); }
	B( "teak" ); foreach ( float y in new[] { gy0, gy1 } ) foreach ( int s in new[] { -1, 1 } ) Bx( WOODA, gx0 - .75f, gx1 + .75f, y + s * .1f - .035f, y + s * .1f + .035f, HZ, HZ + .24f );
	for ( float x = gx0 - .45f; x < gx1 + .5f; x += .74f ) Bx( WOODA, x - .035f, x + .035f, gy0 - .7f, gy1 + .7f, HZ + .16f, HZ + .36f ); for ( float y = gy0 - .5f; y < gy1 + .55f; y += .31f ) Bx( WOODA, gx0 - .7f, gx1 + .7f, y - .025f, y + .025f, HZ + .36f, HZ + .41f );
	foreach ( var (id, x, y, yaw, version) in new (string, float, float, float, string)[] {
		("firebowl_stone", 948, -920.3f, 0, null), ("sofa_teak_low", 948, -917.55f, 0, null), ("sofa_teak_low", 944.95f, -920.3f, 90, null), ("sofa_teak_low", 951.05f, -920.3f, -90, null), ("table_side_teak", 946.45f, -917.6f, 20, null), ("table_side_teak", 949.6f, -917.5f, -35, null), ("table_side_teak", 945, -921.75f, 75, null),
		("chair_rope_round", 942.2f, -918.2f, 28, null), ("chair_rope_round", 942.1f, -922, 62, "navy"), ("chair_rope_round", 953.9f, -918.1f, -24, null), ("chair_rope_round", 953.8f, -922.1f, -66, "navy"), ("lounger_teak", 937.9f, -920.6f, 8, null), ("lounger_teak", 939.2f, -920.9f, -4, null), ("lounger_teak", 957.6f, -920.8f, 3, null), ("table_side_teak", 958.7f, -920.2f, 0, null),
		("planter_bowl", 936.7f, -923.8f, 0, null), ("planter_bowl", 959.3f, -923.8f, 0, null), ("plant_palm", 941.6f, -916.4f, 15, null), ("plant_palm", 954.5f, -916.4f, 200, null), ("lantern_teak", 946.7f, -921.9f, 12, null), ("lantern_teak", 949.4f, -922.3f, 40, null), ("lantern_teak", 940.4f, -919.4f, 0, null) } ) KitPut( id, V3( x, y, TZ ), yaw, root, version );
	foreach ( float x in new[] { 943.6f, 948f, 952.4f } ) HangAny( "light_rattan", V3( x, -920, HZ + .16f ), .7f, root ); LampAt( 948, -920.2f, TZ + 2.15f, 9, 1.1f ); LampAt( 948, -920.3f, TZ + .75f, 5, .8f, new Color( 1f, .55f, .22f ) );
"""
t = t[:a] + new + t[b:]
t = t.replace("promenade with lookout tower,", "promenade with a pergola terrace,").replace("8. Promenade, belvedere terrace and lookout tower", "8. Promenade and belvedere terrace with its pergola")
p.write_text(t, "utf-8"); print("done")
