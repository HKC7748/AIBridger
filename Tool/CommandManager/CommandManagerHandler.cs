using AIBridger.Core.CommandManager;
using AIBridger.Tool.Agent;
using AIBridger.Tool.Bridge.Beam.Tbeam;
using AIBridger.Tool.Bridge.Pier.ColumnPier;
using AIBridger.Tool.Tool;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;

namespace AIBridger.Tool.CommandManager
{
    public class CommandManagerHandler: ICommandManagerHandler
    {
        public void AddColumnPierCommand(Document document)
        {
            Editor editor = document.Editor;
            try
            {
                editor.WriteMessage("[AddColumnPierCommand]添加柱式墩\n");
                ColumnPierTool.AddColumnPierCommand(document);
            }
            catch (Exception exception)
            {
                editor.WriteMessage("[AddColumnPierCommand]添加失败: " + exception.GetDetail() + "\n");
            }
        }

        public void AddTbeamCommand(Document document)
        {
            Editor editor = document.Editor;
            try
            {
                editor.WriteMessage("[AddTbeamCommand]添加桥墩\n");
                TbeamTool.AddTbeamCommand(document);
            }
            catch (Exception exception)
            {
                editor.WriteMessage("[AddTbeamCommand]添加失败: " + exception.GetDetail() + "\n");
            }
        }

        public void AIChat(Document document)
        {
            Editor editor = document.Editor;
            try
            {
                editor.WriteMessage("[AIChatAsync]开始AI对话\n");
                AgentTool.AIChatCommand(document);
            }
            catch (Exception exception)
            {
                editor.WriteMessage("[AIChatAsync]失败: " + exception.GetDetail() + "\n");
            }
        }

        public void NewSessionCommand(Document document)
        {
            Editor editor = document.Editor;
            try
            {
                editor.WriteMessage("[NewSessionCommand]开始新的会话\n");
                AgentTool.NewAISessionCommand(document);
            }
            catch (Exception exception)
            {
                editor.WriteMessage("[NewSessionCommand]失败: " + exception.GetDetail() + "\n");
            }
        }
        public void SetAPIKeyCommand(Document document)
        {
            Editor editor = document.Editor;
            try
            {
                editor.WriteMessage("[SetAPIKeyCommand]设置API密钥\n");
                AgentTool.SetAPIKeyCommand(document);
            }
            catch (Exception exception)
            {
                editor.WriteMessage("[SetAPIKeyCommand]失败: " + exception.GetDetail() + "\n");
            }
        }
    }
}