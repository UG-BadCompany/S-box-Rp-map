"""The published map in Sandbox, for tests. python sandbox_start.py start | stop     (pid in .build/client.pid, only that process is ever closed)"""
import subprocess, sys, time
from sb import ENGINE, ROOT
from perf_views_lib import run
P = ROOT / ".build" / "client.pid"; L = ENGINE / "logs" / "sbox.log"
if sys.argv[1] == "stop": subprocess.run(["taskkill", "/F", "/PID", P.read_text().strip()]); P.unlink(); sys.exit()
if "sbox" in subprocess.run(["tasklist", "/FI", "IMAGENAME eq sbox*"], capture_output=True, text=True).stdout: raise SystemExit("a game or the editor is running")
p = subprocess.Popen([str(ENGINE / "sbox.exe"), "+game", "facepunch.sandbox", "workshop://3865743157", "-sw", "-w", "1920", "-h", "1080", "-mcp"], cwd=ENGINE); P.write_text(str(p.pid)); t = time.time()
while time.time() - t < 110:
    time.sleep(3); s = L.read_text("utf-8", "replace") if L.exists() and L.stat().st_mtime > t else ""
    if "has joined the game" in s: print("loaded after", round(time.time() - t), "s"); break
else: print("not loaded yet")
