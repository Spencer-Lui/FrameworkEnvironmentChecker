
using System;
using System.IO;
using System.Text;

namespace FrameworkEnvironmentChecker
{
    public static class LogService
    {
        private static readonly string LogDirectory =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData
                ),
                "FrameworkEnvironmentChecker",
                "logs"
            );

        public static void Write(string message)
        {
            Directory.CreateDirectory(LogDirectory);

            string fileName =
                DateTime.Now.ToString("yyyy-MM-dd") + ".log";

            string filePath =
                Path.Combine(LogDirectory, fileName);

            string logMessage =
                "[" + DateTime.Now.ToString("HH:mm:ss") + "] "
                + message
                + Environment.NewLine;

            File.AppendAllText(
                filePath,
                logMessage,
                Encoding.UTF8
            );
        }
    }
}

