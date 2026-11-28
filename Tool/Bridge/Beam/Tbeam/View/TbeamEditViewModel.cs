using Autodesk.AutoCAD.ApplicationServices;
using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;
using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace CadBridger.Tool.Bridge.Beam.Tbeam.View
{
    public sealed partial class TbeamEditViewModel : ObservableObject
    {
        private TbeamModel _tbeamModel;

        public TbeamModel TbeamModel
        {
            get => _tbeamModel;
            private set => SetProperty(ref _tbeamModel, value);
        }

        public TbeamEditViewModel(TbeamModel tbeamModel)
        {
            TbeamModel = tbeamModel;
            TbeamModel.PropertyChanged += OnTbeamModelPropertyChanged;
        }

        private void OnTbeamModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            document.TbeamUpdate(TbeamModel);
        }
    }
}