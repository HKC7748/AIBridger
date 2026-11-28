using Autodesk.AutoCAD.ApplicationServices;
using CadBridger.Core.ElementHostManager;
using CadBridger.Tool.Bridge.Beam.Tbeam;
using CadBridger.Tool.Bridge.Beam.Tbeam.View;
using CadBridger.Tool.BridgeManager.TreeNode.Base;
using CadBridger.Tool.Loger;
using CadBridger.Tool.Tool;
using CommunityToolkit.Mvvm.Input;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using MenuItem = CadBridger.Tool.BridgeManager.TreeNode.Base.MenuItem;

namespace CadBridger.Tool.BridgeManager.TreeNode.Tbeam
{
    public sealed partial class TbeamTreeNodeViewModel : BaseTreeNodeViewModel
    {
        private TbeamModel _tbeamModel;

        private TbeamModel TbeamModel
        {
            get => _tbeamModel;
            set => SetProperty(ref _tbeamModel, value);
        }

        protected override void OnNodeClick()
        {
            TbeamEditViewModel tbeamEditViewModel = new TbeamEditViewModel(TbeamModel);
            TbeamEditView tbeamEditView = new TbeamEditView(tbeamEditViewModel);
            ElementHostManager.PropertiesEditorElementHost.Child = tbeamEditView;
        }

        public TbeamTreeNodeViewModel(TbeamModel tbeamModel)
        {
            TbeamModel = tbeamModel;
            MenuItems.Add(new MenuItem("添加实例", InsertInstanceCommand));
            MenuItems.Add(new MenuItem("绘制T梁构造图", AddTbeamDiagramsCommand));
        }

        [RelayCommand]
        private void InsertInstance()
        {
            try
            {
                LogerTool.Log("[InsertInstance]添加实例");
                Document document = Application.DocumentManager.CurrentDocument;
                if (document == null)
                {
                    LogerTool.Log("[InsertInstance]文档为空，添加失败");
                    return;
                }
                TbeamModel.AddTbeamInstance(document);
            }
            catch (Exception exception)
            {
                LogerTool.Log("[InsertInstance]" + exception.GetDetail());
            }
        }

        [RelayCommand]
        private void AddTbeamDiagrams()
        {
            try
            {
                LogerTool.Log("[AddTbeamMidspanMiddleDiagramsCommand]绘制中梁跨中截面");
                Document document = Application.DocumentManager.CurrentDocument;
                if (document == null)
                {
                    LogerTool.Log("[AddTbeamMidspanMiddleDiagramsCommand]文档为空，添加失败");
                    return;
                }
                TbeamModel.AddTbeamDiagrams(document);
            }
            catch (Exception exception)
            {
                LogerTool.Log("[AddTbeamMidspanMiddleDiagramsCommand]" + exception.GetDetail());
            }
        }
    }
}