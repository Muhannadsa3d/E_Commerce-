using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface IProductService
    {
        Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync();
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync();
        Task<Result<ProductDto>> GetProductByIdAsync(int id);


    }
}
