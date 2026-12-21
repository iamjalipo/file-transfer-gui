using System.Diagnostics;
using System.Drawing;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Win95Copy;

internal sealed class SetupForm : Form
{
    private const int TitleBarHeight = 19;
    private const int BorderWidth = 3;
    private const string AppName = "Win95 Classic File Transfer";
    private const string AppVersion = "1.0.0";
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValueName = "Win95Copy";
    private const string UninstallKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\Win95Copy";

    private readonly bool _uninstallMode;
    private readonly Icon _folderIcon;
    private readonly CheckBox? _chkDesktop;
    private readonly CheckBox? _chkStartMenu;
    private readonly CheckBox? _chkSendTo;
    private readonly CheckBox? _chkStartup;
    private readonly CheckBox? _chkLaunch;
    private readonly CheckBox? _chkRemoveSettings;
    private readonly TextBox? _txtDir;
    private readonly ClassicProgressBar _progress;
    private readonly Label _lblStatus;
    private readonly ClassicButton _btnPrimary;
    private readonly ClassicButton _btnCancel;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, int wParam, int lParam);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;

    private static string DefaultInstallDir =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Win95Copy");

    private static string DesktopShortcutPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Win95 Copy.lnk");

    private static string StartMenuShortcutPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Win95 Copy.lnk");

    private static string SendToShortcutPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SendTo), "Win95 Copy.lnk");

    private static string SettingsDir =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Win95Copy");

    public SetupForm(bool uninstallMode)
    {
        _uninstallMode = uninstallMode;
        _folderIcon = ClassicIconFactory.CreateFolderIcon();
        Icon = _folderIcon;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Win95Theme.Face;
        ForeColor = Win95Theme.Text;
        Font = Win95Theme.CreateUiFont(8.25f);
        Text = uninstallMode ? $"{AppName} - Uninstall" : $"{AppName} - Setup";
        ClientSize = new Size(420, uninstallMode ? 196 : 292);

        var closeBtn = new ClassicButton
        {
            IsCloseButton = true,
            Size = new Size(16, 14),
            Location = new Point(ClientSize.Width - BorderWidth - 18, BorderWidth + 2),
            TabStop = false
        };
        closeBtn.Click += (_, _) => Close();
        Controls.Add(closeBtn);

        int top = TitleBarHeight + BorderWidth + 14;

        if (uninstallMode)
        {
            var lblHeader = new Label
            {
                Text = $"Are you sure you want to completely remove\n{AppName} from your computer?",
                Location = new Point(16, top),
                Size = new Size(388, 36),
                BackColor = Win95Theme.Face
            };
            Controls.Add(lblHeader);

            _chkRemoveSettings = new CheckBox
            {
                Text = "Also remove saved settings",
                Checked = true,
                Location = new Point(16, top + 44),
                Size = new Size(260, 20),
                BackColor = Win95Theme.Face
            };
            Controls.Add(_chkRemoveSettings);

            _lblStatus = new Label
            {
                Text = "Ready to uninstall.",
                Location = new Point(16, top + 76),
                Size = new Size(388, 16),
                BackColor = Win95Theme.Face
            };
            Controls.Add(_lblStatus);

            _progress = new ClassicProgressBar
            {
                Location = new Point(16, top + 96),
                Size = new Size(388, 17),
                Value = 0
            };
            Controls.Add(_progress);

            _btnPrimary = new ClassicButton
            {
                Text = "Uninstall",
                Location = new Point(236, top + 128),
                Size = new Size(80, 24)
            };
            _btnPrimary.Click += (_, _) => RunUninstall();
            Controls.Add(_btnPrimary);

            _btnCancel = new ClassicButton
            {
                Text = "Cancel",
                Location = new Point(324, top + 128),
                Size = new Size(80, 24)
            };
            _btnCancel.Click += (_, _) => Close();
            Controls.Add(_btnCancel);
        }
        else
        {
            var lblHeader = new Label
            {
                Text = $"Welcome to {AppName} v{AppVersion} Setup.\nThis will install the app safely for your Windows user account.",
                Location = new Point(16, top),
                Size = new Size(388, 34),
                BackColor = Win95Theme.Face
            };
            Controls.Add(lblHeader);

            var lblDir = new Label
            {
                Text = "Install folder:",
                Location = new Point(16, top + 44),
                Size = new Size(120, 15),
                BackColor = Win95Theme.Face
            };
            Controls.Add(lblDir);

            _txtDir = new TextBox
            {
                Text = DefaultInstallDir,
                Location = new Point(16, top + 62),
                Size = new Size(388, 21),
                BorderStyle = BorderStyle.Fixed3D,
                BackColor = Color.White,
                ForeColor = Color.Black
            };
            Controls.Add(_txtDir);

            _chkDesktop = new CheckBox
            {
                Text = "Create Desktop shortcut",
                Checked = true,
                Location = new Point(18, top + 92),
                Size = new Size(240, 20),
                BackColor = Win95Theme.Face
            };
            Controls.Add(_chkDesktop);

            _chkStartMenu = new CheckBox
            {
                Text = "Create Start Menu shortcut",
                Checked = true,
                Location = new Point(18, top + 114),
                Size = new Size(240, 20),
                BackColor = Win95Theme.Face
            };
            Controls.Add(_chkStartMenu);

            _chkSendTo = new CheckBox
            {
                Text = "Add to Explorer 'Send to' menu",
                Checked = true,
                Location = new Point(18, top + 136),
                Size = new Size(260, 20),
                BackColor = Win95Theme.Face
            };
            Controls.Add(_chkSendTo);

            _chkStartup = new CheckBox
            {
                Text = "Start with Windows (Ctrl+V interceptor in tray)",
                Checked = true,
                Location = new Point(18, top + 158),
                Size = new Size(340, 20),
                BackColor = Win95Theme.Face
            };
            Controls.Add(_chkStartup);

            _chkLaunch = new CheckBox
            {
                Text = "Launch after installation",
                Checked = true,
                Location = new Point(18, top + 180),
                Size = new Size(240, 20),
                BackColor = Win95Theme.Face
            };
            Controls.Add(_chkLaunch);

            _lblStatus = new Label
            {
                Text = "Ready to install.",
                Location = new Point(16, top + 206),
                Size = new Size(220, 15),
                BackColor = Win95Theme.Face
            };
            Controls.Add(_lblStatus);

            _progress = new ClassicProgressBar
            {
                Location = new Point(16, top + 224),
                Size = new Size(212, 17),
                Value = 0
            };
            Controls.Add(_progress);

            _btnPrimary = new ClassicButton
            {
                Text = "Install",
                Location = new Point(238, top + 221),
                Size = new Size(80, 24)
            };
            _btnPrimary.Click += (_, _) => RunInstall();
            Controls.Add(_btnPrimary);

            _btnCancel = new ClassicButton
            {
                Text = "Cancel",
                Location = new Point(324, top + 221),
                Size = new Size(80, 24)
            };
            _btnCancel.Click += (_, _) => Close();
            Controls.Add(_btnCancel);
        }

        MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && e.Y <= BorderWidth + TitleBarHeight)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        };
    }

    private void RunInstall()
    {
        string installDir = _txtDir?.Text.Trim() ?? DefaultInstallDir;
        if (string.IsNullOrWhiteSpace(installDir))
        {
            MessageBox.Show(this, "Please enter a valid install folder.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _btnPrimary.Enabled = false;
        _btnCancel.Enabled = false;

        try
        {
            SetStep("Stopping running instance...", 15);
            StopRunningApp();

            SetStep("Creating folder...", 30);
            Directory.CreateDirectory(installDir);

            string appExe = Path.Combine(installDir, "Win95Copy.exe");
            string uninstallExe = Path.Combine(installDir, "Win95CopySetup.exe");

            SetStep("Extracting application files...", 50);
            ExtractEmbeddedZip("payload.zip", installDir);

            SetStep("Copying uninstaller...", 65);
            string? selfPath = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(selfPath) &&
                !string.Equals(Path.GetFullPath(selfPath), Path.GetFullPath(uninstallExe), StringComparison.OrdinalIgnoreCase))
            {
                string selfDir = Path.GetDirectoryName(selfPath)!;
                string baseName = Path.GetFileNameWithoutExtension(selfPath);
                foreach (string ext in new[] { ".exe", ".dll", ".runtimeconfig.json", ".deps.json" })
                {
                    string companion = Path.Combine(selfDir, baseName + ext);
                    if (File.Exists(companion))
                    {
                        File.Copy(companion, Path.Combine(installDir, "Win95CopySetup" + ext), overwrite: true);
                    }
                }
            }

            SetStep("Creating shortcuts...", 80);
            if (_chkDesktop?.Checked == true)
            {
                CreateShortcut(DesktopShortcutPath, appExe, "", "Classic Windows 95 File Transfer");
            }
            if (_chkStartMenu?.Checked == true)
            {
                CreateShortcut(StartMenuShortcutPath, appExe, "", "Classic Windows 95 File Transfer");
            }
            if (_chkSendTo?.Checked == true)
            {
                CreateShortcut(SendToShortcutPath, appExe, "--sendto", "Copy files with Win95 Copy");
            }

            if (_chkStartup?.Checked == true)
            {
                using RegistryKey runKey = Registry.CurrentUser.CreateSubKey(RunKeyPath);
                runKey.SetValue(RunValueName, $"\"{appExe}\" --tray");

                Directory.CreateDirectory(SettingsDir);
                File.WriteAllText(
                    Path.Combine(SettingsDir, "settings.json"),
                    JsonSerializer.Serialize(new { InterceptCtrlV = true }));
            }

            SetStep("Registering in Windows Apps...", 92);
            using (RegistryKey uninstKey = Registry.CurrentUser.CreateSubKey(UninstallKeyPath))
            {
                uninstKey.SetValue("DisplayName", AppName);
                uninstKey.SetValue("DisplayVersion", AppVersion);
                uninstKey.SetValue("Publisher", "windows-new-face");
                uninstKey.SetValue("InstallLocation", installDir);
                uninstKey.SetValue("DisplayIcon", appExe);
                uninstKey.SetValue("UninstallString", $"\"{uninstallExe}\" --uninstall");
                uninstKey.SetValue("NoModify", 1, RegistryValueKind.DWord);
                uninstKey.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                uninstKey.SetValue("EstimatedSize", (int)(new FileInfo(appExe).Length / 1024 + 500), RegistryValueKind.DWord);
            }

            SetStep("Installation complete!", 100);

            if (_chkLaunch?.Checked == true)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = appExe,
                    Arguments = _chkStartup?.Checked == true ? "--tray" : "",
                    UseShellExecute = true
                });
            }

            MessageBox.Show(this,
                $"{AppName} has been installed successfully!\n\nYou can uninstall it anytime from Windows Settings → Apps → Installed apps.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            _btnPrimary.Enabled = true;
            _btnCancel.Enabled = true;
            SetStep("Installation failed.", 0);
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RunUninstall()
    {
        _btnPrimary.Enabled = false;
        _btnCancel.Enabled = false;

        try
        {
            string? installDir = null;
            using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(UninstallKeyPath, writable: false))
            {
                installDir = key?.GetValue("InstallLocation") as string;
            }
            installDir ??= Path.GetDirectoryName(Environment.ProcessPath) ?? DefaultInstallDir;

            SetStep("Stopping running instance...", 20);
            StopRunningApp();

            SetStep("Removing shortcuts...", 45);
            TryDeleteFile(DesktopShortcutPath);
            TryDeleteFile(StartMenuShortcutPath);
            TryDeleteFile(SendToShortcutPath);

            SetStep("Cleaning startup & app registry...", 70);
            using (RegistryKey? runKey = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true))
            {
                runKey?.DeleteValue(RunValueName, throwOnMissingValue: false);
            }
            Registry.CurrentUser.DeleteSubKeyTree(UninstallKeyPath, throwOnMissingSubKey: false);

            if (_chkRemoveSettings?.Checked == true && Directory.Exists(SettingsDir))
            {
                try { Directory.Delete(SettingsDir, recursive: true); } catch { /* ignore */ }
            }

            SetStep("Removing installed files...", 90);
            string appExe = Path.Combine(installDir, "Win95Copy.exe");
            TryDeleteFile(appExe);

            // Schedule cleanup of install folder after this Uninstall.exe exits
            if (Directory.Exists(installDir))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c ping -n 2 127.0.0.1 >nul & rmdir /s /q \"{installDir}\"",
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }

            SetStep("Uninstall complete!", 100);
            MessageBox.Show(this, $"{AppName} has been removed from your computer.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            _btnPrimary.Enabled = true;
            _btnCancel.Enabled = true;
            SetStep("Uninstall failed.", 0);
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetStep(string text, int percent)
    {
        _lblStatus.Text = text;
        _progress.Value = percent;
        Application.DoEvents();
    }

    private static void StopRunningApp()
    {
        foreach (var proc in Process.GetProcessesByName("Win95Copy"))
        {
            try
            {
                proc.Kill();
                proc.WaitForExit(3000);
            }
            catch { /* ignore */ }
            finally
            {
                proc.Dispose();
            }
        }
    }

    private static void ExtractEmbeddedZip(string resourceName, string outputDir)
    {
        var asm = Assembly.GetExecutingAssembly();
        using Stream? stream = asm.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' not found.");
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        archive.ExtractToDirectory(outputDir, overwriteFiles: true);
    }

    private static void CreateShortcut(string shortcutPath, string targetPath, string arguments, string description)
    {
        Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
        if (shellType is null) return;
        dynamic shell = Activator.CreateInstance(shellType)!;
        dynamic shortcut = shell.CreateShortcut(shortcutPath);
        shortcut.TargetPath = targetPath;
        shortcut.Arguments = arguments;
        shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
        shortcut.Description = description;
        shortcut.Save();
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch { /* ignore */ }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;

        Win95Theme.DrawRaisedBorder(g, new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), doubleBevel: true);

        var titleRect = new Rectangle(BorderWidth, BorderWidth, ClientSize.Width - BorderWidth * 2, TitleBarHeight);
        using var titleBrush = new SolidBrush(Win95Theme.TitleBarActive);
        g.FillRectangle(titleBrush, titleRect);

        using var titleFont = Win95Theme.CreateTitleFont();
        var textRect = new Rectangle(titleRect.Left + 4, titleRect.Top, titleRect.Width - 28, titleRect.Height);
        TextRenderer.DrawText(g, Text, titleFont, textRect, Win95Theme.TitleText,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _folderIcon.Dispose();
        }
        base.Dispose(disposing);
    }
}
