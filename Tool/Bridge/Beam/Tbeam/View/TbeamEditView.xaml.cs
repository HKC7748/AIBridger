using UserControl = System.Windows.Controls.UserControl;

namespace CadBridger.Tool.Bridge.Beam.Tbeam.View
{
    public partial class TbeamEditView : UserControl
    {
        public TbeamEditView(TbeamEditViewModel tbeamEditViewModel)
        {
            InitializeComponent();
            DataContext = tbeamEditViewModel;
        }
    }
}