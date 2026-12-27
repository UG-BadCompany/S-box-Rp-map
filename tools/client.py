"""Run a C# body or a tool on the test client: client.py <pid> cs file.cs | client.py <pid> tool '{json}'"""
import json, subprocess, sys
from pathlib import Path
from sb import CLI
pid, tool, *rest = sys.argv[1:]
args = {"path": str(Path(rest[0]).resolve())} if tool == "cs" else json.loads(rest[0]) if rest else {}
r = subprocess.run([str(CLI), "--connect", pid, "--call", "run_csharp" if tool == "cs" else tool, json.dumps(args)], capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=110)
print(r.stdout.strip(), r.stderr.strip())