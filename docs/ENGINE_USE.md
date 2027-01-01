# Who may use what (30 Dec, next map update and add-on)
One graphics card with 6 GB: the s&box EDITOR and the GAME (Sandbox or true_test.py) never run at the same time.
- File .build/engine_lock.txt says who has the engine: one line "<who> <editor|game> <time>". Missing = free.
- Before you start the editor or a game: if the file is missing, write your line and start. If it says "editor" and you need the editor too, share it (sb.py queues calls), add your line. If it is taken for the other kind, go on with file work and look again after some minutes; never close what somebody else uses.
- When finished: take your line out. The last one closes the engine and deletes the file. A lock older than 45 minutes without any new line in .build/queue_log.txt or sbox.log may be asked about with a message to the lead ("main").
- In the editor: only the MASTER scene, never save, never switch the scene, never play mode; the lead saves.
- Blender without a window: one at a time (look for a running blender process first), short runs.
- ORDER OF THE USER (30 Dec): the game and the editor are closed whenever nobody uses them. Close yours as soon as your test or script run is through, also when you go on with files for more than about five minutes and nobody else has a line in the lock file. Before you hand in a report: close it, take your line out.
- NEVER close the EDITOR with unsaved work in the master. Before the last one closes it: send the lead ("main") a message and wait; the lead checks, saves (save.cs), makes a backup and closes it. The game may be closed by whoever started it: it holds nothing to save.
