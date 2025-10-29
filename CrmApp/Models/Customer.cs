namespace CrmApp.Models;

public class Customer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public CustomerStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ConvertedDate { get; set; }
    public string Source { get; set; } = string.Empty;
    public DepartmentType ResponsibleDepartment { get; set; }
    public decimal PotentialValue { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}

public enum CustomerStatus
{
    Lead,
    Prospect,
    Qualified,
    Converted,
    Lost
}