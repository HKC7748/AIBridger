using Autodesk.AutoCAD.ApplicationServices;
using CadBridger.Core.ElementHostManager;
using CadBridger.Tool.Bridge.Pier.ColumnPier;
using CadBridger.Tool.Bridge.Pier.ColumnPier.View;
using CadBridger.Tool.BridgeManager.TreeNode.Base;
using CadBridger.Tool.Loger;
using CadBridger.Tool.Tool;
using CommunityToolkit.Mvvm.Input;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using MenuItem = CadBridger.Tool.BridgeManager.TreeNode.Base.MenuItem;

namespace CadBridger.Tool.BridgeManager.TreeNode.ColumnPier
{
    public sealed partial class ColumnPierTreeNodeViewModel : BaseTreeNodeViewModel
    {
        private ColumnPierModel _columnPierModel;

        private ColumnPierModel ColumnPierModel
        {
            get => _columnPierModel;
            set => SetProperty(ref _columnPierModel, value);
        }

        public ColumnPierTreeNodeViewModel(ColumnPierModel columnPierModel)
        {
            ColumnPierModel = columnPierModel;
            MenuItems.Add(new MenuItem("添加实例", InsertInstanceCommand));
        }

        protected override void OnNodeClick()
        {
            ColumnPierEditViewModel columnPierEditViewModel = new ColumnPierEditViewModel(ColumnPierModel);
            ColumnPierEditView columnPierEditView = new ColumnPierEditView(columnPierEditViewModel);
            ElementHostManager.PropertiesEditorElementHost.Child = columnPierEditView;
        }

        [RelayCommand]
        private void InsertInstance()
        {
            try
            {
                LogerTool.Log("[InsertInstance]添加柱式墩实例");
                Document document = Application.DocumentManager.CurrentDocument;
                if (document == null)
                {
                    LogerTool.Log("[InsertInstance]文档为空，添加失败");
                    return;
                }
                ColumnPierModel.AddColumnPierInstance(document);
            }
            catch (Exception exception)
            {
                LogerTool.Log("[InsertInstance]" + exception.GetDetail());
            }
        }
    }
}