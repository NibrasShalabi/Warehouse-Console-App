//// تجربة المستودع 
//using WarehouseApp1.Domain.Models;
//using WarehouseApp1.Infrastructure.Repositories;
////using WarehouseApp1.Domain.Enums;
//using WarehouseApp1.Application.Services;
////using WarehouseApp1.Domain.Enums;
////using WarehouseApp1.Domain.Models;
////using WarehouseApp1.Infrastructure.Repositories;
//using WarehouseApp1.Presentation.Menus;
////var repo = new JsonRepository<User>("Data/users.json");

////var users = repo.GetAll();

////users.Add(new User
////{
////    Id = 5,
////    Username = "admin",
////    Password = "1234",
////    Role = UserRole.Admin
////});

////repo.SaveAll(users);

////Console.WriteLine("Saved! , done");

using WarehouseApp1.Domain.Models;
using WarehouseApp1.Infrastructure.Repositories;
using WarehouseApp1.Application.Services;
using WarehouseApp1.Presentation.Menus;

var productRepo = new JsonRepository<Product>("Data/products.json");
var productService = new ProductService(productRepo);

var orderRepo = new JsonRepository<Order>("Data/orders.json");
var orderService = new OrderService(orderRepo);

var invoiceService = new InvoiceService();

var categoryRepo = new JsonRepository<Category>("Data/categories.json");
var categoryService = new CategoryService(categoryRepo);

var userRepo = new JsonRepository<User>("Data/users.json");
var authService = new AuthService(userRepo);
var userService = new UserService(userRepo);

var cartService = new CartService();

var reportService = new ReportService(orderRepo);

var productMenu = new ProductMenu(productService, categoryService);
var categoryMenu = new CategoryMenu(categoryService);
var reportMenu = new ReportMenu(orderService, reportService);
var adminMenu = new AdminMenu(userService, productMenu, categoryMenu, reportMenu);
var employeeMenu = new EmployeeMenu(productService, cartService, orderService, invoiceService);

var menu = new MenuService(
    authService,
    adminMenu,
    employeeMenu
);

menu.Start();
