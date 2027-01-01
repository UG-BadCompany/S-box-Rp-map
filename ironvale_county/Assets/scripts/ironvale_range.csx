using Sandbox;
using Sandbox.Mapping;
using System;
using System.Collections.Generic;

/// <summary>The shooting range in the Badlands: steel that falls, pop-up figures, hanging gongs and a running target. Filled by tools/range.cs.
/// A hit: every target is an engine Prop (static, with plenty of health), because every weapon of Sandbox and of other game modes ends in the engine's damage call on the host, and the Prop passes it on
/// (OnPropTakeDamage). Scripts cannot implement the engine's damage interface themselves: its method takes its argument by reference (tried 30 Dec 2026).
/// The host alone counts hits, reads the buttons and decides which figure is up. Everybody else gets one short text with a sign for each target and turns the plates on their own computer;
/// the running target is worked out from the shared clock, so it is at the same place for all. The object must have NetworkMode Object.</summary>
[Title( "Ironvale Shooting Range" ), Category( "Ironvale" ), Icon( "track_changes" )]
public sealed class IronvaleRange : Component
{
	/// <summary>0 steel: falls and stays down until STEEL UP. 1 pop-up figure. 2 gong: swings. 3 runner.</summary>
	[Property] public List<GameObject> Targets { get; set; } = new();
	[Property] public List<int> Kinds { get; set; } = new();
	[Property] public List<int> Banks { get; set; } = new();	// 0 pistol, 1 rifle, 2 long range
	[Property] public List<Vector3> Homes { get; set; } = new();
	[Property] public List<Rotation> Turns { get; set; } = new();	// standing
	[Property] public List<GameObject> Keys { get; set; } = new();	// engine buttons
	[Property] public List<int> KeyActs { get; set; } = new();	// 0 pistol steel up, 1 pistol pop-ups, 2 runner, 3 its speed, 4 rifle pop-ups, 5 rifle steel up
	[Property] public Vector3 RunnerEnd { get; set; }
	[Property] public Vector3 Line { get; set; }	// middle of the firing line
	[Property] public List<Vector3> Floods { get; set; } = new();	// lamps at the targets. The lamps of the map go out beyond 95 m from the player, these must not

	/// <summary>One sign for each target. Steel and figures: 1 is down. Gongs and runner: a digit that goes on by one with every hit.</summary>
	[Sync( SyncFlags.FromHost )] public string Marks { get; set; } = "";
	[Sync( SyncFlags.FromHost )] public bool RunnerOn { get; set; }
	[Sync( SyncFlags.FromHost )] public double RunnerSince { get; set; }
	[Sync( SyncFlags.FromHost )] public float RunnerFrom { get; set; }	// inches travelled when it was last started, stopped or changed
	[Sync( SyncFlags.FromHost )] public int RunnerSpeed { get; set; } = 1;
	[Sync( SyncFlags.FromHost )] public bool PistolShow { get; set; }	// the pop-up programme runs
	[Sync( SyncFlags.FromHost )] public bool RifleShow { get; set; }

	const float Plenty = 1000000, Near = 16000, FloodNear = 5200, Fall = 340, Rise = 170;	// health; inches; inches; degrees a second
	const string Clang = "sounds/impacts/melee/impact-melee-metal.sound";

	bool hooked; bool[] wasOn; double[] upAt; double nextStep, nextKey, nextLook, lastHit, allDown, busy; int dice = 7;
	string shown = ""; float[] angle, goal; double[] rang; bool runnerWas; bool ringing; GameObject lamps;

	static float SpeedOf( int s ) => (s <= 0 ? 1.2f : s == 1 ? 2.4f : 4f) * 39.37f;

	protected override void OnUpdate()
	{
		if ( Targets.Count == 0 ) return; var now = IronvaleClock.Now(); if ( Networking.IsHost ) Decide( now ); Show( now, Time.Delta );
		if ( RealTime.NowDouble > nextLook || nextLook - RealTime.NowDouble > 5 ) { nextLook = RealTime.NowDouble + 1; var eye = Scene.Camera; Light( eye.IsValid() && eye.WorldPosition.Distance( Line ) < FloodNear && Dark() ); }
	}

	protected override void OnDisabled() { hooked = false; if ( lamps.IsValid() ) lamps.Destroy(); lamps = null; }

	// ------------------------------------------------------------------ host
	/// <summary>Asks every target to report its hits, once. Again after a change of host.</summary>
	public void Hook()
	{
		hooked = true; int n = Targets.Count; upAt = new double[n]; wasOn = null; if ( Marks is null || Marks.Length != n ) Marks = new string( '0', n );
		for ( int i = 0; i < n; i++ ) { if ( !Targets[i].IsValid() ) continue; var p = Targets[i].Components.Get<Prop>(); if ( p is null ) continue; int at = i; p.Health = Plenty; p.OnPropTakeDamage = d => Hit( at ); }
	}

	/// <summary>Somebody hit target i, with whatever weapon.</summary>
	public void Hit( int i )
	{
		var g = Targets[i]; if ( !g.IsValid() ) return; var p = g.Components.Get<Prop>(); if ( p is not null ) p.Health = Plenty;	// it can never break
		double now = IronvaleClock.Now(); lastHit = now; if ( Kinds[i] >= 2 ) { Put( i, (char)('0' + (Marks[i] - '0' + 1) % 10) ); return; }
		if ( Marks[i] == '1' ) return; Put( i, '1' ); if ( Kinds[i] == 1 ) upAt[i] = now + 4;
	}

	void Put( int i, char c ) { if ( Marks[i] != c ) Marks = Marks.Substring( 0, i ) + c + Marks.Substring( i + 1 ); }
	void Raise( int kind, int bank ) { for ( int i = 0; i < Kinds.Count; i++ ) if ( Kinds[i] == kind && Banks[i] == bank ) Put( i, '0' ); }

	public void Decide( double now )
	{
		if ( !hooked ) Hook();
		// buttons: the engine's own, pressed by anybody; the host sees them go down
		int n = Keys.Count; bool first = wasOn is null; if ( first ) wasOn = new bool[n];
		for ( int i = 0; i < n; i++ ) { if ( !Keys[i].IsValid() ) continue; var b = Keys[i].Components.Get<Button>(); if ( b is null ) continue; bool on = b.IsOn, was = wasOn[i]; wasOn[i] = on; if ( on && !was && !first ) Press( KeyActs[i], now ); }
		// figures: in the programme one or two stand up for three seconds; without it they come up again by themselves
		if ( (PistolShow || RifleShow) && (now >= nextStep || nextStep - now > 10) ) { nextStep = now + 3.2; if ( PistolShow ) Step( 0 ); if ( RifleShow ) Step( 1 ); }
		for ( int i = 0; i < Kinds.Count; i++ ) if ( Kinds[i] == 1 && Marks[i] == '1' && !(Banks[i] == 0 ? PistolShow : RifleShow) && (now >= upAt[i] || upAt[i] - now > 10) ) Put( i, '0' );
		// nobody shoots any more: all steel up, programmes and runner off
		if ( now - lastHit > 180 && lastHit > 0 ) { lastHit = 0; Raise( 0, 0 ); Raise( 0, 1 ); if ( PistolShow ) Press( 1, now ); if ( RifleShow ) Press( 4, now + 1 ); if ( RunnerOn ) Press( 2, now + 2 ); }
	}

	void Step( int bank )
	{
		int count = 0; for ( int i = 0; i < Kinds.Count; i++ ) if ( Kinds[i] == 1 && Banks[i] == bank ) count++; if ( count == 0 ) return;
		dice = (int)((dice * 1103515245L + 12345) % 2147483648L); int a = dice / 7 % count, b = dice / 91 % 3 == 0 ? dice / 331 % count : a, k = 0;
		for ( int i = 0; i < Kinds.Count; i++ ) if ( Kinds[i] == 1 && Banks[i] == bank ) { Put( i, k == a || k == b ? '0' : '1' ); k++; }
	}

	/// <summary>What a button does. Host only.</summary>
	public void Press( int act, double now )
	{
		if ( now < nextKey && nextKey - now < 1 ) return; nextKey = now + .3; if ( lastHit == 0 ) lastHit = now;
		if ( act == 0 ) Raise( 0, 0 ); else if ( act == 5 ) Raise( 0, 1 );
		else if ( act == 1 ) { PistolShow = !PistolShow; Raise( 1, 0 ); nextStep = 0; }
		else if ( act == 4 ) { RifleShow = !RifleShow; Raise( 1, 1 ); nextStep = 0; }
		else if ( act == 2 ) { RunnerFrom = Travelled( now ); RunnerSince = now; RunnerOn = !RunnerOn; }
		else if ( act == 3 ) { RunnerFrom = Travelled( now ); RunnerSince = now; RunnerSpeed = (RunnerSpeed + 1) % 3; }
	}

	// ------------------------------------------------------------------ everybody
	float Travelled( double now ) => RunnerFrom + (RunnerOn ? (float)Math.Max( 0, now - RunnerSince ) * SpeedOf( RunnerSpeed ) : 0);

	/// <summary>Turns and moves the targets on this computer. Does nothing while all is quiet, or while the player is far away; the host always does it, because its targets count.</summary>
	public void Show( double now, float step )
	{
		int n = Targets.Count; var marks = Marks; if ( marks is null || marks.Length != n ) return; bool first = angle is null || angle.Length != n;
		if ( first ) { angle = new float[n]; goal = new float[n]; rang = new double[n]; shown = marks; for ( int i = 0; i < n; i++ ) { rang[i] = -99; goal[i] = angle[i] = Kinds[i] < 2 && marks[i] == '1' ? -88 : 0; Turn( i, angle[i] ); } runnerWas = true; }
		var eye = Scene.Camera; bool near = eye.IsValid() && eye.WorldPosition.Distance( Line ) < Near; if ( !near && !first && !Networking.IsHost ) return;
		if ( marks != shown )
		{
			for ( int i = 0; i < n; i++ ) if ( marks[i] != shown[i] ) { if ( Kinds[i] >= 2 ) { rang[i] = now; Ring( i, near ); } else { goal[i] = marks[i] == '1' ? -88 : 0; if ( marks[i] == '1' && Kinds[i] == 0 ) Ring( i, near ); } }
			shown = marks; busy = now + 7;
		}
		if ( RunnerOn || runnerWas ) { int r = Kinds.IndexOf( 3 ); if ( r >= 0 && Targets[r].IsValid() ) { float len = Homes[r].Distance( RunnerEnd ), t = len < 1 ? 0 : Travelled( now ) % (2 * len) / len; if ( t > 1 ) t = 2 - t; t = t * t * (3 - 2 * t); Targets[r].WorldPosition = Homes[r] + (RunnerEnd - Homes[r]) * t; } runnerWas = RunnerOn; }
		if ( now > busy && busy > 0 && !ringing ) { busy = 0; return; } if ( busy == 0 ) return; ringing = false;
		for ( int i = 0; i < n; i++ )
		{
			if ( Kinds[i] < 2 ) { if ( angle[i] == goal[i] ) continue; angle[i] = angle[i] > goal[i] ? MathF.Max( goal[i], angle[i] - Fall * step ) : MathF.Min( goal[i], angle[i] + Rise * step ); Turn( i, angle[i] ); ringing = true; continue; }
			float s = (float)(now - rang[i]); if ( s < 0 || s > 6.5f ) { if ( angle[i] != 0 ) { angle[i] = 0; Turn( i, 0 ); } continue; }
			angle[i] = Kinds[i] == 2 ? 26 * MathF.Exp( -.75f * s ) * MathF.Sin( 3.4f * s ) : -7 * MathF.Exp( -4 * s ) * MathF.Sin( 16 * s ); Turn( i, angle[i] ); ringing = true;
		}
	}

	void Turn( int i, float a ) { if ( Targets[i].IsValid() ) Targets[i].WorldRotation = Turns[i] * Rotation.FromAxis( Vector3.Forward, a ); }

	void Ring( int i, bool near )
	{
		if ( !near || !Targets[i].IsValid() ) return; var s = Sound.Play( Clang, Targets[i].WorldPosition ); if ( s is null ) return; s.Pitch = Kinds[i] == 2 ? .62f : 1.25f; s.Volume = Kinds[i] == 2 ? 2f : 1f;
	}

	// ------------------------------------------------------------------ lamps at the targets, on this computer only
	static bool Dark() { if ( IronvaleTime.State.Blackout ) return false; float h = IronvaleTime.Hour(); return h > 19.6f || h < 6.4f; }

	public void Light( bool on )
	{
		if ( !on ) { if ( lamps.IsValid() && lamps.Enabled ) lamps.Enabled = false; return; }
		if ( !lamps.IsValid() )
		{
			lamps = new GameObject( true, "Range floods" ); lamps.NetworkMode = NetworkMode.Never; lamps.Flags |= GameObjectFlags.NotSaved;
			foreach ( var p in Floods ) { var g = new GameObject( lamps, true, "Flood" ); g.NetworkMode = NetworkMode.Never; g.WorldPosition = p; var l = g.Components.Create<PointLight>(); l.Radius = 13 * 39.37f; l.LightColor = new Color( 1f, .93f, .80f ) * 5f; l.Shadows = false; }
		}
		if ( !lamps.Enabled ) lamps.Enabled = true;
	}

	/// <summary>One line for tests.</summary>
	public string Report() { int down = 0; for ( int i = 0; i < Marks.Length; i++ ) if ( Kinds[i] < 2 && Marks[i] == '1' ) down++; return $"{Targets.Count} targets, {down} down, marks {Marks}, runner {(RunnerOn ? "on" : "off")} {Travelled( IronvaleClock.Now() ) / 39.37f:0.0} m speed {RunnerSpeed}, programmes {PistolShow} {RifleShow}, floods {(lamps.IsValid() && lamps.Enabled ? Floods.Count : 0)}"; }
}
