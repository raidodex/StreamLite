using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;

[assembly: AssemblyTitle("StreamLite")]
[assembly: AssemblyDescription("Lightweight WebView2, mpv, and Docked-Edge Streaming Shell for Windows")]
[assembly: AssemblyProduct("StreamLite")]
[assembly: AssemblyCopyright("Copyright (c) 2026 StreamLite Contributors (MIT License)")]
[assembly: AssemblyVersion("1.2.5.0")]
[assembly: AssemblyFileVersion("1.2.5.0")]

namespace StreamLite
{
    internal static class StreamLiteSecurity
    {
        static readonly string[] AllowedInternalEdgeUrls = new[] { "edge://gpu", "edge://media-internals" };

        public static bool IsSafeHttpUrl(string raw)
        {
            string norm;
            return TryNormalizeHttpUrl(raw, out norm);
        }

        public static bool TryNormalizeHttpUrl(string raw, out string normalized)
        {
            normalized = null;
            if (string.IsNullOrWhiteSpace(raw)) return false;
            string s = raw.Trim();
            if (s.StartsWith("-") || s.IndexOf('"') >= 0) return false;
            for (int i = 0; i < s.Length; i++)
                if (char.IsControl(s[i])) return false;
            Uri u;
            if (!Uri.TryCreate(s, UriKind.Absolute, out u)) return false;
            if (u.Scheme != Uri.UriSchemeHttp && u.Scheme != Uri.UriSchemeHttps) return false;
            if (string.IsNullOrEmpty(u.Host) || u.Host == "." || u.Host == ".." || u.Host.StartsWith(".") || u.Host.EndsWith(".")) return false;
            string abs = u.AbsoluteUri;
            if (abs.StartsWith("-") || abs.IndexOf('"') >= 0 || abs.IndexOfAny(new[] { ' ', '\t' }) >= 0) return false;
            for (int i = 0; i < abs.Length; i++)
                if (char.IsControl(abs[i])) return false;
            normalized = abs;
            return true;
        }

        public static bool IsAllowedInternalUrl(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return false;
            string s = raw.Trim();
            if (string.Equals(s, StreamLiteForm.HomeUrl, StringComparison.OrdinalIgnoreCase)
                || string.Equals(s, StreamLiteForm.LabUrl, StringComparison.OrdinalIgnoreCase))
                return true;
            for (int i = 0; i < AllowedInternalEdgeUrls.Length; i++)
                if (string.Equals(s, AllowedInternalEdgeUrls[i], StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        public static bool TryNormalizeNavigationTarget(string input, out string targetUrl)
        {
            targetUrl = null;
            if (input == null) return false;
            for (int i = 0; i < input.Length; i++)
                if (char.IsControl(input[i])) return false;
            string u = input.Trim();
            if (string.IsNullOrEmpty(u) || u.StartsWith("-")) return false;
            if (IsAllowedInternalUrl(u)) { targetUrl = u; return true; }
            if (u.Contains("://"))
                return TryNormalizeHttpUrl(u, out targetUrl);
            if (!u.Contains(" ") && Regex.IsMatch(u, @"^[A-Za-z][A-Za-z0-9+\-.]*:"))
                return false; // reject javascript:, vbscript:, file:, data:, ms-settings:, etc.
            if (u.Contains(".") && !u.Contains(" ") && u.IndexOf('\\') < 0)
                return TryNormalizeHttpUrl("https://" + u, out targetUrl);
            targetUrl = "https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(u);
            return true;
        }

        public static bool TryNormalizeCliUrl(string raw, out string targetUrl)
        {
            targetUrl = null;
            string candidate;
            if (!TryNormalizeNavigationTarget(raw, out candidate)) return false;
            string s = raw.Trim();
            if (IsAllowedInternalUrl(s) || IsSafeHttpUrl(s))
            {
                targetUrl = candidate;
                return true;
            }
            if (s.Contains(".") && !s.Contains(" ") && !s.Contains(":") && s.IndexOf('\\') < 0 && IsSafeHttpUrl(candidate))
            {
                targetUrl = candidate;
                return true;
            }
            return false;
        }

        public static bool IsAllowedWebViewTopLevelUri(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return false;
            for (int i = 0; i < raw.Length; i++)
                if (char.IsControl(raw[i])) return false;
            string s = raw.Trim();
            if (IsAllowedInternalUrl(s)) return true;
            if (string.Equals(s, "about:blank", StringComparison.OrdinalIgnoreCase)
                || string.Equals(s, "about:srcdoc", StringComparison.OrdinalIgnoreCase))
                return true;
            return IsSafeHttpUrl(s);
        }

        internal sealed class StartupOptions
        {
            public string StartUrl;
            public string ShotPath;
            public string ShotMenuPath;
            public string VerifyPath;
            public string VerifyDockPath;
            public string DockShotPath;
            public bool OpenLab;
            public bool OpenHome;
            public bool RejectedCliUrl;
        }

        static bool IsCliFlag(string tok)
        {
            return !string.IsNullOrEmpty(tok) && tok.StartsWith("--", StringComparison.Ordinal);
        }

        public static StartupOptions ResolveStartupArgs(string[] args, string homeUrl, string labUrl)
        {
            var opt = new StartupOptions { StartUrl = null };
            string tempDir = Path.GetTempPath();
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    string a = args[i] ?? "";
                    if (a == "--screenshot") { if (i + 1 < args.Length && !IsCliFlag(args[i + 1])) opt.ShotPath = args[++i]; }
                    else if (a == "--screenshot-menu") { if (i + 1 < args.Length && !IsCliFlag(args[i + 1])) opt.ShotMenuPath = args[++i]; }
                    else if (a == "--verify") { opt.VerifyPath = (i + 1 < args.Length && !IsCliFlag(args[i + 1])) ? args[++i] : Path.Combine(tempDir, "streamlite_verify.txt"); }
                    else if (a == "--verify-dock") { opt.VerifyDockPath = (i + 1 < args.Length && !IsCliFlag(args[i + 1])) ? args[++i] : Path.Combine(tempDir, "streamlite_verify_dock.txt"); }
                    else if (a == "--dock-shot") { if (i + 1 < args.Length && !IsCliFlag(args[i + 1])) opt.DockShotPath = args[++i]; }
                    else if (a == "--lab") opt.OpenLab = true;
                    else if (a == "--home") opt.OpenHome = true;
                    else if (a == "--url")
                    {
                        if (i + 1 < args.Length && !IsCliFlag(args[i + 1]))
                        {
                            string validUrl;
                            if (TryNormalizeCliUrl(args[++i], out validUrl)) opt.StartUrl = validUrl;
                            else opt.RejectedCliUrl = true;
                        }
                        else opt.RejectedCliUrl = true;
                    }
                    else if (!a.StartsWith("-", StringComparison.Ordinal))
                    {
                        string validPositional;
                        if (a.Contains("://") && TryNormalizeCliUrl(a, out validPositional)) opt.StartUrl = validPositional;
                        else if (a.Contains(":")) opt.RejectedCliUrl = true;
                    }
                    else if (a.StartsWith("--url=", StringComparison.OrdinalIgnoreCase))
                    {
                        string validEq;
                        if (TryNormalizeCliUrl(a.Substring(6), out validEq)) opt.StartUrl = validEq;
                        else opt.RejectedCliUrl = true;
                    }
                }
            }

            if (opt.OpenLab) opt.StartUrl = labUrl;
            else if (opt.OpenHome) opt.StartUrl = homeUrl;
            else if (string.IsNullOrEmpty(opt.StartUrl)) opt.StartUrl = homeUrl;
            else
            {
                string verified;
                if (!TryNormalizeNavigationTarget(opt.StartUrl, out verified) || !IsAllowedWebViewTopLevelUri(verified))
                {
                    opt.StartUrl = homeUrl;
                    opt.RejectedCliUrl = true;
                }
                else opt.StartUrl = verified;
            }
            return opt;
        }

        public static string SanitizeMediaTitle(string title)
        {
            string raw = (title ?? "StreamLite").Replace(" · StreamLite", "");
            var sb = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                if (c == '"') sb.Append('\'');
                else if (!char.IsControl(c)) sb.Append(c);
            }
            string clean = sb.ToString().Trim();
            return string.IsNullOrEmpty(clean) ? "StreamLite" : clean;
        }

        public static string EscapeQuotedArgValue(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            var sb = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (c == '"' || char.IsControl(c)) continue;
                sb.Append(c);
            }
            // In Win32 CommandLineToArgvW, trailing backslashes immediately before a closing quote
            // escape the quote unless doubled (2n backslashes -> n literal backslashes + closing quote).
            int trailingBackslashes = 0;
            for (int i = sb.Length - 1; i >= 0 && sb[i] == '\\'; i--) trailingBackslashes++;
            for (int i = 0; i < trailingBackslashes; i++) sb.Append('\\');
            return sb.ToString();
        }

        public static string SafeQuotePath(string path)
        {
            return EscapeQuotedArgValue(path);
        }

        public static string FormatYtdlpArgs(string ytCache, string nodeExe, string fmt, string rawUrl)
        {
            string safeUrl;
            if (!TryNormalizeHttpUrl(rawUrl, out safeUrl)) return null;
            string nodeArg = !string.IsNullOrEmpty(nodeExe) ? string.Format(" --js-runtimes \"node:{0}\"", SafeQuotePath(nodeExe)) : "";
            string cleanFmt = EscapeQuotedArgValue(fmt ?? "");
            return string.Format("--ignore-config --no-warnings --no-playlist --cache-dir \"{0}\"{1} -f \"{2}\" -g -- \"{3}\"",
                SafeQuotePath(ytCache), nodeArg, cleanFmt, EscapeQuotedArgValue(safeUrl));
        }

        public static string FormatMpvResolvedArgs(string cfgDir, double startSec, string title, string videoUrl, string audioUrl)
        {
            string safeVid;
            if (!TryNormalizeHttpUrl(videoUrl, out safeVid)) return null;
            string startOpt = startSec >= 2 ? string.Format(" --start={0:0}", startSec) : "";
            string safeTitle = EscapeQuotedArgValue(SanitizeMediaTitle(title));
            if (!string.IsNullOrEmpty(audioUrl))
            {
                string safeAud;
                if (!TryNormalizeHttpUrl(audioUrl, out safeAud)) return null;
                return string.Format("--config-dir=\"{0}\"{1} --force-media-title=\"{2}\" --audio-file=\"{3}\" -- \"{4}\"",
                    SafeQuotePath(cfgDir), startOpt, safeTitle, EscapeQuotedArgValue(safeAud), EscapeQuotedArgValue(safeVid));
            }
            return string.Format("--config-dir=\"{0}\"{1} --force-media-title=\"{2}\" -- \"{3}\"",
                SafeQuotePath(cfgDir), startOpt, safeTitle, EscapeQuotedArgValue(safeVid));
        }

        public static string FormatMpvFallbackArgs(string cfgDir, string ytdlExe, string nodeExe, string fmt, double startSec, string rawUrl)
        {
            string safeUrl;
            if (!TryNormalizeHttpUrl(rawUrl, out safeUrl)) return null;
            string startOpt = startSec >= 2 ? string.Format(" --start={0:0}", startSec) : "";
            var rawOpts = new List<string> { "no-playlist=" };
            if (!string.IsNullOrEmpty(nodeExe)) rawOpts.Add("js-runtimes=node:" + SafeQuotePath(nodeExe));
            string ytdlOpt = !string.IsNullOrEmpty(ytdlExe) ? string.Format(" --script-opts=ytdl_hook-ytdl_path=\"{0}\"", SafeQuotePath(ytdlExe)) : "";
            string cleanFmt = EscapeQuotedArgValue(fmt ?? "");
            return string.Format("--config-dir=\"{0}\"{1} --ytdl-raw-options=\"{2}\" --ytdl-format=\"{3}\"{4} -- \"{5}\"",
                SafeQuotePath(cfgDir), ytdlOpt, EscapeQuotedArgValue(string.Join(",", rawOpts.ToArray())), cleanFmt, startOpt, EscapeQuotedArgValue(safeUrl));
        }

        public static bool TryParseResolvedStreams(string stdout, out string[] resolved)
        {
            resolved = null;
            if (string.IsNullOrWhiteSpace(stdout)) return false;
            var lines = new List<string>();
            foreach (string rawLine in stdout.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string trimmed = rawLine.Trim();
                if (trimmed.Length == 0) continue;
                string safeStream;
                if (!TryNormalizeHttpUrl(trimmed, out safeStream)) return false;
                lines.Add(safeStream);
            }
            if (lines.Count == 1 || lines.Count == 2)
            {
                resolved = lines.ToArray();
                return true;
            }
            return false;
        }

        internal static void KillProcessTree(Process p)
        {
            if (p == null) return;
            try
            {
                if (!p.HasExited)
                {
                    var psi = new ProcessStartInfo("taskkill.exe", "/T /F /PID " + p.Id)
                    {
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                    using (var tk = Process.Start(psi))
                    {
                        if (tk != null) tk.WaitForExit(3000);
                    }
                }
            }
            catch { }
            try { if (!p.HasExited) p.Kill(); } catch { }
            try { p.WaitForExit(1000); } catch { }
        }

        public static string RunStdoutProcessWithTimeout(string exePath, string args, int timeoutMs)
        {
            var psi = new ProcessStartInfo(exePath, args)
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            using (var pr = Process.Start(psi))
            {
                if (pr == null) return null;
                var stdout = new StringBuilder();
                pr.OutputDataReceived += (s, e) =>
                {
                    if (e.Data != null) lock (stdout) stdout.AppendLine(e.Data);
                };
                pr.ErrorDataReceived += (s, e) => { };
                pr.BeginOutputReadLine();
                pr.BeginErrorReadLine();
                if (!pr.WaitForExit(timeoutMs))
                {
                    KillProcessTree(pr);
                    return null;
                }
                pr.WaitForExit();
                if (pr.ExitCode != 0) return null;
                lock (stdout) return stdout.ToString();
            }
        }

        public static string[] ResolveStreamsWithProcess(string ytCache, string ytdlExe, string nodeExe, string fmt, string safeLaunchUrl, Func<string, string, string> runAndReadStdout)
        {
            if (string.IsNullOrEmpty(ytdlExe) || runAndReadStdout == null) return null;
            string yArgs = FormatYtdlpArgs(ytCache, nodeExe, fmt, safeLaunchUrl);
            if (string.IsNullOrEmpty(yArgs)) return null;
            try
            {
                string output = runAndReadStdout(ytdlExe, yArgs);
                string[] streams;
                return TryParseResolvedStreams(output, out streams) ? streams : null;
            }
            catch { return null; }
        }

        public static string BuildMpvLaunchArgs(string cfgDir, string ytdlExe, string nodeExe, string fmt, double startSec, string title, string safeLaunchUrl, string[] resolved)
        {
            return (resolved != null && resolved.Length >= 1)
                ? FormatMpvResolvedArgs(cfgDir, startSec, title, resolved[0], resolved.Length >= 2 ? resolved[1] : null)
                : FormatMpvFallbackArgs(cfgDir, ytdlExe, nodeExe, fmt, startSec, safeLaunchUrl);
        }

        public static bool ExecuteMediaHandoff(
            string rawUrl,
            string title,
            string cfgDir,
            string ytCache,
            string ytdlExe,
            string mpvExe,
            string nodeExe,
            string fmt,
            double startSec,
            bool canPreResolve,
            Func<string, string, string> runAndReadStdout,
            Action<string, string> spawnMpv,
            Func<string, string> urlPreprocessor = null)
        {
            if (string.IsNullOrEmpty(mpvExe) || spawnMpv == null) return false;
            string safeUrl;
            if (!TryNormalizeHttpUrl(rawUrl, out safeUrl)) return false;
            if (urlPreprocessor != null)
            {
                string rewritten = urlPreprocessor(safeUrl);
                if (!TryNormalizeHttpUrl(rewritten, out safeUrl)) return false;
            }
            string[] resolved = canPreResolve
                ? ResolveStreamsWithProcess(ytCache, ytdlExe, nodeExe, fmt, safeUrl, runAndReadStdout)
                : null;
            string mpvArgs = BuildMpvLaunchArgs(cfgDir, ytdlExe, nodeExe, fmt, startSec, title, safeUrl, resolved);
            if (string.IsNullOrEmpty(mpvArgs)) return false;
            spawnMpv(mpvExe, mpvArgs);
            return true;
        }

        public static bool IsSafeGitHubReleaseUrl(string url)
        {
            Uri u;
            return !string.IsNullOrWhiteSpace(url)
                && Uri.TryCreate(url.Trim(), UriKind.Absolute, out u)
                && u.Scheme == Uri.UriSchemeHttps
                && u.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase)
                && u.AbsolutePath.IndexOf("/releases/tag/", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static void TryParseLatestReleaseJson(string json, string fallbackUrl, out string tag, out string releaseUrl)
        {
            tag = null;
            releaseUrl = fallbackUrl;
            if (string.IsNullOrWhiteSpace(json)) return;
            try
            {
                var d = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(json);
                if (d == null) return;
                object tv;
                if (d.TryGetValue("tag_name", out tv) && tv != null) tag = tv.ToString().Trim();
                object uv;
                if (d.TryGetValue("html_url", out uv) && uv != null && IsSafeGitHubReleaseUrl(uv.ToString()))
                    releaseUrl = uv.ToString().Trim();
            }
            catch { }
        }

        public enum WebMessageKind
        {
            Invalid = 0,
            Stat = 1,
            AddSite = 2,
            RemoveSite = 3
        }

        public sealed class WebMessageCommand
        {
            public WebMessageKind Kind;
            public string SiteName;
            public string SiteUrl;
            public long VideoW;
            public long VideoH;
            public long TotalFrames;
            public long DroppedFrames;
            public string KeySystem;
        }

        public const int MaxWebMessageChars = 4096;
        public const int MaxLaunchpadSiteNameChars = 64;
        public const int MaxLaunchpadSiteUrlChars = 2048;
        public const int MaxCustomSites = 64;

        static bool ContainsControlOrWhitespace(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsControl(s[i]) || char.IsWhiteSpace(s[i])) return true;
            }
            return false;
        }

        public static bool IsExactTrustedUri(string source, string expectedUrl)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(expectedUrl)) return false;
            if (ContainsControlOrWhitespace(source)) return false;

            Uri srcUri;
            Uri expUri;
            if (!Uri.TryCreate(source, UriKind.Absolute, out srcUri)) return false;
            if (!Uri.TryCreate(expectedUrl, UriKind.Absolute, out expUri)) return false;
            if (!srcUri.IsAbsoluteUri || !expUri.IsAbsoluteUri) return false;
            if (srcUri.Scheme != Uri.UriSchemeHttp && srcUri.Scheme != Uri.UriSchemeHttps) return false;
            if (!string.Equals(srcUri.Scheme, expUri.Scheme, StringComparison.OrdinalIgnoreCase)) return false;
            if (!string.IsNullOrEmpty(srcUri.UserInfo)) return false;
            if (string.IsNullOrEmpty(srcUri.IdnHost) || string.IsNullOrEmpty(expUri.IdnHost)) return false;
            if (!string.Equals(srcUri.IdnHost, expUri.IdnHost, StringComparison.OrdinalIgnoreCase)) return false;
            if (srcUri.Port != expUri.Port) return false;
            if (!string.Equals(srcUri.AbsolutePath, expUri.AbsolutePath, StringComparison.Ordinal)) return false;
            if (!string.IsNullOrEmpty(srcUri.Query) || !string.IsNullOrEmpty(srcUri.Fragment)) return false;
            return true;
        }

        public static bool IsTrustedHomeMessageSource(string source, string expectedHomeUrl)
        {
            return IsExactTrustedUri(source, expectedHomeUrl);
        }

        public static bool IsAllowedStatMessageSource(string source, string expectedHomeUrl, string expectedLabUrl)
        {
            if (string.IsNullOrEmpty(source) || ContainsControlOrWhitespace(source)) return false;
            if (IsExactTrustedUri(source, expectedHomeUrl) || IsExactTrustedUri(source, expectedLabUrl))
                return true;
            string norm;
            return TryNormalizeHttpUrl(source, out norm);
        }

        static bool TryReadBoundedInt(Dictionary<string, object> m, string key, long maxVal, out long val)
        {
            val = 0;
            object raw;
            if (!m.TryGetValue(key, out raw) || raw == null) return true;
            if (raw is int) val = (int)raw;
            else if (raw is long) val = (long)raw;
            else return false;
            return val >= 0 && val <= maxVal;
        }

        public static bool TryParseWebMessage(
            string messageSource,
            string rawJson,
            string expectedHomeUrl,
            string expectedLabUrl,
            out WebMessageCommand cmd)
        {
            cmd = null;
            if (string.IsNullOrWhiteSpace(rawJson) || rawJson.Length > MaxWebMessageChars) return false;

            Dictionary<string, object> m;
            try
            {
                m = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(rawJson);
            }
            catch
            {
                return false;
            }
            if (m == null) return false;

            object typObj;
            if (!m.TryGetValue("type", out typObj) || !(typObj is string)) return false;
            string typ = ((string)typObj).Trim();
            if (string.IsNullOrEmpty(typ) || typ.Length > 32) return false;

            if (string.Equals(typ, "addSite", StringComparison.Ordinal))
            {
                if (!IsTrustedHomeMessageSource(messageSource, expectedHomeUrl)) return false;
                object nameObj, urlObj;
                if (!m.TryGetValue("name", out nameObj) || !(nameObj is string)) return false;
                if (!m.TryGetValue("url", out urlObj) || !(urlObj is string)) return false;

                string rawName = (string)nameObj;
                for (int i = 0; i < rawName.Length; i++)
                    if (char.IsControl(rawName[i])) return false;
                string cleanName = rawName.Replace("|", " ").Trim();
                if (cleanName.Length == 0 || cleanName.Length > MaxLaunchpadSiteNameChars) return false;

                string rawUrl = ((string)urlObj).Trim();
                if (rawUrl.Length == 0 || rawUrl.Length > MaxLaunchpadSiteUrlChars || rawUrl.IndexOf('|') >= 0) return false;
                string safeUrl;
                if (!TryNormalizeHttpUrl(rawUrl, out safeUrl)) return false;

                cmd = new WebMessageCommand { Kind = WebMessageKind.AddSite, SiteName = cleanName, SiteUrl = safeUrl };
                return true;
            }

            if (string.Equals(typ, "removeSite", StringComparison.Ordinal))
            {
                if (!IsTrustedHomeMessageSource(messageSource, expectedHomeUrl)) return false;
                object urlObj;
                if (!m.TryGetValue("url", out urlObj) || !(urlObj is string)) return false;

                string rawUrl = ((string)urlObj).Trim();
                if (rawUrl.Length == 0 || rawUrl.Length > MaxLaunchpadSiteUrlChars || rawUrl.IndexOf('|') >= 0) return false;
                string safeUrl;
                if (!TryNormalizeHttpUrl(rawUrl, out safeUrl)) return false;

                cmd = new WebMessageCommand { Kind = WebMessageKind.RemoveSite, SiteUrl = safeUrl };
                return true;
            }

            if (string.Equals(typ, "stat", StringComparison.Ordinal))
            {
                if (!IsAllowedStatMessageSource(messageSource, expectedHomeUrl, expectedLabUrl)) return false;
                long w, h, tot, drop;
                if (!TryReadBoundedInt(m, "w", 16384, out w)) return false;
                if (!TryReadBoundedInt(m, "h", 16384, out h)) return false;
                if (!TryReadBoundedInt(m, "tot", 1000000000L, out tot)) return false;
                if (!TryReadBoundedInt(m, "drop", 1000000000L, out drop)) return false;

                string ks = null;
                object ksObj;
                if (m.TryGetValue("ks", out ksObj) && ksObj != null)
                {
                    if (!(ksObj is string)) return false;
                    string ksStr = (string)ksObj;
                    if (ksStr.Length > 128) return false;
                    for (int i = 0; i < ksStr.Length; i++)
                        if (char.IsControl(ksStr[i])) return false;
                    ks = ksStr;
                }

                cmd = new WebMessageCommand
                {
                    Kind = WebMessageKind.Stat,
                    VideoW = w,
                    VideoH = h,
                    TotalFrames = tot,
                    DroppedFrames = drop,
                    KeySystem = ks
                };
                return true;
            }

            return false;
        }
    }

    enum PowerMode { Smart, Max, Eco }
    enum QualityMode { Smart, Q1080, Q1440, Max, Auto }

    static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(9, 12, 17);
        public static readonly Color BarTop = Color.FromArgb(18, 23, 33);
        public static readonly Color BarBot = Color.FromArgb(11, 15, 22);
        public static readonly Color Panel = Color.FromArgb(15, 19, 28);
        public static readonly Color Surface = Color.FromArgb(22, 28, 40);
        public static readonly Color SurfaceHi = Color.FromArgb(31, 39, 55);
        public static readonly Color Capsule = Color.FromArgb(14, 18, 26);
        public static readonly Color Border = Color.FromArgb(42, 54, 74);
        public static readonly Color BorderSoft = Color.FromArgb(28, 37, 52);
        public static readonly Color Text = Color.FromArgb(242, 246, 251);
        public static readonly Color Muted = Color.FromArgb(148, 163, 184);
        public static readonly Color Dim = Color.FromArgb(100, 116, 139);
        public static readonly Color Accent = Color.FromArgb(56, 189, 248);
        public static readonly Color Mint = Color.FromArgb(52, 211, 153);
        public static readonly Color Amber = Color.FromArgb(251, 191, 36);
        public static readonly Color Coral = Color.FromArgb(248, 113, 113);

        public static Color ServiceAccent(string svc)
        {
            if (svc == "YouTube") return Color.FromArgb(255, 82, 74);
            if (svc == "Netflix") return Color.FromArgb(229, 32, 42);
            if (svc == "Prime") return Color.FromArgb(38, 186, 245);
            if (svc == "Hotstar") return Color.FromArgb(120, 130, 255);
            if (svc == "Twitch") return Color.FromArgb(169, 112, 255);
            return Accent;
        }
        public static uint ToColorRef(Color c) { return (uint)(c.R | (c.G << 8) | (c.B << 16)); }
    }

    sealed class AppSettings
    {
        public PowerMode Power = PowerMode.Smart;
        public QualityMode Quality = QualityMode.Smart;
        public bool ShieldOn = true;
        public bool PureDrm = true;
        public bool PinIgpu = true;
        public bool AutoDockDrm = true;
        public bool Auto60HzOnBattery = false;
        public bool AudioOnly = false;
        public bool SponsorBlock = true;
        public string LastUrl = "https://diag.streamlite.local/home.html";
        public int WinX = -1, WinY = -1, WinW = 1380, WinH = 820;
        public bool Maximized = false;

        static string SettingsPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"StreamLite\settings.ini"); }
        }

        public static AppSettings Load()
        {
            var s = new AppSettings();
            try
            {
                if (!File.Exists(SettingsPath)) return s;
                foreach (string raw in File.ReadAllLines(SettingsPath))
                {
                    int eq = raw.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = raw.Substring(0, eq).Trim();
                    string v = raw.Substring(eq + 1).Trim();
                    bool b; int n;
                    if (k == "Power") { PowerMode pm; if (Enum.TryParse(v, out pm)) s.Power = pm; }
                    else if (k == "Quality") { QualityMode qm; if (Enum.TryParse(v, out qm)) s.Quality = qm; }
                    else if (k == "ShieldOn" && bool.TryParse(v, out b)) s.ShieldOn = b;
                    else if (k == "PureDrm" && bool.TryParse(v, out b)) s.PureDrm = b;
                    else if (k == "PinIgpu" && bool.TryParse(v, out b)) s.PinIgpu = b;
                    else if (k == "AutoDockDrm" && bool.TryParse(v, out b)) s.AutoDockDrm = b;
                    else if (k == "Auto60HzOnBattery" && bool.TryParse(v, out b)) s.Auto60HzOnBattery = b;
                    else if (k == "AudioOnly" && bool.TryParse(v, out b)) s.AudioOnly = b;
                    else if (k == "SponsorBlock" && bool.TryParse(v, out b)) s.SponsorBlock = b;
                    else if (k == "LastUrl" && v.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !v.Contains("robots.txt")) s.LastUrl = v;
                    else if (k == "WinX" && int.TryParse(v, out n)) s.WinX = n;
                    else if (k == "WinY" && int.TryParse(v, out n)) s.WinY = n;
                    else if (k == "WinW" && int.TryParse(v, out n) && n >= 920) s.WinW = n;
                    else if (k == "WinH" && int.TryParse(v, out n) && n >= 520) s.WinH = n;
                    else if (k == "Maximized" && bool.TryParse(v, out b)) s.Maximized = b;
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
                var sb = new StringBuilder();
                sb.AppendLine("Power=" + Power);
                sb.AppendLine("Quality=" + Quality);
                sb.AppendLine("ShieldOn=" + ShieldOn);
                sb.AppendLine("PureDrm=" + PureDrm);
                sb.AppendLine("PinIgpu=" + PinIgpu);
                sb.AppendLine("AutoDockDrm=" + AutoDockDrm);
                sb.AppendLine("Auto60HzOnBattery=" + Auto60HzOnBattery);
                sb.AppendLine("AudioOnly=" + AudioOnly);
                sb.AppendLine("SponsorBlock=" + SponsorBlock);
                sb.AppendLine("LastUrl=" + (LastUrl ?? StreamLiteForm.HomeUrl));
                sb.AppendLine("WinX=" + WinX);
                sb.AppendLine("WinY=" + WinY);
                sb.AppendLine("WinW=" + WinW);
                sb.AppendLine("WinH=" + WinH);
                sb.AppendLine("Maximized=" + Maximized);
                File.WriteAllText(SettingsPath, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }
    }

    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            try { Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); }
            catch { try { Native.SetProcessDPIAware(); } catch { } }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var settings = AppSettings.Load();
            var cli = StreamLiteSecurity.ResolveStartupArgs(args, StreamLiteForm.HomeUrl, StreamLiteForm.LabUrl);
            string startUrl = cli.StartUrl;
            string shotPath = cli.ShotPath;
            string shotMenuPath = cli.ShotMenuPath;
            string verifyPath = cli.VerifyPath;
            string verifyDockPath = cli.VerifyDockPath;
            string dockShotPath = cli.DockShotPath;

            try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Normal; } catch { }

            ApplyGpuPreference(settings.PinIgpu);

            bool headless = !string.IsNullOrEmpty(shotPath) || !string.IsNullOrEmpty(shotMenuPath);
            var form = new StreamLiteForm(settings, startUrl, headless, verifyPath, verifyDockPath, dockShotPath);
            if (!string.IsNullOrEmpty(shotPath)) { form.RenderScreenshotSync(shotPath, false); return; }
            if (!string.IsNullOrEmpty(shotMenuPath)) { form.RenderScreenshotSync(shotMenuPath, true); return; }
            Application.Run(form);
        }

        public static string FindEdgeExe()
        {
            string p1 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Microsoft\Edge\Application\msedge.exe");
            if (File.Exists(p1)) return p1;
            string p2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft\Edge\Application\msedge.exe");
            if (File.Exists(p2)) return p2;
            return null;
        }

        public static string FindMpvExe()
        {
            string hit = FindToolExe("mpv.exe");
            if (!string.IsNullOrEmpty(hit)) return hit;
            foreach (string p in new[] {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"mpv\mpv.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"mpv Player\mpv.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"mpv\mpv.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\mpv\mpv.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"StreamLite\tools\mpv.exe")
            }) if (File.Exists(p)) return p;
            return null;
        }

        public static string FindNodeExe()
        {
            string hit = FindToolExe("node.exe");
            if (!string.IsNullOrEmpty(hit)) return hit;
            string p1 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"nodejs\node.exe");
            return File.Exists(p1) ? p1 : null;
        }

        public static string FindYtDlpExe()
        {
            string hit = FindToolExe("yt-dlp.exe");
            if (!string.IsNullOrEmpty(hit)) return hit;
            string local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"StreamLite\tools\yt-dlp.exe");
            if (File.Exists(local)) return local;
            return null;
        }

        public static string FindToolExe(string exeName)
        {
            try
            {
                string pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
                foreach (string d in pathEnv.Split(';'))
                {
                    if (string.IsNullOrEmpty(d)) continue;
                    string cand = Path.Combine(d.Trim(), exeName);
                    if (File.Exists(cand)) return cand;
                }
                string wg = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WinGet\Packages");
                if (Directory.Exists(wg))
                {
                    foreach (string f in Directory.GetFiles(wg, exeName, SearchOption.AllDirectories))
                        return f;
                }
            }
            catch { }
            return null;
        }

        public static void ApplyGpuPreference(bool pinIgpu)
        {
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences"))
                {
                    if (k == null) return;
                    string pref = pinIgpu ? "SwapEffectUpgradeEnable=1;GpuPreference=1;" : "SwapEffectUpgradeEnable=1;GpuPreference=0;";
                    k.SetValue(Application.ExecutablePath, pref, RegistryValueKind.String);
                    string edge = FindEdgeExe();
                    if (!string.IsNullOrEmpty(edge)) k.SetValue(edge, pref, RegistryValueKind.String);
                    string mpv = FindMpvExe();
                    if (!string.IsNullOrEmpty(mpv)) k.SetValue(mpv, pref, RegistryValueKind.String);
                    string wvRoot = @"C:\Program Files (x86)\Microsoft\EdgeWebView\Application";
                    if (Directory.Exists(wvRoot))
                        foreach (string exe in Directory.GetFiles(wvRoot, "msedgewebview2.exe", SearchOption.AllDirectories))
                            k.SetValue(exe, pref, RegistryValueKind.String);
                }
            }
            catch { }
        }
    }

    static class Native
    {
        public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        public const int DWMWA_BORDER_COLOR = 34;
        public const int DWMWA_CAPTION_COLOR = 35;
        public const int DWMWCP_ROUND = 2;

        public const int GWL_HWNDPARENT = -8;
        public const int GWL_EXSTYLE = -20;
        public const long WS_EX_TOPMOST = 0x00000008L;
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_SHOWWINDOW = 0x0040;
        public const uint WM_CLOSE = 0x0010;
        public const uint WM_NCLBUTTONDOWN = 0x00A1;
        public const int HTCAPTION = 2;

        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        public const uint EVENT_SYSTEM_MINIMIZESTART = 0x0016;
        public const uint EVENT_SYSTEM_MINIMIZEEND = 0x0017;
        public const uint EVENT_OBJECT_DESTROY = 0x8001;
        public const uint EVENT_OBJECT_LOCATIONCHANGE = 0x800B;
        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;

        public static readonly IntPtr HWND_TOP = IntPtr.Zero;
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        public delegate void WinEventDelegate(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; public int Width { get { return Right - Left; } } public int Height { get { return Bottom - Top; } } }

        [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr value);
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref uint attrValue, int attrSize);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out RECT rect, int size);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr SendMessageW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool PostMessageW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")] public static extern bool ReleaseCapture();
        [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr hIcon);
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)] public static extern uint ExtractIconExW(string lpszFile, int nIconIndex, out IntPtr phiconLarge, out IntPtr phiconSmall, uint nIcons);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)] public static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)] public static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool IsZoomed(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT r);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

        public static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex)
        {
            return IntPtr.Size == 8 ? GetWindowLongPtr64(hWnd, nIndex) : new IntPtr(GetWindowLong32(hWnd, nIndex));
        }

        public static bool IsTopMost(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero || !IsWindow(hWnd)) return false;
            return (GetWindowLongPtr(hWnd, GWL_EXSTYLE).ToInt64() & WS_EX_TOPMOST) != 0;
        }

        public static bool SetTopMost(IntPtr hWnd, bool on)
        {
            int ignored;
            return SetTopMost(hWnd, on, out ignored);
        }

        public static bool SetTopMost(IntPtr hWnd, bool on, out int lastError)
        {
            lastError = 0;
            if (hWnd == IntPtr.Zero || !IsWindow(hWnd))
            {
                lastError = 1400; // ERROR_INVALID_WINDOW_HANDLE
                return false;
            }
            const uint flags = SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE;
            try
            {
                if (on)
                {
                    if (IsTopMost(hWnd)) return true;
                    // Experimentally verified Windows 11 transition: HWND_NOTOPMOST -> HWND_TOPMOST
                    // reliably sets WS_EX_TOPMOST (0x8) without moving, resizing, or activating.
                    if (!SetWindowPos(hWnd, HWND_NOTOPMOST, 0, 0, 0, 0, flags))
                        lastError = Marshal.GetLastWin32Error();
                    if (!SetWindowPos(hWnd, HWND_TOPMOST, 0, 0, 0, 0, flags))
                        lastError = Marshal.GetLastWin32Error();
                    bool ok = IsWindow(hWnd) && IsTopMost(hWnd);
                    if (ok) lastError = 0;
                    return ok;
                }
                if (!IsTopMost(hWnd)) return true;
                if (!SetWindowPos(hWnd, HWND_NOTOPMOST, 0, 0, 0, 0, flags))
                    lastError = Marshal.GetLastWin32Error();
                bool cleared = IsWindow(hWnd) && !IsTopMost(hWnd);
                if (cleared) lastError = 0;
                return cleared;
            }
            catch
            {
                lastError = Marshal.GetLastWin32Error();
                return false;
            }
        }
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassNameW(IntPtr hWnd, StringBuilder sb, int max);
        [DllImport("user32.dll")] public static extern IntPtr SetWinEventHook(uint eMin, uint eMax, IntPtr hmod, WinEventDelegate cb, uint idProcess, uint idThread, uint flags);
        [DllImport("user32.dll")] public static extern bool UnhookWinEvent(IntPtr hook);
        [DllImport("psapi.dll")] public static extern bool EmptyWorkingSet(IntPtr hProcess);

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEM_BATTERY_STATE
        {
            [MarshalAs(UnmanagedType.U1)] public bool AcOnLine, BatteryPresent, Charging, Discharging;
            public byte Spare1, Spare2, Spare3, Tag;
            public uint MaxCapacity, RemainingCapacity;
            public int Rate;
            public uint EstimatedTime, DefaultAlert1, DefaultAlert2;
        }
        [DllImport("powrprof.dll")]
        public static extern uint CallNtPowerInformation(int InfoLevel, IntPtr InBuf, int InLen, out SYSTEM_BATTERY_STATE OutBuf, int OutLen);

        [StructLayout(LayoutKind.Sequential)]
        public struct PROCESS_POWER_THROTTLING_STATE { public uint Version, ControlMask, StateMask; }
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetProcessInformation(IntPtr hProcess, int InfoClass, ref PROCESS_POWER_THROTTLING_STATE Info, int Size);

        [StructLayout(LayoutKind.Sequential)]
        public struct DEVPROPKEY { public Guid fmtid; public uint pid; }
        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        public static extern uint CM_Locate_DevNodeW(out uint dn, string id, uint fl);
        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        public static extern uint CM_Get_DevNode_PropertyW(uint dn, ref DEVPROPKEY pk, out uint pt, byte[] buf, ref uint sz, uint fl);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct PROCESSENTRY32W
        {
            public uint dwSize, cntUsage, th32ProcessID;
            public IntPtr th32DefaultHeapID;
            public uint th32ModuleID, cntThreads, th32ParentProcessID;
            public int pcPriClassBase;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szExeFile;
        }
        [DllImport("kernel32.dll", SetLastError = true)] public static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint pid);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern bool Process32FirstW(IntPtr hSnap, ref PROCESSENTRY32W lppe);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern bool Process32NextW(IntPtr hSnap, ref PROCESSENTRY32W lppe);
        [DllImport("kernel32.dll")] public static extern bool CloseHandle(IntPtr h);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct DEVMODEW
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
            public ushort dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
            public uint dmFields;
            public int dmPositionX, dmPositionY;
            public uint dmDisplayOrientation, dmDisplayFixedOutput;
            public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
            public ushort dmLogPixels;
            public uint dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags, dmDisplayFrequency;
            public uint dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
        }
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool EnumDisplaySettingsW(string dev, int mode, ref DEVMODEW dm);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int ChangeDisplaySettingsExW(string dev, ref DEVMODEW dm, IntPtr hwnd, uint flags, IntPtr param);

        public static int GetCurrentRefreshHz()
        {
            try { var dm = new DEVMODEW { dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODEW)) }; if (EnumDisplaySettingsW(null, -1, ref dm)) return (int)dm.dmDisplayFrequency; } catch { }
            return 0;
        }

        public static bool SetRefreshHz(int targetHz)
        {
            try
            {
                var dm = new DEVMODEW { dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODEW)) };
                if (!EnumDisplaySettingsW(null, -1, ref dm)) return false;
                if ((int)dm.dmDisplayFrequency == targetHz) return true;
                dm.dmDisplayFrequency = (uint)targetHz;
                dm.dmFields = 0x00400000;
                return ChangeDisplaySettingsExW(null, ref dm, IntPtr.Zero, 0, IntPtr.Zero) == 0;
            }
            catch { return false; }
        }

        public static void ApplyModernWindowChrome(IntPtr hwnd, bool roundCorners, Color borderColor)
        {
            try
            {
                int dark = 1;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, 4);
                int corner = roundCorners ? DWMWCP_ROUND : 1;
                DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, 4);
                uint bCol = Theme.ToColorRef(borderColor);
                DwmSetWindowAttribute(hwnd, DWMWA_BORDER_COLOR, ref bCol, 4);
                uint cCol = Theme.ToColorRef(Theme.BarBot);
                DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref cCol, 4);
            }
            catch { }
        }

        public static RECT GetVisibleBounds(IntPtr hwnd)
        {
            RECT r;
            if (DwmGetWindowAttribute(hwnd, DWMWA_EXTENDED_FRAME_BOUNDS, out r, Marshal.SizeOf(typeof(RECT))) == 0 && r.Width > 0 && r.Height > 0)
                return r;
            GetWindowRect(hwnd, out r);
            return r;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr LoadLibraryW(string name);
        [DllImport("kernel32.dll", CharSet = CharSet.Ansi)] public static extern IntPtr GetProcAddress(IntPtr h, string proc);
        [DllImport("kernel32.dll")] public static extern bool FreeLibrary(IntPtr h);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int ADL2_Create(AdlMalloc cb, int enumConn, out IntPtr ctx);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int ADL2_Destroy(IntPtr ctx);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int ADL2_PmLog(IntPtr ctx, int idx, byte[] buf);
        delegate IntPtr AdlMalloc(int size);
        static IntPtr AllocMem(int s) { return Marshal.AllocHGlobal(s); }
        static readonly AdlMalloc _adlAlloc = new AdlMalloc(AllocMem);

        public static int ReadAmdVcnClockMhz()
        {
            IntPtr h = LoadLibraryW(@"C:\Windows\System32\atiadlxx.dll");
            if (h == IntPtr.Zero) return -1;
            IntPtr ctx = IntPtr.Zero;
            try
            {
                IntPtr pC = GetProcAddress(h, "ADL2_Main_Control_Create"), pD = GetProcAddress(h, "ADL2_Main_Control_Destroy"), pP = GetProcAddress(h, "ADL2_New_QueryPMLogData_Get");
                if (pC == IntPtr.Zero || pD == IntPtr.Zero || pP == IntPtr.Zero) return -1;
                if (((ADL2_Create)Marshal.GetDelegateForFunctionPointer(pC, typeof(ADL2_Create)))(_adlAlloc, 1, out ctx) != 0) return -1;
                byte[] buf = new byte[4096];
                if (((ADL2_PmLog)Marshal.GetDelegateForFunctionPointer(pP, typeof(ADL2_PmLog)))(ctx, 0, buf) == 0)
                {
                    int sup = BitConverter.ToInt32(buf, 4 + 7 * 8);
                    int val = BitConverter.ToInt32(buf, 8 + 7 * 8);
                    return sup != 0 ? val : -1;
                }
            }
            catch { }
            finally
            {
                if (ctx != IntPtr.Zero) try { IntPtr pD = GetProcAddress(h, "ADL2_Main_Control_Destroy"); ((ADL2_Destroy)Marshal.GetDelegateForFunctionPointer(pD, typeof(ADL2_Destroy)))(ctx); } catch { }
                FreeLibrary(h);
            }
            return -1;
        }

        [DllImport("dxgi.dll")] static extern int CreateDXGIFactory1(ref Guid riid, out IntPtr factory);
        [ComImport, Guid("770aae78-f26f-4dba-a829-253c83d1b387"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IDxgiFactory1 { void _a(); void _b(); void _c(); void _d(); void _e(); void _f(); void _g(); void _h(); void _k(); [PreserveSig] int EnumAdapters1(uint i, out IntPtr a); [PreserveSig] int IsCurrent(); }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct DXGI_ADAPTER_DESC1
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
            public uint VendorId, DeviceId, SubSysId, Revision;
            public UIntPtr DedicatedVideoMemory, DedicatedSystemMemory, SharedSystemMemory;
            public uint LuidLow;
            public int LuidHigh;
            public uint Flags;
        }
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DxgiGetDesc1Del(IntPtr a, out DXGI_ADAPTER_DESC1 d);
        static string _igpuGpuFlags;

        /// <summary>
        /// Pins Chromium/WebView2 GPU processes to the integrated GPU LUID and skips Vulkan ICD probing so dGPU remains in D3 sleep on launch.
        /// </summary>
        public static string GetIGpuBrowserFlags()
        {
            if (_igpuGpuFlags != null) return _igpuGpuFlags;
            string luidArg = "";
            IntPtr fp = IntPtr.Zero;
            try
            {
                Guid g = new Guid("770aae78-f26f-4dba-a829-253c83d1b387");
                if (CreateDXGIFactory1(ref g, out fp) == 0 && fp != IntPtr.Zero)
                {
                    var f = (IDxgiFactory1)Marshal.GetObjectForIUnknown(fp);
                    for (uint i = 0; i < 4; i++)
                    {
                        IntPtr ap;
                        if (f.EnumAdapters1(i, out ap) != 0) break;
                        try
                        {
                            IntPtr vtbl = Marshal.ReadIntPtr(ap);
                            var fn = (DxgiGetDesc1Del)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(vtbl, 10 * IntPtr.Size), typeof(DxgiGetDesc1Del));
                            DXGI_ADAPTER_DESC1 d;
                            if (fn(ap, out d) == 0 && (d.Flags & 2u) == 0 && (d.VendorId == 0x1002u || d.VendorId == 0x8086u))
                            {
                                luidArg = string.Format(" --use-adapter-luid={0},{1}", d.LuidHigh, d.LuidLow);
                                break;
                            }
                        }
                        finally { Marshal.Release(ap); }
                    }
                }
            }
            catch { }
            finally { if (fp != IntPtr.Zero) try { Marshal.Release(fp); } catch { } }
            _igpuGpuFlags = "--disable-vulkan --use-angle=d3d11" + luidArg;
            return _igpuGpuFlags;
        }
    }

    static class Gfx
    {
        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            var gp = new GraphicsPath();
            float d = radius * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            gp.AddArc(r.X, r.Y, d, d, 180, 90);
            gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }
    }

    // Bespoke obsidian cinema title bar with service-reactive ambient edge glow & zero duplicate window buttons when docked
    sealed class CinemaBar : Control
    {
        public string ActiveService = "Home";
        public string PowerText = "AC";
        public Color PowerColor = Theme.Mint;
        public bool IsDockedMode = false;
        public bool ShowMinMaxButtons = true;
        public bool ShowMpvPill = false;
        public bool MpvBusy = false;
        public bool IsMaximized = false;
        public bool MenuOpen = false;
        public string TooltipDetail = "";

        public event Action HomeClicked;
        public event Action RefreshClicked;
        public event Action<string> ServiceClicked;
        public event Action MpvClicked;
        public event Action PowerClicked;
        public event Action MenuClicked;
        public event Action MinimizeClicked;
        public event Action MaximizeClicked;
        public event Action CloseClicked;
        public event Action DragStarted;
        public event Action DoubleClicked;

        static readonly string[] Services = new[] { "YouTube", "Netflix", "Prime", "Hotstar", "Twitch" };
        readonly Dictionary<string, Rectangle> _svcRects = new Dictionary<string, Rectangle>();
        Rectangle _rcHome, _rcHomeBtn, _rcRefreshBtn, _rcMpv, _rcPower, _rcMenu, _rcMin, _rcMax, _rcClose, _rcCapsule;
        string _hover = "";
        readonly Font _fBrand = new Font("Segoe UI Semibold", 9.5f);
        readonly Font _fTab = new Font("Segoe UI Semibold", 8.5f);
        readonly Font _fPower = new Font("Segoe UI Semibold", 8.0f);
        readonly ToolTip _tt = new ToolTip { InitialDelay = 220, ReshowDelay = 120 };
        readonly Bitmap _prismBmp;
        string _lastTt = "";
        bool _showBrandText = true;
        bool _compactMpv = false;

        public CinemaBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.BarBot;
            Height = 44;
            Dock = DockStyle.Top;
            try
            {
                using (var s = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("StreamLite.icon64.png"))
                    if (s != null) _prismBmp = new Bitmap(s);
            }
            catch { }
        }

        internal static bool ShouldShowServiceCapsule(int leftLimit, int rightLimit, int serviceCount, int minTabW, int capPad)
        {
            if (serviceCount <= 0) return false;
            return (rightLimit - leftLimit) >= (serviceCount * minTabW + capPad * 2);
        }

        void UpdateLayoutRects()
        {
            _svcRects.Clear();
            int rightX = Width - 6;

            _rcClose = new Rectangle(rightX - 36, 7, 32, 30); rightX -= 38;
            if (ShowMinMaxButtons)
            {
                _rcMax = new Rectangle(rightX - 32, 7, 30, 30); rightX -= 34;
                _rcMin = new Rectangle(rightX - 32, 7, 30, 30); rightX -= 38;
            }
            else { _rcMax = Rectangle.Empty; _rcMin = Rectangle.Empty; rightX -= 2; }

            _rcMenu = new Rectangle(rightX - 30, 7, 30, 30); rightX -= 36;

            Size pSz = TextRenderer.MeasureText(PowerText, _fPower);
            int pW = Math.Max(60, pSz.Width + 24);
            _rcPower = new Rectangle(rightX - pW, 8, pW, 28);
            int rightAfterPower = _rcPower.Left - 8;

            bool hasMpv = (ShowMpvPill || MpvBusy);
            int fullMpvW = hasMpv ? (MpvBusy ? 82 : 62) : 0;
            const int fullLeftEnd = 192;
            const int compactLeftEnd = 108;
            const int minGap = 8;

            int fullNeed = fullLeftEnd + minGap + (hasMpv ? fullMpvW + 8 : 0);
            _showBrandText = rightAfterPower >= fullNeed;
            if (_showBrandText)
            {
                _rcHome = new Rectangle(10, 8, 114, 28);
                _rcHomeBtn = new Rectangle(128, 7, 30, 30);
                _rcRefreshBtn = new Rectangle(162, 7, 30, 30);
                _compactMpv = false;
            }
            else
            {
                _rcHome = new Rectangle(10, 7, 30, 30);
                _rcHomeBtn = new Rectangle(44, 7, 30, 30);
                _rcRefreshBtn = new Rectangle(78, 7, 30, 30);
                _compactMpv = hasMpv && (rightAfterPower < compactLeftEnd + minGap + fullMpvW + 8);
            }

            if (hasMpv)
            {
                int mW = _compactMpv ? 34 : fullMpvW;
                _rcMpv = new Rectangle(rightAfterPower - mW, 8, mW, 28);
                rightX = _rcMpv.Left - 8;
            }
            else
            {
                _rcMpv = Rectangle.Empty;
                rightX = rightAfterPower;
            }

            int tabW = 74;
            int capPad = 4;
            int capW = Services.Length * tabW + capPad * 2;
            int capX = (Width - capW) / 2;
            int leftLimit = (_showBrandText ? fullLeftEnd : compactLeftEnd) + 8;
            int rightLimit = rightX - 6;
            const int minTabW = 50;
            if (!ShouldShowServiceCapsule(leftLimit, rightLimit, Services.Length, minTabW, capPad))
            {
                _rcCapsule = Rectangle.Empty;
                return;
            }
            if (capX < leftLimit) capX = leftLimit;
            if (capX + capW > rightLimit)
            {
                tabW = Math.Max(minTabW, (rightLimit - leftLimit - capPad * 2) / Services.Length);
                capW = Services.Length * tabW + capPad * 2;
                capX = Math.Max(leftLimit, (leftLimit + rightLimit - capW) / 2);
            }
            _rcCapsule = new Rectangle(capX, 6, capW, 32);
            for (int i = 0; i < Services.Length; i++)
                _svcRects[Services[i]] = new Rectangle(capX + capPad + i * tabW, 9, tabW, 26);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            UpdateLayoutRects();
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color svcAccent = Theme.ServiceAccent(ActiveService);

            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), Theme.BarTop, Theme.BarBot, LinearGradientMode.Vertical))
                g.FillRectangle(bg, 0, 0, Width, Height);

            // Subtle machined top-edge specular bevel (1px glass highlight)
            using (var bev = new Pen(Color.FromArgb(18, 255, 255, 255), 1f))
                g.DrawLine(bev, 0, 0, Width, 0);

            // Subtle ambient top-center accent wash reflecting current streaming service (10% alpha max)
            if (!_rcCapsule.IsEmpty)
            {
                using (var glowBrush = new LinearGradientBrush(new Rectangle(Math.Max(0, _rcCapsule.X - 60), 0, _rcCapsule.Width + 120, Height), Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
                {
                    var cb = new ColorBlend
                    {
                        Colors = new[] { Color.Transparent, Color.FromArgb(20, svcAccent), Color.Transparent },
                        Positions = new[] { 0f, 0.5f, 1f }
                    };
                    glowBrush.InterpolationColors = cb;
                    g.FillRectangle(glowBrush, Math.Max(0, _rcCapsule.X - 60), 0, _rcCapsule.Width + 120, Height);
                }
            }

            // Crisp bottom hairline with reactive service glow center
            using (var lineBrush = new LinearGradientBrush(new Rectangle(0, Height - 1, Width, 1), Theme.BorderSoft, Theme.BorderSoft, LinearGradientMode.Horizontal))
            {
                var cb = new ColorBlend
                {
                    Colors = new[] { Theme.BorderSoft, Color.FromArgb(145, svcAccent), Theme.BorderSoft },
                    Positions = new[] { 0f, 0.5f, 1f }
                };
                lineBrush.InterpolationColors = cb;
                using (var p = new Pen(lineBrush, 1.5f)) g.DrawLine(p, 0, Height - 1, Width, Height - 1);
            }

            // Left: clickable Brand / Launchpad button (embedded 64px crystal prism icon; collapses wordmark below ~490px)
            if (_hover == "home")
            {
                using (var hp = Gfx.RoundRect(new RectangleF(_rcHome.X, _rcHome.Y, _rcHome.Width, _rcHome.Height), 7))
                using (var hb = new SolidBrush(Theme.Surface))
                    g.FillPath(hb, hp);
            }
            int ix = _showBrandText ? 13 : (_rcHome.X + (_rcHome.Width - 24) / 2);
            int iy = _showBrandText ? 10 : (_rcHome.Y + (_rcHome.Height - 24) / 2);
            if (_prismBmp != null)
            {
                var prevMode = g.InterpolationMode;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(_prismBmp, new Rectangle(ix, iy, 24, 24));
                g.InterpolationMode = prevMode;
            }
            else
            {
                using (var gp = Gfx.RoundRect(new RectangleF(ix + 2, iy + 2, 20, 20), 6))
                using (var br = new LinearGradientBrush(new Rectangle(ix + 2, iy + 2, 20, 20), Theme.Accent, Theme.Mint, 45f))
                    g.FillPath(br, gp);
                using (var bPlay = new SolidBrush(Color.FromArgb(9, 13, 20)))
                    g.FillPolygon(bPlay, new[] { new PointF(ix + 9.2f, iy + 7.2f), new PointF(ix + 9.2f, iy + 16.8f), new PointF(ix + 16.4f, iy + 12.0f) });
            }
            if (_showBrandText)
            {
                using (var bTxt = new SolidBrush(Theme.Text))
                    g.DrawString("StreamLite", _fBrand, bTxt, 43, 12);
            }

            DrawNavIconBtn(g, _rcHomeBtn, _hover == "homebtn", ActiveService == "Home", "home");
            DrawNavIconBtn(g, _rcRefreshBtn, _hover == "refresh", false, "refresh");

            // Center capsule (hidden at narrow / Mini PiP widths so controls never overlap)
            if (!_rcCapsule.IsEmpty)
            {
                using (var capP = Gfx.RoundRect(new RectangleF(_rcCapsule.X, _rcCapsule.Y, _rcCapsule.Width, _rcCapsule.Height), 10))
                using (var capB = new SolidBrush(Theme.Capsule))
                using (var capPen = new Pen(Theme.Border, 1f))
                { g.FillPath(capB, capP); g.DrawPath(capPen, capP); }

                foreach (string svc in Services)
                {
                    Rectangle r = _svcRects[svc];
                    bool active = string.Equals(ActiveService, svc, StringComparison.OrdinalIgnoreCase);
                    bool hov = _hover == "svc:" + svc;
                    Color sa = Theme.ServiceAccent(svc);
                    if (active || hov)
                    {
                        using (var sp = Gfx.RoundRect(new RectangleF(r.X + 1, r.Y, r.Width - 2, r.Height), 7))
                        using (var sb = new SolidBrush(active ? Color.FromArgb(34, sa) : Color.FromArgb(24, 32, 46)))
                            g.FillPath(sb, sp);
                        if (active)
                        {
                            using (var sp2 = Gfx.RoundRect(new RectangleF(r.X + 1, r.Y, r.Width - 2, r.Height), 7))
                            using (var bp = new Pen(Color.FromArgb(85, sa), 1f))
                                g.DrawPath(bp, sp2);
                        }
                    }
                    if (active)
                    {
                        using (var u = new Pen(sa, 2f))
                            g.DrawLine(u, r.X + 20, r.Bottom - 1.5f, r.Right - 20, r.Bottom - 1.5f);
                    }
                    Color tc = active ? Theme.Text : (hov ? Color.FromArgb(220, 229, 240) : Theme.Muted);
                    TextRenderer.DrawText(g, svc, _fTab, r, tc, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }

            // Right: Optional 1-click '▶ mpv' pill on YouTube / Twitch
            if ((ShowMpvPill || MpvBusy) && !_rcMpv.IsEmpty)
            {
                Color mc = MpvBusy ? Theme.Amber : Theme.Mint;
                using (var mp = Gfx.RoundRect(new RectangleF(_rcMpv.X, _rcMpv.Y, _rcMpv.Width, _rcMpv.Height), 9))
                using (var mb = new SolidBrush(_hover == "mpv" || MpvBusy ? Color.FromArgb(46, mc) : Color.FromArgb(24, mc)))
                using (var mPen = new Pen(Color.FromArgb(_hover == "mpv" || MpvBusy ? 190 : 110, mc), 1f))
                { g.FillPath(mb, mp); g.DrawPath(mPen, mp); }
                string mpvLabel = _compactMpv ? (MpvBusy ? "…" : "▶") : (MpvBusy ? "▶ loading" : "▶ mpv");
                TextRenderer.DrawText(g, mpvLabel, _fPower, _rcMpv, mc, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            // Right: Calm power status pill
            using (var pp = Gfx.RoundRect(new RectangleF(_rcPower.X, _rcPower.Y, _rcPower.Width, _rcPower.Height), 9))
            using (var pb = new SolidBrush(_hover == "power" ? Theme.SurfaceHi : Color.FromArgb(20, PowerColor)))
            using (var pPen = new Pen(Color.FromArgb(100, PowerColor), 1f))
            { g.FillPath(pb, pp); g.DrawPath(pPen, pp); }
            using (var db = new SolidBrush(PowerColor)) g.FillEllipse(db, _rcPower.X + 10, _rcPower.Y + 10, 8, 8);
            TextRenderer.DrawText(g, PowerText, _fPower, new Rectangle(_rcPower.X + 20, _rcPower.Y, _rcPower.Width - 24, _rcPower.Height), PowerColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            // Right: '⋯' menu chip
            if (_hover == "menu" || MenuOpen)
            {
                using (var gp = Gfx.RoundRect(new RectangleF(_rcMenu.X, _rcMenu.Y, _rcMenu.Width, _rcMenu.Height), 7))
                using (var b = new SolidBrush(MenuOpen ? Color.FromArgb(36, Theme.Accent) : Theme.SurfaceHi))
                    g.FillPath(b, gp);
            }
            using (var db = new SolidBrush(MenuOpen ? Theme.Accent : Theme.Muted))
            {
                int cy = _rcMenu.Y + _rcMenu.Height / 2 - 2;
                int cx = _rcMenu.X + _rcMenu.Width / 2;
                g.FillEllipse(db, cx - 8, cy, 3.5f, 3.5f);
                g.FillEllipse(db, cx - 1.5f, cy, 3.5f, 3.5f);
                g.FillEllipse(db, cx + 5, cy, 3.5f, 3.5f);
            }

            if (ShowMinMaxButtons)
            {
                DrawWinBtn(g, _rcMin, _hover == "min", false, "min");
                DrawWinBtn(g, _rcMax, _hover == "max", false, "max");
            }
            DrawWinBtn(g, _rcClose, _hover == "close", true, "close");
        }

        void DrawNavIconBtn(Graphics g, Rectangle r, bool hov, bool active, string kind)
        {
            if (hov || active)
            {
                using (var gp = Gfx.RoundRect(new RectangleF(r.X + 1, r.Y + 2, r.Width - 2, r.Height - 4), 7))
                using (var hb = new SolidBrush(active ? Color.FromArgb(28, Theme.Accent) : Theme.SurfaceHi))
                using (var hp = new Pen(active ? Color.FromArgb(95, Theme.Accent) : Theme.BorderSoft, 1f))
                { g.FillPath(hb, gp); g.DrawPath(hp, gp); }
            }
            int cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2;
            Color col = active ? Theme.Accent : (hov ? Theme.Text : Theme.Muted);
            using (var p = new Pen(col, 1.45f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                if (kind == "home")
                {
                    g.DrawLines(p, new[] { new PointF(cx - 6.5f, cy - 0.5f), new PointF(cx, cy - 6.2f), new PointF(cx + 6.5f, cy - 0.5f) });
                    g.DrawLines(p, new[] { new PointF(cx - 4.8f, cy + 0.8f), new PointF(cx - 4.8f, cy + 6.0f), new PointF(cx - 1.5f, cy + 6.0f), new PointF(cx - 1.5f, cy + 2.5f), new PointF(cx + 1.5f, cy + 2.5f), new PointF(cx + 1.5f, cy + 6.0f), new PointF(cx + 4.8f, cy + 6.0f), new PointF(cx + 4.8f, cy + 0.8f) });
                }
                else
                {
                    g.DrawArc(p, cx - 5.5f, cy - 5.5f, 11f, 11f, -45f, 290f);
                    g.DrawLines(p, new[] { new PointF(cx + 1.8f, cy - 5.8f), new PointF(cx + 5.2f, cy - 5.2f), new PointF(cx + 4.5f, cy - 1.6f) });
                }
            }
        }

        void DrawWinBtn(Graphics g, Rectangle r, bool hov, bool danger, string kind)
        {
            if (hov)
            {
                using (var gp = Gfx.RoundRect(new RectangleF(r.X + 1, r.Y + 2, r.Width - 2, r.Height - 4), 6))
                using (var b = new SolidBrush(danger ? Color.FromArgb(196, 43, 55) : Theme.SurfaceHi))
                    g.FillPath(b, gp);
            }
            int cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2;
            using (var p = new Pen(hov ? Color.White : Theme.Muted, 1.3f))
            {
                if (kind == "min") g.DrawLine(p, cx - 5, cy + 1, cx + 5, cy + 1);
                else if (kind == "max")
                {
                    if (IsMaximized) { g.DrawRectangle(p, cx - 3, cy - 5, 8, 8); g.DrawRectangle(p, cx - 5, cy - 3, 8, 8); }
                    else g.DrawRectangle(p, cx - 5, cy - 4, 9, 9);
                }
                else { g.DrawLine(p, cx - 4.2f, cy - 4.2f, cx + 4.2f, cy + 4.2f); g.DrawLine(p, cx + 4.2f, cy - 4.2f, cx - 4.2f, cy + 4.2f); }
            }
        }

        string HitTest(Point pt)
        {
            if (_rcHome.Contains(pt)) return "home";
            if (_rcHomeBtn.Contains(pt)) return "homebtn";
            if (_rcRefreshBtn.Contains(pt)) return "refresh";
            foreach (var kv in _svcRects) if (kv.Value.Contains(pt)) return "svc:" + kv.Key;
            if ((ShowMpvPill || MpvBusy) && _rcMpv.Contains(pt)) return "mpv";
            if (_rcPower.Contains(pt)) return "power";
            if (_rcMenu.Contains(pt)) return "menu";
            if (ShowMinMaxButtons && _rcMin.Contains(pt)) return "min";
            if (ShowMinMaxButtons && _rcMax.Contains(pt)) return "max";
            if (_rcClose.Contains(pt)) return "close";
            return "";
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            string h = HitTest(e.Location);
            if (h != _hover) { _hover = h; Cursor = string.IsNullOrEmpty(h) ? Cursors.Default : Cursors.Hand; Invalidate(); }
            string wantTt = h == "mpv" ? (MpvBusy ? "Starting native mpv playback..." : "Open current stream in native mpv (d3d11va, optional)")
                : (h == "power" ? TooltipDetail
                : (h == "home" || h == "homebtn" ? "Home Launchpad"
                : (h == "refresh" ? "Reload Page (F5 / Ctrl+R)"
                : (h == "menu" ? "Controls, Power & DRM Lab" : ""))));
            if (wantTt != _lastTt) { _lastTt = wantTt; _tt.SetToolTip(this, wantTt); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { if (_hover != "") { _hover = ""; Invalidate(); } base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) { base.OnMouseDown(e); return; }
            string h = HitTest(e.Location);
            if (h == "") { if (e.Clicks == 2) { if (DoubleClicked != null) DoubleClicked(); } else if (DragStarted != null) DragStarted(); return; }
            if (h == "home" || h == "homebtn") { if (HomeClicked != null) HomeClicked(); }
            else if (h == "refresh") { if (RefreshClicked != null) RefreshClicked(); }
            else if (h.StartsWith("svc:")) { if (ServiceClicked != null) ServiceClicked(h.Substring(4)); }
            else if (h == "mpv") { if (MpvClicked != null) MpvClicked(); }
            else if (h == "power") { if (PowerClicked != null) PowerClicked(); }
            else if (h == "menu") { if (MenuClicked != null) MenuClicked(); }
            else if (h == "min") { if (MinimizeClicked != null) MinimizeClicked(); }
            else if (h == "max") { if (MaximizeClicked != null) MaximizeClicked(); }
            else if (h == "close") { if (CloseClicked != null) CloseClicked(); }
            base.OnMouseDown(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _fBrand.Dispose(); _fTab.Dispose(); _fPower.Dispose(); _tt.Dispose(); if (_prismBmp != null) _prismBmp.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // Custom-painted pill toggle switch row (looks like Linear / macOS Sequoia, with zero boxy gray WinForms buttons)
    sealed class MenuRow : Control
    {
        public string Title;
        public string ValueText = "";
        public bool IsToggle = false;
        public bool ToggleOn = false;
        public Color AccentColor = Theme.Mint;
        public bool RowEnabled = true;
        public event Action RowClicked;

        bool _hov = false;
        readonly Font _fTitle = new Font("Segoe UI Semibold", 8.4f);
        readonly Font _fVal = new Font("Segoe UI Semibold", 7.9f);

        public MenuRow()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Height = 32;
            Cursor = Cursors.Hand;
            BackColor = Theme.Panel;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Panel);

            if (_hov && RowEnabled)
            {
                using (var gp = Gfx.RoundRect(new RectangleF(0, 1, Width - 1, Height - 2), 7))
                using (var b = new SolidBrush(Theme.Surface))
                    g.FillPath(b, gp);
            }

            Color tc = !RowEnabled ? Theme.Dim : Theme.Text;
            TextRenderer.DrawText(g, Title, _fTitle, new Rectangle(10, 0, Width - 108, Height), tc, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            if (IsToggle)
            {
                var tr = new RectangleF(Width - 46, (Height - 18) / 2f, 36, 18);
                Color track = !RowEnabled ? Theme.BorderSoft : (ToggleOn ? Color.FromArgb(46, AccentColor) : Theme.SurfaceHi);
                Color ring = !RowEnabled ? Theme.BorderSoft : (ToggleOn ? AccentColor : Theme.Border);
                using (var tp = Gfx.RoundRect(tr, 9))
                using (var tb = new SolidBrush(track))
                using (var pen = new Pen(ring, 1f))
                { g.FillPath(tb, tp); g.DrawPath(pen, tp); }
                float kx = ToggleOn ? (tr.Right - 15) : (tr.X + 3);
                using (var kb = new SolidBrush(!RowEnabled ? Theme.Dim : (ToggleOn ? AccentColor : Theme.Muted)))
                    g.FillEllipse(kb, kx, tr.Y + 3, 12, 12);
            }
            else if (!string.IsNullOrEmpty(ValueText))
            {
                Size sz = TextRenderer.MeasureText(ValueText, _fVal);
                int pw = sz.Width + 14;
                var pr = new RectangleF(Width - pw - 6, (Height - 22) / 2f, pw, 22);
                using (var pp = Gfx.RoundRect(pr, 6))
                using (var pb = new SolidBrush(Color.FromArgb(24, AccentColor)))
                using (var pen = new Pen(Color.FromArgb(75, AccentColor), 1f))
                { g.FillPath(pb, pp); g.DrawPath(pen, pp); }
                TextRenderer.DrawText(g, ValueText, _fVal, new Rectangle((int)pr.X, (int)pr.Y, (int)pr.Width, (int)pr.Height), AccentColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hov = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hov = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e) { if (RowEnabled && RowClicked != null) RowClicked(); base.OnClick(e); }
        protected override void Dispose(bool disposing) { if (disposing) { _fTitle.Dispose(); _fVal.Dispose(); } base.Dispose(disposing); }
    }

    // Sleek floating dark popover panel with capsule toggles & live hardware readout
    sealed class ControlMenuForm : Form
    {
        public event Action<string> NavigateUrl;
        public event Action NavBack, NavFwd, NavReload, ToggleMute, TogglePin, TogglePip, ToggleFull, LaunchMpv;
        public event Action CyclePower, CycleQuality, ToggleShield, ToggleSponsorBlock, ToggleAudioOnly, ToggleAuto60Hz, ToggleAutoDock, TogglePureDrm, ToggleGpuPref;
        public event Action OpenLab, OpenGpu, OpenMediaInternals, CheckUpdates;

        readonly TextBox _txtUrl = new TextBox();
        readonly Panel _urlWrap = new Panel();
        readonly Label _lblTitleStats = new Label();
        readonly Label _lblMeta = new Label();
        readonly Dictionary<string, MenuRow> _rows = new Dictionary<string, MenuRow>();
        readonly Dictionary<string, Button> _pills = new Dictionary<string, Button>();
        bool _allowDeactivateClose = true;

        public ControlMenuForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Theme.Panel;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 8.6f);
            Size = new Size(344, 540);
            TopMost = true;
            KeyPreview = true;
            DoubleBuffered = true;

            Native.ApplyModernWindowChrome(Handle, true, Theme.Border);
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Hide(); };
            Deactivate += (s, e) => { if (_allowDeactivateClose) Hide(); };
            BuildUi();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.ApplyModernWindowChrome(Handle, true, Theme.Border);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (IsDisposed || !IsHandleCreated) return;
            var ownerForm = Owner as Form;
            if (Visible)
            {
                Native.SetTopMost(Handle, true);
                if (ownerForm != null && ownerForm.IsHandleCreated && ownerForm.TopMost && !Native.IsTopMost(ownerForm.Handle))
                {
                    Native.SetTopMost(ownerForm.Handle, true);
                    Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0, Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
                }
            }
            else if (ownerForm == null || !ownerForm.IsHandleCreated || !ownerForm.TopMost)
            {
                // Avoid demoting an active topmost owner (e.g. Mini PiP) via owned-window HWND_NOTOPMOST.
                Native.SetTopMost(Handle, false);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var p = new Pen(Theme.Border, 1f)) e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
            // Draw soft rounded border around URL box
            if (_urlWrap.Visible)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var ur = new RectangleF(_urlWrap.Left - 1, _urlWrap.Top - 1, _urlWrap.Width + 1, _urlWrap.Height + 1);
                using (var gp = Gfx.RoundRect(ur, 7))
                using (var b = new SolidBrush(Theme.Surface))
                using (var p = new Pen(Theme.BorderSoft, 1f))
                { e.Graphics.FillPath(b, gp); e.Graphics.DrawPath(p, gp); }
            }
        }

        void BuildUi()
        {
            int y = 14, w = Width - 28;
            AddSectionLabel("NAVIGATE", 16, ref y);

            _urlWrap.SetBounds(16, y + 2, w - 4, 28);
            _urlWrap.BackColor = Theme.Surface;
            _txtUrl.SetBounds(8, 5, _urlWrap.Width - 16, 20);
            _txtUrl.BackColor = Theme.Surface;
            _txtUrl.ForeColor = Theme.Text;
            _txtUrl.BorderStyle = BorderStyle.None;
            _txtUrl.Font = new Font("Segoe UI", 8.8f);
            _txtUrl.TabStop = false;
            _txtUrl.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; string u = _txtUrl.Text; Hide(); if (NavigateUrl != null) NavigateUrl(u); }
            };
            _urlWrap.Controls.Add(_txtUrl);
            Controls.Add(_urlWrap);
            y += 38;

            var rowNav = AddPillGrid(14, y, w, 28, 3);
            AddPill(rowNav, "back", "‹ Back", () => { if (NavBack != null) NavBack(); });
            AddPill(rowNav, "fwd", "Forward ›", () => { if (NavFwd != null) NavFwd(); });
            AddPill(rowNav, "rel", "Reload", () => { if (NavReload != null) NavReload(); });
            y += 33;

            var rowWin = AddPillGrid(14, y, w, 28, 4);
            AddPill(rowWin, "mute", "Audio", () => { if (ToggleMute != null) ToggleMute(); });
            AddPill(rowWin, "pin", "Pin", () => { if (TogglePin != null) TogglePin(); });
            AddPill(rowWin, "pip", "PiP", () => { Hide(); if (TogglePip != null) TogglePip(); });
            AddPill(rowWin, "full", "Full", () => { Hide(); if (ToggleFull != null) ToggleFull(); });
            y += 38;

            AddDivider(ref y);
            AddSectionLabel("POWER & PLAYBACK", 16, ref y);
            AddCycleRow("power", "Power Profile", () => { if (CyclePower != null) CyclePower(); }, ref y, w);
            AddCycleRow("quality", "YouTube Quality", () => { if (CycleQuality != null) CycleQuality(); }, ref y, w);
            AddToggleRow("audioonly", "Audio-Only Eco Mode", Theme.Mint, () => { if (ToggleAudioOnly != null) ToggleAudioOnly(); }, ref y, w);
            AddToggleRow("hz60", "Auto 60 Hz on Battery", Theme.Mint, () => { if (ToggleAuto60Hz != null) ToggleAuto60Hz(); }, ref y, w);
            AddToggleRow("shield", "Ad & Ambient Shield", Theme.Mint, () => { if (ToggleShield != null) ToggleShield(); }, ref y, w);
            AddToggleRow("sponsor", "SponsorBlock Skip", Theme.Mint, () => { if (ToggleSponsorBlock != null) ToggleSponsorBlock(); }, ref y, w);
            AddCycleRow("mpv", "Native mpv Player", () => { Hide(); if (LaunchMpv != null) LaunchMpv(); }, ref y, w);

            AddDivider(ref y);
            AddSectionLabel("DRM & HARDWARE LAB", 16, ref y);
            AddToggleRow("dock", "DRM Sites in Edge App", Theme.Mint, () => { if (ToggleAutoDock != null) ToggleAutoDock(); }, ref y, w);
            AddToggleRow("puredrm", "Pure DRM (Zero Hooks)", Theme.Mint, () => { if (TogglePureDrm != null) TogglePureDrm(); }, ref y, w);
            AddCycleRow("gpu", "GPU Routing", () => { if (ToggleGpuPref != null) ToggleGpuPref(); }, ref y, w);
            y += 6;

            var rowLab = AddPillGrid(14, y, w, 28, 4);
            AddPill(rowLab, "lab", "Lab", () => { Hide(); if (OpenLab != null) OpenLab(); }, Theme.Accent);
            AddPill(rowLab, "edgegpu", "GPU", () => { Hide(); if (OpenGpu != null) OpenGpu(); });
            AddPill(rowLab, "internals", "Media", () => { Hide(); if (OpenMediaInternals != null) OpenMediaInternals(); });
            AddPill(rowLab, "update", "Updates", () => { if (CheckUpdates != null) CheckUpdates(); });
            y += 38;

            _lblTitleStats.SetBounds(16, y, w - 4, 17);
            _lblTitleStats.Font = new Font("Consolas", 7.8f, FontStyle.Bold);
            _lblTitleStats.ForeColor = Theme.Mint;
            Controls.Add(_lblTitleStats);
            y += 17;

            _lblMeta.SetBounds(16, y, w - 4, 34);
            _lblMeta.Font = new Font("Segoe UI", 7.7f);
            _lblMeta.ForeColor = Theme.Dim;
            Controls.Add(_lblMeta);
            Height = y + 48;
        }

        void AddSectionLabel(string txt, int x, ref int y)
        {
            var l = new Label { Text = txt, UseMnemonic = false, Bounds = new Rectangle(x, y, Width - 32, 15), Font = new Font("Segoe UI Semibold", 6.9f), ForeColor = Theme.Dim };
            Controls.Add(l);
            y += 17;
        }

        void AddDivider(ref int y)
        {
            var d = new Panel { Bounds = new Rectangle(14, y + 2, Width - 28, 1), BackColor = Theme.BorderSoft };
            Controls.Add(d);
            y += 9;
        }

        void AddToggleRow(string key, string title, Color accent, Action click, ref int y, int w)
        {
            var r = new MenuRow { Title = title, IsToggle = true, AccentColor = accent, Bounds = new Rectangle(12, y, w + 4, 30) };
            r.RowClicked += click;
            Controls.Add(r);
            _rows[key] = r;
            y += 30;
        }

        void AddCycleRow(string key, string title, Action click, ref int y, int w)
        {
            var r = new MenuRow { Title = title, IsToggle = false, AccentColor = Theme.Accent, Bounds = new Rectangle(12, y, w + 4, 30) };
            r.RowClicked += click;
            Controls.Add(r);
            _rows[key] = r;
            y += 30;
        }

        TableLayoutPanel AddPillGrid(int x, int y, int w, int h, int cols)
        {
            var t = new TableLayoutPanel { Bounds = new Rectangle(x, y, w, h), ColumnCount = cols, RowCount = 1, BackColor = BackColor, Margin = Padding.Empty };
            for (int i = 0; i < cols; i++) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            Controls.Add(t);
            return t;
        }

        void AddPill(TableLayoutPanel t, string key, string label, Action click, Color? fg = null)
        {
            var b = new Button
            {
                Text = label, UseMnemonic = false, Dock = DockStyle.Fill, Margin = new Padding(2, 0, 2, 0),
                FlatStyle = FlatStyle.Flat, BackColor = Theme.Surface, ForeColor = fg ?? Theme.Text,
                Font = new Font("Segoe UI Semibold", 7.9f), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Theme.BorderSoft;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.MouseOverBackColor = Theme.SurfaceHi;
            b.Click += (s, e) => click();
            t.Controls.Add(b);
            _pills[key] = b;
        }

        public void Sync(AppSettings s, string currentUrl, bool docked, bool muted, bool pinned, bool miniPip, bool hasMpv, bool mpvInstalling, string engineStat, string detailMeta, bool keepOpenOnCapture = false)
        {
            _allowDeactivateClose = !keepOpenOnCapture;
            if (!_txtUrl.Focused && !string.IsNullOrEmpty(currentUrl)) _txtUrl.Text = currentUrl;
            _pills["mute"].Text = muted ? "Muted" : "Audio";
            _pills["mute"].ForeColor = muted ? Theme.Coral : Theme.Text;
            _pills["mute"].Enabled = !docked;
            _pills["back"].Enabled = !docked;
            _pills["fwd"].Enabled = !docked;
            _pills["rel"].Enabled = !docked;
            _pills["pip"].Enabled = !docked;
            _pills["pip"].ForeColor = miniPip ? Theme.Mint : Theme.Text;
            _pills["full"].Enabled = !docked;
            _pills["pin"].ForeColor = pinned ? Theme.Accent : Theme.Text;

            _rows["power"].ValueText = s.Power == PowerMode.Smart ? "Smart" : (s.Power == PowerMode.Max ? "Max" : "Eco");
            _rows["power"].AccentColor = s.Power == PowerMode.Eco ? Theme.Amber : (s.Power == PowerMode.Max ? Theme.Accent : Theme.Mint);
            _rows["quality"].ValueText = s.Quality == QualityMode.Smart ? "1080p Bat / 4K AC" : (s.Quality == QualityMode.Q1080 ? "1080p" : (s.Quality == QualityMode.Q1440 ? "1440p" : (s.Quality == QualityMode.Max ? "4K Max" : "Auto")));
            _rows["audioonly"].ToggleOn = s.AudioOnly;
            _rows["hz60"].ToggleOn = s.Auto60HzOnBattery;
            _rows["shield"].ToggleOn = s.ShieldOn;
            _rows["sponsor"].ToggleOn = s.SponsorBlock;
            _rows["mpv"].ValueText = mpvInstalling ? "Installing…" : (hasMpv ? "Launch ▸" : "1-Click Setup");
            _rows["mpv"].AccentColor = mpvInstalling ? Theme.Accent : (hasMpv ? Theme.Mint : Theme.Amber);
            _rows["dock"].ToggleOn = s.AutoDockDrm;
            _rows["puredrm"].ToggleOn = s.PureDrm;
            _rows["gpu"].ValueText = s.PinIgpu ? "iGPU Pinned" : "Auto / dGPU";
            _rows["gpu"].AccentColor = s.PinIgpu ? Theme.Mint : Theme.Accent;

            foreach (var r in _rows.Values) r.Invalidate();
            _lblTitleStats.Text = engineStat;
            _lblMeta.Text = detailMeta;
        }
    }

    sealed class StreamLiteForm : Form
    {
        public const string LabHost = "diag.streamlite.local";
        public const string HomeUrl = "https://diag.streamlite.local/home.html";
        public const string LabUrl = "https://diag.streamlite.local/lab.html";
        const int BarHeight = 44;

        static readonly string[] DrmDockHosts = new[] { "netflix.com", "primevideo.com", "hotstar.com", "tv.apple.com", "jiocinema.com", "disneyplus.com" };
        static readonly string[] AdUrlPatterns = new[]
        {
            "*://doubleclick.net/*", "*://*.doubleclick.net/*",
            "*://googlesyndication.com/*", "*://*.googlesyndication.com/*",
            "*://googleadservices.com/*", "*://*.googleadservices.com/*",
            "*://adservice.google.com/*", "*://adservice.google.co.in/*",
            "*://*.youtube.com/pagead/*", "*://*.youtube.com/api/stats/ads*",
            "*://*.youtube.com/ptracking*", "*://*.youtube.com/get_midroll_*",
            "*://*.youtube.com/pcs/activeview*", "*://*.youtube.com/youtubei/v1/log_event*",
            "*://*.youtube-nocookie.com/pagead/*", "*://*.youtube-nocookie.com/api/stats/ads*",
            "*://*.2mdn.net/*", "*://*.amazon-adsystem.com/*", "*://*.scorecardresearch.com/*",
            "*://*.moatads.com/*", "*://*.taboola.com/*", "*://*.outbrain.com/*", "*://*.criteo.com/*",
            "*://*.pubmatic.com/*", "*://*.rubiconproject.com/*", "*://*.openx.net/*",
            "*://*.adnxs.com/*", "*://*.casalemedia.com/*", "*://*.doubleverify.com/*",
            "*://*.adsafeprotected.com/*", "*://*.imrworldwide.com/*", "*://*.quantserve.com/*",
            "*://*.adform.net/*", "*://*.smartadserver.com/*", "*://*.advertising.com/*",
            "*://*.adsrvr.org/*", "*://*.demdex.net/*", "*://*.omtrdc.net/*",
            "*://*.popads.net/*", "*://*.popcash.net/*", "*://*.propellerads.com/*",
            "*://*.adsterra.com/*", "*://*.exoclick.com/*"
        };

        static bool IsAdPopupUri(string uri)
        {
            if (string.IsNullOrEmpty(uri)) return true;
            string u = uri.ToLowerInvariant();
            string[] bad = new[] {
                "doubleclick.net", "googlesyndication.com", "googleadservices.com", "adservice.google.",
                "taboola.com", "outbrain.com", "criteo.com", "popads.net", "popcash.net",
                "propellerads.com", "adsterra.com", "exoclick.com", "adnxs.com", "pubmatic.com",
                "rubiconproject.com", "openx.net", "/pagead/", "/ptracking", "amazon-adsystem.com"
            };
            for (int i = 0; i < bad.Length; i++) if (u.Contains(bad[i])) return true;
            return false;
        }

        const string PureQualityAndProbeTemplate = @"
(function() {
  const CFG = { pureDrm: __PURE_DRM__, qualityTarget: '__QUALITY_TARGET__', audioOnly: __AUDIO_ONLY__, shieldOn: __SHIELD_ON__, sponsorBlock: __SPONSOR_BLOCK__ };
  window.__slCfg = CFG;
  window.__slDiag = window.__slDiag || { activeKeySystem: CFG.pureDrm ? 'Pure Mode' : 'Waiting...', robustness: '-' };

  if (!CFG.pureDrm && navigator.requestMediaKeySystemAccess && !navigator.__slHooked) {
    try {
      navigator.__slHooked = true;
      const origReq = navigator.requestMediaKeySystemAccess.bind(navigator);
      navigator.requestMediaKeySystemAccess = async function(ks, cfgs) {
        const access = await origReq(ks, cfgs);
        try {
          const c = access.getConfiguration ? access.getConfiguration() : null;
          window.__slDiag.activeKeySystem = ks;
          window.__slDiag.robustness = (c && c.videoCapabilities && c.videoCapabilities[0] && c.videoCapabilities[0].robustness) || 'default';
        } catch(_) {}
        return access;
      };
    } catch(_) {}
  }

  function injectCss(id, cssText, enabled) {
    const existing = document.getElementById(id);
    if (!enabled) { if (existing) existing.remove(); return; }
    if (existing) { if (existing.textContent !== cssText) existing.textContent = cssText; return; }
    const target = document.head || document.documentElement;
    if (!target) return;
    const el = document.createElement('style');
    el.id = id;
    el.textContent = cssText;
    target.appendChild(el);
  }

  function applyAudioOnlyStyle() {
    const isYt = /(^|\.)youtube\.com$/i.test(location.hostname);
    injectCss(
      'streamlite-audio-only',
      'video { opacity: 0.02 !important; } .html5-video-player { background: #0a0d13 !important; } .html5-video-player::after { content: ""AUDIO-ONLY ECO MODE · Video Dimmed""; position: absolute; inset: 0; display: grid; place-items: center; color: #34d399; font: 600 15px Segoe UI, sans-serif; letter-spacing: 0.08em; pointer-events: none; }',
      isYt && !!(window.__slCfg && window.__slCfg.audioOnly)
    );
  }

  const AD_DROP_KEYS = {
    adPlacements: 1, playerAds: 1, adSlots: 1, adBreakHeartbeatParams: 1,
    adSafetyReason: 1, adInfoRenderer: 1, bkaEnforcementMessageViewModel: 1
  };
  const AD_ITEM_KEYS = [
    'adSlotRenderer', 'promotedSparklesWebRenderer', 'promotedSparklesTextSearchRenderer',
    'promotedVideoRenderer', 'compactPromotedVideoRenderer', 'compactPromotedItemRenderer',
    'displayAdRenderer', 'bannerPromoRenderer', 'mealbarPromoRenderer', 'statementBannerRenderer',
    'brandVideoSingletonRenderer', 'actionCompanionAdRenderer', 'inFeedAdLayoutRenderer',
    'feedAdMetadataViewModel', 'searchPyvRenderer', 'playerLegacyDesktopWatchAdsRenderer'
  ];

  function isAdItem(v) {
    if (!v || typeof v !== 'object') return false;
    for (let i = 0; i < AD_ITEM_KEYS.length; i++) {
      if (Object.prototype.hasOwnProperty.call(v, AD_ITEM_KEYS[i])) return true;
    }
    const content = v.richItemRenderer && v.richItemRenderer.content;
    if (content && typeof content === 'object') {
      for (let j = 0; j < AD_ITEM_KEYS.length; j++) {
        if (Object.prototype.hasOwnProperty.call(content, AD_ITEM_KEYS[j])) return true;
      }
    }
    return false;
  }

  function pruneYt(node, depth, seen) {
    if (!node || typeof node !== 'object' || depth > 24) return node;
    if (!seen) seen = new WeakSet();
    if (seen.has(node)) return node;
    seen.add(node);
    if (Array.isArray(node)) {
      let write = 0;
      for (let i = 0; i < node.length; i++) {
        const item = node[i];
        if (!isAdItem(item)) {
          pruneYt(item, depth + 1, seen);
          node[write++] = item;
        }
      }
      node.length = write;
      return node;
    }
    const keys = Object.keys(node);
    for (let i = 0; i < keys.length; i++) {
      const k = keys[i];
      if (AD_DROP_KEYS[k]) {
        if (Array.isArray(node[k])) node[k] = [];
        else delete node[k];
      } else {
        const child = node[k];
        if (child && typeof child === 'object') pruneYt(child, depth + 1, seen);
      }
    }
    return node;
  }

  window.__slPruneYt = pruneYt;

  const isYtHost = /(^|\.)(youtube|youtube-nocookie)\.com$/i.test(location.hostname);
  const isTwitchHost = /(^|\.)twitch\.tv$/i.test(location.hostname);

  if (isYtHost) {
    // Hook ytInitialPlayerResponse and ytInitialData before inline YouTube boot scripts set them.
    ['ytInitialPlayerResponse', 'ytInitialData'].forEach(prop => {
      try {
        let store = window[prop];
        if (store && typeof store === 'object' && window.__slCfg.shieldOn) pruneYt(store, 0);
        Object.defineProperty(window, prop, {
          configurable: true,
          enumerable: true,
          get() { return store; },
          set(v) {
            if (v && typeof v === 'object' && window.__slCfg && window.__slCfg.shieldOn) {
              try { pruneYt(v, 0); } catch(_) {}
            }
            store = v;
          }
        });
      } catch(_) {}
    });

    if (typeof window.fetch === 'function' && !window.__slFetchHooked) {
      window.__slFetchHooked = true;
      const origFetch = window.fetch.bind(window);
      window.fetch = async function(input, init) {
        const resp = await origFetch(input, init);
        try {
          if (!(window.__slCfg && window.__slCfg.shieldOn)) return resp;
          const url = typeof input === 'string' ? input : (input && input.url) || '';
          if (!url || url.indexOf('/youtubei/v1/') === -1) return resp;
          if (!/(player|next|browse|search|reel_watch_sequence)/i.test(url)) return resp;
          const cloned = resp.clone();
          const txt = await cloned.text();
          if (!txt || (txt.indexOf('adPlacements') === -1 && txt.indexOf('playerAds') === -1 && txt.indexOf('adSlots') === -1 && txt.indexOf('adSlotRenderer') === -1 && txt.indexOf('bkaEnforcement') === -1))
            return resp;
          const parsed = JSON.parse(txt);
          pruneYt(parsed, 0);
          return new Response(JSON.stringify(parsed), { status: resp.status, statusText: resp.statusText, headers: resp.headers });
        } catch(_) {
          return resp;
        }
      };
    }

    if (!JSON.__slParseHooked) {
      JSON.__slParseHooked = true;
      const origParse = JSON.parse;
      JSON.parse = function(text, reviver) {
        const parsed = origParse.call(this, text, reviver);
        try {
          if (window.__slCfg && window.__slCfg.shieldOn && typeof text === 'string' && text.length > 80 && parsed && typeof parsed === 'object') {
            if (text.indexOf('""adPlacements""') !== -1 || text.indexOf('""playerAds""') !== -1 || text.indexOf('""adSlots""') !== -1 || text.indexOf('""adSlotRenderer""') !== -1) {
              pruneYt(parsed, 0);
            }
          }
        } catch(_) {}
        return parsed;
      };
    }

    function applyYtStyles() {
      const shield = !!(window.__slCfg && window.__slCfg.shieldOn);
      injectCss(
        'streamlite-eco-yt',
        '#cinematics,#cinematics-container,ytd-watch-flexy #cinematics,ytd-video-preview,#video-preview-container,ytd-moving-thumbnail-renderer{display:none!important}',
        true
      );
      injectCss(
        'streamlite-shield-yt',
        'ytd-display-ad-renderer,ytd-promoted-sparkles-web-renderer,ytd-promoted-sparkles-text-search-renderer,ytd-promoted-video-renderer,ytd-compact-promoted-video-renderer,ytd-compact-promoted-item-renderer,ytd-ad-slot-renderer,ytd-in-feed-ad-layout-renderer,ytd-banner-promo-renderer,ytd-mealbar-promo-renderer,yt-mealbar-promo-renderer,ytd-statement-banner-renderer,.ytd-statement-banner-renderer,#masthead-ad,.ytp-ad-module,.ytp-ad-overlay-container,.ytp-ad-progress-list,#player-ads,ytd-merch-shelf-renderer,ytd-engagement-panel-section-list-renderer[target-id=""engagement-panel-ads""],ytd-reel-video-renderer:has(ytd-ad-slot-renderer),ytd-rich-item-renderer:has(ytd-ad-slot-renderer),ytd-popup-container tp-yt-paper-dialog:has(ytd-enforcement-message-view-model),tp-yt-iron-overlay-backdrop:has(~ tp-yt-paper-dialog ytd-enforcement-message-view-model){display:none!important}',
        shield
      );
      applyAudioOnlyStyle();
      try { localStorage.setItem('yt.autonav::autonav_disabled', 'true'); } catch(_) {}
    }

    function handleYtAdState() {
      if (!(window.__slCfg && window.__slCfg.shieldOn)) {
        if (window.__slInAd) {
          window.__slInAd = false;
          const vOff = document.querySelector('video');
          if (vOff) { try { vOff.playbackRate = 1; vOff.muted = !!window.__slWasMuted; } catch(_) {} }
        }
        return;
      }
      const p = document.getElementById('movie_player') || document.getElementById('shorts-player') || document.querySelector('.html5-video-player');
      const v = (p && p.querySelector('video')) || document.querySelector('video');
      if (p && v) {
        const isAd = p.classList.contains('ad-showing') || p.classList.contains('ad-interrupting') || !!p.querySelector('.ytp-ad-player-overlay-layout,.ytp-ad-player-overlay,.ytp-ad-simple-ad-badge');
        if (isAd) {
          if (!window.__slInAd) {
            window.__slInAd = true;
            window.__slWasMuted = v.muted;
          }
          v.muted = true;
          const skips = document.querySelectorAll('.ytp-skip-ad-button,.ytp-ad-skip-button,.ytp-ad-skip-button-modern,.ytp-skip-ad-button__text,button[id^=""skip-button""]');
          for (let i = 0; i < skips.length; i++) {
            try { skips[i].click(); } catch(_) {}
          }
          if (isFinite(v.duration) && v.duration > 0.2 && v.currentTime < v.duration - 0.12) {
            try {
              v.playbackRate = 16;
              v.currentTime = Math.max(0, v.duration - 0.08);
            } catch(_) {}
          }
        } else if (window.__slInAd) {
          window.__slInAd = false;
          try {
            v.playbackRate = 1;
            v.muted = !!window.__slWasMuted;
          } catch(_) {}
        }
      }
      const enf = document.querySelector('ytd-enforcement-message-view-model');
      if (enf) {
        try {
          const dlg = enf.closest('tp-yt-paper-dialog');
          if (dlg) dlg.remove();
          document.querySelectorAll('tp-yt-iron-overlay-backdrop').forEach(b => b.remove());
          if (v && v.paused && p && p.playVideo) p.playVideo();
        } catch(_) {}
      }
    }

    let watchedPlayer = null;
    let playerObs = null;
    function attachPlayerObserver() {
      applyYtStyles();
      const p = document.getElementById('movie_player') || document.getElementById('shorts-player') || document.querySelector('.html5-video-player');
      if (p && p !== watchedPlayer) {
        watchedPlayer = p;
        if (playerObs) playerObs.disconnect();
        playerObs = new MutationObserver(() => handleYtAdState());
        playerObs.observe(p, { attributes: true, attributeFilter: ['class'] });
        handleYtAdState();
      }
    }

    applyYtStyles();
    if (document.readyState === 'loading') {
      document.addEventListener('DOMContentLoaded', attachPlayerObserver, { once: true });
    }
    window.addEventListener('yt-navigate-finish', attachPlayerObserver);

    const targetMap = {
      Max: ['highres', 'hd2160', 'hd1440', 'hd1080'],
      Q1440: ['hd1440', 'hd1080'],
      Q1080: ['hd1080'],
      Tiny: ['tiny', 'small']
    };
    let lastVidId = '', lastCap = '';
    setInterval(() => {
      try {
        attachPlayerObserver();
        handleYtAdState();
        const p = document.getElementById('movie_player');
        const v = (p && p.querySelector('video')) || document.querySelector('video');
        if (!p || !v || p.classList.contains('ad-showing') || p.classList.contains('ad-interrupting')) return;
        const cap = window.__slCfg.audioOnly ? 'Tiny' : window.__slCfg.qualityTarget;
        if (cap === 'Auto' || !targetMap[cap] || v.readyState < 2) return;
        const vidId = (new URLSearchParams(location.search).get('v')) || location.pathname;
        if (vidId === lastVidId && cap === lastCap) return;
        if (p.getAvailableQualityLevels) {
          const avail = p.getAvailableQualityLevels();
          if (avail && avail.length) {
            const pick = targetMap[cap].find(q => avail.indexOf(q) >= 0);
            if (pick) {
              if (p.setPlaybackQuality) p.setPlaybackQuality(pick);
              lastVidId = vidId; lastCap = cap;
            }
          }
        }
      } catch(_) {}
    }, 1200);

    window.__slSetShieldYt = applyYtStyles;

    // Privacy-preserving SponsorBlock segment skip (4-hex SHA-256 video ID prefix lookup)
    const sbCache = new Map();
    let sbActiveVid = '';
    async function loadSponsorSegments(vid) {
      if (!vid || sbCache.has(vid)) return;
      sbCache.set(vid, []);
      try {
        const enc = new TextEncoder().encode(vid);
        const dig = await crypto.subtle.digest('SHA-256', enc);
        const hex = Array.from(new Uint8Array(dig)).map(b => b.toString(16).padStart(2, '0')).join('');
        const r = await fetch('https://sponsor.ajay.app/api/skipSegments/' + hex.slice(0, 4) + '?categories=' + encodeURIComponent(JSON.stringify(['sponsor', 'selfpromo', 'interaction'])));
        if (!r.ok) return;
        const arr = await r.json();
        if (!Array.isArray(arr)) return;
        const hit = arr.find(x => x && x.videoID === vid && Array.isArray(x.segments));
        if (hit) sbCache.set(vid, hit.segments.map(s => s.segment).filter(seg => Array.isArray(seg) && seg.length === 2));
      } catch(_) {}
    }

    function showSponsorToast(label) {
      try {
        const host = document.getElementById('movie_player') || document.body;
        if (!host) return;
        let t = document.getElementById('sl-sb-toast');
        if (!t) {
          t = document.createElement('div');
          t.id = 'sl-sb-toast';
          t.style.cssText = 'position:absolute;left:14px;bottom:56px;z-index:9999;padding:5px 10px;border-radius:6px;background:rgba(9,12,17,.88);border:1px solid rgba(52,211,153,.55);color:#34d399;font:600 11px Consolas,monospace;pointer-events:none;transition:opacity .25s ease';
          host.appendChild(t);
        }
        t.textContent = 'StreamLite · ' + label;
        t.style.opacity = '1';
        clearTimeout(t.__tmr);
        t.__tmr = setTimeout(() => { t.style.opacity = '0'; }, 2200);
      } catch(_) {}
    }

    function checkSponsorSkip() {
      if (!(window.__slCfg && window.__slCfg.sponsorBlock)) return;
      const vid = new URLSearchParams(location.search).get('v') || '';
      if (!vid) return;
      if (vid !== sbActiveVid) { sbActiveVid = vid; loadSponsorSegments(vid); }
      const segs = sbCache.get(vid);
      if (!segs || !segs.length) return;
      const p = document.getElementById('movie_player');
      if (p && (p.classList.contains('ad-showing') || p.classList.contains('ad-interrupting'))) return;
      const v = (p && p.querySelector('video')) || document.querySelector('video');
      if (!v || v.paused || !isFinite(v.currentTime)) return;
      const ct = v.currentTime;
      for (let i = 0; i < segs.length; i++) {
        const a = segs[i][0], b = segs[i][1];
        if (ct >= a && ct < b - 0.35 && (b - a) >= 1.5) {
          v.currentTime = b;
          showSponsorToast('Skipped sponsor');
          break;
        }
      }
    }
    setInterval(checkSponsorSkip, 450);
  } else if (isTwitchHost) {
    function applyTwitchShield() {
      const shield = !!(window.__slCfg && window.__slCfg.shieldOn);
      injectCss('streamlite-shield-tw', '[data-a-target=""video-ad-label""],[data-test-selector=""ad-banner-default-text""],.stream-display-ad{display:none!important}', shield);
      if (!shield) {
        if (window.__slTwAd) {
          window.__slTwAd = false;
          const v = document.querySelector('video');
          if (v) try { v.muted = !!window.__slTwWasMuted; } catch(_) {}
        }
        return;
      }
      const adEl = document.querySelector('[data-a-target=""video-ad-label""],[data-a-target=""video-ad-countdown""]');
      const v = document.querySelector('video');
      if (adEl && v) {
        if (!window.__slTwAd) {
          window.__slTwAd = true;
          window.__slTwWasMuted = v.muted;
        }
        v.muted = true;
      } else if (window.__slTwAd && v) {
        window.__slTwAd = false;
        try { v.muted = !!window.__slTwWasMuted; } catch(_) {}
      }
    }
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', applyTwitchShield, { once: true });
    setInterval(() => { try { applyTwitchShield(); } catch(_) {} }, 600);
    window.__slSetShieldTw = applyTwitchShield;
  }

  window.__slSetShield = function(on) {
    window.__slCfg.shieldOn = !!on;
    if (window.__slSetShieldYt) window.__slSetShieldYt();
    if (window.__slSetShieldTw) window.__slSetShieldTw();
  };

  window.__slSetSponsorBlock = function(on) {
    window.__slCfg.sponsorBlock = !!on;
  };

  window.__slSetQualityTarget = function(cap, audioOnly) {
    window.__slCfg.qualityTarget = cap;
    window.__slCfg.audioOnly = !!audioOnly;
    applyAudioOnlyStyle();
    try {
      const p = document.getElementById('movie_player');
      const map = { Max:['highres','hd2160','hd1440','hd1080'], Q1440:['hd1440','hd1080'], Q1080:['hd1080'], Tiny:['tiny','small'] };
      const k = audioOnly ? 'Tiny' : cap;
      if (p && p.getAvailableQualityLevels && map[k]) {
        const pick = map[k].find(q => p.getAvailableQualityLevels().indexOf(q) >= 0);
        if (pick && p.setPlaybackQuality) p.setPlaybackQuality(pick);
      }
    } catch(_) {}
  };

  window.__slSampleNow = async function() {
    let w = 0, h = 0, tot = 0, drop = 0;
    const v = document.querySelector('video');
    if (v) { w = v.videoWidth || 0; h = v.videoHeight || 0; if (v.getVideoPlaybackQuality) { const q = v.getVideoPlaybackQuality(); tot = q.totalVideoFrames || 0; drop = q.droppedVideoFrames || 0; } }
    window.chrome.webview.postMessage(JSON.stringify({ type: 'stat', w: w, h: h, tot: tot, drop: drop, ks: window.__slDiag.activeKeySystem, rob: window.__slDiag.robustness, host: location.hostname }));
  };
})();";

        internal const string BuiltInHomeHtml = @"<!DOCTYPE html>
<html lang='en'><head><meta charset='utf-8'><title>StreamLite</title>
<style>
  :root{color-scheme:dark;--bg:#090c11;--card:#111620;--line:#222d40;--ink:#f2f6fb;--sub:#94a3b8}
  *{box-sizing:border-box;margin:0;padding:0}
  body{min-height:100vh;background:radial-gradient(ellipse 80% 55% at 50% 18%,rgba(56,189,248,.10),transparent 65%),radial-gradient(ellipse 55% 45% at 80% 78%,rgba(52,211,153,.07),transparent 60%),var(--bg);color:var(--ink);font-family:'Segoe UI',system-ui,sans-serif;display:flex;align-items:center;justify-content:center;padding:32px;overflow-x:hidden;overflow-y:auto}
  body::-webkit-scrollbar{width:8px}
  body::-webkit-scrollbar-track{background:transparent}
  body::-webkit-scrollbar-thumb{background:#222d40;border-radius:99px}
  body::-webkit-scrollbar-thumb:hover{background:#334155}
  .shell{width:100%;max-width:980px}
  .eyebrow{display:inline-flex;align-items:center;gap:8px;font:600 11px 'Segoe UI',sans-serif;letter-spacing:.14em;color:#34d399;text-transform:uppercase;padding:5px 12px;border:1px solid rgba(52,211,153,.28);border-radius:99px;background:rgba(52,211,153,.08);margin-bottom:18px}
  .dot{width:7px;height:7px;border-radius:50%;background:#34d399}
  h1{font-size:clamp(32px,4.5vw,52px);font-weight:700;letter-spacing:-.035em;line-height:1.05;margin-bottom:10px}
  .sub{font-size:15px;color:var(--sub);margin-bottom:34px;max-width:54ch;line-height:1.55}
  .grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(152px,1fr));gap:14px}
  .card{position:relative;display:flex;flex-direction:column;justify-content:space-between;height:170px;padding:18px;border-radius:14px;background:linear-gradient(160deg,rgba(255,255,255,.04),rgba(255,255,255,.01)),var(--card);border:1px solid var(--line);text-decoration:none;color:var(--ink);transition:transform .16s ease,border-color .16s ease,background .16s ease;overflow:hidden}
  .card::before{content:'';position:absolute;inset:0;background:radial-gradient(circle at 20% 0%,var(--glow),transparent 62%);opacity:.55;pointer-events:none}
  .card:hover{transform:translateY(-3px);border-color:var(--ac)}
  .icon{width:38px;height:38px;border-radius:10px;display:grid;place-items:center;font:700 16px 'Segoe UI',sans-serif;background:rgba(255,255,255,.06);border:1px solid rgba(255,255,255,.08);color:var(--ac);position:relative;z-index:1}
  .name{font:600 16px 'Segoe UI',sans-serif;letter-spacing:-.01em;position:relative;z-index:1}
  .eng{font:600 11px Consolas,monospace;color:var(--sub);position:relative;z-index:1;margin-top:4px}
  .del{position:absolute;top:10px;right:10px;width:22px;height:22px;border-radius:6px;border:1px solid rgba(255,255,255,.1);background:rgba(9,12,17,.75);color:#94a3b8;font:700 12px sans-serif;cursor:pointer;z-index:2;display:none}
  .card:hover .del{display:grid;place-items:center} .del:hover{color:#f87171;border-color:#f87171}
  .add-card{border-style:dashed;cursor:pointer;background:rgba(255,255,255,.015);text-align:left}
  .foot{margin-top:28px;display:flex;flex-wrap:wrap;gap:18px;font:600 12px Consolas,monospace;color:#64748b}
  .foot span b{color:#cbd5e1;font-weight:600}
</style></head>
<body><div class='shell'>
  <div class='eyebrow'><span class='dot'></span>Lightweight Dual-Engine Shell</div>
  <h1>Pick a screen. Skip browser bloat.</h1>
  <p class='sub'>One active engine at a time. YouTube &amp; Twitch use best-effort ad/ambient filtering with optional mpv handoff; supported DRM sites open in an isolated docked Edge window.</p>
  <div class='grid'>
    <a class='card' style='--ac:#ff524a;--glow:rgba(255,82,74,.22)' href='https://www.youtube.com'><div class='icon'>▶</div><div><div class='name'>YouTube</div><div class='eng'>WV2 + mpv · SponsorBlk</div></div></a>
    <a class='card' style='--ac:#e5202a;--glow:rgba(229,32,42,.24)' href='https://www.netflix.com'><div class='icon'>N</div><div><div class='name'>Netflix</div><div class='eng'>Docked Edge</div></div></a>
    <a class='card' style='--ac:#26baf5;--glow:rgba(38,186,245,.20)' href='https://www.primevideo.com'><div class='icon'>P</div><div><div class='name'>Prime Video</div><div class='eng'>Docked Edge</div></div></a>
    <a class='card' style='--ac:#7882ff;--glow:rgba(120,130,255,.22)' href='https://www.hotstar.com'><div class='icon'>★</div><div><div class='name'>Hotstar</div><div class='eng'>Docked Edge</div></div></a>
    <a class='card' style='--ac:#a970ff;--glow:rgba(169,112,255,.22)' href='https://www.twitch.tv'><div class='icon'>T</div><div><div class='name'>Twitch</div><div class='eng'>WV2 + mpv · AdBlk</div></div></a>__CUSTOM_CARDS__
    <button type='button' class='card add-card' style='--ac:#34d399;--glow:rgba(52,211,153,.14)' id='sl-add-btn'><div class='icon'>+</div><div><div class='name'>Add Stream</div><div class='eng'>Pin custom site</div></div></button>
  </div>
  <div class='foot'>
    <span><b>···</b> Controls &amp; 60 Hz toggle</span>
    <span><b>F10</b> Mini PiP (Esc exits)</span>
    <span><b>F11</b> Fullscreen</span>
    <span><b>F5</b> Reload</span>
    <span><b>Ctrl+L</b> Open URL</span>
    <span><b>Ctrl+M</b> Mute</span>
  </div>
</div>
<script>
  document.getElementById('sl-add-btn')?.addEventListener('click', () => {
    const name = prompt('Site name (e.g. Jellyfin, Crunchyroll, Kick):');
    if (!name || !name.trim()) return;
    let url = prompt('Site URL (e.g. https://app.plex.tv):');
    if (!url || !url.trim()) return;
    url = url.trim();
    if (!/^https?:\/\//i.test(url)) url = 'https://' + url;
    window.chrome?.webview?.postMessage(JSON.stringify({ type: 'addSite', name: name.trim(), url: url }));
  });
  document.querySelectorAll('.del[data-url]').forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.preventDefault(); e.stopPropagation();
      window.chrome?.webview?.postMessage(JSON.stringify({ type: 'removeSite', url: btn.getAttribute('data-url') }));
    });
  });
</script></body></html>";

        const string BuiltInLabHtml = @"<!DOCTYPE html>
<html lang='en'><head><meta charset='utf-8'><title>StreamLite · DRM Lab</title>
<style>
  :root{color-scheme:dark;--bg:#090c11;--card:#111620;--line:#222d40;--ink:#eef3fa;--sub:#94a3b8;--mint:#34d399;--cyan:#38bdf8;--amber:#fbbf24;--coral:#f87171}
  *{box-sizing:border-box} body{margin:0;padding:30px;background:var(--bg);color:var(--ink);font-family:'Segoe UI',system-ui,sans-serif}
  .wrap{max-width:1020px;margin:0 auto} h1{margin:0 0 6px;font-size:24px} .sub{margin:0 0 22px;color:var(--sub);font-size:13.5px}
  .grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(300px,1fr));gap:14px}
  .card{background:var(--card);border:1px solid var(--line);border-radius:12px;padding:16px}
  .card h2{margin:0 0 12px;font-size:11.5px;text-transform:uppercase;letter-spacing:.08em;color:var(--cyan)}
  table{width:100%;border-collapse:collapse;font-family:Consolas,monospace;font-size:12.5px}
  td{padding:5px 0;border-bottom:1px solid rgba(255,255,255,.05)} td:last-child{text-align:right;font-weight:600}
  .ok{color:var(--mint)}.warn{color:var(--amber)}.bad{color:var(--coral)} .mono{font:12px Consolas,monospace;color:var(--sub);word-break:break-word;margin-top:16px}
</style></head>
<body><div class='wrap'><h1>StreamLite EME &amp; Codec Capability Lab</h1><p class='sub'>Local browser interface check (PlayReady/Widevine/HDCP, codecs, HDR &amp; client hints). Capability presence does not guarantee provider DRM selection or stream resolution.</p>
<div class='grid'>
<div class='card'><h2>PlayReady SL3000</h2><table id='t-pr'></table></div>
<div class='card'><h2>HDCP &amp; Widevine</h2><table id='t-hd'></table></div>
<div class='card'><h2>MediaCapabilities</h2><table id='t-mc'></table></div>
<div class='card'><h2>Display &amp; Hints</h2><table id='t-di'></table></div>
</div><p class='mono' id='ua'></p></div>
<script>(async()=>{
  const row=(t,k,v,c)=>{const tr=document.createElement('tr');tr.innerHTML='<td>'+k+'</td><td class='+c+'>'+v+'</td>';t.appendChild(tr);};
  const tPr=document.getElementById('t-pr');
  let pr=null;
  for(const [l,ct] of [['H.264','video/mp4; codecs=""avc1.4D4028""'],['HEVC 8-bit','video/mp4; codecs=""hvc1.1.6.L120.90""'],['HEVC 10-bit hvc1','video/mp4; codecs=""hvc1.2.4.L150.B0""'],['HEVC 10-bit hev1','video/mp4; codecs=""hev1.2.4.L150.B0""'],['AV1 8-bit','video/mp4; codecs=""av01.0.08M.08""'],['VP9','video/mp4; codecs=""vp09.00.41.08""']]){
    try{const a=await navigator.requestMediaKeySystemAccess('com.microsoft.playready.recommendation.3000',[{initDataTypes:['cenc'],videoCapabilities:[{contentType:ct,robustness:'3000'}]}]);row(tPr,l,'OK (3000)','ok');if(!pr)pr=a;}catch(e){row(tPr,l,e.name,'warn');}
  }
  const tHd=document.getElementById('t-hd');
  if(pr){const mk=await pr.createMediaKeys();for(const v of ['1.0','1.4','2.0','2.2','2.3']){try{const s=await mk.getStatusForPolicy({minHdcpVersion:v});row(tHd,'HDCP '+v,s,s==='usable'?'ok':'warn');}catch(e){row(tHd,'HDCP '+v,e.name,'bad');}}}
  for(const [l,r] of [['WV HW_SECURE_ALL','HW_SECURE_ALL'],['WV SW_SECURE_DECODE','SW_SECURE_DECODE']]){try{await navigator.requestMediaKeySystemAccess('com.widevine.alpha',[{initDataTypes:['cenc'],videoCapabilities:[{contentType:'video/mp4; codecs=""avc1.4D4028""',robustness:r}]}]);row(tHd,l,'OK','ok');}catch(e){row(tHd,l,e.name,'warn');}}
  const tMc=document.getElementById('t-mc');
  for(const [l,ct,w,h,f,k] of [['1080p60 H.264','video/mp4; codecs=""avc1.64002A""',1920,1080,60,null],['1080p60 HEVC','video/mp4; codecs=""hvc1.1.6.L123.90""',1920,1080,60,null],['1080p60 AV1','video/mp4; codecs=""av01.0.09M.08""',1920,1080,60,null],['4K60 HEVC10','video/mp4; codecs=""hvc1.2.4.L153.B0""',3840,2160,60,null],['4K60 AV1-10','video/mp4; codecs=""av01.0.13M.10""',3840,2160,60,null],['4K24 SL3K HEVC10','video/mp4; codecs=""hvc1.2.4.L150.B0""',3840,2160,24,{keySystem:'com.microsoft.playready.recommendation.3000',initDataType:'cenc',video:{robustness:'3000'}}]]){
    try{const q={type:'media-source',video:{contentType:ct,width:w,height:h,bitrate:16000000,framerate:f}};if(k)q.keySystemConfiguration=k;const r=await navigator.mediaCapabilities.decodingInfo(q);row(tMc,l,r.supported?((r.powerEfficient?'HW':'SW')+(r.smooth?' · smooth':'')):'NO',r.supported&&r.powerEfficient?'ok':'warn');}catch(e){row(tMc,l,e.name,'bad');}
  }
  const tDi=document.getElementById('t-di');const d=window.devicePixelRatio||1;
  row(tDi,'Screen / DPR',Math.round(screen.width*d)+'x'+Math.round(screen.height*d)+' @ '+d+'x','ok');
  row(tDi,'HDR / P3',(matchMedia('(dynamic-range: high)').matches?'HDR':'SDR')+' / '+(matchMedia('(color-gamut: p3)').matches?'P3':'sRGB'),'warn');
  row(tDi,'Brands',navigator.userAgentData?navigator.userAgentData.brands.map(b=>b.brand+'/'+b.version).join(', '):'N/A','ok');
  document.getElementById('ua').textContent='UA: '+navigator.userAgent;
})();</script></body></html>";

        readonly AppSettings _settings;
        readonly JavaScriptSerializer _json = new JavaScriptSerializer();
        readonly CinemaBar _bar = new CinemaBar();
        readonly ControlMenuForm _menu = new ControlMenuForm();
        readonly System.Windows.Forms.Timer _pwrTimer = new System.Windows.Forms.Timer();
        readonly System.Windows.Forms.Timer _dockFindTimer = new System.Windows.Forms.Timer();
        readonly Dictionary<string, PerformanceCounter> _gpuDecCounters = new Dictionary<string, PerformanceCounter>(StringComparer.OrdinalIgnoreCase);

        WebView2 _wv;
        bool _wvInitialized = false, _fullScreen = false, _miniPip = false, _prePipTopMost = false, _ecoApplied = false, _onAc = true, _changedRefresh = false, _mpvInstalling = false;
        int _savedHz = 0, _lastVcnMhz = -1, _dockFindTicks = 0;
        double _lastBattW = 0, _lastDecPct = 0;
        string _lastRtx = "--", _lastVideoStat = "No active video", _lastKs = "Pure Mode", _runtimeVer = "WebView2";
        string _lastBarPowerTxt = "", _lastBarTt = "";
        Color _lastBarPowerCol = Color.Empty;

        FormWindowState _prevState, _prePipState;
        Rectangle _prevBounds, _prePipBounds, _normalModeBounds;
        string _startUrl, _rtxInst, _currentUrl, _dockUrl = "";
        readonly string _verifyPath, _verifyDockPath, _dockShotPath;
        readonly bool _isTestRun;
        PerformanceCounterCategory _gpuEngCat;
        IntPtr _hIconLarge, _hIconSmall, _dockEdgeHwnd = IntPtr.Zero, _winEventHookLoc = IntPtr.Zero, _winEventHookFg = IntPtr.Zero;
        Icon _appIcon;
        bool _isDockedMode = false, _dockReturning = false, _lastEdgeMinimized = false, _exiting = false, _dgpuProbed = false;
        uint _dockEdgeRootPid = 0;
        Native.WinEventDelegate _winEventCb;

        public StreamLiteForm(AppSettings settings, string startUrl, bool headless, string verifyPath = null, string verifyDockPath = null, string dockShotPath = null)
        {
            string safeStartUrl;
            if (!StreamLiteSecurity.TryNormalizeNavigationTarget(startUrl, out safeStartUrl) || !StreamLiteSecurity.IsAllowedWebViewTopLevelUri(safeStartUrl))
                safeStartUrl = HomeUrl;
            _settings = settings; _startUrl = safeStartUrl; _currentUrl = safeStartUrl;
            _verifyPath = verifyPath; _verifyDockPath = verifyDockPath; _dockShotPath = dockShotPath;
            _isTestRun = headless || !string.IsNullOrEmpty(verifyPath) || !string.IsNullOrEmpty(verifyDockPath);

            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;
            Text = "StreamLite";
            BackColor = Theme.Bg; ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 9f);
            MinimumSize = new Size(820, BarHeight);
            Padding = new Padding(1, 0, 1, 1);

            Size = (settings.WinW >= 920 && settings.WinH >= 520) ? new Size(settings.WinW, settings.WinH) : new Size(1380, 820);
            _normalModeBounds = new Rectangle(120, 80, Size.Width, Size.Height);
            if (settings.WinX >= 0 && settings.WinY >= 0 && IsOnScreen(settings.WinX, settings.WinY))
            { StartPosition = FormStartPosition.Manual; Location = new Point(settings.WinX, settings.WinY); _normalModeBounds = new Rectangle(Location, Size); }
            else StartPosition = FormStartPosition.CenterScreen;
            if (settings.Maximized && string.IsNullOrEmpty(verifyDockPath)) WindowState = FormWindowState.Maximized;
            if (!string.IsNullOrEmpty(verifyPath) && string.IsNullOrEmpty(dockShotPath))
            {
                ShowInTaskbar = false;
                Opacity = 0;
                WindowState = FormWindowState.Normal;
                StartPosition = FormStartPosition.Manual;
                Location = new Point(-3200, -3200);
            }

            KeyPreview = true;
            ApplyAppIcons();
            Controls.Add(_bar);
            WireBarAndMenu();

            KeyDown += HandleShortcuts;
            Resize += (s, e) =>
            {
                _bar.IsMaximized = (WindowState == FormWindowState.Maximized);
                _bar.Invalidate();
                if (!_isDockedMode)
                {
                    SyncPowerPolicy();
                    if (_miniPip && WindowState != FormWindowState.Minimized && IsHandleCreated && !Native.IsTopMost(Handle))
                        Native.SetTopMost(Handle, true);
                }
            };
            _dockFindTimer.Interval = 150;
            _dockFindTimer.Tick += DockFindTick;

            if (!headless)
            {
                Load += async (s, e) =>
                {
                    Native.ApplyModernWindowChrome(Handle, true, Theme.Border);
                    UpdatePowerSnapshot(false);
                    ApplyAutoRefreshPolicy();
                    _bar.ActiveService = DetectServiceName(_startUrl);
                    SyncMpvPillVisibility();

                    if (!string.IsNullOrEmpty(_verifyDockPath)) await EnterDockedModeAsync("https://www.youtube.com/robots.txt");
                    else if (_settings.AutoDockDrm && IsDrmDockUrl(_startUrl) && string.IsNullOrEmpty(_verifyPath)) await EnterDockedModeAsync(_startUrl);
                    else await EnsureWebViewLoadedAsync(_startUrl);

                    _pwrTimer.Interval = _onAc ? 8000 : 5000;
                    _pwrTimer.Tick += async (ts, te) =>
                    {
                        bool hidden = (!Visible || (!_isDockedMode && WindowState == FormWindowState.Minimized) || (_isDockedMode && _lastEdgeMinimized) || _fullScreen);
                        if (hidden) return;
                        bool menuVis = _menu.Visible;
                        UpdatePowerSnapshot(menuVis);
                        int nextMs = _onAc ? 8000 : 5000;
                        if (_pwrTimer.Interval != nextMs) _pwrTimer.Interval = nextMs;
                        ApplyAutoRefreshPolicy();
                        if (menuVis && !_isDockedMode && _wv != null && _wv.CoreWebView2 != null)
                        {
                            try { await _wv.CoreWebView2.ExecuteScriptAsync("if(window.__slSampleNow) window.__slSampleNow();"); } catch { }
                        }
                        if (menuVis) RefreshMenuText(false);
                    };
                    _pwrTimer.Start();
                };
                FormClosing += (s, e) =>
                {
                    _exiting = true; _pwrTimer.Stop(); _dockFindTimer.Stop();
                    UnhookEdgeEvents(); CloseDockedEdge(); RestoreRefreshIfChanged();
                    if (!_isTestRun) PersistWindowAndSettings();
                    ClearGpuCounters();
                    DisposeWebView();
                    try { _menu.Dispose(); } catch { }
                };
            }
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Native.ApplyModernWindowChrome(Handle, true, Theme.Border); }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_wv == null || !_wvInitialized)
            {
                var rc = new Rectangle(0, BarHeight, Width, Math.Max(1, Height - BarHeight));
                TextRenderer.DrawText(e.Graphics, "Starting StreamLite cinema engine...", Font, rc, Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            using (var p = new Pen(Theme.Border, 1f)) e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;
            if (m.Msg == WM_NCHITTEST && !_isDockedMode && !_fullScreen && WindowState == FormWindowState.Normal)
            {
                base.WndProc(ref m);
                Point pt = PointToClient(new Point(m.LParam.ToInt32()));
                int g = 6;
                if (pt.Y >= Height - g && pt.X >= Width - g) { m.Result = (IntPtr)17; return; }
                if (pt.Y >= Height - g && pt.X <= g) { m.Result = (IntPtr)16; return; }
                if (pt.Y >= Height - g) { m.Result = (IntPtr)15; return; }
                if (pt.X >= Width - g) { m.Result = (IntPtr)11; return; }
                if (pt.X <= g) { m.Result = (IntPtr)10; return; }
                return;
            }
            base.WndProc(ref m);
        }

        void TrimSelfWorkingSet() { try { Native.EmptyWorkingSet(Process.GetCurrentProcess().Handle); } catch { } }

        void ApplyAutoRefreshPolicy()
        {
            if (!_settings.Auto60HzOnBattery) { RestoreRefreshIfChanged(); return; }
            if (!_onAc) { int cur = Native.GetCurrentRefreshHz(); if (cur > 65) { if (!_changedRefresh) _savedHz = cur; if (Native.SetRefreshHz(60)) _changedRefresh = true; } }
            else RestoreRefreshIfChanged();
        }
        void RestoreRefreshIfChanged() { if (_changedRefresh && _savedHz > 0) { Native.SetRefreshHz(_savedHz); _changedRefresh = false; } }

        void WireBarAndMenu()
        {
            _bar.HomeClicked += async () => { _bar.ActiveService = "Home"; SyncMpvPillVisibility(); _bar.Invalidate(); await NavigateSmartAsync(HomeUrl); };
            _bar.RefreshClicked += async () => await RefreshCurrentPageAsync();
            _bar.ServiceClicked += async svc =>
            {
                string url = svc == "Netflix" ? "https://www.netflix.com" : svc == "Prime" ? "https://www.primevideo.com" : svc == "Hotstar" ? "https://www.hotstar.com" : svc == "Twitch" ? "https://www.twitch.tv" : "https://www.youtube.com";
                _bar.ActiveService = svc; SyncMpvPillVisibility(); _bar.Invalidate();
                await NavigateSmartAsync(url);
            };
            _bar.MpvClicked += () => LaunchCurrentInMpv();
            _bar.PowerClicked += () => OpenMenu();
            _bar.MenuClicked += () => { if (_menu.Visible) _menu.Hide(); else OpenMenu(); };
            _bar.MinimizeClicked += () => WindowState = FormWindowState.Minimized;
            _bar.MaximizeClicked += () => ToggleMaximize();
            _bar.DoubleClicked += () => { if (!_isDockedMode) ToggleMaximize(); };
            _bar.CloseClicked += () => Close();
            _bar.DragStarted += () => { Native.ReleaseCapture(); Native.SendMessageW(Handle, Native.WM_NCLBUTTONDOWN, (IntPtr)Native.HTCAPTION, IntPtr.Zero); };

            _menu.VisibleChanged += (s, e) => { _bar.MenuOpen = _menu.Visible; _bar.Invalidate(); };
            _menu.NavigateUrl += async u => await NavigateSmartAsync(u);
            _menu.NavBack += () => { if (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null && _wv.CoreWebView2.CanGoBack) _wv.CoreWebView2.GoBack(); };
            _menu.NavFwd += () => { if (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null && _wv.CoreWebView2.CanGoForward) _wv.CoreWebView2.GoForward(); };
            _menu.NavReload += () => { if (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null) _wv.CoreWebView2.Reload(); };
            _menu.ToggleMute += () => { ToggleMute(); RefreshMenuText(false); };
            _menu.TogglePin += () => { TopMost = !TopMost; if (IsHandleCreated) Native.SetTopMost(Handle, TopMost); if (_isDockedMode) SyncDockedBarToEdge(); RefreshMenuText(false); };
            _menu.TogglePip += () => ToggleMiniPip();
            _menu.ToggleFull += () => ToggleFullscreen();
            _menu.CyclePower += () => { _settings.Power = (PowerMode)(((int)_settings.Power + 1) % 3); _settings.Save(); SyncPowerPolicy(); RefreshMenuText(false); };
            _menu.CycleQuality += () => { _settings.Quality = (QualityMode)(((int)_settings.Quality + 1) % 5); _settings.Save(); PushQualityTargetToPage(); RefreshMenuText(false); };
            _menu.ToggleAudioOnly += () => { _settings.AudioOnly = !_settings.AudioOnly; _settings.Save(); PushQualityTargetToPage(); RefreshMenuText(false); };
            _menu.ToggleShield += () => { _settings.ShieldOn = !_settings.ShieldOn; _settings.Save(); PushShieldToPage(); RefreshMenuText(false); };
            _menu.ToggleSponsorBlock += () => { _settings.SponsorBlock = !_settings.SponsorBlock; _settings.Save(); PushSponsorBlockToPage(); RefreshMenuText(false); };
            _menu.ToggleAuto60Hz += () => { _settings.Auto60HzOnBattery = !_settings.Auto60HzOnBattery; _settings.Save(); ApplyAutoRefreshPolicy(); RefreshMenuText(false); };
            _menu.ToggleAutoDock += () => { _settings.AutoDockDrm = !_settings.AutoDockDrm; _settings.Save(); RefreshMenuText(false); };
            _menu.TogglePureDrm += () => { _settings.PureDrm = !_settings.PureDrm; _settings.Save(); RefreshMenuText(false); };
            _menu.ToggleGpuPref += () => { _settings.PinIgpu = !_settings.PinIgpu; _settings.Save(); Program.ApplyGpuPreference(_settings.PinIgpu); RefreshMenuText(false); };
            _menu.LaunchMpv += () => LaunchCurrentInMpv();
            _menu.OpenLab += async () => await NavigateSmartAsync(LabUrl);
            _menu.OpenGpu += async () => { if (_isDockedMode) LaunchEdgeStandalone("edge://gpu"); else await NavigateSmartAsync("edge://gpu"); };
            _menu.OpenMediaInternals += async () => { if (_isDockedMode) LaunchEdgeStandalone("edge://media-internals"); else await NavigateSmartAsync("edge://media-internals"); };
            _menu.CheckUpdates += () => CheckForUpdatesAsync();
        }

        bool _hasMpvInstalled = !string.IsNullOrEmpty(Program.FindMpvExe());

        void SyncMpvPillVisibility()
        {
            _bar.ShowMpvPill = _hasMpvInstalled && !_isDockedMode && (_bar.ActiveService == "YouTube" || _bar.ActiveService == "Twitch");
        }

        string WriteMpvEcoConfig()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"StreamLite\mpv");
            Directory.CreateDirectory(dir);
            string cfg =
                "hwdec=d3d11va\r\n" +
                "vo=gpu\r\n" +
                "gpu-api=d3d11\r\n" +
                "gpu-context=d3d11\r\n" +
                "d3d11-flip=yes\r\n" +
                "ao=wasapi\r\n" +
                "volume=100\r\n" +
                "mute=no\r\n" +
                "force-window=immediate\r\n" +
                "cache=yes\r\n" +
                "demuxer-max-bytes=20MiB\r\n" +
                "demuxer-readahead-secs=5\r\n" +
                "cache-pause=yes\r\n" +
                "cache-pause-initial=yes\r\n" +
                "cache-pause-wait=0.8\r\n" +
                "profile=fast\r\n" +
                "fbo-format=rgba8\r\n" +
                "dither=no\r\n" +
                "scale=bilinear\r\n" +
                "cscale=bilinear\r\n" +
                "dscale=bilinear\r\n" +
                "interpolation=no\r\n" +
                "hdr-compute-peak=no\r\n" +
                "video-sync=audio\r\n" +
                "framedrop=vo\r\n" +
                "background-color=\"#090c11\"\r\n" +
                "title=${media-title} · StreamLite\r\n" +
                "osc=yes\r\n" +
                "keep-open=no\r\n";
            File.WriteAllText(Path.Combine(dir, "mpv.conf"), cfg, Encoding.UTF8);
            string inp =
                "SPACE cycle pause\r\n" +
                "k cycle pause\r\n" +
                "f cycle fullscreen\r\n" +
                "[ multiply speed 0.9091\r\n" +
                "] multiply speed 1.1\r\n" +
                "BS set speed 1.0\r\n" +
                "c cycle sub-visibility\r\n" +
                "m cycle mute\r\n" +
                "UP add volume 5\r\n" +
                "DOWN add volume -5\r\n" +
                "LEFT seek -5\r\n" +
                "RIGHT seek 5\r\n" +
                "j seek -10\r\n" +
                "l seek 10\r\n" +
                "WHEEL_UP add volume 2\r\n" +
                "WHEEL_DOWN add volume -2\r\n";
            File.WriteAllText(Path.Combine(dir, "input.conf"), inp, Encoding.UTF8);
            return dir;
        }

        static string StripPlaylistParams(string rawUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(rawUrl)) return rawUrl;
                var u = new Uri(rawUrl);
                if (u.Host.IndexOf("youtube.com", StringComparison.OrdinalIgnoreCase) < 0) return rawUrl;
                var m = Regex.Match(u.Query, @"(?:^|[?&])v=([A-Za-z0-9_-]{6,})");
                if (m.Success) return "https://www.youtube.com/watch?v=" + m.Groups[1].Value;
            }
            catch { }
            return rawUrl;
        }

        async Task RefreshCurrentPageAsync()
        {
            if (_isDockedMode && !string.IsNullOrEmpty(_dockUrl)) { await EnterDockedModeAsync(_dockUrl); return; }
            if (_wv != null && _wv.CoreWebView2 != null) _wv.CoreWebView2.Reload();
        }

        async void LaunchCurrentInMpv()
        {
            string mpv = Program.FindMpvExe();
            if (string.IsNullOrEmpty(mpv))
            {
                if (_mpvInstalling)
                {
                    MessageBox.Show("mpv + yt-dlp installation is already running in the background.", "StreamLite · Native mpv", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("mpv was not found.\n\nInstall hardware-accelerated mpv + yt-dlp automatically via Windows winget right now?", "StreamLite · 1-Click mpv Setup", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    await InstallMpvAddonAsync();
                }
                return;
            }
            string url = _isDockedMode ? _dockUrl : _currentUrl;
            if (string.IsNullOrEmpty(url) || url.Contains(LabHost)) return;
            url = StripPlaylistParams(url);

            if (_bar.MpvBusy) return;
            _bar.MpvBusy = true; _bar.Invalidate();

            try
            {
                double startSec = 0;
                string cfgDir = WriteMpvEcoConfig();
                string maxH = (_settings.Quality == QualityMode.Max || (_settings.Quality == QualityMode.Smart && _onAc)) ? "2160" : (_settings.Quality == QualityMode.Q1440 ? "1440" : "1080");
                string fmt = string.Format("bestvideo[vcodec^=av01][height<={0}]+bestaudio[acodec^=opus]/bestvideo[vcodec^=vp9][height<={0}]+bestaudio/bestvideo[height<={0}]+bestaudio/best[height<={0}]/best", maxH);
                string ytdl = Program.FindYtDlpExe();
                string node = Program.FindNodeExe();

                // Fast direct stream extraction skips mpv Lua hook boot delay & reuses on-disk player cache
                string[] resolved = null;
                bool canPreResolve =
                    url.IndexOf("youtube.com", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    url.IndexOf("youtu.be", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    url.IndexOf("twitch.tv", StringComparison.OrdinalIgnoreCase) >= 0;
                if (string.IsNullOrEmpty(url) || url.Contains(LabHost)) return;
                string safeLaunchUrl;
                if (!StreamLiteSecurity.TryNormalizeHttpUrl(url, out safeLaunchUrl)) return;
                url = StripPlaylistParams(safeLaunchUrl);
                if (!StreamLiteSecurity.TryNormalizeHttpUrl(url, out safeLaunchUrl)) return;
                url = safeLaunchUrl;

                if (!string.IsNullOrEmpty(ytdl) && canPreResolve)
                {
                    string ytCache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"StreamLite\ytdlp-cache");
                    Directory.CreateDirectory(ytCache);
                    resolved = await Task.Run(() => StreamLiteSecurity.ResolveStreamsWithProcess(ytCache, ytdl, node, fmt, url, (exePath, yArgs) =>
                        StreamLiteSecurity.RunStdoutProcessWithTimeout(exePath, yArgs, 14000)));
                }

                // Sample exact timestamp & pause WebView2 right as mpv spawns (zero frozen wait screen!)
                if (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null)
                {
                    try
                    {
                        string res = await _wv.CoreWebView2.ExecuteScriptAsync("(function(){var v=document.querySelector('video');if(!v)return 0;var t=v.currentTime||0;v.pause();return Math.floor(t);})()");
                        double parsed;
                        if (double.TryParse((res ?? "0").Trim('"'), out parsed) && parsed >= 2) startSec = parsed;
                    }
                    catch { }
                }

                string mpvArgs = StreamLiteSecurity.BuildMpvLaunchArgs(cfgDir, ytdl, node, fmt, startSec, Text, url, resolved);
                if (!string.IsNullOrEmpty(mpvArgs))
                    Process.Start(new ProcessStartInfo(mpv, mpvArgs) { UseShellExecute = false });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to launch mpv:\n" + ex.Message, "StreamLite · Native mpv", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _bar.MpvBusy = false; _bar.Invalidate();
            }
        }

        async Task InstallMpvAddonAsync()
        {
            if (_mpvInstalling) return;
            _mpvInstalling = true;
            _lastVideoStat = "Installing mpv + yt-dlp via winget...";
            if (_menu.Visible) RefreshMenuText(false);
            string err = null;
            await Task.Run(() =>
            {
                try
                {
                    foreach (string pkg in new[] { "shinchiro.mpv", "yt-dlp.yt-dlp" })
                    {
                        var psi = new ProcessStartInfo("winget", "install --id " + pkg + " -e --accept-source-agreements --accept-package-agreements")
                        {
                            UseShellExecute = false,
                            CreateNoWindow = true
                        };
                        using (var p = Process.Start(psi))
                        {
                            if (p == null) { err = "Failed to start winget for " + pkg + "."; continue; }
                            if (!p.WaitForExit(180000))
                            {
                                StreamLiteSecurity.KillProcessTree(p);
                                err = "winget timed out installing " + pkg + ".";
                            }
                            else if (p.ExitCode != 0 && err == null)
                            {
                                err = "winget exited with code " + p.ExitCode + " for " + pkg + ".";
                            }
                        }
                    }
                }
                catch (Exception ex) { err = ex.Message; }
            });
            _mpvInstalling = false;
            _hasMpvInstalled = !string.IsNullOrEmpty(Program.FindMpvExe());
            SyncMpvPillVisibility();
            _bar.Invalidate();
            _lastVideoStat = _hasMpvInstalled ? "mpv ready · click ▶ mpv on YouTube/Twitch" : "mpv install incomplete (check winget)";
            if (_menu.Visible) RefreshMenuText(false);
            if (_hasMpvInstalled)
                MessageBox.Show("mpv + yt-dlp installed successfully. The green '▶ mpv' pill is now active on YouTube & Twitch.", "StreamLite · Native mpv", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Automatic winget install could not locate mpv.exe" + (err != null ? (":\n" + err) : ".\nRun: winget install shinchiro.mpv yt-dlp.yt-dlp"), "StreamLite · Native mpv", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        void CheckForUpdatesAsync()
        {
            _lastVideoStat = "Checking github.com/raidodex/StreamLite...";
            if (_menu.Visible) RefreshMenuText(false);
            Task.Run(() =>
            {
                string tag = null;
                string url = "https://github.com/raidodex/StreamLite/releases/latest";
                string err = null;
                try
                {
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    var req = (HttpWebRequest)WebRequest.Create("https://api.github.com/repos/raidodex/StreamLite/releases/latest");
                    req.UserAgent = "StreamLite-Updater/1.2.5";
                    req.Accept = "application/vnd.github+json";
                    req.Timeout = 5000;
                    using (var resp = (HttpWebResponse)req.GetResponse())
                    using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    {
                        string json = sr.ReadToEnd();
                        StreamLiteSecurity.TryParseLatestReleaseJson(json, url, out tag, out url);
                    }
                }
                catch (Exception ex) { err = ex.Message; }

                bool newer = false;
                if (!string.IsNullOrEmpty(tag))
                {
                    try { newer = new Version(tag.TrimStart('v', 'V')) > new Version("1.2.5"); }
                    catch { newer = !tag.Equals("v1.2.5", StringComparison.OrdinalIgnoreCase); }
                }
                string msg = err != null
                    ? ("Update check failed: " + err)
                    : string.IsNullOrEmpty(tag)
                        ? "No releases found."
                        : (newer ? ("Update available: " + tag) : ("Up to date (v1.2.5, latest " + tag + ")"));

                if (!IsDisposed && IsHandleCreated)
                {
                    try
                    {
                        BeginInvoke(new Action(() =>
                        {
                            _lastVideoStat = msg;
                            if (_menu.Visible) RefreshMenuText(false);
                            if (newer && MessageBox.Show(msg + "\n\nOpen GitHub release page?", "StreamLite Update", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                            {
                                try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
                            }
                        }));
                    }
                    catch { }
                }
            });
        }

        bool _heavySampling = false;
        void OpenMenu()
        {
            UpdatePowerSnapshot(false);
            RefreshMenuText(false);
            var barScreen = PointToScreen(new Point(Width - _menu.Width - 10, BarHeight + 6));
            var wa = Screen.FromHandle(Handle).WorkingArea;
            _menu.Location = new Point(Math.Max(wa.Left + 4, Math.Min(barScreen.X, wa.Right - _menu.Width - 4)), Math.Max(wa.Top + 4, Math.Min(barScreen.Y, wa.Bottom - _menu.Height - 4)));
            _menu.Show(this); _menu.Activate(); _menu.ActiveControl = null;
            if (_menu.IsHandleCreated) Native.SetTopMost(_menu.Handle, true);
            QueueHeavyGpuSample();
        }

        void QueueHeavyGpuSample()
        {
            if (_heavySampling || _exiting) return;
            _heavySampling = true;
            uint rootPid = GetActiveEngineRootPid();
            Task.Run(() =>
            {
                try
                {
                    int vcn = Native.ReadAmdVcnClockMhz();
                    _lastVcnMhz = vcn;
                    if (rootPid != 0) SampleVideoDecodePctForPid(rootPid);
                }
                catch { }
                finally
                {
                    _heavySampling = false;
                    if (!IsDisposed && !_exiting && _menu.Visible)
                        try { BeginInvoke(new Action(() => { if (_menu.Visible) RefreshMenuText(false); })); } catch { }
                }
            });
        }

        void RefreshMenuText(bool keepOpen)
        {
            bool muted = (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null && _wv.CoreWebView2.IsMuted);
            int hz = Native.GetCurrentRefreshHz();
            bool hasMpv = !string.IsNullOrEmpty(Program.FindMpvExe());
            _hasMpvInstalled = hasMpv;
            string eng = _isDockedMode
                ? (_lastVcnMhz > 0 ? string.Format("Edge Dock · dGPU {0} · VCN {1}MHz · Dec {2:N0}%", _lastRtx, _lastVcnMhz, _lastDecPct)
                                   : string.Format("Edge Dock · dGPU {0} · Dec {1:N0}%", _lastRtx, _lastDecPct))
                : string.Format("WV2 {0} · dGPU {1} · Dec {2:N0}%", _runtimeVer.Split('.')[0], _lastRtx, _lastDecPct);
            string meta = string.Format("{0} · {1} Hz · Eco {2}\r\nDRM: {3} · {4}", _lastVideoStat, hz, _ecoApplied ? "ON" : "OFF", _lastKs, _miniPip ? "Mini PiP" : (_isDockedMode ? "1 engine (WV2 off)" : "1 engine (WV2)"));
            _menu.Sync(_settings, _currentUrl, _isDockedMode, muted, TopMost, _miniPip, hasMpv, _mpvInstalling, eng, meta, keepOpen);
        }

        void ToggleMaximize()
        {
            if (_isDockedMode) return;
            if (WindowState == FormWindowState.Maximized) WindowState = FormWindowState.Normal;
            else { _normalModeBounds = Bounds; MaximizedBounds = Screen.FromHandle(Handle).WorkingArea; WindowState = FormWindowState.Maximized; }
            Native.ApplyModernWindowChrome(Handle, WindowState != FormWindowState.Maximized, Theme.Border);
        }

        static string DetectServiceName(string url)
        {
            string u = (url ?? "").ToLowerInvariant();
            if (u.Contains("home.html")) return "Home";
            if (u.Contains("netflix.com")) return "Netflix";
            if (u.Contains("primevideo.com")) return "Prime";
            if (u.Contains("hotstar.com")) return "Hotstar";
            if (u.Contains("twitch.tv")) return "Twitch";
            if (u.Contains("youtube.com")) return "YouTube";
            return "Home";
        }

        string EffectiveQualityTarget()
        {
            if (_settings.AudioOnly) return "Tiny";
            if (_settings.Quality == QualityMode.Auto) return "Auto";
            if (_settings.Quality == QualityMode.Smart) return _onAc ? "Max" : "Q1080";
            return _settings.Quality.ToString();
        }

        void PushQualityTargetToPage()
        {
            if (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null)
                try { _wv.CoreWebView2.ExecuteScriptAsync("if(window.__slSetQualityTarget) window.__slSetQualityTarget('" + EffectiveQualityTarget() + "', " + (_settings.AudioOnly ? "true" : "false") + ");"); } catch { }
        }

        void PushShieldToPage()
        {
            if (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null)
                try { _wv.CoreWebView2.ExecuteScriptAsync("if(window.__slSetShield) window.__slSetShield(" + (_settings.ShieldOn ? "true" : "false") + ");"); } catch { }
        }

        void PushSponsorBlockToPage()
        {
            if (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null)
                try { _wv.CoreWebView2.ExecuteScriptAsync("if(window.__slSetSponsorBlock) window.__slSetSponsorBlock(" + (_settings.SponsorBlock ? "true" : "false") + ");"); } catch { }
        }

        void ToggleMiniPip()
        {
            if (_isDockedMode) return;
            if (_fullScreen) ToggleFullscreen();
            if (!_miniPip)
            {
                _prePipState = WindowState;
                _prePipTopMost = TopMost;
                _prePipBounds = (WindowState == FormWindowState.Normal) ? Bounds : RestoreBounds;
                WindowState = FormWindowState.Normal;
                MinimumSize = new Size(400, 260);
                TopMost = true;
                var wa = Screen.FromHandle(Handle).WorkingArea;
                int pw = 520, ph = 292 + BarHeight;
                Bounds = new Rectangle(wa.Right - pw - 16, wa.Bottom - ph - 16, pw, ph);
                _miniPip = true;
            }
            else
            {
                _miniPip = false;
                MinimumSize = new Size(820, BarHeight);
                TopMost = _prePipTopMost;
                Bounds = (_prePipBounds.Width >= 820 && _prePipBounds.Height >= 460) ? _prePipBounds : new Rectangle(120, 80, 1380, 820);
                if (_prePipState == FormWindowState.Maximized) WindowState = FormWindowState.Maximized;
            }
            Native.ApplyModernWindowChrome(Handle, WindowState != FormWindowState.Maximized, Theme.Border);
            if (IsHandleCreated) Native.SetTopMost(Handle, _miniPip ? true : _prePipTopMost);
            _bar.Invalidate();
        }

        static bool IsOnScreen(int x, int y) { foreach (var scr in Screen.AllScreens) if (scr.WorkingArea.Contains(x + 60, y + 40)) return true; return false; }

        static bool IsDrmDockUrl(string url)
        {
            try { if (string.IsNullOrEmpty(url)) return false; string h = new Uri(url).Host.ToLowerInvariant(); foreach (string d in DrmDockHosts) if (h == d || h.EndsWith("." + d)) return true; } catch { }
            return false;
        }

        void PersistWindowAndSettings()
        {
            try
            {
                if (!_isDockedMode)
                {
                    _settings.Maximized = (WindowState == FormWindowState.Maximized);
                    var b = _fullScreen ? _prevBounds : (WindowState == FormWindowState.Normal ? Bounds : RestoreBounds);
                    if (b.Width >= 920 && b.Height >= 520) { _settings.WinX = b.X; _settings.WinY = b.Y; _settings.WinW = b.Width; _settings.WinH = b.Height; }
                }
                _settings.LastUrl = HomeUrl;
                _settings.Save();
            }
            catch { }
        }

        void HandleShortcuts(object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11 && !_isDockedMode) { ToggleFullscreen(); e.Handled = true; }
            else if ((e.KeyCode == Keys.F10 || (e.Control && e.Shift && e.KeyCode == Keys.P)) && !_isDockedMode) { ToggleMiniPip(); e.Handled = true; }
            else if (e.KeyCode == Keys.Escape && _fullScreen && !_isDockedMode) { ToggleFullscreen(); e.Handled = true; }
            else if (e.KeyCode == Keys.Escape && _miniPip && !_isDockedMode) { ToggleMiniPip(); e.Handled = true; }
            else if (e.KeyCode == Keys.F5 || (e.Control && e.KeyCode == Keys.R)) { BeginInvoke(new Action(async () => await RefreshCurrentPageAsync())); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.Home) { BeginInvoke(new Action(async () => await NavigateSmartAsync(HomeUrl))); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.L) { OpenMenu(); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.M && !_isDockedMode) { ToggleMute(); e.Handled = true; }
        }

        void ToggleMute() { if (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null) _wv.CoreWebView2.IsMuted = !_wv.CoreWebView2.IsMuted; }

        void ApplyAppIcons()
        {
            try
            {
                if (Native.ExtractIconExW(Application.ExecutablePath, 0, out _hIconLarge, out _hIconSmall, 1) > 0)
                {
                    if (_hIconLarge != IntPtr.Zero) { _appIcon = Icon.FromHandle(_hIconLarge); Icon = _appIcon; Native.SendMessageW(Handle, 0x0080, (IntPtr)1, _hIconLarge); }
                    if (_hIconSmall != IntPtr.Zero) Native.SendMessageW(Handle, 0x0080, (IntPtr)0, _hIconSmall);
                }
            }
            catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _appIcon != null) _appIcon.Dispose();
            if (_hIconLarge != IntPtr.Zero) { Native.DestroyIcon(_hIconLarge); _hIconLarge = IntPtr.Zero; }
            if (_hIconSmall != IntPtr.Zero) { Native.DestroyIcon(_hIconSmall); _hIconSmall = IntPtr.Zero; }
            base.Dispose(disposing);
        }

        async Task NavigateSmartAsync(string input)
        {
            string u;
            if (!StreamLiteSecurity.TryNormalizeNavigationTarget(input, out u)) return;
            _currentUrl = u; _bar.ActiveService = DetectServiceName(u); SyncMpvPillVisibility(); _bar.Invalidate();
            if (_settings.AutoDockDrm && IsDrmDockUrl(u)) { await EnterDockedModeAsync(u); return; }
            if (_isDockedMode) { await ExitDockedModeToWebViewAsync(u); return; }
            await EnsureWebViewLoadedAsync(u);
        }

        static string GetEdgeProfileDir()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"StreamLite\EdgeNetflixProfile");
            string defDir = Path.Combine(dir, "Default");
            Directory.CreateDirectory(defDir);
            string prefPath = Path.Combine(defDir, "Preferences");
            try
            {
                var ser = new JavaScriptSerializer();
                Dictionary<string, object> root = File.Exists(prefPath)
                    ? (ser.Deserialize<Dictionary<string, object>>(File.ReadAllText(prefPath, Encoding.UTF8)) ?? new Dictionary<string, object>())
                    : new Dictionary<string, object>();
                EnsureDict(root, "hardware_acceleration_mode")["enabled"] = true;
                EnsureDict(root, "background_mode")["enabled"] = false;
                EnsureDict(root, "hubs_sidebar")["enabled"] = false;
                EnsureDict(root, "browser")["show_hub_apps_tower"] = false;
                var af = EnsureDict(root, "autofill");
                af["edge_autofill_advanced_ml_enabled"] = false;
                af["profile_enabled"] = false;
                EnsureDict(EnsureDict(root, "performance_tuning"), "high_efficiency_mode")["state"] = 2;
                var dcs = EnsureDict(EnsureDict(root, "profile"), "default_content_setting_values");
                dcs["protected_media_identifier"] = 1;
                dcs["notifications"] = 2;
                File.WriteAllText(prefPath, ser.Serialize(root), Encoding.UTF8);
            }
            catch { }
            return dir;
        }

        static string BuildEdgeEcoArgs(string profDir, string url, int x, int y, int w, int h)
        {
            string safeUrl;
            if (!StreamLiteSecurity.TryNormalizeHttpUrl(url, out safeUrl) && !StreamLiteSecurity.IsAllowedInternalUrl(url))
                return null;
            if (safeUrl == null) safeUrl = url.Trim();
            return string.Format(
                "--user-data-dir=\"{0}\" --app=\"{1}\" {2}{3} --no-first-run --no-default-browser-check --disable-background-mode --disable-extensions --disable-sync --disable-background-networking --disable-domain-reliability --disable-client-side-phishing-detection --disable-speech-api --metrics-recording-only --no-pings --autoplay-policy=document-user-activation-required --enable-features=HardwareMediaKeyHandling,CalculateNativeWinOcclusion --disable-features=msEdgeSidebarV2,msHub,msCopilot,msEdgeShoppingAssist,msEdgeMiniMenu,OptimizationHints,AutofillServerCommunication,Translate,msEdgeWalletCheckout,msEdgeDiscover,msUndersideButton,msEdgeAutofillAdvancedML",
                StreamLiteSecurity.SafeQuotePath(profDir), safeUrl, w > 0 ? string.Format("--window-position={0},{1} --window-size={2},{3} ", x, y, w, h) : "", Native.GetIGpuBrowserFlags());
        }

        async Task EnterDockedModeAsync(string url)
        {
            string safeUrl;
            if (!StreamLiteSecurity.TryNormalizeHttpUrl(url, out safeUrl)) { await ExitDockedModeToWebViewAsync(HomeUrl); return; }
            url = safeUrl;
            string edge = Program.FindEdgeExe();
            if (string.IsNullOrEmpty(edge)) { await EnsureWebViewLoadedAsync(url); return; }
            if (_miniPip)
            {
                _miniPip = false;
                TopMost = _prePipTopMost;
                if (IsHandleCreated) Native.SetTopMost(Handle, _prePipTopMost);
                if (_prePipBounds.Width >= 920 && _prePipBounds.Height >= 520) _normalModeBounds = _prePipBounds;
            }
            if (!_isDockedMode)
            {
                if (WindowState == FormWindowState.Normal && Bounds.Width >= 920 && Bounds.Height >= 520) _normalModeBounds = Bounds;
                else if (RestoreBounds.Width >= 920 && RestoreBounds.Height >= 520) _normalModeBounds = RestoreBounds;
            }
            UnhookEdgeEvents(); CloseDockedEdge(); DisposeWebView(); ClearGpuCounters();

            _isDockedMode = true; _dockReturning = false; _dockUrl = url; _currentUrl = url;
            _bar.IsDockedMode = true; _bar.ShowMinMaxButtons = false; _bar.ShowMpvPill = false; _bar.Invalidate();

            var wa = Screen.FromRectangle(_normalModeBounds).WorkingArea;
            int targetW = Math.Max(960, Math.Min(_normalModeBounds.Width, wa.Width - 40));
            int targetH = Math.Max(520, Math.Min(_normalModeBounds.Height - BarHeight, wa.Height - BarHeight - 40));
            int targetX = wa.Left + (wa.Width - targetW) / 2;
            int targetY = wa.Top + (wa.Height - (targetH + BarHeight)) / 2;

            WindowState = FormWindowState.Normal;
            MinimumSize = new Size(760, BarHeight);
            Bounds = new Rectangle(targetX, targetY, targetW, BarHeight);
            Padding = new Padding(1, 1, 1, 0);

            string args = BuildEdgeEcoArgs(GetEdgeProfileDir(), url, targetX, targetY + BarHeight, targetW, targetH);
            bool failed = false;
            try
            {
                var proc = Process.Start(new ProcessStartInfo(edge, args) { UseShellExecute = false });
                if (proc != null) _dockEdgeRootPid = (uint)proc.Id;
                _dockEdgeHwnd = IntPtr.Zero; _dockFindTicks = 0; _lastEdgeMinimized = false; _dockFindTimer.Start();
            }
            catch (Exception ex) { failed = true; MessageBox.Show("Failed to launch Edge HW-DRM:\n" + ex.Message, "StreamLite", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            if (failed) await ExitDockedModeToWebViewAsync(HomeUrl);
            TrimSelfWorkingSet();
        }

        async Task ExitDockedModeToWebViewAsync(string url)
        {
            if (_dockReturning) return;
            _dockReturning = true; _dockFindTimer.Stop(); UnhookEdgeEvents(); CloseDockedEdge(); ClearGpuCounters();
            _isDockedMode = false; _bar.IsDockedMode = false; _bar.ShowMinMaxButtons = true; SyncMpvPillVisibility();
            Padding = new Padding(1, 0, 1, 1); Visible = true; MinimumSize = new Size(820, 520); Bounds = _normalModeBounds;
            Native.ApplyModernWindowChrome(Handle, true, Theme.Border);
            _dockReturning = false;
            await EnsureWebViewLoadedAsync(url);
            TrimSelfWorkingSet();
        }

        void CloseDockedEdge()
        {
            try
            {
                try { Native.SetWindowLongPtr(Handle, Native.GWL_HWNDPARENT, IntPtr.Zero); } catch { }
                if (_dockEdgeHwnd != IntPtr.Zero && Native.IsWindow(_dockEdgeHwnd))
                {
                    Native.PostMessageW(_dockEdgeHwnd, Native.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                    for (int i = 0; i < 6 && Native.IsWindow(_dockEdgeHwnd); i++) System.Threading.Thread.Sleep(35);
                }
                if (_dockEdgeRootPid != 0)
                {
                    var tree = GetProcessTreePids(_dockEdgeRootPid); tree.Add(_dockEdgeRootPid);
                    foreach (uint pid in tree) try { using (var p = Process.GetProcessById((int)pid)) if (string.Equals(p.ProcessName, "msedge", StringComparison.OrdinalIgnoreCase) && !p.HasExited) p.CloseMainWindow(); } catch { }
                    System.Threading.Thread.Sleep(140);
                    foreach (uint pid in tree) try { using (var p = Process.GetProcessById((int)pid)) if (string.Equals(p.ProcessName, "msedge", StringComparison.OrdinalIgnoreCase) && !p.HasExited) p.Kill(); } catch { }
                }
            }
            catch { }
            _dockEdgeHwnd = IntPtr.Zero; _dockEdgeRootPid = 0;
        }

        void DockFindTick(object sender, EventArgs e)
        {
            if (!_isDockedMode || _exiting) { _dockFindTimer.Stop(); return; }
            _dockFindTicks++;
            if (_dockEdgeHwnd == IntPtr.Zero || !Native.IsWindow(_dockEdgeHwnd))
            {
                var pids = _dockEdgeRootPid != 0 ? GetProcessTreePids(_dockEdgeRootPid) : new HashSet<uint>();
                if (_dockEdgeRootPid != 0) pids.Add(_dockEdgeRootPid);
                IntPtr found = IntPtr.Zero; uint foundPid = 0;
                Native.EnumWindows((h, lp) =>
                {
                    if (!Native.IsWindowVisible(h)) return true;
                    uint wp; Native.GetWindowThreadProcessId(h, out wp); if (!pids.Contains(wp)) return true;
                    var sb = new StringBuilder(64); Native.GetClassNameW(h, sb, sb.Capacity);
                    if (sb.ToString() != "Chrome_WidgetWin_1") return true;
                    var r = Native.GetVisibleBounds(h); if (r.Width >= 300 && r.Height >= 200) { found = h; foundPid = wp; return false; }
                    return true;
                }, IntPtr.Zero);
                if (found != IntPtr.Zero)
                {
                    _dockEdgeHwnd = found; _dockEdgeRootPid = foundPid; _dockFindTimer.Stop();
                    var wa = Screen.FromHandle(found).WorkingArea;
                    int ew = Math.Min(Math.Max(960, _normalModeBounds.Width), wa.Width - 40);
                    int eh = Math.Min(Math.Max(520, _normalModeBounds.Height - BarHeight), wa.Height - BarHeight - 40);
                    Native.SetWindowPos(found, Native.HWND_TOP, wa.Left + (wa.Width - ew) / 2, wa.Top + (wa.Height - (eh + BarHeight)) / 2 + BarHeight, ew, eh, Native.SWP_SHOWWINDOW);
                    Native.ApplyModernWindowChrome(found, true, Theme.Border);
                    Native.SetWindowLongPtr(Handle, Native.GWL_HWNDPARENT, found);
                    HookEdgeEvents(foundPid); SyncDockedBarToEdge(); Native.SetForegroundWindow(found); SyncPowerPolicy(); TrimSelfWorkingSet();
                    if (!string.IsNullOrEmpty(_verifyDockPath))
                        Task.Run(async () => { await Task.Delay(1200); if (!IsDisposed) BeginInvoke(new Action(() => VerifyDockAndExit())); });
                    return;
                }
                if (_dockFindTicks > 65) { _dockFindTimer.Stop(); if (!string.IsNullOrEmpty(_verifyDockPath)) { File.WriteAllText(_verifyDockPath, "DOCK_VERIFY_FAIL"); Close(); } }
            }
        }

        void VerifyDockAndExit()
        {
            try
            {
                var er = Native.GetVisibleBounds(_dockEdgeHwnd); var br = Native.GetVisibleBounds(Handle);
                double slMb = Process.GetCurrentProcess().WorkingSet64 / (1024.0 * 1024.0);
                File.WriteAllText(_verifyDockPath, string.Format("STREAMLITE v6 DOCK OK | EdgePid={0} | EdgeRect={1},{2},{3}x{4} | BarRect={5},{6},{7}x{8} | TopGap={9}px | WVDisposed={10} | SelfWS={11:N1}MB | Rtx={12} | Hz={13}",
                    _dockEdgeRootPid, er.Left, er.Top, er.Width, er.Height, br.Left, br.Top, br.Width, br.Height, er.Top - br.Bottom, (_wv == null), slMb, GetRtxDStateSafe(), Native.GetCurrentRefreshHz()), Encoding.UTF8);
                if (!string.IsNullOrEmpty(_dockShotPath))
                {
                    var scr = Screen.FromHandle(_dockEdgeHwnd).Bounds;
                    int x0 = Math.Max(scr.Left, Math.Min(er.Left, br.Left)), y0 = Math.Max(scr.Top, Math.Min(er.Top, br.Top));
                    int x1 = Math.Min(scr.Right, Math.Max(er.Right, br.Right)), y1 = Math.Min(scr.Bottom, Math.Max(er.Bottom, br.Bottom));
                    using (var bmp = new Bitmap(Math.Max(100, x1 - x0), Math.Max(100, y1 - y0)))
                    using (var g = Graphics.FromImage(bmp)) { g.CopyFromScreen(x0, y0, 0, 0, bmp.Size); bmp.Save(_dockShotPath, ImageFormat.Png); }
                }
            }
            catch (Exception ex) { try { File.WriteAllText(_verifyDockPath, "DOCK_ERR: " + ex.Message); } catch { } }
            Close();
        }

        void HookEdgeEvents(uint edgePid)
        {
            UnhookEdgeEvents();
            _winEventCb = new Native.WinEventDelegate(OnEdgeWinEvent);
            _winEventHookLoc = Native.SetWinEventHook(Native.EVENT_OBJECT_DESTROY, Native.EVENT_OBJECT_LOCATIONCHANGE, IntPtr.Zero, _winEventCb, edgePid, 0, Native.WINEVENT_OUTOFCONTEXT);
            _winEventHookFg = Native.SetWinEventHook(Native.EVENT_SYSTEM_FOREGROUND, Native.EVENT_SYSTEM_MINIMIZEEND, IntPtr.Zero, _winEventCb, 0, 0, Native.WINEVENT_OUTOFCONTEXT);
        }

        void UnhookEdgeEvents()
        {
            if (_winEventHookLoc != IntPtr.Zero) { Native.UnhookWinEvent(_winEventHookLoc); _winEventHookLoc = IntPtr.Zero; }
            if (_winEventHookFg != IntPtr.Zero) { Native.UnhookWinEvent(_winEventHookFg); _winEventHookFg = IntPtr.Zero; }
        }

        void OnEdgeWinEvent(IntPtr hook, uint evt, IntPtr hwnd, int idObj, int idChild, uint thr, uint time)
        {
            if (!_isDockedMode || _exiting || _dockReturning || _dockEdgeHwnd == IntPtr.Zero) return;
            if (evt == Native.EVENT_OBJECT_DESTROY && hwnd == _dockEdgeHwnd) { BeginInvoke(new Action(async () => { if (!_exiting && _isDockedMode) await ExitDockedModeToWebViewAsync(HomeUrl); })); return; }
            if ((evt == Native.EVENT_OBJECT_LOCATIONCHANGE && hwnd == _dockEdgeHwnd && idObj == 0) || evt == Native.EVENT_SYSTEM_MINIMIZESTART || evt == Native.EVENT_SYSTEM_MINIMIZEEND || evt == Native.EVENT_SYSTEM_FOREGROUND)
                SyncDockedBarToEdge();
        }

        void SyncDockedBarToEdge()
        {
            if (!_isDockedMode || _exiting || _dockEdgeHwnd == IntPtr.Zero) return;
            if (!Native.IsWindow(_dockEdgeHwnd)) { BeginInvoke(new Action(async () => { if (!_exiting && _isDockedMode) await ExitDockedModeToWebViewAsync(HomeUrl); })); return; }
            bool min = Native.IsIconic(_dockEdgeHwnd);
            if (min != _lastEdgeMinimized) { _lastEdgeMinimized = min; SyncPowerPolicy(); }
            if (min) { if (Visible) Visible = false; return; }
            var er = Native.GetVisibleBounds(_dockEdgeHwnd);
            if (er.Width < 200 || er.Height < 150) return;
            var scr = Screen.FromHandle(_dockEdgeHwnd);
            bool isFs = (er.Left <= scr.Bounds.Left + 2 && er.Top <= scr.Bounds.Top + 2 && er.Width >= scr.Bounds.Width - 4 && er.Height >= scr.Bounds.Height - 4);
            if (isFs) { if (Visible) Visible = false; return; }
            int waTop = scr.WorkingArea.Top, barY = er.Top - BarHeight;
            if (barY < waTop)
            {
                if (!Native.IsZoomed(_dockEdgeHwnd)) { Native.SetWindowPos(_dockEdgeHwnd, IntPtr.Zero, er.Left, waTop + BarHeight, er.Width, Math.Min(er.Height, scr.WorkingArea.Height - BarHeight), Native.SWP_NOZORDER | Native.SWP_NOACTIVATE); er = Native.GetVisibleBounds(_dockEdgeHwnd); }
                barY = waTop;
            }
            if (!Visible) Visible = true;
            IntPtr fg = Native.GetForegroundWindow();
            bool activePair = TopMost || fg == _dockEdgeHwnd || fg == Handle;
            Native.SetWindowPos(Handle, activePair ? (TopMost ? Native.HWND_TOPMOST : Native.HWND_TOP) : Native.HWND_NOTOPMOST, er.Left, barY, er.Width, BarHeight, Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
        }

        void DisposeWebView()
        {
            uint wvPid = 0;
            if (_wv != null)
            {
                try { if (_wv.CoreWebView2 != null) wvPid = _wv.CoreWebView2.BrowserProcessId; } catch { }
                try { Controls.Remove(_wv); } catch { }
                try { _wv.Dispose(); } catch { }
                _wv = null;
            }
            _wvInitialized = false;
            if (wvPid != 0)
            {
                if (_exiting) TerminateRemainingWvTree(wvPid);
                else Task.Run(() => TerminateRemainingWvTree(wvPid));
            }
        }

        async Task EnsureWebViewLoadedAsync(string url)
        {
            string safeUrl;
            if (!StreamLiteSecurity.TryNormalizeNavigationTarget(url, out safeUrl) || !StreamLiteSecurity.IsAllowedWebViewTopLevelUri(safeUrl)) return;
            if (_wv == null) { _wv = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = Theme.Bg }; Controls.Add(_wv); Controls.SetChildIndex(_wv, 0); Controls.SetChildIndex(_bar, 1); _wvInitialized = false; }
            if (!_wvInitialized) await InitWebViewAsync(safeUrl);
            else if (_wv.CoreWebView2 != null) _wv.CoreWebView2.Navigate(safeUrl);
        }

        void HardenWebViewPreferences(string profileDir)
        {
            try
            {
                string defDir = Path.Combine(profileDir, @"EBWebView\Default"); Directory.CreateDirectory(defDir);
                string prefPath = Path.Combine(defDir, "Preferences");
                Dictionary<string, object> root = File.Exists(prefPath) ? (_json.Deserialize<Dictionary<string, object>>(File.ReadAllText(prefPath, Encoding.UTF8)) ?? new Dictionary<string, object>()) : new Dictionary<string, object>();
                EnsureDict(root, "hardware_acceleration_mode")["enabled"] = true;
                EnsureDict(root, "background_mode")["enabled"] = false;
                var dcs = EnsureDict(EnsureDict(root, "profile"), "default_content_setting_values");
                dcs["protected_media_identifier"] = 1; dcs["notifications"] = 2;
                File.WriteAllText(prefPath, _json.Serialize(root), Encoding.UTF8);
            }
            catch { }
        }

        static Dictionary<string, object> EnsureDict(Dictionary<string, object> parent, string key)
        {
            object existing;
            if (parent.TryGetValue(key, out existing) && existing is Dictionary<string, object>) return (Dictionary<string, object>)existing;
            var d = new Dictionary<string, object>(); parent[key] = d; return d;
        }

        static string LaunchpadIniPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"StreamLite\launchpad.ini"); }
        }

        static List<string[]> LoadCustomSites()
        {
            var list = new List<string[]>();
            try
            {
                if (!File.Exists(LaunchpadIniPath)) return list;
                foreach (string ln in File.ReadAllLines(LaunchpadIniPath, Encoding.UTF8))
                {
                    string[] p = ln.Split('|');
                    string norm;
                    if (p.Length >= 2 && !string.IsNullOrEmpty(p[0].Trim()) && StreamLiteSecurity.TryNormalizeHttpUrl(p[1].Trim(), out norm))
                        list.Add(new[] { p[0].Trim(), norm });
                }
            }
            catch { }
            return list;
        }

        static string HtmlEscape(string s)
        {
            return (s ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&#39;").Replace("\"", "&quot;");
        }

        static string BuildCustomLaunchpadCardsHtml()
        {
            var sb = new StringBuilder();
            foreach (var item in LoadCustomSites())
            {
                string name = HtmlEscape(item[0]);
                string url = HtmlEscape(item[1]);
                string ini = item[0].Length > 0 ? HtmlEscape(item[0].Substring(0, 1).ToUpperInvariant()) : "•";
                string eng = IsDrmDockUrl(item[1]) ? "Docked Edge" : "Custom Stream";
                sb.Append("<a class='card' style='--ac:#38bdf8;--glow:rgba(56,189,248,.18)' href='").Append(url).Append("'>");
                sb.Append("<button type='button' class='del' data-url='").Append(url).Append("' title='Remove'>×</button>");
                sb.Append("<div class='icon'>").Append(ini).Append("</div><div><div class='name'>").Append(name).Append("</div><div class='eng'>").Append(eng).Append("</div></div></a>");
            }
            return sb.ToString();
        }

        string WriteBuiltInAssets()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"StreamLite\assets");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "home.html"), BuiltInHomeHtml.Replace("__CUSTOM_CARDS__", BuildCustomLaunchpadCardsHtml()), Encoding.UTF8);
            File.WriteAllText(Path.Combine(dir, "lab.html"), BuiltInLabHtml, Encoding.UTF8);
            return dir;
        }

        async Task InitWebViewAsync(string startUrl)
        {
            try
            {
                string profileDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _isTestRun ? @"StreamLite\ProfileTest" : @"StreamLite\Profile");
                Directory.CreateDirectory(profileDir);
                HardenWebViewPreferences(profileDir);
                string assetDir = WriteBuiltInAssets();

                var opts = new CoreWebView2EnvironmentOptions
                {
                    AdditionalBrowserArguments = Native.GetIGpuBrowserFlags() + " --enable-features=HardwareMediaKeyHandling,CalculateNativeWinOcclusion --disable-features=msEdgeSidebarV2,msHub,msCopilot,msEdgeShoppingAssist,AutofillServerCommunication,OptimizationHints,Translate --disable-background-networking --disable-domain-reliability --disable-client-side-phishing-detection --disable-speech-api --no-pings"
                };

                var env = await CoreWebView2Environment.CreateAsync(null, profileDir, opts);
                await _wv.EnsureCoreWebView2Async(env);
                _wvInitialized = true;

                var cw = _wv.CoreWebView2;
                _runtimeVer = env.BrowserVersionString ?? "WebView2";
                cw.Settings.IsStatusBarEnabled = false; cw.Settings.AreDefaultContextMenusEnabled = true;
                cw.Settings.AreBrowserAcceleratorKeysEnabled = true; cw.Settings.IsSwipeNavigationEnabled = true;
                cw.Settings.IsGeneralAutofillEnabled = false; cw.Settings.IsPasswordAutosaveEnabled = true; cw.Settings.AreDevToolsEnabled = true;
                cw.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Dark;
                cw.Profile.PreferredTrackingPreventionLevel = CoreWebView2TrackingPreventionLevel.Basic;
                cw.SetVirtualHostNameToFolderMapping(LabHost, assetDir, CoreWebView2HostResourceAccessKind.Allow);

                cw.PermissionRequested += (ps, pe) => { if (pe.PermissionKind == CoreWebView2PermissionKind.Autoplay) pe.State = CoreWebView2PermissionState.Allow; else if (pe.PermissionKind == CoreWebView2PermissionKind.Notifications) pe.State = CoreWebView2PermissionState.Deny; };

                // Enforce top-level navigation policy against unvalidated redirects & schemes, and route supported DRM hosts into docked Edge.
                cw.NavigationStarting += (ns, ne) =>
                {
                    if (!StreamLiteSecurity.IsAllowedWebViewTopLevelUri(ne.Uri))
                    {
                        ne.Cancel = true;
                        return;
                    }
                    if (_settings.AutoDockDrm && IsDrmDockUrl(ne.Uri))
                    {
                        ne.Cancel = true;
                        BeginInvoke(new Action(async () => await EnterDockedModeAsync(ne.Uri)));
                    }
                };

                string script = PureQualityAndProbeTemplate
                    .Replace("__PURE_DRM__", _settings.PureDrm ? "true" : "false")
                    .Replace("__QUALITY_TARGET__", EffectiveQualityTarget())
                    .Replace("__AUDIO_ONLY__", _settings.AudioOnly ? "true" : "false")
                    .Replace("__SHIELD_ON__", _settings.ShieldOn ? "true" : "false")
                    .Replace("__SPONSOR_BLOCK__", _settings.SponsorBlock ? "true" : "false");
                await cw.AddScriptToExecuteOnDocumentCreatedAsync(script);

                for (int i = 0; i < AdUrlPatterns.Length; i++) cw.AddWebResourceRequestedFilter(AdUrlPatterns[i], CoreWebView2WebResourceContext.All);
                cw.WebResourceRequested += (s, args) =>
                {
                    if (!_settings.ShieldOn) return;
                    if (args.ResourceContext == CoreWebView2WebResourceContext.Script)
                    {
                        args.Response = env.CreateWebResourceResponse(new MemoryStream(Encoding.UTF8.GetBytes("/* blocked by StreamLite */")), 200, "OK", "Content-Type: application/javascript; charset=utf-8");
                    }
                    else
                    {
                        string reqUri = args.Request != null ? (args.Request.Uri ?? "") : "";
                        bool isJsonApi = reqUri.IndexOf("/youtubei/v1/log_event", StringComparison.OrdinalIgnoreCase) >= 0
                            || reqUri.IndexOf("/api/stats/", StringComparison.OrdinalIgnoreCase) >= 0
                            || reqUri.IndexOf("/get_midroll_", StringComparison.OrdinalIgnoreCase) >= 0
                            || reqUri.IndexOf("/ptracking", StringComparison.OrdinalIgnoreCase) >= 0;
                        if (isJsonApi)
                            args.Response = env.CreateWebResourceResponse(new MemoryStream(new byte[] { (byte)'{', (byte)'}' }), 200, "OK", "Content-Type: application/json; charset=utf-8");
                        else
                            args.Response = env.CreateWebResourceResponse(new MemoryStream(new byte[0]), 204, "No Content", "");
                    }
                };

                var verifyTcs = !string.IsNullOrEmpty(_verifyPath) ? new TaskCompletionSource<string>() : null;
                cw.WebMessageReceived += (ws, we) =>
                {
                    try
                    {
                        string src = we.Source;
                        string raw = we.TryGetWebMessageAsString();
                        StreamLiteSecurity.WebMessageCommand cmd;
                        if (!StreamLiteSecurity.TryParseWebMessage(src, raw, HomeUrl, LabUrl, out cmd)) return;
                        if (verifyTcs != null && cmd.Kind == StreamLiteSecurity.WebMessageKind.Stat)
                            verifyTcs.TrySetResult(raw);
                        BeginInvoke(new Action(() => ApplyValidatedWebMessage(cmd)));
                    }
                    catch { }
                };
                cw.SourceChanged += (s, e) => { if (!IsDisposed && !_isDockedMode) BeginInvoke(new Action(() => { _currentUrl = cw.Source; _bar.ActiveService = DetectServiceName(_currentUrl); SyncMpvPillVisibility(); _bar.Invalidate(); })); };
                cw.DocumentTitleChanged += (s, e) => { if (!IsDisposed && !_isDockedMode) BeginInvoke(new Action(() => Text = string.IsNullOrEmpty(cw.DocumentTitle) ? "StreamLite" : cw.DocumentTitle + " · StreamLite")); };
                cw.ContainsFullScreenElementChanged += (s, e) => { if (!IsDisposed && !_isDockedMode) BeginInvoke(new Action(() => { if (cw.ContainsFullScreenElement != _fullScreen) ToggleFullscreen(); })); };
                cw.NewWindowRequested += (s, e) =>
                {
                    e.Handled = true;
                    if (_settings.ShieldOn && (!e.IsUserInitiated || IsAdPopupUri(e.Uri))) return;
                    string safePopupUrl;
                    if (!string.IsNullOrEmpty(e.Uri) && StreamLiteSecurity.TryNormalizeCliUrl(e.Uri, out safePopupUrl))
                        BeginInvoke(new Action(async () => await NavigateSmartAsync(safePopupUrl)));
                };

                string initialTarget;
                if (!StreamLiteSecurity.TryNormalizeNavigationTarget(startUrl, out initialTarget) || !StreamLiteSecurity.IsAllowedWebViewTopLevelUri(initialTarget))
                    initialTarget = HomeUrl;
                cw.Navigate(initialTarget);
                await Task.Delay(350);
                SyncPowerPolicy();

                if (verifyTcs != null)
                {
                    await Task.Delay(startUrl.Contains("lab.html") ? 1800 : 800);
                    if (!string.IsNullOrEmpty(_dockShotPath))
                    {
                        var scr = Screen.FromHandle(Handle).Bounds;
                        using (var bmp = new Bitmap(Width, Height))
                        using (var g = Graphics.FromImage(bmp)) { g.CopyFromScreen(Left, Top, 0, 0, bmp.Size); bmp.Save(_dockShotPath, ImageFormat.Png); }
                    }
                    await cw.ExecuteScriptAsync("if(window.__slSampleNow) window.__slSampleNow();");
                    string json = await Task.WhenAny(verifyTcs.Task, Task.Delay(4000)) == verifyTcs.Task ? verifyTcs.Task.Result : "timeout";
                    UpdatePowerSnapshot(true);
                    double slMb = Process.GetCurrentProcess().WorkingSet64 / (1024.0 * 1024.0);
                    File.WriteAllText(_verifyPath, string.Format("STREAMLITE v6 WV2 OK | Runtime={0} | SelfWS={1:N1}MB | Power={2} | Eco={3} | Rtx={4} | Hz={5} | Stat={6}", _runtimeVer, slMb, _settings.Power, _ecoApplied, _lastRtx, Native.GetCurrentRefreshHz(), json), Encoding.UTF8);
                    Close();
                }
            }
            catch (Exception ex) { MessageBox.Show("WebView2 Init failed:\n" + ex.Message, "StreamLite", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        void ApplyValidatedWebMessage(StreamLiteSecurity.WebMessageCommand cmd)
        {
            try
            {
                if (cmd == null) return;
                if (cmd.Kind == StreamLiteSecurity.WebMessageKind.AddSite)
                {
                    var list = LoadCustomSites();
                    if (list.Count < StreamLiteSecurity.MaxCustomSites
                        && !list.Exists(x => string.Equals(x[1], cmd.SiteUrl, StringComparison.OrdinalIgnoreCase)))
                    {
                        list.Add(new[] { cmd.SiteName, cmd.SiteUrl });
                        Directory.CreateDirectory(Path.GetDirectoryName(LaunchpadIniPath));
                        var lines = new List<string>();
                        foreach (var x in list) lines.Add(x[0] + "|" + x[1]);
                        File.WriteAllLines(LaunchpadIniPath, lines.ToArray(), Encoding.UTF8);
                        WriteBuiltInAssets();
                        if (_wv != null && _wv.CoreWebView2 != null) _wv.CoreWebView2.Reload();
                    }
                }
                else if (cmd.Kind == StreamLiteSecurity.WebMessageKind.RemoveSite)
                {
                    var list = LoadCustomSites();
                    if (list.RemoveAll(x => string.Equals(x[1], cmd.SiteUrl, StringComparison.OrdinalIgnoreCase)) > 0)
                    {
                        var lines = new List<string>();
                        foreach (var x in list) lines.Add(x[0] + "|" + x[1]);
                        File.WriteAllLines(LaunchpadIniPath, lines.ToArray(), Encoding.UTF8);
                        WriteBuiltInAssets();
                        if (_wv != null && _wv.CoreWebView2 != null) _wv.CoreWebView2.Reload();
                    }
                }
                else if (cmd.Kind == StreamLiteSecurity.WebMessageKind.Stat)
                {
                    _lastVideoStat = (cmd.VideoW > 0 && cmd.VideoH > 0)
                        ? string.Format("{0}x{1} (drop {2}/{3})", cmd.VideoW, cmd.VideoH, cmd.DroppedFrames, cmd.TotalFrames)
                        : "No active video";
                    if (!string.IsNullOrEmpty(cmd.KeySystem)) _lastKs = cmd.KeySystem;
                    if (_menu.Visible) RefreshMenuText(false);
                }
            }
            catch { }
        }

        static string GetStr(Dictionary<string, object> m, string k, string def) { object v; return m.TryGetValue(k, out v) && v != null ? v.ToString() : def; }
        static long GetLong(Dictionary<string, object> m, string k) { object v; long o; return m.TryGetValue(k, out v) && v != null && long.TryParse(v.ToString(), out o) ? o : 0; }

        void SyncPowerPolicy()
        {
            bool minimized = _isDockedMode ? _lastEdgeMinimized : (WindowState == FormWindowState.Minimized);
            bool wantEco = _settings.Power == PowerMode.Max ? false : (_settings.Power == PowerMode.Eco ? true : minimized);
            if (wantEco != _ecoApplied)
            {
                _ecoApplied = wantEco; ApplyEcoQoSToActiveEngineTree(wantEco);
                if (!_isDockedMode && _wv != null && _wv.CoreWebView2 != null)
                    try { _wv.CoreWebView2.MemoryUsageTargetLevel = wantEco ? CoreWebView2MemoryUsageTargetLevel.Low : CoreWebView2MemoryUsageTargetLevel.Normal; } catch { }
            }
        }

        static void TerminateRemainingWvTree(uint wvBrowserPid)
        {
            if (wvBrowserPid == 0) return;
            try
            {
                System.Threading.Thread.Sleep(160);
                var tree = GetProcessTreePids(wvBrowserPid); tree.Add(wvBrowserPid);
                foreach (uint pid in tree)
                {
                    try
                    {
                        using (var p = Process.GetProcessById((int)pid))
                            if (!p.HasExited && p.ProcessName.IndexOf("msedgewebview2", StringComparison.OrdinalIgnoreCase) >= 0)
                                p.Kill();
                    }
                    catch { }
                }
            }
            catch { }
        }

        uint GetActiveEngineRootPid() { if (_isDockedMode) return _dockEdgeRootPid; if (_wv != null && _wv.CoreWebView2 != null) return _wv.CoreWebView2.BrowserProcessId; return 0; }

        void UpdatePowerSnapshot(bool includeHeavyCounters)
        {
            try
            {
                string nextTxt = _bar.PowerText; Color nextCol = _bar.PowerColor;
                Native.SYSTEM_BATTERY_STATE sbs;
                if (Native.CallNtPowerInformation(5, IntPtr.Zero, 0, out sbs, Marshal.SizeOf(typeof(Native.SYSTEM_BATTERY_STATE))) == 0)
                {
                    _onAc = sbs.AcOnLine;
                    if (_onAc) { nextTxt = "AC"; nextCol = Theme.Accent; }
                    else { _lastBattW = Math.Abs(sbs.Rate / 1000.0); nextTxt = string.Format("{0:N1} W", _lastBattW); nextCol = _lastBattW <= 10.0 ? Theme.Mint : (_lastBattW <= 14.0 ? Theme.Amber : Theme.Coral); }
                }
                _lastRtx = GetRtxDStateSafe();
                string nextTt = string.Format("{0} · dGPU {1} · {2} Hz · Click for Controls", _onAc ? "Plugged in" : string.Format("{0:N1} W battery", _lastBattW), _lastRtx, Native.GetCurrentRefreshHz());
                // Zero idle repaints: only redraw bar when displayed string/color actually changes!
                if (nextTxt != _lastBarPowerTxt || nextCol != _lastBarPowerCol || nextTt != _lastBarTt)
                {
                    _lastBarPowerTxt = nextTxt; _lastBarPowerCol = nextCol; _lastBarTt = nextTt;
                    _bar.PowerText = nextTxt; _bar.PowerColor = nextCol; _bar.TooltipDetail = nextTt;
                    _bar.Invalidate();
                }
                if (includeHeavyCounters) QueueHeavyGpuSample();
            }
            catch { }
        }

        void SampleVideoDecodePct() { SampleVideoDecodePctForPid(GetActiveEngineRootPid()); }
        readonly object _gpuLock = new object();
        void SampleVideoDecodePctForPid(uint rootPid)
        {
            lock (_gpuLock)
            {
                try
                {
                    if (rootPid == 0) return;
                    var pids = GetProcessTreePids(rootPid); pids.Add(rootPid);
                    if (_gpuEngCat == null) _gpuEngCat = new PerformanceCounterCategory("GPU Engine");
                    var activeNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase); double sumDec = 0;
                    foreach (string inst in _gpuEngCat.GetInstanceNames())
                    {
                        if (inst.IndexOf("engtype_VideoDecode", StringComparison.OrdinalIgnoreCase) < 0 &&
                            inst.IndexOf("engtype_Video Codec", StringComparison.OrdinalIgnoreCase) < 0) continue;
                        var m = Regex.Match(inst, @"pid_(\d+)_"); uint p;
                        if (!m.Success || !uint.TryParse(m.Groups[1].Value, out p) || !pids.Contains(p)) continue;
                        activeNames.Add(inst); PerformanceCounter pc;
                        if (!_gpuDecCounters.TryGetValue(inst, out pc)) { pc = new PerformanceCounter("GPU Engine", "Utilization Percentage", inst, true); _gpuDecCounters[inst] = pc; pc.NextValue(); }
                        else sumDec += pc.NextValue();
                    }
                    var stale = new List<string>(); foreach (string k in _gpuDecCounters.Keys) if (!activeNames.Contains(k)) stale.Add(k);
                    foreach (string k in stale) { try { _gpuDecCounters[k].Dispose(); } catch { } _gpuDecCounters.Remove(k); }
                    _lastDecPct = sumDec;
                }
                catch { }
            }
        }

        void ClearGpuCounters()
        {
            lock (_gpuLock)
            {
                foreach (var pc in _gpuDecCounters.Values) { try { pc.Dispose(); } catch { } }
                _gpuDecCounters.Clear();
            }
        }

        void ApplyEcoQoSToActiveEngineTree(bool enable)
        {
            try
            {
                uint rootPid = GetActiveEngineRootPid(); if (rootPid == 0) return;
                var st = new Native.PROCESS_POWER_THROTTLING_STATE { Version = 1, ControlMask = 1, StateMask = enable ? 1u : 0u };
                var tree = GetProcessTreePids(rootPid); tree.Add(rootPid);
                foreach (uint pid in tree) try { using (var p = Process.GetProcessById((int)pid)) Native.SetProcessInformation(p.Handle, 4, ref st, Marshal.SizeOf(st)); } catch { }
            }
            catch { }
        }

        static HashSet<uint> GetProcessTreePids(uint rootPid)
        {
            var result = new HashSet<uint>(); var pairs = new List<KeyValuePair<uint, uint>>();
            IntPtr snap = Native.CreateToolhelp32Snapshot(2, 0); if (snap == new IntPtr(-1)) return result;
            try { var pe = new Native.PROCESSENTRY32W { dwSize = (uint)Marshal.SizeOf(typeof(Native.PROCESSENTRY32W)) }; if (Native.Process32FirstW(snap, ref pe)) do { pairs.Add(new KeyValuePair<uint, uint>(pe.th32ProcessID, pe.th32ParentProcessID)); } while (Native.Process32NextW(snap, ref pe)); }
            finally { Native.CloseHandle(snap); }
            var q = new Queue<uint>(); q.Enqueue(rootPid);
            while (q.Count > 0) { uint cur = q.Dequeue(); foreach (var kv in pairs) if (kv.Value == cur && result.Add(kv.Key)) q.Enqueue(kv.Key); }
            return result;
        }

        static void LaunchEdgeStandalone(string url)
        {
            try
            {
                string e = Program.FindEdgeExe();
                string args = !string.IsNullOrEmpty(e) ? BuildEdgeEcoArgs(GetEdgeProfileDir(), url, 0, 0, 0, 0) : null;
                if (!string.IsNullOrEmpty(e) && !string.IsNullOrEmpty(args)) Process.Start(new ProcessStartInfo(e, args) { UseShellExecute = false });
            }
            catch { }
        }

        void ToggleFullscreen()
        {
            if (!_fullScreen) { _prevState = WindowState; _prevBounds = Bounds; _bar.Visible = false; Padding = Padding.Empty; MaximizedBounds = Screen.FromHandle(Handle).Bounds; WindowState = FormWindowState.Maximized; Native.ApplyModernWindowChrome(Handle, false, Theme.Bg); _fullScreen = true; }
            else { _bar.Visible = true; Padding = new Padding(1, 0, 1, 1); MaximizedBounds = Screen.FromHandle(Handle).WorkingArea; WindowState = _prevState; if (WindowState == FormWindowState.Normal) Bounds = _prevBounds; Native.ApplyModernWindowChrome(Handle, WindowState != FormWindowState.Maximized, Theme.Border); _fullScreen = false; }
        }

        string GetRtxDStateSafe()
        {
            try
            {
                if (!_dgpuProbed)
                {
                    _dgpuProbed = true;
                    using (var pci = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\PCI"))
                        if (pci != null)
                            foreach (string sub in pci.GetSubKeyNames())
                            {
                                bool isNv = sub.StartsWith("VEN_10DE", StringComparison.OrdinalIgnoreCase);
                                bool isOther = sub.StartsWith("VEN_1002", StringComparison.OrdinalIgnoreCase) || sub.StartsWith("VEN_8086", StringComparison.OrdinalIgnoreCase);
                                if (!isNv && !isOther) continue;
                                using (var dk = pci.OpenSubKey(sub))
                                    if (dk != null)
                                        foreach (string inst in dk.GetSubKeyNames())
                                        {
                                            string full = @"PCI\" + sub + "\\" + inst;
                                            uint chk;
                                            if (Native.CM_Locate_DevNodeW(out chk, full, 0) != 0) continue;
                                            using (var ik = dk.OpenSubKey(inst))
                                            {
                                                string cls = ik != null ? (Convert.ToString(ik.GetValue("Class")) ?? "") : "";
                                                string desc = ik != null ? (Convert.ToString(ik.GetValue("DeviceDesc")) ?? "") : "";
                                                bool isDisp = cls.Equals("Display", StringComparison.OrdinalIgnoreCase)
                                                    || (isNv && desc.IndexOf("Audio", StringComparison.OrdinalIgnoreCase) < 0 && desc.IndexOf("USB", StringComparison.OrdinalIgnoreCase) < 0 && desc.IndexOf("UCSI", StringComparison.OrdinalIgnoreCase) < 0);
                                                if (!isDisp) continue;
                                                if (isNv || desc.IndexOf("Radeon RX", StringComparison.OrdinalIgnoreCase) >= 0 || desc.IndexOf("Radeon Pro", StringComparison.OrdinalIgnoreCase) >= 0 || desc.IndexOf("Arc ", StringComparison.OrdinalIgnoreCase) >= 0)
                                                {
                                                    _rtxInst = full;
                                                    break;
                                                }
                                            }
                                        }
                                if (!string.IsNullOrEmpty(_rtxInst)) break;
                            }
                }
                if (string.IsNullOrEmpty(_rtxInst)) return "UMA";
                uint dn; if (Native.CM_Locate_DevNodeW(out dn, _rtxInst, 0) != 0) return "--";
                var pk = new Native.DEVPROPKEY { fmtid = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), pid = 32 };
                byte[] buf = new byte[128]; uint sz = 128, pt;
                if (Native.CM_Get_DevNode_PropertyW(dn, ref pk, out pt, buf, ref sz, 0) == 0 && sz >= 8) return BitConverter.ToInt32(buf, 4) == 4 ? "D3" : "D0!";
            }
            catch { }
            return "--";
        }

        public void RenderScreenshotSync(string path, bool showMenu)
        {
            Size = new Size(1280, 740); StartPosition = FormStartPosition.CenterScreen;
            _bar.ActiveService = showMenu ? "YouTube" : "Netflix"; _bar.ShowMpvPill = showMenu && _hasMpvInstalled; _bar.PowerText = "8.4 W"; _bar.PowerColor = Theme.Mint;
            Show(); PerformLayout(); Application.DoEvents();
            if (showMenu)
            {
                _runtimeVer = "159.0.4402.55"; _lastRtx = "D3"; _lastVcnMhz = 800; _lastDecPct = 4.2; _lastVideoStat = "1280x720 (drop 0/412)"; _lastKs = "Pure Mode";
                RefreshMenuText(true); _menu.Location = new Point(Left + Width - _menu.Width - 10, Top + BarHeight + 6);
                _menu.Show(this); _menu.ActiveControl = null; Application.DoEvents();
                using (var bmp = new Bitmap(Width, Height))
                {
                    DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                    using (var mb = new Bitmap(_menu.Width, _menu.Height)) { _menu.DrawToBitmap(mb, new Rectangle(0, 0, _menu.Width, _menu.Height)); using (var g = Graphics.FromImage(bmp)) g.DrawImage(mb, Width - _menu.Width - 10, BarHeight + 6); }
                    bmp.Save(path, ImageFormat.Png);
                }
                _menu.Hide();
            }
            else using (var bmp = new Bitmap(Width, Height)) { DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height)); bmp.Save(path, ImageFormat.Png); }
            Close();
        }
    }
}
