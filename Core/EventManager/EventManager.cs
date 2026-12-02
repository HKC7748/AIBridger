using Autodesk.AutoCAD.ApplicationServices;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace AIBridger.Core.EventManager
{
    public static class EventManager
    {
        public static IEventManagerHandler? CadEventManagerHandler
        {
            get; set;
        }

        public static void RegisterEvents()
        {
            foreach (Document document in Application.DocumentManager)
            {
                document.ImpliedSelectionChanged += OnImpliedSelectionChanged;
            }

            Application.DocumentManager.DocumentCreated += OnDocumentCreated;
            Application.DocumentManager.DocumentActivated += OnDocumentActivated;
        }

        private static void OnImpliedSelectionChanged(object sender, EventArgs e)
        {
            Document document = Application.DocumentManager.CurrentDocument;
            CadEventManagerHandler?.OnSelectionUpdate(document);
        }

        private static void OnDocumentCreated(object sender, DocumentCollectionEventArgs e)
        {
            Document document = Application.DocumentManager.CurrentDocument;
            document.ImpliedSelectionChanged += OnImpliedSelectionChanged;
        }

        private static void OnDocumentActivated(object sender, DocumentCollectionEventArgs e)
        {
            Document document = Application.DocumentManager.CurrentDocument;
            CadEventManagerHandler?.OnChangeDocument(document);
        }
    }
}