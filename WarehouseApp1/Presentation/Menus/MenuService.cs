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
    public class MenuService
    {
        private readonly AuthService _authService;
        private readonly AdminMenu _adminMenu;
        private readonly EmployeeMenu _employeeMenu;

        public MenuService(
            AuthService authService,
            AdminMenu adminMenu,
            EmployeeMenu employeeMenu)
        {
            _authService = authService;
            _adminMenu = adminMenu;
            _employeeMenu = employeeMenu;
        }

        public void Start()
        {
            Console.Clear();
            Console.WriteLine("Warehous system");
            Console.WriteLine("Username : ");
            var username = Console.ReadLine();
            Console.WriteLine("Password : ");
            var password = Console.ReadLine();
            try
            {
                var user = _authService.Login(username, password);
                ShowMenuRole(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("press any key to try again ... ");
                Console.ReadLine();
                Start();
            }
        }

        public void ShowMenuRole(User user)
        {
            Console.Clear();
            Console.WriteLine($"Welcome {user.Username} ({user.Role})");

            switch (user.Role)
            {
                case UserRole.Admin:
                    _adminMenu.Show();
                    Start();
                    break;

                case UserRole.Employer:
                    _employeeMenu.Show();
                    Start();
                    break;

                default:
                    Console.WriteLine("No Menu Availbile ");
                    break;
            }
        }
    }
}