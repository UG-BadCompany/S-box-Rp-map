using Sandbox;
using System;
using System.Collections.Generic;

/// <summary>Runs every traffic light and walk light of the city from the shared clock. Nothing is sent over the network: each player computes the same state.
/// The lists are filled by tools/living.cs. Per frame it compares one number; lamps change only when a phase does.</summary>
[Title( "Ironvale Traffic Lights" ), Category( "Ironvale" ), Icon( "traffic" )]
public sealed class IronvaleSignals : Component
{
	/// <summary>Signal heads and walk lights, with the junction (index in IronvaleData.Junctions) of each, and whether a head looks along the avenue (north-south).</summary>
	[Property] public List<ModelRenderer> Heads { get; set; } = new();
	[Property] public List<int> HeadJunction { get; set; } = new();
	[Property] public List<bool> HeadAvenue { get; set; } = new();
	[Property] public List<ModelRenderer> Walks { get; set; } = new();
	[Property] public List<int> WalkJunction { get; set; } = new();

	double next;
	int[] shown;

	protected override void OnEnabled() { shown = null; next = 0; }

	protected override void OnUpdate()
	{
		var now = IronvaleClock.Now();
		if ( now < next && next - now < 30 ) return;	// the second test catches a clock that was set back
		Refresh( now );
	}

	/// <summary>Seconds since the cycle of a junction began.</summary>
	public static float CycleAt( int junction, double now )
	{
		double c = IronvaleData.Cycle; return (float)(((now - IronvaleData.Junctions[junction].Offset) % c + c) % c);
	}
	public void Refresh( double now )
	{
		int count = IronvaleData.Junctions.Length;
		if ( shown is null ) { shown = new int[count]; for ( int i = 0; i < count; i++ ) shown[i] = -1; }
		next = now + 10;
		for ( int j = 0; j < count; j++ )
		{
			float at = CycleAt( j, now ); int phase = 0; while ( phase < IronvaleData.Phases.Length - 1 && at >= IronvaleData.Phases[phase] ) { at -= IronvaleData.Phases[phase]; phase++; }
			float left = MathF.Max( IronvaleData.Phases[phase] - at, .02f ); int state = phase * 2; float wait = left;
			if ( phase == 7 ) { int half = (int)(left * 2); state += half % 2; wait = left - half * .5f; }	// the hand flashes once a second while people finish crossing
			if ( now + wait + .01 < next ) next = now + wait + .01;
			if ( state == shown[j] ) continue;
			shown[j] = state; Show( j, phase, state % 2 == 1 );
		}
	}

	void Show( int junction, int phase, bool dark )
	{
		string avenue = phase == 0 ? "green" : phase == 1 ? "amber" : "default", street = phase == 3 ? "green" : phase == 4 ? "amber" : "default", walk = phase == 6 ? "walk" : phase == 7 && dark ? "off" : "default";
		for ( int i = 0; i < Heads.Count; i++ ) if ( HeadJunction[i] == junction ) Set( Heads[i], HeadAvenue[i] ? avenue : street );
		for ( int i = 0; i < Walks.Count; i++ ) if ( WalkJunction[i] == junction ) Set( Walks[i], walk );
	}

	static void Set( ModelRenderer r, string version ) { if ( r.IsValid() && r.MaterialGroup != version ) r.MaterialGroup = version; }
}
