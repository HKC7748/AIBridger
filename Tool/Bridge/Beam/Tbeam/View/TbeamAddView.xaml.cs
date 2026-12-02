using System.Windows;

namespace AIBridger.Tool.Bridge.Beam.Tbeam.View
{
    public partial class TbeamAddView: Window
    {
        public TbeamAddView(TbeamAddViewModel tbeamAddViewModel)
        {
            InitializeComponent();
            DataContext = tbeamAddViewModel;
        }
    }
}