using Sandbox;

/// <summary>Merrow Light on the island: at night the lens glows and two beams go round, one turn in 14 seconds. Every player's computer turns its own beam by the shared clock of the map, so all see the same
/// and nothing goes over the network. By day it stands still and costs one look at the clock a second. No lamp and no shadow belong to it. Set up by tools/islands.cs.</summary>
[Title( "Ironvale Lighthouse" ), Category( "Ironvale" ), Icon( "light_mode" )]
public sealed class IronvaleLighthouse : Component
{
	[Property] public GameObject Beam { get; set; }	// lies along x, turned about z
	[Property] public GameObject Glow { get; set; }	// glare of the lamp, looks to +x; turned to the eye and larger with the distance, so that it shows from the beach
	[Property] public ModelRenderer Lens { get; set; }

	RealTimeUntil look; bool on;

	protected override void OnEnabled() { look = 0; Show( false ); }

	protected override void OnUpdate()
	{
		if ( look ) { look = 1; bool dark = Dark(); if ( dark != on ) Show( dark ); }
		if ( !on || !Beam.IsValid() ) return;
		var turn = Rotation.FromYaw( (float)(IronvaleClock.Now() % 14.0 / 14.0 * 360.0) ); Beam.WorldRotation = turn; if ( Lens.IsValid() ) Lens.WorldRotation = turn;
		var eye = Scene.Camera; if ( !Glow.IsValid() || !eye.IsValid() ) return; var lamp = Beam.WorldPosition; var to = eye.WorldPosition - lamp; float far = to.Length; if ( far < 40 ) { Glow.WorldScale = .01f; return; }
		Glow.WorldPosition = lamp + to / far * System.MathF.Min( far * .4f, 110 ); Glow.WorldRotation = Rotation.LookAt( to ); Glow.WorldScale = System.Math.Clamp( far / 9000f, .15f, 8f );
	}

	void Show( bool lit ) { on = lit; if ( Beam.IsValid() ) Beam.Enabled = lit; if ( Glow.IsValid() ) Glow.Enabled = lit; if ( Lens.IsValid() ) Lens.MaterialGroup = lit ? "lit" : "default"; }

	static bool Dark() { if ( IronvaleTime.State.Blackout ) return false; float h = IronvaleTime.Hour(); return h > 19.3f || h < 6.6f; }
}
