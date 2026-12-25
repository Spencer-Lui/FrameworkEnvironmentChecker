using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace FrameworkEnvironmentChecker
{
    public partial class EnvironmentChecker : Form
    {
        public EnvironmentChecker()
        {
            InitializeComponent();

            this.Shown += EnvironmentChecker_Shown;
        }

        // 取得 Framework Release
        private int GetFrameworkRelease()
        {
            const string registryPath =
                @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full";

            object release = Registry.GetValue(
                registryPath,
                "Release",
                0
            );

            return Convert.ToInt32(release);
        }

        // 判斷 Framework 版本
        private string GetFrameworkVersion(int release)
        {
            if (release >= 533320)
                return "4.8.1";

            if (release >= 528040)
                return "4.8";

            if (release >= 461808)
                return "4.7.2";

            if (release >= 461308)
                return "4.7.1";

            if (release >= 460798)
                return "4.7";

            if (release >= 394802)
                return "4.6.2";

            if (release >= 394254)
                return "4.6.1";

            if (release >= 393295)
                return "4.6";

            if (release >= 379893)
                return "4.5.2";

            if (release >= 378675)
                return "4.5.1";

            if (release >= 378389)
                return "4.5";

            return "Unknown";
        }

        // 驗證4.7.2相容性
        private bool IsFrameworkCompatible(int release)
        {
            return release >= 461808;
        }

        // 取得 Windows 版本
        private string GetWindowsVersion()
        {
            const string registryPath =
                @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion";

            object productName = Registry.GetValue(
                registryPath,
                "ProductName",
                "Unknown"
            );

            object buildNumber = Registry.GetValue(
                registryPath,
                "CurrentBuildNumber",
                "0"
            );

            int build;

            if (int.TryParse(Convert.ToString(buildNumber), out build))
            {
                if (build >= 22000)
                    return "Windows 11 (Build " + build + ")";
            }

            return Convert.ToString(productName)
                + " (Build " + buildNumber + ")";
        }

        // 取得作業系統位元數
        private string GetOSArchitecture()
        {
            if (Environment.Is64BitOperatingSystem)
            {
                return "64-bit";
            }

            return "32-bit";
        }

        private void RunEnvironmentChecks()
        {
            int release = GetFrameworkRelease();

            string framework = GetFrameworkVersion(release);

            bool compatible = IsFrameworkCompatible(release);

            string windows = GetWindowsVersion();

            string architecture = GetOSArchitecture();

            string result =
                "Windows: " + windows + Environment.NewLine +
                "Architecture: " + architecture + Environment.NewLine +
                "Framework: " + framework + Environment.NewLine +
                "Release: " + release + Environment.NewLine +
                "Compatible: " + compatible;

            MessageBox.Show(result, "Environment Check");
        }

        private async void EnvironmentChecker_Shown(
            object sender,
            EventArgs e)
        {
            await RunEnvironmentChecksAsync();

            await CountdownAndCloseAsync();  // 倒數10秒自動關閉
        }

        private void SetCheckResult(
            Label label,
            string result,
            bool success)
        {
            label.Text = result;

            label.ForeColor = success
                ? Color.ForestGreen
                : Color.Red;
        }

        // 撰寫正式驗證流程
        private async Task RunEnvironmentChecksAsync()
        {
            progressBar1.Maximum = 5;
            progressBar1.Value = 0;

            lblResult.Text = "Checking...";
            lblCountdown.Text = "";

            try
            {
                // 1. Windows Version
                string windows = GetWindowsVersion();

                SetCheckResult(
                    lblWindowsResult,
                    windows,
                    !string.IsNullOrWhiteSpace(windows)
                        && !windows.StartsWith("Unknown")
                );

                progressBar1.Value = 1;

                await Task.Delay(300);


                // 2. OS Architecture
                string architecture = GetOSArchitecture();

                SetCheckResult(
                    lblArchitectureResult,
                    architecture,
                    true
                );

                progressBar1.Value = 2;

                await Task.Delay(300);


                // 3. Installed Framework
                int release = GetFrameworkRelease();

                string framework = GetFrameworkVersion(release);

                SetCheckResult(
                    lblFrameworkResult,
                    framework,
                    framework != "Unknown"
                );

                progressBar1.Value = 3;

                await Task.Delay(300);


                // 4. Framework Release
                SetCheckResult(
                    lblReleaseResult,
                    release.ToString(),
                    release > 0
                );

                progressBar1.Value = 4;

                await Task.Delay(300);


                // 5. Framework Compatibility
                bool compatible = IsFrameworkCompatible(release);

                SetCheckResult(
                    lblCompatibilityResult,
                    compatible ? "OK" : "FAIL",
                    compatible
                );

                progressBar1.Value = 5;

                bool allPassed =
                    !string.IsNullOrWhiteSpace(windows)
                    && !windows.StartsWith("Unknown")
                    && framework != "Unknown"
                    && release > 0
                    && compatible;

                SetCheckResult(
                    lblResult,
                    allPassed
                        ? "All checks passed."
                        : "Environment check failed.",
                    allPassed
                );

                WriteLog("Environment check started.");
                WriteLog("Windows: " + windows);
                WriteLog("Architecture: " + architecture);
                WriteLog("Framework: " + framework);
                WriteLog("Release: " + release);
                WriteLog("Compatible: " + compatible);
                WriteLog("All checks passed: " + allPassed);
            }
            catch (Exception ex)
            {
                WriteLog("[ERROR] " + ex.ToString());
                SetCheckResult(
                    lblResult,
                    "Check failed: " + ex.Message,
                    false
                );
            }
        }

        // 倒數10秒自動關閉
        private async Task CountdownAndCloseAsync()
        {
            for (int seconds = 10; seconds > 0; seconds--)
            {
                lblCountdown.Text =
                    "Closing in " + seconds + " seconds...";

                await Task.Delay(1000);
            }

            this.Close();
        }

        private void WriteLog(string message)
        {
            try
            {
                LogService.Write(message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Log write failed: " + ex.Message
                );
            }
        }
    }
}
