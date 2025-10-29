using CrmApp.ViewModels;
using CrmApp.Models;
using CrmApp.Services;

namespace CrmApp.Views;

[QueryProperty(nameof(TransactionType), "type")]
public partial class TransactionDetailsPage : ContentPage
{
    private TransactionDetailsViewModel? _viewModel;
    private readonly ICrmDataService _dataService;

    public string TransactionType { get; set; } = "";

    public TransactionDetailsPage(ICrmDataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        if (_viewModel == null && !string.IsNullOrEmpty(TransactionType))
        {
            var transactionTypeEnum = Enum.Parse<Models.TransactionType>(TransactionType);
            _viewModel = new TransactionDetailsViewModel(_dataService, transactionTypeEnum);
            BindingContext = _viewModel;
            await _viewModel.LoadTransactions();
        }
    }
}