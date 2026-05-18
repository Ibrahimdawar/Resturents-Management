using Microsoft.Maui.Controls;

namespace Resturents_Management.Views
{
	public partial class DashboardPage : ContentPage
	{
		public DashboardPage()
		{
			InitializeComponent();
		}

		private void OnMenuClicked(object sender, EventArgs e)
		{
			Shell.Current.FlyoutIsPresented = !Shell.Current.FlyoutIsPresented;
		}
	}
}