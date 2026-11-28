namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private const int PipeSpacing = 250;
        private static readonly Color DarkOutline = Color.FromArgb(84, 56, 71);

        // Oyunun nesneleri
        private readonly Bird _bird;
        private readonly Ground _ground;
        private readonly List<Pipe> _pipes;
        private readonly GameState _state = new GameState();
        private int _frame; // Ana menüdeki süzülme animasyonu için sayaç

        // Kodla oluşturduğumuz kontroller
        private readonly System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        private readonly OutlineLabel lblScoreText = new OutlineLabel(Color.Black, 3);
        private readonly OutlineLabel lblTitle = new OutlineLabel(DarkOutline, 7);
        private readonly Button btnPlay = new Button();
        private readonly Panel pnlGameOver = new Panel();
        private readonly OutlineLabel lblGameOver = new OutlineLabel(DarkOutline, 5);
        private readonly Label lblResult = new Label();
        private readonly Button btnRestart = new Button();
        private readonly Button btnMainMenu = new Button();

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true; // Titremeyi azaltır

            _bird = new Bird(picBird);
            _ground = new Ground(picGround);
            _pipes = new List<Pipe>
            {
                new Pipe(picPipeTop1, picPipeBottom1),
                new Pipe(picPipeTop2, picPipeBottom2)
            };

            List<string> missingFiles = new List<string>();
            if (!ApplyBackground()) missingFiles.Add("background.png");
            if (!_bird.HasSprite) missingFiles.Add("bird.png");

            CreateScoreLabel();
            CreateMainMenu();
            CreateGameOverPanel();

            gameTimer.Interval = 20;
            gameTimer.Tick += GameTimer_Tick;
            KeyPreview = true;
            KeyDown += Form1_KeyDown;
            btnPlay.Click += (s, e) => StartGame();
            btnRestart.Click += (s, e) => StartGame();
            btnMainMenu.Click += (s, e) => ShowMainMenu();

            ShowMainMenu();

            // Resim bulunamadıysa kullanıcıya bildir (oyun yine de çalışır)
            if (missingFiles.Count > 0)
            {
                Shown += (s, e) => MessageBox.Show(
                    "Şu resim dosyaları bulunamadı, yerine basit çizim kullanılıyor:\n\n" +
                    string.Join("\n", missingFiles) +
                    "\n\nDosyaların Assets klasöründe olduğundan emin ol.",
                    "Eksik dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Arka plan resmini oyun alanına uygun boyutta hazırlar
        private bool ApplyBackground()
        {
            Image? background = GameAssets.Load("background.png");
            if (background == null)
            {
                BackColor = Color.SkyBlue;
                return false;
            }

            int height = picGround.Top;
            int width = background.Width * height / background.Height;

            Bitmap scaled = new Bitmap(ClientSize.Width, ClientSize.Height);
            using (Graphics g = Graphics.FromImage(scaled))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                for (int x = 0; x < ClientSize.Width; x += width)
                {
                    g.DrawImage(background, x, 0, width, height);
                }
            }

            background.Dispose();
            BackgroundImage = scaled;
            BackgroundImageLayout = ImageLayout.None;
            return true;
        }

        // Skor yazısı zeminin içinde durur
        private void CreateScoreLabel()
        {
            lblScoreText.Parent = picGround;
            lblScoreText.Font = new Font("Segoe UI Black", 13);
            lblScoreText.ForeColor = Color.White;
            lblScoreText.TextAlign = ContentAlignment.MiddleCenter;
            lblScoreText.Bounds = new Rectangle(0, 14, picGround.Width, picGround.Height - 14);
        }

        // Ana menü: başlık ve OYNA düğmesi
        private void CreateMainMenu()
        {
            lblTitle.Text = "FLAPPY BIRD";
            lblTitle.Font = new Font("Segoe UI Black", 36);
            lblTitle.ForeColor = Color.White;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Bounds = new Rectangle(0, 100, ClientSize.Width, 90);

            StyleButton(btnPlay, "OYNA", 14);
            btnPlay.Size = new Size(170, 54);
            btnPlay.Location = new Point((ClientSize.Width - btnPlay.Width) / 2, 360);

            Controls.Add(lblTitle);
            Controls.Add(btnPlay);
            lblTitle.BringToFront();
            btnPlay.BringToFront();
        }

        // Game Over skor tablosu
        private void CreateGameOverPanel()
        {
            pnlGameOver.Size = new Size(320, 250);
            pnlGameOver.Location = new Point((ClientSize.Width - pnlGameOver.Width) / 2, 140);
            pnlGameOver.BackColor = Color.FromArgb(222, 216, 149);
            pnlGameOver.Paint += (s, e) =>
            {
                using Pen border = new Pen(DarkOutline, 6);
                e.Graphics.DrawRectangle(border, 3, 3, pnlGameOver.Width - 7, pnlGameOver.Height - 7);
            };

            lblGameOver.Text = "GAME OVER";
            lblGameOver.Font = new Font("Segoe UI Black", 28);
            lblGameOver.ForeColor = Color.FromArgb(252, 160, 72);
            lblGameOver.TextAlign = ContentAlignment.MiddleCenter;
            lblGameOver.Bounds = new Rectangle(10, 12, 300, 60);

            lblResult.AutoSize = false;
            lblResult.Bounds = new Rectangle(10, 80, 300, 85);
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            lblResult.Font = new Font("Segoe UI Black", 15);
            lblResult.ForeColor = DarkOutline;
            lblResult.BackColor = Color.Transparent;

            StyleButton(btnRestart, "YENİ OYUN", 12);
            btnRestart.Bounds = new Rectangle(20, 180, 135, 48);
            StyleButton(btnMainMenu, "ANA MENÜ", 12);
            btnMainMenu.Bounds = new Rectangle(165, 180, 135, 48);

            pnlGameOver.Controls.Add(lblGameOver);
            pnlGameOver.Controls.Add(lblResult);
            pnlGameOver.Controls.Add(btnRestart);
            pnlGameOver.Controls.Add(btnMainMenu);
            pnlGameOver.Visible = false;
            Controls.Add(pnlGameOver);
            pnlGameOver.BringToFront();
        }

        // Turuncu, beyaz kenarlı oyun düğmesi görünümü
        private static void StyleButton(Button button, string text, float fontSize)
        {
            button.Text = text;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.White;
            button.FlatAppearance.BorderSize = 3;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 140, 40);
            button.BackColor = Color.FromArgb(232, 97, 1);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Black", fontSize);
            button.Cursor = Cursors.Hand;
            button.TabStop = false;
        }

        // Oyun döngüsü
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            _frame++;

            // Ana menüdeyken: kuş süzülür, zemin kayar
            if (!_state.IsRunning)
            {
                _bird.Hover(_frame * 0.12);
                _ground.Scroll(3);
                return;
            }

            _bird.Update();
            _ground.Scroll(_state.Speed);

            foreach (Pipe pipe in _pipes)
            {
                pipe.Move(_state.Speed);

                if (pipe.IsOffScreen)
                {
                    int rightMost = _pipes.Max(p => p.Left);
                    pipe.Reposition(rightMost + PipeSpacing, picGround.Top);
                }

                if (!pipe.Passed && pipe.Right < _bird.Bounds.Left)
                {
                    pipe.Passed = true;
                    _state.AddPoint();
                }
            }

            ShowGameScore();

            if (CheckCollision())
            {
                EndGame();
            }
        }

        private bool CheckCollision()
        {
            if (_bird.Bounds.Bottom >= picGround.Top || _bird.Bounds.Top <= 0)
            {
                return true;
            }

            Rectangle hitBox = _bird.HitBox;
            return _pipes.Any(p => p.HitTest(hitBox));
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space && e.KeyCode != Keys.Up)
            {
                return;
            }

            e.SuppressKeyPress = true;

            if (_state.IsRunning)
            {
                _bird.Jump();
            }
            else if (!_state.IsGameOver)
            {
                StartGame(); // Ana menüde SPACE de oyunu başlatır
            }
        }

        // Ana menü: zeminde SADECE rekor görünür
        private void ShowMainMenu()
        {
            _state.ReturnToMenu();
            ResetObjects();
            SetPipesVisible(false);
            pnlGameOver.Visible = false;
            lblTitle.Visible = true;
            btnPlay.Visible = true;
            ShowMenuScore();
            ActiveControl = null;
            gameTimer.Start();
        }

        // Oyun: zeminde skor, seviye ve rekor görünür
        private void StartGame()
        {
            ResetObjects();
            _state.Start();
            lblTitle.Visible = false;
            btnPlay.Visible = false;
            pnlGameOver.Visible = false;
            SetPipesVisible(true);
            ShowGameScore();
            ActiveControl = null;
            _bird.Jump();
            gameTimer.Start();
        }

        private void EndGame()
        {
            gameTimer.Stop();
            _state.GameOver();
            ShowGameScore();

            lblResult.Text = $"SKOR: {_state.Score}\nREKOR: {_state.HighScore}";
            pnlGameOver.Visible = true;
            pnlGameOver.BringToFront();
        }

        private void ResetObjects()
        {
            _bird.Reset();
            foreach (Pipe pipe in _pipes)
            {
                pipe.Reset(picGround.Top);
            }
        }

        private void SetPipesVisible(bool visible)
        {
            foreach (Pipe pipe in _pipes)
            {
                pipe.SetVisible(visible);
            }
        }

        // Ana menüdeki yazı: sadece rekor
        private void ShowMenuScore()
        {
            lblScoreText.Text = $"REKOR {_state.HighScore}";
            lblScoreText.Visible = true;
        }

        // Oyun sırasındaki yazı: skor, seviye ve rekor
        private void ShowGameScore()
        {
            lblScoreText.Text = $"SKOR {_state.Score}    SEVİYE {_state.Level}    REKOR {_state.HighScore}";
            lblScoreText.Visible = true;
        }

        private void lblScore_Click(object sender, EventArgs e)
        {

        }
    }
}