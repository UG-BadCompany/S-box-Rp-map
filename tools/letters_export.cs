// Run by bake.py on the master scene (read-only for it). Writes every sign text for letters_mesh.py: its picture once per wording and font, and where it hangs.
// Why: live TextRenderers cost 7 ms a frame, and lettering printed on image sheets melted into blobs when the game lowered texture quality to save video memory.
var s = Editor.SceneEditorSession.Active.Scene; if ( s.Source?.ResourcePath != "scenes/ironvale_county.scene" || Game.IsPlaying ) throw new Exception( "open the master scene, not playing" );
var clock = System.Diagnostics.Stopwatch.StartNew(); var dir = System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/letters" ); System.IO.Directory.CreateDirectory( dir );
var texts = s.GetAllComponents<TextRenderer>().Where( t => t.Active && !string.IsNullOrWhiteSpace( t.Text ) && t.WorldScale.x > 0 ).ToArray(); const float PX = 128;
string Id( TextRenderer t ) { ulong h = 14695981039346656037UL; foreach ( char c in $"{t.Text}|{t.TextScope.FontName}|{t.TextScope.FontWeight}|{t.TextScope.FontItalic}|{t.TextScope.LineHeight}|{t.TextScope.LetterSpacing}|{PX}" ) h = (h ^ c) * 1099511628211UL; return $"{h:x16}"; }
var made = new Dictionary<string, (Texture tex, float px)>();
foreach ( var g in texts.GroupBy( Id ) )
{
	var scope = g.First().TextScope; scope.TextColor = Color.White; scope.FontSize = PX; var tex = TextRendering.GetOrCreateTexture( scope, default, TextFlag.Center ); float px = PX;
	if ( tex.Width > 4000 ) { px = scope.FontSize = MathF.Floor( PX * 3900 / tex.Width ); tex = TextRendering.GetOrCreateTexture( scope, default, TextFlag.Center ); } made[g.Key] = (tex, px);
}
await System.Threading.Tasks.Task.Delay( 700 ); // glyphs are uploaded over the next frames
int blank = 0, written = 0;
foreach ( var (id, m) in made )
{
	cancellationToken.ThrowIfCancellationRequested(); var file = System.IO.Path.Combine( dir, id + ".bin" ); if ( System.IO.File.Exists( file ) && new System.IO.FileInfo( file ).Length == 8 + m.tex.Width * m.tex.Height ) continue;
	var src = m.tex.GetPixels(); var data = new byte[8 + src.Length]; BitConverter.GetBytes( m.tex.Width ).CopyTo( data, 0 ); BitConverter.GetBytes( m.tex.Height ).CopyTo( data, 4 ); bool any = false; for ( int i = 0; i < src.Length; i++ ) { data[8 + i] = src[i].a; any |= src[i].a > 128; }
	if ( !any ) { blank++; continue; } System.IO.File.WriteAllBytes( file, data ); written++;
}
if ( blank > 0 ) throw new Exception( $"{blank} texts came out blank" );
var rows = new List<object>(); int raised = 0; var list = new List<string>();
// Raised letters: names and signs fixed to a building's own wall, letters of 16 cm and up. Flat: street signs, road and floor paint, small print, menus,
// notices, plot boards, anything on a prop or kit model, and everything on doors.
var paper = new System.Text.RegularExpressions.Regex( @"\b(LOT|PLOT|LEASE|TO LET|FOR SALE|SPEED|LIMIT|MPH|PARKING|NO |KEEP|DANGER|WARNING|CAUTION|EXIT|STAIRS?|LEVEL|FLOOR|ROOM|BAY|GATE|MENU|OPEN|CLOSED|PRIVATE|STAFF|AHEAD|SLOW|STOP|YIELD|ONE WAY|DELIVERIES|FIRE LANE|SWL|MAX HEIGHT|GET OUT|VEHICLES ONLY)\b|^[A-Z]?\d{1,2}$|\d\.\d\d|\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase );
bool Raised( TextRenderer t, float letter )
{
	if ( letter < 6.2f || paper.IsMatch( t.Text ) || t.GameObject.Root.Name is "Road Network" or "Tunnels" or "Underground Network" ) return false; var front = t.WorldRotation.Backward; if ( MathF.Abs( front.z ) > .3f ) return false;
	var hit = s.Trace.Ray( t.WorldPosition + front * 2, t.WorldPosition - front * 9 ).IgnoreGameObjectHierarchy( t.GameObject ).Run(); if ( !hit.Hit || hit.GameObject is null || hit.GameObject.Components.Get<MeshComponent>( FindMode.EverythingInSelf ) is null ) return false;
	// a board on posts or a panel hung in the air has a back within 18 cm; a wall, or a fascia on a wall, has not
	var back = s.Trace.Ray( hit.EndPosition - front * 7, hit.EndPosition + front * .5f ).IgnoreGameObjectHierarchy( t.GameObject ).Run(); return !back.Hit || back.StartedSolid;
}
foreach ( var t in texts )
{
	var id = Id( t ); var (tex, px) = made[id]; float k = t.Scale * t.FontSize / px, w = tex.Width * k / 2, h = tex.Height * k / 2; var tx = t.WorldTransform; Vector3 P( float y, float z ) => tx.PointToWorld( new Vector3( -.12f, -y, z ) ); // engine text faces -X and reads towards -Y
	var door = Guid.Empty; for ( var o = t.GameObject; o is not null && o is not Scene; o = o.Parent ) if ( o.Components.GetAll( FindMode.EverythingInSelf ).Any( c => c.GetType().Name.Contains( "Door" ) ) ) { door = o.Id; break; }
	float[] V( Vector3 v ) => new[] { v.x, v.y, v.z }; var a = P( -w, h ); var p = t.WorldPosition; var c = t.Color;
	bool up = door == Guid.Empty && Raised( t, .72f * t.FontSize * t.Scale * t.WorldScale.x ); if ( up ) { raised++; list.Add( $"{t.GameObject.Root.Name} | {t.Text} | {.72f * t.FontSize * t.Scale * t.WorldScale.x * .0254f:0.00} m | {p / 39.37f:0.0}" ); }
	rows.Add( new { raised = up, letter = .72f * t.FontSize * t.Scale * t.WorldScale.x, id, w = tex.Width, h = tex.Height, color = new[] { c.r, c.g, c.b }, root = t.GameObject.Root.Name, door, cell = new[] { (int)MathF.Floor( p.x / 1575 ), (int)MathF.Floor( p.y / 1575 ), (int)MathF.Floor( p.z / 472 ) }, at = V( p ), a = V( a ), u = V( P( w, h ) - a ), v = V( P( -w, -h ) - a ) } );
}
System.IO.File.WriteAllText( System.IO.Path.Combine( dir, "texts.json" ), Json.Serialize( rows ) );
System.IO.File.WriteAllLines( System.IO.Path.Combine( dir, "raised.txt" ), list.OrderBy( q => q ) );
return new { raised, texts = texts.Length, unique = made.Count, written, seconds = clock.Elapsed.TotalSeconds };
