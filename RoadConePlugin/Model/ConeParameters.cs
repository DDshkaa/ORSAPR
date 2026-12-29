namespace Model
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Класс хранения и валидации параметров дорожного конуса.
    /// </summary>
    public class ConeParameters
    {
        /// <summary>
        /// Суммарный технологический отступ конуса от краев плиты (мм).
        /// </summary>
        private readonly double _margin = 20.0;

        /// <summary>
        /// Минимально допустимый наружный диаметр вершины по ГОСТ 32758-2014 (мм).
        /// </summary>
        private readonly double _minTopDiameter = 45.0;

        /// <summary>
        /// Максимально допустимый наружный диаметр вершины по ГОСТ 32758-2014 (мм).
        /// </summary>
        private readonly double _maxTopDiameter = 75.0;

        /// <summary>
        /// Минимальный суммарный зазор вокруг крепежного отверстия по радиусу (мм).
        /// </summary>
        private readonly double _holeClearance = 4.0;

        /// <summary>
        /// Словарь ошибок валидации по типам параметров.
        /// </summary>
        private Dictionary<ParameterType, string> _errors;

        //TODO: RSDN +
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ConeParameters"/>
        /// значениями по умолчанию.
        /// </summary>
        public ConeParameters()
        {
            BaseWidth = 300.0;
            ConeDiameter = 220.0;
            BaseThickness = 20.0;
            ConeHeight = 500.0;
            SlopeAngle = 9.0;
            WallThickness = 4.0;
            BaseShape = BaseShapeType.Square;
            HasMountingHoles = false;
            MountingHoleDiameter = 11.0;
            _errors = new Dictionary<ParameterType, string>();
        }

        //TODO: если свойство не выполняет проверок (кстати, почему?), то оно должно
        //TODO: быть выполнено в виде автосвойств +
        //TODO: autoprops +
        /// <summary>
        /// Возвращает или задает размер основания A (от 200 до 600 мм).
        /// </summary>
        public double BaseWidth { get; set; }

        //TODO: autoprops +
        /// <summary>
        /// Возвращает или задает диаметр нижнего основания конуса D (от 150 до 400 мм).
        /// </summary>
        public double ConeDiameter { get; set; }

        //TODO: autoprops +
        /// <summary>
        /// Возвращает или задает толщину основания T (от 10 до 50 мм).
        /// </summary>
        public double BaseThickness { get; set; }

        //TODO: autoprops +
        /// <summary>
        /// Возвращает или задает высоту конуса H (от 300 до 800 мм).
        /// </summary>
        public double ConeHeight { get; set; }

        //TODO: autoprops +
        /// <summary>
        /// Возвращает или задает угол уклона конуса Alpha (от 7,5 до 12,5 градусов).
        /// </summary>
        public double SlopeAngle { get; set; }

        //TODO: autoprops +
        /// <summary>
        /// Возвращает или задает толщину стенки S (от 2 до 10 мм).
        /// </summary>
        public double WallThickness { get; set; }

        /// <summary>
        /// Возвращает или задает форму основания дорожного конуса.
        /// </summary>
        public BaseShapeType BaseShape { get; set; }

        /// <summary>
        /// Возвращает или задает признак наличия крепежных отверстий и скругления углов.
        /// </summary>
        public bool HasMountingHoles { get; set; }

        /// <summary>
        /// Возвращает или задает диаметр крепежных отверстий d (от 6 до 20 мм).
        /// </summary>
        public double MountingHoleDiameter { get; set; }

        /// <summary>
        /// Возвращает словарь возникших ошибок валидации.
        /// </summary>
        public Dictionary<ParameterType, string> Errors
        {
            get { return _errors; }
        }

        /// <summary>
        /// Выполняет проверку всех параметров на соответствие границам и зависимостям.
        /// </summary>
        /// <returns>Возвращает true, если ошибок нет; иначе false.</returns>
        public bool Validate()
        {
            _errors.Clear();

            CheckRange(
                ParameterType.BaseWidth,
                BaseWidth,
                200.0,
                600.0,
                "Размер основания A: значение выходит за допустимые границы (от 200 до 600 мм)");

            CheckRange(
                ParameterType.ConeDiameter,
                ConeDiameter,
                150.0,
                400.0,
                "Диаметр нижнего основания конуса D: "
                + "значение выходит за допустимые границы (от 150 до 400 мм)");

            CheckRange(
                ParameterType.BaseThickness,
                BaseThickness,
                10.0,
                50.0,
                "Толщина основания T: значение выходит за допустимые границы (от 10 до 50 мм)");

            CheckRange(
                ParameterType.ConeHeight,
                ConeHeight,
                300.0,
                800.0,
                "Высота конуса H: значение выходит за допустимые границы (от 300 до 800 мм)");

            CheckRange(
                ParameterType.SlopeAngle,
                SlopeAngle,
                7.5,
                12.5,
                "Угол уклона конуса Alpha: "
                + "значение выходит за допустимые границы (от 7,5 до 12,5 градусов)");

            CheckRange(
                ParameterType.WallThickness,
                WallThickness,
                2.0,
                10.0,
                "Толщина стенки S: значение выходит за допустимые границы (от 2 до 10 мм)");

            if (HasMountingHoles)
            {
                CheckRange(
                    ParameterType.MountingHoleDiameter,
                    MountingHoleDiameter,
                    6.0,
                    20.0,
                    "Диаметр крепежных отверстий d: "
                    + "значение выходит за допустимые границы (от 6 до 20 мм)");
            }

            if (!_errors.ContainsKey(ParameterType.BaseWidth)
                && !_errors.ContainsKey(ParameterType.ConeDiameter))
            {
                if (ConeDiameter + _margin > BaseWidth)
                {
                    string baseMessage =
                        "Нарушено условие размещения конуса на плите (D + 20 <= A): "
                        + "диаметр D не помещается на основании размером A с учетом отступа 10 мм";
                    _errors[ParameterType.BaseWidth] = baseMessage;
                    _errors[ParameterType.ConeDiameter] = baseMessage;
                }
                else if (HasMountingHoles
                    && !_errors.ContainsKey(ParameterType.MountingHoleDiameter)
                    && ConeDiameter + (2.0 * (MountingHoleDiameter + _holeClearance)) > BaseWidth)
                {
                    string holeMessage =
                        "Нарушено условие размещения отверстий (D + 2*d + 8 <= A): "
                        + "отверстия пересекают конус или выходят за край основания";
                    _errors[ParameterType.BaseWidth] = holeMessage;
                    _errors[ParameterType.ConeDiameter] = holeMessage;
                    _errors[ParameterType.MountingHoleDiameter] = holeMessage;
                }
            }

            if (!_errors.ContainsKey(ParameterType.ConeDiameter)
                && !_errors.ContainsKey(ParameterType.ConeHeight)
                && !_errors.ContainsKey(ParameterType.SlopeAngle))
            {
                double topDiameter = CalculateTopDiameter();
                if (topDiameter < _minTopDiameter || topDiameter > _maxTopDiameter)
                {
                    string topMessage =
                        "Нарушено условие геометрии вершины: "
                        + "расчетный диаметр вершины выходит за пределы ГОСТ (от 45 до 75 мм)";
                    _errors[ParameterType.ConeDiameter] = topMessage;
                    _errors[ParameterType.ConeHeight] = topMessage;
                    _errors[ParameterType.SlopeAngle] = topMessage;
                }
            }

            return _errors.Count == 0;
        }

        /// <summary>
        /// Вычисляет наружный диаметр вершины конуса по формуле D - 2 * H * tan(Alpha).
        /// </summary>
        /// <returns>Расчетный наружный диаметр вершины (мм).</returns>
        public double CalculateTopDiameter()
        {
            double angleInRadians = SlopeAngle * Math.PI / 180.0;
            return ConeDiameter - (2.0 * ConeHeight * Math.Tan(angleInRadians));
        }

        /// <summary>
        /// Проверяет попадание значения параметра в заданный диапазон [min; max].
        /// </summary>
        /// <param name="type">Тип проверяемого параметра.</param>
        /// <param name="value">Текущее значение параметра.</param>
        /// <param name="min">Минимальная граница.</param>
        /// <param name="max">Максимальная граница.</param>
        /// <param name="errorMessage">Текст сообщения об ошибке.</param>
        private void CheckRange(
            ParameterType type,
            double value,
            double min,
            double max,
            string errorMessage)
        {
            if (double.IsNaN(value) || value < min || value > max)
            {
                _errors[type] = errorMessage;
            }
        }
    }
}
