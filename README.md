# Ironvale County

A realistic roleplay and building map for s&box: a downtown, suburbs, a harbour, a beach, industry, farms, mountains, a lake and an underground.

Play it: https://steamcommunity.com/sharedfiles/filedetails/?id=3865743157

> **Spoilers.** This is the complete map. The scenes, the scripts in `tools/` and `docs/SECRETS_SPOILERS.md` show its secret places and how they open.

## Open the project

1. Install Git LFS before you clone (GitHub Desktop already has it). Without it the scenes are only small text files. A full download uses about 0.8 GB of the monthly LFS allowance.
2. Open `ironvale_county/ironvale_county.sbproj` in the s&box editor. The first start takes long, because the editor compiles about 22,000 models.
3. Facepunch's own models and materials are not in this repository. s&box loads them by itself into `.sbox/cloud`. If something is missing, run `python install.py` in `tools/` with the editor open.
4. Open `scenes/ironvale_county.scene`. This is the master, the only scene to edit.

`scenes/ironvale_play.scene` is made from the master. Play, host and publish this one, but never edit it.

## Rebuild the map

The scripts in `tools/` build the map inside the open editor. Run them from that folder: `python sb.py cs lib.cs <script>.cs` (`world.cs` runs without `lib.cs`). Running a script again replaces everything it built before. So change the script, not the objects.

1. `world.cs` (terrain)
2. `roads.cs`
3. the areas, for example `downtown.cs`, `harbour.cs`, `suburbs.cs`, and `nature.cs`
4. `python sb.py cs save.cs`, then check size and time of the scene file
5. `python bake.py` makes the play scene, then the steps under "After every bake" in `docs/BUILD_GUIDE.md`

Read `docs/BUILD_GUIDE.md` first: it has the exact order and the checks. Some steps need Blender. Seven small helper scripts contain the path `C:\Users\USER\`; put your own user name there.

## Folders

| Folder | Content |
|---|---|
| `ironvale_county/` | the s&box project |
| `tools/` | scripts that build, check and bake the map |
| `docs/` | guides, layout, lists of models and places |

Test pictures, backups, the daily work log (`docs/STATUS.md`) and compiled files are not included.
