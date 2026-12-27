<#
.SYNOPSIS
    Launches Netflix in a chromeless Microsoft Edge App window pinned to integrated GPU
    so DRM stays isolated in Edge without full-browser tab bloat.
.DESCRIPTION
    Optional standalone Edge launcher. Does not guarantee PlayReady SL3000, HDCP 2.2,
    or 1080p/4K playback (actual DRM path and resolution depend on service, account tier,
    display HDCP chain, and hardware; prior WebView2 Netflix testing observed Widevine
    SW_SECURE_DECODE at 960x540 AVC).
#>
$ErrorActionPreference = 'Stop'
$edge = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
if (-not (Test-Path $edge)) { $edge = "${env:ProgramFiles}\Microsoft\Edge\Application\msedge.exe" }
if (-not (Test-Path $edge)) { throw "Microsoft Edge not found." }

# Pin msedge.exe to iGPU (GpuPreference=1) + Windowed Flip-Model MPO (PnP D3 sleep; does not guarantee D3cold or 0 W)
$gpuReg = 'HKCU:\Software\Microsoft\DirectX\UserGpuPreferences'
if (-not (Test-Path $gpuReg)) { New-Item -Path $gpuReg -Force | Out-Null }
New-ItemProperty -Path $gpuReg -Name $edge -Value 'SwapEffectUpgradeEnable=1;GpuPreference=1;' -PropertyType String -Force | Out-Null

# Isolated ultra-clean Netflix-only Edge profile (zero extensions, zero background mode, zero Copilot/Sidebar)
$profDir = Join-Path $env:LocalAppData 'StreamLite\EdgeNetflixProfile'
$defDir = Join-Path $profDir 'Default'
New-Item -ItemType Directory -Path $defDir -Force | Out-Null

$prefsFile = Join-Path $defDir 'Preferences'
if (-not (Test-Path $prefsFile)) {
    @'
{
  "background_mode": { "enabled": false },
  "hardware_acceleration_mode": { "enabled": true },
  "hubs_sidebar": { "enabled": false },
  "browser": { "show_hub_apps_tower": false },
  "profile": {
    "default_content_setting_values": { "protected_media_identifier": 1, "notifications": 2 }
  }
}
'@ | Set-Content -Path $prefsFile -Encoding UTF8
}

$args = @(
    "--user-data-dir=`"$profDir`"",
    "--app=https://www.netflix.com",
    "--no-first-run",
    "--no-default-browser-check",
    "--disable-background-mode",
    "--disable-extensions",
    "--disable-sync",
    "--disable-background-networking",
    "--no-pings",
    "--enable-features=UseEcoQoSForBackgroundProcess,HardwareMediaKeyHandling",
    "--disable-features=msEdgeSidebarV2,msHub,msCopilot,msEdgeShoppingAssist,msEdgeMiniMenu,OptimizationHints"
)

Start-Process -FilePath $edge -ArgumentList ($args -join ' ')
