<p align="center">
  <img src="assets/streamlite-hero.svg" alt="StreamLite Animated Crystal Obsidian Banner: Ultra-Low-Wattage Cinema and PlayReady SL3000 Player" width="100%">
</p>

<p align="center">
  <a href="https://github.com/raidodex/StreamLite/releases"><img src="https://img.shields.io/badge/Release-v1.2.1-38bdf8?style=for-the-badge" alt="StreamLite v1.2.1"></a>
  <a href="https://getstreamlite.vercel.app"><img src="https://img.shields.io/badge/Website-getstreamlite.vercel.app-34d399?style=for-the-badge" alt="StreamLite Website"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-34d399?style=for-the-badge" alt="MIT License"></a>
  <a href="https://github.com/raidodex/StreamLite/releases"><img src="https://img.shields.io/badge/EXE-348.0%20KB%20x64-38bdf8?style=for-the-badge" alt="348.0 KB EXE"></a>
  <img src="https://img.shields.io/badge/DRM-PlayReady%20SL3000-34d399?style=for-the-badge" alt="PlayReady SL3000">
  <img src="https://img.shields.io/badge/dGPU_Guard-iGPU_LUID_Lock-22d3ee?style=for-the-badge" alt="iGPU LUID Lock">
  <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-64748b?style=for-the-badge" alt="Windows 10/11 x64">
</p>

---

## Why StreamLite Exists

Full desktop browsers keep extensions, sidebars, background updaters, ambient lighting shaders (`#cinematics`), and Vulkan ICD device probes running while you just want to watch a show unplugged. On hybrid laptops, a single Vulkan or multi-GPU probe can wake a sleeping discrete GPU out of Windows `D3` sleep and increase battery draw. At the same time, vanilla embedded wrappers struggle with strict hardware DRM checks (`PlayReady SL3000` + `HDCP 2.2`) or break multi-plane overlays (`MPO`) when reparented with `SetParent`.

**StreamLite** is a portable C# (`348.0 KB` EXE bundled with 3 WebView2 SDK DLLs) Windows cinema shell that enforces **one active engine at a time**, locks rendering onto your **integrated GPU via DXGI Adapter LUID**, strips YouTube ads and in-video sponsor segments cleanly (`SponsorBlock` SHA-256 prefix lookup), offers a **1-click handoff to native `mpv` (`hwdec=d3d11va`)** with built-in winget setup, **Mini PiP (`F10`)**, customizable launchpad cards, and switches DRM-protected platforms (`Netflix`, `Prime Video`, `Hotstar`, `Apple TV+`) to a **flush-docked chromeless `msedge --app=` surface** (`GWL_HWNDPARENT`, zero `SetParent`) while completely disposing WebView2.

> **DRM, Blocking & SmartScreen Transparency:** Browser EME capability checks (`lab.html`) verify local hardware DRM interfaces (`PlayReady SL3000` / `HDCP`), which does not prove streaming services select `SL3000` or serve `1080p`/`4K` on a given title — actual resolution, codec, and decode paths remain unverified in formal capture and depend on provider policy, display HDCP chain, codecs (`HEVC` extension), and subscription tier. YouTube/Twitch ad pruning is heuristic and toggleable in the menu. New or unsigned downloads may trigger Windows Defender SmartScreen warnings (reputation depends on publisher certificate and file-hash telemetry; verify the published SHA-256 hash in [SECURITY.md](SECURITY.md) or compile from source).

Explore interactive architecture visuals and checksums at **[getstreamlite.vercel.app](https://getstreamlite.vercel.app)** · Built by **[Raido Dex](https://raidodex.vercel.app)**.

Zero DRM bypasses. Zero spoofing. Zero kernel drivers. Built strictly for low power and maximum video fidelity.

---

## Visual Overview

### Cinema Launchpad & Minimal 44 px Title Bar
*Service-reactive top bar (`YouTube`, `Netflix`, `Prime`, `Hotstar`, `Twitch`), live battery/watt chip, and quick launch cards inside a `1280×740` dark glass shell.*

<p align="center">
  <img src="assets/screenshots/home.png" alt="StreamLite Launchpad and 44px CinemaBar" width="100%">
</p>

### Controls Popover, Live Engine Telemetry & Native `mpv` Handoff
*Click `▶ mpv` on YouTube/Twitch to transfer playback at the exact current timestamp into hardware-accelerated `mpv` (`d3d11va`), or open `···` to toggle `Audio-Only Eco`, `Auto 60 Hz on Battery`, `YouTube Quality`, `Pure DRM`, and `iGPU Pinning`.*

<p align="center">
  <img src="assets/screenshots/controls-menu.png" alt="StreamLite Controls Popover, 1-Click mpv Pill, and Live dGPU/Decode Readout" width="100%">
</p>

### Built-In Hardware DRM & Codec Lab (`diag.streamlite.local/lab.html`)
*Offline diagnostic page inside StreamLite probing `PlayReady SL3000`, `HDCP 1.0–2.3` status, `Widevine`, `MediaCapabilities` hardware acceleration (`1080p60` / `4K60` / `SL3000`), HDR/P3 display gamut, and exact `UserAgentData` hints.*

<p align="center">
  <img src="assets/screenshots/drm-lab.png" alt="StreamLite Built-In DRM and MediaCapabilities Lab" width="100%">
</p>

---

## Dual-Engine Architecture & Power Discipline

<p align="center">
  <img src="assets/streamlite-architecture.svg" alt="Animated StreamLite Dual-Engine Routing and iGPU LUID Isolation Architecture" width="100%">
</p>

<p align="center">
  <img src="assets/streamlite-benchmarks.svg" alt="StreamLite Power-Reduction Pipeline Breakdown" width="100%">
</p>

| Capability | How StreamLite Implements It | Battery / Fidelity Benefit |
| :--- | :--- | :--- |
| **Mutual-Exclusion Dual Engine** | WebView2 handles YouTube/Twitch/web; navigating to `Netflix`, `Prime`, `Hotstar`, `Apple TV+`, `JioCinema`, or `Disney+` spawns an isolated `--app=` Edge window and calls `DisposeWebView()`. | Never keeps two Chromium browser trees alive in RAM or polling GPU textures simultaneously. |
| **Zero-`SetParent` Flush Dock** | `CinemaBar` (`44 px`) pairs above Edge via `GWL_HWNDPARENT`, `SetWinEventHook` (`EVENT_OBJECT_LOCATIONCHANGE`, `FOREGROUND`, `MINIMIZE`), and `DWMWA_EXTENDED_FRAME_BOUNDS`. | Keeps native `MPO` scanout and `PlayReady SL3000` protected video frames intact (zero black-screen DRM overlay breaks). |
| **DXGI iGPU LUID Lock** | Enumerates DXGI adapters (`0x1002` AMD / `0x8086` Intel) to inject `--use-adapter-luid=Hi,Lo --disable-vulkan --use-angle=d3d11` plus HKCU `UserGpuPreferences=1`. | Prevents Chromium GPU/Vulkan probes from waking sleeping discrete GPUs out of `D3` sleep (`DEVPKEY_Device_PowerData`). |
| **1-Click Native `mpv` Handoff** | Pauses the embedded video cleanly, reads `video.currentTime`, writes an eco `mpv.conf` (`hwdec=d3d11va`, `d3d11-flip=yes`, `dither=no`, `profile=fast`) + `input.conf`, and resumes with `yt-dlp`. | Offloads YouTube/Twitch playback from browser JS + DOM compositing directly to a bare hardware decoder. |
| **Ad & Ambient Stripper** | Strips `ytInitialPlayerResponse`, `/youtubei/v1/player`, and feed `adSlotRenderer` JSON at `document_start`, blocks YouTube `/pagead/` + programmatic ad/popup URLs with MIME-safe responses, mutes/fast-skips pre-rolls immediately via `MutationObserver`, and hides `#cinematics` shaders + Twitch ad banners. | Stops pre-roll audio leaks, removes sponsored clutter before player boot, and eliminates wasted GPU/ad requests. |
| **Live Watt & dGPU Monitor** | Polls Windows `CallNtPowerInformation(SYSTEM_BATTERY_STATE)`, `CM_Get_DevNode_PropertyW` (`D0`/`D3` without waking dGPU), AMD `VCN` clock, and `GPU Engine` decode % on demand. | Shows live `BAT W` vs `AC` status on the bar pill with zero idle repaint timers when hidden/minimized. |
| **Battery-First Toggles** | `Auto 60 Hz on Battery` (`ChangeDisplaySettingsExW`), `Audio-Only Eco Mode` (caps stream to `Tiny` + dims `<video>`), `BelowNormal` + `EcoQoS` process throttling, `IntensiveWakeUpThrottling`. | Drops panel refresh power and background timer wakeups automatically when unplugged. |

---

## Download, Checksums & Build From Source

### Portable Release (`v1.2.1`)
| Artifact | Size | Verification |
| :--- | :--- | :--- |
| `StreamLite-v1.2.1-win-x64.zip` | See `SHA256SUMS.txt` (includes EXE + 3 WebView2 DLLs) | Listed in `SHA256SUMS.txt` alongside release asset |
| `StreamLite.exe` | **`348.0 KB`** (`356,352 B`) | `44F6C93A4A521F9C9EFA7642A158F8F7912896DB5A6B45B0A41E7CA6FB0C1A25` & [Security Policy](SECURITY.md) |

*(Includes [SECURITY.md](SECURITY.md) transparency notes and [CHANGELOG.md](CHANGELOG.md) history.)*

### Quick Install
1. **Via Scoop (Canonical Bucket):**
   ```powershell
   scoop bucket add raidodex https://github.com/raidodex/scoop-bucket
   scoop install raidodex/streamlite
   ```
2. **Manual Portable ZIP:** Download `StreamLite-v1.2.1-win-x64.zip` from [GitHub Releases](https://github.com/raidodex/StreamLite/releases) or [getstreamlite.vercel.app](https://getstreamlite.vercel.app), extract to any folder you own, and launch `StreamLite.exe` (no admin required).
3. **Optional `mpv` + `yt-dlp` (Recommended for lowest YouTube/Twitch watt draw):**
   ```powershell
   winget install shinchiro.mpv yt-dlp.yt-dlp
   ```
   When installed, StreamLite automatically displays the glowing **`▶ mpv`** pill on YouTube and Twitch pages.

### Build From Source (1 Command)
Windows 10/11 already includes `.NET Framework 4.x` (`csc.exe`). Run [build_streamlite.ps1](build_streamlite.ps1) to resolve the official WebView2 WinForms SDK DLLs (or fetch the NuGet package automatically if missing) and compile `StreamLite.exe`:

```powershell
# Compile StreamLite.exe
powershell -NoProfile -ExecutionPolicy Bypass -File .\build_streamlite.ps1

# Compile + package StreamLite-v1.2.1-win-x64.zip + SHA256SUMS.txt
powershell -NoProfile -ExecutionPolicy Bypass -File .\package_release.ps1
```

### Live Benchmarks & Self-Verification
Verify WebView2 engine isolation, docked Edge alignment (`TopGap=0px`, `WVDisposed=True`), and real unplugged discharge watts on your hardware:

```powershell
# Automated verification flags
.\StreamLite.exe --verify verify_wv2.txt --home
.\StreamLite.exe --verify-dock verify_dock.txt

# Live battery discharge watt + GPU VideoDecode benchmark (unplug AC first)
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\bench_watts.ps1 -Samples 12 -IntervalSec 2 -Label "Unplugged"
```

---

## Part of Raido Dex Studio
- **[Raido Dex](https://raidodex.vercel.app):** Independent engineering studio home (`github.com/raidodex`).
- **[OmenDeck](https://github.com/raidodex/OmenDeck)** ([omendeck.vercel.app](https://omendeck.vercel.app)): System-wide HP OMEN / Victus fan control, `0x2B` 80% battery limit, `0x52` MUX switching, `D3` wakeup detective, and lid-close hibernate automation.
- **[BitLens](https://github.com/raidodex/bit-lens)** ([bit-lens-v1.vercel.app](https://bit-lens-v1.vercel.app)): Zero-backend neural quantization and silicon memory profiler for PyTorch, ONNX, and edge MCUs.

## License
Released under the [MIT License](LICENSE).
