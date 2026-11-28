using CadBridger.Tool.Bridge.Pier.ColumnPier;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace CadBridger.Tool.Bridge
{
    public sealed partial class BridgeModel : ObservableObject
    {
        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private ObservableCollection<ColumnPierModel> _piers;

        public BridgeModel()
        {
            Name = "BridgeModel";
            Piers = new ObservableCollection<ColumnPierModel>();
        }
    }
}