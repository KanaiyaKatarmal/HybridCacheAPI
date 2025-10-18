using Microsoft.Extensions.Caching.Hybrid;

namespace HybridCacheAPI
{
    public class HybridCacheService
    {
        private readonly HybridCache cache;
        private readonly ProductRepository repository;

        public HybridCacheService(HybridCache cache, ProductRepository repository)
        {
            this.cache = cache;
            this.repository = repository;
        }

        #region 1. Cache-Aside (Lazy Loading)
        public async Task<Product?> GetProductCacheAsideAsync(int id)
        {
            string cacheKey = $"Product_{id}";

            return await cache.GetOrCreateAsync(
                cacheKey,
                async token => await repository.GetByIdAsync(id),
                new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(10) });
        }
        #endregion

        #region 2. Read-Through
        public async Task<Product?> GetProductReadThroughAsync(int id)
        {
            string cacheKey = $"Product_{id}";

            return await cache.GetOrCreateAsync(
                cacheKey,
                async token => await repository.GetByIdAsync(id),
                new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(10) });
        }
        #endregion

        #region 3. Write-Around
        public async Task UpdateProductWriteAroundAsync(Product product)
        {
            // Write directly to DB only
            await repository.UpdateAsync(product);

            // Cache not updated
            Console.WriteLine("[Cache-Write-Around] Skipped cache update");
        }
        #endregion

        #region 4. Write-Back (Write-Behind)
        public async Task UpdateProductWriteBackAsync(Product product)
        {
            string cacheKey = $"Product_{product.Id}";

            // Update cache first
            await cache.SetAsync(cacheKey, product, new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(10)
            });

            Console.WriteLine("[Cache-Write-Back] Updated cache, DB async");

            // Simulate background DB update
            _ = Task.Run(async () => await repository.UpdateAsync(product));
        }
        #endregion

        #region 5. Write-Through
        public async Task UpdateProductWriteThroughAsync(Product product)
        {
            string cacheKey = $"Product_{product.Id}";

            // Update DB first
            await repository.UpdateAsync(product);

            // Update cache immediately
            await cache.SetAsync(cacheKey, product, new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(10)
            });

            Console.WriteLine("[Cache-Write-Through] Updated cache & DB");
        }
        #endregion
    }
}
