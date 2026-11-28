using Autodesk.AutoCAD.ApplicationServices;
using CadBridger.Tool.Bridge.Pier.ColumnPier;
using CadBridger.Tool.BridgeManager.TreeNode.Base;
using CadBridger.Tool.Loger;
using CadBridger.Tool.Tool;
using CommunityToolkit.Mvvm.Input;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using MenuItem = CadBridger.Tool.BridgeManager.TreeNode.Base.MenuItem;

namespace CadBridger.Tool.BridgeManager.TreeNode.ColumnPier
{
    public sealed partial class ColumnPierRootTreeNodeViewModel : BaseTreeNodeViewModel
    {
        public ColumnPierRootTreeNodeViewModel()
        {
            MenuItems.Add(new MenuItem("添加柱式墩", InsertColumnPierCommand));
        }

        [RelayCommand]
        private void InsertColumnPier()
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            try
            {
                LogerTool.Log("[InsertColumnPierCommand]添加柱式墩");
                if (document == null)
                {
                    LogerTool.Log("[InsertColumnPierCommand]文档为空，添加失败");
                    return;
                }
                ColumnPierTool.AddColumnPierCommand(document);
            }
            catch (Exception exception)
            {
                LogerTool.Log("[InsertColumnPierCommand]添加失败: " + exception.GetDetail());
            }
        }
    }
}