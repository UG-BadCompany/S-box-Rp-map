using System;
using Sandbox;

/// <summary>The map's day and night in the admin menu S&amp;Guard (Workshop 3866200373), under the heading "Ironvale". S&amp;Guard finds this class by itself; its host checks rank, permission and values before anything here runs.
/// On a server without S&amp;Guard the type SgPack does not exist: the engine then leaves out this one file, with a line in the console, and the map's other scripts run as always (tried 30 Dec 2026 in both orders of loading).
/// That is why nothing else may stand in this file, and why no other script may name IronvalePack.</summary>
public sealed class IronvalePack : SgPack
{
	public override string Title => "Ironvale";
	public override string Icon => "schedule";

	public override void Add( SgWords w )
	{
		w.Command( "day", "Makes it noon.", "admin", x => Did( x, IronvaleTime.Day(), "made it day" ) ).With( "light_mode" );
		w.Command( "night", "Makes it half past ten at night.", "admin", x => Did( x, IronvaleTime.Night(), "made it night" ) ).With( "dark_mode" );
		w.Command( "hour <hour: number 0..24>", "Sets the hour. 13.5 is half past one in the afternoon.", "admin", x => Did( x, IronvaleTime.SetHour( x.Number( "hour" ) ), "set the clock to {hour}" ) ).With( "schedule" );
		w.Command( "stopclock", "Stops the sun where it is.", "admin", x => Did( x, IronvaleTime.Stop(), "stopped the clock" ) ).With( "pause" );
		w.Command( "startclock", "Lets the clock run again.", "admin", x => Did( x, IronvaleTime.Start(), "started the clock" ) ).Undoes( "stopclock" ).With( "play_arrow" );
		w.Command( "daylength <minutes: number 1..720>", "How many real minutes the light part of a day lasts. Normal is 32.", "admin", x => Did( x, IronvaleTime.SetDayLength( x.Number( "minutes" ) ), "made the days {minutes} minutes long" ) ).With( "wb_sunny" );
		w.Command( "nightlength <minutes: number 1..720>", "How many real minutes a night lasts. Normal is 16.", "admin", x => Did( x, IronvaleTime.SetNightLength( x.Number( "minutes" ) ), "made the nights {minutes} minutes long" ) ).With( "bedtime" );
		w.Command( "normalclock", "Back to the map's own day and night, with the lights on.", "admin", x => Did( x, IronvaleTime.Normal(), "set the clock back to normal" ) ).With( "restart_alt" );
		w.Command( "blackout [dark: flag = on]", "Turns the lights of the county off or on. Tunnels, hospital, police and fire house have their own power.", "admin", x => Did( x, IronvaleTime.SetBlackout( x.Flag( "dark" ) ), x.Flag( "dark" ) ? "turned off the lights of the county" : "turned the lights of the county on" ) ).With( "power_off" );
		w.Command( "timenow", "Tells you the hour.", "user", x => x.Reply( "It is " + IronvaleTime.Shown() + " in Ironvale County" ) ).With( "watch" );
	}

	static void Did( SgCall x, string wrong, string text ) { if ( wrong == "" ) x.Echo( text ); else x.Fail( wrong ); }
}
