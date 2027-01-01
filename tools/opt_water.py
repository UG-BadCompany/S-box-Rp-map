"""Test client only: which setting of the water costs what?  python opt_water.py <client pid> <x,y,z/pitch,yaw,roll>"""
import sys
import time

import opt_ablate_lib as lib

pid, view = sys.argv[1:]
lib.start(pid)
print("camera", lib.camera(pid, view), flush=True)
time.sleep(4)
W = "foreach ( var w in Game.ActiveScene.GetAllComponents<WaterBody>() ) "
print("reflection kinds:", lib.cs('return typeof( WaterBody ).GetProperty( "Reflections" ).PropertyType.GetEnumNames();'), flush=True)
print("as it is", lib.measure(), flush=True)
for name, off, on in (
    ("no reflections", '{ var p = w.GetType().GetProperty( "Reflections" ); p.SetValue( w, Enum.GetValues( p.PropertyType ).GetValue( 0 ) ); }', '{ var p = w.GetType().GetProperty( "Reflections" ); p.SetValue( w, Enum.Parse( p.PropertyType, "ScreenSpace" ) ); }'),
    ("effects off", "w.Effects = false;", "w.Effects = true;"),
    ("underwater off", "w.Underwater = false;", "w.Underwater = true;"),
    ("waves off", "w.Waves = false;", 'w.Waves = w.GameObject.Name != "Cavern pool";'),
    ("lake and pool off", 'if ( !w.Ocean ) w.Enabled = false;', "w.Enabled = true;"),
    ("sea off", "if ( w.Ocean ) w.Enabled = false;", "w.Enabled = true;"),
):
    lib.cs(W + off + ' return "ok";')
    print(name, lib.measure(), flush=True)
    lib.cs(W + on + ' return "ok";')
print("as it was", lib.measure(), flush=True)
