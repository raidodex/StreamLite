# StreamLite v1.2.3 — Subprocess Reliability, GPU Lock & Mini PiP Fixes

**Release Date:** 2026-12-29  
**Repository:** https://github.com/raidodex/StreamLite  
**Website:** https://getstreamlite.vercel.app

## What Changed in v1.2.3

1. **`yt-dlp` Pre-Resolve Timeout & Process-Tree Cleanup (`StreamLiteSecurity.RunStdoutProcessWithTimeout`, `KillProcessTree`):**
   - Fixed synchronous `StandardOutput.ReadToEnd()` running before `WaitForExit(14000)` in `LaunchCurrentInMpv`, which could hang indefinitely and keep the `▶ mpv` pill stuck on `"▶ loading"`.
   - Now drains stdout/stderr asynchronously, enforces the `14000ms` timeout, terminates hung process trees via `taskkill.exe /T /F /PID` (`Kill()` fallback), and flushes stdout cleanly on exit.
2. **1-Click `winget` Pipe-Deadlock Fix (`InstallMpvAddonAsync`):**
   - Removed unused `RedirectStandardOutput` / `RedirectStandardError` flags that could deadlock `winget` once pipe buffers filled, added `null`-process and non-zero exit-code reporting, and terminates timed-out installer trees via `KillProcessTree`.
3. **GPU Decode Counter Synchronization (`ClearGpuCounters`):**
   - Wrapped `_gpuDecCounters` disposal and clearing in `lock (_gpuLock)` to match `SampleVideoDecodePctForPid`.
4. **Mini PiP → Docked Edge Transition Fix (`EnterDockedModeAsync`):**
   - Resets `_miniPip = false`, restores `TopMost = _prePipTopMost`, and preserves valid `_prePipBounds` as `_normalModeBounds` when switching directly from Mini PiP (`F10`) to a DRM Docked Edge service.

## Verification & Known Limitations

- **Unit, `ArgSpy.exe` & Subprocess Tests (`tests/StreamLiteTests.cs`):** `211 passed, 0 failed` (`csc /warn:4`, 0 warnings), including real-subprocess tests for timeout enforcement, stdout capture, non-zero exit codes, heavy stderr (>16 KB) drain without deadlock, and descendant process-tree termination.
- **Known Limitations:** Requires Microsoft Edge WebView2 Evergreen Runtime alongside the 3 bundled `1.0.3240.44` SDK DLLs. Browser EME capability checks do not guarantee PlayReady `SL3000`, `HDCP 2.2`, or `1080p`/`4K` streams. `StreamLite.exe` is unsigned; verify SHA-256 checksums against `SHA256SUMS.txt` or build from source via `build_streamlite.ps1`.

## Verified Assets & Checksums

| Artifact | Size | SHA-256 |
| :--- | :--- | :--- |
| `StreamLite-v1.2.3-win-x64.zip` | `541,036` bytes (`528.4 KB`) | `DA5C4D60D43CEC0E39E91A57ABA5EFAA5390FCD403B0966777A9144201435472` |
| `StreamLite.exe` | `364,544` bytes (`356.0 KB`) | `6293538B7BFCCD5330BE5D549413A971DE6D6883D6EFEBECBBFE36DB7C361DE0` |
