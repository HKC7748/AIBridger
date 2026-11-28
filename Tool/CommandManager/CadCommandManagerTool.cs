using Autodesk.AutoCAD.ApplicationServices;
using CadBridger.Tool.Loger;

namespace CadBridger.Tool.CommandManager
{
    public static class CadCommandManagerTool
    {
        public static void RegisterCadCommandHandler(Document document)
        {
            LogerTool.Log("[RegisterCadCommandHandler]注册CAD命令处理程序");
            CadBridger.Core.CommandManager.CommandManager.CadCommandManagerHandler = new CadCommandManagerHandler();
        }
    }
}