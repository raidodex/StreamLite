# StreamLite — First 10 External Users Pilot Plan

**Status:** Prepared awaiting approval. Zero invitations sent, zero posts published, zero money spent.
**Build Under Test (Primary Pilot):** Portable **`v1.2.4`** ([Release](https://github.com/raidodex/StreamLite/releases/tag/v1.2.4) · [ZIP Download](https://github.com/raidodex/StreamLite/releases/download/v1.2.4/StreamLite-v1.2.4-win-x64.zip))
**Store Channel Status:** Microsoft Store ([`9PLT2DMBKMH5`](https://apps.microsoft.com/detail/9PLT2DMBKMH5)) currently distributes **`v1.2.3`** while `v1.2.4` awaits Partner Center certification. **Keep pilot testers on portable `v1.2.4`** so feedback reflects the latest Launchpad scrolling and responsive `400–520 px` Mini PiP fixes (note `v1.2.3` Store as an alternative only for users who prefer not to run an unsigned ZIP).

---

## 1. Goal of This Experiment

Recruit **10 genuine Windows 10/11 users** who regularly watch streaming content on their laptops or desktops, guide them through a **5-minute first-use walkthrough** ([TESTER_QUICKSTART.md](TESTER_QUICKSTART.md)), and learn:

1. Can a first-time non-developer download, extract, launch, and play a video without getting stuck?
2. Which features click naturally (`Launchpad`, `+ Add Stream`, `F10` Mini PiP, `···` Controls, `Docked Edge`), and which feel confusing or broken?
3. Does **Mini PiP (`F10`) always-on-top** behave correctly on *their* Windows 10/11 machine (specifically flagged after our Windows 11 Z-order investigation in [MINI_PIP_TOPMOST_INVESTIGATION.md](MINI_PIP_TOPMOST_INVESTIGATION.md))?
4. Would they keep StreamLite installed after the test, or delete it — and why?

**Explicit non-goals:** No bots, no fake accounts, no engagement farms, no bought reviews, no artificial download boosts, and **no new feature development until real pilot evidence justifies it.**

---

## 2. Target Tester Profile (Recruit Exactly 10)

Aim for a small, honest mix across the four target profiles:

| Slot | Profile | Suggested Count | What They Stress-Test |
| :--- | :--- | :---: | :--- |
| `#01–#03` | Everyday Windows 10/11 streamers using **2+ streaming sites** (e.g., YouTube + Netflix/Prime/Hotstar/Twitch) | 3 | Launchpad clarity, `+ Add Stream`, Docked Edge handoff |
| `#04–#06` | **Multi-tab laptop users** annoyed by browser clutter / restoring work tabs | 3 | Clean fresh start, switching between work apps and `F10` Mini PiP |
| `#07–#08` | **Windows productivity / lightweight-utility enthusiasts** | 2 | Controls menu (`···`), `Auto 60 Hz`, SponsorBlock disclosure, trust/SmartScreen |
| `#09–#10` | **Non-technical acquaintances** (no GitHub / PowerShell experience) | 2 | Download/extract friction, SmartScreen confusion, plain-language copy |

*Optional diversity target (if naturally available):* include at least 2 Windows 10 users (checks WebView2 prerequisite) and at least 2 users with laptops on battery (checks wattage/60 Hz behavior).

---

## 3. Ethical Sourcing Channels (Where to Find Them)

1. **Direct personal network (2–4 people):** Friends, classmates, or coworkers who genuinely use Windows laptops and watch YouTube/Twitch/Netflix.
2. **Organic replies to existing discussions (3–4 people):** People who already posted publicly about tab clutter, streaming apps, or Windows utilities — use personalized 1-to-1 notes from [FIRST_10_OUTREACH.md](FIRST_10_OUTREACH.md).
3. **Small focused communities (2–4 people):** One polite post in a Windows productivity community or `r/SideProject` / `r/windowsapps` / Discord server that permits sharing free MIT utilities (check rules first; **do NOT post on `r/Windows11` before `2027-01-23`** or moderator confirmation).

**Hard guardrails:**
- Never ask testers to create fake praise or leave Store reviews in exchange for anything.
- Never ask for account passwords, cookies, screenshots of logged-in accounts, or private viewing history.
- Never message more than 5 strangers per day or send copy-paste spam.

---

## 4. Two-Week Pilot Schedule

| Phase | Timeline | Action | Deliverable |
| :--- | :--- | :--- | :--- |
| **Prep** | Day 0 (now) | Confirm links work (`v1.2.4` ZIP `HTTP 200`, `TESTER_QUICKSTART.md`, `bug_report.yml`), note known `v1.2.4` Mini PiP Z-order issue | Ready-to-send kit |
| **Wave 1 (3 testers)** | Days 1–3 | Invite first 3 acquaintances / friendly testers first (catches glaring confusion before inviting strangers) | Rows `#01–#03` in `GROWTH_METRICS.md` |
| **Wave 2 (7 testers)** | Days 4–8 | Invite remaining 7 across multi-site streamers, productivity communities, and Windows 10/11 users | Rows `#04–#10` in `GROWTH_METRICS.md` |
| **Listen & Triage** | Days 5–12 | Log every snag, quote, and bug in `USER_FEEDBACK_LOG.md` (anonymized as `user-01`..`user-10`). Do **not** interrupt testers mid-test | Triage list (`P1` / `P2` / `P3`) |
| **Synthesis & Decision** | Days 13–14 | Fill out the Pilot Readout inside `GROWTH_METRICS.md`. Decide: **Patch `v1.2.5`** (e.g., Mini PiP Z-order fix if confirmed by testers) vs **Doc tweak** vs **Stop/pivot** | Evidence-based next step |

---

## 5. Short Post-Test Questions (Send Voluntarily After 5 Minutes)

Keep it to 5 quick questions — reply in 1 line each:

1. Did StreamLite open smoothly on the first try? (If not, what popped up — WebView2, SmartScreen, zip extraction, or something else?)
2. What was the **first thing that confused you** in the first 60 seconds?
3. Which features did you actually try? *(Launchpad · `+ Add Stream` · `F10` Mini PiP · `···` Controls · Docked Edge · `mpv` · SponsorBlock toggle)*
4. If you tried **`F10` Mini PiP** and clicked another app like Notepad, did StreamLite stay on top or slip behind it?
5. Will you keep using it over the next week — yes, maybe, or no (and why in one sentence)?

---

## 6. Success & Learning Criteria (Honest Benchmarks)

Because `n = 10`, focus on **clear patterns**, not percentages:

- **Activation signal:** ≥ **7 / 10** extract and reach the Launchpad without asking for help.
- **Usability signal:** ≥ **6 / 10** complete the 5-minute walkthrough (Launchpad + site + `F10` Mini PiP + `···` Controls).
- **Retention intent signal:** ≥ **4 / 10** voluntarily say they would keep using StreamLite next week.
- **Patch trigger (`v1.2.5`):** Any reproducible `P1` bug affecting ≥ 2 testers (or our confirmed Mini PiP Z-order bug reproduced by testers on other Windows builds).
- **Stop / rethink signal:** If ≥ 5 / 10 say *"I'd rather just keep using a browser tab / Edge PWA"*, pause feature work and rethink positioning or target audience before writing more code.

---

## 7. Known Disclosed Limitations Before Inviting Testers

Be upfront before anyone downloads:
- **Unsigned portable ZIP (`v1.2.4`):** Windows SmartScreen may show an *"unrecognized app"* prompt; users can verify SHA-256 against `SHA256SUMS.txt` or choose the Microsoft Store build (`v1.2.3`, pending `v1.2.4` update). Do **not** tell testers to disable Windows Defender.
- **WebView2 Evergreen Runtime required:** Built into Windows 11; older Windows 10 PCs may need Microsoft's runtime.
- **Known `v1.2.4` Mini PiP Z-order investigation:** On our Windows 11 test machine, `F10` Mini PiP rendered cleanly at `400–520 px` but did not set `WS_EX_TOPMOST` reliably above foreground Notepad — ask testers to report whether it stays on top for them (see [MINI_PIP_TOPMOST_INVESTIGATION.md](MINI_PIP_TOPMOST_INVESTIGATION.md)).
- **`F10` focus caveat:** When keyboard focus is inside the webpage itself, `F10` may be handled by the site/browser instead of StreamLite — clicking the title bar or `···` → `PiP` always works.
- **No hidden telemetry:** Every metric in `GROWTH_METRICS.md` is entered manually from voluntary tester replies and public release counts.
