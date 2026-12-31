# StreamLite — 5-Minute First-Use Tester Guide (`v1.2.4` Portable)

Thanks for trying StreamLite! This quick walkthrough takes about **5 minutes** on Windows 10 or Windows 11 (64-bit). No coding tools, accounts, or personal logins are required — you can test YouTube signed out.

> **Which version is this guide for?**
> - **Recommended for this pilot:** **Portable `v1.2.4`** (includes the latest Launchpad scrolling and narrow Mini PiP layout fixes).
> - **Prefer the Microsoft Store?** StreamLite is also on the [Microsoft Store (`9PLT2DMBKMH5`)](https://apps.microsoft.com/detail/9PLT2DMBKMH5), currently serving **`v1.2.3`** while `v1.2.4` waits for Store certification. Store updates automatically and keeps data inside MSIX package storage; Portable uses `%LOCALAPPDATA%\StreamLite\`.

---

## Before You Start (Quick Requirements)

- **Windows 10 (build 19041+) or Windows 11, 64-bit (x64).**
- **Microsoft Edge WebView2 Evergreen Runtime:** Already built into Windows 11 and most updated Windows 10 PCs. If StreamLite says WebView2 is missing, install Microsoft's official runtime from [developer.microsoft.com/en-us/microsoft-edge/webview2](https://developer.microsoft.com/en-us/microsoft-edge/webview2/).
- **Honest note on size & DRM:** The `StreamLite.exe` file itself is `360 KB`, **not** total RAM usage — WebView2 runs Chromium processes underneath. StreamLite is **not** a streaming service and does not bypass DRM; video quality (e.g., HD/4K) depends on the site, your plan, GPU driver, and display.
- **Privacy rule for testing:** **Never** send us passwords, cookies, screenshots showing your account/emails, or private URLs.

---

## Step 1 — Download Portable `v1.2.4` (30 sec)

Download the official ZIP from GitHub Releases:

- **Direct ZIP:** https://github.com/raidodex/StreamLite/releases/download/v1.2.4/StreamLite-v1.2.4-win-x64.zip
- **Release Page (notes + checksums):** https://github.com/raidodex/StreamLite/releases/tag/v1.2.4

*(Optional, if you like checking hashes:)*
- File: `StreamLite-v1.2.4-win-x64.zip` (`544,125` bytes / `531.4 KB`)
- Expected SHA-256: `9729911B86D22F0B94A49D2A7DC3B8F2C3DD6B82BBE29F8F89B069069E498555`
- Check in PowerShell with: `Get-FileHash .\StreamLite-v1.2.4-win-x64.zip -Algorithm SHA256`

---

## Step 2 — Extract the ZIP (30 sec)

1. Open your **Downloads** folder.
2. Right-click **`StreamLite-v1.2.4-win-x64.zip`** → **Extract All…** → **Extract**.
3. Keep all files together inside the extracted folder (StreamLite needs the 3 `WebView2` `.dll` files next to `StreamLite.exe`).

---

## Step 3 — Launch StreamLite (30 sec)

1. Open the extracted folder and double-click **`StreamLite.exe`**.
2. Because the portable EXE is unsigned (no paid code-signing certificate yet), Windows SmartScreen may show *"Windows protected your PC"*. Do **not** disable Windows Defender — if you verified you downloaded from the official `github.com/raidodex/StreamLite` release above, you can review **More info** (or skip portable and use the Microsoft Store `v1.2.3` build instead).
3. Note whether StreamLite opens cleanly on the dark **Launchpad** screen.

---

## Step 4 — Look Around the Launchpad (30 sec)

- Every time you close and reopen StreamLite, it **starts fresh on this Launchpad** instead of restoring old work tabs.
- Notice the built-in tiles:
  - **YouTube** & **Twitch** open inside StreamLite's embedded WebView2 window (`WV2 + mpv`).
  - **Netflix**, **Prime Video**, and **Hotstar** open inside an isolated **Docked Edge** window for better DRM compatibility.
- Scroll down if your window is shorter — `v1.2.4` supports scrolling so pinned tiles and the shortcut bar at the bottom stay reachable.

---

## Step 5 — Open or Pin a Streaming Site (1 min)

1. Click **YouTube** (no sign-in needed) and open any public video — for example, search `Big Buck Bunny 60fps`.
2. Go back to Home by clicking the **Home icon** (or the **StreamLite** logo in the top-left corner).
3. Click **`+ Add Stream`** to pin any streaming site you normally use (for example `Jellyfin`, `Plex`, `Crunchyroll`, or `Kick`), then check whether the new card appears and opens. *(Hover a custom tile and click `×` if you want to remove it later.)*

---

## Step 6 — Try Mini PiP with `F10` (1 min)

1. With a video or Launchpad open, **click StreamLite's top title bar once** and press **`F10`** (or open **`···`** → **PiP**).
   *(If focus is inside the webpage itself, `F10` can sometimes be caught by the site or Windows menu instead of StreamLite.)*
2. Try dragging a window corner to narrow it down (`400–520 px`) — check that buttons don't overlap or get cut off.
3. **Important extra check:** Open **Notepad** (or any ordinary app), click on Notepad so it is active, and overlap it over StreamLite's Mini PiP corner. **Note whether Mini PiP stayed on top of Notepad or slipped behind it!**
4. Press **`F10`** or **`Esc`** (after clicking the title bar) to return to normal size.

---

## Step 7 — Open the Controls Menu (`···`) (30 sec)

Click **`···`** on the top-right bar (or press **`Ctrl+L`**) to skim what's inside:

- **URL bar & quick toggles:** Back/Forward/Reload, Mute (`Ctrl+M`), Pin / Always on Top, PiP, Fullscreen (`F11`).
- **Power / Eco toggles:** Power Profile, YouTube Quality target, Audio-Only Eco Mode, Auto 60 Hz on Battery.
- **Privacy note:** **SponsorBlock Skip** is **enabled by default** on YouTube watch pages (sends only a truncated 4-hex SHA-256 video-ID prefix to `sponsor.ajay.app`). You can turn it **off anytime** right here in Controls.
- **Optional `mpv`:** If you already installed `mpv` + `yt-dlp` yourself, a **`▶ mpv`** button appears on YouTube/Twitch. You do **not** need to install it for this test.
- Full privacy details: https://getstreamlite.vercel.app/privacy

---

## Step 8 — Try Docked Edge *(Only If You Use One of These Sites)* (30 sec)

- Click a supported DRM site tile such as **Netflix**, **Prime Video**, **Hotstar**, or **Apple TV+** (no login needed — just loading the homepage/sign-in page is enough).
- StreamLite should close WebView2 and dock a minimal Microsoft Edge window flush underneath StreamLite's `44 px` top bar so only one browser engine stays open.
- Check whether the top bar lines up cleanly with no gap or flicker, then click the **Home** button to return. *(Skip if you don't have Microsoft Edge installed.)*

---

## Step 9 — Report Anything Confusing (1 min)

Reply to the person who invited you with quick honest notes — or open an issue on GitHub:
- **Issues:** https://github.com/raidodex/StreamLite/issues (`Bug report` template lets you pick `Portable` vs `Store`)
- **Email:** `raido.dex@gmail.com`

Quick checklist of what helps most:
1. Windows 10 or Windows 11? Did it open on the first try?
2. First thing that felt confusing or clunky?
3. Which features did you actually try?
4. When you clicked Notepad in **Step 6**, did Mini PiP stay **on top** or slip **behind** it?
5. Would you keep using StreamLite next week? *(Yes / Maybe / No — one sentence why.)*

To **uninstall** portable `v1.2.4` anytime, simply close StreamLite, delete the extracted folder, and optionally remove `%LOCALAPPDATA%\StreamLite`.
