using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, ISpecifications<TEntity, TKey> spec) where TEntity : BaseEntity<TKey>, new()
        {
            var query = inputQuery;
            if (spec != null)
            {
                if (spec.Criteria != null)
                {
                    query = query.Where(spec.Criteria);
                }       


                if (spec.IncludeExpressions.Any())
                {
                    query = spec.IncludeExpressions.Aggregate(query, (current, nextExp) => current.Include(nextExp));
                }

                if (spec.OrderBy != null)
                {
                    query = query.OrderBy(spec.OrderBy);
                }

                if (spec.OrderByDescending != null)
                {
                    query = query.OrderByDescending(spec.OrderByDescending);
                }

                if (spec.IsPaginated)
                {
                    query = query.Skip(spec.Skip).Take(spec.Take);
                }
            }
            return query;
        }

    }
}
