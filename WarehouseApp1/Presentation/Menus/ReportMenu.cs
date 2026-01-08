using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp1.Application.Services;
using WarehouseApp1.Domain.Models;
using WarehouseApp1.Domain.Enums;
using WarehouseApp1.Application.Helpers;

namespace WarehouseApp1.Presentation.Menus
{
    public class ReportMenu
    {
        private readonly OrderService _orderService;
        private readonly ReportService _reportService;

        public ReportMenu(OrderService orderService, ReportService reportService)
        {
            _orderService = orderService;
            _reportService = reportService;
        }

        public void Show()
        {
            Console.Clear();
            Console.WriteLine("Reports");
            Console.WriteLine("1 - Monthly Sales Report");
            Console.WriteLine("2 - View All Orders");
            Console.WriteLine("3 - Search Orders By Customer Name");
            Console.WriteLine("0 - Back");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    MonthlySalesReport();
                    break;
                case "2":
                    ViewAllOrders();
                    break;
                case "3":
                    SearchOrdersByCustomerName();
                    break;
                case "0":
                    return;
                default:
                    Show();
                    break;
            }
        }

        private void MonthlySalesReport()
        {
            Console.Clear();
            Console.Write("Enter year (e.g. 2025): ");
            var year = int.Parse(Console.ReadLine()!);
            Console.Write("Enter month (1-12): ");
            var month = int.Parse(Console.ReadLine()!);
            var orders = _reportService.GetMonthlySales(year, month);
            var total = _reportService.GetMonthlyTotal(year, month);
            Console.WriteLine($"\nSales for {month}/{year}");
            Console.WriteLine("--------------------------------");
            foreach (var o in orders)
                Console.WriteLine($"Order #{o.Id} | {o.Date} | Total: {o.TotalAmount}");
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"TOTAL REVENUE: {total}");
            Console.ReadKey();
            Show();
        }

        private void ViewAllOrders()
        {
            Console.Clear();
            var orders = _orderService.GetAll();
            Console.WriteLine("All Orders");
            Console.WriteLine("--------------------------------");
            foreach (var o in orders)
                Console.WriteLine($"Order #{o.Id} | {o.Date} | Total: {o.TotalAmount}");
            Console.ReadKey();
            Show();
        }

        private void SearchOrdersByCustomerName()
        {
            Console.Clear();
            Console.Write("Enter customer name: ");
            var name = Console.ReadLine();
            var orders = _reportService.GetOrdersByCustomerName(name!);
            if (!orders.Any())
            {
                Console.WriteLine("No orders found.");
            }
            else
            {
                foreach (var o in orders)
                    Console.WriteLine(
                        $"Order #{o.Id} | {o.Date} | {o.CustomerName} | Total: {o.TotalAmount} "
                    );
            }
            Console.ReadKey();
            Show();
        }
    }
}