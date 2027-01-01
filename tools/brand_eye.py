import json, math
R=json.load(open(r'..\.build\roads.json',encoding='utf-8-sig')); R={ {k.lower():v for k,v in r.items()}['id']:{k.lower():v for k,v in r.items()}['pts'] for r in R}
def eye(road,x,y,back,dirn):
    p=R[road]; i=min(range(len(p)),key=lambda i:math.hypot(p[i][0]-x,p[i][1]-y)); run=0
    while run<back and 0<i-dirn<len(p)-1: run+=math.hypot(p[i][0]-p[i-dirn][0],p[i][1]-p[i-dirn][1]); i-=dirn
    return p[i]
import sys
a=sys.argv[1:]; road,x,y,z,dirn=a[0],float(a[1]),float(a[2]),a[3],int(a[4]); out=[]
for d in a[5:]:
    e=eye(road,x,y,float(d),dirn); out.append(f"br_{a[0]}_{d}={e[0]:.1f},{e[1]:.1f},z{e[2]+1.35:.2f}>{x},{y},z{z}")
print(" ".join(out))
