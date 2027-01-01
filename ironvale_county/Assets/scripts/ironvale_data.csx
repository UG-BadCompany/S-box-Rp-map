using Sandbox;
using System;

// Ironvale County: every number of the living systems in one place (traffic lights, day and night, lamps, theatre).
// The scripts ironvale_signals, ironvale_daynight and ironvale_theater read this file. Positions are metres: x east, y north.

/// <summary>The clock all systems share. Same for every player; the host corrects a computer whose own clock is wrong (see IronvaleTheater).</summary>
public static class IronvaleClock
{
	public static readonly IronvaleClockState State = new IronvaleClockState();	// scripts may not have changeable static fields, a readonly object may change inside
	public static double Now() => State.Frozen >= 0 ? State.Frozen : RealTime.GlobalNow + State.Offset;
}

public sealed class IronvaleClockState
{
	/// <summary>Seconds to add to this computer's clock to get the host's clock.</summary>
	public double Offset;
	/// <summary>Set by the editor preview only: a fixed time instead of the running clock. Negative means running.</summary>
	public double Frozen = -1;
	/// <summary>Written by IronvaleTheater, read by IronvaleDayNight: a film is on (the same for everybody), this computer's player sits in the hall, and where the hall is.</summary>
	public bool Film, InHall;
	public Vector3 HallMins, HallMaxs;
}
public static class IronvaleData
{
	// ------------------------------------------------------------------ traffic lights
	/// <summary>City driving speed for the green wave: the 25 mph of the signs, in metres per second.</summary>
	public const float WaveSpeed = 11.18f;

	/// <summary>One cycle in seconds, the same at every junction. Phase lengths in order; the sum is the cycle.
	/// 0 avenue green, 1 avenue yellow, 2 all red, 3 street green, 4 street yellow, 5 all red, 6 walk (all traffic red), 7 flashing hand (all traffic red), 8 all red.
	/// People have a phase of their own, so nobody ever walks against moving cars, turning ones included.</summary>
	public static readonly float[] Phases = { 22f, 3.5f, 1.5f, 18f, 3.5f, 1.5f, 7f, 12f, 3f };
	public const float Cycle = 72f;

	/// <summary>Signalled junctions. Offset = seconds by which the cycle starts later than at Granite Street.
	/// Along Civic Avenue it is the distance northwards divided by WaveSpeed, along Foundry Street the distance eastwards: a car that keeps 25 mph north or east meets green every time.</summary>
	public static readonly IronvaleJunction[] Junctions =
	{
		new IronvaleJunction( "Civic Avenue / Granite Street",   -330f, -390f,  0.0f ),
		new IronvaleJunction( "Civic Avenue / Market Street",    -330f, -290f,  8.9f ),
		new IronvaleJunction( "Civic Avenue / Foundry Street",   -330f, -190f, 17.9f ),
		new IronvaleJunction( "Civic Avenue / Canal Street",     -330f,  -90f, 26.8f ),
		new IronvaleJunction( "Civic Avenue / Depot Street",     -330f,   10f, 35.8f ),
		new IronvaleJunction( "Mill Avenue / Foundry Street",    -530.4f, -252.8f, 70.6f ),	// 72 - 1.4: 216 m of road before Civic Avenue
		new IronvaleJunction( "Capitol Avenue / Foundry Street", -430f, -222f,  8.5f ),
		new IronvaleJunction( "Union Avenue / Foundry Street",   -228f, -180f, 27.1f ),
		new IronvaleJunction( "Exchange Avenue / Foundry Street",-130f, -180f, 35.8f ),
	};

	// ------------------------------------------------------------------ day and night
	/// <summary>Length of a whole day in real seconds: 48 minutes.</summary>
	public const float DayLength = 2880f;
	/// <summary>Sunrise and sunset on the map's own clock, and the share of the day between them: 2/3 is 32 minutes of day and 16 of night.</summary>
	public const float Sunrise = 6f, Sunset = 20f, DayShare = 2f / 3f;
	/// <summary>Highest sun over the southern horizon, and highest moon, in degrees.</summary>
	public const float NoonHeight = 56f, MoonHeight = 48f;

	/// <summary>How the light changes with the height of the sun in degrees: sunlight, ambient light, fog, tint of the sky picture. The last row is the map's old fixed daylight. Values between two rows are mixed. The fog has the colour of the sky just above the horizon (x 0.8), so that the far sea ends without a line.</summary>
	public static readonly IronvaleSkyStep[] SkySteps =
	{
		new IronvaleSkyStep( -8f, new Color( 0f,    0f,    0f ),    new Color( .060f, .074f, .118f ), new Color( .095f, .14f, .195f, .8f ), new Color( .018f, .022f, .04f ) ),
		new IronvaleSkyStep( -4f, new Color( .10f,  .045f, .05f ),  new Color( .085f, .085f, .120f ), new Color( .09f, .09f, .15f, .8f ), new Color( .15f, .11f, .16f ) ),
		new IronvaleSkyStep(  0f, new Color( .75f,  .33f,  .15f ),  new Color( .20f,  .18f,  .20f ),  new Color( .40f, .31f, .27f, .8f ), new Color( .66f, .40f, .30f ) ),
		new IronvaleSkyStep(  6f, new Color( 1.25f, .82f,  .50f ),  new Color( .34f,  .34f,  .36f ),  new Color( .60f, .63f, .59f, .8f ), new Color( .95f, .76f, .60f ) ),
		new IronvaleSkyStep( 18f, new Color( 1.5f,  1.32f, 1.08f ), new Color( .46f,  .49f,  .52f ),  new Color( .65f, .85f, .97f, .8f ), new Color( 1f, .97f, .93f ) ),
		new IronvaleSkyStep( 40f, new Color( 1.6f,  1.488f, 1.312f ), new Color( .5f, .54f,  .58f ),  new Color( .67f, .89f, 1.05f, .8f ), new Color( 1f, 1f, 1f ) ),
	};
	/// <summary>Moonlight: enough to find the way, not enough to read by.</summary>
	/// <summary>Colour of the water at night. The engine's starry sky is not mirrored in it; its own green would be all that is left.</summary>
	public static readonly Color NightWater = new Color( .012f, .030f, .055f );
	public static readonly Color Moon = new Color( .080f, .105f, .170f );

	// ------------------------------------------------------------------ lamps
	/// <summary>Never more live lights than this, nearest first. A lamp farther away than MaxLampRange metres is switched off (its glass still glows).</summary>
	public const int MaxLiveLamps = 64;
	/// <summary>How much brighter lamps in rooms are at night than by day, when the daylight adds to them. Set by eye in Sandbox, whose picture has more contrast than the plain engine.</summary>
	public static float NightGain( string kind ) { if ( kind == "always" ) return 3f; if ( kind == "home" || kind == "shop" || kind == "office" || kind == "venue" ) return 1.7f; return 1f; }
	public const float MaxLampRange = 95f;
	/// <summary>Small lights of single rooms (tools/lamp_add.cs) have a limit and a range of their own, so that a house full of flats never takes the light from the street. Another floor counts as 2.5 times as far.</summary>
	public const int MaxRoomLamps = 24;
	public const float RoomLampRange = 34f;

	/// <summary>Share of the rooms of homes and of painted windows that stay dark all evening: nobody is in every room.</summary>
	public const float DarkRooms = .38f;

	/// <summary>When lamps burn, on the map's own clock. from/to: hours, each spread by up to spread hours (0.1 h is 12 real seconds by day, 10 by night).
	/// late: share of lamps that stay on all night. day: share that burns by day as well. weight below 1: preferred when live lamps are limited.
	/// boost: brightness against the value in the map, which was set for looks in daylight.</summary>
	public static readonly IronvaleLampSort[] Kinds =
	{
		new IronvaleLampSort( "always",  0f,    24f,   0f,   1f,    1f,    1.0f, 1f ),	// tunnels, underground, mine, caves, windowless rooms, hospital, police, fire house
		new IronvaleLampSort( "street",  19.7f,  6.4f, .5f,  1f,    0f,    0.6f, 3.6f ),	// street lamps, squares, car parks
		new IronvaleLampSort( "neon",    19.4f,  1.5f, .8f,  .25f,  0f,    0.8f, 3f ),	// neon, shop signs, strings of lights, the pier
		new IronvaleLampSort( "home",    18.8f, 23.2f, 2.6f, .06f,  .12f,  1.1f, 2f ),	// rooms of homes and hotels: each room has its own habit
		new IronvaleLampSort( "shop",     7.5f, 21.0f, 1.0f, .18f,  0f,    1.0f, 2f ),	// shops, bars by day, workshops
		new IronvaleLampSort( "office",   7.0f, 19.5f, 1.6f, .10f,  0f,    1.1f, 2f ),	// offices, halls, public buildings
		new IronvaleLampSort( "venue",   16.0f,  2.5f, .8f,  .12f,  .3f,   1.0f, 2f ),	// theatre, club, pubs, hotel lobby
		new IronvaleLampSort( "porch",   19.6f, 23.8f, 1.6f, .35f,  0f,    0.8f, 4f ),	// porch and yard lamps in town
		new IronvaleLampSort( "garden",  19.6f,  0.5f, 1.0f, .25f,  0f,    0.8f, 4f ),	// low garden and path lights
		new IronvaleLampSort( "works",   19.6f,  6.4f, .6f,  1f,    0f,    0.8f, 7f ),	// flood lights in yards
		new IronvaleLampSort( "rural",   19.8f, 22.6f, 1.4f, .10f,  0f,    1.0f, 3f ),	// farm, lake, desert, forest: a porch light, a lantern, a camp fire
		new IronvaleLampSort( "window",  18.9f, 23.4f, 3.2f, .07f,  0f,    1.0f, 1f ),	// lit window panes of rooms nobody can enter
		new IronvaleLampSort( "beacon",  19.3f,  6.7f, .2f,  1f,    0f,    1.0f, 1f ),	// red lamps on roofs, lighthouse
	};

	// ------------------------------------------------------------------ theatre
	/// <summary>The only page the cinema ever opens: YouTube's own watch page, with the id of a video and the second it starts at.</summary>
	public const string WatchPage = "https://www.youtube.com/watch?v=";
	/// <summary>Seconds the page of a late guest skips. 0, because everybody's page needs the same time to load; with 3 late guests were 2.75 s ahead (measured 30 Dec 2026 by comparing pictures).</summary>
	public const int PageLead = 0;
}

public sealed class IronvaleJunction
{
	public string Name; public float X, Y, Offset;
	public IronvaleJunction( string name, float x, float y, float offset ) { Name = name; X = x; Y = y; Offset = offset; }
}

public sealed class IronvaleSkyStep
{
	public float Height; public Color Sun, Ambient, Fog, Dome;
	public IronvaleSkyStep( float height, Color sun, Color ambient, Color fog, Color dome ) { Height = height; Sun = sun; Ambient = ambient; Fog = fog; Dome = dome; }
}

public sealed class IronvaleLampSort
{
	public string Name; public float From, To, Spread, Late, Day, Weight, Boost;
	public IronvaleLampSort( string name, float from, float to, float spread, float late, float day, float weight, float boost ) { Name = name; From = from; To = to; Spread = spread; Late = late; Day = day; Weight = weight; Boost = boost; }
}