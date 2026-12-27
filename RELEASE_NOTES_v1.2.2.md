# StreamLite v1.2.2 — WebMessage Origin Hardening & Accuracy Corrections

**Release Date:** 2026-12-27  
**Repository:** https://github.com/raidodex/StreamLite  

## Highlights

### Security: WebView2 `WebMessageReceived` Origin & Payload Validation
- Enforced strict normalized `Uri` component validation (`scheme`, IDN `host`, effective `port`, exact path `/home.html`, absent `UserInfo`/query/fragment) on `we.Source` directly in `CoreWebView2.WebMessageReceived` before processing Launchpad `addSite` or `removeSite` messages.
- Untrusted webpages, lookalike domains, subdomain spoofs, wrong ports/schemes, and opaque/malformed sources can no longer modify `launchpad.ini` or trigger WebView2 reloads.
- Replaced substring checks in message dispatching with strict JSON object schema, length, type, control-character, and integer-range validation (`StreamLiteSecurity.TryParseWebMessage`), verified by 77 new regression checks (`206 passed, 0 failed` total including real Win32 `ArgSpy.exe` `CreateProcess` tests).

### Technical Accuracy & Privacy Disclosures
- Removed unsupported `PlayReady SL3000`, `HDCP 2.2`, `1080p`/`4K`, `D3cold`, and `0 W` guarantees across UI labels, assembly metadata, SVG diagrams, helper scripts, `README.md`, and `SECURITY.md` while keeping all existing WebView2, optional `mpv` handoff, Mini PiP (`F10`), Launchpad, Ad & Ambient Shield, and Docked Edge features intact.
- Documented the **Microsoft Edge WebView2 Evergreen Runtime** prerequisite and verification steps.
- Disclosed **SponsorBlock** (`sponsor.ajay.app` 4-hex SHA-256 prefix) outbound lookups, how to disable `SponsorBlock Skip`, and what functionality changes when disabled.

## Known Technical Scope & Limitations
- **WebView2 Evergreen Runtime:** Requires Microsoft Edge WebView2 Evergreen Runtime on Windows 10/11 alongside the 3 bundled `1.0.3240.44` SDK DLLs.
- **DRM & Resolution:** Browser EME capability checks (`diag.streamlite.local/lab.html`) inspect interfaces locally and do not prove service selection of PlayReady `SL3000`, `HDCP 2.2`, or `1080p`/`4K` streams (prior WebView2 Netflix testing observed Widevine `SW_SECURE_DECODE` at `960x540` AVC). Real-title DRM/resolution/codec playback and `Launch_Netflix_HWDRM.ps1` depend on provider policy, OS, and hardware.
- **PnP `D3` & Power:** `DEVPKEY_Device_PowerData` reports generic PnP `D3` state and does not prove `D3cold` or `0 W` draw.
- **Optional `mpv`:** Requires user-installed `mpv.exe` and `yt-dlp.exe`; falls back cleanly if unavailable or when resolved output fails strict HTTP(S) validation.
- **Ad Filtering:** Heuristic filtering/skipping is best-effort and may affect site behavior or conflict with service terms.
- **Unsigned Binary:** `StreamLite.exe` is unsigned and may trigger Windows Defender SmartScreen warnings until file/publisher reputation builds; verify SHA-256 checksums in `SHA256SUMS.txt` or build from source via `build_streamlite.ps1`.

## Verified Assets & Checksums

| Artifact | Size | SHA-256 |
| :--- | :--- | :--- |
| `StreamLite-v1.2.2-win-x64.zip` | `539,592` bytes (`526.9 KB`) | `F287DDBB200344CB999C7C4562CE30254553776BAC71E517DF2C820C02D79E1A` |
| `StreamLite.exe` | `363,008` bytes (`354.5 KB`) | `F302DA05196C8F4E77D088BF3070CDF402CE1ACA2DD64CEFB4D950304473AC83` |

