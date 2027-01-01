"""Runs far_read.cs: read(kind, files) -> list of dicts. kind m models, v materials, t textures. Compiler: the one inside Windows; runtime: the installed .NET."""
import json, subprocess, sys
from pathlib import Path
R = Path(__file__).resolve().parents[1]; O = R / ".build" / "opt"; EXE = O / "opt_read.exe"; SRC = R / "tools" / "far_read.cs"


def build():
    O.mkdir(parents=True, exist_ok=True)
    if EXE.exists() and EXE.stat().st_mtime > SRC.stat().st_mtime: return
    r = subprocess.run([r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe", "/nologo", "/optimize", f"/out:{EXE}", str(SRC)], capture_output=True, text=True)
    if r.returncode: raise SystemExit(r.stdout)
    (O / "opt_read.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net11.0", "framework": {"name": "Microsoft.NETCore.App", "version": "11.0.0"}}}))


def read(kind, files, tag="x"):
    build(); L, T = O / f"_{tag}.txt", O / f"_{tag}.jsonl"; L.write_text("\n".join(f"{kind}\t{f}" for f in files), "utf-8")
    r = subprocess.run(["dotnet", str(EXE), str(L), str(T)], capture_output=True, text=True)
    if r.returncode: raise SystemExit(r.stderr[-1500:] + r.stdout[-300:])
    out = [json.loads(l) for l in T.read_text("utf-8").splitlines()]; L.unlink(); T.unlink(); return out


if __name__ == "__main__":
    if sys.argv[1] in "ic": print("\n".join(read(sys.argv[1], ["-\t" + a for a in sys.argv[2:]], "cli"))); sys.exit()   # "Borealis.dll Borealis.RenderMesh LodForScreenSize"
    for d in read(sys.argv[1], [str(Path(p).resolve()) for p in sys.argv[2:]], "cli"): print(json.dumps(d)[:2500])
