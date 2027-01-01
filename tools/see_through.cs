// Built and run by see_through.py (plain .NET Framework, no editor). Looks at the baked structure from many directions, as a flying player does, and notes every triangle
// whose BACK is the first thing in a line of sight: single-sided faces are not drawn from behind, so there one looks through.
using System; using System.Collections.Concurrent; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Linq; using System.Threading.Tasks;
static class P
{
	const float U = 39.37008f; const int N = 1024; static float PX;
	static float[] V; static int[] Kind, Draw; static int count;   // Kind 0 plain, 1 glass, 2 drawn on both sides, 3 terrain
	sealed class Hit { public float[] area; public double gap; public long n; public float worst; public int seen = -1; public float[] lo = { 1e9f, 1e9f, 1e9f }, hi = { -1e9f, -1e9f, -1e9f }; }
	static void Main( string[] a )
	{
		var inv = CultureInfo.InvariantCulture; PX = float.Parse( a[3], inv ); var raw = File.ReadAllBytes( a[0] ); var src = new float[raw.Length / 4]; Buffer.BlockCopy( raw, 0, src, 0, raw.Length ); raw = null;
		var draws = File.ReadAllLines( a[1] ).Select( l => l.Split( '\t' ).Select( q => float.Parse( q, inv ) ).ToArray() ).ToArray(); var h = new float[2048 * 2048]; Buffer.BlockCopy( File.ReadAllBytes( a[2] ), 0, h, 0, h.Length * 4 );
		int total = draws.Sum( d => (int)d[1] ); V = new float[(total + 2 * 2047 * 2047) * 9]; Kind = new int[total + 2 * 2047 * 2047]; Draw = new int[Kind.Length]; long up = 0, down = 0;
		for ( int k = 0; k < draws.Length; k++ )
		{	// first, count, kind, road, pos 3, rot 4, scale 3
			var d = draws[k]; float x = d[7], y = d[8], z = d[9], w = d[10]; float[] m = { 1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w), 2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w), 2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y) };
			for ( int t = 0; t < (int)d[1]; t++ )
			{
				int o = count * 9, s = ((int)d[0] + t) * 9; for ( int c = 0; c < 3; c++ ) { float p = src[s + c * 3] * d[11], q = src[s + c * 3 + 1] * d[12], r = src[s + c * 3 + 2] * d[13]; for ( int e = 0; e < 3; e++ ) V[o + c * 3 + e] = (m[e * 3] * p + m[e * 3 + 1] * q + m[e * 3 + 2] * r + d[4 + e]) / U; }
				if ( d[3] == 1 ) { float nz = (V[o + 3] - V[o]) * (V[o + 7] - V[o + 1]) - (V[o + 4] - V[o + 1]) * (V[o + 6] - V[o]); if ( nz > .01f ) up++; else if ( nz < -.01f ) down++; }
				Kind[count] = (int)d[2]; Draw[count++] = k;
			}
		}
		bool flip = down > up; Console.WriteLine( "triangles " + count + ", road faces up " + up + " down " + down + (flip ? " -> winding is clockwise" : "") );
		if ( flip ) for ( int i = 0; i < count; i++ ) for ( int e = 0; e < 3; e++ ) { float q = V[i * 9 + 3 + e]; V[i * 9 + 3 + e] = V[i * 9 + 6 + e]; V[i * 9 + 6 + e] = q; }
		int built = count; for ( int j = 0; j < 2047; j++ ) for ( int i = 0; i < 2047; i++ ) { Func<int, int, float[]> G = ( p, q ) => new[] { -1280 + p * 1.25f, -1280 + q * 1.25f, h[q * 2048 + p] }; var g00 = G( i, j ); var g10 = G( i + 1, j ); var g11 = G( i + 1, j + 1 ); var g01 = G( i, j + 1 ); foreach ( var t in new[] { new[] { g00, g10, g11 }, new[] { g00, g11, g01 } } ) { for ( int c = 0; c < 3; c++ ) for ( int e = 0; e < 3; e++ ) V[count * 9 + c * 3 + e] = t[c][e]; Kind[count] = 3; Draw[count++] = -1; } }
		var dirs = new List<double[]> { new[] { 90.0, 0 } }; foreach ( var el in new[] { 70.0, 45, 30, 15 } ) for ( int k = 0; k < 8; k++ ) dirs.Add( new[] { el, k * 45 + (el == 45 || el == 15 ? 22.5 : 0) } );
		var all = new ConcurrentDictionary<int, Hit>();
		for ( int di = 0; di < dirs.Count; di++ )
		{
			double el = dirs[di][0] * Math.PI / 180, az = dirs[di][1] * Math.PI / 180; float ca = (float)Math.Cos( az ), sa = (float)Math.Sin( az ), ce = (float)Math.Cos( el ), se = (float)Math.Sin( el );
			// line of sight f, picture axes r and u
			float fx = ca * ce, fy = sa * ce, fz = -se, rx = sa, ry = -ca, ux = ca * se, uy = sa * se, uz = ce; float T = N * PX; var bins = new Dictionary<long, List<int>>(); var want = new HashSet<long>();
			for ( int i = 0; i < count; i++ )
			{
				int o = i * 9; float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f; for ( int c = 0; c < 3; c++ ) { float X = V[o + c * 3] * rx + V[o + c * 3 + 1] * ry, Y = V[o + c * 3] * ux + V[o + c * 3 + 1] * uy + V[o + c * 3 + 2] * uz; if ( X < x0 ) x0 = X; if ( X > x1 ) x1 = X; if ( Y < y0 ) y0 = Y; if ( Y > y1 ) y1 = Y; }
				int a0 = (int)Math.Floor( x0 / T ), a1 = (int)Math.Floor( x1 / T ), b0 = (int)Math.Floor( y0 / T ), b1 = (int)Math.Floor( y1 / T ); for ( int p = a0; p <= a1; p++ ) for ( int q = b0; q <= b1; q++ ) { long key = p * 100000L + q; List<int> l; if ( !bins.TryGetValue( key, out l ) ) { if ( i >= built ) continue; bins[key] = l = new List<int>(); } l.Add( i ); }
			}
			int dn = di; Parallel.ForEach( bins, new ParallelOptions { MaxDegreeOfParallelism = 10 }, () => new object[] { new float[N * N], new float[N * N], new int[N * N], new int[N * N], new float[N * N] }, ( bin, st, buf ) =>
			{
				var F = (float[])buf[0]; var B = (float[])buf[1]; var I = (int[])buf[2]; var S = (int[])buf[3]; var Gl = (float[])buf[4]; for ( int i = 0; i < F.Length; i++ ) { F[i] = B[i] = Gl[i] = 1e9f; I[i] = S[i] = -1; }
				long q0 = bin.Key % 100000L; long p0 = (bin.Key - q0) / 100000L; if ( q0 > 50000 ) { q0 -= 100000; p0++; } else if ( q0 < -50000 ) { q0 += 100000; p0--; } double ox = p0 * (double)T, oy = q0 * (double)T;
				foreach ( int i in bin.Value )
				{
					int o = i * 9; float x0 = X( o, rx, ry, 0, ox ), y0 = X( o, ux, uy, uz, oy ), z0 = X( o, fx, fy, fz, 0 ), x1 = X( o + 3, rx, ry, 0, ox ), y1 = X( o + 3, ux, uy, uz, oy ), z1 = X( o + 3, fx, fy, fz, 0 ), x2 = X( o + 6, rx, ry, 0, ox ), y2 = X( o + 6, ux, uy, uz, oy ), z2 = X( o + 6, fx, fy, fz, 0 );
					float ar = (x1 - x0) * (y2 - y0) - (y1 - y0) * (x2 - x0); if ( Math.Abs( ar ) < 1e-7f ) continue; bool front = ar > 0 || Kind[i] >= 2; float ia = 1 / ar, sl = !front ? 0 : Math.Min( .02f, 1e-3f * Math.Max( Math.Abs( x1 - x0 ) + Math.Abs( y1 - y0 ), Math.Abs( x2 - x0 ) + Math.Abs( y2 - y0 ) ) * Math.Abs( ia ) );   // 1 mm of slack: a point exactly on the edge of two faces belongs to both, or it shows a hole that is none
					   // r x u looks back at the viewer
					int px0 = Math.Max( 0, (int)Math.Ceiling( Math.Min( x0, Math.Min( x1, x2 ) ) / PX - .52f ) ), px1 = Math.Min( N - 1, (int)Math.Floor( Math.Max( x0, Math.Max( x1, x2 ) ) / PX - .48f ) ), py0 = Math.Max( 0, (int)Math.Ceiling( Math.Min( y0, Math.Min( y1, y2 ) ) / PX - .52f ) ), py1 = Math.Min( N - 1, (int)Math.Floor( Math.Max( y0, Math.Max( y1, y2 ) ) / PX - .48f ) );
					for ( int py = py0; py <= py1; py++ ) for ( int px = px0; px <= px1; px++ )
					{
						float x = (px + .5f) * PX, y = (py + .5f) * PX, w1 = ((x - x0) * (y2 - y0) - (y - y0) * (x2 - x0)) * ia, w2 = ((x1 - x0) * (y - y0) - (y1 - y0) * (x - x0)) * ia; if ( w1 < -sl || w2 < -sl || w1 + w2 > 1 + sl ) continue; float z = z0 + (z1 - z0) * w1 + (z2 - z0) * w2; int k = py * N + px;
						if ( Kind[i] == 1 ) { if ( z < Gl[k] ) Gl[k] = z; } else if ( front ) { if ( z < F[k] ) { F[k] = z; S[k] = i; } } else if ( z < B[k] ) { B[k] = z; I[k] = i; }
					}
				}
				var mine = new Dictionary<int, double[]>(); for ( int k = 0; k < F.Length; k++ ) { if ( I[k] < 0 || F[k] - B[k] < .05f || Gl[k] < B[k] + .05f ) continue; double[] m; if ( !mine.TryGetValue( I[k], out m ) ) mine[I[k]] = m = new double[] { 0, 0, 0, 0, 1e9, 1e9, 1e9, -1e9, -1e9, -1e9 }; double wx = ox + (k % N + .5) * PX, wy = oy + (k / N + .5) * PX, wz = B[k]; for ( int e = 0; e < 3; e++ ) { double at = e == 0 ? wx * rx + wy * ux + wz * fx : e == 1 ? wx * ry + wy * uy + wz * fy : wy * uz + wz * fz; if ( at < m[4 + e] ) m[4 + e] = at; if ( at > m[7 + e] ) m[7 + e] = at; } m[0]++; double g = Math.Min( 200, F[k] - B[k] ); m[1] += g; if ( g > m[2] ) { m[2] = g; m[3] = S[k]; } }
				foreach ( var m in mine ) { var hit = all.GetOrAdd( m.Key, _ => new Hit { area = new float[33] } ); lock ( hit ) { hit.area[dn] += (float)m.Value[0] * PX * PX; for ( int e = 0; e < 3; e++ ) { hit.lo[e] = Math.Min( hit.lo[e], (float)m.Value[4 + e] ); hit.hi[e] = Math.Max( hit.hi[e], (float)m.Value[7 + e] ); } hit.n += (long)m.Value[0]; hit.gap += m.Value[1]; if ( m.Value[2] > hit.worst ) { hit.worst = (float)m.Value[2]; hit.seen = (int)m.Value[3]; } } }
				return buf;
			}, buf => { } );
			Console.WriteLine( "direction " + dirs[di][0] + "/" + dirs[di][1] + ": " + bins.Count + " pictures, " + all.Count + " triangles so far" ); Console.Out.Flush();
		}
		using ( var w = new StreamWriter( a[4] ) ) foreach ( var h1 in all ) { var v = h1.Value; if ( v.n < 3 ) continue; int o = h1.Key * 9; w.WriteLine( string.Join( "\t", new[] { Draw[h1.Key].ToString(), v.seen < 0 ? "-2" : Draw[v.seen].ToString(), v.area.Max().ToString( "0.0000", inv ), v.area.Count( q => q > 0 ).ToString(), (v.gap / v.n).ToString( "0.00", inv ), v.worst.ToString( "0.00", inv ) }.Concat( Enumerable.Range( 0, 9 ).Select( e => V[o + e].ToString( "0.000", inv ) ) ).Concat( v.lo.Concat( v.hi ).Select( q => q.ToString( "0.00", inv ) ) ).Concat( v.area.Select( q => q.ToString( "0.000", inv ) ) ).ToArray() ) ); }
	}
	static float X( int o, float a, float b, float c, double off ) { return (float)(V[o] * (double)a + V[o + 1] * (double)b + V[o + 2] * (double)c - off); }
}
