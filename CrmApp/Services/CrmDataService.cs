using CrmApp.Models;
using Dapper;
using System.Data;

namespace CrmApp.Services;

public interface ICrmDataService
{
    Task<List<Department>> GetDepartmentsAsync();
    Task<List<ChartDataPoint>> GetRevenueDataAsync();
    Task<List<ChartDataPoint>> GetExpenditureDataAsync();
    Task<List<ChartDataPoint>> GetCustomerConversionDataAsync();
    Task<PagedResult<Transaction>> GetTransactionsByTypeAsync(TransactionType type, int pageNumber = 1, int pageSize = 10, string searchTerm = "");
    Task<PagedResult<Customer>> GetCustomersAsync(int pageNumber = 1, int pageSize = 10, string searchTerm = "", CustomerStatus? statusFilter = null);
}

public class MockCrmDataService : ICrmDataService
{
    private static readonly List<Department> _departments;
    private static readonly List<Transaction> _transactions;
    private static readonly List<Customer> _customers;
    private static readonly Random _random = new();

    static MockCrmDataService()
    {
        _departments = GenerateDepartments();
        _transactions = GenerateTransactions();
        _customers = GenerateCustomers();
    }

    private static List<Department> GenerateDepartments()
    {
        return new List<Department>
        {
            new() { Id = 1, Type = DepartmentType.Sales, Name = "Sales", YearToDateRevenue = 2_500_000m, YearToDateExpenditure = 450_000m, CustomerConversions = 156 },
            new() { Id = 2, Type = DepartmentType.Marketing, Name = "Marketing", YearToDateRevenue = 1_200_000m, YearToDateExpenditure = 380_000m, CustomerConversions = 89 },
            new() { Id = 3, Type = DepartmentType.IT, Name = "IT", YearToDateRevenue = 800_000m, YearToDateExpenditure = 650_000m, CustomerConversions = 23 },
            new() { Id = 4, Type = DepartmentType.HumanResources, Name = "Human Resources", YearToDateRevenue = 150_000m, YearToDateExpenditure = 890_000m, CustomerConversions = 5 },
            new() { Id = 5, Type = DepartmentType.OfficeOfAI, Name = "Office of AI", YearToDateRevenue = 3_200_000m, YearToDateExpenditure = 1_200_000m, CustomerConversions = 247 }
        };
    }

    private static List<Transaction> GenerateTransactions()
    {
        var transactions = new List<Transaction>();
        var departments = Enum.GetValues<DepartmentType>();
        var categories = new[] { "Consulting", "Software", "Hardware", "Training", "Support", "Licensing" };
        var descriptions = new[] 
        { 
            "Client project payment", "Software license renewal", "Hardware procurement", 
            "Training services", "Support contract", "Consulting engagement",
            "Office supplies", "Equipment maintenance", "Staff training", "Marketing campaign"
        };

        for (int i = 1; i <= 500; i++)
        {
            var department = departments[_random.Next(departments.Length)];
            var isRevenue = _random.NextDouble() > 0.4; // 60% revenue, 40% expenditure
            var amount = _random.Next(1000, 100000);

            transactions.Add(new Transaction
            {
                Id = i,
                Date = DateTime.Now.AddDays(-_random.Next(1, 365)),
                Department = department,
                Amount = amount,
                Description = descriptions[_random.Next(descriptions.Length)],
                Type = isRevenue ? TransactionType.Revenue : TransactionType.Expenditure,
                Category = categories[_random.Next(categories.Length)],
                Reference = $"TXN-{i:D6}"
            });
        }

        return transactions.OrderByDescending(t => t.Date).ToList();
    }

    private static List<Customer> GenerateCustomers()
    {
        var customers = new List<Customer>();
        var firstNames = new[] { "John", "Jane", "Michael", "Sarah", "David", "Emily", "Robert", "Lisa", "James", "Maria" };
        var lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez" };
        var companies = new[] { "TechCorp", "InnovaSoft", "DataDyne", "CloudTech", "NexGen", "FutureSys", "SmartSolutions", "DigitalEdge" };
        var sources = new[] { "Website", "Referral", "Cold Call", "Social Media", "Conference", "Email Campaign" };
        var departments = Enum.GetValues<DepartmentType>();
        var statuses = Enum.GetValues<CustomerStatus>();

        for (int i = 1; i <= 300; i++)
        {
            var createdDate = DateTime.Now.AddDays(-_random.Next(1, 730));
            var status = statuses[_random.Next(statuses.Length)];
            DateTime? convertedDate = null;
            
            if (status == CustomerStatus.Converted)
            {
                convertedDate = createdDate.AddDays(_random.Next(1, 180));
            }

            customers.Add(new Customer
            {
                Id = i,
                FirstName = firstNames[_random.Next(firstNames.Length)],
                LastName = lastNames[_random.Next(lastNames.Length)],
                Email = $"customer{i}@{companies[_random.Next(companies.Length)].ToLower()}.com",
                Company = companies[_random.Next(companies.Length)],
                Status = status,
                CreatedDate = createdDate,
                ConvertedDate = convertedDate,
                Source = sources[_random.Next(sources.Length)],
                ResponsibleDepartment = departments[_random.Next(departments.Length)],
                PotentialValue = _random.Next(5000, 500000)
            });
        }

        return customers.OrderByDescending(c => c.CreatedDate).ToList();
    }

    public Task<List<Department>> GetDepartmentsAsync()
    {
        return Task.FromResult(_departments);
    }

    public Task<List<ChartDataPoint>> GetRevenueDataAsync()
    {
        var data = _departments.Select(d => new ChartDataPoint
        {
            Department = d.Name,
            Value = d.YearToDateRevenue,
            DepartmentType = d.Type
        }).ToList();
        
        return Task.FromResult(data);
    }

    public Task<List<ChartDataPoint>> GetExpenditureDataAsync()
    {
        var data = _departments.Select(d => new ChartDataPoint
        {
            Department = d.Name,
            Value = d.YearToDateExpenditure,
            DepartmentType = d.Type
        }).ToList();
        
        return Task.FromResult(data);
    }

    public Task<List<ChartDataPoint>> GetCustomerConversionDataAsync()
    {
        var data = _departments.Select(d => new ChartDataPoint
        {
            Department = d.Name,
            Value = d.CustomerConversions,
            DepartmentType = d.Type
        }).ToList();
        
        return Task.FromResult(data);
    }

    public Task<PagedResult<Transaction>> GetTransactionsByTypeAsync(TransactionType type, int pageNumber = 1, int pageSize = 10, string searchTerm = "")
    {
        var query = _transactions.Where(t => t.Type == type);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(t => t.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                   t.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                   t.Reference.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = query.Count();
        var data = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

        var result = new PagedResult<Transaction>
        {
            Data = data,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return Task.FromResult(result);
    }

    public Task<PagedResult<Customer>> GetCustomersAsync(int pageNumber = 1, int pageSize = 10, string searchTerm = "", CustomerStatus? statusFilter = null)
    {
        var query = _customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(c => c.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                   c.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                   c.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                   c.Company.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        if (statusFilter.HasValue)
        {
            query = query.Where(c => c.Status == statusFilter.Value);
        }

        var totalCount = query.Count();
        var data = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

        var result = new PagedResult<Customer>
        {
            Data = data,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return Task.FromResult(result);
    }
}