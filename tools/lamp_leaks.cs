// Measures every lamp: its own room, and what it lights in OTHER rooms or outside (lamps have no shadows, so they shine through everything up to their radius). Reads only.
// python sb.py cs lamp_leaks.cs   repeat until "done"; then python lamp_table.py. Result: .build/lamp_leaks.txt, one line of JSON a lamp. lamp_fix.cs works from it.
// 128 rays a lamp. First hit = own room. Every later surface that faces the lamp is a leak if none of the points in the lamp's own air sees it (so table tops and the far side of a pillar do not count) and there is 1.2 m of air before it. "out" = under the open sky.
// Strength = 1/d^2 - 1/R^2 (metres), the engine's falloff without the linear term, times cosine, brightness of the lamp and its gain at night.
const float U = 39.37008f; var sc = Editor.SceneEditorSession.Active.Scene; using var scope = sc.Push(); var clock = System.Diagnostics.Stopwatch.StartNew();
var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build" ); var file = System.IO.Path.Combine( dir, "lamp_leaks.txt" ); var mark = System.IO.Path.Combine( dir, "lamp_leaks_at.txt" );
int from = System.IO.File.Exists( mark ) ? int.Parse( System.IO.File.ReadAllText( mark ) ) : 0; if ( from == 0 ) System.IO.File.WriteAllText( file, "" );
var comp = sc.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType().Name == "IronvaleDayNight" ); T Get<T>( string n ) => (T)comp.GetType().GetProperty( n ).GetValue( comp );
string[] kinds = { "always", "street", "neon", "home", "shop", "office", "venue", "porch", "garden", "works", "rural", "window", "beacon" }; float[] gains = { 3, 3.6f, 3, 3.4f, 3.4f, 3.4f, 3.4f, 4, 4, 7, 3, 1, 1 };   // Boost x NightGain in ironvale_data.csx
var kind = new Dictionary<PointLight, int>(); { var l = Get<List<PointLight>>( "Lights" ); var c = Get<List<int>>( "LightCircuit" ); var k = Get<List<int>>( "CircuitKind" ); for ( int i = 0; i < l.Count; i++ ) if ( l[i].IsValid() ) kind[l[i]] = k[c[i]]; }
var all = sc.GetAllObjects( false ).SelectMany( g => g.Components.GetAll<PointLight>( FindMode.EverythingInSelf ) ).ToArray(); var rows = new List<string>();
const int N = 128; var dirs = Enumerable.Range( 0, N ).Select( i => { float z = 1 - 2 * (i + .5f) / N, a = i * 2.399963f, r = MathF.Sqrt( 1 - z * z ); return new Vector3( MathF.Cos( a ) * r, MathF.Sin( a ) * r, z ); } ).ToArray();
SceneTraceResult Ray( Vector3 a, Vector3 b ) => sc.Trace.Ray( a, b ).WithoutTags( "player", "trigger" ).Run();
int at = from; for ( ; at < all.Length; at++ )
{
	if ( clock.Elapsed.TotalSeconds > 20 ) break; var l = all[at]; var p = l.WorldPosition; float R = l.Radius, m = R / U, lum = l.LightColor.r * .3f + l.LightColor.g * .59f + l.LightColor.b * .11f; int kd = kind.GetValueOrDefault( l, 0 );
	var own = new List<string>(); var air = new List<Vector3>(); var later = new List<(Vector3 at, Vector3 n, float d, float cos, string by)>(); int open = 0;
	foreach ( var d in dirs )
	{
		float s = 0; bool first = true; for ( int step = 0; step < 6 && s < R; step++ )
		{
			var t = Ray( p + d * s, p + d * R ); if ( !t.Hit ) { if ( first ) { open++; air.Add( p + d * (R * .4f) ); air.Add( p + d * (R * .85f) ); } break; }
			float dist = s + t.Distance, cos = -Vector3.Dot( t.Normal, d );
			if ( first && dist < 14 && step == 0 ) { s = dist + 3; continue; }	// the lamp's own body
			if ( first ) { own.Add( FormattableString.Invariant( $"{dist / U:0.00} {MathF.Max( 0, cos ):0.00}" ) ); air.Add( p + d * (dist * .45f) ); air.Add( p + d * MathF.Max( 0, dist - 6 ) ); first = false; }
			else if ( cos > .03f && !t.StartedSolid ) later.Add( (t.HitPosition + t.Normal * 3, t.Normal, dist / U, cos, t.GameObject?.Root.Name + "/" + t.GameObject?.Name) );
			s = dist + 4;
		}
	}
	var leak = new List<string>(); foreach ( var q in later )
	{
		if ( Ray( q.at, q.at + q.n * 1.2f * U ).Hit ) continue;	// a hollow in a wall or floor: nobody sees it
		bool same = false; foreach ( var a in air.Where( a => Vector3.Dot( a - q.at, q.n ) > 0 ).OrderBy( a => (a - q.at).LengthSquared ).Take( 14 ) ) if ( !Ray( q.at, a ).Hit ) { same = true; break; }
		if ( !same ) leak.Add( FormattableString.Invariant( $"{q.d:0.00} {q.cos:0.00} {q.at.x / U:0.0},{q.at.y / U:0.0},{q.at.z / U:0.0} {(Ray( q.at, q.at + (q.n + Vector3.Up * 1.5f).Normal * 60 * U ).Hit ? "in" : "out")} {q.by}" ) );
	}
	string path = ""; for ( var g = l.GameObject.Parent; g is not null && g is not Scene; g = g.Parent ) path = g.Name + "/" + path;
	rows.Add( System.Text.Json.JsonSerializer.Serialize( new { id = l.GameObject.Id, path, x = MathF.Round( p.x / U, 2 ), y = MathF.Round( p.y / U, 2 ), z = MathF.Round( p.z / U, 2 ), r = MathF.Round( m, 2 ), lum = MathF.Round( lum, 3 ), col = FormattableString.Invariant( $"{l.LightColor.r:0.00} {l.LightColor.g:0.00} {l.LightColor.b:0.00}" ), shadows = l.Shadows, fitted = l.Tags.Has( "lamp_fitted" ), listed = kind.ContainsKey( l ), kind = kinds[kd], gain = gains[kd], fall = FormattableString.Invariant( $"{l.ConstantAttenuation:0.00} {l.LinearAttenuation:0.00} {l.Attenuation:0.00}" ), anim = l.AnimationEnabled, open, own, leak } ) );
}
System.IO.File.AppendAllLines( file, rows ); System.IO.File.WriteAllText( mark, at >= all.Length ? "0" : at.ToString() );
return $"{at} of {all.Length} lamps{(at >= all.Length ? ", done" : ", run again")}, {clock.Elapsed.TotalSeconds:0} s";
