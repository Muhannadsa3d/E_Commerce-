using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Profiles
{
    public class PictureUrlResolver : IValueResolver<Product,ProductDto,string>
    {
        private readonly UrlSetting _urlOptions;

        public PictureUrlResolver(IOptions<UrlSetting> urlOptions)
        {
            _urlOptions = urlOptions.Value;
        }

        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            var baseUrl = _urlOptions.BaseUrl.TrimEnd('/');
            var path = source.PictureUrl.TrimStart('/');
            // Use the baseUrl to construct the full picture URL
            return $"{baseUrl}/Files/{path}";
        }

        public class UrlSetting
        {
            public string BaseUrl { get; set; }


        }
    }
}
