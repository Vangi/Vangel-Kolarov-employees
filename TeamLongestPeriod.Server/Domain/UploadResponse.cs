namespace TeamLongestPeriod.Server.Domain
{
    public sealed class PairProjectDetail
    {
        public int EmpId1 { get; set; }
        public int EmpId2 { get; set; }
        public int ProjectId { get; set; }
        public int DaysWorked { get; set; }
    }

    public sealed class PairSummary
    {
        public int EmpId1 { get; set; }
        public int EmpId2 { get; set; }
        public int TotalDaysWorkedTogether { get; set; }
        public List<PairProjectDetail> Projects { get; set; } = [];
    }

    public sealed class UploadResponse
    {
        public PairSummary? TopPair { get; set; }
        public List<PairProjectDetail> AllCommonProjectsOfTopPair { get; set; } = [];
    }
}
