using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{
    public class ProductCountSpecifations : BaseSpecification<Product, int>
    {
        public ProductCountSpecifations(ProductQueryParams queryParams) : base(p =>
            (queryParams.BrandId == null || p.ProductBrandId == queryParams.BrandId) &&
            (queryParams.TypeId == null || p.ProductTypeId == queryParams.TypeId) &&
            (string.IsNullOrEmpty(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        {
        }
    }
    
    
}
