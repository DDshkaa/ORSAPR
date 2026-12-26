namespace Model.Tests
{
    using NUnit.Framework;

    //TODO: XML в тестах не нужен, нужны атрибуты с нормальными сутевыми названиями тестов для корректного отображения в тест эксплорере
    /// <summary>
    /// Модульные тесты для проверки бизнес-логики и валидации класса <see cref="ConeParameters"/>.
    /// </summary>
    [TestFixture]
    public class ConeParametersTests
    {
        /// <summary>
        /// Проверяет, что конструктор устанавливает ожидаемые значения свойств по умолчанию.
        /// </summary>
        [Test]
        public void Constructor_DefaultValues_SetsExpectedProperties()
        {
            ConeParameters parameters = new ConeParameters();

            Assert.That(parameters.BaseWidth, Is.EqualTo(300.0));
            Assert.That(parameters.ConeDiameter, Is.EqualTo(220.0));
            Assert.That(parameters.BaseThickness, Is.EqualTo(20.0));
            Assert.That(parameters.ConeHeight, Is.EqualTo(500.0));
            Assert.That(parameters.SlopeAngle, Is.EqualTo(9.0));
            Assert.That(parameters.WallThickness, Is.EqualTo(4.0));
        }

        /// <summary>
        /// Проверяет, что конструктор инициализирует параметры корректными значениями по умолчанию.
        /// </summary>
        [Test]
        public void Validate_DefaultParameters_ReturnsTrue()
        {
            ConeParameters parameters = new ConeParameters();

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.True);
            Assert.That(parameters.Errors, Is.Empty);
        }

        /// <summary>
        /// Проверяет корректность вычисления наружного диаметра вершины конуса.
        /// </summary>
        [Test]
        public void CalculateTopDiameter_DefaultParameters_ReturnsExpectedValue()
        {
            ConeParameters parameters = new ConeParameters();

            double topDiameter = parameters.CalculateTopDiameter();

            Assert.That(topDiameter, Is.EqualTo(61.615).Within(0.01));
        }

        /// <summary>
        /// Проверяет валидацию ширины основания A при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidWidth">Некорректное значение ширины основания A.</param>
        [TestCase(199.9)]
        [TestCase(600.1)]
        [TestCase(double.NaN)]
        public void Validate_BaseWidthOutOfRange_ReturnsFalseWithError(double invalidWidth)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.BaseWidth = invalidWidth;

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseWidth), Is.True);
        }

        /// <summary>
        /// Проверяет валидацию диаметра основания конуса D при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidDiameter">Некорректное значение диаметра D.</param>
        [TestCase(149.9)]
        [TestCase(400.1)]
        [TestCase(double.NaN)]
        public void Validate_ConeDiameterOutOfRange_ReturnsFalseWithError(double invalidDiameter)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.ConeDiameter = invalidDiameter;

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeDiameter), Is.True);
        }

        /// <summary>
        /// Проверяет валидацию толщины основания T при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidThickness">Некорректное значение толщины T.</param>
        [TestCase(9.9)]
        [TestCase(50.1)]
        [TestCase(double.NaN)]
        public void Validate_BaseThicknessOutOfRange_ReturnsFalseWithError(double invalidThickness)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.BaseThickness = invalidThickness;

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseThickness), Is.True);
        }

        /// <summary>
        /// Проверяет валидацию высоты конуса H при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidHeight">Некорректное значение высоты H.</param>
        [TestCase(299.9)]
        [TestCase(800.1)]
        [TestCase(double.NaN)]
        public void Validate_ConeHeightOutOfRange_ReturnsFalseWithError(double invalidHeight)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.ConeHeight = invalidHeight;

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeHeight), Is.True);
        }

        /// <summary>
        /// Проверяет валидацию угла уклона Alpha при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidAngle">Некорректное значение угла Alpha.</param>
        [TestCase(7.4)]
        [TestCase(12.6)]
        [TestCase(double.NaN)]
        public void Validate_SlopeAngleOutOfRange_ReturnsFalseWithError(double invalidAngle)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.SlopeAngle = invalidAngle;

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.SlopeAngle), Is.True);
        }

        /// <summary>
        /// Проверяет валидацию толщины стенки S при выходе за допустимые границы.
        /// </summary>
        /// <param name="invalidWall">Некорректное значение толщины стенки S.</param>
        [TestCase(1.9)]
        [TestCase(10.1)]
        [TestCase(double.NaN)]
        public void Validate_WallThicknessOutOfRange_ReturnsFalseWithError(double invalidWall)
        {
            ConeParameters parameters = new ConeParameters();
            parameters.WallThickness = invalidWall;

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.WallThickness), Is.True);
        }

        /// <summary>
        /// Проверяет условие размещения конуса на плите.
        /// </summary>
        [Test]
        public void Validate_ConeDiameterExceedsBaseMargin_ReturnsFalseForBothParameters()
        {
            ConeParameters parameters = new ConeParameters
            {
                BaseWidth = 230.0,
                ConeDiameter = 220.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseWidth), Is.True);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeDiameter), Is.True);
        }

        /// <summary>
        /// Проверяет граничное выполнение условия размещения конуса на плите (D + 20 == A).
        /// </summary>
        [Test]
        public void Validate_ConeDiameterAtExactBaseMargin_ReturnsTrue()
        {
            ConeParameters parameters = new ConeParameters
            {
                BaseWidth = 240.0,
                ConeDiameter = 220.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.True);
        }

        /// <summary>
        /// Проверяет условие геометрии вершины при диаметре вершины меньше 45 мм.
        /// </summary>
        [Test]
        public void Validate_TopDiameterBelowMinimum_ReturnsFalseForDependentParameters()
        {
            ConeParameters parameters = new ConeParameters
            {
                ConeDiameter = 200.0,
                ConeHeight = 500.0,
                SlopeAngle = 10.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeDiameter), Is.True);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeHeight), Is.True);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.SlopeAngle), Is.True);
        }

        /// <summary>
        /// Проверяет условие геометрии вершины при диаметре вершины больше 75 мм.
        /// </summary>
        [Test]
        public void Validate_TopDiameterAboveMaximum_ReturnsFalseForDependentParameters()
        {
            ConeParameters parameters = new ConeParameters
            {
                ConeDiameter = 250.0,
                ConeHeight = 500.0,
                SlopeAngle = 8.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeDiameter), Is.True);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeHeight), Is.True);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.SlopeAngle), Is.True);
        }

        /// <summary>
        /// Проверяет пропуск проверки зависимостей, когда параметры уже не прошли проверку границ.
        /// </summary>
        [Test]
        public void Validate_InvalidIndependentParameters_SkipsDependencyChecks()
        {
            ConeParameters parameters = new ConeParameters
            {
                BaseWidth = 100.0,
                ConeDiameter = 100.0,
                ConeHeight = 100.0,
                SlopeAngle = 5.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseWidth), Is.True);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeDiameter), Is.True);
        }

        /// <summary>
        /// Проверяет пропуск проверки размещения на плите при невалидном диаметре основания D.
        /// </summary>
        [Test]
        public void Validate_ValidBaseWidthAndInvalidConeDiameter_SkipsBaseMarginCheck()
        {
            ConeParameters parameters = new ConeParameters
            {
                ConeDiameter = 100.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseWidth), Is.False);
        }

        /// <summary>
        /// Проверяет пропуск проверки диаметра вершины при невалидном угле уклона Alpha.
        /// </summary>
        [Test]
        public void Validate_ValidDiameterAndHeightWithInvalidAngle_SkipsTopDiameterCheck()
        {
            ConeParameters parameters = new ConeParameters
            {
                SlopeAngle = 5.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.SlopeAngle), Is.True);
        }

        /// <summary>
        /// Проверяет пропуск проверки диаметра вершины при невалидной высоте H.
        /// </summary>
        [Test]
        public void Validate_ValidDiameterWithInvalidHeight_SkipsTopDiameterCheck()
        {
            ConeParameters parameters = new ConeParameters
            {
                ConeHeight = 100.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeHeight), Is.True);
        }
    }
}
