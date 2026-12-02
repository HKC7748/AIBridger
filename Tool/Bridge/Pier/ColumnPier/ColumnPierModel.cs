using AIBridger.Tool.Bridge.Base;
using Autodesk.AutoCAD.DatabaseServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AIBridger.Tool.Bridge.Pier.ColumnPier
{
    public sealed partial class ColumnPierModel: BridgeComponentModel
    {
        // 盖梁参数
        [ObservableProperty]
        private double _lengthOfPierCap;

        [ObservableProperty]
        private double _widthOfPierCap;

        [ObservableProperty]
        private double _heightOfPierCap;

        [ObservableProperty]
        private double _lengthOfPierCapSlope;

        [ObservableProperty]
        private double _heightOfPierCapSlope;

        // 抗震挡块参数
        [ObservableProperty]
        private double _lengthOfShearKey;

        [ObservableProperty]
        private double _widthOfShearKey;

        [ObservableProperty]
        private double _heightOfShearKey;

        [ObservableProperty]
        private double _gapOfShearKey;

        // 支座参数
        [ObservableProperty]
        private int _rowOfBearing;

        [ObservableProperty]
        private int _columnOfBearing;

        [ObservableProperty]
        private double _rowSpaceOfBearing;

        [ObservableProperty]
        private double _columnSpaceOfBearing;

        [ObservableProperty]
        private double _lengthOfBearingPedestal;

        [ObservableProperty]
        private double _heightOfBearingPedestal;

        [ObservableProperty]
        private double _diameterOfRubberGasket;

        [ObservableProperty]
        private double _heightOfRubberGasket;

        // 墩柱参数
        [ObservableProperty]
        private int _numberOfPierColumn;

        [ObservableProperty]
        private double _spaceOfPierColumn;

        [ObservableProperty]
        private double _heightOfPierColumn;

        [ObservableProperty]
        private double _diameterOfPierColumn;

        // 系梁参数
        [ObservableProperty]
        private int _numberOfTieBeam;

        [ObservableProperty]
        private double _spaceOfTieBeam;

        [ObservableProperty]
        private double _widthOfTieBeam;

        [ObservableProperty]
        private double _heightOfTieBeam;

        // 承台参数
        [ObservableProperty]
        private double _lengthOfFoundation;

        [ObservableProperty]
        private double _widthOfFoundation;

        [ObservableProperty]
        private double _heightOfFoundation;

        // 桩参数
        [ObservableProperty]
        private int _rowOfPile;

        [ObservableProperty]
        private int _columnOfPile;

        [ObservableProperty]
        private double _rowSpaceOfPile;

        [ObservableProperty]
        private double _columnSpaceOfPile;

        [ObservableProperty]
        private double _diameterOfPile;

        [ObservableProperty]
        private double _heightOfPile;

        public ColumnPierModel()
        {
            Type = BridgeComponentType.ColumnPier;
            Name = $"柱式墩_{DateTime.Now:mmss}";
            BlockTableRecordId = ObjectId.Null;
            X = 0;
            Y = 0;
            Z = 0;
            Rotation = 0;

            LengthOfPierCap = 1000;
            WidthOfPierCap = 180;
            HeightOfPierCap = 150;
            LengthOfPierCapSlope = 150;
            HeightOfPierCapSlope = 100;

            LengthOfShearKey = 50;
            WidthOfShearKey = 180;
            HeightOfShearKey = 50;
            GapOfShearKey = 65;

            RowOfBearing = 2;
            RowSpaceOfBearing = 100;
            ColumnOfBearing = 4;
            ColumnSpaceOfBearing = 240;
            LengthOfBearingPedestal = 50;
            HeightOfBearingPedestal = 10;
            DiameterOfRubberGasket = 40;
            HeightOfRubberGasket = 10;

            NumberOfPierColumn = 2;
            SpaceOfPierColumn = 430;
            HeightOfPierColumn = 1000;
            DiameterOfPierColumn = 120;

            NumberOfTieBeam = 2;
            SpaceOfTieBeam = 300;
            WidthOfTieBeam = 60;
            HeightOfTieBeam = 120;

            LengthOfFoundation = 800;
            WidthOfFoundation = 400;
            HeightOfFoundation = 120;

            RowOfPile = 2;
            ColumnOfPile = 4;
            RowSpaceOfPile = 200;
            ColumnSpaceOfPile = 200;
            DiameterOfPile = 100;
            HeightOfPile = 1500;
        }
    }
}