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
    public class EmployeeMenu
    {
        private readonly ProductService _productService;
        private readonly CartService _cartService;
        private readonly OrderService _orderService;
        private readonly InvoiceService _invoiceService;

        public EmployeeMenu(ProductService productService, CartService cartService, OrderService orderService, InvoiceService invoiceService)
        {
            _productService = productService;
            _cartService = cartService;
            _orderService = orderService;
            _invoiceService = invoiceService;
        }

        public void Show()
        {
            Console.Clear();
            Console.WriteLine("Employee Menu");
            Console.WriteLine("1 - View Products");
            Console.WriteLine("2 - Add To Cart");
            Console.WriteLine("3 - View Cart");
            Console.WriteLine("4 - Remove item from cart");
            Console.WriteLine("5 - Confirm Sale");
            Console.WriteLine("0 - Logout");
            Console.Write("\nChoose option: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ViewProductsForEmployee();
                    break;
                case "2":
                    AddToCart();
                    break;
                case "3":
                    ViewCart();
                    break;
                case "4":
                    RemoveFromCart();
                    break;
                case "5":
                    ConfirmSale();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice");
                    Console.ReadKey();
                    Show();
                    break;
            }
        }

        private void ViewProductsForEmployee()
        {
            Console.Clear();
            var products = _productService.GetAll();
            Console.WriteLine("Available Products");
            foreach (var p in products)
                Console.WriteLine($"{p.ProductId} - {p.Name} | {p.Price} | Qty: {p.Quantity}");
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
            Show();
        }

        private void AddToCart()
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
                Show();
                return;
            }
            var qty = int.Parse(qtyInput!);
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                Console.WriteLine("Product not found");
                Console.ReadKey();
                Show();
                return;
            }
            _cartService.Add(product, qty);
            Console.WriteLine("Added to cart");
            Console.ReadKey();
            Show();
        }

        private void ViewCart()
        {
            Console.Clear();
            Console.WriteLine("Cart");
            foreach (var item in _cartService.Items)
                Console.WriteLine($"{item.ProductName} x {item.Quantity} = {item.Total}");
            Console.WriteLine($"\nTotal: {_cartService.GetTotal()}");
            Console.ReadKey();
            Show();
        }

        private void RemoveFromCart()
        {
            Console.Clear();
            if (!_cartService.Items.Any())
            {
                Console.WriteLine("Cart is empty!");
                Console.ReadKey();
                Show();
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
            Show();
        }

        private void ConfirmSale()
        {
            Console.Clear();
            if (!_cartService.Items.Any())
            {
                Console.WriteLine("Cart is empty!");
                Console.ReadKey();
                Show();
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
                Show();
                return;
            }
            Console.Write("Confirm sale? (y/n): ");
            var confirm = Console.ReadLine();
            if (confirm?.ToLower() != "y")
            {
                Show();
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
            Show();
        }
    }
}