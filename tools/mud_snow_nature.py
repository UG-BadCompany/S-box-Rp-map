"""Lists every plant and rock that nature.cs places on the ground of world.cs (its seed is fixed) in .build/mudsnow_nature.txt. mud_snow.cs repaints from it wherever its own ground changes or goes back.
Run once, and again after a change of nature.cs or world.cs: python mud_snow_nature.py"""
import subprocess, sys
from sb import ROOT
T = ROOT / "tools"; n = (T / "nature.cs").read_text("utf-8-sig"); head = n[:n.index('var root = Root( "Nature" );')].replace("../.build/roads.json", "../.build/mudsnow_base_roads.json").replace("../.build/camp_trees.txt", "../.build/mudsnow_camp_trees.txt")
head = 'heights = System.IO.File.ReadAllBytes( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/mudsnow_base_height.f32" ) );\n' + head
tail = """
var inv = System.Globalization.CultureInfo.InvariantCulture; var rows = placed.Select( p => { var s = spec[p.id]; return string.Create( inv, $"{p.id}|{ModelOf( p.id )}|{p.x}|{p.y}|{p.scale}|{p.yaw}|{s.sink}|{s.tilt}|{(IsTree( p.id ) ? "T" : IsRock( p.id ) ? "R" : "P")}|{(byHand.Contains( (p.x, p.y) ) ? 1 : 0)}" ); } ).ToArray();
System.IO.File.WriteAllLines( System.IO.Path.Combine( Project.Current.RootDirectory.FullName, "../.build/mudsnow_nature.txt" ), rows ); return new { rows = rows.Length, seconds = clock.Elapsed.TotalSeconds };
"""
p = ROOT / ".build" / "mudsnow_nature_list.cs"; p.write_text(head + tail, "utf-8"); sys.exit(subprocess.run([sys.executable, "sb.py", "cs", "lib.cs", str(p)], cwd=T).returncode)
