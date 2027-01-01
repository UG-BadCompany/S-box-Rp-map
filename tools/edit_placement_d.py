"""PLACEMENT.md, indoor rows I20 to I24 (hotel), I30 (garage booth), I31 to I36 (apartments). Runs once."""
from edit_repairs_a import *

edit("dt_hotel.cs", [
    ("Put( WC, V3( x + .45f, sgn > 0", "Put( WC, V3( x + .48f, sgn > 0"),
    ("Put( BATH, V3( -210.2f, -208.6f, G + .01f ), 0, root );", "Put( BATH, V3( -210.03f, -208.6f, G + .01f ), 0, root );"),
    (" Put( ARMCH, V3( -204f, -215.8f, G - .039f ), 130, root, .9f );", ""),   # no room for it beside the bed
    ('Put( "coffeetablea", V3( x, y, F + .02f ), 0, root ); Put( SOFA, V3( x, y - 1.45f, F ), 90, root );', 'Put( "coffeetablea", V3( x, y + .15f, F + .02f ), 90, root ); Put( SOFA, V3( x, y - 1.45f, F ), 90, root );'),
    ('Put( "fridge", V3( -207f, -230.4f, F ), 180, root ); Put( "fridge", V3( -207f, -231.4f, F ), 180, root );', 'Put( "fridge", V3( -206.4f, -230.4f, F ), 180, root ); Put( "fridge", V3( -206.4f, -231.4f, F ), 180, root );'),
])
edit("downtown.cs", [('Put( "modern_shelving_wall_a1", V3( -241.95f, -143.5f, F ), 0, root );', 'Put( "modern_shelving_wall_a1", V3( -241.95f, -144.5f, F ), 0, root );')])
edit("dt_apartments.cs", [
    ("P( DLAMP, 3.8f, .95f, z + .86f, 20 );", "P( DLAMP, 3.85f, 1.15f, z + .86f, 20 );"),
    ("P( LOCKERS, cx + .5f, -324.3f, cz + .1f, 0 );", "P( LOCKERS, cx + .5f, -324.55f, cz + .1f, 0 );"),
    ("2.6f + (s < 0 ? 1.6f : 1.4f), z,", "2.6f + (s < 0 ? fd ? .95f : 1.6f : 1.4f), z,"),   # the furnished flat has its fridge at the end of the row
    ('Kt( Pick( "tv" ), L - 4.72f, 3.3f, z, 0 );', 'Kt( Pick( "tv" ), L - 5.58f, 3.3f, z, 0 );'),
    ('P( "fridge", 24.4f, D - .85f, z, -90 );', 'P( "fridge", 26.5f, D - .85f, z, -90 );'), ('P( "wardrobe01", 33.5f, D - .85f, z, -90 );', 'P( "wardrobe01", 32.5f, D - .85f, z, -90 );'),
    ('string fitted = FitAll( "Downtown Apartments" );', """// screens, keyboards and table lamps go down onto the desk below them: the kit desks are lower than the old ones
int setDown = 0; foreach ( var r in home.Root.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ).ToArray() )
{
	var id = System.IO.Path.GetFileNameWithoutExtension( r.Model?.ResourcePath ?? "" ); if ( !(id is "computer_monitor_01" or "computer_keyboard" || id.StartsWith( "lamp_table" )) ) continue; var g = r.GameObject; float foot = r.Bounds.Mins.z; var c = r.Bounds.Center.WithZ( foot + 2 );
	var h = scene.Trace.Ray( c, c + Vector3.Down * 14 ).IgnoreGameObjectHierarchy( g ).Run(); if ( !h.Hit || h.StartedSolid ) continue; float gap = foot - h.EndPosition.z; if ( gap > .5f ) { g.WorldPosition += Vector3.Down * gap; setDown++; }
}
string fitted = $"{setDown} pieces set down on desks, " + FitAll( "Downtown Apartments" );"""),
])
