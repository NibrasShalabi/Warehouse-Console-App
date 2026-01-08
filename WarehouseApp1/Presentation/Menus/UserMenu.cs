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
    public class UserMenu
    {
        private readonly UserService _userService;

        public UserMenu(UserService userService)
        {
            _userService = userService;
        }

        public void ViewUser()
        {
            Console.Clear();
            var users = _userService.GetAll();
            Console.WriteLine(" Users ");
            foreach (var u in users)
                Console.WriteLine($"{u.Id} - {u.Username} ({u.Role})");
        }

        public void AddUser()
        {
            Console.Clear();
            Console.WriteLine("Username :");
            var username = Console.ReadLine();
            if (!InputValidator.IsValidName(username!))
            {
                Console.WriteLine("Invalid username");
                Console.ReadKey();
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
        }

        public void UpdateUser()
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
        }

        public void DeleteUser()
        {
            Console.Clear();
            ViewUser();
            Console.Write("\nEnter User ID to delete: ");
            var id = int.Parse(Console.ReadLine()!);
            _userService.Delete(id);
            Console.WriteLine("User deleted successfully!");
            Console.ReadKey();
        }

        public void ViewUsersScreen()
        {
            Console.Clear();
            ViewUser();
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }
    }
}