using UserControl = System.Windows.Controls.UserControl;

namespace CadBridger.Tool.Bridge
{
    public partial class BridgePierEditView : UserControl
    {
        public BridgePierEditView(BridgeEditViewModel bridgeEditViewModel)
        {
            InitializeComponent();
            DataContext = bridgeEditViewModel;
        }
    }
}