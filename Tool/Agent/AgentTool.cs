using AIBridger.Tool.Bridge.Base;
using AIBridger.Tool.Bridge.Beam.Tbeam;
using AIBridger.Tool.Bridge.Pier.ColumnPier;
using AIBridger.Tool.Tool.CadTool.InteractTool;
using Autodesk.AutoCAD.EditorInput;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;
using System.ComponentModel;
using Application = Autodesk.AutoCAD.ApplicationServices.Application;
using Document = Autodesk.AutoCAD.ApplicationServices.Document;

namespace AIBridger.Tool.Agent
{
    public static class AgentTool
    {
        public static async Task AIChatAsync(Document document, string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return;
            }
            Editor editor = document.Editor;
            await foreach (AgentResponseUpdate? update in AgentModel.AIAgent.RunStreamingAsync(message, AgentModel.Session))
            {
                if (!string.IsNullOrEmpty(update.Text))
                {
                    editor.WriteMessage(update.Text);
                }
            }
            editor.WriteMessage("\n");
        }

        public static void AIChatCommand(Document document)
        {
            string message = EditorTool.GetString(document, "");
            if (string.IsNullOrEmpty(message))
            {
                return;
            }
            _ = AIChatAsync(document, message);
        }


        public static async Task RegisterAIAgentAsync()
        {
            string apiKey = "you-api-key";
            string modelName = "deepseek-flash";
            string url = "https://api.deepseek.com";

            OpenAIClient openAIClient = new OpenAIClient(
                new ApiKeyCredential(apiKey),
                new OpenAIClientOptions
                {
                    Endpoint = new Uri(url)
                });

            IChatClient chatClient = openAIClient.GetChatClient(modelName).AsIChatClient();

            AgentModel.AIAgent = chatClient.AsAIAgent(
                "你是一个AI桥梁建模助手",
                "AI桥梁建模助手",
                "AI桥梁建模助手",
                [
                    AIFunctionFactory.Create(AgentTool.AddColumnPierFoundation),
                    AIFunctionFactory.Create(AgentTool.AddTbeamFoundation)
                ]);

            AgentModel.Session = await AgentModel.AIAgent.CreateSessionAsync();
        }

        public static void RegisterAIAgent(Document document)
        {
            Editor editor = document.Editor;
            editor.WriteMessage("[RegisterAIAgent]注册Agent代理程序\n");
            _ = RegisterAIAgentAsync();
        }

        public static async Task NewAISessionAsync(Document document)
        {
            AgentModel.Session = await AgentModel.AIAgent.CreateSessionAsync();
        }

        public static void NewAISessionCommand(Document document)
        {
            _ = NewAISessionAsync(document);
        }

        [Description("添加T形梁")]
#pragma warning disable S107
        public static void AddTbeamFoundation(
            [Description("T形梁的名称")] string name,
            [Description("T形梁的控制点X坐标,起始端中心点")] double x,
            [Description("T形梁的控制点Y坐标,起始端中心点")] double y,
            [Description("T形梁的控制点Z坐标,T梁底部高程,一般和桥墩控制点同高程值")] double z,
            [Description("T形梁的方位角(角度制)")] double rotation,
            [Description("T形梁的起始端与基座中心点之间的距离")] double beamEndGap = 15,
            [Description("T形梁的跨度(梁长)")] double spanLength = 3000,
            [Description("T形梁的梁高")] double height = 200,
            [Description("T形梁的数量(横向片数)")] int numberOfTbeam = 4,
            [Description("翼缘板宽度")] double widthOfFlange = 240,
            [Description("翼缘板厚度(高度)")] double heightOfFlange = 15,
            [Description("翼缘板承托宽度")] double widthOfFlangeHaunch = 40,
            [Description("翼缘板承托高度")] double heightOfFlangeHaunch = 12.5,
            [Description("腹板宽度")] double widthOfWeb = 20,
            [Description("马蹄(下翼缘)宽度")] double widthOfButtonBulb = 50,
            [Description("马蹄(下翼缘)高度")] double heightOfButtonBulb = 30,
            [Description("马蹄斜面高度")] double heightOfButtonBulbSlope = 10,
            [Description("支点截面段长度(距梁端的距离)")] double distanceOfStartOfCrossSection = 300,
            [Description("跨中截面段距梁端的距离")] double distanceOfEndOfCrossSection = 750,
            [Description("横隔板间距")] double spaceOfDiaphragm = 600,
            [Description("横隔板厚度")] double thicknessOfDiaphragm = 16,
            [Description("中横隔板数量")] int numberOfMiddleDiaphragm = 3,
            [Description("端横隔板距梁端的距离")] double distanceOfEndDiaphragm = 50,
            [Description("湿接缝宽度")] double widthOfWetJoint = 60)
#pragma warning restore S107
        {
            TbeamModel tbeamModel = new TbeamModel
            {
                Type = BridgeComponentType.Tbeam,
                Name = name,
                X = x,
                Y = y,
                Z = z,
                Rotation = rotation,
                BeamEndGap = beamEndGap,
                SpanLength = spanLength,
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
            Document document = Application.DocumentManager.CurrentDocument;
            TbeamTool.AddTbeam(document, tbeamModel);
        }


        [Description("添加柱式墩")]
#pragma warning disable S107
        public static void AddColumnPierFoundation(
            [Description("柱式墩的名称")] string name,
            [Description("柱式墩的控制点X坐标,桥墩平面中心点")] double x,
            [Description("柱式墩的控制点Y坐标,桥墩平面中心点")] double y,
            [Description("柱式墩的控制点Z坐标,墩顶部橡胶垫块高程,为墩与梁连接处高程,一般和梁控制点同高程值")] double z,
            [Description("柱式墩的方位角(角度制)")] double rotation,
            [Description("盖梁长度")] double lengthOfPierCap = 1000,
            [Description("盖梁宽度")] double widthOfPierCap = 180,
            [Description("盖梁高度")] double heightOfPierCap = 150,
            [Description("盖梁倒角长度")] double lengthOfPierCapSlope = 150,
            [Description("盖梁倒角高度")] double heightOfPierCapSlope = 100,
            [Description("抗震挡块长度")] double lengthOfShearKey = 50,
            [Description("抗震挡块宽度")] double widthOfShearKey = 180,
            [Description("抗震挡块高度")] double heightOfShearKey = 50,
            [Description("抗震挡块间隙")] double gapOfShearKey = 65,
            [Description("支座行数")] int rowOfBearing = 2,
            [Description("支座列数")] int columnOfBearing = 4,
            [Description("支座行间距")] double rowSpaceOfBearing = 100,
            [Description("支座列间距")] double columnSpaceOfBearing = 240,
            [Description("支座垫石长度")] double lengthOfBearingPedestal = 50,
            [Description("支座垫石高度")] double heightOfBearingPedestal = 10,
            [Description("橡胶垫块直径")] double diameterOfRubberGasket = 40,
            [Description("橡胶垫块高度")] double heightOfRubberGasket = 10,
            [Description("墩柱数量")] int numberOfPierColumn = 2,
            [Description("墩柱间距")] double spaceOfPierColumn = 430,
            [Description("墩柱高度")] double heightOfPierColumn = 1000,
            [Description("墩柱直径")] double diameterOfPierColumn = 120,
            [Description("系梁数量")] int numberOfTieBeam = 2,
            [Description("系梁间距")] double spaceOfTieBeam = 300,
            [Description("系梁宽度")] double widthOfTieBeam = 60,
            [Description("系梁高度")] double heightOfTieBeam = 120,
            [Description("承台长度")] double lengthOfFoundation = 800,
            [Description("承台宽度")] double widthOfFoundation = 400,
            [Description("承台高度")] double heightOfFoundation = 120,
            [Description("桩行数")] int rowOfPile = 2,
            [Description("桩列数")] int columnOfPile = 4,
            [Description("桩行间距")] double rowSpaceOfPile = 200,
            [Description("桩列间距")] double columnSpaceOfPile = 200,
            [Description("桩直径")] double diameterOfPile = 100,
            [Description("桩高度")] double heightOfPile = 1500)
#pragma warning restore S107
        {
            ColumnPierModel columnPierModel = new ColumnPierModel
            {
                Type = BridgeComponentType.ColumnPier,
                Name = name,
                X = x,
                Y = y,
                Z = z,
                Rotation = rotation,

                LengthOfPierCap = lengthOfPierCap,
                WidthOfPierCap = widthOfPierCap,
                HeightOfPierCap = heightOfPierCap,
                LengthOfPierCapSlope = lengthOfPierCapSlope,
                HeightOfPierCapSlope = heightOfPierCapSlope,

                LengthOfShearKey = lengthOfShearKey,
                WidthOfShearKey = widthOfShearKey,
                HeightOfShearKey = heightOfShearKey,
                GapOfShearKey = gapOfShearKey,

                RowOfBearing = rowOfBearing,
                ColumnOfBearing = columnOfBearing,
                RowSpaceOfBearing = rowSpaceOfBearing,
                ColumnSpaceOfBearing = columnSpaceOfBearing,
                LengthOfBearingPedestal = lengthOfBearingPedestal,
                HeightOfBearingPedestal = heightOfBearingPedestal,
                DiameterOfRubberGasket = diameterOfRubberGasket,
                HeightOfRubberGasket = heightOfRubberGasket,

                NumberOfPierColumn = numberOfPierColumn,
                SpaceOfPierColumn = spaceOfPierColumn,
                HeightOfPierColumn = heightOfPierColumn,
                DiameterOfPierColumn = diameterOfPierColumn,

                NumberOfTieBeam = numberOfTieBeam,
                SpaceOfTieBeam = spaceOfTieBeam,
                WidthOfTieBeam = widthOfTieBeam,
                HeightOfTieBeam = heightOfTieBeam,

                LengthOfFoundation = lengthOfFoundation,
                WidthOfFoundation = widthOfFoundation,
                HeightOfFoundation = heightOfFoundation,

                RowOfPile = rowOfPile,
                ColumnOfPile = columnOfPile,
                RowSpaceOfPile = rowSpaceOfPile,
                ColumnSpaceOfPile = columnSpaceOfPile,
                DiameterOfPile = diameterOfPile,
                HeightOfPile = heightOfPile
            };
            Document document = Application.DocumentManager.CurrentDocument;
            ColumnPierTool.AddColumnPier(document, columnPierModel);
        }
    }
}
