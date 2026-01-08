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
    public class AdminMenu
    {
        private readonly UserService _userService;
        private readonly ProductMenu _productMenu;
        private readonly CategoryMenu _categoryMenu;
        private readonly ReportMenu _reportMenu;

        public AdminMenu(UserService userService, ProductMenu productMenu, CategoryMenu categoryMenu, ReportMenu reportMenu)
        {
            _userService = userService;
            _productMenu = productMenu;
            _categoryMenu = categoryMenu;
            _reportMenu = reportMenu;
        }

        public void Show()
        {
            Console.WriteLine(" Admin Menu ");
            Console.WriteLine("1. View Users");
            Console.WriteLine("2. Add User");
            Console.WriteLine("3. Update User");
            Console.WriteLine("4. Delete User");
            Console.WriteLine("5. Manage Products");
            Console.WriteLine("6. Manage Categories");
            Console.WriteLine("7 - Reports");
            Console.WriteLine("0. Logout");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ViewUsersScreen();
                    break;
                case "2":
                    AddUser();
                    break;
                case "3":
                    UpdateUser();
                    break;
                case "4":
                    DeleteUser();
                    break;
                case "5":
                    _productMenu.Show();
                    break;
                case "6":
                    _categoryMenu.Manage();
                    break;
                case "7":
                    _reportMenu.Show();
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

        private void ViewUser()
        {
            Console.Clear();
            var users = _userService.GetAll();
            Console.WriteLine(" Users ");
            foreach (var u in users)
                Console.WriteLine($"{u.Id} - {u.Username} ({u.Role})");
        }

        private void AddUser()
        {
            Console.Clear();
            Console.WriteLine("Username :");
            var username = Console.ReadLine();
            if (!InputValidator.IsValidName(username!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
                Show();
                return;
            }
            Console.WriteLine("Password :");
            var password = Console.ReadLine();
            Console.WriteLine("Role (1=Admin, 2=Employee): ");
            var roleInput = Console.ReadLine();
            var role = roleInput == "1" ? UserRole.Admin : UserRole.Employer;
            _userService.Add(username!, password!, role);
            Console.WriteLine("User added successfully!");
            Console.WriteLine("press any key");
            Console.ReadKey();
            Show();
        }

        private void UpdateUser()
        {
            Console.Clear();
            ViewUser();
            Console.Write(" Enter User ID to update: ");
            var id = int.Parse(Console.ReadLine()!);
            Console.Write("New Username: ");
            var username = Console.ReadLine();
            Console.Write("New Password: ");
            var password = Console.ReadLine();
            Console.Write("Role (1=Admin, 2=Employee): ");
            var roleInput = Console.ReadLine();
            var role = roleInput == "1" ? UserRole.Admin : UserRole.Employer;
            _userService.Update(id, username!, password!, role);
            Console.WriteLine("User updated successfully!");
            Console.ReadKey();
            Show();
        }

        private void DeleteUser()
        {
            Console.Clear();
            ViewUser();
            Console.Write("\nEnter User ID to delete: ");
            var id = int.Parse(Console.ReadLine()!);
            _userService.Delete(id);
            Console.WriteLine("User deleted successfully!");
            Console.ReadKey();
            Show();
        }

        private void ViewUsersScreen()
        {
            Console.Clear();
            ViewUser();
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
            Show();
        }
    }
}