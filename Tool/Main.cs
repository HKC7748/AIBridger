using AIBridger.Tool.Agent;
using AIBridger.Tool.CommandManager;
using AIBridger.Tool.EventManager;
using AIBridger.Tool.PropertiesEditor;
using AIBridger.Tool.Tool.CadTool.ConfigureTool;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace AIBridger.Tool
{
    public class Main: IExtensionApplication
    {
        public void Initialize()
        {
            Application.Idle += OnApplicationIdle;
        }

        private void OnApplicationIdle(object sender, EventArgs e)
        {
            Application.Idle -= OnApplicationIdle;
            Document document = Application.DocumentManager.CurrentDocument;

            CommandManagerTool.RegisterCadCommandHandler(document);

            CadEventManagerTool.RegisterCadEventHandler(document);

            PropertiesEditorTool.RegisterPropertiesEditView(document);

            AgentTool.RegisterAIAgent(document);

            LineTypeTool.InitLineType(document);

            LayerTool.InitLayer(document);

            DimStyleTool.InitDimStyle(document);
        }

        public void Terminate()
        {
        }
    }
}