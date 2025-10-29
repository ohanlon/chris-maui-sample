using CrmApp.Models;
using CrmApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CrmApp.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly ICrmDataService _dataService;
    
    public ObservableCollection<ChartDataPoint> RevenueData { get; } = new();
    public ObservableCollection<ChartDataPoint> ExpenditureData { get; } = new();
    public ObservableCollection<ChartDataPoint> ConversionData { get; } = new();

    public ICommand RevenueChartTappedCommand { get; }
    public ICommand ExpenditureChartTappedCommand { get; }
    public ICommand ConversionChartTappedCommand { get; }

    public DashboardViewModel(ICrmDataService dataService)
    {
        _dataService = dataService;
        Title = "CRM Dashboard";

        RevenueChartTappedCommand = new Command(async () => await OnRevenueChartTapped());
        ExpenditureChartTappedCommand = new Command(async () => await OnExpenditureChartTapped());
        ConversionChartTappedCommand = new Command(async () => await OnConversionChartTapped());
    }

    public async Task LoadDataAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            var revenueTask = _dataService.GetRevenueDataAsync();
            var expenditureTask = _dataService.GetExpenditureDataAsync();
            var conversionTask = _dataService.GetCustomerConversionDataAsync();

            await Task.WhenAll(revenueTask, expenditureTask, conversionTask);

            RevenueData.Clear();
            foreach (var item in await revenueTask)
                RevenueData.Add(item);

            ExpenditureData.Clear();
            foreach (var item in await expenditureTask)
                ExpenditureData.Add(item);

            ConversionData.Clear();
            foreach (var item in await conversionTask)
                ConversionData.Add(item);
        }
        catch (Exception ex)
        {
            // Handle error - in a real app, you might show an alert or log
            System.Diagnostics.Debug.WriteLine($"Error loading dashboard data: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task OnRevenueChartTapped()
    {
        // Navigate to revenue details page
        await Shell.Current.GoToAsync("transaction-details?type=Revenue");
    }

    private async Task OnExpenditureChartTapped()
    {
        // Navigate to expenditure details page
        await Shell.Current.GoToAsync("transaction-details?type=Expenditure");
    }

    private async Task OnConversionChartTapped()
    {
        // Navigate to conversion details page
        await Shell.Current.GoToAsync("conversion-details");
    }
}