namespace FlappyBird
{
    // Kuşu temsil eden sınıf
    public class Bird
    {
        private readonly PictureBox _picture; // Formdaki sarı kutu
        private readonly int _startY;         // Oyun başındaki yüksekliği

        public int Velocity { get; private set; } // Dikey hız (+ aşağı, - yukarı)
        public int Gravity { get; set; } = 1;      // Her tıkta hıza eklenen yer çekimi
        public int JumpPower { get; set; } = -10;  // Zıplayınca verilen hız

        // Kurucu metot: kuş nesnesi oluşturulurken formdaki kutuyu alır
        public Bird(PictureBox picture)
        {
            _picture = picture;
            _startY = picture.Top;
        }

        // Kuşun ekrandaki alanı (çarpışma kontrolü için)
        public Rectangle Bounds => _picture.Bounds;

        // Space'e basınca çağrılır: kuşa yukarı doğru hız verir
        public void Jump()
        {
            Velocity = JumpPower;
        }

        // Her zamanlayıcı tıkında çağrılır: yer çekimi uygular ve kuşu hareket ettirir
        public void Update()
        {
            Velocity += Gravity;
            _picture.Top += Velocity;
        }

        // Yeni oyunda kuşu başlangıç yerine geri koyar
        public void Reset()
        {
            _picture.Top = _startY;
            Velocity = 0;
        }
    }
}