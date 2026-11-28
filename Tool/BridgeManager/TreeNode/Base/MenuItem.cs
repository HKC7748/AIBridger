using CommunityToolkit.Mvvm.Input;

namespace CadBridger.Tool.BridgeManager.TreeNode.Base
{
    public class MenuItem
    {
        public string Header { get; set; }
        public IRelayCommand RelayCommand { get; set; }

        public MenuItem(string header, IRelayCommand relayCommand)
        {
            Header = header;
            RelayCommand = relayCommand;
        }
    }
}