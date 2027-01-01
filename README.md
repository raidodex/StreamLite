<p align="center">
  <img src="assets/streamlite-hero.svg" alt="StreamLite Banner: Lightweight Dual-Engine WebView2, mpv, and Docked-Edge Streaming Shell" width="100%">
</p>

<h1 align="center">StreamLite</h1>
<p align="center"><strong>Your streaming sites. One lighter Windows app.</strong></p>
<p align="center">
  A free, open-source Windows shell by <a href="https://raidodex.vercel.app">Raido Dex</a> that keeps YouTube, Twitch, and your favorite streaming websites in a focused desktop window—separate from your work tabs, browser extensions, and background clutter.
</p>

<p align="center">
  <a href="https://apps.microsoft.com/detail/9PLT2DMBKMH5"><img src="https://img.shields.io/badge/Microsoft%20Store-9PLT2DMBKMH5-34d399?style=for-the-badge" alt="Available on Microsoft Store"></a>
  <a href="https://github.com/raidodex/StreamLite/releases/tag/v1.2.5"><img src="https://img.shields.io/badge/Portable-v1.2.5-38bdf8?style=for-the-badge" alt="StreamLite Portable v1.2.5"></a>
  <a href="https://getstreamlite.vercel.app"><img src="https://img.shields.io/badge/Website-getstreamlite.vercel.app-34d399?style=for-the-badge" alt="StreamLite Website"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-34d399?style=for-the-badge" alt="MIT License"></a>
  <img src="https://img.shields.io/badge/Windows-10%2F11%20x64-64748b?style=for-the-badge" alt="Windows 10/11 x64">
</p>

> **StreamLite is not a streaming service.** It does not provide subscriptions, accounts, or video content. It organizes and plays streaming websites you already use.

---

## Install StreamLite (Recommended: Microsoft Store)

<p>
  <a href="https://apps.microsoft.com/detail/9PLT2DMBKMH5">
    <img src="https://get.microsoft.com/images/en-us%20dark.svg" alt="Get StreamLite from Microsoft Store" width="180">
  </a>
</p>

- **Official Windows release (easiest):** [Install StreamLite from Microsoft Store](https://apps.microsoft.com/detail/9PLT2DMBKMH5) (`Product ID: 9PLT2DMBKMH5`, free). Store-managed updates, isolated MSIX `LocalState` storage, no GitHub update checker, and no global GPU registry edits.
- **Portable / open-source alternative (`v1.2.5`):** [Scoop (`raidodex/streamlite`)](#install-options) or [GitHub Releases ZIP](https://github.com/raidodex/StreamLite/releases/tag/v1.2.5). Unsigned executable with `%LOCALAPPDATA%\StreamLite\` storage and a manual **Updates** check button. *(Note: Microsoft Store listing currently distributes `v1.2.3` pending Store certification.)*

*Prerequisite:* **Microsoft Edge WebView2 Evergreen Runtime** (pre-installed on Windows 11 and most updated Windows 10 PCs). See [Compatibility & Runtime Requirements](#compatibility-and-limitations).

---

## Product Screenshots

### Custom Launchpad (with pinned sites)
*Launch straight to YouTube, Netflix, Prime Video, Hotstar, Twitch, and any custom site you pin (`+ Add Stream`, shown below with Jellyfin, Plex, and Crunchyroll). Closing StreamLite resets the next launch cleanly back to Home.*

<p align="center">
  <img src="assets/screenshots/launchpad-custom.png" alt="StreamLite Launchpad with built-in and custom streaming tiles (Jellyfin, Plex, Crunchyroll)" width="100%">
</p>

### Live Playback & Controls
<table>
  <tr>
    <td width="50%" align="center">
      <img src="assets/screenshots/youtube-live.png" alt="StreamLite playing a public Blender Foundation YouTube video with the optional mpv button in the 44 px bar" width="100%"><br>
      <em>YouTube in WebView2 with optional <code>▶ mpv</code> handoff pill.</em>
    </td>
    <td width="50%" align="center">
      <img src="assets/screenshots/docked-edge.png" alt="StreamLite 44 px bar docked flush above an isolated Apple TV+ Edge app window" width="100%"><br>
      <em>Isolated Docked Edge window (<code>TopGap=0px</code>) while WebView2 is disposed.</em>
    </td>
  </tr>
  <tr>
    <td width="50%" align="center">
      <img src="assets/screenshots/controls-menu-live.png" alt="StreamLite live Controls Menu showing Power Profile, SponsorBlock, Auto 60 Hz, and GPU Routing" width="100%"><br>
      <em>Controls menu (<code>···</code> / <code>Ctrl+L</code>) — live Store capture.</em>
    </td>
    <td width="50%" align="center">
      <img src="assets/screenshots/mini-pip-youtube.png" alt="StreamLite 520x336 always-on-top Mini PiP window toggled with F10" width="80%"><br>
      <em>Mini PiP (<code>F10</code>, <code>520×336</code>) always-on-top window.</em>
    </td>
  </tr>
</table>

*Note: `controls-menu-live.png` is captured from the Microsoft Store edition (`v1.2.3` UI; `v1.2.4` added responsive `400–520 px` Mini PiP bar layout & Launchpad vertical scrolling, and `v1.2.5` fixes Mini PiP `WS_EX_TOPMOST` always-on-top Z-order).*

---

## Why StreamLite Exists

When you want to watch one video on a Windows laptop, opening your everyday browser often restores work tabs, email, dashboards, sidebars, and extensions you never needed for movie night.

StreamLite gives your streaming websites a separate, focused window:
- **Start clean every time:** You always land on your Launchpad, never yesterday's work session.
- **One active engine at a time:** WebView2 handles YouTube, Twitch, and custom sites; supported DRM hosts (`Netflix`, `Prime Video`, `Hotstar`, `Apple TV+`, `JioCinema`, `Disney+`) open in an isolated `msedge.exe --app=` window docked under StreamLite's `44 px` bar while WebView2 is disposed.
- **Honest about overhead:** StreamLite's portable `v1.2.5` executable itself is `361.0 KB` (`369,664` bytes; ZIP includes three WebView2 SDK DLLs — see `SHA256SUMS.txt` for exact archive size/hash), **but that is not total installed size or RAM usage.** WebView2 Evergreen Runtime and browser profiles run as multi-process Chromium engines alongside the app. The benefit is avoiding your full browsing session and extensions, plus optional handoff to `mpv`.

---

## Feature Overview

- **Custom Launchpad tiles:** Pin Jellyfin, Plex, Crunchyroll, Kick, or any `http`/`https` site via `+ Add Stream` (saved locally in `launchpad.ini`).
- **Mini PiP (`F10`):** Shrinks StreamLite into a compact `520×336` always-on-top corner window; press `F10` or `Esc` to restore.
- **Docked Edge windows:** Opens supported DRM services in an isolated, chromeless Microsoft Edge app window (`GWL_HWNDPARENT`, without `SetParent`) while shutting down WebView2.
- **Best-effort Ad & Ambient Shield:** Toggleable filtering for YouTube ambient lighting (`#cinematics`), configured ad/tracker requests, and Twitch ad-banner clutter.
- **Opt-out SponsorBlock integration:** Optionally skips YouTube sponsor, self-promo, and interaction segments using 4-hex SHA-256 video-ID prefix lookups. Toggle off anytime in **Controls (`···`)**.
- **Optional `mpv` playback handoff:** When `mpv` and `yt-dlp` are installed, click **`▶ mpv`** on YouTube or Twitch to pause the web player and open the stream at the current timestamp (`hwdec=d3d11va` when supported).
- **Power & display controls:** `Smart` / `Eco` / `Max` profile (EcoQoS when minimized/Eco), `Auto 60 Hz on Battery`, `Audio-Only Eco Mode`, integrated GPU routing preference, and an offline EME capability lab (`diag.streamlite.local/lab.html`).

---

## How to Use Key Features & Shortcuts

| Action | How |
| :--- | :--- |
| **Open Controls & URL bar** | Click **`···`** (top right) or press **`Ctrl+L`** |
| **Toggle Mini PiP** | Press **`F10`** (or **`Ctrl+Shift+P`**) or click **`PiP`** in Controls · **`Esc`** or **`F10`** restores |
| **Toggle Fullscreen** | Press **`F11`** (or **`Esc`** to exit) |
| **Reload current page** | Click the reload icon or press **`F5`** / **`Ctrl+R`** |
| **Return to Launchpad** | Click the Home icon or press **`Ctrl+Home`** |
| **Mute / unmute WebView2** | Press **`Ctrl+M`** (or **`Audio`** inside Controls) |
| **Pin a custom streaming site** | Click **`+ Add Stream`** on Home, enter a name and `https://` URL (hover a custom card and click **`×`** to remove) |
| **Turn off SponsorBlock** | Open **`···`** Controls → toggle **`SponsorBlock Skip`** off (stops all `sponsor.ajay.app` requests) |
| **Hand off to `mpv`** | Install `mpv` + `yt-dlp` separately (`winget install shinchiro.mpv yt-dlp.yt-dlp`), then click **`▶ mpv`** on YouTube or Twitch |

*Keyboard shortcut note:* When focus is inside the embedded WebView2 page, some Windows hosts may handle `F10` via the webpage/system menu; clicking the StreamLite title bar or using **`PiP`** inside **`···`** always toggles Mini PiP.

---

## Install Options

1. **Microsoft Store (Recommended):**
   Install from [apps.microsoft.com/detail/9PLT2DMBKMH5](https://apps.microsoft.com/detail/9PLT2DMBKMH5) — automatic updates via Microsoft Store, isolated MSIX `LocalState` storage, no global `UserGpuPreferences` registry edits.
2. **Scoop (Portable `v1.2.5`, canonical bucket):**
   ```powershell
   scoop bucket add raidodex https://github.com/raidodex/scoop-bucket
   scoop install raidodex/streamlite
   ```
3. **Portable ZIP (`v1.2.5`):**
   Download `StreamLite-v1.2.5-win-x64.zip` from [GitHub Releases](https://github.com/raidodex/StreamLite/releases/tag/v1.2.5), extract to a folder you own, verify `SHA256SUMS.txt`, and run `StreamLite.exe` (no admin required).
4. **Optional `mpv` + `yt-dlp` (not bundled):**
   ```powershell
   winget install shinchiro.mpv yt-dlp.yt-dlp
   ```
5. **Build from source:** See [Build From Source](#build-from-source-and-self-verification) below.

---

## Compatibility and Limitations

| Area | Details |
| :--- | :--- |
| **Operating System** | **Windows 10 (build 19041+) / Windows 11, x64** with built-in `.NET Framework 4.x`. ARM64 runs via x64 emulation; 32-bit Windows, macOS, and Linux are not supported. |
| **WebView2 Runtime (Required)** | StreamLite bundles the three WebView2 `1.0.3240.44` `.NET` SDK DLLs, which require the system-wide **Microsoft Edge WebView2 Evergreen Runtime**. Download or repair it from [Microsoft's WebView2 page](https://developer.microsoft.com/en-us/microsoft-edge/webview2/). |
| **Microsoft Edge (`msedge.exe`)** | Required only for **Docked Edge** DRM windows (`AutoDockDrm`). Falls back to WebView2 if Edge is absent. |
| **DRM & Resolution Limits** | The offline lab (`diag.streamlite.local/lab.html`) only probes local browser EME interfaces (`PlayReady`, `Widevine`, `HDCP`, `MediaCapabilities`). Interface availability does **not** prove a streaming service will negotiate `PlayReady SL3000`, `HDCP 2.2`, or serve `1080p`/`4K`. Prior Netflix testing inside WebView2 observed Widevine `SW_SECURE_DECODE` at `960×540` AVC; do not generalize across services, plans, titles, or hardware. `scripts\Launch_Netflix_HWDRM.ps1` does not guarantee hardware-secure DRM. |
| **GPU & Battery Claims** | Windows PnP `D3` status (`DEVPKEY_Device_PowerData`) only reports generic PnP state `D3`—it does **not** distinguish `D3hot`/`D3cold` or prove `0 W` discrete GPU draw. Battery savings depend on hardware, panel refresh rate, and workload. |
| **Ad & Sponsor Filtering** | Best-effort DOM/network filtering can alter site behavior or conflict with individual streaming service Terms of Service. Universal ad-blocking is not claimed. |
| **Store vs Portable** | Store uses MSIX `%LOCALAPPDATA%\Packages\<PackageFamilyName>\LocalState\`, Store updates, no global GPU registry edits, and no automatic `winget` installer. Portable uses `%LOCALAPPDATA%\StreamLite\`, includes a manual **Updates** check, writes `UserGpuPreferences=1` when `PinIgpu` is enabled, and is unsigned. |

See the full docs at **[getstreamlite.vercel.app/compatibility](https://getstreamlite.vercel.app/compatibility)**.

---

## Privacy and Outbound Connections

StreamLite has **no developer backend, no user accounts, and no developer telemetry**. It is not offline-only: beyond the websites you open, specific features initiate outbound requests:

| Feature | Destination | Default | Control / Privacy Impact |
| :--- | :--- | :--- | :--- |
| **SponsorBlock Lookup** | `https://sponsor.ajay.app/api/skipSegments/<4-hex-sha256>` | **Enabled (`SponsorBlock = true`)** | Computes the first 4 hex characters of the YouTube video ID's SHA-256 hash in WebView2 and queries `sponsor.ajay.app` for `sponsor`, `selfpromo`, and `interaction` segments. Exposes your IP address, timestamp, and video-ID prefix bucket to `sponsor.ajay.app`. Toggle **SponsorBlock Skip** off in **`···`** Controls (or set `SponsorBlock=False` in `settings.ini`) to stop all requests. |
| **Manual Update Check** | `https://api.github.com/repos/raidodex/StreamLite/releases/latest` | Manual click only (portable) | Runs only when you click **Updates** in Controls on the portable build. Removed in the Microsoft Store build. |
| **Browsing & Runtime Traffic** | Streaming websites & Microsoft WebView2 / Edge endpoints | Per active browsing | Standard HTTPS requests, sign-in sessions, cookies, and DRM license exchanges handled directly by each site and Microsoft's runtime. |

Read the complete policy at **[getstreamlite.vercel.app/privacy](https://getstreamlite.vercel.app/privacy)** and **[SECURITY.md](SECURITY.md)**.

---

## Troubleshooting

- **Missing WebView2 Runtime / startup error:** Install or repair the **Microsoft Edge WebView2 Evergreen Runtime** from Microsoft's official page: [developer.microsoft.com/en-us/microsoft-edge/webview2](https://developer.microsoft.com/en-us/microsoft-edge/webview2/).
- **SmartScreen warning (portable ZIP / Scoop):** Portable builds are unsigned. Verify your download matches `SHA256SUMS.txt` (or install from the Microsoft Store / compile from source with `build_streamlite.ps1`). Never disable Windows Defender to run downloads.
- **`▶ mpv` button not appearing:** `mpv` is optional and not bundled. Install `mpv` and `yt-dlp` (`winget install shinchiro.mpv yt-dlp.yt-dlp`) and ensure `mpv.exe` is on `PATH` or inside WinGet packages.
- **Netflix / Prime Video opens in a separate docked window:** This is intentional (`DRM Sites in Edge App`). You can toggle it off in **`···`** Controls, though protected streams may drop resolution or fail in WebView2 depending on the service.
- **Custom tile didn't appear after clicking `+ Add Stream`:** StreamLite requires a valid `http://` or `https://` URL with no pipe (`|`) or control characters. Invalid inputs are rejected safely by `StreamLiteSecurity`.

---

## Bug Reports and Feature Requests

- **Report a bug:** [Open a Bug Report](https://github.com/raidodex/StreamLite/issues/new?template=bug_report.yml) (includes fields for Store vs portable channel, StreamLite version, Windows version, and steps to reproduce).
- **Request a feature:** [Open a Feature Request](https://github.com/raidodex/StreamLite/issues/new?template=feature_request.yml).
- **Security vulnerabilities (private):** [GitHub Security Advisories](https://github.com/raidodex/StreamLite/security/advisories/new).
- **Email:** `raido.dex@gmail.com`

*Please never share passwords, cookies, account credentials, or private streaming URLs in public issues.*

---

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). StreamLite stays single-file (`StreamLite.cs`, C# 5.0 compatible with Windows' built-in `csc.exe`), zero kernel drivers, zero DRM bypasses, and Standard User privileges. All PRs should pass the unit + `ArgSpy.exe` integration test suite (`tests/StreamLiteTests.cs`) and preserve WebMessage origin checks.

---

## Technical Reference & Architecture

<p align="center">
  <img src="assets/streamlite-architecture.svg" alt="StreamLite Dual-Engine Routing and iGPU LUID Isolation Architecture" width="100%">
</p>

### Built-In EME & Codec Capability Lab (`diag.streamlite.local/lab.html`)
*Offline local check of browser `PlayReady`, `Widevine`, `HDCP`, `MediaCapabilities`, HDR/P3, and Client Hints (interface availability only).*

<p align="center">
  <img src="assets/screenshots/drm-lab.png" alt="StreamLite Built-In EME and MediaCapabilities Lab" width="100%">
</p>

| Component | Implementation |
| :--- | :--- |
| **Mutual-Exclusion Dual Engine** | WebView2 handles YouTube, Twitch, and open sites; navigating to `Netflix`, `Prime Video`, `Hotstar`, `Apple TV+`, `JioCinema`, or `Disney+` launches an isolated `--app=` Edge window and calls `DisposeWebView()`. |
| **Zero-`SetParent` Flush Dock** | `CinemaBar` (`44 px`) couples above Edge via `GWL_HWNDPARENT`, `SetWinEventHook` (`EVENT_OBJECT_LOCATIONCHANGE`, `FOREGROUND`, `MINIMIZE`), and `DWMWA_EXTENDED_FRAME_BOUNDS`. |
| **DXGI iGPU LUID Routing** | Enumerates DXGI adapters (`0x1002` AMD / `0x8086` Intel) to pass `--use-adapter-luid=Hi,Lo --disable-vulkan --use-angle=d3d11` (plus HKCU `UserGpuPreferences=1` when `PinIgpu` is enabled on the portable build only). |
| **Optional `mpv` Handoff** | Pauses the embedded video, reads `video.currentTime`, writes an eco `mpv.conf` (`hwdec=d3d11va`, `d3d11-flip=yes`, `dither=no`, `profile=fast`) + `input.conf`, and launches `mpv` with resolved or fallback URLs through `RunStdoutProcessWithTimeout`. |
| **Heuristic Shield** | Prunes `ytInitialPlayerResponse`, `/youtubei/v1/player`, and sponsored feed items at `document_start`, blocks configured ad/tracker paths, mutes/skips detected ad states, and hides `#cinematics` shaders + Twitch ad banners. |

### Portable Release Checksums (`v1.2.5`)

| Artifact | Size | SHA-256 |
| :--- | :--- | :--- |
| `StreamLite-v1.2.5-win-x64.zip` | See `SHA256SUMS.txt` alongside release asset | Listed in `SHA256SUMS.txt` |
| `StreamLite.exe` | See `SHA256SUMS.txt` alongside release asset | Listed in `SHA256SUMS.txt` |

### Build From Source and Self-Verification

Windows 10/11 includes `.NET Framework 4.x` (`csc.exe`). [build_streamlite.ps1](build_streamlite.ps1) verifies the pinned, Microsoft-signed `Microsoft.Web.WebView2 1.0.3240.44` SDK DLLs and compiles `StreamLite.exe`:

```powershell
# Compile StreamLite.exe
powershell -NoProfile -ExecutionPolicy Bypass -File .\build_streamlite.ps1

# Compile + package release ZIP + SHA256SUMS.txt
powershell -NoProfile -ExecutionPolicy Bypass -File .\package_release.ps1

# Headless WebView2 & Docked Edge self-checks
.\StreamLite.exe --verify verify_wv2.txt --home
.\StreamLite.exe --verify-dock verify_dock.txt

# Local power/process logger (measure your own laptop & workload)
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\bench_watts.ps1 -Samples 12 -IntervalSec 2 -Label "Unplugged"
```

---

## Part of Raido Dex Studio
- **[Raido Dex](https://raidodex.vercel.app):** Independent engineering studio (`github.com/raidodex`).
- **[OmenDeck](https://github.com/raidodex/OmenDeck)** ([omendeck.vercel.app](https://omendeck.vercel.app)): HP OMEN / Victus hardware monitoring, fan control, battery charge limit, and PnP `D3` state inspection.
- **[BitLens](https://github.com/raidodex/bit-lens)** ([bit-lens-v1.vercel.app](https://bit-lens-v1.vercel.app)): Neural quantization and silicon memory profiler for PyTorch, ONNX, and edge MCUs.

## License
Released under the [MIT License](LICENSE).
