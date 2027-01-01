# Writes tools/ground_paths.json: centre lines of the gravel and dirt ways that area scripts lay on the terrain, so that world.cs can paint the ground under them.
import json,re,pathlib
T=pathlib.Path(r"C:\Users\USER\Desktop\buildrp map\tools"); out=[]
num=lambda s:float(eval(s.replace('f','')))
def pts(s): return [[round(num(a),2),round(num(b),2)] for a,b in re.findall(r"(?:new|V2)\(\s*([-\d.f+ ]+?)\s*,\s*([-\d.f+ ]+?)\s*\)",s)]
for f in ("lake.cs","highlands.cs"):
    src=(T/f).read_text("utf-8-sig"); src=re.sub(r"(?m)^\s*//.*$","",src)
    named={n:p for n,p in re.findall(r"var (\w+Trail) = new Vector2\[\] \{(.*?)\};",src)}
    for m,arr,name,w in re.findall(r"(?<!void )Trail\( (GRAVEL|DIRT), (?:new Vector2\[\] \{(.*?)\}|(\w+)), ([\d.]+)f",src):
        out.append(dict(src=f,m="gravel" if m=="GRAVEL" else "dirt",half=float(w)/2,fade=1.5,pts=pts(arr or named[name])))
    if f=="highlands.cs":
        up=pts(re.search(r"var up = new Vector2\[\] \{(.*?)\};",src).group(1)); dn=pts(re.search(r"var dn = new Vector2\[\] \{(.*?)\};",src).group(1))
        import math
        def res(p):
            L=[0]
            for a,b in zip(p,p[1:]): L.append(L[-1]+math.dist(a,b))
            r=[]
            for i in range(25):
                s=L[-1]*i/24; k=max(j for j in range(len(L)-1) if L[j]<=s+1e-6); t=(s-L[k])/(L[k+1]-L[k]); r.append([p[k][q]+(p[k+1][q]-p[k][q])*t for q in (0,1)])
            return r
        a,b=res(up),res(dn)
        for i in range(24):
            h=min(math.dist(a[i],b[i]),math.dist(a[i+1],b[i+1]))/2
            out.append(dict(src=f+" forecourt",m="gravel",half=round(h,2),fade=1.5,pts=[[round((a[j][q]+b[j][q])/2,2) for q in (0,1)] for j in (i,i+1)]))
for f in ("rural.cs","village.cs"):
    src=(T/f).read_text("utf-8-sig")
    for h,ruts,p in re.findall(r"(?<!void )Way\( ([\d.]+)f?, [\d.]+f?, (true|false), \w+, \w+, (.*?\)) \);",src):
        out.append(dict(src=f,m="earth",half=float(h),fade=2.0 if float(h)<2 else 3.2,pts=pts(p)))
(T/"ground_paths.json").write_text("[\n"+",\n".join(json.dumps(o) for o in out)+"\n]\n","utf-8")
for o in out:
    if "forecourt" not in o["src"]: print(o["src"],o["m"],o["half"],len(o["pts"]),o["pts"][0],o["pts"][-1])
print(len(out))
