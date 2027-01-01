src = open("join_test.py", encoding="utf-8").read().split("print(\"host \"")[0]; exec(src)
D = 'var ds = s.GetAllComponents<Sandbox.Mapping.Door>().OrderBy( d => d.Id ).ToArray(); '
SUM = D + 'var h = new HashCode(); return $"{ds.Length} doors, " + string.Join( ", ", ds.GroupBy( d => d.State.ToString() ).OrderBy( g => g.Key ).Select( g => $"{g.Key} {g.Count()}" ) );'
i = 0
D = D  # list from above
POS = D + 'return string.Join( "|", ds.Select( d => $"{d.WorldRotation.x:0.00},{d.WorldRotation.y:0.00},{d.WorldRotation.z:0.00},{d.WorldRotation.w:0.00},{d.WorldPosition.x:0},{d.WorldPosition.y:0},{d.WorldPosition.z:0}" ) );'
def poses(pid): return cs(pid, POS).strip('"').split("|")
def far(a, b):
    p, q = [float(x) for x in a.split(",")], [float(x) for x in b.split(",")]; turn = 1 - abs(sum(x * y for x, y in zip(p[:4], q[:4]))); return turn > .02 or max(abs(x - y) for x, y in zip(p[4:], q[4:])) > 3
h0 = poses(HOST)
for i in range(0, 1400, 280): cs(HOST, D + f'foreach ( var d in ds.Skip( {i} ).Take( 280 ) ) d.Open( null ); return 1;'); time.sleep(.5)
time.sleep(5); print("host ", cs(HOST, SUM)); print("guest", cs(GUEST, SUM)); h1, g1 = poses(HOST), poses(GUEST)
still = [k for k in range(len(h0)) if not far(h0[k], h1[k])]; off = [k for k in range(len(h1)) if far(h1[k], g1[k])]
print("doors", len(h0), "| did not move on the host", len(still), "| guest sees another position", len(off))
if still or off: print(cs(HOST, D + 'return string.Join( "; ", new[] { ' + ",".join(map(str, (still + off)[:12])) + ' }.Select( k => $"{ds[k].GameObject.Root.Name}/{ds[k].GameObject.Name} {ds[k].WorldPosition / U} {ds[k].State}" ) );'))
for i in range(0, 1400, 280): cs(HOST, D + f'foreach ( var d in ds.Skip( {i} ).Take( 280 ) ) d.Close(); return 1;'); time.sleep(.5)
time.sleep(5); h2, g2 = poses(HOST), poses(GUEST); print("closed again: host off", sum(far(a, b) for a, b in zip(h0, h2)), "| guest off", sum(far(a, b) for a, b in zip(h0, g2)))
