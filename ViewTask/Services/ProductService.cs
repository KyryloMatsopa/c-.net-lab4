using ViewTask.Models;

namespace ViewTask.Services
{
    public class ProductService
    {
        private static List<Product> _products = new List<Product>();

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Product product)
        {
            product.Id = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
            _products.Add(product);
        }
