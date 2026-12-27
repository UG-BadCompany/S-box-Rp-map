# Ironvale County (s&box BuildRP map)

An original, realistic, EvoCity-inspired roleplay map. The full brief is `prompted.txt`; how to build is in `docs/BUILD_GUIDE.md` (read it before touching anything); layout is in `docs/WORLD_LAYOUT.md`; state and next steps are in `docs/STATUS.md`.

- Project: `ironvale_county/` (addon, from the `sandbox.map` template). Main scene: `scenes/ironvale_county.scene`. `scenes/kit_gallery.scene` is only for reviewing models.
- The map is generated into the scene by the C# scripts in `tools/`, run inside the open editor with `python sb.py cs [lib.cs] <script>.cs` from `tools/`. Change the script, not the generated objects: re-running a script replaces everything under its root.
- Order: `world.cs` (terrain, writes `.build/`), then `roads.cs`, then the districts and `nature.cs`. Hand-made additions belong under a separate root object so that rebuilds keep them.
- Assets: engine content and the `facepunch.` cloud org only. No community packages (many contain ripped game content), no `*_dev` greybox models.
- Judge work from real in-engine renders (`tools/shoot.py`). Never report a performance or multiplayer figure that was not measured.
- **Two scenes.** `ironvale_county.scene` is the editable master. `ironvale_play.scene` is generated from it by `python bake.py` and is the only one to play, host or publish: raw editable meshes make the join snapshot about 400 MB, over the engine's 256 MB limit, and joining players then get an empty map. Never edit the play scene; change the master and bake again (minutes the first time, about 1 to 4 after that).
- Play mode runs the compiled file on disk, so save before testing. Test joining with a real second client (`-joinlocal ... -mcp`, see `client.py`, `perf_views.py`), not only as host.
- Live `TextRenderer`s are slow (1,293 cost 7 ms a frame), so the bake prints them onto texture sheets. Engine text faces -X.
- Saving: run `python sb.py cs save.cs`. Do not rely on the `save_scene` tool: script edits do not mark the scene as changed, so it skips the write and still reports "Saved". Check the file's size and time on disk. The data is in `ironvale_county.scene` plus `ironvale_county.scene_d`; back up both.
- No git on this machine yet, so there is no history to fall back on: copy a file before a risky rewrite.
- An earlier, separate attempt lives in `Desktop\GEO WORLD Minecraft\build rp map for S&Box`. Leave it alone.
