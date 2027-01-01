"""Feeds letter models to the standalone resource compiler, never to the editor: a model that kills it (access violation) would kill the editor too.
A healthy model ends with code 1 there ("missing vmat"), which is fine.   python test_letters.py folder [name ...]   or import crashes()"""
import subprocess, sys, tempfile, shutil
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

E = Path(r"C:\Program Files (x86)\Steam\steamapps\common\sbox"); R = Path(__file__).resolve().parents[1]; W = R / ".build" / "rc_test" / "Assets" / "models"; W.mkdir(parents=True, exist_ok=True)


def crashes(text, tag):
    p = W / f"probe_{tag}.vmdl"; p.write_text(text, "utf-8")
    try: code = subprocess.run([str(E / "bin" / "win64" / "resourcecompiler.exe"), "-game", str(E), "-f", "-i", str(p)], capture_output=True, timeout=60, cwd=W).returncode
    except subprocess.TimeoutExpired: code = -1
    p.unlink(missing_ok=True); return code not in (0, 1)


def sweep(files, workers=6):
    with ThreadPoolExecutor(workers) as pool: return [f for f, bad in zip(files, pool.map(lambda f: crashes(f.read_text("utf-8"), f.stem), files)) if bad]


if __name__ == "__main__":
    d = Path(sys.argv[1]); files = [d / n for n in sys.argv[2:]] or sorted(d.glob("*.vmdl")); bad = sweep(files)
    print("tested", len(files), "crash", len(bad)); print("\n".join(f"{f.name} {f.stat().st_size // 1024} KB" for f in bad)); (R / ".build" / "letters" / "bad.txt").write_text("\n".join(f.name for f in bad), "utf-8")
