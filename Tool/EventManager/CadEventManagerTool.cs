using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;

namespace AIBridger.Tool.EventManager
{
    public static class CadEventManagerTool
    {
        public static void RegisterCadEventHandler(Document document)
        {
            Editor editor = document.Editor;
            editor.WriteMessage("[RegisterCadEventHandler]注册CAD事件处理程序\n");
            Core.EventManager.EventManager.CadEventManagerHandler = new CadEventManagerHandler();
        }
    }
}