using TeamLongestPeriod.Server.Domain;

namespace TeamLongestPeriod.Server.Services
{
    public interface IEmployeePairService
    {
        PairSummary? FindTopPair(IReadOnlyList<WorkRecord> records);
        List<PairProjectDetail> GetCommonProjectsForPair(IReadOnlyList<WorkRecord> records, int emp1, int emp2);
    }

    public sealed class EmployeePairService : IEmployeePairService
    {
        private static int OverlapDays((DateTime from, DateTime to) dates1, (DateTime from, DateTime to) dates2)
        {
            var start = dates1.from > dates2.from ? dates1.from : dates2.from;
            var end = dates1.to < dates2.to ? dates1.to : dates2.to;
            var diff = (end - start).TotalDays;
            return diff > 0 ? (int)Math.Floor(diff) : 0;
        }

        public PairSummary? FindTopPair(IReadOnlyList<WorkRecord> records)
        {
            var byProject = records.GroupBy(r => r.ProjectId);
            var totals = new Dictionary<(int Emp1, int Emp2), int>();

            foreach (var project in byProject)
            {
                var members = project.ToList();
                for (int i = 0; i < members.Count; i++)
                {
                    for (int j = i + 1; j < members.Count; j++)
                    {
                        var currentMember = members[i];
                        var nextMember = members[j];

                        var days = OverlapDays((currentMember.DateFrom, currentMember.DateTo), (nextMember.DateFrom, nextMember.DateTo));
                        if (days <= 0) continue;

                        var key = currentMember.EmpId < nextMember.EmpId ? (currentMember.EmpId, nextMember.EmpId) : (nextMember.EmpId, currentMember.EmpId);
                        totals.TryGetValue(key, out var current);
                        totals[key] = current + days;
                    }
                }
            }

            if (totals.Count == 0) return null;

            var top = totals.MaxBy(kv => kv.Value);
            var (emp1, emp2) = top.Key;

            return new PairSummary
            {
                EmpId1 = emp1,
                EmpId2 = emp2,
                TotalDaysWorkedTogether = top.Value
            };
        }

        public List<PairProjectDetail> GetCommonProjectsForPair(IReadOnlyList<WorkRecord> records, int emp1, int emp2)
        {
            var result = new List<PairProjectDetail>();

            var byProject = records.GroupBy(r => r.ProjectId);

            foreach (var project in byProject)
            {
                var emp1Records = project.Where(r => r.EmpId == emp1).ToList();
                var emp2Records = project.Where(r => r.EmpId == emp2).ToList();
                if (emp1Records.Count == 0 || emp2Records.Count == 0) continue;

                int sum = 0;
                foreach (var a in emp1Records)
                    foreach (var b in emp2Records)
                        sum += OverlapDays((a.DateFrom, a.DateTo), (b.DateFrom, b.DateTo));

                if (sum > 0)
                {
                    result.Add(new PairProjectDetail
                    {
                        EmpId1 = emp1,
                        EmpId2 = emp2,
                        ProjectId = project.Key,
                        DaysWorked = sum
                    });
                }
            }

            return result.OrderByDescending(x => x.DaysWorked).ToList();
        }
    }
}
