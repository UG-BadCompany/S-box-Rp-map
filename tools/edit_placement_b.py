"""Corrections from docs/PLACEMENT.md, first repair agent: O2, O13 to O16, O18 to O31, I14 to I17. Runs once."""
from edit_repairs_a import *

edit("dt_streets.cs", [("(-160f, -185f), (-324f, -15f), (-435f, -350f)", "(-160f, -185f), (-435f, -350f)")])
edit("harbour2.cs", [
    ('Kt( "bin_wheelie", x, -912.3f, .14f, 5, x > -119.5f', 'Kt( "bin_wheelie", x, -912.3f, .14f, 185, x > -119.5f'),
    ("Shower( -45.05f, -862.5f );", "Shower( -47.6f, -862.5f );"),
    ("Globes( -1.7f, -862.9f, 1, 0, false );", "Globes( .9f, -862.9f, 1, 0, false );"),
])
edit("harbour.cs", [
    ('void Bin( float x, float y, string style ) => Kt( "bin_wheelie", x, y, .13f, rng.Next( -7, 8 ),', 'void Bin( float x, float y, string style, float turn = 0 ) => Kt( "bin_wheelie", x, y, .13f, turn + rng.Next( -7, 8 ),'),
    ('Bin( -20.4f, -915, "seablue" );', 'Bin( -20.4f, -915, "seablue", 180 );'),
    ('Kt( "lounger_low_pair", -44.4f, -928.4f,', 'Kt( "lounger_low_pair", -42.7f, -928.4f,'),
])
edit("heights.cs", [
    ("Put( SECL, At( n, 3.4f, 0, F + 3.3f ), 90, root );", "Put( SECL, At( n, 3.4f, 0, F + 3.3f ), 0, root );"),
    ('foreach ( float x in new[] { 965f, 985f } ) Put( "metalwheelybin02", V3( x, -824.8f, 68.09f ), 90, root );', 'foreach ( float x in new[] { 963.4f, 985f } ) Put( "metalwheelybin02", V3( x, -824.8f, 68.09f ), 0, root );'),
])
COND = ('P( "aircon", x, y, .2f, turn, 1.2f ); }', 'P( "aircon", x, y, .2f, turn - 90, 1.2f ); }')   # turn = where the back of the house is seen from; the fan looks away from it
edit("suburbs.cs", [COND, ("(-805.2f, 578.6f, 0f), (-805.2f, 577.8f, 4f), (-852.6f, 582.4f, 5f), (-819.5f, 543.6f, 184f), (-819.5f, 542.8f, 178f)", "(-805.2f, 578.6f, -90f), (-805.2f, 577.8f, -86f), (-852.6f, 582.4f, -85f), (-819.5f, 543.6f, 94f), (-819.5f, 542.8f, 88f)")])
edit("suburbs2.cs", [
    COND, ("(-838.4f, 675.6f, 90f)", "(-838.4f, 675.6f, -90f)"),
    ('K( "bicycle_trail:coral", -871.1f, 640.75f, LAWN, 180 );', 'K( "bicycle_trail:coral", -870.65f, 640.75f, LAWN, -90 );'),
    ("(-805.9f, 634f) } ) P( PCHAIR, x, y, .24f, R( 0, 360 ) );", "(-805.9f, 634f) } ) { float t = R( 0, 360 ); P( PCHAIR, x, y, .24f, y > 633 ? 60 : t ); }"),
    ('K( "chair_log", 8.1f, 1.5f, f, 150 );', 'K( "chair_log", 8.1f, 1.5f, f, 0 );'),
])
edit("suburbs3.cs", [
    COND, ("(-820.0f, 474, 180f), (-807.1f, 474, 0f), (-833.9f, 476.2f, 90f)", "(-820.0f, 474, 90f), (-807.1f, 474, -90f), (-833.9f, 476.2f, 0f)"), ("(-827.2f, 440.4f, 180f)", "(-827.2f, 440.4f, 90f)"),
    ('P( "telephone_box_no_door", -810.2f, 446.6f, .14f, 90 );', 'K( "phone_booth", -809.4f, 449.2f, .14f, 180 );'),
    ('K( "newsbox_pedestal:green", q.x - 1.1f, q.y - .1f, .14f, -90 );', 'K( "newsbox_pedestal:green", q.x - 1.1f, q.y - .1f, .14f, 90 );'),
    ("(-817.9f, 479.8f) } ) P( PCHAIR, x, y, .15f, R( 0, 360 ) );", "(-817.9f, 479.8f) } ) { float t = R( 0, 360 ); P( PCHAIR, x, y, .15f, y > 479 ? 0 : t ); }"),
])
edit("village.cs", [
    ('Pl( "wheely_bin_vista", 21, 847.3f, YARD, 90, 1, false );', 'Pl( "wheely_bin_vista", 21, 847.3f, YARD, -90, 1, false );'),
    ('Pl( "wheely_bin_vista", 18.4f, 869, YARD, 0, 1, false );', 'Pl( "wheely_bin_vista", 18.4f, 869, YARD, -90, 1, false );'),
    ("(8.2f, 867.8f), (8.2f, 870.4f)", "(8.2f, 870.4f)"),
])
edit("rural.cs", [
    ('Kp( "bin_hooded", 0, 2.42f, .22f, 0 );', 'Kp( "bin_hooded", 0, 2.42f, .22f, 180 );'),
    ('Pl( "fire_extinguisher", .16f, -2.1f, .75f, 0 );', 'Pl( "fire_extinguisher", 0, -2.33f, .75f, 90 );'),
    ("Box( CONC, new( -1.7f, -1f, -.2f ), new( 1.7f, 1f, .1f ) ); Kp( \"tank_fuel_farm\"", "Box( CONC, new( -2.9f, -1f, -.2f ), new( 1.7f, 1f, .1f ) ); Kp( \"tank_fuel_farm\""),
    ('Pl( "fire_extinguisher", -1.55f, .7f, .1f, 180 );', 'Pl( "fire_extinguisher", -2.6f, .7f, .1f, 180 );'),
])
edit("dt_civic.cs", [
    ("Desk( m - 1.2f, cy0 + 4.2f, G, -90 );", "Desk( m - 1.2f, cy0 + 4.65f, G, -90 );"),
    ("Pew( Fr( -402.6f, LN, 0, -1 ), -2.4f, 2.4f, .1f, G );", "Pew( Fr( -402.6f, LN, 0, -1 ), -2.4f, 2.4f, .25f, G );"),
    ("V3( -350.6f, cS + .13f, F + .8f ), -90, root );", "V3( -350.6f, cS + .13f, F + 1.15f ), -90, root );"),
    ("V3( mx - .3f, -130.7f, L2 + 1.25f ), 180, root );", "V3( mx - .6f, -131f, L2 + 1.25f ), 180, root );"),
])
