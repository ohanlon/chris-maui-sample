using CrmApp.ViewModels;

namespace CrmApp;

public partial class MainPage : ContentPage
{
	private readonly DashboardViewModel _viewModel;

	public MainPage(DashboardViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.LoadDataAsync();
	}
}
