"""Far windows: the lit windows of the city as seen from where the far shells stand. Last step of far_all.py; by itself (play scene and master open, SB_FIRST=1):
    python far_windows.py                 all steps: list  make  install
    python far_windows.py list            reads the windows in the MASTER (it alone has editable meshes) into .build/opt/far/windows.json; changes nothing there
    python far_windows.py make            Blender: sheets of glowing panes and light pools per cell and time group -> .build/opt/far/win
    python far_windows.py install         models to Assets, compile, far_windows.cs puts them into the PLAY scene and joins them to the day and night script, save, compile
    python far_windows.py try             files only, no editor: near  glow  and Blender with the windows.json and lamps.json that are there, into .build/opt/far/win_try; for the numbers
    python far_windows.py off             takes them out of the play scene again
Safe to repeat: far_windows.cs first removes what it added before. Needs the finished shells (far_all.py scene). Which rules decide what is glass, office or home is
taken from living.cs itself, so both always agree; what a lit window looks like and when, from the lamps and window panes of the play scene file (near.json); if living.cs changes too much, "list" stops with a message."""
import json, math, os, re, shutil, subprocess, sys, time
os.environ.setdefault("SB_FIRST", "1")
from pathlib import Path
from opt_read import read, R, O
from sb import call
T, A, F = R / "tools", R / "ironvale_county" / "Assets", O / "far"; W = F / "win"; W.mkdir(exist_ok=True)


def cs(path, text=None):
    if text is not None: path = O / path; path.write_text(text, "utf-8")
    code, out, err = call("run_csharp", {"path": str(path)}, timeout=280)
    if code: raise SystemExit(f"{Path(path).name} failed: {(err or out)[:1500]}")
    return json.loads(out) if out[:1] in "{[" else out


def cut(t, a, b, more=0):
    """The part of living.cs from the line that holds a up to the line that holds b."""
    if t.count(a) != 1: raise SystemExit(f"living.cs has changed, not found once: {a}")
    i = t.rindex("\n", 0, t.index(a)) + 1; j = t.rindex("\n", 0, t.index(b, i)) + 1; return t[i:j]


def listing(again=False):
    L = (T / "living.cs").read_text("utf-8-sig").replace("\r\n", "\n"); rules = cut(L, "string Region( string r ) => r switch", "float Cell( string kind )") + cut(L, "string Place( GameObject g )", "var circuits =")
    out = cs("_far_windows_list.cs", """const float U = 39.37008f; var clock = System.Diagnostics.Stopwatch.StartNew(); Vector3 V3( float x, float y, float z ) => new( x, y, z );
var ses = Editor.SceneEditorSession.All.FirstOrDefault( s => s.Scene?.Source?.ResourcePath == "scenes/ironvale_county.scene" ); if ( ses is null || Game.IsPlaying ) return "master is not open"; var scene = ses.Scene; using var scope = scene.Push(); bool unsaved = ses.HasUnsavedChanges;
""" + rules + """
var rows = new List<(float[] c, float[] n, float wide, float up, string kind, string region, string root, bool paint, bool closed)>(); var glass = new HashSet<(int, int, int)>(); var seen = new HashSet<(int, int, int, int)>(); var painted = new HashSet<(int, int, int)>(); (int, int, int) Metre( Vector3 v ) => ((int)MathF.Round( v.x ), (int)MathF.Round( v.y ), (int)MathF.Round( v.z )); bool Painted( MeshComponent m ) => m.GameObject.Name is "room" or "void"; int big = 0;
foreach ( var mc in scene.GetAllComponents<MeshComponent>().OrderBy( m => Painted( m ) ? 0 : 1 ).ToArray() )
{
	if ( mc.Mesh is null ) continue; var name = mc.GameObject.Root.Name; var region = Region( name ); if ( region is "below" or "mine" or "rural" || name is "Elevators" or "Aether" or "Living Map" ) continue; cancellationToken.ThrowIfCancellationRequested();
	bool paint = Painted( mc ); var pl = Place( mc.GameObject ); if ( !paint && Any( pl, "Door", "door" ) ) continue;
	foreach ( var f in mc.Mesh.FaceHandles )
	{
		var m = mc.Mesh.GetFaceMaterial( f )?.ResourcePath ?? ""; if ( !paint && !m.Contains( "glass" ) ) continue;
		var w = mc.Mesh.GetFaceVertexPositions( f, mc.WorldTransform ).Select( v => v / U ).ToArray(); if ( w.Length != 4 ) continue; mc.Mesh.ComputeFaceNormal( f, out var n0 ); var n = (mc.WorldRotation * n0).Normal; if ( MathF.Abs( n.z ) > .1f ) continue;
		var c = (w[0] + w[1] + w[2] + w[3]) / 4; var right = Vector3.Cross( Vector3.Up, n ).Normal; float wide = w.Max( v => Vector3.Dot( v - c, right ) ) - w.Min( v => Vector3.Dot( v - c, right ) ), up = w.Max( v => v.z ) - w.Min( v => v.z ); if ( up < .5f || wide < .35f ) continue;
		if ( !paint ) glass.Add( Metre( c ) ); if ( paint ) { var q = Metre( c ); for ( int i = 0; i < 27; i++ ) painted.Add( (q.Item1 + i % 3 - 1, q.Item2 + i / 3 % 3 - 1, q.Item3 + i / 9 - 1) ); } else if ( painted.Contains( Metre( c ) ) ) continue;
		if ( !seen.Add( ((int)MathF.Round( c.x * 4 ), (int)MathF.Round( c.y * 4 ), (int)MathF.Round( c.z * 4 ), (int)MathF.Round( n.x * 3 ) * 10 + (int)MathF.Round( n.y * 3 )) ) ) continue; if ( up * wide > 9 ) big++;
		bool closed = paint; if ( !paint ) { var hit = scene.Trace.Ray( (c - n * .07f) * U, (c - n * 1.3f) * U ).Run(); closed = hit.Hit && !hit.StartedSolid && (hit.HitPosition / U - c).Length >= .06f; }	// the same test as in living.cs: a wall close behind the glass
		rows.Add( (new[] { c.x, c.y, c.z }, new[] { n.x, n.y }, wide, up, KindOf( name, pl, null, c ), region, name, paint, closed) );
	}
}
System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/opt/far/windows.json" ), Json.Serialize( rows.Select( r => { bool glazed = !r.paint; for ( int i = 0; i < 27 && !glazed; i++ ) { var q = Metre( new Vector3( r.c[0], r.c[1], r.c[2] ) ); glazed = glass.Contains( (q.Item1 + i % 3 - 1, q.Item2 + i / 3 % 3 - 1, q.Item3 + i / 9 - 1) ); } return new { r.c, r.n, r.wide, r.up, r.kind, r.region, r.root, r.paint, r.closed, glazed }; } ) ) );
return new { windows = rows.Count, closedBehind = rows.Count( r => r.closed ), painted = rows.Count( r => r.paint ), largeFronts = big, unsavedBefore = unsaved, unsavedNow = ses.HasUnsavedChanges, seconds = clock.Elapsed.TotalSeconds };""")
    if out == "master is not open":
        if again: raise SystemExit("the master scene does not open")
        show("scenes/ironvale_county.scene"); return listing(True)
    print("list", out, flush=True); import collections; w = json.loads((F / "windows.json").read_text("utf-8-sig")); print(collections.Counter((q["region"], q["kind"]) for q in w)); return out


def lamps():
    """Street and yard lamps of the PLAY scene, from the day and night script, with the ground below them."""
    out = cs("_far_windows_lamps.cs", """const float U = 39.37008f; var ses = Editor.SceneEditorSession.All.First( s => s.Scene?.Source?.ResourcePath == "scenes/ironvale_play.scene" ); var scene = ses.Scene; using var scope = scene.Push();
var ty = TypeLibrary.GetType( "IronvaleDayNight" ).TargetType; var c = scene.GetAllObjects( false ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType() == ty ); object P( string n ) => ty.GetProperty( n ).GetValue( c );
var kinds = ((Array)TypeLibrary.GetType( "IronvaleData" ).TargetType.GetField( "Kinds" ).GetValue( null )).Cast<object>().Select( k => (string)k.GetType().GetField( "Name" ).GetValue( k ) ).ToArray(); var kind = (List<int>)P( "CircuitKind" ); var lights = (List<PointLight>)P( "Lights" ); var of = (List<int>)P( "LightCircuit" ); var rows = new List<object>();
for ( int i = 0; i < lights.Count; i++ ) { var k = kinds[kind[of[i]]]; if ( k is not ("street" or "works") || !lights[i].IsValid() ) continue; var p = lights[i].WorldPosition; var hit = scene.Trace.Ray( p + Vector3.Down * 30, p + Vector3.Down * 1200 ).Run(); if ( !hit.Hit ) continue; float h = (p.z - hit.HitPosition.z) / U; if ( h < 2 ) continue; float r = Math.Clamp( h * 3.2f, 10, 20 ), foot = hit.HitPosition.z / U;
	var grid = Enumerable.Range( 0, 7 ).Select( j => Enumerable.Range( 0, 7 ).Select( a => { var q = new Vector3( p.x + (a / 3f - 1) * r * U, p.y + (j / 3f - 1) * r * U, hit.HitPosition.z + 2 * U ); var t = scene.Trace.Ray( q, q + Vector3.Down * 4 * U ).Run(); return t.Hit && !t.StartedSolid ? Math.Clamp( t.HitPosition.z / U, foot - 2, foot + 1.2f ) : foot; } ).ToArray() ).ToArray();	// the ground around it: up to 2 m lower or higher, else level
	rows.Add( new { x = p.x / U, y = p.y / U, ground = foot, r, kind = k, grid } ); }
System.IO.File.WriteAllText( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/opt/far/lamps.json" ), Json.Serialize( rows ) ); return new { lamps = rows.Count };"""); print("lamps", out, flush=True)


def near():
    """What the windows show close by, from the file of the PLAY scene: every pane of living_panes (place, look, circuit), every lamp (place, colour, reach, circuit), hours of the circuits."""
    f3 = lambda s: [float(x) for x in s.split(",")]; cross = lambda a, b: [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]]
    def turn(q, v): t = cross(q[:3], v); t = cross(q[:3], [t[i] + q[3] * v[i] for i in range(3)]); return [v[i] + 2 * t[i] for i in range(3)]
    def times(a, b): x, y, z, w = a; X, Y, Z, V = b; return [w * X + x * V + y * Z - z * Y, w * Y - x * Z + y * V + z * X, w * Z + x * Y - y * X + z * V, w * V - x * X - y * Y - z * Z]
    place, parts, day, u = {}, {}, [], 39.37008; model = {}
    def walk(g, p, q, s, root):
        l = f3(g.get("Position", "0,0,0")); k = f3(g.get("Scale", "1,1,1")); o = turn(q, [l[i] * s[i] for i in range(3)]); p = [p[i] + o[i] for i in range(3)]; q = times(q, f3(g.get("Rotation", "0,0,0,1"))); s = [s[i] * k[i] for i in range(3)]; place[g["__guid"]] = (p, root)
        for c in g.get("Components") or []:
            parts[c["__guid"]] = c
            if c["__type"] == "IronvaleDayNight": day.append(c)
            if c["__type"].endswith("ModelRenderer") and "Model" in c: model[g["__guid"]] = c["Model"]["Path"] if isinstance(c["Model"], dict) else c["Model"]
        for c in g.get("Children") or []: walk(c, p, q, s, root)
    for g in json.loads((A / "scenes" / "ironvale_play.scene").read_text("utf-8-sig"))["GameObjects"]: walk(g, [0, 0, 0], [0, 0, 0, 1], [1, 1, 1], g["Name"])
    if len(day) != 1: raise SystemExit("the play scene has no day and night script: living.cs and bake.py first")
    d = day[0]; panes, lights = [], []; num = lambda s, n: [[float(x) for x in q] for q in re.findall(r"\[ " + ", ".join([r"(-?[\d.e+-]+)"] * n) + r" \]", s)]
    for c in range(len(d["CircuitKind"])):
        for i in range(d["PaneFirst"][c], d["PaneFirst"][c + 1]):
            go = d["Panes"][i]["go"]; o, root = place[go]
            if root == "Far Windows": continue
            t = (A / model[go]).read_text("utf-8"); a, b, e = (t.index(x) for x in ("position_3d", "normal_3d", "texcoord_2d")); v, n, w = num(t[a:t.index("face_vertices_stream_data")], 3), num(t[b:e], 3), num(t[e:t.index("face_groups")], 2)
            for j in range(0, len(v), 4):
                q = v[j:j + 4]; mean = lambda l, k: sum(x[k] for x in l) / 4; panes.append(dict(c=[round((mean(q, k) + o[k]) / u, 3) for k in range(3)], n=n[j][:2], look=int(mean(w[j:j + 4], 0) > .5) + 2 * int(mean(w[j:j + 4], 1) > .5), circuit=c))
    for l, c in zip(d["Lights"], d["LightCircuit"]):
        k = parts[l["component_id"]]; lights.append(dict(p=[round(x / u, 3) for x in place[l["go"]][0]], colour=f3(k["LightColor"])[:3], r=k["Radius"] / u, circuit=c))
    (F / "near.json").write_text(json.dumps(dict(panes=panes, lights=lights, kind=d["CircuitKind"], seed=d["CircuitSeed"]))); print("near: panes", len(panes), "lamps", len(lights), flush=True)


def png(n, m, rows):
    import struct, zlib
    ck = lambda k, d: struct.pack(">I", len(d)) + k + d + struct.pack(">I", zlib.crc32(k + d)); return b"\x89PNG\r\n\x1a\n" + ck(b"IHDR", struct.pack(">IIBBBBB", n, m, 8, 2, 0, 0, 0)) + ck(b"IDAT", zlib.compress(rows, 9)) + ck(b"IEND", b"")


def unpng(path):
    """8 bit RGB or RGBA picture: width, height, channels, lines."""
    import struct, zlib
    b = path.read_bytes(); i = 8; d = b""
    while i < len(b):
        n, = struct.unpack(">I", b[i:i + 4]); k = b[i + 4:i + 8]
        if k == b"IHDR": w, h, bits, ct = struct.unpack(">IIBB", b[i + 8:i + 18])
        if k == b"IDAT": d += b[i + 8:i + 8 + n]
        i += 12 + n
    c = {2: 3, 6: 4}[ct]; s = w * c; r = zlib.decompress(d); prev = bytearray(s); out = []
    for y in range(h):
        f = r[y * (s + 1)]; l = bytearray(r[y * (s + 1) + 1:(y + 1) * (s + 1)])
        for x in range(s):
            a = l[x - c] if x >= c else 0; u = prev[x]; q = prev[x - c] if x >= c else 0
            if f == 4: e = a + u - q; A_, B_, C_ = abs(e - a), abs(e - u), abs(e - q); q = a if A_ <= B_ and A_ <= C_ else u if B_ <= C_ else q
            l[x] = (l[x] + (0, a, u, (a + u) // 2, q)[f]) & 255
        out.append(l); prev = l
    return w, h, c, out


# real rooms: colour (linear) of the whole window as seen in the game through glass and bars; see room() in far_windows_make.py
ROOMS = [(g * r, g, g * b) for r, b, levels in ((1.04, .71, (.05, .16)), (.955, .80, (.03, .07, .16, .36)), (.86, .96, (.07, .26))) for g in levels]
GLASS = (.37, .43, .41)   # what glass and window bars leave of a near pane, measured in docs/shots/tg_n1.png against tg_n2.png


def write(new, mat):
    d = A / "materials" / "ironvale_far"; d.mkdir(exist_ok=True)
    for k, v in new.items():
        if not (d / k).exists() or (d / k).read_bytes() != v: (d / k).write_bytes(v); (d / mat).touch()   # a new picture alone would not compile the material again


def glow(put=True):
    """Material of the far panes: 4 x 4 fields. 0-3 the near looks unchanged, 4-7 the same behind glass and bars, 8-15 real rooms: brighter under the ceiling, darker below, a piece of furniture."""
    import zlib
    n = 256; w, h, c, src = unpng(A / "materials" / "ironvale_living" / "window_glow_color.png"); assert (w, h) == (512, 512); lin = [(i / 255) ** 2.2 for i in range(256)]; enc = lambda v: int(255 * min(1, max(0, v)) ** (1 / 2.2) + .5); dim = [[enc(lin[i] * g) for i in range(256)] for g in GLASS]
    def shape(i, x, y):
        u, v = x / n, y / n; u = 1 - u if i & 1 else u; f = .55 + 1.25 * max(0, 1 - v / .42) ** 1.5 + .25 * (1 - v); f *= 1 - .30 * abs(u - .4) - (.22 if u > .72 else 0) * min(1, max(0, (v - .15) * 6)); return f * (.45 if v > .74 and .08 < u < .44 else 1)
    S = [[[shape(i, x, y) for x in range(n)] for y in range(n)] for i in (0, 1)]; mean = [sum(map(sum, s)) / n / n for s in S]; rows = bytearray()
    for y in range(4 * n):
        rows += b"\0"; r, yy = y // n, y % n
        for q in range(4):
            i = r * 4 + q
            if i < 8:
                l = src[(i % 4 // 2) * n + yy]; o = (i % 2) * n; k = bytes(l[(o + x) * c + z] for x in range(n) for z in range(3)); rows += k if i < 4 else bytes(dim[j % 3][v] for j, v in enumerate(k))
            else: col = ROOMS[i - 8]; line = S[i & 1][yy]; m = mean[i & 1] * .92; rows += bytes(enc(col[z] * line[x] / m) for x in range(n) for z in range(3))
    (F / "glow_cells.json").write_text(json.dumps([None] * 8 + [list(q) for q in ROOMS])); pic = f"glow_{zlib.crc32(bytes(rows)):08x}_color.png"; mat = (A / "materials" / "ironvale_living" / "window_glow.vmat").read_text("utf-8").replace("ironvale_living/window_glow_color.png", "ironvale_far/" + pic).replace("tools/living_textures.py", "tools/far_windows.py"); assert pic in mat
    data = png(4 * n, 4 * n, bytes(rows)); (F / "glow.png").write_bytes(data)
    if put: write({pic: data, "glow.vmat": mat.encode()}, "glow.vmat")


def make(trial=False):
    near(); glow(not trial)
    if not trial:
        c = {k: v for k, v in json.loads((F / "cells.json").read_text()).items() if "ids" in v}; d = read("m", [A / f"models/ironvale/far/cell_{k}.vmdl_c" for k in c], "win")
        (F / "shell_box.json").write_text(json.dumps({k: dict(mins=q["mins"], maxs=q["maxs"], switch=q["switch"][1]) for k, q in zip(c, d)}))
    r = subprocess.run([sys.executable, "blender_run.py", "far_windows_make.py"] + (["try"] if trial else []) + (["early"] if "early" in sys.argv else []), cwd=T, capture_output=True, text=True, encoding="utf-8", errors="replace"); print(r.stdout, r.stderr[-800:])
    if r.returncode: raise SystemExit("far_windows_make.py failed")


def pool():
    """The material of the light pools, added to the ground without lighting: the fall-off of a real lamp above flat ground, (1 + (d / height)^2)^-1.5, faded to nothing at the rim. Colour as the
    ground under the street lamps in docs/shots/tg_night_avenue.png."""
    import zlib
    n = 256; rows = b""
    for y in range(n):
        rows += b"\0"
        for x in range(n):
            d = min(1, (((x + .5) / n * 2 - 1) ** 2 + ((y + .5) / n * 2 - 1) ** 2) ** .5); f = (1 + (3.2 * d) ** 2) ** -1.5 * (1 - d * d) ** 2; rows += bytes(int(255 * min(1, c * f) ** (1 / 2.2) + .5) for c in POOL)
    pic = f"pool_{zlib.crc32(rows):08x}_color.png"
    write({pic: png(n, n, rows), "pool.vmat": b"""// Generated by tools/far_windows.py
Layer0
{
	shader "shaders/complex.shader"
	F_TRANSLUCENT 1
	F_ADDITIVE_BLEND 1
	F_UNLIT 1
	TextureColor "materials/ironvale_far/pool_soft_color.png"
	TextureTranslucency "materials/ironvale_living/white.png"
	TextureNormal "materials/default/default_normal.tga"
	TextureRoughness "[1.000000 1.000000 1.000000 0.000000]"
	g_flMetalness "0.000"
}
""".replace(b"pool_soft_color.png", pic.encode())}, "pool.vmat")   # the picture is named after its content: the editor went on showing the old one under the same name


POOL = (.125, .102, .076)


def show(path):
    """Brings a scene to the front; open ones stay open."""
    for _ in range(90):
        code, o, e = call("call_tool", {"name": "open_scene", "arguments": {"path": path}})
        if not code: return
        time.sleep(2)
    raise SystemExit(e or o)


def save():
    print("saved", cs(T / "save_play.cs"), flush=True)
    for _ in range(80):
        if cs(T / "compile_play.cs") == "compiled": print("play scene compiled", flush=True); return
        time.sleep(3)
    raise SystemExit("the play scene does not compile: run compile_play.cs again")


def install():
    from far_all import compile_   # waits in the gaps of the editor's own content build, with progress
    pool(); d = A / "models" / "ironvale" / "far_windows"; d.mkdir(exist_ok=True); names = [o["name"] for o in json.loads((W / "list.json").read_text())]; n = 0
    for k in names:
        a, b = W / f"{k}.vmdl", d / f"{k}.vmdl"
        if not b.exists() or b.read_bytes() != a.read_bytes(): shutil.copyfile(a, b); n += 1
    print("models", len(names), "new or changed", n, flush=True); compile_(["materials/ironvale_far/pool.vmat", "materials/ironvale_far/glow.vmat"] + [f"models/ironvale/far_windows/{k}.vmdl" for k in names], "far windows")
    wrong = [k for k, q in zip(names, read("m", [str(d / f"{k}.vmdl_c") for k in names], "fw")) if q.get("lods") != 2 or any(m["lod"] & 1 for m in q["meshes"])]
    if wrong: raise SystemExit(f"{len(wrong)} models would show close by: {wrong[:5]}")
    (W / "mode.txt").write_text("on"); show("scenes/ironvale_play.scene"); print(cs(T / "far_windows.cs"), flush=True)
    if "nosave" not in sys.argv: save()


if __name__ == "__main__":
    what = [a for a in sys.argv[1:] if a not in ("nosave", "early")] or ["list", "make", "install"]   # nosave: only to look at, the play scene is not written
    if "try" in what: make(True); sys.exit()   # early: see far_windows_make.py
    if "off" in what: (W / "mode.txt").write_text("off"); show("scenes/ironvale_play.scene"); print(cs(T / "far_windows.cs")); save(); sys.exit()
    if "list" in what: listing()
    if "make" in what: show("scenes/ironvale_play.scene"); lamps(); make()
    if "install" in what: install()
