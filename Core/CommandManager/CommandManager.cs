using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace AIBridger.Core.CommandManager
{
    public static class CommandManager
    {
        public static ICommandManagerHandler? CadCommandManagerHandler
        {
            get; set;
        }

        [CommandMethod("SHOW_VIEWS")]
        public static void ShowViews()
        {
            ElementHostManager.ElementHostManager.ShowViews();
        }

        [CommandMethod("ADD_COLUMN_PIER")]
        public static void InsertPierCommand()
        {
            Document document = Application.DocumentManager.CurrentDocument;
            CadCommandManagerHandler?.AddColumnPierCommand(document);
        }

        [CommandMethod("ADD_TBEAM")]
        public static void InsertTbeamCommand()
        {
            Document document = Application.DocumentManager.CurrentDocument;
            CadCommandManagerHandler?.AddTbeamCommand(document);
        }

        [CommandMethod("AI_CHAT")]
        public static void AIChat()
        {
            Document document = Application.DocumentManager.CurrentDocument;
            CadCommandManagerHandler?.AIChat(document);
        }

        [CommandMethod("NEW_SESSION")]
        public static void NewSession()
        {
            Document document = Application.DocumentManager.CurrentDocument;
            CadCommandManagerHandler?.NewSessionCommand(document);
        }

        [CommandMethod("SET_API_KEY")]
        public static void SetAPIKey()
        {
            Document document = Application.DocumentManager.CurrentDocument;
            CadCommandManagerHandler?.SetAPIKeyCommand(document);
        }
    }
}