using E_Commerce.Domain.Entities.Common;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IGenaricRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>,new()
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Remove(TEntity entity);
        Task<TEntity> GetByIdAsync(TKey id);
        Task<TEntity> GetByIdAsync(ISpecifications<TEntity, TKey> spec);
        Task<IReadOnlyList<TEntity>> GetAllAsync();
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec);
        Task<int> CountAsync(ISpecifications<TEntity, TKey> spec);

    }
}
