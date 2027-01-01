using Sandbox;
using System;
using System.Collections.Generic;

/// <summary>The light show of the night club Fuse and, as a second object with other lists, the stage lights of The Freight Room. Filled by tools/club.cs and tools/music_bar.cs.
/// The host alone keeps the state (a few numbers); everybody, late joiners included, works out every movement and colour from it and from the shared clock, so all see the same show.
/// Real lights and the beams in the air are made on each computer when its player comes near, and are switched off when the player leaves: far away nothing here costs anything. No real light looks upwards.
/// The strobe is off at the start and with every mood, and flashes with the beat: 124 a minute, about two in a second, never more than three. The object must have NetworkMode Object.
/// For music: Tempo, Playing, BeatPhase, BeatNumber, OnBeat and Energy are worked out from the same clock.</summary>
[Title( "Ironvale Club Lights" ), Category( "Ironvale" ), Icon( "nightlife" )]
public sealed class IronvaleClub : Component
{
	[Property] public List<GameObject> Keys { get; set; } = new();	// engine buttons (Sandbox.Mapping.Button, mode Continuous)
	[Property] public List<int> KeyActs { get; set; } = new();	// 0 all, 1 strobe, 2 lasers, 3 moving lights, 4 haze, 5 colour, 6 speed, 10 warm-up, 11 party, 12 slow, 13 blackout, 14 cleaning
	[Property] public Vector3 Centre { get; set; }
	[Property] public float WakeRange { get; set; } = 1575;	// 40 m
	[Property] public float WakeBelow { get; set; } = 100000;	// a player whose eye is higher is somewhere else, on the square for instance
	[Property] public Vector3 RoomMins { get; set; }	// inner faces of the hall: beams end there
	[Property] public Vector3 RoomMaxs { get; set; }
	[Property] public List<Vector3> BlockMins { get; set; } = new();	// pillars
	[Property] public List<Vector3> BlockMaxs { get; set; } = new();
	[Property] public List<ModelRenderer> Tiles { get; set; } = new();	// eight channels of the dance floor
	[Property] public List<ModelRenderer> Tubes { get; set; } = new();	// around the hall
	[Property] public List<ModelRenderer> Bars { get; set; } = new();	// behind the music, from the middle outwards on both sides
	[Property] public List<ModelRenderer> Signs { get; set; } = new();	// have a colour of their own and only pulse
	[Property] public List<GameObject> Yokes { get; set; } = new();
	[Property] public List<GameObject> Heads { get; set; } = new();	// moving lights
	[Property] public List<GameObject> LaserBoxes { get; set; } = new();	// beams leave at local (0, -0.44, 0) m along -y
	[Property] public List<ModelRenderer> Strobes { get; set; } = new();
	[Property] public List<GameObject> Balls { get; set; } = new();
	[Property] public List<Vector3> Washes { get; set; } = new();	// real lights that look straight down
	[Property] public Model BeamModel { get; set; }
	[Property] public Model RayModel { get; set; }
	[Property] public Model PuffModel { get; set; }
	[Property] public Model DotModel { get; set; }
	// Music: loops of exactly 32 bars. Loud in the hall and the VIP room, only the bass outside them
	[Property] public SoundEvent Music { get; set; }
	[Property] public SoundEvent Muffled { get; set; }
	[Property] public List<GameObject> MusicAt { get; set; } = new();
	[Property] public List<GameObject> MuffledAt { get; set; } = new();
	[Property] public List<Vector3> LoudMins { get; set; } = new();
	[Property] public List<Vector3> LoudMaxs { get; set; } = new();
	[Property] public float MusicVolume { get; set; } = .8f;
	[Property] public float MuffledVolume { get; set; } = .7f;
	[Property] public IronvaleClubMusic Records { get; set; }	// YouTube by link: while one is chosen the loops are silent
	/// <summary>Only for the music bar: lenses and places of the stage lights, key action 0.</summary>
	[Property] public List<ModelRenderer> StageLenses { get; set; } = new();
	[Property] public List<Vector3> StageFrom { get; set; } = new();
	[Property] public List<Vector3> StageTo { get; set; } = new();

	const int IsOn = 1, Strobe = 2, Lasers = 4, Movers = 8, Haze = 16;	// Switches
	[Sync( SyncFlags.FromHost )] public int Switches { get; set; } = IsOn | Movers | Haze;
	[Sync( SyncFlags.FromHost )] public int Mood { get; set; }	// 0 warm-up, 1 party, 2 slow, 3 blackout, 4 cleaning
	[Sync( SyncFlags.FromHost )] public int Colours { get; set; } = 1;	// 0 all colours in turn, 1 amber, 2 pink and aqua, 3 green, 4 blue and violet, 5 red
	[Sync( SyncFlags.FromHost )] public int Speed { get; set; }	// 0 slow, 1 brisk, 2 fast
	[Sync( SyncFlags.FromHost )] public float WayFrom { get; set; }	// way of the movement when the speed last changed
	[Sync( SyncFlags.FromHost )] public double WaySince { get; set; }

	// ------------------------------------------------------------------ hook for the music
	public const float Tempo = 124;
	double Beats => IronvaleClock.Now() * Tempo / 60;
	/// <summary>The show runs: not off, not blackout, not cleaning.</summary>
	public bool Playing => (Switches & IsOn) != 0 && Mood < 3;
	/// <summary>0 at each beat, rising to 1 just before the next. The same on every computer.</summary>
	public float BeatPhase { get { double b = Beats; return (float)(b - Math.Floor( b )); } }
	public long BeatNumber => (long)Math.Floor( Beats );
	/// <summary>True during the first tenth of each beat.</summary>
	public bool OnBeat => BeatPhase < .1f;
	/// <summary>0 to 1: how wild it is. Slow .45, warm-up .6, party 1, otherwise 0.</summary>
	public float Energy => !Playing ? 0 : Mood == 1 ? 1 : Mood == 2 ? .45f : .6f;

	const float M = 39.37f; const int RaysEach = 5;
	bool awake; double nextLook, lastAsk; Component lastPressed; bool[] wasOn; PlayerController me; GameObject made;
	readonly List<SpotLight> spots = new(), washes = new(), stage = new(); readonly List<ModelRenderer> beams = new(), rays = new(), dots = new(), puffs = new(), keyFaces = new();

	protected override void OnUpdate()
	{
		var eye = Scene.Camera; if ( !eye.IsValid() ) return; var p = eye.WorldPosition;
		if ( RealTime.NowDouble > nextLook ) { nextLook = RealTime.NowDouble + .3; Empty(); Wake( p.z < WakeBelow && p.Distance( Centre ) < WakeRange ); if ( awake ) FindMe( p ); }
		if ( !awake ) return; Feel(); var now = IronvaleClock.Now(); Show( now, p ); Hear( now, p );
	}

	protected override void OnDisabled() { awake = false; Hush(); Away(); }

	/// <summary>Host: the strobe goes off when nobody has been in the club for half a minute, so that the next guests do not walk into it.</summary>
	double lastGuest;
	void Empty()
	{
		if ( !Networking.IsHost || (Switches & Strobe) == 0 ) { lastGuest = RealTime.NowDouble; return; }
		foreach ( var q in Scene.GetAllComponents<PlayerController>() ) if ( q.WorldPosition.z < WakeBelow && q.WorldPosition.Distance( Centre ) < WakeRange ) { lastGuest = RealTime.NowDouble; return; }
		if ( RealTime.NowDouble - lastGuest > 30 ) Switches &= ~Strobe;
	}

	void Wake( bool near )
	{
		if ( near == awake ) return; awake = near; lastPressed = null; wasOn = null; if ( !near ) Hush();
		if ( near && !made.IsValid() ) Make(); if ( made.IsValid() ) made.Enabled = near;
	}

	/// <summary>Takes the lights and beams of this computer away.</summary>
	public void Away() { if ( made.IsValid() ) made.Destroy(); made = null; spots.Clear(); washes.Clear(); stage.Clear(); beams.Clear(); rays.Clear(); dots.Clear(); puffs.Clear(); keyFaces.Clear(); }

	// ------------------------------------------------------------------ music, on this computer, at the same place of the loop for everybody
	const double Loop = 32 * 4 * 60 / 124.0;
	readonly List<SoundHandle> loud = new(), dull = new(); float loudness, muffle; double nextFix; int lost;

	void Hear( double now, Vector3 p )
	{
		if ( Music is null && Muffled is null ) return; bool play = (Switches & IsOn) != 0 && Mood != 4, link = Records.IsValid() && Records.Chosen, inside = false; if ( link && Records.Paused ) play = false;	// a link: silent in the club, the bass still reaches the hallway
		for ( int i = 0; i < LoudMins.Count; i++ ) { Vector3 a = LoudMins[i], b = LoudMaxs[i]; if ( p.x > a.x && p.y > a.y && p.z > a.z && p.x < b.x && p.y < b.y && p.z < b.z ) inside = true; }
		float step = Time.Delta * 2; loudness = Math.Clamp( loudness + (play && inside && !link ? step : -step), 0, 1 ); muffle = Math.Clamp( muffle + (play && !inside ? step : -step), 0, 1 );
		if ( !play && loudness <= 0 && muffle <= 0 ) { Hush(); return; }
		bool fix = RealTime.NowDouble > nextFix; if ( fix ) nextFix = RealTime.NowDouble + 1; Run( loud, Music, MusicAt, loudness * MusicVolume, now, fix ); Run( dull, Muffled, MuffledAt, muffle * MuffledVolume, now, fix );
	}

	void Run( List<SoundHandle> all, SoundEvent what, List<GameObject> at, float volume, double now, bool fix )
	{
		if ( what is null ) return; float want = (float)(now % Loop);
		if ( all.Count == 0 && fix ) foreach ( var g in at ) { if ( !g.IsValid() ) continue; var h = Sound.Play( what, g.WorldPosition ); if ( h is null ) continue; h.Volume = volume; h.Time = want; all.Add( h ); }
		foreach ( var h in all )
		{
			h.Volume = volume; if ( !fix ) continue; float off = h.Time % (float)Loop - want; if ( off > Loop / 2 ) off -= (float)Loop; else if ( off < -Loop / 2 ) off += (float)Loop; if ( MathF.Abs( off ) > .12f ) h.Time = want;
		}
		if ( fix ) for ( int i = 0; i < all.Count; i++ ) if ( all[i].IsStopped ) { foreach ( var h in all ) h.Stop(); all.Clear(); if ( ++lost > 5 ) nextFix = RealTime.NowDouble + 30; break; }
	}

	void Hush() { foreach ( var h in loud ) h.Stop(); foreach ( var h in dull ) h.Stop(); loud.Clear(); dull.Clear(); loudness = muffle = 0; nextFix = 0; }

	// ------------------------------------------------------------------ keys, as in the cinema: the engine says which object this computer's player holds, so a short tap is never lost
	void FindMe( Vector3 p )
	{
		if ( me.IsValid() && !me.IsProxy && me.WorldPosition.Distance( p ) < 400 ) return; me = null; float near = 400;
		foreach ( var q in Scene.GetAllComponents<PlayerController>() ) { if ( q.IsProxy ) continue; float d = q.WorldPosition.Distance( p ); if ( d < near ) { near = d; me = q; } }
	}

	void Feel()
	{
		int n = Keys.Count;
		if ( me.IsValid() )
		{
			var p = me.Pressed; if ( p == lastPressed ) return; lastPressed = p; if ( !p.IsValid() ) return;
			for ( int i = 0; i < n; i++ ) if ( Keys[i].IsValid() && Keys[i] == p.GameObject ) { Ask( KeyActs[i] ); return; }
			return;
		}
		bool first = wasOn is null; if ( first ) wasOn = new bool[n];	// a game mode without the engine's player: the key in front of the camera
		for ( int i = 0; i < n; i++ )
		{
			if ( !Keys[i].IsValid() ) continue; var b = Keys[i].Components.Get<Sandbox.Mapping.Button>(); if ( b is null ) continue; bool now = b.IsOn, was = wasOn[i]; wasOn[i] = now; if ( first || !now || was ) continue;
			var eye = Scene.Camera; var to = Keys[i].WorldPosition - eye.WorldPosition; if ( to.Length < 160 && Vector3.Dot( to.Normal, eye.WorldRotation.Forward ) > .97f ) Ask( KeyActs[i] );
		}
	}

	[Rpc.Host]
	public void Ask( int act ) { double now = IronvaleClock.Now(); if ( now - lastAsk < .12 && now >= lastAsk ) return; if ( !Near() ) return; lastAsk = now; Press( act, now ); if ( Records.IsValid() ) Records.Desk( (Switches & IsOn) == 0 || Mood == 4 ); }

	/// <summary>Host: the caller stands near. A game mode whose players cannot be matched is let through.</summary>
	bool Near() { var who = Rpc.CallerId; foreach ( var q in Scene.GetAllComponents<PlayerController>() ) if ( q.Network.OwnerId == who ) return q.WorldPosition.Distance( Centre ) < WakeRange; return true; }

	/// <summary>What a key does. Host only.</summary>
	public void Press( int act, double now )
	{
		if ( act == 0 ) { Switches ^= IsOn; if ( (Switches & IsOn) == 0 ) Switches &= ~Strobe; else if ( Mood == 3 ) Mood = 0; }	// the strobe never comes back by itself
		else if ( act >= 1 && act <= 4 ) { if ( Playing ) Switches ^= 1 << act; else { if ( Mood > 2 ) { Mood = 1; Switches = 0; } Switches |= IsOn | 1 << act; } }
		else if ( act == 5 ) Colours = (Colours + 1) % 6;
		else if ( act == 6 ) Go( (Speed + 1) % 3, now );
		else if ( act >= 10 && act <= 14 )
		{
			Mood = act - 10; if ( Mood == 0 ) { Switches = IsOn | Movers | Haze; Colours = 1; Go( 0, now ); } else if ( Mood == 1 ) { Switches = IsOn | Lasers | Movers | Haze; Colours = 0; Go( 1, now ); }
			else if ( Mood == 2 ) { Switches = IsOn | Movers | Haze; Colours = 4; Go( 0, now ); } else Switches = IsOn;
		}
	}

	void Go( int speed, double now ) { WayFrom = Way( now ); WaySince = now; Speed = speed; }
	float Way( double now ) => (float)((WayFrom + (WaySince > 0 ? Math.Max( 0, now - WaySince ) : now % 100000) * (Speed == 0 ? .35 : Speed == 1 ? .8 : 1.5)) % 62831.853);

	// ------------------------------------------------------------------ everybody
	ModelRenderer Air( Model m, string name ) { var g = new GameObject( made, true, name ); g.NetworkMode = NetworkMode.Never; var r = g.Components.Create<ModelRenderer>(); r.Model = m; r.RenderType = ModelRenderer.ShadowRenderType.Off; return r; }
	SpotLight Lamp( string name, Vector3 at, Rotation look, float metres, float cone ) { var g = new GameObject( made, true, name ); g.NetworkMode = NetworkMode.Never; g.WorldPosition = at; g.WorldRotation = look; var l = g.Components.Create<SpotLight>(); l.Radius = metres * M; l.ConeOuter = cone; l.ConeInner = cone * (cone > 30 && cone < 50 ? .3f : .6f); l.Shadows = false; return l; }

	void Make()
	{
		Away(); made = new GameObject( true, "Club lights here" ); made.NetworkMode = NetworkMode.Never; made.Flags |= GameObjectFlags.NotSaved; var down = Rotation.LookAt( Vector3.Down, Vector3.Forward );
		foreach ( var h in Heads ) { spots.Add( Lamp( "Moving light", h.IsValid() ? h.WorldPosition : Centre, down, 8, 15 ) ); beams.Add( Air( BeamModel, "Beam" ) ); }
		foreach ( var w in Washes ) washes.Add( Lamp( "Wash", w, down, 9, 74 ) );
		for ( int i = 0; i < LaserBoxes.Count * RaysEach; i++ ) { rays.Add( Air( RayModel, "Laser" ) ); dots.Add( Air( DotModel, "Laser end" ) ); }
		if ( PuffModel is not null ) for ( int i = 0; i < 9; i++ ) puffs.Add( Air( PuffModel, "Haze" ) );
		for ( int i = 0; i < StageFrom.Count; i++ ) stage.Add( Lamp( "Stage light", StageFrom[i], Rotation.LookAt( StageTo[i] - StageFrom[i], Vector3.Up ), 9, 38 ) );
		foreach ( var k in Keys ) keyFaces.Add( k.IsValid() ? k.Components.Get<ModelRenderer>() : null );
	}

	static Color Hue( float h, float k )
	{
		h -= MathF.Floor( h ); float r = Math.Clamp( MathF.Abs( h * 6 - 3 ) - 1, 0, 1 ), g = Math.Clamp( 2 - MathF.Abs( h * 6 - 2 ), 0, 1 ), b = Math.Clamp( 2 - MathF.Abs( h * 6 - 4 ), 0, 1 );
		return new Color( (.06f + .94f * r) * k, (.06f + .94f * g) * k, (.06f + .94f * b) * k );
	}

	/// <summary>Colour number i of the chosen set at this moment, strength k.</summary>
	Color Tone( int i, long beat, float k )
	{
		bool odd = ((i + beat) & 1) == 1;
		switch ( Colours )
		{
			case 1: return Hue( odd ? .115f : .055f, k );
			case 2: return Hue( odd ? .92f : .5f, k );
			case 3: return Hue( odd ? .36f : .44f, k );
			case 4: return Hue( odd ? .62f : .76f, k );
			case 5: return Hue( odd ? .99f : .03f, k );
			default: return Hue( beat % 32 / 32f + i * .17f, k );
		}
	}

	/// <summary>How far from a, along d, to the wall or a pillar.</summary>
	float Reach( Vector3 a, Vector3 d )
	{
		float t = 4000; if ( MathF.Abs( d.x ) > .0001f ) t = MathF.Min( t, ((d.x > 0 ? RoomMaxs.x : RoomMins.x) - a.x) / d.x ); if ( MathF.Abs( d.y ) > .0001f ) t = MathF.Min( t, ((d.y > 0 ? RoomMaxs.y : RoomMins.y) - a.y) / d.y ); if ( MathF.Abs( d.z ) > .0001f ) t = MathF.Min( t, ((d.z > 0 ? RoomMaxs.z : RoomMins.z) - a.z) / d.z );
		for ( int i = 0; i < BlockMins.Count; i++ )
		{
			Vector3 lo = BlockMins[i], hi = BlockMaxs[i]; float n = 0, f = t; if ( Slab( a.x, d.x, lo.x, hi.x, ref n, ref f ) && Slab( a.y, d.y, lo.y, hi.y, ref n, ref f ) && Slab( a.z, d.z, lo.z, hi.z, ref n, ref f ) && n > 1 ) t = MathF.Min( t, n );
		}
		return MathF.Max( t, 1 );
	}
	static bool Slab( float a, float d, float lo, float hi, ref float n, ref float f )
	{
		if ( MathF.Abs( d ) < .0001f ) return a > lo && a < hi; float p = (lo - a) / d, q = (hi - a) / d; if ( p > q ) { float s = p; p = q; q = s; } n = MathF.Max( n, p ); f = MathF.Min( f, q ); return n < f;
	}

	static void Paint( ModelRenderer r, Color c ) { if ( r.IsValid() && r.Tint != c ) r.Tint = c; }
	static void Seen( Component r, bool on ) { if ( r.IsValid() && r.Enabled != on ) r.Enabled = on; }
	static void Aim( GameObject g, Vector3 at, Vector3 dir, Vector3 eye, Vector3 scale ) { g.WorldPosition = at; g.WorldRotation = Rotation.LookAt( dir, eye - at ); g.WorldScale = scale; }

	/// <summary>Everything at one moment, for an eye at p.</summary>
	public void Show( double now, Vector3 p )
	{
		if ( !made.IsValid() ) Make(); bool on = (Switches & IsOn) != 0;
		if ( StageFrom.Count > 0 )
		{
			foreach ( var l in StageLenses ) Paint( l, on ? new Color( 1, .72f, .38f ) : new Color( .05f, .045f, .04f ) ); foreach ( var l in stage ) { l.LightColor = new Color( 1f, .62f, .32f ) * 18f; Seen( l, on ); }
			foreach ( var k in keyFaces ) Paint( k, on ? new Color( 1, .6f, .2f ) : new Color( .16f, .13f, .1f ) ); return;
		}
		double beats = now * Tempo / 60; long beat = (long)Math.Floor( beats ); float phase = (float)(beats - beat), pulse = MathF.Exp( -3.2f * phase ), way = Way( now ), e = Energy; bool show = Playing, clean = on && Mood == 4;
		bool strobe = show && (Switches & Strobe) != 0, flash = strobe && phase < .11f, laser = show && (Switches & Lasers) != 0, move = show && (Switches & Movers) != 0, haze = show && (Switches & Haze) != 0; float air = haze ? 1 : .3f;
		// floor: rings run outwards with the beat, the chessboard changes its colour on every beat
		for ( int i = 0; i < Tiles.Count; i++ )
		{
			if ( clean ) { Paint( Tiles[i], new Color( .34f, .34f, .34f ) ); continue; } if ( !show ) { Paint( Tiles[i], new Color( .012f, .012f, .014f ) ); continue; }
			int ring = i / 2; bool before = phase < ring * .16f; float late = phase - ring * .16f + (before ? 1 : 0), k = (.05f + .55f * MathF.Exp( -3f * late )) * (.35f + .65f * e); if ( ((i + beat) & 1) == 1 ) k *= .45f; Paint( Tiles[i], Tone( i + ring, before ? beat - 1 : beat, k ) );
		}
		for ( int i = 0; i < Tubes.Count; i++ ) Paint( Tubes[i], clean ? new Color( .8f, .8f, .8f ) : !show ? new Color( .01f, .01f, .012f ) : Tone( i, beat / 4, (.35f + .65f * pulse) * (.4f + .6f * e) ) );
		// bars behind the music: a wave like a level meter
		for ( int i = 0; i < Bars.Count; i++ ) { int step = i / 2; float level = .5f + .5f * MathF.Sin( way * 3 + step * 1.3f ), k = show ? Math.Clamp( (pulse * .7f + level * .5f - step * .10f) * (.4f + .6f * e), .03f, 1 ) : clean ? .5f : .01f; Paint( Bars[i], show ? Tone( step, beat / 2, k ) : new Color( k, k, k ) ); }
		foreach ( var s in Signs ) { float k = show ? .6f + .4f * pulse : !on ? .03f : Mood == 3 ? .12f : .5f; Paint( s, new Color( k, k, k ) ); }
		if ( show || clean ) foreach ( var b in Balls ) if ( b.IsValid() ) b.WorldRotation = Rotation.FromYaw( way * 24 % 360 );
		// moving lights: they never look higher than 48 degrees from straight down
		for ( int i = 0; i < Heads.Count; i++ )
		{
			if ( !Heads[i].IsValid() || i >= spots.Count ) continue; float pan = i * 90 + 130 * MathF.Sin( way * .61f + i * 1.9f ) * ((i & 1) == 0 ? 1 : -1), tilt = move ? 27 + 21 * MathF.Sin( way * 1.13f + i * 1.57f ) : 0;
			var turn = Rotation.FromYaw( move ? pan : i * 90 ); if ( i < Yokes.Count && Yokes[i].IsValid() ) Yokes[i].WorldRotation = turn; var look = turn * Rotation.FromAxis( Vector3.Forward, 90 - tilt ); Heads[i].WorldRotation = look;
			var c = Tone( i, beat / 8, 1 ); Paint( Heads[i].Components.Get<ModelRenderer>(), move ? c : new Color( .02f, .02f, .02f ) ); Seen( spots[i], move ); Seen( beams[i], move ); if ( !move ) continue;
			var d = look * new Vector3( 0, -1, 0 ); var at = Heads[i].WorldPosition + d * (.2f * M); float far = Reach( at, d ), gain = (.55f + .45f * pulse) * (.45f + .55f * e);
			spots[i].WorldPosition = at; spots[i].WorldRotation = Rotation.LookAt( d, Vector3.Forward ); spots[i].LightColor = c * (34 * gain); float strength = .34f * air * gain; Paint( beams[i], new Color( c.r * strength, c.g * strength, c.b * strength ) ); Aim( beams[i].GameObject, at, d, p, new Vector3( far / (4 * M), far * .23f / (.8f * M), 1 ) );
		}
		// real light on floor and people; white in the flash of the strobe and for cleaning
		for ( int i = 0; i < washes.Count; i++ ) { bool lit = show || clean; Seen( washes[i], lit ); if ( lit ) washes[i].LightColor = clean ? new Color( 1, .95f, .86f ) * 13 : flash ? new Color( 1, 1, 1 ) * 24 : Tone( i, beat / 4, (3.2f + 3.2f * pulse) * (.45f + .55f * e) ); }
		foreach ( var s in Strobes ) Paint( s, flash || clean ? Color.White : new Color( .03f, .03f, .03f ) );
		// lasers: fans over the heads of the guests, down the hall
		for ( int b = 0; b < LaserBoxes.Count; b++ )
		{
			var box = LaserBoxes[b]; if ( !box.IsValid() ) continue; var from = box.WorldPosition + box.WorldRotation * new Vector3( 0, -.44f * M, 0 ); float spread = 9 + 6 * MathF.Sin( way * .5f + b ), swing = 14 * MathF.Sin( way * .83f + b * 2.1f ), dip = 2.6f + 1.4f * MathF.Sin( way * 1.37f + b );
			for ( int j = 0; j < RaysEach; j++ )
			{
				int q = b * RaysEach + j; Seen( rays[q], laser ); Seen( dots[q], laser ); if ( !laser ) continue; var c = Tone( b, beat / 8, 1 ); float k = .75f * (haze ? 1 : .45f) * (.7f + .3f * pulse);
				var d = (box.WorldRotation * Rotation.FromYaw( swing + (j - (RaysEach - 1) / 2f) * spread ) * new Vector3( 0, -1, 0 ) - new Vector3( 0, 0, MathF.Tan( dip * .01745f ) )).Normal; float far = Reach( from, d ); Paint( rays[q], new Color( c.r * k, c.g * k, c.b * k ) ); Aim( rays[q].GameObject, from, d, p, new Vector3( far / (4 * M), 1, 1 ) );
				var end = from + d * (far - 3); var g = dots[q].GameObject; g.WorldPosition = end; g.WorldRotation = Rotation.LookAt( Vector3.Cross( p - end, Vector3.Up ), p - end ); g.WorldScale = .07f; Paint( dots[q], c );
			}
		}
		// haze: soft clouds that drift through the middle of the hall, always turned to the eye
		var mid = (RoomMins + RoomMaxs) / 2; var size = RoomMaxs - RoomMins;
		for ( int i = 0; i < puffs.Count; i++ )
		{
			Seen( puffs[i], haze ); if ( !haze ) continue; float u = (i % 3 - 1) * .27f + .06f * MathF.Sin( way * .11f + i * 2.3f ), v = (i / 3 - 1) * .27f + .06f * MathF.Cos( way * .09f + i * 1.7f ); var at = new Vector3( mid.x + size.x * u, mid.y + size.y * v, RoomMins.z + (2.75f + .1f * MathF.Sin( way * .13f + i )) * M );
			var to = p - at; float d = to.Length, k = .06f * Math.Clamp( (d / M - 1.5f) / 3, 0, 1 ) * (.6f + .4f * pulse); if ( d < 1 ) continue; var g = puffs[i].GameObject; g.WorldPosition = at; g.WorldRotation = Rotation.LookAt( Vector3.Cross( to, Vector3.Up ), to ); g.WorldScale = new Vector3( 1.7f, .85f, 1 ); Paint( puffs[i], Tone( i, beat / 8, k ) );
		}
		// the desk shows what is on
		for ( int i = 0; i < keyFaces.Count && i < KeyActs.Count; i++ )
		{
			int a = KeyActs[i]; bool lit = a == 0 ? on : a <= 4 ? show && (Switches & (1 << a)) != 0 : a >= 10 && on && Mood == a - 10;
			Paint( keyFaces[i], a == 5 ? Tone( 0, beat / 8, .5f ) : a == 6 ? new Color( .03f, .10f, .5f ) * (.35f + .5f * Speed) : !lit ? new Color( .045f, .045f, .05f ) : a == 1 ? new Color( .6f, .02f, .01f ) : a >= 10 ? new Color( .6f, .25f, .01f ) : new Color( .01f, .45f, .07f ) );
		}
	}

	/// <summary>One line for tests.</summary>
	public string Report() => $"awake {awake}, player {(me.IsValid() ? "found" : "none")}, switches {Switches}, mood {Mood}, colours {Colours}, speed {Speed}, way {Way( IronvaleClock.Now() ):0.0}, beat {BeatNumber % 1000} phase {BeatPhase:0.00}, lights {spots.Count + washes.Count + stage.Count}, air {beams.Count + rays.Count + dots.Count + puffs.Count}";
}
