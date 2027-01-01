using Sandbox;
using System;

/// <summary>What IronvaleDayNight has set for the map, for the 3D skybox. One object for the whole game: scripts may keep only readonly static fields.</summary>
public sealed class IronvaleSkyState
{
	public static readonly IronvaleSkyState Now = new();
	public bool Known;
	public Rotation SunTurn;
	public Color SunColor;
	public Color Ambient;
	public Color Haze;
	public Color Dome;
	public Material Sky;
	public Color SeaGlow = new Color( .055f, .186f, .186f );	// own colour of the far sea, set by IronvaleSky, used by IronvaleSeaVeil too

	public void Tell( DirectionalLight s, SkyBox2D b, GradientFog f )
	{
		if ( s.IsValid() ) { SunTurn = s.WorldRotation; SunColor = s.LightColor; Ambient = s.SkyColor; }
		if ( b.IsValid() ) { Sky = b.SkyMaterial; Dome = b.Tint; }
		if ( f.IsValid() ) Haze = f.Color;
		Known = s.IsValid() && b.IsValid() && f.IsValid();
	}
}

/// <summary>Stands in the 3D skybox scene (scenes/ironvale_sky.scene): gives the far ranges and islands the sun, sky and haze of the map. Nothing on the network.</summary>
[Title( "Ironvale Skybox Light" ), Category( "Ironvale" ), Icon( "landscape" )]
public sealed class IronvaleSky : Component
{
	DirectionalLight sun; SkyBox2D box; GradientFog fog; ModelRenderer sea; float seaNight = -1, seaTone = -1;

	protected override void OnUpdate()
	{
		var s = IronvaleSkyState.Now; if ( !s.Known ) return;
		if ( !sun.IsValid() ) sun = Scene.Components.Get<DirectionalLight>( FindMode.EnabledInSelfAndDescendants );
		if ( !box.IsValid() ) box = Scene.Components.Get<SkyBox2D>( FindMode.EnabledInSelfAndDescendants );
		if ( !fog.IsValid() ) fog = Scene.Components.Get<GradientFog>( FindMode.EnabledInSelfAndDescendants );
		if ( sun.IsValid() ) { sun.WorldRotation = s.SunTurn; sun.LightColor = s.SunColor; sun.SkyColor = s.Ambient; }
		if ( box.IsValid() ) { if ( s.Sky is not null && box.SkyMaterial != s.Sky ) box.SkyMaterial = s.Sky; box.Tint = s.Dome; }
		// The real water keeps a colour of its own in any light, by night another one (NightWater in ironvale_daynight.csx). The open sea does the same, black but for this glow: otherwise a hard step shows at dusk and by night where the real sea ends. Day, low sun and night: colours fitted to pictures of the join (the shader reads them as sRGB); the day one also stands in edge_sea.py.
		if ( !sea.IsValid() ) foreach ( var r in Scene.Components.GetAll<ModelRenderer>( FindMode.EnabledInSelfAndDescendants ) ) { if ( r.GameObject.Name == "Open Sea" ) sea = r; }
		if ( sea.IsValid() && sea.MaterialOverride is not null )
		{
			bool stars = s.Sky is not null && s.Sky.Name.Contains( "atmosphere" ); float height = MathF.Asin( Math.Clamp( -s.SunTurn.Forward.z, -1, 1 ) ) * 180 / MathF.PI, want = stars ? 1 : Math.Clamp( (-4 - height) / 6, 0, 1 );
			float next = seaNight < 0 ? want : seaNight + Math.Clamp( want - seaNight, -Time.Delta * .1f, Time.Delta * .1f );
			float low = stars ? 0 : Math.Clamp( 1 - height / 12, 0, 1 ), tone = next * 10 + low; seaNight = next;
			if ( MathF.Abs( tone - seaTone ) > .004f ) { seaTone = tone; s.SeaGlow = Color.Lerp( Color.Lerp( new Color( .055f, .186f, .186f ), new Color( .07f, .203f, .168f ), low ), new Color( .083f, .158f, .221f ), next ); sea.MaterialOverride.Set( "g_vSelfIllumTint", s.SeaGlow ); }
		}
		if ( fog.IsValid() ) fog.Color = new Color( s.Haze.r * .78f, s.Haze.g * .97f, s.Haze.b * 1.12f, MathF.Min( 1, s.Haze.a * 1.25f ) );	// a little bluer than the map's haze, so that the far sea ends in the sky and not in a grey edge
	}
}

/// <summary>Over the real sea lies a ring that follows this player's camera: from about 1300 m on the real water goes over into the look of the skybox sea, before it ends or the camera's far limit cuts it off. Only a picture: nothing on the network, no collision, two draws.</summary>
[Title( "Ironvale Sea Veil" ), Category( "Ironvale" ), Icon( "water" )]
public sealed class IronvaleSeaVeil : Component
{
	[Property] public ModelRenderer Veil { get; set; }	// solid
	[Property] public ModelRenderer Soft { get; set; }	// its fading inner part, a child of it
	[Property] public float SeaLevel { get; set; } = 314.96f;	// units
	[Property] public float SeaEnd { get; set; } = 142441f;	// the real sea ends this far from the middle of the map, west, east and south
	Color was;

	protected override void OnUpdate() { if ( Scene.Camera.IsValid() ) Follow( Scene.Camera.WorldPosition, Scene.Camera.ZFar ); }

	/// <summary>Puts the ring under an eye that sees so far.</summary>
	public void Follow( Vector3 eye, float far )
	{
		if ( !Veil.IsValid() ) return;
		float up = eye.z - SeaLevel; bool show = up > 20; if ( Veil.GameObject.Enabled != show ) Veil.GameObject.Enabled = show; if ( !show ) return;	// under water there is nothing to hide
		float reach = MathF.Sqrt( MathF.Max( far * far - up * up, far * far * .1f ) ), wide = Math.Clamp( MathF.Min( reach * .8f, (SeaEnd - MathF.Abs( eye.x )) * .96f ), 11000, 90551 ), deep = Math.Clamp( MathF.Min( reach * .8f, (eye.y + SeaEnd) * .96f ), 11000, 90551 );	// 90551 units = 2300 m, where the model is solid. An ellipse: from the islands the sea ends soon in the south, but goes on far to the east and west
		Veil.WorldPosition = new Vector3( eye.x, eye.y, SeaLevel + 18 ); Veil.WorldScale = new Vector3( wide / 90551, deep / 90551, 1 );
		var c = IronvaleSkyState.Now.SeaGlow; if ( c != was && Veil.MaterialOverride is not null ) { was = c; Veil.MaterialOverride.Set( "g_vSelfIllumTint", c ); if ( Soft.IsValid() ) Soft.MaterialOverride?.Set( "g_vSelfIllumTint", c ); }
	}
}
