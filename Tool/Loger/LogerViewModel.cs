using CommunityToolkit.Mvvm.ComponentModel;

namespace CadBridger.Tool.Loger
{
    public sealed partial class LogerViewModel : ObservableObject
    {
        [ObservableProperty]
        private LogerModel _logerModel;

        public LogerViewModel(LogerModel logerModel)
        {
            LogerModel = logerModel;
        }
    }
}