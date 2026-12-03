using AIBridger.Tool.Bridge.Pier.ColumnPier;
using Autodesk.AutoCAD.ApplicationServices;
using Newtonsoft.Json;
using OpenAI.Chat;

namespace AIBridger.Tool.Agent.BeamRequest.ColumnPierRequest
{
    public static class ColumnPierRequestTool
    {
        public static async Task<string> AddColumnPierRequestHandler(Document document, string arguments)
        {
            ColumnPierRequest? request = JsonConvert.DeserializeObject<ColumnPierRequest>(arguments);

            if (request == null)
            {
                return "错误：无法解析参数，请检查输入格式";
            }

            ColumnPierModel model = new ColumnPierModel();

            // 基础参数
            model.Name = request.Name;
            model.X = request.X;
            model.Y = request.Y;
            model.Z = request.Z;

            if (request.Rotation.HasValue)
                model.Rotation = request.Rotation.Value;

            // 盖梁参数
            if (request.LengthOfPierCap.HasValue)
                model.LengthOfPierCap = request.LengthOfPierCap.Value;
            if (request.WidthOfPierCap.HasValue)
                model.WidthOfPierCap = request.WidthOfPierCap.Value;
            if (request.HeightOfPierCap.HasValue)
                model.HeightOfPierCap = request.HeightOfPierCap.Value;
            if (request.LengthOfPierCapSlope.HasValue)
                model.LengthOfPierCapSlope = request.LengthOfPierCapSlope.Value;
            if (request.HeightOfPierCapSlope.HasValue)
                model.HeightOfPierCapSlope = request.HeightOfPierCapSlope.Value;

            // 抗震挡块参数
            if (request.LengthOfShearKey.HasValue)
                model.LengthOfShearKey = request.LengthOfShearKey.Value;
            if (request.WidthOfShearKey.HasValue)
                model.WidthOfShearKey = request.WidthOfShearKey.Value;
            if (request.HeightOfShearKey.HasValue)
                model.HeightOfShearKey = request.HeightOfShearKey.Value;
            if (request.GapOfShearKey.HasValue)
                model.GapOfShearKey = request.GapOfShearKey.Value;

            // 支座参数
            if (request.RowOfBearing.HasValue)
                model.RowOfBearing = request.RowOfBearing.Value;
            if (request.ColumnOfBearing.HasValue)
                model.ColumnOfBearing = request.ColumnOfBearing.Value;
            if (request.RowSpaceOfBearing.HasValue)
                model.RowSpaceOfBearing = request.RowSpaceOfBearing.Value;
            if (request.ColumnSpaceOfBearing.HasValue)
                model.ColumnSpaceOfBearing = request.ColumnSpaceOfBearing.Value;
            if (request.LengthOfBearingPedestal.HasValue)
                model.LengthOfBearingPedestal = request.LengthOfBearingPedestal.Value;
            if (request.HeightOfBearingPedestal.HasValue)
                model.HeightOfBearingPedestal = request.HeightOfBearingPedestal.Value;
            if (request.DiameterOfRubberGasket.HasValue)
                model.DiameterOfRubberGasket = request.DiameterOfRubberGasket.Value;
            if (request.HeightOfRubberGasket.HasValue)
                model.HeightOfRubberGasket = request.HeightOfRubberGasket.Value;

            // 墩柱参数
            if (request.NumberOfPierColumn.HasValue)
                model.NumberOfPierColumn = request.NumberOfPierColumn.Value;
            if (request.SpaceOfPierColumn.HasValue)
                model.SpaceOfPierColumn = request.SpaceOfPierColumn.Value;
            if (request.HeightOfPierColumn.HasValue)
                model.HeightOfPierColumn = request.HeightOfPierColumn.Value;
            if (request.DiameterOfPierColumn.HasValue)
                model.DiameterOfPierColumn = request.DiameterOfPierColumn.Value;

            // 系梁参数
            if (request.NumberOfTieBeam.HasValue)
                model.NumberOfTieBeam = request.NumberOfTieBeam.Value;
            if (request.SpaceOfTieBeam.HasValue)
                model.SpaceOfTieBeam = request.SpaceOfTieBeam.Value;
            if (request.WidthOfTieBeam.HasValue)
                model.WidthOfTieBeam = request.WidthOfTieBeam.Value;
            if (request.HeightOfTieBeam.HasValue)
                model.HeightOfTieBeam = request.HeightOfTieBeam.Value;

            // 承台参数
            if (request.LengthOfFoundation.HasValue)
                model.LengthOfFoundation = request.LengthOfFoundation.Value;
            if (request.WidthOfFoundation.HasValue)
                model.WidthOfFoundation = request.WidthOfFoundation.Value;
            if (request.HeightOfFoundation.HasValue)
                model.HeightOfFoundation = request.HeightOfFoundation.Value;

            // 桩参数
            if (request.RowOfPile.HasValue)
                model.RowOfPile = request.RowOfPile.Value;
            if (request.ColumnOfPile.HasValue)
                model.ColumnOfPile = request.ColumnOfPile.Value;
            if (request.RowSpaceOfPile.HasValue)
                model.RowSpaceOfPile = request.RowSpaceOfPile.Value;
            if (request.ColumnSpaceOfPile.HasValue)
                model.ColumnSpaceOfPile = request.ColumnSpaceOfPile.Value;
            if (request.DiameterOfPile.HasValue)
                model.DiameterOfPile = request.DiameterOfPile.Value;
            if (request.HeightOfPile.HasValue)
                model.HeightOfPile = request.HeightOfPile.Value;

            // 调用绘图方法（假设 ColumnPierTool 存在且与 TbeamTool 结构一致）
            ColumnPierTool.AddColumnPier(document, model);

            Dictionary<string, string> result = new Dictionary<string, string>()
            {
                {"result", "success"},
                {"data", JsonConvert.SerializeObject(model)}
            };
            return JsonConvert.SerializeObject(result);
        }

        public static ChatTool AddColumnPierRequestChatTool()
        {
            object arguments = new
            {
                type = "object",
                properties = new
                {
                    // 基础参数
                    Name = new
                    {
                        type = "string",
                        description = "桥墩名称"
                    },
                    X = new
                    {
                        type = "number",
                        description = "插入点X坐标(cm)。插入点为桥墩中心点"
                    },
                    Y = new
                    {
                        type = "number",
                        description = "插入点Y坐标(cm)。插入点为桥墩中心点"
                    },
                    Z = new
                    {
                        type = "number",
                        description = "插入点Z坐标(cm)。插入点为桥墩底面中心点，即桥墩顶部高程"
                    },
                    Rotation = new
                    {
                        type = "number",
                        description = "方位角(度)，桥梁中心线的方向"
                    },

                    // 盖梁参数
                    LengthOfPierCap = new
                    {
                        type = "number",
                        description = "盖梁长度(cm)，不填则使用默认值"
                    },
                    WidthOfPierCap = new
                    {
                        type = "number",
                        description = "盖梁宽度(cm)，不填则使用默认值"
                    },
                    HeightOfPierCap = new
                    {
                        type = "number",
                        description = "盖梁高度(cm)，不填则使用默认值"
                    },
                    LengthOfPierCapSlope = new
                    {
                        type = "number",
                        description = "盖梁斜坡长度(cm)，不填则使用默认值"
                    },
                    HeightOfPierCapSlope = new
                    {
                        type = "number",
                        description = "盖梁斜坡高度(cm)，不填则使用默认值"
                    },

                    // 抗震挡块参数
                    LengthOfShearKey = new
                    {
                        type = "number",
                        description = "抗震挡块长度(cm)，不填则使用默认值"
                    },
                    WidthOfShearKey = new
                    {
                        type = "number",
                        description = "抗震挡块宽度(cm)，不填则使用默认值"
                    },
                    HeightOfShearKey = new
                    {
                        type = "number",
                        description = "抗震挡块高度(cm)，不填则使用默认值"
                    },
                    GapOfShearKey = new
                    {
                        type = "number",
                        description = "抗震挡块间隙(cm)，不填则使用默认值"
                    },

                    // 支座参数
                    RowOfBearing = new
                    {
                        type = "integer",
                        description = "支座行数，不填则使用默认值"
                    },
                    ColumnOfBearing = new
                    {
                        type = "integer",
                        description = "支座列数，不填则使用默认值"
                    },
                    RowSpaceOfBearing = new
                    {
                        type = "number",
                        description = "支座行距(cm)，不填则使用默认值"
                    },
                    ColumnSpaceOfBearing = new
                    {
                        type = "number",
                        description = "支座列距(cm)，不填则使用默认值"
                    },
                    LengthOfBearingPedestal = new
                    {
                        type = "number",
                        description = "支座垫石长度(cm)，不填则使用默认值"
                    },
                    HeightOfBearingPedestal = new
                    {
                        type = "number",
                        description = "支座垫石高度(cm)，不填则使用默认值"
                    },
                    DiameterOfRubberGasket = new
                    {
                        type = "number",
                        description = "橡胶垫块直径(cm)，不填则使用默认值"
                    },
                    HeightOfRubberGasket = new
                    {
                        type = "number",
                        description = "橡胶垫块高度(cm)，不填则使用默认值"
                    },

                    // 墩柱参数
                    NumberOfPierColumn = new
                    {
                        type = "integer",
                        description = "墩柱数量，不填则使用默认值"
                    },
                    SpaceOfPierColumn = new
                    {
                        type = "number",
                        description = "墩柱间距(cm)，不填则使用默认值"
                    },
                    HeightOfPierColumn = new
                    {
                        type = "number",
                        description = "墩柱高度(cm)，不填则使用默认值"
                    },
                    DiameterOfPierColumn = new
                    {
                        type = "number",
                        description = "墩柱直径(cm)，不填则使用默认值"
                    },

                    // 系梁参数
                    NumberOfTieBeam = new
                    {
                        type = "integer",
                        description = "系梁数量，不填则使用默认值"
                    },
                    SpaceOfTieBeam = new
                    {
                        type = "number",
                        description = "系梁间距(cm)，不填则使用默认值"
                    },
                    WidthOfTieBeam = new
                    {
                        type = "number",
                        description = "系梁宽度(cm)，不填则使用默认值"
                    },
                    HeightOfTieBeam = new
                    {
                        type = "number",
                        description = "系梁高度(cm)，不填则使用默认值"
                    },

                    // 承台参数
                    LengthOfFoundation = new
                    {
                        type = "number",
                        description = "承台长度(cm)，不填则使用默认值"
                    },
                    WidthOfFoundation = new
                    {
                        type = "number",
                        description = "承台宽度(cm)，不填则使用默认值"
                    },
                    HeightOfFoundation = new
                    {
                        type = "number",
                        description = "承台高度(cm)，不填则使用默认值"
                    },

                    // 桩参数
                    RowOfPile = new
                    {
                        type = "integer",
                        description = "桩行数，不填则使用默认值"
                    },
                    ColumnOfPile = new
                    {
                        type = "integer",
                        description = "桩列数，不填则使用默认值"
                    },
                    RowSpaceOfPile = new
                    {
                        type = "number",
                        description = "桩行距(cm)，不填则使用默认值"
                    },
                    ColumnSpaceOfPile = new
                    {
                        type = "number",
                        description = "桩列距(cm)，不填则使用默认值"
                    },
                    DiameterOfPile = new
                    {
                        type = "number",
                        description = "桩直径(cm)，不填则使用默认值"
                    },
                    HeightOfPile = new
                    {
                        type = "number",
                        description = "桩高度(cm)，不填则使用默认值"
                    }
                },
                required = new[] { "Name", "X", "Y", "Z", "Rotation" }
            };

            ChatTool tool = ChatTool.CreateFunctionTool(
                functionName: "add_column_pier",
                functionDescription: "创建混凝土柱式桥墩。只需提供名称和位置坐标，其余参数有标准默认值，按需填写即可。",
                functionParameters: BinaryData.FromString(JsonConvert.SerializeObject(arguments))
            );

            return tool;
        }
    }
}