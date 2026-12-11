
namespace ECommerceSalesAnalytics.Models
{
    public class CategorySales
    {
        public string Category { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
