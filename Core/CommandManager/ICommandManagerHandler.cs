using Autodesk.AutoCAD.ApplicationServices;

namespace CadBridger.Core.CommandManager
{
    public interface ICommandManagerHandler
    {
        public void AddColumnPierCommand(Document document);

        public void AddTbeamCommand(Document document);
    }
}