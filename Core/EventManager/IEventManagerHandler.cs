using Autodesk.AutoCAD.ApplicationServices;

namespace CadBridger.Core.EventManager
{
    public interface IEventManagerHandler
    {
        public void OnSelectionUpdate(Document document);

        public void OnBridgeManagerUpdate(Document document);

        public void OnInitConfigure(Document document);
    }
}