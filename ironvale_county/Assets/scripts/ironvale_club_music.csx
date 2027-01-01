using Sandbox;
using System;
using System.Collections.Generic;

/// <summary>Music by YouTube link in the night club Fuse. The page, YouTube's own watch page as in the cinema (ironvale_theater.csx), shows on the small monitor of the music panel in the office; its sound is heard by everybody who is in the club.
/// The host keeps the state; everybody, late joiners included, opens the page at the same second of the shared clock. Only the 11 characters of a video id travel between players. While a link plays, the club's own music is silent (ironvale_club.csx, Records).
/// Keys, engine buttons in this order: 0 play, 1 pause, 2 stop, 3 next, 4 quieter, 5 louder, 6 off for me. The object must have NetworkMode Object.</summary>
[Title( "Ironvale Club Music" ), Category( "Ironvale" ), Icon( "queue_music" )]
public sealed class IronvaleClubMusic : Component
{
	[Property] public Sandbox.WorldPanel PagePanel { get; set; }
	[Property] public float PictureScale { get; set; } = .405f;	// 612 panel points fill the height of the monitor
	[Property] public List<GameObject> Keys { get; set; } = new();
	[Property] public ModelRenderer StateSign { get; set; }
	[Property] public List<Model> StateModels { get; set; } = new();	// ready, playing, paused, last, none, off, added
	[Property] public List<Vector3> ZoneMins { get; set; } = new();	// where the music is heard: hall, VIP room, office
	[Property] public List<Vector3> ZoneMaxs { get; set; } = new();

	[Sync( SyncFlags.FromHost )] public string VideoCode { get; set; } = "";
	[Sync( SyncFlags.FromHost )] public double StartedAt { get; set; }
	[Sync( SyncFlags.FromHost )] public int Showing { get; set; }	// counts the songs, so that the same one can start again
	[Sync( SyncFlags.FromHost )] public bool Paused { get; set; }
	[Sync( SyncFlags.FromHost )] public double HeldAt { get; set; }
	[Sync( SyncFlags.FromHost )] public string NextCodes { get; set; } = "";	// 11 characters each

	/// <summary>The light desk (All off, Cleaning) holds the music; it goes on when the show comes back. Host only.</summary>
	[Sync( SyncFlags.FromHost )] public bool DeskHolds { get; set; }
	public void Desk( bool quiet )
	{
		if ( !Networking.IsHost || quiet == DeskHolds ) return; double now = IronvaleClock.Now(); if ( quiet && Chosen && !Paused ) { DeskHolds = true; Pause( now ); } else if ( !quiet && DeskHolds ) { DeskHolds = false; if ( Chosen && Paused ) Resume( now ); }
	}

	/// <summary>A link is chosen: the club's own music is silent, also during a pause.</summary>
	public bool Chosen => !string.IsNullOrEmpty( VideoCode );

	const int IsReady = 0, IsPlaying = 1, IsPaused = 2, SayLast = 3, SayNone = 4, IsOff = 5, SayAdded = 6, MostNext = 20, Wide = 983, High = 553;
	int note = -1, sign = -1, shown, held = -1, told = -1; double noteUntil, nextCheck, lastAsk, lastGuest, nextCount; bool here, pageHeld, notForMe; float fitted; string playing = ""; bool[] wasOn;
	Component lastPressed; PlayerController me; Sandbox.UI.WebPanel page; Sandbox.UI.Panel window; GameObject entry; Sandbox.UI.TextEntry box; Sandbox.UI.Label hint;

	protected override void OnUpdate() { if ( here ) Feel(); var now = RealTime.NowDouble; if ( now < nextCheck ) return; nextCheck = now + .25; Watch(); Finished(); Empty( now ); }

	/// <summary>When a song is over YouTube goes on to a video of its own choice, different for everybody. The address of the page shows it: the host is told, and the next song of the list starts, or the club's own music comes back.</summary>
	void Finished()
	{
		if ( playing == "" || pageHeld || told == Showing || page?.Surface is null || IronvaleClock.Now() - StartedAt < 15 ) return; var url = page.Surface.Url; if ( string.IsNullOrEmpty( url ) || !url.Contains( "/watch" ) ) return;
		var id = IronvaleTheater.VideoId( url ); if ( id == "" || id == playing ) return; told = Showing; Dark(); Over( Showing );
	}
	[Rpc.Host]
	public void Over( int number ) { double now = IronvaleClock.Now(); if ( number != Showing || !Chosen || Paused || now - StartedAt < 15 || !Near() ) return; Next( now ); }
	void Next( double now ) { if ( NextCodes.Length >= 11 ) { var next = NextCodes.Substring( 0, 11 ); NextCodes = NextCodes.Substring( 11 ); Start( next, now ); } else { VideoCode = ""; Paused = DeskHolds = false; } }

	/// <summary>Host: the music ends when nobody has been in the club for three minutes.</summary>
	void Empty( double now )
	{
		if ( !Networking.IsHost || !Chosen ) { lastGuest = now; return; } if ( now < nextCount ) return; nextCount = now + 5; foreach ( var q in Scene.GetAllComponents<PlayerController>() ) if ( Within( q.WorldPosition + new Vector3( 0, 0, 36 ), 400 ) ) { lastGuest = now; return; }
		if ( now - lastGuest > 180 ) { VideoCode = NextCodes = ""; Paused = DeskHolds = false; }
	}

	/// <summary>Host: the caller stands in the club. A game mode whose players cannot be matched is let through.</summary>
	bool Near() { var who = Rpc.CallerId; foreach ( var q in Scene.GetAllComponents<PlayerController>() ) if ( q.Network.OwnerId == who ) return Within( q.WorldPosition + new Vector3( 0, 0, 36 ), 200 ); return true; }
	protected override void OnDisabled() { Dark(); CloseEntry(); }

	void Watch()
	{
		bool inside = Inside(); if ( inside != here ) { here = inside; wasOn = null; held = -1; lastPressed = null; if ( !here ) CloseEntry(); }
		if ( entry is not null && box is null ) FillEntry(); Tell(); if ( here && held is 4 or 5 ) Volume( held == 5 );
		double at = IronvaleClock.Now() - StartedAt; string want = here && !notForMe && Chosen && (at >= 0 || Paused) ? VideoCode : "";
		if ( Paused && (playing == "" || shown != Showing) ) want = "";	// who comes in during a pause gets the page when it goes on
		if ( playing != "" && shown != Showing ) Dark(); if ( playing != "" && pageHeld != Paused ) Hold( Paused ); if ( playing != "" ) Fit();
		if ( want == playing ) return; if ( playing != "" || want == "" ) Dark(); if ( want != "" ) { shown = Showing; Open( want, at ); }
	}

	/// <summary>Is this computer's player in the club? The body counts, not the camera.</summary>
	bool Inside()
	{
		var eye = Scene.Camera; if ( !eye.IsValid() ) return false; var p = eye.WorldPosition; if ( !Within( p, 500 ) ) { me = null; return false; }	// far away nothing is searched
		if ( !me.IsValid() || me.IsProxy || me.WorldPosition.Distance( p ) > 400 ) { me = null; float near = float.MaxValue; foreach ( var q in Scene.GetAllComponents<PlayerController>() ) { if ( q.IsProxy ) continue; float d = q.WorldPosition.Distance( p ); if ( d < near ) { near = d; me = q; } } }
		if ( me.IsValid() ) p = me.WorldPosition + new Vector3( 0, 0, 36 ); return Within( p, 0 );
	}
	bool Within( Vector3 p, float more )
	{
		for ( int i = 0; i < ZoneMins.Count && i < ZoneMaxs.Count; i++ ) { Vector3 a = ZoneMins[i], b = ZoneMaxs[i]; if ( p.x > a.x - more && p.y > a.y - more && p.z > a.z - more && p.x < b.x + more && p.y < b.y + more && p.z < b.z + more ) return true; }
		return false;
	}

	// ------------------------------------------------------------------ the page, as in the cinema: 1000 points wide, so that the picture fills the monitor
	void Fit()
	{
		var root = PagePanel.IsValid() ? PagePanel.GetPanel() : null; if ( root is null ) return; float s = root.ScaleToScreen; if ( s < .1f || Math.Abs( s - fitted ) < .01f ) return;
		fitted = s; float k = PictureScale * 612 / High / s; PagePanel.PanelSize = new Vector2( Wide, High ) * s; PagePanel.WorldScale = new Vector3( k, k, k );
	}
	void Open( string id, double at )
	{
		playing = id; if ( IronvaleTheater.VideoId( id ) != id || !PagePanel.IsValid() ) return;	// everybody checks again, whatever the host says
		PagePanel.Enabled = true; var root = PagePanel.GetPanel(); if ( root is null ) { playing = ""; return; }
		int second = (int)(at + .5); fitted = 0; Fit(); window = new Sandbox.UI.Panel(); window.Style.Set( "position: absolute; left: 0px; top: 0px; width: 983px; height: 553px; overflow: hidden; background-color: black;" ); root.AddChild( window );
		page = new Sandbox.UI.WebPanel(); pageHeld = false; page.Style.Set( "position: absolute; left: 0px; top: -57px; width: 1000px; height: 740px;" ); window.AddChild( page );
		page.Url = IronvaleData.WatchPage + id + (second > 2 ? "&t=" + (second + IronvaleData.PageLead) + "s" : "");
	}
	void Hold( bool on ) { if ( page?.Surface is null ) return; page.Surface.InBackgroundMode = on; pageHeld = on; }
	void Dark() { playing = ""; page = null; pageHeld = false; if ( window is not null ) { window.Delete( true ); window = null; } if ( PagePanel.IsValid() && PagePanel.Enabled ) PagePanel.Enabled = false; }

	/// <summary>YouTube's own arrow keys, 5 % a step, on this computer's page only.</summary>
	bool Volume( bool up )
	{
		if ( playing == "" || pageHeld || page?.Surface is null ) return false; var s = page.Surface; uint key = up ? 38u : 40u; s.HasKeyFocus = true; s.TellKey( key, default, true ); s.TellKey( key, default, false ); return true;
	}

	void Tell()
	{
		int k = note >= 0 && RealTime.NowDouble < noteUntil ? note : !Chosen ? IsReady : notForMe ? IsOff : Paused ? IsPaused : IsPlaying;
		if ( k == sign || !StateSign.IsValid() || k >= StateModels.Count ) return; sign = k; StateSign.Model = StateModels[k];
	}
	void Note( int n ) { note = n; noteUntil = RealTime.NowDouble + 3; nextCheck = 0; }

	// ------------------------------------------------------------------ keys. Only the host changes anything.
	void Feel()
	{
		int n = Keys.Count;
		if ( me.IsValid() )
		{
			var p = me.Pressed; if ( p == lastPressed ) return; lastPressed = p; held = -1; if ( !p.IsValid() ) return;
			for ( int i = 0; i < n; i++ ) if ( Keys[i].IsValid() && Keys[i] == p.GameObject ) { held = i; nextCheck = RealTime.NowDouble + .5; Press( i ); return; }
			return;
		}
		bool first = wasOn is null; if ( first ) wasOn = new bool[n];	// a game mode without the engine's player: the key in front of the camera
		for ( int i = 0; i < n; i++ )
		{
			if ( !Keys[i].IsValid() ) continue; var b = Keys[i].Components.Get<Sandbox.Mapping.Button>(); if ( b is null ) continue; bool now = b.IsOn, was = wasOn[i]; wasOn[i] = now; if ( first || !now || was ) continue;
			var eye = Scene.Camera; if ( !eye.IsValid() ) return; var to = Keys[i].WorldPosition - eye.WorldPosition; if ( to.Length < 160 && Vector3.Dot( to.Normal, eye.WorldRotation.Forward ) > .97f ) Press( i );
		}
	}

	public void Press( int action )
	{
		if ( action == 0 ) { if ( Chosen && Paused ) Ask( 12, "" ); else OpenEntry(); }
		else if ( action == 1 && Chosen && Paused ) Ask( 12, "" );
		else if ( action is 1 or 2 && !Chosen ) Note( SayNone );
		else if ( action == 3 && string.IsNullOrEmpty( NextCodes ) ) Note( SayLast );
		else if ( action is 4 or 5 ) { if ( !Volume( action == 5 ) ) { held = -1; Note( Chosen && notForMe ? IsOff : Chosen && Paused ? IsPaused : SayNone ); } }
		else if ( action == 6 ) { notForMe = !notForMe; if ( Chosen ) nextCheck = 0; else Note( notForMe ? IsOff : IsReady ); }
		else Ask( action, "" );
	}

	/// <summary>1 pause, 12 go on, 2 stop, 3 next, 10 play this now, 11 put it on the list.</summary>
	[Rpc.Host]
	public void Ask( int action, string id )
	{
		double now = IronvaleClock.Now(); if ( now - lastAsk < .15 && now >= lastAsk || !Near() ) return; lastAsk = now;	// nobody can flood the control, nobody turns it from outside
		if ( action >= 10 && (id is null || id.Length != 11 || IronvaleTheater.VideoId( id ) != id) ) return;
		if ( action == 1 ) { if ( Chosen && !Paused ) Pause( now ); } else if ( action == 12 ) { if ( Chosen && Paused ) Resume( now ); DeskHolds = false; }
		else if ( action == 2 ) { VideoCode = ""; Paused = DeskHolds = false; }
		else if ( action == 3 && NextCodes.Length >= 11 ) Next( now );
		else if ( action == 10 ) Start( id, now );
		else if ( action == 11 ) { if ( !Chosen ) Start( id, now ); else if ( NextCodes.Length < MostNext * 11 ) NextCodes += id; }
	}
	void Pause( double now ) { if ( now <= StartedAt ) return; HeldAt = now - StartedAt; Paused = true; }
	void Resume( double now ) { StartedAt = now - HeldAt; Paused = false; }
	void Start( string id, double now ) { StartedAt = now + 1; Paused = DeskHolds = false; Showing++; VideoCode = id; }

	// ------------------------------------------------------------------ the little window for the link, on the operator's own display
	void OpenEntry() { if ( entry is not null ) { CloseEntry(); return; } entry = new GameObject( true, "Club music link" ); entry.NetworkMode = NetworkMode.Never; entry.Components.Create<ScreenPanel>(); FillEntry(); }
	void FillEntry()
	{
		if ( !entry.IsValid() ) { entry = null; return; } var root = entry.Components.Get<ScreenPanel>().GetPanel(); if ( root is null ) return;
		var card = new Sandbox.UI.Panel(); card.Style.Set( "position: absolute; left: 30%; top: 58%; width: 40%; padding: 24px; flex-direction: column; background-color: rgba( 14, 14, 18, 0.96 ); border-radius: 8px; color: white; font-size: 20px; pointer-events: all;" ); root.AddChild( card );
		var title = new Sandbox.UI.Label(); title.Text = "YouTube link of the music"; card.AddChild( title );
		box = new Sandbox.UI.TextEntry(); box.Placeholder = "https://www.youtube.com/watch?v=..."; box.MaxLength = 300; box.Style.Set( "margin-top: 12px; padding: 10px; height: 46px; background-color: rgba( 255, 255, 255, 0.10 ); pointer-events: all;" ); card.AddChild( box );
		hint = new Sandbox.UI.Label(); hint.Text = " "; hint.Style.Set( "margin-top: 10px; font-size: 16px; color: #ffb070;" ); card.AddChild( hint );
		var row = new Sandbox.UI.Panel(); row.Style.Set( "margin-top: 12px; flex-direction: row;" ); card.AddChild( row ); Knob( row, "Play now", 10 ); Knob( row, "Add to list", 11 ); Knob( row, "Cancel", 0 ); box.Focus();
	}
	void Knob( Sandbox.UI.Panel row, string text, int action )
	{
		var b = new Sandbox.UI.Label(); b.Text = text; b.Style.Set( "padding: 10px 26px; margin-right: 12px; background-color: #1d5f66; border-radius: 4px; pointer-events: all; cursor: pointer;" ); row.AddChild( b );
		b.AddEventListener( "onclick", () => { if ( action > 0 ) Submit( action ); else CloseEntry(); } );
	}
	void Submit( int action ) { var id = IronvaleTheater.VideoId( box.Text ); if ( id == "" ) { hint.Text = "This is not a link to a YouTube video."; return; } if ( action == 11 && NextCodes.Length >= MostNext * 11 ) { hint.Text = "The list is full."; return; } notForMe = false; Ask( action, id ); CloseEntry(); if ( action == 11 ) Note( SayAdded ); }
	void CloseEntry() { if ( entry is null ) return; if ( entry.IsValid() ) entry.Destroy(); entry = null; box = null; hint = null; }

	/// <summary>One line for tests.</summary>
	public string Report() => $"in club {here}, song '{VideoCode}' no. {Showing}, paused {Paused} at {HeldAt:0.0}, list {NextCodes.Length / 11}, page here '{playing}' held {pageHeld}, off for me {notForMe}, display {sign}, window {entry is not null}";
}
