// Reads compiled models, materials and textures with the engine's own file readers (Borealis.Source2.dll), outside the editor and without the graphics card.
// Not an editor script. Built and started by opt_read.py:  opt_read.exe <list file> <output file>   each list line: m|t|v <tab> full path of a compiled file
using System; using System.Collections; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Reflection; using System.Text;
static class P
{
	const string Dir = @"C:\Program Files (x86)\Steam\steamapps\common\sbox\bin\managed\";
	static object G( object o, string n ) { return o.GetType().GetProperty( n, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic ).GetValue( o, null ); }
	static string Q( object s ) { if ( s == null ) return "null"; return "\"" + s.ToString().Replace( "\\", "/" ).Replace( "\"", "'" ).Replace( "\n", " " ).Replace( "\r", "" ) + "\""; }
	static string N( object o ) { if ( o is bool ) return (bool)o ? "1" : "0"; if ( o is float ) return ((float)o).ToString( "R", CultureInfo.InvariantCulture ); if ( o.GetType().IsEnum ) return Convert.ToInt64( o ).ToString(); return Convert.ToString( o, CultureInfo.InvariantCulture ); }
	static string List( IEnumerable e, Func<object, string> f ) { var b = new StringBuilder( "[" ); bool first = true; if ( e != null ) foreach ( var x in e ) { if ( !first ) b.Append( "," ); first = false; b.Append( f( x ) ); } return b.Append( "]" ).ToString(); }
	static string Vec( object v )
	{
		if ( v is IEnumerable ) return List( (IEnumerable)v, N ); var t = v.GetType(); var b = new List<string>();
		foreach ( var n in new[] { "X", "Y", "Z", "x", "y", "z" } ) { var f = t.GetField( n ); var p = f == null ? t.GetProperty( n ) : null; if ( f != null ) b.Add( N( f.GetValue( v ) ) ); else if ( p != null ) b.Add( N( p.GetValue( v, null ) ) ); if ( b.Count == 3 ) break; }
		return "[" + string.Join( ",", b.ToArray() ) + "]";
	}
	static string Vec4( object v ) { if ( v is IEnumerable ) return List( (IEnumerable)v, N ); var b = new List<string>(); foreach ( var n in new[] { "X", "Y", "Z", "W" } ) { var f = v.GetType().GetField( n ); if ( f != null ) b.Add( N( f.GetValue( v ) ) ); } return "[" + string.Join( ",", b.ToArray() ) + "]"; }
	static MethodInfo One( Type t, string n, Type arg ) { foreach ( var m in t.GetMethods( BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic ) ) { var p = m.GetParameters(); if ( m.Name == n && p.Length == 1 && p[0].ParameterType == arg ) return m; } return null; }
	static int Main( string[] a )
	{
		AppDomain.CurrentDomain.AssemblyResolve += ( s, e ) => { var f = Dir + new AssemblyName( e.Name ).Name + ".dll"; return File.Exists( f ) ? Assembly.LoadFrom( f ) : null; };
		var asm = Assembly.LoadFrom( Dir + "Borealis.Source2.dll" ); asm.GetType( "Borealis.Source2.Compression.MeshoptLibrary" ).GetProperty( "Directory", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic ).SetValue( null, @"C:\Program Files (x86)\Steam\steamapps\common\sbox\bin\win64", null ); var model = One( asm.GetType( "Borealis.Source2.Models.ModelFile" ), "Load", typeof( string ) ); var mat = One( asm.GetType( "Borealis.Source2.Materials.MaterialFile" ), "Load", typeof( string ) ); var tex = One( asm.GetType( "Borealis.Source2.Materials.TextureHeader" ), "Read", typeof( byte[] ) );
		int bad = 0; using ( var w = new StreamWriter( a[1], false, new UTF8Encoding( false ) ) ) foreach ( var line in File.ReadAllLines( a[0] ) )
		{
			var k = line.Split( '\t' ); if ( k.Length < 2 ) continue; long size = 0;
			try
			{
				size = k[0] == "i" || k[0] == "c" ? 0 : new FileInfo( k[1] ).Length;
				if ( k[0] == "m" )
				{
					var m = model.Invoke( null, new object[] { k[1] } );
					w.WriteLine( "{\"file\":" + Q( k[1] ) + ",\"bytes\":" + size + ",\"lods\":" + N( G( m, "LodCount" ) ) + ",\"switch\":" + List( (IEnumerable)G( m, "LodSwitchDistances" ), N ) + ",\"mins\":" + Vec( G( m, "Mins" ) ) + ",\"maxs\":" + Vec( G( m, "Maxs" ) ) + ",\"groups\":" + N( G( m, "DefaultMeshGroupMask" ) ) + ",\"physics\":" + N( G( m, "HasPhysics" ) )
						+ ",\"skins\":" + List( (IEnumerable)G( m, "MaterialGroups" ), g => "[" + Q( G( g, "Name" ) ) + "," + List( (IEnumerable)G( g, "Materials" ), Q ) + "]" )
						+ ",\"meshes\":" + List( (IEnumerable)G( m, "Meshes" ), q => "{\"lod\":" + N( G( q, "LodMask" ) ) + ",\"group\":" + N( G( q, "MeshGroupMask" ) ) + ",\"verts\":" + N( G( q, "VertexCount" ) ) + ",\"draws\":" + List( (IEnumerable)G( q, "DrawCalls" ), d => "[" + Q( G( d, "Material" ) ) + "," + N( G( d, "IndexCount" ) ) + "," + N( G( d, "VertexCount" ) ) + "]" ) + "}" ) + "}" );
				}
				else if ( k[0] == "l" )   // which level the engine picks at some distances: metres = switch / 1.72 on a 1920 screen
				{
					var m = model.Invoke( null, new object[] { k[1] } ); var pick = m.GetType().GetMethod( "LodForScreenSize" ); var b = new StringBuilder(); foreach ( var sw in new[] { 1f, 50f, 100f, 150f, 200f, 400f, 700f, 1000f, 2000f, 9000f } ) b.Append( "\"" + sw + "\":" + N( pick.Invoke( m, new object[] { 50f / sw, 1f } ) ) + "," );
					w.WriteLine( "{" + b + "\"lods\":" + N( G( m, "LodCount" ) ) + ",\"switch\":" + List( (IEnumerable)G( m, "LodSwitchDistances" ), N ) + "}" );
				}
				else if ( k[0] == "r" )   // the renderer itself: a mesh with 3 drawn levels and a fourth switch distance, as kit_far.py makes them
				{
					var ren = Assembly.LoadFrom( Dir + "Borealis.dll" ); var mt = ren.GetType( "Borealis.RenderMesh" ); var dt = mt.GetNestedType( "Draw", BindingFlags.Public | BindingFlags.NonPublic ); var all = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
					var draws = Array.CreateInstance( dt.MakeArrayType(), 3 ); for ( int i = 0; i < 3; i++ ) draws.SetValue( Array.CreateInstance( dt, i + 1 ), i );
					object made = null; var why = new StringBuilder(); foreach ( var c in mt.GetConstructors( all ) ) { var ps = c.GetParameters(); why.Append( ps.Length + " " ); if ( ps.Length < 4 || ps[2].ParameterType != draws.GetType() ) continue; var arg = new object[ps.Length]; for ( int i = 0; i < ps.Length; i++ ) arg[i] = ps[i].ParameterType.IsValueType ? Activator.CreateInstance( ps[i].ParameterType ) : null; arg[2] = draws; arg[3] = new float[] { 0, 55, 170, 952 }; made = c.Invoke( arg ); }
					if ( made == null ) throw new Exception( "no constructor: " + why );
					var pick = mt.GetMethod( "LodForScreenSize", all ); var of = mt.GetMethod( "DrawsForLod", all ); var b = new StringBuilder();
					foreach ( var sw in new[] { 1f, 100f, 400f, 900f, 1000f, 9000f } ) { int lod = Convert.ToInt32( pick.Invoke( made, new object[] { 50f / sw, 1f } ) ); b.Append( "\"" + sw + "\":\"level " + lod + "\"," ); }
					w.WriteLine( "{" + b + "\"lods\":" + N( G( made, "LodCount" ) ) + "}" );
				}
				else if ( k[0] == "c" )   // constants of a type: <dll> <type>
				{
					var q = k[2].Split( (char)32 ); foreach ( var fi in Assembly.LoadFrom( Dir + q[0] ).GetType( q[1] ).GetFields( BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic ) ) if ( fi.IsLiteral ) w.WriteLine( Q( fi.Name + " = " + fi.GetRawConstantValue() ) );
				}
				else if ( k[0] == "i" )   // calls made inside a method: <dll> <type> <method>, to see what the loader hands to the renderer
				{
					var q = k[2].Split( (char)32 ); var ty = Assembly.LoadFrom( Dir + q[0] ).GetType( q[1] ); var all = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly; var ms = new List<MethodBase>(); foreach ( var m in ty.GetMethods( all ) ) if ( m.Name.Contains( q[2] ) ) ms.Add( m ); foreach ( var m in ty.GetConstructors( all ) ) if ( q[2] == "ctor" ) ms.Add( m );
					var ops = new Dictionary<int, System.Reflection.Emit.OpCode>(); foreach ( var fi in typeof( System.Reflection.Emit.OpCodes ).GetFields() ) { var o = (System.Reflection.Emit.OpCode)fi.GetValue( null ); ops[(ushort)o.Value] = o; }
					foreach ( var m in ms )
					{
						w.WriteLine( "\"## " + m.ToString().Replace( "\"", "" ) + "\"" ); var body = m.GetMethodBody(); if ( body == null ) continue; var il = body.GetILAsByteArray();
						for ( int p = 0; p < il.Length; )
						{
							int at = p, c = il[p++]; if ( c == 0xFE ) c = 0xFE00 | il[p++]; var o = ops[c]; int len = 4; var kind = o.OperandType.ToString(); if ( kind == "InlineNone" ) len = 0; else if ( kind.StartsWith( "Short" ) && kind != "ShortInlineR" ) len = 1; else if ( kind == "InlineVar" ) len = 2; else if ( kind == "InlineI8" || kind == "InlineR" ) len = 8; else if ( kind == "InlineSwitch" ) len = 4 + 4 * BitConverter.ToInt32( il, p );
							string x = len == 1 ? (kind == "ShortInlineBrTarget" ? "-> " + (p + 1 + (sbyte)il[p]) : il[p].ToString()) : len == 4 ? (kind == "InlineBrTarget" ? "-> " + (p + 4 + BitConverter.ToInt32( il, p )) : BitConverter.ToInt32( il, p ).ToString()) : "";
							if ( kind == "InlineMethod" || kind == "InlineField" || kind == "InlineType" || kind == "InlineTok" ) try { var r = m.Module.ResolveMember( BitConverter.ToInt32( il, p ), ty.IsGenericType ? ty.GetGenericArguments() : null, m.IsGenericMethod ? m.GetGenericArguments() : null ); x = (r.DeclaringType == null ? "" : r.DeclaringType.Name + ".") + r.Name; } catch ( Exception ) { x = "?"; }
							w.WriteLine( Q( at + " " + o.Name + " " + x ) ); p += len;
						}
					}
				}
				else if ( k[0] == "g" )   // nearest level as plain triangles: adds to <output file>.bin 9 floats a triangle, draw after draw
				{
					var m = model.Invoke( null, new object[] { k[1] } ); ulong keep = (ulong)G( m, "DefaultMeshGroupMask" ); var line2 = new StringBuilder(); using ( var bin = new BinaryWriter( new FileStream( a[1] + ".bin", FileMode.Append ) ) ) foreach ( var q in (IEnumerable)G( m, "Meshes" ) )
					{
						if ( (Convert.ToInt64( G( q, "LodMask" ) ) & 1) == 0 || (Convert.ToUInt64( G( q, "MeshGroupMask" ) ) & keep) == 0 ) continue; var vbs = new List<object>(); foreach ( var x in (IEnumerable)G( q, "VertexBuffers" ) ) vbs.Add( x ); var ibs = new List<object>(); foreach ( var x in (IEnumerable)G( q, "IndexBuffers" ) ) ibs.Add( x );
						foreach ( var d in (IEnumerable)G( q, "DrawCalls" ) )
						{
							object vb = null, ib = null, pos = null; long vo = 0, io = 0; foreach ( var b in (IEnumerable)G( d, "VertexBuffers" ) ) { var c = vbs[Convert.ToInt32( b.GetType().GetField( "Item1" ).GetValue( b ) )]; var hit = c.GetType().GetMethod( "Find" ).Invoke( c, new object[] { "POSITION", 0 } ); if ( hit != null ) { vb = c; pos = hit; vo = Convert.ToInt64( b.GetType().GetField( "Item2" ).GetValue( b ) ); } }
							var ip = G( d, "IndexBuffer" ); ib = ibs[Convert.ToInt32( ip.GetType().GetField( "Item1" ).GetValue( ip ) )]; io = Convert.ToInt64( ip.GetType().GetField( "Item2" ).GetValue( ip ) );
							var vd = (byte[])G( vb, "Data" ); var id = (byte[])G( ib, "Data" ); int stride = Convert.ToInt32( G( vb, "Stride" ) ), off = Convert.ToInt32( G( pos, "Offset" ) ), size4 = Convert.ToInt32( G( ib, "Size" ) ), start = Convert.ToInt32( G( d, "StartIndex" ) ), n = Convert.ToInt32( G( d, "IndexCount" ) ), bv = Convert.ToInt32( G( d, "BaseVertex" ) );
							for ( int i = 0; i < n / 3 * 3; i++ ) { long at = io + (long)(start + i) * size4; long vi = (size4 == 2 ? BitConverter.ToUInt16( id, (int)at ) : BitConverter.ToUInt32( id, (int)at )) + bv; bin.Write( vd, (int)(vo + vi * stride + off), 12 ); }
							line2.Append( (line2.Length > 0 ? "," : "") + "[" + Q( G( d, "Material" ) ) + "," + n / 3 + "]" );
						}
					}
					w.WriteLine( "{\"draws\":[" + line2 + "]}" );
				}
				else if ( k[0] == "v" )
				{
					var m = mat.Invoke( null, new object[] { k[1] } );
					w.WriteLine( "{\"file\":" + Q( k[1] ) + ",\"bytes\":" + size + ",\"shader\":" + Q( G( m, "Shader" ) ) + ",\"vectors\":" + List( (IEnumerable)G( m, "Vectors" ), x => "[" + Q( G( x, "Key" ) ) + "," + Vec4( G( x, "Value" ) ) + "]" ) + ",\"textures\":" + List( (IEnumerable)G( m, "Textures" ), x => "[" + Q( G( x, "Key" ) ) + "," + Q( G( x, "Value" ) ) + "]" ) + "}" );
				}
				else
				{
					var h = tex.Invoke( null, new object[] { File.ReadAllBytes( k[1] ) } );
					w.WriteLine( "{\"file\":" + Q( k[1] ) + ",\"bytes\":" + size + ",\"w\":" + N( G( h, "Width" ) ) + ",\"h\":" + N( G( h, "Height" ) ) + ",\"d\":" + N( G( h, "Depth" ) ) + ",\"mips\":" + N( G( h, "Mips" ) ) + ",\"average\":" + Vec( G( h, "AverageColor" ) ) + ",\"format\":" + Q( G( h, "Format" ) ) + ",\"flags\":" + Q( G( h, "Flags" ) ) + "}" );
				}
			}
			catch ( Exception e ) { bad++; while ( e.InnerException != null ) e = e.InnerException; w.WriteLine( "{\"file\":" + Q( k[1] ) + ",\"bytes\":" + size + ",\"error\":" + Q( e.GetType().Name + ": " + e.Message ) + "}" ); }
		}
		Console.WriteLine( "failed " + bad ); return 0;
	}
}
