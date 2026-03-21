using Arkanoid.Logic;
using Arkanoid.WinForms.Colors;
namespace ArkanoidWinForms
{
    /// <summary>
    /// Главная форма игры Арканоид
    /// </summary>
    public partial class ArkanoidForm : Form
    {
        private const int FormDefaultWidth = 820;
        private const int FormDefaultHeight = 640;
        private const int FormMinimumWidth = 640;
        private const int FormMinimumHeight = 480;
        private const int TimerInterval = 16;
        private const float MaximumDeltaTime = 0.1f;
        private const int BottomPanelHeight = 100;
        private const int LegendSquareSize = 15;
        private const int LineSpacing = 20;
        private const int SmallFontSize = 8;
        private const int NormalFontSize = 10;
        private const int LargeFontSize = 20;
        private const int ShadowOffset = 2;
        private const int LeftColumnX = 10;
        private const int CenterColumnX = 250;
        private const int RightColumnX = 500;
        private const int BorderThickness = 2;
        private const int BlockBorderThickness = 1;
        private const int PowerUpHalfSize = 5;
        private const int HealthFontSize = 8;
        private const int BorderOffset = 1;
        private const int StarCount = 100;
        private readonly Color darkBlue = Color.FromArgb(0, 0, 50);
        private readonly Color pinkColor = Color.FromArgb(255, 105, 180);
        private readonly Color paddleGray = Color.FromArgb(150, 150, 150);
        private readonly Color borderColor = Color.DarkGray;
        private readonly Color shadowColor = Color.Black;
        private readonly Color redColor = Color.Red;
        private readonly Color blueColor = Color.Blue;
        private readonly Color greenColor = Color.Green;
        // Цвета для блоков из ColorConstants
        private readonly Color[] blockColors = new Color[]
        {
            Color.FromArgb(ColorConstants.LightPinkR, ColorConstants.LightPinkG, ColorConstants.LightPinkB),
            Color.FromArgb(ColorConstants.PinkLightR, ColorConstants.PinkLightG, ColorConstants.PinkLightB),
            Color.FromArgb(ColorConstants.PinkR, ColorConstants.PinkG, ColorConstants.PinkB),
            Color.FromArgb(ColorConstants.DarkPinkR, ColorConstants.DarkPinkG, ColorConstants.DarkPinkB),
            Color.FromArgb(ColorConstants.PurplePinkR, ColorConstants.PurplePinkG, ColorConstants.PurplePinkB),
            Color.FromArgb(ColorConstants.PurpleR, ColorConstants.PurpleG, ColorConstants.PurpleB),
            Color.FromArgb(ColorConstants.DarkPurpleR, ColorConstants.DarkPurpleG, ColorConstants.DarkPurpleB),
            Color.FromArgb(ColorConstants.VeryDarkPurpleR, ColorConstants.VeryDarkPurpleG, ColorConstants.VeryDarkPurpleB)
        };
        private ArkanoidGame gameEngine = null!;
        private System.Windows.Forms.Timer gameLoopTimer = null!;
        private DateTime previousFrameTime;
        private float scaleX = 1f;
        private float scaleY = 1f;
        private int offsetX;
        private int offsetY;
        private readonly Random random = new Random();
        private Point[] starPositions = null!;
        private BufferedGraphics bufferedGraphics = null!;
        private bool isGameActive = true;

        /// <summary>
        /// Конструктор формы
        /// </summary>
        public ArkanoidForm()
        {
            InitializeComponent();
            InitializeStars();
            SetupForm();
            SetupGame();
            SetupBufferedGraphics();
        }

        /// <summary>
        /// Настройка буферизированной графики
        /// </summary>
        private void SetupBufferedGraphics()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, false);
            bufferedGraphics = BufferedGraphicsManager.Current.Allocate(
                CreateGraphics(), new Rectangle(0, 0, Width, Height)
            );
        }

        /// <summary>
        /// Обработчик закрытия формы
        /// </summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            isGameActive = false;
            bufferedGraphics?.Dispose();
            gameLoopTimer?.Dispose();
            base.OnFormClosed(e);
        }

        /// <summary>
        /// Инициализация звезд на фоне
        /// </summary>
        private void InitializeStars()
        {
            starPositions = new Point[StarCount];
            for (var i = 0; i < StarCount; i++)
            {
                starPositions[i] = new Point(
                    random.Next(FormDefaultWidth),
                    random.Next(FormDefaultHeight)
                );
            }
        }

        /// <summary>
        /// Настройка параметров формы
        /// </summary>
        private void SetupForm()
        {
            Text = "Арканоид";
            Size = new Size(FormDefaultWidth, FormDefaultHeight);
            MinimumSize = new Size(FormMinimumWidth, FormMinimumHeight);
            StartPosition = FormStartPosition.CenterScreen;
            Resize += ArkanoidForm_Resize;
            Paint += ArkanoidForm_Paint;
            MouseClick += ArkanoidForm_MouseClick;
            MouseMove += ArkanoidForm_MouseMove;
        }

        /// <summary>
        /// Настройка игрового движка
        /// </summary>
        private void SetupGame()
        {
            gameEngine = new ArkanoidGame();
            gameEngine.PowerUpCollected += OnPowerUpCollected;
            gameEngine.GameOver += OnGameOver;
            gameEngine.GameWon += OnGameWon;
            gameLoopTimer = new System.Windows.Forms.Timer
            {
                Interval = TimerInterval
            };
            gameLoopTimer.Tick += GameLoopTick;
            gameLoopTimer.Start();
            previousFrameTime = DateTime.Now;
            CalculateScale();
        }

        /// <summary>
        /// Вычисление масштаба для адаптации под размер окна
        /// </summary>
        private void CalculateScale()
        {
            if (gameEngine == null)
            {
                return;
            }
            var scaleX = (float)ClientSize.Width / GameConstants.FieldWidth;
            var scaleY = (float)ClientSize.Height / GameConstants.FieldHeight;
            this.scaleX = Math.Min(scaleX, scaleY);
            this.scaleY = this.scaleX;
            offsetX = (ClientSize.Width - (int)(GameConstants.FieldWidth * this.scaleX)) / 2;
            offsetY = (ClientSize.Height - (int)(GameConstants.FieldHeight * this.scaleY)) / 2;
            bufferedGraphics?.Dispose();
            bufferedGraphics = BufferedGraphicsManager.Current.Allocate(
                CreateGraphics(),
                new Rectangle(0, 0, Width, Height)
            );
        }

        /// <summary>
        /// Обработчик изменения размера окна
        /// </summary>
        private void ArkanoidForm_Resize(object? sender, EventArgs e)
        {
            CalculateScale();
            Refresh();
        }

        /// <summary>
        /// Игровой цикл
        /// </summary>
        private void GameLoopTick(object? sender, EventArgs e)
        {
            if (!isGameActive)
            {
                return;
            }
            var currentTime = DateTime.Now;
            var deltaTime = (float)(currentTime - previousFrameTime).TotalSeconds;
            if (deltaTime > MaximumDeltaTime)
            {
                deltaTime = MaximumDeltaTime;
            }
            previousFrameTime = currentTime;
            gameEngine.Update(deltaTime);
            DrawToBuffer();
            bufferedGraphics.Render();
        }

        /// <summary>
        /// Обработчик клика мыши
        /// </summary>
        private void ArkanoidForm_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !gameEngine.IsGameStarted)
            {
                gameEngine.StartGame();

            }
        }

        /// <summary>
        /// Обработчик движения мыши
        /// </summary>
        private void ArkanoidForm_MouseMove(object? sender, MouseEventArgs e)
        {
            var gameX = (e.X - offsetX) / scaleX;
            if (gameX >= 0 && gameX <= GameConstants.FieldWidth)
            {
                gameEngine.MovePaddle(gameX);
            }
        }

        /// <summary>
        /// Обработчик отрисовки формы
        /// </summary>
        private void ArkanoidForm_Paint(object? sender, PaintEventArgs e)
        {
            DrawToBuffer();
            bufferedGraphics.Render(e.Graphics);
        }

        /// <summary>
        /// Отрисовка всего содержимого в буфер
        /// </summary>
        private void DrawToBuffer()
        {
            if (gameEngine == null)
            {
                return;
            }
            var g = bufferedGraphics.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(darkBlue);
            DrawStars(g);
            DrawGameBorder(g);
            DrawGameObjects(g);
            DrawUserInterface(g);
        }

        /// <summary>
        /// Отрисовка звезд на фоне
        /// </summary>
        private void DrawStars(Graphics g)
        {
            if (starPositions == null)
            {
                return;
            }
            using var brush = new SolidBrush(Color.White);
            foreach (var star in starPositions)
            {
                var starX = star.X * ClientSize.Width / FormDefaultWidth;
                var starY = star.Y * ClientSize.Height / FormDefaultHeight;
                g.FillRectangle(brush, starX, starY, 1, 1);
            }
        }

        /// <summary>
        /// Отрисовка рамки игрового поля
        /// </summary>
        private void DrawGameBorder(Graphics g)
        {
            using var borderPen = new Pen(borderColor, BorderThickness);
            g.DrawRectangle(borderPen,
                offsetX - BorderOffset,
                offsetY - BorderOffset,
                GameConstants.FieldWidth * scaleX + BorderThickness,
                GameConstants.FieldHeight * scaleY + BorderThickness);
        }

        /// <summary>
        /// Отрисовка игровых объектов с трансформацией
        /// </summary>
        private void DrawGameObjects(Graphics g)
        {
            g.TranslateTransform(offsetX, offsetY);
            g.ScaleTransform(scaleX, scaleY);
            DrawBlocks(g);
            DrawPowerUps(g);
            DrawPaddle(g);
            DrawBall(g);
            g.ResetTransform();
        }

        /// <summary>
        /// Получение цвета блока на основе его данных
        /// </summary>
        private Color GetBlockColor(Block block)
        {
            // Используем индекс ряда для выбора цвета из ColorConstants
            var colorIndex = block.RowIndex % blockColors.Length;
            var baseColor = blockColors[colorIndex];
            // Добавляем вариацию для четных колонок используя Variation из ColorConstants
            if (block.ColumnIndex % 2 == 0)
            {
                return Color.FromArgb(
                    Math.Min(ColorConstants.MaxRgbValue, baseColor.R + ColorConstants.VariationR),
                    Math.Min(ColorConstants.MaxRgbValue, baseColor.G + ColorConstants.VariationG),
                    Math.Min(ColorConstants.MaxRgbValue, baseColor.B + ColorConstants.VariationB)
                );
            }
            return baseColor;
        }

        /// <summary>
        /// Отрисовка блоков
        /// </summary>
        private void DrawBlocks(Graphics g)
        {
            foreach (var block in gameEngine.CurrentBlocks)
            {
                var blockColor = GetBlockColor(block);
                using (var brush = new SolidBrush(blockColor))
                {
                    g.FillRectangle(brush,
                        block.PositionX, block.PositionY,
                        block.ObjectWidth, block.ObjectHeight);
                }
                using (var pen = new Pen(Color.White, BlockBorderThickness))
                {
                    g.DrawRectangle(pen,
                        block.PositionX, block.PositionY,
                        block.ObjectWidth, block.ObjectHeight);
                }
                if (block.MaximumHealth > 1)
                {
                    DrawBlockHealth(g, block);
                }
            }
        }

        /// <summary>
        /// Отрисовка здоровья блока
        /// </summary>
        private void DrawBlockHealth(Graphics g, Block block)
        {
            using var font = new Font("Arial", HealthFontSize, FontStyle.Bold);
            var healthText = block.Health.ToString();
            var textSize = g.MeasureString(healthText, font);
            var x = block.PositionX + (block.ObjectWidth - textSize.Width) / 2;
            var y = block.PositionY + (block.ObjectHeight - textSize.Height) / 2;
            g.DrawString(healthText, font, Brushes.White, x, y);
        }

        /// <summary>
        /// Отрисовка усилений
        /// </summary>
        private void DrawPowerUps(Graphics g)
        {
            foreach (var powerUp in gameEngine.CurrentPowerUps)
            {
                var color = GetPowerUpColor(powerUp);
                using var brush = new SolidBrush(color);
                g.FillEllipse(brush,
                    powerUp.PositionX - PowerUpHalfSize,
                    powerUp.PositionY - PowerUpHalfSize,
                    PowerUp.Size, PowerUp.Size);
            }
        }

        /// <summary>
        /// Получение цвета для типа усиления
        /// </summary>
        private Color GetPowerUpColor(PowerUp powerUp)
        {
            return powerUp.Type switch
            {
                PowerUp.PowerUpType.DamageIncrease => redColor,
                PowerUp.PowerUpType.PaddleSizeIncrease => blueColor,
                PowerUp.PowerUpType.BallSpeedIncrease => greenColor,
                _ => Color.Gold
            };
        }

        /// <summary>
        /// Отрисовка платформы
        /// </summary>
        private void DrawPaddle(Graphics g)
        {
            using var brush = new SolidBrush(paddleGray);
            g.FillRectangle(brush,
                gameEngine.CurrentPaddle.PositionX,
                gameEngine.CurrentPaddle.PositionY,
                gameEngine.CurrentPaddle.ObjectWidth,
                gameEngine.CurrentPaddle.ObjectHeight);
        }

        /// <summary>
        /// Отрисовка мяча
        /// </summary>
        private void DrawBall(Graphics g)
        {
            using var brush = new SolidBrush(Color.White);
            g.FillEllipse(brush,
                gameEngine.CurrentBall.PositionX,
                gameEngine.CurrentBall.PositionY,
                gameEngine.CurrentBall.ObjectWidth,
                gameEngine.CurrentBall.ObjectHeight);
        }

        /// <summary>
        /// Отрисовка пользовательского интерфейса
        /// </summary>
        private void DrawUserInterface(Graphics g)
        {
            var bottomY = ClientSize.Height - BottomPanelHeight;
            using var normalFont = new Font("Arial", NormalFontSize);
            using var smallFont = new Font("Arial", SmallFontSize);
            using var whiteBrush = new SolidBrush(Color.White);
            g.DrawString("УСИЛЕНИЯ:", normalFont, whiteBrush, LeftColumnX, bottomY);
            DrawLegendItem(g, "Красный: Урон +1", redColor, LeftColumnX, bottomY + LineSpacing, smallFont);
            DrawLegendItem(g, "Синий: Платформа +20", blueColor, LeftColumnX, bottomY + LineSpacing * 2, smallFont);
            DrawLegendItem(g, "Зеленый: Скорость х1.2", greenColor, LeftColumnX, bottomY + LineSpacing * 3, smallFont);
            g.DrawString($"Урон: {gameEngine.CurrentBall.Damage}",
                normalFont, whiteBrush, CenterColumnX, bottomY + LineSpacing);
            g.DrawString($"Блоков: {gameEngine.CurrentBlocks.Count}",
                normalFont, whiteBrush, CenterColumnX, bottomY + LineSpacing * 2 + LineSpacing / 4);
            g.DrawString("Управление: мышь", smallFont, whiteBrush, RightColumnX, bottomY + LineSpacing);
            g.DrawString("Старт: ЛКМ", smallFont, whiteBrush, RightColumnX, bottomY + LineSpacing * 2);
            if (!gameEngine.IsGameStarted)
            {
                DrawStartMessage(g);
            }
        }

        /// <summary>
        /// Отрисовка элемента легенды
        /// </summary>
        private void DrawLegendItem(Graphics g, string text, Color color, int x, int y, Font font)
        {
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, x, y, LegendSquareSize, LegendSquareSize);
            g.DrawString(text, font, Brushes.White, x + LineSpacing, y);
        }

        /// <summary>
        /// Отрисовка сообщения о старте игры
        /// </summary>
        private void DrawStartMessage(Graphics g)
        {
            const string message = "НАЖМИТЕ ЛКМ ЧТОБЫ НАЧАТЬ";

            using var largeFont = new Font("Arial", LargeFontSize, FontStyle.Bold);
            var textSize = g.MeasureString(message, largeFont);
            var messageX = (ClientSize.Width - textSize.Width) / 2;
            var messageY = (ClientSize.Height - textSize.Height) / 2;
            g.DrawString(message, largeFont, new SolidBrush(shadowColor),
                messageX + ShadowOffset, messageY + ShadowOffset);
            g.DrawString(message, largeFont, new SolidBrush(pinkColor), messageX, messageY);
        }

        /// <summary>
        /// Обработчик сбора усиления
        /// </summary>
        private void OnPowerUpCollected(PowerUp collectedPowerUp)
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(() => ShowPowerUpMessage(collectedPowerUp)));
            }
            else
            {
                ShowPowerUpMessage(collectedPowerUp);
            }
        }

        /// <summary>
        /// Показ сообщения о собранном усилении
        /// </summary>
        private void ShowPowerUpMessage(PowerUp collectedPowerUp)
        {
            var message = GetPowerUpMessage(collectedPowerUp);
            using var g = CreateGraphics();
            using var messageFont = new Font("Arial", NormalFontSize + 4, FontStyle.Bold);
            var textSize = g.MeasureString(message, messageFont);
            var messageX = (ClientSize.Width - textSize.Width) / 2;
            var messageY = (ClientSize.Height - textSize.Height) / 2;
            g.DrawString(message, messageFont, new SolidBrush(shadowColor),
                messageX + ShadowOffset, messageY + ShadowOffset);
            g.DrawString(message, messageFont, new SolidBrush(pinkColor), messageX, messageY);
        }

        /// <summary>
        /// Получение текста сообщения для типа усиления
        /// </summary>
        private string GetPowerUpMessage(PowerUp powerUp)
        {
            return powerUp.Type switch
            {
                PowerUp.PowerUpType.DamageIncrease => "УРОН УВЕЛИЧЕН!",
                PowerUp.PowerUpType.PaddleSizeIncrease => "ПЛАТФОРМА УВЕЛИЧЕНА!",
                PowerUp.PowerUpType.BallSpeedIncrease => "СКОРОСТЬ УВЕЛИЧЕНА!",
                _ => "УСИЛЕНИЕ!"
            };
        }

        /// <summary>
        /// Обработчик проигрыша
        /// </summary>
        private void OnGameOver()
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(HandleGameOver));
            }
            else
            {
                HandleGameOver();
            }
        }

        /// <summary>
        /// Обработка проигрыша
        /// </summary>
        private void HandleGameOver()
        {
            MessageBox.Show("Игра окончена! Блоки упали слишком низко.",
                "Арканоид", MessageBoxButtons.OK, MessageBoxIcon.Information);
            gameEngine.ResetGame();
        }

        /// <summary>
        /// Обработчик победы
        /// </summary>

        private void OnGameWon()
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(HandleGameWon));
            }
            else
            {
                HandleGameWon();
            }
        }

        /// <summary>
        /// Обработка победы
        /// </summary>
        private void HandleGameWon()
        {
            MessageBox.Show("ПОБЕДА! Все блоки уничтожены!",
                "Арканоид", MessageBoxButtons.OK, MessageBoxIcon.Information);
            gameEngine.ResetGame();
        }
    }
}
