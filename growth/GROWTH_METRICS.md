# StreamLite — Growth Metrics & Weekly Review Template

> **No fabricated baselines.** Every unverified or inaccessible metric is explicitly marked `Unavailable` until checked directly from its source. Zero intrusive tracking has been added to the StreamLite desktop app.

---

## 1. Current Baseline Snapshot (As of `2027-01-01`)

| Metric | Source (Privacy-Preserving) | Current Baseline | Notes / How to Obtain |
| :--- | :--- | :--- | :--- |
| **Website visits (`getstreamlite.vercel.app`)** | Vercel Web Analytics (already enabled via `/_vercel/insights/script.js` on the website only) | `Unavailable — not exported in CLI` | Open Vercel Dashboard → `getstreamlite` → **Analytics** tab (aggregate pageviews, referrers, countries; no personal profiles). |
| **Microsoft Store listing visits (`9PLT2DMBKMH5`, `v1.2.3`)** | Microsoft Partner Center | `Unavailable — requires Partner Center login` | Open Partner Center → Apps & games → **StreamLite** → **Analytics → Acquisition → Page views**. *(Note: Store serves `v1.2.3` while `v1.2.4` awaits certification.)* |
| **Microsoft Store acquisitions / installs** | Microsoft Partner Center | `Unavailable — requires Partner Center login` | Open Partner Center → **Analytics → Acquisition → Acquisitions** (filter by campaign/channel if using `?cid=` tags). |
| **GitHub repository visits & unique cloners** | GitHub Repo Traffic API / Insights | `Unavailable — not recorded here` | Open `github.com/raidodex/StreamLite` → **Insights → Traffic** (retains rolling 14-day window only!). Snapshot weekly. |
| **Portable ZIP release downloads (`v1.2.4`)** | GitHub Releases API (`gh release view v1.2.4`) | `0` *(baseline at launch, `2027-01-01`)* | Run `gh api repos/raidodex/StreamLite/releases/tags/v1.2.4 --jq '[.assets[]|{name,download_count}]'` (count only, no user identity). |
| **Open bug reports & feature requests** | GitHub Issues (`bug_report.yml`, `feature_request.yml`) | `0 logged in template` | Filter by label (`bug`, `enhancement`) and channel text (`Microsoft Store` vs `Portable`). |
| **Installation problems** | GitHub Issues + `raido.dex@gmail.com` + comments | `0 external reports yet` | Log manually in `USER_FEEDBACK_LOG.md` (tag: `WebView2`, `SmartScreen`, `Store`, `Launchpad`, `DRM`, `MiniPiP-ZOrder`). |
| **Repeat usage / retention** | **Not measurable in-app by design** | `Unavailable` | StreamLite has zero developer telemetry and zero accounts. Measure only via voluntary tester responses below. |

---

## 2. First 10 External Users Pilot — Manual Tracker (Zero Hidden Telemetry)

Populate strictly from **voluntary** tester replies and real observations. **Never invent entries or log personal emails/names/cookies.** Use anonymized IDs (`user-01`..`user-10`).

### Funnel Summary Rollup (Update as Testers Finish)

| Funnel Metric | Target Signal | Current Count (`n = 10`) | Notes |
| :--- | :---: | :---: | :--- |
| **People invited** | `10` | `0 / 10` | Tracked manually across Wave 1 (`#01–#03`) & Wave 2 (`#04–#10`) |
| **Downloaded (`v1.2.4` ZIP or Store `v1.2.3`)** | — | `0 / 10` | Self-reported confirmation or known handoff |
| **Successful first launch** | `≥ 7 / 10` | `0 / 10` | Reached Launchpad without getting blocked |
| **Completed 5-minute first-use test** | `≥ 6 / 10` | `0 / 10` | Finished `TESTER_QUICKSTART.md` steps 1–9 |
| **Reported feature usage (voluntary)** | — | `0` entries | Count per feature in table below |
| **Bugs reported** | — | `0` | Mirror reproducible issues into GitHub Issues & `USER_FEEDBACK_LOG.md` |
| **Feature requests reported** | — | `0` | Do **not** build unless multiple real users ask |
| **Willing to continue using StreamLite** | `≥ 4 / 10` | `0 / 10` | `Yes` only (`Maybe` and `No` tracked separately in notes) |

### Per-Tester Log (`user-01` to `user-10`)

| ID | Channel (`Portable v1.2.4` / `Store v1.2.3`) | OS (`Win10`/`Win11`) | Invited (`Y/N`) | Downloaded (`Y/N`) | First Launch OK (`Y/N`) | 5-Min Test Done (`Y/N`) | Features Used (Voluntary) | Mini PiP Above Notepad? (`Y`/`N`/`NT`) | Bugs / Friction | Feature Requests | Keep Using? (`Yes`/`Maybe`/`No`) |
| :--- | :--- | :--- | :---: | :---: | :---: | :---: | :--- | :---: | :--- | :--- | :---: |
| `user-01` | — | — | N | N | — | — | — | — | — | — | — |
| `user-02` | — | — | N | N | — | — | — | — | — | — | — |
| `user-03` | — | — | N | N | — | — | — | — | — | — | — |
| `user-04` | — | — | N | N | — | — | — | — | — | — | — |
| `user-05` | — | — | N | N | — | — | — | — | — | — | — |
| `user-06` | — | — | N | N | — | — | — | — | — | — | — |
| `user-07` | — | — | N | N | — | — | — | — | — | — | — |
| `user-08` | — | — | N | N | — | — | — | — | — | — | — |
| `user-09` | — | — | N | N | — | — | — | — | — | — | — |
| `user-10` | — | — | N | N | — | — | — | — | — | — | — |

### Privacy-Preserving Attribution Tip (Optional)
If you want to tell *which* campaign brought Store visitors without adding tracking to the desktop app:
- Microsoft Partner Center supports standard **`?cid=` campaign IDs** on Store links (e.g. `?cid=rd_site`, `?cid=rd_carousel`, `?cid=rd_devto`, `?cid=rd_reddit`).
- Aggregate counts stay inside Microsoft Partner Center with zero cookies or telemetry inside StreamLite itself. *(Confirm Partner Center supports custom campaign ID reporting for your listing before relying on them.)*

---

## 3. Bi-Weekly / Campaign Tracking Table

| Week / Window | Website Visits (Vercel) | Store Page Views (PC) | Store Acquisitions (PC) | GitHub Visits (14d) | Portable `v1.2.4` Downloads | Bugs Filed | Features Filed | Top Referrer |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Baseline (`2027-01-01`) | — | — | — | — | `0` | `0` | `0` | — |
| Week 1 (Days 1–7) | — | — | — | — | — | — | — | — |
| Week 2 (Days 8–14) | — | — | — | — | — | — | — | — |

---

## 4. Weekly Review Template

Copy this block each week (Day 7, Day 14, and ongoing):

```markdown
### Weekly Review — [Start Date] to [End Date]

1. **What brought people in?**
   - Top 2–3 traffic sources (Vercel referrers / Partner Center channels / GitHub referring sites):
   - Which post/format drove actual *clicks or replies* (not just views)?

2. **What made them install?**
   - Conversion notes (Website → Store CTA, Store Page Views → Acquisitions):
   - Phrases or features users specifically cited ("F10 Mini PiP", "clean Launchpad", "no work tabs", "Docked Edge", etc.):

3. **Where did they get stuck?**
   - Top installation, WebView2, SmartScreen, DRM, or first-run friction points:
   - Any repeated question that belongs in the FAQ or README?

4. **What did they use?**
   - Features mentioned in real feedback (Launchpad tiles, Mini PiP, Docked Edge, SponsorBlock toggle, mpv handoff, Auto 60 Hz):
   - Features ignored or misunderstood:

5. **What should we change next?**
   - One doc/website change to ship this week:
   - One product bug/UX fix justified by real feedback:
   - One distribution channel to double down on (and one to drop):
```
