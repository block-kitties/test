namespace CsvDemo.Tests;

public class UnitTest1
{
    [Fact]
    public void CalculateAverageSalary_ReturnsCorrectAverage()
    {
        var records = new List<Record>
        {
            new Record { Name = "A", Salary = 100 },
            new Record { Name = "B", Salary = 200 },
            new Record { Name = "C", Salary = 300 },
        };

        var result = CsvAnalyzer.CalculateAverageSalary(records);

        Assert.Equal(200, result);
    }

    [Fact]
    public void GetAboveAverage_ReturnsOnlyHigherThanAverage()
    {
        var records = new List<Record>
        {
            new Record { Name = "A", Salary = 100 },
            new Record { Name = "B", Salary = 200 },
            new Record { Name = "C", Salary = 300 },
        };

        var result = CsvAnalyzer.GetAboveAverage(records);

        Assert.Single(result);
        Assert.Equal("C", result[0].Name);
    }

    [Fact]
    public void GetAboveAverage_WhenAllEqual_ReturnsEmpty()
    {
        var records = new List<Record>
        {
            new Record { Name = "A", Salary = 500 },
            new Record { Name = "B", Salary = 500 },
        };

        var result = CsvAnalyzer.GetAboveAverage(records);

        Assert.Empty(result);
    }
}
