using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Win95Copy;

internal static class ClassicIconFactory
{
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(nint hIcon);

    public static Icon CreateFolderIcon()
    {
        using var bmp = new Bitmap(16, 16);
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.None;
            g.Clear(Color.Transparent);

            Point[] back =
            [
                new(1, 3), new(1, 2), new(2, 1), new(6, 1),
                new(7, 3), new(14, 3), new(14, 13), new(1, 13)
            ];
            using var backBrush = new SolidBrush(Color.FromArgb(255, 255, 160));
            using var shadowBrush = new SolidBrush(Color.FromArgb(192, 192, 96));
            using var frontBrush = new SolidBrush(Color.FromArgb(255, 255, 128));
            using var hiPen = new Pen(Color.FromArgb(255, 255, 224));
            using var midPen = new Pen(Color.FromArgb(128, 128, 64));
            using var darkPen = new Pen(Color.Black);

            g.FillPolygon(backBrush, back);
            g.FillRectangle(shadowBrush, 2, 4, 11, 8);
            g.DrawPolygon(midPen, back);

            Point[] front =
            [
                new(0, 6), new(13, 6), new(15, 13), new(2, 13)
            ];
            g.FillPolygon(frontBrush, front);
            g.DrawLine(hiPen, 1, 7, 12, 7);
            g.DrawLine(darkPen, 13, 6, 15, 13);
            g.DrawLine(darkPen, 2, 13, 15, 13);
            g.DrawLine(midPen, 0, 6, 13, 6);
            g.DrawLine(midPen, 0, 6, 2, 13);
        }

        nint hIcon = bmp.GetHicon();
        try
        {
            using Icon temp = Icon.FromHandle(hIcon);
            return (Icon)temp.Clone();
        }
        finally
        {
            DestroyIcon(hIcon);
        }
    }
}
