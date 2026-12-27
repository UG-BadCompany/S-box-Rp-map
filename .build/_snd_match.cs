#line 1 "snd_match.cs"
var sc = Editor.SceneEditorSession.Active.Scene; var all = sc.GetAllComponents<SoundscapeTrigger>().Where( t => t.Type == SoundscapeTrigger.TriggerType.Box ).ToArray(); int ok = 0, n = 0;
foreach ( var d in sc.GetAllComponents<DspVolume>() ) { n++; var b = d.SceneVolume.Box; var c = d.WorldPosition + b.Center; var t = all.OrderBy( q => (q.WorldPosition - c).Length ).First(); var h = b.Size / 2;
 bool In( Vector3 k ) => t.TestListenerPosition( c + new Vector3( h.x * k.x, h.y * k.y, h.z * k.z ) );
 if ( In( new( .95f, 0, 0 ) ) && In( new( 0, .95f, 0 ) ) && In( new( 0, 0, .95f ) ) && !In( new( 1.05f, 0, 0 ) ) && !In( new( 0, 1.05f, 0 ) ) && !In( new( 0, 0, 1.05f ) ) ) ok++; }
return new { echoVolumes = n, matchingSoundZones = ok, triggers = sc.GetAllComponents<SoundscapeTrigger>().Count() };
