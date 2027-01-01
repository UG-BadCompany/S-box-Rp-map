// Moving water for every fountain that shoots or spills: engine particles, never faces or models (user, 2026-12-29: "the water that shooting is water not some props").
// Root "Fountain Water". Run after the area scripts: python sb.py cs lib.cs fountains.cs   Images: make_drop.py. Metres in.
var fx = new Dictionary<string, Sprite>(); var fxDir = System.IO.Path.Combine( Project.Current.GetAssetsPath(), "materials", "ironvale_fx" );
foreach ( var n in new[] { "water_drop", "water_puff" } )
{
	var png = System.IO.Path.Combine( fxDir, n + ".png" ); if ( Editor.AssetSystem.FindByPath( png ) is null ) Editor.AssetSystem.RegisterFile( png );
	var file = System.IO.Path.Combine( fxDir, n + ".sprite" ); Sprite got = null;
	for ( int k = 0; k < 30 && got is null; k++ )
	{
		var asset = Editor.AssetSystem.FindByPath( file ) ?? (System.IO.File.Exists( file ) ? Editor.AssetSystem.RegisterFile( file ) : null);
		if ( asset is null ) { var tex = Texture.Load( $"materials/ironvale_fx/{n}.png" ); if ( tex is not null && tex.IsValid() && !tex.IsError ) { asset = Editor.AssetSystem.CreateResource( "sprite", file ); asset?.SaveToDisk( Sprite.FromTexture( tex ) ); } }
		if ( asset is not null ) { if ( !asset.IsCompiledAndUpToDate ) asset.Compile( true ); got = ResourceLibrary.Get<Sprite>( $"materials/ironvale_fx/{n}.sprite" ) ?? asset.LoadResource<Sprite>(); }
		if ( got is null ) await System.Threading.Tasks.Task.Delay( 500 );
	}
	fx[n] = got ?? throw new Exception( n + ".sprite did not load" );
}
var root = Root( "Fountain Water" ); int effects = 0, most = 0; const float G = 9.81f;
ParticleFloat Rnd( float a, float b ) => new ParticleFloat { Type = ParticleFloat.ValueType.Range, Evaluation = ParticleFloat.EvaluationType.Particle, ConstantA = a, ConstantB = b };

// One effect: count per second, life in seconds, size in metres, start speed. The particle's own gravity bends the path.
(GameObject go, ParticleEffect e) Fx( string name, GameObject parent, Vector3 at, float rate, float life, float size, string sprite, float alpha, float gravity, float stretch )
{
	var go = new GameObject( false, name ); go.Parent = parent; go.WorldPosition = at * U; go.Tags.Add( "world" ); var e = go.Components.Create<ParticleEffect>();
	e.MaxParticles = (int)(rate * life * 1.25f) + 4; e.Lifetime = Rnd( life * .94f, life * 1.06f ); e.PreWarm = life; e.ApplyShape = true; e.Scale = Rnd( size * U * .7f, size * U * 1.3f ); e.ApplyColor = true; e.ApplyAlpha = true; e.Tint = Color.White; e.Alpha = Rnd( alpha * .7f, alpha );
	e.Force = gravity > 0; e.ForceDirection = Vector3.Down * gravity * U; e.ForceScale = 1; e.Collision = false;
	var r = go.Components.Create<ParticleSpriteRenderer>(); r.Sprite = fx[sprite]; r.Lighting = false; r.Shadows = false; r.Additive = false; r.SortMode = ParticleSpriteRenderer.ParticleSortMode.Unsorted; r.DepthFeather = sprite == "water_puff" ? 6 : 0;
	if ( stretch > 0 ) { r.FaceVelocity = true; r.VelocityStretch = true; r.StretchTime = stretch; r.StretchLengthLimits = new Vector2( size * U, .55f * U ); r.StretchFadeIn = 0; }   // a falling drop is seen as a streak
	effects++; most += e.MaxParticles; return (go, e);
}
// Water spilling over a round rim: radius, height of the rim, height of the water below, speed outwards.
void Spill( GameObject p, Vector3 c, float r, float z, float zWater, float outward, float perMetre )
{
	float life = MathF.Sqrt( 2 * (z - zWater) / G ), len = MathF.Tau * r; var (g, e) = Fx( "Spill", p, c.WithZ( z ), len * perMetre * 2.6f, life, .026f, "water_drop", .62f, G, .075f );
	var k = g.Components.Create<ParticleRingEmitter>(); k.Radius = r * U; k.Thickness = .02f * U; k.Flatness = 1; k.Angle = 360; k.VelocityFromCenter = Rnd( outward * U * .8f, outward * U * 1.2f ); k.VelocityFromRing = 0; k.Loop = true; k.Rate = len * perMetre * 2.6f; k.Duration = 5; g.Enabled = true;
	Mist( p, c, r + outward * life, zWater + .05f, len );
}
// Fine spray and drops where a stream meets the water.
void Mist( GameObject p, Vector3 c, float r, float z, float len )
{
	var (g, e) = Fx( "Spray", p, c.WithZ( z ), len * 5, .6f, .22f, "water_puff", .32f, 1.2f, 0 ); var k = g.Components.Create<ParticleRingEmitter>(); k.Radius = r * U; k.Thickness = .08f * U; k.Flatness = 1; k.Angle = 360; k.VelocityFromCenter = 0; k.VelocityFromRing = Rnd( 0, .25f * U ); k.Loop = true; k.Rate = len * 5; k.Duration = 5;
	e.InitialVelocity = new ParticleVector3 { X = 0, Y = 0, Z = Rnd( .2f * U, .7f * U ) }; g.Enabled = true;
}
// A jet from a nozzle: direction and speed at the start, height of the water it falls back into.
void Jet( GameObject p, Vector3 at, Vector3 dir, float speed, float zWater, float rate, float size = .05f, float spread = 1.2f )
{
	float vz = dir.Normal.z * speed, h = at.z - zWater, life = (vz + MathF.Sqrt( vz * vz + 2 * G * MathF.Max( 0, h ) )) / G;
	var (g, e) = Fx( "Jet", p, at, rate * 1.7f, life, size * .6f, "water_drop", .7f, G, .06f ); g.WorldRotation = Rotation.LookAt( dir ); var k = g.Components.Create<ParticleConeEmitter>(); k.ConeAngle = spread; k.ConeNear = .3f; k.ConeFar = 6; k.InVolume = false; k.OnEdge = false; k.Loop = true; k.Rate = rate * 1.7f; k.Duration = 5; k.VelocityMultiplier = 1; k.VelocityRandom = 0;
	e.StartVelocity = Rnd( speed * U * .97f, speed * U * 1.03f ); g.Enabled = true;
}
GameObject Group( string n, Vector3 c ) { var g = new GameObject( true, n ); g.Parent = root; g.WorldPosition = c * U; return g; }

// ---- the tiered fountain model (fountain_town): water levels .6, 2.22 and 3.62 m, rims 5.21, 2.42 and 1.2 m at scale 1
void Town( string name, float x, float y, float z, float k, int arcs )
{
	var c = V3( x, y, z ); var g = Group( name, c ); Spill( g, c, 2.46f * k, z + 2.24f * k, z + .6f * k, .5f * MathF.Sqrt( k ), 34 / MathF.Sqrt( k ) ); Spill( g, c, 1.24f * k, z + 3.64f * k, z + 2.22f * k, .42f * MathF.Sqrt( k ), 36 / MathF.Sqrt( k ) );
	Jet( g, V3( x, y, z + 3.95f * k ), Vector3.Up, 4.2f * MathF.Sqrt( k ), z + 3.62f * k, 150, .055f, 3.2f );
	for ( int i = 0; i < arcs; i++ ) { var d = Rotation.FromYaw( i * 360f / arcs ).Forward; Jet( g, c + d * 4.7f * k + Vector3.Up * .64f * k, d * -1.9f + Vector3.Up * 5.6f, 5.9f * MathF.Sqrt( k ), z + .6f * k, 60, .045f, .9f ); }
	Mist( g, c, 2.9f * k, z + .68f * k, 14 * k );
}
Vector3 V3( float x, float y, float z ) => new( x, y, z );
Town( "Union Square fountain", -166, -135.7f, 43, 1, 12 );
Town( "Villa fountain", 889, -813.4f, 68.04f, .52f, 0 );
Town( "Exchange Court fountain", -278.3f, -212.2f, 43.2f, .62f, 0 );
{   // city hall: two bowls and a jet from the finial (dt_civic.cs: rims 2.1 and 1.02 m; P is the plaza's height)
	float x = float.NaN, y = 0, P = 0; var f = scene.Children.FirstOrDefault( q => q.Name == "Downtown Civic" )?.Children.FirstOrDefault( q => q.Name == "Fountain" ); var b = f?.Children.FirstOrDefault( q => q.Name == "limeS" )?.GetBounds();
	if ( b is BBox bb ) { x = bb.Center.x / U; y = bb.Center.y / U; P = bb.Maxs.z / U - 4.1f; }
	if ( float.IsNaN( x ) ) throw new Exception( "city hall fountain not found" ); var c = V3( x, y, P ); var g = Group( "City Hall fountain", c );
	Spill( g, c, 2.12f, P + 2.42f, P + .66f, .5f, 34 ); Spill( g, c, 1.04f, P + 3.5f, P + 2.38f, .42f, 36 ); Jet( g, c + Vector3.Up * 4.1f, Vector3.Up, 4.4f, P + 3.49f, 150, .055f, 3 );
}
return new { effects, most, fountains = root.Children.Select( c => $"{c.Name} {c.WorldPosition / U:0.0}: {c.Children.Count}" ).ToArray() };
