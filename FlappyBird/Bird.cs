using System.Drawing.Drawing2D;

namespace FlappyBird
{
    // Kuşu temsil eden sınıf
    public class Bird
    {
        private readonly PictureBox _picture; // Formdaki kuş kutusu
        private readonly int _startY;         // Oyun başındaki yüksekliği
        private readonly Image? _sprite;      // Assets/bird.png (bulunamazsa null)
        private int _lastAngle = int.MinValue; // En son çizilen eğim açısı

        public int Velocity { get; private set; } // Dikey hız (+ aşağı, - yukarı)
        public int Gravity { get; set; } = 1;
        public int JumpPower { get; set; } = -10;

        public Bird(PictureBox picture)
        {
            _picture = picture;
            _startY = picture.Top;
            _sprite = GameAssets.Load("bird.png");

            if (_sprite != null)
            {
                _picture.Size = new Size(46, 40);
                _picture.BackColor = Color.Transparent;
                _picture.Region = null;
                Render(0);
            }
            else
            {
                DrawFallbackBird(); // Resim yoksa kodla basit bir kuş çiz
            }

            _picture.BringToFront();
        }

        public bool HasSprite => _sprite != null;
        public Rectangle Bounds => _picture.Bounds;

        // Çarpışma alanı: resmin kenarlarındaki boşluk yüzünden biraz küçültüyoruz
        public Rectangle HitBox
        {
            get
            {
                Rectangle area = _picture.Bounds;
                area.Inflate(-5, -5);
                return area;
            }
        }

        public void Jump()
        {
            Velocity = JumpPower;
        }

        // Yer çekimi uygular, kuşu hareket ettirir ve hızına göre eğer
        public void Update()
        {
            Velocity += Gravity;
            _picture.Top += Velocity;
            Render(Math.Clamp(Velocity * 4, -25, 60));
        }

        // Ana menüde kuşun havada hafifçe aşağı yukarı süzülmesi
        public void Hover(double time)
        {
            _picture.Top = _startY + (int)(Math.Sin(time) * 8);
            Render(0);
        }

        public void Reset()
        {
            _picture.Top = _startY;
            Velocity = 0;
            Render(0);
        }

        // Kuş resmini verilen açıyla döndürerek kutuya çizer
        private void Render(int angle)
        {
            if (_sprite == null || angle == _lastAngle)
            {
                return;
            }
            _lastAngle = angle;

            int w = _picture.Width;
            int h = _picture.Height;
            Bitmap frame = new Bitmap(w, h);

            using (Graphics g = Graphics.FromImage(frame))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor; // Piksel görünüm bozulmasın
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.TranslateTransform(w / 2f, h / 2f);
                g.RotateTransform(angle);

                float scale = Math.Min(w / (float)_sprite.Width, h / (float)_sprite.Height) * 0.85f;
                float sw = _sprite.Width * scale;
                float sh = _sprite.Height * scale;
                g.DrawImage(_sprite, -sw / 2, -sh / 2, sw, sh);
            }

            Image? old = _picture.Image;
            _picture.Image = frame;
            old?.Dispose(); // Eski resmi bellekten temizle
        }

        // bird.png bulunamazsa kullanılan yedek çizim
        private void DrawFallbackBird()
        {
            int w = _picture.Width;
            int h = _picture.Height;

            Rectangle body = new Rectangle(2, 3, w - 12, h - 6);
            Point[] beak =
            {
                new Point(w - 12, h / 2 - 4),
                new Point(w - 1, h / 2 + 1),
                new Point(w - 12, h / 2 + 6)
            };

            Bitmap image = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(image))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillEllipse(Brushes.Gold, body);
                g.DrawEllipse(Pens.DarkGoldenrod, body);
                g.FillEllipse(Brushes.Orange, 6, h / 2 - 1, 14, 9);
                g.FillEllipse(Brushes.White, w - 21, 6, 9, 9);
                g.FillEllipse(Brushes.Black, w - 16, 9, 4, 4);
                g.FillPolygon(Brushes.OrangeRed, beak);
            }

            _picture.Image = image;
            _picture.BackColor = Color.Gold;

            Rectangle bodyArea = body;
            bodyArea.Inflate(1, 1);
            using GraphicsPath bodyPath = new GraphicsPath();
            bodyPath.AddEllipse(bodyArea);
            using GraphicsPath beakPath = new GraphicsPath();
            beakPath.AddPolygon(beak);

            Region shape = new Region(bodyPath);
            shape.Union(beakPath);
            _picture.Region = shape;
        }
    }
}