namespace ArkanoidWinForms.Logic
{
    /// <summary>
    /// Представляет усиление
    /// </summary>
    public class PowerUp
    {
        /// <summary>
        /// Типы усилений
        /// </summary>
        public enum PowerUpType
        {
            /// <summary>Увеличение урона</summary>
            DamageIncrease,
            /// <summary>Увеличение платформы</summary>
            PaddleSizeIncrease,
            /// <summary>Увеличение скорости мяча</summary>
            BallSpeedIncrease
        }

        /// <summary>Размер усиления</summary>
        public const float Size = 10f;

        /// <summary>Скорость падения</summary>
        public const float FallSpeed = 200f;

        /// <summary>
        /// Создает новое усиление
        /// </summary>
        public PowerUp(PowerUpType type, float positionX, float positionY)
        {
            Type = type;
            PositionX = positionX;
            PositionY = positionY;
            IsActive = true;
        }

        /// <summary>Тип усиления</summary>
        public PowerUpType Type { get; set; }

        /// <summary>Позиция по X</summary>
        public float PositionX { get; set; }

        /// <summary>Позиция по Y</summary>
        public float PositionY { get; set; }

        /// <summary>Активно ли усиление</summary>
        public bool IsActive { get; set; }

        /// <summary>Размер (для отрисовки)</summary>
        public float SizeValue => Size;

        /// <summary>Скорость падения (для обновления)</summary>
        public float FallSpeedValue => FallSpeed;
    }
}
