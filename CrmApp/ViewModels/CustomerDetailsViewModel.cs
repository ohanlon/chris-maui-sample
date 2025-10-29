using CrmApp.Models;
using CrmApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CrmApp.ViewModels;

public class CustomerDetailsViewModel : BaseViewModel
{
    private readonly ICrmDataService _dataService;
    
    private string _searchText = string.Empty;
    private CustomerStatus? _statusFilter = null;
    private int _currentPage = 1;
    private int _totalPages = 1;
    private int _totalCount = 0;
    private const int PageSize = 15;

    public ObservableCollection<Customer> Customers { get; } = new();
    public ObservableCollection<CustomerStatus> StatusOptions { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                _ = Task.Run(async () => await SearchCustomers());
            }
        }
    }

    public CustomerStatus? StatusFilter
    {
        get => _statusFilter;
        set
        {
            if (SetProperty(ref _statusFilter, value))
            {
                _ = Task.Run(async () => await SearchCustomers());
            }
        }
    }

    public int CurrentPage
    {
        get => _currentPage;
        set => SetProperty(ref _currentPage, value);
    }

    public int TotalPages
    {
        get => _totalPages;
        set => SetProperty(ref _totalPages, value);
    }

    public int TotalCount
    {
        get => _totalCount;
        set => SetProperty(ref _totalCount, value);
    }

    public string PageInfo => $"Page {CurrentPage} of {TotalPages} ({TotalCount} total records)";

    public ICommand SearchCommand { get; }
    public ICommand NextPageCommand { get; }
    public ICommand PreviousPageCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand ClearFilterCommand { get; }

    public bool CanGoToNextPage => CurrentPage < TotalPages;
    public bool CanGoToPreviousPage => CurrentPage > 1;

    public CustomerDetailsViewModel(ICrmDataService dataService)
    {
        _dataService = dataService;
        Title = "Customer Conversion Details";

        // Initialize status options
        foreach (var status in Enum.GetValues<CustomerStatus>())
        {
            StatusOptions.Add(status);
        }

        SearchCommand = new Command(async () => await SearchCustomers());
        NextPageCommand = new Command(async () => await NextPage(), () => CanGoToNextPage);
        PreviousPageCommand = new Command(async () => await PreviousPage(), () => CanGoToPreviousPage);
        RefreshCommand = new Command(async () => await LoadCustomers());
        ClearFilterCommand = new Command(() => StatusFilter = null);
    }

    public async Task LoadCustomers()
    {
        await LoadCustomers(_currentPage);
    }

    private async Task LoadCustomers(int page)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var result = await _dataService.GetCustomersAsync(page, PageSize, _searchText, _statusFilter);
            
            CurrentPage = result.PageNumber;
            TotalPages = result.TotalPages;
            TotalCount = result.TotalCount;

            Customers.Clear();
            foreach (var customer in result.Data)
                Customers.Add(customer);

            OnPropertyChanged(nameof(PageInfo));
            OnPropertyChanged(nameof(CanGoToNextPage));
            OnPropertyChanged(nameof(CanGoToPreviousPage));
            
            ((Command)NextPageCommand).ChangeCanExecute();
            ((Command)PreviousPageCommand).ChangeCanExecute();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading customers: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SearchCustomers()
    {
        _currentPage = 1;
        await LoadCustomers(1);
    }

    private async Task NextPage()
    {
        if (CanGoToNextPage)
        {
            await LoadCustomers(_currentPage + 1);
        }
    }

    private async Task PreviousPage()
    {
        if (CanGoToPreviousPage)
        {
            await LoadCustomers(_currentPage - 1);
        }
    }
}