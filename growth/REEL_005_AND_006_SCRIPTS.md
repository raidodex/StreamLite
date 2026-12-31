# StreamLite Instagram Reels — Reel 005 & Reel 006 (ON HOLD — Parked)

**Status:** **ON HOLD / PARKED.** Per founder direction (*no reels* for the initial public launch), the active pilot campaign uses non-reel formats documented in [NON_REEL_LAUNCH_PACK.md](NON_REEL_LAUNCH_PACK.md). These scripts are preserved and updated to `v1.2.4` portable / `v1.2.3` Store wording only in case you decide to record video later (NOT recorded, NOT published).

**Release Links (Updated `2027-01-01`):**
- Portable ZIP / Scoop (**`v1.2.4`**, latest, unsigned): https://github.com/raidodex/StreamLite/releases/tag/v1.2.4
- Microsoft Store (**`v1.2.3`**, `v1.2.4` pending certification): https://apps.microsoft.com/detail/9PLT2DMBKMH5

## Reel Numbering Note (From Repo Audit)
Inspection of the local Raido Dex workspace showed:
- `Documents/RaidoDex/Reel Scripts and Prompts/`: `01 Invisible Remote.txt`, `02 Magnet and Photos.txt`, `03 Cave Message.txt`
- `POCO_ROOT/`: `reel-004-112/`, `reel-004-roblox/`
- `POCO_ROOT/raidodex-reels/src/reels/`: `Reel01` through `Reel13` (including `Reel07StreamLiteEditorial.tsx`)

Because `002` (Streaming Town) already introduces StreamLite and `004` is already used on disk in the main numbered series, these two new product-demonstration reels are proposed as **Reel 005** and **Reel 006** in the numbered Raido Dex release sequence. Neither repeats the "Streaming Town" concept. Both use **real screen recordings** of StreamLite on Windows (framed cleanly over dark obsidian `#080a16`) rather than synthetic UI mockups.

---

## Reel 005 — "I Just Wanted One Video" (Problem-Driven)

- **Format:** 9:16 vertical (`1080×1920`), 30 fps, target duration **24–28 seconds**
- **Concept:** Relatable laptop annoyance (opening your browser for one YouTube video and getting dragged back into work tabs, Slack, email, and dashboards) contrasted with StreamLite's clean fresh start.
- **Reference still asset:** `growth/assets/instagram_1080x1920_launchpad.png`

### Opening Hook (0.0–2.5 s)
- **Visual:** Close-up screen recording of Edge/Chrome restoring 18+ tabs (Gmail, Docs, Jira, Slack, YouTube, dashboards) the moment you click the icon. Blur any real emails/names before export.
- **On-screen text:** `I just wanted to watch ONE video.`

### Complete Voiceover Script
> I opened my laptop to watch one video.
> Somehow I ended up looking at twelve work tabs, my inbox, and three things I didn't finish yesterday.
> So I stopped using my main browser for streaming.
> This is StreamLite — a free, open-source Windows app that keeps your streaming sites in one separate window.
> Close it, reopen it, and it starts fresh on your Launchpad. No work tabs. No browser extensions riding along.
> Pin YouTube, Twitch, Plex, Jellyfin, Crunchyroll — whatever you already use.
> It's not a streaming service. Just a cleaner home for the ones you pay for.
> Free on the Microsoft Store. Link's in bio.

### Visual Storyboard
| Time | Screen Content (Real Recording) | On-Screen Text | Cut / Motion |
| :--- | :--- | :--- | :--- |
| 0.0–2.5 s | Browser opens and restores 15–20 messy tabs (dummy/safe tabs only!) | `I just wanted to watch ONE video.` | Fast jump zoom on tab bar |
| 2.5–6.0 s | Cursor hovers over inbox/dashboard tabs, slight exasperated shake | `12 work tabs. 1 video.` | Subtle dim vignette |
| 6.0–9.5 s | Close main browser window cleanly; taskbar shows StreamLite icon | `So I gave streams their own app.` | Crisp hard cut on beat |
| 9.5–15.0 s | StreamLite opens fresh straight onto Launchpad (`YouTube`, `Netflix`, `Prime`, `Hotstar`, `Twitch`, plus `Jellyfin`, `Plex`, `Crunchyroll`) | `Always starts clean.` | Smooth 1.0 → 1.06× push-in |
| 15.0–20.0 s | Click `+ Add Stream` → pin a demo site (or hover over custom tiles) and click `YouTube` (signed out) | `Pin the sites you already use.` | Split 2-beat cut |
| 20.0–24.0 s | Close StreamLite, reopen → lands right back on Home Launchpad | `Not a streaming service. Zero accounts.` | Clean wipe to dark frame |
| 24.0–27.0 s | Microsoft Store listing shot + Raido Dex wordmark | `Free on Microsoft Store · Link in bio` | Hold 3 s for readability |

### Screen Recording Instructions
1. Use OBS Studio or Windows Snipping Tool/Xbox Game Bar at `1920×1080`, 30 fps (or 60 fps), **zero personal browser profile** — create a clean dummy Edge profile with harmless tabs (`example.com`, blank Docs tab, calendar placeholder) so zero real emails, Slack messages, or bookmarks appear.
2. Open **StreamLite** with `Jellyfin`, `Plex`, and `Crunchyroll` pre-pinned in `launchpad.ini` (use a signed-out WebView2 profile).
3. Record StreamLite launching, closing, and reopening so the "always starts clean" beat is 100% real footage.
4. Keep Windows cursor large enough to track cleanly on a phone screen (Windows Settings → Accessibility → Mouse pointer size `2`).

### Editing Instructions
- Place the `16:9` screen recording centered/cropped inside `1080×1920` on `#080a16`, zoomed `1.25–1.5×` onto the tab bar / Launchpad tiles so text is readable on a 6-inch phone.
- Keep captions inside the Instagram safe zone (`top > 220 px`, `bottom < 1560 px`, `right margin > 120 px`).
- Pace cuts every `2.0–3.5 s`. Avoid flashy template transitions or spinning logos.

### Sound Design Suggestions
- Natural human VO recorded close-mic (no robotic TTS).
- 0.0–2.5 s: subtle soft keyboard tap + rapid quiet notification-free browser-tab whoosh.
- 6.0 s: one clean muffled door-shut / window-close sound when closing the messy browser.
- 9.5–27.0 s: restrained low-key minimal pulse (`-22 dB` under VO) — no hype bass drops.
- Optional single subtle soft click SFX when clicking the Launchpad tile and opening Controls.

### CTA
- Spoken + on-screen: *"Free on the Microsoft Store. Link's in bio — search StreamLite on Windows."*

### Caption & Hashtags
```text
I kept opening my browser for one video and somehow getting pulled back into 12 work tabs.

StreamLite gives your streaming sites their own clean Windows window — always starts fresh on your Launchpad, no work tabs restored, no browser extensions riding along.

Not a streaming service (no subscriptions or content). Just a free, open-source Windows shell built by Raido Dex for the sites you already use.

Requires Microsoft Edge WebView2 Evergreen Runtime on Windows 10/11.
Portable v1.2.4 (latest, unsigned): github.com/raidodex/StreamLite/releases/tag/v1.2.4
Microsoft Store (currently v1.2.3, v1.2.4 pending review): apps.microsoft.com/detail/9PLT2DMBKMH5

#windows11 #windows10 #windowstips #opensource #indiedev #productivity #desksetup #techtools #raidodex #streamlite
```
- **Target keywords:** Windows streaming browser, organize streaming sites Windows, lightweight Windows app, stop restoring work tabs, StreamLite.

---

## Reel 006 — "Three Shortcuts I Actually Use" (Feature Demo)

- **Format:** 9:16 vertical (`1080×1920`), 30 fps, target duration **26–32 seconds**
- **Concept:** Rapid, zero-fluff visual demo of the three things people miss when they only glance at StreamLite: **Custom Launchpad**, **F10 Mini PiP**, and **Docked Edge** (plus optional `▶ mpv` & SponsorBlock toggle in 1 quick flash).
- **Reference still assets:** `growth/assets/instagram_1080x1920_minipip.png`, `growth/assets/instagram_1080x1920_docked.png`

### Opening Hook (0.0–2.5 s)
- **Visual:** StreamLite playing Blender's open-source `Big Buck Bunny` on YouTube — instant press of `F10` snaps the window down into the crisp `520×336` bottom-right Mini PiP window!
- **On-screen text:** `Press F10 on Windows. Watch this.`

### Complete Voiceover Script
> One key shrinks your video into an always-on-top mini window on Windows.
> That's **F10** in StreamLite — and here are two more things it does cleanly.
> Number one: the **Custom Launchpad**. Pin YouTube, Twitch, Plex, Jellyfin, or any site you actually watch — and hover any custom tile to remove it.
> Number two: **Docked Edge**. When you open supported DRM sites like Prime Video or Apple TV+, StreamLite closes WebView2 and docks an isolated Edge window flush under its top bar — one engine active at a time.
> Bonus: open the three-dot menu to toggle SponsorBlock off or on, set Auto 60 Hz on battery, or hand YouTube off to `mpv` if you have it installed.
> It's free, open source, and on the Microsoft Store. Link's in bio.

### Visual Storyboard
| Time | Screen Content (Real Recording) | On-Screen Text | Cut / Motion |
| :--- | :--- | :--- | :--- |
| 0.0–3.0 s | `Big Buck Bunny` playing in StreamLite → snap instantly to `520×336` Mini PiP in corner | `Press F10. Watch this.` | Real-time snap + tiny crisp keycap overlay `[F10]` |
| 3.0–6.0 s | Move a notepad/code window behind Mini PiP so "always on top" is immediately obvious | `Always-on-top Mini PiP (520×336)` | Natural screen recording |
| 6.0–12.0 s | Press `F10` back to full window → click Home → scroll/highlight Launchpad tiles (`Jellyfin`, `Plex`, `Crunchyroll`) | `1. Custom Launchpad` | Smooth push-in on custom row |
| 12.0–19.0 s | Click `Apple TV+` / `Prime Video` (signed out) → bar docks flush above isolated Edge `--app=` window (`TopGap=0px`) | `2. Docked Edge (1 engine active)` | Brief zoom onto the `0 px` seam between bar and Edge |
| 19.0–25.0 s | Click `···` Controls menu → highlight `SponsorBlock Skip`, `Auto 60 Hz on Battery`, and `▶ mpv` pill | `3. Honest toggles (opt-out SponsorBlock · optional mpv)` | 3 quick highlight boxes |
| 25.0–30.0 s | Clean end card with genuine `launchpad-custom.png` + Store link | `StreamLite · Free on Microsoft Store · MIT Open Source` | Hold 3–4 s |

### Screen Recording Instructions
1. **Build note:** Portable **`v1.2.4`** already includes the responsive `400–520 px` Mini PiP topbar fix and Launchpad scrolling. However, **hold recording the "always-on-top over Notepad" beat until the confirmed `WS_EX_TOPMOST` Z-order bug** ([MINI_PIP_TOPMOST_INVESTIGATION.md](MINI_PIP_TOPMOST_INVESTIGATION.md)) **is fixed in a future `v1.2.5` release!** Microsoft Store still distributes `v1.2.3` pending certification.
2. Never show a signed-in Netflix/Prime/YouTube account. Use Blender's `Big Buck Bunny` (`youtube.com/watch?v=aqz-KE-bpKQ`) signed out and signed-out `tv.apple.com` or `primevideo.com` for the Docked Edge shot.
3. Place a harmless dark VS Code or Notepad window on the desktop behind StreamLite when showing `F10` Mini PiP so "always on top" reads instantly.
4. Click the StreamLite title bar or `Controls → PiP` if WebView2 swallows `F10` during capture (note honestly in the pinned comment!).

### Editing Instructions
- Keep it snappy, zero buzzwords, zero fake speed-up gauges or made-up RAM percentages.
- Show crisp keyboard badges (`F10`, `Esc`, `Ctrl+L`) bottom-center above the safe zone.
- Hard-cut between the 3 numbered demos with matching short `0.2 s` audio ticks.

### Sound Design Suggestions
- Clean close-mic VO.
- Crisp tactile mechanical-key click on `[F10]` snap!
- Subtle UI tick on `1.`, `2.`, `3.` transitions.
- Minimal warm ambient synth bed at `-24 dB` under voiceover; stop cleanly before the final 1.5 s end hold.

### CTA
- Spoken + on-screen: *"Free, open source, and on the Microsoft Store — link in bio."*

### Caption & Hashtags
```text
3 things StreamLite does cleanly on Windows:

1. F10 Mini PiP — shrinks WebView2 streams into a 520×336 always-on-top corner window (Esc or F10 restores).
2. Custom Launchpad — pin Jellyfin, Plex, Crunchyroll, or any streaming site next to the built-in shortcuts.
3. Docked Edge — supported DRM sites open in an isolated Edge app window docked flush under StreamLite's top bar while WebView2 shuts down.

Plus toggleable SponsorBlock (enabled by default, turn off anytime in Controls), Auto 60 Hz on battery, and optional mpv handoff if you install mpv yourself.

Note: Requires Microsoft Edge WebView2 Evergreen Runtime. Not a streaming service.
Portable v1.2.4 (latest, unsigned): github.com/raidodex/StreamLite/releases/tag/v1.2.4
Microsoft Store (currently v1.2.3, v1.2.4 pending review): search "StreamLite" (9PLT2DMBKMH5)

#windowstips #windows11 #opensource #mpv #webview2 #indiedev #desksetup #laptop #software #raidodex
```
- **Target keywords:** Windows picture in picture shortcut, F10 mini player Windows, StreamLite Mini PiP, docked Edge streaming app, open source Windows player.
