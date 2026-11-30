using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    public class GenericRepository<TEntity, TKey> : IGenaricRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>, new()
    {
        private readonly ECommerceDbContext _dbContext;
        public GenericRepository(ECommerceDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void Add(TEntity entity)
        {
            _dbContext.Set<TEntity>().Add(entity);
        }

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> spec)
        {
            var query = SpecificationEvaluator.CreateQuery(_dbContext.Set<TEntity>(), spec);
            return await query.CountAsync();
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync()
        {
            return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec)
        {
            var query = SpecificationEvaluator.CreateQuery<TEntity, TKey>(_dbContext.Set<TEntity>(), spec);
            return await query.ToListAsync();
        }

        public async Task<TEntity> GetByIdAsync(TKey id)
        {
            return await _dbContext.Set<TEntity>().FindAsync(id);
        }

        public async Task<TEntity> GetByIdAsync(ISpecifications<TEntity, TKey> spec)
        {
            var query = SpecificationEvaluator.CreateQuery(_dbContext.Set<TEntity>(), spec);
            return await query.FirstOrDefaultAsync();
        }

        public void Remove(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
        }

        public void Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
        }
    }
}
