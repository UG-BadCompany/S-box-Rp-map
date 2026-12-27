#line 1 "snd_api.cs"
string D( Type t ) => t.FullName + ": " + string.Join( " | ", t.GetProperties( System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly ).Select( p => p.PropertyType.Name + " " + p.Name ) );
var asm = typeof( Component ).Assembly.GetTypes().Concat( typeof( ModelRenderer ).Assembly.GetTypes() ).Distinct();
return asm.Where( t => t.Name is "SoundscapeTrigger" or "Soundscape" or "SoundPointComponent" or "SoundBoxComponent" or "BaseSoundComponent" or "SoundEvent" or "LoopedSound" or "StingSound" or "AudioReverbZone" or "TriggerType" ).Select( t => t.IsEnum ? t.FullName + ": " + string.Join( ",", Enum.GetNames( t ) ) : D( t ) ).ToArray();
