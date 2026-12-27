# Saves, restarts the s&box editor for this project, reopens the scene and audits it.
# The only proof that the map works for someone else. Do not run while agents are building.
$engine = if ($env:FACEPUNCH_ENGINE) { $env:FACEPUNCH_ENGINE } else { 'C:\Program Files (x86)\Steam\steamapps\common\sbox' }
$cli = "$engine\bin\managed\sbox-cli.exe"; $root = Split-Path $PSScriptRoot; $proj = "$root\ironvale_county\ironvale_county.sbproj"
Set-Location -LiteralPath $PSScriptRoot
python sb.py cs save.cs; if ($LASTEXITCODE) { 'SAVE FAILED: not restarting'; exit 1 }
$entry = (& $cli --list | Out-String | ConvertFrom-Json) | Where-Object { $_.project -eq $proj }
if ($entry) {
    $p = Get-Process -Id $entry.pid; $null = $p.CloseMainWindow()
    if (-not $p.WaitForExit(60000)) { 'Editor did not close'; exit 1 }
}
Start-Process "$engine\sbox-dev.exe" -ArgumentList '-project', "`"$proj`"" -WorkingDirectory $engine
for ($i = 0; $i -lt 60; $i++) { if (((& $cli --list) -join '') -match 'ironvale') { break }; Start-Sleep 2 }
python sb.py call_tool '{\"name\":\"open_scene\",\"arguments\":{\"path\":\"scenes/ironvale_county.scene\"}}' | Select-String ActivePath
python sb.py cs reload_check.cs
python audit_table.py
