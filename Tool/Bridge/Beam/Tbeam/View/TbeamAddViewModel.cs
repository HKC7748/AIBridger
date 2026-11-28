using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace CadBridger.Tool.Bridge.Beam.Tbeam.View
{
    public sealed partial class TbeamAddViewModel : ObservableObject
    {
        private TbeamModel _tbeamModel;

        public TbeamModel TbeamModel
        {
            get => _tbeamModel;
            private set => SetProperty(ref _tbeamModel, value);
        }

        [ObservableProperty]
        private bool _result;

        public TbeamAddViewModel(TbeamModel tbeamModel)
        {
            TbeamModel = tbeamModel;
        }

        [RelayCommand]
        private void Ok(Window window)
        {
            Result = true;
            window.DialogResult = true;
            window.Close();
        }

        [RelayCommand]
        private void Cancel(Window window)
        {
            Result = false;
            window.DialogResult = false;
            window.Close();
        }
    }
}