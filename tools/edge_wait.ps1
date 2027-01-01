# waits until the files of the skybox are compiled, then shows them
$a='C:\Users\USER\Desktop\buildrp map\ironvale_county\Assets'; $fs='materials\ironvale_living\water_far.vmat','models\ironvale_living\sea_far.vmdl','scenes\ironvale_sky.scene'
for($i=0;$i -lt 30;$i++){ $late=$fs | ? { -not (Test-Path "$a\${_}_c") -or (Get-Item "$a\${_}_c").LastWriteTime -lt (Get-Item "$a\$_").LastWriteTime }; if(-not $late){break}; Start-Sleep 5 }; "still old: $late"; python sb.py cs edge_reload.cs | select -First 4
