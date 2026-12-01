
using E_Commerce.API.Extenstions;
using E_Commerce.Application.Extenstions;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Extentions;
using E_Commerce.Infrastructure.Identity.Services;
using Microsoft.Extensions.FileProviders;
using static E_Commerce.Application.Profiles.PictureUrlResolver;

namespace E_Commerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.Configure<UrlSetting>(builder.Configuration.GetSection("UrlSetting"));
            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.RegisterationInfrastructure(builder.Configuration);
            builder.Services.AddApplicationService();
            var app = builder.Build();


            await app.SeedAndMigrateDataAsync();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(builder.Environment.ContentRootPath, "Files")),
                RequestPath = "/Files"
            });

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
