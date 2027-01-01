"""One-off record (29 Dec 2026): every sign sheet is named after its content. Before, signs_3 meant other words after each bake, so a game that still
had one file from an older version (an earlier upload, the local project) showed scrambled signs. bake.py also waits until compiled files are newer."""
import shutil
from pathlib import Path

T = Path(__file__).resolve().parent; B = T.parent / "backups"


def edit(name, pairs):
    p = T / name; t = p.read_text("utf-8")
    for a, b in pairs:
        assert t.count(a) >= 1, (name, a[:90])
        t = t.replace(a, b)
    shutil.copyfile(p, B / (p.stem + "_before_sign_names" + p.suffix)); p.write_text(t, "utf-8"); print(name, "done")


edit("bake_text.cs", [
    ("// Rewriting an identical file would make", """// A sheet's name comes from its content: words, colours and places. So no two versions of the map ever share a name with different words on it.
string Tag( int i ) { ulong h = 14695981039346656037UL; foreach ( var (k, t) in tiles.Where( q => q.Value.sheet == i ).OrderBy( q => q.Value.y ).ThenBy( q => q.Value.x ) ) foreach ( char c in $"{k.Item1}|{k.Item2}|{k.Item3}|{k.Item4}|{k.Item5}|{k.Item6}|{t.x}|{t.y}|{t.w}|{t.h};" ) h = (h ^ c) * 1099511628211UL; return $"{h:x16}"; }
var tags = Enumerable.Range( 0, sheet + 1 ).Select( Tag ).ToArray();
// Rewriting an identical file would make"""),
    ('$"signs_{i}_color.png"', '$"signs_{tags[i]}_color.png"'),
    ('$"signs_{i}_trans.png"', '$"signs_{tags[i]}_trans.png"'),
    ('$"signs_{i}.vmat"', '$"signs_{tags[i]}.vmat"'),
    ('ironvale_signs/signs_" + i + "_color', 'ironvale_signs/signs_" + tags[i] + "_color'),
    ('ironvale_signs/signs_" + i + "_trans', 'ironvale_signs/signs_" + tags[i] + "_trans'),
    ('$"materials/ironvale_signs/signs_{i}.vmat"', '$"materials/ironvale_signs/signs_{tags[i]}.vmat"'),
    ("Mix( g.Key.sheet );", "foreach ( char c in tags[g.Key.sheet] ) hash = (hash ^ c) * 1099511628211UL;"),
    ("return new { texts = texts.Length,", 'System.IO.File.WriteAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/bake/sheets.txt" ), tags );\nreturn new { texts = texts.Length,'),
])
edit("bake.py", [
    ("    waiting = [m for m in models if not (PROJECT / \"Assets\" / (m + \"_c\")).exists()]\n", """    def old(m):
        src, out = PROJECT / "Assets" / m, PROJECT / "Assets" / (m + "_c")
        return not out.exists() or src.exists() and out.stat().st_mtime < src.stat().st_mtime
    waiting = [m for m in models if old(m)]
"""),
    ("deadline = time.time() + 1500\n", """models |= {f"materials/ironvale_signs/signs_{t}.vmat" for t in (WORK / "sheets.txt").read_text("utf-8-sig").split()}   # a sign without its sheet would be blank
deadline = time.time() + 1500
"""),
])
