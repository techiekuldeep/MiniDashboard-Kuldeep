using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using Xunit;

namespace MiniDashboard.UITests
{
    public class AppiumSessionFixture : IDisposable
    {
        private const string WinAppDriverUrl = "http://127.0.0.1:4723";
        private const string AppProjectName = "MiniDashboard.App";
        public WindowsDriver? Session { get; private set; }
        private Process? _startedProcess;

        public AppiumSessionFixture()
        {
            try
            {
                EnsureWinAppDriverRunning();

                var cwd = Directory.GetCurrentDirectory();
                var projectRoot = Path.GetFullPath(Path.Combine(cwd, "..", "..", "..", "..", AppProjectName));

                string? exe = null;

                var prefer = new[] { "net8.0-windows", "net8.0-windows7.0" };
                foreach (var tfm in prefer)
                {
                    var candidate = Path.Combine(projectRoot, "bin", "Debug", tfm, $"{AppProjectName}.exe");
                    if (File.Exists(candidate))
                    {
                        exe = candidate;
                        Console.WriteLine($"[AppiumFixture] Found preferred exe: {exe}");
                        break;
                    }
                }

                if (exe == null && Directory.Exists(projectRoot))
                {
                    try
                    {
                        exe = Directory
                            .EnumerateFiles(projectRoot, $"{AppProjectName}.exe", SearchOption.AllDirectories)
                            .Where(p => Path.GetFileName(p).Equals($"{AppProjectName}.exe", StringComparison.OrdinalIgnoreCase))
                            .OrderBy(p => p)
                            .FirstOrDefault();

                        if (exe != null)
                            Console.WriteLine($"[AppiumFixture] Found exe by recursive search: {exe}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[AppiumFixture] Error searching for exe: {ex.Message}");
                    }
                }

                if (exe == null)
                {
                    Console.WriteLine("[AppiumFixture] Could not find application executable; UI tests will not create a session.");
                    Session = null;
                    return;
                }

                try
                {
                    _startedProcess = Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });
                    if (_startedProcess == null) throw new InvalidOperationException("Failed to start application process.");

                    var sw = Stopwatch.StartNew();
                    while (sw.Elapsed < TimeSpan.FromSeconds(10))
                    {
                        _startedProcess.Refresh();
                        if (_startedProcess.MainWindowHandle != IntPtr.Zero) break;
                        Thread.Sleep(200);
                    }

                    if (_startedProcess.MainWindowHandle == IntPtr.Zero)
                    {
                        _startedProcess.Refresh();
                        if (_startedProcess.MainWindowHandle == IntPtr.Zero)
                            throw new InvalidOperationException("Failed to get main window handle for application process.");
                    }

                    var handleHex = _startedProcess.MainWindowHandle.ToString("x");

                    var options = new AppiumOptions();
                    options.PlatformName = "Windows";
                    options.DeviceName = "WindowsPC";

                    if (!TryAddAppiumOption(options, "appTopLevelWindow", handleHex))
                        TryAddAppiumOption(options, "appium:appTopLevelWindow", handleHex);

                    Console.WriteLine($"[AppiumFixture] Attempting attach via appTopLevelWindow=0x{handleHex}");
                    Session = new WindowsDriver(new Uri(WinAppDriverUrl), options, TimeSpan.FromSeconds(60));
                    Session.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(6);
                    Console.WriteLine("[AppiumFixture] Attached by window handle successfully.");
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[AppiumFixture] Attach by window failed: {ex.Message}");
                    try { _startedProcess?.Kill(true); } catch { }
                    _startedProcess = null;
                }

                try
                {
                    var options = new AppiumOptions();
                    options.PlatformName = "Windows";
                    options.DeviceName = "WindowsPC";

                    if (!TryAddAppiumOption(options, "app", exe))
                        TryAddAppiumOption(options, "appium:app", exe);

                    Console.WriteLine($"[AppiumFixture] Starting app via WinAppDriver using app='{exe}'");
                    Session = new WindowsDriver(new Uri(WinAppDriverUrl), options, TimeSpan.FromSeconds(60));
                    Session.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(6);
                    Console.WriteLine("[AppiumFixture] Launched via WinAppDriver successfully.");
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[AppiumFixture] Launch via WinAppDriver failed: {ex.Message}");
                }
            }
            catch (Exception topEx)
            {
                Console.WriteLine($"[AppiumFixture] Initialization failed: {topEx.Message}");
            }

            Session = null;
        }

        private static bool TryAddAppiumOption(AppiumOptions options, string name, object value)
        {
            try
            {
                options.AddAdditionalAppiumOption(name, value);
                return true;
            }
            catch (ArgumentException ae)
            {
                Console.WriteLine($"[AppiumFixture] Skipped add of '{name}': {ae.Message}");
                return false;
            }
            catch (Exception e)
            {
                Console.WriteLine($"[AppiumFixture] Failed add of '{name}': {e.Message}");
                return false;
            }
        }

        private void EnsureWinAppDriverRunning()
        {
            const string statusUrl = "http://127.0.0.1:4723/wd/hub/status";
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(1) };
            bool IsUp()
            {
                try
                {
                    var r = client.GetAsync(statusUrl).GetAwaiter().GetResult();
                    return r.IsSuccessStatusCode;
                }
                catch { return false; }
            }
            if (IsUp()) return;

            var candidates = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Windows Application Driver", "WinAppDriver.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Windows Application Driver", "WinAppDriver.exe")
            };

            var exe = candidates.FirstOrDefault(File.Exists);
            if (exe == null) return;

            try { Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true, Arguments = "4723" }); } catch { }
            var sw = Stopwatch.StartNew();
            while (sw.Elapsed < TimeSpan.FromSeconds(20))
            {
                if (IsUp()) return;
                Thread.Sleep(500);
            }
        }

        public void Dispose()
        {
            try { Session?.Quit(); } catch { }
            try
            {
                if (_startedProcess != null && !_startedProcess.HasExited)
                {
                    _startedProcess.Kill(true);
                    _startedProcess.Dispose();
                }
            }
            catch { }
        }
    }
}
