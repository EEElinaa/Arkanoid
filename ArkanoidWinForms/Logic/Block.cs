namespace ArkanoidWinForms.Logic
{
    /// <summary>
    /// Представляет блок-кирпич в игре
    /// </summary>
    public class Block : IGameObject
    {
        /// <summary>Стандартная ширина блока</summary>
        public const int DefaultWidth = 60;

        /// <summary>Стандартная высота блока</summary>
        public const int DefaultHeight = 20;
        private const int DefaultWeight = 1;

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
            Weight = DefaultWeight;
        }

        /// <summary>Позиция по X</summary>
        public float PositionX { get; set; }

        /// <summary>Позиция по Y</summary>
        public float PositionY { get; set; }

        /// <summary>Ширина блока</summary>
        public int ObjectWidth => DefaultWidth;

        /// <summary>Высота блока</summary>
        public int ObjectHeight => DefaultHeight;

        /// <summary>Текущее здоровье</summary>
        public int Health { get; set; }

        /// <summary>Максимальное здоровье</summary>
        public int MaximumHealth { get; set; }

        /// <summary>Вес блока</summary>
        public int Weight { get; set; }

        /// <summary>Цвет блока</summary>
        public Color BlockColor { get; set; }

        /// <summary>Усиление внутри блока</summary>
        public PowerUp ContainedPowerUp { get; set; }
    }
}
