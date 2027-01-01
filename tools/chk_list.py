import json
B="../.build/"
for f in ("cave_paths","mine_paths"):
    d=json.load(open(B+f+".json",encoding="utf-8-sig")); print("##",f,len(d))
    for v in d:
        k=[x for x in v if x in("pts","p")][0]; p=v[k]; print(v.get("name",v.get("id")),{a:b for a,b in v.items() if not isinstance(b,(list,dict))},len(p),[round(a,1) for a in p[0]],[round(a,1) for a in p[-1]],[a for a in v if isinstance(v[a],list) and a!=k])
r=json.load(open(B+"roads.json",encoding="utf-8-sig"))
for q in r:
    q={k.lower():v for k,v in q.items()}; p=q["pts"]; print(q["id"],len(p),[round(a) for a in p[0]],[round(a) for a in p[-1]],{k:v for k,v in q.items() if k not in("id","pts") and not isinstance(v,(list,dict))})
for f in ("holes_caves","holes_mine"): print(f,json.load(open(f+".json",encoding="utf-8-sig")))
