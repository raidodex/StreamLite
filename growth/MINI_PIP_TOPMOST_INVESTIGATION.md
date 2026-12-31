# StreamLite `v1.2.4` — Mini PiP (`F10`) Always-On-Top Z-Order Investigation

**Date Tested:** `2027-01-01`
**Host Environment:** Windows 11 x64 (`High Mandatory Level` / `IL=0x3000`, `1920×1080`, `125%` DPI), `StreamLite.exe v1.2.4.0` (`8B4C4B176731F0C7977D717CD4EC9A19CDD6732827E621F7139E1A37734B02F9`).
**Published `v1.2.4` Modified?** **No.** Investigation and proposed fix only — target for a separate patch release (`v1.2.5`) after broader testing.

---

## 1. Summary Verdict

**CONFIRMED BUG (reproducible on this Windows 11 desktop):** After pressing `F10` to enter Mini PiP in StreamLite `v1.2.4`, the window **does NOT receive `WS_EX_TOPMOST` (`0x00000008`)** and **drops behind Notepad** when Notepad is brought to the foreground.

---

## 2. Code Inspected

- **`StreamLiteForm.ToggleMiniPip()`** (`StreamLite.cs` lines 2914–2942):
  - Line 2925 sets WinForms `TopMost = true;`
  - Line 2928 assigns `Bounds = new Rectangle(...)`
  - Line 2940 calls `Native.ApplyModernWindowChrome(Handle, WindowState != FormWindowState.Maximized, Theme.Border);`
- **`ControlMenuForm`** (`StreamLite.cs` line 1607):
  - Also sets `TopMost = true;` in constructor.
- **`TogglePin`** (`StreamLite.cs` line 2535):
  - Flips WinForms `TopMost = !TopMost;`.
- No code in `StreamLite.cs` intercepts `WM_WINDOWPOSCHANGING` or strips `WS_EX_TOPMOST`.

---

## 3. Real Windows Desktop Test Results

### A. Baseline (`v1.2.4` unmodified) vs Foreground Notepad

1. Launched `StreamLite.exe --home` (`PID 13728`, `HWND 0xDF05A0`).
2. Before `F10`: `ex64 = 0x50000`, `WS_EX_TOPMOST = False`, `zVis = 10`.
3. Sent `F10` (`WM_SYSKEYDOWN`/`WM_SYSKEYUP` `0x79`) → window resized to Mini PiP `(1384, 728) 520×336`:
   - `ex64 = 0x50000`, **`WS_EX_TOPMOST = False`**, `zVis = 10`.
4. Opened `notepad.exe` (`HWND 0x3F0BEA`, `Still-Works.md - Notepad`), positioned `(1304, 648) 760×520` directly covering Mini PiP, and brought Notepad to foreground (`SetForegroundWindow` + `BringWindowToTop`).
5. Measured Z-order & hit-test:
   - `GetForegroundWindow()` = **Notepad (`0x3F0BEA`)**
   - `Notepad` `zVis = 13`
   - `StreamLite` `zVis = 18` (**behind Notepad!**)
   - `WindowFromPoint(1644, 896)` root = **`Notepad` (`0x3F0BEA`)**
   - **Mini PiP above Notepad? `False`.**

### B. Diagnostic Isolation

| Test Case | Before | Action | After (`GWL_EXSTYLE`) | `WS_EX_TOPMOST` Set? |
| :--- | :--- | :--- | :--- | :---: |
| `StreamLiteForm` (`v1.2.4`, post-`F10`) | `0x50000` | `TopMost = true` (WinForms) | `0x50000` | **No** |
| `StreamLiteForm` (`v1.2.4`, direct cross-proc) | `0x50000` | `SetWindowPos(h, HWND_TOPMOST, ..., 0x0013)` (`ok=True, err=0`) | `0x50000` | **No** |
| `StreamLiteForm` (copied & renamed `OtherName.exe`) | `0x50000` | `SetWindowPos(h, HWND_TOPMOST, ..., 0x0013)` (`ok=True, err=0`) | `0x50000` | **No** |
| `ControlMenuForm` (popup inside `StreamLite.exe`) | `0x10000` | `TopMost = true` + `SetWindowPos(h, HWND_TOPMOST, ..., 0x0013)` (`ok=True`) | `0x10000` | **No** |
| Minimal `csc.exe` borderless `Form` (no WebView2) | `0x50000` | `f.TopMost = true` (post-`Show()`) | `0x50008` | **Yes** |
| Minimal `winexe` borderless `Form` + DWM attrs | `0x50000` | `SetWindowPos(h, HWND_TOPMOST, ..., 0x0013)` | `0x50008` | **Yes** |
| Minimal WinForms `Form` with `TopMost=true` in ctor | `0x50100` | `f1.Show(); f2.Activate();` | `0x50100` | **No** |
| Minimal WinForms `Form` with `CreateParams.ExStyle \|= 0x8` | — | `f3.Show(); f2.Activate();` | `0x50008` | **Yes** |
| **`StreamLiteForm` (`v1.2.4`, post-`F10`)** | `0x50000` | **`SetWindowPos(h, HWND_NOTOPMOST)` → `SetWindowPos(h, HWND_TOPMOST)` (`0x0013`)** | **`0x50008`** | **Yes** |

*Note:* We have **not** yet isolated the exact Windows 11 / WinForms / WebView2 internal cause explaining why a direct `SetWindowPos(HWND_TOPMOST)` silently returned `TRUE` without setting `0x8` on `StreamLite.exe` HWNDs while succeeding on a fresh WebView2-free `csc.exe` window. What is proven experimentally is that cycling **`HWND_NOTOPMOST` → `HWND_TOPMOST`** consistently sets `0x8`.

### C. Verification of the `HWND_NOTOPMOST → HWND_TOPMOST` Cycle vs Foreground Notepad

Using the exact same `StreamLite.exe v1.2.4` + `F10` Mini PiP + overlapping foreground Notepad scenario:

- After `HWND_NOTOPMOST` → `HWND_TOPMOST` (`SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE`): `ex = 0x50008`, `topmost = True`, `zVis = 5`.
- Brought Notepad to foreground (`GetForegroundWindow() == Notepad`: **`True`**):
  - `StreamLite`: `ex = 0x50008`, **`zVis = 5`**
  - `Notepad`: **`zVis = 19`**
  - **`StreamLite` above Notepad? `True`.**
  - `WindowFromPoint(1644, 896)` root = **`StreamLite · StreamLite` (`0xA3070A`)**.

---

## 4. Minimal Fix Proposal (For Future `v1.2.5` Patch — Do Not Alter `v1.2.4`)

1. Add a small helper in `Native` (`StreamLite.cs` and `StreamLite-Store/StreamLite.cs`):
   ```csharp
   public static bool SetTopMost(IntPtr hwnd, bool on)
   {
       const uint flags = SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE;
       if (on)
       {
           SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, flags);
           if ((GetWindowLongPtr(hwnd, GWL_EXSTYLE).ToInt64() & 0x8L) == 0)
           {
               // Fallback for Windows 11 silent no-op on direct HWND_TOPMOST transitions.
               SetWindowPos(hwnd, HWND_NOTOPMOST, 0, 0, 0, 0, flags);
               SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, flags);
           }
           return (GetWindowLongPtr(hwnd, GWL_EXSTYLE).ToInt64() & 0x8L) != 0;
       }
       SetWindowPos(hwnd, HWND_NOTOPMOST, 0, 0, 0, 0, flags);
       return (GetWindowLongPtr(hwnd, GWL_EXSTYLE).ToInt64() & 0x8L) == 0;
   }
   ```
   *(Double-check `GWL_EXSTYLE = -20` and `GetWindowLongPtr` P/Invoke 32/64-bit wrapper before implementing.)*
2. Call `Native.SetTopMost(Handle, true);` **after** `Bounds = ...;` and `Native.ApplyModernWindowChrome(...)` in `ToggleMiniPip()` (and `Native.SetTopMost(Handle, _prePipTopMost);` on exit), in `TogglePin`, and in `ControlMenuForm.OnShown`.
3. Add a live desktop Z-order regression check (overlapping Notepad / ordinary window) to release verification for both **portable** and **MSIX `STORE_BUILD`**.
4. Wait for pilot tester reports from `FIRST_10_USERS_PILOT.md` before cutting `v1.2.5`, so any other `P1` usability issue can be triaged alongside it (avoiding unnecessary churn).
