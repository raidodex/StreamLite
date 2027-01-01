# Changelog

All notable changes to **StreamLite** are documented in this file.
Releases are published at https://github.com/raidodex/StreamLite/releases.

## [1.2.5] - 2027-01-01

Targeted reliability patch fixing Mini PiP (`F10`) always-on-top Z-order behaviour on Windows 11.

- **Mini PiP Always-on-Top Fix (`Native.SetTopMost`, `Native.IsTopMost`):** Added a minimal Win32 helper validating `IsWindow(hWnd)`, using `SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE` (no movement, resize, or focus stealing), reading back `GWL_EXSTYLE & WS_EX_TOPMOST` via `GetWindowLongPtr` (32/64-bit safe), and falling back to cycling `HWND_NOTOPMOST → HWND_TOPMOST` when Windows 11 silently returns `TRUE` on direct `HWND_TOPMOST` transitions without setting `WS_EX_TOPMOST`.
- **Consistent Lifecycle Handling (`StreamLiteForm` & `ControlMenuForm`):** Applied `Native.SetTopMost` on Mini PiP entry/exit (preserving normal non-topmost main-window mode), `TogglePin`, `EnterDockedModeAsync` Mini PiP teardown, `Resize` restore/maximize recovery while in Mini PiP, `OpenMenu()`, and `ControlMenuForm.OnVisibleChanged` (without calling `HWND_NOTOPMOST` on an owned menu while its Mini PiP owner is active and topmost, preventing owner demotion).
- **Store & Portable Parity:** Preserves `v1.2.4`'s responsive `400–520 px` Mini PiP bar and custom Launchpad vertical scrolling in both portable and `STORE_BUILD` MSIX source trees. *(Released on both GitHub Releases / Scoop and Microsoft Store `9PLT2DMBKMH5` as `v1.2.5`.)*
- **Regression Coverage (`tests/StreamLiteTests.cs`):** Added invalid/destroyed HWND checks, idempotent repeat-call checks, focus & bounds preservation assertions, repeated `ToggleMiniPip()` cycle checks, shutdown-during-Mini-PiP check, normal non-topmost default checks, and `ControlMenuForm` unowned-hide & active-owner-preservation checks (`251 passed, 0 failed` portable; `276 passed, 0 failed` `STORE_BUILD`; `252 passed, 0 failed` Store-source portable parity).

## [1.2.4] - 2027-01-01

Targeted usability patch release improving Mini PiP title-bar layout, custom Launchpad scrolling, shortcut visibility, and Store/portable QA parity.

- **Mini PiP (`F10`) Responsive Title Bar (`400–520 px`, `CinemaBar`):** Collapses the 5-tab service capsule (and guards the ambient glow wash) whenever available span falls below `258 px`, drops the `"StreamLite"` wordmark to a centered clickable prism icon below `~490 px`, and compacts `▶ mpv` / `▶ loading` to `▶` / `…` (`34 px`) when tight — keeping `Home`, `Refresh`, `mpv`, `AC`/wattage, `···` Controls, `Minimize`, `Maximize/Restore`, and `Close` visible with zero overlap across the entire `400–520 px` Mini PiP range (even under `"14.2 W"` + `MpvBusy`) while preserving the full default `520 px` layout.
- **Custom Launchpad Vertical Scrolling (`BuiltInHomeHtml`):** Replaced `overflow:hidden` with `overflow-x:hidden;overflow-y:auto` (with subtle dark scrollbar styling) so pinning 6, 9, or 12+ custom Launchpad tiles or shrinking the window never clips cards or the shortcut footer.
- **Launchpad Shortcut Hints:** Updated the Home shortcut footer to include **`F5 Reload`** and **`F10 Mini PiP (Esc exits)`**.
- **QA Regression Matrix (`tests/StreamLiteTests.cs`):** Verified capsule spans (`520`, `300`, `258`, `257`, `240` px), full `CinemaBar` bounds & pairwise non-overlap matrix at `400`, `420`, `440`, `460`, `480`, and `520 px` (both `mpv` on & off + `520 px` default preservation + `400 px` `"14.2 W" + MpvBusy` stress test), `1`/`3`/`6`/`9`/`12` custom Launchpad tile rendering, SponsorBlock default-enabled setting, missing-WebView2 detection (`STORE_BUILD`), and `LocalState` storage isolation (`238 passed, 0 failed` portable; `263 passed, 0 failed` `STORE_BUILD`; `239 passed, 0 failed` Store-source portable parity).

## [1.2.3] - 2026-12-29

Reliability, subprocess-timeout/tree cleanup, installer pipe-deadlock fix, GPU counter thread safety, and Mini PiP transition fix.

- **`yt-dlp` Pre-Resolve Timeout & Tree Cleanup (`StreamLiteSecurity.RunStdoutProcessWithTimeout`, `KillProcessTree`):** Fixed synchronous `StandardOutput.ReadToEnd()` running before `WaitForExit(14000)` in `LaunchCurrentInMpv`, which could hang indefinitely and lock the `▶ mpv` pill on `"▶ loading"`. Drains stdout and stderr asynchronously, enforces the `14000ms` timeout, terminates hung process trees via `taskkill.exe /T /F /PID` (`Kill()` fallback), and flushes stdout cleanly on exit.
- **1-Click `winget` Pipe-Deadlock Fix (`InstallMpvAddonAsync`):** Removed unused `RedirectStandardOutput` / `RedirectStandardError` flags that could stall `winget` once pipe buffers filled, added `null`-process and non-zero exit-code reporting, and terminates timed-out installer process trees via `KillProcessTree`.
- **GPU Decode Counter Synchronization (`ClearGpuCounters`):** Wrapped `_gpuDecCounters` disposal and clearing in `lock (_gpuLock)` to match `SampleVideoDecodePctForPid`.
- **Mini PiP → Docked Edge State Cleanup (`EnterDockedModeAsync`):** Resets `_miniPip = false`, restores `TopMost = _prePipTopMost`, and preserves valid `_prePipBounds` as `_normalModeBounds` when switching directly from Mini PiP (`F10`) to a DRM Docked Edge service.
- **Regression Coverage (`tests/StreamLiteTests.cs`):** Expanded unit + `ArgSpy.exe` + real-subprocess suite to **`211 passed, 0 failed`**.

## [1.2.2] - 2026-12-27

WebView2 `WebMessageReceived` origin/payload security hardening, accurate DRM and power documentation/metadata corrections, and expanded regression coverage.

- **WebView2 `WebMessageReceived` Origin & Payload Validation (`StreamLiteSecurity`):**
  - Enforced exact trusted `HomeUrl` URI validation (`IsTrustedHomeMessageSource` / `IsExactTrustedUri`) inside `cw.WebMessageReceived` -> `ApplyValidatedWebMessage` before allowing `addSite` or `removeSite` Launchpad mutations, normalizing and verifying scheme (`https`), IDN host, effective port (`443`), exact path (`/home.html`), empty credentials (`UserInfo`), and absent query/fragment without substring matching.
  - Replaced `raw.Contains` message dispatching with strict JSON object parsing (`TryParseWebMessage`) enforcing bounded lengths (`4096` chars payload, `64` chars site name, `2048` chars URL, `64` custom sites max), control-character checks, integer range validation on `"stat"` payloads, and allowlisted HTTP(S)/diagnostic origin checks on telemetry messages.
  - Added 77 regression assertions in `tests/StreamLiteTests.cs` covering trusted `HomeUrl` / `LabUrl`, lookalike domains, subdomain spoofing, port mismatches, HTTP-vs-HTTPS downgrades, malformed/opaque/relative/non-HTTP(S) sources, missing sources, unknown message types, malformed JSON/arrays, and unauthorized `addSite`/`removeSite` attempts (`206 passed, 0 failed`).
- **Accurate Capabilities, Network & Prerequisite Documentation:**
  - Corrected UI strings, SVG banners, `Launch_Netflix_HWDRM.ps1`, assembly description, `README.md`, and `SECURITY.md` to eliminate unsupported PlayReady `SL3000`, `HDCP 2.2`, `1080p`/`4K`, `D3cold`, and `0 W` guarantees while preserving all existing WebView2, optional `mpv`, Mini PiP (`F10`), Launchpad, Shield, and Docked Edge functionality.
  - Documented Microsoft Edge WebView2 Evergreen Runtime prerequisites and SponsorBlock outbound `sponsor.ajay.app` 4-hex prefix lookups (with toggle instructions and privacy disclosures) in `README.md` and `SECURITY.md`.

## [1.2.1] - 2026-12-26

CLI/URL security hardening, verified build-time WebView2 NuGet pinning, process-launch integration tests, and documentation alignment release.

- **Security Hardening (`StreamLiteSecurity`):**
  - Enforced strict `http/https` URI normalization (`TryNormalizeHttpUrl`, rejecting leading `-`, dot-only hosts, embedded quotes, whitespace, and control characters), strict CLI `--url` / startup argument normalization (`TryNormalizeCliUrl` + `ResolveStartupArgs`, falling back safely to Home on missing `--url` values, unsupported schemes, malformed inputs, or control characters without swallowing adjacent flags), strict navigation scheme allowlists (`diag.streamlite.local` + exact `edge://gpu` / `edge://media-internals`, blocking slashless/slashed `javascript:`, `vbscript:`, `file:`, `data:`, and `ms-*`), top-level `NavigationStarting` redirect enforcement (`IsAllowedWebViewTopLevelUri`), and strict `--app=` / Launchpad / `NewWindowRequested` URL validation.
  - Hardened Win32 `CommandLineToArgvW` quoting (`EscapeQuotedArgValue`, doubling trailing backslashes before closing quotes across `cfgDir`, `cacheDir`, URLs, and `--force-media-title`), inserted `--` end-of-options delimiters in `FormatYtdlpArgs`, `FormatMpvResolvedArgs`, and `FormatMpvFallbackArgs`, rejected partial/malicious multi-line `yt-dlp` stdout batches (`TryParseResolvedStreams`), and routed `LaunchCurrentInMpv` cleanly through tested handoff builders (`ExecuteMediaHandoff`).
  - Replaced Regex updater parsing with `JavaScriptSerializer`-based `TryParseLatestReleaseJson` verifying `https://github.com/.../releases/tag/...`.
- **Non-Circular Build Verification (`build_streamlite.ps1`):** Pinned `Microsoft.Web.WebView2 1.0.3240.44` `.nupkg` SHA-256 (`8A8841...`) + SHA-512 (`DD447D...`, matching NuGet catalog metadata) and verified Microsoft Corporation Authenticode signatures (`Status=Valid`) + exact SHA-256 checksums across all three `lib\net462` / `win-x64` WebView2 DLLs (`Core.dll`, `WinForms.dll`, `WebView2Loader.dll`).
- **Testing & Documentation Honesty:** Added `tests/StreamLiteTests.cs` + `tests/ArgSpy.cs` (`129` unit + real Win32 `CreateProcess` argv + CLI `--url`/redirect policy tests), local `.github/workflows/ci.yml` (`unverified on GitHub Actions until pushed`), `scripts/benchmark_streamlite_vs_edge.ps1`, clarified PnP `D3` sleep wording, and bundled `SECURITY.md` + `CHANGELOG.md` in release archives.

## [1.2.0] - 2026-12-26

Major playback automation, mini PiP windowing, and launchpad customization release.

- **Privacy-Preserving SponsorBlock Auto-Skip (`SponsorBlock = true`):** Computes the 4-hex SHA-256 prefix of the YouTube video ID locally via Web Crypto (`crypto.subtle`) and skips sponsor / self-promo / interaction segments seamlessly inside `WebView2` with an on-player toast indicator and live `SponsorBlock Skip` toggle in the controls menu.
- **Always-on-Top Mini PiP Mode (`F10` / `Ctrl+Shift+P` / `PiP` pill):** Snaps StreamLite into a compact `520x316` corner always-on-top mini-player with relaxed bounds, restoring previous geometry cleanly on exit.
- **Custom Launchpad Tiles (`launchpad.ini`):** Pin custom streaming URLs (Jellyfin, Plex, Crunchyroll, Kick, or regional DRM platforms) directly onto the Home Launchpad (`+ Add Stream`) with per-tile remove buttons and persistent local storage.
- **1-Click Built-In `mpv` + `yt-dlp` Installer:** Missing `mpv` now offers one-click automatic `winget` installation (`shinchiro.mpv` + `yt-dlp.yt-dlp`) and dynamically illuminates `▶ mpv` in place without restarting StreamLite.
- **On-Demand Update Check:** Added an `Updates` pill inside the controls popover querying GitHub `releases/latest` only when clicked.

## [1.1.1] - 2026-12-26

Reliability, process-cleanup, `mpv` handoff, and packaging manifest patch release.

- **WebView2 Child Process Sweep (`TerminateRemainingWvTree`):** Captures `CoreWebView2.BrowserProcessId` prior to disposal in `DisposeWebView()` and terminates lingering `msedgewebview2.exe` processes synchronously on app exit (and asynchronously on DRM engine switches), eliminating orphaned background processes.
- **Expanded Fast `▶ mpv` Stream Pre-Resolution:** Extends background `yt-dlp -g` URL extraction beyond `youtube.com` to `youtu.be` short links and `twitch.tv` streams so 1-click native playback starts fast across both platforms, and surfaces a clear warning dialog if `mpv` fails to spawn.
- **Snappier DRM Dock Teardown:** Trims synchronous close waits in `CloseDockedEdge()` (`6 x 35ms` + `140ms`) for faster shutdown and switching.
- **Synced Packaging & Studio Links:** Updated Scoop (`scoop/streamlite.json`) and WinGet (`packaging/winget/`) manifests to `v1.1.1` with current SHA-256 hashes and linked `README.md` cleanly to `getstreamlite.vercel.app`, `raidodex.vercel.app`, and `bit-lens-v1.vercel.app`.

## [1.1.0] - 2026-12-25

Major responsiveness, navigation, clean-shutdown, and faster `mpv` handoff update.

- **Full Foreground Responsiveness:** Removed startup `BelowNormal` / `EcoQoS` throttling, removed `--renderer-process-limit=2 --num-raster-threads=2` and `IntensiveWakeUpThrottling` from active `WebView2` / Docked Edge flags (keeping DXGI iGPU LUID pinning + `--disable-vulkan` `D3cold` protection intact), removed startup heap trimming stalls, and offloaded `GPU Engine` PDH + VCN polling to a background worker so opening menus and scrolling stay instant.
- **Topbar Home & Refresh Icon Buttons:** Added dedicated vector Home (`Ctrl+Home`) and Refresh (`F5` / `Ctrl+R`) icon buttons directly onto `CinemaBar` beside the crystal prism emblem, working in both `WebView2` and Docked Edge modes.
- **Faster Seamless `▶ mpv` Handoff:** Displays immediate `▶ loading` state while pre-resolving cached `yt-dlp` streams asynchronously in the background (keeping the web video responsive until the exact moment `mpv` opens, then sampling timestamp cleanly and launching `mpv` with shorter `demuxer-readahead-secs=5` and zero `ytdl_hook` cold-start stall).
- **Clean Launch & Full Close:** Always launches cleanly at the StreamLite Home Launchpad instead of reopening the last closed YouTube/Netflix tab, and cleans up orphaned `msedgewebview2` / docked `msedge` processes cleanly on exit.

## [1.0.1] - 2026-12-25

Reliable multi-layer ad-free engine update for `WebView2` playback across YouTube, Twitch, and open streaming sites.

- **YouTube Player JSON & SPA Ad-Slot Pruning:** Added `document_start` property traps (`ytInitialPlayerResponse`, `ytInitialData`), `/youtubei/v1/` `fetch` interception, and guarded `JSON.parse` sanitization to strip `adPlacements`, `playerAds`, `adSlots`, `adBreakHeartbeatParams`, `bkaEnforcementMessageViewModel`, and sponsored home/feed/Shorts `adSlotRenderer` cards before playback starts.
- **Event-Driven Instant Mute & Ad Fast-Skip:** Replaced sluggish 1.2s polling with a `MutationObserver` on `#movie_player` (`class`) plus `yt-navigate-finish` listeners that mute audio on millisecond zero, click skip buttons immediately, fast-seek unskippable video ads regardless of length, dismiss anti-adblock modals, and restore user mute + `1.0x` playback rate when real content resumes.
- **MIME-Safe Network Blocking & Popup Shield:** Expanded `AdUrlPatterns` (YouTube `/pagead/`, `/api/stats/ads`, `/ptracking`, `/get_midroll_`, plus programmatic video ad hosts), returned `200 OK` script/JSON stubs instead of error-inducing `204` responses, blocked ad/uninitiated `NewWindowRequested` popup hijacks, and wired live `ShieldOn` menu toggling via `__slSetShield`.
- **Twitch Ad Mute & Banner Hiding:** Automatically hides Twitch ad banners and mutes audio during stitched pre-roll/mid-roll ad breaks inside `WebView2`, restoring volume cleanly once real streams resume.

## [1.0.0] - 2026-12-24

Initial public release of **StreamLite**, an ultra-low-wattage dual-engine cinema shell for Windows 10/11 x64 (`MIT License`).

- **Bespoke Obsidian Chrome (`CinemaBar` & `ControlMenuForm`):**
  - Frameless `44 px` service-reactive title bar (`YouTube`, `Netflix`, `Prime`, `Hotstar`, `Twitch`), live `BAT W / AC` readout pill with hover dGPU + refresh details, and a clean floating capsule control menu (`···`).
  - Embedded multi-resolution crystal prism `.ico` / 64 px bar logo, `DWMWA_USE_IMMERSIVE_DARK_MODE`, Win11 rounded corners (`DWMWCP_ROUND`), and edge resize support.
- **Mutual-Exclusion Dual Engine:**
  - Runs embedded **WebView2** (`Microsoft.Web.WebView2`) for YouTube, Twitch, and open web pages, stripping ambient glow shaders (`#cinematics`), animated preview thumbnails, and known ad-network requests cleanly.
  - Automatically transitions DRM-protected platforms (`netflix.com`, `primevideo.com`, `hotstar.com`, `tv.apple.com`, `jiocinema.com`, `disneyplus.com`) into an isolated, chromeless `msedge.exe --app=` surface docked flush (`0 px` top gap via `GWL_HWNDPARENT` + `SetWinEventHook` without `SetParent` so `PlayReady SL3000` MPO video overlays stay intact) while completely disposing WebView2.
- **iGPU Routing & D3cold Protection:**
  - Enumerates DXGI integrated adapters (`AMD 0x1002` / `Intel 0x8086`) at startup to pass `--use-adapter-luid --disable-vulkan --use-angle=d3d11` alongside `UserGpuPreferences=1`.
  - Universalized PCI display class `CM_Get_DevNode_PropertyW` monitor reports discrete GPU `D3`/`D0!` sleep state or `UMA` without waking sleeping GPUs.
- **1-Click Native `mpv` Handoff:**
  - Detects `mpv`, `yt-dlp`, and `node` automatically (`PATH` / `WinGet` / local tools), pauses the web player at current timestamp, generates tuned `mpv.conf` (`hwdec=d3d11va`, `d3d11-flip=yes`, `profile=fast`, `dither=no`) + `input.conf`, and launches clean playback.
- **Built-In Diagnostics & Headless Verification:**
  - Added offline `https://diag.streamlite.local/home.html` and `lab.html` (PlayReady SL3000, HDCP `1.0`–`2.3`, Widevine, `MediaCapabilities` HW flags, HDR/P3, and UA client hints).
  - Added `--verify`, `--verify-dock`, `--dock-shot`, `--screenshot`, `--screenshot-menu`, `--home`, `--lab`, and `--url` CLI flags plus `scripts\bench_watts.ps1` and `scripts\Launch_Netflix_HWDRM.ps1`.
