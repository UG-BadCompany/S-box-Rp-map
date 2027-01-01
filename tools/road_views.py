import sys,subprocess,math,array,pathlib
U=39.37008; R=r"C:\Users\USER\Desktop\buildrp map"
h=array.array("f"); h.frombytes(pathlib.Path(R+r"\.build\height.f32").read_bytes())
g=lambda x,y:h[int((y+1280)/1.25)*2048+int((x+1280)/1.25)]
# name: joint x,y ; eye x,y (looks at the joint)
J=dict(fern=(-760,560,-783,560.5),harbour=(170,-820,173,-846),foundry=(440,-150,437,-125),mesa=(-880,-700,-895,-724),farm=(80,800,82.5,782),lodge=(850,625,836,628),row=(-60,-850,-63,-872),strandwest=(-187,-848,-190,-866),strandeast=(56,-841,57,-863),village=(0,796,0,820),dock=(245,-830,280,-843),crest=(940,-850,940,-826),surf=(175,-888,198,-888),works=(446,-236,420,-235),workseast=(446,-236,470,-235),ramp=(814,-301,790,-296.5),cove=(800,-846,801,-868),marina=(121,-832,121,-852),townnorth=(-331,-5,-331,-32),towneast=(-125,-180,-150,-180),townwest=(-524,-248,-500,-240),townsouth=(-330,-390,-330,-365),bowl=(-520,660,-528,676),ridge=(577,-164,588,-152),ridgepass=(251,861,246,874),shore=(684,638,693,650),forest=(-4,-842,4,-852),mine=(-800,-727,-803,-743),loop=(-885,-700,-900,-694),covetrail=(-290,-836,-297,-850),benchtrail=(800,-297,795,-282),camp=(-190,-876,-203,-880))
out=[]
for n in sys.argv[1:]:
    x,y,ex,ey=J[n]
    out.append(f"rj_{n}_top={x*U:.0f},{y*U:.0f},{(g(x,y)+45)*U:.0f}/89,90,0")
    yaw=math.degrees(math.atan2(y-ey,x-ex)); out.append(f"rj_{n}_eye={ex*U:.0f},{ey*U:.0f},{(g(ex,ey)+1.75)*U:.0f}/4,{yaw:.0f},0")
sys.exit(subprocess.run([sys.executable,R+r"\tools\shoot.py"]+out,cwd=R+r"\tools").returncode)

