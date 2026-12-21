using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Win95Copy;

internal sealed class ClassicOverwriteDialog : Form
{
    private const int TitleBarHeight = 19;
    private const int BorderWidth = 3;

    public OverwriteChoice Choice { get; private set; } = OverwriteChoice.Cancel;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, int wParam, int lParam);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;

    public ClassicOverwriteDialog(string fileName, string destinationPath)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Win95Theme.Face;
        ForeColor = Win95Theme.Text;
        Font = Win95Theme.CreateUiFont(8.25f);
        ClientSize = new Size(376, 138);
        Text = "Confirm File Replace";

        var closeBtn = new ClassicButton
        {
            IsCloseButton = true,
            Size = new Size(16, 14),
            Location = new Point(ClientSize.Width - BorderWidth - 18, BorderWidth + 2),
            TabStop = false
        };
        closeBtn.Click += (_, _) =>
        {
            Choice = OverwriteChoice.Cancel;
            Close();
        };
        Controls.Add(closeBtn);

        var lblMessage = new Label
        {
            Location = new Point(16, TitleBarHeight + BorderWidth + 14),
            Size = new Size(344, 52),
            BackColor = Win95Theme.Face,
            ForeColor = Win95Theme.Text,
            Text = $"The destination folder already contains a file named '{fileName}'.\n\nWould you like to replace it?\n({destinationPath})",
            AutoEllipsis = true
        };
        Controls.Add(lblMessage);

        int btnY = TitleBarHeight + BorderWidth + 78;
        AddButton("Yes", 16, btnY, OverwriteChoice.Yes);
        AddButton("Yes to All", 96, btnY, OverwriteChoice.YesToAll);
        AddButton("No", 176, btnY, OverwriteChoice.No);
        AddButton("Cancel", 256, btnY, OverwriteChoice.Cancel);

        MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && e.Y <= BorderWidth + TitleBarHeight)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        };
    }

    private void AddButton(string text, int x, int y, OverwriteChoice choice)
    {
        var btn = new ClassicButton
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(74, 23)
        };
        btn.Click += (_, _) =>
        {
            Choice = choice;
            Close();
        };
        Controls.Add(btn);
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
