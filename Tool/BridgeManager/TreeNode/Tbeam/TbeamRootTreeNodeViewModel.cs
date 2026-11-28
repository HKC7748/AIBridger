using Autodesk.AutoCAD.ApplicationServices;
using CadBridger.Tool.Bridge.Beam.Tbeam;
using CadBridger.Tool.BridgeManager.TreeNode.Base;
using CadBridger.Tool.Loger;
using CadBridger.Tool.Tool;
using CommunityToolkit.Mvvm.Input;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using MenuItem = CadBridger.Tool.BridgeManager.TreeNode.Base.MenuItem;

namespace CadBridger.Tool.BridgeManager.TreeNode.Tbeam
{
    public sealed partial class TbeamRootTreeNodeViewModel : BaseTreeNodeViewModel
    {
        public TbeamRootTreeNodeViewModel()
        {
            MenuItems.Add(new MenuItem("添加T梁", InsertTbeamCommand));
        }

        [RelayCommand]
        private void InsertTbeam()
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            try
            {
                LogerTool.Log("[InsertTbeamCommand]添加T梁");
                if (document == null)
                {
                    LogerTool.Log("[InsertTbeamCommand]文档为空，添加失败");
                    return;
                }
                TbeamTool.AddTbeamCommand(document);
            }
            catch (Exception exception)
            {
                LogerTool.Log("[InsertTbeamCommand]添加失败: " + exception.GetDetail());
            }
        }
    }
}