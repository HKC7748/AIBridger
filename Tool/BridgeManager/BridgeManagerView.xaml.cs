using UserControl = System.Windows.Controls.UserControl;

namespace CadBridger.Tool.BridgeManager
{
    public partial class BridgeManagerView : UserControl
    {
        public BridgeManagerView(BridgeManagerViewModel bridgeManagerViewModel)
        {
            InitializeComponent();
            DataContext = bridgeManagerViewModel;
        }
    }
}