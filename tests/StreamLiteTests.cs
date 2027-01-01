using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using StreamLite;

namespace StreamLiteTests
{
    static class TestRunner
    {
        static int _passed = 0;
        static int _failed = 0;

        static void AssertTrue(bool cond, string name)
        {
            if (cond) { _passed++; Console.WriteLine("[PASS] " + name); }
            else { _failed++; Console.WriteLine("[FAIL] " + name); }
        }

        static void AssertEqual(string expected, string actual, string name)
        {
            if (string.Equals(expected, actual, StringComparison.Ordinal))
            { _passed++; Console.WriteLine("[PASS] " + name); }
            else
            {
                _failed++;
                Console.WriteLine(string.Format("[FAIL] {0}: expected <{1}>, got <{2}>", name, expected ?? "null", actual ?? "null"));
            }
        }

        static List<List<string>> ParseSpyLog(string logPath)
        {
            var invocations = new List<List<string>>();
            if (!File.Exists(logPath)) return invocations;
            List<string> cur = null;
            foreach (string line in File.ReadAllLines(logPath, Encoding.UTF8))
            {
                if (line.StartsWith("RAW_CMD=", StringComparison.Ordinal))
                {
                    cur = new List<string>();
                }
                else if (line.StartsWith("ARG[", StringComparison.Ordinal) && cur != null)
                {
                    int eq = line.IndexOf('=');
                    if (eq >= 0) cur.Add(line.Substring(eq + 1));
                }
                else if (line == "---END---" && cur != null)
                {
                    invocations.Add(cur);
                    cur = null;
                }
            }
            return invocations;
        }

        static string RunArgSpyProcess(string spyExe, string args, string spyLogPath, string mockStdout)
        {
            var psi = new ProcessStartInfo(spyExe, args)
            {
                UseShellExecute = false,
                RedirectStandardOutput = mockStdout != null,
                CreateNoWindow = true
            };
            psi.EnvironmentVariables["STREAMLITE_TEST_SPY_LOG"] = spyLogPath;
            if (mockStdout != null)
                psi.EnvironmentVariables["STREAMLITE_TEST_YTDLP_OUT"] = mockStdout;
            else
                psi.EnvironmentVariables.Remove("STREAMLITE_TEST_YTDLP_OUT");

            using (var pr = Process.Start(psi))
            {
                string output = mockStdout != null ? pr.StandardOutput.ReadToEnd() : "";
                if (!pr.WaitForExit(10000) || pr.ExitCode != 0)
                    throw new InvalidOperationException("ArgSpy process failed");
                return output;
            }
        }

        static void RunProcessIntegrationTests()
        {
            string exeDir = Path.GetDirectoryName(typeof(TestRunner).Assembly.Location) ?? ".";
            string spyExe = Environment.GetEnvironmentVariable("STREAMLITE_ARGSPY_EXE");
            if (string.IsNullOrEmpty(spyExe)) spyExe = Path.Combine(exeDir, "ArgSpy.exe");
            AssertTrue(File.Exists(spyExe), "Integration prerequisite: ArgSpy.exe exists at " + spyExe);
            if (!File.Exists(spyExe)) return;

            string tempRoot = Path.Combine(Path.GetTempPath(), "StreamLiteTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempRoot);
            string cfgWithSpaceAndSlash = Path.Combine(tempRoot, "My Profile") + "\\";
            string cacheWithSpaceAndSlash = Path.Combine(tempRoot, "YT Cache") + "\\";
            try
            {
                // A. Resolved 2-stream handoff with spaces/%20, quotes, control chars, Unicode & trailing backslash in title
                string logA = Path.Combine(tempRoot, "spy_a.log");
                string mockOutA = "https://rr3---sn.example.com/videoplayback?mime=video%2Fwebm&redir=https%3A%2F%2Fcdn.example%2Fv\n"
                                + "https://rr3---sn.example.com/audioplayback?x=%20&lang=en\n";
                bool okA = StreamLiteSecurity.ExecuteMediaHandoff(
                    "https://www.youtube.com/watch?v=u123&q=hello world&x=%20",
                    "Caf\u00e9 \u65e5\u672c\u8a9e \"Hero\" \r\n \\ · StreamLite",
                    cfgWithSpaceAndSlash,
                    cacheWithSpaceAndSlash,
                    spyExe, spyExe, @"C:\Tools\Node Dir\node.exe",
                    "bestvideo+bestaudio",
                    42,
                    true,
                    (exe, yArgs) => RunArgSpyProcess(exe, yArgs, logA, mockOutA),
                    (exe, mArgs) => RunArgSpyProcess(exe, mArgs, logA, null));
                AssertTrue(okA, "ArgSpy Case A: ExecuteMediaHandoff returns true for spaces/%20/Unicode/trailing-backslash");

                var invA = ParseSpyLog(logA);
                AssertEqual("2", invA.Count.ToString(), "ArgSpy Case A: spawns ytdlp then mpv (2 OS processes)");
                if (invA.Count == 2)
                {
                    var yArgv = invA[0];
                    var mArgv = invA[1];
                    AssertEqual(cacheWithSpaceAndSlash.TrimEnd('\\') + "\\", yArgv[yArgv.IndexOf("--cache-dir") + 1], "ArgSpy Case A: ytdlp --cache-dir preserves space and trailing backslash via CommandLineToArgvW");
                    AssertEqual("--", yArgv[yArgv.Count - 2], "ArgSpy Case A: ytdlp puts -- before target URL");
                    AssertEqual("https://www.youtube.com/watch?v=u123&q=hello%20world&x=%20", yArgv[yArgv.Count - 1], "ArgSpy Case A: ytdlp receives space-encoded normalized URL cleanly");

                    AssertEqual("--config-dir=" + cfgWithSpaceAndSlash, mArgv[0], "ArgSpy Case A: mpv --config-dir preserves spaces and trailing backslash without breaking subsequent argv");
                    AssertEqual("--start=42", mArgv[1], "ArgSpy Case A: mpv preserves --start=42");
                    AssertEqual("--force-media-title=Caf\u00e9 \u65e5\u672c\u8a9e 'Hero'  \\", mArgv[2], "ArgSpy Case A: mpv title keeps Unicode & trailing backslash intact without quote breakout");
                    AssertEqual("--audio-file=https://rr3---sn.example.com/audioplayback?x=%20&lang=en", mArgv[3], "ArgSpy Case A: mpv receives normalized resolved audio URL");
                    AssertEqual("--", mArgv[4], "ArgSpy Case A: mpv keeps -- end-of-options delimiter intact");
                    AssertEqual("https://rr3---sn.example.com/videoplayback?mime=video%2Fwebm&redir=https%3A%2F%2Fcdn.example%2Fv", mArgv[5], "ArgSpy Case A: mpv receives normalized redirected video URL");
                }

                // B. Malicious yt-dlp output (flag injection on line 2 + file:// URL + >2 lines) forces safe fallback
                string[] badYtdlpOutputs = new[]
                {
                    "https://cdn.example.com/good.mp4\n--gpu-launcher=calc.exe\n",
                    "https://cdn.example.com/good.mp4\nfile:///C:/Windows/System32/cmd.exe\n",
                    "javascript:alert(1)\n",
                    "https://cdn.example.com/1.mp4\nhttps://cdn.example.com/2.m4a\n--extra-injected\n",
                };
                for (int i = 0; i < badYtdlpOutputs.Length; i++)
                {
                    string logB = Path.Combine(tempRoot, "spy_b_" + i + ".log");
                    bool okB = StreamLiteSecurity.ExecuteMediaHandoff(
                        "https://www.youtube.com/watch?v=safe99",
                        "Safe \\ Title",
                        cfgWithSpaceAndSlash,
                        cacheWithSpaceAndSlash,
                        spyExe, spyExe, null, "best", 0, true,
                        (exe, yArgs) => RunArgSpyProcess(exe, yArgs, logB, badYtdlpOutputs[i]),
                        (exe, mArgs) => RunArgSpyProcess(exe, mArgs, logB, null));
                    AssertTrue(okB, "ArgSpy Case B" + i + ": falls back cleanly without crash");
                    var invB = ParseSpyLog(logB);
                    AssertEqual("2", invB.Count.ToString(), "ArgSpy Case B" + i + ": executes fallback mpv without accepting malicious resolved line");
                    if (invB.Count == 2)
                    {
                        var mArgv = invB[1];
                        AssertTrue(!mArgv.Exists(a => a.IndexOf("--gpu-launcher", StringComparison.OrdinalIgnoreCase) >= 0), "ArgSpy Case B" + i + ": zero injected --gpu-launcher in mpv argv");
                        AssertTrue(!mArgv.Exists(a => a.IndexOf("file://", StringComparison.OrdinalIgnoreCase) >= 0), "ArgSpy Case B" + i + ": zero file:// in mpv argv");
                        AssertTrue(!mArgv.Exists(a => a.IndexOf("cdn.example.com", StringComparison.OrdinalIgnoreCase) >= 0), "ArgSpy Case B" + i + ": rejects partial contaminated batch completely");
                        AssertEqual("--", mArgv[mArgv.Count - 2], "ArgSpy Case B" + i + ": fallback mpv passes -- delimiter");
                        AssertEqual("https://www.youtube.com/watch?v=safe99", mArgv[mArgv.Count - 1], "ArgSpy Case B" + i + ": fallback mpv receives original validated page URL");
                    }
                }

                // C. Malicious launch URLs & schemes never spawn ANY child process
                string[] blockedUrls = new[]
                {
                    "",
                    "--gpu-launcher=calc.exe",
                    "https://example.com/\" --script-opts=x",
                    "https://example.com/\t--evil",
                    "https://example.com/\r\n--evil",
                    "javascript:alert(1)",
                    "file:///C:/Windows/System32/calc.exe",
                    "data:text/html,<script>1</script>",
                    "ftp://example.com/file.mp4",
                };
                string logC = Path.Combine(tempRoot, "spy_c.log");
                int spawnedCount = 0;
                foreach (string bad in blockedUrls)
                {
                    bool launched = StreamLiteSecurity.ExecuteMediaHandoff(
                        bad, "Bad", cfgWithSpaceAndSlash, cacheWithSpaceAndSlash, spyExe, spyExe, null, "best", 0, true,
                        (e, a) => { spawnedCount++; return ""; },
                        (e, a) => { spawnedCount++; });
                    AssertTrue(!launched, "ArgSpy Case C: blocks launch for <" + (bad ?? "null").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t") + ">");
                }
                AssertEqual("0", spawnedCount.ToString(), "ArgSpy Case C: zero child processes spawned for all blocked inputs");
            }
            finally
            {
                try { if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, true); } catch { }
            }
        }

        public static int Main()
        {
            string norm;

            // 1. Strict HTTP/HTTPS URL normalization & CLI injection blocking
            AssertTrue(StreamLiteSecurity.TryNormalizeHttpUrl("https://www.youtube.com/watch?v=dQw4w9WgXcQ", out norm), "Accepts clean YouTube HTTPS URL");
            AssertTrue(StreamLiteSecurity.TryNormalizeHttpUrl("http://localhost:8080/stream", out norm), "Accepts local HTTP stream URL");

            AssertTrue(!StreamLiteSecurity.TryNormalizeHttpUrl("", out norm), "Rejects empty URL");
            AssertTrue(!StreamLiteSecurity.TryNormalizeHttpUrl("httpfake:evil", out norm), "Rejects httpfake: scheme lookalike");
            AssertTrue(!StreamLiteSecurity.TryNormalizeHttpUrl("javascript:alert(1)", out norm), "Rejects javascript: URI");
            AssertTrue(!StreamLiteSecurity.TryNormalizeHttpUrl("file:///C:/Windows/System32/cmd.exe", out norm), "Rejects file: URI");
            AssertTrue(!StreamLiteSecurity.TryNormalizeHttpUrl("--gpu-launcher=calc.exe", out norm), "Rejects leading-dash flag injection");
            AssertTrue(!StreamLiteSecurity.TryNormalizeHttpUrl("https://example.com/\" --script-opts=x", out norm), "Rejects raw embedded quote breakout");
            AssertTrue(!StreamLiteSecurity.TryNormalizeHttpUrl("https://example.com/watch\r\n--evil", out norm), "Rejects newline injection");

            // 2. Navigation target normalization
            string nav;
            AssertTrue(StreamLiteSecurity.TryNormalizeNavigationTarget("https://diag.streamlite.local/home.html", out nav), "Allows built-in home URL");
            AssertTrue(StreamLiteSecurity.TryNormalizeNavigationTarget("edge://gpu", out nav), "Allows exact edge://gpu internal diagnostic");
            AssertTrue(!StreamLiteSecurity.TryNormalizeNavigationTarget("edge://settings/reset", out nav), "Blocks arbitrary edge:// settings pages");
            AssertTrue(!StreamLiteSecurity.TryNormalizeNavigationTarget("javascript:fetch('/x')", out nav), "Blocks javascript: in navigation box");
            AssertTrue(!StreamLiteSecurity.TryNormalizeNavigationTarget("javascript:alert(1)", out nav), "Blocks slashless javascript:alert(1) in navigation box");
            AssertTrue(!StreamLiteSecurity.TryNormalizeNavigationTarget("vbscript:msgbox(1)", out nav), "Blocks vbscript: in navigation box");
            AssertTrue(!StreamLiteSecurity.TryNormalizeNavigationTarget("ms-settings:about", out nav), "Blocks ms-settings: URI in navigation box");
            AssertTrue(!StreamLiteSecurity.TryNormalizeNavigationTarget("data:text/html,<script>alert(1)</script>", out nav), "Blocks data: in navigation box");
            AssertTrue(StreamLiteSecurity.TryNormalizeNavigationTarget("youtube.com", out nav) && nav.StartsWith("https://youtube.com"), "Upgrades bare domain to HTTPS");
            AssertTrue(StreamLiteSecurity.TryNormalizeNavigationTarget("ambient rain sleep", out nav) && nav.Contains("search_query=ambient"), "Converts plain phrase into YouTube search query");

            // 2b. CLI --url & top-level WebView2 redirect policy regression tests
            string cliUrl;
            AssertTrue(StreamLiteSecurity.TryNormalizeCliUrl("https://www.youtube.com/watch?v=dQw4w9WgXcQ", out cliUrl), "CLI accepts valid YouTube HTTPS URL");
            AssertTrue(StreamLiteSecurity.TryNormalizeCliUrl("https://www.netflix.com/browse", out cliUrl), "CLI accepts valid Netflix HTTPS URL");
            AssertTrue(StreamLiteSecurity.TryNormalizeCliUrl("https://www.primevideo.com/region/eu/", out cliUrl), "CLI accepts valid Prime Video HTTPS URL");
            AssertTrue(StreamLiteSecurity.TryNormalizeCliUrl("http://localhost:8080/live", out cliUrl), "CLI accepts valid localhost HTTP URL");
            AssertTrue(StreamLiteSecurity.TryNormalizeCliUrl("youtube.com/watch?v=abc", out cliUrl) && cliUrl == "https://youtube.com/watch?v=abc", "CLI upgrades valid bare domain to HTTPS");

            string[] badCliInputs = new[]
            {
                "",
                "   ",
                "javascript:alert(1)",
                "vbscript:msgbox(1)",
                "file:///C:/Windows/win.ini",
                "file:C:\\Windows\\win.ini",
                "data:text/html,<script>1</script>",
                "ftp://example.com/file.mp4",
                "ms-settings:about",
                "edge://settings/reset",
                "httpfake:evil",
                "https://..",
                "https://.com",
                "http://[invalid",
                "://noscheme",
                "not a valid url",
                "plainwords",
                "--gpu-launcher=calc",
                "https://www.youtube.com/\tfoo",
                "https://www.youtube.com/\r\nfoo",
                "\x01https://www.youtube.com/",
                "https://www.youtube.com/\0"
            };
            foreach (string badCli in badCliInputs)
            {
                AssertTrue(!StreamLiteSecurity.TryNormalizeCliUrl(badCli, out cliUrl),
                    "CLI rejects invalid --url target <" + (badCli ?? "null").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t").Replace("\0", "\\0").Replace("\x01", "\\x01") + ">");
            }

            var sValidYt = StreamLiteSecurity.ResolveStartupArgs(new[] { "--url", "https://www.youtube.com/watch?v=dQw4w9WgXcQ" }, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl);
            AssertEqual("https://www.youtube.com/watch?v=dQw4w9WgXcQ", sValidYt.StartUrl, "ResolveStartupArgs keeps valid YouTube --url");
            AssertTrue(!sValidYt.RejectedCliUrl, "ResolveStartupArgs marks valid YouTube --url as accepted");

            var sValidEq = StreamLiteSecurity.ResolveStartupArgs(new[] { "--url=https://www.netflix.com/browse" }, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl);
            AssertEqual("https://www.netflix.com/browse", sValidEq.StartUrl, "ResolveStartupArgs supports --url= valid Netflix URL");
            AssertTrue(!sValidEq.RejectedCliUrl, "ResolveStartupArgs marks --url= valid Netflix URL as accepted");

            var sMissingEnd = StreamLiteSecurity.ResolveStartupArgs(new[] { "--url" }, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl);
            AssertEqual(StreamLiteForm.HomeUrl, sMissingEnd.StartUrl, "ResolveStartupArgs falls back to HomeUrl on dangling --url");
            AssertTrue(sMissingEnd.RejectedCliUrl, "ResolveStartupArgs flags missing --url argument at end");

            var sMissingBeforeFlag = StreamLiteSecurity.ResolveStartupArgs(new[] { "--verify", "--url", "--home" }, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl);
            AssertEqual(StreamLiteForm.HomeUrl, sMissingBeforeFlag.StartUrl, "ResolveStartupArgs preserves --home when --url lacks value before flag");
            AssertTrue(!string.IsNullOrEmpty(sMissingBeforeFlag.VerifyPath) && sMissingBeforeFlag.VerifyPath != "--url", "ResolveStartupArgs does not consume --url as --verify file path");
            AssertTrue(sMissingBeforeFlag.RejectedCliUrl, "ResolveStartupArgs flags missing --url value before --home");

            var sVerifyHome = StreamLiteSecurity.ResolveStartupArgs(new[] { "--verify", "--home" }, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl);
            AssertEqual(StreamLiteForm.HomeUrl, sVerifyHome.StartUrl, "ResolveStartupArgs preserves --home after bare --verify");
            AssertTrue(!string.IsNullOrEmpty(sVerifyHome.VerifyPath) && sVerifyHome.VerifyPath != "--home", "ResolveStartupArgs assigns default report path instead of swallowing --home");

            var sBadJs = StreamLiteSecurity.ResolveStartupArgs(new[] { "--url", "javascript:alert(1)" }, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl);
            AssertEqual(StreamLiteForm.HomeUrl, sBadJs.StartUrl, "ResolveStartupArgs rejects javascript: --url and falls back to HomeUrl");
            AssertTrue(sBadJs.RejectedCliUrl, "ResolveStartupArgs flags rejected javascript: --url");

            var sBadCtrl = StreamLiteSecurity.ResolveStartupArgs(new[] { "--url", "https://www.primevideo.com/\t--evil" }, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl);
            AssertEqual(StreamLiteForm.HomeUrl, sBadCtrl.StartUrl, "ResolveStartupArgs rejects control-char --url and falls back to HomeUrl");
            AssertTrue(sBadCtrl.RejectedCliUrl, "ResolveStartupArgs flags rejected control-char --url");

            var sPosBad = StreamLiteSecurity.ResolveStartupArgs(new[] { "javascript:alert(1)" }, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl);
            AssertEqual(StreamLiteForm.HomeUrl, sPosBad.StartUrl, "ResolveStartupArgs ignores positional invalid scheme");
            AssertTrue(sPosBad.RejectedCliUrl, "ResolveStartupArgs flags rejected positional invalid scheme");

            AssertTrue(StreamLiteSecurity.IsAllowedWebViewTopLevelUri("https://www.primevideo.com/"), "TopLevel allows HTTPS URL");
            AssertTrue(StreamLiteSecurity.IsAllowedWebViewTopLevelUri("about:blank"), "TopLevel allows about:blank");
            AssertTrue(StreamLiteSecurity.IsAllowedWebViewTopLevelUri("edge://gpu"), "TopLevel allows allowlisted edge://gpu");
            AssertTrue(!StreamLiteSecurity.IsAllowedWebViewTopLevelUri("edge://settings"), "TopLevel blocks arbitrary edge://settings");
            AssertTrue(!StreamLiteSecurity.IsAllowedWebViewTopLevelUri("file:///C:/Windows/win.ini"), "TopLevel blocks file:// redirect");
            AssertTrue(!StreamLiteSecurity.IsAllowedWebViewTopLevelUri("javascript:alert(1)"), "TopLevel blocks javascript: redirect");
            AssertTrue(!StreamLiteSecurity.IsAllowedWebViewTopLevelUri("data:text/html,<h1>x</h1>"), "TopLevel blocks data: top-level redirect");
            AssertTrue(!StreamLiteSecurity.IsAllowedWebViewTopLevelUri("ms-settings:about"), "TopLevel blocks ms-settings: redirect");

            // 3. mpv & yt-dlp CLI formatter safety
            string yArgs = StreamLiteSecurity.FormatYtdlpArgs(@"C:\cache\", @"C:\node.exe", "best", "https://www.youtube.com/watch?v=abc123");
            AssertTrue(yArgs != null && yArgs.Contains(" -g -- \"https://www.youtube.com/watch?v=abc123\""), "FormatYtdlpArgs inserts -- end-of-options delimiter");
            AssertTrue(StreamLiteSecurity.FormatYtdlpArgs(@"C:\cache", null, "best", "https://evil.com\" --exec calc") == null, "FormatYtdlpArgs blocks quote breakout");

            string mpvTitle = StreamLiteSecurity.SanitizeMediaTitle("Demo \"Quote\" \r\n Video · StreamLite");
            AssertEqual("Demo 'Quote'  Video", mpvTitle, "SanitizeMediaTitle replaces quotes & strips controls");

            string mpvRes = StreamLiteSecurity.FormatMpvResolvedArgs(@"C:\cfg", 42, "Demo \"T\" Video", "https://cdn.example.com/v.mp4", "https://cdn.example.com/a.m4a");
            AssertTrue(mpvRes != null && mpvRes.Contains("--audio-file=\"https://cdn.example.com/a.m4a\" -- \"https://cdn.example.com/v.mp4\""), "FormatMpvResolvedArgs uses -- delimiter & safe title");
            AssertTrue(StreamLiteSecurity.FormatMpvFallbackArgs(@"C:\cfg", null, null, "best", 0, "--player-operation-mode=pseudo-gui") == null, "FormatMpvFallbackArgs rejects flag URL");

            // 4. GitHub updater JSON parser
            string tag, url;
            StreamLiteSecurity.TryParseLatestReleaseJson(
                "{\"tag_name\":\"v1.2.1\",\"html_url\":\"https://github.com/raidodex/StreamLite/releases/tag/v1.2.1\"}",
                "https://github.com/raidodex/StreamLite/releases/latest",
                out tag, out url);
            AssertEqual("v1.2.1", tag, "Parses valid release tag_name");
            AssertEqual("https://github.com/raidodex/StreamLite/releases/tag/v1.2.1", url, "Accepts valid GitHub release URL");

            StreamLiteSecurity.TryParseLatestReleaseJson(
                "{\"tag_name\":\"v9.9.9\",\"html_url\":\"https://spoof.invalid/releases/tag/v9.9.9\"}",
                "https://github.com/raidodex/StreamLite/releases/latest",
                out tag, out url);
            AssertEqual("https://github.com/raidodex/StreamLite/releases/latest", url, "Falls back safely on non-GitHub release URL");

            // 5. WebView2 WebMessage origin & payload security boundary
            StreamLiteSecurity.WebMessageCommand wmCmd;
            string goodAddJson = "{\"type\":\"addSite\",\"name\":\"Jellyfin\",\"url\":\"https://app.jellyfin.local/web\"}";
            string goodRmJson = "{\"type\":\"removeSite\",\"url\":\"https://app.jellyfin.local/web\"}";
            string goodStatJson = "{\"type\":\"stat\",\"w\":1280,\"h\":720,\"tot\":1200,\"drop\":2,\"ks\":\"Pure Mode\"}";

            AssertTrue(StreamLiteSecurity.TryParseWebMessage(StreamLiteForm.HomeUrl, goodAddJson, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl, out wmCmd)
                && wmCmd != null
                && wmCmd.Kind == StreamLiteSecurity.WebMessageKind.AddSite
                && wmCmd.SiteName == "Jellyfin"
                && wmCmd.SiteUrl == "https://app.jellyfin.local/web",
                "WebMessage accepts addSite from exact trusted HomeUrl");

            AssertTrue(StreamLiteSecurity.TryParseWebMessage("HTTPS://DIAG.STREAMLITE.LOCAL:443/home.html", goodRmJson, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl, out wmCmd)
                && wmCmd != null
                && wmCmd.Kind == StreamLiteSecurity.WebMessageKind.RemoveSite
                && wmCmd.SiteUrl == "https://app.jellyfin.local/web",
                "WebMessage normalizes scheme/host/default-port when validating removeSite from trusted HomeUrl");

            AssertTrue(StreamLiteSecurity.TryParseWebMessage("https://www.youtube.com/watch?v=abc", goodStatJson, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl, out wmCmd)
                && wmCmd != null
                && wmCmd.Kind == StreamLiteSecurity.WebMessageKind.Stat
                && wmCmd.VideoW == 1280 && wmCmd.VideoH == 720,
                "WebMessage accepts valid stat message from allowed HTTPS playback page");

            AssertTrue(StreamLiteSecurity.TryParseWebMessage(StreamLiteForm.LabUrl, goodStatJson, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl, out wmCmd)
                && wmCmd != null && wmCmd.Kind == StreamLiteSecurity.WebMessageKind.Stat,
                "WebMessage accepts valid stat message from built-in LabUrl");

            string[] untrustedHomeOrigins = new[]
            {
                null,
                "",
                "   ",
                "about:blank",
                "null",
                "/home.html",
                "file:///C:/Users/Public/home.html",
                "javascript:alert(1)",
                "data:text/html,<h1>x</h1>",
                "http://diag.streamlite.local/home.html",
                "https://diag.streamlite.local:8443/home.html",
                "https://diag.streamlite.local/lab.html",
                "https://diag.streamlite.local/",
                "https://diag.streamlite.local/home.html/extra",
                "https://diag.streamlite.local/home.html?foo=1",
                "https://diag.streamlite.local/home.html#bar",
                "https://user@diag.streamlite.local/home.html",
                "https://evil.diag.streamlite.local/home.html",
                "https://diag.streamlite.local.attacker.example/home.html",
                "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                "https://example.com/home.html",
                "https://diag.streamlite.local/home.html\r\n"
            };
            foreach (string badSrc in untrustedHomeOrigins)
            {
                string escSrc = (badSrc ?? "null").Replace("\r", "\\r").Replace("\n", "\\n");
                AssertTrue(!StreamLiteSecurity.TryParseWebMessage(badSrc, goodAddJson, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl, out wmCmd),
                    "WebMessage blocks unauthorized addSite from source <" + escSrc + ">");
                AssertTrue(!StreamLiteSecurity.TryParseWebMessage(badSrc, goodRmJson, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl, out wmCmd),
                    "WebMessage blocks unauthorized removeSite from source <" + escSrc + ">");
            }

            string[] badStatSources = new[]
            {
                null, "", "about:blank", "file:///C:/win.ini", "javascript:alert(1)", "data:text/html,1", "/relative/path", "http://[invalid"
            };
            foreach (string badStatSrc in badStatSources)
            {
                AssertTrue(!StreamLiteSecurity.TryParseWebMessage(badStatSrc, goodStatJson, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl, out wmCmd),
                    "WebMessage blocks stat message from non-HTTP/malformed source <" + (badStatSrc ?? "null") + ">");
            }

            string[] badHomePayloads = new[]
            {
                null,
                "",
                "[]",
                "\"string\"",
                "{not valid json",
                "{}",
                "{\"type\":123}",
                "{\"type\":\"execCommand\",\"cmd\":\"calc\"}",
                "{\"type\":\"addSite\"}",
                "{\"type\":\"addSite\",\"name\":\"\",\"url\":\"https://example.com\"}",
                "{\"type\":\"addSite\",\"name\":123,\"url\":\"https://example.com\"}",
                "{\"type\":\"addSite\",\"name\":\"Evil\\nInject\",\"url\":\"https://example.com\"}",
                "{\"type\":\"addSite\",\"name\":\"" + new string('A', 65) + "\",\"url\":\"https://example.com\"}",
                "{\"type\":\"addSite\",\"name\":\"Evil\",\"url\":\"javascript:alert(1)\"}",
                "{\"type\":\"addSite\",\"name\":\"Evil\",\"url\":\"file:///C:/Windows/cmd.exe\"}",
                "{\"type\":\"addSite\",\"name\":\"Evil\",\"url\":\"https://evil.com|pipe\"}",
                "{\"type\":\"removeSite\",\"url\":\"javascript:alert(1)\"}",
                "{\"type\":\"stat\",\"w\":-5,\"h\":720}",
                "{\"type\":\"stat\",\"w\":\"notanumber\"}",
                "{\"type\":\"stat\",\"w\":1280,\"ks\":123}",
                new string('x', 4100)
            };
            foreach (string badJson in badHomePayloads)
            {
                string label = badJson == null ? "null" : (badJson.Length > 40 ? badJson.Substring(0, 40) + "..." : badJson);
                AssertTrue(!StreamLiteSecurity.TryParseWebMessage(StreamLiteForm.HomeUrl, badJson, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl, out wmCmd),
                    "WebMessage rejects malformed/invalid payload <" + label + ">");
            }

            RunProcessIntegrationTests();

            // Regression tests for RunStdoutProcessWithTimeout (prevents ReadToEnd deadlock/hang before WaitForExit)
            var swTimeout = System.Diagnostics.Stopwatch.StartNew();
            string timedOutRes = StreamLiteSecurity.RunStdoutProcessWithTimeout(
                "powershell.exe",
                "-NoProfile -NonInteractive -Command \"Start-Sleep -Seconds 6\"",
                300);
            swTimeout.Stop();
            AssertTrue(timedOutRes == null && swTimeout.ElapsedMilliseconds < 3000,
                "RunStdoutProcessWithTimeout enforces timeout and kills hung child (" + swTimeout.ElapsedMilliseconds + "ms)");

            string fastOut = StreamLiteSecurity.RunStdoutProcessWithTimeout(
                "powershell.exe",
                "-NoProfile -NonInteractive -Command \"Write-Output 'https://example.com/video.mp4'\"",
                5000);
            AssertTrue(fastOut != null && fastOut.Trim() == "https://example.com/video.mp4",
                "RunStdoutProcessWithTimeout captures stdout cleanly on success");

            string errExit = StreamLiteSecurity.RunStdoutProcessWithTimeout(
                "powershell.exe",
                "-NoProfile -NonInteractive -Command \"Write-Output 'https://example.com/bad.mp4'; exit 2\"",
                5000);
            AssertTrue(errExit == null,
                "RunStdoutProcessWithTimeout returns null on non-zero exit code");

            string noisyOut = StreamLiteSecurity.RunStdoutProcessWithTimeout(
                "powershell.exe",
                "-NoProfile -NonInteractive -Command \"1..250 | ForEach-Object { [Console]::Error.WriteLine('ERR_' + $_ + ('x' * 64)) }; Write-Output 'https://example.com/noisy.mp4'\"",
                5000);
            AssertTrue(noisyOut != null && noisyOut.Trim() == "https://example.com/noisy.mp4",
                "RunStdoutProcessWithTimeout drains heavy stderr (>16KB) without pipe deadlock");

            string pidFile = Path.Combine(Path.GetTempPath(), "sl_tree_test_" + System.Diagnostics.Process.GetCurrentProcess().Id + ".pid");
            try { if (File.Exists(pidFile)) File.Delete(pidFile); } catch { }
            string spawnCmd = string.Format(
                "-NoProfile -NonInteractive -Command \"$c = Start-Process cmd.exe -ArgumentList '/c ping -n 20 127.0.0.1 >nul' -WindowStyle Hidden -PassThru; Set-Content -Path '{0}' -Value $c.Id; Start-Sleep -Seconds 15\"",
                pidFile.Replace("'", "''"));
            string treeRes = StreamLiteSecurity.RunStdoutProcessWithTimeout("powershell.exe", spawnCmd, 1500);
            bool childDead = false;
            int childPid = 0;
            try
            {
                if (File.Exists(pidFile) && int.TryParse(File.ReadAllText(pidFile).Trim(), out childPid) && childPid > 0)
                {
                    try
                    {
                        using (var cp = System.Diagnostics.Process.GetProcessById(childPid))
                        {
                            childDead = cp.HasExited || cp.WaitForExit(1000);
                            if (!childDead) { try { cp.Kill(); } catch { } }
                        }
                    }
                    catch (ArgumentException) { childDead = true; }
                }
            }
            finally { try { if (File.Exists(pidFile)) File.Delete(pidFile); } catch { } }
            AssertTrue(treeRes == null && childPid > 0 && childDead,
                "RunStdoutProcessWithTimeout terminates descendant child process tree on timeout");

            // Regression tests: Mini PiP narrow-bar capsule collapse & Launchpad scrolling (v1.2.4 QA matrix)
            AssertTrue(CinemaBar.ShouldShowServiceCapsule(200, 720, 5, 50, 4),
                "CinemaBar shows service capsule with 520px available span");
            AssertTrue(CinemaBar.ShouldShowServiceCapsule(200, 500, 5, 50, 4),
                "CinemaBar shows service capsule with 300px available span");
            AssertTrue(CinemaBar.ShouldShowServiceCapsule(200, 458, 5, 50, 4),
                "CinemaBar shows service capsule exactly at minimum safe span (258px)");
            AssertTrue(!CinemaBar.ShouldShowServiceCapsule(200, 457, 5, 50, 4),
                "CinemaBar hides service capsule at 257px span");
            AssertTrue(!CinemaBar.ShouldShowServiceCapsule(200, 440, 5, 50, 4),
                "CinemaBar hides service capsule at 240px span");

            // Real CinemaBar.UpdateLayoutRects() full responsive matrix across 400-520px (with & without mpv, AC/wattage/busy)
            using (var bar = new CinemaBar())
            {
                var miLayout = typeof(CinemaBar).GetMethod("UpdateLayoutRects", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiCap = typeof(CinemaBar).GetField("_rcCapsule", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiBrand = typeof(CinemaBar).GetField("_rcHome", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiHome = typeof(CinemaBar).GetField("_rcHomeBtn", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiRef = typeof(CinemaBar).GetField("_rcRefreshBtn", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiMpv = typeof(CinemaBar).GetField("_rcMpv", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiPwr = typeof(CinemaBar).GetField("_rcPower", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiMenu = typeof(CinemaBar).GetField("_rcMenu", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiMin = typeof(CinemaBar).GetField("_rcMin", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiMax = typeof(CinemaBar).GetField("_rcMax", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiClose = typeof(CinemaBar).GetField("_rcClose", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiShowBrand = typeof(CinemaBar).GetField("_showBrandText", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var fiCompactMpv = typeof(CinemaBar).GetField("_compactMpv", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

                foreach (int w in new[] { 400, 420, 440, 460, 480, 520 })
                {
                    foreach (bool withMpv in new[] { false, true })
                    {
                        bar.Width = w;
                        bar.Height = 44;
                        bar.PowerText = "AC";
                        bar.ShowMpvPill = withMpv;
                        bar.MpvBusy = false;
                        miLayout.Invoke(bar, null);

                        var rcCap = (System.Drawing.Rectangle)fiCap.GetValue(bar);
                        var rects = new List<KeyValuePair<string, System.Drawing.Rectangle>>
                        {
                            new KeyValuePair<string, System.Drawing.Rectangle>("brand", (System.Drawing.Rectangle)fiBrand.GetValue(bar)),
                            new KeyValuePair<string, System.Drawing.Rectangle>("homeBtn", (System.Drawing.Rectangle)fiHome.GetValue(bar)),
                            new KeyValuePair<string, System.Drawing.Rectangle>("refresh", (System.Drawing.Rectangle)fiRef.GetValue(bar)),
                            new KeyValuePair<string, System.Drawing.Rectangle>("power", (System.Drawing.Rectangle)fiPwr.GetValue(bar)),
                            new KeyValuePair<string, System.Drawing.Rectangle>("menu", (System.Drawing.Rectangle)fiMenu.GetValue(bar)),
                            new KeyValuePair<string, System.Drawing.Rectangle>("min", (System.Drawing.Rectangle)fiMin.GetValue(bar)),
                            new KeyValuePair<string, System.Drawing.Rectangle>("max", (System.Drawing.Rectangle)fiMax.GetValue(bar)),
                            new KeyValuePair<string, System.Drawing.Rectangle>("close", (System.Drawing.Rectangle)fiClose.GetValue(bar))
                        };
                        if (withMpv) rects.Add(new KeyValuePair<string, System.Drawing.Rectangle>("mpv", (System.Drawing.Rectangle)fiMpv.GetValue(bar)));

                        bool allInBounds = true, noOverlap = true;
                        for (int a = 0; a < rects.Count; a++)
                        {
                            var ra = rects[a].Value;
                            if (ra.IsEmpty || ra.Left < 0 || ra.Top < 0 || ra.Right > w || ra.Bottom > 44) allInBounds = false;
                            for (int b = a + 1; b < rects.Count; b++)
                                if (ra.IntersectsWith(rects[b].Value)) noOverlap = false;
                        }
                        AssertTrue(rcCap.IsEmpty && allInBounds && noOverlap,
                            string.Format("CinemaBar {0}px (mpv={1}, AC): capsule hidden, all controls in bounds, zero overlap", w, withMpv));
                    }
                }

                // Preserve default 520px full appearance (wordmark + full '▶ mpv' label)
                bar.Width = 520; bar.PowerText = "AC"; bar.ShowMpvPill = true; bar.MpvBusy = false;
                miLayout.Invoke(bar, null);
                AssertTrue((bool)fiShowBrand.GetValue(bar) && !(bool)fiCompactMpv.GetValue(bar),
                    "CinemaBar 520px preserves full brand wordmark and full '▶ mpv' label");

                // Worst-case 400px stress test: wide battery wattage '14.2 W' + MpvBusy ('▶ loading' -> compact '…')
                bar.Width = 400; bar.PowerText = "14.2 W"; bar.ShowMpvPill = true; bar.MpvBusy = true;
                miLayout.Invoke(bar, null);
                var stress = new List<System.Drawing.Rectangle>
                {
                    (System.Drawing.Rectangle)fiBrand.GetValue(bar),
                    (System.Drawing.Rectangle)fiHome.GetValue(bar),
                    (System.Drawing.Rectangle)fiRef.GetValue(bar),
                    (System.Drawing.Rectangle)fiMpv.GetValue(bar),
                    (System.Drawing.Rectangle)fiPwr.GetValue(bar),
                    (System.Drawing.Rectangle)fiMenu.GetValue(bar),
                    (System.Drawing.Rectangle)fiMin.GetValue(bar),
                    (System.Drawing.Rectangle)fiMax.GetValue(bar),
                    (System.Drawing.Rectangle)fiClose.GetValue(bar)
                };
                bool stressOk = !(bool)fiShowBrand.GetValue(bar) && (bool)fiCompactMpv.GetValue(bar);
                for (int a = 0; a < stress.Count; a++)
                {
                    if (stress[a].IsEmpty || stress[a].Left < 0 || stress[a].Right > 400) stressOk = false;
                    for (int b = a + 1; b < stress.Count; b++)
                        if (stress[a].IntersectsWith(stress[b])) stressOk = false;
                }
                AssertTrue(stressOk, "CinemaBar 400px worst-case ('14.2 W' + MpvBusy) compacts cleanly with zero overlap");
            }

            // Launchpad scrolling, shortcut visibility, and 1/3/6/9/12 custom tiles HTML integrity
            AssertTrue(StreamLiteForm.BuiltInHomeHtml.Contains("overflow-y:auto") && !StreamLiteForm.BuiltInHomeHtml.Contains("padding:32px;overflow:hidden}"),
                "BuiltInHomeHtml allows vertical scrolling when custom Launchpad tiles exceed viewport height");
            AssertTrue(StreamLiteForm.BuiltInHomeHtml.Contains("F10</b> Mini PiP (Esc exits)")
                && StreamLiteForm.BuiltInHomeHtml.Contains("F11</b> Fullscreen")
                && StreamLiteForm.BuiltInHomeHtml.Contains("F5</b> Reload")
                && StreamLiteForm.BuiltInHomeHtml.Contains("Ctrl+L</b> Open URL")
                && StreamLiteForm.BuiltInHomeHtml.Contains("Ctrl+M</b> Mute"),
                "BuiltInHomeHtml shortcut footer lists Controls, F10 Mini PiP (Esc exits), F11, F5, Ctrl+L, Ctrl+M");
            foreach (int tileCount in new[] { 1, 3, 6, 9, 12 })
            {
                var cardsSb = new StringBuilder();
                for (int t = 1; t <= tileCount; t++)
                    cardsSb.Append("<a class='card' href='https://stream").Append(t).Append(".example.com'><div class='name'>Stream ").Append(t).Append("</div></a>");
                string html = StreamLiteForm.BuiltInHomeHtml.Replace("__CUSTOM_CARDS__", cardsSb.ToString());
                bool allPresent = html.Contains("id='sl-add-btn'") && html.Contains("overflow-y:auto") && html.Contains("F10</b> Mini PiP (Esc exits)");
                for (int t = 1; t <= tileCount; t++)
                    if (!html.Contains("Stream " + t + "</div>")) allPresent = false;
                AssertTrue(allPresent, "BuiltInHomeHtml renders cleanly with " + tileCount + " custom tiles + Add Stream + shortcuts");
            }

            // SponsorBlock default enabled setting sanity
            AssertTrue(new AppSettings().SponsorBlock, "AppSettings.SponsorBlock defaults to true (disclosed opt-out)");

            // Regression tests: Native.SetTopMost / Mini PiP Z-order transitions (v1.2.5)
            int tmErr = 0;
            AssertTrue(!Native.SetTopMost(IntPtr.Zero, true, out tmErr) && tmErr == 1400,
                "Native.SetTopMost(Zero, true) fails safely with ERROR_INVALID_WINDOW_HANDLE");
            AssertTrue(!Native.SetTopMost(IntPtr.Zero, false, out tmErr) && tmErr == 1400,
                "Native.SetTopMost(Zero, false) fails safely with ERROR_INVALID_WINDOW_HANDLE");
            AssertTrue(!Native.IsTopMost(IntPtr.Zero),
                "Native.IsTopMost(Zero) returns false safely");

            IntPtr deadHwnd = IntPtr.Zero;
            using (var deadForm = new System.Windows.Forms.Form { ShowInTaskbar = false, Opacity = 0, StartPosition = System.Windows.Forms.FormStartPosition.Manual, Left = -3200, Top = -3200, Width = 200, Height = 120 })
            {
                deadForm.Show();
                deadHwnd = deadForm.Handle;
                System.Windows.Forms.Application.DoEvents();
            }
            AssertTrue(deadHwnd != IntPtr.Zero && !Native.IsTopMost(deadHwnd) && !Native.SetTopMost(deadHwnd, true, out tmErr) && tmErr == 1400,
                "Native.SetTopMost rejects destroyed HWND safely with ERROR_INVALID_WINDOW_HANDLE");

            using (var probe = new System.Windows.Forms.Form { ShowInTaskbar = false, Opacity = 0, FormBorderStyle = System.Windows.Forms.FormBorderStyle.None, StartPosition = System.Windows.Forms.FormStartPosition.Manual, Left = -3100, Top = -3100, Width = 320, Height = 200 })
            {
                probe.Show();
                System.Windows.Forms.Application.DoEvents();
                IntPtr fgBefore = Native.GetForegroundWindow();
                var rectBefore = probe.Bounds;
                bool onOk = Native.SetTopMost(probe.Handle, true, out tmErr);
                bool onIdem = Native.SetTopMost(probe.Handle, true, out tmErr) && tmErr == 0 && Native.IsTopMost(probe.Handle);
                bool onState = Native.IsTopMost(probe.Handle);
                bool noStealOn = (Native.GetForegroundWindow() == fgBefore) || (fgBefore == IntPtr.Zero);
                bool sameRectOn = probe.Bounds == rectBefore;
                bool offOk = Native.SetTopMost(probe.Handle, false, out tmErr);
                bool offIdem = Native.SetTopMost(probe.Handle, false, out tmErr) && tmErr == 0 && !Native.IsTopMost(probe.Handle);
                bool offState = Native.IsTopMost(probe.Handle);
                bool sameRectOff = probe.Bounds == rectBefore;
                AssertTrue(onOk && onState && tmErr == 0, "Native.SetTopMost(hwnd, true) sets WS_EX_TOPMOST cleanly");
                AssertTrue(onIdem && offIdem, "Native.SetTopMost repeated true/false calls are idempotent with error=0");
                AssertTrue(noStealOn && sameRectOn, "Native.SetTopMost(hwnd, true) preserves Bounds and does not steal foreground focus");
                AssertTrue(offOk && !offState && sameRectOff, "Native.SetTopMost(hwnd, false) clears WS_EX_TOPMOST and preserves Bounds");
            }

            // StreamLiteForm normal mode is NOT permanently topmost; ToggleMiniPip toggles & restores cleanly
            using (var sl = new StreamLiteForm(new AppSettings(), StreamLiteForm.HomeUrl, true, null, null, null))
            {
                sl.ShowInTaskbar = false;
                sl.Opacity = 0;
                sl.Show();
                System.Windows.Forms.Application.DoEvents();
                bool initNormal = !sl.TopMost && !Native.IsTopMost(sl.Handle);
                var miPip = typeof(StreamLiteForm).GetMethod("ToggleMiniPip", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                miPip.Invoke(sl, null); System.Windows.Forms.Application.DoEvents();
                bool cycle1On = sl.TopMost && Native.IsTopMost(sl.Handle);
                miPip.Invoke(sl, null); System.Windows.Forms.Application.DoEvents();
                bool cycle1Off = !sl.TopMost && !Native.IsTopMost(sl.Handle);
                miPip.Invoke(sl, null); System.Windows.Forms.Application.DoEvents();
                bool cycle2On = sl.TopMost && Native.IsTopMost(sl.Handle);
                miPip.Invoke(sl, null); System.Windows.Forms.Application.DoEvents();
                bool cycle2Off = !sl.TopMost && !Native.IsTopMost(sl.Handle);
                AssertTrue(initNormal, "StreamLiteForm normal mode starts non-topmost");
                AssertTrue(cycle1On && cycle1Off && cycle2On && cycle2Off, "Repeated ToggleMiniPip cycles acquire and clear WS_EX_TOPMOST reliably");
            }

            // Shutdown during active Mini PiP transition exits cleanly without exception
            bool cleanShutdown = false;
            IntPtr closedPipHwnd = IntPtr.Zero;
            using (var slClose = new StreamLiteForm(new AppSettings(), StreamLiteForm.HomeUrl, true, null, null, null))
            {
                slClose.ShowInTaskbar = false;
                slClose.Opacity = 0;
                slClose.Show();
                closedPipHwnd = slClose.Handle;
                var miPipClose = typeof(StreamLiteForm).GetMethod("ToggleMiniPip", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                miPipClose.Invoke(slClose, null);
                slClose.Close();
                System.Windows.Forms.Application.DoEvents();
                cleanShutdown = slClose.IsDisposed && !Native.SetTopMost(closedPipHwnd, false, out tmErr) && tmErr == 1400;
            }
            AssertTrue(cleanShutdown, "Closing StreamLiteForm while Mini PiP is active shuts down cleanly and invalidates HWND");

            // ControlMenuForm acquires WS_EX_TOPMOST when shown, clears it on unowned hide,
            // and never demotes an active topmost Mini PiP owner when opened/hidden.
            using (var menu = new ControlMenuForm())
            {
                menu.Opacity = 0;
                menu.Location = new System.Drawing.Point(-3200, -3200);
                menu.Show();
                System.Windows.Forms.Application.DoEvents();
                bool menuTop = Native.IsTopMost(menu.Handle);
                menu.Hide();
                System.Windows.Forms.Application.DoEvents();
                bool menuCleared = !menu.Visible && !Native.IsTopMost(menu.Handle);
                AssertTrue(menuTop && menuCleared, "ControlMenuForm sets WS_EX_TOPMOST when visible and clears it when hidden");
            }
            using (var slOwner = new StreamLiteForm(new AppSettings(), StreamLiteForm.HomeUrl, true, null, null, null))
            using (var ownedMenu = new ControlMenuForm())
            {
                slOwner.ShowInTaskbar = false;
                slOwner.Opacity = 0;
                slOwner.Show();
                var miPipOwned = typeof(StreamLiteForm).GetMethod("ToggleMiniPip", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                miPipOwned.Invoke(slOwner, null);
                ownedMenu.Opacity = 0;
                ownedMenu.Location = new System.Drawing.Point(-3200, -3200);
                ownedMenu.Show(slOwner);
                System.Windows.Forms.Application.DoEvents();
                bool bothTop = Native.IsTopMost(slOwner.Handle) && Native.IsTopMost(ownedMenu.Handle);
                ownedMenu.Hide();
                System.Windows.Forms.Application.DoEvents();
                bool ownerStillTop = !ownedMenu.Visible && slOwner.TopMost && Native.IsTopMost(slOwner.Handle);
                AssertTrue(bothTop && ownerStillTop, "Owned ControlMenuForm keeps Mini PiP owner topmost on open and hide");
            }

            Console.WriteLine(string.Format("=== STREAMLITE UNIT + INTEGRATION TESTS: {0} passed, {1} failed ===", _passed, _failed));
            return _failed == 0 ? 0 : 1;
        }
    }
}
