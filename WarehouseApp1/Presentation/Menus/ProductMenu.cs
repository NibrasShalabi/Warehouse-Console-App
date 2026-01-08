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
    public class ProductMenu
    {
        private readonly ProductService _productService;
        private readonly CategoryService _categoryService;

        public ProductMenu(ProductService productService, CategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public void Show()
        {
            Console.Clear();
            Console.WriteLine("--- Products ---");
            Console.WriteLine("1. View Products");
            Console.WriteLine("2. Add Product");
            Console.WriteLine("3. Update Product");
            Console.WriteLine("4. Delete Product");
            Console.WriteLine("0. Back");
            Console.Write("\nChoose option: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ViewProductScreen();
                    break;
                case "2":
                    AddProduct();
                    break;
                case "3":
                    UpdateProduct();
                    break;
                case "4":
                    DeleteProduct();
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

        private void ViewProducts()
        {
            var products = _productService.GetAll();
            Console.WriteLine("Products");
            foreach (var p in products)
                Console.WriteLine($"{p.ProductId} - {p.Name} | {p.Price} | Qty: {p.Quantity}");
        }

        private void AddProduct()
        {
            Console.Clear();
            Console.Write("Name: ");
            var name = Console.ReadLine();
            if (!InputValidator.IsValidName(name!))
            {
                Console.WriteLine("Invalid product name");
                Console.ReadKey();
                Show();
                return;
            }
            Console.Write("Price: ");
            var priceinput = Console.ReadLine();
            if (!InputValidator.IsValidPrice(priceinput!))
            {
                Console.WriteLine("Invalid price");
                Console.ReadKey();
                Show();
                return;
            }
            var price = decimal.Parse(priceinput!);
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
            Console.WriteLine("Categories:");
            foreach (var c in _categoryService.GetAll())
                Console.WriteLine($"{c.Id} - {c.Name}");
            Console.Write("Category ID: ");
            var categoryId = int.Parse(Console.ReadLine()!);
            _productService.Add(name!, price, qty, categoryId);
            Console.WriteLine("Product added!");
            Console.ReadKey();
            Show();
        }

        private void UpdateProduct()
        {
            Console.Clear();
            ViewProducts();
            Console.Write("\nEnter Product ID: ");
            var id = int.Parse(Console.ReadLine()!);
            Console.Write("New Name: ");
            var name = Console.ReadLine();
            if (!InputValidator.IsValidName(name!))
            {
                Console.WriteLine("Invalid name");
                Console.ReadKey();
                Show();
                return;
            }
            Console.Write("New Price: ");
            var priceInput = Console.ReadLine();
            if (!InputValidator.IsValidPrice(priceInput!))
            {
                Console.WriteLine("Invalid price");
                Console.ReadKey();
                Show();
                return;
            }
            var price = decimal.Parse(priceInput!);
            Console.Write("New Quantity: ");
            var qtyInput = Console.ReadLine();
            if (!InputValidator.IsValidQuantity(qtyInput!))
            {
                Console.WriteLine("Invalid quantity");
                Console.ReadKey();
                Show();
                return;
            }
            var qty = int.Parse(qtyInput!);
            _productService.Update(id, name!, price, qty);
            Console.WriteLine("Product updated!");
            Console.ReadKey();
            Show();
        }

        private void DeleteProduct()
        {
            Console.Clear();
            ViewProducts();
            Console.Write("\nEnter Product ID to delete: ");
            var id = int.Parse(Console.ReadLine()!);
            _productService.Delete(id);
            Console.WriteLine("Product deleted!");
            Console.ReadKey();
            Show();
        }

        private void ViewProductScreen()
        {
            Console.Clear();
            ViewProducts();
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
            Show();
        }
    }
}