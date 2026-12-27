"""Catalogue first-party (Facepunch) cloud assets into docs/facepunch_catalog.json.

Only the facepunch org is searched: community uploads often contain ripped game content.
"""
import json, sys
from concurrent.futures import ThreadPoolExecutor
from sb import ROOT, call

TOPICS = {
    "model": "building house wall roof window door garage shed barn tree pine oak birch bush grass fern rock cliff boulder log stump "
             "fence railing guardrail street lamp light pole traffic sign hydrant bench bin car truck van trailer crane container "
             "pipe duct aircon vent generator transformer electrical tank silo pallet crate shelf desk chair sofa bed kitchen fridge "
             "sink counter table road pavement kerb manhole drain bridge beam girder column stairs ladder scaffold machine conveyor "
             "forklift excavator boat dock flower ivy hedge".split(),
    "material": "asphalt road concrete brick grass dirt gravel sand rock roof wood metal glass water plaster tile pavement decal".split(),
    "sound": "ambient wind birds city water machine hum".split(),
}


def query(job):
    kind, word = job
    code, out, err = call("call_tool", {"name": "find_packages", "arguments": {"query": f"org:facepunch type:{kind} {word}"}})
    try:
        return kind, json.loads(out).get("Packages", []), None
    except ValueError:
        return kind, [], f"{kind} {word}: {(err or out)[:120]}"


if __name__ == "__main__":
    jobs = [(k, w) for k, words in TOPICS.items() for w in words]
    found, errors = {}, []
    with ThreadPoolExecutor(4) as pool:
        for kind, packages, error in pool.map(query, jobs):
            if error:
                errors.append(error)
            for p in packages:
                if p["Ident"].startswith("facepunch."):
                    found[p["Ident"]] = {"type": p["Type"], "title": p["Title"], "tags": p.get("Tags", [])}
    path = ROOT / "docs" / "facepunch_catalog.json"
    path.parent.mkdir(exist_ok=True)
    path.write_text(json.dumps(found, indent=1, sort_keys=True), encoding="utf-8")
    for kind in sorted({v["type"] for v in found.values()}):
        names = sorted(k.split(".", 1)[1] for k, v in found.items() if v["type"] == kind)
        print(f"== {kind} ({len(names)})\n" + ", ".join(names))
    print("errors:", len(errors), errors[:5], file=sys.stderr)
