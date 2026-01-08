using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp1.Domain.Models;
using WarehouseApp1.Infrastructure.Repositories;

namespace WarehouseApp1.Application.Services
{
    public class CategoryService
    {
        private readonly IRepository<Category> _repo;

        public CategoryService(IRepository<Category> repo)
        {
            _repo = repo;
        }
        public List<Category> GetAll()
        {
            return _repo.GetAll();
        }
        public void Add(string name )
        {
            // عمال فتورة جديدة وخزنا مع الفوتير 
            var categories = _repo.GetAll();
            var newCategory = new Category
            {
                Id = categories.Count == 0 ? 1 : categories.Max(c => c.Id) + 1,
                Name = name
            };
            categories.Add(newCategory);
            _repo.SaveAll(categories);
        }
        // حذيف فاتورة 
        public void Delete(int id)
        {
            var categories = _repo.GetAll();
            var cat = categories.FirstOrDefault(c => c.Id == id);

            if (cat == null) return;

            categories.Remove(cat);
            _repo.SaveAll(categories);
        }
    }
}
