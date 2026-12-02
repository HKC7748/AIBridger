using Autodesk.AutoCAD.DatabaseServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AIBridger.Tool.Bridge.Base
{
    public enum BridgeComponentType
    {
        ColumnPier = 0,
        Tbeam = 1
    }

    public abstract partial class BridgeComponentModel: ObservableObject
    {
        [ObservableProperty]
        private BridgeComponentType _type;

        [ObservableProperty]
        private string _name = "";

        [ObservableProperty]
        private ObjectId _blockTableRecordId;

        [ObservableProperty]
        private string _blockTableRecordName = "";

        [ObservableProperty]
        private ObjectIdCollection _blockReferenceIdCollection;
    }
}