namespace Model
{
    /// <summary>
    /// Перечисление изменяемых параметров дорожного конуса.
    /// </summary>
    public enum ParameterType
    {
        /// <summary>
        /// Ширина квадратного основания A.
        /// </summary>
        BaseWidth,

        /// <summary>
        /// Диаметр нижнего основания конуса D.
        /// </summary>
        ConeDiameter,

        /// <summary>
        /// Толщина основания T.
        /// </summary>
        BaseThickness,

        /// <summary>
        /// Высота конуса H.
        /// </summary>
        ConeHeight,

        /// <summary>
        /// Угол уклона конуса Alpha.
        /// </summary>
        SlopeAngle,

        /// <summary>
        /// Толщина стенки S.
        /// </summary>
        WallThickness,
    }
}

