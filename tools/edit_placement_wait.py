"""PLACEMENT.md rows that wait until the inspector has looked at them ("no picture yet").
python edit_placement_wait.py apply O13 O20 ...   puts the named corrections in;   python edit_placement_wait.py hold O13 ...   takes them out again."""
import sys
from edit_repairs_a import *

E = {
    "O13": [("harbour2.cs", 'Kt( "bin_wheelie", x, -912.3f, .14f, 5, x > -119.5f', 'Kt( "bin_wheelie", x, -912.3f, .14f, 185, x > -119.5f')],
    "O14": [("harbour.cs", 'Bin( -20.4f, -915, "seablue" );', 'Bin( -20.4f, -915, "seablue", 180 );')],
    "O15": [("harbour2.cs", "Shower( -45.05f, -862.5f );", "Shower( -47.6f, -862.5f );")],
    "O16": [("harbour.cs", 'Kt( "lounger_low_pair", -44.4f, -928.4f,', 'Kt( "lounger_low_pair", -42.7f, -928.4f,')],
    "O20": [("heights.cs", 'foreach ( float x in new[] { 965f, 985f } ) Put( "metalwheelybin02", V3( x, -824.8f, 68.09f ), 90, root );', 'foreach ( float x in new[] { 963.4f, 985f } ) Put( "metalwheelybin02", V3( x, -824.8f, 68.09f ), 0, root );')],
    "O24": [("suburbs3.cs", 'q.x - 1.1f, q.y - .1f, .14f, -90 );', 'q.x - 1.1f, q.y - .1f, .14f, 90 );')],
    "O27": [("suburbs2.cs", "P( PCHAIR, x, y, .24f, R( 0, 360 ) );", "{ float t = R( 0, 360 ); P( PCHAIR, x, y, .24f, y > 633 ? 60 : t ); }"), ("suburbs2.cs", 'K( "chair_log", 8.1f, 1.5f, f, 150 );', 'K( "chair_log", 8.1f, 1.5f, f, 0 );')],
    "O29": [("village.cs", 'Pl( "wheely_bin_vista", 21, 847.3f, YARD, 90, 1, false );', 'Pl( "wheely_bin_vista", 21, 847.3f, YARD, -90, 1, false );'), ("village.cs", 'Pl( "wheely_bin_vista", 18.4f, 869, YARD, 0, 1, false );', 'Pl( "wheely_bin_vista", 18.4f, 869, YARD, -90, 1, false );')],
    "O30": [("rural.cs", 'Kp( "bin_hooded", 0, 2.42f, .22f, 0 );', 'Kp( "bin_hooded", 0, 2.42f, .22f, 180 );')],
}
E["O28"] = [("village.cs", "(8.2f, 867.8f), (8.2f, 870.4f)", "(8.2f, 870.4f)")]   # the bush in the bench is dropped
if __name__ == "__main__":
    for n in sys.argv[2:]:
        for f, a, b in E[n]:
            if sys.argv[1] == "hold": a, b = b, a
            t = rd(f); assert t.count(a) == 1, (n, f, t.count(a), a); wr(f, t.replace(a, b)); print(n, f, sys.argv[1])
