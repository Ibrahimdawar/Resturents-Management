using Microsoft.Maui.Graphics;

namespace Resturents_Management.Models
{
	public class Order
	{
		public int Id { get; set; }
		public string ItemName { get; set; } = "";
		public string Time { get; set; } = "";
		public decimal Price { get; set; }
		public string Status { get; set; } = "";

		public Color StatusColor => Status switch
		{
			"Completed" => Color.FromArgb("#22C55E"),
			"Preparing" => Color.FromArgb("#F97316"),
			"Pending" => Color.FromArgb("#EF4444"),
			_ => Colors.Gray
		};

		public Color StatusBg => Status switch
		{
			"Completed" => Color.FromArgb("#DCFCE7"),
			"Preparing" => Color.FromArgb("#FFEDD5"),
			"Pending" => Color.FromArgb("#FEE2E2"),
			_ => Colors.LightGray
		};
	}

	public class FoodItem
	{
		public string Name { get; set; } = "";
		public decimal Price { get; set; }
		public double Rating { get; set; }
	}
}