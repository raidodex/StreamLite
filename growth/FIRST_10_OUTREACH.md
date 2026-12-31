# StreamLite — First 10 External Users Outreach Messages

**Status:** Drafts ready for manual review. **NOT sent automatically.**

> **Before sending any message:**
> - Personalize the bracketed opening line to something real (never mass-blast identical text).
> - Never claim StreamLite has thousands of users, big adoption, or guaranteed DRM/battery numbers.
> - Be explicit that **portable `v1.2.4`** is the latest build (unsigned ZIP on GitHub Releases), while the **Microsoft Store (`9PLT2DMBKMH5`)** currently distributes **`v1.2.3`** pending certification.
> - Keep it low-pressure — aim to learn what breaks or confuses real users, not to push downloads.

---

## 1. Message to Someone Who Regularly Uses Multiple Streaming Websites

*(Best for a friend, gamer, or someone who mentioned juggling YouTube + Twitch + Netflix/Prime/Jellyfin/Crunchyroll in browser tabs.)*

```text
Hey [Name] — I remember you mentioning you usually have [YouTube / Twitch / Netflix / etc.] open alongside everything else in your browser.

I made a small free, open-source Windows app called StreamLite to keep streaming sites in one separate window. It always opens fresh on a Launchpad (so it never reopens your work tabs), lets you pin your own sites next to the built-in ones, shrinks into an F10 Mini PiP corner window, and opens supported DRM sites like Netflix/Prime in a docked Edge window so only one browser engine runs at a time.

It's brand new and I'm trying to get 10 real Windows users to try a 5-minute walkthrough and tell me what feels confusing or broken — honestly looking for blunt feedback, not hype.

Latest build for testing is portable v1.2.4 (unsigned ZIP, requires WebView2 — already built into Win 11):
https://github.com/raidodex/StreamLite/releases/tag/v1.2.4
Quick 5-min guide: https://github.com/raidodex/StreamLite/blob/main/growth/TESTER_QUICKSTART.md

(If you'd rather not touch an unsigned ZIP, there's also a Microsoft Store listing on v1.2.3 while v1.2.4 goes through review: https://apps.microsoft.com/detail/9PLT2DMBKMH5.)

Zero pressure — if you give it 5 minutes, I'd really appreciate hearing the first thing that annoyed or confused you.
```

---

## 2. Message for a Windows Productivity Community

*(Best for a Discord channel, small forum, or allowed showcase thread — check community self-promo rules first! Do **not** post to `r/Windows11` before `2027-01-23` or moderator confirmation.)*

```text
Looking for a few Windows 10/11 testers (first 10 real users) for a tiny MIT-licensed streaming shell I built called StreamLite.

The problem it solves is simple: clicking your main browser for one YouTube or Twitch break shouldn't reopen 15 work tabs, Slack, and extensions. StreamLite keeps streaming sites in their own window that always starts fresh on a customizable Launchpad.

What it actually does (and doesn't do):
- Built-in shortcuts (YouTube, Twitch, Netflix, Prime Video, Hotstar) + `+ Add Stream` for sites like Jellyfin, Plex, or Crunchyroll.
- `F10` Mini PiP corner player (plus `···` Controls with opt-out SponsorBlock — on by default on YouTube, 4-hex SHA-256 prefix — and Auto 60 Hz on battery).
- Supported DRM sites open in an isolated docked Edge `--app=` window while WebView2 shuts down.
- Not a streaming service, no accounts, no developer telemetry. Requires WebView2 Evergreen Runtime (so RAM reflects Chromium underneath, not just the 360 KB EXE).

Right now I'm specifically looking for honest 5-minute first-use feedback before writing any new features — especially on Windows 10 vs 11, SmartScreen friction, and whether `F10` Mini PiP behaves nicely over other apps like Notepad.

Latest portable ZIP (`v1.2.4`, unsigned — verify SHA-256 on the release page):
https://github.com/raidodex/StreamLite/releases/tag/v1.2.4
5-minute walkthrough: https://github.com/raidodex/StreamLite/blob/main/growth/TESTER_QUICKSTART.md
Microsoft Store (`v1.2.3`, pending `v1.2.4` review): https://apps.microsoft.com/detail/9PLT2DMBKMH5

Reply here or open a GitHub issue with whatever tripped you up — blunt criticism is genuinely the most useful thing right now.
```

---

## 3. Short Personal Message to an Acquaintance

*(Best for a classmate, coworker, cousin, or friend over WhatsApp / Telegram / Discord — short, normal human tone.)*

```text
Hey [Name], quick favor if you have 5 mins on your Windows laptop this week — I built a free app called StreamLite so watching YouTube/Netflix doesn't reopen all my work tabs, and I want a couple normal people (not just devs) to poke at it and tell me what's confusing.

Link to the latest zip (v1.2.4): https://github.com/raidodex/StreamLite/releases/download/v1.2.4/StreamLite-v1.2.4-win-x64.zip
(Or it's on the Microsoft Store as v1.2.3 while the update clears: https://apps.microsoft.com/detail/9PLT2DMBKMH5.)

Just unzip, open it, click a video, try F10 for the mini window, and text me literally anything that feels weird or annoying. Totally fine if you're busy!
```
