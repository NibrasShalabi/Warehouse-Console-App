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
    public class CategoryMenu
    {
        private readonly CategoryService _categoryService;

        public CategoryMenu(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public void Manage()
        {
            Console.Clear();
            Console.WriteLine("Categories");
            Console.WriteLine("1 - View Categories");
            Console.WriteLine("2 - Add Category");
            Console.WriteLine("3 - Delete Category");
            Console.WriteLine("0 - Back");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ViewCategories();
                    break;
                case "2":
                    AddCategory();
                    break;
                case "3":
                    DeleteCategory();
                    break;
                case "0":
                    return;
                default:
                    Manage();
                    break;
            }
        }

        private void ViewCategories()
        {
            Console.Clear();
            var categories = _categoryService.GetAll();
            foreach (var c in categories)
                Console.WriteLine($"{c.Id} - {c.Name}");
            Console.ReadKey();
            Manage();
        }

        private void AddCategory()
        {
            Console.Clear();
            Console.Write("Category Name: ");
            var name = Console.ReadLine();
            _categoryService.Add(name!);
            Console.WriteLine("Category added.");
            Console.ReadKey();
            Manage();
        }

        private void DeleteCategory()
        {
            Console.Clear();
            ViewCategories();
            Console.Write("Enter Category ID to delete: ");
            var id = int.Parse(Console.ReadLine()!);
            _categoryService.Delete(id);
            Console.WriteLine("Deleted (if existed).");
            Console.ReadKey();
            Manage();
        }
    }
}