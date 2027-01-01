"""One-time change of dt_halls.cs (31 Dec 2026): the old night club block of the Freight House goes, music_bar.cs builds the bar."""
from sb import ROOT
f = ROOT / "tools" / "dt_halls.cs"; raw = f.read_bytes(); t = raw.decode("utf-8-sig"); nl = "\r\n" if "\r\n" in t else "\n"
a = t.index("\t// ---- night club on the ground floor of the freight house"); b = t.index('\tEnd( "Calloway Yard" );', a)
t = t[:a] + '\t// ---- ground floor of the freight house: the live music bar THE FREIGHT ROOM stands under its own root, tools/music_bar.cs (run it after this script). Only the words over its stage are here, for the signs system' + nl + '\t{ bld = "Freight Room"; Text( "THE FREIGHT ROOM", V3( -307.5f, -55.6f, F + 2.55f ), V3( 0, -1, 0 ), .5f, new Color( 1f, .2f, .35f ), "Poppins" ); }' + nl + t[b:]
f.write_bytes((b"\xef\xbb\xbf" if raw[:3] == b"\xef\xbb\xbf" else b"") + t.encode("utf-8")); print("dt_halls", len(raw), "->", f.stat().st_size)
