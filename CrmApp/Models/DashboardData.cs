namespace CrmApp.Models;

public class DashboardData
{
    public List<Department> Departments { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();
}

public class ChartDataPoint
{
    public string Department { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DepartmentType DepartmentType { get; set; }
}

public class PagedResult<T>
{
    public List<T> Data { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}