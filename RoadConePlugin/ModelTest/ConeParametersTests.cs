namespace Model.Tests
{
    using NUnit.Framework;

    //TODO: XML в тестах не нужен, нужны атрибуты с нормальными сутевыми названиями тестов для корректного отображения в тест эксплорере +
    [TestFixture]
    public class ConeParametersTests
    {
        [TestCase(TestName = "Установка значений параметров по умолчанию в конструкторе")]
        public void Constructor_DefaultValues_SetsExpectedProperties()
        {
            var parameters = new ConeParameters();

            Assert.That(parameters.BaseWidth, Is.EqualTo(300.0));
            Assert.That(parameters.ConeDiameter, Is.EqualTo(220.0));
            Assert.That(parameters.BaseThickness, Is.EqualTo(20.0));
            Assert.That(parameters.ConeHeight, Is.EqualTo(500.0));
            Assert.That(parameters.SlopeAngle, Is.EqualTo(9.0));
            Assert.That(parameters.WallThickness, Is.EqualTo(4.0));
            Assert.That(parameters.BaseShape, Is.EqualTo(BaseShapeType.Square));
            Assert.That(parameters.HasMountingHoles, Is.False);
            Assert.That(parameters.MountingHoleDiameter, Is.EqualTo(11.0));
        }

        [TestCase(TestName = "Успешная валидация корректных параметров по умолчанию")]
        public void Validate_DefaultParameters_ReturnsTrue()
        {
            var parameters = new ConeParameters();

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.True);
            Assert.That(parameters.Errors, Is.Empty);
        }

        [TestCase(TestName = "Расчет наружного диаметра вершины конуса при параметрах по умолчанию")]
        public void CalculateTopDiameter_DefaultParameters_ReturnsExpectedValue()
        {
            var parameters = new ConeParameters();

            double topDiameter = parameters.CalculateTopDiameter();

            Assert.That(topDiameter, Is.EqualTo(61.615).Within(0.01));
        }

        [TestCase(199.9, TestName = "Размер основания A меньше нижней границы (199,9 мм)")]
        [TestCase(600.1, TestName = "Размер основания A больше верхней границы (600,1 мм)")]
        [TestCase(double.NaN, TestName = "Размер основания A не является числом (NaN)")]
        public void Validate_BaseWidthOutOfRange_ReturnsFalseWithError(double invalidWidth)
        {
            var parameters = new ConeParameters { BaseWidth = invalidWidth };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseWidth), Is.True);
        }

        [TestCase(149.9, TestName = "Диаметр основания D меньше нижней границы (149,9 мм)")]
        [TestCase(400.1, TestName = "Диаметр основания D больше верхней границы (400,1 мм)")]
        [TestCase(double.NaN, TestName = "Диаметр основания D не является числом (NaN)")]
        public void Validate_ConeDiameterOutOfRange_ReturnsFalseWithError(double invalidDiameter)
        {
            var parameters = new ConeParameters { ConeDiameter = invalidDiameter };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeDiameter), Is.True);
        }

        [TestCase(9.9, TestName = "Толщина основания T меньше нижней границы (9,9 мм)")]
        [TestCase(50.1, TestName = "Толщина основания T больше верхней границы (50,1 мм)")]
        [TestCase(double.NaN, TestName = "Толщина основания T не является числом (NaN)")]
        public void Validate_BaseThicknessOutOfRange_ReturnsFalseWithError(double invalidThickness)
        {
            var parameters = new ConeParameters { BaseThickness = invalidThickness };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseThickness), Is.True);
        }

        [TestCase(299.9, TestName = "Высота конуса H меньше нижней границы (299,9 мм)")]
        [TestCase(800.1, TestName = "Высота конуса H больше верхней границы (800,1 мм)")]
        [TestCase(double.NaN, TestName = "Высота конуса H не является числом (NaN)")]
        public void Validate_ConeHeightOutOfRange_ReturnsFalseWithError(double invalidHeight)
        {
            var parameters = new ConeParameters { ConeHeight = invalidHeight };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeHeight), Is.True);
        }

        [TestCase(7.4, TestName = "Угол уклона Alpha меньше нижней границы (7,4 град)")]
        [TestCase(12.6, TestName = "Угол уклона Alpha больше верхней границы (12,6 град)")]
        [TestCase(double.NaN, TestName = "Угол уклона Alpha не является числом (NaN)")]
        public void Validate_SlopeAngleOutOfRange_ReturnsFalseWithError(double invalidAngle)
        {
            var parameters = new ConeParameters { SlopeAngle = invalidAngle };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.SlopeAngle), Is.True);
        }

        [TestCase(1.9, TestName = "Толщина стенки S меньше нижней границы (1,9 мм)")]
        [TestCase(10.1, TestName = "Толщина стенки S больше верхней границы (10,1 мм)")]
        [TestCase(double.NaN, TestName = "Толщина стенки S не является числом (NaN)")]
        public void Validate_WallThicknessOutOfRange_ReturnsFalseWithError(double invalidWall)
        {
            var parameters = new ConeParameters { WallThickness = invalidWall };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.WallThickness), Is.True);
        }

        [TestCase(5.9, TestName = "Диаметр отверстий d меньше нижней границы (5,9 мм)")]
        [TestCase(20.1, TestName = "Диаметр отверстий d больше верхней границы (20,1 мм)")]
        [TestCase(double.NaN, TestName = "Диаметр отверстий d не является числом (NaN)")]
        public void Validate_MountingHoleDiameterOutOfRange_ReturnsFalseWithError(double invalidHole)
        {
            var parameters = new ConeParameters
            {
                HasMountingHoles = true,
                MountingHoleDiameter = invalidHole,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.MountingHoleDiameter), Is.True);
        }

        [TestCase(TestName = "Игнорирование невалидного диаметра отверстий d при выключенных отверстиях")]
        public void Validate_DisabledMountingHolesWithInvalidDiameter_ReturnsTrue()
        {
            var parameters = new ConeParameters
            {
                HasMountingHoles = false,
                MountingHoleDiameter = double.NaN,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.True);
        }

        [TestCase(TestName = "Успешная валидация при включенных отверстиях и измененной форме основания")]
        public void Validate_EnabledMountingHolesAndCustomShape_ReturnsTrue()
        {
            var parameters = new ConeParameters
            {
                BaseShape = BaseShapeType.Octagonal,
                HasMountingHoles = true,
                MountingHoleDiameter = 11.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.True);
        }

        [TestCase(TestName = "Нарушение условия размещения отверстий на плите (D + 2*d + 8 > A)")]
        public void Validate_MountingHolesExceedBaseMargin_ReturnsFalseForDependentParameters()
        {
            var parameters = new ConeParameters
            {
                BaseWidth = 245.0,
                ConeDiameter = 220.0,
                HasMountingHoles = true,
                MountingHoleDiameter = 12.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseWidth), Is.True);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeDiameter), Is.True);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.MountingHoleDiameter), Is.True);
        }

        [TestCase(TestName = "Нарушение условия размещения конуса на плите (D + 20 > A)")]
        public void Validate_ConeDiameterExceedsBaseMargin_ReturnsFalseForBothParameters()
        {
            var parameters = new ConeParameters
            {
                BaseWidth = 230.0,
                ConeDiameter = 220.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseWidth), Is.True);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeDiameter), Is.True);
        }

        [TestCase(TestName = "Граничное выполнение условия размещения конуса на плите (D + 20 = A)")]
        public void Validate_ConeDiameterAtExactBaseMargin_ReturnsTrue()
        {
            var parameters = new ConeParameters
            {
                BaseWidth = 240.0,
                ConeDiameter = 220.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.True);
        }

        [TestCase(TestName = "Расчетный диаметр вершины меньше минимального по ГОСТ (< 45 мм)")]
        public void Validate_TopDiameterBelowMinimum_ReturnsFalseForDependentParameters()
        {
            var parameters = new ConeParameters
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

        [TestCase(TestName = "Расчетный диаметр вершины больше максимального по ГОСТ (> 75 мм)")]
        public void Validate_TopDiameterAboveMaximum_ReturnsFalseForDependentParameters()
        {
            var parameters = new ConeParameters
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

        [TestCase(TestName = "Пропуск проверки зависимостей при невалидных границах A и D")]
        public void Validate_InvalidIndependentParameters_SkipsDependencyChecks()
        {
            var parameters = new ConeParameters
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

        [TestCase(TestName = "Пропуск проверки отступа на плите при невалидном диаметре D")]
        public void Validate_ValidBaseWidthAndInvalidConeDiameter_SkipsBaseMarginCheck()
        {
            var parameters = new ConeParameters
            {
                ConeDiameter = 100.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.BaseWidth), Is.False);
        }

        [TestCase(TestName = "Пропуск проверки вершины при невалидном угле уклона Alpha")]
        public void Validate_ValidDiameterAndHeightWithInvalidAngle_SkipsTopDiameterCheck()
        {
            var parameters = new ConeParameters
            {
                SlopeAngle = 5.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.SlopeAngle), Is.True);
        }

        [TestCase(TestName = "Пропуск проверки вершины при невалидной высоте конуса H")]
        public void Validate_ValidDiameterWithInvalidHeight_SkipsTopDiameterCheck()
        {
            var parameters = new ConeParameters
            {
                ConeHeight = 100.0,
            };

            bool isValid = parameters.Validate();

            Assert.That(isValid, Is.False);
            Assert.That(parameters.Errors.ContainsKey(ParameterType.ConeHeight), Is.True);
        }
    }
}

