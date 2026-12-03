using AIBridger.Tool.Tool.CadTool.InteractTool;
using Autodesk.AutoCAD.ApplicationServices;

namespace AIBridger.Tool.Agent
{
    public static class AgentTool
    {
        public static async Task AIChatCommand(Document document)
        { 
            Agent agent = new Agent();
            string message = EditorTool.GetString(document, "请输入需求");
            if (string.IsNullOrEmpty(message))
            {
                return;
            }
            await agent.Chat(document, message);
        }
    }
}
