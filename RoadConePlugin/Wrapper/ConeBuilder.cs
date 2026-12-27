namespace Wrapper
{
    using Kompas6Constants3D;
    using Model;
    using System;

    /// <summary>
    /// Класс-строитель трехмерной параметрической модели дорожного конуса в КОМПАС-3D.
    /// </summary>
    public class ConeBuilder
    {
        /// <summary>
        /// Экземпляр обертки над API КОМПАС-3D.
        /// </summary>
        private readonly KompasWrapper _wrapper;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ConeBuilder"/>.
        /// </summary>
        public ConeBuilder()
        {
            _wrapper = new KompasWrapper();
        }

        /// <summary>
        /// Выполняет полный цикл построения 3D-модели дорожного конуса по заданным параметрам.
        /// </summary>
        /// <param name="parameters">Валидированные параметры модели конуса.</param>
        public void Build(ConeParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            _wrapper.OpenCAD();
            _wrapper.CreateDocument3D();

            BuildConeBody(parameters);
            BuildBase(parameters);
            CutCenterHole(parameters);

            if (parameters.HasMountingHoles)
            {
                CutMountingHoles(parameters);
            }
        }

        /// <summary>
        /// Строит плиту основания выбранной формы выдавливанием вниз от плоскости XOZ.
        /// </summary>
        /// <param name="parameters">Параметры дорожного конуса.</param>
        private void BuildBase(ConeParameters parameters)
        {
            _wrapper.CreateSketch((short)Obj3dType.o3d_planeXOZ);

            double halfWidth = parameters.BaseWidth / 2.0;

            switch (parameters.BaseShape)
            {
                case BaseShapeType.Octagonal:
                    _wrapper.CreateOctagon(parameters.BaseWidth, parameters.HasMountingHoles);
                    break;

                case BaseShapeType.Circular:
                    _wrapper.CreateCircle(0.0, 0.0, halfWidth);
                    break;

                case BaseShapeType.Square:
                default:
                    if (parameters.HasMountingHoles)
                    {
                        double filletRadius = Math.Max(12.0, parameters.MountingHoleDiameter * 1.2);
                        _wrapper.CreateRoundedRectangle(halfWidth, filletRadius);
                    }
                    else
                    {
                        _wrapper.CreateRectangle(-halfWidth, -halfWidth, halfWidth, halfWidth);
                    }

                    break;
            }

            _wrapper.ExtrudeFace(-parameters.BaseThickness, 0.0);
        }

        /// <summary>
        /// Строит усеченную коническую часть и формирует ее тонкостенную оболочку.
        /// </summary>
        /// <param name="parameters">Параметры дорожного конуса.</param>
        private void BuildConeBody(ConeParameters parameters)
        {
            _wrapper.CreateSketch((short)Obj3dType.o3d_planeXOZ);

            double outerRadius = parameters.ConeDiameter / 2.0;
            _wrapper.CreateCircle(0.0, 0.0, outerRadius);

            _wrapper.ExtrudeFace(parameters.ConeHeight, parameters.SlopeAngle);
            _wrapper.ApplyShellOperation(parameters.WallThickness);
        }

        /// <summary>
        /// Прорезает центральное сквозное отверстие в плите под внутреннюю полость конуса.
        /// </summary>
        /// <param name="parameters">Параметры дорожного конуса.</param>
        private void CutCenterHole(ConeParameters parameters)
        {
            _wrapper.CreateSketch((short)Obj3dType.o3d_planeXOZ);

            double innerRadius = (parameters.ConeDiameter / 2.0) - parameters.WallThickness;
            _wrapper.CreateCircle(0.0, 0.0, innerRadius);

            _wrapper.CutExtrudeFace(parameters.BaseThickness + 2.0);
        }

        /// <summary>
        /// Прорезает четыре симметричных крепежных отверстия в основании конуса.
        /// </summary>
        /// <param name="parameters">Параметры дорожного конуса.</param>
        private void CutMountingHoles(ConeParameters parameters)
        {
            _wrapper.CreateSketch((short)Obj3dType.o3d_planeXOZ);

            double holeRadius = parameters.MountingHoleDiameter / 2.0;
            double midRadial = (parameters.ConeDiameter + parameters.BaseWidth) / 4.0;
            double offset = midRadial / Math.Sqrt(2.0);

            _wrapper.CreateCircle(offset, offset, holeRadius);
            _wrapper.CreateCircle(-offset, offset, holeRadius);
            _wrapper.CreateCircle(-offset, -offset, holeRadius);
            _wrapper.CreateCircle(offset, -offset, holeRadius);

            _wrapper.CutExtrudeFace(parameters.BaseThickness + 2.0);
        }
    }
}