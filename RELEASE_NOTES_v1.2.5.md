# StreamLite v1.2.5 — Mini PiP Always-on-Top Z-Order Fix

**Release Date:** 2027-01-01
**Channel:** Portable ZIP / Scoop (unsigned; release candidate prepared locally — not yet tagged/published) & Microsoft Store MSIX (`9PLT2DMBKMH5`; Store still distributes **`v1.2.3`** pending certification)
**Runtime Prerequisite:** Microsoft Edge WebView2 Evergreen Runtime (Windows 10 build 19041+ / Windows 11 x64)

## What's Fixed in v1.2.5

- **Mini PiP (`F10`) Always-on-Top Z-Order (`Native.SetTopMost`, `Native.IsTopMost`):** Fixed a confirmed Windows 11 defect where pressing `F10` for Mini PiP left `WS_EX_TOPMOST` unset (`0x50000`) and let foreground Notepad rise above Mini PiP. A direct `SetWindowPos(HWND_TOPMOST)` call could return `TRUE` without setting bit `0x8`.
  - Validates `hWnd != IntPtr.Zero && IsWindow(hWnd)`, uses `SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE` (no movement, resize, or focus stealing), makes repeated calls idempotent, transitions via `HWND_NOTOPMOST → HWND_TOPMOST`, and verifies `GWL_EXSTYLE & WS_EX_TOPMOST` readback via 32/64-bit safe `GetWindowLongPtr`.
  - Clears `WS_EX_TOPMOST` cleanly on Mini PiP exit (`_prePipTopMost`) and Mini PiP → Docked Edge transitions so normal mode is never permanently topmost.
  - Preserves topmost status on `Minimize`/`Maximize` restore while in Mini PiP (`Resize` guard), `TogglePin`, `OpenMenu()`, and `ControlMenuForm.OnVisibleChanged` (skipping `HWND_NOTOPMOST` on hide while an owned Mini PiP window is active and topmost, preventing owner demotion).
- **Includes All `v1.2.4` Improvements (Both Portable & Store):** Responsive `400–520 px` Mini PiP `CinemaBar` layout (zero overlap) and custom Launchpad vertical scrolling (`overflow-y:auto`).

## Verification Summary

- Portable unit + `ArgSpy.exe` + subprocess + Z-order regression suite: **`251 passed, 0 failed`**
- `STORE_BUILD` unit + `DataRoot` + missing-WebView2 + `ArgSpy.exe` + Z-order regression suite: **`276 passed, 0 failed`**
- Store-source portable-parity suite: **`252 passed, 0 failed`**
- Debug builds (`/debug+ /optimize- /warn:4`): passed for both Portable and `STORE_BUILD`.
- Real **unlocked** Windows 11 Z-order + focus tests (Portable & `STORE_BUILD` vs foreground `notepad.exe`):
  - Initial normal mode: `ex=0x50000`, `top=False`.
  - `F10` Mini PiP vs FG Notepad: `ex=0x50008`, `top=True`, `zSL=5 < zNP=7` (Store `zNP=14`), `FGisNP=True`, `FocusInNP=True` (`GetGUIThreadInfo`), `WindowFromPoint` `GA_ROOT == StreamLite` (raw child `Chrome_RenderWidgetHostHWND`).
  - Exit `F10` Mini PiP: `ex=0x50000`, `top=False`, `zSL=7 > zNP=6`, `FGisNP=True`, `FocusInNP=True`, `WindowFromPoint` `GA_ROOT == Notepad` (`RichEditD2DPT`).
  - Reopen `F10`, Controls Menu open (`popEx=0x10008`, `popTop=True`, `zPop=5 < zSL=6`, `slTop=True`) and auto-hidden on Notepad focus (`popVis=False`, `slTop=True`, `zSL=5 < zNP=7`, `FGisNP=True`), Minimize/Restore, Maximize/Restore, Refresh, and Home all kept `ex=0x50008`, `top=True`, `FGisNP=True`, `FocusInNP=True`, `WFP_rootIsSL=True`.
  - Close & Reopen: exited cleanly (`ExitCode=0`), reopened normal (`ex=0x50000`, `top=False`).

## Portable Release Assets & SHA-256 Checksums

| File | Size | SHA-256 |
| :--- | :--- | :--- |
| `StreamLite-v1.2.5-win-x64.zip` | `545,276` bytes (`532.5 KB`) | `7DEDBF2DD73325B359573A148AD6629F83B4276C7ED70F95CE33686FC553F29C` |
| `StreamLite.exe` | `369,664` bytes (`361.0 KB`) | `BE0C056C7875F9E7F5912969D96E696411C3626D4FC763CE412974556F93FB35` |

## Notes & Known Limitations

- The portable EXE size (`361.0 KB`) is **not** total installed disk size or RAM usage; WebView2 Evergreen Runtime runs multi-process Chromium.
- Portable downloads are unsigned and may trigger Windows Defender SmartScreen warnings; verify SHA-256 checksums above or install from the Microsoft Store (`https://apps.microsoft.com/detail/9PLT2DMBKMH5`, currently serving `v1.2.3`).
- SponsorBlock (`sponsor.ajay.app`, 4-hex SHA-256 prefix) is enabled by default on YouTube and can be toggled off anytime in Controls (`···`).
- **`F10` WebView2 focus caveat:** When keyboard focus is inside WebView2, `F10` may be handled by the webpage or Windows menu instead of `Form.KeyDown`; clicking the title bar or `···` → `PiP` always toggles Mini PiP.
- **Custom WinForms control accessibility:** `CinemaBar` and `MenuRow` are custom-painted controls lacking full `TabStop` / keyboard focus rings / Narrator UIA exposure.
- **Not yet tested on this build machine:** In-place Microsoft Store upgrade (`1.2.3.0` → `1.2.5.0`), clean Windows machine without WebView2 Evergreen Runtime, Windows 10 desktop Z-order spot-check, literal typing of characters into Notepad while Mini PiP runs, and WACK (`appcert.exe` not installed).