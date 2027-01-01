"""Repairs of 29 Dec 2026 from docs/ISSUES.md, first agent's scripts: camp, cove, dt_apartments, dt_hotel, dt_civic, dt_streets, downtown, heights, rural, village, suburbs 1 to 3, harbour, harbour2.
Also puts FitAll (tools/fitall.txt) into them. The edits run once; FitAll is renewed on every run ("fitall" as argument: only that)."""
import re, sys
from pathlib import Path
T = Path(__file__).resolve().parent


def rd(n): return (T / n).read_bytes().decode("utf-8-sig")
def wr(n, t): (T / n).write_bytes(t.encode("utf-8"))


def edit(name, pairs):
    t = rd(name); nl = "\r\n" if "\r\n" in t else "\n"; t = t.replace("\r\n", "\n"); ok = 0
    for x in pairs:
        a, c = x[0], x[1]; n = x[2] if len(x) > 2 else 1; k = t.count(a)
        if k != n: print("!!", name, k, a[:120]); continue
        t = t.replace(a, c); ok += 1
    wr(name, t.replace("\n", nl)); print(name, ok, "of", len(pairs))


def fitall(roots):
    fit = (T / "fitall.txt").read_text("utf-8-sig").replace("\r\n", "\n")
    for f, root in roots.items():
        t = rd(f + ".cs"); cr = "\r\n" in t; t = t.replace("\r\n", "\n")
        if "string FitAll(" in t: i = t.index("\n// ---- FitAll"); j = t.index("string fitted = FitAll("); t = t[:i] + fit.rstrip("\n") + "\n" + t[j:]
        else:
            m = [q for q in re.finditer(r"\n(\t*)return new \{", t)][-1]; i, r = m.start(), t[m.start() + 1:]
            t = t[:i] + fit.rstrip("\n") + f'\nstring fitted = FitAll( "{root}" );\n' + r.replace("return new {", "return new { fitted,", 1)
        wr(f + ".cs", t.replace("\n", "\r\n") if cr else t)
    print("FitAll in", len(roots))


def drop(name, start, note):
    L = rd(name).split("\n"); k = [i for i, l in enumerate(L) if l.lstrip().startswith(start)]
    if len(k) != 1: print("!!", name, len(k), start); return
    L[k[0]] = "\t// " + note; wr(name, "\n".join(L)); print(name, "line dropped")


if __name__ == "__main__":
    if "fitall" not in sys.argv:
        t = rd("camp.cs"); i = t.index("// Where Lighthouse Track leaves Strand Street the ground lies"); j = t.index("// ---- 2. Ways out"); assert 'Part( "Street Apron"' in t[i:j]; wr("camp.cs", t[:i] + "// The mouth on Strand Street is built by roads.cs.\n" + t[j:])
        edit("cove.cs", [('styles["under"] = (new Color( .25f, .245f, .225f )', 'styles["under"] = (new Color( .34f, .335f, .31f )')])
        edit("dt_apartments.cs", [
            ("int half = (int)MathF.Round( h / .36f );", "int half = (int)MathF.Round( h / (h > 4 ? .385f : .36f) ); /* a tall ground floor gets one step less a flight, which leaves a landing of 1.25 m */"),
            ('At( f0, 4.3f, -.1f, sh + .22f )', 'At( f0, 4.3f, .015f, sh + .22f )'), ('At( f0, 13, .26f, Pz + .75f )', 'At( f0, 13, .34f, Pz + .75f )'),
            ('P( "satellite_dish2", X(), Y(), R + 1, 160 );', 'KitPut( "satellite_dish", W3( new Vector3( X(), Y(), R ) ), xyaw + 160, home );'),
            ('Kt( Pick( "tv" ), W - .6f, 13.3f, z, 180 );', 'Kt( Pick( "tv" ), W - .7f, 13.3f, z, 180 );'),
            ('(-480.3f, -366.4f, 180f), (-475.4f, -371.6f, 0f)', '(-478.5f, -364.4f, 180f), (-476.5f, -373.6f, 0f)'),
            ('P( SOFA, W - 1.2f, 2.1f, z, 180 ); P( "coffeetablea", W - 2.6f, 2.1f, z, 0 ); Rug( W - 4.4f, W - 1.9f, .8f, 3.3f, z + .004f );', 'P( SOFA, W - 1.2f, 1.45f, z, 180 ); P( "coffeetablea", W - 2.6f, 1.6f, z, 0 ); Rug( W - 4.4f, W - 1.9f, .4f, 2.8f, z + .004f );'),
        ])
        edit("downtown.cs", [('Put( "satellite_dish2", V3( -303.2f, -162f, R + 1 ), 200, root );', 'KitPut( "satellite_dish", V3( -303.2f, -162f, R ), 200, root );'), ('Put( "satellite_dish2", V3( -317f, -118f, M + .06f ), 200, root );', 'KitPut( "satellite_dish", V3( -317f, -118f, M + .06f ), 200, root );')])
        edit("dt_civic.cs", [
            ('Text( l1, At( f, a, d + .066f, z + r * .77f ), f.n, r * .11f,', 'Text( l1, At( f, a, d + .012f, z - r * 1.24f ), f.n, r * .125f,'), ('Text( l2, At( f, a, d + .066f, z - r * .77f ), f.n, r * .11f,', 'Text( l2, At( f, a, d + .012f, z - r * 1.46f ), f.n, r * .1f,'),
        ])
        drop("dt_civic.cs", 'B( "jet" ); for ( int i = 0; i < 16; i++ )', "the moving water is made by fountains.cs")
        drop("dt_hotel.cs", 'B( "water" ); void Jet( Vector3 a', "the moving water is made by fountains.cs"); drop("dt_hotel.cs", 'B( "spray" ); for ( int i = 0; i < 12; i++ )', "")
        edit("dt_hotel.cs", [
            ('V3( -189.35f, -211.07f, G + 2.82f )', 'V3( -191.25f, -211.13f, G + 1.75f )'),
            ('Text( "STAIRS", V3( sx0 + dc, sy1 + .23f, z + (z == F ? 2.98f : 1.7f) )', 'Text( "STAIRS", z == F ? V3( sx0 + dc, sy1 + .23f, z + 2.98f ) : V3( sx0 + dc + 1.05f, sy1 + .27f, z + 1.75f )'),
            ('V3( -178f, -209.0f, G + 2.0f )', 'V3( -178f, -209.04f, G + 2.0f )'), ('ey0 - .2f, 43.58f - .25f', 'ey0 - .14f, 43.58f - .25f'), ('Text( "FOUNDERS OF IRONVALE", V3( mx, -136.26f, 44.75f ), V3( 0, -1, 0 ), .06f,', 'Text( "FOUNDERS OF IRONVALE", V3( mx, -136.26f, 44.75f ), V3( 0, -1, 0 ), .048f,'),
        ])
        edit("dt_streets.cs", [
            ('if ( Take( c, ref s, 3.6f, s0 + 3, s1 - 3, 9 ) ) Shelter( c, s, road ); }', 'if ( Take( c, ref s, 3.6f, s0 + 3, s1 - 3, 9 ) ) { Shelter( c, s, road ); occ[c].Add( (s, 5.6f) ); } }   // the wider strip keeps tree crowns off the stop sign'),
            ('var (c, s, _) = Nearest( new Vector2( x, y ) ); if ( !Take( c, ref s, .3f,', 'var (c, sa, _) = Nearest( new Vector2( x, y ) ); float s = sa; foreach ( float o in new[] { 0f, 2.5f, -2.5f, 5, -5, 7.5f, -7.5f } ) { var at = In( c, sa + o, .6f ) * U; if ( treeRoot.Children.All( g => (g.WorldPosition - at).WithZ( 0 ).Length > 3.3f * U ) ) { s = sa + o; break; } } if ( !Take( c, ref s, .3f,'),
        ])
        edit("heights.cs", [(' B( "spray" );\n\t\tforeach ( var (r, h, t1) in new[]', '   // the moving water is made by fountains.cs\n\t\tif ( false ) foreach ( var (r, h, t1) in new[]')])
        wr("heights.cs", "\n".join(l for l in rd("heights.cs").split("\n") if not l.lstrip().startswith("if ( false ) foreach ( var (r, h, t1)")))
        # farmhouse: the well began over the first step, so nobody could stand upright on step four
        t = rd("rural.cs"); i = t.index("var well = (5.85f, 2.35f, 6.9f, 6.25f);"); j = t.index("// Porch across the front and round the north side"); b = t[i:j]
        for a, c, n in (("var well = (5.85f, 2.35f,", "const float WS = 1.4f; var well = (5.85f, WS,", 1), ("Skin( PLAST, new( 5.85f, 6.25f, C1 ), Ym, 3.9f, F2 )", "Skin( PLAST, new( 5.85f, 6.25f, C1 ), Ym, 6.25f - WS, F2 )", 1), ("Skin( PLAST, new( 6.9f, 2.35f, C1 ), Yp, 3.9f, F2 )", "Skin( PLAST, new( 6.9f, WS, C1 ), Yp, 6.25f - WS, F2 )", 1),
                        ("Skin( PLAST, new( 5.85f, 2.35f, C1 )", "Skin( PLAST, new( 5.85f, WS, C1 )", 1), ("new( 6.9f, 2.35f,", "new( 6.9f, WS,", 2), ("new( 5.85f, 2.35f,", "new( 5.85f, WS,", 4), ("5.8f, 2.3f, C1 - .02f", "5.8f, WS - .05f, C1 - .02f", 1), ("5.8f, 2.29f, C1 - .02f, 6.9f, 2.35f,", "5.8f, WS - .06f, C1 - .02f, 6.9f, WS,", 1),
                        ("B( PAINTW, 5.8f, 2.25f, F2, 5.92f, 2.37f, F2 + 1.05f )", "B( PAINTW, 5.8f, WS - .1f, F2, 5.92f, WS + .02f, F2 + 1.05f )", 1), ("new( 5.86f, 2.31f,", "new( 5.86f, WS - .04f,", 2), ("new( 6.9f, 2.31f,", "new( 6.9f, WS - .04f,", 1), ("for ( float y = 2.5f; y < 6.2f;", "for ( float y = WS + .15f; y < 6.2f;", 1), ("new( x, 2.31f, F2 )", "new( x, WS - .04f, F2 )", 1), ("new( x, 2.31f, F2 + .93f )", "new( x, WS - .04f, F2 + .93f )", 1)):
            if b.count(a) != n: print("!! rural", b.count(a), a)
            b = b.replace(a, c)
        wr("rural.cs", t[:i] + b + t[j:])
        edit("rural.cs", [('Pl( "wooden_desk_01", 9.9f, 7.9f, FF, 180 ); Pl( "wooden_chair", 9.1f, 7.9f, FF, 0 );', 'Pl( "wooden_desk_01", 10.35f, 7.4f, FF, 180 ); Pl( "wooden_chair", 9.6f, 7.3f, FF, 0 );')])
        edit("village.cs", [('Counter( new( 1f, HD - W - .58f, 0 ), Xp, 4f, .58f, .9f, "counter", "wood_trim_03", FF );', 'Counter( new( 1f, HD - W - .58f, 0 ), Xp, 2.2f, .58f, .9f, "counter", "wood_trim_03", FF ); Counter( new( 5.98f, HD - W - .58f, 0 ), Xp, .85f, .58f, .9f, "counter", "wood_trim_03", FF ); /* the back door stays free */')])
        edit("suburbs.cs", [('P( SINK, 4.55f, 8.19f, f, -90, .8f );', 'P( SINK, 5.24f, 8.19f, f, -90, .8f );')]); edit("suburbs2.cs", [('P( SINK, 1.85f, 8.19f, f, -90, .75f );', 'P( SINK, 2.34f, 8.19f, f, -90, .75f );')])
        edit("suburbs3.cs", [('V( -798.5f, 1, 4.9f, 0 ).y, .13f, 0, .9f );', 'V( -798.5f, 1, 4.9f, 0 ).y, -.06f, 0, .9f );'), ('P( "brick_group_01", 5.4f, -3.1f, LAWN, 0 );', 'P( "brick_group_01", 5.4f, -3.1f, LAWN - .21f, 0 );')])
        edit("harbour2.cs", [('Globes( -89.9f, -896.5f, 0, 1, true );', 'Kt( "lamp_globe_twin", -89.9f, -896.5f, -.06f, 90 ); Glow( -89.9f, -896.5f, 4.7f, 13, 1.6f );   // this one stands on the sand')])
    fitall({"dt_apartments": "Downtown Apartments", "dt_civic": "Downtown Civic", "dt_hotel": "Downtown Hotel and Square", "downtown": "Downtown District", "heights": "Sable Heights", "harbour2": "Harbour Town", 
            "rural": "Harlan Flats", "suburbs": "Fernhollow", "suburbs2": "Alder Court", "suburbs3": "Birch Road"})
