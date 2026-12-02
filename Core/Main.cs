using Autodesk.AutoCAD.Runtime;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;


namespace AIBridger.Core
{
    public class Main: IExtensionApplication
    {
        public void Initialize()
        {
            Application.Idle += OnApplicationIdle;
        }

        private void OnApplicationIdle(object sender, EventArgs e)
        {
            Application.Idle -= OnApplicationIdle;
            EventManager.EventManager.RegisterEvents();
            ElementHostManager.ElementHostManager.InitPropertiesEditView();
        }

        public void Terminate()
        {
        }
    }
}