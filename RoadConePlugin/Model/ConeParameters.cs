using System;
using System.Collections.Generic;

namespace Model
{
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
        /// Ширина квадратного основания A (мм).
        /// </summary>
        private double _baseWidth;

        /// <summary>
        /// Диаметр нижнего основания конуса D (мм).
        /// </summary>
        private double _coneDiameter;

        /// <summary>
        /// Толщина основания T (мм).
        /// </summary>
        private double _baseThickness;

        /// <summary>
        /// Высота конуса H (мм).
        /// </summary>
        private double _coneHeight;

        /// <summary>
        /// Угол уклона конуса Alpha (градусы).
        /// </summary>
        private double _slopeAngle;

        /// <summary>
        /// Толщина стенки S (мм).
        /// </summary>
        private double _wallThickness;

        /// <summary>
        /// Словарь ошибок валидации по типам параметров.
        /// </summary>
        private Dictionary<ParameterType, string> _errors;

        /// <summary>
        /// //TODO: RSDN
        /// Инициализирует новый экземпляр класса <see cref="ConeParameters"/> значениями по умолчанию.
        /// </summary>
        public ConeParameters()
        {
            _baseWidth = 300.0;
            _coneDiameter = 220.0;
            _baseThickness = 20.0;
            _coneHeight = 500.0;
            _slopeAngle = 9.0;
            _wallThickness = 4.0;
            _errors = new Dictionary<ParameterType, string>();
        }

        //TODO: если свойство не выполняет проверок (кстати, почему?), то оно должно
        //TODO: быть выполнено в виде автосвойств
        //TODO: autoprops
        /// <summary>
        /// Возвращает или задает ширину квадратного основания A (от 200 до 600 мм).
        /// </summary>
        public double BaseWidth
        {
            get { return _baseWidth; }
            set { _baseWidth = value; }
        }

        //TODO: autoprops
        /// <summary>
        /// Возвращает или задает диаметр нижнего основания конуса D (от 150 до 400 мм).
        /// </summary>
        public double ConeDiameter
        {
            get { return _coneDiameter; }
            set { _coneDiameter = value; }
        }

        //TODO: autoprops
        /// <summary>
        /// Возвращает или задает толщину основания T (от 10 до 50 мм).
        /// </summary>
        public double BaseThickness
        {
            get { return _baseThickness; }
            set { _baseThickness = value; }
        }

        //TODO: autoprops
        /// <summary>
        /// Возвращает или задает высоту конуса H (от 300 до 800 мм).
        /// </summary>
        public double ConeHeight
        {
            get { return _coneHeight; }
            set { _coneHeight = value; }
        }

        //TODO: autoprops
        /// <summary>
        /// Возвращает или задает угол уклона конуса Alpha (от 7,5 до 12,5 градусов).
        /// </summary>
        public double SlopeAngle
        {
            get { return _slopeAngle; }
            set { _slopeAngle = value; }
        }

        //TODO: autoprops
        /// <summary>
        /// Возвращает или задает толщину стенки S (от 2 до 10 мм).
        /// </summary>
        public double WallThickness
        {
            get { return _wallThickness; }
            set { _wallThickness = value; }
        }

        /// <summary>
        /// Возвращает словарь возникших ошибок валидации.
        /// </summary>
        public Dictionary<ParameterType, string> Errors
        {
            get { return _errors; }
        }

        /// <summary>
        /// Выполняет проверку всех параметров на соответствие границам и геометрическим зависимостям.
        /// </summary>
        /// <returns>Возвращает true, если ошибок нет; иначе false.</returns>
        public bool Validate()
        {
            _errors.Clear();

            CheckRange(
                ParameterType.BaseWidth,
                _baseWidth,
                200.0,
                600.0,
                "Ширина квадратного основания A: значение выходит за допустимые границы (от 200 до 600 мм)");

            CheckRange(
                ParameterType.ConeDiameter,
                _coneDiameter,
                150.0,
                400.0,
                "Диаметр нижнего основания конуса D: значение выходит за допустимые границы (от 150 до 400 мм)");

            CheckRange(
                ParameterType.BaseThickness,
                _baseThickness,
                10.0,
                50.0,
                "Толщина основания T: значение выходит за допустимые границы (от 10 до 50 мм)");

            CheckRange(
                ParameterType.ConeHeight,
                _coneHeight,
                300.0,
                800.0,
                "Высота конуса H: значение выходит за допустимые границы (от 300 до 800 мм)");

            CheckRange(
                ParameterType.SlopeAngle,
                _slopeAngle,
                7.5,
                12.5,
                "Угол уклона конуса Alpha: значение выходит за допустимые границы (от 7,5 до 12,5 градусов)");

            CheckRange(
                ParameterType.WallThickness,
                _wallThickness,
                2.0,
                10.0,
                "Толщина стенки S: значение выходит за допустимые границы (от 2 до 10 мм)");

            if (!_errors.ContainsKey(ParameterType.BaseWidth)
                && !_errors.ContainsKey(ParameterType.ConeDiameter))
            {
                if (_coneDiameter + _margin > _baseWidth)
                {
                    string baseMessage = "Нарушено условие размещения конуса на плите (D + 20 <= A): "
                        + "диаметр D не помещается на основании шириной A с учетом технологического отступа 10 мм с каждой стороны";
                    _errors[ParameterType.BaseWidth] = baseMessage;
                    _errors[ParameterType.ConeDiameter] = baseMessage;
                }
            }

            if (!_errors.ContainsKey(ParameterType.ConeDiameter)
                && !_errors.ContainsKey(ParameterType.ConeHeight)
                && !_errors.ContainsKey(ParameterType.SlopeAngle))
            {
                double topDiameter = CalculateTopDiameter();
                if (topDiameter < _minTopDiameter || topDiameter > _maxTopDiameter)
                {
                    string topMessage = "Нарушено условие геометрии вершины: "
                        + "расчетный наружный диаметр вершины выходит за пределы ГОСТ (от 45 до 75 мм)";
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
            double angleInRadians = _slopeAngle * Math.PI / 180.0;
            return _coneDiameter - (2.0 * _coneHeight * Math.Tan(angleInRadians));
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

