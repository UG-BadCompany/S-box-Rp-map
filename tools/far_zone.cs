// EXTRA, not needed for the map to be fast, never run yet. Text of a future Assets/scripts/ironvale_zones.csx (it is not proved that scripts run in a map item).
// Hides engine props inside closed rooms when the player is far: these models belong to the engine or Facepunch and cannot get detail levels of their own.
using Sandbox;
using System;
using System.Collections.Generic;

/// <summary>Shows the furniture of a closed room only near the player. Works for every player on their own: it switches the drawn object, not the component, so nothing is
/// saved in the scene, sent to others or copied into the snapshot of somebody who joins late. A joining player starts with every zone "not looked at yet" (0) and sets each
/// one within a second. Only renderers: colliders, doors and lamps are never touched. Without this script everything is simply drawn.</summary>
[Title( "Ironvale Zones" ), Category( "Ironvale" ), Icon( "grid_view" )]
public sealed class IronvaleZones : Component, Component.DontExecuteOnServer
{
	// Things are sorted by zone; First[z]..First[z + 1] are those of zone z. Filled by the build step, one zone per 20 m of a building and storey.
	[Property] public List<ModelRenderer> Things { get; set; } = new();
	[Property] public List<int> First { get; set; } = new();
	[Property] public List<Vector3> At { get; set; } = new();
	[Property] public List<float> Reach { get; set; } = new();	// inches from the middle of the zone to its farthest thing

	const float Near = 60 * 39.37f, Slack = 1.12f;	// metres from the zone's edge; a zone goes 12 % later than it comes, so it never flickers at the line
	const int ZonesPerFrame = 24;
	sbyte[] state;	// 0 not looked at yet, 1 shown, -1 hidden
	int next; float slow = 1 / 60f, factor = 1, wait;

	protected override void OnEnabled() { state = new sbyte[At.Count]; next = 0; }
	protected override void OnDisabled() { for ( int z = 0; z < At.Count; z++ ) Set( z, true ); }

	void Set( int z, bool show )
	{
		for ( int i = First[z]; i < First[z + 1]; i++ ) { var r = Things[i]; if ( r.IsValid() && r.SceneObject is { } o && o.IsValid() && o.RenderingEnabled != show ) o.RenderingEnabled = show; }
	}

	protected override void OnUpdate()
	{
		if ( At.Count == 0 || !Scene.Camera.IsValid() ) return; var eye = Scene.Camera.WorldPosition;
		// A strong computer sees rooms farther, a weak one nearer: by its own frame time, at most one step in five seconds.
		slow += (Time.Delta - slow) * .02f; if ( (wait -= Time.Delta) < 0 ) { float old = factor; if ( slow > 1 / 45f ) factor = MathF.Max( .6f, factor - .1f ); else if ( slow < 1 / 80f ) factor = MathF.Min( 1.6f, factor + .1f ); wait = 5; }
		for ( int n = Math.Min( ZonesPerFrame, At.Count ); n > 0; n-- )
		{
			int z = next; next = (next + 1) % At.Count; float d = (At[z] - eye).Length - Reach[z], limit = Near * factor * (state[z] > 0 ? Slack : 1);
			bool show = d < limit; if ( state[z] != (show ? 1 : -1) || !show ) Set( z, show );	// a hidden zone is set again on every round: day and night may have made new objects
			state[z] = (sbyte)(show ? 1 : -1);
		}
	}
}
