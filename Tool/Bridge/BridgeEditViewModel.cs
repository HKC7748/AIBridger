using CommunityToolkit.Mvvm.ComponentModel;

namespace CadBridger.Tool.Bridge
{
    public sealed partial class BridgeEditViewModel : ObservableObject
    {
        private BridgeModel _bridgeModel;

        private BridgeModel BridgeModel
        {
            get => _bridgeModel;
            set => SetProperty(ref _bridgeModel, value);
        }

        public BridgeEditViewModel(BridgeModel bridgeModel)
        {
            BridgeModel = bridgeModel;
        }
    }
}