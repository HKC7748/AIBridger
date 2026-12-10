using Autodesk.AutoCAD.ApplicationServices;

namespace AIBridger.Core.CommandManager
{
    public interface ICommandManagerHandler
    {
        public void AddColumnPierCommand(Document document);

        public void AddTbeamCommand(Document document);

        public void AIChat(Document document);

        public void NewAISessionCommand(Document document);
    }
}