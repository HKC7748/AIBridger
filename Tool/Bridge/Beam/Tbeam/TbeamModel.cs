using AIBridger.Tool.Bridge.Base;
using Autodesk.AutoCAD.DatabaseServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AIBridger.Tool.Bridge.Beam.Tbeam
{
    public sealed partial class TbeamModel: BridgeComponentModel
    {
        [ObservableProperty] private double _beamEndGap = 15;
        [ObservableProperty] private double _spanLength = 3000;
        [ObservableProperty] private double _height = 200;
        [ObservableProperty] private int _numberOfTbeam = 4;
        [ObservableProperty] private double _widthOfFlange = 240;
        [ObservableProperty] private double _heightOfFlange = 15;
        [ObservableProperty] private double _widthOfFlangeHaunch = 40;
        [ObservableProperty] private double _heightOfFlangeHaunch = 12.5;
        [ObservableProperty] private double _widthOfWeb = 20;
        [ObservableProperty] private double _widthOfButtonBulb = 50;
        [ObservableProperty] private double _heightOfButtonBulb = 30;
        [ObservableProperty] private double _heightOfButtonBulbSlope = 10;
        [ObservableProperty] private double _distanceOfStartOfCrossSection = 300;
        [ObservableProperty] private double _distanceOfEndOfCrossSection = 750;
        [ObservableProperty] private double _spaceOfDiaphragm = 600;
        [ObservableProperty] private double _thicknessOfDiaphragm = 15;
        [ObservableProperty] private int _numberOfMiddleDiaphragm = 3;
        [ObservableProperty] private double _distanceOfEndDiaphragm = 50;
        [ObservableProperty] private double _widthOfWetJoint = 60;

        public TbeamModel()
        {
            Type = BridgeComponentType.Tbeam;
            Name = $"T梁_{DateTime.Now:mmss}";
            BlockTableRecordId = ObjectId.Null;
            X = 0;
            Y = 0;
            Z = 0;
            Rotation = 0;
        }
    }
}