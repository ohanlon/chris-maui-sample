namespace CrmApp.Models;

public enum DepartmentType
{
    Sales,
    Marketing,
    IT,
    HumanResources,
    OfficeOfAI
}

public class Department
{
    public int Id { get; set; }
    public DepartmentType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal YearToDateRevenue { get; set; }
    public decimal YearToDateExpenditure { get; set; }
    public int CustomerConversions { get; set; }
}