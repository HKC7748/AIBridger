using AIBridger.Tool.Bridge.Base;
using AIBridger.Tool.Bridge.Beam.Tbeam.View;
using AIBridger.Tool.Tool.CadTool.ConfigureTool;
using AIBridger.Tool.Tool.CadTool.EntityTool;
using AIBridger.Tool.Tool.CadTool.InteractTool;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using System.Windows;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace AIBridger.Tool.Bridge.Beam.Tbeam
{
    public static class TbeamTool
    {
        private static DBObjectCollection GetTbeamEntities(this TbeamModel tbeamModel)
        {
            DBObjectCollection tbeamEntities = new DBObjectCollection();
            double beamEndGap = tbeamModel.BeamEndGap;
            double spanLength = tbeamModel.SpanLength;
            double height = tbeamModel.Height;
            int numberOfTbeam = tbeamModel.NumberOfTbeam;

            double widthOfFlange = tbeamModel.WidthOfFlange;
            double heightOfFlange = tbeamModel.HeightOfFlange;
            double widthOfFlangeHaunch = tbeamModel.WidthOfFlangeHaunch;
            double heightOfFlangeHaunch = tbeamModel.HeightOfFlangeHaunch;

            double widthOfWeb = tbeamModel.WidthOfWeb;

            double widthOfButtonBulb = tbeamModel.WidthOfButtonBulb;
            double heightOfButtonBulb = tbeamModel.HeightOfButtonBulb;
            double heightOfButtonBulbSlope = tbeamModel.HeightOfButtonBulbSlope;
            double distanceOfStartOfCrossSection = tbeamModel.DistanceOfStartOfCrossSection;
            double distanceOfEndOfCrossSection = tbeamModel.DistanceOfEndOfCrossSection;

            double spaceOfDiaphragm = tbeamModel.SpaceOfDiaphragm;
            double thicknessOfDiaphragm = tbeamModel.ThicknessOfDiaphragm;
            int numberOfMiddleDiaphragm = tbeamModel.NumberOfMiddleDiaphragm;
            double distanceOfEndDiaphragm = tbeamModel.DistanceOfEndDiaphragm;

            double widthOfWetJoint = tbeamModel.WidthOfWetJoint;

            //顶部湿接缝
            for (int i = 0; i < numberOfTbeam - 1; i++)
            {
                for (int j = 0; j < numberOfMiddleDiaphragm; j++)
                {
                    Solid3d solid = new Solid3d();
                    solid.CreateBox(widthOfWetJoint, heightOfFlange, spanLength - beamEndGap * 2);
                    double x = widthOfFlange * ( numberOfTbeam - 2 ) / 2 - widthOfFlange * i;
                    double y = height - heightOfFlange / 2;
                    ModifyTool.MoveByVector(solid, new Vector3d(x, y, 0));
                    tbeamEntities.Add(solid);
                }
            }

            // 梁体
            // 支点段
            for (int i = 0; i < numberOfTbeam; i++)
            {
                Polyline section = new Polyline();
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfFlange / 2, height), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfFlange / 2, height - heightOfFlange), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfWeb / 2 + widthOfFlangeHaunch, height - heightOfFlange), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, height - heightOfFlange - ( heightOfFlangeHaunch - ( widthOfButtonBulb - widthOfWeb ) / 2 * heightOfFlangeHaunch / widthOfFlangeHaunch )), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, heightOfButtonBulb + 0.0000001), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, heightOfButtonBulb), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, 0), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, 0), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, heightOfButtonBulb), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, heightOfButtonBulb + 0.0000001), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, height - heightOfFlange - ( heightOfFlangeHaunch - ( widthOfButtonBulb - widthOfWeb ) / 2 * heightOfFlangeHaunch / widthOfFlangeHaunch )), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfWeb / 2 - widthOfFlangeHaunch, height - heightOfFlange), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfFlange / 2, height - heightOfFlange), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfFlange / 2, height), 0, 0, 0);

                section.Closed = true;
                Solid3d solid = SolidTool.ExtrudeSection(section.TranslateToRegion(), distanceOfStartOfCrossSection, true);
                double x = widthOfFlange * ( numberOfTbeam - 1 ) / 2 - widthOfFlange * i;
                double z = spanLength / 2 - beamEndGap - distanceOfStartOfCrossSection / 2;
                ModifyTool.MoveByVector(solid, new Vector3d(x, 0, z));
                foreach (Entity entity in tbeamEntities)
                {
                    solid = SolidTool.SubtractSolid(solid, entity as Solid3d);
                }
                Solid3d solidClone = solid.Clone() as Solid3d;
                ModifyTool.MirrorEntityByPlane(solidClone, new Plane(new Point3d(0, 0, 0), Vector3d.ZAxis));
                tbeamEntities.Add(solid);
                tbeamEntities.Add(solidClone);
            }
            // 支点-跨中过渡段
            for (int i = 0; i < numberOfTbeam; i++)
            {
                Polyline startSection = new Polyline();
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(widthOfFlange / 2, height), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(widthOfFlange / 2, height - heightOfFlange), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(widthOfWeb / 2 + widthOfFlangeHaunch, height - heightOfFlange), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, height - heightOfFlange - ( heightOfFlangeHaunch - ( widthOfButtonBulb - widthOfWeb ) / 2 * heightOfFlangeHaunch / widthOfFlangeHaunch )), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, heightOfButtonBulb + 0.0000001), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, heightOfButtonBulb), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, 0), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, 0), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, heightOfButtonBulb), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, heightOfButtonBulb + 0.0000001), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, height - heightOfFlange - ( heightOfFlangeHaunch - ( widthOfButtonBulb - widthOfWeb ) / 2 * heightOfFlangeHaunch / widthOfFlangeHaunch )), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(-widthOfWeb / 2 - widthOfFlangeHaunch, height - heightOfFlange), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(-widthOfFlange / 2, height - heightOfFlange), 0, 0, 0);
                startSection.AddVertexAt(startSection.NumberOfVertices, new Point2d(-widthOfFlange / 2, height), 0, 0, 0);
                startSection.Closed = true;

                Polyline endSection = new Polyline();
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(widthOfFlange / 2, height), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(widthOfFlange / 2, height - heightOfFlange), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(widthOfWeb / 2 + widthOfFlangeHaunch, height - heightOfFlange), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(widthOfWeb / 2, height - heightOfFlange - heightOfFlangeHaunch), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(widthOfWeb / 2, heightOfButtonBulb + heightOfButtonBulbSlope), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, heightOfButtonBulb), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, 0), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, 0), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, heightOfButtonBulb), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(-widthOfWeb / 2, heightOfButtonBulb + heightOfButtonBulbSlope), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(-widthOfWeb / 2, height - heightOfFlange - heightOfFlangeHaunch), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(-widthOfWeb / 2 - widthOfFlangeHaunch, height - heightOfFlange), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(-widthOfFlange / 2, height - heightOfFlange), 0, 0, 0);
                endSection.AddVertexAt(endSection.NumberOfVertices, new Point2d(-widthOfFlange / 2, height), 0, 0, 0);
                endSection.Closed = true;
                double x = widthOfFlange * ( numberOfTbeam - 1 ) / 2 - widthOfFlange * i;
                double startZ = spanLength / 2 - beamEndGap - distanceOfStartOfCrossSection;
                double endZ = spanLength / 2 - beamEndGap - distanceOfEndOfCrossSection;
                ModifyTool.MoveByVector(startSection, new Vector3d(x, 0, startZ));
                ModifyTool.MoveByVector(endSection, new Vector3d(x, 0, endZ));

                List<Line> guideLines = new List<Line>();
                for (int k = 0; k < startSection.NumberOfVertices; k++)
                {
                    Line line = new Line(startSection.GetPoint3dAt(k), endSection.GetPoint3dAt(k));
                    guideLines.Add(line);
                }

                Solid3d solid = SolidTool.LoftBySections(startSection, endSection, guideLines);
                foreach (Entity entity in tbeamEntities)
                {
                    solid = SolidTool.SubtractSolid(solid, entity as Solid3d);
                }
                Solid3d solidClone = solid.Clone() as Solid3d;
                ModifyTool.MirrorEntityByPlane(solidClone, new Plane(new Point3d(0, 0, 0), Vector3d.ZAxis));
                tbeamEntities.Add(solid);
                tbeamEntities.Add(solidClone);
            }
            // 跨中段
            for (int i = 0; i < numberOfTbeam; i++)
            {
                Polyline section = new Polyline();
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfFlange / 2, height), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfFlange / 2, height - heightOfFlange), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfWeb / 2 + widthOfFlangeHaunch, height - heightOfFlange), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfWeb / 2, height - heightOfFlange - heightOfFlangeHaunch), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfWeb / 2, heightOfButtonBulb + heightOfButtonBulbSlope), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, heightOfButtonBulb), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(widthOfButtonBulb / 2, 0), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, 0), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfButtonBulb / 2, heightOfButtonBulb), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfWeb / 2, heightOfButtonBulb + heightOfButtonBulbSlope), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfWeb / 2, height - heightOfFlange - heightOfFlangeHaunch), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfWeb / 2 - widthOfFlangeHaunch, height - heightOfFlange), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfFlange / 2, height - heightOfFlange), 0, 0, 0);
                section.AddVertexAt(section.NumberOfVertices, new Point2d(-widthOfFlange / 2, height), 0, 0, 0);
                section.Closed = true;
                double x = widthOfFlange * ( numberOfTbeam - 1 ) / 2 - widthOfFlange * i;
                Solid3d solid = SolidTool.ExtrudeSection(section.TranslateToRegion(), spanLength - beamEndGap - distanceOfEndOfCrossSection * 2, true);
                ModifyTool.MoveByVector(solid, new Vector3d(x, 0, 0));
                foreach (Entity entity in tbeamEntities)
                {
                    solid = SolidTool.SubtractSolid(solid, entity as Solid3d);
                }
                tbeamEntities.Add(solid);
            }

            //横隔板
            for (int i = 0; i < numberOfTbeam - 1; i++)
            {
                //中横隔板
                for (int j = 0; j < numberOfMiddleDiaphragm; j++)
                {
                    Polyline section = new Polyline();
                    section.AddVertexAt(section.NumberOfVertices, new Point2d(0, heightOfButtonBulb), 0, 0, 0);
                    section.AddVertexAt(section.NumberOfVertices, new Point2d(0, height - heightOfFlange), 0, 0, 0);
                    section.AddVertexAt(section.NumberOfVertices, new Point2d(( widthOfFlange - widthOfWetJoint ) / 2, height - heightOfFlange), 0, 0, 0);
                    section.AddVertexAt(section.NumberOfVertices, new Point2d(( widthOfFlange - widthOfWetJoint ) / 2, heightOfButtonBulb), 0, 0, 0);
                    section.Closed = true;
                    Solid3d solid = SolidTool.ExtrudeSection(section.TranslateToRegion(), thicknessOfDiaphragm, true);
                    double x = widthOfFlange * ( numberOfTbeam - 3 ) / 2 - widthOfFlange * i;
                    double z = spaceOfDiaphragm * ( numberOfMiddleDiaphragm - 1 ) / 2 - spaceOfDiaphragm * j;
                    ModifyTool.MoveByVector(solid, new Vector3d(x, 0, z));
                    foreach (Entity entity in tbeamEntities)
                    {
                        solid = SolidTool.SubtractSolid(solid, entity as Solid3d);
                    }
                    Solid3d solidClone = solid.Clone() as Solid3d;
                    ModifyTool.MirrorEntityByPlane(solidClone, new Plane(new Point3d(0, 0, 0), Vector3d.XAxis));
                    tbeamEntities.Add(solid);
                    tbeamEntities.Add(solidClone);
                }

                //端横隔板
                for (int j = 0; j < 1; j++)
                {
                    Polyline section = new Polyline();
                    section.AddVertexAt(section.NumberOfVertices, new Point2d(0, heightOfButtonBulb), 0, 0, 0);
                    section.AddVertexAt(section.NumberOfVertices, new Point2d(0, height - heightOfFlange), 0, 0, 0);
                    section.AddVertexAt(section.NumberOfVertices, new Point2d(( widthOfFlange - widthOfWetJoint ) / 2, height - heightOfFlange), 0, 0, 0);
                    section.AddVertexAt(section.NumberOfVertices, new Point2d(( widthOfFlange - widthOfWetJoint ) / 2, heightOfButtonBulb), 0, 0, 0);
                    section.Closed = true;
                    Solid3d solid = SolidTool.ExtrudeSection(section.TranslateToRegion(), thicknessOfDiaphragm, true);
                    double x = widthOfFlange * ( numberOfTbeam - 3 ) / 2 - widthOfFlange * i;
                    double z = spanLength / 2 - distanceOfEndDiaphragm;
                    ModifyTool.MoveByVector(solid, new Vector3d(x, 0, z));
                    foreach (Entity entity in tbeamEntities)
                    {
                        solid = SolidTool.SubtractSolid(solid, entity as Solid3d);
                    }
                    Solid3d solidClone = solid.Clone() as Solid3d;
                    ModifyTool.MirrorEntityByPlane(solidClone, new Plane(new Point3d(0, 0, 0), Vector3d.XAxis));

                    Solid3d solid2 = solid.Clone() as Solid3d;
                    Solid3d solidClone2 = solidClone?.Clone() as Solid3d;
                    ModifyTool.MirrorEntityByPlane(solid2, new Plane(new Point3d(0, 0, 0), Vector3d.ZAxis));
                    ModifyTool.MirrorEntityByPlane(solidClone2, new Plane(new Point3d(0, 0, 0), Vector3d.ZAxis));

                    tbeamEntities.Add(solid);
                    tbeamEntities.Add(solidClone);
                    tbeamEntities.Add(solid2);
                    tbeamEntities.Add(solidClone2);
                }
            }

            //横隔板湿接缝
            for (int i = 0; i < numberOfTbeam - 1; i++)
            {
                //中横隔板湿接缝
                for (int j = 0; j < numberOfMiddleDiaphragm; j++)
                {
                    Solid3d solid = new Solid3d();
                    solid.CreateBox(widthOfWetJoint, height - heightOfFlange - heightOfButtonBulb, thicknessOfDiaphragm);
                    double x = widthOfFlange * ( numberOfTbeam - 2 ) / 2 - widthOfFlange * i;
                    double y = ( height - heightOfFlange - heightOfButtonBulb ) / 2 + heightOfButtonBulb;
                    double z = spaceOfDiaphragm * ( numberOfMiddleDiaphragm - 1 ) / 2 - spaceOfDiaphragm * j;
                    ModifyTool.MoveByVector(solid, new Vector3d(x, y, z));
                    tbeamEntities.Add(solid);
                }

                //端横隔板湿接缝
                for (int j = 0; j < 1; j++)
                {
                    Solid3d solid = new Solid3d();
                    solid.CreateBox(widthOfWetJoint, height - heightOfFlange - heightOfButtonBulb, thicknessOfDiaphragm);
                    double x = widthOfFlange * ( numberOfTbeam - 2 ) / 2 - widthOfFlange * i;
                    double y = ( height - heightOfFlange - heightOfButtonBulb ) / 2 + heightOfButtonBulb;
                    double z = spanLength / 2 - distanceOfEndDiaphragm;
                    ModifyTool.MoveByVector(solid, new Vector3d(x, y, z));
                    Solid3d solidClone = solid.Clone() as Solid3d;
                    ModifyTool.MirrorEntityByPlane(solidClone, new Plane(new Point3d(0, 0, 0), Vector3d.ZAxis));
                    tbeamEntities.Add(solidClone);
                    tbeamEntities.Add(solid);
                }
            }

            foreach (Entity entity in tbeamEntities)
            {
                ModifyTool.RotateEntityByAngle(entity, Point3d.Origin, Vector3d.XAxis, Math.PI / 2);
                ModifyTool.RotateEntityByAngle(entity, Point3d.Origin, Vector3d.ZAxis, Math.PI / 2);
            }

            return tbeamEntities;
        }

        private static ResultBuffer GetTbeamResultBuffer(this TbeamModel tbeamModel)
        {
            ResultBuffer resultBuffer = new ResultBuffer();
            resultBuffer.Add(new TypedValue((int)DxfCode.Text, tbeamModel.Name));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.X));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.Y));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.Z));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.Rotation));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.BeamEndGap));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.SpanLength));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.Height));
            resultBuffer.Add(new TypedValue((int)DxfCode.Int16, tbeamModel.NumberOfTbeam));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.WidthOfFlange));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.HeightOfFlange));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.WidthOfFlangeHaunch));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.HeightOfFlangeHaunch));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.WidthOfWeb));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.WidthOfButtonBulb));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.HeightOfButtonBulb));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.HeightOfButtonBulbSlope));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.DistanceOfStartOfCrossSection));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.DistanceOfEndOfCrossSection));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.SpaceOfDiaphragm));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.ThicknessOfDiaphragm));
            resultBuffer.Add(new TypedValue((int)DxfCode.Int16, tbeamModel.NumberOfMiddleDiaphragm));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.DistanceOfEndDiaphragm));
            resultBuffer.Add(new TypedValue((int)DxfCode.Real, tbeamModel.WidthOfWetJoint));

            return resultBuffer;
        }

        public static TbeamModel? GetTbeamModel(Document document, ObjectId blockTableRecordId)
        {
            ResultBuffer typeXrecord = BlockTableRecordTool.GetExtensionDictionaryValue(document, blockTableRecordId, "TYPE");
            if (typeXrecord == null)
            {
                return null;
            }
            if ((string)typeXrecord.AsArray()[0].Value != "TBEAM")
            {
                return null;
            }
            ResultBuffer infoResultBuffer = BlockTableRecordTool.GetExtensionDictionaryValue(document, blockTableRecordId, "INFO");
            if (infoResultBuffer == null)
            {
                return null;
            }
            TypedValue[] dataArray = infoResultBuffer.AsArray();
            int index = 0;

            string name = Convert.ToString(dataArray[index].Value);
            index++;
            double x = Convert.ToDouble(dataArray[index].Value);
            index++;
            double y = Convert.ToDouble(dataArray[index].Value);
            index++;
            double z = Convert.ToDouble(dataArray[index].Value);
            index++;
            double rotation = Convert.ToDouble(dataArray[index].Value);
            index++;
            double beamEndGap = Convert.ToDouble(dataArray[index].Value);
            index++;
            double length = Convert.ToDouble(dataArray[index].Value);
            index++;
            double height = Convert.ToDouble(dataArray[index].Value);
            index++;
            int numberOfTbeam = Convert.ToInt32(dataArray[index].Value);
            index++;
            double widthOfFlange = Convert.ToDouble(dataArray[index].Value);
            index++;
            double heightOfFlange = Convert.ToDouble(dataArray[index].Value);
            index++;
            double widthOfFlangeHaunch = Convert.ToDouble(dataArray[index].Value);
            index++;
            double heightOfFlangeHaunch = Convert.ToDouble(dataArray[index].Value);
            index++;
            double widthOfWeb = Convert.ToDouble(dataArray[index].Value);
            index++;
            double widthOfButtonBulb = Convert.ToDouble(dataArray[index].Value);
            index++;
            double heightOfButtonBulb = Convert.ToDouble(dataArray[index].Value);
            index++;
            double heightOfButtonBulbSlope = Convert.ToDouble(dataArray[index].Value);
            index++;
            double distanceOfStartOfCrossSection = Convert.ToDouble(dataArray[index].Value);
            index++;
            double distanceOfEndOfCrossSection = Convert.ToDouble(dataArray[index].Value);
            index++;
            double spaceOfDiaphragm = Convert.ToDouble(dataArray[index].Value);
            index++;
            double thicknessOfDiaphragm = Convert.ToDouble(dataArray[index].Value);
            index++;
            int numberOfMiddleDiaphragm = Convert.ToInt32(dataArray[index].Value);
            index++;
            double distanceOfEndDiaphragm = Convert.ToDouble(dataArray[index].Value);
            index++;
            double widthOfWetJoint = Convert.ToDouble(dataArray[index].Value);

            TbeamModel tbeamModel = new TbeamModel
            {
                Type = BridgeComponentType.Tbeam,
                Name = name,
                BlockTableRecordId = blockTableRecordId,
                X = x,
                Y = y,
                Z = z,
                Rotation = rotation,

                BeamEndGap = beamEndGap,
                SpanLength = length,
                Height = height,
                NumberOfTbeam = numberOfTbeam,
                WidthOfFlange = widthOfFlange,
                HeightOfFlange = heightOfFlange,
                WidthOfFlangeHaunch = widthOfFlangeHaunch,
                HeightOfFlangeHaunch = heightOfFlangeHaunch,
                WidthOfWeb = widthOfWeb,
                WidthOfButtonBulb = widthOfButtonBulb,
                HeightOfButtonBulb = heightOfButtonBulb,
                HeightOfButtonBulbSlope = heightOfButtonBulbSlope,
                DistanceOfStartOfCrossSection = distanceOfStartOfCrossSection,
                DistanceOfEndOfCrossSection = distanceOfEndOfCrossSection,
                SpaceOfDiaphragm = spaceOfDiaphragm,
                ThicknessOfDiaphragm = thicknessOfDiaphragm,
                NumberOfMiddleDiaphragm = numberOfMiddleDiaphragm,
                DistanceOfEndDiaphragm = distanceOfEndDiaphragm,
                WidthOfWetJoint = widthOfWetJoint
            };
            return tbeamModel;
        }

        public static void TbeamUpdate(this Document document, TbeamModel tbeamModel)
        {
            if (tbeamModel == null)
            {
                return;
            }
            if (tbeamModel.BlockTableRecordId.IsNull)
            {
                return;
            }
            Editor editor = document.Editor;
            DBObjectCollection newEntities = tbeamModel.GetTbeamEntities();
            BlockTableRecordTool.ChangeEntity(document, tbeamModel.BlockTableRecordId, newEntities);
            ResultBuffer resultBuffer = tbeamModel.GetTbeamResultBuffer();
            BlockTableRecordTool.ChangeExtensionDictionary(document, tbeamModel.BlockTableRecordId, "INFO", resultBuffer);
            editor.Regen();
        }

        public static void AddTbeamCommand(Document document)
        {
            TbeamModel tbeamModel = new TbeamModel();
            TbeamAddViewModel tbeamAddViewModel = new TbeamAddViewModel(tbeamModel);
            TbeamAddView tbeamAddView = new TbeamAddView(tbeamAddViewModel)
            {
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Width = 250,
                Height = 500
            };
            Application.ShowModalWindow(Application.MainWindow.Handle, tbeamAddView, false);
            if (!tbeamAddViewModel.Result)
            {
                return;
            }
            tbeamModel = tbeamAddViewModel.TbeamModel;
            Editor editor = document.Editor;
            Database database = document.Database;

            DBObjectCollection tbeamEntities = tbeamModel.GetTbeamEntities();

            DrawJigInMove jigInMove = new DrawJigInMove(tbeamEntities, Point3d.Origin);
            PromptResult moveResult = editor.Drag(jigInMove);
            if (moveResult.Status != PromptStatus.OK)
            {
                return;
            }

            tbeamModel.X = jigInMove.GetPoint().X;
            tbeamModel.Y = jigInMove.GetPoint().Y;
            tbeamModel.Z = jigInMove.GetPoint().Z;

            foreach (Entity entity in tbeamEntities)
            {
                ModifyTool.MoveByVector(entity, new Vector3d(tbeamModel.X, tbeamModel.Y, tbeamModel.Z));
            }

            DrawJigInRotate jigInRotate = new DrawJigInRotate(tbeamEntities, jigInMove.GetPoint());
            PromptResult rotateResult = editor.Drag(jigInRotate);
            if (rotateResult.Status != PromptStatus.OK)
            {
                return;
            }

            tbeamModel.Rotation = jigInRotate.GetAngle();

            foreach (Entity entity in tbeamEntities)
            {
                ModifyTool.RotateEntityByAngle(entity, new Point3d(tbeamModel.X, tbeamModel.Y, tbeamModel.Z), Vector3d.ZAxis, tbeamModel.Rotation);
            }

            using (document.LockDocument())
            {
                using (Transaction transaction = database.TransactionManager.StartTransaction())
                {
                    BlockTable? blockTable = transaction.GetObject(database.BlockTableId, OpenMode.ForWrite) as BlockTable;
                    if (blockTable == null)
                    {
                        return;
                    }
                    BlockTableRecord tbeamBlockTableRecord = new BlockTableRecord();
                    tbeamBlockTableRecord.Name = $"T梁_{DateTime.Now:yyyymmddmmssfff}";
                    tbeamBlockTableRecord.Origin = Point3d.Origin;
                    foreach (Entity entity in tbeamEntities)
                    {
                        entity.SetLayerId(LayerTool.GetLayerId(document, "MODEL_SPACE_3D"), true);
                        tbeamBlockTableRecord.AppendEntity(entity);
                    }
                    ObjectId tbeamBlockTableRecordId = blockTable.Add(tbeamBlockTableRecord);
                    BlockTableRecordTool.AddExtensionDictionary(document, tbeamBlockTableRecordId, "TYPE", new ResultBuffer(new TypedValue((int)DxfCode.Text, "TBEAM")));
                    BlockTableRecordTool.AddExtensionDictionary(document, tbeamBlockTableRecordId, "INFO", tbeamModel.GetTbeamResultBuffer());
                    BlockTableRecord? modelSpace = transaction.GetObject(blockTable[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;
                    BlockReference blockReference = new BlockReference(Point3d.Origin, tbeamBlockTableRecordId);
                    blockReference.SetLayerId(LayerTool.GetLayerId(document, "MODEL_SPACE_3D"), true);
                    modelSpace.AppendEntity(blockReference);
                    transaction.AddNewlyCreatedDBObject(tbeamBlockTableRecord, true);
                    transaction.AddNewlyCreatedDBObject(blockReference, true);
                    transaction.Commit();
                }
            }
        }

        public static void AddTbeam(Document document, TbeamModel tbeamModel)
        {
            DBObjectCollection tbeamEntities = tbeamModel.GetTbeamEntities();
            Database database = document.Database;

            using (document.LockDocument())
            {
                using (Transaction transaction = database.TransactionManager.StartTransaction())
                {
                    BlockTable? blockTable = transaction.GetObject(database.BlockTableId, OpenMode.ForWrite) as BlockTable;
                    if (blockTable == null)
                    {
                        return;
                    }
                    BlockTableRecord tbeamBlockTableRecord = new BlockTableRecord();
                    tbeamBlockTableRecord.Name = $"T梁_{DateTime.Now:yyyymmddmmssfff}";
                    tbeamBlockTableRecord.Origin = Point3d.Origin;
                    foreach (Entity entity in tbeamEntities)
                    {
                        entity.SetLayerId(LayerTool.GetLayerId(document, "MODEL_SPACE_3D"), true);
                        tbeamBlockTableRecord.AppendEntity(entity);
                    }
                    ObjectId tbeamBlockTableRecordId = blockTable.Add(tbeamBlockTableRecord);
                    BlockTableRecordTool.AddExtensionDictionary(document, tbeamBlockTableRecordId, "TYPE", new ResultBuffer(new TypedValue((int)DxfCode.Text, "TBEAM")));
                    BlockTableRecordTool.AddExtensionDictionary(document, tbeamBlockTableRecordId, "INFO", tbeamModel.GetTbeamResultBuffer());
                    BlockTableRecord? modelSpace = transaction.GetObject(blockTable[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;
                    BlockReference blockReference = new BlockReference(Point3d.Origin, tbeamBlockTableRecordId);
                    blockReference.SetLayerId(LayerTool.GetLayerId(document, "MODEL_SPACE_3D"), true);
                    modelSpace.AppendEntity(blockReference);
                    transaction.AddNewlyCreatedDBObject(tbeamBlockTableRecord, true);
                    transaction.AddNewlyCreatedDBObject(blockReference, true);
                    transaction.Commit();
                }
            }
        }
    }
}