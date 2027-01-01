"""Corrections from docs/PLACEMENT.md, first repair agent: O1, O3 to O8, O11. Runs once."""
from edit_repairs_a import *

t = rd("dt_streets.cs"); L = t.split("\n")
def line(start):
    k = [i for i, l in enumerate(L) if l.lstrip().startswith(start)]; assert len(k) == 1, (len(k), start); return k[0]
def sub1(i, a, b): assert L[i].count(a) == 1, (L[i].count(a), a); L[i] = L[i].replace(a, b)

# trees keep away from stop signs, bus stops and lamps (lamps and furniture are not affected by this second list)
i = line("var noTree = kerbs.Keys.ToDictionary("); L[i] += "\nvar treeOff = kerbs.Keys.ToDictionary( k => k, k => new List<(float s, float half)>() );   // kept free of trees only: views of signs, stops and lamps"
i = line("foreach ( var q in new Vector2[] { new( -321, 24 )"); L[i] += "\nforeach ( var q in stops ) { var (c, s, _) = Nearest( q.p ); treeOff[c].Add( (s, 8.5f) ); }"
i = line("if ( shelterSides.Contains( id ) )"); sub1(i, "occ[c].Add( (s, 5.6f) );", "occ[c].Add( (s, 5.6f) ); treeOff[c].Add( (s, 11) );")
i = line("int n = Math.Max( 1, (int)MathF.Round( len / (outer ? 34 : 27) ) );"); sub1(i, "lampCount++;", "lampCount++; treeOff[c].Add( (s, 3.2f) );")
i = line("if ( !outer ) { float gap = core ? 13f : 21;"); sub1(i, "occ[c].AddRange( noTree[c] );", "var off = noTree[c].Concat( treeOff[c] ).ToList(); occ[c].AddRange( off );"); sub1(i, "RemoveRange( keep, noTree[c].Count )", "RemoveRange( keep, off.Count )"); sub1(i, ".85f + .4f * (float)rng.NextDouble()", "1.15f + .3f * (float)rng.NextDouble()")   # crowns above head height
sub1(line("var (c, sa, _) = Nearest( new Vector2( x, y ) );"), "var toward = Left( k.d );", "var toward = -Left( k.d );")
wr("dt_streets.cs", "\n".join(L)); print("dt_streets")

# the flood light and the wall air conditioner look along their own +y, not +x
edit("dt_hotel.cs", [
    ("Put( SECL, V3( sx0 + 2.6f, sy1 + .2f, R + 2.6f ), 90, root );", "Put( SECL, V3( sx0 + 2.6f, sy1 + .2f, R + 2.6f ), 0, root );"), ("Put( SECL, At( south, a, 0, F + 4.6f ), -90, root );", "Put( SECL, At( south, a, 0, F + 4.6f ), 180, root );"),
    ("Put( SECL, At( f, 5.5f, 0, z + 2.85f ), -90, root );", "Put( SECL, At( f, 5.5f, 0, z + 2.85f ), 180, root );"), ("Put( SECL, V3( x0, y - 1.3f, ST + 2.9f ), 180, root );", "Put( SECL, V3( x0, y - 1.3f, ST + 2.9f ), 90, root );"),
    ("Put( SECL, At( sF, 16f, 0, ST + 4.4f ), -90, root );", "Put( SECL, At( sF, 16f, 0, ST + 4.4f ), 180, root );"), ("Put( SECL, At( n, L / 2 + 2.2f, 0, F + 3.3f ), 90, root );", "Put( SECL, At( n, L / 2 + 2.2f, 0, F + 3.3f ), 0, root );"),
    ("Put( SECL, V3( -166, y, 47.6f ), 180, root );", "Put( SECL, V3( -166, y, 47.6f ), 90, root );"),
    ('Put( S + "street/postbox/postbox.vmdl", V3( -141.4f, -139.6f, LZ + .3f ), 180, root );', 'KitPut( "postbox_round", V3( -141.4f, -139.6f, PZ ), -90, root );'),
])
edit("dt_apartments.cs", [("P( SEC, 11.6f, D, z + 3.1f, 90 );", "P( SEC, 11.6f, D, z + 3.1f, 0 );"), ("P( ACW, 13.5f, D - .02f, z + 3.2f, 90 );", "P( ACW, 13.5f, D - .02f, z + 3.2f, 0 );"), ("P( SEC, W - a, D, G + 4.3f, 90 );", "P( SEC, W - a, D, G + 4.3f, 0 );"), ("P( SEC, -499f, -319.7f, 47.2f, -90 );", "P( SEC, -499f, -319.7f, 47.2f, 180 );")])
