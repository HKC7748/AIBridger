using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using CadBridger.Tool.BridgeManager.TreeNode.Base;
using CadBridger.Tool.Loger;
using CadBridger.Tool.Tool;
using CadBridger.Tool.Tool.CadTool.EntityTool;
using CadBridger.Tool.Tool.CadTool.InteractTool;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using MenuItem = CadBridger.Tool.BridgeManager.TreeNode.Base.MenuItem;

namespace CadBridger.Tool.BridgeManager.TreeNode.Instance
{
    public sealed partial class InstanceTreeNodeViewModel : BaseTreeNodeViewModel
    {
        [ObservableProperty]
        private ObjectId _blockReferenceId;

        public InstanceTreeNodeViewModel(ObjectId blockReferenceId)
        {
            BlockReferenceId = blockReferenceId;
            MenuItems.Add(new MenuItem("定位实例", ZoomInstanceCommand));
            MenuItems.Add(new MenuItem("删除实例", RemoveInstanceCommand));
        }

        [RelayCommand]
        private void ZoomInstance()
        {
            try
            {
                LogerTool.Log("[ZoomInstance]缩放实例");
                Document document = Application.DocumentManager.CurrentDocument;
                if (document == null)
                {
                    LogerTool.Log("[ZoomInstance]文档为空，缩放失败");
                    return;
                }
                EditorTool.SetSelectionByObjectIds(document, new ObjectIdCollection() { BlockReferenceId });
                ViewTool.ZoomBlockReference(document, BlockReferenceId);
            }
            catch (Exception exception)
            {
                LogerTool.Log("[ZoomInstance]" + exception.GetDetail());
            }
        }

        [RelayCommand]
        private void RemoveInstance()
        {
            try
            {
                LogerTool.Log("[RemoveInstance]删除实例");
                Document document = Application.DocumentManager.CurrentDocument;
                if (document == null)
                {
                    LogerTool.Log("[RemoveInstance]文档为空，删除失败");
                    return;
                }
                DataBaseTool.RemoveDbObjectByObjectId(document, BlockReferenceId);
            }
            catch (Exception exception)
            {
                LogerTool.Log("[RemoveInstance]" + exception.GetDetail());
            }
        }
    }
}