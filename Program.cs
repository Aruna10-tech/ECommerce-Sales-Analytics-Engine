
using ECommerceSalesAnalytics.Models;
using ECommerceSalesAnalytics.Services;

namespace ECommerceSalesAnalytics
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Aruna", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Dharshini", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Harini", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Abdul", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "Vikraman", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            SalesAnalytics analytics = new SalesAnalytics(orders);

            Console.WriteLine("===== E-COMMERCE SALES ANALYTICS =====");

            Console.WriteLine("\n1. DELIVERED ORDERS");

            Console.WriteLine(string.Join("\n",
                analytics.GetDeliveredOrders()
                .Select(o => $"Order: {o.OrderId} | Customer: {o.CustomerName} | Amount: {o.TotalAmount}")));

            Console.WriteLine("\n2. HIGH VALUE ORDERS");

            Console.WriteLine(string.Join("\n",
                analytics.GetHighValueOrders(500)
                .Select(o => $"Order: {o.OrderId} | Customer: {o.CustomerName} | Amount: {o.TotalAmount}")));

            Console.WriteLine("\n3. CATEGORY SALES SUMMARY");

            Console.WriteLine(string.Join("\n",
                analytics.GetCategorySales()
                .Select(c => $"Category: {c.Category} | Orders: {c.TotalOrders} | Revenue: {c.TotalRevenue}")));

            Console.WriteLine("\n4. TOTAL REVENUE");

            Console.WriteLine(analytics.GetTotalRevenue());

            Console.WriteLine("\n5. AVERAGE ORDER VALUE");

            Console.WriteLine(analytics.GetAverageOrderValue());

            Console.WriteLine("\n6. HIGHEST VALUE ORDER");

            var highestOrder = analytics.GetHighestValueOrder();

            Console.WriteLine($"Order ID: {highestOrder?.OrderId} | Customer: {highestOrder?.CustomerName} | Amount: {highestOrder?.TotalAmount}");
        }
    }
}
