"""Farmhouse stair 25 cm wider (X2 in docs/ISSUES.md). Runs once."""
from edit_repairs_a import *

t = rd("rural.cs"); i = t.index("const float WS = 1.4f; var well = (5.85f, WS,"); j = t.index("// Porch across the front and round the north side"); b = t[i:j]
b, n = re.subn(r"(?<![\d.])5\.(8\d?|9\d?)f", lambda m: f"{float('5.' + m.group(1)) - .25:.2f}".rstrip("0") + "f", b); b, k = re.subn(r"Xp, 1\.05f, F2", "Xp, 1.3f, F2", b)
assert b.count("for ( float x = 6f; x < 6.88f;") == 1; b = b.replace("for ( float x = 6f; x < 6.88f;", "for ( float x = 5.75f; x < 6.88f;"); wr("rural.cs", t[:i] + b + t[j:]); print(n, k)
