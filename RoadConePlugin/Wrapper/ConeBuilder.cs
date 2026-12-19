using Kompas6Constants3D;
using Model;

namespace Wrapper
{
    /// <summary>
    /// Класс-строитель трехмерной модели дорожного конуса.
    /// </summary>
    public class ConeBuilder
    {
        /// <summary>
        /// Объект-обертка для взаимодействия с API КОМПАС-3D.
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
        /// Выполняет пошаговое построение модели дорожного конуса по заданным параметрам.
        /// </summary>
        /// <param name="parameters">Объект проверенных параметров конуса.</param>
        public void Build(ConeParameters parameters)
        {
            _wrapper.OpenCAD();
            _wrapper.CreateDocument3D();

            BuildCone(
                parameters.ConeDiameter,
                parameters.ConeHeight,
                parameters.SlopeAngle);

            CreateShell(parameters.WallThickness);

            BuildBase(
                parameters.BaseWidth,
                parameters.BaseThickness);

            CutThroughHole(
                parameters.ConeDiameter - (2.0 * parameters.WallThickness),
                parameters.BaseThickness);
        }

        /// <summary>
        /// Строит сплошную коническую часть с заданным углом уклона вертикально вверх от плиты.
        /// </summary>
        /// <param name="d">Диаметр нижнего основания конуса (мм).</param>
        /// <param name="h">Высота конуса (мм).</param>
        /// <param name="alpha">Угол уклона боковых стенок (градусы).</param>
        private void BuildCone(double d, double h, double alpha)
        {
            _wrapper.CreateSketch((short)Obj3dType.o3d_planeXOZ);
            _wrapper.CreateCircle(0.0, 0.0, d / 2.0);
            _wrapper.ExtrudeFace(h, alpha);
        }

        /// <summary>
        /// Преобразует сплошной конус в тонкостенную полую оболочку.
        /// </summary>
        /// <param name="s">Толщина стенки (мм).</param>
        private void CreateShell(double s)
        {
            _wrapper.ApplyShellOperation(s);
        }

        /// <summary>
        /// Строит нижнюю квадратную плиту основания под конусом (вниз на толщину T).
        /// </summary>
        /// <param name="a">Ширина квадратного основания (мм).</param>
        /// <param name="t">Толщина основания (мм).</param>
        private void BuildBase(double a, double t)
        {
            double halfWidth = a / 2.0;
            _wrapper.CreateSketch((short)Obj3dType.o3d_planeXOZ);
            _wrapper.CreateRectangle(-halfWidth, -halfWidth, halfWidth, halfWidth);
            _wrapper.ExtrudeFace(-t, 0.0);
        }

        /// <summary>
        /// Вырезает сквозное отверстие в плите основания под внутренним диаметром конуса.
        /// </summary>
        /// <param name="d">Внутренний диаметр нижнего основания конуса (мм).</param>
        /// <param name="t">Толщина основания (мм).</param>
        private void CutThroughHole(double d, double t)
        {
            _wrapper.CreateSketch((short)Obj3dType.o3d_planeXOZ);
            _wrapper.CreateCircle(0.0, 0.0, d / 2.0);
            _wrapper.CutExtrudeFace(t);
        }
    }
}
