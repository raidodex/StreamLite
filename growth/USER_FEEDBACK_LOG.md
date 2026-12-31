# StreamLite — User Feedback Log Template

Use this log to record **real, verified** user feedback from GitHub Issues, Reddit, HN, DEV.to, LinkedIn, Instagram comments, and email (`raido.dex@gmail.com`).

> **Privacy rule:** Never paste emails, real names (unless public maintainer), account credentials, cookies, private streaming URLs, or personal screenshots into this file. Anonymize handles as e.g. `user-01` or link directly to the public issue/comment.

---

## Entry Template

| Date | Source | Channel (`Store` / `Portable` / `Unknown`) | Type (`Bug` / `Feature` / `Confusion` / `Praise` / `Install`) | Summary (1–2 sentences) | Link / Anon ID | Priority (`P1`/`P2`/`P3`) | Action / Status |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `YYYY-MM-DD` | `e.g. GitHub Issue #12` | `Store` | `Confusion` | `[Record exact real feedback — never invent entries]` | `https://...` | `P2` | `Open / Fixed in ... / FAQ updated` |

---

## Recorded External Feedback

*(No external user feedback has been logged yet. Populate strictly with real responses from the First 10 External Users Pilot and GitHub Issues.)*

---

## Internal Pre-Pilot Findings (Not External Users)

| Date | Source | Channel | Type | Summary | Reference | Priority | Status |
| :--- | :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| `2027-01-01` | Internal Windows 11 live test | `Portable v1.2.4` | `Bug` | `F10` Mini PiP did not set `WS_EX_TOPMOST` (`ex=0x50000`) and slipped behind foreground Notepad (`zVis=18` vs `13`). Cycling `HWND_NOTOPMOST → HWND_TOPMOST` restored `ex=0x50008` (`zVis=5` above Notepad `zVis=19`). | [MINI_PIP_TOPMOST_INVESTIGATION.md](MINI_PIP_TOPMOST_INVESTIGATION.md) | `P1` | Proposed for `v1.2.5` (awaiting pilot reports; `v1.2.4` untouched) |

---

## Common Categories for Triage
- **Install / Runtime:** Missing WebView2 Evergreen Runtime, SmartScreen on unsigned portable build, Store region/availability.
- **First Use:** Understanding Launchpad vs streaming service, adding custom tiles (`+ Add Stream`), discovering `F10` Mini PiP or `···` Controls.
- **Playback / DRM:** Docked Edge handoff, site compatibility (Netflix / Prime / Hotstar / Apple TV+ / custom sites), resolution/codec questions, `MiniPiP-ZOrder` (`F10` staying above Notepad).
- **Power / Audio / Controls:** SponsorBlock toggle, Auto 60 Hz on battery, `mpv` / `yt-dlp` detection, EcoQoS behavior.
- **Privacy / Trust:** Questions about SponsorBlock requests, Store vs portable storage, source verification.
