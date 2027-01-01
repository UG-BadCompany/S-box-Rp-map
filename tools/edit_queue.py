"""One-off record: fair editor queue in sb.py (29 Dec 2026)."""
from pathlib import Path

p = Path(__file__).resolve().parent / "sb.py"; t = p.read_text("utf-8")
a, b = t.index("class EditorLock:"), t.index("def call(tool")
t = t[:a] + '''class EditorLock:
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
                log.write(f"{time.strftime('%H:%M:%S')} waited {self.start - self.asked:.0f} ran {time.time() - self.start:.1f} {self.what}\\n")
        except OSError:
            pass
        self.f.close()


''' + t[b:]
t = t.replace("with EditorLock():", 'with EditorLock(f"{tool} {Path(str((args or {}).get(\'path\', \'\'))).name}"):')
p.write_text(t, "utf-8"); print("done")
