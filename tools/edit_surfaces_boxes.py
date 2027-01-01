"""One-time edit: the cloud containers shippingcontainer, 02 and 05 draw pure black (their textures come back empty). Use the engine's 03 red, 04 green, 06 teal."""
import shutil
from sb import ROOT

T = ROOT / "tools"; B = ROOT / "backups" / "20261229_surfaces"; P = "models/sbox/warehouse/shipping_container/shipping_container_0"


def edit(name, *pairs):
    f = T / name; raw = f.read_bytes(); s = raw.decode("utf-8-sig"); shutil.copyfile(f, B / name)
    for a, b in pairs:
        assert a in s, (name, a[:60]); s = s.replace(a, b)
    f.write_bytes((b"\xef\xbb\xbf" if raw.startswith(b"\xef\xbb\xbf") else b"") + s.encode("utf-8")); print(name, "ok")


edit("badlands.cs", ("telegraph_pole shippingcontainer shippingcontainer03 shippingcontainer04 shippingcontainer05 ", f"telegraph_pole {P}3.vmdl {P}4.vmdl {P}6.vmdl "),
     ('Item( "shippingcontainer04", V( -957,', f'Item( "{P}4.vmdl", V( -957,'), ('Item( "shippingcontainer", V( -949,', f'Item( "{P}3.vmdl", V( -949,'),
     ('Item( "shippingcontainer05", V( -956.4f,', f'Item( "{P}6.vmdl", V( -956.4f,'), ('Item( "shippingcontainer", V( -957.1f,', f'Item( "{P}3.vmdl", V( -957.1f,'))
edit("industrial.cs", ("vista_van shippingcontainer shippingcontainer02 shippingcontainer05 ", f"vista_van {P}3.vmdl "),
     ('{ CO3, "shippingcontainer02", "shippingcontainer05", CO4, "shippingcontainer", CO3, "shippingcontainer02" }', f'{{ CO3, "{P}3.vmdl", CO4, CO3, CO4, "{P}3.vmdl", CO4 }}'),
     ('Put( "shippingcontainer02", new( 455f', f'Put( "{P}3.vmdl", new( 455f'))
edit("waterfront.cs", ("for ( int i = 1; i <= 6; i++ ) await Models", "foreach ( int i in new[] { 3, 4, 6 } ) await Models"),
     ("shipping_container_0{1 + rnd.Next( 6 )}.vmdl", "shipping_container_0{new[] { 3, 4, 6, 3, 4, 6 }[rnd.Next( 6 )]}.vmdl"))   # same draw from the random numbers as before
edit("secrets.cs", (" shippingcontainer03 shippingcontainer05", ""))
