namespace Wrapper
{
    using Kompas6API5;
    using Kompas6Constants3D;
    using System;
    using System.Runtime.InteropServices;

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
            ksSketchDefinition sketchDef = (ksSketchDefinition)_currentSketch.GetDefinition();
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
            //TODO: RSDN
            ksSketchDefinition sketchDef = (ksSketchDefinition)_currentSketch.GetDefinition();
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
            //TODO: RSDN
            ksSketchDefinition sketchDef = (ksSketchDefinition)_currentSketch.GetDefinition();
            ksDocument2D document2D = (ksDocument2D)sketchDef.BeginEdit();
            document2D.ksLineSeg(x1, y1, x2, y1, 1);
            document2D.ksLineSeg(x2, y1, x2, y2, 1);
            document2D.ksLineSeg(x2, y2, x1, y2, 1);
            document2D.ksLineSeg(x1, y2, x1, y1, 1);
            sketchDef.EndEdit();
        }

        /// <summary>
        /// Производит операцию твердотельного выдавливания контура текущего эскиза.
        /// </summary>
        /// <param name="length">Глубина выдавливания (мм). Отрицательное значение задает выдавливание вниз.</param>
        /// <param name="taperAngle">Угол уклона боковых стенок (градусы).</param>
        public void ExtrudeFace(double length, double taperAngle)
        {
            ksEntity extrudeEntity = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_bossExtrusion);
            ksBossExtrusionDefinition extrudeDef =
                (ksBossExtrusionDefinition)extrudeEntity.GetDefinition();

            extrudeDef.SetSketch(_currentSketch);
            //TODO: RSDN
            ksExtrusionParam extrudeParam = (ksExtrusionParam)extrudeDef.ExtrusionParam();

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
            ksEntity cutEntity = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_cutExtrusion);
            ksCutExtrusionDefinition cutDef =
                (ksCutExtrusionDefinition)cutEntity.GetDefinition();

            cutDef.directionType = (short)Direction_Type.dtNormal;
            cutDef.cut = true;
            cutDef.SetSketch(_currentSketch);

            ksExtrusionParam cutParam = (ksExtrusionParam)cutDef.ExtrusionParam();
            cutParam.direction = (short)Direction_Type.dtNormal;
            cutParam.typeNormal = (short)End_Type.etBlind;
            cutParam.depthNormal = length;

            cutEntity.Create();

            _currentSketch.hidden = true;
            _currentSketch.Update();
        }

        /// <summary>
        /// Применяет операцию создания тонкостенной полой оболочки с удалением верхнего и нижнего торцов конуса.
        /// </summary>
        /// <param name="thickness">Толщина стенки оболочки (мм).</param>
        public void ApplyShellOperation(double thickness)
        {
            //TODO: RSDN
            ksEntity shellEntity = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_shellOperation);
            ksShellDefinition shellDef = (ksShellDefinition)shellEntity.GetDefinition();

            shellDef.thickness = thickness;
            shellDef.thinType = true;

            ksEntityCollection faces =
                (ksEntityCollection)_part.EntityCollection((short)Obj3dType.o3d_face);
            ksEntityCollection deletedFaces = (ksEntityCollection)shellDef.FaceArray();

            for (int i = 0; i < faces.GetCount(); i++)
            {
                ksEntity face = (ksEntity)faces.GetByIndex(i);
                ksFaceDefinition faceDef = (ksFaceDefinition)face.GetDefinition();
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
