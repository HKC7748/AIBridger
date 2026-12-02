using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;

namespace AIBridger.Tool.CommandManager;

public static class CadCommandManagerTool
{
    public static void RegisterCadCommandHandler(Document document)
    {
        Editor editor = document.Editor;
        editor.WriteMessage("[RegisterCadCommandHandler]注册CAD命令处理程序\n");
        Core.CommandManager.CommandManager.CadCommandManagerHandler = new CommandManagerHandler();
    }
}