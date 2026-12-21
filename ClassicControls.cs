using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Win95Copy;

internal sealed class ClassicButton : Control
{
    private bool _pressed;
    private bool _hovered;

    public ClassicButton()
    {
        SetStyle(ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.StandardClick, true);
        BackColor = Win95Theme.Face;
        ForeColor = Win95Theme.Text;
        Font = Win95Theme.CreateUiFont(8.25f);
        Cursor = Cursors.Default;
        Size = new Size(75, 23);
        TabStop = true;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsCloseButton { get; set; }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && Enabled)
        {
            _pressed = true;
            Invalidate();
            Focus();
        }
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        bool wasPressed = _pressed;
        _pressed = false;
        Invalidate();
        base.OnMouseUp(e);
        if (wasPressed && _hovered && e.Button == MouseButtons.Left && Enabled)
        {
            // Base Control raises Click automatically via StandardClick
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Enter)
        {
            _pressed = true;
            Invalidate();
        }
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (_pressed && e.KeyCode is Keys.Space or Keys.Enter)
        {
            _pressed = false;
            Invalidate();
            OnClick(EventArgs.Empty);
        }
        base.OnKeyUp(e);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        Invalidate();
        base.OnGotFocus(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        Invalidate();
        base.OnLostFocus(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Win95Theme.Face);

        var rect = new Rectangle(0, 0, Width, Height);
        if (_pressed)
        {
            using var penShadow = new Pen(Win95Theme.Shadow);
            using var penBlack = new Pen(Win95Theme.DarkShadow);
            g.DrawRectangle(penBlack, 0, 0, Width - 1, Height - 1);
            g.DrawRectangle(penShadow, 1, 1, Width - 3, Height - 3);
        }
        else
        {
            // Authentic Windows 95 button bevel: white top/left, black bottom/right, dark gray inner bottom/right
            using var white = new Pen(Win95Theme.Highlight);
            using var light = new Pen(Win95Theme.Light);
            using var shadow = new Pen(Win95Theme.Shadow);
            using var black = new Pen(Win95Theme.DarkShadow);

            g.DrawLine(white, 0, 0, Width - 2, 0);
            g.DrawLine(white, 0, 0, 0, Height - 2);
            g.DrawLine(light, 1, 1, Width - 3, 1);
            g.DrawLine(light, 1, 1, 1, Height - 3);

            g.DrawLine(black, 0, Height - 1, Width - 1, Height - 1);
            g.DrawLine(black, Width - 1, 0, Width - 1, Height - 1);
            g.DrawLine(shadow, 1, Height - 2, Width - 2, Height - 2);
            g.DrawLine(shadow, Width - 2, 1, Width - 2, Height - 2);
        }

        if (IsCloseButton)
        {
            Win95Theme.DrawCloseGlyph(g, rect, _pressed);
            return;
        }

        var textRect = rect;
        if (_pressed)
        {
            textRect.Offset(1, 1);
        }

        Color textColor = Enabled ? ForeColor : Win95Theme.Shadow;
        if (!Enabled)
        {
            var shadowRect = textRect;
            shadowRect.Offset(1, 1);
            TextRenderer.DrawText(g, Text, Font, shadowRect, Win95Theme.Highlight,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        TextRenderer.DrawText(g, Text, Font, textRect, textColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        if (Focused && Enabled && !IsCloseButton)
        {
            var focusRect = new Rectangle(4, 4, Width - 9, Height - 9);
            if (_pressed) focusRect.Offset(1, 1);
            ControlPaint.DrawFocusRectangle(g, focusRect, Win95Theme.DarkShadow, Win95Theme.Face);
        }
    }
}

internal sealed class ClassicProgressBar : Control
{
    private int _value;
    private int _maximum = 100;

    public ClassicProgressBar()
    {
        SetStyle(ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Win95Theme.Face;
        Size = new Size(272, 16);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Minimum { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Maximum
    {
        get => _maximum;
        set
        {
            _maximum = Math.Max(1, value);
            if (_value > _maximum) _value = _maximum;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Value
    {
        get => _value;
        set
        {
            int clamped = Math.Clamp(value, Minimum, _maximum);
            if (_value != clamped)
            {
                _value = clamped;
                Invalidate();
            }
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Win95Theme.Face);

        var outer = new Rectangle(0, 0, Width, Height);
        Win95Theme.DrawProgressTrackBorder(g, outer);

        double ratio = _maximum <= Minimum
            ? 0
            : (double)(_value - Minimum) / (_maximum - Minimum);
        ratio = Math.Clamp(ratio, 0.0, 1.0);

        int innerLeft = 2;
        int innerTop = 2;
        int innerWidth = Math.Max(0, Width - 4);
        int innerHeight = Math.Max(0, Height - 4);

        const int blockWidth = 8;
        const int blockGap = 2;
        int step = blockWidth + blockGap;

        int fillWidth = (int)Math.Round(innerWidth * ratio);
        using var blockBrush = new SolidBrush(Win95Theme.ProgressBlock);

        int x = innerLeft;
        while (x < innerLeft + fillWidth)
        {
            int w = Math.Min(blockWidth, innerLeft + innerWidth - x);
            if (w <= 0) break;
            // Draw full discrete blocks once we pass half a block, matching classic Win95 feel
            if (x + w > innerLeft + fillWidth && (innerLeft + fillWidth - x) < blockWidth / 2)
                break;
            g.FillRectangle(blockBrush, x, innerTop, w, innerHeight);
            x += step;
        }
    }
}
