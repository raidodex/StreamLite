# StreamLite v1.2.4 — Mini PiP Narrow-Bar Fix & Launchpad Scrolling

**Release Date:** 2027-01-01
**Channel:** Portable ZIP / Scoop (unsigned) & Microsoft Store MSIX (`9PLT2DMBKMH5`, separate Partner Center submission)
**Runtime Prerequisite:** Microsoft Edge WebView2 Evergreen Runtime (Windows 10 build 19041+ / Windows 11 x64)

## What's Fixed in v1.2.4

- **Mini PiP (`F10`) Narrow-Bar Overlap Fix (`CinemaBar.ShouldShowServiceCapsule`):** At compact Mini PiP widths (`520×336` and any bar where available capsule span falls below `258 px`), StreamLite now hides the 5-tab service capsule and guards the ambient glow wash. The `StreamLite` brand button, `Home`, `Reload`, optional `▶ mpv`, `AC`/wattage pill, `···` Controls menu, and window controls remain visible and non-overlapping.
- **Custom Launchpad Vertical Scrolling (`BuiltInHomeHtml`):** Switched the Launchpad page from `overflow:hidden` to `overflow-x:hidden;overflow-y:auto` with subtle dark scrollbar styling, preventing 6, 9, 12+ pinned custom streaming tiles or shorter windows from clipping cards or the bottom shortcut bar.
- **Updated Launchpad Shortcut Footer:** Lists **`F5 Reload`** and **`F10 Mini PiP (Esc exits)`** alongside `Controls & 60 Hz toggle`, `F11 Fullscreen`, `Ctrl+L Open URL`, and `Ctrl+M Mute`.
- **Store & Portable Parity:** Both the portable build and the `STORE_BUILD` MSIX package (`RaidoDex.StreamLite_1x327pxa35fs2`) include both usability fixes while preserving strict `LocalState` isolation, opt-out SponsorBlock (`sponsor.ajay.app`), optional `mpv` handoff, and existing origin/CLI/subprocess security checks.

## Verification Summary

- Portable unit + `ArgSpy.exe` + subprocess suite: **`231 passed, 0 failed`**
- `STORE_BUILD` unit + `DataRoot` + missing-WebView2 + `ArgSpy.exe` suite: **`256 passed, 0 failed`**
- Store-source portable-parity suite: **`232 passed, 0 failed`**
- Live `WindowsApps` MSIX smoke (`RaidoDex.StreamLite_1x327pxa35fs2`): `--home --verify`, `--lab --verify`, `--verify-dock` (`TopGap=0px`, `WVDisposed=True`, `SelfWS=13.2MB`), `LocalState` isolation & clean uninstall verified, `%LOCALAPPDATA%\StreamLite\settings.ini` untouched.

## Portable Release Assets & SHA-256 Checksums

| File | Size | SHA-256 |
| :--- | :--- | :--- |
| `StreamLite-v1.2.4-win-x64.zip` | `543,786` bytes (`531.0 KB`) | `7A5515C2CFBFAC7A4A6B1215A7F2F595953C4CF1929B10D4C6C05595EBF418BB` |
| `StreamLite.exe` | `368,128` bytes (`359.5 KB`) | `224BA42CEC661E28A59CCCDD5264F58CFB0F162EBD4D710ED2B62C12CDCD2E3C` |

Verify locally in PowerShell:
```powershell
Get-FileHash .\StreamLite-v1.2.4-win-x64.zip -Algorithm SHA256
Get-FileHash .\StreamLite.exe -Algorithm SHA256
```

## Notes & Known Limitations

- The portable EXE size (`359.5 KB`) is **not** total installed disk size or RAM usage; WebView2 Evergreen Runtime runs multi-process Chromium.
- Portable downloads are unsigned and may trigger Windows Defender SmartScreen warnings; verify SHA-256 checksums above or install from the **Microsoft Store** (`https://apps.microsoft.com/detail/9PLT2DMBKMH5`).
- SponsorBlock (`sponsor.ajay.app`, 4-hex SHA-256 prefix) is enabled by default on YouTube and can be toggled off anytime in Controls (`···`).
- Resizing Mini PiP below `~460 px` (toward WinForms `MinimumSize` `400 px`) can still crowd the `Refresh` / `mpv` / `AC` controls; the default `520×336` Mini PiP size is clean with zero overlap.
- When keyboard focus is inside WebView2, `F10` may be handled by the webpage/system menu; clicking the title bar or using `···` → `PiP` always toggles Mini PiP.
