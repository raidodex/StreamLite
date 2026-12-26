<#
.SYNOPSIS
Controlled process-tree resource comparison logger for StreamLite vs Microsoft Edge.

.DESCRIPTION
Samples all active StreamLite + msedgewebview2 OR docked msedge process trees across an
equivalent timed playback window (same video URL, resolution, brightness, refresh rate,
and unplugged power mode). Records total WorkingSet64, PrivateMemorySize64, HandleCount,
CPU seconds, and Windows battery discharge rate (if on battery). Does not simulate results.
#>
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet('StreamLite-WV2', 'StreamLite-EdgeDock', 'StreamLite-mpv', 'Microsoft-Edge')]
    [string]$TargetMode,
    [int]$DurationSeconds = 60,
    [int]$IntervalSeconds = 5,
    [string]$TitleNote = "Specify title, resolution & panel Hz",
    [string]$OutDir = ""
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
if ([string]::IsNullOrWhiteSpace($OutDir)) { $OutDir = Join-Path $root 'dist\benchmarks' }
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$os = Get-CimInstance Win32_OperatingSystem
$cs = Get-CimInstance Win32_ComputerSystem
$cpu = (Get-CimInstance Win32_Processor | Select-Object -First 1).Name

function Sample-Target {
    $names = switch ($TargetMode) {
        'StreamLite-WV2'      { @('StreamLite', 'msedgewebview2') }
        'StreamLite-EdgeDock' { @('StreamLite', 'msedge') }
        'StreamLite-mpv'      { @('StreamLite', 'msedgewebview2', 'mpv') }
        'Microsoft-Edge'      { @('msedge') }
    }
    $procs = Get-Process -Name $names -ErrorAction SilentlyContinue
    $ws = ($procs | Measure-Object -Property WorkingSet64 -Sum).Sum
    $priv = ($procs | Measure-Object -Property PrivateMemorySize64 -Sum).Sum
    $cpuSum = ($procs | Measure-Object -Property CPU -Sum).Sum
    $handles = ($procs | Measure-Object -Property HandleCount -Sum).Sum
    $pwr = Get-CimInstance -Namespace root\wmi -ClassName BatteryStatus -ErrorAction SilentlyContinue | Select-Object -First 1
    $rateW = if ($pwr -and $pwr.DischargeRate -gt 0) { [math]::Round($pwr.DischargeRate / 1000.0, 2) } else { $null }
    [pscustomobject]@{
        Time = (Get-Date -Format 'HH:mm:ss')
        Procs = @($procs).Count
        WS_MB = [math]::Round(([double]$ws) / 1MB, 1)
        Priv_MB = [math]::Round(([double]$priv) / 1MB, 1)
        Handles = $handles
        Cpu_s = [math]::Round([double]$cpuSum, 2)
        BattDrainW = if ($null -ne $rateW) { $rateW } else { 'AC/NA' }
    }
}

$iterations = [Math]::Max(1, [Math]::Ceiling($DurationSeconds / [Math]::Max(1, $IntervalSeconds)))
$rows = @()
Write-Host "Sampling $TargetMode ($iterations samples @ ${IntervalSeconds}s)..."
for ($i = 0; $i -lt $iterations; $i++) {
    $rows += Sample-Target
    if ($i -lt ($iterations - 1)) { Start-Sleep -Seconds $IntervalSeconds }
}

$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$outPath = Join-Path $OutDir "compare_${TargetMode}_$stamp.txt"
$header = @(
    "=== STREAMLITE CONTROLLED BENCHMARK SAMPLE ==="
    "TimestampUtc: $((Get-Date).ToUniversalTime().ToString('u'))"
    "Mode:         $TargetMode"
    "Conditions:   $TitleNote"
    "System:       $($cs.Manufacturer) $($cs.Model) | $cpu"
    "OS:           $($os.Caption) (Build $($os.BuildNumber))"
    "Window:       ${DurationSeconds}s @ ${IntervalSeconds}s"
    ""
)
$table = ($rows | Format-Table -AutoSize | Out-String).TrimEnd()
($header + $table) | Set-Content -Path $outPath -Encoding UTF8
Write-Host "Saved benchmark report: $outPath"
