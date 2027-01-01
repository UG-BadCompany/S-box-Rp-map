// After secrets.cs: sets the wrecks and left cars of the Hidden Places (tag "wreck") with their wheels on what is under them, and the stacked ones ("wreckstack") on the roof below. The one on the crane ("wreckhung") stays.
// Then tells for each vehicle: heights moved, slope, and what its body cuts into. Moves only these vehicles; a second run moves nothing. Run: python sb.py cs lib.cs wrecks_set.cs
var size = new Dictionary<string, (float axle, float track, float w, float l, float low, float high)>   // half wheel base, half track, and the box that must be free: width, length, from, to
{
	["wreck_saloon"] = (1.33f, .72f, 1.70f, 4.5f, .32f, .85f), ["wreck_saloon_crushed"] = (1.33f, .72f, 1.70f, 4.5f, .32f, .85f), ["car_saloon_unplated"] = (1.33f, .72f, 1.70f, 4.5f, .32f, 1.3f), ["wreck_estate"] = (1.34f, .72f, 1.70f, 4.6f, .32f, 1.3f), ["wreck_hatch"] = (1.17f, .67f, 1.58f, 3.8f, .32f, 1.3f),
	["wreck_van"] = (1.52f, .78f, 1.86f, 5f, .34f, 1.9f), ["wreck_pickup"] = (1.62f, .76f, 1.80f, 5.2f, .36f, 1.5f), ["truck_tipper"] = (2.4f, 1f, 2.4f, 7.4f, .6f, 2.4f), ["trailer_low"] = (3.6f, .9f, 2.4f, 9.4f, .5f, .95f), ["wreck_saloon_shell"] = (1.2f, .55f, 1.70f, 4.5f, .2f, 1f), ["wreck_hatch_shell"] = (1.05f, .5f, 1.58f, 3.8f, .2f, 1f),
};
var hidden = scene.Children.First( g => g.Name == "Hidden Places" ); var all = hidden.GetAllObjects( true ).Where( g => g.Tags.Has( "wreck" ) || g.Tags.Has( "wreckstack" ) || g.Tags.Has( "wreckhung" ) ).ToArray(); var rows = new List<string>(); int faults = 0;
foreach ( var g in all.OrderBy( g => g.Tags.Has( "wreck" ) ? 0 : 1 ) )
{
	cancellationToken.ThrowIfCancellationRequested(); var s = size[g.Name]; var was = g.WorldPosition; var rot = g.WorldRotation; string note = "";
	if ( g.Tags.Has( "wreck" ) )
	{
		var look = (rot * new Vector3( 0, -1, 0 )).WithZ( 0 ).Normal; var side = new Vector3( -look.y, look.x, 0 ); var h = new float[4]; int n = 0; float z = was.z / U; bool ok = true;
		foreach ( var (a, b) in new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) } ) { var p = was / U + look * a * s.axle + side * b * s.track; var t = scene.Trace.Ray( new Vector3( p.x, p.y, z + .7f ) * U, new Vector3( p.x, p.y, z - 1f ) * U ).IgnoreGameObjectHierarchy( g ).WithoutTags( "player", "wreckstack" ).Run(); ok &= t.Hit && !t.StartedSolid; h[n++] = t.HitPosition.z / U; }
		if ( !ok || h.Max() - h.Min() > .5f ) { note = $"NO EVEN GROUND ({string.Join( " / ", h.Select( v => $"{v:0.00}" ) )}), left as it was"; faults++; }
		else { float f = (h[0] + h[1]) / 2, k = (h[2] + h[3]) / 2, l = (h[0] + h[2]) / 2, r = (h[1] + h[3]) / 2; var fw = (look * s.axle * 2 + Vector3.Up * (f - k)).Normal; var lf = (side * s.track * 2 + Vector3.Up * (l - r)).Normal; g.WorldRotation = Rotation.LookAt( fw, Vector3.Cross( fw, lf ).Normal ) * Rotation.FromYaw( 90 ); g.WorldPosition = was.WithZ( (f + k) / 2 * U ); note = $"wheels {string.Join( " / ", h.Select( v => $"{v:0.000}" ) )}"; }
	}
	else if ( g.Tags.Has( "wreckstack" ) )
	{
		float gap = 99; for ( float x = -.5f; x < .6f; x += .1f ) for ( float y = -1.8f; y < 1.9f; y += .1f ) { var p = was / U + rot * new Vector3( x, y, 0 ); var t = scene.Trace.Ray( (p + Vector3.Up * .8f) * U, (p - Vector3.Up * 1.2f) * U ).IgnoreGameObjectHierarchy( g ).WithoutTags( "player" ).Run(); if ( t.Hit && !t.StartedSolid && t.GameObject.Tags.Has( "wreck" ) ) gap = MathF.Min( gap, p.z - t.HitPosition.z / U ); }
		if ( gap > 50 ) { note = "NO CAR UNDER IT"; faults++; } else { g.WorldPosition = was - Vector3.Up * gap * U; note = $"lowered {gap:0.000} on to the car below"; }
	}
	var up = g.WorldRotation.Up; var m = g.WorldPosition + up * (s.low + s.high) / 2 * U; var hit = scene.Trace.Box( new Vector3( s.w, s.l, s.high - s.low ) * U, m, m + up * .5f ).Rotated( g.WorldRotation ).IgnoreGameObjectHierarchy( g ).WithoutTags( "player", "wreckstack" ).Run(); if ( g.Tags.Has( "wreck" ) && (hit.Hit || hit.StartedSolid) ) { faults++; note += $"; CUTS INTO {hit.GameObject?.Parent?.Name}/{hit.GameObject?.Name}"; }
	rows.Add( $"{g.Parent.Name}/{g.Name} {g.Components.Get<ModelRenderer>().MaterialGroup} {g.WorldPosition.x / U:0.0},{g.WorldPosition.y / U:0.0},{g.WorldPosition.z / U:0.00}: up {(g.WorldPosition.z - was.z) / U:+0.000;-0.000}, slope {MathF.Acos( Math.Clamp( up.z, -1, 1 ) ) * 57.3f:0.0}, {note}" );
}
int old = scene.GetAllComponents<ModelRenderer>().Count( r => r.GameObject.Root == hidden && (r.Model?.Name ?? "").Contains( "vista_" ) );
return new { vehicles = all.Length, expected = 15, oldOnesLeft = old, faults, rows };
