using E_Commerce.API.Attributes;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Redis;
using Microsoft.Extensions.Caching.StackExchangeRedis;

namespace E_Commerce.API.Controllers
{
    
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        //BaseUrl/api/products
        //Get
        [HttpGet]
        [RedisCash(60)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery]ProductQueryParams queryParams)
        {
        
            var result = await _productService.GetAllProductsAsync(queryParams);
     
            
                return ToActionResult (result);

        }

        //BaseUrl/api/products/id
        //Get
        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(IReadOnlyList<ProductDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            return ToActionResult(result);
        }

        //BaseUrl/api/products/Types
        //Get
        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes()
        {
            var result = await _productService.GetAllTypesAsync();
            return ToActionResult(result);
        }

        //BaseUrl/api/products/Brands
        //Get
        [HttpGet("Brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands()
        {
            var result = await _productService.GetAllBrandsAsync();
            return ToActionResult(result);
        }

        


    }
}
