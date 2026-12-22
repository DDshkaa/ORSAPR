using Microsoft.VisualStudio.TestTools.UnitTesting;
using Model;

namespace Model.Tests
{
    /// <summary>
    /// Модульные тесты для проверки бизнес-логики и валидации класса <see cref="ConeParameters"/>.
    /// </summary>
    [TestClass]
    public class ConeParametersTests
    {
        /// <summary>
        /// Проверяет, что конструктор инициализирует параметры корректными значениями по умолчанию.
        /// </summary>
        [TestMethod]
        public void Validate_DefaultParameters_ReturnsTrue()
        {
            ConeParameters parameters = new ConeParameters();

            bool isValid = parameters.Validate();

            Assert.IsTrue(isValid);
            Assert.AreEqual(0, parameters.Errors.Count);
        }

        /// <summary>
        /// Проверяет корректность вычисления наружного диаметра вершины конуса.
        /// </summary>
        [TestMethod]
        public void CalculateTopDiameter_DefaultParameters_ReturnsExpectedValue()
        {
            ConeParameters parameters = new ConeParameters();

            double topDiameter = parameters.CalculateTopDiameter();

            Assert.AreEqual(61.615, topDiameter, 0.01);
        }

        /// <summary>
        /// Проверяет валидацию ширины основания A при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidWidth">Некорректное значение ширины основания A.</param>
        [TestMethod]
        [DataRow(199.9)]
        [DataRow(600.1)]
        [DataRow(double.NaN)]
        public void Validate_BaseWidthOutOfRange_ReturnsFalseWithError(double invalidWidth)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.BaseWidth = invalidWidth;

            bool isValid = parameters.Validate();

            Assert.IsFalse(isValid);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.BaseWidth));
        }

        /// <summary>
        /// Проверяет валидацию диаметра основания конуса D при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidDiameter">Некорректное значение диаметра D.</param>
        [TestMethod]
        [DataRow(149.9)]
        [DataRow(400.1)]
        [DataRow(double.NaN)]
        public void Validate_ConeDiameterOutOfRange_ReturnsFalseWithError(double invalidDiameter)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.ConeDiameter = invalidDiameter;

            bool isValid = parameters.Validate();

            Assert.IsFalse(isValid);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.ConeDiameter));
        }

        /// <summary>
        /// Проверяет валидацию толщины основания T при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidThickness">Некорректное значение толщины T.</param>
        [TestMethod]
        [DataRow(9.9)]
        [DataRow(50.1)]
        [DataRow(double.NaN)]
        public void Validate_BaseThicknessOutOfRange_ReturnsFalseWithError(double invalidThickness)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.BaseThickness = invalidThickness;

            bool isValid = parameters.Validate();

            Assert.IsFalse(isValid);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.BaseThickness));
        }

        /// <summary>
        /// Проверяет валидацию высоты конуса H при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidHeight">Некорректное значение высоты H.</param>
        [TestMethod]
        [DataRow(299.9)]
        [DataRow(800.1)]
        [DataRow(double.NaN)]
        public void Validate_ConeHeightOutOfRange_ReturnsFalseWithError(double invalidHeight)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.ConeHeight = invalidHeight;

            bool isValid = parameters.Validate();

            Assert.IsFalse(isValid);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.ConeHeight));
        }

        /// <summary>
        /// Проверяет валидацию угла уклона Alpha при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidAngle">Некорректное значение угла Alpha.</param>
        [TestMethod]
        [DataRow(7.4)]
        [DataRow(12.6)]
        [DataRow(double.NaN)]
        public void Validate_SlopeAngleOutOfRange_ReturnsFalseWithError(double invalidAngle)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.SlopeAngle = invalidAngle;

            bool isValid = parameters.Validate();

            Assert.IsFalse(isValid);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.SlopeAngle));
        }

        /// <summary>
        /// Проверяет валидацию толщины стенки S при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidWall">Некорректное значение толщины стенки S.</param>
        [TestMethod]
        [DataRow(1.9)]
        [DataRow(10.1)]
        [DataRow(double.NaN)]
        public void Validate_WallThicknessOutOfRange_ReturnsFalseWithError(double invalidWall)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.WallThickness = invalidWall;

            bool isValid = parameters.Validate();

            Assert.IsFalse(isValid);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.WallThickness));
        }

        /// <summary>
        /// Проверяет условие размещения конуса на плите.
        /// </summary>
        [TestMethod]
        public void Validate_ConeDiameterExceedsBaseMargin_ReturnsFalseForBothParameters()
        {
            ConeParameters parameters = new ConeParameters
            {
                BaseWidth = 230.0,
                ConeDiameter = 220.0,
            };

            bool isValid = parameters.Validate();

            Assert.IsFalse(isValid);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.BaseWidth));
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.ConeDiameter));
        }

        /// <summary>
        /// Проверяет граничное выполнение условия размещения конуса на плите (D + 20 == A).
        /// </summary>
        [TestMethod]
        public void Validate_ConeDiameterAtExactBaseMargin_ReturnsTrue()
        {
            ConeParameters parameters = new ConeParameters
            {
                BaseWidth = 240.0,
                ConeDiameter = 220.0,
            };

            bool isValid = parameters.Validate();

            Assert.IsTrue(isValid);
        }

        /// <summary>
        /// Проверяет условие геометрии вершины при диаметре вершины меньше 45 мм.
        /// </summary>
        [TestMethod]
        public void Validate_TopDiameterBelowMinimum_ReturnsFalseForDependentParameters()
        {
            ConeParameters parameters = new ConeParameters
            {
                ConeDiameter = 200.0,
                ConeHeight = 500.0,
                SlopeAngle = 10.0,
            };

            bool isValid = parameters.Validate();

            Assert.IsFalse(isValid);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.ConeDiameter));
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.ConeHeight));
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.SlopeAngle));
        }

        /// <summary>
        /// Проверяет условие геометрии вершины при диаметре вершины больше 75 мм.
        /// </summary>
        [TestMethod]
        public void Validate_TopDiameterAboveMaximum_ReturnsFalseForDependentParameters()
        {
            ConeParameters parameters = new ConeParameters
            {
                ConeDiameter = 250.0,
                ConeHeight = 500.0,
                SlopeAngle = 8.0,
            };

            bool isValid = parameters.Validate();

            Assert.IsFalse(isValid);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.ConeDiameter));
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.ConeHeight));
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.SlopeAngle));
        }

        /// <summary>
        /// Проверяет, что конструктор устанавливает ожидаемые значения свойств по умолчанию.
        /// </summary>
        [TestMethod]
        public void Constructor_DefaultValues_SetsExpectedProperties()
        {
            ConeParameters parameters = new ConeParameters();

            Assert.AreEqual(300.0, parameters.BaseWidth);
            Assert.AreEqual(220.0, parameters.ConeDiameter);
            Assert.AreEqual(20.0, parameters.BaseThickness);
            Assert.AreEqual(500.0, parameters.ConeHeight);
            Assert.AreEqual(9.0, parameters.SlopeAngle);
            Assert.AreEqual(4.0, parameters.WallThickness);
        }
    }
}
