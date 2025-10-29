using CrmApp.Models;
using CrmApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CrmApp.ViewModels;

public class TransactionDetailsViewModel : BaseViewModel
{
    private readonly ICrmDataService _dataService;
    private readonly TransactionType _transactionType;
    
    private string _searchText = string.Empty;
    private int _currentPage = 1;
    private int _totalPages = 1;
    private int _totalCount = 0;
    private const int PageSize = 15;

    public ObservableCollection<Transaction> Transactions { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                _ = Task.Run(async () => await SearchTransactions());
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

    public bool CanGoToNextPage => CurrentPage < TotalPages;
    public bool CanGoToPreviousPage => CurrentPage > 1;

    public TransactionDetailsViewModel(ICrmDataService dataService, TransactionType transactionType)
    {
        _dataService = dataService;
        _transactionType = transactionType;
        Title = transactionType == TransactionType.Revenue ? "Revenue Details" : "Expenditure Details";

        SearchCommand = new Command(async () => await SearchTransactions());
        NextPageCommand = new Command(async () => await NextPage(), () => CanGoToNextPage);
        PreviousPageCommand = new Command(async () => await PreviousPage(), () => CanGoToPreviousPage);
        RefreshCommand = new Command(async () => await LoadTransactions());
    }

    public async Task LoadTransactions()
    {
        await LoadTransactions(_currentPage);
    }

    private async Task LoadTransactions(int page)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var result = await _dataService.GetTransactionsByTypeAsync(_transactionType, page, PageSize, _searchText);
            
            CurrentPage = result.PageNumber;
            TotalPages = result.TotalPages;
            TotalCount = result.TotalCount;

            Transactions.Clear();
            foreach (var transaction in result.Data)
                Transactions.Add(transaction);

            OnPropertyChanged(nameof(PageInfo));
            OnPropertyChanged(nameof(CanGoToNextPage));
            OnPropertyChanged(nameof(CanGoToPreviousPage));
            
            ((Command)NextPageCommand).ChangeCanExecute();
            ((Command)PreviousPageCommand).ChangeCanExecute();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading transactions: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SearchTransactions()
    {
        _currentPage = 1;
        await LoadTransactions(1);
    }

    private async Task NextPage()
    {
        if (CanGoToNextPage)
        {
            await LoadTransactions(_currentPage + 1);
        }
    }

    private async Task PreviousPage()
    {
        if (CanGoToPreviousPage)
        {
            await LoadTransactions(_currentPage - 1);
        }
    }
}