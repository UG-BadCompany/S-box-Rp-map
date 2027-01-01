param([string]$key = 'E', [int]$ms = 120, [int]$processId = 0)
# A real key press for OUR test game only: brings its window to the front, sends the key as a scan code, as a keyboard does.
if ($processId -eq 0) { $processId = [int](Get-Content "$PSScriptRoot\..\.build\client.pid").Trim() }
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class K {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h); [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow(); [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint p); [DllImport("user32.dll")] public static extern uint MapVirtualKey(uint c, uint t); [DllImport("user32.dll")] public static extern void keybd_event(byte v, byte s, uint f, UIntPtr e);
}
'@
$w = (Get-Process -Id $processId).MainWindowHandle
[K]::keybd_event(0x12, 0, 0, [UIntPtr]::Zero); [void][K]::SetForegroundWindow($w); [K]::keybd_event(0x12, 0, 2, [UIntPtr]::Zero); Start-Sleep -Milliseconds 350
$p = 0; [void][K]::GetWindowThreadProcessId([K]::GetForegroundWindow(), [ref]$p)
if ($p -ne $processId) { "the game window is not in front (process $p): no key sent"; exit 1 }
$v = [byte][char]$key; $s = [byte][K]::MapVirtualKey($v, 0)
[K]::keybd_event($v, $s, 8, [UIntPtr]::Zero); Start-Sleep -Milliseconds $ms; [K]::keybd_event($v, $s, 10, [UIntPtr]::Zero); "key $key sent to the game"
