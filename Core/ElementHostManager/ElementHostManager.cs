using Autodesk.AutoCAD.Windows;
using System.Windows.Forms.Integration;

namespace AIBridger.Core.ElementHostManager
{
    public static class ElementHostManager
    {
        private static PaletteSet? PropertiesEditorPaletteSet
        {
            get; set;
        }

        public static ElementHost? PropertiesEditorElementHost
        {
            get; set;
        }

        public static void InitPropertiesEditView()
        {
            PropertiesEditorPaletteSet = new PaletteSet("属性编辑器");
            PropertiesEditorPaletteSet.Visible = true;
            PropertiesEditorElementHost = new ElementHost();
            PropertiesEditorElementHost.Dock = DockStyle.Fill;
            PropertiesEditorPaletteSet.Add("属性编辑器", PropertiesEditorElementHost);
            PropertiesEditorPaletteSet.Dock = DockSides.Right;
        }

        public static void ShowViews()
        {
            PropertiesEditorPaletteSet.Visible = true;
        }
    }
}