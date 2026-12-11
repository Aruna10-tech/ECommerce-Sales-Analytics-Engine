
using ECommerceSalesAnalytics.Models;

namespace ECommerceSalesAnalytics.Services
{
    public class SalesAnalytics
    {
        private readonly List<Order> _orders;

        public SalesAnalytics(List<Order> orders)
        {
            _orders = orders;
        }

        public IEnumerable<Order> GetDeliveredOrders()
        {
            return _orders.Where(o => o.IsDelivered);
        }

        public IEnumerable<Order> GetHighValueOrders(decimal minimumAmount)
        {
            return _orders.Where(o => o.TotalAmount >= minimumAmount);
        }

        public IEnumerable<CategorySales> GetCategorySales()
        {
            return _orders
                .GroupBy(o => o.Category)
                .Select(g => new CategorySales
                {
                    Category = g.Key,
                    TotalOrders = g.Count(),
                    TotalRevenue = g.Sum(o => o.TotalAmount)
                })
                .OrderByDescending(c => c.TotalRevenue);
        }

        public decimal GetTotalRevenue()
        {
            return _orders.Sum(o => o.TotalAmount);
        }

        public decimal GetAverageOrderValue()
        {
            return _orders.Average(o => o.TotalAmount);
        }

        public Order? GetHighestValueOrder()
        {
            return _orders.MaxBy(o => o.TotalAmount);
        }
    }
}
