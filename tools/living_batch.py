"""Several editor scripts in ONE turn of the queue: python living_batch.py a.cs lib.cs+living.cs wait:6 b.cs ...    (+ joins files, as sb.py cs does; wait:SECONDS, 10 at most)"""
import sys, time
from pathlib import Path
from sb import ROOT, call

sys.stdout.reconfigure(encoding="utf-8", errors="replace"); calls = []
for n, a in enumerate(sys.argv[1:]):
    body = ROOT / ".build" / f"_batch{n}.cs"
    body.write_text(f"await System.Threading.Tasks.Task.Delay( {min(10, float(a[5:])) * 1000:.0f} ); return \"waited\";" if a.startswith("wait:") else "\n".join(f"#line 1 \"{Path(f).name}\"\n" + Path(f).read_text("utf-8-sig") for f in a.split("+")), "utf-8")
    calls.append({"name": "run_csharp", "arguments": {"path": str(body)}})
code, out, err = call("call_tools", {"calls": calls}); print(out); print(err, file=sys.stderr); sys.exit(code)
