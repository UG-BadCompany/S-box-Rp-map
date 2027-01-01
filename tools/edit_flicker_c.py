"""One-time edit, 30 Dec: Mesa Yard's grit rim in badlands.cs becomes the ribbon of secrets.cs (Contours and Ribbon are copied from there)."""
from pathlib import Path

T = Path(__file__).resolve().parent; f = T / "badlands.cs"
lf = lambda p: p.read_bytes().decode("utf-8-sig").replace("\r\n", "\n")
raw = f.read_bytes(); s = lf(f); nl = "\r\n" if b"\r\n" in raw else "\n"; src = lf(T / "secrets.cs")
helpers = src[src.index("// Closed lines where f passes"):src.index("float GL( float x, float y ) {")]
assert s.count("Contours(") == 0 and s.count("GameObject Item( string id,") == 1
s = s.replace("GameObject Item( string id,", helpers + "GameObject Item( string id,")
a = s.index("		float E( float x, float y ) => Edge( x, y ); float x0 = X0,"); end = "	} }; }\n	} );\n	On( \"litter\", rim );\n"; b = s.index(end, a) + len(end)
s = s[:a] + '''		// height of the drawn plate, whichever way its squares are split
		float Plate( float x, float y )
		{
			float i = X0 + MathF.Floor( (x - X0) / c ) * c, j = Y0 + MathF.Floor( (y - Y0) / c ) * c, u = (x - i) / c, v = (y - j) / c, p = Z( i, j ), q = Z( i + c, j ), r = Z( i + c, j + c ), s = Z( i, j + c );
			return MathF.Max( v <= u ? p + (q - p) * u + (r - q) * v : p + (r - s) * u + (s - p) * v, u + v <= 1 ? p + (q - p) * u + (s - p) * v : r + (s - r) * (1 - u) + (q - r) * (1 - v) );
		}
		// the rim fades out in loose grit on both sides of the line where the gravel comes out of the ground; none on the hangar's ramp
		rim = () => { foreach ( var edge in Contours( X0 - 1, X1 + 1, Y0 - 1, Y1 + 1, Edge, .3f ) ) Ribbon( "litter", edge, true, new[] { (1.5f, 0f), (.8f, .36f), (.25f, .74f), (-.1f, .86f), (-.5f, .7f), (-1f, .34f), (-1.6f, 0f) }, ( x, y ) => { var w = W( V( x, y, 0 ) ); return MathF.Max( Plate( x, y ), Ground( w.x, w.y ) - 59.5f ) + .035f; }, ( x, y ) => x < -927.9f && MathF.Abs( y + 784 ) < 13.1f ); };
	} );
	rim();
''' + s[b:]
f.write_bytes((b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + s.replace("\n", nl).encode("utf-8")); print("badlands.cs ok")
