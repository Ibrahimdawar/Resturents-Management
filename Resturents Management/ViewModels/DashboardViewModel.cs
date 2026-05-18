using System.Collections.ObjectModel;
using Resturents_Management.Models;

namespace Resturents_Management.ViewModels
{
	public class DashboardViewModel : BindableObject
	{
		public ObservableCollection<Order> RecentOrders { get; } = new();
		public ObservableCollection<FoodItem> PopularItems { get; } = new();

		public DashboardViewModel()
		{
			LoadOrders();
			LoadPopularItems();
		}

		void LoadOrders()
		{
			RecentOrders.Add(new Order { Id = 1025, ItemName = "Margherita Pizza", Time = "12:30 PM", Price = 12.99m, Status = "Completed" });
			RecentOrders.Add(new Order { Id = 1024, ItemName = "Chicken Burger", Time = "12:20 PM", Price = 8.99m, Status = "Preparing" });
			RecentOrders.Add(new Order { Id = 1023, ItemName = "Pasta Alfredo", Time = "12:15 PM", Price = 11.49m, Status = "Completed" });
			RecentOrders.Add(new Order { Id = 1022, ItemName = "Mojito", Time = "12:10 PM", Price = 5.49m, Status = "Pending" });
			RecentOrders.Add(new Order { Id = 1021, ItemName = "Chocolate Cake", Time = "12:05 PM", Price = 6.99m, Status = "Preparing" });
		}

		void LoadPopularItems()
		{
			PopularItems.Add(new FoodItem { Name = "Margherita Pizza", Price = 12.99m, Rating = 4.6 });
			PopularItems.Add(new FoodItem { Name = "Chicken Burger", Price = 8.99m, Rating = 4.5 });
			PopularItems.Add(new FoodItem { Name = "Pasta Alfredo", Price = 11.49m, Rating = 4.7 });
			PopularItems.Add(new FoodItem { Name = "Mojito", Price = 5.49m, Rating = 4.3 });
			PopularItems.Add(new FoodItem { Name = "Chocolate Cake", Price = 6.99m, Rating = 4.8 });
		}
	}
}