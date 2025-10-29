namespace CrmApp.Models;

public class Transaction
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public DepartmentType Department { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
}

public enum TransactionType
{
    Revenue,
    Expenditure
}