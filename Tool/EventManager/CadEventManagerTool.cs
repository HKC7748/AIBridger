using Autodesk.AutoCAD.ApplicationServices;
using CadBridger.Tool.Loger;

namespace CadBridger.Tool.EventManager
{
    public static class CadEventManagerTool
    {
        public static void RegisterCadEventHandler(Document document)
        {
            LogerTool.Log("[RegisterCadEventHandler]注册CAD事件处理程序");
            CadBridger.Core.EventManager.EventManager.CadEventManagerHandler = new CadEventManagerHandler();
        }
    }
}