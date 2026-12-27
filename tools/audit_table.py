import json
from sb import call, ROOT
code, out, err = call("run_csharp", {"path": str(ROOT / "tools" / "audit.cs")})
if code:
    raise SystemExit(err or out)
for r in json.loads(out):
    print(f"{r['Name']:22} obj {r['objects']:5} mesh {r['meshes']:4} lamps {r['lamps']:3} bad {r['badModels']} dev {r['greybox']} | {r['boundsMetres']}")