using Sandbox;
using System.Linq;

/// <summary>Green oaks. The engine's oak leaves are made glossy and all turned to the sky: whoever looks towards the sun sees whole forests white. This makes them matt, on every player's own computer.
/// The engine reads a leaf material only when a tree is set up, so all trees are set up once more, about 0.2 s at the start. The trees themselves, their detail levels and their number of draws stay the same,
/// and nothing goes over the network. Without scripts the oaks simply keep the engine's look. Switched off, it puts the engine's values back. Set up by tools/leaf_light.cs.</summary>
[Title( "Ironvale Leaves" ), Category( "Ironvale" ), Icon( "park" )]
public sealed class IronvaleLeaves : Component
{
	[Property] public Material Leaf { get; set; }	// models/props/nature/weeds/oak_branches_3.vmat: oak_tree_3, weed_tree_large, weed_tree_small and the trees of kit_tree.py

	bool waiting;

	protected override void OnEnabled() { if ( Leaf is null ) return; Look( true ); waiting = true; }	// trees that come later have it from the start
	protected override void OnUpdate() { if ( !waiting ) return; waiting = false; SetUpAgain(); }
	protected override void OnDisabled() { if ( Leaf is null ) return; waiting = false; Look( false ); SetUpAgain(); }

	void Look( bool matt )
	{
		Leaf.Set( "g_flMinRoughness", matt ? 1f : .786f ); Leaf.Set( "g_flRimStrength", matt ? 0f : .227f ); Leaf.Set( "g_flGrassNormalUp", matt ? .2f : .702f );
		float t = matt ? .82f : .658824f; Leaf.Set( "g_flTintColor", new Vector4( t, t, t, 0 ) );
	}

	void SetUpAgain()
	{
		if ( !Scene.IsValid() ) return;
		foreach ( var r in Scene.GetAllComponents<ModelRenderer>().Where( r => r.Model is not null && r.Model.Materials.Contains( Leaf ) ).ToArray() ) { r.Enabled = false; r.Enabled = true; }
		var forest = Scene.GetSystem<Sandbox.Clutter.ClutterGridSystem>(); if ( forest is null || forest.Storage.TotalCount == 0 ) return;
		forest.Erase( new Vector3( 9000000, 9000000, 9000000 ), 1 ); forest.Flush();	// takes nothing away: only asks for the painted trees to be set up again
	}
}
