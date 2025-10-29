using CrmApp.Views;

namespace CrmApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		
		// Register routes for navigation
		Routing.RegisterRoute("transaction-details", typeof(TransactionDetailsPage));
		Routing.RegisterRoute("conversion-details", typeof(CustomerDetailsPage));
	}
}
