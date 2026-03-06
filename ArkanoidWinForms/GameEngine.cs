using ArkanoidEngine;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ArkanoidEngine
{
    /// <summary>
    /// Интерфейс для всех игровых объектов
    /// </summary>
    public interface IGameObject
    {
        float PositionX { get; set; }
        float PositionY { get; set; }
        int ObjectWidth { get; }
        int ObjectHeight { get; }
    }

    /// <summary>
    /// Представляет блок-кирпич в игре
    /// </summary>
    public class Block : IGameObject
    {
        // константы размеров блока
        public const int BlockDefaultWidth = 60;
        public const int BlockDefaultHeight = 20;
        private const int BlockDefaultWeight = 1;

        public float PositionX { get; set; }
        public float PositionY { get; set; }
        public int ObjectWidth => BlockDefaultWidth;
        public int ObjectHeight => BlockDefaultHeight;
        public int Health { get; set; }
        public int MaximumHealth { get; set; }
        public int Weight { get; set; }
        public Color BlockColor { get; set; }
        public PowerUp ContainedPowerUp { get; set; }

        /// <summary>
        /// Создает новый блок
        /// </summary>
        /// <param name="positionX">Координата X</param>
        /// <param name="positionY">Координата Y</param>
        /// <param name="health">Начальное здоровье блока</param>
        public Block(float positionX, float positionY, int health = 1)
        {
            PositionX = positionX;
            PositionY = positionY;
            Health = health;
            MaximumHealth = health;
            Weight = BlockDefaultWeight;
        }
    }

    /// <summary>
    /// Представляет платформу, управляеся игроком
    /// </summary>
    public class Paddle : IGameObject
    {
        // константы платформы
        public const int PaddleDefaultWidth = 100;
        public const int PaddleDefaultHeight = 15;
        public const int PaddleMaximumWidth = 200;
        public const int PaddleWidthIncreaseAmount = 20;

        public float PositionX { get; set; }
        public float PositionY { get; set; }

        private int paddleCurrentWidth = PaddleDefaultWidth;
        public int ObjectWidth
        {
            get => paddleCurrentWidth;
            set => paddleCurrentWidth = value;
        }

        public int ObjectHeight => PaddleDefaultHeight;
        public int MaximumPaddleWidth => PaddleMaximumWidth;
        public int PaddleWidthIncrement => PaddleWidthIncreaseAmount;
    }

    /// <summary>
    /// Представляет мяч в игре
    /// </summary>
    public class Ball : IGameObject
    {
        //константы мяча
        public const int BallDefaultWidth = 15;
        public const int BallDefaultHeight = 15;
        public const int BallDefaultDamage = 1;
        public const int BallDefaultSpeedHorizontal = 200;
        public const int BallDefaultSpeedVertical = -300;
        public const float BallSpeedIncreaseMultiplier = 1.2f;
        public const float BallMinimumSpeedAfterHit = 50f;
        public float PositionX { get; set; }
        public float PositionY { get; set; }
        public int ObjectWidth => BallDefaultWidth;
        public int ObjectHeight => BallDefaultHeight;
        public float SpeedHorizontal { get; set; }
        public float SpeedVertical { get; set; }
        public int Damage { get; set; }
        public bool IsMoving { get; set; }

        /// <summary>
        /// Создает новый мяч с начальными параметрами
        /// </summary>
        public Ball()
        {
            SpeedHorizontal = BallDefaultSpeedHorizontal;
            SpeedVertical = BallDefaultSpeedVertical;
            Damage = BallDefaultDamage;
            IsMoving = false;
        }
    }

    /// <summary>
    /// Представляет усиление
    /// </summary>
    public class PowerUp

    {
        /// <summary>
        /// Типы доступных усилений
        /// </summary>
        public enum PowerUpType
        {
            DamageIncrease,
            PaddleSizeIncrease,
            BallSpeedIncrease
        }

        public const float PowerUpSize = 10f;
        public const float PowerUpFallingSpeed = 200f;

        public PowerUpType Type { get; set; }
        public float PositionX { get; set; }
        public float PositionY { get; set; }
        public bool IsActive { get; set; }
        public float Size => PowerUpSize;
        public float FallingSpeed => PowerUpFallingSpeed;

        /// <summary>
        /// Создает новое усиление
        /// </summary>
        /// <param name="type">Тип усиления</param>
        /// <param name="positionX">Начальная позиция X</param>
        /// <param name="positionY">Начальная позиция Y</param>
        public PowerUp(PowerUpType type, float positionX, float positionY)
        {
            Type = type;
            PositionX = positionX;
            PositionY = positionY;
            IsActive = true;
        }
    }

    /// <summary>
    /// Основной игровой движок, содержащий всю бизнес-логику игры
    /// </summary>
    public class ArkanoidGame
    {
        // Константы игрового поля - публичные для доступа из формы
        public const int ConstGameFieldWidth = 800;
        public const int ConstGameFieldHeight = 600;

        // Константы расположения блоков
        private const int BlockRowsCount = 8;
        private const int BlockColumnsCount = 10;
        private const int BlockSpacing = 5;
        private const int BlocksOffsetFromLeft = 50;
        private const int BlocksOffsetFromTop = 50;

        // Константы для усилений
        private const double PowerUpSpawnChance = 0.15; // 15% шанс

        // Константы платформы
        private const int PaddlePositionY = 550; // ConstGameFieldHeight - 50

        // Константы мяча
        private const int BallOffsetFromPaddle = 20;

        // Константы цветов для блоков (RGB компоненты)
        private const int ColorLightPinkRed = 255;
        private const int ColorLightPinkGreen = 200;
        private const int ColorLightPinkBlue = 220;
        private const int ColorPinkLightRed = 255;
        private const int ColorPinkLightGreen = 180;
        private const int ColorPinkLightBlue = 200;
        private const int ColorPinkRed = 255;
        private const int ColorPinkGreen = 150;
        private const int ColorPinkBlue = 180;
        private const int ColorDarkPinkRed = 255;
        private const int ColorDarkPinkGreen = 120;
        private const int ColorDarkPinkBlue = 160;
        private const int ColorPurplePinkRed = 230;
        private const int ColorPurplePinkGreen = 100;
        private const int ColorPurplePinkBlue = 150;
        private const int ColorPurpleRed = 200;
        private const int ColorPurpleGreen = 80;
        private const int ColorPurpleBlue = 140;
        private const int ColorDarkPurpleRed = 170;
        private const int ColorDarkPurpleGreen = 60;
        private const int ColorDarkPurpleBlue = 130;
        private const int ColorVeryDarkPurpleRed = 140;
        private const int ColorVeryDarkPurpleGreen = 40;
        private const int ColorVeryDarkPurpleBlue = 120;

        // Константы для вариаций цвета
        private const int ColorVariationRedIncrease = 10;
        private const int ColorVariationGreenIncrease = 5;
        private const int ColorVariationBlueIncrease = 10;
        private const int ColorMaximumValue = 255;

        private readonly Random randomGenerator = new Random();
        private readonly List<Block> activeBlocks = new List<Block>();
        private readonly List<PowerUp> activePowerUps = new List<PowerUp>();
        private Paddle gamePaddle = null!;
        private Ball gameBall = null!;
        private bool isGameStarted = false;

        // События для оповещения представления
        public event Action<Block>? BlockDestroyed;
        public event Action<PowerUp>? PowerUpCollected;
        public event Action? GameOver;
        public event Action? GameWon;

        /// <summary>
        /// Создает новый экземпляр игры и инициализирует все объекты
        /// </summary>
        public ArkanoidGame()
        {
            InitializeGame();
        }

        /// <summary>
        /// Инициализирует начальное состояние игры
        /// </summary>
        private void InitializeGame()
        {
            var halfPaddleWidth = Paddle.PaddleDefaultWidth / 2;

            gamePaddle = new Paddle
            {
                PositionX = ConstGameFieldWidth / 2 - halfPaddleWidth,
                PositionY = PaddlePositionY
            };

            var halfBallWidth = Ball.BallDefaultWidth / 2f;

            gameBall = new Ball
            {
                PositionX = gamePaddle.PositionX + gamePaddle.ObjectWidth / 2 - halfBallWidth,
                PositionY = gamePaddle.PositionY - BallOffsetFromPaddle
            };

            CreateBlocks();
        }

        /// <summary>
        /// Создает блоки с различными цветами и здоровьем
        /// </summary>
        private void CreateBlocks()
        {
            activeBlocks.Clear();

            //цвета и здоровье для каждого ряда
            var rowDefinitions = new (Color RowColor, int RowHealth)[]
            {
                // Ряд 1: 1 удар
                (Color.FromArgb(ColorLightPinkRed, ColorLightPinkGreen, ColorLightPinkBlue), 1),
                // Ряд 2:  1 удар
                (Color.FromArgb(ColorPinkLightRed, ColorPinkLightGreen, ColorPinkLightBlue), 1),
                // Ряд 3: 2 удара
                (Color.FromArgb(ColorPinkRed, ColorPinkGreen, ColorPinkBlue), 2),
                // Ряд 4:  2 удара
                (Color.FromArgb(ColorDarkPinkRed, ColorDarkPinkGreen, ColorDarkPinkBlue), 2),
                // Ряд 5:  3 удара
                (Color.FromArgb(ColorPurplePinkRed, ColorPurplePinkGreen, ColorPurplePinkBlue), 3),
                // Ряд 6:3 удара
                (Color.FromArgb(ColorPurpleRed, ColorPurpleGreen, ColorPurpleBlue), 3),
                // Ряд 7: 1 удар (чередование)
                (Color.FromArgb(ColorDarkPurpleRed, ColorDarkPurpleGreen, ColorDarkPurpleBlue), 1),
                // Ряд 8: 2 удара
                (Color.FromArgb(ColorVeryDarkPurpleRed, ColorVeryDarkPurpleGreen, ColorVeryDarkPurpleBlue), 2)
            };

            for (var rowIndex = 0; rowIndex < BlockRowsCount; rowIndex++)
            {
                // Получаем определение для текущего ряда
                var (rowColor, rowHealth) = rowDefinitions[rowIndex % rowDefinitions.Length];
                for (var columnIndex = 0; columnIndex < BlockColumnsCount; columnIndex++)
                {
                    var blockPositionX = BlocksOffsetFromLeft + columnIndex * (Block.BlockDefaultWidth + BlockSpacing);
                    var blockPositionY = BlocksOffsetFromTop + rowIndex * (Block.BlockDefaultHeight + BlockSpacing);

                    var newBlock = new Block(blockPositionX, blockPositionY, rowHealth)
                    {
                        BlockColor = rowColor
                    };

                    // Добавляем изменение оттенка для разнообразия в ряду
                    if (columnIndex % 2 == 0)
                    {
                        var currentColor = newBlock.BlockColor;
                        newBlock.BlockColor = Color.FromArgb(
                            Math.Min(ColorMaximumValue, currentColor.R + ColorVariationRedIncrease),
                            Math.Min(ColorMaximumValue, currentColor.G + ColorVariationGreenIncrease),
                            Math.Min(ColorMaximumValue, currentColor.B + ColorVariationBlueIncrease)
                        );

                    }

                    // Случайный шанс получить усиление
                    if (randomGenerator.NextDouble() < PowerUpSpawnChance)
                    {
                        var halfBlockWidth = Block.BlockDefaultWidth / 2f;

                        newBlock.ContainedPowerUp = new PowerUp(
                            (PowerUp.PowerUpType)randomGenerator.Next(Enum.GetValues(typeof(PowerUp.PowerUpType)).Length),
                            newBlock.PositionX + halfBlockWidth,
                            newBlock.PositionY
                        );
                    }
                    activeBlocks.Add(newBlock);
                }
            }
        }

        /// <summary>
        /// Обновляет состояние игры каждый кадр
        /// </summary>
        /// <param name="deltaTime">Время, прошедшее с прошлого кадра</param>
        public void Update(float deltaTime)
        {
            if (!isGameStarted || !gameBall.IsMoving)
            {
                return;
            }

            // Обновление позиции мяча
            gameBall.PositionX += gameBall.SpeedHorizontal * deltaTime;
            gameBall.PositionY += gameBall.SpeedVertical * deltaTime;

            // Проверка столкновений со стенами
            CheckWallCollisions();

            // Проверка проигрыша (мяч упал вниз)
            if (gameBall.PositionY + gameBall.ObjectHeight >= ConstGameFieldHeight)
            {
                isGameStarted = false;
                gameBall.IsMoving = false;
                GameOver?.Invoke();
                return;
            }

            // Проверка столкновений с платформой и блоками
            CheckPaddleCollision();
            CheckBlockCollisions();

            // Обновление усилений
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
        /// Проверяет столкновения мяча со стенами игрового поля
        /// </summary>
        private void CheckWallCollisions()
        {
            // Столкновение с левой стеной
            if (gameBall.PositionX <= 0)
            {
                gameBall.PositionX = 0;
                gameBall.SpeedHorizontal = -gameBall.SpeedHorizontal;
            }
            // Столкновение с правой стеной
            else if (gameBall.PositionX + gameBall.ObjectWidth >= ConstGameFieldWidth)
            {
                gameBall.PositionX = ConstGameFieldWidth - gameBall.ObjectWidth;
                gameBall.SpeedHorizontal = -gameBall.SpeedHorizontal;
            }

            // Столкновение с потолком
            if (gameBall.PositionY <= 0)
            {
                gameBall.PositionY = 0;
                gameBall.SpeedVertical = -gameBall.SpeedVertical;
            }
        }

        /// <summary>
        /// Проверка столкновения мяча с платформой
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
                // отскок вверх
                gameBall.PositionY = gamePaddle.PositionY - gameBall.ObjectHeight;
                gameBall.SpeedVertical = -Math.Abs(gameBall.SpeedVertical);

                // изменение горизонтальной скорости в зависимости от места удара
                var ballCenter = gameBall.PositionX + gameBall.ObjectWidth / 2;
                var paddleCenter = gamePaddle.PositionX + gamePaddle.ObjectWidth / 2;
                var hitPosition = ballCenter - paddleCenter;

                gameBall.SpeedHorizontal = hitPosition * 2;

                // Минимальная скорость(чтобы мяч не застревал)
                if (Math.Abs(gameBall.SpeedHorizontal) < Ball.BallMinimumSpeedAfterHit)
                {
                    if (gameBall.SpeedHorizontal > 0)
                    {
                        gameBall.SpeedHorizontal = Ball.BallMinimumSpeedAfterHit;
                    }
                    else
                    {
                        gameBall.SpeedHorizontal = -Ball.BallMinimumSpeedAfterHit;
                    }
                }
            }
        }

        /// <summary>
        /// Проверкя столкновения мяча с блоками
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
                    // сторона столкновения
                    var overlapLeft = ballRight - blockLeft;
                    var overlapRight = blockRight - ballLeft;
                    var overlapTop = ballBottom - blockTop;
                    var overlapBottom = blockBottom - ballTop;

                    var ballFromLeft = Math.Abs(overlapLeft) < Math.Abs(overlapRight);
                    var ballFromTop = Math.Abs(overlapTop) < Math.Abs(overlapBottom);

                    var minimumOverlapX = Math.Min(overlapLeft, overlapRight);
                    var minimumOverlapY = Math.Min(overlapTop, overlapBottom);

                    // Отскок в зависимости от стороны столкновения
                    if (minimumOverlapX < minimumOverlapY)
                    {
                        gameBall.SpeedHorizontal = ballFromLeft
                            ? -Math.Abs(gameBall.SpeedHorizontal)
                            : Math.Abs(gameBall.SpeedHorizontal);

                        gameBall.PositionX = ballFromLeft
                            ? blockLeft - gameBall.ObjectWidth
                            : blockRight;
                    }
                    else
                    {
                        gameBall.SpeedVertical = ballFromTop
                            ? -Math.Abs(gameBall.SpeedVertical)
                            : Math.Abs(gameBall.SpeedVertical);

                        gameBall.PositionY = ballFromTop
                            ? blockTop - gameBall.ObjectHeight
                            : blockBottom;
                    }

                    // урон блоку
                    currentBlock.Health -= gameBall.Damage;

                    // Если блок разрушен
                    if (currentBlock.Health <= 0)
                    {
                        if (currentBlock.ContainedPowerUp != null)
                        {
                            activePowerUps.

    Add(currentBlock.ContainedPowerUp);
                        }

                        activeBlocks.RemoveAt(blockIndex);
                        BlockDestroyed?.Invoke(currentBlock);
                    }

                    break;
                }
            }
        }

        /// <summary>
        /// Обновляет позиции и проверяет столкновения усилений
        /// </summary>
        /// <param name="deltaTime">Время, прошедшее с прошлого кадра</param>
        private void UpdatePowerUps(float deltaTime)
        {
            for (var powerUpIndex = activePowerUps.Count - 1; powerUpIndex >= 0; powerUpIndex--)
            {
                var currentPowerUp = activePowerUps[powerUpIndex];
                currentPowerUp.PositionY += currentPowerUp.FallingSpeed * deltaTime;

                var powerUpTop = currentPowerUp.PositionY;
                var powerUpBottom = currentPowerUp.PositionY;
                var paddleTop = gamePaddle.PositionY;
                var paddleBottom = gamePaddle.PositionY + gamePaddle.ObjectHeight;

                var powerUpPositionX = currentPowerUp.PositionX;
                var paddleLeft = gamePaddle.PositionX;
                var paddleRight = gamePaddle.PositionX + gamePaddle.ObjectWidth;

                // Проверка столкновения с платформой
                if (powerUpBottom >= paddleTop &&
                    powerUpTop <= paddleBottom &&
                    powerUpPositionX >= paddleLeft &&
                    powerUpPositionX <= paddleRight)
                {
                    ApplyPowerUp(currentPowerUp);
                    activePowerUps.RemoveAt(powerUpIndex);
                }
                //  если упало ниже экрана-Удаление
                else if (currentPowerUp.PositionY >= ConstGameFieldHeight)
                {
                    activePowerUps.RemoveAt(powerUpIndex);
                }
            }
        }

        /// <summary>
        /// Применяет эффект усиления к игре
        /// </summary>
        /// <param name="collectedPowerUp">Собранное усиление</param>
        private void ApplyPowerUp(PowerUp collectedPowerUp)
        {
            switch (collectedPowerUp.Type)
            {
                case PowerUp.PowerUpType.DamageIncrease:
                    gameBall.Damage++;
                    break;

                case PowerUp.PowerUpType.PaddleSizeIncrease:
                    var newPaddleWidth = gamePaddle.ObjectWidth + gamePaddle.PaddleWidthIncrement;
                    gamePaddle.ObjectWidth = Math.Min(
                        newPaddleWidth,
                        gamePaddle.MaximumPaddleWidth
                    );
                    break;

                case PowerUp.PowerUpType.BallSpeedIncrease:
                    gameBall.SpeedHorizontal *= Ball.BallSpeedIncreaseMultiplier;
                    gameBall.SpeedVertical *= Ball.BallSpeedIncreaseMultiplier;
                    break;
            }

            PowerUpCollected?.Invoke(collectedPowerUp);
        }

        /// <summary>
        /// Запускает игру
        /// </summary>
        public void StartGame()
        {
            isGameStarted = true;
            gameBall.IsMoving = true;
        }

        /// <summary>
        /// Перемещает платформу по горизонтали
        /// </summary>
        /// <param name="mousePositionX">Позиция мыши по X</param>
        public void MovePaddle(float mousePositionX)
        {
            var maxPaddlePosition = ConstGameFieldWidth - gamePaddle.ObjectWidth;
            gamePaddle.PositionX = Math.Max(0, Math.Min(mousePositionX, maxPaddlePosition));

            if (!isGameStarted)
            {
                var halfPaddleWidth = gamePaddle.ObjectWidth / 2f;
                var halfBallWidth = gameBall.ObjectWidth / 2f;

                gameBall.PositionX = gamePaddle.PositionX + halfPaddleWidth - halfBallWidth;
            }
        }

        /// <summary>
        /// Сбрасывает игру в начальное состояние
        /// </summary>
        public void ResetGame()
        {
            InitializeGame();
            activePowerUps.Clear();
            isGameStarted = false;
            gameBall.IsMoving = false;
        }

        // Св-тва для доступа к данным из представления
        public Paddle CurrentPaddle => gamePaddle;
        public Ball CurrentBall => gameBall;
        public IReadOnlyList<Block> CurrentBlocks => activeBlocks;
        public IReadOnlyList<PowerUp> CurrentPowerUps => activePowerUps;
        public int CurrentGameFieldWidth => ConstGameFieldWidth;
        public int CurrentGameFieldHeight => ConstGameFieldHeight;
        public bool IsGameStarted => isGameStarted;
    }
}
