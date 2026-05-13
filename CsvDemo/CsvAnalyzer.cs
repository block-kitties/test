public class CsvAnalyzer
{
    public static decimal CalculateAverageSalary(List<Record> records)
    {
        return records.Average(r => r.Salary);
    }

    public static List<Record> GetAboveAverage(List<Record> records)
    {
        var avg = CalculateAverageSalary(records);
        return records.Where(r => r.Salary > avg).ToList();
    }
}
