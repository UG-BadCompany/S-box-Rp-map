"""Proposals of 29 Dec 2026 for the second repair agent's scripts (X3 to X19 in docs/ISSUES.md), measured but NOT run or tested: read them, change what you like, then run once.
Needs edit_repairs_a.py and fitall.txt beside it, and the kit model clock_facade (kit_repair.py, compiled)."""
import re
from edit_repairs_a import *

edit("dt_halls.cs", [
    ('B( "granite" ); if ( f.Item3.y > -.5f ) OB( f, STONE, 0, l, 0, .05f, F - .4f, F + .4f );', 'B( "granite" ); if ( f.Item3.y > .5f ) { OB( f, STONE, 0, 14 - HW, 0, .05f, F - .4f, F + .4f ); OB( f, STONE, 14 + HW, l, 0, .05f, F - .4f, F + .4f ); } else if ( f.Item3.y > -.5f ) OB( f, STONE, 0, l, 0, .05f, F - .4f, F + .4f );'),
    ('V3( CW + .03f, s > 0 ? -307.6f : -310.75f, F + 1.75f )', 'V3( CW + .315f, s > 0 ? -307.6f : -310.75f, F + 1.75f )'),
    ('OB( td, PLAIN, -.1f, 6.5f, .0f, .1f, F + 3.15f, F + 3.75f ); Text( "TICKETS", At( td, 3.2f, .12f, F + 3.45f )', 'OB( td, PLAIN, -.1f, 6.5f, .0f, .34f, F + 3.15f, F + 3.75f ); Text( "TICKETS", At( td, 3.2f, .355f, F + 3.45f )'),
    ('for ( int k = 0; k < 10; k++ ) Text( s[k].ToString(), At( f, 2.4f, .245f, F + 20.0f - k * .98f ), f.Item3, .66f,', 'bool low = f.Item3.x > 0; /* on this side the foyer roof (z 56.7) hides the lower part */ for ( int k = 0; k < 10; k++ ) Text( s[k].ToString(), At( f, 2.4f, .245f, F + 20.0f - k * (low ? .62f : .98f) ), f.Item3, low ? .43f : .66f,'),
    ('Text( "SERVICE YARD  DOCKS 1-4", V3( -172, -380.44f, 43.5f ), new Vector3( 0, -1, 0 ), .3f,', 'Text( "SERVICE YARD  DOCKS 1-4", V3( -174.6f, -380.315f, 43.6f ), new Vector3( 0, -1, 0 ), .145f,'),
    ('Put( S + "home/clock_01/clock_01.vmdl", At( at, 5, .02f, F + 15.45f ), 90, root, 1.55f );', 'KitPut( "clock_facade", At( at, 5, .02f, F + 15.45f ), 180, root, null, 1.5f );'),
    ('Put( S + "home/clock_01/clock_01.vmdl", At( f, 2.2f, .06f, R + 3.9f ), YawOf( f.n ), root, 1.5f );', 'KitPut( "clock_facade", At( f, 2.2f, .012f, R + 3.9f ), YawOf( f.n ) + 90, root, null, 1.5f );'),
    ('Put( S + "home/clock_01/clock_01.vmdl", At( w, PC, 2.46f, F + 10.85f ), 180, root, 1.05f );', 'KitPut( "clock_facade", At( w, PC, 2.46f, F + 10.85f ), 270, root, "green", 1.05f );'),
    ('Text( "THE FREIGHT ROOM", V3( -307.5f, -55.6f, F + 2.55f )', 'B( "black" ); Bar( METAL, V3( -311.1f, -55.56f, F + 2.98f ), V3( -303.9f, -55.56f, F + 2.98f ), .05f, .05f ); foreach ( float x in new[] { -310.6f, -307.5f, -304.4f } ) Bar( METAL, V3( x, -55.56f, F + 2.98f ), V3( x, -55.56f, F + 3.9f ), .03f, .03f ); Text( "THE FREIGHT ROOM", V3( -307.5f, -55.6f, F + 2.55f )'),
])
edit("dt_medical.cs", [
    ('Do( -54.2f, 1.1f, 94, 2 )', 'Do( -54.2f, 1.25f, 94, 2 )'), ('Do( -447.8f, 1.0f, 92, 2 )', 'Do( -447.8f, 1.2f, 92, 2 )'), ('K( "rack_workshop:red", -456.12f, -59.3f, F, 180 );', 'K( "rack_workshop:red", -456.12f, -59.08f, F, 180 );'),
    ('Put( "satellite_dish2", V3( -449, -136.6f, CT + .4f ), 200, root );', 'KitPut( "satellite_dish", V3( -449, -136.6f, CT - .3f ), 200, root );'), ('V3( 1.07f, 0, 0 ), V3( 1, 0, 0 ), .3f,', 'V3( 1.07f, 0, 0 ), V3( 1, 0, 0 ), .18f,'),
    ('Put( BENCH, V3( x, -103.7f, F - .15f ), -90, root );', 'Put( BENCH, V3( x, -103.7f, F - .2f ), -90, root );'),
])
t = rd("dt_medical.cs"); t, k = re.subn(r'(Text\( (?:n|"[A-Z0-9 ]+"), V3\( [^()]{4,40}, (?:z|F|L2)) \+ 2\.5f \)', r'\1 + 2.6f )', t); wr("dt_medical.cs", t); print("dt_medical.cs door names 10 cm higher:", k)
edit("dt_finance.cs", [
    ('Put( "satellite_dish2", V3( x1 - 8.4f, y1 - 8.4f, T3 + 1 ), 200, root );', 'KitPut( "satellite_dish", V3( x1 - 8.4f, y1 - 8.4f, T3 ), 200, root );'),
    ('Text( (i + 1).ToString(), At( f, (m0 + m1) / 2, .09f, F + 2.56f )', 'B( "bronze" ); O( f, METAL, (m0 + m1) / 2 - .17f, (m0 + m1) / 2 + .17f, .05f, .08f, F + 2.42f, F + 2.76f, "FKLRB" ); Text( (i + 1).ToString(), At( f, (m0 + m1) / 2, .09f, F + 2.58f )'),
])
edit("dt_retail.cs", [('V3( -420.36f, -263.4f, 44.6f )', 'V3( -420.085f, -263.4f, 44.6f )'), ('Text( "DUNMORE & CO", At( q.w, 4.1f, .02f, 54.7f ), q.w.n, .62f,', 'Text( "DUNMORE & CO", At( q.w, 4.1f, .02f, 55.22f ), q.w.n, .32f,')])
t = rd("dt_police.cs"); t, k = re.subn(r'INTEGRITY(.{1,8}?)VALLEY', r'INTEGRITY\1VALOR', t); wr("dt_police.cs", t); print("dt_police.cs", k)
edit("lake.cs", [('W( new( 0, hy + .33f, 2.68f ) ), W( new( 0, 1, 0 ) ) - W( default ), .16f,', 'W( new( 0, hy + 2.06f, 2.46f ) ), W( new( 0, 1, 0 ) ) - W( default ), .11f,'),
    ('K3( "picnic_long", 960.8f, 853.6f, Ground( 960.8f, 853.6f ) + .03f, -20 );', 'K3( "picnic_long", 960.8f, 853.6f, Ground( 960.8f, 853.6f ) - .06f, -20 );'),
    ('Counter( -4.7f, -hy + .16f, 0, 2.6f, "green" ); P3( "old_cooker", -1.8f, -3.12f, 0, 90, .95f );', 'Counter( -4.7f, -hy + .16f, 0, 2.3f, "green" ); P3( "old_cooker", -2.03f, -3.12f, 0, 90, .95f );'), ('P3( "largesaucepan", -1.95f, -3.15f, 1.0f );', 'P3( "largesaucepan", -2.18f, -3.15f, 1.0f );')])
edit("badlands.cs", [('Box( PAINTED, V( -5.6f, -1.49f, 2.4f ), V( -2.9f, -1.45f, 2.92f ) );', 'Box( PAINTED, V( -5.75f, -1.42f, 2.4f ), V( -2.75f, -1.34f, 2.92f ) );'), ('V( -4.25f, -1.442f, 2.66f )', 'V( -4.25f, -1.33f, 2.66f )'), ('Item( "shippingcontainer03", V( -949,', 'Item( "shippingcontainer", V( -949,')])
edit("quarry.cs", [('"0-4 mm", .42f,', '"0-4 mm", .36f,'), ('Text( "NON-POTABLE\\nWATER", V( 950.36f, -287f, G + 2.9f ), 0, .38f,', 'Text( "NON-POTABLE\\nWATER", V( 950.36f, -287f, G + 2.9f ), 0, .25f,'), ('shipping_container/shipping_container_03.vmdl', 'shipping_container/shipping_container_06.vmdl')])
for f in ("industrial.cs", "industrial2.cs", "works_east.cs"): edit(f, [('shipping_container/shipping_container_03"', 'shipping_container/shipping_container_06"')])
edit("underground.cs", [
    ('V( 16.03f, -99.0f, z + i * .9f ), E,', 'V( 16.05f, -99.0f, z + i * .9f ), E,'),
    ('string bin = "signb" ) { To( bin,', 'string bin = "signb" ) { cap = MathF.Min( cap, (w - .08f) / (t.Split( \'\\n\' ).Max( q => q.Length ) * .83f) ); To( bin,'),
    ('if ( sign != null ) Sign( at + zUp * 2.62f - dir * .02f, -dir, sign, 1.3f, .26f, .1f );', 'if ( sign != null ) Sign( at + zUp * 2.62f - dir * .27f, -dir, sign, 1.3f, .26f, .1f );'),
])
edit("secrets.cs", [('+ n * .099f + t * .05f, 340, .09f,', '+ n * .099f + t * .05f, 340, .055f,')])
fitall({"dt_finance": "Downtown Finance", "dt_halls": "Downtown Halls", "dt_medical": "Downtown Medical", "dt_police": "Downtown Police", "dt_retail": "Downtown Retail", "surfside": "Surfside", "lake": "Corrow Lake Cabins", "highlands": "Corrow Highlands", "badlands": "Badlands", "mine": "Copperhead Mine", "quarry": "Kessler Quarry", "underground": "Underground Network", "secrets": "Hidden Places", "industrial": "Industrial District", "industrial2": "Foundry Works", "works_east": "Works East"})
