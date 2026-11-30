using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly ECommerceDbContext dbContext;
        public UnitOfWork(ECommerceDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        private readonly Dictionary<string, object> repos = [];


        public IGenaricRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>, new()
        {
            var typeName = typeof(TEntity).Name;
            if (repos.TryGetValue(typeName, out var repo))
            {
                return (IGenaricRepository<TEntity, TKey>)repo;
            }
            else
            {
                var newRepo = new GenericRepository<TEntity, TKey>(dbContext);
                repos[typeName] = newRepo;
                return newRepo;
            }
            
        }

        public Task<int> SaveChangesAsync()
        {
            throw new NotImplementedException();
        }
    }
}
