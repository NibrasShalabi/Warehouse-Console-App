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
    public class CartMenu
    {
        private readonly ProductService _productService;
        private readonly CartService _cartService;
        private readonly OrderService _orderService;
        private readonly InvoiceService _invoiceService;

        public CartMenu(ProductService productService, CartService cartService, OrderService orderService, InvoiceService invoiceService)
        {
            _productService = productService;
            _cartService = cartService;
            _orderService = orderService;
            _invoiceService = invoiceService;
        }

        public void AddToCart()
        {
            Console.Clear();
            var products = _productService.GetAll();
            foreach (var p in products)
                Console.WriteLine($"{p.ProductId} - {p.Name} | {p.Price} | Qty: {p.Quantity}");
            Console.Write("\nProduct ID: ");
            var id = int.Parse(Console.ReadLine()!);
            Console.Write("Quantity: ");
            var qtyInput = Console.ReadLine();
            if (!InputValidator.IsValidQuantity(qtyInput!))
            {
                Console.WriteLine("Invalid quantity");
                Console.ReadKey();
                return;
            }
            var qty = int.Parse(qtyInput!);
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                Console.WriteLine("Product not found");
                Console.ReadKey();
                return;
            }
            _cartService.Add(product, qty);
            Console.WriteLine("Added to cart");
            Console.ReadKey();
        }

        public void ViewCart()
        {
            Console.Clear();
            Console.WriteLine("Cart");
            foreach (var item in _cartService.Items)
                Console.WriteLine($"{item.ProductName} x {item.Quantity} = {item.Total}");
            Console.WriteLine($"\nTotal: {_cartService.GetTotal()}");
            Console.ReadKey();
        }

        public void RemoveFromCart()
        {
            Console.Clear();
            if (!_cartService.Items.Any())
            {
                Console.WriteLine("Cart is empty!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine("Cart items:");
            foreach (var item in _cartService.Items)
                Console.WriteLine($"{item.ProductId} - {item.ProductName} x {item.Quantity}");
            Console.Write(" Enter Product ID to remove: ");
            var id = int.Parse(Console.ReadLine()!);
            _cartService.Remove(id);
            Console.WriteLine("Item removed from cart.");
            Console.WriteLine("press any key");
            Console.ReadKey();
        }

        public void ConfirmSale()
        {
            Console.Clear();
            if (!_cartService.Items.Any())
            {
                Console.WriteLine("Cart is empty!");
                Console.ReadKey();
                return;
            }
            foreach (var item in _cartService.Items)
                Console.WriteLine($"{item.ProductName} x {item.Quantity} = {item.Total}");
            Console.WriteLine($"Total: {_cartService.GetTotal()}");
            Console.Write("\nCustomer Name: ");
            var customerName = Console.ReadLine();
            if (!InputValidator.IsValidName(customerName!))
            {
                Console.WriteLine("Invalid customer name");
                Console.ReadKey();
                return;
            }
            Console.Write("Confirm sale? (y/n): ");
            var confirm = Console.ReadLine();
            if (confirm?.ToLower() != "y")
            {
                return;
            }
            var order = _orderService.CreateOrder(
                _cartService.Items.ToList(),
                customerName!
            );
            foreach (var item in _cartService.Items)
                _productService.DecreaseStock(item.ProductId, item.Quantity);
            var invoice = _invoiceService.GenerateInvoice(order);
            Console.Clear();
            Console.WriteLine(invoice);
            Console.WriteLine("\nSale completed successfully!");
            Console.ReadKey();
            _cartService.Clear();
        }
    }
}