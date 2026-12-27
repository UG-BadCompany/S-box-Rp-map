import re
from pathlib import Path
R = Path(r"C:\Users\thoma\Desktop\buildrp map")
g = lambda n: (R / ".build" / n).read_text("utf-8-sig")
lib = re.sub(r"^\s*\};\s*", "", g("pd_lib.txt"))
b = g("pd_body1.txt")
b = re.sub(r'\tbld = "XB"; *\r?\n', "", b).replace(' Text( "1 CIVIC AVENUE", At( fe, 8.1f, .47f, 45.6f ), fe.n, .001f, Color.White );', "")
out = g("pd_head.txt") + "\n" + lib + "\n" + b + "\n// ==== NEXT ====\n" + g("pd_tail.txt")
(R / "tools" / "dt_police.cs").write_text(out.replace("\r\n", "\n"), "utf-8")
print(len(out))
