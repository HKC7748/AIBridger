using Autodesk.AutoCAD.ApplicationServices;
using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace CadBridger.Tool.Bridge.Pier.ColumnPier.View
{
    public sealed partial class ColumnPierEditViewModel : ObservableObject
    {
        private ColumnPierModel _columnPierModel;

        public ColumnPierModel ColumnPierModel
        {
            get => _columnPierModel;
            private set => SetProperty(ref _columnPierModel, value);
        }

        public ColumnPierEditViewModel(ColumnPierModel columnPierModel)
        {
            ColumnPierModel = columnPierModel;
            ColumnPierModel.PropertyChanged += OnColumnPierModelPropertyChanged;
        }

        private void OnColumnPierModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            ColumnPierTool.ColumnPierUpdate(document, ColumnPierModel);
        }
    }
}