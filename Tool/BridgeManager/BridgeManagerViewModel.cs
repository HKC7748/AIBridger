using CadBridger.Tool.BridgeManager.TreeNode.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace CadBridger.Tool.BridgeManager
{
    public sealed partial class BridgeManagerViewModel : ObservableObject
    {
        [ObservableProperty]
        private BridgeManagerModel _bridgeManagerModel;

        [ObservableProperty]
        private ObservableCollection<BaseTreeNodeViewModel> _treeNodes;

        public BridgeManagerViewModel(BridgeManagerModel bridgeManagerModel)
        {
            BridgeManagerTool.TreeNodesRefreshRequested += OnTreeNodesRefreshRequested;
            BridgeManagerModel = bridgeManagerModel;
        }

        private void OnTreeNodesRefreshRequested()
        {
            TreeNodes = BridgeManagerTool.GetTreeNodes();
        }
    }
}