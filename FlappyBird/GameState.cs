namespace FlappyBird
{
    // Oyunun skor, hız ve durum bilgilerini tutan sınıf
    public class GameState
    {
        private const int StartSpeed = 5;        // Başlangıç hızı
        private const int PointsPerLevel = 5;    // Kaç puanda bir hız artsın
        private static readonly string HighScoreFile =
            Path.Combine(AppContext.BaseDirectory, "highscore.txt");

        public int Score { get; private set; }      // Şu anki skor
        public int HighScore { get; private set; }  // En yüksek skor
        public int Speed { get; private set; } = StartSpeed; // Boruların hızı
        public int Level => Score / PointsPerLevel + 1;      // Seviye
        public bool IsRunning { get; private set; } // Oyun şu an oynanıyor mu?
        public bool IsGameOver { get; private set; } // Oyun bitti mi?

        public GameState()
        {
            HighScore = LoadHighScore();
        }

        // Yeni oyun başlatır: skor ve hızı sıfırlar
        public void Start()
        {
            Score = 0;
            Speed = StartSpeed;
            IsRunning = true;
            IsGameOver = false;
        }

        // Bir boru geçilince skoru 1 artırır, her 5 puanda hızı artırır
        public void AddPoint()
        {
            Score++;
            if (Score % PointsPerLevel == 0)
            {
                Speed++;
            }
        }

        // Oyunu bitirir, rekor kırıldıysa dosyaya kaydeder
        public void GameOver()
        {
            IsRunning = false;
            IsGameOver = true;

            if (Score > HighScore)
            {
                HighScore = Score;
                SaveHighScore();
            }
        }

        // Ana menüye dönünce oyunu "başlamadı" durumuna getirir
        public void ReturnToMenu()
        {
            Score = 0;
            Speed = StartSpeed;
            IsRunning = false;
            IsGameOver = false;
        }

        // En yüksek skoru dosyadan okur, dosya yoksa ya da bozuksa 0 döner
        private static int LoadHighScore()
        {
            try
            {
                if (File.Exists(HighScoreFile) &&
                    int.TryParse(File.ReadAllText(HighScoreFile), out int value))
                {
                    return value;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Dosya okunamazsa oyun yine de çalışsın, rekor 0 kabul edilir
            }
            return 0;
        }

        // En yüksek skoru dosyaya yazar
        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText(HighScoreFile, HighScore.ToString());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Dosyaya yazılamazsa oyun çökmesin, sadece rekor kaydedilmez
            }
        }
    }
}