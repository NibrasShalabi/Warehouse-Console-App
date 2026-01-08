using WarehouseApp1.Domain.Models;
using WarehouseApp1.Infrastructure.Repositories;

namespace WarehouseApp1.Application.Services;

public class ProductService
{
    private readonly IRepository<Product> _repo;

    public ProductService(IRepository<Product> repo)
    {
        _repo = repo;
    }

    public List<Product> GetAll() => _repo.GetAll();
    // add product 
    // int categoryId
    public void Add(string name, decimal price, int quantity , int categoryId)
    {
        var products = _repo.GetAll();

        var newProduct = new Product
        {
            ProductId = products.Count == 0 ? 1 : products.Max(p => p.ProductId) + 1,
            Name = name,
            Price = price,
            Quantity = quantity,
            CategoryId = categoryId
        };

        products.Add(newProduct);
        _repo.SaveAll(products);
    }
    // update product 
    public bool Update(int id, string name, decimal price, int quantity)
    {
        var products = _repo.GetAll();
        var product = products.FirstOrDefault(p => p.ProductId == id);

        if (product == null) return false;

        product.Name = name;
        product.Price = price;
        product.Quantity = quantity;

        _repo.SaveAll(products);
        return true;
    }
    // delete product
    public bool Delete(int id)
    {
        var products = _repo.GetAll();
        var product = products.FirstOrDefault(p => p.ProductId == id);

        if (product == null) return false;

        products.Remove(product);
        _repo.SaveAll(products);
        return true;
    }

    // Decrease  Stock .......

    public void DecreaseStock(int productId , int quantity)
    {
        var products = _repo.GetAll();
        var product = products.FirstOrDefault(p => p.ProductId == productId);
        if (product == null) return;
        // الكمية الحالية 4
        //  خصم 6
        product.Quantity -= quantity; // نقص الكمية المطلوبة من الكمية الموجودة 
        if(product.Quantity < 0) // = -2
            product.Quantity = 0; // لا تخليا تصير بالسالب خليها ع الصفر 
        _repo.SaveAll(products);


    }


}
