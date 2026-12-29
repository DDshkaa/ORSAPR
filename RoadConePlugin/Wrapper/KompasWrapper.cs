namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using Kompas6API5;
    using Kompas6Constants3D;

    /// <summary>
    /// Класс-обертка для взаимодействия с API 5 САПР КОМПАС-3D.
    /// </summary>
    public class KompasWrapper
    {
        /// <summary>
        /// Главный интерфейс управления приложением КОМПАС-3D.
        /// </summary>
        private KompasObject _kompasObject;

        /// <summary>
        /// Интерфейс трехмерного документа детали.
        /// </summary>
        private ksDocument3D _document3D;

        /// <summary>
        /// Интерфейс компонента детали.
        /// </summary>
        private ksPart _part;

        /// <summary>
        /// Текущий редактируемый эскиз.
        /// </summary>
        private ksEntity _currentSketch;

        /// <summary>
        /// Текущее твердое тело для применения операции оболочки.
        /// </summary>
        private ksEntity _coneBodyEntity;

        /// <summary>
        /// Запускает процесс КОМПАС-3D или подключается к уже запущенной сессии САПР.
        /// </summary>
        public void OpenCAD()
        {
            if (_kompasObject != null)
            {
                try
                {
                    _kompasObject.Visible = true;
                    return;
                }
                catch
                {
                    _kompasObject = null;
                }
            }

            try
            {
                _kompasObject = (KompasObject)Marshal.GetActiveObject("KOMPAS.Application.5");
            }
            catch
            {
                Type kompasType = Type.GetTypeFromProgID("KOMPAS.Application.5");
                _kompasObject = (KompasObject)Activator.CreateInstance(kompasType);
            }

            if (_kompasObject != null)
            {
                _kompasObject.Visible = true;
                _kompasObject.ActivateControllerAPI();
            }
        }

        /// <summary>
        /// Создает новый пустой трехмерный документ детали.
        /// </summary>
        public void CreateDocument3D()
        {
            _document3D = (ksDocument3D)_kompasObject.Document3D();
            _document3D.Create(false, true);
            _part = (ksPart)_document3D.GetPart((short)Part_Type.pTop_Part);
        }

        /// <summary>
        /// Создает новый эскиз на выбранной стандартной ортогональной плоскости.
        /// </summary>
        /// <param name="planeType">Тип базовой плоскости (например, o3d_planeXOZ).</param>
        public void CreateSketch(short planeType)
        {
            ksEntity basePlane = (ksEntity)_part.GetDefaultEntity(planeType);
            _currentSketch = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_sketch);
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)_currentSketch.GetDefinition();
            sketchDef.SetPlane(basePlane);
            _currentSketch.Create();
        }

        /// <summary>
        /// Отрисовывает окружность в плоскости текущего эскиза.
        /// </summary>
        /// <param name="xc">Координата X центра окружности.</param>
        /// <param name="yc">Координата Y центра окружности.</param>
        /// <param name="rad">Радиус окружности (мм).</param>
        public void CreateCircle(double xc, double yc, double rad)
        {
            //TODO: RSDN +
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)_currentSketch.GetDefinition();
            ksDocument2D document2D = (ksDocument2D)sketchDef.BeginEdit();
            document2D.ksCircle(xc, yc, rad, 1);
            sketchDef.EndEdit();
        }

        /// <summary>
        /// Отрисовывает замкнутый прямоугольный контур в плоскости текущего эскиза.
        /// </summary>
        /// <param name="x1">Координата X левого нижнего угла.</param>
        /// <param name="y1">Координата Y левого нижнего угла.</param>
        /// <param name="x2">Координата X правого верхнего угла.</param>
        /// <param name="y2">Координата Y правого верхнего угла.</param>
        public void CreateRectangle(double x1, double y1, double x2, double y2)
        {
            //TODO: RSDN +
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)_currentSketch.GetDefinition();
            ksDocument2D document2D = (ksDocument2D)sketchDef.BeginEdit();
            document2D.ksLineSeg(x1, y1, x2, y1, 1);
            document2D.ksLineSeg(x2, y1, x2, y2, 1);
            document2D.ksLineSeg(x2, y2, x1, y2, 1);
            document2D.ksLineSeg(x1, y2, x1, y1, 1);
            sketchDef.EndEdit();
        }

        /// <summary>
        /// Отрисовывает замкнутый прямоугольный контур со скругленными углами.
        /// </summary>
        /// <param name="halfSize">Половина стороны квадрата (мм).</param>
        /// <param name="filletRadius">Радиус скругления углов (мм).</param>
        public void CreateRoundedRectangle(double halfSize, double filletRadius)
        {
            double r = Math.Min(filletRadius, halfSize * 0.4);
            double inner = halfSize - r;
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)_currentSketch.GetDefinition();
            ksDocument2D document2D = (ksDocument2D)sketchDef.BeginEdit();

            document2D.ksLineSeg(-inner, -halfSize, inner, -halfSize, 1);
            document2D.ksArcByPoint(inner, -inner, r, inner, -halfSize, halfSize, -inner, 1, 1);
            document2D.ksLineSeg(halfSize, -inner, halfSize, inner, 1);
            document2D.ksArcByPoint(inner, inner, r, halfSize, inner, inner, halfSize, 1, 1);
            document2D.ksLineSeg(inner, halfSize, -inner, halfSize, 1);
            document2D.ksArcByPoint(-inner, inner, r, -inner, halfSize, -halfSize, inner, 1, 1);
            document2D.ksLineSeg(-halfSize, inner, -halfSize, -inner, 1);
            document2D.ksArcByPoint(-inner, -inner, r, -halfSize, -inner, -inner, -halfSize, 1, 1);

            sketchDef.EndEdit();
        }

        /// <summary>
        /// Отрисовывает правильный восьмиугольник с заданным размером между гранями.
        /// </summary>
        /// <param name="widthAcrossFlats">Расстояние между параллельными гранями A (мм).</param>
        /// <param name="roundCorners">Признак скругления вершин восьмиугольника.</param>
        public void CreateOctagon(double widthAcrossFlats, bool roundCorners)
        {
            const int Sides = 8;
            double stepAngle = 2.0 * Math.PI / Sides;
            double startAngle = Math.PI / Sides;
            double outerRadius = (widthAcrossFlats / 2.0) / Math.Cos(startAngle);
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)_currentSketch.GetDefinition();
            ksDocument2D document2D = (ksDocument2D)sketchDef.BeginEdit();

            if (!roundCorners)
            {
                for (int i = 0; i < Sides; i++)
                {
                    double a1 = startAngle + (i * stepAngle);
                    double a2 = startAngle + ((i + 1) * stepAngle);
                    document2D.ksLineSeg(
                        outerRadius * Math.Cos(a1),
                        outerRadius * Math.Sin(a1),
                        outerRadius * Math.Cos(a2),
                        outerRadius * Math.Sin(a2),
                        1);
                }
            }
            else
            {
                double cornerFillet = widthAcrossFlats * 0.04;
                double halfCornerAngle = (Math.PI - stepAngle) / 2.0;
                double trimDist = cornerFillet / Math.Tan(halfCornerAngle);
                double centerOffset = cornerFillet / Math.Sin(halfCornerAngle);
                double[] vx = new double[Sides];
                double[] vy = new double[Sides];

                for (int i = 0; i < Sides; i++)
                {
                    double angle = startAngle + (i * stepAngle);
                    vx[i] = outerRadius * Math.Cos(angle);
                    vy[i] = outerRadius * Math.Sin(angle);
                }

                for (int i = 0; i < Sides; i++)
                {
                    int prev = (i + Sides - 1) % Sides;
                    int next = (i + 1) % Sides;

                    double dxPrev = vx[prev] - vx[i];
                    double dyPrev = vy[prev] - vy[i];
                    double lenPrev = Math.Sqrt((dxPrev * dxPrev) + (dyPrev * dyPrev));

                    double dxNext = vx[next] - vx[i];
                    double dyNext = vy[next] - vy[i];
                    double lenNext = Math.Sqrt((dxNext * dxNext) + (dyNext * dyNext));

                    double p1X = vx[i] + (dxPrev / lenPrev * trimDist);
                    double p1Y = vy[i] + (dyPrev / lenPrev * trimDist);
                    double p2X = vx[i] + (dxNext / lenNext * trimDist);
                    double p2Y = vy[i] + (dyNext / lenNext * trimDist);

                    double bisX = (dxPrev / lenPrev) + (dxNext / lenNext);
                    double bisY = (dyPrev / lenPrev) + (dyNext / lenNext);
                    double bisLen = Math.Sqrt((bisX * bisX) + (bisY * bisY));

                    double cx = vx[i] + (bisX / bisLen * centerOffset);
                    double cy = vy[i] + (bisY / bisLen * centerOffset);

                    document2D.ksArcByPoint(cx, cy, cornerFillet, p1X, p1Y, p2X, p2Y, 1, 1);

                    double nextP1X = vx[next] - (dxNext / lenNext * trimDist);
                    double nextP1Y = vy[next] - (dyNext / lenNext * trimDist);
                    document2D.ksLineSeg(p2X, p2Y, nextP1X, nextP1Y, 1);
                }
            }

            sketchDef.EndEdit();
        }

        /// <summary>
        /// Производит операцию твердотельного выдавливания контура текущего эскиза.
        /// </summary>
        /// <param name="length">Глубина выдавливания (мм). Отрицательное значение — вниз.</param>
        /// <param name="taperAngle">Угол уклона боковых стенок (градусы).</param>
        public void ExtrudeFace(double length, double taperAngle)
        {
            ksEntity extrudeEntity =
                (ksEntity)_part.NewEntity((short)Obj3dType.o3d_bossExtrusion);
            ksBossExtrusionDefinition extrudeDef =
                (ksBossExtrusionDefinition)extrudeEntity.GetDefinition();
            extrudeDef.SetSketch(_currentSketch);

            //TODO: RSDN +
            ksExtrusionParam extrudeParam =
                (ksExtrusionParam)extrudeDef.ExtrusionParam();

            if (length >= 0)
            {
                extrudeDef.directionType = (short)Direction_Type.dtNormal;
                extrudeParam.direction = (short)Direction_Type.dtNormal;
                extrudeParam.typeNormal = (short)End_Type.etBlind;
                extrudeParam.depthNormal = length;

                if (taperAngle > 0)
                {
                    extrudeParam.draftOutwardNormal = true;
                    extrudeParam.draftValueNormal = taperAngle;
                }
            }
            else
            {
                extrudeDef.directionType = (short)Direction_Type.dtReverse;
                extrudeParam.direction = (short)Direction_Type.dtReverse;
                extrudeParam.typeReverse = (short)End_Type.etBlind;
                extrudeParam.depthReverse = Math.Abs(length);
            }

            extrudeEntity.Create();
            _coneBodyEntity = extrudeEntity;
        }

        /// <summary>
        /// Производит операцию вырезания выдавливанием вниз сквозь плиту основания.
        /// </summary>
        /// <param name="length">Глубина вырезания (мм).</param>
        public void CutExtrudeFace(double length)
        {
            ksEntity cutEntity =
                (ksEntity)_part.NewEntity((short)Obj3dType.o3d_cutExtrusion);
            ksCutExtrusionDefinition cutDef =
                (ksCutExtrusionDefinition)cutEntity.GetDefinition();
            cutDef.directionType = (short)Direction_Type.dtNormal;
            cutDef.cut = true;
            cutDef.SetSketch(_currentSketch);

            ksExtrusionParam cutParam =
                (ksExtrusionParam)cutDef.ExtrusionParam();
            cutParam.direction = (short)Direction_Type.dtNormal;
            cutParam.typeNormal = (short)End_Type.etBlind;
            cutParam.depthNormal = length;

            cutEntity.Create();
            _currentSketch.hidden = true;
            _currentSketch.Update();
        }

        /// <summary>
        /// Применяет операцию создания тонкостенной полой оболочки конуса.
        /// </summary>
        /// <param name="thickness">Толщина стенки оболочки (мм).</param>
        public void ApplyShellOperation(double thickness)
        {
            //TODO: RSDN +
            ksEntity shellEntity =
                (ksEntity)_part.NewEntity((short)Obj3dType.o3d_shellOperation);
            ksShellDefinition shellDef =
                (ksShellDefinition)shellEntity.GetDefinition();
            shellDef.thickness = thickness;
            shellDef.thinType = true;

            ksEntityCollection faces =
                (ksEntityCollection)_part.EntityCollection((short)Obj3dType.o3d_face);
            ksEntityCollection deletedFaces =
                (ksEntityCollection)shellDef.FaceArray();

            for (int i = 0; i < faces.GetCount(); i++)
            {
                ksEntity face = (ksEntity)faces.GetByIndex(i);
                ksFaceDefinition faceDef =
                    (ksFaceDefinition)face.GetDefinition();
                if (faceDef != null && faceDef.IsPlanar())
                {
                    ksEntity owner = (ksEntity)faceDef.GetOwnerEntity();
                    if (owner != null && owner.name == _coneBodyEntity.name)
                    {
                        deletedFaces.Add(face);
                    }
                }
            }

            shellEntity.Create();
        }
    }
}
