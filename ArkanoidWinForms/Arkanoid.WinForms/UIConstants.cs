namespace Arkanoid.WinForms
{
    // <summary>
    /// Константы пользовательского интерфейса для игры Арканоид
    /// </summary>
    public static class UIConstants
    {
        /// <summary>Ширина окна по умолчанию в пикселях</summary>
        public const int FormDefaultWidth = 820;

        /// <summary>Высота окна по умолчанию в пикселях</summary>
        public const int FormDefaultHeight = 640;

        /// <summary>Минимальная ширина окна в пикселях</summary>
        public const int FormMinimumWidth = 640;

        /// <summary>Минимальная высота окна в пикселях</summary>
        public const int FormMinimumHeight = 480;

        /// <summary>Интервал таймера в миллисекундах (≈60 FPS)</summary>
        public const int TimerInterval = 16;

        /// <summary>Максимальное время кадра для защиты от рывков</summary>
        public const float MaximumDeltaTime = 0.1f;

        /// <summary>Высота нижней панели с подсказками в пикселях</summary>
        public const int BottomPanelHeight = 100;

        /// <summary>Размер цветного квадратика в легенде усилений</summary>
        public const int LegendSquareSize = 15;

        /// <summary>Расстояние между строками в интерфейсе</summary>
        public const int LineSpacing = 20;

        /// <summary>Размер маленького шрифта для подсказок</summary>
        public const int SmallFontSize = 8;

        /// <summary>Размер обычного шрифта для статистики</summary>
        public const int NormalFontSize = 10;

        /// <summary>Размер большого шрифта для сообщения о старте</summary>
        public const int LargeFontSize = 20;

        /// <summary>Смещение тени текста в пикселях</summary>
        public const int ShadowOffset = 2;

        /// <summary>Толщина рамки игрового поля</summary>
        public const int BorderThickness = 2;

        /// <summary>Толщина обводки блока</summary>
        public const int BlockBorderThickness = 1;

        /// <summary>Смещение рамки для центрирования</summary>
        public const int BorderOffset = 1;

        /// <summary>Координата X левой колонки с легендой</summary>
        public const int LeftColumnX = 10;

        /// <summary>Координата X центральной колонки со статистикой</summary>
        public const int CenterColumnX = 250;

        /// <summary>Координата X правой колонки с управлением</summary>
        public const int RightColumnX = 500;

        /// <summary>Половина размера кружка усиления</summary>
        public const int PowerUpHalfSize = 5;

        /// <summary>Размер шрифта для отображения здоровья на блоках</summary>
        public const int HealthFontSize = 8;

        /// <summary>Количество звезд на фоновом изображении</summary>
        public const int StarCount = 100;
    }
}
