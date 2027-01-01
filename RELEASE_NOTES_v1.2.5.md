# StreamLite v1.2.5 — Mini PiP Always-on-Top Z-Order Fix

**Release Date:** 2027-01-01
**Channel:** Portable ZIP / Scoop (unsigned; release candidate prepared locally — not yet tagged/published) & Microsoft Store MSIX (`9PLT2DMBKMH5`; Store still distributes **`v1.2.3`** pending certification)
**Runtime Prerequisite:** Microsoft Edge WebView2 Evergreen Runtime (Windows 10 build 19041+ / Windows 11 x64)

## What's Fixed in v1.2.5

- **Mini PiP (`F10`) Always-on-Top Z-Order (`Native.SetTopMost`, `Native.IsTopMost`):** Fixed a confirmed Windows 11 defect where pressing `F10` for Mini PiP left `WS_EX_TOPMOST` unset (`0x50000`) and let foreground Notepad rise above Mini PiP. A direct `SetWindowPos(HWND_TOPMOST)` call could return `TRUE` without setting bit `0x8`.
  - Validates `hWnd != IntPtr.Zero && IsWindow(hWnd)` and uses `SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE` (no movement, resize, or focus stealing).
  - Reads back `GWL_EXSTYLE & WS_EX_TOPMOST` via 32/64-bit safe `GetWindowLongPtr`, and cycles `HWND_NOTOPMOST → HWND_TOPMOST` if a direct transition fails to apply `WS_EX_TOPMOST`.
  - Clears `WS_EX_TOPMOST` cleanly on Mini PiP exit (`_prePipTopMost`) and Mini PiP → Docked Edge transitions so normal mode is never permanently topmost.
  - Preserves topmost status on `Minimize`/`Maximize` restore while in Mini PiP (`Resize` guard), `TogglePin`, `OpenMenu()`, and `ControlMenuForm.OnVisibleChanged`.
- **Includes All `v1.2.4` Improvements (Both Portable & Store):** Responsive `400–520 px` Mini PiP `CinemaBar` layout (zero overlap) and custom Launchpad vertical scrolling (`overflow-y:auto`).

## Verification Summary

- Portable unit + `ArgSpy.exe` + subprocess + Z-order regression suite: **`248 passed, 0 failed`**
- `STORE_BUILD` unit + `DataRoot` + missing-WebView2 + `ArgSpy.exe` + Z-order regression suite: **`273 passed, 0 failed`**
- Store-source portable-parity suite: **`249 passed, 0 failed`**
- Live Windows 11 Z-order checks (Portable & `STORE_BUILD` vs Notepad): confirmed `top=False` initially, `top=True` (`zSL=5 < zNP=7`) on `F10` Mini PiP, `top=False` on exit, `popTop=True` (`zPop=5 < zSL=6 < zNP=8`) with Controls Menu open, and `top=True` retained across Minimize/Restore, Maximize/Restore, Refresh, and Home navigation.
- *Locked-desktop disclosure:* Because the Windows Default Lock Screen engaged during the final `v1.2.5` live run, `SetForegroundWindow(Notepad)` and `WindowFromPoint` hit the OS Lock Screen instead of an unlocked desktop; unlocked foreground Notepad + `WindowFromPoint == StreamLite` should be spot-checked once unlocked. (Earlier unlocked `v1.2.4` verification with the identical `HWND_NOTOPMOST → HWND_TOPMOST` sequence confirmed `FG is Notepad? True`, `zSL=5 < zNP=19`, `WindowFromPoint == StreamLite · StreamLite`.)

## Portable Release Assets & SHA-256 Checksums

| File | Size | SHA-256 |
| :--- | :--- | :--- |
| `StreamLite-v1.2.5-win-x64.zip` | `545,100` bytes (`532.3 KB`) | `C386265C2F8E67878A5B808C81F2FCF89E7C57BE2EEF84877510FD5D1BF6FC0B` |
| `StreamLite.exe` | `369,664` bytes (`361.0 KB`) | `4516EC14B4363E74D201FC6776F072750269A25C8582854F8F09D51857F4E5BD` |

## Notes & Known Limitations

- The portable EXE size (`361.0 KB`) is **not** total installed disk size or RAM usage; WebView2 Evergreen Runtime runs multi-process Chromium.
- Portable downloads are unsigned and may trigger Windows Defender SmartScreen warnings; verify SHA-256 checksums above or install from the Microsoft Store (`https://apps.microsoft.com/detail/9PLT2DMBKMH5`, currently serving `v1.2.3`).
- SponsorBlock (`sponsor.ajay.app`, 4-hex SHA-256 prefix) is enabled by default on YouTube and can be toggled off anytime in Controls (`···`).
- **`F10` WebView2 focus caveat:** When keyboard focus is inside WebView2, `F10` may be handled by the webpage or Windows menu instead of `Form.KeyDown`; clicking the title bar or `···` → `PiP` always toggles Mini PiP.
- **Custom WinForms control accessibility:** `CinemaBar` and `MenuRow` are custom-painted controls lacking full `TabStop` / keyboard focus rings / Narrator UIA exposure.
- **Not yet tested on this build machine:** Unlocked-desktop `v1.2.5` final spot-check, in-place Microsoft Store upgrade (`1.2.3.0` → `1.2.5.0`), clean Windows machine without WebView2 Evergreen Runtime, and WACK (`appcert.exe` not installed).