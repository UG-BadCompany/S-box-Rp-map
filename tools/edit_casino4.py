"""One-time change of casino.cs to the Meridian kit (kit_casino4.py). Works from backups/20261230_next/casino.cs, so it may run again: python edit_casino4.py"""
from pathlib import Path
R = Path(__file__).resolve().parents[1]; s = (R / "backups/20261230_next/casino.cs").read_bytes().decode("utf-8")


def sub(old, new, n=1):
    global s
    if s.count(old) != n: raise SystemExit(f"found {s.count(old)} times: {old[:120]}")
    s = s.replace(old, new)


def cut(start, end, new=""):   # from start up to and with end
    global s
    if s.count(start) != 1: raise SystemExit(f"found {s.count(start)} times: {start[:120]}")
    i = s.index(start); j = s.index(end, i) + len(end); s = s[:i] + new + s[j:]


# --- rooms: the coffered ceilings are models; a plain ceiling closes the room above them
sub('F, CH, hallW, CARPET, "base", PLAIN, "ceilnight" ); Trim( "Hall", 11.2f, 37.6f, 9.5f, 39.85f, F, CH, 1.1f, "walnut" );', 'F, CH, hallW, CARPET, "base", null, null ); B( "ceilnight" ); Un( PLAIN, 11.2f, 37.6f, 9.5f, 39.85f, CH + .55f ); Trim( "Hall", 11.2f, 37.6f, 9.5f, 39.85f, F, CH, 1.1f, "walnut", false );')
sub('F, CG, highW, CARPET, "base", EMBOSS, "ivory" ); Trim( "High room", 17.2f, 37.6f, .4f, 9.3f, F, CG, 1.1f, "walnut" );', 'F, CG, highW, CARPET, "base", null, null ); B( "ceilnight" ); Un( PLAIN, 17.2f, 37.6f, .4f, 9.3f, CG + .30f ); Trim( "High room", 17.2f, 37.6f, .4f, 9.3f, F, CG, 1.1f, "walnut", false );')
# --- lobby
sub('K( "light_chandelier_rings", 10.15f, 49.85f, CG, 0 );', 'K( "ceiling_meridian_lobby", 10.15f, 49.85f, CG - .135f, 0, null, false ); K( "chandelier_meridian_grand", 10.15f, 49.85f, CG - .01f, 0, null, false ); K( "floor_meridian_compass", 10.15f, 49.85f, F, 0, null, false ); K( "portal_meridian_casino", 16.6f, 40.15f, F, 180 ); K( "cage_meridian_lobby", 9.02f, 44.1f, F, 180 ); K( "wallpanel_meridian_low", 20f, 52.75f, F + 1.16f, 270 ); K( "wallpanel_meridian_low", .4f, 52.75f, F + 1.16f, 90 );')
sub(' K( "board_name_cashier", 9.02f, 44.1f, F + 2.50f, 180 );', '')
sub('K( "stanchion_rope", 8.95f, 46.0f, F, 90 ); K( "stanchion_rope", 11.5f, 46.0f, F, 90 ); K( "stanchion_rope", 6.55f, 45.85f, F, 90, "navy" );', 'foreach ( float x in new[] { 6.55f, 9.02f, 11.5f } ) K( "stanchion_meridian_velvet", x, 45.95f, F, 90 );')
sub('K( "rug_border", 9.5f, 53.2f,', 'K( "rug_border", 9.5f, 53.75f,'); sub('(.42f, 52f, V3( 1, 0, 0 )), ', '')
sub('Text( "GAMING HALL", P( 16.6f, 40.18f, F + 3.95f ), V3( 0, 1, 0 ), .24f, goldInk, "Georgia" ); ', '')
# --- lounge
sub('foreach ( var (a, b, y) in new[] { (21f, 37f, 41f), (21f, 37f, 47f), (24.4f, 37f, 48.8f), (27.4f, 31.6f, 54.9f) } )', 'K( "bar_meridian_canopy", 23.6f, 51.9f, F + 3.10f, 90 ); K( "ceiling_meridian_stars", 31.2f, 47.6f, CG, 0, null, false ); foreach ( var (a, b, y) in new[] { (21f, 37f, 41f), (27.4f, 31.6f, 54.9f) } )')
# --- hall
cut('string[] shade = {', 'int n = 0;', 'string[] shade = { "chandelier_meridian_drum", "chandelier_meridian_long", "chandelier_meridian_halo" }; int n = 0;')
sub('K( shade[n % 3], x, y, CH, 0, tone[(n++ / 2) % 3], false );', 'K( shade[n++ % 3], x, y, CH, 0, null, false );')
sub('Place( "cashier", 23.1f, 39.05f, 270, 5, "no" );', 'Place( "cashier", 23.1f, 39.05f, 270, 2.78f, "no" );')
sub('K( x < 30 ? "light_gaming_long" : "light_gaming_trio", x, y, CG, 0, "green", false );', 'K( x < 30 ? "chandelier_meridian_long" : "chandelier_meridian_drum", x, y, CG, 0, null, false );')
sub('(18.3f, 28.8f, "column_square_hall", "dark"), (30.5f, 28.8f, "column_square_hall", "dark"), (18.3f, 13.4f, "column_round_hall", "dark"), (30.5f, 13.4f, "column_round_hall", "dark")', '(18.3f, 28.8f, "column_meridian_onyx", "gold"), (30.5f, 28.8f, "column_meridian_onyx", "gold"), (18.3f, 13.4f, "column_meridian_palm", "gold"), (30.5f, 13.4f, "column_meridian_palm", "gold")')
cut('\tB( "cove" ); foreach ( var (x0, x1) in new[] { (11.8f, 17.6f)', 'CH - .008f ); }\r\n' if '\r\n' in s else 'CH - .008f ); }\n', '''		// the coffered ceiling, one model per bay between the beams; undersides of the ribs at CH, so the free height stays 5.00 m
		void C4( string id, float x, float y, float yaw = 0 ) => K( id, x, y, CH, yaw, null, false );
		C4( "ceiling_meridian_corner_s", 14.615f, 11.315f ); C4( "ceiling_meridian_mid_s", 24.4f, 11.315f ); C4( "ceiling_meridian_corner_s_b", 34.185f, 11.315f ); C4( "ceiling_meridian_side", 14.615f, 21.1f ); C4( "ceiling_meridian_side", 34.185f, 21.1f, 180 ); C4( "ceiling_meridian_end", 24.4f, 16.147f ); C4( "ceiling_meridian_end", 24.4f, 26.053f );
		C4( "ceiling_meridian_flank", 19.736f, 21.1f ); C4( "ceiling_meridian_flank", 29.064f, 21.1f ); C4( "ceiling_meridian_dome", 24.4f, 21.1f ); C4( "ceiling_meridian_corner_n", 14.615f, 34.46f ); C4( "ceiling_meridian_mid_n", 24.4f, 34.46f ); C4( "ceiling_meridian_corner_n_b", 34.185f, 34.46f ); C4( "ceiling_meridian_beams", 24.4f, 24.675f );
		K( "chandelier_meridian_grand", 24.4f, 21.1f, CH + .38f, 0, null, false ); K( "statue_meridian_sphere", 24.4f, 21.1f, F, 0 ); foreach ( float x in new[] { 19.9f, 28.9f } ) K( "sign_meridian_slots", x, 33.1f, CH, 0 ); K( "sign_meridian_tables", 24.4f, 28.8f, CH - .392f, 0 );
		K( "portal_meridian_hall", 16.6f, 39.85f, F, 0 ); K( "portal_meridian_lounge", 30f, 39.85f, F, 0 ); K( "cage_meridian_front", 23.1f, 39.85f, F, 0 ); K( "stage_meridian_wheel", 23f, 9.5f, F, 180 ); K( "portal_meridian_high", 31.5f, 9.5f, F, 180 );
		const float DZ = F + 1.16f; K( "wallpanel_meridian_pair", 37.6f, 13f, DZ, 270 ); K( "wallpanel_meridian_four", 37.6f, 25.4f, DZ, 270 ); K( "wallpanel_meridian_pair", 37.6f, 35f, DZ, 270 ); K( "wallpanel_meridian_lattice", 11.2f, 14.85f, DZ, 90 ); K( "wallpanel_meridian_pair", 11.2f, 23.9f, DZ, 90 ); K( "wallpanel_meridian_one", 11.2f, 35.3f, DZ, 90 );
		K( "wallpanel_meridian_lattice", 18.4f, 9.5f, DZ, 180 ); K( "wallpanel_meridian_one", 27.5f, 9.5f, DZ, 180 ); K( "wallpanel_meridian_lattice", 35.6f, 9.5f, DZ, 180 ); K( "wallpanel_meridian_lattice", 35.95f, 39.85f, DZ, 0 );
		// red runners from both entrances past the cage and down to the tables
		var run = new[] { (12.4f, 36.6f, 36.95f, 38.25f), (15.3f, 17.9f, 38.2f, 39.8f), (28.7f, 31.3f, 38.2f, 39.8f), (19.0f, 21.4f, 28.7f, 37f), (27.4f, 29.8f, 28.7f, 37f), (19.0f, 29.8f, 27.8f, 28.9f) };
		B( "markgold" ); foreach ( var (a, b, c, d) in run ) Tp( PLAIN, a, b, c, d, F + .0025f ); B( "mark" ); foreach ( var (a, b, c, d) in run ) Tp( FABRIC, a + .06f, b - .06f, c + .06f, d - .06f, F + .005f );
		foreach ( var (x, y, r, p) in new[] { (23f, 13.0f, 9f, 1.2f), (24.4f, 21.2f, 10f, 1.1f), (23.1f, 36.9f, 9f, 1.1f), (24.4f, 29.6f, 10f, 1.0f) } ) LampAt( OX + x, OY + y, F + 3.2f, r, p );
''')
sub('K( "lectern_timber", 24.4f, 21.3f, F, 180 ); foreach ( float y in new[] { 13f, 21.4f, 26f, 32.6f } ) WallLight( "light_wall_half", P( 37.58f, y, F + 2.3f ), V3( -1, 0, 0 ), "bronze" ); foreach ( float y in new[] { 14.8f, 24.2f, 34.6f } ) WallLight( "light_wall_half", P( 11.22f, y, F + 2.3f ), V3( 1, 0, 0 ), "bronze" );', 'K( "lectern_timber", 22.3f, 21.3f, F, 180 );')
cut('foreach ( var (y, k, v) in new[] { (15.0f, "painting_gilt", "fans")', 'K( k, 11.21f, y, F, 90, v ); ')
sub('Text( "HIGH TABLES", P( 31.5f, 9.515f, F + 3.25f ), V3( 0, 1, 0 ), .24f, goldInk, "Georgia" ); ', '')
sub(' Text( "GRAND WHEEL", P( 23f, 9.515f, F + 3.6f ), V3( 0, 1, 0 ), .30f, goldInk, "Georgia" ); Text( "EXIT", P( 16.6f, 39.835f, F + 3.85f ), V3( 0, -1, 0 ), .16f, new Color( .45f, 1f, .6f ) ); Text( "LOUNGE", P( 30f, 39.835f, F + 3.9f ), V3( 0, -1, 0 ), .24f, goldInk, "Georgia" );', '')
# --- high-roller room
sub('K( "painting_gilt", 37.59f, 4.6f, F, 270, "city" );', 'K( "ceiling_meridian_high", 27.4f, 4.85f, CG, 0, null, false ); K( "wallpanel_meridian_low_one", 37.6f, 4.85f, F + 1.16f, 270 ); K( "wallpanel_meridian_low_one", 27.6f, 9.3f, F + 1.16f, 0 );')
sub('(27f, 9.28f, 0f, -1f)', '(24.8f, 9.28f, 0f, -1f)')
sub(' B( "cove" ); Un( EMIT, 18f, 37f, .9f, .96f, CG - .008f ); Un( EMIT, 18f, 37f, 8.74f, 8.8f, CG - .008f );', '')
# ================ second round: notes of the lead, lobby, lounge and high-roller room in the style of the hall
sub('string fitted = FitAll( "Casino" );', 'string fitted = FitAll( "Casino" );')
sub('var root = Root( "Casino" );', 'const string SHEETLIT = "materials/ironvale_kit/kit_casino_mer_lit.vmat", SHEETGLOW = "materials/ironvale_kit/kit_casino_mer_glow.vmat", GILT = "materials/ironvale_kit/kit_casino_mer_gold.vmat"; await Mats( SHEETLIT, SHEETGLOW, GILT );   // the sheet of kit_casino4.py\nvar root = Root( "Casino" );')
sub('void Outer( string b,', '''// Lower wall in the style of the kit: gilded skirting with a thin light line, lacquer fields in gilded frames, gilded cap. cell = tone of the sheet; skip = lengths covered by portals and bars (local metres of the building).
void Dado( string b, float x0, float x1, float y0, float y1, string cell, params (char side, float a, float b)[] skip )
{
	bld = b; float cu = cell switch { "burgundy" => 288, "black" => 352, "emerald" => 608, "night" => 736, _ => 992 };
	foreach ( var (side, f, L, ops) in new[] { ('S', Fl( x1, y0, 0, 1 ), x1 - x0, Cut( true, y0, x0, x1, true, F, F + 3 )), ('N', Fl( x0, y1, 0, -1 ), x1 - x0, Cut( true, y1, x0, x1, false, F, F + 3 )), ('W', Fl( x0, y0, 1, 0 ), y1 - y0, Cut( false, x0, y0, y1, false, F, F + 3 )), ('E', Fl( x1, y1, -1, 0 ), y1 - y0, Cut( false, x1, y0, y1, true, F, F + 3 )) } )
	{
		float Loc( float v ) => side switch { 'S' => x1 - v, 'N' => v - x0, 'W' => v - y0, _ => y1 - v };
		var gaps = ops.Where( o => o.Item3 < F + 1f ).Select( o => (a: o.Item1 - .10f, b: o.Item2 + .10f) ).Concat( skip.Where( q => q.side == side ).Select( q => (a: MathF.Min( Loc( q.a ), Loc( q.b ) ), b: MathF.Max( Loc( q.a ), Loc( q.b ) )) ) ).OrderBy( q => q.a ).Append( (a: L, b: L) ); float at = 0;
		foreach ( var q in gaps )
		{
			float s = at, e = q.a; at = MathF.Max( at, q.b ); if ( e - s < .3f ) continue;
			B( "mergold" ); OF( f, GILT, s, e, 0, .045f, F + .005f, F + .15f ); OF( f, GILT, s, e, 0, .042f, F + 1.05f, F + 1.15f );
			B( "merglow" ); Face( SHEETGLOW, new[] { At( f, s, .044f, F + .151f ), At( f, e, .044f, F + .151f ), At( f, e, .022f, F + .185f ), At( f, s, .022f, F + .185f ) }, new[] { new Vector2( 0, 238 ), new Vector2( 512, 238 ), new Vector2( 512, 210 ), new Vector2( 0, 210 ) }.Select( v => v / 1024 ).ToArray() );
			int n = Math.Max( 1, (int)MathF.Round( (e - s) / 1.3f ) ); float w = (e - s) / n;
			for ( int i = 0; i < n; i++ )
			{
				float a = s + i * w + .07f, c = s + (i + 1) * w - .07f, lo = F + .27f, hi = F + .97f; if ( c - a < .12f ) continue; B( "mergold" ); OF( f, GILT, a, c, 0, .032f, lo, lo + .028f ); OF( f, GILT, a, c, 0, .032f, hi - .028f, hi ); OF( f, GILT, a, a + .028f, 0, .030f, lo + .028f, hi - .028f ); OF( f, GILT, c - .028f, c, 0, .030f, lo + .028f, hi - .028f );
				B( "merlit" ); Face( SHEETLIT, new[] { At( f, a + .028f, .012f, lo + .028f ), At( f, c - .028f, .012f, lo + .028f ), At( f, c - .028f, .012f, hi - .028f ), At( f, a + .028f, .012f, hi - .028f ) }, new[] { new Vector2( cu - 9, 489 ), new Vector2( cu + 9, 489 ), new Vector2( cu + 9, 471 ), new Vector2( cu - 9, 471 ) }.Select( v => v / 1024 ).ToArray() );
			}
		}
	}
}
void Outer( string b,''')
sub('styles["champ"] =', 'styles["mergold"] = styles["merlit"] = styles["merglow"] = (Color.White, 0, false); styles["champ"] =')
sub('part[1] is not ("glass" or', 'part[1] is not ("mergold" or "merlit" or "merglow" or "glass" or')
# hall
sub('K( "chandelier_meridian_grand", 24.4f, 21.1f, CH + .38f, 0, null, false ); K( "statue_meridian_sphere", 24.4f, 21.1f, F, 0 );', 'Stretch( K( "chandelier_meridian_grand", 24.4f, 21.1f, CH + .38f, 0, null, false ), 1, 1, .85f ); Stretch( K( "statue_meridian_sphere", 24.4f, 21.1f, F, 0 ), .94f, .94f, .94f );')
sub('K( "lectern_timber", 22.3f, 21.3f, F, 180 );', '''K( "stand_meridian_host", 22.3f, 21.3f, F, 270 ); K( "window_meridian_watch", 11.2f, 30.4f, F + 1.05f, 90 ); Dado( "Hall", 11.2f, 37.6f, 9.5f, 39.85f, "burgundy", ('S', 20.5f, 25.5f), ('S', 29.4f, 33.6f), ('N', 13.1f, 34.35f) );''')
sub('K( "bin_hooded", x, y, F, x < 20 ? 90 : 270, "black" );', 'K( "bin_meridian_gold", x < 20 ? 11.5f : 37.3f, x < 20 ? 27.4f : 19.0f, F, 0 );')
sub(' Quad( GLASS, P( 11.1f, 28.6f, F + 1.05f ), P( 11.1f, 32.2f, F + 1.05f ), P( 11.1f, 32.2f, F + 2.45f ), P( 11.1f, 28.6f, F + 2.45f ) );', '')
# lobby
sub('K( "ceiling_meridian_lobby", 10.15f, 49.85f, CG - .135f, 0, null, false ); K( "chandelier_meridian_grand", 10.15f, 49.85f, CG - .01f, 0, null, false );', '''K( "ceiling_meridian_lobby", 10.2f, 47.875f, CG - .135f, 0, null, false ); Stretch( K( "chandelier_meridian_grand", 10.15f, 49.85f, CG - .01f, 0, null, false ), .9f, .9f, .80f ); Dado( "Lobby", .4f, 20f, 44.1f, 55.6f, "burgundy" ); K( "wallpanel_meridian_low_one", 6.1f, 55.6f, F + 1.16f, 0 ); K( "wallpanel_meridian_low_one", 13.3f, 55.6f, F + 1.16f, 0 );''')
cut('\t\tB( "cove" ); foreach ( var (a, b) in new[] { (.7f, 5.8f), (6.8f, 13.5f)' if s.count('\t\tB( "cove" ); foreach ( var (a, b) in new[] { (.7f, 5.8f), (6.8f, 13.5f)') else '\tB( "cove" ); foreach ( var (a, b) in new[] { (.7f, 5.8f), (6.8f, 13.5f)', 'CG - .01f ); }')
# lounge
sub('K( "painting_gilt", 37.59f, 45.8f, F, 270, "fans" );', '''foreach ( float y in new[] { 45.8f, 51.0f } ) if ( y < 50 ) K( "wallpanel_meridian_blue", 37.6f, y, F + 1.16f, 270 ); K( "wallpanel_meridian_blue", 29.6f, 55.6f, F + 1.16f, 0 ); Dado( "Lounge", 20.2f, 37.6f, 40.15f, 48f, "night" ); Dado( "Lounge", 23.6f, 37.6f, 48f, 55.6f, "night", ('W', 48f, 55.6f), ('S', 23.6f, 37.6f), ('N', 31.9f, 37.6f), ('E', 51.6f, 55.6f) );''')
sub('(37.58f, 42.6f, V3( -1, 0, 0 )), (37.58f, 49f, V3( -1, 0, 0 )), (29.4f, 55.58f, V3( 0, -1, 0 ))', '(37.58f, 42.6f, V3( -1, 0, 0 )), (37.58f, 49f, V3( -1, 0, 0 ))')
# high-roller room
sub('K( "painting_gilt", 30.0f, .41f, F, 180, "lake" );', 'K( "wallpanel_meridian_low_one", 31.0f, .4f, F + 1.16f, 180 );'); sub('K( "mirror_arch", 24.4f, .41f, F, 180, "brass" );', '''K( "wallpanel_meridian_low_one", 24.5f, .4f, F + 1.16f, 180 ); Dado( "High room", 17.2f, 37.6f, .4f, 9.3f, "emerald", ('W', 1.1f, 4.5f) );''')
sub('(27f, .42f, 0f, 1f), ', '(27.6f, .42f, 0f, 1f), ')
(R / "tools/casino.cs").write_bytes(s.encode("utf-8")); print("casino.cs written", len(s))
