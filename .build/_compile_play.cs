#line 1 "compile_play.cs"
// Forces a fresh compile of the copied play scene, so that opening it cannot show an older version.
var a = Editor.AssetSystem.FindByPath( "scenes/ironvale_play.scene" ); if ( a is null ) return "not registered yet";
var ok = a.Compile( true ); return ok && a.IsCompiledAndUpToDate ? "compiled" : "busy";
