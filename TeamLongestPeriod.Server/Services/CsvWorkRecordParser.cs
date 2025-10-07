using TeamLongestPeriod.Server.Domain;

namespace TeamLongestPeriod.Server.Services
{
    public interface ICsvWorkRecordParser
    {
        Task<IReadOnlyList<WorkRecord>> ParseAsync(Stream csvStream, CancellationToken ct = default);
    }

    public sealed class CsvWorkRecordParser : ICsvWorkRecordParser
    {
        public async Task<IReadOnlyList<WorkRecord>> ParseAsync(Stream csvStream, CancellationToken ct = default)
        {
            var records = new List<WorkRecord>();

            using var streamReader = new StreamReader(csvStream);
            string? line;
            int lineNumber = 0;

            while ((line = await streamReader.ReadLineAsync(ct)) is not null)
            {
                lineNumber++;

                var parts = line.Split(',', StringSplitOptions.TrimEntries);
                if (lineNumber == 1 && parts.Length != 4)
                    throw new InvalidDataException($"CSV header malformed: '{line}'");
                else if (lineNumber > 1)
                {
                    if (parts.Length > 4)
                        throw new InvalidDataException($"CSV row has too many columns: '{line}'");

                    if (!int.TryParse(parts[0], out var empId))
                        throw new InvalidDataException($"EmpID invalid: '{parts[0]}'");

                    if (!int.TryParse(parts[1], out var projectId))
                        throw new InvalidDataException($"ProjectID invalid: '{parts[1]}'");

                    if (!DateParsing.TryParseFlexible(parts[2], out var from))
                        throw new InvalidDataException($"DateFrom invalid: '{parts[2]}'");

                    DateTime to = DateTime.Today;
                    if ((!string.IsNullOrEmpty(parts[3]) || parts[3].Equals("NULL")) && !DateParsing.TryParseFlexible(parts[3], out to))
                        throw new InvalidDataException($"DateTo invalid: '{parts[3]}'");

                    if (to < from)
                    {
                        (from, to) = (to, from);
                    }

                    records.Add(new WorkRecord
                    {
                        EmpId = empId,
                        ProjectId = projectId,
                        DateFrom = from.Date,
                        DateTo = to.Date
                    });
                }
            }

            return records;
        }
    }
}
