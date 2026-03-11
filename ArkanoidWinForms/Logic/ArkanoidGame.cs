using ArkanoidWinForms.Logic;

namespace ArkanoidWinForms
{
    /// <summary>
    /// Основной игровой движок
    /// </summary>
    public class ArkanoidGame
    {
        private readonly Random random = new Random();
        private readonly List<Block> activeBlocks = new List<Block>();
        private readonly List<PowerUp> activePowerUps = new List<PowerUp>();
        private Paddle gamePaddle;
        private Ball gameBall;
        private bool isGameStarted;
        // События
        public event Action<Block> BlockDestroyed;
        public event Action<PowerUp> PowerUpCollected;
        public event Action GameOver;
        public event Action GameWon;

        /// <summary>
        /// Создает новую игру
        /// </summary>
        public ArkanoidGame()
        {
            InitializeGame();
        }

        /// <summary>
        /// Инициализация начального состояния
        /// </summary>
        private void InitializeGame()
        {
            var halfPaddleWidth = Paddle.DefaultWidth / 2;
            gamePaddle = new Paddle
            {
                PositionX = GameConstants.FieldWidth / 2 - halfPaddleWidth,
                PositionY = GameConstants.PaddlePositionY
            };
            var halfBallWidth = Ball.DefaultWidth / 2f;
            gameBall = new Ball
            {
                PositionX = gamePaddle.PositionX + gamePaddle.ObjectWidth / 2 - halfBallWidth,
                PositionY = gamePaddle.PositionY - GameConstants.BallOffsetFromPaddle
            };
            CreateBlocks();
        }

        /// <summary>
        /// Создает блоки
        /// </summary>
        private void CreateBlocks()
        {
            activeBlocks.Clear();
            var rowDefinitions = new (Color RowColor, int RowHealth)[]
            {
                (Color.FromArgb(ColorConstants.LightPinkR, ColorConstants.LightPinkG, ColorConstants.LightPinkB), 1),
                (Color.FromArgb(ColorConstants.PinkLightR, ColorConstants.PinkLightG, ColorConstants.PinkLightB), 1),
                (Color.FromArgb(ColorConstants.PinkR, ColorConstants.PinkG, ColorConstants.PinkB), 2),
                (Color.FromArgb(ColorConstants.DarkPinkR, ColorConstants.DarkPinkG, ColorConstants.DarkPinkB), 2),
                (Color.FromArgb(ColorConstants.PurplePinkR, ColorConstants.PurplePinkG, ColorConstants.PurplePinkB), 3),
                (Color.FromArgb(ColorConstants.PurpleR, ColorConstants.PurpleG, ColorConstants.PurpleB), 3),
                (Color.FromArgb(ColorConstants.DarkPurpleR, ColorConstants.DarkPurpleG, ColorConstants.DarkPurpleB), 1),
                (Color.FromArgb(ColorConstants.VeryDarkPurpleR, ColorConstants.VeryDarkPurpleG, ColorConstants.VeryDarkPurpleB), 2)
            };
            for (var rowIndex = 0; rowIndex < GameConstants.BlockRows; rowIndex++)
            {
                var (rowColor, rowHealth) = rowDefinitions[rowIndex % rowDefinitions.Length];
                for (var columnIndex = 0; columnIndex < GameConstants.BlockColumns; columnIndex++)
                {
                    var blockX = GameConstants.BlocksOffsetLeft +
                                columnIndex * (Block.DefaultWidth + GameConstants.BlockSpacing);
                    var blockY = GameConstants.BlocksOffsetTop +
                                rowIndex * (Block.DefaultHeight + GameConstants.BlockSpacing);
                    var newBlock = new Block(blockX, blockY, rowHealth)
                    {
                        BlockColor = rowColor
                    };
                    // Добавляем вариацию цвета для четных колонок
                    if (columnIndex % 2 == 0)
                    {
                        var currentColor = newBlock.BlockColor;
                        newBlock.BlockColor = Color.FromArgb(
                            Math.Min(ColorConstants.MaxRGBValue, currentColor.R + ColorConstants.VariationR),
                            Math.Min(ColorConstants.MaxRGBValue, currentColor.G + ColorConstants.VariationG),
                            Math.Min(ColorConstants.MaxRGBValue, currentColor.B + ColorConstants.VariationB)
                        );
                    }
                    // Шанс на усиление
                    if (random.NextDouble() < GameConstants.PowerUpSpawnChance)
                    {
                        var halfBlockWidth = Block.DefaultWidth / 2f;
                        newBlock.ContainedPowerUp = new PowerUp(
                            (PowerUp.PowerUpType)random.Next(Enum.GetValues(typeof(PowerUp.PowerUpType)).Length),
                            newBlock.PositionX + halfBlockWidth,
                            newBlock.PositionY
                        );
                    }
                    activeBlocks.Add(newBlock);
                }
            }
        }

        /// <summary>
        /// Обновление игры каждый кадр
        /// </summary>
        public void Update(float deltaTime)
        {
            if (!isGameStarted || !gameBall.IsMoving)
            {
                return;
            }
            // Движение мяча
            gameBall.PositionX += gameBall.SpeedX * deltaTime;
            gameBall.PositionY += gameBall.SpeedY * deltaTime;
            CheckWallCollisions();
            // Проверка проигрыша
            if (gameBall.PositionY + gameBall.ObjectHeight >= GameConstants.FieldHeight)
            {
                isGameStarted = false;
                gameBall.IsMoving = false;
                GameOver?.Invoke();
                return;
            }
            CheckPaddleCollision();
            CheckBlockCollisions();
            UpdatePowerUps(deltaTime);
            // Проверка победы
            if (activeBlocks.Count == 0)
            {
                isGameStarted = false;
                gameBall.IsMoving = false;
                GameWon?.Invoke();
            }
        }

        /// <summary>
        /// Проверка столкновений со стенами
        /// </summary>
        private void CheckWallCollisions()
        {
            // Левая стена
            if (gameBall.PositionX <= 0)
            {
                gameBall.PositionX = 0;
                gameBall.SpeedX = -gameBall.SpeedX;
            }
            // Правая стена
            else if (gameBall.PositionX + gameBall.ObjectWidth >= GameConstants.FieldWidth)
            {
                gameBall.PositionX = GameConstants.FieldWidth - gameBall.ObjectWidth;
                gameBall.SpeedX = -gameBall.SpeedX;
            }
            // Потолок
            if (gameBall.PositionY <= 0)
            {
                gameBall.PositionY = 0;
                gameBall.SpeedY = -gameBall.SpeedY;
            }
        }

        /// <summary>
        /// Проверка столкновения с платформой
        /// </summary>
        private void CheckPaddleCollision()
        {
            var ballBottom = gameBall.PositionY + gameBall.ObjectHeight;
            var ballTop = gameBall.PositionY;
            var paddleTop = gamePaddle.PositionY;
            var paddleBottom = gamePaddle.PositionY + gamePaddle.ObjectHeight;
            var ballRight = gameBall.PositionX + gameBall.ObjectWidth;
            var ballLeft = gameBall.PositionX;
            var paddleLeft = gamePaddle.PositionX;
            var paddleRight = gamePaddle.PositionX + gamePaddle.ObjectWidth;
            if (ballBottom >= paddleTop &&
                ballTop <= paddleBottom &&
                ballRight >= paddleLeft &&
                ballLeft <= paddleRight)
            {
                // Отскок вверх
                gameBall.PositionY = gamePaddle.PositionY - gameBall.ObjectHeight;
                gameBall.SpeedY = -Math.Abs(gameBall.SpeedY);
                // Изменение горизонтальной скорости в зависимости от места удара
                var ballCenter = gameBall.PositionX + gameBall.ObjectWidth / 2;
                var paddleCenter = gamePaddle.PositionX + gamePaddle.ObjectWidth / 2;
                var hitPosition = ballCenter - paddleCenter;
                gameBall.SpeedX = hitPosition * 2;
                // Минимальная скорость
                if (Math.Abs(gameBall.SpeedX) < Ball.MinSpeedAfterHit)
                {
                    gameBall.SpeedX = gameBall.SpeedX > 0
                        ? Ball.MinSpeedAfterHit
                        : -Ball.MinSpeedAfterHit;
                }
            }
        }

        /// <summary>
        /// Проверка столкновений с блоками
        /// </summary>
        private void CheckBlockCollisions()
        {
            for (var blockIndex = activeBlocks.Count - 1; blockIndex >= 0; blockIndex--)
            {
                var currentBlock = activeBlocks[blockIndex];
                var ballRight = gameBall.PositionX + gameBall.ObjectWidth;
                var ballLeft = gameBall.PositionX;
                var blockLeft = currentBlock.PositionX;
                var blockRight = currentBlock.PositionX + currentBlock.ObjectWidth;
                var ballBottom = gameBall.PositionY + gameBall.ObjectHeight;
                var ballTop = gameBall.PositionY;
                var blockTop = currentBlock.PositionY;
                var blockBottom = currentBlock.PositionY + currentBlock.ObjectHeight;
                if (ballRight >= blockLeft &&
                    ballLeft <= blockRight &&
                    ballBottom >= blockTop &&
                    ballTop <= blockBottom)
                {
                    // Определение стороны столкновения
                    var overlapLeft = ballRight - blockLeft;
                    var overlapRight = blockRight - ballLeft;
                    var overlapTop = ballBottom - blockTop;
                    var overlapBottom = blockBottom - ballTop;
                    var ballFromLeft = Math.Abs(overlapLeft) < Math.Abs(overlapRight);
                    var ballFromTop = Math.Abs(overlapTop) < Math.Abs(overlapBottom);
                    var minOverlapX = Math.Min(overlapLeft, overlapRight);
                    var minOverlapY = Math.Min(overlapTop, overlapBottom);
                    // Отскок в зависимости от стороны
                    if (minOverlapX < minOverlapY)
                    {
                        gameBall.SpeedX = ballFromLeft
                            ? -Math.Abs(gameBall.SpeedX)
                            : Math.Abs(gameBall.SpeedX);
                        gameBall.PositionX = ballFromLeft
                            ? blockLeft - gameBall.ObjectWidth
                            : blockRight;
                    }
                    else
                    {
                        gameBall.SpeedY = ballFromTop
                            ? -Math.Abs(gameBall.SpeedY)
                            : Math.Abs(gameBall.SpeedY);

                        gameBall.PositionY = ballFromTop
                            ? blockTop - gameBall.ObjectHeight
                            : blockBottom;
                    }
                    // Нанесение урона
                    currentBlock.Health -= gameBall.Damage;
                    // Если блок разрушен
                    if (currentBlock.Health <= 0)
                    {
                        if (currentBlock.ContainedPowerUp != null)
                        {
                            activePowerUps.Add(currentBlock.ContainedPowerUp);
                        }

                        activeBlocks.RemoveAt(blockIndex);
                        BlockDestroyed?.Invoke(currentBlock);
                    }

                    break; // Только одно столкновение за кадр
                }
            }
        }

        /// <summary>
        /// Обновление усилений
        /// </summary>
        private void UpdatePowerUps(float deltaTime)
        {
            for (var powerUpIndex = activePowerUps.Count - 1; powerUpIndex >= 0; powerUpIndex--)
            {
                var currentPowerUp = activePowerUps[powerUpIndex];
                currentPowerUp.PositionY += PowerUp.FallSpeed * deltaTime;
                // Проверка сбора платформой
                if (currentPowerUp.PositionY >= gamePaddle.PositionY &&
                    currentPowerUp.PositionY <= gamePaddle.PositionY + gamePaddle.ObjectHeight &&
                    currentPowerUp.PositionX >= gamePaddle.PositionX &&
                    currentPowerUp.PositionX <= gamePaddle.PositionX + gamePaddle.ObjectWidth)
                {
                    ApplyPowerUp(currentPowerUp);
                    activePowerUps.RemoveAt(powerUpIndex);
                }
                // Удаление если упало ниже экрана
                else if (currentPowerUp.PositionY >= GameConstants.FieldHeight)
                {
                    activePowerUps.RemoveAt(powerUpIndex);
                }
            }
        }

        /// <summary>
        /// Применение эффекта усиления
        /// </summary>
        private void ApplyPowerUp(PowerUp powerUp)
        {
            switch (powerUp.Type)
            {
                case PowerUp.PowerUpType.DamageIncrease:
                    gameBall.Damage++;
                    break;
                case PowerUp.PowerUpType.PaddleSizeIncrease:
                    var newWidth = gamePaddle.ObjectWidth + Paddle.WidthIncrease;
                    gamePaddle.ObjectWidth = Math.Min(newWidth, Paddle.MaxWidth);
                    break;
                case PowerUp.PowerUpType.BallSpeedIncrease:
                    gameBall.SpeedX *= Ball.SpeedMultiplier;
                    gameBall.SpeedY *= Ball.SpeedMultiplier;
                    break;
            }

            PowerUpCollected?.Invoke(powerUp);
        }

        /// <summary>
        /// Запуск игры
        /// </summary>
        public void StartGame()
        {
            isGameStarted = true;
            gameBall.IsMoving = true;
        }

        /// <summary>
        /// Движение платформы
        /// </summary>
        public void MovePaddle(float mouseX)
        {
            var maxPaddleX = GameConstants.FieldWidth - gamePaddle.ObjectWidth;
            gamePaddle.PositionX = Math.Max(0, Math.Min(mouseX, maxPaddleX));
            // Если игра не начата, мяч движется за платформой
            if (!isGameStarted)
            {
                var halfPaddleWidth = gamePaddle.ObjectWidth / 2f;
                var halfBallWidth = gameBall.ObjectWidth / 2f;
                gameBall.PositionX = gamePaddle.PositionX + halfPaddleWidth - halfBallWidth;
            }
        }

        /// <summary>
        /// Сброс игры
        /// </summary>
        public void ResetGame()
        {
            InitializeGame();
            activePowerUps.Clear();
            isGameStarted = false;
            gameBall.IsMoving = false;
        }

        /// <summary>Текущая платформа</summary>
        public Paddle CurrentPaddle => gamePaddle;

        /// <summary>Текущий мяч</summary>
        public Ball CurrentBall => gameBall;

        /// <summary>Список активных блоков</summary>
        public IReadOnlyList<Block> CurrentBlocks => activeBlocks;

        /// <summary>Список падающих усилений</summary>
        public IReadOnlyList<PowerUp> CurrentPowerUps => activePowerUps;

        /// <summary>Флаг: начата ли игра</summary>
        public bool IsGameStarted => isGameStarted;
    }
}
