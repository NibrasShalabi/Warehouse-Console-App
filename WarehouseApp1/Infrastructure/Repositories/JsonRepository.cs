using System.Text.Json;

namespace WarehouseApp1.Infrastructure.Repositories
{
    public class JsonRepository<T> : IRepository<T>
    {
        private readonly string _filePath;

        public JsonRepository(string filePath) 
        { 
            _filePath = filePath;
        }
        public List<T> GetAll()
        {
            if (!File.Exists(_filePath)) 
                    return new List<T> ();
            
            var json = File.ReadAllText(_filePath);

            if (string.IsNullOrEmpty(json)) 
                    return new List<T> (); 
            return JsonSerializer.Deserialize<List<T>>(json)?? new List<T> ();
        }
        public void SaveAll(List<T> items)
        {
            var directory = Path.GetDirectoryName(_filePath);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions
            {
                WriteIndented = true
            });                                                                                                                  

            File.WriteAllText(_filePath, json);
        }

    }
}
