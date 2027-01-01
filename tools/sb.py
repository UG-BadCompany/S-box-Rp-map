"""Thin sbox-cli wrapper that avoids PowerShell quote stripping.

  python sb.py <tool> [json | key=value ...]     one call
  python sb.py cs <script.cs>                    run a C# method body in the editor
  python sb.py find <query> [<query> ...]        parallel package searches
"""
import json, os, subprocess, sys
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "ironvale_county"
ENGINE = Path(os.environ.get("FACEPUNCH_ENGINE", r"C:\Program Files (x86)\Steam\steamapps\common\sbox"))
CLI = ENGINE / "bin" / "managed" / "sbox-cli.exe"


class EditorLock:
    """One editor, many agents: serialise calls across processes, first come, first served. The OS frees the lock if a holder dies.

    Each waiter keeps a ticket file fresh; tickets that nobody has touched for 5 s belong to a dead process and are skipped.
    SB_FIRST=1 in the environment (lead only) goes to the front."""

    def __init__(self, what=""):
        self.what = what

    def __enter__(self):
        import msvcrt, time
        path = ROOT / ".build" / "editor.lock"; queue = ROOT / ".build" / "queue"
        queue.mkdir(parents=True, exist_ok=True)
        self.f = open(path, "a+"); self.asked = time.time()
        self.ticket = queue / f"{0 if os.environ.get('SB_FIRST') else 1}_{time.time_ns()}_{os.getpid()}"; self.ticket.touch()
        end = time.time() + 600; beat = 0
        while True:
            try:
                now = time.time()
                if now - beat > 1:
                    self.ticket.touch(); beat = now
                ahead = False
                for q in queue.iterdir():
                    if q.name < self.ticket.name:
                        try:
                            if now - q.stat().st_mtime < 5: ahead = True; break
                            q.unlink()
                        except OSError:
                            pass
                if not ahead:
                    self.f.seek(0)
                    msvcrt.locking(self.f.fileno(), msvcrt.LK_NBLCK, 1)
                    self.start = time.time(); self._drop(); return self
            except OSError:
                pass
            if time.time() > end:
                self._drop(); self.f.close(); raise TimeoutError("editor busy for 600 s")
            time.sleep(0.15)

    def _drop(self):
        try:
            self.ticket.unlink()
        except OSError:
            pass

    def __exit__(self, *_):
        import time
        try:
            with open(ROOT / ".build" / "queue_log.txt", "a", encoding="utf-8") as log:
                log.write(f"{time.strftime('%H:%M:%S')} waited {self.start - self.asked:.0f} ran {time.time() - self.start:.1f} {self.what}\n")
        except OSError:
            pass
        self.f.close()


def call(tool, args=None, timeout=300):
    import time
    hold = ROOT / ".build" / "hold.txt"   # written by the lead during a bake or upload
    if hold.exists() and not os.environ.get("SB_FIRST"): return 9, "", "HOLD by the lead: " + hold.read_text("utf-8-sig").strip()
    for attempt in range(20):  # a busy editor briefly stops answering; that is not the same as being closed
        with EditorLock(f"{tool} {Path(str((args or {}).get('path', ''))).name}"):
            result = _call(tool, args, timeout)
        if "No running editor" not in result[2]:
            break
        time.sleep(3)
    return result


def _call(tool, args, timeout):
    cmd = [str(CLI), "--call", tool]
    if args:
        cmd.append(json.dumps(args))
    r = subprocess.run(cmd, cwd=PROJECT, capture_output=True, text=True, encoding="utf-8", errors="replace", timeout=timeout)
    return r.returncode, r.stdout.strip(), r.stderr.strip()


def parse(items):
    if len(items) == 1 and items[0].lstrip().startswith("{"):
        return json.loads(items[0])
    out = {}
    for item in items:
        k, v = item.split("=", 1)
        try:
            out[k] = json.loads(v)
        except ValueError:
            out[k] = v
    return out


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    tool, rest = sys.argv[1], sys.argv[2:]
    if tool == "find":
        with ThreadPoolExecutor(4) as pool:
            for q, res in zip(rest, pool.map(lambda q: call("call_tool", {"name": "find_packages", "arguments": {"query": q}}), rest)):
                print(f"##### {q}\n{res[1]}\n{res[2]}")
        sys.exit(0)
    if tool == "cs":
        body = ROOT / ".build" / ("_" + Path(rest[-1]).name)  # several files are joined: shared library first
        body.parent.mkdir(exist_ok=True)
        body.write_text("\n".join(f"#line 1 \"{Path(f).name}\"\n" + Path(f).read_text("utf-8-sig") for f in rest), "utf-8")
        res = call("run_csharp", {"path": str(body)})
    else:
        res = call(tool, parse(rest))
    print(res[1])
    if res[2]:
        print(res[2], file=sys.stderr)
    sys.exit(res[0])
