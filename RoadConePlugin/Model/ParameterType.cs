namespace Model
{
    /// <summary>
    /// Перечисление геометрических параметров дорожного конуса.
    /// </summary>
    public enum ParameterType
    {
        /// <summary>
        /// Ширина (размер) основания A.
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
        /// Толщина стенки конуса S.
        /// </summary>
        WallThickness,

        /// <summary>
        /// Диаметр крепежных отверстий d.
        /// </summary>
        MountingHoleDiameter,
    }
}
