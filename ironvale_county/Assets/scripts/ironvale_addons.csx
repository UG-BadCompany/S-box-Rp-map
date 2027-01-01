using Sandbox;
using System;
using System.Collections.Generic;

/// <summary>Puts the machines of an add-on ("High Roller Casino", "ArcadeWorks") on the free places of the map, if a server has that add-on. Without it nothing happens. One component for each add-on.
/// Only the host does this, once after the map has started. The machines come from the add-on's own prefabs, so they look and work exactly like those a player places.
/// Where something of the add-on stands already (an admin kept it there), the place is left alone. Filled by tools/casino_fill.cs and tools/arcade_fill.cs; untick FillPlaces for empty places.
/// Scripts from the Workshop may not ask for the type of a component (TypeDescription.TargetType, seen 30 Dec): machines are known by the names of their prefabs instead.</summary>
[Title( "Ironvale Add-on Places" ), Category( "Ironvale" ), Icon( "casino" )]
public sealed class IronvaleAddons : Component
{
	[Property] public bool FillPlaces { get; set; } = true;
	[Property] public string What { get; set; } = "casino machines";	// for the console line only
	[Property] public string PrefabFolder { get; set; } = "highroller/entities/";
	[Property] public string ItemType { get; set; } = "HrItem";	// the add-on's component on everything it can put down
	[Property] public List<string> ItemNames { get; set; } = new();
	[Property] public List<Vector3> ItemSpots { get; set; } = new();
	[Property] public List<float> ItemYaws { get; set; } = new();

	const float Patience = 180, Settle = 6, Reach = 30;	// seconds to wait for the add-on, seconds for its own list to load, inches

	double next, started = -1, found = -1; int index; int placed, taken, locked;

	protected override void OnUpdate()
	{
		if ( !FillPlaces || index >= ItemNames.Count || !Networking.IsHost ) return;
		var now = RealTime.NowDouble; if ( now < next ) return; next = now + .2; if ( started < 0 ) started = now;
		if ( found < 0 )
		{
			if ( TypeLibrary.GetType( ItemType ) is not null && GameObject.GetPrefab( PrefabFolder + ItemNames[0] + ".prefab" ) is not null ) found = now;
			else if ( now - started > Patience ) index = ItemNames.Count;	// this server has no such add-on
			else next = now + 5;
			return;
		}
		if ( now - found < Settle ) return;
		for ( int i = 0; i < 2 && index < ItemNames.Count; i++ ) { int at = index++; Fill( at ); }	// a few at a time, so that nobody feels it; counted first, so that a fault never repeats for ever
		if ( index >= ItemNames.Count ) Log.Info( $"Ironvale: {placed} {What} placed, {locked} locked, {taken} places were taken" );
	}

	void Fill( int i )
	{
		var spot = ItemSpots[i]; var prefab = GameObject.GetPrefab( PrefabFolder + ItemNames[i] + ".prefab" ); if ( prefab is null ) return;
		foreach ( var g in Scene.Children ) if ( g.IsValid() && g.Tags.Has( "removable" ) && g.WorldPosition.Distance( spot ) < Reach ) { taken++; return; }	// what players and the add-on put down lies at the top of the scene
		var go = prefab.Clone( new Transform( spot, Rotation.FromYaw( ItemYaws[i] ) ) ); if ( go is null ) return;
		var body = go.Components.Get<Rigidbody>(); if ( body.IsValid() ) body.MotionEnabled = false;
		foreach ( var c in go.Components.GetAll<Component>( FindMode.EverythingInSelf ) ) if ( TypeLibrary.SetProperty( c, "Kept", true ) ) locked++;	// only the add-on's item has it: players cannot carry the machine away
		go.NetworkMode = NetworkMode.Object; go.NetworkSpawn(); placed++;
	}
}
