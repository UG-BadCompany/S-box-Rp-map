using Sandbox;
using Sandbox.Mapping;
using System;
using System.Collections.Generic;

/// <summary>The cinema in the theatre: a flown screen, and YouTube's own watch page on it, opened at the same second for everybody.
/// The page is hung so that the film fills the cloth: its head line lies above the upper edge, the text below the lower one. The film, YouTube's player and its advertising are never covered or touched.
/// YouTube's embed player cannot be used: it answers error 153, because the game's browser sends no referrer (tried 30 Dec 2026, also with origin and widget_referrer, on youtube.com and youtube-nocookie.com).
/// The host keeps the state (screen up or down since when, which video since when); everybody, late joiners included, works out the rest from the shared clock.
/// Only the 11 characters of a video id ever travel between players, never an address, so no other site can be shown. Nothing on the page is clicked by the map; volume is YouTube's own arrow key, pause the browser's own background mode, both only on the page of the computer they belong to.
/// Controls: a panel on the wall (tools/kit_cinema.py) with engine buttons. Until 30 Dec 2026 a press never arrived: the collision box of the old stand enclosed its buttons, so a player's look always ended on the stand.
/// The object must have NetworkMode Object. It also hands out the host's clock, which the traffic lights and the day use.</summary>
[Title( "Ironvale Cinema" ), Category( "Ironvale" ), Icon( "theaters" )]
public sealed class IronvaleTheater : Component
{
	[Property] public GameObject FlownFrame { get; set; }		// the flown frame; moves between Lowered and Lowered + LiftBy
	[Property] public Sandbox.WorldPanel PagePanel { get; set; }	// world panel on the cloth
	[Property] public GameObject TitleCard { get; set; }		// logo on the cloth whenever no video is chosen; a model, so it moves with the frame
	[Property] public float PictureScale { get; set; } = 6.1757f;	// 612 panel points fill the 4.80 m height of the cloth (8.53 m wide, 16:9)
	[Property] public Vector3 Lowered { get; set; }
	[Property] public Vector3 LiftBy { get; set; }
	/// <summary>The keys of the panel, engine buttons (Sandbox.Mapping.Button, mode Continuous) in the order of Press. Scripts cannot take a press themselves: the engine's press type clashes by name with others.</summary>
	[Property] public List<GameObject> PostButtons { get; set; } = new();
	[Property] public ModelRenderer StateSign { get; set; }		// lit words in the display of the panel
	[Property] public List<Model> StateModels { get; set; } = new();	// in the order of the constants below
	[Property] public Vector3 HallMins { get; set; }		// auditorium, balcony and stage, inner faces of the walls: the page, picture and sound, exists only for players inside
	[Property] public Vector3 HallMaxs { get; set; }

	[Sync( SyncFlags.FromHost )] public bool ScreenDown { get; set; }
	[Sync( SyncFlags.FromHost )] public double MovedAt { get; set; }
	[Sync( SyncFlags.FromHost )] public string VideoCode { get; set; } = "";
	[Sync( SyncFlags.FromHost )] public double StartedAt { get; set; }
	[Sync( SyncFlags.FromHost )] public double HostClock { get; set; }
	[Sync( SyncFlags.FromHost )] public int Showing { get; set; }		// counts the films, so that the same one can start again
	[Sync( SyncFlags.FromHost )] public bool Paused { get; set; }
	[Sync( SyncFlags.FromHost )] public double HeldAt { get; set; }		// seconds into the film at which it was paused
	[Sync( SyncFlags.FromHost )] public string NextCodes { get; set; } = "";	// the list: video ids in a row, 11 characters each
	[Sync( SyncFlags.FromHost )] public bool LightsTurned { get; set; }	// LIGHTS was pressed: the opposite of what the film asks for

	const int IsUp = 0, IsMoving = 1, IsReady = 2, IsPlaying = 3, IsPaused = 4, SayLast = 5, SayNone = 6, IsOff = 7, SayAdded = 8, MostNext = 12;
	int note = -1, sign = -1, shownFilm, held = -1; double noteUntil; bool pageHeld; Component lastPressed; Sandbox.UI.WebPanel page;

	const int Wide = 983, High = 553;	// points of the page that show on the cloth: the film, 16:9
	const float Travel = 11;	// seconds for the way up or down
	double nextClock, heardClock, nextCheck, lastAsk; float shown = -1; bool inHall; bool[] wasOn; float fitted; string playing = ""; bool notForMe;
	PlayerController me; Sandbox.UI.Panel window; GameObject entry; Sandbox.UI.TextEntry box; Sandbox.UI.Label hint;

	protected override void OnUpdate()
	{
		KeepClock(); Move(); if ( inHall ) Feel();
		var now = RealTime.NowDouble; if ( now < nextCheck ) return; nextCheck = now + .25; Watch();
	}

	protected override void OnDisabled() { var s = IronvaleClock.State; s.Film = false; s.InHall = false; Dark(); CloseEntry(); }	// the house lights come back

	// ------------------------------------------------------------------ the host's clock
	void KeepClock()
	{
		if ( Networking.IsHost ) { IronvaleClock.State.Offset = 0; if ( RealTime.NowDouble > nextClock ) { nextClock = RealTime.NowDouble + 20; HostClock = RealTime.GlobalNow; } }
		else if ( HostClock != heardClock ) { heardClock = HostClock; double off = HostClock - RealTime.GlobalNow; if ( Math.Abs( off - IronvaleClock.State.Offset ) > .5 ) IronvaleClock.State.Offset = Math.Abs( off ) < .5 ? 0 : off; }
	}

	// ------------------------------------------------------------------ the screen
	void Move()
	{
		if ( !FlownFrame.IsValid() ) return;
		float t = Math.Clamp( (float)((IronvaleClock.Now() - MovedAt) / Travel), 0, 1 ); t = t * t * (3 - 2 * t); float up = ScreenDown ? 1 - t : t;
		if ( up == shown ) return; shown = up; FlownFrame.WorldPosition = Lowered + LiftBy * up;
	}

	// ------------------------------------------------------------------ the page, only for people in the hall
	void Watch()
	{
		bool here = Inside();
		if ( here != inHall ) { inHall = here; wasOn = null; held = -1; }
		var s = IronvaleClock.State; s.HallMins = HallMins; s.HallMaxs = HallMaxs; s.InHall = here; s.Film = (ScreenDown && !Paused && !string.IsNullOrEmpty( VideoCode )) != LightsTurned;	// IronvaleDayNight lowers the house lights
		if ( TitleCard.IsValid() ) { bool card = (string.IsNullOrEmpty( VideoCode ) || Paused && playing == "") && shown >= 0 && shown < .999f; if ( TitleCard.Enabled != card ) TitleCard.Enabled = card; }	// from the shared state, so the same for all
		if ( entry is not null && box is null ) FillEntry();
		Tell(); if ( here && held is 7 or 8 ) Volume( held == 8 );	// QUIETER and LOUDER go on while they are held
		double at = IronvaleClock.Now() - StartedAt; string want = here && ScreenDown && !notForMe && shown < .02f && (at >= 0 || Paused) && VideoCode is not null ? VideoCode : "";
		if ( Paused && (playing == "" || shownFilm != Showing) ) want = "";	// who comes in during a pause gets the page when it goes on
		if ( playing != "" && shownFilm != Showing ) Dark(); if ( playing != "" && pageHeld != Paused ) Hold( Paused );
		if ( playing != "" ) Fit(); if ( want == playing ) return; if ( playing != "" || want == "" ) Dark(); if ( want != "" ) { shownFilm = Showing; Open( want, at ); }	// a panel needs a frame to appear: Open tries again until it is there
	}

	/// <summary>Is this computer's player in the hall? The body counts, not the camera, which in third person can stand on the other side of a wall. Without a body (spectator, other game modes) the camera.</summary>
	bool Inside()
	{
		var eye = Scene.Camera; if ( !eye.IsValid() ) return false; var p = eye.WorldPosition;
		if ( !me.IsValid() || me.IsProxy || me.WorldPosition.Distance( p ) > 400 ) { me = null; float near = float.MaxValue; foreach ( var q in Scene.GetAllComponents<PlayerController>() ) { if ( q.IsProxy ) continue; float d = q.WorldPosition.Distance( p ); if ( d < near ) { near = d; me = q; } } }
		if ( me.IsValid() ) p = me.WorldPosition + new Vector3( 0, 0, 36 );
		return p.x > HallMins.x && p.y > HallMins.y && p.z > HallMins.z && p.x < HallMaxs.x && p.y < HallMaxs.y && p.z < HallMaxs.z;
	}

	/// <summary>The engine draws panels with its own magnification. The page must always be 1000 points wide, or YouTube arranges it differently.</summary>
	void Fit()
	{
		var root = PagePanel.IsValid() ? PagePanel.GetPanel() : null; if ( root is null ) return; float s = root.ScaleToScreen; if ( s < .1f || Math.Abs( s - fitted ) < .01f ) return;
		fitted = s; float k = PictureScale * 612 / High / s; PagePanel.PanelSize = new Vector2( Wide, High ) * s; PagePanel.WorldScale = new Vector3( k, k, k );
	}

	void Open( string id, double at )
	{
		playing = id; if ( VideoId( id ) != id || !PagePanel.IsValid() ) return;	// everybody checks again, whatever the host says
		PagePanel.Enabled = true; var root = PagePanel.GetPanel(); if ( root is null ) { playing = ""; return; }
		int second = (int)(at + .5); fitted = 0; Fit(); window = new Sandbox.UI.Panel(); window.Style.Set( "position: absolute; left: 0px; top: 0px; width: 983px; height: 553px; overflow: hidden; background-color: black;" ); root.AddChild( window );
		// The page is 1000 wide, never more: from about 1016 on YouTube puts the film small beside a column of recommendations. Head line 56 points, scroll bar 15 at the right, the film between them 985 x 554.
		page = new Sandbox.UI.WebPanel(); pageHeld = false; page.Style.Set( "position: absolute; left: 0px; top: -57px; width: 1000px; height: 740px;" ); window.AddChild( page );
		page.Url = IronvaleData.WatchPage + id + (second > 2 ? "&t=" + (second + IronvaleData.PageLead) + "s" : "");
	}

	/// <summary>Pause: the browser stops the film and keeps its place and its last picture.</summary>
	void Hold( bool on ) { if ( page?.Surface is null ) return; page.Surface.InBackgroundMode = on; pageHeld = on; }

	/// <summary>YouTube's own arrow keys, 5 % a step, on this computer's page only. YouTube remembers the value for the next film.</summary>
	bool Volume( bool up )
	{
		if ( playing == "" || pageHeld || page?.Surface is null ) return false; var s = page.Surface; uint key = up ? 38u : 40u;
		s.HasKeyFocus = true; s.TellKey( key, default, true ); s.TellKey( key, default, false ); return true;
	}

	/// <summary>The words in the display: short notes for the one who pressed, otherwise the state, the same for all.</summary>
	void Tell()
	{
		bool film = !string.IsNullOrEmpty( VideoCode ); int k = note >= 0 && RealTime.NowDouble < noteUntil ? note : IronvaleClock.Now() - MovedAt < Travel ? IsMoving : film && notForMe ? IsOff : film && Paused ? IsPaused : film ? IsPlaying : ScreenDown ? IsReady : IsUp;
		if ( k == sign || !StateSign.IsValid() || k >= StateModels.Count ) return; sign = k; StateSign.Model = StateModels[k];
	}
	void Note( int n ) { note = n; noteUntil = RealTime.NowDouble + 3; nextCheck = 0; }

	void Dark() { playing = ""; page = null; pageHeld = false; if ( window is not null ) { window.Delete( true ); window = null; } if ( PagePanel.IsValid() && PagePanel.Enabled ) PagePanel.Enabled = false; }

	/// <summary>The video id in a YouTube link (watch, youtu.be, shorts, live), or "" if there is none.</summary>
	public static string VideoId( string link )
	{
		if ( string.IsNullOrWhiteSpace( link ) || link.Length > 300 ) return ""; var s = link.Trim();
		if ( s.Length != 11 )
		{
			if ( s.StartsWith( "https://" ) ) s = s.Substring( 8 ); else if ( s.StartsWith( "http://" ) ) s = s.Substring( 7 );
			int cut = s.IndexOf( '/' ); if ( cut < 1 ) return ""; string host = s.Substring( 0, cut ).ToLowerInvariant(), rest = s.Substring( cut + 1 ), id = "";
			if ( host.StartsWith( "www." ) ) host = host.Substring( 4 ); else if ( host.StartsWith( "m." ) ) host = host.Substring( 2 );
			if ( host == "youtu.be" ) id = rest;
			else if ( host == "youtube.com" )
			{
				if ( rest.StartsWith( "shorts/" ) ) id = rest.Substring( 7 ); else if ( rest.StartsWith( "live/" ) ) id = rest.Substring( 5 );
				else if ( rest.StartsWith( "watch?" ) ) { int v = rest.IndexOf( "?v=" ); if ( v < 0 ) v = rest.IndexOf( "&v=" ); if ( v >= 0 ) id = rest.Substring( v + 3 ); }
			}
			if ( id.Length > 11 ) { char after = id[11]; if ( after != '?' && after != '&' && after != '/' && after != '#' ) return ""; id = id.Substring( 0, 11 ); }
			s = id;
		}
		if ( s.Length != 11 ) return "";
		for ( int i = 0; i < 11; i++ ) { char c = s[i]; if ( !(c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c >= '0' && c <= '9' || c == '-' || c == '_') ) return ""; }
		return s;
	}

	// ------------------------------------------------------------------ the panel on the wall. Only the host changes anything.
	/// <summary>The engine says which object this computer's player holds with the use key: no guess by distance or angle, no other player's press, whatever the player has in the hand.
	/// The keys are in mode Continuous, so the hold lasts as long as the key and is never missed. A game mode without the engine's player controller: the key that lights up in front of the camera.</summary>
	void Feel()
	{
		int n = PostButtons.Count;
		if ( me.IsValid() )
		{
			var p = me.Pressed; if ( p == lastPressed ) return; lastPressed = p; held = -1; if ( !p.IsValid() ) return;
			for ( int i = 0; i < n; i++ ) if ( PostButtons[i].IsValid() && PostButtons[i] == p.GameObject ) { held = i; nextCheck = RealTime.NowDouble + .5; Press( i ); return; }
			return;
		}
		bool first = wasOn is null; if ( first ) wasOn = new bool[n];
		for ( int i = 0; i < n; i++ )
		{
			var g = PostButtons[i]; if ( !g.IsValid() ) continue; var b = g.Components.Get<Button>(); if ( b is null ) continue; bool now = b.IsOn, was = wasOn[i]; wasOn[i] = now; if ( first || !now || was ) continue;
			var eye = Scene.Camera; if ( !eye.IsValid() ) return; var to = g.WorldPosition - eye.WorldPosition; if ( to.Length < 160 && Vector3.Dot( to.Normal, eye.WorldRotation.Forward ) > .97f ) Press( i );
		}
	}

	/// <summary>0 play: goes on after a pause, otherwise asks for a link; 1 pause; 2 stop; 3 next film of the list; 4 screen up or down; 5 house lights; 6 off for me: picture and sound, on this computer only; 7 quieter, 8 louder: on this computer only.</summary>
	public void Press( int action )
	{
		bool film = !string.IsNullOrEmpty( VideoCode );
		if ( action == 0 ) { if ( film && Paused ) Ask( 1, "" ); else OpenEntry(); }
		else if ( action is 1 or 2 && !film ) Note( SayNone );
		else if ( action == 3 && string.IsNullOrEmpty( NextCodes ) ) Note( SayLast );
		else if ( action == 6 ) { notForMe = !notForMe; if ( film ) nextCheck = 0; else Note( notForMe ? IsOff : IsReady ); }
		else if ( action is 7 or 8 ) { if ( !Volume( action == 8 ) ) { held = -1; Note( film && notForMe ? IsOff : film && Paused ? IsPaused : SayNone ); } }
		else Ask( action, "" );
	}

	/// <summary>1 pause or go on, 2 stop, 3 next, 4 screen, 5 lights, 10 show this film now, 11 put it on the list.</summary>
	[Rpc.Host]
	public void Ask( int action, string id )
	{
		double now = IronvaleClock.Now(); if ( action != 2 && now - lastAsk < .25 && now >= lastAsk ) return; lastAsk = now;	// nobody can flood the control
		bool film = !string.IsNullOrEmpty( VideoCode ); if ( action >= 10 && (id is null || id.Length != 11 || VideoId( id ) != id) ) return;
		if ( action == 1 && film ) { if ( Paused ) { StartedAt = now - HeldAt; Paused = false; } else if ( now > StartedAt ) { HeldAt = now - StartedAt; Paused = true; } LightsTurned = false; }
		else if ( action == 2 ) { VideoCode = ""; Paused = LightsTurned = false; }
		else if ( action == 3 && NextCodes.Length >= 11 ) { var next = NextCodes.Substring( 0, 11 ); NextCodes = NextCodes.Substring( 11 ); Start( next, now ); }
		else if ( action == 4 ) { if ( now - MovedAt < Travel ) return; ScreenDown = !ScreenDown; MovedAt = now; LightsTurned = false; if ( !ScreenDown ) { VideoCode = ""; Paused = false; } }
		else if ( action == 5 ) LightsTurned = !LightsTurned;
		else if ( action == 10 ) Start( id, now );
		else if ( action == 11 && NextCodes.Length < MostNext * 11 ) NextCodes += id;
	}

	void Start( string id, double now )
	{
		if ( !ScreenDown ) { ScreenDown = true; MovedAt = now; } StartedAt = Math.Max( now, MovedAt + Travel ) + 1; Paused = LightsTurned = false; Showing++; VideoCode = id;
	}

	/// <summary>For tests only: what this computer sees of the cinema.</summary>
	public string Report() => $"in hall {inHall}, player {(me.IsValid() ? "found" : "none")}, holds {(lastPressed.IsValid() ? lastPressed.GameObject.Name : "nothing")}, screen down {ScreenDown} at {shown:0.00}, film '{VideoCode}' no. {Showing}, paused {Paused} at {HeldAt:0.0}, list {NextCodes.Length / 11}, page here '{playing}' held {pageHeld}, off for me {notForMe}, lights turned {LightsTurned}, display {sign}, window {entry is not null}";

	// ------------------------------------------------------------------ the little window for the link, on the operator's own display
	void OpenEntry()
	{
		if ( entry is not null ) { CloseEntry(); return; }
		entry = new GameObject( true, "Cinema link" ); entry.NetworkMode = NetworkMode.Never; entry.Components.Create<ScreenPanel>(); FillEntry();
	}

	/// <summary>A panel may need a frame to appear; Watch tries again until it is there.</summary>
	void FillEntry()
	{
		if ( !entry.IsValid() ) { entry = null; return; } var root = entry.Components.Get<ScreenPanel>().GetPanel(); if ( root is null ) return;
		var card = new Sandbox.UI.Panel(); card.Style.Set( "position: absolute; left: 30%; top: 58%; width: 40%; padding: 24px; flex-direction: column; background-color: rgba( 14, 14, 18, 0.96 ); border-radius: 8px; color: white; font-size: 20px; pointer-events: all;" ); root.AddChild( card );
		var title = new Sandbox.UI.Label(); title.Text = "YouTube link of the film"; card.AddChild( title );
		box = new Sandbox.UI.TextEntry(); box.Placeholder = "https://www.youtube.com/watch?v=..."; box.MaxLength = 300; box.Style.Set( "margin-top: 12px; padding: 10px; height: 46px; background-color: rgba( 255, 255, 255, 0.10 ); pointer-events: all;" ); card.AddChild( box );
		hint = new Sandbox.UI.Label(); hint.Text = " "; hint.Style.Set( "margin-top: 10px; font-size: 16px; color: #ffb070;" ); card.AddChild( hint );
		var row = new Sandbox.UI.Panel(); row.Style.Set( "margin-top: 12px; flex-direction: row;" ); card.AddChild( row ); Knob( row, "Show now", 10 ); Knob( row, "Add to list", 11 ); Knob( row, "Cancel", 0 ); box.Focus();
	}

	void Knob( Sandbox.UI.Panel row, string text, int action )
	{
		var b = new Sandbox.UI.Label(); b.Text = text; b.Style.Set( "padding: 10px 26px; margin-right: 12px; background-color: #7a1f24; border-radius: 4px; pointer-events: all; cursor: pointer;" ); row.AddChild( b );
		b.AddEventListener( "onclick", () => { if ( action > 0 ) Submit( action ); else CloseEntry(); } );
	}

	void Submit( int action ) { var id = VideoId( box.Text ); if ( id == "" ) { hint.Text = "This is not a link to a YouTube video."; return; } if ( action == 11 && NextCodes.Length >= MostNext * 11 ) { hint.Text = "The list is full."; return; } notForMe = false; Ask( action, id ); CloseEntry(); if ( action == 11 ) Note( SayAdded ); }

	void CloseEntry() { if ( entry is null ) return; if ( entry.IsValid() ) entry.Destroy(); entry = null; box = null; hint = null; }
}
