# Loudness per program right now (Windows' own meters): which process really makes sound.  powershell -File sound_who.ps1
Add-Type @"
using System; using System.Runtime.InteropServices; using System.Collections.Generic;
[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Enumr {}
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")] interface IEnumr { int a(int f,int m,out IntPtr p); int GetDefaultAudioEndpoint(int f,int r,out IDev d); }
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("D666063F-1587-4E43-81F1-B948E807363F")] interface IDev { int Activate(ref Guid i,int c,IntPtr p,[MarshalAs(UnmanagedType.IUnknown)] out object o); }
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F")] interface IMgr { int a(IntPtr g,int f,out IntPtr c); int b(IntPtr g,int f,out IntPtr v); int GetSessionEnumerator(out IList e); }
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8")] interface IList { int GetCount(out int n); int GetSession(int i,[MarshalAs(UnmanagedType.IUnknown)] out object s); }
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d")] interface ICtl { int a1(out int s); int a2(out IntPtr s); int a3(IntPtr s,IntPtr g); int a4(out IntPtr s); int a5(IntPtr s,IntPtr g); int a6(out Guid g); int a7(IntPtr a,IntPtr b); int a8(IntPtr a); int a9(IntPtr a); int b1(out IntPtr s); int b2(out IntPtr s); int GetProcessId(out uint p); }
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064")] interface IMeter { int GetPeakValue(out float p); }
public static class Snd { public static string[] Now() { var r=new List<string>(); IDev d; ((IEnumr)new Enumr()).GetDefaultAudioEndpoint(0,1,out d); var g=typeof(IMgr).GUID; object o; d.Activate(ref g,23,IntPtr.Zero,out o); IList l; ((IMgr)o).GetSessionEnumerator(out l); int n; l.GetCount(out n); for(int i=0;i<n;i++){ object s; l.GetSession(i,out s); uint p; ((ICtl)s).GetProcessId(out p); float v; ((IMeter)s).GetPeakValue(out v); r.Add(p+" "+v.ToString("0.0000")); } return r.ToArray(); } }
"@
$max=@{}; 1..12 | %{ [Snd]::Now() | %{ $a=$_ -split ' '; $v=[double]$a[1]; if(-not $max.ContainsKey($a[0]) -or $max[$a[0]] -lt $v){$max[$a[0]]=$v} }; Start-Sleep -Milliseconds 60 }
$max.GetEnumerator() | ?{$_.Value -gt 0} | %{ "$((Get-Process -Id $_.Key -ea 0).Name) $($_.Key) peak $($_.Value)" }
