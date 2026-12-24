param(
    [int]$Samples = 12,
    [int]$IntervalSec = 2,
    [string]$Label = "Snapshot"
)
$ErrorActionPreference = 'SilentlyContinue'
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class BattProbe {
    [StructLayout(LayoutKind.Sequential)]
    public struct SBS {
        [MarshalAs(UnmanagedType.U1)] public bool AcOnLine, BatteryPresent, Charging, Discharging;
        public byte s1, s2, s3, Tag;
        public uint MaxCap, RemCap;
        public int Rate;
        public uint EstTime, d1, d2;
    }
    [DllImport("powrprof.dll")] public static extern uint CallNtPowerInformation(int lvl, IntPtr i, int il, out SBS o, int ol);
    public static SBS Read() { SBS s; CallNtPowerInformation(5, IntPtr.Zero, 0, out s, Marshal.SizeOf(typeof(SBS))); return s; }
}
"@

$cat = New-Object System.Diagnostics.PerformanceCounterCategory("GPU Engine")
$decCounters = @{}
foreach ($inst in ($cat.GetInstanceNames() | Where-Object { $_ -match "engtype_VideoDecode|engtype_Video Codec" })) {
    $pc = New-Object System.Diagnostics.PerformanceCounter("GPU Engine", "Utilization Percentage", $inst, $true)
    [void]$pc.NextValue()
    $decCounters[$inst] = $pc
}
$cpuCounter = New-Object System.Diagnostics.PerformanceCounter("Processor Information", "% Processor Utility", "_Total", $true)
[void]$cpuCounter.NextValue()

$wList = @(); $decList = @(); $cpuList = @(); $acWarn = $false
Write-Output ("=== StreamLite Live Bench [$Label] ($Samples samples @ ${IntervalSec}s) ===")
for ($i = 1; $i -le $Samples; $i++) {
    Start-Sleep -Seconds $IntervalSec
    $sbs = [BattProbe]::Read()
    if ($sbs.AcOnLine) { $acWarn = $true }
    $w = [Math]::Abs($sbs.Rate) / 1000.0
    $wList += $w
    $dec = 0.0
    foreach ($pc in $decCounters.Values) { $dec += $pc.NextValue() }
    $decList += $dec
    $cpu = $cpuCounter.NextValue()
    $cpuList += $cpu
    Write-Output ("[{0,2}/{1}] Mode={2}  Batt={3:N2}W  CPU={4:N1}%  GpuVideoDecode={5:N1}%" -f $i, $Samples, $(if ($sbs.AcOnLine) { "AC" } else { "DC" }), $w, $cpu, $dec)
}
foreach ($pc in $decCounters.Values) { $pc.Dispose() }
$cpuCounter.Dispose()

$avgW = ($wList | Measure-Object -Average).Average
$avgCpu = ($cpuList | Measure-Object -Average).Average
$avgDec = ($decList | Measure-Object -Average).Average
$slRam = ((Get-Process StreamLite -ErrorAction SilentlyContinue | Measure-Object WorkingSet64 -Sum).Sum) / 1MB
$wvRam = ((Get-Process msedgewebview2 -ErrorAction SilentlyContinue | Measure-Object WorkingSet64 -Sum).Sum) / 1MB
$mpvRam = ((Get-Process mpv -ErrorAction SilentlyContinue | Measure-Object WorkingSet64 -Sum).Sum) / 1MB
$edgeRam = ((Get-CimInstance Win32_Process -Filter "Name='msedge.exe'" | Where-Object { $_.CommandLine -match "EdgeNetflixProfile" } | ForEach-Object { Get-Process -Id $_.ProcessId -ErrorAction SilentlyContinue } | Measure-Object WorkingSet64 -Sum).Sum) / 1MB

Write-Output ("SUMMARY [$Label]: AvgW={0:N2}W | AvgCPU={1:N1}% | AvgGpuVideoDecode={2:N1}% | RAM(MB): SL={3:N1}, WV2={4:N1}, EdgeApp={5:N1}, mpv={6:N1}" -f $avgW, $avgCpu, $avgDec, $slRam, $wvRam, $edgeRam, $mpvRam)
if ($acWarn) { Write-Output "NOTE: Charger was plugged in during sampling (Batt=AC). Unplug charger for true DC discharge watts." }
