"""PLACEMENT.md, indoor rows outside downtown: I37 to I39, I41 to I46, I48 to I50, I52, I66, I67. Runs once. I40 (bed 0.85 m south) was edited by hand."""
from edit_repairs_a import *

edit("suburbs.cs", [
    ("P( PIC2, 5.262f, 3.2f, f + 1.6f, 0, 1, false );", "P( PIC2, 5.262f, 2.75f, f + 1.6f, 0, 1, false );"),
    ("P( ARMCH, 7.1f, 2.98f, f, -80 );", "P( ARMCH, 7.1f, 3.28f, f, -80 );"),
    ('Hole( "D", false, 4.06f, 3.94f, 6.4f, 7.45f, f2, f2 + 2.1f, 1, 1 );', 'Hole( "D", false, 4.06f, 3.94f, 6.4f, 7.45f, f2, f2 + 2.1f, 1, 0 );'),
])
edit("suburbs2.cs", [
    ('K( taste["desk"], 18.6f, 2.6f, f, 0 );', 'K( taste["desk"], 18.6f, 2.6f, f, 180 );'),
    ("Bathroom( 7.8f, 7.82f, 0, 8.2f, 8.75f, 180,", "Bathroom( 7.8f, 7.82f, 0, 8.26f, 8.75f, 180,"),
    ('Hole( "D", true, 6.88f, 7, 1.2f, 2.25f, f, f + 2.1f );', 'Hole( "D", true, 6.88f, 7, 1.2f, 2.25f, f, f + 2.1f, 1, 1 );'),
    ('Hole( "D", true, 7.2f, 7.32f, b + 1.05f, b + 2.1f, f, f + 2.1f );', 'Hole( "D", true, 7.2f, 7.32f, b + 1.05f, b + 2.1f, f, f + 2.1f, 1, 1 );'),
    ('Hole( "D", true, 4.32f, 4.44f, 7.6f, 8.65f, f, f + 2.1f );', 'Hole( "D", true, 4.32f, 4.44f, 7.6f, 8.65f, f, f + 2.1f, 1, 1 );'),
])
edit("suburbs3.cs", [
    ('P( WC, 9.2f, 9.6f, f, -90 ); P( SINK, 9.79f, 8.5f, f, 180, .8f ); K( taste["desk"], 7.7f, 9.7f, f, 90 );', 'K( taste["desk"], 7.7f, 9.7f, f, -90 );'),
    ('K( "tv_old", .74f, 2.68f, f, 8 );', 'K( "tv_old", 2.3f, .8f, f, 90 );'),
])
edit("rural.cs", [
    ('foreach ( float y in new[] { 2.2f, 3.3f, 4.4f } ) Pl( "fridge", SW - WT - .35f', 'foreach ( float y in new[] { 1.8f, 2.65f, 3.5f } ) Pl( "fridge", SW - WT - .35f'),
    ('Pl( "chestfreezer", SW - WT - .5f, 5.6f, FF, 180 );', 'Pl( "chestfreezer", SW - WT - .5f, 5f, FF, 180 );'),
    ('Pl( "wooden_desk_01", 10.35f, 7.4f, FF, 180 );', 'Pl( "wooden_desk_01", 10.35f, 7.08f, FF, 180 );'),
    ('Kp( "bed_iron_double", 1.95f, 2.48f, F2, 180 );', 'Kp( "bed_iron_double", 1.95f, 1.3f, F2, 180 );'),
])
S1 = 'Ka( "sofa_loose:denim sofa_club:cream sofa_loose sofa_loose:slate", W + .52f, 2.6f, FF, 90, 60 );'; S2 = 'Ka( "sofa_loose:rust sofa_club:cream sofa_loose:denim sofa_tuxedo:blush", W + .52f, 2.6f, FF, 90, 60 );'
T = ' Kt( "table_coffee_plank", W + 1.72f, 2.6f, FF, 90 );'
edit("harbour2.cs", [(S1, S1 + T + ' Kt( "tv_trestle", 5.45f, 2.9f, FF, 270 );'), (S2, S2 + T + ' Kt( "tv_trestle", 4.65f, 2f, FF, 270 );'), ('Kt( "couch_exam", .62f, 7.55f, z, 0, "teak" );', 'Kt( "couch_exam", .62f, 8.72f, z, 0, "teak" );')])
edit("harbour.cs", [('Pl( "chestfreezer", 2.6f, 7.25f, z, 90 );', 'Pl( "chestfreezer", 3.1f, 7.25f, z, 90 );')])
edit("heights.cs", [('Put( "wooden_desk_01", V3( 994.6f, -886.6f, L2 ), 0, root );', 'Put( "wooden_desk_01", V3( 994.6f, -886.6f, L2 ), 0, root ); KitPut( "chair_office_manager", V3( 995.45f, -886.6f, L2 ), -90, root );')])
