using ViewTask.Models;
using YourProject.Models;

namespace ViewTask.Services
{
    public interface IProductService
    {
        List<Product> GetAll(string? category = null);
        Product? GetById(int id);
        void Create(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
