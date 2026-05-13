using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

var config = new CsvConfiguration(CultureInfo.InvariantCulture)
{
    HasHeaderRecord = true,
};

using var reader = new StreamReader("sample.csv");
using var csv = new CsvReader(reader, config);

var records = csv.GetRecords<Record>().ToList();

Console.WriteLine("=== All Records ===");
foreach (var r in records)
{
    Console.WriteLine($"{r.Name}, {r.Age}, {r.City}, {r.Salary:C}");
}

var averageSalary = CsvAnalyzer.CalculateAverageSalary(records);
Console.WriteLine($"\n=== Average Salary ===");
Console.WriteLine($"Average: {averageSalary:C}");

var aboveAverage = CsvAnalyzer.GetAboveAverage(records);
Console.WriteLine($"\n=== Above Average Salary ===");
foreach (var r in aboveAverage)
{
    Console.WriteLine($"{r.Name}, {r.Age}, {r.City}, {r.Salary:C}");
}
