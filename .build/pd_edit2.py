from pathlib import Path
p = Path(r"C:\Users\thoma\Desktop\buildrp map\tools\dt_police.cs"); t = p.read_text("utf-8")
def r(a, b):
    global t
    assert a in t, a[:90]
    t = t.replace(a, b)
# clean painted walls
r("z0, z1, .2f, PRE, PRE, sS, sN", "z0, z1, .2f, PLAIN, PLAIN, sS, sN"); r("z0, z1, .2f, PRE, PRE, sE, sW", "z0, z1, .2f, PLAIN, PLAIN, sE, sW"); r('R, T, BRICK, PRE, "brick", "cwall", ops[i]', 'R, T, BRICK, PLAIN, "brick", "cwall", ops[i]')
r("BRICK_P, SMOOTH,", "BRICK_P, PLAIN,"); r("FQ( Fr( x1 - .1f, y0 + .02f, 0, 1 ), PRE,", "FQ( Fr( x1 - .1f, y0 + .02f, 0, 1 ), PLAIN,"); r("BRICK_R, PLASTER,", "BRICK_R, PLAIN,")
# garage doors between the frames
r("(3f, 8f, FL, 47.7f), (12f, 17f, FL, 47.7f), Dr( 21.2f, FL )", "(5.7f, 10.1f, FL, 47.7f), (10.95f, 15.35f, FL, 47.7f), Dr( 18.4f, FL )"); r(" if ( f == e && i is 1 or 3 && f == e ) continue;", ""); r("y0 + 21.2f, FL, SEC", "y0 + 18.4f, FL, SEC"); r("OB( e, CONCR, 2.6f, 17.4f, 0, 1,", "OB( e, CONCR, 5.4f, 15.65f, 0, 1,")
r("At( e, 10, .02f, 48.35f )", "At( e, 10.52f, .22f, 48.4f )"); r("At( e, 2.3f, .02f, 46.6f )", "At( e, 4.5f, .02f, 46.6f )"); r("At( e, 11.3f, .02f, 46.6f )", "At( e, 16.6f, .02f, 46.6f )"); r("(-1.4f, 72.8f, 0f)", "(-1.2f, 76.4f, 0f)"); r("-2.35f, 64.6f, FL + 1.5f", "-2.35f, 57.5f, FL + 1.5f"); r("P( EXT, -2.5f, 72, FL", "P( EXT, -2.5f, 70.8f, FL")
# reception clear of the dispatch door
r("var dk = Fr( 38.4f, 18.4f, 1, 0 );", "var dk = Fr( 38.4f, 17.7f, 1, 0 );"); r("foreach ( float y in new[] { 19.8f, 22.6f } )", "foreach ( float y in new[] { 19.1f, 21.9f } )")
r('DrV( 5, 28.95f, F, "metaldoor03a", 95 )', 'DrV( 5, 28.95f, F, "metaldoor03a", -95 )')
# basins to the back walls
r("P( BASIN, b, 26.3f, F, 180 )", "P( BASIN, b - 1.2f, 27.9f, F, -90 )"); r("P( BASIN, a, 19.4f, F, 0 )", "P( BASIN, a + 1.2f, 17.6f, F, 90 )")
# fewer lamps and small props
r("Lit( 20, 7.5f, 46, 12, 1.5f ); Lit( 30, 9, 46, 12, 1.5f );", "Lit( 25, 7.5f, 45.9f, 16, 1.9f );"); r("Lit( 12.5f, 26, 50.2f, 13, 1.6f ); Lit( 27.5f, 26, 50.2f, 13, 1.6f );", "Lit( 18, 25, 49.9f, 19, 2f );")
r("Lit( 11, 9, 54.4f, 15, 1.6f ); Lit( 28, 9, 54.4f, 15, 1.6f ); Lit( 11, 26, 54.4f, 15, 1.6f ); Lit( 28, 26, 54.4f, 15, 1.6f ); Lit( 43.5f, 18, 54.4f, 15, 1.6f );", "Lit( 13, 15.5f, 53.9f, 21, 2.2f ); Lit( 38, 15.5f, 53.9f, 21, 2.2f );")
r("Lit( -21.5f, 61, 47.8f, 17, 1.8f ); Lit( -8.5f, 61, 47.8f, 17, 1.8f ); Lit( -15, 74, 47.8f, 17, 1.8f );", "Lit( -15, 60.5f, 47.6f, 19, 2.2f ); Lit( -15, 74, 47.6f, 19, 2f );"); r("Lit( -23, 25.5f, 47.3f, 13, 1.7f ); Lit( -14, 25.5f, 47.3f, 13, 1.7f );", "Lit( -18.6f, 25, 47f, 16, 2f );"); r(" Lit( -12, 9, 46.2f, 9, 1.2f );", "")
r(" P( KEYB, x + f.x * .3f + l.x * .3f, y + f.y * .3f + l.y * .3f, z + .81f, yaw, 1, null, false );", ' B( "tan" ); OB( (L( x, y, 0 ), l, f), PLAIN, .08f, .56f, .2f, .37f, z + .81f, z + .835f );')
r(' foreach ( float y in new[] { 50f, 53.5f, 57f, 61f, 65f } ) P( "pine_shrub_wide", 48.9f, y, 43.0f, y * 40, .8f, null, false );', ' P( "oak_tree_3", 49.0f, 53, 42.95f, 40, .5f, null, false );'); r("metalwheelybin02 pine_shrub_wide", "metalwheelybin02")
p.write_text(t, "utf-8")
w = Path(r"C:\Users\thoma\Desktop\buildrp map\.build\pd_walk.cs"); t = w.read_text("utf-8-sig")
r("(40.2f,24.3f,0), (37.3f,23.8f,0)", "(40.2f,24.1f,0), (37.3f,24.1f,0)"); r("(36.4f,17.4f,0), (36,22,0)", "(35.7f,17.2f,0), (35.7f,20.5f,0)"); r("(3.4f,19.4f,0)", "(3.4f,19.1f,0)"); r("(22.5f,31.7f + .8f,0)", "(23.4f,31.5f,0), (22.5f,32.6f,0)"); r("(8.8f,31.7f,0), (9,32.4f,0)", "(9.1f,31.5f,0), (9.2f,32.4f,0)")
r("(37.5f,13,0), (4,24,0)", "(37.5f,13,0), (30.5f,14,0), (30.5f,21,0), (4,24,0)"); r("(-18,4.1f,0), (-14,4.3f,0)", "(-18,4.35f,0), (-14,4.4f,0)"); r("(-13.2f,4.3f,43.3f), (-13.4f,1.7f,0)", "(-14.4f,4.2f,43.3f), (-14.4f,1.6f,0)")
r("(0,75.2f,43.2f), (-5,75.2f,0)", "(0,72.4f,43.2f), (-5,72.2f,0)"); r("(4,59.5f,0), (-12,59.5f,0)", "(4,61.9f,0), (-12,61.9f,0)"); r("(4,68.5f,0), (-12,68.5f,0)", "(4,67.15f,0), (-12,67.15f,0)"); r("(30.5f,85.5f,43.2f)", "(30.5f,82f,43.2f)"); r("(-4.6f,-4.5f,43.2f)", "(-4.6f,-1.6f,43.2f)")
r('M( "holding tank"', 'foreach ( var (n, x) in new[] { (7, 16.95f), (9, 22.8f) } ) M( "cell " + n, (x,23,43.3f), (x,19.6f,0) );\nM( "holding tank"')
w.write_text(t, "utf-8")
