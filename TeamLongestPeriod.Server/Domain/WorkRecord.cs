namespace TeamLongestPeriod.Server.Domain
{
    public sealed class WorkRecord
    {
        public int EmpId { get; set; }
        public int ProjectId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; } // resolved 'NULL' -> today during parsing
    }
}
