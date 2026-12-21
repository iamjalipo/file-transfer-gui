using System.Drawing;

namespace Win95Copy;

internal static class Win95Theme
{
    public static readonly Color Face = Color.FromArgb(192, 192, 192);
    public static readonly Color Highlight = Color.FromArgb(255, 255, 255);
    public static readonly Color Light = Color.FromArgb(223, 223, 223);
    public static readonly Color Shadow = Color.FromArgb(128, 128, 128);
    public static readonly Color DarkShadow = Color.FromArgb(0, 0, 0);
    public static readonly Color TitleBarActive = Color.FromArgb(0, 0, 128);
    public static readonly Color TitleBarInactive = Color.FromArgb(128, 128, 128);
    public static readonly Color TitleText = Color.FromArgb(255, 255, 255);
    public static readonly Color ProgressBlock = Color.FromArgb(0, 0, 128);
    public static readonly Color Text = Color.FromArgb(0, 0, 0);
    public static readonly Color WindowBg = Color.FromArgb(255, 255, 255);

    public static Font CreateUiFont(float size = 8.25f, FontStyle style = FontStyle.Regular)
    {
        try
        {
            return new Font("MS Sans Serif", size, style, GraphicsUnit.Point);
        }
        catch
        {
            return new Font("Tahoma", size, style, GraphicsUnit.Point);
        }
    }

    public static Font CreateTitleFont()
    {
        try
        {
            return new Font("MS Sans Serif", 8.5f, FontStyle.Bold, GraphicsUnit.Point);
        }
        catch
        {
            return new Font("Tahoma", 8.5f, FontStyle.Bold, GraphicsUnit.Point);
        }
    }

    public static void DrawRaisedBorder(Graphics g, Rectangle rect, bool doubleBevel = true)
    {
        int x1 = rect.Left;
        int y1 = rect.Top;
        int x2 = rect.Right - 1;
        int y2 = rect.Bottom - 1;

        using var lightPen = new Pen(doubleBevel ? Light : Highlight);
        using var whitePen = new Pen(Highlight);
        using var shadowPen = new Pen(Shadow);
        using var blackPen = new Pen(DarkShadow);

        if (doubleBevel)
        {
            // Outer bevel
            g.DrawLine(lightPen, x1, y1, x2 - 1, y1);
            g.DrawLine(lightPen, x1, y1, x1, y2 - 1);
            g.DrawLine(blackPen, x1, y2, x2, y2);
            g.DrawLine(blackPen, x2, y1, x2, y2);

            // Inner bevel
            g.DrawLine(whitePen, x1 + 1, y1 + 1, x2 - 2, y1 + 1);
            g.DrawLine(whitePen, x1 + 1, y1 + 1, x1 + 1, y2 - 2);
            g.DrawLine(shadowPen, x1 + 1, y2 - 1, x2 - 1, y2 - 1);
            g.DrawLine(shadowPen, x2 - 1, y1 + 1, x2 - 1, y2 - 1);
        }
        else
        {
            g.DrawLine(whitePen, x1, y1, x2 - 1, y1);
            g.DrawLine(whitePen, x1, y1, x1, y2 - 1);
            g.DrawLine(shadowPen, x1, y2, x2, y2);
            g.DrawLine(shadowPen, x2, y1, x2, y2);
        }
    }

    public static void DrawSunkenBorder(Graphics g, Rectangle rect, bool fillWhite = false)
    {
        int x1 = rect.Left;
        int y1 = rect.Top;
        int x2 = rect.Right - 1;
        int y2 = rect.Bottom - 1;

        if (fillWhite)
        {
            using var bg = new SolidBrush(WindowBg);
            g.FillRectangle(bg, rect);
        }

        using var shadowPen = new Pen(Shadow);
        using var blackPen = new Pen(DarkShadow);
        using var lightPen = new Pen(Light);
        using var whitePen = new Pen(Highlight);

        // Outer shadow (top-left)
        g.DrawLine(shadowPen, x1, y1, x2 - 1, y1);
        g.DrawLine(shadowPen, x1, y1, x1, y2 - 1);

        // Inner highlight (bottom-right)
        g.DrawLine(whitePen, x1, y2, x2, y2);
        g.DrawLine(whitePen, x2, y1, x2, y2);

        // Inner bevel
        g.DrawLine(blackPen, x1 + 1, y1 + 1, x2 - 2, y1 + 1);
        g.DrawLine(blackPen, x1 + 1, y1 + 1, x1 + 1, y2 - 2);
        g.DrawLine(lightPen, x1 + 1, y2 - 1, x2 - 1, y2 - 1);
        g.DrawLine(lightPen, x2 - 1, y1 + 1, x2 - 1, y2 - 1);
    }

    public static void DrawProgressTrackBorder(Graphics g, Rectangle rect)
    {
        int x1 = rect.Left;
        int y1 = rect.Top;
        int x2 = rect.Right - 1;
        int y2 = rect.Bottom - 1;

        using var shadowPen = new Pen(Shadow);
        using var whitePen = new Pen(Highlight);

        g.DrawLine(shadowPen, x1, y1, x2 - 1, y1);
        g.DrawLine(shadowPen, x1, y1, x1, y2 - 1);
        g.DrawLine(whitePen, x1, y2, x2, y2);
        g.DrawLine(whitePen, x2, y1, x2, y2);
    }

    public static void DrawCloseGlyph(Graphics g, Rectangle rect, bool pressed)
    {
        int offset = pressed ? 1 : 0;
        int cx = rect.Left + rect.Width / 2 + offset;
        int cy = rect.Top + rect.Height / 2 + offset;

        using var pen = new Pen(DarkShadow, 1f);
        // Classic crisp 8x7 double-pixel X glyph
        for (int i = -3; i <= 3; i++)
        {
            g.DrawLine(pen, cx + i, cy + i, cx + i + 1, cy + i);
            g.DrawLine(pen, cx - i, cy + i, cx - i + 1, cy + i);
        }
    }
}
