namespace FlappyBird
{
    // Bir çift boruyu (üst + alt) temsil eden sınıf
    public class Pipe
    {
        private readonly PictureBox _top;    // Üstteki boru
        private readonly PictureBox _bottom; // Alttaki boru
        private readonly int _startX;        // Oyun başındaki yatay konumu
        private static readonly Random _random = new Random();

        public int Gap { get; set; } = 150; // İki boru arasındaki boşluk (kuşun geçeceği yer)
        public bool Passed { get; set; }    // Kuş bu boruyu geçti mi? (skor için)

        public Pipe(PictureBox top, PictureBox bottom)
        {
            _top = top;
            _bottom = bottom;
            _startX = top.Left;
        }

        public int Left => _top.Left;   // Borunun sol kenarı
        public int Right => _top.Right; // Borunun sağ kenarı
        public bool IsOffScreen => _top.Right < 0; // Ekranın solundan çıktı mı?

        // Boruyu sola kaydırır
        public void Move(int speed)
        {
            _top.Left -= speed;
            _bottom.Left -= speed;
        }

        // Boruyu verilen x konumuna taşır ve boşluğun yüksekliğini rastgele seçer
        public void Reposition(int x, int areaHeight)
        {
            int gapTop = _random.Next(60, areaHeight - Gap - 60);

            _top.Left = x;
            _top.Top = 0;
            _top.Height = gapTop;

            _bottom.Left = x;
            _bottom.Top = gapTop + Gap;
            _bottom.Height = areaHeight - _bottom.Top;

            Passed = false;
        }

        // Verilen alan (kuş) borulardan birine değiyor mu?
        public bool HitTest(Rectangle area)
        {
            return area.IntersectsWith(_top.Bounds) || area.IntersectsWith(_bottom.Bounds);
        }

        // Yeni oyunda boruyu başlangıç yerine koyar
        public void Reset(int areaHeight)
        {
            Reposition(_startX, areaHeight);
        }
    }
}