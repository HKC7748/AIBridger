using UserControl = System.Windows.Controls.UserControl;

namespace CadBridger.Tool.Bridge.Pier.ColumnPier.View
{
    public partial class ColumnPierEditView : UserControl
    {
        public ColumnPierEditView(ColumnPierEditViewModel columnPierEditViewModel)
        {
            InitializeComponent();
            DataContext = columnPierEditViewModel;
        }
    }
}