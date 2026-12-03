namespace AIBridger.Tool.Agent.BeamRequest.TbeamRequest
{
    public class TbeamRequest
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

        // 总体参数
        public double? BeamEndGap
        {
            get; set;
        }
        public double? SpanLength
        {
            get; set;
        }
        public double? Height
        {
            get; set;
        }
        public int? NumberOfTbeam
        {
            get; set;
        }

        // 翼缘参数
        public double? WidthOfFlange
        {
            get; set;
        }
        public double? HeightOfFlange
        {
            get; set;
        }
        public double? WidthOfFlangeHaunch
        {
            get; set;
        }
        public double? HeightOfFlangeHaunch
        {
            get; set;
        }
        public double? WidthOfWeb
        {
            get; set;
        }

        // 马蹄参数
        public double? WidthOfButtonBulb
        {
            get; set;
        }
        public double? HeightOfButtonBulb
        {
            get; set;
        }
        public double? HeightOfButtonBulbSlope
        {
            get; set;
        }
        public double? DistanceOfStartOfCrossSection
        {
            get; set;
        }
        public double? DistanceOfEndOfCrossSection
        {
            get; set;
        }

        // 横隔梁参数
        public double? SpaceOfDiaphragm
        {
            get; set;
        }
        public double? ThicknessOfDiaphragm
        {
            get; set;
        }
        public int? NumberOfMiddleDiaphragm
        {
            get; set;
        }
        public double? DistanceOfEndDiaphragm
        {
            get; set;
        }
        // 湿接缝参数
        public double? WidthOfWetJoint
        {
            get; set;
        }
    }
}