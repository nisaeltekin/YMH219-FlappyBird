using System.Drawing.Drawing2D;

namespace FlappyBird
{
    // Bir çift boruyu (üst + alt) temsil eden sınıf
    public class Pipe
    {
        private const int MinChange = 70;
        private const int MaxChange = 250;
        private const int Margin = 40;
        private const int CapHeight = 26; // Borunun ağız kısmının yüksekliği

        private static readonly Color PipeLight = Color.FromArgb(158, 228, 89);
        private static readonly Color PipeMid = Color.FromArgb(115, 191, 46);
        private static readonly Color PipeDark = Color.FromArgb(68, 120, 28);
        private static readonly Color Outline = Color.FromArgb(84, 56, 71);

        private readonly PictureBox _top;
        private readonly PictureBox _bottom;
        private readonly int _startX;
        private static readonly Random _random = new Random();
        private static int _lastGapTop = -1;

        public int Gap { get; set; } = 150;
        public bool Passed { get; set; }

        public Pipe(PictureBox top, PictureBox bottom)
        {
            _top = top;
            _bottom = bottom;
            _startX = top.Left;

            // Boruları kodla çiziyoruz: üst borunun ağzı altta, alt borunun ağzı üstte
            _top.Paint += (s, e) => DrawPipe(e.Graphics, _top.ClientSize, capAtBottom: true);
            _bottom.Paint += (s, e) => DrawPipe(e.Graphics, _bottom.ClientSize, capAtBottom: false);
        }

        public int Left => _top.Left;
        public int Right => _top.Right;
        public bool IsOffScreen => _top.Right < 0;

        public void Move(int speed)
        {
            _top.Left -= speed;
            _bottom.Left -= speed;
        }

        public void SetVisible(bool visible)
        {
            _top.Visible = visible;
            _bottom.Visible = visible;
        }

        public void Reposition(int x, int areaHeight)
        {
            int min = Margin;
            int max = areaHeight - Gap - Margin;
            int gapTop;
            int change;

            do
            {
                gapTop = _random.Next(min, max + 1);
                change = Math.Abs(gapTop - _lastGapTop);
            }
            while (_lastGapTop >= 0 && (change < MinChange || change > MaxChange));

            _lastGapTop = gapTop;

            _top.Left = x;
            _top.Top = 0;
            _top.Height = gapTop;

            _bottom.Left = x;
            _bottom.Top = gapTop + Gap;
            _bottom.Height = areaHeight - _bottom.Top;

            Passed = false;
            _top.Invalidate();    // Boy değişti, yeniden çizilsin
            _bottom.Invalidate();
        }

        public bool HitTest(Rectangle area)
        {
            return area.IntersectsWith(_top.Bounds) || area.IntersectsWith(_bottom.Bounds);
        }

        public void Reset(int areaHeight)
        {
            Reposition(_startX, areaHeight);
        }

        // Parlak yeşil, kenarlı boru ve ağız kısmını çizer
        private static void DrawPipe(Graphics g, Size size, bool capAtBottom)
        {
            if (size.Width <= 0 || size.Height <= 0)
            {
                return;
            }

            using LinearGradientBrush brush = new LinearGradientBrush(
                new Point(0, 0), new Point(size.Width, 0), PipeMid, PipeDark);
            brush.InterpolationColors = new ColorBlend
            {
                Colors = new[] { PipeMid, PipeLight, PipeMid, PipeDark },
                Positions = new[] { 0f, 0.25f, 0.6f, 1f }
            };
            using Pen pen = new Pen(Outline, 2);

            // Gövde
            g.FillRectangle(brush, 0, 0, size.Width, size.Height);
            g.DrawLine(pen, 1, 0, 1, size.Height);
            g.DrawLine(pen, size.Width - 1, 0, size.Width - 1, size.Height);

            // Ağız kısmı
            int capY = capAtBottom ? size.Height - CapHeight : 0;
            g.FillRectangle(brush, 0, capY, size.Width, CapHeight);
            g.DrawRectangle(pen, 1, capY + 1, size.Width - 2, CapHeight - 2);
        }
    }
}