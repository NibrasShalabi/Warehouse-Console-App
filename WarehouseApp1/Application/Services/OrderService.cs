using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp1.Domain.Models;
using WarehouseApp1.Infrastructure.Repositories;

namespace WarehouseApp1.Application.Services
{
    public class OrderService
    {
        private readonly IRepository<Order> _orderRepo;
         
        public OrderService (IRepository<Order> orderRepo)
        {
            _orderRepo = orderRepo;
        }
        //make order
         //  بعدين منعملا order  لترجع order
        public Order CreateOrder(List<CartItem> cartItems  , string customerName)
        {
            var orders = _orderRepo.GetAll();

            var newOrder = new Order
            {
                Id = orders.Count == 0 ? 1 : orders.Max(o => o.Id) + 1,
                Date = DateTime.Now,
                CustomerName = customerName,
                Items = cartItems.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    ProductName = c.ProductName,
                    Price = c.Price,
                    Quantity = c.Quantity
                }).ToList(),
                TotalAmount = cartItems.Sum(c => c.Total)

            };
            orders.Add(newOrder);
            _orderRepo.SaveAll(orders);
            return newOrder;
        }
        public List<Order> GetAll()
        {
            return _orderRepo.GetAll();
        }

    }
}
