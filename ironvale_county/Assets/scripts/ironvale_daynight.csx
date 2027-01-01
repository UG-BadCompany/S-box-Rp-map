using Sandbox;
using System;
using System.Collections.Generic;

/// <summary>Day and night for the whole county: sun, moon, sky, ambient light and fog, and every lamp with its glass, neon and lit windows.
/// All computed from the shared clock, so every player sees the same without network traffic. Lists are filled by tools/living.cs; numbers are in ironvale_data.csx.
/// Script code is slow, so the work is dealt out in small portions per frame.
/// A game mode with its own day and night: disable this component (everything goes back to the fixed daylight), or untick DriveSun and keep the lamps.</summary>
[Title( "Ironvale Day and Night" ), Category( "Ironvale" ), Icon( "brightness_4" )]
public sealed class IronvaleDayNight : Component
{
	[Property] public bool DriveSun { get; set; } = true;
	[Property] public bool DriveLamps { get; set; } = true;

	[Property] public DirectionalLight Sun { get; set; }
	[Property] public SkyBox2D SkyBox { get; set; }
	[Property] public GradientFog HazeFog { get; set; }
	[Property] public Material SkyMaterial { get; set; }

	// A circuit is a room, a lamp post or a sign: everything on it switches together. Lists of things are sorted by circuit; First[c]..First[c + 1] are those of circuit c.
	[Property] public List<int> CircuitKind { get; set; } = new();
	[Property] public List<int> CircuitSeed { get; set; } = new();
	[Property] public List<PointLight> Lights { get; set; } = new();
	[Property] public List<int> LightCircuit { get; set; } = new();
	[Property] public List<SpotLight> Spots { get; set; } = new();	// follow the point lights in LightRoof, LightRoom, SavedLights and SavedLit
	[Property] public List<int> SpotCircuit { get; set; } = new();
	[Property] public List<ModelRenderer> Lenses { get; set; } = new();
	[Property] public List<int> LensType { get; set; } = new();		// index into the four lists below
	[Property] public List<Model> ModelOn { get; set; } = new();	// kit lamps: the lamp and its unlit twin (tools/living_lamps.py)
	[Property] public List<Model> ModelOff { get; set; } = new();	// empty for engine models, which have versions for on and off instead
	[Property] public List<string> VersionOn { get; set; } = new();
	[Property] public List<string> VersionOff { get; set; } = new();
	[Property] public List<int> LensFirst { get; set; } = new();
	[Property] public List<GameObject> Glows { get; set; } = new();	// neon and lamp faces that are part of a building: tinted down
	[Property] public List<int> GlowFirst { get; set; } = new();
	[Property] public List<GameObject> Panes { get; set; } = new();	// lit windows, shown only while lit
	[Property] public List<int> PaneFirst { get; set; } = new();

	// Lamps under the ground: LightRoof is the height of the ground over the lamp (world units, 1e9 for all others). Without shadows they would shine up through the street and paint the walls there,
	// so they burn only for eyes below that height or within one of the boxes round the ways down.
	[Property] public List<float> LightRoof { get; set; } = new();
	[Property] public List<bool> LightRoom { get; set; } = new();	// small light of one room: burns only near by, see MaxRoomLamps
	[Property] public List<Vector3> WayMins { get; set; } = new();
	[Property] public List<Vector3> WayMaxs { get; set; } = new();

	// The map as it was saved, written by tools/living_saved.cs. Never read from the running scene: who joins gets the host's present state, night sky, dimmed neon and all.
	[Property] public List<Color> SavedLights { get; set; } = new();
	[Property] public List<bool> SavedLit { get; set; } = new();
	[Property] public List<Color> SavedGlows { get; set; } = new();
	[Property] public Material SavedSky { get; set; }
	[Property] public Color SavedDome { get; set; } = Color.White;
	[Property] public Rotation SavedSunTurn { get; set; } = Rotation.Identity;
	[Property] public Color SavedSun { get; set; } = Color.White;
	[Property] public Color SavedAmbient { get; set; } = Color.White;
	[Property] public Color SavedFog { get; set; } = Color.White;
	[Property] public Material Water { get; set; }	// the engine's water: gets a night colour, on this computer only
	[Property] public Color WaterDeep { get; set; }
	[Property] public Color WaterTop { get; set; }

	const int CircuitsPerFrame = 8, LightsPerFrame = 36;

	int[] on;	// 1 burns, 0 dark, -1 not looked at yet
	Color[] glowTint; Vector3[] at; Color[] colour; float[] level, target; bool[] wasOn; List<int> moving; bool[] isMoving;
	int circuit, light, live, liveRooms; float range, roomRange; bool[] room; Light[] lamps; int[] lampCircuit; float[] roof; double nextSky; Rotation lastSun; bool yielded, ready; float hour = 12;	// lamps: point lights first, then spots
	Rotation dayRotation; Color daySun, dayAmbient, dayFog; Material daySky; Color dayTint; int waterStep = -1; float night;

	/// <summary>Time of day on the map's clock, 0 to 24. Sunrise to sunset takes DayShare of the real time.</summary>
	public static float HourAt( double now )
	{
		float t = (float)(now % IronvaleData.DayLength / IronvaleData.DayLength), day = IronvaleData.DayShare, up = IronvaleData.Sunrise, down = IronvaleData.Sunset;
		return t < day ? up + t / day * (down - up) : (down + (t - day) / (1 - day) * (24 - down + up)) % 24;
	}

	/// <summary>Direction towards the sun at an hour; its z is the sine of the height. Rises in the east, stands in the south.</summary>
	public static Vector3 SunAt( float h )
	{
		float up = IronvaleData.Sunrise, down = IronvaleData.Sunset; bool day = h >= up && h < down;
		float a = day ? (h - up) / (down - up) : 1 + ((h - down + 24) % 24) / (24 - down + up); return Arc( a, IronvaleData.NoonHeight );
	}
	static Vector3 Arc( float a, float height ) { float t = a * MathF.PI, e = height * MathF.PI / 180; return new Vector3( MathF.Cos( t ), -MathF.Sin( t ) * MathF.Cos( e ), MathF.Sin( t ) * MathF.Sin( e ) ); }

	protected override void OnEnabled() => Prepare();
	protected override void OnDisabled() => Restore();

	/// <summary>Sun, sky and fog are looked up again if the terrain script has made new ones.</summary>
	void Find()
	{
		if ( !Sun.IsValid() ) Sun = Scene.Components.Get<DirectionalLight>( FindMode.EnabledInSelfAndDescendants );
		if ( !SkyBox.IsValid() ) SkyBox = Scene.Components.Get<SkyBox2D>( FindMode.EnabledInSelfAndDescendants );
		if ( !HazeFog.IsValid() ) HazeFog = Scene.Components.Get<GradientFog>( FindMode.EnabledInSelfAndDescendants );
	}

	public void Prepare()
	{
		if ( ready ) return; Find(); dim = shade = 0; shut = false; hallLamps = null;
		int points = Lights.Count, n = points + Spots.Count; lamps = new Light[n]; lampCircuit = new int[n]; roof = new float[n]; bool roofs = LightRoof.Count == n; for ( int i = 0; i < n; i++ ) { bool spot = i >= points; lamps[i] = spot ? Spots[i - points] : Lights[i]; lampCircuit[i] = spot ? SpotCircuit[i - points] : LightCircuit[i]; roof[i] = roofs ? LightRoof[i] : 1e9f; }
		on = new int[CircuitKind.Count]; for ( int i = 0; i < on.Length; i++ ) on[i] = -1;
		at = new Vector3[n]; colour = new Color[n]; level = new float[n]; target = new float[n]; wasOn = new bool[n]; isMoving = new bool[n]; moving = new List<int>(); glowTint = new Color[Glows.Count];
		for ( int i = 0; i < n; i++ ) { var l = lamps[i]; if ( !l.IsValid() ) continue; at[i] = l.WorldPosition; colour[i] = SavedLights.Count == n ? SavedLights[i] : l.LightColor; wasOn[i] = SavedLit.Count == n ? SavedLit[i] : l.Enabled; level[i] = target[i] = l.Enabled ? 1 : 0; }
		lampGain = new float[n]; for ( int i = 0; i < n; i++ ) lampGain[i] = IronvaleData.NightGain( IronvaleData.Kinds[CircuitKind[lampCircuit[i]]].Name );
		for ( int i = 0; i < Glows.Count; i++ ) { var r = Glow( i ); if ( SavedGlows.Count == Glows.Count ) glowTint[i] = SavedGlows[i]; else if ( r is not null ) glowTint[i] = r.Tint; }
		range = IronvaleData.MaxLampRange * 39.37f; roomRange = IronvaleData.RoomLampRange * 39.37f; room = new bool[n]; if ( LightRoom.Count == n ) for ( int i = 0; i < n; i++ ) room[i] = LightRoom[i]; circuit = light = live = liveRooms = 0; nextSky = 0; yielded = false;
		if ( Sun.IsValid() ) { dayRotation = lastSun = Sun.WorldRotation; daySun = Sun.LightColor; dayAmbient = Sun.SkyColor; }
		if ( HazeFog.IsValid() ) dayFog = HazeFog.Color;
		if ( SkyBox.IsValid() ) { daySky = SkyBox.SkyMaterial; dayTint = SkyBox.Tint; }
		if ( SavedSky is not null ) { dayRotation = SavedSunTurn; daySun = SavedSun; dayAmbient = SavedAmbient; dayFog = SavedFog; daySky = SavedSky; dayTint = SavedDome; }
		waterStep = -1;
		ready = true;
	}

	/// <summary>Everything back to the fixed daylight with all lamps burning, as the scene was saved.</summary>
	public void Restore()
	{
		if ( !ready ) return; ready = false; if ( Sun.IsValid() ) Sun.ShadowBias = 0; dim = 0; shut = false; Unshade(); NightWater( 0 );
		if ( DriveSun && !yielded )
		{
			if ( Sun.IsValid() ) { Sun.WorldRotation = dayRotation; Sun.LightColor = daySun; Sun.SkyColor = dayAmbient; }
			if ( HazeFog.IsValid() ) HazeFog.Color = dayFog;
			if ( SkyBox.IsValid() ) { SkyBox.SkyMaterial = daySky; SkyBox.Tint = dayTint; }
		}
		for ( int c = 0; c < on.Length; c++ ) SetCircuit( c, 1, true );
		for ( int i = 0; i < Panes.Count; i++ ) if ( Panes[i].IsValid() ) Panes[i].Enabled = false;
		for ( int i = 0; i < lamps.Length; i++ ) if ( lamps[i].IsValid() ) { lamps[i].LightColor = colour[i]; lamps[i].Enabled = wasOn[i]; }
	}

	protected override void OnUpdate()
	{
		if ( !ready ) return;
		House( Time.Delta ); var now = IronvaleClock.Now();
		if ( now >= nextSky || nextSky - now > 1 ) { nextSky = now + .1; hour = testHour >= 0 ? testHour : IronvaleTime.HourAt( now ); if ( DriveSun ) Sky(); IronvaleSkyState.Now.Tell( Sun, SkyBox, HazeFog ); if ( Scene.Camera.IsValid() ) Bias( Scene.Camera.WorldPosition, .2f ); }
		if ( !DriveLamps ) return;
		int n = on.Length; for ( int i = 0; i < CircuitsPerFrame && n > 0; i++ ) { if ( ++circuit >= n ) circuit = 0; int want = Burns( circuit, hour ) && !(IronvaleTime.State.Blackout && IronvaleData.Kinds[CircuitKind[circuit]].Name != "always") ? 1 : 0; if ( want != on[circuit] ) SetCircuit( circuit, want, false ); }
		var eye = Scene.Camera; if ( eye.IsValid() ) Deal( eye.WorldPosition, LightsPerFrame );
		FadeLamps( Time.Delta * 2.5f );
	}

	// ------------------------------------------------------------------ sky
	public void Sky()
	{
		if ( !Sun.IsValid() ) return;
		if ( yielded || Sun.WorldRotation.Distance( lastSun ) > .05f )	// somebody else moves the sun: leave it alone, but let the lamps follow it
		{
			yielded = true; float h = -Sun.WorldRotation.Forward.z; hour = h > .05f ? 12 : h < -.03f ? 21.5f : 19.8f; return;
		}
		var sun = SunAt( hour ); float height = MathF.Asin( Math.Clamp( sun.z, -1, 1 ) ) * 180 / MathF.PI; var rows = IronvaleData.SkySteps; int k = 0;
		while ( k < rows.Length - 2 && height > rows[k + 1].Height ) k++;
		float f = Math.Clamp( (height - rows[k].Height) / (rows[k + 1].Height - rows[k].Height), 0, 1 );
		var light = Color.Lerp( rows[k].Sun, rows[k + 1].Sun, f ); var dir = sun;
		if ( height < -8 )
		{
			float night = 24 - IronvaleData.Sunset + IronvaleData.Sunrise; dir = Arc( .06f + .88f * ((hour - IronvaleData.Sunset + 24) % 24) / night, IronvaleData.MoonHeight );
			float m = Math.Clamp( (-8 - height) / 6, 0, 1 ); light = new Color( IronvaleData.Moon.r * m, IronvaleData.Moon.g * m, IronvaleData.Moon.b * m );
		}
		Sun.WorldRotation = Rotation.LookAt( dir * -1 ); lastSun = Sun.WorldRotation; Sun.LightColor = light; plainAmbient = Color.Lerp( rows[k].Ambient, rows[k + 1].Ambient, f ); setAmbient = shade > 0 ? Color.Lerp( plainAmbient, rows[0].Ambient, shade ) : plainAmbient; Sun.SkyColor = setAmbient;
		if ( HazeFog.IsValid() ) HazeFog.Color = Color.Lerp( rows[k].Fog, rows[k + 1].Fog, f );
		NightWater( Math.Clamp( (-4 - height) / 6, 0, 1 ) );
		// The day picture of the sky darkens with the sun. The engine's star sky draws its stars at any hour, so it is used only while it is truly night.
		if ( SkyBox.IsValid() ) { bool stars = height < -8 && SkyMaterial is not null; var m = stars ? SkyMaterial : daySky; if ( SkyBox.SkyMaterial != m ) SkyBox.SkyMaterial = m; plainDome = stars ? Color.White : Color.Lerp( rows[k].Dome, rows[k + 1].Dome, f ); SkyBox.Tint = shade > 0 && !stars ? Color.Lerp( plainDome, rows[0].Dome, shade ) : plainDome; }
	}

	float open = 1;	// 1 under the open sky, 0 under a roof or in the ground
	/// <summary>Bias of the sun's shadow, on this computer. Without it the terrain shadows itself in saw-tooth patches on hillsides and sand; with it sunlight creeps into rooms along the ceiling. So: outdoors .008, more while the sun is low; under a roof -.003, which also closes the last saw-tooth band under the ceiling.</summary>
	void Bias( Vector3 eye, float step )
	{
		if ( !Sun.IsValid() ) return; bool roof = Scene.Trace.Ray( eye, eye + Vector3.Up * 3000 ).WithTag( "world" ).Run().Hit; open = Toward( open, roof ? 0 : 1, step );
		float height = MathF.Asin( Math.Clamp( -Sun.WorldRotation.Forward.z, -1, 1 ) ) * 180 / MathF.PI; Sun.ShadowBias = open * (.008f + .012f * Math.Clamp( 1 - height / 25, 0, 1 ));
	}

	float[] lampGain;	// per lamp: what it gains from day to night
	float Gain( int l ) => IronvaleData.Kinds[CircuitKind[lampCircuit[l]]].Boost * (1 + (lampGain[l] - 1) * night) * (dim > 0 && hallLamp[l] ? 1 - dim * (1 - LampsLeft) : 1);

	/// <summary>0 the water as the engine made it, 1 night. Twenty steps, so that the material is touched rarely.</summary>
	void NightWater( float share )
	{
		int step = (int)(share * 20 + .5f); if ( step == waterStep ) return; bool first = waterStep < 0; waterStep = step; float f = night = step / 20f;
		if ( lampGain is not null ) for ( int i = 0; i < level.Length; i++ ) if ( level[i] > 0 && lamps[i].IsValid() ) lamps[i].LightColor = colour[i] * (level[i] * Gain( i ));
		if ( Water is null || first && step == 0 ) return;
		Water.Set( "WaterFogColor", Color.Lerp( WaterDeep, IronvaleData.NightWater, f ) ); Water.Set( "SurfaceColor", Color.Lerp( WaterTop, IronvaleData.NightWater, f ) );
	}

	// ------------------------------------------------------------------ house lights of the cinema
	const float DimSeconds = 3, ShadeSeconds = .5f, LampsLeft = .03f;	// time to fade; time to get used to the dark on coming in, and back; what is left of the lamps
	float dim, shade, testHour = -1; bool shut; bool[] hallLamp, hallCircuit; List<int> hallLamps, hallCircuits; Color plainAmbient, setAmbient, plainDome;

	/// <summary>While a film is on, the lamps in the hall fade for everybody, and for players inside also the daylight that the engine adds everywhere: ambient light and sky. Outside nothing changes.
	/// Colours are always computed in one place (Gain, Sky), so nothing fights. With another day and night system on the map (DriveSun or DriveLamps off, or a sun moved by somebody else) the hall stays as it is.</summary>
	void House( float step )
	{
		var s = IronvaleClock.State; bool mine = DriveSun && DriveLamps && !yielded;
		float d = mine ? Toward( dim, s.Film ? 1 : 0, step / DimSeconds ) : 0;
		if ( d != dim )
		{
			if ( hallLamps is null ) FindHall( s.HallMins, s.HallMaxs ); dim = d; bool dark = dim > .5f;
			foreach ( var l in hallLamps ) if ( level[l] > 0 && lamps[l].IsValid() ) lamps[l].LightColor = colour[l] * (level[l] * Gain( l ));
			if ( dark != shut ) { shut = dark; foreach ( var c in hallCircuits ) if ( on[c] >= 0 ) SetCircuit( c, on[c], false ); }
		}
		if ( !mine ) { Unshade(); return; }
		float v = Toward( shade, s.InHall ? dim : 0, step / ShadeSeconds ); if ( v != shade ) { shade = v; nextSky = 0; }	// Sky runs in this frame
	}

	static float Toward( float from, float to, float step ) => from < to ? MathF.Min( to, from + step ) : MathF.Max( to, from - step );

	/// <summary>Daylight back at once, unless somebody else has set it meanwhile.</summary>
	void Unshade()
	{
		if ( shade <= 0 ) return; shade = 0;
		if ( Sun.IsValid() ) { var a = Sun.SkyColor; if ( MathF.Abs( a.r - setAmbient.r ) + MathF.Abs( a.g - setAmbient.g ) + MathF.Abs( a.b - setAmbient.b ) < .01f ) Sun.SkyColor = plainAmbient; }
		if ( SkyBox.IsValid() && SkyBox.SkyMaterial == daySky ) SkyBox.Tint = plainDome;
	}

	/// <summary>Lamps inside the box, and the circuits whose lamps, glasses and lit faces all lie inside. Looked up once, when the first film starts.</summary>
	void FindHall( Vector3 lo, Vector3 hi )
	{
		hallLamps = new List<int>(); hallCircuits = new List<int>(); hallLamp = new bool[lamps.Length]; int n = on.Length; hallCircuit = new bool[n]; var outside = new bool[n]; var inside = new bool[n];
		for ( int i = 0; i < lamps.Length; i++ ) { int c = lampCircuit[i]; if ( lamps[i].IsValid() && Within3( at[i], lo, hi ) ) { hallLamp[i] = true; hallLamps.Add( i ); inside[c] = true; } else outside[c] = true; }
		for ( int c = 0; c < n; c++ )
		{
			if ( outside[c] || IronvaleData.Kinds[CircuitKind[c]].Name != "venue" ) continue; bool all = true, some = inside[c];
			for ( int i = LensFirst[c]; all && i < LensFirst[c + 1]; i++ ) if ( Lenses[i].IsValid() ) { if ( Within3( Lenses[i].WorldPosition, lo, hi ) ) some = true; else all = false; }
			for ( int i = GlowFirst[c]; all && i < GlowFirst[c + 1]; i++ ) if ( Glows[i].IsValid() ) { if ( Within3( Glows[i].WorldPosition, lo, hi ) ) some = true; else all = false; }
			if ( all && some ) { hallCircuit[c] = true; hallCircuits.Add( c ); }
		}
	}

	static bool Within3( Vector3 p, Vector3 lo, Vector3 hi ) => p.x > lo.x && p.y > lo.y && p.z > lo.z && p.x < hi.x && p.y < hi.y && p.z < hi.z;

	/// <summary>For tests only: hold the light at an hour on this computer while everything else runs on; negative lets the clock go on.</summary>
	public void TestHour( float h ) { testHour = h; nextSky = 0; }

	/// <summary>For tests only: what the hall does.</summary>
	public string HallReport()
	{
		float most = 0; int lit = 0; if ( hallLamps is not null ) foreach ( var l in hallLamps ) if ( lamps[l].IsValid() && lamps[l].Enabled ) { lit++; most = MathF.Max( most, lamps[l].LightColor.r ); }
		var a = Sun.IsValid() ? Sun.SkyColor : Color.Black; return $"hour {hour:0.0}, film {IronvaleClock.State.Film}, in hall {IronvaleClock.State.InHall}, dim {dim:0.00}, shade {shade:0.00}, ambient {a.r:0.000} {a.g:0.000} {a.b:0.000}, hall lamps {(hallLamps is null ? -1 : hallLamps.Count)} lit {lit} brightest {most:0.00}, hall circuits {(hallCircuits is null ? -1 : hallCircuits.Count)} glasses dark {shut}, left to somebody else {yielded}";
	}

	// ------------------------------------------------------------------ lamps
	static bool Within( float h, float from, float to ) { float span = (to - from + 48) % 24, t = (h - from + 48) % 24; return t < span; }

	/// <summary>Does this circuit burn at this hour? The same answer on every computer, every day.</summary>
	public bool Burns( int c, float h )
	{
		var k = IronvaleData.Kinds[CircuitKind[c]]; if ( k.To - k.From >= 24 ) return true;
		int s = CircuitSeed[c]; float a = s % 100 * .01f, b = s / 100 % 100 * .01f;
		float d = s * 7919 % 10007 / 10007f; bool empty = k.Spread > 2 && d >= k.Late && d < k.Late + IronvaleData.DarkRooms;	// a wide spread marks rooms with habits: homes and windows
		if ( !empty && Within( h, k.From + (a - .5f) * k.Spread, k.To + (b - .5f) * k.Spread ) ) return true;
		if ( d < k.Late && Within( h, 19.6f, 6.4f ) ) return true;
		return d > 1 - k.Day;
	}

	ModelRenderer Glow( int i ) => Glows[i].IsValid() ? Glows[i].Components.Get<ModelRenderer>() : null;

	void SetCircuit( int c, int state, bool asSaved )
	{
		on[c] = state; bool burn = state == 1 && !(shut && hallCircuit[c]);	// lamp glasses of the hall go dark with the house lights; the circuit itself keeps its hours
		for ( int i = LensFirst[c]; i < LensFirst[c + 1]; i++ )
		{
			var r = Lenses[i]; if ( !r.IsValid() ) continue; int k = LensType[i]; var twin = ModelOff[k];
			if ( twin is null ) { r.MaterialGroup = asSaved ? "default" : burn ? VersionOn[k] : VersionOff[k]; continue; }
			var m = burn ? ModelOn[k] : twin; if ( r.Model == m ) continue; var version = r.MaterialGroup; r.Model = m; r.MaterialGroup = version;
		}
		for ( int i = GlowFirst[c]; i < GlowFirst[c + 1]; i++ ) { var r = Glow( i ); if ( r is not null ) { var t = glowTint[i]; r.Tint = burn ? t : new Color( .03f + t.r * .07f, .03f + t.g * .07f, .03f + t.b * .07f, t.a ); } }
		for ( int i = PaneFirst[c]; i < PaneFirst[c + 1]; i++ ) if ( Panes[i].IsValid() ) Panes[i].Enabled = burn;
	}

	/// <summary>Looks at the next few lights: is it lit, and near enough? The range shrinks where there are more lamps than allowed at once.</summary>
	public void Deal( Vector3 eye, int count )
	{
		int n = lamps.Length; if ( n == 0 ) return; bool roofs = true; for ( int i = 0; roofs && i < WayMins.Count; i++ ) if ( Within3( eye, WayMins[i], WayMaxs[i] ) ) roofs = false;
		for ( int q = 0; q < count; q++ )
		{
			if ( ++light >= n )
			{
				light = 0; range = Reach( range, live, IronvaleData.MaxLiveLamps, IronvaleData.MaxLampRange * 39.37f ); roomRange = Reach( roomRange, liveRooms, IronvaleData.MaxRoomLamps, IronvaleData.RoomLampRange * 39.37f );
				live = liveRooms = 0;
			}
			int c = lampCircuit[light]; float want = 0;
			if ( on[c] != 0 && !(roofs && eye.z > roof[light]) ) {
				var v = at[light] - eye; if ( room[light] ) { v.z *= 2.5f; want = Math.Clamp( (roomRange - v.Length) / (roomRange * .3f), 0, 1 ); if ( want > 0 ) liveRooms++; }
				else { float d = v.Length * IronvaleData.Kinds[CircuitKind[c]].Weight; want = Math.Clamp( (range - d) / (range * .25f), 0, 1 ); if ( want > 0 ) live++; }
			}
			if ( want != target[light] ) { target[light] = want; if ( !isMoving[light] ) { isMoving[light] = true; moving.Add( light ); } }
		}
	}

	/// <summary>The range shrinks where more lamps burn than allowed, and grows back slowly.</summary>
	static float Reach( float range, int live, int allowed, float most ) => live > allowed ? range * MathF.Max( .6f, MathF.Sqrt( allowed / (float)live ) * .97f ) : live < allowed * .85f ? MathF.Min( most, range * 1.06f ) : range;

	public void FadeLamps( float step )
	{
		for ( int i = moving.Count - 1; i >= 0; i-- )
		{
			int l = moving[i]; float v = level[l], t = target[l]; v = v < t ? MathF.Min( t, v + step ) : MathF.Max( t, v - step ); level[l] = v;
			var p = lamps[l]; if ( p.IsValid() ) { if ( v <= 0 ) p.Enabled = false; else { p.LightColor = colour[l] * (v * Gain( l )); if ( !p.Enabled ) p.Enabled = true; } }
			if ( v == t ) { isMoving[l] = false; moving.RemoveAt( i ); }
		}
	}

	// ------------------------------------------------------------------ used by tools/living_preview.py and the play test
	/// <summary>Shows an hour at once, seen from a point in world units. Call Restore() afterwards.</summary>
	public void Preview( float h, Vector3 eye )
	{
		Prepare(); hour = h; if ( Sun.IsValid() ) lastSun = Sun.WorldRotation; if ( DriveSun ) Sky(); Bias( eye, 1 );
		for ( int c = 0; c < on.Length; c++ ) { int want = Burns( c, h ) ? 1 : 0; if ( want != on[c] ) SetCircuit( c, want, false ); }
		for ( int i = 0; i < 12; i++ ) Deal( eye, lamps.Length ); FadeLamps( 2 );
	}

	/// <summary>One line for the console: hour, live lights, range, circuits that burn.</summary>
	public string Report()
	{
		int burning = 0, lit = 0; for ( int i = 0; i < on.Length; i++ ) if ( on[i] == 1 ) burning++; for ( int i = 0; i < lamps.Length; i++ ) if ( lamps[i].IsValid() && lamps[i].Enabled ) lit++;
		return $"hour {hour:0.00}, {lit} of {lamps.Length} lights live, range {range / 39.37f:0} m, rooms {roomRange / 39.37f:0} m, {burning} of {on.Length} circuits burn, sun left to somebody else: {yielded}";
	}
}
