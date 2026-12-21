using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Win95Copy;

internal sealed class ClassicFolderAnimation : Control
{
    private enum ThrowOutcome
    {
        Hit,
        Overshoot,
        Short
    }

    private sealed class FlyingEggplant
    {
        public float Progress { get; set; }
        public float Speed { get; init; }
        public float StartOffset { get; set; } // negative = waiting to launch
        public float ArcHeight { get; init; }
        public float SpinSpeed { get; init; }  // degrees per full throw (signed)
        public ThrowOutcome Outcome { get; init; }
        public float StartX { get; init; }
        public float EndX { get; init; }
        public float BaseY { get; init; }
    }

    private readonly System.Windows.Forms.Timer _timer;
    private readonly Random _rng = new();
    private readonly List<FlyingEggplant> _eggplants = [];
    private int _ticksUntilNextWave;
    private bool _isPlaying = true;

    public ClassicFolderAnimation()
    {
        SetStyle(ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);

        BackColor = Win95Theme.Face;
        Size = new Size(340, 70);

        SpawnWave();

        _timer = new System.Windows.Forms.Timer { Interval = 33 };
        _timer.Tick += (_, _) =>
        {
            if (!_isPlaying) return;
            UpdateEggplants();
            Invalidate();
        };
        _timer.Start();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsPlaying
    {
        get => _isPlaying;
        set
        {
            _isPlaying = value;
            if (!_isPlaying)
            {
                Invalidate();
            }
        }
    }

    private void UpdateEggplants()
    {
        for (int i = _eggplants.Count - 1; i >= 0; i--)
        {
            var e = _eggplants[i];
            if (e.StartOffset < 0f)
            {
                e.StartOffset += 0.033f;
                continue;
            }

            e.Progress += e.Speed;
            if (e.Progress >= 1f)
            {
                _eggplants.RemoveAt(i);
            }
        }

        _ticksUntilNextWave--;
        if (_ticksUntilNextWave <= 0 || _eggplants.Count == 0)
        {
            SpawnWave();
        }
    }

    private void SpawnWave()
    {
        var leftBasketPos = new Point(14, 34);
        var rightBasketPos = new Point(236, 34);

        // Randomly toss 1 or 2 eggplants
        int count = _rng.Next(2) == 0 ? 1 : 2;
        for (int i = 0; i < count; i++)
        {
            // ~65% clean hit in center of basket, ~18% overshoot past right edge, ~17% short airball
            int roll = _rng.Next(100);
            ThrowOutcome outcome = roll switch
            {
                < 65 => ThrowOutcome.Hit,
                < 83 => ThrowOutcome.Overshoot,
                _ => ThrowOutcome.Short
            };

            float startX = leftBasketPos.X + 18f;
            float endX = outcome switch
            {
                ThrowOutcome.Hit => rightBasketPos.X + 18f,
                ThrowOutcome.Overshoot => rightBasketPos.X + 95f + _rng.Next(30),
                _ => leftBasketPos.X + 95f + _rng.Next(65)
            };

            float arcHeight = outcome switch
            {
                ThrowOutcome.Hit => 26f + (float)(_rng.NextDouble() * 6.0),
                ThrowOutcome.Overshoot => 28f + (float)(_rng.NextDouble() * 8.0),
                _ => 14f + (float)(_rng.NextDouble() * 7.0)
            };

            float spinDir = _rng.Next(2) == 0 ? 1f : -1f;
            float spinSpeed = spinDir * (360f + _rng.Next(180));

            _eggplants.Add(new FlyingEggplant
            {
                Progress = 0f,
                Speed = 0.020f + (float)(_rng.NextDouble() * 0.008),
                StartOffset = i == 0 ? 0f : -(0.18f + (float)(_rng.NextDouble() * 0.22)),
                ArcHeight = arcHeight,
                SpinSpeed = spinSpeed,
                Outcome = outcome,
                StartX = startX,
                EndX = endX,
                BaseY = leftBasketPos.Y + 11f
            });
        }

        // Next wave in ~1.2s to 2.0s
        _ticksUntilNextWave = _rng.Next(36, 62);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.None;
        g.PixelOffsetMode = PixelOffsetMode.None;
        g.Clear(Win95Theme.Face);

        var leftBasketPos = new Point(14, 34);
        var rightBasketPos = new Point(236, 34);

        // Draw back layers (handles and dark insides) of both wicker fruit baskets
        DrawBasketBack(g, leftBasketPos.X, leftBasketPos.Y);
        DrawBasketBack(g, rightBasketPos.X, rightBasketPos.Y);

        // Colorful fruits peeking out of the source basket
        DrawSourceFruits(g, leftBasketPos.X, leftBasketPos.Y);

        // Draw active flying eggplants
        if (_isPlaying)
        {
            foreach (var egg in _eggplants)
            {
                if (egg.StartOffset < 0f) continue;
                DrawFlyingEggplant(g, egg);
            }
        }

        // Draw woven front walls on top so hits emerge from inside and land inside
        DrawBasketFront(g, leftBasketPos.X, leftBasketPos.Y);
        DrawBasketFront(g, rightBasketPos.X, rightBasketPos.Y);
    }

    private static void DrawBasketBack(Graphics g, int x, int y)
    {
        using var handlePen = new Pen(Color.FromArgb(148, 92, 42), 3f);
        using var handleHi = new Pen(Color.FromArgb(204, 146, 82), 1f);
        using var innerBrush = new SolidBrush(Color.FromArgb(88, 52, 22));
        using var rimOutline = new Pen(Color.Black, 1f);

        g.DrawArc(handlePen, x + 5, y - 9, 26, 28, 180, 180);
        g.DrawArc(handleHi, x + 6, y - 8, 24, 26, 195, 150);

        g.FillEllipse(innerBrush, x + 1, y + 6, 34, 10);
        g.DrawEllipse(rimOutline, x + 1, y + 6, 34, 10);
    }

    private static void DrawBasketFront(Graphics g, int x, int y)
    {
        Point[] body =
        [
            new(x + 1, y + 11),
            new(x + 35, y + 11),
            new(x + 29, y + 30),
            new(x + 7, y + 30)
        ];

        using var wickerBase = new SolidBrush(Color.FromArgb(196, 134, 68));
        using var wickerDark = new Pen(Color.FromArgb(128, 76, 30), 1f);
        using var wickerLight = new Pen(Color.FromArgb(230, 178, 106), 1f);
        using var rimBrush = new SolidBrush(Color.FromArgb(216, 156, 86));
        using var outline = new Pen(Color.Black, 1f);

        g.FillPolygon(wickerBase, body);

        g.DrawLine(wickerDark, x + 3, y + 16, x + 33, y + 16);
        g.DrawLine(wickerLight, x + 3, y + 17, x + 33, y + 17);
        g.DrawLine(wickerDark, x + 5, y + 21, x + 31, y + 21);
        g.DrawLine(wickerLight, x + 5, y + 22, x + 31, y + 22);
        g.DrawLine(wickerDark, x + 6, y + 26, x + 30, y + 26);

        g.DrawLine(wickerDark, x + 9, y + 12, x + 12, y + 29);
        g.DrawLine(wickerDark, x + 15, y + 12, x + 16, y + 29);
        g.DrawLine(wickerDark, x + 21, y + 12, x + 20, y + 29);
        g.DrawLine(wickerDark, x + 27, y + 12, x + 24, y + 29);

        g.DrawPolygon(outline, body);

        g.FillRectangle(rimBrush, x + 0, y + 9, 36, 4);
        g.DrawLine(wickerLight, x + 1, y + 10, x + 34, y + 10);
        g.DrawRectangle(outline, x + 0, y + 9, 36, 4);
    }

    private static void DrawSourceFruits(Graphics g, int x, int y)
    {
        using var outline = new Pen(Color.Black, 1f);

        using var appleBrush = new SolidBrush(Color.FromArgb(220, 44, 44));
        using var appleHi = new SolidBrush(Color.FromArgb(255, 130, 130));
        g.FillEllipse(appleBrush, x + 4, y + 1, 11, 11);
        g.FillEllipse(appleHi, x + 6, y + 3, 3, 4);
        g.DrawEllipse(outline, x + 4, y + 1, 11, 11);

        using var orangeBrush = new SolidBrush(Color.FromArgb(245, 152, 24));
        using var orangeHi = new SolidBrush(Color.FromArgb(255, 210, 110));
        g.FillEllipse(orangeBrush, x + 13, y + 0, 11, 11);
        g.FillEllipse(orangeHi, x + 15, y + 2, 3, 3);
        g.DrawEllipse(outline, x + 13, y + 0, 11, 11);

        using var leafBrush = new SolidBrush(Color.FromArgb(56, 176, 48));
        Point[] leaf = [new(x + 9, y + 2), new(x + 12, y - 3), new(x + 16, y + 0), new(x + 12, y + 3)];
        g.FillPolygon(leafBrush, leaf);
        g.DrawPolygon(outline, leaf);

        using var eggBrush = new SolidBrush(Color.FromArgb(106, 36, 138));
        using var eggHi = new SolidBrush(Color.FromArgb(178, 108, 212));
        g.FillEllipse(eggBrush, x + 21, y + 2, 10, 11);
        g.FillEllipse(eggHi, x + 23, y + 4, 2, 4);
        g.DrawEllipse(outline, x + 21, y + 2, 10, 11);
    }

    private static void DrawFlyingEggplant(Graphics g, FlyingEggplant egg)
    {
        float t = Math.Clamp(egg.Progress, 0f, 1f);
        float x = egg.StartX + (egg.EndX - egg.StartX) * t;
        float y;

        switch (egg.Outcome)
        {
            case ThrowOutcome.Hit:
            {
                float arc = (float)Math.Pow(Math.Sin(t * Math.PI), 0.75);
                y = egg.BaseY - arc * egg.ArcHeight;
                break;
            }
            case ThrowOutcome.Overshoot:
            {
                // Flies way over the right basket and keeps going off the edge
                float arc = (float)Math.Sin(Math.Min(t * 1.15f, 1f) * Math.PI);
                y = egg.BaseY - arc * egg.ArcHeight;
                break;
            }
            default: // ThrowOutcome.Short — drops short and falls downward off-screen
            {
                float arc = (float)Math.Sin(t * Math.PI);
                float extraDrop = t > 0.55f ? (t - 0.55f) * (t - 0.55f) * 190f : 0f;
                y = egg.BaseY - arc * egg.ArcHeight + extraDrop;
                break;
            }
        }

        float angle = t * egg.SpinSpeed;

        GraphicsState state = g.Save();
        g.TranslateTransform(x, y);
        g.RotateTransform(angle);

        using var bodyBrush = new SolidBrush(Color.FromArgb(106, 36, 138));
        using var shadeBrush = new SolidBrush(Color.FromArgb(66, 18, 92));
        using var shineBrush = new SolidBrush(Color.FromArgb(178, 108, 212));
        using var stemBrush = new SolidBrush(Color.FromArgb(52, 152, 46));
        using var leafHiBrush = new SolidBrush(Color.FromArgb(104, 204, 72));
        using var outline = new Pen(Color.Black, 1f);

        using var bodyPath = new GraphicsPath();
        bodyPath.AddBeziers(
        [
            new PointF(-3, -7),
            new PointF(-6, -2),
            new PointF(-9, 5),
            new PointF(-4, 11),
            new PointF(0, 14),
            new PointF(6, 13),
            new PointF(8, 7),
            new PointF(9, 1),
            new PointF(5, -4),
            new PointF(3, -7)
        ]);
        bodyPath.CloseFigure();

        g.FillPath(bodyBrush, bodyPath);

        using var shadePath = new GraphicsPath();
        shadePath.AddCurve(
        [
            new PointF(2, -4),
            new PointF(6, 2),
            new PointF(6, 9),
            new PointF(1, 12)
        ]);
        using var shadePen = new Pen(shadeBrush, 2.2f);
        g.DrawPath(shadePen, shadePath);

        g.FillEllipse(shineBrush, -5, -1, 3, 7);
        g.FillEllipse(Brushes.White, -4, 0, 1.5f, 2.5f);

        g.DrawPath(outline, bodyPath);

        PointF[] calyx =
        [
            new(-6, -5),
            new(-3, -9),
            new(3, -9),
            new(6, -5),
            new(3, -6),
            new(0, -3),
            new(-3, -6)
        ];
        g.FillPolygon(stemBrush, calyx);
        g.FillPolygon(leafHiBrush, [new(-4, -6), new(-2, -8), new(1, -8), new(0, -5)]);
        g.DrawPolygon(outline, calyx);

        PointF[] stem =
        [
            new(-1, -9),
            new(0, -13),
            new(3, -14),
            new(4, -12),
            new(2, -11),
            new(1, -9)
        ];
        g.FillPolygon(stemBrush, stem);
        g.DrawPolygon(outline, stem);

        g.Restore(state);
    }
}
