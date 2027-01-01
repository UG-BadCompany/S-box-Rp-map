"""One-time edit of the surface agent: python edit_surfaces_6.py   the grit rims lie 3.5 cm instead of 2 cm over the ground, because they came within 2 to 4 mm of the plates in about 95 places. Then run secrets.cs and badlands.cs."""
from edit_surfaces_1 import edit

edit("secrets.cs", ("return MathF.Max( Z( x, y ), top - origin.z ) + .02f; }", "return MathF.Max( Z( x, y ), top - origin.z ) + .035f; }"))
edit("badlands.cs", ("Ground( W( V( px, py, 0 ) ).x, W( V( px, py, 0 ) ).y ) - 59.5f ) + .02f", "Ground( W( V( px, py, 0 ) ).x, W( V( px, py, 0 ) ).y ) - 59.5f ) + .035f"))
