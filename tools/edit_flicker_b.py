"""One-time edit, 30 Dec: split_planes.cs also parts faces that lie 1.3 to 2.1 mm apart; they end at least 5 mm apart. Original in backups/20261230_fixlist."""
import shutil
from pathlib import Path

T = Path(__file__).resolve().parent; B = T.parent / "backups" / "20261230_fixlist"; f = T / "split_planes.cs"
E = [
    ("moved 4 mm out along its normal. Safe to repeat", "moved 4 mm out along its normal; faces 1.3 to 2.1 mm apart end 5 mm apart (30 Dec). Safe to repeat"),
    ("var touch = new Dictionary<int, List<int>>();", "var touch = new Dictionary<int, List<int>>(); var ahead = new Dictionary<(int, int), float>();   // ahead[(a, b)]: how far b lies in front of a, inches"),
    ("if ( MathF.Abs( A.d - B.d ) > .05f || Vector3.Dot( A.n, B.n ) < .9998f ||", "float front = Vector3.Dot( A.n, B.p[0] - A.p[0] ); if ( MathF.Abs( front ) > .083f || Vector3.Dot( A.n, B.n ) < .9998f ||"),
    ("pairs++; area2 += area / U / U;", "pairs++; area2 += area / U / U; ahead[(a, b)] = front; ahead[(b, a)] = -front;"),
    (".Select( j => off[j] + OUT ).DefaultIfEmpty( 0 ).Max();", ".Select( j => off[j] + Step( ahead[(i, j)] ) ).DefaultIfEmpty( 0 ).Max();"),
    ("	void Pair( int a, int b )\n", "	float Step( float front ) => MathF.Abs( front ) <= .05f ? OUT : MathF.Max( OUT, front + .2f );   // nearly one plane: as always; otherwise to 5 mm in front of the other face\n	void Pair( int a, int b )\n"),
]
raw = f.read_bytes(); s = raw.decode("utf-8-sig"); nl = "\r\n" if "\r\n" in s else "\n"; s = s.replace("\r\n", "\n")
for a, b in E:
    assert s.count(a) == 1, (s.count(a), a); s = s.replace(a, b)
if not (B / f.name).exists(): shutil.copyfile(f, B / f.name)
f.write_bytes((b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + s.replace("\n", nl).encode("utf-8")); print("split_planes.cs ok")
