using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace CadBridger.Tool.BridgeManager.TreeNode.Base
{
    public partial class BaseTreeNodeViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        private bool _isSelected;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value)
                    return;
                SetProperty(ref _isSelected, value);
                if (_isSelected)
                {
                    OnNodeClick();
                }
            }
        }

        [ObservableProperty]
        private bool _isExpanded = true;

        protected virtual void OnNodeClick()
        {
        }

        [ObservableProperty]
        private ObservableCollection<MenuItem> _menuItems = new();

        [ObservableProperty]
        private ObservableCollection<BaseTreeNodeViewModel> _children = new();

        public BaseTreeNodeViewModel()
        {
        }
    }
}