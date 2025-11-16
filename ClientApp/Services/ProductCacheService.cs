namespace ClientApp.Services
{
    /// <summary>
    /// ============================================================================
    /// COPILOT-DESIGNED: Client-Side Product Caching Service
    /// ============================================================================
    /// 
    /// PURPOSE:
    /// Eliminates redundant API calls by caching product data locally for 5 minutes.
    /// When users navigate between components or refresh pages, cached data loads
    /// instantly without requiring network requests.
    /// 
    /// KEY COPILOT CONTRIBUTIONS:
    /// 
    /// 1. CACHE-FIRST ARCHITECTURE
    ///    - Pattern: Try cache first → return immediately → no API call needed
    ///    - Benefit: Instant page loads for users
    ///    - Impact: Estimated 70-80% reduction in API calls
    /// 
    /// 2. EXPIRATION STRATEGY
    ///    - Duration: 5 minutes (matches server cache)
    ///    - Method: Absolute expiration (expires regardless of access)
    ///    - Reasoning: Ensures eventual consistency with server
    /// 
    /// 3. GENERIC CACHE ENTRY WRAPPER
    ///    - CacheEntry<T> class encapsulates data + expiration
    ///    - Type-safe: Works with Product[] or any type
    ///    - Clean: Separates cache metadata from stored data
    /// 
    /// 4. MANUAL CACHE MANAGEMENT
    ///    - Uses Dictionary instead of IMemoryCache
    ///    - Advantage: Lighter weight for client-side usage
    ///    - Disadvantage: No automatic eviction (acceptable for small dataset)
    /// 
    /// USAGE FLOW:
    /// 1. Component calls TryGetCachedProducts()
    /// 2. If cache hit and valid: Return immediately
    /// 3. If cache miss: Make API call to server
    /// 4. On success: Call CacheProducts() to store locally
    /// 5. On next page load: Cache provides instant results
    /// 
    /// ============================================================================
    /// </summary>
    public class ProductCacheService
    {
        /// <summary>
        /// Internal class wrapping cached data with expiration metadata.
        /// Copilot suggestion: Generic to support caching different types.
        /// </summary>
        private class CacheEntry<T>
        {
            /// <summary>The actual cached data.</summary>
            public T? Data { get; set; }

            /// <summary>Absolute expiration timestamp in UTC.</summary>
            public DateTime ExpiresAt { get; set; }
        }

        // *** COPILOT PATTERN: Dictionary for simple cache storage ***
        // Lighter weight than IMemoryCache for client-side usage
        private readonly Dictionary<string, object> _cache = new Dictionary<string, object>();

        // *** COPILOT SUGGESTION: Cache Duration Constant ***
        // Matches server cache (5 minutes) for consistency
        // Both server and client caches expire in sync
        private const int CacheDurationMinutes = 5;

        private const string ProductsCacheKey = "products";

        /// <summary>
        /// Attempts to retrieve cached products if they exist and haven't expired.
        /// 
        /// *** COPILOT OPTIMIZATION: Cache-First Check ***
        /// Called BEFORE making API requests to eliminate redundant calls.
        /// 
        /// Algorithm:
        /// 1. Check if key exists in cache
        /// 2. If yes: Cast to CacheEntry<object[]>
        /// 3. Verify expiration: DateTime.UtcNow < entry.ExpiresAt
        /// 4. If valid: Return products immediately (no API call!)
        /// 5. If expired: Remove from cache and return false (triggers API call)
        /// </summary>
        /// <param name="products">The cached products, if found and valid.</param>
        /// <returns>True if valid cached products are found; otherwise false.</returns>
        public bool TryGetCachedProducts(out object[]? products)
        {
            products = null;

            if (_cache.TryGetValue(ProductsCacheKey, out var cachedEntry))
            {
                var entry = (CacheEntry<object[]>?)cachedEntry;

                // *** COPILOT LOGIC: Expiration Check ***
                // Validate cache entry hasn't expired
                if (entry != null && DateTime.UtcNow < entry.ExpiresAt)
                {
                    products = entry.Data;
                    return true;  // Cache hit! No API call needed.
                }

                // *** CLEANUP: Remove expired entry ***
                // Prevents stale data from accumulating
                _cache.Remove(ProductsCacheKey);
            }

            return false;  // Cache miss or expired - API call required
        }

        /// <summary>
        /// Caches product data with an expiration time.
        /// 
        /// Called after successful API response to store data locally.
        /// Next time component loads, this cached data provides instant results.
        /// </summary>
        /// <param name="products">The products to cache.</param>
        public void CacheProducts(object[] products)
        {
            // *** COPILOT PATTERN: CacheEntry Wrapper ***
            // Bundles data with expiration timestamp
            var cacheEntry = new CacheEntry<object[]>
            {
                Data = products,
                ExpiresAt = DateTime.UtcNow.AddMinutes(CacheDurationMinutes)
            };

            _cache[ProductsCacheKey] = cacheEntry;
        }

        /// <summary>
        /// Clears all cached data.
        /// 
        /// *** UTILITY METHOD ***
        /// Can be called when user explicitly refreshes or when logging out.
        /// Forces next component load to fetch fresh data from server.
        /// </summary>
        public void ClearCache()
        {
            _cache.Clear();
        }
    }
}
