using System;
using System.IO;
using System.Text;

namespace ArgSpy
{
    static class Program
    {
        public static int Main(string[] args)
        {
            // Mode 1: act like mock yt-dlp returning controlled test stdout from STREAMLITE_TEST_YTDLP_OUT
            string ytdlpSim = Environment.GetEnvironmentVariable("STREAMLITE_TEST_YTDLP_OUT");
            string logPath = Environment.GetEnvironmentVariable("STREAMLITE_TEST_SPY_LOG");
            if (!string.IsNullOrEmpty(logPath))
            {
                var sb = new StringBuilder();
                sb.AppendLine("RAW_CMD=" + Environment.CommandLine);
                sb.AppendLine("ARGC=" + args.Length);
                for (int i = 0; i < args.Length; i++)
                    sb.AppendLine(string.Format("ARG[{0}]={1}", i, args[i]));
                File.AppendAllText(logPath, sb.ToString() + "---END---\n", Encoding.UTF8);
            }
            if (ytdlpSim != null)
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.Write(ytdlpSim);
            }
            return 0;
        }
    }
}
