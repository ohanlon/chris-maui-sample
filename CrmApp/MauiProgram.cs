using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;

namespace CrmApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureSyncfusionCore()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// Register services
		builder.Services.AddSingleton<CrmApp.Services.ICrmDataService, CrmApp.Services.MockCrmDataService>();
		
		// Register ViewModels
		builder.Services.AddTransient<CrmApp.ViewModels.DashboardViewModel>();
		builder.Services.AddTransient<CrmApp.ViewModels.CustomerDetailsViewModel>();
		
		// Register Views
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<CrmApp.Views.TransactionDetailsPage>();
		builder.Services.AddTransient<CrmApp.Views.CustomerDetailsPage>();

		return builder.Build();
	}
}
