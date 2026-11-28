using CadBridger.Tool.Bridge.Beam.Tbeam;
using CadBridger.Tool.Bridge.Pier.ColumnPier;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace CadBridger.Tool.BridgeManager
{
    public sealed partial class BridgeManagerModel : ObservableObject
    {
        private static ObservableCollection<ColumnPierModel> _columnPiers;

        public static ObservableCollection<ColumnPierModel> ColumnPiers
        {
            get => _columnPiers;
            set
            {
                _columnPiers = value;
                StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(nameof(ColumnPiers)));
            }
        }

        private static ObservableCollection<TbeamModel> _tbeams;

        public static ObservableCollection<TbeamModel> Tbeams
        {
            get => _tbeams;
            set
            {
                _tbeams = value;
                StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(nameof(Tbeams)));
            }
        }

        private static ObservableCollection<Bridge.BridgeModel> _bridges;

        public static ObservableCollection<Bridge.BridgeModel> Bridges
        {
            get => _bridges;
            set
            {
                _bridges = value;
                StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(nameof(Bridges)));
            }
        }

        public BridgeManagerModel()
        {
            ColumnPiers = new ObservableCollection<ColumnPierModel>();
            Tbeams = new ObservableCollection<TbeamModel>();
            Bridges = new ObservableCollection<Bridge.BridgeModel>();
        }

        public static event EventHandler<PropertyChangedEventArgs> StaticPropertyChanged;
    }
}