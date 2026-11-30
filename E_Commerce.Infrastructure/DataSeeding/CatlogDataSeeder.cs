using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.DataSeeding
{
    internal class CatlogDataSeeder(ECommerceDbContext dbContext) : IDataSeeder
    {

        public async Task SeedDataAsync()
        {

            try
            {
             var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                    await dbContext.Database.MigrateAsync();

                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");


                await SeedIfEmpty<ProductBrand, int>(seedRoot, "brands.json");
                await SeedIfEmpty<ProductType, int>(seedRoot, "types.json");
                await SeedIfEmpty<Product,int>(seedRoot, "products.json");
                

                await dbContext.SaveChangesAsync();



            }  
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                Console.WriteLine($"An error occurred while seeding the database: {ex.Message}");
            }
        }



        private async Task SeedIfEmpty<T,TKey>(string rootPath,string fileName) where T : BaseEntity<TKey>
        {
            if (await dbContext.Set<T>().AnyAsync())
                return;

            var filePath = Path.Combine(rootPath, fileName);

            using var fileStream = File.OpenRead(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, options);

            if(items?.Any() ?? false)
                    dbContext.Set<T>().AddRange(items);


        }
    }
}
