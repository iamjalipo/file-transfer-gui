using System.Drawing;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Win95Copy;

internal sealed class LauncherForm : Form
{
    private const int TitleBarHeight = 19;
    private const int BorderWidth = 3;
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValueName = "Win95Copy";

    private readonly ListBox _lstSources;
    private readonly TextBox _txtDest;
    private readonly RadioButton _radCopy;
    private readonly RadioButton _radMove;
    private readonly CheckBox _chkIntercept;
    private readonly CheckBox _chkStartup;
    private readonly ClassicButton _btnSendTo;

    private readonly NotifyIcon _trayIcon;
    private readonly Icon _folderIcon;
    private readonly ToolStripMenuItem _menuIntercept;
    private readonly ToolStripMenuItem _menuStartup;
    private readonly ExplorerPasteInterceptor _interceptor;

    private readonly bool _startInTray;
    private bool _allowExit;
    private bool _initializing;

    private static string SettingsPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Win95Copy", "settings.json");

    private sealed class AppSettings
    {
        public bool InterceptCtrlV { get; set; }
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, int wParam, int lParam);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;

    public LauncherForm(bool startInTray = false)
    {
        _startInTray = startInTray;
        _folderIcon = ClassicIconFactory.CreateFolderIcon();
        Icon = _folderIcon;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Win95Theme.Face;
        ForeColor = Win95Theme.Text;
        Font = Win95Theme.CreateUiFont(8.25f);
        ClientSize = new Size(444, 326);
        Text = "Win95 Classic File Transfer";
        AllowDrop = true;

        var closeBtn = new ClassicButton
        {
            IsCloseButton = true,
            Size = new Size(16, 14),
            Location = new Point(ClientSize.Width - BorderWidth - 18, BorderWidth + 2),
            TabStop = false
        };
        closeBtn.Click += (_, _) =>
        {
            if (_interceptor?.IsEnabled == true)
            {
                HideToTray(showTip: true);
            }
            else
            {
                _allowExit = true;
                Close();
            }
        };
        Controls.Add(closeBtn);

        int top = TitleBarHeight + BorderWidth + 12;

        var lblSrc = new Label
        {
            Text = "Files / Folders (Drag & Drop here):",
            UseMnemonic = false,
            Location = new Point(14, top),
            Size = new Size(260, 15),
            BackColor = Win95Theme.Face
        };
        Controls.Add(lblSrc);

        _lstSources = new ListBox
        {
            Location = new Point(14, top + 18),
            Size = new Size(328, 108),
            BorderStyle = BorderStyle.Fixed3D,
            BackColor = Color.White,
            ForeColor = Color.Black,
            AllowDrop = true,
            HorizontalScrollbar = true
        };
        _lstSources.DragEnter += OnDragEnterFiles;
        _lstSources.DragDrop += OnDragDropFiles;
        Controls.Add(_lstSources);

        var btnAddFiles = new ClassicButton
        {
            Text = "Add Files...",
            Location = new Point(350, top + 18),
            Size = new Size(80, 23)
        };
        btnAddFiles.Click += (_, _) => AddFiles();
        Controls.Add(btnAddFiles);

        var btnAddFolder = new ClassicButton
        {
            Text = "Add Folder...",
            Location = new Point(350, top + 46),
            Size = new Size(80, 23)
        };
        btnAddFolder.Click += (_, _) => AddFolder();
        Controls.Add(btnAddFolder);

        var btnClear = new ClassicButton
        {
            Text = "Clear",
            Location = new Point(350, top + 74),
            Size = new Size(80, 23)
        };
        btnClear.Click += (_, _) => _lstSources.Items.Clear();
        Controls.Add(btnClear);

        var lblDest = new Label
        {
            Text = "Destination folder:",
            Location = new Point(14, top + 136),
            Size = new Size(200, 15),
            BackColor = Win95Theme.Face
        };
        Controls.Add(lblDest);

        _txtDest = new TextBox
        {
            Location = new Point(14, top + 154),
            Size = new Size(328, 21),
            BorderStyle = BorderStyle.Fixed3D,
            BackColor = Color.White,
            ForeColor = Color.Black
        };
        Controls.Add(_txtDest);

        var btnBrowseDest = new ClassicButton
        {
            Text = "Browse...",
            Location = new Point(350, top + 152),
            Size = new Size(80, 23)
        };
        btnBrowseDest.Click += (_, _) => BrowseDestination();
        Controls.Add(btnBrowseDest);

        _radCopy = new RadioButton
        {
            Text = "Copy",
            Checked = true,
            Location = new Point(16, top + 184),
            Size = new Size(64, 20),
            BackColor = Win95Theme.Face
        };
        Controls.Add(_radCopy);

        _radMove = new RadioButton
        {
            Text = "Move",
            Location = new Point(84, top + 184),
            Size = new Size(64, 20),
            BackColor = Win95Theme.Face
        };
        Controls.Add(_radMove);

        _chkIntercept = new CheckBox
        {
            Text = "Use for Explorer Ctrl+V (runs safely in tray)",
            Location = new Point(16, top + 208),
            Size = new Size(280, 20),
            BackColor = Win95Theme.Face
        };
        _chkIntercept.CheckedChanged += (_, _) => SetInterceptEnabled(_chkIntercept.Checked);
        Controls.Add(_chkIntercept);

        _chkStartup = new CheckBox
        {
            Text = "Start with Windows",
            Location = new Point(16, top + 230),
            Size = new Size(200, 20),
            BackColor = Win95Theme.Face,
            Checked = IsStartupEnabled()
        };
        _chkStartup.CheckedChanged += (_, _) => SetStartupEnabled(_chkStartup.Checked);
        Controls.Add(_chkStartup);

        var btnPreview = new ClassicButton
        {
            Text = "Preview",
            Location = new Point(262, top + 258),
            Size = new Size(80, 24)
        };
        btnPreview.Click += (_, _) => ShowDemo();
        Controls.Add(btnPreview);

        var btnStart = new ClassicButton
        {
            Text = "Start",
            Location = new Point(350, top + 258),
            Size = new Size(80, 24)
        };
        btnStart.Click += (_, _) => StartTransfer();
        Controls.Add(btnStart);

        _btnSendTo = new ClassicButton
        {
            Text = IsSendToInstalled() ? "Remove 'Send to'" : "Add to 'Send to'",
            Location = new Point(14, top + 258),
            Size = new Size(124, 24)
        };
        _btnSendTo.Click += (_, _) => ToggleSendToShortcut();
        Controls.Add(_btnSendTo);

        // System tray menu & icon
        var menu = new ContextMenuStrip();
        _menuIntercept = new ToolStripMenuItem("Intercept Explorer Ctrl+V")
        {
            CheckOnClick = false
        };
        _menuIntercept.Click += (_, _) => SetInterceptEnabled(_interceptor?.IsEnabled != true);

        _menuStartup = new ToolStripMenuItem("Start with Windows")
        {
            Checked = IsStartupEnabled()
        };
        _menuStartup.Click += (_, _) => SetStartupEnabled(!IsStartupEnabled());

        var menuOpen = new ToolStripMenuItem("Open Win95 Copy...");
        menuOpen.Click += (_, _) => ShowFromTray();

        var menuPreview = new ToolStripMenuItem("Preview Copying Dialog");
        menuPreview.Click += (_, _) => ShowDemo();

        var menuExit = new ToolStripMenuItem("Exit");
        menuExit.Click += (_, _) =>
        {
            _allowExit = true;
            Close();
        };

        menu.Items.Add(_menuIntercept);
        menu.Items.Add(_menuStartup);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(menuOpen);
        menu.Items.Add(menuPreview);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(menuExit);

        _trayIcon = new NotifyIcon
        {
            Icon = _folderIcon,
            Text = "Win95 Classic File Transfer",
            ContextMenuStrip = menu,
            Visible = true
        };
        _trayIcon.DoubleClick += (_, _) => ShowFromTray();

        _interceptor = new ExplorerPasteInterceptor(this, OnExplorerPasteDetected);

        DragEnter += OnDragEnterFiles;
        DragDrop += OnDragDropFiles;
        MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && e.Y <= BorderWidth + TitleBarHeight)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        };

        _initializing = true;
        bool shouldIntercept = _startInTray || LoadSettings().InterceptCtrlV;
        SetInterceptEnabled(shouldIntercept);
        _initializing = false;

        if (_startInTray)
        {
            WindowState = FormWindowState.Minimized;
            ShowInTaskbar = false;
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_startInTray)
        {
            Hide();
        }
    }

    private void OnExplorerPasteDetected(PasteRequest req)
    {
        if (IsDisposed) return;
        var form = new CopyProgressForm(req.Mode, req.Sources, req.Destination);
        form.Show();
    }

    private void SetInterceptEnabled(bool enabled)
    {
        if (enabled)
        {
            _interceptor.Enable();
        }
        else
        {
            _interceptor.Disable();
        }

        if (_chkIntercept.Checked != _interceptor.IsEnabled)
        {
            _chkIntercept.Checked = _interceptor.IsEnabled;
        }
        _menuIntercept.Checked = _interceptor.IsEnabled;
        _trayIcon.Text = _interceptor.IsEnabled
            ? "Win95 Copy (Ctrl+V Active)"
            : "Win95 Copy (Paused)";

        if (!_initializing)
        {
            SaveSettings(new AppSettings { InterceptCtrlV = _interceptor.IsEnabled });
        }
    }

    private static AppSettings LoadSettings()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                string json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch
        {
            // Ignore corrupted/missing settings file and fall back to defaults
        }
        return new AppSettings();
    }

    private static void SaveSettings(AppSettings settings)
    {
        try
        {
            string? dir = Path.GetDirectoryName(SettingsPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }
            string json = JsonSerializer.Serialize(settings);
            File.WriteAllText(SettingsPath, json);
        }
        catch
        {
            // Ignore non-critical settings write errors
        }
    }

    private void HideToTray(bool showTip)
    {
        ShowInTaskbar = false;
        Hide();
        if (showTip)
        {
            _trayIcon.ShowBalloonTip(
                2000,
                "Win95 Copy is running",
                "Ctrl+V in File Explorer will open the classic Windows 95 dialog.",
                ToolTipIcon.Info);
        }
    }

    private void ShowFromTray()
    {
        ShowInTaskbar = true;
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void ShowDemo()
    {
        using var demo = new CopyProgressForm(TransferMode.Copy, [], "", demoMode: true);
        demo.ShowDialog(this.Visible ? this : null);
    }

    private static bool IsStartupEnabled()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        return key?.GetValue(RunValueName) is string val && !string.IsNullOrWhiteSpace(val);
    }

    private void SetStartupEnabled(bool enabled)
    {
        try
        {
            using RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKeyPath);
            if (enabled)
            {
                string exePath = Environment.ProcessPath ?? Application.ExecutablePath;
                key.SetValue(RunValueName, $"\"{exePath}\" --tray");
            }
            else
            {
                key.DeleteValue(RunValueName, throwOnMissingValue: false);
            }

            bool current = IsStartupEnabled();
            if (_chkStartup.Checked != current) _chkStartup.Checked = current;
            _menuStartup.Checked = current;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Could not update startup setting: {ex.Message}", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string GetSendToShortcutPath()
    {
        string sendTo = Environment.GetFolderPath(Environment.SpecialFolder.SendTo);
        return Path.Combine(sendTo, "Win95 Copy.lnk");
    }

    private static bool IsSendToInstalled() => File.Exists(GetSendToShortcutPath());

    private void ToggleSendToShortcut()
    {
        string shortcutPath = GetSendToShortcutPath();
        try
        {
            if (File.Exists(shortcutPath))
            {
                File.Delete(shortcutPath);
                MessageBox.Show(this, "Removed 'Win95 Copy' from Windows Send to menu.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string exePath = Environment.ProcessPath ?? Application.ExecutablePath;
                CreateShortcut(shortcutPath, exePath, "--sendto");
                MessageBox.Show(this,
                    "Added 'Win95 Copy' to Windows Send to menu!\n\nRight-click any file or folder in Explorer → Send to → Win95 Copy.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            _btnSendTo.Text = IsSendToInstalled() ? "Remove 'Send to'" : "Add to 'Send to'";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Could not update shortcut: {ex.Message}", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void CreateShortcut(string shortcutPath, string targetPath, string arguments)
    {
        Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
        if (shellType is null)
        {
            throw new InvalidOperationException("WScript.Shell is not available.");
        }
        dynamic shell = Activator.CreateInstance(shellType)!;
        dynamic shortcut = shell.CreateShortcut(shortcutPath);
        shortcut.TargetPath = targetPath;
        shortcut.Arguments = arguments;
        shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
        shortcut.Description = "Copy files with the classic Windows 95 dialog";
        shortcut.Save();
    }

    private void OnDragEnterFiles(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private void OnDragDropFiles(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files)
        {
            foreach (string f in files)
            {
                if (!_lstSources.Items.Contains(f))
                {
                    _lstSources.Items.Add(f);
                }
            }
        }
    }

    private void AddFiles()
    {
        using var dlg = new OpenFileDialog { Multiselect = true, Title = "Select files to transfer" };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            foreach (string f in dlg.FileNames)
            {
                if (!_lstSources.Items.Contains(f)) _lstSources.Items.Add(f);
            }
        }
    }

    private void AddFolder()
    {
        using var dlg = new FolderBrowserDialog { Description = "Select folder to transfer" };
        if (dlg.ShowDialog(this) == DialogResult.OK && !_lstSources.Items.Contains(dlg.SelectedPath))
        {
            _lstSources.Items.Add(dlg.SelectedPath);
        }
    }

    private void BrowseDestination()
    {
        using var dlg = new FolderBrowserDialog { Description = "Select destination folder" };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            _txtDest.Text = dlg.SelectedPath;
        }
    }

    private void StartTransfer()
    {
        if (_lstSources.Items.Count == 0)
        {
            if (_interceptor.IsEnabled)
            {
                HideToTray(showTip: true);
                return;
            }

            MessageBox.Show(this, "Please add at least one file or folder.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string dest = _txtDest.Text.Trim();
        if (string.IsNullOrEmpty(dest))
        {
            MessageBox.Show(this, "Please choose a destination folder.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string[] sources = _lstSources.Items.Cast<string>().ToArray();
        TransferMode mode = _radMove.Checked ? TransferMode.Move : TransferMode.Copy;

        using var progress = new CopyProgressForm(mode, sources, dest);
        progress.ShowDialog(this);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_allowExit && e.CloseReason == CloseReason.UserClosing && _interceptor.IsEnabled)
        {
            e.Cancel = true;
            HideToTray(showTip: false);
            return;
        }

        _interceptor.Dispose();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        _folderIcon.Dispose();
        base.OnFormClosing(e);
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
}
