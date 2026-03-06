using System;
using System.Drawing;
using System.Windows.Forms;
using ArkanoidEngine;

namespace ArkanoidWinForms
{
    /// <summary>
    /// Главная форма игры Арканоид. Адаптируется под любой размер окна.
    /// </summary>
    public partial class Form1 : Form
    {
        // константы формы
        private const int FormDefaultWidthInPixels = 820;
        private const int FormDefaultHeightInPixels = 640;
        private const int FormMinimumWidthInPixels = 640;
        private const int FormMinimumHeightInPixels = 480;

        // константы таймера
        private const int GameUpdateIntervalInMilliseconds = 16;  // 60 FPS
        private const float MaximumDeltaTimeInSeconds = 0.1f;     // Защита от лагов

        // константы нтерфейса
        private const int BottomPanelHeightInPixels = 100;
        private const int LegendSquareSizeInPixels = 15;
        private const int LineSpacingInPixels = 20;
        private const int SmallFontSize = 8;
        private const int NormalFontSize = 10;
        private const int LargeFontSize = 20;
        private const int ShadowOffsetInPixels = 2;

        //позици колонок нтерфейса
        private const int LeftColumnXInPixels = 10;
        private const int CenterColumnXInPixels = 250;
        private const int RightColumnXInPixels = 500;

        // константы отрисовки
        private const int BorderThicknessInPixels = 2;
        private const int BlockBorderThicknessInPixels = 1;
        private const int PowerUpSizeInPixels = 10;
        private const int PowerUpHalfSizeInPixels = 5;
        private const int HealthFontSize = 8;
        private const int BorderOffsetInPixels = 1;

        // фон
        private const int StarCount = 100;
        private readonly Color darkBlueColor = Color.FromArgb(0, 0, 50); // Темно-синий фон
        private readonly Color starColor = Color.FromArgb(255, 255, 255); // Белые звезды

        // цвета
        private readonly Color pinkColor = Color.FromArgb(255, 105, 180);
        private readonly Color paddleGrayColor = Color.FromArgb(150, 150, 150);
        private readonly Color whiteColor = Color.White;
        private readonly Color borderColor = Color.DarkGray;
        private readonly Color shadowColor = Color.Black;
        private readonly Color redColor = Color.Red;
        private readonly Color blueColor = Color.Blue;
        private readonly Color greenColor = Color.Green;
        private readonly Color goldColor = Color.Gold;

        // поля для масштабирование
        private ArkanoidGame gameEngine = null!;
        private System.Windows.Forms.Timer gameLoopTimer = null!;
        private DateTime previousFrameTime;

        private float scaleX = 1f;      // Масштаб по X
        private float scaleY = 1f;      // Масштаб по Y
        private int offsetXInPixels;     // Смещение по X 
        private int offsetYInPixels;      // Смещение по Y 

        // звезды на фоне
        private Random random = new Random();
        private Point[] starPositions;

        public Form1()
        {
            InitializeComponent();
            InitializeStars();
            SetupForm();
            SetupGame();
        }

        /// <summary>
        /// Инициализация звезд для фона
        /// </summary>
        private void InitializeStars()
        {
            starPositions = new Point[StarCount];
            for (int i = 0; i < StarCount; i++)
            {
                starPositions[i] = new Point(
                    random.Next(FormDefaultWidthInPixels),
                    random.Next(FormDefaultHeightInPixels)
                );
            }
        }

        /// <summary>
        /// Настройка параметров формы
        /// </summary>
        private void SetupForm()
        {
            Text = "Арканоид";

            Size = new Size(FormDefaultWidthInPixels, FormDefaultHeightInPixels);
            MinimumSize = new Size(FormMinimumWidthInPixels, FormMinimumHeightInPixels);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;

            Resize += Form1_Resize;
            Paint += Form1_Paint;
            MouseClick += Form1_MouseClick;
            MouseMove += Form1_MouseMove;
        }

        /// <summary>
        /// Настройка игрового движка и таймера
        /// </summary>
        private void SetupGame()
        {
            gameEngine = new ArkanoidGame();
            gameEngine.BlockDestroyed += (block) => { };
            gameEngine.PowerUpCollected += Game_PowerUpCollected;
            gameEngine.GameOver += Game_GameOver;
            gameEngine.GameWon += Game_GameWon;

            gameLoopTimer = new System.Windows.Forms.Timer();
            gameLoopTimer.Interval = GameUpdateIntervalInMilliseconds;
            gameLoopTimer.Tick += GameLoop_Tick;
            gameLoopTimer.Start();

            previousFrameTime = DateTime.Now;
            CalculateScale();
        }

        /// <summary>
        /// Вычисляет масштаб и смещение для центрирования игрового поля
        /// </summary>
        private void CalculateScale()
        {
            if (gameEngine == null)
            {
                return;
            }

            float scaleX = (float)ClientSize.Width / ArkanoidGame.ConstGameFieldWidth;
            float scaleY = (float)ClientSize.Height / ArkanoidGame.ConstGameFieldHeight;

            this.scaleX = Math.Min(scaleX, scaleY);
            this.scaleY = this.scaleX;

            offsetXInPixels = (ClientSize.Width - (int)(ArkanoidGame.ConstGameFieldWidth * this.scaleX)) / 2;
            offsetYInPixels = (ClientSize.Height - (int)(ArkanoidGame.ConstGameFieldHeight * this.scaleY)) / 2;
        }

        /// <summary>
        /// Обработчик изменения размера окна
        /// </summary>
        private void Form1_Resize(object? sender, EventArgs e)
        {
            CalculateScale();
            Invalidate();
        }

        /// <summary>
        /// Игровой цикл
        /// </summary>
        private void GameLoop_Tick(object? sender, EventArgs e)
        {
            DateTime currentTime = DateTime.Now;
            float deltaTime = (float)(currentTime - previousFrameTime).TotalSeconds;

            if (deltaTime > MaximumDeltaTimeInSeconds)
            {
                deltaTime = MaximumDeltaTimeInSeconds;
            }

            previousFrameTime = currentTime;
            gameEngine.Update(deltaTime);
            Invalidate();
        }

        /// <summary>
        /// Обработчик клика мыши для запуска игры
        /// </summary>
        private void Form1_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !gameEngine.IsGameStarted)
            {
                gameEngine.StartGame();
            }
        }

        /// <summary>
        /// Обработчик движения мыши для управления платформой
        /// </summary>
        private void Form1_MouseMove(object? sender, MouseEventArgs e)
        {
            float gameX = (e.X - offsetXInPixels) / scaleX;

            if (gameX >= 0 && gameX <= ArkanoidGame.ConstGameFieldWidth)
            {
                gameEngine.MovePaddle(gameX);
            }
        }

        /// <summary>
        /// Отрисовка всего содержимого формы
        /// </summary>
        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            if (e.Graphics == null || gameEngine == null)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Синий фон
            g.Clear(darkBlueColor);
            //  звезды
            DrawStars(g);
            DrawGameBorder(g);
            DrawGameObjects(g);
            DrawUserInterface(g);
        }

        /// <summary>
        /// Рисует звезды на фоне
        /// </summary>
        private void DrawStars(Graphics g)
        {

            using (var brush = new SolidBrush(starColor))
            {
                foreach (var star in starPositions)
                {
                    // Масштабируем звезды под текущий размер окна
                    int starX = (int)(star.X * ClientSize.Width / FormDefaultWidthInPixels);
                    int starY = (int)(star.Y * ClientSize.Height / FormDefaultHeightInPixels);
                    g.FillRectangle(brush, starX, starY, 1, 1);
                }
            }
        }

        /// <summary>
        /// Рисует рамку вокруг игрового поля
        /// </summary>
        private void DrawGameBorder(Graphics g)
        {
            using (Pen borderPen = new Pen(borderColor, BorderThicknessInPixels))
            {
                g.DrawRectangle(borderPen,
                    offsetXInPixels - BorderOffsetInPixels,
                    offsetYInPixels - BorderOffsetInPixels,
                    ArkanoidGame.ConstGameFieldWidth * scaleX + BorderThicknessInPixels,
                    ArkanoidGame.ConstGameFieldHeight * scaleY + BorderThicknessInPixels);
            }
        }

        /// <summary>
        /// Рисует все игровые объекты с масштабированием
        /// </summary>
        private void DrawGameObjects(Graphics g)
        {
            g.TranslateTransform(offsetXInPixels, offsetYInPixels);
            g.ScaleTransform(scaleX, scaleY);

            DrawBlocks(g);
            DrawPowerUps(g);
            DrawPaddle(g);
            DrawBall(g);
            g.ResetTransform();
        }

        /// <summary>
        /// Рисует блоки
        /// </summary>
        private void DrawBlocks(Graphics g)
        {
            foreach (var block in gameEngine.CurrentBlocks)
            {
                using (var brush = new SolidBrush(block.BlockColor))
                {
                    g.FillRectangle(brush,
                        block.PositionX, block.PositionY,
                        block.ObjectWidth, block.ObjectHeight);
                }

                using (var pen = new Pen(whiteColor, BlockBorderThicknessInPixels))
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
        /// Рисует цифру здоровья на блоке
        /// </summary>
        private void DrawBlockHealth(Graphics g, Block block)
        {
            using (var font = new Font("Arial", HealthFontSize, FontStyle.Bold))
            using (var brush = new SolidBrush(whiteColor))
            {
                string healthText = block.Health.ToString();
                SizeF textSize = g.MeasureString(healthText, font);
                float x = block.PositionX + (block.ObjectWidth - textSize.Width) / 2;
                float y = block.PositionY + (block.ObjectHeight - textSize.Height) / 2;
                g.DrawString(healthText, font, brush, x, y);
            }
        }

        /// <summary>
        /// Рисует усиления
        /// </summary>
        private void DrawPowerUps(Graphics g)
        {
            foreach (var powerUp in gameEngine.CurrentPowerUps)
            {
                Color color = GetPowerUpColor(powerUp);

                using (var brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush,
                        powerUp.PositionX - PowerUpHalfSizeInPixels,
                        powerUp.PositionY - PowerUpHalfSizeInPixels,
                        PowerUpSizeInPixels, PowerUpSizeInPixels);
                }
            }
        }

        /// <summary>
        /// Возвращает цвет для типа усиления
        /// </summary>
        private Color GetPowerUpColor(PowerUp powerUp)
        {
            return powerUp.Type switch
            {
                PowerUp.PowerUpType.

    DamageIncrease => redColor,
                PowerUp.PowerUpType.PaddleSizeIncrease => blueColor,
                PowerUp.PowerUpType.BallSpeedIncrease => greenColor,
                _ => goldColor
            };
        }

        /// <summary>
        /// Рисует платформу
        /// </summary>
        private void DrawPaddle(Graphics g)
        {
            using (var brush = new SolidBrush(paddleGrayColor))
            {
                g.FillRectangle(brush,
                    gameEngine.CurrentPaddle.PositionX,
                    gameEngine.CurrentPaddle.PositionY,
                    gameEngine.CurrentPaddle.ObjectWidth,
                    gameEngine.CurrentPaddle.ObjectHeight);
            }
        }

        /// <summary>
        /// Рисует мяч
        /// </summary>
        private void DrawBall(Graphics g)
        {
            using (var brush = new SolidBrush(whiteColor))
            {
                g.FillEllipse(brush,
                    gameEngine.CurrentBall.PositionX,
                    gameEngine.CurrentBall.PositionY,
                    gameEngine.CurrentBall.ObjectWidth,
                    gameEngine.CurrentBall.ObjectHeight);
            }
        }

        /// <summary>
        /// Рисует пользовательский интерфейс
        /// </summary>
        private void DrawUserInterface(Graphics g)
        {
            int bottomY = ClientSize.Height - BottomPanelHeightInPixels;
            using (var normalFont = new Font("Arial", NormalFontSize))
            using (var smallFont = new Font("Arial", SmallFontSize))
            using (var whiteBrush = new SolidBrush(whiteColor))
            {
                // Заголовок
                g.DrawString("УСИЛЕНИЯ:", normalFont, whiteBrush, LeftColumnXInPixels, bottomY);
                // Легенда
                DrawLegendItem(g, "Красный: Урон +1", redColor,
                    LeftColumnXInPixels, bottomY + LineSpacingInPixels, smallFont);
                DrawLegendItem(g, "Синий: Платформа +20", blueColor,
                    LeftColumnXInPixels, bottomY + LineSpacingInPixels * 2, smallFont);
                DrawLegendItem(g, "Зеленый: Скорость х1.2", greenColor,
                    LeftColumnXInPixels, bottomY + LineSpacingInPixels * 3, smallFont);
                // Статистика
                g.DrawString($"Урон: {gameEngine.CurrentBall.Damage}",
                    normalFont, whiteBrush, CenterColumnXInPixels, bottomY + LineSpacingInPixels);
                g.DrawString($"Блоков: {gameEngine.CurrentBlocks.Count}",
                    normalFont, whiteBrush, CenterColumnXInPixels, bottomY + LineSpacingInPixels * 2 + LineSpacingInPixels / 4);
                // Управление
                g.DrawString("Управление: мышь",
                    smallFont, whiteBrush, RightColumnXInPixels, bottomY + LineSpacingInPixels);
                g.DrawString("Старт: ЛКМ",
                    smallFont, whiteBrush, RightColumnXInPixels, bottomY + LineSpacingInPixels * 2);

                if (!gameEngine.IsGameStarted)
                {
                    DrawStartMessage(g);
                }
            }
        }

        /// <summary>
        /// Рисует элемент легенды
        /// </summary>
        private void DrawLegendItem(Graphics g, string text, Color color, int x, int y, Font font)
        {
            using (var brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, x, y, LegendSquareSizeInPixels, LegendSquareSizeInPixels);
            }
            g.DrawString(text, font, Brushes.White, x + LineSpacingInPixels, y);
        }

        /// <summary>
        /// Рисует сообщение о старте игры
        /// </summary>
        private void DrawStartMessage(Graphics g)
        {
            string message = "НАЖМИТЕ ЛКМ ЧТОБЫ НАЧАТЬ";
            using (var largeFont = new Font("Arial", LargeFontSize, FontStyle.Bold))
            {
                SizeF textSize = g.MeasureString(message, largeFont);
                float messageX = (ClientSize.Width - textSize.Width) / 2;
                float messageY = (ClientSize.Height - textSize.Height) / 2;
                // Тень
                g.DrawString(message, largeFont, new SolidBrush(shadowColor),
                    messageX + ShadowOffsetInPixels, messageY + ShadowOffsetInPixels);
                // Основной текст
                using (var pinkBrush = new SolidBrush(pinkColor))
                {
                    g.DrawString(message, largeFont, pinkBrush, messageX, messageY);
                }
            }
        }

        /// <summary>
        /// Обработчик сбора усиления
        /// </summary>
        private void Game_PowerUpCollected(PowerUp collectedPowerUp)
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
        /// Показывает сообщение о собранном усилении
        /// </summary>
        private void ShowPowerUpMessage(PowerUp collectedPowerUp)
        {
            string message = GetPowerUpMessage(collectedPowerUp);
            using (Graphics g = CreateGraphics())
            using (var messageFont = new Font("Arial", NormalFontSize + 4, FontStyle.Bold))
            {
                SizeF textSize = g.MeasureString(message, messageFont);
                float messageX = (ClientSize.Width - textSize.Width) / 2;
                float messageY = (ClientSize.Height - textSize.Height) / 2;
                g.DrawString(message, messageFont, new SolidBrush(shadowColor),
                    messageX + ShadowOffsetInPixels, messageY + ShadowOffsetInPixels);
                using (var pinkBrush = new SolidBrush(pinkColor))
                {
                    g.DrawString(message, messageFont, pinkBrush, messageX, messageY);
                }
            }
        }

        /// <summary>
        /// Возвращает текст сообщения для типа усиления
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
        private void Game_GameOver()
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
        /// Обрабатывает проигрыш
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
        private void Game_GameWon()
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
        /// Обрабатывает победу
        /// </summary>
        private void HandleGameWon()
        {
            MessageBox.Show("ПОБЕДА! Все блоки уничтожены!",
                "Арканоид", MessageBoxButtons.OK, MessageBoxIcon.Information);
            gameEngine.ResetGame();
        }
    }
}
