// Runs the traffic light script through one whole cycle in quarter seconds in the editor and reads back what every lamp shows. Puts everything back. Run: python sb.py cs living_signal_test.cs
var sc = Editor.SceneEditorSession.Active.Scene; using var scope = sc.Push(); var ty = TypeLibrary.GetType( "IronvaleSignals" ).TargetType; var c = sc.GetAllObjects( true ).SelectMany( g => g.Components.GetAll( FindMode.EverythingInSelf ) ).First( q => q.GetType() == ty );
T P<T>( string n ) => (T)ty.GetProperty( n ).GetValue( c ); var heads = P<List<ModelRenderer>>( "Heads" ); var hj = P<List<int>>( "HeadJunction" ); var ha = P<List<bool>>( "HeadAvenue" ); var walks = P<List<ModelRenderer>>( "Walks" ); var wj = P<List<int>>( "WalkJunction" );
var all = heads.Concat( walks ).ToArray(); var before = all.Select( r => r.MaterialGroup ).ToArray(); int bad = 0, mixed = 0; var refresh = ty.GetMethod( "Refresh" ); int J = hj.Max() + 1; var greenA = new double[J]; var greenS = new double[J]; for ( int j = 0; j < J; j++ ) greenA[j] = greenS[j] = -1; var length = new Dictionary<string, int>(); var last = new string[J]; var clock = System.Diagnostics.Stopwatch.StartNew(); double worst = 0;
for ( int q = 0; q < 288 * 2; q++ )
{
	double t = 72000 + q * .25; var a0 = clock.Elapsed.TotalMilliseconds; refresh.Invoke( c, new object[] { t } ); worst = Math.Max( worst, clock.Elapsed.TotalMilliseconds - a0 );
	for ( int j = 0; j < J; j++ )
	{
		string One( IEnumerable<string> g ) { var d = g.Select( x => string.IsNullOrEmpty( x ) ? "default" : x ).Distinct().ToArray(); if ( d.Length != 1 ) mixed++; return d.FirstOrDefault(); }
		var a = One( Enumerable.Range( 0, heads.Count ).Where( i => hj[i] == j && ha[i] ).Select( i => heads[i].MaterialGroup ) ); var s = One( Enumerable.Range( 0, heads.Count ).Where( i => hj[i] == j && !ha[i] ).Select( i => heads[i].MaterialGroup ) ); var w = One( Enumerable.Range( 0, walks.Count ).Where( i => wj[i] == j ).Select( i => walks[i].MaterialGroup ) );
		if ( a != "default" && s != "default" || w == "walk" && (a != "default" || s != "default") ) bad++;
		if ( q >= 288 && a == "green" && last[j]?.Split( '/' )[0] == "default" ) greenA[j] = (t - 72000) % 72; if ( q >= 288 && s == "green" && last[j]?.Split( '/' )[1] == "default" ) greenS[j] = (t - 72000) % 72; last[j] = a + "/" + s + "/" + w; if ( j == 2 && q >= 288 ) length[last[j]] = length.GetValueOrDefault( last[j] ) + 1;
	}
}
for ( int i = 0; i < all.Length; i++ ) all[i].MaterialGroup = before[i]; ty.GetMethod( "OnEnabled", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic ).Invoke( c, null );
return new { conflicts = bad, lampsThatDisagree = mixed, avenueGreenStarts = greenA, streetGreenStarts = greenS, secondsPerStateAtCivicFoundry = length.ToDictionary( k => k.Key, k => k.Value * .25 ), slowestRefreshMs = worst };
