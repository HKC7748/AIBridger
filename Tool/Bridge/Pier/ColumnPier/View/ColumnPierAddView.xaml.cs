using System.Windows;

namespace CadBridger.Tool.Bridge.Pier.ColumnPier.View
{
    public partial class ColumnPierAddView : Window
    {
        public ColumnPierAddView(ColumnPierAddViewModel columnPierAddViewModel)
        {
            InitializeComponent();
            DataContext = columnPierAddViewModel;
        }
    }
}