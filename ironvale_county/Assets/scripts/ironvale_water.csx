using Sandbox;
using System;
using System.Collections.Generic;

/// <summary>Real water costs a second drawing of the whole scene, wherever it is. So the lake and the cavern pool are plain moving surfaces in the saved map,
/// and this component swaps in the real water on a player's own computer while that player is near. Without scripts the plain surface simply stays.
/// It also keeps the 46 reflection probes of the tunnels, the mine and the caves asleep until the player comes near one: each takes six pictures of its surroundings when it wakes,
/// and all of them together cost every player 1.9 s of work in the first ten seconds, in the city too (measured 30 Dec 2026). A probe that has woken stays awake.
/// Set up by tools/water_play.cs. Nothing is sent over the network; every player sees the water that suits the own place.</summary>
[Title( "Ironvale Water" ), Category( "Ironvale" ), Icon( "water" )]
public sealed class IronvaleWater : Component
{
	[Property] public List<GameObject> RealWaters { get; set; } = new();	// object with the engine's WaterBody, saved switched off
	[Property] public List<GameObject> PlainWaters { get; set; } = new();	// flat surface, saved switched on
	[Property] public List<GameObject> SwimBoxes { get; set; } = new();	// lets people and things float while the plain surface is there
	[Property] public List<Vector3> WaterMiddles { get; set; } = new();
	[Property] public List<Vector2> WaterHalves { get; set; } = new();		// half length and width, world units
	[Property] public List<float> NearReach { get; set; } = new();			// real water within this distance of the edge
	[Property] public List<float> TopReach { get; set; } = new();			// and not higher above it than this

	const float Slack = 590;	// 15 m: the real water goes only when the player is this much farther away than where it came

	int[] shown;	// 1 real, 0 plain, -1 not set yet: someone who joins gets the host's state first and must set the own
	double nextLook;

	protected override void OnEnabled() { shown = null; nextLook = 0; Sleep(); }
	protected override void OnDisabled() { foreach ( var p in asleep ) if ( p.IsValid() ) p.Enabled = true; asleep.Clear(); }

	protected override void OnUpdate()
	{
		var now = RealTime.NowDouble; if ( now < nextLook ) return; nextLook = now + .5;
		var eye = Scene.Camera; if ( !eye.IsValid() ) return; Choose( eye.WorldPosition );
		if ( !slept ) { slept = true; Sleep(); }	// once more when everything is loaded
		if ( Wake( eye.WorldPosition ) ) nextLook = now + .15;	// one at a time; the next one soon
	}

	// ------------------------------------------------------------------ reflection probes underground
	const float WakeSide = 590, WakeHeight = 100;	// 15 m beside a probe's room, 2.5 m above or below it: people in the street over a tunnel wake nothing
	List<EnvmapProbe> asleep = new List<EnvmapProbe>(); bool slept;

	/// <summary>Only the map's own probes, known by their names (tunnels and caves "Reflection probe", mine "Ambient ..."). Found also when they are off: who joins gets the host's state.</summary>
	void Sleep()
	{
		foreach ( var p in Scene.Components.GetAll<EnvmapProbe>( FindMode.EverythingInSelfAndDescendants ) )
		{
			if ( !p.IsValid() || !(p.GameObject.Name == "Reflection probe" || p.GameObject.Name.StartsWith( "Ambient " )) || asleep.Contains( p ) ) continue;
			p.Enabled = false; asleep.Add( p );
		}
	}

	bool Wake( Vector3 eye )
	{
		for ( int i = asleep.Count - 1; i >= 0; i-- )
		{
			var p = asleep[i]; if ( !p.IsValid() ) { asleep.RemoveAt( i ); continue; }
			var to = eye - p.WorldPosition; var lo = p.Bounds.Mins; var hi = p.Bounds.Maxs;
			if ( to.x < lo.x - WakeSide || to.x > hi.x + WakeSide || to.y < lo.y - WakeSide || to.y > hi.y + WakeSide || to.z < lo.z - WakeHeight || to.z > hi.z + WakeHeight ) continue;
			p.Enabled = true; asleep.RemoveAt( i ); return true;
		}
		return false;
	}

	/// <summary>For tests: how many probes still sleep.</summary>
	public int Asleep() => asleep.Count;

	/// <summary>Real or plain, for a camera at this place.</summary>
	public void Choose( Vector3 eye )
	{
		int n = RealWaters.Count; if ( shown is null ) { shown = new int[n]; for ( int i = 0; i < n; i++ ) shown[i] = -1; }
		for ( int i = 0; i < n; i++ )
		{
			if ( !RealWaters[i].IsValid() || !PlainWaters[i].IsValid() ) continue; var to = eye - WaterMiddles[i];
			float dx = MathF.Max( 0, MathF.Abs( to.x ) - WaterHalves[i].x ), dy = MathF.Max( 0, MathF.Abs( to.y ) - WaterHalves[i].y ), away = MathF.Sqrt( dx * dx + dy * dy ), slack = shown[i] == 1 ? Slack : 0;
			int want = away < NearReach[i] + slack && to.z < TopReach[i] + slack ? 1 : 0; if ( want == shown[i] ) continue;
			shown[i] = want; bool real = want == 1; RealWaters[i].Enabled = real; PlainWaters[i].Enabled = !real; if ( SwimBoxes[i].IsValid() ) SwimBoxes[i].Enabled = !real;
		}
	}
}
