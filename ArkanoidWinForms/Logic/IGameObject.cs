namespace ArkanoidWinForms.Logic
{
    /// <summary>
    /// Интерфейс для всех игровых объектов
    /// </summary>
    public interface IGameObject
    {
        /// <summary>Позиция по оси X</summary>
        float PositionX { get; set; }

        /// <summary>Позиция по оси Y</summary>
        float PositionY { get; set; }

        /// <summary>Ширина объекта</summary>
        int ObjectWidth { get; }

        /// <summary>Высота объекта</summary>
        int ObjectHeight { get; }
    }
}
