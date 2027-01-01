import re, glob
for f in sorted(glob.glob(r'..\.build\kit_brand\*.vmdl')):
    r = []
    for m in open(f, encoding='utf-8').read().split('RenderPrimitiveMesh')[1:]:
        g = re.findall(r'group_index = (\d+)', m); r.append((len(g), max(g.count(x) for x in set(g))))
    print(f.split('\\')[-1], r)
