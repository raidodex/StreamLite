---
title: "Why I Built a Single-File Windows Shell Just for Streaming Sites (and What I Got Wrong)"
published: false
description: "Engineering lessons from shipping StreamLite — a single-file C# WinForms + WebView2 streaming shell — including Win32 window docking without SetParent, origin checks, subprocess deadlocks, and Microsoft Store MSIX isolation."
tags: windows, csharp, opensource, webdev
---

> **Author note before publishing (DEV.to guidelines):**
> - Confirm whether you want to publish this article alongside or separate from the existing draft in `Documents/RaidoDex/Dev.to Articles/6/One-Video.md` ("One Video. Why So Many Browser Processes?"). That draft explains browser multi-process overhead to users; **this draft** is the founder/developer engineering story behind StreamLite.
> - Per DEV.to guidelines, add an accurate AI-assistance disclosure line at publication time if AI tools helped draft or edit the post.
> - **Status:** Prepared awaiting approval — NOT published.

---

Every time I sat down on my laptop to watch one video, opening my regular browser restored yesterday's entire life: dashboards, email, pull requests, docs, and extensions I didn't need for twenty minutes of YouTube.

I didn't want to write another Chromium fork. I just wanted a separate, clean Windows window for streaming sites that always started on a simple Launchpad and stayed out of the way of my work browser.

That turned into **[StreamLite](https://github.com/raidodex/StreamLite)** — a free, MIT-licensed Windows app written in a single C# source file (`StreamLite.cs`), compiled directly with the `.NET Framework 4.x` `csc.exe` compiler that already ships with Windows.

It's published on **GitHub Releases** & **Scoop** (`v1.2.4` portable) as well as the **Microsoft Store** (currently `v1.2.3` pending `v1.2.4` certification). Along the way, I ran into more Windows edge cases and honesty lessons than I expected. Here's what actually mattered.

![StreamLite Custom Launchpad with built-in and pinned streaming tiles](https://getstreamlite.vercel.app/assets/shots/launchpad-custom.png)

---

## 1. Keeping the stack intentionally small

There's no Electron runtime bundled inside the app, no Visual Studio `.sln`, and no custom installer wizard. StreamLite compiles from `StreamLite.cs` plus three Microsoft-signed, hash-pinned `Microsoft.Web.WebView2 1.0.3240.44` SDK DLLs via one PowerShell script (`build_streamlite.ps1`).

On disk, the `v1.2.4` portable executable is `360.0 KB` (`368,640` bytes). That number is fun to look at, and it's also the easiest claim to make *misleadingly* — because StreamLite relies on the system **Microsoft Edge WebView2 Evergreen Runtime**, which is a full multi-process Chromium engine. The app's EXE size is **not** total installed disk size or memory use. The real practical win is leaving your everyday browsing session and extensions closed, and starting clean on a Launchpad every time.

---

## 2. Docking Edge without breaking it (`GWL_HWNDPARENT` instead of `SetParent`)

One early design choice was what to do about protected DRM sites like Netflix, Prime Video, Hotstar, and Apple TV+. Instead of trying to hack DRM APIs or keep two browser engines running side by side, StreamLite disposes its embedded `WebView2` control completely and spawns an isolated, chromeless `msedge.exe --app=` window directly beneath its `44 px` top bar.

If you've done Win32 desktop work, the tempting shortcut is `SetParent()`. In practice, reparenting a modern Chromium/Edge HWND across processes can interfere with window composition, resizing, and video overlays.

Using **`GWL_HWNDPARENT`** (window ownership) plus **`SetWinEventHook`** (`EVENT_OBJECT_LOCATIONCHANGE`, `FOREGROUND`, `MINIMIZE`) and `DWMWA_EXTENDED_FRAME_BOUNDS` kept Edge as a proper top-level window while tracking StreamLite's `44 px` bar with a `0 px` top gap — and zero `SetParent` hacks.

![StreamLite 44 px bar docked flush above an isolated Apple TV+ Edge window](https://getstreamlite.vercel.app/assets/shots/docked-edge.png)

---

## 3. Security bugs you only think of once you allow custom sites

Adding custom Launchpad tiles (`+ Add Stream`) and optional `mpv` / `yt-dlp` handoff sounded simple until I audited what happens with untrusted input:

- **WebMessage origin validation:** My first version checked `raw.Contains(...)` on messages from WebView2. That's fragile. I replaced it with exact URI normalization (`IsExactTrustedUri` checking scheme, IDN host, effective port, exact path `/home.html`, no credentials, no query/fragment) and strict JSON object parsing before allowing `addSite` or `removeSite` mutations to `launchpad.ini`.
- **Win32 `CommandLineToArgvW` quoting & subprocess hangs:** Launching `yt-dlp` and `mpv` meant doubling trailing backslashes before closing quotes, adding `--` end-of-options delimiters, validating resolved stream URLs strictly, and catching a classic .NET bug: calling `StandardOutput.ReadToEnd()` *before* `WaitForExit(14000)` can deadlock permanently on a full stderr pipe. Draining both streams asynchronously and killing hung descendant trees via `taskkill.exe /T /F /PID` fixed it — and now `tests/StreamLiteTests.cs` tests it with real subprocesses and an `ArgSpy.exe` harness (`238` portable / `263` `STORE_BUILD` passing assertions).

---

## 4. Packaging for the Microsoft Store taught me to separate concerns

Shipping the portable GitHub ZIP was straightforward. Packaging the exact same codebase as an MSIX app for the Microsoft Store forced cleaner boundaries:

- **Storage isolation:** Portable builds store data in `%LOCALAPPDATA%\StreamLite\`. In the Store build (`STORE_BUILD`), `GetCurrentPackageFamilyName` routes every write path into `%LOCALAPPDATA%\Packages\<PFN>\LocalState\` so uninstalling removes everything cleanly and never collides with an existing portable install.
- **No self-updater, no auto-`winget`, no global GPU registry edits:** Store updates handle patching, optional `mpv` / `yt-dlp` are clearly user-installed, and GPU routing stays runtime-only (`--use-adapter-luid`) instead of touching `HKCU\...\UserGpuPreferences`.
- **Missing-runtime recovery:** Even though Windows 11 ships WebView2 Evergreen, some Windows 10 PCs don't have it. Showing a clear in-window screen with a direct Microsoft download link beats crashing into a blank frame.

---

## 5. Cutting back overstated claims

Early documentation leaned too hard into hardware jargon ("PlayReady SL3000", "D3cold", "ad-free"). Reviewing the actual runtime behavior forced a reality check:

- Local `requestMediaKeySystemAccess` checks only prove a browser *interface* exists — not that a streaming service will serve `SL3000`, `HDCP 2.2`, or `4K`.
- Windows PnP `D3` status (`DEVPKEY_Device_PowerData`) doesn't distinguish `D3hot` from `D3cold` or prove `0 W` power draw.
- SponsorBlock (`sponsor.ajay.app`) sends a 4-hex SHA-256 prefix bucket over HTTPS, which is enabled by default on YouTube — so users deserve an honest disclosure and a one-click off switch right in the Controls menu.

Testing a real 6-tile Launchpad and pressing `F10` for Mini PiP also caught obvious UX bugs unit tests miss: the `520 px` Mini PiP bar overlapped the service tabs (`YouTube/Netflix/Prime/Hotstar/Twitch`) right on top of the `AC` and `···` buttons, and `overflow:hidden` clipped the Launchpad once you pinned more than five custom sites. Both shipped in portable `v1.2.4` (responsive down to `400 px`). And during pre-pilot Windows 11 desktop testing, we caught a third real issue: direct `SetWindowPos(HWND_TOPMOST)` silently returned `TRUE` without setting `WS_EX_TOPMOST`, letting Notepad rise over Mini PiP (cycling `HWND_NOTOPMOST → HWND_TOPMOST` fixes it; queued for `v1.2.5`).

---

## What I'd love feedback on

If you watch YouTube, Twitch, Plex, Jellyfin, or protected streams on Windows 10/11, I'd genuinely appreciate trying it and telling me where it falls short:

- **Portable `v1.2.4` (latest, unsigned ZIP / Scoop):** [v1.2.4 Release on GitHub](https://github.com/raidodex/StreamLite/releases/tag/v1.2.4)
- **Microsoft Store (currently `v1.2.3`, `v1.2.4` pending review):** [StreamLite on Microsoft Store](https://apps.microsoft.com/detail/9PLT2DMBKMH5) (free)
- **5-Minute Tester Guide:** [TESTER_QUICKSTART.md](https://github.com/raidodex/StreamLite/blob/main/growth/TESTER_QUICKSTART.md)
- **Website & Compatibility/Privacy Docs:** [getstreamlite.vercel.app](https://getstreamlite.vercel.app)

If something breaks, opening an issue with the **Store vs portable** dropdown helps a lot. And if there's a keyboard shortcut, custom tile workflow, or compatibility quirk you care about, tell me in the comments.
