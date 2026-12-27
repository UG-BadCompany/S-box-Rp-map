#line 1 "refl.cs"
string D( Type t ) => t.FullName + ": " + string.Join( "; ", t.GetProperties( System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly ).Select( p => p.PropertyType.Name + " " + p.Name ) ) + " | " + string.Join( ",", t.GetInterfaces().Select( i => i.Name ) );
var a = typeof( Sandbox.Mapping.Door ).Assembly;
return string.Join( "\n", a.GetTypes().Where( t => t.Namespace == "Sandbox.Mapping" && t.IsPublic ).Select( D ) ) + "\n" + string.Join( "\n", typeof( Sandbox.Mapping.Door ).GetNestedTypes().Select( t => t.Name + (t.IsEnum ? ":" + string.Join( ",", Enum.GetNames( t ) ) : "") ) );
