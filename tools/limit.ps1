# Keep this project's Unity runs light: puts every Unity.exe started for this project (and all its child
# processes) in one Windows job object with a memory cap, below-normal priority and cores 8-15.
# New children inherit the job.   pwsh tools/limit.ps1 [-MemGB 12] [-Wait]   (-Wait: keep polling until a Unity appears)
param([int]$MemGB = 12, [switch]$Wait)
Add-Type -TypeDefinition @"
using System; using System.Runtime.InteropServices;
public static class JobCap {
  [StructLayout(LayoutKind.Sequential)] struct BASIC { public long a, b; public uint LimitFlags; public UIntPtr MinWs, MaxWs; public uint ActiveProcessLimit; public UIntPtr Affinity; public uint PriorityClass, SchedulingClass; }
  [StructLayout(LayoutKind.Sequential)] struct IO { public ulong a, b, c, d, e, f; }
  [StructLayout(LayoutKind.Sequential)] struct EXT { public BASIC Basic; public IO Io; public UIntPtr ProcessMemoryLimit, JobMemoryLimit, PeakProcessMemoryUsed, PeakJobMemoryUsed; }
  [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] static extern IntPtr CreateJobObject(IntPtr a, string name);
  [DllImport("kernel32.dll")] static extern bool SetInformationJobObject(IntPtr job, int cls, ref EXT info, int len);
  [DllImport("kernel32.dll")] public static extern bool AssignProcessToJobObject(IntPtr job, IntPtr proc);
  public static IntPtr Make(string name, ulong bytes) {
    IntPtr j = CreateJobObject(IntPtr.Zero, name);
    EXT e = new EXT(); e.Basic.LimitFlags = 0x200; e.JobMemoryLimit = new UIntPtr(bytes);  // JOB_OBJECT_LIMIT_JOB_MEMORY
    SetInformationJobObject(j, 9, ref e, Marshal.SizeOf(typeof(EXT)));
    return j;
  }
}
"@
function Get-Tree($rootId) {
  $all = Get-CimInstance Win32_Process
  $ids = [System.Collections.Generic.List[int]]::new(); $ids.Add($rootId)
  for ($i = 0; $i -lt $ids.Count; $i++) { foreach ($p in $all) { if ($p.ParentProcessId -eq $ids[$i] -and -not $ids.Contains([int]$p.ProcessId)) { $ids.Add([int]$p.ProcessId) } } }
  $ids
}
do {
  $roots = Get-CimInstance Win32_Process -Filter "Name='Unity.exe'" | Where-Object { $_.CommandLine -match 'MegaBonk-WebPort' }
  if ($roots -or -not $Wait) { break }; Start-Sleep 2
} while ($true)
foreach ($r in $roots) {
  $job = [JobCap]::Make("MegabonkPort_$($r.ProcessId)", [uint64]$MemGB * 1GB)
  foreach ($id in Get-Tree $r.ProcessId) {
    try {
      $p = Get-Process -Id $id -ErrorAction Stop
      $p.PriorityClass = 'BelowNormal'; $p.ProcessorAffinity = [IntPtr]0xFF00
      [void][JobCap]::AssignProcessToJobObject($job, $p.Handle)
      "limited $($p.Name) $id"
    } catch { }
  }
}
