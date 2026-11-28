namespace FlappyBird
{
    // Kayan zemini temsil eden sınıf
    public class Ground
    {
        private const int GrassHeight = 14;  // Üstteki çimen şeridinin yüksekliği
        private const int StripeWidth = 24;  // Çimen desenindeki çizgilerin aralığı

        private static readonly Color Dirt = Color.FromArgb(222, 216, 149);
        private static readonly Color Grass = Color.FromArgb(115, 191, 46);
        private static readonly Color GrassDark = Color.FromArgb(84, 150, 30);
        private static readonly Color Outline = Color.FromArgb(84, 56, 71);

        private readonly PictureBox _picture;
        private int _offset; // Desenin ne kadar kaydığı

        public Ground(PictureBox picture)
        {
            _picture = picture;
            _picture.Paint += Picture_Paint;
        }

        // Zemini sola kaydırır (borularla aynı hızda)
        public void Scroll(int speed)
        {
            _offset = (_offset + speed) % StripeWidth;
            _picture.Invalidate(); // Yeniden çizilsin
        }

        private void Picture_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = _picture.Width;
            int h = _picture.Height;

            using SolidBrush dirtBrush = new SolidBrush(Dirt);
            using SolidBrush grassBrush = new SolidBrush(Grass);
            using SolidBrush grassDarkBrush = new SolidBrush(GrassDark);
            using Pen outlinePen = new Pen(Outline, 2);

            g.FillRectangle(dirtBrush, 0, 0, w, h);
            g.FillRectangle(grassBrush, 0, 0, w, GrassHeight);

            // Eğik çimen çizgileri
            for (int x = -_offset; x < w; x += StripeWidth)
            {
                Point[] stripe =
                {
                    new Point(x, GrassHeight),
                    new Point(x + 12, GrassHeight),
                    new Point(x + 20, 2),
                    new Point(x + 8, 2)
                };
                g.FillPolygon(grassDarkBrush, stripe);
            }

            g.DrawLine(outlinePen, 0, 1, w, 1);
            g.DrawLine(outlinePen, 0, GrassHeight, w, GrassHeight);
        }
    }
}