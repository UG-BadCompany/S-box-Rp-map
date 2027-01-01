// Says whether the editor accepted Assets/scripts/ironvale_*.csx, and why not. Reads only. Run: python sb.py cs living_check.cs
var s = Game.Scripting; var rows = new List<string>(); var t = s.GetType();
foreach ( var p in t.GetProperties( System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance ) ) if ( p.Name.Contains( "Diagnos" ) && p.GetIndexParameters().Length == 0 && p.GetValue( s ) is System.Collections.IEnumerable list ) foreach ( var d in list ) rows.Add( p.Name + ": " + d );
foreach ( var n in new[] { "IronvaleClock", "IronvaleData", "IronvaleSignals", "IronvaleDayNight", "IronvaleTheater", "IronvaleWater", "IronvaleLeaves" } ) rows.Add( n + ": " + (TypeLibrary.GetType( n ) is null ? "missing" : "known") );
return string.Join( "\n", rows ) + "\n(" + string.Join( " ", t.GetMembers( System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly ).Select( m => m.Name ).Distinct() ) + ")";
