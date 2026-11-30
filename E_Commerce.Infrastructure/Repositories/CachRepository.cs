using E_Commerce.Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    public class CachRepository : ICachRepository
    {
        private readonly IDatabase _database;

        public CachRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetCacheAsync(string cacheKey)
        {
            var value = await _database.StringGetAsync(cacheKey);
            return value.IsNullOrEmpty ? null : value.ToString();
        }

        public async Task SetCacheAsync(string cacheKey, string cacheValue, TimeSpan? TTL = null)
        {
            await _database.StringSetAsync(cacheKey, cacheValue, TTL ?? TimeSpan.FromDays(7));
        }
    }
}
