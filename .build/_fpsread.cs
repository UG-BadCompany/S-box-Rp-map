#line 1 "fpsread.cs"
string a = ConsoleSystem.GetValue( "fps_max" ), b = ConsoleSystem.GetValue( "fps_max_inactive" ); return new { fps_max = a, inactive = b, now = 1f / Time.Delta };
