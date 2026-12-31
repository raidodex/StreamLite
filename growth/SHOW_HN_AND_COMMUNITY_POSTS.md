# StreamLite — Show HN, Community Posts, LinkedIn & Outreach Drafts

**Status:** All drafts below are **prepared awaiting approval**. Nothing has been posted, sent, or scheduled.

---

## Community Rule Verification Summary (Checked Before Drafting)

| Community | Key Rules Observed | Status / Eligibility |
| :--- | :--- | :--- |
| **Hacker News (`Show HN`)** | Official guide (`news.ycombinator.com/showhn.html`): Must be something users can **run or try immediately** (no landing-page-only / waitlist posts), title begins with `Show HN:`, factual humble tone, author stays to discuss. | **Ready** — link directly to `https://github.com/raidodex/StreamLite` (or `https://getstreamlite.vercel.app` since binaries/Store are one click away; GitHub repo is usually preferred by HN readers!). |
| **`r/SideProject`** | Maker-focused showcase community. Emphasize backstory, that it's free/open source, ask for specific feedback, engage in comments; avoid sales copy. | **Ready** — disclose creator status clearly. |
| **`r/windowsapps`** | Welcomes free/open-source Windows utilities with clear problem framing, safety transparency (Microsoft Store / GitHub source), and creator disclosure. Verify sidebar before posting. | **Ready** — disclose creator status clearly. |
| **`r/Windows11`** | Requires **open source OR Microsoft Store** (StreamLite is both), **permanent free tier** (MIT free), **30+ days publicly available**, established account history, and **AI disclosure** if AI tools generated code/art/copy. **`v1.0.0` released `2026-12-24` → eligible after `2027-01-23`.** Check Modmail before posting! | **HOLD until `2027-01-23`** (do NOT post early!). |
| **`r/opensource`** | Welcomes MIT-licensed OSS projects with clear technical notes, code link, and creator disclosure; avoid marketing fluff. | **Ready** as optional community variant (wait several days between subreddit posts). |
| **Reddit sitewide** | Follow the 90/10 participation guideline. Never post identical copy across subreddits. Never use fake accounts or upvote manipulation. | Enforce spacing in `14_DAY_CAMPAIGN.md`. |

---

## 1. Show HN Submission Draft

- **Title (exact format):**
  `Show HN: StreamLite – A lightweight Windows shell for streaming sites (WebView2 + Edge dock)`
- **URL:** `https://github.com/raidodex/StreamLite`
- **First Comment (post immediately after submitting):**

```text
Hi HN — I built StreamLite because opening my regular browser to watch one YouTube video always restored my work tabs, dashboards, and extensions.

It's a free, MIT-licensed Windows 10/11 desktop app written in a single C# file (StreamLite.cs) compiled directly with Windows' built-in .NET Framework 4.x csc.exe — no Electron bundle, no kernel drivers, and no Raido Dex backend or telemetry.

A few engineering choices worth sharing:
- Single active engine at a time: WebView2 handles YouTube, Twitch, and custom Launchpad tiles. When you open a supported DRM host (Netflix, Prime Video, Hotstar, Apple TV+), StreamLite disposes WebView2 completely and launches an isolated `msedge.exe --app=` window beneath its 44 px bar.
- Window docking without `SetParent`: uses Win32 `GWL_HWNDPARENT` plus `SetWinEventHook` and `DWMWA_EXTENDED_FRAME_BOUNDS` so Edge stays a proper top-level window with a 0 px top gap.
- Hardening: strict `WebMessageReceived` exact-URI origin checks (`HomeUrl` only for Launchpad mutations), Win32 `CommandLineToArgvW` backslash escaping + `--` end-of-options delimiters for optional `yt-dlp`/`mpv` handoff, and async stdout/stderr draining with timeout process-tree cleanup (`238` portable / `263` `STORE_BUILD` automated tests).
- Store vs portable: portable/Scoop **`v1.2.4`** (`https://github.com/raidodex/StreamLite/releases/tag/v1.2.4`) is unsigned and keeps data in `%LOCALAPPDATA%\StreamLite\`. The Microsoft Store build (`9PLT2DMBKMH5`, currently **`v1.2.3`** while `v1.2.4` awaits certification) isolates all state in MSIX `LocalState`, disables the GitHub update checker and automatic `winget` installer, and avoids global `UserGpuPreferences` edits.

Honest caveats:
- The `v1.2.4` portable EXE is 360.0 KB, but that is *not* total installed size or RAM use — it requires the system Microsoft Edge WebView2 Evergreen Runtime, which runs multi-process Chromium.
- Known `v1.2.4` bug found in live Windows 11 testing: `F10` Mini PiP did not reliably set `WS_EX_TOPMOST` above foreground Notepad on our test machine (a `HWND_NOTOPMOST → HWND_TOPMOST` fix is documented for `v1.2.5`).
- SponsorBlock (`sponsor.ajay.app`, 4-hex SHA-256 prefix bucket) is enabled by default on YouTube and can be turned off in Controls.
- Our offline EME lab probes browser interfaces only; it doesn't guarantee SL3000/HDCP 2.2/4K playback on any specific service or laptop.

Portable v1.2.4: https://github.com/raidodex/StreamLite/releases/tag/v1.2.4
Microsoft Store (v1.2.3, update pending): https://apps.microsoft.com/detail/9PLT2DMBKMH5
Docs & FAQ: https://getstreamlite.vercel.app

I'm around for questions — especially interested in feedback on WebView2 keyboard focus behavior, custom Launchpad sites people use, and any Windows 10/11 hardware quirks.
```

---

## 2. Three Tailored Community-Post Variants (Different Audiences & Copy!)

### Variant A — `r/SideProject` (Indie Builders & Makers)
- **Title:** `StreamLite – A free, open-source Windows shell I built so movie night stops reopening my work tabs`
- **Body:**
```text
I'm the developer behind StreamLite (free, MIT open source, Windows 10/11).

The annoyance that started it was simple: I'd click my browser to watch one YouTube video and immediately get pulled into 15 open work tabs, Slack, and extensions I didn't need.

What I built instead is a small single-file C# WinForms app (`StreamLite.cs`, compiled straight with Windows' built-in `csc.exe`) that gives your streaming sites their own focused home:
- Always launches fresh on a custom Launchpad (YouTube, Netflix, Prime Video, Hotstar, Twitch + pin your own like Jellyfin, Plex, Crunchyroll).
- **F10 Mini PiP** shrinks WebView2 into a 520×336 always-on-top corner window.
- **Docked Edge** disposes WebView2 and aligns an isolated Edge `--app=` window flush below the top bar for supported DRM sites.
- Optional **mpv** handoff (when you install `mpv` + `yt-dlp`) and toggleable **SponsorBlock** (on by default on YouTube; sends a 4-hex SHA-256 prefix to `sponsor.ajay.app` — turn off anytime in Controls).

It's not a streaming service and has zero developer telemetry or accounts. To be upfront about size: the portable `v1.2.4` EXE is 360.0 KB, but it requires Microsoft Edge WebView2 Evergreen Runtime (so RAM usage reflects Chromium processes, not 360 KB).

Latest portable ZIP (`v1.2.4`, unsigned — includes responsive Mini PiP & Launchpad scrolling): https://github.com/raidodex/StreamLite/releases/tag/v1.2.4
Microsoft Store (`v1.2.3`, `v1.2.4` pending review): https://apps.microsoft.com/detail/9PLT2DMBKMH5
Website & FAQ: https://getstreamlite.vercel.app

Looking for honest first-use feedback:
1. Is anything confusing in the first 30 seconds after opening it?
2. Which streaming site or shortcut did you look for first that wasn't obvious?
```
- **Attach asset:** `growth/assets/community_launchpad-custom.png`

---

### Variant B — `r/windowsapps` (Windows Utility Users)
- **Title:** `StreamLite (Free / Open Source / Microsoft Store) – Keep YouTube, Twitch & streaming sites separate from your work browser`
- **Body:**
```text
Sharing a free Windows 10/11 utility I built called **StreamLite** (MIT open source, no accounts, no ads added by me, no developer telemetry).

It's **not** a streaming service — it's a lightweight shell for the streaming websites you already use.

Why I use it daily:
- **Clean start every time:** Closing StreamLite resets it back to your Launchpad so you don't restore old work tabs.
- **Custom tiles:** Pin Jellyfin, Plex, Crunchyroll, Kick, or any `http/https` site with `+ Add Stream`.
- **Mini PiP (`F10`):** Floats WebView2 playback in a compact 520×336 always-on-top corner window (`Esc` or `F10` restores).
- **One active engine:** Supported DRM platforms (Netflix, Prime Video, Hotstar, Apple TV+) open in an isolated docked Edge `--app=` window while WebView2 shuts down.
- **Extras:** Toggleable SponsorBlock on YouTube (enabled by default; disable anytime in `···` Controls), Auto 60 Hz on Battery, Audio-Only Eco Mode, and optional `mpv` handoff if you install `mpv` + `yt-dlp`.

Safety & requirements:
- Latest portable ZIP / Scoop is **`v1.2.4`** (unsigned — verify SHA-256 on GitHub Releases); **Microsoft Store** (`9PLT2DMBKMH5`) is currently **`v1.2.3`** while `v1.2.4` awaits Store certification.
- Requires **Microsoft Edge WebView2 Evergreen Runtime** (already built into Windows 11 and most updated Windows 10 PCs).
- Known `v1.2.4` issue: `F10` Mini PiP may slip behind foreground Notepad on Windows 11 (logged for `v1.2.5`).
- DRM playback quality and resolution depend on each streaming service, plan, GPU, and display.

Portable v1.2.4 / GitHub: https://github.com/raidodex/StreamLite/releases/tag/v1.2.4
Microsoft Store (v1.2.3): https://apps.microsoft.com/detail/9PLT2DMBKMH5
Compatibility & Privacy Policy: https://getstreamlite.vercel.app/compatibility

Happy to answer questions or fix rough edges — bug reports can tag Store vs portable directly on GitHub Issues.
```
- **Attach asset:** `growth/assets/community_controls-menu-live.png`

---

### Variant C — `r/Windows11` *(HOLD UNTIL `2027-01-23` — 30-day rule + Modmail + AI disclosure!)*
- **Pre-post checklist:**
  1. Wait until **at least January 23, 2027** (`v1.0.0` was published `2026-12-24` → 30 days minimum!).
  2. Check current `r/Windows11` sidebar and send Modmail if required before submitting.
  3. Confirm account has normal non-promotional participation history.
  4. **Fill in the AI Disclosure line honestly** (exact tools used, if any, for code/assets/copy).
- **Title:** `StreamLite (Open Source, Microsoft Store) – Focused Windows 11 shell for streaming websites`
- **Body:**
```text
I'm the developer of **StreamLite**, a free MIT-licensed Windows 10/11 desktop app (also published on the Microsoft Store) built to separate streaming sites from my everyday work browser.

- Custom Launchpad with built-in shortcuts and user-pinned tiles (always opens fresh).
- `F10` Mini PiP (`520×336` always-on-top window in WebView2 mode).
- Isolated Docked Edge `--app=` windows for supported DRM services while disposing WebView2.
- Toggleable SponsorBlock (enabled by default on YouTube, 4-hex SHA-256 prefix lookup; turn off in Controls), Auto 60 Hz on battery, and optional user-installed `mpv` handoff.
- Microsoft Store version (currently `v1.2.3`, `v1.2.4` pending review) isolates all data under MSIX `LocalState`, makes zero global GPU registry edits, and has no background update checker. Portable/Scoop is **`v1.2.4`**.

Requirements: Microsoft Edge WebView2 Evergreen Runtime. Not a streaming service; zero Raido Dex telemetry or accounts. Actual DRM resolution depends on each service and hardware.

Microsoft Store: https://apps.microsoft.com/detail/9PLT2DMBKMH5
Source (MIT): https://github.com/raidodex/StreamLite
Docs: https://getstreamlite.vercel.app

AI disclosure: [FILL IN ACCURATELY BEFORE POSTING — state whether AI tools assisted with code, assets, or editing, and which tools.]
```
- **Optional fallback community (before Jan 23):** **`r/opensource`** using Variant A/B's factual tone rewritten around the MIT single-file `csc.exe` architecture + `GWL_HWNDPARENT` docking.

---

## 3. Two LinkedIn Post Drafts

### LinkedIn Post 1 — Engineering & Independent Development Journey
```text
I built a Windows app in a single C# file — and learned why shipping to the Microsoft Store is mostly about honesty and edge cases.

StreamLite started as a small annoyance: wanting to watch one video on a laptop without restoring 15 work tabs and browser extensions.

Over the past week of shipping v1.0 through v1.2.4 (portable) and packaging it for the Microsoft Store (currently v1.2.3 pending certification), four engineering decisions ended up teaching me the most:

1. Docking Edge without SetParent(): reparenting Chromium across processes is fragile. Using Win32 GWL_HWNDPARENT + SetWinEventHook let us shut down WebView2 completely and keep an isolated Edge --app window aligned with a 0 px top gap.
2. Auditing untrusted inputs: once users could pin custom Launchpad URLs and trigger optional yt-dlp/mpv handoff, substring checks weren't enough. Moving to exact-URI origin checks, CommandLineToArgvW escaping, and async pipe draining eliminated deadlocks and injection edges (238 portable / 263 Store automated tests).
3. Separating Store and portable builds: the MSIX build uses GetCurrentPackageFamilyName for isolated LocalState storage, drops the GitHub updater and global GPU registry edits, and adds an in-window missing-WebView2 recovery screen.
4. Dropping impressive-sounding claims that aren't guaranteed: a 360 KB EXE is NOT total RAM when it hosts WebView2. A local EME interface probe does NOT prove 4K or PlayReady SL3000 playback. And if SponsorBlock is enabled by default, users deserve plain disclosure and a one-click toggle.

Portable v1.2.4 (latest, unsigned): https://github.com/raidodex/StreamLite/releases/tag/v1.2.4
Microsoft Store (v1.2.3, update pending): https://apps.microsoft.com/detail/9PLT2DMBKMH5

#WindowsDev #OpenSource #DotNet #SoftwareEngineering #IndieDev
```
- **Attach asset:** `growth/assets/linkedin_1200x627_overview.png`

---

### LinkedIn Post 2 — Practical User Problem & Product Experience
```text
Small productivity fix that surprised me on Windows: stopping my main browser from being my video player.

Every time I took a quick break to watch YouTube or Twitch, reopening Chrome/Edge pulled me straight back into email, Slack, dashboards, and old tabs I wasn't ready to close.

So we shipped StreamLite at Raido Dex — a free, open-source Windows app that gives your streaming websites their own clean window:

• Always starts fresh on your Launchpad (pin YouTube, Twitch, Plex, Jellyfin, Crunchyroll, or any site you already use)
• Press F10 for a compact 520×336 always-on-top Mini PiP window while you work
• Opens supported DRM sites in an isolated Docked Edge window so only one browser engine runs at a time
• Zero accounts, zero developer telemetry, opt-out SponsorBlock, and optional Auto 60 Hz on battery

It's not a streaming service — just a lighter, calmer desktop home for the sites you already pay for or watch.

Try portable v1.2.4 (unsigned ZIP / Scoop):
https://github.com/raidodex/StreamLite/releases/tag/v1.2.4
Or Microsoft Store (currently v1.2.3, v1.2.4 pending review — requires WebView2 Evergreen Runtime on Windows 10/11):
https://apps.microsoft.com/detail/9PLT2DMBKMH5

Docs & FAQ: https://getstreamlite.vercel.app

Curious how everyone else separates casual video from work tabs on Windows.
```
- **Attach asset:** `growth/assets/community_youtube-live.png`

---

## 4. Concise Direct Outreach Message (1-to-1, NOT Mass DM!)

Send **individually only** to someone who has already posted about browser tab clutter, streaming apps on Windows, `mpv` setups, or laptop video viewing — adapt the first line to their actual post!

```text
Hey [Name] — saw your post about [specific detail, e.g. keeping streaming tabs separate from your work browser / watching YouTube on a Windows laptop].

I built a small free, open-source Windows app called StreamLite for that exact annoyance. It keeps YouTube, Twitch, Plex/Jellyfin, and other streaming sites in one clean window that always resets to your Launchpad (plus F10 Mini PiP and docked Edge for supported DRM sites). No accounts or dev telemetry.

If you're curious, the latest portable build (`v1.2.4`, unsigned ZIP) is here: https://github.com/raidodex/StreamLite/releases/tag/v1.2.4 (or the Microsoft Store listing on `v1.2.3` pending review: https://apps.microsoft.com/detail/9PLT2DMBKMH5). Zero pressure — just figured it might be useful, and I'd gladly hear anything that feels rough if you ever try it.
```
