using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace CadBridger.Tool.Bridge.Pier.ColumnPier.View
{
    public sealed partial class ColumnPierAddViewModel : ObservableObject
    {
        private ColumnPierModel _columnPierModel;

        public ColumnPierModel ColumnPierModel
        {
            get => _columnPierModel;
            private set => SetProperty(ref _columnPierModel, value);
        }

        [ObservableProperty]
        private bool _result;

        public ColumnPierAddViewModel(ColumnPierModel columnPierModel)
        {
            ColumnPierModel = columnPierModel;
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