<p align="center">
  <img src="assets/streamlite-hero.svg" alt="StreamLite Banner: Lightweight Dual-Engine WebView2, mpv, and Docked-Edge Streaming Shell" width="100%">
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PLT2DMBKMH5"><img src="https://img.shields.io/badge/Microsoft%20Store-9PLT2DMBKMH5-34d399?style=for-the-badge" alt="Available on Microsoft Store"></a>
  <a href="https://github.com/raidodex/StreamLite/releases"><img src="https://img.shields.io/badge/Portable-v1.2.3-38bdf8?style=for-the-badge" alt="StreamLite Portable v1.2.3"></a>
  <a href="https://getstreamlite.vercel.app"><img src="https://img.shields.io/badge/Website-getstreamlite.vercel.app-34d399?style=for-the-badge" alt="StreamLite Website"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-34d399?style=for-the-badge" alt="MIT License"></a>
  <a href="https://github.com/raidodex/StreamLite/releases"><img src="https://img.shields.io/badge/EXE-356.0%20KB%20x64-38bdf8?style=for-the-badge" alt="356.0 KB EXE"></a>
  <img src="https://img.shields.io/badge/Runtime-WebView2_Evergreen-34d399?style=for-the-badge" alt="WebView2 Evergreen Runtime">
  <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-64748b?style=for-the-badge" alt="Windows 10/11 x64">
</p>

## Install StreamLite

**StreamLite** is a lightweight Windows application by **Raido Dex** for navigating and organizing access to streaming websites. It is officially published on the **Microsoft Store** (Product ID: `9PLT2DMBKMH5`).

<p>
  <a href="https://apps.microsoft.com/detail/9PLT2DMBKMH5">
    <img src="https://get.microsoft.com/images/en-us%20dark.svg" alt="Get StreamLite from Microsoft Store" width="180">
  </a>
</p>

- **Official Windows Release (Recommended):** [Install StreamLite from Microsoft Store](https://apps.microsoft.com/detail/9PLT2DMBKMH5) — managed updates, isolated MSIX `LocalState` storage (`%LOCALAPPDATA%\Packages\<PackageFamilyName>\LocalState\`), no GitHub update checker, and no global GPU registry edits.
- **Portable / Open-Source Build (`v1.2.3`):** Available separately via the [Raido Dex Scoop bucket](https://github.com/raidodex/scoop-bucket) (`scoop install raidodex/streamlite`) or [GitHub Releases](https://github.com/raidodex/StreamLite/releases/tag/v1.2.3). Uses `%LOCALAPPDATA%\StreamLite\`, includes a manual **Updates** check button, and is unsigned. See [Quick Install & Build From Source](#download-checksums--build-from-source) below.

*(Note: The Microsoft Store build is packaged separately from the portable GitHub Releases ZIP archive; GitHub release tags track the open-source portable release line.)*

---

## Why StreamLite Exists

Full desktop browsers keep extensions, sidebars, background updaters, ambient lighting shaders (`#cinematics`), and Vulkan device probes running while you watch video on a laptop. StreamLite offers a focused Windows shell that keeps **one active engine resident at a time**, routes Chromium/WebView2 rendering toward your **integrated GPU via DXGI Adapter LUID** (`--use-adapter-luid --disable-vulkan`), applies best-effort ad/ambient filtering on YouTube and Twitch, optionally skips YouTube sponsor segments via **SponsorBlock**, supports an **optional 1-click handoff to `mpv` (`hwdec=d3d11va`)**, provides **Mini PiP (`F10`)** and customizable Launchpad cards, and opens supported DRM platforms (`Netflix`, `Prime Video`, `Hotstar`, `Apple TV+`) in an isolated, flush-docked chromeless `msedge --app=` window (`GWL_HWNDPARENT`, without `SetParent`) while disposing WebView2.

StreamLite is **356.0 KB** (`364,544` bytes) paired with three hash-verified Microsoft Edge WebView2 `1.0.3240.44` SDK DLLs (`Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll`, `WebView2Loader.dll`).

> **DRM, Power, Filtering & SmartScreen Transparency:**
> - **DRM & Streaming Quality:** The offline capability page (`diag.streamlite.local/lab.html`) only probes local browser/OS EME interfaces (`requestMediaKeySystemAccess`, `getStatusForPolicy`, `decodingInfo`). Interface availability does **not** prove a streaming service will select `PlayReady SL3000`, enforce `HDCP 2.2`, or deliver `720p`/`1080p`/`4K`. In prior Netflix testing on WebView2, Widevine `SW_SECURE_DECODE` at `960×540` AVC was observed (do not generalize across accounts, titles, or hardware). `scripts\Launch_Netflix_HWDRM.ps1` does not guarantee hardware-secure DRM. Real-title PlayReady `SL3000`, `HDCP 2.2`, `1080p`/`4K` streams, and universal service compatibility across Netflix, Prime Video, Hotstar, and Twitch remain unverified and depend on the streaming service, account tier, browser engine, operating system, and display/hardware chain.
> - **GPU & Power Claims:** Windows PnP `D3` status (`DEVPKEY_Device_PowerData`) only reports PnP device power state `D3`; it does **not** prove `D3cold` rail power cutoff or `0 W` discrete GPU consumption. Actual battery wattage savings depend on laptop model, display panel, OS power settings, and workload and are not universally guaranteed.
> - **Ad Filtering & Service Terms:** Best-effort DOM/network filtering (`Ad & Ambient Shield`) and automatic ad/sponsor skipping can alter webpage behavior or conflict with individual streaming service Terms of Service. Universal ad-blocking is not claimed.
> - **SmartScreen:** New or unsigned downloads may trigger Windows Defender SmartScreen warnings (reputation depends on publisher certificate and file-hash telemetry; verify the published SHA-256 hashes in [SECURITY.md](SECURITY.md) or build from source).

Explore technical notes and checksums at **[getstreamlite.vercel.app](https://getstreamlite.vercel.app)** · Built by **[Raido Dex](https://raidodex.vercel.app)**.

Zero DRM bypasses. Zero kernel drivers. Built in user space on Win32 and WebView2.

---

## Visual Overview

### Cinema Launchpad & Minimal 44 px Title Bar
*Service-reactive top bar (`YouTube`, `Netflix`, `Prime`, `Hotstar`, `Twitch`), live battery/watt chip, and quick Launchpad cards inside a `1280×740` dark shell.*

<p align="center">
  <img src="assets/screenshots/home.png" alt="StreamLite Launchpad and 44px CinemaBar" width="100%">
</p>

### Controls Popover, Live Engine Telemetry & Optional Native `mpv` Handoff
*When optional `mpv.exe` is installed, click `▶ mpv` on YouTube/Twitch to hand off playback at the current timestamp (`d3d11va` when supported), or open `···` to toggle `Audio-Only Eco Mode`, `Auto 60 Hz on Battery`, `YouTube Quality`, `Pure DRM`, `SponsorBlock Skip`, and `iGPU Pinned`.*

<p align="center">
  <img src="assets/screenshots/controls-menu.png" alt="StreamLite Controls Popover, optional mpv Pill, and Live Status Readout" width="100%">
</p>

### Built-In EME & Codec Capability Lab (`diag.streamlite.local/lab.html`)
*Offline diagnostic page inside StreamLite probing browser `PlayReady`, `Widevine`, `HDCP`, `MediaCapabilities` flags, HDR/P3 display gamut, and `UserAgentData` hints locally (interface capability check only).*

<p align="center">
  <img src="assets/screenshots/drm-lab.png" alt="StreamLite Built-In EME and MediaCapabilities Lab" width="100%">
</p>

---

## Prerequisites & Runtime Requirements

1. **Microsoft Edge WebView2 Evergreen Runtime (Required):**
   StreamLite ships with the WebView2 `.NET` SDK assemblies (`1.0.3240.44`), which require the system-wide **Microsoft Edge WebView2 Evergreen Runtime** on Windows 10/11.
   - **Verify if installed:** Check **Windows Settings → Apps → Installed apps** for **Microsoft Edge WebView2 Runtime**, or check `C:\Program Files (x86)\Microsoft\EdgeWebView\Application`.
   - **Install or repair:** Download the Evergreen Bootstrapper or Standalone Installer from Microsoft's official WebView2 documentation: https://developer.microsoft.com/en-us/microsoft-edge/webview2/
2. **Microsoft Edge (`msedge.exe`):** Used when opening supported DRM hosts in Docked Edge App mode (`AutoDockDrm`). Falls back to WebView2 if absent.
3. **Optional `mpv` + `yt-dlp`:** Not bundled. Required only if you use the `▶ mpv` handoff button on YouTube/Twitch; if absent, StreamLite offers an optional `winget install shinchiro.mpv yt-dlp.yt-dlp` prompt and otherwise continues normal WebView2 playback cleanly.

---

## Outbound Network & Privacy Behaviour

StreamLite does **not** run background telemetry or analytics to Raido Dex, **but it is not offline-only**: beyond the websites you visit, specific features initiate outbound requests:

| Feature | Destination | Default | Control / Impact When Disabled |
| :--- | :--- | :--- | :--- |
| **SponsorBlock Lookup** | `https://sponsor.ajay.app/api/skipSegments/<4-hex-sha256>` | **Enabled (`SponsorBlock = true`)** | Computes the first 4 hex characters of the YouTube video ID's SHA-256 hash (`crypto.subtle`) and queries `sponsor.ajay.app` for `sponsor`, `selfpromo`, and `interaction` timestamps. Toggle **SponsorBlock Skip** off in Controls (`···`) or set `SponsorBlock=False` in `%LOCALAPPDATA%\StreamLite\settings.ini` (Store build: MSIX `LocalState\settings.ini`) to stop all requests to `sponsor.ajay.app` and disable automatic sponsor-segment skipping on YouTube. Sending prefix queries reveals your IP address, timing, and video-ID prefix to `sponsor.ajay.app`. |
| **On-Demand Update Check** | `https://api.github.com/repos/raidodex/StreamLite/releases/latest` | Manual only (portable build) | Never runs on startup or timer. Runs only when you click **Updates** in Controls (`···`) on the portable build; removed in the Microsoft Store build. |
| **Engine Connections** | User-visited sites & Microsoft WebView2 Runtime endpoints | Per active browsing | Standard HTTPS traffic to chosen streaming sites plus WebView2 / Edge runtime network behaviour. |

See [SECURITY.md](SECURITY.md) for the complete privacy and WebMessage origin-validation model.

---

## Dual-Engine Architecture & Controls

<p align="center">
  <img src="assets/streamlite-architecture.svg" alt="Animated StreamLite Dual-Engine Routing and iGPU LUID Isolation Architecture" width="100%">
</p>

<p align="center">
  <img src="assets/streamlite-benchmarks.svg" alt="StreamLite Engine Overhead Overview" width="100%">
</p>

| Capability | How StreamLite Implements It | Practical Effect |
| :--- | :--- | :--- |
| **Mutual-Exclusion Dual Engine** | WebView2 handles YouTube, Twitch, and open sites; navigating to `Netflix`, `Prime Video`, `Hotstar`, `Apple TV+`, `JioCinema`, or `Disney+` launches an isolated `--app=` Edge window and calls `DisposeWebView()`. | Prevents two Chromium browser instances from running simultaneously in RAM. |
| **Zero-`SetParent` Flush Dock** | `CinemaBar` (`44 px`) couples above Edge via `GWL_HWNDPARENT`, `SetWinEventHook` (`EVENT_OBJECT_LOCATIONCHANGE`, `FOREGROUND`, `MINIMIZE`), and `DWMWA_EXTENDED_FRAME_BOUNDS`. | Preserves native Edge windowing and Flip/MPO surfaces without `SetParent` overlay disruption. |
| **DXGI iGPU LUID Routing** | Enumerates DXGI adapters (`0x1002` AMD / `0x8086` Intel) to pass `--use-adapter-luid=Hi,Lo --disable-vulkan --use-angle=d3d11` plus HKCU `UserGpuPreferences=1` when `PinIgpu` is enabled (portable build only). | Directs WebView2/Edge rendering toward the integrated GPU and avoids Vulkan device probes. |
| **Optional `mpv` Handoff** | Pauses the embedded video cleanly, reads `video.currentTime`, writes an eco `mpv.conf` (`hwdec=d3d11va`, `d3d11-flip=yes`, `dither=no`, `profile=fast`) + `input.conf`, and starts `mpv` with resolved or fallback URLs. | Lets YouTube/Twitch play outside WebView2 when `mpv` (`mpv.exe`) is installed. |
| **Heuristic Shield & Ambient Trim** | Prunes `ytInitialPlayerResponse`, `/youtubei/v1/player`, and sponsored feed items at `document_start`, blocks configured ad/tracker paths, mutes/skips detected ad states, and hides `#cinematics` shaders + Twitch ad banners. | Best-effort reduction of pre-roll audio and ad DOM clutter (toggleable via `Ad & Ambient Shield`). |
| **Live Readout & Display Controls** | Polls Windows `CallNtPowerInformation(SYSTEM_BATTERY_STATE)`, `CM_Get_DevNode_PropertyW` (`D0`/`D3` PnP state), AMD `VCN` clock, and `GPU Engine` decode % on demand, with optional `Auto 60 Hz on Battery`, `Mini PiP (F10)`, and `Audio-Only Eco Mode`. | Keeps controls compact inside one `44 px` bar with no idle timers when hidden or minimized. |

---

## Download, Checksums & Build From Source

### Portable Release (`v1.2.3`)
| Artifact | Size | Verification |
| :--- | :--- | :--- |
| `StreamLite-v1.2.3-win-x64.zip` | See `SHA256SUMS.txt` (includes EXE + 3 WebView2 SDK DLLs) | Listed in `SHA256SUMS.txt` alongside release asset |
| `StreamLite.exe` | **`356.0 KB`** (`364,544 B`) | `6293538B7BFCCD5330BE5D549413A971DE6D6883D6EFEBECBBFE36DB7C361DE0` & [Security Policy](SECURITY.md) |

*(Includes [SECURITY.md](SECURITY.md) transparency notes and [CHANGELOG.md](CHANGELOG.md) history.)*

### Quick Install
1. **Official Microsoft Store Release (Recommended):** [Install StreamLite from Microsoft Store](https://apps.microsoft.com/detail/9PLT2DMBKMH5) (`Product ID: 9PLT2DMBKMH5`, Windows 10/11 x64). Requires **Microsoft Edge WebView2 Evergreen Runtime**.
2. **Via Scoop (Portable Build, Canonical Bucket):**
   ```powershell
   scoop bucket add raidodex https://github.com/raidodex/scoop-bucket
   scoop install raidodex/streamlite
   ```
3. **Manual Portable ZIP (`v1.2.3`):** Download `StreamLite-v1.2.3-win-x64.zip` from [GitHub Releases](https://github.com/raidodex/StreamLite/releases/tag/v1.2.3) or [getstreamlite.vercel.app](https://getstreamlite.vercel.app), extract to any folder you own, ensure **Microsoft Edge WebView2 Evergreen Runtime** is installed, and launch `StreamLite.exe` (no admin required).
4. **Optional `mpv` + `yt-dlp`:**
   ```powershell
   winget install shinchiro.mpv yt-dlp.yt-dlp
   ```
   When `mpv.exe` is detected on `PATH` or WinGet packages, StreamLite displays the **`▶ mpv`** pill on YouTube and Twitch pages.

### Build From Source (1 Command)
Windows 10/11 includes `.NET Framework 4.x` (`csc.exe`). Run [build_streamlite.ps1](build_streamlite.ps1) to verify the pinned `Microsoft.Web.WebView2 1.0.3240.44` SDK DLLs and compile `StreamLite.exe`:

```powershell
# Compile StreamLite.exe
powershell -NoProfile -ExecutionPolicy Bypass -File .\build_streamlite.ps1

# Compile + package StreamLite-v1.2.3-win-x64.zip + SHA256SUMS.txt
powershell -NoProfile -ExecutionPolicy Bypass -File .\package_release.ps1
```

### Self-Verification & Local Logging
Verify WebView2 engine isolation, docked Edge alignment (`TopGap=0px`, `WVDisposed=True`), or log local battery/process counters on your own machine:

```powershell
.\StreamLite.exe --verify verify_wv2.txt --home
.\StreamLite.exe --verify-dock verify_dock.txt

powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\bench_watts.ps1 -Samples 12 -IntervalSec 2 -Label "Unplugged"
```

---

## Part of Raido Dex Studio
- **[Raido Dex](https://raidodex.vercel.app):** Independent engineering studio home (`github.com/raidodex`).
- **[OmenDeck](https://github.com/raidodex/OmenDeck)** ([omendeck.vercel.app](https://omendeck.vercel.app)): HP OMEN / Victus hardware telemetry, fan control, `0x2B` battery charge limit, and PnP `D3` state inspection.
- **[BitLens](https://github.com/raidodex/bit-lens)** ([bit-lens-v1.vercel.app](https://bit-lens-v1.vercel.app)): Neural quantization and silicon memory profiler for PyTorch, ONNX, and edge MCUs.

## License
Released under the [MIT License](LICENSE).
