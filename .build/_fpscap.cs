#line 1 "fpscap.cs"
ConsoleSystem.Run( "fps_max 10" ); ConsoleSystem.Run( "fps_max_inactive 10" ); await System.Threading.Tasks.Task.Delay( 1500 ); return new { fps_max = ConsoleSystem.GetValue( "fps_max" ), inactive = ConsoleSystem.GetValue( "fps_max_inactive" ), now = 1f / Time.Delta };
