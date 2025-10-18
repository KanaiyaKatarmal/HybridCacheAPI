namespace HybridCacheAPI
{
    // Simulated repository (database)
    public class ProductRepository
    {
        private readonly Dictionary<int, Product> _db = new();

        public ProductRepository()
        {
            _db[1] = new Product { Id = 1, Name = "Laptop", Price = 1200 };
            _db[2] = new Product { Id = 2, Name = "Phone", Price = 800 };
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            _db.TryGetValue(id, out var product);
            Console.WriteLine($"[DB] Get Product {id}");
            return Task.FromResult(product);
        }

        public Task UpdateAsync(Product product)
        {
            _db[product.Id] = product;
            Console.WriteLine($"[DB] Updated Product {product.Id}");
            return Task.CompletedTask;
        }
    }
}
