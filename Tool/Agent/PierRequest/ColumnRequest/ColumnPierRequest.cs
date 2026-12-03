namespace AIBridger.Tool.Agent.BeamRequest.ColumnPierRequest
{
    public class ColumnPierRequest
    {
        // 基础参数
        public string Name
        {
            get; set;
        }
        public double X
        {
            get; set;
        }
        public double Y
        {
            get; set;
        }
        public double Z
        {
            get; set;
        }

        public double? Rotation
        {
            get; set;
        }

        // 盖梁参数
        public double? LengthOfPierCap
        {
            get; set;
        }
        public double? WidthOfPierCap
        {
            get; set;
        }
        public double? HeightOfPierCap
        {
            get; set;
        }
        public double? LengthOfPierCapSlope
        {
            get; set;
        }
        public double? HeightOfPierCapSlope
        {
            get; set;
        }

        // 抗震挡块参数
        public double? LengthOfShearKey
        {
            get; set;
        }
        public double? WidthOfShearKey
        {
            get; set;
        }
        public double? HeightOfShearKey
        {
            get; set;
        }
        public double? GapOfShearKey
        {
            get; set;
        }

        // 支座参数
        public int? RowOfBearing
        {
            get; set;
        }
        public int? ColumnOfBearing
        {
            get; set;
        }
        public double? RowSpaceOfBearing
        {
            get; set;
        }
        public double? ColumnSpaceOfBearing
        {
            get; set;
        }
        public double? LengthOfBearingPedestal
        {
            get; set;
        }
        public double? HeightOfBearingPedestal
        {
            get; set;
        }
        public double? DiameterOfRubberGasket
        {
            get; set;
        }
        public double? HeightOfRubberGasket
        {
            get; set;
        }

        // 墩柱参数
        public int? NumberOfPierColumn
        {
            get; set;
        }
        public double? SpaceOfPierColumn
        {
            get; set;
        }
        public double? HeightOfPierColumn
        {
            get; set;
        }
        public double? DiameterOfPierColumn
        {
            get; set;
        }

        // 系梁参数
        public int? NumberOfTieBeam
        {
            get; set;
        }
        public double? SpaceOfTieBeam
        {
            get; set;
        }
        public double? WidthOfTieBeam
        {
            get; set;
        }
        public double? HeightOfTieBeam
        {
            get; set;
        }

        // 承台参数
        public double? LengthOfFoundation
        {
            get; set;
        }
        public double? WidthOfFoundation
        {
            get; set;
        }
        public double? HeightOfFoundation
        {
            get; set;
        }

        // 桩参数
        public int? RowOfPile
        {
            get; set;
        }
        public int? ColumnOfPile
        {
            get; set;
        }
        public double? RowSpaceOfPile
        {
            get; set;
        }
        public double? ColumnSpaceOfPile
        {
            get; set;
        }
        public double? DiameterOfPile
        {
            get; set;
        }
        public double? HeightOfPile
        {
            get; set;
        }
    }
}