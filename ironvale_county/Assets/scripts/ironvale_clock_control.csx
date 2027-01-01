using Sandbox;
using System;

// The county's day and night in the hands of the host: day, night, an hour, stop and start, how long day and night last, blackout, back to normal.
// Everything goes through IronvaleTime below. It works on the host only, is no network call and knows no players: whoever calls it (the admin menu through ironvale_sguard.csx,
// a game mode, a button) has to check first who asked. Players cannot reach it from their own computers.

/// <summary>What the clock does now, the same on every computer. Written by IronvaleClockControl only. One object, because scripts may keep only readonly static fields.</summary>
public sealed class IronvaleTimeState
{
	public bool Custom, Stopped, Blackout;
	public double AnchorAt; public float AnchorHour = 12, DayMinutes = 32, NightMinutes = 16;
}

public static class IronvaleTime
{
	public static readonly IronvaleTimeState State = new IronvaleTimeState();

	/// <summary>Hour of the day, 0 to 24, on every computer.</summary>
	public static float HourAt( double now )
	{
		var s = State; if ( !s.Custom ) return IronvaleDayNight.HourAt( now ); if ( s.Stopped ) return s.AnchorHour;
		double day = s.DayMinutes * 60.0, all = day + s.NightMinutes * 60.0, t = (SecondOf( s.AnchorHour, s ) + now - s.AnchorAt) % all; if ( t < 0 ) t += all; return HourOf( t, s );
	}

	/// <summary>Seconds since sunrise at an hour, and back. Between sunrise and sunset the clock runs at the day's speed, otherwise at the night's.</summary>
	static double SecondOf( float h, IronvaleTimeState s )
	{
		float up = IronvaleData.Sunrise, down = IronvaleData.Sunset; if ( h >= up && h < down ) return (h - up) / (down - up) * s.DayMinutes * 60.0; return s.DayMinutes * 60.0 + (h - down + 24) % 24 / (24 - down + up) * s.NightMinutes * 60.0;
	}
	static float HourOf( double t, IronvaleTimeState s )
	{
		float up = IronvaleData.Sunrise, down = IronvaleData.Sunset; double day = s.DayMinutes * 60.0; return t < day ? up + (float)(t / day) * (down - up) : (down + (float)((t - day) / (s.NightMinutes * 60.0)) * (24 - down + up)) % 24;
	}

	// ------------------------------------------------------------------ for the host. Each returns "" when it is done, otherwise the reason why not.
	public static float Hour() => HourAt( IronvaleClock.Now() );
	/// <summary>"14:30"</summary>
	public static string Shown() { int m = (int)(Hour() * 60 + .5f) % 1440; return $"{m / 60}:{m % 60:00}"; }
	/// <summary>Noon, or half past ten at night. A stopped clock stays stopped at the new hour.</summary>
	public static string Day() => SetHour( 12 );
	public static string Night() => SetHour( 22.5f );
	public static string SetHour( float hour )
	{
		if ( !float.IsFinite( hour ) || hour < 0 || hour > 24 ) return "The hour goes from 0 to 24"; var c = Control(); if ( c is null ) return Missing; c.Set( hour % 24, c.Stopped, c.DayMinutes, c.NightMinutes ); return "";
	}
	public static string Stop() { var c = Control(); if ( c is null ) return Missing; if ( c.Stopped ) return "The clock stands already"; c.Set( Hour(), true, c.DayMinutes, c.NightMinutes ); return ""; }
	public static string Start() { var c = Control(); if ( c is null ) return Missing; if ( !c.Stopped ) return "The clock is running"; c.Set( Hour(), false, c.DayMinutes, c.NightMinutes ); return ""; }
	/// <summary>How many real minutes the light and the dark part of a day last. The hour stays what it is now.</summary>
	public static string SetLengths( float dayMinutes, float nightMinutes )
	{
		if ( !Fits( dayMinutes ) || !Fits( nightMinutes ) ) return "A day or a night lasts from 1 to 720 minutes"; var c = Control(); if ( c is null ) return Missing; c.Set( Hour(), c.Stopped, dayMinutes, nightMinutes ); return "";
	}
	public static string SetDayLength( float minutes ) { var c = Control(); return c is null ? Missing : SetLengths( minutes, c.NightMinutes ); }
	public static string SetNightLength( float minutes ) { var c = Control(); return c is null ? Missing : SetLengths( c.DayMinutes, minutes ); }
	/// <summary>All lamps, signs and lit windows out, except in tunnels, underground, hospital, police and fire house, which have power of their own.</summary>
	public static string SetBlackout( bool dark ) { var c = Control(); if ( c is null ) return Missing; c.Blackout = dark; return ""; }
	/// <summary>The map's own clock again: 32 minutes of day, 16 of night, the lights on.</summary>
	public static string Normal() { var c = Control(); if ( c is null ) return Missing; c.Back(); return ""; }

	const string Missing = "Only the host of a game on Ironvale County can do that";
	static bool Fits( float m ) => float.IsFinite( m ) && m >= 1 && m <= 720;
	static IronvaleClockControl Control() { if ( !Networking.IsHost ) return null; var s = Game.ActiveScene; if ( !s.IsValid() ) return null; foreach ( var c in s.GetAllComponents<IronvaleClockControl>() ) return c; return null; }
}

/// <summary>Carries the settings of the clock from the host to everybody, late joiners included. One object "Clock Control" (tools/clock_control.cs), NetworkMode Object.</summary>
[Title( "Ironvale Clock Control" ), Category( "Ironvale" ), Icon( "schedule" )]
public sealed class IronvaleClockControl : Component
{
	[Sync( SyncFlags.FromHost )] public bool Custom { get; set; }
	[Sync( SyncFlags.FromHost )] public bool Stopped { get; set; }
	[Sync( SyncFlags.FromHost )] public bool Blackout { get; set; }
	[Sync( SyncFlags.FromHost )] public double AnchorAt { get; set; }
	[Sync( SyncFlags.FromHost )] public float AnchorHour { get; set; } = 12;
	[Sync( SyncFlags.FromHost )] public float DayMinutes { get; set; } = 32;
	[Sync( SyncFlags.FromHost )] public float NightMinutes { get; set; } = 16;

	protected override void OnEnabled() => Tell();
	protected override void OnUpdate() => Tell();
	protected override void OnDisabled() { var s = IronvaleTime.State; s.Custom = s.Stopped = s.Blackout = false; }

	public void Set( float hour, bool stopped, float day, float night ) { AnchorHour = hour; AnchorAt = IronvaleClock.Now(); Stopped = stopped; DayMinutes = day; NightMinutes = night; Custom = true; Tell(); }
	public void Back() { Custom = Stopped = Blackout = false; DayMinutes = 32; NightMinutes = 16; Tell(); }

	void Tell()
	{
		var s = IronvaleTime.State; s.Custom = Custom; s.Stopped = Stopped; s.Blackout = Blackout; s.AnchorAt = AnchorAt; s.AnchorHour = AnchorHour; s.DayMinutes = MathF.Max( 1, DayMinutes ); s.NightMinutes = MathF.Max( 1, NightMinutes );
	}
}
