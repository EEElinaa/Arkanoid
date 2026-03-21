namespace Arkanoid.Logic
{
    /// <summary>
    /// Константы игровой логики
    /// </summary>
    public static class GameConstants
    {
        /// <summary>Ширина игрового поля</summary>
        public const int FieldWidth = 800;

        /// <summary>Высота игрового поля</summary>
        public const int FieldHeight = 600;

        /// <summary>Количество рядов блоков</summary>
        public const int BlockRows = 8;

        /// <summary>Количество колонок блоков</summary>
        public const int BlockColumns = 10;

        /// <summary>Расстояние между блоками</summary>
        public const int BlockSpacing = 5;

        /// <summary>Отступ блоков слева</summary>
        public const int BlocksOffsetLeft = 50;

        /// <summary>Отступ блоков сверху</summary>
        public const int BlocksOffsetTop = 50;

        /// <summary>Позиция платформы по Y</summary>
        public const int PaddlePositionY = 550;

        /// <summary>Отступ мяча от платформы</summary>
        public const int BallOffsetFromPaddle = 20;

        /// <summary>Шанс появления усиления (15%)</summary>
        public const double PowerUpSpawnChance = 0.15;

        /// <summary>
        /// Позиция платформы по Y (статическое свойство)
        /// </summary>
        public static float PaddleY { get; internal set; }

        /// <summary>
        /// Отступ мяча над платформой (статическое свойство)
        /// </summary>
        public static float BallOffsetAbovePaddle { get; internal set; }
    }
}
