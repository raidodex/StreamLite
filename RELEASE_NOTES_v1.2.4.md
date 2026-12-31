# StreamLite v1.2.4 — Responsive Mini PiP Title Bar & Launchpad Scrolling

**Release Date:** 2027-01-01
**Channel:** Portable ZIP / Scoop (unsigned) & Microsoft Store MSIX (`9PLT2DMBKMH5`, separate Partner Center submission)
**Runtime Prerequisite:** Microsoft Edge WebView2 Evergreen Runtime (Windows 10 build 19041+ / Windows 11 x64)

## What's Fixed in v1.2.4

- **Mini PiP (`F10`) Responsive Title Bar (`400–520 px`, `CinemaBar`):** Collapses the 5-tab service capsule (and guards the ambient glow wash) whenever available span falls below `258 px`, drops the `"StreamLite"` wordmark to a centered clickable prism icon below `~490 px`, and compacts `▶ mpv` / `▶ loading` to `▶` / `…` (`34 px`) when tight. `Home`, `Refresh`, `mpv`, `AC`/wattage, `···` Controls, `Minimize`, `Maximize/Restore`, and `Close` remain visible with zero overlap across the entire `400–520 px` supported Mini PiP range (even under `"14.2 W"` + `MpvBusy`) while preserving the full default `520 px` appearance.
- **Custom Launchpad Vertical Scrolling (`BuiltInHomeHtml`):** Switched the Launchpad page from `overflow:hidden` to `overflow-x:hidden;overflow-y:auto` with subtle dark scrollbar styling, preventing 6, 9, 12+ pinned custom streaming tiles or shorter windows from clipping cards or the bottom shortcut bar.
- **Updated Launchpad Shortcut Footer:** Lists **`F5 Reload`** and **`F10 Mini PiP (Esc exits)`** alongside `Controls & 60 Hz toggle`, `F11 Fullscreen`, `Ctrl+L Open URL`, and `Ctrl+M Mute`.
- **Store & Portable Parity:** Both the portable build and the `STORE_BUILD` MSIX package (`RaidoDex.StreamLite_1x327pxa35fs2`) include both usability fixes while preserving strict `LocalState` isolation, opt-out SponsorBlock (`sponsor.ajay.app`), optional `mpv` handoff, and existing origin/CLI/subprocess security checks.

## Verification Summary

- Portable unit + `ArgSpy.exe` + subprocess suite: **`238 passed, 0 failed`**
- `STORE_BUILD` unit + `DataRoot` + missing-WebView2 + `ArgSpy.exe` suite: **`263 passed, 0 failed`**
- Store-source portable-parity suite: **`239 passed, 0 failed`**
- Responsive `CinemaBar` matrix verified at `400`, `420`, `440`, `460`, `480`, and `520 px` (with and without `mpv`, plus `400 px` `"14.2 W" + MpvBusy` stress case and `520 px` default-layout preservation) via both automated bounds/pairwise-intersection tests and `DrawToBitmap` visual inspection of the compiled control.
- Earlier `WindowsApps` sideload check verified `RaidoDex.StreamLite_1x327pxa35fs2` (`--home --verify`, `--lab --verify`, `--verify-dock` `TopGap=0px`, `WVDisposed=True`, `LocalState` isolation & clean uninstall, portable `%LOCALAPPDATA%\StreamLite\settings.ini` untouched).

## Portable Release Assets & SHA-256 Checksums

| File | Size | SHA-256 |
| :--- | :--- | :--- |
| `StreamLite-v1.2.4-win-x64.zip` | `544,125` bytes (`531.4 KB`) | `9729911B86D22F0B94A49D2A7DC3B8F2C3DD6B82BBE29F8F89B069069E498555` |
| `StreamLite.exe` | `368,640` bytes (`360.0 KB`) | `8B4C4B176731F0C7977D717CD4EC9A19CDD6732827E621F7139E1A37734B02F9` |

Verify locally in PowerShell:
```powershell
Get-FileHash .\StreamLite-v1.2.4-win-x64.zip -Algorithm SHA256
Get-FileHash .\StreamLite.exe -Algorithm SHA256
```

## Notes & Known Limitations

- The portable EXE size (`360.0 KB`) is **not** total installed disk size or RAM usage; WebView2 Evergreen Runtime runs multi-process Chromium.
- Portable downloads are unsigned and may trigger Windows Defender SmartScreen warnings; verify SHA-256 checksums above or install from the **Microsoft Store** (`https://apps.microsoft.com/detail/9PLT2DMBKMH5`).
- SponsorBlock (`sponsor.ajay.app`, 4-hex SHA-256 prefix) is enabled by default on YouTube and can be toggled off anytime in Controls (`···`).
- **`F10` WebView2 focus caveat:** When keyboard focus is inside WebView2, `F10` may be handled by the webpage or Windows menu instead of `Form.KeyDown`; clicking the title bar or `···` → `PiP` always toggles Mini PiP.
- **Custom WinForms control accessibility:** `CinemaBar` and `MenuRow` are custom-painted controls lacking full `TabStop` / keyboard focus rings / Narrator UIA exposure.
- **Not yet tested on this build machine:** In-place Microsoft Store upgrade (`1.2.3.0` → `1.2.4.0`), clean Windows machine without WebView2 Evergreen Runtime, and Windows App Certification Kit (`appcert.exe` / WACK not installed).
