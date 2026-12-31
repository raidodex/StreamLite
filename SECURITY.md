# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :--- |
| `1.2.x` | Yes (current target: `v1.2.4`; prior releases: `v1.2.3`, `v1.2.2`, `v1.2.1`, `v1.2.0`) |

## Security Boundaries

- **WebView2 `WebMessageReceived` Origin & Payload Validation:**
  Launchpad mutation messages (`addSite` and `removeSite`) are accepted only when `we.Source` strictly matches the normalized trusted StreamLite Home origin (`https://diag.streamlite.local/home.html` — matching exact scheme, IDN host, effective port, path, and absent credentials/query/fragment). Untrusted webpages, lookalike domains, subdomain spoofs, unexpected ports, non-HTTP(S) schemes, and malformed/relative/opaque sources cannot modify `launchpad.ini` or trigger host reloads. Telemetry `"stat"` messages require an allowlisted HTTP(S) or built-in diagnostic source and undergo JSON object, type, length, and range validation.
- **CLI, Navigation & Child-Process Hardening (`StreamLiteSecurity`):**
  - Startup `--url` arguments, navigation inputs, `NewWindowRequested`, and `NavigationStarting` top-level transitions are restricted to normalized `http`/`https` URIs and the allowlisted internal diagnostic destinations (`https://diag.streamlite.local/home.html`, `lab.html`, `edge://gpu`, `edge://media-internals`), blocking `javascript:`, `vbscript:`, `file:`, `data:`, `ms-*`, and arbitrary `edge://` pages.
  - External tool launches (`yt-dlp`, `mpv`) sanitize titles, reject untrusted resolved streams, double trailing backslashes per Win32 `CommandLineToArgvW` rules, and insert `--` end-of-options delimiters.
- **Zero Kernel Drivers & Zero DRM Bypasses:**
  StreamLite installs no kernel drivers and runs with Standard User privileges. `PureDrm = true` by default does not hook EME APIs; DRM playback relies on the underlying Microsoft Edge WebView2 Runtime or Edge browser window.
- **Single-File Auditable Source:**
  Application source lives in [StreamLite.cs](StreamLite.cs) and compiles via Windows' built-in `.NET Framework 4.x` compiler (`csc.exe`) with hash-pinned, Microsoft-signed WebView2 `1.0.3240.44` SDK DLLs (`build_streamlite.ps1`).

## Runtime Prerequisite & Technical Limitations

- **Microsoft Edge WebView2 Evergreen Runtime Prerequisite:**
  The shipped SDK assemblies (`Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll`, `WebView2Loader.dll`) are `.NET` interop and loader bindings. StreamLite requires Microsoft Edge WebView2 Evergreen Runtime on Windows 10/11 (https://developer.microsoft.com/en-us/microsoft-edge/webview2/).
- **DRM & Resolution Scope:**
  The built-in `lab.html` diagnostic page probes browser EME interfaces (`PlayReady`, `Widevine`, `HDCP`, `MediaCapabilities`). Interface availability does not prove a streaming service will negotiate `PlayReady SL3000`, `HDCP 2.2`, or serve `1080p`/`4K`. Prior Netflix testing inside WebView2 observed Widevine `SW_SECURE_DECODE` at `960×540` AVC; do not generalize that result across platforms, titles, or hardware.
- **PnP `D3` Scope:**
  Device power-state polling via `CM_Get_DevNode_PropertyW` (`DEVPKEY_Device_PowerData`) reports generic PnP `D3` and does not prove `D3cold` rail cutoff or `0 W` power consumption.

## Outbound Network & Privacy Disclosure

StreamLite makes outbound network requests beyond websites you explicitly navigate to under the following conditions:

1. **SponsorBlock Segment Lookups (`https://sponsor.ajay.app`):**
   - **Behaviour:** Enabled by default (`SponsorBlock = true`). When visiting YouTube, StreamLite computes the SHA-256 digest of the video ID in WebView2 and queries `https://sponsor.ajay.app/api/skipSegments/<4-hex-prefix>` (`sponsor`, `selfpromo`, `interaction`).
   - **Privacy Implication:** Although only a 4-hex SHA-256 prefix is sent rather than the full video ID, the HTTPS request exposes your IP address, timestamp, and video-ID prefix bucket to `sponsor.ajay.app`.
   - **How to Disable:** Toggle **SponsorBlock Skip** off in the StreamLite Controls menu (`···`), or set `SponsorBlock=False` in `%LOCALAPPDATA%\StreamLite\settings.ini`.
   - **Effect When Disabled:** Stops all requests to `sponsor.ajay.app` and turns off automatic skipping of sponsor/self-promo/interaction segments on YouTube. Standard DOM/network ad filtering remains controlled independently by `Ad & Ambient Shield`.
2. **Manual Update Check (`https://api.github.com`):**
   - Occurs **only** when clicking **Updates** in the Controls menu (`···`), fetching `https://api.github.com/repos/raidodex/StreamLite/releases/latest` and validating `https://github.com/.../releases/tag/...`.
3. **Browser Engine Traffic:**
   - WebView2 and Docked Edge `--app=` windows connect directly to your chosen streaming sites and any endpoints required by the installed Microsoft Edge WebView2 Runtime / Edge browser.

## Executable Checksum (v1.2.4)

See `SHA256SUMS.txt` alongside the release archive for the exact `StreamLite-v1.2.4-win-x64.zip` archive size and SHA-256 checksum.

- **`StreamLite.exe`** (`368,128` bytes)
  - SHA-256: `224BA42CEC661E28A59CCCDD5264F58CFB0F162EBD4D710ED2B62C12CDCD2E3C`

*(New or unsigned downloads may trigger Windows Defender SmartScreen warnings; SmartScreen depends on publisher and file-hash reputation, and unsigned executables cannot accumulate publisher certificate reputation. Verify the published SHA-256 hashes above or compile straight from source via `build_streamlite.ps1`.)*

## Reporting a Vulnerability

Please report security issues privately via **GitHub Security Advisories**:
- https://github.com/raidodex/StreamLite/security/advisories/new
