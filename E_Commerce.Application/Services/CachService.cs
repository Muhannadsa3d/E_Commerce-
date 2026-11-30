using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class CachService : ICachService
    {
        private readonly ICachRepository _cachRepository;

        public CachService(ICachRepository cachRepository)
        {
            _cachRepository = cachRepository;
        }

        public async Task<string?> GetCacheAsync(string cacheKey)
        {
            return await _cachRepository.GetCacheAsync(cacheKey);
        }
 
        

        public async Task SetCacheAsync(string cacheKey, object cacheValue, TimeSpan? TTL = null)
        {
            var jsonValue = JsonSerializer.Serialize(cacheValue , new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            await _cachRepository.SetCacheAsync(cacheKey, jsonValue, TTL);
        }
    }
}
