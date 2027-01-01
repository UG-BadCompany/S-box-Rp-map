import re, glob
# bounds of each model per file, to catch words that leave their board
for f in sorted(glob.glob(r'..\.build\kit_brand\*.vmdl')):
    t = open(f, encoding='utf-8').read(); a = t.index('position_3d'); b = t.index('face_vertices_stream_data', a); v = [tuple(map(float, m)) for m in re.findall(r'\[ (-?[\d.]+), (-?[\d.]+), (-?[\d.]+) \]', t[a:b])]
    print(f.split('\\')[-1][:-5], *[f"{min(p[i] for p in v)/39.37:.2f}..{max(p[i] for p in v)/39.37:.2f}" for i in range(3)])
