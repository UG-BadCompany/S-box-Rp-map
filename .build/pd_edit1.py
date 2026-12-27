from pathlib import Path
R = Path(r"C:\Users\thoma\Desktop\buildrp map"); p = R / "tools/dt_police.cs"; t = p.read_text("utf-8")
def r(a, b, n=1):
    global t
    assert t.count(a) >= 1, a[:80]
    t = t.replace(a, b)
r("// ==== NEXT ====\n", (R / ".build/pd_body2.txt").read_text("utf-8"))
# cleaner interior walls, terrazzo lobby, chart lines
r("z0, z1, .2f, SMOOTH, SMOOTH, sS, sN", "z0, z1, .2f, PRE, PRE, sS, sN"); r("z0, z1, .2f, SMOOTH, SMOOTH, sE, sW", "z0, z1, .2f, PRE, PRE, sE, sW")
r('42.4f, R, T, BRICK, SMOOTH, "brick", "cwall", ops[i]', '42.4f, R, T, BRICK, PRE, "brick", "cwall", ops[i]')
r('B( "greystone" ); Top( SLATE, 35, 49.98f, 10, 25, F );', 'B( "terrazzo" ); Top( AGG, 35, 49.98f, 10, 25, F );')
r('["vinyl"] =', '["terrazzo"] = (C( .80f, .78f, .74f ), 0, true), ["vinyl"] =')
r("1.2f, .012f, .014f, F + h", "1.2f, .012f, .022f, F + h"); r("At( hc, a, .02f, F + h + .06f )", "At( hc, a, .03f, F + h + .06f )")
r('SMOOTH, "brick", "cwall", (2.5f', 'PRE, "brick", "cwall", (2.5f')
p.write_text(t, "utf-8")
