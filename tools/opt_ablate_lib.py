"""Shared by the switching-off tests on the joined client."""
import statistics
import time

from perf_views_lib import camera, run  # noqa: F401
from sb import ROOT

PID = None


def start(pid):
    global PID
    PID = pid


def cs(text):
    p = ROOT / ".build" / "opt" / "_ablate.cs"
    p.write_text(text, "utf-8")
    return run(PID, "run_csharp", {"path": str(p)})


def measure(wait=3.5):
    """Median of three: graphics ms, frames a second, draw calls."""
    time.sleep(wait)
    rows = []
    for _ in range(3):
        p = run(PID, "perf_overview")
        if isinstance(p, dict):
            rows.append((p["Gpu"]["AvgMs"], p["Fps"], p["DrawCalls"]))
        time.sleep(1.1)
    return tuple(round(statistics.median(c), 1) for c in zip(*rows)) if rows else ("no answer",)
