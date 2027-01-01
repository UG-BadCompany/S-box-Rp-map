"""One-off record (29 Dec 2026): seat correction lives in seat_props.cs only; KitPut never takes an engine model of the same name; grain runs along
the marina's round posts; no palm in front of the plaza fountain."""
from pathlib import Path

T = Path(__file__).resolve().parent


def edit(name, pairs):
    p = T / name; t = p.read_text("utf-8")
    for a, b in pairs:
        assert t.count(a) == 1, (name, t.count(a), a[:80])
        t = t.replace(a, b)
    p.write_text(t, "utf-8"); print(name, "done")


lib = (T / "lib.cs").read_text("utf-8")
i = lib.index('	var m = modelCache[id]; if ( rot is null && (id.EndsWith( "upholstered_armchair" )'); j = lib.index("	var go = new GameObject( false, id );", i)
(T / "lib.cs").write_text(lib[:i] + "	var m = modelCache[id]; " + lib[j:].lstrip("\t"), "utf-8")
edit("lib.cs", [
    ('	if ( !modelCache.TryGetValue( id, out var m ) ) { m = Model.Load(', '	if ( modelCache.TryGetValue( id, out var same ) && !(same?.Name ?? "").Contains( "ironvale_kit" ) ) { modelCache.TryGetValue( "kit/" + id, out same ); if ( same is null ) { same = Model.Load( $"models/ironvale_kit/{id}.vmdl" ); if ( same is null || same.IsError ) throw new Exception( "kit model " + id ); modelCache["kit/" + id] = same; } id = "kit/" + id; }   // an engine model has the same name\n	if ( !modelCache.TryGetValue( id, out var m ) ) { m = Model.Load('),
])
edit("seat_props.cs", [
    ("if ( gap > .015f * M && gap < .06f * M ) { g.WorldPosition -= Vector3.Up * (gap - .003f * M); moved++; }", "if ( gap > .015f * M && gap < .06f * M || gap < -.015f * M && gap > -.075f * M ) { if ( gap < 0 ) raised++; g.WorldPosition -= Vector3.Up * (gap - .003f * M); moved++; }"),
    ("int moved = 0, right = 0, other = 0;", "int moved = 0, raised = 0, right = 0, other = 0;"),
    ("else if ( gap <= .015f * M ) right++;", "else if ( MathF.Abs( gap ) <= .015f * M ) right++;"),
    ("return new { moved, right, other, odd };", "return new { moved, raised, right, other, odd };"),
    ("upright ones that hang 1.5 to 6 cm above what is under them. lib.cs Put does the same for everything placed from now on.", "upright ones that hang 1.5 to 6 cm above, or sit 1.5 to 7.5 cm in, what is under them. Run it once before every save for a bake."),
])
edit("palms.cs", [('("fire station bay", -110, -884, -99, -870),', '("fire station bay", -110, -884, -99, -870), ("view of the plaza fountain", -123, -874, -119, -869),')])
edit("waterfront.cs", [
    ("void Cyl( string m, Vector3 a, Vector3 b, float r, int n = 12 ) => Prism( m, Circ( r, n ), a, b );",
     """void Cyl( string m, Vector3 a, Vector3 b, float r, int n = 12 )
{
	int first = faces.Count; Prism( m, Circ( r, n ), a, b ); if ( m != WW ) return;   // timber: the grain follows the post instead of running round it
	var w = (b - a).Normal; var s = MathF.Abs( w.z ) > .9f ? Vector3.Forward : Vector3.Cross( w, Vector3.Up ).Normal; var t = Vector3.Cross( w, s ); float rep = repeat.GetValueOrDefault( m, 3.2512f );
	for ( int i = first; i < faces.Count; i++ )
	{
		var f = faces[i]; var nn = Vector3.Cross( f.p[1] - f.p[0], f.p[2] - f.p[0] ).Normal; if ( MathF.Abs( Vector3.Dot( nn, w ) ) > .7f ) continue;
		var side = MathF.Abs( Vector3.Dot( nn, s ) ) > MathF.Abs( Vector3.Dot( nn, t ) ) ? t : s; faces[i] = (f.m, f.p, f.p.Select( v => new Vector2( Vector3.Dot( v, w ), Vector3.Dot( v, side ) ) / rep ).ToArray());
	}
}"""),
])
