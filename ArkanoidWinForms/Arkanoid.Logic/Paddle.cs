namespace Arkanoid.Logic
{
    /// <summary>
    /// Представляет платформу, управляемую игроком
    /// </summary>
    public class Paddle : IGameObject
    {
        /// <summary>Стандартная ширина</summary>
        public const int DefaultWidth = 100;

        /// <summary>Стандартная высота</summary>
        public const int DefaultHeight = 15;

        /// <summary>Максимальная ширина</summary>
        public const int MaxWidth = 200;

        /// <summary>Увеличение ширины при усилении</summary>
        public const int WidthIncrease = 20;

        /// <summary>Позиция по X</summary>
        public float PositionX { get; set; }

        /// <summary>Позиция по Y</summary>
        public float PositionY { get; set; }

        private int currentWidth = DefaultWidth;

        /// <summary>Текущая ширина</summary>
        public int ObjectWidth
        {
            get => currentWidth;
            set => currentWidth = value;
        }

        /// <summary>Высота (стандартная)</summary>
        public int ObjectHeight => DefaultHeight;

        /// <summary>
        /// Начальная ширина платформы
        /// </summary>
        public static int StartWidth { get; internal set; }

        /// <summary>
        /// Высота платформы (статическое свойство)
        /// </summary>
        public static int Height { get; internal set; }
    }
}
