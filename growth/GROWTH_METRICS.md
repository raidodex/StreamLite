# StreamLite — Growth Metrics & Weekly Review Template

> **No fabricated baselines.** Every unverified or inaccessible metric is explicitly marked `Unavailable` until checked directly from its source. Zero intrusive tracking has been added to the StreamLite desktop app.

---

## 1. Current Baseline Snapshot (As of `2027-01-01`)

| Metric | Source (Privacy-Preserving) | Current Baseline | Notes / How to Obtain |
| :--- | :--- | :--- | :--- |
| **Website visits (`getstreamlite.vercel.app`)** | Vercel Web Analytics (already enabled via `/_vercel/insights/script.js` on the website only) | `Unavailable — not exported in CLI` | Open Vercel Dashboard → `getstreamlite` → **Analytics** tab (aggregate pageviews, referrers, countries; no personal profiles). |
| **Microsoft Store listing visits (`9PLT2DMBKMH5`)** | Microsoft Partner Center | `Unavailable — requires Partner Center login` | Open Partner Center → Apps & games → **StreamLite** → **Analytics → Acquisition → Page views**. |
| **Microsoft Store acquisitions / installs** | Microsoft Partner Center | `Unavailable — requires Partner Center login` | Open Partner Center → **Analytics → Acquisition → Acquisitions** (filter by campaign/channel if using `?cid=` tags). |
| **GitHub repository visits & unique cloners** | GitHub Repo Traffic API / Insights | `Unavailable — not recorded here` | Open `github.com/raidodex/StreamLite` → **Insights → Traffic** (retains rolling 14-day window only!). Snapshot weekly. |
| **Portable ZIP release downloads (`v1.2.3`)** | GitHub Releases API (`gh release view v1.2.3`) | `Check live via gh api` | Run `gh api repos/raidodex/StreamLite/releases --jq '.[0] | {tag:.tag_name, assets:[.assets[]|{name,download_count}]}'` (count only, no user identity). |
| **Open bug reports & feature requests** | GitHub Issues (`bug_report.yml`, `feature_request.yml`) | `0 logged in template` | Filter by label (`bug`, `enhancement`) and channel text (`Microsoft Store` vs `Portable`). |
| **Installation problems** | GitHub Issues + `raido.dex@gmail.com` + comments | `Unavailable — not yet tracked` | Log manually in `USER_FEEDBACK_LOG.md` (tag: `WebView2`, `SmartScreen`, `Store`, `Launchpad`, `DRM`). |
| **Repeat usage / retention** | **Not measurable in-app by design** | `Unavailable` | StreamLite has zero developer telemetry and zero accounts. Proxy only via Partner Center **Usage** reports (aggregate OS-level Store metrics if enabled) or voluntary user feedback. |

### Privacy-Preserving Attribution Tip (Optional)
If you want to tell *which* campaign brought Store visitors without adding tracking to the desktop app:
- Microsoft Partner Center supports standard **`?cid=` campaign IDs** on Store links (e.g. `?cid=rd_site`, `?cid=rd_reel005`, `?cid=rd_devto`, `?cid=rd_reddit`).
- Aggregate counts stay inside Microsoft Partner Center with zero cookies or telemetry inside StreamLite itself. *(Confirm Partner Center supports custom campaign ID reporting for your listing before relying on them.)*

---

## 2. Bi-Weekly / Campaign Tracking Table

| Week / Window | Website Visits (Vercel) | Store Page Views (PC) | Store Acquisitions (PC) | GitHub Visits (14d) | Portable ZIP Downloads | Bugs Filed | Features Filed | Top Referrer |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Baseline (`YYYY-MM-DD`) | — | — | — | — | — | — | — | — |
| Week 1 (Days 1–7) | — | — | — | — | — | — | — | — |
| Week 2 (Days 8–14) | — | — | — | — | — | — | — | — |

---

## 3. Weekly Review Template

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
