"""One-time edit, 30 Dec: ways that cross lie 11 mm apart instead of 4 to 7, so that the faded edge (6 mm over its own way) clears the crossing way as well."""
from pathlib import Path

T = Path(__file__).resolve().parent
E = {
    "rural.cs": [("Way( 4.2f, .024f,", "Way( 4.2f, .031f,"), ("Way( 3.6f, .028f,", "Way( 3.6f, .036f,"), ("Way( 2.3f, .032f,", "Way( 2.3f, .031f,"), ("Way( 6.2f, .036f,", "Way( 6.2f, .031f,"),
                 ("Way( 1.7f, .04f,", "Way( 1.7f, .048f,"), ("Way( 1.7f, .044f,", "Way( 1.7f, .031f,"), ("Way( 1.7f, .05f,", "Way( 1.7f, .031f,")],
    "village.cs": [("Way( 1.9f, .024f,", "Way( 1.9f, .031f,"), ("Way( 5.2f, .024f,", "Way( 5.2f, .031f,"), ("Way( 2.2f, .028f,", "Way( 2.2f, .042f,"), ("Way( 2.2f, .024f,", "Way( 2.2f, .031f,"), ("Way( 1.5f, .03f,", "Way( 1.5f, .042f,")],
    "camp.cs": [("Lane( 1.85f, .045f,", "Lane( 1.85f, .059f,"), ("Lane( 2.3f, .052f,", "Lane( 2.3f, .07f,"), ("5.3f, 4.3f, .032f );", "5.3f, 4.3f, .037f );"), ("7.4f, 4, .032f );", "7.4f, 4, .037f );"), ("Lane( 1.7f, .038f,", "Lane( 1.7f, .048f,")],
}
out = {}
for n, pairs in E.items():
    s = (T / n).read_bytes().decode("utf-8")
    for a, b in pairs:
        assert s.count(a) == 1, (n, s.count(a), a); s = s.replace(a, b)
    out[n] = s
for n, s in out.items(): (T / n).write_bytes(s.encode("utf-8"))
print("ok")
