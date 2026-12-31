# StreamLite — Non-Reel Launch Pack (Initial Public Campaign)

**Status:** Prepared awaiting approval. **NOT published.**
**Pivot Note:** Per founder direction (*no reels*), the initial public campaign uses **static screenshots, comparison threads, written posts, and technical articles** instead of video reels. `REEL_005_AND_006_SCRIPTS.md` is parked on hold and preserved in the repo for optional future use.
**Channel Accuracy:**
- **Portable (Latest):** **`v1.2.4`** — https://github.com/raidodex/StreamLite/releases/tag/v1.2.4 (`360.0 KB` EXE, unsigned ZIP, requires WebView2 Evergreen Runtime)
- **Microsoft Store:** **`v1.2.3`** — https://apps.microsoft.com/detail/9PLT2DMBKMH5 (`v1.2.4` pending Partner Center certification)
- **Scoop:** `v1.2.4` (`scoop bucket add raidodex https://github.com/raidodex/scoop-bucket && scoop install raidodex/streamlite`)
- **WinGet:** PR [`#518301`](https://github.com/microsoft/winget-pkgs/pull/518301) (`v1.2.4`) **OPEN / awaiting review** — do not tell users `winget install` works yet!

---

## Format A — 4-Slide Static Screenshot Carousel / Image Thread
*(Works on X/Twitter thread, LinkedIn PDF carousel, or Instagram **photo** carousel — zero video recording needed. Uses existing verified screenshots in `growth/assets/`.)*

- **Hook (completely distinct from "Streaming Town" & Reel 005/006):** *"Why my video player doesn't restore 15 browser tabs."*

| Slide | Asset (`growth/assets/`) | Headline | Short Body Copy (≤ 25 words) |
| :---: | :--- | :--- | :--- |
| **1** | `community_launchpad-custom.png` | **Open a video. Leave work tabs closed.** | StreamLite is a free MIT Windows shell that always launches fresh on your Launchpad. Pin YouTube, Twitch, Plex, Jellyfin, or any site. |
| **2** | `community_controls-menu-live.png` | **Honest controls, zero dev telemetry.** | One menu for Power Profile, Auto 60 Hz on Battery, Audio-Only Eco, and opt-out SponsorBlock (`sponsor.ajay.app`, 4-hex SHA-256 prefix). |
| **3** | `community_docked-edge.png` | **One active browser engine at a time.** | Supported DRM sites open in an isolated `msedge.exe --app=` window docked flush under the `44 px` bar while WebView2 shuts down. |
| **4** | `community_youtube-live.png` | **Try portable `v1.2.4` (or Store `v1.2.3`).** | Portable ZIP/Scoop: `v1.2.4` (unsigned, GitHub). Store: `v1.2.3` (`9PLT2DMBKMH5`, update pending). Requires WebView2 Evergreen Runtime. |

### Carousel / Thread Caption
```text
I kept opening my main browser for one YouTube break and getting pulled right back into work tabs, email, and extensions.

So I built StreamLite — a free, MIT-licensed Windows 10/11 shell that gives streaming sites their own clean window.

• Starts fresh on your Launchpad every time (no old work tabs)
• Pin custom sites like Jellyfin, Plex, Crunchyroll, or Kick
• F10 Mini PiP (responsive 400–520 px bar in v1.2.4)
• Supported DRM sites open in an isolated Docked Edge window while WebView2 shuts down
• Opt-out SponsorBlock (on by default on YouTube; toggle off in Controls)
• Optional mpv handoff if you install mpv + yt-dlp yourself

Not a streaming service. No accounts, no Raido Dex telemetry. Requires WebView2 Evergreen Runtime (the 360 KB EXE size is NOT total RAM usage).

Latest portable v1.2.4 (unsigned ZIP / Scoop): github.com/raidodex/StreamLite/releases/tag/v1.2.4
Microsoft Store (currently v1.2.3, v1.2.4 pending review): apps.microsoft.com/detail/9PLT2DMBKMH5
5-min tester guide: github.com/raidodex/StreamLite/blob/main/growth/TESTER_QUICKSTART.md

#Windows11 #Windows10 #OpenSource #Productivity #IndieDev #StreamLite
```

---

## Format B — Single-Post Before/After Comparison Table
*(Great for X, LinkedIn text post, IndieHackers, or Discord feedback threads — crisp, scannable, zero hype.)*

```text
Opening a regular browser to watch one video vs. using StreamLite on Windows:

Regular browser:
- Reopens work tabs, dashboards, Slack, extensions
- Easy to forget why you opened it
- Streaming lives inside the same session as work

StreamLite (MIT open source, Windows 10/11):
- Always starts fresh on your Launchpad (built-in + custom pinned sites)
- One active engine: WebView2 OR isolated Docked Edge OR optional user-installed mpv
- F10 Mini PiP + Auto 60 Hz on battery + opt-out SponsorBlock toggle
- Zero accounts, zero developer telemetry

Honest trade-offs:
- Requires WebView2 Evergreen Runtime (RAM reflects Chromium, not the 360 KB EXE)
- Not a streaming service; DRM quality depends on site, plan, GPU, and display
- Latest portable ZIP (`v1.2.4`) is unsigned; Microsoft Store (`9PLT2DMBKMH5`) is currently `v1.2.3` pending certification
- Known `v1.2.4` bug under investigation: `F10` Mini PiP may slip behind Notepad on Windows 11 (logged for `v1.2.5`)

Looking for 10 Windows users to run a 5-min test and tell me what feels clunky:
https://github.com/raidodex/StreamLite/releases/tag/v1.2.4
```

---

## Format C — Keyword & Link Reference Sheet

- **Target Search Terms:** Windows streaming shell, separate streaming from work browser, lightweight Windows video launcher, WebView2 streaming app, Docked Edge DRM Windows, open source StreamLite.
- **Canonical Links (use the right channel for the audience):**
  - Pilot / Testers / Latest Release (`v1.2.4`): `https://github.com/raidodex/StreamLite/releases/tag/v1.2.4`
  - Website / FAQ / Compatibility: `https://getstreamlite.vercel.app`
  - Privacy Policy (explicitly Store `v1.2.3` disclosures): `https://getstreamlite.vercel.app/privacy`
  - Microsoft Store (`v1.2.3`, pending `v1.2.4`): `https://apps.microsoft.com/detail/9PLT2DMBKMH5`
  - 5-Minute Tester Guide: `https://github.com/raidodex/StreamLite/blob/main/growth/TESTER_QUICKSTART.md`

---

## Optional Future Video Assets (Parked)
- `REEL_005_AND_006_SCRIPTS.md` remains updated on disk and **paused** until you explicitly decide to revisit short-form video.
