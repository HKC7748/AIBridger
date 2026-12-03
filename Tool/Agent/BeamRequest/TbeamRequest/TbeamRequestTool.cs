using AIBridger.Tool.Bridge.Beam.Tbeam;
using Autodesk.AutoCAD.ApplicationServices;
using Newtonsoft.Json;
using OpenAI.Chat;

namespace AIBridger.Tool.Agent.BeamRequest.TbeamRequest
{
    public static class TbeamRequestTool
    {
        public static async Task<string> AddTbeamRequestHandler(Document document, string arguments)
        {
            TbeamRequest? request = JsonConvert.DeserializeObject<TbeamRequest>(arguments);

            if (request == null)
            {
                return "错误：无法解析参数，请检查输入格式";
            }
            TbeamModel model = new TbeamModel();

            model.Name = request.Name;
            model.X = request.X;
            model.Y = request.Y;
            model.Z = request.Z;

            if (request.Rotation.HasValue)
            {
                model.Rotation = request.Rotation.Value;
            }

            if (request.BeamEndGap.HasValue)
            {
                model.BeamEndGap = request.BeamEndGap.Value;
            }

            if (request.SpanLength.HasValue)
            {
                model.SpanLength = request.SpanLength.Value;
            }

            if (request.Height.HasValue)
            {
                model.Height = request.Height.Value;
            }

            if (request.NumberOfTbeam.HasValue)
            {
                model.NumberOfTbeam = request.NumberOfTbeam.Value;
            }

            if (request.WidthOfFlange.HasValue)
            {
                model.WidthOfFlange = request.WidthOfFlange.Value;
            }

            if (request.HeightOfFlange.HasValue)
            {
                model.HeightOfFlange = request.HeightOfFlange.Value;
            }

            if (request.WidthOfFlangeHaunch.HasValue)
            {
                model.WidthOfFlangeHaunch = request.WidthOfFlangeHaunch.Value;
            }

            if (request.HeightOfFlangeHaunch.HasValue)
            {
                model.HeightOfFlangeHaunch = request.HeightOfFlangeHaunch.Value;
            }

            if (request.WidthOfWeb.HasValue)
            {
                model.WidthOfWeb = request.WidthOfWeb.Value;
            }

            if (request.WidthOfButtonBulb.HasValue)
            {
                model.WidthOfButtonBulb = request.WidthOfButtonBulb.Value;
            }

            if (request.HeightOfButtonBulb.HasValue)
            {
                model.HeightOfButtonBulb = request.HeightOfButtonBulb.Value;
            }

            if (request.HeightOfButtonBulbSlope.HasValue)
            {
                model.HeightOfButtonBulbSlope = request.HeightOfButtonBulbSlope.Value;
            }

            if (request.DistanceOfStartOfCrossSection.HasValue)
            {
                model.DistanceOfStartOfCrossSection = request.DistanceOfStartOfCrossSection.Value;
            }

            if (request.DistanceOfEndOfCrossSection.HasValue)
            {
                model.DistanceOfEndOfCrossSection = request.DistanceOfEndOfCrossSection.Value;
            }

            if (request.SpaceOfDiaphragm.HasValue)
            {
                model.SpaceOfDiaphragm = request.SpaceOfDiaphragm.Value;
            }

            if (request.ThicknessOfDiaphragm.HasValue)
            {
                model.ThicknessOfDiaphragm = request.ThicknessOfDiaphragm.Value;
            }

            if (request.NumberOfMiddleDiaphragm.HasValue)
            {
                model.NumberOfMiddleDiaphragm = request.NumberOfMiddleDiaphragm.Value;
            }

            if (request.DistanceOfEndDiaphragm.HasValue)
            {
                model.DistanceOfEndDiaphragm = request.DistanceOfEndDiaphragm.Value;
            }

            if (request.WidthOfWetJoint.HasValue)
            {
                model.WidthOfWetJoint = request.WidthOfWetJoint.Value;
            }

            TbeamTool.AddTbeam(document, model);

            Dictionary<string, string> result = new Dictionary<string, string>()
            {
                {"result", "success"},
                {"data", JsonConvert.SerializeObject(model)}
            };
            return JsonConvert.SerializeObject(result);
        }

        public static ChatTool AddTbeamRequestChatTool()
        {
            object arguments = new
            {
                type = "object",
                properties = new
                {
                    Name = new
                    {
                        type = "string",
                        description = "T梁名称"
                    },
                    X = new
                    {
                        type = "number",
                        description = "插入点X坐标(cm)。插入点为桥梁中心线起点坐标"
                    },
                    Y = new
                    {
                        type = "number",
                        description = "插入点Y坐标(cm)。插入点为桥梁中心线起点坐标"
                    },
                    Z = new
                    {
                        type = "number",
                        description = "插入点Z坐标(cm)。插入点为T梁底面中心点，即T梁底部高程"
                    },
                    Rotation = new
                    {
                        type = "number",
                        description = "方位角(度)，桥梁中心线的方向"
                    },
                    BeamEndGap = new
                    {
                        type = "number",
                        description = "梁端缝(cm)，不填则使用默认值"
                    },
                    SpanLength = new
                    {
                        type = "number",
                        description = "跨径(cm)，不填则使用默认值"
                    },
                    Height = new
                    {
                        type = "number",
                        description = "梁高(cm)，不填则使用默认值"
                    },
                    NumberOfTbeam = new
                    {
                        type = "integer",
                        description = "T梁片数，不填则使用默认值"
                    },
                    WidthOfFlange = new
                    {
                        type = "number",
                        description = "翼缘宽度(cm)，不填则使用默认值"
                    },
                    HeightOfFlange = new
                    {
                        type = "number",
                        description = "翼缘高度(cm)，不填则使用默认值"
                    },
                    WidthOfFlangeHaunch = new
                    {
                        type = "number",
                        description = "承托宽度(cm)，不填则使用默认值"
                    },
                    HeightOfFlangeHaunch = new
                    {
                        type = "number",
                        description = "承托高度(cm)，不填则使用默认值"
                    },
                    WidthOfWeb = new
                    {
                        type = "number",
                        description = "腹板宽度(cm)，不填则使用默认值"
                    },
                    WidthOfButtonBulb = new
                    {
                        type = "number",
                        description = "马蹄宽度(cm)，不填则使用默认值"
                    },
                    HeightOfButtonBulb = new
                    {
                        type = "number",
                        description = "马蹄高度(cm)，不填则使用默认值"
                    },
                    HeightOfButtonBulbSlope = new
                    {
                        type = "number",
                        description = "马蹄坡度高度(cm)，不填则使用默认值"
                    },
                    DistanceOfStartOfCrossSection = new
                    {
                        type = "number",
                        description = "支点截面起始距离(cm)，不填则使用默认值"
                    },
                    DistanceOfEndOfCrossSection = new
                    {
                        type = "number",
                        description = "支点截面结束距离(cm)，不填则使用默认值"
                    },
                    SpaceOfDiaphragm = new
                    {
                        type = "number",
                        description = "横隔板间距(cm)，不填则使用默认值"
                    },
                    ThicknessOfDiaphragm = new
                    {
                        type = "number",
                        description = "横隔板厚度(cm)，不填则使用默认值"
                    },
                    NumberOfMiddleDiaphragm = new
                    {
                        type = "integer",
                        description = "中间横隔板数量，不填则使用默认值"
                    },
                    DistanceOfEndDiaphragm = new
                    {
                        type = "number",
                        description = "端横隔板距离(cm)，不填则使用默认值"
                    },
                    WidthOfWetJoint = new
                    {
                        type = "number",
                        description = "湿接缝宽度(cm)，不填则使用默认值"
                    }
                },
                required = new[] { "Name", "X", "Y", "Z" , "Rotation"}
            };

            ChatTool tool = ChatTool.CreateFunctionTool(
                functionName: "add_tbeam",
                functionDescription: "创建混凝土T梁。只需提供名称和位置坐标，其余参数有标准默认值，按需填写即可。",
                functionParameters: BinaryData.FromString(JsonConvert.SerializeObject(arguments))
            );

            return tool;
        }
    }
}