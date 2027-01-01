"""One-time change of Arcade() in harbour2.cs (30 Dec 2026): neon hall with the models of kit_arcade.py. Stops if a line is not as expected. Copy before: backups/20261230_next/harbour2_before_arcade.cs"""
from pathlib import Path
p = Path(__file__).with_name("harbour2.cs"); raw = p.read_bytes().decode("utf-8-sig"); nl = "\r\n" if "\r\n" in raw else "\n"; t = raw.replace("\r\n", "\n")
i = t.index("// ======== Lucky Gull:"); j = t.index("// ======== Swell Burgers"); a = t[i:j]


def rep(old, new):
    global a
    assert a.count(old) == 1, (a.count(old), old); a = a.replace(old, new)


def line(start, new):
    global a
    l = [q for q in a.split("\n") if q.startswith("\t" + start)]; assert len(l) == 1, (len(l), start); a = a.replace(l[0] + "\n", new)


rep("Fittings are models of kit_casino2.py.", "Fittings are models of kit_arcade.py (nearly all share one glowing atlas) and kit_casino2.py; the lamps burn by day too, because living.cs takes models named arcade_ as \"always\".")
rep('const string ARC = "materials/ironvale_kit/kit_casino_arcade_carpet.vmat"; matCache[ARC] = Material.Load( ARC ); repeat[ARC] = 2.4f;',
    'const string ARC = "materials/ironvale_kit/kit_arcade_carpet.vmat", ATL = "materials/ironvale_kit/kit_glow_arcade_atlas.vmat"; matCache[ARC] = Material.Load( ARC ); matCache[ATL] = Material.Load( ATL ); repeat[ARC] = 3.2f;\n'
    '\tStyle( "arcwall", .15f, .075f, .27f, true, 0, false ); Style( "arclid", .035f, .03f, .06f, true, 0, false ); Style( "arcglow", 1, 1, 1, false, 0, false );\n'
    '\tvoid Dye( int cell, params Vector3[] q ) { Use( "arcglow" ); var m = new Vector2( 924 + cell % 15 * 48, 1734 + cell / 15 * 48 ); Face( ATL, q, new[] { new Vector2( -9, 9 ), new Vector2( 9, 9 ), new Vector2( 9, -9 ), new Vector2( -9, -9 ) }.Select( v => (m + v) / 2048 ).ToArray() ); }	// one colour field of the atlas')
rep("new[] { .9f, 3.4f, 9.7f, 12.1f } ) Win( F, Xp, s,", "new[] { .65f, 2.95f, 10.05f, 12.35f } ) Win( F, Xp, s,")
rep('Kt( "awning_striped", 2.3f, 0, 3.55f ); Kt( "awning_striped", 12.7f, 0, 3.55f, 0, "coral" ); ',
    'Kt( "arcade_bay_play", 2.8f, 0, 0 ); Kt( "arcade_bay_prizes", 12.2f, 0, 0 ); Kt( "arcade_portal", 7.5f, 0, 0 ); KitPut( "arcade_gull", Wd( v3( 5.35f, -1.25f, 3.995f ) ), turn, part, null, 1.2f ); foreach ( var (x, id) in new[] { (1.65f, "gull"), (3.95f, "star"), (11.05f, "star"), (13.35f, "gull") } ) Kt( "arcade_window_" + id, x, W + .02f, FF ); ')
rep("marquee over the doors, awnings;", "marquee over the doors with the gull on it, neon portal, lit window bays with displays behind the glass;")
rep('Rm( W, W, AW - W, H, FF, C, "seablue", ARC, null, 1.1f, PAINTW, null, null, "white" ); Use( "navy" ); Deck( STUC, W, W, AW - W, H, C, false );',
    'Room( W, W, AW - W, H, FF, C, "arcwall", PLAST, null, false, false ); Use( "white" ); Deck( ARC, W - .05f, W - .05f, AW - W + .05f, H + .05f, FF, true ); Use( "arclid" ); Deck( STUC, W, W, AW - W, H, C, false );\n'
    '\tforeach ( var (a, t, len) in new[] { (v3( W, H, FF ), Xp, AW - 2 * W), (v3( AW - W, W, FF ), Xm, AW - 2 * W), (v3( W, W, FF ), Yp, H - W), (v3( AW - W, H, FF ), Ym, H - W) } )\n'
    '\t{	// dark skirting, and three stripes of black-light paint that stop at the openings\n'
    '\t\tvar n = v3( t.y, -t.x ); var hs = Holes( a, t ); Use( "dark" ); foreach ( var (p, q) in Cut( 0, len, hs.Where( h => h.z0 < FF + .1f ).Select( h => (h.s0 - .1f, h.s1 + .1f) ) ) ) Bx( a, t, PAINTW, p, q, FF, FF + .13f, 0, .02f );\n'
    '\t\tforeach ( var (cell, z, w) in new[] { (34, FF + 1.12f, .09f), (36, FF + 1.24f, .06f), (35, FF + 1.33f, .035f) } ) foreach ( var (p, q) in Cut( 0, len, hs.Where( h => h.z0 < z + w && h.z1 > z ).Select( h => (h.s0 - .12f, h.s1 + .12f) ) ) ) { Vector3 S( float s, float u ) => (a + t * s + n * .006f).WithZ( u ); Dye( cell, S( p, z ), S( q, z ), S( q, z + w ), S( p, z + w ) ); }\n'
    '\t}\n\t')
rep('Use( "raw" ); foreach ( float y in new[] { 3.4f, 6.6f, 9.8f } ) B( DARK,', 'Use( "dark" ); foreach ( float y in new[] { 3.4f, 6.6f, 9.8f } ) B( DARK,')
rep('Style( "arcm", .05f, .13f, .24f, false, 0, false ); Style( "arcn", .95f, .45f, .35f, false, 0, false ); Style( "arcs", .75f, .6f, .3f, false, 0, false ); ', "")
rep('void Fl( string st, float a, float b, float e, float g, float z ) { Use( st ); Quad( st == "arcs" ? GALV : PLAST, v3( a, b, FF + z ), v3( e, b, FF + z ), v3( e, g, FF + z ), v3( a, g, FF + z ) ); } Fl( "arcn",', 'void Fl( int cell, float a, float b, float e, float g, float z ) => Dye( cell, v3( a, b, FF + z ), v3( e, b, FF + z ), v3( e, g, FF + z ), v3( a, g, FF + z ) ); Fl( kind == "wide" ? 35 : 34,')
rep('Fl( "arcm",', "Fl( 17,"); rep('Fl( "arcs",', "Fl( 30,")
line("// ---- hall: neon panels", "\t// ---- hall: neon under the dark ceiling, murals over the machine rows, lit columns at the ends of the islands, the gull under the PLAY sign\n")
line("string[] pn =", '''\tstring[] cn = { "waves", "burst", "zigzag" }; float[] cy = { 1.8f, 5f, 8.2f, 11.6f }; for ( int i = 0; i < 4; i++ ) for ( int k = 0; k < 3; k++ ) Kt( "arcade_ceiling_" + cn[(i + 2 * k) % 3], 3.53f + k * 6.57f, cy[i], C, 0, null, false ); Kt( "arcade_sign_play", 7.8f, 7.6f, C ); Kt( "arcade_plinth", 7.8f, 8.6f, FF ); Kt( "arcade_gull", 7.8f, 8.6f, FF + .7f, -25 ); Kt( "arcade_badge", 7.5f, 1.8f, FF + .003f, 0, null, false );
	Kt( "arcade_mural_bay", W + .005f, 3.5f, 2.5f, 90 ); Kt( "arcade_mural_town", W + .005f, 9.95f, 2.5f, 90 ); Kt( "arcade_mural_space", AW - W - .005f, 3.5f, 2.5f, 270 ); foreach ( var (x, y) in new[] { (4.6f, 2.5f), (4.6f, 6.62f), (11f, 2.5f), (11f, 6.62f) } ) Kt( "arcade_column", x, y, FF );
''')
line('Kt( "shelf_prizes", 12.2f', '''\t// prize corner, tokens and change, high scores, tickets
	Kt( "arcade_prizes_left", 11.13f, H - .005f, FF ); Kt( "arcade_prizes_right", 12.98f, H - .005f, FF ); Kt( "arcade_counter_prizes", 12.05f, 11.5f, FF ); Kt( "arcade_sign_prizes", 12.05f, H - .005f, 3.02f ); Kt( "arcade_counter_tokens", 3.7f, 11.95f, FF ); Kt( "arcade_sign_tokens", 3.7f, H - .005f, 2.85f ); foreach ( float y in new[] { 11.35f, 12.15f } ) Kt( "arcade_machine_change", .54f, y, FF, 90 ); Kt( "arcade_board_score", 7.15f, H - .005f, .95f ); Kt( "arcade_machine_ticket", 8.5f, 13.12f, FF ); Kt( "arcade_machine_ticket", 19.66f, 8.35f, FF, 270 );
''')
line('Kt( "counter_snacks"', '''\tKt( "arcade_counter_snacks", 18.45f, 10.75f, FF, 270 ); Kt( "arcade_snack_wall", AW - W - .005f, 10.75f, FF, 270 ); Kt( "arcade_sign_snacks", AW - W - .005f, 10.75f, 3.3f, 270 ); foreach ( var (y, v) in new[] { (9.8f, "cream"), (10.75f, (string)null), (11.7f, "cream") } ) Kt( "stool_round", 17.7f, y, FF, 20, v ); Kt( "bin_square", 17.2f, 13.0f, FF, 0, "red" ); Kt( "bin_square", 7.5f, .62f, FF, 180 ); Kt( "plant_palm", 19.0f, 12.75f, FF );
''')
line("foreach ( var (x, y, v) in new[] { (2.6f, 4.9f, null)", '''\t// seven coloured lamps, no shadows: pink and blue over the machines, warm at the counters
	foreach ( var (x, y, r, g, b, m) in new[] { (3.5f, 4.3f, 1.5f, .62f, 1.15f, 7.5f), (10f, 3.2f, .75f, .95f, 1.6f, 8f), (16.7f, 4f, 1.25f, .7f, 1.55f, 8f), (7.8f, 7.9f, 1.3f, 1.1f, 1.35f, 7f), (3.4f, 10.9f, 1.4f, 1.1f, .8f, 6.5f), (12.1f, 10.9f, 1.6f, 1.2f, .82f, 6.5f), (17.6f, 10.6f, 1.5f, 1.12f, .78f, 6.5f) } ) { Lamp( Wd( v3( x, y, C - .85f ) ), m, new Color( r, g, b ), part ); lampCount++; }
''')
rep('Kt( "panel_neon_star", 15.8f, AD - W - .005f, FF + 1.45f, 0, "turq" );', 'Kt( "arcade_mural_wave", 15.8f, AD - W - .005f, 1.5f );')
t = t[:i] + a + t[j:]; p.write_bytes((b"\xef\xbb\xbf" if p.read_bytes()[:3] == b"\xef\xbb\xbf" else b"") + t.replace("\n", nl).encode("utf-8")); print("changed")
