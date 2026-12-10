using AIBridger.Core.EventManager;
using AIBridger.Tool.PropertiesEditor;
using AIBridger.Tool.Tool;
using AIBridger.Tool.Tool.CadTool.ConfigureTool;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;

namespace AIBridger.Tool.EventManager
{
    public class CadEventManagerHandler: IEventManagerHandler
    {
        public void OnSelectionUpdate(Document document)
        {
            Editor editor = document.Editor;
            try
            {
                editor.WriteMessage("[OnSelectionUpdate]更新属性编辑器\n");
                PropertiesEditorTool.PropertiesEditorUpdate(document);
            }
            catch (Exception exception)
            {
                editor.WriteMessage("[OnSelectionUpdate]更新失败: " + exception.GetDetail() + "\n");
            }
        }

        public void OnChangeDocument(Document document)
        {
            Editor editor = document.Editor;
            try
            {
                PropertiesEditorTool.RegisterPropertiesEditView(document);

                LineTypeTool.InitLineType(document);

                LayerTool.InitLayer(document);

                DimStyleTool.InitDimStyle(document);
            }
            catch (Exception exception)
            {
                editor.WriteMessage("[OnChangeDocument]更新失败" + exception.GetDetail() + "\n");
            }
        }
    }
}