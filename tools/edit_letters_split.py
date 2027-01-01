"""One-off record (29 Dec 2026): letter models of about 2,400 triangles and more could kill the engine's model compiler, and the editor with it.
Groups are split at 1,600 triangles, and test_letters.py must pass before the models go into Assets (letters_mesh.py writes to .build/letters/out)."""
from pathlib import Path

T = Path(__file__).resolve().parent; p = T / "letters_mesh.py"; t = p.read_text("utf-8")


def swap(a, b):
    global t
    assert t.count(a) == 1, (t.count(a), a[:90])
    t = t.replace(a, b)


swap("for (root, door, cell, color), part in groups.items():\n", """def pieces(part, most=1600):
    \"\"\"Signs of one group in heaps of at most 1,600 triangles; a single longer sign is cut later.\"\"\"
    heap, n = [], 0
    for r in part:
        k = len(shape(r["id"])[1]) * (3 if r.get("raised") else 1)
        if heap and n + k > most: yield heap; heap, n = [], 0
        heap.append(r); n += k
    if heap: yield heap


todo = [(k, h) for k, part in groups.items() for h in pieces(part)]
while todo:
    (root, door, cell, color), part = todo.pop(0); cut = 0
""")
swap('    if not F: print("no letters:", root, part[0]["id"]); continue\n', """    if not F: print("no letters:", root, part[0]["id"]); continue
    whole = (V, N, F, UV)
    for at in range(0, len(F), 1600):   # a sign that is still too long is cut into several models at the same place
        F = whole[2][at:at + 1600]; ids = [list(map(int, f[f.index("[") + 1:f.index("]")].split(","))) for f in F]; V = [whole[0][i] for q in ids for i in q]; N = [whole[1][i] for q in ids for i in q]; UV = [whole[3][i] for q in ids for i in q]
        F = [f"{{ group_index = 0 vertices = [ {3 * i}, {3 * i + 1}, {3 * i + 2} ] }}" for i in range(len(ids))]
""")
a = t.index("    tris += len(F); m = vmat"); b = t.index("(ROOT / \".build\" / \"bake\").mkdir")
body = t[a:b]; out, raw = [], False   # one step deeper, except inside the model text
for line in body.split("\n"):
    out.append(line if raw or not line else "    " + line)
    if line.count("'''") % 2: raw = not raw
t = t[:a] + "\n".join(out) + t[b:]
swap('MOD = Path(sys.argv[1]) if len(sys.argv) > 1 else MOD   # another folder for a test outside the project', 'MOD = Path(sys.argv[1]) if len(sys.argv) > 1 else SRC / "out"   # never straight into Assets: test_letters.py first')
p.write_text(t, "utf-8"); print("done")
