using Autodesk.AutoCAD.ApplicationServices;

namespace AIBridger.Core.EventManager
{
    public interface IEventManagerHandler
    {
        public void OnSelectionUpdate(Document document);

        public void OnChangeDocument(Document document);
    }
}