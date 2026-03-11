namespace ArkanoidWinForms.Logic
{
    /// <summary>
    /// Представляет мяч в игре
    /// </summary>
    public class Ball : IGameObject
    {
        /// <summary>Стандартная ширина</summary>
        public const int DefaultWidth = 15;

        /// <summary>Стандартная высота</summary>
        public const int DefaultHeight = 15;

        /// <summary>Стандартный урон</summary>
        public const int DefaultDamage = 1;

        /// <summary>Стандартная скорость по X</summary>
        public const int DefaultSpeedX = 200;

        /// <summary>Стандартная скорость по Y</summary>
        public const int DefaultSpeedY = -300;

        /// <summary>Множитель увеличения скорости</summary>
        public const float SpeedMultiplier = 1.2f;

        /// <summary>Минимальная скорость после удара</summary>
        public const float MinSpeedAfterHit = 50f;

        /// <summary>
        /// Создает новый мяч
        /// </summary>
        public Ball()
        {
            SpeedX = DefaultSpeedX;
            SpeedY = DefaultSpeedY;
            Damage = DefaultDamage;
            IsMoving = false;
        }

        /// <summary>Позиция по X</summary>
        public float PositionX { get; set; }

        /// <summary>Позиция по Y</summary>
        public float PositionY { get; set; }

        /// <summary>Ширина</summary>
        public int ObjectWidth => DefaultWidth;

        /// <summary>Высота</summary>
        public int ObjectHeight => DefaultHeight;

        /// <summary>Скорость по X</summary>
        public float SpeedX { get; set; }

        /// <summary>Скорость по Y</summary>
        public float SpeedY { get; set; }

        /// <summary>Урон</summary>
        public int Damage { get; set; }

        /// <summary>Флаг движения</summary>
        public bool IsMoving { get; set; }
    }
}
