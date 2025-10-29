using CrmApp.ViewModels;

namespace CrmApp.Views;

public partial class CustomerDetailsPage : ContentPage
{
    public CustomerDetailsPage(CustomerDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CustomerDetailsViewModel viewModel)
        {
            await viewModel.LoadCustomers();
        }
    }
}