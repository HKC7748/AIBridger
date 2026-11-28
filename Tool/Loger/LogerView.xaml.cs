using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace CadBridger.Tool.Loger;

public partial class LogerView : UserControl
{
    public LogerView(LogerViewModel logerViewModel)
    {
        InitializeComponent();
        DataContext = logerViewModel;
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e)
    {
        LogTextBox.ScrollToEnd();
    }
}