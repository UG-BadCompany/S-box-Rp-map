# Aether Networks on the map

Name: **Aether Networks**. Website: **playonaether.com**. Spelling is fixed. Neutral lines only ("Welcome to Ironvale County"): no prices, player numbers, dates or promises.

## The logo lives in one place
`tools/brand/aether_shape.py` holds the emblem as plain shapes and its colours. Nothing else draws it. It was redrawn by hand from the user's small picture (29 December 2026).

| Colour | Value | Used for |
|---|---|---|
| Orange | #E77D3C, lit edge #EF904F | orbit ring, three arcs, NETWORKS |
| White | #EDE9E8 | left leg, arcs, AETHER, website |
| Grey | #B9B7B7 | right leg |
| Night to brown | #0B0B0D to #170E04 | backgrounds |
| Slate | #2C2D32 | right leg on light signs |

Picture files: `tools/brand/aether_emblem.svg`, `aether_logo_side.svg`, `aether_logo_stacked.svg`, `docs/shots/aether_logo.png` (1024 px), `docs/shots/aether_logo_side.png`.

## Change the logo
Work in `tools/`, with the editor open on the master scene.

- **Another shape or colour:** edit `brand/aether_shape.py`, then `python blender_run.py brand/make_logo.py` (new picture files).
- **A finished picture instead of the drawn emblem:** save it as `tools/brand/logo.png`, square or nearly so, transparent background, 1024 px. It then replaces the emblem on every sign; the words stay letters. Delete the file to go back. It adds one texture for the picture and one for its transparency. Tested on 29 December 2026 with a stand-in picture as far as building and the crash test; not yet seen on a sign in the editor.

Then, for both:

1. `python blender_run.py kit_brand.py` builds the models into `.build/kit_brand`.
2. `python kit_brand_install.py` tests every model outside the editor and copies only the sound ones into Assets. Never copy them by hand: a bad model can close the editor.
3. `python sb.py cs brand_compile.cs`, again until `stillOld` is 0.
4. `python sb.py cs lib.cs brand.cs` places the signs again.
5. Save (`python sb.py cs save.cs`) and bake as usual.

## Words
All lettering is cut from the outlines of the engine's Poppins font as geometry inside the models, raised on the large boards. No word is a texture, so nothing melts at low texture detail, and the bake has nothing to convert. Another wording means a change in `kit_brand.py`.

## Textures
Three of 1024 px, soft backgrounds only: `kit_aether_wide.png` (dark, light, ember in three strips), `kit_aether_wide_worn.png` (the same after years outside), `kit_aether_tall.png` (six upright fields).

## Places
One line per sign in `tools/brand.cs`, scene root `Aether`. Shelters, lamp posts, containers and walls are looked up in the scene; a sign whose place is missing or not free is left out and named in the answer. After a rebuild of downtown streets, the casino, the arcade, the works or the port run `brand.cs` again.

Checks: `brand_scan.cs` (finds free billboard places along a road), `brand_check.cs` (ground under every post, distance to the road, overlaps, signs in view from every street point), `brand_bounds.py` (words that leave their board).

## Models
`billboard_twin`, `billboard_twin_lit`, `billboard_mono`, `billboard_mono_lit`, `billboard_steel`, `billboard_timber`, `billboard_roof` carry the boards `board_aether_left`, `_url`, `_line` (12 x 4 m), `_roof_left`, `_roof_line` (9 x 3 m), `_small_left`, `_small_url` (6 x 3 m). Boards come in dark, light, ember, each also `_worn`, and `dark_city`, `ember_city` with softly glowing orange. Others: `sign_welcome_stone`, `sign_welcome_timber`, `sign_welcome_steel`, `poster_shelter`, `poster_shelter_wide`, `banner_lamp`, `poster_notice`, `poster_column`, `panel_container`, `lightbox_wide`, `lightbox_tall`, `totem_light`, `plate_plinth`, `plate_wall`. Sizes and mounting heights are in the docstrings of `kit_brand.py`.
