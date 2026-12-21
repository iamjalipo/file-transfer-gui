using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Win95Copy;

internal enum TransferMode
{
    Copy,
    Move
}

internal sealed class CopyProgressForm : Form
{
    private const int TitleBarHeight = 19;
    private const int BorderWidth = 3;

    private readonly ClassicButton _btnClose;
    private readonly ClassicFolderAnimation _animation;
    private readonly Label _lblFileName;
    private readonly Label _lblFromTo;
    private readonly ClassicProgressBar _progressBar;
    private readonly ClassicButton _btnCancel;

    private readonly bool _demoMode;
    private readonly TransferMode _mode;
    private readonly string[] _sources;
    private readonly string _destination;
    private readonly CancellationTokenSource _cts = new();

    private System.Windows.Forms.Timer? _demoTimer;
    private int _demoProgress = 18;
    private bool _transferFinished;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, int wParam, int lParam);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;

    public CopyProgressForm(TransferMode mode, string[] sources, string destination, bool demoMode = false)
    {
        _mode = mode;
        _sources = sources;
        _destination = destination;
        _demoMode = demoMode;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Win95Theme.Face;
        ForeColor = Win95Theme.Text;
        Font = Win95Theme.CreateUiFont(8.25f);
        ClientSize = new Size(376, 174);
        Text = mode == TransferMode.Copy ? "Copying..." : "Moving...";
        KeyPreview = true;
        ShowInTaskbar = true;

        _btnClose = new ClassicButton
        {
            IsCloseButton = true,
            Size = new Size(16, 14),
            Location = new Point(ClientSize.Width - BorderWidth - 18, BorderWidth + 2),
            TabStop = false
        };
        _btnClose.Click += (_, _) => RequestCancel();
        Controls.Add(_btnClose);

        _animation = new ClassicFolderAnimation
        {
            Location = new Point(10, TitleBarHeight + BorderWidth + 3),
            Size = new Size(350, 70)
        };
        Controls.Add(_animation);

        _lblFileName = new Label
        {
            Location = new Point(16, TitleBarHeight + BorderWidth + 76),
            Size = new Size(344, 15),
            BackColor = Win95Theme.Face,
            ForeColor = Win95Theme.Text,
            AutoEllipsis = true,
            Text = demoMode ? "Pupil.plist" : "Preparing..."
        };
        Controls.Add(_lblFileName);

        _lblFromTo = new Label
        {
            Location = new Point(16, TitleBarHeight + BorderWidth + 93),
            Size = new Size(344, 15),
            BackColor = Win95Theme.Face,
            ForeColor = Win95Theme.Text,
            AutoEllipsis = true,
            Text = demoMode ? "From 'powergrade.eomodeld' to 'powergrade.eomodeld'" : ""
        };
        Controls.Add(_lblFromTo);

        _progressBar = new ClassicProgressBar
        {
            Location = new Point(16, TitleBarHeight + BorderWidth + 117),
            Size = new Size(266, 17),
            Value = demoMode ? 18 : 0
        };
        Controls.Add(_progressBar);

        _btnCancel = new ClassicButton
        {
            Text = "Cancel",
            Location = new Point(290, TitleBarHeight + BorderWidth + 114),
            Size = new Size(72, 23)
        };
        _btnCancel.Click += (_, _) => RequestCancel();
        Controls.Add(_btnCancel);

        MouseDown += OnTitleBarMouseDown;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                RequestCancel();
            }
        };

        Shown += OnFormShown;
    }

    private void OnTitleBarMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && e.Y <= BorderWidth + TitleBarHeight)
        {
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }
    }

    private async void OnFormShown(object? sender, EventArgs e)
    {
        if (_demoMode)
        {
            _demoTimer = new System.Windows.Forms.Timer { Interval = 160 };
            _demoTimer.Tick += (_, _) =>
            {
                _demoProgress += 2;
                if (_demoProgress > 100) _demoProgress = 8;
                _progressBar.Value = _demoProgress;
            };
            _demoTimer.Start();
            return;
        }

        try
        {
            var engine = new FileTransferEngine(
                _mode,
                _sources,
                _destination,
                UpdateProgress,
                PromptOverwrite);

            await engine.RunAsync(_cts.Token);
            _transferFinished = true;
            _animation.IsPlaying = false;
            _progressBar.Value = 100;
            Close();
        }
        catch (OperationCanceledException)
        {
            _transferFinished = true;
            _animation.IsPlaying = false;
            Close();
        }
        catch (Exception ex)
        {
            _transferFinished = true;
            _animation.IsPlaying = false;
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private void UpdateProgress(TransferProgress progress)
    {
        if (IsDisposed || !IsHandleCreated) return;
        BeginInvoke(() =>
        {
            if (IsDisposed) return;
            _lblFileName.Text = progress.CurrentFileName;
            _lblFromTo.Text = $"From '{progress.SourceLabel}' to '{progress.DestLabel}'";
            _progressBar.Value = progress.Percent;
        });
    }

    private OverwriteChoice PromptOverwrite(string fileName, string destinationPath)
    {
        var result = OverwriteChoice.Cancel;
        Invoke(() =>
        {
            using var dlg = new ClassicOverwriteDialog(fileName, destinationPath);
            dlg.ShowDialog(this);
            result = dlg.Choice;
        });
        return result;
    }

    private void RequestCancel()
    {
        if (_demoMode)
        {
            _demoTimer?.Stop();
            Close();
            return;
        }

        if (!_transferFinished)
        {
            _btnCancel.Enabled = false;
            _lblFileName.Text = "Canceling...";
            _cts.Cancel();
        }
        else
        {
            Close();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _demoTimer?.Stop();
        _demoTimer?.Dispose();
        if (!_demoMode && !_transferFinished)
        {
            _cts.Cancel();
        }
        base.OnFormClosing(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;

        // Outer classic 3D beveled frame
        Win95Theme.DrawRaisedBorder(g, new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), doubleBevel: true);

        // Navy blue active title bar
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
            _cts.Dispose();
            _demoTimer?.Dispose();
        }
        base.Dispose(disposing);
    }
}
