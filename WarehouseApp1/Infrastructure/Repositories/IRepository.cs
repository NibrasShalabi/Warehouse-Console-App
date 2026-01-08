
namespace WarehouseApp1.Infrastructure.Repositories
{
    public interface IRepository<T>
    {
        List<T> GetAll();
        void SaveAll(List<T> items); 
    }
}
