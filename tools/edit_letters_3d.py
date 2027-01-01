"""One-off record (29 Dec 2026): raised letters for signs on buildings (user: "if it should have a 3d sign then lets do it", not on other models)."""
from pathlib import Path

T = Path(__file__).resolve().parent


def edit(name, pairs):
    p = T / name; t = p.read_text("utf-8")
    for a, b in pairs:
        assert t.count(a) == 1, (name, t.count(a), a[:90])
        t = t.replace(a, b)
    p.write_text(t, "utf-8"); print(name, "done")


edit("letters_export.cs", [
    ("var rows = new List<object>();\n", """var rows = new List<object>(); int raised = 0; var list = new List<string>();
// Raised letters: names and signs fixed to a building's own wall, letters of 12 cm and up. Flat: street signs, road and floor paint, small print, menus,
// notices, plot boards, anything on a prop or kit model, and everything on doors.
var paper = new System.Text.RegularExpressions.Regex( @"\\b(LOT|PLOT|LEASE|TO LET|FOR SALE|SPEED|LIMIT|MPH|PARKING|NO |KEEP|DANGER|WARNING|CAUTION|EXIT|STAIRS?|LEVEL|FLOOR|ROOM|BAY|GATE|MENU|OPEN|CLOSED|PRIVATE|STAFF|AHEAD|SLOW|STOP|YIELD|ONE WAY|DELIVERIES|FIRE LANE)\\b|\\d\\.\\d\\d|\\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase );
bool Raised( TextRenderer t, float letter )
{
	if ( letter < 4.7f || paper.IsMatch( t.Text ) || t.GameObject.Root.Name is "Road Network" or "Tunnels" ) return false; var front = t.WorldRotation.Backward; if ( MathF.Abs( front.z ) > .3f ) return false;
	var hit = s.Trace.Ray( t.WorldPosition + front * 2, t.WorldPosition - front * 9 ).IgnoreGameObjectHierarchy( t.GameObject ).Run(); return hit.Hit && hit.GameObject is not null && hit.GameObject.Components.Get<MeshComponent>( FindMode.EverythingInSelf ) is not null;
}
"""),
    ("	rows.Add( new { id,", """	bool up = door == Guid.Empty && Raised( t, .72f * t.FontSize * t.Scale * t.WorldScale.x ); if ( up ) { raised++; list.Add( $"{t.GameObject.Root.Name} | {t.Text} | {.72f * t.FontSize * t.Scale * t.WorldScale.x * .0254f:0.00} m | {p / 39.37f:0.0}" ); }
	rows.Add( new { raised = up, letter = .72f * t.FontSize * t.Scale * t.WorldScale.x, id,"""),
    ("return new { texts = texts.Length,", 'System.IO.File.WriteAllLines( System.IO.Path.Combine( dir, "raised.txt" ), list.OrderBy( q => q ) );\nreturn new { raised, texts = texts.Length,'),
])
edit("letters_mesh.py", [
    ("    return p[sorted(keep)]\n", "    return p[sorted(keep)]\n\n\ndef edges(T):\n    \"\"\"Outline of a triangulated shape: the edges that belong to one triangle only, in the triangle's own sense.\"\"\"\n    e = {(t[i], t[(i + 1) % 3]) for t in T for i in range(3)}; return [(a, b) for a, b in e if (b, a) not in e]\n"),
    ("        for t in T: F.append(", """        if r.get("raised"):   # letters stand off the wall by an eighth of their height, 2 to 9 cm, and reach a little into it
            d = max(.8, min(3.5, r["letter"] * .125)); back = w - n * .6; w = w + n * d; mid = pts.mean(0)
            for i, j in sorted(edges(T)):
                s = np.cross(back[j] - w[i], w[j] - back[i]); l = np.linalg.norm(s)
                if l < 1e-6: continue
                k = len(V); V += [num(w[i]), num(back[i]), num(back[j]), num(w[j])]; N += [num(s / l)] * 4; F += [f"{{ group_index = 0 vertices = [ {k}, {k + 1}, {k + 2} ] }}", f"{{ group_index = 0 vertices = [ {k}, {k + 2}, {k + 3} ] }}"]
        for t in T: F.append("""),
    ('for c in v) + " ]"\nfor (root', 'for c in v) + " ]"\nfor (root'),
])
