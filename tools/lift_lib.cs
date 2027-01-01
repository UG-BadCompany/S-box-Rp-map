// Builder for lifts, joined between lib.cs and lifts.cs (or lifts_bench.cs). Models: kit_lift.py. How it works: docs/BUILD_GUIDE.md, "Elevators".
// Engine parts only: every button is a Sandbox.Mapping.Button whose OnTurnedOn holds the script below, stored in the scene. The host runs it; it is one run per lift, from the
// first press until the last request is served. At rest nothing of ours runs. Cab and leaves are network objects, so players and late joiners get their places from the host.
const string liftSource = @"
async Task Run()
{
	var root = lift; if ( root.Tags.Has( ""lift_running"" ) ) return; root.Tags.Add( ""lift_running"" );
	int n = %N%; float speed = %SPEED%; bool goods = %GOODS%; float[] level = new float[] { %LEVELS% }; float side = %SIDE%, slide = %SLIDE%, yLand = %YLAND%, yCab = %YCAB%, half = %HALF%;
	GameObject cab = null; GameObject cabL = null; GameObject cabR = null; var leafL = new GameObject[n]; var leafR = new GameObject[n];
	var call = root.Components.GetAll<Sandbox.Mapping.Button>( FindMode.EverythingInSelfAndDescendants ).ToList(); var go = call.ToList(); call.Clear(); var all = go.ToList(); go.Clear();
	foreach ( var c in root.Children ) { if ( c.Name == ""Cab"" ) cab = c; if ( c.Name == ""CabL"" ) cabL = c; if ( c.Name == ""CabR"" ) cabR = c; }
	for ( int i = 0; i < n; i++ )
	{
		foreach ( var c in root.Children ) { if ( c.Name == ""L"" + i ) leafL[i] = c; if ( c.Name == ""R"" + i ) leafR[i] = c; }
		foreach ( var b in all ) { if ( b.GameObject.Name == ""Call"" + i ) call.Add( b ); if ( b.GameObject.Name == ""Go"" + i ) go.Add( b ); }
	}
	var frame = root.WorldTransform; var motor = go[0]; var scene = root.Scene;
	Vector3 Place( float x, float y, float z ) => frame.PointToWorld( new Vector3( x, y, z ) );
	void Doors( int i, float open )
	{
		float o = slide * open;
		if ( goods ) { leafL[i].WorldPosition = Place( 0, yLand, level[i] + o ); leafR[i].WorldPosition = Place( 0, yLand + 2.1f, level[i] + half + o / 2 ); return; }
		leafL[i].WorldPosition = Place( -side - o, yLand, level[i] ); leafR[i].WorldPosition = Place( side + o, yLand, level[i] );
	}
	void Car( float z, float open )
	{
		cab.WorldPosition = Place( 0, 0, z ); if ( goods ) return; float o = slide * open;
		cabL.WorldPosition = Place( -side - o, yCab, z ); cabR.WorldPosition = Place( side + o, yCab, z );
	}
	bool Asked( int i ) => call[i].IsOn || go[i].IsOn;
	bool Answer( int i ) { bool was = false; if ( call[i].IsOn && !call[i].IsAnimating ) { call[i].TurnOff(); was = true; } if ( go[i].IsOn && !go[i].IsAnimating ) { go[i].TurnOff(); was = true; } return was; }
	bool Something( float x, float y, float z, Vector3 size ) => scene.Trace.Box( size, Place( x, y, z ), Place( x, y, z + .5f ) ).IgnoreGameObjectHierarchy( root ).WithoutTags( ""world"" ).Run().Hit;
	Vector3 doorBox = %DOORBOX%; Vector3 underBox = %UNDERBOX%; float doorY = %DOORY%, cabY = %CABY%;

	// where things are now: a lift that was left half way by a host who quit is picked up from there
	float at = frame.PointToLocal( cab.WorldPosition ).z; int cur = 0; for ( int i = 1; i < n; i++ ) if ( MathF.Abs( level[i] - at ) < MathF.Abs( level[cur] - at ) ) cur = i;
	var lp = frame.PointToLocal( leafL[cur].WorldPosition ); float open = Math.Clamp( goods ? (lp.z - level[cur]) / slide : (-side - lp.x) / slide, 0f, 1f );
	int phase = 0; int to = cur; int dir = 1; float t = 0, from = at, time = 1, hold = 0; bool done = false; int beat = 0;
	if ( MathF.Abs( level[cur] - at ) > .3f ) { open = 0; phase = 4; time = 3; } else if ( open > .01f ) phase = 1;
	for ( int i = 0; i < n; i++ ) if ( i != cur || phase == 4 ) Doors( i, 0 );

	Action step = null;
	step = () =>
	{
		beat++; float dt = Time.Delta;
		if ( phase == 0 )
		{
			if ( Asked( cur ) ) { phase = 1; return; }
			int next = -1; for ( int turn = 0; turn < 2 && next < 0; turn++ ) { for ( int i = cur + dir; i >= 0 && i < n; i += dir ) if ( Asked( i ) ) { next = i; break; } if ( next < 0 ) dir = -dir; }
			if ( next < 0 ) { done = true; motor.OnComponentFixedUpdate = null; root.Tags.Remove( ""lift_running"" ); return; }
			to = next; from = level[cur]; t = 0; float way = MathF.Abs( level[to] - from ); time = MathF.Max( 1.5f * way / speed, MathF.Sqrt( way / 7.5f ) ); phase = 4;
		}
		else if ( phase == 1 )
		{
			Answer( cur ); open = MathF.Min( 1f, open + dt / %OPENTIME% ); Doors( cur, open ); Car( level[cur], open ); if ( open >= 1 ) { phase = 2; hold = 4; }
		}
		else if ( phase == 2 )
		{
			if ( Answer( cur ) ) hold = 4; hold -= dt; if ( hold <= 0 ) { if ( Something( 0, doorY, level[cur] + doorBox.z / 2 + 3, doorBox ) ) hold = .4f; else phase = 3; }
		}
		else if ( phase == 3 )
		{
			if ( Asked( cur ) || Something( 0, doorY, level[cur] + doorBox.z / 2 + 3, doorBox ) ) { phase = 1; return; }
			open = MathF.Max( 0f, open - dt / %SHUTTIME% ); Doors( cur, open ); Car( level[cur], open ); if ( open <= 0 ) phase = 0;
		}
		else
		{
			if ( level[to] < from && Something( 0, cabY, at - 8, underBox ) ) return;
			t = MathF.Min( 1f, t + dt / time ); at = from + (level[to] - from) * t * t * (3 - 2 * t); Car( at, 0 ); if ( t >= 1 ) { cur = to; phase = 1; }
		}
	};
	motor.OnComponentFixedUpdate = step;
	int seen = -1; int still = 0;
	while ( !done )
	{
		await legacyEvent.Delay( .25 ); if ( legacyEvent.Stopped || !root.IsValid() || !motor.IsValid() ) return;
		if ( done ) return; if ( beat != seen ) { seen = beat; still = 0; continue; } still++; if ( still < 20 ) continue;
		motor.OnComponentFixedUpdate = null; foreach ( var b in all ) if ( b.IsValid() ) b.TurnOff(); root.Tags.Remove( ""lift_running"" ); return;
	}
}
return Run();
";
int liftObjects = 0, liftButtons = 0;
// at = middle of the opening on the BACK of the lobby wall, at height 0; yaw 0 = the lobby lies to the south. Levels = floor heights that a player can walk out on, lowest first.
GameObject BuildLift( GameObject parent, string name, Vector3 at, float yaw, float wall, float[] levels, string labels, string panel, string cabLook, string leaf, string frame, string plate, float speed, bool goods = false, float callX = .86f, Color? light = null )
{
	var inv = System.Globalization.CultureInfo.InvariantCulture; string N( float v ) => v.ToString( "0.####", inv ) + "f"; float z0 = levels[0]; int n = levels.Length; var turn = Rotation.FromYaw( yaw );
	var lift = new GameObject( true, "Lift " + name ); lift.Parent = parent; lift.WorldPosition = (at + Vector3.Up * z0) * U; lift.WorldRotation = turn; lift.Tags.Add( "world" ); lift.NetworkMode = NetworkMode.Never;
	Vector3 W( float x, float y, float z ) => at + turn * new Vector3( x, y, 0 ) + Vector3.Up * z;
	GameObject Part( string part, string model, float x, float y, float z, float way, string version, GameObject under = null, bool net = true, bool solid = true )
	{
		var g = KitPut( model, W( x, y, z ), yaw + way, under ?? lift, version is "steel" or "green" or "black" ? null : version, 1, null, solid ); g.Name = part; foreach ( var c in g.Components.GetAll<Collider>() ) c.Static = !net && under is null;
		g.NetworkMode = net ? NetworkMode.Object : under is null ? NetworkMode.Never : NetworkMode.Snapshot; if ( net ) liftObjects++; return g;
	}
	float landY = goods ? .045f : .035f, carY = .100f, side = .2825f; bool square = MathF.Abs( MathF.Sin( yaw * MathF.PI / 180 ) ) > .5f; Vector3 Size( float x, float y, float z ) => square ? new Vector3( y, x, z ) * U : new Vector3( x, y, z ) * U; string V( Vector3 v ) => $"new Vector3( {N( v.x )}, {N( v.y )}, {N( v.z )} )";
	var source = liftSource.Replace( "\r", "" ).Replace( "%N%", n.ToString() ).Replace( "%SPEED%", N( speed * U ) ).Replace( "%GOODS%", goods ? "true" : "false" ).Replace( "%LEVELS%", string.Join( ", ", levels.Select( z => N( (z - z0) * U ) ) ) ).Replace( "%SIDE%", N( side * U ) ).Replace( "%SLIDE%", N( (goods ? 2.54f : .54f) * U ) ).Replace( "%YLAND%", N( landY * U ) ).Replace( "%YCAB%", N( carY * U ) ).Replace( "%HALF%", N( 1.27f * U ) )
		.Replace( "%DOORBOX%", V( goods ? Size( 2.9f, .30f, 2.2f ) : Size( 1.0f, .26f, 1.9f ) ) ).Replace( "%UNDERBOX%", V( goods ? Size( 3.1f, 2.8f, .04f ) : Size( 1.8f, 1.6f, .04f ) ) ).Replace( "%DOORY%", N( .06f * U ) ).Replace( "%CABY%", N( (goods ? 1.72f : 1.07f) * U ) ).Replace( "%OPENTIME%", goods ? "2.6f" : "1.5f" ).Replace( "%SHUTTIME%", goods ? "3f" : "1.9f" );
	Sandbox.Mapping.Button Press( GameObject g, string title, string say, float lampYaw )
	{
		var b = g.Components.Create<Sandbox.Mapping.Button>( false ); b.Mode = Sandbox.Mapping.Button.ButtonMode.Toggle; b.AutoReset = true; b.ResetTime = 90; b.AnimationTime = .1f; b.Move = true; b.MoveDelta = new Vector3( 0, -.008f * U, 0 ); b.OnSound = ResourceLibrary.Get<SoundEvent>( "sounds/kenney/ui/ui.button.press.sound" );
		b.TooltipTitle = b.TooltipTitleOff = title; b.TooltipDescription = b.TooltipDescriptionOff = say; b.TooltipIcon = b.TooltipIconOff = "elevator";
		var lamp = Part( "Lamp", "lift_button_lamp", 0, 0, 0, 0, null, g, false, false ); lamp.LocalPosition = new Vector3( 0, .008f * U, 0 ); lamp.LocalRotation = Rotation.Identity; b.MoveTarget = lamp;
		var raw = Json.Deserialize<Sandbox.Doo>( "{\"source\":" + System.Text.Json.JsonSerializer.Serialize( source ) + ",\"legacy\":true}" ); b.OnTurnedOn = raw.WithSource( raw.Source, new[] { System.Text.Json.JsonSerializer.Deserialize<Sandbox.Doo.SceneInput>( "{}" ) with { Name = "lift", TypeName = typeof( GameObject ).FullName, Target = new Variant( lift ) } } ); b.Enabled = true; liftButtons++; return b;
	}
	var cab = Part( "Cab", goods ? "lift_goods_cab" : "lift_cab", 0, 0, z0, 0, cabLook ); string metal = plate == "hotel" ? "hotel" : "steel";
	if ( !goods ) { Part( "CabL", "lift_leaf", -side, carY, z0, 0, leaf ); Part( "CabR", "lift_leaf", side, carY, z0, 0, leaf ); }
	// operating panel: passenger cabs on the right front return, looking into the cab; goods platform on the right side wall
	var tags = labels.Split( ' ' ); if ( tags.Length != n ) throw new Exception( $"{name}: {n} floors, {tags.Length} labels" ); int cols = n > 7 ? 2 : 1, rows = (n + cols - 1) / cols; float low = Math.Clamp( 1.25f - (rows - 1) * .046f, .85f, 1.15f ), panelYaw = goods ? -90 : 180; var pr = Rotation.FromYaw( panelYaw ); var pc = goods ? new Vector3( 1.545f, .9f, 0 ) : new Vector3( .745f, .222f, 0 );
	Part( "Panel", "lift_cop_" + panel, pc.x, pc.y, z0 + low, panelYaw, plate, cab, false, false );
	for ( int i = 0; i < n; i++ )
	{
		var q = pc + pr * new Vector3( (i % cols - (cols - 1) / 2f) * .145f + .012f, -.012f, 0 ); Press( Part( $"Go{i}", "lift_button", q.x, q.y, z0 + low + i / cols * .092f, panelYaw, metal, cab, false ), "Lift", "Go to this floor", panelYaw );
		float z = levels[i]; if ( goods ) { Part( $"L{i}", "lift_goods_gate", 0, landY, z, 0, leaf ); Part( $"R{i}", "lift_goods_gate", 0, landY + 2.1f / U, z + 1.27f, 0, leaf ); }
		else { Part( $"L{i}", "lift_leaf", -side, landY, z, 0, leaf ); Part( $"R{i}", "lift_leaf", side, landY, z, 0, leaf ); var f = Part( "Frame", "lift_frame_shaft", 0, 0, z, 0, frame, null, false ); f.WorldScale = new Vector3( 1, wall / .20f, 1 ); }
		if ( !goods ) Part( "Display", "lift_display_" + tags[i].ToLower(), 0, -wall, z + 2.43f, 0, plate, null, false, false );
		Part( "Plate", "lift_call", callX, -wall, z + 1.10f, 0, plate, null, false, false ); Press( Part( $"Call{i}", "lift_button", callX, -wall - .012f, z + 1.10f, 0, metal ), "Lift", "Calls the lift to this floor", 0 );
	}
	var l = Lamp( W( 0, goods ? 1.7f : 1.07f, z0 + 2.1f ), goods ? 4.5f : 3.2f, light ?? new Color( .42f, .40f, .36f ), cab ); l.GameObject.Name = "Cab lamp"; l.GameObject.NetworkMode = NetworkMode.Snapshot; return lift;
}
// A lift that does not run: the same leaves, frame, call panel, button and display, shut and dark, with the OUT OF SERVICE plate. No engine button, nothing that moves, nothing networked.
int deadDoors = 0;
GameObject DeadLift( GameObject parent, string name, Vector3 at, float yaw, float wall, float[] levels, string labels, string leaf, string frame, string plate, float callX = .86f )
{
	var turn = Rotation.FromYaw( yaw ); var lift = new GameObject( true, "Closed lift " + name ); lift.Parent = parent; lift.WorldPosition = (at + Vector3.Up * levels[0]) * U; lift.WorldRotation = turn; lift.Tags.Add( "world" ); lift.NetworkMode = NetworkMode.Never; var tags = labels.Split( ' ' ); if ( tags.Length != levels.Length ) throw new Exception( name + ": labels" );
	GameObject Part( string part, string model, float x, float y, float z, string version, bool solid = true ) { var g = KitPut( model, at + turn * new Vector3( x, y, 0 ) + Vector3.Up * z, yaw, lift, version is "steel" ? null : version, 1, null, solid ); g.Name = part; g.NetworkMode = NetworkMode.Never; return g; }
	for ( int i = 0; i < levels.Length; i++ )
	{
		float z = levels[i]; Part( $"L{i}", "lift_leaf", -.2825f, .035f, z, leaf ); Part( $"R{i}", "lift_leaf", .2825f, .035f, z, leaf ); Part( "Frame", "lift_frame", 0, 0, z, frame ).WorldScale = new Vector3( 1, wall / .20f, 1 );
		Part( "Display", "lift_display_" + tags[i].ToLower(), 0, -wall, z + 2.43f, plate + "_off", false ); Part( "Plate", "lift_call", callX, -wall, z + 1.10f, plate, false ); Part( "Button", "lift_button", callX, -wall - .012f, z + 1.10f, plate == "hotel" ? "hotel" : "steel" );
		Part( "Sign", "lift_sign_out", 0, -wall - .036f, z, null, false ); deadDoors++;
	}
	return lift;
}