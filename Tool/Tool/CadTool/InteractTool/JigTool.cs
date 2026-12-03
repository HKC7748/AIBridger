using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.GraphicsInterface;

namespace AIBridger.Tool.Tool.CadTool.InteractTool
{
    /// <summary>
    /// 拖动Jig类，用于在移动过程中实时预览实体
    /// </summary>
    public class DrawJigInMove: DrawJig
    {
        public readonly DBObjectCollection Entities;
        private readonly Point3d _basePoint;
        private Point3d _currentPoint;

        public DrawJigInMove(DBObjectCollection entities, Point3d basePoint)
        {
            Entities = entities;
            _basePoint = basePoint;
        }

        protected override SamplerStatus Sampler(JigPrompts prompts)
        {
            JigPromptPointOptions jigPromptPointOptions = new JigPromptPointOptions
            {
                UserInputControls = UserInputControls.Accept3dCoordinates,
                Message = "\n选择插入位置",
                BasePoint = _basePoint,
                UseBasePoint = true
            };

            PromptPointResult result = prompts.AcquirePoint(jigPromptPointOptions);

            if (result.Status == PromptStatus.OK)
            {
                _currentPoint = result.Value;
                return SamplerStatus.OK;
            }
            return SamplerStatus.Cancel;
        }

        protected override bool WorldDraw(WorldDraw draw)
        {
            WorldGeometry drawGeometry = draw.Geometry;
            if (drawGeometry == null)
                return true;

            drawGeometry.PushModelTransform(Matrix3d.Displacement(_currentPoint - _basePoint));
            for (int i = 0; i < Entities.Count; i++)
            {
                Entity entity = (Entity)Entities[i];
                drawGeometry.Draw(entity);
            }
            drawGeometry.PopModelTransform();
            return true;
        }

        public Point3d GetPoint()
        {
            return _currentPoint;
        }
    }

    /// <summary>
    /// 旋转Jig类，用于在旋转过程中实时预览实体
    /// </summary>
    public class DrawJigInRotate: DrawJig
    {
        public readonly DBObjectCollection Entities;
        private readonly Point3d _basePoint;
        private double _currentAngle;

        public DrawJigInRotate(DBObjectCollection entities, Point3d basePoint)
        {
            Entities = entities;
            _basePoint = basePoint;
        }

        protected override SamplerStatus Sampler(JigPrompts prompts)
        {
            JigPromptAngleOptions jigPromptAngleOptions = new JigPromptAngleOptions
            {
                UserInputControls = UserInputControls.Accept3dCoordinates,
                Message = "\n选择旋转角度",
                BasePoint = _basePoint,
                UseBasePoint = true,
                Cursor = CursorType.RubberBand
            };

            PromptDoubleResult result = prompts.AcquireAngle(jigPromptAngleOptions);

            if (result.Status == PromptStatus.OK)
            {
                _currentAngle = result.Value;
                return SamplerStatus.OK;
            }
            return SamplerStatus.Cancel;
        }

        protected override bool WorldDraw(WorldDraw draw)
        {
            WorldGeometry drawGeometry = draw.Geometry;
            if (drawGeometry == null)
                return true;

            drawGeometry.PushModelTransform(Matrix3d.Rotation(_currentAngle, Vector3d.ZAxis, _basePoint));
            for (int i = 0; i < Entities.Count; i++)
            {
                Entity entity = (Entity)Entities[i];
                drawGeometry.Draw(entity);
            }
            drawGeometry.PopModelTransform();
            return true;
        }

        public double GetAngle()
        {
            return _currentAngle * 180.0 / Math.PI;
        }
    }
}