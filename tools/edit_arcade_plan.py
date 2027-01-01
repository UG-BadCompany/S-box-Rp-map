"""One-time change of Arcade() in harbour2.cs (30 Dec 2026): the places follow tools/arcade_plan.txt (written by arcade_plan.py), one for each machine of ArcadeWorks. Stops if a line is not as expected."""
from pathlib import Path
p = Path(__file__).with_name("harbour2.cs"); raw = p.read_bytes(); t = raw.decode("utf-8-sig"); nl = "\r\n" if "\r\n" in t else "\n"; t = t.replace("\r\n", "\n")


def rep(old, new):
    global t
    assert t.count(old) == 1, (t.count(old), old); t = t.replace(old, new)


i = t.index("\tvar spots = new List<(string kind, float x, float y, float yaw)>();"); j = t.index("\tvar home = Root( \"Arcade Places\" );"); assert 0 < j - i < 1200
t = t[:i] + '''	// one place for each machine of ArcadeWorks, sizes and ways worked out by arcade_plan.py: name x y yaw width depth and the footprint x0 y0 x1 y1
	var spots = System.IO.File.ReadAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../tools/arcade_plan.txt" ) ).Where( l => l.Length > 0 ).Select( l => { var c = l.Split( ' ' ); var n = c.Skip( 1 ).Select( q => float.Parse( q, System.Globalization.CultureInfo.InvariantCulture ) ).ToArray(); return (id: c[0], kind: c[0] == "scoreboard_wall" ? "board" : n[3] > 1 || n[4] > 1.2f ? "wide" : "cabinet", x: n[0], y: n[1], yaw: n[2], a: n[5], b: n[6], e: n[7], g: n[8]); } ).ToArray(); if ( spots.Length != 32 ) throw new Exception( "arcade_plan.txt: " + spots.Length );
''' + t[j:]
rep("\tforeach ( var (kind, x, y, yaw) in spots )\n", "\tforeach ( var (id, kind, x, y, yaw, px0, py0, px1, py1) in spots )\n")
i = t.index("\t\tint no = nos[kind] = nos.GetValueOrDefault( kind ) + 1; float w = kind"); j = t.index("\t\tvoid Fl( int cell, float a"); assert 0 < j - i < 500
t = t[:i] + '''		int no = nos[kind] = nos.GetValueOrDefault( kind ) + 1; float hx = (px1 - px0) / 2, hy = (py1 - py0) / 2, cx = (px0 + px1) / 2, cy0 = (py0 + py1) / 2, r = yaw * MathF.PI / 180, sx = cx - MathF.Round( MathF.Cos( r ) ) * (hx - .14f), sy = cy0 - MathF.Round( MathF.Sin( r ) ) * (hy - .14f);
''' + t[j:]
i = t.index('int rim = kind == "wide" ? 35 : 34; foreach ( int s in new[] { -1, 1 } )'); j = t.index("\n", i)
t = t[:i] + '''int rim = kind == "wide" ? 35 : 34; if ( kind != "board" ) { foreach ( int s in new[] { -1, 1 } ) { Fl( rim, cx - hx, cy0 + s * (hy - .02f) - .02f, cx + hx, cy0 + s * (hy - .02f) + .02f, .004f ); Fl( rim, cx + s * (hx - .02f) - .02f, cy0 - hy + .04f, cx + s * (hx - .02f) + .02f, cy0 + hy - .04f, .004f ); } Fl( 30, sx - .07f, sy - .07f, sx + .07f, sy + .07f, .012f ); }''' + t[j:]
rep('var at = Wd( v3( x, y, FF ) ); g.WorldPosition = at * U; g.WorldRotation = Rotation.FromYaw( yaw ); g.WorldScale = 1; g.Tags.Add( "addon_place" ); g.Tags.Add( kind );', 'var at = Wd( v3( x, y, kind == "board" ? FF + 2.25f : FF ) ); g.WorldPosition = at * U; g.WorldRotation = Rotation.FromYaw( yaw ); g.WorldScale = 1; g.Tags.Add( "addon_place" ); g.Tags.Add( kind ); g.Tags.Add( id );')
rep('foreach ( var (x, y) in new[] { (4.6f, 2.5f), (4.6f, 6.62f), (11f, 2.5f), (11f, 6.62f) } ) Kt( "arcade_column", x, y, FF );', 'foreach ( var (x, y) in new[] { (4.6f, 2.5f), (4.6f, 6.76f), (9.42f, 8.92f), (16.73f, 8.92f) } ) Kt( "arcade_column", x, y, FF );')
rep("// Its 33 cabinet and 5 wide places stand as empty objects", "// Its 32 places, one for each machine of ArcadeWorks (arcade_plan.py), stand as empty objects")
p.write_bytes((b"\xef\xbb\xbf" if raw[:3] == b"\xef\xbb\xbf" else b"") + t.replace("\n", nl).encode("utf-8")); print("changed")
