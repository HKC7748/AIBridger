using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using CadBridger.Core.ElementHostManager;
using CadBridger.Tool.BridgeManager;
using CadBridger.Tool.CommandManager;
using CadBridger.Tool.EventManager;
using CadBridger.Tool.Loger;
using CadBridger.Tool.PropertiesEditor;
using CadBridger.Tool.Tool.CadTool.ConfigureTool;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace CadBridger.Tool
{
    public class Main : IExtensionApplication
    {
        public void Initialize()
        {
            Application.Idle += OnApplicationIdle;
        }

        private void OnApplicationIdle(object sender, EventArgs e)
        {
            Application.Idle -= OnApplicationIdle;
            Document document = Application.DocumentManager.CurrentDocument;
            Editor editor = document.Editor;
            editor.WriteMessage("\nCadBridge.Core 已加载");

            CadCommandManagerTool.RegisterCadCommandHandler(document);

            CadEventManagerTool.RegisterCadEventHandler(document);

            BridgeManagerTool.InitBridgeManagerView();

            PropertiesEditorTool.InitPropertiesEditView();

            LogerTool.InitLogerView();

            LineTypeTool.InitLineType(document);

            LayerTool.InitLayer(document);

            DimStyleTool.InitDimStyle(document);
        }

        public void Terminate()
        {
        }
    }
}