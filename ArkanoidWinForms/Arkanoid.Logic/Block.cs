using System.Drawing;
namespace Arkanoid.Logic
{
    /// <summary>
    /// Игровой блок
    /// </summary>
    public class Block : IGameObject
    {
        /// <summary>
        /// Ширина блока по умолчанию
        /// </summary>
        public const int DefaultWidth = 60;

        /// <summary>
        /// Высота блока по умолчанию
        /// </summary>
        public const int DefaultHeight = 20;

        /// <summary>
        /// Координата X блока
        /// </summary>
        public float PositionX { get; set; }

        /// <summary>
        /// Координата Y блока
        /// </summary>
        public float PositionY { get; set; }

        /// <summary>
        /// Ширина блока
        /// </summary>
        public int ObjectWidth => DefaultWidth;

        /// <summary>
        /// Высота блока
        /// </summary>
        public int ObjectHeight => DefaultHeight;

        /// <summary>
        /// Текущее здоровье блока
        /// </summary>
        public int Health { get; set; }

        /// <summary>
        /// Максимальное здоровье блока (начальное)
        /// </summary>
        public int MaximumHealth { get; }

        /// <summary>
        /// Цвет блока (используется в UI)
        /// </summary>
        public Color BlockColor { get; set; }

        /// <summary>
        /// Усиление, содержащееся в блоке (может быть null)
        /// </summary>
        public PowerUp? ContainedPowerUp { get; set; }

        /// <summary>
        /// Индекс ряда для определения цвета в UI
        /// </summary>
        public int RowIndex { get; set; }

        /// <summary>
        /// Индекс колонки для вариации цвета в UI
        /// </summary>
        public int ColumnIndex { get; set; }

        /// <summary>
        /// Создает новый блок
        /// </summary>
        /// <param name="x">Координата X</param>
        /// <param name="y">Координата Y</param>
        /// <param name="health">Начальное здоровье</param>
        public Block(float x, float y, int health)
        {
            PositionX = x;
            PositionY = y;
            Health = health;
            MaximumHealth = health;
            BlockColor = Color.White;
        }
    }
}
