# 🏪 Warehouse Management System

A comprehensive console-based warehouse management system built with C# that handles inventory, sales, users, and reporting with role-based access control.

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-blue.svg?style=for-the-badge)

## 📋 Table of Contents
- [Features](#-features)
- [Technologies](#-technologies-used)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [Usage](#-usage)
- [Screenshots](#-screenshots)
- [Architecture](#-architecture)
- [Contributing](#-contributing)
- [License](#-license)

## ✨ Features

### 👨‍💼 Admin Features
- **User Management**: Create, update, delete, and view system users with role assignment
- **Product Management**: Full CRUD operations for products with category support
- **Category Management**: Organize products into hierarchical categories
- **Reports & Analytics**: 
  - Monthly sales reports with revenue totals
  - Complete order history tracking
  - Customer-based order search functionality

### 👤 Employee Features
- **Product Browsing**: View available products with real-time inventory levels
- **Shopping Cart Management**: 
  - Add products to cart with quantity selection
  - Remove items from cart
  - View cart summary with totals
- **Sales Processing**: Complete sales transactions with customer information
- **Invoice Generation**: Automatic invoice creation for completed orders

### 🔒 Security & Validation
- Role-based access control (Admin/Employee)
- Secure login system with username/password authentication
- Comprehensive input validation:
  - Name validation (minimum 2 characters, allows spaces)
  - Price validation (decimal numbers, up to 2 decimal places)
  - Quantity validation (positive integers only)

## 🛠️ Technologies Used

- **Language**: C# (.NET 6.0+)
- **Architecture**: Clean Architecture
  - Domain Layer (Entities, Enums)
  - Application Layer (Services, Business Logic)
  - Infrastructure Layer (Data Access, Repositories)
  - Presentation Layer (Console UI, Menus)
- **Data Storage**: JSON-based file system
- **Design Patterns**: 
  - Repository Pattern
  - Service Layer Pattern
  - Dependency Injection
  - Separation of Concerns

## 📂 Project Structure

```
WarehouseApp1/
├── Domain/
│   ├── Models/
│   │   ├── User.cs
│   │   ├── Product.cs
│   │   ├── Category.cs
│   │   ├── Order.cs
│   │   ├── OrderItem.cs
│   │   └── CartItem.cs
│   └── Enums/
│       └── UserRole.cs
│
├── Application/
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── UserService.cs
│   │   ├── ProductService.cs
│   │   ├── CategoryService.cs
│   │   ├── CartService.cs
│   │   ├── OrderService.cs
│   │   ├── InvoiceService.cs
│   │   └── ReportService.cs
│   └── Helpers/
│       └── InputValidator.cs
│
├── Infrastructure/
│   └── Repositories/
│       └── JsonRepository.cs
│
├── Presentation/
│   └── Menus/
│       ├── MenuService.cs
│       ├── AdminMenu.cs
│       ├── EmployeeMenu.cs
│       ├── ProductMenu.cs
│       ├── CategoryMenu.cs
│       ├── UserMenu.cs
│       ├── CartMenu.cs
│       └── ReportMenu.cs
│
├── Data/
│   ├── users.json
│   ├── products.json
│   ├── categories.json
│   └── orders.json
│
└── Program.cs
```

## 🚀 Getting Started

### Prerequisites
- [.NET 6.0 SDK](https://dotnet.microsoft.com/download) or higher
- Visual Studio 2022 or Visual Studio Code
- Git (optional, for cloning)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/NibrassShalabi/Warehouse-Console-App.git
   cd Warehouse-Console-App
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

### Initial Setup

The system comes with a default admin account:
- **Username**: `admin`
- **Password**: `1234`

You can create additional users through the Admin menu after logging in.

## 💻 Usage

### Login Screen
```
Warehouse system
Username: admin
Password: 1234
```

### Admin Menu Options
```
Admin Menu
1. View Users
2. Add User
3. Update User
4. Delete User
5. Manage Products
6. Manage Categories
7. Reports
0. Logout
```

### Employee Menu Options
```
Employee Menu
1. View Products
2. Add To Cart
3. View Cart
4. Remove item from cart
5. Confirm Sale
0. Logout
```

### Example Workflow: Making a Sale

1. **Login as Employee**
2. **View Products** (Option 1) - See available inventory
3. **Add to Cart** (Option 2) - Select product ID and quantity
4. **View Cart** (Option 3) - Review cart contents
5. **Confirm Sale** (Option 5) - Enter customer name and confirm
6. **Invoice Generated** - Automatic invoice creation and stock update

### Example Workflow: Adding a Product

1. **Login as Admin**
2. **Manage Products** (Option 5)
3. **Add Product** (Option 2)
4. Enter product details:
   - Name: "Laptop"
   - Price: 1500.00
   - Quantity: 10
   - Category ID: 1
5. **Product added successfully**

## 📸 Screenshots

### Login Screen
```
Warehouse system
Username: admin
Password: ****
Welcome admin (Admin)
```

### Admin Dashboard
```
Admin Menu
1. View Users
2. Add User
...
```

### Sales Invoice
```
=================================
       INVOICE
=================================
Date: 08/01/2026
Customer: John Doe

Products:
- Laptop x2      $3000.00
- Mouse x1       $25.00
---------------------------------
TOTAL:           $3025.00
=================================
```

## 🏗️ Architecture

### Clean Architecture Layers

**1. Domain Layer**
- Contains business entities and enums
- No dependencies on other layers
- Pure C# classes representing business concepts

**2. Application Layer**
- Business logic and service classes
- Input validation
- Depends only on Domain layer

**3. Infrastructure Layer**
- Data access implementation
- JSON file storage
- Repository pattern implementation

**4. Presentation Layer**
- User interface (Console menus)
- Menu navigation
- Depends on Application layer

### Key Design Patterns

**Repository Pattern**
```csharp
public interface IRepository<T>
{
    List<T> GetAll();
    void SaveAll(List<T> items);
}
```

**Service Layer**
```csharp
public class ProductService
{
    private readonly IRepository<Product> _repository;
    // Business logic methods
}
```

**Dependency Injection**
```csharp
var productService = new ProductService(productRepository);
var adminMenu = new AdminMenu(userService, productMenu, categoryMenu, reportMenu);
```

## 🔄 Data Flow

```
User Input → Menu → Service → Repository → JSON File
                ↓
            Validation
                ↓
           Business Logic
                ↓
              Result
```

## 🎯 Future Enhancements

- [ ] Database integration (SQL Server/PostgreSQL)
- [ ] Web API implementation
- [ ] Barcode scanning support
- [ ] Multi-warehouse support
- [ ] Advanced reporting with charts
- [ ] Email notifications
- [ ] Product expiry date tracking
- [ ] Discount and promotion system

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Author

**Nibrass Shalabi**
- GitHub: [@NibrassShalabi](https://github.com/NibrassShalabi)

## 🙏 Acknowledgments

- Clean Architecture principles by Robert C. Martin
- Repository Pattern implementation
- Console UI best practices

---

**Made with ❤️ using C# and .NET**
