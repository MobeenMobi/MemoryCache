using Microsoft.Extensions.Caching.Memory;

namespace MemoryCache
{
    public class ProductService
    {
        private readonly IMemoryCache _cache;

        public ProductService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public string GetProductName(int id)
        {
            return _cache.GetOrCreate($"product-{id}", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2);
                // Simulate DB call
                return $"Product {id} from DB";
            });
        }
    }
}
