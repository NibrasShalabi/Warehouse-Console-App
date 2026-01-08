using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp1.Domain.Models;
using WarehouseApp1.Infrastructure.Repositories;

namespace WarehouseApp1.Application.Services
{
    public class ReportService
    {
        private readonly IRepository<Order> _ordersRepo;

        public ReportService (IRepository<Order> ordersRepo)
        {
            _ordersRepo = ordersRepo;
        }


        public List<Order> GetMonthlySales(int year , int month)
        {
            var orders = _ordersRepo.GetAll();

            return orders
                .Where(o => o.Date.Year == year && o.Date.Month == month)
                .ToList();
        }

        public decimal GetMonthlyTotal(int year, int month) { 
            return GetMonthlySales(year   , month)
                .Sum(o => o.TotalAmount);
        }
        public List<Order> GetOrdersByCustomerName(string name)
        {
            return _ordersRepo.GetAll()
                .Where(o => o.CustomerName
                    .Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }



    }
}
